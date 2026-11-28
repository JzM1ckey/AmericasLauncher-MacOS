// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>Folders and files only the Mac build uses.</summary>
public static class MacPaths
{
    /// <summary>
    /// Where runners are installed unless Settings names another folder: ~/AmericasLauncher/runners.
    /// It has no spaces on purpose: Wine's build breaks on paths with spaces, and the shared default
    /// (~/Library/Application Support/...) has one.
    /// </summary>
    public static string DefaultRunnersRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AmericasLauncher", "runners");

    /// <summary>The Mac-only settings (upscaler, FidelityFX folder), next to the shared config.json.</summary>
    public static string SettingsFile => Path.Combine(Paths.Root, "mac-settings.json");
}
