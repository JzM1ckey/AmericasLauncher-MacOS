// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

/// <summary>
/// The environment for commands the launcher runs. An app opened from Finder or the Dock gets a short PATH
/// (/usr/bin:/bin:/usr/sbin:/sbin) without Homebrew, which Homebrew only adds in Terminal through ~/.zprofile;
/// runner setups need it, so its folders are put first.
/// </summary>
public static class MacShell
{
    /// <summary>Homebrew's folders, then rustup's (Homebrew keeps its rustup out of bin; rustup.rs puts it in
    /// ~/.cargo/bin): native runners build and start through cargo.</summary>
    private static readonly string[] HomebrewDirs =
    [
        "/opt/homebrew/bin", "/opt/homebrew/sbin", "/usr/local/bin", "/opt/homebrew/opt/rustup/bin",
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cargo", "bin")
    ];

    public static string PathWithHomebrew(string? path)
    {
        var parts = (path ?? "").Split(':', StringSplitOptions.RemoveEmptyEntries).ToList();
        var missing = HomebrewDirs.Where(d => !parts.Contains(d)).ToList();
        return missing.Count == 0 ? string.Join(':', parts) : string.Join(':', missing.Concat(parts));
    }

    /// <summary>PATH for a command started now, from this process's PATH.</summary>
    public static string CurrentPath() => PathWithHomebrew(Environment.GetEnvironmentVariable("PATH"));
}
