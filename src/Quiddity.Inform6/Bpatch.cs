// Ported from Inform 6.45: bpatch.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>uchar * staticarray_backpatch_table</c></summary>
    internal CStr StaticarrayBackpatchTable;

    /// <summary>C: <c>memory_list staticarray_backpatch_table_memlist</c></summary>
    internal MemoryList StaticarrayBackpatchTableMemlist = new();

    /// <summary>C: <c>uchar * zmachine_backpatch_table</c></summary>
    internal CStr ZmachineBackpatchTable;

    /// <summary>C: <c>memory_list zmachine_backpatch_table_memlist</c></summary>
    internal MemoryList ZmachineBackpatchTableMemlist = new();

    /// <summary>C: <c>uchar * zcode_backpatch_table</c></summary>
    internal CStr ZcodeBackpatchTable;

    /// <summary>C: <c>memory_list zcode_backpatch_table_memlist</c></summary>
    internal MemoryList ZcodeBackpatchTableMemlist = new();

    /// <summary>C: <c>int32 zcode_backpatch_size</c></summary>
    internal int ZcodeBackpatchSize;

    /// <summary>C: <c>int32 staticarray_backpatch_size</c></summary>
    internal int StaticarrayBackpatchSize;

    /// <summary>C: <c>int32 zmachine_backpatch_size</c></summary>
    internal int ZmachineBackpatchSize;

    /// <summary>C: <c>int backpatch_marker</c></summary>
    internal int BackpatchMarker;

    /// <summary>C: <c>int backpatch_size</c></summary>
    internal int BackpatchSize;

    /// <summary>C: <c>int backpatch_error_flag</c></summary>
    internal int BackpatchErrorFlag;

    /// <summary>C: <c>describe_mv</c>: <c>char *(int)</c></summary>
    internal CStr DescribeMv(int mval) => throw Seam.NotPorted("bpatch.c", "describe_mv");

    /// <summary>C: <c>describe_mv_short</c>: <c>char *(int)</c></summary>
    internal CStr DescribeMvShort(int mval) => throw Seam.NotPorted("bpatch.c", "describe_mv_short");

    /// <summary>C: <c>static backpatch_value_z</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchValueZ(int value) => throw Seam.NotPorted("bpatch.c", "backpatch_value_z");

    /// <summary>C: <c>static backpatch_value_g</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchValueG(int value) => throw Seam.NotPorted("bpatch.c", "backpatch_value_g");

    /// <summary>C: <c>backpatch_value</c>: <c>int32 (int32)</c></summary>
    internal int BackpatchValue(int value) => throw Seam.NotPorted("bpatch.c", "backpatch_value");

    /// <summary>C: <c>static backpatch_zmachine_z</c>: <c>void (int, int, int32)</c></summary>
    internal void BackpatchZmachineZ(int mv, int zmachine_area, int offset) => throw Seam.NotPorted("bpatch.c", "backpatch_zmachine_z");

    /// <summary>C: <c>static backpatch_zmachine_g</c>: <c>void (int, int, int32)</c></summary>
    internal void BackpatchZmachineG(int mv, int zmachine_area, int offset) => throw Seam.NotPorted("bpatch.c", "backpatch_zmachine_g");

    /// <summary>C: <c>backpatch_zmachine</c>: <c>void (int, int, int32)</c></summary>
    internal void BackpatchZmachine(int mv, int zmachine_area, int offset) => throw Seam.NotPorted("bpatch.c", "backpatch_zmachine");

    /// <summary>C: <c>backpatch_zmachine_image_z</c>: <c>void (void)</c></summary>
    internal void BackpatchZmachineImageZ() => throw Seam.NotPorted("bpatch.c", "backpatch_zmachine_image_z");

    /// <summary>C: <c>backpatch_zmachine_image_g</c>: <c>void (void)</c></summary>
    internal void BackpatchZmachineImageG() => throw Seam.NotPorted("bpatch.c", "backpatch_zmachine_image_g");

    /// <summary>C: <c>init_bpatch_vars</c>: <c>void (void)</c></summary>
    internal void InitBpatchVars() => throw Seam.NotPorted("bpatch.c", "init_bpatch_vars");

    /// <summary>C: <c>bpatch_begin_pass</c>: <c>void (void)</c></summary>
    internal void BpatchBeginPass() => throw Seam.NotPorted("bpatch.c", "bpatch_begin_pass");

    /// <summary>C: <c>bpatch_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void BpatchAllocateArrays() => throw Seam.NotPorted("bpatch.c", "bpatch_allocate_arrays");

    /// <summary>C: <c>bpatch_free_arrays</c>: <c>void (void)</c></summary>
    internal void BpatchFreeArrays() => throw Seam.NotPorted("bpatch.c", "bpatch_free_arrays");

}
