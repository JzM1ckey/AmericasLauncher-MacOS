// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Dialogs;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace AmericasLauncher;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => CrashReporter.Report(e.ExceptionObject as Exception);
        Dispatcher.UIThread.UnhandledException += async (_, e) =>
        {
            e.Handled = true;
            await CrashReporter.ReportAndShowAsync(e.Exception);
            Environment.Exit(1);
        };

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = CreateMainWindow(() => new MainWindow(), code => desktop.Shutdown(code));

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// The launcher window, or, when it fails to open, a window showing the error (crash.log is written)
    /// that ends the app with exit code 1 when closed, as the WPF build's MessageBox + Shutdown(1) did.
    /// </summary>
    internal static Window CreateMainWindow(Func<Window> create, Action<int> shutdown)
    {
        try
        {
            return create();
        }
        catch (Exception ex)
        {
            CrashReporter.Report(ex);
            var dialog = MessageDialog.Create("Americas Launcher crashed", ex.ToString());
            dialog.Closed += (_, _) => shutdown(1);
            return dialog;
        }
    }
}
