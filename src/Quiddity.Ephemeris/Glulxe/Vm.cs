// Ported from Glulxe 0.6.1: vm.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

// Code related to the VM overall. The memory blocks and registers vm.c defines are the
// fields declared in Glulxe.cs.
public sealed partial class Glulxe
{
    /// <summary>
    /// <c>setup_vm()</c>: read in the game file and build the machine, allocating all the
    /// memory necessary.
    /// </summary>
    internal void SetupVm()
    {
        var buf = new byte[4 * 7];
        uint res;

        Pc = 0; // Clear this, so that error messages are cleaner.
        Prevpc = 0;

        // Read in all the size constants from the game file header.

        StreamCharHandler = null;
        StreamUnicharHandler = null;

        Glk.StreamSetPosition(Gamefile, (int)(GamefileStart + 8), GlkConst.seekmode_Start);
        res = Glk.GetBufferStream(Gamefile, new Ptr<byte>(buf), 4 * 7);
        if (res != 4 * 7)
        {
            FatalError("The game file header is too short.");
        }

        var p = new Ptr<byte>(buf);
        Ramstart = Read4(p + 0);
        Endgamefile = Read4(p + 4);
        Origendmem = Read4(p + 8);
        Stacksize = Read4(p + 12);
        Startfuncaddr = Read4(p + 16);
        Origstringtable = Read4(p + 20);
        Checksum = Read4(p + 24);

        // Set the protection range to (0, 0), meaning "off".
        Protectstart = 0;
        Protectend = 0;

        // Do a few sanity checks.

        if ((Ramstart & 0xFF) != 0
            || (Endgamefile & 0xFF) != 0
            || (Origendmem & 0xFF) != 0
            || (Stacksize & 0xFF) != 0)
        {
            NonfatalWarning("One of the segment boundaries in the header is not "
                + "256-byte aligned.");
        }

        if (Endgamefile != GamefileLen)
        {
            NonfatalWarning("The gamefile length does not match the header "
                + "endgamefile length.");
        }

        if (Ramstart < 0x100 || Endgamefile < Ramstart || Origendmem < Endgamefile)
        {
            FatalError("The segment boundaries in the header are in an impossible "
                + "order.");
        }
        if (Stacksize < 0x100)
        {
            FatalError("The stack size in the header is too small.");
        }

        // Allocate main memory and the stack. The port allocates managed arrays directly
        // (the C calls glulx_malloc, which is malloc; an allocation failure here would be an
        // OutOfMemoryException rather than a fatal error).
        Endmem = Origendmem;
        Memmap = new byte[Origendmem];
        Stack = new byte[Stacksize];
        Stringtable = 0;

        // Initialize various other things in the terp.
        InitOperands();
        InitAccel();
        InitSerial();

        // Set up the initial machine state.
        VmRestart();

        // (The debugger is not compiled in, so debugger_check_story_file() and
        // debugger_setup_start_state() do nothing.)
    }

    /// <summary><c>finalize_vm()</c>: deallocate all the memory and shut down the machine.</summary>
    internal void FinalizeVm()
    {
        StreamSetTable(0);

        Memmap = null;
        Stack = null;

        FinalSerial();
    }

    /// <summary>
    /// <c>vm_restart()</c>: put the VM into a state where it's ready to begin executing the
    /// game. This is called both at startup time, and when the machine performs a
    /// "restart" opcode.
    /// </summary>
    internal void VmRestart()
    {
        uint lx;
        int res;
        int bufpos;
        var buf = new byte[0x100];

        // Deactivate the heap (if it was active).
        HeapClear();

        // Reset memory to the original size.
        lx = ChangeMemsize(Origendmem, 0);
        if (lx != 0)
            FatalError("Memory could not be reset to its original size.");

        // Load in all of main memory. We do this in 256-byte chunks, because why rely on
        // OS stream buffering?
        Glk.StreamSetPosition(Gamefile, (int)GamefileStart, GlkConst.seekmode_Start);
        bufpos = 0x100;

        var memmap = Memmap!;
        for (lx = 0; lx < Endgamefile; lx++)
        {
            if (bufpos >= 0x100)
            {
                int count = (int)Glk.GetBufferStream(Gamefile, new Ptr<byte>(buf), 0x100);
                if (count != 0x100)
                {
                    FatalError("The game file ended unexpectedly.");
                }
                bufpos = 0;
            }

            // (The C reads a signed char into an int and stores it back as unsigned char,
            // which keeps the byte unchanged.)
            res = buf[bufpos++];
            if (lx >= Protectstart && lx < Protectend)
                continue;
            memmap[lx] = (byte)res;
        }
        for (lx = Endgamefile; lx < Origendmem; lx++)
        {
            memmap[lx] = 0;
        }

        // Reset all the registers
        Stackptr = 0;
        Frameptr = 0;
        Pc = 0;
        Prevpc = 0;
        StreamSetIosys(0, 0);
        StreamSetTable(Origstringtable);
        Valstackbase = 0;
        Localsbase = 0;

        // Note that we do not reset the protection range.

        // Push the first function call. (No arguments.)
        EnterFunction(Startfuncaddr, 0, Ptr<uint>.Null);

        // We're now ready to execute.
    }

    /// <summary>
    /// <c>change_memsize()</c>: change the size of the memory map. The internal flag should
    /// be true only when the heap-allocation system is calling. Returns 0 for success;
    /// otherwise, the operation failed. (FIXED_MEMSIZE is not defined.)
    /// </summary>
    internal uint ChangeMemsize(uint newlen, int @internal)
    {
        if (newlen == Endmem)
            return 0;

        if (@internal == 0 && HeapIsActive() != 0)
            FatalError("Cannot resize Glulx memory space while heap is active.");

        if (newlen < Origendmem)
            FatalError("Cannot resize Glulx memory space smaller than it started.");

        if ((newlen & 0xFF) != 0)
            FatalError("Can only resize Glulx memory space to a 256-byte boundary.");

        // glulx_realloc: the port resizes the managed array, which keeps the old contents
        // and zeroes any new space (the C zeroes the new space itself, below).
        var newmemmap = Memmap;
        Array.Resize(ref newmemmap, (int)newlen);
        Memmap = newmemmap;

        if (newlen > Endmem)
        {
            for (long lx = Endmem; lx < newlen; lx++)
            {
                newmemmap[lx] = 0;
            }
        }

        Endmem = newlen;

        return 0;
    }

    private const int MAXARGS = 32;

    // pop_arguments()'s static locals.
    private readonly uint[] Statarray = new uint[MAXARGS];
    private uint[]? Dynarray;
    private uint DynarraySize;

    /// <summary>
    /// <c>pop_arguments()</c>: if addr is 0, pop N arguments off the stack, and put them in
    /// an array. If non-0, take N arguments from that main memory address instead. The
    /// array is reused by the next call, as in the C.
    /// </summary>
    internal Ptr<uint> PopArguments(uint count, uint addr)
    {
        int ix;
        uint argptr;
        uint[] array;

        // This shouldn't happen.
        if ((count & 0x80000000) != 0)
            FatalError("Argument count is negative");

        if (count == 0)
            return Ptr<uint>.Null;

        if (count <= MAXARGS)
        {
            // Store in the static array.
            array = Statarray;
        }
        else
        {
            if (Dynarray is null)
            {
                DynarraySize = count + 8;
                Dynarray = new uint[DynarraySize];
                array = Dynarray;
            }
            else
            {
                if (DynarraySize >= count)
                {
                    // It fits.
                    array = Dynarray;
                }
                else
                {
                    DynarraySize = count + 8;
                    Array.Resize(ref Dynarray, (int)DynarraySize);
                    array = Dynarray;
                }
            }
        }

        if (addr == 0)
        {
            if (Stackptr < Valstackbase + 4 * count)
                FatalError("Stack underflow in arguments.");
            Stackptr -= 4 * count;
            for (ix = 0; ix < count; ix++)
            {
                argptr = (uint)(Stackptr + 4 * ((count - 1) - ix));
                array[ix] = Stk4(argptr);
            }
        }
        else
        {
            for (ix = 0; ix < count; ix++)
            {
                array[ix] = Mem4(addr);
                addr += 4;
            }
        }

        return new Ptr<uint>(array);
    }

    /// <summary>
    /// <c>verify_address()</c>: make sure that count bytes beginning with addr all fall
    /// within the current memory map. This is called at every memory (read) access.
    /// </summary>
    internal void VerifyAddress(uint addr, uint count)
    {
        if (addr >= Endmem)
            FatalErrorI("Memory access out of range", addr);
        if (count > 1)
        {
            addr += (count - 1);
            if (addr >= Endmem)
                FatalErrorI("Memory access out of range", addr);
        }
    }

    /// <summary>
    /// <c>verify_address_write()</c>: make sure that count bytes beginning with addr all
    /// fall within RAM. This is called at every memory write.
    /// </summary>
    internal void VerifyAddressWrite(uint addr, uint count)
    {
        if (addr < Ramstart)
            FatalErrorI("Memory write to read-only address", addr);
        if (addr >= Endmem)
            FatalErrorI("Memory access out of range", addr);
        if (count > 1)
        {
            addr += (count - 1);
            if (addr >= Endmem)
                FatalErrorI("Memory access out of range", addr);
        }
    }

    /// <summary>
    /// <c>verify_address_stack()</c>: make sure that count bytes beginning with stackpos
    /// all fall within the stack. This is called at every stack access.
    /// </summary>
    internal void VerifyAddressStack(uint stackpos, uint count)
    {
        if (stackpos >= Stacksize || stackpos + count > Stacksize)
            FatalErrorI("Stack access out of range", stackpos);

        switch (count)
        {
            case 1:
                break;
            case 2:
                if ((stackpos & 1) != 0)
                    FatalErrorI("Unaligned stack access (2)", stackpos);
                break;
            case 4:
                if ((stackpos & 3) != 0)
                    FatalErrorI("Unaligned stack access (4)", stackpos);
                break;
            default:
                FatalErrorI("Invalid stack access size", count);
                break;
        }
    }

    /// <summary>
    /// <c>verify_array_addresses()</c>: make sure that an array of count elements (size
    /// bytes each), starting at addr, does not fall outside the memory map. This goes to
    /// some trouble that verify_address() does not, because we need to be wary of lengths
    /// near -- or beyond -- 0x7FFFFFFF.
    /// </summary>
    internal void VerifyArrayAddresses(uint addr, uint count, uint size)
    {
        uint bytecount;
        if (addr >= Endmem)
            FatalErrorI("Memory access out of range", addr);

        if (count == 0)
            return;
        bytecount = count * size;

        // If just multiplying by the element size overflows, we have trouble.
        if (bytecount < count)
            FatalErrorI("Memory access way too long", addr);

        // If the byte length by itself is too long, or if its end overflows, we have
        // trouble.
        if (bytecount > Endmem || addr + bytecount < addr)
            FatalErrorI("Memory access much too long", addr);
        // The simple length test.
        if (addr + bytecount > Endmem)
            FatalErrorI("Memory access too long", addr);
    }
}
