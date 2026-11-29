using System.ComponentModel;
using System.IO;
using System.Windows;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class MainWindow
{
    private bool pickedDownloadType;
    private bool updatingFormatChoices;
    private bool suggestingDownloadType;
    private FormatAvailability? formatAvailability;
    private string? formatToolPath;
    private int formatRevision;
    private string lastPreviewPosition = "Right";

    private static readonly MediaProfile[] SubtitleProfiles =
    [
        new("SRT", "srt", ["-map", "0:s:0", "-c:s", "srt"], Muxer: "srt") { Encoders = ["srt"] },
        new("ASS", "ass", ["-map", "0:s:0", "-c:s", "ass"], Muxer: "ass") { Encoders = ["ass"] },
        new("WebVTT", "vtt", ["-map", "0:s:0", "-c:s", "webvtt"], Muxer: "webvtt") { Encoders = ["webvtt"] },
        new("TTML", "ttml", ["-map", "0:s:0", "-c:s", "ttml"], Muxer: "ttml") { Encoders = ["ttml"] },
    ];

    private static readonly MediaProfile[] DataProfiles =
    [
        new("FFmpeg metadata", "ffmeta", ["-map_metadata", "0"], Muxer: "ffmetadata"),
        new("MD5 checksum", "md5", [], Muxer: "md5"),
        new("Frame MD5", "framemd5", [], Muxer: "framemd5"),
        new("SHA-256 checksum", "sha256", ["-hash", "sha256"], Muxer: "hash"),
        new("CRC checksum", "crc", [], Muxer: "crc"),
    ];

    private void InitializeFormatChoices()
    {
        var kinds = Enum.GetValues<DownloadKind>();
        DownloadKindBox.ItemsSource = kinds;
        DownloadKindBox.SelectedIndex = 0;
        SetConvertCategory(FormatCategory.Video);
        UpdateDownloadFormats();
    }

    private void BindFormatChoices()
    {
        ConvertInput.TextChanged += (_, _) => SuggestOutput();
        ConvertPreset.SelectionChanged += (_, _) =>
        {
            if (!updatingFormatChoices) ConvertFormatChanged();
        };
        ConvertShowCommand.Click += (_, _) => ToggleConversionPreview();
        DownloadUrl.TextChanged += (_, _) =>
        {
            if (pickedDownloadType || SplitLinkEntries(DownloadUrl.Text).Length != 1 || !TryDownloadLink(DownloadUrl.Text, out var link)
                || MediaProfiles.SuggestKind(link.AbsolutePath) is not { } kind) return;
            suggestingDownloadType = true;
            try { DownloadKindBox.SelectedItem = kind; }
            finally { suggestingDownloadType = false; }
        };
        DownloadKindBox.SelectionChanged += (_, _) =>
        {
            if (!suggestingDownloadType) pickedDownloadType = true;
            UpdateDownloadFormats();
        };
        DownloadPreset.SelectionChanged += (_, _) =>
        {
            if (!updatingFormatChoices) UpdateDownloadCustomFields();
        };
        Loaded += async (_, _) => await ReadAvailableFormatsAsync();
    }

    private void SetConvertCategory(FormatCategory category, MediaProfile? profile = null)
    {
        conversionCategory = category;
        UpdateConvertFormats(profile, keepSelection: false);
        if (IsLoaded) _ = LoadFormatCatalogAsync();
    }

    private void UpdateConvertFormats(MediaProfile? preferred = null, bool keepSelection = true)
    {
        var current = ConvertPreset.SelectedItem as MediaProfile;
        var desired = preferred ?? (keepSelection ? current : null);
        var choices = GetGuidedConvertProfiles(conversionCategory);
        var selected = choices.FirstOrDefault(choice => SameConvertProfile(choice, desired));
        if (selected is null && preferred is not null)
            selected = choices.FirstOrDefault(choice => choice.Muxer == preferred.Muxer && choice.Extension == preferred.Extension);
        selected ??= choices.FirstOrDefault();
        updatingFormatChoices = true;
        try
        {
            ConvertPreset.ItemsSource = choices;
            ConvertPreset.SelectedItem = selected;
            ConvertPreset.IsEnabled = selected is not null;
        }
        finally { updatingFormatChoices = false; }
        ConvertFormatChanged(reviseManualPath: !SameConvertProfile(current, selected));
    }

    private IReadOnlyList<MediaProfile> GetGuidedConvertProfiles(FormatCategory category)
    {
        var curated = GetCuratedConvertProfiles(category);
        var keys = curated.Select(profile => (profile.Muxer, profile.Extension)).ToHashSet();
        var discovered = CatalogConvertProfiles(category).Where(profile => keys.Add((profile.Muxer, profile.Extension)));
        return [.. curated.Where(profile => !MediaProfiles.IsCustom(profile)), .. discovered, .. curated.Where(MediaProfiles.IsCustom)];
    }

    private IReadOnlyList<MediaProfile> GetCuratedConvertProfiles(FormatCategory category) => AvailableProfiles(category switch
    {
        FormatCategory.Video => MediaProfiles.ForConvert(DownloadKind.Video),
        FormatCategory.Audio => MediaProfiles.ForConvert(DownloadKind.Audio),
        FormatCategory.Image => MediaProfiles.ForConvert(DownloadKind.Image),
        FormatCategory.Subtitles => SubtitleProfiles,
        _ => DataProfiles,
    });

    private static bool SameConvertProfile(MediaProfile? first, MediaProfile? second) => ReferenceEquals(first, second)
        || (first is not null && second is not null && first.Name == second.Name && first.Extension == second.Extension && first.Muxer == second.Muxer);

    private void ConvertFormatChanged(bool reviseManualPath = true)
    {
        ConvertVideoFilter.IsEnabled = conversionCategory is FormatCategory.Video or FormatCategory.Image;
        UpdateConvertAction();
        if (ConvertPreset.SelectedItem is not MediaProfile profile)
        {
            ConvertFormatHint.Text = T("No guided output formats are available for this file type.");
            ConvertFormatHint.Visibility = Visibility.Visible;
            if (!batchMode) ConvertPreview.Text = "";
            SuggestOutput();
            return;
        }
        if (reviseManualPath && profile.Extension.Length > 0 && !string.IsNullOrWhiteSpace(ConvertOutput.Text)
            && ConvertOutput.Text != suggestedOutput)
        {
            try
            {
                if (!MatchesExtension(ConvertOutput.Text.Trim(), profile.Extension))
                    ConvertOutput.Text = Path.ChangeExtension(ConvertOutput.Text.Trim(), profile.Extension);
            }
            catch (ArgumentException) { }
        }

        ConvertFormatHint.Text = MediaProfiles.IsCustom(profile)
            ? T("Enter a filename with the extension you want. Add FFmpeg arguments under More options if needed.")
            : conversionCategory switch
            {
                FormatCategory.Image => T("For videos, this saves a single frame."),
                FormatCategory.Audio => T("For videos, this saves the audio track."),
                _ => ""
            };
        ConvertFormatHint.Visibility = VisibleWhen(ConvertFormatHint.Text.Length > 0);
        SuggestOutput();
    }

    private static bool MatchesExtension(string filename, string extension)
    {
        var actual = Path.GetExtension(filename).TrimStart('.');
        return actual.Equals(extension, StringComparison.OrdinalIgnoreCase)
            || (extension == "jpg" && actual.Equals("jpeg", StringComparison.OrdinalIgnoreCase))
            || (extension == "tiff" && actual.Equals("tif", StringComparison.OrdinalIgnoreCase));
    }

    private void ToggleConversionPreview()
    {
        if (panelDock is not null)
        {
            ChangeDock(dock => dock.ShowPanel("preview"));
            return;
        }

        string position = appearance.PreviewPosition;
        if (position != "Hidden") lastPreviewPosition = position;
        UpdateAppearance(appearance with { PreviewPosition = position == "Hidden" ? lastPreviewPosition : "Hidden" });
    }

    private IReadOnlyList<MediaProfile> AvailableProfiles(IReadOnlyList<MediaProfile> profiles) =>
        formatAvailability is { } tools ? profiles.Where(tools.Supports).ToArray() : profiles;

    private async Task ReadAvailableFormatsAsync()
    {
        if (!IsLoaded) return;
        var executable = FindTool("ffmpeg");
        if (string.Equals(executable, formatToolPath, StringComparison.OrdinalIgnoreCase))
        {
            _ = LoadFormatCatalogAsync();
            return;
        }
        formatToolPath = executable;
        formatAvailability = null;
        _ = LoadFormatCatalogAsync();
        int revision = ++formatRevision;
        if (executable is null)
        {
            formatAvailability = null;
            UpdateConvertFormats();
            UpdateDownloadFormats();
            RefreshBatchFormats();
            return;
        }

        FormatAvailability? availability = null;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        try
        {
            var muxers = ReadFormatNamesAsync(executable, encoders: false, timeout.Token);
            var encoders = ReadFormatNamesAsync(executable, encoders: true, timeout.Token);
            await Task.WhenAll(muxers, encoders);
            if (muxers.Result is { } supportedMuxers && encoders.Result is { } supportedEncoders)
                availability = new FormatAvailability(supportedMuxers, supportedEncoders);
        }
        catch (Exception error) when (error is IOException or Win32Exception or OperationCanceledException or InvalidOperationException)
        {
            WriteLog(T("Could not check which formats this FFmpeg build supports. Showing the full format list."));
        }

        if (revision != formatRevision || !IsLoaded) return;
        formatAvailability = availability;
        UpdateConvertFormats();
        if (selectedCatalogEntry is { } entry && FormatCatalogPage.Visibility == Visibility.Visible)
            SetFormatDetails(entry);
        UpdateDownloadFormats();
        RefreshBatchFormats();
    }

    private static async Task<HashSet<string>?> ReadFormatNamesAsync(string executable, bool encoders, CancellationToken token)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        var result = await MediaProcess.RunAsync(new ProcessRequest(executable, ["-hide_banner", encoders ? "-encoders" : "-muxers"]), line =>
        {
            var parts = line.Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3 || parts[1] == "=") return;
            bool isEntry = encoders ? parts[0].Length == 6 && (parts[0][0] is 'V' or 'A' or 'S')
                : parts[0][0] == 'E';
            if (isEntry) names.UnionWith(parts[1].Split(','));
        }, null, token);
        return result.ExitCode == 0 ? names : null;
    }

    private sealed record FormatAvailability(HashSet<string> Muxers, HashSet<string> Encoders)
    {
        internal bool Supports(MediaProfile profile) =>
            (profile.Muxer is null || Muxers.Contains(profile.Muxer)) && profile.Encoders.All(Encoders.Contains);
    }
}
