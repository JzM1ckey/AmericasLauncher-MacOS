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
}
