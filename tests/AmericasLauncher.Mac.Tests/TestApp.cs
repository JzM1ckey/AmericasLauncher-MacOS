// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Headless;
using AmericasLauncher.Tests;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]
// The tests drive the macOS build (zsh, git, file modes), so they run on macOS only.
[assembly: System.Runtime.Versioning.SupportedOSPlatform("macos")]
// Tests share one config file in the scratch home, so they run one at a time.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace AmericasLauncher.Tests;

public static class TestAppBuilder
{
    /// <summary>The scratch home set by test.runsettings (HOME and CFFIXED_USER_HOME). On macOS .NET
    /// resolves ~/Library through Apple's API, which follows CFFIXED_USER_HOME, read at process start.</summary>
    public const string Home = "/tmp/americaslauncher-mac-tests-home";

    public static string AppDataDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher");

    /// <summary>Deletes the launcher's config so a test starts from defaults (or writes its own).</summary>
    public static void ResetConfig(string? json = null)
    {
        if (File.Exists(Services.Paths.ConfigFile)) File.Delete(Services.Paths.ConfigFile);
        if (json == null) return;
        Directory.CreateDirectory(Services.Paths.Root);
        File.WriteAllText(Services.Paths.ConfigFile, json);
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        if (Directory.Exists(Home)) Directory.Delete(Home, recursive: true);
        // GetFolderPath returns "" for a folder that does not exist, so create it first.
        Directory.CreateDirectory(Path.Combine(Home, "Library", "Application Support"));
        if (!Path.GetFullPath(AppDataDir).StartsWith(Path.GetFullPath(Home) + "/", StringComparison.Ordinal)
            && !AppDataDir.StartsWith("/private" + Home + "/", StringComparison.Ordinal))
            throw new InvalidOperationException(
                $"Launcher data resolves to '{AppDataDir}', not under {Home}: run the tests with test.runsettings; refusing to touch the real launcher data.");
        // No test reaches the internet: every HttpClient goes through a proxy that refuses connections.
        System.Net.Http.HttpClient.DefaultProxy = new System.Net.WebProxy("http://127.0.0.1:9");
        return AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
    }
}
