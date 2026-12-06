// Ported from CheapGlk 1.0.6: cgfref.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

// This file implements filerefs as they work in a stdio system: a fileref contains a
// pathname, a text/binary flag, and a file type.
//
// File names are kept as the C keeps them, as C strings (byte arrays, without the
// terminating zero). They become .NET paths only when a file is opened, tested, or
// deleted: as UTF-8, as Linux file names usually are, taken relative to
// WorkingDirectory (the C process's current directory).

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk
{
    /// <summary>Linked list of all filerefs.</summary>
    private CgFileRef? GliFilereflist;

    private const int BUFLEN = 256;

    /// <summary>CheapGlk's <c>workingdir</c>: the directory of the game file, set by glkunix_set_base_file.</summary>
    private byte[] Workingdir = "."u8.ToArray();

    internal CgFileRef? GliNewFileref(byte[] filename, uint usage, uint rock)
    {
        var fref = new CgFileRef();

        fref.Magicnum = MAGIC_FILEREF_NUM;
        fref.Rock = rock;

        fref.Filename = (byte[])filename.Clone();

        fref.Textmode = (usage & GlkConst.fileusage_TextMode) != 0 ? 1 : 0;
        fref.Filetype = (int)(usage & GlkConst.fileusage_TypeMask);

        fref.Prev = null;
        fref.Next = GliFilereflist;
        GliFilereflist = fref;
        if (fref.Next != null)
            fref.Next.Prev = fref;

        if (GliRegisterObj != null)
            fref.DispRock = GliRegisterObj(fref, GiDispatch.gidisp_Class_Fileref);
        else
            fref.DispRock.Ptr = null;

        return fref;
    }

    internal void GliDeleteFileref(CgFileRef fref)
    {
        CgFileRef? prev, next;

        if (GliUnregisterObj != null)
        {
            GliUnregisterObj(fref, GiDispatch.gidisp_Class_Fileref, fref.DispRock);
            fref.DispRock.Ptr = null;
        }

        fref.Magicnum = 0;

        fref.Filename = null;

        prev = fref.Prev;
        next = fref.Next;
        fref.Prev = null;
        fref.Next = null;

        if (prev != null)
            prev.Next = next;
        else
            GliFilereflist = next;
        if (next != null)
            next.Prev = prev;
    }

    public override void FilerefDestroy(GlkFileRef? fref)
    {
        if (fref == null)
        {
            GliStrictWarning("fileref_destroy: invalid ref");
            return;
        }
        GliDeleteFileref((CgFileRef)fref);
    }

    private static string GliSuffixForUsage(uint usage)
    {
        switch (usage & GlkConst.fileusage_TypeMask)
        {
            case GlkConst.fileusage_Data:
                return ".glkdata";
            case GlkConst.fileusage_SavedGame:
                return ".glksave";
            case GlkConst.fileusage_Transcript:
            case GlkConst.fileusage_InputRecord:
                return ".txt";
            default:
                return "";
        }
    }

    public override GlkFileRef? FilerefCreateTemp(uint usage, uint rock)
    {
        CgFileRef? fref;

        // The C uses mkstemp("/tmp/glktempfref-XXXXXX"), which creates the file. Here the
        // file is created in the system's temporary directory, under the same kind of name.
        var filename = MakeTempFile();

        fref = GliNewFileref(Encoding.UTF8.GetBytes(filename), usage, rock);
        if (fref == null)
        {
            GliStrictWarning("fileref_create_temp: unable to create fileref.");
            return null;
        }

        return fref;
    }

    /// <summary>C's <c>mkstemp</c> on <c>glktempfref-XXXXXX</c>: creates an empty file with a new name, and returns its path.</summary>
    private static string MakeTempFile()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var dir = Path.GetTempPath().Replace('\\', '/').TrimEnd('/');
        for (int attempt = 0; ; attempt++)
        {
            var sb = new StringBuilder(dir + "/glktempfref-");
            for (int i = 0; i < 6; i++)
                sb.Append(letters[Random.Shared.Next(letters.Length)]);
            var name = sb.ToString();
            try
            {
                using (new FileStream(name, FileMode.CreateNew, FileAccess.ReadWrite))
                {
                }
                return name;
            }
            catch (IOException) when (attempt < 100)
            {
            }
        }
    }

    public override GlkFileRef? FilerefCreateFromFileref(uint usage, GlkFileRef? oldfref, uint rock)
    {
        CgFileRef? fref;

        if (oldfref == null)
        {
            GliStrictWarning("fileref_create_from_fileref: invalid ref");
            return null;
        }

        fref = GliNewFileref(((CgFileRef)oldfref).Filename!, usage, rock);
        if (fref == null)
        {
            GliStrictWarning("fileref_create_from_fileref: unable to create fileref.");
            return null;
        }

        return fref;
    }

    public override GlkFileRef? FilerefCreateByName(uint usage, Ptr<byte> name, uint rock)
    {
        CgFileRef? fref;
        var buf = new List<byte>();
        int len;
        Ptr<byte> cx;
        string suffix;

        // The new spec recommendations: delete all characters in the string "/\<>:|?*"
        // (including quotes). Truncate at the first period. Change to "null" if there's
        // nothing left. Then append an appropriate suffix: ".glkdata", ".glksave", ".txt".

        for (cx = name, len = 0; cx.Value != 0 && cx.Value != '.' && len < BUFLEN - 1; cx++)
        {
            switch (cx.Value)
            {
                case (byte)'"':
                case (byte)'\\':
                case (byte)'/':
                case (byte)'>':
                case (byte)'<':
                case (byte)':':
                case (byte)'|':
                case (byte)'?':
                case (byte)'*':
                    break;
                default:
                    buf.Add(cx.Value);
                    len++;
                    break;
            }
        }

        if (len == 0)
        {
            buf.AddRange("null"u8);
            len = buf.Count;
        }

        suffix = GliSuffixForUsage(usage);
        // sprintf(buf2, "%s/%s%s", workingdir, buf, suffix)
        var buf2 = new List<byte>(Workingdir);
        buf2.Add((byte)'/');
        buf2.AddRange(buf);
        buf2.AddRange(Encoding.ASCII.GetBytes(suffix));

        fref = GliNewFileref(buf2.ToArray(), usage, rock);
        if (fref == null)
        {
            GliStrictWarning("fileref_create_by_name: unable to create fileref.");
            return null;
        }

        return fref;
    }

    public override GlkFileRef? FilerefCreateByPrompt(uint usage, uint fmode, uint rock)
    {
        CgFileRef? fref;
        // char buf[BUFLEN]: uninitialized on the C stack. It is zeroed here; see below.
        var buf = new byte[BUFLEN];
        int val;
        bool gotdot;
        string prompt, prompt2;

        switch (usage & GlkConst.fileusage_TypeMask)
        {
            case GlkConst.fileusage_SavedGame:
                prompt = "Enter saved game";
                break;
            case GlkConst.fileusage_Transcript:
                prompt = "Enter transcript file";
                break;
            case GlkConst.fileusage_InputRecord:
                prompt = "Enter command record file";
                break;
            case GlkConst.fileusage_Data:
            default:
                prompt = "Enter data file";
                break;
        }

        if (fmode == GlkConst.filemode_Read)
            prompt2 = "to load";
        else
            prompt2 = "to store";

        Printf(prompt + " " + prompt2 + ": ");

        if (!Stdin.Fgets(new Ptr<byte>(buf), BUFLEN - 1))
        {
            Printf("\n<end of input>\n");
            Exit();
        }

        // Trim whitespace from end and beginning.

        val = Strlen(new Ptr<byte>(buf));
        while (val != 0
            && (buf[val - 1] == '\n'
                || buf[val - 1] == '\r'
                || buf[val - 1] == ' '))
            val--;
        buf[val] = 0;

        int cx;
        for (cx = 0; buf[cx] == ' '; cx++)
        {
        }

        val = Strlen(new Ptr<byte>(buf, cx));
        if (val == 0)
        {
            // The player just hit return. It would be nice to provide a default value, but
            // this implementation is too cheap.
            return null;
        }

        var cxBytes = buf.AsSpan(cx, val).ToArray();
        var newbuf = new List<byte>();
        if (buf[cx] == '/')
        {
            newbuf.AddRange(cxBytes);
        }
        else
        {
            // sprintf(newbuf, "%s/%s", workingdir, cx)
            newbuf.AddRange(Workingdir);
            newbuf.Add((byte)'/');
            newbuf.AddRange(cxBytes);
        }

        // If there is no dot-suffix, add a standard one.
        // (The C scans buf, not newbuf, back from newbuf's length: a bug kept here. Where
        // that reads past what fgets wrote, the C reads uninitialized stack, or beyond
        // buf; this port reads zeros there.)
        val = newbuf.Count;
        gotdot = false;
        while (val != 0 && BufAt(buf, val - 1) != '/')
        {
            if (BufAt(buf, val - 1) == '.')
            {
                gotdot = true;
                break;
            }
            val--;
        }
        if (!gotdot)
        {
            var suffix = GliSuffixForUsage(usage);
            newbuf.AddRange(Encoding.ASCII.GetBytes(suffix));
        }

        var newname = newbuf.ToArray();

        if (fmode == GlkConst.filemode_Read)
        {
            // According to recent spec discussion, we must silently return NULL if no such
            // file exists.
            if (!Access(newname))
                return null;
        }

        fref = GliNewFileref(newname, usage, rock);
        if (fref == null)
        {
            GliStrictWarning("fileref_create_by_prompt: unable to create fileref.");
            return null;
        }

        return fref;
    }

    private static byte BufAt(byte[] buf, int i) => i < buf.Length ? buf[i] : (byte)0;

    public override GlkFileRef? FilerefIterate(GlkFileRef? gfref, Ptr<uint> rock)
    {
        var fref = (CgFileRef?)gfref;
        if (fref == null)
            fref = GliFilereflist;
        else
            fref = fref.Next;

        if (fref != null)
        {
            if (!rock.IsNull)
                rock.Value = fref.Rock;
            return fref;
        }

        if (!rock.IsNull)
            rock.Value = 0;
        return null;
    }

    public override uint FilerefGetRock(GlkFileRef? fref)
    {
        if (fref == null)
        {
            GliStrictWarning("fileref_get_rock: invalid ref.");
            return 0;
        }

        return ((CgFileRef)fref).Rock;
    }

    public override uint FilerefDoesFileExist(GlkFileRef? fref)
    {
        if (fref == null)
        {
            GliStrictWarning("fileref_does_file_exist: invalid ref");
            return 0;
        }

        // This is sort of Unix-specific, but probably any stdio library will implement at
        // least this much of stat(). S_ISREG: a regular file.
        var path = HostPath(((CgFileRef)fref).Filename!);
        if (path == null)
            return 0;
        try
        {
            return File.Exists(path) ? 1u : 0u;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    public override void FilerefDeleteFile(GlkFileRef? fref)
    {
        if (fref == null)
        {
            GliStrictWarning("fileref_delete_file: invalid ref");
            return;
        }

        // unlink(): which removes a file, not a directory, and fails silently here.
        var path = HostPath(((CgFileRef)fref).Filename!);
        if (path == null)
            return;
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    /// <summary>
    /// <c>glkunix_set_base_file</c>: sets the working directory for file names to the
    /// directory of <paramref name="filename"/>. This should only be called from startup code.
    /// </summary>
    public override void GlkunixSetBaseFile(Ptr<byte> filename)
    {
        int ix;

        for (ix = Strlen(filename) - 1; ix >= 0; ix--)
            if (filename[ix] == '/')
                break;

        if (ix >= 0)
        {
            // There is a slash.
            // (The C's strncpy into a 256-byte buffer would overflow for a longer
            // directory; here the directory is kept whole.)
            Workingdir = filename.AsSpan(ix).ToArray();
            ix++;
        }
        else
        {
            // No slash, just a filename.
            ix = 0;
        }
    }

    // The C library calls that take file names.

    /// <summary>A C string's bytes, without its terminating zero.</summary>
    internal static byte[] CBytes(Ptr<byte> s) => s.AsSpan(Strlen(s)).ToArray();

    /// <summary>A file name (C bytes) as a .NET path relative to <see cref="WorkingDirectory"/>, or null if it is empty.</summary>
    private string? HostPath(byte[] name)
    {
        if (name.Length == 0)
            return null;
        var s = Encoding.UTF8.GetString(name);
        try
        {
            return Path.IsPathRooted(s) ? s : Path.Combine(WorkingDirectory, s);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    /// <summary>C's <c>fopen</c>, on a file name given as C bytes.</summary>
    private CFile? FopenName(byte[] name, string mode) =>
        name.Length == 0 ? null : CFile.Open(WorkingDirectory, Encoding.UTF8.GetString(name), mode);

    /// <summary>C's <c>access(name, R_OK) == 0</c>.</summary>
    private bool Access(byte[] name)
    {
        var path = HostPath(name);
        if (path == null)
            return false;
        return File.Exists(path) || Directory.Exists(path);
    }
}
#pragma warning restore CA1707
