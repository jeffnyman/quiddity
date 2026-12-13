// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;

namespace Quiddity.Cosm;

/// <summary>A source file of a project: its main source text, or a file a heading of it names.</summary>
/// <param name="Path">The file's full path.</param>
/// <param name="Name">How the file is shown: <c>story.ni</c>, or its path within the materials' Source folder.</param>
/// <param name="Heading">The heading whose text the file holds, for a file a heading names (<c>Chapter 7 - Into the Woods</c>).</param>
/// <param name="ReadOnly">Whether the file is shown but not edited, as a built-in extension is.</param>
public sealed record SourceFile(string Path, string Name, string? Heading, bool ReadOnly = false)
{
    public bool Exists => File.Exists(Path);
}

/// <summary>
/// An Inform project: its bundle (<c>Name.inform</c>), with its main source text in
/// <c>Source/story.ni</c>, and its materials folder beside it (<c>Name.materials</c>).
/// Since upstream's IE-0003, a heading of the source text may say that its text is in a file
/// of its own, in the materials' Source folder: <c>Chapter 7 - Into the Woods (see "woods.i7")</c>.
/// </summary>
public sealed partial class InformProject
{
    public InformProject(string path)
    {
        Path = System.IO.Path.GetFullPath(path).TrimEnd('/', '\\');
        Name = System.IO.Path.GetFileNameWithoutExtension(Path);
        Materials = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Path) ?? "", Name + ".materials");
    }

    public string Path { get; }
    public string Name { get; }
    public string Materials { get; }
    public string Story => System.IO.Path.Combine(Path, "Source", "story.ni");
    public string IndexFolder => System.IO.Path.Combine(Path, "Index");
    public string ExternalSource => System.IO.Path.Combine(Materials, "Source");

    /// <summary>
    /// The project's source files: the main source text, then each file a heading of it
    /// names, in the order named (whether or not it exists yet), then any other source file
    /// in the materials' Source folder.
    /// </summary>
    public IReadOnlyList<SourceFile> SourceFiles()
    {
        var files = new List<SourceFile> { new(Story, "story.ni", null) };
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Story };
        if (File.Exists(Story))
        {
            foreach (var line in File.ReadLines(Story))
            {
                var m = SeeHeading().Match(line);
                if (!m.Success) continue;
                var file = System.IO.Path.GetFullPath(System.IO.Path.Combine(ExternalSource, m.Groups["file"].Value));
                if (seen.Add(file)) files.Add(new SourceFile(file, m.Groups["file"].Value, m.Groups["heading"].Value.Trim()));
            }
        }
        if (Directory.Exists(ExternalSource))
        {
            foreach (var file in Directory.EnumerateFiles(ExternalSource, "*.i7", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            {
                if (seen.Add(file))
                    files.Add(new SourceFile(file, System.IO.Path.GetRelativePath(ExternalSource, file).Replace('\\', '/'), null));
            }
        }
        return files;
    }

    /// <summary>The full path of a file a problem or the Index names: relative to the project, or not.</summary>
    public string Resolve(string file)
    {
        if (System.IO.Path.IsPathRooted(file)) return System.IO.Path.GetFullPath(file);
        // The Index names the main source text as story.ni; problems, as Source/story.ni
        if (!file.Contains('/') && !file.Contains('\\') && file.Equals("story.ni", StringComparison.OrdinalIgnoreCase)) return Story;
        return System.IO.Path.GetFullPath(System.IO.Path.Combine(Path, file));
    }

    /// <summary>A heading line naming the file its text is in, among its bracketed annotations.</summary>
    [GeneratedRegex("""^\s*(?<heading>(?:volume|book|part|chapter|section)\b[^(\r\n]*)(?:\([^)]*\)\s*)*\(see\s+"(?<file>[^"]+)"\)""",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SeeHeading();
}
