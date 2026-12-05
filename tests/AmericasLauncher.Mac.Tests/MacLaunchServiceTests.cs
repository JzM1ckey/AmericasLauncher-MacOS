// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacLaunchServiceTests : IDisposable
{
    private readonly FakeRunner _fake = FakeRunner.Create();
    private readonly MacRunnerCatalog _catalog = MacRunnerCatalog.Load();
    private readonly List<string> _log = new();
    private readonly string _gameFolder;
    private readonly string _gameExe;
    private readonly List<Process> _started = new();

    public MacLaunchServiceTests()
    {
        _fake.UseOwnRunnersFolder();
        _gameFolder = Path.Combine(_fake.Dir, "My Games", "GTA VI");   // spaces on purpose
        Directory.CreateDirectory(_gameFolder);
        _gameExe = Path.Combine(_gameFolder, "game_scarlett_master.exe");
        File.WriteAllText(_gameExe, "");
    }

    public void Dispose()
    {
        foreach (var p in _started) { try { p.Kill(entireProcessTree: true); } catch { } }
        RunnerService.CustomRunnersRoot = "";
    }

    private string Log { get { lock (_log) return string.Join('\n', _log); } }
    private void AddLine(string line) { lock (_log) _log.Add(line); }

    private async Task<RunnerProfile> InstalledAsync()
    {
        var p = _fake.Profile(_catalog);
        Assert.True(await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, new AppConfig(), AddLine), Log);
        return p;
    }

    private Process Launch(RunnerProfile p, RunnerLaunchOptions? options = null, string console = "x",
        string upscaler = "off", string fsrDir = "", bool useRecommended = true, string? folder = null, string? exe = null)
    {
        var process = new MacLaunchService(_catalog).Launch(p, folder ?? _gameFolder, exe ?? _gameExe, AddLine, null,
            options, console, upscaler, fsrDir, useRecommended);
        _started.Add(process);
        return process;
    }

    private async Task<string> LaunchedWithAsync()
    {
        var end = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < end)
        {
            if (File.Exists(_fake.LastLaunch) && File.ReadAllText(_fake.LastLaunch).Contains("PWD=")) return File.ReadAllText(_fake.LastLaunch);
            await Task.Delay(50);
        }
        throw new TimeoutException("the fake game never started\n" + Log);
    }

    [AvaloniaFact]
    public async Task Launch_Passes_Game_Exe_Console_And_Game_Dir()
    {
        var p = await InstalledAsync();
        Launch(p, console: "s");
        var launched = await LaunchedWithAsync();
        Assert.Contains($"ARGS: run --execute {_gameExe} --console series-s", launched);
        Assert.Contains($"VICTORY_GAME_DIR={_gameFolder}", launched);
        Assert.Contains("VICTORY_NO_HANG_WATCHDOG=1", launched);
    }

    [AvaloniaFact]
    public async Task Recommended_Then_Options_Then_Upscaler()
    {
        var p = await InstalledAsync();
        p.Recommended["apple"] = new RecommendedPreset { Summary = "test", Env = [new RecommendedSetting { Name = "VICTORY_SET", Value = "16gb" }, new RecommendedSetting { Name = "A_PRESET", Value = "1" }] };
        var options = new RunnerLaunchOptions { Env = new() { ["VICTORY_SET"] = "32gb", ["VICTORY_UPSCALER"] = "6" } };
        Launch(p, options, upscaler: "fsr", fsrDir: "/Users/me/fsr");
        var launched = await LaunchedWithAsync();
        Assert.Contains("A_PRESET=1", launched);
        Assert.Contains("VICTORY_SET=32gb", launched);
        Assert.Contains("VICTORY_UPSCALER=7", launched);
        Assert.Contains("VICTORY_FIDELITYFX_DIR=/Users/me/fsr", launched);
    }

    [AvaloniaFact]
    public async Task Variables_Of_Patches_That_Are_On_Come_Under_The_Users_Own_Options()
    {
        var p = await InstalledAsync();
        var patch = new ExperimentalPatch("x.patch", "Test patch", "", "",
            [new RecommendedSetting { Name = "PATCH_A", Value = "1" }, new RecommendedSetting { Name = "PATCH_B", Value = "1" }]);
        var options = new RunnerLaunchOptions { Env = new() { ["PATCH_B"] = "user" } };
        var process = new MacLaunchService(_catalog).Launch(p, _gameFolder, _gameExe, AddLine, null, options, "x", "off", "", true,
            patchesOn: [patch]);
        _started.Add(process);
        var launched = await LaunchedWithAsync();
        Assert.Contains("PATCH_A=1", launched);
        Assert.Contains("PATCH_B=user", launched);
        Assert.Contains("Experimental patch on: Test patch.", Log);
    }

    [AvaloniaFact]
    public async Task Variables_Typed_As_Arguments_Become_Variables()
    {
        var p = await InstalledAsync();
        var options = new RunnerLaunchOptions { ExtraArgs = "VICTORY_GPU_BUDGET_MB=6000 --flag=1 \"two words\"" };
        Launch(p, options);
        var launched = await LaunchedWithAsync();
        Assert.Contains("VICTORY_GPU_BUDGET_MB=6000", launched);
        Assert.Contains($"ARGS: run --execute {_gameExe} --flag=1 two words --console series-x", launched);
        Assert.Contains("VICTORY_GPU_BUDGET_MB is an environment variable, not an argument", Log);
    }

    [AvaloniaFact]
    public async Task Extra_Env_Wins_Over_Everything()
    {
        var p = await InstalledAsync();
        var options = new RunnerLaunchOptions { Env = new() { ["VICTORY_SKIP_BINK"] = "0" } };
        var process = new MacLaunchService(_catalog).Launch(p, _gameFolder, _gameExe, AddLine, null, options, "x", "off", "", true,
            extraEnv: new Dictionary<string, string> { ["VICTORY_SKIP_BINK"] = "1", ["VICTORY_BENCH_EXIT_FRAMES"] = "180" });
        _started.Add(process);
        var launched = await LaunchedWithAsync();
        Assert.Contains("VICTORY_SKIP_BINK=1", launched);
        Assert.Contains("VICTORY_BENCH_EXIT_FRAMES=180", launched);
    }

    [AvaloniaFact]
    public async Task Recommended_Off_Leaves_Preset_Out()
    {
        var p = await InstalledAsync();
        p.Recommended["apple"] = new RecommendedPreset { Summary = "test", Env = [new RecommendedSetting { Name = "A_PRESET", Value = "1" }] };
        Launch(p, useRecommended: false, upscaler: "game");
        var launched = await LaunchedWithAsync();
        Assert.DoesNotContain("A_PRESET", launched);
        Assert.Contains("VICTORY_UPSCALER=6", launched);
    }

    [AvaloniaFact]
    public async Task Missing_Game_Folder_Or_Exe_Refuses()
    {
        var p = await InstalledAsync();
        var noFolder = Assert.Throws<InvalidOperationException>(() => Launch(p, folder: "/nowhere/game"));
        Assert.Equal("Game folder not found: /nowhere/game", noFolder.Message);
        var noExe = Assert.Throws<InvalidOperationException>(() => Launch(p, exe: _gameExe + ".gone"));
        Assert.Equal($"Game exe not found: {_gameExe}.gone", noExe.Message);
        Assert.False(File.Exists(_fake.LastLaunch));
    }

    [AvaloniaFact]
    public void Not_Installed_Refuses()
    {
        var p = _fake.Profile(_catalog);
        var e = Assert.Throws<InvalidOperationException>(() => Launch(p));
        Assert.Equal($"{p.Name} is not installed yet.", e.Message);
    }

    [AvaloniaFact]
    public async Task Stop_Kills_The_Game_And_Runs_Wineserver()
    {
        var p = await InstalledAsync();
        var process = Launch(p);
        await LaunchedWithAsync();
        new MacLaunchService(_catalog).Stop(p, process, AddLine);
        Assert.True(process.WaitForExit(5000));
        var prefix = Path.Combine(RunnerService.SourceDir(p), "target", "wineprefix-play");
        Assert.Contains($"killed WINEPREFIX={prefix}", File.ReadAllText(_fake.WineserverLog));
        Assert.Contains("Stopped.", Log);
    }

    [AvaloniaFact]
    public async Task Game_Output_And_Input_Go_Through_The_Log()
    {
        var p = await InstalledAsync();
        var process = Launch(p);
        await LaunchedWithAsync();
        await process.StandardInput.WriteLineAsync("hello");
        await process.StandardInput.FlushAsync();
        var end = DateTime.UtcNow.AddSeconds(10);
        while (!Log.Contains("game got: hello") && DateTime.UtcNow < end) await Task.Delay(50);
        Assert.Contains("fake game started", Log);
        Assert.Contains("game got: hello", Log);
    }

    [Fact]
    public void The_Mac_Stays_Awake_Until_The_Game_Exits()
    {
        var psi = MacLaunchService.KeepAwake(4242);
        Assert.Equal("/usr/bin/caffeinate", psi.FileName);
        Assert.Equal(["-dim", "-w", "4242"], psi.ArgumentList);
        Assert.True(File.Exists(psi.FileName));
    }
}
