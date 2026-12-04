// Ported from Inform 6.45: directs.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int no_routines</c></summary>
    internal int NoRoutines;

    /// <summary>C: <c>int no_named_routines</c></summary>
    internal int NoNamedRoutines;

    /// <summary>C: <c>int no_termcs</c></summary>
    internal int NoTermcs;

    /// <summary>C: <c>int[32] terminating_characters</c></summary>
    internal int[] TerminatingCharacters = new int[32];

    /// <summary>C: <c>brief_location routine_starts_line</c></summary>
    internal BriefLocation RoutineStartsLine;

    /// <summary>C: <c>static int constant_made_yet</c></summary>
    internal int ConstantMadeYet;

    /// <summary>C: <c>static int[32] ifdef_stack</c></summary>
    internal int[] IfdefStack = new int[32];

    /// <summary>C: <c>static int ifdef_sp</c></summary>
    internal int IfdefSp;

    /// <summary>C: <c>static ebf_error_recover</c>: <c>int (char *)</c></summary>
    internal int EbfErrorRecover(CStr s1) => throw Seam.NotPorted("directs.c", "ebf_error_recover");

    /// <summary>C: <c>static ebf_symbol_error_recover</c>: <c>int (char *, char *, brief_location)</c></summary>
    internal int EbfSymbolErrorRecover(CStr s1, CStr type, BriefLocation report_line) => throw Seam.NotPorted("directs.c", "ebf_symbol_error_recover");

    /// <summary>C: <c>parse_given_directive</c>: <c>int (int)</c></summary>
    internal int ParseGivenDirective(int internal_flag) => throw Seam.NotPorted("directs.c", "parse_given_directive");

    /// <summary>C: <c>init_directs_vars</c>: <c>void (void)</c></summary>
    internal void InitDirectsVars() => throw Seam.NotPorted("directs.c", "init_directs_vars");

    /// <summary>C: <c>directs_begin_pass</c>: <c>void (void)</c></summary>
    internal void DirectsBeginPass() => throw Seam.NotPorted("directs.c", "directs_begin_pass");

    /// <summary>C: <c>directs_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void DirectsAllocateArrays() => throw Seam.NotPorted("directs.c", "directs_allocate_arrays");

    /// <summary>C: <c>directs_free_arrays</c>: <c>void (void)</c></summary>
    internal void DirectsFreeArrays() => throw Seam.NotPorted("directs.c", "directs_free_arrays");

}
