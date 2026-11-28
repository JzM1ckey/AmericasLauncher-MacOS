// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>Choosing where Apple's Game Porting Toolkit .dmg is, instead of keeping it in Downloads.</summary>
public class ToolkitDmgTests : IDisposable
{
    private readonly string _root = Path.Combine(TestAppBuilder.Home, "toolkit-" + Guid.NewGuid().ToString("N")[..8]);

    public void Dispose() => RunnerService.CustomRunnersRoot = "";

    private string Dmg()
    {
        var dir = Path.Combine(_root, "Apple stuff");
        Directory.CreateDirectory(dir);
        var dmg = Path.Combine(dir, "Game_Porting_Toolkit_4.0_beta_3.dmg");
        File.WriteAllText(dmg, "");
        return dmg;
    }

    private MacPrerequisites EmptyDownloads(string? toolkitDmg) =>
        new((_, _) => Task.FromResult((0, "")), Path.Combine(_root, "Downloads"), _ => long.MaxValue) { ToolkitDmg = toolkitDmg };

    [Fact]
    public async Task Chosen_Dmg_Outside_Downloads_Counts()
    {
        Assert.Empty(await EmptyDownloads(Dmg()).ProblemsAsync(["gptk"], Path.Combine(_root, "src")));
    }

    [Fact]
    public async Task Chosen_Dmg_That_Was_Moved_Is_Reported()
    {
        var problem = Assert.Single(await EmptyDownloads(Path.Combine(_root, "gone.dmg")).ProblemsAsync(["gptk"], Path.Combine(_root, "src")));
        Assert.Equal($"The Game Porting Toolkit image chosen in Settings is no longer there: {Path.Combine(_root, "gone.dmg")}. Choose it again, or press Reset to use Downloads.", problem);
    }

    [AvaloniaFact]
    public async Task Setup_Gets_The_Chosen_Dmg()
    {
        var fake = FakeRunner.Create();
        fake.UseOwnRunnersFolder();
        var catalog = MacRunnerCatalog.Load();
        var log = new List<string>();
        var dmg = Dmg();
        Assert.True(await new MacRunnerInstaller(catalog, FakeRunner.ReadyMac(), dmg)
            .InstallOrUpdateAsync(fake.Profile(catalog), new AppConfig(), l => { lock (log) log.Add(l); }));
        Assert.Contains($"setup GPTK_DMG={dmg}", log);
    }

    [AvaloniaFact]
    public async Task Dmg_Is_Chosen_In_Settings_And_Reset()
    {
        TestAppBuilder.ResetConfig();
        if (File.Exists(MacPaths.SettingsFile)) File.Delete(MacPaths.SettingsFile);
        var w = new MainWindow();
        w.Show();
        var box = w.FindControl<TextBox>("ToolkitDmgBox")!;
        Assert.Equal("Downloads (default)", box.Text);

        var dmg = Dmg();
        w.PickFilePath = (_, _) => Task.FromResult<string?>(dmg);
        await w.PickToolkitDmgAsync();
        Assert.Equal(dmg, box.Text);
        Assert.Equal(dmg, MacSettings.Load().ToolkitDmg);
        Assert.Equal(dmg, w.Prerequisites.ToolkitDmg);

        w.FindControl<Button>("ResetToolkitDmgButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal("Downloads (default)", box.Text);
        Assert.Equal("", MacSettings.Load().ToolkitDmg);
        w.Close();
    }

    [AvaloniaFact]
    public async Task Picking_Something_Else_Is_Refused()
    {
        TestAppBuilder.ResetConfig();
        if (File.Exists(MacPaths.SettingsFile)) File.Delete(MacPaths.SettingsFile);
        var w = new MainWindow();
        w.Show();
        var other = Path.Combine(_root, "notes.txt");
        Directory.CreateDirectory(_root);
        File.WriteAllText(other, "");
        w.PickFilePath = (_, _) => Task.FromResult<string?>(other);
        await w.PickToolkitDmgAsync();
        Assert.Equal("", MacSettings.Load().ToolkitDmg);
        w.FlushLog();
        Assert.Contains("[!] Choose Apple's Game Porting Toolkit .dmg file.", w.FindControl<TextBox>("LogBox")!.Text);
        w.Close();
    }
}
