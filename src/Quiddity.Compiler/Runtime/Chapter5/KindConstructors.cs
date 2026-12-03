// Ported from Inform 7, runtime module: Chapter 5/Kind Constructors.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>kind_constructor_compilation_data</c>.</summary>
public sealed class KindConstructorCompilationData
{
    public PackageRequest? KcPackage;
    public InterName? XrefIname;
    public InterName? WeakIDIname;
    public InterName? FirstInstanceIname;
    public InterName? NextInstanceIname;
    public InterName? BaseIKIname;
    public InterName? IcountIname;
    public InterName? InstancesArrayIname;
    public InterName? InstanceListIname;
    public InterName? IndexingFnIname;
    public InterName? IncrementFnIname;
    public InterName? DecrementFnIname;
    public InterName? DefaultValueFnIname;
    public InterName? RandomValueFnIname;
    public InterName? ComparisonFnIname;
    public InterName? PrintFnIname;
    public InterName? DebugPrintFnIname;
    public InterName? ShowmeFnIname;
    public InterName? GPRIname;
    public int GPRRequired;
    public InterName? InstanceGPRIname;
    public InterName? RecognitionOnlyGPRIname;
    public InterName? DistinguisherFunctionIname;
    public int DeclarationSequenceNumber;
    public int NonstandardEnumeration;
    public int EnumerationChecked;
    public int PermissionsEmitted;
    public TextStream? AccessibilityName;
}

public sealed partial class RuntimeModule
{
    public int GprCompilationEnabled; // GPR_compilation_enabled
    public uint KindSequenceCounter; // kind_sequence_counter
}

public sealed partial class RuntimeNonterminals
{
    private int TraditionalClassNumberC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("traditional_class_number_NTMC");
}

public static partial class RTKindConstructors
{
    public static KindConstructorCompilationData? NewCompilationData(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__new_compilation_data");

    public static void SetAccessibilityName(CompilerModule cm, Kind? K, TextStream? name) =>
        throw Seam.NotPorted("RTKindConstructors__set_accessibility_name");

    public static PackageRequest? KindPackage(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__kind_package");

    public static PackageRequest? Package(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__package");

    public static InterName? InameOfKitFunction(CompilerModule cm, Kind? K, TextStream? identifier) =>
        throw Seam.NotPorted("RTKindConstructors__iname_of_kit_function");

    public static InterName? XrefIname(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__xref_iname");

    public static InterName? WeakIDIname(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__weak_ID_iname");

    public static InterName? IncrementFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__increment_fn_iname");

    public static InterName? DecrementFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__decrement_fn_iname");

    public static InterName? DefaultValueFnIname(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__default_value_fn_iname");

    public static InterName? RandomValueFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__random_value_fn_iname");

    public static int ComparisonFunctionProvidedByKit(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__comparison_function_provided_by_kit");

    public static InterName? ComparisonFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__comparison_fn_iname");

    public static InterName? CreateFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__create_fn_iname");

    public static InterName? CastFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__cast_fn_iname");

    public static InterName? CopyFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__copy_fn_iname");

    public static InterName? QuickCopyFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__quick_copy_fn_iname");

    public static InterName? CopyShortBlockFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__copy_short_block_fn_iname");

    public static InterName? DestroyFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__destroy_fn_iname");

    public static InterName? MakeMutableFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__make_mutable_fn_iname");

    public static InterName? HashFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__hash_fn_iname");

    public static InterName? LongBlockSizeFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__long_block_size_fn_iname");

    public static InterName? SerialiseFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__serialise_fn_iname");

    public static InterName? UnserialiseFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__unserialise_fn_iname");

    public static InterName? FirstInstanceIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__first_instance_iname");

    public static InterName? NextInstanceIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__next_instance_iname");

    public static InterName? BaseIKIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__base_IK_iname");

    public static InterName? CreateBaseIKIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__create_base_IK_iname");

    public static InterName? IcountIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__icount_iname");

    public static InterName? CreateIcountIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__create_icount_iname");

    public static InterName? InstancesArrayIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__instances_array_iname");

    public static InterName? ListIname(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__list_iname");

    public static void SetListIname(CompilerModule cm, KindConstructor? kc, InterName? iname) =>
        throw Seam.NotPorted("RTKindConstructors__set_list_iname");

    public static InterName? IndexingFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__indexing_fn_iname");

    public static InterName? PrintingFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__printing_fn_iname");

    public static InterName? ObtainPrintingFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__obtain_printing_fn_iname");

    public static InterName? DebugPrintFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__debug_print_fn_iname");

    public static InterName? ObtainDebugPrintFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__obtain_debug_print_fn_iname");

    public static InterName? ShowmeFnIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__showme_fn_iname");

    public static void EnableParsing(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindConstructors__enable_parsing");

    public static int GPRCompilationEnabled(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindConstructors__GPR_compilation_enabled");

    public static int GPRProvidedByKit(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__GPR_provided_by_kit");

    public static InterName? GPRIname(CompilerModule cm, Kind? K, int requireExistence) =>
        throw Seam.NotPorted("RTKindConstructors__GPR_iname");

    public static void RequireGPRs(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__require_GPRs");

    public static InterName? CreateGPRIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__create_GPR_iname");

    public static InterName? InstanceGPRIname(CompilerModule cm, Kind? K, int requireExistence) =>
        throw Seam.NotPorted("RTKindConstructors__instance_GPR_iname");

    public static int RecognitionOnlyGPRProvidedByKit(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__recognition_only_GPR_provided_by_kit");

    public static InterName? RecognitionOnlyGPRIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__recognition_only_GPR_iname");

    public static int DistinguisherFunctionProvidedByKit(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__distinguisher_function_provided_by_kit");

    public static InterName? DistinguisherFunctionIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__distinguisher_function_iname");

    public static int IsSubkindOfObject(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__is_subkind_of_object");

    public static int IsObject(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__is_object");

    public static int EnumerationSize(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__enumeration_size");

    public static void SetExplicitRuntimeInstanceValue(CompilerModule cm, Kind? K, Instance? I, int val) =>
        throw Seam.NotPorted("RTKindConstructors__set_explicit_runtime_instance_value");

    public static int IsNonstandardEnumeration(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__is_nonstandard_enumeration");

    public static void MakeEnumerationEntries(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__make_enumeration_entries");

    public static void AssignDeclarationSequenceNumbers(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindConstructors__assign_declaration_sequence_numbers");

    public static void AssignDsnR(CompilerModule cm, ref int N, InferenceSubject? within) =>
        throw Seam.NotPorted("RTKindConstructors__assign_dsn_r");

    public static int TraditionalClassNumber(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindConstructors__traditional_class_number");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindConstructors__compile");

    public static void IndexName(CompilerModule cm, TextStream? OUT, Kind? K, int plural) =>
        throw Seam.NotPorted("RTKindConstructors__index_name");

    public static void ApplyMultiplicationRuleMetadata(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindConstructors__apply_multiplication_rule_metadata");

    public static void CompilePermissions(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindConstructors__compile_permissions");

    public static void CompilePermissionsR(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindConstructors__compile_permissions_r");
}
