using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Windows.Threading;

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
    internal event Action? StartRequested;
    internal event Action? ClassicRequested;
    internal event Action? ResetRequested;
    internal event Action<string>? PanelRequested;
    internal event Action<string, string>? DockRequested;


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
        this.arranging = arranging;
        ModeButton.Content = arranging ? "Return to classic" : "Arrange panels";
        ResetDockingButton.Visibility = arranging ? Visibility.Visible : Visibility.Collapsed;
        DockingSection.Visibility = arranging ? Visibility.Visible : Visibility.Collapsed;
        ModeSummary.Text = arranging
            ? (active is null ? "Drag panel tabs to dock or float them." : $"Working from {active}. Drag panel tabs to dock or float them.")
            : "Using the classic workspace layout.";
        LayoutGlyph.SetResourceReference(Shape.StrokeProperty, arranging ? "AccentBrush" : "MutedBrush");
        AutomationProperties.SetItemStatus(LayoutsButton, arranging ? "Arrange mode" : "Classic mode");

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
        public override string ToString() => Label;
    }
}
