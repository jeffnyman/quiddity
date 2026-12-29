using AvaloniaEdit.Document;
using Quiddity.Cosm;

namespace Quiddity.Cosm.Tests;

/// <summary>Inform 7's folding, as the VS Code extension gives it.</summary>
public sealed class Inform7FoldingTests
{
    private static List<FoldRange> Ranges(string text) =>
        Inform7Folding.Ranges(text.Split('\n'), 4).OrderBy(r => r.Start).ToList();

    [Fact]
    public void AHeadingFoldsToTheNextOfItsLevel()
    {
        const string text = "\"Story\" by Me\n" +       // 0
                            "\n" +
                            "Chapter 1 - Rooms\n" +      // 2
                            "\n" +
                            "The Lab is a room.\n" +     // 4
                            "\n" +
                            "Chapter 2 - People\n" +     // 6
                            "\n" +
                            "Bob is a man.";             // 8
        Assert.Equal([new FoldRange(2, 4, true), new FoldRange(6, 8, true)], Ranges(text));
    }

    [Fact]
    public void AHigherHeadingEnclosesLowerOnes()
    {
        const string text = "Part 1 - Outside\n" +       // 0
                            "\n" +
                            "Section 1 - Lawn\n" +       // 2
                            "\n" +
                            "The Lawn is a room.\n" +    // 4
                            "\n" +
                            "Section 2 - Shed\n" +       // 6
                            "\n" +
                            "The Shed is a room.\n" +    // 8
                            "\n" +
                            "Part 2 - Inside\n" +        // 10
                            "\n" +
                            "The Hall is a room.";       // 12
        Assert.Equal(
            [new FoldRange(0, 8, true), new FoldRange(2, 4, true), new FoldRange(6, 8, true), new FoldRange(10, 12, true)],
            Ranges(text));
    }

    [Fact]
    public void ARuleBodyFoldsUnderItsFirstLine()
    {
        const string text = "When play begins:\n" +      // 0
                            "\tsay \"Hello.\";\n" +
                            "\tif the player is in the Lab:\n" + // 2
                            "\t\tsay \"Here.\";\n" +
                            "\tsay \"Bye.\".\n" +        // 4
                            "\n" +
                            "The Lab is a room.";
        Assert.Equal([new FoldRange(0, 4, false), new FoldRange(2, 3, false)], Ranges(text));
    }

    [Fact]
    public void AHeadingMustStandAlone()
    {
        const string text = "The Lab is a room.\n" +
                            "Chapter 1 is a thing.\n" +
                            "\n" +
                            "Bob is a man.";
        Assert.Empty(Ranges(text));
    }

    [Fact]
    public void FoldsKeepTheirFirstLineShown()
    {
        var document = new TextDocument("Chapter 1 - Rooms\n\nThe Lab is a room.\nThe Hall is a room.");
        var folding = Assert.Single(Inform7Folding.Foldings(document, 4));
        Assert.Equal("Chapter 1 - Rooms".Length, folding.StartOffset);
        Assert.Equal(document.TextLength, folding.EndOffset);
    }
}
