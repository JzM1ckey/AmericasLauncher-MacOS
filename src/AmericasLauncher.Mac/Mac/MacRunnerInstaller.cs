// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Installs and updates a Mac runner with its own scripts: checks the Mac, downloads or updates the source with
/// git (the shared code), then runs the runner's build commands (its setup script) in /bin/zsh.
/// </summary>
/// <param name="toolkitDmg">Apple's Game Porting Toolkit .dmg chosen in Settings, passed to the setup as GPTK_DMG
/// (VIctory-macOS's setup.sh reads it); null or "" lets the setup look in Downloads.</param>
public sealed class MacRunnerInstaller(MacRunnerCatalog catalog, MacPrerequisites prerequisites, string? toolkitDmg = null)
{
    private readonly RunnerService _git = new();

    /// <summary>"Install / Update": update the source, then build. True when the runner is ready to launch.</summary>
    public async Task<bool> InstallOrUpdateAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default) =>
        await UpdateSourceAsync(p, log, reviewStep: false, ct) && await BuildAsync(p, config, log, ct);

    /// <summary>Checks the Mac, then downloads or updates the source with git. Nothing is built.</summary>
    public async Task<bool> UpdateSourceAsync(
        RunnerProfile p, Action<string> log, bool reviewStep = true, CancellationToken ct = default)
    {
        if (!await CheckMacAsync(p, log)) return false;
        try
        {
            return await _git.UpdateSourceAsync(p, log, reviewStep, ct);
        }
        catch (OperationCanceledException)
        {
            log("Cancelled.");
            return false;
        }
    }

    /// <summary>Runs the runner's setup on the source that is already downloaded.</summary>
    public async Task<bool> BuildAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default)
    {
        var dir = RunnerService.SourceDir(p);
        if (!RunnerService.HasSource(p))
        {
            log($"[!!] {p.Name} has no downloaded source yet. Press Update Source first.");
            return false;
        }
        if (!await CheckMacAsync(p, log)) return false;

        if (!catalog.IsInstalled(p))
            log("First setup builds Wine and takes about an hour. Later updates are much faster.");
        log($"=== {p.Name}: running setup ===");

        try
        {
            foreach (var command in p.BuildCommands)
            {
                log($"> {command}");
                var env = new Dictionary<string, string?> { ["PATH"] = MacShell.CurrentPath() };
                if (!string.IsNullOrWhiteSpace(toolkitDmg)) env["GPTK_DMG"] = toolkitDmg;
                var code = await ProcessRunner.RunAsync("/bin/zsh", $"-c \"{Escape(command)}\"", dir, log, ct, env);
                if (code != 0)
                {
                    log($"[!!] Setup failed (exit code {code}). Fix what it says above and press Install again.");
                    return false;
                }
            }
        }
        catch (OperationCanceledException)
        {
            log("Cancelled.");
            return false;
        }

        if (!catalog.IsInstalled(p))
        {
            log($"[!!] Setup finished, but {catalog.Extras(p).BuiltFile} was not built. Press Install again, " +
                "or check the runner's own instructions.");
            return false;
        }

        var revision = await _git.GetSourceVersionAsync(p, ct);
        if (revision != "") config.InstalledVersions[p.Id] = revision;
        log($"[ok] {p.Name} is installed.");
        return true;
    }

    private async Task<bool> CheckMacAsync(RunnerProfile p, Action<string> log)
    {
        var problems = await prerequisites.ProblemsAsync(catalog.Extras(p).Checks, RunnerService.SourceDir(p));
        foreach (var problem in problems) log("[!!] " + problem);
        return problems.Count == 0;
    }

    /// <summary>Makes a command safe inside the double quotes of <c>zsh -c "..."</c>.</summary>
    private static string Escape(string command) =>
        command.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("$", "\\$").Replace("`", "\\`");
}
