using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class AppearanceEditor : UserControl
{
    private static readonly (string Foreground, string Background, string Description, double Minimum)[] ContrastChecks =
    [
        ("TextBrush", "CanvasBrush", "workspace text", 4.5),
        ("TextBrush", "PanelBrush", "panel text", 4.5),
        ("TextBrush", "FieldBrush", "input text", 4.5),
        ("MutedBrush", "RailBrush", "navigation text", 4.5),
        ("MutedBrush", "PanelBrush", "secondary text", 4.5),
        ("AccentBrush", "ActiveBrush", "selected navigation text", 4.5),
        ("AccentTextBrush", "AccentBrush", "primary button text", 4.5),
        ("ConsoleTextBrush", "FieldBrush", "log text", 4.5),
        ("LineBrush", "FieldBrush", "input borders", 3),
        ("LineBrush", "PanelBrush", "button borders", 3),
        ("AccentBrush", "PanelBrush", "keyboard focus outline", 3),
        ("ScrollThumbBrush", "FieldBrush", "scrollbar thumb", 3)
    ];
    private readonly Dictionary<string, PaletteRow> paletteRows = new(StringComparer.Ordinal);
    private readonly int[] pickerCustomColors = Enumerable.Repeat(0xFFFFFF, 16).ToArray();
    private IReadOnlyDictionary<string, Color> palette = new Dictionary<string, Color>();
    private AppearanceSettings current = new();
    private string? displayedTheme;
    private bool synchronizing;

    internal event Action<AppearanceSettings>? SettingsChanged;
    internal event Action? ImportRequested;
    internal event Action? ExportRequested;
    internal event Action? ResetRequested;

    public AppearanceEditor()
    {
        InitializeComponent();

        SetChoices(ThemeChoice, AppearanceSettings.Themes);
        SetChoices(DensityChoice, AppearanceSettings.Densities);
        SetChoices(NavigationChoice, AppearanceSettings.NavigationPositions);
        SetChoices(StartupWorkspaceChoice, AppearanceSettings.StartupWorkspaces);
        SetChoices(PreviewPositionChoice, AppearanceSettings.PreviewPositions);
        SetChoices(ActivityPositionChoice, AppearanceSettings.ActivityPositions);

        string[] fonts = Fonts.SystemFontFamilies.Select(font => font.Source)
            .Append(current.UiFont).Append(current.CodeFont)
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(font => font, StringComparer.CurrentCultureIgnoreCase).ToArray();
        UiFontChoice.ItemsSource = fonts;
        CodeFontChoice.ItemsSource = fonts;

        WatchChoice(ThemeChoice, EditTheme);
        WatchChoice(UiFontChoice, value => current with { UiFont = value });
        WatchChoice(CodeFontChoice, value => current with { CodeFont = value });
        WatchChoice(DensityChoice, value => current with { Density = value });
        WatchChoice(NavigationChoice, value => current with { Navigation = value });
        WatchChoice(StartupWorkspaceChoice, value => current with { StartupWorkspace = value });
        WatchChoice(PreviewPositionChoice, value => current with { PreviewPosition = value });
        WatchChoice(ActivityPositionChoice, value => current with { ActivityPosition = value });

        WatchRange(TextScaleSlider, AppearanceSettings.MinTextScale, AppearanceSettings.MaxTextScale, value => current with { TextScale = value });
        WatchRange(CornerRadiusSlider, AppearanceSettings.MinCornerRadius, AppearanceSettings.MaxCornerRadius, value => current with { CornerRadius = value });
        WatchRange(NavigationWidthSlider, AppearanceSettings.MinNavigationWidth, AppearanceSettings.MaxNavigationWidth, value => current with { NavigationWidth = value });
        WatchRange(PreviewWidthSlider, AppearanceSettings.MinPreviewWidth, AppearanceSettings.MaxPreviewWidth, value => current with { PreviewWidth = value });
        WatchRange(ActivityHeightSlider, AppearanceSettings.MinActivityHeight, AppearanceSettings.MaxActivityHeight, value => current with { ActivityHeight = value });

        WatchCheck(ShowNavigationIconsCheck, value => current with { ShowNavigationIcons = value });
        WatchCheck(ShowDescriptionsCheck, value => current with { ShowDescriptions = value });
        WatchCheck(ShowStatusBarCheck, value => current with { ShowStatusBar = value });
        WatchCheck(WrapLogsCheck, value => current with { WrapLogs = value });
        WatchCheck(AutoScrollCheck, value => current with { AutoScroll = value });
        WatchCheck(RememberWindowCheck, value => current with { RememberWindow = value });

        foreach (var (key, label) in AppearanceSettings.PaletteLabels)
        {
            paletteRows.Add(key, AddPaletteRow(key, label));
        }

        ImportButton.Click += (_, _) => ImportRequested?.Invoke();
        ExportButton.Click += (_, _) => ExportRequested?.Invoke();
        ResetButton.Click += (_, _) => ResetRequested?.Invoke();
        ContrastResetButton.Click += (_, _) => ResetRequested?.Invoke();
        NavigationOrderList.SelectionChanged += (_, _) => UpdateMoveButtons();
        MoveWorkspaceEarlier.Click += (_, _) => MoveWorkspace(-1, MoveWorkspaceEarlier);
        MoveWorkspaceLater.Click += (_, _) => MoveWorkspace(1, MoveWorkspaceLater);
    }

    internal void ShowSettings(AppearanceSettings settings, IReadOnlyDictionary<string, Color> colors)
    {
        bool themeChanged = displayedTheme != settings.Theme;
        synchronizing = true;
        try
        {
            current = settings;
            ThemeChoice.SelectedValue = settings.Theme;
            SelectFont(UiFontChoice, settings.UiFont);
            SelectFont(CodeFontChoice, settings.CodeFont);
            TextScaleSlider.Value = settings.TextScale;
            DensityChoice.SelectedValue = settings.Density;
            CornerRadiusSlider.Value = settings.CornerRadius;
            NavigationChoice.SelectedValue = settings.Navigation;
            NavigationWidthSlider.Value = settings.NavigationWidth;
            ShowNavigationIconsCheck.IsChecked = settings.ShowNavigationIcons;
            ShowNavigationOrder(settings.NavigationOrder);
            StartupWorkspaceChoice.SelectedValue = settings.StartupWorkspace;
            PreviewPositionChoice.SelectedValue = settings.PreviewPosition;
            PreviewWidthSlider.Value = settings.PreviewWidth;
            ActivityPositionChoice.SelectedValue = settings.ActivityPosition;
            ActivityHeightSlider.Value = settings.ActivityHeight;
            ShowDescriptionsCheck.IsChecked = settings.ShowDescriptions;
            ShowStatusBarCheck.IsChecked = settings.ShowStatusBar;
            WrapLogsCheck.IsChecked = settings.WrapLogs;
            AutoScrollCheck.IsChecked = settings.AutoScroll;
            RememberWindowCheck.IsChecked = settings.RememberWindow;

            NavigationWidthSlider.IsEnabled = settings.Navigation != "Top";
            PreviewWidthSlider.IsEnabled = settings.PreviewPosition != "Hidden";
            ActivityHeightSlider.IsEnabled = settings.ActivityPosition != "Hidden";
            UpdateSectionLayout(ActualWidth);

            foreach (var (key, row) in paletteRows)
            {
                if (!colors.TryGetValue(key, out var color)) continue;
                if (themeChanged || !palette.TryGetValue(key, out var previous) || previous != color)
                {
                    row.Swatch.Background = new SolidColorBrush(color);
                    row.Swatch.Foreground = RelativeLuminance(color) > 0.179 ? Brushes.Black : Brushes.White;
                    if (!AppearanceSettings.TryColor(row.Input.Text, out var typed) || typed != color)
                        row.Input.Text = Hex(color);
                    ShowColorError(row, false);
                }
            }
            displayedTheme = settings.Theme;
            palette = colors;
            ShowContrastFeedback(colors);
        }
        finally { synchronizing = false; }
    }

    internal void SetFeedback(string message)
    {
        Feedback.Text = message;
        Feedback.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;
        if (Feedback.Visibility == Visibility.Visible) Announce(Feedback);
    }

    internal bool FocusThemeChoice() => ThemeChoice.Focus();

    internal void SetDockingMode(bool enabled) =>
        DockingLayoutNote.Visibility = enabled ? Visibility.Visible : Visibility.Collapsed;

    private AppearanceSettings EditTheme(string theme) => current with
    {
        Theme = theme,
        Colors = theme == "Custom" && current.Colors.Count == 0 ? SnapshotColors() : current.Colors
    };

    private void WatchChoice(ComboBox control, Func<string, AppearanceSettings> update)
    {
        control.SelectionChanged += (_, _) =>
        {
            if (!synchronizing && control.SelectedValue is string value) Emit(update(value));
        };
    }

    private static void SetChoices(Selector control, IEnumerable<string> choices)
    {
        control.SelectedValuePath = nameof(Choice.Key);
        control.ItemsSource = choices.Select(key => new Choice(key)).ToArray();
    }

    private void WatchRange(Slider control, double minimum, double maximum, Func<int, AppearanceSettings> update)
    {
        control.Minimum = minimum;
        control.Maximum = maximum;
        control.ValueChanged += (_, args) =>
        {
            if (!synchronizing) Emit(update((int)Math.Round(args.NewValue)));
        };
    }

    private void WatchCheck(CheckBox control, Func<bool, AppearanceSettings> update)
    {
        control.Checked += (_, _) => { if (!synchronizing) Emit(update(true)); };
        control.Unchecked += (_, _) => { if (!synchronizing) Emit(update(false)); };
    }

    private void Emit(AppearanceSettings edited)
    {
        current = edited;
        SettingsChanged?.Invoke(edited);
    }

    private static void SelectFont(ComboBox control, string font)
    {
        if (!control.Items.Contains(font))
        {
            control.ItemsSource = control.Items.Cast<string>().Append(font)
                .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase).ToArray();
        }
        control.SelectedItem = font;
    }

    private void ShowNavigationOrder(string[] order)
    {
        if (NavigationOrderList.Items.OfType<Choice>().Select(item => item.Key).SequenceEqual(order)) return;
        var selected = NavigationOrderList.SelectedValue;
        SetChoices(NavigationOrderList, order);
        NavigationOrderList.SelectedValue = selected;
        UpdateMoveButtons();
    }

    private void UpdateMoveButtons()
    {
        int index = NavigationOrderList.SelectedIndex;
        MoveWorkspaceEarlier.IsEnabled = CanMoveWorkspace(index, -1);
        MoveWorkspaceLater.IsEnabled = CanMoveWorkspace(index, 1);
    }

    private void MoveWorkspace(int offset, Button trigger)
    {
        int index = NavigationOrderList.SelectedIndex;
        int destination = index + offset;
        if (!CanMoveWorkspace(index, offset)) return;
        bool restoreFocus = trigger.IsKeyboardFocused;
        var order = current.NavigationOrder.ToArray();
        (order[index], order[destination]) = (order[destination], order[index]);
        Emit(current with { NavigationOrder = order });
        if (restoreFocus && !trigger.IsEnabled) NavigationOrderList.Focus();
    }

    private bool CanMoveWorkspace(int index, int offset)
    {
        int destination = index + offset;
        string[] order = current.NavigationOrder;
        return index >= 0 && index < order.Length && destination >= 0 && destination < order.Length
            && AppearanceSettings.IsPrimaryWorkspace(order[index]) == AppearanceSettings.IsPrimaryWorkspace(order[destination]);
    }

    private PaletteRow AddPaletteRow(string key, string label)
    {
        var field = new StackPanel { Margin = new Thickness(0, 0, 0, 7) };
        string name = T(label);
        string colorHelp = T("Enter six hex digits, such as #77E7BE.");
        var caption = new TextBlock { Text = name };
        caption.SetResourceReference(StyleProperty, "FieldLabel");
        field.Children.Add(caption);

        var inputRow = new Grid();
        inputRow.ColumnDefinitions.Add(new ColumnDefinition());
        inputRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var input = new TextBox { MaxLength = 7 };
        AutomationProperties.SetName(input, Format("{0} hex color", name));
        AutomationProperties.SetAutomationId(input, "Palette" + key);
        AutomationProperties.SetHelpText(input, colorHelp);
        inputRow.Children.Add(input);

        string chooseColor = Format("Choose {0} color", Code == "en" ? label.ToLowerInvariant() : name);
        var swatch = new Button { ToolTip = chooseColor };
        swatch.SetResourceReference(StyleProperty, "PaletteSwatch");
        AutomationProperties.SetName(swatch, chooseColor);
        AutomationProperties.SetAutomationId(swatch, "PickPalette" + key);
        Grid.SetColumn(swatch, 1);
        inputRow.Children.Add(swatch);
        field.Children.Add(inputRow);

        var error = new TextBlock { Text = colorHelp, Margin = new Thickness(0, 5, 0, 0), Visibility = Visibility.Collapsed };
        error.SetResourceReference(StyleProperty, "Caption");
        AutomationProperties.SetLiveSetting(error, AutomationLiveSetting.Polite);
        field.Children.Add(error);
        PaletteRows.Children.Add(field);

        var row = new PaletteRow(input, swatch, error);
        input.TextChanged += (_, _) => ApplyColor(key, row, showError: false);
        input.LostKeyboardFocus += (_, _) => ApplyColor(key, row, showError: true);
        swatch.Click += (_, _) => ChoosePaletteColor(key, input);
        input.PreviewKeyDown += (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            ApplyColor(key, row, showError: true);
            args.Handled = true;
        };
        return row;
    }

    private void ApplyColor(string key, PaletteRow row, bool showError)
    {
        if (synchronizing) return;
        if (!AppearanceSettings.TryColor(row.Input.Text, out var color))
        {
            if (showError) ShowColorError(row, true);
            return;
        }

        ShowColorError(row, false);
        if (palette.TryGetValue(key, out var previous) && previous == color) return;
        var colors = SnapshotColors();
        colors[key] = Hex(color);
        Emit(current with { Theme = "Custom", Colors = colors });
    }

    private Dictionary<string, string> SnapshotColors() =>
        palette.ToDictionary(item => item.Key, item => Hex(item.Value), StringComparer.Ordinal);

    private static string Hex(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";

    private static void ShowColorError(PaletteRow row, bool invalid)
    {
        var visibility = invalid ? Visibility.Visible : Visibility.Collapsed;
        if (row.Error.Visibility == visibility) return;
        row.Error.Visibility = visibility;
        AutomationProperties.SetItemStatus(row.Input, invalid ? T("Invalid hex color") : string.Empty);
        if (invalid) Announce(row.Error);
    }

    private void ShowContrastFeedback(IReadOnlyDictionary<string, Color> colors)
    {
        var warnings = new List<string>();
        if (current.Theme == "Custom")
        {
            foreach (var (foreground, background, description, minimum) in ContrastChecks)
            {
                if (!colors.TryGetValue(foreground, out var foregroundColor) || !colors.TryGetValue(background, out var backgroundColor)) continue;
                double first = RelativeLuminance(foregroundColor);
                double second = RelativeLuminance(backgroundColor);
                double contrast = (Math.Max(first, second) + 0.05) / (Math.Min(first, second) + 0.05);
                if (contrast < minimum)
                {
                    double ratio = Math.Floor(contrast * 100) / 100;
                    warnings.Add(Format("{0} ({1:0.00}:1, target {2:0.#}:1)", T(description), ratio, minimum));
                }
            }
        }

        string detail = string.Join(", ", warnings.Take(3));
        var message = warnings.Count switch
        {
            0 => string.Empty,
            <= 3 => Format("Low contrast for {0}.", detail),
            _ => Format("Low contrast for {0} and {1} more.", detail, warnings.Count - 3),
        };
        if (ContrastFeedback.Text == message) return;
        ContrastFeedback.Text = message;
        ContrastNotice.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        if (message.Length > 0) Announce(ContrastFeedback);
    }

    private static double RelativeLuminance(Color color)
    {
        static double Linear(byte component)
        {
            double channel = component / 255d;
            return channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
    }

    private void ChoosePaletteColor(string key, TextBox input)
    {
        if (Window.GetWindow(this) is not Window owner) return;
        var original = palette.GetValueOrDefault(key, Colors.White);
        const uint initializeSelection = 0x1;
        const uint showCustomPicker = 0x2;
        var pinnedColors = GCHandle.Alloc(pickerCustomColors, GCHandleType.Pinned);
        try
        {
            var dialog = new ColorDialogData
            {
                Size = (uint)Marshal.SizeOf<ColorDialogData>(),
                Owner = new WindowInteropHelper(owner).Handle,
                SelectedColor = (uint)(original.R | (original.G << 8) | (original.B << 16)),
                CustomColors = pinnedColors.AddrOfPinnedObject(),
                Flags = initializeSelection | showCustomPicker
            };
            if (ChooseColor(ref dialog))
            {
                uint rgb = dialog.SelectedColor;
                input.Text = Hex(Color.FromRgb((byte)rgb, (byte)(rgb >> 8), (byte)(rgb >> 16)));
            }
            else if (CommDlgExtendedError() != 0)
            {
                SetFeedback(T("The Windows color picker could not open. Enter the hex value in the color field."));
            }
        }
        finally { pinnedColors.Free(); }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ColorDialogData
    {
        internal uint Size;
        internal IntPtr Owner;
        internal IntPtr Instance;
        internal uint SelectedColor;
        internal IntPtr CustomColors;
        internal uint Flags;
        internal IntPtr CustomData;
        internal IntPtr Hook;
        internal IntPtr TemplateName;
    }

    [DllImport("comdlg32.dll", EntryPoint = "ChooseColorW", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ChooseColor(ref ColorDialogData data);

    [DllImport("comdlg32.dll", ExactSpelling = true)]
    private static extern uint CommDlgExtendedError();

    private static void Announce(FrameworkElement element) =>
        FrameworkElementAutomationPeer.CreatePeerForElement(element)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);

    private void OnSizeChanged(object sender, SizeChangedEventArgs args) => UpdateSectionLayout(args.NewSize.Width);

    private void UpdateSectionLayout(double width)
    {
        if (SecondarySections is null) return;
        bool stackSections = width < 610 + Math.Max(0, current.TextScale - 100) * 2;
        Grid.SetRow(SecondarySections, stackSections ? 1 : 0);
        Grid.SetColumn(SecondarySections, stackSections ? 0 : 2);
        SectionGap.Width = new GridLength(stackSections ? 0 : 10);
        SecondaryColumn.Width = stackSections ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
    }

    private sealed record PaletteRow(TextBox Input, Button Swatch, TextBlock Error);

    private sealed record Choice(string Key)
    {
        public override string ToString() => T(Key);
    }
}
