// Ported from CheapGlk 1.0.6: cgstream.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

// This implements pretty much what any Glk implementation needs for stream stuff. Memory
// streams, file streams (using stdio functions), and window streams (which just print to
// stdout.)

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk
{
    private CgStream? GliStreamlist; // linked list of all streams
    private CgStream? GliCurrentstr; // the current output stream

    internal CgStream? GliNewStream(int type, int readable, int writable, uint rock)
    {
        var str = new CgStream();

        str.Magicnum = MAGIC_STREAM_NUM;
        str.Type = type;
        str.Rock = rock;

        str.Unicode = 0;
        str.Isbinary = 0;

        str.Win = null;
        str.File = null;
        str.Lastop = 0;
        str.Buf = default;
        str.Bufptr = default;
        str.Bufend = default;
        str.Bufeof = default;
        str.Ubuf = default;
        str.Ubufptr = default;
        str.Ubufend = default;
        str.Ubufeof = default;
        str.Buflen = 0;

        str.Readcount = 0;
        str.Writecount = 0;
        str.Readable = readable;
        str.Writable = writable;

        str.Prev = null;
        str.Next = GliStreamlist;
        GliStreamlist = str;
        if (str.Next != null)
            str.Next.Prev = str;

        if (GliRegisterObj != null)
            str.DispRock = GliRegisterObj(str, GiDispatch.gidisp_Class_Stream);
        else
            str.DispRock.Ptr = null;

        return str;
    }

    internal void GliDeleteStream(CgStream str)
    {
        CgWindow? win;
        CgStream? prev, next;

        if (str == GliCurrentstr)
            GliCurrentstr = null;

        win = GliWindowGet();
        if (win != null && win.Echostr == str)
            win.Echostr = null;

        str.Magicnum = 0;

        switch (str.Type)
        {
            case strtype_Window:
                // nothing necessary; the window is already being closed
                break;
            case strtype_Memory:
                if (GliUnregisterArr != null)
                {
                    // This could be a char array or a glui32 array.
                    var typedesc = str.Unicode != 0 ? "&+#!Iu" : "&+#!Cn";
                    object buf = str.Unicode != 0 ? str.Ubuf : str.Buf;
                    GliUnregisterArr(buf, str.Buflen, typedesc, str.Arrayrock);
                }
                break;
            case strtype_Resource:
                // nothing necessary; the array belongs to gi_blorb.c.
                break;
            case strtype_File:
                // close the FILE
                str.File!.Close();
                str.File = null;
                str.Lastop = 0;
                break;
        }

        if (GliUnregisterObj != null)
        {
            GliUnregisterObj(str, GiDispatch.gidisp_Class_Stream, str.DispRock);
            str.DispRock.Ptr = null;
        }

        prev = str.Prev;
        next = str.Next;
        str.Prev = null;
        str.Next = null;

        if (prev != null)
            prev.Next = next;
        else
            GliStreamlist = next;
        if (next != null)
            next.Prev = prev;
    }

    internal static void GliStreamFillResult(CgStream str, StreamResult? result)
    {
        if (result == null)
            return;

        result.ReadCount = str.Readcount;
        result.WriteCount = str.Writecount;
    }

    public override void StreamClose(GlkStream? gstr, StreamResult? result)
    {
        var str = (CgStream?)gstr;
        if (str == null)
        {
            GliStrictWarning("stream_close: invalid ref.");
            return;
        }

        if (str.Type == strtype_Window)
        {
            GliStrictWarning("stream_close: cannot close window stream");
            return;
        }

        GliStreamFillResult(str, result);
        GliDeleteStream(str);
    }

    public override GlkStream? StreamOpenMemory(Ptr<byte> buf, uint buflen, uint fmode, uint rock)
    {
        CgStream? str;

        if (fmode != GlkConst.filemode_Read
            && fmode != GlkConst.filemode_Write
            && fmode != GlkConst.filemode_ReadWrite)
        {
            GliStrictWarning("stream_open_memory: illegal filemode");
            return null;
        }

        str = GliNewStream(strtype_Memory,
            fmode != GlkConst.filemode_Write ? 1 : 0,
            fmode != GlkConst.filemode_Read ? 1 : 0,
            rock);
        if (str == null)
        {
            GliStrictWarning("stream_open_memory: unable to create stream.");
            return null;
        }

        if (!buf.IsNull && buflen != 0)
        {
            str.Buf = buf;
            str.Bufptr = buf;
            str.Buflen = buflen;
            str.Bufend = str.Buf + (int)str.Buflen;
            if (fmode == GlkConst.filemode_Write)
                str.Bufeof = str.Buf;
            else
                str.Bufeof = str.Bufend;
            if (GliRegisterArr != null)
                str.Arrayrock = GliRegisterArr(buf, buflen, "&+#!Cn");
        }

        return str;
    }

    public override GlkStream? StreamOpenFile(GlkFileRef? gfref, uint fmode, uint rock)
    {
        var fref = (CgFileRef?)gfref;
        CgStream? str;
        string modestr = "";
        CFile? fl;

        if (fref == null)
        {
            GliStrictWarning("stream_open_file: invalid fileref id.");
            return null;
        }

        // The spec says that Write, ReadWrite, and WriteAppend create the file if
        // necessary. However, fopen(filename, "r+") doesn't create a file. So we have to
        // pre-create it in the ReadWrite and WriteAppend cases. (We use "a" so as not to
        // truncate, and "b" because we're going to close it immediately, so it doesn't
        // matter.)

        // Another Unix quirk: in r+ mode, you're not supposed to flip from reading to
        // writing or vice versa without doing an fseek. We will track the most recent
        // operation (as lastop) -- Write, Read, or 0 if either is legal next.

        if (fmode == GlkConst.filemode_ReadWrite || fmode == GlkConst.filemode_WriteAppend)
        {
            fl = FopenName(fref.Filename!, "ab");
            if (fl == null)
            {
                GliStrictWarning("stream_open_file: unable to open file.");
                return null;
            }

            fl.Close();
        }

        switch (fmode)
        {
            case GlkConst.filemode_Write:
                modestr = "w";
                break;
            case GlkConst.filemode_Read:
                modestr = "r";
                break;
            case GlkConst.filemode_ReadWrite:
                modestr = "r+";
                break;
            case GlkConst.filemode_WriteAppend:
                // Can't use "a" here, because then fseek wouldn't work. Instead we use
                // "r+" and then fseek to the end.
                modestr = "r+";
                break;
        }

        if (fref.Textmode == 0)
            modestr += "b";

        // (With any other fmode, the C's modestr is uninitialized; fopen then fails.)
        fl = modestr.Length == 0 || modestr == "b" ? null : FopenName(fref.Filename!, modestr);
        if (fl == null)
        {
            // According to recent spec discussion, we only display an error on missing
            // files for write/append mode. In read mode, we return silently.
            if (fmode != GlkConst.filemode_Read)
                GliStrictWarning("stream_open_file: unable to open file.");
            return null;
        }

        if (fmode == GlkConst.filemode_WriteAppend)
            fl.Seek(0, 2); // ...to the end.

        str = GliNewStream(strtype_File,
            (fmode == GlkConst.filemode_Read || fmode == GlkConst.filemode_ReadWrite) ? 1 : 0,
            !(fmode == GlkConst.filemode_Read) ? 1 : 0,
            rock);
        if (str == null)
        {
            GliStrictWarning("stream_open_file: unable to create stream.");
            fl.Close();
            return null;
        }

        str.Isbinary = fref.Textmode == 0 ? 1 : 0;
        str.File = fl;
        str.Lastop = 0;

        return str;
    }

    public override GlkStream? StreamOpenMemoryUni(Ptr<uint> ubuf, uint buflen, uint fmode, uint rock)
    {
        CgStream? str;

        if (fmode != GlkConst.filemode_Read
            && fmode != GlkConst.filemode_Write
            && fmode != GlkConst.filemode_ReadWrite)
        {
            GliStrictWarning("stream_open_memory_uni: illegal filemode");
            return null;
        }

        str = GliNewStream(strtype_Memory,
            fmode != GlkConst.filemode_Write ? 1 : 0,
            fmode != GlkConst.filemode_Read ? 1 : 0,
            rock);
        if (str == null)
        {
            GliStrictWarning("stream_open_memory_uni: unable to create stream.");
            return null;
        }

        str.Unicode = 1;

        if (!ubuf.IsNull && buflen != 0)
        {
            str.Ubuf = ubuf;
            str.Ubufptr = ubuf;
            str.Buflen = buflen;
            str.Ubufend = str.Ubuf + (int)str.Buflen;
            if (fmode == GlkConst.filemode_Write)
                str.Ubufeof = ubuf;
            else
                str.Ubufeof = str.Ubufend;
            if (GliRegisterArr != null)
                str.Arrayrock = GliRegisterArr(ubuf, buflen, "&+#!Iu");
        }

        return str;
    }

    public override GlkStream? StreamOpenFileUni(GlkFileRef? fref, uint fmode, uint rock)
    {
        var str = (CgStream?)StreamOpenFile(fref, fmode, rock);
        if (str == null)
            return null;
        // Unlovely, but it works in this library
        str.Unicode = 1;
        return str;
    }

    /// <summary>
    /// The data of resource chunk <paramref name="filenum"/>, from the command line or the
    /// Blorb map, for glk_stream_open_resource and glk_stream_open_resource_uni. False
    /// (the C's <c>return 0</c>) if there is none.
    /// </summary>
    private bool GliFindResource(uint filenum, out Ptr<byte> data, out uint length, out int isbinary)
    {
        if (GliGetDataresourceInfo(unchecked((int)filenum), out data, out length, out isbinary) != 0)
        {
            // Success!
            return true;
        }

        // No command-line pathname; check blorb.

        var map = GiblorbGetResourceMap();
        if (map == null)
            return false; // Not running from a blorb file

        var res = new GiblorbResult();
        var err = GiBlorb.GiblorbLoadResource(this, map, GiBlorb.giblorb_method_Memory, res, GiBlorb.giblorb_ID_Data, filenum);
        if (err != 0)
            return false; // Not found, or some other error

        // Note that binary chunks are normally type BINA, but FORM chunks also count as
        // binary. (This allows us to embed AIFF files as readable resources, for example.)

        if (res.Chunktype == GiBlorb.giblorb_ID_TEXT)
            isbinary = 0;
        else if (res.Chunktype == GiBlorb.giblorb_ID_BINA
            || res.Chunktype == GiBlorb.giblorb_make_id('F', 'O', 'R', 'M'))
            isbinary = 1;
        else
            return false; // Unknown chunk type

        data = res.Data.Ptr;
        length = res.Length;
        return true;
    }

    public override GlkStream? StreamOpenResource(uint filenum, uint rock)
    {
        CgStream? str;

        if (!GliFindResource(filenum, out var data, out var length, out var isbinary))
            return null;

        // We'll use the in-memory copy of the chunk data as the basis for our new stream.
        // It's important to not call chunk_unload() until the stream is closed (and we
        // won't).

        str = GliNewStream(strtype_Resource, 1, 0, rock);
        if (str == null)
        {
            GliStrictWarning("stream_open_resource: unable to create stream.");
            return null;
        }

        str.Isbinary = isbinary;

        if (!data.IsNull && length != 0)
        {
            str.Buf = data;
            str.Bufptr = data;
            str.Buflen = length;
            str.Bufend = str.Buf + (int)str.Buflen;
            str.Bufeof = str.Bufend;
        }

        return str;
    }

    public override GlkStream? StreamOpenResourceUni(uint filenum, uint rock)
    {
        CgStream? str;

        if (!GliFindResource(filenum, out var data, out var length, out var isbinary))
            return null;

        str = GliNewStream(strtype_Resource, 1, 0, rock);
        if (str == null)
        {
            GliStrictWarning("stream_open_resource_uni: unable to create stream.");
            return null;
        }

        str.Unicode = 1;
        str.Isbinary = isbinary;

        // We have been handed an array of bytes. (They're big-endian four-byte chunks, or
        // perhaps a UTF-8 byte sequence, rather than native-endian four-byte integers).
        // So we drop it into buf, rather than ubuf -- we'll have to do the translation in
        // the get() functions.

        if (!data.IsNull && length != 0)
        {
            str.Buf = data;
            str.Bufptr = data;
            str.Buflen = length;
            str.Bufend = str.Buf + (int)str.Buflen;
            str.Bufeof = str.Bufend;
        }

        return str;
    }

    internal CgStream? GliStreamOpenPathname(Ptr<byte> pathname, int writemode, int textmode, uint rock)
    {
        string modestr;
        CgStream? str;
        CFile? fl;

        if (writemode == 0)
            modestr = "r";
        else
            modestr = "w";
        if (textmode == 0)
            modestr += "b";

        fl = FopenName(CBytes(pathname), modestr);
        if (fl == null)
            return null;

        str = GliNewStream(strtype_File, writemode == 0 ? 1 : 0, writemode, rock);
        if (str == null)
        {
            fl.Close();
            return null;
        }

        str.Isbinary = textmode == 0 ? 1 : 0;
        str.File = fl;
        str.Lastop = 0;

        return str;
    }

    public override GlkStream? StreamIterate(GlkStream? gstr, Ptr<uint> rock)
    {
        var str = (CgStream?)gstr;
        if (str == null)
            str = GliStreamlist;
        else
            str = str.Next;

        if (str != null)
        {
            if (!rock.IsNull)
                rock.Value = str.Rock;
            return str;
        }

        if (!rock.IsNull)
            rock.Value = 0;
        return null;
    }

    public override uint StreamGetRock(GlkStream? gstr)
    {
        var str = (CgStream?)gstr;
        if (str == null)
        {
            GliStrictWarning("stream_get_rock: invalid ref.");
            return 0;
        }

        return str.Rock;
    }

    internal void GliStreamSetCurrent(CgStream? str)
    {
        GliCurrentstr = str;
    }

    public override void StreamSetCurrent(GlkStream? str)
    {
        GliStreamSetCurrent((CgStream?)str);
    }

    public override GlkStream? StreamGetCurrent()
    {
        if (GliCurrentstr != null)
            return GliCurrentstr;
        else
            return null;
    }

    public override void StreamSetPosition(GlkStream? gstr, int pos, uint seekmode)
    {
        var str = (CgStream?)gstr;
        if (str == null)
        {
            GliStrictWarning("stream_set_position: invalid ref");
            return;
        }

        switch (str.Type)
        {
            case strtype_Memory:
            case strtype_Resource:
                if (str.Unicode == 0 || str.Type == strtype_Resource)
                {
                    // (The C adds a ptrdiff_t and stores the sum in the glsi32 pos.)
                    if (seekmode == GlkConst.seekmode_Current)
                        pos = unchecked((int)((long)(str.Bufptr - str.Buf) + pos));
                    else if (seekmode == GlkConst.seekmode_End)
                        pos = unchecked((int)((long)(str.Bufeof - str.Buf) + pos));
                    else
                    {
                        // pos = pos
                    }
                    if (pos < 0)
                        pos = 0;
                    if (pos > (str.Bufeof - str.Buf))
                        pos = str.Bufeof - str.Buf;
                    str.Bufptr = str.Buf + pos;
                }
                else
                {
                    if (seekmode == GlkConst.seekmode_Current)
                        pos = unchecked((int)((long)(str.Ubufptr - str.Ubuf) + pos));
                    else if (seekmode == GlkConst.seekmode_End)
                        pos = unchecked((int)((long)(str.Ubufeof - str.Ubuf) + pos));
                    else
                    {
                        // pos = pos
                    }
                    if (pos < 0)
                        pos = 0;
                    if (pos > (str.Ubufeof - str.Ubuf))
                        pos = str.Ubufeof - str.Ubuf;
                    str.Ubufptr = str.Ubuf + pos;
                }
                break;
            case strtype_Window:
                // do nothing; don't pass to echo stream
                break;
            case strtype_File:
                // Either reading or writing is legal after an fseek.
                str.Lastop = 0;
                if (str.Unicode != 0)
                {
                    // Use 4 here, rather than sizeof(glui32).
                    pos = unchecked(pos * 4);
                }
                str.File!.Seek(pos,
                    seekmode == GlkConst.seekmode_Current ? 1 :
                    seekmode == GlkConst.seekmode_End ? 2 : 0);
                break;
        }
    }

    public override uint StreamGetPosition(GlkStream? gstr)
    {
        var str = (CgStream?)gstr;
        if (str == null)
        {
            GliStrictWarning("stream_get_position: invalid ref");
            return 0;
        }

        switch (str.Type)
        {
            case strtype_Memory:
            case strtype_Resource:
                if (str.Unicode == 0 || str.Type == strtype_Resource)
                    return unchecked((uint)(str.Bufptr - str.Buf));
                else
                    return unchecked((uint)(str.Ubufptr - str.Ubuf));
            case strtype_File:
                if (str.Unicode == 0)
                    return unchecked((uint)str.File!.Tell());
                else
                {
                    // Use 4 here, rather than sizeof(glui32).
                    return unchecked((uint)(str.File!.Tell() / 4));
                }
            case strtype_Window:
            default:
                return 0;
        }
    }

    private static void GliStreamEnsureOp(CgStream str, uint op)
    {
        // We have to do an fseek() between reading and writing. This will only come up
        // for ReadWrite or WriteAppend files.
        if (str.Lastop != 0 && str.Lastop != op)
        {
            long pos = str.File!.Tell();
            str.File.Seek(pos, 0);
        }
        str.Lastop = op;
    }

    private void GliPutChar(CgStream? str, byte ch)
    {
        if (str == null || str.Writable == 0)
            return;

        str.Writecount++;

        switch (str.Type)
        {
            case strtype_Memory:
                if (str.Unicode == 0)
                {
                    if (str.Bufptr < str.Bufend)
                    {
                        str.Bufptr.Value = ch;
                        str.Bufptr++;
                        if (str.Bufptr > str.Bufeof)
                            str.Bufeof = str.Bufptr;
                    }
                }
                else
                {
                    if (str.Ubufptr < str.Ubufend)
                    {
                        str.Ubufptr.Value = ch;
                        str.Ubufptr++;
                        if (str.Ubufptr > str.Ubufeof)
                            str.Ubufeof = str.Ubufptr;
                    }
                }
                break;
            case strtype_Window:
                if (str.Win!.LineRequest != 0)
                {
                    GliStrictWarning("put_char: window has pending line request");
                    break;
                }
                // If you're going to convert Latin-1 to a different character set, this is
                // (a) place to do it. Only on the putc(); not on the gli_put_char to echostr.
                if (GliUtf8output == 0)
                    Stdout.Putc(ch);
                else
                    GliPutcharUtf8(ch, Stdout);
                if (str.Win.Echostr != null)
                    GliPutChar(str.Win.Echostr, ch);
                break;
            case strtype_File:
                GliStreamEnsureOp(str, GlkConst.filemode_Write);
                if (str.Unicode == 0)
                {
                    str.File!.Putc(ch);
                }
                else
                {
                    if (str.Isbinary == 0)
                    {
                        // cheap UTF-8 stream
                        GliPutcharUtf8(ch, str.File!);
                    }
                    else
                    {
                        // cheap big-endian stream
                        str.File!.Putc(0);
                        str.File.Putc(0);
                        str.File.Putc(0);
                        str.File.Putc(ch);
                    }
                }
                break;
            case strtype_Resource:
                // resource streams are never writable
                break;
        }
    }

    private void GliPutCharUni(CgStream? str, uint ch)
    {
        if (str == null || str.Writable == 0)
            return;

        str.Writecount++;

        switch (str.Type)
        {
            case strtype_Memory:
                if (str.Unicode == 0)
                {
                    if (ch >= 0x100)
                        ch = '?';
                    if (str.Bufptr < str.Bufend)
                    {
                        str.Bufptr.Value = (byte)ch;
                        str.Bufptr++;
                        if (str.Bufptr > str.Bufeof)
                            str.Bufeof = str.Bufptr;
                    }
                }
                else
                {
                    if (str.Ubufptr < str.Ubufend)
                    {
                        str.Ubufptr.Value = ch;
                        str.Ubufptr++;
                        if (str.Ubufptr > str.Ubufeof)
                            str.Ubufeof = str.Ubufptr;
                    }
                }
                break;
            case strtype_Window:
                if (str.Win!.LineRequest != 0)
                {
                    GliStrictWarning("put_char_uni: window has pending line request");
                    break;
                }
                // If you're going to convert Latin-1 to a different character set, this is
                // (a) place to do it. Only on the putc(); not on the gli_put_char to echostr.
                // (Without -u, the C writes the low byte of the character, not '?'.)
                if (GliUtf8output == 0)
                    Stdout.Putc((int)(ch & 0xFF));
                else
                    GliPutcharUtf8(ch, Stdout);
                if (str.Win.Echostr != null)
                    GliPutCharUni(str.Win.Echostr, ch);
                break;
            case strtype_File:
                GliStreamEnsureOp(str, GlkConst.filemode_Write);
                if (str.Unicode == 0)
                {
                    if (ch >= 0x100)
                        ch = '?';
                    str.File!.Putc((int)ch);
                }
                else
                {
                    if (str.Isbinary == 0)
                    {
                        // cheap UTF-8 stream
                        GliPutcharUtf8(ch, str.File!);
                    }
                    else
                    {
                        // cheap big-endian stream
                        str.File!.Putc((int)((ch >> 24) & 0xFF));
                        str.File.Putc((int)((ch >> 16) & 0xFF));
                        str.File.Putc((int)((ch >> 8) & 0xFF));
                        str.File.Putc((int)(ch & 0xFF));
                    }
                }
                break;
            case strtype_Resource:
                // resource streams are never writable
                break;
        }
    }

    private void GliPutBuffer(CgStream? str, Ptr<byte> buf, uint len)
    {
        uint lx;

        if (str == null || str.Writable == 0)
            return;

        str.Writecount += len;

        switch (str.Type)
        {
            case strtype_Memory:
                if (str.Unicode == 0)
                {
                    if (str.Bufptr >= str.Bufend)
                    {
                        len = 0;
                    }
                    else
                    {
                        if ((long)str.Bufptr.Offset + len > str.Bufend.Offset)
                        {
                            lx = (uint)((long)str.Bufptr.Offset + len - str.Bufend.Offset);
                            if (lx < len)
                                len -= lx;
                            else
                                len = 0;
                        }
                    }
                    if (len != 0)
                    {
                        Array.Copy(buf.Array!, buf.Offset, str.Bufptr.Array!, str.Bufptr.Offset, (int)len);
                        str.Bufptr += (int)len;
                        if (str.Bufptr > str.Bufeof)
                            str.Bufeof = str.Bufptr;
                    }
                }
                else
                {
                    if (str.Ubufptr >= str.Ubufend)
                    {
                        len = 0;
                    }
                    else
                    {
                        if ((long)str.Ubufptr.Offset + len > str.Ubufend.Offset)
                        {
                            lx = (uint)((long)str.Ubufptr.Offset + len - str.Ubufend.Offset);
                            if (lx < len)
                                len -= lx;
                            else
                                len = 0;
                        }
                    }
                    if (len != 0)
                    {
                        for (lx = 0; lx < len; lx++)
                        {
                            str.Ubufptr.Value = buf[(int)lx];
                            str.Ubufptr++;
                        }
                        if (str.Ubufptr > str.Ubufeof)
                            str.Ubufeof = str.Ubufptr;
                    }
                }
                break;
            case strtype_Window:
                if (str.Win!.LineRequest != 0)
                {
                    GliStrictWarning("put_buffer: window has pending line request");
                    break;
                }
                // If you're going to convert Latin-1 to a different character set, this is
                // (a) place to do it. Only on the fwrite(); not on the gli_put_buffer to echostr.
                if (GliUtf8output == 0)
                {
                    if (len != 0)
                        Stdout.Write(buf.AsSpan((int)len));
                }
                else
                {
                    for (lx = 0; lx < len; lx++)
                        GliPutcharUtf8(buf[(int)lx], Stdout);
                }
                if (str.Win.Echostr != null)
                    GliPutBuffer(str.Win.Echostr, buf, len);
                break;
            case strtype_File:
                GliStreamEnsureOp(str, GlkConst.filemode_Write);
                if (str.Unicode == 0)
                {
                    if (len != 0)
                        str.File!.Write(buf.AsSpan((int)len));
                }
                else
                {
                    if (str.Isbinary == 0)
                    {
                        // cheap UTF-8 stream
                        for (lx = 0; lx < len; lx++)
                            GliPutcharUtf8(buf[(int)lx], str.File!);
                    }
                    else
                    {
                        // cheap big-endian stream
                        for (lx = 0; lx < len; lx++)
                        {
                            // ch is an unsigned char, so its upper bytes are zero.
                            byte ch = buf[(int)lx];
                            str.File!.Putc(0);
                            str.File.Putc(0);
                            str.File.Putc(0);
                            str.File.Putc(ch);
                        }
                    }
                }
                break;
            case strtype_Resource:
                // resource streams are never writable
                break;
        }
    }

    /// <summary>This is only used to echo line input to an echo stream. See glk_select().</summary>
    internal void GliStreamEchoLine(CgStream str, Ptr<byte> buf, uint len)
    {
        GliPutBuffer(str, buf, len);
        GliPutChar(str, (byte)'\n');
    }

    /// <summary>This is only used to echo line input to an echo stream. See glk_select().</summary>
    internal void GliStreamEchoLineUni(CgStream str, Ptr<uint> buf, uint len)
    {
        uint ix;
        for (ix = 0; ix < len; ix++)
            GliPutCharUni(str, buf[(int)ix]);
        GliPutChar(str, (byte)'\n');
    }

    private int GliGetChar(CgStream? str, int want_unicode)
    {
        if (str == null || str.Readable == 0)
            return -1;

        switch (str.Type)
        {
            case strtype_Resource:
                if (str.Unicode != 0)
                {
                    uint ch;
                    if (str.Isbinary != 0)
                    {
                        // cheap big-endian stream
                        if (str.Bufptr >= str.Bufend)
                            return -1;
                        ch = str.Bufptr.Value;
                        str.Bufptr++;
                        if (str.Bufptr >= str.Bufend)
                            return -1;
                        ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                        str.Bufptr++;
                        if (str.Bufptr >= str.Bufend)
                            return -1;
                        ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                        str.Bufptr++;
                        if (str.Bufptr >= str.Bufend)
                            return -1;
                        ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                        str.Bufptr++;
                    }
                    else
                    {
                        // slightly less cheap UTF8 stream
                        if (!Utf8DecodeInline(out ch, ref str.Bufptr, str.Bufend))
                            return -1;
                    }
                    str.Readcount++;
                    if (want_unicode == 0 && ch >= 0x100)
                        return '?';
                    return unchecked((int)ch);
                }
                // for text streams, fall through to memory case
                goto case strtype_Memory;
            case strtype_Memory:
                if (str.Unicode == 0)
                {
                    if (str.Bufptr < str.Bufend)
                    {
                        byte ch;
                        ch = str.Bufptr.Value;
                        str.Bufptr++;
                        str.Readcount++;
                        return ch;
                    }
                    else
                    {
                        return -1;
                    }
                }
                else
                {
                    if (str.Ubufptr < str.Ubufend)
                    {
                        uint ch;
                        ch = str.Ubufptr.Value;
                        str.Ubufptr++;
                        str.Readcount++;
                        if (want_unicode == 0 && ch >= 0x100)
                            return '?';
                        return unchecked((int)ch);
                    }
                    else
                    {
                        return -1;
                    }
                }
            case strtype_File:
                GliStreamEnsureOp(str, GlkConst.filemode_Read);
                if (str.Unicode == 0)
                {
                    int res;
                    res = str.File!.Getc();
                    if (res != -1)
                    {
                        str.Readcount++;
                        return res;
                    }
                    else
                    {
                        return -1;
                    }
                }
                else if (str.Isbinary != 0)
                {
                    // cheap big-endian stream
                    int res;
                    uint ch;
                    res = str.File!.Getc();
                    if (res == -1)
                        return -1;
                    ch = (uint)(res & 0xFF);
                    res = str.File.Getc();
                    if (res == -1)
                        return -1;
                    ch = (ch << 8) | (uint)(res & 0xFF);
                    res = str.File.Getc();
                    if (res == -1)
                        return -1;
                    ch = (ch << 8) | (uint)(res & 0xFF);
                    res = str.File.Getc();
                    if (res == -1)
                        return -1;
                    ch = (ch << 8) | (uint)(res & 0xFF);
                    str.Readcount++;
                    if (want_unicode == 0 && ch >= 0x100)
                        return '?';
                    return unchecked((int)ch);
                }
                else
                {
                    // slightly less cheap UTF-8 stream
                    uint ch;
                    if (!Utf8DecodeInline(out ch, str.File!))
                        return -1;
                    str.Readcount++;
                    if (want_unicode == 0 && ch >= 0x100)
                        return '?';
                    return unchecked((int)ch);
                }
            case strtype_Window:
            default:
                return -1;
        }
    }

    /// <summary>
    /// <c>gli_get_buffer</c>: reads into <paramref name="cbuf"/> if it is not null,
    /// otherwise into <paramref name="ubuf"/>.
    /// </summary>
    private uint GliGetBuffer(CgStream? str, Ptr<byte> cbuf, Ptr<uint> ubuf, uint len)
    {
        if (str == null || str.Readable == 0)
            return 0;

        switch (str.Type)
        {
            case strtype_Resource:
                if (str.Unicode != 0)
                {
                    uint count = 0;
                    while (count < len)
                    {
                        uint ch;
                        if (str.Isbinary != 0)
                        {
                            // cheap big-endian stream
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = str.Bufptr.Value;
                            str.Bufptr++;
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                            str.Bufptr++;
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                            str.Bufptr++;
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                            str.Bufptr++;
                        }
                        else
                        {
                            // slightly less cheap UTF8 stream
                            if (!Utf8DecodeInline(out ch, ref str.Bufptr, str.Bufend))
                                break;
                        }
                        if (!cbuf.IsNull)
                        {
                            if (ch >= 0x100)
                                cbuf[(int)count] = (byte)'?';
                            else
                                cbuf[(int)count] = (byte)ch;
                        }
                        else
                        {
                            ubuf[(int)count] = ch;
                        }
                        count++;
                    }
                    str.Readcount += count;
                    return count;
                }
                // for text streams, fall through to memory case
                goto case strtype_Memory;
            case strtype_Memory:
                if (str.Unicode == 0)
                {
                    if (str.Bufptr >= str.Bufend)
                    {
                        len = 0;
                    }
                    else
                    {
                        if ((long)str.Bufptr.Offset + len > str.Bufend.Offset)
                        {
                            uint lx;
                            lx = (uint)((long)str.Bufptr.Offset + len - str.Bufend.Offset);
                            if (lx < len)
                                len -= lx;
                            else
                                len = 0;
                        }
                    }
                    if (len != 0)
                    {
                        if (!cbuf.IsNull)
                        {
                            Array.Copy(str.Bufptr.Array!, str.Bufptr.Offset, cbuf.Array!, cbuf.Offset, (int)len);
                        }
                        else
                        {
                            uint lx;
                            for (lx = 0; lx < len; lx++)
                                ubuf[(int)lx] = str.Bufptr[(int)lx];
                        }
                        str.Bufptr += (int)len;
                        if (str.Bufptr > str.Bufeof)
                            str.Bufeof = str.Bufptr;
                    }
                }
                else
                {
                    if (str.Ubufptr >= str.Ubufend)
                    {
                        len = 0;
                    }
                    else
                    {
                        if ((long)str.Ubufptr.Offset + len > str.Ubufend.Offset)
                        {
                            uint lx;
                            lx = (uint)((long)str.Ubufptr.Offset + len - str.Ubufend.Offset);
                            if (lx < len)
                                len -= lx;
                            else
                                len = 0;
                        }
                    }
                    if (len != 0)
                    {
                        uint lx, ch;
                        if (!cbuf.IsNull)
                        {
                            for (lx = 0; lx < len; lx++)
                            {
                                ch = str.Ubufptr[(int)lx];
                                if (ch >= 0x100)
                                    ch = '?';
                                cbuf[(int)lx] = (byte)ch;
                            }
                        }
                        else
                        {
                            for (lx = 0; lx < len; lx++)
                                ubuf[(int)lx] = str.Ubufptr[(int)lx];
                        }
                        str.Ubufptr += (int)len;
                        if (str.Ubufptr > str.Ubufeof)
                            str.Ubufeof = str.Ubufptr;
                    }
                }
                str.Readcount += len;
                return len;
            case strtype_File:
                GliStreamEnsureOp(str, GlkConst.filemode_Read);
                if (str.Unicode == 0)
                {
                    if (!cbuf.IsNull)
                    {
                        uint res;
                        res = (uint)str.File!.Read(cbuf.AsSpan((int)len));
                        str.Readcount += res;
                        return res;
                    }
                    else
                    {
                        uint lx;
                        for (lx = 0; lx < len; lx++)
                        {
                            int res;
                            uint ch;
                            res = str.File!.Getc();
                            if (res == -1)
                                break;
                            ch = (uint)(res & 0xFF);
                            str.Readcount++;
                            ubuf[(int)lx] = ch;
                        }
                        return lx;
                    }
                }
                else if (str.Isbinary != 0)
                {
                    // cheap big-endian stream
                    uint lx;
                    for (lx = 0; lx < len; lx++)
                    {
                        int res;
                        uint ch;
                        res = str.File!.Getc();
                        if (res == -1)
                            break;
                        ch = (uint)(res & 0xFF);
                        res = str.File.Getc();
                        if (res == -1)
                            break;
                        ch = (ch << 8) | (uint)(res & 0xFF);
                        res = str.File.Getc();
                        if (res == -1)
                            break;
                        ch = (ch << 8) | (uint)(res & 0xFF);
                        res = str.File.Getc();
                        if (res == -1)
                            break;
                        ch = (ch << 8) | (uint)(res & 0xFF);
                        str.Readcount++;
                        if (!cbuf.IsNull)
                        {
                            if (ch >= 0x100)
                                ch = '?';
                            cbuf[(int)lx] = (byte)ch;
                        }
                        else
                        {
                            ubuf[(int)lx] = ch;
                        }
                    }
                    return lx;
                }
                else
                {
                    // slightly less cheap UTF-8 stream
                    uint lx;
                    for (lx = 0; lx < len; lx++)
                    {
                        uint ch;
                        if (!Utf8DecodeInline(out ch, str.File!))
                            break;
                        str.Readcount++;
                        if (!cbuf.IsNull)
                        {
                            if (ch >= 0x100)
                                ch = '?';
                            cbuf[(int)lx] = (byte)ch;
                        }
                        else
                        {
                            ubuf[(int)lx] = ch;
                        }
                    }
                    return lx;
                }
            case strtype_Window:
            default:
                return 0;
        }
    }

    /// <summary>
    /// <c>gli_get_line</c>: reads into <paramref name="cbuf"/> if it is not null,
    /// otherwise into <paramref name="ubuf"/>.
    /// </summary>
    private uint GliGetLine(CgStream? str, Ptr<byte> cbuf, Ptr<uint> ubuf, uint len)
    {
        uint lx;
        bool gotnewline;

        if (str == null || str.Readable == 0)
            return 0;

        switch (str.Type)
        {
            case strtype_Resource:
                if (len == 0)
                    return 0;
                len -= 1; // for the terminal null
                if (str.Unicode != 0)
                {
                    uint count = 0;
                    while (count < len)
                    {
                        uint ch;
                        if (str.Isbinary != 0)
                        {
                            // cheap big-endian stream
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = str.Bufptr.Value;
                            str.Bufptr++;
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                            str.Bufptr++;
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                            str.Bufptr++;
                            if (str.Bufptr >= str.Bufend)
                                break;
                            ch = (ch << 8) | (uint)(str.Bufptr.Value & 0xFF);
                            str.Bufptr++;
                        }
                        else
                        {
                            // slightly less cheap UTF8 stream
                            if (!Utf8DecodeInline(out ch, ref str.Bufptr, str.Bufend))
                                break;
                        }
                        if (!cbuf.IsNull)
                        {
                            if (ch >= 0x100)
                                cbuf[(int)count] = (byte)'?';
                            else
                                cbuf[(int)count] = (byte)ch;
                        }
                        else
                        {
                            ubuf[(int)count] = ch;
                        }
                        count++;
                        if (ch == '\n')
                            break;
                    }
                    if (!cbuf.IsNull)
                        cbuf[(int)count] = 0;
                    else
                        ubuf[(int)count] = 0;
                    str.Readcount += count;
                    return count;
                }
                // for text streams, fall through to the memory case. (In the C, that case
                // tests len and subtracts one again, from the len already reduced.)
                if (len == 0)
                    return 0;
                len -= 1; // for the terminal null
                return GliGetLineMemory(str, cbuf, ubuf, len);
            case strtype_Memory:
                if (len == 0)
                    return 0;
                len -= 1; // for the terminal null
                return GliGetLineMemory(str, cbuf, ubuf, len);
            case strtype_File:
                GliStreamEnsureOp(str, GlkConst.filemode_Read);
                if (str.Unicode == 0)
                {
                    if (!cbuf.IsNull)
                    {
                        // fgets takes an int count.
                        if (!str.File!.Fgets(cbuf, unchecked((int)len)))
                        {
                            return 0;
                        }
                        else
                        {
                            lx = (uint)Strlen(cbuf);
                            str.Readcount += lx;
                            return lx;
                        }
                    }
                    else
                    {
                        if (len == 0)
                            return 0;
                        len -= 1; // for the terminal null
                        gotnewline = false;
                        for (lx = 0; lx < len && !gotnewline; lx++)
                        {
                            int res;
                            uint ch;
                            res = str.File!.Getc();
                            if (res == -1)
                                break;
                            ch = (uint)(res & 0xFF);
                            str.Readcount++;
                            ubuf[(int)lx] = ch;
                            gotnewline = ch == '\n';
                        }
                        ubuf[(int)lx] = 0;
                        return lx;
                    }
                }
                else if (str.Isbinary != 0)
                {
                    // cheap big-endian stream
                    if (len == 0)
                        return 0;
                    len -= 1; // for the terminal null
                    gotnewline = false;
                    for (lx = 0; lx < len && !gotnewline; lx++)
                    {
                        int res;
                        uint ch;
                        res = str.File!.Getc();
                        if (res == -1)
                            break;
                        ch = (uint)(res & 0xFF);
                        res = str.File.Getc();
                        if (res == -1)
                            break;
                        ch = (ch << 8) | (uint)(res & 0xFF);
                        res = str.File.Getc();
                        if (res == -1)
                            break;
                        ch = (ch << 8) | (uint)(res & 0xFF);
                        res = str.File.Getc();
                        if (res == -1)
                            break;
                        ch = (ch << 8) | (uint)(res & 0xFF);
                        str.Readcount++;
                        if (!cbuf.IsNull)
                        {
                            if (ch >= 0x100)
                                ch = '?';
                            cbuf[(int)lx] = (byte)ch;
                        }
                        else
                        {
                            ubuf[(int)lx] = ch;
                        }
                        gotnewline = ch == '\n';
                    }
                    if (!cbuf.IsNull)
                        cbuf[(int)lx] = 0;
                    else
                        ubuf[(int)lx] = 0;
                    return lx;
                }
                else
                {
                    // slightly less cheap UTF-8 stream
                    if (len == 0)
                        return 0;
                    len -= 1; // for the terminal null
                    gotnewline = false;
                    for (lx = 0; lx < len && !gotnewline; lx++)
                    {
                        uint ch;
                        if (!Utf8DecodeInline(out ch, str.File!))
                            break;
                        str.Readcount++;
                        if (!cbuf.IsNull)
                        {
                            if (ch >= 0x100)
                                ch = '?';
                            cbuf[(int)lx] = (byte)ch;
                        }
                        else
                        {
                            ubuf[(int)lx] = ch;
                        }
                        gotnewline = ch == '\n';
                    }
                    if (!cbuf.IsNull)
                        cbuf[(int)lx] = 0;
                    else
                        ubuf[(int)lx] = 0;
                    return lx;
                }
            case strtype_Window:
            default:
                return 0;
        }
    }

    /// <summary>The memory-stream case of gli_get_line, after len is reduced for the terminal null.</summary>
    private static uint GliGetLineMemory(CgStream str, Ptr<byte> cbuf, Ptr<uint> ubuf, uint len)
    {
        uint lx;
        bool gotnewline;
        if (str.Unicode == 0)
        {
            if (str.Bufptr >= str.Bufend)
            {
                len = 0;
            }
            else
            {
                if ((long)str.Bufptr.Offset + len > str.Bufend.Offset)
                {
                    lx = (uint)((long)str.Bufptr.Offset + len - str.Bufend.Offset);
                    if (lx < len)
                        len -= lx;
                    else
                        len = 0;
                }
            }
            gotnewline = false;
            if (!cbuf.IsNull)
            {
                for (lx = 0; lx < len && !gotnewline; lx++)
                {
                    cbuf[(int)lx] = str.Bufptr[(int)lx];
                    gotnewline = cbuf[(int)lx] == '\n';
                }
                cbuf[(int)lx] = 0;
            }
            else
            {
                for (lx = 0; lx < len && !gotnewline; lx++)
                {
                    ubuf[(int)lx] = str.Bufptr[(int)lx];
                    gotnewline = ubuf[(int)lx] == '\n';
                }
                ubuf[(int)lx] = 0;
            }
            str.Bufptr += (int)lx;
        }
        else
        {
            if (str.Ubufptr >= str.Ubufend)
            {
                len = 0;
            }
            else
            {
                if ((long)str.Ubufptr.Offset + len > str.Ubufend.Offset)
                {
                    lx = (uint)((long)str.Ubufptr.Offset + len - str.Ubufend.Offset);
                    if (lx < len)
                        len -= lx;
                    else
                        len = 0;
                }
            }
            gotnewline = false;
            if (!cbuf.IsNull)
            {
                for (lx = 0; lx < len && !gotnewline; lx++)
                {
                    uint ch;
                    ch = str.Ubufptr[(int)lx];
                    if (ch >= 0x100)
                        ch = '?';
                    cbuf[(int)lx] = (byte)ch;
                    gotnewline = ch == '\n';
                }
                cbuf[(int)lx] = 0;
            }
            else
            {
                for (lx = 0; lx < len && !gotnewline; lx++)
                {
                    uint ch;
                    ch = str.Ubufptr[(int)lx];
                    ubuf[(int)lx] = ch;
                    gotnewline = ch == '\n';
                }
                ubuf[(int)lx] = 0;
            }
            str.Ubufptr += (int)lx;
        }
        str.Readcount += lx;
        return lx;
    }

    public override void PutChar(byte ch)
    {
        GliPutChar(GliCurrentstr, ch);
    }

    public override void PutCharStream(GlkStream? str, byte ch)
    {
        if (str == null)
        {
            GliStrictWarning("put_char_stream: invalid ref");
            return;
        }
        GliPutChar((CgStream)str, ch);
    }

    public override void PutString(Ptr<byte> s)
    {
        GliPutBuffer(GliCurrentstr, s, (uint)Strlen(s));
    }

    public override void PutStringStream(GlkStream? str, Ptr<byte> s)
    {
        if (str == null)
        {
            GliStrictWarning("put_string_stream: invalid ref");
            return;
        }
        GliPutBuffer((CgStream)str, s, (uint)Strlen(s));
    }

    public override void PutBuffer(Ptr<byte> buf, uint len)
    {
        GliPutBuffer(GliCurrentstr, buf, len);
    }

    public override void PutBufferStream(GlkStream? str, Ptr<byte> buf, uint len)
    {
        if (str == null)
        {
            GliStrictWarning("put_string_stream: invalid ref");
            return;
        }
        GliPutBuffer((CgStream)str, buf, len);
    }

    public override void PutCharUni(uint ch)
    {
        GliPutCharUni(GliCurrentstr, ch);
    }

    public override void PutCharStreamUni(GlkStream? str, uint ch)
    {
        if (str == null)
        {
            GliStrictWarning("put_char_stream: invalid ref");
            return;
        }
        GliPutCharUni((CgStream)str, ch);
    }

    public override void PutStringUni(Ptr<uint> us)
    {
        int len = 0;
        uint val;

        while (true)
        {
            val = us[len];
            if (val == 0)
                break;
            GliPutCharUni(GliCurrentstr, val);
            len++;
        }
    }

    public override void PutStringStreamUni(GlkStream? str, Ptr<uint> us)
    {
        int len = 0;
        uint val;

        if (str == null)
        {
            GliStrictWarning("put_string_stream: invalid ref");
            return;
        }

        while (true)
        {
            val = us[len];
            if (val == 0)
                break;
            GliPutCharUni((CgStream)str, val);
            len++;
        }
    }

    public override void PutBufferUni(Ptr<uint> buf, uint len)
    {
        uint ix;
        for (ix = 0; ix < len; ix++)
            GliPutCharUni(GliCurrentstr, buf[(int)ix]);
    }

    public override void PutBufferStreamUni(GlkStream? str, Ptr<uint> buf, uint len)
    {
        uint ix;
        if (str == null)
        {
            GliStrictWarning("put_string_stream: invalid ref");
            return;
        }
        for (ix = 0; ix < len; ix++)
            GliPutCharUni((CgStream)str, buf[(int)ix]);
    }

    public override int GetCharStreamUni(GlkStream? str)
    {
        if (str == null)
        {
            GliStrictWarning("get_char_stream_uni: invalid ref");
            return -1;
        }
        return GliGetChar((CgStream)str, 1);
    }

    public override uint GetBufferStreamUni(GlkStream? str, Ptr<uint> buf, uint len)
    {
        if (str == null)
        {
            GliStrictWarning("get_buffer_stream_uni: invalid ref");
            return unchecked((uint)-1);
        }
        return GliGetBuffer((CgStream)str, default, buf, len);
    }

    public override uint GetLineStreamUni(GlkStream? str, Ptr<uint> buf, uint len)
    {
        if (str == null)
        {
            GliStrictWarning("get_line_stream_uni: invalid ref");
            return unchecked((uint)-1);
        }
        return GliGetLine((CgStream)str, default, buf, len);
    }

    public override void SetStyle(uint styl)
    {
        // This cheap library doesn't handle styles
    }

    public override void SetStyleStream(GlkStream? str, uint styl)
    {
        if (str == null)
        {
            GliStrictWarning("set_style_stream: invalid ref");
            return;
        }
        // This cheap library doesn't handle styles
    }

    public override int GetCharStream(GlkStream? str)
    {
        if (str == null)
        {
            GliStrictWarning("get_char_stream: invalid ref");
            return -1;
        }
        return GliGetChar((CgStream)str, 0);
    }

    public override uint GetLineStream(GlkStream? str, Ptr<byte> buf, uint len)
    {
        if (str == null)
        {
            GliStrictWarning("get_line_stream: invalid ref");
            return unchecked((uint)-1);
        }
        return GliGetLine((CgStream)str, buf, default, len);
    }

    public override uint GetBufferStream(GlkStream? str, Ptr<byte> buf, uint len)
    {
        if (str == null)
        {
            GliStrictWarning("get_buffer_stream: invalid ref");
            return unchecked((uint)-1);
        }
        return GliGetBuffer((CgStream)str, buf, default, len);
    }
}
#pragma warning restore CA1707
