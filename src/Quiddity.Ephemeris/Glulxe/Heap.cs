// Ported from Glulxe 0.6.1: heap.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // heap.c: Glulxe code related to the dynamic allocation heap.

    /// <summary><c>heapblock_t</c>.</summary>
    internal sealed class HeapBlock
    {
        public uint Addr;
        public uint Len;
        public int Isfree;
        public HeapBlock? Next;
        public HeapBlock? Prev;
    }

    internal uint HeapStart; // zero for inactive heap
    internal int AllocCount;

    // The heap_head/heap_tail is a doubly-linked list of blocks, both free and allocated.
    // It is kept in address order. It should be complete -- that is, the first block
    // starts at heap_start, and each block ends at the beginning of the next block, until
    // the last one, which ends at endmem. (Heap_start is never the same as end_mem; if
    // there is no heap space, then the heap is inactive and heap_start is zero.) Adjacent
    // free blocks may be merged at heap_alloc() time.
    internal HeapBlock? HeapHead;
    internal HeapBlock? HeapTail;

    /// <summary>
    /// <c>heap_clear()</c>: set the heap state to inactive, and free the block lists. This
    /// is called when the game starts or restarts.
    /// </summary>
    internal void HeapClear()
    {
        while (HeapHead is not null)
        {
            HeapBlock blo = HeapHead;
            HeapHead = blo.Next;
            blo.Next = null;
            blo.Prev = null;
        }
        HeapTail = null;

        if (HeapStart != 0)
        {
            uint res = ChangeMemsize(HeapStart, 1);
            if (res != 0)
                FatalErrorHandler("Unable to revert memory size when deactivating heap.", null, 1, unchecked((int)HeapStart));
        }

        HeapStart = 0;
        AllocCount = 0;
    }

    /// <summary><c>heap_is_active()</c>: returns whether the heap is active.</summary>
    internal int HeapIsActive()
    {
        return HeapStart != 0 ? 1 : 0;
    }

    /// <summary><c>heap_get_start()</c>: the start address of the heap, or 0 if the heap is not active.</summary>
    internal uint HeapGetStart()
    {
        return HeapStart;
    }

    /// <summary>
    /// <c>heap_alloc()</c>: allocate a block. If necessary, activate the heap and/or extend
    /// memory. Returns the memory address of the block, or 0 if the operation failed.
    /// (FIXED_MEMSIZE is not defined.)
    /// </summary>
    internal uint HeapAlloc(uint len)
    {
        HeapBlock? blo, newblo;

        if (len <= 0)
            FatalErrorHandler("Heap allocation length must be positive.", null, 0, 0);

        blo = HeapHead;
        while (blo is not null)
        {
            if (blo.Isfree != 0 && blo.Len >= len)
                break;

            if (blo.Isfree == 0)
            {
                blo = blo.Next;
                continue;
            }

            if (blo.Next is null || blo.Next.Isfree == 0)
            {
                blo = blo.Next;
                continue;
            }

            // This is a free block, but the next block in the list is also free, so we
            // "advance" by merging rather than by going to blo->next.
            newblo = blo.Next;
            blo.Len += newblo.Len;
            if (newblo.Next is not null)
            {
                blo.Next = newblo.Next;
                newblo.Next.Prev = blo;
            }
            else
            {
                blo.Next = null;
                HeapTail = blo;
            }
            newblo.Next = null;
            newblo.Prev = null;
        }

        if (blo is null)
        {
            // No free area is visible on the list. Try extending memory. How much? Double
            // the heap size, or by 256 bytes, or by the memory length requested --
            // whichever is greatest.
            uint res;
            uint extension;
            uint oldendmem = Endmem;

            extension = 0;
            if (HeapStart != 0)
                extension = Endmem - HeapStart;
            if (extension < len)
                extension = len;
            if (extension < 256)
                extension = 256;
            // And it must be rounded up to a multiple of 256.
            extension = (extension + 0xFF) & ~0xFFu;

            res = ChangeMemsize(Endmem + extension, 1);
            if (res != 0)
                return 0;

            // If we just started the heap, note that.
            if (HeapStart == 0)
                HeapStart = oldendmem;

            if (HeapTail is not null && HeapTail.Isfree != 0)
            {
                // Append the new space to the last block.
                blo = HeapTail;
                blo.Len += extension;
            }
            else
            {
                // Append the new space to the block list, as a new block.
                newblo = new HeapBlock
                {
                    Addr = oldendmem,
                    Len = extension,
                    Isfree = 1,
                    Next = null,
                    Prev = null,
                };

                if (HeapTail is null)
                {
                    HeapHead = newblo;
                    HeapTail = newblo;
                }
                else
                {
                    blo = HeapTail;
                    HeapTail = newblo;
                    blo.Next = newblo;
                    newblo.Prev = blo;
                }

                blo = newblo;
            }

            // and continue forwards, using this new block (blo).
        }

        // Something strange happened.
        if (blo is null || blo.Isfree == 0 || blo.Len < len)
            return 0;

        // We now have a free block of size len or longer.

        if (blo.Len == len)
        {
            blo.Isfree = 0;
        }
        else
        {
            newblo = new HeapBlock
            {
                Isfree = 1,
                Addr = blo.Addr + len,
                Len = blo.Len - len,
            };
            blo.Len = len;
            blo.Isfree = 0;
            newblo.Next = blo.Next;
            if (newblo.Next is not null)
                newblo.Next.Prev = newblo;
            newblo.Prev = blo;
            blo.Next = newblo;
            if (HeapTail == blo)
                HeapTail = newblo;
        }

        AllocCount++;
        return blo.Addr;
    }

    /// <summary><c>heap_free()</c>: free a heap block. If necessary, deactivate the heap.</summary>
    internal void HeapFree(uint addr)
    {
        HeapBlock? blo;

        for (blo = HeapHead; blo is not null; blo = blo.Next)
        {
            if (blo.Addr == addr)
                break;
        }
        if (blo is null || blo.Isfree != 0)
        {
            FatalErrorHandler("Attempt to free unallocated address from heap.", null, 1, unchecked((int)addr));
            return; // not reached: fatal errors do not return
        }

        blo.Isfree = 1;
        AllocCount--;
        if (AllocCount <= 0)
            HeapClear();
    }

    /// <summary>
    /// <c>heap_get_summary()</c>: create an array of words, in the VM serialization format
    /// (heap_start, alloc_count, then the address and length of each allocated block, in
    /// address order). If the heap is inactive, store NULL. Return 0 for success.
    /// </summary>
    internal int HeapGetSummary(out uint valcount, out Ptr<uint> summary)
    {
        uint[] arr;
        uint len, pos;
        HeapBlock? blo;

        valcount = 0;
        summary = Ptr<uint>.Null;

        if (HeapStart == 0)
            return 0;

        len = unchecked((uint)(2 + 2 * AllocCount));
        arr = GlulxMalloc<uint>(len);

        pos = 0;
        arr[pos++] = HeapStart;
        arr[pos++] = unchecked((uint)AllocCount);

        for (blo = HeapHead; blo is not null; blo = blo.Next)
        {
            if (blo.Isfree != 0)
                continue;
            // The C writes past the end of the array here if the count is wrong, before
            // the check below; this port fails the check instead.
            if (pos + 2 > len)
            {
                pos += 2;
                continue;
            }
            arr[pos++] = blo.Addr;
            arr[pos++] = blo.Len;
        }

        if (pos != len)
            FatalErrorHandler("Wrong number of active blocks in heap", null, 0, 0);

        valcount = len;
        summary = new Ptr<uint>(arr);
        return 0;
    }

    /// <summary>
    /// <c>heap_apply_summary()</c>: given an array of words in the above format, set up the
    /// heap to contain it. The caller must ensure that the blocks are in address order.
    /// When this is called, the heap must be inactive. Return 0 for success.
    /// </summary>
    internal int HeapApplySummary(uint valcount, Ptr<uint> summary)
    {
        uint lx, jx, lastend;

        if (HeapStart != 0)
            FatalErrorHandler("Heap active when heap_apply_summary called", null, 0, 0);

        if (valcount == 0 || summary.IsNull)
            return 0;
        if (valcount == 2 && summary[0] == 0 && summary[1] == 0)
            return 0;

        lx = 0;
        HeapStart = summary[(int)lx++];
        AllocCount = unchecked((int)summary[(int)lx++]);

        for (jx = lx; jx + 2 < valcount; jx += 2)
        {
            if (summary[(int)jx] >= summary[(int)(jx + 2)])
                FatalErrorHandler("Heap block summary is out of order.", null, 0, 0);
        }

        lastend = HeapStart;

        while (lx < valcount || lastend < Endmem)
        {
            var blo = new HeapBlock();

            if (lx >= valcount)
            {
                blo.Addr = lastend;
                blo.Len = Endmem - lastend;
                blo.Isfree = 1;
            }
            else
            {
                if (lastend < summary[(int)lx])
                {
                    blo.Addr = lastend;
                    blo.Len = summary[(int)lx] - lastend;
                    blo.Isfree = 1;
                }
                else
                {
                    blo.Addr = summary[(int)lx++];
                    blo.Len = summary[(int)lx++];
                    blo.Isfree = 0;
                }
            }

            blo.Prev = null;
            blo.Next = null;

            if (HeapHead is null)
            {
                HeapHead = blo;
                HeapTail = blo;
            }
            else
            {
                HeapTail!.Next = blo;
                blo.Prev = HeapTail;
                HeapTail = blo;
            }

            lastend = blo.Addr + blo.Len;
        }

        return 0;
    }

    /// <summary>
    /// <c>heap_sanity_check()</c>: declared in glulxe.h but compiled out (#if 0) upstream,
    /// along with heap_dump(); a no-op here.
    /// </summary>
    internal void HeapSanityCheck()
    {
    }
}
#pragma warning restore CA1707
