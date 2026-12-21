// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

/// <summary>The WinMac page has one place for each option: the F10 menu's, as its tabs, and launch variables only for
/// what the menu does not have.</summary>
public class WinMacPageLayoutTests
{
    private static readonly AmericasLauncher.Models.RunnerProfile WinMac =
        MacRunnerCatalog.Load().Profiles.First(x => x.Id == "winmac");

    private static GameSettingEntry Ini(string section, string key, params string[] choices) =>
        new(section, key, key, "", choices, true);

    [Fact]
    public void Options_The_F10_Menu_Has_Are_Not_Launch_Tiles_Too()
    {
        var keys = MacGameSettings.LaunchVariables(WinMac).Select(e => e.Key).ToHashSet();
        foreach (var gone in new[] { "WINMAC_FRAME_HZ", "WINMAC_DEPTH_OF_FIELD", "WINMAC_DARK_EDGES", "WINMAC_VIGNETTE",
                     "WINMAC_HEAT_HAZE", "WINMAC_MOUSE_SENS", "WINMAC_DUALSENSE_GRIP", "WINMAC_DUALSENSE_LIGHT_MODE",
                     "WINMAC_DUALSENSE_TOUCHPAD", "WINMAC_DUALSENSE_SPEAKER_LEVEL" })
            Assert.DoesNotContain(gone, keys);
        // What the menu does not have stays.
        foreach (var kept in new[] { "WINMAC_OUTPUT", "WINMAC_FIDELITYFX_METALFX", "WINMAC_CROWD_DENSITY", "WINMAC_PREWARM",
                     "WINMAC_KEYMAP", "WINMAC_DUALSENSE", "WINMAC_SET" })
            Assert.Contains(kept, keys);
    }

    [Fact]
    public void Tabs_Follow_The_F10_Menu_Then_World_And_System()
    {
        Assert.Equal(["Picture", "Controls", "DualSense", "World", "System"], MacGameSettings.TabsFor(WinMac).Take(5));
        var launch = MacGameSettings.LaunchVariables(WinMac).ToDictionary(e => e.Key);
        Assert.Equal("System", MacGameSettings.Place(launch["WINMAC_PREWARM"]).Tab);
        Assert.Equal("System", MacGameSettings.Place(launch["WINMAC_SET"]).Tab);
        Assert.Equal("DualSense", MacGameSettings.Place(Ini("dualsense", "dualsense_grip", "off", "1")).Tab);
        Assert.Equal(("Picture", "Screen effects"), MacGameSettings.Place(Ini("picture", "vignette", "off", "on")));
        Assert.Equal(("Picture", "Frames"), MacGameSettings.Place(Ini("picture", "frame_rate", "30")));
        Assert.Equal("Controls", MacGameSettings.Place(Ini("controls", "mouse_speed", "1x")).Tab);
    }

    [Fact]
    public void Launch_Values_Of_Duplicates_Move_Into_The_Menu_Once()
    {
        var env = new Dictionary<string, string>
        {
            ["WINMAC_VIGNETTE"] = "0",                // a switch: off
            ["WINMAC_MOUSE_SENS"] = "1.5",            // 1.5x, but the menu already has its own choice
            ["WINMAC_DUALSENSE_GRIP"] = "5",
            ["WINMAC_DUALSENSE_RESISTANCE"] = "20",   // 20%
            ["WINMAC_DUALSENSE_LIGHT_MODE"] = "3",    // no choice of the menu's says 3: kept as it is
            ["WINMAC_OUTPUT"] = "1920x1080",          // not a duplicate
        };
        IReadOnlyList<GameSettingEntry> described =
        [
            Ini("picture", "vignette", "default", "off", "on"),
            Ini("controls", "mouse_speed", "default", "1x", "1.5x", "2x"),
            Ini("dualsense", "dualsense_grip", "default", "off", "5", "10"),
            Ini("dualsense", "dualsense_resistance", "default", "off", "20%"),
            Ini("dualsense", "dualsense_light", "default", "system", "off"),
        ];
        var values = new Dictionary<string, string> { ["vignette"] = "default", ["mouse_speed"] = "2x" };
        var moves = MacGameSettings.DuplicateMigrations(WinMac, k => env.TryGetValue(k, out var v) ? v : null, described, values)
            .ToDictionary(m => m.EnvKey);

        Assert.Equal(("vignette", "off"), (moves["WINMAC_VIGNETTE"].IniKey, moves["WINMAC_VIGNETTE"].IniValue));
        Assert.Null(moves["WINMAC_MOUSE_SENS"].IniKey);   // the menu's own choice wins: the variable only goes
        Assert.Equal("5", moves["WINMAC_DUALSENSE_GRIP"].IniValue);
        Assert.Equal("20%", moves["WINMAC_DUALSENSE_RESISTANCE"].IniValue);
        Assert.False(moves.ContainsKey("WINMAC_DUALSENSE_LIGHT_MODE"));
        Assert.False(moves.ContainsKey("WINMAC_OUTPUT"));
        // Other runners keep their variables.
        var fork = MacRunnerCatalog.Load().Profiles.First(x => x.Id == "winmac-16gb");
        Assert.Empty(MacGameSettings.DuplicateMigrations(fork, k => env.TryGetValue(k, out var v) ? v : null, described, values));
    }
}
