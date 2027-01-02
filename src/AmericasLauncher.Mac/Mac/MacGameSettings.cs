// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>One option of a runner's in-game settings menu (F10) that the launcher shows too: the settings.ini key,
/// its label and the values the menu offers. "default" leaves the runner's own choice.</summary>
public sealed record GameSetting(string Key, string Label, IReadOnlyList<string> Choices);

/// <summary>One option as the runner's settings.ini describes it (the comment lines above its key): its file
/// section ("picture", "controls", "untested"), label, description, values and whether a change takes effect at
/// once. "default" is not among <see cref="Choices"/>: it is always offered first. A launch variable may show its
/// choices by name: <see cref="Values"/> gives the variable's value for each such choice ("fit 16:9" = 1).
/// <see cref="Group"/> places a launch variable: "Tab/Section" (empty: Picture, the size and frame rate).
/// <see cref="Also"/>: other variables a choice sets with it (null removes one); "default" removes them all.</summary>
public sealed record GameSettingEntry(
    string Section, string Key, string Label, string Hint, IReadOnlyList<string> Choices, bool Now,
    IReadOnlyDictionary<string, string>? Values = null, string Group = "",
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?>>? Also = null,
    string DefaultLabel = "", string ShortHint = "", bool Advanced = false);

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

    // WinMac's F10 menu (and WinMac 16 GB's) no longer has resolution, frame_rate or upscaler_mode: the title
    // logs them as "not an option of this version". The output size and frame cap are launch variables there.
    private static readonly GameSetting[] WinMac =
    [
        new("upscaler", "Upscaler (MetalFX)", ["temporal", "spatial", "bilinear"]),
        new("frame_generation", "Frame generation", Switch),
        new("frame_generation_cleanup", "FG motion clean-up", Switch),
        new("present_filter", "Window scaling", ["nearest", "linear", "metalfx"]),
        new("frame_counter", "Frame-rate counter", Switch),
    ];

    private static readonly GameSetting[] VodkaMacos =
    [
        new("frame_rate", "Frame-rate cap", ["20", "30", "40", "60"]),
        new("upscaler", "Upscaler", ["off", "fsr"]),
        new("upscaler_mode", "Upscaler mode", ["quality", "balanced", "performance", "ultra performance"]),
        new("frame_generation", "Frame generation", ["off", "2x"]),
        new("texture_detail", "Texture detail", ["full", "1 level down", "2 levels down"]),
    ];

    /// <summary>The section of the options that are launch variables (saved in the runner's launch options,
    /// not in settings.ini).</summary>
    public const string LaunchSection = "launch";

    private const string ResolutionHint =
        "The title's output size (its display modes on the Series S profile); the 3D picture is drawn smaller and scaled up to it. A new size translates shaders again on its first starts.";
    private const string FrameRateHint =
        "How often the layer hands the title a frame. A graphics preset of cap or lower also holds the title itself to 30.";

    private static Dictionary<string, string> Named(params (string Choice, string Value)[] pairs) =>
        pairs.ToDictionary(x => x.Choice, x => x.Value, StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, string> OnOff = Named(("on", "1"), ("off", "0"));

    /// <summary>WinMac.app's Upscaler: FSR 4's models (MetalFX temporal's path with WINMAC_FSR4) and MetalFX's own.</summary>
    private static readonly Dictionary<string, string> UpscalerChoices = Named(
        ("FSR 4 Lite", "temporal"), ("FSR 4 Lite + pixel fix", "temporal"), ("FSR 4.1.1 full model", "temporal"),
        ("FSR 4.1.1 full, exact math", "temporal"), ("FSR 4.1.1 full, lossy", "temporal"),
        ("FSR 4 Lite, reduced grid", "temporal"), ("FSR 4.1.1 full, reduced grid", "temporal"),
        ("MetalFX temporal", "temporal"), ("MetalFX spatial", "spatial"), ("bilinear", "bilinear"), ("the game's own", "0"));

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string?>> UpscalerAlso =
        UpscalerChoices.Keys.ToDictionary(c => c, c => (IReadOnlyDictionary<string, string?>)new Dictionary<string, string?>
        {
            ["WINMAC_FSR4"] = c.StartsWith("FSR 4", StringComparison.Ordinal) ? "412" : null,
            ["WINMAC_FSR4_MODE"] = c switch
            {
                "FSR 4 Lite" => "lite", "FSR 4 Lite + pixel fix" => "lite-pixfix", "FSR 4.1.1 full model" => "full",
                "FSR 4.1.1 full, exact math" => "full-exact", "FSR 4.1.1 full, lossy" => "full-lossy",
                "FSR 4 Lite, reduced grid" => "lite-rg", "FSR 4.1.1 full, reduced grid" => "full-rg", _ => null,
            },
            [IniPrefix + "upscaler"] = "default",
        }, StringComparer.OrdinalIgnoreCase);

    /// <summary>A linked key with this prefix is an option of settings.ini, not a launch variable.</summary>
    public const string IniPrefix = "ini:";

    /// <summary>"0%".."150%" in steps of 10 as 0..1.5, as WinMac.app offers the world's density.</summary>
    private static Dictionary<string, string> Percentages(int low) =>
        Enumerable.Range(0, (150 - low) / 10 + 1).Select(i => low + i * 10)
            .ToDictionary(n => $"{n}%", n => (n / 100.0).ToString(System.Globalization.CultureInfo.InvariantCulture),
                StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, string> Density = Percentages(0);
    private static readonly Dictionary<string, string> Distance = Percentages(20);

    /// <summary>"Play with": the button prompts (WINMAC_PROMPTS) and, with them, whether the game sees controllers.</summary>
    private static readonly Dictionary<string, string> PlayWith = Named(
        ("keyboard and mouse", "keyboard"), ("Xbox controller", "xbox"),
        ("DualSense / PlayStation controller", "playstation"), ("Nintendo controller", "nintendo"),
        ("whatever I used last", "auto"));

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string?>> PlayWithPads = new(StringComparer.OrdinalIgnoreCase)
    {
        ["keyboard and mouse"] = new Dictionary<string, string?> { ["WINMAC_HOST_PADS"] = "0" },
        ["Xbox controller"] = new Dictionary<string, string?> { ["WINMAC_HOST_PADS"] = null },
        ["DualSense / PlayStation controller"] = new Dictionary<string, string?> { ["WINMAC_HOST_PADS"] = null },
        ["Nintendo controller"] = new Dictionary<string, string?> { ["WINMAC_HOST_PADS"] = null },
        ["whatever I used last"] = new Dictionary<string, string?> { ["WINMAC_HOST_PADS"] = null },
    };

    /// <summary>The upscaler modes as WinMac 16 GB's render scale (the part of the output size drawn a side).</summary>
    private static readonly Dictionary<string, string> UpscalerModeScale =
        Named(("quality", "0.67"), ("balanced", "0.58"), ("performance", "0.5"), ("ultra performance", "0.33"));

    // Where WinMac's launch variables go (Tab/Section); the size and frame rate ones need none.
    public const string DisplayGroup = "Picture/Window and display: launch variables";
    public const string WorldGroup = "World/Crowds, traffic and draw distance: launch variables";
    public const string SystemGeneralGroup = "System/General: launch variables";
    public const string StartupGroup = "System/Shader preparation and intro: launch variables";
    public const string ControlsGroup = "Controls/Keyboard and controller: launch variables";
    public const string MouseGroup = "Controls/Mouse, sticks and steering: launch variables";
    public const string UpscalerGroup = "Picture/Upscaler: launch variables";
    public const string CounterGroup = "Picture/Frame-rate counter and F10 menu: launch variables";
    public const string MemoryGroup = "System/Memory: launch variables";
    public const string RaysGroup = "System/Ray tracing: launch variables";
    public const string FixesGroup = "Picture/Flicker and flash fixes: launch variables";
    public const string EffectsGroup = "Picture/Screen effects: launch variables";
    public const string PadRouteGroup = "DualSense/Input and prompts: launch variables";
    public const string PadVibrationGroup = "DualSense/Vibration: launch variables";
    public const string PadDrivingGroup = "DualSense/Driving and game effects: launch variables";
    public const string PadUsbGroup = "DualSense/Touchpad, light and USB: launch variables";
    public const string PadSpeakerGroup = "DualSense/Controller speaker and radio: launch variables";

    /// <summary>0..10, the strength steps of WinMac's DualSense rows.</summary>
    private static readonly string[] Steps = [.. Enumerable.Range(0, 11).Select(n => n.ToString())];

    /// <summary>Native DualSense input works only when the game sees controllers: on sets Play with to follow input
    /// (WINMAC_PROMPTS=auto, WinMac.app's default with native input), which also clears WINMAC_HOST_PADS=0.</summary>
    private static readonly Dictionary<string, IReadOnlyDictionary<string, string?>> NativePad = new(StringComparer.OrdinalIgnoreCase)
    {
        ["on"] = new Dictionary<string, string?> { ["WINMAC_HOST_PADS"] = null, ["WINMAC_PROMPTS"] = "auto" },
        ["off"] = new Dictionary<string, string?>(),
    };

    /// <summary>The wired speaker needs WinMac's second bridge (target/metal-speaker-trial, built by setup.sh).</summary>
    private static readonly Dictionary<string, IReadOnlyDictionary<string, string?>> SpeakerBridge = new(StringComparer.OrdinalIgnoreCase)
    {
        ["on"] = new Dictionary<string, string?> { ["BRIDGE_DIR"] = "metal-speaker-trial" },
        ["off"] = new Dictionary<string, string?> { ["BRIDGE_DIR"] = null },
    };

    /// <summary>The Controller speaker switch turns on what it needs, as WinMac.app's does.</summary>
    private static readonly Dictionary<string, IReadOnlyDictionary<string, string?>> SpeakerAll = new(StringComparer.OrdinalIgnoreCase)
    {
        ["on"] = new Dictionary<string, string?>
            { ["WINMAC_DUALSENSE_AUDIO"] = "1", ["WINMAC_DUALSENSE_SPEAKER"] = "1", ["BRIDGE_DIR"] = "metal-speaker-trial" },
        ["off"] = new Dictionary<string, string?>(),
    };

    private static readonly Dictionary<string, string> ConsoleChoices =
        Named(("Series X", "series-x"), ("PS5 Pro look", "series-x"));

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string?>> ConsoleAlso = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Series X"] = new Dictionary<string, string?> { ["WINMAC_PRO_LOOK"] = null },
        ["PS5 Pro look"] = new Dictionary<string, string?> { ["WINMAC_PRO_LOOK"] = "1" },
    };

    private static readonly Dictionary<string, string> HdrWhiteChoices = Named(
        ("150 nits", "150"), ("200 nits", "200"), ("250 nits", "250"), ("300 nits", "300"),
        ("350 nits", "350"), ("400 nits", "400"), ("450 nits", "450"), ("500 nits", "500"));

    private static readonly Dictionary<string, string> HdrShadowChoices = Named(
        ("As they are", "0"), ("A little brighter", "0.5"), ("Brighter", "1"), ("Clearly brighter", "1.5"),
        ("Much brighter", "2"), ("Very bright", "3"), ("Brightest", "4"));

    private static readonly Dictionary<string, string> FrameGenChoices =
        Named(("off", "0"), ("MetalFX", "1"), ("AMD Redstone", "1"));

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string?>> FrameGenAlso =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["off"] = new Dictionary<string, string?> { ["WINMAC_REDSTONE_FG"] = null, [IniPrefix + "frame_generation"] = "default" },
            ["MetalFX"] = new Dictionary<string, string?> { ["WINMAC_REDSTONE_FG"] = null, [IniPrefix + "frame_generation"] = "default" },
            ["AMD Redstone"] = new Dictionary<string, string?> { ["WINMAC_REDSTONE_FG"] = "1", [IniPrefix + "frame_generation"] = "default" },
        };

    /// <summary>WinMac's (sahib453) launch variables, from its README, docs/tuning.md and WinMac.app v0.1.23.</summary>
    private static readonly GameSettingEntry[] WinMacLaunch =
    [
        new(LaunchSection, "WINMAC_OUTPUT", "Resolution", ResolutionHint + " 1728x1080 and 2304x1440 are 16:10 and fill a MacBook screen; 2560x1080 and 3440x1440 are 21:9 ultrawide. 2560x1440, 3440x1440, 3456x2160 and 3840x2160 need the Series X console.",
            ["1280x720", "1664x936", "1728x1080", "1920x1080", "2304x1440", "2560x1080", "2560x1440", "3440x1440", "3456x2160", "3840x2160"], false, DefaultLabel: "1920×1080 (default)"),
        new(LaunchSection, "WINMAC_UPSCALER_MODE", "Render quality",
            "The size the title draws before the upscaler scales it up. balanced (58 %) is WinMac's default: 1120x624 for 1080p. quality is the title's own size (1280x720 for 1080p), sharper and slower. Below 58 % runs faster and looks softer.",
            ["quality", .. Enumerable.Range(44, 23).Reverse().Select(n => n == 58 ? "balanced" : $"{n}%")], false, DefaultLabel: "Balanced (58%)"),
        new(LaunchSection, "WINMAC_CONSOLE", "Console profile",
            "Series S is WinMac's default and runs fastest. Series X uses higher-detail assets and needs more memory and GPU power. PS5 Pro look adds extra console picture detail on top of Series X.",
            [.. ConsoleChoices.Keys], false, ConsoleChoices, "", ConsoleAlso, DefaultLabel: "Series S (default)"),
        new(LaunchSection, "WINMAC_METAL_ASPECT_16_9", "Aspect ratio",
            "fit 16:9 (WinMac's default) keeps the picture 16:9 with black bars where the window or screen is wider or taller. stretch to fill uses the whole window and can distort the picture.",
            ["fit 16:9", "stretch to fill"], false, Named(("fit 16:9", "1"), ("stretch to fill", "0")), DisplayGroup, DefaultLabel: "Fit 16:9 (default)"),
        new(LaunchSection, "WINMAC_METAL_RETINA", "Retina drawing",
            "on (the default) draws at the display's own pixels. Turn it off if the game window stays black.",
            ["on", "off"], false, OnOff, DisplayGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_HDR", "HDR (HDR10)",
            "Off by default. On a screen with HDR headroom, such as a MacBook Pro's XDR display, highlights go brighter than white; other screens stay SDR. Not tested with frame generation: if the picture freezes at the start, turn it off.",
            ["on", "off"], false, OnOff, DisplayGroup, DefaultLabel: "Off (default)"),
        new(LaunchSection, "WINMAC_HDR_SCENE_WHITE", "HDR brightness",
            "How bright plain white is in the HDR picture. Raise it if HDR looks too dark. Works with HDR on (macOS 26 or later).",
            [.. HdrWhiteChoices.Keys], false, HdrWhiteChoices, DisplayGroup, DefaultLabel: "Game default", Advanced: true),
        new(LaunchSection, "WINMAC_HDR_SHADOWS", "HDR dark areas",
            "Makes dark streets, rooms and nights easier to see while keeping lamps, signs and the sky as they are. Works with HDR on (macOS 26 or later).",
            [.. HdrShadowChoices.Keys], false, HdrShadowChoices, DisplayGroup, DefaultLabel: "As they are (default)", Advanced: true),
        new(LaunchSection, "WINMAC_APPLE78", "M1 and M2 profile",
            "Experimental, for M1 and M2 Macs: 720p output and no Retina drawing (on M2 also a fence that keeps indirect compute in order). A Resolution or Retina drawing set here wins over it. Other Macs ignore it.",
            ["on"], false, Named(("on", "1")), DisplayGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_METAL_HUD_SCALE", "Counter size",
            "How big the frame-rate counter at the top is drawn, 1 to 6.",
            ["1", "2", "3", "4", "5", "6"], false, null, CounterGroup, DefaultLabel: "Default", Advanced: true),
        new(LaunchSection, "WINMAC_SETTINGS_MENU", "In-game settings menu (F10)",
            "on (the default): F10, fn+F10 or View + Menu on a pad opens WinMac's settings over the game. off hides it.",
            ["on", "off"], false, OnOff, CounterGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_FIDELITYFX_METALFX", "Upscaler",
            "What scales the picture up to the output size. FSR 4 Lite is WinMac's default on every Mac once FSR 4 is installed (the Install FSR 4 button), else MetalFX temporal, sharp and fast. FSR 4 keeps thin things such as overhead wires steady in motion and needs 1920x1080 output; on M1 to M4 it costs more GPU time than on M5, so choose MetalFX temporal there if the frame rate matters more. The full models cost more than Lite; the reduced-grid ones cost less and lose some detail, and need FSR 4 installed again (Reinstall FSR 4) if it was installed before WinMac 0.1.8. Picking here clears the upscaler chosen in the F10 menu, which would win over it.",
            [.. UpscalerChoices.Keys], false, UpscalerChoices, UpscalerGroup, UpscalerAlso, DefaultLabel: "FSR 4 Lite / MetalFX (default)"),
        new(LaunchSection, "WINMAC_METALFX_FG", "Frame generation",
            "Adds generated frames between drawn ones for smoother motion. AMD Redstone uses AMD's network (on the Neural Engine from M3 on with native ARM64 Wine; set up via tools/macos/redstone/install.sh). MetalFX steps in where Redstone cannot run. Picking here clears the F10 menu's choice.",
            [.. FrameGenChoices.Keys], false, FrameGenChoices, UpscalerGroup, FrameGenAlso, DefaultLabel: "MetalFX / Redstone"),
        new(LaunchSection, "WINMAC_METALFX_FG_TARGET", "Steady frame rate",
            "Holds generated frames evenly at 60, 80 or 120 FPS while the game's own rate varies. Works with MetalFX and AMD Redstone; decides in place of the multiplier.",
            ["off", "60", "80", "120"], false, Named(("off", "0"), ("60", "60"), ("80", "80"), ("120", "120")), UpscalerGroup, DefaultLabel: "Off (default)"),
        new(LaunchSection, "WINMAC_METALFX_FG_FACTOR", "Generated frames multiplier",
            "How many frames are shown per drawn frame (2x default; 3x and 4x are experimental for 120 Hz displays).",
            ["2x", "3x", "4x"], false, Named(("2x", "2"), ("3x", "3"), ("4x", "4")), UpscalerGroup, DefaultLabel: "2× (default)", Advanced: true),
        new(LaunchSection, "WINMAC_REDSTONE_NEURAL", "Redstone on Neural Engine",
            "Runs AMD Redstone's networks on the Apple Neural Engine so the GPU has less work. On automatically from M3 on once built; off keeps Redstone on the GPU.",
            ["on", "off"], false, OnOff, UpscalerGroup, DefaultLabel: "Automatic (default)", Advanced: true),
        new(LaunchSection, "WINMAC_CROWD_DENSITY", "Crowd density",
            "How many people are about, as a part of the title's own crowd. WinMac's default is 50 %; 100 % is the title's own. Lower is lighter on the CPU.",
            [.. Density.Keys], false, Density, WorldGroup, DefaultLabel: "50% (default)"),
        new(LaunchSection, "WINMAC_TRAFFIC_DENSITY", "Traffic density",
            "The same for vehicles, on the road and parked. WinMac's default is 50 %; 100 % is the title's own.",
            [.. Density.Keys], false, Density, WorldGroup, DefaultLabel: "50% (default)"),
        new(LaunchSection, "WINMAC_DRAW_SCALE", "Draw distance",
            "How far the world's detail is drawn, as a part of the title's own. WinMac's default is 70 %; 100 % leaves it alone. Lower is lighter, and far things appear later.",
            [.. Distance.Keys], false, Distance, WorldGroup, DefaultLabel: "70% (default)"),
        new(LaunchSection, "WINMAC_METAL_INIT_PROBE_RAYS", "Reflection speckle fix",
            "on: clears stale ray directions, so reflections show no colored flashes with stand-in lighting. Off by default.",
            ["on", "off"], false, OnOff, FixesGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_WAIT_FOR_CULL", "Scenery flicker fix",
            "on: waits for the GPU before culling distant scenery. Can stop trees and buildings blinking out for a frame, but may lower the frame rate. Off by default.",
            ["on", "off"], false, OnOff, FixesGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_MTL4_ALIAS_BEFORE", "M3/M4 distant tree flicker fix",
            "encoder: lighter Metal 4 barrier for blinking far trees on M3 and M4 Macs (use encoder on M4; 1 can cause GPU errors). Off by default.",
            ["encoder", "on", "off"], false, Named(("encoder", "encoder"), ("on", "1"), ("off", "0")), FixesGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DRAIN_GPU", "GPU-only culling sync",
            "shared: orders Metal 4 culling commits on the GPU with a shared event instead of waiting on the CPU. Metal 4 only; off by default.",
            ["shared", "on", "off"], false, Named(("shared", "shared"), ("on", "1"), ("off", "0")), FixesGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_APP", "Game as its own app",
            "macOS turns Game Mode on for the game in full screen, and screen recording can select it by name. On native ARM64 Wine this needs a loader such as CrossOver Preview's.",
            ["on", "off"], false, OnOff, SystemGeneralGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_METAL_QUIT_KEY", "Command-Q quits at once",
            "Ends the game immediately when you press Command-Q, like Force Quit. Unsaved progress is lost.",
            ["on", "off"], false, OnOff, SystemGeneralGroup, DefaultLabel: "Off (default)"),
        new(LaunchSection, "WINMAC_PREWARM", "Shader preparation",
            "automatic (the default) translates the shader pack before the game starts when it changed, and skips it after a finished pass. rescan before launch checks the pack again. all pipelines before launch also builds every graphics and compute pipeline first: a long start, less stutter. prepare only prepares the shaders and exits without starting the game. off skips preparation and uses what is already in the cache.",
            ["automatic", "rescan before launch", "all pipelines before launch", "prepare only", "off"], false,
            Named(("automatic", "auto"), ("rescan before launch", "1"), ("all pipelines before launch", "full"), ("prepare only", "only"), ("off", "0")), StartupGroup, DefaultLabel: "Automatic (default)", Advanced: true),
        new(LaunchSection, "WINMAC_PREWARM_JOBS", "Preparation workers",
            "How many shaders are prepared at once (WinMac's default is 4). More is faster on Macs with more cores and memory.",
            ["2", "4", "6", "8"], false, null, StartupGroup, DefaultLabel: "4 (default)", Advanced: true),
        new(LaunchSection, "WINMAC_SKIP_MOVIES", "Intro movies",
            "skip tells the game its intro movies are not there, so it goes straight on. If a start hangs at a black screen with it on, set it back to default.",
            ["skip"], false, Named(("skip", "all")), StartupGroup, DefaultLabel: "Play (default)"),
        new(LaunchSection, "WINMAC_KEYS", "Press Enter on start-up",
            "on (the default): the launcher presses Enter 20, 30 and 40 seconds in, so the game passes its first screens by itself. off leaves them to you.",
            ["off"], false, Named(("off", "")), StartupGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_PROMPTS", "Play with",
            "What you play with. keyboard and mouse: the game sees no controller and shows your keys in its prompts. A controller: pair it with macOS first; the game shows its buttons (Xbox, DualSense / PlayStation or Nintendo) and the keyboard and mouse keep working. whatever I used last: the prompts follow the last device used (with a DualSense on native input, the DualSense tab). The xbox control layout always shows Xbox buttons.",
            [.. PlayWith.Keys], false, PlayWith, ControlsGroup, PlayWithPads, DefaultLabel: "Automatic (default)"),
        new(LaunchSection, "WINMAC_ONE_PAD", "Combine keyboard and controllers",
            "on (the default): the keyboard, mouse and every controller act as one player. off: each controller is a player of its own.",
            ["on", "off"], false, OnOff, ControlsGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_KEYMAP", "Control layout",
            "pc (the default): the PC layout with mouse look. playstation: PC keys with Cross, Circle, Square and Triangle prompts. legacy: the older keyboard table. xbox: the layout from before WinMac's PR #21, with Xbox prompts, stick-based mouse look and F8 to release the mouse.",
            ["pc", "playstation", "legacy", "xbox"], false, null, ControlsGroup, DefaultLabel: "PC (default)"),
        new(LaunchSection, "WINMAC_NATIVE_ANY_PAD", "Other controllers natively",
            "With native DualSense input on, also reads a DualShock 4 or another controller that macOS pairs but the game does not see.",
            ["on", "off"], false, OnOff, ControlsGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_MOUSE_PAD", "Mouse look",
            "on (the default): moving the mouse turns the camera. Click the game window to capture the mouse; F6 or Option+Esc releases it.",
            ["on", "off"], false, OnOff, MouseGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_MOUSE_DEADZONE", "Mouse dead zone",
            "Small mouse movements below this are ignored.",
            ["0", "0.05", "0.1", "0.15", "0.2", "0.25", "0.3"], false, null, MouseGroup, DefaultLabel: "Default", Advanced: true),
        new(LaunchSection, "WINMAC_STICK_DEADZONE", "Stick dead zone",
            "A controller stick's movement below this is ignored (0.15 by default). Raise it if the camera or character drifts.",
            ["0", "0.05", "0.1", "0.15", "0.2", "0.25", "0.3"], false, null, MouseGroup, DefaultLabel: "0.15 (default)", Advanced: true),
        new(LaunchSection, "WINMAC_STEER_RAMP", "Gradual steering",
            "on (the default): A and D steer to full lock in about a tenth of a second, so cars do not jerk. off steers at once.",
            ["on", "off"], false, OnOff, MouseGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_PAD_RUMBLE", "Controller rumble (Wine)",
            "Vibration of Xbox and other controllers through Wine; off by default. A DualSense on native input vibrates through its own settings (the DualSense tab).",
            ["off", "on"], false, OnOff, ControlsGroup, DefaultLabel: "Off (default)", Advanced: true),
        // WinMac 0.1.8's native DualSense (tools/macos/launcher/Launch.swift, PadOptions): USB or Bluetooth with Metal.
        new(LaunchSection, "WINMAC_DUALSENSE", "Native DualSense input",
            "To play with a DualSense: connect it to the Mac (USB cable, or pair it in System Settings → Bluetooth) and set this to on. That is all: on also sets Play with to whatever I used last, so the game sees the controller. You get the DualSense's own vibration, adaptive triggers, light bar and touchpad. The other rows on this tab only work with this on. Off by default; applies on the next game start.",
            ["on", "off"], false, OnOff, PadRouteGroup, NativePad, DefaultLabel: "Off (default)"),
        new(LaunchSection, "WINMAC_DUALSENSE_FEEDBACK", "Native feedback",
            "on (the default): vibration, triggers and light. input only: buttons and sticks alone. The DualSense page of the F10 menu needs it.",
            ["on", "input only"], false, Named(("on", "1"), ("input only", "0")), PadRouteGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_TRACE", "Diagnostic trace",
            "on: writes controller activity summaries to the game log.",
            ["on", "off"], false, OnOff, PadRouteGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_NOTCH", "Adaptive triggers for driving",
            "on: R2 gets a stop at 70 % of its travel. Off by default. The other driving rows need it.",
            ["on", "off"], false, OnOff, PadDrivingGroup, DefaultLabel: "Off (default)"),
        new(LaunchSection, "WINMAC_DUALSENSE_BRAKE", "Brake resistance",
            "on: an L2 stop for the braking effects WinMac recognizes.",
            ["on", "off"], false, OnOff, PadDrivingGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_EFFECTS", "Game effects",
            "on: the game's own light bar colors, adaptive triggers and more brake detection.",
            ["on", "off"], false, OnOff, PadDrivingGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_EARLY_BRAKE", "Early braking",
            "on: readies L2 after acceleration and between quick brake taps, and retries short L2 pulls. Needs Brake resistance and Game effects.",
            ["on", "off"], false, OnOff, PadDrivingGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_MAP", "Map gestures",
            "on: map drag and pinch on the touchpad. A touchpad click always sends View.",
            ["on", "off"], false, OnOff, PadUsbGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_AUDIO_MODE", "USB haptics",
            "off, trace only or USB playback (the default with the USB audio observer on). One compatible wired DualSense; F10 shows what is available.",
            ["off", "trace only", "USB playback"], false, Named(("off", "0"), ("trace only", "1"), ("USB playback", "2")), PadUsbGroup, DefaultLabel: "USB playback (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_USB_DETAIL", "USB detail enhancement",
            "Boosts quiet wired effects: standard up to 2.5×, strong (the default) up to 6×. Both keep full-scale impacts.",
            ["standard", "strong", "off"], false, Named(("standard", "1"), ("strong", "2"), ("off", "0")), PadUsbGroup, DefaultLabel: "Strong (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_USB_VOLUME", "Temporary USB volume",
            "on: raises a silent controller to −12 dB for USB playback and restores the old level after. Keep headphones unplugged.",
            ["on", "off"], false, OnOff, PadUsbGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_DUALSENSE_SPEAKER", "USB speaker trial",
            "on: the wired speaker controls in F10, through WinMac's speaker bridge (setup builds it). Needs the USB audio observer and USB playback.",
            ["on", "off"], false, OnOff, PadSpeakerGroup, SpeakerBridge, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_SET", "Memory preset",
            "16 GB Mac: WinMac's set for Macs with 16 GB of memory (textures given up earlier, shader containers kept on disk). M4 Max Series X RT: tuned for Series X hardware ray tracing on Apple family 9 (M4 Max 36 GB).",
            ["16 GB Mac", "M4 Max Series X RT"], false, Named(("16 GB Mac", "16gb"), ("M4 Max Series X RT", "m4max-seriesx")), MemoryGroup, DefaultLabel: "Automatic"),
        new(LaunchSection, "WINMAC_METAL_TEX_MIP_DROP", "Texture levels to skip",
            "Leaves out the finest levels of large textures: saves memory, textures look softer. 0 is the default.",
            ["0", "1", "2", "3"], false, null, MemoryGroup, DefaultLabel: "0 (default)", Advanced: true),
        new(LaunchSection, "WINMAC_METAL_BUDGET_GB", "Metal budget (GB)",
            "Above this much GPU memory, WinMac gives empty heaps back at once. Lower helps a small Mac keep room for macOS.",
            [.. Enumerable.Range(4, 45).Select(n => n.ToString())], false, null, MemoryGroup, DefaultLabel: "Automatic", Advanced: true),
        new(LaunchSection, "WINMAC_METAL_GOVERNOR", "Release unused textures",
            "on: frees textures the game is not using when the GPU nears its memory limit.",
            ["on", "off"], false, OnOff, MemoryGroup, DefaultLabel: "Default", Advanced: true),
        new(LaunchSection, "WINMAC_METAL_NO_APP_NAP", "Prevent App Nap",
            "on (the default): macOS does not slow the game down when its window is in the background.",
            ["on", "off"], false, OnOff, MemoryGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_METAL_NO_CACHE", "Bypass shader cache",
            "on: builds every Metal pipeline again instead of reading the saved ones. Only for troubleshooting: starts get much slower.",
            ["on", "off"], false, OnOff, MemoryGroup, DefaultLabel: "Off (default)", Advanced: true),
        new(LaunchSection, "WINMAC_COMPUTE_PACK", "Bundled compute helpers",
            "With Compute rays: on (the default) uses WinMac's eight faster compute shaders for indirect lighting, clouds and more. off uses the game's own, translated.",
            ["on", "off"], false, OnOff, RaysGroup, DefaultLabel: "On (default)", Advanced: true),
        new(LaunchSection, "WINMAC_BVH_BRANCH", "Traversal mode",
            "With Compute rays: how rays walk the scene. standard (3) is the default, previous (2) the older box test, experimental (4) builds on 3.",
            ["previous", "standard", "experimental"], false, Named(("previous", "2"), ("standard", "3"), ("experimental", "4")), RaysGroup, DefaultLabel: "Standard (default)", Advanced: true),
        new(LaunchSection, "RAYS_PLUS", "Load all replacements",
            "With Hybrid rays: on loads every bundled tracing replacement as well. Hardware rays always loads them.",
            ["on", "off"], false, OnOff, RaysGroup, DefaultLabel: "Off (default)", Advanced: true),
    ];

    /// <summary>WinMac 16 GB's: the same three through its own variables, plus the rest its README documents.</summary>
    private static readonly GameSettingEntry[] WinMac16GbLaunch =
    [
        new(LaunchSection, "WINMAC_OUTPUT_SIZE", "Resolution",
            ResolutionHint + " Also sets the smaller UI memory pool that goes with it. Needs a graphics preset.",
            ["1280x720", "1664x936", "1920x1080"], false),
        new(LaunchSection, "WINMAC_FRAME_HZ", "Frame-rate cap", FrameRateHint, ["30", "40", "60"], false),
        new(LaunchSection, "WINMAC_RENDER_SCALE", "Upscaler mode",
            "The 3D picture's size as a part of the output size, which MetalFX scales up: quality 0.67, balanced 0.58, performance 0.5, ultra performance 0.33 a side.",
            ["quality", "balanced", "performance", "ultra performance"], false, UpscalerModeScale),
        new(LaunchSection, "WINMAC_GRAPHICS_PRESET", "Graphics preset",
            "cap: 30 FPS and no motion blur. shadows: cap plus smaller shadows. low: shadows plus lower lighting, reflections, water and detail. ultralow: low plus shorter grass and detail distance. inspect: only logs the title's defaults.",
            ["inspect", "cap", "shadows", "low", "ultralow"], false),
        new(LaunchSection, "WINMAC_SKIP_PROBE_RESOLVE", "Skip probe resolve",
            "1 skips one ambient lighting pass (the screen probes' temporal resolve) for speed.",
            ["0", "1"], false),
    ];

    /// <summary>A one-click set of launch variables (empty <see cref="Values"/>: reset them all to default).</summary>
    public sealed record QuickSet(string Name, string Hint, IReadOnlyDictionary<string, string?> Values);

    /// <summary>WinMac's quick sets, from its README's "Which to choose": the variables each sets (null: default).</summary>
    private static readonly QuickSet[] WinMacSets =
    [
        new("Fastest", "720p output, balanced render quality, MetalFX, fewer people and cars, shorter draw distance. For any Mac, and the first choice on 16 GB.",
            new Dictionary<string, string?>
            {
                ["WINMAC_OUTPUT"] = "1280x720", ["WINMAC_UPSCALER_MODE"] = "balanced", ["WINMAC_FIDELITYFX_METALFX"] = "temporal",
                ["WINMAC_FSR4"] = null, ["WINMAC_FSR4_MODE"] = null,
                ["WINMAC_CROWD_DENSITY"] = "0.3", ["WINMAC_TRAFFIC_DENSITY"] = "0.3", ["WINMAC_DRAW_SCALE"] = "0.5",
            }),
        new("Balanced", "WinMac's own defaults: the game's 1080p output at balanced render quality (58 %) with FSR 4 Lite where it is installed, else MetalFX.",
            new Dictionary<string, string?>
            {
                ["WINMAC_OUTPUT"] = null, ["WINMAC_UPSCALER_MODE"] = null, ["WINMAC_FIDELITYFX_METALFX"] = null,
                ["WINMAC_FSR4"] = null, ["WINMAC_FSR4_MODE"] = null,
                ["WINMAC_CROWD_DENSITY"] = null, ["WINMAC_TRAFFIC_DENSITY"] = null, ["WINMAC_DRAW_SCALE"] = null,
            }),
        new("Best picture", "1080p at the game's own render size (quality), FSR 4 Lite where it is installed, the game's own crowds, traffic and draw distance. Needs a fast Mac (M3 Pro or newer, 24 GB or more).",
            new Dictionary<string, string?>
            {
                ["WINMAC_OUTPUT"] = "1920x1080", ["WINMAC_UPSCALER_MODE"] = "quality", ["WINMAC_FIDELITYFX_METALFX"] = "temporal",
                ["WINMAC_FSR4"] = "412", ["WINMAC_FSR4_MODE"] = "lite",
                ["WINMAC_CROWD_DENSITY"] = "1", ["WINMAC_TRAFFIC_DENSITY"] = "1", ["WINMAC_DRAW_SCALE"] = "1",
            }),
        new("Reset all", "Every option on this page back to default: WinMac's own choices and the launcher's recommended settings.",
            new Dictionary<string, string?>()),
    ];

    /// <summary>WinMac.app's default upscaler since 0.1.8: FSR 4 Lite on every Mac where its bridge is installed
    /// (the runner's tool), when no upscaler is chosen. repro-native.sh itself turns FSR 4 on only when asked.</summary>
    public static void DefaultUpscaler(RunnerProfile p, string sourceDir, string? toolDone, IDictionary<string, string> env, Action<string> log)
    {
        if (!p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase) || env.ContainsKey("WINMAC_FIDELITYFX_METALFX")
            || env.ContainsKey("WINMAC_FSR4") || string.IsNullOrEmpty(toolDone) || !File.Exists(Path.Combine(sourceDir, toolDone)))
            return;
        env["WINMAC_FIDELITYFX_METALFX"] = "temporal";
        env["WINMAC_FSR4"] = "412";
        env["WINMAC_FSR4_MODE"] = "lite";
        log("Upscaler: FSR 4 Lite (WinMac's default where FSR 4 is installed)");
    }

    /// <summary>True for a runner whose launcher takes WINMAC_PREWARM=recent (WinMac).</summary>
    public static bool PreparesRecentPipelines(RunnerProfile p) => p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase);

    /// <summary>The runner's quick sets; empty for a runner without them.</summary>
    public static IReadOnlyList<QuickSet> QuickSets(RunnerProfile p) =>
        p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase) ? WinMacSets : [];

    /// <summary>Human-readable default label shown as the first dropdown item instead of bare "default".</summary>
    public static string EffectiveDefaultLabel(GameSettingEntry e) =>
        !string.IsNullOrWhiteSpace(e.DefaultLabel) ? e.DefaultLabel : "Default";

    /// <summary>Concise one-line gist shown under an option's name in the main list.</summary>
    public static string EffectiveShortHint(GameSettingEntry e)
    {
        if (!string.IsNullOrWhiteSpace(e.ShortHint)) return e.ShortHint;
        var hint = e.Hint.Trim();
        if (hint.Length == 0) return "";
        var dot = hint.IndexOf(". ", StringComparison.Ordinal);
        return dot > 0 ? hint[..(dot + 1)] : hint;
    }

    /// <summary>Recommended WinMac goal name for a Mac with <paramref name="physicalBytes"/> of unified memory.</summary>
    public static string RecommendedGoalName(long physicalBytes)
    {
        var gb = physicalBytes / (1024L * 1024 * 1024);
        if (gb <= 18) return "Fastest";
        if (gb <= 36) return "Balanced";
        return "Best picture";
    }

    /// <summary>Minimum recommended RAM in GB for a named goal (0 = any Mac).</summary>
    public static int GoalMinMemoryGb(string goalName) =>
        goalName.Equals("Best picture", StringComparison.OrdinalIgnoreCase) ? 24 : 0;

    /// <summary>The non-Reset goal whose launch variables all match the current environment, or null if customized.</summary>
    public static string? MatchingGoalName(RunnerProfile p, Func<string, string?> env)
    {
        foreach (var set in QuickSets(p))
        {
            if (set.Values.Count == 0) continue;
            var match = true;
            foreach (var (k, expected) in set.Values)
            {
                var actual = env(k);
                var actualEmpty = string.IsNullOrWhiteSpace(actual);
                if (expected == null) { if (!actualEmpty) { match = false; break; } }
                else if (!string.Equals(actual?.Trim(), expected, StringComparison.OrdinalIgnoreCase)) { match = false; break; }
            }
            if (match) return set.Name;
        }
        return null;
    }

    /// <summary>Computed dimensions for the visual FramePath resolution card.</summary>
    public sealed record FramePathInfo(int DrawnW, int DrawnH, int OutputW, int OutputH, int ScreenW, int ScreenH, double Megapixels);

    /// <summary>Computes drawn, upscaled output, and display sizes (snapping drawn dimensions to a 16-pixel grid).</summary>
    public static FramePathInfo ComputeFramePath(string? output, string? upscalerMode, int screenW, int screenH)
    {
        var outW = 1920;
        var outH = 1080;
        if (!string.IsNullOrWhiteSpace(output))
        {
            var parts = output.Trim().Split('x', 'X');
            if (parts.Length == 2 && int.TryParse(parts[0], out var w) && int.TryParse(parts[1], out var h) && w > 0 && h > 0)
            {
                outW = w;
                outH = h;
            }
        }
        var scale = 0.58;
        var mode = (upscalerMode ?? "").Trim().ToLowerInvariant();
        if (mode == "quality") scale = 2.0 / 3.0;
        else if (mode == "performance") scale = 0.5;
        else if (mode == "ultra performance") scale = 1.0 / 3.0;
        else if (mode.EndsWith('%') && double.TryParse(mode[..^1], System.Globalization.CultureInfo.InvariantCulture, out var pct) && pct > 0 && pct <= 100)
            scale = pct / 100.0;
        else if (double.TryParse(mode, System.Globalization.CultureInfo.InvariantCulture, out var num) && num > 0 && num <= 1.0)
            scale = num;

        var drawnW = Math.Max(16, (int)Math.Round(outW * scale / 16.0) * 16);
        var drawnH = Math.Max(16, (int)Math.Round(outH * scale / 16.0) * 16);
        var sw = screenW > 0 ? screenW : 2560;
        var sh = screenH > 0 ? screenH : 1600;
        var mp = drawnW * (double)drawnH / 1_000_000.0;
        return new FramePathInfo(drawnW, drawnH, outW, outH, sw, sh, mp);
    }

    /// <summary>An in-game F10 setting in settings.ini that overrides a launcher-controlled option.</summary>
    public sealed record F10Override(string IniKey, string Label, string IniValue, string LauncherValue);

    /// <summary>Detects settings.ini values that override launcher-controlled options (e.g. WinMac upscaler).</summary>
    public static IReadOnlyList<F10Override> DetectF10Overrides(RunnerProfile p, Func<string, string?> env,
        IReadOnlyDictionary<string, string> iniValues, bool fsrInstalled)
    {
        var list = new List<F10Override>();
        if (!p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase)) return list;
        if (iniValues.TryGetValue("upscaler", out var iniUpscaler)
            && !string.IsNullOrWhiteSpace(iniUpscaler)
            && !iniUpscaler.Trim().Equals("default", StringComparison.OrdinalIgnoreCase))
        {
            var entry = WinMacLaunch.First(e => e.Key == "WINMAC_FIDELITYFX_METALFX");
            var explicitChoice = CurrentChoice(entry, env);
            if (!explicitChoice.Equals("default", StringComparison.OrdinalIgnoreCase))
                list.Add(new F10Override("upscaler", entry.Label, iniUpscaler.Trim(), explicitChoice));
            else if (fsrInstalled)
                list.Add(new F10Override("upscaler", entry.Label, iniUpscaler.Trim(), "FSR 4 Lite"));
        }
        return list;
    }

    /// <summary>The runner's options that are launch variables, shown with its game settings; empty for most runners.</summary>
    public static IReadOnlyList<GameSettingEntry> LaunchVariables(RunnerProfile p) =>
        p.Id.Equals("winmac-16gb", StringComparison.OrdinalIgnoreCase) ? WinMac16GbLaunch
        : p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase) ? WinMacLaunch
        : MacVodkaOptions.AppliesTo(p) ? MacVodkaOptions.Entries
        : [];

    /// <summary>The variable's value for a choice shown in a launch tile.</summary>
    public static string LaunchValue(GameSettingEntry e, string choice) =>
        e.Values is { } named && named.TryGetValue(choice, out var value) ? value : choice;

    /// <summary>The other variables a launch tile's choice sets (null: removed); "default" removes them all.</summary>
    public static IReadOnlyDictionary<string, string?> LinkedValues(GameSettingEntry e, string choice)
    {
        if (e.Also is not { } also) return new Dictionary<string, string?>();
        if (also.TryGetValue(choice, out var set)) return set;
        return also.Values.SelectMany(v => v.Keys).Distinct().ToDictionary(k => k, _ => (string?)null);
    }

    /// <summary>The choice a launch tile shows: the one whose value and linked variables all match what is set now
    /// (several choices can share a value, as the FSR 4 models do), else the value's own choice; "default" when unset.</summary>
    public static string CurrentChoice(GameSettingEntry e, Func<string, string?> get)
    {
        if (get(e.Key) is not { } value) return "default";
        if (e.Also is { } also)
            foreach (var choice in e.Choices)
                if (LaunchValue(e, choice) == value && also.TryGetValue(choice, out var set)
                    && set.Where(kv => !kv.Key.StartsWith(IniPrefix, StringComparison.Ordinal)).All(kv => get(kv.Key) == kv.Value))
                    return choice;
        return LaunchChoice(e, value);
    }

    /// <summary>WinMac's launch variables that its F10 menu now has an option for (settings.ini): the menu's choice
    /// wins over the variable, so the launcher shows only the option and moves a variable set earlier into it.</summary>
    private static readonly Dictionary<string, string> WinMacDuplicates = new(StringComparer.Ordinal)
    {
        ["WINMAC_FRAME_HZ"] = "frame_rate", ["WINMAC_DEPTH_OF_FIELD"] = "depth_of_field", ["WINMAC_DARK_EDGES"] = "dark_edges",
        ["WINMAC_VIGNETTE"] = "vignette", ["WINMAC_HEAT_HAZE"] = "heat_haze", ["WINMAC_MOUSE_SENS"] = "mouse_speed",
        ["WINMAC_DUALSENSE_GRIP"] = "dualsense_grip", ["WINMAC_DUALSENSE_BOOST"] = "dualsense_boost",
        ["WINMAC_DUALSENSE_PULSES"] = "dualsense_pulses", ["WINMAC_DUALSENSE_SPLIT"] = "dualsense_split",
        ["WINMAC_DUALSENSE_TRIGGER"] = "dualsense_trigger", ["WINMAC_DUALSENSE_SPEED_LIMITER"] = "dualsense_speed_limiter",
        ["WINMAC_DUALSENSE_RESISTANCE"] = "dualsense_resistance", ["WINMAC_DUALSENSE_ADAPTIVE"] = "dualsense_adaptive",
        ["WINMAC_DUALSENSE_TOUCHPAD"] = "dualsense_touchpad", ["WINMAC_DUALSENSE_LIGHT_MODE"] = "dualsense_light",
        ["WINMAC_DUALSENSE_GAIN"] = "dualsense_gain", ["WINMAC_DUALSENSE_CONTROLLER_SPEAKER"] = "dualsense_controller_speaker",
        ["WINMAC_DUALSENSE_SCANNER"] = "dualsense_scanner", ["WINMAC_DUALSENSE_SPEAKER_LEVEL"] = "dualsense_speaker_level",
    };

    /// <summary>A launch variable to take away (<see cref="EnvKey"/>) and, when <see cref="IniKey"/> is set, the
    /// settings.ini option to write in its place.</summary>
    public sealed record Migration(string EnvKey, string? IniKey, string? IniValue);

    /// <summary>
    /// What to do with WinMac's launch variables that the F10 menu has an option for. A variable whose option is
    /// still "default" moves into it when its value is one of the option's choices (1.5 is 1.5x, 20 is 20%, 0 and 1
    /// are off and on); one whose option has a choice of its own only goes, since the menu wins over it anyway. A
    /// value no choice matches stays a launch variable (Advanced shows it).
    /// </summary>
    public static IReadOnlyList<Migration> DuplicateMigrations(RunnerProfile p, Func<string, string?> env,
        IReadOnlyList<GameSettingEntry> described, IReadOnlyDictionary<string, string> values)
    {
        var list = new List<Migration>();
        if (!p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase)) return list;
        foreach (var (envKey, iniKey) in WinMacDuplicates)
        {
            if (env(envKey)?.Trim() is not { Length: > 0 } value) continue;
            if (described.FirstOrDefault(e => e.Key == iniKey) is not { } option) continue;   // an older WinMac: keep it
            var current = values.TryGetValue(iniKey, out var v) ? v.Trim() : "default";
            if (!current.Equals("default", StringComparison.OrdinalIgnoreCase)) { list.Add(new(envKey, null, null)); continue; }
            var named = value switch { "0" => "off", "1" => "on", _ => value };
            var match = new[] { value, value + "x", value + "%", named }
                .Select(c => option.Choices.FirstOrDefault(o => o.Equals(c, StringComparison.OrdinalIgnoreCase)))
                .FirstOrDefault(c => c != null && !c.Equals("default", StringComparison.OrdinalIgnoreCase));
            if (match != null) list.Add(new(envKey, iniKey, match));
        }
        return list;
    }

    /// <summary>settings.ini options the launcher does not show for a runner because a launch tile covers them.</summary>
    public static IReadOnlySet<string> HiddenIniKeys(RunnerProfile p) =>
        p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase) ? new HashSet<string> { "upscaler" } : new HashSet<string>();

    /// <summary>The choice a launch tile shows for the variable's value (the value itself when no choice has it).</summary>
    public static string LaunchChoice(GameSettingEntry e, string value) =>
        e.Values?.FirstOrDefault(m => m.Value == value.Trim()).Key ?? value;

    /// <summary>The runner's data folder name under AppData/Local, or null when it has no F10 menu.</summary>
    private static string? DataName(RunnerProfile p) =>
        p.Id.StartsWith("winmac", StringComparison.OrdinalIgnoreCase) ? "winmac"
        : p.Id.Equals("vodka-macos", StringComparison.OrdinalIgnoreCase) ? "vodka-macos"
        : null;

    /// <summary>Whether the launcher also shows the options the title reads but nobody has checked on a Mac (the
    /// file's [untested] section: textures, shadows, water...). Vodka macOS does: its F10 menu has them all.</summary>
    public static bool ShowsUntested(RunnerProfile p) => DataName(p) == "vodka-macos";

    /// <summary>The options the launcher shows for this runner; empty for a runner without the menu.</summary>
    public static IReadOnlyList<GameSetting> For(RunnerProfile p) => DataName(p) switch
    {
        "winmac" => WinMac,
        "macbox" => MacBox,
        "vodka-macos" => VodkaMacos,
        _ => [],
    };

    private static string VodkaMacosHome() =>
        Environment.GetEnvironmentVariable("LARP_MACOS_HOME") is { Length: > 0 } home
            ? home
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache", "vodka-macos");

    /// <summary>The runner's settings.ini: the one that exists, else where the runner will write it.</summary>
    public static string? FilePath(RunnerProfile p, MacRunnerExtras extras)
    {
        if (DataName(p) == "vodka-macos")   // its LARP_DATA_DIR: $LARP_MACOS_HOME/data, ~/.cache/vodka-macos by default
            return Path.Combine(VodkaMacosHome(), "data", TitleId, "settings.ini");
        if (DataName(p) is not { } name || extras.WinePrefix == "") return null;
        var prefix = Path.IsPathRooted(extras.WinePrefix)
            ? extras.WinePrefix
            : Path.Combine(RunnerService.SourceDir(p), extras.WinePrefix);
        if (name == "winmac")   // the data folder holds TITLE_ID/settings.ini; it may be WinMac's shared saves folder
        {
            var shared = MacVictoryFolders.DataFolder(RunnerService.SourceDir(p), prefix, p.Id)!;
            if (!shared.StartsWith(prefix, StringComparison.Ordinal)) return Path.Combine(shared, TitleId, "settings.ini");
        }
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

    /// <summary>Every option the file describes, in file order. A key without its two comment lines (a label line
    /// and a "Values:" line) is left out; an empty list when there is no file.</summary>
    public static IReadOnlyList<GameSettingEntry> ReadDescribed(string path)
    {
        var entries = new List<GameSettingEntry>();
        if (!File.Exists(path)) return entries;
        var section = "";
        var notes = new List<string>();
        foreach (var raw in File.ReadAllLines(path))
        {
            var t = raw.Trim();
            if (t.Length == 0) { notes.Clear(); continue; }
            if (t[0] == '[') { section = t.Trim('[', ']').Trim().ToLowerInvariant(); notes.Clear(); continue; }
            if (t[0] is ';' or '#') { notes.Add(t.TrimStart(';', '#').Trim()); continue; }
            if (Entry(raw) is { } e && Describe(section, e.Key, notes) is { } entry) entries.Add(entry);
            notes.Clear();
        }
        return entries;
    }

    /// <summary>"Label. Description." then "Values: default, a, b. Takes effect at once ..." as an entry.</summary>
    internal static GameSettingEntry? Describe(string section, string key, IReadOnlyList<string> notes)
    {
        var at = notes.ToList().FindIndex(n => n.StartsWith("Values:", StringComparison.Ordinal));
        if (at < 1) return null;
        var text = string.Join(" ", notes.Take(at));
        var dot = text.IndexOf(". ", StringComparison.Ordinal);
        var label = (dot < 0 ? text : text[..dot]).TrimEnd('.');
        var description = dot < 0 ? "" : text[(dot + 2)..];
        var valuesLine = string.Join(" ", notes.Skip(at))["Values:".Length..].Trim();
        var end = valuesLine.IndexOf(". ", StringComparison.Ordinal);
        var list = (end < 0 ? valuesLine : valuesLine[..end]).TrimEnd('.');
        var effect = end < 0 ? "" : valuesLine[(end + 2)..];
        var choices = new List<string>();
        foreach (var item in list.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (item.Equals("default", StringComparison.OrdinalIgnoreCase)) continue;
            var range = item.Split(" to ");
            if (range.Length == 2 && int.TryParse(range[0], out var from) && int.TryParse(range[1], out var to)
                && to >= from && to - from <= 100)
                for (var n = from; n <= to; n++) choices.Add(n.ToString(System.Globalization.CultureInfo.InvariantCulture));
            else
                choices.Add(item);
        }
        if (label.Length == 0 || choices.Count == 0) return null;
        var hint = string.Join(" ", new[] { description, effect }.Where(x => x.Length > 0));
        return new GameSettingEntry(section, key, label, hint, choices,
            effect.StartsWith("Takes effect at once", StringComparison.OrdinalIgnoreCase),
            Advanced: IsAdvancedIniKey(key));
    }

    /// <summary>Technical settings.ini keys tucked under "Show advanced options" so everyday players see a clean list.</summary>
    public static bool IsAdvancedIniKey(string key) => key.ToLowerInvariant() is
        "present_filter" or "frame_generation_cleanup" or "sharpen_intensity" or "taa" or "scaling_mode"
        or "aim_vignette" or "dualsense_pulses" or "dualsense_split" or "dualsense_boost" or "dualsense_gain"
        or "dualsense_scanner" or "dualsense_speaker_level" or "dualsense_speed_limiter" or "dualsense_adaptive";

    /// <summary>The launcher's tab and section of an option, like the Windows launcher's runner settings:
    /// what was read in the title's code by kind, the untested rest by what it touches.</summary>
    public static (string Tab, string Section) Place(GameSettingEntry e)
    {
        var k = e.Key.ToLowerInvariant();
        if (e.Section == LaunchSection)
            return e.Group.Split('/', 2) is [var tab, var section] ? (tab, section) : ("Picture", LaunchVariablesSection);
        if (e.Section == "controls") return ("Controls", "Keyboard, mouse and trackpad");
        if (e.Section == "dualsense") return ("DualSense", "Controller");
        if (e.Section != "untested")
        {
            if (k is "vignette" or "dark_edges" or "depth_of_field" or "heat_haze" or "aim_vignette") return ("Picture", "Screen effects");
            if (k.StartsWith("first_person", StringComparison.Ordinal)) return ("Picture", "Camera");
            if (k is "frame_rate" or "frame_counter") return ("Picture", "Frames");
            if (k.Contains("frame_generation") || k.StartsWith("motion_blur", StringComparison.Ordinal)) return ("Picture", "Frames");
            if (k.Contains("upscal") || k is "scaling_mode" or "taa" or "present_filter" or "sharpen_intensity") return ("Picture", "Upscaling");
            return ("Picture", "Output");
        }
        if (k.StartsWith("rt_", StringComparison.Ordinal) || k.Contains("shadow") || k == "bvh_quality")
            return ("Ray tracing and shadows", Untested);
        if (k.StartsWith("tex", StringComparison.Ordinal) || k.Contains("texture") || k.Contains("lod") || k.Contains("mip")
            || k.Contains("cull") || k.Contains("decoration") || k.Contains("tree") || k.Contains("imposter")
            || k.Contains("vehicle") || k.Contains("hair") || k.Contains("fur") || k.Contains("tessellation")
            || k is "pom_quality" or "damage_models_enabled")
            return ("Textures and detail", Untested);
        if (k.StartsWith("water", StringComparison.Ordinal) || k.StartsWith("volumetrics", StringComparison.Ordinal))
            return ("Water and volumetrics", Untested);
        return ("Lighting and effects", Untested);
    }

    // ---- The larp family's layout: the Windows launcher's tabs for LarpCity runners (Controls/LarpCitySettingsTabs.cs) ----

    private static readonly (string Tab, string Section, string Keys)[] LarpLayout =
    [
        ("Display", "Output", "monitor console display_mode resolution frame_rate sync_interval stretch"),
        ("Display", "Picture", "gamma exposure"),
        ("Display", "HDR10", "hdr"),
        ("Display", "Language", "language"),
        ("Display", "Menu", "style see text"),
        ("Display", "Other", ""),
        ("Controls", "Mouse", "enabled sensitivity mouse_sensitivity ads_sensitivity invert_y wheel_invert lmb_melee stick_drag_range walk_scale"),
        ("Controls", "Camera", "first_person vehicle_auto_center"),
        ("Controls", "Vehicle", "keyboard_driving flight_mouse"),
        ("Controls", "Controller", "controls prompts ds_triggers ds_trigger_strength ds_lightbar ds_haptics haptics_gain"),
        ("HUD and stats", "On-screen indicators", "advisor"),
        ("HUD and stats", "Performance panels", "perf_overlay panel_corner panel_scale panel_opacity panel_color"),
        ("HUD and stats", "Small panel", "panel_small_detail"),
        ("Memory", "Memory budgets", "stream_budget card_budget shader_heap nvapi_cvv"),
        ("Memory", "Pipeline cache", ""),
        ("Upscaling", "Upscaler", "upscaler scaling_mode upscaler_mode upscaler_sharpening"),
        ("Upscaling", "Detail", "taa texture_detail"),
        ("Frames", "Frame generation", "frame_generation frame_generator fg_backend"),
        ("Frames", "Latency", "reflex"),
        ("Frames", "Motion blur", "motion_blur motion_blur_limit motion_blur_scale"),
        ("Quality", "", ""), ("Shadows", "", ""), ("Textures", "", ""), ("Water and volumetrics", "", ""),
    ];

    /// <summary>The tabs of the larp family (Vodka macOS), in the Windows launcher's order.</summary>
    public static readonly string[] LarpTabs = LarpLayout.Select(r => r.Tab).Distinct().ToArray();

    /// <summary>Where an option goes for a larp-family runner: the Windows launcher's tab and section.</summary>
    public static (string Tab, string Section) PlaceLarp(GameSettingEntry e)
    {
        var k = e.Key.ToLowerInvariant();
        if (e.Section == "untested")
        {
            if (k.Contains("shadow") || k.StartsWith("rt_", StringComparison.Ordinal) || k == "bvh_quality") return ("Shadows", Untested);
            if (k.StartsWith("water", StringComparison.Ordinal) || k.StartsWith("volumetrics", StringComparison.Ordinal))
                return ("Water and volumetrics", Untested);
            if (k.StartsWith("tex", StringComparison.Ordinal) || k.Contains("lod") || k.Contains("texture") || k.Contains("mip")
                || k.Contains("cull") || k.Contains("decoration") || k == "object_detail_distance")
                return ("Textures", Untested);
            return ("Quality", Untested);
        }
        if (e.Section == LaunchSection && e.Group.Split('/', 2) is [var launchTab, var launchSection]) return (launchTab, launchSection);
        if (e.Section == "layer") return ("Memory", "Pipeline cache");
        foreach (var (tab, section, keys) in LarpLayout)
            if (keys.Length > 0 && keys.Split(' ').Contains(k)) return (tab, section);
        return ("Display", "Other");
    }

    /// <summary>The placement and tab order for a runner: the larp family's, or the MacBox/WinMac one.</summary>
    public static Func<GameSettingEntry, (string Tab, string Section)> PlacerFor(RunnerProfile p) =>
        UsesLarpLayout(p) ? PlaceLarp : Place;

    public static IReadOnlyList<string> TabsFor(RunnerProfile p) => UsesLarpLayout(p) ? LarpTabs : Tabs;

    /// <summary>Vodka macOS is the larp family: its tabs follow the Windows launcher's LarpCity runner settings.</summary>
    public static bool UsesLarpLayout(RunnerProfile p) => DataName(p) == "vodka-macos";

    /// <summary>The section title of the options the runner has not checked.</summary>
    public const string Untested = "Untested: the title reads these, their effect on a Mac is not known yet";

    /// <summary>The section title of the launch variables.</summary>
    public const string LaunchVariablesSection =
        "Size and frame rate: launch variables, saved in this runner's launch options (over its recommended settings)";

    /// <summary>The tabs in the order they are shown.</summary>
    public static readonly string[] Tabs =
        ["Picture", "Controls", "DualSense", "World", "System", "Ray tracing and shadows", "Lighting and effects", "Textures and detail", "Water and volumetrics"];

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
