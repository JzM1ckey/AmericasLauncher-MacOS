// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Globalization;

namespace AmericasLauncher.Mac;

/// <summary>
/// What a Mac runner's setup needs before it can start, checked up front so the launcher can say in plain
/// words what is missing and how to fix it. Nothing is installed here: the user runs the commands named.
/// </summary>
/// <param name="run">Runs a command (file, arguments) and returns its exit code and output. A seam for tests.</param>
/// <param name="downloadsDir">Where Apple's Game Porting Toolkit .dmg is expected.</param>
/// <param name="freeBytes">Free space on the disk that holds a path.</param>
public sealed class MacPrerequisites(
    Func<string, string, Task<(int Code, string Output)>> run,
    string downloadsDir,
    Func<string, long> freeBytes)
{
    /// <summary>The toolkit .dmg the user chose in Settings ("" or null: look in Downloads).</summary>
    public string? ToolkitDmg { get; set; }

    private const long FirstSetupBytes = 15L * 1024 * 1024 * 1024;

    public static MacPrerequisites ForThisMac()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return new MacPrerequisites(RunAsync, Path.Combine(home, "Downloads"),
            path => new DriveInfo(path).AvailableFreeSpace);
    }

    /// <summary>One message per check that fails (empty when the Mac is ready). Unknown checks are ignored.</summary>
    public async Task<IReadOnlyList<string>> ProblemsAsync(IEnumerable<string> checks, string sourceDir)
    {
        var problems = new List<string>();
        foreach (var check in checks)
            if (await ProblemAsync(check, sourceDir) is { } problem) problems.Add(problem);
        return problems;
    }

    private async Task<string?> ProblemAsync(string check, string sourceDir)
    {
        switch (check)
        {
            case "arm64":
                return (await run("uname", "-m")).Output.Trim() == "arm64"
                    ? null : "This needs an Apple Silicon Mac (M1 or newer).";
            case "macos15":
            case "macos27":
            {
                var version = (await run("sw_vers", "-productVersion")).Output.Trim();
                var major = version.Split('.')[0];
                return int.TryParse(major, NumberStyles.None, CultureInfo.InvariantCulture, out var m) && m >= int.Parse(check[5..], CultureInfo.InvariantCulture)
                    ? null : check == "macos27" ? "This needs macOS 27 or newer." : "This needs macOS 15 Sequoia or newer.";
            }
            case "rosetta":
                return (await run("arch", "-x86_64 /usr/bin/true")).Code == 0
                    ? null : "Rosetta 2 is missing. Install it with: softwareupdate --install-rosetta";
            case "xcode":
                return (await run("xcode-select", "-p")).Code == 0
                    ? null : "The Xcode command line tools are missing. Install them with: xcode-select --install";
            case "brew":
                // Looked up with the PATH the setup gets (Homebrew's folders added, see MacShell).
                return (await run("/bin/zsh", "-c \"command -v brew\"")).Code == 0
                    ? null : "Homebrew is missing. Install it from https://brew.sh, then press Install again.";
            case "gptk":
                // setup.sh only needs the image until D3DMetal is added to its Wine.
                if (Directory.Exists(Path.Combine(sourceDir, "target", "wine-cx", "lib", "external", "D3DMetal.framework"))) return null;
                if (!string.IsNullOrWhiteSpace(ToolkitDmg))
                    return File.Exists(ToolkitDmg)
                        ? null
                        : $"The Game Porting Toolkit image chosen in Settings is no longer there: {ToolkitDmg}. Choose it again, or press Reset to use Downloads.";
                return HasToolkitImage()
                    ? null
                    : "Apple's Game Porting Toolkit is missing. Sign in at https://developer.apple.com/download/all/?q=game%20porting%20toolkit " +
                      "(a free Apple account works), download the newest Game Porting Toolkit .dmg (4.0 beta 3 or newer) and leave it unopened in Downloads, " +
                      "or choose where it is in Settings > Custom Directories.";
            case "msc":
                return MacShaderConverter.Find() != null
                    ? null
                    : "Apple's Metal Shader Converter is missing. Install it from https://developer.apple.com/metal/shader-converter/ " +
                      "(a free Apple account works). A VIctory-macOS already installed also carries a copy this runner can use.";
            case "disk15":
                // Only the first setup builds Wine; later runs reuse it.
                if (File.Exists(Path.Combine(sourceDir, "target", "wine-cx", "bin", "wine"))) return null;
                return freeBytes(ExistingParent(sourceDir)) >= FirstSetupBytes
                    ? null : "The first setup needs about 15 GB of free disk space.";
            default:
                return null;
        }
    }

    private bool HasToolkitImage() =>
        Directory.Exists(downloadsDir) &&
        Directory.EnumerateFiles(downloadsDir, "*.dmg")
            .Any(f => Path.GetFileName(f).StartsWith("Game_Porting_Toolkit", StringComparison.OrdinalIgnoreCase));

    /// <summary>The runner folder may not exist before the first install; measure the nearest folder that does.</summary>
    private static string ExistingParent(string path)
    {
        var dir = path;
        while (!Directory.Exists(dir) && Path.GetDirectoryName(dir) is { } parent) dir = parent;
        return dir;
    }

    private static async Task<(int Code, string Output)> RunAsync(string file, string args)
    {
        try
        {
            var psi = new ProcessStartInfo(file, args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            psi.Environment["PATH"] = MacShell.CurrentPath();   // the same PATH the runner's setup will get
            using var p = Process.Start(psi)!;
            var output = await p.StandardOutput.ReadToEndAsync();
            await p.WaitForExitAsync();
            return (p.ExitCode, output);
        }
        catch (Exception)
        {
            return (127, "");   // the command itself is missing
        }
    }
}
