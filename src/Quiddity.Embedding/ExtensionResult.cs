// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>
/// What installing, uninstalling or modernising an extension did: see
/// <see cref="CompilationContext.InstallExtension"/>.
/// </summary>
public sealed class ExtensionResult
{
    /// <summary>Whether <c>inbuild</c> ran without an error (its report says whether anything was changed).</summary>
    public required bool Succeeded { get; init; }

    /// <summary>The exit code of <c>inbuild</c>.</summary>
    public required int ExitCode { get; init; }

    /// <summary>Everything <c>inbuild</c> printed.</summary>
    public required string Output { get; init; }

    /// <summary>
    /// The report, as an HTML page for the Inform apps (upstream's <c>-results</c>): what
    /// would be done, with a button to confirm it, if the change was not confirmed; what
    /// was done, if it was. Null if <c>inbuild</c> wrote none.
    /// </summary>
    public string? Report { get; init; }
}
