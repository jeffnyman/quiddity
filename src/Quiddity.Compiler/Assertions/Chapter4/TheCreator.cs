// Ported from Inform 7, assertions module: Chapter 4/The Creator.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int MaxDuplicatesAtOnce = 100; // MAX_DUPLICATES_AT_ONCE

    public int ProblemCountWhenCreatorStarted; // problem_count_when_creator_started
    public Table? AllowTabularDefinitionsFrom; // allow_tabular_definitions_from
    public int NameStubsCount; // name_stubs_count
}

public sealed partial class AssertionsNonterminals
{
    private int GrammaticalGenderMarkerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("grammatical_gender_marker_NTMC");

    private int GrammaticalGenderAbbreviationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("grammatical_gender_abbreviation_NTMC");

    private int CreationProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("creation_problem_diagnosis_NTMC");

    private int BacktickedMaterialR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("backticked_material_NTMR");

    private int TextEndingWithACallingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("text_ending_with_a_calling_NTMC");

    private int TextIncludingACallingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("text_including_a_calling_NTMC");

    private int UnsuitableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unsuitable_name_NTMC");

    private int UnsuitableNameForLocalsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unsuitable_name_for_locals_NTMC");

    private int UnfortunateNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unfortunate_name_NTMC");
}

public static partial class AssertionsCreator
{
    public static int ConsultTheCreator(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__Creator__consult_the_creator");

    public static BinaryPredicate? BpOfSubtree(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Assertions__Creator__bp_of_subtree");

    public static Kind? KindOfSubtree(CompilerModule cm, ParseNode? p, ref ParseNode? governing) =>
        throw Seam.NotPorted("Assertions__Creator__kind_of_subtree");

    public static void TabularDefinitions(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("Assertions__Creator__tabular_definitions");

    public static void NounCreator(CompilerModule cm, ParseNode? p, Kind? createAs, ParseNode? governor) =>
        throw Seam.NotPorted("Assertions__Creator__noun_creator");

    public static int VetName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Assertions__Creator__vet_name");

    public static void ConvertInstanceToNounphrase(CompilerModule cm, ParseNode? p, BinaryPredicate? hingeRelation) =>
        throw Seam.NotPorted("Assertions__Creator__convert_instance_to_nounphrase");

    public static int VetNameForNoun(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Assertions__Creator__vet_name_for_noun");

    public static void StockNlKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Assertions__Creator__stock_nl_kind");

    public static void StockNlKindWithOne(CompilerModule cm, Kind? K, InformLanguage? L) =>
        throw Seam.NotPorted("Assertions__Creator__stock_nl_kind_with_one");
}
