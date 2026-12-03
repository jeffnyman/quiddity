// Ported from Inform 7, imperative module: Chapter 2/Compile Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int CompileSpecAsConstant = 1; // COMPILE_SPEC_AS_CONSTANT
    public const int CompileSpecAsValue = 2; // COMPILE_SPEC_AS_VALUE
    public const int CompileSpecAsFreshValue = 3; // COMPILE_SPEC_AS_FRESH_VALUE

    public int CompileSpecInConstantMode; // compile_spec_in_constant_mode
    public int VmNonSupportProblemIssued; // VM_non_support_problem_issued
}

public static partial class CompileValues
{
    public static int CompilingInConstantMode(CompilerModule cm) =>
        throw Seam.NotPorted("CompileValues__compiling_in_constant_mode");

    public static void ToArrayEntryOfKind(CompilerModule cm, ParseNode? value, Kind? kWanted) =>
        throw Seam.NotPorted("CompileValues__to_array_entry_of_kind");

    public static void ToArrayEntry(CompilerModule cm, ParseNode? value) =>
        throw Seam.NotPorted("CompileValues__to_array_entry");

    public static void ConstantToHolster(CompilerModule cm, ValueHolster? VH, ParseNode? value, Kind? kWanted) =>
        throw Seam.NotPorted("CompileValues__constant_to_holster");

    public static InterPair ConstantToPair(CompilerModule cm, ParseNode? value, Kind? kWanted) =>
        throw Seam.NotPorted("CompileValues__constant_to_pair");

    public static InterPair ToPair(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("CompileValues__to_pair");

    public static void ToCodeVal(CompilerModule cm, ParseNode? value) =>
        throw Seam.NotPorted("CompileValues__to_code_val");

    public static void ToCodeValOfKind(CompilerModule cm, ParseNode? value, Kind? K) =>
        throw Seam.NotPorted("CompileValues__to_code_val_of_kind");

    public static void ToFreshCodeValOfKind(CompilerModule cm, ParseNode? value, Kind? K) =>
        throw Seam.NotPorted("CompileValues__to_fresh_code_val_of_kind");

    public static void ToCodeValInner(CompilerModule cm, ParseNode? value, Kind? K, int how) =>
        throw Seam.NotPorted("CompileValues__to_code_val_inner");

    public static void ToHolster(CompilerModule cm, ValueHolster? VH, ParseNode? value, int how) =>
        throw Seam.NotPorted("CompileValues__to_holster");

    public static ParseNode? CastConstant(CompilerModule cm, ParseNode? value, Kind? kWanted) =>
        throw Seam.NotPorted("CompileValues__cast_constant");

    public static ParseNode? CastNonconstant(CompilerModule cm, ParseNode? value, Kind? kWanted, ref int down) =>
        throw Seam.NotPorted("CompileValues__cast_nonconstant");

    public static void NoteThatKindIsUsed(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("CompileValues__note_that_kind_is_used");

    public static int TargetVMSupportsKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("CompileValues__target_VM_supports_kind");
}
