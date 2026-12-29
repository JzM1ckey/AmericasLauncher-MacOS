// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Settings and Runners pages.</summary>
public partial class MainWindow
{
    // ---- Pickers --------------------------------------------------------------------------------------------
    // Seams for tests: each returns the chosen path, or null when the picker was cancelled.

    /// <summary>Shows a folder picker with the given title.</summary>
    internal Func<string, Task<string?>> PickFolderPath { get; set; } = null!;   // set in InitSettingsPage

    /// <summary>Shows a file picker with the given title, starting in the given folder (or null).</summary>
    internal Func<string, string?, Task<string?>> PickFilePath { get; set; } = null!;   // set in InitSettingsPage

    private async Task<string?> ShowFolderPickerAsync(string title)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = title });
        return folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
    }

    private async Task<string?> ShowFilePickerAsync(string title, string? startFolder)
    {
        var options = new FilePickerOpenOptions { Title = title, AllowMultiple = false };
        if (startFolder != null)
            options.SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(new Uri(startFolder));
        var files = await StorageProvider.OpenFilePickerAsync(options);
        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }

    private void InitSettingsPage()
    {
        PickFolderPath = ShowFolderPickerAsync;
        PickFilePath = ShowFilePickerAsync;

        RunnersDirectoryList.ItemsSource = _launchProfiles;
        foreach (var id in CustomIds)
        {
            var (box, _) = CustomUi(id);
            box.Text = CustomUrl(id);
        }

        GameFolderBox.Text = _config.GameFolder;
        GameExeBox.Text = _config.GameExe;
        LauncherUpdateStatusText.Text = $"Current version: v{LauncherUpdateService.CurrentVersionString}";
        _loadingSettings = true;
        UseRecommendedToggle.IsChecked = _config.UseRecommended;
        ReviewBeforeBuildToggle.IsChecked = _config.ReviewBeforeBuild;
        ShowPreLaunchTipsToggle.IsChecked = _config.ShowPreLaunchTips;
        _loadingSettings = false;
        ApplyReviewBeforeBuild();
        UpdateCustomDirBoxes();
        UpdateFidelityFxDirBox();
        UpdateToolkitDmgBox();
        UpdateRecommendedText();

        LaunchEnvRows.ItemsSource = _envRows;
        if (_launchStore.LoadProblem != null) Log("[!] " + _launchStore.LoadProblem);
        RunnerBox.SelectionChanged += (_, _) => { UpdateRecommendedText(); UpdateGameSettings(); };
        UpdateGameSettings();
        InitRunnerPages();
        Closing += (_, _) => FlushLaunchOptionsSave();   // a launch-options edit made just before closing is saved
    }

    private bool _loadingSettings;

    // ---- Game folder / executable ---------------------------------------------------------------------------

    internal void SetGameFolder(string path)
    {
        GameFolderBox.Text = _config.GameFolder = path;
        _configService.Save(_config);
        UpdateMissingPathsBanner();
    }

    internal void SetGameExe(string path)
    {
        GameExeBox.Text = _config.GameExe = path;
        // Convenience: if no folder was chosen yet, use the exe's folder.
        if (string.IsNullOrWhiteSpace(_config.GameFolder))
            GameFolderBox.Text = _config.GameFolder = Path.GetDirectoryName(path) ?? "";
        _configService.Save(_config);
        UpdateMissingPathsBanner();
    }

    internal async Task PickGameFolderAsync()
    {
        if (await PickFolderPath("Select the game folder") is { } folder)
            SetGameFolder(folder);
    }

    internal async Task PickGameExeAsync()
    {
        var start = !string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder) ? _config.GameFolder : null;
        // No *.exe filter: a Mac has no .exe file type, and the game's executable is picked like any file.
        if (await PickFilePath("Select the game exe (Game.exe)", start) is { } file)
            SetGameExe(file);
    }

    private async void BrowseFolder_Click(object? sender, RoutedEventArgs e) => await PickGameFolderAsync();

    private async void BrowseExe_Click(object? sender, RoutedEventArgs e) => await PickGameExeAsync();

    // ---- Recommended settings ---------------------------------------------------------------------------------

    private void UseRecommended_Changed(object? sender, RoutedEventArgs e)
    {
        if (_loadingSettings) return;
        _config.UseRecommended = UseRecommendedToggle.IsChecked == true;
        _configService.Save(_config);
    }

    /// <summary>What the selected runner's project recommends for Apple Silicon, and what each setting does.</summary>
    private void UpdateRecommendedText()
    {
        if (Selected is not { } profile)
        {
            RecommendedTitleText.Text = "";
            RecommendedBodyText.Text = "";
            return;
        }

        var memoryKey = _macSettings.MemoryKeyFor(profile, MacMemory.PhysicalBytes);
        var byMemory = profile.Recommended.ContainsKey(memoryKey);
        RecommendedTitleText.Text = byMemory
            ? $"{profile.Name} — Apple Silicon, {MacMemory.ProfileLabel(memoryKey)}"
            : $"{profile.Name} — Apple Silicon";
        var preset = MacMemory.PresetFor(profile, memoryKey);
        if (preset == null)
        {
            RecommendedBodyText.Text = "This runner has no recommended settings.";
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine(preset.Summary);
        if (!string.IsNullOrWhiteSpace(preset.Args)) sb.AppendLine().AppendLine($"Arguments: {preset.Args}");
        if (preset.Env.Count == 0)
        {
            sb.AppendLine().Append("Environment variables: none.");
        }
        else
        {
            sb.AppendLine().AppendLine("Environment variables:");
            foreach (var env in preset.Env)
                sb.AppendLine($"  {env.Name} = {env.Value}").AppendLine($"      {env.Description}");
        }
        RecommendedBodyText.Text = sb.ToString().TrimEnd();
    }

    // ---- Game settings (the runner's F10 menu & WinMac-style clean settings) ------------------------------------

    /// <summary>The tab of the Game Settings card last picked; kept while the runner changes.</summary>
    private string _gameSettingsTab = "";

    /// <summary>The option key currently shown in the right-hand Explanation inspector.</summary>
    private string? _selectedSettingKey;

    /// <summary>The selected runner's game settings (WinMac-style goal cards, FramePath visual, clean rows + Explanation
    /// inspector, and F10 override banner; advanced/technical switches live in the runner's Advanced expander).</summary>
    private void UpdateGameSettings()
    {
        GameSettingsPanel.Children.Clear();
        RunnerPageAdvancedSettingsPanel.Children.Clear();
        RunnerPageAdvancedSettingsCard.IsVisible = false;
        GameSettingsStatusText.Text = "";
        GameSettingsCard.IsVisible = false;   // a runner page shows it only for a runner with game settings
        RestoreRunnerCards();
        if (Selected is not { } profile) return;
        var known = MacGameSettings.For(profile);
        var path = MacGameSettings.FilePath(profile, _catalog.Extras(profile));
        if (known.Count == 0 || path is null) return;
        GameSettingsCard.IsVisible = true;
        var untested = MacGameSettings.ShowsUntested(profile);
        var hidden = MacGameSettings.HiddenIniKeys(profile);
        var described = MacGameSettings.ReadDescribed(path);
        MoveDuplicateLaunchValues(profile, path, described);
        IReadOnlyList<GameSettingEntry> entries = described
            .Where(e => untested || !e.Section.Equals("untested", StringComparison.OrdinalIgnoreCase))
            .Where(e => !hidden.Contains(e.Key)).ToList();
        if (entries.Count == 0)
            entries = known.Where(o => !hidden.Contains(o.Key))
                .Select(o => new GameSettingEntry("picture", o.Key, o.Label, "", o.Choices, true)).ToList();
        entries = MacGameSettings.LaunchVariables(profile).Where(e => e.Key != PlayWithKey).Concat(entries).ToList();
        var values = MacGameSettings.Read(path);
        var place = MacGameSettings.PlacerFor(profile);

        var basicAll = entries.Where(e => !e.Advanced).ToList();
        var advancedAll = entries.Where(e => e.Advanced).ToList();
        if (basicAll.Count == 0) basicAll = entries.ToList();

        var byTab = basicAll.GroupBy(e => place(e).Tab).ToDictionary(g => g.Key, g => g.ToList());
        var order = MacGameSettings.TabsFor(profile);
        var tabs = order.Where(byTab.ContainsKey).Concat(byTab.Keys.Except(order)).ToList();
        if (!tabs.Contains(_gameSettingsTab)) _gameSettingsTab = tabs[0];

        // 1. Goal cards ("How should it run?")
        if (MacGameSettings.QuickSets(profile) is { Count: > 0 } sets)
            GameSettingsPanel.Children.Add(GoalCardsRow(profile, sets));

        // 2. F10 override banner (when settings.ini overrides a launcher-controlled option)
        var overrides = MacGameSettings.DetectF10Overrides(profile, LaunchVariable, values, _catalog.ToolInstalled(profile));
        if (overrides.Count > 0)
            GameSettingsPanel.Children.Add(F10OverrideBanner(path, overrides));

        // 3. Tab bar
        var bar = new WrapPanel();
        var host = new ContentControl { Margin = new Thickness(0, 4, 0, 0) };
        void RenderTab() => host.Content = WithRunnerCards(_gameSettingsTab, GameSettingsTab(profile, _gameSettingsTab, byTab[_gameSettingsTab], values, path, place));
        foreach (var tab in tabs)
        {
            var segment = new RadioButton
            {
                Content = MacLocalizer.T(tab), GroupName = "game-settings-tab", IsChecked = tab == _gameSettingsTab
            };
            segment.Classes.Add("segment");
            segment.IsCheckedChanged += (_, _) =>
            {
                if (segment.IsChecked != true) return;
                _gameSettingsTab = tab;
                RenderTab();
            };
            bar.Children.Add(segment);
        }
        var barBorder = new Border { Child = bar, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 6) };
        barBorder.Classes.Add("segment-bar");
        GameSettingsPanel.Children.Add(barBorder);
        RenderTab();
        GameSettingsPanel.Children.Add(host);
        RunnerPageCardsHost.IsVisible = false;   // its cards are in the tabs now

        // 4. Advanced/technical switches live inside the runner page's Advanced expander
        if (advancedAll.Count > 0)
        {
            RunnerPageAdvancedSettingsCard.IsVisible = true;
            RunnerPageAdvancedSettingsPanel.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T("Advanced runner settings"), FontSize = 14, FontWeight = FontWeight.SemiBold,
                Foreground = Brush.Parse("#FFFFFF")
            });
            RunnerPageAdvancedSettingsPanel.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T("Extra technical and diagnostic switches for this runner."),
                FontSize = 12, Foreground = Brush.Parse("#98989F"), Margin = new Thickness(0, 0, 0, 6)
            });
            foreach (var group in advancedAll.GroupBy(e => place(e).Tab))
            {
                RunnerPageAdvancedSettingsPanel.Children.Add(new TextBlock
                {
                    Text = MacLocalizer.T(group.Key), FontSize = 12.5, FontWeight = FontWeight.SemiBold,
                    Foreground = Brush.Parse("#E5E5EA"), Margin = new Thickness(4, 8, 0, 4)
                });
                var rows = new StackPanel();
                foreach (var entry in group)
                {
                    if (rows.Children.Count > 0)
                        rows.Children.Add(new Border { Height = 1, Background = Brush.Parse("#14FFFFFF"), Margin = new Thickness(14, 0) });
                    rows.Children.Add(GameSettingTile(entry, values, path, _ => { }, out _));
                }
                RunnerPageAdvancedSettingsPanel.Children.Add(new Border
                {
                    Child = rows, Background = Brush.Parse("#0AFFFFFF"), BorderBrush = Brush.Parse("#12FFFFFF"),
                    BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), ClipToBounds = true
                });
            }
        }

        GameSettingsStatusText.Text = File.Exists(path)
            ? MacLocalizer.T("Saved in the runner's settings.ini.")
            : MacLocalizer.T("Start the game once with this runner: it writes the file with every option.");
        ToolTip.SetTip(GameSettingsStatusText, path);
    }

    /// <summary>The runner page's own cards, in the order they stand on a page without the F10 menu.</summary>
    private Control[] RunnerCards => [RunnerPagePlayCard, RunnerPageWineCard, RunnerPageGameCard];

    /// <summary>The tab each card goes to when the runner has an F10 menu: one place for each choice.</summary>
    private static string RunnerCardTab(RunnerProfile? p, int card) => (card, p != null && MacGameSettings.UsesLarpLayout(p)) switch
    {
        (0, _) => "Controls", (_, true) => "Display", (1, _) => "System", _ => "Picture"
    };

    private static void Detach(Control c)
    {
        if (c.Parent is Panel panel) panel.Children.Remove(c);
    }

    /// <summary>Puts the cards back on the page (a runner without the F10 menu, or before the tabs are built).</summary>
    private void RestoreRunnerCards()
    {
        foreach (var card in RunnerCards)
        {
            Detach(card);
            RunnerPageCardsHost.Children.Add(card);
        }
        RunnerPageCardsHost.IsVisible = true;
    }

    /// <summary>A tab's options with the cards that belong to it on top (Play with in Controls, Wine runtime in
    /// System, the Game switches in Picture when there are non-Lighting switches).</summary>
    private Control WithRunnerCards(string tab, Control content)
    {
        var cards = RunnerCards.Where((card, i) =>
        {
            if (RunnerCardTab(Selected, i) != tab) return false;
            // Lighting lives in the top summary bar now; hide the Game card if Lighting was its only visible switch.
            if (ReferenceEquals(card, RunnerPageGameCard))
            {
                var otherVisible = RunnerPageGameToggles.Children.Any(c =>
                    c.IsVisible && !(c is Button b && Equals(b.Content, LightingButton.Content)));
                if (!otherVisible && LightingButton.IsVisible) return false;
            }
            return card.IsVisible;
        }).ToList();
        if (cards.Count == 0) return content;
        var panel = new StackPanel { Spacing = 14 };
        foreach (var card in cards)
        {
            Detach(card);
            panel.Children.Add(card);
        }
        panel.Children.Add(content);
        return panel;
    }

    /// <summary>Moves launch variables set earlier for what the F10 menu now has (WinMac's screen effects, mouse speed,
    /// DualSense) into settings.ini, once: the menu's choice wins over them, so a tile for both would mislead.</summary>
    private void MoveDuplicateLaunchValues(RunnerProfile profile, string path, IReadOnlyList<GameSettingEntry> described)
    {
        if (described.Count == 0) return;
        var values = MacGameSettings.Read(path);
        foreach (var move in MacGameSettings.DuplicateMigrations(profile, LaunchVariable, described, values))
            try
            {
                if (move.IniKey is { } key && move.IniValue is { } value) MacGameSettings.Write(path, key, value);
                if (SetLaunchVariable(move.EnvKey, null) is null)
                    Log(move.IniKey is { } k
                        ? $"[ok] {move.EnvKey} moved into {Path.GetFileName(path)}: {k} = {move.IniValue}."
                        : $"[ok] {move.EnvKey} removed: the in-game menu's own choice is used.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log("[!!] " + ex.Message); }
    }

    /// <summary>Warning banner shown when settings.ini overrides a launcher-controlled setting.</summary>
    private Control F10OverrideBanner(string path, IReadOnlyList<MacGameSettings.F10Override> overrides)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var text = new StackPanel { Spacing = 3, Margin = new Thickness(0, 0, 12, 0) };
        text.Children.Add(new TextBlock
        {
            Text = MacLocalizer.T("In-game F10 settings override your launcher choice"),
            FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Brush.Parse("#FFD60A"), TextWrapping = TextWrapping.Wrap
        });
        foreach (var o in overrides)
            text.Children.Add(new TextBlock
            {
                Text = $"{MacLocalizer.T(o.Label)}: F10 = {MacLocalizer.T(o.IniValue)} ({MacLocalizer.T("launcher")}: {MacLocalizer.T(o.LauncherValue)})",
                FontSize = 12, Foreground = Brush.Parse("#D4D4DA"), TextWrapping = TextWrapping.Wrap
            });
        grid.Children.Add(text);

        var clear = new Button
        {
            Content = MacLocalizer.T("Clear F10 override"),
            Padding = new Thickness(14, 7), VerticalAlignment = VerticalAlignment.Center
        };
        clear.Classes.Add("patriot-blue-button");
        clear.Click += (_, _) =>
        {
            foreach (var o in overrides)
                try { MacGameSettings.Write(path, o.IniKey, "default"); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log("[!!] " + ex.Message); }
            UpdateGameSettings();
            GameSettingsStatusText.Text = MacLocalizer.T("Cleared. The game will use the launcher's choice on the next start.");
        };
        Grid.SetColumn(clear, 1);
        grid.Children.Add(clear);

        return new Border
        {
            Child = grid,
            Background = Brush.Parse("#1AFFD60A"),
            BorderBrush = Brush.Parse("#4DFFCC00"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14, 10),
            Margin = new Thickness(0, 0, 0, 10)
        };
    }

    /// <summary>Visual FramePath card: drawn resolution -> upscaled output -> display size.</summary>
    private Control FramePathCard(RunnerProfile profile)
    {
        var outKey = profile.Id.Equals("winmac-16gb", StringComparison.OrdinalIgnoreCase) ? "WINMAC_OUTPUT_SIZE" : "WINMAC_OUTPUT";
        var scaleKey = profile.Id.Equals("winmac-16gb", StringComparison.OrdinalIgnoreCase) ? "WINMAC_RENDER_SCALE" : "WINMAC_UPSCALER_MODE";
        var screen = Screens?.Primary;
        var sw = screen != null ? (int)screen.Bounds.Width : 2560;
        var sh = screen != null ? (int)screen.Bounds.Height : 1600;
        var fp = MacGameSettings.ComputeFramePath(LaunchVariable(outKey), LaunchVariable(scaleKey), sw, sh);

        var fit = Math.Min(156.0 / fp.ScreenW, 92.0 / fp.ScreenH);
        Border Box(double w, double h, string fill, string stroke) => new()
        {
            Width = Math.Max(14, w * fit), Height = Math.Max(10, h * fit),
            CornerRadius = new CornerRadius(4),
            Background = Brush.Parse(fill), BorderBrush = Brush.Parse(stroke), BorderThickness = new Thickness(1),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom
        };

        var diagram = new Grid { Width = 160, Height = 96, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 18, 0) };
        diagram.Children.Add(Box(fp.ScreenW, fp.ScreenH, "#08FFFFFF", "#55FFFFFF"));
        diagram.Children.Add(Box(Math.Min(fp.OutputW, fp.ScreenW), Math.Min(fp.OutputH, fp.ScreenH), "#2238BDF8", "#8838BDF8"));
        diagram.Children.Add(Box(Math.Min(fp.DrawnW, fp.ScreenW), Math.Min(fp.DrawnH, fp.ScreenH), "#CC38BDF8", "#FF38BDF8"));

        StackPanel Fact(string label, string value) => new()
        {
            Margin = new Thickness(0, 0, 22, 4),
            Children =
            {
                new TextBlock { Text = MacLocalizer.T(label), FontSize = 11.5, Foreground = Brush.Parse("#98989F") },
                new TextBlock { Text = value, FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = Brush.Parse("#F2F2F7") }
            }
        };

        var facts = new WrapPanel();
        facts.Children.Add(Fact("The game draws", $"~{fp.DrawnW} × {fp.DrawnH}"));
        facts.Children.Add(Fact("Upscaled to", $"{fp.OutputW} × {fp.OutputH}"));
        facts.Children.Add(Fact("Your display", $"{fp.ScreenW} × {fp.ScreenH}"));

        var right = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 6 };
        right.Children.Add(facts);
        right.Children.Add(new TextBlock
        {
            Text = string.Format(
                MacLocalizer.T("{0} million pixels drawn per frame. Fewer pixels means higher FPS."),
                fp.Megapixels.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)),
            FontSize = 11.5, Foreground = Brush.Parse("#98989F"), TextWrapping = TextWrapping.Wrap
        });

        var layout = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        layout.Children.Add(diagram);
        Grid.SetColumn(right, 1);
        layout.Children.Add(right);

        return new Border
        {
            Child = layout,
            Background = Brush.Parse("#0AFFFFFF"),
            BorderBrush = Brush.Parse("#14FFFFFF"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14, 12),
            Margin = new Thickness(0, 6, 0, 8)
        };
    }

    /// <summary>One tab of the Game Settings card: FramePath (on Picture), everyday rows, and a sticky right-hand
    /// Explanation inspector panel.</summary>
    private Control GameSettingsTab(RunnerProfile profile, string tabName, List<GameSettingEntry> entries,
        Dictionary<string, string> values, string path, Func<GameSettingEntry, (string Tab, string Section)> place)
    {
        if (_selectedSettingKey == null || !entries.Any(e => e.Key == _selectedSettingKey))
            _selectedSettingKey = entries.FirstOrDefault()?.Key;

        var inspectorHost = new ContentControl();
        var rowBorders = new Dictionary<string, Border>(StringComparer.OrdinalIgnoreCase);

        void SelectEntry(GameSettingEntry entry)
        {
            _selectedSettingKey = entry.Key;
            foreach (var (k, b) in rowBorders)
                b.Background = k.Equals(entry.Key, StringComparison.OrdinalIgnoreCase)
                    ? Brush.Parse("#1A38BDF8") : Brushes.Transparent;
            inspectorHost.Content = ExplanationPanel(entry);
        }

        var listCol = new StackPanel { Margin = new Thickness(0, 0, 4, 8) };
        if (tabName.Equals("Picture", StringComparison.OrdinalIgnoreCase)
            && profile.Id.StartsWith("winmac", StringComparison.OrdinalIgnoreCase))
            listCol.Children.Add(FramePathCard(profile));

        // Single clean card per tab (as in WinMac.app) instead of fragmenting into tiny 1-2 row subsections.
        var rows = new StackPanel();
        foreach (var entry in entries)
        {
            if (rows.Children.Count > 0)
                rows.Children.Add(new Border { Height = 1, Background = Brush.Parse("#14FFFFFF"), Margin = new Thickness(14, 0) });
            var row = GameSettingTile(entry, values, path, SelectEntry, out var rowBorder);
            rowBorders[entry.Key] = rowBorder;
            if (entry.Key.Equals(_selectedSettingKey, StringComparison.OrdinalIgnoreCase))
                rowBorder.Background = Brush.Parse("#1A38BDF8");
            rows.Children.Add(row);
        }
        if (rows.Children.Count > 0)
            listCol.Children.Add(new Border
            {
                Child = rows, Background = Brush.Parse("#0AFFFFFF"), BorderBrush = Brush.Parse("#12FFFFFF"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), ClipToBounds = true,
                Margin = new Thickness(0, 6, 0, 0)
            });

        if (entries.FirstOrDefault(e => e.Key == _selectedSettingKey) is { } initial)
            inspectorHost.Content = ExplanationPanel(initial);

        var listScroller = new ScrollViewer
        {
            Content = listCol,
            MaxHeight = 520,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var inspectorScroller = new ScrollViewer
        {
            Content = inspectorHost,
            MaxHeight = 492,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var split = new Grid { ColumnDefinitions = new ColumnDefinitions("*,16,276") };
        split.Children.Add(listScroller);
        var inspectorBorder = new Border
        {
            Child = inspectorScroller,
            Background = Brush.Parse("#0AFFFFFF"),
            BorderBrush = Brush.Parse("#12FFFFFF"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(16, 14),
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 6, 0, 0)
        };
        Grid.SetColumn(inspectorBorder, 2);
        split.Children.Add(inspectorBorder);
        return split;
    }

    /// <summary>Right-hand Explanation panel showing the selected option's full description and facts.</summary>
    private static Control ExplanationPanel(GameSettingEntry entry)
    {
        var panel = new StackPanel { Spacing = 10 };
        panel.Children.Add(new TextBlock
        {
            Text = MacLocalizer.T(entry.Label), FontSize = 15, FontWeight = FontWeight.SemiBold,
            Foreground = Brush.Parse("#FFFFFF"), TextWrapping = TextWrapping.Wrap
        });
        if (!string.IsNullOrWhiteSpace(entry.Hint))
            panel.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T(entry.Hint), FontSize = 12.5, Foreground = Brush.Parse("#D4D4DA"),
                TextWrapping = TextWrapping.Wrap, LineHeight = 18
            });
        panel.Children.Add(new Border { Height = 1, Background = Brush.Parse("#18FFFFFF"), Margin = new Thickness(0, 2) });

        void Fact(string label, string value, bool mono = false)
        {
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("84,*") };
            g.Children.Add(new TextBlock { Text = MacLocalizer.T(label), FontSize = 11.5, Foreground = Brush.Parse("#98989F") });
            var val = new TextBlock
            {
                Text = value, FontSize = mono ? 11 : 12, Foreground = Brush.Parse("#E5E5EA"),
                TextWrapping = TextWrapping.Wrap
            };
            if (mono) val.FontFamily = new FontFamily("SF Mono, Menlo");
            Grid.SetColumn(val, 1);
            g.Children.Add(val);
            panel.Children.Add(g);
        }

        Fact("Default", MacLocalizer.T(MacGameSettings.EffectiveDefaultLabel(entry)));
        Fact("Applies", MacLocalizer.T(entry.Now ? "Takes effect at once" : "Takes effect at the next start"));
        Fact("Key", entry.Key, mono: true);
        return panel;
    }

    /// <summary>A clean row: option name + concise 1-line gist, inline reset button (when changed), and ComboBox
    /// displaying the real default label.</summary>
    private Control GameSettingTile(GameSettingEntry entry, Dictionary<string, string> values, string path,
        Action<GameSettingEntry> onSelect, out Border rowBorder)
    {
        var tile = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Thickness(14, 10) };
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        tile.Children.Add(text);
        text.Children.Add(new TextBlock
        {
            Text = MacLocalizer.T(entry.Label), FontSize = 13, FontWeight = FontWeight.Medium,
            Foreground = Brush.Parse("#F2F2F7"), TextWrapping = TextWrapping.Wrap
        });
        var launch = entry.Section == MacGameSettings.LaunchSection;
        var items = new List<string> { "default" };
        items.AddRange(entry.Choices);
        var current = launch
            ? MacGameSettings.CurrentChoice(entry, LaunchVariable)
            : values.TryGetValue(entry.Key, out var v) ? v : "default";
        if (!items.Contains(current, StringComparer.OrdinalIgnoreCase)) items.Add(current);

        var resetBtn = new Button
        {
            Content = "↺",
            Padding = new Thickness(8, 5),
            Margin = new Thickness(0, 0, 6, 0),
            VerticalAlignment = VerticalAlignment.Center,
            IsVisible = !current.Equals("default", StringComparison.OrdinalIgnoreCase)
        };
        resetBtn.Classes.Add("row-action");
        ToolTip.SetTip(resetBtn, MacLocalizer.T("Reset to default"));

        var defaultLabel = MacGameSettings.EffectiveDefaultLabel(entry);
        var box = new ComboBox
        {
            ItemsSource = items, Width = 210, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
            SelectedItem = items.First(i => i.Equals(current, StringComparison.OrdinalIgnoreCase))
        };
        box.Classes.Add("modern-combo-box");
        box.ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>(
            (choice, _) => new TextBlock
            {
                Text = string.Equals(choice, "default", StringComparison.OrdinalIgnoreCase)
                    ? MacLocalizer.T(defaultLabel)
                    : MacLocalizer.T(choice ?? "")
            });

        resetBtn.Click += (_, _) =>
        {
            box.SelectedItem = items[0];
        };

        box.SelectionChanged += (_, _) =>
        {
            if (box.SelectedItem is not string value) return;
            onSelect(entry);
            if (launch)
            {
                if (value.Equals(current, StringComparison.OrdinalIgnoreCase)) return;
                current = value;
                resetBtn.IsVisible = !value.Equals("default", StringComparison.OrdinalIgnoreCase);
                var problem = ApplyLaunchChoice(entry, value, path);
                GameSettingsStatusText.Text = problem is not null
                    ? MacLocalizer.T("Not saved: " + problem)
                    : MacLocalizer.T($"Saved: {entry.Label} = {value}");
                if (entry.Key is "WINMAC_OUTPUT" or "WINMAC_UPSCALER_MODE" or "WINMAC_OUTPUT_SIZE" or "WINMAC_RENDER_SCALE")
                    UpdateGameSettings();   // refresh FramePath diagram and active goal card
                return;
            }
            try
            {
                MacGameSettings.Write(path, entry.Key, value);
                values[entry.Key] = value;
                current = value;
                resetBtn.IsVisible = !value.Equals("default", StringComparison.OrdinalIgnoreCase);
                GameSettingsStatusText.Text = MacLocalizer.T($"Saved: {entry.Label} = {value}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                GameSettingsStatusText.Text = MacLocalizer.T("Not saved: " + ex.Message);
            }
        };
        Grid.SetColumn(resetBtn, 1);
        tile.Children.Add(resetBtn);
        Grid.SetColumn(box, 2);
        tile.Children.Add(box);

        var shortHint = MacGameSettings.EffectiveShortHint(entry);
        if (shortHint.Length > 0)
            text.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T(shortHint), FontSize = 11.5, Foreground = Brush.Parse("#98989F"),
                TextWrapping = TextWrapping.Wrap, MaxLines = 2, TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 2, 0, 0)
            });
        if (entry.Now)
            text.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T("Takes effect at once"), FontSize = 11,
                Foreground = Brush.Parse("#30D158"), Margin = new Thickness(0, 3, 0, 0)
            });

        var border = new Border { Child = tile, Background = Brushes.Transparent, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
        border.PointerPressed += (_, _) => onSelect(entry);
        rowBorder = border;
        return border;
    }

    /// <summary>Sets a launch tile's variable to <paramref name="value"/> ("default" removes it) and the variables
    /// linked to it; an F10 option it overrides goes back to default. Returns the problem when not saved.</summary>
    private string? ApplyLaunchChoice(GameSettingEntry entry, string value, string? path)
    {
        var problem = SetLaunchVariable(entry.Key, value == "default" ? null : MacGameSettings.LaunchValue(entry, value));
        foreach (var (name, linked) in MacGameSettings.LinkedValues(entry, value))
        {
            if (!name.StartsWith(MacGameSettings.IniPrefix, StringComparison.Ordinal))
                problem ??= SetLaunchVariable(name, linked);
            else if (linked != null && path != null)   // an F10 option the tile overrides (the upscaler): back to default
                try { MacGameSettings.Write(path, name[MacGameSettings.IniPrefix.Length..], linked); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { problem ??= ex.Message; }
        }
        return problem;
    }

    /// <summary>WinMac-style goal cards ("How should it run?"): Fastest, Balanced, Best picture with active highlight,
    /// hardware Recommended badge, RAM gating, and a Reset all action.</summary>
    private Control GoalCardsRow(RunnerProfile profile, IReadOnlyList<MacGameSettings.QuickSet> sets)
    {
        var container = new StackPanel { Margin = new Thickness(0, 0, 0, 12), Spacing = 8 };
        var goals = sets.Where(s => s.Values.Count > 0).ToList();
        var resetSet = sets.FirstOrDefault(s => s.Values.Count == 0);
        var activeGoal = MacGameSettings.MatchingGoalName(profile, LaunchVariable);
        var recommended = MacGameSettings.RecommendedGoalName(MacMemory.PhysicalBytes);
        var ramGb = MacMemory.PhysicalBytes / (1024L * 1024 * 1024);

        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var titleRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        titleRow.Children.Add(new TextBlock
        {
            Text = MacLocalizer.T("How should it run?"), FontSize = 14, FontWeight = FontWeight.SemiBold,
            Foreground = Brush.Parse("#FFFFFF"), VerticalAlignment = VerticalAlignment.Center
        });
        if (activeGoal == null)
            titleRow.Children.Add(new Border
            {
                Background = Brush.Parse("#1FFFFFFF"), CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 2),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock { Text = MacLocalizer.T("Custom settings"), FontSize = 11, Foreground = Brush.Parse("#C7C7CF") }
            });
        header.Children.Add(titleRow);

        if (resetSet != null)
        {
            var resetBtn = new Button { Content = MacLocalizer.T(resetSet.Name), Padding = new Thickness(12, 5) };
            resetBtn.Classes.Add("row-action");
            ToolTip.SetTip(resetBtn, MacLocalizer.T(resetSet.Hint));
            resetBtn.Click += async (_, _) =>
            {
                if (!await MessageDialog.ShowAsync(this, MacLocalizer.T(resetSet.Name),
                        MacLocalizer.T("Set every option on this page back to default?"), yesNo: true))
                    return;
                string? problem = null;
                foreach (var name in MacGameSettings.LaunchVariables(profile).SelectMany(VariablesOf).Distinct().ToList())
                    problem ??= SetLaunchVariable(name, null);
                UpdateGameSettings();
                GameSettingsStatusText.Text = problem is null
                    ? MacLocalizer.T($"Saved: {MacLocalizer.T(resetSet.Name)}") + " · " + MacLocalizer.T("Takes effect at the next start")
                    : MacLocalizer.T("Not saved: " + problem);
            };
            Grid.SetColumn(resetBtn, 1);
            header.Children.Add(resetBtn);
        }
        container.Children.Add(header);

        var grid = new UniformGrid { Columns = Math.Max(1, goals.Count) };
        for (var i = 0; i < goals.Count; i++)
        {
            var set = goals[i];
            var isActive = string.Equals(activeGoal, set.Name, StringComparison.OrdinalIgnoreCase);
            var isRec = string.Equals(recommended, set.Name, StringComparison.OrdinalIgnoreCase);
            var minGb = MacGameSettings.GoalMinMemoryGb(set.Name);
            var tooSmall = minGb > 0 && ramGb > 0 && ramGb < minGb;

            var cardBody = new StackPanel { Spacing = 6 };
            var cardTop = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            cardTop.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T(set.Name), FontSize = 14, FontWeight = FontWeight.SemiBold,
                Foreground = Brush.Parse("#FFFFFF")
            });
            if (isActive)
            {
                var check = new TextBlock { Text = "✓", FontSize = 14, FontWeight = FontWeight.Bold, Foreground = Brush.Parse("#38BDF8") };
                Grid.SetColumn(check, 1);
                cardTop.Children.Add(check);
            }
            cardBody.Children.Add(cardTop);
            cardBody.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T(set.Hint), FontSize = 11.5, Foreground = Brush.Parse("#B4B4BE"),
                TextWrapping = TextWrapping.Wrap, MaxLines = 3, TextTrimming = TextTrimming.CharacterEllipsis
            });
            if (isRec)
                cardBody.Children.Add(new Border
                {
                    HorizontalAlignment = HorizontalAlignment.Left, Background = Brush.Parse("#2230D158"),
                    CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 2), Margin = new Thickness(0, 2, 0, 0),
                    Child = new TextBlock { Text = MacLocalizer.T("Recommended"), FontSize = 10.5, FontWeight = FontWeight.SemiBold, Foreground = Brush.Parse("#30D158") }
                });
            else if (tooSmall)
                cardBody.Children.Add(new Border
                {
                    HorizontalAlignment = HorizontalAlignment.Left, Background = Brush.Parse("#22FFD60A"),
                    CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 2), Margin = new Thickness(0, 2, 0, 0),
                    Child = new TextBlock { Text = string.Format(MacLocalizer.T("Needs {0} GB"), minGb), FontSize = 10.5, FontWeight = FontWeight.SemiBold, Foreground = Brush.Parse("#FFD60A") }
                });

            var card = new Button
            {
                Content = cardBody,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Top,
                Padding = new Thickness(14, 12),
                Margin = new Thickness(i == 0 ? 0 : 6, 0, i == goals.Count - 1 ? 0 : 6, 0),
                Background = Brush.Parse(isActive ? "#1A38BDF8" : "#0AFFFFFF"),
                BorderBrush = Brush.Parse(isActive ? "#9938BDF8" : "#18FFFFFF"),
                BorderThickness = new Thickness(isActive ? 1.5 : 1),
                CornerRadius = new CornerRadius(10),
                IsEnabled = !tooSmall,
                Opacity = tooSmall ? 0.55 : 1.0,
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
            };
            ToolTip.SetTip(card, MacLocalizer.T(set.Hint));
            card.Click += (_, _) =>
            {
                string? problem = null;
                foreach (var (name, value) in set.Values)
                    problem ??= SetLaunchVariable(name, value);
                UpdateGameSettings();
                GameSettingsStatusText.Text = problem is null
                    ? MacLocalizer.T($"Saved: {MacLocalizer.T(set.Name)}") + " · " + MacLocalizer.T("Takes effect at the next start")
                    : MacLocalizer.T("Not saved: " + problem);
            };
            grid.Children.Add(card);
        }
        container.Children.Add(grid);
        return container;

        static IEnumerable<string> VariablesOf(GameSettingEntry e) =>
            new[] { e.Key }.Concat((e.Also ?? new Dictionary<string, IReadOnlyDictionary<string, string?>>())
                .SelectMany(a => a.Value.Keys).Where(k => !k.StartsWith(MacGameSettings.IniPrefix, StringComparison.Ordinal)));
    }

    /// <summary>The selected runner's own launch-options value of <paramref name="name"/>, or null when unset.</summary>
    private string? LaunchVariable(string name) =>
        Selected is { } p && _launchStore.Get(p.Id) is { } o && o.Env.TryGetValue(name, out var v) ? v : null;

    /// <summary>Sets (or, with null, removes) a variable of the selected runner's launch options and saves them;
    /// the Launch Options editor shows the change if it shows that runner. Returns the problem when not saved.</summary>
    private string? SetLaunchVariable(string name, string? value)
    {
        if (Selected is not { } profile) return "no runner is selected";
        FlushLaunchOptionsSave();   // an edit pending in the editor is saved first, so it is not lost
        var old = _launchStore.Get(profile.Id);
        var options = new RunnerLaunchOptions
        {
            Env = new Dictionary<string, string>(old?.Env ?? [], StringComparer.OrdinalIgnoreCase),
            ExtraArgs = old?.ExtraArgs ?? "",
        };
        if (value is null) options.Env.Remove(name);
        else options.Env[name] = value;
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } problem) return problem;
        if (_launchOptionsRunner?.Id == profile.Id) ShowLaunchOptions(profile);
        return null;
    }

    // ---- Custom runners ---------------------------------------------------------------------------------------

    private void SetCustomUrl(string id, string url)
    {
        switch (id.ToLowerInvariant())
        {
            case "custom2": _config.CustomRunner2GitUrl = url; break;
            case "custom3": _config.CustomRunner3GitUrl = url; break;
            default: _config.CustomRunnerGitUrl = url; break;
        }
    }

    private (TextBox Box, TextBlock Status) CustomUi(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => (CustomRunner2UrlBox, CustomRunner2UrlStatusText),
        "custom3" => (CustomRunner3UrlBox, CustomRunner3UrlStatusText),
        _ => (CustomRunnerUrlBox, CustomRunnerUrlStatusText)
    };

    private void CustomRunnerUrlSave_Click(object? sender, RoutedEventArgs e) =>
        SaveCustomUrl((sender as Control)?.Tag as string ?? "custom");

    /// <summary>Saves the URL typed for Custom Runner <paramref name="id"/> (Settings, or the Quick Play pop-up).</summary>
    private void SaveCustomUrl(string id)
    {
        var (box, status) = CustomUi(id);
        var url = (box.Text ?? "").Trim().TrimEnd('/');
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];

        SetCustomUrl(id, url);
        _configService.Save(_config);

        var custom = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
        if (custom != null) custom.GitUrl = url;

        status.Text = string.IsNullOrWhiteSpace(url)
            ? "Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set."
            : $"Saved: {url}";
        status.Foreground = string.IsNullOrWhiteSpace(url) ? Brush.Parse("#FFD60A") : Brush.Parse("#30D158");

        UpdateRunnerLegendAndButtons(Selected);
    }

    // ---- Runner builds ----------------------------------------------------------------------------------------

    private static readonly string[] SettingsGroups =
        { "SettingsGeneralGroup", "SettingsGameRunnersGroup", "SettingsStorageGroup", "SettingsLaunchOptionsGroup" };

    /// <summary>A category in the list on the left of Settings (3.9.0): shows its page and hides the others.</summary>
    private void SettingsCategory_Checked(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { IsChecked: true, Tag: string name } && SettingsScroll != null) ShowSettingsGroup(name);
    }

    /// <summary>Shows one Settings page by its group name (mapping legacy 3.4–3.8 names cleanly) and ticks its category.</summary>
    internal void ShowSettingsGroup(string name)
    {
        var canonical = name switch
        {
            "SettingsUpdatesGroup" or "SettingsLauncherGroup" => "SettingsGeneralGroup",
            "SettingsGameGroup" or "SettingsRunnersGroup" => "SettingsGameRunnersGroup",
            _ => name
        };
        foreach (var group in SettingsGroups)
            if (this.FindControl<Control>(group) is { } panel) panel.IsVisible = group == canonical;
        foreach (var cat in SettingsCategories.Children.OfType<RadioButton>())
            if (Equals(cat.Tag, canonical) && cat.IsChecked != true) cat.IsChecked = true;
        SettingsScroll.Offset = default;
    }

    /// <summary>Off: Launch starts the game without the "Before you launch" dialog.</summary>
    private void ShowPreLaunchTips_Changed(object? sender, RoutedEventArgs e)
    {
        if (_loadingSettings) return;
        var on = ShowPreLaunchTipsToggle.IsChecked == true;
        if (_config.ShowPreLaunchTips == on) return;
        _config.ShowPreLaunchTips = on;
        _configService.Save(_config);
    }

    private void ReviewBeforeBuild_Changed(object? sender, RoutedEventArgs e)
    {
        if (_loadingSettings) return;
        var enabled = ReviewBeforeBuildToggle.IsChecked == true;
        if (_config.ReviewBeforeBuild == enabled) return;
        _config.ReviewBeforeBuild = enabled;
        _configService.Save(_config);
        ApplyReviewBeforeBuild();
        _ = RefreshVersionAsync();
    }

    /// <summary>Off: one "Install / Update" button. On: "Update Source" (download only) and "Build".</summary>
    private void ApplyReviewBeforeBuild()
    {
        var review = _config.ReviewBeforeBuild;
        UpdateSourceButton.IsVisible = review;
        InstallButton.Content = review ? "⚙  Build" : "Install / Update";
        ToolTip.SetTip(InstallButton, review ? "Build the source that is already downloaded. The source is not updated." : null);
        UpdateRunnerLegendAndButtons(Selected);
    }

    // ---- Launch options editor ---------------------------------------------------------------------------------
    private readonly LaunchOptionsStore _launchStore = LaunchOptionsStore.Load();   // never throws
    private RunnerProfile? _launchOptionsRunner;   // the runner whose rows the editor shows
    private readonly ObservableCollection<EnvVarRow> _envRows = new();
    private bool _loadingLaunchOptions;
    private DispatcherTimer? _launchOptionsSaveTimer;

    /// <summary>
    /// Fills the runner dropdown with the installed runners and shows one runner's settings: the one a card's
    /// gear asked for, else the one already shown, else the runner selected on Launch, else the first installed.
    /// </summary>
    private void LoadLaunchOptionsEditor()
    {
        FlushLaunchOptionsSave();

        var installed = _launchProfiles.Where(p => _catalog.IsInstalled(p)).ToList();
        var requested = _launchOptionsTarget;
        _launchOptionsTarget = null;
        var target = installed.FirstOrDefault(p => p.Id == requested?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == _launchOptionsRunner?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == Selected?.Id)
                     ?? installed.FirstOrDefault();

        _loadingLaunchOptions = true;
        LaunchOptionsRunnerBox.ItemsSource = installed;
        LaunchOptionsRunnerBox.SelectedItem = target;
        _loadingLaunchOptions = false;

        var enabled = target != null;
        LaunchOptionsRunnerBox.IsEnabled = LaunchOptionsArgsBox.IsEnabled = enabled;
        AddEnvRowButton.IsEnabled = PasteEnvListButton.IsEnabled = RemoveAllEnvRowsButton.IsEnabled = enabled;

        if (target == null)
        {
            _launchOptionsRunner = null;
            _loadingLaunchOptions = true;
            ClearEnvRows();
            LaunchOptionsArgsBox.Text = "";
            _loadingLaunchOptions = false;
            UpdateEnvRowsEmptyText();
            SetLaunchOptionsStatus("No runners are installed yet. Install one on the Launch page first.", Brush.Parse("#A3A3AD"));
            return;
        }

        ShowLaunchOptions(target);
    }

    /// <summary>Loads one runner's saved launch options into the editor.</summary>
    private void ShowLaunchOptions(RunnerProfile profile)
    {
        _launchOptionsRunner = profile;
        var options = _launchStore.Get(profile.Id);

        _loadingLaunchOptions = true;
        ClearEnvRows();
        if (options != null)
            foreach (var (name, value) in options.Env) AddEnvRow(name, value);
        LaunchOptionsArgsBox.Text = options?.ExtraArgs ?? "";
        _loadingLaunchOptions = false;

        UpdateEnvRowsEmptyText();
        if (_launchStore.LoadProblem is { } problem)
            SetLaunchOptionsStatus(problem, Brush.Parse("#FFD60A"));
        else
            SetLaunchOptionsStatus(DescribeLaunchOptions(options), Brush.Parse("#A3A3AD"));
    }

    private void LaunchOptionsRunner_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_loadingLaunchOptions || LaunchOptionsRunnerBox.SelectedItem is not RunnerProfile profile) return;
        if (profile.Id == _launchOptionsRunner?.Id) return;
        FlushLaunchOptionsSave();   // the previous runner's last edit is saved before switching
        ShowLaunchOptions(profile);
    }

    private EnvVarRow AddEnvRow(string name = "", string value = "")
    {
        var row = new EnvVarRow { Name = name, Value = value };
        row.PropertyChanged += EnvRow_PropertyChanged;
        _envRows.Add(row);
        UpdateEnvRowsEmptyText();
        return row;
    }

    private void ClearEnvRows()
    {
        foreach (var row in _envRows) row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Clear();
    }

    private void UpdateEnvRowsEmptyText()
    {
        var empty = _envRows.Count == 0;
        LaunchEnvEmptyText.IsVisible = empty;
        LaunchEnvHeader.IsVisible = !empty;
    }

    private void EnvRow_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EnvVarRow.Name) or nameof(EnvVarRow.Value)) ScheduleLaunchOptionsSave();
    }

    private void LaunchOptionsArgs_TextChanged(object? sender, TextChangedEventArgs e) => ScheduleLaunchOptionsSave();

    private void AddEnvRow_Click(object? sender, RoutedEventArgs e) => AddEnvRow();

    private void RemoveEnvRow_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not EnvVarRow row) return;
        row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Remove(row);
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    private async void RemoveAllEnvRows_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || _envRows.Count == 0) return;
        var yes = await MessageDialog.ShowAsync(this, "Remove all variables",
            $"Remove all {_envRows.Count} environment variable(s) for {profile.Name}?", yesNo: true);
        if (!yes) return;
        ClearEnvRows();
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    /// <summary>Adds NAME=value lines from the clipboard; a name that already has a row gets the new value.</summary>
    private async void PasteEnvList_Click(object? sender, RoutedEventArgs e)
    {
        string text;
        try { text = Clipboard is { } clipboard ? await clipboard.TryGetTextAsync() ?? "" : ""; }
        catch { text = ""; }

        var env = LaunchOptionsService.ParseEnv(text, out var errors);
        if (env.Count == 0)
        {
            SetLaunchOptionsStatus("Nothing to paste: copy lines like NAME=value first.", Brush.Parse("#FF453A"));
            return;
        }

        // Drop empty rows left from "Add variable" so the pasted list is not split by blanks.
        foreach (var blank in _envRows.Where(r => r.Name.Trim() == "" && r.Value.Trim() == "").ToList())
        {
            blank.PropertyChanged -= EnvRow_PropertyChanged;
            _envRows.Remove(blank);
        }

        foreach (var (name, value) in env)
        {
            var existing = _envRows.FirstOrDefault(r => string.Equals(r.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) existing.Value = value;
            else AddEnvRow(name, value);
        }

        UpdateEnvRowsEmptyText();
        FlushLaunchOptionsSave(force: true);
        if (errors.Count > 0)
            SetLaunchOptionsStatus(LaunchOptionsStatusText.Text + $" Skipped {errors.Count} line(s). {errors[0]}", Brush.Parse("#FFD60A"));
    }

    /// <summary>Copies the variables as NAME=value lines (what Paste list reads), plus the extra arguments as a comment.</summary>
    private async void CopyEnvList_Click(object? sender, RoutedEventArgs e)
    {
        var rows = _envRows.Where(r => r.Name.Trim() != "").ToList();
        var args = (LaunchOptionsArgsBox.Text ?? "").Trim();
        if (rows.Count == 0 && args == "")
        {
            SetLaunchOptionsStatus("Nothing to copy yet.", Brush.Parse("#A3A3AD"));
            return;
        }

        var sb = new StringBuilder();
        if (_launchOptionsRunner != null) sb.Append("# ").Append(_launchOptionsRunner.Name).AppendLine(" launch options");
        if (args != "") sb.Append("# Extra arguments: ").AppendLine(args);
        foreach (var row in rows) sb.Append(row.Name.Trim()).Append('=').AppendLine(row.Value);

        try
        {
            if (Clipboard is { } clipboard) await clipboard.SetTextAsync(sb.ToString());
            SetLaunchOptionsStatus($"Copied {rows.Count} variable(s) to the clipboard.", Brush.Parse("#30D158"));
        }
        catch (Exception ex)
        {
            SetLaunchOptionsStatus("Could not copy: " + ex.Message, Brush.Parse("#FF453A"));
        }
    }

    /// <summary>Saves shortly after the last change, so typing does not write the file on every key.</summary>
    private void ScheduleLaunchOptionsSave()
    {
        if (_loadingLaunchOptions || _launchOptionsRunner == null) return;
        if (_launchOptionsSaveTimer == null)
        {
            _launchOptionsSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            _launchOptionsSaveTimer.Tick += (_, _) => FlushLaunchOptionsSave(force: true);
        }
        _launchOptionsSaveTimer.Stop();
        _launchOptionsSaveTimer.Start();
    }

    /// <summary>Saves now if a save is waiting (or always, with <paramref name="force"/>).</summary>
    private void FlushLaunchOptionsSave(bool force = false)
    {
        var pending = _launchOptionsSaveTimer?.IsEnabled == true;
        _launchOptionsSaveTimer?.Stop();
        if (pending || force) SaveLaunchOptions();
    }

    /// <summary>
    /// Saves the rows that are valid. A row with a missing, invalid or repeated name is marked and left out,
    /// and the status line says why. A fully empty row is ignored.
    /// </summary>
    private void SaveLaunchOptions()
    {
        if (_launchOptionsRunner is not { } profile) return;

        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var problems = 0;
        string? firstProblem = null;
        for (var i = 0; i < _envRows.Count; i++)
        {
            var row = _envRows[i];
            var name = row.Name.Trim();
            var value = row.Value;   // used exactly as typed: spaces can matter in a value

            if (name == "" && value.Trim() == "") { row.Error = null; continue; }
            if (name == "") row.Error = "Add a name.";
            else if (!LaunchOptionsService.IsValidName(name)) row.Error = "A name cannot contain =.";
            else if (env.ContainsKey(name)) row.Error = "This name is already in a row above.";
            else if (LaunchOptionsService.CheckValue(value) is { } valueProblem) row.Error = valueProblem;
            else { env[name] = value; row.Error = null; continue; }

            problems++;
            firstProblem ??= $"Row {i + 1}: {row.Error}";
        }

        var options = new RunnerLaunchOptions { Env = env, ExtraArgs = (LaunchOptionsArgsBox.Text ?? "").Trim() };
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } saveError)
        {
            SetLaunchOptionsStatus("Not saved: " + saveError, Brush.Parse("#FF453A"));
            return;
        }

        var saved = "Saved. " + DescribeLaunchOptions(options);
        if (_launchStore.TakeNotice() is { } notice)
            SetLaunchOptionsStatus($"{saved} {notice}", Brush.Parse("#FFD60A"));
        else if (problems > 0)
            SetLaunchOptionsStatus($"{saved} {problems} row(s) skipped. {firstProblem}", Brush.Parse("#FFD60A"));
        else
            SetLaunchOptionsStatus(saved, Brush.Parse("#30D158"));
    }

    private static string DescribeLaunchOptions(RunnerLaunchOptions? options)
    {
        if (options is not { IsEmpty: false }) return "No launch options. It starts normally.";
        var text = $"{options.Env.Count} variable(s)";
        if (!string.IsNullOrWhiteSpace(options.ExtraArgs)) text += $", arguments: {options.ExtraArgs.Trim()}";
        return text + ".";
    }

    private void SetLaunchOptionsStatus(string text, IBrush color)
    {
        LaunchOptionsStatusText.Text = text;
        LaunchOptionsStatusText.Foreground = color;
    }

    // ---- Storage & cache --------------------------------------------------------------------------------------

    private sealed record RunnerStorageItem(RunnerProfile Profile, string Name, string SizeText, bool CanDelete,
        string CacheText = "", bool HasCache = false);

    private void UpdateCustomDirBoxes()
    {
        CustomRunnersDirBox.Text = RunnersRoot(_config.CustomRunnersDir);
        CustomCacheDirBox.Text = string.IsNullOrWhiteSpace(_config.CustomCacheDir) ? RunnerService.PipelineCacheDir : _config.CustomCacheDir;
    }

    private async void RefreshStorage_Click(object? sender, RoutedEventArgs e) => await RefreshStorageAsync();

    internal async Task RefreshStorageAsync()
    {
        // Every runner's cache, as Clear All Caches deletes them: VIctory's pipeline cache alone is 0 B for WinMac.
        var (cacheBytes, cacheDirs, items) = await Task.Run(() =>
        {
            var dirs = MacCaches.Existing().Select(c => c.Path).ToList();
            var cBytes = dirs.Sum(RunnerService.GetDirectorySize);
            var list = _launchProfiles.Select(p =>
            {
                var dir = RunnerService.SourceDir(p);
                var bytes = RunnerService.GetDirectorySize(dir);
                var exists = Directory.Exists(dir);
                var cache = exists ? MacCaches.OfRunner(dir).Sum(c => RunnerService.GetDirectorySize(c.Path)) : 0;
                return new RunnerStorageItem(p, p.Name, exists ? RunnerService.FormatBytes(bytes) : "Not installed", exists,
                    MacLocalizer.T("Cache") + " " + RunnerService.FormatBytes(cache), cache > 0);
            }).ToList();
            return (cBytes, dirs, list);
        });

        PipelineCachePathText.Text = cacheDirs.Count switch
        {
            0 => RunnerService.PipelineCacheDir,
            1 => cacheDirs[0],
            _ => string.Format(MacLocalizer.T("{0} folders, see Clear All Caches"), cacheDirs.Count)
        };
        PipelineCacheSizeText.Text = RunnerService.FormatBytes(cacheBytes);
        DeletePipelineCacheButton.IsEnabled = cacheDirs.Count > 0;
        var installed = items.Where(i => i.CanDelete).ToList();   // a runner that is not there takes no room
        RunnerStorageList.ItemsSource = installed;
        RunnerStorageEmptyText.Text = MacLocalizer.T("No runners installed yet.");
        RunnerStorageEmptyText.IsVisible = installed.Count == 0;
    }

    private void DeletePipelineCache_Click(object? sender, RoutedEventArgs e) => ClearAllCaches_Click(sender, e);

    private async void ClearAllCaches_Click(object? sender, RoutedEventArgs e)
    {
        var entries = await Task.Run(() => MacCaches.Existing()
            .Select(c => (c.Path, Size: RunnerService.GetDirectorySize(c.Path))).ToList());
        if (entries.Count == 0)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Clear All Caches"), MacLocalizer.T("There are no caches to clear."));
            return;
        }
        var list = string.Join("\n", entries.Select(c => $"•  {c.Path} ({RunnerService.FormatBytes(c.Size)})"));
        var total = RunnerService.FormatBytes(entries.Sum(c => c.Size));
        var yes = await MessageDialog.ShowAsync(this, MacLocalizer.T("Clear All Caches"),
            MacLocalizer.T($"Delete {total} of caches?\n\n{list}\n\nClose the game first. Runners, the lifted title and saves are kept. " +
                           "The next start compiles the shaders again, so it will be slow for a while."),
            yesNo: true);
        if (!yes) return;

        ClearAllCachesButton.IsEnabled = false;
        try
        {
            var failed = new List<string>();
            long freed;
            using (BeginActivity("Clearing caches"))
                freed = await Task.Run(() => MacCaches.ClearAll(failed));
            await RefreshStorageAsync();
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Clear All Caches"), failed.Count == 0
                ? MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches.")
                : MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches. Could not delete:\n{string.Join("\n", failed)}"));
        }
        finally
        {
            ClearAllCachesButton.IsEnabled = true;
        }
    }

    private async void ClearRunnerCache_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not RunnerProfile profile) return;
        var dir = RunnerService.SourceDir(profile);
        var entries = await Task.Run(() => MacCaches.OfRunner(dir)
            .Select(c => (Entry: c, Size: RunnerService.GetDirectorySize(c.Path))).ToList());
        if (entries.Count == 0)
        {
            await MessageDialog.ShowAsync(this, profile.Name, MacLocalizer.T("There are no caches to clear."));
            await RefreshStorageAsync();
            return;
        }
        var list = string.Join("\n", entries.Select(c => $"•  {c.Entry.Path} ({RunnerService.FormatBytes(c.Size)})"));
        var total = RunnerService.FormatBytes(entries.Sum(c => c.Size));
        var yes = await MessageDialog.ShowAsync(this, profile.Name,
            MacLocalizer.T($"Delete {total} of {profile.Name} caches?\n\n{list}\n\nClose the game first. The runner, the game and saves are kept. " +
                           "The next start compiles the shaders again, so it will be slow for a while."),
            yesNo: true);
        if (!yes) return;

        var failed = new List<string>();
        long freed;
        using (BeginActivity(MacLocalizer.T("Clearing caches")))
            freed = await Task.Run(() => MacCaches.Clear(entries.Select(c => c.Entry), failed));
        await RefreshStorageAsync();
        await MessageDialog.ShowAsync(this, profile.Name, failed.Count == 0
            ? MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches.")
            : MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches. Could not delete:\n{string.Join("\n", failed)}"));
    }

    private async void DeleteRunner_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not RunnerProfile profile) return;
        try
        {
            using (BeginActivity(MacLocalizer.T("Removing") + " " + profile.Name))
                await Task.Run(() => RunnerService.DeleteDirectorySafe(RunnerService.SourceDir(profile)));
            _config.InstalledVersions.Remove(profile.Id);
            _configService.Save(_config);
            profile.HealthState = RunnerHealthState.NotInstalled;
            if (Selected?.Id == profile.Id) UpdateRunnerLegendAndButtons(profile);
            _ = CheckAllRunnersHealthAsync();
            LoadLaunchOptionsEditor();
            await RefreshStorageAsync();
            _ = RefreshVersionAsync();
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Error", $"Failed to delete {profile.Name}: {ex.Message}");
        }
    }

    private async void BrowseCustomRunnersDir_Click(object? sender, RoutedEventArgs e)
    {
        if (await PickFolderPath("Select Custom Runners Directory") is not { } folder) return;
        _config.CustomRunnersDir = folder;
        RunnerService.CustomRunnersRoot = RunnersRoot(folder);
        _configService.Save(_config);
        AfterRunnersRootChanged();
    }

    private void ResetCustomRunnersDir_Click(object? sender, RoutedEventArgs e)
    {
        _config.CustomRunnersDir = "";
        RunnerService.CustomRunnersRoot = RunnersRoot("");
        _configService.Save(_config);
        AfterRunnersRootChanged();
    }

    private void AfterRunnersRootChanged()
    {
        UpdateCustomDirBoxes();
        _ = RefreshStorageAsync();
        foreach (var p in _launchProfiles)
            p.HealthState = _catalog.IsInstalled(p) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        UpdateRunnerLegendAndButtons(Selected);
        _ = RefreshVersionAsync();
    }

    private void UpdateFidelityFxDirBox() =>
        FidelityFxDirBox.Text = string.IsNullOrWhiteSpace(_macSettings.FidelityFxDir) ? "Not set" : _macSettings.FidelityFxDir;

    internal async Task PickFidelityFxFolderAsync()
    {
        if (await PickFolderPath("Select the folder with amd_fidelityfx_upscaler_dx12.dll") is not { } folder) return;
        _macSettings.FidelityFxDir = folder;
        _macSettings.Save();
        UpdateFidelityFxDirBox();
    }

    private async void BrowseFidelityFxDir_Click(object? sender, RoutedEventArgs e) => await PickFidelityFxFolderAsync();

    private void ResetFidelityFxDir_Click(object? sender, RoutedEventArgs e)
    {
        _macSettings.FidelityFxDir = "";
        _macSettings.Save();
        UpdateFidelityFxDirBox();
    }

    private void UpdateToolkitDmgBox()
    {
        ToolkitDmgBox.Text = string.IsNullOrWhiteSpace(_macSettings.ToolkitDmg) ? "Downloads (default)" : _macSettings.ToolkitDmg;
        Prerequisites.ToolkitDmg = _macSettings.ToolkitDmg;
    }

    internal async Task PickToolkitDmgAsync()
    {
        var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        if (await PickFilePath("Select Apple's Game Porting Toolkit .dmg", Directory.Exists(downloads) ? downloads : null) is not { } file) return;
        if (!file.EndsWith(".dmg", StringComparison.OrdinalIgnoreCase))
        {
            Log("[!] Choose Apple's Game Porting Toolkit .dmg file.");
            return;
        }
        _macSettings.ToolkitDmg = file;
        _macSettings.Save();
        UpdateToolkitDmgBox();
    }

    private async void BrowseToolkitDmg_Click(object? sender, RoutedEventArgs e) => await PickToolkitDmgAsync();

    private void ResetToolkitDmg_Click(object? sender, RoutedEventArgs e)
    {
        _macSettings.ToolkitDmg = "";
        _macSettings.Save();
        UpdateToolkitDmgBox();
    }

    private async void BrowseCustomCacheDir_Click(object? sender, RoutedEventArgs e)
    {
        if (await PickFolderPath("Select Custom Pipeline / Shader Cache Directory") is not { } folder) return;
        _config.CustomCacheDir = folder;
        RunnerService.CustomCacheRoot = folder;
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        await RefreshStorageAsync();
    }

    private async void ResetCustomCacheDir_Click(object? sender, RoutedEventArgs e)
    {
        _config.CustomCacheDir = "";
        RunnerService.CustomCacheRoot = "";
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        await RefreshStorageAsync();
    }

    private async void CoolStart_Click(object? sender, RoutedEventArgs e)
    {
        var yes = await MessageDialog.ShowAsync(this, MacLocalizer.T("Start Over"),
            MacLocalizer.T("This deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings. It cannot be undone.\n\nStart over?"),
            yesNo: true);
        if (!yes) return;

        try
        {
            using (BeginActivity("Starting over"))
                CoolStartReset();
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Start Over"), MacLocalizer.T("Done. The launcher is as on a first start."));
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Error", "Cool Start failed: " + ex.Message);
        }
    }

    /// <summary>
    /// Deletes the launcher's own folders, the runners it installed and the default shader cache, and resets
    /// the folder settings. Folders the user picked (custom runners / cache folder) are kept: only the
    /// "sources" folder the launcher created inside a custom runners folder is deleted.
    /// </summary>
    internal void CoolStartReset()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dirsToDelete = new List<string>
        {
            Paths.Root,
            MacPaths.DefaultRunnersRoot,             // the launcher's own runners folder
            Path.Combine(localAppData, "victory"),   // default pipeline cache (victory/cache) and its settings
            Path.Combine(localAppData, "xcl")
        };
        if (!string.IsNullOrWhiteSpace(_config.CustomRunnersDir))
            dirsToDelete.Add(Path.Combine(_config.CustomRunnersDir, "sources"));

        foreach (var dir in dirsToDelete.Distinct(StringComparer.Ordinal))
            if (Directory.Exists(dir)) RunnerService.DeleteDirectorySafe(dir);

        _config.InstalledVersions.Clear();
        _config.CustomRunnersDir = "";
        _config.CustomCacheDir = "";
        RunnerService.CustomRunnersRoot = RunnersRoot("");
        RunnerService.CustomCacheRoot = "";
        _configService.Save(_config);

        // mac-settings.json was in the deleted folder; forget what this window still holds of it.
        _macSettings.Upscaler.Clear();
        _macSettings.FidelityFxDir = "";
        _macSettings.ToolkitDmg = "";
        UpdateUpscalerState();
        UpdateMemoryState();
        UpdateRayTracingState();
        UpdateFidelityFxDirBox();
        UpdateToolkitDmgBox();

        AfterRunnersRootChanged();
    }

    // ---- Runners page ----------------------------------------------------------------------------------------

    /// <summary>The runner's repository as a web address (without ".git"), or null if it is not a valid
    /// http(s) address, e.g. a Custom Runner URL saved without "https://".</summary>
    internal static Uri? RunnerRepoUri(string? gitUrl)
    {
        var url = (gitUrl ?? "").Trim();
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri
            : null;
    }

    private async void OpenRunnerGithub_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not RunnerProfile profile) return;
        if (string.IsNullOrWhiteSpace(profile.GitUrl))
        {
            await MessageDialog.ShowAsync(this, "Runners", "No GitHub URL is set for this runner yet.");
            return;
        }
        if (RunnerRepoUri(profile.GitUrl) is not { } uri)
        {
            await MessageDialog.ShowAsync(this, "Runners",
                $"\"{profile.GitUrl}\" is not a web address. Set it in Settings > Custom Runners, starting with https://");
            return;
        }
        try
        {
            if (!await Launcher.LaunchUriAsync(uri))
                await MessageDialog.ShowAsync(this, "Error", "Could not open the browser for " + uri);
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Error", "Could not open browser: " + ex.Message);
        }
    }
}
