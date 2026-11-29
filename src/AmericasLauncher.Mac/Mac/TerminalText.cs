// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// The Mac build's stand-in for the shared Services/TerminalText.cs, which is left out of this project because it
/// colours text with WPF types. The shared ProcessRunner needs only StripControlSequences, kept the same here.
/// </summary>
internal static partial class TerminalText
{
    // CSI includes color, style, and cursor commands. Require a control prefix so ordinary brackets survive.
    [GeneratedRegex(@"(?:\x1B\[|\x9B)([0-?]*)([ -/]*)([@-~])")]
    private static partial Regex ControlSequence();

    internal static string StripControlSequences(string text) => ControlSequence().Replace(text, "");
}
