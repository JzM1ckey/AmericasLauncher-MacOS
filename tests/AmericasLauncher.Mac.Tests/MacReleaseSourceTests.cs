// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>A runner that comes as a zip from its GitHub releases (larp-macos since 2.3).</summary>
public class MacReleaseSourceTests : IDisposable
{
    private const string Marker = ".x-release", Built = "engine/x.exe";
    private readonly string _root = Path.Combine(TestAppBuilder.Home, "release-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly RunnerProfile _p = new() { Id = "x-runner", Name = "X", GitUrl = "https://github.com/Own/x" };
    private readonly List<string> _log = new();
    private string Dir => RunnerService.SourceDir(_p);

    public MacReleaseSourceTests() { Directory.CreateDirectory(_root); RunnerService.CustomRunnersRoot = Path.Combine(_root, "runners"); }

    public void Dispose() { RunnerService.CustomRunnersRoot = ""; Directory.Delete(_root, true); }

    private sealed class Fake(string json, byte[] zip) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = r.RequestUri!.Host == "api.github.com" ? new StringContent(json) : new ByteArrayContent(zip)
            });
    }

    private void Put(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private MacReleaseSource Release(string version, string? sha = null, string extra = "")
    {
        var top = Path.Combine(_root, "zip-" + version, "x-" + version);
        Put(Path.Combine(top, Built), "exe " + version);
        Put(Path.Combine(top, "LICENSE"), "licence " + version);
        Put(Path.Combine(top, "user", "settings.ini"), "from the zip");
        Put(Path.Combine(top, Marker), $"# note\nversion={version}\nreplace=engine\nreplace=LICENSE\n{extra}");
        var zip = Path.Combine(_root, version + ".zip");
        using (var ditto = Process.Start("/usr/bin/ditto", ["-c", "-k", "--keepParent", top, zip])) ditto.WaitForExit();
        var bytes = File.ReadAllBytes(zip);
        sha ??= Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        return new(new HttpClient(new Fake($$"""
            { "tag_name": "v{{version}}", "assets": [
              { "name": "x-{{version}}.zip.sig", "digest": "sha256:00", "browser_download_url": "https://github.com/own/x/releases/download/v/x.sig" },
              { "name": "x-{{version}}.zip", "digest": "sha256:{{sha}}", "browser_download_url": "https://github.com/Own/x/releases/download/v{{version}}/x-{{version}}.zip" } ] }
            """, bytes)));
    }

    private Task<bool> Update(MacReleaseSource s) => s.UpdateAsync(_p, Marker, Built, _log.Add);

    [Fact]
    public async Task Installs_Then_Updates_And_Keeps_The_Players_Folder()
    {
        var first = Release("1.0");
        Assert.Equal(UpdateStatus.NotInstalled, await first.CheckAsync(_p, Marker));
        Assert.True(await Update(first), string.Join('\n', _log));
        Assert.Equal("1.0", MacReleaseSource.InstalledVersion(_p, Marker));
        Assert.Equal(UpdateStatus.UpToDate, await first.CheckAsync(_p, Marker));

        File.WriteAllText(Path.Combine(Dir, "user", "settings.ini"), "mine");
        Put(Path.Combine(Dir, "engine", "gone-in-2.txt"), "");
        var second = Release("2.0");
        Assert.Equal(UpdateStatus.UpdateAvailable, await second.CheckAsync(_p, Marker));
        Assert.True(await Update(second), string.Join('\n', _log));
        Assert.Equal("exe 2.0", File.ReadAllText(Path.Combine(Dir, Built)));
        Assert.Equal("licence 2.0", File.ReadAllText(Path.Combine(Dir, "LICENSE")));
        Assert.False(File.Exists(Path.Combine(Dir, "engine", "gone-in-2.txt")));
        Assert.Equal("mine", File.ReadAllText(Path.Combine(Dir, "user", "settings.ini")));
        Assert.False(Directory.Exists(Path.Combine(Dir, ".launcher-update")));
    }

    [Fact]
    public async Task A_Copy_From_The_Git_Repository_Is_Updated_And_Keeps_Its_Config()
    {
        Put(Path.Combine(Dir, ".git", "HEAD"), "ref: refs/heads/main");
        Put(Path.Combine(Dir, Built), "old");
        Put(Path.Combine(Dir, "config", "macos.ini"), "game_dir = /g");
        var s = Release("3.0");
        Assert.Equal(UpdateStatus.UpdateAvailable, await s.CheckAsync(_p, Marker));
        Assert.True(await Update(s), string.Join('\n', _log));
        Assert.Equal("exe 3.0", File.ReadAllText(Path.Combine(Dir, Built)));
        Assert.Equal("game_dir = /g", File.ReadAllText(Path.Combine(Dir, "config", "macos.ini")));
    }

    [Theory]
    [InlineData("0000000000000000000000000000000000000000000000000000000000000000", "", "does not match")]
    [InlineData("none", "", "has no SHA-256")]
    [InlineData(null, "replace=user\n", "would replace")]
    [InlineData(null, "replace=../other\n", "would replace")]
    public async Task A_Wrong_Zip_Changes_Nothing(string? sha, string extra, string says)
    {
        Put(Path.Combine(Dir, Built), "old");
        Assert.False(await Update(Release("4.0", sha, extra)));
        Assert.Contains(_log, l => l.Contains(says));
        Assert.Equal("old", File.ReadAllText(Path.Combine(Dir, Built)));
        Assert.Equal([Path.Combine(Dir, "engine")], Directory.GetFileSystemEntries(Dir));
    }

    [Fact]
    public void A_Failed_Swap_Puts_Everything_Back()
    {
        var from = Path.Combine(_root, "from");
        var to = Path.Combine(_root, "to");
        var aside = Path.Combine(_root, "aside");
        Put(Path.Combine(from, "a.txt"), "new"); Put(Path.Combine(from, "b.txt"), "new");
        Put(Path.Combine(from, Marker), "version=2\nreplace=a.txt\nreplace=b.txt\n");
        Put(Path.Combine(to, "a.txt"), "old"); Put(Path.Combine(to, "b.txt"), "old");
        Put(Path.Combine(aside, "b.txt"), "in the way");   // the second move aside fails
        Assert.ThrowsAny<IOException>(() => MacReleaseSource.Replace(from, to, Marker, aside));
        Assert.Equal("old", File.ReadAllText(Path.Combine(to, "a.txt")));
        Assert.Equal("old", File.ReadAllText(Path.Combine(to, "b.txt")));
        Assert.False(File.Exists(Path.Combine(to, Marker)));
    }

    [Fact]
    public void A_Zip_From_Elsewhere_Is_Not_Taken() => Assert.Null(MacReleaseSource.Parse(
        """{ "tag_name": "v1", "assets": [ { "name": "x-1.zip", "browser_download_url": "https://github.com/other/x/releases/download/v1/x-1.zip" } ] }""", "own/x"));

    [Fact]
    public void The_Game_Folder_Is_Not_Written_Before_The_Runner_Made_Its_Settings()
    {
        MacGameDirIni.Write(_p, "user/settings.ini", "/g", _log.Add, create: false);
        Assert.False(File.Exists(Path.Combine(Dir, "user", "settings.ini")));
        Put(Path.Combine(Dir, "user", "settings.ini"), "game_dir =\nconsole = series-x\n");
        MacGameDirIni.Write(_p, "user/settings.ini", "/g", _log.Add, create: false);
        Assert.Equal("game_dir = /g\nconsole = series-x\n", File.ReadAllText(Path.Combine(Dir, "user", "settings.ini")));
    }

    [Fact]
    public void An_Older_Copys_Settings_Are_Used_Until_The_Runner_Carried_Them_Over()
    {
        const string ini = "user/settings.ini";
        var old = Path.Combine(Dir, "config", "macos.ini");
        Put(old, "game_dir = /old\nconsole = series-x\nLARP_FRAME_RATE = 40\n");
        Assert.Equal("series-x", MacGameDirIni.ConsoleOf(_p, ini));
        MacGameDirIni.SetConsole(_p, ini, "series-s");
        MacGameDirIni.Write(_p, ini, "/g", _log.Add, create: false);
        // A new file here would keep the runner from carrying the rest over.
        Assert.False(File.Exists(Path.Combine(Dir, "user", "settings.ini")));
        Assert.Equal("game_dir = /g\nconsole = series-s\nLARP_FRAME_RATE = 40\n", File.ReadAllText(old));
        Put(Path.Combine(Dir, "user", "settings.ini"), "console = series-x\n");
        Assert.Equal("series-x", MacGameDirIni.ConsoleOf(_p, ini));
    }
}
