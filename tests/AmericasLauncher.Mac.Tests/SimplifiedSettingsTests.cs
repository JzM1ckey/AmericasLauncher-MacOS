// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher.Tests;

public class SimplifiedSettingsTests
{
    private static readonly RunnerProfile WinMacProfile = new() { Id = "winmac", Name = "WinMac" };
    private static readonly RunnerProfile VodkaProfile = new() { Id = "vodka-macos", Name = "Vodka macOS" };

    [Fact]
    public void WinMac_v0121_Options_Present_With_Exact_Values()
    {
        var entries = MacGameSettings.LaunchVariables(WinMacProfile);

        var console = entries.Single(e => e.Key == "WINMAC_CONSOLE");
        Assert.Equal("Series S (default)", MacGameSettings.EffectiveDefaultLabel(console));
        Assert.Contains("Series X", console.Choices);
        Assert.Contains("PS5 Pro look", console.Choices);
        Assert.Equal("series-x", MacGameSettings.LaunchValue(console, "PS5 Pro look"));
        Assert.Equal("1", MacGameSettings.LinkedValues(console, "PS5 Pro look")["WINMAC_PRO_LOOK"]);
        Assert.Null(MacGameSettings.LinkedValues(console, "Series X")["WINMAC_PRO_LOOK"]);

        // Round-trip CurrentChoice for PS5 Pro look vs Series X
        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["WINMAC_CONSOLE"] = "series-x",
            ["WINMAC_PRO_LOOK"] = "1"
        };
        Assert.Equal("PS5 Pro look", MacGameSettings.CurrentChoice(console, k => env.GetValueOrDefault(k)));
        env.Remove("WINMAC_PRO_LOOK");
        Assert.Equal("Series X", MacGameSettings.CurrentChoice(console, k => env.GetValueOrDefault(k)));

        var hdrWhite = entries.Single(e => e.Key == "WINMAC_HDR_SCENE_WHITE");
        Assert.Equal("150", MacGameSettings.LaunchValue(hdrWhite, "150 nits"));
        Assert.Equal("500", MacGameSettings.LaunchValue(hdrWhite, "500 nits"));
        Assert.Equal(8, hdrWhite.Choices.Count);

        var hdrShadows = entries.Single(e => e.Key == "WINMAC_HDR_SHADOWS");
        Assert.Equal("0", MacGameSettings.LaunchValue(hdrShadows, "As they are"));
        Assert.Equal("0.5", MacGameSettings.LaunchValue(hdrShadows, "A little brighter"));
        Assert.Equal("4", MacGameSettings.LaunchValue(hdrShadows, "Brightest"));
        Assert.Equal(7, hdrShadows.Choices.Count);

        Assert.Contains(entries, e => e.Key == "WINMAC_APP" && e.Advanced);
        Assert.Contains(entries, e => e.Key == "WINMAC_METAL_QUIT_KEY" && !e.Advanced);
        Assert.Contains(entries, e => e.Key == "WINMAC_NATIVE_ANY_PAD" && e.Advanced);

        var keymap = entries.Single(e => e.Key == "WINMAC_KEYMAP");
        Assert.Contains("playstation", keymap.Choices);

        var memSet = entries.Single(e => e.Key == "WINMAC_SET");
        Assert.Contains("M4 Max Series X RT", memSet.Choices);
        Assert.Equal("m4max-seriesx", MacGameSettings.LaunchValue(memSet, "M4 Max Series X RT"));
    }

    [Fact]
    public void EffectiveShortHint_Extracts_First_Sentence()
    {
        var entry = new GameSettingEntry("launch", "K", "Label",
            "First sentence explains the option. Second sentence has extra detail.", ["on", "off"], false);
        Assert.Equal("First sentence explains the option.", MacGameSettings.EffectiveShortHint(entry));

        var explicitShort = entry with { ShortHint = "Custom short." };
        Assert.Equal("Custom short.", MacGameSettings.EffectiveShortHint(explicitShort));
    }

    [Fact]
    public void RecommendedGoalName_And_MinMemory_Match_Mac_RAM()
    {
        const long gb = 1024L * 1024 * 1024;
        Assert.Equal("Fastest", MacGameSettings.RecommendedGoalName(16 * gb));
        Assert.Equal("Fastest", MacGameSettings.RecommendedGoalName(18 * gb));
        Assert.Equal("Balanced", MacGameSettings.RecommendedGoalName(24 * gb));
        Assert.Equal("Balanced", MacGameSettings.RecommendedGoalName(36 * gb));
        Assert.Equal("Best picture", MacGameSettings.RecommendedGoalName(48 * gb));
        Assert.Equal("Best picture", MacGameSettings.RecommendedGoalName(64 * gb));

        Assert.Equal(24, MacGameSettings.GoalMinMemoryGb("Best picture"));
        Assert.Equal(0, MacGameSettings.GoalMinMemoryGb("Fastest"));
        Assert.Equal(0, MacGameSettings.GoalMinMemoryGb("Balanced"));
    }

    [Fact]
    public void MatchingGoalName_Detects_Active_Goal_Or_Custom()
    {
        var empty = new Dictionary<string, string>();
        Assert.Equal("Balanced", MacGameSettings.MatchingGoalName(WinMacProfile, k => empty.GetValueOrDefault(k)));

        var fastest = new Dictionary<string, string>
        {
            ["WINMAC_OUTPUT"] = "1280x720",
            ["WINMAC_UPSCALER_MODE"] = "balanced",
            ["WINMAC_FIDELITYFX_METALFX"] = "temporal",
            ["WINMAC_CROWD_DENSITY"] = "0.3",
            ["WINMAC_TRAFFIC_DENSITY"] = "0.3",
            ["WINMAC_DRAW_SCALE"] = "0.5",
        };
        Assert.Equal("Fastest", MacGameSettings.MatchingGoalName(WinMacProfile, k => fastest.GetValueOrDefault(k)));

        fastest["WINMAC_OUTPUT"] = "1920x1080";
        Assert.Null(MacGameSettings.MatchingGoalName(WinMacProfile, k => fastest.GetValueOrDefault(k)));
    }

    [Fact]
    public void ComputeFramePath_Handles_Default_Quality_Percent_And_Malformed()
    {
        var def = MacGameSettings.ComputeFramePath(null, null, 2560, 1600);
        Assert.Equal((1920, 1080), (def.OutputW, def.OutputH));
        Assert.Equal((1120, 624), (def.DrawnW, def.DrawnH));
        Assert.True(def.Megapixels > 0.6 && def.Megapixels < 0.8);

        var quality = MacGameSettings.ComputeFramePath("1920x1080", "quality", 2560, 1600);
        Assert.Equal((1280, 720), (quality.DrawnW, quality.DrawnH));

        var pct = MacGameSettings.ComputeFramePath("2304x1440", "44%", 3024, 1964);
        Assert.Equal((2304, 1440), (pct.OutputW, pct.OutputH));
        Assert.Equal(0, pct.DrawnW % 16);
        Assert.Equal(0, pct.DrawnH % 16);

        var malformed = MacGameSettings.ComputeFramePath("bad", "oops%", 0, 0);
        Assert.Equal((1920, 1080), (malformed.OutputW, malformed.OutputH));
        Assert.Equal((2560, 1600), (malformed.ScreenW, malformed.ScreenH));
    }

    [Fact]
    public void DetectF10Overrides_Catches_Upscaler_Conflict_With_Explicit_Or_Fsr4_Default()
    {
        var ini = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["upscaler"] = "spatial" };
        var noEnv = new Dictionary<string, string>();

        // Without FSR4 and without explicit env var, no conflict
        Assert.Empty(MacGameSettings.DetectF10Overrides(WinMacProfile, k => noEnv.GetValueOrDefault(k), ini, fsrInstalled: false));

        // With FSR4 installed, default is FSR 4 Lite -> conflict!
        var withFsr = MacGameSettings.DetectF10Overrides(WinMacProfile, k => noEnv.GetValueOrDefault(k), ini, fsrInstalled: true);
        Assert.Single(withFsr);
        Assert.Equal("upscaler", withFsr[0].IniKey);
        Assert.Equal("spatial", withFsr[0].IniValue);

        // With explicit env var -> conflict even without FSR4
        var explicitEnv = new Dictionary<string, string> { ["WINMAC_FIDELITYFX_METALFX"] = "temporal" };
        var withEnv = MacGameSettings.DetectF10Overrides(WinMacProfile, k => explicitEnv.GetValueOrDefault(k), ini, fsrInstalled: false);
        Assert.Single(withEnv);
        Assert.Equal("MetalFX temporal", withEnv[0].LauncherValue);
    }

    [Fact]
    public void Vodka_LowMemory_And_PadSpeaker_Work()
    {
        var env = new Dictionary<string, string?>
        {
            [MacVodkaOptions.LowMemory] = "1",
            [MacVodkaOptions.PadSpeaker] = "1",
        };
        var args = MacVodkaOptions.Apply(["/game"], env, crossArch: false, console: "s", "/game", _ => { });
        Assert.Contains("--low-memory", args);
        Assert.False(env.ContainsKey(MacVodkaOptions.LowMemory));
        Assert.Equal("1", env[MacVodkaOptions.PadSpeaker]); // forwarded directly to vodka-macos
    }

    [AvaloniaFact]
    public void ClickThrough_Runner_GoalCards_Reset_Advanced_Inspector_And_Ukrainian()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "winmac");
        for (var i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs();

        var panel = w.FindControl<StackPanel>("GameSettingsPanel")!;
        string[] Texts() => panel.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToArray();

        // Goal cards, FramePath, and Explanation inspector are visible by default
        Assert.Contains("How should it run?", Texts());
        Assert.Contains("The game draws", Texts());
        Assert.Contains("0.7 million pixels drawn per frame. Fewer pixels means higher FPS.", Texts());
        Assert.Contains("Default", Texts());

        // Click the "Fastest" goal card
        var fastestBtn = panel.GetLogicalDescendants().OfType<Button>()
            .First(b => b.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == "Fastest"));
        fastestBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        for (var i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs();
        Assert.Contains("1280 × 720", Texts());

        // Click an inline ↺ reset button -> switches to Custom settings
        var resetBtn = panel.GetLogicalDescendants().OfType<Button>().First(b => Equals(b.Content, "↺") && b.IsVisible);
        resetBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        for (var i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs();
        Assert.Contains("Custom settings", Texts());

        // Advanced switches live in the runner's Advanced expander, not in main settings tabs
        Assert.DoesNotContain("M1 and M2 profile", Texts());
        var advPanel = w.FindControl<StackPanel>("RunnerPageAdvancedSettingsPanel")!;
        var advTexts = advPanel.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToArray();
        Assert.Contains("M1 and M2 profile", advTexts);

        // Explanation inspector is shown beside the list without a toggle button
        Assert.Contains("Applies", Texts());
        Assert.DoesNotContain(panel.GetLogicalDescendants().OfType<ToggleButton>(), b => Equals(b.Content, "Explanation"));

        // New WinMac v0.1.23 Frame generation & Steady frame rate controls are visible on Picture tab
        Assert.Contains("Frame generation", Texts());
        Assert.Contains("Steady frame rate", Texts());

        // Click through Vodka macOS runner page, switch to Frames tab and verify Redstone options render
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "vodka-macos");
        for (var i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs();
        var framesTab = panel.GetLogicalDescendants().OfType<RadioButton>().First(b => Equals(b.Content, "Frames"));
        framesTab.IsChecked = true;
        for (var i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs();
        Assert.Contains("Frame generation at start", Texts());
        var vodkaAdv = w.FindControl<StackPanel>("RunnerPageAdvancedSettingsPanel")!
            .GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToArray();
        Assert.Contains("Redstone on Neural Engine", vodkaAdv);
        Assert.Contains("Frame generation output cap", vodkaAdv);

        // Switch back to WinMac before language test
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "winmac");
        for (var i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs();

        // Switch language to Ukrainian and verify translated UI
        var langBox = w.FindControl<ComboBox>("LanguageBox")!;
        langBox.SelectedIndex = 1;
        for (var i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs();
        Assert.Contains("Як має працювати гра?", Texts());
        Assert.Contains("Гра рендерить", Texts());

        // Switch back to English and click through all 4 main Settings categories
        langBox.SelectedIndex = 0;
        w.ShowPage("SettingsView");
        foreach (var cat in w.FindControl<Panel>("SettingsCategories")!.Children.OfType<RadioButton>())
        {
            cat.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
        }

        w.Close();
    }

    [Fact]
    public void WinMac_v0123_And_Vodka_Redstone_Options_Present_And_Wired()
    {
        var catalog = MacRunnerCatalog.Load();
        var winmac = catalog.Profiles.First(x => x.Id == "winmac");
        var vars = MacGameSettings.LaunchVariables(winmac).ToDictionary(e => e.Key);

        foreach (var res in new[] { "2560x1080", "3440x1440", "3456x2160" })
            Assert.Contains(res, vars["WINMAC_OUTPUT"].Choices);

        var fg = vars["WINMAC_METALFX_FG"];
        Assert.Equal("1", fg.Values!["AMD Redstone"]);
        Assert.Equal("1", fg.Also!["AMD Redstone"]["WINMAC_REDSTONE_FG"]);
        Assert.Equal("default", fg.Also!["AMD Redstone"][MacGameSettings.IniPrefix + "frame_generation"]);
        Assert.Null(fg.Also!["MetalFX"]["WINMAC_REDSTONE_FG"]);

        foreach (var key in new[] { "WINMAC_METALFX_FG_TARGET", "WINMAC_METALFX_FG_FACTOR",
                     "WINMAC_REDSTONE_NEURAL", "WINMAC_MTL4_ALIAS_BEFORE", "WINMAC_DRAIN_GPU" })
            Assert.True(vars.ContainsKey(key), $"Missing {key}");

        var env = new Dictionary<string, string?> { [MacVodkaOptions.FrameGen] = "redstone4x" };
        var args = MacVodkaOptions.Apply(["--play"], env, crossArch: true, console: "x", "/game", _ => { });
        Assert.Contains("--redstone4x", args);
        Assert.Contains(MacVodkaOptions.Entries, e => e.Key == MacVodkaOptions.RedstoneAne);
        Assert.Contains(MacVodkaOptions.Entries, e => e.Key == MacVodkaOptions.OutputCap);
    }
}
