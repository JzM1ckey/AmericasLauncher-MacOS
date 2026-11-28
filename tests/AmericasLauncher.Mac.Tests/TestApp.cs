// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Headless;
using AmericasLauncher.Tests;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace AmericasLauncher.Tests;

public static class TestAppBuilder
{
    /// <summary>The scratch home set by test.runsettings (HOME and CFFIXED_USER_HOME). On macOS .NET
    /// resolves ~/Library through Apple's API, which follows CFFIXED_USER_HOME, read at process start.</summary>
    public const string Home = "/tmp/americaslauncher-mac-tests-home";

    public static string AppDataDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher");

    public static AppBuilder BuildAvaloniaApp()
    {
        if (Directory.Exists(Home)) Directory.Delete(Home, recursive: true);
        // GetFolderPath returns "" for a folder that does not exist, so create it first.
        Directory.CreateDirectory(Path.Combine(Home, "Library", "Application Support"));
        if (!Path.GetFullPath(AppDataDir).StartsWith(Path.GetFullPath(Home) + "/", StringComparison.Ordinal)
            && !AppDataDir.StartsWith("/private" + Home + "/", StringComparison.Ordinal))
            throw new InvalidOperationException(
                $"Launcher data resolves to '{AppDataDir}', not under {Home}: run the tests with test.runsettings; refusing to touch the real launcher data.");
        return AppBuilder.Configure<App>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
    }
}
