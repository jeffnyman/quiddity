// Ported from Glulxe 0.6.1: unixstrt.c and unixstrt.h
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

// Unix-specific code. The reference is built without GLKUNIX_AUTOSAVE_FEATURES, VM_PROFILING
// and VM_DEBUGGER, so their options, the autosave hooks, and unixstrt.h's autosave
// declarations are not ported.
public sealed partial class Glulxe
{
    /// <summary>
    /// <c>glkunix_arguments</c>: the only command-line arguments are the filename and the
    /// number of undo states, and the RNG seed. (Without the terminating
    /// <c>glkunix_arg_End</c> entry.)
    /// </summary>
    private static readonly GlkunixArgument[] GlkunixArguments =
    [
        new("--undo", GlkunixArg.glkunix_arg_ValueFollows, "Number of undo states to store."),
        new("--rngseed", GlkunixArg.glkunix_arg_ValueFollows, "Fix initial RNG if nonzero."),
        new("", GlkunixArg.glkunix_arg_ValueFollows, "filename: The game file to load."),
    ];

    /// <inheritdoc/>
    public IReadOnlyList<GlkunixArgument> Arguments => GlkunixArguments;

    /// <inheritdoc/>
    public bool StartupCode(GlkunixStartup data) => GlkunixStartupCode(data) != 0;

    /// <summary><c>glkunix_startup_code()</c>.</summary>
    internal int GlkunixStartupCode(GlkunixStartup data)
    {
        // It turns out to be more convenient if we return TRUE from here, even when an
        // error occurs, and display an error in glk_main().
        int ix;
        string? filename = null;
        var buf = new byte[12];
        uint res;

        // Parse out the arguments. They've already been checked for validity, and the
        // library-specific ones stripped out. As usual for Unix, the zeroth argument is the
        // executable name.
        for (ix = 1; ix < data.Argc; ix++)
        {
            if (data.Argv[ix] == "--undo")
            {
                ix++;
                if (ix < data.Argc)
                {
                    int val = (int)Strtol10(data.Argv[ix], out bool trailing);
                    if (trailing)
                    {
                        InitErr = GlulxeCStr.FromStr("--undo must be a number.");
                        return 1;
                    }
                    MaxUndoLevel = val;
                }
                continue;
            }

            if (data.Argv[ix] == "--rngseed")
            {
                ix++;
                if (ix < data.Argc)
                {
                    int val = (int)Strtol10(data.Argv[ix], out bool trailing);
                    if (trailing)
                    {
                        InitErr = GlulxeCStr.FromStr("--rngseed must be a number.");
                        return 1;
                    }
                    InitRngSeed = (uint)val;
                }
                continue;
            }

            if (filename is not null)
            {
                InitErr = GlulxeCStr.FromStr("You must supply exactly one game file.");
                return 1;
            }
            filename = data.Argv[ix];
        }

        if (filename is null)
        {
            InitErr = GlulxeCStr.FromStr("You must supply the name of a game file.");
            return 1;
        }

        // The C passes the argv bytes; on the reference platform those are the UTF-8 bytes
        // of the name.
        Ptr<byte> cfilename = Utf8CString(filename);
        Gamefile = Glk.GlkunixStreamOpenPathname(cfilename, 0, 1);
        if (Gamefile is null)
        {
            InitErr = GlulxeCStr.FromStr("The game file could not be opened.");
            InitErr2 = cfilename;
            return 1;
        }

        // Now we have to check to see if it's a Blorb file.

        Glk.StreamSetPosition(Gamefile, 0, GlkConst.seekmode_Start);
        res = Glk.GetBufferStream(Gamefile, new Ptr<byte>(buf), 12);
        if (res == 0)
        {
            InitErr = GlulxeCStr.FromStr("The data in this stand-alone game is too short to read.");
            return 1;
        }

        if (buf[0] == 'G' && buf[1] == 'l' && buf[2] == 'u' && buf[3] == 'l')
        {
            // Load game directly from file.
            LocateGamefile(0);

            return 1;
        }
        else if (buf[0] == 'F' && buf[1] == 'O' && buf[2] == 'R' && buf[3] == 'M'
            && buf[8] == 'I' && buf[9] == 'F' && buf[10] == 'R' && buf[11] == 'S')
        {
            // Load game from a chunk in the Blorb file.
            LocateGamefile(1);

            return 1;
        }
        else
        {
            InitErr = GlulxeCStr.FromStr("This is neither a Glulx game file nor a Blorb file "
                + "which contains one.");
            return 1;
        }
    }

    /// <summary>A string's UTF-8 bytes as a NUL-terminated C string.</summary>
    private static Ptr<byte> Utf8CString(string s)
    {
        int len = Encoding.UTF8.GetByteCount(s);
        var bytes = new byte[len + 1];
        Encoding.UTF8.GetBytes(s, 0, s.Length, bytes, 0);
        return new Ptr<byte>(bytes);
    }

    /// <summary>
    /// <c>strtol(s, &amp;endptr, 10)</c> as glibc does it on the reference platform (64-bit
    /// long): skip leading white space, take an optional sign and decimal digits, and clamp
    /// on overflow. <paramref name="trailing"/> is C's <c>*endptr != 0</c>; when there are
    /// no digits, endptr is the start of the string.
    /// </summary>
    private static long Strtol10(string s, out bool trailing)
    {
        int i = 0;
        while (i < s.Length && (s[i] == ' ' || (s[i] >= '\t' && s[i] <= '\r')))
            i++;
        bool negative = false;
        if (i < s.Length && (s[i] == '+' || s[i] == '-'))
        {
            negative = s[i] == '-';
            i++;
        }
        int digitsStart = i;
        ulong acc = 0;
        bool overflow = false;
        // The magnitude limit: LONG_MAX, or -LONG_MIN for a negative number.
        ulong limit = negative ? 0x8000000000000000UL : 0x7FFFFFFFFFFFFFFFUL;
        while (i < s.Length && s[i] >= '0' && s[i] <= '9')
        {
            ulong digit = (ulong)(s[i] - '0');
            if (!overflow)
            {
                if (acc > (limit - digit) / 10)
                    overflow = true;
                else
                    acc = acc * 10 + digit;
            }
            i++;
        }
        if (i == digitsStart)
        {
            // No conversion: endptr is the original string.
            trailing = s.Length != 0;
            return 0;
        }
        trailing = i < s.Length;
        if (overflow)
            return negative ? long.MinValue : long.MaxValue;
        return negative ? (long)(0UL - acc) : (long)acc;
    }
}
