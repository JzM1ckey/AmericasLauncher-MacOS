// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;

namespace AmericasLauncher.Mac;

/// <summary>Settings the launcher keeps in a runner's Wine prefix.</summary>
public static class MacWinePrefix
{
    private const string WineBusKey = @"[System\\ControlSet001\\Services\\winebus]";
    private const string DisableHidraw = "\"DisableHidraw\"=dword:00000001";

    /// <summary>
    /// Wine hands Sony pads (DualSense, DualShock 4) to games as raw HID devices, which VIctory does not read: it
    /// reads XInput only. With WineBus's DisableHidraw they go through SDL as Xbox pads instead. Measured with a
    /// DualSense over Bluetooth on an M1 Pro: the game saw only the keyboard before, the pad after.
    /// Wine keeps its registry in memory while it runs and writes it out when it ends, so the file is changed only
    /// while no Wine runs. Returns true when the setting is in place.
    /// </summary>
    public static bool EnsureSonyPadsAsXbox(string prefixDir, Action<string> log, Func<bool>? wineRunning = null)
    {
        var file = Path.Combine(prefixDir, "system.reg");
        if (!File.Exists(file)) return false;   // made on the first run; set on the next one
        var text = File.ReadAllText(file);
        if (text.Contains(DisableHidraw, StringComparison.Ordinal)) return true;
        if ((wineRunning ?? WineRunning)()) return false;

        var nl = text.Contains("\r\n") ? "\r\n" : "\n";
        var key = text.IndexOf(WineBusKey, StringComparison.OrdinalIgnoreCase);
        string updated;
        if (key < 0)
            updated = text.TrimEnd() + nl + nl + WineBusKey + nl + DisableHidraw + nl;
        else
        {
            var end = text.IndexOf(nl + nl, key, StringComparison.Ordinal);
            if (end < 0) end = text.Length;
            var section = text[key..end];
            var old = section.IndexOf("\"DisableHidraw\"=", StringComparison.Ordinal);
            if (old >= 0)
            {
                var lineEnd = section.IndexOf(nl, old, StringComparison.Ordinal);
                section = section[..old] + DisableHidraw + (lineEnd < 0 ? "" : section[lineEnd..]);
            }
            else section += nl + DisableHidraw;
            updated = text[..key] + section + text[end..];
        }
        File.WriteAllText(file + ".tmp", updated);
        File.Move(file + ".tmp", file, overwrite: true);
        log("Game controllers: DualSense and DualShock 4 pads now reach the game as Xbox pads (Wine's DisableHidraw).");
        return true;
    }

    private static bool WineRunning()
    {
        var running = Process.GetProcessesByName("wineserver");
        foreach (var p in running) p.Dispose();
        return running.Length > 0;
    }
}
