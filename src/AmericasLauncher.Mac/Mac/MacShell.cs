// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

/// <summary>
/// The environment for commands the launcher runs. An app opened from Finder or the Dock gets a short PATH
/// (/usr/bin:/bin:/usr/sbin:/sbin) without Homebrew, which Homebrew only adds in Terminal through ~/.zprofile;
/// runner setups need it, so its folders are put first.
/// </summary>
public static class MacShell
{
    private static readonly string[] HomebrewDirs = ["/opt/homebrew/bin", "/opt/homebrew/sbin", "/usr/local/bin"];

    public static string PathWithHomebrew(string? path)
    {
        var parts = (path ?? "").Split(':', StringSplitOptions.RemoveEmptyEntries).ToList();
        var missing = HomebrewDirs.Where(d => !parts.Contains(d)).ToList();
        return missing.Count == 0 ? string.Join(':', parts) : string.Join(':', missing.Concat(parts));
    }

    /// <summary>PATH for a command started now, from this process's PATH.</summary>
    public static string CurrentPath() => PathWithHomebrew(Environment.GetEnvironmentVariable("PATH"));
}
