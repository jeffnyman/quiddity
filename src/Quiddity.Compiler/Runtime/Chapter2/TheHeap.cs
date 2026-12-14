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

/// <summary>
/// Allowing for the dynamic memory which block values need at run time
/// (upstream's <c>TheHeap::</c>).
/// </summary>
public static partial class TheHeap
{
    public static void EnsureBasicHeapPresent(CompilerModule cm) => cm.Runtime.TotalHeapAllocation += 256;

    public static void CompileConfiguration(CompilerModule cm)
    {
        var rt = cm.Runtime;
        var maxHeap = 1;
        if (rt.TotalHeapAllocation < cm.Core.GlobalCompilationSettings.DynamicMemoryAllocation)
            rt.TotalHeapAllocation = cm.Core.GlobalCompilationSettings.DynamicMemoryAllocation;
        while (maxHeap < rt.TotalHeapAllocation) maxHeap *= 2;
        var iname = Hierarchy.Find(cm, RuntimeModule.MemoryHeapSizeHl);
        if (TargetVMs.Is16Bit(Task.Vm(cm)))
            Emit.NumericConstant(cm, iname, (uint)maxHeap);
        else
            Emit.NumericConstant(cm, iname, (uint)(4 * maxHeap));
        Hierarchy.MakeAvailable(cm, iname);
        cm.Foundation.Log("Providing for a total heap of %d, given requirement of %d\n",
            maxHeap, rt.TotalHeapAllocation);
    }

    public static HeapAllocation? MakeAllocation(CompilerModule cm, Kind? K, int multiplier, int stackOffset)
    {
        if (!KindsBehaviour.UsesBlockValues(cm.Kinds, K))
            InternalErrorException.Raise("unable to allocate heap storage for this kind of value", "inform7/runtime-module/Chapter 2/The Heap.w", 72);

        var estimate = 2 + KindsBehaviour.GetShortBlockSize(K);
        if (KindsBehaviour.GetFlexibleLongBlockSize(K) > 0)
            estimate += KindsBehaviour.GetFlexibleLongBlockSize(K);
        else
            estimate += KindsBehaviour.GetLongBlockSize(K);

        cm.Runtime.TotalHeapAllocation += (estimate + 8) * multiplier;

        return new HeapAllocation { AllocatedKind = K, StackOffset = stackOffset };
    }

    public static void EmitAllocation(CompilerModule cm, HeapAllocation? ha)
    {
        if (ha!.StackOffset >= 0)
        {
            var iname = Hierarchy.Find(cm, KitHierarchy.CreatepvonstackHl);
            EmitCode.Call(cm, iname);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, (uint)ha.StackOffset);
            RTKindIDs.EmitStrongIDAsVal(cm, ha.AllocatedKind);
            EmitCode.Up(cm);
        }
        else
        {
            var iname = Hierarchy.Find(cm, KitHierarchy.CreatepvHl);
            EmitCode.Call(cm, iname);
            EmitCode.Down(cm);
            RTKindIDs.EmitStrongIDAsVal(cm, ha.AllocatedKind);
            EmitCode.Up(cm);
        }
    }

    public static void EmitBlockValueHeader(CompilerModule cm, Kind? K, int individual, int size)
    {
        if (individual == 0) EmitArrays.NumericEntry(cm, 0);
        int n = 0, c = 1, w = 4;
        if (TargetVMs.Is16Bit(Task.Vm(cm))) w = 2;
        while (c < (size + 3) * w) { n++; c *= 2; }
        var flags = RuntimeModule.BlkFlagResident + RuntimeModule.BlkFlagWord;
        if (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConListOf) flags += RuntimeModule.BlkFlagTruncmult;
        if (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConRelation) flags += RuntimeModule.BlkFlagMultiple;
        if (TargetVMs.Is16Bit(Task.Vm(cm)))
            EmitArrays.NumericEntry(cm, unchecked((uint)(0x100 * n + flags)));
        else
            EmitArrays.NumericEntry(cm, unchecked((uint)(0x1000000 * n + 0x10000 * flags)));
        EmitArrays.InameEntry(cm, RTKindIDs.WeakIname(cm, K));

        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RuntimeModule.MaxPositiveNumberHl));
    }

    public static void EmitShortBlockOnlyValueHeader(CompilerModule cm, Kind? K)
    {
        uint flags = RuntimeModule.BlkBvbitmapConstant + RuntimeModule.BlkBvbitmapSbonly;
        EmitArrays.NumericEntry(cm, flags);
        EmitArrays.InameEntry(cm, RTKindIDs.WeakIname(cm, K));
    }
}
