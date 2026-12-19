// SPDX-License-Identifier: GPL-3.0-only
using System.Net;
using System.Security.Cryptography;

namespace AmericasLauncher.Mac;

internal static class VodkaMultiplayer
{
    internal static Dictionary<string, string> Prepare(string mode, string folder, string source, string data, Action<string>? pin = null)
    {
        var required = mode switch
        {
            "SixM" => new[] { "sixm.dll", "sixm_host.dll" },
            "VI:MP" => new[] { "ViceHook.dll", "vimp.asi" },
            _ => throw new ArgumentException("Unsupported multiplayer client.")
        };
        // VODKA also searches beside vodka.exe, even with LARP_MODS_DIR set.
        var adjacent = Path.Combine(source, "target/x86_64-pc-windows-gnullvm/macdev/mods");
        if (Directory.Exists(adjacent) || new DirectoryInfo(adjacent).LinkTarget != null)
            throw new InvalidDataException("Use a clean VODKA build without a sibling mods folder.");
        if (!Path.IsPathFullyQualified(folder) || folder.Contains('\\') || new DirectoryInfo(folder).LinkTarget != null)
            throw new InvalidDataException("Select a dedicated local client folder.");
        foreach (var entry in new DirectoryInfo(folder).EnumerateFileSystemInfos())
        {
            if (entry.LinkTarget != null || entry is DirectoryInfo ||
                (entry.Extension.ToLowerInvariant() is ".dll" or ".asi" && !required.Contains(entry.Name)))
                throw new InvalidDataException("Use a flat client folder without links or extra plugins.");
        }
        foreach (var name in required)
        {
            var path = Path.Combine(folder, name);
            using var stream = File.OpenRead(path);
            var expected = File.ReadAllText(path + ".sha256").Trim().Split(' ')[0];
            pin?.Invoke(expected);
            if (stream.Length == 0 || !Convert.ToHexString(SHA256.HashData(stream)).Equals(expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Check the verified SHA-256 for {name}.");
        }
        static string Windows(string path) => "Z:" + path.Replace('/', '\\');
        var root = Path.Combine(data, mode == "SixM" ? "sixm" : "vimp");
        var env = new Dictionary<string, string>
        {
            ["VODKA_COMPARE_BIN"] = "", ["VODKA_COMPARE_TRANSLATOR"] = "",
            ["VODKA_PROFILE"] = "macdev", ["VODKA_SKIP_BUILD"] = "1",
            ["LARP_MODS"] = Windows(folder), ["LARP_MODS_DIR"] = Windows(folder), ["LARP_NO_MODS"] = "0", ["LARP_MODS_WATCH"] = "0",
            ["LARP_DATA_DIR"] = Windows(Path.Combine(root,"data")),
            ["LARP_CACHE_DIR"] = Windows(Path.Combine(root,"cache"))
        };
        if (mode == "VI:MP")
        {
            var address = File.ReadAllText(Path.Combine(folder,"server.txt")).Trim();
            if (!IPEndPoint.TryParse(address, out var ep) || ep.Port < 1024 ||
                ep.Address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork || ep.ToString() != address)
                throw new InvalidDataException("Use a numeric IPv4:port in server.txt (port 1024 or higher).");
            env["VIMP_SERVER"] = address;
            env["VIMP_VOICE"] = env["VIMP_LOG_UPLOAD"] = env["VIMP_LOG_UPLOAD_PREVIOUS"] = "0";
        }
        return env;
    }
}
