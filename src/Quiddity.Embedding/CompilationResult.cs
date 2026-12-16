// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics.CodeAnalysis;

namespace Quiddity;

/// <summary>What a run of the compiler made: see <see cref="CompilationContext.Compile"/>.</summary>
public class CompilationResult
{
    /// <summary>Whether the source text was translated without problems.</summary>
    public required bool Succeeded { get; init; }

    /// <summary>The exit code of the tool run: the compiler's, or, for a build, <c>inbuild</c>'s.</summary>
    public required int ExitCode { get; init; }

    /// <summary>
    /// Everything the run printed, as the command-line tool would print it: progress, and
    /// any problems in the source text, in the form an author reads.
    /// </summary>
    public required string Output { get; init; }

    /// <summary>
    /// The problems and warnings the compiler issued, in order: the same as are printed in
    /// <see cref="Output"/>, with the places in the source they refer to. Empty if the
    /// compiler issued none, though a run can still fail for other reasons, such as a
    /// missing extension reported as an error.
    /// </summary>
    public IReadOnlyList<Problem> Problems { get; init; } = [];

    /// <summary>The Inform 6 code generated (the project's <c>Build/auto.inf</c>), if the source text was translated.</summary>
    public string? InformSix { get; init; }

    /// <summary>The report of the run as HTML (the project's <c>Build/Problems.html</c>), if one was written.</summary>
    public string? ProblemsReport { get; init; }

    /// <summary>
    /// The index of the story, if the run wrote one: each file written into the project's
    /// <c>Index</c> folder, by its path within it (<c>Welcome.html</c>, <c>Kinds.html</c>,
    /// <c>Details/0_A.html</c>, <c>Headings.xml</c> and so on), with its text. Its pages
    /// link to one another, to the source text (<c>source:story.ni#line3</c>) and to the
    /// manuals, as the Inform apps expect.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Index { get; init; }

    /// <summary>
    /// The Index as data, if the run wrote an index: its kinds, instances, actions, rules,
    /// phrases and the rest, each with the place where it was made (from the
    /// <c>index.json</c> in <see cref="Index"/>). Experimental: see <see cref="StoryIndex"/>.
    /// </summary>
    [Experimental(StoryIndex.Diagnostic)]
    public StoryIndex? IndexData => Index is not null && Index.TryGetValue("index.json", out var json) ? StoryIndex.Parse(json) : null;

    /// <summary>
    /// The names an Inform 6 program defines, and where, if the run was a check of one by
    /// <see cref="CompilationContext.CheckInform6"/> which got far enough to read it.
    /// Experimental: see <see cref="Quiddity.Inform6Definitions"/>.
    /// </summary>
    [Experimental(StoryIndex.Diagnostic)]
    public Inform6Definitions? Inform6Definitions { get; init; }
}

/// <summary>What a build made: see <see cref="CompilationContext.Build"/>.</summary>
public sealed class BuildResult : CompilationResult
{
    /// <summary>The story file (<c>output.ulx</c> or <c>output.z8</c> in the project's <c>Build</c>), if the build made one.</summary>
    public byte[]? StoryFile { get; init; }

    /// <summary>The Blorb file (<c>output.gblorb</c> or <c>output.zblorb</c>), if the build was for release and made one.</summary>
    public byte[]? Blorb { get; init; }

    /// <summary>
    /// Where the story file was written, for a build of an Inform 6 program by
    /// <see cref="CompilationContext.BuildInform6"/> which made one; null for any other build.
    /// </summary>
    public string? StoryFilePath { get; init; }
}
