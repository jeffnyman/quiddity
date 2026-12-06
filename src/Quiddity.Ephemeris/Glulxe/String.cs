// Ported from Glulxe 0.6.1: string.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // string.c: Glulxe string and text functions.

    internal uint IosysMode;
    internal uint IosysRock;

    // These constants are defined in the Glulx spec.
    internal const uint iosys_None = 0;
    internal const uint iosys_Filter = 1;
    internal const uint iosys_Glk = 2;

    internal const int CACHEBITS = 4;
    internal const int CACHESIZE = 1 << CACHEBITS;
    internal const int CACHEMASK = 15;

    /// <summary>
    /// <c>cacheblock_t</c>. The C union <c>u</c> becomes separate fields; only the one the
    /// block's type selects is ever read.
    /// </summary>
    internal sealed class CacheBlock
    {
        public int Depth; // 1 to 4
        public int Type;
        public CacheBlock[]? Branches;
        public byte Ch;
        public uint Uch;
        public uint Addr;
    }

    // The current string-decoding tables, broken out into a fast and easy-to-use form.
    // tablecache is a single block in C, passed to buildcache() by address as if it were
    // a list; here it is the only element of a one-element list.
    internal int TablecacheValid;
    internal readonly CacheBlock[] TablecacheList = [new CacheBlock()];
    internal CacheBlock Tablecache => TablecacheList[0];

    internal Action<uint>? GlkioUnicharHanPtr;

    internal void StreamGetIosys(out uint mode, out uint rock)
    {
        mode = IosysMode;
        rock = IosysRock;
    }

    private void StreamSetupUnichar()
    {
        // GLK_MODULE_UNICODE is defined.
        if (Glk.Gestalt(GlkConst.gestalt_Unicode, 0) != 0)
            GlkioUnicharHanPtr = Glk.PutCharUni;
        else
            GlkioUnicharHanPtr = GlkioUnicharNouniHan;
    }

    internal void StreamSetIosys(uint mode, uint rock)
    {
        switch (mode)
        {
            case iosys_Filter:
                StreamCharHandler = FilioCharHan;
                StreamUnicharHandler = FilioUnicharHan;
                break;
            case iosys_Glk:
                if (GlkioUnicharHanPtr is null)
                    StreamSetupUnichar();
                rock = 0;
                StreamCharHandler = Glk.PutChar;
                StreamUnicharHandler = GlkioUnicharHanPtr;
                break;
            default:
                // C: "default: mode = 0;" falls through into the iosys_None case (no-op I/O).
                if (mode != iosys_None)
                    mode = 0;
                rock = 0;
                StreamCharHandler = NopioCharHan;
                StreamUnicharHandler = NopioUnicharHan;
                break;
        }

        IosysMode = mode;
        IosysRock = rock;
    }

    private void NopioCharHan(byte ch)
    {
    }

    private void NopioUnicharHan(uint ch)
    {
    }

    private void FilioCharHan(byte ch)
    {
        uint val = ch;
        PushCallstub(0, 0);
        EnterFunction(IosysRock, 1, new Ptr<uint>([val]));
    }

    private void FilioUnicharHan(uint val)
    {
        PushCallstub(0, 0);
        EnterFunction(IosysRock, 1, new Ptr<uint>([val]));
    }

    private void GlkioUnicharNouniHan(uint val)
    {
        // Only used if the Glk library has no Unicode functions.
        if (val > 0xFF)
            val = '?';
        Glk.PutChar((byte)val);
    }

    /// <summary><c>stream_num()</c>: write a signed integer to the current output stream.</summary>
    internal void StreamNum(int val, int inmiddle, int charnum)
    {
        int ix = 0;
        int res, jx;
        var buf = new byte[16];
        uint ival;

        if (val == 0)
        {
            buf[ix] = (byte)'0';
            ix++;
        }
        else
        {
            if (val < 0)
                ival = unchecked(0u - (uint)val);
            else
                ival = (uint)val;

            while (ival != 0)
            {
                buf[ix] = (byte)((ival % 10) + '0');
                ix++;
                ival /= 10;
            }

            if (val < 0)
            {
                buf[ix] = (byte)'-';
                ix++;
            }
        }

        switch (IosysMode)
        {
            case iosys_Glk:
                ix -= charnum;
                while (ix > 0)
                {
                    ix--;
                    Glk.PutChar(buf[ix]);
                }
                break;

            case iosys_Filter:
                if (inmiddle == 0)
                {
                    PushCallstub(0x11, 0);
                    inmiddle = 1;
                }
                if (charnum < ix)
                {
                    ival = (uint)(buf[(ix - 1) - charnum] & 0xFF);
                    Pc = unchecked((uint)val);
                    PushCallstub(0x12, (uint)(charnum + 1));
                    EnterFunction(IosysRock, 1, new Ptr<uint>([ival]));
                    return;
                }
                break;

            default:
                break;
        }

        if (inmiddle != 0)
        {
            res = (int)PopCallstubString(out jx);
            if (res != 0)
                FatalErrorHandler("String-on-string call stub while printing number.", null, 0, 0);
        }
    }

    /// <summary>
    /// <c>stream_string()</c>: write a Glulx string object to the current output stream.
    /// inmiddle is zero if we are beginning a new string, or nonzero if restarting one
    /// (E0/E1/E2, as appropriate for the string type).
    /// </summary>
    internal void StreamString(uint addr, int inmiddle, int bitnum)
    {
        int ch;
        int type;
        bool alldone = false;
        bool substring = inmiddle != 0;
        uint ival;

        if (addr == 0)
            FatalErrorHandler("Called stream_string with null address.", null, 0, 0);

        while (!alldone)
        {
            if (inmiddle == 0)
            {
                type = (int)Mem1(addr);
                if (type == 0xE2)
                    addr += 4;
                else
                    addr++;
                bitnum = 0;
            }
            else
            {
                type = inmiddle;
            }

            if (type == 0xE1)
            {
                if (TablecacheValid != 0)
                {
                    int bits, numbits;
                    bool readahead;
                    uint tmpaddr;
                    CacheBlock[] cablist;
                    int done = 0;

                    // bitnum is already set right
                    bits = (int)Mem1(addr);
                    if (bitnum != 0)
                        bits >>= bitnum;
                    numbits = 8 - bitnum;
                    readahead = false;

                    if (Tablecache.Type != 0)
                    {
                        // This is a bit of a cheat. If the top-level block is not a branch,
                        // then it must be a string-terminator -- otherwise the string would
                        // be an infinite repetition of that block. We check for this case
                        // and bail immediately.
                        done = 1;
                    }

                    cablist = Tablecache.Branches!;
                    while (done == 0)
                    {
                        CacheBlock cab;

                        if (numbits < CACHEBITS)
                        {
                            // readahead is certainly false
                            int newbyte = (int)Mem1(addr + 1);
                            bits |= newbyte << numbits;
                            numbits += 8;
                            readahead = true;
                        }

                        cab = cablist[bits & CACHEMASK];
                        numbits -= cab.Depth;
                        bits >>= cab.Depth;
                        bitnum += cab.Depth;
                        if (bitnum >= 8)
                        {
                            addr += 1;
                            bitnum -= 8;
                            if (readahead)
                            {
                                readahead = false;
                            }
                            else
                            {
                                int newbyte = (int)Mem1(addr);
                                bits |= newbyte << numbits;
                                numbits += 8;
                            }
                        }

                        switch (cab.Type)
                        {
                            case 0x00: // non-leaf node
                                cablist = cab.Branches!;
                                break;
                            case 0x01: // string terminator
                                done = 1;
                                break;
                            case 0x02: // single character
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        Glk.PutChar(cab.Ch);
                                        break;
                                    case iosys_Filter:
                                        ival = (uint)(cab.Ch & 0xFF);
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        EnterFunction(IosysRock, 1, new Ptr<uint>([ival]));
                                        return;
                                }
                                cablist = Tablecache.Branches!;
                                break;
                            case 0x04: // single Unicode character
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        GlkioUnicharHanPtr!(cab.Uch);
                                        break;
                                    case iosys_Filter:
                                        ival = cab.Uch;
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        EnterFunction(IosysRock, 1, new Ptr<uint>([ival]));
                                        return;
                                }
                                cablist = Tablecache.Branches!;
                                break;
                            case 0x03: // C string
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        for (tmpaddr = cab.Addr; (ch = (int)Mem1(tmpaddr)) != '\0'; tmpaddr++)
                                            Glk.PutChar((byte)ch);
                                        cablist = Tablecache.Branches!;
                                        break;
                                    case iosys_Filter:
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        inmiddle = 0xE0;
                                        addr = cab.Addr;
                                        done = 2;
                                        break;
                                    default:
                                        cablist = Tablecache.Branches!;
                                        break;
                                }
                                break;
                            case 0x05: // C Unicode string
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        for (tmpaddr = cab.Addr; (ival = Mem4(tmpaddr)) != 0; tmpaddr += 4)
                                            GlkioUnicharHanPtr!(ival);
                                        cablist = Tablecache.Branches!;
                                        break;
                                    case iosys_Filter:
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        inmiddle = 0xE2;
                                        addr = cab.Addr;
                                        done = 2;
                                        break;
                                    default:
                                        cablist = Tablecache.Branches!;
                                        break;
                                }
                                break;
                            case 0x08:
                            case 0x09:
                            case 0x0A:
                            case 0x0B:
                                {
                                    uint oaddr;
                                    int otype;
                                    oaddr = cab.Addr;
                                    if (cab.Type >= 0x09)
                                        oaddr = Mem4(oaddr);
                                    if (cab.Type == 0x0B)
                                        oaddr = Mem4(oaddr);
                                    otype = (int)Mem1(oaddr);
                                    if (!substring)
                                    {
                                        PushCallstub(0x11, 0);
                                        substring = true;
                                    }
                                    if (otype >= 0xE0 && otype <= 0xFF)
                                    {
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        inmiddle = 0;
                                        addr = oaddr;
                                        done = 2;
                                    }
                                    else if (otype >= 0xC0 && otype <= 0xDF)
                                    {
                                        uint argc;
                                        Ptr<uint> argv;
                                        if (cab.Type == 0x0A || cab.Type == 0x0B)
                                        {
                                            argc = Mem4(cab.Addr + 4);
                                            argv = PopArguments(argc, cab.Addr + 8);
                                        }
                                        else
                                        {
                                            argc = 0;
                                            argv = Ptr<uint>.Null;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        EnterFunction(oaddr, argc, argv);
                                        return;
                                    }
                                    else
                                    {
                                        FatalErrorHandler("Unknown object while decoding string indirect reference.", null, 0, 0);
                                    }
                                }
                                break;
                            default:
                                FatalErrorHandler("Unknown entity in string decoding (cached).", null, 0, 0);
                                break;
                        }
                    }
                    if (done > 1)
                    {
                        continue; // restart the top-level loop
                    }
                }
                else
                {
                    // tablecache not valid
                    uint node;
                    int byteval; // "byte" in the C
                    int nodetype;
                    int done = 0;

                    if (Stringtable == 0)
                        FatalErrorHandler("Attempted to print a compressed string with no table set.", null, 0, 0);
                    // bitnum is already set right
                    byteval = (int)Mem1(addr);
                    if (bitnum != 0)
                        byteval >>= bitnum;
                    node = Mem4(Stringtable + 8);
                    while (done == 0)
                    {
                        nodetype = (int)Mem1(node);
                        node++;
                        switch (nodetype)
                        {
                            case 0x00: // non-leaf node
                                if ((byteval & 1) != 0)
                                    node = Mem4(node + 4);
                                else
                                    node = Mem4(node + 0);
                                if (bitnum == 7)
                                {
                                    bitnum = 0;
                                    addr++;
                                    byteval = (int)Mem1(addr);
                                }
                                else
                                {
                                    bitnum++;
                                    byteval >>= 1;
                                }
                                break;
                            case 0x01: // string terminator
                                done = 1;
                                break;
                            case 0x02: // single character
                                ch = (int)Mem1(node);
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        Glk.PutChar((byte)ch);
                                        break;
                                    case iosys_Filter:
                                        ival = (uint)(ch & 0xFF);
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        EnterFunction(IosysRock, 1, new Ptr<uint>([ival]));
                                        return;
                                }
                                node = Mem4(Stringtable + 8);
                                break;
                            case 0x04: // single Unicode character
                                ival = Mem4(node);
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        GlkioUnicharHanPtr!(ival);
                                        break;
                                    case iosys_Filter:
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        EnterFunction(IosysRock, 1, new Ptr<uint>([ival]));
                                        return;
                                }
                                node = Mem4(Stringtable + 8);
                                break;
                            case 0x03: // C string
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        for (; (ch = (int)Mem1(node)) != '\0'; node++)
                                            Glk.PutChar((byte)ch);
                                        node = Mem4(Stringtable + 8);
                                        break;
                                    case iosys_Filter:
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        inmiddle = 0xE0;
                                        addr = node;
                                        done = 2;
                                        break;
                                    default:
                                        node = Mem4(Stringtable + 8);
                                        break;
                                }
                                break;
                            case 0x05: // C Unicode string
                                switch (IosysMode)
                                {
                                    case iosys_Glk:
                                        for (; (ival = Mem4(node)) != 0; node += 4)
                                            GlkioUnicharHanPtr!(ival);
                                        node = Mem4(Stringtable + 8);
                                        break;
                                    case iosys_Filter:
                                        if (!substring)
                                        {
                                            PushCallstub(0x11, 0);
                                            substring = true;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        inmiddle = 0xE2;
                                        addr = node;
                                        done = 2;
                                        break;
                                    default:
                                        node = Mem4(Stringtable + 8);
                                        break;
                                }
                                break;
                            case 0x08:
                            case 0x09:
                            case 0x0A:
                            case 0x0B:
                                {
                                    uint oaddr;
                                    int otype;
                                    oaddr = Mem4(node);
                                    if (nodetype == 0x09 || nodetype == 0x0B)
                                        oaddr = Mem4(oaddr);
                                    otype = (int)Mem1(oaddr);
                                    if (!substring)
                                    {
                                        PushCallstub(0x11, 0);
                                        substring = true;
                                    }
                                    if (otype >= 0xE0 && otype <= 0xFF)
                                    {
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        inmiddle = 0;
                                        addr = oaddr;
                                        done = 2;
                                    }
                                    else if (otype >= 0xC0 && otype <= 0xDF)
                                    {
                                        uint argc;
                                        Ptr<uint> argv;
                                        if (nodetype == 0x0A || nodetype == 0x0B)
                                        {
                                            argc = Mem4(node + 4);
                                            argv = PopArguments(argc, node + 8);
                                        }
                                        else
                                        {
                                            argc = 0;
                                            argv = Ptr<uint>.Null;
                                        }
                                        Pc = addr;
                                        PushCallstub(0x10, (uint)bitnum);
                                        EnterFunction(oaddr, argc, argv);
                                        return;
                                    }
                                    else
                                    {
                                        FatalErrorHandler("Unknown object while decoding string indirect reference.", null, 0, 0);
                                    }
                                }
                                break;
                            default:
                                FatalErrorHandler("Unknown entity in string decoding.", null, 0, 0);
                                break;
                        }
                    }
                    if (done > 1)
                    {
                        continue; // restart the top-level loop
                    }
                }
            }
            else if (type == 0xE0)
            {
                switch (IosysMode)
                {
                    case iosys_Glk:
                        while (true)
                        {
                            ch = (int)Mem1(addr);
                            addr++;
                            if (ch == '\0')
                                break;
                            Glk.PutChar((byte)ch);
                        }
                        break;
                    case iosys_Filter:
                        if (!substring)
                        {
                            PushCallstub(0x11, 0);
                            substring = true;
                        }
                        ch = (int)Mem1(addr);
                        addr++;
                        if (ch != '\0')
                        {
                            ival = (uint)(ch & 0xFF);
                            Pc = addr;
                            PushCallstub(0x13, 0);
                            EnterFunction(IosysRock, 1, new Ptr<uint>([ival]));
                            return;
                        }
                        break;
                }
            }
            else if (type == 0xE2)
            {
                switch (IosysMode)
                {
                    case iosys_Glk:
                        while (true)
                        {
                            ival = Mem4(addr);
                            addr += 4;
                            if (ival == 0)
                                break;
                            GlkioUnicharHanPtr!(ival);
                        }
                        break;
                    case iosys_Filter:
                        if (!substring)
                        {
                            PushCallstub(0x11, 0);
                            substring = true;
                        }
                        ival = Mem4(addr);
                        addr += 4;
                        if (ival != 0)
                        {
                            Pc = addr;
                            PushCallstub(0x14, 0);
                            EnterFunction(IosysRock, 1, new Ptr<uint>([ival]));
                            return;
                        }
                        break;
                }
            }
            else if (type >= 0xE0 && type <= 0xFF)
            {
                FatalErrorHandler("Attempt to print unknown type of string.", null, 0, 0);
            }
            else
            {
                FatalErrorHandler("Attempt to print non-string.", null, 0, 0);
            }

            if (!substring)
            {
                // Just get straight out.
                alldone = true;
            }
            else
            {
                // Pop a stub and see what's to be done.
                addr = PopCallstubString(out bitnum);
                if (addr == 0)
                {
                    alldone = true;
                }
                else
                {
                    inmiddle = 0xE1;
                }
            }
        }
    }

    /// <summary><c>stream_get_table()</c>: get the current table address.</summary>
    internal uint StreamGetTable()
    {
        return Stringtable;
    }

    /// <summary><c>stream_set_table()</c>: set the current table address, and rebuild the decoding cache.</summary>
    internal void StreamSetTable(uint addr)
    {
        if (Stringtable == addr)
            return;

        // Drop cache.
        if (TablecacheValid != 0)
        {
            if (Tablecache.Type == 0)
                Dropcache(Tablecache.Branches!);
            Tablecache.Branches = null;
            TablecacheValid = 0;
        }

        Stringtable = addr;

        if (Stringtable != 0)
        {
            // Build cache. We can only do this if the table is entirely in ROM.
            uint tablelen = Mem4(Stringtable);
            uint rootaddr = Mem4(Stringtable + 8);
            bool cacheStringtable = Stringtable + tablelen <= Ramstart;
            if (cacheStringtable)
            {
                Buildcache(TablecacheList, rootaddr, CACHEBITS, 0, 0);
                TablecacheValid = 1;
            }
        }
    }

    private void Buildcache(CacheBlock[] cablist, uint nodeaddr, int depth, int mask, int recdepth)
    {
        int ix, type;

        // This gets up to 24 in large games, so I think 48 is a generous maximum.
        if (recdepth >= 48)
            FatalErrorHandler("Apparent infinite recursion in buildcache", null, 0, 0);

        type = (int)Mem1(nodeaddr);

        if (type == 0 && depth == CACHEBITS)
        {
            // C mallocs the list uninitialized; every entry is written by a well-formed table.
            var list = new CacheBlock[CACHESIZE];
            for (ix = 0; ix < CACHESIZE; ix++)
                list[ix] = new CacheBlock();
            Buildcache(list, nodeaddr, 0, 0, recdepth + 1);
            CacheBlock cab0 = cablist[mask];
            cab0.Type = 0;
            cab0.Depth = CACHEBITS;
            cab0.Branches = list;
            return;
        }

        if (type == 0)
        {
            uint leftaddr = Mem4(nodeaddr + 1);
            uint rightaddr = Mem4(nodeaddr + 5);
            Buildcache(cablist, leftaddr, depth + 1, mask, recdepth + 1);
            Buildcache(cablist, rightaddr, depth + 1, mask | (1 << depth), recdepth + 1);
            return;
        }

        // Leaf node.
        nodeaddr++;
        for (ix = mask; ix < CACHESIZE; ix += 1 << depth)
        {
            CacheBlock cab = cablist[ix];
            cab.Type = type;
            cab.Depth = depth;
            switch (type)
            {
                case 0x02:
                    cab.Ch = (byte)Mem1(nodeaddr);
                    break;
                case 0x04:
                    cab.Uch = Mem4(nodeaddr);
                    break;
                case 0x03:
                case 0x05:
                case 0x0A:
                case 0x0B:
                    cab.Addr = nodeaddr;
                    break;
                case 0x08:
                case 0x09:
                    cab.Addr = Mem4(nodeaddr);
                    break;
            }
        }
    }

    // dumpcache() is compiled out (#if 0) upstream and is not ported.

    private static void Dropcache(CacheBlock[] cablist)
    {
        for (int ix = 0; ix < CACHESIZE; ix++)
        {
            CacheBlock cab = cablist[ix];
            if (cab.Type == 0)
            {
                Dropcache(cab.Branches!);
                cab.Branches = null;
            }
        }
        // glulx_free(cablist): left to the garbage collector.
    }

    // This misbehaves if a Glk function has more than one S argument.

    internal const int STATIC_TEMP_BUFSIZE = 127;

    internal readonly byte[] TempBuf = new byte[STATIC_TEMP_BUFSIZE + 1];

    /// <summary>
    /// The C reuses <c>temp_buf</c> as a <c>glui32</c> array for ustrings; here that is a
    /// separate array of the same size in bytes (so a Glk call with both an S and a U
    /// argument, which the C would garble, does not).
    /// </summary>
    internal readonly uint[] TempUbuf = new uint[(STATIC_TEMP_BUFSIZE + 1) / 4];

    internal Ptr<byte> MakeTempString(uint addr)
    {
        int ix, len;
        uint addr2;
        Ptr<byte> res;

        if (Mem1(addr) != 0xE0)
            FatalErrorHandler("String argument to a Glk call must be unencoded.", null, 0, 0);
        addr++;

        for (addr2 = addr; Mem1(addr2) != 0; addr2++) { }
        len = (int)(addr2 - addr);
        if (len < STATIC_TEMP_BUFSIZE)
            res = new Ptr<byte>(TempBuf);
        else
            res = new Ptr<byte>(GlulxMalloc((uint)(len + 1)));

        for (ix = 0, addr2 = addr; ix < len; ix++, addr2++)
            res[ix] = (byte)Mem1(addr2);
        res[len] = 0;

        return res;
    }

    internal Ptr<uint> MakeTempUstring(uint addr)
    {
        int ix, len;
        uint addr2;
        Ptr<uint> res;

        if (Mem1(addr) != 0xE2)
            FatalErrorHandler("Ustring argument to a Glk call must be unencoded.", null, 0, 0);
        addr += 4;

        for (addr2 = addr; Mem4(addr2) != 0; addr2 += 4) { }
        len = (int)((addr2 - addr) / 4);
        if ((len + 1) * 4 < STATIC_TEMP_BUFSIZE)
            res = new Ptr<uint>(TempUbuf);
        else
            res = new Ptr<uint>(GlulxMalloc<uint>((uint)(len + 1)));

        for (ix = 0, addr2 = addr; ix < len; ix++, addr2 += 4)
            res[ix] = Mem4(addr2);
        res[len] = 0;

        return res;
    }

    internal void FreeTempString(Ptr<byte> str)
    {
        if (!str.IsNull && str.Array != TempBuf)
            GlulxFree(str.Array);
    }

    internal void FreeTempUstring(Ptr<uint> str)
    {
        if (!str.IsNull && str.Array != TempUbuf)
            GlulxFree(str.Array);
    }
}
#pragma warning restore CA1707
