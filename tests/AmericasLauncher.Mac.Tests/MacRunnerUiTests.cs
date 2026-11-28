// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>The Launch page driving the fake runner through Custom Runner 1.</summary>
public class MacRunnerUiTests : IDisposable
{
    private readonly FakeRunner _fake = FakeRunner.Create();
    private readonly MainWindow _w;
    private readonly string _gameExe;

    public MacRunnerUiTests()
    {
        var game = Path.Combine(_fake.Dir, "Game");
        Directory.CreateDirectory(game);
        _gameExe = Path.Combine(game, "game.exe");
        File.WriteAllText(_gameExe, "");
        TestAppBuilder.ResetConfig($$"""
            { "CustomRunnersDir": "{{Path.Combine(_fake.Dir, "runners")}}", "CustomRunnerGitUrl": "{{_fake.GitUrl}}",
              "GameFolder": "{{game}}", "GameExe": "{{_gameExe}}", "SelectedRunnerId": "custom", "ReviewBeforeBuild": false }
            """);
        _w = new MainWindow { Prerequisites = FakeRunner.ReadyMac(), ConfirmLaunchAsync = () => Task.FromResult(true) };
        _w.Show();
    }

    public void Dispose()
    {
        try { _w.StopRunningGame(); } catch { }
        _w.Close();
        RunnerService.CustomRunnersRoot = "";
    }

    private T Get<T>(string name) where T : Control => _w.FindControl<T>(name)!;
    private RunnerProfile Custom => _w.VisibleRunners.First(p => p.Id == "custom");
    private string LogText { get { _w.FlushLog(); return Get<TextBox>("LogBox").Text ?? ""; } }

    private void Click(string button) => Get<Button>(button).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private async Task OperationDoneAsync()
    {
        var end = DateTime.UtcNow.AddSeconds(60);
        while (_w.CurrentOperation is { IsCompleted: false } && DateTime.UtcNow < end)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(20);
        }
        Dispatcher.UIThread.RunJobs();
    }

    private async Task UntilAsync(Func<bool> done, int seconds = 20)
    {
        var end = DateTime.UtcNow.AddSeconds(seconds);
        while (!done() && DateTime.UtcNow < end) { Dispatcher.UIThread.RunJobs(); await Task.Delay(20); }
    }

    private async Task InstallAsync()
    {
        Click("InstallButton");
        await OperationDoneAsync();
    }

    [AvaloniaFact]
    public async Task Install_Button_Installs_The_Fake_Runner()
    {
        await InstallAsync();
        Assert.Contains("fake setup done", LogText);
        Assert.Contains("Done. You can launch the game now.", LogText);
        await UntilAsync(() => Custom.HealthState == RunnerHealthState.UpToDate);
        Assert.Equal(RunnerHealthState.UpToDate, Custom.HealthState);
        await UntilAsync(() => Get<TextBlock>("StatusText").Text == "Up to date");
        Assert.Equal("Up to date", Get<TextBlock>("StatusText").Text);
        Assert.True(Get<Button>("LaunchButton").IsEnabled);
        Assert.True(Get<ListBox>("RunnerBox").IsEnabled);
    }

    [AvaloniaFact]
    public async Task Failed_Install_Unlocks_The_Page()
    {
        File.WriteAllText(Path.Combine(_fake.Control, "setup-exit-code"), "1");
        await InstallAsync();
        Assert.Contains("Setup did not finish. Check the messages above.", LogText);
        Assert.Equal(RunnerHealthState.NotInstalled, Custom.HealthState);
        Assert.True(Get<ListBox>("RunnerBox").IsEnabled);
        Assert.True(Get<Button>("InstallButton").IsEnabled);
        Assert.Equal("Install / Update", Get<Button>("InstallButton").Content);
        Assert.False(Get<ProgressBar>("Progress").IsIndeterminate);
    }

    [AvaloniaFact]
    public async Task Install_Can_Be_Cancelled()
    {
        File.WriteAllText(Path.Combine(_fake.Control, "setup-sleep"), "30");
        Click("InstallButton");
        await UntilAsync(() => LogText.Contains("fake setup"));
        Assert.Equal("■  Cancel", Get<Button>("InstallButton").Content);
        Click("InstallButton");
        await OperationDoneAsync();
        Assert.Contains("Cancelled.", LogText);
        Assert.Equal("Install / Update", Get<Button>("InstallButton").Content);
        Assert.Equal(RunnerHealthState.NotInstalled, Custom.HealthState);
    }

    [AvaloniaFact]
    public async Task Launch_Then_Stop_Returns_To_Launch_Game()
    {
        await InstallAsync();
        Click("LaunchButton");
        await UntilAsync(() => LogText.Contains("fake game started"));
        Assert.Contains("Started.", LogText);
        Assert.Equal("■  Stop Game", Get<Button>("LaunchButton").Content);
        Assert.False(Get<ListBox>("RunnerBox").IsEnabled);

        Click("LaunchButton");
        await UntilAsync(() => (string?)Get<Button>("LaunchButton").Content == "▶  Launch Game");
        Assert.Equal("▶  Launch Game", Get<Button>("LaunchButton").Content);
        Assert.Contains("Stopped.", LogText);
        Assert.True(Get<ListBox>("RunnerBox").IsEnabled);
    }

    [AvaloniaFact]
    public async Task Log_Input_Reaches_The_Running_Game()
    {
        await InstallAsync();
        Click("LaunchButton");
        await UntilAsync(() => LogText.Contains("fake game started"));
        Get<TextBox>("LogInputBox").Text = "hi there";
        Click("LogInputSendButton");
        await UntilAsync(() => LogText.Contains("game got: hi there"));
        Assert.Contains("game got: hi there", LogText);
    }

    [AvaloniaFact]
    public async Task Launch_Without_Install_Says_What_To_Do()
    {
        Click("LaunchButton");
        await OperationDoneAsync();
        Assert.Contains("Click 'Install / Update' first.", LogText);
        Assert.Equal("▶  Launch Game", Get<Button>("LaunchButton").Content);
    }
}
