using System.IO;

namespace FFmpegStudio;

internal sealed record MediaProfile(
    string Name, string Extension, string[] Options, string? VideoFilter = null, string? Muxer = null)
{
    internal IReadOnlyList<string> Encoders { get; init; } = [];

    public override string ToString() => Name;

    internal IEnumerable<string> OutputOptions(string filter = "")
    {
        string combined = string.Join(',', new[] { filter.Trim(), VideoFilter }.Where(value => !string.IsNullOrEmpty(value)));
        List<string> arguments = [];
        if (combined.Length > 0) arguments.AddRange(["-vf", combined]);
        arguments.AddRange(Options);
        if (Muxer is not null) arguments.AddRange(["-f", Muxer]);
        return arguments;
    }
}

internal static class MediaProfiles
{
    private const string PadEvenDimensions = "pad=ceil(iw/2)*2:ceil(ih/2)*2";
    private const string IconDimensions =
        "scale=w='min(iw,256)':h='min(ih,256)':force_original_aspect_ratio=decrease";
    private const string MobileDimensions =
        "scale=w='max(2,min(iw,640))':h='max(2,min(ih,480))':force_original_aspect_ratio=decrease:force_divisible_by=2";
    private const string PalDvDimensions =
        "scale=768:576:force_original_aspect_ratio=decrease:force_divisible_by=2:reset_sar=1," +
        "pad=768:576:(ow-iw)/2:(oh-ih)/2,scale=720:576,setsar=16/15";

    private static readonly MediaProfile[] VideoFormats =
    [
        Video("MP4 · H.264", "mp4", "mp4", "libx264", "aac",
            ["-pix_fmt", "yuv420p", "-movflags", "+faststart"], PadEvenDimensions),
        Video("MKV · H.264", "mkv", "matroska", "libx264", "aac", ["-pix_fmt", "yuv420p"], PadEvenDimensions),
        Video("WebM · VP9", "webm", "webm", "libvpx-vp9", "libopus", ["-crf", "31", "-b:v", "0"]),
        Video("MOV · H.264", "mov", "mov", "libx264", "aac", ["-pix_fmt", "yuv420p"], PadEvenDimensions),
        Video("AVI · MPEG-4", "avi", "avi", "mpeg4", "libmp3lame", ["-q:v", "4"]),
        Animation("Animated GIF", "gif", "gif", "gif"),
        Video("MP4 · HEVC", "mp4", "mp4", "libx265", "aac",
            ["-pix_fmt", "yuv420p", "-preset", "fast", "-tag:v", "hvc1", "-movflags", "+faststart"], PadEvenDimensions),
        Video("MP4 · AV1", "mp4", "mp4", "libaom-av1", "aac",
            ["-pix_fmt", "yuv420p", "-cpu-used", "6", "-crf", "33", "-b:v", "0", "-movflags", "+faststart"]),
        Video("MOV · ProRes", "mov", "mov", "prores", "pcm_s16le",
            ["-pix_fmt", "yuv422p10le", "-profile:v", "2"], PadEvenDimensions),
        Video("MKV · FFV1", "mkv", "matroska", "ffv1", "flac", ["-level", "3"]),
        Video("WebM · VP8", "webm", "webm", "libvpx", "libvorbis", ["-crf", "15", "-b:v", "1M"]),
        Video("M4V", "m4v", "ipod", "libx264", "aac", ["-pix_fmt", "yuv420p", "-movflags", "+faststart"], PadEvenDimensions),
        Video("WMV", "wmv", "asf", "wmv2", "wmav2",
            ["-pix_fmt", "yuv420p", "-q:v", "4", "-ar", "44100", "-ac", "2"], PadEvenDimensions),
        Video("MPEG", "mpg", "mpeg", "mpeg1video", "mp2",
            ["-pix_fmt", "yuv420p", "-r", "25", "-q:v", "4", "-ar", "44100", "-ac", "2"], PadEvenDimensions),
        Video("MPEG-TS", "ts", "mpegts", "libx264", "aac", ["-pix_fmt", "yuv420p"], PadEvenDimensions),
        Video("M2TS", "m2ts", "mpegts", "libx264", "ac3",
            ["-pix_fmt", "yuv420p", "-ar", "48000", "-mpegts_m2ts_mode", "1"], PadEvenDimensions),
        Video("FLV", "flv", "flv", "flv", "libmp3lame",
            ["-pix_fmt", "yuv420p", "-q:v", "4", "-ar", "44100", "-ac", "2"], PadEvenDimensions),
        Video("F4V", "f4v", "f4v", "libx264", "aac", ["-pix_fmt", "yuv420p", "-movflags", "+faststart"], PadEvenDimensions),
        // The bundled Theora decoder handles all-intra output reliably.
        Video("Ogg Video", "ogv", "ogv", "libtheora", "libvorbis",
            ["-pix_fmt", "yuv420p", "-g", "1", "-q:v", "5"], PadEvenDimensions),
        Video("3GP", "3gp", "3gp", "mpeg4", "aac", ["-pix_fmt", "yuv420p", "-q:v", "4", "-ac", "2"], MobileDimensions),
        Video("3G2", "3g2", "3g2", "mpeg4", "aac", ["-pix_fmt", "yuv420p", "-q:v", "4", "-ac", "2"], MobileDimensions),
        Video("VOB", "vob", "vob", "mpeg2video", "ac3",
            ["-pix_fmt", "yuv420p", "-r", "25", "-q:v", "4", "-ar", "48000"], PadEvenDimensions),
        Video("MXF", "mxf", "mxf", "mpeg2video", "pcm_s16le",
            ["-pix_fmt", "yuv422p", "-r", "25", "-b:v", "25M", "-ar", "48000"], PadEvenDimensions),
        Video("ASF", "asf", "asf", "wmv2", "wmav2",
            ["-pix_fmt", "yuv420p", "-q:v", "4", "-ar", "44100", "-ac", "2"], PadEvenDimensions),
        Video("DV · PAL", "dv", "dv", "dvvideo", "pcm_s16le",
            ["-pix_fmt", "yuv420p", "-r", "25", "-ar", "48000", "-ac", "2", "-af", "apad", "-shortest"], PalDvDimensions),
        Animation("Animated WebP", "webp", "webp", "libwebp_anim", ["-loop", "0"]),
        Animation("Animated PNG", "apng", "apng", "apng", ["-plays", "0"]),
    ];

    private static readonly MediaProfile Remux =
        new("Remux · copy streams to MKV", "mkv", ["-map", "0", "-c", "copy"], Muxer: "matroska");
    private static readonly MediaProfile Original = new("Keep downloaded format", "", []);
    private static readonly MediaProfile Custom = new("Custom format", "", []);
    private static readonly IReadOnlyDictionary<string, DownloadKind> InputKinds = BuildInputKinds();

    internal static IReadOnlyList<MediaProfile> ForConvert(DownloadKind kind) => kind switch
    {
        DownloadKind.Video => [.. VideoFormats, Remux, Custom],
        DownloadKind.Audio => [.. AudioFormats, Custom],
        DownloadKind.Image => [.. ImageFormats, Custom],
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    internal static IReadOnlyList<MediaProfile> ForDownload(DownloadKind kind) => kind switch
    {
        DownloadKind.Video => [.. VideoFormats, Remux, Original, Custom],
        DownloadKind.Audio => [.. AudioFormats, Custom],
        DownloadKind.Image => [.. ImageFormats, Original, Custom],
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    internal static bool KeepsOriginal(MediaProfile profile) => profile == Original;
    internal static bool IsCustom(MediaProfile profile) => profile == Custom;

    private static MediaProfile Video(string name, string extension, string muxer, string videoEncoder,
        string audioEncoder, string[]? options = null, string? filter = null) =>
        new(name, extension, ["-map", "0:V:0", "-map", "0:a:0?", "-c:v", videoEncoder, "-c:a", audioEncoder, .. options ?? []],
            filter, muxer) { Encoders = [videoEncoder, audioEncoder] };

    private static MediaProfile Animation(string name, string extension, string muxer, string encoder, string[]? options = null) =>
        new(name, extension, ["-map", "0:V:0", "-c:v", encoder, .. options ?? []], Muxer: muxer)
        {
            Encoders = [encoder],
        };

    private static MediaProfile Audio(string name, string extension, string muxer, string encoder, string[]? options = null) =>
        new(name, extension, ["-vn", "-sn", "-dn", "-c:a", encoder, .. options ?? []], Muxer: muxer)
        {
            Encoders = [encoder],
        };

    private static MediaProfile Still(string name, string extension, string encoder, string[]? options = null,
        string muxer = "image2", string? filter = null)
    {
        List<string> arguments = ["-an", "-sn", "-dn", "-frames:v", "1", "-c:v", encoder, .. options ?? []];
        if (muxer == "image2") arguments.AddRange(["-update", "1"]);
        return new(name, extension, [.. arguments], filter, muxer) { Encoders = [encoder] };
    }

}
