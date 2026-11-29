# VIctory slot index Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Remove the slow `VICTORY_EVICT_INDEX` from the launcher's VIctory-macOS presets now, and make VIctory's
`SlotIndex` O(1) per slot change upstream, proven by a test and by a benchmark on the user's M1 Pro.

**Architecture:** There are two independent changes. Task 1 is in this repository (presets and the user's Launch
Options). Tasks 2-4 are in a fork of pragyaangaur/VIctory-macOS: a branch off upstream main, built into its own target
folder, reusing the installed runner's Wine and prefix for the benchmark.

**Tech Stack:** C#/.NET 10 + xUnit (launcher); Rust (`victory-gpu`), tests under Wine via `tools/macos/test-wine.sh`.

**Spec:** `docs/superpowers/specs/2026-11-29-victory-evict-index-design.md`

## Global Constraints

- Installed runner (do not modify its checkout): `~/AmericasLauncher/runners/sources/victory-macos` at `8e1c08e`.
- Fork: `JzM1ckey/VIctory-macOS`, cloned to `~/AmericasLauncher/dev/VIctory-macOS`, branch `perf/slot-index-o1` off
  `upstream/main`.
- Rust toolchain: `export PATH=/opt/homebrew/opt/rustup/bin:$PATH`. The build target is `x86_64-pc-windows-gnullvm`.
- Benchmark settings: the launcher's apple-16gb preset, the user's Launch Options, Series S, 60 warm-up + 120 measured
  frames (`scratchpad/bench.sh`).
- Compare frames at matched draws (from the 5-second frame reports), not bench medians: the scene varies between runs.
- Nothing goes to upstream without the user seeing the change; the PR is opened from the user's account.

## Review Focus

- A slot moved to the resource it already holds must leave the index unchanged: no duplicate entry. This is the
  `contains` check today. Test: `moved(i, Some(r), Some(r))` leaves `slots(r) == [i]`.
- A slot moved off a resource that no other slot holds removes the resource's entry, so `holding` does not return
  stale slots. Test: after the last slot leaves `r`, `slots(r)` is empty and `0` entries remain.
- `moved` with `old` naming a resource that never held the slot does nothing to that resource's other slots. Test
  included in Task 2.
- Memory: most resources are held by one slot. The set type must not cost a heap allocation per resource beyond what
  `Vec<u32>` costs today. That is a reviewer check on the chosen type.
- With `VICTORY_EVICT_INDEX` unset, nothing changes: `by` is `None`. The existing tests cover this.

---

### Task 1: Launcher presets without VICTORY_EVICT_INDEX

**Files:**
- Modify: `src/AmericasLauncher.Mac/Data/runners.mac.json` (both `victory-macos` presets)
- Modify: `tests/AmericasLauncher.Mac.Tests/MacMemoryTests.cs` (`Victory_Gets_Tighter_Limits_On_A_16_GB_Mac`)
- Modify (the user's settings, not in git): `~/Library/Application Support/AmericasLauncher/launch-options.json`

- [ ] **Step 1: Failing test.** In the `foreach (var p in new[] { small, big })` loop add
  `Assert.DoesNotContain(p.Env, e => e.Name == "VICTORY_EVICT_INDEX");` with a comment giving the measured cost
  (2,620 → 1,748 ms a frame).
- [ ] **Step 2:** `dotnet test tests/AmericasLauncher.Mac.Tests --settings tests/AmericasLauncher.Mac.Tests/test.runsettings --filter MacMemoryTests` → FAIL.
- [ ] **Step 3:** Remove the `VICTORY_EVICT_INDEX` entries from both presets.
- [ ] **Step 4:** Run the whole suite → all pass.
- [ ] **Step 5:** Quit the launcher, remove `VICTORY_EVICT_INDEX` from the user's `launch-options.json` (back it up
  first), build and install with `scripts/build-mac-app.sh --install`.
- [ ] **Step 6: Commit** `fix(mac): drop VICTORY_EVICT_INDEX from the VIctory-macOS presets` together with the spec
  and this plan. Push only when the user says so.

### Task 2: O(1) SlotIndex in the fork

**Files:**
- Modify: `crates/victory-gpu/src/descriptor/host.rs` (`struct SlotIndex`, `impl SlotIndex`)
- Test: the same file's test module (follow its layout)

**Interfaces:**
- Keeps: `SlotIndex::moved(&mut self, index: u32, old: Option<usize>, new: Option<usize>)` and
  `SlotIndex::slots(&self, resource: usize) -> impl Iterator<Item = &u32>` (or what `holding` uses today, unchanged
  for callers).

- [ ] **Step 1: Set up the fork.** Run `gh repo fork pragyaangaur/VIctory-macOS --clone=false`, clone it to
  `~/AmericasLauncher/dev/VIctory-macOS`, add `upstream`, and create branch `perf/slot-index-o1` off `upstream/main`.
- [ ] **Step 2: Failing test** `slot_index_moves_are_constant_time`:
  - 10,000 slots (`0..10_000`) move onto resource `A`; then every slot moves `A → B` and back to `A`;
  - assert `slots(A)` holds exactly `0..10_000` (as a sorted set) and `slots(B)` is empty;
  - assert the whole loop takes under 50 ms (it takes about a second with `Vec::position`);
  - assert `moved(5, Some(A), Some(A))` leaves `slots(A).count() == 10_000`;
  - assert moving the last slot off `C` removes `C` from the map;
  - assert `moved(7, Some(D), None)`, where D never held 7, leaves D's slots alone.
- [ ] **Step 3:** Run it under Wine:
  `WINE=~/AmericasLauncher/runners/sources/victory-macos/target/wine-cx/bin/wine tools/macos/test-wine.sh -p victory-gpu slot_index`
  → FAIL on the time bound.
- [ ] **Step 4:** Change each resource's slots to a set with O(1) insert and remove. Keep a single-slot resource cheap
  (for example `SmallVec`-like inline storage, or a `Vec` plus a `HashMap<u32, usize>` position map per large
  resource). Document the choice in the doc comment, with the measured cost that motivated it.
- [ ] **Step 5:** Run the new test and the existing `descriptor` tests under Wine → PASS. Then `cargo test --workspace`
  natively → PASS.
- [ ] **Step 6: Commit** `perf(gpu): constant-time slot index moves (VICTORY_EVICT_INDEX)`.

### Task 3: Measure before and after on the M1 Pro

- [ ] **Step 1:** Build the fork:
  `cargo build --release -p victory --target x86_64-pc-windows-gnullvm` (with the gnullvm linker from
  `.cargo/config.toml`). The fork needs its wide-store lists and cache, but those are shared through the prefix.
- [ ] **Step 2:** Run `scratchpad/bench.sh fork-evict-index VICTORY_EVICT_INDEX=1`, pointed at the fork's
  `tools/macos/victory.sh` with `WINE` and `WINEPREFIX` set to the installed runner's.
- [ ] **Step 3:** Compare with run `base` (EVICT_INDEX on, unpatched) and `no-evict-index`, at matched draws. Expect
  "keeping what they view" in single milliseconds and the frame no slower than `no-evict-index`.

### Task 4: PR upstream

- [ ] **Step 1:** Push the branch to the fork. Show the user the diff and the PR text: the cause, the table from
  Task 3, the test, and a note that the M1 Max / M5 Pro measurements of the switch predate scenes with thousands of
  slots per resource.
- [ ] **Step 2:** On the user's yes, run `gh pr create` from the fork to `pragyaangaur/VIctory-macOS:main`.
- [ ] **Step 3:** Add the switch back to the launcher presets only after the PR is merged and the launcher's runner is
  updated past it.
