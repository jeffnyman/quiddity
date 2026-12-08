// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Foundation;
using Quiddity.Intest;

namespace Quiddity;

/// <summary>How a piece of text differs, in a <see cref="TextDifference"/>.</summary>
public enum DifferenceKind
{
    /// <summary>In both texts.</summary>
    Same,

    /// <summary>In the expected text only.</summary>
    Removed,

    /// <summary>In the actual text only.</summary>
    Added,
}

/// <summary>A piece of text which two texts share, or which only one of them has.</summary>
public sealed record TextDifference(DifferenceKind Kind, string Text);

/// <summary>
/// What comparing a transcript with what is expected of it found: whether they match, and,
/// if not, intest's report of each turn which differs, such as
/// <c>Discrepancy on turn 2 (reply to "take ball"):</c> followed by the reply, with
/// <c>&lt;deleted:...&gt;</c> and <c>&lt;inserted:...&gt;</c> marking what changed.
/// </summary>
public sealed record TranscriptMatch(bool Matches, string Report);

/// <summary>
/// Compares what a story printed with what is expected of it, as Inform's test runner,
/// intest, judges a test's output against what is blessed for it. A transcript is taken
/// turn by turn, a turn beginning with each command of a test script that Inform echoes
/// (<c>&gt;[2] take ball</c>); texts are compared a word at a time, and two Inform banners
/// always match, so that a story built on another day, with another serial number, still
/// matches.
/// </summary>
public static class TranscriptMatcher
{
    /// <summary>
    /// Compares a transcript, as Glulxe or Quiddity's interpreter prints it, with the
    /// transcript expected of it.
    /// </summary>
    public static TranscriptMatch Match(string actual, string expected)
    {
        var f = NewFoundation();
        var skeins = new Skeins(f, new Differ(f) { ColourUsage = false });
        var report = Str.New();
        var a = skeins.Read(Encoding.UTF8.GetBytes(actual), SkeinFormat.DumbGlulxe, actual: true);
        var i = skeins.Read(Encoding.UTF8.GetBytes(expected), SkeinFormat.DumbGlulxe);
        var differs = skeins.Compare(report, a, i, false, false, false);
        return new TranscriptMatch(differs == 0, report.ToString());
    }

    /// <summary>
    /// How an actual text differs from what was expected, a word at a time: no pieces at all
    /// if the two match.
    /// </summary>
    public static IReadOnlyList<TextDifference> Differences(string expected, string actual)
    {
        var f = NewFoundation();
        var results = new Differ(f).Diff(Str.NewFromWideString(expected), Str.NewFromWideString(actual), false);
        return results.Edits.Select(e => new TextDifference(e.Form switch
        {
            EditForm.Delete => DifferenceKind.Removed,
            EditForm.Insert => DifferenceKind.Added,
            _ => DifferenceKind.Same,
        }, e.Fragment.ToString())).ToList();
    }

    private static FoundationModule NewFoundation() => new(Str.New(), Str.New());
}
