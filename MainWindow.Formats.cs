using System.ComponentModel;
using System.IO;
using System.Windows;

namespace FFmpegStudio;

public partial class MainWindow
{
    private bool pickedConvertType;
    private bool pickedDownloadType;
    private bool updatingFormatChoices;
    private bool suggestingConvertType;
    private bool suggestingDownloadType;
    private FormatAvailability? formatAvailability;
    private string? formatToolPath;
    private int formatRevision;
    private string lastPreviewPosition = "Right";

    private void InitializeFormatChoices()
    {
        var kinds = Enum.GetValues<DownloadKind>();
        ConvertKindBox.ItemsSource = kinds;
        DownloadKindBox.ItemsSource = kinds;
        ConvertKindBox.SelectedIndex = 0;
        DownloadKindBox.SelectedIndex = 0;
        UpdateConvertFormats();
        UpdateDownloadFormats();
    }

    private void BindFormatChoices()
    {
        ConvertInput.TextChanged += (_, _) =>
        {
            if (!pickedConvertType && MediaProfiles.SuggestKind(ConvertInput.Text.Trim()) is { } kind)
            {
                suggestingConvertType = true;
                try { ConvertKindBox.SelectedItem = kind; }
                finally { suggestingConvertType = false; }
            }
            SuggestOutput();
        };
        ConvertKindBox.SelectionChanged += (_, _) =>
        {
            if (!suggestingConvertType) pickedConvertType = true;
            UpdateConvertFormats();
        };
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

    private void UpdateConvertFormats()
    {
        if (ConvertKindBox.SelectedItem is not DownloadKind kind) return;
        var current = ConvertPreset.SelectedItem as MediaProfile;
        var choices = AvailableProfiles(MediaProfiles.ForConvert(kind));
        updatingFormatChoices = true;
        try
        {
            ConvertPreset.ItemsSource = choices;
            ConvertPreset.SelectedItem = current is not null && choices.Contains(current) ? current : choices[0];
        }
        finally { updatingFormatChoices = false; }
        ConvertFormatChanged(current != ConvertPreset.SelectedItem as MediaProfile);
    }

    private void ConvertFormatChanged(bool reviseManualPath = true)
    {
        if (ConvertPreset.SelectedItem is not MediaProfile profile) return;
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
            ? "Enter a filename with the extension you want. Add FFmpeg arguments under More options if needed."
            : ConvertKindBox.SelectedItem switch
            {
                DownloadKind.Image => "For videos, this saves a single frame.",
                DownloadKind.Audio => "For videos, this saves the audio track.",
                _ => ""
            };
        ConvertFormatHint.Visibility = VisibleWhen(ConvertFormatHint.Text.Length > 0);
        ConvertVideoFilter.IsEnabled = ConvertKindBox.SelectedItem is not DownloadKind.Audio;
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
        var executable = FindTool("ffmpeg");
        if (string.Equals(executable, formatToolPath, StringComparison.OrdinalIgnoreCase)) return;
        formatToolPath = executable;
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
            if (muxers.Result.Count > 0 && encoders.Result.Count > 0)
                availability = new FormatAvailability(muxers.Result, encoders.Result);
        }
        catch (Exception error) when (error is IOException or Win32Exception or OperationCanceledException or InvalidOperationException)
        {
            WriteLog("Could not check which formats this FFmpeg build supports. Showing the full format list.");
        }

        if (revision != formatRevision || !IsLoaded) return;
        formatAvailability = availability;
        UpdateConvertFormats();
        UpdateDownloadFormats();
        RefreshBatchFormats();
    }

    private static async Task<HashSet<string>> ReadFormatNamesAsync(string executable, bool encoders, CancellationToken token)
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
        if (result.ExitCode != 0) names.Clear();
        return names;
    }

    private sealed record FormatAvailability(HashSet<string> Muxers, HashSet<string> Encoders)
    {
        internal bool Supports(MediaProfile profile) =>
            (profile.Muxer is null || Muxers.Contains(profile.Muxer)) && profile.Encoders.All(Encoders.Contains);
    }
}
