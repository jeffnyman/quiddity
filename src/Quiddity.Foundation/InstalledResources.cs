// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// The copy of Inform's built-in resources (upstream's <c>inform7/Internal</c>) which
/// Quiddity's build installs beside the executable of <c>quiddity-inbuild</c>, as
/// <c>Internal</c>, so that it, and the tools it runs within itself, can be run from any
/// directory (see <c>Directory.Build.targets</c>).
/// </summary>
public static class InstalledResources
{
    /// <summary>Where upstream's tools look for the resources by default: relative to the working directory.</summary>
    public const string UpstreamDefault = "inform7/Internal";

    /// <summary>
    /// The installed copy, if a tool not told where the resources are should use it: that
    /// is, if there is no <c>inform7/Internal</c> under the working directory (which a tool
    /// then uses, as upstream's does), and there is an <c>Internal</c> directory beside the
    /// running executable. Otherwise null, and the tool goes on as upstream's does.
    /// </summary>
    public static Pathname? Fallback(FoundationModule f)
    {
        if (Directory.Exists(f.HostPath(UpstreamDefault))) return null;
        var executable = Platform.WhereAmI();
        if (string.IsNullOrEmpty(executable)) return null;
        var directory = Path.Combine(Path.GetDirectoryName(executable) ?? "", "Internal");
        if (!Directory.Exists(directory)) return null;
        return Pathnames.FromText(Str.NewFromWideString(Path.GetFullPath(directory).Replace('\\', '/')));
    }
}
