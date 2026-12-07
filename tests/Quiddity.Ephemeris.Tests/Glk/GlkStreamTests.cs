// Derived from Rezrov: tests/Rezrov.Tests/GlkStreamTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;
using static Quiddity.Ephemeris.Tests.Glk.GlkTesting;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>Memory streams, the current stream, and reading and writing characters.</summary>
public class GlkStreamTests
{
    [Fact]
    public void AMemoryStreamWritesBytesAndCountsWhatDoesNotFit()
    {
        var (glk, _) = Library();
        var buffer = new byte[4];
        var str = glk.StreamOpenMemory(new Ptr<byte>(buffer), 4, filemode_Write, 9);
        glk.StreamSetCurrent(str);

        glk.Print("abcdef");
        glk.PutCharUni(0x263A);
        var result = new StreamResult();
        glk.StreamClose(str, result);

        // Everything past the end is thrown away, but still counted.
        Assert.Equal("abcd"u8.ToArray(), buffer);
        Assert.Equal(7u, result.WriteCount);
        Assert.Equal(0u, result.ReadCount);
        Assert.Null(glk.StreamGetCurrent());
    }

    [Fact]
    public void AByteStreamStoresAQuestionMarkForACharacterBeyondLatin1()
    {
        var (glk, _) = Library();
        var buffer = new byte[2];
        var str = glk.StreamOpenMemory(new Ptr<byte>(buffer), 2, filemode_Write, 0);

        glk.PutCharStreamUni(str, 0xE9);
        glk.PutCharStreamUni(str, 0x263A);

        Assert.Equal(new byte[] { 0xE9, (byte)'?' }, buffer);
    }

    [Fact]
    public void AUnicodeMemoryStreamReadsBackWhatWasWritten()
    {
        var (glk, _) = Library();
        var buffer = new uint[8];
        var str = glk.StreamOpenMemoryUni(new Ptr<uint>(buffer), 8, filemode_ReadWrite, 0);

        glk.PutStringStreamUni(str, U("a☺b\nc"));
        glk.StreamSetPosition(str, 0, seekmode_Start);
        var line = new Ptr<uint>(new uint[8]);
        var count = glk.GetLineStreamUni(str, line, 8);

        Assert.Equal(4u, count);
        Assert.Equal(new uint[] { 'a', 0x263A, 'b', '\n', 0 }, line.AsSpan(5).ToArray());
        Assert.Equal('c', glk.GetCharStreamUni(str));
        Assert.Equal(5u, glk.StreamGetPosition(str));
    }

    [Fact]
    public void TheEndOfAWriteStreamIsAsFarAsWasWritten()
    {
        var (glk, _) = Library();
        var buffer = new byte[10];
        var str = glk.StreamOpenMemory(new Ptr<byte>(buffer), 10, filemode_Write, 0);
        glk.PutStringStream(str, C("abc"));

        // A seek from the end measures from the furthest point written, not the buffer's end.
        glk.StreamSetPosition(str, -1, seekmode_End);
        glk.PutCharStream(str, (byte)'X');

        Assert.Equal("abX"u8.ToArray(), buffer[..3]);
        Assert.Equal(3u, glk.StreamGetPosition(str));
    }

    [Fact]
    public void AReadStreamStopsAtTheEndOfItsBuffer()
    {
        var (glk, _) = Library();
        var buffer = "hi\nthere"u8.ToArray();
        var str = glk.StreamOpenMemory(new Ptr<byte>(buffer), (uint)buffer.Length, filemode_Read, 0);
        var line = new Ptr<byte>(new byte[10]);

        Assert.Equal(3u, glk.GetLineStream(str, line, 10));
        Assert.Equal(5u, glk.GetBufferStream(str, line, 10));
        Assert.Equal(-1, glk.GetCharStream(str));
        var result = new StreamResult();
        glk.StreamClose(str, result);
        Assert.Equal(8u, result.ReadCount);
    }

    [Fact]
    public void AStreamCannotBeUsedTheWayItWasNotOpened()
    {
        var (glk, host) = Library();
        var buffer = new byte[4];
        var read = glk.StreamOpenMemory(new Ptr<byte>(buffer), 4, filemode_Read, 0);
        var story = glk.OpenMain();

        glk.PutCharStream(read, (byte)'x');
        Assert.Equal(-1, glk.GetCharStream(glk.WindowGetStream(story)));
        glk.StreamClose(glk.WindowGetStream(story), null);

        Assert.Equal(3, host.Warnings.Count);
        Assert.NotNull(glk.WindowGetStream(story));
    }

    [Fact]
    public void StreamsIterateInTheOrderTheyWereMadeWithTheirRocks()
    {
        var (glk, _) = Library();
        var buffer = new byte[4];
        var a = glk.StreamOpenMemory(new Ptr<byte>(buffer), 4, filemode_Write, 5);
        var story = glk.OpenMain();
        var rock = new Ptr<uint>(new uint[1]);

        Assert.Same(a, glk.StreamIterate(null, rock));
        Assert.Equal(5u, rock.Value);
        Assert.Same(glk.WindowGetStream(story), glk.StreamIterate(a, rock));
        Assert.Equal(0u, rock.Value);
        Assert.Null(glk.StreamIterate(glk.WindowGetStream(story), rock));
    }

    [Fact]
    public void PrintingWithNoCurrentStreamGoesNowhere()
    {
        var (glk, host) = Library();
        glk.OpenMain();
        glk.StreamSetCurrent(null);

        glk.Print("lost");

        Assert.Empty(host.Warnings);
        Assert.DoesNotContain(host.Log, l => l.StartsWith("print", StringComparison.Ordinal));
    }

    [Fact]
    public void HyperlinksAreCarriedWithTheText()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        glk.SetWindow(story);

        glk.Print("go ");
        glk.SetHyperlink(7);
        glk.Print("north");
        glk.SetHyperlink(0);
        glk.FlushOutput();

        Assert.Equal(["print 1 style 0 link 0: go ", "print 1 style 0 link 7: north"], host.Log.Skip(2).Take(2));
    }
}
