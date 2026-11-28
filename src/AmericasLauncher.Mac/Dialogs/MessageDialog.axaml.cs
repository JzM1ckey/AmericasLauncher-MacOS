// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AmericasLauncher.Dialogs;

/// <summary>Replacement for WPF's MessageBox.Show: an OK or Yes/No dialog over a window.</summary>
public partial class MessageDialog : Window
{
    public MessageDialog() => AvaloniaXamlLoader.Load(this);

    /// <summary>Shows the dialog; true when OK / Yes was pressed.</summary>
    public static Task<bool> ShowAsync(Window owner, string title, string text, bool yesNo = false) =>
        Create(title, text, yesNo).ShowDialog<bool>(owner);

    /// <summary>The dialog without showing it (e.g. as the only window when the launcher cannot start).</summary>
    public static MessageDialog Create(string title, string text, bool yesNo = false)
    {
        var dlg = new MessageDialog { Title = title };
        dlg.FindControl<SelectableTextBlock>("MessageText")!.Text = text;
        var ok = dlg.FindControl<Button>("OkButton")!;
        var no = dlg.FindControl<Button>("NoButton")!;
        if (yesNo) { ok.Content = "Yes"; no.IsVisible = true; }
        ok.Click += (_, _) => dlg.Close(true);
        no.Click += (_, _) => dlg.Close(false);
        return dlg;
    }
}
