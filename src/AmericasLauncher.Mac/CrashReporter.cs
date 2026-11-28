// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AmericasLauncher.Dialogs;

namespace AmericasLauncher;

/// <summary>Writes crash.log (same place and format as the WPF build) and shows the error.</summary>
public static class CrashReporter
{
    public static string CrashLogPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "crash.log");

    /// <summary>Writes crash.log only; safe to call from any thread.</summary>
    public static void Report(Exception? ex)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CrashLogPath)!);
            File.WriteAllText(CrashLogPath, DateTime.Now + Environment.NewLine + (ex?.ToString() ?? "Unknown error"));
        }
        catch { /* logging must never crash the app */ }
    }

    /// <summary>Writes crash.log, then shows the error over the main window if there is one.</summary>
    public static async Task ReportAndShowAsync(Exception? ex)
    {
        Report(ex);
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } owner })
        {
            try { await MessageDialog.ShowAsync(owner, "Americas Launcher crashed", ex?.ToString() ?? "Unknown error"); }
            catch { /* the UI may be gone */ }
        }
    }
}
