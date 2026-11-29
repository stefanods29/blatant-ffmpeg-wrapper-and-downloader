using System.ComponentModel;
using System.Globalization;
using System.IO;
#if PUBLIC_RELEASE
using System.Net.Http;
#endif
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using FFmpegStudio.Localization;
using Microsoft.Win32;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class MainWindow : Window
{
    private const int LogLimit = 70_000;
    private readonly object logLock = new();
    private readonly StringBuilder pendingLog = new();
    private readonly DispatcherTimer logTimer = new() { Interval = TimeSpan.FromMilliseconds(120) };
    private readonly string settingsPath = Path.Combine(SettingsDirectory, "settings.json");

    private ToolSettings settings = new();
    private CancellationTokenSource? job;
    private ProcessInput? processInput;
    private bool gracefulStop;
    private bool stopping;
    private bool closeAfterJob;
    private bool showJobStatusInHeader;
    private string suggestedOutput = "";
    private (FrameworkElement Button, FrameworkElement Page, string Title, string Description)[] pages = [];

#if PUBLIC_RELEASE
    private CancellationTokenSource? toolSetup;
    private bool CanRunToolJob => job is null && toolSetup is null;
#else
    private bool CanRunToolJob => job is null;
#endif

    private static readonly ReferenceItem[] ReferenceItems =
    [
        new("Full option list", ["-h", "full"]), new("Encoders", ["-encoders"]),
        new("Decoders", ["-decoders"]), new("Filters", ["-filters"]),
        new("Muxers · output formats", ["-muxers"]), new("Demuxers · input formats", ["-demuxers"]),
        new("Codecs", ["-codecs"]), new("Protocols", ["-protocols"]),
        new("Devices", ["-devices"]), new("Hardware accelerators", ["-hwaccels"]),
        new("Pixel formats", ["-pix_fmts"]), new("Sample formats", ["-sample_fmts"]),
        new("Channel layouts", ["-layouts"]), new("Bitstream filters", ["-bsfs"]),
        new("Build configuration", ["-buildconf"]), new("Version", ["-version"]),
    ];

    public MainWindow()
    {
        LoadSettings();
        AppLanguage.Configure(settings.Language);
        InitializeComponent();
        Language = XmlLanguage.GetLanguage(AppLanguage.Code);
        SourceInitialized += (_, _) => SetTitleBarTheme(this);
        Closing += OnClosing;
        Closed += (_, _) =>
        {
            logTimer.Stop();
        };
        logTimer.Tick += (_, _) => FlushLog();
        logTimer.Start();
        pages =
        [
            (ConvertNav, ConvertPage, T("Convert"), T("Choose or drop files, then pick the formats you want to save.")),
            (DownloadNav, DownloadPage, T("Download"), T("Paste links and choose how to save them.")),
            (CommandNav, CommandPage, T("Command editor"), T("Run FFmpeg or FFprobe with your own arguments.")),
            (InspectNav, InspectPage, T("Media inspector"), T("Read a file’s streams, metadata, chapters, and container details.")),
            (ReferenceNav, ReferencePage, T("FFmpeg reference"), T("Browse the features and options in your installed build.")),
            (AppearanceNav, AppearancePage, T("Appearance"), T("Change the theme, typography, and layout.")),
        ];
        foreach (var entry in pages)
        {
            if (entry.Button is Button button) button.Click += (_, _) => ShowPage(entry.Page);
        }
        InitializeConvertNavigation();
        InitializeFormatCatalog();

        InitializeFormatChoices();
        InitializeBatch();
        CommandTool.ItemsSource = new[] { "ffmpeg", "ffprobe" };
        CommandTool.SelectedIndex = 0;
        ReferenceTopic.ItemsSource = ReferenceItems;
        ReferenceTopic.SelectedIndex = 1;

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var downloads = Path.Combine(home, "Downloads");
        DownloadFolder.Text = Directory.Exists(downloads) ? downloads : home;
        InitializeDownloadQueue();

        BindButtons();
        BindFormatChoices();
        BindKeyboardShortcuts();
        UpdateToolStatus();
        InitializeAppearance();
        InitializeDockLayouts();
        UpdateConvertPreview();
        SetBusy(false);
        SetJobStatus(T("Ready"), showInHeader: false);
#if PUBLIC_RELEASE
        Loaded += OnPublicReleaseLoaded;
        ToolSetupRetryButton.Click += async (_, _) => await RunToolSetupAsync();
#endif
    }

#if PUBLIC_RELEASE
    private async void OnPublicReleaseLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnPublicReleaseLoaded;
        if (!MediaToolSetup.IsInstalled) await RunToolSetupAsync();
    }

    private async Task RunToolSetupAsync()
    {
        if (!CanRunToolJob) return;
        using var current = new CancellationTokenSource();
        toolSetup = current;
        UpdateToolActions();

        ToolSetupRetryButton.Visibility = Visibility.Collapsed;
        ToolSetupProgress.Visibility = Visibility.Visible;
        ToolSetupStatus.Text = T("Downloading media tools for first launch…");
        ToolSetupBanner.Visibility = Visibility.Visible;
        AnnounceStatus(ToolSetupStatus);
        try
        {
            await Task.Run(() => MediaToolSetup.EnsureInstalledAsync(current.Token), current.Token);
            ToolSetupBanner.Visibility = Visibility.Collapsed;
        }
        catch (OperationCanceledException) when (current.IsCancellationRequested) { }
        catch (Exception ex) when (ex is HttpRequestException or IOException or InvalidDataException or UnauthorizedAccessException or TimeoutException)
        {
            ToolSetupRetryButton.Visibility = Visibility.Visible;
            ToolSetupStatus.Text = T("Tool setup failed. See Activity for details.");
            AnnounceStatus(ToolSetupStatus);
            WriteLog(Format("Tool setup failed. {0}", ex.Message));
        }
        finally
        {
            toolSetup = null;
            ToolSetupProgress.Visibility = Visibility.Collapsed;
            UpdateToolActions();
            FlushLog();
        }

        if (current.IsCancellationRequested)
        {
            _ = Dispatcher.InvokeAsync(Close);
            return;
        }

        UpdateToolStatus();
        await ReadAvailableFormatsAsync();
    }
#endif

    private void BindButtons()
    {
        ToolsButton.Click += (_, _) => EditTools();
        LanguageButton.Click += (_, _) => EditLanguage();
        ClearLogButton.Click += (_, _) =>
        {
            lock (logLock) pendingLog.Clear();
            ActivityLog.Clear();
        };
        StopButton.Click += (_, _) => StopJob();
        HeaderStopButton.Click += (_, _) => StopJob();

        BrowseConvertInput.Click += (_, _) => ChooseConvertFiles();
        BrowseConvertOutput.Click += (_, _) =>
        {
            string? extension = (ConvertPreset.SelectedItem as MediaProfile)?.Extension;
            if (ChooseOutput(ConvertOutput, extension, allowOverwrite: ConvertOverwrite.IsChecked == true,
                initialDirectory: LastConversionDirectory()))
                RememberConversionDestination(ConvertOutput.Text);
        };
        foreach (TextBox field in new[] { ConvertOutput, ConvertStart, ConvertDuration, ConvertVideoFilter, ConvertExtra })
        {
            field.TextChanged += (_, _) => UpdateConvertPreview();
        }
        ConvertOverwrite.Checked += (_, _) => UpdateConvertPreview();
        ConvertOverwrite.Unchecked += (_, _) => UpdateConvertPreview();
        ConvertRun.Click += async (_, _) =>
        {
            if (batchMode) await RunJobAsync(T("Converting files"), ConvertBatchAsync);
            else await RunJobAsync(T("Converting media"), ConvertAsync);
        };
        ConvertCopy.Click += (_, _) => CopyText(ConvertPreview.Text);
        ConvertToCommand.Click += (_, _) =>
        {
            try { OpenCommand("ffmpeg", BuildConversion(requireFiles: false).Arguments); }
            catch (FormatException ex) { ReportError(ex.Message); }
        };

        BrowseDownloadFolder.Click += (_, _) => ChooseFolder(DownloadFolder);
        DownloadRun.Click += async (_, _) => await StartDownloadAsync();

        InsertCommandInput.Click += (_, _) => InsertInput();
        BrowseCommandWorkingDirectory.Click += (_, _) => ChooseFolder(CommandWorkingDirectory);
        BrowseCommandInputFile.Click += (_, _) => ChooseFile(CommandInputFile, "Select file for standard input");
        BrowseCommandOutputFile.Click += (_, _) => ChooseOutput(CommandOutputFile, null,
            "Save standard output to a new file", allowOverwrite: false);
        CommandRun.Click += async (_, _) => await RunJobAsync(T("Running command"), RunCommandAsync);
        CommandSend.Click += async (_, _) => await SendInputAsync();
        CommandStdin.KeyDown += async (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.Enter && CommandSend.IsEnabled)
            {
                e.Handled = true;
                await SendInputAsync();
            }
        };
        CommandCopy.Click += (_, _) =>
        {
            try
            {
                var command = ReadCommand();
                CopyText(MediaProcess.DisplayCommand(FindTool(command.Tool) ?? command.Tool, command.Arguments));
            }
            catch (FormatException ex) { ReportError(ex.Message); }
        };

        BrowseInspectInput.Click += (_, _) => ChooseFile(InspectInput);
        InspectRun.Click += async (_, _) => await RunJobAsync(T("Inspecting media"), InspectAsync);
        InspectCopy.Click += (_, _) => CopyText(InspectOutput.Text);
        ReferenceRun.Click += async (_, _) => await RunJobAsync(T("Reading FFmpeg reference"), ShowReferenceAsync);
        ReferenceCopy.Click += (_, _) => CopyText(ReferenceOutput.Text);
        ReferenceToCommand.Click += (_, _) =>
        {
            try { OpenCommand("ffmpeg", BuildReferenceArguments()); }
            catch (FormatException ex) { ReportError(ex.Message); }
        };
    }

    private void BindKeyboardShortcuts()
    {
        FrameworkElement[] firstFields = [ConvertInput, DownloadUrl, CommandArguments, InspectInput, ReferenceDetail, AppearanceNav];
        Button?[] runActions = [ConvertRun, DownloadRun, CommandRun, InspectRun, ReferenceRun, null];
        for (int i = 0; i < pages.Length; i++)
        {
            string key = $"Ctrl+{i + 1}";
            AutomationProperties.SetAcceleratorKey(pages[i].Button, key);
            pages[i].Button.ToolTip = $"{pages[i].Title} ({key})";
            if (runActions[i] is { } run)
            {
                AutomationProperties.SetAcceleratorKey(run, "Ctrl+Enter");
                run.ToolTip = "Ctrl+Enter";
            }
        }

        void HandleWorkspaceKey(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.D0)
            {
                ResetAppearance();
                e.Handled = true;
                return;
            }
            if (Keyboard.Modifiers != ModifierKeys.Control) return;
            if (e.Key == Key.L)
            {
                Activate();
                LayoutsMenu.FocusMenu();
                e.Handled = true;
                return;
            }
            int index = (int)e.Key - (int)Key.D1;
            if (index >= 0 && index < pages.Length)
            {
                ShowPage(pages[index].Page);
                if (pages[index].Page == ConvertPage) ConvertNav.IsExpanded = true;
                if (pages[index].Page == AppearancePage) AppearancePage.FocusThemeChoice();
                else if (pages[index].Page == ConvertPage && batchMode)
                    BatchView.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
                else if (pages[index].Page == DownloadPage && downloadQueueMode) DownloadQueueView.FocusLinkInput();
                else firstFields[index].Focus();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter && Keyboard.FocusedElement != CommandStdin)
            {
                int active = Array.FindIndex(pages, entry => entry.Page.IsVisible);
                if (active < 0 || runActions[active] is not { IsEnabled: true } button) return;
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent, button));
                e.Handled = true;
            }
        }

        PreviewKeyDown += HandleWorkspaceKey;
        foreach (FrameworkElement panel in new FrameworkElement[] { NavigationRail, dockWorkspaceContent, ConvertCommandPane, ActivityDock })
        {
            panel.PreviewKeyDown += (sender, e) =>
            {
                if (GetWindow(panel) != this) HandleWorkspaceKey(sender, e);
            };
        }
    }

    private void ShowPage(FrameworkElement page)
    {
        HideFormatCatalog();
        AdvancedToolsNav.IsExpanded = page != ConvertPage && page != DownloadPage;
        foreach (var entry in pages)
        {
            bool active = entry.Page == page;
            entry.Page.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            entry.Button.Tag = active ? "Active" : null;
            if (active)
            {
                PageTitle.Text = entry.Title;
                PageDescription.Text = entry.Description;
            }
        }
        UpdateConvertNavigation(page == ConvertPage);
        ChangeDock(dock => dock.ShowPanel("workspace"));
    }

    private void SuggestOutput()
    {
        var input = ConvertInput.Text.Trim();
        var extension = (ConvertPreset.SelectedItem as MediaProfile)?.Extension;
        if (ConvertOutput.Text.Length == 0 || ConvertOutput.Text == suggestedOutput)
        {
            try
            {
                suggestedOutput = input.Length == 0 || string.IsNullOrEmpty(extension)
                    ? ""
                    : Path.Combine(LastConversionDirectory() ?? Path.GetDirectoryName(input) ?? "",
                        $"{Path.GetFileNameWithoutExtension(input)}-converted.{extension}");
                ConvertOutput.Text = suggestedOutput;
            }
            catch (ArgumentException) { }
        }
        UpdateConvertPreview();
    }

    private void UpdateConvertPreview()
    {
        ConvertToCommand.IsEnabled = !batchMode && ConvertPreset.SelectedItem is MediaProfile;
        if (batchMode)
        {
            ConvertPreview.Text = T("Each queued file uses its selected format. Commands appear in Activity during the batch.");
            return;
        }
        if (ConvertPreset.SelectedItem is not MediaProfile)
        {
            ConvertPreview.Clear();
            return;
        }
        try
        {
            ConvertPreview.Text = MediaProcess.DisplayCommand("ffmpeg", BuildConversion(requireFiles: false).Arguments);
        }
        catch (FormatException ex) { ConvertPreview.Text = ex.Message; }
    }

    private (string Input, string Output, List<string> Arguments) BuildConversion(bool requireFiles)
    {
        var profile = (MediaProfile)ConvertPreset.SelectedItem;
        var input = ConvertInput.Text.Trim();
        var output = ConvertOutput.Text.Trim();
        if (requireFiles)
        {
            input = RequireFile(input, T("Choose a readable input file."));
            if (output.Length == 0) throw new InvalidOperationException(T("Choose an output file."));
            output = Path.GetFullPath(output);
            if (profile.Extension.Length > 0)
            {
                if (!Path.HasExtension(output)) output = Path.ChangeExtension(output, profile.Extension);
                else if (!MatchesExtension(output, profile.Extension))
                    throw new InvalidOperationException(Format("Use .{0} for this format, or choose Custom format.", profile.Extension));
            }
            if (!Directory.Exists(Path.GetDirectoryName(output))) throw new DirectoryNotFoundException(T("The output folder does not exist."));
            if (string.Equals(input, output, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(T("Choose a different path for the output file."));
            if (ConvertOverwrite.IsChecked != true && File.Exists(output))
                throw new IOException(T("The output file already exists. Choose a new name or enable overwrite."));
        }
        else
        {
            if (input.Length == 0) input = "input.mp4";
            if (output.Length == 0) output = "output." + (profile.Extension.Length == 0 ? "ext" : profile.Extension);
        }

        List<string> args = ["-hide_banner", ConvertOverwrite.IsChecked == true ? "-y" : "-n"];
        AddOption(args, "-ss", ConvertStart.Text);
        args.AddRange(["-i", input]);
        AddOption(args, "-t", ConvertDuration.Text);
        string videoFilter = conversionCategory is FormatCategory.Audio or FormatCategory.Subtitles or FormatCategory.Other
            ? "" : ConvertVideoFilter.Text;
        args.AddRange(profile.OutputOptions(videoFilter));
        if (MediaProfiles.IsCustom(profile))
        {
            if (conversionCategory == FormatCategory.Audio) args.Add("-vn");
            if (conversionCategory == FormatCategory.Image) args.AddRange(["-an", "-frames:v", "1"]);
        }
        args.AddRange(MediaProcess.ParseArguments(ConvertExtra.Text));
        args.Add(output);
        return (input, output, args);
    }

    private static void AddOption(List<string> args, string option, string value)
    {
        if (!string.IsNullOrWhiteSpace(value)) args.AddRange([option, value.Trim()]);
    }

    private async Task ConvertAsync(CancellationToken cancellationToken)
    {
        var executable = RequireTool("ffmpeg");
        var (input, output, args) = BuildConversion(requireFiles: true);
        if (ConvertOutput.Text == suggestedOutput) suggestedOutput = output;
        ConvertOutput.Text = output;
        using var inputGuard = new FileStream(input, FileMode.Open, FileAccess.Read, FileShare.Read);
        double? start = ReadTime(ConvertStart.Text);
        double? duration = ReadTime(ConvertDuration.Text);
        var total = await ProbeDurationAsync(input, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (total.HasValue) total = Math.Max(0, total.Value - (start ?? 0));
        if (duration.HasValue) total = total.HasValue ? Math.Min(total.Value, duration.Value) : duration;

        var stdin = new ProcessInput();
        processInput = stdin;
        gracefulStop = true;
        args.InsertRange(0, ["-progress", "pipe:1", "-nostats"]);
        var request = new ProcessRequest(executable, args, Input: stdin);
        LogCommand(request);
        var progress = new Progress<double>(fraction =>
        {
            if (job is not null && !stopping)
            {
                JobProgress.IsIndeterminate = false;
                JobProgress.Value = fraction;
            }
        });
        var result = await MediaProcess.RunAsync(request, line =>
        {
            if (total is > 0 && line.StartsWith("out_time_us=", StringComparison.Ordinal)
                && long.TryParse(line.AsSpan(12), CultureInfo.InvariantCulture, out long microseconds))
            {
                ((IProgress<double>)progress).Report(Math.Clamp(microseconds / (total.Value * 1_000_000) * 100, 0, 99));
            }
        }, WriteLog, cancellationToken);
        if (stopping) return;
        EnsureSuccess(result, "FFmpeg");
        RememberConversionDestination(output);
        if (ConvertOutput.Text == output) suggestedOutput = output;
        WriteLog(Format("Saved {0}", output));
    }

    private async Task<double?> ProbeDurationAsync(string input, CancellationToken cancellationToken)
    {
        if (FindTool("ffprobe") is not { } executable) return null;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(6));
        double? duration = null;
        try
        {
            var request = new ProcessRequest(executable, ["-v", "error", "-show_entries", "format=duration",
                "-of", "default=noprint_wrappers=1:nokey=1", "-i", input]);
            await MediaProcess.RunAsync(request, line => duration = ReadTime(line), null, timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { }
        catch (Win32Exception) { }
        return duration;
    }

    private static double? ReadTime(string value)
    {
        value = value.Trim();
        if (double.TryParse(value, CultureInfo.InvariantCulture, out double seconds)
            && double.IsFinite(seconds) && seconds >= 0) return seconds;
        var parts = value.Split(':');
        if (parts.Length is < 2 or > 3) return null;
        double total = 0;
        foreach (string part in parts)
        {
            if (!double.TryParse(part, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double component)
                || !double.IsFinite(component)) return null;
            total = total * 60 + component;
        }
        return total;
    }

    private void UpdateDownloadFormats()
    {
        if (DownloadKindBox.SelectedItem is not DownloadKind kind) return;
        var current = DownloadPreset.SelectedItem as MediaProfile;
        var choices = AvailableProfiles(MediaProfiles.ForDownload(kind));
        updatingFormatChoices = true;
        try
        {
            DownloadPreset.ItemsSource = choices;
            DownloadPreset.SelectedItem = current is not null && choices.Contains(current) ? current : choices[0];
        }
        finally { updatingFormatChoices = false; }
        UpdateDownloadCustomFields();
    }

    private void UpdateDownloadCustomFields()
    {
        bool custom = DownloadPreset.SelectedItem is MediaProfile profile && MediaProfiles.IsCustom(profile);
        DownloadCustomExpander.Visibility = VisibleWhen(custom);
        DownloadCustomExpander.IsExpanded = custom;
        DownloadCustomExtension.IsEnabled = custom;
        DownloadCustomOptions.IsEnabled = custom;
    }

    private (string Tool, IReadOnlyList<string> Arguments) ReadCommand()
    {
        string tool = (string)CommandTool.SelectedItem;
        var args = MediaProcess.ParseArguments(CommandArguments.Text);
        if (args.Count > 0)
        {
            string first = Path.GetFileNameWithoutExtension(args[0]).ToLowerInvariant();
            if (first is "ffmpeg" or "ffprobe") return (first, args.Skip(1).ToArray());
        }
        return (tool, args);
    }

    private async Task RunCommandAsync(CancellationToken cancellationToken)
    {
        var (tool, arguments) = ReadCommand();
        var workingDirectory = OptionalText(CommandWorkingDirectory);
        if (workingDirectory is not null)
        {
            if (!Directory.Exists(workingDirectory)) throw new DirectoryNotFoundException(T("Choose an existing working directory."));
            workingDirectory = Path.GetFullPath(workingDirectory);
        }
        var stdin = OptionalText(CommandInputFile);
        var stdout = OptionalText(CommandOutputFile);
        var input = stdin is null ? new ProcessInput() : null;
        var request = new ProcessRequest(RequireTool(tool), arguments, workingDirectory, stdin, stdout, input);
        processInput = input;
        CommandSend.IsEnabled = input is not null;
        LogCommand(request);
        EnsureSuccess(await MediaProcess.RunAsync(request, WriteLog, WriteLog, cancellationToken), tool);
        if (stdout is not null) WriteLog(Format("Saved standard output to {0}", stdout));
    }

    private static string? OptionalText(TextBox field) =>
        string.IsNullOrWhiteSpace(field.Text) ? null : field.Text.Trim();

    private async Task SendInputAsync()
    {
        if (processInput is not { } input) return;
        if (await input.SendAsync(CommandStdin.Text)) CommandStdin.Clear();
    }

    private void InsertInput()
    {
        var dialog = new OpenFileDialog { Filter = $"{T("All files")}|*.*", Title = T("Insert input path") };
        if (dialog.ShowDialog(this) != true) return;
        int start = CommandArguments.SelectionStart;
        string value = MediaProcess.DisplayCommand("-i", [dialog.FileName]);
        if (start > 0 && !char.IsWhiteSpace(CommandArguments.Text[start - 1])) value = " " + value;
        CommandArguments.SelectedText = value + " ";
        CommandArguments.CaretIndex = start + value.Length + 1;
        CommandArguments.Focus();
    }

    private void OpenCommand(string tool, IReadOnlyList<string> arguments)
    {
        CommandTool.SelectedItem = tool;
        var display = MediaProcess.DisplayCommand(tool, arguments);
        CommandArguments.Text = display[tool.Length..].TrimStart();
        ShowPage(CommandPage);
        CommandArguments.Focus();
    }

    private async Task InspectAsync(CancellationToken cancellationToken)
    {
        var input = RequireFile(InspectInput.Text.Trim(), T("Choose a readable media file."));
        var request = new ProcessRequest(RequireTool("ffprobe"),
            ["-v", "error", "-print_format", "json", "-show_format", "-show_streams", "-show_chapters", "-i", input]);
        InspectOutput.Clear();
        InspectSummary.Text = T("Reading media…");
        LogCommand(request);
        var output = new StringBuilder();
        try
        {
            EnsureSuccess(await MediaProcess.RunAsync(request, line => output.AppendLine(line), WriteLog, cancellationToken), "FFprobe");
            InspectOutput.Text = output.ToString();
            using var document = JsonDocument.Parse(InspectOutput.Text);
            var root = document.RootElement;
            var summary = new List<string> { Path.GetFileName(input) };
            if (root.TryGetProperty("format", out var format))
            {
                if (format.TryGetProperty("format_long_name", out var name)) summary.Add(name.GetString() ?? T("Media"));
                if (format.TryGetProperty("duration", out var length) && ReadTime(length.GetString() ?? "") is double seconds
                    && seconds < TimeSpan.MaxValue.TotalSeconds)
                    summary.Add(TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss\.fff", CultureInfo.InvariantCulture));
            }
            if (root.TryGetProperty("streams", out var streams))
            {
                int count = streams.GetArrayLength();
                summary.Add(count == 1 ? T("1 stream") : Format("{0} streams", count));
            }
            InspectSummary.Text = string.Join("  ·  ", summary);
        }
        catch
        {
            InspectSummary.Text = T("Media information unavailable");
            throw;
        }
    }

    private IReadOnlyList<string> BuildReferenceArguments()
    {
        string detail = ReferenceDetail.Text.Trim();
        if (detail.Length == 0) return ((ReferenceItem)ReferenceTopic.SelectedItem).Arguments;
        return ["-h", detail];
    }

    private async Task ShowReferenceAsync(CancellationToken cancellationToken)
    {
        var request = new ProcessRequest(RequireTool("ffmpeg"), ["-hide_banner", .. BuildReferenceArguments()]);
        ReferenceOutput.Clear();
        var output = new StringBuilder();
        var error = new StringBuilder();
        LogCommand(request);
        var result = await MediaProcess.RunAsync(request, line => output.AppendLine(line), line => error.AppendLine(line), cancellationToken);
        ReferenceOutput.Text = output.Append(error).ToString();
        EnsureSuccess(result, "FFmpeg");
    }

    private async Task RunJobAsync(string label, Func<CancellationToken, Task> work)
    {
        if (!CanRunToolJob) return;
        using var current = new CancellationTokenSource();
        job = current;
        jobCompletion = null;
        stopping = false;
        gracefulStop = false;
        JobProgress.Value = 0;
        JobProgress.IsIndeterminate = true;
        SetJobStatus(label);
        SetBusy(true);
        try
        {
            await work(current.Token);
            SetJobStatus(stopping ? T("Stopped") : jobCompletion ?? T("Completed"));
            JobProgress.Value = stopping ? 0 : 100;
            if (stopping) WriteLog(T("Job stopped."));
        }
        catch (OperationCanceledException) when (current.IsCancellationRequested)
        {
            SetJobStatus(T("Stopped"));
            JobProgress.Value = 0;
            WriteLog(T("Job stopped."));
        }
        catch (Exception ex)
        {
            ReportError(ex.Message);
            JobProgress.Value = 0;
        }
        finally
        {
            JobProgress.IsIndeterminate = false;
            processInput = null;
            job = null;
            SetBusy(false);
            FlushLog();
            if (closeAfterJob) Close();
        }
    }

    private void SetBusy(bool active)
    {
        StopButton.IsEnabled = active;
        BatchView.SetBusy(active);
        DownloadQueueView.SetBusy(active);
        UpdateToolActions();
        UpdateHeaderJobControls();
        CommandSend.IsEnabled = false;
    }

    private void UpdateToolActions()
    {
        CommandRun.IsEnabled = CanRunToolJob;
        InspectRun.IsEnabled = CanRunToolJob;
        ReferenceRun.IsEnabled = CanRunToolJob;
#if PUBLIC_RELEASE
        ToolSetupRetryButton.IsEnabled = CanRunToolJob;
#endif
        UpdateConvertAction();
        UpdateDownloadAction();
        UpdateFormatCatalogActions();
    }

    private async void StopJob()
    {
        if (job is not { } current || stopping) return;
        stopping = true;
        SetJobStatus(T("Stopping…"));
        StopButton.IsEnabled = false;
        UpdateHeaderJobControls();
        CommandSend.IsEnabled = false;
        if (gracefulStop && processInput is { } input)
        {
            current.CancelAfter(TimeSpan.FromSeconds(2));
            if (await input.SendAsync("q")) return;
        }
        if (job == current) current.Cancel();
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
#if PUBLIC_RELEASE
        if (toolSetup is { } setup)
        {
            e.Cancel = true;
            setup.Cancel();
            return;
        }
#endif
        if (job is null)
        {
            SaveWorkspace();
            if (panelDock is not null) SaveDockState();
            return;
        }
        e.Cancel = true;
        closeAfterJob = true;
        StopJob();
    }

    private void LogCommand(ProcessRequest request) => WriteLog($"> {MediaProcess.DisplayCommand(request.Executable, request.Arguments)}");

    private void WriteLog(string line)
    {
        lock (logLock)
        {
            pendingLog.AppendLine(line);
            if (pendingLog.Length > LogLimit) pendingLog.Remove(0, pendingLog.Length - LogLimit);
        }
    }

    private void FlushLog()
    {
        string text;
        lock (logLock)
        {
            if (pendingLog.Length == 0) return;
            text = pendingLog.ToString();
            pendingLog.Clear();
        }
        if (ActivityLog.Text.Length + text.Length > LogLimit)
        {
            string combined = ActivityLog.Text + text;
            ActivityLog.Text = combined[^LogLimit..];
        }
        else ActivityLog.AppendText(text);
        if (appearance.AutoScroll) ActivityLog.ScrollToEnd();
    }

    private void ReportError(string message)
    {
        SetJobStatus(message);
        WriteLog(Format("Error: {0}", message));
        FlushLog();
    }

    private void SetJobStatus(string text, bool showInHeader = true)
    {
        showJobStatusInHeader = showInHeader && text.Length > 0;
        JobStatus.Text = text;
        HeaderJobStatus.Text = text;
        UpdateHeaderJobControls();
        AnnounceStatus(appearance.ShowStatusBar ? JobStatus : HeaderJobStatus);
    }

    private static void AnnounceStatus(TextBlock status)
    {
        if (AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
            UIElementAutomationPeer.CreatePeerForElement(status)
                ?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
    }

    private void CopyText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        try { Clipboard.SetText(text); }
        catch (ExternalException) { ReportError(T("Could not open the clipboard. Try copying again.")); }
    }

    private static string RequireFile(string path, string message) =>
        File.Exists(path) ? Path.GetFullPath(path) : throw new FileNotFoundException(message);

    private string? FindTool(string tool) => MediaProcess.FindExecutable(tool,
        tool == "ffprobe" ? settings.FFprobe : settings.FFmpeg);

    private string RequireTool(string tool) => FindTool(tool)
        ?? throw new FileNotFoundException(Format("{0} was not found. Set its location under Tools.", tool));

    private static void EnsureSuccess(ProcessResult result, string tool)
    {
        if (result.ExitCode != 0) throw new InvalidOperationException(Format("{0} exited with code {1}. See Activity for details.", tool, result.ExitCode));
    }

    private void ChooseFile(TextBox target, string title = "Choose media")
    {
        var dialog = new OpenFileDialog { Filter = $"{T("All files")}|*.*", Title = T(title) };
        if (File.Exists(target.Text)) dialog.FileName = target.Text;
        if (dialog.ShowDialog(this) == true) target.Text = dialog.FileName;
    }

    private bool ChooseOutput(TextBox target, string? extension, string title = "Choose output file", bool allowOverwrite = true,
        string? initialDirectory = null)
    {
        var dialog = new SaveFileDialog
        {
            Filter = $"{T("All files")}|*.*", Title = T(title), OverwritePrompt = allowOverwrite,
            InitialDirectory = initialDirectory ?? "",
        };
        if (!allowOverwrite)
        {
            dialog.FileOk += (_, e) =>
            {
                if (!File.Exists(dialog.FileName)) return;
                e.Cancel = true;
                MessageBox.Show(this, T("That file already exists. Choose a new name."), dialog.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            };
        }
        if (!string.IsNullOrWhiteSpace(extension))
        {
            dialog.Filter = $"{Format("{0} file", extension.ToUpperInvariant())}|*.{extension}|{T("All files")}|*.*";
            dialog.DefaultExt = "." + extension;
        }
        if (!string.IsNullOrWhiteSpace(target.Text)) dialog.FileName = target.Text;
        if (dialog.ShowDialog(this) != true) return false;
        target.Text = dialog.FileName;
        return true;
    }

    private string? LastConversionDirectory() => Directory.Exists(settings.LastConvertOutputDirectory)
        ? settings.LastConvertOutputDirectory : null;

    private void RememberConversionDestination(string output)
    {
        string? directory = Path.GetDirectoryName(output);
        if (!Directory.Exists(directory) || string.Equals(directory, settings.LastConvertOutputDirectory, StringComparison.OrdinalIgnoreCase)) return;

        var updated = settings with { LastConvertOutputDirectory = directory };
        try
        {
            SaveSettings(updated);
            settings = updated;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            WriteLog(Format("Error: {0}", ex.Message));
        }
    }

    private void ChooseFolder(TextBox target)
    {
        if (PickFolder(target.Text, GetWindow(target)) is { } folder) target.Text = folder;
    }

    private string? PickFolder(string? currentFolder, Window? owner)
    {
        var dialog = new OpenFolderDialog { Title = T("Choose folder") };
        if (Directory.Exists(currentFolder)) dialog.InitialDirectory = currentFolder;
        return dialog.ShowDialog(owner ?? this) == true ? dialog.FolderName : null;
    }

    private void LoadSettings()
    {
        try
        {
            if (File.Exists(settingsPath)) settings = JsonSerializer.Deserialize<ToolSettings>(File.ReadAllText(settingsPath)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            WriteLog(Format("Could not read tool settings ({0}).", ex.Message));
        }
    }

    private void SaveSettings(ToolSettings updated)
    {
        Directory.CreateDirectory(SettingsDirectory);
        string temporaryPath = Path.Combine(SettingsDirectory, $".settings-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var file = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(file, updated);
                file.Flush(flushToDisk: true);
            }
            File.Move(temporaryPath, settingsPath, overwrite: true);
        }
        finally
        {
            try { File.Delete(temporaryPath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private void UpdateToolStatus()
    {
        var ffmpeg = FindTool("ffmpeg");
        var ffprobe = FindTool("ffprobe");
        ToolStatus.Text = ffmpeg is null ? T("FFmpeg unavailable") : ffprobe is null ? T("FFprobe unavailable") : T("FFmpeg ready");
        ToolStatus.ToolTip = $"FFmpeg: {ffmpeg ?? T("Unavailable")}\nFFprobe: {ffprobe ?? T("Unavailable")}";
    }

    private Window CreateSettingsDialog(string title, double width)
    {
        var dialog = new Window
        {
            Title = title, Owner = this, Width = width, SizeToContent = SizeToContent.Height, Language = Language,
            ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };
        dialog.Resources.MergedDictionaries.Add(Resources);
        dialog.SetResourceReference(BackgroundProperty, "PanelBrush");
        dialog.SetResourceReference(ForegroundProperty, "TextBrush");
        dialog.SetResourceReference(FontFamilyProperty, "InterfaceFont");
        dialog.SetResourceReference(FontSizeProperty, "BodySize");
        dialog.SourceInitialized += (_, _) => SetTitleBarTheme(dialog);
        return dialog;
    }

    private void EditLanguage()
    {
        string title = T("Language");
        var dialog = CreateSettingsDialog(title, 420);
        var panel = new StackPanel { Margin = new Thickness(24) };
        var choice = new ComboBox
        {
            ItemsSource = AppLanguage.Languages,
            DisplayMemberPath = nameof(LanguageOption.DisplayName),
            SelectedValuePath = nameof(LanguageOption.Code),
            SelectedValue = settings.Language,
        };
        if (choice.SelectedIndex < 0) choice.SelectedValue = AppLanguage.Code;
        AutomationProperties.SetName(choice, title);
        panel.Children.Add(choice);

        var hint = new TextBlock
        {
            Text = T("Restart the app to apply the selected language."),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 10, 0, 0),
        };
        hint.SetResourceReference(StyleProperty, "Caption");
        panel.Children.Add(hint);

        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 22, 0, 0) };
        var cancel = new Button { Content = T("Cancel"), IsCancel = true, Padding = new Thickness(12, 5, 12, 5) };
        var save = new Button { Content = T("Save"), IsDefault = true, Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(8, 0, 0, 0) };
        actions.Children.Add(cancel);
        actions.Children.Add(save);
        panel.Children.Add(actions);
        dialog.Content = panel;
        dialog.Loaded += (_, _) => choice.Focus();
        save.Click += (_, _) =>
        {
            if (choice.SelectedValue is not string code) return;
            try
            {
                if (code != settings.Language)
                {
                    var updated = settings with { Language = code };
                    SaveSettings(updated);
                    settings = updated;
                }
                dialog.DialogResult = true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(dialog, Format("Could not save language settings. {0}", ex.Message), title,
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };
        dialog.ShowDialog();
    }

    private void EditTools()
    {
        var dialog = CreateSettingsDialog(T("Tool locations"), 570);
        var panel = new StackPanel { Margin = new Thickness(24) };
        panel.Children.Add(new TextBlock { Text = T("Leave these fields empty to use the bundled or automatically detected executables."), TextWrapping = TextWrapping.Wrap });

        TextBox AddTool(string tool, string current)
        {
            panel.Children.Add(new TextBlock { Text = tool, Margin = new Thickness(0, 16, 0, 6) });
            var row = new DockPanel();
            var browse = new Button { Content = T("Browse…"), Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(8, 0, 0, 0) };
            DockPanel.SetDock(browse, Dock.Right);
            row.Children.Add(browse);
            var field = new TextBox { Text = current, Padding = new Thickness(7), VerticalContentAlignment = VerticalAlignment.Center };
            AutomationProperties.SetName(field, Format("{0} executable path", tool));
            row.Children.Add(field);
            browse.Click += (_, _) =>
            {
                var picker = new OpenFileDialog { Title = Format("Choose {0}", tool), Filter = $"{T("Windows executable")}|*.exe" };
                if (picker.ShowDialog(dialog) == true) field.Text = picker.FileName;
            };
            panel.Children.Add(row);
            return field;
        }

        var ffmpeg = AddTool("FFmpeg", settings.FFmpeg);
        var ffprobe = AddTool("FFprobe", settings.FFprobe);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 22, 0, 0) };
        var notices = new Button { Content = T("Third-party notices"), Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(0, 0, 8, 0) };
        notices.Click += (_, _) => OpenNotices();
        var cancel = new Button { Content = T("Cancel"), IsCancel = true, Padding = new Thickness(12, 5, 12, 5) };
        var save = new Button { Content = T("Save"), IsDefault = true, Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(8, 0, 0, 0) };
        actions.Children.Add(notices);
        actions.Children.Add(cancel);
        actions.Children.Add(save);
        panel.Children.Add(actions);
        dialog.Content = panel;
        save.Click += (_, _) =>
        {
            var updated = settings with { FFmpeg = ffmpeg.Text.Trim(), FFprobe = ffprobe.Text.Trim() };
            foreach (var (tool, path) in new[] { ("ffmpeg", updated.FFmpeg), ("ffprobe", updated.FFprobe) })
            {
                if (path.Length != 0 && MediaProcess.FindExecutable(tool, path) is null)
                {
                    MessageBox.Show(dialog, Format("The {0} executable could not be found at that location.", tool),
                        T("Tool location"), MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            settings = updated;
            try { SaveSettings(updated); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { ReportError(Format("Could not save tool settings. {0}", ex.Message)); }
            UpdateToolStatus();
            _ = ReadAvailableFormatsAsync();
            dialog.DialogResult = true;
        };
        dialog.ShowDialog();
    }

    private void OpenNotices()
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "tools", "notices");
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(directory) { UseShellExecute = true })?.Dispose();
        }
        catch (Win32Exception ex) { ReportError(ex.Message); }
    }

    private sealed record ToolSettings(string FFmpeg = "", string FFprobe = "", string Language = "en",
        string? LastConvertOutputDirectory = null);

    private sealed record ReferenceItem(string Name, string[] Arguments)
    {
        public override string ToString() => T(Name);
    }
}
