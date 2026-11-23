using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace FFmpegStudio;

public partial class MainWindow
{
    private static string SettingsDirectory { get; } =
        Environment.GetEnvironmentVariable("FFMPEG_STUDIO_SETTINGS_DIR") is { Length: > 0 } location
            ? location : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FFmpegStudio");

    private readonly string appearancePath = Path.Combine(SettingsDirectory, "appearance.json");
    private readonly DispatcherTimer appearanceSaveTimer = new() { Interval = TimeSpan.FromMilliseconds(400) };
    private AppearanceSettings appearance = new();
    private bool pendingAppearanceSave;

    private void InitializeAppearance()
    {
        try { appearance = AppearanceSettings.Load(appearancePath); }
        catch (Exception ex) when (AppearanceFileError(ex)) { WriteLog($"Could not load appearance settings. {ex.Message}"); }

        AppearancePage.SettingsChanged += UpdateAppearance;
        appearanceSaveTimer.Tick += (_, _) => SaveAppearance();

        ApplyAppearance();
    }

    private void UpdateAppearance(AppearanceSettings updated)
    {
        appearance = updated.Normalize();
        ApplyAppearance();
        pendingAppearanceSave = true;
        appearanceSaveTimer.Stop();
        appearanceSaveTimer.Start();
    }

    private void SaveAppearance()
    {
        appearanceSaveTimer.Stop();
        if (!pendingAppearanceSave) return;
        try
        {
            appearance.Save(appearancePath);
            pendingAppearanceSave = false;
        }
        catch (Exception ex) when (AppearanceFileError(ex)) { AppearancePage.SetFeedback($"Could not save appearance settings. {ex.Message}"); }
    }

    private static bool AppearanceFileError(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException;

}
