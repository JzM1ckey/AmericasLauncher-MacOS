# Americas Launcher on macOS — Avalonia UI (stage 1)

## Intent

Americas Launcher is a Windows-only WPF app. This fork (`AmericasLauncher-MacOS`) will make it a native
macOS app that installs and launches **macOS runners** (VIctory-macOS, ScarlettMac, xcl-mac, …).

The owner chose to go in stages: **first get the app running on the Mac with its full interface, then
make the features work.** This document covers stage 1 only.

## Goals (stage 1)

- `dotnet run` on an Apple Silicon Mac opens the launcher window.
- Every screen of the original is there and can be navigated: Home (with release notes), Launch
  (runner cards, runner settings, launch options, log), Port Status, Settings.
- The app is for **Apple Silicon only** (owner's decision). Everything tied to PC graphics cards is
  left out of the Mac UI:
  - the **Nvidia - VIctory page** (sidebar entry, page, download/play code) is removed;
  - the `nvidia` runner card is hidden;
  - the **GPU: AMD / Nvidia** button in Runner Settings is removed. Recommended settings are looked up
    with the card key `"apple"`; `RunnerProfile.PresetFor` falls back to the `"both"` preset, so the
    shared model needs no change. Stage 2's Mac runners can add an `"apple"` preset.
  - D3D12 Agility SDK handling (`AgilityService`, Windows 10 only) is never called.
- It looks like the original: same dark navy/crimson theme, layout, sizes (1280×720, min 1024×620),
  sidebar, cards, custom title bar.
- Things that do not depend on Windows already work: navigation, the config file (saved and
  loaded), release notes, Port Status (HTTP fetch of Portwatch VI), file/folder pickers, opening links in the
  browser. The launcher update check is off on the Mac: it reads the original author's Windows
  releases.
- The GitHub repository describes the Mac fork: Mac README, translated Windows READMEs removed,
  CI builds and tests on macOS, the Windows release workflow removed, topics set.

## Non-goals (stage 1)

- Installing dependencies, cloning/building runners, launching games, the self-update *install*.
  Those buttons are present, but show a clear "not available on macOS yet" message in the log.
- Mac runner entries in `runners.json` (stage 2).
- `.app` bundle, signing, notarization, icon in Dock (later).
- Windows support in the new project (the original WPF project stays the Windows build).

## Anti-goals

- Changing the original WPF project or rewriting shared `Services/`/`Models/` files in ways that make
  merging the author's updates (`upstream`) painful.
- A UI that runs but looks noticeably cheaper or different from the original.

## Constraints

- Mac: Apple M1 Pro, 16 GB, macOS 27.3. Installed: .NET SDK 10.0.401, Homebrew.
- License GPL-2.0-only: keep `LICENSE` and SPDX headers; new files get the same header.
- Original code: `MainWindow.xaml` ≈2000 lines (114 styles, 46 ControlTemplates, 80 Triggers,
  WindowChrome title bar), `MainWindow.xaml.cs` ≈2000 lines of code-behind (no MVVM).
  `Services/` and `Models/` contain no WPF code.

## Approaches considered

1. **Separate Avalonia project next to the WPF one, sharing `Services/` and `Models/` — chosen.**
   Upstream changes merge cleanly because the author's files are barely touched. Cost: the window is
   ported by hand, and triggers become Avalonia style selectors (`:pointerover`, `:pressed`, classes).
2. Replace WPF with Avalonia in the single project. One app for both OSes, but every upstream update
   to the UI would conflict and need manual re-porting.
3. Run the Windows build under Wine/CrossOver. No port at all, but WPF under Wine renders badly and
   it is not a Mac app.

The owner picked approach 1.

## Design

- New project `src/AmericasLauncher.Mac/AmericasLauncher.Mac.csproj`: `net8.0` (runs on the installed
  .NET 10 SDK; `net8.0` matches the original), `OutputType WinExe`, Avalonia 11 (latest stable),
  Fluent theme with dark variant, `AvaloniaUseCompiledBindings` off at first (code-behind style).
- It compiles the original `Services/*.cs` and `Models/*.cs` by linking them
  (`<Compile Include="..\AmericasLauncher\Services\**\*.cs" Link=... />`), and includes
  `Data/runners.json`, `assets/logo.png` and the release notes the same way the original does.
- Namespace stays `AmericasLauncher`, so the shared files compile unchanged.
- `App.axaml` / `App.axaml.cs`: same crash logging as the original; the crash message is shown in a
  small Avalonia dialog instead of `MessageBox`.
- `MainWindow.axaml`: a section-by-section port of `MainWindow.xaml`, keeping element names
  (`x:Name`) so the code-behind ports with the fewest changes. Styles move to a
  `Styles/LauncherStyles.axaml` file. Mapping rules:
  - WPF `Style TargetType` + `Trigger` → Avalonia `Style Selector` with classes and pseudo-classes.
  - `ControlTemplate` → Avalonia `ControlTheme` or template in a style.
  - `WindowChrome` custom title bar → `ExtendClientAreaToDecorationsHint="True"`; on macOS the native
    traffic-light buttons stay at top-left and the custom Windows min/max/close buttons are hidden.
  - Fonts: `Segoe UI` → system font (San Francisco); `Consolas` → `Menlo`;
    `Segoe MDL2 Assets` glyphs → equivalent text/path icons.
  - `.ico` window icon → `logo.png`.
- `MainWindow.axaml.cs`: the original code-behind ported: `DispatcherTimer`/`Dispatcher` →
  `Avalonia.Threading`, `OpenFileDialog`/`OpenFolderDialog` → `StorageProvider`, `MessageBox` → a
  small reusable dialog, `Process.Start(url)` → `open` via `Launcher.LaunchUriAsync`,
  `Hyperlink.RequestNavigate` → same via `Launcher`.
- Windows-only actions (dependency install, runner install/update/build, launch, self-update install) are guarded by one check (`OperatingSystem.IsWindows()`); on macOS they write
  "[!!] Not available on macOS yet" to the log and do nothing else. No shared service is changed.
- Config path: `LocalApplicationData` on macOS resolves to `~/Library/Application Support`, so the
  shared `ConfigService` already works there.

## Done means

- `cd src/AmericasLauncher.Mac && dotnet run` builds with no errors and opens the window.
- Each sidebar page opens and looks like the original screenshots in `docs/images/`
  (checked by screenshot).
- Settings survive a restart; Port Status loads live data; release notes show.
- Windows-only buttons show the "not available" message and don't crash.
- The original WPF project files are unchanged (`git diff --stat src/AmericasLauncher` is empty).

## Left to the builder

- Exact Avalonia package versions; how styles are split into files; the dialog helper's shape.
- How close each control gets pixel-wise — "matches the screenshots at a glance" is the bar.
