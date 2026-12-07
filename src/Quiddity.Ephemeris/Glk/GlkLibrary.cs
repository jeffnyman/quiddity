// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkLibrary.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using System.Text;
using Quiddity.Ephemeris.Dispatch;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// A Glk library with the whole window model, for a host that shows it: pair, text buffer,
/// text grid, graphics and blank windows; styles and style hints; line and character input;
/// timers, hyperlinks and mouse input where the host can report them; pictures and sounds
/// from the story's Blorb resources; window, memory, file and resource streams; file
/// references; and the date and time.
/// </summary>
/// <remarks>
/// <para>
/// The library keeps the window tree and lays it out over the host's display; the host,
/// an <see cref="IGlkHost"/>, is told what happens and waits for the player. Files are an
/// <see cref="IGlkFileSystem"/>, rooted at a working directory unless the host gives
/// another. The clock, with its time zone, is a <see cref="TimeProvider"/>.
/// </para>
/// <para>
/// A program (such as <see cref="Glulxe.Glulxe"/>) is run with <see cref="Run"/>, which
/// calls its startup code and its main function and returns how the run ended.
/// </para>
/// <para>
/// Glk's rule for a program that breaks its rules, such as printing to a closed stream, is
/// that the library's behavior is undefined; this one tells the host through
/// <see cref="IGlkHost.Warning"/> and carries on.
/// </para>
/// </remarks>
public sealed partial class GlkLibrary : Glk
{
    private readonly IGlkHost host;
    private readonly TimeProvider clock;

    // The objects of each class, in the order they were made, which is the order the
    // iterate functions walk them in.
    private readonly List<LibraryWindow> windows = [];
    private readonly List<LibraryStream> streams = [];
    private readonly List<LibraryFileRef> filerefs = [];

    // The text printed to one window and not yet handed to the host: one run, of one style
    // and link, in a text buffer or along one row of a text grid.
    private readonly StringBuilder pendingText = new();
    private LibraryWindow? pendingWindow;
    private int pendingX, pendingY, pendingCells;
    private uint pendingStyle, pendingLink;

    private int nextWindowId = 1;
    private LibraryWindow? root;
    private LibraryStream? currentStream;
    private bool inittime;

    // CheapGlk's Unicode case and normalization tables, called rather than copied: an
    // instance writes its (never expected) warnings to nowhere.
    private readonly CheapGlk.CheapGlk unicode = new(Stream.Null, Stream.Null);

    /// <param name="host">The host that shows the windows and waits for the player.</param>
    /// <param name="files">
    /// The files, or null for files on disk in the current directory.
    /// </param>
    /// <param name="clock">
    /// The clock the timer runs on and the date and time functions read, with its time
    /// zone, or null for the system's.
    /// </param>
    public GlkLibrary(IGlkHost host, IGlkFileSystem? files = null, TimeProvider? clock = null)
    {
        ArgumentNullException.ThrowIfNull(host);
        this.host = host;
        this.clock = clock ?? TimeProvider.System;
        Files = files ?? new DiskGlkFileSystem(Directory.GetCurrentDirectory());
    }

    /// <summary>Where the files are.</summary>
    public IGlkFileSystem Files { get; }

    /// <summary>How the last <see cref="Run"/> ended.</summary>
    public GlkRunEnd End { get; private set; }

    /// <summary>
    /// The host, for any call to it: text not yet handed over goes first, so that the host
    /// hears of things in the order they happened.
    /// </summary>
    private IGlkHost Host
    {
        get
        {
            FlushOutput();
            return host;
        }
    }

    /// <summary>
    /// Runs a program: its startup code, which may open files by name, and then its main
    /// function, until it exits, the input ends, or the host stops it. Files left open are
    /// closed, so that what was written to them is kept.
    /// </summary>
    /// <param name="program">The program, such as <see cref="Glulxe.Glulxe"/>.</param>
    /// <param name="arguments">
    /// The program's command line, the first being its name, as C's <c>argv</c>: for
    /// Glulxe, <c>glulxe</c>, any of its options, and the story file's name.
    /// </param>
    public GlkRunEnd Run(IGlkUnixProgram program, params string[] arguments)
    {
        ArgumentNullException.ThrowIfNull(program);
        ArgumentNullException.ThrowIfNull(arguments);

        try
        {
            var data = new GlkunixStartup { Argc = arguments.Length, Argv = arguments };
            inittime = true;
            if (!program.StartupCode(data))
                Exit();
            inittime = false;

            program.GlkMain();
            Exit();
        }
        catch (GlkExitException)
        {
            End = GlkRunEnd.Exited;
        }
        catch (GlkStoppedException e)
        {
            End = e.End;
        }
        finally
        {
            inittime = false;
            CloseFiles();
            FlushOutput();
        }

        return End;
    }

    /// <summary>
    /// The text of a text grid window, one string per row, as the library keeps it; or null
    /// if there is no text grid window of the id.
    /// </summary>
    public IReadOnlyList<string>? GridRows(int windowId)
    {
        if (windows.Find(w => w.Id == windowId) is not TextGridWindow grid)
            return null;
        var rows = new string[grid.Rows];
        var text = new StringBuilder();
        for (var y = 0; y < grid.Rows; y++)
        {
            text.Clear();
            for (var x = 0; x < grid.Columns; x++)
                AppendCharacter(text, grid.CharacterAt(x, y));
            rows[y] = text.ToString();
        }

        return rows;
    }

    // ----- The program's lifetime -----

    /// <summary><c>glk_exit</c>: ends the run, through <see cref="Run"/>.</summary>
    public override void Exit()
    {
        FlushOutput();
        throw new GlkExitException(0);
    }

    /// <summary><c>glk_set_interrupt_handler</c>: there is no interruption to handle.</summary>
    public override void SetInterruptHandler(Action? func)
    {
    }

    /// <summary><c>glk_tick</c>: nothing to do.</summary>
    public override void Tick()
    {
    }

    // ----- Gestalt -----

    public override uint Gestalt(uint sel, uint val) => GestaltExt(sel, val, default, 0);

    /// <summary>
    /// What the library can do, by selector, as far as its host can do it too, and as far
    /// as a program can reach it through the dispatch layer.
    /// </summary>
    public override uint GestaltExt(uint sel, uint val, Ptr<uint> arr, uint arrlen)
    {
        switch (sel)
        {
            case gestalt_Version:
                // The Glk API this implements, which is version 0.7.5.
                return 0x00000705;

            case gestalt_CharOutput:
                {
                    // Printable Latin-1, the newline, and everything above Latin-1 print exactly,
                    // one glyph each; the control characters cannot be printed.
                    var printable = IsPrintable(val) || val == '\n';
                    if (!arr.IsNull && arrlen >= 1)
                        arr[0] = printable ? 1u : 0u;
                    return printable ? gestalt_CharOutput_ExactPrint : gestalt_CharOutput_CannotPrint;
                }

            case gestalt_LineInput:
                // Printable characters can be typed; nonprintable Latin-1 never can.
                return IsPrintable(val) ? 1u : 0u;

            case gestalt_CharInput:
                return IsPrintable(val) || (IsSpecialKey(val) && host.CanTypeKey(val)) ? 1u : 0u;

            case gestalt_MouseInput:
                return host.CanReportMouse(val) ? 1u : 0u;

            case gestalt_Timer:
                return host.SupportsTimers ? 1u : 0u;

            case gestalt_Graphics:
            case gestalt_GraphicsTransparency:
                return CanDrawImages ? 1u : 0u;

            case gestalt_DrawImage:
                return val is wintype_Graphics or wintype_TextBuffer && host.CanDrawImages(val) ? 1u : 0u;

            case gestalt_GraphicsCharInput:
                return host.CanDrawImages(wintype_Graphics) ? 1u : 0u;

            case gestalt_Sound:
            case gestalt_SoundVolume:
            case gestalt_SoundNotify:
            case gestalt_SoundMusic:
            case gestalt_Sound2:
                return host.CanPlaySounds ? 1u : 0u;

            case gestalt_Hyperlinks:
                // The functions all work, whatever the host can do with them: text carries
                // the link values it is given either way.
                return 1;

            case gestalt_HyperlinkInput:
                return host.CanReportHyperlinks(val) ? 1u : 0u;

            case gestalt_Unicode:
            case gestalt_UnicodeNorm:
            case gestalt_LineInputEcho:
            case gestalt_LineTerminators:
            case gestalt_ResourceStream:
                return 1;

            case gestalt_LineTerminatorKey:
                return IsSpecialKey(val) && val != keycode_Return && host.CanTypeKey(val) ? 1u : 0u;

            case gestalt_DateTime:
                // The date and time functions are here, but the dispatch layer, built as the
                // reference interpreter is, has no entries for them, so a program running
                // through it cannot call them.
                return 0;

            default:
                return 0;
        }
    }

    /// <summary>Whether a character is printable: not a control character of Latin-1, nor a special key.</summary>
    private static bool IsPrintable(uint ch) => ch is (>= 32 and < 127) or (>= 160 and < 0x110000);

    /// <summary>Whether a keycode is one of the special keys.</summary>
    private static bool IsSpecialKey(uint ch) => ch >= 0xFFFFFFFF - keycode_MAXVAL + 1;

    // ----- Characters -----

    /// <summary>
    /// Lower-cases a Latin-1 character: the ranges 41 to 5A, C0 to D6, and D8 to DE move down
    /// by 20.
    /// </summary>
    public override byte CharToLower(byte ch) =>
        ch is >= 0x41 and <= 0x5A or >= 0xC0 and <= 0xD6 or >= 0xD8 and <= 0xDE ? (byte)(ch + 0x20) : ch;

    /// <summary>
    /// Upper-cases a Latin-1 character: the ranges 61 to 7A, E0 to F6, and F8 to FE move up
    /// by 20.
    /// </summary>
    public override byte CharToUpper(byte ch) =>
        ch is >= 0x61 and <= 0x7A or >= 0xE0 and <= 0xF6 or >= 0xF8 and <= 0xFE ? (byte)(ch - 0x20) : ch;

    public override uint BufferToLowerCaseUni(Ptr<uint> buf, uint len, uint numchars) =>
        unicode.BufferToLowerCaseUni(buf, len, numchars);

    public override uint BufferToUpperCaseUni(Ptr<uint> buf, uint len, uint numchars) =>
        unicode.BufferToUpperCaseUni(buf, len, numchars);

    public override uint BufferToTitleCaseUni(Ptr<uint> buf, uint len, uint numchars, uint lowerrest) =>
        unicode.BufferToTitleCaseUni(buf, len, numchars, lowerrest);

    public override uint BufferCanonDecomposeUni(Ptr<uint> buf, uint len, uint numchars) =>
        unicode.BufferCanonDecomposeUni(buf, len, numchars);

    public override uint BufferCanonNormalizeUni(Ptr<uint> buf, uint len, uint numchars) =>
        unicode.BufferCanonNormalizeUni(buf, len, numchars);

    /// <summary>A character as UTF-16, or a question mark for a value that is not a character.</summary>
    internal static void AppendCharacter(StringBuilder text, uint ch)
    {
        if (ch <= 0x10FFFF && ch is < 0xD800 or > 0xDFFF)
        {
            if (ch < 0x10000)
                text.Append((char)ch);
            else
                text.Append(char.ConvertFromUtf32((int)ch));
        }
        else
        {
            text.Append('?');
        }
    }

    /// <summary>A C string's bytes, up to its terminating zero, as Latin-1 characters.</summary>
    private static string Latin1String(Ptr<byte> s)
    {
        var n = 0;
        while (s[n] != 0)
            n++;
        return Encoding.Latin1.GetString(s.Array!, s.Offset, n);
    }

    // ----- The dispatch layer's registry -----

    private void Register(GlkObject obj, uint objclass) =>
        obj.DispRock = GliRegisterObj is null ? default : GliRegisterObj(obj, objclass);

    private void Unregister(GlkObject obj, uint objclass)
    {
        GliUnregisterObj?.Invoke(obj, objclass, obj.DispRock);
        obj.DispRock = default;
    }

    /// <summary>
    /// The first object of a class, or the one after <paramref name="previous"/>, writing its
    /// rock; null when there are no more.
    /// </summary>
    private T? Iterate<T>(List<T> list, T? previous, Ptr<uint> rockptr, Func<T, uint> rock, string function)
        where T : GlkObject
    {
        T? next = null;
        if (previous is null)
        {
            if (list.Count > 0)
                next = list[0];
        }
        else
        {
            var index = list.IndexOf(previous);
            if (index < 0)
                Warn(function + ": invalid id.");
            else if (index + 1 < list.Count)
                next = list[index + 1];
        }

        if (!rockptr.IsNull)
            rockptr.Value = next is null ? 0 : rock(next);
        return next;
    }

    private void Warn(string message) => Host.Warning(message);

    // ----- Blorb resources -----

    private GiblorbMap? blorbMap;
    private readonly Dictionary<uint, (byte[] Data, bool Binary)> dataResources = [];

    public override uint GiblorbSetResourceMap(GlkStream? file)
    {
        var err = GiBlorb.GiblorbCreateMap(this, file, out blorbMap);
        if (err != GiBlorb.giblorb_err_None)
        {
            blorbMap = null;
            return err;
        }

        return GiBlorb.giblorb_err_None;
    }

    public override GiblorbMap? GiblorbGetResourceMap() => blorbMap;

    /// <summary>
    /// Gives the data resource of a number from outside the story file, as an interpreter's
    /// command line can: it is read in place of any resource of the number in the story's
    /// Blorb file.
    /// </summary>
    /// <param name="number">The resource number.</param>
    /// <param name="data">Its contents.</param>
    /// <param name="binary">Whether it is binary rather than text.</param>
    public void AddDataResource(uint number, byte[] data, bool binary)
    {
        ArgumentNullException.ThrowIfNull(data);
        dataResources[number] = (data, binary);
    }

    /// <summary>A resource of the Blorb file, of a usage (such as <c>Pict</c>) and number, or null.</summary>
    private GlkResource? LoadResource(uint usage, uint number)
    {
        if (blorbMap is null)
            return null;
        var res = new GiblorbResult();
        if (GiBlorb.GiblorbLoadResource(this, blorbMap, GiBlorb.giblorb_method_Memory, res, usage, number) != GiBlorb.giblorb_err_None)
            return null;
        var bytes = res.Data.Ptr.IsNull ? [] : res.Data.Ptr.AsSpan((int)res.Length).ToArray();
        GiBlorb.GiblorbUnloadChunk(blorbMap, res.Chunknum);
        return new GlkResource(number, FourCharacters(res.Chunktype), bytes);
    }

    private static string FourCharacters(uint id) =>
        string.Concat((char)((id >> 24) & 0xFF), (char)((id >> 16) & 0xFF), (char)((id >> 8) & 0xFF), (char)(id & 0xFF));

    // ----- The Unix startup interface -----

    /// <summary>
    /// <c>glkunix_set_base_file</c>: named files are in the file system's working directory,
    /// which the host chose, so this changes nothing.
    /// </summary>
    public override void GlkunixSetBaseFile(Ptr<byte> filename)
    {
    }

    public override GlkStream? GlkunixStreamOpenPathnameGen(Ptr<byte> pathname, uint writemode, uint textmode, uint rock) =>
        inittime ? OpenPathname(pathname, writemode != 0 ? filemode_Write : filemode_Read, textmode != 0, rock) : null;

    public override GlkStream? GlkunixStreamOpenPathname(Ptr<byte> pathname, uint textmode, uint rock) =>
        inittime ? OpenPathname(pathname, filemode_Read, textmode != 0, rock) : null;

    /// <summary>
    /// A file opened by the name the startup code was given (its bytes taken as UTF-8),
    /// through the file system.
    /// </summary>
    private FileRefStream? OpenPathname(Ptr<byte> pathname, uint fmode, bool text, uint rock)
    {
        var n = 0;
        while (pathname[n] != 0)
            n++;
        var name = Encoding.UTF8.GetString(pathname.Array!, pathname.Offset, n);
        if (Files.Open(name, fmode) is not { } file)
            return null;
        var str = new FileRefStream(file, name, false, text, fmode, rock);
        AddStream(str);
        return str;
    }
}
