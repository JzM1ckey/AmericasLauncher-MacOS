// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

/// <summary>v2.2.4: Mriya's page chooses its memory profile and how much it ray traces; both go to its Launch Options.</summary>
public class MriyaChoicesTests
{
    [AvaloniaFact]
    public void Ray_Tracing_Light_Is_Kept_In_The_Launch_Options()
    {
        TestAppBuilder.ResetConfig(null);
        var w = new MainWindow();
        w.Show();
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "mriya");
        var panel = w.FindControl<StackPanel>("GameSettingsPanel")!;
        var rows = panel.Children.OfType<Grid>().ToList();
        string Label(Grid g) => g.Children.OfType<TextBlock>().First().Text!;
        Assert.Equal(["Memory profile (GB)", "Ray tracing"], rows.Take(2).Select(Label));
        var box = rows[1].Children.OfType<ComboBox>().Single();
        Assert.Equal("full", box.SelectedItem);
        box.SelectedItem = "light";
        Assert.Contains("\"MACBOX_RAY_TRACING\": \"light\"", File.ReadAllText(Services.LaunchOptionsStore.FilePath));
        box.SelectedItem = "full";
        Assert.DoesNotContain("MACBOX_RAY_TRACING", File.ReadAllText(Services.LaunchOptionsStore.FilePath));
        w.Close();
    }
}
