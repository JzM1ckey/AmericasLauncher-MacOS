// SPDX-License-Identifier: GPL-3.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher.Tests;

public sealed class MacRunnerOrderTests : IDisposable
{
    private static readonly Dictionary<string, double> Scores = new()
    {
        ["sahib453/winmac"] = 90.1, ["mathiash98/vodka-macos"] = 77.6, ["srt54558/macbox-gdk"] = 71.0,
        ["0xjohnnydev/macbox-gdk"] = 68.8, ["baremetalvi/baremetalvi"] = 66.4, ["somebody/else"] = 99
    };

    // Runners without a score (WinMac 16 GB, larp-macos, Palmera) follow in the catalog's order, custom ones last.
    private static readonly string[] Expected =
        ["winmac", "vodka-macos", "macbox-srt", "macbox", "baremetalvi", "winmac-16gb", "larp-macos", "palmera", "custom", "custom2", "custom3"];

    public MacRunnerOrderTests() { if (File.Exists(MacRunnerOrder.FilePath)) File.Delete(MacRunnerOrder.FilePath); }
    public void Dispose() { if (File.Exists(MacRunnerOrder.FilePath)) File.Delete(MacRunnerOrder.FilePath); }

    [Fact]
    public void Best_Score_First_Then_Unscored_Then_Custom()
    {
        var catalog = MacRunnerCatalog.Load().Profiles;
        Assert.Equal(Expected, MacRunnerOrder.Sort(catalog, Scores).Select(p => p.Id));
        Assert.Equal(catalog, MacRunnerOrder.Sort(catalog, new Dictionary<string, double>()));
    }

    [Theory]
    [InlineData("https://github.com/Owner/Name.git", "owner/name")]
    [InlineData("https://github.com/Owner/Name/", "owner/name")]
    [InlineData("https://example.org/Owner/Name", "")]
    [InlineData("", "")]
    public void Repositories_Match_Without_Case_Or_Suffix(string url, string repo) => Assert.Equal(repo, MacRunnerOrder.RepoOf(url));

    [Fact]
    public void A_Broken_Scores_File_Counts_As_None()
    {
        File.WriteAllText(MacRunnerOrder.FilePath, "{ broken");
        Assert.Empty(MacRunnerOrder.Load());
    }

    [AvaloniaFact]
    public void New_Scores_Reorder_The_Cards_Keep_The_Selection_And_Are_There_Next_Time()
    {
        TestAppBuilder.ResetConfig("""{ "SelectedRunnerId": "palmera" }""");
        var w = new MainWindow();
        w.Show();
        var box = w.FindControl<ListBox>("RunnerBox")!;
        w.ApplyRunnerScores(Scores);
        Assert.Equal(Expected, box.Items.OfType<RunnerProfile>().Select(p => p.Id));
        Assert.Equal("palmera", ((RunnerProfile)box.SelectedItem!).Id);
        Assert.Equal(Expected, w.VisibleRunners.Select(p => p.Id));
        w.Close();

        var next = new MainWindow();
        Assert.Equal(Expected, next.VisibleRunners.Select(p => p.Id));
        next.Close();
    }
}
