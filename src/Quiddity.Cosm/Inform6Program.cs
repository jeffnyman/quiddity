// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Cosm;

/// <summary>
/// An Inform 6 program: its main source file (<c>story.inf</c>, say), in a folder of its
/// own, which <c>inform6</c> is run from, and which the files it includes are found from.
/// </summary>
public sealed class Inform6Program
{
    public Inform6Program(string path)
    {
        Path = System.IO.Path.GetFullPath(path);
        Folder = System.IO.Path.GetDirectoryName(Path)!;
    }

    /// <summary>The main source file's full path.</summary>
    public string Path { get; }

    /// <summary>The folder it is in.</summary>
    public string Folder { get; }

    /// <summary>The main source file's name: <c>story.inf</c>.</summary>
    public string Name => System.IO.Path.GetFileName(Path);

    /// <summary>
    /// Begins a new program, <c>Title.inf</c> in <paramref name="folder"/>: one that prints a
    /// line and stops, or, using the Inform 6 library, a story with one room (which needs the
    /// library's folder in the Inform 6 settings). Its path; it is an error if it exists already.
    /// </summary>
    public static string Create(string folder, string title, string author, bool withLibrary)
    {
        var name = Story.ProjectName(title);
        if (name.Length == 0) throw new ArgumentException("The title has no characters usable in a file's name.");
        var file = System.IO.Path.Combine(folder, name + ".inf");
        if (File.Exists(file) || Directory.Exists(file)) throw new IOException($"{file} already exists.");
        Directory.CreateDirectory(folder);
        File.WriteAllText(file, Template(title.Trim(), author.Trim(), withLibrary));
        return file;
    }

    /// <summary>
    /// The text a new program begins with. Inform 6 strings have no escape for a double
    /// quotation mark (they print <c>~</c> as one), so any in the title or author become that.
    /// </summary>
    public static string Template(string title, string author, bool withLibrary)
    {
        static string Quoted(string s) => s.Replace('"', '~');
        var by = author.Length > 0 ? $" by {author}" : "";
        if (!withLibrary)
            return $"! {title}{by}\n\n" +
                "[ Main;\n" +
                $"    print \"{Quoted(title)}^\";\n" +
                "];\n";
        return $"! {title}{by}\n\n" +
            $"Constant Story \"{Quoted(title)}\";\n" +
            $"Constant Headline \"^An Interactive Fiction{Quoted(by)}^\";\n\n" +
            "Include \"Parser\";\n" +
            "Include \"VerbLib\";\n\n" +
            "Object Starting_Room \"Starting Room\"\n" +
            "  with description \"An empty room.\",\n" +
            "  has light;\n\n" +
            "[ Initialise;\n" +
            "    location = Starting_Room;\n" +
            "];\n\n" +
            "Include \"Grammar\";\n";
    }

    /// <summary>Whether a file is the main source file of an Inform 6 program, as Cosm opens one: an <c>.inf</c> or <c>.i6</c> file.</summary>
    public static bool IsProgram(string path) =>
        File.Exists(path) && System.IO.Path.GetExtension(path).ToLowerInvariant() is ".inf" or ".i6";

    /// <summary>Whether a file is Inform 6 source: a program, or a file one includes (<c>.h</c>, <c>.i6h</c>).</summary>
    public static bool IsSource(string path) =>
        System.IO.Path.GetExtension(path).ToLowerInvariant() is ".inf" or ".i6" or ".h" or ".i6h";

    /// <summary>
    /// A file of the program, shown by its path within the program's folder, or by its name
    /// if it is elsewhere (as a library included from another folder is).
    /// </summary>
    public SourceFile FileFor(string path)
    {
        var full = System.IO.Path.GetFullPath(path, Folder);
        var within = System.IO.Path.GetRelativePath(Folder, full);
        var name = within.StartsWith("..", StringComparison.Ordinal) || System.IO.Path.IsPathRooted(within)
            ? System.IO.Path.GetFileName(full)
            : within.Replace('\\', '/');
        return new SourceFile(full, name, null);
    }

    /// <summary>
    /// The program's files: its main source file first, then the files it included when it
    /// was last compiled, as Inform 6 read them, if they are still there.
    /// </summary>
    public IReadOnlyList<SourceFile> Files(IReadOnlyList<string>? read)
    {
        var files = new List<SourceFile> { FileFor(Path) };
        foreach (var file in read ?? [])
        {
            if (files.Any(f => string.Equals(f.Path, System.IO.Path.GetFullPath(file), StringComparison.OrdinalIgnoreCase))) continue;
            if (File.Exists(file)) files.Add(FileFor(file));
        }
        return files;
    }

    /// <summary>
    /// Switches and path settings for <c>inform6</c> written as on its command line, split
    /// where it would be: at spaces, except within double quotes.
    /// </summary>
    public static IReadOnlyList<string> Arguments(string? line)
    {
        var found = new List<string>();
        if (string.IsNullOrWhiteSpace(line)) return found;
        var current = new System.Text.StringBuilder();
        var quoted = false;
        var any = false;
        foreach (var c in line)
        {
            if (c == '"')
            {
                quoted = !quoted;
                any = true;
            }
            else if (char.IsWhiteSpace(c) && !quoted)
            {
                if (any) found.Add(current.ToString());
                current.Clear();
                any = false;
            }
            else
            {
                current.Append(c);
                any = true;
            }
        }
        if (any) found.Add(current.ToString());
        return found;
    }
}
