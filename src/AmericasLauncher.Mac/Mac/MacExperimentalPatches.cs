// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Puts a runner's experimental patches (Settings > Experimental Patches) on its downloaded source and takes them off
/// again with git apply. A patch changes the runner's code, so it counts only once the runner is built again.
/// The source update resets the source, so <see cref="ApplyOnAsync"/> puts the patches that are on back after it.
/// </summary>
public static class MacExperimentalPatches
{
    public static string PathOf(ExperimentalPatch patch) => Path.Combine(RunnerService.PatchesDir, patch.File);

    /// <summary>The other patches in <paramref name="all"/> whose file holds the same code as <paramref name="patch"/>'s
    /// (one patch offered twice with other variables, as the 16 and 18 GB memory patches): only one of them is on at
    /// a time, and the code stays on the source while one of them is.</summary>
    public static IReadOnlyList<ExperimentalPatch> SameCode(ExperimentalPatch patch, IEnumerable<ExperimentalPatch> all)
    {
        var path = PathOf(patch);
        if (!File.Exists(path)) return [];
        var bytes = File.ReadAllBytes(path);
        return all.Where(x => x.File != patch.File && File.Exists(PathOf(x)) && File.ReadAllBytes(PathOf(x)).AsSpan().SequenceEqual(bytes))
            .ToList();
    }

    /// <summary>True when the patch is on the runner's source now.</summary>
    public static async Task<bool> IsAppliedAsync(RunnerProfile p, ExperimentalPatch patch, CancellationToken ct = default) =>
        RunnerService.HasSource(p) && File.Exists(PathOf(patch)) &&
        await Git(p, $"apply --check --reverse \"{PathOf(patch)}\"", _ => { }, ct) == 0;

    /// <summary>Puts the patch on (on = true) or takes it off the runner's source. True when the source ends up
    /// as asked; false when the patch is missing or does not fit this version of the runner.</summary>
    public static async Task<bool> SetAsync(
        RunnerProfile p, ExperimentalPatch patch, bool on, Action<string> log, CancellationToken ct = default)
    {
        if (!RunnerService.HasSource(p))
        {
            log($"{p.Name} has no downloaded source yet: the patch is put on when it is downloaded.");
            return true;
        }
        if (!File.Exists(PathOf(patch)))
        {
            log($"[!!] Patch file {patch.File} is missing.");
            return false;
        }
        if (await IsAppliedAsync(p, patch, ct) == on)
        {
            log(on ? $"[ok] {patch.Title}: already on the source." : $"[ok] {patch.Title}: not on the source.");
            return true;
        }
        // A source that already holds the patch's code (a fork or local branch that took it in) does not take the
        // patch, but reads its variables: then the patch counts as on, and only its variables are passed.
        if (on && await Git(p, $"apply --check \"{PathOf(patch)}\"", _ => { }, ct) != 0 && await HasCodeAsync(p, patch, ct))
        {
            log($"[ok] {patch.Title}: this version of {p.Name} already has its code; only its variables are passed at launch.");
            return true;
        }
        var ok = await Git(p, $"apply {(on ? "" : "--reverse ")}--whitespace=nowarn \"{PathOf(patch)}\"", log, ct) == 0;
        if (!ok)
            log(on ? $"[!!] {patch.Title} does not fit this version of {p.Name}; nothing was changed."
                   : $"[!!] {patch.Title} could not be taken off the source.");
        else
            log((on ? $"[ok] {patch.Title} is on the source." : $"[ok] {patch.Title} is off the source.") +
                " Build the runner again for it to count.");
        return ok;
    }

    /// <summary>Puts every patch that is on back on the source (after a source update reset it).</summary>
    public static async Task ApplyOnAsync(
        RunnerProfile p, IReadOnlyList<ExperimentalPatch> on, Action<string> log, CancellationToken ct = default)
    {
        foreach (var patch in on)
            await SetAsync(p, patch, true, log, ct);
    }

    /// <summary>True when the patch passes variables and the runner's source already reads every one of them.</summary>
    public static async Task<bool> HasCodeAsync(RunnerProfile p, ExperimentalPatch patch, CancellationToken ct = default)
    {
        if (!RunnerService.HasSource(p) || patch.Env.Count == 0) return false;
        foreach (var e in patch.Env)
            if (await Git(p, $"grep -q -F \"{e.Name}\"", _ => { }, ct) != 0)
                return false;
        return true;
    }

    private static Task<int> Git(RunnerProfile p, string args, Action<string> log, CancellationToken ct) =>
        ProcessRunner.RunAsync("git", args, RunnerService.SourceDir(p), log, ct);
}
