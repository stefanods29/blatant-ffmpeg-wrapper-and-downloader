using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Media;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

internal sealed record AppearanceSettings
{
    private const int CurrentVersion = 1;

    internal const double MinTextScale = 80;
    internal const double MaxTextScale = 150;
    internal const double MinCornerRadius = 0;
    internal const double MaxCornerRadius = 24;
    internal const double MinNavigationWidth = 140;
    internal const double MaxNavigationWidth = 300;
    internal const double MinPreviewWidth = 25;
    internal const double MaxPreviewWidth = 65;
    internal const double MinActivityHeight = 90;
    internal const double MaxActivityHeight = 360;

    internal static readonly IReadOnlyList<string> Themes = ["Studio", "Light", "Slate", "Amber", "System", "Custom"];
    internal static readonly IReadOnlyList<string> Densities = ["Compact", "Standard", "Spacious"];
    internal static readonly IReadOnlyList<string> NavigationPositions = ["Left", "Right", "Top"];
    internal static readonly IReadOnlyList<string> Workspaces = ["Convert", "Download", "Command", "Inspect", "Reference", "Appearance"];
    internal static readonly IReadOnlyList<string> StartupWorkspaces = ["Convert", "Download", "Command", "Inspect", "Reference", "Appearance", "Last used"];
    internal static readonly IReadOnlyList<string> PreviewPositions = ["Right", "Left", "Hidden"];
    internal static readonly IReadOnlyList<string> ActivityPositions = ["Bottom", "Top", "Hidden"];

    private static readonly PaletteEntry[] PaletteEntries =
    [
        new("CanvasBrush", "Workspace background", 0xF1F5F7, 0x141A26, 0x201813),
        new("RailBrush", "Navigation background", 0xE5EDF0, 0x1C2534, 0x2A2019),
        new("PanelBrush", "Panel background", 0xFFFFFF, 0x232E40, 0x33261C),
        new("FieldBrush", "Input background", 0xF7FAFB, 0x18202D, 0x251A14),
        new("LineBrush", "Control border", 0x70828E, 0x7C8DA7, 0xA8886A),
        new("DividerBrush", "Panel divider", 0xCCD9E0, 0x3A4962, 0x53402F),
        new("TextBrush", "Primary text", 0x18242B, 0xEFF5FF, 0xFFF4E5),
        new("MutedBrush", "Secondary text", 0x4D5F6A, 0xB6C4DD, 0xD9BEA3),
        new("AccentBrush", "Accent", 0x087451, 0xAFC8FF, 0xFFC676),
        new("AccentHoverBrush", "Accent hover", 0x065C41, 0xCBD9FF, 0xFFDAA5),
        new("AccentTextBrush", "Text on accent", 0xFFFFFF, 0x162743, 0x2C1C0E),
        new("ActiveBrush", "Selected background", 0xD7EDE4, 0x2C3E60, 0x48321F),
        new("HoverBrush", "Control hover", 0xE4ECEF, 0x304059, 0x493728),
        new("HoverBorderBrush", "Hover border", 0x536C79, 0xA4B6D2, 0xD0AE8E),
        new("SelectionBorderBrush", "Selection border", 0x428670, 0x91ADE4, 0xCB9860),
        new("FocusOnAccentBrush", "Focus on accent", 0xFFFFFF, 0x162743, 0x2C1C0E),
        new("ScrollThumbBrush", "Scrollbar thumb", 0x748993, 0x8498B5, 0xA78667),
        new("ScrollThumbHoverBrush", "Scrollbar thumb hover", 0x4F6774, 0xB8CBED, 0xDBB993),
        new("ConsoleTextBrush", "Command and log text", 0x354A56, 0xD2DEF4, 0xEBD5BF)
    ];

    internal static readonly IReadOnlyDictionary<string, string> PaletteLabels =
        new ReadOnlyDictionary<string, string>(PaletteEntries.ToDictionary(entry => entry.Key, entry => entry.Label));

    private static readonly JsonSerializerOptions ProfileJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public int Version { get; init; } = CurrentVersion;
    public string Theme { get; init; } = "Studio";
    public string UiFont { get; init; } = "Segoe UI";
    public string CodeFont { get; init; } = "Cascadia Mono, Consolas";
    public double TextScale { get; init; } = 100;
    public string Density { get; init; } = "Standard";
    public double CornerRadius { get; init; } = 3;
    public string Navigation { get; init; } = "Left";
    public double NavigationWidth { get; init; } = 188;
    public bool ShowNavigationIcons { get; init; } = true;
    public string[] NavigationOrder { get; init; } = [.. Workspaces];
    public string StartupWorkspace { get; init; } = "Convert";
    public string PreviewPosition { get; init; } = "Hidden";
    public double PreviewWidth { get; init; } = 40;
    public string ActivityPosition { get; init; } = "Bottom";
    public double ActivityHeight { get; init; } = 142;
    public bool ShowDescriptions { get; init; } = true;
    public bool ShowStatusBar { get; init; } = true;
    public bool WrapLogs { get; init; }
    public bool AutoScroll { get; init; } = true;
    public bool RememberWindow { get; init; }
    public Dictionary<string, string> Colors { get; init; } = new();

    internal AppearanceSettings Normalize()
    {
        var defaults = new AppearanceSettings();
        var colors = new Dictionary<string, string>();
        if (Colors is not null)
        {
            foreach (var (key, value) in Colors)
            {
                var paletteKey = MatchChoice(key, PaletteLabels.Keys);
                if (paletteKey is not null && TryColor(value?.Trim(), out var color))
                    colors[paletteKey] = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            }
        }

        return this with
        {
            Theme = MatchChoice(Theme, Themes) ?? defaults.Theme,
            UiFont = NormalizeFont(UiFont, defaults.UiFont),
            CodeFont = NormalizeFont(CodeFont, defaults.CodeFont),
            TextScale = InRange(TextScale, MinTextScale, MaxTextScale, defaults.TextScale),
            Density = MatchChoice(Density, Densities) ?? defaults.Density,
            CornerRadius = InRange(CornerRadius, MinCornerRadius, MaxCornerRadius, defaults.CornerRadius),
            Navigation = MatchChoice(Navigation, NavigationPositions) ?? defaults.Navigation,
            NavigationWidth = InRange(NavigationWidth, MinNavigationWidth, MaxNavigationWidth, defaults.NavigationWidth),
            NavigationOrder = (NavigationOrder ?? []).Select(item => MatchChoice(item, Workspaces)).OfType<string>()
                .Concat(Workspaces).Distinct(StringComparer.Ordinal).OrderBy(name => !IsPrimaryWorkspace(name)).ToArray(),
            StartupWorkspace = MatchChoice(StartupWorkspace, StartupWorkspaces) ?? defaults.StartupWorkspace,
            PreviewPosition = MatchChoice(PreviewPosition, PreviewPositions) ?? defaults.PreviewPosition,
            PreviewWidth = InRange(PreviewWidth, MinPreviewWidth, MaxPreviewWidth, defaults.PreviewWidth),
            ActivityPosition = MatchChoice(ActivityPosition, ActivityPositions) ?? defaults.ActivityPosition,
            ActivityHeight = InRange(ActivityHeight, MinActivityHeight, MaxActivityHeight, defaults.ActivityHeight),
            Colors = colors
        };
    }

    internal static bool IsPrimaryWorkspace(string name) => name is "Convert" or "Download";

    private static string? MatchChoice(string? input, IEnumerable<string> choices)
    {
        var candidate = input?.Trim();
        return choices.FirstOrDefault(choice => string.Equals(choice, candidate, StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizeFont(string? input, string fallback)
    {
        var candidate = input?.Trim();
        return candidate is { Length: > 0 and <= 180 } && !candidate.Any(char.IsControl) ? candidate : fallback;
    }

    private static double InRange(double value, double minimum, double maximum, double fallback) =>
        double.IsFinite(value) ? Math.Clamp(value, minimum, maximum) : fallback;

    internal static AppearanceSettings Load(string path, bool allowMissing = true)
    {
        try
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            var profile = JsonSerializer.Deserialize<AppearanceSettings>(file, ProfileJson)
                ?? throw new InvalidDataException(T("The appearance profile is empty."));
            profile.CheckVersion();
            return profile.Normalize();
        }
        catch (FileNotFoundException) when (allowMissing) { return new AppearanceSettings(); }
        catch (DirectoryNotFoundException) when (allowMissing) { return new AppearanceSettings(); }
        catch (JsonException exception)
        {
            throw new InvalidDataException(T("The file does not contain a valid appearance profile."), exception);
        }
    }

    internal void Save(string path)
    {
        CheckVersion();
        var fullPath = Path.GetFullPath(path);
        var folder = Path.GetDirectoryName(fullPath)
            ?? throw new ArgumentException(T("Choose a file for the appearance profile."), nameof(path));
        Directory.CreateDirectory(folder);
        var temporaryPath = Path.Combine(folder, $".appearance-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var file = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(file, Normalize(), ProfileJson);
                file.Flush(flushToDisk: true);
            }

            File.Move(temporaryPath, fullPath, overwrite: true);
        }
        finally
        {
            try { File.Delete(temporaryPath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private void CheckVersion()
    {
        if (Version != CurrentVersion)
            throw new InvalidDataException(Format("Appearance profile version {0} is unsupported. This app reads version {1}.", Version, CurrentVersion));
    }

    internal static IReadOnlyDictionary<string, Color> GetPalette(string theme, IReadOnlyDictionary<string, Color> studioPalette)
    {
        Func<PaletteEntry, int>? preset = MatchChoice(theme, Themes) switch
        {
            "Light" => entry => entry.Light,
            "Slate" => entry => entry.Slate,
            "Amber" => entry => entry.Amber,
            _ => null
        };
        if (preset is null) return studioPalette;

        var palette = new Dictionary<string, Color>(studioPalette);
        foreach (var entry in PaletteEntries) palette[entry.Key] = FromRgb(preset(entry));
        return palette;
    }

    internal static bool TryColor(string? value, out Color color)
    {
        if (value is { Length: 7 } && value[0] == '#'
            && int.TryParse(value.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int rgb))
        {
            color = FromRgb(rgb);
            return true;
        }

        color = default;
        return false;
    }

    private static Color FromRgb(int rgb) => Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

    private sealed record PaletteEntry(string Key, string Label, int Light, int Slate, int Amber);
}
