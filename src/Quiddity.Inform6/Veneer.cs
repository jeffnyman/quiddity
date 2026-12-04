// Ported from Inform 6.45: veneer.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int veneer_mode</c></summary>
    internal int VeneerMode;

    /// <summary>C: <c>static debug_locations null_debug_locations</c> (initialized)</summary>
    internal DebugLocations NullDebugLocations = new();

    /// <summary>C: <c>static int[48] veneer_routine_needs_compilation</c></summary>
    internal int[] VeneerRoutineNeedsCompilation = new int[48];

    /// <summary>C: <c>int32[48] veneer_routine_address</c></summary>
    internal int[] VeneerRoutineAddress = new int[48];

    /// <summary>C: <c>static int veneer_symbols_base</c></summary>
    internal int VeneerSymbolsBase;

    /// <summary>C: <c>static char * veneer_source_area</c></summary>
    internal CStr VeneerSourceArea;

    /// <summary>C: <c>static VeneerRoutine[48] VRs_z</c> (initialized)</summary>
    internal VeneerRoutine[] VRsZ = new VeneerRoutine[48];

    /// <summary>C: <c>static VeneerRoutine[48] VRs_g</c> (initialized)</summary>
    internal VeneerRoutine[] VRsG = new VeneerRoutine[48];

    /// <summary>C: <c>compile_initial_routine</c>: <c>void (void)</c></summary>
    internal void CompileInitialRoutine() => throw Seam.NotPorted("veneer.c", "compile_initial_routine");

    /// <summary>C: <c>static mark_as_needed_z</c>: <c>void (int)</c></summary>
    internal void MarkAsNeededZ(int code) => throw Seam.NotPorted("veneer.c", "mark_as_needed_z");

    /// <summary>C: <c>static mark_as_needed_g</c>: <c>void (int)</c></summary>
    internal void MarkAsNeededG(int code) => throw Seam.NotPorted("veneer.c", "mark_as_needed_g");

    /// <summary>C: <c>veneer_routine</c>: <c>assembly_operand (int)</c></summary>
    internal AssemblyOperand VeneerRoutine(int code) => throw Seam.NotPorted("veneer.c", "veneer_routine");

    /// <summary>C: <c>veneer_routine_name</c>: <c>char *(int)</c></summary>
    internal CStr VeneerRoutineName(int code) => throw Seam.NotPorted("veneer.c", "veneer_routine_name");

    /// <summary>C: <c>static compile_symbol_table_routine</c>: <c>void (void)</c></summary>
    internal void CompileSymbolTableRoutine() => throw Seam.NotPorted("veneer.c", "compile_symbol_table_routine");

    /// <summary>C: <c>compile_veneer</c>: <c>void (void)</c></summary>
    internal void CompileVeneer() => throw Seam.NotPorted("veneer.c", "compile_veneer");

    /// <summary>C: <c>init_veneer_vars</c>: <c>void (void)</c></summary>
    internal void InitVeneerVars() => throw Seam.NotPorted("veneer.c", "init_veneer_vars");

    /// <summary>C: <c>veneer_begin_pass</c>: <c>void (void)</c></summary>
    internal void VeneerBeginPass() => throw Seam.NotPorted("veneer.c", "veneer_begin_pass");

    /// <summary>C: <c>veneer_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void VeneerAllocateArrays() => throw Seam.NotPorted("veneer.c", "veneer_allocate_arrays");

    /// <summary>C: <c>veneer_free_arrays</c>: <c>void (void)</c></summary>
    internal void VeneerFreeArrays() => throw Seam.NotPorted("veneer.c", "veneer_free_arrays");

}
