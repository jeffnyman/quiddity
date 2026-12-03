// Ported from Inform 7, assertions module: Chapter 3/Rule Placement Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int AnyRulePlacement = 1000001; // ANY_RULE_PLACEMENT
    public const int BadRulePlacement = 1000000; // BAD_RULE_PLACEMENT
}

public sealed partial class AssertionsNonterminals
{
    private int ListedInSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("listed_in_sentence_object_NTMC");

    private int NounphraseRuleListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("nounphrase_rule_list_NTMC");

    private int NpRuleTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("np_rule_tail_NTMC");

    private int NounphraseRuleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("nounphrase_rule_NTMC");

    private int SubstitutesForSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("substitutes_for_sentence_object_NTMC");

    private int SubstitutesForSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("substitutes_for_sentence_subject_NTMC");

    private int SubstitutesForSentenceObjectInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("substitutes_for_sentence_object_inner_NTMC");

    private int DoesNothingSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("does_nothing_sentence_object_NTMC");

    private int DoesNothingSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("does_nothing_sentence_subject_NTMC");

    private int ListedInSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("listed_in_sentence_subject_NTMC");

    private int ListedInSentenceObjectInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("listed_in_sentence_object_inner_NTMC");

    private int DestinationRulebookC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("destination_rulebook_NTMC");
}

public static partial class RulePlacement
{
    public static int ListedInSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("RulePlacement__listed_in_SMF");

    public static int SubstitutesForSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("RulePlacement__substitutes_for_SMF");

    public static void RequestSubstitute(CompilerModule cm, ParseNode? p1, ParseNode? p2, ParseNode? p3, int sense) =>
        throw Seam.NotPorted("RulePlacement__request_substitute");

    public static int DoesNothingSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("RulePlacement__does_nothing_SMF");

    public static int DoesNothingIfSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("RulePlacement__does_nothing_if_SMF");

    public static int DoesNothingUnlessSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("RulePlacement__does_nothing_unless_SMF");

    public static void ConstrainEffect(CompilerModule cm, ParseNode? p1, ParseNode? p2, int sense) =>
        throw Seam.NotPorted("RulePlacement__constrain_effect");

    public static void PlaceInRulebook(CompilerModule cm, ParseNode? p1, ParseNode? p2, int sense) =>
        throw Seam.NotPorted("RulePlacement__place_in_rulebook");
}
