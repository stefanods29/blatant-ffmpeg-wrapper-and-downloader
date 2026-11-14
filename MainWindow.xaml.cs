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

        BindButtons();
    }

    private void BindButtons()
    {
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

}
