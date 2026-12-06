// Ported from CheapGlk 1.0.6: cgunicod.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.CheapGlk;

// The tables this uses (cgunigen.c, #included by the C) are in CgUnigen.cs.

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class CheapGlk
{
    internal static void GliPutcharUtf8(uint val, CFile fl)
    {
        if (val < 0x80)
        {
            fl.Putc((int)val);
        }
        else if (val < 0x800)
        {
            fl.Putc((int)(0xC0 | ((val & 0x7C0) >> 6)));
            fl.Putc((int)(0x80 | (val & 0x03F)));
        }
        else if (val < 0x10000)
        {
            fl.Putc((int)(0xE0 | ((val & 0xF000) >> 12)));
            fl.Putc((int)(0x80 | ((val & 0x0FC0) >> 6)));
            fl.Putc((int)(0x80 | (val & 0x003F)));
        }
        else if (val < 0x200000)
        {
            fl.Putc((int)(0xF0 | ((val & 0x1C0000) >> 18)));
            fl.Putc((int)(0x80 | ((val & 0x03F000) >> 12)));
            fl.Putc((int)(0x80 | ((val & 0x000FC0) >> 6)));
            fl.Putc((int)(0x80 | (val & 0x00003F)));
        }
        else
        {
            fl.Putc('?');
        }
    }

    /// <summary>Returns the number of bytes (actually) generated.</summary>
    internal static int GliEncodeUtf8(uint val, Ptr<byte> buf, int len)
    {
        var ptr = buf;
        var end = buf + len;

        if (val < 0x80)
        {
            if (ptr < end) { ptr.Value = (byte)val; ptr++; }
        }
        else if (val < 0x800)
        {
            if (ptr < end) { ptr.Value = (byte)(0xC0 | ((val & 0x7C0) >> 6)); ptr++; }
            if (ptr < end) { ptr.Value = (byte)(0x80 | (val & 0x03F)); ptr++; }
        }
        else if (val < 0x10000)
        {
            if (ptr < end) { ptr.Value = (byte)(0xE0 | ((val & 0xF000) >> 12)); ptr++; }
            if (ptr < end) { ptr.Value = (byte)(0x80 | ((val & 0x0FC0) >> 6)); ptr++; }
            if (ptr < end) { ptr.Value = (byte)(0x80 | (val & 0x003F)); ptr++; }
        }
        else if (val < 0x200000)
        {
            if (ptr < end) { ptr.Value = (byte)(0xF0 | ((val & 0x1C0000) >> 18)); ptr++; }
            if (ptr < end) { ptr.Value = (byte)(0x80 | ((val & 0x03F000) >> 12)); ptr++; }
            if (ptr < end) { ptr.Value = (byte)(0x80 | ((val & 0x000FC0) >> 6)); ptr++; }
            if (ptr < end) { ptr.Value = (byte)(0x80 | (val & 0x00003F)); ptr++; }
        }
        else
        {
            if (ptr < end) { ptr.Value = (byte)'?'; ptr++; }
        }

        return ptr - buf;
    }

    internal uint GliParseUtf8(Ptr<byte> buf, uint buflen, Ptr<uint> @out, uint outlen)
    {
        uint pos = 0;
        uint outpos = 0;
        uint res;
        uint val0, val1, val2, val3;

        while (outpos < outlen)
        {
            if (pos >= buflen)
                break;

            val0 = buf[(int)pos++];

            if (val0 < 0x80)
            {
                res = val0;
                @out[(int)outpos++] = res;
                continue;
            }

            if ((val0 & 0xe0) == 0xc0)
            {
                if (pos + 1 > buflen)
                {
                    GliStrictWarning("incomplete two-byte character");
                    break;
                }
                val1 = buf[(int)pos++];
                if ((val1 & 0xc0) != 0x80)
                {
                    GliStrictWarning("malformed two-byte character");
                    break;
                }
                res = (val0 & 0x1f) << 6;
                res |= val1 & 0x3f;
                @out[(int)outpos++] = res;
                continue;
            }

            if ((val0 & 0xf0) == 0xe0)
            {
                if (pos + 2 > buflen)
                {
                    GliStrictWarning("incomplete three-byte character");
                    break;
                }
                val1 = buf[(int)pos++];
                val2 = buf[(int)pos++];
                if ((val1 & 0xc0) != 0x80)
                {
                    GliStrictWarning("malformed three-byte character");
                    break;
                }
                if ((val2 & 0xc0) != 0x80)
                {
                    GliStrictWarning("malformed three-byte character");
                    break;
                }
                res = ((val0 & 0xf) << 12) & 0x0000f000;
                res |= ((val1 & 0x3f) << 6) & 0x00000fc0;
                res |= (val2 & 0x3f) & 0x0000003f;
                @out[(int)outpos++] = res;
                continue;
            }

            if ((val0 & 0xf0) == 0xf0)
            {
                if ((val0 & 0xf8) != 0xf0)
                {
                    GliStrictWarning("malformed four-byte character");
                    break;
                }
                if (pos + 3 > buflen)
                {
                    GliStrictWarning("incomplete four-byte character");
                    break;
                }
                val1 = buf[(int)pos++];
                val2 = buf[(int)pos++];
                val3 = buf[(int)pos++];
                if ((val1 & 0xc0) != 0x80)
                {
                    GliStrictWarning("malformed four-byte character");
                    break;
                }
                if ((val2 & 0xc0) != 0x80)
                {
                    GliStrictWarning("malformed four-byte character");
                    break;
                }
                if ((val3 & 0xc0) != 0x80)
                {
                    GliStrictWarning("malformed four-byte character");
                    break;
                }
                res = ((val0 & 0x7) << 18) & 0x1c0000;
                res |= ((val1 & 0x3f) << 12) & 0x03f000;
                res |= ((val2 & 0x3f) << 6) & 0x000fc0;
                res |= (val3 & 0x3f) & 0x00003f;
                @out[(int)outpos++] = res;
                continue;
            }

            GliStrictWarning("malformed character");
        }

        return outpos;
    }

    private const int CASE_UPPER = 0;
    private const int CASE_LOWER = 1;
    private const int CASE_TITLE = 2;
    private const int CASE_IDENT = 3;

    private const int COND_ALL = 0;
    private const int COND_LINESTART = 1;

    /// <summary>
    /// Apply a case change to the buffer. The len is the length of the buffer array;
    /// numchars is the number of characters originally in it. (This may be less than len.)
    /// The result will be clipped to fit len, but the return value will be the full number
    /// of characters that the converted string should have contained.
    /// </summary>
    private uint GliBufferChangeCase(Ptr<uint> buf, uint len, uint numchars, int destcase, int cond, int changerest)
    {
        uint ix, jx;
        Ptr<uint> outbuf;
        Ptr<uint> newoutbuf;
        uint outcount;
        int dest_block_rest, dest_block_first;
        int dest_spec_rest = 0, dest_spec_first = 0;

        switch (cond)
        {
            case COND_ALL:
                dest_spec_rest = destcase;
                dest_spec_first = destcase;
                break;
            case COND_LINESTART:
                if (changerest != 0)
                    dest_spec_rest = CASE_LOWER;
                else
                    dest_spec_rest = CASE_IDENT;
                dest_spec_first = destcase;
                break;
        }

        dest_block_rest = dest_spec_rest;
        if (dest_block_rest == CASE_TITLE)
            dest_block_rest = CASE_UPPER;
        dest_block_first = dest_spec_first;
        if (dest_block_first == CASE_TITLE)
            dest_block_first = CASE_UPPER;

        newoutbuf = default;
        outcount = 0;
        outbuf = buf;

        for (ix = 0; ix < numchars; ix++)
        {
            int target;
            bool isfirst;
            uint res;
            uint[]? special;
            int ptr;
            uint speccount;
            uint ch = buf[(int)ix];

            isfirst = ix == 0;

            target = isfirst ? dest_block_first : dest_block_rest;

            if (target == CASE_IDENT)
            {
                res = ch;
            }
            else
            {
                var block = GetCaseBlock(ch);
                if (block == null)
                    res = ch;
                else
                    res = block[(int)(ch & 0xFF) * 2 + target];
            }

            if (res != 0xFFFFFFFF || res == ch)
            {
                // simple case
                if (outcount < len)
                    outbuf[(int)outcount] = res;
                outcount++;
                continue;
            }

            target = isfirst ? dest_spec_first : dest_spec_rest;

            // complicated cases
            special = GetCaseSpecial(ch);
            if (special == null)
            {
                GliStrictWarning("inconsistency in cgunigen.c");
                continue;
            }
            ptr = (int)special[target];
            speccount = unigen_special_array[ptr++];

            if (speccount == 1)
            {
                // simple after all
                if (outcount < len)
                    outbuf[(int)outcount] = unigen_special_array[ptr];
                outcount++;
                continue;
            }

            // Now we have to allocate a new buffer, if we haven't already.
            if (newoutbuf.IsNull)
            {
                newoutbuf = new Ptr<uint>(new uint[len + 1]);
                if (outcount != 0)
                    Array.Copy(buf.Array!, buf.Offset, newoutbuf.Array!, 0, (int)outcount);
                outbuf = newoutbuf;
            }

            for (jx = 0; jx < speccount; jx++)
            {
                if (outcount < len)
                    outbuf[(int)outcount] = unigen_special_array[ptr + (int)jx];
                outcount++;
            }
        }

        if (!newoutbuf.IsNull)
        {
            uint finallen = outcount;
            if (finallen > len)
                finallen = len;
            if (finallen != 0)
                Array.Copy(newoutbuf.Array!, 0, buf.Array!, buf.Offset, (int)finallen);
        }

        return outcount;
    }

    public override uint BufferToLowerCaseUni(Ptr<uint> buf, uint len, uint numchars) =>
        GliBufferChangeCase(buf, len, numchars, CASE_LOWER, COND_ALL, 1);

    public override uint BufferToUpperCaseUni(Ptr<uint> buf, uint len, uint numchars) =>
        GliBufferChangeCase(buf, len, numchars, CASE_UPPER, COND_ALL, 1);

    public override uint BufferToTitleCaseUni(Ptr<uint> buf, uint len, uint numchars, uint lowerrest) =>
        GliBufferChangeCase(buf, len, numchars, CASE_TITLE, COND_LINESTART, lowerrest != 0 ? 1 : 0);

    /// <summary>
    /// This returns a new buffer (possibly longer), containing the decomposed form of the
    /// original buffer. On exit, numcharsref contains the size of the returned buffer.
    /// The original buffer is unchanged.
    /// </summary>
    private static uint[] GliBufferCanonDecomposeUni(Ptr<uint> buf, ref uint numcharsref)
    {
        // The algorithm for the canonical decomposition of a string: For each character,
        // look up the decomposition in the decomp table. Append the decomposition to the
        // buffer. Finally, sort every substring of the buffer which is made up of combining
        // characters (characters with a nonzero combining class).

        uint numchars = numcharsref;
        uint destsize = unchecked(numchars * 2 + 16);
        var dest = new uint[destsize];
        uint destlen = 0;
        uint ix, jx;
        bool anycombining = false;

        for (ix = 0; ix < numchars; ix++)
        {
            uint ch = buf[(int)ix];
            uint count, pos;

            if (CombiningClass(ch) != 0)
                anycombining = true;

            var block = GetDecompBlock(ch);
            if (block != null)
            {
                count = block[(int)(ch & 0xFF) * 2];
                pos = block[(int)(ch & 0xFF) * 2 + 1];
            }
            else
            {
                GetDecompSpecial(ch, out count, out pos);
            }

            if (count == 0)
            {
                // The simple case: this character doesn't decompose. Push it straight
                // into the destination.
                if (destlen >= destsize)
                {
                    destsize = destsize * 2;
                    Array.Resize(ref dest, (int)destsize);
                }
                dest[destlen] = ch;
                destlen++;
                continue;
            }

            // Assume that a character with a decomposition has a combining class somewhere
            // in there. Not always true, but it's simpler to assume it.
            anycombining = true;

            // We now append count characters to the buffer, reading from
            // unigen_decomp_data[pos] onwards. None of these characters are decomposable;
            // that was already recursively expanded when unigen_decomp_data was generated.

            if (destlen + count >= destsize)
            {
                // Okay, that wasn't enough. Expand more.
                destsize = destsize * 2 + count;
                Array.Resize(ref dest, (int)destsize);
            }
            for (jx = 0; jx < count; jx++)
            {
                dest[destlen] = unigen_decomp_data[pos + jx];
                destlen++;
            }
        }

        if (anycombining)
        {
            // Now we sort groups of combining characters. This should be a stable sort by
            // the combining-class number. We're lazy and nearly all groups are short, so
            // we'll just bubble-sort.
            uint grpstart, grpend, kx;
            ix = 0;
            while (ix < destlen)
            {
                if (CombiningClass(dest[ix]) == 0)
                {
                    ix++;
                    continue;
                }
                if (ix >= destlen)
                    break;
                grpstart = ix;
                while (ix < destlen && CombiningClass(dest[ix]) != 0)
                    ix++;
                grpend = ix;
                if (grpend - grpstart >= 2)
                {
                    // Sort this group.
                    for (jx = grpend - 1; jx > grpstart; jx--)
                    {
                        for (kx = grpstart; kx < jx; kx++)
                        {
                            if (CombiningClass(dest[kx]) > CombiningClass(dest[kx + 1]))
                            {
                                uint tmp = dest[kx];
                                dest[kx] = dest[kx + 1];
                                dest[kx + 1] = tmp;
                            }
                        }
                    }
                }
            }
        }

        numcharsref = destlen;
        return dest;
    }

    /// <summary>
    /// This composes characters in the given buffer, in place. It returns the number of
    /// characters in the result, which will be less than or equal to len.
    /// </summary>
    private static uint GliBufferCanonComposeUni(uint[] buf, uint len)
    {
        // This algorithm is lifted from the Java sample code at
        // <http://www.unicode.org/reports/tr15/Normalizer.html>. I apologize for the ugly.
        //
        // Roughly, pos is the position of the last base character; curch is that
        // character in progress; ix is the next character to write (which may fly ahead
        // of pos, as we encounter a string of combining chars); and jx is the position
        // that we're scanning. In the simplest case, jx and ix stay together, with pos one
        // behind.

        uint curch, newch, curclass, newclass, res;
        uint ix, jx, pos;

        if (len == 0)
            return 0;

        pos = 0;
        curch = buf[0];
        curclass = CombiningClass(curch);
        if (curclass != 0)
            curclass = 999; // just in case the first character is a combiner
        ix = 1;
        jx = ix;
        while (true)
        {
            if (jx >= len)
            {
                buf[pos] = curch;
                pos = ix;
                break;
            }
            newch = buf[jx];
            newclass = CombiningClass(newch);
            res = CheckComposition(curch, newch);
            if (res != 0 && (curclass == 0 || curclass < newclass))
            {
                curch = res;
                buf[pos] = curch;
            }
            else
            {
                if (newclass == 0)
                {
                    pos = ix;
                    curch = newch;
                }
                curclass = newclass;
                buf[ix] = newch;
                ix++;
            }
            jx++;
        }

        return pos;
    }

    public override uint BufferCanonDecomposeUni(Ptr<uint> buf, uint len, uint numchars)
    {
        var dest = GliBufferCanonDecomposeUni(buf, ref numchars);
        uint newlen;

        // Copy the data back.
        newlen = numchars;
        if (newlen > len)
            newlen = len;
        if (newlen != 0)
            Array.Copy(dest, 0, buf.Array!, buf.Offset, (int)newlen);

        return numchars;
    }

    public override uint BufferCanonNormalizeUni(Ptr<uint> buf, uint len, uint numchars)
    {
        uint newlen;
        var dest = GliBufferCanonDecomposeUni(buf, ref numchars);

        numchars = GliBufferCanonComposeUni(dest, numchars);

        // Copy the data back.
        newlen = numchars;
        if (newlen > len)
            newlen = len;
        if (newlen != 0)
            Array.Copy(dest, 0, buf.Array!, buf.Offset, (int)newlen);

        return numchars;
    }
}
#pragma warning restore CA1707
