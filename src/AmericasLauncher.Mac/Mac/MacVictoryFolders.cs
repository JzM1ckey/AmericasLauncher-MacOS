// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

/// <summary>
/// Folders VIctory keeps in a runner's Wine prefix: its home is %LOCALAPPDATA%\victory of the prefix's Wine user
/// (drive_c/users/&lt;user&gt;/AppData/Local/victory; CrossOver's user is "crossover"), and the game's saves are in
/// data/&lt;TITLE_ID&gt;/saves there.
/// </summary>
public static class MacVictoryFolders
{
    /// <summary>The folder name under AppData/Local that a runner keeps its data in: MacBox, WinMac and Palmera have
    /// their own, the VIctory based ones use "victory".</summary>
    public static string DataName(string runnerId) =>
        runnerId.StartsWith("macbox", StringComparison.OrdinalIgnoreCase) ? "macbox"
        : runnerId.StartsWith("winmac", StringComparison.OrdinalIgnoreCase) ? "winmac"
        : runnerId.StartsWith("palmera", StringComparison.OrdinalIgnoreCase) ? "palmera"
        : "victory";

    /// <summary>The VIctory home in <paramref name="prefixDir"/>: the first Wine user that has one, else where
    /// CrossOver's user would have it.</summary>
    public static string VictoryHome(string prefixDir, string name = "victory")
    {
        var users = Path.Combine(prefixDir, "drive_c", "users");
        try
        {
            if (Directory.Exists(users))
                foreach (var user in Directory.EnumerateDirectories(users).Order(StringComparer.Ordinal))
                {
                    var home = Path.Combine(user, "AppData", "Local", name);
                    if (Directory.Exists(home)) return home;
                }
        }
        catch { /* an unreadable prefix has no home yet */ }
        return Path.Combine(users, "crossover", "AppData", "Local", name);
    }

    /// <summary>The newest data/&lt;TITLE_ID&gt;/saves under <paramref name="victoryHome"/> (the title ID differs per
    /// copy and there is normally one), or null when the game has not made one yet.</summary>
    public static string? FindSaves(string victoryHome) => FindSavesIn(Path.Combine(victoryHome, "data"));

    /// <summary>The newest &lt;TITLE_ID&gt;/saves in the data folder <paramref name="data"/>, or null when there is none.</summary>
    public static string? FindSavesIn(string data)
    {
        try
        {
            if (!Directory.Exists(data)) return null;
            return Directory.EnumerateDirectories(data)
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch { return null; }
    }

    /// <summary>WinMac's own folder in Application Support (WINMAC_SUPPORT_DIR overrides it, as in its scripts).</summary>
    public static string WinMacSupportDir() =>
        Environment.GetEnvironmentVariable("WINMAC_SUPPORT_DIR") is { Length: > 0 } dir
            ? dir
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", "WinMac");

    private static string UserCache() =>
        Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is { Length: > 0 } xdg
            ? xdg
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache");

    /// <summary>
    /// The data folder (TITLE_ID/saves, settings.ini, controls.ini) of a runner, or null when it is not known.
    /// WinMac checkouts with tools/macos/saves-folder.sh keep it outside every Wine prefix: the folder recorded in
    /// &lt;support&gt;/saves-folder, else &lt;support&gt;/Saves. Runners without a Wine prefix: larp-macos in user/data of
    /// its folder, Vodka macOS in $LARP_MACOS_HOME/data (~/.cache/vodka-macos), BareMetalVI (native, no
    /// %LOCALAPPDATA%) in the user cache's baremetal/data. Every other runner keeps it in its prefix.
    /// </summary>
    public static string? DataFolder(string sourceDir, string prefixDir, string runnerId, string? supportDir = null)
    {
        if (runnerId.Equals("larp-macos", StringComparison.OrdinalIgnoreCase)) return Path.Combine(sourceDir, "user", "data");
        if (runnerId.Equals("vodka-macos", StringComparison.OrdinalIgnoreCase))
            return Path.Combine(Environment.GetEnvironmentVariable("LARP_MACOS_HOME") is { Length: > 0 } home
                ? home : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache", "vodka-macos"), "data");
        if (runnerId.Equals("baremetalvi", StringComparison.OrdinalIgnoreCase)) return Path.Combine(UserCache(), "baremetal", "data");
        if (string.IsNullOrEmpty(prefixDir)) return null;
        if (DataName(runnerId) == "winmac" && File.Exists(Path.Combine(sourceDir, "tools", "macos", "saves-folder.sh")))
        {
            var support = supportDir ?? WinMacSupportDir();
            try
            {
                var pointer = Path.Combine(support, "saves-folder");
                if (File.Exists(pointer) && File.ReadLines(pointer).FirstOrDefault()?.Trim() is { Length: > 0 } f && Path.IsPathRooted(f))
                    return f;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return Path.Combine(support, "Saves");
        }
        return Path.Combine(VictoryHome(prefixDir, DataName(runnerId)), "data");
    }
}
