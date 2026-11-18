using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace FFmpegStudio;

internal enum DownloadKind { Video, Audio, Image }

internal static class MediaDownload
{
    private const string FileMarker = "__FFMPEG_STUDIO_FILE__";
    private static readonly HttpClient Http = new(new SocketsHttpHandler
    {
        AutomaticDecompression = DecompressionMethods.All,
        UseCookies = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    })
    {
        Timeout = TimeSpan.FromSeconds(15),
        DefaultRequestHeaders = { { "User-Agent", "FFmpegStudio/1.0" } }
    };

    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".apng", ".avif", ".bmp", ".dds", ".dpx", ".exr", ".fit", ".fits", ".gif", ".hdr", ".heic", ".heif",
        ".ico", ".j2k", ".jfif", ".jls", ".jp2", ".jpeg", ".jpg", ".jxl", ".pam", ".pbm", ".pcx", ".pgm",
        ".png", ".pnm", ".ppm", ".psd", ".qoi", ".ras", ".sgi", ".svg", ".tga", ".tif", ".tiff", ".webp"
    };

    internal static async Task<IReadOnlyList<string>> FetchAsync(
        Uri url, DownloadKind kind, string scratchDirectory, string? ffmpegPath,
        Action<string> log, CancellationToken cancellationToken, bool allowCrossKind = false)
    {
        if (!url.IsAbsoluteUri || url.Scheme is not ("http" or "https") || url.UserInfo.Length > 0)
            throw new ArgumentException("Enter an HTTP or HTTPS link without embedded credentials.");

        cancellationToken.ThrowIfCancellationRequested();
        scratchDirectory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(scratchDirectory));
        Directory.CreateDirectory(scratchDirectory);
        if (await FetchDirectFileAsync(url, kind, scratchDirectory, allowCrossKind, log, cancellationToken).ConfigureAwait(false) is { } file)
            return [file];

        return kind == DownloadKind.Image
            ? await FetchGalleryAsync(url, scratchDirectory, log, cancellationToken).ConfigureAwait(false)
            : await FetchVideoOrAudioAsync(url, kind, scratchDirectory, ffmpegPath, log, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<string?> FetchDirectFileAsync(
        Uri url, DownloadKind kind, string directory, bool allowCrossKind,
        Action<string> log, CancellationToken cancellationToken)
    {
        HttpResponseMessage response;
        try
        {
            response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            log("The direct HTTP request failed. Trying the website extractor.");
            return null;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            log("The direct HTTP request timed out. Trying the website extractor.");
            return null;
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode) return null;

            var link = response.RequestMessage?.RequestUri ?? url;
            var linkName = Path.GetFileName(Uri.UnescapeDataString(link.AbsolutePath));
            var disposition = response.Content.Headers.ContentDisposition;
            var headerName = Path.GetFileName((disposition?.FileNameStar ?? disposition?.FileName ?? "").Trim('"'));
            var name = string.IsNullOrWhiteSpace(headerName) ? linkName : headerName;
            var extension = Path.GetExtension(name);
            var mime = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant() ?? "";
            var sourceKind = DetectKind(mime, extension);
            if (sourceKind is null) return null;

            if (!allowCrossKind && sourceKind != kind && !(sourceKind == DownloadKind.Video && kind == DownloadKind.Audio))
                throw new InvalidOperationException($"This link points to {sourceKind.ToString()!.ToLowerInvariant()} media. Select {sourceKind} as the source type.");

            var extensionKind = KindFromExtension(extension);
            if (extensionKind is null || (sourceKind == DownloadKind.Image && extensionKind != sourceKind))
                extension = PreferredExtension(mime, sourceKind.Value);

            var stem = Path.GetFileNameWithoutExtension(name);
            var destination = Path.Combine(directory, SafeStem(stem) + extension);
            log("Downloading the direct media file…");
            await using var input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await input.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
            return destination;
        }
    }

    private static DownloadKind? DetectKind(string mime, string extension) => mime switch
    {
        "audio/mpegurl" or "audio/x-mpegurl" or "audio/vnd.apple.mpegurl" => null,
        "application/ogg" => KindFromExtension(extension) ?? DownloadKind.Audio,
        "application/mxf" => DownloadKind.Video,
        "application/octet-stream" or "binary/octet-stream" or "" => KindFromExtension(extension),
        _ when mime.StartsWith("image/", StringComparison.Ordinal) => DownloadKind.Image,
        _ when mime.StartsWith("video/", StringComparison.Ordinal) => DownloadKind.Video,
        _ when mime.StartsWith("audio/", StringComparison.Ordinal) => DownloadKind.Audio,
        _ => null
    };

    private static DownloadKind? KindFromExtension(string extension) => MediaProfiles.SuggestKind("media" + extension);

    private static string PreferredExtension(string mime, DownloadKind kind) => mime switch
    {
        "application/mxf" => ".mxf",
        "application/ogg" => ".ogg",
        "audio/aac" => ".aac",
        "audio/flac" or "audio/x-flac" => ".flac",
        "audio/mp4" or "audio/x-m4a" => ".m4a",
        "audio/mpeg" => ".mp3",
        "audio/ogg" => ".ogg",
        "audio/wav" or "audio/x-wav" => ".wav",
        "audio/webm" or "video/webm" => ".webm",
        "image/jpeg" => ".jpg",
        "image/svg+xml" => ".svg",
        "image/vnd.microsoft.icon" or "image/x-icon" => ".ico",
        "video/mp2t" => ".ts",
        "video/quicktime" => ".mov",
        _ when mime.Contains('/') && KindFromExtension("." + mime.Split('/')[1]) == kind => "." + mime.Split('/')[1],
        _ => ".bin"
    };

    private static string SafeStem(string stem)
    {
        var invalid = Path.GetInvalidFileNameChars();
        stem = new string(stem.Select(character => invalid.Contains(character) ? '_' : character).ToArray());
        stem = string.Concat(stem.EnumerateRunes().Take(100)).Trim(' ', '.');
        if (stem.Length == 0) return "download";

        var head = stem.Split('.')[0].ToUpperInvariant();
        if (head is "CON" or "PRN" or "AUX" or "NUL" || (head.Length == 4 &&
            (head.StartsWith("COM", StringComparison.Ordinal) || head.StartsWith("LPT", StringComparison.Ordinal)) &&
            "123456789¹²³".Contains(head[3])))
            return "_" + stem;

        return stem;
    }

}
