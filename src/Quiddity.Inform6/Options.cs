// Ported from Inform 6.45: options.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static optiont[75] alloptions</c> (initialized)</summary>
    internal Optiont[] Alloptions = new Optiont[75];

    /// <summary>C: <c>static find_option</c>: <c>optiont *(char *)</c></summary>
    internal Optiont[] FindOption(CStr str) => throw Seam.NotPorted("options.c", "find_option");

    /// <summary>C: <c>parse_numeric_setting</c>: <c>int (char *, char *, int32 *)</c></summary>
    internal int ParseNumericSetting(CStr str, CStr label, ref int result) => throw Seam.NotPorted("options.c", "parse_numeric_setting");

    /// <summary>C: <c>static parse_string_setting</c>: <c>int (char *, char *, char **)</c></summary>
    internal int ParseStringSetting(CStr str, CStr label, ref CStr result) => throw Seam.NotPorted("options.c", "parse_string_setting");

    /// <summary>C: <c>prepare_compiler_options</c>: <c>void (void)</c></summary>
    internal void PrepareCompilerOptions() => throw Seam.NotPorted("options.c", "prepare_compiler_options");

    /// <summary>C: <c>set_compiler_option</c>: <c>void (char *, char *, int)</c></summary>
    internal void SetCompilerOption(CStr str, CStr rawval, int prec) => throw Seam.NotPorted("options.c", "set_compiler_option");

    /// <summary>C: <c>list_compiler_options</c>: <c>void (void)</c></summary>
    internal void ListCompilerOptions() => throw Seam.NotPorted("options.c", "list_compiler_options");

    /// <summary>C: <c>explain_compiler_option</c>: <c>void (char *)</c></summary>
    internal void ExplainCompilerOption(CStr str) => throw Seam.NotPorted("options.c", "explain_compiler_option");

    /// <summary>C: <c>apply_compiler_options</c>: <c>void (void)</c></summary>
    internal void ApplyCompilerOptions() => throw Seam.NotPorted("options.c", "apply_compiler_options");

    /// <summary>C: <c>get_current_option_value</c>: <c>int32 (optionindex_e)</c></summary>
    internal int GetCurrentOptionValue(int optnum) => throw Seam.NotPorted("options.c", "get_current_option_value");

    /// <summary>C: <c>get_current_option_string_value</c>: <c>char *(optionindex_e)</c></summary>
    internal CStr GetCurrentOptionStringValue(int optnum) => throw Seam.NotPorted("options.c", "get_current_option_string_value");

    /// <summary>C: <c>get_current_option_precedence</c>: <c>int (optionindex_e)</c></summary>
    internal int GetCurrentOptionPrecedence(int optnum) => throw Seam.NotPorted("options.c", "get_current_option_precedence");

    /// <summary>C: <c>set_current_option_precedence</c>: <c>int (optionindex_e, int32)</c></summary>
    internal int SetCurrentOptionPrecedence(int optnum, int val) => throw Seam.NotPorted("options.c", "set_current_option_precedence");

}
