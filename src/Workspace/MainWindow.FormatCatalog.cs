using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class MainWindow
{
    private readonly Dictionary<string, FormatEntry> formatDetails = new(StringComparer.Ordinal);
    private IReadOnlyList<FormatEntry>? catalogEntries;
    private CancellationTokenSource? catalogRequest;
    private CancellationTokenSource? formatDetailRequest;
    private string? catalogExecutable;
    private FormatEntry? selectedCatalogEntry;
    private MediaProfile? catalogConversion;

    private void InitializeFormatCatalog()
    {
        AllFormatsNav.Click += async (_, _) => await ShowFormatCatalogAsync();
        FormatSearch.TextChanged += (_, _) => FilterFormatCatalog();
        FormatCatalogList.SelectionChanged += async (_, _) => await SelectCatalogFormatAsync();
        RefreshFormatCatalogButton.Click += async (_, _) => await LoadFormatCatalogAsync(refresh: true);
        UseFormatButton.Click += (_, _) => UseCatalogFormat();
        FormatCommandButton.Click += (_, _) => OpenCatalogCommand();
        Closed += (_, _) =>
        {
            catalogRequest?.Cancel();
            formatDetailRequest?.Cancel();
        };
    }

    private async Task ShowFormatCatalogAsync()
    {
        foreach (var entry in pages)
        {
            entry.Page.Visibility = Visibility.Collapsed;
            entry.Button.Tag = null;
        }

        UpdateConvertNavigation(false);
        AdvancedToolsNav.IsExpanded = true;
        AllFormatsNav.Tag = "Active";
        PageTitle.Text = T("FFmpeg formats");
        PageDescription.Text = T("Browse file formats and choose an output for Convert.");
        FormatCatalogPage.Visibility = Visibility.Visible;
        ChangeDock(dock => dock.ShowPanel("workspace"));
        FilterFormatCatalog();
        await LoadFormatCatalogAsync();
    }

    private void HideFormatCatalog()
    {
        FormatCatalogPage.Visibility = Visibility.Collapsed;
        AllFormatsNav.Tag = null;
        formatDetailRequest?.Cancel();
    }

    private async Task LoadFormatCatalogAsync(bool refresh = false)
    {
        string? executable = FindTool("ffmpeg");
        bool executableChanged = !string.Equals(executable, catalogExecutable, StringComparison.OrdinalIgnoreCase);
        if (!refresh && !executableChanged && (catalogEntries is not null || catalogRequest is not null)) return;

        catalogRequest?.Cancel();
        catalogRequest = null;
        if (executableChanged)
        {
            catalogEntries = null;
            catalogExecutable = executable;
            formatDetails.Clear();
            FormatCatalogList.ItemsSource = null;
            UpdateConvertFormats();
        }
        if (executable is null)
        {
            SetFormatStatus("Choose an FFmpeg executable in Tools to list its formats.");
            return;
        }

        using var request = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        catalogRequest = request;
        SetFormatStatus("Loading formats…");
        try
        {
            var entries = await FormatCatalog.ReadAsync(executable, request.Token);
            if (catalogRequest != request || !IsLoaded) return;
            formatDetailRequest?.Cancel();
            formatDetails.Clear();
            catalogEntries = entries;
            FormatCatalogList.SelectedItem = null;
            FilterFormatCatalog();
            UpdateConvertFormats();
        }
        catch (Exception error) when (IsFormatCatalogError(error))
        {
            if (catalogRequest != request || !IsLoaded) return;
            SetFormatStatus("Could not read FFmpeg's formats.");
            WriteLog(error.Message);
        }
        finally
        {
            if (catalogRequest == request) catalogRequest = null;
        }
    }

    private void FilterFormatCatalog()
    {
        if (catalogEntries is null) return;
        string[] searchTerms = FormatSearch.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var currentName = (FormatCatalogList.SelectedItem as FormatCatalogRow)?.Entry.Name;
        var rows = catalogEntries
            .Where(entry => searchTerms.All(term => MatchesFormat(entry, term)))
            .Select(entry => new FormatCatalogRow(entry, FormatDirection(entry)))
            .ToArray();
        FormatCatalogList.ItemsSource = rows;
        if (currentName is not null)
            FormatCatalogList.SelectedItem = rows.FirstOrDefault(row => row.Entry.Name == currentName);
        FormatCatalogStatus.Text = rows.Length == 0 ? T("No matching formats") : Format("Formats ({0})", rows.Length);
        AnnounceStatus(FormatCatalogStatus);
    }

    private bool MatchesFormat(FormatEntry entry, string term)
    {
        var metadata = formatDetails.GetValueOrDefault(entry.Name, entry);
        string nameTerm = term.TrimStart('.');
        return metadata.Name.Contains(nameTerm, StringComparison.OrdinalIgnoreCase)
            || metadata.Description.Contains(term, StringComparison.OrdinalIgnoreCase)
            || metadata.Extensions.Any(extension => extension.Contains(nameTerm, StringComparison.OrdinalIgnoreCase));
    }

    private void SetFormatStatus(string message)
    {
        FormatCatalogStatus.Text = T(message);
        AnnounceStatus(FormatCatalogStatus);
    }

    private static string FormatDirection(FormatEntry entry) => T(entry.CanRead && entry.CanWrite ? "Read and write"
        : entry.CanWrite ? "Write only" : "Read only");

    private async Task SelectCatalogFormatAsync()
    {
        formatDetailRequest?.Cancel();
        formatDetailRequest = null;
        selectedCatalogEntry = null;
        catalogConversion = null;
        if (FormatCatalogList.SelectedItem is not FormatCatalogRow row || catalogExecutable is not { } executable)
        {
            FormatDetails.Visibility = Visibility.Collapsed;
            return;
        }

        var entry = formatDetails.GetValueOrDefault(row.Entry.Name, row.Entry);
        SetFormatDetails(entry);
        if (entry.HasDetails) return;

        using var request = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        formatDetailRequest = request;
        try
        {
            entry = await FormatCatalog.ReadDetailsAsync(executable, entry, request.Token);
            if (formatDetailRequest != request || FormatCatalogPage.Visibility != Visibility.Visible) return;
            formatDetails[row.Entry.Name] = entry;
            SetFormatDetails(entry);
        }
        catch (Exception error) when (IsFormatCatalogError(error))
        {
            if (formatDetailRequest == request && !request.IsCancellationRequested) WriteLog(error.Message);
        }
        finally
        {
            if (formatDetailRequest == request) formatDetailRequest = null;
        }
    }

    private void SetFormatDetails(FormatEntry entry)
    {
        selectedCatalogEntry = entry;
        catalogConversion = GetCatalogConversion(entry);
        var text = new List<string> { entry.Name, FormatDirection(entry) };
        if (entry.IsDevice) text.Add(T("Device"));
        if (entry.Extensions.Count > 0)
            text.Add(string.Join(", ", entry.Extensions.Select(extension => "." + extension)));
        else if (entry.HasDetails) text.Add(T("No file extension reported"));
        if (entry.CanWrite && catalogConversion is null && entry.HasDetails)
            text.Add(T("This format needs additional FFmpeg arguments."));
        FormatSelectionSummary.Text = string.Join(" · ", text);
        FormatDetails.Visibility = Visibility.Visible;
        UpdateFormatCatalogActions();
    }

    private MediaProfile? GetCatalogConversion(FormatEntry entry)
    {
        if (!entry.HasDetails || !entry.CanWrite || entry.IsDevice || entry.RequiresCustomCommand || entry.Muxer is not { } muxer)
            return null;

        var curated = GetCuratedConvertProfiles(entry.Category).FirstOrDefault(profile => profile.Muxer == muxer
            && profile.Extension.Length > 0
            && (entry.OutputExtensions.Count == 0 || entry.OutputExtensions.Contains(profile.Extension, StringComparer.OrdinalIgnoreCase)));
        return curated ?? BuildCatalogOutputProfile(entry);
    }

    private IEnumerable<MediaProfile> CatalogConvertProfiles(FormatCategory category)
    {
        if (catalogEntries is null) yield break;
        foreach (var row in catalogEntries)
        {
            var entry = formatDetails.GetValueOrDefault(row.Name, row);
            if (entry.Category == category && BuildCatalogOutputProfile(entry) is { } profile)
                yield return profile;
        }
    }

    private MediaProfile? BuildCatalogOutputProfile(FormatEntry entry)
    {
        if (!entry.HasDetails || !entry.CanWrite || entry.IsDevice || entry.RequiresCustomCommand || entry.Muxer is not { } muxer
            || entry.OutputExtensions.FirstOrDefault() is not { } extension || entry.Category == FormatCategory.Other) return null;
        string[] options = entry.Category switch
        {
            FormatCategory.Audio => ["-map", "0:a:0"],
            FormatCategory.Image when muxer == "image2" => ["-map", "0:V:0", "-frames:v", "1", "-update", "1"],
            FormatCategory.Image => ["-map", "0:V:0", "-frames:v", "1"],
            FormatCategory.Subtitles => ["-map", "0:s:0"],
            _ => [],
        };
        if (muxer == "image2" && extension is "j2k" or "j2c")
        {
            if (formatAvailability?.Encoders.Contains("jpeg2000") == false) return null;
            options = [.. options, "-c:v", "jpeg2000", "-format", "j2k"];
        }
        if (muxer == "image2" && extension == "ljpg") options = [.. options, "-pix_fmt", "bgr24"];
        if (muxer == "mpeg1video") options = [.. options, "-r", "25"];
        if (muxer == "rawvideo" && extension == "rgb") options = [.. options, "-pix_fmt", "rgb24"];
        if (muxer == "rawvideo" && extension == "yuv") options = [.. options, "-pix_fmt", "yuv420p"];
        var profile = new MediaProfile($"{extension.ToUpperInvariant()} · {entry.Description}", extension, options, Muxer: muxer);
        return formatAvailability?.Supports(profile) == false ? null : profile;
    }

    private void UseCatalogFormat()
    {
        if (!CanRunToolJob || selectedCatalogEntry is not { } entry || catalogConversion is not { } profile) return;
        ShowConvertCategory(entry.Category, profile);
        ConvertInput.Focus();
    }

    private void OpenCatalogCommand()
    {
        if (!CanRunToolJob || selectedCatalogEntry is not { } entry) return;
        var input = string.IsNullOrWhiteSpace(ConvertInput.Text) ? "input" : ConvertInput.Text.Trim();
        if (entry.Muxer is { } muxer)
        {
            var extension = catalogConversion?.Extension ?? entry.OutputExtensions.FirstOrDefault() ?? "out";
            var options = catalogConversion?.OutputOptions().ToArray() ?? ["-f", muxer];
            OpenCommand("ffmpeg", ["-n", "-i", input, .. options, $"output.{extension}"]);
        }
        else if (entry.Demuxer is { } demuxer)
        {
            OpenCommand("ffmpeg", ["-n", "-f", demuxer, "-i", input, "output.mkv"]);
        }
    }

    private void UpdateFormatCatalogActions()
    {
        UseFormatButton.Visibility = VisibleWhen(catalogConversion is not null);
        UseFormatButton.IsEnabled = CanRunToolJob;
        FormatCommandButton.IsEnabled = CanRunToolJob && selectedCatalogEntry is not null;
    }

    private static bool IsFormatCatalogError(Exception error) => error is IOException or Win32Exception
        or InvalidOperationException or OperationCanceledException or UnauthorizedAccessException;

    private sealed record FormatCatalogRow(FormatEntry Entry, string Direction)
    {
        public string AccessibleName => $"{Entry.Name} · {Entry.Description} · {Direction}";
    }
}

public sealed class LocalizedMediaKind : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => T(value?.ToString() ?? "");

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => Binding.DoNothing;
}
