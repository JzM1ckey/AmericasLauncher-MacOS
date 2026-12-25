// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// The order of the runner cards: MetalWatch-VI's MW-Score v2.0, best first. The scores of the last download are
/// kept in runner-scores.json beside the launcher's config, so the order is there at once and without the internet.
/// </summary>
public static class MacRunnerOrder
{
    public static string FilePath => Path.Combine(Paths.Root, "runner-scores.json");

    /// <summary>The runners by score. Those MetalWatch does not list keep the catalog's order after the scored ones,
    /// and the Custom Runners stay last.</summary>
    public static List<RunnerProfile> Sort(IEnumerable<RunnerProfile> catalogOrder, IReadOnlyDictionary<string, double> scores) =>
        catalogOrder
            .OrderBy(p => p.IsCustom)
            .ThenByDescending(p => !p.IsCustom && scores.TryGetValue(RepoOf(p.GitUrl), out var s) ? s : -1)
            .ToList();   // OrderBy is stable

    /// <summary>"https://github.com/Owner/Name.git" -> "owner/name", as <see cref="ScoresOf"/> names its scores.</summary>
    internal static string RepoOf(string? gitUrl)
    {
        if (!Uri.TryCreate(gitUrl, UriKind.Absolute, out var url)
            || !url.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase)) return "";
        var repo = url.AbsolutePath.Trim('/').ToLowerInvariant();
        return repo.EndsWith(".git", StringComparison.Ordinal) ? repo[..^4] : repo;
    }

    public static Dictionary<string, double> ScoresOf(IEnumerable<MacPortStatusService.RunnerStatus> runners) =>
        runners.Where(r => r.Repo != "").GroupBy(r => r.Repo.ToLowerInvariant())
            .ToDictionary(g => g.Key, g => g.Max(r => r.Score));

    /// <summary>The scores of the last download; none before the first one or when the file cannot be read.</summary>
    public static Dictionary<string, double> Load()
    {
        try { return JsonSerializer.Deserialize<Dictionary<string, double>>(File.ReadAllText(FilePath)) ?? []; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return []; }
    }

    public static void Save(IReadOnlyDictionary<string, double> scores)
    {
        try
        {
            Directory.CreateDirectory(Paths.Root);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(scores));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* downloaded again next time */ }
    }
}
