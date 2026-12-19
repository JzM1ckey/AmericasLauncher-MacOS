// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// CrossOver 26.3 and CrossOver Preview 27 no longer ship bin/wineloader: their signed loader is
/// lib/wine/x86_64-unix/wine. Vodka macOS's setup.py and env.sh still require bin/wineloader in a CrossOver
/// bundle and use it directly (never CrossOver's bin/wine bottle wrapper). This prepares a small cached layout
/// outside the signed application whose bin/wineloader links to the real loader, and leaves CrossOver untouched.
/// A CrossOver that already has bin/wineloader is used as it is.
/// </summary>
public sealed class MacCrossOverCompat
{
    private static readonly string[] CxNames = ["CrossOver", "CrossOver Preview", "CrossOver-Preview"];
    private readonly string _applicationsDir;
    private readonly string? _home;

    public MacCrossOverCompat(string? applicationsDir = null, string? home = null)
    {
        _applicationsDir = applicationsDir ?? "/Applications";
        _home = home;
    }

    /// <summary>
    /// The WINE path to pass to Vodka's setup and launch: a cached layout with bin/wineloader when the selected
    /// CrossOver needs one, else null so the runner's own default choice is unchanged. <paramref name="existingWine"/>
    /// is a WINE value the user already set (launch options), which always wins.
    /// </summary>
    public string? WineOverride(string sourceDir, string? existingWine = null, Action<string>? log = null)
    {
        if (!string.IsNullOrWhiteSpace(existingWine)) return null;
        try
        {
            var home = ResolveHome();
            var cx = FindCrossOverRoot(sourceDir, home);
            if (cx == null) return null;

            if (IsExecutable(Path.Combine(cx, "bin", "wineloader"))) return null;
            var bundle = Path.GetFileName(Path.GetDirectoryName(cx)) == "SharedSupport";
            if (!bundle && !Directory.Exists(Path.Combine(cx, "lib64", "apple_gptk"))) return null;

            var realLoader = FindRealLoader(cx);
            if (realLoader == null) return null;

            var overlayCx = EnsureOverlay(home, cx, realLoader);
            var wine = Path.Combine(overlayCx, "bin", "wine");
            if (!IsExecutable(wine)) return null;
            log?.Invoke($"CrossOver has no executable bin/wineloader; using its real loader through a cached layout: {wine}");
            return wine;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            log?.Invoke("[!!] Could not prepare CrossOver's loader layout: " + ex.Message);
            return null;
        }
    }

    private string ResolveHome() =>
        _home ?? (Environment.GetEnvironmentVariable("LARP_MACOS_HOME") is { Length: > 0 } home
            ? home
            : Path.Combine(UserHome(), ".cache", "vodka-macos"));

    // Vodka's setup.py uses Path.home(), which reads HOME on macOS. Match it so setup and launch agree on
    // launcher.json even when HOME is redirected (tests, portable setups).
    private static string UserHome() =>
        Environment.GetEnvironmentVariable("HOME") is { Length: > 0 } home
            ? home
            : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    private string? FindCrossOverRoot(string sourceDir, string home)
    {
        var saved = ReadSavedWine(home);
        if (!string.IsNullOrWhiteSpace(saved))
        {
            var expanded = ExpandHome(saved);
            if (File.Exists(expanded) || Directory.Exists(expanded))
                return ResolveCrossOverRoot(expanded);
            // A saved layout we made was removed: fall back to the default app instead of the path picker.
            if (!IsInside(expanded, CompatRoot(home))) return null;
        }

        // Vodka prefers its own built Wine over CrossOver; leave that untouched.
        if (File.Exists(Path.Combine(sourceDir, "target", "wine-cx", "bin", "wine"))) return null;
        foreach (var name in CxNames)
        {
            var app = Path.Combine(_applicationsDir, name + ".app");
            if (Directory.Exists(app)) return ResolveCrossOverRoot(app);
        }
        return null;
    }

    /// <summary>The saved launcher.json's wine path, or null when there is no readable saved choice.</summary>
    private static string? ReadSavedWine(string home)
    {
        var config = Path.Combine(home, "launcher.json");
        if (!File.Exists(config)) return null;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(config));
            return doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("wine", out var wine) && wine.ValueKind == JsonValueKind.String
                ? wine.GetString()
                : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    private static string ExpandHome(string path) =>
        path == "~" ? UserHome()
        : path.StartsWith("~/", StringComparison.Ordinal) ? Path.Combine(UserHome(), path[2..])
        : path;

    /// <summary>Resolves a CrossOver.app, its inner CrossOver folder, a Wine root or a bin/wine file to the inner folder.</summary>
    private static string? ResolveCrossOverRoot(string path)
    {
        if (Directory.Exists(path))
        {
            var shared = Path.Combine(path, "Contents", "SharedSupport");
            if (Directory.Exists(shared))
            {
                foreach (var name in CxNames)
                {
                    var cx = Path.Combine(shared, name);
                    if (LooksLikeCrossOverRoot(cx)) return cx;
                }
                foreach (var dir in Directory.EnumerateDirectories(shared).Order(StringComparer.Ordinal))
                    if (LooksLikeCrossOverRoot(dir)) return dir;
                return null;
            }
            return LooksLikeCrossOverRoot(path) || Directory.Exists(Path.Combine(path, "lib", "wine")) ? path : null;
        }
        if (!File.Exists(path)) return null;
        var bin = Path.GetDirectoryName(path);
        return bin == null ? null : Path.GetDirectoryName(bin);
    }

    private static bool LooksLikeCrossOverRoot(string dir) =>
        Directory.Exists(dir) && (File.Exists(Path.Combine(dir, "bin", "wine"))
            || File.Exists(Path.Combine(dir, "bin", "wineloader"))
            || Directory.Exists(Path.Combine(dir, "CrossOver-Hosted Application"))
            || Directory.Exists(Path.Combine(dir, "lib", "wine")));

    private static string? FindRealLoader(string cx) =>
        new[]
        {
            Path.Combine(cx, "lib", "wine", "x86_64-unix", "wine"),
            Path.Combine(cx, "lib64", "wine", "x86_64-unix", "wine"),
            Path.Combine(cx, "CrossOver-Hosted Application", "wineloader"),
        }.FirstOrDefault(IsExecutable);

    private static string CompatRoot(string home) => Path.Combine(home, "crossover-compat");

    private static string EnsureOverlay(string home, string cx, string realLoader)
    {
        var cxName = CxNames.Contains(Path.GetFileName(cx)) ? Path.GetFileName(cx) : CxNames[0];
        var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(cx))))[..16].ToLowerInvariant();
        var parent = Path.Combine(CompatRoot(home), key);
        var app = Path.Combine(parent, "CrossOver.app");
        var overlayCx = Path.Combine(app, "Contents", "SharedSupport", cxName);
        if (IsUsableOverlay(overlayCx)) return overlayCx;

        Directory.CreateDirectory(parent);
        var temp = Path.Combine(parent, ".tmp-" + Guid.NewGuid().ToString("N"));
        try
        {
            BuildOverlay(temp, cx, cxName, realLoader);
            var built = Path.Combine(temp, "Contents", "SharedSupport", cxName);
            if (!IsUsableOverlay(built)) throw new IOException("The CrossOver loader layout was not created.");
            if (Directory.Exists(app)) RunnerService.DeleteDirectorySafe(app);
            Directory.Move(temp, app);
        }
        catch (IOException) when (IsUsableOverlay(overlayCx))
        {
            // Another launcher run made the same layout first.
        }
        finally
        {
            if (Directory.Exists(temp)) RunnerService.DeleteDirectorySafe(temp);
        }
        return overlayCx;
    }

    private static bool IsUsableOverlay(string overlayCx) =>
        IsExecutable(Path.Combine(overlayCx, "bin", "wineloader"))
        && IsExecutable(Path.Combine(overlayCx, "bin", "wine"))
        && Directory.Exists(Path.Combine(overlayCx, "lib"));

    private static void BuildOverlay(string tempApp, string cx, string cxName, string realLoader)
    {
        var overlayCx = Path.Combine(tempApp, "Contents", "SharedSupport", cxName);
        var bin = Path.Combine(overlayCx, "bin");
        Directory.CreateDirectory(bin);

        foreach (var item in Directory.EnumerateFileSystemEntries(cx))
        {
            var name = Path.GetFileName(item);
            if (name is "bin" or "lib" or "lib64") continue;
            AddLink(Path.Combine(overlayCx, name), item);
        }
        foreach (var dir in new[] { "lib", "lib64" })
        {
            var source = Path.Combine(cx, dir);
            if (Directory.Exists(source)) Directory.CreateSymbolicLink(Path.Combine(overlayCx, dir), source);
        }

        var seen = new HashSet<string>(StringComparer.Ordinal) { "wineloader" };
        void LinkBinItems(string source)
        {
            if (!Directory.Exists(source)) return;
            foreach (var item in Directory.EnumerateFileSystemEntries(source))
            {
                var name = Path.GetFileName(item);
                if (!seen.Add(name)) continue;
                AddLink(Path.Combine(bin, name), item);
            }
        }
        // CrossOver 26.3 keeps its commands (wine, wineserver, ...) in CrossOver-Hosted Application; Preview has
        // them in bin. Link both, then add the loader that Vodka's scripts require.
        LinkBinItems(Path.Combine(cx, "bin"));
        LinkBinItems(Path.Combine(cx, "CrossOver-Hosted Application"));
        if (!File.Exists(Path.Combine(bin, "wine")))
            File.CreateSymbolicLink(Path.Combine(bin, "wine"), realLoader);
        File.CreateSymbolicLink(Path.Combine(bin, "wineloader"), realLoader);
    }

    private static void AddLink(string link, string target)
    {
        if (Directory.Exists(target)) Directory.CreateSymbolicLink(link, target);
        else File.CreateSymbolicLink(link, target);
    }

    private static bool IsInside(string path, string dir)
    {
        var full = Path.GetFullPath(path);
        var root = Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        return full.StartsWith(root, StringComparison.Ordinal);
    }

    private static bool IsExecutable(string path)
    {
        try
        {
            if (OperatingSystem.IsWindows() || !File.Exists(path)) return false;
            var mode = File.GetUnixFileMode(path);
            return (mode & (UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute)) != 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return File.Exists(path);
        }
    }
}
