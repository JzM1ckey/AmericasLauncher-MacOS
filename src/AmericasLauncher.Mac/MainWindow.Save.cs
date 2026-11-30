// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Save page (v1.9.11/v1.9.12 on the Mac): shows a VIctory runner's save folder and opens it in Finder.
/// Nothing is changed.</summary>
public partial class MainWindow
{
    private string? _savesFolder;

    /// <summary>The runner whose saves are shown: the Quick Play runner, else the one selected on Launch, else the
    /// first installed one, as long as it runs in a Wine prefix (VIctory based).</summary>
    private RunnerProfile? SaveRunner()
    {
        bool Fits(RunnerProfile? p) => p != null && _catalog.IsInstalled(p) && _catalog.Extras(p).WinePrefix is { Length: > 0 };
        if (Fits(OneClickProfile)) return OneClickProfile;
        if (Fits(Selected)) return Selected;
        return _launchProfiles.FirstOrDefault(Fits);
    }

    private void RefreshSavePage()
    {
        var p = SaveRunner();
        _savesFolder = null;
        string home;
        if (p == null)
        {
            SaveRunnerText.Text = "Runner: none installed yet.";
            home = Path.Combine("<runner>", "target", "wineprefix-play", "drive_c", "users", "crossover", "AppData", "Local", "victory");
        }
        else
        {
            SaveRunnerText.Text = $"Runner: {p.Name}";
            home = MacVictoryFolders.VictoryHome(Path.Combine(RunnerService.SourceDir(p), _catalog.Extras(p).WinePrefix));
            _savesFolder = MacVictoryFolders.FindSaves(home);
        }
        SaveOpenButton.IsEnabled = _savesFolder != null;
        SavePathBox.Text = _savesFolder ?? Path.Combine(home, "data", "<TITLE_ID>", "saves");
        SaveInfoText.IsVisible = _savesFolder == null;
        SaveInfoText.Text = p == null
            ? "No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically."
            : "No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically.";
    }

    private void SaveRefresh_Click(object? sender, RoutedEventArgs e) => RefreshSavePage();

    private void SaveOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_savesFolder == null || !Directory.Exists(_savesFolder)) return;
        try { Process.Start(new ProcessStartInfo("/usr/bin/open") { ArgumentList = { _savesFolder }, UseShellExecute = false }); }
        catch (Exception ex) { SaveInfoText.Text = "Could not open the folder: " + ex.Message; SaveInfoText.IsVisible = true; }
    }
}
