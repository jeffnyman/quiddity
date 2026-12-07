// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>What making the manuals did: see <see cref="CompilationContext.MakeDocumentation"/>.</summary>
public sealed class DocumentationResult
{
    /// <summary>Whether <c>inbuild</c> ran without an error.</summary>
    public required bool Succeeded { get; init; }

    /// <summary>The exit code of <c>inbuild</c>.</summary>
    public required int ExitCode { get; init; }

    /// <summary>Everything <c>inbuild</c> printed.</summary>
    public required string Output { get; init; }
}
