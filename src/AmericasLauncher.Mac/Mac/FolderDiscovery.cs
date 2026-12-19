// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Mac;

internal static class FolderDiscovery
{
    internal record Layout(string Id, string Script, string Binary);
    internal record Hit(string Kind, string Path, string[] Runners);
    internal record Report(List<Hit> Hits, bool Partial, int Folders);

    // Check each component, including intermediate directories like target/, before descending.
    internal static bool Matches(string folder, string relative)
    {
        if (string.IsNullOrEmpty(relative) || Path.IsPathRooted(relative)) return false;
        foreach (var part in relative.Split('/'))
        {
            if (part is "" or "." or "..") return false;
            folder = Path.Combine(folder, part);
            if (!Path.Exists(folder) || File.GetAttributes(folder).HasFlag(FileAttributes.ReparsePoint)) return false;
        }
        return File.Exists(folder);
    }

    internal static Report Scan(string root, Layout[] layouts, CancellationToken token)
    {
        var queue = new Queue<(string Path, int Depth)>();
        var hits = new List<Hit>();
        var partial = false;
        int scanned = 0, entries = 0;
        queue.Enqueue((Path.GetFullPath(root), 0));
        while (queue.TryDequeue(out var next))
        {
            token.ThrowIfCancellationRequested();
            if (++scanned > 2500 || hits.Count >= 100) return new(hits, true, scanned - 1);
            var (path, depth) = next;
            try
            {
                if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint)) continue;
                bool Has(string file) => Matches(path, file);
                foreach (var game in new[] { "game_scarlett_master.exe", "game_scarlett.exe" })
                    if (Has(game)) hits.Add(new("Game", Path.Combine(path, game), []));
                if (Has("sixm.dll") && Has("sixm_host.dll")) hits.Add(new("SixM", path, []));
                if (Has("ViceHook.dll") && Has("vimp.asi")) hits.Add(new("VI:MP", path, []));
                var matches = layouts.Where(l => Has(l.Script) && Has(l.Binary)).Select(l => l.Id).ToArray();
                if (matches.Length != 0) hits.Add(new("Runner", path, matches));
                else if (Has("tools/macos/vodka.sh") && Has("target/x86_64-pc-windows-gnullvm/release/vodka.exe"))
                    hits.Add(new("Vodka release (requires macdev build)", path, []));
                foreach (var item in new DirectoryInfo(path).EnumerateFileSystemInfos())
                {
                    token.ThrowIfCancellationRequested();
                    if (++entries > 100000) return new(hits, true, scanned);
                    if (item is not DirectoryInfo || item.Name.StartsWith('.') ||
                        item.Name is "node_modules" or "target" or "wineprefix" or "cache" ||
                        item.Attributes.HasFlag(FileAttributes.ReparsePoint)) continue;
                    if (depth >= 6 || queue.Count >= 2500) { partial = true; continue; }
                    queue.Enqueue((item.FullName, depth + 1));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { partial = true; }
        }
        return new(hits, partial, scanned);
    }
}
