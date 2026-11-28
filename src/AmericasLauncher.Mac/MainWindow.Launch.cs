// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Text;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Launch page: runner cards, runner settings, the action bar and the log.</summary>
public partial class MainWindow
{
    /// <summary>The runner cards: the Mac runners from runners.mac.json.</summary>
    public IReadOnlyList<RunnerProfile> VisibleRunners => _launchProfiles;

    /// <summary>Card key for recommended settings. Apple Silicon only, so always "apple";
    /// RunnerProfile.PresetFor falls back to the "both" preset when a runner has no "apple" one.</summary>
    public string GpuKey => "apple";

    /// <summary>The runner whose launch options a card's gear asked for; shown when the editor next loads.</summary>
    private RunnerProfile? _launchOptionsTarget;

    private RunnerProfile? Selected => RunnerBox.SelectedItem as RunnerProfile;

    /// <summary>The three Custom Runners (Settings has one section for each).</summary>
    private static readonly string[] CustomIds = { "custom", "custom2", "custom3" };

    private static bool IsCustomId(string? id) =>
        CustomIds.Any(c => string.Equals(c, id, StringComparison.OrdinalIgnoreCase));

    private string CustomUrl(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => _config.CustomRunner2GitUrl,
        "custom3" => _config.CustomRunner3GitUrl,
        _ => _config.CustomRunnerGitUrl
    };

    /// <summary>The folder runners are installed in: the one picked in Settings, else the Mac default.</summary>
    private static string RunnersRoot(string configured) =>
        string.IsNullOrWhiteSpace(configured) ? MacPaths.DefaultRunnersRoot : configured;

    private bool IsMissingCustomUrl(RunnerProfile? profile) =>
        profile != null && IsCustomId(profile.Id) && string.IsNullOrWhiteSpace(CustomUrl(profile.Id));

    /// <summary>Fills the runner cards and selects the saved runner (the first card if it is gone or hidden).</summary>
    private void InitLaunchPage()
    {
        foreach (var id in CustomIds)
        {
            var customProfile = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
            var url = CustomUrl(id);
            if (customProfile != null && !string.IsNullOrWhiteSpace(url))
                customProfile.GitUrl = url;
        }

        RunnerBox.ItemsSource = _launchProfiles;
        RunnerService.CustomRunnersRoot = RunnersRoot(_config.CustomRunnersDir);
        RunnerService.CustomCacheRoot = _config.CustomCacheDir;
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == _config.SelectedRunnerId) ?? _launchProfiles.FirstOrDefault();

        foreach (var p in _launchProfiles)
            p.HealthState = _catalog.IsInstalled(p) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;

        UpdateMissingPathsBanner();
        UpdateConsoleState();
        UpdateUpscalerState();
        UpdateRunnerLegendAndButtons(Selected);
        RefreshVersion();
        EnsureLogTimer();

        // Attached after the initial selection so it does not fire during setup.
        RunnerBox.SelectionChanged += (_, _) =>
        {
            if (Selected is { } profile)
            {
                _config.SelectedRunnerId = profile.Id;
                _configService.Save(_config);
            }
            UpdateConsoleState();
            UpdateUpscalerState();
            UpdateRunnerLegendAndButtons(Selected);
            RefreshVersion();
        };
    }

    // ---- Log -------------------------------------------------------------------------------------------------
    // Safe to call from any thread. Messages are queued and written to the box in batches on a timer, so a
    // chatty process can never block on the UI thread, and the box stays small enough to remain fast.
    private readonly ConcurrentQueue<string> _logQueue = new();
    private DispatcherTimer? _logTimer;
    private const int MaxLogChars = 200_000;

    internal void Log(string msg)
    {
        _logQueue.Enqueue(msg);
        if (_logTimer == null) Dispatcher.UIThread.Post(EnsureLogTimer);
    }

    private void EnsureLogTimer()
    {
        if (_logTimer != null) return;
        _logTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _logTimer.Tick += (_, _) => FlushLog();
        _logTimer.Start();
    }

    internal void FlushLog()
    {
        if (_logQueue.IsEmpty) return;
        var sb = new StringBuilder(LogBox.Text ?? "");
        var n = 0;
        while (n < 2000 && _logQueue.TryDequeue(out var line)) { sb.AppendLine(line); n++; }
        var text = sb.ToString();
        if (text.Length > MaxLogChars)
        {
            var cut = text.IndexOf('\n', text.Length - MaxLogChars / 2);
            text = cut >= 0 ? text[(cut + 1)..] : text[^(MaxLogChars / 2)..];
        }
        LogBox.Text = text;
        LogBox.CaretIndex = text.Length;   // keeps the newest line in view
    }

    // ---- State -----------------------------------------------------------------------------------------------

    private void SetStatus(string text, IBrush color)
    {
        StatusText.Text = text;
        StatusText.Foreground = color;
    }

    private void UpdateMissingPathsBanner()
    {
        var missing = string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe);
        MissingPathsBanner.IsVisible = missing;
    }

    private string SelectedConsoleMode
    {
        get
        {
            if (Selected == null) return "x";
            if (_config.ConsoleMode.TryGetValue(Selected.Id, out var m) && (m == "x" || m == "s" || m == "off"))
                return m;
            if (_config.SeriesS.TryGetValue(Selected.Id, out var s) && s)
                return "s";
            return "x";
        }
    }

    private void UpdateConsoleState()
    {
        var supported = Selected is { SupportsConsole: true };
        ConsoleButton.IsEnabled = supported;
        ConsoleButton.Content = !supported ? "Console: N/A" : SelectedConsoleMode switch
        {
            "s" => "Xbox Series S",
            "off" => "Console: OFF",
            _ => "Xbox Series X"
        };
        ToolTip.SetTip(ConsoleButton, supported
            ? "Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner."
            : "This runner has no console selection.");
    }

    // ---- Upscaler (Mac settings) -------------------------------------------------------------------------------
    private readonly MacSettings _macSettings = MacSettings.Load();

    private string SelectedUpscaler => Selected is { } p ? _macSettings.UpscalerFor(p, _catalog.Extras(p)) : "off";

    private void UpdateUpscalerState()
    {
        var supported = Selected is { } p && _catalog.Extras(p).Upscalers.Count > 0;
        UpscalerButton.IsEnabled = supported;
        UpscalerButton.Content = supported ? MacSettings.Label(SelectedUpscaler) : "Upscaler: N/A";
        ToolTip.SetTip(UpscalerButton, supported
            ? "Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet."
            : "This runner has no upscaler choice.");
    }

    private void Upscaler_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        var choices = _catalog.Extras(profile).Upscalers.Append("off").ToList();
        if (choices.Count < 2) return;
        var next = choices[(choices.IndexOf(SelectedUpscaler) + 1) % choices.Count];
        _macSettings.Upscaler[profile.Id] = next;
        _macSettings.Save();
        UpdateUpscalerState();
        if (next == "fsr" && string.IsNullOrWhiteSpace(_macSettings.FidelityFxDir))
            Log("[!] FSR needs the folder with amd_fidelityfx_upscaler_dx12.dll (Settings > Custom Directories).");
    }

    private void Console_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { SupportsConsole: true } profile) return;
        _config.ConsoleMode[profile.Id] = SelectedConsoleMode switch
        {
            "x" => "s",
            "s" => "off",
            _ => "x"
        };
        _configService.Save(_config);
        UpdateConsoleState();
    }

    /// <summary>The short revision this runner was last built from, or null if the launcher does not know.</summary>
    private string? BuiltVersion(RunnerProfile profile) =>
        _config.InstalledVersions.TryGetValue(profile.Id, out var v) && !string.IsNullOrWhiteSpace(v) ? v : null;

    /// <summary>Shows whether the selected runner is installed. On the Mac nothing is checked upstream
    /// (no git calls) until Mac runners exist.</summary>
    private void RefreshVersion()
    {
        if (Selected is not { } profile)
        {
            VersionText.Text = "Emulator version: -";
            SetStatus("", Brushes.Gray);
            return;
        }

        if (_catalog.IsInstalled(profile))
        {
            VersionText.Text = "Emulator version: " + (BuiltVersion(profile) ?? "unknown");
            SetStatus("Installed", Brushes.LimeGreen);
        }
        else
        {
            VersionText.Text = "Emulator version: not installed";
            SetStatus("Not installed", Brushes.LightSlateGray);
        }
    }

    private void UpdateRunnerLegendAndButtons(RunnerProfile? profile)
    {
        if (profile == null)
        {
            RunnerColorLegendText.Text = "Please select a runner";
            UpdateSourceButton.IsEnabled = false;
            InstallButton.IsEnabled = false;
            return;
        }

        var review = _config.ReviewBeforeBuild;
        RunnerColorLegendText.Text = profile.HealthState switch
        {
            RunnerHealthState.UpToDate => "Green: Runner is installed and up to date.",
            RunnerHealthState.Broken => "Red: Runner repository was deleted or is no longer working.",
            RunnerHealthState.UpdateAvailable => review
                ? "Yellow: New source upstream (Update Source), or downloaded but not built yet (Build)."
                : "Yellow: Runner is installed, but an update is available.",
            _ => review ? "Black: Runner is not built yet." : "Black: Runner is not installed yet."
        };

        var missingCustom = IsMissingCustomUrl(profile);
        var enabled = profile.HealthState != RunnerHealthState.Broken && !Progress.IsIndeterminate && !missingCustom;
        UpdateSourceButton.IsEnabled = enabled;
        InstallButton.IsEnabled = enabled;
        LaunchButton.IsEnabled = !Progress.IsIndeterminate && !missingCustom;
    }

    // ---- Actions (Windows-only for now) -----------------------------------------------------------------------

    private void UpdateSource_Click(object? sender, RoutedEventArgs e)
    {
        if (MacPlatform.Block(Log)) return;
    }

    private void Install_Click(object? sender, RoutedEventArgs e)
    {
        if (MacPlatform.Block(Log)) return;
    }

    private void Launch_Click(object? sender, RoutedEventArgs e)
    {
        if (MacPlatform.Block(Log)) return;
    }

    /// <summary>A card's gear: opens Settings at that runner's launch options (or at Custom Runners).</summary>
    private void OpenRunnerSettings_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is not RunnerProfile profile) return;
        e.Handled = true;   // the click must not also select the card

        if (IsCustomId(profile.Id))
        {
            ShowPage("SettingsView");
            Dispatcher.UIThread.Post(() => CustomRunnerCard.BringIntoView(), DispatcherPriority.Loaded);
            return;
        }

        if (!_catalog.IsInstalled(profile))
        {
            Log($"{profile.Name} is not installed yet. Install it to give it launch options.");
            return;
        }

        FlushLaunchOptionsSave();
        _launchOptionsTarget = profile;   // the editor switches to it when it next loads
        if (SettingsNavButton.IsChecked == true) LoadLaunchOptionsEditor();
        else ShowPage("SettingsView");   // Nav_Checked loads the editor
        Dispatcher.UIThread.Post(() => LaunchOptionsCard.BringIntoView(), DispatcherPriority.Loaded);
    }

    // ---- Log input (typing to the running game) ---------------------------------------------------------------
    // Set while a running game reads typed input; nothing runs on the Mac yet (stage 2).
    private Action<string>? _sendLogInput = null;

    private void LogInputBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            SendCurrentLogInput();
        }
    }

    private void LogInputSend_Click(object? sender, RoutedEventArgs e) => SendCurrentLogInput();

    private void SendCurrentLogInput()
    {
        var text = LogInputBox.Text ?? "";
        LogInputBox.Text = "";
        Log($"> {text}");
        if (_sendLogInput != null) _sendLogInput(text);
        else Log("(Nothing is running that can receive this.)");
    }
}
