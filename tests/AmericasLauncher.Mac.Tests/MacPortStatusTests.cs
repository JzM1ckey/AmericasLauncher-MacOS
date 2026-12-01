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
        Assert.Equal(["Groundwork", "Exe runs", "First frame", "Menus", "In the world"],
            report.Milestones.Where(m => m.Reached).Select(m => m.Label));
        Assert.Equal("2026-12-01", report.UpdatedAt);
    }

    private const string Tracker = "https://gta6-mac-tracker.vercel.app/";

    /// <summary>A page shaped like the tracker's: its data is one line, "const DATA = {...};", in an inline script.</summary>
    private const string TrackerPage = """
        <html><body><header><span class="live">Data 30.11.26</span><span id="clock"></span></header>
        <script>
        const DATA = {"efforts": [{"id": "hw", "name": "Halfwave", "repo": "halfwave50/VIctory-macOS-halfwave50", "url": "https://github.com/halfwave50/VIctory-macOS-halfwave50", "approach": "Wine + D3DMetal", "stage_n": 5, "best_fps": 6.1, "shown_fps": null, "best_fps_where": "Mac mini M5 Pro, 24 GB", "picture": "Close to the console", "picture_pts": 5, "stability": "Rare crash", "evidence": "Self-reported", "summary": "A Mac fork.", "works": "Player control in the prologue | Sunlight and shadows", "blocking": "Slow while driving"}, {"id": "vm", "name": "VIctory for macOS", "repo": "pragyaangaur/VIctory-macOS", "stage_n": 5, "best_fps": 6, "picture": "Partial", "picture_pts": 3, "stability": "Runs", "works": "Player control", "blocking": ""}, {"id": "mv", "name": "MetVL", "repo": "cloverfield11/MetVL", "stage_n": 1, "best_fps": null, "picture": "None yet", "picture_pts": 0, "stability": "-", "works": "", "blocking": "No world frames yet"}], "macs": [], "pc": [], "private": []};
          const STAGES = ['Groundwork'];
        </script></body></html>
        """;

    [Fact]
    public async Task The_Tracker_Gives_The_Runners_Scored_As_It_Scores_Them()
    {
        var service = Service(new() { [Tracker] = TrackerPage, [Raw] = Status });
        var report = await service.FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal(["Halfwave", "VIctory for macOS", "MetVL"], service.Runners.Select(r => r.Name));
        var hw = service.Runners[0];
        Assert.Equal(61.1, hw.Score);   // Player control 50 + 6.1 fps + picture 5
        Assert.Equal(59.0, service.Runners[1].Score);
        Assert.Equal(10.0, service.Runners[2].Score);   // Exe runs, no fps
        Assert.Equal(("halfwave50/VIctory-macOS-halfwave50", "Player control", "Close to the console", 6.1, "Rare crash", "Player control in the prologue"),
            (hw.Repo, hw.Reached, hw.Render, hw.Fps, hw.Stability, hw.Story));
        Assert.Equal("Halfwave", report.LeaderName);
        Assert.Equal(Math.Round((61.1 + 59 + 10) / 3, 1), report.Top3Average);
        Assert.Equal("30.11.26 (tracker)", report.UpdatedAt);
        Assert.Contains("Player control", report.Milestones.Where(m => m.Reached).Select(m => m.Label));
        Assert.DoesNotContain("Playable", report.Milestones.Where(m => m.Reached).Select(m => m.Label));
        Assert.Contains(report.Changes, c => c.Text == "Leader: player control");   // our own notes stay
    }

    private const string MetalWatch = "https://metalwatch-vi.github.io/api/v1/latest.json";

    /// <summary>Shaped like MetalWatch-VI's api/v1/latest.json (only the fields the launcher reads).</summary>
    private const string MetalWatchJson = """
        { "schema_version": "1.0", "last_updated_utc": "2026-12-01T10:45:48Z",
          "projects": [
            { "id": "bm", "name": "BareMetalVI", "repo": "BareMetalVI/BareMetalVI", "track": "native", "verification": "Verified", "score": 56.9,
              "playable": true, "milestone": "Playable (~4.3–5.4 FPS · open world walk/drive)", "upstream": "Native host, no Wine" },
            { "id": "jd", "name": "0xjohnny Direct Metal (VIctory)", "repo": "0xjohnnydev/VIctory-macOS-halfwave50", "track": "hybrid", "verification": "Self-reported",
              "score": 66.9, "playable": true, "milestone": "Playable (~30 FPS self-rep M5 Pro 64 GB)", "upstream": "Fork of Halfwave" },
            { "id": "mv", "name": "MetVL", "repo": "cloverfield11/MetVL", "track": "native", "verification": "Verified", "score": 12, "milestone": "Boots", "upstream": "" } ],
          "recent_changelog": [ { "date": "1 Dec 10:45", "timestamp": "2026-12-01T10:45:48Z", "tag": "Fast Track", "title": "0xjohnny Direct Metal takes #1" } ] }
        """;

    [Fact]
    public async Task MetalWatch_Comes_First_With_Its_Own_Scores()
    {
        var service = Service(new() { [MetalWatch] = MetalWatchJson, [Tracker] = TrackerPage, [Raw] = Status });
        var report = await service.FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal(["0xjohnny Direct Metal (VIctory)", "BareMetalVI", "MetVL"], service.Runners.Select(r => r.Name));
        var jd = service.Runners[0];
        Assert.Equal(("0xjohnnydev/VIctory-macOS-halfwave50", 66.9, "Playable", 30.0, "Self-reported", "hybrid"),
            (jd.Repo, jd.Score, jd.Reached, jd.Fps, jd.Stability, jd.Render));
        Assert.Equal(5.4, service.Runners[1].Fps);   // the top of a range
        Assert.Equal(0, service.Runners[2].Fps);
        Assert.Equal("2026-12-01 10:45 UTC (MetalWatch)", report.UpdatedAt);
        Assert.Contains(report.Changes, c => c is { Date: "2026-12-01", Kind: "FAST TRACK", Text: "0xjohnny Direct Metal takes #1" });
        Assert.Contains(report.Changes, c => c.Text == "Leader: player control");   // our own notes stay
    }

    [Fact]
    public async Task Without_MetalWatch_The_Tracker_Page_Is_Used()
    {
        var report = await Service(new() { [MetalWatch] = "{ \"broken\": ", [Tracker] = TrackerPage, [Raw] = Status })
            .FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal("Halfwave", report.LeaderName);
    }

    [Fact]
    public async Task A_Tracker_Page_Without_Its_Data_Falls_Back_To_Our_File()
    {
        var service = Service(new() { [Tracker] = "<html>maintenance</html>", [Raw] = Status });
        var report = await service.FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal("Leader", report.LeaderName);
        Assert.Equal("2026-12-01", report.UpdatedAt);
    }

    [Fact]
    public async Task With_Everything_Offline_The_Built_In_File_Is_Used()
    {
        var report = await Service(new()).FetchAsync(TestContext.Current.CancellationToken);
        Assert.Equal("Leader", report.LeaderName);
        Assert.EndsWith("(built-in data)", report.UpdatedAt);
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
        var header = (StackPanel)w.FindControl<TextBlock>("PortSourceText")!.Parent!;   // the tracker is credited and linked
        Assert.Contains(header.Children.OfType<HyperlinkButton>(), b => b.NavigateUri == new Uri("https://gta6-mac-tracker.vercel.app/"));
        Assert.Contains(header.Children.OfType<TextBlock>(), t => t.Text == " by @Sentaxic, else ");
        Assert.EndsWith("(built-in data)", w.FindControl<TextBlock>("PortUpdatedText")!.Text);   // tests are offline
        var runners = w.FindControl<ItemsControl>("PortRunnersList")!.ItemsSource!.Cast<MacPortStatusService.RunnerStatus>().ToList();
        Assert.Equal("VIctory-macOS", runners[0].Name);
        Assert.Contains(runners, r => r.Name == "Native VIctory for macOS");
        w.Close();
    }
}
