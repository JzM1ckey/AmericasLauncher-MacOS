// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacRunnerCatalogTests
{
    [AvaloniaFact]
    public void Catalog_Lists_VictoryMacOS_Halfwave_And_Three_Custom_Slots()
    {
        var catalog = MacRunnerCatalog.Load();
        Assert.Equal(["custom", "custom2", "custom3", "victory-macos", "victory-halfwave", "baremetalvi"], catalog.Profiles.Select(p => p.Id));
        var victory = catalog.Profiles.Single(p => p.Id == "victory-macos");
        Assert.Equal("https://github.com/pragyaangaur/VIctory-macOS", victory.GitUrl);
        Assert.Equal(["./setup.sh"], victory.BuildCommands);
        Assert.Equal("tools/macos/victory.sh", victory.Exe);
        Assert.True(victory.SupportsConsole);
        var extras = catalog.Extras(victory);
        Assert.Equal("target/x86_64-pc-windows-gnullvm/release/victory.exe", extras.BuiltFile);
        Assert.Equal("target/wineprefix-play", extras.WinePrefix);
        Assert.Equal(["game", "fsr"], extras.Upscalers);
        Assert.Contains("gptk", extras.Checks);
    }

    [AvaloniaFact]
    public void Halfwave_Starts_Through_Its_Own_Play_Script()
    {
        var catalog = MacRunnerCatalog.Load();
        var hw = catalog.Profiles.Single(p => p.Id == "victory-halfwave");
        Assert.Equal("https://github.com/halfwave50/VIctory-macOS-halfwave50", hw.GitUrl);
        Assert.Equal(["./setup.sh"], hw.BuildCommands);
        Assert.Equal("tools/macos/play-main-mac.sh", hw.Exe);   // its measured switches; the console argument picks the plane
        Assert.Equal("\"{gameExe}\"", hw.LaunchArgs);
        Assert.True(catalog.SupportsConsole(hw));
        var extras = catalog.Extras(hw);
        Assert.Equal("target/x86_64-pc-windows-gnullvm/release/victory.exe", extras.BuiltFile);
        Assert.Equal("target/wineprefix-play", extras.WinePrefix);
        Assert.Equal("s", extras.Console);
    }

    [AvaloniaFact]
    public void Halfwave_On_16_GB_Copies_Small_And_Gives_Textures_Up_Early()
    {
        var hw = MacRunnerCatalog.Load().Profiles.Single(p => p.Id == "victory-halfwave");
        var env = MacMemory.PresetFor(hw, 16L << 30)!.Env.ToDictionary(e => e.Name, e => e.Value);
        Assert.Equal("0", env["VICTORY_ALIAS_BUFFERS"]);
        Assert.Equal("1", env["VICTORY_SMALL_LOOSE_WINDOWS"]);
        Assert.Equal("4096", env["VICTORY_GPU_BUDGET_MB"]);
        Assert.Equal("0.20", env["VICTORY_RAM_LOW"]);
        Assert.Equal("0.30", env["VICTORY_RAM_FREE"]);
        Assert.Equal("menu:Enter", env["VICTORY_KEYS"]);
        Assert.Equal("all", env["VICTORY_VIEW_INLINE"]);
        Assert.Equal("1", env["VICTORY_DISPATCH_BATCH"]);
        var big = MacMemory.PresetFor(hw, 48L << 30)!.Env.ToDictionary(e => e.Name, e => e.Value);
        Assert.False(big.ContainsKey("VICTORY_ALIAS_BUFFERS"));   // its own default (on) where it was measured
        Assert.False(big.ContainsKey("VICTORY_VIEW_INLINE"));   // within noise on large Macs (its WHATS-NEW)
        Assert.Equal("menu:Enter", big["VICTORY_KEYS"]);
    }

    [AvaloniaFact]
    public void Victory_Apple_Preset_Sets_16gb()
    {
        var victory = MacRunnerCatalog.Load().Profiles.Single(p => p.Id == "victory-macos");
        var preset = victory.PresetFor("apple")!;
        Assert.Contains(preset.Env, e => e.Name == "VICTORY_SET" && e.Value == "16gb");
        Assert.Contains(preset.Env, e => e.Name == "VICTORY_GPU_BUDGET_MB" && e.Value == "8192");
        Assert.Contains(preset.Env, e => e.Name == "VICTORY_HALVES_FIRST_MEET" && e.Value == "1");
        foreach (var name in new[] { "WINEMSYNC", "VICTORY_ASYNC_SUBMIT", "VICTORY_AMBIENT", "VICTORY_QUICK_SYNC", "VICTORY_DISJOINT_SPANS", "VICTORY_CENSUS_FAST" })
            Assert.Contains(preset.Env, e => e.Name == name && e.Value == "1");
        Assert.Contains(preset.Env, e => e.Name == "VICTORY_STEP_OVER" && e.Value == "pool");
        Assert.Equal("s", MacRunnerCatalog.Load().Extras(victory).Console);
    }

    [AvaloniaFact]
    public void Cloned_But_Not_Built_Is_Not_Installed()
    {
        TestAppBuilder.ResetConfig();
        RunnerService.CustomRunnersRoot = Path.Combine(TestAppBuilder.Home, "catalog-test");
        try
        {
            var catalog = MacRunnerCatalog.Load();
            var victory = catalog.Profiles.Single(p => p.Id == "victory-macos");
            var src = RunnerService.SourceDir(victory);
            Directory.CreateDirectory(Path.Combine(src, "tools", "macos"));
            File.WriteAllText(Path.Combine(src, "tools", "macos", "victory.sh"), "#!/bin/zsh");
            Assert.False(catalog.IsInstalled(victory));

            var built = Path.Combine(src, catalog.Extras(victory).BuiltFile);
            Directory.CreateDirectory(Path.GetDirectoryName(built)!);
            File.WriteAllText(built, "exe");
            Assert.True(catalog.IsInstalled(victory));
        }
        finally { RunnerService.CustomRunnersRoot = ""; }
    }

    [AvaloniaFact]
    public void Default_Runners_Root_Has_No_Spaces_And_Is_Used()
    {
        Assert.DoesNotContain(' ', MacPaths.DefaultRunnersRoot);
        Assert.EndsWith("AmericasLauncher/runners", MacPaths.DefaultRunnersRoot);
        Assert.StartsWith(TestAppBuilder.Home, MacPaths.DefaultRunnersRoot);

        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        Assert.Equal(MacPaths.DefaultRunnersRoot, RunnerService.EffectiveRunnersRoot);
        w.Close();
    }

    [AvaloniaFact]
    public void Window_Shows_The_Mac_Runners()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        Assert.Equal(MacRunnerCatalog.Load().Profiles.Select(p => p.Id), w.VisibleRunners.Select(p => p.Id));
        w.Close();
    }
}
