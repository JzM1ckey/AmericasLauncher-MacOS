// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>
/// A stand-in for VIctory-macOS: a local git repository whose setup.sh and tools/macos/victory.sh only print,
/// write files in a control folder and exit. Tests steer it through files in <see cref="Control"/>:
/// setup-exit-code (setup fails with that code), setup-sleep (setup waits that many seconds).
/// </summary>
public sealed class FakeRunner
{
    public string Dir { get; }
    public string Repo => Path.Combine(Dir, "repo");
    public string Control => Path.Combine(Dir, "control");
    public string GitUrl => new Uri(Repo).AbsoluteUri;   // file:// so `git clone --depth 1` works
    public string LastLaunch => Path.Combine(Control, "last-launch.txt");
    public string WineserverLog => Path.Combine(Control, "wineserver.txt");

    private FakeRunner(string dir) => Dir = dir;

    public static FakeRunner Create()
    {
        var fake = new FakeRunner(Path.Combine(TestAppBuilder.Home, "fake-runner-" + Guid.NewGuid().ToString("N")[..8]));
        Directory.CreateDirectory(fake.Control);
        Directory.CreateDirectory(Path.Combine(fake.Repo, "tools", "macos"));
        var built = "target/x86_64-pc-windows-gnullvm/release/victory.exe";

        Write(Path.Combine(fake.Repo, "setup.sh"), $$"""
            #!/bin/zsh
            echo "fake setup"
            echo "setup PATH=$PATH"
            echo "setup GPTK_DMG=$GPTK_DMG"
            echo $$ > "{{fake.Control}}/setup-pid"
            [[ -f "{{fake.Control}}/setup-sleep" ]] && sleep $(cat "{{fake.Control}}/setup-sleep")
            if [[ -f "{{fake.Control}}/setup-exit-code" ]]; then exit $(cat "{{fake.Control}}/setup-exit-code"); fi
            mkdir -p "$(dirname {{built}})" target/wine-cx/bin
            echo exe > {{built}}
            printf '#!/bin/zsh\necho "killed WINEPREFIX=$WINEPREFIX" >> "{{fake.Control}}/wineserver.txt"\n' > target/wine-cx/bin/wineserver
            chmod +x target/wine-cx/bin/wineserver
            echo "fake setup done"
            """);
        Write(Path.Combine(fake.Repo, "tools", "macos", "bench", "stand-still.json"), "{\"from\":0,\"to\":1000000}\n");
        Write(Path.Combine(fake.Repo, "tools", "macos", "victory.sh"), $$"""
            #!/bin/zsh
            { echo "ARGS: $*"; env | sort; } > "{{fake.Control}}/last-launch.txt"
            echo "fake game started"
            if [[ -n "$VICTORY_BENCH_OUT" ]]; then
              frames=180; [[ -f "{{fake.Control}}/bench-frames" ]] && frames=$(cat "{{fake.Control}}/bench-frames")
              print '{"world_frames": '$frames', "warmup_frames": 150, "frame_ms": {"avg": 1520.0, "median": 1480.5, "p95": 2100.0, "p99": 2600.0, "low_5pct_fps": 0.5, "low_1pct_fps": 0.41}, "draws": {"avg": 4321.5, "min": 3900, "max": 5100}, "zero_draw_world_frames": 0, "black_frames": 0, "device_removed": false, "vram_used_peak_mb": 3500.0, "vram_budget_mb": 4096.0, "ram_private_commit_peak_mb": 9000.0, "ram_working_set_peak_mb": 9830.4, "input_script_sha256": null}' > "$VICTORY_BENCH_OUT"
              exit 0
            fi
            while IFS= read -r -t 30 line; do echo "game got: $line"; done
            """);
        Git(fake.Repo, "init -q -b main");
        Git(fake.Repo, "add -A");
        Git(fake.Repo, "-c user.name=test -c user.email=test@example.invalid commit -q -m fake");
        return fake;
    }

    /// <summary>A profile for this fake: the Custom Runner 1 slot pointed at the fake repository.</summary>
    public RunnerProfile Profile(MacRunnerCatalog catalog)
    {
        var p = catalog.Profiles.Single(x => x.Id == "custom");
        p.GitUrl = GitUrl;
        return p;
    }

    /// <summary>Points the launcher's runners folder at a fresh folder inside this fake's directory.</summary>
    public void UseOwnRunnersFolder() => RunnerService.CustomRunnersRoot = Path.Combine(Dir, "runners");

    /// <summary>A Mac where every prerequisite is met.</summary>
    public static MacPrerequisites ReadyMac()
    {
        var downloads = Path.Combine(TestAppBuilder.Home, "Downloads");
        Directory.CreateDirectory(downloads);
        File.WriteAllText(Path.Combine(downloads, "Game_Porting_Toolkit_4.0.dmg"), "");
        return new MacPrerequisites(
            (file, _) => Task.FromResult(file switch
            {
                "uname" => (0, "arm64"),
                "sw_vers" => (0, "27.3"),
                _ => (0, "")
            }),
            downloads, _ => long.MaxValue);
    }

    private static void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text.Replace("\r", "") + "\n");
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }

    private static void Git(string dir, string args)
    {
        using var p = Process.Start(new ProcessStartInfo("git", args) { WorkingDirectory = dir, UseShellExecute = false })!;
        p.WaitForExit();
        if (p.ExitCode != 0) throw new InvalidOperationException($"git {args} failed");
    }
}
