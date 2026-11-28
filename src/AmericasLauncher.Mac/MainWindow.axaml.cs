// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The launcher window (port of the WPF MainWindow). This file holds setup and navigation;
/// each page's code lives in MainWindow.&lt;Page&gt;.cs.
/// </summary>
public partial class MainWindow : Window
{
    private readonly ConfigService _configService = new();
    private readonly AppConfig _config;

    public MainWindow()
    {
        InitializeComponent();

        // The version always comes from the assembly (csproj / release tag), never from hard-coded text.
        var version = LauncherUpdateService.CurrentVersionString;
        TitleBarText.Text = Title;
        SidebarVersionText.Text = $"v{version}";

        _config = _configService.Load();
    }

    /// <summary>Opens a page by its view name (e.g. "SettingsView").</summary>
    public void ShowPage(string viewName)
    {
        var button = viewName switch
        {
            "HomeView" => HomeNavButton,
            "LaunchView" => LaunchNavButton,
            "PortStatusView" => PortStatusNavButton,
            "RunnersView" => RunnersNavButton,
            "SettingsView" => SettingsNavButton,
            _ => throw new ArgumentException($"Unknown page '{viewName}'.", nameof(viewName))
        };
        button.IsChecked = true;
    }

    private void Nav_Checked(object? sender, RoutedEventArgs e)
    {
        // Unchecking the previous page raises this too; act only on the newly checked one. The
        // previous button is still checked at this moment, so the page follows the sender.
        if (sender is not RadioButton { IsChecked: true } checkedButton) return;
        if (LaunchView == null || HomeView == null || PortStatusView == null || RunnersView == null || SettingsView == null) return;

        HomeView.IsVisible = checkedButton == HomeNavButton;
        LaunchView.IsVisible = checkedButton == LaunchNavButton;
        PortStatusView.IsVisible = checkedButton == PortStatusNavButton;
        RunnersView.IsVisible = checkedButton == RunnersNavButton;
        SettingsView.IsVisible = checkedButton == SettingsNavButton;
    }
}
