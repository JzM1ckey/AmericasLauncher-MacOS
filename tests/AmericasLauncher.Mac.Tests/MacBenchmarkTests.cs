// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

public class MacBenchmarkTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("al-bench-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    // As victory_gpu::bench writes it.
    private const string Report = """
        {
          "world_frames": 240,
          "warmup_frames": 60,
          "frame_ms": {
            "avg": 690.250,
            "median": 670.000,
            "p95": 697.400,
            "p99": 720.000,
            "low_5pct_fps": 1.380,
            "low_1pct_fps": 1.300
          },
          "draws": {
            "avg": 4900.500,
            "min": 4500,
            "max": 5200
          },
          "zero_draw_world_frames": 0,
          "black_frames": 2,
          "device_removed": true,
          "vram_used_peak_mb": 3500.000,
          "vram_budget_mb": 8192.000,
          "ram_private_commit_peak_mb": 9000.000,
          "ram_working_set_peak_mb": 10240.000,
          "input_script_sha256": "abc"
        }
        """;

    [Fact]
    public void Reads_VIctorys_Report()
    {
        var file = Path.Combine(_dir, "r.json");
        File.WriteAllText(file, Report);
        var r = MacBenchmark.Read(file);
        Assert.Equal(240, r.WorldFrames);
        Assert.Equal(670, r.MedianMs);
        Assert.Equal(2, r.BlackFrames);
        Assert.True(r.DeviceRemoved);
        Assert.True(r.Complete);
        Assert.False((r with { WorldFrames = 60 }).Complete);
        Assert.Equal("1.49 fps median (670 ms a frame), p95 697 ms, 1% low 1.30 fps, 4,901 draws/frame, peak memory 10.0 GB, " +
                     "2 black frames, GPU device lost (240 frames)", r.Summary);
    }

    [Fact]
    public void Benchmark_Switches()
    {
        var env = MacBenchmark.Env("/runner", "/out/r.json");
        Assert.Equal("/out/r.json", env["VICTORY_BENCH_OUT"]);
        Assert.Equal("60", env["VICTORY_BENCH_WARMUP"]);
        Assert.Equal("120", env["VICTORY_BENCH_EXIT_FRAMES"]);
        Assert.Equal("/runner/tools/macos/bench/stand-still.json", env["VICTORY_INPUT_REPLAY"]);
        Assert.Equal("2-150/1:Enter", env["VICTORY_KEYS"]);
        Assert.Equal("1", env["VICTORY_SKIP_BINK"]);
    }

    [Fact]
    public void Supported_Only_With_The_Stand_Still_Replay()
    {
        Assert.False(MacBenchmark.Supported(_dir));
        Directory.CreateDirectory(Path.Combine(_dir, "tools", "macos", "bench"));
        File.WriteAllText(MacBenchmark.ReplayFile(_dir), "{}");
        Assert.True(MacBenchmark.Supported(_dir));
    }

    [Fact]
    public void Report_Names_And_Settings_File()
    {
        var path = MacBenchmark.NewReportPath(new DateTime(2026, 11, 29, 14, 5, 9));
        Assert.Equal(Path.Combine(MacBenchmark.Folder, "2026-11-29_14-05-09.json"), path);
        var report = Path.Combine(_dir, "b", "x.json");
        MacBenchmark.SaveSettings(report, new Dictionary<string, string> { ["console"] = "s" });
        Assert.Contains("\"console\": \"s\"", File.ReadAllText(Path.Combine(_dir, "b", "x.settings.json")));
    }

    [Fact]
    public void Reads_This_Macs_Model() => Assert.Contains("Mac", MacMemory.SysctlString("hw.model"));   // "MacBookPro18,3", or "VirtualMac2,1" in CI
}
