using Quiddity;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// <see cref="TranscriptMatcher"/>, in Quiddity's public API: intest's matcher, which
/// Quiddity.Intest.Tests checks against intest itself, as a program uses it.
/// </summary>
public sealed class TranscriptMatcherTests
{
    private const string Expected = "(Testing.)\n\n>[1] take ball\nTaken.\n\n>[2] i\nYou are carrying:\n  a ball\n\n>";

    [Fact]
    public void MatchesATranscriptTurnByTurn()
    {
        Assert.Equal(new TranscriptMatch(true, ""), TranscriptMatcher.Match(Expected, Expected));

        var changed = TranscriptMatcher.Match(Expected.Replace("a ball", "a red ball"), Expected);
        Assert.False(changed.Matches);
        Assert.Equal("Discrepancy on turn 2 (reply to \"i\"):\n    You are carrying:\n      a <inserted:red >ball\n\n    >\n",
            changed.Report);

        var shorter = TranscriptMatcher.Match(Expected[..Expected.IndexOf(">[2]", StringComparison.Ordinal)], Expected);
        Assert.False(shorter.Matches);
        // Cut before the prompt of turn 2, turn 1 lacks the prompt it ended with
        Assert.StartsWith("Discrepancy on turn 1 (reply to \"take ball\"):\n", shorter.Report, StringComparison.Ordinal);
        Assert.Contains("Missing turn (reply to \"i\"):\nYou are carrying:\n", shorter.Report, StringComparison.Ordinal);
    }

    [Fact]
    public void ForgivesDifferentBanners()
    {
        const string Banner = "Lab\nAn Interactive Fiction\nRelease 1 / Serial number {0} / Inform 7 v10.2.0 / D\n\nLab\n\n>";
        var match = TranscriptMatcher.Match(string.Format(Banner, "261208"), string.Format(Banner, "250101"));
        Assert.True(match.Matches, match.Report);
    }

    [Fact]
    public void GivesTheDifferencesAWordAtATime()
    {
        Assert.Equal(
            [
                new TextDifference(DifferenceKind.Same, "You are carrying:\n  a "),
                new TextDifference(DifferenceKind.Added, "red "),
                new TextDifference(DifferenceKind.Same, "ball\n  a"),
                new TextDifference(DifferenceKind.Removed, " brass"),
                new TextDifference(DifferenceKind.Same, " lamp"),
            ],
            TranscriptMatcher.Differences("You are carrying:\n  a ball\n  a brass lamp", "You are carrying:\n  a red ball\n  a lamp"));
        Assert.Empty(TranscriptMatcher.Differences("Taken.", "Taken."));
    }
}
