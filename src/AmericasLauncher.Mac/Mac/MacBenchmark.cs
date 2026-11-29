// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// VIctory's own benchmark mode, run from the launcher. The game passes its menus by itself (Enter once a second),
/// the character stands still (an input replay with every stick at rest), and after a warm-up it measures a fixed
/// number of world frames, writes a JSON report and exits. Testers on M1 Max, M5 Pro and M5 Air Macs measure the
/// same way (the runner's docs/m1-max.md), so the numbers can be compared.
/// </summary>
public static class MacBenchmark
{
    /// <summary>World frames skipped before measuring, and frames measured (the M1 Max tester's 60, and 120 as on the
    /// M5 Air). A 16 GB M1 Pro needs 5-6 minutes in the world for them: with 150 and 180 the run reached the story's
    /// intro mission, where the game itself crashes about 12 minutes in on 16 GB Macs (VIctory-macOS #247).</summary>
    public const int WarmupFrames = 60, MeasuredFrames = 120;

    public static string ReplayFile(string runnerSourceDir) =>
        Path.Combine(runnerSourceDir, "tools", "macos", "bench", "stand-still.json");

    /// <summary>A runner can be benchmarked when it ships VIctory's stand-still replay.</summary>
    public static bool Supported(string runnerSourceDir) => File.Exists(ReplayFile(runnerSourceDir));

    public static string Folder => Path.Combine(Paths.Root, "bench");

    /// <summary>A new report path, named by the time it starts.</summary>
    public static string NewReportPath(DateTime now) =>
        Path.Combine(Folder, now.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture) + ".json");

    /// <summary>The variables that turn a launch into a benchmark run. They are applied last, over everything else.</summary>
    public static Dictionary<string, string> Env(string runnerSourceDir, string reportPath) => new()
    {
        ["VICTORY_BENCH_OUT"] = reportPath,
        ["VICTORY_BENCH_WARMUP"] = WarmupFrames.ToString(CultureInfo.InvariantCulture),
        ["VICTORY_BENCH_EXIT_FRAMES"] = MeasuredFrames.ToString(CultureInfo.InvariantCulture),
        ["VICTORY_INPUT_REPLAY"] = ReplayFile(runnerSourceDir),
        ["VICTORY_KEYS"] = "2-150/1:Enter",   // passes "press a button" and the menus
        ["VICTORY_SKIP_BINK"] = "1"           // no intro movies: about 25 s less, and the same start every time
    };

    /// <summary>What one benchmark measured (VIctory's report, victory_gpu::bench).</summary>
    public sealed record Result(
        long WorldFrames, double MedianMs, double P95Ms, double Low1PctFps, double DrawsAvg,
        long BlackFrames, bool DeviceRemoved, double RamPeakMb)
    {
        public double MedianFps => MedianMs > 0 ? 1000 / MedianMs : 0;

        /// <summary>False when the game closed (or crashed) before measuring every frame: VIctory writes its report
        /// as it goes, so a short one is what was measured until then.</summary>
        public bool Complete => WorldFrames >= MeasuredFrames;

        public string Summary =>
            FormattableString.Invariant(
                $"{MedianFps:0.00} fps median ({MedianMs:0} ms a frame), p95 {P95Ms:0} ms, 1% low {Low1PctFps:0.00} fps, {DrawsAvg:#,0} draws/frame, peak memory {RamPeakMb / 1024:0.0} GB, {BlackFrames} black frames")
            + (DeviceRemoved ? ", GPU device lost" : "") + FormattableString.Invariant($" ({WorldFrames} frames)");
    }

    public static Result Read(string reportPath)
    {
        var root = JsonNode.Parse(File.ReadAllText(reportPath))!;
        double D(JsonNode? n) => n?.GetValue<double>() ?? 0;
        return new Result(
            (long)D(root["world_frames"]), D(root["frame_ms"]?["median"]), D(root["frame_ms"]?["p95"]),
            D(root["frame_ms"]?["low_1pct_fps"]), D(root["draws"]?["avg"]), (long)D(root["black_frames"]),
            root["device_removed"]?.GetValue<bool>() ?? false, D(root["ram_working_set_peak_mb"]));
    }

    /// <summary>Saves what the run was made with next to its report (&lt;report&gt;.settings.json), so results can be
    /// compared and turned into a tester report later.</summary>
    public static void SaveSettings(string reportPath, IReadOnlyDictionary<string, string> settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
        File.WriteAllText(Path.ChangeExtension(reportPath, ".settings.json"),
            JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }
}
