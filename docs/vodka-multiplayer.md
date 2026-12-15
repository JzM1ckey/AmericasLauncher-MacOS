# Optional multiplayer for Vodka macOS

This experimental integration targets the standard macdev layout of [vodka-macos at 77f9e80](https://github.com/mathiash98/vodka-macos/tree/77f9e80a8cd4c0686725ae6a3ef6430cb129be2e). Set up Vodka macOS and confirm normal Play works first. Use a clean build without a mods folder beside vodka.exe. Clear any conflicting custom mod or runner overrides.

On the runner page, open **More** and choose **Play with SixM…** or **Play with VI:MP…**. Select a dedicated flat folder for that client.

| Client | Required modules | Server selection |
| --- | --- | --- |
| [SixM](https://github.com/traidy2222/sixm) | sixm.dll and sixm_host.dll | Use the in-game browser if available |
| [VI:MP](https://github.com/VI-MP/VI-MP) | ViceHook.dll and vimp.asi | Put one trusted numeric IPv4 endpoint and port in server.txt, e.g. 192.0.2.1:7777 (documentation only). Check that any client INI agrees. |

Add a file named after each module plus .sha256, e.g. sixm.dll.sha256. It should contain the independently verified SHA-256 digest in hexadecimal. No other DLLs, ASIs, subdirectories or links are accepted. A local checksum can detect a change but cannot establish who published a module. Only use authorized files and servers. Check client version, privacy settings and auto-update behavior before connecting.

The confirmation applies to one launch. The runner receives per-client data and cache paths under the user application data directory in AmericasLauncher/Multiplayer. Wine, launcher settings and the runner are shared. Third-party modules execute with user permissions and may update themselves, contact servers or write additional files. The launcher requests voice and log uploads off for VI:MP. Client behavior depends on its version. No client downloads, server discovery, automatic updates or account handling are added by this feature.

Normal Play and Benchmark keep their existing options. A process start alone cannot establish that the client loaded or joined. Check the game log for module results and confirm connectivity in game.
