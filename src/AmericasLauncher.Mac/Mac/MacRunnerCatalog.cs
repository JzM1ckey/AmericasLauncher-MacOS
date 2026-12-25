// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>What the Mac build needs to know about a runner beyond the shared runner fields
/// (the "mac" block of runners.mac.json). Paths are relative to the runner's source folder. Console is the
/// Xbox profile used until the user picks one: "x", "s" or "off". ConsoleFirst: the runner takes --console
/// before its other arguments (a native runner's script stops reading options at the game folder).
/// ShaderConverterEnv: the variable that gets the path of Apple's Metal Shader Converter, for setup and launch.
/// RayTracingEnv: the runner's switch for the game's ray tracing (MacBox's MACBOX_BVH_BUILDER, on by default); the
/// Ray tracing button sets it to 0. GameDirIni: an ini file (relative to the source folder) whose game_dir line the
/// runner reads instead of an argument (larp-macos's user/settings.ini); the launcher writes the game folder there.
/// SetupPty: run the setup in a pseudo-terminal so its [y/N] prompts can be answered (Vodka macOS's setup asks
/// before downloading its compiler or installing tools through Homebrew). CrossOverCompat: pass WINE a cached
/// CrossOver layout with bin/wineloader when the installed CrossOver only ships lib/wine/x86_64-unix/wine
/// (Vodka macOS's setup.py and env.sh require the loader there). ReleaseMarker: the runner comes as a zip from its
/// GitHub releases, and this file in it names its version (<see cref="MacReleaseSource"/>); "": from git.</summary>
public sealed record MacRunnerExtras(
    string BuiltFile,
    IReadOnlyList<string> Checks,
    IReadOnlyList<string> Upscalers,
    string WinePrefix,
    string Console = "x",
    bool ConsoleFirst = false,
    string ShaderConverterEnv = "",
    string RayTracingEnv = "",
    string GameDirIni = "",
    IReadOnlyDictionary<string, string>? Env = null,
    IReadOnlyList<MacRunnerTool>? AddOns = null,
    bool SetupPty = false,
    bool CrossOverCompat = false,
    string ReleaseMarker = "")
{
    /// <summary>The runner's add-ons (mac.tool, then mac.tools): WinMac's FSR 4, then its native ARM64 Wine.</summary>
    public IReadOnlyList<MacRunnerTool> Tools => AddOns ?? [];

    /// <summary>The first add-on that is no runtime: the one the runner page offers as a first-run step.</summary>
    public MacRunnerTool? Tool => Tools.FirstOrDefault(t => t.Runtime == "");

    /// <summary>Variables the launcher sets for this runner's setup and every launch (mac.env); the player's launch
    /// options win over them.</summary>
    public IReadOnlyDictionary<string, string> AlwaysEnv => Env ?? new Dictionary<string, string>();

    public static readonly MacRunnerExtras None = new("", [], [], "");
}

/// <summary>An optional add-on a runner sets up with a script of its own once it is built (mac.tool): WinMac's FSR 4
/// upscaler. <see cref="Done"/> is a file (relative to the runner's source) that is there once it is set up.
/// A tool with a <see cref="Runtime"/> is another way to run the runner, set up instead of its build commands or
/// next to them (WinMac's native ARM64 Wine): it is chosen while that launch variable is "1", and
/// <see cref="Checks"/>, when given, take the place of the runner's own. <see cref="LaunchArgs"/>, when given, take
/// the place of the runner's launch arguments while it is chosen (Vodka macOS's CrossArch: --play).</summary>
public sealed record MacRunnerTool(string Label, string ReinstallLabel, string Command, string Done, string Hint,
    string Runtime = "", IReadOnlyList<string>? Checks = null, string LaunchArgs = "");

/// <summary>The runners for Apple Silicon (Data/runners.mac.json): the shared runner fields plus Mac extras.</summary>
public sealed class MacRunnerCatalog
{
    private readonly Dictionary<string, MacRunnerExtras> _extras;

    public IReadOnlyList<RunnerProfile> Profiles { get; }

    private MacRunnerCatalog(List<RunnerProfile> profiles, Dictionary<string, MacRunnerExtras> extras)
    {
        Profiles = profiles;
        _extras = extras;
    }

    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "Data", "runners.mac.json");

    /// <summary>The user's own runners, in the same form as runners.mac.json, added after the bundled ones:
    /// a runner of one's own (a local fork, a branch of one's own) that an update of the launcher does not
    /// replace or remove. An id already in the bundled list is skipped.</summary>
    public static string UserFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "runners.local.json");

    public static MacRunnerCatalog Load()
    {
        var profiles = new List<RunnerProfile>();
        var extras = new Dictionary<string, MacRunnerExtras>(StringComparer.OrdinalIgnoreCase);
        Read(File.ReadAllText(FilePath), profiles, extras);
        if (File.Exists(UserFilePath))
        {
            try { Read(File.ReadAllText(UserFilePath), profiles, extras); }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                Console.Error.WriteLine($"runners.local.json was not read: {ex.Message}");
            }
        }
        return new MacRunnerCatalog(profiles, extras);
    }

    private static void Read(string json, List<RunnerProfile> profiles, Dictionary<string, MacRunnerExtras> extras)
    {
        var known = profiles.Select(p => p.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var added = (JsonSerializer.Deserialize<List<RunnerProfile>>(json) ?? new()).Where(p => !known.Contains(p.Id)).ToList();
        profiles.AddRange(added);
        var ids = added.Select(p => p.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // The shared RunnerProfile ignores the "mac" block, so it is read in a second pass.
        using var doc = JsonDocument.Parse(json);
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            if (item.TryGetProperty("id", out var idProp) && !ids.Contains(idProp.GetString() ?? "")) continue;
            if (!item.TryGetProperty("id", out var id) || !item.TryGetProperty("mac", out var mac)) continue;
            extras[id.GetString() ?? ""] = new MacRunnerExtras(
                Str(mac, "builtFile"), List(mac, "checks"), List(mac, "upscalers"), HomePath(Str(mac, "winePrefix")),
                Str(mac, "console") is "s" or "off" ? Str(mac, "console") : "x",
                mac.TryGetProperty("consoleFirst", out var first) && first.ValueKind == JsonValueKind.True,
                Str(mac, "shaderConverterEnv"),
                Str(mac, "rayTracingEnv"),
                Str(mac, "gameDirIni"),
                mac.TryGetProperty("env", out var envProp) && envProp.ValueKind == JsonValueKind.Object
                    ? envProp.EnumerateObject().ToDictionary(e => e.Name, e => e.Value.GetString() ?? "")
                    : null,
                AddOnsOf(mac),
                mac.TryGetProperty("setupPty", out var setupPty) && setupPty.ValueKind == JsonValueKind.True,
                mac.TryGetProperty("crossOverCompat", out var crossOverCompat) && crossOverCompat.ValueKind == JsonValueKind.True,
                Str(mac, "releaseMarker"));
        }
    }

    private static List<MacRunnerTool>? AddOnsOf(JsonElement mac)
    {
        var list = new List<MacRunnerTool>();
        void Add(JsonElement t)
        {
            if (t.ValueKind == JsonValueKind.Object && Str(t, "command") != "")
                list.Add(new MacRunnerTool(Str(t, "label"), Str(t, "reinstallLabel"), Str(t, "command"), Str(t, "done"), Str(t, "hint"),
                    Str(t, "runtime"), t.TryGetProperty("checks", out _) ? List(t, "checks") : null, Str(t, "launchArgs")));
        }
        if (mac.TryGetProperty("tool", out var tool)) Add(tool);
        if (mac.TryGetProperty("tools", out var tools) && tools.ValueKind == JsonValueKind.Array)
            foreach (var t in tools.EnumerateArray()) Add(t);
        return list.Count > 0 ? list : null;
    }

    public MacRunnerExtras Extras(RunnerProfile p) =>
        _extras.TryGetValue(p.Id, out var e) ? e : MacRunnerExtras.None;

    /// <summary>True when the runner takes --console series-s|series-x: every VIctory fork (it builds victory.exe),
    /// whether its launch script is victory.sh (run --execute) or a script of its own such as Halfwave's
    /// play-main-mac.sh, which the shared <see cref="RunnerProfile.SupportsConsole"/> does not see.</summary>
    public bool SupportsConsole(RunnerProfile p) =>
        p.SupportsConsole || Extras(p).ConsoleFirst || Extras(p).BuiltFile.EndsWith("victory.exe", StringComparison.OrdinalIgnoreCase);

    /// <summary>True once the runner's setup has built it. Its launch script already exists right after
    /// cloning, so the built file is what counts.</summary>
    public bool IsInstalled(RunnerProfile p) =>
        BaseBuilt(p) || Extras(p).Tools.Any(t => t.Runtime != "" && ToolInstalled(p, t));

    /// <summary>True once the runner's own build commands have built it (WinMac: its Rosetta 2 setup).</summary>
    public bool BaseBuilt(RunnerProfile p)
    {
        var built = Extras(p).BuiltFile;
        return built != "" && File.Exists(Path.Combine(RunnerService.SourceDir(p), built));
    }

    /// <summary>The runner's other runtime (a tool with <see cref="MacRunnerTool.Runtime"/>), or null.</summary>
    public MacRunnerTool? RuntimeTool(RunnerProfile p) => Extras(p).Tools.FirstOrDefault(t => t.Runtime != "");

    /// <summary>True when the runtime chosen (<paramref name="runtime"/>, null for the runner's own) is set up.</summary>
    public bool RuntimeBuilt(RunnerProfile p, MacRunnerTool? runtime) =>
        runtime == null ? BaseBuilt(p) : ToolInstalled(p, runtime);

    /// <summary>True once the runner's first add-on (<see cref="MacRunnerTool"/>) is set up.</summary>
    public bool ToolInstalled(RunnerProfile p) => Extras(p).Tool is { } t && ToolInstalled(p, t);

    /// <summary>True once <paramref name="tool"/> is set up: what it makes is there.</summary>
    public bool ToolInstalled(RunnerProfile p, MacRunnerTool tool) =>
        tool.Done.Length > 0 && File.Exists(Path.Combine(RunnerService.SourceDir(p), tool.Done));

    /// <summary>"~/..." made absolute: a runner may keep its Wine prefix outside its checkout (MacBox's runtime
    /// refuses caches inside its source tree). Other paths stay relative to the runner's source folder.</summary>
    private static string HomePath(string path) =>
        path.StartsWith("~/", StringComparison.Ordinal)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), path[2..])
            : path;

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static IReadOnlyList<string> List(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array
            ? v.EnumerateArray().Select(x => x.GetString() ?? "").Where(s => s != "").ToList()
            : [];
}
