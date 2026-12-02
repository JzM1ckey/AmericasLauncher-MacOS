// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher.Tests;

public class MacMemoryTests
{
    private const long GB = 1L << 30;

    [Theory]
    [InlineData(8, "apple-16gb")]
    [InlineData(16, "apple-16gb")]
    [InlineData(18, "apple-16gb")]
    [InlineData(24, "apple")]
    [InlineData(64, "apple")]
    public void Preset_Key_Follows_The_Macs_Memory(int gb, string key) => Assert.Equal(key, MacMemory.PresetKey(gb * GB));

    [AvaloniaFact]
    public void Victory_Gets_Tighter_Limits_On_A_16_GB_Mac()
    {
        var victory = MacRunnerCatalog.Load().Profiles.Single(p => p.Id == "victory-macos");
        var small = MacMemory.PresetFor(victory, 16 * GB)!;
        var big = MacMemory.PresetFor(victory, 32 * GB)!;
        string Value(RecommendedPreset p, string name) => p.Env.Single(e => e.Name == name).Value;

        Assert.Equal("4096", Value(small, "VICTORY_GPU_BUDGET_MB"));
        Assert.Equal("0.20", Value(small, "VICTORY_RAM_LOW"));
        Assert.Equal("0.30", Value(small, "VICTORY_RAM_FREE"));
        Assert.Equal("8192", Value(big, "VICTORY_GPU_BUDGET_MB"));
        Assert.DoesNotContain(big.Env, e => e.Name == "VICTORY_RAM_LOW");
        foreach (var p in new[] { small, big })
        {
            Assert.Equal("16gb", Value(p, "VICTORY_SET"));
            Assert.Equal("1", Value(p, "VICTORY_HALVES_FIRST_MEET"));
            Assert.Equal("activate,shadow", Value(p, "VICTORY_RAY_SKIP"));
            // Its slot index costs hundreds of ms a frame where one resource fills thousands of slots: on a 16 GB
            // M1 Pro a frame at ~2,600 draws took 2,620 ms with it and 1,748 ms without (VIctory-macOS 8e1c08e).
            Assert.DoesNotContain(p.Env, e => e.Name == "VICTORY_EVICT_INDEX");
        }
    }

    [Fact]
    public void A_Runner_Without_16_GB_Settings_Uses_Its_Apple_Ones()
    {
        var p = new RunnerProfile();
        p.Recommended["apple"] = new RecommendedPreset { Summary = "apple" };
        Assert.Equal("apple", MacMemory.PresetFor(p, 16 * GB)!.Summary);
    }

    [Theory]
    [InlineData(40, 1.0, 0)]
    [InlineData(9, 4.0, 0)]
    [InlineData(9, 4.6, 1)]
    [InlineData(6, 2.0, 1)]
    [InlineData(7, 5.6, 2)]
    [InlineData(3, 1.0, 2)]
    public void Memory_Levels(int free, double swap, int level)
    {
        var (text, l) = MacMemory.Describe(free, swap);
        Assert.Equal(level, l);
        Assert.Equal($"free {free}% · swap {swap:0.0} GB", text);
    }

    [Fact]
    public void Reads_This_Macs_Memory()
    {
        var pressure = MacMemory.Pressure();
        Assert.NotNull(pressure);
        Assert.InRange(pressure.Value.FreePercent, 1, 100);
        Assert.InRange(pressure.Value.SwapGb, 0, 512);
        Assert.True(MacMemory.PhysicalBytes >= GB);   // CI runs in a small virtual Mac
    }
    [Theory]
    [InlineData("baremetalvi", 16, true)]
    [InlineData("baremetalvi", 18, true)]
    [InlineData("baremetalvi", 32, false)]
    [InlineData("victory-macos", 16, false)]
    public void Before_Launch_Warns_About_Runners_That_Run_Out_Of_Memory_On_A_16_GB_Mac(string id, int gb, bool warns)
    {
        var text = MainWindow.BeforeLaunchText(new RunnerProfile { Id = id }, gb * GB);
        Assert.Equal(warns, text.Contains(MacMemory.SmallMacWarning));
        Assert.EndsWith("Start the game now?", text);
        // Each line of the dialog is translated on its own.
        var uk = MacLocalizer.T(text, MacLocalizer.Ukrainian);
        Assert.DoesNotContain("Before the game starts", uk);
        Assert.Equal(warns, uk.Contains("kernel panic"));
    }
}
