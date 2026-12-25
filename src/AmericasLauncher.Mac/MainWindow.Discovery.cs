// SPDX-License-Identifier: GPL-3.0-only
using AmericasLauncher.Mac;
using AmericasLauncher.Dialogs;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher;

public partial class MainWindow
{
    private async void HomeScan_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchCts != null || _installCts != null) return;
        var folder = await ShowFolderPickerAsync("Scan this folder and its subfolders for games, runners and multiplayer files");
        if (folder == null) return;
        HomeScan.IsEnabled = false;
        try
        {
            var layouts = _profiles.Where(p => !p.Id.StartsWith("custom", StringComparison.Ordinal))
                .Select(p => new FolderDiscovery.Layout(p.Id, p.Exe, _catalog.Extras(p).BuiltFile)).ToArray();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var scan = await Task.Run(() => FolderDiscovery.Scan(folder, layouts, timeout.Token));
            if (!IsVisible) return;
            var summary = $"{scan.Folders} folders checked" + (scan.Partial ? " · Some folders were skipped" : "");
            if (scan.Hits.Count == 0)
            {
                await MessageDialog.ShowAsync(this, "Scan a folder", summary + ". No matches. Try a more specific folder.");
                return;
            }
            var window = NewDialog("Scan results", 740, 490);
            var entries = new ListBox { Height = 255 };
            string Name(string id) => _profiles.First(p => p.Id == id).Name;
            entries.ItemsSource = scan.Hits.Select(h => h.Kind == "Runner" ? string.Join(" / ", h.Runners.Select(Name)) + "   ·   " + h.Path : h.Kind + "   ·   " + h.Path).ToArray();
            var variant = new ComboBox { MinWidth = 250, PlaceholderText = "Choose the runner variant" };
            var use = DialogButton("Use selected", true);
            var close = DialogButton("Cancel", false);
            var details = Txt("Select a result to see its full path.");
            details.MaxHeight = 58;
            details.TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis;
            void Refresh()
            {
                if (entries.SelectedIndex < 0) return;
                var hit = scan.Hits[entries.SelectedIndex];
                use.IsEnabled = hit.Kind != "Runner" || variant.SelectedIndex >= 0;
                use.Content = hit.Kind switch { "Game" => "Use game", "Runner" => "Add local folder", _ => "Show in Finder" };
            }
            variant.SelectionChanged += (_, _) => Refresh();
            entries.SelectionChanged += (_, _) =>
            {
                if (entries.SelectedIndex < 0) return;
                var hit = scan.Hits[entries.SelectedIndex];
                details.Text = hit.Path;
                ToolTip.SetTip(details, hit.Path);
                variant.IsVisible = hit.Runners.Length > 1;
                variant.ItemsSource = hit.Runners.Select(Name).ToArray();
                variant.SelectedIndex = hit.Runners.Length == 1 ? 0 : -1;
                Refresh();
            };
            entries.SelectedIndex = 0;
            use.Click += (_, _) => window.Close(true);
            close.Click += (_, _) => window.Close(false);
            window.Content = DialogLayout([Txt(summary), entries, details, variant], use, close);
            if (!await window.ShowDialog<bool>(this) || entries.SelectedIndex < 0 || _launchCts != null || _installCts != null) return;
            var pick = scan.Hits[entries.SelectedIndex];
            if (pick.Kind == "Game")
            {
                var parent = Path.GetDirectoryName(pick.Path)!;
                if (FolderDiscovery.Matches(parent, Path.GetFileName(pick.Path)))
                {
                    SetGameFolder(parent);
                    SetGameExe(pick.Path);
                }
            }
            else if (pick.Kind == "Runner" && variant.SelectedIndex >= 0)
            {
                var layout = layouts.Single(l => l.Id == pick.Runners[variant.SelectedIndex]);
                if (!FolderDiscovery.Matches(pick.Path, layout.Script) || !FolderDiscovery.Matches(pick.Path, layout.Binary)) return;
                if (await MessageDialog.ShowAsync(this, "Add local folder",
                    $"Use {pick.Path} for {Name(layout.Id)}? Only link trusted builds. Launching or updating can run scripts from this folder.", yesNo: true))
                    await AddLocalFolderAsync(_profiles.First(p => p.Id == layout.Id), pick.Path);
            }
            else
            {
                // Reveal the item instead of opening a potentially executable bundle.
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("/usr/bin/open")
                    { ArgumentList = { "-R", pick.Path }, UseShellExecute = false })?.Dispose();
            }
        }
        catch (OperationCanceledException) { if (IsVisible) await MessageDialog.ShowAsync(this, "Scan timed out", "Please select a smaller folder."); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        { if (IsVisible) await MessageDialog.ShowAsync(this, "Scan a folder", ex.Message); }
        finally { HomeScan.IsEnabled = true; }
    }
}
