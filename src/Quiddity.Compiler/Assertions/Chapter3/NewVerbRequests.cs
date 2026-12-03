// Ported from Inform 7, assertions module: Chapter 3/New Verb Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int NewImperativeVerb = 1; // NEW_IMPERATIVE_VERB
    public const int NewSvoVerb = 2; // NEW_SVO_VERB
    public const int NewOperatorVerb = 3; // NEW_OPERATOR_VERB
    public const int PropVerbm = 1; // PROP_VERBM
    public const int RelVerbm = 2; // REL_VERBM
    public const int VmVerbm = 3; // VM_VERBM
    public const int BuiltinVerbm = 4; // BUILTIN_VERBM
    public const int NoneVerbm = 5; // NONE_VERBM
    public const int MaxWordsInVerb = 28; // MAX_WORDS_IN_VERB
}

public sealed partial class AssertionsNonterminals
{
    private int NewVerbSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_verb_sentence_object_NTMC");

    private int NewVerbSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_verb_sentence_object_unarticled_NTMC");

    private int VerbMeansSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("verb_means_sentence_subject_NTMC");

    private int VerbMeansSentenceSubjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("verb_means_sentence_subject_unarticled_NTMC");

    private int VerbImpliesSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("verb_implies_sentence_subject_NTMC");

    private int InfinitiveDeclarationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("infinitive_declaration_NTMC");

    private int InfinitiveUsageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("infinitive_usage_NTMC");

    private int VerbDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("verb_definition_NTMC");

    private int ConjugationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("conjugation_NTMC");

    private int ParticipleLikeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("participle_like_NTMC");
}

public static partial class NewVerbRequests
{
    public static int NewVerbSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("NewVerbRequests__new_verb_SMF");

    public static int VerbMeansSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("NewVerbRequests__verb_means_SMF");

    public static void ParseNew(CompilerModule cm, int usage, ParseNode? V) =>
        throw Seam.NotPorted("NewVerbRequests__parse_new");
}
