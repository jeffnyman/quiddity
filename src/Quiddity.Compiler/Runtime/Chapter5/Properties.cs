// Ported from Inform 7, runtime module: Chapter 5/Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>property_compilation_data</c>.</summary>
public sealed class PropertyCompilationData
{
    public PackageRequest? PropPackage;
    public InterName? PropIname;
    public TextStream? Translation;
    public TextStream? Accessed;
    public InterName? AccessibilityIname;
    public int DoNotCompile;
    public int Translated;
    public int ImplementedAsAttribute;
    public int StoreInNegation;
    public int VisitedOnTraverse;
    public int UseNonTypesafe0;
    public int IncludeInIndex;
    public int IndexedAlready;
}

public static partial class RTProperties
{
    public static void InitialisePcd(CompilerModule cm, Property? prn, PackageRequest? pkg, InterName? iname, TextStream? translation) =>
        throw Seam.NotPorted("RTProperties__initialise_pcd");

    public static PackageRequest? Package(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__package");

    public static InterName? Iname(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__iname");

    public static void DoNotCompile(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__do_not_compile");

    public static int CanBeCompiled(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__can_be_compiled");

    public static int StoredInNegation(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__stored_in_negation");

    public static void StoreInNegation(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__store_in_negation");

    public static void SetTranslation(CompilerModule cm, Property? prn, TextStream? T) =>
        throw Seam.NotPorted("RTProperties__set_translation");

    public static void SetTranslationAndMakeAvailable(CompilerModule cm, Property? prn, TextStream? T) =>
        throw Seam.NotPorted("RTProperties__set_translation_and_make_available");

    public static int HasBeenTranslated(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__has_been_translated");

    public static TextStream? CurrentTranslation(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__current_translation");

    public static void SetAccessible(CompilerModule cm, Property? prn, Wording W) =>
        throw Seam.NotPorted("RTProperties__set_accessible");

    public static InterName? AccessibilityIname(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__accessibility_iname");

    public static int IsShownInIndex(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__is_shown_in_index");

    public static void DontShowInIndex(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__dont_show_in_index");

    public static void SetIndexedAlreadyFlag(CompilerModule cm, Property? prn, int state) =>
        throw Seam.NotPorted("RTProperties__set_indexed_already_flag");

    public static int GetIndexedAlreadyFlag(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__get_indexed_already_flag");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTProperties__compile");

    public static void UseNonTypesafe0(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__use_non_typesafe_0");

    public static int UsesNonTypesafe0(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTProperties__uses_non_typesafe_0");

    public static int CompileVpDefaultValue(CompilerModule cm, ValueHolster? VH, Property? prn) =>
        throw Seam.NotPorted("RTProperties__compile_vp_default_value");

    public static int TestPropertyValueSchema(CompilerModule cm, AnnotatedI6Schema? asch, Property? prn) =>
        throw Seam.NotPorted("RTProperties__test_property_value_schema");

    public static int SetPropertyValueSchema(CompilerModule cm, AnnotatedI6Schema? asch, Property? prn) =>
        throw Seam.NotPorted("RTProperties__set_property_value_schema");

    public static void WriteEitherOrSchemas(CompilerModule cm, AdjectiveMeaning? am, Property? prn, int T) =>
        throw Seam.NotPorted("RTProperties__write_either_or_schemas");

    public static int TestProvisionSchema(CompilerModule cm, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("RTProperties__test_provision_schema");
}
