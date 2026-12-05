// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Quiddity.Problems;

namespace Quiddity;

/// <summary>Whether a <see cref="Problem"/> stops the story from being translated.</summary>
public enum ProblemSeverity
{
    /// <summary>A problem: the source text cannot be translated until it is fixed.</summary>
    Problem,

    /// <summary>A warning: the source text was translated, but something in it may not be what was meant.</summary>
    Warning,
}

/// <summary>A place in the source text which a <see cref="Problem"/> refers to.</summary>
/// <param name="Description">The file as the message describes it, such as <c>source text</c> or the name of an extension.</param>
/// <param name="File">
/// The file: relative to the project if it is within it, as <c>Source/story.ni</c>, and
/// otherwise as the compiler names it.
/// </param>
/// <param name="Line">The line, counting from 1.</param>
public sealed record ProblemLocation(string Description, string File, int Line);

/// <summary>
/// A problem or warning in the source text, as the compiler issued it: the same message
/// as it prints, but on one line, with the places it refers to.
/// </summary>
/// <param name="Severity">Whether it is a problem or a warning.</param>
/// <param name="Code">
/// The compiler's name for the kind of problem, such as <c>PM_KindAsName</c> (upstream's
/// sigil), if it has one. The same code means the same kind of problem across runs.
/// </param>
/// <param name="Message">
/// The message as plain text, with each reference to the source written as the console
/// writes it, as "(source text, line 6)". Its lines are not wrapped; a line break separates
/// its paragraphs, and the parts of a problem issued in several.
/// </param>
/// <param name="Locations">The places in the source the message refers to, in order.</param>
public sealed record Problem(ProblemSeverity Severity, string? Code, string Message, IReadOnlyList<ProblemLocation> Locations)
{
    /// <summary>The first place the message refers to, which is usually where the problem lies, if it refers to any.</summary>
    public ProblemLocation? Location => Locations.Count > 0 ? Locations[0] : null;

    /// <summary>Whether two problems are the same: the same severity, code, message and locations.</summary>
    public bool Equals(Problem? other) =>
        other is not null && Severity == other.Severity && Code == other.Code && Message == other.Message &&
        Locations.SequenceEqual(other.Locations);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Severity, Code, Message, Locations.Count);

    /// <summary>The problem as compilers commonly write one: <c>Source/story.ni:6: problem PM_KindAsName: You wrote ...</c>.</summary>
    public override string ToString()
    {
        var place = Location is { } l ? $"{l.File}:{l.Line}: " : "";
        var kind = Severity == ProblemSeverity.Warning ? "warning" : "problem";
        return Code is null ? $"{place}{kind}: {Message}" : $"{place}{kind} {Code}: {Message}";
    }

    /// <summary>Gathers the problems of a run as the compiler issues them, joining each to the parts which continue it.</summary>
    internal sealed class Collector(Func<string, string> file)
    {
        private readonly List<Problem> problems = [];
        private readonly Lock gate = new();

        public void Add(IssuedProblem issued)
        {
            var locations = issued.References.Select(r => new ProblemLocation(r.Description, file(r.File), r.Line)).ToList();
            lock (gate)
            {
                if (issued.Continues && problems.Count > 0)
                {
                    var last = problems[^1];
                    problems[^1] = last with
                    {
                        Message = last.Message + "\n" + issued.Text,
                        Locations = [.. last.Locations, .. locations],
                    };
                    return;
                }
                problems.Add(new Problem(issued.IsWarning ? ProblemSeverity.Warning : ProblemSeverity.Problem,
                    issued.Sigil, issued.Text, locations));
            }
        }

        public IReadOnlyList<Problem> Problems
        {
            get
            {
                lock (gate) return [.. problems];
            }
        }
    }
}
