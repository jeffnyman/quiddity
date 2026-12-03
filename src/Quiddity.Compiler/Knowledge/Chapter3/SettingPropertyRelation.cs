// Ported from Inform 7, knowledge module: Chapter 3/Setting Property Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>property_setting_bp_data</c>.</summary>
public sealed class PropertySettingBpData : Allocated
{
    public Wording PropertyPendingText;
    public Property? SetProperty;
}

public sealed partial class KnowledgeModule
{
    public BpFamily? PropertySettingBpFamily; // property_setting_bp_family
}

public sealed partial class KnowledgeNonterminals
{
    private int RelationPropertyNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relation_property_name_NTMC");
}

public static partial class SettingPropertyRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("SettingPropertyRelations__start");

    public static int BpSetsAProperty(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("SettingPropertyRelations__bp_sets_a_property");

    public static void Stock(CompilerModule cm, BpFamily? self, int n) =>
        throw Seam.NotPorted("SettingPropertyRelations__stock");

    public static BinaryPredicate? MakeSetPropertyBP(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("SettingPropertyRelations__make_set_property_BP");

    public static BinaryPredicate? FindSetPropertyBP(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("SettingPropertyRelations__find_set_property_BP");

    public static void FixPropertyBp(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("SettingPropertyRelations__fix_property_bp");

    public static BinaryPredicate? MakeSetNamelessPropertyBP(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("SettingPropertyRelations__make_set_nameless_property_BP");

    public static void SetPropertyBPSchemas(CompilerModule cm, BinaryPredicate? bp, Property? prn) =>
        throw Seam.NotPorted("SettingPropertyRelations__set_property_BP_schemas");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("SettingPropertyRelations__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("SettingPropertyRelations__assert");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("SettingPropertyRelations__schema");
}
