// Ported from Inform 7, values module: Chapter 2/Lvalues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public static partial class Lvalues
{
    public static ParseNode? NewLOCALVARIABLE(CompilerModule cm, Wording W, LocalVariable? lvar) =>
        throw Seam.NotPorted("Lvalues__new_LOCAL_VARIABLE");

    public static ParseNode? NewActualNONLOCALVARIABLE(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("Lvalues__new_actual_NONLOCAL_VARIABLE");

    public static LocalVariable? GetLocalVariableIfAny(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__get_local_variable_if_any");

    public static ParseNode? NewTABLEENTRY(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Lvalues__new_TABLE_ENTRY");

    public static ParseNode? NewLISTENTRY(CompilerModule cm, ParseNode? owner, ParseNode? index) =>
        throw Seam.NotPorted("Lvalues__new_LIST_ENTRY");

    public static ParseNode? NewPROPERTYVALUE(CompilerModule cm, ParseNode? prop, ParseNode? owner) =>
        throw Seam.NotPorted("Lvalues__new_PROPERTY_VALUE");

    public static ParseNode? UnderlyingProperty(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__underlying_property");

    public static int IsLvalue(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__is_lvalue");

    public static uint GetStorageForm(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__get_storage_form");

    public static int IsActualNONLOCALVARIABLE(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__is_actual_NONLOCAL_VARIABLE");

    public static NonlocalVariable? GetNonlocalVariableIfAny(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__get_nonlocal_variable_if_any");

    public static int IsConstantNONLOCALVARIABLE(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__is_constant_NONLOCAL_VARIABLE");

    public static int IsGlobalVariable(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__is_global_variable");

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__write_out_in_English");

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Lvalues__to_kind");
}
