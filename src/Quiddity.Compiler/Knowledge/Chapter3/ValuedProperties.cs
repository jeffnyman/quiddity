// Ported from Inform 7, knowledge module: Chapter 3/Valued Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>value_property_data</c>.</summary>
public sealed class ValuePropertyData : Allocated
{
    public Kind? PropertyValueKind;
    public BinaryPredicate? SettingBp;
    public BinaryPredicate? RelationWhoseStateThisStores;
    public ConditionOfSubject? AsConditionOfSubject;
    public int NameCoincidesWithKind;
}

public static partial class ValueProperties
{
    public static ValuePropertyData? NewValueData(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("ValueProperties__new_value_data");

    public static Property? Obtain(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ValueProperties__obtain");

    public static Property? ObtainWithinKind(CompilerModule cm, Wording W, Kind? K) =>
        throw Seam.NotPorted("ValueProperties__obtain_within_kind");

    public static Property? NewNameless(CompilerModule cm, TextStream? interIdentifier, Kind? K) =>
        throw Seam.NotPorted("ValueProperties__new_nameless");

    public static Property? NewNamelessUsing(CompilerModule cm, Kind? K, PackageRequest? R, InterName? @using) =>
        throw Seam.NotPorted("ValueProperties__new_nameless_using");

    public static void MakeSettingBp(CompilerModule cm, Property? prn, Wording W) =>
        throw Seam.NotPorted("ValueProperties__make_setting_bp");

    public static BinaryPredicate? GetSettingBp(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("ValueProperties__get_setting_bp");

    public static Kind? Kind(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("ValueProperties__kind");

    public static void SetKind(CompilerModule cm, Property? prn, Kind? K) =>
        throw Seam.NotPorted("ValueProperties__set_kind");

    public static void MakeCoincideWithKind(CompilerModule cm, Property? prn, Kind? K) =>
        throw Seam.NotPorted("ValueProperties__make_coincide_with_kind");

    public static int CoincidesWithKind(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("ValueProperties__coincides_with_kind");

    public static void SetStoredRelation(CompilerModule cm, Property? prn, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ValueProperties__set_stored_relation");

    public static BinaryPredicate? GetStoredRelation(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("ValueProperties__get_stored_relation");

    public static void Assert(CompilerModule cm, Property? prn, InferenceSubject? owner, ParseNode? val, int certainty) =>
        throw Seam.NotPorted("ValueProperties__assert");
}
