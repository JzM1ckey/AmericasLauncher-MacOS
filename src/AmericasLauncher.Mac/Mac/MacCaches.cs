// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Every cache the runners build up, for "Clear All Caches": the VIctory pipeline cache, BareMetalVI's shader
/// cache, Metal's own cache of the native BareMetalVI app and D3DMetal's shader caches of the runners' exes.
/// Runners, BareMetalVI's lifted title and saves are not caches and are kept; D3DMetal's caches of other
/// programs (Steam, other games) share its folder and are kept too.
/// </summary>
public static class MacCaches
{
    public sealed record Entry(string Name, string Path);

    /// <summary>The cache folders that exist now.</summary>
    public static List<Entry> Existing()
    {
        var list = new List<Entry>
        {
            new("VIctory pipeline cache", RunnerService.PipelineCacheDir),
            new("BareMetalVI shader cache", BareMetalCacheDir()),
        };
        var userCache = System.IO.Path.GetDirectoryName(MacShaderCache.Root);
        if (userCache != null)
            list.Add(new("BareMetalVI Metal cache", System.IO.Path.Combine(userCache, "dev.baremetal.native")));
        if (Directory.Exists(MacShaderCache.Root))
            foreach (var dir in Directory.EnumerateDirectories(MacShaderCache.Root).Order(StringComparer.Ordinal))
                if (IsRunnerExe(System.IO.Path.GetFileName(dir)))
                    list.Add(new("D3DMetal cache of " + System.IO.Path.GetFileName(dir), dir));
        return list.Where(e => Directory.Exists(e.Path)).DistinctBy(e => e.Path).ToList();
    }

    /// <summary>Deletes every existing cache; returns the bytes freed. A folder that cannot be deleted is
    /// skipped and named in <paramref name="failed"/>.</summary>
    public static long ClearAll(List<string> failed)
    {
        long freed = 0;
        foreach (var e in Existing())
        {
            var bytes = RunnerService.GetDirectorySize(e.Path);
            try
            {
                RunnerService.DeleteDirectorySafe(e.Path);
                freed += bytes;
            }
            catch (Exception ex)
            {
                failed.Add($"{e.Path}: {ex.Message}");
            }
        }
        return freed;
    }

    /// <summary>The exes the runners build (victory.exe, xcl.exe, MacBox's gdk-run.exe, VIctory's test builds
    /// victory_gpu-*.exe).</summary>
    private static bool IsRunnerExe(string name) =>
        name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
        (name.StartsWith("victory", StringComparison.OrdinalIgnoreCase) || name.StartsWith("xcl", StringComparison.OrdinalIgnoreCase) ||
         name.StartsWith("gdk-run", StringComparison.OrdinalIgnoreCase));

    /// <summary>BareMetalVI's cache folder, as baremetal-core's config.rs finds it: BAREMETAL_CACHE_DIR, else
    /// baremetal/cache under LOCALAPPDATA, XDG_CACHE_HOME or ~/.cache. Its sibling "data" holds saves.</summary>
    public static string BareMetalCacheDir()
    {
        var set = Environment.GetEnvironmentVariable("BAREMETAL_CACHE_DIR");
        if (!string.IsNullOrEmpty(set)) return set;
        var baseDir = Environment.GetEnvironmentVariable("LOCALAPPDATA") is { Length: > 0 } local ? local
            : Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is { Length: > 0 } xdg ? xdg
            : System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache");
        return System.IO.Path.Combine(baseDir, "baremetal", "cache");
    }
}
