// Ported from Inform 7, imperative module: Chapter 3/Local Variable Slates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>locals_slate</c>.</summary>
public sealed class LocalsSlate
{
    public List<LocalVariable>? LocalVariableAllocation;
    public int ItVariableExists;
    public int ItsFormAllowed;
    public Wording ItPseudonym;
}

/// <summary>Upstream's <c>I7_local_variable</c>.</summary>
public sealed class I7LocalVariable
{
    public Wording Varname;
    public int NameHash;
    public Kind? KindAsDeclared;
    public int BlockScope;
    public int FreeAtEndOfScope;
    public int Protected;
    public int ParsedRecently;
}

/// <summary>Upstream's <c>local_variable</c>.</summary>
public sealed class LocalVariable
{
    public int Allocated;
    public int LvPurpose;
    public int IndexWithThisPurpose;
    public TextStream? Identifier;
    public TextStream? CommentOnUse;
    public I7LocalVariable CurrentUsage = new();
}

public sealed partial class ImperativeModule
{
    public const int TokenCallParameterLv = 1; // TOKEN_CALL_PARAMETER_LV
    public const int OtherCallParameterLv = 2; // OTHER_CALL_PARAMETER_LV
    public const int LetValueLv = 3; // LET_VALUE_LV
    public const int InternalUseLv = 4; // INTERNAL_USE_LV
}

public static partial class LocalVariableSlates
{
    public static void ClearI7Local(CompilerModule cm, I7LocalVariable? i7Local, Wording W, Kind? K) =>
        throw Seam.NotPorted("LocalVariableSlates__clear_I7_local");

    public static void NameLv(CompilerModule cm, TextStream? OUT, int purpose, int ix) =>
        throw Seam.NotPorted("LocalVariableSlates__name_lv");

    public static int Size(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariableSlates__size");

    public static LocalsSlate? New(CompilerModule cm) =>
        throw Seam.NotPorted("LocalVariableSlates__new");

    public static void DeepCopy(CompilerModule cm, LocalsSlate? slateTo, LocalsSlate? slateFrom) =>
        throw Seam.NotPorted("LocalVariableSlates__deep_copy");

    public static void Append(CompilerModule cm, StackFrame? frameTo, StackFrame? frameFrom) =>
        throw Seam.NotPorted("LocalVariableSlates__append");

    public static LocalVariable? AllocateI7Local(CompilerModule cm, LocalsSlate? slate, int purpose, Wording W, Kind? K, TextStream? overrideIdentifier, int overrideIndex) =>
        throw Seam.NotPorted("LocalVariableSlates__allocate_I7_local");

    public static LocalVariable? FindInterIdentifier(CompilerModule cm, LocalsSlate? slate, TextStream? identifier, int purpose) =>
        throw Seam.NotPorted("LocalVariableSlates__find_Inter_identifier");

    public static LocalVariable? FindAnyInterIdentifier(CompilerModule cm, LocalsSlate? slate, TextStream? name) =>
        throw Seam.NotPorted("LocalVariableSlates__find_any_Inter_identifier");

    public static LocalVariable? EnsureInterIdentifier(CompilerModule cm, LocalsSlate? slate, TextStream? identifier, int purpose) =>
        throw Seam.NotPorted("LocalVariableSlates__ensure_Inter_identifier");

    public static void DeallocateI7Local(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariableSlates__deallocate_I7_local");

    public static void DeallocateAll(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariableSlates__deallocate_all");

    public static void SetScopeTo(CompilerModule cm, LocalVariable? lvar, int s) =>
        throw Seam.NotPorted("LocalVariableSlates__set_scope_to");

    public static void FreeAtEndOfScope(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariableSlates__free_at_end_of_scope");

    public static void EndScope(CompilerModule cm, int s) =>
        throw Seam.NotPorted("LocalVariableSlates__end_scope");

    public static void DeclareAllParameters(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariableSlates__declare_all_parameters");

    public static void DeclareAll(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariableSlates__declare_all");

    public static void DeclareAllWithPurpose(CompilerModule cm, StackFrame? frame, int p) =>
        throw Seam.NotPorted("LocalVariableSlates__declare_all_with_purpose");

    public static InterSymbol? DeclareOne(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariableSlates__declare_one");

    public static void EmitAllParameters(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariableSlates__emit_all_parameters");

    public static void EmitAllWithPurpose(CompilerModule cm, StackFrame? frame, int p) =>
        throw Seam.NotPorted("LocalVariableSlates__emit_all_with_purpose");
}
