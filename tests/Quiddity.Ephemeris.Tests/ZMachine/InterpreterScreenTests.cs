// Derived from Rezrov: tests/Rezrov.Tests/InterpreterScreenTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Execution;
using Quiddity.Ephemeris.ZMachine.Screen;
using static Quiddity.Ephemeris.Tests.ZMachine.Assembler;

namespace Quiddity.Ephemeris.Tests.ZMachine;

/// <summary>
/// The screen opcodes of section 8, run through the interpreter with a
/// recording screen so that both the model's state and what reached the
/// frontend can be checked.
/// </summary>
public partial class InterpreterTests
{
    private const int Table = 0x300;

    [Fact]
    public void TextGoesToWhicheverWindowIsSelected()
    {
        var screen = new RecordingScreen(20, 10);
        var run = Execute(
            new Assembler()
                .Variable(Op.SplitWindow, true, Small(2))
                .Variable(Op.SetWindow, true, Small(1))
                .Variable(Op.SetCursor, true, Small(1), Small(3))
                .Short0(Op.Print).Text("hi")
                .Variable(Op.SetWindow, true, Small(0))
                .Short0(Op.Print).Text("lo")
                .Quit(),
            screen: screen);

        // [zm op:split_window], [zm op:set_window], [zm op:set_cursor]
        var model = run.Interpreter.Screen!;
        Assert.Equal(2, model.UpperWindow.Lines);
        Assert.Equal("  hi", model.UpperWindow.RowText(1)[..4]);
        Assert.Equal("lo", screen.Text);
        Assert.Equal(ScreenModel.Lower, model.CurrentWindow);
    }

    [Fact]
    public void ACursorBelowTheSplitSplitsTheWindowWithoutADiagnostic()
    {
        // [zm 8.7.2.3.1] Inform 7's DrawStatusLine sets the cursor in the
        // status window before it sets the window's height, so the first
        // status line of every Inform 7 story does this: the window is
        // split to contain the row, and nothing is reported.
        var run = Execute(
            new Assembler()
                .Variable(Op.SetWindow, true, Small(1))
                .Variable(Op.SetCursor, true, Small(1), Small(1))
                .Short0(Op.Print).Text("room")
                .Variable(Op.SetWindow, true, Small(0))
                .Quit(),
            screen: new RecordingScreen(20, 10));

        var model = run.Interpreter.Screen!;
        Assert.Equal(1, model.UpperWindow.Lines);
        Assert.Equal("room", model.UpperWindow.RowText(1)[..4]);
        Assert.Empty(run.Interpreter.RuntimeErrors);
    }

    [Fact]
    public void ACursorOutsideAnyWindowIsReported()
    {
        // A row before the first, a column off the edge, and a row the
        // screen hasn't the lines for are the story's errors: reported,
        // and the cursor kept within the window.
        var run = Execute(
            new Assembler()
                .Variable(Op.SplitWindow, true, Small(2))
                .Variable(Op.SetWindow, true, Small(1))
                .Variable(Op.SetCursor, true, Small(0), Small(2))
                .Variable(Op.SetCursor, true, Small(1), Small(99))
                .Variable(Op.SetCursor, true, Small(50), Small(1))
                .Variable(Op.SetWindow, true, Small(0))
                .Quit(),
            screen: new RecordingScreen(20, 10));

        var errors = run.Interpreter.RuntimeErrors;
        Assert.Equal(3, errors.Count);
        Assert.All(errors, e => Assert.Contains("is outside the upper window", e, StringComparison.Ordinal));
        Assert.True(run.Interpreter.Screen!.UpperWindow.Lines <= 10);
    }

    [Fact]
    public void GetCursorWritesTheUpperWindowsPositionEvenFromTheLowerWindow()
    {
        var run = Execute(
            new Assembler()
                .Variable(Op.SplitWindow, true, Small(3))
                .Variable(Op.SetWindow, true, Small(1))
                .Variable(Op.SetCursor, true, Small(2), Small(4))
                .Variable(Op.GetCursor, true, Large(Table))
                .Variable(Op.SetWindow, true, Small(0))
                .Variable(Op.GetCursor, true, Large(Table + 4))
                .Quit(),
            screen: new RecordingScreen());

        // [zm op:get_cursor] and [zm 8.7.2.3.2]
        var memory = run.Interpreter.Memory;
        Assert.Equal((2, 4), (memory.ReadWord(Table), memory.ReadWord(Table + 2)));
        Assert.Equal((2, 4), (memory.ReadWord(Table + 4), memory.ReadWord(Table + 6)));
    }

    [Fact]
    public void EraseWindowReportsNumbersThatNameNoWindow()
    {
        var run = Execute(
            new Assembler()
                .Variable(Op.SplitWindow, true, Small(3))
                .Variable(Op.EraseWindow, true, Large(0xFFFF))
                .Variable(Op.EraseWindow, true, Small(5))
                .Variable(Op.SetWindow, true, Small(7))
                .Quit(),
            screen: new RecordingScreen());

        // [zm op:erase_window] -1 unsplits; 5 and window 7 are not
        // windows before Version 6.
        Assert.Equal(0, run.Interpreter.Screen!.UpperWindow.Lines);
        Assert.Equal(2, run.Interpreter.RuntimeErrors.Count);
        Assert.Contains("erase_window", run.Interpreter.RuntimeErrors[0]);
        Assert.Contains("set_window", run.Interpreter.RuntimeErrors[1]);
    }

    [Fact]
    public void EraseLineOnlyActsOnAValueOfOne()
    {
        var screen = new RecordingScreen();
        Execute(
            new Assembler()
                .Variable(Op.EraseLine, true, Small(2))
                .Variable(Op.EraseLine, true, Small(1))
                .Quit(),
            screen: screen);

        // [zm op:erase_line]
        Assert.Equal(1, screen.LineErasures);
    }

    [Fact]
    public void SetTextStyleChangesTheRunsAndRejectsUnknownBits()
    {
        var screen = new RecordingScreen();
        var run = Execute(
            new Assembler()
                .Variable(Op.SetTextStyle, true, Small(2))
                .Short0(Op.Print).Text("bold")
                .Variable(Op.SetTextStyle, true, Small(0))
                .Short0(Op.Print).Text("plain")
                .Variable(Op.SetTextStyle, true, Small(16))
                .Quit(),
            screen: screen);

        // [zm op:set_text_style]
        Assert.Equal(("bold", TextStyle.Bold), (screen.Runs[0].Text, screen.Runs[0].Attributes.Style));
        Assert.Equal(("plain", TextStyle.Roman), (screen.Runs[1].Text, screen.Runs[1].Attributes.Style));
        Assert.Contains("set_text_style", Assert.Single(run.Interpreter.RuntimeErrors));
    }

    [Fact]
    public void BufferModeSwitchesWordBufferingOff()
    {
        var screen = new RecordingScreen();
        var run = Execute(
            new Assembler()
                .Variable(Op.BufferMode, true, Small(0))
                .Short0(Op.Print).Text("abc")
                .Quit(),
            screen: screen);

        // [zm op:buffer_mode] With buffering off every character is
        // sent on its own.
        Assert.False(run.Interpreter.Screen!.IsBuffering);
        Assert.Equal(3, screen.Runs.Count);
    }

    [Fact]
    public void SetColourAndSetTrueColourChangeTheColors()
    {
        var run = Execute(
            new Assembler()
                .Long(Op.SetColour, Small(3), Small(4))
                .Long(Op.SetColour, Small(10), Small(2))
                .Ext(13, Large(0x7FFF), Large(0x0000))
                .Quit(),
            screen: new RecordingScreen());

        // [zm op:set_colour] Red on green, then an illegal Version 6
        // color, then [zm op:set_true_colour] white on black.
        var model = run.Interpreter.Screen!;
        Assert.Equal((ScreenColor.White, ScreenColor.Black), (model.Foreground, model.Background));
        Assert.Contains("set_colour", Assert.Single(run.Interpreter.RuntimeErrors));
    }

    [Fact]
    public void SetFontStoresThePreviousFontOrZero()
    {
        var run = Execute(
            new Assembler()
                .Ext(4, Small(4)).Store(G0)
                .Ext(4, Small(2)).Store(G1)
                .Ext(4, Small(0)).Store(G2)
                .Quit(),
            screen: new RecordingScreen());

        // [zm op:set_font]
        Assert.Equal(1, run.Global(G0));
        Assert.Equal(0, run.Global(G1));
        Assert.Equal(4, run.Global(G2));
    }

    [Fact]
    public void PrintTablePrintsARectangleDownFromTheCursor()
    {
        var screen = new RecordingScreen(20, 10);
        var run = Execute(
            new Assembler()
                .Variable(Op.SplitWindow, true, Small(3))
                .Variable(Op.SetWindow, true, Small(1))
                .Variable(Op.SetCursor, true, Small(2), Small(2))
                .Variable(Op.PrintTable, true, Large(Table), Small(3), Small(2), Small(1))
                .Variable(Op.SetWindow, true, Small(0))
                .Variable(Op.PrintTable, true, Large(Table), Small(3))
                .Quit(),
            story => "abcXdefX"u8.CopyTo(story.Bytes.AsSpan(Table)),
            screen: screen);

        // [zm op:print_table] Width 3, height 2, skipping the X between
        // rows in the upper window; a single row in the lower.
        var model = run.Interpreter.Screen!;
        Assert.Equal(" abc", model.UpperWindow.RowText(2)[..4]);
        Assert.Equal(" def", model.UpperWindow.RowText(3)[..4]);
        Assert.Equal("abc", screen.Text);
    }

    [Fact]
    public void PrintUnicodeAndCheckUnicodeAgreeWithTheScreen()
    {
        var screen = new RecordingScreen();
        screen.Unprintable.Add('☺');
        var run = Execute(
            new Assembler()
                .Ext(11, Large(0xE9))
                .Ext(12, Large(0xE9)).Store(G0)
                .Ext(12, Large('☺')).Store(G1)
                .Ext(12, Large('€')).Store(G2)
                .Quit(),
            screen: screen);

        // [zm op:print_unicode] and [zm op:check_unicode]: e-acute can be
        // shown and typed, the euro sign shown but not typed, and the
        // face neither.
        Assert.Equal("é", screen.Text);
        Assert.Equal(3, run.Global(G0));
        Assert.Equal(0, run.Global(G1));
        Assert.Equal(1, run.Global(G2));
    }

    [Fact]
    public void ShowStatusIsANop()
    {
        var screen = new RecordingScreen(30, 10);
        var run = Execute(
            new Assembler()
                .Long(Op.Store, Small(G0), Small(2))
                .Short0(Op.ShowStatus)
                .Quit(),
            screen: screen);

        // [zm op:show_status] Outside Version 3 it does nothing at all.
        Assert.Equal("", screen.Text);
        Assert.Empty(run.Interpreter.RuntimeErrors);
    }

    [Fact]
    public void TheHostSetsTheInterpreterNumberAndVersionAndHasTheLastWordOnTheHeader()
    {
        var story = new Story(ZMachineVersion.V8);
        var memory = new ZMemory(story.Bytes);
        var adjusted = 0;
        var options = new InterpreterOptions
        {
            InterpreterNumber = InterpreterNumber.DecSystem20,
            InterpreterVersion = (byte)'F',
            AdjustHeader = header =>
            {
                adjusted++;
                header.ScreenHeightLines = 24;
                header.ScreenWidthCharacters = 70;
            },
        };

        var interpreter = new Interpreter(memory, new TextWriterScreen(new StringWriter()), new ScriptedInput(), options);
        var written = interpreter.Header;

        // [zm 11.1.3] and [zm 11.1.3.1] as the host asked, and the
        // dimensions the host wrote over the interpreter's own.
        Assert.Equal(InterpreterNumber.DecSystem20, written.InterpreterNumber);
        Assert.Equal((byte)'F', written.InterpreterVersion);
        Assert.Equal((70, 24), (written.ScreenWidthCharacters, written.ScreenHeightLines));
        Assert.Equal(1, adjusted);
    }

    [Fact]
    public void TheHostsHeaderChangesSurviveARestart()
    {
        var adjusted = 0;
        var run = Execute(
            new Assembler()
                .Variable(Op.Loadb, false, Large(0x10), Small(1)).Store(0)
                .Short1(Op.Jz, Var(0)).Branch(false, 9)
                .Variable(Op.Storeb, true, Large(0x10), Small(1), Small(2))
                .Short0(Op.Restart)
                .Quit(),
            options: new InterpreterOptions
            {
                AdjustHeader = header =>
                {
                    adjusted++;
                    header.ScreenHeightLines = 25;
                },
            });

        // [zm 6.1.3] The fields are written again after a restart, and
        // the host is asked again.
        Assert.Equal(2, adjusted);
        Assert.Equal(25, run.Story.Bytes[0x20]);
    }

    [Fact]
    public void TheScreenHearsOfSplitsWindowsCursorsAndErasures()
    {
        var screen = new RecordingScreen(20, 10);
        Execute(
            new Assembler()
                .Variable(Op.SplitWindow, true, Small(2))
                .Variable(Op.SetWindow, true, Small(1))
                .Variable(Op.SetCursor, true, Small(2), Small(3))
                .Variable(Op.PrintChar, true, Small('x'))
                .Variable(Op.EraseLine, true, Small(1))
                .Variable(Op.SetWindow, true, Small(0))
                .Variable(Op.BufferMode, true, Small(0))
                .Variable(Op.EraseWindow, true, Small(1))
                .Quit(),
            screen: screen);

        // The notifications a frontend that keeps its own copy of the
        // screen needs, after the erasure that starts every game.
        var events = screen.Events.SkipWhile(e => e != "split 2").ToArray();
        Assert.Equal(
            ["split 2", "window 1", "cursor 2,3", "upper 2,3 x", "erase line 2,4", "window 0", "buffer off", "erase 1", "ended"],
            events);
    }

    [Fact]
    public void AStreamOfTextIsInfinitelyTall()
    {
        var story = new Story(ZMachineVersion.V5);
        var memory = new ZMemory(story.Bytes);
        var screen = new TextWriterScreen(new StringWriter());

        var interpreter = new Interpreter(memory, screen, new ScriptedInput());
        var header = interpreter.Header;

        // [zm 8.4.1] 255 lines means infinite, which a stream is, and
        // [zm 8.4.1 deviates] is said so despite the standard's advice,
        // since a game that sizes its work by the height must see the
        // number that other interpreters' plain frontends give it.
        Assert.Equal((80, 255), (header.ScreenWidthCharacters, header.ScreenHeightLines));
        Assert.Equal((80, 255), (header.ScreenWidthUnits, header.ScreenHeightUnits));
    }

    [Fact]
    public void TheHeaderDescribesTheScreen()
    {
        var story = new Story(ZMachineVersion.V5);
        story.PutWord(0x10, 0x01D8);
        var memory = new ZMemory(story.Bytes);
        var screen = new RecordingScreen(60, 20);

        var interpreter = new Interpreter(memory, screen, new ScriptedInput());
        var header = interpreter.Header;

        // [zm 8.4] and [zm 8.4.3] Sizes, [zm 8.1.1] 1 by 1 units,
        // [zm 8.3.3] default colors, [zm 11.1.3] interpreter number and
        // version, [zm 11.1.5] the standard obeyed.
        Assert.Equal((60, 20), (header.ScreenWidthCharacters, header.ScreenHeightLines));
        Assert.Equal((60, 20), (header.ScreenWidthUnits, header.ScreenHeightUnits));
        Assert.Equal((1, 1), (header.FontWidthUnits, header.FontHeightUnits));
        Assert.Equal(((byte)ScreenColor.Blue, (byte)ScreenColor.White), (header.DefaultBackgroundColor, header.DefaultForegroundColor));
        Assert.Equal(InterpreterNumber.IbmPc, header.InterpreterNumber);
        Assert.Equal((byte)'E', header.InterpreterVersion);
        Assert.Equal((1, 1), (header.StandardRevisionMajor, header.StandardRevisionMinor));

        // [zm 8.3.3] and [zm 8.7.1.1] Colors, bold, italic, and fixed
        // pitch are all available here; timed input is not.
        Assert.Equal(
            Flags1.ColorsAvailable | Flags1.BoldfaceAvailable
                | Flags1.ItalicAvailable | Flags1.FixedSpaceAvailable,
            header.Flags1);

        // [zm 11.1.2] The story asked for pictures, undo, colors, sound,
        // and menus; colors survive since [zm 8.3.4] that bit is the
        // game's own, and [zm 6.1.4] undo survives because it is
        // provided.
        Assert.Equal(Flags2.WantsColors | Flags2.WantsUndo, header.Flags2);
    }

    [Fact]
    public void RestartPutsTheScreenBackAsAtTheStart()
    {
        var run = Execute(
            new Assembler()
                .Variable(Op.Loadb, false, Large(0x10), Small(1)).Store(0)
                .Short1(Op.Jz, Var(0)).Branch(false, 15)
                .Variable(Op.SplitWindow, true, Small(2))
                .Long(Op.Store, Small(G0), Small(1))
                .Variable(Op.Storeb, true, Large(0x10), Small(1), Small(2))
                .Short0(Op.Restart)
                .Quit(),
            screen: new RecordingScreen());

        // [zm 6.1.3] and [zm 8.7.3.3]
        Assert.Equal(0, run.Global(G0));
        Assert.Equal(0, run.Interpreter.Screen!.UpperWindow.Lines);
    }

}
