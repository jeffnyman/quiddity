// Derived from Rezrov: tests/Rezrov.Tests/GlkWindowTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;
using static Quiddity.Ephemeris.Tests.Glk.GlkTesting;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>The window tree: opening, splitting, sizing, closing, and what the host is told.</summary>
public class GlkWindowTests
{
    [Fact]
    public void TheFirstWindowFillsTheDisplay()
    {
        var (glk, host) = Library();

        var window = glk.WindowOpen(null, 0, 0, wintype_TextBuffer, 7)!;

        // With no windows, the split arguments are ignored and the window takes the whole
        // display.
        Assert.Same(window, glk.WindowGetRoot());
        Assert.Equal((40u, 10u), glk.Size(window));
        Assert.Equal(7u, glk.WindowGetRock(window));
        Assert.Null(glk.WindowGetParent(window));
        Assert.Equal(["open 1 type 3 rock 7 parent 0", "arranged 1@0,0:40x10"], host.Log);
    }

    [Fact]
    public void SplittingMakesAPairWithTheNewWindowAsKey()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();

        var status = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 2, wintype_TextGrid, 2)!;

        // The split window is replaced by a pair holding both, the new window above and sized.
        var pair = glk.WindowGetRoot();
        Assert.Equal(wintype_Pair, glk.WindowGetType(pair));
        Assert.Same(pair, glk.WindowGetParent(status));
        Assert.Same(pair, glk.WindowGetParent(story));
        Assert.Same(story, glk.WindowGetSibling(status));
        Assert.Same(status, glk.WindowGetSibling(story));
        Assert.Equal((40u, 2u), glk.Size(status));
        Assert.Equal((40u, 8u), glk.Size(story));
        Assert.Equal((0u, 0u), glk.Size(pair));

        var method = new Ptr<uint>(new uint[1]);
        var size = new Ptr<uint>(new uint[1]);
        var key = new Ptr<GlkWindow?>(new GlkWindow?[1]);
        glk.WindowGetArrangement(pair, method, size, key);
        Assert.Equal(winmethod_Above | winmethod_Fixed, method.Value);
        Assert.Equal(2u, size.Value);
        Assert.Same(status, key.Value);

        // The host hears of both new windows with their parent, and of the layout in tree order.
        Assert.Equal("open 2 type 4 rock 2 parent 3", host.Log[2]);
        Assert.Equal("open 3 type 1 rock 0 parent 0", host.Log[3]);
        Assert.Equal("arranged 3@0,0:0x0 2@0,0:40x2 1@0,2:40x8", host.Log[4]);
        var info = host.Window(3);
        Assert.Equal(new GlkSplit(2, 1, winmethod_Above | winmethod_Fixed, 2, 2), info.Split);
    }

    [Fact]
    public void ProportionalSplitsDivideByPercentage()
    {
        var (glk, _) = Library();
        var a = glk.OpenMain();

        var b = glk.WindowOpen(a, winmethod_Left | winmethod_Proportional, 25, wintype_TextBuffer, 2)!;

        Assert.Equal((10u, 10u), glk.Size(b));
        Assert.Equal((30u, 10u), glk.Size(a));
    }

    [Fact]
    public void TheLayoutPlacesWindowsAsWellAsSizingThem()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var status = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 2, wintype_TextGrid, 2)!;
        var side = glk.WindowOpen(story, winmethod_Right | winmethod_Proportional, 25, wintype_TextBuffer, 3)!;

        // The status line is at the top, the story below it, and the side window takes the
        // right quarter of the story's space.
        Assert.Equal((0, 0, 40, 2), Place(host.Window(Id(status))));
        Assert.Equal((0, 2, 30, 8), Place(host.Window(Id(story))));
        Assert.Equal((30, 2, 10, 8), Place(host.Window(Id(side))));

        // Closing the status line moves the rest up to the top.
        glk.WindowClose(status, null);
        Assert.Equal((0, 0, 30, 10), Place(host.Window(Id(story))));
        Assert.Equal((30, 0, 10, 10), Place(host.Window(Id(side))));

        static (int, int, int, int) Place(GlkWindowInfo w) => (w.Left, w.Top, w.Columns, w.Rows);
    }

    [Fact]
    public void ClosingAChildGivesItsSpaceToTheSibling()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var status = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 2, wintype_TextGrid, 2)!;
        glk.SetWindow(status);
        glk.Print("abc");
        var result = new StreamResult();

        glk.WindowClose(status, result);

        // The pair goes with the window, the sibling becomes the root, and the counts come back.
        Assert.Same(story, glk.WindowGetRoot());
        Assert.Null(glk.WindowGetParent(story));
        Assert.Equal((40u, 10u), glk.Size(story));
        Assert.Equal(3u, result.WriteCount);
        Assert.Null(glk.StreamGetCurrent());
        Assert.Contains("close 2", host.Log);
        Assert.Contains("close 3", host.Log);
        Assert.Equal("arranged 1@0,0:40x10", host.Log[^1]);
    }

    [Fact]
    public void ClosingTheRootClosesEverything()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 2, wintype_TextGrid, 2);

        glk.WindowClose(glk.WindowGetRoot(), null);

        Assert.Null(glk.WindowGetRoot());
        Assert.Null(glk.WindowIterate(null, default));
        Assert.Null(glk.StreamIterate(null, default));
        Assert.Equal(3, host.Log.Count(l => l.StartsWith("close ", StringComparison.Ordinal)));
        Assert.Equal("arranged ", host.Log[^1]);
    }

    [Fact]
    public void IterationWalksWindowsInTheOrderTheyWereMadeWithTheirRocks()
    {
        var (glk, _) = Library();
        var a = glk.OpenMain(10);
        var b = glk.WindowOpen(a, winmethod_Below | winmethod_Fixed, 3, wintype_TextGrid, 20)!;
        var rock = new Ptr<uint>(new uint[1]);

        var first = glk.WindowIterate(null, rock);
        Assert.Same(a, first);
        Assert.Equal(10u, rock.Value);
        var second = glk.WindowIterate(first, rock);
        Assert.Same(b, second);
        Assert.Equal(20u, rock.Value);
        var pair = glk.WindowIterate(second, rock);
        Assert.Equal(wintype_Pair, glk.WindowGetType(pair));
        Assert.Equal(0u, rock.Value);
        Assert.Null(glk.WindowIterate(pair, rock));
        Assert.Equal(0u, rock.Value);
    }

    [Fact]
    public void WindowIdsAreNeverReused()
    {
        var (glk, _) = Library();
        var a = glk.OpenMain();
        var b = glk.WindowOpen(a, winmethod_Below | winmethod_Fixed, 3, wintype_TextBuffer, 0)!;
        glk.WindowClose(b, null);

        var c = glk.WindowOpen(a, winmethod_Below | winmethod_Fixed, 3, wintype_TextBuffer, 0)!;

        Assert.Equal(4, Id(c));
    }

    [Fact]
    public void OnlyTheFirstWindowMayBeOpenedWithoutASplit()
    {
        var (glk, host) = Library();
        var a = glk.OpenMain();

        Assert.Null(glk.WindowOpen(null, 0, 0, wintype_TextBuffer, 0));
        Assert.Null(glk.WindowOpen(a, 0x7, 1, wintype_TextBuffer, 0));
        Assert.Null(glk.WindowOpen(a, winmethod_Above | winmethod_Fixed, 1, wintype_Pair, 0));
        Assert.Equal(3, host.Warnings.Count);
    }

    [Fact]
    public void AGraphicsWindowNeedsAHostThatDraws()
    {
        var (plain, _) = Library();
        var main = plain.OpenMain();
        Assert.Null(plain.WindowOpen(main, winmethod_Above | winmethod_Fixed, 50, wintype_Graphics, 0));

        var (glk, host) = Library(capable: true);
        host.CellWidth = 8;
        host.CellHeight = 16;
        var story = glk.OpenMain();

        // A fixed size in a graphics window's units is pixels, rounded up to whole cells.
        var picture = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 50, wintype_Graphics, 0)!;

        Assert.Equal((320u, 64u), glk.Size(picture));
        Assert.Equal((40u, 6u), glk.Size(story));
        Assert.Equal((320, 64), (host.Window(Id(picture)).Width, host.Window(Id(picture)).Height));
    }

    [Fact]
    public void AKeyWindowClosedLeavesItsSizedChildNothing()
    {
        var (glk, _) = Library();
        var story = glk.OpenMain();
        var bottom = glk.WindowOpen(story, winmethod_Below | winmethod_Fixed, 3, wintype_TextBuffer, 0)!;
        var corner = glk.WindowOpen(bottom, winmethod_Right | winmethod_Fixed, 5, wintype_TextBuffer, 0)!;

        // The pair of story and the bottom pair still has the bottom window as its key, and
        // when that goes, its sized child (now the corner window) gets nothing.
        glk.WindowClose(bottom, null);

        Assert.Equal((40u, 0u), glk.Size(corner));
        Assert.Equal((40u, 10u), glk.Size(story));
    }

    [Fact]
    public void ChangingTheArrangementResizesAndCanSwapSides()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var status = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 2, wintype_TextGrid, 2)!;
        var pair = glk.WindowGetRoot();

        glk.WindowSetArrangement(pair, winmethod_Below | winmethod_Fixed, 4, null);

        // The status window keeps the size, now four rows, on the other side.
        Assert.Equal((40u, 4u), glk.Size(status));
        Assert.Equal(6, host.Window(Id(status)).Top);

        // A pair cannot turn from top-and-bottom to side-by-side.
        glk.WindowSetArrangement(pair, winmethod_Left | winmethod_Fixed, 4, null);
        Assert.Equal((40u, 4u), glk.Size(status));
        Assert.Single(host.Warnings);
    }

    [Fact]
    public void ResizingTheDisplayLaysTheWindowsOutAgainAndTellsTheStory()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var status = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 1, wintype_TextGrid, 2)!;
        host.Width = 60;
        host.Height = 20;
        host.Events.Enqueue(GlkHostEvent.Arrange);

        var ev = glk.Select();

        Assert.Equal(evtype_Arrange, ev.Type);
        Assert.Null(ev.Win);
        Assert.Equal((60u, 1u), glk.Size(status));
        Assert.Equal((60u, 19u), glk.Size(story));
    }

    [Fact]
    public void TextBufferOutputReachesTheHostInRunsOfOneStyle()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        glk.SetWindow(story);

        glk.Print("Hello, ");
        glk.SetStyle(style_Emphasized);
        glk.Print("world");
        glk.SetStyle(style_Normal);
        glk.PutCharUni(0x263A);
        glk.WindowClear(story);

        Assert.Equal(
            [
                "print 1 style 0 link 0: Hello, ",
                "print 1 style 1 link 0: world",
                "print 1 style 0 link 0: ☺",
                "clear 1",
            ],
            host.Log.Skip(2));
    }

    [Fact]
    public void AGridKeepsItsCharactersAndWrapsAtTheEdge()
    {
        var (glk, host) = Library(width: 5);
        var story = glk.OpenMain();
        var grid = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 2, wintype_TextGrid, 0)!;
        glk.SetWindow(grid);

        glk.WindowMoveCursor(grid, 3, 0);
        glk.Print("abcdefgh");
        glk.FlushOutput();

        // The run breaks at the end of a row, and the last row stops taking text.
        Assert.Equal(["   ab", "cdefg"], glk.GridRows(Id(grid)));
        Assert.Contains("cursor 2 to 3,0", host.Log);
        Assert.Contains("grid 2 at 3,0 style 0 link 0: ab", host.Log);
        Assert.Contains("grid 2 at 0,1 style 0 link 0: cdefg", host.Log);

        glk.WindowClear(grid);
        Assert.Equal(["     ", "     "], glk.GridRows(Id(grid)));
    }

    [Fact]
    public void AnEchoStreamGetsACopyOfAWindowsOutput()
    {
        var (glk, _) = Library();
        var story = glk.OpenMain();
        var buffer = new byte[10];
        var memory = glk.StreamOpenMemory(new Ptr<byte>(buffer), 10, filemode_Write, 0);
        glk.WindowSetEchoStream(story, memory);
        glk.SetWindow(story);

        glk.Print("echo");

        Assert.Same(memory, glk.WindowGetEchoStream(story));
        Assert.Equal("echo"u8.ToArray(), buffer[..4]);

        // A window cannot echo to itself.
        glk.WindowSetEchoStream(story, glk.WindowGetStream(story));
        Assert.Same(memory, glk.WindowGetEchoStream(story));

        // Closing the echo stream stops the echo.
        glk.StreamClose(memory, null);
        Assert.Null(glk.WindowGetEchoStream(story));
    }
}
