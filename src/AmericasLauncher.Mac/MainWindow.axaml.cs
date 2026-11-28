// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AmericasLauncher;

public partial class MainWindow : Window
{
    public MainWindow() => AvaloniaXamlLoader.Load(this);
}
