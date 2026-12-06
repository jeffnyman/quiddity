// Ported from CheapGlk 1.0.6: cggestal.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

public sealed partial class CheapGlk
{
    public override uint Gestalt(uint sel, uint val) => GestaltExt(sel, val, default, 0);

    public override uint GestaltExt(uint sel, uint val, Ptr<uint> arr, uint arrlen)
    {
        switch (sel)
        {
            case GlkConst.gestalt_Version:
                // This implements Glk spec version 0.7.5.
                return 0x00000705;

            case GlkConst.gestalt_LineInput:
                if (val >= 32 && val < 127)
                    return 1;
                else
                    return 0;

            case GlkConst.gestalt_CharInput:
                if (val >= 32 && val < 127)
                    return 1;
                else if (val == GlkConst.keycode_Return)
                    return 1;
                else
                {
                    // If we're doing UTF-8 input, we can input any Unicode character.
                    // Except control characters.
                    if (GliUtf8input != 0)
                    {
                        if (val >= 160 && val < 0x200000)
                            return 1;
                    }
                    // If not, we can't accept anything non-ASCII
                    return 0;
                }

            case GlkConst.gestalt_CharOutput:
                if (val >= 32 && val < 127)
                {
                    if (!arr.IsNull && arrlen >= 1)
                        arr[0] = 1;
                    return GlkConst.gestalt_CharOutput_ExactPrint;
                }
                else
                {
                    // cheaply, we don't do any translation of printed characters, so the
                    // output is always one character even if it's wrong.
                    if (!arr.IsNull && arrlen >= 1)
                        arr[0] = 1;
                    // If we're doing UTF-8 output, we can print any Unicode character.
                    // Except control characters.
                    if (GliUtf8output != 0)
                    {
                        if (val >= 160 && val < 0x200000)
                            return GlkConst.gestalt_CharOutput_ExactPrint;
                    }
                    return GlkConst.gestalt_CharOutput_CannotPrint;
                }

            case GlkConst.gestalt_MouseInput:
                return 0;

            case GlkConst.gestalt_Timer:
                return 0;

            case GlkConst.gestalt_Graphics:
            case GlkConst.gestalt_GraphicsTransparency:
            case GlkConst.gestalt_GraphicsCharInput:
                return 0;

            case GlkConst.gestalt_DrawImage:
                return 0;

            case GlkConst.gestalt_Unicode:
                // (GLK_MODULE_UNICODE is defined.)
                return 1;

            case GlkConst.gestalt_UnicodeNorm:
                // (GLK_MODULE_UNICODE_NORM is defined.)
                return 1;

            case GlkConst.gestalt_Sound:
            case GlkConst.gestalt_SoundVolume:
            case GlkConst.gestalt_SoundNotify:
            case GlkConst.gestalt_SoundMusic:
                return 0;
            case GlkConst.gestalt_Sound2:
                // Sound2 implies all the above sound options. But for cheapglk, they're
                // all false.
                return 0;

            case GlkConst.gestalt_LineInputEcho:
                return 0;

            case GlkConst.gestalt_LineTerminators:
            case GlkConst.gestalt_LineTerminatorKey:
                return 0;

            case GlkConst.gestalt_DateTime:
                return 1;

            case GlkConst.gestalt_ResourceStream:
                return 1;

            default:
                return 0;
        }
    }
}
