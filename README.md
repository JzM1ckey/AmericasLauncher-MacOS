# Americas Launcher for macOS

**macOS (Apple Silicon) only** · Windows: use the original [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) · Linux: not supported

A Mac version of [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) by isaac-btw: a launcher
that sets up, updates and starts Xbox Series X|S (GDK) compatibility layers ("runners"). This fork rebuilds its
interface with [Avalonia](https://avaloniaui.net/) so it runs natively on Apple Silicon Macs (M1 and newer).

> **Work in progress.** The interface is done. Installing and launching runners on the Mac is not, yet.
> No runner is playable on a Mac today; see [Mac runners](#mac-runners).

> This project is intended **only for games you legally own**, unpacked on your own computer. Americas Launcher does
> **not** include, download, or distribute games, keys, or console SDK files.

![Americas Launcher for macOS - Launch](docs/images/mac/launch.png)

## Status

| Stage | What | State |
|---|---|---|
| 1 | The full interface on macOS: Home, Launch, Port Status, Runners, Settings | ✅ Done |
| 2 | Installing and starting runners made for the Mac (Wine / CrossOver + D3DMetal) | 🚧 Planned |
| 3 | A `.app` you can download and open | 🚧 Planned |

What already works on the Mac:

- **Port Status:** live progress of the port efforts from [Portwatch VI](https://portwatch-vi.xyz/).
- **Settings:** game folder and executable, three Custom Runner slots (GitHub URLs), launch options per runner
  (environment variables and extra arguments), storage sizes and clean-up. Saved in
  `~/Library/Application Support/AmericasLauncher`.
- **Release notes** of the original launcher on the Home page, and links to every runner's repository.

Buttons that install, build or launch a runner, and launcher self-updates, write
`[!!] Not available on macOS yet.` in the log for now.

This fork leaves out what only makes sense on a Windows PC: the Nvidia - VIctory page, the AMD / Nvidia
graphics card choice, `winget`, Visual Studio Build Tools and the D3D12 Agility SDK.

![Settings](docs/images/mac/settings.png)

## Mac runners

Runners for Apple Silicon exist as separate community projects. They run the Windows runners through
CrossOver Wine, Rosetta 2 and Apple's D3DMetal (Game Porting Toolkit). All of them are **experimental and not
playable yet**. Stage 2 of this fork will install and start them.

| Runner | Based on | Repository |
|---|---|---|
| VIctory-macOS | VIctory | [pragyaangaur/VIctory-macOS](https://github.com/pragyaangaur/VIctory-macOS) |
| ScarlettMac | XCL | [paveledits/ScarlettMac](https://github.com/paveledits/ScarlettMac) |
| XCL Mac | XCL | [utkarshxdev/xcl-mac](https://github.com/utkarshxdev/xcl-mac) |

Runners are third-party projects built from source on your Mac. Review a runner's code before you run it.

## Requirements

- An Apple Silicon Mac (M1 or newer). Intel Macs are not supported.
- [.NET 10 SDK](https://dotnet.microsoft.com/download) to build and run the launcher from source.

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
| `tests/AmericasLauncher.Mac.Tests` | Tests for the Mac app (headless, no network) |
| `release-notes` | Release notes of the original launcher, shown on the Home page |

## Credits

Americas Launcher was created by [isaac-btw](https://github.com/isaac-btw/AmericasLauncher). This fork only adds
the macOS version. Port Status data comes from [Portwatch VI](https://portwatch-vi.xyz/)
([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)).

## License

[GNU GPL v2](LICENSE) (`GPL-2.0-only`), the same as the original project.

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization,
endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is
also not affiliated with the developers of XCL, VIctory, Portwatch VI or the Mac runners listed above — those
projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
