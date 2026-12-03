// Ported from Inform 7, assertions module: Chapter 8/Calculus Utilities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public static partial class PropositionsAbstract
{
    public static PcalcProp? ToMakeAKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Propositions__Abstract__to_make_a_kind");

    public static PcalcProp? ToMakeAVar(CompilerModule cm) =>
        throw Seam.NotPorted("Propositions__Abstract__to_make_a_var");

    public static PcalcProp? ToMakeAConst(CompilerModule cm) =>
        throw Seam.NotPorted("Propositions__Abstract__to_make_a_const");

    public static PcalcProp? ToCreateSomething(CompilerModule cm, Kind? K, Wording W) =>
        throw Seam.NotPorted("Propositions__Abstract__to_create_something");

    public static PcalcProp? PropToSetKind(CompilerModule cm, Kind? k) =>
        throw Seam.NotPorted("Propositions__Abstract__prop_to_set_kind");

    public static void AssertKindOfInstance(CompilerModule cm, Instance? I, Kind? k) =>
        throw Seam.NotPorted("Propositions__Abstract__assert_kind_of_instance");

    public static void AssertKindOfSubject(CompilerModule cm, InferenceSubject? inst, InferenceSubject? @new, PcalcProp? subjectTo) =>
        throw Seam.NotPorted("Propositions__Abstract__assert_kind_of_subject");

    public static PcalcProp? ToSetSimpleRelation(CompilerModule cm, BinaryPredicate? bp, Instance? I) =>
        throw Seam.NotPorted("Propositions__Abstract__to_set_simple_relation");

    public static PcalcProp? ToSetSimpleRelationTransposed(CompilerModule cm, BinaryPredicate? bp, Instance? I) =>
        throw Seam.NotPorted("Propositions__Abstract__to_set_simple_relation_transposed");

    public static PcalcProp? ToSetRelation(CompilerModule cm, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("Propositions__Abstract__to_set_relation");

    public static PcalcProp? ToProvideProperty(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Propositions__Abstract__to_provide_property");

    public static PcalcProp? ToSetProperty(CompilerModule cm, Property? prn, ParseNode? val) =>
        throw Seam.NotPorted("Propositions__Abstract__to_set_property");

    public static PcalcProp? ToPutEverywhere(CompilerModule cm) =>
        throw Seam.NotPorted("Propositions__Abstract__to_put_everywhere");

    public static PcalcProp? ToPutNowhere(CompilerModule cm) =>
        throw Seam.NotPorted("Propositions__Abstract__to_put_nowhere");

    public static PcalcProp? ToPutHere(CompilerModule cm) =>
        throw Seam.NotPorted("Propositions__Abstract__to_put_here");

    public static PcalcProp? FromPropertySubtree(CompilerModule cm, Property? prn, ParseNode? py) =>
        throw Seam.NotPorted("Propositions__Abstract__from_property_subtree");

    public static PcalcProp? FromPropertyList(CompilerModule cm, ParseNode? p, Kind? K) =>
        throw Seam.NotPorted("Propositions__Abstract__from_property_list");
}
