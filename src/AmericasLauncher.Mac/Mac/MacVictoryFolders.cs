// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

/// <summary>
/// Folders VIctory keeps in a runner's Wine prefix: its home is %LOCALAPPDATA%\victory of the prefix's Wine user
/// (drive_c/users/&lt;user&gt;/AppData/Local/victory; CrossOver's user is "crossover"), and the game's saves are in
/// data/&lt;TITLE_ID&gt;/saves there.
/// </summary>
public static class MacVictoryFolders
{
    /// <summary>The folder name under AppData/Local that a runner keeps its data in: MacBox and WinMac have their own,
    /// the VIctory based ones use "victory".</summary>
    public static string DataName(string runnerId) =>
        runnerId.StartsWith("macbox", StringComparison.OrdinalIgnoreCase) ? "macbox"
        : runnerId.StartsWith("winmac", StringComparison.OrdinalIgnoreCase) ? "winmac"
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
    public static string? FindSaves(string victoryHome)
    {
        try
        {
            var data = Path.Combine(victoryHome, "data");
            if (!Directory.Exists(data)) return null;
            return Directory.EnumerateDirectories(data)
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch { return null; }
    }
}
