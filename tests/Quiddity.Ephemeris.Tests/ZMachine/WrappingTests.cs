// Derived from Rezrov: tests/Rezrov.Tests/WrappingTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using System.Text;
using Quiddity.Ephemeris.ZMachine;
using Quiddity.Ephemeris.ZMachine.Screen;

namespace Quiddity.Ephemeris.Tests.ZMachine;

/// <summary>
/// [zm 7.2] Where the lower window's text breaks when the model does the
/// wrapping, pinned end to end.
/// </summary>
/// <remarks>
/// A frontend that declares <see cref="ScreenCapabilities.WrapsText"/>
/// is handed the model's line breaks, and the passage here reaches every
/// rule at once. The expected layouts were measured rather than worked
/// out by hand, because the job of this test is to notice a change, not
/// to argue that the current answer is the best one.
/// </remarks>
public class WrappingTests
{
    /// <summary>
    /// A passage chosen to reach every rule at once: ordinary prose, a
    /// word longer than the narrow screens, lines the game ends itself,
    /// and a line that comes out exactly the width of the screen.
    /// </summary>
    private const string Passage =
        "You are standing in an open field west of a white house, with a "
        + "boarded front door.\n"
        + "There is a small mailbox here.\n"
        + "A rubber mat saying 'Welcome to Zork!' lies by the door.\n"
        + "The antidisestablishmentarianism of it all is remarkable.\n";

    [Theory]
    [InlineData(80)]
    [InlineData(64)]
    [InlineData(40)]
    [InlineData(20)]
    [InlineData(12)]
    public void TheLowerWindowBreaksWhereItAlwaysHas(int width)
    {
        Assert.Equal(Expected(width), Grid(width));
    }

    [Fact]
    public void AnUnbufferedPassageBreaksWhereTheWidthRunsOut()
    {
        // [zm 8.8.3.1.2.2] With buffering off there is no word to keep
        // whole, so the break falls wherever the line ends.
        var (screen, model) = Make(16, 8);
        model.SetBuffering(false);

        Say(model, "Here is an abacus and a bead");

        Assert.Equal(["Here is an abacu", "s and a bead"], Written(screen));
    }

    [Fact]
    public void BreaksTheWidthForcedAreToldApartFromTheGamesOwn()
    {
        // A frontend that keeps its text forgets the first kind before
        // laying the text out again at another width, and keeps the
        // second. A space that lands exactly at the edge is swallowed,
        // and reported, rather than starting the next line.
        var (screen, model) = Make(20, 20);

        Say(model, "one two three four five six\nseven\naaaa bbbb cccc ddddd eee");

        Assert.Equal(["one two three four", "five six", "seven", "aaaa bbbb cccc ddddd", "eee"], Written(screen));
        Assert.Equal(2, screen.Wraps);
        Assert.Equal(2, screen.NewLines);
        Assert.Equal(1, screen.SwallowedSpaces);
    }

    [Fact]
    public void TheUpperWindowFollowsTheScreensWidth()
    {
        // [zm 8.7.2.1] The upper window is as wide as the screen. It
        // used to be given the width the screen had when the game
        // started and keep it forever, so a window opened narrow left
        // a Version 4 or later game, which draws its own status line
        // up here, unable ever to reach the rest of the screen.
        var (screen, model) = Make(30, 10);

        model.SplitWindow(1);
        model.SetWindow(ScreenModel.Upper);
        model.SetCursor(1, 1);

        Assert.Equal(30, model.UpperWindow.Width);

        screen.Width = 70;
        model.SetCursor(1, 1);

        Assert.Equal(70, model.UpperWindow.Width);

        // And the game can now write out to the new edge.
        Assert.True(model.SetCursor(1, 70));
    }

    [Fact]
    public void WhatTheUpperWindowSaysSurvivesAResize()
    {
        // The game is not told to redraw and may not for several
        // turns, so a stale status line beats an empty one.
        var (screen, model) = Make(40, 10);

        model.SplitWindow(1);
        model.SetWindow(ScreenModel.Upper);
        model.SetCursor(1, 1);

        foreach (var character in "Cragne Manor")
        {
            model.Print(character);
        }

        screen.Width = 70;

        // The fit happens when the machine next has anything to do
        // with the upper window, so the game taking its next turn is
        // what has to be made to happen here.
        model.SetCursor(1, 1);

        Assert.Equal(70, model.UpperWindow.Width);
        Assert.StartsWith("Cragne Manor", model.UpperWindow.RowText(1));
    }

    /// <summary>The whole of the lower window, as lines of text.</summary>
    private static string Grid(int width)
    {
        var (screen, model) = Make(width, 40);

        Say(model, Passage);

        return string.Join("\n", Written(screen));
    }

    /// <summary>
    /// Prints a passage the way a game does: one character at a time,
    /// with [zm op:new_line] for the end of a line rather than a
    /// newline character in the stream, which the model would take for
    /// part of a word.
    /// </summary>
    private static void Say(ScreenModel model, string passage)
    {
        foreach (var character in passage)
        {
            if (character == '\n')
            {
                model.NewLine();
            }
            else
            {
                model.Print(character);
            }
        }

        model.Flush();
    }

    /// <summary>
    /// The lower window's lines, with the blank to the right of each
    /// taken off and the empty lines above and below dropped.
    /// </summary>
    private static string[] Written(WrappingScreen screen) =>
        screen.Text.Split('\n')
            .Select(line => line.TrimEnd())
            .SkipWhile(line => line.Length == 0)
            .Reverse()
            .SkipWhile(line => line.Length == 0)
            .Reverse()
            .ToArray();

    private static (WrappingScreen Screen, ScreenModel Model) Make(int width, int height)
    {
        var bytes = new byte[2048];
        bytes[0] = (byte)ZMachineVersion.V5;
        bytes[0x04] = 0x04;
        bytes[0x06] = 0x04;
        bytes[0x08] = 0x03;
        bytes[0x09] = 0x80;
        bytes[0x0A] = 0x02;
        bytes[0x0C] = 0x01;
        bytes[0x0E] = 0x04;
        bytes[0x0381] = 6;

        var memory = new ZMemory(bytes);
        var header = new StoryHeader(memory);
        var screen = new WrappingScreen { Width = width, Height = height };

        return (screen, new ScreenModel(screen, header, memory));
    }

    /// <summary>
    /// A screen that lets the model wrap but not page, whose width can
    /// change under it, and that counts each kind of line break.
    /// </summary>
    private sealed class WrappingScreen : IScreen
    {
        private readonly StringBuilder _text = new();

        public int Width { get; set; }

        public int Height { get; set; }

        public ScreenCapabilities Capabilities => ScreenCapabilities.WrapsText | ScreenCapabilities.FixedPitch;

        public ScreenColor DefaultForeground => ScreenColor.White;

        public ScreenColor DefaultBackground => ScreenColor.Black;

        public string Text => _text.ToString();

        public int NewLines { get; private set; }

        public int Wraps { get; private set; }

        public int SwallowedSpaces { get; private set; }

        public bool CanPrint(char character) => true;

        public void Print(string text, TextAttributes attributes) => _text.Append(text);

        public void NewLine()
        {
            NewLines++;
            _text.Append('\n');
        }

        public void WrapLine()
        {
            Wraps++;
            _text.Append('\n');
        }

        public void SwallowedSpace(TextAttributes attributes) => SwallowedSpaces++;

        public void EraseLowerWindow(ScreenColor background) => _text.Clear();

        public void EraseToEndOfLine(ScreenColor background)
        {
        }

        public void MorePrompt() => throw new InvalidOperationException("A screen that does not page was asked to.");

        public void UpdateUpperWindow(ScreenModel model)
        {
        }
    }

    /// <summary>
    /// What the passage comes out as at each width. Measured from the
    /// code as it stands rather than worked out by hand, because the
    /// job of this test is to notice a change, not to argue that the
    /// current answer is the best one.
    /// </summary>
    private static string Expected(int width) => width switch
    {
        80 => """
            You are standing in an open field west of a white house, with a boarded front
            door.
            There is a small mailbox here.
            A rubber mat saying 'Welcome to Zork!' lies by the door.
            The antidisestablishmentarianism of it all is remarkable.
            """,

        64 => """
            You are standing in an open field west of a white house, with a
            boarded front door.
            There is a small mailbox here.
            A rubber mat saying 'Welcome to Zork!' lies by the door.
            The antidisestablishmentarianism of it all is remarkable.
            """,

        40 => """
            You are standing in an open field west
            of a white house, with a boarded front
            door.
            There is a small mailbox here.
            A rubber mat saying 'Welcome to Zork!'
            lies by the door.
            The antidisestablishmentarianism of it
            all is remarkable.
            """,

        // [zm 7.2] The long word is wider than this screen, so the
        // promise to keep a word whole does not cover it and it breaks
        // where the line runs out, from wherever it happened to start.
        20 => """
            You are standing in
            an open field west
            of a white house,
            with a boarded front
            door.
            There is a small
            mailbox here.
            A rubber mat saying
            'Welcome to Zork!'
            lies by the door.
            The antidisestablish
            mentarianism of it
            all is remarkable.
            """,

        12 => """
            You are
            standing in
            an open
            field west
            of a white
            house, with
            a boarded
            front door.
            There is a
            small
            mailbox
            here.
            A rubber mat
            saying
            'Welcome to
            Zork!' lies
            by the door.
            The antidise
            stablishment
            arianism of
            it all is
            remarkable.
            """,

        _ => throw new ArgumentOutOfRangeException(nameof(width)),
    };
}
