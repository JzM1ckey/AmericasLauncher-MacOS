// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>Mods page: one card per runner that loads native mods, with its mods, their switches and Add mods.</summary>
public partial class MainWindow
{
    internal void RefreshModsPage()
    {
        ModsPanel.Children.Clear();
        foreach (var p in _launchProfiles.Where(MacMods.Supports)) ModsPanel.Children.Add(ModsCard(p));
        MacLocalizer.ApplyAll();   // now, not at its next tick: a switch would flash the page in English
    }

    private Border ModsCard(RunnerProfile p)
    {
        var stack = new StackPanel();
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(20, 16, 20, 16) };
        var title = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        title.Children.Add(CardTitle(p.Name));
        title.Children.Add(new TextBlock
        {
            Classes = { "card-note" }, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 16, 0),
            Text = !_catalog.IsInstalled(p) ? "Not installed yet. Its mods are used once it is."
                : p.Id == "winmac" ? "Script and gameplay mods. Mods that hook Direct3D 12 do not work with its Metal renderer."
                : "Loads mods with Rosetta 2 and CrossArch."
        });
        head.Children.Add(title);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        var open = new Button { Content = "Open folder", Classes = { "patriot-blue-button" }, Padding = new Thickness(16, 9) };
        open.Click += (_, _) => { Directory.CreateDirectory(MacMods.FolderOf(p)); OpenInFinder(MacMods.FolderOf(p)); };
        var add = new Button { Content = "Add mods...", Classes = { "patriot-blue-button", "patriot-red-button" }, Padding = new Thickness(18, 9) };
        add.Click += async (_, _) => await AddModsAsync(p);
        buttons.Children.Add(open);
        buttons.Children.Add(add);
        Grid.SetColumn(buttons, 1);
        head.Children.Add(buttons);
        stack.Children.Add(head);

        var mods = MacMods.List(p);
        if (mods.Count == 0)
        {
            stack.Children.Add(Divider());
            stack.Children.Add(new TextBlock { Text = "No mods yet.", Classes = { "card-note" }, Margin = new Thickness(20, 14, 20, 16) });
        }
        foreach (var mod in mods)
        {
            stack.Children.Add(Divider());
            stack.Children.Add(ModRow(p, mod));
        }
        var card = Card(stack);
        card.Margin = new Thickness(0, 0, 0, 16);
        return card;
    }

    private Grid ModRow(RunnerProfile p, MacMod mod)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Thickness(20, 10, 20, 10) };
        row.Children.Add(new TextBlock
        {
            Text = mod.Name, FontSize = 14, Foreground = Res(mod.On ? "Text.Heading" : "Text.Muted"),
            VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis
        });
        var remove = new Button { Content = "Remove", Classes = { "row-action" } };
        remove.Click += async (_, _) =>
        {
            if (!await MessageDialog.ShowAsync(this, MacLocalizer.T("Remove") + " " + mod.Name,
                    MacLocalizer.T("Delete this mod from the launcher's mods folder? The file you added it from stays."), yesNo: true)) return;
            await ChangeModsAsync(() => File.Delete(mod.File));
        };
        Grid.SetColumn(remove, 1);
        row.Children.Add(remove);
        var toggle = new ToggleButton
        {
            Classes = { "switch-toggle" }, IsChecked = mod.On, Content = "", VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(12, 0, 0, 0)
        };
        AutomationProperties.SetName(toggle, mod.Name);
        toggle.IsCheckedChanged += async (_, _) => await ChangeModsAsync(() => MacMods.SetOn(mod, toggle.IsChecked == true));
        Grid.SetColumn(toggle, 2);
        row.Children.Add(toggle);
        return row;
    }

    private async Task AddModsAsync(RunnerProfile p)
    {
        var picked = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = MacLocalizer.T("Choose the mod's files (.dll, .asi and its settings files)"), AllowMultiple = true
        });
        var files = picked.Select(f => f.TryGetLocalPath()).OfType<string>().ToList();
        if (files.Count == 0) return;
        var problems = new List<string>();
        await ChangeModsAsync(() => problems = MacMods.Add(p, files));
        if (problems.Count > 0)
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Some files were not added"), string.Join('\n', problems.Select(MacLocalizer.T)));
    }

    /// <summary>One change in a mods folder, then the page as the folder is now.</summary>
    private async Task ChangeModsAsync(Action change)
    {
        string? error = null;
        try { change(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error = ex.Message; }
        RefreshModsPage();
        if (error != null) await MessageDialog.ShowAsync(this, MacLocalizer.T("Mods"), error);
    }
}
