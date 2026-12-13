// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ide;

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

    /// <summary>Whether a file is one of Inform's own, which the IDE shows but does not edit.</summary>
    public static bool IsBuiltIn(string path)
    {
        var builtIn = System.IO.Path.GetFullPath(BuiltInNest) + System.IO.Path.DirectorySeparatorChar;
        return System.IO.Path.GetFullPath(path).StartsWith(builtIn, StringComparison.OrdinalIgnoreCase);
    }
}
