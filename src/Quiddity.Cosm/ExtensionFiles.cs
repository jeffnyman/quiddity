// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Cosm;

/// <summary>Where a build finds extensions: the project's materials, the legacy extensions area, or Inform itself.</summary>
public enum ExtensionPlace
{
    Project,
    Legacy,
    BuiltIn,
}

/// <summary>An extension a build can find, and the files of its source text.</summary>
/// <param name="Title">The extension's title, as its file or folder is named.</param>
/// <param name="Author">Its author, as its folder is named.</param>
/// <param name="Path">The extension's <c>.i7x</c> file or <c>.i7xd</c> folder.</param>
/// <param name="Files">Its source files: the <c>.i7x</c> itself, or the files of an <c>.i7xd</c>'s Source folder.</param>
public sealed record Extension(string Title, string Author, string Path, ExtensionPlace Place, IReadOnlyList<SourceFile> Files);

/// <summary>
/// Finds the extensions in a nest, as upstream's inbuild lays one out: its <c>Extensions</c>
/// folder holds a folder for each author, and in it each extension, a <c>.i7x</c> file or an
/// <c>.i7xd</c> folder (whose source is in its own <c>Source</c> folder). The materials' own
/// <c>Extensions/Reserved</c> holds the extension pages a build writes, not extensions.
/// </summary>
public static class ExtensionFiles
{
    /// <summary>Inform's own extensions: those in the built-in resources installed beside the IDE.</summary>
    public static string BuiltInNest => System.IO.Path.Combine(AppContext.BaseDirectory, "Internal");

    /// <summary>The extensions of a nest, by author and then title; none if it has no Extensions folder.</summary>
    public static IReadOnlyList<Extension> In(string nest, ExtensionPlace place)
    {
        var found = new List<Extension>();
        var root = System.IO.Path.Combine(nest, "Extensions");
        if (!Directory.Exists(root)) return found;
        try
        {
            foreach (var authorFolder in Directory.EnumerateDirectories(root).Order(StringComparer.OrdinalIgnoreCase))
            {
                var author = System.IO.Path.GetFileName(authorFolder);
                if (author.Equals("Reserved", StringComparison.OrdinalIgnoreCase)) continue;
                var readOnly = place == ExtensionPlace.BuiltIn;
                foreach (var file in Directory.EnumerateFiles(authorFolder, "*.i7x").Order(StringComparer.OrdinalIgnoreCase))
                {
                    var title = System.IO.Path.GetFileNameWithoutExtension(file);
                    found.Add(new Extension(title, author, file, place,
                        [new SourceFile(file, System.IO.Path.GetFileName(file), null, readOnly)]));
                }
                foreach (var folder in Directory.EnumerateDirectories(authorFolder, "*.i7xd").Order(StringComparer.OrdinalIgnoreCase))
                {
                    var title = System.IO.Path.GetFileNameWithoutExtension(folder);
                    var source = System.IO.Path.Combine(folder, "Source");
                    var files = Directory.Exists(source)
                        ? Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)
                            .Where(f => f.EndsWith(".w", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".i7x", StringComparison.OrdinalIgnoreCase))
                            .OrderBy(f => System.IO.Path.GetRelativePath(source, f), StringComparer.OrdinalIgnoreCase)
                            .Select(f => new SourceFile(f, $"{title}: {System.IO.Path.GetFileName(f)}", null, readOnly))
                            .ToList()
                        : [];
                    found.Add(new Extension(title, author, folder, place, files));
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // A nest which cannot be read has nothing to show
        }
        return found;
    }

    /// <summary>Upstream's longest title or author's name of an extension, in characters.</summary>
    public const int LongestName = 51;

    /// <summary>
    /// What is wrong with a title or an author's name for a new extension, or null if nothing
    /// is: it must be given, no longer than upstream allows, a single line, and usable as the
    /// name of a file or folder (each is given trimmed). A title cannot contain "by", which
    /// would end it.
    /// </summary>
    public static string? Problem(string title, string author)
    {
        foreach (var (what, name) in new[] { ("title", title), ("author's name", author) })
        {
            if (name.Length == 0) return $"The {what} is needed.";
            if (name.Length > LongestName) return $"The {what} is longer than Inform allows ({LongestName} characters).";
            if (name.IndexOfAny(NotInNames) >= 0) return $"The {what} cannot contain any of these: \\ / : * ? \" < > | [ ] ( )";
            if (name.EndsWith('.')) return $"The {what} cannot end with a full stop.";
        }
        if (author.Equals("Reserved", StringComparison.OrdinalIgnoreCase))
            return "The author's name cannot be Reserved: that folder holds the pages a build writes.";
        if (System.Text.RegularExpressions.Regex.IsMatch(title, @"(^|\s)by(\s|$)", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            return "The title cannot contain the word \"by\", which Inform reads as the start of the author's name.";
        return null;
    }

    private static readonly char[] NotInNames = ['\\', '/', ':', '*', '?', '"', '<', '>', '|', '[', ']', '(', ')', '\n', '\r', '\t'];

    /// <summary>
    /// Begins a new extension in a project's materials folder, as <c>Extensions/Author/Title.i7x</c>:
    /// the sentences that begin and end it, as Inform requires, a place for its rules between
    /// them, and a documentation section after. Its path; it is an error if it exists already.
    /// </summary>
    public static string Create(string materials, string title, string author)
    {
        if (Problem(title, author) is { } problem) throw new ArgumentException(problem);
        var folder = System.IO.Path.Combine(materials, "Extensions", author);
        var file = System.IO.Path.Combine(folder, title + ".i7x");
        if (File.Exists(file) || Directory.Exists(System.IO.Path.Combine(folder, title + ".i7xd"))) throw new IOException($"The project already has an extension {title} by {author}.");
        Directory.CreateDirectory(folder);
        File.WriteAllText(file, Template(title, author));
        return file;
    }

    /// <summary>The text a new extension begins with.</summary>
    public static string Template(string title, string author) =>
        $"{title} by {author} begins here.\n\n" +
        "[What the extension defines goes here: kinds, rules, phrases and so on.]\n\n" +
        $"{title} ends here.\n\n" +
        "---- DOCUMENTATION ----\n\n" +
        $"Describe here what {title} does and how to use it. A project uses it by saying:\n\n" +
        $"\tInclude {title} by {author}.\n";

    /// <summary>The line of a new extension's text on which its rules begin, counting from 1.</summary>
    public const int TemplateBodyLine = 3;

    /// <summary>Whether a file is one of Inform's own, which the IDE shows but does not edit.</summary>
    public static bool IsBuiltIn(string path)
    {
        var builtIn = System.IO.Path.GetFullPath(BuiltInNest) + System.IO.Path.DirectorySeparatorChar;
        return System.IO.Path.GetFullPath(path).StartsWith(builtIn, StringComparison.OrdinalIgnoreCase);
    }
}
