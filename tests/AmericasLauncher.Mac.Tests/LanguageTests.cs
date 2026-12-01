// SPDX-License-Identifier: GPL-2.0-only
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

/// <summary>v2.0.1 on the Mac: the interface in English, Ukrainian or Russian (MacLocalizer), picked under the
/// version in the sidebar and kept in the config.</summary>
public class LanguageTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    /// <summary>The text of a sidebar button (its content is an icon beside a TextBlock).</summary>
    private static string NavText(MainWindow w, string name) =>
        ((StackPanel)w.FindControl<RadioButton>(name)!.Content!).Children.OfType<TextBlock>().Last().Text!;

    [Fact]
    public void Exact_Text_And_Patterns_Are_Translated()
    {
        Assert.Equal("Головна", MacLocalizer.T("Home", MacLocalizer.Ukrainian));
        Assert.Equal("Главная", MacLocalizer.T("Home", MacLocalizer.Russian));
        Assert.Equal("Home", MacLocalizer.T("Home", MacLocalizer.English));
        Assert.Equal("Доступне оновлення: mac-2.0.2 (поточна: v2.0.1).",
            MacLocalizer.T("Update available: mac-2.0.2 (current: v2.0.1).", MacLocalizer.Ukrainian));
        Assert.Equal("  Оновити  ", MacLocalizer.T("  Update  ", MacLocalizer.Ukrainian));
        Assert.Equal("Something new", MacLocalizer.T("Something new", MacLocalizer.Ukrainian));   // no translation: as it is
    }

    [Fact]
    public void Every_Ukrainian_Line_Has_A_Russian_One()
    {
        static HashSet<string> Keys(string field)
        {
            var data = (string)typeof(MacLocalizer).GetField(field, BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
            return data.Split('\n').Where(l => l.Contains(" ||| ") && !l.StartsWith('#')).Select(l => l[..l.IndexOf(" ||| ", StringComparison.Ordinal)]).ToHashSet();
        }
        Assert.Equal(Keys("UkData").Order(), Keys("RuData").Order());
    }

    [AvaloniaFact]
    public void Picking_Ukrainian_Translates_The_Window_And_English_Restores_It()
    {
        var w = Open();
        var box = w.FindControl<ComboBox>("LanguageBox")!;
        Assert.Equal(["English", "Українська", "Русский"], box.Items.Cast<string>());
        Assert.Equal(0, box.SelectedIndex);
        Assert.Equal("Home", NavText(w, "HomeNavButton"));

        box.SelectedIndex = 1;
        Assert.Equal("Головна", NavText(w, "HomeNavButton"));
        Assert.Equal("Налаштування", NavText(w, "SettingsNavButton"));
        Assert.Contains("\"Language\": \"uk\"", File.ReadAllText(Services.Paths.ConfigFile));

        box.SelectedIndex = 0;
        Assert.Equal("Home", NavText(w, "HomeNavButton"));
        w.Close();
    }

    [AvaloniaFact]
    public void The_Saved_Language_Is_Used_At_Start()
    {
        var w = Open("""{ "Language": "ru" }""");
        Assert.Equal(2, w.FindControl<ComboBox>("LanguageBox")!.SelectedIndex);
        Assert.Equal("Главная", NavText(w, "HomeNavButton"));
        w.FindControl<ComboBox>("LanguageBox")!.SelectedIndex = 0;   // back to English for the other tests
        w.Close();
    }
}
