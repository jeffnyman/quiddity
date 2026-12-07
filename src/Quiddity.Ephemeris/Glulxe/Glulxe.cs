// Ported from Glulxe 0.6.1: glulxe.h (its globals, macros and types).
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Buffers.Binary;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

/// <summary>
/// The Glulxe interpreter, for Glulx story files. Upstream is a C program whose state is in
/// globals spread over its source files; here it is one class, split into one part per
/// upstream file (<c>Exec.cs</c> for <c>exec.c</c>, and so on), with the globals as
/// instance fields named after their C names in PascalCase (<c>memmap</c> is <see cref="Memmap"/>,
/// <c>verify_address</c> is <c>VerifyAddress</c>), as in the port of Inform 6. It calls the Glk library given to it, as the C
/// program calls the library it is linked with. As upstream's reference build is, this is
/// built with <c>VERIFY_MEMORY_ACCESS</c>, <c>FLOAT_SUPPORT</c>, <c>DOUBLE_SUPPORT</c> and
/// <c>SERIALIZE_CACHE_RAM</c>, for <c>OS_STDC</c>, and without the profiler, the debugger
/// or autosave.
/// </summary>
#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    /// <summary>The Glk library this program calls.</summary>
    internal readonly Glk.Glk Glk;

    public Glulxe(Glk.Glk glk)
    {
        Glk = glk;
    }

    /// <summary>
    /// Called before each instruction is carried out, as a host may need to (Quiddity's own,
    /// not upstream's): to count instructions, or to stop the story by throwing. Null, the
    /// default, calls nothing.
    /// </summary>
    public Action? Ticked { get; set; }

    /// <summary>
    /// Whether the story ended by finishing (as with <c>@quit</c>), rather than with a fatal
    /// error: <c>vm_exited_cleanly</c>, read by a host (Quiddity's own, not upstream's).
    /// </summary>
    public bool ExitedCleanly => VmExitedCleanly != 0;

    // glulxe.h: "Some useful globals" (defined in main.c, vm.c, exec.c and others).

    internal int VmExitedCleanly;
    internal GlkStream? Gamefile;
    internal uint GamefileStart, GamefileLen;
    internal Ptr<byte> InitErr, InitErr2;

    /// <summary>Main memory: <c>unsigned char *Memmap</c>.</summary>
    internal byte[]? Memmap;

    /// <summary>The stack: <c>unsigned char *stack</c>, in the host's (little-endian) byte order.</summary>
    internal byte[]? Stack;

    internal uint Ramstart;
    internal uint Endgamefile;
    internal uint Origendmem;
    internal uint Stacksize;
    internal uint Startfuncaddr;
    internal uint Checksum;
    internal uint Stackptr;
    internal uint Frameptr;
    internal uint Pc;
    internal uint Origstringtable;
    internal uint Stringtable;
    internal uint Valstackbase;
    internal uint Localsbase;
    internal uint Endmem;
    internal uint Protectstart, Protectend;
    internal uint Prevpc;

    internal Action<byte>? StreamCharHandler;
    internal Action<uint>? StreamUnicharHandler;

    internal uint InitRngSeed;

    // glulxe.h's macros to read and write big-endian integers, and to read and write main
    // memory and the stack with address checks (VERIFY_MEMORY_ACCESS is on).

    internal static uint Read4(Ptr<byte> ptr) => BinaryPrimitives.ReadUInt32BigEndian(ptr.Array.AsSpan(ptr.Offset, 4));
    internal static ushort Read2(Ptr<byte> ptr) => BinaryPrimitives.ReadUInt16BigEndian(ptr.Array.AsSpan(ptr.Offset, 2));
    internal static byte Read1(Ptr<byte> ptr) => ptr[0];
    internal static void Write4(Ptr<byte> ptr, uint vl) => BinaryPrimitives.WriteUInt32BigEndian(ptr.Array.AsSpan(ptr.Offset, 4), vl);
    internal static void Write2(Ptr<byte> ptr, uint vl) => BinaryPrimitives.WriteUInt16BigEndian(ptr.Array.AsSpan(ptr.Offset, 2), (ushort)vl);
    internal static void Write1(Ptr<byte> ptr, uint vl) => ptr[0] = (byte)vl;

    internal uint Mem1(uint adr)
    {
        VerifyAddress(adr, 1);
        return Memmap![adr];
    }

    internal uint Mem2(uint adr)
    {
        VerifyAddress(adr, 2);
        return BinaryPrimitives.ReadUInt16BigEndian(Memmap.AsSpan((int)adr, 2));
    }

    internal uint Mem4(uint adr)
    {
        VerifyAddress(adr, 4);
        return BinaryPrimitives.ReadUInt32BigEndian(Memmap.AsSpan((int)adr, 4));
    }

    internal void MemW1(uint adr, uint vl)
    {
        VerifyAddressWrite(adr, 1);
        Memmap![adr] = (byte)vl;
    }

    internal void MemW2(uint adr, uint vl)
    {
        VerifyAddressWrite(adr, 2);
        BinaryPrimitives.WriteUInt16BigEndian(Memmap.AsSpan((int)adr, 2), (ushort)vl);
    }

    internal void MemW4(uint adr, uint vl)
    {
        VerifyAddressWrite(adr, 4);
        BinaryPrimitives.WriteUInt32BigEndian(Memmap.AsSpan((int)adr, 4), vl);
    }

    internal uint Stk1(uint adr)
    {
        VerifyAddressStack(adr, 1);
        return Stack![adr];
    }

    internal uint Stk2(uint adr)
    {
        VerifyAddressStack(adr, 2);
        return BinaryPrimitives.ReadUInt16LittleEndian(Stack.AsSpan((int)adr, 2));
    }

    internal uint Stk4(uint adr)
    {
        VerifyAddressStack(adr, 4);
        return BinaryPrimitives.ReadUInt32LittleEndian(Stack.AsSpan((int)adr, 4));
    }

    internal void StkW1(uint adr, uint vl)
    {
        VerifyAddressStack(adr, 1);
        Stack![adr] = (byte)vl;
    }

    internal void StkW2(uint adr, uint vl)
    {
        VerifyAddressStack(adr, 2);
        BinaryPrimitives.WriteUInt16LittleEndian(Stack.AsSpan((int)adr, 2), (ushort)vl);
    }

    internal void StkW4(uint adr, uint vl)
    {
        VerifyAddressStack(adr, 4);
        BinaryPrimitives.WriteUInt32LittleEndian(Stack.AsSpan((int)adr, 4), vl);
    }

    /// <summary><c>oparg_t</c>: one operand of the instruction being executed.</summary>
    internal struct OpArg
    {
        public uint Desttype;
        public uint Value;
    }

    internal const int MAX_OPERANDS = 8;

    /// <summary><c>operandlist_t</c>: the operand structure of an opcode.</summary>
    internal sealed class OperandList(int numOps, int argSize, int[] formlist)
    {
        public readonly int NumOps = numOps;
        public readonly int ArgSize = argSize;
        public readonly int[] Formlist = formlist;
    }

    internal const int modeform_Load = 1;
    internal const int modeform_Store = 2;

    /// <summary><c>acceleration_func</c>.</summary>
    internal delegate uint AccelerationFunc(uint argc, Ptr<uint> argv);
}
#pragma warning restore CA1707
