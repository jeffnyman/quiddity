// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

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
public sealed class InformProject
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
            foreach (var heading in HeadingFiles.In(File.ReadAllText(Story)))
            {
                var file = FileOf(heading);
                if (seen.Add(file.Path)) files.Add(file);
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

    /// <summary>The source file a heading of the main source text names.</summary>
    public SourceFile FileOf(HeadingFile heading) => new(HeadingFiles.PathOf(Materials, heading.File), heading.File, heading.Heading);
}
