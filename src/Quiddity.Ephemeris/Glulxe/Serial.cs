// Ported from Glulxe 0.6.1: serial.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Buffers.Binary;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // serial.c: Glulxe code for saving and restoring the VM state. SERIALIZE_CACHE_RAM is on.

    /// <summary>
    /// <c>dest_t</c>: this structure allows us to write either to a Glk stream or to a
    /// dynamically-allocated memory chunk.
    /// </summary>
    private sealed class Dest
    {
        public int Ismem;

        // If it's a Glk stream:
        public GlkStream? Str;

        // If it's a block of memory:
        public byte[]? Ptr;
        public uint Pos;
        public uint Size;
    }

    private static uint IFFID(char c1, char c2, char c3, char c4) =>
        ((uint)c1 << 24) | ((uint)c2 << 16) | ((uint)c3 << 8) | c4;

    /// <summary>
    /// <c>max_undo_level</c>: this can be adjusted before startup by platform-specific
    /// startup code -- that is, preference code.
    /// </summary>
    internal int MaxUndoLevel = 8;

    internal int UndoChainSize;
    internal int UndoChainNum;
    internal byte[]?[]? UndoChain;

    /// <summary>A copy of RAM (ramstart to endmem) as it exists in the game file.</summary>
    internal byte[]? Ramcache;

    /// <summary><c>init_serial()</c>: set up the undo chain and anything else that needs to be set up.</summary>
    internal int InitSerial()
    {
        UndoChainNum = 0;
        UndoChainSize = 0;
        UndoChain = null;
        if (MaxUndoLevel > 0)
        {
            UndoChainSize = MaxUndoLevel;
            UndoChain = new byte[]?[UndoChainSize];
        }

        // SERIALIZE_CACHE_RAM
        {
            uint len = Endmem - Ramstart;
            uint res;
            // (The C allocates sizeof(unsigned char *) * len bytes; only len are used.)
            Ramcache = GlulxMalloc(len);
            Glk.StreamSetPosition(Gamefile, unchecked((int)(GamefileStart + Ramstart)), GlkConst.seekmode_Start);
            res = Glk.GetBufferStream(Gamefile, new Ptr<byte>(Ramcache), len);
            if (res != len)
                return 0;
        }

        return 1;
    }

    /// <summary><c>final_serial()</c>: clean up memory when the VM shuts down.</summary>
    internal void FinalSerial()
    {
        if (UndoChain is not null)
        {
            for (int ix = 0; ix < UndoChainNum; ix++)
                UndoChain[ix] = null;
        }
        UndoChain = null;
        UndoChainSize = 0;
        UndoChainNum = 0;

        Ramcache = null;
    }

    /// <summary>
    /// <c>perform_saveundo()</c>: add a state pointer to the undo chain. This returns 0 on
    /// success, 1 on failure.
    /// </summary>
    internal uint PerformSaveundo()
    {
        var dest = new Dest();
        uint res;
        uint memstart = 0, memlen = 0, heapstart = 0, heaplen = 0, stackstart = 0, stacklen = 0;

        // The format for undo-saves is simpler than for saves on disk. We just have a
        // memory chunk, a heap chunk, and a stack chunk, in that order. We skip the IFF
        // chunk headers (although the size fields are still there.) We also don't bother
        // with IFF's 16-bit alignment.

        if (UndoChainSize == 0)
            return 1;

        dest.Ismem = 1;
        dest.Size = 0;
        dest.Pos = 0;
        dest.Ptr = null;
        dest.Str = null;

        res = 0;
        if (res == 0)
            res = (uint)WriteLong(dest, 0); // space for chunk length
        if (res == 0)
        {
            memstart = dest.Pos;
            res = WriteMemstate(dest);
            memlen = dest.Pos - memstart;
        }
        if (res == 0)
            res = (uint)WriteLong(dest, 0); // space for chunk length
        if (res == 0)
        {
            heapstart = dest.Pos;
            res = WriteHeapstate(dest, 0);
            heaplen = dest.Pos - heapstart;
        }
        if (res == 0)
            res = (uint)WriteLong(dest, 0); // space for chunk length
        if (res == 0)
        {
            stackstart = dest.Pos;
            res = WriteStackstate(dest, 0);
            stacklen = dest.Pos - stackstart;
        }

        if (res == 0)
        {
            // Trim it down to the perfect size. (dest.size is not updated, as in the C;
            // the writes below all fall within the trimmed block.)
            dest.Ptr = GlulxRealloc(dest.Ptr, dest.Pos);
        }
        if (res == 0)
            res = (uint)RepositionWrite(dest, memstart - 4);
        if (res == 0)
            res = (uint)WriteLong(dest, memlen);
        if (res == 0)
            res = (uint)RepositionWrite(dest, heapstart - 4);
        if (res == 0)
            res = (uint)WriteLong(dest, heaplen);
        if (res == 0)
            res = (uint)RepositionWrite(dest, stackstart - 4);
        if (res == 0)
            res = (uint)WriteLong(dest, stacklen);

        if (res == 0)
        {
            // It worked.
            if (UndoChainNum >= UndoChainSize)
                UndoChain![UndoChainNum - 1] = null;
            if (UndoChainSize > 1)
                Array.Copy(UndoChain!, 0, UndoChain!, 1, UndoChainSize - 1);
            UndoChain![0] = dest.Ptr;
            if (UndoChainNum < UndoChainSize)
                UndoChainNum += 1;
            dest.Ptr = null;
        }
        else
        {
            // It didn't work.
            dest.Ptr = null;
        }

        return res;
    }

    /// <summary>
    /// <c>perform_restoreundo()</c>: pull a state pointer from the undo chain. This returns
    /// 0 on success, 1 on failure. Note that if it succeeds, the frameptr, localsbase, and
    /// valstackbase registers are invalid; they must be rebuilt from the stack.
    /// </summary>
    internal uint PerformRestoreundo()
    {
        var dest = new Dest();
        uint res, val;
        uint heapsumlen = 0;
        Ptr<uint> heapsumarr = Ptr<uint>.Null;

        if (UndoChainSize == 0 || UndoChainNum == 0)
            return 1;

        dest.Ismem = 1;
        dest.Size = 0;
        dest.Pos = 0;
        dest.Ptr = UndoChain![0];
        dest.Str = null;

        val = 0;
        res = 0;
        if (res == 0)
            res = (uint)ReadLong(dest, out val);
        if (res == 0)
            res = ReadMemstate(dest, val);
        if (res == 0)
            res = (uint)ReadLong(dest, out val);
        if (res == 0)
            res = ReadHeapstate(dest, val, 0, out heapsumlen, out heapsumarr);
        if (res == 0)
            res = (uint)ReadLong(dest, out val);
        if (res == 0)
            res = ReadStackstate(dest, val, 0);
        // ### really, many of the failure modes of those calls ought to cause fatal
        // errors. The stack or main memory may be damaged now.

        if (res == 0)
        {
            if (!heapsumarr.IsNull)
                res = (uint)HeapApplySummary(heapsumlen, heapsumarr);
        }

        if (res == 0)
        {
            // It worked.
            if (UndoChainSize > 1)
                Array.Copy(UndoChain, 1, UndoChain, 0, UndoChainSize - 1);
            UndoChainNum -= 1;
            dest.Ptr = null;
        }
        else
        {
            // It didn't work.
            dest.Ptr = null;
        }

        return res;
    }

    /// <summary><c>has_undo()</c>: return 0 if an undo state is available, 1 if not.</summary>
    internal uint HasUndo()
    {
        if (UndoChainSize == 0 || UndoChainNum == 0)
            return 1;
        return 0;
    }

    /// <summary><c>discard_undo()</c>: drop the most recent undo state, if there are any.</summary>
    internal void DiscardUndo()
    {
        if (UndoChainSize == 0 || UndoChainNum == 0)
            return;

        if (UndoChainSize > 1)
            Array.Copy(UndoChain!, 1, UndoChain!, 0, UndoChainSize - 1);
        UndoChainNum -= 1;
    }

    /// <summary>
    /// <c>perform_save()</c>: write the state to the output stream. This returns 0 on
    /// success, 1 on failure.
    /// </summary>
    internal uint PerformSave(GlkStream? str)
    {
        var dest = new Dest();
        int ix;
        uint res, val;
        uint memstart = 0, memlen = 0, stackstart = 0, stacklen = 0, heapstart = 0, heaplen = 0;
        uint filestart = 0, filelen = 0;

        StreamGetIosys(out val, out _);
        if (val != 2)
        {
            // Not using the Glk I/O system, so bail. This function only knows how to
            // write to a Glk stream.
            FatalErrorHandler("Streams are only available in Glk I/O system.", null, 0, 0);
        }

        if (str is null)
            return 1;

        dest.Ismem = 0;
        dest.Size = 0;
        dest.Pos = 0;
        dest.Ptr = null;
        dest.Str = str;

        res = 0;

        // Quetzal header.
        if (res == 0)
            res = (uint)WriteLong(dest, IFFID('F', 'O', 'R', 'M'));
        if (res == 0)
        {
            res = (uint)WriteLong(dest, 0); // space for file length
            filestart = dest.Pos;
        }

        if (res == 0)
            res = (uint)WriteLong(dest, IFFID('I', 'F', 'Z', 'S')); // ### ?

        // Header chunk. This is the first 128 bytes of memory.
        if (res == 0)
            res = (uint)WriteLong(dest, IFFID('I', 'F', 'h', 'd'));
        if (res == 0)
            res = (uint)WriteLong(dest, 128);
        for (ix = 0; res == 0 && ix < 128; ix++)
            res = (uint)WriteByte(dest, (byte)Mem1((uint)ix));
        // Always even, so no padding necessary.

        // Memory chunk.
        if (res == 0)
            res = (uint)WriteLong(dest, IFFID('C', 'M', 'e', 'm'));
        if (res == 0)
            res = (uint)WriteLong(dest, 0); // space for chunk length
        if (res == 0)
        {
            memstart = dest.Pos;
            res = WriteMemstate(dest);
            memlen = dest.Pos - memstart;
        }
        if (res == 0 && (memlen & 1) != 0)
            res = (uint)WriteByte(dest, 0);

        // Heap chunk.
        if (res == 0)
            res = (uint)WriteLong(dest, IFFID('M', 'A', 'l', 'l'));
        if (res == 0)
            res = (uint)WriteLong(dest, 0); // space for chunk length
        if (res == 0)
        {
            heapstart = dest.Pos;
            res = WriteHeapstate(dest, 1);
            heaplen = dest.Pos - heapstart;
        }
        // Always even, so no padding necessary.

        // Stack chunk.
        if (res == 0)
            res = (uint)WriteLong(dest, IFFID('S', 't', 'k', 's'));
        if (res == 0)
            res = (uint)WriteLong(dest, 0); // space for chunk length
        if (res == 0)
        {
            stackstart = dest.Pos;
            res = WriteStackstate(dest, 1);
            stacklen = dest.Pos - stackstart;
        }
        if (res == 0 && (stacklen & 1) != 0)
            res = (uint)WriteByte(dest, 0);

        filelen = dest.Pos - filestart;

        // Okay, fill in all the lengths.
        if (res == 0)
            res = (uint)RepositionWrite(dest, memstart - 4);
        if (res == 0)
            res = (uint)WriteLong(dest, memlen);
        if (res == 0)
            res = (uint)RepositionWrite(dest, heapstart - 4);
        if (res == 0)
            res = (uint)WriteLong(dest, heaplen);
        if (res == 0)
            res = (uint)RepositionWrite(dest, stackstart - 4);
        if (res == 0)
            res = (uint)WriteLong(dest, stacklen);
        if (res == 0)
            res = (uint)RepositionWrite(dest, filestart - 4);
        if (res == 0)
            res = (uint)WriteLong(dest, filelen);

        // All done.

        return res;
    }

    /// <summary>
    /// <c>perform_restore()</c>: pull a state pointer from a stream. This returns 0 on
    /// success, 1 on failure. Note that if it succeeds, the frameptr, localsbase, and
    /// valstackbase registers are invalid; they must be rebuilt from the stack. If
    /// fromshell is true, the restore is being invoked by the library shell (an
    /// autorestore of some kind).
    /// </summary>
    internal uint PerformRestore(GlkStream? str, int fromshell)
    {
        var dest = new Dest();
        int ix;
        uint lx, res, val;
        uint filestart = 0, filelen = 0;
        uint heapsumlen = 0;
        Ptr<uint> heapsumarr = Ptr<uint>.Null;

        StreamGetIosys(out val, out _);
        if (val != 2 && fromshell == 0)
        {
            // Not using the Glk I/O system, so bail. This function only knows how to read
            // from a Glk stream. (But in the autorestore case, iosys hasn't been set yet,
            // so ignore this test.)
            FatalErrorHandler("Streams are only available in Glk I/O system.", null, 0, 0);
        }

        if (str is null)
            return 1;

        dest.Ismem = 0;
        dest.Size = 0;
        dest.Pos = 0;
        dest.Ptr = null;
        dest.Str = str;

        res = 0;

        // ### the format errors checked below should send error messages to the current
        // stream.

        if (res == 0)
            res = (uint)ReadLong(dest, out val);
        if (res == 0 && val != IFFID('F', 'O', 'R', 'M'))
        {
            // ### bad header
            return 1;
        }
        if (res == 0)
            res = (uint)ReadLong(dest, out filelen);
        filestart = dest.Pos;

        if (res == 0)
            res = (uint)ReadLong(dest, out val);
        if (res == 0 && val != IFFID('I', 'F', 'Z', 'S'))
        {
            // ### bad header
            return 1;
        }

        while (res == 0 && dest.Pos < filestart + filelen)
        {
            // Read a chunk and deal with it.
            uint chunktype = 0, chunkstart = 0, chunklen = 0;
            byte dummy;

            if (res == 0)
                res = (uint)ReadLong(dest, out chunktype);
            if (res == 0)
                res = (uint)ReadLong(dest, out chunklen);
            chunkstart = dest.Pos;

            if (chunktype == IFFID('I', 'F', 'h', 'd'))
            {
                for (ix = 0; res == 0 && ix < 128; ix++)
                {
                    res = (uint)ReadByte(dest, out dummy);
                    if (res == 0 && Mem1((uint)ix) != dummy)
                    {
                        // ### non-matching header
                        return 1;
                    }
                }
            }
            else if (chunktype == IFFID('C', 'M', 'e', 'm'))
            {
                res = ReadMemstate(dest, chunklen);
            }
            else if (chunktype == IFFID('M', 'A', 'l', 'l'))
            {
                res = ReadHeapstate(dest, chunklen, 1, out heapsumlen, out heapsumarr);
            }
            else if (chunktype == IFFID('S', 't', 'k', 's'))
            {
                res = ReadStackstate(dest, chunklen, 1);
            }
            else
            {
                // Unknown chunk type. Skip it.
                for (lx = 0; res == 0 && lx < chunklen; lx++)
                    res = (uint)ReadByte(dest, out dummy);
            }

            if (chunkstart + chunklen != dest.Pos)
            {
                // ### funny chunk length
                return 1;
            }

            if ((chunklen & 1) != 0)
            {
                if (res == 0)
                    res = (uint)ReadByte(dest, out dummy);
            }
        }

        if (res == 0)
        {
            if (!heapsumarr.IsNull)
            {
                // The summary might have come from any interpreter, so it could be out of
                // order. We'll sort it.
                GlulxSort(heapsumarr + 2, unchecked((int)((heapsumlen - 2) / 2)), 2, SortHeapSummary);
                res = (uint)HeapApplySummary(heapsumlen, heapsumarr);
            }
        }

        if (res != 0)
            return 1;

        return 0;
    }

    private int RepositionWrite(Dest dest, uint pos)
    {
        if (dest.Ismem != 0)
        {
            dest.Pos = pos;
        }
        else
        {
            Glk.StreamSetPosition(dest.Str, unchecked((int)pos), GlkConst.seekmode_Start);
            dest.Pos = pos;
        }

        return 0;
    }

    private int WriteBuffer(Dest dest, Ptr<byte> ptr, uint len)
    {
        if (dest.Ismem != 0)
        {
            if (dest.Pos + len > dest.Size)
            {
                dest.Size = dest.Pos + len + 1024;
                if (dest.Ptr is null)
                    dest.Ptr = GlulxMalloc(dest.Size);
                else
                    dest.Ptr = GlulxRealloc(dest.Ptr, dest.Size);
            }
            Array.Copy(ptr.Array!, ptr.Offset, dest.Ptr!, (int)dest.Pos, (int)len);
        }
        else
        {
            Glk.PutBufferStream(dest.Str, ptr, len);
        }

        dest.Pos += len;

        return 0;
    }

    private int ReadBuffer(Dest dest, Ptr<byte> ptr, uint len)
    {
        uint newlen;

        if (dest.Ismem != 0)
        {
            Array.Copy(dest.Ptr!, (int)dest.Pos, ptr.Array!, ptr.Offset, (int)len);
        }
        else
        {
            newlen = Glk.GetBufferStream(dest.Str, ptr, len);
            if (newlen != len)
                return 1;
        }

        dest.Pos += len;

        return 0;
    }

    private int WriteLong(Dest dest, uint val)
    {
        var buf = new byte[4];
        Write4(new Ptr<byte>(buf), val);
        return WriteBuffer(dest, new Ptr<byte>(buf), 4);
    }

    private int WriteShort(Dest dest, ushort val)
    {
        var buf = new byte[2];
        Write2(new Ptr<byte>(buf), val);
        return WriteBuffer(dest, new Ptr<byte>(buf), 2);
    }

    private int WriteByte(Dest dest, byte val)
    {
        return WriteBuffer(dest, new Ptr<byte>([val]), 1);
    }

    private int ReadLong(Dest dest, out uint val)
    {
        var buf = new byte[4];
        int res = ReadBuffer(dest, new Ptr<byte>(buf), 4);
        // The C leaves *val unchanged on failure; every caller then ignores it.
        val = 0;
        if (res != 0)
            return res;
        val = Read4(new Ptr<byte>(buf));
        return 0;
    }

    private int ReadByte(Dest dest, out byte val)
    {
        var buf = new byte[1];
        int res = ReadBuffer(dest, new Ptr<byte>(buf), 1);
        val = buf[0];
        return res;
    }

    private uint WriteMemstate(Dest dest)
    {
        uint res, pos;
        int val;
        int runlen;
        byte ch;
        uint cachepos;

        res = (uint)WriteLong(dest, Endmem);
        if (res != 0)
            return res;

        runlen = 0;
        cachepos = 0;

        for (pos = Ramstart; pos < Endmem; pos++)
        {
            ch = (byte)Mem1(pos);
            if (pos < Endgamefile)
            {
                val = Ramcache![cachepos];
                cachepos++;
                ch ^= (byte)val;
            }
            if (ch == 0)
            {
                runlen++;
            }
            else
            {
                // Write any run we've got.
                while (runlen != 0)
                {
                    if (runlen >= 0x100)
                        val = 0x100;
                    else
                        val = runlen;
                    res = (uint)WriteByte(dest, 0);
                    if (res != 0)
                        return res;
                    res = (uint)WriteByte(dest, (byte)(val - 1));
                    if (res != 0)
                        return res;
                    runlen -= val;
                }
                // Write the byte we got.
                res = (uint)WriteByte(dest, ch);
                if (res != 0)
                    return res;
            }
        }
        // It's possible we've got a run left over, but we don't write it.

        return 0;
    }

    private uint ReadMemstate(Dest dest, uint chunklen)
    {
        uint chunkend = dest.Pos + chunklen;
        uint newlen;
        uint res, pos;
        int val;
        int runlen;
        byte ch, ch2;
        uint cachepos;

        HeapClear();

        res = (uint)ReadLong(dest, out newlen);
        if (res != 0)
            return res;

        res = ChangeMemsize(newlen, 0);
        if (res != 0)
            return res;

        runlen = 0;
        cachepos = 0;

        for (pos = Ramstart; pos < Endmem; pos++)
        {
            if (pos < Endgamefile)
            {
                val = Ramcache![cachepos];
                cachepos++;
                ch = (byte)val;
            }
            else
            {
                ch = 0;
            }

            if (dest.Pos >= chunkend)
            {
                // we're into the final, unstored run.
            }
            else if (runlen != 0)
            {
                runlen--;
            }
            else
            {
                res = (uint)ReadByte(dest, out ch2);
                if (res != 0)
                    return res;
                if (ch2 == 0)
                {
                    res = (uint)ReadByte(dest, out ch2);
                    if (res != 0)
                        return res;
                    runlen = ch2;
                }
                else
                {
                    ch ^= ch2;
                }
            }

            if (pos >= Protectstart && pos < Protectend)
                continue;

            MemW1(pos, ch);
        }

        return 0;
    }

    private uint WriteHeapstate(Dest dest, int portable)
    {
        uint res;
        uint sumlen;
        Ptr<uint> sumarray;

        res = (uint)HeapGetSummary(out sumlen, out sumarray);
        if (res != 0)
            return res;

        if (sumarray.IsNull)
            return 0; // no heap

        res = WriteHeapstateSub(sumlen, sumarray, dest, portable);

        return res;
    }

    private uint WriteHeapstateSub(uint sumlen, Ptr<uint> sumarray, Dest dest, int portable)
    {
        uint res, lx;

        // If we're storing for the purpose of undo, we don't need to do any byte-swapping,
        // because the result will only be used by this session. (The C writes the words
        // in native, little-endian, order.)
        if (portable == 0)
        {
            var bytes = new byte[sumlen * 4];
            for (lx = 0; lx < sumlen; lx++)
                BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan((int)(lx * 4), 4), sumarray[(int)lx]);
            res = (uint)WriteBuffer(dest, new Ptr<byte>(bytes), sumlen * 4);
            if (res != 0)
                return res;
            return 0;
        }

        for (lx = 0; lx < sumlen; lx++)
        {
            res = (uint)WriteLong(dest, sumarray[(int)lx]);
            if (res != 0)
                return res;
        }

        return 0;
    }

    private static int SortHeapSummary(Ptr<uint> p1, Ptr<uint> p2)
    {
        uint v1 = p1.Value;
        uint v2 = p2.Value;

        if (v1 < v2)
            return -1;
        if (v1 > v2)
            return 1;
        return 0;
    }

    private uint ReadHeapstate(Dest dest, uint chunklen, int portable, out uint sumlen, out Ptr<uint> summary)
    {
        uint res, count, lx;
        uint[] arr;

        sumlen = 0;
        summary = Ptr<uint>.Null;

        if (chunklen == 0)
            return 0; // no heap

        if (portable == 0)
        {
            count = chunklen / 4;

            // The C reads the bytes straight into the glui32 array (native order).
            var bytes = new byte[chunklen];
            res = (uint)ReadBuffer(dest, new Ptr<byte>(bytes), chunklen);
            if (res != 0)
                return res;
            arr = GlulxMalloc<uint>(count);
            for (lx = 0; lx < count; lx++)
                arr[lx] = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan((int)(lx * 4), 4));

            sumlen = count;
            summary = new Ptr<uint>(arr);

            return 0;
        }

        count = chunklen / 4;

        arr = GlulxMalloc<uint>(count);

        for (lx = 0; lx < count; lx++)
        {
            res = (uint)ReadLong(dest, out arr[lx]);
            if (res != 0)
                return res;
        }

        sumlen = count;
        summary = new Ptr<uint>(arr);

        return 0;
    }

    private uint WriteStackstate(Dest dest, int portable)
    {
        uint res;
        uint lx;
        uint lastframe;

        // If we're storing for the purpose of undo, we don't need to do any byte-swapping,
        // because the result will only be used by this session.
        if (portable == 0)
        {
            res = (uint)WriteBuffer(dest, new Ptr<byte>(Stack), Stackptr);
            if (res != 0)
                return res;
            return 0;
        }

        // Write a portable stack image. To do this, we have to write stack frames in
        // order, bottom to top. Remember that the last word of every stack frame is a
        // pointer to the beginning of that stack frame. (This includes the last frame,
        // because the save opcode pushes on a call stub before it calls perform_save().)

        lastframe = unchecked((uint)-1);
        while (true)
        {
            uint frameend, frm, frm2, frm3;
            byte loctype, loccount;
            uint numlocals, frlen, locpos;

            // Find the next stack frame (after the one in lastframe). Sadly, this requires
            // searching the stack from the top down. We have to do this for *every* frame,
            // which takes N^2 time overall. But save routines usually aren't nested very
            // deep.
            for (frm = Stackptr, frameend = Stackptr;
                 frm != 0 && (frm2 = Stk4(frm - 4)) != lastframe;
                 frameend = frm, frm = frm2)
            {
            }

            // Write out the frame.
            frm2 = frm;

            frlen = Stk4(frm2);
            frm2 += 4;
            res = (uint)WriteLong(dest, frlen);
            if (res != 0)
                return res;
            locpos = Stk4(frm2);
            frm2 += 4;
            res = (uint)WriteLong(dest, locpos);
            if (res != 0)
                return res;

            frm3 = frm2;

            numlocals = 0;
            while (true)
            {
                loctype = (byte)Stk1(frm2);
                frm2 += 1;
                loccount = (byte)Stk1(frm2);
                frm2 += 1;

                res = (uint)WriteByte(dest, loctype);
                if (res != 0)
                    return res;
                res = (uint)WriteByte(dest, loccount);
                if (res != 0)
                    return res;

                if (loctype == 0 && loccount == 0)
                    break;

                numlocals++;
            }

            if ((numlocals & 1) == 0)
            {
                res = (uint)WriteByte(dest, 0);
                if (res != 0)
                    return res;
                res = (uint)WriteByte(dest, 0);
                if (res != 0)
                    return res;
                frm2 += 2;
            }

            if (frm2 != frm + locpos)
                FatalErrorHandler("Inconsistent stack frame during save.", null, 0, 0);

            // Write out the locals.
            for (lx = 0; lx < numlocals; lx++)
            {
                loctype = (byte)Stk1(frm3);
                frm3 += 1;
                loccount = (byte)Stk1(frm3);
                frm3 += 1;

                if (loctype == 0 && loccount == 0)
                    break;

                // Put in up to 0, 1, or 3 bytes of padding, depending on loctype.
                while ((frm2 & unchecked((uint)(loctype - 1))) != 0)
                {
                    res = (uint)WriteByte(dest, 0);
                    if (res != 0)
                        return res;
                    frm2 += 1;
                }

                // Put in this set of locals. (loccount is an unsigned char: a count of 0
                // wraps around to 255, as in the C.)
                switch (loctype)
                {
                    case 1:
                        do
                        {
                            res = (uint)WriteByte(dest, (byte)Stk1(frm2));
                            if (res != 0)
                                return res;
                            frm2 += 1;
                            loccount--;
                        } while (loccount != 0);
                        break;

                    case 2:
                        do
                        {
                            res = (uint)WriteShort(dest, (ushort)Stk2(frm2));
                            if (res != 0)
                                return res;
                            frm2 += 2;
                            loccount--;
                        } while (loccount != 0);
                        break;

                    case 4:
                        do
                        {
                            res = (uint)WriteLong(dest, Stk4(frm2));
                            if (res != 0)
                                return res;
                            frm2 += 4;
                            loccount--;
                        } while (loccount != 0);
                        break;
                }
            }

            if (frm2 != frm + frlen)
                FatalErrorHandler("Inconsistent stack frame during save.", null, 0, 0);

            while (frm2 < frameend)
            {
                res = (uint)WriteLong(dest, Stk4(frm2));
                if (res != 0)
                    return res;
                frm2 += 4;
            }

            // Go on to the next frame.
            if (frameend == Stackptr)
                break; // All done.
            lastframe = frm;
        }

        return 0;
    }

    private uint ReadStackstate(Dest dest, uint chunklen, int portable)
    {
        uint res;
        uint frameend, frm, frm2, frm3, locpos, frlen, numlocals;

        if (chunklen > Stacksize)
            return 1;

        Stackptr = chunklen;
        Frameptr = 0;
        Valstackbase = 0;
        Localsbase = 0;

        if (portable == 0)
        {
            res = (uint)ReadBuffer(dest, new Ptr<byte>(Stack), Stackptr);
            if (res != 0)
                return res;
            return 0;
        }

        // This isn't going to be pleasant; we're going to read the data in as a block,
        // and then convert it in-place.
        res = (uint)ReadBuffer(dest, new Ptr<byte>(Stack), Stackptr);
        if (res != 0)
            return res;

        frameend = Stackptr;
        while (frameend != 0)
        {
            // Read the beginning-of-frame pointer. Remember, right now, the whole frame is
            // stored big-endian. So we have to read with the Read*() macros, and then write
            // with the StkW*() macros.
            frm = Read4(new Ptr<byte>(Stack, (int)(frameend - 4)));

            frm2 = frm;

            frlen = Read4(new Ptr<byte>(Stack, (int)frm2));
            StkW4(frm2, frlen);
            frm2 += 4;
            locpos = Read4(new Ptr<byte>(Stack, (int)frm2));
            StkW4(frm2, locpos);
            frm2 += 4;

            // The locals-format list is in bytes, so we don't have to convert it.
            frm3 = frm2;
            frm2 = frm + locpos;

            numlocals = 0;

            while (true)
            {
                byte loctype, loccount;
                loctype = Read1(new Ptr<byte>(Stack, (int)frm3));
                frm3 += 1;
                loccount = Read1(new Ptr<byte>(Stack, (int)frm3));
                frm3 += 1;

                if (loctype == 0 && loccount == 0)
                    break;

                // Skip up to 0, 1, or 3 bytes of padding, depending on loctype.
                while ((frm2 & unchecked((uint)(loctype - 1))) != 0)
                {
                    StkW1(frm2, 0);
                    frm2++;
                }

                // Convert this set of locals.
                switch (loctype)
                {
                    case 1:
                        do
                        {
                            // Don't need to convert bytes.
                            frm2 += 1;
                            loccount--;
                        } while (loccount != 0);
                        break;

                    case 2:
                        do
                        {
                            ushort loc = Read2(new Ptr<byte>(Stack, (int)frm2));
                            StkW2(frm2, loc);
                            frm2 += 2;
                            loccount--;
                        } while (loccount != 0);
                        break;

                    case 4:
                        do
                        {
                            uint loc = Read4(new Ptr<byte>(Stack, (int)frm2));
                            StkW4(frm2, loc);
                            frm2 += 4;
                            loccount--;
                        } while (loccount != 0);
                        break;
                }

                numlocals++;
            }

            if ((numlocals & 1) == 0)
            {
                StkW1(frm3, 0);
                frm3++;
                StkW1(frm3, 0);
                frm3++;
            }

            if (frm3 != frm + locpos)
                return 1;

            while ((frm2 & 3) != 0)
            {
                StkW1(frm2, 0);
                frm2++;
            }

            if (frm2 != frm + frlen)
                return 1;

            // Now, the values pushed on the stack after the call frame itself. This
            // includes the stub.
            while (frm2 < frameend)
            {
                uint loc = Read4(new Ptr<byte>(Stack, (int)frm2));
                StkW4(frm2, loc);
                frm2 += 4;
            }

            frameend = frm;
        }

        return 0;
    }

    internal uint PerformVerify()
    {
        uint len, checksum, newlen;
        var buf = new byte[4];
        uint val, newsum, ix;

        len = GamefileLen;
        checksum = 0;

        if (len < 256 || (len & 0xFF) != 0)
            return 1;

        Glk.StreamSetPosition(Gamefile, unchecked((int)GamefileStart), GlkConst.seekmode_Start);
        newsum = 0;

        // Read the header
        for (ix = 0; ix < 9; ix++)
        {
            newlen = Glk.GetBufferStream(Gamefile, new Ptr<byte>(buf), 4);
            if (newlen != 4)
                return 1;
            val = Read4(new Ptr<byte>(buf));
            if (ix == 3)
            {
                if (len != val)
                    return 1;
            }
            if (ix == 8)
                checksum = val;
            else
                newsum += val;
        }

        // Read everything else
        for (; ix < len / 4; ix++)
        {
            newlen = Glk.GetBufferStream(Gamefile, new Ptr<byte>(buf), 4);
            if (newlen != 4)
                return 1;
            val = Read4(new Ptr<byte>(buf));
            newsum += val;
        }

        if (newsum != checksum)
            return 1;

        return 0;
    }
}
#pragma warning restore CA1707
