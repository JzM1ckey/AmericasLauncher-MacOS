// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;

namespace AmericasLauncher.Mac;

/// <summary>
/// D3DMetal's compiled-shader cache, one folder per executable name in $(getconf DARWIN_USER_CACHE_DIR)d3dm. D3DMetal
/// reads the whole folder into memory when the game starts, and every VIctory runner runs as victory.exe, so after
/// runner updates the folder fills with shaders no build uses any more. On a 16 GB M1 Pro a 1.4 GB cache set aside
/// took Halfwave from 1.0 to 1.4 fps (median, first 7 minutes) with 0.8 GB less swap; the first start after
/// clearing compiles the shaders again.
/// </summary>
public static class MacShaderCache
{
    private static string? _root;

    /// <summary>The d3dm folder (tests point it at a scratch folder).</summary>
    public static string Root
    {
        get => _root ??= Path.Combine(UserCacheDir(), "d3dm");
        set => _root = value;
    }

    private static string UserCacheDir()
    {
        try
        {
            var psi = new ProcessStartInfo("/usr/bin/getconf", "DARWIN_USER_CACHE_DIR") { RedirectStandardOutput = true, UseShellExecute = false };
            using var p = Process.Start(psi)!;
            var dir = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit();
            if (dir != "") return dir;
        }
        catch { /* fall back below */ }
        return Path.Combine(Path.GetTempPath(), "..", "C");
    }

    /// <summary>Deletes the cache of <paramref name="exeName"/> (a file name such as victory.exe, nothing else);
    /// returns the megabytes freed, or 0 when there was none.</summary>
    public static double Clear(string exeName)
    {
        if (exeName != Path.GetFileName(exeName) || !exeName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return 0;
        var dir = Path.Combine(Root, exeName);
        if (!Directory.Exists(dir)) return 0;
        var bytes = new DirectoryInfo(dir).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
        Directory.Delete(dir, recursive: true);
        return bytes / 1048576.0;
    }
}
