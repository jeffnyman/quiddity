// Ported from Inform 7, assertions module: Chapter 3/Translation Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int TransKind = 1; // TRANS_KIND
    public const int TransInstance = 2; // TRANS_INSTANCE
    public const int TranslationDeprecatedForm = 1; // TRANSLATION_DEPRECATED_FORM
    public const int TranslationDefinedByForm = 2; // TRANSLATION_DEFINED_BY_FORM
    public const int TranslationAccessibleToForm = 3; // TRANSLATION_ACCESSIBLE_TO_FORM
    public const int InterNamingSmft = 4; // INTER_NAMING_SMFT
    public const int InvalidI6tr = -1; // INVALID_I6TR
    public const int PropertyI6tr = 0; // PROPERTY_I6TR
    public const int NounI6tr = 1; // NOUN_I6TR
    public const int RuleI6tr = 2; // RULE_I6TR
    public const int RulebookI6tr = 3; // RULEBOOK_I6TR
    public const int ActivityI6tr = 4; // ACTIVITY_I6TR
    public const int VariableI6tr = 5; // VARIABLE_I6TR
    public const int ActionI6tr = 6; // ACTION_I6TR
    public const int GrammarTokenI6tr = 7; // GRAMMAR_TOKEN_I6TR
    public const int TableI6tr = 8; // TABLE_I6TR
    public const int TableColumnI6tr = 9; // TABLE_COLUMN_I6TR
    public const int PhraseI6tr = 10; // PHRASE_I6TR
    public const int ValueI6tr = 11; // VALUE_I6TR

    public int PmUnicodeDeprecatedThrown; // PM_UnicodeDeprecated_thrown
}

public sealed partial class AssertionsNonterminals
{
    private int TranslationTargetLanguageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("translation_target_language_NTMC");

    private int TranslatesIntoLanguageSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("translates_into_language_sentence_subject_NTMC");

    private int TranslationTargetUnicodeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("translation_target_unicode_NTMC");

    private int TranslationTargetI6C(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("translation_target_i6_NTMC");

    private int DefinedByInterSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("defined_by_inter_sentence_object_NTMC");

    private int AccessibleToInterSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("accessible_to_inter_sentence_object_NTMC");

    private int TranslatesIntoI6SentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("translates_into_i6_sentence_subject_NTMC");

    private int TranslatesIntoI6SentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("translates_into_i6_sentence_object_NTMC");

    private int ExtraResponseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("extra_response_NTMC");
}

public static partial class Translations
{
    public static int TranslatesIntoLanguageAsSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Translations__translates_into_language_as_SMF");

    public static int TranslatesIntoUnicodeAsSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Translations__translates_into_unicode_as_SMF");

    public static void TraverseForLateNamings(CompilerModule cm) =>
        throw Seam.NotPorted("Translations__traverse_for_late_namings");

    public static void VisitToName(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Translations__visit_to_name");

    public static int TranslatesIntoInterAsSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Translations__translates_into_Inter_as_SMF");

    public static int DefinedByInterAsSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Translations__defined_by_Inter_as_SMF");

    public static int AccessibleToInterAsSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Translations__accessible_to_Inter_as_SMF");

    public static void PlusResponses(CompilerModule cm, ParseNode? p, Rule? R) =>
        throw Seam.NotPorted("Translations__plus_responses");
}
