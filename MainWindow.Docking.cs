using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace FFmpegStudio;

public partial class MainWindow
{
    private readonly string dockLayoutsPath = Path.Combine(SettingsDirectory, "dock-layouts.json");
    private readonly DockPanel dockWorkspaceContent = new();
    private DockLayouts dockLayouts = new();
    private PanelDock? panelDock;
    private bool OpenDocking(string? layout)
    {
        if (panelDock is null)
        {
            try
            {
                ClassicShell.Visibility = Visibility.Collapsed;
                MovePanelElement(WorkspaceHeader, dockWorkspaceContent);
                DockPanel.SetDock(WorkspaceHeader, Dock.Top);
                MovePanelElement(Workspaces, dockWorkspaceContent);
                MovePanelElement(StatusDock, DockStatusHost);
                ClassicShell.Children.Remove(NavigationRail);
                ConvertLayoutGrid.Children.Remove(ConvertCommandPane);
                WorkArea.Children.Remove(ActivityDock);

                panelDock = new PanelDock(NavigationRail, dockWorkspaceContent, ConvertCommandPane, ActivityDock, Resources, appearance, ActualWidth);
                DockHost.Children.Add(panelDock.View);
                DockShell.Visibility = Visibility.Visible;
                ApplyAppearance();
            }
            catch (Exception error) when (DockError(error))
            {
                CloseDockHost();
                LayoutError("Could not open the docking workspace", error);
                return false;
            }
        }

        dockLayouts.Arranging = true;
        DockingHint.Visibility = Visibility.Visible;
        RefreshDockMenu();
        return restored;
    }

    private void CloseDockHost()
    {
        DockHost.Children.Clear();
        panelDock?.Dispose();
        panelDock = null;
        DockShell.Visibility = Visibility.Collapsed;
        DockingHint.Visibility = Visibility.Collapsed;

        if (!ClassicShell.Children.Contains(NavigationRail)) ClassicShell.Children.Insert(0, NavigationRail);
        MovePanelElement(WorkspaceHeader, WorkArea);
        MovePanelElement(Workspaces, WorkArea);
        MovePanelElement(ActivityDock, WorkArea);
        MovePanelElement(StatusDock, WorkArea);
        MovePanelElement(ConvertCommandPane, ConvertLayoutGrid);
        ClassicShell.Visibility = Visibility.Visible;
        ApplyAppearance();
    }

    private static void MovePanelElement(FrameworkElement element, Panel destination)
    {
        if (element.Parent == destination) return;
        if (element.Parent is Panel previous) previous.Children.Remove(element);
        destination.Children.Add(element);
    }

}
