// Ported from CheapGlk 1.0.6: cgwindow.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

// Since we're not using any kind of cursor movement or terminal emulation, we're
// dreadfully limited in what kind of windows we support. In fact, we can only support one
// window at a time, and that must be a wintype_TextBuffer. Printing to this window simply
// means printing to stdout, and reading from it means reading from stdin. (The input code
// is in glk_select(), and the output is in glk_put_char() etc.)

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk
{
    private CgWindow? Mainwin;

    internal CgWindow? GliNewWindow(uint rock)
    {
        var win = new CgWindow();

        win.Magicnum = MAGIC_WINDOW_NUM;
        win.Rock = rock;

        win.Str = GliNewStream(strtype_Window, 0, 1, 0);
        win.Str!.Win = win;
        win.Echostr = null;

        win.LineRequest = 0;
        win.CharRequest = 0;
        win.LineRequestUni = 0;
        win.CharRequestUni = 0;
        win.Linebuf = default;
        win.LinebufUni = default;
        win.Linebuflen = 0;

        if (GliRegisterObj != null)
            win.DispRock = GliRegisterObj(win, GiDispatch.gidisp_Class_Window);
        else
            win.DispRock.Ptr = null;

        return win;
    }

    internal void GliDeleteWindow(CgWindow win)
    {
        if (win.HasLinebuf)
        {
            // (The C passes "&+#!Cn" here even for a glui32 buffer.)
            GliUnregisterArr?.Invoke(win.LinebufObject, win.Linebuflen, "&+#!Cn", win.Inarrayrock);
            win.Linebuf = default;
            win.LinebufUni = default;
        }

        if (GliUnregisterObj != null)
        {
            GliUnregisterObj(win, GiDispatch.gidisp_Class_Window, win.DispRock);
            win.DispRock.Ptr = null;
        }

        win.Magicnum = 0;

        // Close window's stream.
        GliDeleteStream(Mainwin!.Str!);
        Mainwin.Str = null;

        // The window doesn't own its echostr; closing the window doesn't close the echostr.
        win.Echostr = null;
    }

    public override GlkWindow? WindowOpen(GlkWindow? split, uint method, uint size, uint wintype, uint rock)
    {
        CgWindow? win;

        if (Mainwin != null || split != null)
        {
            // This cheap library only allows you to open a window if there aren't any
            // other windows. But it's legal for the program to ask for multiple windows.
            // So we don't print a warning; we just return NULL.
            return null;
        }

        if (wintype != GlkConst.wintype_TextBuffer)
        {
            // This cheap library only allows you to open text buffer windows. Again,
            // don't print a warning.
            return null;
        }

        win = GliNewWindow(rock);
        if (win == null)
        {
            GliStrictWarning("window_open: unable to create window.");
            return null;
        }

        Mainwin = win;
        return Mainwin;
    }

    public override void WindowClose(GlkWindow? win, StreamResult? result)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_close: invalid id.");
            return;
        }

        GliStreamFillResult(Mainwin.Str!, result);

        GliDeleteWindow(Mainwin);
        Mainwin = null;
    }

    internal CgWindow? GliWindowGet() => Mainwin;

    public override GlkWindow? WindowGetRoot()
    {
        // If there's a window, it's the root window.
        if (Mainwin != null)
            return Mainwin;
        else
            return null;
    }

    public override GlkWindow? WindowIterate(GlkWindow? win, Ptr<uint> rockptr)
    {
        // Iteration is really simple when there can only be one window.

        if (win == null)
        {
            // They're asking for the first window. Return the main window if it exists,
            // or 0 if there is none.
            if (Mainwin == null)
            {
                if (!rockptr.IsNull)
                    rockptr.Value = 0;
                return null;
            }

            if (!rockptr.IsNull)
                rockptr.Value = Mainwin.Rock;
            return Mainwin;
        }
        else if (win == Mainwin)
        {
            // They're asking for the next window. There is none.
            if (!rockptr.IsNull)
                rockptr.Value = 0;
            return null;
        }
        else
        {
            GliStrictWarning("window_iterate: invalid id.");
            return null;
        }
    }

    public override uint WindowGetRock(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_rock: invalid id.");
            return 0;
        }

        return Mainwin.Rock;
    }

    public override uint WindowGetType(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_type: invalid id.");
            return 0;
        }

        return GlkConst.wintype_TextBuffer;
    }

    public override GlkWindow? WindowGetParent(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_parent: invalid id.");
            return null;
        }

        return null;
    }

    public override GlkWindow? WindowGetSibling(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_sibling: invalid id.");
            return null;
        }

        return null;
    }

    public override GlkStream? WindowGetStream(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_stream: invalid id.");
            return null;
        }

        return Mainwin.Str;
    }

    public override void WindowSetEchoStream(GlkWindow? win, GlkStream? str)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_set_echo_stream: invalid window id.");
            return;
        }

        Mainwin.Echostr = (CgStream?)str;
    }

    public override GlkStream? WindowGetEchoStream(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_echo_stream: invalid id.");
            return null;
        }

        var str = Mainwin.Echostr;

        if (str != null)
            return str;
        else
            return null;
    }

    public override void SetWindow(GlkWindow? win)
    {
        if (win == null)
        {
            GliStreamSetCurrent(null);
        }
        else
        {
            if (win != Mainwin)
            {
                GliStrictWarning("set_window: invalid id.");
                return;
            }
            GliStreamSetCurrent(Mainwin.Str);
        }
    }

    public override void RequestCharEvent(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("request_char_event: invalid id");
            return;
        }

        if (Mainwin.CharRequest != 0 || Mainwin.LineRequest != 0)
        {
            GliStrictWarning("request_char_event: window already has keyboard request");
            return;
        }

        Mainwin.CharRequest = 1;
        Mainwin.CharRequestUni = 0;
    }

    public override void RequestLineEvent(GlkWindow? win, Ptr<byte> buf, uint maxlen, uint initlen)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("request_line_event: invalid id");
            return;
        }

        if (Mainwin.CharRequest != 0 || Mainwin.LineRequest != 0)
        {
            GliStrictWarning("request_line_event: window already has keyboard request");
            return;
        }

        Mainwin.LineRequest = 1;
        Mainwin.LineRequestUni = 0;
        Mainwin.Linebuf = buf;
        Mainwin.LinebufUni = default;
        Mainwin.Linebuflen = maxlen;

        if (GliRegisterArr != null)
            Mainwin.Inarrayrock = GliRegisterArr(buf, maxlen, "&+#!Cn");
    }

    public override void RequestCharEventUni(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("request_char_event: invalid id");
            return;
        }

        if (Mainwin.CharRequest != 0 || Mainwin.LineRequest != 0)
        {
            GliStrictWarning("request_char_event: window already has keyboard request");
            return;
        }

        Mainwin.CharRequest = 1;
        Mainwin.CharRequestUni = 1;
    }

    public override void RequestLineEventUni(GlkWindow? win, Ptr<uint> buf, uint maxlen, uint initlen)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("request_line_event: invalid id");
            return;
        }

        if (Mainwin.CharRequest != 0 || Mainwin.LineRequest != 0)
        {
            GliStrictWarning("request_line_event: window already has keyboard request");
            return;
        }

        Mainwin.LineRequest = 1;
        Mainwin.LineRequestUni = 1;
        Mainwin.Linebuf = default;
        Mainwin.LinebufUni = buf;
        Mainwin.Linebuflen = maxlen;

        if (GliRegisterArr != null)
            Mainwin.Inarrayrock = GliRegisterArr(buf, maxlen, "&+#!Iu");
    }

    public override void RequestMouseEvent(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("request_mouse_event: invalid id");
            return;
        }
        // Yeah, right
    }

    public override void CancelCharEvent(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("cancel_char_event: invalid id");
            return;
        }

        Mainwin.CharRequest = 0;
    }

    public override void CancelLineEvent(GlkWindow? win, GlkEvent? ev)
    {
        ev ??= new GlkEvent();

        GliEventClearevent(ev);

        if (win == null || win != Mainwin)
        {
            GliStrictWarning("cancel_line_event: invalid id");
            return;
        }

        if (Mainwin.LineRequest != 0)
        {
            if (GliUnregisterArr != null)
            {
                // This could be a char array or a glui32 array.
                var typedesc = Mainwin.LineRequestUni != 0 ? "&+#!Iu" : "&+#!Cn";
                GliUnregisterArr(Mainwin.LinebufObject, Mainwin.Linebuflen, typedesc, Mainwin.Inarrayrock);
            }

            Mainwin.LineRequest = 0;
            Mainwin.Linebuf = default;
            Mainwin.LinebufUni = default;
            Mainwin.Linebuflen = 0;

            // Since there's only one window and no arrangement events, once a
            // glk_select() starts, it can only end with actual line or character input.
            // But it's possible that the program will set a line input request and then
            // immediately cancel it. In that case, no input has occurred, so we set val1
            // to zero.

            ev.Type = GlkConst.evtype_LineInput;
            ev.Val1 = 0;
            ev.Val2 = 0;
            ev.Win = Mainwin;
        }
    }

    public override void CancelMouseEvent(GlkWindow? win)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("cancel_mouse_event: invalid id");
            return;
        }
        // Yeah, right
    }

    public override void WindowClear(GlkWindow? win)
    {
        int ix;

        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_clear: invalid id.");
            return;
        }

        if (Mainwin.LineRequest != 0)
        {
            GliStrictWarning("window_clear: window has pending line request");
            return;
        }

        for (ix = 0; ix < GliScreenheight; ix++)
            Stdout.Putc('\n');
    }

    public override void WindowMoveCursor(GlkWindow? win, uint xpos, uint ypos)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_move_cursor: invalid id.");
            return;
        }

        GliStrictWarning("window_move_cursor: cannot move cursor in a TextBuffer window.");
    }

    public override void WindowGetSize(GlkWindow? win, Ptr<uint> widthptr, Ptr<uint> heightptr)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_size: invalid id.");
            return;
        }

        if (!widthptr.IsNull)
            widthptr.Value = (uint)GliScreenwidth;
        if (!heightptr.IsNull)
            heightptr.Value = (uint)GliScreenheight;
    }

    public override void WindowGetArrangement(GlkWindow? win, Ptr<uint> methodptr, Ptr<uint> sizeptr, Ptr<GlkWindow?> keywinptr)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_get_arrangement: invalid id.");
            return;
        }

        GliStrictWarning("window_get_arrangement: not a Pair window.");
    }

    public override void WindowSetArrangement(GlkWindow? win, uint method, uint size, GlkWindow? keywin)
    {
        if (win == null || win != Mainwin)
        {
            GliStrictWarning("window_set_arrangement: invalid id.");
            return;
        }

        GliStrictWarning("window_set_arrangement: not a Pair window.");
    }

    public override uint ImageDraw(GlkWindow? win, uint image, int val1, int val2)
    {
        GliStrictWarning("image_draw: graphics not supported.");
        return 0;
    }

    public override uint ImageDrawScaled(GlkWindow? win, uint image, int val1, int val2, uint width, uint height)
    {
        GliStrictWarning("image_draw_scaled: graphics not supported.");
        return 0;
    }

    public override uint ImageGetInfo(uint image, Ptr<uint> width, Ptr<uint> height)
    {
        GliStrictWarning("image_get_info: graphics not supported.");
        return 0;
    }

    public override void WindowFlowBreak(GlkWindow? win)
    {
        GliStrictWarning("window_flow_break: graphics not supported.");
    }

    public override void WindowEraseRect(GlkWindow? win, int left, int top, uint width, uint height)
    {
        GliStrictWarning("window_erase_rect: graphics not supported.");
    }

    public override void WindowFillRect(GlkWindow? win, uint color, int left, int top, uint width, uint height)
    {
        GliStrictWarning("window_fill_rect: graphics not supported.");
    }

    public override void WindowSetBackgroundColor(GlkWindow? win, uint color)
    {
        GliStrictWarning("window_set_background_color: graphics not supported.");
    }

    public override void SetHyperlink(uint linkval)
    {
        GliStrictWarning("set_hyperlink: hyperlinks not supported.");
    }

    public override void SetHyperlinkStream(GlkStream? str, uint linkval)
    {
        GliStrictWarning("set_hyperlink_stream: hyperlinks not supported.");
    }

    public override void RequestHyperlinkEvent(GlkWindow? win)
    {
        GliStrictWarning("request_hyperlink_event: hyperlinks not supported.");
    }

    public override void CancelHyperlinkEvent(GlkWindow? win)
    {
        GliStrictWarning("cancel_hyperlink_event: hyperlinks not supported.");
    }

    public override void SetEchoLineEvent(GlkWindow? win, uint val)
    {
        GliStrictWarning("set_echo_line_event: not supported.");
    }

    public override void SetTerminatorsLineEvent(GlkWindow? win, Ptr<uint> keycodes, uint count)
    {
        GliStrictWarning("set_terminators_line_event: not supported.");
    }
}
#pragma warning restore CA1707
