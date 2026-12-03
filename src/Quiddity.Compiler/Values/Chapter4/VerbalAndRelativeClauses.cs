// Ported from Inform 7, values module: Chapter 4/Verbal and Relative Clauses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public int ForceAllSpNounPhrasesToBePhysical; // force_all_SP_noun_phrases_to_be_physical
    public ParseNode? PmDescLocalPastLocation; // PM_DescLocalPast_location
}

public sealed partial class ValuesNonterminals
{
    private int SSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_sentence_NTMC");

    private int SExistentialVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_existential_verb_tail_NTMC");

    private int SGeneralVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_general_verb_tail_NTMC");

    private int SUniversalTermC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_universal_term_NTMC");

    private int SNpWithRelativeClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_np_with_relative_clause_NTMC");

    private int SImpliedRelativeVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_implied_relative_verb_tail_NTMC");

    private int SRelativeVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_relative_verb_tail_NTMC");

    private int SPurelyPhysicalDescriptionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_purely_physical_description_NTMR");

    private int IfForcedPhysicalR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_forced_physical_NTMR");

    private int SNounPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_noun_phrase_NTMC");

    private int SNounPhraseNounlessC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_noun_phrase_nounless_NTMC");

    private int SDescriptiveNpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_descriptive_np_NTMC");
}

public static partial class SPVerb
{
    public static ParseNode? Marker(CompilerModule cm, VerbUsage? vu, Preposition? prep, ParseNode? np) =>
        throw Seam.NotPorted("SPVerb__marker");

    public static void CorrectForAdjectives(CompilerModule cm, ParseNode? A, ParseNode? B) =>
        throw Seam.NotPorted("SPVerb__correct_for_adjectives");

    public static ParseNode? ToSpecification(CompilerModule cm, int svNotSn, Wording W, ParseNode? A, ParseNode? B) =>
        throw Seam.NotPorted("SPVerb__to_specification");

    public static ParseNode? ToSpecificationInner(CompilerModule cm, int svNotSn, Wording W, ParseNode? A, ParseNode? B) =>
        throw Seam.NotPorted("SPVerb__to_specification_inner");

    public static void ThrowPastProblem(CompilerModule cm, int desc) =>
        throw Seam.NotPorted("SPVerb__throw_past_problem");

    public static void PerformSentenceInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("SPVerb__perform_sentence_internal_test");

    public static void PerformDescriptionInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("SPVerb__perform_description_internal_test");
}
