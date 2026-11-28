// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Media;

namespace AmericasLauncher.Tests;

public class StyleTests
{
    private static T Styled<T>(T control) where T : Control
    {
        var w = new Window { Content = control };
        w.Show();
        return control;
    }

    [AvaloniaFact]
    public void PatriotBlueButton_HasPatriotBlueBackground()
    {
        var b = Styled(new Button { Content = "Install", Classes = { "patriot-blue-button" } });
        Assert.Equal(Color.Parse("#1E40AF"), ((ISolidColorBrush)b.Background!).Color);
        Assert.Equal(Color.Parse("#3B82F6"), ((ISolidColorBrush)b.BorderBrush!).Color);
    }

    [AvaloniaFact]
    public void PatriotRedButton_OverridesBlueBase()
    {
        var b = Styled(new Button { Content = "Launch", Classes = { "patriot-blue-button", "patriot-red-button" } });
        Assert.Equal(Color.Parse("#B91C1C"), ((ISolidColorBrush)b.Background!).Color);
    }

    [AvaloniaFact]
    public void SwitchToggle_ShowsOnWhenChecked_AndNaWhenDisabled()
    {
        var t = Styled(new ToggleButton { Classes = { "switch-toggle" } });
        Assert.Equal("OFF", t.Content);
        t.IsChecked = true;
        Assert.Equal("ON", t.Content);
        t.IsEnabled = false;
        Assert.Equal("N/A", t.Content);
    }

    [AvaloniaFact]
    public void FieldLabel_IsSmallBoldSlate()
    {
        var l = Styled(new TextBlock { Text = "GAME FOLDER", Classes = { "field-label" } });
        Assert.Equal(11, l.FontSize);
        Assert.Equal(FontWeight.Bold, l.FontWeight);
    }
}
