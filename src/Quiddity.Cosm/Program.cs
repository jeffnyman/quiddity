// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;

namespace Quiddity.Cosm;

internal static class Program
{
    /// <summary>Runs the IDE: <c>cosm [PROJECT.inform | PROGRAM.inf]</c>, or <c>cosm --version</c> to print its version.</summary>
    [STAThread]
    public static void Main(string[] args)
    {
        if (args is ["--version"])
        {
            // Before any window is made, so that a release can check that the program starts
            Console.WriteLine("cosm " + (typeof(Program).Assembly
                .GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
                .OfType<System.Reflection.AssemblyInformationalVersionAttribute>().FirstOrDefault()?.InformationalVersion.Split('+')[0] ?? "?"));
            return;
        }
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>The application, as Avalonia's designer and the tests build it too.</summary>
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
}
