# Americas Launcher on macOS — Mac runners (stage 2)

## Intent

Stage 1 gave the Mac app the full interface, with Install / Launch turned off. Stage 2 makes those buttons
work for **runners built for Apple Silicon**, so the owner can install a Mac runner and start their own copy of
the game from the launcher. The owner's Mac: M1 Pro, 16 GB, macOS 27.3, Homebrew and CrossOver Preview
installed. The game is still downloading, so stage 2 is built and tested without it; a real game run is
checked later.

## Approach (owner's choice: option 1)

The launcher drives each Mac runner's **own scripts**: it clones the repository with git, runs the runner's
setup script with its output in the launcher's log, and starts the game through the runner's launch script.

Considered and rejected:
2. The launcher manages its own Wine / CrossOver bottle and runs Windows runner builds in it — duplicates
   what the runners already do, and VIctory-macOS needs its own Wine build.
3. Everything through the owner's CrossOver Preview (ScarlettMac's way) — needs a hand-made bottle, and
   VIctory-macOS cannot use CrossOver's bundled D3DMetal 3.0.

## Goals

- **VIctory-macOS** (`pragyaangaur/VIctory-macOS`) is the first Mac runner, fully supported:
  - Before installing, the launcher checks what `setup.sh` would stop on and says how to fix each in plain
    words: Apple Silicon, macOS 15+, Rosetta 2, Xcode command line tools, Homebrew, Game Porting Toolkit
    `.dmg` (4.0 beta 3+) in `~/Downloads`, about 15 GB free.
  - **Install / Update:** `git clone` / `git pull`, then `./setup.sh` with output streamed into the log. The
    first run takes about an hour; the log says so before it starts. Re-running is safe (setup skips
    finished steps).
  - **Launch:** `tools/macos/victory.sh run --execute "<game exe>"` with `VICTORY_GAME_DIR=<game folder>`,
    plus the runner's recommended settings and the user's Launch Options as environment variables.
  - **Stop Game:** stops the process and its Wine (`wineserver -k` with the runner's `WINEPREFIX`,
    `<source>/target/wineprefix-play`), so nothing keeps running in the background.
  - Installed / update colours on the card, version text and update check work again (git based).
- **Recommended settings for 16 GB Macs**: the VIctory-macOS entry has an `"apple"` preset with
  `VICTORY_SET=16gb` (the runner's own advice for Macs with 32 GB or less), shown in Settings > Recommended
  Settings and applied at launch when Recommended settings is ON.
- **Upscaler choice** in Runner Settings for runners that support it, replacing the removed GPU button:
  "Upscaler: Game" (`VICTORY_UPSCALER=6`) / "Upscaler: FSR" (`VICTORY_UPSCALER=7`, needs the folder with
  `amd_fidelityfx_upscaler_dx12.dll`, picked once in Settings and passed as `VICTORY_FIDELITYFX_DIR`) /
  "Upscaler: Off" (nothing set). MetalFX is **not** offered: no Mac runner supports it yet; the runner
  entry format leaves room to add it when one does.
- The Mac runner list replaces the Windows one on the Mac: Windows runners cannot run on a Mac and are no
  longer shown. Custom Runner 1–3 stay, with VIctory-macOS-style commands (`./setup.sh`,
  `tools/macos/victory.sh`), for forks of Mac runners.

- **Port Status shows the Mac runners, not Portwatch VI.** Portwatch VI tracks 45 efforts and none of them
  is a Mac one, so on the Mac the page is fed from two sources (owner's choice):
  1. **`data/mac-status.json` in this repository**, kept by hand from the runners' tester tables: per runner
     the milestone reached on the existing scale (Groundwork → Exe runs → First frame → Main menu → In the
     world → Playable → Complete), the best tester result (FPS, which Mac, memory), the four quality tracks
     (Story progress, Rendering, Performance, Stability) and dated "What changed" lines. The app downloads it
     from `https://raw.githubusercontent.com/JzM1ckey/AmericasLauncher-MacOS/main/data/mac-status.json`
     (the repository is public now), and falls back to the copy built into the app when offline.
  2. **Live GitHub data** for each runner repository listed in that file: last push, latest commit message
     and latest release (unauthenticated GitHub API, a handful of calls per refresh).
  The page keeps its layout: the leading Mac runner on top with its score and milestones, then the quality
  tracks, then "What changed" (the file's lines and each runner's latest commit, newest first). The source
  line under the title names this file and GitHub instead of Portwatch VI. The first version of the file
  covers VIctory-macOS, ScarlettMac, xcl-mac and MacBox with what their READMEs say on 2026-11-28.

## Non-goals

- ScarlettMac and xcl-mac (need hand-made CrossOver bottles / manual steps) — a later step.
- MetalFX (needs work inside a runner), `.app` packaging, launcher self-update on the Mac.
- Installing Homebrew, Xcode tools or Rosetta for the user (they need the user's password / Apple prompts);
  the launcher tells the user the exact command instead.
- Changing the original Windows project.

## Anti-goals

- A failed or cancelled hour-long setup leaving the launcher stuck "busy" or the card claiming the runner is
  installed.
- Anything that runs `sudo`, types a password, or downloads Apple's toolkit for the user.
- Writing into folders the user picked beyond what the runner itself does.

## Constraints

- Shared `Services/` and `Models/` stay unchanged (they are linked from the WPF project). Mac behaviour goes
  into new Mac-only classes in `src/AmericasLauncher.Mac`. Shared helpers that have no Windows code
  (`ProcessRunner`, git parts of `RunnerService`, `LaunchOptionsService`, `LaunchOptionsStore`) are reused.
- Wine's build breaks on paths with spaces; `setup.sh` works around it for its own build folders, but the
  default runners folder `~/Library/Application Support/AmericasLauncher/sources` contains a space. The Mac
  app's default runners folder is therefore **`~/AmericasLauncher/runners`** (no spaces); Settings >
  Custom Directories can still change it.
- Tests never need the internet, Homebrew, the real runner or the game: a local fake runner repository
  (a git repo with a `setup.sh` and `tools/macos/victory.sh` that only print and exit) stands in for it.

## Design

- **Mac runner list**: `src/AmericasLauncher.Mac/Data/runners.mac.json`, same JSON format as
  `runners.json` with Mac values, plus two optional fields the Mac app reads itself (the shared model
  ignores unknown fields): `"macChecks"` (which prerequisite checks apply) and `"upscalers"` (which
  upscaler choices the runner supports). `"exe"` is the launch script, `"buildCommands"` run in `/bin/zsh`.
- **`MacPrerequisites`**: each check returns ok or a message with the fix (e.g. "Rosetta 2 is missing.
  Install it with: softwareupdate --install-rosetta"). Checks run commands (`uname -m`, `sw_vers`,
  `arch -x86_64 /usr/bin/true`, `xcode-select -p`, `brew --prefix`) through one seam so tests can fake them.
- **`MacRunnerInstaller`**: clone/update with git (reusing the shared git code where it has no Windows
  parts), then run `buildCommands` with `/bin/zsh -c` in the source folder, streaming lines to the log;
  cancellable; returns success only if every command exits 0. Records the built revision like the Windows
  app (`InstalledVersions`).
- **`MacLaunchService`**: starts the launch script with arguments and environment (recommended preset →
  Launch Options → console mode → upscaler, later ones win, the same order as the WPF app), writes the
  game's output to `logs/game.log` and shows it in the log in batches; Stop kills the process tree and runs
  `wineserver -k` for the runner's prefix.
- **UI**: the stage-1 guards on Install / Update Source / Launch / Stop are replaced by the Mac services;
  busy state, progress bar, Launch ↔ Stop Game and log input work as in the WPF app. Launcher self-update
  stays off.

## Done means

- With the fake runner repository: Install clones and runs setup (lines in the log, card turns green),
  Launch passes the game exe, `VICTORY_GAME_DIR`, the 16 GB preset, Launch Options and upscaler to the script,
  Stop ends it — all covered by tests.
- Missing prerequisites each produce their fix message and stop the install before anything is cloned.
- On the owner's Mac: the real VIctory-macOS installs from the launcher (the owner runs it; about an hour,
  needs the toolkit `.dmg`). A real game run is checked once the game has downloaded.

## Left to the builder

- Exact class and file names, how the fake runner repository is created in tests.
- How the prerequisite messages are laid out in the log.
