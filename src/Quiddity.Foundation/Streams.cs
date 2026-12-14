// Ported from inweb, foundation module: Chapter 2/Streams.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>Text encodings for file streams and narrow strings (upstream's <c>UTF8_ENC</c> and <c>ISO_ENC</c>).</summary>
public enum TextEncoding
{
    Utf8 = 1,
    IsoLatin1 = 2,
}

/// <summary>
/// Operations on text streams. As upstream, every operation accepts the null
/// stream, which discards output and reads as empty.
/// </summary>
public static class Streams
{
    // ------------------------------------------------------------------------
    // Creating streams

    /// <summary>A new, empty memory stream (upstream's <c>TEMPORARY_TEXT</c> and <c>Str::new</c>).</summary>
    public static TextStream NewInMemory() => new();

    /// <summary>Wraps a writable .NET stream as a file stream with the given encoding.</summary>
    internal static TextStream OverStream(Stream stream, TextEncoding encoding, bool ownsStream)
    {
        var ts = new TextStream { file = new FileSink(stream, ownsStream) };
        ts.flags |= encoding switch
        {
            TextEncoding.Utf8 => TextStream.FileEncodingUtf8,
            TextEncoding.IsoLatin1 => TextStream.FileEncodingIso,
            _ => InternalErrorException.Raise<int>("stream has unknown text encoding"),
        };
        return ts;
    }

    /// <summary>Opens a file stream writing to <paramref name="stream"/>, which the text stream then owns.</summary>
    public static TextStream OpenToFile(Stream stream, TextEncoding encoding) => OverStream(stream, encoding, ownsStream: true);

    /// <summary>Opens a text file for writing, or returns null if it cannot be opened.</summary>
    public static TextStream? OpenToFile(FoundationModule f, Filename name, TextEncoding encoding) =>
        Filenames.OpenForWriting(f, name) is { } handle ? OverStream(handle, encoding, ownsStream: true) : null;

    /// <summary>Opens a text file for appending, or returns null if it cannot be opened.</summary>
    public static TextStream? OpenToFileAppend(FoundationModule f, Filename name, TextEncoding encoding) =>
        Filenames.OpenForWriting(f, name, append: true) is { } handle ? OverStream(handle, encoding, ownsStream: true) : null;

    public static bool UsesUtf8(TextStream? stream) =>
        stream is not null && (stream.flags & TextStream.FileEncodingUtf8) != 0;

    // ------------------------------------------------------------------------
    // Flags

    public static void EnableXmlEscapes(TextStream? stream)
    {
        if (stream is not null) stream.flags |= TextStream.UsesXmlEscapes;
    }

    public static void DisableXmlEscapes(TextStream? stream)
    {
        if (stream is not null) stream.flags &= ~TextStream.UsesXmlEscapes;
    }

    /// <summary>
    /// Makes <c>"</c> print as <c>~</c> in formatted output to this stream, as in an
    /// Inform 6 string. (Upstream also keeps a program-wide flag alongside this,
    /// which will be ported with its only client, the final code generator.)
    /// </summary>
    public static void EnableI6Escapes(TextStream? stream)
    {
        if (stream is not null) stream.flags |= TextStream.UsesI6Escapes;
    }

    public static void DisableI6Escapes(TextStream? stream)
    {
        if (stream is not null) stream.flags &= ~TextStream.UsesI6Escapes;
    }

    /// <summary>Whether <c>"</c> prints as <c>~</c> in formatted output to this stream (upstream's <c>Streams::I6_escapes_enabled</c>).</summary>
    public static bool I6EscapesEnabled(TextStream? stream) =>
        stream is not null && (stream.flags & TextStream.UsesI6Escapes) != 0;

    /// <summary>Allows <c>$</c> escapes (debugging-log writers) in formatted output to this stream.</summary>
    public static void EnableDebugging(TextStream? stream)
    {
        if (stream is not null) stream.flags |= TextStream.UsesLogEscapes;
    }

    public static void DisableDebugging(TextStream? stream)
    {
        if (stream is not null) stream.flags &= ~TextStream.UsesLogEscapes;
    }

    public static void MarkAsReadOnly(TextStream? stream)
    {
        if (stream is not null) stream.flags |= TextStream.ReadOnly;
    }

    // ------------------------------------------------------------------------
    // Converting to and from .NET strings and byte strings

    /// <summary>Writes a .NET string, code point by code point.</summary>
    public static void WriteWideString(TextStream? stream, string text)
    {
        foreach (var rune in text.EnumerateRunes()) PutC((uint)rune.Value, stream);
    }

    /// <summary>Writes bytes interpreted as ISO Latin-1 (each byte one code point).</summary>
    public static void WriteIsoString(TextStream? stream, ReadOnlySpan<byte> bytes)
    {
        foreach (var b in bytes) PutC(b, stream);
    }

    /// <summary>Writes bytes decoded as UTF-8, using the same lenient decoder as text files.</summary>
    public static void WriteUtf8String(TextStream? stream, ReadOnlySpan<byte> bytes)
    {
        var reader = new ByteReader(bytes.ToArray());
        var ufb = UnicodeFileBuffer.Create();
        uint c;
        while ((c = TextFiles.Utf8FGetC(reader, ref ufb)) != TextFiles.EndOfFile && c != 0)
            PutC(c, stream);
    }

    /// <summary>The contents as ISO Latin-1 bytes, with code points above 255 flattened to <c>?</c>.</summary>
    public static byte[] AsIsoString(TextStream? stream)
    {
        if (stream is null) return [];
        if (stream.file is not null) InternalErrorException.Raise("stream_get_text on file stream", "inweb/foundation-module/Chapter 2/Streams.w", 553);
        var bytes = new byte[stream.charsWritten];
        for (var i = 0; i < stream.charsWritten; i++)
        {
            var c = stream.memory[i];
            bytes[i] = c < 256 ? (byte)c : (byte)'?';
        }
        return bytes;
    }

    /// <summary>The contents as UTF-8 bytes, with invalid code points written as <c>?</c>.</summary>
    public static byte[] AsUtf8String(TextStream? stream)
    {
        if (stream is null) return [];
        if (stream.file is not null) InternalErrorException.Raise("stream_get_text on file stream", "inweb/foundation-module/Chapter 2/Streams.w", 570);
        var bytes = new List<byte>(stream.charsWritten);
        for (var i = 0; i < stream.charsWritten; i++) AppendUtf8(bytes, stream.memory[i]);
        return [.. bytes];
    }

    private static void AppendUtf8(List<byte> to, uint c)
    {
        if (c >= 0x200000)
        {
            to.Add((byte)'?');
        }
        else if (c >= 0x10000)
        {
            to.Add((byte)(0xF0 + (c >> 18)));
            to.Add((byte)(0x80 + ((c >> 12) & 0x3F)));
            to.Add((byte)(0x80 + ((c >> 6) & 0x3F)));
            to.Add((byte)(0x80 + (c & 0x3F)));
        }
        else if (c >= 0x800)
        {
            to.Add((byte)(0xE0 + (c >> 12)));
            to.Add((byte)(0x80 + ((c >> 6) & 0x3F)));
            to.Add((byte)(0x80 + (c & 0x3F)));
        }
        else if (c >= 0x80)
        {
            to.Add((byte)(0xC0 + (c >> 6)));
            to.Add((byte)(0x80 + (c & 0x3F)));
        }
        else
        {
            to.Add((byte)c);
        }
    }

    // ------------------------------------------------------------------------
    // Flush and close

    public static void Flush(TextStream? stream) => stream?.file?.Flush();

    /// <summary>Closes a stream; a file stream is flushed and its file closed.</summary>
    public static void Close(TextStream? stream)
    {
        if (stream is null) InternalErrorException.Raise("tried to close NULL stream", "inweb/foundation-module/Chapter 2/Streams.w", 646);
        if (stream!.closed) InternalErrorException.Raise("stream closed twice", "inweb/foundation-module/Chapter 2/Streams.w", 649);
        stream.closed = true;
        if (stream.file is not null)
        {
            stream.file.Close();
            stream.file = null;
            stream.flags |= TextStream.ReadOnly;
        }
    }

    // ------------------------------------------------------------------------
    // Writing

    /// <summary>Writes one character (upstream's <c>Streams::putc</c>).</summary>
    public static void PutC(uint c, TextStream? stream)
    {
        if (stream is null) return;
        if (c != '\n' && (stream.flags & TextStream.IndentPending) != 0)
        {
            stream.flags &= ~TextStream.IndentPending;
            var levels = (stream.flags & TextStream.IndentationMask) / TextStream.IndentationBase;
            for (var i = 0; i < levels; i++)
            {
                PutC(' ', stream); PutC(' ', stream); PutC(' ', stream); PutC(' ', stream);
            }
        }
        if ((stream.flags & TextStream.ReadOnly) != 0) InternalErrorException.Raise("modifying read-only stream", "inweb/foundation-module/Chapter 2/Streams.w", 700);
        if ((stream.flags & TextStream.UsesXmlEscapes) != 0)
        {
            switch (c)
            {
                case Characters.NewlineInString: Literal(stream, "<br>"); return;
                case '&': Literal(stream, "&amp;"); return;
                case '<': Literal(stream, "&lt;"); return;
                case '>': Literal(stream, "&gt;"); return;
            }
        }
        if (stream.file is { } sink)
        {
            if ((stream.flags & TextStream.FileEncodingUtf8) != 0)
            {
                WriteUtf8(sink, c);
            }
            else if ((stream.flags & TextStream.FileEncodingIso) != 0)
            {
                if (c >= 0x100) c = '?';
                sink.WriteByte((int)c);
            }
            else
            {
                InternalErrorException.Raise("stream has unknown text encoding", "inweb/foundation-module/Chapter 2/Streams.w", 717);
            }
            stream.charsWritten++;
        }
        else
        {
            if (c is >= 0x0300 and <= 0x036F && stream.charsWritten > 0)
            {
                var combined = Characters.CombineAccent(c, stream.memory[stream.charsWritten - 1]);
                if (combined != 0)
                {
                    c = combined;
                    stream.charsWritten--;
                }
            }
            stream.Append(c);
        }
        if (c == '\n') stream.flags |= TextStream.IndentPending;
    }

    private static void WriteUtf8(FileSink sink, uint c)
    {
        if (c >= 0x200000)
        {
            sink.WriteByte('?');
        }
        else if (c >= 0x10000)
        {
            sink.WriteByte((int)(0xF0 + (c >> 18)));
            sink.WriteByte((int)(0x80 + ((c >> 12) & 0x3F)));
            sink.WriteByte((int)(0x80 + ((c >> 6) & 0x3F)));
            sink.WriteByte((int)(0x80 + (c & 0x3F)));
        }
        else if (c >= 0x800)
        {
            sink.WriteByte((int)(0xE0 + (c >> 12)));
            sink.WriteByte((int)(0x80 + ((c >> 6) & 0x3F)));
            sink.WriteByte((int)(0x80 + (c & 0x3F)));
        }
        else if (c >= 0x80)
        {
            sink.WriteByte((int)(0xC0 + (c >> 6)));
            sink.WriteByte((int)(0x80 + (c & 0x3F)));
        }
        else
        {
            sink.WriteByte((int)c);
        }
    }

    /// <summary>Writes a C <c>char</c> value, where negative values stand for bytes 128 to 255.</summary>
    public static void PutCI(int c, TextStream? stream) => PutC(c >= 0 ? (uint)c : (uint)(c + 256), stream);

    /// <summary>Writes ASCII text with XML escapes switched off.</summary>
    public static void Literal(TextStream? stream, string text)
    {
        if (stream is null) return;
        var xml = stream.flags & TextStream.UsesXmlEscapes;
        stream.flags &= ~TextStream.UsesXmlEscapes;
        foreach (var ch in text) PutCI(ch, stream);
        stream.flags |= xml;
    }

    // ------------------------------------------------------------------------
    // Indentation

    public static void Indent(TextStream? stream)
    {
        if (stream is null) return;
        stream.flags += TextStream.IndentationBase;
    }

    /// <summary>
    /// Reduces the indentation by one level. Upstream reports a negative indentation
    /// as an internal error only if no other error has occurred; that check needs the
    /// error state, so callers which can underflow pass <paramref name="errorsHaveOccurred"/>.
    /// </summary>
    public static void Outdent(TextStream? stream, bool errorsHaveOccurred = false)
    {
        if (stream is null) return;
        if ((stream.flags & TextStream.IndentationMask) == 0)
        {
            if (!errorsHaveOccurred) InternalErrorException.Raise("stream indentation negative", "inweb/foundation-module/Chapter 2/Streams.w", 839);
            return;
        }
        stream.flags -= TextStream.IndentationBase;
    }

    public static void SetIndentation(TextStream? stream, int n)
    {
        if (stream is null) return;
        stream.flags = (stream.flags & ~TextStream.IndentationMask) + n * TextStream.IndentationBase;
    }

    public static int GetIndentation(TextStream? stream) =>
        stream is null ? 0 : (stream.flags & TextStream.IndentationMask) / TextStream.IndentationBase;

    // ------------------------------------------------------------------------
    // Positions and characters

    /// <summary>The number of characters written so far (upstream's <c>STREAM_EXTENT</c>).</summary>
    public static int GetPosition(TextStream? stream) => stream?.charsWritten ?? 0;

    /// <summary>The most recently written character, or 0.</summary>
    public static uint Latest(TextStream? stream)
    {
        if (stream is null) return 0;
        if (stream.file is not null) InternalErrorException.Raise("stream_latest on file stream", "inweb/foundation-module/Chapter 2/Streams.w", 880);
        return stream.charsWritten > 0 ? stream.memory[stream.charsWritten - 1] : 0;
    }

    public static uint GetCharAtIndex(TextStream? stream, int position)
    {
        if (stream is null) InternalErrorException.Raise("examining null stream", "inweb/foundation-module/Chapter 2/Streams.w", 895);
        if (stream!.file is not null) InternalErrorException.Raise("examining file stream", "inweb/foundation-module/Chapter 2/Streams.w", 896);
        if (position >= stream.charsWritten) return 0;
        return stream.memory[position];
    }

    /// <summary>Overwrites a character; writing 0 truncates the stream at that point.</summary>
    public static void PutCharAtIndex(TextStream? stream, int position, uint c)
    {
        if (stream is null) InternalErrorException.Raise("modifying null stream", "inweb/foundation-module/Chapter 2/Streams.w", 907);
        if (stream!.file is not null) InternalErrorException.Raise("modifying file stream", "inweb/foundation-module/Chapter 2/Streams.w", 908);
        if ((stream.flags & TextStream.ReadOnly) != 0) InternalErrorException.Raise("modifying read-only stream", "inweb/foundation-module/Chapter 2/Streams.w", 909);
        if (position >= stream.charsWritten) InternalErrorException.Raise("overrun memory stream", "inweb/foundation-module/Chapter 2/Streams.w", 913);
        stream.memory[position] = c;
        if (c == 0) stream.charsWritten = position;
    }

    /// <summary>Moves the write position back (positions before 0 count as 0), erasing what follows.</summary>
    public static void SetPosition(TextStream? stream, int position)
    {
        if (stream is null) return;
        if (position < 0) position = 0;
        if (stream.file is not null) InternalErrorException.Raise("stream_set_position on file stream", "inweb/foundation-module/Chapter 2/Streams.w", 935);
        if ((stream.flags & TextStream.ReadOnly) != 0) InternalErrorException.Raise("modifying read-only stream", "inweb/foundation-module/Chapter 2/Streams.w", 936);
        if (position > stream.charsWritten) InternalErrorException.Raise("can't set position forwards", "inweb/foundation-module/Chapter 2/Streams.w", 941);
        stream.charsWritten = position;
    }

    /// <summary>Removes the most recently written character (upstream's <c>STREAM_BACKSPACE</c>).</summary>
    public static void Backspace(TextStream? stream) => SetPosition(stream, GetPosition(stream) - 1);

    /// <summary>Copies a memory stream onto the end of another stream.</summary>
    public static void Copy(TextStream? to, TextStream? from)
    {
        if (from is null || to is null) return;
        if (ReferenceEquals(from, to)) InternalErrorException.Raise("tried to copy a stream to itself", "inweb/foundation-module/Chapter 2/Streams.w", 958);
        if (from.file is not null) InternalErrorException.Raise("stream_copy from file stream", "inweb/foundation-module/Chapter 2/Streams.w", 959);
        var n = from.charsWritten;
        for (var i = 0; i < n; i++) PutC(from.memory[i], to);
    }

    /// <summary>Implements the <c>%S</c> escape.</summary>
    public static void Writer(TextStream stream, string formatString, object? data) =>
        Copy(stream, (TextStream?)data);
}

/// <summary>A cursor over bytes in memory, standing in for a C <c>char *</c> being read.</summary>
internal sealed class ByteReader(byte[] bytes)
{
    /// <summary>The offset of the next byte to be read (what <c>ftell</c> would report).</summary>
    public int Position { get; set; }

    public int Read() => Position < bytes.Length ? bytes[Position++] : -1;
}
