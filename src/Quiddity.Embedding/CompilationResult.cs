// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Embedding;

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
}

/// <summary>What a build made: see <see cref="CompilationContext.Build"/>.</summary>
public sealed class BuildResult : CompilationResult
{
    /// <summary>The story file (<c>output.ulx</c> or <c>output.z8</c> in the project's <c>Build</c>), if the build made one.</summary>
    public byte[]? StoryFile { get; init; }

    /// <summary>The Blorb file (<c>output.gblorb</c> or <c>output.zblorb</c>), if the build was for release and made one.</summary>
    public byte[]? Blorb { get; init; }
}
