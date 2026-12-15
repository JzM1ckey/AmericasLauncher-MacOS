// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;
using Avalonia.Interactivity;

namespace AmericasLauncher;

public partial class MainWindow
{
    // A recommendation for new setups only. The OS threshold is conservative, not a launch restriction.
    internal static string SuggestRunner(string chip, long bytes, string system)
    {
        if (MacLighting.ChipGeneration(chip) is not int generation) return "macbox";
        if (bytes >= (24L << 30) && generation >= 3 && Version.TryParse(system, out var version) && version.Major >= 27)
            return "vodka-macos";
        return bytes >= (16L << 30) && bytes <= (18L << 30) ? "winmac-16gb" : "macbox";
    }

    private static readonly Lazy<string> SystemVersion = new(() => MacMemory.SysctlString("kern.osproductversion"));
    private static string HardwareLabel =>
        $"{(string.IsNullOrEmpty(ChipBrand.Value) ? "Mac" : ChipBrand.Value)}   ·   {MacMemory.PhysicalBytes >> 30} GB   ·   macOS {(SystemVersion.Value.Length > 0 ? SystemVersion.Value : "unknown")}";
    private void UpdateHardwareCard()
    {
        var suggested = QuickPlayChoices().FirstOrDefault();
        HomeMac.Text = HardwareLabel;
        HomeSuggestion.Text = suggested?.Id switch
        {
            "vodka-macos" => "Recommended: Vodka macOS   ·   Start with Series S, 1080p output and a 30 FPS cap.",
            "winmac-16gb" => "Recommended: WinMac 16 GB   ·   Start with Series S and a lower texture budget.",
            _ => "Suggested starting point: MacBox GDK   ·   Check runner requirements before setup."
        };
        var vodka = VisibleRunners.FirstOrDefault(p => p.Id == "vodka-macos");
        var installed = vodka != null && _catalog.IsInstalled(vodka);
        HomeVodka.IsVisible = vodka != null;
        HomeVodka.Content = installed ? "Vodka macOS  ›" : "Set up Vodka macOS";
        HomeMultiplayer.Text = installed ? "Multiplayer available under More on the runner page."
            : "SixM and VI:MP appear under More after installing Vodka macOS. Clients are separate.";
    }

    private void HomeVodka_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchCts != null || _installCts != null) return;
        var runner = VisibleRunners.FirstOrDefault(p => p.Id == "vodka-macos");
        if (runner == null) return;
        RebuildRunnerNav();
        if (_catalog.IsInstalled(runner)) ShowPage("RunnerView:" + runner.Id);
        else
        {
            ShowPage("LaunchView");
            RunnerBox.SelectedItem = runner;
            RunnerBox.ScrollIntoView(runner);
        }
    }
}
