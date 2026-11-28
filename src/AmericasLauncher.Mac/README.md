# Americas Launcher for macOS (Apple Silicon)

The macOS build of Americas Launcher, written with [Avalonia](https://avaloniaui.net/). It shares
`Services/` and `Models/` with the Windows (WPF) project in `../AmericasLauncher`, which is left unchanged.

## Run it

Needs an Apple Silicon Mac and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/AmericasLauncher.Mac
```

Tests (they never touch your real launcher data or the internet):

```bash
dotnet test tests/AmericasLauncher.Mac.Tests
```

Render every page to PNG files for a visual check:

```bash
dotnet test tests/AmericasLauncher.Mac.Tests -e SCREENSHOT_DIR=/tmp/al-shots
```

## What works (stage 1)

- The whole interface: Home with release notes, Launch, Port Status, Runners, Settings.
- Settings are saved in `~/Library/Application Support/AmericasLauncher`.
- Port Status loads live data from Portwatch VI.
- Game folder / executable pickers, Custom Runner URLs, launch options, storage sizes, opening links.

Not yet: installing, building and launching runners, and launcher updates. Those buttons write
`[!!] Not available on macOS yet.` Stage 2 adds runners made for the Mac.

Apple Silicon only: there is no Nvidia page and no AMD / Nvidia graphics card choice.
