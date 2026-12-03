// Ported from Inform 7, if module: Chapter 4/Action Name Names.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_naming_data</c>.</summary>
public sealed class ActionNamingData
{
    public Noun? AsNoun;
    public Wording PresentName;
    public Wording PastName;
    public int ItOptional;
    public int Abbreviable;
}

public sealed partial class IFNonterminals
{
    private int ActionNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_name_construction_NTMC");

    private int ActionRulebookConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_rulebook_construction_NTMC");

    private int ActionNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("action_name_NTMR");

    private int ActionOptionalTrailingPrepositionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_optional_trailing_prepositions_NTMC");
}

public static partial class ActionNameNames
{
    public static void Baptise(CompilerModule cm, ActionName? an, Wording W) =>
        throw Seam.NotPorted("ActionNameNames__baptise");

    public static void SetIrregularPast(CompilerModule cm, ActionName? an, Wording C) =>
        throw Seam.NotPorted("ActionNameNames__set_irregular_past");

    public static Wording Tensed(CompilerModule cm, ActionName? an, int tense) =>
        throw Seam.NotPorted("ActionNameNames__tensed");

    public static void Log(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionNameNames__log");

    public static int ActionNamesOverlap(CompilerModule cm, ActionName? an1, ActionName? an2) =>
        throw Seam.NotPorted("ActionNameNames__action_names_overlap");

    public static int NonItLength(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionNameNames__non_it_length");

    public static int ItOptional(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionNameNames__it_optional");

    public static void MakeAbbreviable(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionNameNames__make_abbreviable");

    public static int Abbreviable(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionNameNames__abbreviable");

    public static Wording RulebookName(CompilerModule cm, ActionName? an, int RB) =>
        throw Seam.NotPorted("ActionNameNames__rulebook_name");

    public static ActionName? LongestNounless(CompilerModule cm, Wording W, int tense, ref int posn) =>
        throw Seam.NotPorted("ActionNameNames__longest_nounless");
}
