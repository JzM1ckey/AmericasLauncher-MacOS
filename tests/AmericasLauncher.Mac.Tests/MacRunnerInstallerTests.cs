// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacRunnerInstallerTests : IDisposable
{
    private readonly FakeRunner _fake = FakeRunner.Create();
    private readonly MacRunnerCatalog _catalog = MacRunnerCatalog.Load();
    private readonly List<string> _log = new();
    private readonly AppConfig _config = new();

    public MacRunnerInstallerTests() => _fake.UseOwnRunnersFolder();

    public void Dispose() => RunnerService.CustomRunnersRoot = "";

    private string Log => string.Join('\n', _log);

    private void AddLine(string line) { lock (_log) _log.Add(line); }

    [AvaloniaFact]
    public async Task Install_Clones_Runs_Setup_And_Marks_Installed()
    {
        var p = _fake.Profile(_catalog);
        var ok = await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, _config, AddLine);
        Assert.True(ok, Log);
        Assert.Contains("First setup builds Wine and takes about an hour. Later updates are much faster.", Log);
        Assert.Contains("fake setup done", Log);
        Assert.Contains($"[ok] {p.Name} is installed.", Log);
        Assert.True(_catalog.IsInstalled(p));
        Assert.False(string.IsNullOrEmpty(_config.InstalledVersions[p.Id]));
    }

    [AvaloniaFact]
    public async Task Failed_Setup_Is_Not_Installed_And_Says_Why()
    {
        File.WriteAllText(Path.Combine(_fake.Control, "setup-exit-code"), "3");
        var p = _fake.Profile(_catalog);
        var ok = await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, _config, AddLine);
        Assert.False(ok);
        Assert.False(_catalog.IsInstalled(p));
        Assert.Contains("[!!] Setup failed (exit code 3). Fix what it says above and press Install again.", Log);
        Assert.False(_config.InstalledVersions.ContainsKey(p.Id));
    }

    [AvaloniaFact]
    public async Task Second_Install_After_Failure_Runs_Setup_Again()
    {
        var installer = new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac());
        var p = _fake.Profile(_catalog);
        File.WriteAllText(Path.Combine(_fake.Control, "setup-exit-code"), "1");
        Assert.False(await installer.InstallOrUpdateAsync(p, _config, AddLine));
        File.Delete(Path.Combine(_fake.Control, "setup-exit-code"));
        Assert.True(await installer.InstallOrUpdateAsync(p, _config, AddLine), Log);
        Assert.True(_catalog.IsInstalled(p));
    }

    [AvaloniaFact]
    public async Task Missing_Prerequisite_Stops_Before_Cloning()
    {
        var notReady = new MacPrerequisites((_, _) => Task.FromResult((1, "")), Path.Combine(_fake.Dir, "nothing"), _ => 0);
        var p = _fake.Profile(_catalog);
        Assert.False(await new MacRunnerInstaller(_catalog, notReady).InstallOrUpdateAsync(p, _config, AddLine));
        Assert.Contains("[!!] Rosetta 2 is missing. Install it with: softwareupdate --install-rosetta", Log);
        Assert.False(Directory.Exists(RunnerService.SourceDir(p)));
    }

    [AvaloniaFact]
    public async Task Cancel_Stops_Setup_And_Returns_False()
    {
        File.WriteAllText(Path.Combine(_fake.Control, "setup-sleep"), "30");
        var p = _fake.Profile(_catalog);
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        var started = DateTime.UtcNow;
        var ok = await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, _config, AddLine, cts.Token);
        Assert.False(ok);
        Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(20));
        Assert.False(_catalog.IsInstalled(p));
        Assert.Contains("Cancelled.", Log);
    }
}
