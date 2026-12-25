// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Interactivity;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Port Status page: progress of the Apple Silicon runners (MacPortStatusService).</summary>
public partial class MainWindow
{
    private readonly Mac.MacPortStatusService _portStatus = new();
    private bool _portLoadedOnce;

    /// <summary>On opening: puts the runner cards in the order of MetalWatch's newest scores. Without an answer the
    /// order stays as it was.</summary>
    private async Task RefreshRunnerOrderAsync()
    {
        try { if (await _portStatus.FetchScoresAsync() is { } scores) ApplyRunnerScores(scores); }
        catch (Exception ex) { LauncherUpdateService.LogProblem("runner order: " + ex.Message); }
    }

    private bool _reorderingRunners;

    /// <summary>Saves <paramref name="scores"/> and shows the runners in their order; the selected runner and the
    /// open page stay.</summary>
    internal void ApplyRunnerScores(IReadOnlyDictionary<string, double> scores)
    {
        Mac.MacRunnerOrder.Save(scores);
        var sorted = Mac.MacRunnerOrder.Sort(_catalog.Profiles, scores);
        if (sorted.SequenceEqual(_profiles)) return;
        var selected = Selected;
        _profiles = _launchProfiles = sorted;   // a new list: a running loop keeps the old one
        _reorderingRunners = true;
        try
        {
            RunnerBox.ItemsSource = _launchProfiles;
            RunnerBox.SelectedItem = selected;
        }
        finally { _reorderingRunners = false; }
        RunnersDirectoryList.ItemsSource = _launchProfiles;
        RebuildRunnerNav();
        if (!_foldersBusy) RefreshFoldersPage();
    }

    private async void PortRefresh_Click(object? sender, RoutedEventArgs e) => await LoadPortStatusAsync();

    private async Task LoadPortStatusAsync()
    {
        PortRefreshButton.IsEnabled = false;
        PortUpdatedText.Text = "Loading...";
        try
        {
            var report = await _portStatus.FetchAsync();
            if (_portStatus.Scores is { } scores) ApplyRunnerScores(scores);
            PortUpdatedText.Text = string.IsNullOrWhiteSpace(report.UpdatedAt) ? "Updated" : $"Updated: {report.UpdatedAt}";
            PortLeaderNameText.Text = report.LeaderName;
            PortLeaderRepoText.Text = report.LeaderRepo;
            PortOverallScoreText.Text = report.LeaderGrade is { Length: > 0 } g
                ? $"{report.LeaderScore:0.0} {g}" : $"{report.LeaderScore:0.0}";
            PortTop3Text.Text = $"Top 3 avg: {report.Top3Average:0.0} · Reached: {report.ReachedLabel}";
            PortOverallProgressBar.Value = report.LeaderScore;
            PortMilestonesList.ItemsSource = report.Milestones;
            PortStoryText.Text = report.StoryLabel;
            PortRenderText.Text = report.RenderLabel;
            PortPerfText.Text = $"{report.Fps:0.#} FPS";
            PortStabilityText.Text = report.StabilityLabel;
            PortChangesList.ItemsSource = report.Changes;
            PortRunnersList.ItemsSource = _portStatus.Runners.Select((r, i) => r with { Rank = i + 1 }).ToList();
        }
        catch (Exception ex)
        {
            PortUpdatedText.Text = "Failed to load: " + ex.Message;
        }
        finally
        {
            PortRefreshButton.IsEnabled = true;
        }
    }
}
