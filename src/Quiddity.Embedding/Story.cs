// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>A story to compile or build: an Inform project on disk, or source text alone.</summary>
public sealed class Story
{
    private Story(string? projectPath, string? sourceText)
    {
        ProjectPath = projectPath;
        SourceText = sourceText;
    }

    /// <summary>
    /// A project on disk: a <c>.inform</c> bundle, whose source is <c>Source/story.ni</c>.
    /// Its outputs are written into it, in <c>Build</c> (and, on release, its materials
    /// folder), as the command-line tools write them.
    /// </summary>
    public static Story FromProject(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return new Story(path, null);
    }

    /// <summary>
    /// Source text alone. It is compiled in a new project, made in a temporary directory
    /// with a new IFID, and removed when the run ends; the results carry what it made.
    /// </summary>
    public static Story FromSource(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new Story(null, text);
    }

    /// <summary>
    /// Makes a new project, <c>Title.inform</c> in <paramref name="folder"/>, as the Inform
    /// applications do: a <c>Source/story.ni</c> and a <c>uuid.txt</c> holding a new IFID.
    /// The story is <paramref name="source"/> if given (a documentation example, say), or
    /// else a title line, with the author if given, and one room, so it compiles at once.
    /// </summary>
    /// <exception cref="ArgumentException">The title has nothing usable in a folder's name.</exception>
    /// <exception cref="IOException">Something already has the project's name.</exception>
    public static Story CreateProject(string folder, string title, string? author = null, string? source = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(folder);
        ArgumentNullException.ThrowIfNull(title);
        var name = ProjectName(title);
        if (name.Length == 0) throw new ArgumentException("The title has no characters usable in a folder's name.", nameof(title));
        var bundle = Path.Combine(folder, name + ".inform");
        if (Directory.Exists(bundle) || File.Exists(bundle)) throw new IOException($"{bundle} already exists.");
        var sourceFolder = Path.Combine(bundle, "Source");
        Directory.CreateDirectory(sourceFolder);
        File.WriteAllText(Path.Combine(sourceFolder, "story.ni"), source ?? NewStorySource(title, author));
        File.WriteAllText(Path.Combine(bundle, "uuid.txt"), Supervisor.ProjectBundleManager.NewIfid() + "\n");
        return FromProject(bundle);
    }

    /// <summary>
    /// The name a project for a story of this title is given (less <c>.inform</c>): the title
    /// less the characters Windows, macOS or Linux refuse in names, and less the trailing dots
    /// and spaces Windows drops. Empty if nothing usable is left.
    /// </summary>
    public static string ProjectName(string title)
    {
        ArgumentNullException.ThrowIfNull(title);
        var kept = new System.Text.StringBuilder();
        foreach (var c in title)
            if (c >= ' ' && "<>:\"/\\|?*".IndexOf(c) < 0) kept.Append(c);
        return string.Join(' ', kept.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries)).TrimEnd('.', ' ');
    }

    /// <summary>
    /// The opening of a new story: its title line and one room. Inform text has no escape
    /// for a double quotation mark, so any in the title or author become single ones.
    /// </summary>
    private static string NewStorySource(string title, string? author)
    {
        static string Clean(string s) => s.Replace('"', '\'').Trim();
        var byline = Clean(author ?? "") is { Length: > 0 } a ? $" by {a}" : "";
        return $"\"{Clean(title)}\"{byline}\n\nThe Starting Room is a room.\n";
    }

    /// <summary>The path of the project, for a story made by <see cref="FromProject"/>.</summary>
    public string? ProjectPath { get; }

    /// <summary>The source text, for a story made by <see cref="FromSource"/>.</summary>
    public string? SourceText { get; }
}
