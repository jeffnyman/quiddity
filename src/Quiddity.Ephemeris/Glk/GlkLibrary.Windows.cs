// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkLibrary.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Dispatch;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>The windows: opening, closing, the tree and its layout, and output to them.</summary>
public sealed partial class GlkLibrary
{
    private readonly Dictionary<(uint Type, uint Style, uint Hint), int> styleHints = [];

    /// <summary>The window, if it is one of this library's and still open; else a warning and null.</summary>
    private LibraryWindow? LiveWindow(GlkWindow? win, string function)
    {
        if (win is LibraryWindow window && windows.Contains(window))
            return window;
        Warn(function + ": invalid id.");
        return null;
    }

    public override GlkWindow? WindowGetRoot() => root;

    public override GlkWindow? WindowOpen(GlkWindow? split, uint method, uint size, uint wintype, uint rock)
    {
        // The first window is the whole display and the split arguments are ignored; every
        // later window splits an existing one.
        LibraryWindow? splitwin = null;
        if (root is null)
        {
            if (split is not null)
            {
                Warn("window_open: there are no windows, so the split window must be zero.");
                return null;
            }
        }
        else
        {
            if (split is null)
            {
                Warn("window_open: a window to split is required once windows exist.");
                return null;
            }

            splitwin = LiveWindow(split, "window_open");
            if (splitwin is null)
                return null;

            var direction = method & winmethod_DirMask;
            var division = method & winmethod_DivisionMask;
            if (direction > winmethod_Below || division is not (winmethod_Fixed or winmethod_Proportional))
            {
                Warn("window_open: bad method " + method.ToString("X", System.Globalization.CultureInfo.InvariantCulture) + ".");
                return null;
            }
        }

        var hints = Frozen(wintype);
        LibraryWindow window;
        switch (wintype)
        {
            case wintype_Blank:
                window = new BlankWindow(this, nextWindowId, rock, hints);
                break;
            case wintype_TextBuffer:
                window = new TextBufferWindow(this, nextWindowId, rock, hints);
                break;
            case wintype_TextGrid:
                window = new TextGridWindow(this, nextWindowId, rock, hints);
                break;
            case wintype_Graphics:
                if (!host.CanDrawImages(wintype_Graphics))
                {
                    // A host that cannot show pictures gets no graphics window, which is what
                    // gestalt_Graphics answering zero promised.
                    Warn("window_open: graphics windows are not supported.");
                    return null;
                }

                window = new GraphicsWindow(this, nextWindowId, rock, hints, CellWidth, CellHeight);
                break;
            default:
                Warn("window_open: unknown window type " + wintype + ".");
                return null;
        }

        nextWindowId++;
        windows.Add(window);
        AddStream(window.Stream);
        Register(window, GiDispatch.gidisp_Class_Window);

        if (splitwin is null)
        {
            root = window;
            Host.WindowOpened(Info(window));
        }
        else
        {
            // The split window is replaced by a pair holding it and the new window, the new
            // window on the side the direction says, and the new window is the key.
            var direction = method & winmethod_DirMask;
            var newFirst = direction is winmethod_Above or winmethod_Left;
            var oldParent = splitwin.Parent;
            var pair = new PairWindow(this, nextWindowId++, newFirst ? window : splitwin, newFirst ? splitwin : window, method, size, window);
            windows.Add(pair);
            AddStream(pair.Stream);
            Register(pair, GiDispatch.gidisp_Class_Window);

            if (oldParent is not null)
            {
                oldParent.Replace(splitwin, pair);
            }
            else
            {
                root = pair;
                pair.Parent = null;
            }

            splitwin.Parent = pair;
            window.Parent = pair;
            Host.WindowOpened(Info(window));
            Host.WindowOpened(Info(pair));
        }

        Arrange();
        return window;
    }

    public override void WindowClose(GlkWindow? win, StreamResult? result)
    {
        if (LiveWindow(win, "window_close") is not { } window)
            return;

        if (result is not null)
        {
            result.ReadCount = window.Stream.ReadCount;
            result.WriteCount = window.Stream.WriteCount;
        }

        if (window.Parent is { } parent)
        {
            // The sibling takes over the pair's place and space.
            var sibling = ReferenceEquals(parent.First, window) ? parent.Second : parent.First;
            if (parent.Parent is { } grandparent)
            {
                grandparent.Replace(parent, sibling);
            }
            else
            {
                root = sibling;
                sibling.Parent = null;
            }

            Forget(window, true);
            Forget(parent, false);
        }
        else
        {
            root = null;
            Forget(window, true);
        }

        // A pair whose key window has gone has no key, and its sized child gets nothing.
        foreach (var remaining in windows)
        {
            if (remaining is PairWindow pair && pair.Key is { } key && !windows.Contains(key))
                pair.Key = null;
        }

        Arrange();
    }

    // Removes a window, and with it its subtree, and detaches whatever pointed at it.
    private void Forget(LibraryWindow window, bool subtree)
    {
        if (subtree && window is PairWindow pair)
        {
            Forget(pair.First, true);
            Forget(pair.Second, true);
        }

        if (ReferenceEquals(pendingWindow, window))
            FlushOutput();

        if (window.LineRequest is { } request)
        {
            GliUnregisterArr?.Invoke(request.BufferObject, request.MaxLength, request.TypeDescription, request.ArrayRock);
            window.LineRequest = null;
        }

        Unregister(window, GiDispatch.gidisp_Class_Window);
        windows.Remove(window);
        RemoveStream(window.Stream);
        window.EchoStream = null;
        Host.WindowClosed(window.Id);
    }

    public override void WindowGetSize(GlkWindow? win, Ptr<uint> widthptr, Ptr<uint> heightptr)
    {
        var (width, height) = LiveWindow(win, "window_get_size") is { } window ? window.Size : (0, 0);
        if (!widthptr.IsNull)
            widthptr.Value = (uint)width;
        if (!heightptr.IsNull)
            heightptr.Value = (uint)height;
    }

    public override void WindowSetArrangement(GlkWindow? win, uint method, uint size, GlkWindow? keywin)
    {
        if (LiveWindow(win, "window_set_arrangement") is not { } window)
            return;
        if (window is not PairWindow pair)
        {
            Warn("window_set_arrangement: not a pair window.");
            return;
        }

        var direction = method & winmethod_DirMask;
        var division = method & winmethod_DivisionMask;
        var vertical = direction is winmethod_Above or winmethod_Below;

        // The split can be resized, and can change sides, but not turn: a top-and-bottom
        // pair stays that way.
        if (direction > winmethod_Below || vertical != pair.IsVertical)
        {
            Warn("window_set_arrangement: a split cannot change between vertical and horizontal.");
            return;
        }

        if (division is not (winmethod_Fixed or winmethod_Proportional))
        {
            Warn("window_set_arrangement: bad method " + method.ToString("X", System.Globalization.CultureInfo.InvariantCulture) + ".");
            return;
        }

        // A new key must be a window below the pair, and not a pair; none keeps the old one.
        if (keywin is not null)
        {
            if (LiveWindow(keywin, "window_set_arrangement") is not { } key)
                return;
            if (key is PairWindow || !IsDescendant(key, pair))
            {
                Warn("window_set_arrangement: keywin must be a descendant.");
                return;
            }

            pair.Key = key;
        }

        // A change of side puts the children the other way round.
        if ((direction is winmethod_Above or winmethod_Left) != (pair.Direction is winmethod_Above or winmethod_Left))
            (pair.First, pair.Second) = (pair.Second, pair.First);

        pair.Method = method & (winmethod_DirMask | winmethod_DivisionMask | winmethod_BorderMask);
        pair.SplitSize = size;
        Arrange();
    }

    public override void WindowGetArrangement(GlkWindow? win, Ptr<uint> methodptr, Ptr<uint> sizeptr, Ptr<GlkWindow?> keywinptr)
    {
        if (LiveWindow(win, "window_get_arrangement") is not { } window)
            return;
        if (window is not PairWindow pair)
        {
            Warn("window_get_arrangement: not a pair window.");
            return;
        }

        if (!methodptr.IsNull)
            methodptr.Value = pair.Method;
        if (!sizeptr.IsNull)
            sizeptr.Value = pair.SplitSize;
        if (!keywinptr.IsNull)
            keywinptr.Value = pair.Key;
    }

    public override GlkWindow? WindowIterate(GlkWindow? win, Ptr<uint> rockptr) =>
        Iterate(windows, win as LibraryWindow, rockptr, w => w.Rock, "window_iterate");

    public override uint WindowGetRock(GlkWindow? win) => LiveWindow(win, "window_get_rock")?.Rock ?? 0;

    public override uint WindowGetType(GlkWindow? win) => LiveWindow(win, "window_get_type")?.Type ?? 0;

    public override GlkWindow? WindowGetParent(GlkWindow? win) => LiveWindow(win, "window_get_parent")?.Parent;

    public override GlkWindow? WindowGetSibling(GlkWindow? win)
    {
        if (LiveWindow(win, "window_get_sibling") is not { Parent: { } parent } window)
            return null;
        return ReferenceEquals(parent.First, window) ? parent.Second : parent.First;
    }

    public override void WindowClear(GlkWindow? win)
    {
        if (LiveWindow(win, "window_clear") is not { } window)
            return;

        switch (window)
        {
            case TextBufferWindow:
                Host.Cleared(window.Id);
                break;
            case TextGridWindow grid:
                if (ReferenceEquals(pendingWindow, grid))
                    FlushOutput();
                grid.Clear();
                Host.Cleared(window.Id);
                break;
            case GraphicsWindow:
                Host.Cleared(window.Id);
                break;
        }
    }

    public override void WindowMoveCursor(GlkWindow? win, uint xpos, uint ypos)
    {
        if (LiveWindow(win, "window_move_cursor") is not { } window)
            return;
        if (window is not TextGridWindow grid)
        {
            Warn("window_move_cursor: not a TextGrid window.");
            return;
        }

        // A column past the end wraps to the next row when something is printed, and a row
        // past the bottom is off the window.
        grid.CursorX = (int)Math.Min(xpos, int.MaxValue);
        grid.CursorY = (int)Math.Min(ypos, int.MaxValue);
        Host.CursorMoved(grid.Id, grid.CursorX, grid.CursorY);
    }

    public override GlkStream? WindowGetStream(GlkWindow? win) => LiveWindow(win, "window_get_stream")?.Stream;

    public override void WindowSetEchoStream(GlkWindow? win, GlkStream? str)
    {
        if (LiveWindow(win, "window_set_echo_stream") is not { } window)
            return;

        LibraryStream? echo = null;
        if (str is not null && (echo = LiveStream(str, "window_set_echo_stream")) is null)
            return;

        // A window may not echo to itself, or to a chain that leads back to it.
        for (var check = echo; check is WindowStream ws; check = ws.Window.EchoStream)
        {
            if (ReferenceEquals(ws.Window, window))
            {
                Warn("window_set_echo_stream: the echo stream would loop back to the window.");
                return;
            }
        }

        window.EchoStream = echo;
    }

    public override GlkStream? WindowGetEchoStream(GlkWindow? win) => LiveWindow(win, "window_get_echo_stream")?.EchoStream;

    public override void SetWindow(GlkWindow? win)
    {
        if (win is null)
        {
            currentStream = null;
            return;
        }

        if (LiveWindow(win, "set_window") is { } window)
            currentStream = window.Stream;
    }

    // ----- Layout -----

    private int CellWidth => Math.Max(host.CellWidth, 1);

    private int CellHeight => Math.Max(host.CellHeight, 1);

    /// <summary>Lays the tree out again over the display, from the root down, and tells the host.</summary>
    private void Arrange()
    {
        if (root is not null)
            Layout(root, 0, 0, Math.Max(host.Width, 0), Math.Max(host.Height, 0));

        var list = new List<GlkWindowInfo>();
        AddInfo(list, root);
        Host.Arranged(list);
    }

    private void AddInfo(List<GlkWindowInfo> list, LibraryWindow? window)
    {
        if (window is null)
            return;
        list.Add(Info(window));
        if (window is PairWindow pair)
        {
            AddInfo(list, pair.First);
            AddInfo(list, pair.Second);
        }
    }

    private static GlkWindowInfo Info(LibraryWindow window)
    {
        var (width, height) = window.Size;
        var split = window is PairWindow pair
            ? new GlkSplit(pair.First.Id, pair.Second.Id, pair.Method, pair.SplitSize, pair.Key?.Id ?? 0)
            : null;
        return new GlkWindowInfo(window.Id, window.Type, window.Rock, window.Parent?.Id ?? 0,
            window.Left, window.Top, window.Columns, window.Rows, width, height, window.Hints, split);
    }

    private void Layout(LibraryWindow window, int left, int top, int width, int height)
    {
        if (window is not PairWindow pair)
        {
            window.Place(left, top, width, height);
            return;
        }

        window.Place(left, top, width, height);

        // The sized child gets its fixed size in the key window's units (cells for a text
        // window, pixels for a graphics window, and nothing for a blank one or no key), or its
        // percentage of the space, and the other child gets the rest. A pair only ever divides
        // what it was given.
        var extent = pair.IsVertical ? height : width;
        int sized;
        if (pair.Division == winmethod_Fixed)
        {
            sized = pair.Key switch
            {
                GraphicsWindow => Cells(pair.SplitSize, pair.IsVertical ? CellHeight : CellWidth),
                TextBufferWindow or TextGridWindow => (int)Math.Min(pair.SplitSize, int.MaxValue),
                _ => 0,
            };
        }
        else
        {
            sized = (int)((long)extent * Math.Min(pair.SplitSize, 100) / 100);
        }

        sized = Math.Clamp(sized, 0, extent);
        var first = ReferenceEquals(pair.SizedChild, pair.First) ? sized : extent - sized;

        // The first child is above or to the left, so it starts where the pair does and the
        // second starts where the first ends.
        if (pair.IsVertical)
        {
            Layout(pair.First, left, top, width, first);
            Layout(pair.Second, left, top + first, width, height - first);
        }
        else
        {
            Layout(pair.First, left, top, first, height);
            Layout(pair.Second, left + first, top, width - first, height);
        }
    }

    /// <summary>How many whole character cells hold a size given in pixels.</summary>
    private static int Cells(uint pixels, int cell) =>
        cell <= 1 ? (int)Math.Min(pixels, int.MaxValue) : (int)Math.Min((pixels + (uint)cell - 1) / (uint)cell, int.MaxValue);

    private static bool IsDescendant(LibraryWindow window, PairWindow ancestor)
    {
        for (var at = window.Parent; at is not null; at = at.Parent)
        {
            if (ReferenceEquals(at, ancestor))
                return true;
        }

        return false;
    }

    // ----- Output to windows -----

    /// <summary>
    /// A character printed to a window's stream: into a text buffer's run of text, into the
    /// cells of a text grid at its cursor, and nowhere for any other window.
    /// </summary>
    internal void WindowOutput(LibraryWindow window, uint ch, uint style, uint link)
    {
        switch (window)
        {
            case TextBufferWindow:
                if (!ReferenceEquals(pendingWindow, window) || pendingStyle != style || pendingLink != link)
                {
                    FlushOutput();
                    pendingWindow = window;
                    pendingStyle = style;
                    pendingLink = link;
                }

                AppendCharacter(pendingText, ch);
                break;

            case TextGridWindow grid:
                // Characters are laid into the grid left to right and top to bottom; a
                // newline or the end of a row moves to the start of the next row, and off the
                // last row nothing more happens until the cursor is moved.
                if (ch == '\n')
                {
                    grid.CursorX = 0;
                    grid.CursorY++;
                    return;
                }

                if (grid.CursorX >= grid.Columns)
                {
                    grid.CursorX = 0;
                    grid.CursorY++;
                }

                if (grid.CursorY >= grid.Rows || grid.Columns == 0)
                    return;

                if (!ReferenceEquals(pendingWindow, grid) || pendingStyle != style || pendingLink != link
                    || pendingY != grid.CursorY || pendingX + pendingCells != grid.CursorX)
                {
                    FlushOutput();
                    pendingWindow = grid;
                    pendingStyle = style;
                    pendingLink = link;
                    pendingX = grid.CursorX;
                    pendingY = grid.CursorY;
                }

                grid.Set(ch, style, link);
                AppendCharacter(pendingText, ch);
                pendingCells++;
                grid.CursorX++;
                break;
        }
    }

    /// <summary>
    /// Hands the run of text in progress, if any, to the host: as is done before any other
    /// call to it, and as a host may ask when it stops the story between calls.
    /// </summary>
    public void FlushOutput()
    {
        if (pendingWindow is null)
            return;
        var window = pendingWindow;
        var text = pendingText.ToString();
        pendingWindow = null;
        pendingText.Clear();
        var cells = pendingCells;
        pendingCells = 0;
        if (text.Length == 0)
            return;

        if (window is TextGridWindow)
        {
            if (cells > 0)
                host.GridWrite(window.Id, pendingX, pendingY, text, pendingStyle, pendingLink);
        }
        else
        {
            host.Print(window.Id, text, pendingStyle, pendingLink);
        }
    }

    // ----- Styles -----

    public override void StylehintSet(uint wintype, uint styl, uint hint, int val)
    {
        if (styl >= style_NUMSTYLES || hint >= stylehint_NUMHINTS)
            return;
        styleHints[(wintype, styl, hint)] = val;
    }

    public override void StylehintClear(uint wintype, uint styl, uint hint) => styleHints.Remove((wintype, styl, hint));

    public override uint StyleDistinguish(GlkWindow? win, uint styl1, uint styl2)
    {
        if (LiveWindow(win, "style_distinguish") is not { } window)
            return 0;
        return Host.Appearance(window.Id, styl1) is { } one
            && Host.Appearance(window.Id, styl2) is { } other
            && one.DiffersFrom(other) ? 1u : 0u;
    }

    public override uint StyleMeasure(GlkWindow? win, uint styl, uint hint, Ptr<uint> result)
    {
        if (LiveWindow(win, "style_measure") is not { } window)
            return 0;
        if (Host.Appearance(window.Id, styl)?.Measure(hint) is not { } value)
            return 0;
        if (!result.IsNull)
            result.Value = value;
        return 1;
    }

    /// <summary>
    /// The hints that apply to a window of the given type, taken down as it opens: a hint
    /// set for all types is the ground, and one set for this type is laid over it.
    /// </summary>
    private List<GlkStyleHint> Frozen(uint wintype)
    {
        var hints = new SortedDictionary<(uint Style, uint Hint), int>();
        foreach (var ((type, style, hint), value) in styleHints)
        {
            if (type == wintype_AllTypes)
                hints[(style, hint)] = value;
        }

        foreach (var ((type, style, hint), value) in styleHints)
        {
            if (type == wintype && type != wintype_AllTypes)
                hints[(style, hint)] = value;
        }

        var list = new List<GlkStyleHint>(hints.Count);
        foreach (var ((style, hint), value) in hints)
            list.Add(new GlkStyleHint(style, hint, value));
        return list;
    }
}
