# Avalonia macOS UI (stage 1) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A new Avalonia project `src/AmericasLauncher.Mac` that opens the full Americas Launcher interface on an Apple Silicon Mac, with Windows-only actions disabled.

**Architecture:** The new project links the original `Services/` and `Models/` source files unchanged and contains a hand port of `MainWindow.xaml`/`.xaml.cs` to Avalonia, split by page into partial-class files. A headless test project drives the window with `Avalonia.Headless.XUnit`.

**Tech Stack:** .NET 8 target (built with installed SDK 10.0.401), Avalonia 12.2.0 (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter` not used), `Avalonia.Headless.XUnit` 12.2.0, xUnit.

**Spec:** `docs/superpowers/specs/2026-11-28-avalonia-mac-ui-design.md`

## Global Constraints

- The original project `src/AmericasLauncher/` is never modified: `git diff --stat main -- src/AmericasLauncher` must stay empty.
- Namespace of all new C# code: `AmericasLauncher` (so linked shared files compile unchanged).
- Every new `.cs` file starts with `// SPDX-License-Identifier: GPL-2.0-only`.
- Window: 1280×720, MinWidth 1024, MinHeight 620, centered, Background `#191E29`, Foreground `#F8FAFC`.
- Fonts: `Segoe UI` → default system font (omit FontFamily); `Consolas` → `Menlo`; `Segoe MDL2 Assets` glyphs → `PathIcon`/text equivalents.
- Title bar: `ExtendClientAreaToDecorationsHint="True"`, title bar height 36; native macOS traffic lights stay; the original custom min/max/close buttons are not ported.
- Apple Silicon only: no Nvidia page, no `nvidia` runner card, no GPU button; recommended presets use the card key `"apple"` (`RunnerProfile.PresetFor("apple")`).
- Windows-only actions write exactly `[!!] Not available on macOS yet.` to the log they would normally write to, and do nothing else.
- WPF → Avalonia mapping used everywhere: `Visibility` → `IsVisible` (bool); `Dispatcher.Invoke/BeginInvoke` → `Dispatcher.UIThread.Post/InvokeAsync`; `DispatcherTimer` → `Avalonia.Threading.DispatcherTimer`; `OpenFileDialog`/`OpenFolderDialog` → `StorageProvider.OpenFilePickerAsync/OpenFolderPickerAsync`; `Process.Start(url)` → `Launcher.LaunchUriAsync(new Uri(url))`; `Trigger` → style selectors (`:pointerover`, `:pressed`, `:checked`, `:disabled`, classes); `ControlTemplate` → `ControlTheme` or `Setter Property="Template"`.

## Review Focus

1. Config file written by an earlier run with Windows paths (`C:\Games\...`) or an `nvidia` runner selected → app still opens, nothing crashes, the selection falls back to the first visible runner. Test in Task 4.
2. No internet (Port Status) → the page shows the original's error text, no crash. Test in Task 5.
3. User cancels a file/folder picker → config unchanged, no exception. Test in Task 6.
4. Clicking a Windows-only button repeatedly or while another is "running" → only the "not available" line, buttons stay enabled. Test in Task 7.
5. Unhandled exception anywhere → `crash.log` written under `~/Library/Application Support/AmericasLauncher` and a dialog shown, app exits with code 1. Test in Task 1.

---

## File Structure

```
src/AmericasLauncher.Mac/
  AmericasLauncher.Mac.csproj     links ../AmericasLauncher/{Services,Models}/**/*.cs, Data/runners.json, assets/logo.png, release notes
  Program.cs                      Avalonia entry point (BuildAvaloniaApp)
  App.axaml / App.axaml.cs        Fluent dark theme, includes Styles/LauncherStyles.axaml, crash logging
  CrashReporter.cs                writes crash.log, shows dialog
  Styles/LauncherStyles.axaml     all 114 styles / 46 templates from Window.Resources, ported
  Dialogs/MessageDialog.axaml(.cs) replacement for MessageBox.Show (title, text, OK / Yes-No)
  MainWindow.axaml                the whole layout (title bar, sidebar, pages, toast)
  MainWindow.axaml.cs             fields, constructor, config load/save, navigation, log
  MainWindow.Home.cs              release notes, toast
  MainWindow.Launch.cs            runner cards, runner settings, launch/log
  MainWindow.PortStatus.cs        Port Status page
  MainWindow.Settings.cs          Settings + Runners pages, pickers, launch options, update check
  MacPlatform.cs                  NotAvailableMessage constant + IsWindowsOnlyActionAllowed
tests/AmericasLauncher.Mac.Tests/
  AmericasLauncher.Mac.Tests.csproj
  TestApp.cs                      [assembly: AvaloniaTestApplication] builder, temp config dir
  *Tests.cs                       one file per task below
```

Test isolation: `TestApp` sets `HOME` to a fresh temp directory before the app starts. On macOS, .NET 8+ resolves `LocalApplicationData` to `$HOME/Library/Application Support`, so config, logs and `crash.log` land in that temp dir. Tests read paths through `Environment.GetFolderPath(LocalApplicationData)`, never a hard-coded path.

Run all tests: `dotnet test tests/AmericasLauncher.Mac.Tests` (from repo root).

---

### Task 1: Project, app shell and crash reporting

**Files:**
- Create: `src/AmericasLauncher.Mac/AmericasLauncher.Mac.csproj`, `Program.cs`, `App.axaml`, `App.axaml.cs`, `CrashReporter.cs`, `Dialogs/MessageDialog.axaml`, `Dialogs/MessageDialog.axaml.cs`, `MainWindow.axaml` (empty window with the Global Constraints size/colors), `MainWindow.axaml.cs`
- Create: `tests/AmericasLauncher.Mac.Tests/AmericasLauncher.Mac.Tests.csproj`, `TestApp.cs`, `ShellTests.cs`
- Create: `AmericasLauncher.Mac.sln` at repo root containing both projects (not the WPF one)

**Interfaces:**
- Produces: `static class CrashReporter { static string CrashLogPath { get; } static void Report(Exception? ex) }` — writes `DateTime.Now + NewLine + ex.ToString()` to `CrashLogPath` (= `Path.Combine(GetFolderPath(LocalApplicationData), "AmericasLauncher", "crash.log")`), then shows `MessageDialog` titled `Americas Launcher crashed` if a UI is running.
- Produces: `MessageDialog.ShowAsync(Window owner, string title, string text, bool yesNo = false) : Task<bool>` (true = OK/Yes).
- Produces: `public partial class MainWindow : Window` with parameterless constructor.

- [ ] **Step 1: Write failing tests** in `ShellTests.cs`:
  - `MainWindow_Opens_WithSpecSize`: `new MainWindow().Show()`; assert `Width == 1280`, `Height == 720`, `MinWidth == 1024`, `MinHeight == 620`, `Title == "Americas Launcher"`.
  - `CrashReporter_WritesCrashLog`: `CrashReporter.Report(new InvalidOperationException("boom"))`; assert `File.ReadAllText(CrashReporter.CrashLogPath)` contains `"boom"`.
  - `SharedServices_AreCompiled`: assert `typeof(ConfigService).Assembly == typeof(MainWindow).Assembly`.
- [ ] **Step 2: Run** `dotnet test tests/AmericasLauncher.Mac.Tests` — Expected: build FAIL (types missing).
- [ ] **Step 3: Implement** the csproj (`OutputType WinExe`, `TargetFramework net8.0`, `Nullable enable`, `ImplicitUsings enable`, `AssemblyName AmericasLauncher`, `RootNamespace AmericasLauncher`, `Version 1.9.2`, Avalonia 12.2.0 packages; `<Compile Include="..\AmericasLauncher\Services\**\*.cs;..\AmericasLauncher\Models\**\*.cs" LinkBase="Shared" />`; `runners.json` as `Content` copied to `Data/runners.json`; `logo.png` as `AvaloniaResource` at `assets/logo.png`; release notes `EmbeddedResource` with `LogicalName="relnotes/%(Filename)%(Extension)"` exactly as the WPF csproj). App: `RequestedThemeVariant="Dark"`, `FluentTheme`; hook `AppDomain.CurrentDomain.UnhandledException` and `Dispatcher.UIThread.UnhandledException` → `CrashReporter.Report`, then `Environment.Exit(1)` for the dispatcher case after the dialog closes.
- [ ] **Step 4: Run** tests — Expected: 3 PASS. Also `dotnet run --project src/AmericasLauncher.Mac` opens an empty dark 1280×720 window (close it).
- [ ] **Step 5: Commit** `feat(mac): Avalonia project shell sharing Services and Models`

### Task 2: Styles

**Files:**
- Create: `src/AmericasLauncher.Mac/Styles/LauncherStyles.axaml` (port of `MainWindow.xaml` lines 22–445, `Window.Resources`)
- Modify: `App.axaml` (include it)
- Test: `tests/AmericasLauncher.Mac.Tests/StyleTests.cs`

**Interfaces:**
- Produces: style classes used by later tasks, one per original style key, named by lower-kebab-casing the WPF key (e.g. WPF `x:Key="PrimaryButton"` → `Classes="primary-button"`). Write the full key→class table as a comment at the top of the file; later tasks use that table.

- [ ] **Step 1: Write failing test** `Styles_Load_And_PrimaryButton_HasPatriotBlue`: load the app, create a `Button` with class `primary-button` in a window, assert its `Background` is the same color the WPF `PrimaryButton` style sets (copy the hex from the WPF file into the test).
- [ ] **Step 2: Run** — FAIL.
- [ ] **Step 3: Port** every style/template. Hover/pressed/checked/disabled triggers become pseudo-class selectors; `IsEnabled=False` triggers → `:disabled`; data triggers on `IsInstalled` (runner card) → a class `installed` set from code.
- [ ] **Step 4: Run** — PASS.
- [ ] **Step 5: Commit** `feat(mac): port launcher styles to Avalonia`

### Task 3: Window frame, title bar, sidebar, navigation, log

**Files:**
- Modify: `MainWindow.axaml` (port lines 447–652 and the content-area container; each page is an empty placeholder `Panel` with the original `x:Name`: `HomeView`, `LaunchView`, `PortStatusView`, `RunnersView`, `SettingsView`)
- Modify: `MainWindow.axaml.cs` (fields, constructor, config load via `ConfigService`, `Nav_Checked`, log batching timer from lines 137–160)
- Create: `MacPlatform.cs`
- Test: `NavigationTests.cs`

**Interfaces:**
- Produces: `void ShowPage(string name)` checks the matching nav `RadioButton`; `Nav_Checked` sets exactly one of the five views `IsVisible`.
- Produces: `void Log(string line)` (the original's batched log into the Launch log box).
- Produces: `static class MacPlatform { const string NotAvailableMessage = "[!!] Not available on macOS yet."; }`
- Nav buttons: `HomeNavButton`, `LaunchNavButton`, `PortStatusNavButton`, `RunnersNavButton`, `SettingsNavButton`. No `NvidiaNavButton`.

- [ ] **Step 1: Write failing tests:**
  - `Each_NavButton_Shows_Only_Its_View` (theory over the five names): check the button, assert only the matching view `IsVisible`.
  - `No_Nvidia_Navigation`: `window.FindControl<RadioButton>("NvidiaNavButton")` is null.
  - `TitleBar_Is_Extended`: `window.ExtendClientAreaToDecorationsHint` is true.
- [ ] **Step 2: Run** — FAIL.
- [ ] **Step 3: Implement.** Keep the flag accent line and the title text (`TitleUpdateText`, `SettingsUpdateDot` included). Leave 78 px left padding in the title bar for the traffic lights.
- [ ] **Step 4: Run** — PASS; `dotnet run` and click through the sidebar.
- [ ] **Step 5: Commit** `feat(mac): title bar, sidebar and page navigation`

### Task 4: Launch page

**Files:**
- Modify: `MainWindow.axaml` (port `LaunchView`, lines 653–925, without `GpuButton`)
- Create: `MainWindow.Launch.cs` (runner cards, selection, runner settings, Series X/S button, launch/stop, log input, from the original code-behind; Nvidia code not ported)
- Test: `LaunchPageTests.cs`

**Interfaces:**
- Consumes: `Log`, `MacPlatform.NotAvailableMessage`, styles table.
- Produces: `IReadOnlyList<RunnerProfile> VisibleRunners` = all from `RunnerService` profiles except `Id == "nvidia"`; `string GpuKey => "apple"` used wherever the original reads `_config.RunnerGpu`.

- [ ] **Step 1: Write failing tests:**
  - `Runner_Cards_Exclude_Nvidia`: card list items' ids do not contain `"nvidia"` and count equals runners.json entries minus 1.
  - `No_Gpu_Button`: `FindControl<Button>("GpuButton")` is null.
  - `Config_With_Windows_Paths_And_Nvidia_Selected_Still_Opens` (Review Focus 1): write a config JSON with `GameFolder = "C:\\Games\\X"` and selected runner `nvidia` into the test config dir, open the window, assert the first visible runner is selected and no exception.
- [ ] **Step 2: Run** — FAIL.
- [ ] **Step 3: Implement.** The Launch button handler and Install/Update handlers call the guard from Task 7 (until then, write `MacPlatform.NotAvailableMessage` directly).
- [ ] **Step 4: Run** — PASS; visually compare with `docs/images/launch-view.png`.
- [ ] **Step 5: Commit** `feat(mac): launch page with runner cards`

### Task 5: Home page, release notes, toast, Port Status

**Files:**
- Modify: `MainWindow.axaml` (port `HomeView` 926–943, `PortStatusView` 1122–1347, `ReleaseNoteToast` 1953–1995)
- Create: `MainWindow.Home.cs` (`LoadReleaseNotes`, toast timer), `MainWindow.PortStatus.cs`
- Test: `HomeAndPortStatusTests.cs`

**Interfaces:**
- Consumes: `PortStatusService` (shared, unchanged). To test offline, `MainWindow` gets an internal constructor `MainWindow(HttpMessageHandler? http)` passed to the services that accept an `HttpClient`; if `PortStatusService` has no such seam, the test uses an unreachable proxy via `HttpClient.DefaultProxy` instead — do not modify the shared service.

- [ ] **Step 1: Write failing tests:**
  - `ReleaseNotes_List_All_Embedded_Versions`: `ReleaseNotesPanel` child count equals the number of `relnotes/*.md` resources (19).
  - `PortStatus_Offline_Shows_Error_Not_Crash` (Review Focus 2): with a failing handler, open Port Status, assert the page shows the same error text the WPF code sets on failure.
- [ ] **Step 2: Run** — FAIL.
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Run** — PASS; visually compare Port Status with `docs/images/port-status.jpg` (run with internet).
- [ ] **Step 5: Commit** `feat(mac): home, release notes, toast and port status`

### Task 6: Runners and Settings pages

**Files:**
- Modify: `MainWindow.axaml` (port `RunnersView` 1348–1389 and `SettingsView` 1390–1951 including `CustomRunnerCard`, `LaunchOptionsCard`, Recommended Settings section)
- Create: `MainWindow.Settings.cs` (pickers, storage & cache sizes, delete runner / clear cache, launch options store, links)
- Test: `SettingsTests.cs`

The launcher update check is **not** wired up on the Mac: `LauncherUpdateService` reads the original author's Windows releases, so it would announce Windows updates. The In-App Updates card stays visible, its buttons are guarded (Task 7), the Auto Update switch is disabled, and the startup check, `TitleUpdateText` and `SettingsUpdateDot` are never shown.

**Interfaces:**
- Consumes: `ConfigService`, `LaunchOptionsStore`.
- Produces: `Task PickGameFolderAsync()`, `Task PickGameExeAsync()` — file filter for the exe: all files (a Mac has no `.exe` association), title as in the original.

- [ ] **Step 1: Write failing tests:**
  - `Config_Survives_Restart`: set game folder text via the code path used after a pick, close window, open a new one, assert the same value is shown.
  - `Cancelled_Picker_Leaves_Config_Unchanged` (Review Focus 3): with a fake `IStorageProvider` returning an empty list, call `PickGameFolderAsync()`, assert config unchanged and no exception.
  - `Recommended_Uses_Apple_Key`: for a runner whose `Recommended` has only `"both"`, the shown preset equals `PresetFor("both")`.
- [ ] **Step 2: Run** — FAIL.
- [ ] **Step 3: Implement.** For the picker seam, `MainWindow` has `internal IStorageProvider? StorageOverride` used instead of `StorageProvider` when set.
- [ ] **Step 4: Run** — PASS; visually compare with `docs/images/settings-view.png`.
- [ ] **Step 5: Commit** `feat(mac): runners and settings pages`

### Task 7: Windows-only guards and final check

**Files:**
- Modify: `MacPlatform.cs`, `MainWindow.Launch.cs`, `MainWindow.Settings.cs`
- Create: `src/AmericasLauncher.Mac/README.md` (how to run on a Mac: `dotnet run --project src/AmericasLauncher.Mac`; what works in stage 1)
- Test: `GuardTests.cs`

**Interfaces:**
- Produces: `static bool MacPlatform.Block(Action<string> log)` — returns true and writes `NotAvailableMessage` when `!OperatingSystem.IsWindows()`. Every Windows-only handler (`Install`, `Update`, `Launch`, `Stop` when nothing runs, dependency install, `Check for Updates`, `Update Now`) starts with `if (MacPlatform.Block(Log)) return;` (Settings handlers pass the status-text setter instead of `Log`).

- [ ] **Step 1: Write failing tests:**
  - `WindowsOnly_Buttons_Log_NotAvailable` (theory over each guarded button name): click it via `RaiseEvent(new RoutedEventArgs(Button.ClickEvent))`, assert the log contains `NotAvailableMessage` once.
  - `Repeated_Clicks_Keep_Buttons_Enabled` (Review Focus 4): click Launch 3 times, assert 3 messages and `IsEnabled` still true, and no "Stop Game" text.
- [ ] **Step 2: Run** — FAIL.
- [ ] **Step 3: Implement** the guard and apply it.
- [ ] **Step 4: Run** all tests — PASS. Then `git diff --stat main -- src/AmericasLauncher` — Expected: empty. Then `dotnet run --project src/AmericasLauncher.Mac`, screenshot each page, compare with `docs/images/`.
- [ ] **Step 5: Commit** `feat(mac): guard Windows-only actions; stage 1 complete`

### Task 8: GitHub repository content for the Mac fork

The owner asked that most of the information on GitHub describe the Mac version.

**Files:**
- Rewrite: `README.md` (English) — Mac fork of Americas Launcher for Apple Silicon (M1+, macOS 15+), credits and link to `isaac-btw/AmericasLauncher`, GPL-2.0 notice, status table (stage 1: interface only; stage 2: Mac runners), requirements (Apple Silicon, .NET 8+ SDK to build), build/run: `dotnet run --project src/AmericasLauncher.Mac`, list of the Mac runners planned for stage 2 (pragyaangaur/VIctory-macOS, paveledits/ScarlettMac, utkarshxdev/xcl-mac) with "experimental, not playable yet". No Windows instructions, no winget, no Nvidia page. Screenshots: new ones from Task 7 saved to `docs/images/mac/`.
- Delete: `README.es.md`, `README.hi.md`, `README.it.md`, `README.pl.md`, `README.pt-BR.md`, `README.ru.md`, `README.tr.md`, `README.zh.md` (they describe the Windows app) and the language-switcher line.
- Rewrite: `.github/workflows/build.yml` — `runs-on: macos-latest`, setup-dotnet `8.0.x` and `10.0.x`, `dotnet test tests/AmericasLauncher.Mac.Tests`, `dotnet publish src/AmericasLauncher.Mac -c Release -r osx-arm64 --self-contained true -o publish`, upload artifact `AmericasLauncher-osx-arm64`. Triggers: `pull_request` and `workflow_dispatch` only (macOS minutes on a private repo count 10×).
- Delete: `.github/workflows/release.yml` (Windows zip release; Mac releases come with `.app` packaging later).
- Keep: `LICENSE`, `release-notes/` (author's history, shown in the app).
- GitHub settings (via `gh repo edit`): topics `macos`, `apple-silicon`, `avalonia`, `launcher`. Description already set.

- [ ] **Step 1: Write** the README and delete the translated ones.
- [ ] **Step 2: Verify** `grep -niE 'winget|windows 10|nvidia|\.exe' README.md` returns only lines that explicitly say what the fork does *not* do.
- [ ] **Step 3: Rewrite** `build.yml`, delete `release.yml`; check syntax with `gh workflow view` after push or `actionlint` if installed.
- [ ] **Step 4: Set topics** `gh repo edit JzM1ckey/AmericasLauncher-MacOS --add-topic macos,apple-silicon,avalonia,launcher`.
- [ ] **Step 5: Commit** `docs: describe the macOS fork on GitHub`
