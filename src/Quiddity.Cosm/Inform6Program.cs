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
