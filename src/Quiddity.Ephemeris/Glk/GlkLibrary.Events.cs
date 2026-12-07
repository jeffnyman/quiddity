// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkLibrary.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using System.Text;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>Events: the requests that say what to wait for, and waiting for them.</summary>
public sealed partial class GlkLibrary
{
    // The timer's interval in milliseconds, zero for none, and when it last went off, on the
    // clock's timestamps.
    private uint timerInterval;
    private long timerStarted;

    // Events that are ready before anything is waited for: a sound or volume change that has
    // already finished.
    private readonly Queue<(uint Type, uint Val1, uint Val2)> readyEvents = new();

    public override void Select(GlkEvent? ev)
    {
        ev ??= new GlkEvent();
        ClearEvent(ev);

        while (true)
        {
            if (readyEvents.TryDequeue(out var ready))
            {
                SetEvent(ev, ready.Type, null, ready.Val1, ready.Val2);
                return;
            }

            // A timer that is due goes first, but never stacks up: the next is an interval
            // from now.
            if (TimerDue())
            {
                timerStarted = clock.GetTimestamp();
                SetEvent(ev, evtype_Timer, null, 0, 0);
                return;
            }

            var input = Host.WaitForInput(BuildRequest());
            if (Accept(input, ev))
                return;
        }
    }

    public override void SelectPoll(GlkEvent? ev)
    {
        ev ??= new GlkEvent();
        ClearEvent(ev);

        // A finished sound or the timer; player input is never polled for.
        if (readyEvents.TryDequeue(out var ready))
        {
            SetEvent(ev, ready.Type, null, ready.Val1, ready.Val2);
            return;
        }

        if (TimerDue())
        {
            timerStarted = clock.GetTimestamp();
            SetEvent(ev, evtype_Timer, null, 0, 0);
        }
    }

    private static void ClearEvent(GlkEvent ev) => SetEvent(ev, evtype_None, null, 0, 0);

    private static void SetEvent(GlkEvent ev, uint type, GlkWindow? win, uint val1, uint val2)
    {
        ev.Type = type;
        ev.Win = win;
        ev.Val1 = val1;
        ev.Val2 = val2;
    }

    private bool TimerDue() =>
        timerInterval != 0 && clock.GetElapsedTime(timerStarted) >= TimeSpan.FromMilliseconds(timerInterval);

    /// <summary>What every window is waiting for, and the timer.</summary>
    private GlkInputRequest BuildRequest()
    {
        var lines = new List<GlkLineRequest>();
        var keys = new List<GlkKeyRequest>();
        var mice = new List<int>();
        var links = new List<int>();
        foreach (var window in windows)
        {
            if (window.LineRequest is { } line)
                lines.Add(new GlkLineRequest(window.Id, line.Initial, line.MaxLength, line.Unicode, line.Echo, line.Terminators));
            if (window.CharRequest != 0)
                keys.Add(new GlkKeyRequest(window.Id, window.CharRequest == 2));
            if (window.MouseRequest)
                mice.Add(window.Id);
            if (window.HyperlinkRequest)
                links.Add(window.Id);
        }

        TimeSpan? due = null;
        if (timerInterval != 0)
        {
            var left = TimeSpan.FromMilliseconds(timerInterval) - clock.GetElapsedTime(timerStarted);
            due = left < TimeSpan.Zero ? TimeSpan.Zero : left;
        }

        return new GlkInputRequest(lines, keys, mice, links, timerInterval, due);
    }

    /// <summary>
    /// Turns what the host reported into the event, or returns false if it is not one the
    /// story is waiting for, so that the library waits again.
    /// </summary>
    private bool Accept(GlkHostEvent input, GlkEvent ev)
    {
        ArgumentNullException.ThrowIfNull(input);
        var window = input.WindowId == 0 ? null : windows.Find(w => w.Id == input.WindowId);
        switch (input.Kind)
        {
            case GlkHostEventKind.Line when window?.LineRequest is not null:
                CompleteLine(window, input.Text ?? "", input.Value1, ev);
                return true;

            case GlkHostEventKind.Key when window is { CharRequest: not 0 }:
                {
                    // Through the Latin-1 request a character is 0 to 255 or a special key;
                    // anything else is a question mark.
                    var key = input.Value1;
                    if (window.CharRequest == 1 && key > 0xFF && !IsSpecialKey(key))
                        key = '?';
                    window.CharRequest = 0;
                    SetEvent(ev, evtype_CharInput, window, key, 0);
                    return true;
                }

            case GlkHostEventKind.Mouse when window is { MouseRequest: true }:
                // The request is finished, and the event carries the column and row of a
                // grid, or the pixel of a graphics window, from the window's corner.
                window.MouseRequest = false;
                SetEvent(ev, evtype_MouseInput, window, input.Value1, input.Value2);
                return true;

            case GlkHostEventKind.Hyperlink when input.Value1 != 0 && window is { HyperlinkRequest: true }:
                window.HyperlinkRequest = false;
                SetEvent(ev, evtype_Hyperlink, window, input.Value1, 0);
                return true;

            case GlkHostEventKind.Timer when timerInterval != 0:
                timerStarted = clock.GetTimestamp();
                SetEvent(ev, evtype_Timer, null, 0, 0);
                return true;

            case GlkHostEventKind.Arrange:
                // The windows are laid out again for the new size first, and then the story
                // hears of it, with no window since every window may have changed.
                Arrange();
                SetEvent(ev, evtype_Arrange, null, 0, 0);
                return true;

            case GlkHostEventKind.Redraw:
                SetEvent(ev, evtype_Redraw, null, 0, 0);
                return true;

            case GlkHostEventKind.SoundEnded:
                return SoundEnded(input.WindowId, ev);

            case GlkHostEventKind.VolumeChanged:
                return VolumeChanged(input.WindowId, ev);

            case GlkHostEventKind.InputEnded:
                throw new GlkStoppedException(GlkRunEnd.InputEnded);

            case GlkHostEventKind.Stop:
                throw new GlkStoppedException(GlkRunEnd.Stopped);

            default:
                // The timer when there is none, or input for a window that does not want it.
                return false;
        }
    }

    // ----- Line input -----

    public override void RequestLineEvent(GlkWindow? win, Ptr<byte> buf, uint maxlen, uint initlen) =>
        RequestLine(win, buf, default, maxlen, initlen, false, "request_line_event");

    public override void RequestLineEventUni(GlkWindow? win, Ptr<uint> buf, uint maxlen, uint initlen) =>
        RequestLine(win, default, buf, maxlen, initlen, true, "request_line_event_uni");

    private void RequestLine(GlkWindow? win, Ptr<byte> buf, Ptr<uint> ubuf, uint maxlen, uint initlen, bool uni, string function)
    {
        if (LiveWindow(win, function) is not { } window)
            return;

        // Only text windows take lines, and a window has one input request at a time.
        if (window is not (TextBufferWindow or TextGridWindow))
        {
            Warn(function + ": window does not support keyboard input");
            return;
        }

        if (window.LineRequest is not null || window.CharRequest != 0)
        {
            Warn(function + ": window already has keyboard request");
            return;
        }

        if (uni ? ubuf.IsNull : buf.IsNull)
            maxlen = 0;

        var request = new LineRequest
        {
            Buffer = buf,
            UnicodeBuffer = ubuf,
            MaxLength = maxlen,
            Unicode = uni,
            Echo = window.EchoLineInput,
            Terminators = window.LineTerminators,
        };

        var initial = new StringBuilder();
        for (var i = 0; i < Math.Min(initlen, maxlen); i++)
            AppendCharacter(initial, uni ? ubuf[i] : buf[i]);
        request.Initial = initial.ToString();

        if (GliRegisterArr is not null)
            request.ArrayRock = GliRegisterArr(request.BufferObject, maxlen, request.TypeDescription);

        window.LineRequest = request;
    }

    public override void CancelLineEvent(GlkWindow? win, GlkEvent? ev)
    {
        ev ??= new GlkEvent();
        ClearEvent(ev);
        if (LiveWindow(win, "cancel_line_event") is not { LineRequest: not null } window)
            return;

        // The line typed so far is the host's, which it hands over now; the event is the one
        // the player would have produced by entering it.
        CompleteLine(window, Host.LineInputCancelled(window.Id) ?? "", 0, ev);
    }

    /// <summary>
    /// The line goes into the buffer, as many characters as fit, and the event carries the
    /// count and the terminator. If echoing is on, the line is shown in the window, in the
    /// input style and with a newline after it (a text grid keeps it where it was typed and
    /// moves its cursor to the next row), and is copied to the window's echo stream.
    /// </summary>
    private void CompleteLine(LibraryWindow window, string text, uint terminator, GlkEvent ev)
    {
        var request = window.LineRequest!;
        window.LineRequest = null;

        uint count = 0;
        var typed = new List<uint>();
        foreach (var rune in text.EnumerateRunes())
        {
            if (count >= request.MaxLength)
                break;
            var ch = (uint)rune.Value;
            if (request.Unicode)
            {
                request.UnicodeBuffer[(int)count] = ch;
            }
            else
            {
                if (ch > 0xFF)
                    ch = '?';
                request.Buffer[(int)count] = (byte)ch;
            }

            typed.Add(ch);
            count++;
        }

        if (request.Echo)
        {
            foreach (var ch in typed)
                WindowOutput(window, ch, style_Input, 0);
            WindowOutput(window, '\n', style_Input, 0);

            if (window.EchoStream is { } echo)
            {
                foreach (var ch in typed)
                    echo.PutChar(ch);
                echo.PutChar('\n');
            }
        }

        // The buffer was lent for the request, and the story has it back now that the line is
        // in it.
        GliUnregisterArr?.Invoke(request.BufferObject, request.MaxLength, request.TypeDescription, request.ArrayRock);

        if (!request.Terminators.Contains(terminator))
            terminator = 0;
        SetEvent(ev, evtype_LineInput, window, count, terminator);
    }

    public override void SetEchoLineEvent(GlkWindow? win, uint val)
    {
        if (LiveWindow(win, "set_echo_line_event") is { } window)
            window.EchoLineInput = val != 0;
    }

    /// <summary>
    /// The special keys that end later line input in a window, besides return; any other
    /// key in the list is left out.
    /// </summary>
    public override void SetTerminatorsLineEvent(GlkWindow? win, Ptr<uint> keycodes, uint count)
    {
        if (LiveWindow(win, "set_terminators_line_event") is not { } window)
            return;
        var keys = new List<uint>();
        for (var i = 0; !keycodes.IsNull && i < count; i++)
        {
            if (IsSpecialKey(keycodes[i]) && keycodes[i] != keycode_Return)
                keys.Add(keycodes[i]);
        }

        window.LineTerminators = keys;
    }

    // ----- Character input -----

    public override void RequestCharEvent(GlkWindow? win) => RequestChar(win, 1, "request_char_event");

    public override void RequestCharEventUni(GlkWindow? win) => RequestChar(win, 2, "request_char_event_uni");

    private void RequestChar(GlkWindow? win, int kind, string function)
    {
        if (LiveWindow(win, function) is not { } window)
            return;

        // Graphics windows take keys too, as gestalt_GraphicsCharInput says; only blank and
        // pair windows take nothing.
        if (window is not (TextBufferWindow or TextGridWindow or GraphicsWindow))
        {
            Warn(function + ": window does not support keyboard input");
            return;
        }

        if (window.LineRequest is not null || window.CharRequest != 0)
        {
            Warn(function + ": window already has keyboard request");
            return;
        }

        window.CharRequest = kind;
    }

    public override void CancelCharEvent(GlkWindow? win)
    {
        if (LiveWindow(win, "cancel_char_event") is { } window)
            window.CharRequest = 0;
    }

    // ----- Mouse and hyperlink input -----

    /// <summary>
    /// Asks for the next click in a window. Only a text grid or a graphics window takes
    /// clicks; asking of another is allowed but does nothing.
    /// </summary>
    public override void RequestMouseEvent(GlkWindow? win)
    {
        if (LiveWindow(win, "request_mouse_event") is { } window && window is TextGridWindow or GraphicsWindow)
            window.MouseRequest = true;
    }

    public override void CancelMouseEvent(GlkWindow? win)
    {
        if (LiveWindow(win, "cancel_mouse_event") is { } window)
            window.MouseRequest = false;
    }

    /// <summary>
    /// Asks for the next hyperlink selected in a window. Only a text buffer or a text grid
    /// can show a link; asking of another is allowed but does nothing.
    /// </summary>
    public override void RequestHyperlinkEvent(GlkWindow? win)
    {
        if (LiveWindow(win, "request_hyperlink_event") is { } window && window is TextBufferWindow or TextGridWindow)
            window.HyperlinkRequest = true;
    }

    public override void CancelHyperlinkEvent(GlkWindow? win)
    {
        if (LiveWindow(win, "cancel_hyperlink_event") is { } window)
            window.HyperlinkRequest = false;
    }

    // ----- The timer -----

    /// <summary>Starts timer events every so many milliseconds, or stops them for zero.</summary>
    public override void RequestTimerEvents(uint millisecs)
    {
        timerInterval = millisecs;
        timerStarted = clock.GetTimestamp();
    }
}
