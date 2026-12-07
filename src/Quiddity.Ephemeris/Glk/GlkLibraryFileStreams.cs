// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkFileStream.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using System.Buffers;
using System.Buffers.Binary;
using System.Text;

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// A stream over stored bytes, in a file or a resource, read and written in one of the four
/// encodings Glk lists.
/// </summary>
/// <remarks>
/// A byte stream stores Latin-1, a character beyond 255 becoming a question mark, whether
/// text or binary; a Unicode stream stores four-byte big-endian words in binary form and
/// UTF-8 in text form. Text mode may convert newlines to the platform's, but the newline the
/// story writes, 0x0A, is the one every text editor now reads, so it is kept, and a file
/// reads back exactly as it was written. Positions count characters: bytes in a byte stream,
/// words in a binary Unicode stream, and bytes of UTF-8 in a text Unicode stream, where Glk
/// allows the count to be in the native encoding.
/// </remarks>
internal abstract class EncodedStream : LibraryStream
{
    private readonly Stream bytes;
    private readonly byte[] scratch = new byte[4];

    private protected EncodedStream(Stream bytes, bool unicode, bool text, bool readable, bool writable, uint rock)
        : base(rock, readable, writable)
    {
        this.bytes = bytes;
        IsUnicode = unicode;
        IsText = text;
    }

    /// <summary>Whether a character is a Unicode value or a Latin-1 byte.</summary>
    public bool IsUnicode { get; }

    /// <summary>Whether the contents are text.</summary>
    public bool IsText { get; }

    public override uint Position => (uint)(bytes.Position / Unit);

    // How many bytes of the store one character position is.
    private int Unit => IsUnicode && !IsText ? 4 : 1;

    public override void SetPosition(int position, uint seekmode)
    {
        var offset = (long)position * Unit;
        var target = seekmode switch
        {
            GlkConst.seekmode_Current => bytes.Position + offset,
            GlkConst.seekmode_End => bytes.Length + offset,
            _ => offset,
        };
        bytes.Position = Math.Clamp(target, 0, bytes.Length);
    }

    public override void Close() => bytes.Dispose();

    /// <summary>Reads bytes into a block, as many as there are up to its length, counting them read.</summary>
    public int ReadBlock(Span<byte> block)
    {
        var count = bytes.ReadAtLeast(block, block.Length, false);
        ReadCount += (uint)count;
        return count;
    }

    protected override void Write(uint character)
    {
        if (!IsUnicode)
        {
            bytes.WriteByte(character > 0xFF ? (byte)'?' : (byte)character);
        }
        else if (IsText)
        {
            // UTF-8, without a byte order mark. A value that is not a character at all is a
            // question mark.
            if (!Rune.TryCreate(character, out var rune))
                rune = new Rune('?');
            var length = rune.EncodeToUtf8(scratch);
            bytes.Write(scratch, 0, length);
        }
        else
        {
            BinaryPrimitives.WriteUInt32BigEndian(scratch, character);
            bytes.Write(scratch, 0, 4);
        }
    }

    protected override int Read()
    {
        if (!IsUnicode)
            return bytes.ReadByte();

        if (!IsText)
        {
            // A whole word or the end of the store.
            return bytes.ReadAtLeast(scratch, 4, false) == 4 ? unchecked((int)BinaryPrimitives.ReadUInt32BigEndian(scratch)) : -1;
        }

        // UTF-8: the first byte says how many follow, and a sequence that is not UTF-8 ends
        // the stream.
        var first = bytes.ReadByte();
        if (first < 0)
            return -1;

        var length = first switch
        {
            < 0x80 => 1,
            >= 0xC0 and < 0xE0 => 2,
            >= 0xE0 and < 0xF0 => 3,
            >= 0xF0 and < 0xF8 => 4,
            _ => 0,
        };
        if (length == 0)
            return -1;

        scratch[0] = (byte)first;
        if (bytes.ReadAtLeast(scratch.AsSpan(1, length - 1), length - 1, false) != length - 1)
            return -1;

        return Rune.DecodeFromUtf8(scratch.AsSpan(0, length), out var rune, out _) == OperationStatus.Done ? rune.Value : -1;
    }
}

/// <summary>A stream over a file, of bytes or of Unicode characters, in text or binary form.</summary>
internal sealed class FileRefStream(Stream file, string name, bool unicode, bool text, uint fmode, uint rock)
    : EncodedStream(file, unicode, text, fmode is GlkConst.filemode_Read or GlkConst.filemode_ReadWrite, fmode != GlkConst.filemode_Read, rock)
{
    /// <summary>The name of the file, as the file system knows it.</summary>
    public string Name { get; } = name;
}

/// <summary>
/// A stream that reads one of the story's data resources, as bytes or as Unicode characters:
/// a <c>TEXT</c> chunk is text, a <c>BINA</c> chunk binary, and a <c>FORM</c> chunk binary
/// too, read from its own FORM header on.
/// </summary>
internal sealed class ResourceStream(ReadOnlyMemory<byte> data, uint number, bool unicode, bool text, uint rock)
    : EncodedStream(new MemoryStream(data.ToArray(), writable: false), unicode, text, true, false, rock)
{
    /// <summary>The number of the data resource.</summary>
    public uint Number { get; } = number;
}
