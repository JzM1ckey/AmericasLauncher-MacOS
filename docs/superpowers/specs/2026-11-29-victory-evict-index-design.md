# VIctory-macOS: the slot index that slowed every frame

## Why

The goal is a faster game on the user's MacBook Pro (M1 Pro, 16 GB), through changes that go upstream to
pragyaangaur/VIctory-macOS. The user first asked for 15 fps; the agreed target is about 2.5 fps (~400 ms a frame). At
~3,000 draws, the GPU alone takes ~230 ms a frame, so 15 fps cannot be reached by runner work.

The first measurement found where preparation time goes. The "heap views synced" phase took ~300-590 ms a frame. Most
of it was its "keeping what they view" step (`HostHeap::keep_batch`), at 170-380 ms. That step is slow only with
`VICTORY_EVICT_INDEX=1`, which Americas Launcher put in its recommended settings for 16 GB Macs.

Same Mac, same save, Series S, apple-16gb preset, VIctory-macOS `8e1c08e`; per-5-second frame reports at 1,000+ draws:

| | `VICTORY_EVICT_INDEX=1` | without it |
| --- | --- | --- |
| frame (avg, ~2,550-2,620 draws) | 2,620 ms | 1,748 ms |
| heap views synced | 588 ms | 138 ms |
| of it, keeping what they view | 377 ms | 3 ms |

## Cause

With the switch, each views heap keeps `SlotIndex`, a `HashMap<usize, Vec<u32>>` from a held resource to the slots
holding it (`crates/victory-gpu/src/descriptor/host.rs`). `SlotIndex::moved` finds the slot with `Vec::position` and
checks it with `Vec::contains`: linear in the number of slots holding that resource. The code assumes "most are held by
one or a few". In this scene some resources (for example the 182.5 MB shadow arena buffer) are held by thousands of
slots, and ~11,000 slots change a frame, so the index costs hundreds of milliseconds a frame.

## Approaches

1. **Make the index O(1) per change (picked).** Keep each resource's slots so that adding and removing a slot is
   constant time. `VICTORY_EVICT_INDEX` then keeps its eviction saving without this cost.
2. Tell upstream to stop recommending the switch. This is simpler, but the cost stays for anyone who turns it on.
3. Leave resources held by more than N slots out of the index. That hides the problem and needs a fallback scan for
   them.

## Design

**Launcher (Americas Launcher for macOS):**
- Remove `VICTORY_EVICT_INDEX` from both VIctory-macOS presets (`apple`, `apple-16gb`).
- Remove it from the user's own Launch Options.
- Keep a test that the presets do not set it.
- Release it with the next build.

**Runner (fork JzM1ckey/VIctory-macOS, a branch off upstream main, then a PR):**
- In `SlotIndex`, keep a resource's slots in a set with O(1) insert and remove. `holding` and `slots` still return them
  (order does not matter: `holding` is "unsorted").
- Unit test: a resource held by 10,000 slots. Moving every slot off it and back stays fast, and the index stays
  correct, both for `holding` and for the slots of other resources.
- The existing descriptor tests still pass. The macOS workspace builds natively (`cargo test -p victory-gpu`, where it
  runs on the host).
- Measure with the launcher's settings on the user's Mac: the same benchmark with `VICTORY_EVICT_INDEX=1`, before and
  after the change, comparing "keeping what they view" and frame time at matched draws.
- The PR describes the cause, the numbers and the test. It is opened from the user's account after they see the change.

**Not in scope:** the "refreshes" phase (~300 ms), GPU time, and the crash in #247. Those come next.

## Left to the builder

- Which set type to use (`HashSet<u32>`, or a `Vec` with a slot-to-position map), as long as moves are O(1) and memory
  stays modest for the common one-slot case.
- Where the test lives, following the file's existing test layout.
