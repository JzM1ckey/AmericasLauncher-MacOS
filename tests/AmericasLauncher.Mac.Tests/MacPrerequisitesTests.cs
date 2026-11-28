// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

public class MacPrerequisitesTests
{
    private static readonly string[] AllChecks = ["arm64", "macos15", "rosetta", "xcode", "brew", "gptk", "disk15"];
    private const long Gb = 1024L * 1024 * 1024;

    /// <summary>A Mac where every check passes, with one command's answer replaced.</summary>
    private static (MacPrerequisites Checks, string Source) Mac(
        string? failing = null, (int, string)? answer = null, bool gptk = true, long freeGb = 100)
    {
        var root = Path.Combine(Path.GetTempPath(), "al-prereq-" + Guid.NewGuid().ToString("N"));
        var downloads = Path.Combine(root, "Downloads");
        var source = Path.Combine(root, "source");
        Directory.CreateDirectory(downloads);
        Directory.CreateDirectory(source);
        if (gptk) File.WriteAllText(Path.Combine(downloads, "Game_Porting_Toolkit_4.0_beta_3.dmg"), "");

        var ok = new Dictionary<string, (int, string)>
        {
            ["uname"] = (0, "arm64\n"),
            ["sw_vers"] = (0, "27.3\n"),
            ["arch"] = (0, ""),
            ["xcode-select"] = (0, "/Library/Developer/CommandLineTools\n"),
            ["/bin/zsh"] = (0, "/opt/homebrew/bin/brew\n"),
        };
        if (failing != null) ok[failing] = answer!.Value;
        var checks = new MacPrerequisites(
            (file, _) => Task.FromResult(ok.TryGetValue(file, out var r) ? r : (127, "")),
            downloads, _ => freeGb * Gb);
        return (checks, source);
    }

    [Fact]
    public async Task All_Present_Means_No_Problems()
    {
        var (checks, source) = Mac();
        Assert.Empty(await checks.ProblemsAsync(AllChecks, source));
    }

    [Theory]
    [InlineData("uname", 0, "x86_64", "This needs an Apple Silicon Mac (M1 or newer).")]
    [InlineData("sw_vers", 0, "14.6.1", "This needs macOS 15 Sequoia or newer.")]
    [InlineData("arch", 1, "", "Rosetta 2 is missing. Install it with: softwareupdate --install-rosetta")]
    [InlineData("xcode-select", 2, "", "The Xcode command line tools are missing. Install them with: xcode-select --install")]
    [InlineData("/bin/zsh", 1, "", "Homebrew is missing. Install it from https://brew.sh, then press Install again.")]
    public async Task Each_Missing_Item_Gives_Its_Message(string command, int code, string output, string message)
    {
        var (checks, source) = Mac(command, (code, output));
        Assert.Equal([message], await checks.ProblemsAsync(AllChecks, source));
    }

    [Fact]
    public async Task Missing_Toolkit_Says_Where_To_Get_It()
    {
        var (checks, source) = Mac(gptk: false);
        var problem = Assert.Single(await checks.ProblemsAsync(AllChecks, source));
        Assert.Equal("Apple's Game Porting Toolkit is missing. Sign in at https://developer.apple.com/download/all/?q=game%20porting%20toolkit (a free Apple account works), download the newest Game Porting Toolkit .dmg (4.0 beta 3 or newer) and leave it unopened in Downloads, or choose where it is in Settings > Custom Directories.", problem);
    }

    [Fact]
    public async Task Low_Disk_Is_Reported_Only_Before_Wine_Is_Built()
    {
        var (checks, source) = Mac(freeGb: 10);
        Assert.Equal(["The first setup needs about 15 GB of free disk space."], await checks.ProblemsAsync(AllChecks, source));

        var wine = Path.Combine(source, "target", "wine-cx", "bin", "wine");
        Directory.CreateDirectory(Path.GetDirectoryName(wine)!);
        File.WriteAllText(wine, "");
        Assert.Empty(await checks.ProblemsAsync(AllChecks, source));
    }

    [Fact]
    public async Task Only_The_Runners_Checks_Run_And_Unknown_Ones_Are_Ignored()
    {
        var (checks, source) = Mac("uname", (0, "x86_64"), gptk: false);
        Assert.Empty(await checks.ProblemsAsync(["brew", "something-new"], source));
    }

    [Fact]
    public async Task This_Mac_Passes_The_Hardware_Checks()
    {
        // The real Mac running the tests is Apple Silicon on macOS 15 or newer.
        var problems = await MacPrerequisites.ForThisMac().ProblemsAsync(["arm64", "macos15"], Path.GetTempPath());
        Assert.Empty(problems);
    }
}
