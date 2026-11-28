// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;

namespace AmericasLauncher.Tests;

/// <summary>
/// Renders every page to a PNG for a visual check against docs/images. Runs only when
/// SCREENSHOT_DIR is set (dotnet test -e SCREENSHOT_DIR=/some/folder); otherwise it does nothing.
/// </summary>
public class ScreenshotTests
{
    [AvaloniaFact]
    public async Task Render_Every_Page()
    {
        var dir = Environment.GetEnvironmentVariable("SCREENSHOT_DIR");
        if (string.IsNullOrEmpty(dir)) return;
        Directory.CreateDirectory(dir);

        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        foreach (var page in new[] { "LaunchView", "HomeView", "PortStatusView", "RunnersView", "SettingsView" })
        {
            w.ShowPage(page);
            if (page == "HomeView") w.FindControl<Expander>("ReleaseNotesExpander")!.IsExpanded = true;
            if (page == "PortStatusView")   // wait for its data (built-in in tests) before taking the picture
            {
                var end = DateTime.UtcNow.AddSeconds(15);
                while (w.FindControl<TextBlock>("PortUpdatedText")!.Text == "Loading..." && DateTime.UtcNow < end)
                {
                    Dispatcher.UIThread.RunJobs();
                    await Task.Delay(20);
                }
            }
            for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
            using var png = File.Create(Path.Combine(dir, page + ".png"));
#pragma warning disable CS0618   // Save(Stream): the new overload only adds encoder options, PNG defaults are fine
            w.CaptureRenderedFrame()!.Save(png);
#pragma warning restore CS0618
        }
        w.Close();
    }
}
