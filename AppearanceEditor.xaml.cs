using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace FFmpegStudio;

public partial class AppearanceEditor : UserControl
{
    private IReadOnlyDictionary<string, Color> palette = new Dictionary<string, Color>();
    private AppearanceSettings current = new();
    private bool synchronizing;

    internal event Action<AppearanceSettings>? SettingsChanged;

    public AppearanceEditor()
    {
        InitializeComponent();

        ThemeChoice.ItemsSource = AppearanceSettings.Themes;
        WatchChoice(ThemeChoice, EditTheme);
    }

    internal void ShowSettings(AppearanceSettings settings, IReadOnlyDictionary<string, Color> colors)
    {
        synchronizing = true;
        try
        {
            current = settings;
            ThemeChoice.SelectedItem = settings.Theme;
            UpdateSectionLayout(ActualWidth);

            palette = colors;
        }
        finally { synchronizing = false; }
    }

    internal bool FocusThemeChoice() => ThemeChoice.Focus();

    private AppearanceSettings EditTheme(string theme) => current with
    {
        Theme = theme,
        Colors = theme == "Custom" && current.Colors.Count == 0 ? SnapshotColors() : current.Colors
    };

    private void WatchChoice(ComboBox control, Func<string, AppearanceSettings> update)
    {
        control.SelectionChanged += (_, _) =>
        {
            if (!synchronizing && control.SelectedItem is string value) Emit(update(value));
        };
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

    private Dictionary<string, string> SnapshotColors() =>
        palette.ToDictionary(item => item.Key, item => Hex(item.Value), StringComparer.Ordinal);

    private static string Hex(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";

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

}
