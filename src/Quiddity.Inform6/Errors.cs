// Ported from Inform 6.45: errors.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static char[260] error_message_buff</c></summary>
    internal sbyte[] ErrorMessageBuff = new sbyte[260];

    /// <summary>C: <c>ErrorPosition ErrorReport</c></summary>
    internal ErrorPosition ErrorReport;

    /// <summary>C: <c>static char[257] other_pos_buff</c></summary>
    internal sbyte[] OtherPosBuff = new sbyte[257];

    /// <summary>C: <c>int no_errors</c></summary>
    internal int NoErrors;

    /// <summary>C: <c>int no_warnings</c></summary>
    internal int NoWarnings;

    /// <summary>C: <c>int no_suppressed_warnings</c></summary>
    internal int NoSuppressedWarnings;

    /// <summary>C: <c>int no_compiler_errors</c></summary>
    internal int NoCompilerErrors;

    /// <summary>C: <c>char * forerrors_buff</c></summary>
    internal CStr ForerrorsBuff;

    /// <summary>C: <c>int forerrors_pointer</c></summary>
    internal int ForerrorsPointer;

    /// <summary>C: <c>static print_preamble</c>: <c>void (void)</c></summary>
    internal void PrintPreamble() => throw Seam.NotPorted("errors.c", "print_preamble");

    /// <summary>C: <c>static location_text</c>: <c>char *(brief_location)</c></summary>
    internal CStr LocationText(BriefLocation report_line) => throw Seam.NotPorted("errors.c", "location_text");

    /// <summary>C: <c>current_location_text</c>: <c>char *(void)</c></summary>
    internal CStr CurrentLocationText() => throw Seam.NotPorted("errors.c", "current_location_text");

    /// <summary>C: <c>static ellipsize_error_message_buff</c>: <c>void (void)</c></summary>
    internal void EllipsizeErrorMessageBuff() => throw Seam.NotPorted("errors.c", "ellipsize_error_message_buff");

    /// <summary>C: <c>fatalerror</c>: <c>void (char *) __attribute__((noreturn))</c></summary>
    internal void Fatalerror(CStr s) => throw Seam.NotPorted("errors.c", "fatalerror");

    /// <summary>C: <c>fatalerror_fmt</c>: <c>void (const char *, ...) __attribute__((noreturn))</c></summary>
    internal void FatalerrorFmt(CStr format, params object[] args) => throw Seam.NotPorted("errors.c", "fatalerror_fmt");

    /// <summary>C: <c>fatalerror_named</c>: <c>void (char *, char *) __attribute__((noreturn))</c></summary>
    internal void FatalerrorNamed(CStr m, CStr fn) => throw Seam.NotPorted("errors.c", "fatalerror_named");

    /// <summary>C: <c>fatalerror_memory_out</c>: <c>void (int32, int32, char *) __attribute__((noreturn))</c></summary>
    internal void FatalerrorMemoryOut(int size, int howmany, CStr name) => throw Seam.NotPorted("errors.c", "fatalerror_memory_out");

    /// <summary>C: <c>static message</c>: <c>void (int, char *)</c></summary>
    internal void Message(int style, CStr s) => throw Seam.NotPorted("errors.c", "message");

    /// <summary>C: <c>error</c>: <c>void (char *)</c></summary>
    internal void Error(CStr s) => throw Seam.NotPorted("errors.c", "error");

    /// <summary>C: <c>error_fmt</c>: <c>void (const char *, ...)</c></summary>
    internal void ErrorFmt(CStr format, params object[] args) => throw Seam.NotPorted("errors.c", "error_fmt");

    /// <summary>C: <c>error_named</c>: <c>void (char *, char *)</c></summary>
    internal void ErrorNamed(CStr s1, CStr s2) => throw Seam.NotPorted("errors.c", "error_named");

    /// <summary>C: <c>error_named_at</c>: <c>void (char *, char *, brief_location)</c></summary>
    internal void ErrorNamedAt(CStr s1, CStr s2, BriefLocation report_line) => throw Seam.NotPorted("errors.c", "error_named_at");

    /// <summary>C: <c>ebf_error</c>: <c>void (char *, char *)</c></summary>
    internal void EbfError(CStr s1, CStr s2) => throw Seam.NotPorted("errors.c", "ebf_error");

    /// <summary>C: <c>ebf_curtoken_error</c>: <c>void (char *)</c></summary>
    internal void EbfCurtokenError(CStr s) => throw Seam.NotPorted("errors.c", "ebf_curtoken_error");

    /// <summary>C: <c>ebf_symbol_error</c>: <c>void (char *, char *, char *, brief_location)</c></summary>
    internal void EbfSymbolError(CStr s1, CStr name, CStr type, BriefLocation report_line) => throw Seam.NotPorted("errors.c", "ebf_symbol_error");

    /// <summary>C: <c>char_error</c>: <c>void (char *, int)</c></summary>
    internal void CharError(CStr s, int ch) => throw Seam.NotPorted("errors.c", "char_error");

    /// <summary>C: <c>unicode_char_error</c>: <c>void (char *, int32)</c></summary>
    internal void UnicodeCharError(CStr s, int uni) => throw Seam.NotPorted("errors.c", "unicode_char_error");

    /// <summary>C: <c>error_max_dynamic_strings</c>: <c>void (int)</c></summary>
    internal void ErrorMaxDynamicStrings(int index) => throw Seam.NotPorted("errors.c", "error_max_dynamic_strings");

    /// <summary>C: <c>error_max_abbreviations</c>: <c>void (int)</c></summary>
    internal void ErrorMaxAbbreviations(int index) => throw Seam.NotPorted("errors.c", "error_max_abbreviations");

    /// <summary>C: <c>warning</c>: <c>void (char *)</c></summary>
    internal void Warning(CStr s1) => throw Seam.NotPorted("errors.c", "warning");

    /// <summary>C: <c>warning_fmt</c>: <c>void (const char *, ...)</c></summary>
    internal void WarningFmt(CStr format, params object[] args) => throw Seam.NotPorted("errors.c", "warning_fmt");

    /// <summary>C: <c>warning_named</c>: <c>void (char *, char *)</c></summary>
    internal void WarningNamed(CStr s1, CStr s2) => throw Seam.NotPorted("errors.c", "warning_named");

    /// <summary>C: <c>warning_at</c>: <c>void (char *, brief_location)</c></summary>
    internal void WarningAt(CStr name, BriefLocation report_line) => throw Seam.NotPorted("errors.c", "warning_at");

    /// <summary>C: <c>symtype_warning</c>: <c>void (char *, char *, char *, char *)</c></summary>
    internal void SymtypeWarning(CStr context, CStr name, CStr type, CStr wanttype) => throw Seam.NotPorted("errors.c", "symtype_warning");

    /// <summary>C: <c>dbnu_warning</c>: <c>void (char *, char *, brief_location)</c></summary>
    internal void DbnuWarning(CStr type, CStr name, BriefLocation report_line) => throw Seam.NotPorted("errors.c", "dbnu_warning");

    /// <summary>C: <c>uncalled_routine_warning</c>: <c>void (char *, char *, brief_location)</c></summary>
    internal void UncalledRoutineWarning(CStr type, CStr name, BriefLocation report_line) => throw Seam.NotPorted("errors.c", "uncalled_routine_warning");

    /// <summary>C: <c>obsolete_warning</c>: <c>void (char *)</c></summary>
    internal void ObsoleteWarning(CStr s1) => throw Seam.NotPorted("errors.c", "obsolete_warning");

    /// <summary>C: <c>print_sorry_message</c>: <c>void (void)</c></summary>
    internal void PrintSorryMessage() => throw Seam.NotPorted("errors.c", "print_sorry_message");

    /// <summary>C: <c>compiler_error</c>: <c>int (char *)</c></summary>
    internal int CompilerError(CStr s) => throw Seam.NotPorted("errors.c", "compiler_error");

    /// <summary>C: <c>compiler_error_named</c>: <c>int (char *, char *)</c></summary>
    internal int CompilerErrorNamed(CStr s1, CStr s2) => throw Seam.NotPorted("errors.c", "compiler_error_named");

    /// <summary>C: <c>init_errors_vars</c>: <c>void (void)</c></summary>
    internal void InitErrorsVars() => throw Seam.NotPorted("errors.c", "init_errors_vars");

    /// <summary>C: <c>errors_begin_pass</c>: <c>void (void)</c></summary>
    internal void ErrorsBeginPass() => throw Seam.NotPorted("errors.c", "errors_begin_pass");

    /// <summary>C: <c>errors_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ErrorsAllocateArrays() => throw Seam.NotPorted("errors.c", "errors_allocate_arrays");

    /// <summary>C: <c>errors_free_arrays</c>: <c>void (void)</c></summary>
    internal void ErrorsFreeArrays() => throw Seam.NotPorted("errors.c", "errors_free_arrays");

}
