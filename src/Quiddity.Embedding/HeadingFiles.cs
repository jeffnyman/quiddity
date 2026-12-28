// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;

namespace Quiddity;

/// <summary>
/// A heading which says its text is in a file of its own: <c>Chapter 7 - Into the Woods (see "woods.i7")</c>.
/// </summary>
/// <param name="Line">The heading's line, counting from 0.</param>
/// <param name="Start">Where the file's name begins in the line, counting characters from 0.</param>
/// <param name="Length">The length of the file's name.</param>
/// <param name="File">The file's name, as written: a path within the materials' Source folder.</param>
/// <param name="Heading">The heading without its annotations (<c>Chapter 7 - Into the Woods</c>), which the file opens with.</param>
public sealed record HeadingFile(int Line, int Start, int Length, string File, string Heading);

/// <summary>
/// The headings of a story's source text which say that their text is in a file of its own,
/// as upstream's IE-0003 allows: the file is in the Source folder of the project's materials,
/// and opens with the same heading. Cosm, the language server and so the VS Code extension
/// find them here, to list the files and to follow a heading to its file.
/// </summary>
public static partial class HeadingFiles
{
    /// <summary>The headings in a source text which name the file their text is in, in order.</summary>
    public static IReadOnlyList<HeadingFile> In(string text)
    {
        var found = new List<HeadingFile>();
        var lines = text.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var m = SeeHeading().Match(lines[i].TrimEnd('\r'));
            if (!m.Success) continue;
            var file = m.Groups["file"];
            found.Add(new HeadingFile(i, file.Index, file.Length, file.Value, m.Groups["heading"].Value.Trim()));
        }
        return found;
    }

    /// <summary>The full path of a file a heading names, given the project's materials folder (<c>Name.materials</c>).</summary>
    public static string PathOf(string materials, string file) => Path.GetFullPath(Path.Combine(materials, "Source", file));

    /// <summary>What a file a heading names begins with, when it is made: the heading, then a blank line.</summary>
    public static string Beginning(HeadingFile heading) => heading.Heading + "\n\n";

    /// <summary>A heading line naming the file its text is in, among its bracketed annotations.</summary>
    [GeneratedRegex("""^\s*(?<heading>(?:volume|book|part|chapter|section)\b[^(\r\n]*)(?:\([^)]*\)\s*)*\(see\s+"(?<file>[^"]+)"\)""",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SeeHeading();
}
