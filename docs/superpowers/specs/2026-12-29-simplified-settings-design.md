# Simplified Settings Redesign (v3.9.0)

**Date:** 2026-12-29  
**Base:** `origin/main` (`mac-3.8.0`) → target `v3.9.0`  
**Scope:** `src/AmericasLauncher.Mac/` and `tests/AmericasLauncher.Mac.Tests/`

---

## 1. Intent & Why

Players configuring games in `AmericasLauncher.Mac` currently face two friction points:

1. **Runner game settings are dense and hard to scan.** On runner pages (especially `WinMac`, `WinMac 16 GB`, and `Vodka macOS`), every option renders a 3–5 line paragraph directly beneath its label, every dropdown shows an opaque `"default"` without revealing what the default actually is, rare diagnostic flags sit alongside everyday graphics options, and quick presets are plain buttons with no indication of which preset is active or recommended for the user's Mac.
2. **Main launcher Settings are fragmented.** The sidebar `Settings` page splits a modest set of controls across 6 separate categories (`Launcher updates`, `Game`, `Runners`, `Launch Options`, `Storage & Cache`, `General`), with verbose descriptions and a standalone `Launch Options` tab that duplicates the `Advanced` section on runner pages.

`WinMac.app` (`v0.1.21`) demonstrates a much clearer mental model for macOS game settings: hardware-aware goal cards ("How should it run?"), a visual resolution pipeline (`FramePath`), scannable 1-line option rows with inline reset buttons and real default labels, and a toggleable right-hand **Explanation** inspector. Bringing this clarity to `AmericasLauncher.Mac`—while consolidating the launcher's own `Settings` into 4 clean categories and syncing WinMac `v0.1.21` options—makes the entire launcher easier to understand at a glance.

---

## 2. Goals, Non-Goals & Anti-Goals

### Goals
- **Runner settings in WinMac style** for runners that expose game settings (`WinMac`, `WinMac 16 GB`, `Vodka macOS`):
  - **Goal cards** ("How should it run?") with active selection state, a hardware-aware `Recommended` badge (based on `MacMemory.PhysicalBytes`), RAM gating for demanding presets, and a clear indicator when the user has customized individual settings.
  - **Visual resolution pipeline (`FramePath`)** on the Picture tab showing drawn resolution → upscaled output → display resolution and megapixels per frame.
  - **Scannable option rows**: concise title + single-line gist, inline `↺` reset-to-default button (only visible when modified), and dropdowns displaying the **actual default value** (e.g., `Balanced (58%)`, `FSR 4 Lite (default)`) instead of bare `"default"`.
  - **Toggleable Explanation side panel** beside the option list showing the selected option's full description, requirements, default value, and underlying env/ini key.
  - **Progressive disclosure for rare/diagnostic switches**: hide low-level/troubleshooting options behind an inline `"Show advanced options"` toggle per tab (automatically expanded if the user has already customized any of them).
  - **F10 conflict banner**: detect when a `settings.ini` value set in-game overrides a launcher env var, list the conflicting keys, and offer a one-click `Clear` button.
  - **Sync WinMac `v0.1.21` options**: add missing options (`PS5 Pro look`, `HDR brightness`, `HDR dark areas`, `Command-Q quits at once`, `Game as its own app`, `Other controllers natively`, `M4 Max Series X RT` memory preset, `PlayStation` control layout).
- **Consolidated main launcher `Settings`** (from 6 categories to 4):
  1. **General** (Launcher Updates + Auto-update, Language, Pre-launch Tips, Review Before Build)
  2. **Game & Runners** (Game Folder, Game Executable, Recommended Settings toggle, Custom Runners 1–3)
  3. **Storage & Cache** (Custom Directories, Pipeline/Shader Cache, Installed Runners storage, Reset actions)
  4. **Advanced** (Per-runner Launch Options editor, clearly framed for power users and runners without a runner page)
- **Full localization** across all 6 supported languages (`en`, `uk`, `ru`, `fr`, `es`, `zh-Hans`).

### Non-Goals
- Do not modify the Windows launcher (`src/AmericasLauncher/`).
- Do not redesign top-level sidebar navigation (`Home`, `Release Notes`, `Launch`, `Save`, `Mods`, `Folders`, `Port Status`, `Runners`, `Settings`).
- Do not add WinMac's Community Configs browser or Benchmarks page in this release.
- Do not change how `launch-options.json`, `settings.ini`, `config.json`, or `mac-settings.json` are stored on disk.

### Anti-Goals
- Never silently drop or overwrite existing user settings in `launch-options.json` or `settings.ini`.
- Never surface raw `WINMAC_*` variable names as primary row titles in normal settings (show them only in the Explanation inspector and Advanced launch options).
- Never break Avalonia headless unit/screenshot tests or leave untranslated English strings in localized UI paths.

---

## 3. Constraints

- **Branching:** Base all implementation work on `origin/main` (`mac-3.8.0`), bumping `<Version>` in `AmericasLauncher.Mac.csproj` to `3.9.0`.
- **Framework:** Avalonia 12.2.0 (`src/AmericasLauncher.Mac/`), pure C# / AXAML without adding third-party UI packages.
- **Backward compatibility:** Existing `config.json`, `mac-settings.json`, `launch-options.json`, and `settings.ini` files must load cleanly without migration loss.
- **Verification:** `dotnet test` on `tests/AmericasLauncher.Mac.Tests/` must pass completely.

---

## 4. Approaches Considered

1. **Light in-place cleanup:** Move long descriptions to hover tooltips, replace `"default"` labels with actual defaults, add inline `↺` reset buttons, and add `v0.1.21` options.  
   *Trade-off:* Lowest effort, but leaves technical clutter mixed with everyday options and misses the biggest clarity wins (goal cards, resolution diagram, explanation inspector).
2. **WinMac-style runner settings only:** Redesign runner game settings with goal cards, `FramePath`, clean rows + explanation inspector, and `v0.1.21` sync, while leaving the 6-category main `Settings` untouched.  
   *Trade-off:* High impact on game configuration, but leaves main launcher `Settings` fragmented and duplicating `Launch Options`.
3. **Full redesign — runner settings + consolidated launcher Settings *(Chosen)*:** Everything from Approach 2 plus consolidating main launcher `Settings` into 4 clearer categories with tighter copy.  
   *Trade-off:* Larger change touching `MainWindow.axaml`, `MainWindow.Settings.cs`, `MacGameSettings.cs`, all localizers, and settings tests, in exchange for a cohesive, simple experience across the whole app.

---

## 5. Detailed Design

### Part A: Runner Game Settings (`MacGameSettings.cs`, `MainWindow.Settings.cs`, `MainWindow.axaml`)

#### 1. Goal Cards ("How should it run?")
Replace the row of plain blue `QuickSetsRow` buttons for WinMac with a horizontal grid of selectable cards above the settings tabs:
- **Cards:** `Fastest`, `Balanced`, `Best picture` (plus a subtle `Reset all` link/button in the header row to restore all launch variables to default with confirmation).
- **Hardware recommendation:** Determine the recommended goal from `MacMemory.PhysicalBytes`:
  - `<= 18 GB` → `Fastest` (`Recommended` badge)
  - `19–35 GB` → `Balanced` (`Recommended` badge)
  - `>= 36 GB` → `Best picture` (`Recommended` badge)
  - `Best picture` is dimmed/disabled with a `Needs 24 GB` badge on Macs with `< 24 GB` RAM (still allowing manual per-option overrides below if desired).
- **Active state:** Detect if the current launch variables match one of the goals; highlight the matching card with an accent border and checkmark. If the user has customized one of the goal's variables so none match, show a compact note above the cards ("Using custom settings") without highlighting any card.

#### 2. Visual Resolution Pipeline (`FramePath`)
Shown at the top of the `Picture` tab for `WinMac` and `WinMac 16 GB`:
- Computes three sizes:
  1. **The game draws:** output size × render scale (`balanced` = 0.58, `quality` = 2/3, `NN%` = NN/100, snapped to 16-pixel grid).
  2. **Upscaled to:** `WINMAC_OUTPUT` / `WINMAC_OUTPUT_SIZE` (default `1920 × 1080`).
  3. **Your display:** primary screen pixel dimensions (from Avalonia `Screens.Primary`, fallback `2560 × 1600`).
- Renders nested proportional rectangles on the left (display outline, upscaled fill, drawn solid fill) and the three labeled dimensions + `"X.X million pixels drawn per frame — fewer pixels means higher FPS"` on the right. Updates live when Resolution or Render quality changes.

#### 3. F10 Override Banner
Keep `MoveDuplicateLaunchValues()` for the 20 migrated F10 keys (those options are edited directly in `settings.ini` now). The F10 Override Banner handles launcher-controlled options whose `settings.ini` counterpart is non-default and would silently override the launcher:
- Specifically check `settings.ini` `upscaler`: trigger when `upscaler` is non-default AND either `WINMAC_FIDELITYFX_METALFX` is explicitly set OR FSR 4 is installed (because `DefaultUpscaler` defaults to FSR 4 Lite, which a non-default `settings.ini` `upscaler` would override), plus any future launcher-controlled key present in `HiddenIniKeys`.
- Show a warning banner at the top of the settings card listing the conflicting option(s) (e.g., `Upscaler: F10 uses "spatial", overriding launcher "FSR 4 Lite"`).
- Provide a **Clear** button that resets those specific keys in `settings.ini` back to `default` and refreshes the UI.

#### 4. Scannable Option Rows + Explanation Inspector
Extend `GameSettingEntry` with optional metadata:
- `string DefaultLabel = ""` — human-readable default shown as the first ComboBox item instead of bare `"default"` (e.g., `"Balanced (58%)"`, `"FSR 4 Lite (default)"`, `"Fit 16:9 (default)"`, `"On (default)"`). Fallback when empty: `"Default"`.
- `string ShortHint = ""` — concise 1-line gist shown directly under the option name in the row. If empty, auto-derive the first sentence of `Hint`.
- `bool Advanced = false` — marks rare/diagnostic options so they are hidden by default behind a per-tab `"Show advanced options (N)"` toggle (auto-opened if any advanced option in that tab is currently set to a non-default value).

**Layout of the settings tab body:**
- Two-column `Grid` (`*` for the option list, `Auto` for the optional `280px` right-hand **Explanation** panel).
- A toolbar toggle button (`Explanation`) lets the user show/hide the panel (persisted in `MacSettings.ShowSettingsInspector`, default `true`).
- Each option row (`GameSettingTile`):
  - Clicking the row selects it (subtle tinted highlight) and updates the Explanation panel.
  - Left: **Option Name** + 1-line **ShortHint** (plus green `"Takes effect at once"` badge only when `entry.Now` is true).
  - Right: `↺` reset button (only visible when current value ≠ default) + `ComboBox` (`210px` wide) showing `DefaultLabel` for the default item.
- **Explanation panel** displays for the currently selected option:
  - Option title
  - Full `Hint` description (untruncated, wrapped)
  - Structured facts: **Default** (`DefaultLabel`), **Applies** (`At once` or `Next launch`), **Source** (`settings.ini` or env variable name in monospace, e.g., `WINMAC_UPSCALER_MODE`).

#### 5. WinMac `v0.1.21` Option Sync & Progressive Disclosure
Add the following WinMac `v0.1.21` launch options to `MacGameSettings.WinMacLaunch`:

| Env Key | Label | Choices (UI → Env Value) | Default Label | Tab / Section | Advanced? |
|---|---|---|---|---|---|
| `WINMAC_CONSOLE` | Console profile | `Series X` → `series-x` (`WINMAC_PRO_LOOK=null`), `PS5 Pro look` → `series-x` + `Also: WINMAC_PRO_LOOK=1` | `Series S (default)` | Picture / Output | No |
| `WINMAC_APP` | Game as its own app | `on` → `1`, `off` → `0` | `Off (default)` | System / General | No |
| `WINMAC_METAL_QUIT_KEY` | Command-Q quits at once | `on` → `1`, `off` → `0` | `Off (default)` | System / General | No |
| `WINMAC_HDR_SCENE_WHITE` | HDR brightness | `150 nits` → `150`, `200 nits` → `200`, `250 nits` → `250`, `300 nits` → `300`, `350 nits` → `350`, `400 nits` → `400`, `450 nits` → `450`, `500 nits` → `500` | `Game default` | Picture / Display | No |
| `WINMAC_HDR_SHADOWS` | HDR dark areas | `As they are` → `0`, `A little brighter` → `0.5`, `Brighter` → `1`, `Clearly brighter` → `1.5`, `Much brighter` → `2`, `Very bright` → `3`, `Brightest` → `4` | `As they are (default)` | Picture / Display | No |
| `WINMAC_KEYMAP` | Control layout | Add `playstation` (`PlayStation`) alongside `pc`, `legacy`, `xbox` | `PC (default)` | Controls / Keyboard & controller | No |
| `WINMAC_NATIVE_ANY_PAD` | Other controllers natively | `on` → `1`, `off` → `0` (independent toggle; no `Also` overrides) | `Off (default)` | Controls / Keyboard & controller | Yes |
| `WINMAC_SET` | Memory preset | Add `m4max-seriesx` (`M4 Max Series X RT`) alongside `16gb` (`16 GB Mac`) | `Automatic` | System / Memory | No |

**Persistence call (builder-verified):** `WINMAC_CONSOLE` = `PS5 Pro look` persists the real WinMac env vars directly (`WINMAC_CONSOLE=series-x` and `WINMAC_PRO_LOOK=1`) via `GameSettingEntry.Values` + `Also`, matching `UpscalerChoices`/`UpscalerAlso`. `MacLaunchService` needs no special translation, and `CurrentChoice` round-trips cleanly.

Mark the following existing low-level/diagnostic options as `Advanced = true`:
- `WINMAC_APPLE78`, `WINMAC_METAL_HUD_SCALE`, `WINMAC_METAL_INIT_PROBE_RAYS`, `WINMAC_WAIT_FOR_CULL`
- `WINMAC_PREWARM_JOBS`, `WINMAC_KEYS`
- `WINMAC_ONE_PAD`, `WINMAC_MOUSE_DEADZONE`, `WINMAC_STICK_DEADZONE`, `WINMAC_STEER_RAMP`
- `WINMAC_DUALSENSE_TRACE`, `WINMAC_DUALSENSE_EARLY_BRAKE`, `WINMAC_DUALSENSE_AUDIO_MODE`, `WINMAC_DUALSENSE_USB_DETAIL`, `WINMAC_DUALSENSE_USB_VOLUME`, `WINMAC_DUALSENSE_SPEAKER`
- `WINMAC_METAL_TEX_MIP_DROP`, `WINMAC_METAL_BUDGET_GB`, `WINMAC_METAL_GOVERNOR`, `WINMAC_METAL_NO_APP_NAP`, `WINMAC_METAL_NO_CACHE`, `WINMAC_COMPUTE_PACK`, `WINMAC_BVH_BRANCH`, `RAYS_PLUS`

---

### Part B: Main Launcher `Settings` (`MainWindow.axaml`, `MainWindow.Settings.cs`)

Consolidate the 6 sidebar categories in `SettingsView` into **4 clear categories**:

1. **`General` (`SettingsGeneralGroup`, default active):**
   - **Launcher Updates** card (current version, Check for Updates / Update Now, Auto-update toggle, outdated-version warning)
   - **Preferences** card (Launcher Language, Pre-launch Tips toggle, Review Before Build toggle — with concise 1-line descriptions)
2. **`Game & Runners` (`SettingsGameRunnersGroup`):**
   - **Game Files** card (Game Folder, Game Executable)
   - **Runners** card (Recommended Settings toggle + Custom Runners Slots 1–3)
3. **`Storage & Cache` (`SettingsStorageGroup`):**
   - Same storage functionality (Custom Directories, Pipeline/Shader Cache, Installed Runners sizes/clear/delete, Reset section) with cleaner, shorter helper text.
4. **`Advanced` (`SettingsLaunchOptionsGroup`):**
   - Per-runner Launch Options editor (`LaunchOptionsCard`), with a short note explaining that installed runners also expose their settings directly on their runner page.

**Compatibility for `ShowSettingsGroup(string name)`:**
- Primary group names: `SettingsGeneralGroup`, `SettingsGameRunnersGroup`, `SettingsStorageGroup`, `SettingsLaunchOptionsGroup`.
- Legacy aliases mapped automatically inside `ShowSettingsGroup`:
  - `SettingsUpdatesGroup`, `SettingsLauncherGroup` → `SettingsGeneralGroup`
  - `SettingsGameGroup`, `SettingsRunnersGroup` → `SettingsGameRunnersGroup`
- Update internal callers (`MainWindow.Launch.cs`) and tests (`FoldersAndSidebarTests.cs`) to use the 4 canonical group names.

---

### Part C: Localization & Testing

- Add translations for all new UI labels, goal card titles/descriptions, `FramePath` labels, F10 banner strings, and new WinMac `v0.1.21` options in:
  - `MacLocalizer.Uk.cs`, `MacLocalizer.Ru.cs`, `MacLocalizer.Fr.cs`, `MacLocalizer.Es.cs`, `MacLocalizer.Zh.cs`.
- Update & add tests in `tests/AmericasLauncher.Mac.Tests/`:
  - Update `FoldersAndSidebarTests.cs` for the 4 consolidated Settings groups.
  - Add unit tests for `MacGameSettings` (default labels, `Advanced` filtering, `FramePath` calculation, `ps5-pro` linked variables, F10 conflict detection, RAM-based goal recommendation).
  - Verify `LanguageTests.cs` and `ScreenshotTests.cs` pass with the new layout.

---

## 6. Left to the Builder

- Exact Avalonia styling tokens, border radii, icon geometry paths (`↺`, inspector sidebar icon), and spacing inside `LauncherStyles.axaml`.
- Exact helper class decomposition (e.g., splitting `FramePath` math or F10 conflict checks into pure static helpers in `Mac/` for easy unit testing).
- Whether narrow windows (`< 1080px`) auto-hide the Explanation panel until toggled.
