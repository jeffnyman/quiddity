// Ported from Inform 7, runtime module: Chapter 2/The Heap.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>heap_allocation</c>.</summary>
public sealed class HeapAllocation
{
    public Kind? AllocatedKind;
    public int StackOffset;
}

public sealed partial class RuntimeModule
{
    public const int BlkFlagMultiple = 1; // BLK_FLAG_MULTIPLE
    public const int BlkFlagWord = 4; // BLK_FLAG_WORD
    public const int BlkFlagResident = 8; // BLK_FLAG_RESIDENT
    public const int BlkFlagTruncmult = 16; // BLK_FLAG_TRUNCMULT
    public const int BlkBvbitmapConstant = 64; // BLK_BVBITMAP_CONSTANT
    public const int BlkBvbitmapSbonly = 128; // BLK_BVBITMAP_SBONLY

    public int TotalHeapAllocation; // total_heap_allocation
}

public static partial class TheHeap
{
    public static void EnsureBasicHeapPresent(CompilerModule cm) =>
        throw Seam.NotPorted("TheHeap__ensure_basic_heap_present");

    public static void CompileConfiguration(CompilerModule cm) =>
        throw Seam.NotPorted("TheHeap__compile_configuration");

    public static HeapAllocation? MakeAllocation(CompilerModule cm, Kind? K, int multiplier, int stackOffset) =>
        throw Seam.NotPorted("TheHeap__make_allocation");

    public static void EmitAllocation(CompilerModule cm, HeapAllocation? ha) =>
        throw Seam.NotPorted("TheHeap__emit_allocation");

    public static void EmitBlockValueHeader(CompilerModule cm, Kind? K, int individual, int size) =>
        throw Seam.NotPorted("TheHeap__emit_block_value_header");

    public static void EmitShortBlockOnlyValueHeader(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("TheHeap__emit_short_block_only_value_header");
}
