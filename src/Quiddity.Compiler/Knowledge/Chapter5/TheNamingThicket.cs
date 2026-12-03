// Ported from Inform 7, knowledge module: Chapter 5/The Naming Thicket.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public Property? PArticle; // P_article
    public Property? PPluralNamed; // P_plural_named
    public Property? PProperNamed; // P_proper_named
    public Property? PPrintedName; // P_printed_name
    public Property? PPrintedPluralName; // P_printed_plural_name
    public Property? PPrivatelyNamed; // P_privately_named
    public Property? PAdaptiveTextViewpoint; // P_adaptive_text_viewpoint
    public Property? PNeuter; // P_neuter
    public Property? PFemale; // P_female
    public ParseNode? TextOfWordThe; // text_of_word_the
}

public sealed partial class KnowledgeNonterminals
{
    private int NotableNamingPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_naming_properties_NTMC");
}

public static partial class Naming
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Naming__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("Naming__production_line");

    public static int NamingNewPropertyNotify(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("Naming__naming_new_property_notify");

    public static void NowHasProperName(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Naming__now_has_proper_name");

    public static void ObjectNowHasProperName(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Naming__object_now_has_proper_name");

    public static void ObjectNowHasPluralName(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Naming__object_now_has_plural_name");

    public static void ObjectTakesDefiniteArticle(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Naming__object_takes_definite_article");

    public static void TransferDetails(CompilerModule cm, InferenceSubject? from, InferenceSubject? to) =>
        throw Seam.NotPorted("Naming__transfer_details");

    public static Instance? ObjectThisIsNamedAfter(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Naming__object_this_is_named_after");

    public static int ObjectIsPrivatelyNamed(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Naming__object_is_privately_named");

    public static int NamingCompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Naming__naming_complete_model");

    public static int LookForPrintedName(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Naming__look_for_printed_name");

    public static void ComposeWordsToI6NamingText(CompilerModule cm, TextStream? OUT, Wording W, int cap, int yourFlag) =>
        throw Seam.NotPorted("Naming__compose_words_to_I6_naming_text");

    public static int AdaptivePerson(CompilerModule cm, InformLanguage? L) =>
        throw Seam.NotPorted("Naming__adaptive_person");

    public static int AdaptiveNumber(CompilerModule cm, InformLanguage? L) =>
        throw Seam.NotPorted("Naming__adaptive_number");

    public static int AdaptiveCombination(CompilerModule cm, InformLanguage? L) =>
        throw Seam.NotPorted("Naming__adaptive_combination");
}
