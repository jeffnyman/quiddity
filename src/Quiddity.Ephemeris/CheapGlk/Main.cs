// Ported from CheapGlk 1.0.6: main.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk
{
    /// <summary><c>dataresource_t</c>.</summary>
    private sealed class DataResource
    {
        public int Num;
        public int Isbinary;
        public string Pathname = "";
        public int Len;
        public byte[]? Ptr;
    }

    private readonly List<DataResource> Dataresources = [];

    private int Inittime;

    /// <summary>
    /// main.c's <c>main(argc, argv)</c>: parses the command line, starts the program, runs
    /// it, and returns the process's exit code. <paramref name="args"/>[0] is the program
    /// name, as <c>argv[0]</c>. <c>glk_exit</c> (C's <c>exit(0)</c>) ends the run.
    /// Everything written to stdout is flushed when the run ends.
    /// </summary>
    public int Run(string[] args, IGlkUnixProgram program)
    {
        try
        {
            return Main(args, program);
        }
        catch (GlkExitException e)
        {
            return e.Code;
        }
        finally
        {
            Stdout.Flush();
        }
    }

    private int Main(string[] argv, IGlkUnixProgram program)
    {
        int argc = argv.Length;
        int ix, jx, val;
        int display_version = 1;

        int errflag = 0;
        var startdata = new GlkunixStartup();
        var glkunix_arguments = program.Arguments;

        // (The C tests here that glui32 is a 32-bit unsigned type; uint is.)

        // Now some argument-parsing. This is probably going to hurt.
        startdata.Argc = 0;
        var sargv = new string[argc];

        // Copy in the program name.
        sargv[startdata.Argc] = argv[0];
        startdata.Argc++;

        for (ix = 1; ix < argc && errflag == 0; ix++)
        {
            int inarglist = 0;
            string cx;

            for (int af = 0; af < glkunix_arguments.Count && errflag == 0; af++)
            {
                var argform = glkunix_arguments[af];

                if (Ch(argform.Name, 0) == '\0')
                {
                    if (Ch(argv[ix], 0) != '-')
                    {
                        sargv[startdata.Argc] = argv[ix];
                        startdata.Argc++;
                        inarglist = 1;
                    }
                }
                else if (argform.ArgType == GlkunixArg.glkunix_arg_NumberValue
                    && argv[ix].StartsWith(argform.Name, StringComparison.Ordinal)
                    && (Atoi(cx = argv[ix][argform.Name.Length..]) != 0 || Ch(cx, 0) == '0'))
                {
                    sargv[startdata.Argc] = argv[ix];
                    startdata.Argc++;
                    inarglist = 1;
                }
                else if (argv[ix] == argform.Name)
                {
                    int numeat = 0;

                    if (argform.ArgType == GlkunixArg.glkunix_arg_ValueFollows)
                    {
                        if (ix + 1 >= argc)
                        {
                            Printf(argv[0] + ": " + argform.Name + " must be followed by a value\n\n");
                            errflag = 1;
                            break;
                        }
                        numeat = 2;
                    }
                    else if (argform.ArgType == GlkunixArg.glkunix_arg_NoValue)
                    {
                        numeat = 1;
                    }
                    else if (argform.ArgType == GlkunixArg.glkunix_arg_ValueCanFollow)
                    {
                        if (ix + 1 < argc && Ch(argv[ix + 1], 0) != '-')
                            numeat = 2;
                        else
                            numeat = 1;
                    }
                    else if (argform.ArgType == GlkunixArg.glkunix_arg_NumberValue)
                    {
                        if (ix + 1 >= argc
                            || (Atoi(argv[ix + 1]) == 0 && Ch(argv[ix + 1], 0) != '0'))
                        {
                            Printf(argv[0] + ": " + argform.Name + " must be followed by a number\n\n");
                            errflag = 1;
                            break;
                        }
                        numeat = 2;
                    }
                    else
                    {
                        errflag = 1;
                        break;
                    }

                    for (jx = 0; jx < numeat; jx++)
                    {
                        sargv[startdata.Argc] = argv[ix];
                        startdata.Argc++;
                        if (jx + 1 < numeat)
                            ix++;
                    }
                    inarglist = 1;
                    break;
                }
            }
            if (inarglist != 0 || errflag != 0)
                continue;

            if (Ch(argv[ix], 0) == '-')
            {
                var opt = argv[ix][1..];
                if (opt == "dataresource" || opt == "dataresourcebin" || opt == "dataresourcetext")
                {
                    int isbinary = opt != "dataresourcetext" ? 1 : 0;
                    ix++;
                    if (ix >= argc)
                    {
                        Printf(argv[0] + ": -dataresource option requires NUM:PATHNAME\n\n");
                        errflag = 1;
                        continue;
                    }
                    int sep = argv[ix].IndexOf(':', StringComparison.Ordinal);
                    if (sep < 0 || sep == 0 || sep + 1 >= argv[ix].Length)
                    {
                        Printf(argv[0] + ": -dataresource option requires NUM:PATHNAME\n\n");
                        errflag = 1;
                        continue;
                    }
                    val = Atoi(argv[ix][..sep]);
                    Dataresources.Add(new DataResource
                    {
                        Num = val,
                        Isbinary = isbinary,
                        Pathname = argv[ix][(sep + 1)..],
                        Ptr = null,
                        Len = 0,
                    });
                    continue;
                }
                switch (Ch(argv[ix], 1))
                {
                    case 'w':
                        val = 0;
                        if (Ch(argv[ix], 2) != '\0')
                            val = Atoi(argv[ix][2..]);
                        else
                        {
                            ix++;
                            if (ix < argc)
                                val = Atoi(argv[ix]);
                        }
                        if (val < 8)
                            errflag = 1;
                        else
                            GliScreenwidth = val;
                        break;
                    case 'h':
                        val = 0;
                        if (Ch(argv[ix], 2) != '\0')
                            val = Atoi(argv[ix][2..]);
                        else
                        {
                            ix++;
                            if (ix < argc)
                                val = Atoi(argv[ix]);
                        }
                        if (val < 2)
                            errflag = 1;
                        else
                            GliScreenheight = val;
                        break;
                    case 'u':
                        if (Ch(argv[ix], 2) != '\0')
                        {
                            if (Ch(argv[ix], 2) == 'i')
                                GliUtf8input = 1;
                            else if (Ch(argv[ix], 2) == 'o')
                                GliUtf8output = 1;
                            else
                                errflag = 1;
                        }
                        else
                        {
                            GliUtf8output = 1;
                            GliUtf8input = 1;
                        }
                        break;
                    case 'q':
                        display_version = 0;
                        break;
                    case 'D':
                        GliDebugger = 1;
                        break;
                    default:
                        Printf(argv[0] + ": unknown option: " + argv[ix] + "\n\n");
                        errflag = 1;
                        break;
                }
            }
        }

        if (errflag != 0)
        {
            var debugoption = " -D";
            Printf("usage: " + argv[0] + " -w WIDTH -h HEIGHT -u[i|o] -q" + debugoption + "\n");
            if (glkunix_arguments.Count > 0)
            {
                Printf("game options:\n");
                foreach (var argform in glkunix_arguments)
                {
                    if (argform.Name.Length == 0)
                        Printf("  " + argform.Desc + "\n");
                    else if (argform.ArgType == GlkunixArg.glkunix_arg_ValueFollows)
                        Printf("  " + argform.Name + " val: " + argform.Desc + "\n");
                    else if (argform.ArgType == GlkunixArg.glkunix_arg_NumberValue)
                        Printf("  " + argform.Name + " val: " + argform.Desc + "\n");
                    else if (argform.ArgType == GlkunixArg.glkunix_arg_ValueCanFollow)
                        Printf("  " + argform.Name + " [val]: " + argform.Desc + "\n");
                    else
                        Printf("  " + argform.Name + ": " + argform.Desc + "\n");
                }
            }
            Printf("library options:\n");
            Printf("  -w NUM, -h NUM: pretend to be running in a terminal window of this size (default 80x24)\n");
            Printf("  -u: assume input and output are UTF-8 encoded (default: Latin-1)\n");
            Printf("  -ui, -uo: set UTF-8 mode for input and output separately\n");
            Printf("  -dataresource NUM:PATHNAME, -dataresourcebin NUM:PATHNAME, -dataresourcetext NUM:PATHNAME: tell where the data resource file with the given number can be read (default: search blorb if available)\n");
            Printf("     (file is considered binary by default, or text if -dataresourcetext is used)\n");
            Printf("  -q: don't display the \"Welcome to the Cheap Glk Implementation\" header line\n");
            Printf("  -D: turn on debug console\n");
            Printf("  -help: display this list\n");
            return 1;
        }

        startdata.Argv = sargv[..startdata.Argc];

        // Initialize things.
        GliInitializeMisc();

        Inittime = 1;
        if (!program.StartupCode(startdata))
        {
            Exit();
        }
        Inittime = 0;

        if (display_version != 0)
        {
            var debugoption = "";
            if (GliDebugger != 0)
                debugoption = " Debug support is on.";
            Printf("Welcome to the Cheap Glk Implementation, library version " + LIBRARY_VERSION + "." + debugoption + "\n\n");
        }

        if (GliDebugger != 0)
            GidebugAnnounceCycle(gidebug_cycle_Start);

        program.GlkMain();
        Exit();

        return 0;
    }

    /// <summary>The character at <paramref name="i"/> of a C string, or its terminating zero.</summary>
    private static char Ch(string s, int i) => i < s.Length ? s[i] : '\0';

    /// <summary>
    /// C's <c>atoi</c> as glibc does it: <c>(int)strtol(s, NULL, 10)</c>, which skips
    /// leading white space, takes a sign, and clamps to the range of a 64-bit long.
    /// </summary>
    internal static int Atoi(string s)
    {
        int i = 0;
        while (i < s.Length && (s[i] == ' ' || (s[i] >= '\t' && s[i] <= '\r'))) i++;
        bool neg = false;
        if (i < s.Length && (s[i] == '+' || s[i] == '-'))
        {
            neg = s[i] == '-';
            i++;
        }
        ulong acc = 0;
        bool overflow = false;
        for (; i < s.Length && s[i] >= '0' && s[i] <= '9'; i++)
        {
            ulong d = (ulong)(s[i] - '0');
            if (acc > (ulong.MaxValue - d) / 10) overflow = true;
            else acc = acc * 10 + d;
        }
        long result;
        if (!neg)
            result = overflow || acc > long.MaxValue ? long.MaxValue : (long)acc;
        else
            result = overflow || acc > (ulong)long.MaxValue + 1 ? long.MinValue : unchecked(-(long)acc);
        return unchecked((int)result);
    }

    /// <summary>
    /// Get the data for data chunk num (as specified in command-line arguments, if any).
    /// The data is read from the given pathname and stashed in memory.
    /// </summary>
    internal int GliGetDataresourceInfo(int num, out Ptr<byte> ptr, out uint len, out int isbinary)
    {
        ptr = default;
        len = 0;
        isbinary = 0;
        // The dataresources array isn't sorted (or even checked for duplicates), so we
        // search it linearly. There probably aren't a lot of entries.
        for (int ix = 0; ix < Dataresources.Count; ix++)
        {
            var dr = Dataresources[ix];
            if (dr.Num == num)
            {
                isbinary = dr.Isbinary;
                ptr = default;
                len = 0;
                if (dr.Ptr != null)
                {
                    // Already loaded.
                }
                else
                {
                    var fl = CFile.Open(WorkingDirectory, dr.Pathname, "rb");
                    if (fl == null)
                    {
                        GliStrictWarning("stream_open_resource: unable to read given pathname.");
                        return 0;
                    }
                    fl.Seek(0, 2);
                    dr.Len = unchecked((int)fl.Tell());
                    dr.Ptr = new byte[dr.Len + 1];
                    fl.Seek(0, 0);
                    int got = fl.Read(dr.Ptr.AsSpan(0, dr.Len));
                    fl.Close();
                    if (got != dr.Len)
                    {
                        GliStrictWarning("stream_open_resource: unable to read all resource data.");
                        return 0;
                    }
                }
                ptr = new Ptr<byte>(dr.Ptr);
                len = (uint)dr.Len;
                return 1;
            }
        }

        return 0;
    }

    /// <summary>
    /// <c>glkunix_stream_open_pathname_gen</c>: opens a file for reading or writing. (You
    /// cannot open a file for appending using this call.) This should be used only by
    /// the program's startup code.
    /// </summary>
    public override GlkStream? GlkunixStreamOpenPathnameGen(Ptr<byte> pathname, uint writemode, uint textmode, uint rock)
    {
        if (Inittime == 0)
            return null;
        return GliStreamOpenPathname(pathname, writemode != 0 ? 1 : 0, textmode != 0 ? 1 : 0, rock);
    }

    /// <summary>
    /// <c>glkunix_stream_open_pathname</c>: opens a file for reading. This should be used
    /// only by the program's startup code.
    /// </summary>
    public override GlkStream? GlkunixStreamOpenPathname(Ptr<byte> pathname, uint textmode, uint rock)
    {
        if (Inittime == 0)
            return null;
        return GliStreamOpenPathname(pathname, 0, textmode != 0 ? 1 : 0, rock);
    }
}
#pragma warning restore CA1707
