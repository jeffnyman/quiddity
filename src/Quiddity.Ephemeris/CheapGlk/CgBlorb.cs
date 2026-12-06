// Ported from CheapGlk 1.0.6: cgblorb.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

// We'd like to be able to deal with game files in Blorb files, even if we never load a
// sound or image. We'd also like to be able to deal with Data chunks. So we're willing to
// set a map here.

public sealed partial class CheapGlk
{
    private GiblorbMap? Blorbmap;

    public override uint GiblorbSetResourceMap(GlkStream? file)
    {
        uint err;

        err = GiBlorb.GiblorbCreateMap(this, file, out Blorbmap);
        if (err != 0)
        {
            Blorbmap = null;
            return err;
        }

        return GiBlorb.giblorb_err_None;
    }

    public override GiblorbMap? GiblorbGetResourceMap() => Blorbmap;
}
