// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>Tests for the findings of the final branch review.</summary>
public class FinalReviewTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    [Theory]
    [InlineData("https://github.com/someone/runner.git", "https://github.com/someone/runner")]
    [InlineData("https://github.com/someone/runner", "https://github.com/someone/runner")]
    [InlineData("github.com/someone/runner", null)]
    [InlineData("not a url", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void Runner_Repo_Address_Is_Checked_Before_Opening(string? gitUrl, string? expected)
    {
        Assert.Equal(expected, MainWindow.RunnerRepoUri(gitUrl)?.AbsoluteUri.TrimEnd('/'));
    }

    [AvaloniaFact]
    public void Cool_Start_Keeps_Folders_The_User_Picked()
    {
        var games = Path.Combine(TestAppBuilder.Home, "Games");
        var cache = Path.Combine(TestAppBuilder.Home, "MyCache");
        Directory.CreateDirectory(Path.Combine(games, "sources", "xcl"));
        File.WriteAllText(Path.Combine(games, "keep.txt"), "mine");
        File.WriteAllText(Path.Combine(games, "sources", "xcl", "built.bin"), "runner");
        Directory.CreateDirectory(cache);
        File.WriteAllText(Path.Combine(cache, "keep.txt"), "mine");

        var w = Open($$"""{ "CustomRunnersDir": "{{games}}", "CustomCacheDir": "{{cache}}" }""");
        w.CoolStartReset();

        Assert.True(File.Exists(Path.Combine(games, "keep.txt")));
        Assert.True(File.Exists(Path.Combine(cache, "keep.txt")));
        Assert.False(Directory.Exists(Path.Combine(games, "sources")));   // the runners the launcher put there are gone
        Assert.Equal("", new ConfigService().Load().CustomRunnersDir);
        w.Close();
    }

    [AvaloniaFact]
    public void Title_Bar_Drags_The_Window()
    {
        var w = Open();
        var bar = w.FindControl<Border>("TitleBarBorder")!;
        Assert.Equal(WindowDecorationsElementRole.TitleBar, WindowDecorationProperties.GetElementRole(bar));
        Assert.True(bar.IsHitTestVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void Failing_Main_Window_Shows_The_Error_And_Exits_With_1()
    {
        int? exitCode = null;
        var window = App.CreateMainWindow(() => throw new InvalidOperationException("broken start"), code => exitCode = code);
        Assert.IsType<MessageDialog>(window);
        Assert.Equal("Americas Launcher crashed", window.Title);
        Assert.Contains("broken start", File.ReadAllText(CrashReporter.CrashLogPath));
        window.Show();
        window.Close();
        Assert.Equal(1, exitCode);
    }

    [AvaloniaFact]
    public void Working_Main_Window_Is_Returned_As_Is()
    {
        var made = new Window();
        Assert.Same(made, App.CreateMainWindow(() => made, _ => throw new Exception("must not exit")));
    }
}
