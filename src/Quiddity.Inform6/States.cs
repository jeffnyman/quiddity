// Ported from Inform 6.45: states.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static match_colon</c>: <c>int (void)</c></summary>
    internal int MatchColon() => throw Seam.NotPorted("states.c", "match_colon");

    /// <summary>C: <c>static match_open_bracket</c>: <c>void (void)</c></summary>
    internal void MatchOpenBracket() => throw Seam.NotPorted("states.c", "match_open_bracket");

    /// <summary>C: <c>match_close_bracket</c>: <c>void (void)</c></summary>
    internal void MatchCloseBracket() => throw Seam.NotPorted("states.c", "match_close_bracket");

    /// <summary>C: <c>static parse_action</c>: <c>void (void)</c></summary>
    internal void ParseAction() => throw Seam.NotPorted("states.c", "parse_action");

    /// <summary>C: <c>parse_label</c>: <c>int (void)</c></summary>
    internal int ParseLabel() => throw Seam.NotPorted("states.c", "parse_label");

    /// <summary>C: <c>static parse_print_z</c>: <c>void (int)</c></summary>
    internal void ParsePrintZ(int finally_return) => throw Seam.NotPorted("states.c", "parse_print_z");

    /// <summary>C: <c>static parse_print_g</c>: <c>void (int)</c></summary>
    internal void ParsePrintG(int finally_return) => throw Seam.NotPorted("states.c", "parse_print_g");

    /// <summary>C: <c>static parse_named_label_statements</c>: <c>int ()</c></summary>
    internal int ParseNamedLabelStatements() => throw Seam.NotPorted("states.c", "parse_named_label_statements");

    /// <summary>C: <c>static parse_statement_z</c>: <c>void (int, int)</c></summary>
    internal void ParseStatementZ(int break_label, int continue_label) => throw Seam.NotPorted("states.c", "parse_statement_z");

    /// <summary>C: <c>static parse_statement_g</c>: <c>void (int, int)</c></summary>
    internal void ParseStatementG(int break_label, int continue_label) => throw Seam.NotPorted("states.c", "parse_statement_g");

    /// <summary>C: <c>parse_statement</c>: <c>void (int, int)</c></summary>
    internal void ParseStatement(int break_label, int continue_label) => throw Seam.NotPorted("states.c", "parse_statement");

    /// <summary>C: <c>parse_statement_singleexpr</c>: <c>void (assembly_operand)</c></summary>
    internal void ParseStatementSingleexpr(AssemblyOperand AO) => throw Seam.NotPorted("states.c", "parse_statement_singleexpr");

    /// <summary>C: <c>init_states_vars</c>: <c>void (void)</c></summary>
    internal void InitStatesVars() => throw Seam.NotPorted("states.c", "init_states_vars");

    /// <summary>C: <c>states_begin_pass</c>: <c>void (void)</c></summary>
    internal void StatesBeginPass() => throw Seam.NotPorted("states.c", "states_begin_pass");

    /// <summary>C: <c>states_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void StatesAllocateArrays() => throw Seam.NotPorted("states.c", "states_allocate_arrays");

    /// <summary>C: <c>states_free_arrays</c>: <c>void (void)</c></summary>
    internal void StatesFreeArrays() => throw Seam.NotPorted("states.c", "states_free_arrays");

}
