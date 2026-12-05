// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Embedding;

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

    /// <summary>The path of the project, for a story made by <see cref="FromProject"/>.</summary>
    public string? ProjectPath { get; }

    /// <summary>The source text, for a story made by <see cref="FromSource"/>.</summary>
    public string? SourceText { get; }
}
