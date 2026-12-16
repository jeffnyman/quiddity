// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.LanguageServer;

/// <summary>Files, as paths and as the URIs the protocol names them by, and the projects they belong to.</summary>
internal static class Places
{
    /// <summary>Whether paths on this machine ignore case, as they do on Windows and macOS.</summary>
    public static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows() || OperatingSystem.IsMacOS() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    /// <summary>The path of a <c>file:</c> URI, or null for a URI of another kind.</summary>
    public static string? PathOf(string uri)
    {
        // Editors such as VS Code write a Windows drive's colon escaped (file:///c%3A/...),
        // which .NET would otherwise keep in the path (/c:/...)
        uri = uri.Replace("%3A", ":", StringComparison.OrdinalIgnoreCase);
        if (!Uri.TryCreate(uri, UriKind.Absolute, out var parsed) || !parsed.IsFile) return null;
        return Path.GetFullPath(parsed.LocalPath);
    }

    /// <summary>The <c>file:</c> URI of a path.</summary>
    public static string UriOf(string path) => new Uri(Path.GetFullPath(path)).AbsoluteUri;

    /// <summary>
    /// The Inform project a file belongs to: the <c>.inform</c> folder it is in, or, for a file
    /// in a project's <c>.materials</c> folder (such as an extension installed there), the
    /// project beside it. Null if it belongs to none.
    /// </summary>
    public static string? ProjectOf(string path)
    {
        for (var dir = Path.GetDirectoryName(path); dir is not null; dir = Path.GetDirectoryName(dir))
        {
            var name = Path.GetFileName(dir);
            if (name.EndsWith(".inform", StringComparison.OrdinalIgnoreCase)) return dir;
            if (name.EndsWith(".materials", StringComparison.OrdinalIgnoreCase))
            {
                var project = Path.Combine(Path.GetDirectoryName(dir) ?? "", name[..^".materials".Length] + ".inform");
                return Directory.Exists(project) ? project : null;
            }
        }
        return null;
    }

    /// <summary>The source text of a project.</summary>
    public static string SourceOf(string project) => Path.Combine(project, "Source", "story.ni");

    /// <summary>Whether a file is Inform 6 source: a program (<c>.inf</c>), or a file programs include (<c>.h</c>, <c>.i6</c>, <c>.i6h</c>).</summary>
    public static bool IsInform6Source(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".inf" or ".h" or ".i6" or ".i6h";

    /// <summary>Whether a file is an Inform 6 program, which Inform 6 compiles: an <c>.inf</c> file.</summary>
    public static bool IsInform6Program(string path) => path.EndsWith(".inf", StringComparison.OrdinalIgnoreCase);

    /// <summary>Whether a file is source text for a story, which can be compiled by itself when not in a project.</summary>
    public static bool IsStorySource(string path) => path.EndsWith(".ni", StringComparison.OrdinalIgnoreCase);
}
