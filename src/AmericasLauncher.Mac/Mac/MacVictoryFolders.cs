// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

/// <summary>
/// Folders VIctory keeps in a runner's Wine prefix: its home is %LOCALAPPDATA%\victory of the prefix's Wine user
/// (drive_c/users/&lt;user&gt;/AppData/Local/victory; CrossOver's user is "crossover"), and the game's saves are in
/// data/&lt;TITLE_ID&gt;/saves there.
/// </summary>
public static class MacVictoryFolders
{
    /// <summary>The VIctory home in <paramref name="prefixDir"/>: the first Wine user that has one, else where
    /// CrossOver's user would have it.</summary>
    public static string VictoryHome(string prefixDir)
    {
        var users = Path.Combine(prefixDir, "drive_c", "users");
        try
        {
            if (Directory.Exists(users))
                foreach (var user in Directory.EnumerateDirectories(users).Order(StringComparer.Ordinal))
                {
                    var home = Path.Combine(user, "AppData", "Local", "victory");
                    if (Directory.Exists(home)) return home;
                }
        }
        catch { /* an unreadable prefix has no home yet */ }
        return Path.Combine(users, "crossover", "AppData", "Local", "victory");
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
