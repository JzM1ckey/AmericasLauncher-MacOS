// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Controls.Primitives;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>v2.1, ported from the Windows launcher 2.6: the grouped sidebar, the page name in the title bar, the Folders
/// page and the Settings page's right-hand column.</summary>
public class FoldersAndSidebarTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static RunnerProfile Profile(MainWindow w, string id) =>
        w.FindControl<ListBox>("RunnerBox")!.Items.OfType<RunnerProfile>().First(p => p.Id == id);

    [AvaloniaFact]
    public void The_Title_Bar_Names_The_Open_Page()
    {
        var w = Open();
        Assert.EndsWith("Home", w.FindControl<TextBlock>("TitleSectionText")!.Text);
        w.ShowPage("SettingsView");
        Assert.EndsWith("Settings", w.FindControl<TextBlock>("TitleSectionText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void The_Sidebar_Has_Folders_Coffee_And_Quit()
    {
        var w = Open();
        Assert.NotNull(w.FindControl<RadioButton>("FoldersNavButton"));
        Assert.NotNull(w.FindControl<Button>("CoffeeButton"));
        Assert.NotNull(w.FindControl<Button>("QuitButton"));
        Assert.Equal("https://donatello.to/JzM1ckey", MainWindow.CoffeeUrl);
        w.Close();
    }

    [AvaloniaFact]
    public void Folders_Shows_A_Card_For_Every_Runner_MacBox_First()
    {
        var w = Open();
        w.ShowPage("FoldersView");
        var panel = w.FindControl<UniformGrid>("FoldersPanel")!;
        Assert.Equal(3, panel.Columns);
        var titles = panel.Children.OfType<Border>()
            .Select(b => ((TextBlock)((StackPanel)b.Child!).Children[0]).Text).ToList();
        Assert.Equal(Profile(w, "macbox").Name, titles[0]);
        Assert.Equal(w.FindControl<ListBox>("RunnerBox")!.ItemCount, titles.Count);
        w.Close();
    }

    [AvaloniaFact]
    public async Task Add_Local_Folder_Links_The_Runner_To_It()
    {
        var w = Open();
        var p = Profile(w, "custom3");
        var local = Path.Combine(TestAppBuilder.Home, "my-checkout-" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(Path.Combine(local, ".git", "refs", "heads"));
        File.WriteAllText(Path.Combine(local, ".git", "HEAD"), "ref: refs/heads/main\n");
        File.WriteAllText(Path.Combine(local, ".git", "refs", "heads", "main"), "0123456789abcdef0123456789abcdef01234567\n");
        w.PickFolderPath = _ => Task.FromResult<string?>(local);
        try
        {
            await w.AddLocalFolderAsync(p);
            Assert.Equal(local, MainWindow.RunnerFolder(p));
            Assert.NotNull(new DirectoryInfo(RunnerService.SourceDir(p)).LinkTarget);
            Assert.Equal("main @ 0123456", MainWindow.GitHead(local));
            Assert.Equal("Downloaded, not built", w.FolderBuildInfo(p));
        }
        finally
        {
            var link = new DirectoryInfo(RunnerService.SourceDir(p));
            if (link.LinkTarget != null) link.Delete();
            Directory.Delete(local, true);
            w.Close();
        }
    }

    [AvaloniaFact]
    public void Settings_Keeps_Language_And_Switches_In_The_Right_Column()
    {
        var w = Open("""{ "ShowPreLaunchTips": false }""");
        var right = w.FindControl<StackPanel>("SettingsRightColumn")!;
        var names = right.GetLogicalDescendantsNames();
        Assert.Contains("LanguageBox", names);
        Assert.Contains("ReviewBeforeBuildToggle", names);
        Assert.Contains("ShowPreLaunchTipsToggle", names);
        Assert.False(w.FindControl<ToggleButton>("ShowPreLaunchTipsToggle")!.IsChecked);
        w.Close();
    }

    [AvaloniaFact]
    public void A_Narrow_Settings_Page_Puts_The_Right_Column_Under_The_Rest()
    {
        var w = Open();
        var right = w.FindControl<StackPanel>("SettingsRightColumn")!;
        w.ApplySettingsLayout(700);
        Assert.Equal((1, 0), (Grid.GetRow(right), Grid.GetColumn(right)));
        Assert.False(w.FindControl<Border>("SettingsDivider")!.IsVisible);
        w.ApplySettingsLayout(1200);
        Assert.Equal((0, 2), (Grid.GetRow(right), Grid.GetColumn(right)));
        Assert.True(w.FindControl<Border>("SettingsDivider")!.IsVisible);
        w.Close();
    }
}

internal static class LogicalNames
{
    public static List<string> GetLogicalDescendantsNames(this Avalonia.LogicalTree.ILogical root) =>
        Avalonia.LogicalTree.LogicalExtensions.GetLogicalDescendants(root).OfType<Control>()
            .Select(c => c.Name).OfType<string>().ToList();
}
