# Simplified Settings Redesign (v3.9.0) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Redesign runner game settings in `AmericasLauncher.Mac` after `WinMac.app` v0.1.21 (goal cards, `FramePath` diagram, clean rows + Explanation inspector, progressive disclosure, F10 override banner, WinMac v0.1.21 + Vodka macOS Dec 29 option sync) and consolidate main launcher `Settings` from 6 categories to 4, releasing as `v3.9.0`.

**Architecture:** Keep pure data & math in `Mac/MacGameSettings.cs`, `Mac/MacVodkaOptions.cs`, and `Mac/MacSettings.cs` so unit tests cover all logic headlessly; render the redesigned runner settings UI in `MainWindow.Settings.cs` and consolidated launcher Settings in `MainWindow.axaml`; localize every new string across all 5 non-English `MacLocalizer.*.cs` files.

**Tech Stack:** .NET / C#, Avalonia 12.2.0 (`AmericasLauncher.Mac`), xUnit + Avalonia Headless (`tests/AmericasLauncher.Mac.Tests`).

**Spec:** `docs/superpowers/specs/2026-12-29-simplified-settings-design.md`

## Global Constraints
- Base on `origin/main` (`mac-3.8.0`), target `<Version>3.9.0</Version>` in `src/AmericasLauncher.Mac/AmericasLauncher.Mac.csproj`.
- Do not modify `src/AmericasLauncher/` (Windows launcher).
- Preserve backward compatibility for `config.json`, `mac-settings.json`, `launch-options.json`, and `settings.ini`.
- Every new user-facing string must be translated in `Uk`, `Ru`, `Fr`, `Es`, `Zh` localizers.
- `dotnet test` on `tests/AmericasLauncher.Mac.Tests/` must pass with zero failures.

## Review Focus
- `WINMAC_CONSOLE=ps5-pro` round-trip: selecting `PS5 Pro look` writes `WINMAC_CONSOLE=series-x` and `WINMAC_PRO_LOOK=1`, `CurrentChoice` returns `"PS5 Pro look"`, and switching to `"Series X"` or `"default"` clears `WINMAC_PRO_LOOK`.
- `FramePath` math with unusual/missing values: missing `WINMAC_OUTPUT` defaults to `1920x1080`, `balanced` = 58%, `quality` = 2/3, percentage strings (`44%`) snap to 16-pixel grid without crashing on malformed strings.
- F10 override banner: detects non-default `settings.ini` `upscaler` when either `WINMAC_FIDELITYFX_METALFX` is explicitly set OR FSR 4 is installed; Clear resets only conflicting `settings.ini` keys to `default`.
- Legacy `ShowSettingsGroup` callers: passing old names (`SettingsUpdatesGroup`, `SettingsLauncherGroup`, `SettingsGameGroup`, `SettingsRunnersGroup`) still routes to the right consolidated group without crashing.
- Vodka macOS new options (`LARP_PADSPEAKER=1`, `AL_VODKA_LOW_MEMORY` → `--low-memory`): properly forwarded to env/args and skipped when unsupported.

---

### Task 1: Model & Data Layer — `MacGameSettings`, `MacVodkaOptions`, `MacSettings`
**Files:**
- Modify: `src/AmericasLauncher.Mac/Mac/MacGameSettings.cs`
- Modify: `src/AmericasLauncher.Mac/Mac/MacVodkaOptions.cs`
- Modify: `src/AmericasLauncher.Mac/Mac/MacSettings.cs`
- Create: `tests/AmericasLauncher.Mac.Tests/SimplifiedSettingsTests.cs`

**Interfaces:**
- `GameSettingEntry` gains optional `string DefaultLabel = ""`, `string ShortHint = ""`, `bool Advanced = false`.
- `MacGameSettings.EffectiveDefaultLabel(GameSettingEntry e)` → `string`
- `MacGameSettings.EffectiveShortHint(GameSettingEntry e)` → `string`
- `MacGameSettings.RecommendedGoalName(long physicalBytes)` → `string` (`"Fastest"`, `"Balanced"`, `"Best picture"`)
- `MacGameSettings.MatchingGoalName(RunnerProfile p, Func<string, string?> env)` → `string?`
- `MacGameSettings.ComputeFramePath(string? output, string? upscalerMode, int screenW, int screenH)` → `FramePathInfo`
- `MacGameSettings.DetectF10Overrides(RunnerProfile p, Func<string, string?> env, IReadOnlyDictionary<string, string> iniValues, bool fsrInstalled)` → `IReadOnlyList<F10Override>`
- `MacSettings.ShowSettingsInspector` (`bool`, default `true`)
- `MacVodkaOptions`: add `LowMemory` (`AL_VODKA_LOW_MEMORY` → `--low-memory`) and `LARP_PADSPEAKER` (`DualSense speaker`).

- [ ] **Step 1:** Write unit tests in `tests/AmericasLauncher.Mac.Tests/SimplifiedSettingsTests.cs` covering all new helpers, `PS5 Pro look` round-trip, `WINMAC_HDR_SCENE_WHITE`/`WINMAC_HDR_SHADOWS`/`WINMAC_METAL_QUIT_KEY`/`WINMAC_APP`/`WINMAC_NATIVE_ANY_PAD`/`WINMAC_SET=m4max-seriesx`/`WINMAC_KEYMAP=playstation`, `Advanced` flags, `FramePath` math, F10 override detection, RAM goal recommendation, and Vodka `LARP_PADSPEAKER`/`--low-memory`.
- [ ] **Step 2:** Implement the model updates in `MacGameSettings.cs`, `MacVodkaOptions.cs`, and `MacSettings.cs`.
- [ ] **Step 3:** Run `dotnet test tests/AmericasLauncher.Mac.Tests/AmericasLauncher.Mac.Tests.csproj --filter SimplifiedSettingsTests` and verify PASS.

### Task 2: Runner Game Settings UI Redesign (WinMac Style)
**Files:**
- Modify: `src/AmericasLauncher.Mac/MainWindow.Settings.cs`
- Modify: `src/AmericasLauncher.Mac/MainWindow.axaml`
- Modify: `src/AmericasLauncher.Mac/Styles/LauncherStyles.axaml`

**Interfaces:**
- Consumes Task 1 helpers (`EffectiveDefaultLabel`, `EffectiveShortHint`, `RecommendedGoalName`, `MatchingGoalName`, `ComputeFramePath`, `DetectF10Overrides`, `MacSettings.ShowSettingsInspector`).
- Renders: Goal cards ("How should it run?") with active highlight + Recommended badge + `Needs 24 GB` gating + `Reset all`; F10 override banner with `Clear`; `FramePath` visual card on Picture tab; clean 1-line `GameSettingTile` with inline `↺` reset button and real default label; toggleable right-hand `Explanation` inspector panel; per-tab `"Show advanced options (N)"` progressive disclosure.

- [ ] **Step 1:** Add styles in `LauncherStyles.axaml` for goal cards, selected option row, inline reset button, F10 warning banner, and explanation panel.
- [ ] **Step 2:** Update `MainWindow.Settings.cs` (`UpdateGameSettings`, `QuickSetsRow` → `GoalCardsRow`, `FramePathCard`, `F10OverrideBanner`, `GameSettingsTab` with 2-column inspector + advanced disclosure, `GameSettingTile` with `↺` and real default labels).
- [ ] **Step 3:** Run `dotnet test` to verify compilation and existing runner settings tests pass.

### Task 3: Main Launcher `Settings` Consolidation (6 → 4 Categories)
**Files:**
- Modify: `src/AmericasLauncher.Mac/MainWindow.axaml`
- Modify: `src/AmericasLauncher.Mac/MainWindow.Settings.cs`
- Modify: `src/AmericasLauncher.Mac/MainWindow.Launch.cs`
- Modify: `tests/AmericasLauncher.Mac.Tests/FoldersAndSidebarTests.cs`

**Interfaces:**
- 4 categories: `SettingsGeneralGroup` (Updates + Preferences), `SettingsGameRunnersGroup` (Game Files + Runners & Custom Slots), `SettingsStorageGroup` (Storage & Cache + Reset), `SettingsLaunchOptionsGroup` (Advanced — Launch Options).
- `ShowSettingsGroup(string name)` maps legacy group names (`SettingsUpdatesGroup`/`SettingsLauncherGroup` → `SettingsGeneralGroup`; `SettingsGameGroup`/`SettingsRunnersGroup` → `SettingsGameRunnersGroup`).

- [ ] **Step 1:** Consolidate `SettingsCategories` and groups in `MainWindow.axaml` with concise, clear descriptions.
- [ ] **Step 2:** Update `SettingsGroups`, `ShowSettingsGroup` (with legacy alias mapping), and `MainWindow.Launch.cs` callers.
- [ ] **Step 3:** Update `FoldersAndSidebarTests.cs` (and add legacy alias assertion) and run `dotnet test`.

### Task 4: Localization (All 6 Languages), Version Bump (`3.9.0`), Release Notes & Verification
**Files:**
- Modify: `src/AmericasLauncher.Mac/Mac/MacLocalizer.Uk.cs`
- Modify: `src/AmericasLauncher.Mac/Mac/MacLocalizer.Ru.cs`
- Modify: `src/AmericasLauncher.Mac/Mac/MacLocalizer.Fr.cs`
- Modify: `src/AmericasLauncher.Mac/Mac/MacLocalizer.Es.cs`
- Modify: `src/AmericasLauncher.Mac/Mac/MacLocalizer.Zh.cs`
- Modify: `src/AmericasLauncher.Mac/AmericasLauncher.Mac.csproj` (`3.9.0`)
- Create: `release-notes/v3.9.0.md`
- Modify: `tests/AmericasLauncher.Mac.Tests/ScreenshotTests.cs` (if needed to capture new settings & runner settings screens)

- [ ] **Step 1:** Add translations for all new strings across all 5 localizers.
- [ ] **Step 2:** Bump version to `3.9.0` and write `release-notes/v3.9.0.md`.
- [ ] **Step 3:** Run full `dotnet test` + capture screenshots via `ScreenshotTests` (clicking through WinMac settings, Picture/FramePath, Explanation panel, Advanced toggle, and all 4 main Settings categories).
- [ ] **Step 4:** Inspect screenshots with `read_file` to verify zero visual glitches or clipping, and present screenshots + summary to the user.
