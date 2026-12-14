// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Cosm;

/// <summary>
/// Where Cosm finds what is installed with it (Inform's resources, the manuals' sources,
/// its pages and grammars): beside the program, or in a macOS app, in
/// <c>Contents/Resources</c>, as the program is in <c>Contents/MacOS</c>, which may hold
/// only code if the app is to be signed.
/// </summary>
internal static class Installed
{
    /// <summary>The folder holding <c>Internal</c> and the rest.</summary>
    public static string Folder { get; } = Find();

    /// <summary>A path within <see cref="Folder"/>.</summary>
    public static string PathOf(params string[] parts) => Path.Combine([Folder, .. parts]);

    private static string Find()
    {
        var beside = AppContext.BaseDirectory;
        if (Directory.Exists(Path.Combine(beside, "Internal"))) return beside;
        var resources = Path.GetFullPath(Path.Combine(beside, "..", "Resources"));
        return Directory.Exists(Path.Combine(resources, "Internal")) ? resources : beside;
    }
}
