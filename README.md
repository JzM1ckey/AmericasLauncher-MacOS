# Americas Launcher for macOS

[![Donate with PayPal](https://img.shields.io/badge/Donate-PayPal-00457C?style=for-the-badge&logo=paypal&logoColor=white)](https://www.paypal.com/donate/?hosted_button_id=4EY3D7LH6EV3A)

**macOS (Apple Silicon) only** · Windows: use the original [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) · Linux: not supported

A Mac version of [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) by isaac-btw: a launcher
that sets up, updates and starts Xbox Series X|S (GDK) compatibility layers ("runners"). This fork rebuilds its
interface with [Avalonia](https://avaloniaui.net/) so it runs natively on Apple Silicon Macs (M1 and newer).

> **Work in progress.** The launcher installs and starts VIctory-macOS, but no runner is playable on a Mac
> yet; see [Mac runners](#mac-runners).

> This project is intended **only for games you legally own**, unpacked on your own computer. Americas Launcher does
> **not** include, download, or distribute games, keys, or console SDK files.

![Americas Launcher for macOS - Launch](docs/images/mac/launch.png)

## Status

| Stage | What | State |
|---|---|---|
| 1 | The full interface on macOS: Home, Launch, Port Status, Runners, Settings | ✅ Done |
| 2 | Installing, updating, starting and stopping Mac runners (VIctory-macOS) through their own scripts | ✅ Done |
| 2 | Port Status for Mac runners | ✅ Done |
| 3 | A `.app` you can download ([Releases](https://github.com/JzM1ckey/AmericasLauncher-MacOS/releases)) | ✅ Preview |
| 4 | More Mac runners (ScarlettMac, XCL Mac), notarized app | 🚧 Planned |

What works on the Mac:

- **Install / Update** a Mac runner: the launcher first checks your Mac (Apple Silicon, macOS 15+, Rosetta 2,
  Xcode command line tools, Homebrew, Apple's Game Porting Toolkit `.dmg` in Downloads, 15 GB free) and tells you
  exactly what to install. Then it downloads the runner with git and runs its own setup, with the output in the
  launcher's log. The first setup builds Wine and takes about an hour; it can be cancelled and resumed.
- **Launch / Stop Game:** starts the runner with your game folder and executable, Xbox Series S (the default,
  which uses less memory) or X, the runner's recommended settings for Apple Silicon and your own Launch Options.
  The recommended settings follow your Mac's memory: for VIctory-macOS a 16 or 18 GB Mac gets tighter texture
  limits (on a 16 GB M1 Pro about 17 minutes in the world at 0.4-0.6 fps with swap steady at about 4 GB), and
  24 GB or more an 8 GB cap, both with the runner's speed switches. While the game runs, the status shows its frame
  rate, the shaders still compiling and the Mac's free memory and swap, turning amber and then red before the
  game would slow to a crawl. Stop also shuts down the runner's Wine.
- **Benchmark** (VIctory runners): the runner's own benchmark mode in one click. The game passes its menus by
  itself, the character stands still, 120 world frames are measured after 60 warm-up frames, and the launcher
  shows the median frame time, p95, 1% low, draws and peak memory. Each result is saved with the settings it was
  made with in `~/Library/Application Support/AmericasLauncher/bench`, ready to compare or send to the runner's
  developers. A 16 GB M1 Pro measured 1.6 s a frame (0.62 fps) at about 1,800 draws.
- **Game controllers:** Xbox pads work as they are. DualSense and DualShock 4 pads are set up to reach the game as
  Xbox pads (Wine's `DisableHidraw`), which the launcher does in the runner's Wine prefix before a launch.
- **Upscaler** per runner in Runner Settings: the game's own, AMD FSR (pick the folder with
  `amd_fidelityfx_upscaler_dx12.dll` in Settings), or Off. MetalFX is not offered yet: no Mac runner supports it.
- **Port Status:** progress of the Apple Silicon runners from [`data/mac-status.json`](data/mac-status.json)
  (kept by hand from the runners' tester reports) plus each runner's latest commit from GitHub. Portwatch VI
  tracks only Windows runners, so it is not used on the Mac.
- **Settings:** game folder and executable, Custom Runner 1–3 (forks of Mac runners), launch options, storage.
  Runners are installed in `~/AmericasLauncher/runners` (a path without spaces, which Wine needs); settings in
  `~/Library/Application Support/AmericasLauncher`.

Launcher self-updates are not available on the Mac yet.

This fork leaves out what only makes sense on a Windows PC: the Windows runners, the Nvidia - VIctory page, the
AMD / Nvidia graphics card choice, `winget`, Visual Studio Build Tools and the D3D12 Agility SDK.

![Settings](docs/images/mac/settings.png)

## Mac runners

Runners for Apple Silicon are separate community projects. Most run the console build through CrossOver Wine,
Rosetta 2 and Apple's D3DMetal (Game Porting Toolkit). All of them are **experimental and not playable yet**.

| Runner | Based on | In the launcher | Repository |
|---|---|---|---|
| VIctory-macOS | VIctory | ✅ Install, update, launch | [pragyaangaur/VIctory-macOS](https://github.com/pragyaangaur/VIctory-macOS) |
| Native VIctory for macOS | VIctory, without Wine | Port Status only (public code frozen since 28 November) | [LakshanSivakumar/Native-Victory-macOS](https://github.com/LakshanSivakumar/Native-Victory-macOS) |
| ScarlettMac | XCL | Planned (needs a hand-made CrossOver bottle) | [paveledits/ScarlettMac](https://github.com/paveledits/ScarlettMac) |
| XCL Mac | XCL | Planned | [utkarshxdev/xcl-mac](https://github.com/utkarshxdev/xcl-mac) |

Before installing VIctory-macOS, download Apple's **Game Porting Toolkit** yourself: sign in at
[developer.apple.com](https://developer.apple.com/download/all/?q=game%20porting%20toolkit) (a free Apple account
works), download the newest Game Porting Toolkit `.dmg` (4.0 beta 3 or newer) and leave it unopened in Downloads,
or keep it anywhere and choose it in Settings > Custom Directories > Game Porting Toolkit. Once the runner is set
up, the `.dmg` is no longer needed. Apple does not allow it to be shared, so it cannot come with the launcher.

Runners are third-party projects built from source on your Mac. Review a runner's code before you run it.

## Download

Get the latest **`AmericasLauncher-macOS-<version>-arm64.zip`** from
[Releases](https://github.com/JzM1ckey/AmericasLauncher-MacOS/releases), open it and drag **Americas Launcher**
into **Applications**. .NET is included.

The app is not notarized by Apple, so the first time **right-click it → Open → Open**. If macOS says the app
"is damaged", run this once in Terminal and open it again:

```bash
xattr -dr com.apple.quarantine "/Applications/Americas Launcher.app"
```

## Requirements

- An Apple Silicon Mac (M1 or newer). Intel Macs are not supported.
- [.NET 10 SDK](https://dotnet.microsoft.com/download) only to build and run the launcher from source (the download includes .NET).

## Build and run

```bash
git clone https://github.com/JzM1ckey/AmericasLauncher-MacOS.git
cd AmericasLauncher-MacOS
dotnet run --project src/AmericasLauncher.Mac
```

Run the tests:

```bash
dotnet test tests/AmericasLauncher.Mac.Tests
```

More in [src/AmericasLauncher.Mac/README.md](src/AmericasLauncher.Mac/README.md).

## How the code is organized

| Folder | What |
|---|---|
| `src/AmericasLauncher.Mac` | The macOS app (Avalonia): windows, pages, styles |
| `src/AmericasLauncher` | The original Windows app (WPF). Its `Services/` and `Models/` are shared with the Mac app; the folder is kept unchanged so updates from the original project merge cleanly |
| `src/AmericasLauncher.Mac/Mac` | Mac runner support: runner list, Mac checks, installer, launcher, Port Status data |
| `data/mac-status.json` | Progress of the Mac runners shown in Port Status |
| `tests/AmericasLauncher.Mac.Tests` | Tests for the Mac app (headless, no network; a fake runner stands in for the real one) |
| `release-notes` | Release notes of the original launcher, shown on the Home page |

## Credits

Americas Launcher was created by [isaac-btw](https://github.com/isaac-btw/AmericasLauncher). This fork only adds
the macOS version. Mac runner progress comes from the runners' own READMEs and tester reports.

## Support development

The launcher is free and will stay free. If it helps you, you can support the Mac version's development:

[![Donate with PayPal](https://img.shields.io/badge/Donate-PayPal-00457C?style=for-the-badge&logo=paypal&logoColor=white)](https://www.paypal.com/donate/?hosted_button_id=4EY3D7LH6EV3A)

## License

[GNU GPL v2](LICENSE) (`GPL-2.0-only`), the same as the original project.

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization,
endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is
also not affiliated with the developers of XCL, VIctory, Portwatch VI or the Mac runners listed above — those
projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
