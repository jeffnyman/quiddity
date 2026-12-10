// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>What <see cref="CompilationContext.TestExtension"/> is to do with an extension's examples and tests.</summary>
public enum ExtensionTestAction
{
    /// <summary>Plays each case and compares its transcript with the one blessed for it (intest's <c>-test</c>).</summary>
    Test,

    /// <summary>Makes each case's transcript the blessed one, unless it already has one (<c>-bless</c>).</summary>
    Bless,

    /// <summary>Makes each case's transcript the blessed one, replacing any it had (<c>-rebless</c>).</summary>
    Rebless,

    /// <summary>Throws away each case's blessed transcript (<c>-curse</c>).</summary>
    Curse,
}

/// <summary>What testing an extension did: see <see cref="CompilationContext.TestExtension"/>.</summary>
public sealed class ExtensionTestResult
{
    /// <summary>
    /// Whether intest ran without an error. A case which fails its test is not an error:
    /// the report says which passed and which failed.
    /// </summary>
    public required bool Succeeded { get; init; }

    /// <summary>The exit code of intest: 0, 1 if it reported errors, or 2 after a fatal one.</summary>
    public required int ExitCode { get; init; }

    /// <summary>Everything intest printed: a line for each case, with what went wrong for each failure.</summary>
    public required string Output { get; init; }

    /// <summary>
    /// The report, as an HTML page for the Inform apps (intest's <c>-results</c>): a row for
    /// each case, with what went wrong, and how a transcript differed from the blessed one.
    /// Null if intest wrote none.
    /// </summary>
    public string? Report { get; init; }
}
