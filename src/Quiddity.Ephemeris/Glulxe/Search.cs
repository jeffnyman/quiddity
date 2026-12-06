// Ported from Glulxe 0.6.1: search.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // search.c: Glulxe code for built-in search opcodes.

    internal const uint serop_KeyIndirect = 0x01;
    internal const uint serop_ZeroKeyTerminates = 0x02;
    internal const uint serop_ReturnIndex = 0x04;

    // In general, these search functions look through a bunch of structures in memory,
    // searching for one whose key (a fixed-size sequence of bytes within the structure)
    // matches a given key. The result can indicate a particular structure within the
    // bunch, or it can be NULL ("not found".)
    //
    // KeyIndirect: the key argument is the address of an array of keysize bytes;
    // otherwise the key argument holds the key itself (keysize must be 1, 2, or 4),
    // big-endian in its lower bytes.
    // ZeroKeyTerminates: the search stops (returning NULL) at a struct whose key is all
    // zeroes; a key-match takes precedence over the zero-match.
    // ReturnIndex: return the array index of the matching struct, or -1 for NULL,
    // instead of its address, or 0 for NULL.

    /// <summary>
    /// <c>linear_search()</c>: search an array of numstructs structures of structsize bytes
    /// from start, in order. numstructs may be -1 (0xFFFFFFFF) for no upper limit.
    /// </summary>
    internal uint LinearSearch(uint key, uint keysize, uint start, uint structsize, uint numstructs,
        uint keyoffset, uint options)
    {
        var keybuf = new byte[4];
        uint count;
        uint ix;
        bool retindex = (options & serop_ReturnIndex) != 0;
        bool zeroterm = (options & serop_ZeroKeyTerminates) != 0;

        Fetchkey(keybuf, key, keysize, options);

        for (count = 0; count < numstructs; count++, start += structsize)
        {
            bool match = true;
            if (keysize <= 4)
            {
                for (ix = 0; match && ix < keysize; ix++)
                {
                    if (Mem1(start + keyoffset + ix) != keybuf[ix])
                        match = false;
                }
            }
            else
            {
                for (ix = 0; match && ix < keysize; ix++)
                {
                    if (Mem1(start + keyoffset + ix) != Mem1(key + ix))
                        match = false;
                }
            }

            if (match)
            {
                if (retindex)
                    return count;
                else
                    return start;
            }

            if (zeroterm)
            {
                match = true;
                for (ix = 0; match && ix < keysize; ix++)
                {
                    if (Mem1(start + keyoffset + ix) != 0)
                        match = false;
                }
                if (match)
                    break;
            }
        }

        if (retindex)
            return unchecked((uint)-1);
        else
            return 0;
    }

    /// <summary>
    /// <c>binary_search()</c>: as above, but the structs must be in forward order of their
    /// keys (each key a multibyte unsigned integer), with no duplicates; numstructs must be
    /// exact.
    /// </summary>
    internal uint BinarySearch(uint key, uint keysize, uint start, uint structsize, uint numstructs,
        uint keyoffset, uint options)
    {
        var keybuf = new byte[4];
        byte byte1, byte2;
        uint top, bot, val, addr;
        uint ix;
        bool retindex = (options & serop_ReturnIndex) != 0;

        Fetchkey(keybuf, key, keysize, options);

        bot = 0;
        top = numstructs;
        while (bot < top)
        {
            int cmp = 0;
            val = (top + bot) / 2;
            addr = start + val * structsize;

            if (keysize <= 4)
            {
                for (ix = 0; cmp == 0 && ix < keysize; ix++)
                {
                    byte1 = (byte)Mem1(addr + keyoffset + ix);
                    byte2 = keybuf[ix];
                    if (byte1 < byte2)
                        cmp = -1;
                    else if (byte1 > byte2)
                        cmp = 1;
                }
            }
            else
            {
                for (ix = 0; cmp == 0 && ix < keysize; ix++)
                {
                    byte1 = (byte)Mem1(addr + keyoffset + ix);
                    byte2 = (byte)Mem1(key + ix);
                    if (byte1 < byte2)
                        cmp = -1;
                    else if (byte1 > byte2)
                        cmp = 1;
                }
            }

            if (cmp == 0)
            {
                if (retindex)
                    return val;
                else
                    return addr;
            }

            if (cmp < 0)
                bot = val + 1;
            else
                top = val;
        }

        if (retindex)
            return unchecked((uint)-1);
        else
            return 0;
    }

    /// <summary>
    /// <c>linked_search()</c>: the structures are linked by a four-byte address field at
    /// nextoffset in each; zero ends the list.
    /// </summary>
    internal uint LinkedSearch(uint key, uint keysize, uint start, uint keyoffset, uint nextoffset, uint options)
    {
        var keybuf = new byte[4];
        uint ix;
        uint val;
        bool zeroterm = (options & serop_ZeroKeyTerminates) != 0;

        Fetchkey(keybuf, key, keysize, options);

        while (start != 0)
        {
            bool match = true;
            if (keysize <= 4)
            {
                for (ix = 0; match && ix < keysize; ix++)
                {
                    if (Mem1(start + keyoffset + ix) != keybuf[ix])
                        match = false;
                }
            }
            else
            {
                for (ix = 0; match && ix < keysize; ix++)
                {
                    if (Mem1(start + keyoffset + ix) != Mem1(key + ix))
                        match = false;
                }
            }

            if (match)
                return start;

            if (zeroterm)
            {
                match = true;
                for (ix = 0; match && ix < keysize; ix++)
                {
                    if (Mem1(start + keyoffset + ix) != 0)
                        match = false;
                }
                if (match)
                    break;
            }

            val = start + nextoffset;
            start = Mem4(val);
        }

        return 0;
    }

    /// <summary>
    /// <c>fetchkey()</c>: massage the key into a form that's easier to handle. On return,
    /// the key is in keybuf if keysize &lt;= 4; otherwise, it is in memory.
    /// </summary>
    private void Fetchkey(byte[] keybuf, uint key, uint keysize, uint options)
    {
        if ((options & serop_KeyIndirect) != 0)
        {
            if (keysize <= 4)
            {
                for (uint ix = 0; ix < keysize; ix++)
                    keybuf[ix] = (byte)Mem1(key + ix);
            }
        }
        else
        {
            switch (keysize)
            {
                case 4:
                    Write4(new Ptr<byte>(keybuf), key);
                    break;
                case 2:
                    Write2(new Ptr<byte>(keybuf), key);
                    break;
                case 1:
                    Write1(new Ptr<byte>(keybuf), key);
                    break;
                default:
                    FatalErrorHandler("Direct search key must hold one, two, or four bytes.", null, 0, 0);
                    break;
            }
        }
    }
}
#pragma warning restore CA1707
