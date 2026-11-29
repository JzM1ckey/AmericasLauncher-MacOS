// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

public class MacWinePrefixTests : IDisposable
{
    private readonly string _prefix = Directory.CreateTempSubdirectory("al-prefix-").FullName;
    private readonly List<string> _log = new();
    private string Reg => Path.Combine(_prefix, "system.reg");

    public void Dispose() => Directory.Delete(_prefix, recursive: true);

    // As Wine writes it (lines from a real prefix, shortened).
    private const string WineBus = """
        [System\\ControlSet001\\Services\\winebus] 1795944469
        #time=1dd7fe3e6975648
        "Description"="Wine HID bus driver"
        "DisplayName"="Wine HID bus"
        """;
    private const string Before = "WINE REGISTRY Version 2\n;; All keys relative to \\\\Machine\n\n[System\\\\ControlSet001\\\\Services\\\\vulkan] 1795944469\n\"Start\"=dword:00000002\n\n";
    private const string After = "\n\n[System\\\\ControlSet001\\\\Services\\\\winexinput] 1795944469\n\"Start\"=dword:00000003\n";

    private bool Ensure(bool wineRunning = false) => MacWinePrefix.EnsureSonyPadsAsXbox(_prefix, _log.Add, () => wineRunning);

    [Fact]
    public void Adds_DisableHidraw_To_The_WineBus_Key_Only()
    {
        File.WriteAllText(Reg, Before + WineBus + After);
        Assert.True(Ensure());
        var text = File.ReadAllText(Reg);
        Assert.Equal(Before + WineBus + "\n\"DisableHidraw\"=dword:00000001" + After, text);
        Assert.Contains(_log, l => l.Contains("DualSense"));
    }

    [Fact]
    public void Turns_A_Zero_On()
    {
        File.WriteAllText(Reg, Before + WineBus + "\n\"DisableHidraw\"=dword:00000000\n\"Enable SDL\"=dword:00000001" + After);
        Assert.True(Ensure());
        Assert.Equal(Before + WineBus + "\n\"DisableHidraw\"=dword:00000001\n\"Enable SDL\"=dword:00000001" + After, File.ReadAllText(Reg));
    }

    [Fact]
    public void Adds_The_Key_When_Wine_Has_None()
    {
        File.WriteAllText(Reg, Before.TrimEnd());
        Assert.True(Ensure());
        Assert.EndsWith("\n\n[System\\\\ControlSet001\\\\Services\\\\winebus]\n\"DisableHidraw\"=dword:00000001\n", File.ReadAllText(Reg));
    }

    [Fact]
    public void Leaves_It_When_Already_Set_Or_Wine_Runs_Or_No_Prefix_Yet()
    {
        Assert.False(Ensure());   // no system.reg yet

        File.WriteAllText(Reg, Before + WineBus + After);
        Assert.False(Ensure(wineRunning: true));   // Wine would write its own copy over the change
        Assert.Equal(Before + WineBus + After, File.ReadAllText(Reg));

        Assert.True(Ensure());
        var once = File.ReadAllText(Reg);
        _log.Clear();
        Assert.True(Ensure());
        Assert.Equal(once, File.ReadAllText(Reg));
        Assert.Empty(_log);
    }
}
