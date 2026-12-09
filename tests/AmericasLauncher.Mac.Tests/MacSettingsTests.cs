// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacSettingsTests
{
    private static MainWindow Open()
    {
        TestAppBuilder.ResetConfig();
        if (File.Exists(MacPaths.SettingsFile)) File.Delete(MacPaths.SettingsFile);
        var w = new MainWindow();
        w.Show();
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "custom");
        return w;
    }

    private static void Click(Button b) => b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [AvaloniaFact]
    public async Task Experimental_Patches_Card_Shows_The_Runners_Patches_And_Saves_Its_Switches()
    {
        var w = Open();
        var panel = w.FindControl<StackPanel>("ExperimentalPatchesPanel")!;
        Assert.Contains(panel.GetLogicalDescendants().OfType<TextBlock>(), t => t.Text == "This runner has no experimental patches.");

        RunnerService.CustomRunnersRoot = Path.Combine(TestAppBuilder.Home, "no-runners-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "macbox");
            var texts = panel.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
            Assert.Contains("16 GB memory", texts);
            Assert.Contains("M1 flat colours fix", texts);
            Assert.Contains("When to turn it on:", texts);
            Assert.Contains("MACBOX_TIGHT_HEAPS = 1", texts);
            Assert.Contains(texts, t => t != null && t.StartsWith("Private textures get memory of their exact size"));

            var toggle = panel.GetLogicalDescendants().OfType<ToggleButton>().First();
            Assert.Equal("Patch: OFF", toggle.Content);
            toggle.IsChecked = true;   // no source yet: saved, put on when the runner is downloaded
            for (var i = 0; i < 100 && (string?)toggle.Content != "Patch: ON"; i++) await Task.Delay(20);
            Assert.Equal("Patch: ON", toggle.Content);
            Assert.Equal(["macbox-16gb-memory.patch"], MacSettings.Load().Patches["macbox"]);
        }
        finally
        {
            RunnerService.CustomRunnersRoot = "";
            w.Close();
        }
    }

    [AvaloniaFact]
    public void Upscaler_Cycles_And_Is_Saved_Per_Runner()
    {
        var w = Open();
        var button = w.FindControl<Button>("UpscalerButton")!;
        Assert.Equal("Upscaler: Game", button.Content);
        Click(button);
        Assert.Equal("Upscaler: FSR", button.Content);
        Click(button);
        Assert.Equal("Upscaler: Off", button.Content);
        Assert.Equal("off", MacSettings.Load().Upscaler["custom"]);
        Click(button);
        Assert.Equal("Upscaler: Game", button.Content);
        Assert.Equal("game", MacSettings.Load().Upscaler["custom"]);
        w.Close();
    }

    [AvaloniaFact]
    public void Fsr_Without_Folder_Warns()
    {
        var w = Open();
        Click(w.FindControl<Button>("UpscalerButton")!);   // Game -> FSR
        w.FlushLog();
        Assert.Contains("[!] FSR needs the folder with amd_fidelityfx_upscaler_dx12.dll (Settings > Custom Directories).",
            w.FindControl<TextBox>("LogBox")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public async Task FidelityFx_Folder_Is_Picked_And_Reset()
    {
        var w = Open();
        w.PickFolderPath = _ => Task.FromResult<string?>("/Users/me/FidelityFX");
        await w.PickFidelityFxFolderAsync();
        Assert.Equal("/Users/me/FidelityFX", w.FindControl<TextBox>("FidelityFxDirBox")!.Text);
        Assert.Equal("/Users/me/FidelityFX", MacSettings.Load().FidelityFxDir);
        Click(w.FindControl<Button>("ResetFidelityFxDirButton")!);
        Assert.Equal("", MacSettings.Load().FidelityFxDir);
        Assert.Equal("Not set", w.FindControl<TextBox>("FidelityFxDirBox")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void Corrupt_Settings_File_Gives_Defaults()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(MacPaths.SettingsFile)!);
        File.WriteAllText(MacPaths.SettingsFile, "{ not json");
        var s = MacSettings.Load();
        Assert.Empty(s.Upscaler);
        Assert.Equal("", s.FidelityFxDir);
    }

    [AvaloniaFact]
    public void Runner_Without_Upscalers_Is_Off()
    {
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(x => x.Id == "custom");
        var s = new MacSettings();
        Assert.Equal("off", s.UpscalerFor(p, MacRunnerExtras.None));
        s.Upscaler[p.Id] = "fsr";
        Assert.Equal("off", s.UpscalerFor(p, MacRunnerExtras.None));          // not supported: ignored
        Assert.Equal("fsr", s.UpscalerFor(p, catalog.Extras(p)));
    }
}

public class MacSettingsCoolStartTests
{
    [AvaloniaFact]
    public void Cool_Start_Resets_Mac_Settings_Too()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "custom");
        w.FindControl<Button>("UpscalerButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));   // -> FSR, saved
        w.CoolStartReset();
        w.FindControl<Button>("ConsoleButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));   // saves config again
        Assert.Equal("Upscaler: Game", w.FindControl<Button>("UpscalerButton")!.Content);
        Assert.False(MacSettings.Load().Upscaler.ContainsKey("custom"));
        w.Close();
    }
}

public class MacCachesTests
{
    [Fact]
    public void Clear_All_Caches_Deletes_Runner_Caches_And_Keeps_Saves_And_Other_Programs()
    {
        string Make(string dir)
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "f.bin"), "12345");
            return dir;
        }
        var bareMetal = MacCaches.BareMetalCacheDir();
        Assert.StartsWith(TestAppBuilder.Home, bareMetal);
        var caches = new[]
        {
            Make(AmericasLauncher.Services.RunnerService.PipelineCacheDir),
            Make(bareMetal),
            Make(Path.Combine(MacShaderCache.Root, "victory.exe")),
            Make(Path.Combine(MacShaderCache.Root, "xcl.exe")),
            Make(Path.Combine(Path.GetDirectoryName(MacShaderCache.Root)!, "dev.baremetal.native")),
        };
        var saves = Make(Path.Combine(Path.GetDirectoryName(bareMetal)!, "data"));
        var otherGame = Make(Path.Combine(MacShaderCache.Root, "steam.exe"));

        Assert.Equal(caches.Order(), MacCaches.Existing().Select(e => e.Path).Order());
        var failed = new List<string>();
        Assert.Equal(25, MacCaches.ClearAll(failed));

        Assert.Empty(failed);
        Assert.All(caches, c => Assert.False(Directory.Exists(c)));
        Assert.True(Directory.Exists(saves));
        Assert.True(Directory.Exists(otherGame));
        Assert.Empty(MacCaches.Existing());
        Directory.Delete(saves, true);
        Directory.Delete(otherGame, true);
    }
}
