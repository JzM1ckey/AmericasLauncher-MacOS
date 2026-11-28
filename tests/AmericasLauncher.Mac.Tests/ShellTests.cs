// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Headless.XUnit;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class ShellTests
{
    [AvaloniaFact]
    public void MainWindow_Opens_WithSpecSize()
    {
        var w = new MainWindow();
        w.Show();
        Assert.Equal(1280, w.Width);
        Assert.Equal(720, w.Height);
        Assert.Equal(1024, w.MinWidth);
        Assert.Equal(620, w.MinHeight);
        Assert.Equal("Americas Launcher", w.Title);
        w.Close();
    }

    [AvaloniaFact]
    public void CrashReporter_WritesCrashLog()
    {
        CrashReporter.Report(new InvalidOperationException("boom"));
        Assert.StartsWith(TestAppBuilder.Home, CrashReporter.CrashLogPath);
        Assert.Contains("boom", File.ReadAllText(CrashReporter.CrashLogPath));
    }

    [AvaloniaFact]
    public void SharedServices_AreCompiled()
    {
        Assert.Equal(typeof(ConfigService).Assembly, typeof(MainWindow).Assembly);
    }
}
