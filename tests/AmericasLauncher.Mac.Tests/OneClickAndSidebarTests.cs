// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>v1.9.7 on the Mac: Home > Quick Play, renamable Custom Runners, the sidebar's new order.</summary>
public class OneClickAndSidebarTests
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
    public void Without_A_Setup_Home_Offers_Set_Up_Only()
    {
        var w = Open();
        Assert.True(w.FindControl<Button>("OneClickSetupButton")!.IsVisible);
        foreach (var b in new[] { "OneClickCheckButton", "OneClickBuildButton", "OneClickPlayButton" })
            Assert.False(w.FindControl<Button>(b)!.IsVisible, b);
        w.Close();
    }

    [AvaloniaFact]
    public void Quick_Play_Offers_MacBox_First_As_The_Main_Runner()
    {
        var w = Open("""{ "SelectedRunnerId": "baremetalvi" }""");
        var choices = w.QuickPlayChoices();
        Assert.Equal("macbox", choices[0].Id);
        Assert.Equal("macbox", MainWindow.QuickPlayMainRunnerId);
        var cards = w.FindControl<ListBox>("RunnerBox")!.Items.OfType<RunnerProfile>().Select(p => p.Id).ToList();
        Assert.Equal(cards.Where(id => id != "macbox"), choices.Skip(1).Select(p => p.Id));   // the rest keep their order
        Assert.Contains("MacBox GDK is recommended", w.FindControl<TextBlock>("OneClickInfoText")!.Text);
        w.Close();
    }

    [AvaloniaTheory]
    [InlineData("victory-halfwave")]
    [InlineData("victory-macos")]
    public void A_Quick_Play_Setup_For_A_Removed_Runner_Says_So(string id)
    {
        var w = Open($$"""{ "OneClickRunnerId": "{{id}}" }""");
        Assert.True(w.FindControl<Button>("OneClickSetupButton")!.IsVisible);
        Assert.Contains("runner was removed", w.FindControl<TextBlock>("OneClickInfoText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void A_Saved_Setup_Shows_Check_Build_And_Play_For_Its_Runner()
    {
        var w = Open("""{ "OneClickRunnerId": "macbox" }""");
        Assert.False(w.FindControl<Button>("OneClickSetupButton")!.IsVisible);
        foreach (var b in new[] { "OneClickCheckButton", "OneClickBuildButton", "OneClickPlayButton" })
            Assert.True(w.FindControl<Button>(b)!.IsVisible, b);
        Assert.Equal("Check Update", w.FindControl<Button>("OneClickCheckButton")!.Content);
        Assert.Contains(Profile(w, "macbox").Name, w.FindControl<TextBlock>("OneClickInfoText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void A_Setup_For_A_Runner_That_Is_Gone_Counts_As_None()
    {
        var w = Open("""{ "OneClickRunnerId": "no-such-runner" }""");
        Assert.True(w.FindControl<Button>("OneClickSetupButton")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void Custom_Runner_Names_Come_Back_From_The_Config()
    {
        var w = Open("""{ "CustomRunnerNames": { "custom2": "My VIctory" } }""");
        Assert.Equal("My VIctory", Profile(w, "custom2").Name);
        w.Close();
    }

    [AvaloniaFact]
    public void Renaming_Keeps_The_Name_Trimmed_To_40_And_Saves_It()
    {
        var w = Open();
        var p = Profile(w, "custom");
        Assert.True(w.RenameRunner(p, "  " + new string('x', 50) + "  "));
        Assert.Equal(new string('x', 40), p.Name);
        Assert.Equal(new string('x', 40), new ConfigService().Load().CustomRunnerNames["custom"]);
        Assert.False(w.RenameRunner(p, "   "), "a blank name changes nothing");
        Assert.False(w.RenameRunner(Profile(w, "macbox"), "Other"), "only Custom Runners are renamed");
        w.Close();
    }

    [AvaloniaFact]
    public void Only_Custom_Runner_Cards_Have_A_Pencil()
    {
        var w = Open();
        w.ShowPage("LaunchView");   // the cards are drawn only on their page
        w.UpdateLayout();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var pencils = w.GetVisualDescendants().OfType<Button>()
            .Where(b => b.Classes.Contains("card-rename-button") && b.IsVisible)
            .Select(b => ((RunnerProfile)b.Tag!).Id).OrderBy(x => x).ToArray();
        Assert.Equal(["custom", "custom2", "custom3"], pencils);
        w.Close();
    }

    [AvaloniaFact]
    public void Sidebar_Keeps_Port_Status_Runners_And_Settings_At_The_Bottom()
    {
        var w = Open();
        var bottom = w.FindControl<StackPanel>("SidebarBottomNav")!;
        Assert.Equal(["PortStatusNavButton", "RunnersNavButton", "SettingsNavButton"],
            bottom.Children.OfType<RadioButton>().Select(b => b.Name!).ToArray());
        w.Close();
    }
}
