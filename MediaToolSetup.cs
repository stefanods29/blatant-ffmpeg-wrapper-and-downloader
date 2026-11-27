using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;

namespace FFmpegStudio;

internal static class MediaToolSetup
{
    private const string FfmpegVersion = "8.1";
    private const string YtDlpVersion = "2026.11.23";
    private const string GalleryDlVersion = "1.32.21";
    private const string DenoVersion = "2.9.8";

    private const string FfmpegArchiveRoot = $"ffmpeg-{FfmpegVersion}-full_build-shared";
    private const string DenoArchiveName = "deno-x86_64-pc-windows-msvc.zip";
    private const string YtDlpName = "yt-dlp.exe";
    private const string GalleryDlName = "gallery-dl.exe";
    private const string DenoName = "deno.exe";
    private const int BufferSize = 64 * 1024;
    private const int MaxArchiveEntrySize = 128 * 1024 * 1024;

    private static readonly ReleaseAsset FfmpegRelease = new(
        $"{FfmpegArchiveRoot}.zip",
        $"https://github.com/GyanD/codexffmpeg/releases/download/{FfmpegVersion}/{FfmpegArchiveRoot}.zip",
        99_613_052, "e184e012ca9a3527ed45d61f8e250c50b07b8661d90849820ea754239049efb4");
    private static readonly ReleaseAsset YtDlpRelease = new(
        YtDlpName, $"https://github.com/yt-dlp/yt-dlp/releases/download/{YtDlpVersion}/{YtDlpName}",
        23_627_865, "622ed48023cac1daa52a3bf3a6ac38f03514de214b5f0fa069389fd0f6d17e5c");
    private static readonly ReleaseAsset GalleryDlRelease = new(
        GalleryDlName, $"https://codeberg.org/mikf/gallery-dl/releases/download/v{GalleryDlVersion}/{GalleryDlName}",
        22_660_844, "310018a5d4581a217419e30e1a55fec4b15552687efe4d3411a0bb42a4add8ae");
    private static readonly ReleaseAsset DenoRelease = new(
        DenoArchiveName, $"https://github.com/denoland/deno/releases/download/v{DenoVersion}/{DenoArchiveName}",
        42_917_472, "cba84b26e0df5ae7f74fc66b86a95b866872a86292ebd84fa1e959927edd93bf");

    private static readonly string[] FfmpegBinaries =
    [
        "ffmpeg.exe", "ffprobe.exe", "avcodec-62.dll", "avdevice-62.dll", "avfilter-11.dll",
        "avformat-62.dll", "avutil-60.dll", "swresample-6.dll", "swscale-9.dll"
    ];
    private static readonly string[] FfmpegPresets =
    [
        "libvpx-1080p.ffpreset", "libvpx-1080p50_60.ffpreset", "libvpx-360p.ffpreset",
        "libvpx-720p.ffpreset", "libvpx-720p50_60.ffpreset"
    ];

    private static readonly HttpClient Client = new() { Timeout = Timeout.InfiniteTimeSpan };
    private static readonly string CacheDirectory = Path.GetFullPath(Path.Combine(
        Environment.GetEnvironmentVariable("FFMPEG_STUDIO_SETTINGS_DIR") is { Length: > 0 } location
            ? location : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FFmpegStudio"),
        "tool-cache"));

    internal static string ToolDirectory { get; } = Path.Combine(CacheDirectory,
        $"win-x64-ffmpeg{FfmpegVersion}-yt-dlp{YtDlpVersion}-gallery-dl{GalleryDlVersion}-deno{DenoVersion}");

    internal static bool IsInstalled =>
        FfmpegBinaries.All(name => File.Exists(Path.Combine(ToolDirectory, name))) &&
        FfmpegPresets.All(name => File.Exists(Path.Combine(ToolDirectory, "ffpresets", name))) &&
        File.Exists(Path.Combine(ToolDirectory, YtDlpName)) &&
        File.Exists(Path.Combine(ToolDirectory, GalleryDlName)) &&
        File.Exists(Path.Combine(ToolDirectory, DenoName));

    internal static async Task EnsureInstalledAsync(CancellationToken cancellationToken = default)
    {
        if (IsInstalled) return;

        Directory.CreateDirectory(CacheDirectory);
        using var installLock = await AcquireInstallLockAsync(cancellationToken).ConfigureAwait(false);
        if (IsInstalled) return;

        var stagingDirectory = ToolDirectory + ".installing";
        DeleteDirectory(stagingDirectory);
        Directory.CreateDirectory(stagingDirectory);
        try
        {
            await InstallFfmpegAsync(stagingDirectory, cancellationToken).ConfigureAwait(false);
            await DownloadAsync(YtDlpRelease, stagingDirectory, cancellationToken).ConfigureAwait(false);
            await DownloadAsync(GalleryDlRelease, stagingDirectory, cancellationToken).ConfigureAwait(false);
            await InstallDenoAsync(stagingDirectory, cancellationToken).ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();
            DeleteDirectory(ToolDirectory);
            Directory.Move(stagingDirectory, ToolDirectory);
        }
        finally
        {
            try { DeleteDirectory(stagingDirectory); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    private static async Task<FileStream> AcquireInstallLockAsync(CancellationToken cancellationToken)
    {
        var lockPath = Path.Combine(CacheDirectory, ".install.lock");
        var deadline = DateTime.UtcNow + TimeSpan.FromMinutes(15);
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try { return new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
            catch (IOException ex) when ((ex.HResult & 0xffff) is 32 or 33)
            {
                if (DateTime.UtcNow >= deadline)
                    throw new TimeoutException("Another window is still setting up the media tools.", ex);
                await Task.Delay(250, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static async Task InstallFfmpegAsync(string directory, CancellationToken cancellationToken)
    {
        var archivePath = await DownloadAsync(FfmpegRelease, directory, cancellationToken).ConfigureAwait(false);
        using (var archive = ZipFile.OpenRead(archivePath))
        {
            foreach (var name in FfmpegBinaries)
            {
                await ExtractFileAsync(archive, $"{FfmpegArchiveRoot}/bin/{name}", Path.Combine(directory, name), cancellationToken)
                    .ConfigureAwait(false);
            }

            var presetsDirectory = Directory.CreateDirectory(Path.Combine(directory, "ffpresets")).FullName;
            foreach (var name in FfmpegPresets)
            {
                await ExtractFileAsync(archive, $"{FfmpegArchiveRoot}/presets/{name}", Path.Combine(presetsDirectory, name), cancellationToken)
                    .ConfigureAwait(false);
            }
        }
        File.Delete(archivePath);
    }

    private static async Task InstallDenoAsync(string directory, CancellationToken cancellationToken)
    {
        var archivePath = await DownloadAsync(DenoRelease, directory, cancellationToken).ConfigureAwait(false);
        using (var archive = ZipFile.OpenRead(archivePath))
        {
            await ExtractFileAsync(archive, DenoName, Path.Combine(directory, DenoName), cancellationToken).ConfigureAwait(false);
        }
        File.Delete(archivePath);
    }

    private static async Task<string> DownloadAsync(ReleaseAsset asset, string directory, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(10));
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, asset.Url);
            request.Headers.UserAgent.ParseAdd("FFmpegStudio");
            using var response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            if (response.Content.Headers.ContentLength is long length && length != asset.Length)
                throw new InvalidDataException($"The download size for {asset.FileName} did not match the release.");

            var filePath = Path.Combine(directory, asset.FileName);
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            await using var source = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
            await using var destination = StartFile(filePath);
            await CopyFileAsync(source, destination, asset.Length, timeout.Token, hash).ConfigureAwait(false);
            if (!Convert.ToHexString(hash.GetHashAndReset()).Equals(asset.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"The SHA-256 checksum for {asset.FileName} did not match the release.");

            return filePath;
        }
        catch (OperationCanceledException ex) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"Downloading {asset.FileName} timed out.", ex);
        }
    }

    private static async Task ExtractFileAsync(ZipArchive archive, string entryName, string filePath, CancellationToken cancellationToken)
    {
        var entry = archive.GetEntry(entryName);
        if (entry is null || entry.Length <= 0 || entry.Length > MaxArchiveEntrySize)
            throw new InvalidDataException($"The release archive did not contain the expected file {entryName}.");

        await using var source = entry.Open();
        await using var destination = StartFile(filePath);
        await CopyFileAsync(source, destination, entry.Length, cancellationToken).ConfigureAwait(false);
    }

    private static async Task CopyFileAsync(Stream source, FileStream destination, long length,
        CancellationToken cancellationToken, IncrementalHash? hash = null)
    {
        var buffer = new byte[BufferSize];
        var copied = 0L;
        int count;
        while ((count = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            copied += count;
            if (copied > length) throw new InvalidDataException($"Unexpected size for {Path.GetFileName(destination.Name)}.");
            await destination.WriteAsync(buffer.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
            hash?.AppendData(buffer, 0, count);
        }

        if (copied != length) throw new InvalidDataException($"Unexpected size for {Path.GetFileName(destination.Name)}.");
    }

    private static FileStream StartFile(string path) =>
        new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, BufferSize, FileOptions.Asynchronous);

    private static void DeleteDirectory(string path)
    {
        if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
    }

    private sealed record ReleaseAsset(string FileName, string Url, long Length, string Sha256);
}
