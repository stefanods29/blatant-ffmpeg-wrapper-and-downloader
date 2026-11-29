using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Automation;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class MainWindow
{
    private bool downloadQueueMode;
    private bool downloadQueueInitialized;

    private void InitializeDownloadQueue()
    {
        DownloadQueueView.LinksRequested += text => QueueDownloadLinks(SplitLinkEntries(text));
        DownloadQueueView.BrowseFolderRequested += () =>
        {
            if (PickFolder(DownloadQueueView.OutputFolder, GetWindow(DownloadQueueView)) is { } folder)
                DownloadQueueView.OutputFolder = folder;
        };
        DownloadQueueView.SingleModeRequested += () => SetDownloadQueueMode(false);
        DownloadQueueView.QueueChanged += UpdateDownloadAction;
        DownloadQueueButton.Click += (_, _) =>
        {
            if (job is not null) return;
            string[] entries = SplitLinkEntries(DownloadUrl.Text);
            if (entries.Length == 0) SetDownloadQueueMode(true);
            else QueueDownloadLinks(entries);
        };
        DownloadUrl.TextChanged += (_, _) => UpdateDownloadAction();
        DataObject.AddPastingHandler(DownloadUrl, PasteDownloadLinks);
        UpdateDownloadAction();
    }

    private void PasteDownloadLinks(object sender, DataObjectPastingEventArgs e)
    {
        if (job is not null) return;
        var data = e.SourceDataObject;
        string? text = data.GetData(DataFormats.UnicodeText, autoConvert: false) as string
            ?? data.GetData(DataFormats.Text, autoConvert: false) as string;
        if (string.IsNullOrWhiteSpace(text)) return;
        string[] entries = SplitLinkEntries(text);
        if (entries.Length <= 1) return;
        e.CancelCommand();
        QueueDownloadLinks(entries);
    }

    private static string[] SplitLinkEntries(string text) =>
        text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static bool TryDownloadLink(string entry, [NotNullWhen(true)] out Uri? link) =>
        Uri.TryCreate(entry.Trim(), UriKind.Absolute, out link)
        && (link.Scheme is "http" or "https") && link.Host.Length > 0 && link.UserInfo.Length == 0;

    private void QueueDownloadLinks(IEnumerable<string> entries)
    {
        if (job is not null) return;
        var links = new List<Uri>();
        int invalid = 0;
        foreach (string entry in entries)
        {
            if (TryDownloadLink(entry, out var link)) links.Add(link);
            else invalid++;
        }

        if (links.Count == 0)
        {
            ReportError(T("Paste at least one valid HTTP or HTTPS link."));
            return;
        }

        int added = DownloadQueueView.AddLinks(links);
        SetDownloadQueueMode(true);
        string status = added switch
        {
            0 => T("Those links are already in the queue"),
            1 => T("Added 1 link"),
            _ => Format("Added {0} links", added),
        };
        if (invalid > 0) status += " · " + (invalid == 1 ? T("Skipped 1 invalid entry") : Format("Skipped {0} invalid entries", invalid));
        SetJobStatus(status);
        if (invalid > 0) WriteLog(status);
        else DownloadQueueView.ClearLinkInput();
        UpdateDownloadAction();
    }

    private void SetDownloadQueueMode(bool enabled)
    {
        if (job is not null || downloadQueueMode == enabled) return;
        if (enabled && !downloadQueueInitialized)
        {
            DownloadQueueView.OutputFolder = DownloadFolder.Text;
            downloadQueueInitialized = true;
        }

        downloadQueueMode = enabled;
        DownloadForm.Visibility = VisibleWhen(!enabled);
        DownloadQueueView.Visibility = VisibleWhen(enabled);
        UpdateDownloadAction();
        if (enabled && !DownloadQueueView.HasItems) DownloadQueueView.FocusLinkInput();
        else if (enabled) DownloadRun.Focus();
        else DownloadUrl.Focus();
    }

    private void UpdateDownloadAction()
    {
        bool multiple = !downloadQueueMode && SplitLinkEntries(DownloadUrl.Text).Length > 1;
        int count = downloadQueueMode ? DownloadQueueView.PendingItems().Count : 0;
        DownloadQueueButton.Content = string.IsNullOrWhiteSpace(DownloadUrl.Text)
            ? DownloadQueueView.HasItems ? Format("Open queue ({0})", DownloadQueueView.Count) : T("Open link queue")
            : T("Add to queue");
        DownloadQueueButton.IsEnabled = job is null;
        DownloadRun.IsEnabled = (multiple ? job is null : CanRunToolJob) && (!downloadQueueMode || count > 0);
        DownloadRun.Content = downloadQueueMode ? count switch
        {
            0 => T("Download all"),
            1 => T("Download 1 link"),
            _ => Format("Download {0} links", count),
        } : T(multiple ? "Review links" : "Download media");
        AutomationProperties.SetName(DownloadRun, (string)DownloadRun.Content);
    }

    private async Task StartDownloadAsync()
    {
        if (downloadQueueMode)
        {
            await RunJobAsync(T("Downloading links"), DownloadBatchAsync);
            return;
        }

        string[] entries = SplitLinkEntries(DownloadUrl.Text);
        if (entries.Length > 1) QueueDownloadLinks(entries);
        else await RunJobAsync(T("Downloading media"), DownloadAsync);
    }

    private async Task DownloadAsync(CancellationToken cancellationToken)
    {
        if (!TryDownloadLink(DownloadUrl.Text, out var link))
            throw new InvalidOperationException(T("Paste a valid HTTP or HTTPS media link."));

        var request = new DownloadRequest(link, (DownloadKind)DownloadKindBox.SelectedItem, (MediaProfile)DownloadPreset.SelectedItem,
            DownloadCustomExtension.Text, DownloadCustomOptions.Text);
        await DownloadPipeline.RunAsync(FindTool("ffmpeg"), request, DownloadFolder.Text.Trim(), WriteLog, (done, total) =>
        {
            void Update()
            {
                SetJobStatus(Format("Saved file {0} of {1}", done, total));
                JobProgress.IsIndeterminate = false;
                JobProgress.Value = 100d * done / total;
            }

            if (Dispatcher.CheckAccess()) Update();
            else Dispatcher.Invoke(Update);
        }, cancellationToken);
    }

    private async Task DownloadBatchAsync(CancellationToken cancellationToken)
    {
        var rows = DownloadQueueView.PendingItems();
        if (rows.Count == 0) return;
        var requests = rows.Select(row => new DownloadRequest(new Uri(row.Source), row.Kind, row.Profile)).ToArray();
        JobProgress.IsIndeterminate = false;

        void Update(BatchUpdate change)
        {
            rows[change.Index].ApplyResult(change);
            if (change.State == BatchState.Running)
                SetJobStatus(Format("Downloading link {0} of {1}", change.Index + 1, rows.Count));
            else if (change.State is BatchState.Complete or BatchState.Failed)
                JobProgress.Value = 100d * (change.Index + 1) / rows.Count;
        }

        var result = await DownloadPipeline.RunBatchAsync(FindTool("ffmpeg"), requests, DownloadQueueView.OutputFolder.Trim(), change =>
        {
            if (Dispatcher.CheckAccess()) Update(change);
            else Dispatcher.Invoke(() => Update(change));
        }, WriteLog, cancellationToken);

        jobCompletion = result.Failed == 0
            ? result.Succeeded == 1 ? T("Downloaded 1 link") : Format("Downloaded {0} links", result.Succeeded)
            : Format("Downloaded {0} of {1} · {2} failed", result.Succeeded, rows.Count, result.Failed);
    }
}
