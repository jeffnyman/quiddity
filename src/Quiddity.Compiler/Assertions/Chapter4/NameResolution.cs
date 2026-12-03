// Ported from Inform 7, assertions module: Chapter 4/Name Resolution.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>name_resolution_data</c>.</summary>
public sealed class NameResolutionData
{
    public int HeadingCount;
    public Noun? NextUnderHeading;
    public int SearchScore;
    public Noun? NextToSearch;
}

public sealed partial class AssertionsModule
{
    public int NounsPlacedUnderHeadings; // nouns_placed_under_headings
    public Noun? NtSearchStart; // nt_search_start
    public Noun? NtSearchFinish; // nt_search_finish
    public Heading? NounSearchListValidForThisHeading; // noun_search_list_valid_for_this_heading
}

public static partial class NameResolution
{
    public static void Initialise(CompilerModule cm, Noun? N) =>
        throw Seam.NotPorted("NameResolution__initialise");

    public static void AttachNoun(CompilerModule cm, Noun? N) =>
        throw Seam.NotPorted("NameResolution__attach_noun");

    public static NameResolutionData? Data(CompilerModule cm, Noun? N) =>
        throw Seam.NotPorted("NameResolution__data");

    public static void VerifyDivisions(CompilerModule cm) =>
        throw Seam.NotPorted("NameResolution__verify_divisions");

    public static void Disturb(CompilerModule cm) =>
        throw Seam.NotPorted("NameResolution__disturb");

    public static void MakeTheTree(CompilerModule cm) =>
        throw Seam.NotPorted("NameResolution__make_the_tree");

    public static Heading? PseudoHeading(CompilerModule cm) =>
        throw Seam.NotPorted("NameResolution__pseudo_heading");

    public static void ConstructNounSearchList(CompilerModule cm) =>
        throw Seam.NotPorted("NameResolution__construct_noun_search_list");

    public static void BuildSearchListFrom(CompilerModule cm, Heading? within, Heading? wayWeCame, int p) =>
        throw Seam.NotPorted("NameResolution__build_search_list_from");

    public static void SetNounSearchScore(CompilerModule cm, Noun? nt, int v) =>
        throw Seam.NotPorted("NameResolution__set_noun_search_score");

    public static Noun? HighestScoringNounSearched(CompilerModule cm) =>
        throw Seam.NotPorted("NameResolution__highest_scoring_noun_searched");

    public static NounUsage? ChooseHighestScoringNoun(CompilerModule cm, ParseNode? p, int commonOnly) =>
        throw Seam.NotPorted("NameResolution__choose_highest_scoring_noun");

    public static void LogHeadings(CompilerModule cm, Heading? h) =>
        throw Seam.NotPorted("NameResolution__log_headings");

    public static void LogAllHeadings(CompilerModule cm) =>
        throw Seam.NotPorted("NameResolution__log_all_headings");

    public static void LogHeadingRecursively(CompilerModule cm, Heading? h, int depth) =>
        throw Seam.NotPorted("NameResolution__log_heading_recursively");
}
