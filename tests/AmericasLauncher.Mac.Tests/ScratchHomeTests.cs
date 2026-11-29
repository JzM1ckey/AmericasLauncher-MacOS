// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Tests;

/// <summary>A plain test (no Avalonia app) may be the first to reach the launcher's paths: they must already be the scratch ones.</summary>
public class ScratchHomeTests
{
    [Fact]
    public void Launcher_Data_Is_An_Absolute_Folder_In_The_Scratch_Home()
    {
        var root = Services.Paths.Root;
        Assert.True(Path.IsPathRooted(root), $"Paths.Root is '{root}'");
        Assert.Contains(TestAppBuilder.Home, root);
    }
}
