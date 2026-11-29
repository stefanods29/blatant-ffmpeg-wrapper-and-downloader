using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using Microsoft.Win32;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class MainWindow
{
    private bool batchMode;
    private bool highlightingFileDrop;
    private string? jobCompletion;

    private void InitializeBatch()
    {
        RefreshBatchFormats();
        BatchView.AddFilesRequested += () => ChooseConvertFiles(forceQueue: true);
        BatchView.BrowseFolderRequested += () =>
        {
            if (PickFolder(BatchView.OutputFolder, GetWindow(BatchView)) is { } folder) BatchView.OutputFolder = folder;
        };
        BatchView.SingleModeRequested += () => SetBatchMode(false);
        BatchView.QueueChanged += UpdateConvertAction;
        ConvertQueueButton.Click += (_, _) => SetBatchMode(true);

        ConvertPage.AllowDrop = true;
        ConvertPage.PreviewDragEnter += ShowFileDropTarget;
        ConvertPage.PreviewDragOver += ShowFileDropTarget;
        ConvertPage.PreviewDragLeave += (_, _) => MarkFileDropTarget(false);
        ConvertPage.PreviewDrop += (_, e) =>
        {
            MarkFileDropTarget(false);
            if (!e.Data.GetDataPresent(DataFormats.FileDrop, autoConvert: false)) return;
            e.Handled = true;
            e.Effects = DragDropEffects.None;
            if (job is not null || (e.AllowedEffects & DragDropEffects.Copy) == 0) return;
            if (e.Data.GetData(DataFormats.FileDrop, autoConvert: false) is not string[] paths) return;
            if (ReceiveConversionFiles(paths, forceQueue: batchMode)) e.Effects = DragDropEffects.Copy;
        };
        UpdateConvertAction();
    }

    private void ShowFileDropTarget(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop, autoConvert: false)) return;
        bool canDrop = job is null && (e.AllowedEffects & DragDropEffects.Copy) != 0;
        e.Effects = canDrop ? DragDropEffects.Copy : DragDropEffects.None;
        MarkFileDropTarget(canDrop);
        e.Handled = true;
    }

    private void MarkFileDropTarget(bool highlighted)
    {
        if (highlightingFileDrop == highlighted) return;
        highlightingFileDrop = highlighted;
        ConvertPage.SetResourceReference(Border.BorderBrushProperty, highlighted ? "AccentBrush" : "DividerBrush");
    }

    private void ChooseConvertFiles(bool forceQueue = false)
    {
        if (job is not null) return;
        var dialog = new OpenFileDialog { Title = T("Choose media files"), Multiselect = true, Filter = T("All files") + "|*.*" };
        if (File.Exists(ConvertInput.Text))
            dialog.InitialDirectory = Path.GetDirectoryName(Path.GetFullPath(ConvertInput.Text))!;
        if (dialog.ShowDialog(GetWindow(ConvertPage) ?? this) == true) ReceiveConversionFiles(dialog.FileNames, forceQueue || batchMode);
    }

    private bool ReceiveConversionFiles(IEnumerable<string> paths, bool forceQueue)
    {
        var files = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int skipped = 0;
        foreach (string path in paths)
        {
            if (!File.Exists(path))
            {
                skipped++;
                continue;
            }
            string fullPath = Path.GetFullPath(path);
            if (seen.Add(fullPath)) files.Add(fullPath);
        }

        if (files.Count == 0)
        {
            ReportError(T("Choose one or more media files. Folders are skipped."));
            return false;
        }

        if (skipped > 0) WriteLog(Format("Skipped {0} folder(s) or unavailable files.", skipped));
        if (!forceQueue && files.Count == 1)
        {
            ConvertInput.Text = files[0];
            return true;
        }

        int added = BatchView.AddFiles(files);
        SetBatchMode(true);
        if (added == 0) WriteLog(T("Those files are already in the conversion queue."));
        UpdateConvertAction();
        return true;
    }

    private void SetBatchMode(bool enabled)
    {
        if (job is not null || batchMode == enabled) return;
        batchMode = enabled;
        ConvertForm.Visibility = VisibleWhen(!enabled);
        BatchView.Visibility = VisibleWhen(enabled);
        SetPreviewLayout();
        UpdateConvertPreview();
        UpdateConvertAction();
    }

    private void RefreshBatchFormats()
    {
        BatchView.ApplyFormats(kind => AvailableProfiles(MediaProfiles.ForConvert(kind)));
        DownloadQueueView.ApplyFormats(kind => AvailableProfiles(MediaProfiles.ForDownload(kind)));
    }

    private void UpdateConvertAction()
    {
        int count = BatchView.PendingItems().Count;
        ConvertQueueButton.Visibility = VisibleWhen(!batchMode && BatchView.HasItems);
        ConvertQueueButton.Content = Format("Open queue ({0})", BatchView.Count);
        ConvertQueueButton.IsEnabled = job is null;
        BrowseConvertInput.IsEnabled = job is null;
        ConvertNavigationButtons.IsEnabled = job is null;
        ConvertRun.IsEnabled = CanRunToolJob && (batchMode ? count > 0 : ConvertPreset.SelectedItem is MediaProfile);
        ConvertRun.Content = !batchMode ? T("Convert") : count switch
        {
            0 => T("Convert all"),
            1 => T("Convert 1 file"),
            _ => Format("Convert {0} files", count),
        };
        AutomationProperties.SetName(ConvertRun, batchMode ? (string)ConvertRun.Content : T("Convert file"));
    }

    private async Task ConvertBatchAsync(CancellationToken cancellationToken)
    {
        var executable = RequireTool("ffmpeg");
        var rows = BatchView.PendingItems();
        if (rows.Count == 0) return;
        var requests = rows.Select(row => new BatchRequest(row.Source, row.Profile)).ToArray();
        string outputFolder = BatchView.OutputFolder.Trim();
        string? folder = outputFolder.Length == 0 ? null : outputFolder;
        JobProgress.IsIndeterminate = false;

        void Update(BatchUpdate change)
        {
            rows[change.Index].ApplyResult(change);
            if (change.State == BatchState.Running)
                SetJobStatus(Format("Converting {0} of {1}", change.Index + 1, rows.Count));
            else if (change.State is BatchState.Complete or BatchState.Failed)
                JobProgress.Value = 100d * (change.Index + 1) / rows.Count;
        }

        var result = await BatchConversion.RunAsync(executable, requests, folder, change =>
        {
            if (Dispatcher.CheckAccess()) Update(change);
            else Dispatcher.Invoke(() => Update(change));
        }, WriteLog, cancellationToken);

        jobCompletion = result.Failed == 0
            ? result.Succeeded == 1 ? T("Converted 1 file") : Format("Converted {0} files", result.Succeeded)
            : Format("Converted {0} of {1} · {2} failed", result.Succeeded, rows.Count, result.Failed);
    }
}
