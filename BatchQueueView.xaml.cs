using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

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
    private string QueueName => IsLinkQueue ? "Download queue" : "Conversion queue";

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

    private void AddItem(BatchQueueItem item)
    {
        item.KindChanged += OnRowKindChanged;
        items.Add(item);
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

    public string? FormatName => selectedFormat?.Name;

    internal BatchState State { get; private set; } = BatchState.Ready;
    internal MediaProfile? SelectedFormat => selectedFormat;
    internal MediaProfile Profile => selectedFormat ?? throw new InvalidOperationException("Choose an output format before converting.");

    public string StatusText => State switch
    {
        BatchState.Running => isLink ? "Downloading…" : "Converting…",
        BatchState.Complete => "Completed",
        BatchState.Failed => "Failed",
        BatchState.Canceled => "Canceled",
        _ => selectedFormat is null ? "Choose a format" : "Ready",
    };

    public string? Detail => errorMessage is not null && outputPath is not null
        ? $"{errorMessage}{Environment.NewLine}{outputPath}"
        : errorMessage ?? outputPath ?? (HasFormats ? null : "Choose another output type to see available formats.");

    public string DetailName => (State switch
    {
        BatchState.Failed when outputPath is not null => "Error and output path for ",
        BatchState.Failed => "Error for ",
        BatchState.Complete => "Output path for ",
        _ => "Details for ",
    }) + FileName;

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
