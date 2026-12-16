// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Quiddity.Cosm;

/// <summary>The IDE as an Avalonia application: one window, on the project or Inform 6 program named on the command line, if any.</summary>
public sealed class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // cosm [PROJECT.inform | PROGRAM.inf] [--build | --play] [--page results|index|documentation|skein|transcript|tests|extensions]
            var args = desktop.Args ?? [];
            var project = args.FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal) && !IsPageName(args, a));
            var page = Array.IndexOf(args, "--page") is var at and >= 0 && at + 1 < args.Length ? args[at + 1] : null;
            desktop.MainWindow = new MainWindow(project, args.Contains("--build"), page, args.Contains("--play"));
        }
        base.OnFrameworkInitializationCompleted();
    }

    private static bool IsPageName(string[] args, string arg) => Array.IndexOf(args, arg) is var at and > 0 && args[at - 1] == "--page";
}
