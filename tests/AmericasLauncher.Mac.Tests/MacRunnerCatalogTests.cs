// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacRunnerCatalogTests
{
    [AvaloniaFact]
    public void Catalog_Lists_VictoryMacOS_BareMetalVI_MacBox_And_Three_Custom_Slots()
    {
        var catalog = MacRunnerCatalog.Load();
        Assert.Equal(["custom", "custom2", "custom3", "victory-macos", "baremetalvi", "macbox"], catalog.Profiles.Select(p => p.Id));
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
    public void MacBox_Builds_Gdk_Run_And_Keeps_Its_Wine_Prefix_Outside_Its_Checkout()
    {
        var catalog = MacRunnerCatalog.Load();
        var macbox = catalog.Profiles.Single(p => p.Id == "macbox");
        Assert.Equal("https://github.com/0xjohnnydev/macbox-gdk", macbox.GitUrl);
        Assert.Equal(["./setup.sh"], macbox.BuildCommands);
        Assert.Equal("tools/macos/run.sh", macbox.Exe);
        Assert.True(catalog.SupportsConsole(macbox));
        var extras = catalog.Extras(macbox);
        Assert.Equal("target/x86_64-pc-windows-gnullvm/release/gdk-run.exe", extras.BuiltFile);
        Assert.Equal(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Library/Caches/macbox-gdk/wineprefix"), extras.WinePrefix);
        Assert.Empty(extras.Upscalers);
        Assert.Equal("s", extras.Console);
        Assert.Contains("gptk", extras.Checks);
    }

    [AvaloniaFact]
    public void Halfwave_Is_Out_Of_The_Catalog_While_Its_Repository_Is_Down()
    {
        Assert.DoesNotContain(MacRunnerCatalog.Load().Profiles, p => p.Id == MainWindow.RemovedRunnerId);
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
