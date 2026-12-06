// Ported from CheapGlk 1.0.6: cgstyle.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

// None of these functions do much in CheapGlk.

public sealed partial class CheapGlk
{
    public override void StylehintSet(uint wintype, uint styl, uint hint, int val)
    {
        // We don't do styles
    }

    public override void StylehintClear(uint wintype, uint styl, uint hint)
    {
        // We don't do styles
    }

    public override uint StyleDistinguish(GlkWindow? win, uint styl1, uint styl2)
    {
        // Styles are never distinguishable.
        return 0;
    }

    public override uint StyleMeasure(GlkWindow? win, uint styl, uint hint, Ptr<uint> result)
    {
        // We can't measure any style attributes.
        return 0;
    }
}
