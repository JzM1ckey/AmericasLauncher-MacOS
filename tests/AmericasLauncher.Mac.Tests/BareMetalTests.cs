// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>BareMetalVI (v2.0.2): a native runner (no Wine) whose script takes --console before the game folder
/// and needs Apple's Metal Shader Converter, found by the launcher.</summary>
public class BareMetalTests
{
    private readonly MacRunnerCatalog _catalog = MacRunnerCatalog.Load();

    [Fact]
    public void The_Catalog_Has_BareMetalVI_As_A_Native_Runner()
    {
        var p = _catalog.Profiles.Single(x => x.Id == "baremetalvi");
        var mac = _catalog.Extras(p);
        Assert.Equal("https://github.com/BareMetalVI/BareMetalVI", p.GitUrl);
        Assert.Equal("tools/macos/run-native.sh", p.Exe);
        Assert.Equal("target/release/baremetal", mac.BuiltFile);   // native arm64 since its #196 (no Rosetta)
        Assert.DoesNotContain("rosetta", mac.Checks);
        Assert.True(mac.ConsoleFirst);
        Assert.True(_catalog.SupportsConsole(p));
        Assert.Equal("BAREMETAL_MSC_DYLIB", mac.ShaderConverterEnv);
        Assert.Contains("msc", mac.Checks);
        Assert.DoesNotContain("gptk", mac.Checks);
        Assert.Equal("", mac.WinePrefix);
        Assert.Equal("s", mac.Console);
    }

    [Fact]
    public void Console_Goes_Before_The_Game_Folder_When_The_Runner_Asks()
    {
        Assert.Equal(["--console", "series-s", "/games/GTA VI"], MacLaunchService.WithConsole(["/games/GTA VI"], "s", first: true));
        Assert.Equal(["run", "--console", "series-x"], MacLaunchService.WithConsole(["run"], "x", first: false));
        Assert.Equal(["run"], MacLaunchService.WithConsole(["run"], "off", first: false));
    }

    [Fact]
    public void The_Shader_Converter_Is_Found_In_A_Runners_Wine()
    {
        var root = Path.Combine(TestAppBuilder.Home, "msc-" + Guid.NewGuid().ToString("N")[..8]);
        Assert.Null(MacShaderConverter.Find([Path.Combine(root, "none.dylib")], root));
        var lib = Path.Combine(root, "victory-halfwave", MacShaderConverter.InWine);
        Directory.CreateDirectory(Path.GetDirectoryName(lib)!);
        File.WriteAllText(lib, "");
        Assert.Equal(lib, MacShaderConverter.Find([Path.Combine(root, "none.dylib")], root));
        var apple = Path.Combine(root, "apple.dylib");
        File.WriteAllText(apple, "");
        Assert.Equal(apple, MacShaderConverter.Find([apple], root));   // Apple's own install first
    }

    [Fact]
    public void Rustup_Is_On_The_Path_For_Native_Runners()
    {
        var path = MacShell.PathWithHomebrew("/usr/bin:/bin");
        Assert.Contains("/opt/homebrew/opt/rustup/bin", path.Split(':'));
        Assert.Contains(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cargo", "bin"), path.Split(':'));
    }
}
