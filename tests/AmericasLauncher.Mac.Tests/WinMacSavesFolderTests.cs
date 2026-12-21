// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

/// <summary>WinMac keeps its data outside the Wine prefix (tools/macos/saves-folder.sh): the launcher must look there.</summary>
public class WinMacSavesFolderTests
{
    private static string NewDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "winmac-saves-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    [Fact]
    public void WinMac_With_The_Saves_Folder_Script_Uses_The_Shared_Folder()
    {
        var root = NewDir();
        try
        {
            var source = Path.Combine(root, "winmac");
            Directory.CreateDirectory(Path.Combine(source, "tools", "macos"));
            File.WriteAllText(Path.Combine(source, "tools", "macos", "saves-folder.sh"), "");
            var prefix = Path.Combine(source, "target", "wineprefix-play");
            Directory.CreateDirectory(Path.Combine(prefix, "drive_c", "users", "crossover", "AppData", "Local", "winmac", "data", "7952987A"));
            var support = Path.Combine(root, "support");
            var saves = Path.Combine(support, "Saves", "7952987A", "saves");
            Directory.CreateDirectory(saves);

            var data = MacVictoryFolders.DataFolder(source, prefix, "winmac", support);
            Assert.Equal(Path.Combine(support, "Saves"), data);
            Assert.Equal(saves, MacVictoryFolders.FindSavesIn(data));

            // A folder picked with `saves-folder.sh set` is recorded in the pointer file.
            var other = Path.Combine(root, "elsewhere");
            Directory.CreateDirectory(other);
            File.WriteAllText(Path.Combine(support, "saves-folder"), other + "\n");
            Assert.Equal(other, MacVictoryFolders.DataFolder(source, prefix, "winmac", support));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void Palmera_Keeps_Its_Data_In_A_Palmera_Folder()
    {
        var root = NewDir();
        try
        {
            var prefix = Path.Combine(root, "wineprefix");
            var data = Path.Combine(prefix, "drive_c", "users", "crossover", "AppData", "Local", "palmera", "data");
            Directory.CreateDirectory(Path.Combine(data, "7952987A", "saves"));
            Assert.Equal(data, MacVictoryFolders.DataFolder(Path.Combine(root, "palmera"), prefix, "palmera"));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void Runners_Without_A_Wine_Prefix_Have_Their_Own_Data_Folders()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var source = Path.Combine(Path.GetTempPath(), "larp-macos");
        Assert.Equal(Path.Combine(source, "user", "data"), MacVictoryFolders.DataFolder(source, "", "larp-macos"));
        if (Environment.GetEnvironmentVariable("LARP_MACOS_HOME") is not { Length: > 0 })
            Assert.Equal(Path.Combine(home, ".cache", "vodka-macos", "data"), MacVictoryFolders.DataFolder(source, "", "vodka-macos"));
        if (Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is not { Length: > 0 })
            Assert.Equal(Path.Combine(home, ".cache", "baremetal", "data"), MacVictoryFolders.DataFolder(source, "", "baremetalvi"));
        Assert.Null(MacVictoryFolders.DataFolder(source, "", "something-else"));
    }

    [Fact]
    public void Runners_Without_The_Script_Keep_The_Prefix_Folder()
    {
        var root = NewDir();
        try
        {
            var source = Path.Combine(root, "winmac-16gb");
            var prefix = Path.Combine(source, "target", "wineprefix-play");
            var inPrefix = Path.Combine(prefix, "drive_c", "users", "crossover", "AppData", "Local", "winmac", "data");
            Directory.CreateDirectory(inPrefix);
            var support = Path.Combine(root, "support");
            Directory.CreateDirectory(Path.Combine(support, "Saves"));

            Assert.Equal(inPrefix, MacVictoryFolders.DataFolder(source, prefix, "winmac-16gb", support));
        }
        finally { Directory.Delete(root, true); }
    }
}
