// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkLibrary.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Dispatch;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>The streams: opening and closing them, and the characters written and read.</summary>
public sealed partial class GlkLibrary
{
    /// <summary>The stream, if it is one of this library's and still open; else a warning and null.</summary>
    private LibraryStream? LiveStream(GlkStream? str, string function)
    {
        if (str is LibraryStream stream && streams.Contains(stream))
            return stream;
        Warn(function + ": invalid id.");
        return null;
    }

    private void AddStream(LibraryStream str)
    {
        streams.Add(str);
        Register(str, GiDispatch.gidisp_Class_Stream);
    }

    /// <summary>Forgets a stream: it is no longer current, nor any window's echo stream.</summary>
    private void RemoveStream(LibraryStream str)
    {
        if (ReferenceEquals(currentStream, str))
            currentStream = null;
        foreach (var window in windows)
        {
            if (ReferenceEquals(window.EchoStream, str))
                window.EchoStream = null;
        }

        if (str is ArrayStream { Registered: true } array)
            GliUnregisterArr?.Invoke(array.BufferObject, array.Length, array.TypeDescription, array.ArrayRock);
        Unregister(str, GiDispatch.gidisp_Class_Stream);
        streams.Remove(str);
        str.Close();
    }

    /// <summary>Closes every file stream still open, so that what was written is kept.</summary>
    private void CloseFiles()
    {
        foreach (var str in streams.OfType<FileRefStream>().ToList())
            str.Close();
    }

    public override GlkStream? StreamOpenMemory(Ptr<byte> buf, uint buflen, uint fmode, uint rock) =>
        OpenMemory(buf, default, buflen, false, fmode, rock);

    public override GlkStream? StreamOpenMemoryUni(Ptr<uint> buf, uint buflen, uint fmode, uint rock) =>
        OpenMemory(default, buf, buflen, true, fmode, rock);

    private ArrayStream? OpenMemory(Ptr<byte> buf, Ptr<uint> ubuf, uint buflen, bool uni, uint fmode, uint rock)
    {
        if (fmode is not (filemode_Read or filemode_Write or filemode_ReadWrite))
        {
            Warn("stream_open_memory: illegal filemode");
            return null;
        }

        var str = new ArrayStream(buf, ubuf, buflen, uni, fmode, rock);
        AddStream(str);
        if (str.Length != 0 && GliRegisterArr is not null)
        {
            str.ArrayRock = GliRegisterArr(str.BufferObject, buflen, str.TypeDescription);
            str.Registered = true;
        }

        return str;
    }

    public override void StreamClose(GlkStream? str, StreamResult? result)
    {
        if (LiveStream(str, "stream_close") is not { } stream)
            return;
        if (stream is WindowStream)
        {
            Warn("stream_close: cannot close window stream");
            return;
        }

        if (result is not null)
        {
            result.ReadCount = stream.ReadCount;
            result.WriteCount = stream.WriteCount;
        }

        RemoveStream(stream);
    }

    public override GlkStream? StreamIterate(GlkStream? str, Ptr<uint> rockptr) =>
        Iterate(streams, str as LibraryStream, rockptr, s => s.Rock, "stream_iterate");

    public override uint StreamGetRock(GlkStream? str) => LiveStream(str, "stream_get_rock")?.Rock ?? 0;

    public override void StreamSetPosition(GlkStream? str, int pos, uint seekmode) =>
        LiveStream(str, "stream_set_position")?.SetPosition(pos, seekmode);

    public override uint StreamGetPosition(GlkStream? str) => LiveStream(str, "stream_get_position")?.Position ?? 0;

    public override void StreamSetCurrent(GlkStream? str)
    {
        if (str is null)
        {
            currentStream = null;
            return;
        }

        if (LiveStream(str, "stream_set_current") is { } stream)
            currentStream = stream;
    }

    public override GlkStream? StreamGetCurrent() => currentStream;

    // ----- Output -----

    /// <summary>Prints a character to a stream.</summary>
    private void Put(GlkStream? str, uint ch, string function) => Writable(str, function)?.PutChar(ch);

    /// <summary>
    /// The stream to print to, if it can be printed to; else null, with a warning. (When
    /// there is no current stream, what is printed to it simply goes nowhere: the functions
    /// that print to the current stream check that first.)
    /// </summary>
    private LibraryStream? Writable(GlkStream? str, string function)
    {
        if (str is null)
        {
            Warn(function + ": invalid id.");
            return null;
        }

        if (LiveStream(str, function) is not { } stream)
            return null;
        if (!stream.Writable)
        {
            Warn(function + ": cannot write to read-only stream.");
            return null;
        }

        return stream;
    }

    public override void PutChar(byte ch) => PutIfCurrent(ch, "put_char");

    public override void PutCharStream(GlkStream? str, byte ch) => Put(str, ch, "put_char_stream");

    public override void PutCharUni(uint ch) => PutIfCurrent(ch, "put_char_uni");

    public override void PutCharStreamUni(GlkStream? str, uint ch) => Put(str, ch, "put_char_stream_uni");

    public override void PutString(Ptr<byte> s) => PutCStringIfCurrent(s, "put_string");

    public override void PutStringStream(GlkStream? str, Ptr<byte> s) => PutCString(str, s, "put_string_stream");

    public override void PutStringUni(Ptr<uint> s) => PutCStringUniIfCurrent(s, "put_string_uni");

    public override void PutStringStreamUni(GlkStream? str, Ptr<uint> s) => PutCStringUni(str, s, "put_string_stream_uni");

    public override void PutBuffer(Ptr<byte> buf, uint len) => PutBytesIfCurrent(buf, len, "put_buffer");

    public override void PutBufferStream(GlkStream? str, Ptr<byte> buf, uint len) => PutBytes(str, buf, len, "put_buffer_stream");

    public override void PutBufferUni(Ptr<uint> buf, uint len) => PutWordsIfCurrent(buf, len, "put_buffer_uni");

    public override void PutBufferStreamUni(GlkStream? str, Ptr<uint> buf, uint len) => PutWords(str, buf, len, "put_buffer_stream_uni");

    private void PutIfCurrent(uint ch, string function)
    {
        if (currentStream is not null)
            Put(currentStream, ch, function);
    }

    private void PutCStringIfCurrent(Ptr<byte> s, string function)
    {
        if (currentStream is not null)
            PutCString(currentStream, s, function);
    }

    private void PutCStringUniIfCurrent(Ptr<uint> s, string function)
    {
        if (currentStream is not null)
            PutCStringUni(currentStream, s, function);
    }

    private void PutBytesIfCurrent(Ptr<byte> buf, uint len, string function)
    {
        if (currentStream is not null)
            PutBytes(currentStream, buf, len, function);
    }

    private void PutWordsIfCurrent(Ptr<uint> buf, uint len, string function)
    {
        if (currentStream is not null)
            PutWords(currentStream, buf, len, function);
    }

    private void PutCString(GlkStream? str, Ptr<byte> s, string function)
    {
        if (Writable(str, function) is not { } stream || s.IsNull)
            return;
        for (var i = 0; s[i] != 0; i++)
            stream.PutChar(s[i]);
    }

    private void PutCStringUni(GlkStream? str, Ptr<uint> s, string function)
    {
        if (Writable(str, function) is not { } stream || s.IsNull)
            return;
        for (var i = 0; s[i] != 0; i++)
            stream.PutChar(s[i]);
    }

    private void PutBytes(GlkStream? str, Ptr<byte> buf, uint len, string function)
    {
        if (Writable(str, function) is not { } stream || buf.IsNull)
            return;
        for (var i = 0; i < len; i++)
            stream.PutChar(buf[i]);
    }

    private void PutWords(GlkStream? str, Ptr<uint> buf, uint len, string function)
    {
        if (Writable(str, function) is not { } stream || buf.IsNull)
            return;
        for (var i = 0; i < len; i++)
            stream.PutChar(buf[i]);
    }

    /// <summary>An unknown style counts as normal.</summary>
    private static uint KnownStyle(uint styl) => styl < style_NUMSTYLES ? styl : style_Normal;

    public override void SetStyle(uint styl) => currentStream?.SetStyle(KnownStyle(styl));

    public override void SetStyleStream(GlkStream? str, uint styl) => LiveStream(str, "set_style_stream")?.SetStyle(KnownStyle(styl));

    public override void SetHyperlink(uint linkval) => currentStream?.SetLink(linkval);

    public override void SetHyperlinkStream(GlkStream? str, uint linkval) => LiveStream(str, "set_hyperlink_stream")?.SetLink(linkval);

    // ----- Input -----

    /// <summary>The stream, if it can be read; else a warning and null.</summary>
    private LibraryStream? Readable(GlkStream? str, string function)
    {
        if (LiveStream(str, function) is not { } stream)
            return null;
        if (!stream.Readable)
        {
            Warn(function + ": cannot read from write-only stream.");
            return null;
        }

        return stream;
    }

    public override int GetCharStream(GlkStream? str)
    {
        if (Readable(str, "get_char_stream") is not { } stream)
            return -1;

        // A character beyond Latin-1 comes back as a question mark through this call.
        var ch = stream.GetChar();
        return ch > 0xFF ? '?' : ch;
    }

    public override int GetCharStreamUni(GlkStream? str) => Readable(str, "get_char_stream_uni")?.GetChar() ?? -1;

    public override uint GetBufferStream(GlkStream? str, Ptr<byte> buf, uint len)
    {
        if (Readable(str, "get_buffer_stream") is not { } stream || buf.IsNull)
            return 0;

        // A file of bytes is read a block at a time: a story file is read this way.
        if (stream is EncodedStream { IsUnicode: false } encoded)
            return (uint)encoded.ReadBlock(buf.AsSpan((int)len));

        uint count = 0;
        while (count < len)
        {
            var ch = stream.GetChar();
            if (ch < 0)
                break;
            buf[(int)count++] = ch > 0xFF ? (byte)'?' : (byte)ch;
        }

        return count;
    }

    public override uint GetBufferStreamUni(GlkStream? str, Ptr<uint> buf, uint len)
    {
        if (Readable(str, "get_buffer_stream_uni") is not { } stream || buf.IsNull)
            return 0;

        uint count = 0;
        while (count < len)
        {
            var ch = stream.GetChar();
            if (ch < 0)
                break;
            buf[(int)count++] = unchecked((uint)ch);
        }

        return count;
    }

    /// <summary>
    /// Up to one less than <paramref name="len"/> characters, or through a newline, then a
    /// terminating zero, returning the count without the zero.
    /// </summary>
    public override uint GetLineStream(GlkStream? str, Ptr<byte> buf, uint len)
    {
        if (Readable(str, "get_line_stream") is not { } stream || buf.IsNull || len == 0)
            return 0;

        uint count = 0;
        while (count < len - 1)
        {
            var ch = stream.GetChar();
            if (ch < 0)
                break;
            buf[(int)count++] = ch > 0xFF ? (byte)'?' : (byte)ch;
            if (ch == '\n')
                break;
        }

        buf[(int)count] = 0;
        return count;
    }

    public override uint GetLineStreamUni(GlkStream? str, Ptr<uint> buf, uint len)
    {
        if (Readable(str, "get_line_stream_uni") is not { } stream || buf.IsNull || len == 0)
            return 0;

        uint count = 0;
        while (count < len - 1)
        {
            var ch = stream.GetChar();
            if (ch < 0)
                break;
            buf[(int)count++] = unchecked((uint)ch);
            if (ch == '\n')
                break;
        }

        buf[(int)count] = 0;
        return count;
    }

    // ----- Resource streams -----

    public override GlkStream? StreamOpenResource(uint filenum, uint rock) => OpenResource(filenum, false, rock);

    public override GlkStream? StreamOpenResourceUni(uint filenum, uint rock) => OpenResource(filenum, true, rock);

    /// <summary>
    /// A stream that reads a data resource: one given with <see cref="AddDataResource"/>, or
    /// a <c>TEXT</c>, <c>BINA</c> or <c>FORM</c> chunk of the Blorb file; null for none.
    /// </summary>
    private ResourceStream? OpenResource(uint number, bool uni, uint rock)
    {
        ReadOnlyMemory<byte> data;
        bool binary;
        if (dataResources.TryGetValue(number, out var given))
        {
            (data, binary) = given;
        }
        else
        {
            if (LoadResource(GiBlorb.giblorb_ID_Data, number) is not { } resource)
                return null;
            switch (resource.ChunkType)
            {
                case "TEXT":
                    binary = false;
                    break;
                case "BINA":
                case "FORM":
                    binary = true;
                    break;
                default:
                    return null;
            }

            data = resource.Data;
        }

        var str = new ResourceStream(data, number, uni, !binary, rock);
        AddStream(str);
        return str;
    }
}
