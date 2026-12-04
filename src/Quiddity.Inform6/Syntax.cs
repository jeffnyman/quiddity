// Ported from Inform 6.45: syntax.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static char * lexical_source</c></summary>
    internal CStr LexicalSource;

    /// <summary>C: <c>int no_syntax_lines</c></summary>
    internal int NoSyntaxLines;

    /// <summary>C: <c>static assembly_operand[32] spec_stack</c></summary>
    internal AssemblyOperand[] SpecStack = new AssemblyOperand[32];

    /// <summary>C: <c>static int[32] spec_type</c></summary>
    internal int[] SpecType = new int[32];

    /// <summary>C: <c>static begin_syntax_line</c>: <c>void (int)</c></summary>
    internal void BeginSyntaxLine(int statement_mode) => throw Seam.NotPorted("syntax.c", "begin_syntax_line");

    /// <summary>C: <c>panic_mode_error_recovery</c>: <c>void (void)</c></summary>
    internal void PanicModeErrorRecovery() => throw Seam.NotPorted("syntax.c", "panic_mode_error_recovery");

    /// <summary>C: <c>get_next_token_with_directives</c>: <c>void (void)</c></summary>
    internal void GetNextTokenWithDirectives() => throw Seam.NotPorted("syntax.c", "get_next_token_with_directives");

    /// <summary>C: <c>parse_program</c>: <c>void (char *)</c></summary>
    internal void ParseProgram(CStr source) => throw Seam.NotPorted("syntax.c", "parse_program");

    /// <summary>C: <c>parse_directive</c>: <c>int (int)</c></summary>
    internal int ParseDirective(int internal_flag) => throw Seam.NotPorted("syntax.c", "parse_directive");

    /// <summary>C: <c>static switch_sign</c>: <c>int (void)</c></summary>
    internal int SwitchSign() => throw Seam.NotPorted("syntax.c", "switch_sign");

    /// <summary>C: <c>static compile_alternatives_z</c>: <c>void (assembly_operand, int, int, int, int)</c></summary>
    internal void CompileAlternativesZ(AssemblyOperand switch_value, int n, int stack_level, int label, int flag) => throw Seam.NotPorted("syntax.c", "compile_alternatives_z");

    /// <summary>C: <c>static compile_alternatives_g</c>: <c>void (assembly_operand, int, int, int, int)</c></summary>
    internal void CompileAlternativesG(AssemblyOperand switch_value, int n, int stack_level, int label, int flag) => throw Seam.NotPorted("syntax.c", "compile_alternatives_g");

    /// <summary>C: <c>static compile_alternatives</c>: <c>void (assembly_operand, int, int, int, int)</c></summary>
    internal void CompileAlternatives(AssemblyOperand switch_value, int n, int stack_level, int label, int flag) => throw Seam.NotPorted("syntax.c", "compile_alternatives");

    /// <summary>C: <c>static parse_switch_spec</c>: <c>void (assembly_operand, int, int)</c></summary>
    internal void ParseSwitchSpec(AssemblyOperand switch_value, int label, int action_switch) => throw Seam.NotPorted("syntax.c", "parse_switch_spec");

    /// <summary>C: <c>static generate_switch_spec</c>: <c>void (assembly_operand, int, int, int)</c></summary>
    internal void GenerateSwitchSpec(AssemblyOperand switch_value, int label, int label_after, int speccount) => throw Seam.NotPorted("syntax.c", "generate_switch_spec");

    /// <summary>C: <c>parse_routine</c>: <c>int32 (char *, int, char *, int, int)</c></summary>
    internal int ParseRoutine(CStr source, int embedded_flag, CStr name, int veneer_flag, int r_symbol) => throw Seam.NotPorted("syntax.c", "parse_routine");

    /// <summary>C: <c>parse_code_block</c>: <c>void (int, int, int)</c></summary>
    internal void ParseCodeBlock(int break_label, int continue_label, int switch_rule) => throw Seam.NotPorted("syntax.c", "parse_code_block");

    /// <summary>C: <c>init_syntax_vars</c>: <c>void (void)</c></summary>
    internal void InitSyntaxVars() => throw Seam.NotPorted("syntax.c", "init_syntax_vars");

    /// <summary>C: <c>syntax_begin_pass</c>: <c>void (void)</c></summary>
    internal void SyntaxBeginPass() => throw Seam.NotPorted("syntax.c", "syntax_begin_pass");

    /// <summary>C: <c>syntax_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void SyntaxAllocateArrays() => throw Seam.NotPorted("syntax.c", "syntax_allocate_arrays");

    /// <summary>C: <c>syntax_free_arrays</c>: <c>void (void)</c></summary>
    internal void SyntaxFreeArrays() => throw Seam.NotPorted("syntax.c", "syntax_free_arrays");

}
