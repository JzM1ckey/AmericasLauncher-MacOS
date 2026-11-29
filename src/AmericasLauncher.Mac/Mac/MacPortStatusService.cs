// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Port Status for the Mac: the Apple Silicon runners' progress from data/mac-status.json in this repository
/// (downloaded, else the copy built into the app), plus each runner's latest commit from GitHub.
/// Portwatch VI tracks no Mac runners, so it is not used here.
/// </summary>
public sealed class MacPortStatusService(HttpClient http, Func<string> builtInJson)
{
    public const string StatusUrl = "https://raw.githubusercontent.com/JzM1ckey/AmericasLauncher-MacOS/main/data/mac-status.json";

    public MacPortStatusService() : this(CreateClient(), BuiltInJson) { }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher-Mac/{LauncherUpdateService.CurrentVersionString}");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    /// <summary>The copy of data/mac-status.json embedded in the app.</summary>
    public static string BuiltInJson()
    {
        using var stream = typeof(MacPortStatusService).Assembly.GetManifestResourceStream("mac-status.json")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>One Mac runner's progress, as data/mac-status.json gives it.</summary>
    public sealed record RunnerStatus(string Name, string Repo, double Score, string Reached, string Story, string Render, double Fps, string Stability)
    {
        public string ScoreLabel => $"{Score:0}%";
        public string FpsLabel => Fps > 0 ? $"{Fps:0.#} FPS" : "-";
    }

    /// <summary>Every runner from the last <see cref="FetchAsync"/>, best score first.</summary>
    public IReadOnlyList<RunnerStatus> Runners { get; private set; } = [];

    public async Task<PortStatusReport> FetchAsync(CancellationToken ct = default)
    {
        string json;
        var builtIn = false;
        try
        {
            json = await http.GetStringAsync(StatusUrl, ct);
            using var _ = JsonDocument.Parse(json);   // a broken download falls back too
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            json = builtInJson();
            builtIn = true;
        }

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var updated = Str(root, "updated");

        var runners = new List<RunnerStatus>();
        if (root.TryGetProperty("runners", out var list) && list.ValueKind == JsonValueKind.Array)
            foreach (var r in list.EnumerateArray())
                runners.Add(new RunnerStatus(Str(r, "name"), Str(r, "repo"), Num(r, "score"), Str(r, "reached"),
                    Str(r, "story"), Str(r, "render"), Num(r, "fps"), Str(r, "stability")));
        runners.Sort((a, b) => b.Score.CompareTo(a.Score));
        Runners = runners;
        var leader = runners.FirstOrDefault() ?? new RunnerStatus("-", "-", 0, "-", "-", "-", 0, "-");
        var top3 = runners.Count > 0 ? Math.Round(runners.Take(3).Average(r => r.Score), 1) : 0;

        // Same scale and labels as the Windows Port Status.
        var milestones = new List<PortMilestone>
        {
            new("groundwork", "Groundwork", 0, leader.Score >= 0),
            new("loads", "Exe runs", 10, leader.Score >= 10),
            new("boots", "First frame", 20, leader.Score >= 20),
            new("menu", "Main menu", 30, leader.Score >= 30),
            new("world", "In the world", 40, leader.Score >= 40),
            new("playable", "Playable", 50, leader.Score >= 50),
            new("complete", "Complete", 100, leader.Score >= 100)
        };

        var changes = new List<PortChangeItem>();
        if (root.TryGetProperty("changes", out var ch) && ch.ValueKind == JsonValueKind.Array)
            foreach (var c in ch.EnumerateArray())
                if (Str(c, "text") is { Length: > 0 } text)
                    changes.Add(new PortChangeItem(Str(c, "date"), (Str(c, "kind") is { Length: > 0 } k ? k : "update").ToUpperInvariant(), text));

        // Each runner's latest commit; anything GitHub does not answer is simply left out.
        var commits = await Task.WhenAll(runners.Where(r => r.Repo.Contains('/')).Select(r => LatestCommitAsync(r, ct)));
        changes.AddRange(commits.OfType<PortChangeItem>());
        changes = changes.OrderByDescending(c => c.Date, StringComparer.Ordinal).ToList();   // stable: file order kept per day

        return new PortStatusReport(
            UpdatedAt: builtIn ? $"{updated} (built-in data)" : updated,
            LeaderName: leader.Name,
            LeaderRepo: leader.Repo,
            LeaderScore: leader.Score,
            Top3Average: top3,
            ReachedLabel: leader.Reached,
            StoryLabel: leader.Story,
            RenderLabel: leader.Render,
            Fps: leader.Fps,
            StabilityLabel: leader.Stability,
            Milestones: milestones,
            Changes: changes);
    }

    private async Task<PortChangeItem?> LatestCommitAsync(RunnerStatus r, CancellationToken ct)
    {
        try
        {
            var json = await http.GetStringAsync($"https://api.github.com/repos/{r.Repo}/commits?per_page=1", ct);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0) return null;
            var commit = doc.RootElement[0].GetProperty("commit");
            var message = commit.GetProperty("message").GetString() ?? "";
            var date = commit.GetProperty("committer").GetProperty("date").GetDateTime();
            var firstLine = message.Split('\n')[0].Trim();
            return firstLine == "" ? null
                : new PortChangeItem(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "COMMIT", $"{r.Name}: {firstLine}");
        }
        catch (Exception)
        {
            return null;   // offline, rate limited, renamed repository ...
        }
    }

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static double Num(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;
}
