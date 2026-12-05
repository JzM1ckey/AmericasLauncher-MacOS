// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;

namespace AmericasLauncher.Mac;

/// <summary>
/// Settings only the Mac build has, kept in mac-settings.json next to the shared config.json (the shared
/// AppConfig is not changed): the upscaler per runner and the AMD FidelityFX (FSR) folder.
/// </summary>
public sealed class MacSettings
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    /// <summary>Runner id -> "game", "fsr" or "off".</summary>
    public Dictionary<string, string> Upscaler { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The folder with amd_fidelityfx_upscaler_dx12.dll, or "" when not set.</summary>
    public string FidelityFxDir { get; set; } = "";

    /// <summary>Apple's Game Porting Toolkit .dmg when the user keeps it outside Downloads, or "".</summary>
    public string ToolkitDmg { get; set; } = "";

    /// <summary>Runner id -> the experimental patch files the user turned on (see <see cref="ExperimentalPatch"/>).</summary>
    public Dictionary<string, List<string>> Patches { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsPatchOn(RunnerProfile p, string file) =>
        Patches.TryGetValue(p.Id, out var on) && on.Contains(file, StringComparer.OrdinalIgnoreCase);

    public void SetPatch(RunnerProfile p, string file, bool on)
    {
        if (!Patches.TryGetValue(p.Id, out var list)) Patches[p.Id] = list = new();
        list.RemoveAll(f => string.Equals(f, file, StringComparison.OrdinalIgnoreCase));
        if (on) list.Add(file);
        if (list.Count == 0) Patches.Remove(p.Id);
    }

    /// <summary>The runner's experimental patches that are on, in the profile's order.</summary>
    public IReadOnlyList<ExperimentalPatch> PatchesOn(RunnerProfile p, MacRunnerExtras extras) =>
        extras.Patches.Where(x => IsPatchOn(p, x.File)).ToList();

    /// <summary>Never throws: a missing or unreadable file gives the defaults.</summary>
    public static MacSettings Load()
    {
        try
        {
            if (File.Exists(MacPaths.SettingsFile))
            {
                var s = JsonSerializer.Deserialize<MacSettings>(File.ReadAllText(MacPaths.SettingsFile)) ?? new();
                s.Upscaler = new Dictionary<string, string>(s.Upscaler ?? new(), StringComparer.OrdinalIgnoreCase);
                s.FidelityFxDir ??= "";
                s.ToolkitDmg ??= "";
                s.Patches = new Dictionary<string, List<string>>(s.Patches ?? new(), StringComparer.OrdinalIgnoreCase);
                return s;
            }
        }
        catch (Exception) { /* unreadable: defaults */ }
        return new MacSettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(MacPaths.SettingsFile)!);
        File.WriteAllText(MacPaths.SettingsFile, JsonSerializer.Serialize(this, Options));
    }

    /// <summary>The runner's upscaler: the saved choice if the runner supports it, else its first supported one,
    /// else "off".</summary>
    public string UpscalerFor(RunnerProfile p, MacRunnerExtras extras)
    {
        if (Upscaler.TryGetValue(p.Id, out var saved) && (saved == "off" || extras.Upscalers.Contains(saved)))
            return extras.Upscalers.Count == 0 ? "off" : saved;
        return extras.Upscalers.Count > 0 ? extras.Upscalers[0] : "off";
    }

    public static string Label(string upscaler) => upscaler switch
    {
        "game" => "Upscaler: Game",
        "fsr" => "Upscaler: FSR",
        _ => "Upscaler: Off"
    };
}
