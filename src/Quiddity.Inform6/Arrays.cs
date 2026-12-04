// Ported from Inform 6.45: arrays.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>uchar * dynamic_array_area</c></summary>
    internal CStr DynamicArrayArea;

    /// <summary>C: <c>memory_list dynamic_array_area_memlist</c></summary>
    internal MemoryList DynamicArrayAreaMemlist = new();

    /// <summary>C: <c>int dynamic_array_area_size</c></summary>
    internal int DynamicArrayAreaSize;

    /// <summary>C: <c>assembly_operand * global_initial_value</c></summary>
    internal AssemblyOperand[] GlobalInitialValue = null!;

    /// <summary>C: <c>static memory_list global_initial_value_memlist</c></summary>
    internal MemoryList GlobalInitialValueMemlist = new();

    /// <summary>C: <c>int no_globals</c></summary>
    internal int NoGlobals;

    /// <summary>C: <c>uchar * static_array_area</c></summary>
    internal CStr StaticArrayArea;

    /// <summary>C: <c>memory_list static_array_area_memlist</c></summary>
    internal MemoryList StaticArrayAreaMemlist = new();

    /// <summary>C: <c>int static_array_area_size</c></summary>
    internal int StaticArrayAreaSize;

    /// <summary>C: <c>int no_arrays</c></summary>
    internal int NoArrays;

    /// <summary>C: <c>arrayinfo * arrays</c></summary>
    internal Arrayinfo[] Arrays = null!;

    /// <summary>C: <c>static memory_list arrays_memlist</c></summary>
    internal MemoryList ArraysMemlist = new();

    /// <summary>C: <c>static int array_entry_size</c></summary>
    internal int ArrayEntrySize;

    /// <summary>C: <c>static int array_base</c></summary>
    internal int ArrayBase;

    /// <summary>C: <c>static memory_list current_array_name</c></summary>
    internal MemoryList CurrentArrayName = new();

    /// <summary>C: <c>int globalv_z_temp_var1</c></summary>
    internal int GlobalvZTempVar1;

    /// <summary>C: <c>int globalv_z_temp_var2</c></summary>
    internal int GlobalvZTempVar2;

    /// <summary>C: <c>int globalv_z_temp_var3</c></summary>
    internal int GlobalvZTempVar3;

    /// <summary>C: <c>int globalv_z_temp_var4</c></summary>
    internal int GlobalvZTempVar4;

    /// <summary>C: <c>int globalv_z_sw__var</c></summary>
    internal int GlobalvZSwVar;

    /// <summary>C: <c>int globalv_z_self</c></summary>
    internal int GlobalvZSelf;

    /// <summary>C: <c>int globalv_z_sender</c></summary>
    internal int GlobalvZSender;

    /// <summary>C: <c>int zcode_user_global_start_no</c></summary>
    internal int ZcodeUserGlobalStartNo;

    /// <summary>C: <c>int zcode_highest_allowed_global</c></summary>
    internal int ZcodeHighestAllowedGlobal;

    /// <summary>C: <c>finish_array</c>: <c>void (int32, int)</c></summary>
    internal void FinishArray(int i, int is_static) => throw Seam.NotPorted("arrays.c", "finish_array");

    /// <summary>C: <c>array_entry</c>: <c>void (int32, int, assembly_operand)</c></summary>
    internal void ArrayEntry(int i, int is_static, AssemblyOperand VAL) => throw Seam.NotPorted("arrays.c", "array_entry");

    /// <summary>C: <c>set_variable_value</c>: <c>void (int, int32)</c></summary>
    internal void SetVariableValue(int i, int v) => throw Seam.NotPorted("arrays.c", "set_variable_value");

    /// <summary>C: <c>ensure_builtin_globals</c>: <c>void (void)</c></summary>
    internal void EnsureBuiltinGlobals() => throw Seam.NotPorted("arrays.c", "ensure_builtin_globals");

    /// <summary>C: <c>make_global</c>: <c>void (void)</c></summary>
    internal void MakeGlobal() => throw Seam.NotPorted("arrays.c", "make_global");

    /// <summary>C: <c>make_array</c>: <c>void (void)</c></summary>
    internal void MakeArray() => throw Seam.NotPorted("arrays.c", "make_array");

    /// <summary>C: <c>begin_table_array</c>: <c>int32 (void)</c></summary>
    internal int BeginTableArray() => throw Seam.NotPorted("arrays.c", "begin_table_array");

    /// <summary>C: <c>begin_word_array</c>: <c>int32 (void)</c></summary>
    internal int BeginWordArray() => throw Seam.NotPorted("arrays.c", "begin_word_array");

    /// <summary>C: <c>init_arrays_vars</c>: <c>void (void)</c></summary>
    internal void InitArraysVars() => throw Seam.NotPorted("arrays.c", "init_arrays_vars");

    /// <summary>C: <c>arrays_begin_pass</c>: <c>void (void)</c></summary>
    internal void ArraysBeginPass() => throw Seam.NotPorted("arrays.c", "arrays_begin_pass");

    /// <summary>C: <c>arrays_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ArraysAllocateArrays() => throw Seam.NotPorted("arrays.c", "arrays_allocate_arrays");

    /// <summary>C: <c>arrays_free_arrays</c>: <c>void (void)</c></summary>
    internal void ArraysFreeArrays() => throw Seam.NotPorted("arrays.c", "arrays_free_arrays");

}
