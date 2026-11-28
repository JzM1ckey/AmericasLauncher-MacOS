// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Data.Converters;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>Value converters used by MainWindow.axaml.</summary>
public static class Converters
{
    /// <summary>True when the runner is on disk (any state but NotInstalled): shows the card's gear.</summary>
    public static readonly FuncValueConverter<RunnerHealthState, bool> IsInstalled =
        new(state => state != RunnerHealthState.NotInstalled);
}
