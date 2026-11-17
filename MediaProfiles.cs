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
