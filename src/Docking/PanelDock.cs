using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Xml;
using System.Xml.Linq;
using AvalonDock;
using AvalonDock.Layout;
using AvalonDock.Serializer.Xml;
using AvalonDock.Themes;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

internal sealed class PanelDock : IDisposable
{
    private const int MaxLayoutCharacters = 128 * 1024;

    private readonly DockingManager manager = new() { AllowMixedOrientation = true, AllowDetachedWindows = false };
    private readonly Dictionary<string, DockedView> panels;
    private readonly AppearanceSettings appearance;
    private readonly double initialWidth;
    private bool disposed;

    internal PanelDock(FrameworkElement navigation, FrameworkElement workspace, FrameworkElement preview,
        FrameworkElement activity, ResourceDictionary resources, AppearanceSettings appearance, double initialWidth = 1180)
    {
        this.appearance = appearance;
        this.initialWidth = initialWidth;
        panels = new Dictionary<string, DockedView>(StringComparer.Ordinal)
        {
            ["navigation"] = CreateView(T("Navigation"), navigation, resources),
            ["workspace"] = CreateView(T("Workspace"), workspace, resources),
            ["preview"] = CreateView(T("Command preview"), preview, resources),
            ["activity"] = CreateView(T("Activity"), activity, resources)
        };
        AutomationProperties.SetName(manager, T("Dockable workspace"));

        var main = CreatePanel("workspace");
        manager.Layout = new LayoutRoot { RootPanel = new LayoutPanel(new LayoutDocumentPane(main)) };
        AddAtEdge(CreatePanel("navigation"), appearance.Navigation == "Top" ? "Top" : appearance.Navigation);
        AddAtEdge(CreatePanel("preview"), appearance.PreviewPosition == "Left" ? "Left" : "Right");
        AddAtEdge(CreatePanel("activity"), appearance.ActivityPosition == "Top" ? "Top" : "Bottom");
        if (appearance.PreviewPosition == "Hidden") FindPanel("preview").Hide();
        if (appearance.ActivityPosition == "Hidden") FindPanel("activity").Hide();
        main.IsActive = true;
    }

    internal FrameworkElement View => manager;
    internal IEnumerable<string> PanelKeys => panels.Keys;

    private static DockedView CreateView(string title, FrameworkElement element, ResourceDictionary resources)
    {
        var host = new Border { Child = element };
        host.Resources.MergedDictionaries.Add(resources);
        host.SetResourceReference(Border.BackgroundProperty, "CanvasBrush");
        host.SetResourceReference(TextElement.FontFamilyProperty, "InterfaceFont");
        host.SetResourceReference(TextElement.FontSizeProperty, "BodySize");
        host.SetResourceReference(TextElement.ForegroundProperty, "TextBrush");
        AutomationProperties.SetName(host, title);
        return new DockedView(title, host);
    }

    private LayoutAnchorable CreatePanel(string key)
    {
        var panel = new LayoutAnchorable { ContentId = key };
        ApplyPanelRules(panel, key);
        panel.Content = panels[key].Host;
        return panel;
    }

    private void ApplyPanelRules(LayoutAnchorable panel, string key)
    {
        panel.Title = panels[key].Title;
        panel.CanClose = false;
        panel.CanHide = key != "workspace";
        panel.CanAutoHide = key != "workspace";
        panel.CanFloat = true;
        panel.CanMove = true;
        panel.CanDockAsTabbedDocument = true;
    }

    private LayoutAnchorable FindPanel(string key) => manager.Layout.Descendents().OfType<LayoutAnchorable>()
        .FirstOrDefault(panel => panel.ContentId == key)
        ?? throw new ArgumentException($"Unknown dock panel: {key}", nameof(key));

    internal void ShowPanel(string key) => Activate(FindPanel(key));

    private void Activate(LayoutAnchorable panel)
    {
        if (panel.IsHidden) panel.Show();
        if (panel.IsAutoHidden) panel.ToggleAutoHide();
        panel.IsSelected = true;
        panel.IsActive = true;
        if (panel.FindParent<LayoutFloatingWindow>() is { } floating)
            manager.FloatingWindows.FirstOrDefault(window => window.Model == floating)?.Activate();
    }

    internal void DockPanel(string key, string position)
    {
        if (position is not ("Left" or "Right" or "Top" or "Bottom" or "Float" or "Center"))
            throw new ArgumentException($"Unknown dock position: {position}", nameof(position));

        var panel = FindPanel(key);
        if (position == "Float")
        {
            Activate(panel);
            if (!panel.IsFloating) panel.Float();
            return;
        }

        if (position == "Center")
        {
            if (panel.IsHidden || panel.IsAutoHidden) Activate(panel);
            panel.DockAsDocument();
            return;
        }

        AddAtEdge(panel, position);
        manager.Layout.CollectGarbage();
        Activate(panel);
    }

    private void AddAtEdge(LayoutAnchorable panel, string position)
    {
        bool horizontal = position is "Left" or "Right";
        var orientation = horizontal ? Orientation.Horizontal : Orientation.Vertical;
        var rootPanel = manager.Layout.RootPanel;
        if (rootPanel.Orientation != orientation && rootPanel.ChildrenCount > 1)
        {
            rootPanel = new LayoutPanel(rootPanel);
            manager.Layout.RootPanel = rootPanel;
        }
        rootPanel.Orientation = orientation;
        var pane = new LayoutAnchorablePane();
        if (horizontal)
        {
            pane.DockWidth = panel.ContentId switch
            {
                "navigation" => new GridLength(appearance.NavigationWidth),
                "preview" => new GridLength(SidePreviewWidth()),
                "workspace" => new GridLength(1, GridUnitType.Star),
                _ => new GridLength(250)
            };
        }
        else
        {
            pane.DockHeight = panel.ContentId switch
            {
                "activity" => new GridLength(appearance.ActivityHeight),
                "navigation" => new GridLength(105),
                "workspace" => new GridLength(1, GridUnitType.Star),
                _ => new GridLength(160)
            };
        }

        if (position is "Left" or "Top") rootPanel.Children.Insert(0, pane);
        else rootPanel.Children.Add(pane);
        pane.Children.Add(panel);
    }

    private double SidePreviewWidth()
    {
        double available = manager.ActualWidth > 0 ? manager.ActualWidth : initialWidth;
        double navigationWidth = appearance.Navigation == "Top" ? 0 : appearance.NavigationWidth;
        double formWidth = 375 * Math.Max(1, appearance.TextScale / 100);
        return Math.Min(170 + appearance.PreviewWidth * 4, Math.Max(140, available - navigationWidth - formWidth - 30));
    }

    internal string Capture()
    {
        using var writer = new StringWriter(CultureInfo.InvariantCulture);
        new XmlLayoutSerializer(manager).Serialize(writer);
        string layout = writer.ToString();
        ValidateLayout(layout);
        return layout;
    }

    internal void Restore(string layout)
    {
        ValidateLayout(layout);
        var formerLayout = manager.Layout;
        var serializer = new XmlLayoutSerializer(manager);
        serializer.LayoutSerializationCallback += (_, args) =>
        {
            if (args.Model is not LayoutAnchorable model || !panels.TryGetValue(model.ContentId, out var panel))
                throw new InvalidDataException("The dock layout contains an unrecognized panel.");
            ApplyPanelRules(model, model.ContentId);
            args.Content = panel.Host;
        };

        try
        {
            using var reader = new StringReader(layout);
            serializer.Deserialize(reader);
            foreach (string key in PanelKeys) _ = FindPanel(key);
            var workspace = FindPanel("workspace");
            if (workspace.IsHidden || workspace.IsAutoHidden)
                Activate(workspace);
            else if (manager.Layout.ActiveContent is null)
            {
                var selected = manager.Layout.Descendents().OfType<LayoutAnchorable>()
                    .Where(item => item.IsSelected && item.IsVisible && !item.IsAutoHidden)
                    .OrderByDescending(item => item.LastActivationTimeStamp)
                    .FirstOrDefault();
                Activate(selected ?? workspace);
            }
        }
        catch (Exception exception) when (exception is InvalidOperationException or InvalidDataException or ArgumentException or XmlException)
        {
            if (manager.Layout != formerLayout) manager.Layout = formerLayout;
            throw new InvalidDataException("The dock layout could not be restored.", exception);
        }
    }

    private void ValidateLayout(string layout)
    {
        if (string.IsNullOrWhiteSpace(layout) || layout.Length > MaxLayoutCharacters)
            throw new InvalidDataException("The dock layout is empty or exceeds the supported size.");

        XDocument document;
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null,
            MaxCharactersInDocument = MaxLayoutCharacters };
        try
        {
            using var text = new StringReader(layout);
            using var reader = XmlReader.Create(text, settings);
            document = XDocument.Load(reader);
        }
        catch (XmlException exception)
        {
            throw new InvalidDataException("The dock layout must contain valid XML.", exception);
        }

        if (document.Root?.Name != "LayoutRoot" || document.Descendants().Any(item => item.Ancestors().Skip(32).Any()))
            throw new InvalidDataException("The dock layout structure is unsupported.");

        var found = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in document.Descendants())
        {
            if (item.Name == "LayoutDocument") throw new InvalidDataException("The dock layout contains an unexpected document.");
            if (item.Name != "LayoutAnchorable") continue;
            string? key = (string?)item.Attribute("ContentId");
            if (key is null || !panels.ContainsKey(key) || !found.Add(key))
                throw new InvalidDataException("The dock layout contains an unknown or duplicate panel.");
        }

        if (found.Count != panels.Count) throw new InvalidDataException("The dock layout is missing a required panel.");
    }

    internal void UpdateTheme(bool dark, bool highContrast)
    {
        if (highContrast)
        {
            manager.Theme = null;
        }
        else if (dark && manager.Theme is not ArcDarkTheme)
        {
            manager.Theme = new ArcDarkTheme();
        }
        else if (!dark && manager.Theme is not ArcLightTheme)
        {
            manager.Theme = new ArcLightTheme();
        }
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        foreach (var panel in panels.Values) panel.Host.Child = null;
        manager.Layout = new LayoutRoot();
        foreach (var panel in panels.Values) panel.Host.Resources.MergedDictionaries.Clear();
    }

    private sealed record DockedView(string Title, Border Host);
}
