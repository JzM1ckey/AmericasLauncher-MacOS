// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>CrossOver 26.3 and Preview 27 ship lib/wine/x86_64-unix/wine instead of bin/wineloader; Vodka's
/// setup.py and env.sh still require bin/wineloader in a CrossOver bundle.</summary>
public class MacCrossOverCompatTests : IDisposable
{
    private readonly string _root = Path.Combine(TestAppBuilder.Home, "crossover-compat-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly string _apps;
    private readonly string _home;

    public MacCrossOverCompatTests()
    {
        _apps = Path.Combine(_root, "Applications");
        _home = Path.Combine(_root, "home");
        Directory.CreateDirectory(_apps);
        Directory.CreateDirectory(_home);
    }

    public void Dispose()
    {
        RunnerService.CustomRunnersRoot = "";
        try { if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true); } catch { /* best effort */ }
    }

    /// <summary>A fake CrossOver bundle. "hosted" is CrossOver 26.3's CrossOver-Hosted Application layout with an
    /// empty bin; otherwise the commands are in bin like Preview 27. "loader" adds the old bin/wineloader.</summary>
    private (string App, string Cx, string RealLoader) MakeApp(
        string appName, string cxName, bool hosted = false, bool loader = false, bool lib64Gptk = false)
    {
        var cx = Path.Combine(_apps, appName + ".app", "Contents", "SharedSupport", cxName);
        Directory.CreateDirectory(cx);
        File.WriteAllText(Path.Combine(cx, "README"), "CrossOver");
        var commands = hosted ? Path.Combine(cx, "CrossOver-Hosted Application") : Path.Combine(cx, "bin");
        Directory.CreateDirectory(Path.Combine(cx, "bin"));
        Exe(Path.Combine(commands, "wine"));
        Exe(Path.Combine(commands, "wineserver"));
        if (hosted) Exe(Path.Combine(commands, "wineloader"));
        var realLoader = Path.Combine(cx, "lib", "wine", "x86_64-unix", "wine");
        Exe(realLoader);
        Directory.CreateDirectory(Path.Combine(cx, "lib", "apple_gptk"));
        if (lib64Gptk) Directory.CreateDirectory(Path.Combine(cx, "lib64", "apple_gptk"));
        if (loader) Exe(Path.Combine(cx, "bin", "wineloader"));
        return (Path.Combine(_apps, appName + ".app"), cx, realLoader);
    }

    private static void Exe(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "#!/bin/sh\nexit 0\n");
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }

    private static void SaveWine(string home, string wine)
    {
        Directory.CreateDirectory(home);
        File.WriteAllText(Path.Combine(home, "launcher.json"), $$"""{"wine": "{{wine}}"}""");
    }

    [Fact]
    public void Preview_Without_WinLoader_Gets_A_Cached_Layout_With_The_Real_Loader()
    {
        var (_, cx, realLoader) = MakeApp("CrossOver Preview", "CrossOver");
        var lp = Path.Combine(cx, "bin", "wine");
        SaveWine(_home, lp);
        var log = new List<string>();

        var wine = new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source"), null, log.Add);

        Assert.NotNull(wine);
        Assert.StartsWith(Path.Combine(_home, "crossover-compat") + Path.DirectorySeparatorChar, wine);
        Assert.True(File.Exists(wine));
        Assert.True(File.Exists(Path.Combine(cx, "bin", "wine")));
        Assert.False(File.Exists(Path.Combine(cx, "bin", "wineloader")));   // the signed app is untouched
        var overlayCx = Path.GetDirectoryName(Path.GetDirectoryName(wine))!;
        Assert.Equal(realLoader, new FileInfo(Path.Combine(overlayCx, "bin", "wineloader")).LinkTarget);
        Assert.Equal(Path.Combine(cx, "README"), new FileInfo(Path.Combine(overlayCx, "README")).LinkTarget);
        Assert.Equal(Path.Combine(cx, "lib"), new DirectoryInfo(Path.Combine(overlayCx, "lib")).LinkTarget);
        Assert.Equal(Path.Combine(cx, "bin", "wineserver"), new FileInfo(Path.Combine(overlayCx, "bin", "wineserver")).LinkTarget);
        Assert.Contains("using its real loader through a cached layout", string.Join('\n', log));

        // Second run reuses the same layout.
        Assert.Equal(wine, new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source")));
        var keyDir = Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(overlayCx!)!)!)!)!;
        Assert.DoesNotContain(Directory.EnumerateDirectories(keyDir), d => Path.GetFileName(d).StartsWith(".tmp-", StringComparison.Ordinal));
    }

    [Fact]
    public void CrossOver_With_WinLoader_Is_Left_Alone()
    {
        var (_, cx, _) = MakeApp("CrossOver", "CrossOver", loader: true);
        SaveWine(_home, Path.Combine(cx, "bin", "wine"));

        var wine = new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source"));

        Assert.Null(wine);
        Assert.False(Directory.Exists(Path.Combine(_home, "crossover-compat")));
    }

    [Fact]
    public void CrossOver_Preview_App_And_Inner_Preview_Name_Are_Supported()
    {
        var (_, cx, realLoader) = MakeApp("CrossOver Preview", "CrossOver Preview");
        SaveWine(_home, Path.Combine(cx, "bin", "wine"));

        var wine = new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source"));

        Assert.NotNull(wine);
        Assert.Contains(Path.Combine("SharedSupport", "CrossOver Preview", "bin", "wine"), wine);
        var overlayCx = Path.GetDirectoryName(Path.GetDirectoryName(wine))!;
        Assert.Equal(realLoader, new FileInfo(Path.Combine(overlayCx, "bin", "wineloader")).LinkTarget);
    }

    [Fact]
    public void Saved_Preview_Choice_Wins_Over_Default_Stable_CrossOver()
    {
        MakeApp("CrossOver", "CrossOver", loader: true);
        var (_, previewCx, _) = MakeApp("CrossOver Preview", "CrossOver");
        SaveWine(_home, Path.Combine(previewCx, "bin", "wine"));

        var wine = new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source"));

        Assert.NotNull(wine);
        var overlayCx = Path.GetDirectoryName(Path.GetDirectoryName(wine))!;
        Assert.Equal(Path.Combine(previewCx, "lib"), new DirectoryInfo(Path.Combine(overlayCx, "lib")).LinkTarget);
    }

    [Fact]
    public void Stable_CrossOver_Hosted_Application_Layout_Is_Supported()
    {
        var (_, cx, realLoader) = MakeApp("CrossOver", "CrossOver", hosted: true, lib64Gptk: true);

        // With no saved launcher.json, the default /Applications/CrossOver.app is used.
        var wine = new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source"));

        Assert.NotNull(wine);
        var overlayCx = Path.GetDirectoryName(Path.GetDirectoryName(wine))!;
        Assert.Equal(Path.Combine(cx, "CrossOver-Hosted Application", "wine"),
            new FileInfo(Path.Combine(overlayCx, "bin", "wine")).LinkTarget);
        Assert.Equal(Path.Combine(cx, "CrossOver-Hosted Application", "wineserver"),
            new FileInfo(Path.Combine(overlayCx, "bin", "wineserver")).LinkTarget);
        Assert.Equal(realLoader, new FileInfo(Path.Combine(overlayCx, "bin", "wineloader")).LinkTarget);
        Assert.Equal(Path.Combine(cx, "lib64"), new DirectoryInfo(Path.Combine(overlayCx, "lib64")).LinkTarget);
    }

    [Fact]
    public void Standalone_Wine_Is_Not_Changed()
    {
        var wineFile = Path.Combine(_root, "Standalone", "bin", "wine");
        Exe(wineFile);
        SaveWine(_home, wineFile);

        Assert.Null(new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source")));
        Assert.False(Directory.Exists(Path.Combine(_home, "crossover-compat")));
    }

    [Fact]
    public void Built_Local_Wine_Stays_Preferred_Over_Installed_CrossOver()
    {
        MakeApp("CrossOver Preview", "CrossOver");
        var source = Path.Combine(_root, "source");
        Exe(Path.Combine(source, "target", "wine-cx", "bin", "wine"));

        Assert.Null(new MacCrossOverCompat(_apps, _home).WineOverride(source));
        Assert.False(Directory.Exists(Path.Combine(_home, "crossover-compat")));
    }

    [Fact]
    public void Existing_Wine_Variable_Is_Respected()
    {
        MakeApp("CrossOver Preview", "CrossOver");

        Assert.Null(new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source"), "/custom/wine"));
        Assert.False(Directory.Exists(Path.Combine(_home, "crossover-compat")));
    }

    [Fact]
    public void A_Removed_Cached_Layout_Is_Rebuilt_From_The_Default_CrossOver_App()
    {
        var (_, cx, _) = MakeApp("CrossOver Preview", "CrossOver");
        var oldOverlay = Path.Combine(_home, "crossover-compat", "gone", "CrossOver.app", "Contents", "SharedSupport", "CrossOver", "bin", "wine");
        SaveWine(_home, oldOverlay);

        var wine = new MacCrossOverCompat(_apps, _home).WineOverride(Path.Combine(_root, "source"));

        Assert.NotNull(wine);
        Assert.True(File.Exists(wine));
        Assert.Equal(Path.Combine(cx, "lib"), new DirectoryInfo(Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(wine))!, "lib")).LinkTarget);
    }

    [Fact]
    public async Task Installer_Passes_The_Compatible_Wine_To_Vodka_Setup()
    {
        RunnerService.CustomRunnersRoot = Path.Combine(_root, "runners");
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(x => x.Id == "vodka-macos");
        var (_, cx, _) = MakeApp("CrossOver Preview", "CrossOver");
        SaveWine(_home, Path.Combine(cx, "bin", "wine"));
        var source = RunnerService.SourceDir(p);
        Directory.CreateDirectory(Path.Combine(source, ".git"));
        var output = Path.Combine(_root, "setup-env.txt");
        var script = Path.Combine(source, "start-macos.sh");
        File.WriteAllText(script, $$"""
            #!/bin/zsh
            print "WINE=$WINE" > "{{output}}"
            print "GAME=$2" >> "{{output}}"
            mkdir -p target/x86_64-pc-windows-gnullvm/macdev
            echo exe > target/x86_64-pc-windows-gnullvm/macdev/vodka.exe
            """);
        File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

        var log = new List<string>();
        var ok = await new MacRunnerInstaller(catalog, FakeRunner.ReadyMac(), null,
            new MacCrossOverCompat(_apps, _home)).BuildAsync(p, new AppConfig { GameFolder = "/Games/My Test" },
            line => { lock (log) log.Add(line); }, TestContext.Current.CancellationToken);

        Assert.True(ok, string.Join('\n', log));
        var env = File.ReadAllText(output);
        Assert.Contains($"WINE={Path.Combine(_home, "crossover-compat")}", env);
        Assert.Contains("GAME=/Games/My Test", env);
    }

    [Fact]
    public async Task Launch_Passes_The_Compatible_Wine_To_Vodka()
    {
        RunnerService.CustomRunnersRoot = Path.Combine(_root, "runners");
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(x => x.Id == "vodka-macos");
        var (_, cx, _) = MakeApp("CrossOver Preview", "CrossOver");
        SaveWine(_home, Path.Combine(cx, "bin", "wine"));
        var source = RunnerService.SourceDir(p);
        Directory.CreateDirectory(Path.Combine(source, "target", "x86_64-pc-windows-gnullvm", "macdev"));
        File.WriteAllText(Path.Combine(source, catalog.Extras(p).BuiltFile), "exe");
        var output = Path.Combine(_root, "launch-env.txt");
        var script = Path.Combine(source, "start-macos.sh");
        File.WriteAllText(script, $$"""
            #!/bin/zsh
            print "WINE=$WINE" > "{{output}}"
            print "ARGS=$*" >> "{{output}}"
            """);
        File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        var gameFolder = Path.Combine(_root, "Game Folder");
        Directory.CreateDirectory(gameFolder);
        var gameExe = Path.Combine(gameFolder, "game.exe");
        File.WriteAllText(gameExe, "");
        var log = new List<string>();

        using var process = new MacLaunchService(catalog, new MacCrossOverCompat(_apps, _home))
            .Launch(p, gameFolder, gameExe, line => { lock (log) log.Add(line); }, null,
                new RunnerLaunchOptions(), "s", "off", "", true);
        var end = DateTime.UtcNow.AddSeconds(10);
        while (!File.Exists(output) && DateTime.UtcNow < end) await Task.Delay(25, TestContext.Current.CancellationToken);
        Assert.True(process.WaitForExit(5000), string.Join('\n', log));
        var env = File.ReadAllText(output);
        Assert.Contains($"WINE={Path.Combine(_home, "crossover-compat")}", env);
        Assert.Contains($"ARGS=--console series-s {gameFolder}", env);
    }

    [Fact]
    public async Task Launch_Respects_An_Explicit_Wine_Launch_Option()
    {
        RunnerService.CustomRunnersRoot = Path.Combine(_root, "runners");
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(x => x.Id == "vodka-macos");
        MakeApp("CrossOver Preview", "CrossOver");
        var source = RunnerService.SourceDir(p);
        Directory.CreateDirectory(Path.Combine(source, "target", "x86_64-pc-windows-gnullvm", "macdev"));
        File.WriteAllText(Path.Combine(source, catalog.Extras(p).BuiltFile), "exe");
        var output = Path.Combine(_root, "launch-env.txt");
        var script = Path.Combine(source, "start-macos.sh");
        File.WriteAllText(script, $$"""
            #!/bin/zsh
            print "WINE=$WINE" > "{{output}}"
            """);
        File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        var gameFolder = Path.Combine(_root, "Game Folder");
        Directory.CreateDirectory(gameFolder);
        var gameExe = Path.Combine(gameFolder, "game.exe");
        File.WriteAllText(gameExe, "");
        var options = new RunnerLaunchOptions { Env = new() { ["WINE"] = "/custom/wine" } };

        using var process = new MacLaunchService(catalog, new MacCrossOverCompat(_apps, _home))
            .Launch(p, gameFolder, gameExe, _ => { }, null, options, "s", "off", "", true);
        var end = DateTime.UtcNow.AddSeconds(10);
        while (!File.Exists(output) && DateTime.UtcNow < end) await Task.Delay(25, TestContext.Current.CancellationToken);
        Assert.True(process.WaitForExit(5000));
        Assert.Contains("WINE=/custom/wine", File.ReadAllText(output));
        Assert.False(Directory.Exists(Path.Combine(_home, "crossover-compat")));
    }

    [Fact]
    public async Task Launch_Respects_An_Explicit_Wine_Argument()
    {
        RunnerService.CustomRunnersRoot = Path.Combine(_root, "runners");
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(x => x.Id == "vodka-macos");
        MakeApp("CrossOver Preview", "CrossOver");
        var source = RunnerService.SourceDir(p);
        Directory.CreateDirectory(Path.Combine(source, "target", "x86_64-pc-windows-gnullvm", "macdev"));
        File.WriteAllText(Path.Combine(source, catalog.Extras(p).BuiltFile), "exe");
        var output = Path.Combine(_root, "launch-env.txt");
        var script = Path.Combine(source, "start-macos.sh");
        File.WriteAllText(script, $$"""
            #!/bin/zsh
            print "WINE=${WINE:-unset}" > "{{output}}"
            print "ARGS=$*" >> "{{output}}"
            """);
        File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        var gameFolder = Path.Combine(_root, "Game Folder");
        Directory.CreateDirectory(gameFolder);
        var gameExe = Path.Combine(gameFolder, "game.exe");
        File.WriteAllText(gameExe, "");
        var options = new RunnerLaunchOptions { ExtraArgs = "--wine /custom/wine" };

        using var process = new MacLaunchService(catalog, new MacCrossOverCompat(_apps, _home))
            .Launch(p, gameFolder, gameExe, _ => { }, null, options, "s", "off", "", true);
        var end = DateTime.UtcNow.AddSeconds(10);
        while (!File.Exists(output) && DateTime.UtcNow < end) await Task.Delay(25, TestContext.Current.CancellationToken);
        Assert.True(process.WaitForExit(5000));
        var env = File.ReadAllText(output);
        Assert.Contains("WINE=unset", env);
        Assert.Contains("--wine /custom/wine", env);
        Assert.False(Directory.Exists(Path.Combine(_home, "crossover-compat")));
    }
}
