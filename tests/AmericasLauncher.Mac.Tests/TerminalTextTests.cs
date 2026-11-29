// SPDX-License-Identifier: GPL-2.0-only
using System.Reflection;

namespace AmericasLauncher.Tests;

public class TerminalTextTests
{
    // The Mac build's TerminalText is internal to the app; the shared ProcessRunner calls it on every runner line.
    private static string Strip(string text) =>
        (string)typeof(AmericasLauncher.Mac.MacBenchmark).Assembly.GetType("AmericasLauncher.Services.TerminalText")!
            .GetMethod("StripControlSequences", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [text])!;

    [Fact]
    public void Colour_And_Cursor_Codes_Go_Brackets_Stay()
    {
        Assert.Equal("2026 INFO cargo: [1/3] done", Strip("\u001b[2m2026\u001b[0m \u001b[32mINFO\u001b[0m cargo: [1/3] done\u001b[K"));
        Assert.Equal("######  45.3%", Strip("\u001b[1;34m######  45.3%\u001b[0m"));
    }
}
