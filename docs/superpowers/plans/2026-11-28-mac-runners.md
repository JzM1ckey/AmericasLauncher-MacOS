# Mac runners (stage 2) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** The Mac app installs, updates, launches and stops Apple Silicon runners (VIctory-macOS first) through their own scripts, and Port Status shows Mac runner progress instead of Portwatch VI.

**Architecture:** Mac-only classes in `src/AmericasLauncher.Mac/Mac/` wrap the runners' scripts: a runner catalog read from `runners.mac.json`, prerequisite checks, an installer (shared git code + `/bin/zsh` build commands), a launch service, Mac settings, and a Port Status source built on `data/mac-status.json` + the GitHub API. The window code calls these instead of the stage-1 "not available" guards.

**Tech Stack:** .NET 10, Avalonia 12.2.0, xUnit v3 + Avalonia.Headless.XUnit (existing test project), git and zsh from macOS.

**Spec:** `docs/superpowers/specs/2026-11-28-mac-runners-design.md`

## Global Constraints

- `src/AmericasLauncher/` (shared `Services/`, `Models/`, `Data/`) is never modified: `git diff --stat main -- src/AmericasLauncher` stays empty.
- New C# files: namespace `AmericasLauncher` (or `AmericasLauncher.Mac` for files under `Mac/`), first line `// SPDX-License-Identifier: GPL-2.0-only`.
- Nothing runs `sudo`, types a password, installs Homebrew / Xcode tools / Rosetta, or downloads Apple's toolkit. Missing prerequisites produce a message with the exact command the user runs.
- Tests never use the internet, Homebrew, the real runner or the game. A fake runner (a local git repository made by the test, with `setup.sh` and `tools/macos/victory.sh` that only print, write a file and exit) stands in for VIctory-macOS. The existing test HOME isolation (`test.runsettings`) stays.
- Mac default runners folder: `~/AmericasLauncher/runners` (no spaces), used when Settings > Custom Directories > Runners Folder is empty.
- Launch environment order, later wins: recommended preset (key `"apple"`, falls back to `"both"`) → user's Launch Options → console (`--console series-x|series-s` argument) → upscaler → `VICTORY_GAME_DIR` (always the game folder) → `VICTORY_NO_WATCHDOG=1` unless set → `VICTORY_CACHE_DIR` = custom cache folder when set and not already given.
- Exact strings: prerequisite messages as in Task 2; log line before setup: `First setup builds Wine and takes about an hour. Later updates are much faster.`; Port Status source line: `Data: Mac runner status (this repository) and GitHub`.

## Review Focus

1. Setup script fails halfway or is cancelled → card stays "not installed", buttons return to normal, the log says it failed; a second Install continues (setup skips finished steps). Test in Task 3.
2. The runner was cloned but setup never finished → not counted as installed (the launch script exists right after cloning). Test in Task 1.
3. Stop Game while the game runs → process tree gone and `wineserver -k` run for `<source>/target/wineprefix-play`; Launch button back to "▶  Launch Game". Test in Task 4.
4. Game folder / exe missing or moved → Launch refuses with a message, nothing starts. Test in Task 4.
5. Offline or GitHub rate-limited → Port Status shows the built-in Mac data, the GitHub part is simply left out, no error dialog. Test in Task 7.

---

## File Structure

```
data/mac-status.json                          hand-kept Mac runner status (also embedded in the app)
src/AmericasLauncher.Mac/
  Data/runners.mac.json                       Mac runner list (VIctory-macOS + Custom Runner 1-3)
  Mac/MacPaths.cs                             default runners folder, mac-settings.json path
  Mac/MacRunnerCatalog.cs                     loads runners.mac.json: RunnerProfile list + Mac extras; IsInstalled
  Mac/MacPrerequisites.cs                     checks before install, with a command seam
  Mac/MacRunnerInstaller.cs                   update source (shared RunnerService git code) + zsh build commands
  Mac/MacLaunchService.cs                     start launch script with args/env, game.log tail, stop
  Mac/MacSettings.cs                          upscaler per runner, FidelityFX folder (mac-settings.json)
  Mac/MacPortStatusService.cs                 builds a PortStatusReport from mac-status.json + GitHub
  MainWindow.*.cs / MainWindow.axaml           wiring (Tasks 5, 6, 7)
tests/AmericasLauncher.Mac.Tests/
  FakeRunner.cs                               creates the fake runner git repo in the test home
  MacRunnerCatalogTests.cs, MacPrerequisitesTests.cs, MacRunnerInstallerTests.cs,
  MacLaunchServiceTests.cs, MacSettingsTests.cs, MacRunnerUiTests.cs, MacPortStatusTests.cs
```

Run all tests: `dotnet test tests/AmericasLauncher.Mac.Tests` (repo root).

---

### Task 1: Mac runner catalog and default folder

**Files:**
- Create: `src/AmericasLauncher.Mac/Data/runners.mac.json`, `Mac/MacPaths.cs`, `Mac/MacRunnerCatalog.cs`
- Modify: `AmericasLauncher.Mac.csproj` (copy `Data/runners.mac.json` to output; stop copying the WPF `runners.json`)
- Modify: `MainWindow.axaml.cs`, `MainWindow.Launch.cs`, `MainWindow.Settings.cs` (profiles come from the catalog; every `_runners.IsInstalled(p)` → `_catalog.IsInstalled(p)`; `RunnerService.CustomRunnersRoot` defaults to `MacPaths.DefaultRunnersRoot`; `UpdateCustomDirBoxes` and Cool Start use that default instead of `Paths.Root`)
- Test: `MacRunnerCatalogTests.cs`; update stage-1 tests that counted WPF runners (`LaunchPageTests`, `SettingsTests`) to use the catalog

**Interfaces:**
- Produces: `static class MacPaths { static string DefaultRunnersRoot { get; } /* $HOME/AmericasLauncher/runners */ static string SettingsFile { get; } /* Paths.Root/mac-settings.json */ }`
- Produces: `sealed record MacRunnerExtras(string BuiltFile, IReadOnlyList<string> Checks, IReadOnlyList<string> Upscalers, string WinePrefix)` — all paths relative to the source folder.
- Produces: `sealed class MacRunnerCatalog { static MacRunnerCatalog Load(); IReadOnlyList<RunnerProfile> Profiles; MacRunnerExtras Extras(RunnerProfile p); bool IsInstalled(RunnerProfile p) /* File.Exists(SourceDir/BuiltFile) */ }`
- `runners.mac.json` entries, same shape as `runners.json` plus `"mac": { "builtFile", "checks", "upscalers", "winePrefix" }`:
  - `victory-macos`: name `VIctory-macOS`, gitUrl `https://github.com/pragyaangaur/VIctory-macOS`, dependencies `[]`, buildCommands `["./setup.sh"]`, exe `tools/macos/victory.sh`, launchArgs `run --execute "{gameExe}"`, notes `Best with Apple Silicon`, recommended `{ "apple": { "summary": "Macs with 32 GB or less: smaller memory set (the runner's own advice).", "env": [ { "name": "VICTORY_SET", "value": "16gb", "desc": "Fits the game into 16-32 GB of memory." } ] } }`, mac `{ "builtFile": "target/x86_64-pc-windows-gnullvm/release/victory.exe", "checks": ["arm64","macos15","rosetta","xcode","brew","gptk","disk15"], "upscalers": ["game","fsr"], "winePrefix": "target/wineprefix-play" }`
  - `custom`, `custom2`, `custom3`: names `Custom Runner 1/2/3`, gitUrl `""`, notes `Custom GitHub Repository`, otherwise the same commands, mac block and no recommended preset as `victory-macos`.

- [ ] **Step 1: Write failing tests:** `Catalog_Lists_VictoryMacOS_And_Three_Custom_Slots` (ids in order `custom, custom2, custom3, victory-macos`); `Cloned_But_Not_Built_Is_Not_Installed` (create `<SourceDir>/tools/macos/victory.sh` only → false; add the BuiltFile → true); `Default_Runners_Root_Has_No_Spaces` (`!MacPaths.DefaultRunnersRoot.Contains(' ')`, ends with `AmericasLauncher/runners`, and the window sets `RunnerService.EffectiveRunnersRoot` to it when the config folder is empty); `Victory_Apple_Preset_Sets_16gb` (`PresetFor("apple")` has `VICTORY_SET=16gb`).
- [ ] **Step 2: Run** — FAIL (types missing).
- [ ] **Step 3: Implement.** Extras are read with `System.Text.Json` from the same file (a second pass over the `mac` objects, keyed by id).
- [ ] **Step 4: Run all tests** — PASS (stage-1 tests updated where they assumed WPF runners).
- [ ] **Step 5: Commit** `feat(mac): Mac runner catalog`

### Task 2: Prerequisite checks

**Files:** Create `Mac/MacPrerequisites.cs`; Test `MacPrerequisitesTests.cs`

**Interfaces:**
- Produces: `sealed class MacPrerequisites(Func<string, string, Task<(int Code, string Output)>> run, string downloadsDir, Func<string, long> freeBytes)` with `static MacPrerequisites ForThisMac()` and `Task<IReadOnlyList<string>> ProblemsAsync(IEnumerable<string> checks, string sourceDir)` — returns one message per failed check (empty = ready).
- Check → command → message when it fails (exact text):
  - `arm64` → `uname -m` ≠ `arm64` → `This needs an Apple Silicon Mac (M1 or newer).`
  - `macos15` → `sw_vers -productVersion` major < 15 → `This needs macOS 15 Sequoia or newer.`
  - `rosetta` → `arch -x86_64 /usr/bin/true` exit ≠ 0 → `Rosetta 2 is missing. Install it with: softwareupdate --install-rosetta`
  - `xcode` → `xcode-select -p` exit ≠ 0 → `The Xcode command line tools are missing. Install them with: xcode-select --install`
  - `brew` → `/bin/zsh -lc "command -v brew"` exit ≠ 0 → `Homebrew is missing. Install it from https://brew.sh, then press Install again.`
  - `gptk` → no file matching `Game_Porting_Toolkit*.dmg` (case-insensitive) in `downloadsDir` → `Apple's Game Porting Toolkit is missing. Sign in at https://developer.apple.com/download/all/?q=game%20porting%20toolkit (a free Apple account works), download the newest Game Porting Toolkit .dmg (4.0 beta 3 or newer) and leave it unopened in Downloads.`
  - `disk15` → only when `<sourceDir>/target/wine-cx/bin/wine` does not exist: `freeBytes(home)` < 15 GiB → `The first setup needs about 15 GB of free disk space.`

- [ ] **Step 1: Failing tests** with a fake `run` and temp downloads dir: `All_Present_Means_No_Problems`; theory `Each_Missing_Item_Gives_Its_Message` (one row per check with the exact message); `Disk_Is_Not_Checked_Once_Wine_Is_Built`; `Unknown_Check_Is_Ignored`.
- [ ] **Step 2: Run** — FAIL. **Step 3: Implement.** **Step 4: Run** — PASS. **Step 5: Commit** `feat(mac): prerequisite checks before installing a runner`

### Task 3: Installer

**Files:** Create `Mac/MacRunnerInstaller.cs`; Create `tests/.../FakeRunner.cs`; Test `MacRunnerInstallerTests.cs`

**Interfaces:**
- Consumes: `MacRunnerCatalog`, `MacPrerequisites`, shared `RunnerService.UpdateSourceAsync(profile, log, reviewStep, ct)` and `RunnerService.GetSourceVersionAsync`.
- Produces: `sealed class MacRunnerInstaller(MacRunnerCatalog catalog, MacPrerequisites prerequisites)` with
  - `Task<bool> UpdateSourceAsync(RunnerProfile p, Action<string> log, CancellationToken ct)` — prerequisites first (each problem logged as `[!!] <message>`, returns false before any git call), then the shared git update.
  - `Task<bool> BuildAsync(RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct)` — logs the "about an hour" line when the runner is not built yet, runs each build command with `/bin/zsh -c "<command>"` in the source folder (ProcessRunner, output to log), stops at the first non-zero exit (`[!!] Setup failed (exit code N). Fix what it says above and press Install again.`), then requires `IsInstalled`; on success sets `config.InstalledVersions[p.Id]` to the short source revision and logs `[ok] <name> is installed.`
  - `Task<bool> InstallOrUpdateAsync(...)` = update then build.
- `FakeRunner.Create(string dir, int setupExitCode = 0)`: git repo with `setup.sh` (prints `fake setup`, creates the BuiltFile unless exit code ≠ 0) and `tools/macos/victory.sh` (writes its args and `env` to `<dir>/../last-launch.txt`, prints `fake game started`, sleeps 30 s), both `chmod +x`, committed; returns the repo path used as the profile's `GitUrl`.

- [ ] **Step 1: Failing tests:** `Install_Clones_Runs_Setup_And_Marks_Installed` (log has `fake setup` and `[ok]`, IsInstalled true, InstalledVersions set); `Failed_Setup_Is_Not_Installed_And_Says_Why` (setupExitCode 3 → false, IsInstalled false, log has `exit code 3`); `Second_Install_After_Failure_Runs_Setup_Again`; `Missing_Prerequisite_Stops_Before_Cloning` (source folder not created); `Cancel_Stops_Setup_And_Returns_False` (cancel token during a `sleep 30` build command).
- [ ] **Step 2: Run** — FAIL. **Step 3: Implement.** **Step 4: Run** — PASS. **Step 5: Commit** `feat(mac): install and update Mac runners with their own setup`

### Task 4: Launch and stop

**Files:** Create `Mac/MacLaunchService.cs`; Test `MacLaunchServiceTests.cs`

**Interfaces:**
- Produces: `sealed class MacLaunchService(MacRunnerCatalog catalog)` with
  - `Process Launch(RunnerProfile p, string gameFolder, string gameExe, Action<string> log, Action? onExited, RunnerLaunchOptions? options, string consoleMode, string upscaler, string fidelityFxDir, bool useRecommended)` — throws `InvalidOperationException` with `<name> is not installed yet.` / `Game folder not found: <path>` / `Game exe not found: <path>`; builds env and args in the Global Constraints order; upscaler `game` → `VICTORY_UPSCALER=6`, `fsr` → `VICTORY_UPSCALER=7` and `VICTORY_FIDELITYFX_DIR=<dir>`, `off` → nothing; logs `> <args>`; starts `/bin/zsh -c 'exec "$AL_EXE" $AL_ARGS >>"$AL_LOG" 2>&1'` with `AL_EXE` = launch script, `AL_ARGS`, `AL_LOG` = `Paths.Root/logs/game.log`, working dir = source folder, stdin redirected (log input box writes to it); tails the log into `log` like the WPF `LaunchService`.
  - `void Stop(RunnerProfile p, Process process, Action<string> log)` — kills the process tree, then runs `<source>/target/wine-cx/bin/wineserver -k` with `WINEPREFIX=<source>/<winePrefix>` if that wineserver exists; logs `Stopped.`
- [ ] **Step 1: Failing tests** (fake runner, already "built"): `Launch_Passes_Game_Exe_Console_And_Game_Dir` (last-launch.txt has `run --execute <exe> --console series-x` and `VICTORY_GAME_DIR=<folder>`); `Recommended_Then_Options_Then_Upscaler` (preset 16gb, user option `VICTORY_SET=32gb` wins; `fsr` sets both FSR variables); `Recommended_Off_Leaves_Preset_Out`; `Missing_Game_Folder_Refuses` and `Missing_Exe_Refuses` (nothing starts); `Stop_Kills_The_Game_And_Runs_Wineserver` (fake `target/wine-cx/bin/wineserver` writes `killed WINEPREFIX=...` to a file; process exited after Stop); `Game_Output_Reaches_The_Log` (`fake game started`).
- [ ] **Step 2: Run** — FAIL. **Step 3: Implement.** **Step 4: Run** — PASS. **Step 5: Commit** `feat(mac): launch and stop Mac runners`

### Task 5: Mac settings — upscaler and FidelityFX folder

**Files:** Create `Mac/MacSettings.cs`; Modify `MainWindow.axaml` (Runner Settings: `UpscalerButton` under `ConsoleButton`; Settings: a "FidelityFX (FSR) folder" row in the Custom Directories card with Browse / Reset), `MainWindow.Launch.cs`, `MainWindow.Settings.cs`; Test `MacSettingsTests.cs`

**Interfaces:**
- Produces: `sealed class MacSettings { Dictionary<string,string> Upscaler; string FidelityFxDir; static MacSettings Load(); void Save(); string UpscalerFor(RunnerProfile p, MacRunnerExtras extras) /* saved value if the runner supports it, else first supported, else "off" */ }` stored at `MacPaths.SettingsFile`; unreadable file → defaults, never throws.
- Upscaler button cycles the runner's `upscalers` plus `off`; text `Upscaler: Game` / `Upscaler: FSR` / `Upscaler: Off`; disabled with `Upscaler: N/A` when the runner lists none. Choosing FSR with no folder set logs `[!] FSR needs the folder with amd_fidelityfx_upscaler_dx12.dll (Settings > Custom Directories).`
- [ ] **Step 1: Failing tests:** `Upscaler_Cycles_And_Is_Saved_Per_Runner`; `Unsupported_Runner_Shows_NA`; `Fsr_Without_Folder_Warns`; `Corrupt_Settings_File_Gives_Defaults`.
- [ ] **Step 2–5:** run FAIL → implement → PASS → commit `feat(mac): upscaler choice and FidelityFX folder`

### Task 6: Wire Install / Update Source / Build / Launch / Stop into the window

**Files:** Modify `MainWindow.Launch.cs`, `MainWindow.Settings.cs`, `MainWindow.axaml.cs`, `MacPlatform.cs` (remove `Block` use for runner actions; keep it only for launcher self-update); Update `GuardTests.cs` (runner buttons no longer say "not available"; update buttons still do); Test `MacRunnerUiTests.cs`

**Interfaces:**
- Consumes: Tasks 1–5. Ports the WPF flow (`Install_Click`, `UpdateSource_Click`, `Launch_Click`, `StopGame`, `SetBusy`, `SetLaunchUi`, `EndLaunch`, `SetLogInputSender`, `RefreshVersionAsync`, `CheckAllRunnersHealthAsync`) using the Mac services; health/update colours use the shared git checks (`RunnerService.CheckForUpdateAsync`, `GetInstalledVersionAsync`) with `_catalog.IsInstalled` deciding installed; missing git shows `Git is unavailable` like the WPF app.
- `MainWindow` gets internal seams for tests: `internal MacPrerequisites Prerequisites { get; set; }` (defaults to `ForThisMac()`) and `internal Task? CurrentOperation` (the running install/launch task).
- [ ] **Step 1: Failing tests:** `Install_Button_Installs_The_Fake_Runner` (card turns green: `HealthState == UpToDate`, status `Up to date` or `Could not check for updates`, Launch enabled); `Launch_Then_Stop_Returns_To_Launch_Game` (button text `■  Stop Game` while running, back to `▶  Launch Game`, log has `Stopped.`); `Busy_Install_Locks_Cards_And_Unlocks_After_Failure`; `Log_Input_Reaches_The_Running_Game` (fake victory.sh echoes stdin lines).
- [ ] **Step 2–5:** FAIL → implement → PASS (full suite, stage-1 tests updated) → commit `feat(mac): install, launch and stop Mac runners from the window`

### Task 7: Port Status from Mac runner data

**Files:** Create `data/mac-status.json` (embedded via csproj as `mac-status.json`), `Mac/MacPortStatusService.cs`; Modify `MainWindow.PortStatus.cs`, `MainWindow.axaml` (source line text and link); Test `MacPortStatusTests.cs`

**Interfaces:**
- `mac-status.json`: `{ "updated": "2026-11-28", "runners": [ { "name", "repo", "milestone" (one of the WPF keys: groundwork, exe, frame, menu, world, playable, complete), "score" (0-100), "story", "render", "fps" (number), "stability", "best": "<fps> on <Mac>" } ], "changes": [ { "date", "kind", "text" } ] }`. First version (from the runners' READMEs, 2026-11-28): VIctory-macOS — world, player control in the prologue, about 6 fps on M5 Pro 24 GB / M1 Max with `VICTORY_SET=16gb`; ScarlettMac — world, prologue controls, 1–3 fps on M3 Max; xcl-mac — menu and intro; MacBox — Terms & Conditions screen.
- Produces: `sealed class MacPortStatusService(HttpClient http, Func<string> builtInJson)` with `Task<PortStatusReport> FetchAsync(CancellationToken ct)` — downloads `https://raw.githubusercontent.com/JzM1ckey/AmericasLauncher-MacOS/main/data/mac-status.json`, falls back to the embedded copy; leader = highest score; milestones use the same keys/labels as the WPF Port Status; changes = file changes + for each runner `GET https://api.github.com/repos/<repo>` (`pushed_at`) and `/commits?per_page=1` (first line of the message) as `Kind = "commit"`, newest first; any GitHub failure leaves those items out. `UpdatedAt` = file's `updated` (plus ` (built-in data)` when the fallback was used).
- [ ] **Step 1: Failing tests** (fake `HttpMessageHandler`): `Downloaded_File_Picks_Leader_And_Milestones`; `Offline_Uses_Built_In_Data`; `Github_Commits_Are_Added_Newest_First`; `Github_Failure_Leaves_Them_Out`; window test `Port_Status_Shows_Mac_Source_Line` (text `Data: Mac runner status (this repository) and GitHub`).
- [ ] **Step 2–5:** FAIL → implement → PASS → commit `feat(mac): Port Status from Mac runner data and GitHub`

### Task 8: Docs and CI

**Files:** Modify `README.md` (Status: stage 2 ✅ for VIctory-macOS; "Mac runners" section says the launcher installs VIctory-macOS and what to download first; Port Status source), `src/AmericasLauncher.Mac/README.md`, `.github/workflows/build.yml` (add `push: branches: [main]` — the repository is public, macOS minutes are free; update `actions/checkout`, `actions/setup-dotnet`, `actions/upload-artifact` to their current major versions to drop the Node 20 warning)

- [ ] **Step 1:** Update the docs; `grep -n "Not available on macOS yet" README.md src/AmericasLauncher.Mac/README.md` only mentions launcher updates.
- [ ] **Step 2:** Update the workflow; parse it as YAML; look up the current major versions with `gh api repos/actions/<name>/releases/latest -q .tag_name`.
- [ ] **Step 3:** Full suite PASS; `git diff --stat main -- src/AmericasLauncher` empty.
- [ ] **Step 4: Commit** `docs: Mac runners and Port Status; CI on push`
