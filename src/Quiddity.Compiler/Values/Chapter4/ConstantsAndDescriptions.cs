// Ported from Inform 7, values module: Chapter 4/Constants and Descriptions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int ConstantValBitmap = 293632; // CONSTANT_VAL_BITMAP

    public Kind? SAdjDomain; // s_adj_domain
    public ParseNode? PmDefiniteCommonNounIssuedAt; // PM_DefiniteCommonNoun_issued_at
    public ParseNode? PmSpecificCallingIssuedAt; // PM_SpecificCalling_issued_at
    public ParseNode? PmPastSubordinateIssuedAt; // PM_PastSubordinate_issued_at
}

public sealed partial class ValuesNonterminals
{
    private int SConstantValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_constant_value_NTMC");

    private int SMiscellaneousProperNounR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_miscellaneous_proper_noun_NTMR");

    private int SNamedConstantR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_named_constant_NTMR");

    private int SRulebookOutcomeNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_rulebook_outcome_name_NTMR");

    private int SUseOptionNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_use_option_name_NTMR");

    private int SRuleNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_rule_name_NTMR");

    private int STableColumnNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_table_column_name_NTMR");

    private int PropertyNameAsNounPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("property_name_as_noun_phrase_NTMC");

    private int SPropertyNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_property_name_NTMR");

    private int SAdjectiveListAsDescC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_adjective_list_as_desc_NTMC");

    private int SAdjectiveListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_adjective_list_NTMC");

    private int SAdjectiveListUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_adjective_list_unarticled_NTMC");

    private int SAdjectiveR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_adjective_NTMR");

    private int SQualifiableNounC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_qualifiable_noun_NTMC");

    private int SQualifiableCommonNounC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_qualifiable_common_noun_NTMC");

    private int SQualifiableProperNounC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_qualifiable_proper_noun_NTMC");

    private int SApplicableAdjectiveListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_applicable_adjective_list_NTMC");

    private int SDescriptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_description_NTMC");

    private int SDescUncompositeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_uncomposite_NTMC");

    private int SDescUncompositeInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_uncomposite_inner_NTMC");

    private int SDescUncalledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_uncalled_NTMC");

    private int SDescUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_unspecified_NTMC");

    private int SCommonDescUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_common_desc_unspecified_NTMC");

    private int SProperDescUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_proper_desc_unspecified_NTMC");

    private int IfMultiplicitousR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_multiplicitous_NTMR");

    private int SDescNounlessC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_nounless_NTMC");

    private int SDescNounlessUncompositeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_nounless_uncomposite_NTMC");

    private int SDescNounlessUncalledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_nounless_uncalled_NTMC");

    private int SDescNounlessUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_desc_nounless_unspecified_NTMC");

    private int SCallingNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_calling_name_NTMC");

    private int SSpecifierR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_specifier_NTMR");

    private int SSpecifyingNounR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_specifying_noun_NTMR");
}

public static partial class SPDesc
{
    public static ParseNode? JoinAdjlist(CompilerModule cm, ParseNode? A, ParseNode? B) =>
        throw Seam.NotPorted("SPDesc__join_adjlist");

    public static ParseNode? JoinAdjlistW(CompilerModule cm, ParseNode? A, ParseNode? B) =>
        throw Seam.NotPorted("SPDesc__join_adjlist_w");

    public static ParseNode? MakeAdjlist(CompilerModule cm, ParseNode? A, Wording W) =>
        throw Seam.NotPorted("SPDesc__make_adjlist");

    public static ParseNode? NegateAdjlist(CompilerModule cm, ParseNode? A) =>
        throw Seam.NotPorted("SPDesc__negate_adjlist");

    public static ParseNode? AddAdjlist(CompilerModule cm, ParseNode? spec, ParseNode? adjlist) =>
        throw Seam.NotPorted("SPDesc__add_adjlist");

    public static ParseNode? AddAdjlistW(CompilerModule cm, ParseNode? spec, ParseNode? adjlist) =>
        throw Seam.NotPorted("SPDesc__add_adjlist_w");

    public static int AdjlistAppliesToKind(CompilerModule cm, ParseNode? A, Kind? K) =>
        throw Seam.NotPorted("SPDesc__adjlist_applies_to_kind");
}
