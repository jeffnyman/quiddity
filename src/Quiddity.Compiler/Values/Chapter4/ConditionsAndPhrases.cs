// Ported from Inform 7, values module: Chapter 4/Conditions and Phrases.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesNonterminals
{
    private int SConditionUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_condition_uncached_NTMC");

    private int SCondPureC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_cond_pure_NTMC");

    private int SCondWithChronologyR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_cond_with_chronology_NTMR");

    private int SCondAtomicC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_cond_atomic_NTMC");

    private int SNonexistentialPhraseToDecideC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_nonexistential_phrase_to_decide_NTMC");

    private int SExistentialPhraseToDecideC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_existential_phrase_to_decide_NTMC");

    private int ExistentialVerbPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("existential_verb_phrase_NTMC");

    private int SPhraseToDecideR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_phrase_to_decide_NTMR");

    private int SPhraseOptionInUseR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_phrase_option_in_use_NTMR");

    private int SCommandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_command_NTMC");

    private int SSayCommandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_say_command_NTMC");

    private int SAdaptiveTextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_adaptive_text_NTMC");

    private int AdaptiveAdjectiveR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("adaptive_adjective_NTMR");

    private int SToPhraseR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_to_phrase_NTMR");

    private int STextSubstitutionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_text_substitution_NTMR");
}

public static partial class SPCond
{
    public static ParseNode? SayAdjective(CompilerModule cm, Adjective? aph, Wording W) =>
        throw Seam.NotPorted("SPCond__say_adjective");

    public static ParseNode? SayVerb(CompilerModule cm, VerbConjugation? vc, int neg, VerbConjugation? mvc, Wording W) =>
        throw Seam.NotPorted("SPCond__say_verb");

    public static void AddIlist(CompilerModule cm, ParseNode? spec, ParseNode? p) =>
        throw Seam.NotPorted("SPCond__add_ilist");
}
