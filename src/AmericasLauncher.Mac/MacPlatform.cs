// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher;

/// <summary>What the Mac build does with features that still only work on Windows.</summary>
public static class MacPlatform
{
    /// <summary>Written to the log by every action that is not available on macOS yet.</summary>
    public const string NotAvailableMessage = "[!!] Not available on macOS yet.";

    /// <summary>
    /// Start of every Windows-only action: on macOS writes <see cref="NotAvailableMessage"/> and returns true,
    /// so the caller stops (<c>if (MacPlatform.Block(Log)) return;</c>). On Windows it does nothing.
    /// </summary>
    public static bool Block(Action<string> report)
    {
        if (OperatingSystem.IsWindows()) return false;
        report(NotAvailableMessage);
        return true;
    }
}
