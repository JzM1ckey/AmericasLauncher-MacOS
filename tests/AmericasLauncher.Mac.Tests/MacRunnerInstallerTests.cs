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

    [Fact]
    public async Task Setup_Prompts_Are_Confirmed_In_A_Pseudo_Terminal()
    {
        var dir = Directory.CreateTempSubdirectory("al-setup-prompts-");
        try
        {
            var script = Path.Combine(dir.FullName, "prompt.sh");
            File.WriteAllText(script, """
                #!/bin/zsh
                [[ -t 0 ]] || { echo "no terminal"; exit 1; }
                [[ "$1" == "/Games/My Game" ]] || { echo "bad game folder: $1"; exit 1; }
                [[ "$2" == "two words" ]] || { echo "bad argument: $2"; exit 1; }
                printf 'Download the SHA-256 pinned compiler? [y/N] '
                read -r answer
                echo "answer=$answer"
                [[ "$answer" == "y" ]] || exit 1
                printf 'Drag a file or folder here, or paste its path (Return to quit) > '
                read -r path
                echo "path=$path"
                [[ -z "$path" ]] || exit 1
                """);
            File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            var log = new List<string>();
            var code = await MacRunnerInstaller.RunWithSetupPromptsAsync("./prompt.sh \"{gameFolder}\" \"two words\"", dir.FullName,
                line => { lock (log) log.Add(line); }, CancellationToken.None,
                new Dictionary<string, string?> { ["PATH"] = MacShell.CurrentPath(), ["AL_GAME_FOLDER"] = "/Games/My Game" });
            Assert.Equal(0, code);
            Assert.Contains("answer=y", log);
            Assert.Contains("path=", log);
        }
        finally { dir.Delete(recursive: true); }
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

    private static string ShaderCacheOf(string exe)
    {
        var dir = Path.Combine(MacShaderCache.Root, exe);
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "shaders.cache"), new string('x', 4096));
        return dir;
    }

    [AvaloniaFact]
    public async Task A_New_Build_Clears_D3DMetals_Stale_Shader_Cache_For_Its_Exe()
    {
        var cache = ShaderCacheOf("victory.exe");
        var other = ShaderCacheOf("SomeOtherGame.exe");
        var p = _fake.Profile(_catalog);
        _config.InstalledVersions[p.Id] = "an older build";
        Assert.True(await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, _config, AddLine), Log);
        Assert.False(Directory.Exists(cache));
        Assert.True(Directory.Exists(other));   // other games' caches are left alone
        Assert.Contains("Cleared D3DMetal's shader cache for victory.exe", Log);
    }

    [AvaloniaFact]
    public async Task Building_The_Same_Version_Again_Keeps_The_Shader_Cache()
    {
        var installer = new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac());
        var p = _fake.Profile(_catalog);
        Assert.True(await installer.InstallOrUpdateAsync(p, _config, AddLine), Log);
        var cache = ShaderCacheOf("victory.exe");
        Assert.True(await installer.BuildAsync(p, _config, AddLine), Log);
        Assert.True(Directory.Exists(cache));
    }

    [Fact]
    public void Tests_Never_Touch_The_Real_Shader_Cache() =>
        Assert.StartsWith(TestAppBuilder.Home, MacShaderCache.Root);
}
