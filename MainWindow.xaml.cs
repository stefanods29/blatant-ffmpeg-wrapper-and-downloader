using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace FFmpegStudio;

public partial class MainWindow : Window
{
    private string suggestedOutput = "";
    private (Button Button, FrameworkElement Page, string Title, string Description)[] pages = [];

    public MainWindow()
    {
        InitializeComponent();
        pages =
        [
            (ConvertNav, ConvertPage, "Convert", "Choose or drop files, then pick the formats you want to save."),
        ];
        foreach (var entry in pages)
        {
            entry.Button.Click += (_, _) => ShowPage(entry.Page);
        }

        InitializeFormatChoices();
        BindButtons();
        BindFormatChoices();
    }

    private void BindButtons()
    {
        BrowseConvertInput.Click += (_, _) => ChooseConvertFiles();
        BrowseConvertOutput.Click += (_, _) => ChooseOutput(ConvertOutput,
            (ConvertPreset.SelectedItem as MediaProfile)?.Extension, allowOverwrite: ConvertOverwrite.IsChecked == true);
    }

    private void ShowPage(FrameworkElement page)
    {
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
                    : Path.Combine(Path.GetDirectoryName(input) ?? "", $"{Path.GetFileNameWithoutExtension(input)}-converted.{extension}");
                ConvertOutput.Text = suggestedOutput;
            }
            catch (ArgumentException) { }
        }
    }

    private static string RequireFile(string path, string message) =>
        File.Exists(path) ? Path.GetFullPath(path) : throw new FileNotFoundException(message);

    private void ChooseFile(TextBox target, string title = "Choose media")
    {
        var dialog = new OpenFileDialog { Filter = "All files|*.*", Title = title };
        if (File.Exists(target.Text)) dialog.FileName = target.Text;
        if (dialog.ShowDialog(this) == true) target.Text = dialog.FileName;
    }

    private void ChooseOutput(TextBox target, string? extension, string title = "Choose output file", bool allowOverwrite = true)
    {
        var dialog = new SaveFileDialog { Filter = "All files|*.*", Title = title, OverwritePrompt = allowOverwrite };
        if (!allowOverwrite)
        {
            dialog.FileOk += (_, e) =>
            {
                if (!File.Exists(dialog.FileName)) return;
                e.Cancel = true;
                MessageBox.Show(this, "That file already exists. Choose a new name.", title, MessageBoxButton.OK, MessageBoxImage.Information);
            };
        }
        if (!string.IsNullOrWhiteSpace(extension))
        {
            dialog.Filter = $"{extension.ToUpperInvariant()} file|*.{extension}|All files|*.*";
            dialog.DefaultExt = "." + extension;
        }
        if (!string.IsNullOrWhiteSpace(target.Text)) dialog.FileName = target.Text;
        if (dialog.ShowDialog(this) == true) target.Text = dialog.FileName;
    }

}
