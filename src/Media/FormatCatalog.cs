using System.IO;
using System.Text.RegularExpressions;

namespace FFmpegStudio;

internal enum FormatCategory { Video, Audio, Image, Subtitles, Other }

internal sealed record FormatEntry(
    string Name, string Description, FormatCategory Category, bool CanRead, bool CanWrite,
    IReadOnlyList<string> Extensions, string? VideoCodec = null, string? AudioCodec = null,
    string? SubtitleCodec = null, bool IsDevice = false)
{
    internal string? Demuxer { get; init; } = CanRead ? Name : null;
    internal string? Muxer { get; init; } = CanWrite ? Name : null;
    internal IReadOnlyList<string> OutputExtensions { get; init; } = [];
    internal bool HasDetails { get; init; }
    internal bool RequiresCustomCommand { get; init; }
}

internal static partial class FormatCatalog
{
    private static readonly HashSet<string> ImageFormats = new(StringComparer.Ordinal)
    {
        "alias_pix", "apng", "avif", "brender_pix", "filmstrip", "fits", "frm", "gif", "ico", "image2",
        "image2pipe", "jpegxl_anim", "msp", "txd", "webp"
    };

    private static readonly HashSet<string> SubtitleFormats = new(StringComparer.Ordinal)
    {
        "aqtitle", "ass", "dvbsub", "dvbtxt", "jacosub", "lrc", "mcc", "microdvd", "mpl2", "mpsub",
        "pjs", "rcwt", "realtext", "sami", "scc", "srt", "stl", "subviewer", "subviewer1", "sup",
        "tedcaptions", "ttml", "vobsub", "vplayer", "webvtt"
    };

    private static readonly HashSet<string> AudioFormats = new(StringComparer.Ordinal)
    {
        "aa", "aax", "acm", "act", "adp", "ads", "adts", "adx", "aea", "afc", "aix", "alp", "amr", "amrnb",
        "amrwb", "apac", "apc",
        "apm", "argo_asf", "argo_cvg", "au", "avr", "bfstm", "bit", "boa", "brstm", "codec2raw", "dcstr",
        "derf", "dsf", "dss", "dtshd", "ea_cdata", "epaf", "fsb", "fwse", "g722", "g726", "g726le", "genh", "hcom",
        "ilbc", "ircam", "iss", "kvag", "latm", "lc3", "libgme", "libmodplug", "libopenmpt", "loas", "m4a",
        "mca", "mmf", "mpc", "mpc8", "msf", "mtaf", "musx", "nistsphere", "nsp", "oga", "oma", "osq",
        "pp_bnk", "pvf", "qcp", "redspark", "rka", "rsd", "rso", "s337m", "sbg", "scd", "sdns", "sds", "sdx", "shn",
        "siff", "sln", "sol", "sox", "spdif", "spx", "svag", "svs", "vag", "voc", "vpk", "vqf", "w64",
        "wady", "wavarc", "wsd", "wv", "xa", "xmd", "xvag", "xwma"
    };

    private static readonly HashSet<string> VideoFormats = new(StringComparer.Ordinal)
    {
        "3dostr", "3g2", "3gp", "4xm", "a64", "amv", "anm", "argo_brp", "asf", "asf_o", "asf_stream", "avm2",
        "avs", "bethsoftvid", "bfi", "bink", "bitpacked", "bmv", "c93", "cdg", "cine", "dfa", "dsicin", "dv",
        "dvd", "dvdvideo", "dxa", "ea", "f4v", "film_cpk", "flic", "gxf", "hnm", "hxvs", "idcin", "ifv",
        "imf", "ingenient", "ipmovie", "ipod", "ismv", "ivf", "jv", "kux", "lmlm4", "lvf", "lxf", "matroska",
        "mgsts", "mj2", "mlv", "mm", "mods", "moflex", "mov", "mp4", "mpeg", "mpegts", "mpegtsraw", "mpjpeg",
        "msnwctcp", "mtv", "mv", "mvi", "mxf", "mxf_d10", "mxf_opatom", "mxg", "nc", "nut", "nuv", "obu", "ogg",
        "ogv", "paf", "pdv", "pmp", "psp", "psxstr", "pva", "r3d", "rl2", "rm", "roq", "rpl",
        "sdr2", "sga", "simbiosis_imx", "smjpeg", "smk", "smush", "svcd", "swf", "thp", "tiertexseq", "tmv",
        "ty", "usm", "v210", "v210x", "vc1test", "vcd", "vividas", "vivo", "vmd", "vob", "wc3movie", "webm", "wsvqa",
        "wtv", "xmv", "yop", "yuv4mpegpipe"
    };

    private static readonly HashSet<string> OtherFormats = new(StringComparer.Ordinal)
    {
        "avisynth", "chromaprint", "concat", "crc", "dash", "data", "ffmetadata", "fifo", "framecrc",
        "framehash", "framemd5", "hash", "hds", "hls", "md5", "mkvtimestamp_v2", "null", "rtp", "rtp_mpegts",
        "rtsp", "sap", "sdp", "segment", "smoothstreaming", "ssegment", "stream_segment", "streamhash", "tee",
        "uncodedframecrc", "webm_chunk", "webm_dash_manifest", "whip"
    };

    private static readonly HashSet<string> CustomOutputs = new(StringComparer.Ordinal)
    {
        "dash", "data", "fifo", "hds", "hls", "iamf", "image2", "image2pipe", "mcc", "null", "pdv", "rcwt",
        "rtp", "rtp_mpegts", "rtsp", "sap", "scc", "segment", "smoothstreaming", "ssegment", "stream_segment",
        "tee", "vc1test", "webm_chunk", "webm_dash_manifest", "whip"
    };

    private static readonly Dictionary<string, string> DemuxerAliases = new(StringComparer.Ordinal)
    {
        ["adts"] = "aac", ["asf_stream"] = "asf", ["avif"] = "mov", ["dvd"] = "mpeg", ["f4v"] = "mov",
        ["ipod"] = "mov", ["ismv"] = "mov", ["latm"] = "loas", ["mp2"] = "mp3", ["mpeg1video"] = "mpegvideo", ["mpeg2video"] = "mpegvideo",
        ["mxf_d10"] = "mxf", ["mxf_opatom"] = "mxf", ["oga"] = "ogg", ["ogv"] = "ogg", ["opus"] = "ogg",
        ["psp"] = "mov", ["spx"] = "ogg", ["svcd"] = "mpeg", ["vcd"] = "mpeg", ["vob"] = "mpeg", ["webp"] = "webp_pipe"
    };

    private static readonly Dictionary<string, string> MuxerAliases = new(StringComparer.Ordinal)
    {
        ["aac"] = "adts", ["loas"] = "latm", ["m4a"] = "ipod"
    };

    private static readonly string[] CommonFormatFamilies =
    [
        "aac", "aiff", "asf", "ffmetadata", "h264", "hevc", "hls", "ipod", "ismv", "loas", "m4a", "matroska", "mov",
        "mp2", "mpeg", "mpeg1video", "mpeg2video", "mpegts", "rawvideo", "wav", "webvtt", "yuv4mpegpipe"
    ];

    // The CLI exposes build-specific names and flags in -formats, then extensions and defaults in -h muxer=NAME.
    // https://ffmpeg.org/ffmpeg.html#Generic-options
    internal static async Task<IReadOnlyList<FormatEntry>> ReadAsync(string executable, CancellationToken cancellationToken)
    {
        var formatsTask = ReadLinesAsync(executable, ["-formats"], cancellationToken);
        var codecsTask = ReadCodecsAsync(executable, cancellationToken);
        await Task.WhenAll(formatsTask, codecsTask).ConfigureAwait(false);

        var formatLines = await formatsTask.ConfigureAwait(false);
        var codecs = await codecsTask.ConfigureAwait(false);
        HashSet<string> devices = [];
        if (!formatLines.Any(line => line.Contains("Is a device", StringComparison.Ordinal)))
        {
            var deviceLines = await ReadLinesAsync(executable, ["-devices"], cancellationToken).ConfigureAwait(false);
            devices = ParseFormats(deviceLines, codecs).Keys.ToHashSet(StringComparer.Ordinal);
        }

        var formats = ParseFormats(formatLines, codecs, devices);
        if (formats.Count == 0) throw new InvalidOperationException("FFmpeg returned an empty format list.");

        foreach (var (name, demuxer) in DemuxerAliases)
        {
            if (formats.TryGetValue(name, out var format) && !format.CanRead && formats.TryGetValue(demuxer, out var input)
                && input.CanRead)
            {
                formats[name] = format with { CanRead = true, Demuxer = demuxer };
            }
        }

        foreach (var (name, muxer) in MuxerAliases)
        {
            if (formats.TryGetValue(name, out var format) && !format.CanWrite && formats.TryGetValue(muxer, out var output)
                && output.CanWrite)
            {
                formats[name] = format with { CanWrite = true, Muxer = muxer };
            }
        }

        if (formats.TryGetValue("image2", out var images))
        {
            var imageDetails = await ReadDetailsAsync(executable, images, codecs, cancellationToken).ConfigureAwait(false);
            formats[images.Name] = imageDetails;
            AddImageFiles(formats, codecs, imageDetails);
        }

        await AddCommonAliasesAsync(executable, formats, codecs, cancellationToken).ConfigureAwait(false);

        return formats.Values.OrderBy(format => format.Name, StringComparer.Ordinal).ToArray();
    }

    internal static Task<FormatEntry> ReadDetailsAsync(string executable, FormatEntry entry, CancellationToken cancellationToken) =>
        ReadDetailsAsync(executable, entry, null, cancellationToken);

    private static async Task<FormatEntry> ReadDetailsAsync(string executable, FormatEntry entry,
        IReadOnlyDictionary<string, CodecInfo>? availableCodecs, CancellationToken cancellationToken)
    {
        if (entry.HasDetails) return entry;

        var inputTask = ReadHelpAsync(executable, "demuxer", entry.Demuxer, cancellationToken);
        var outputTask = ReadHelpAsync(executable, "muxer", entry.Muxer, cancellationToken);
        await Task.WhenAll(inputTask, outputTask).ConfigureAwait(false);

        var input = await inputTask.ConfigureAwait(false);
        var output = await outputTask.ConfigureAwait(false);
        var category = entry.Category;
        if (!entry.IsDevice && !OtherFormats.Contains(entry.Name))
        {
            if (category == FormatCategory.Image || output.MimeType?.StartsWith("image/", StringComparison.Ordinal) == true)
                category = FormatCategory.Image;
            else if (output.VideoCodec is not null && category != FormatCategory.Audio)
                category = FormatCategory.Video;
            else if (output.AudioCodec is not null)
                category = FormatCategory.Audio;
            else if (output.SubtitleCodec is not null)
                category = FormatCategory.Subtitles;
        }

        var outputExtensions = output.Extensions;
        if (entry.Muxer != entry.Name && outputExtensions.Contains(entry.Name, StringComparer.OrdinalIgnoreCase))
            outputExtensions = [entry.Name];

        var videoCodec = category == FormatCategory.Audio && entry.Muxer != entry.Name ? null : output.VideoCodec;
        string? primaryCodec = category switch
        {
            FormatCategory.Video or FormatCategory.Image => videoCodec,
            FormatCategory.Audio => output.AudioCodec,
            FormatCategory.Subtitles => output.SubtitleCodec,
            _ => null
        };
        bool needsArguments = entry.RequiresCustomCommand;
        if (!needsArguments && primaryCodec is not null)
        {
            availableCodecs ??= await ReadCodecsAsync(executable, cancellationToken).ConfigureAwait(false);
            needsArguments = availableCodecs.GetValueOrDefault(primaryCodec)?.CanEncode == false;
        }

        return entry with
        {
            Category = category,
            Extensions = outputExtensions.Concat(input.Extensions).Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
            OutputExtensions = outputExtensions,
            VideoCodec = videoCodec,
            AudioCodec = output.AudioCodec,
            SubtitleCodec = output.SubtitleCodec,
            HasDetails = true,
            RequiresCustomCommand = needsArguments
        };
    }

    private static async Task AddCommonAliasesAsync(string executable, Dictionary<string, FormatEntry> formats,
        IReadOnlyDictionary<string, CodecInfo> codecs, CancellationToken cancellationToken)
    {
        var families = new List<FormatEntry>();
        foreach (var chunk in CommonFormatFamilies.Where(formats.ContainsKey).Chunk(4))
        {
            var details = await Task.WhenAll(chunk.Select(name => ReadDetailsAsync(executable, formats[name], codecs, cancellationToken)))
                .ConfigureAwait(false);
            foreach (var family in details) formats[family.Name] = family;
            families.AddRange(details);
        }

        foreach (var family in families)
            foreach (var extension in family.OutputExtensions)
                formats.TryAdd(extension, ForExtension(family, extension, write: true));

        foreach (var family in families)
        {
            if (!family.CanRead) continue;
            foreach (var extension in family.Extensions)
            {
                // Matroska's FFmpeg muxer advertises .mkv while the same container also carries these stream types.
                bool matroskaStream = family.Muxer == "matroska" && extension is "mka" or "mks";
                formats.TryAdd(extension, ForExtension(family, extension, matroskaStream));
            }
        }
    }

    private static FormatEntry ForExtension(FormatEntry family, string extension, bool write)
    {
        var (category, description) = extension switch
        {
            "heic" or "heif" => (FormatCategory.Image, "High Efficiency Image File Format"),
            "m4a" or "m4b" => (FormatCategory.Audio, "MPEG-4 audio"),
            "isma" => (FormatCategory.Audio, "Smooth Streaming audio"),
            "mka" => (FormatCategory.Audio, "Matroska audio"),
            "mks" => (FormatCategory.Subtitles, "Matroska subtitles"),
            "wma" => (FormatCategory.Audio, "Windows Media Audio"),
            "wmv" => (FormatCategory.Video, "Windows Media Video"),
            _ => (family.Category, family.Description)
        };

        return family with
        {
            Name = extension,
            Description = description,
            Category = category,
            CanWrite = write,
            Muxer = write ? family.Muxer : null,
            Extensions = [extension],
            OutputExtensions = write ? [extension] : [],
            VideoCodec = write && category is FormatCategory.Video or FormatCategory.Image ? family.VideoCodec : null,
            AudioCodec = write && category is FormatCategory.Video or FormatCategory.Audio ? family.AudioCodec : null,
            SubtitleCodec = write && category is FormatCategory.Video or FormatCategory.Subtitles ? family.SubtitleCodec : null,
            RequiresCustomCommand = family.RequiresCustomCommand || extension == "aifc"
        };
    }

    private static Dictionary<string, FormatEntry> ParseFormats(
        IEnumerable<string> lines, IReadOnlyDictionary<string, CodecInfo> codecs, HashSet<string>? devices = null)
    {
        var formats = new Dictionary<string, FormatEntry>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var match = FormatLine().Match(line);
            if (!match.Success) continue;

            bool read = match.Groups[1].Value == "D";
            bool write = match.Groups[2].Value == "E";
            if (!read && !write) continue;

            string description = match.Groups[5].Value.Trim();
            foreach (var name in match.Groups[4].Value.Split(','))
            {
                formats.TryGetValue(name, out var existing);
                bool isDevice = match.Groups[3].Length > 0 || devices?.Contains(name) == true || existing?.IsDevice == true;
                string label = (existing?.CanWrite == true && !write ? existing.Description : description).Trim();
                if (label.Length == 0) label = name;

                formats[name] = new FormatEntry(name, label, Classify(name, label, isDevice, codecs),
                    read || existing?.CanRead == true, write || existing?.CanWrite == true, [], IsDevice: isDevice)
                {
                    RequiresCustomCommand = isDevice || CustomOutputs.Contains(name)
                };
            }
        }
        return formats;
    }

    // Older FFmpeg releases use two flags and list devices separately. New releases add a third flag.
    [GeneratedRegex(@"^ ([D .])([E .])(d?)\s+([A-Za-z0-9_,-]+)(?:\s+(.*))?$")]
    private static partial Regex FormatLine();

    private static async Task<IReadOnlyDictionary<string, CodecInfo>> ReadCodecsAsync(string executable, CancellationToken cancellationToken)
    {
        var codecs = new Dictionary<string, CodecInfo>(StringComparer.Ordinal);
        var lines = await ReadLinesAsync(executable, ["-codecs"], cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            var parts = line.Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3 || parts[0].Length != 6 || parts[1] == "=") continue;

            codecs[parts[1]] = new CodecInfo(parts[0][2], parts[0][0] == 'D', parts[0][1] == 'E', parts[2]);
        }
        return codecs;
    }

    private static FormatCategory Classify(string name, string description, bool isDevice, IReadOnlyDictionary<string, CodecInfo> codecs)
    {
        if (isDevice || OtherFormats.Contains(name)) return FormatCategory.Other;
        if (ImageFormats.Contains(name) || name.EndsWith("_pipe", StringComparison.Ordinal)
            || description.Contains("image", StringComparison.OrdinalIgnoreCase)) return FormatCategory.Image;
        if (SubtitleFormats.Contains(name) || description.Contains("subtitle", StringComparison.OrdinalIgnoreCase)
            || description.Contains("caption", StringComparison.OrdinalIgnoreCase)) return FormatCategory.Subtitles;
        if (AudioFormats.Contains(name)) return FormatCategory.Audio;
        if (VideoFormats.Contains(name)) return FormatCategory.Video;

        return codecs.GetValueOrDefault(name)?.Kind switch
        {
            'V' => FormatCategory.Video,
            'A' => FormatCategory.Audio,
            'S' => FormatCategory.Subtitles,
            _ when description.Contains("video", StringComparison.OrdinalIgnoreCase) => FormatCategory.Video,
            _ when description.Contains("audio", StringComparison.OrdinalIgnoreCase)
                || description.StartsWith("PCM ", StringComparison.OrdinalIgnoreCase) => FormatCategory.Audio,
            _ => FormatCategory.Other
        };
    }

    private static void AddImageFiles(Dictionary<string, FormatEntry> formats, IReadOnlyDictionary<string, CodecInfo> codecs, FormatEntry images)
    {
        foreach (var extension in images.OutputExtensions)
        {
            // AVIF uses its own container muxer. .Y images use separate files for the color planes.
            if (extension == "avif" || formats.ContainsKey(extension)) continue;

            string codecName = ImageCodecName(extension);
            var codec = codecs.GetValueOrDefault(codecName);
            string? pipeDemuxer = formats.GetValueOrDefault(ImagePipeName(codecName))?.Demuxer;
            bool read = codecName == "ljpeg" ? codecs.GetValueOrDefault("mjpeg")?.CanDecode == true : codec?.CanDecode == true;
            string? demuxer = read ? pipeDemuxer ?? images.Demuxer : null;
            bool write = images.CanWrite && (codec?.CanEncode ?? true);

            formats[extension] = new FormatEntry(extension, codec?.Description.Split(" (encoders:", 2)[0]
                .Split(" (decoders:", 2)[0] ?? $"{extension.ToUpperInvariant()} image", FormatCategory.Image,
                demuxer is not null, write, [extension], VideoCodec: codec?.CanEncode == true ? codecName : null)
            {
                Demuxer = demuxer,
                Muxer = write ? images.Muxer : null,
                OutputExtensions = write ? [extension] : [],
                HasDetails = true,
                RequiresCustomCommand = extension == "y"
            };
        }

        foreach (string extension in new[] { "cri", "dds", "pgx", "psd", "svg", "xpm" })
        {
            if (formats.TryGetValue(extension + "_pipe", out var pipe) && pipe.CanRead)
                formats.TryAdd(extension, ForExtension(pipe, extension, write: false) with { HasDetails = true });
        }
    }

    private static string ImageCodecName(string extension) => extension switch
    {
        "jpeg" or "jpg" => "mjpeg",
        "j2c" or "j2k" or "jp2" => "jpeg2000",
        "tif" => "tiff",
        "tga" => "targa",
        "jls" => "jpegls",
        "jxl" => "jpegxl",
        "jxs" => "jpegxs",
        "ljpg" => "ljpeg",
        "sun" or "ras" or "rs" or "im1" or "im8" or "im24" or "sunras" => "sunrast",
        "pix" => "alias_pix",
        "hdr" => "radiance_hdr",
        "y" => "rawvideo",
        _ => extension
    };

    private static string ImagePipeName(string codecName) => (codecName switch
    {
        "mjpeg" or "ljpeg" => "jpeg",
        "jpeg2000" => "j2k",
        "radiance_hdr" => "hdr",
        _ => codecName
    }) + "_pipe";

    private static async Task<FormatHelp> ReadHelpAsync(string executable, string direction, string? name, CancellationToken cancellationToken)
    {
        if (name is null) return new FormatHelp([], null, null, null, null);

        var lines = await ReadLinesAsync(executable, ["-h", $"{direction}={name}"], cancellationToken).ConfigureAwait(false);
        var extensions = FormatHelpValue(lines, "Common extensions: ")?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
        return new FormatHelp(extensions, FormatHelpValue(lines, "Mime type: "),
            FormatHelpValue(lines, "Default video codec: "), FormatHelpValue(lines, "Default audio codec: "),
            FormatHelpValue(lines, "Default subtitle codec: "));
    }

    private static string? FormatHelpValue(IEnumerable<string> lines, string label)
    {
        foreach (var line in lines)
        {
            string value = line.Trim();
            if (value.StartsWith(label, StringComparison.Ordinal)) return value[label.Length..].TrimEnd('.');
        }
        return null;
    }

    private static async Task<IReadOnlyList<string>> ReadLinesAsync(string executable, string[] args, CancellationToken cancellationToken)
    {
        var lines = new List<string>();
        var result = await MediaProcess.RunAsync(new ProcessRequest(executable, ["-hide_banner", .. args]),
            lines.Add, null, cancellationToken).ConfigureAwait(false);
        if (result.ExitCode != 0) throw new IOException($"FFmpeg could not read format information (exit code {result.ExitCode}).");
        return lines;
    }

    private sealed record CodecInfo(char Kind, bool CanDecode, bool CanEncode, string Description);
    private sealed record FormatHelp(string[] Extensions, string? MimeType, string? VideoCodec, string? AudioCodec, string? SubtitleCodec);
}
