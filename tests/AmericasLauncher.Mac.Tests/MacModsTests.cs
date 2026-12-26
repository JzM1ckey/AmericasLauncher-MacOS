// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher.Tests;

/// <summary>The mods folders: adding, turning off, and how each runner's loader is pointed at them.</summary>
public class MacModsTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("al-mods-").FullName;
    private readonly RunnerProfile _winmac = Profile("winmac");
    private readonly RunnerProfile _vodka = Profile("vodka-macos");
    private readonly List<string> _log = new();

    public MacModsTests() => Clean();
    public void Dispose() { Clean(); Directory.Delete(_dir, true); }

    private void Clean()
    {
        foreach (var p in new[] { _winmac, _vodka })
            if (Directory.Exists(MacMods.FolderOf(p))) Directory.Delete(MacMods.FolderOf(p), true);
    }

    private static RunnerProfile Profile(string id) => MacRunnerCatalog.Load().Profiles.First(p => p.Id == id);

    private string Source(string name, string text)
    {
        var f = Path.Combine(_dir, name);
        File.WriteAllText(f, text);
        return f;
    }

    /// <summary>The smallest headers of a Windows DLL for the given processor.</summary>
    private string Dll(string name, ushort machine = 0x8664)
    {
        var b = new byte[0x200];
        b[0] = (byte)'M'; b[1] = (byte)'Z'; b[0x3C] = 0x40;
        b[0x40] = (byte)'P'; b[0x41] = (byte)'E';
        BitConverter.GetBytes(machine).CopyTo(b, 0x44);
        BitConverter.GetBytes((ushort)0xF0).CopyTo(b, 0x54);     // optional header size
        BitConverter.GetBytes((ushort)0x2022).CopyTo(b, 0x56);   // a DLL
        BitConverter.GetBytes((ushort)0x20B).CopyTo(b, 0x58);    // PE32+
        BitConverter.GetBytes(16).CopyTo(b, 0x58 + 108);
        var f = Path.Combine(_dir, name);
        File.WriteAllBytes(f, b);
        return f;
    }

    [Fact]
    public void Only_Runners_With_A_Loader_Take_Mods() =>
        Assert.Equal(["vodka-macos", "winmac"], MacRunnerCatalog.Load().Profiles.Where(MacMods.Supports).Select(p => p.Id).Order());

    [Fact]
    public void Add_Keeps_Settings_And_The_Off_State_And_Refuses_Other_Files()
    {
        Assert.Empty(MacMods.Add(_winmac, [Dll("a.dll"), Dll("B.ASI"), Source("a.ini", "mine")]));
        Assert.Equal(["a.dll", "B.ASI"], MacMods.List(_winmac).Select(m => m.Name));
        MacMods.SetOn(MacMods.List(_winmac)[0], false);

        var problems = MacMods.Add(_winmac, [Dll("a.dll"), Source("a.ini", "new"), Source("page.dll", "<html>"), Dll("x86.dll", 0x14C)]);
        Assert.Equal(["a.ini: already there, kept as it is.", "page.dll: not a 64-bit Windows mod.", "x86.dll: not a 64-bit Windows mod."], problems);
        Assert.Equal("mine", File.ReadAllText(Path.Combine(MacMods.FolderOf(_winmac), "a.ini")));
        Assert.Equal([false, true], MacMods.List(_winmac).Select(m => m.On));
        Assert.False(File.Exists(Path.Combine(MacMods.FolderOf(_winmac), "a.dll")));

        MacMods.SetOn(MacMods.List(_winmac)[0], true);
        Assert.True(File.Exists(Path.Combine(MacMods.FolderOf(_winmac), "a.dll")));
    }

    [Fact]
    public void A_Start_Names_The_Folder_Only_While_A_Mod_Is_On_And_The_Player_Did_Not()
    {
        var env = new Dictionary<string, string?>();
        MacMods.Prepare(_winmac, env, false, [], _log.Add);
        Assert.Empty(env);
        MacMods.Add(_winmac, [Dll("a.dll")]);
        MacMods.Prepare(_winmac, env, false, [], _log.Add);
        Assert.Equal("Z:" + MacMods.FolderOf(_winmac).Replace('/', '\\'), env["WINMAC_MODS_DIR"]);
        Assert.Equal("Mods: a.dll", Assert.Single(_log));

        env["WINMAC_MODS_DIR"] = "Z:\\mine";
        MacMods.Prepare(_winmac, env, false, [], _log.Add);
        Assert.Equal("Z:\\mine", env["WINMAC_MODS_DIR"]);

        env.Clear();
        MacMods.SetOn(MacMods.List(_winmac)[0], false);
        MacMods.Prepare(_winmac, env, false, [], _log.Add);
        Assert.Empty(env);
    }

    [Theory]
    [InlineData("--play", "crossarch-ec")]
    [InlineData("--play --series-x", "crossarch-ec-x1080")]
    [InlineData("--play --no-arm64ec", "crossarch")]
    public void Vodka_CrossArch_Gets_A_Link_And_The_Players_Own_Folder_Is_Kept(string args, string variant)
    {
        MacMods.Add(_vodka, [Dll("a.asi")]);
        var env = new Dictionary<string, string?> { ["LARP_MACOS_HOME"] = _dir };
        var link = Path.Combine(_dir, "translator-comparison", ".play", variant, "bin", "mods");
        MacMods.Prepare(_vodka, env, true, args.Split(' '), _log.Add);
        MacMods.Prepare(_vodka, env, true, args.Split(' '), _log.Add);
        Assert.True(File.Exists(Path.Combine(link, "a.asi")));

        File.Delete(link);
        Directory.CreateDirectory(link);
        env.Remove("LARP_MODS_DIR");
        MacMods.Prepare(_vodka, env, true, args.Split(' '), _log.Add);
        Assert.Null(new DirectoryInfo(link).LinkTarget);
        Assert.StartsWith("[!] Mods:", _log[^1]);
    }

    /// <summary>The page's switch and Remove, pressed as a player would. With SCREENSHOT_DIR set it also takes a picture.</summary>
    [AvaloniaFact]
    public void The_Page_Turns_A_Mod_Off_And_Removes_It()
    {
        MacMods.Add(_winmac, [Dll("ScriptHook.dll"), Dll("Trainer.asi")]);
        TestAppBuilder.ResetConfig("""{"Language":"uk"}""");
        var w = new MainWindow();
        w.Show();
        try
        {
            w.ShowPage("ModsView");
            Dispatcher.UIThread.RunJobs();
            var panel = w.FindControl<StackPanel>("ModsPanel")!;
            panel.GetVisualDescendants().OfType<ToggleButton>().Last().IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([true, false], MacMods.List(_winmac).Select(m => m.On));
            Assert.Equal([true, false], panel.GetVisualDescendants().OfType<ToggleButton>().Select(t => t.IsChecked == true));
            Assert.Contains(panel.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Додати моди...");
            if (Environment.GetEnvironmentVariable("SCREENSHOT_DIR") is { Length: > 0 } dir)
#pragma warning disable CS0618
                w.CaptureRenderedFrame()!.Save(Path.Combine(dir, "ModsViewUk.png"));
#pragma warning restore CS0618

            panel.GetVisualDescendants().OfType<Button>().Last(b => b.Classes.Contains("row-action"))
                .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(2, MacMods.List(_winmac).Count);   // nothing goes before the answer
            var ask = w.OwnedWindows.OfType<MessageDialog>().Single();
            ask.FindControl<Button>("OkButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("ScriptHook.dll", Assert.Single(MacMods.List(_winmac)).Name);
        }
        finally { w.Close(); TestAppBuilder.ResetConfig(); }
    }
}
