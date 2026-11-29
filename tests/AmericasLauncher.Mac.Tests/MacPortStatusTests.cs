// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

public class MacPortStatusTests
{
    private const string Raw = "https://raw.githubusercontent.com/JzM1ckey/AmericasLauncher-MacOS/main/data/mac-status.json";

    private const string Status = """
        { "updated": "2026-12-01",
          "runners": [
            { "name": "Slow One", "repo": "a/slow", "score": 22, "reached": "First frame", "story": "-", "render": "Menus", "fps": 1, "stability": "Crashes" },
            { "name": "Leader", "repo": "b/lead", "score": 45, "reached": "In the world", "story": "Prologue", "render": "Partial", "fps": 6, "stability": "Runs" },
            { "name": "Middle", "repo": "c/mid", "score": 32, "reached": "Main menu", "story": "-", "render": "Menus", "fps": 30, "stability": "Runs" } ],
          "changes": [ { "date": "2026-11-27", "kind": "milestone", "text": "Leader: player control" } ] }
        """;

    /// <summary>Answers by URL; anything not listed fails like a network error.</summary>
    private sealed class FakeHttp(Dictionary<string, string> answers) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (answers.TryGetValue(request.RequestUri!.ToString(), out var body))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
            throw new HttpRequestException("offline");
        }
    }

    private static MacPortStatusService Service(Dictionary<string, string> answers, string builtIn = Status) =>
        new(new HttpClient(new FakeHttp(answers)), () => builtIn);

    [Fact]
    public async Task Downloaded_File_Picks_Leader_And_Milestones()
    {
        var report = await Service(new() { [Raw] = Status }).FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal("Leader", report.LeaderName);
        Assert.Equal("b/lead", report.LeaderRepo);
        Assert.Equal(45, report.LeaderScore);
        Assert.Equal(Math.Round((45 + 32 + 22) / 3.0, 1), report.Top3Average);
        Assert.Equal("In the world", report.ReachedLabel);
        Assert.Equal(6, report.Fps);
        Assert.Equal(["Groundwork", "Exe runs", "First frame", "Main menu", "In the world"],
            report.Milestones.Where(m => m.Reached).Select(m => m.Label));
        Assert.Equal("2026-12-01", report.UpdatedAt);
    }

    [Fact]
    public async Task Every_Runner_Is_Listed_Best_First()
    {
        var service = Service(new() { [Raw] = Status });
        await service.FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal(["Leader", "Middle", "Slow One"], service.Runners.Select(r => r.Name));
        var middle = service.Runners[1];
        Assert.Equal(("c/mid", 32.0, "Main menu", 30.0, "Runs"), (middle.Repo, middle.Score, middle.Reached, middle.Fps, middle.Stability));
    }

    [Fact]
    public async Task Offline_Uses_Built_In_Data()
    {
        var report = await Service(new()).FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal("Leader", report.LeaderName);
        Assert.Equal("2026-12-01 (built-in data)", report.UpdatedAt);
        Assert.Single(report.Changes);   // no GitHub items either
    }

    [Fact]
    public async Task Github_Commits_Are_Added_Newest_First()
    {
        var report = await Service(new()
        {
            [Raw] = Status,
            ["https://api.github.com/repos/b/lead/commits?per_page=1"] =
                """[ { "commit": { "message": "Faster shaders\n\nlong text", "committer": { "date": "2026-11-30T10:00:00Z" } } } ]""",
            ["https://api.github.com/repos/c/mid/commits?per_page=1"] =
                """[ { "commit": { "message": "Menu fix", "committer": { "date": "2026-11-28T09:00:00Z" } } } ]""",
        }).FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal(
            [("2026-11-30", "COMMIT", "Leader: Faster shaders"), ("2026-11-28", "COMMIT", "Middle: Menu fix"), ("2026-11-27", "MILESTONE", "Leader: player control")],
            report.Changes.Select(c => (c.Date, c.Kind, c.Text)));
    }

    [Fact]
    public async Task Broken_Github_Answer_Is_Left_Out()
    {
        var report = await Service(new()
        {
            [Raw] = Status,
            ["https://api.github.com/repos/b/lead/commits?per_page=1"] = """{ "message": "API rate limit exceeded" }""",
        }).FetchAsync(TestContext.Current.CancellationToken);
        Assert.Single(report.Changes);
    }

    [Fact]
    public async Task Shipped_Data_File_Is_Valid()
    {
        var report = await new MacPortStatusService(new HttpClient(new FakeHttp(new())), MacPortStatusService.BuiltInJson).FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal("VIctory-macOS", report.LeaderName);
        Assert.Equal("pragyaangaur/VIctory-macOS", report.LeaderRepo);
        Assert.NotEmpty(report.Changes);
    }

    [AvaloniaFact]
    public async Task Port_Status_Shows_Mac_Data_And_Source_Line()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        w.ShowPage("PortStatusView");
        var end = DateTime.UtcNow.AddSeconds(20);
        while (w.FindControl<TextBlock>("PortLeaderNameText")!.Text != "VIctory-macOS" && DateTime.UtcNow < end)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(20);
        }
        Assert.Equal("VIctory-macOS", w.FindControl<TextBlock>("PortLeaderNameText")!.Text);
        Assert.Equal("Data: Mac runner status (this repository) and GitHub", w.FindControl<TextBlock>("PortSourceText")!.Text);
        Assert.EndsWith("(built-in data)", w.FindControl<TextBlock>("PortUpdatedText")!.Text);   // tests are offline
        var runners = w.FindControl<ItemsControl>("PortRunnersList")!.ItemsSource!.Cast<MacPortStatusService.RunnerStatus>().ToList();
        Assert.Equal("VIctory-macOS", runners[0].Name);
        Assert.Contains(runners, r => r.Name == "Native VIctory for macOS");
        w.Close();
    }
}
