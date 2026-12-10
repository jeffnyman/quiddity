// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;

namespace Quiddity.Ide;

internal static class Program
{
    /// <summary>Runs the IDE: <c>quiddity-ide [PROJECT.inform]</c>.</summary>
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    /// <summary>The application, as Avalonia's designer and the tests build it too.</summary>
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
}
