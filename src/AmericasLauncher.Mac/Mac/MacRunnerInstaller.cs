// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Installs and updates a Mac runner with its own scripts: checks the Mac, downloads or updates the source with
/// git (the shared code) or, for a runner published as a zip, from its GitHub release, then runs the runner's build commands (its setup script) in /bin/zsh.
/// </summary>
/// <param name="toolkitDmg">Apple's Game Porting Toolkit .dmg chosen in Settings, passed to the setup as GPTK_DMG
/// (VIctory-macOS's setup.sh reads it); null or "" lets the setup look in Downloads.</param>
public sealed class MacRunnerInstaller(
    MacRunnerCatalog catalog, MacPrerequisites prerequisites, string? toolkitDmg = null, MacCrossOverCompat? crossOver = null,
    MacReleaseSource? releases = null)
{
    private readonly RunnerService _git = new();
    private readonly MacCrossOverCompat _crossOver = crossOver ?? new();
    private readonly MacReleaseSource _releases = releases ?? new(MacPortStatusService.CreateClient());

    private Task<string> SourceVersionAsync(RunnerProfile p, CancellationToken ct) =>
        catalog.Extras(p).ReleaseMarker is { Length: > 0 } marker
            ? Task.FromResult(MacReleaseSource.InstalledVersion(p, marker))
            : _git.GetSourceVersionAsync(p, ct);

    /// <summary>"Install / Update": update the source, then build. True when the runner is ready to launch.</summary>
    /// <param name="runtime">The runner's other runtime to set up (<see cref="MacRunnerCatalog.RuntimeTool"/>) in
    /// place of its build commands, or null.</param>
    public async Task<bool> InstallOrUpdateAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default, MacRunnerTool? runtime = null) =>
        await UpdateSourceAsync(p, log, reviewStep: false, ct, runtime) && await BuildAsync(p, config, log, ct, runtime);

    /// <summary>Checks the Mac, then downloads or updates the source with git. Nothing is built.</summary>
    public async Task<bool> UpdateSourceAsync(
        RunnerProfile p, Action<string> log, bool reviewStep = true, CancellationToken ct = default, MacRunnerTool? runtime = null)
    {
        if (!await CheckMacAsync(p, log, runtime)) return false;
        try
        {
            return catalog.Extras(p) is { ReleaseMarker.Length: > 0 } extras
                ? await _releases.UpdateAsync(p, extras.ReleaseMarker, extras.BuiltFile, log, ct)
                : await _git.UpdateSourceAsync(p, log, reviewStep, ct);
        }
        catch (OperationCanceledException)
        {
            log("Cancelled.");
            return false;
        }
    }

    /// <summary>Runs the runner's setup on the source that is already downloaded.</summary>
    public async Task<bool> BuildAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default, MacRunnerTool? runtime = null)
    {
        var dir = RunnerService.SourceDir(p);
        var marker = catalog.Extras(p).ReleaseMarker;
        if (marker == "" ? !RunnerService.HasSource(p) : MacReleaseSource.InstalledVersion(p, marker) == "")
        {
            log($"[!!] {p.Name} has no downloaded source yet. Press Update Source first.");
            return false;
        }
        if (!await CheckMacAsync(p, log, runtime)) return false;

        if (marker == "" && !catalog.RuntimeBuilt(p, runtime))
            log("First setup builds Wine and takes about an hour. Later updates are much faster.");
        log(runtime == null ? $"=== {p.Name}: running setup ===" : $"=== {p.Name}: {runtime.Label} ===");
        MacGameDirIni.Write(p, catalog.Extras(p).GameDirIni, config.GameFolder, log, create: marker == "");
        // Say exactly whose code is about to run with the user's rights, so it can be looked up and reviewed.
        var source = await SourceVersionAsync(p, ct);
        log($"Setup runs third-party code with your user's rights. Source: {dir}" +
            (source == "" ? "" : $" (version {source})"));

        try
        {
            foreach (var command in runtime == null ? p.BuildCommands : [runtime.Command])
            {
                log($"> {command}");
                var env = new Dictionary<string, string?> { ["PATH"] = MacShell.CurrentPath() };
                if (!string.IsNullOrWhiteSpace(toolkitDmg)) env["GPTK_DMG"] = toolkitDmg;
                foreach (var (name, value) in catalog.Extras(p).AlwaysEnv) env[name] = value;
                if (catalog.Extras(p).ShaderConverterEnv is { Length: > 0 } mscVar && MacShaderConverter.Find() is { } msc)
                    env[mscVar] = msc;
                if (runtime == null && catalog.Extras(p).CrossOverCompat && !env.ContainsKey("WINE")
                    && _crossOver.WineOverride(dir, null, log) is { } compatWine)
                    env["WINE"] = compatWine;
                // {gameFolder}: the game folder, through a variable so no path breaks the quoting (Vodka macOS's --setup).
                env["AL_GAME_FOLDER"] = config.GameFolder;
                var code = catalog.Extras(p).SetupPty
                    ? await RunWithSetupPromptsAsync(command, dir, log, ct, env)
                    : await ProcessRunner.RunAsync("/bin/zsh", ShellArguments(command), dir, log, ct, env);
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

        if (!catalog.RuntimeBuilt(p, runtime))
        {
            log($"[!!] Setup finished, but {runtime?.Done ?? catalog.Extras(p).BuiltFile} was not built. Press Install again, " +
                "or check the runner's own instructions.");
            return false;
        }

        var revision = await SourceVersionAsync(p, ct);
        // A new build translates shaders differently: D3DMetal's cache of the old ones would only be read into memory.
        if (revision != "" && config.InstalledVersions.TryGetValue(p.Id, out var before) && before != revision)
            ClearShaderCache(p, log);
        if (revision != "") config.InstalledVersions[p.Id] = revision;
        log($"[ok] {p.Name} is installed.");
        return true;
    }

    private async Task<bool> CheckMacAsync(RunnerProfile p, Action<string> log, MacRunnerTool? runtime = null)
    {
        var problems = await prerequisites.ProblemsAsync(runtime?.Checks ?? catalog.Extras(p).Checks, RunnerService.SourceDir(p));
        foreach (var problem in problems) log("[!!] " + problem);
        return problems.Count == 0;
    }

    /// <summary>Makes a command safe inside the double quotes of <c>zsh -c "..."</c>.</summary>
    /// <summary>Sets up the runner's add-on (mac.tool, WinMac's FSR 4) with its own script, in the runner's folder.
    /// True when the script succeeded and what it makes is there.</summary>
    public Task<bool> RunToolAsync(RunnerProfile p, Action<string> log, CancellationToken ct = default) =>
        catalog.Extras(p).Tool is { } tool ? RunToolAsync(p, tool, log, ct) : Task.FromResult(false);

    /// <summary>Sets up one of the runner's add-ons with its script, in the runner's folder.</summary>
    public async Task<bool> RunToolAsync(RunnerProfile p, MacRunnerTool tool, Action<string> log, CancellationToken ct = default)
    {
        if (!catalog.IsInstalled(p))
        {
            log($"[!!] {p.Name} is not set up yet. Install it first, then {tool.Label}.");
            return false;
        }
        log($"=== {p.Name}: {tool.Label} ===");
        log($"> {tool.Command}");
        try
        {
            var env = new Dictionary<string, string?> { ["PATH"] = MacShell.CurrentPath() };
            foreach (var (name, value) in catalog.Extras(p).AlwaysEnv) env[name] = value;
            var code = await ProcessRunner.RunAsync("/bin/zsh", ShellArguments(tool.Command),
                RunnerService.SourceDir(p), log, ct, env);
            if (code != 0)
            {
                log($"[!!] {tool.Label} failed (exit code {code}). Fix what it says above and try again.");
                return false;
            }
        }
        catch (OperationCanceledException)
        {
            log("Cancelled.");
            return false;
        }
        if (!catalog.ToolInstalled(p, tool))
        {
            log($"[!!] {tool.Label} finished, but {tool.Done} was not made.");
            return false;
        }
        log($"[ok] {tool.Label}: done.");
        return true;
    }

    /// <summary>Runs a setup command in a pseudo-terminal and confirms its own [y/N] prompts: the launcher's
    /// Install button is the user's consent. A setup without a terminal refuses those prompts ("Setup stopped.
    /// Still needed: ..."), so Vodka macOS's compiler download and Homebrew/Rust offers stopped there.
    /// A path picker that falls back to the terminal gets an empty line, which quits as it does with Return,
    /// instead of hanging on input nobody can type.</summary>
    internal static Task<int> RunWithSetupPromptsAsync(string command, string workingDirectory, Action<string> log,
        CancellationToken ct, IReadOnlyDictionary<string, string?> env)
    {
        var responder = new SetupPromptResponder();
        return ProcessRunner.RunInteractiveAsync("/usr/bin/script",
            $"-q /dev/null /bin/zsh {ShellArguments(command)}", workingDirectory, log,
            responder.SetSender, ct, env, partial: responder.Observe);
    }

    private sealed class SetupPromptResponder
    {
        private readonly object _lock = new();
        private Action<string>? _send;
        private string _line = "";

        public void SetSender(Action<string>? send) { lock (_lock) _send = send; }

        public void Observe(string line)
        {
            lock (_lock)
            {
                if (line == _line) return;
                _line = line;
                if (_send == null) return;
                var text = TerminalText.StripControlSequences(line).TrimEnd();
                if (text.EndsWith("? [y/N]", StringComparison.Ordinal)) _send("y");
                else if (text.EndsWith("(Return to quit) >", StringComparison.Ordinal)) _send("");
            }
        }
    }

    /// <summary>Formats <paramref name="command"/> for <c>/bin/zsh -c "..."</c> via ProcessStartInfo.Arguments.</summary>
    internal static string ShellArguments(string command) =>
        $"-c \"{Escape(command).Replace("{gameFolder}", "$AL_GAME_FOLDER")}\"";

    // ProcessStartInfo.Arguments parses double quotes without a shell: only \ and " need escaping, not $ or `.
    private static string Escape(string command) =>
        command.Replace("\\", "\\\\").Replace("\"", "\\\"");

    private void ClearShaderCache(RunnerProfile p, Action<string> log)
    {
        var exe = Path.GetFileName(catalog.Extras(p).BuiltFile);
        try
        {
            var mb = MacShaderCache.Clear(exe);
            if (mb > 0)
                log($"[ok] Cleared D3DMetal's shader cache for {exe} ({mb:0} MB): the old build's shaders only filled memory. " +
                    "The first start compiles them again, so it may stutter for a few minutes.");
        }
        catch (Exception ex)
        {
            log($"[!!] Could not clear D3DMetal's shader cache for {exe}: {ex.Message}");
        }
    }
}
