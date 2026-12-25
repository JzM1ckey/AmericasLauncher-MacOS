// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// A runner that is published as a zip on its GitHub releases instead of in its git repository (mac.releaseMarker:
/// larp-macos since 2.3, whose repository only holds a README). The zip has one folder; the marker file in it gives
/// the version ("version=3.2") and what an update replaces ("replace=engine", "app=Play.app"). Everything else in
/// the runner's folder (user/ with saves and settings, an older copy's config/) stays as it is.
/// </summary>
public sealed class MacReleaseSource(HttpClient http)
{
    public sealed record Release(string Version, string Name, string Url, string? Sha256);

    private static readonly TimeSpan CheckEvery = TimeSpan.FromMinutes(10);
    private readonly Dictionary<string, (DateTime At, Release Release)> _checked = new();   // UI thread and its continuations

    /// <summary>The version of the copy that is there, or "" (no copy, or one from the git repository).</summary>
    public static string InstalledVersion(RunnerProfile p, string marker)
    {
        try { return Values(File.ReadAllLines(Path.Combine(RunnerService.SourceDir(p), marker)), "version").FirstOrDefault() ?? ""; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; }
    }

    /// <summary>The release's zip ("name-3.2.zip" of tag v3.2, downloaded from this repository), or null.</summary>
    internal static Release? Parse(string json, string repo)
    {
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        var version = Str(r, "tag_name").TrimStart('v', 'V');
        if (version == "" || !r.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        var name = $"{repo.Split('/')[^1]}-{version}.zip";
        foreach (var a in assets.EnumerateArray())
        {
            var url = Str(a, "browser_download_url");
            if (!Str(a, "name").Equals(name, StringComparison.OrdinalIgnoreCase)
                || !url.StartsWith($"https://github.com/{repo}/releases/download/", StringComparison.OrdinalIgnoreCase)) continue;
            return new Release(version, name, url, MacLauncherUpdater.Sha256Of(Str(a, "digest")));
        }
        return null;
    }

    private async Task<Release?> LatestAsync(RunnerProfile p, CancellationToken ct)
    {
        var repo = MacRunnerOrder.RepoOf(p.GitUrl);
        using var res = await http.GetAsync($"https://api.github.com/repos/{repo}/releases/latest", ct);
        res.EnsureSuccessStatusCode();
        var release = Parse(await res.Content.ReadAsStringAsync(ct), repo);
        lock (_checked)
            if (release != null) _checked[p.Id] = (DateTime.UtcNow, release);
        return release;
    }

    /// <summary>Whether the latest release is another version than the copy that is there. A copy from the git
    /// repository has no version, so it always has an update.</summary>
    public async Task<UpdateStatus> CheckAsync(RunnerProfile p, string marker, CancellationToken ct = default)
    {
        if (!Directory.Exists(RunnerService.SourceDir(p))) return UpdateStatus.NotInstalled;
        try
        {
            Release? latest = null;
            lock (_checked)
                if (_checked.TryGetValue(p.Id, out var c) && DateTime.UtcNow - c.At < CheckEvery) latest = c.Release;
            latest ??= await LatestAsync(p, ct);
            if (latest == null) return UpdateStatus.Unknown;
            return latest.Version == InstalledVersion(p, marker) ? UpdateStatus.UpToDate : UpdateStatus.UpdateAvailable;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            return UpdateStatus.Unknown;
        }
    }

    /// <summary>Downloads the latest release, checks its SHA-256 and puts it in the runner's folder. Nothing of it
    /// is run. True when the copy that is there is the latest.</summary>
    public async Task<bool> UpdateAsync(RunnerProfile p, string marker, string builtFile, Action<string> log, CancellationToken ct = default)
    {
        if (RunnerService.LinkedExe(p) != null)
        {
            log($"[!!] {p.Name} is your own copy: update it yourself.");
            return false;
        }
        var dir = RunnerService.SourceDir(p);
        string? work = null;
        try
        {
            log($"=== {p.Name}: checking its latest release ===");
            if (await LatestAsync(p, ct) is not { } release)
            {
                log("[!!] The latest release has no zip this launcher knows.");
                return false;
            }
            if (release.Version == InstalledVersion(p, marker) && File.Exists(Path.Combine(dir, builtFile)))
            {
                log($"[ok] {p.Name} {release.Version} is the latest release.");
                return true;
            }
            if (release.Sha256 == null)
            {
                log($"[!!] {release.Name} has no SHA-256 to check the download against, so it was not installed.");
                return false;
            }
            var exe = Path.GetFileName(builtFile);
            if (await ProcessRunner.RunAndCaptureAsync("pgrep", $"-f \"{exe.Replace(".", "[.]")} run\"", null) != "")
            {
                log($"[!!] {p.Name} is running. Quit the game first.");
                return false;
            }

            // Beside the files it replaces: moving within one disk is all or nothing.
            work = Path.Combine(dir, ".launcher-update");
            if (Directory.Exists(work)) Directory.Delete(work, recursive: true);   // an update that was cut off
            Directory.CreateDirectory(work);
            var zip = Path.Combine(work, "release.zip");
            log($"Downloading {release.Url}");
            using (var res = await http.GetAsync(release.Url, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                res.EnsureSuccessStatusCode();
                await using var from = await res.Content.ReadAsStreamAsync(ct);
                await using var to = File.Create(zip);
                await from.CopyToAsync(to, ct);
            }
            await using (var downloaded = File.OpenRead(zip))
                if (!Convert.ToHexString(await SHA256.HashDataAsync(downloaded, ct)).Equals(release.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    log("[!!] The downloaded zip does not match the release's SHA-256, so it was not installed.");
                    return false;
                }
            log("[ok] SHA-256 matches the release.");
            var unpacked = Path.Combine(work, "new");
            if (await ProcessRunner.RunAsync("/usr/bin/ditto", "-x -k release.zip new", work, log, ct) != 0)
            {
                log("[!!] The downloaded zip could not be unpacked.");
                return false;
            }
            var folders = Directory.GetDirectories(unpacked);
            if (folders.Length != 1 || !File.Exists(Path.Combine(folders[0], marker)) || !File.Exists(Path.Combine(folders[0], builtFile)))
            {
                log($"[!!] The zip is not laid out as expected ({marker} and {builtFile} in one folder), so it was not installed.");
                return false;
            }
            ct.ThrowIfCancellationRequested();
            Replace(folders[0], dir, marker, Path.Combine(work, "old"));
            log($"[ok] {p.Name} {release.Version} downloaded. Your saves and settings (user/) were not touched.");
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or UnauthorizedAccessException or JsonException
                                       or TaskCanceledException && !ct.IsCancellationRequested)
        {
            log($"[!!] {p.Name} was not updated: {ex.Message}");
            return false;
        }
        finally
        {
            try { if (work != null && Directory.Exists(work)) Directory.Delete(work, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { log("[!] " + ex.Message); }
        }
    }

    /// <summary>Swaps in what the new copy's marker names (and the marker itself, last); its other files are only
    /// added where there are none. When a step fails, everything goes back as it was.</summary>
    internal static void Replace(string from, string to, string marker, string aside)
    {
        var lines = File.ReadAllLines(Path.Combine(from, marker));
        var replaced = Values(lines, "replace").Concat(Values(lines, "app")).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (replaced.FirstOrDefault(n => n.Contains('/') || n.StartsWith('.') || n.Equals("user", StringComparison.OrdinalIgnoreCase)) is { } odd)
            throw new IOException($"the release would replace \"{odd}\"");
        Directory.CreateDirectory(aside);
        var done = new List<(string Name, bool HadOld)>();
        try
        {
            foreach (var name in Directory.GetFileSystemEntries(from).Select(e => Path.GetFileName(e)!).OrderBy(n => n == marker))
            {
                var target = Path.Combine(to, name);
                var had = Path.Exists(target);
                if (had && name != marker && !replaced.Contains(name)) continue;
                if (had) Move(target, Path.Combine(aside, name));
                done.Add((name, had));
                Move(Path.Combine(from, name), target);
            }
        }
        catch
        {
            foreach (var (name, had) in Enumerable.Reverse(done))
            {
                var target = Path.Combine(to, name);
                if (Path.Exists(target)) Move(target, Path.Combine(from, name));
                if (had) Move(Path.Combine(aside, name), target);
            }
            throw;
        }
    }

    private static void Move(string from, string to)
    {
        if (Directory.Exists(from)) Directory.Move(from, to);
        else File.Move(from, to);
    }

    private static IEnumerable<string> Values(IEnumerable<string> lines, string key) =>
        lines.Where(l => l.StartsWith(key + "=", StringComparison.Ordinal)).Select(l => l[(key.Length + 1)..].Trim()).Where(v => v != "");

    private static string Str(JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
