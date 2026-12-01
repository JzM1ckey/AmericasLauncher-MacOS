// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Apple's Metal Shader Converter (libmetalirconverter.dylib), which native runners such as BareMetalVI load to
/// turn shaders into Metal. Apple's installer puts it in /usr/local/lib; the D3DMetal in a VIctory runner's Wine
/// (from the Game Porting Toolkit) carries a copy of version 3, x86_64, that works as well, so a Mac with VIctory
/// Halfwave or VIctory-macOS installed needs no extra download.
/// </summary>
public static class MacShaderConverter
{
    /// <summary>Where the converter is inside a VIctory runner's source folder.</summary>
    public static readonly string InWine = Path.Combine("target", "wine-cx", "lib", "external", "D3DMetal.framework",
        "Versions", "A", "Resources", "libmetalirconverter.dylib");

    private static readonly string[] AppleInstalls = ["/usr/local/lib/libmetalirconverter.dylib", "/opt/metal-shaderconverter/lib/libmetalirconverter.dylib"];

    /// <summary>The converter to use, or null: Apple's install first, then the one in any runner's Wine.</summary>
    public static string? Find() => Find(AppleInstalls, Path.Combine(RunnerService.EffectiveRunnersRoot, "sources"));

    public static string? Find(IEnumerable<string> appleInstalls, string runnersRoot)
    {
        foreach (var path in appleInstalls)
            if (File.Exists(path)) return path;
        if (!Directory.Exists(runnersRoot)) return null;
        foreach (var runner in Directory.EnumerateDirectories(runnersRoot).Order(StringComparer.Ordinal))
        {
            var path = Path.Combine(runner, InWine);
            if (File.Exists(path)) return path;
        }
        return null;
    }
}
