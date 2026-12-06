// Ported from Glulxe 0.6.1: files.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

// File-handling code.
public sealed partial class Glulxe
{
    /// <summary><c>is_gamefile_valid()</c>: check guess what.</summary>
    internal int IsGamefileValid()
    {
        var buf = new byte[8];
        uint res;
        uint version;

        Glk.StreamSetPosition(Gamefile, (int)GamefileStart, GlkConst.seekmode_Start);
        res = Glk.GetBufferStream(Gamefile, new Ptr<byte>(buf), 8);

        if (res != 8)
        {
            FatalError("This is too short to be a valid Glulx file.");
        }

        if (buf[0] != 'G' || buf[1] != 'l' || buf[2] != 'u' || buf[3] != 'l')
        {
            FatalError("This is not a valid Glulx file.");
        }

        // We support version 2.0 through 3.1.*.

        version = Read4(new Ptr<byte>(buf, 4));
        if (version < 0x20000)
        {
            FatalError("This Glulx file is too old a version to execute.");
        }
        if (version >= 0x30200)
        {
            FatalError("This Glulx file is too new a version to execute.");
        }

        return 1;
    }

    /// <summary>
    /// <c>locate_gamefile()</c>: given that gamefile contains a Glk stream, which may be a
    /// Glulx file or a Blorb archive containing one, locate the beginning and end of the
    /// Glulx data.
    /// </summary>
    internal int LocateGamefile(int isblorb)
    {
        if (isblorb == 0)
        {
            // The simple case. A bare Glulx file was opened, so we don't use Blorb at all.
            GamefileStart = 0;
            Glk.StreamSetPosition(Gamefile, 0, GlkConst.seekmode_End);
            GamefileLen = Glk.StreamGetPosition(Gamefile);
            return 1;
        }
        else
        {
            // A Blorb file. We now have to open it and find the Glulx chunk.
            uint err;
            GiblorbMap? map;

            err = Glk.GiblorbSetResourceMap(Gamefile);
            if (err != 0)
            {
                InitErr = GlulxeCStr.FromStr("This Blorb file seems to be invalid.");
                return 0;
            }
            var blorbres = new GiblorbResult();
            map = Glk.GiblorbGetResourceMap();
            // (The map is set, since giblorb_set_resource_map succeeded.)
            err = GiBlorb.GiblorbLoadResource(Glk, map!, GiBlorb.giblorb_method_FilePos,
                blorbres, GiBlorb.giblorb_ID_Exec, 0);
            if (err != 0)
            {
                InitErr = GlulxeCStr.FromStr("This Blorb file does not contain an executable Glulx chunk.");
                return 0;
            }
            // giblorb_make_id('G', 'L', 'U', 'L')
            if (blorbres.Chunktype != (('G' << 24) | ('L' << 16) | ('U' << 8) | 'L'))
            {
                InitErr = GlulxeCStr.FromStr("This Blorb file contains an executable chunk, but it is not a Glulx file.");
                return 0;
            }
            GamefileStart = blorbres.Data.Startpos;
            GamefileLen = blorbres.Length;
            return 1;
        }
    }
}
