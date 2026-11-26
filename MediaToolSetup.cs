using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;

namespace FFmpegStudio;

internal static class MediaToolSetup
{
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

}
