using AvaloniaEdit.Document;
using Quiddity.Cosm;

namespace Quiddity.Cosm.Tests;

/// <summary>Inform 7's indentation on Enter, as the VS Code extension's rules give it.</summary>
public sealed class Inform7IndentationTests
{
    /// <summary>
    /// Types <paramref name="text"/>, presses Enter where <c>|</c> is, as AvaloniaEdit does
    /// (a new line, then the strategy indents it), and gives the text with <c>|</c> at the caret.
    /// </summary>
    private static string Enter(string text)
    {
        var at = text.IndexOf('|');
        var document = new TextDocument(text.Remove(at, 1));
        var caret = new TextAnchorAfter(document, at);
        document.Insert(at, "\n");
        new Inform7Indentation(() => "\t").IndentLine(document, document.GetLineByOffset(caret.Offset));
        return document.Text.Insert(caret.Offset, "|");
    }

    /// <summary>An anchor that stays after text inserted at its place, as the caret does.</summary>
    private sealed class TextAnchorAfter
    {
        private readonly TextAnchor anchor;

        public TextAnchorAfter(TextDocument document, int offset)
        {
            anchor = document.CreateAnchor(offset);
            anchor.MovementType = AnchorMovementType.AfterInsertion;
        }

        public int Offset => anchor.Offset;
    }

    [Fact]
    public void IndentsAfterALineEndingWithAColon() =>
        Assert.Equal("When play begins:\n\t|", Enter("When play begins:|"));

    [Fact]
    public void IndentsFurtherInsideARule() =>
        Assert.Equal("Every turn:\n\tif the lamp is lit:\n\t\t|", Enter("Every turn:\n\tif the lamp is lit:|"));

    [Fact]
    public void KeepsTheIndentationOfAnOrdinaryLine() =>
        Assert.Equal("When play begins:\n\tnow the story tense is past tense;\n\t|",
            Enter("When play begins:\n\tnow the story tense is past tense;|"));

    [Fact]
    public void StepsOutAfterALineOfOnlyIndentation()
    {
        var once = Enter("When play begins:\n\tnow the story viewpoint is first person singular.|");
        Assert.Equal("When play begins:\n\tnow the story viewpoint is first person singular.\n\t|", once);
        Assert.Equal("When play begins:\n\tnow the story viewpoint is first person singular.\n\n|", Enter(once));
    }

    [Fact]
    public void StepsOutOneLevelAtATime() =>
        Assert.Equal("Every turn:\n\tif the lamp is lit:\n\t\tsay \"Bright.\";\n\n\t|",
            Enter("Every turn:\n\tif the lamp is lit:\n\t\tsay \"Bright.\";\n\t\t|"));

    [Fact]
    public void LeavesUnindentedLinesAlone() =>
        Assert.Equal("The Lab is a room.\n|", Enter("The Lab is a room.|"));

    [Fact]
    public void AColonInsideALineDoesNotIndent() =>
        Assert.Equal("Instead of jumping: say \"Whee.\"\n|", Enter("Instead of jumping: say \"Whee.\"|"));

    [Fact]
    public void IgnoresSpacesAfterTheColon() =>
        Assert.Equal("When play begins:  \n\t|", Enter("When play begins:  |"));

    [Fact]
    public void SpacesStepOutByAUnitOfSpaces() =>
        Assert.Equal(("  ", true), Inform7Indentation.Choose("    ", "  "));
}
