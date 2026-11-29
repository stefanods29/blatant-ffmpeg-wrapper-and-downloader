using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Windows.Threading;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class LayoutSwitcher : UserControl
{
    private static readonly PanelOption[] Panels =
    [
        new("navigation", "Navigation"),
        new("workspace", "Workspace"),
        new("preview", "Command preview"),
        new("activity", "Activity log"),
    ];

    private bool arranging;
    private bool restoreFocus;
    private string? active;
    private string? pendingSaveName;

    internal event Action? StartRequested;
    internal event Action? ClassicRequested;
    internal event Action? UpdateRequested;
    internal event Action? DeleteRequested;
    internal event Action? ResetRequested;
    internal event Action<string>? SwitchRequested;
    internal event Action<string>? SaveRequested;
    internal event Action<string>? PanelRequested;
    internal event Action<string, string>? DockRequested;

    internal string? SelectedLayout => LayoutsList.SelectedItem as string;

    public LayoutSwitcher()
    {
        InitializeComponent();

        PanelChoice.ItemsSource = Panels;
        PanelChoice.SelectedIndex = 0;
        LayoutPopup.CustomPopupPlacementCallback = PlaceFlyout;
        LayoutsButton.Click += (_, _) =>
        {
            if (LayoutPopup.IsOpen) CloseFlyout();
            else
            {
                if (Window.GetWindow(this) is { } owner)
                {
                    var triggerBottom = LayoutsButton.TranslatePoint(new Point(0, LayoutsButton.ActualHeight), owner).Y;
                    Flyout.MaxHeight = Math.Clamp(owner.ActualHeight - triggerBottom - 36, 220, 560);
                }
                LayoutPopup.IsOpen = true;
            }
        };
        LayoutPopup.Opened += (_, _) => Dispatcher.InvokeAsync(() =>
        {
            if (LayoutPopup.IsOpen) ModeButton.Focus();
        }, DispatcherPriority.Input);
        LayoutPopup.Closed += (_, _) =>
        {
            if (!restoreFocus) return;
            restoreFocus = false;
            Dispatcher.InvokeAsync(() =>
            {
                if (!LayoutPopup.IsOpen && Window.GetWindow(this)?.IsActive == true) FocusMenu();
            }, DispatcherPriority.Input);
        };
        CloseLayoutMenu.Click += (_, _) => CloseFlyout();
        Flyout.PreviewKeyDown += (_, args) =>
        {
            if (args.Key != Key.Escape || PanelChoice.IsDropDownOpen) return;
            CloseFlyout();
            args.Handled = true;
        };

        ModeButton.Click += (_, _) =>
        {
            CloseFlyout();
            if (arranging) ClassicRequested?.Invoke();
            else StartRequested?.Invoke();
        };
        ResetDockingButton.Click += (_, _) =>
        {
            CloseFlyout();
            ResetRequested?.Invoke();
        };
        LayoutsList.SelectionChanged += (_, _) => UpdateSnapshotButtons();
        LayoutsList.PreviewKeyDown += (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            ApplyLayout();
            args.Handled = true;
        };
        ApplyLayoutButton.Click += (_, _) => ApplyLayout();
        UpdateLayoutButton.Click += (_, _) => UpdateRequested?.Invoke();
        DeleteLayoutButton.Click += (_, _) =>
        {
            CloseFlyout();
            DeleteRequested?.Invoke();
        };
        NewLayoutName.TextChanged += (_, _) => SaveLayoutButton.IsEnabled = !string.IsNullOrWhiteSpace(NewLayoutName.Text);
        NewLayoutName.PreviewKeyDown += (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            SaveLayout();
            args.Handled = true;
        };
        SaveLayoutButton.Click += (_, _) => SaveLayout();
        RestorePanelButton.Click += (_, _) =>
        {
            if (PanelChoice.SelectedItem is not PanelOption panel) return;
            CloseFlyout();
            PanelRequested?.Invoke(panel.Id);
        };
        foreach (Button button in new[] { DockLeftButton, DockRightButton, DockTopButton, DockBottomButton, DockCenterButton, FloatPanelButton })
        {
            button.Click += (_, _) =>
            {
                if (PanelChoice.SelectedItem is not PanelOption panel || button.Tag is not string position) return;
                CloseFlyout();
                DockRequested?.Invoke(panel.Id, position);
            };
        }

        Refresh([], null, false);
    }

    internal void Refresh(IReadOnlyList<string> layouts, string? active, bool arranging)
    {
        bool activeChanged = !string.Equals(this.active, active, StringComparison.OrdinalIgnoreCase);
        string? preferred = activeChanged ? active : SelectedLayout ?? active;
        this.active = active;
        this.arranging = arranging;

        if (!LayoutsList.Items.Cast<string>().SequenceEqual(layouts)) LayoutsList.ItemsSource = layouts;
        LayoutsList.SelectedItem = layouts.FirstOrDefault(name => string.Equals(name, preferred, StringComparison.OrdinalIgnoreCase))
            ?? layouts.FirstOrDefault(name => string.Equals(name, active, StringComparison.OrdinalIgnoreCase))
            ?? layouts.FirstOrDefault();
        NoLayoutsMessage.Visibility = layouts.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        SavedLayoutsSection.Visibility = layouts.Count == 0 ? Visibility.Collapsed : Visibility.Visible;

        ModeButton.Content = T(arranging ? "Return to classic" : "Arrange panels");
        ResetDockingButton.Visibility = arranging ? Visibility.Visible : Visibility.Collapsed;
        DockingSection.Visibility = arranging ? Visibility.Visible : Visibility.Collapsed;
        ModeSummary.Text = arranging
            ? active is null ? T("Drag panel tabs to dock or float them.") : Format("Working from {0}. Drag panel tabs to dock or float them.", active)
            : T("Using the classic workspace layout.");
        LayoutGlyph.SetResourceReference(Shape.StrokeProperty, arranging ? "AccentBrush" : "MutedBrush");
        AutomationProperties.SetItemStatus(LayoutsButton, T(arranging ? "Arrange mode" : "Classic mode"));

        if (pendingSaveName is not null)
        {
            if (string.Equals(pendingSaveName, active, StringComparison.OrdinalIgnoreCase)) NewLayoutName.Clear();
            pendingSaveName = null;
        }
        UpdateSnapshotButtons();
    }

    internal void Message(string message)
    {
        LayoutFeedback.Text = message;
        LayoutFeedback.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;
        if (LayoutPopup.IsOpen && LayoutFeedback.Visibility == Visibility.Visible)
        {
            FrameworkElementAutomationPeer.CreatePeerForElement(LayoutFeedback)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }
    }

    internal bool FocusMenu() => LayoutsButton.Focus();

    private void CloseFlyout()
    {
        if (!LayoutPopup.IsOpen) return;
        restoreFocus = true;
        LayoutPopup.IsOpen = false;
    }

    private void ApplyLayout()
    {
        if (SelectedLayout is not string name) return;
        CloseFlyout();
        SwitchRequested?.Invoke(name);
    }

    private void SaveLayout()
    {
        string name = NewLayoutName.Text.Trim();
        if (name.Length == 0) return;
        pendingSaveName = name;
        SaveRequested?.Invoke(name);
    }

    private void UpdateSnapshotButtons()
    {
        bool hasSelection = SelectedLayout is not null;
        ApplyLayoutButton.IsEnabled = hasSelection;
        UpdateLayoutButton.IsEnabled = hasSelection && arranging;
        DeleteLayoutButton.IsEnabled = hasSelection;
    }

    private static CustomPopupPlacement[] PlaceFlyout(Size popupSize, Size targetSize, Point offset)
    {
        double rightAligned = offset.X + targetSize.Width - popupSize.Width;
        return
        [
            new(new Point(rightAligned, offset.Y + targetSize.Height + 6), PopupPrimaryAxis.Horizontal),
            new(new Point(rightAligned, offset.Y - popupSize.Height - 6), PopupPrimaryAxis.Horizontal),
        ];
    }

    private sealed record PanelOption(string Id, string Label)
    {
        public override string ToString() => T(Label);
    }
}
