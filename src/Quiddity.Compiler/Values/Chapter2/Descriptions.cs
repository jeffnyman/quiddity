// Ported from Inform 7, values module: Chapter 2/Descriptions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public static partial class Descriptions
{
    public static ParseNode? FromProposition(CompilerModule cm, PcalcProp? prop, Wording W) =>
        throw Seam.NotPorted("Descriptions__from_proposition");

    public static PcalcProp? ToProposition(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__to_proposition");

    public static PcalcProp? ToUnboundProposition(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__to_unbound_proposition");

    public static void SetProposition(CompilerModule cm, ParseNode? spec, PcalcProp? prop) =>
        throw Seam.NotPorted("Descriptions__set_proposition");

    public static ParseNode? FromKind(CompilerModule cm, Kind? K, int composited) =>
        throw Seam.NotPorted("Descriptions__from_kind");

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__to_kind");

    public static int MakesKindExplicit(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__makes_kind_explicit");

    public static Kind? ExplicitKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__explicit_kind");

    public static ParseNode? FromInstance(CompilerModule cm, Instance? I, Wording W) =>
        throw Seam.NotPorted("Descriptions__from_instance");

    public static Instance? ToInstance(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__to_instance");

    public static ParseNode? ToRvalue(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__to_rvalue");

    public static int IsQualified(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__is_qualified");

    public static int IsKindLike(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__is_kind_like");

    public static int IsComplex(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__is_complex");

    public static int IsAdjectivesPlusKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__is_adjectives_plus_kind");

    public static int NumberOfAdjectivesAppliedTo(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__number_of_adjectives_applied_to");

    public static UnaryPredicate? FirstUnaryPredicate(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__first_unary_predicate");

    public static void AddToAdjectiveList(CompilerModule cm, UnaryPredicate? au, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__add_to_adjective_list");

    public static void AddToAdjectiveListW(CompilerModule cm, UnaryPredicate? au, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__add_to_adjective_list_w");

    public static void Quantify(CompilerModule cm, ParseNode? spec, Quantifier? q, int par) =>
        throw Seam.NotPorted("Descriptions__quantify");

    public static PcalcProp? GetInnerProp(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__get_inner_prop");

    public static PcalcProp? GetQuantifiedProp(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__get_quantified_prop");

    public static Quantifier? GetQuantifier(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__get_quantifier");

    public static int GetQuantificationParameter(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__get_quantification_parameter");

    public static void AttachCalling(CompilerModule cm, ParseNode? spec, Wording C) =>
        throw Seam.NotPorted("Descriptions__attach_calling");

    public static Wording GetCalling(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__get_calling");

    public static void ClearCalling(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__clear_calling");

    public static int MakesCallings(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__makes_callings");

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec) =>
        throw Seam.NotPorted("Descriptions__write_out_in_English");

    public static int CompareSpecificity(CompilerModule cm, ParseNode? spec1, ParseNode? spec2) =>
        throw Seam.NotPorted("Descriptions__compare_specificity");
}
