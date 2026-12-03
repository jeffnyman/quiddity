// Ported from Inform 7, runtime module: Chapter 5/Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>nonlocal_variable_emission</c>.</summary>
public sealed class NonlocalVariableEmission
{
    public InterName? InameForm;
    public int NothingForm;
    public InterName? ShvSetID;
    public int ShvIndex;
    public int AllowAccessEvenIfDoesNotExist;
    public int UseOwnIname;
}

/// <summary>Upstream's <c>variable_compilation_data</c>.</summary>
public sealed class VariableCompilationData
{
    public PackageRequest? NlvPackage;
    public InterName? NlvIname;
    public int HierarchyLocationId;
    public int NlvNameTranslated;
    public NonlocalVariableEmission RvalueNve = new();
    public NonlocalVariableEmission LvalueNve = new();
    public TextStream? NlvWriteSchema;
    public int VarIsInitialisableAnyway;
}

public sealed partial class RuntimeNonterminals
{
    private int ValueUnderstoodVariableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("value_understood_variable_name_NTMC");
}

public static partial class RTVariables
{
    public static NonlocalVariableEmission? DefaultNve(CompilerModule cm) =>
        throw Seam.NotPorted("RTVariables__default_nve");

    public static NonlocalVariableEmission? NveFromNothing(CompilerModule cm) =>
        throw Seam.NotPorted("RTVariables__nve_from_nothing");

    public static NonlocalVariableEmission? NveFromIname(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("RTVariables__nve_from_iname");

    public static NonlocalVariableEmission? NveFromMstack(CompilerModule cm, InterName? iname, int index, int allowAccessEvenIfDoesNotExist) =>
        throw Seam.NotPorted("RTVariables__nve_from_mstack");

    public static NonlocalVariableEmission? NveFromOwnIname(CompilerModule cm) =>
        throw Seam.NotPorted("RTVariables__nve_from_own_iname");

    public static void SetNVE(CompilerModule cm, NonlocalVariable? nlv, NonlocalVariableEmission? nve) =>
        throw Seam.NotPorted("RTVariables__set_NVE");

    public static void StoreInThisIname(CompilerModule cm, NonlocalVariable? nlv, InterName? iname) =>
        throw Seam.NotPorted("RTVariables__store_in_this_iname");

    public static void UnderstoodVariable(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__understood_variable");

    public static void IdentifierTranslates(CompilerModule cm, NonlocalVariable? nlv, TextStream? name) =>
        throw Seam.NotPorted("RTVariables__identifier_translates");

    public static void SetNVEFromExisting(CompilerModule cm, NonlocalVariable? nlv, NonlocalVariable? other) =>
        throw Seam.NotPorted("RTVariables__set_NVE_from_existing");

    public static void TieNLVToSharedVariable(CompilerModule cm, NonlocalVariable? nlv, SharedVariable? shv) =>
        throw Seam.NotPorted("RTVariables__tie_NLV_to_shared_variable");

    public static void CompileNVEAsVal(CompilerModule cm, NonlocalVariable? nlv, NonlocalVariableEmission? nve) =>
        throw Seam.NotPorted("RTVariables__compile_NVE_as_val");

    public static void SetWriteSchema(CompilerModule cm, NonlocalVariable? nlv, TextStream? sch) =>
        throw Seam.NotPorted("RTVariables__set_write_schema");

    public static TextStream? GetWriteSchema(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__get_write_schema");

    public static VariableCompilationData? NewCompilationData(CompilerModule cm) =>
        throw Seam.NotPorted("RTVariables__new_compilation_data");

    public static void SetHierarchyLocation(CompilerModule cm, NonlocalVariable? nlv, int hl) =>
        throw Seam.NotPorted("RTVariables__set_hierarchy_location");

    public static PackageRequest? Package(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__package");

    public static InterName? Iname(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__iname");

    public static void MakeInitialisable(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__make_initialisable");

    public static int StoredInOwnIname(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__stored_in_own_iname");

    public static int IsInitialisable(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__is_initialisable");

    public static int Compile(CompilerModule cm, InferenceSubjectFamily? f, int ignored) =>
        throw Seam.NotPorted("RTVariables__compile");

    public static void InitialValueAsArrayEntry(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__initial_value_as_array_entry");

    public static void InitialValueAsVal(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__initial_value_as_val");

    public static InterPair InitialValueAsPair(CompilerModule cm, InterName? iname, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__initial_value_as_pair");

    public static void HolsterInitialValue(CompilerModule cm, ValueHolster? VH, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTVariables__holster_initial_value");
}
