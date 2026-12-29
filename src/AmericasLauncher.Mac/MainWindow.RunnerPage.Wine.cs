// SPDX-License-Identifier: GPL-3.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// The runner page's Wine runtime card (WinMac, and Vodka macOS with CrossArch): Rosetta 2 or WinMac's own native ARM64 Wine (mac.tools with
/// "runtime", tools/macos/setup-arm64.sh). The choice comes before Install, so only the runtime chosen is built.
/// </summary>
public partial class MainWindow
{
    /// <summary>What the runner's other runtime is called: WinMac's Native ARM64, Vodka macOS's CrossArch.</summary>
    private static string RuntimeName(RunnerProfile p) => p.Id == "winmac" ? "Native ARM64" : "CrossArch";

    /// <summary>The runner's native ARM64 runtime (mac.tools with "runtime"), or null when it has none.</summary>
    private MacRunnerTool? WineArm64Tool(RunnerProfile profile) => _catalog.RuntimeTool(profile);

    /// <summary>The runtime chosen in Wine runtime: the ARM64 tool while its launch variable is "1", else null
    /// (the runner's own Rosetta 2 setup). Install, Build and Launch follow it.</summary>
    private MacRunnerTool? ChosenRuntime(RunnerProfile profile) =>
        _catalog.RuntimeTool(profile) is { } tool && LaunchVariable(tool.Runtime) == "1" ? tool : null;

    /// <summary>Wine runtime: shown for a runner with a native ARM64 runtime, installed or not, so the choice comes
    /// before the hour of setup. Install and Build set up the runtime chosen; the other one is never built unasked.</summary>
    private void UpdateWineRuntime(RunnerProfile profile)
    {
        var tool = WineArm64Tool(profile);
        RunnerPageWineCard.IsVisible = tool != null;
        RunnerPageWineBar.Children.Clear();
        if (tool == null) return;
        var arm64 = ChosenRuntime(profile) != null;
        var any = _catalog.IsInstalled(profile);
        var chosenBuilt = _catalog.RuntimeBuilt(profile, ChosenRuntime(profile));
        var otherBuilt = _catalog.RuntimeBuilt(profile, arm64 ? null : tool);
        var busy = _installCts != null;

        RunnerPageWineHint.Text = MacLocalizer.T(
            busy ? "Setting up: the log below shows each step."
            : profile.Id != "winmac" ? !arm64
                ? "Rosetta 2: Vodka macOS runs in CrossOver's Wine, the standard way. CrossArch needs macOS 27 and no CrossOver: choose it before Install, or press Set up to add it."
                : chosenBuilt
                    ? "CrossArch: Vodka macOS runs in MetalSharp's ARM64 Wine with Apple CrossArchitecture. If the game does not start, choose Rosetta 2. Saves are the same for both."
                    : tool.Hint
            : !any ? arm64
                ? "Install sets up native ARM64 only: WinMac's own ARM64 Wine 12, without Rosetta. Experimental; needs macOS 27, about 20 GB free and an hour or more. With Apple's Game Porting Toolkit 4.0 beta 4 .dmg in Downloads it uses Apple CrossArchitecture, else FEX."
                : "Install sets up Rosetta 2 only: WinMac in CrossOver Wine, the tested way. Native ARM64 is experimental; choose it before Install to set up that one instead."
            : !chosenBuilt ? arm64
                ? "Native ARM64 is not set up yet. Set up builds it (macOS 27, about 20 GB free, an hour or more); Rosetta 2 stays as it is."
                : "Rosetta 2 is not set up yet. Set up builds it (about an hour); native ARM64 stays as it is."
            : arm64
                ? "Native ARM64: WinMac runs in its own ARM64 Wine 12, without Rosetta. Experimental; if the game does not start, choose Rosetta 2. Saves are the same for both."
                : otherBuilt
                    ? "Rosetta 2: WinMac runs in CrossOver Wine. Native ARM64 is set up too and can be chosen. Saves are the same for both."
                    : "Rosetta 2: WinMac runs in CrossOver Wine. Native ARM64 is experimental; choose it and press Set up to add it.");
        // Set up: only for a runtime not built yet on an installed runner. Install does it before; Build updates it after.
        RunnerPageWineButton.IsVisible = any && !chosenBuilt && !busy;
        RunnerPageWineButton.Content = MacLocalizer.T("Set up");
        RunnerPageWineButton.IsEnabled = _launchCts == null;
        ToolTip.SetTip(RunnerPageWineButton, arm64 ? MacLocalizer.T(tool.Hint) : null);

        foreach (var (native, label) in new[] { (false, "Rosetta 2"), (true, RuntimeName(profile)) })
        {
            var segment = new RadioButton
            {
                Content = MacLocalizer.T(label), GroupName = "runner-wine-runtime", IsChecked = native == arm64, IsEnabled = !busy,
            };
            segment.Classes.Add("segment");
            if (any && !_catalog.RuntimeBuilt(profile, native ? tool : null))
                ToolTip.SetTip(segment, MacLocalizer.T("Not set up yet: choose it, then press Set up."));
            segment.IsCheckedChanged += (_, _) =>
            {
                if (segment.IsChecked != true || native == (ChosenRuntime(profile) != null)) return;
                if (SetLaunchVariable(tool.Runtime, native ? "1" : null) is { } problem)
                    RunnerPageWineHint.Text = MacLocalizer.T("Not saved: " + problem);
                else
                {
                    UpdateWineRuntime(profile);
                    UpdateRunnerSummary(profile);
                }
            };
            RunnerPageWineBar.Children.Add(segment);
        }
    }

    private void RunnerPageWineInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || _installCts != null) return;
        CurrentOperation = RunInstallAsync(profile, sourceOnly: false, buildOnly: true);
    }

    // ---- The summary under the actions: what is chosen now, one click to its tab --------------------------------

    /// <summary>Chips for Play with and Wine runtime when they sit in the settings tabs: the choice at a glance, and a
    /// click opens the tab it is in.</summary>
    private void UpdateRunnerSummary(RunnerProfile profile)
    {
        RunnerPageSummary.Children.Clear();
        var inTabs = !RunnerPageCardsHost.IsVisible && GameSettingsCard.IsVisible;
        void Chip(string text, string tab)
        {
            var chip = new Button { Content = text, Padding = new Avalonia.Thickness(12, 5), Margin = new Avalonia.Thickness(0, 0, 8, 0), FontSize = 12 };
            chip.Classes.Add("patriot-blue-button");
            ToolTip.SetTip(chip, MacLocalizer.T("Change it in Settings") + ": " + MacLocalizer.T(tab));
            chip.Click += (_, _) =>
            {
                _gameSettingsTab = tab;
                UpdateGameSettings();
                UpdateRunnerSummary(profile);
                GameSettingsCard.BringIntoView();
            };
            RunnerPageSummary.Children.Add(chip);
        }
        if (inTabs && RunnerPagePlayCard.IsVisible
            && MacGameSettings.LaunchVariables(profile).FirstOrDefault(e => e.Key == PlayWithKey) is { } play)
        {
            var current = MacGameSettings.CurrentChoice(play, LaunchVariable);
            var label = PlayWithChoices.FirstOrDefault(c => c.Choice.Equals(current, StringComparison.OrdinalIgnoreCase)).Label ?? "Automatic";
            Chip(MacLocalizer.T("Play with") + ": " + MacLocalizer.T(label), "Controls");
        }
        if (inTabs && RunnerPageWineCard.IsVisible)
            Chip(MacLocalizer.T("Wine runtime") + ": " + MacLocalizer.T(ChosenRuntime(profile) != null ? RuntimeName(profile) : "Rosetta 2"), RunnerCardTab(profile, 1));
        if (LightingButton.IsVisible)
        {
            var lightingChip = new Button
            {
                Content = LightingButton.Content,
                IsEnabled = LightingButton.IsEnabled,
                Padding = new Avalonia.Thickness(12, 5),
                Margin = new Avalonia.Thickness(0, 0, 8, 0),
                FontSize = 12
            };
            lightingChip.Classes.Add("patriot-blue-button");
            ToolTip.SetTip(lightingChip, ToolTip.GetTip(LightingButton));
            lightingChip.Click += (s, e) =>
            {
                Lighting_Click(s, e);
                UpdateRunnerSummary(profile);
            };
            RunnerPageSummary.Children.Add(lightingChip);
        }
        RunnerPageSummary.IsVisible = RunnerPageSummary.Children.Count > 0;
    }
}
