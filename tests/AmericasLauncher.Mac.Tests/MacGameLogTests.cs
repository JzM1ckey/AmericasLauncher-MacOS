// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

public class MacGameLogTests
{
    private const string E = "\u001b";

    // Lines as VIctory-macOS 8e1c08e writes them (colour codes included).
    private static string Info(string target, string text) =>
        $"{E}[2m2026-11-29T10:07:55.549259Z{E}[0m {E}[32m INFO{E}[0m {E}[2m{target}{E}[0m{E}[2m:{E}[0m {text}";

    private static readonly string FpsLine = Info("victory_gpu::host",
        "22.0 fps, 45.5 ms/frame (2.6 preparing: copies 1.7 ms 1.5 MB; 4.3 on the GPU), 2466 draws/frame, dropped 0 " +
        "without a host pipeline (641 being made; 0 more held back with the BVH builder, on purpose) and 0 indirect");

    [Fact]
    public void Colour_Codes_Are_Removed()
    {
        var line = new MacGameLog().Read(Info("victory_hle::modules::files", "virtual drive drive=G"));
        Assert.Equal("2026-11-29T10:07:55.549259Z  INFO victory_hle::modules::files: virtual drive drive=G", line);
    }

    [Fact]
    public void Fps_Line_Becomes_The_Status()
    {
        var log = new MacGameLog();
        Assert.Null(log.Read(FpsLine));
        Assert.Equal("22 fps · 2466 draws/frame · compiling 641 shaders", log.Status);

        Assert.Null(log.Read(FpsLine.Replace("22.0 fps", "0.3 fps").Replace("641 being made", "0 being made")));
        Assert.Equal("0.3 fps · 2466 draws/frame", log.Status);
    }

    [Fact]
    public void Shaders_That_Do_Not_Translate_Are_Counted_Not_Logged()
    {
        var log = new MacGameLog();
        var warn = $"{E}[33m WARN{E}[0m victory_gpu::pipeline: shader does not translate; its pipelines' draws are dropped";
        Assert.Null(log.Read(warn));
        Assert.Null(log.Read(warn));
        log.Read(FpsLine);
        Assert.EndsWith("· 2 shaders skipped", log.Status);
    }

    [Theory]
    [InlineData("victory_gpu::descriptor", "heap views synced per frame: 3.0 syncs")]
    [InlineData("victory_gpu::queue", "frame presented (since the last line: draws and dispatches)")]
    [InlineData("victory_hle::modules::dstorage", "dstorage: a batch of reads finished requests=255 seconds=0.0")]
    [InlineData("victory_gpu::pipeline", "shader translated stage=\"compute\" hash=5e68767498c57eb6")]
    public void Statistics_Lines_Are_Hidden(string target, string text) => Assert.Null(new MacGameLog().Read(Info(target, text)));

    [Theory]
    [InlineData(" WARN victory_gpu::host: slow host submission ms=1002 lists=1")]
    [InlineData(" WARN victory_gpu::host: still waiting for the host GPU seconds=1")]
    [InlineData(" WARN victory_gpu::draw: a dispatch of the BVH builder held back")]
    public void Repeating_Warnings_Are_Hidden(string line) => Assert.Null(new MacGameLog().Read("2026-11-29T09:36:23Z" + line));

    [Theory]
    [InlineData("2026-11-29T09:31:26Z  WARN victory_gpu::host: the host GPU has no depth bounds test")]
    [InlineData("2026-11-29T09:31:26Z ERROR victory_gpu::host: device removed")]
    [InlineData("console        Xbox Series X")]
    [InlineData("error: unexpected argument 'VICTORY_GPU_BUDGET_MB=6000' found")]
    public void Everything_Else_Is_Kept(string line) => Assert.Equal(line, new MacGameLog().Read(line));
}
