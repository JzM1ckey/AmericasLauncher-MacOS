// SPDX-License-Identifier: GPL-2.0-only
using System.Reflection.PortableExecutable;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>One native mod in a runner's mods folder. <see cref="File"/> ends in .off while the mod is turned off.</summary>
public sealed record MacMod(string File, string Name, bool On);

/// <summary>
/// Native mods (.dll and .asi) for the runners whose loader takes a folder: WinMac (WINMAC_MODS_DIR) and Vodka macOS
/// (LARP_MODS_DIR). They live in the launcher's own folder, one per runner, so updating or removing a runner leaves
/// them alone. The loaders read the folder's top level by extension: a mod is turned off by adding .off to its name.
/// </summary>
public static class MacMods
{
    private const string Off = ".off";
    private static readonly Dictionary<string, string> FolderVariables = new()
    {
        ["winmac"] = "WINMAC_MODS_DIR",
        ["vodka-macos"] = "LARP_MODS_DIR",
    };

    public static bool Supports(RunnerProfile p) => FolderVariables.ContainsKey(p.Id);

    public static string FolderOf(RunnerProfile p) => Path.Combine(Paths.Root, "mods", p.Id);

    public static List<MacMod> List(RunnerProfile p)
    {
        var dir = FolderOf(p);
        if (!Directory.Exists(dir)) return [];
        return Directory.EnumerateFiles(dir)
            .Select(f => (File: f, On: !f.EndsWith(Off, StringComparison.OrdinalIgnoreCase)))
            .Select(f => new MacMod(f.File, Path.GetFileName(f.On ? f.File : f.File[..^Off.Length]), f.On))
            .Where(m => IsMod(m.Name))
            .OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static bool IsMod(string name) => Path.GetExtension(name).ToLowerInvariant() is ".dll" or ".asi";

    /// <summary>Copies the chosen files into the runner's mods folder and returns what could not be added and why.
    /// A mod that is there already is replaced and stays on or off; a settings file that is there is kept.</summary>
    public static List<string> Add(RunnerProfile p, IEnumerable<string> files)
    {
        var problems = new List<string>();
        var dir = Directory.CreateDirectory(FolderOf(p)).FullName;
        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            var target = Path.Combine(dir, name);
            try
            {
                if (IsMod(name))
                {
                    if (!IsWindowsX64Library(file)) { problems.Add($"{name}: not a 64-bit Windows mod."); continue; }
                    if (File.Exists(target + Off)) target += Off;
                }
                else if (File.Exists(target)) { problems.Add($"{name}: already there, kept as it is."); continue; }
                if (Path.GetFullPath(file) != target) File.Copy(file, target, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { problems.Add($"{name}: {ex.Message}"); }
        }
        return problems;
    }

    /// <summary>Reads the file's headers only; nothing in it is run.</summary>
    private static bool IsWindowsX64Library(string file)
    {
        try
        {
            using var pe = new PEReader(File.OpenRead(file));
            return pe.PEHeaders is { IsDll: true, CoffHeader.Machine: Machine.Amd64 };
        }
        catch (BadImageFormatException) { return false; }
    }

    public static void SetOn(MacMod mod, bool on)
    {
        if (mod.On != on) File.Move(mod.File, on ? mod.File[..^Off.Length] : mod.File + Off);
    }

    /// <summary>Points the runner's loader at its mods folder when a mod is on. The player's own launch option wins.</summary>
    public static void Prepare(RunnerProfile p, IDictionary<string, string?> env, bool crossArch, IReadOnlyList<string> args, Action<string> log)
    {
        if (!FolderVariables.TryGetValue(p.Id, out var variable)) return;
        var on = List(p).Where(m => m.On).ToList();
        if (on.Count == 0 || !string.IsNullOrWhiteSpace(env.TryGetValue(variable, out var own) ? own : null)) return;
        env[variable] = "Z:" + FolderOf(p).Replace('/', '\\');   // Wine's name for a Mac path
        if (crossArch && p.Id == "vodka-macos" && !LinkCrossArch(p, env, args, log)) return;
        log($"Mods: {string.Join(", ", on.Select(m => m.Name))}");
    }

    /// <summary>Vodka macOS's CrossArch start drops LARP_MODS_DIR and reads only the mods folder beside its own copy of
    /// the game's host (translator.py), so that folder becomes a link to the launcher's. One the player made is kept.</summary>
    private static bool LinkCrossArch(RunnerProfile p, IDictionary<string, string?> env, IReadOnlyList<string> args, Action<string> log)
    {
        var home = env.TryGetValue("LARP_MACOS_HOME", out var h) && !string.IsNullOrWhiteSpace(h) ? h
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache", "vodka-macos");
        var variant = (args.Contains("--no-arm64ec") ? "crossarch" : "crossarch-ec") + (args.Contains("--series-x") ? "-x1080" : "");
        var link = Path.Combine(home, "translator-comparison", ".play", variant, "bin", "mods");
        try
        {
            var there = new DirectoryInfo(link);
            if (there.LinkTarget == FolderOf(p)) return true;
            if (there.LinkTarget != null || there.Exists)
            {
                log($"[!] Mods: Vodka macOS uses its own mods folder, not the launcher's: {link}");
                return false;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(link)!);
            Directory.CreateSymbolicLink(link, FolderOf(p));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!] Mods: " + ex.Message);
            return false;
        }
    }
}
