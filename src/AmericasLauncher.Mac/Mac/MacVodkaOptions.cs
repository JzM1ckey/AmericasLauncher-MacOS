// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Mac;

/// <summary>
/// Vodka macOS's per-launch options. Its start-macos.sh takes them as arguments, and differently for its two
/// runtimes (Rosetta 2: "--console series-s ... game folder"; CrossArch: "--play --series-s ..."). The launcher keeps
/// them as launch variables of its own (AL_VODKA_*), like any other tile, and turns them into arguments here.
/// </summary>
public static class MacVodkaOptions
{
    private const string Prefix = "AL_VODKA_";
    public const string Output = Prefix + "OUTPUT", Scale = Prefix + "SCALE", Fps = Prefix + "FPS", FrameGen = Prefix + "FRAMEGEN",
        Ram = Prefix + "RAM", Draw = Prefix + "DRAW", Window = Prefix + "WINDOW", VSync = Prefix + "VSYNC",
        LowMemory = Prefix + "LOW_MEMORY";
    public const string PadSpeaker = "LARP_PADSPEAKER";
    public const string RedstoneAne = "FSR4_REDSTONE_ANE";
    public const string OutputCap = "FSR4_OUTPUT_CAP";

    private const string WindowGroup = "Display/Window and display: launch variables";
    private const string FramesGroup = "Frames/Frame generation";
    private const string MemoryGroup = "Memory/Memory: launch variables";
    private const string ControllerGroup = "Controls/Controller";

    private static readonly Dictionary<string, string> On = new(StringComparer.OrdinalIgnoreCase) { ["on"] = "1" };
    private static readonly Dictionary<string, string> OnOff = new(StringComparer.OrdinalIgnoreCase) { ["on"] = "1", ["off"] = "0" };

    public static bool AppliesTo(RunnerProfile p) => p.Id.Equals("vodka-macos", StringComparison.OrdinalIgnoreCase);

    public static readonly GameSettingEntry[] Entries =
    [
        new(MacGameSettings.LaunchSection, Output, "Output size",
            "The size the game's picture is scaled up to, for this launcher's starts. auto matches the main display. Larger sizes lower the frame rate.",
            ["720p", "1080p", "qhd", "4k", "auto"], false, null, WindowGroup, DefaultLabel: "Runner default"),
        new(MacGameSettings.LaunchSection, Scale, "Render scale",
            "The size the 3D picture is drawn at before it is scaled up: quality is two thirds a side, ultra quality 77 %, native the whole output size. 720p output is always native.",
            ["quality", "ultra quality", "native"], false,
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                { ["quality"] = "quality", ["ultra quality"] = "ultra-quality", ["native"] = "native" }, WindowGroup, DefaultLabel: "Runner default"),
        new(MacGameSettings.LaunchSection, Fps, "Game frame limit",
            "Caps the game's own frames, before generated ones. Wins over the F10 menu's cap.",
            ["uncapped", "30", "40", "60"], false, null, WindowGroup, DefaultLabel: "Runner default"),
        new(MacGameSettings.LaunchSection, Window, "Borderless full screen",
            "CrossArch only. on starts the game full screen; Option+Return switches while it runs.",
            ["on"], false, On, WindowGroup, DefaultLabel: "Off (default)"),
        new(MacGameSettings.LaunchSection, VSync, "VSync",
            "CrossArch only. on shows frames in step with the display.",
            ["on"], false, On, WindowGroup, DefaultLabel: "Off (default)"),
        new(MacGameSettings.LaunchSection, FrameGen, "Frame generation at start",
            "CrossArch only. AMD Redstone 2x/3x/4x uses neural frame generation (4x needs Metal 4). settle is WinMac's generator (experimental). MetalFX and motion vectors need Xbox Series X; off is for Series S, as Series X starts without it.",
            ["off", "Redstone 2x", "Redstone 3x", "Redstone 4x", "settle", "MetalFX", "motion vectors"], false,
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["off"] = "off", ["Redstone 2x"] = "redstone", ["Redstone 3x"] = "redstone3x", ["Redstone 4x"] = "redstone4x",
                ["settle"] = "settle", ["MetalFX"] = "framegen", ["motion vectors"] = "mvfg"
            }, FramesGroup, DefaultLabel: "Runner default"),
        new(MacGameSettings.LaunchSection, RedstoneAne, "Redstone on Neural Engine",
            "Offloads AMD Redstone 2x/4x neural passes to the Apple Neural Engine (FSR4_REDSTONE_ANE=1, ARM64 only). Opt-in; falls back to GPU if unavailable.",
            ["on", "off"], false, OnOff, FramesGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(MacGameSettings.LaunchSection, OutputCap, "Frame generation output cap",
            "Caps displayed output refresh rate in Hz (FSR4_OUTPUT_CAP) for smooth adaptive frame generation pacing.",
            ["60", "90", "120"], false, null, FramesGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(MacGameSettings.LaunchSection, LowMemory, "Low memory mode (16 GB)",
            "Passes --low-memory for 16 GB streaming limits. Useful on 16 GB Macs to avoid out-of-memory crashes.",
            ["on"], false, On, MemoryGroup, DefaultLabel: "Off (default)"),
        new(MacGameSettings.LaunchSection, Ram, "Memory profile",
            "CrossArch with Xbox Series S only. Experimental memory budgets: auto picks one by this Mac's memory. Turns frame generation off and needs a GPU with hardware ray tracing (M3 or newer).",
            ["auto", "16", "24", "full"], false, null, MemoryGroup, DefaultLabel: "Automatic", Advanced: true),
        new(MacGameSettings.LaunchSection, Draw, "Object and grass distance",
            "CrossArch with Xbox Series S only, in percent. Shorter is faster. Turns frame generation off.",
            ["70", "80", "90", "100"], false, null, MemoryGroup, DefaultLabel: "100% (default)", Advanced: true),
        new(MacGameSettings.LaunchSection, PadSpeaker, "DualSense speaker",
            "Opt-in DualSense controller speaker output (LARP_PADSPEAKER=1).",
            ["on", "off"], false, OnOff, ControllerGroup, DefaultLabel: "Off (default)"),
    ];

    /// <summary>The arguments for one start. Takes the AL_VODKA_* variables out of <paramref name="env"/>. An option
    /// the runtime or console has no use for is left out and named in the log: start-macos.sh would refuse to start.</summary>
    /// <param name="args">The runner's arguments: the game folder, or --play for CrossArch, and the player's own.</param>
    public static List<string> Apply(List<string> args, IDictionary<string, string?> env, bool crossArch, string console,
        string gameFolder, Action<string> log)
    {
        var set = env.Where(kv => kv.Key.StartsWith(Prefix, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(kv.Value))
            .ToDictionary(kv => kv.Key, kv => kv.Value!.Trim());
        foreach (var key in env.Keys.Where(k => k.StartsWith(Prefix, StringComparison.Ordinal)).ToList()) env.Remove(key);
        string? Take(string key) => set.Remove(key, out var v) ? v : null;
        void Skip(string key, string why)
        {
            if (set.Remove(key)) log($"{Entries.First(e => e.Key == key).Label}: not used, {why}.");
        }

        var add = new List<string>();
        var output = Take(Output);
        if (output != null) add.AddRange(["--output", output]);
        if (output == "720p") Skip(Scale, "720p output is always native");
        if (Take(Scale) is { } scale)
            add.AddRange(crossArch
                ? ["--render-scale", scale switch { "quality" => "0.66666667", "ultra-quality" => "0.77", _ => scale }]
                : ["--render-mode", scale]);
        if (Take(Fps) is { } fps) add.AddRange(["--fps", fps]);
        if (Take(LowMemory) == "1") add.Add("--low-memory");

        if (!crossArch)
        {
            foreach (var key in new[] { Window, VSync, FrameGen, Ram, Draw }) Skip(key, "it needs the CrossArch runtime");
            if (console != "off") add.InsertRange(0, ["--console", console == "x" ? "series-x" : "series-s"]);
            return [.. add, .. args];   // options before the game folder
        }

        env["VODKA_GAME"] = gameFolder;   // --play takes no folder; its setup step reads this one
        if (Take(Window) == "1") add.Add("--borderless");
        if (Take(VSync) == "1") add.Add("--vsync");
        if (console == "x")
        {
            add.Add("--series-x");
            foreach (var key in new[] { Ram, Draw }) Skip(key, "it needs Xbox Series S");
            if (Take(FrameGen) is { } generator && generator != "off") add.Add("--" + generator);
        }
        else if (set.ContainsKey(Ram) || set.ContainsKey(Draw))
        {
            add.Add("--series-s");   // this preset has no frame generation
            if (Take(Ram) is { } ram) add.AddRange(["--ram-profile", ram]);
            if (Take(Draw) is { } draw) add.AddRange(["--draw-distance", draw]);
            if (set.GetValueOrDefault(FrameGen) != "off") Skip(FrameGen, "the memory profile and distance turn it off");
        }
        else if (set.GetValueOrDefault(FrameGen) is "framegen" or "mvfg") Skip(FrameGen, "it needs Xbox Series X");
        else if (Take(FrameGen) is { } generator) add.Add(generator == "off" ? "--no-framegen" : "--" + generator);
        return [.. args, .. add];
    }
}
