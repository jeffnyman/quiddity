// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Problems;

/// <summary>
/// A problem or warning as it is issued (see <see cref="ProblemsModule.ProblemIssued"/>),
/// or a part which continues the one before it.
/// </summary>
/// <param name="IsWarning">Whether this is a warning rather than a problem.</param>
/// <param name="Continues">Whether this continues the problem issued before it, rather than beginning one.</param>
/// <param name="Sigil">The sigil of the problem, such as <c>PM_KindAsName</c>, if it has one.</param>
/// <param name="Text">The message as plain text, unwrapped, with source references written as the console writes them, and a line break for each paragraph break.</param>
/// <param name="References">The source references in the message, in order.</param>
public sealed record IssuedProblem(bool IsWarning, bool Continues, string? Sigil, string Text,
    IReadOnlyList<ProblemSourceReference> References);

/// <summary>A reference in a problem message to a line of source.</summary>
/// <param name="Description">The file as the message describes it, such as <c>source text</c>.</param>
/// <param name="File">The file's name, without the project's path if it is within the project.</param>
/// <param name="Line">The line number.</param>
public sealed record ProblemSourceReference(string Description, string File, int Line);
