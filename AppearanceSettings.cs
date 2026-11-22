using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Media;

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

}
