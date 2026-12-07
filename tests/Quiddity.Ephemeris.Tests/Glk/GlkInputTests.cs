// Derived from Rezrov: tests/Rezrov.Tests/GlkInputTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;
using static Quiddity.Ephemeris.Tests.Glk.GlkTesting;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>Line, character, mouse, hyperlink and timer events, and waiting for them.</summary>
public class GlkInputTests
{
    [Fact]
    public void ALineGoesIntoTheBufferAndIsEchoedInTheInputStyle()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var buffer = new byte[10];
        glk.RequestLineEvent(story, new Ptr<byte>(buffer), 10, 0);
        host.Events.Enqueue(GlkHostEvent.Line(1, "look"));

        var ev = glk.Select();

        Assert.Equal((evtype_LineInput, 4u, 0u), (ev.Type, ev.Val1, ev.Val2));
        Assert.Same(story, ev.Win);
        Assert.Equal("look"u8.ToArray(), buffer[..4]);
        var request = Assert.Single(host.Requests).Lines.Single();
        Assert.Equal(new GlkLineRequest(1, "", 10, false, true, []), request with { Terminators = [] });
        glk.FlushOutput();
        Assert.Equal("print 1 style 8 link 0: look\n", host.Log[^1]);
    }

    [Fact]
    public void ALineLongerThanTheBufferIsCutAndOneBeyondLatin1IsAQuestionMark()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var buffer = new byte[3];
        glk.RequestLineEvent(story, new Ptr<byte>(buffer), 3, 0);
        host.Events.Enqueue(GlkHostEvent.Line(1, "☺bcdef"));

        var ev = glk.Select();

        Assert.Equal(3u, ev.Val1);
        Assert.Equal("?bc"u8.ToArray(), buffer);

        // The echo is what went into the buffer.
        glk.FlushOutput();
        Assert.Equal("?bc\n", host.TextOf(1));
    }

    [Fact]
    public void AUnicodeLineKeepsEveryCharacterAndPreloadedTextIsOffered()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var buffer = new uint[10];
        buffer[0] = 'g';
        buffer[1] = 'o';
        glk.RequestLineEventUni(story, new Ptr<uint>(buffer), 10, 2);
        host.Events.Enqueue(GlkHostEvent.Line(1, "go ☺"));

        var ev = glk.Select();

        Assert.Equal("go", host.Requests[0].Lines[0].InitialText);
        Assert.True(host.Requests[0].Lines[0].Unicode);
        Assert.Equal(4u, ev.Val1);
        Assert.Equal(new uint[] { 'g', 'o', ' ', 0x263A }, buffer[..4]);
    }

    [Fact]
    public void EchoCanBeTurnedOffAndTheEchoStreamGetsTheLineWhenItIsOn()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var transcript = new byte[20];
        glk.WindowSetEchoStream(story, glk.StreamOpenMemory(new Ptr<byte>(transcript), 20, filemode_Write, 0));
        var buffer = new byte[10];

        glk.RequestLineEvent(story, new Ptr<byte>(buffer), 10, 0);
        host.Events.Enqueue(GlkHostEvent.Line(1, "one"));
        glk.Select();
        glk.SetEchoLineEvent(story, 0);
        glk.RequestLineEvent(story, new Ptr<byte>(buffer), 10, 0);
        host.Events.Enqueue(GlkHostEvent.Line(1, "two"));
        glk.Select();
        glk.FlushOutput();

        Assert.False(host.Requests[1].Lines[0].Echo);
        Assert.Equal("one\n", host.TextOf(1));
        Assert.Equal("one\n"u8.ToArray(), transcript[..4]);
        Assert.Equal(0, transcript[4]);
    }

    [Fact]
    public void ALineEndedByATerminatorSaysWhichOnlyIfItWasAllowed()
    {
        var (glk, host) = Library(capable: true);
        var story = glk.OpenMain();
        var keys = new Ptr<uint>([keycode_Escape, 'x', keycode_Func1]);
        glk.SetTerminatorsLineEvent(story, keys, 3);
        var buffer = new byte[10];

        glk.RequestLineEvent(story, new Ptr<byte>(buffer), 10, 0);
        host.Events.Enqueue(GlkHostEvent.Line(1, "ab", keycode_Escape));
        var ev = glk.Select();
        Assert.Equal(keycode_Escape, ev.Val2);
        Assert.Equal([keycode_Escape, keycode_Func1], host.Requests[0].Lines[0].Terminators);

        glk.RequestLineEvent(story, new Ptr<byte>(buffer), 10, 0);
        host.Events.Enqueue(GlkHostEvent.Line(1, "ab", keycode_Up));
        Assert.Equal(0u, glk.Select().Val2);
    }

    [Fact]
    public void CancellingALineGivesWhatWasTypedSoFar()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var buffer = new byte[10];
        glk.RequestLineEvent(story, new Ptr<byte>(buffer), 10, 0);
        host.Partial = "ta";
        var ev = new GlkEvent();

        glk.CancelLineEvent(story, ev);

        Assert.Equal((evtype_LineInput, 2u), (ev.Type, ev.Val1));
        Assert.Equal("ta"u8.ToArray(), buffer[..2]);

        // With no request, there is no event.
        glk.CancelLineEvent(story, ev);
        Assert.Equal(evtype_None, ev.Type);
    }

    [Fact]
    public void AWindowHasOneKeyboardRequestAtATime()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        glk.RequestCharEvent(story);

        glk.RequestLineEvent(story, new Ptr<byte>(new byte[4]), 4, 0);
        glk.RequestCharEventUni(story);

        Assert.Equal(2, host.Warnings.Count);
    }

    [Fact]
    public void AKeyBeyondLatin1IsAQuestionMarkThroughTheLatin1Request()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();

        glk.RequestCharEvent(story);
        host.Events.Enqueue(GlkHostEvent.Key(1, 0x263A));
        Assert.Equal('?', glk.Select().Val1);

        glk.RequestCharEvent(story);
        host.Events.Enqueue(GlkHostEvent.Key(1, keycode_Left));
        Assert.Equal(keycode_Left, glk.Select().Val1);

        glk.RequestCharEventUni(story);
        host.Events.Enqueue(GlkHostEvent.Key(1, 0x263A));
        var ev = glk.Select();
        Assert.Equal((evtype_CharInput, 0x263Au), (ev.Type, ev.Val1));
        Assert.False(host.Requests[0].Keys[0].Unicode);
        Assert.True(host.Requests[2].Keys[0].Unicode);
    }

    [Fact]
    public void InputForAWindowThatDidNotAskIsIgnored()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        glk.RequestCharEvent(story);
        host.Events.Enqueue(GlkHostEvent.Line(1, "nobody asked"));
        host.Events.Enqueue(GlkHostEvent.Timer);
        host.Events.Enqueue(GlkHostEvent.Key(1, 'y'));

        var ev = glk.Select();

        Assert.Equal('y', ev.Val1);
        Assert.Equal(3, host.Requests.Count);
    }

    [Fact]
    public void ClicksAndHyperlinksAreReportedOnceForTheWindowsThatAsked()
    {
        var (glk, host) = Library(capable: true);
        var story = glk.OpenMain();
        var grid = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 1, wintype_TextGrid, 0)!;
        glk.RequestMouseEvent(grid);
        glk.RequestMouseEvent(story);
        glk.RequestHyperlinkEvent(story);

        host.Events.Enqueue(GlkHostEvent.Mouse(Id(grid), 3, 0));
        var click = glk.Select();
        host.Events.Enqueue(GlkHostEvent.Mouse(Id(grid), 4, 0));
        host.Events.Enqueue(GlkHostEvent.Hyperlink(1, 12));
        var link = glk.Select();

        Assert.Equal((evtype_MouseInput, 3u, 0u), (click.Type, click.Val1, click.Val2));
        Assert.Same(grid, click.Win);
        Assert.Equal([Id(grid)], host.Requests[0].MouseWindows);
        Assert.Equal([1], host.Requests[0].HyperlinkWindows);
        Assert.Equal((evtype_Hyperlink, 12u), (link.Type, link.Val1));
        Assert.Empty(host.Requests[1].MouseWindows);
    }

    [Fact]
    public void TheTimerGoesOffWhenItIsDueAndNotBefore()
    {
        var clock = new ManualClock();
        var (glk, host) = Library(capable: true, clock: clock);
        var story = glk.OpenMain();
        glk.RequestTimerEvents(500);
        var poll = new GlkEvent();

        glk.SelectPoll(poll);
        Assert.Equal(evtype_None, poll.Type);

        clock.Advance(TimeSpan.FromMilliseconds(200));
        glk.RequestCharEvent(story);
        host.Events.Enqueue(GlkHostEvent.Timer);
        Assert.Equal(evtype_Timer, glk.Select().Type);
        Assert.Equal(500u, host.Requests[0].TimerInterval);
        Assert.Equal(TimeSpan.FromMilliseconds(300), host.Requests[0].TimeUntilTimer);

        // Due by the clock, it is given before anything is waited for, by select and poll.
        clock.Advance(TimeSpan.FromMilliseconds(500));
        Assert.Equal(evtype_Timer, glk.Select().Type);
        clock.Advance(TimeSpan.FromMilliseconds(500));
        glk.SelectPoll(poll);
        Assert.Equal(evtype_Timer, poll.Type);
        Assert.Single(host.Requests);

        // Stopped, it never goes off.
        glk.RequestTimerEvents(0);
        host.Events.Enqueue(GlkHostEvent.Timer);
        host.Events.Enqueue(GlkHostEvent.Key(1, 'k'));
        Assert.Equal(evtype_CharInput, glk.Select().Type);
        Assert.Null(host.Requests[^1].TimeUntilTimer);
    }

    [Fact]
    public void TheHostCanEndTheRun()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        glk.RequestCharEvent(story);

        Assert.Equal(GlkRunEnd.Stopped, Assert.Throws<GlkStoppedException>(() => glk.Select()).End);
        host.Events.Enqueue(GlkHostEvent.InputEnded);
        Assert.Equal(GlkRunEnd.InputEnded, Assert.Throws<GlkStoppedException>(() => glk.Select()).End);
    }

    [Fact]
    public void ClosingAWindowWithALineRequestGivesTheBufferBack()
    {
        var (glk, _) = Library();
        var story = glk.OpenMain();
        var given = new List<string>();
        glk.GliRegisterArr = (array, length, type) =>
        {
            given.Add("lend " + length + " " + type);
            return default;
        };
        glk.GliUnregisterArr = (array, length, type, rock) => given.Add("return " + length + " " + type);

        glk.RequestLineEventUni(story, new Ptr<uint>(new uint[6]), 6, 0);
        glk.WindowClose(story, null);

        Assert.Equal(["lend 6 &+#!Iu", "return 6 &+#!Iu"], given);
    }
}
