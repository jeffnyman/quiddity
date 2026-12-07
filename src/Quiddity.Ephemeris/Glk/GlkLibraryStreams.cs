// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkStream.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// A stream of <see cref="GlkLibrary"/>: something characters are printed to or read from.
/// </summary>
/// <remarks>
/// Every window has a stream, and streams can also lead to memory, to files, and to the
/// story's resources. Each stream counts the characters written to it and read from it, one
/// per character whatever became of it, and carries its own current style and hyperlink.
/// </remarks>
internal abstract class LibraryStream(uint rock, bool readable, bool writable) : GlkStream
{
    public uint Rock { get; } = rock;

    public bool Readable { get; } = readable;

    public bool Writable { get; } = writable;

    /// <summary>One per character read.</summary>
    public uint ReadCount { get; set; }

    /// <summary>One per character written.</summary>
    public uint WriteCount { get; set; }

    /// <summary>The style new text gets.</summary>
    public uint Style { get; private set; }

    /// <summary>The hyperlink everything written from here on belongs to, zero for none.</summary>
    public uint Link { get; private set; }

    /// <summary>The read and write mark, in characters. A window stream has none and answers zero.</summary>
    public virtual uint Position => 0;

    /// <summary>Prints one character.</summary>
    public void PutChar(uint character)
    {
        WriteCount++;
        Write(character);
    }

    /// <summary>Reads one character, or -1 at the end of the stream.</summary>
    public int GetChar()
    {
        var character = Read();
        if (character >= 0)
            ReadCount++;
        return character;
    }

    /// <summary>Changes the style.</summary>
    public virtual void SetStyle(uint style) => Style = style;

    /// <summary>Starts, changes, or with zero ends the hyperlink that output belongs to.</summary>
    public virtual void SetLink(uint value) => Link = value;

    /// <summary>Moves the mark, relative to the start, the mark, or the end (a <c>seekmode_</c> value).</summary>
    public virtual void SetPosition(int position, uint seekmode)
    {
    }

    /// <summary>Lets go of whatever the stream holds, once the library has forgotten it.</summary>
    public virtual void Close()
    {
    }

    protected abstract void Write(uint character);

    protected virtual int Read() => -1;
}

/// <summary>
/// The stream of a window, which prints to the window and copies to its echo stream.
/// </summary>
internal sealed class WindowStream(GlkLibrary library, LibraryWindow window) : LibraryStream(0, false, true)
{
    public LibraryWindow Window { get; } = window;

    public override void SetStyle(uint style)
    {
        base.SetStyle(style);

        // Style changes are replicated to the echo stream.
        Window.EchoStream?.SetStyle(style);
    }

    public override void SetLink(uint value)
    {
        base.SetLink(value);

        // And so are hyperlinks, so that a transcript of a window keeps its links.
        Window.EchoStream?.SetLink(value);
    }

    protected override void Write(uint character)
    {
        library.WindowOutput(Window, character, Style, Link);
        Window.EchoStream?.PutChar(character);
    }
}

/// <summary>
/// A stream over an array the story lent the library, of bytes or of 32-bit characters.
/// </summary>
/// <remarks>
/// Characters are written straight into the array as they arrive, and everything past its
/// end is thrown away while still being counted. The end of the stream, which a seek from
/// the end measures from and reading stops at, is the whole array for a stream opened to
/// read, but for one opened only to write it is the furthest point written so far.
/// </remarks>
internal sealed class ArrayStream : LibraryStream
{
    private uint position;
    private uint end;

    public ArrayStream(Ptr<byte> buffer, Ptr<uint> unicodeBuffer, uint length, bool unicode, uint fmode, uint rock)
        : base(rock, fmode is GlkConst.filemode_Read or GlkConst.filemode_ReadWrite, fmode != GlkConst.filemode_Read)
    {
        Buffer = buffer;
        UnicodeBuffer = unicodeBuffer;
        IsUnicode = unicode;
        Length = (unicode ? unicodeBuffer.IsNull : buffer.IsNull) ? 0 : length;
        end = fmode == GlkConst.filemode_Write ? 0 : Length;
    }

    /// <summary>The array, for a byte stream.</summary>
    public Ptr<byte> Buffer { get; }

    /// <summary>The array, for a Unicode stream.</summary>
    public Ptr<uint> UnicodeBuffer { get; }

    /// <summary>The array's length in characters.</summary>
    public uint Length { get; }

    /// <summary>Whether a character is a 32-bit value or a byte.</summary>
    public bool IsUnicode { get; }

    /// <summary>The dispatch layer's rock for the array it lent.</summary>
    public DispatchRock ArrayRock { get; set; }

    /// <summary>Whether the array was registered with the dispatch layer, to be given back on closing.</summary>
    public bool Registered { get; set; }

    /// <summary>The array as the boxed pointer the dispatch layer registered.</summary>
    public object BufferObject => IsUnicode ? UnicodeBuffer : Buffer;

    /// <summary>The dispatch layer's type description of the array.</summary>
    public string TypeDescription => IsUnicode ? "&+#!Iu" : "&+#!Cn";

    public override uint Position => position;

    public override void SetPosition(int position, uint seekmode)
    {
        long target = seekmode switch
        {
            GlkConst.seekmode_Current => this.position + (long)position,
            GlkConst.seekmode_End => end + (long)position,
            _ => position,
        };
        this.position = (uint)Math.Clamp(target, 0, end);
    }

    protected override void Write(uint character)
    {
        if (position >= Length)
            return;

        if (IsUnicode)
            UnicodeBuffer[(int)position] = character;
        else
            Buffer[(int)position] = character > 0xFF ? (byte)'?' : (byte)character;

        position++;
        end = Math.Max(end, position);
    }

    protected override int Read()
    {
        if (position >= end)
            return -1;

        var character = IsUnicode ? UnicodeBuffer[(int)position] : Buffer[(int)position];
        position++;
        return unchecked((int)character);
    }
}
