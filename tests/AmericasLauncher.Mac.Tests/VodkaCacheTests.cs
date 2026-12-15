// SPDX-License-Identifier: GPL-3.0-only
using AmericasLauncher.Mac;
namespace AmericasLauncher.Tests;

public class VodkaCacheTests
{
    [Fact]
    public void ReportsOnlyKnownCacheLeavesAndIgnoresLinks()
    {
        var root = Directory.CreateTempSubdirectory().FullName;
        try
        {
            string P(string path) => Path.Combine(root, path);
            foreach (var path in new[] { "home/cache/d3dmetal-a/shaders", "home/cache/d3dmetal-a/pipelines",
                "home/cache/d3dmetal-a/images", "home/data", "mp/sixm/cache/shaders", "mp/vimp/cache/pipelines",
                "mp/vimp/data", "metal/vodka.exe", "metal/other.exe" })
                Directory.CreateDirectory(P(path));
            if (!OperatingSystem.IsWindows())
                Directory.CreateSymbolicLink(P("mp/vimp/cache/shaders"), P("home/data"));
            var found = VodkaCaches.Find(P("home"), P("mp"), P("metal")).Select(e => e.Path).ToArray();
            Assert.Equal(5, found.Length);
            Assert.Contains(P("metal/vodka.exe"), found);
            Assert.Contains(P("mp/sixm/cache/shaders"), found);
            Assert.Contains(P("mp/vimp/cache/pipelines"), found);
            Assert.DoesNotContain(P("mp/vimp/cache/shaders"), found);
            Assert.DoesNotContain(P("home/cache/d3dmetal-a/images"), found);
        }
        finally { Directory.Delete(root, true); }
    }
}
