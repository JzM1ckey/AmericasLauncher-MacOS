// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class HomeAndPortStatusTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static async Task Until(Func<bool> done, int seconds = 30)
    {
        var end = DateTime.UtcNow.AddSeconds(seconds);
        while (!done() && DateTime.UtcNow < end)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(20);
        }
    }

    [AvaloniaFact]
    public void ReleaseNotes_List_All_Embedded_Versions_Newest_First()
    {
        var w = Open();
        w.ShowPage("HomeView");
        var versions = typeof(MainWindow).Assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith("relnotes/")).Select(n => Version.Parse(n["relnotes/v".Length..^".md".Length])).ToList();
        Assert.True(versions.Count >= 21);   // the original's notes, one more with each of its releases
        var titles = w.FindControl<StackPanel>("ReleaseNotesPanel")!.Children
            .OfType<TextBlock>().Where(t => t.Classes.Contains("release-title")).Select(t => t.Text).ToList();
        Assert.Equal(versions.Count, titles.Count);
        Assert.Equal("v" + versions.Max(), titles[0]);
        Assert.Equal("v1.5.3", titles[^1]);
        w.Close();
    }

    [AvaloniaFact]
    public void ReleaseNotes_Strip_Markdown_Into_Bullets()
    {
        var w = Open();
        w.ShowPage("HomeView");
        var bodies = w.FindControl<StackPanel>("ReleaseNotesPanel")!.Children
            .OfType<TextBlock>().Where(t => t.Classes.Contains("release-body")).Select(t => t.Text!).ToList();
        Assert.DoesNotContain(bodies, b => b.Contains("**"));
        Assert.Contains(bodies, b => b.Contains("•  "));
        w.Close();
    }

    [AvaloniaFact]
    public void Pending_Update_Notes_Show_Toast_Once()
    {
        var w = Open("""{ "PendingUpdateVersion": "v9.9.9", "PendingUpdateNotes": "New things" }""");
        Assert.True(w.FindControl<Border>("ReleaseNoteToast")!.IsVisible);
        Assert.Equal("Updated to v9.9.9", w.FindControl<TextBlock>("ToastVersionText")!.Text);
        Assert.Equal("New things", w.FindControl<TextBlock>("ToastNotesText")!.Text);
        Assert.DoesNotContain("New things", File.ReadAllText(Paths.ConfigFile));
        w.Close();
    }
}
