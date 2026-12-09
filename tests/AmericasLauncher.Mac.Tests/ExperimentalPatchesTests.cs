// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class ExperimentalPatchesTests : IDisposable
{
    private readonly FakeRunner _fake = FakeRunner.Create();
    private readonly MacRunnerCatalog _catalog = MacRunnerCatalog.Load();
    private readonly List<string> _log = new();
    private readonly string _patchFile = $"test-{Guid.NewGuid():N}.patch";

    public ExperimentalPatchesTests() => _fake.UseOwnRunnersFolder();

    public void Dispose()
    {
        RunnerService.CustomRunnersRoot = "";
        File.Delete(Path.Combine(RunnerService.PatchesDir, _patchFile));
    }

    private string Log { get { lock (_log) return string.Join('\n', _log); } }
    private void AddLine(string line) { lock (_log) _log.Add(line); }

    /// <summary>A patch that adds a line to the fake runner's tracked setup.sh, made with git diff.</summary>
    private ExperimentalPatch MakePatch()
    {
        var setup = Path.Combine(_fake.Repo, "setup.sh");
        var original = File.ReadAllText(setup);
        File.AppendAllText(setup, "echo patched\n");
        var diff = Git(_fake.Repo, "diff");
        File.WriteAllText(setup, original);
        Directory.CreateDirectory(RunnerService.PatchesDir);
        File.WriteAllText(Path.Combine(RunnerService.PatchesDir, _patchFile), diff);
        return new ExperimentalPatch(_patchFile, "Test patch", "Adds a line.", "In tests.",
            [new RecommendedSetting { Name = "PATCH_VAR", Value = "on", Description = "Read by the patch." }]);
    }

    private bool Patched(RunnerProfile p) =>
        File.ReadAllText(Path.Combine(RunnerService.SourceDir(p), "setup.sh")).Contains("echo patched");

    private static string Git(string dir, string args)
    {
        using var p = Process.Start(new ProcessStartInfo("git", args)
            { WorkingDirectory = dir, UseShellExecute = false, RedirectStandardOutput = true })!;
        var output = p.StandardOutput.ReadToEnd();
        p.WaitForExit();
        return output;
    }

    [AvaloniaFact]
    public void MacBox_Runs_As_Published_With_Three_Experimental_Patches_To_Choose()
    {
        var macbox = _catalog.Profiles.Single(p => p.Id == "macbox");
        Assert.Empty(macbox.Patches);   // nothing is put on the source unless the user turns it on
        var patches = _catalog.Extras(macbox).Patches;
        Assert.Equal(["macbox-16gb-memory.patch", "macbox-18gb-memory.patch", "macbox-m1-converter-flags.patch"],
            patches.Select(x => x.File));
        foreach (var patch in patches)
        {
            Assert.True(File.Exists(MacExperimentalPatches.PathOf(patch)), patch.File);
            Assert.NotEqual("", patch.Description);
            Assert.NotEqual("", patch.When);
            Assert.All(patch.Env, e => Assert.NotEqual("", e.Description));
        }
        Assert.Contains(patches[0].Env, e => e.Name == "MACBOX_TARGETS_IN_TITLE" && e.Value == "1");
        Assert.Empty(_catalog.Extras(_catalog.Profiles.Single(p => p.Id == "baremetalvi")).Patches);
    }

    [AvaloniaFact]
    public void The_18_GB_Patch_Is_The_16_GB_Code_Without_Writing_Over_The_Games_Memory()
    {
        var patches = _catalog.Extras(_catalog.Profiles.Single(p => p.Id == "macbox")).Patches;
        var p16 = patches.Single(x => x.File == "macbox-16gb-memory.patch");
        var p18 = patches.Single(x => x.File == "macbox-18gb-memory.patch");
        Assert.Equal([p18], MacExperimentalPatches.SameCode(p16, patches));
        Assert.Equal([p16], MacExperimentalPatches.SameCode(p18, patches));
        Assert.Empty(MacExperimentalPatches.SameCode(patches.Single(x => x.File == "macbox-m1-converter-flags.patch"), patches));
        foreach (var name in new[] { "MACBOX_TARGETS_IN_TITLE", "MACBOX_TARGETS_SCATTERED", "MACBOX_JOIN_VIEWS", "MACBOX_TWINS_IN_TITLE", "MACBOX_COLD_UNRESIDENT" })
            Assert.Contains(p18.Env, e => e.Name == name && e.Value == "0");
        Assert.Contains(p18.Env, e => e.Name == "MACBOX_READ_MARKS" && e.Value == "1");
        Assert.Contains(p18.Env, e => e.Name == "MACBOX_STREAM_BUDGET_MB" && e.Value == "2500");
    }

    [AvaloniaFact]
    public void Switches_Are_Saved_Per_Runner()
    {
        var macbox = _catalog.Profiles.Single(p => p.Id == "macbox");
        var settings = new MacSettings();
        settings.SetPatch(macbox, "macbox-16gb-memory.patch", true);
        Assert.True(settings.IsPatchOn(macbox, "macbox-16gb-memory.patch"));
        Assert.False(settings.IsPatchOn(macbox, "macbox-m1-converter-flags.patch"));
        Assert.Equal(["macbox-16gb-memory.patch"], settings.PatchesOn(macbox, _catalog.Extras(macbox)).Select(x => x.File));
        settings.SetPatch(macbox, "macbox-16gb-memory.patch", false);
        Assert.Empty(settings.Patches);
    }

    [AvaloniaFact]
    public async Task A_Patch_Goes_On_And_Off_The_Source_And_Comes_Back_After_An_Update()
    {
        var patch = MakePatch();
        var p = _fake.Profile(_catalog);
        Assert.True(await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, new AppConfig(), AddLine), Log);
        Assert.False(Patched(p));

        Assert.True(await MacExperimentalPatches.SetAsync(p, patch, true, AddLine), Log);
        Assert.True(Patched(p));
        Assert.True(await MacExperimentalPatches.IsAppliedAsync(p, patch));
        Assert.True(await MacExperimentalPatches.SetAsync(p, patch, true, AddLine));   // twice is fine
        Assert.True(await MacExperimentalPatches.SetAsync(p, patch, false, AddLine), Log);
        Assert.False(Patched(p));

        // The update resets the source; a patch that is on is put back after it.
        var installer = new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac(), patchesOn: _ => [patch]);
        Assert.True(await installer.UpdateSourceAsync(p, AddLine, reviewStep: false), Log);
        Assert.True(Patched(p), Log);
    }

    [AvaloniaFact]
    public async Task A_Patch_That_Does_Not_Fit_Changes_Nothing()
    {
        var p = _fake.Profile(_catalog);
        Assert.True(await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, new AppConfig(), AddLine), Log);
        File.WriteAllText(Path.Combine(RunnerService.PatchesDir, _patchFile),
            "--- a/setup.sh\n+++ b/setup.sh\n@@ -1,1 +1,1 @@\n-no such line\n+other line\n");
        var patch = new ExperimentalPatch(_patchFile, "Stale patch", "", "", []);
        Assert.False(await MacExperimentalPatches.SetAsync(p, patch, true, AddLine));
        Assert.Contains("does not fit this version", Log);
        Assert.False(await MacExperimentalPatches.IsAppliedAsync(p, patch));
    }

    [AvaloniaFact]
    public async Task A_Source_That_Already_Has_The_Code_Counts_The_Patch_As_On()
    {
        var p = _fake.Profile(_catalog);
        Assert.True(await new MacRunnerInstaller(_catalog, FakeRunner.ReadyMac()).InstallOrUpdateAsync(p, new AppConfig(), AddLine), Log);
        File.WriteAllText(Path.Combine(RunnerService.PatchesDir, _patchFile),
            "--- a/setup.sh\n+++ b/setup.sh\n@@ -1,1 +1,1 @@\n-no such line\n+other line\n");
        var patch = new ExperimentalPatch(_patchFile, "Taken-in patch", "", "",
            [new RecommendedSetting { Name = "PATCH_ONLY_VAR", Value = "1", Description = "Read by the patch's code." }]);
        Assert.False(await MacExperimentalPatches.SetAsync(p, patch, true, AddLine));   // no code, no fit

        // The runner's own source took the code in: it reads the variable.
        File.AppendAllText(Path.Combine(RunnerService.SourceDir(p), "setup.sh"), "echo $PATCH_ONLY_VAR\n");
        Assert.True(await MacExperimentalPatches.SetAsync(p, patch, true, AddLine), Log);
        Assert.Contains("already has its code", Log);
        Assert.True(await MacExperimentalPatches.SetAsync(p, patch, false, AddLine), Log);   // off: nothing to take off
    }
}
