// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Mac;

// These folders can also be used by other launchers. Keep them out of Clear All.
internal static class VodkaCaches
{
    internal static string MultiplayerRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AmericasLauncher", "Multiplayer");

    internal static IEnumerable<MacCaches.Entry> Existing() => Find(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache", "vodka-macos"),
        MultiplayerRoot, MacShaderCache.Root);

    static bool Folder(string path) => Directory.Exists(path) && new DirectoryInfo(path).LinkTarget == null;

    internal static IEnumerable<MacCaches.Entry> Find(string home, string mp, string metal)
    {
        if (Folder(metal) && Folder(Path.Combine(metal, "vodka.exe")))
            yield return new("D3DMetal · shared", Path.Combine(metal, "vodka.exe"));
        var roots = new List<(string Name, string Dir)>();
        var cache = Path.Combine(home, "cache");
        if (Folder(home) && Folder(cache))
            try
            {
                foreach (var dir in Directory.GetDirectories(cache, "d3dmetal-*").Order(StringComparer.Ordinal))
                    roots.Add((Path.GetFileName(dir), dir));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        foreach (var client in new[] { "sixm", "vimp" })
            if (Folder(mp) && Folder(Path.Combine(mp, client)))
                roots.Add((client == "sixm" ? "SixM" : "VI:MP", Path.Combine(mp, client, "cache")));
        foreach (var (name, dir) in roots)
            if (Folder(dir))
                foreach (var leaf in new[] { "shaders", "pipelines" })
                    if (Folder(Path.Combine(dir, leaf)))
                        yield return new($"{name} · {leaf}", Path.Combine(dir, leaf));
    }
}
