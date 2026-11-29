// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Mac;

/// <summary>
/// Turns VIctory's game log into what the Launch page shows: colour codes removed, the statistics it writes every
/// few seconds folded into one status line (fps, draws, shaders still compiling), and the rest passed on.
/// The full log stays in logs/game.log.
/// </summary>
public sealed partial class MacGameLog
{
    [GeneratedRegex(@"\x1B\[[0-9;?]*[ -/]*[@-~]")] private static partial Regex Ansi();
    [GeneratedRegex(@" INFO (victory_gpu::(host|descriptor|shadow|alias|resource|queue|ray_skip|pipeline|frame)|victory_hle::modules::dstorage)\b")]
    private static partial Regex Chatty();
    [GeneratedRegex(@"WARN victory_gpu::(host: (slow host submission|still waiting for the host GPU)|draw: a dispatch (without a host pipeline dropped|of the BVH builder held back))")]
    private static partial Regex ChattyWarning();
    [GeneratedRegex(@"([0-9.]+) fps, .*?([0-9]+) draws/frame")] private static partial Regex Fps();
    [GeneratedRegex(@"\(([0-9]+) being made")] private static partial Regex BeingMade();

    private int _untranslated;

    /// <summary>The newest status, such as "30 fps · 2466 draws/frame · compiling 12 shaders", or null before the first.</summary>
    public string? Status { get; private set; }

    public static string StripColours(string line) => Ansi().Replace(line, "");

    /// <summary>Reads one line: returns it cleaned for the log, or null when it only updates <see cref="Status"/>.</summary>
    public string? Read(string raw)
    {
        var line = StripColours(raw);
        if (line.Contains("shader does not translate", StringComparison.Ordinal))
        {
            _untranslated++;
            return null;
        }
        var fps = Fps().Match(line);
        if (fps.Success && line.Contains(" INFO victory_gpu::host:", StringComparison.Ordinal))
        {
            var status = $"{Round(fps.Groups[1].Value)} fps · {fps.Groups[2].Value} draws/frame";
            var made = BeingMade().Match(line);
            if (made.Success && made.Groups[1].Value != "0") status += $" · compiling {made.Groups[1].Value} shaders";
            if (_untranslated > 0) status += $" · {_untranslated} shaders skipped";
            Status = status;
            return null;
        }
        return Chatty().IsMatch(line) || ChattyWarning().IsMatch(line) ? null : line;
    }

    private static string Round(string fps) =>
        double.TryParse(fps, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)
            ? v.ToString(v < 10 ? "0.0" : "0", CultureInfo.InvariantCulture)
            : fps;
}
