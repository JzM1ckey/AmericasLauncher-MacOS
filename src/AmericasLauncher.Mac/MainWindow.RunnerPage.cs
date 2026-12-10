// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The runner pages, as the Windows launcher's sub-pages of Launch (└── CNF, └── ReVIctory, ...): every installed
/// runner has a line under Launch in the sidebar, and its page has 1. Get the runner, 2. Play, 3. Game settings
/// and the log. Its buttons are the Launch page's own (bound to their text and state, calling the same handlers),
/// so both pages always agree; opening a runner's page selects it on the Launch page.
/// </summary>
public partial class MainWindow
{
    /// <summary>The runner ids that have a line in the sidebar now, in order.</summary>
    private List<string> _runnerNavIds = [];

    private void InitRunnerPages()
    {
        foreach (var p in _profiles)
            p.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(RunnerProfile.HealthState))
                    Dispatcher.UIThread.Post(RebuildRunnerNav);
            };
        RunnerPageLog.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty) RunnerPageLog.CaretIndex = RunnerPageLog.Text?.Length ?? 0;
        };
        RebuildRunnerNav();
    }

    /// <summary>One line under Launch for each installed runner; the open page stays open.</summary>
    internal void RebuildRunnerNav()
    {
        var installed = VisibleRunners.Where(p => _catalog.IsInstalled(p)).ToList();
        var ids = installed.Select(p => p.Id).ToList();
        if (ids.SequenceEqual(_runnerNavIds)) return;
        _runnerNavIds = ids;
        var open = RunnerNavPanel.Children.OfType<RadioButton>().FirstOrDefault(r => r.IsChecked == true)?.Tag as string;
        RunnerNavPanel.Children.Clear();
        foreach (var p in installed)
        {
            var line = new RadioButton { GroupName = "Nav", Tag = p.Id, Height = 30, FontSize = 13, Margin = new Avalonia.Thickness(8, 0, 0, 0) };
            line.Classes.Add("nav-radio");
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            var branch = new TextBlock { Text = "└──", FontFamily = new Avalonia.Media.FontFamily("Menlo"), FontSize = 11,
                Foreground = Avalonia.Media.Brush.Parse("#64748B"), Margin = new Avalonia.Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
            branch.Classes.Add("nav-icon");
            content.Children.Add(branch);
            content.Children.Add(new TextBlock { Text = p.Name, VerticalAlignment = VerticalAlignment.Center, TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis });
            line.Content = content;
            line.IsCheckedChanged += Nav_Checked;
            RunnerNavPanel.Children.Add(line);
            if (p.Id == open) line.IsChecked = true;
        }
        if (open != null && !ids.Contains(open)) ShowPage("LaunchView");   // its runner was removed
    }

    /// <summary>Fills the runner page for <paramref name="id"/> and selects that runner.</summary>
    private void OpenRunnerPage(string id)
    {
        if (VisibleRunners.FirstOrDefault(p => p.Id == id) is not { } profile) return;
        if (!ReferenceEquals(RunnerBox.SelectedItem, profile)) RunnerBox.SelectedItem = profile;
        RunnerPageTitle.Text = profile.Name;
        RunnerPageDescription.Text = MacLocalizer.T(profile.Notes ?? "");
        RunnerPageGitHubButton.IsVisible = !string.IsNullOrWhiteSpace(profile.GitUrl);
        RunnerPageF10Hint.IsVisible = MacGameSettings.For(profile).Count > 0;
        RunnerPageLog.CaretIndex = RunnerPageLog.Text?.Length ?? 0;
    }

    private void RunnerPageGitHub_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is { GitUrl: { Length: > 0 } url }) OpenUrl(url);
    }

    private void RunnerPageFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is { } p) OpenInFinder(RunnerService.SourceDir(p));
    }

    private void RunnerPageLaunchOptions_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is { } p) OpenRunnerSettings_Click(new Button { Tag = p }, e);
    }
}
