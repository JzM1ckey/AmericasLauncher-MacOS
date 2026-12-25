// SPDX-License-Identifier: GPL-3.0-only
using AmericasLauncher.Mac;
using System.Security.Cryptography;
namespace AmericasLauncher.Tests;

public class VodkaMultiplayerTests
{
    [Theory]
    [InlineData("SixM", "sixm.dll", "sixm_host.dll")]
    [InlineData("VI:MP", "ViceHook.dll", "vimp.asi")]
    public void Isolates_clients_and_checks_pins(string mode, string first, string second)
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var folder = root.CreateSubdirectory("client files").FullName;
            foreach (var name in new[] { first, second })
            {
                var path = Path.Combine(folder, name);
                File.WriteAllText(path, "fixture");
                File.WriteAllText(path + ".sha256", Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))));
            }
            var server = Path.Combine(folder,"server.txt");
            File.WriteAllText(server, "192.0.2.1:7777");
            Dictionary<string,string> Prepare() => VodkaMultiplayer.Prepare(mode, folder, root.FullName, root.FullName);
            var env = Prepare();
            Assert.Equal(mode == "VI:MP", env.ContainsKey("VIMP_SERVER"));
            Assert.Contains(mode == "VI:MP" ? "vimp" : "sixm", env["LARP_DATA_DIR"]);
            Assert.NotEqual(env["LARP_DATA_DIR"], env["LARP_CACHE_DIR"]);
            if (mode == "VI:MP")
            {
                File.WriteAllText(server, "bad");
                Assert.Throws<InvalidDataException>(() => Prepare());
                File.WriteAllText(server, "192.0.2.1:7777");
            }
            var sibling = root.CreateSubdirectory("target/x86_64-pc-windows-gnullvm/macdev/mods");
            Assert.Throws<InvalidDataException>(() => Prepare());
            sibling.Delete();
            File.WriteAllText(Path.Combine(folder,"extra.ASI"),"x");
            Assert.Throws<InvalidDataException>(() => Prepare());
            File.Delete(Path.Combine(folder,"extra.ASI"));
            File.WriteAllText(Path.Combine(folder,first),"changed");
            Assert.Throws<InvalidDataException>(() => Prepare());
        }
        finally { root.Delete(true); }
    }
}
