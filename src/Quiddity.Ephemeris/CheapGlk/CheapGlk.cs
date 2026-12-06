// Ported from CheapGlk 1.0.6: cheapglk.h (its globals and types).
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

/// <summary>
/// CheapGlk, the simplest Glk library: one text buffer window, written to standard output
/// as plain text, with input read from standard input a line at a time. Upstream's tests
/// play Glulx stories with Glulxe linked against it, so the transcripts they compare with
/// are its output.
/// </summary>
/// <remarks>
/// The C library is a whole process: it writes to stdout, reads stdin, and opens files
/// relative to the current directory. Here those are the streams given to the
/// constructor and <see cref="WorkingDirectory"/>; <see cref="Run"/> is C's <c>main</c>.
/// </remarks>
#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk : Glk.Glk
{
    internal const string LIBRARY_VERSION = "1.0.6";

    internal const uint MAGIC_WINDOW_NUM = 9876;
    internal const uint MAGIC_STREAM_NUM = 8769;
    internal const uint MAGIC_FILEREF_NUM = 7698;

    internal const int strtype_File = 1;
    internal const int strtype_Window = 2;
    internal const int strtype_Memory = 3;
    internal const int strtype_Resource = 4;

    /// <summary>The process's standard output, written through one buffer.</summary>
    internal readonly CFile Stdout;

    /// <summary>The process's standard input.</summary>
    internal readonly CFile Stdin;

    /// <summary>
    /// The directory relative file names are taken from, as the C process's current
    /// directory. (Not CheapGlk's own <c>workingdir</c>, which is <see cref="Workingdir"/>.)
    /// </summary>
    public string WorkingDirectory { get; set; } = Directory.GetCurrentDirectory();

    /// <summary>
    /// The clock, for cgdate.c's <c>timespec_get</c>: the current time. Tests fix it.
    /// </summary>
    public Func<DateTimeOffset> Clock { get; set; } = () => DateTimeOffset.UtcNow;

    /// <summary>The time zone, for cgdate.c's <c>localtime_r</c> and <c>mktime</c>. Tests fix it.</summary>
    public TimeZoneInfo TimeZone { get; set; } = TimeZoneInfo.Local;

    /// <param name="stdout">Where the process's standard output goes, as bytes.</param>
    /// <param name="stdin">Where the process's standard input comes from, as bytes.</param>
    public CheapGlk(Stream stdout, Stream stdin)
    {
        Stdout = CFile.ForStdout(stdout);
        Stdin = CFile.ForStdin(stdin);
    }

    // main.c's globals, declared extern in cheapglk.h.

    /// <summary>The overall screen size, as set by command-line options.</summary>
    internal int GliScreenwidth = 80;
    internal int GliScreenheight = 24;

    /// <summary>Should we assume that the terminal expects UTF-8 encoding?</summary>
    internal int GliUtf8output;
    internal int GliUtf8input;

    /// <summary>Has the user requested debug support? (GIDEBUG_LIBRARY_SUPPORT is on.)</summary>
    internal int GliDebugger;

    /// <summary>
    /// <c>gli_strict_warning</c>: called whenever the library catches an error or illegal
    /// operation from the game program.
    /// </summary>
    internal void GliStrictWarning(string msg) => Printf("Glk library error: " + msg + "\n");

    /// <summary>C's <c>printf</c> to stdout, of text already formatted.</summary>
    internal void Printf(string s) => Stdout.Puts(s);

    /// <summary><c>gli_event_clearevent</c>.</summary>
    internal static void GliEventClearevent(GlkEvent evp)
    {
        evp.Type = GlkConst.evtype_None;
        evp.Win = null;
        evp.Val1 = 0;
        evp.Val2 = 0;
    }

    /// <summary>
    /// <c>UTF8_DECODE_INLINE</c>, for a stream reading from a byte buffer: the eofcond is
    /// <c>bufptr &gt;= bufend</c> and nextch is <c>*(bufptr++)</c>. True if a character was
    /// decoded into <paramref name="ch"/>.
    /// </summary>
    internal static bool Utf8DecodeInline(out uint ch, ref Ptr<byte> bufptr, Ptr<byte> bufend)
    {
        ch = 0;
        uint val0, val1, val2, val3;
        if (bufptr >= bufend) return false;
        val0 = bufptr.Value; bufptr++;
        if (val0 < 0x80) { ch = val0; return true; }
        if (bufptr >= bufend) return false;
        val1 = bufptr.Value; bufptr++;
        if ((val1 & 0xC0) != 0x80) return false;
        if ((val0 & 0xE0) == 0xC0) { ch = ((val0 & 0x1F) << 6) | (val1 & 0x3F); return true; }
        if (bufptr >= bufend) return false;
        val2 = bufptr.Value; bufptr++;
        if ((val2 & 0xC0) != 0x80) return false;
        if ((val0 & 0xF0) == 0xE0)
        {
            ch = (((val0 & 0xF) << 12) & 0x0000F000) | (((val1 & 0x3F) << 6) & 0x00000FC0) | ((val2 & 0x3F) & 0x0000003F);
            return true;
        }
        if ((val0 & 0xF0) != 0xF0 || bufptr >= bufend) return false;
        val3 = bufptr.Value; bufptr++;
        if ((val3 & 0xC0) != 0x80) return false;
        ch = (((val0 & 0x7) << 18) & 0x1C0000) | (((val1 & 0x3F) << 12) & 0x03F000) | (((val2 & 0x3F) << 6) & 0x000FC0) | ((val3 & 0x3F) & 0x00003F);
        return true;
    }

    /// <summary>
    /// <c>UTF8_DECODE_INLINE</c>, for a file stream: the eofcond is
    /// <c>(res=getc(file), res == -1)</c> and nextch is <c>res &amp; 0xFF</c>.
    /// </summary>
    internal static bool Utf8DecodeInline(out uint ch, CFile file)
    {
        ch = 0;
        int res;
        uint val0, val1, val2, val3;
        if ((res = file.Getc()) == -1) return false;
        val0 = (uint)(res & 0xFF);
        if (val0 < 0x80) { ch = val0; return true; }
        if ((res = file.Getc()) == -1) return false;
        val1 = (uint)(res & 0xFF);
        if ((val1 & 0xC0) != 0x80) return false;
        if ((val0 & 0xE0) == 0xC0) { ch = ((val0 & 0x1F) << 6) | (val1 & 0x3F); return true; }
        if ((res = file.Getc()) == -1) return false;
        val2 = (uint)(res & 0xFF);
        if ((val2 & 0xC0) != 0x80) return false;
        if ((val0 & 0xF0) == 0xE0)
        {
            ch = (((val0 & 0xF) << 12) & 0x0000F000) | (((val1 & 0x3F) << 6) & 0x00000FC0) | ((val2 & 0x3F) & 0x0000003F);
            return true;
        }
        if ((val0 & 0xF0) != 0xF0) return false;
        if ((res = file.Getc()) == -1) return false;
        val3 = (uint)(res & 0xFF);
        if ((val3 & 0xC0) != 0x80) return false;
        ch = (((val0 & 0x7) << 18) & 0x1C0000) | (((val1 & 0x3F) << 12) & 0x03F000) | (((val2 & 0x3F) << 6) & 0x000FC0) | ((val3 & 0x3F) & 0x00003F);
        return true;
    }

    /// <summary>The length of the C string at <paramref name="s"/>: C's <c>strlen</c>.</summary>
    internal static int Strlen(Ptr<byte> s)
    {
        var n = 0;
        while (s[n] != 0) n++;
        return n;
    }

    /// <summary>The C string at <paramref name="s"/>, its bytes taken as Latin-1 characters.</summary>
    internal static string CString(Ptr<byte> s)
    {
        var n = Strlen(s);
        return Encoding.Latin1.GetString(s.Array!, s.Offset, n);
    }
}

/// <summary><c>window_t</c> (<c>struct glk_window_struct</c>).</summary>
public sealed class CgWindow : GlkWindow
{
    internal uint Magicnum;
    internal uint Rock;

    internal CgStream? Str; // the window stream.
    internal CgStream? Echostr; // the window's echo stream, if any.

    internal int LineRequest;
    internal int LineRequestUni;
    internal int CharRequest;
    internal int CharRequestUni;

    // The C's void *linebuf is a char * or a glui32 *, as line_request_uni says: here one
    // of these two holds it, and the other is null.
    internal Ptr<byte> Linebuf;
    internal Ptr<uint> LinebufUni;
    internal uint Linebuflen;
    internal DispatchRock Inarrayrock;

    /// <summary>Whether linebuf is set (C's <c>if (win-&gt;linebuf)</c>).</summary>
    internal bool HasLinebuf => !Linebuf.IsNull || !LinebufUni.IsNull;

    /// <summary>linebuf as the boxed pointer the dispatch layer registered.</summary>
    internal object LinebufObject => !LinebufUni.IsNull ? LinebufUni : Linebuf;
}

/// <summary><c>stream_t</c> (<c>struct glk_stream_struct</c>).</summary>
public sealed class CgStream : GlkStream
{
    internal uint Magicnum;
    internal uint Rock;

    internal int Type; // file, window, or memory stream
    internal int Unicode; // one-byte or four-byte chars? Not meaningful for windows

    internal uint Readcount, Writecount;
    internal int Readable, Writable;

    // for strtype_Window
    internal CgWindow? Win;

    // for strtype_File
    internal CFile? File;
    internal uint Lastop; // 0, filemode_Write, or filemode_Read

    // for strtype_Resource
    internal int Isbinary;

    // for strtype_Memory and strtype_Resource. Separate pointers for one-byte and
    // four-byte streams.
    internal Ptr<byte> Buf;
    internal Ptr<byte> Bufptr;
    internal Ptr<byte> Bufend;
    internal Ptr<byte> Bufeof;
    internal Ptr<uint> Ubuf;
    internal Ptr<uint> Ubufptr;
    internal Ptr<uint> Ubufend;
    internal Ptr<uint> Ubufeof;
    internal uint Buflen;
    internal DispatchRock Arrayrock;

    internal CgStream? Next, Prev; // in the big linked list of streams
}

/// <summary><c>fileref_t</c> (<c>struct glk_fileref_struct</c>).</summary>
public sealed class CgFileRef : GlkFileRef
{
    internal uint Magicnum;
    internal uint Rock;

    internal byte[]? Filename; // a C string, without its terminating zero
    internal int Filetype;
    internal int Textmode;

    internal CgFileRef? Next, Prev; // in the big linked list of filerefs
}

/// <summary>
/// A sound channel. CheapGlk supports none, so none is ever created (cgschan.c); the
/// class exists so that the type is CheapGlk's own.
/// </summary>
public sealed class CgSchannel : GlkSoundChannel
{
}
#pragma warning restore CA1707
