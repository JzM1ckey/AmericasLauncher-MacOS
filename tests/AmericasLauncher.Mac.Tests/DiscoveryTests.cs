// SPDX-License-Identifier: GPL-3.0-only
using AmericasLauncher.Mac;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using AmericasLauncher.Models;

namespace AmericasLauncher.Tests;

public class DiscoveryTests
{
    [Theory]
    [InlineData("Apple M5 Pro", 24, "27.2.1", "vodka-macos")]
    [InlineData("Apple M3", 24, "27.0", "vodka-macos")]
    [InlineData("Apple M2 Max", 64, "27.0", "macbox")]
    [InlineData("Apple M5 Pro", 24, "26.0", "macbox")]
    [InlineData("Apple M4", 18, "27.0", "winmac-16gb")]
    [InlineData("Apple M4", 16, "27.0", "winmac-16gb")]
    [InlineData("", 24, "", "macbox")]
    public void Recommendation(string chip, int gb, string system, string id) =>
        Assert.Equal(id, MainWindow.SuggestRunner(chip, (long)gb << 30, system));

    [AvaloniaFact]
    public void Home_shortcut_selects_Vodka_without_replacing_saved_setup()
    {
        TestAppBuilder.ResetConfig("""{ "OneClickRunnerId": "macbox" }""");
        var w = new MainWindow();
        w.Show();
        Assert.Contains("MacBox GDK", w.FindControl<TextBlock>("OneClickInfoText")!.Text);
        var button = w.FindControl<Button>("HomeVodka")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal("vodka-macos", ((RunnerProfile)w.FindControl<ListBox>("RunnerBox")!.SelectedItem!).Id);
        Assert.Contains("MacBox GDK", w.FindControl<TextBlock>("OneClickInfoText")!.Text);
        w.Close();
    }

    [Fact]
    public void Uses_catalog_layouts_and_never_descends_into_links()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var catalog = MacRunnerCatalog.Load();
            var layouts = catalog.Profiles.Where(p => !p.Id.StartsWith("custom"))
                .Select(p => new FolderDiscovery.Layout(p.Id, p.Exe, catalog.Extras(p).BuiltFile)).ToArray();
            var scan = root.CreateSubdirectory("chosen").FullName;
            void Touch(string file)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllText(file,"fixture");
            }
            foreach (var layout in layouts)
            {
                var dir = Path.Combine(scan,layout.Id);
                Touch(Path.Combine(dir,layout.Script));
                Touch(Path.Combine(dir,layout.Binary));
            }
            foreach (var f in new[]{"game_scarlett_master.exe","sixm.dll","sixm_host.dll","ViceHook.dll","vimp.asi"})
                Touch(Path.Combine(scan,f));
            var outside = root.CreateSubdirectory("outside").FullName;
            Touch(Path.Combine(outside,"game_scarlett_master.exe"));
            Directory.CreateSymbolicLink(Path.Combine(scan,"other"),outside);
            Directory.CreateSymbolicLink(Path.Combine(scan,"loop"),scan);
            var linked = Path.Combine(scan,"partial");
            Touch(Path.Combine(linked,"tools/macos/run.sh"));
            Directory.CreateSymbolicLink(Path.Combine(linked,"target"), Path.Combine(scan,"macbox","target"));
            var report = FolderDiscovery.Scan(scan, layouts, CancellationToken.None);
            Assert.Single(report.Hits, h => h.Kind == "Game");
            Assert.Single(report.Hits, h => h.Kind == "VI:MP");
            Assert.Single(report.Hits, h => h.Kind == "SixM");
            Assert.DoesNotContain(report.Hits,h => h.Path == linked);
            foreach (var layout in layouts)
                Assert.Contains(report.Hits, h => h.Path == Path.Combine(scan,layout.Id) && h.Runners.Contains(layout.Id));
            Assert.Equal(3, report.Hits.Single(h => h.Path == Path.Combine(scan,"macbox")).Runners.Length);
            Assert.Throws<OperationCanceledException>(() => FolderDiscovery.Scan(scan,layouts,new CancellationToken(true)));
        }
        finally {root.Delete(true);}
    }
}
