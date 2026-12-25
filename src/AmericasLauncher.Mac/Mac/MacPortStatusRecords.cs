// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

// The Mac Port Status report. These were the shared PortStatusService's records until the original launcher
// moved its Port Status to PortWatch Lab (v2.0.6); the Mac keeps them for MetalWatch-VI.

public sealed record PortMilestone(string Key, string Label, double Threshold, bool Reached);

public sealed record PortChangeItem(string Date, string Kind, string Text);

public sealed record PortStatusReport(
    string UpdatedAt,
    string LeaderName,
    string LeaderRepo,
    double LeaderScore,
    string LeaderGrade,
    double Top3Average,
    string ReachedLabel,
    string StoryLabel,
    string RenderLabel,
    double Fps,
    string StabilityLabel,
    List<PortMilestone> Milestones,
    List<PortChangeItem> Changes);
