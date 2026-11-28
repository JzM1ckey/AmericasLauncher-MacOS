// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher;

/// <summary>What the Mac build does with features that still only work on Windows.</summary>
public static class MacPlatform
{
    /// <summary>Written to the log by every action that is not available on macOS yet.</summary>
    public const string NotAvailableMessage = "[!!] Not available on macOS yet.";
}
