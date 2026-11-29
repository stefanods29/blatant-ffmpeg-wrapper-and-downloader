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
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class MainWindow
{
    private static string SettingsDirectory { get; } =
        Environment.GetEnvironmentVariable("FFMPEG_STUDIO_SETTINGS_DIR") is { Length: > 0 } location
            ? location : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FFmpegStudio");

    private readonly string appearancePath = Path.Combine(SettingsDirectory, "appearance.json");
    private readonly string workspacePath = Path.Combine(SettingsDirectory, "workspace.json");
    private readonly DispatcherTimer appearanceSaveTimer = new() { Interval = TimeSpan.FromMilliseconds(400) };
    private AppearanceSettings appearance = new();
    private IReadOnlyDictionary<string, Color> studioPalette = new Dictionary<string, Color>();
    private bool pendingAppearanceSave;

    private void InitializeAppearance()
    {
        studioPalette = AppearanceSettings.PaletteLabels.Keys.ToDictionary(key => key, key => ((SolidColorBrush)Resources[key]).Color);
        try { appearance = AppearanceSettings.Load(appearancePath); }
        catch (Exception ex) when (AppearanceFileError(ex)) { WriteLog(Format("Could not load appearance settings. {0}", ex.Message)); }

        AppearancePage.SettingsChanged += UpdateAppearance;
        AppearancePage.ImportRequested += ImportAppearance;
        AppearancePage.ExportRequested += ExportAppearance;
        AppearancePage.ResetRequested += ResetAppearance;
        appearanceSaveTimer.Tick += (_, _) => SaveAppearance();
        ActivityDivider.DragCompleted += (_, _) => Dispatcher.InvokeAsync(SaveActivityHeight, DispatcherPriority.Loaded);
        ActivityDivider.KeyUp += (_, e) =>
        {
            if (e.Key is Key.Up or Key.Down) SaveActivityHeight();
        };
        WorkArea.SizeChanged += (_, _) => SetActivityLayout();
        WorkspaceHeader.SizeChanged += (_, _) => SetActivityLayout();
        StatusDock.SizeChanged += (_, _) => SetActivityLayout();
        ConvertPage.SizeChanged += (_, _) => SetPreviewLayout();
        SystemParameters.StaticPropertyChanged += OnContrastChanged;
        SystemEvents.UserPreferenceChanged += OnSystemThemeChanged;
        Closed += (_, _) =>
        {
            SaveAppearance();
            SystemParameters.StaticPropertyChanged -= OnContrastChanged;
            SystemEvents.UserPreferenceChanged -= OnSystemThemeChanged;
        };

        ApplyAppearance();
        RestoreWorkspace();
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
        SetPreviewLayout();
        SetActivityLayout();
        AppearancePage.SetDockingMode(panelDock is not null);
        PageDescription.Visibility = VisibleWhen(appearance.ShowDescriptions);
        StatusDock.Visibility = VisibleWhen(appearance.ShowStatusBar);
        ActivityLog.TextWrapping = appearance.WrapLogs ? TextWrapping.Wrap : TextWrapping.NoWrap;
        ActivityLog.HorizontalScrollBarVisibility = appearance.WrapLogs ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto;
        UpdateHeaderJobControls();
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
        UpdateDockTheme();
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
        if (top && ConvertNavigationButtons.Orientation != Orientation.Horizontal) ConvertNav.IsExpanded = false;
        ConvertNavigationButtons.Orientation = top ? Orientation.Horizontal : Orientation.Vertical;

        foreach (var entry in pages)
        {
            entry.Button.Margin = top ? new Thickness(0, 0, 5, 0) : new Thickness(0, 0, 0, 5);
            if (entry.Button is Button { Content: StackPanel content } && content.Children[0] is Viewbox icon && content.Children[1] is TextBlock label)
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

    private void SetPreviewLayout()
    {
        string previewPosition = appearance.PreviewPosition;
        if (previewPosition != "Hidden") lastPreviewPosition = previewPosition;
        ConvertShowCommand.Content = panelDock is not null || previewPosition == "Hidden"
            ? T("Show command preview") : T("Hide command preview");
        if (panelDock is not null)
        {
            ConvertFirstColumn.Width = new GridLength(1, GridUnitType.Star);
            ConvertSecondColumn.Width = new GridLength(0);
            ConvertAccessoryRow.Height = GridLength.Auto;
            Grid.SetColumn(ConvertForm, 0);
            CompactConvertActions.Visibility = Visibility.Visible;
            MoveConvertControl(ConvertRun, CompactConvertRunHost);
            MoveConvertControl(ConvertPreviewActions, (Grid)ConvertRunHost.Parent);
            ConvertPreviewActions.Margin = new Thickness(-5, 7, 0, 0);
            ConvertCommandPane.Padding = new Thickness(12);
            ConvertCommandPane.BorderThickness = new Thickness(0);
            ConvertCommandPane.Visibility = Visibility.Visible;
            ConvertPreviewTitle.Visibility = Visibility.Collapsed;
            ConvertPreview.Visibility = Visibility.Visible;
            ConvertPreviewActions.Visibility = VisibleWhen(!batchMode);
            return;
        }

        bool hidden = appearance.PreviewPosition == "Hidden" || batchMode;
        bool left = appearance.PreviewPosition == "Left";
        double preview = appearance.PreviewWidth;
        double scale = appearance.TextScale / 100;
        double width = ConvertPage.ActualWidth;
        double height = ConvertPage.ActualHeight;
        bool narrow = width > 0 && width < 480 * Math.Max(1, scale);
        bool shortPane = height > 0 && height < 180 * scale;
        bool stack = !hidden && (narrow || shortPane);
        bool fullWidth = hidden || stack;
        if (!fullWidth && width > 0)
            preview = Math.Clamp(preview, 168 * scale / width * 100, 100 - 300 * scale / width * 100);

        ConvertFirstColumn.Width = new GridLength(fullWidth ? 100 : left ? preview : 100 - preview, GridUnitType.Star);
        ConvertSecondColumn.Width = new GridLength(fullWidth ? 0 : left ? 100 - preview : preview, GridUnitType.Star);
        ConvertAccessoryRow.Height = stack ? new GridLength(Math.Max(64, Math.Min(105 * scale, height * 0.36))) : GridLength.Auto;
        Grid.SetColumn(ConvertForm, !fullWidth && left ? 1 : 0);
        Grid.SetColumn(ConvertCommandPane, fullWidth || left ? 0 : 1);
        Grid.SetRow(ConvertCommandPane, fullWidth ? 1 : 0);
        ConvertCommandPane.BorderThickness = fullWidth ? new Thickness(0, 1, 0, 0)
            : left ? new Thickness(0, 0, 1, 0) : new Thickness(1, 0, 0, 0);
        ConvertCommandPane.Padding = stack ? new Thickness(12, 6, 12, 6) : (Thickness)Resources["PreviewPadding"];
        ConvertCommandPane.Visibility = VisibleWhen(!hidden);
        ConvertPreviewTitle.Visibility = VisibleWhen(!fullWidth);
        ConvertPreview.Visibility = VisibleWhen(!hidden);
        ConvertPreviewActions.Visibility = VisibleWhen(!hidden);
        CompactConvertActions.Visibility = VisibleWhen(fullWidth);
        MoveConvertControl(ConvertRun, fullWidth ? CompactConvertRunHost : ConvertRunHost);
        MoveConvertControl(ConvertPreviewActions, fullWidth ? CompactConvertPreviewActionsHost : (Grid)ConvertRunHost.Parent);
        ConvertPreviewActions.Margin = fullWidth ? new Thickness() : new Thickness(-5, 7, 0, 12);
    }

    private static void MoveConvertControl(FrameworkElement control, Grid destination)
    {
        if (control.Parent == destination) return;
        if (control.Parent is Panel panel) panel.Children.Remove(control);
        destination.Children.Add(control);
    }

    private void SetActivityLayout()
    {
        if (panelDock is not null)
        {
            ActivityDock.Visibility = Visibility.Visible;
            ActivityDock.BorderThickness = new Thickness(0);
            return;
        }

        bool top = appearance.ActivityPosition == "Top";
        bool hidden = appearance.ActivityPosition == "Hidden";
        Grid.SetRow(Workspaces, top ? 3 : 1);
        Grid.SetRow(ActivityDock, top ? 1 : 3);
        var activity = top ? UpperWorkRow : LowerWorkRow;
        var workspace = top ? LowerWorkRow : UpperWorkRow;
        double scale = appearance.TextScale / 100;
        double header = Math.Max(WorkspaceHeader.ActualHeight, (appearance.ShowDescriptions ? 66 : 40) * scale) + 39;
        double status = appearance.ShowStatusBar ? Math.Max(StatusDock.ActualHeight, 34) : 0;
        double client = WorkArea.ActualHeight > 0 ? WorkArea.ActualHeight : Height - 40;
        double maxActivity = client - header - status - 8 - Math.Max(300, 200 * scale);
        workspace.MaxHeight = double.PositiveInfinity;
        workspace.MinHeight = 0;
        workspace.Height = new GridLength(1, GridUnitType.Star);
        activity.MinHeight = hidden ? 0 : AppearanceSettings.MinActivityHeight;
        activity.MaxHeight = hidden ? 0 : Math.Clamp(maxActivity,
            AppearanceSettings.MinActivityHeight, AppearanceSettings.MaxActivityHeight);
        activity.Height = new GridLength(hidden ? 0 : Math.Min(activity.MaxHeight, appearance.ActivityHeight));
        ActivityDock.Visibility = VisibleWhen(!hidden);
        ActivityDivider.Visibility = VisibleWhen(!hidden);
        ActivityDividerRow.Height = new GridLength(hidden ? 0 : 8);
        ActivityDock.BorderThickness = top ? new Thickness(0, 0, 0, 1) : new Thickness(0, 1, 0, 0);
    }

    private void SaveActivityHeight()
    {
        if (ActivityDock.IsVisible && ActivityDock.ActualHeight >= AppearanceSettings.MinActivityHeight)
            UpdateAppearance(appearance with { ActivityHeight = Math.Round(ActivityDock.ActualHeight) });
    }

    private void UpdateHeaderJobControls()
    {
        HeaderStopButton.Visibility = VisibleWhen(job is not null && (appearance.ActivityPosition == "Hidden" || panelDock is not null));
        HeaderStopButton.IsEnabled = StopButton.IsEnabled;
        HeaderJobStatus.Visibility = VisibleWhen(!appearance.ShowStatusBar && showJobStatusInHeader);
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
        catch (Exception ex) when (AppearanceFileError(ex)) { AppearancePage.SetFeedback(Format("Could not save appearance settings. {0}", ex.Message)); }
    }

    private void ImportAppearance()
    {
        var dialog = new OpenFileDialog { Title = T("Import appearance profile"), Filter = $"{T("Appearance profile")} (*.json)|*.json" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            UpdateAppearance(AppearanceSettings.Load(dialog.FileName, allowMissing: false));
            AppearancePage.SetFeedback(Format("Imported {0}.", Path.GetFileName(dialog.FileName)));
            SaveAppearance();
        }
        catch (Exception ex) when (AppearanceFileError(ex)) { AppearancePage.SetFeedback(Format("Could not import the profile. {0}", ex.Message)); }
    }

    private void ExportAppearance()
    {
        var dialog = new SaveFileDialog { Title = T("Export appearance profile"), Filter = $"{T("Appearance profile")} (*.json)|*.json",
            FileName = "blatant ffmpeg wrapper appearance.json" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            appearance.Save(dialog.FileName);
            AppearancePage.SetFeedback(Format("Exported {0}.", Path.GetFileName(dialog.FileName)));
        }
        catch (Exception ex) when (AppearanceFileError(ex)) { AppearancePage.SetFeedback(Format("Could not export the profile. {0}", ex.Message)); }
    }

    private void ResetAppearance()
    {
        if (MessageBox.Show(this, T("Restore the original colors, typography, and layout?"), T("Reset appearance"),
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        UpdateAppearance(new AppearanceSettings());
        AppearancePage.SetFeedback(T("Default appearance restored."));
        SaveAppearance();
    }

    private void RestoreWorkspace()
    {
        WorkspaceState? state = null;
        try
        {
            if (File.Exists(workspacePath)) state = JsonSerializer.Deserialize<WorkspaceState>(File.ReadAllText(workspacePath));
        }
        catch (Exception ex) when (AppearanceFileError(ex) || ex is JsonException) { WriteLog(Format("Could not restore the workspace. {0}", ex.Message)); }

        string? target = appearance.StartupWorkspace == "Last used" ? state?.Page : appearance.StartupWorkspace;
        if (appearance.StartupWorkspace == "Last used" && target == "Convert"
            && state?.ConvertCategory is { } category && Enum.IsDefined(category))
            ShowConvertCategory(category);
        else
            ShowPage(pages.FirstOrDefault(entry => entry.Button.Name == target + "Nav").Page ?? ConvertPage);

        if (!appearance.RememberWindow || state is not { Width: >= 820, Height: >= 620 } previous) return;
        var desktops = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
        if (!double.IsFinite(previous.Left) || !double.IsFinite(previous.Top) || !double.IsFinite(previous.Width)
            || !double.IsFinite(previous.Height) || !desktops.Contains(new Point(previous.Left + 80, previous.Top + 30))) return;

        WindowStartupLocation = WindowStartupLocation.Manual;
        Left = previous.Left;
        Top = previous.Top;
        Width = Math.Min(previous.Width, desktops.Width);
        Height = Math.Min(previous.Height, desktops.Height);
        WindowState = previous.Maximized ? WindowState.Maximized : WindowState.Normal;
    }

    private void SaveWorkspace()
    {
        var current = pages.FirstOrDefault(entry => entry.Page.Visibility == Visibility.Visible);
        string name = current.Button is { } button ? button.Name[..^3] : "Convert";
        var bounds = RestoreBounds;
        var state = appearance.RememberWindow && !bounds.IsEmpty
            ? new WorkspaceState(name, bounds.Left, bounds.Top, bounds.Width, bounds.Height, WindowState == WindowState.Maximized, conversionCategory)
            : new WorkspaceState(name, 0, 0, 0, 0, false, conversionCategory);
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            File.WriteAllText(workspacePath, JsonSerializer.Serialize(state));
        }
        catch (Exception ex) when (AppearanceFileError(ex)) { WriteLog(ex.Message); }
    }

    private static bool AppearanceFileError(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException;

    private sealed record WorkspaceState(string Page, double Left, double Top, double Width, double Height, bool Maximized,
        FormatCategory? ConvertCategory = null);
}
