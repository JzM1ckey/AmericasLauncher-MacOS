// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>One option of a runner's in-game settings menu (F10) that the launcher shows too: the settings.ini key,
/// its label and the values the menu offers. "default" leaves the runner's own choice.</summary>
public sealed record GameSetting(string Key, string Label, IReadOnlyList<string> Choices);

/// <summary>
/// The settings file of a runner's F10 menu (WinMac's, and MacBox's port of it): settings.ini beside the title's
/// saves in the runner's Wine prefix (drive_c/users/&lt;user&gt;/AppData/Local/&lt;runner&gt;/data/&lt;title id&gt;). The
/// launcher and the menu read and write the same file: a value set here before launch is what the menu shows, and
/// a change made in the menu is what the launcher shows next time.
/// </summary>
public static class MacGameSettings
{
    /// <summary>The supported title's id (its Game/TitleId).</summary>
    private const string TitleId = "7952987A";

    private static readonly string[] Switch = ["off", "on"];

    private static readonly GameSetting[] MacBox =
    [
        new("resolution", "Resolution", ["3840x2160", "2560x1440", "1920x1080", "1664x936", "1600x900", "1280x720"]),
        new("frame_rate", "Frame-rate cap", ["30", "40", "60"]),
        new("upscaler_mode", "Upscaler mode", ["quality", "balanced", "performance", "ultra"]),
        new("frame_generation", "Frame generation", Switch),
        new("frame_counter", "Frame-rate counter", Switch),
    ];

    private static readonly GameSetting[] WinMac =
    [
        new("resolution", "Resolution", ["3840x2160", "2560x1440", "1920x1080", "1664x936", "1280x720"]),
        new("frame_rate", "Frame-rate cap", ["30", "40", "60"]),
        new("upscaler", "Upscaler (MetalFX)", ["temporal", "spatial", "bilinear"]),
        new("upscaler_mode", "Upscaler mode", ["quality", "balanced", "performance", "ultra performance"]),
        new("frame_generation", "Frame generation", Switch),
        new("frame_generation_cleanup", "FG motion clean-up", Switch),
        new("present_filter", "Window scaling", ["nearest", "linear", "metalfx"]),
        new("frame_counter", "Frame-rate counter", Switch),
    ];

    /// <summary>The runner's data folder name under AppData/Local, or null when it has no F10 menu.</summary>
    private static string? DataName(RunnerProfile p) =>
        p.Id.StartsWith("winmac", StringComparison.OrdinalIgnoreCase) ? "winmac"
        : p.Id.Equals("mriya", StringComparison.OrdinalIgnoreCase) ? "macbox"   // MacBox's own runners have no F10 menu
        : null;

    /// <summary>The options the launcher shows for this runner; empty for a runner without the menu.</summary>
    public static IReadOnlyList<GameSetting> For(RunnerProfile p) => DataName(p) switch
    {
        "winmac" => WinMac,
        "macbox" => MacBox,
        _ => [],
    };

    /// <summary>The runner's settings.ini: the one that exists, else where the runner will write it.</summary>
    public static string? FilePath(RunnerProfile p, MacRunnerExtras extras)
    {
        if (DataName(p) is not { } name || extras.WinePrefix == "") return null;
        var prefix = Path.IsPathRooted(extras.WinePrefix)
            ? extras.WinePrefix
            : Path.Combine(RunnerService.SourceDir(p), extras.WinePrefix);
        var users = Path.Combine(prefix, "drive_c", "users");
        try
        {
            if (Directory.Exists(users))
                foreach (var user in Directory.GetDirectories(users))
                {
                    var file = Path.Combine(user, "AppData", "Local", name, "data", TitleId, "settings.ini");
                    if (File.Exists(file) || Directory.Exists(Path.GetDirectoryName(file))) return file;
                }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return Path.Combine(users, "crossover", "AppData", "Local", name, "data", TitleId, "settings.ini");
    }

    /// <summary>The file's values by key (empty when there is no file).</summary>
    public static Dictionary<string, string> Read(string path)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(path)) return values;
        foreach (var line in File.ReadAllLines(path))
            if (Entry(line) is { } e) values[e.Key] = e.Value;
        return values;
    }

    /// <summary>Sets <paramref name="key"/> to <paramref name="value"/> in place of its line, keeping every other line
    /// and comment; a key the file lacks goes at the end of its [picture] section (made if missing).</summary>
    public static void Write(string path, string key, string value)
    {
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();
        var line = $"{key} = {value}";
        var at = lines.FindLastIndex(l => Entry(l) is { } e && e.Key == key);
        if (at >= 0)
            lines[at] = line;
        else
        {
            var header = lines.FindIndex(l => l.Trim() == "[picture]");
            if (header < 0)
            {
                if (lines.Count > 0 && lines[^1].Trim() != "") lines.Add("");
                lines.Add("[picture]");
                lines.Add(line);
            }
            else
            {
                var end = lines.FindIndex(header + 1, l => l.TrimStart().StartsWith('['));
                var insert = end < 0 ? lines.Count : end;
                while (insert > header + 1 && lines[insert - 1].Trim() == "") insert--;
                lines.Insert(insert, line);
            }
        }
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var tmp = path + ".new";
        File.WriteAllLines(tmp, lines);
        File.Move(tmp, path, overwrite: true);
    }

    private static (string Key, string Value)? Entry(string line)
    {
        var t = line.Trim();
        if (t.Length == 0 || t[0] is ';' or '#' or '[') return null;
        var eq = t.IndexOf('=');
        if (eq < 0) return null;
        var value = t[(eq + 1)..];
        var cut = value.IndexOfAny([';', '#']);
        if (cut >= 0) value = value[..cut];
        return (t[..eq].Trim(), value.Trim());
    }
}
