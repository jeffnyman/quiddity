// Derived from Rezrov: src/Rezrov.Glulx/Glk/IGlkDisplay.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// What a front end provides for <see cref="GlkLibrary"/> to show its windows on and take the
/// player's input from. The library keeps the window tree, lays it out, and tells the host
/// what happens to it; the host shows it and answers <see cref="WaitForInput"/>.
/// </summary>
/// <remarks>
/// <para>
/// Every window has an <see cref="GlkWindowInfo.Id"/>, a positive integer given in the order
/// windows are opened and never reused within a run, by which every notification names it.
/// Pair windows have one too, so the host can follow the tree. A sound channel likewise has
/// an id of its own.
/// </para>
/// <para>
/// The display is measured in character cells, <see cref="Width"/> by <see cref="Height"/>.
/// A text window's size is in characters; a graphics window's is in pixels, a cell being
/// <see cref="CellWidth"/> by <see cref="CellHeight"/> pixels.
/// </para>
/// <para>
/// Every member is called on the thread that runs the story, and the library waits for each
/// to return. Text is handed over in runs: consecutive characters printed to one window in
/// one style and link come as one call, and any run in progress is handed over before any
/// other call, so the calls arrive in the order things happened.
/// </para>
/// <para>
/// Members with a default implementation describe what the host can do (the defaults say it
/// cannot) or report things a host may ignore. A minimal host implements the size,
/// <see cref="Print"/>, and <see cref="WaitForInput"/>, and ignores the rest.
/// </para>
/// <para>
/// To end a run, a host returns <see cref="GlkHostEvent.Stop"/> from
/// <see cref="WaitForInput"/>, or throws <see cref="GlkStoppedException"/> from any member;
/// <see cref="GlkLibrary.Run"/> then returns with <see cref="GlkRunEnd.Stopped"/>.
/// </para>
/// </remarks>
public interface IGlkHost
{
    /// <summary>The width of the whole display, in character cells.</summary>
    int Width { get; }

    /// <summary>The height of the whole display, in character cells.</summary>
    int Height { get; }

    /// <summary>
    /// The width of a character cell in the pixels a graphics window is measured in. A host
    /// whose unit is the pixel already says one, as the default does.
    /// </summary>
    int CellWidth => 1;

    /// <summary>The height of a character cell in pixels.</summary>
    int CellHeight => 1;

    /// <summary>
    /// Whether pictures can be drawn in a window of this type (a <c>wintype_</c> value): in
    /// a graphics window, or among the text of a text buffer. No graphics window can be
    /// opened on a host that says no for <c>wintype_Graphics</c>.
    /// </summary>
    bool CanDrawImages(uint wintype) => false;

    /// <summary>Whether a click in a window of this type can be reported.</summary>
    bool CanReportMouse(uint wintype) => false;

    /// <summary>Whether a hyperlink selected in a window of this type can be reported.</summary>
    bool CanReportHyperlinks(uint wintype) => false;

    /// <summary>Whether sounds can be played. Without it, no sound channel can be created.</summary>
    bool CanPlaySounds => false;

    /// <summary>
    /// Whether <see cref="WaitForInput"/> honors the timer, returning
    /// <see cref="GlkHostEvent.Timer"/> when <see cref="GlkInputRequest.TimeUntilTimer"/>
    /// has passed.
    /// </summary>
    bool SupportsTimers => false;

    /// <summary>
    /// Whether the player can type this special key (a <c>keycode_</c> value) as character
    /// input, or to end a line where the story allows it. Printable characters can always be
    /// typed; the default allows only the return key.
    /// </summary>
    bool CanTypeKey(uint keycode) => keycode == GlkConst.keycode_Return;

    /// <summary>
    /// What a style comes out looking like in a window, with the style hints the window was
    /// opened with (in <see cref="GlkWindowInfo.StyleHints"/>) laid over the host's own idea
    /// of the style; or null if the host cannot say, which is the default.
    /// <c>glk_style_measure</c> and <c>glk_style_distinguish</c> answer from this.
    /// </summary>
    GlkAppearance? Appearance(int windowId, uint style) => null;

    /// <summary>A window was opened. Its place and size follow in <see cref="Arranged"/>.</summary>
    void WindowOpened(GlkWindowInfo window)
    {
    }

    /// <summary>
    /// A window was closed. Closing a window closes the pair window above it, and every
    /// window below it, each reported.
    /// </summary>
    void WindowClosed(int windowId)
    {
    }

    /// <summary>
    /// The windows were laid out again, because one opened or closed, an arrangement
    /// changed, or the display was resized. Every window is listed, the root first and the
    /// tree in order, each child after its parent; the list is empty when there are none.
    /// </summary>
    void Arranged(IReadOnlyList<GlkWindowInfo> windows)
    {
    }

    /// <summary>
    /// Text printed to a text buffer window, in a style (a <c>style_</c> value) and as part
    /// of a hyperlink (zero for none). A line that the player typed and the library echoes
    /// into the window comes this way too, in <c>style_Input</c>, with its newline.
    /// </summary>
    void Print(int windowId, string text, uint style, uint link);

    /// <summary>
    /// Text written into a text grid window, into the cells of one row from column
    /// <paramref name="x"/> on. A grid never wraps a run: one that reaches the end of a row
    /// continues in another call.
    /// </summary>
    void GridWrite(int windowId, int x, int y, string text, uint style, uint link)
    {
    }

    /// <summary>
    /// The story moved a text grid window's cursor. The position may be outside the grid.
    /// </summary>
    void CursorMoved(int windowId, int x, int y)
    {
    }

    /// <summary>
    /// A window was cleared: a text buffer of its text, a text grid to spaces with the
    /// cursor at the top left, a graphics window to its background color.
    /// </summary>
    void Cleared(int windowId)
    {
    }

    /// <summary>
    /// A flow break in a text buffer window: the text after it starts below any picture in
    /// the margins.
    /// </summary>
    void FlowBreak(int windowId)
    {
    }

    /// <summary>
    /// A picture drawn in a graphics window, at a place and size in pixels, the size being
    /// what the story asked for or the picture's own.
    /// </summary>
    void ImageDrawn(int windowId, GlkImage image, int x, int y, int width, int height)
    {
    }

    /// <summary>
    /// A picture placed among the text of a text buffer window, with an alignment (an
    /// <c>imagealign_</c> value), at a size in pixels, as part of a hyperlink (zero for none).
    /// Returns whether it was placed: a margin picture can be placed only at the start of a
    /// line. The default places none.
    /// </summary>
    bool ImageInline(int windowId, GlkImage image, uint alignment, int width, int height, uint link) => false;

    /// <summary>A rectangle of a graphics window painted a color (0x00RRGGBB), in pixels.</summary>
    void RectFilled(int windowId, uint color, int left, int top, int width, int height)
    {
    }

    /// <summary>A rectangle of a graphics window painted its background color, in pixels.</summary>
    void RectErased(int windowId, int left, int top, int width, int height)
    {
    }

    /// <summary>
    /// A graphics window's background color (0x00RRGGBB) changed, for clears and erasures
    /// from now on; nothing already painted changes.
    /// </summary>
    void BackgroundColorSet(int windowId, uint color)
    {
    }

    /// <summary>A sound channel was created, at a volume (0x10000 being full).</summary>
    void ChannelCreated(int channelId, uint volume)
    {
    }

    /// <summary>A sound channel was destroyed; any sound on it stops.</summary>
    void ChannelDestroyed(int channelId)
    {
    }

    /// <summary>
    /// Starts a sound on a channel, replacing what it was playing, for
    /// <paramref name="repeats"/> plays in all (0xFFFFFFFF for ever). Returns false if the
    /// sound cannot be played. When the last play ends by itself, the host reports it by
    /// returning <see cref="GlkHostEvent.SoundEnded"/> from a later wait.
    /// </summary>
    bool PlaySound(int channelId, GlkResource sound, uint repeats) => false;

    /// <summary>
    /// Starts a sound, as <see cref="PlaySound(int, GlkResource, uint)"/> does, telling the
    /// host whether the story asked to be told when it ends (with
    /// <see cref="GlkHostEvent.SoundEnded"/>); a host need not report the end of a sound
    /// nobody asked about. By default, calls the other overload.
    /// </summary>
    bool PlaySound(int channelId, GlkResource sound, uint repeats, bool notify) => PlaySound(channelId, sound, repeats);

    /// <summary>Stops a channel's sound.</summary>
    void StopSound(int channelId)
    {
    }

    /// <summary>Pauses a channel, or with false resumes it.</summary>
    void PauseSound(int channelId, bool paused)
    {
    }

    /// <summary>
    /// Changes a channel's volume (0x10000 being full), at once or over
    /// <paramref name="duration"/> milliseconds. When a change with a duration completes,
    /// the host may report it by returning <see cref="GlkHostEvent.VolumeChanged"/>.
    /// </summary>
    void SetVolume(int channelId, uint volume, uint duration)
    {
    }

    /// <summary>
    /// Changes a channel's volume, as <see cref="SetVolume(int, uint, uint)"/> does, telling
    /// the host whether the story asked to be told when a change with a duration completes
    /// (with <see cref="GlkHostEvent.VolumeChanged"/>). By default, calls the other overload.
    /// </summary>
    void SetVolume(int channelId, uint volume, uint duration, bool notify) => SetVolume(channelId, volume, duration);

    /// <summary>The story means to play a sound soon, or with false is done with it for now.</summary>
    void SoundLoadHint(GlkResource sound, bool load)
    {
    }

    /// <summary>
    /// Asks the player for a file, for a usage (a <c>fileusage_</c> value, its type and
    /// text-mode bits) and a mode (a <c>filemode_</c> value), and returns the name chosen,
    /// as the library's file system knows names, or null if the player declined (the
    /// default). The library adds a suffix to a name without one.
    /// </summary>
    string? PromptForFile(uint usage, uint fmode) => null;

    /// <summary>
    /// The story cancelled a window's line request before the player entered the line:
    /// returns what the player had typed so far, which the library puts in the story's
    /// buffer (and echoes, as for a line entered), or null for nothing (the default).
    /// </summary>
    string? LineInputCancelled(int windowId) => null;

    /// <summary>
    /// The story broke one of Glk's rules, which the library survives: a message for a
    /// developer, which a host may show or ignore (the default).
    /// </summary>
    void Warning(string message)
    {
    }

    /// <summary>
    /// Waits for the player, or for something else the host has to report, and returns it.
    /// The request says which windows want a line, a key, a click or a hyperlink, and
    /// whether the timer is running. An event for a window the request does not name is
    /// ignored, and the library asks again.
    /// </summary>
    GlkHostEvent WaitForInput(GlkInputRequest request);
}

/// <summary>A window, as the library reports it to its host.</summary>
/// <param name="Id">The window's id, positive and never reused within a run.</param>
/// <param name="Type">Its <c>wintype_</c> value.</param>
/// <param name="Rock">The story's rock for it.</param>
/// <param name="ParentId">The pair window above it, or zero for the root.</param>
/// <param name="Left">The column of the display its left edge is at, from zero.</param>
/// <param name="Top">The row its top edge is at, from zero.</param>
/// <param name="Columns">How many cells wide it is.</param>
/// <param name="Rows">How many cells high it is.</param>
/// <param name="Width">
/// Its width in its own units, as <c>glk_window_get_size</c> reports it: characters for a
/// text window, pixels for a graphics window, zero for a blank or pair window.
/// </param>
/// <param name="Height">Its height in the same units.</param>
/// <param name="StyleHints">
/// The style hints in force when it was opened, which are the only ones that apply to it.
/// </param>
/// <param name="Split">For a pair window, how it divides its space; otherwise null.</param>
public sealed record GlkWindowInfo(
    int Id,
    uint Type,
    uint Rock,
    int ParentId,
    int Left,
    int Top,
    int Columns,
    int Rows,
    int Width,
    int Height,
    IReadOnlyList<GlkStyleHint> StyleHints,
    GlkSplit? Split);

/// <summary>How a pair window divides its space between its two children.</summary>
/// <param name="FirstId">The child above or to the left.</param>
/// <param name="SecondId">The child below or to the right.</param>
/// <param name="Method">
/// The <c>winmethod_</c> value: direction, division and border. The direction says which
/// child is sized: Above or Left the first, Below or Right the second.
/// </param>
/// <param name="Size">The sized child's size: in the key window's units, or a percentage.</param>
/// <param name="KeyId">The key window, or zero if it was closed.</param>
public sealed record GlkSplit(int FirstId, int SecondId, uint Method, uint Size, int KeyId);

/// <summary>A style hint: for a style, a hint (a <c>stylehint_</c> value) and its value.</summary>
public readonly record struct GlkStyleHint(uint Style, uint Hint, int Value);

/// <summary>
/// What one style actually looks like in one window, as the host has it: what
/// <c>glk_style_measure</c> reports, and what <c>glk_style_distinguish</c> compares.
/// </summary>
/// <param name="Indentation">How far the lines are set in, in the host's own metric.</param>
/// <param name="ParaIndentation">How much further the first line of a paragraph is set in.</param>
/// <param name="Justification">A <c>stylehint_just_</c> value.</param>
/// <param name="Size">The size, in the host's own metric.</param>
/// <param name="Weight">1 heavy, 0 normal, -1 light.</param>
/// <param name="Oblique">Whether it leans.</param>
/// <param name="Proportional">Whether its font is proportional.</param>
/// <param name="TextColor">The text color, 0x00RRGGBB.</param>
/// <param name="BackColor">The background color.</param>
/// <param name="Reverse">Whether the two colors are used the other way round.</param>
public readonly record struct GlkAppearance(
    int Indentation,
    int ParaIndentation,
    uint Justification,
    int Size,
    int Weight,
    bool Oblique,
    bool Proportional,
    uint TextColor,
    uint BackColor,
    bool Reverse)
{
    /// <summary>The colors a run is really drawn in.</summary>
    public (uint Ink, uint Paper) Colors => Reverse ? (BackColor, TextColor) : (TextColor, BackColor);

    /// <summary>
    /// One attribute, for a <c>stylehint_</c> value, or null for a hint this knows nothing
    /// about. Signed values are cast, as <c>glk_style_measure</c> says.
    /// </summary>
    public uint? Measure(uint hint) => hint switch
    {
        GlkConst.stylehint_Indentation => (uint)Indentation,
        GlkConst.stylehint_ParaIndentation => (uint)ParaIndentation,
        GlkConst.stylehint_Justification => Justification,
        GlkConst.stylehint_Size => (uint)Size,
        GlkConst.stylehint_Weight => (uint)Weight,
        GlkConst.stylehint_Oblique => Oblique ? 1u : 0u,
        GlkConst.stylehint_Proportional => Proportional ? 1u : 0u,
        GlkConst.stylehint_TextColor => TextColor,
        GlkConst.stylehint_BackColor => BackColor,
        GlkConst.stylehint_ReverseColor => Reverse ? 1u : 0u,
        _ => null,
    };

    /// <summary>
    /// Whether a player could tell this style from another by looking: the colors are
    /// compared as they are drawn, not as they were given.
    /// </summary>
    public bool DiffersFrom(GlkAppearance other) =>
        Colors != other.Colors
        || Size != other.Size
        || Weight != other.Weight
        || Oblique != other.Oblique
        || Proportional != other.Proportional
        || Indentation != other.Indentation
        || ParaIndentation != other.ParaIndentation
        || Justification != other.Justification;
}

/// <summary>A resource of the story's Blorb file: a picture, a sound, or data.</summary>
/// <param name="Number">The resource number.</param>
/// <param name="ChunkType">
/// The chunk's type: for a picture <c>PNG </c> or <c>JPEG</c>; for a sound <c>FORM</c>
/// (AIFF, the data then starting with its FORM header), <c>OGGV</c> or <c>MOD </c>.
/// </param>
/// <param name="Data">The chunk's contents.</param>
public sealed record GlkResource(uint Number, string ChunkType, ReadOnlyMemory<byte> Data);

/// <summary>A picture to draw: the resource, with the size it is stored at.</summary>
/// <param name="Resource">The picture's resource.</param>
/// <param name="Width">Its own width in pixels.</param>
/// <param name="Height">Its own height in pixels.</param>
public sealed record GlkImage(GlkResource Resource, int Width, int Height)
{
    /// <summary>The picture's resource number.</summary>
    public uint Number => Resource.Number;
}

/// <summary>What the story is waiting for, as <see cref="IGlkHost.WaitForInput"/> is told.</summary>
/// <param name="Lines">The windows that want a line of input.</param>
/// <param name="Keys">The windows that want a key.</param>
/// <param name="MouseWindows">The ids of the windows that want a click.</param>
/// <param name="HyperlinkWindows">The ids of the windows that want a hyperlink selected.</param>
/// <param name="TimerInterval">The timer's interval in milliseconds, or zero for no timer.</param>
/// <param name="TimeUntilTimer">
/// How long until the timer is due, by the library's clock (zero if it is due already), or
/// null for no timer.
/// </param>
public sealed record GlkInputRequest(
    IReadOnlyList<GlkLineRequest> Lines,
    IReadOnlyList<GlkKeyRequest> Keys,
    IReadOnlyList<int> MouseWindows,
    IReadOnlyList<int> HyperlinkWindows,
    uint TimerInterval,
    TimeSpan? TimeUntilTimer)
{
    /// <summary>Whether anything at all is waited for: if not, only the host can end the wait.</summary>
    public bool IsEmpty => Lines.Count == 0 && Keys.Count == 0 && MouseWindows.Count == 0 && HyperlinkWindows.Count == 0 && TimerInterval == 0;
}

/// <summary>A window's request for a line of input.</summary>
/// <param name="WindowId">The window.</param>
/// <param name="InitialText">Text already in the line, for the player to edit.</param>
/// <param name="MaxLength">The most characters the line may hold.</param>
/// <param name="Unicode">
/// Whether the line may hold any character; if not, only Latin-1, and anything else becomes
/// a question mark.
/// </param>
/// <param name="Echo">
/// Whether the library will echo the line into the window when it is entered (it does,
/// unless the story turned that off).
/// </param>
/// <param name="Terminators">The special keys (<c>keycode_</c> values) that end the line besides return.</param>
public sealed record GlkLineRequest(int WindowId, string InitialText, uint MaxLength, bool Unicode, bool Echo, IReadOnlyList<uint> Terminators);

/// <summary>A window's request for a key.</summary>
/// <param name="WindowId">The window.</param>
/// <param name="Unicode">
/// Whether any character can be returned; if not, only Latin-1 and the special keys, and
/// anything else becomes a question mark.
/// </param>
public sealed record GlkKeyRequest(int WindowId, bool Unicode);

/// <summary>What a host's wait ended with.</summary>
public enum GlkHostEventKind
{
    /// <summary>A line was entered in a window that wanted one.</summary>
    Line,

    /// <summary>A key was pressed in a window that wanted one.</summary>
    Key,

    /// <summary>A window that wanted a click was clicked.</summary>
    Mouse,

    /// <summary>A hyperlink was selected in a window that wanted one.</summary>
    Hyperlink,

    /// <summary>The timer is due.</summary>
    Timer,

    /// <summary>The display changed size (<see cref="IGlkHost.Width"/> and <see cref="IGlkHost.Height"/> say how).</summary>
    Arrange,

    /// <summary>The host lost what graphics windows showed, and the story should draw them again.</summary>
    Redraw,

    /// <summary>A sound played to its end on a channel.</summary>
    SoundEnded,

    /// <summary>A volume change with a duration completed on a channel.</summary>
    VolumeChanged,

    /// <summary>There will be no more input: the run ends.</summary>
    InputEnded,

    /// <summary>The host stops the run.</summary>
    Stop,
}

/// <summary>What a host's wait ended with: see the factory members for what each kind carries.</summary>
/// <param name="Kind">What happened.</param>
/// <param name="WindowId">The window (or for sound events the channel) it happened in, or zero.</param>
/// <param name="Text">The line entered, for <see cref="GlkHostEventKind.Line"/>.</param>
/// <param name="Value1">
/// The key, for <see cref="GlkHostEventKind.Key"/>; the line's terminating key (zero for
/// return) for a line; the column for a click; the link value for a hyperlink.
/// </param>
/// <param name="Value2">The row, for a click.</param>
public sealed record GlkHostEvent(GlkHostEventKind Kind, int WindowId = 0, string? Text = null, uint Value1 = 0, uint Value2 = 0)
{
    /// <summary>
    /// A line entered in a window, ended by return or by <paramref name="terminator"/>, one
    /// of the special keys the request allowed.
    /// </summary>
    public static GlkHostEvent Line(int windowId, string text, uint terminator = 0) => new(GlkHostEventKind.Line, windowId, text, terminator);

    /// <summary>A key: a character, or a special key (a <c>keycode_</c> value).</summary>
    public static GlkHostEvent Key(int windowId, uint key) => new(GlkHostEventKind.Key, windowId, null, key);

    /// <summary>
    /// A click, at a character cell of a text grid or a pixel of a graphics window, counted
    /// from the window's top left.
    /// </summary>
    public static GlkHostEvent Mouse(int windowId, uint x, uint y) => new(GlkHostEventKind.Mouse, windowId, null, x, y);

    /// <summary>A hyperlink selected, by its (nonzero) link value.</summary>
    public static GlkHostEvent Hyperlink(int windowId, uint link) => new(GlkHostEventKind.Hyperlink, windowId, null, link);

    /// <summary>The timer is due.</summary>
    public static GlkHostEvent Timer { get; } = new(GlkHostEventKind.Timer);

    /// <summary>The display changed size.</summary>
    public static GlkHostEvent Arrange { get; } = new(GlkHostEventKind.Arrange);

    /// <summary>The graphics windows need drawing again.</summary>
    public static GlkHostEvent Redraw { get; } = new(GlkHostEventKind.Redraw);

    /// <summary>The sound on a channel played to its end.</summary>
    public static GlkHostEvent SoundEnded(int channelId) => new(GlkHostEventKind.SoundEnded, channelId);

    /// <summary>A volume change on a channel completed.</summary>
    public static GlkHostEvent VolumeChanged(int channelId) => new(GlkHostEventKind.VolumeChanged, channelId);

    /// <summary>There will be no more input.</summary>
    public static GlkHostEvent InputEnded { get; } = new(GlkHostEventKind.InputEnded);

    /// <summary>The host stops the run.</summary>
    public static GlkHostEvent Stop { get; } = new(GlkHostEventKind.Stop);
}

/// <summary>How <see cref="GlkLibrary.Run"/> ended.</summary>
public enum GlkRunEnd
{
    /// <summary>The program finished, or called <c>glk_exit</c>.</summary>
    Exited,

    /// <summary>The host said there would be no more input.</summary>
    InputEnded,

    /// <summary>The host stopped the run.</summary>
    Stopped,
}

/// <summary>
/// Thrown by a host, from any member, to stop the run at once; and thrown by the library
/// when <see cref="IGlkHost.WaitForInput"/> returns <see cref="GlkHostEvent.Stop"/> or
/// <see cref="GlkHostEvent.InputEnded"/>. <see cref="GlkLibrary.Run"/> catches it.
/// </summary>
public sealed class GlkStoppedException : Exception
{
    public GlkStoppedException()
        : this(GlkRunEnd.Stopped)
    {
    }

    public GlkStoppedException(string message)
        : base(message)
    {
        End = GlkRunEnd.Stopped;
    }

    public GlkStoppedException(string message, Exception innerException)
        : base(message, innerException)
    {
        End = GlkRunEnd.Stopped;
    }

    /// <summary>An exception for a run ended in the given way.</summary>
    public GlkStoppedException(GlkRunEnd end)
        : base(end == GlkRunEnd.InputEnded ? "The input ended." : "The run was stopped.")
    {
        End = end;
    }

    /// <summary>How the run ended: <see cref="GlkRunEnd.Stopped"/> or <see cref="GlkRunEnd.InputEnded"/>.</summary>
    public GlkRunEnd End { get; }
}
