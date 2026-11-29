// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class LaunchPageTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static void Click(Button b) => b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static ListBox RunnerBox(MainWindow w) => w.FindControl<ListBox>("RunnerBox")!;

    [AvaloniaFact]
    public void Runner_Cards_Exclude_Nvidia()
    {
        var w = Open();
        var ids = RunnerBox(w).Items.Cast<RunnerProfile>().Select(p => p.Id).ToList();
        Assert.DoesNotContain("nvidia", ids, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(AmericasLauncher.Mac.MacRunnerCatalog.Load().Profiles.Count, ids.Count);
        Assert.Equal(ids, w.VisibleRunners.Select(p => p.Id));
        w.Close();
    }

    [AvaloniaFact]
    public void No_Gpu_Button_And_A_Key_For_This_Macs_Memory()
    {
        var w = Open();
        Assert.Null(w.FindControl<Button>("GpuButton"));
        Assert.Equal(AmericasLauncher.Mac.MacMemory.PresetKey(AmericasLauncher.Mac.MacMemory.PhysicalBytes), w.GpuKey);
        w.Close();
    }

    [AvaloniaFact]
    public void Config_With_Windows_Paths_And_Nvidia_Selected_Still_Opens()
    {
        var w = Open("""{ "GameFolder": "C:\\Games\\X", "GameExe": "C:\\Games\\X\\Game.exe", "SelectedRunnerId": "nvidia" }""");
        Assert.Equal(w.VisibleRunners[0], RunnerBox(w).SelectedItem);
        w.Close();
    }

    [AvaloniaFact]
    public void Saved_Runner_Is_Selected_Again()
    {
        var id = Open().VisibleRunners[2].Id;
        var w = Open($$"""{ "SelectedRunnerId": "{{id}}" }""");
        Assert.Equal(id, ((RunnerProfile)RunnerBox(w).SelectedItem!).Id);
        w.Close();
    }

    [AvaloniaFact]
    public void Missing_Paths_Banner_Shows_Until_Both_Are_Set()
    {
        var w = Open();
        Assert.True(w.FindControl<Border>("MissingPathsBanner")!.IsVisible);
        w.Close();
        w = Open("""{ "GameFolder": "/Games/X", "GameExe": "/Games/X/Game.exe" }""");
        Assert.False(w.FindControl<Border>("MissingPathsBanner")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void Console_Button_Starts_On_Series_S_Cycles_And_Saves()
    {
        var w = Open();
        var box = RunnerBox(w);
        box.SelectedItem = w.VisibleRunners.First(p => p.SupportsConsole);
        var button = w.FindControl<Button>("ConsoleButton")!;
        Assert.Equal("Xbox Series S", button.Content);   // the Mac runners' default (runners.mac.json)
        Click(button);
        Assert.Equal("Console: OFF", button.Content);
        Click(button);
        Assert.Equal("Xbox Series X", button.Content);
        Assert.Contains("\"x\"", File.ReadAllText(Paths.ConfigFile));
        Click(button);
        Assert.Equal("Xbox Series S", button.Content);
        w.Close();
    }

    [AvaloniaFact]
    public void Log_Lines_Reach_The_LogBox()
    {
        var w = Open();
        w.Log("hello from the test");
        w.FlushLog();
        Assert.Contains("hello from the test", w.FindControl<TextBox>("LogBox")!.Text);
        w.Close();
    }
}
