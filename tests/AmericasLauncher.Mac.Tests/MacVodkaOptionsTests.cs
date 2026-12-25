// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

/// <summary>Vodka macOS's options become arguments of start-macos.sh, for its Rosetta 2 and CrossArch starts.</summary>
public class MacVodkaOptionsTests
{
    private readonly List<string> _log = new();

    private string Args(bool crossArch, string console, params (string Key, string Value)[] set)
    {
        var env = set.ToDictionary(x => x.Key, x => (string?)x.Value);
        env["OTHER"] = "1";
        var args = MacVodkaOptions.Apply(crossArch ? ["--play"] : ["/games/GTA VI"], env, crossArch, console, "/games/GTA VI", _log.Add);
        Assert.DoesNotContain(env.Keys, k => k.StartsWith("AL_VODKA_"));
        Assert.Equal("1", env["OTHER"]);
        Assert.Equal(crossArch ? "/games/GTA VI" : null, env.GetValueOrDefault("VODKA_GAME"));
        return string.Join(' ', args);
    }

    [Fact]
    public void Without_Options_The_Start_Is_As_Before()
    {
        Assert.Equal("--console series-s /games/GTA VI", Args(false, "s"));
        Assert.Equal("/games/GTA VI", Args(false, "off"));
        Assert.Equal("--play", Args(true, "s"));
        Assert.Equal("--play --series-x", Args(true, "x"));
        Assert.Empty(_log);
    }

    [Fact]
    public void Rosetta_Takes_Size_Scale_And_Cap_Before_The_Game_Folder()
    {
        Assert.Equal("--console series-x --output 4k --render-mode ultra-quality --fps 30 /games/GTA VI",
            Args(false, "x", (MacVodkaOptions.Output, "4k"), (MacVodkaOptions.Scale, "ultra-quality"), (MacVodkaOptions.Fps, "30")));
        Assert.Equal("--console series-s --output 720p /games/GTA VI",
            Args(false, "s", (MacVodkaOptions.Output, "720p"), (MacVodkaOptions.Scale, "quality"), (MacVodkaOptions.Ram, "16")));
        Assert.Equal(2, _log.Count);   // the scale and the CrossArch-only profile, both named
    }

    [Fact]
    public void CrossArch_Never_Gets_A_Combination_Its_Script_Refuses()
    {
        Assert.Equal("--play --output auto --render-scale 0.77 --borderless --vsync --series-x --mvfg",
            Args(true, "x", (MacVodkaOptions.Output, "auto"), (MacVodkaOptions.Scale, "ultra-quality"), (MacVodkaOptions.Window, "1"),
                (MacVodkaOptions.VSync, "1"), (MacVodkaOptions.FrameGen, "mvfg"), (MacVodkaOptions.Ram, "16")));
        Assert.Equal("--play --series-s --ram-profile 16 --draw-distance 70",
            Args(true, "s", (MacVodkaOptions.Ram, "16"), (MacVodkaOptions.Draw, "70"), (MacVodkaOptions.FrameGen, "settle")));
        Assert.Equal("--play", Args(true, "s", (MacVodkaOptions.FrameGen, "framegen")));
        Assert.Equal("--play --no-framegen", Args(true, "s", (MacVodkaOptions.FrameGen, "off")));
        Assert.Equal("--play --settle", Args(true, "s", (MacVodkaOptions.FrameGen, "settle")));
        Assert.Equal("--play --series-x", Args(true, "x", (MacVodkaOptions.FrameGen, "off")));
        Assert.Equal(3, _log.Count);
    }

    [Fact]
    public void CrossArch_Is_A_Runtime_Beside_Rosetta_And_Not_A_First_Run_Step()
    {
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.First(x => x.Id == "vodka-macos");
        var tool = catalog.RuntimeTool(p)!;
        Assert.Equal("--play", tool.LaunchArgs);
        Assert.Contains("macos27", tool.Checks!);
        Assert.Null(catalog.Extras(p).Tool);
        foreach (var e in MacVodkaOptions.Entries) Assert.Contains(MacGameSettings.PlaceLarp(e).Tab, MacGameSettings.LarpTabs);
    }
}
