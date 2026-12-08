// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.Json.Serialization;

namespace Quiddity;

/// <summary>
/// Something a story did to the screen, or to the speakers, while it ran: what a
/// <see cref="SessionPause"/> carries, in the order the story did it. One model serves both
/// virtual machines. It is the window model of Glk, the input and output system of Glulx:
/// a tree of windows, each a text buffer, a text grid, a graphics window, a blank window or
/// a pair dividing a space between two others. A Z-machine story has two windows, its lower
/// window as a buffer and its upper window as a grid above it. The events serialize as
/// JSON, each with its kind in the property <c>event</c>.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "event")]
[JsonDerivedType(typeof(WindowOpened), "windowOpened")]
[JsonDerivedType(typeof(WindowClosed), "windowClosed")]
[JsonDerivedType(typeof(WindowsArranged), "windowsArranged")]
[JsonDerivedType(typeof(WindowCleared), "windowCleared")]
[JsonDerivedType(typeof(TextPrinted), "textPrinted")]
[JsonDerivedType(typeof(GridCursorMoved), "gridCursorMoved")]
[JsonDerivedType(typeof(GridTextWritten), "gridTextWritten")]
[JsonDerivedType(typeof(ImageDrawn), "imageDrawn")]
[JsonDerivedType(typeof(RectangleFilled), "rectangleFilled")]
[JsonDerivedType(typeof(FlowBroken), "flowBroken")]
[JsonDerivedType(typeof(BackgroundColorSet), "backgroundColorSet")]
[JsonDerivedType(typeof(SoundChannelCreated), "soundChannelCreated")]
[JsonDerivedType(typeof(SoundChannelDestroyed), "soundChannelDestroyed")]
[JsonDerivedType(typeof(SoundPlayed), "soundPlayed")]
[JsonDerivedType(typeof(SoundStopped), "soundStopped")]
[JsonDerivedType(typeof(SoundPaused), "soundPaused")]
[JsonDerivedType(typeof(SoundVolumeChanged), "soundVolumeChanged")]
[JsonDerivedType(typeof(BeepSounded), "beepSounded")]
[JsonDerivedType(typeof(RuntimeWarning), "runtimeWarning")]
[JsonDerivedType(typeof(StoryEnded), "storyEnded")]
public abstract record SessionEvent;

/// <summary>The kinds of window, as in Glk.</summary>
public enum WindowKind
{
    /// <summary>A text buffer: a stream of styled text which scrolls, such as the main window.</summary>
    Buffer,

    /// <summary>A text grid: a fixed grid of characters with a cursor, such as a status line.</summary>
    Grid,

    /// <summary>A graphics window: pixels, drawn with images and filled rectangles.</summary>
    Graphics,

    /// <summary>A blank window, which shows nothing.</summary>
    Blank,

    /// <summary>A pair window, which divides its space between two others.</summary>
    Pair,
}

/// <summary>A window was opened. Where it is comes with the next <see cref="WindowsArranged"/>.</summary>
/// <param name="Window">The window's number, which no other open window has.</param>
/// <param name="Kind">What kind of window it is.</param>
public sealed record WindowOpened(int Window, WindowKind Kind) : SessionEvent;

/// <summary>A window was closed.</summary>
/// <param name="Window">The window's number.</param>
public sealed record WindowClosed(int Window) : SessionEvent;

/// <summary>
/// The windows were arranged anew: opened, closed, split differently or resized. Each
/// event gives the whole tree as it now is.
/// </summary>
/// <param name="Root">The window at the top of the tree, filling the screen, or null if none is open.</param>
public sealed record WindowsArranged(WindowLayout? Root) : SessionEvent;

/// <summary>
/// A window was cleared: a grid to spaces, a graphics window to its background color. A
/// buffer may be cleared too, which a transcript usually ignores.
/// </summary>
/// <param name="Window">The window's number.</param>
public sealed record WindowCleared(int Window) : SessionEvent;

/// <summary>
/// Text printed into a buffer window, in one style: consecutive text in the same style is
/// one event. Lines end with a newline character. The line the player typed is echoed as
/// text in <see cref="GlkStyle.Input"/>, with its newline.
/// </summary>
/// <param name="Window">The window's number.</param>
/// <param name="Text">The text.</param>
/// <param name="Style">How it is to look.</param>
/// <param name="Hyperlink">The hyperlink it is part of, if any: a number the story chose, never 0.</param>
public sealed record TextPrinted(int Window, string Text, TextStyle Style, int? Hyperlink = null) : SessionEvent;

/// <summary>The cursor of a grid window was moved.</summary>
/// <param name="Window">The window's number.</param>
/// <param name="X">The column, counting from 0.</param>
/// <param name="Y">The row, counting from 0.</param>
public sealed record GridCursorMoved(int Window, int X, int Y) : SessionEvent;

/// <summary>
/// Characters written into a grid window, along a row from a cell, replacing what was in
/// those cells. Characters which fall beyond the right edge are not written.
/// </summary>
/// <param name="Window">The window's number.</param>
/// <param name="X">The column of the first character, counting from 0.</param>
/// <param name="Y">The row, counting from 0.</param>
/// <param name="Text">The characters, one to a cell.</param>
/// <param name="Style">How they are to look.</param>
/// <param name="Hyperlink">The hyperlink they are part of, if any.</param>
public sealed record GridTextWritten(int Window, int X, int Y, string Text, TextStyle Style, int? Hyperlink = null) : SessionEvent;

/// <summary>Where an image goes among the text of a buffer window, as in Glk.</summary>
public enum ImageAlignment
{
    /// <summary>In the line, its bottom on the text's baseline.</summary>
    InlineUp,

    /// <summary>In the line, its top level with the top of the text.</summary>
    InlineDown,

    /// <summary>In the line, centered on the text.</summary>
    InlineCenter,

    /// <summary>In the left margin, with the text flowing around it.</summary>
    MarginLeft,

    /// <summary>In the right margin, with the text flowing around it.</summary>
    MarginRight,
}

/// <summary>An image drawn: placed among a buffer window's text, or drawn at a place in a graphics window.</summary>
/// <param name="Window">The window's number.</param>
/// <param name="Image">The image's resource number in the story's Blorb.</param>
/// <param name="Alignment">Where it goes among the text, in a buffer window; null in a graphics window.</param>
/// <param name="X">Where its left edge is, in a graphics window, in pixels; 0 in a buffer window.</param>
/// <param name="Y">Where its top edge is, in a graphics window, in pixels; 0 in a buffer window.</param>
/// <param name="Width">The width it is drawn at, in pixels.</param>
/// <param name="Height">The height it is drawn at, in pixels.</param>
/// <param name="Hyperlink">The hyperlink it is part of, if any.</param>
public sealed record ImageDrawn(int Window, int Image, ImageAlignment? Alignment, int X, int Y, int Width, int Height,
    int? Hyperlink = null) : SessionEvent;

/// <summary>A rectangle of a graphics window filled with a color, or with the window's background.</summary>
/// <param name="Window">The window's number.</param>
/// <param name="X">The left edge, in pixels.</param>
/// <param name="Y">The top edge, in pixels.</param>
/// <param name="Width">The width, in pixels.</param>
/// <param name="Height">The height, in pixels.</param>
/// <param name="Color">The color as 0xRRGGBB, or null for the window's background color.</param>
public sealed record RectangleFilled(int Window, int X, int Y, int Width, int Height, int? Color) : SessionEvent;

/// <summary>A flow break in a buffer window: the text after it starts below any image in the margins.</summary>
/// <param name="Window">The window's number.</param>
public sealed record FlowBroken(int Window) : SessionEvent;

/// <summary>A graphics window's background color changed, for what is cleared or filled with it from now on.</summary>
/// <param name="Window">The window's number.</param>
/// <param name="Color">The color as 0xRRGGBB.</param>
public sealed record BackgroundColorSet(int Window, int Color) : SessionEvent;

/// <summary>A sound channel was created.</summary>
/// <param name="Channel">The channel's number, which no other channel has.</param>
/// <param name="Volume">Its volume, where 0x10000 is full volume.</param>
public sealed record SoundChannelCreated(int Channel, int Volume) : SessionEvent;

/// <summary>A sound channel was destroyed, stopping any sound playing on it.</summary>
/// <param name="Channel">The channel's number.</param>
public sealed record SoundChannelDestroyed(int Channel) : SessionEvent;

/// <summary>A sound began to play on a channel, replacing whatever it was playing.</summary>
/// <param name="Channel">The channel's number.</param>
/// <param name="Sound">The sound's resource number in the story's Blorb.</param>
/// <param name="Repeats">How many times it plays: -1 for over and over until stopped.</param>
/// <param name="Notify">
/// Whether the story asked to be told when it has played to its end
/// (<see cref="PlaySession.SendSoundEnded"/>); if not, the host need not tell it.
/// </param>
public sealed record SoundPlayed(int Channel, int Sound, int Repeats, bool Notify = false) : SessionEvent;

/// <summary>The sound playing on a channel was stopped.</summary>
/// <param name="Channel">The channel's number.</param>
public sealed record SoundStopped(int Channel) : SessionEvent;

/// <summary>A channel was paused, or resumed.</summary>
/// <param name="Channel">The channel's number.</param>
/// <param name="Paused">Whether it is now paused.</param>
public sealed record SoundPaused(int Channel, bool Paused) : SessionEvent;

/// <summary>A channel's volume was changed.</summary>
/// <param name="Channel">The channel's number.</param>
/// <param name="Volume">The new volume, where 0x10000 is full volume.</param>
/// <param name="Duration">Over how many milliseconds the change is made: 0 for at once.</param>
/// <param name="Notify">
/// Whether the story asked to be told when a change with a duration has been made
/// (<see cref="PlaySession.SendVolumeChanged"/>); if not, the host need not tell it.
/// </param>
public sealed record SoundVolumeChanged(int Channel, int Volume, int Duration, bool Notify = false) : SessionEvent;

/// <summary>One of the Z-machine's two beeps.</summary>
/// <param name="Number">1 for a high beep, 2 for a low one.</param>
public sealed record BeepSounded(int Number) : SessionEvent;

/// <summary>
/// The story did something the virtual machine leaves undefined, and carried on: for
/// instance, it read from an empty stack. Each kind of mistake is reported once.
/// </summary>
/// <param name="Message">What it did, and where.</param>
public sealed record RuntimeWarning(string Message) : SessionEvent;

/// <summary>Why a story stopped.</summary>
public enum EndReason
{
    /// <summary>The story ended itself, as it does when the player quits.</summary>
    Quit,

    /// <summary>The story did something the virtual machine cannot carry out, and was stopped.</summary>
    Error,
}

/// <summary>The story stopped: the last event a session reports.</summary>
/// <param name="Reason">Why.</param>
/// <param name="Message">For an error, what went wrong.</param>
public sealed record StoryEnded(EndReason Reason, string? Message = null) : SessionEvent;

/// <summary>The styles of Glk, which a story chooses among for its text.</summary>
public enum GlkStyle
{
    /// <summary>Ordinary text.</summary>
    Normal = 0,

    /// <summary>Emphasized text, usually italic: Inform's italic type.</summary>
    Emphasized = 1,

    /// <summary>Preformatted text, in a fixed-width font: Inform's fixed letter spacing.</summary>
    Preformatted = 2,

    /// <summary>A large header, such as the story's title.</summary>
    Header = 3,

    /// <summary>A smaller header, usually bold, such as a room's name: Inform's bold type.</summary>
    Subheader = 4,

    /// <summary>A warning or something of great importance, such as the end of the story.</summary>
    Alert = 5,

    /// <summary>A note, such as a change in the score.</summary>
    Note = 6,

    /// <summary>A quotation or a passage set apart.</summary>
    BlockQuote = 7,

    /// <summary>What the player typed.</summary>
    Input = 8,

    /// <summary>A style of the story's own.</summary>
    User1 = 9,

    /// <summary>A second style of the story's own.</summary>
    User2 = 10,
}

/// <summary>
/// How text is to look: the Glk style the story chose, and what is known of how it looks.
/// A Glulx story chooses a style and may hint at its appearance; a Z-machine story asks
/// for bold, italic, fixed-width and reverse video, and colors, which are given here with
/// the nearest Glk style (italic as <see cref="GlkStyle.Emphasized"/>, bold as
/// <see cref="GlkStyle.Subheader"/>, fixed-width as <see cref="GlkStyle.Preformatted"/>,
/// as Inform's own styles are on Glulx).
/// </summary>
/// <param name="Style">The Glk style.</param>
/// <param name="Bold">Whether it is bold.</param>
/// <param name="Italic">Whether it is italic.</param>
/// <param name="Fixed">Whether it is in a fixed-width font.</param>
/// <param name="Reverse">Whether its colors are reversed.</param>
/// <param name="Foreground">The color of the text as 0xRRGGBB, or null for the default.</param>
/// <param name="Background">The color behind it as 0xRRGGBB, or null for the default.</param>
public sealed record TextStyle(GlkStyle Style = GlkStyle.Normal, bool Bold = false, bool Italic = false,
    bool Fixed = false, bool Reverse = false, int? Foreground = null, int? Background = null)
{
    /// <summary>Ordinary text, in the default colors.</summary>
    public static TextStyle Normal { get; } = new();

    /// <summary>What the player typed, as echoed.</summary>
    public static TextStyle Input { get; } = new(GlkStyle.Input);
}

/// <summary>Which side of a pair window the window that sets its size is on.</summary>
public enum SplitDirection
{
    /// <summary>On the left.</summary>
    Left,

    /// <summary>On the right.</summary>
    Right,

    /// <summary>Above.</summary>
    Above,

    /// <summary>Below.</summary>
    Below,
}

/// <summary>How a pair window is divided.</summary>
/// <param name="Direction">
/// Which side of the pair the window given the size is on: <see cref="WindowLayout.First"/>
/// for <see cref="SplitDirection.Above"/> and <see cref="SplitDirection.Left"/>,
/// <see cref="WindowLayout.Second"/> for <see cref="SplitDirection.Below"/> and
/// <see cref="SplitDirection.Right"/>.
/// </param>
/// <param name="Proportional">Whether <paramref name="Size"/> is a percentage of the pair's space, rather than a size.</param>
/// <param name="Size">The key window's share: a percentage, or a size in lines or columns (pixels for a graphics window).</param>
/// <param name="KeyWindow">The window whose size the split is measured in, if it is still open.</param>
/// <param name="Border">Whether a border is drawn between the two.</param>
public sealed record WindowSplit(SplitDirection Direction, bool Proportional, int Size, int? KeyWindow, bool Border);

/// <summary>
/// A window in the arrangement, where it is on the screen, and, for a pair window, how it
/// divides its space. Positions and sizes are in characters, the units of
/// <see cref="PlayOptions.Width"/> and <see cref="PlayOptions.Height"/>.
/// </summary>
/// <param name="Window">The window's number.</param>
/// <param name="Kind">What kind of window it is.</param>
/// <param name="Left">Its left edge.</param>
/// <param name="Top">Its top edge.</param>
/// <param name="Width">Its width, which may be 0.</param>
/// <param name="Height">Its height, which may be 0.</param>
public sealed record WindowLayout(int Window, WindowKind Kind, int Left, int Top, int Width, int Height)
{
    /// <summary>For a pair window, how it is divided.</summary>
    public WindowSplit? Split { get; init; }

    /// <summary>For a pair window, the window above or to the left.</summary>
    public WindowLayout? First { get; init; }

    /// <summary>For a pair window, the window below or to the right.</summary>
    public WindowLayout? Second { get; init; }
}
