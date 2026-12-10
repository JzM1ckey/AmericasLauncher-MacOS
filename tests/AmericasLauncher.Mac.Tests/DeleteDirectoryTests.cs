// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Tests;

public class DeleteDirectoryTests
{
    [Fact]
    public void Deleting_A_Runner_Never_Follows_Its_Links()
    {
        var root = Path.Combine(Path.GetTempPath(), $"delete-{Guid.NewGuid():N}");
        var outside = Path.Combine(root, "outside");
        var runner = Path.Combine(root, "runner");
        Directory.CreateDirectory(outside);
        var keep = Path.Combine(outside, "keep.txt");
        File.WriteAllText(keep, "x");
        File.SetAttributes(keep, FileAttributes.ReadOnly);
        // A Wine prefix: dosdevices/z: links out of the runner's folder (to the disk's root there).
        var dosdevices = Path.Combine(runner, "prefix", "dosdevices");
        Directory.CreateDirectory(dosdevices);
        Directory.CreateSymbolicLink(Path.Combine(dosdevices, "z:"), outside);
        var own = Path.Combine(runner, "own.txt");
        File.WriteAllText(own, "y");
        File.SetAttributes(own, FileAttributes.ReadOnly);
        try
        {
            RunnerService.DeleteDirectorySafe(runner);
            Assert.False(Directory.Exists(runner));
            Assert.True(File.Exists(keep));
            Assert.True((File.GetAttributes(keep) & FileAttributes.ReadOnly) != 0);
        }
        finally
        {
            File.SetAttributes(keep, FileAttributes.Normal);
            Directory.Delete(root, recursive: true);
        }
    }
}
