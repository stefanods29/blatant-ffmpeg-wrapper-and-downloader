using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace FFmpegStudio;

public partial class MainWindow
{
    private static string SettingsDirectory { get; } =
        Environment.GetEnvironmentVariable("FFMPEG_STUDIO_SETTINGS_DIR") is { Length: > 0 } location
            ? location : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FFmpegStudio");

    private readonly string appearancePath = Path.Combine(SettingsDirectory, "appearance.json");
    private readonly DispatcherTimer appearanceSaveTimer = new() { Interval = TimeSpan.FromMilliseconds(400) };
    private AppearanceSettings appearance = new();
    private IReadOnlyDictionary<string, Color> studioPalette = new Dictionary<string, Color>();
    private bool pendingAppearanceSave;

    private void InitializeAppearance()
    {
        studioPalette = AppearanceSettings.PaletteLabels.Keys.ToDictionary(key => key, key => ((SolidColorBrush)Resources[key]).Color);
        try { appearance = AppearanceSettings.Load(appearancePath); }
        catch (Exception ex) when (AppearanceFileError(ex)) { WriteLog($"Could not load appearance settings. {ex.Message}"); }

        AppearancePage.SettingsChanged += UpdateAppearance;
        AppearancePage.ImportRequested += ImportAppearance;
        AppearancePage.ExportRequested += ExportAppearance;
        AppearancePage.ResetRequested += ResetAppearance;
        appearanceSaveTimer.Tick += (_, _) => SaveAppearance();
        SystemParameters.StaticPropertyChanged += OnContrastChanged;
        SystemEvents.UserPreferenceChanged += OnSystemThemeChanged;
        Closed += (_, _) =>
        {
            SaveAppearance();
            SystemParameters.StaticPropertyChanged -= OnContrastChanged;
            SystemEvents.UserPreferenceChanged -= OnSystemThemeChanged;
        };

        ApplyAppearance();
    }

    private void UpdateAppearance(AppearanceSettings updated)
    {
        appearance = updated.Normalize();
        ApplyAppearance();
        pendingAppearanceSave = true;
        appearanceSaveTimer.Stop();
        appearanceSaveTimer.Start();
    }

    private void ApplyAppearance()
    {
        ApplyPalette();
        double scale = appearance.TextScale / 100;
        double density = appearance.Density switch { "Compact" => -5, "Spacious" => 7, _ => 0 };
        Resources["InterfaceFont"] = ResolveFont(appearance.UiFont, "Segoe UI");
        Resources["CodeFont"] = ResolveFont(appearance.CodeFont, "Cascadia Mono, Consolas");
        Resources["BodySize"] = 13 * scale;
        Resources["SmallSize"] = 12 * scale;
        Resources["BrandSize"] = 15 * scale;
        Resources["TitleSize"] = 27 * scale;
        Resources["SectionSize"] = 17 * scale;
        Resources["CaptionLineHeight"] = 18 * scale;
        Resources["UiRadius"] = new CornerRadius(appearance.CornerRadius);
        Resources["ButtonHeight"] = Math.Max(25, 34 * scale + density);
        Resources["InputHeight"] = Math.Max(26, 35 * scale + density);
        Resources["PrimaryHeight"] = Math.Max(29, 38 * scale + density);
        Resources["NavigationHeight"] = Math.Max(32, 42 * scale + density);
        Resources["QuietHeight"] = Math.Max(24, 28 * scale + density);
        Resources["PanelPadding"] = new Thickness(20 + density, 16 + density, 20 + density, 16 + density);
        Resources["PreviewPadding"] = new Thickness(18 + density, 16 + density, 18 + density, 16 + density);

        SetNavigationLayout(scale);
    }

    private static FontFamily ResolveFont(string requested, string fallback) =>
        requested.IndexOfAny([':', '/', '\\', '#']) < 0 ? new FontFamily(requested) : new FontFamily(fallback);

    private void ApplyPalette()
    {
        string theme = appearance.Theme == "System" ? (WindowsUsesLightTheme() ? "Light" : "Studio") : appearance.Theme;
        var palette = AppearanceSettings.GetPalette(theme, studioPalette).ToDictionary();
        if (theme == "Custom")
        {
            foreach (var (key, value) in appearance.Colors)
                if (AppearanceSettings.TryColor(value, out var color)) palette[key] = color;
        }

        foreach (var (key, color) in palette)
        {
            var actual = SystemParameters.HighContrast ? ContrastBrush(key).Color : color;
            if (Resources[key] is SolidColorBrush existing && existing.Color == actual) continue;
            var brush = new SolidColorBrush(actual);
            brush.Freeze();
            Resources[key] = brush;
        }

        AppearancePage.ShowSettings(appearance, palette);
        foreach (Window window in Application.Current.Windows)
        {
            if (window == this || window.Owner == this) SetTitleBarTheme(window);
        }
    }

    private static SolidColorBrush ContrastBrush(string key) => key switch
    {
        "CanvasBrush" or "RailBrush" or "PanelBrush" or "FieldBrush" or "ActiveBrush" or "HoverBrush" => SystemColors.WindowBrush,
        "AccentBrush" or "AccentHoverBrush" => SystemColors.HighlightBrush,
        "AccentTextBrush" or "FocusOnAccentBrush" => SystemColors.HighlightTextBrush,
        _ => SystemColors.WindowTextBrush,
    };

    private static bool WindowsUsesLightTheme() => Registry.GetValue(
        @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) is 1;

    private void OnContrastChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SystemParameters.HighContrast)) Dispatcher.InvokeAsync(ApplyPalette);
    }

    private void OnSystemThemeChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category is UserPreferenceCategory.Color or UserPreferenceCategory.General or UserPreferenceCategory.VisualStyle)
            Dispatcher.InvokeAsync(ApplyPalette);
    }

    private void SetTitleBarTheme(Window window)
    {
        IntPtr handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero) return;
        Color canvas = ((SolidColorBrush)Resources["CanvasBrush"]).Color;
        double brightness = (0.2126 * canvas.R + 0.7152 * canvas.G + 0.0722 * canvas.B) / 255;
        int enabled = !SystemParameters.HighContrast && brightness < 0.5 ? 1 : 0;
        _ = DwmSetWindowAttribute(handle, 20, ref enabled, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr handle, int attribute, ref int value, int size);

    private void SetNavigationLayout(double scale)
    {
        bool arranged = panelDock is not null;
        bool top = arranged
            ? NavigationRail.ActualWidth > 400 && NavigationRail.ActualHeight is > 0 and < 190
            : appearance.Navigation == "Top";
        bool right = appearance.Navigation == "Right";
        DockPanel.SetDock(NavigationRail, top ? Dock.Top : right ? Dock.Right : Dock.Left);
        double minimumRail = appearance.ShowNavigationIcons ? 140 + 170 * (scale - 1) : 125 * scale;
        NavigationRail.Width = arranged || top ? double.NaN : Math.Max(appearance.NavigationWidth, minimumRail);
        NavigationRail.Padding = top ? new Thickness(14, 8, 14, 8) : new Thickness(16, 24, 16, 18);
        NavigationRail.BorderThickness = top ? new Thickness(0, 0, 0, 1)
            : right ? new Thickness(1, 0, 0, 0) : new Thickness(0, 0, 1, 0);
        DockPanel.SetDock(NavigationBrand, top ? Dock.Left : Dock.Top);
        DockPanel.SetDock(NavigationTools, top ? Dock.Right : Dock.Bottom);
        NavigationBrand.Margin = top ? new Thickness(0, 0, 12, 0) : new Thickness(2, 1, 0, 35);
        NavigationBrand.VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Stretch;
        double railWidth = arranged ? NavigationRail.ActualWidth : NavigationRail.Width;
        NavigationBrandText.Visibility = VisibleWhen(!top && railWidth >= 160 * scale);
        NavigationToolsDivider.Visibility = VisibleWhen(!top);
        ToolStatus.Visibility = VisibleWhen(!top);
        NavigationTools.Margin = top ? new Thickness(10, 0, 0, 0) : new Thickness(3, 0, 3, 1);
        NavigationScroll.HorizontalScrollBarVisibility = top ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
        NavigationScroll.VerticalScrollBarVisibility = top ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto;
        NavigationButtons.Orientation = top ? Orientation.Horizontal : Orientation.Vertical;
        AdvancedNavigationButtons.Orientation = top ? Orientation.Horizontal : Orientation.Vertical;

        foreach (var entry in pages)
        {
            entry.Button.Margin = top ? new Thickness(0, 0, 5, 0) : new Thickness(0, 0, 0, 5);
            if (entry.Button.Content is StackPanel content && content.Children[0] is Viewbox icon && content.Children[1] is TextBlock label)
            {
                icon.Visibility = VisibleWhen(appearance.ShowNavigationIcons);
                label.MaxWidth = top ? double.PositiveInfinity
                    : Math.Max(50, railWidth - (appearance.ShowNavigationIcons ? 92 : 66));
                label.TextTrimming = TextTrimming.CharacterEllipsis;
            }
        }

        int primaryIndex = 0;
        int advancedIndex = 0;
        foreach (string name in appearance.NavigationOrder)
        {
            var button = pages.First(entry => entry.Button.Name == name + "Nav").Button;
            bool primary = AppearanceSettings.IsPrimaryWorkspace(name);
            var group = primary ? NavigationButtons : AdvancedNavigationButtons;
            int index = primary ? primaryIndex++ : advancedIndex++;
            if (group.Children[index] == button) continue;
            group.Children.Remove(button);
            group.Children.Insert(index, button);
        }
    }

    private static Visibility VisibleWhen(bool visible) => visible ? Visibility.Visible : Visibility.Collapsed;

    private void SaveAppearance()
    {
        appearanceSaveTimer.Stop();
        if (!pendingAppearanceSave) return;
        try
        {
            appearance.Save(appearancePath);
            pendingAppearanceSave = false;
        }
        catch (Exception ex) when (AppearanceFileError(ex)) { AppearancePage.SetFeedback($"Could not save appearance settings. {ex.Message}"); }
    }

    private void ImportAppearance()
    {
        var dialog = new OpenFileDialog { Title = "Import appearance profile", Filter = "Appearance profile (*.json)|*.json" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            UpdateAppearance(AppearanceSettings.Load(dialog.FileName, allowMissing: false));
            AppearancePage.SetFeedback($"Imported {Path.GetFileName(dialog.FileName)}.");
            SaveAppearance();
        }
        catch (Exception ex) when (AppearanceFileError(ex)) { AppearancePage.SetFeedback($"Could not import the profile. {ex.Message}"); }
    }

    private void ExportAppearance()
    {
        var dialog = new SaveFileDialog { Title = "Export appearance profile", Filter = "Appearance profile (*.json)|*.json",
            FileName = "blatant ffmpeg wrapper appearance.json" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            appearance.Save(dialog.FileName);
            AppearancePage.SetFeedback($"Exported {Path.GetFileName(dialog.FileName)}.");
        }
        catch (Exception ex) when (AppearanceFileError(ex)) { AppearancePage.SetFeedback($"Could not export the profile. {ex.Message}"); }
    }

    private void ResetAppearance()
    {
        if (MessageBox.Show(this, "Restore the original colors, typography, and layout?", "Reset appearance",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        UpdateAppearance(new AppearanceSettings());
        AppearancePage.SetFeedback("Default appearance restored.");
        SaveAppearance();
    }

    private static bool AppearanceFileError(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException;

}
