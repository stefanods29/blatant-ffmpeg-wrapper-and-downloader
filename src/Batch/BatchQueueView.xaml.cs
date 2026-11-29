using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class BatchQueueView : UserControl
{
    internal static readonly IReadOnlyList<DownloadKind> Kinds = Enum.GetValues<DownloadKind>();

    public static readonly DependencyProperty IsLinkQueueProperty = DependencyProperty.Register(
        nameof(IsLinkQueue), typeof(bool), typeof(BatchQueueView), new PropertyMetadata(false));
    private static readonly DependencyPropertyKey CanEditPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(CanEdit), typeof(bool), typeof(BatchQueueView), new PropertyMetadata(true));
    private static readonly DependencyPropertyKey CompactRowsPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(CompactRows), typeof(bool), typeof(BatchQueueView), new PropertyMetadata(true));

    private readonly ObservableCollection<BatchQueueItem> items = [];
    private IReadOnlyDictionary<DownloadKind, IReadOnlyList<MediaProfile>> formats = NamedFormats(MediaProfiles.ForConvert);
    private Func<DownloadKind, IReadOnlyList<MediaProfile>>? deferredFormats;

    public BatchQueueView()
    {
        InitializeComponent();
        QueueItems.ItemsSource = items;
        BulkTypeBox.ItemsSource = Kinds;
        BulkTypeBox.SelectionChanged += (_, _) => UpdateBulkFormats();
        BulkFormatBox.SelectionChanged += (_, _) => UpdateApplyAll();
        LinksInput.TextChanged += (_, _) => UpdateAddLinks();
        BulkTypeBox.SelectedIndex = 0;
        UpdateSourceMode();
    }

    internal event Action? AddFilesRequested;
    internal event Action<string>? LinksRequested;
    internal event Action? BrowseFolderRequested;
    internal event Action? SingleModeRequested;
    internal event Action? QueueChanged;

    public bool CanEdit => (bool)GetValue(CanEditPropertyKey.DependencyProperty);
    public bool CompactRows => (bool)GetValue(CompactRowsPropertyKey.DependencyProperty);
    public bool IsLinkQueue
    {
        get => (bool)GetValue(IsLinkQueueProperty);
        set => SetValue(IsLinkQueueProperty, value);
    }

    internal bool HasItems => items.Count != 0;
    internal int Count => items.Count;
    private string QueueName => T(IsLinkQueue ? "Download queue" : "Conversion queue");

    internal string OutputFolder
    {
        get => OutputFolderBox.Text;
        set => OutputFolderBox.Text = value;
    }

    internal void ClearLinkInput()
    {
        LinksInput.Clear();
        if (!HasItems) return;
        bool restoreFocus = LinkInputPanel.IsKeyboardFocusWithin;
        SetLinkInputVisible(false);
        if (restoreFocus) AddFilesButton.Focus();
    }

    internal bool FocusLinkInput()
    {
        if (!IsLinkQueue) return false;
        SetLinkInputVisible(true);
        return LinksInput.Focus();
    }

    internal int AddFiles(IEnumerable<string> files)
    {
        if (!CanEdit || IsLinkQueue) return 0;
        var seen = new HashSet<string>(items.Select(item => item.Source), StringComparer.OrdinalIgnoreCase);
        int added = 0;
        foreach (string file in files)
        {
            if (string.IsNullOrWhiteSpace(file)) continue;
            string path;
            try { path = Path.GetFullPath(file); }
            catch (Exception error) when (error is ArgumentException or NotSupportedException or PathTooLongException) { continue; }
            if (!seen.Add(path)) continue;
            AddItem(new BatchQueueItem(path, MediaProfiles.SuggestKind(path) ?? DownloadKind.Video, formats));
            added++;
        }

        if (added > 0) RefreshQueue();
        return added;
    }

    internal int AddLinks(IEnumerable<Uri> links)
    {
        if (!CanEdit || !IsLinkQueue) return 0;
        var seen = new HashSet<string>(items.Select(item => item.Source), StringComparer.Ordinal);
        int added = 0;
        foreach (Uri link in links)
        {
            string source = link.AbsoluteUri;
            if (!seen.Add(source)) continue;
            string label = link.GetComponents(UriComponents.Host | UriComponents.Port | UriComponents.Path, UriFormat.UriEscaped);
            var kind = MediaProfiles.SuggestKind(link.AbsolutePath) ?? DownloadKind.Video;
            AddItem(new BatchQueueItem(source, kind, formats, label));
            added++;
        }

        if (added > 0) RefreshQueue();
        return added;
    }

    private void AddItem(BatchQueueItem item)
    {
        item.KindChanged += OnRowKindChanged;
        items.Add(item);
    }

    internal void ApplyFormats(Func<DownloadKind, IReadOnlyList<MediaProfile>> choices)
    {
        if (!CanEdit)
        {
            deferredFormats = choices;
            return;
        }

        formats = NamedFormats(choices);
        foreach (var item in items)
        {
            item.RefreshFormats(formats);
            ShowRowFormats(item);
        }
        UpdateBulkFormats();
        OnQueueChanged();
    }

    internal IReadOnlyList<BatchQueueItem> PendingItems() =>
        items.Where(item => item.SelectedFormat is not null && item.State is not (BatchState.Running or BatchState.Complete)).ToArray();

    internal void SetBusy(bool value)
    {
        if (CanEdit == !value) return;
        SetValue(CanEditPropertyKey, !value);
        UpdateActions();
        if (!value && deferredFormats is { } choices)
        {
            deferredFormats = null;
            ApplyFormats(choices);
        }
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo info)
    {
        base.OnRenderSizeChanged(info);
        UpdateRowLayout(info.NewSize.Width);
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs args)
    {
        base.OnPropertyChanged(args);
        if (args.Property == FontSizeProperty) UpdateRowLayout(ActualWidth);
        if (args.Property == IsLinkQueueProperty && QueueItems is not null)
        {
            UpdateSourceMode();
            ApplyFormats(IsLinkQueue ? MediaProfiles.ForDownload : MediaProfiles.ForConvert);
        }
    }

    private void UpdateRowLayout(double width) => SetValue(CompactRowsPropertyKey, width < 570 * Math.Max(1, FontSize / 13));

    private static Dictionary<DownloadKind, IReadOnlyList<MediaProfile>> NamedFormats(
        Func<DownloadKind, IReadOnlyList<MediaProfile>> choices) =>
        Kinds.ToDictionary(kind => kind, kind => (IReadOnlyList<MediaProfile>)choices(kind)
            .Where(profile => !MediaProfiles.IsCustom(profile)).ToArray());

    private void UpdateSourceMode()
    {
        SetLinkInputVisible(IsLinkQueue);
        AddFilesButton.Content = T(IsLinkQueue ? "Add more links…" : "Add files…");
        AutomationProperties.SetName(AddFilesButton, T(IsLinkQueue ? "Add more links" : "Add files to queue"));
        SingleModeButton.Content = T(IsLinkQueue ? "Single link" : "Single file");
        AutomationProperties.SetName(SingleModeButton, T(IsLinkQueue ? "Switch to single-link download" : "Switch to single-file conversion"));

        OutputFolderLabel.Text = T(IsLinkQueue ? "Save to folder (required)" : "Output folder (optional)");
        OutputFolderBox.ToolTip = T(IsLinkQueue ? "Choose a folder to save the downloads." : "Leave blank to save beside each source file.");
        AutomationProperties.SetHelpText(OutputFolderBox, (string)OutputFolderBox.ToolTip);
        AutomationProperties.SetName(OutputFolderBox, T(IsLinkQueue ? "Save to folder" : "Batch output folder"));
        AutomationProperties.SetName(BrowseFolderButton, T(IsLinkQueue ? "Browse for download folder" : "Browse for batch output folder"));

        AutomationProperties.SetName(BulkTypeBox, T(IsLinkQueue ? "Output type for all links" : "Output type for all files"));
        AutomationProperties.SetName(BulkFormatBox, T(IsLinkQueue ? "Output format for all links" : "Output format for all files"));
        AutomationProperties.SetName(QueueItems, QueueName);
        EmptyState.Text = T(IsLinkQueue ? "Added links will appear here." : "Drop media files here or choose Add files to start the queue.");
        RefreshQueue();
    }

    private void SetLinkInputVisible(bool value)
    {
        LinkInputPanel.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
        AddFilesButton.Visibility = value ? Visibility.Collapsed : Visibility.Visible;
    }

    private void RefreshQueue()
    {
        QueueTitle.Text = Count switch
        {
            0 => QueueName,
            1 => T(IsLinkQueue ? "1 link in queue" : "1 file in queue"),
            _ => Format(IsLinkQueue ? "{0} links in queue" : "{0} files in queue", Count),
        };
        EmptyState.Visibility = HasItems ? Visibility.Collapsed : Visibility.Visible;
        if (IsLinkQueue && !HasItems) SetLinkInputVisible(true);
        UpdateActions();
        OnQueueChanged();
    }

    private void UpdateActions()
    {
        AddFilesButton.IsEnabled = CanEdit;
        LinkInputPanel.IsEnabled = CanEdit;
        SingleModeButton.IsEnabled = CanEdit;
        ClearQueueButton.IsEnabled = CanEdit && HasItems;
        SettingsPanel.IsEnabled = CanEdit;
        UpdateAddLinks();
        UpdateApplyAll();
    }

    private void UpdateAddLinks() => AddLinksButton.IsEnabled = CanEdit && !string.IsNullOrWhiteSpace(LinksInput.Text);

    private void UpdateApplyAll() => ApplyAllButton.IsEnabled = HasItems && BulkFormatBox.SelectedItem is MediaProfile;

    private void UpdateBulkFormats()
    {
        if (BulkTypeBox.SelectedItem is not DownloadKind kind) return;
        var choices = formats[kind];
        var previous = BulkFormatBox.SelectedItem as MediaProfile;
        BulkFormatBox.ItemsSource = choices;
        BulkFormatBox.SelectedItem = previous is not null && choices.Contains(previous) ? previous : choices.FirstOrDefault();
        BulkFormatBox.IsEnabled = choices.Count > 0;
        UpdateApplyAll();
    }

    private void OnQueueChanged() => QueueChanged?.Invoke();

    private void OnRowKindChanged(BatchQueueItem item)
    {
        ShowRowFormats(item);
        OnQueueChanged();
    }

    private void ShowRowFormats(BatchQueueItem item)
    {
        if (QueueItems.ItemContainerGenerator.ContainerFromItem(item) is ContentPresenter { IsLoaded: true, ContentTemplate: { } template } row
            && template.FindName("RowFormatBox", row) is ComboBox picker)
            ShowRowFormats(picker, item);
    }

    private static void ShowRowFormats(ComboBox picker, BatchQueueItem item)
    {
        if (!ReferenceEquals(picker.ItemsSource, item.Formats)) picker.ItemsSource = item.Formats;
        picker.SelectedItem = item.SelectedFormat;
    }

    private void LoadRowFormats(object sender, RoutedEventArgs args)
    {
        if (sender is ComboBox { DataContext: BatchQueueItem item } picker) ShowRowFormats(picker, item);
    }

    private void ChangeRowFormat(object sender, SelectionChangedEventArgs args)
    {
        if (!CanEdit || sender is not ComboBox { DataContext: BatchQueueItem item, SelectedItem: MediaProfile profile }
            || item.SelectedFormat == profile) return;

        item.ApplyTarget(item.Kind, profile);
        OnQueueChanged();
    }

    private void RequestSourceInput(object sender, RoutedEventArgs args)
    {
        if (IsLinkQueue) FocusLinkInput();
        else AddFilesRequested?.Invoke();
    }

    private void RequestLinks(object sender, RoutedEventArgs args)
    {
        if (CanEdit && !string.IsNullOrWhiteSpace(LinksInput.Text)) LinksRequested?.Invoke(LinksInput.Text);
    }

    private void RequestFolder(object sender, RoutedEventArgs args) => BrowseFolderRequested?.Invoke();

    private void RequestSingleMode(object sender, RoutedEventArgs args) => SingleModeRequested?.Invoke();

    private void ApplyToAll(object sender, RoutedEventArgs args)
    {
        if (!CanEdit || BulkTypeBox.SelectedItem is not DownloadKind kind || BulkFormatBox.SelectedItem is not MediaProfile profile) return;
        foreach (var item in items)
        {
            item.ApplyTarget(kind, profile);
            ShowRowFormats(item);
        }
        OnQueueChanged();
    }

    private void ClearQueue(object sender, RoutedEventArgs args)
    {
        if (!CanEdit || !HasItems) return;
        FocusSourceInput();
        foreach (var item in items) item.KindChanged -= OnRowKindChanged;
        items.Clear();
        RefreshQueue();
    }

    private void RemoveFile(object sender, RoutedEventArgs args)
    {
        if (!CanEdit || sender is not FrameworkElement { DataContext: BatchQueueItem item } || !items.Remove(item)) return;
        item.KindChanged -= OnRowKindChanged;
        if (!HasItems) FocusSourceInput();
        RefreshQueue();
    }

    private void FocusSourceInput()
    {
        if (IsLinkQueue) FocusLinkInput();
        else AddFilesButton.Focus();
    }
}

internal sealed class BatchQueueItem : INotifyPropertyChanged
{
    private readonly bool isLink;
    private IReadOnlyDictionary<DownloadKind, IReadOnlyList<MediaProfile>> catalog;
    private DownloadKind kind;
    private MediaProfile? selectedFormat;
    private string? outputPath;
    private string? errorMessage;

    internal BatchQueueItem(string source, DownloadKind kind, IReadOnlyDictionary<DownloadKind, IReadOnlyList<MediaProfile>> catalog,
        string? linkLabel = null)
    {
        this.catalog = catalog;
        this.kind = kind;
        Source = source;
        FileName = linkLabel ?? Path.GetFileName(source);
        SourceDescription = linkLabel ?? source;
        isLink = linkLabel is not null;
        Formats = catalog[kind];
        selectedFormat = Formats.FirstOrDefault();
    }

    internal event Action<BatchQueueItem>? KindChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Source { get; }
    public string FileName { get; }
    public string SourceDescription { get; }
    public IReadOnlyList<DownloadKind> Kinds => BatchQueueView.Kinds;
    internal IReadOnlyList<MediaProfile> Formats { get; private set; }
    public bool HasFormats => Formats.Count > 0;

    public DownloadKind Kind
    {
        get => kind;
        set
        {
            if (kind == value) return;
            ApplyTarget(value, null);
            KindChanged?.Invoke(this);
        }
    }

    public string? FormatName => selectedFormat is { } format ? T(format.Name) : null;

    internal BatchState State { get; private set; } = BatchState.Ready;
    internal MediaProfile? SelectedFormat => selectedFormat;
    internal MediaProfile Profile => selectedFormat ?? throw new InvalidOperationException(T("Choose an output format before converting."));

    public string StatusText => T(State switch
    {
        BatchState.Running => isLink ? "Downloading…" : "Converting…",
        BatchState.Complete => "Completed",
        BatchState.Failed => "Failed",
        BatchState.Canceled => "Canceled",
        _ => selectedFormat is null ? "Choose a format" : "Ready",
    });

    public string? Detail => errorMessage is not null && outputPath is not null
        ? $"{errorMessage}{Environment.NewLine}{outputPath}"
        : errorMessage ?? outputPath ?? (HasFormats ? null : T("Choose another output type to see available formats."));

    public string DetailName => (State switch
    {
        BatchState.Failed when outputPath is not null => "Error and output path for ",
        BatchState.Failed => "Error for ",
        BatchState.Complete => "Output path for ",
        _ => "Details for ",
    }) + FileName;

    internal void RefreshFormats(IReadOnlyDictionary<DownloadKind, IReadOnlyList<MediaProfile>> formats)
    {
        catalog = formats;
        ApplyTarget(kind, selectedFormat);
    }

    internal void ApplyTarget(DownloadKind target, MediaProfile? preferred)
    {
        var choices = catalog[target];
        var next = preferred is not null && choices.Contains(preferred) ? preferred : choices.FirstOrDefault();
        bool typeChanged = target != kind;
        bool formatChanged = selectedFormat != next;
        bool choicesChanged = !Formats.SequenceEqual(choices);
        kind = target;
        selectedFormat = next;

        if (choicesChanged)
        {
            Formats = choices;
            Notify(nameof(HasFormats));
        }
        if (typeChanged) Notify(nameof(Kind));
        if (formatChanged) Notify(nameof(FormatName));
        if (typeChanged || formatChanged) SetResult(BatchState.Ready, null, null);
    }

    internal void ApplyResult(BatchUpdate update) => SetResult(update.State, update.Output, update.Error);

    private void SetResult(BatchState state, string? output, string? error)
    {
        State = state;
        outputPath = output;
        errorMessage = error;
        Notify(nameof(StatusText));
        Notify(nameof(Detail));
        Notify(nameof(DetailName));
    }

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
