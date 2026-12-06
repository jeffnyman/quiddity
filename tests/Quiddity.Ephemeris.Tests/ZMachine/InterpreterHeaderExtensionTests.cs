// Derived from Rezrov: tests/Rezrov.Tests/InterpreterHeaderExtensionTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.


namespace Quiddity.Ephemeris.Tests.ZMachine;

/// <summary>
/// [zm 11.1.7] The header extension table: what the interpreter writes
/// there.
/// </summary>
public partial class InterpreterTests
{
    private const int Extension = 0x600;

    private static void GiveExtensionTable(Story story, int words, int flags3)
    {
        // [zm 11.1.7] The word at $36 points at a table whose first word
        // counts the words after it.
        story.PutWord(0x36, Extension);
        story.PutWord(Extension, words);
        story.PutWord(Extension + 8, flags3);
    }

    [Fact]
    public void TheExtensionGetsTheTrueDefaultColorsAndACleanFlags3()
    {
        var five = Execute(new Assembler().Quit(), story => GiveExtensionTable(story, 6, 0x00FF), screen: new RecordingScreen());

        // [zm 11.1.7.3] Words 5 and 6 hold the true colors behind the
        // defaults, white on blue here; [zm 11.1.7.4] the transparency
        // bit is provided in Version 6 only, so [zm 11.1.7.4.1] every
        // bit is cleared here.
        Assert.Equal(0x7FFF, five.Interpreter.Memory.ReadWord(Extension + 10));
        Assert.Equal(0x59A0, five.Interpreter.Memory.ReadWord(Extension + 12));
        Assert.Equal(0, five.Interpreter.Header.Flags3);
    }

    [Fact]
    public void AShortExtensionTableIsLeftAlone()
    {
        var run = Execute(new Assembler().Quit(), story => GiveExtensionTable(story, 3, 0x00FF), screen: new RecordingScreen());

        // [zm 11.1.7.2] Writing past the end of the table does nothing,
        // so the bytes beyond it keep whatever the story put there.
        Assert.Equal(0x00FF, run.Interpreter.Memory.ReadWord(Extension + 8));
        Assert.Equal(0, run.Interpreter.Memory.ReadWord(Extension + 10));
    }
}
