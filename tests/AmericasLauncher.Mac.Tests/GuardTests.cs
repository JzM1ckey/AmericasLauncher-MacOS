// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;

namespace AmericasLauncher.Tests;

public class GuardTests
{
    private static MainWindow Open()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static void Click(Button b) => b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static int Count(string? text) => (text ?? "").Split(MacPlatform.NotAvailableMessage).Length - 1;

    [AvaloniaTheory]
    [InlineData("LaunchButton")]
    [InlineData("InstallButton")]
    [InlineData("UpdateSourceButton")]
    public void WindowsOnly_Launch_Buttons_Log_NotAvailable_Once(string button)
    {
        var w = Open();
        Click(w.FindControl<Button>(button)!);
        w.FlushLog();
        Assert.Equal(1, Count(w.FindControl<TextBox>("LogBox")!.Text));
        w.Close();
    }

    [AvaloniaTheory]
    [InlineData("CheckLauncherUpdateButton")]
    [InlineData("OpenReleaseButton")]
    public void WindowsOnly_Update_Buttons_Say_NotAvailable(string button)
    {
        var w = Open();
        Click(w.FindControl<Button>(button)!);
        Assert.Equal(MacPlatform.NotAvailableMessage, w.FindControl<TextBlock>("LauncherUpdateStatusText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void Block_Is_What_The_Buttons_Use()
    {
        var lines = new List<string>();
        Assert.Equal(!OperatingSystem.IsWindows(), MacPlatform.Block(lines.Add));
        Assert.Equal(OperatingSystem.IsWindows() ? [] : [MacPlatform.NotAvailableMessage], lines);
    }

    [AvaloniaFact]
    public void Repeated_Launch_Clicks_Keep_Buttons_Enabled()
    {
        var w = Open();
        // A runner with a repository (Custom Runners without a URL keep their buttons disabled, as on Windows).
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "victory-macos");
        var launch = w.FindControl<Button>("LaunchButton")!;
        for (var i = 0; i < 3; i++) Click(launch);
        w.FlushLog();
        Assert.Equal(3, Count(w.FindControl<TextBox>("LogBox")!.Text));
        Assert.True(launch.IsEnabled);
        Assert.True(w.FindControl<Button>("InstallButton")!.IsEnabled);
        Assert.True(w.FindControl<ListBox>("RunnerBox")!.IsEnabled);
        Assert.Equal("▶  Launch Game", launch.Content);
        Assert.False(w.FindControl<ProgressBar>("Progress")!.IsIndeterminate);
        w.Close();
    }
}
