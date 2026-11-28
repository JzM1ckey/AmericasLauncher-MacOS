// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Interactivity;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace AmericasLauncher;

/// <summary>Home page (release notes) and the release-notes toast shown after an update.</summary>
public partial class MainWindow
{
    private bool _releaseNotesLoaded;
    private DispatcherTimer? _toastTimer;

    /// <summary>Lists every embedded release note, newest first, with the markdown reduced to plain text.</summary>
    private void LoadReleaseNotes()
    {
        if (_releaseNotesLoaded) return;
        _releaseNotesLoaded = true;
        try
        {
            var asm = typeof(MainWindow).Assembly;
            var notes = asm.GetManifestResourceNames()
                .Where(n => n.StartsWith("relnotes/", StringComparison.Ordinal) && n.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                .Select(n =>
                {
                    var tag = Path.GetFileNameWithoutExtension(n["relnotes/".Length..]);
                    Version.TryParse(tag.TrimStart('v', 'V'), out var v);
                    return (Name: n, Tag: tag, Version: v ?? new Version(0, 0));
                })
                .OrderByDescending(n => n.Version)
                .ToList();

            foreach (var note in notes)
            {
                using var stream = asm.GetManifestResourceStream(note.Name);
                if (stream == null) continue;
                using var reader = new StreamReader(stream);
                var lines = new List<string>();
                foreach (var raw in reader.ReadToEnd().Split('\n'))
                {
                    var line = raw.TrimEnd('\r');
                    if (line.StartsWith("Installation:", StringComparison.OrdinalIgnoreCase) ||
                        line.StartsWith("Disclaimer:", StringComparison.OrdinalIgnoreCase) ||
                        line.StartsWith("What's new", StringComparison.OrdinalIgnoreCase)) continue;
                    line = line.Replace("**", "").Replace("`", "");
                    var trimmed = line.TrimStart();
                    if (trimmed.StartsWith("- "))
                        line = new string(' ', line.Length - trimmed.Length) + "•  " + trimmed[2..];
                    lines.Add(line);
                }
                var body = string.Join(Environment.NewLine, lines).Trim();

                ReleaseNotesPanel.Children.Add(new TextBlock
                {
                    Text = note.Tag,
                    FontSize = 15,
                    FontWeight = FontWeight.Bold,
                    Foreground = Brush.Parse("#F8FAFC"),
                    Margin = new Avalonia.Thickness(0, 10, 0, 4),
                    Classes = { "release-title" }
                });
                ReleaseNotesPanel.Children.Add(new TextBlock
                {
                    Text = body,
                    FontSize = 12.5,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = Brush.Parse("#CBD5E1"),
                    Classes = { "release-body" }
                });
            }
        }
        catch { /* release notes are optional */ }
    }

    private void ShowReleaseNoteToast(string version, string notes)
    {
        ToastVersionText.Text = $"Updated to {version}";
        ToastNotesText.Text = notes;
        ReleaseNoteToast.IsVisible = true;
        ToastCountdownText.Text = "";
        _toastTimer?.Stop();
        _toastTimer = null;
    }

    private void CloseToast()
    {
        _toastTimer?.Stop();
        _toastTimer = null;
        ReleaseNoteToast.IsVisible = false;
    }

    private void ToastClose_Click(object? sender, RoutedEventArgs e) => CloseToast();

    /// <summary>Shows the notes of the update that was just installed, once.</summary>
    private void ShowPendingUpdateNotes()
    {
        if (string.IsNullOrWhiteSpace(_config.PendingUpdateNotes)) return;
        ShowReleaseNoteToast(_config.PendingUpdateVersion ?? "New Version", _config.PendingUpdateNotes);
        _config.PendingUpdateNotes = null;
        _config.PendingUpdateVersion = null;
        _configService.Save(_config);
    }
}
