// Ported from Glulxe 0.6.1: main.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics.CodeAnalysis;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

// Top-level code. The globals main.c defines (vm_exited_cleanly, gamefile, gamefile_start,
// gamefile_len, init_err, init_err2, init_rng_seed) are the fields declared in Glulxe.cs;
// their C initial values are the fields' defaults, except vm_exited_cleanly, which starts
// TRUE in the C but 0 here. Nothing reads it (only autosave code, not compiled in, would),
// and glk_main sets it before anything else.
public sealed partial class Glulxe : IGlkUnixProgram
{
    /// <summary>
    /// <c>library_start_hook</c>: called at the beginning of glk_main. This is not normally
    /// necessary -- the library can do all its setup work before calling glk_main -- but
    /// iosglk has some weird cases which require it.
    /// </summary>
    private Action? LibraryStartHook;

    /// <summary>
    /// <c>library_autorestore_hook</c>: called right after the VM's initial setup. This is
    /// an appropriate time to autorestore an initial game state, if the library has that
    /// capability.
    /// </summary>
    private Action? LibraryAutorestoreHook;

    /// <summary>get_error_win()'s static <c>errorwin</c>.</summary>
    private GlkWindow? Errorwin;

    /// <summary>
    /// <c>glk_main()</c>: the top-level routine. This does everything, and consequently is
    /// very simple.
    /// </summary>
    public void GlkMain()
    {
        VmExitedCleanly = 0;

        LibraryStartHook?.Invoke();

        if (!InitErr.IsNull)
        {
            FatalError2(GlulxeCStr.ToStr(InitErr), InitErr2.IsNull ? null : GlulxeCStr.ToStr(InitErr2));
            return;
        }

        if (IsGamefileValid() == 0)
        {
            // The fatal error has already been displayed.
            return;
        }

        GlulxSetrandom(InitRngSeed);
        // FLOAT_SUPPORT
        if (InitFloat() == 0)
        {
            return;
        }
        if (InitDispatch() == 0)
        {
            return;
        }
        // (init_profile() always succeeds: the profiler is not compiled in.)

        SetupVm();
        LibraryAutorestoreHook?.Invoke();
        ExecuteLoop();
        FinalizeVm();

        Gamefile = null;
        GamefileStart = 0;
        GamefileLen = 0;
        InitErr = Ptr<byte>.Null;
        VmExitedCleanly = 1;

        // (profile_quit() does nothing.)
        Glk.Exit();
    }

    /// <summary><c>set_library_start_hook()</c>.</summary>
    internal void SetLibraryStartHook(Action? func)
    {
        LibraryStartHook = func;
    }

    /// <summary><c>set_library_autorestore_hook()</c>.</summary>
    internal void SetLibraryAutorestoreHook(Action? func)
    {
        LibraryAutorestoreHook = func;
    }

    /// <summary>
    /// <c>get_error_win()</c>: return a window in which to display errors. The first time
    /// this is called, it creates a new window; after that it returns the window it first
    /// created.
    /// </summary>
    private GlkWindow? GetErrorWin()
    {
        if (Errorwin is null)
        {
            GlkWindow? rootwin = Glk.WindowGetRoot();
            if (rootwin is null)
            {
                Errorwin = Glk.WindowOpen(null, 0, 0, GlkConst.wintype_TextBuffer, 1);
            }
            else
            {
                Errorwin = Glk.WindowOpen(rootwin, GlkConst.winmethod_Below | GlkConst.winmethod_Fixed,
                    3, GlkConst.wintype_TextBuffer, 0);
            }
            if (Errorwin is null)
                Errorwin = rootwin;
        }

        return Errorwin;
    }

    // glulxe.h's fatal_error and nonfatal_warning macros.

    [DoesNotReturn]
    internal void FatalError(string s) => FatalErrorHandler(s, null, 0, 0);

    [DoesNotReturn]
    internal void FatalError2(string s1, string? s2) => FatalErrorHandler(s1, s2, 0, 0);

    [DoesNotReturn]
    internal void FatalErrorI(string s, int v) => FatalErrorHandler(s, null, 1, v);

    /// <summary><c>fatal_error_i</c> with a glui32 value, which C converts to glsi32.</summary>
    [DoesNotReturn]
    internal void FatalErrorI(string s, uint v) => FatalErrorHandler(s, null, 1, (int)v);

    internal void NonfatalWarning(string s) => NonfatalWarningHandler(s, null, 0, 0);

    internal void NonfatalWarning2(string s1, string? s2) => NonfatalWarningHandler(s1, s2, 0, 0);

    internal void NonfatalWarningI(string s, int v) => NonfatalWarningHandler(s, null, 1, v);

    /// <summary><c>nonfatal_warning_i</c> with a glui32 value, which C converts to glsi32.</summary>
    internal void NonfatalWarningI(string s, uint v) => NonfatalWarningHandler(s, null, 1, (int)v);

    /// <summary>
    /// <c>fatal_error_handler()</c>: display an error in the error window, and then exit.
    /// The C takes <c>char *</c> strings; here they are strings of characters 0 to 255,
    /// each one byte of the C string (see <see cref="GlulxeCStr"/>).
    /// </summary>
    [DoesNotReturn]
    internal void FatalErrorHandler(string str, string? arg, int useval, int val)
    {
        GlkWindow? win;

        // (The debugger is not compiled in, so debugger_handle_crash() does nothing.)

        win = GetErrorWin();
        if (win is not null)
        {
            Glk.SetWindow(win);
            Glk.PutString(GlulxeCStr.FromStr("Glulxe fatal error: "));
            Glk.PutString(GlulxeCStr.FromStr(str));
            if (arg is not null || useval != 0)
            {
                Glk.PutString(GlulxeCStr.FromStr(" ("));
                if (arg is not null)
                    Glk.PutString(GlulxeCStr.FromStr(arg));
                if (arg is not null && useval != 0)
                    Glk.PutString(GlulxeCStr.FromStr(" "));
                if (useval != 0)
                    StreamHexnum(val);
                Glk.PutString(GlulxeCStr.FromStr(")"));
            }
            Glk.PutString(GlulxeCStr.FromStr("\n"));
        }
        Glk.Exit();
        // glk_exit() does not return (the library's Exit throws GlkExitException).
        throw new InvalidOperationException("glk_exit returned.");
    }

    /// <summary>
    /// <c>nonfatal_warning_handler()</c>: display a warning in the error window, and then
    /// continue.
    /// </summary>
    internal void NonfatalWarningHandler(string str, string? arg, int useval, int val)
    {
        GlkWindow? win = GetErrorWin();
        if (win is not null)
        {
            GlkStream? oldstr = Glk.StreamGetCurrent();
            Glk.SetWindow(win);
            Glk.PutString(GlulxeCStr.FromStr("Glulxe warning: "));
            Glk.PutString(GlulxeCStr.FromStr(str));
            if (arg is not null || useval != 0)
            {
                Glk.PutString(GlulxeCStr.FromStr(" ("));
                if (arg is not null)
                    Glk.PutString(GlulxeCStr.FromStr(arg));
                if (arg is not null && useval != 0)
                    Glk.PutString(GlulxeCStr.FromStr(" "));
                if (useval != 0)
                    StreamHexnum(val);
                Glk.PutString(GlulxeCStr.FromStr(")"));
            }
            Glk.PutString(GlulxeCStr.FromStr("\n"));
            Glk.StreamSetCurrent(oldstr);
        }
    }

    /// <summary><c>stream_hexnum()</c>: write a signed integer to the current Glk output stream.</summary>
    private void StreamHexnum(int val)
    {
        Span<byte> buf = stackalloc byte[16];
        uint ival;
        int ix;

        if (val == 0)
        {
            Glk.PutChar((byte)'0');
            return;
        }

        if (val < 0)
        {
            Glk.PutChar((byte)'-');
            ival = 0u - (uint)val;
        }
        else
        {
            ival = (uint)val;
        }

        ix = 0;
        while (ival != 0)
        {
            buf[ix] = (byte)((ival % 16) + '0');
            if (buf[ix] > '9')
                buf[ix] += (byte)('A' - ('9' + 1));
            ix++;
            ival /= 16;
        }

        while (ix != 0)
        {
            ix--;
            Glk.PutChar(buf[ix]);
        }
    }
}

/// <summary>
/// Conversions between C strings (<c>char *</c>, NUL-terminated bytes) and .NET strings
/// whose characters are the bytes (0 to 255), so that bytes pass through unchanged.
/// </summary>
internal static class GlulxeCStr
{
    /// <summary>A new NUL-terminated byte array holding the string's characters as bytes.</summary>
    public static Ptr<byte> FromStr(string s)
    {
        var bytes = new byte[s.Length + 1];
        for (int i = 0; i < s.Length; i++)
            bytes[i] = (byte)s[i];
        return new Ptr<byte>(bytes);
    }

    /// <summary>The bytes of a C string, up to its NUL, as a string of characters 0 to 255.</summary>
    public static string ToStr(Ptr<byte> p)
    {
        var arr = p.Array!;
        int end = p.Offset;
        while (end < arr.Length && arr[end] != 0)
            end++;
        var chars = new char[end - p.Offset];
        for (int i = 0; i < chars.Length; i++)
            chars[i] = (char)arr[p.Offset + i];
        return new string(chars);
    }
}
