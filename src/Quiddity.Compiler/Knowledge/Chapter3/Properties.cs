// Ported from Inform 7, knowledge module: Chapter 3/Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>property</c>.</summary>
public sealed class Property : Allocated
{
    public Wording Name;
    public int HasOfInTheName;
    public int InterLevelOnly;
    public ParseNode? WhereCreated;
    public List<PropertyPermission>? Permissions;
    public EitherOrPropertyData? EitherOrData;
    public ValuePropertyData? ValueData;
    public PropertyCompilationData CompilationData = new();
    public PossessionMarker Pom = new();
}

public sealed partial class KnowledgeModule
{
    public Property? PDescription; // P_description
    public Property? PSpecification; // P_specification
    public Property? PIndefiniteAppearanceText; // P_indefinite_appearance_text
    public Property? PVariableInitialValue; // P_variable_initial_value
    public Property? PGrammaticalGender; // P_grammatical_gender
}

public sealed partial class KnowledgeNonterminals
{
    private int NotablePropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_properties_NTMC");

    private int PropertyNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("property_name_construction_NTMC");

    private int PropertyNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("property_name_NTMR");

    private int EitherOrPropertyNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("either_or_property_name_NTMR");

    private int ValuePropertyNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("value_property_name_NTMR");

    private int PropertyNameVR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("property_name_v_NTMR");

    private int NameLookingLikePropertyTestC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("name_looking_like_property_test_NTMC");

    private int AmbiguousPropertyNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("ambiguous_property_name_NTMR");
}

public static partial class Properties
{
    public static Property? Obtain(CompilerModule cm, Wording W, int valued) =>
        throw Seam.NotPorted("Properties__obtain");

    public static Property? Create(CompilerModule cm, Wording W, PackageRequest? usingPackage, InterName? usingIname, int eo, TextStream? translation) =>
        throw Seam.NotPorted("Properties__create");

    public static Kind? ToKind(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__to_kind");

    public static Kind? KindOfContents(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__kind_of_contents");

    public static int MatchLongest(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Properties__match_longest");

    public static List<object>? GetPermissions(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__get_permissions");

    public static Wording GetName(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__get_name");

    public static PossessionMarker? GetPossessionMarker(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__get_possession_marker");

    public static int IsEitherOr(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__is_either_or");

    public static int IsValueProperty(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__is_value_property");

    public static void Log(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__log");

    public static void LogBasicPname(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Properties__log_basic_pname");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("Properties__translates");

    public static void AccessibleAs(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("Properties__accessible_as");

    public static void CompileInferredValue(CompilerModule cm, ValueHolster? VH, InferenceSubject? infs, Property? prn) =>
        throw Seam.NotPorted("Properties__compile_inferred_value");

    public static int CompilePropertyValueInner(CompilerModule cm, ValueHolster? VH, InferenceSubject? infs, Property? prn) =>
        throw Seam.NotPorted("Properties__compile_property_value_inner");

    public static int CanNameCoincideWithKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Properties__can_name_coincide_with_kind");

    public static Property? PropertyWithSameNameAs(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Properties__property_with_same_name_as");

    public static void MarkKindAsHavingSameNameAs(CompilerModule cm, Kind? K, Property? P) =>
        throw Seam.NotPorted("Properties__mark_kind_as_having_same_name_as");

    public static void SetTranslation(CompilerModule cm, Property? prn, WideText t) =>
        throw Seam.NotPorted("Properties__set_translation");

    public static void SetTranslationFromText(CompilerModule cm, Property? prn, TextStream? t) =>
        throw Seam.NotPorted("Properties__set_translation_from_text");
}
