// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>Tests for the findings of the stage 2 branch review.</summary>
public class Stage2ReviewTests : IDisposable
{
    private readonly FakeRunner _fake = FakeRunner.Create();
    private readonly List<string> _log = new();

    public Stage2ReviewTests() => _fake.UseOwnRunnersFolder();
    public void Dispose() => RunnerService.CustomRunnersRoot = "";
    private void AddLine(string l) { lock (_log) _log.Add(l); }

    [Fact]
    public void Homebrew_Is_Added_To_A_Finder_Style_Path()
    {
        var path = MacShell.PathWithHomebrew("/usr/bin:/bin:/usr/sbin:/sbin");
        Assert.StartsWith("/opt/homebrew/bin:/opt/homebrew/sbin:/usr/local/bin:", path);
        Assert.EndsWith("/usr/bin:/bin:/usr/sbin:/sbin", path);
        Assert.Equal(path, MacShell.PathWithHomebrew(path));   // not added twice
    }

    [AvaloniaFact]
    public async Task Setup_Sees_Homebrew_When_The_App_Was_Opened_From_Finder()
    {
        var saved = Environment.GetEnvironmentVariable("PATH");
        Environment.SetEnvironmentVariable("PATH", "/usr/bin:/bin:/usr/sbin:/sbin");   // what Finder gives an app
        try
        {
            var catalog = MacRunnerCatalog.Load();
            Assert.True(await new MacRunnerInstaller(catalog, FakeRunner.ReadyMac())
                .InstallOrUpdateAsync(_fake.Profile(catalog), new AppConfig(), AddLine), string.Join('\n', _log));
            Assert.Contains(_log, l => l.StartsWith("setup PATH=") && l.Contains("/opt/homebrew/bin"));
        }
        finally { Environment.SetEnvironmentVariable("PATH", saved); }
    }

    [Fact]
    public async Task Toolkit_Is_Not_Needed_Once_D3DMetal_Is_Installed()
    {
        var root = Path.Combine(Path.GetTempPath(), "al-d3d-" + Guid.NewGuid().ToString("N"));
        var source = Path.Combine(root, "source");
        var checks = new MacPrerequisites((_, _) => Task.FromResult((0, "")), Path.Combine(root, "Downloads"), _ => long.MaxValue);
        Assert.Single(await checks.ProblemsAsync(["gptk"], source));
        Directory.CreateDirectory(Path.Combine(source, "target", "wine-cx", "lib", "external", "D3DMetal.framework"));
        Assert.Empty(await checks.ProblemsAsync(["gptk"], source));
    }

    [AvaloniaFact]
    public async Task Closing_During_Install_Stops_Setup_Before_The_Window_Goes()
    {
        var game = Path.Combine(_fake.Dir, "Game");
        TestAppBuilder.ResetConfig($$"""
            { "CustomRunnersDir": "{{Path.Combine(_fake.Dir, "runners")}}", "CustomRunnerGitUrl": "{{_fake.GitUrl}}",
              "SelectedRunnerId": "custom", "ReviewBeforeBuild": false }
            """);
        File.WriteAllText(Path.Combine(_fake.Control, "setup-sleep"), "60");
        var w = new MainWindow { Prerequisites = FakeRunner.ReadyMac() };
        var closed = false;
        w.Closed += (_, _) => closed = true;
        w.Show();
        w.FindControl<Avalonia.Controls.Button>("InstallButton")!.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));

        var pidFile = Path.Combine(_fake.Control, "setup-pid");
        var end = DateTime.UtcNow.AddSeconds(20);
        while (!File.Exists(pidFile) && DateTime.UtcNow < end) { Dispatcher.UIThread.RunJobs(); await Task.Delay(20); }
        var pid = int.Parse(File.ReadAllText(pidFile).Trim());

        w.Close();
        Assert.False(closed);   // waits for the cancelled setup to end first
        end = DateTime.UtcNow.AddSeconds(20);
        while (!closed && DateTime.UtcNow < end) { Dispatcher.UIThread.RunJobs(); await Task.Delay(20); }
        Assert.True(closed);
        Assert.False(IsRunning(pid));
    }

    private static bool IsRunning(int pid)
    {
        try { return !Process.GetProcessById(pid).HasExited; }
        catch (ArgumentException) { return false; }
    }
}
