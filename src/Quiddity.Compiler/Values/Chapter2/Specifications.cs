// Ported from Inform 7, values module: Chapter 2/Specifications.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public int Cco; // cco
    public TextStream? CSStageLaw; // c_s_stage_law
}

public static partial class Specifications
{
    public static ParseNode? FromKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Specifications__from_kind");

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__to_kind");

    public static Kind? RvalueToKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__rvalue_to_kind");

    public static Kind? ToTrueKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__to_true_kind");

    public static Kind? ToTrueKindDisambiguated(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__to_true_kind_disambiguated");

    public static int IsValue(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__is_value");

    public static int IsCondition(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__is_condition");

    public static int IsPhrasal(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__is_phrasal");

    public static int IsKindLike(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__is_kind_like");

    public static int IsDescriptionLike(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Specifications__is_description_like");

    public static int IsDescription(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Specifications__is_description");

    public static PcalcProp? ToProposition(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Specifications__to_proposition");

    public static InferenceSubject? ToSubject(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__to_subject");

    public static Instance? ObjectExactlyDescribedIfAny(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__object_exactly_described_if_any");

    public static ParseNode? NewNewVariableLike(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Specifications__new_new_variable_like");

    public static Kind? KindOfNewVariableLike(CompilerModule cm, ParseNode? S) =>
        throw Seam.NotPorted("Specifications__kind_of_new_variable_like");

    public static int IsNewVariableLike(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__is_new_variable_like");

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec) =>
        throw Seam.NotPorted("Specifications__write_out_in_English");

    public static void Law(CompilerModule cm, TextStream? L) =>
        throw Seam.NotPorted("Specifications__law");

    public static TextStream? LawApplied(CompilerModule cm) =>
        throw Seam.NotPorted("Specifications__law_applied");

    public static int CompareSpecificity(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int wontMix) =>
        throw Seam.NotPorted("Specifications__compare_specificity");

    public static ParseNode? Nothing(CompilerModule cm) =>
        throw Seam.NotPorted("Specifications__nothing");

    public static ParseNode? NewUNKNOWN(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Specifications__new_UNKNOWN");

    public static void PerformEvaluationInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("Specifications__perform_evaluation_internal_test");
}
