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
    private bool preserveUnreadableDockStore;
    private DockStoreVersion? dockStoreVersion;

    private void InitializeDockLayouts()
    {
        AutomationProperties.SetAcceleratorKey(LayoutsMenu, "Ctrl+L");
        try
        {
            dockStoreVersion = ReadDockStoreVersion();
            dockLayouts = DockLayouts.Load(dockLayoutsPath);
        }
        catch (Exception error) when (AppearanceFileError(error))
        {
            preserveUnreadableDockStore = true;
            LayoutError("Could not load dock layouts", error);
        }

        LayoutsMenu.StartRequested += () => OpenDocking(dockLayouts.Working);
        LayoutsMenu.ClassicRequested += ReturnToClassic;
        LayoutsMenu.ResetRequested += ResetDocking;
        LayoutsMenu.SwitchRequested += SelectDockLayout;
        LayoutsMenu.SaveRequested += SaveNamedLayout;
        LayoutsMenu.UpdateRequested += UpdateNamedLayout;
        LayoutsMenu.DeleteRequested += DeleteNamedLayout;
        LayoutsMenu.PanelRequested += key => ChangeDock(dock => dock.ShowPanel(key));
        LayoutsMenu.DockRequested += (key, position) => ChangeDock(dock => dock.DockPanel(key, position));
        NavigationRail.SizeChanged += (_, _) =>
        {
            if (panelDock is not null) SetNavigationLayout(appearance.TextScale / 100);
        };

        RefreshDockMenu();
        if (dockLayouts.Arranging)
        {
            Loaded += (_, _) =>
            {
                if (panelDock is null && dockLayouts.Arranging) OpenDocking(dockLayouts.Working);
            };
        }
    }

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

        bool restored = true;
        if (!string.IsNullOrEmpty(layout))
        {
            try { panelDock.Restore(layout); }
            catch (Exception error) when (DockError(error))
            {
                LayoutError("Could not open the saved arrangement", error);
                restored = false;
            }
        }

        dockLayouts.Arranging = true;
        DockingHint.Visibility = Visibility.Visible;
        RefreshDockMenu();
        return restored;
    }

    private void ReturnToClassic()
    {
        if (panelDock is null) return;
        SaveDockState();
        CloseDockHost();
        dockLayouts.Arranging = false;
        RefreshDockMenu();
        SaveDockState();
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

    private void ResetDocking()
    {
        if (panelDock is null) return;
        CloseDockHost();
        if (!OpenDocking(null)) return;
        dockLayouts.Active = null;
        RefreshDockMenu();
        if (SaveDockState()) LayoutsMenu.Message("Default docking restored.");
    }

    private void SelectDockLayout(string name)
    {
        if (dockLayouts.Read(name) is not { } layout || !OpenDocking(layout)) return;
        dockLayouts.Active = name;
        RefreshDockMenu();
        SaveDockState();
    }

    private void SaveNamedLayout(string name)
    {
        if (panelDock is null && !OpenDocking(dockLayouts.Working)) return;
        if (dockLayouts.Read(name) is not null && MessageBox.Show(this, $"Replace the saved layout “{name.Trim()}”?", "Save layout",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;

        WriteNamedLayout(name);
    }

    private void UpdateNamedLayout()
    {
        if (LayoutsMenu.SelectedLayout is { } name && panelDock is not null) WriteNamedLayout(name);
    }

    private void WriteNamedLayout(string name)
    {
        if (panelDock is null) return;
        try
        {
            dockLayouts.Set(name, panelDock.Capture());
            dockLayouts.Active = name;
            RefreshDockMenu();
            if (SaveDockState()) LayoutsMenu.Message($"Saved layout “{dockLayouts.Active}”.");
        }
        catch (Exception error) when (DockError(error)) { LayoutError("Could not save the layout", error); }
    }

    private void DeleteNamedLayout()
    {
        if (LayoutsMenu.SelectedLayout is not { } name) return;
        if (MessageBox.Show(this, $"Delete the saved layout “{name}”?", "Delete layout", MessageBoxButton.YesNo,
            MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        if (!dockLayouts.Delete(name)) return;
        RefreshDockMenu();
        SaveDockState();
    }

    private bool SaveDockState()
    {
        if (preserveUnreadableDockStore && panelDock is null) return true;
        if (panelDock is null && !File.Exists(dockLayoutsPath) && dockLayouts.Working is null && dockLayouts.Names.Count == 0) return true;
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            using var writeLock = new FileStream(dockLayoutsPath + ".lock", FileMode.OpenOrCreate, FileAccess.Write,
                FileShare.None, 1, FileOptions.DeleteOnClose);
            if (ReadDockStoreVersion() != dockStoreVersion)
                throw new IOException("The saved layouts changed in another instance. Reopen the app to load them.");
            if (panelDock is not null) dockLayouts.Working = panelDock.Capture();
            if (preserveUnreadableDockStore)
            {
                if (File.Exists(dockLayoutsPath))
                {
                    var backupPath = $"{dockLayoutsPath}.{Guid.NewGuid():N}.bak";
                    File.Copy(dockLayoutsPath, backupPath);
                    WriteLog($"Saved a copy of the unreadable layout file to {backupPath}");
                }
                preserveUnreadableDockStore = false;
            }
            dockLayouts.Save(dockLayoutsPath);
            dockStoreVersion = ReadDockStoreVersion();
            return true;
        }
        catch (Exception error) when (DockError(error))
        {
            LayoutError("Could not save dock layouts", error);
            return false;
        }
    }

    private DockStoreVersion? ReadDockStoreVersion()
    {
        var info = new FileInfo(dockLayoutsPath);
        return info.Exists ? new DockStoreVersion(info.LastWriteTimeUtc, info.Length) : null;
    }

    private void ChangeDock(Action<PanelDock> action)
    {
        if (panelDock is not { } dock) return;
        try { action(dock); }
        catch (Exception error) when (DockError(error)) { LayoutError("Could not move the panel", error); }
    }

    private void UpdateDockTheme()
    {
        Color color = ((SolidColorBrush)Resources["CanvasBrush"]).Color;
        bool dark = (0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B) < 127.5;
        panelDock?.UpdateTheme(dark, SystemParameters.HighContrast);
    }

    private void RefreshDockMenu() => LayoutsMenu.Refresh(dockLayouts.Names, dockLayouts.Active, panelDock is not null);

    private void LayoutError(string action, Exception error)
    {
        string message = $"{action}. {error.Message}";
        LayoutsMenu.Message(message);
        WriteLog(message);
    }

    private static bool DockError(Exception error) => AppearanceFileError(error)
        || error is ArgumentException or InvalidOperationException or System.Xml.XmlException;

    private readonly record struct DockStoreVersion(DateTime Modified, long Length);
}
