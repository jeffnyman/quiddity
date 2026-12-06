// Ported from CheapGlk 1.0.6: cgmisc.c (and gi_debug.c, the part of it CheapGlk uses).
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk
{
    private readonly byte[] CharTolowerTable = new byte[256];
    private readonly byte[] CharToupperTable = new byte[256];

    // (gli_register_obj, gli_unregister_obj, gli_register_arr and gli_unregister_arr are
    // the fields GliRegisterObj and so on of the Glk base class.)

    /// <summary>This is needed to redisplay prompts properly after debug output. Not interesting.</summary>
    private int DebugOutputCounter;

    internal void GliInitializeMisc()
    {
        int ix;
        int res;

        // Initialize the to-uppercase and to-lowercase tables. These should *not* be
        // localized to a platform-native character set! They are intended to work on
        // Latin-1 data, and the code below correctly sets up the tables for that
        // character set.

        for (ix = 0; ix < 256; ix++)
        {
            CharToupperTable[ix] = (byte)ix;
            CharTolowerTable[ix] = (byte)ix;
        }
        for (ix = 0; ix < 256; ix++)
        {
            if (ix >= 'A' && ix <= 'Z')
                res = ix + ('a' - 'A');
            else if (ix >= 0xC0 && ix <= 0xDE && ix != 0xD7)
                res = ix + 0x20;
            else
                res = 0;
            if (res != 0)
            {
                CharTolowerTable[ix] = (byte)res;
                CharToupperTable[res] = (byte)ix;
            }
        }
    }

    /// <summary>
    /// <c>glk_exit</c>. The C calls <c>exit(0)</c>; here that is a
    /// <see cref="GlkExitException"/>, which <see cref="Run"/> catches.
    /// </summary>
    public override void Exit()
    {
        if (GliDebugger != 0)
            GidebugAnnounceCycle(gidebug_cycle_End);
        throw new GlkExitException(0);
    }

    public override void SetInterruptHandler(Action? func)
    {
        // This cheap library doesn't understand interrupts.
    }

    public override byte CharToLower(byte ch) => CharTolowerTable[ch];

    public override byte CharToUpper(byte ch) => CharToupperTable[ch];

    public override void Select(GlkEvent? ev)
    {
        // event_t *event: the C dereferences it unconditionally.
        var @event = ev!;
        var win = GliWindowGet();

        GliEventClearevent(@event);

        if (GliDebugger != 0)
        {
            GidebugAnnounceCycle(gidebug_cycle_InputWait);
            if (DebugOutputCounter != 0)
            {
                DebugOutputCounter = 0;
                Printf(">");
            }
        }
        Stdout.Flush();

        if (win == null || !(win.CharRequest != 0 || win.LineRequest != 0))
        {
            // No input requests. This is legal, but a pity, because the correct behavior
            // is to wait forever. Bye bye.
            // The C loops on getchar() forever, even after the end of input. Here the
            // loop reads to the end of input, and then, rather than spin forever, throws.
            while (Stdin.Getc() != -1)
            {
            }
            throw new InvalidOperationException("glk_select: no input request, so the library waits forever");
        }

        if (win.CharRequest != 0)
        {
            var buf = new byte[256];
            uint kval;
            uint len;

            // How cheap are we? We don't want to fiddle with line buffering, so we just
            // accept an entire line (terminated by return) and use the first key.
            // Remember that return has to be turned into a special keycode (and so would
            // other keys, if we could recognize them.)

            while (true)
            {
                // If debug mode is on, it may capture input, in which case we need to
                // loop until real input arrives.

                if (!Stdin.Fgets(new Ptr<byte>(buf), 255))
                {
                    Printf("\n<end of input>\n");
                    Exit();
                }

                if (GliDebugger != 0)
                {
                    if (buf[0] == '/')
                    {
                        PerformDebugCommand(new Ptr<byte>(buf, 1));
                        DebugOutputCounter = 0;
                        Printf(">");
                        continue;
                    }
                }

                // not debug input
                break;
            }

            if (GliUtf8input == 0)
            {
                // C's char is signed: a byte of 0x80 or more becomes a large glui32.
                kval = unchecked((uint)(sbyte)buf[0]);
            }
            else
            {
                int val;
                val = Strlen(new Ptr<byte>(buf));
                if (val != 0 && (buf[val - 1] == '\n' || buf[val - 1] == '\r'))
                    val--;
                var kvalArr = new uint[1];
                len = GliParseUtf8(new Ptr<byte>(buf), (uint)val, new Ptr<uint>(kvalArr), 1);
                kval = kvalArr[0];
                if (len == 0)
                    kval = '\n';
            }

            if (kval == '\r' || kval == '\n')
            {
                kval = GlkConst.keycode_Return;
            }
            else
            {
                if (win.CharRequestUni == 0 && kval >= 0x100)
                    kval = '?';
            }

            win.CharRequest = 0;
            @event.Type = GlkConst.evtype_CharInput;
            @event.Win = win;
            @event.Val1 = kval;
        }
        else
        {
            // line_request
            var buf = new byte[256];
            int val;
            uint ix;

            while (true)
            {
                // If debug mode is on, it may capture input, in which case we need to
                // loop until real input arrives.

                if (!Stdin.Fgets(new Ptr<byte>(buf), 255))
                {
                    Printf("\n<end of input>\n");
                    Exit();
                }

                if (GliDebugger != 0)
                {
                    if (buf[0] == '/')
                    {
                        PerformDebugCommand(new Ptr<byte>(buf, 1));
                        DebugOutputCounter = 0;
                        Printf(">");
                        continue;
                    }
                }

                // not debug input
                break;
            }

            val = Strlen(new Ptr<byte>(buf));
            if (val != 0 && (buf[val - 1] == '\n' || buf[val - 1] == '\r'))
                val--;

            if (GliUtf8input == 0)
            {
                if ((uint)val > win.Linebuflen)
                    val = (int)win.Linebuflen;
                if (win.LineRequestUni == 0)
                {
                    if (val > 0)
                        Array.Copy(buf, 0, win.Linebuf.Array!, win.Linebuf.Offset, val);
                }
                else
                {
                    var destbuf = win.LinebufUni;
                    for (ix = 0; ix < (uint)val; ix++)
                        destbuf[(int)ix] = buf[ix];
                }
            }
            else
            {
                var ubuf = new uint[256];
                val = (int)GliParseUtf8(new Ptr<byte>(buf), (uint)val, new Ptr<uint>(ubuf), 256);
                if ((uint)val > win.Linebuflen)
                    val = (int)win.Linebuflen;
                if (win.LineRequestUni == 0)
                {
                    var destbuf = win.Linebuf;
                    for (ix = 0; ix < (uint)val; ix++)
                    {
                        uint kval = ubuf[ix];
                        if (kval >= 0x100)
                            kval = '?';
                        destbuf[(int)ix] = (byte)kval;
                    }
                }
                else
                {
                    // We ought to perform Unicode Normalization Form C here.
                    var destbuf = win.LinebufUni;
                    for (ix = 0; ix < (uint)val; ix++)
                        destbuf[(int)ix] = ubuf[ix];
                }
            }

            if (win.LineRequestUni == 0)
            {
                if (win.Echostr != null)
                    GliStreamEchoLine(win.Echostr, win.Linebuf, (uint)val);
            }
            else
            {
                if (win.Echostr != null)
                    GliStreamEchoLineUni(win.Echostr, win.LinebufUni, (uint)val);
            }

            if (GliUnregisterArr != null)
            {
                if (win.LineRequestUni == 0)
                    GliUnregisterArr(win.LinebufObject, win.Linebuflen, "&+#!Cn", win.Inarrayrock);
                else
                    GliUnregisterArr(win.LinebufObject, win.Linebuflen, "&+#!Iu", win.Inarrayrock);
            }

            win.LineRequest = 0;
            win.LineRequestUni = 0;
            win.Linebuf = default;
            win.LinebufUni = default;
            @event.Type = GlkConst.evtype_LineInput;
            @event.Win = win;
            @event.Val1 = (uint)val;
        }

        if (GliDebugger != 0)
            GidebugAnnounceCycle(gidebug_cycle_InputAccept);
    }

    public override void SelectPoll(GlkEvent? ev)
    {
        GliEventClearevent(ev!);

        // This only checks for timer events at the moment, and we don't support any, so
        // I guess this is a pretty simple function.
    }

    public override void Tick()
    {
        // Do nothing.
    }

    public override void RequestTimerEvents(uint millisecs)
    {
        // Don't make me laugh.
    }

    // cgmisc.c also defines gidispatch_set_object_registry,
    // gidispatch_set_retained_registry, gidispatch_get_objrock and
    // gidispatch_set_autorestore_registry. In this port they are methods of GiDispatch
    // (Dispatch/GiDispatch.cs), which work through the Glk base class's registry fields
    // and iterators, as the C does through CheapGlk's.

    private int PerformDebugCommand(Ptr<byte> cmd)
    {
        int res;

        if (GliUtf8input == 0)
        {
            // The string is Latin-1. We should convert to UTF-8. We do this in a very
            // lazy way: alloc the largest possible buffer.
            int len = 4 * Strlen(cmd) + 4;
            var allocbuf = new byte[len];
            var ptr = new Ptr<byte>(allocbuf);
            int count = 0;
            while (cmd.Value != 0)
            {
                // *cmd is a C char, which is signed.
                count += GliEncodeUtf8(unchecked((uint)(sbyte)cmd.Value), ptr + count, len - count);
                cmd++;
            }
            ptr[count] = 0;
            cmd = ptr;
        }

        int val = Strlen(cmd);
        if (val != 0 && (cmd[val - 1] == '\n' || cmd[val - 1] == '\r'))
            cmd[val - 1] = 0;

        res = GidebugPerformCommand(cmd);

        return res;
    }

    // gi_debug.c. The debugger UI is only active with the -D option. No program in this
    // port registers a debug handler (Glulxe's debugger is not ported), so
    // gidebug_announce_cycle does nothing, and gidebug_perform_command reports that there
    // is no debug feature, as gi_debug.c does with no handler.

    internal const int gidebug_cycle_Start = 1;
    internal const int gidebug_cycle_End = 2;
    internal const int gidebug_cycle_InputWait = 3;
    internal const int gidebug_cycle_InputAccept = 4;
    internal const int gidebug_cycle_DebugPause = 5;
    internal const int gidebug_cycle_DebugUnpause = 6;

    /// <summary><c>gidebug_announce_cycle</c>: no cycle handler is ever registered.</summary>
    internal static void GidebugAnnounceCycle(int cycle)
    {
    }

    /// <summary><c>gidebug_perform_command</c>, with no command handler registered.</summary>
    internal int GidebugPerformCommand(Ptr<byte> cmd)
    {
        GidebugOutput("The interpreter does not have a debug feature.");
        return 1;
    }

    /// <summary>
    /// <c>gidebug_output</c>: sends a line of text to the "debug console", if the user has
    /// requested debugging mode. (The text is UTF-8 whether or not the library output has
    /// requested that encoding.)
    /// </summary>
    internal void GidebugOutput(string text)
    {
        if (GliDebugger != 0)
        {
            Printf("Debug: " + text + "\n");
            DebugOutputCounter++;
        }
    }

    /// <summary>
    /// <c>gidebug_pause</c>: blocks and waits for debug commands, until
    /// gidebug_perform_command returns nonzero.
    /// </summary>
    internal void GidebugPause()
    {
        if (GliDebugger == 0)
            return;

        GidebugAnnounceCycle(gidebug_cycle_DebugPause);
        DebugOutputCounter = 0;
        Printf(">>");
        Stdout.Flush();

        while (true)
        {
            var buf = new byte[256];
            int unpause;

            if (!Stdin.Fgets(new Ptr<byte>(buf), 255))
            {
                Printf("\n<end of input>\n");
                break;
            }
            var res = new Ptr<byte>(buf);

            // The slash is optional at the beginning of a line grabbed this way.
            if (res[0] == '/')
                res++;

            unpause = PerformDebugCommand(res);
            if (unpause != 0)
            {
                DebugOutputCounter = 0;
                break;
            }

            DebugOutputCounter = 0;
            Printf(">>");
        }

        GidebugAnnounceCycle(gidebug_cycle_DebugUnpause);
    }
}
#pragma warning restore CA1707
