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

## What works

- The whole interface: Home with release notes, Launch, Port Status, Runners, Settings.
- Mac runners (`Data/runners.mac.json`, first VIctory-macOS): prerequisite checks with fix instructions,
  install / update / build through the runner's own `setup.sh` (cancellable), launch and stop through its
  `tools/macos/victory.sh`, recommended settings for Apple Silicon, upscaler choice.
- Port Status from `data/mac-status.json` (repository root) plus each runner's latest GitHub commit; offline it
  uses the copy built into the app.
- Settings are saved in `~/Library/Application Support/AmericasLauncher` (`config.json`, `mac-settings.json`);
  runners are installed in `~/AmericasLauncher/runners`.

Not yet: launcher self-updates (they write `[!!] Not available on macOS yet.`).

Apple Silicon only: there is no Nvidia page and no AMD / Nvidia graphics card choice.
