// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

/// <summary>WinMac's optional native ARM64 Wine is a second add-on beside FSR 4, set up from the runner page's menu.</summary>
public class WinMacArm64ToolTests
{
    [Fact]
    public void WinMac_Has_FSR_4_First_And_Native_ARM64_Wine_Second()
    {
        var catalog = MacRunnerCatalog.Load();
        var winmac = catalog.Profiles.First(x => x.Id == "winmac");
        var tools = catalog.Extras(winmac).Tools;
        Assert.Equal(["Install FSR 4", "Install native ARM64 Wine"], tools.Select(t => t.Label));
        Assert.Same(tools[0], catalog.Extras(winmac).Tool);
        var arm64 = tools[1];
        Assert.Contains("tools/macos/setup-arm64.sh", arm64.Command);
        Assert.Contains("SSL_CERT_FILE", arm64.Command);   // python.org's Python has no certificates of its own
        Assert.Equal("target/arm64ec-pc-windows-msvc/release/winmac.exe", arm64.Done);   // the last thing it builds
        Assert.Equal("WINMAC_WINE_ARM64", arm64.Runtime);
        Assert.Same(arm64, catalog.RuntimeTool(winmac));
        Assert.Equal(["arm64", "xcode", "brew"], arm64.Checks!);   // no Rosetta 2 or Game Porting Toolkit needed
        Assert.Equal("", tools[0].Runtime);   // FSR 4 is an add-on, not a runtime
        // The fork has no ARM64 setup.
        var fork = catalog.Profiles.First(x => x.Id == "winmac-16gb");
        Assert.DoesNotContain(catalog.Extras(fork).Tools, t => t.Command.Contains("setup-arm64"));
    }

    [Fact]
    public void Each_Add_On_Is_Installed_On_Its_Own()
    {
        var catalog = MacRunnerCatalog.Load();
        var winmac = catalog.Profiles.First(x => x.Id == "winmac");
        var tools = catalog.Extras(winmac).Tools;
        var dir = AmericasLauncher.Services.RunnerService.SourceDir(winmac);
        Assert.Equal(File.Exists(Path.Combine(dir, tools[1].Done)), catalog.ToolInstalled(winmac, tools[1]));
        Assert.Equal(File.Exists(Path.Combine(dir, tools[0].Done)), catalog.ToolInstalled(winmac, tools[0]));
    }

    [Fact]
    public void Either_Runtime_Makes_WinMac_Installed_And_Each_Counts_On_Its_Own()
    {
        var catalog = MacRunnerCatalog.Load();
        var winmac = catalog.Profiles.First(x => x.Id == "winmac");
        var arm64 = catalog.RuntimeTool(winmac)!;
        var dir = AmericasLauncher.Services.RunnerService.SourceDir(winmac);
        var rosetta = Path.Combine(dir, catalog.Extras(winmac).BuiltFile);
        var native = Path.Combine(dir, arm64.Done);
        var hadRosetta = File.Exists(rosetta);
        var hadNative = File.Exists(native);
        try
        {
            if (hadRosetta) File.Move(rosetta, rosetta + ".t");
            if (hadNative) File.Move(native, native + ".t");
            Assert.False(catalog.IsInstalled(winmac));

            Directory.CreateDirectory(Path.GetDirectoryName(native)!);
            File.WriteAllText(native, "");   // native ARM64 only
            Assert.True(catalog.IsInstalled(winmac));
            Assert.True(catalog.RuntimeBuilt(winmac, arm64));
            Assert.False(catalog.RuntimeBuilt(winmac, null));
            File.Delete(native);

            Directory.CreateDirectory(Path.GetDirectoryName(rosetta)!);
            File.WriteAllText(rosetta, "");   // Rosetta 2 only
            Assert.True(catalog.IsInstalled(winmac));
            Assert.True(catalog.RuntimeBuilt(winmac, null));
            Assert.False(catalog.RuntimeBuilt(winmac, arm64));
            File.Delete(rosetta);
        }
        finally
        {
            if (hadRosetta) File.Move(rosetta + ".t", rosetta, overwrite: true);
            if (hadNative) File.Move(native + ".t", native, overwrite: true);
        }
        // Runners without another runtime have none.
        Assert.Null(catalog.RuntimeTool(catalog.Profiles.First(x => x.Id == "macbox")));
    }

    [Fact]
    public async Task Setup_Command_Expands_Ssl_Cert_File_In_Zsh()
    {
        var command = "SSL_CERT_FILE=\"${SSL_CERT_FILE:-/etc/ssl/cert.pem}\" printenv SSL_CERT_FILE";
        var lines = new List<string>();
        var env = new Dictionary<string, string?> { ["SSL_CERT_FILE"] = "" };
        var code = await AmericasLauncher.Services.ProcessRunner.RunAsync(
            "/bin/zsh", MacRunnerInstaller.ShellArguments(command), null, lines.Add,
            TestContext.Current.CancellationToken, env);
        Assert.Equal(0, code);
        Assert.Equal(["/etc/ssl/cert.pem"], lines);

        lines.Clear();
        env["SSL_CERT_FILE"] = "/tmp/custom-ca.pem";
        code = await AmericasLauncher.Services.ProcessRunner.RunAsync(
            "/bin/zsh", MacRunnerInstaller.ShellArguments(command), null, lines.Add,
            TestContext.Current.CancellationToken, env);
        Assert.Equal(0, code);
        Assert.Equal(["/tmp/custom-ca.pem"], lines);
    }
}
