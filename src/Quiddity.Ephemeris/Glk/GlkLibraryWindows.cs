// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkWindow.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// A window of <see cref="GlkLibrary"/>: a panel of the display, of one of the types Glk
/// defines, with the stream that prints to it.
/// </summary>
/// <remarks>
/// Windows are the leaves and pair windows the forks of a binary tree, and every window but
/// the root has a pair window as its parent. Every window has a stream, made with it and
/// closed with it, and may have an echo stream that receives a copy of everything printed
/// to it.
/// </remarks>
internal abstract class LibraryWindow : GlkWindow
{
    protected LibraryWindow(GlkLibrary library, int id, uint type, uint rock, IReadOnlyList<GlkStyleHint> hints)
    {
        Id = id;
        Type = type;
        Rock = rock;
        Hints = hints;
        Stream = new WindowStream(library, this);
    }

    /// <summary>The id the host knows the window by.</summary>
    public int Id { get; }

    /// <summary>The <c>wintype_</c> value.</summary>
    public uint Type { get; }

    /// <summary>The story's rock.</summary>
    public uint Rock { get; }

    /// <summary>The pair window this is a child of, or null for the root.</summary>
    public PairWindow? Parent { get; set; }

    /// <summary>The stream that prints here.</summary>
    public WindowStream Stream { get; }

    /// <summary>Where output is copied, if anywhere.</summary>
    public LibraryStream? EchoStream { get; set; }

    /// <summary>
    /// The style hints in force when the window was opened, which are the only ones that
    /// can ever reach it.
    /// </summary>
    public IReadOnlyList<GlkStyleHint> Hints { get; }

    /// <summary>The cell of the display the layout put the window's left edge at.</summary>
    public int Left { get; private set; }

    /// <summary>The row the layout put the window's top edge at.</summary>
    public int Top { get; private set; }

    /// <summary>How many cells wide the layout made the window.</summary>
    public int Columns { get; private set; }

    /// <summary>How many cells high the layout made the window.</summary>
    public int Rows { get; private set; }

    /// <summary>
    /// The size the story is told the window is, in its own units: characters for a text
    /// window, pixels for a graphics window, nothing for a blank or pair window.
    /// </summary>
    public virtual (int Width, int Height) Size => (0, 0);

    /// <summary>The pending line request, or null.</summary>
    public LineRequest? LineRequest { get; set; }

    /// <summary>The pending character request: 0 none, 1 Latin-1, 2 Unicode.</summary>
    public int CharRequest { get; set; }

    /// <summary>Whether later line input is echoed into the window, as it is unless the story says otherwise.</summary>
    public bool EchoLineInput { get; set; } = true;

    /// <summary>The special keys that end later line input besides return.</summary>
    public IReadOnlyList<uint> LineTerminators { get; set; } = [];

    /// <summary>Whether the next click in this window is to be reported.</summary>
    public bool MouseRequest { get; set; }

    /// <summary>Whether the next hyperlink selected in this window is to be reported.</summary>
    public bool HyperlinkRequest { get; set; }

    /// <summary>The layout's new place and size for the window, in cells.</summary>
    public void Place(int left, int top, int columns, int rows)
    {
        Left = left;
        Top = top;
        var oldColumns = Columns;
        var oldRows = Rows;
        Columns = Math.Max(columns, 0);
        Rows = Math.Max(rows, 0);
        if (Columns != oldColumns || Rows != oldRows)
            Resized(oldColumns, oldRows);
    }

    /// <summary>What a window does with a new size.</summary>
    protected virtual void Resized(int oldColumns, int oldRows)
    {
    }
}

/// <summary>
/// A pair window: the fork that holds two windows and the constraint that divides its space
/// between them.
/// </summary>
/// <remarks>
/// The constraint belongs to the pair: a direction naming the child that is sized, a division
/// that is fixed or proportional, the size, and a key window whose units a fixed size is
/// measured in. <see cref="First"/> and <see cref="Second"/> are the children in display
/// order, top then bottom or left then right.
/// </remarks>
internal sealed class PairWindow : LibraryWindow
{
    public PairWindow(GlkLibrary library, int id, LibraryWindow first, LibraryWindow second, uint method, uint size, LibraryWindow? key)
        : base(library, id, GlkConst.wintype_Pair, 0, [])
    {
        First = first;
        Second = second;
        Method = method;
        SplitSize = size;
        Key = key;
    }

    /// <summary>The child shown above or to the left.</summary>
    public LibraryWindow First { get; set; }

    /// <summary>The child shown below or to the right.</summary>
    public LibraryWindow Second { get; set; }

    /// <summary>The <c>winmethod_</c> value: direction, division and border.</summary>
    public uint Method { get; set; }

    /// <summary>The sized child's size: cells of the key window, or a percentage.</summary>
    public uint SplitSize { get; set; }

    /// <summary>The window whose units a fixed size is measured in, or null after it was closed.</summary>
    public LibraryWindow? Key { get; set; }

    public uint Direction => Method & GlkConst.winmethod_DirMask;

    public uint Division => Method & GlkConst.winmethod_DivisionMask;

    /// <summary>Whether the children are stacked top and bottom.</summary>
    public bool IsVertical => Direction is GlkConst.winmethod_Above or GlkConst.winmethod_Below;

    /// <summary>The child the size applies to.</summary>
    public LibraryWindow SizedChild => Direction is GlkConst.winmethod_Above or GlkConst.winmethod_Left ? First : Second;

    /// <summary>Puts <paramref name="replacement"/> where a child was.</summary>
    public void Replace(LibraryWindow child, LibraryWindow replacement)
    {
        if (ReferenceEquals(First, child))
            First = replacement;
        else
            Second = replacement;
        replacement.Parent = this;
    }
}

/// <summary>A blank window, which shows nothing.</summary>
internal sealed class BlankWindow(GlkLibrary library, int id, uint rock, IReadOnlyList<GlkStyleHint> hints)
    : LibraryWindow(library, id, GlkConst.wintype_Blank, rock, hints);

/// <summary>A text buffer window: a stream of text that the host shows as it is printed.</summary>
internal sealed class TextBufferWindow(GlkLibrary library, int id, uint rock, IReadOnlyList<GlkStyleHint> hints)
    : LibraryWindow(library, id, GlkConst.wintype_TextBuffer, rock, hints)
{
    public override (int Width, int Height) Size => (Columns, Rows);
}

/// <summary>
/// A graphics window: a rectangle of pixels the story paints. The library keeps no
/// pixels; it tells the host what is drawn, and the host keeps the picture.
/// </summary>
internal sealed class GraphicsWindow(GlkLibrary library, int id, uint rock, IReadOnlyList<GlkStyleHint> hints, int cellWidth, int cellHeight)
    : LibraryWindow(library, id, GlkConst.wintype_Graphics, rock, hints)
{
    /// <summary>A graphics window's size is in pixels, not in the characters a text window counts.</summary>
    public override (int Width, int Height) Size => (Columns * cellWidth, Rows * cellHeight);

    /// <summary>The background color, which a clear or an erasure paints.</summary>
    public uint Background { get; set; } = 0x00FFFFFF;
}

/// <summary>
/// A text grid window: a rectangle of characters in a fixed-width font, with a cursor that
/// output moves through. The library keeps the characters, so the host can read them back.
/// </summary>
internal sealed class TextGridWindow(GlkLibrary library, int id, uint rock, IReadOnlyList<GlkStyleHint> hints)
    : LibraryWindow(library, id, GlkConst.wintype_TextGrid, rock, hints)
{
    private uint[] characters = [];
    private uint[] styles = [];
    private uint[] links = [];

    public override (int Width, int Height) Size => (Columns, Rows);

    /// <summary>The column the next character goes in.</summary>
    public int CursorX { get; set; }

    /// <summary>The row the next character goes in.</summary>
    public int CursorY { get; set; }

    /// <summary>The character at a cell, a space where nothing was put.</summary>
    public uint CharacterAt(int x, int y) => characters[(y * Columns) + x];

    /// <summary>The style at a cell.</summary>
    public uint StyleAt(int x, int y) => styles[(y * Columns) + x];

    /// <summary>The hyperlink at a cell, zero for none.</summary>
    public uint LinkAt(int x, int y) => links[(y * Columns) + x];

    /// <summary>Puts a character in the cell at the cursor, which must be within the grid.</summary>
    public void Set(uint character, uint style, uint link)
    {
        var at = (CursorY * Columns) + CursorX;
        characters[at] = character;
        styles[at] = style;
        links[at] = link;
    }

    /// <summary>Blanks in the normal style, and the cursor at the top left.</summary>
    public void Clear()
    {
        Array.Fill(characters, (uint)' ');
        Array.Fill(styles, GlkConst.style_Normal);
        Array.Fill(links, 0u);
        CursorX = 0;
        CursorY = 0;
    }

    /// <summary>Smaller keeps the top left area; larger fills the new area with blanks.</summary>
    protected override void Resized(int oldColumns, int oldRows)
    {
        var newCharacters = new uint[Columns * Rows];
        var newStyles = new uint[Columns * Rows];
        var newLinks = new uint[Columns * Rows];
        Array.Fill(newCharacters, (uint)' ');

        for (var y = 0; y < Math.Min(oldRows, Rows); y++)
        {
            for (var x = 0; x < Math.Min(oldColumns, Columns); x++)
            {
                newCharacters[(y * Columns) + x] = characters[(y * oldColumns) + x];
                newStyles[(y * Columns) + x] = styles[(y * oldColumns) + x];
                newLinks[(y * Columns) + x] = links[(y * oldColumns) + x];
            }
        }

        characters = newCharacters;
        styles = newStyles;
        links = newLinks;
    }
}

/// <summary>A pending line request: where the line goes and how much of it there is room for.</summary>
internal sealed class LineRequest
{
    /// <summary>The buffer, for a Latin-1 request.</summary>
    public Ptr<byte> Buffer;

    /// <summary>The buffer, for a Unicode request.</summary>
    public Ptr<uint> UnicodeBuffer;

    public uint MaxLength;
    public bool Unicode;
    public string Initial = "";
    public bool Echo;
    public IReadOnlyList<uint> Terminators = [];

    /// <summary>The dispatch layer's rock for the buffer it lent.</summary>
    public DispatchRock ArrayRock;

    /// <summary>The buffer as the boxed pointer the dispatch layer registered.</summary>
    public object BufferObject => Unicode ? UnicodeBuffer : Buffer;

    /// <summary>The dispatch layer's type description of the buffer.</summary>
    public string TypeDescription => Unicode ? "&+#!Iu" : "&+#!Cn";
}
