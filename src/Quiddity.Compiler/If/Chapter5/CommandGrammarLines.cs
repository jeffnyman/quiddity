// Ported from Inform 7, if module: Chapter 5/Command Grammar Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>cg_line</c>.</summary>
public sealed class CgLine : Allocated
{
    public CgLine? NextLine;
    public CgLine? SortedNextLine;
    public int GeneralSortBonus;
    public int UnderstandingSortBonus;
    public ParseNode? WhereGrammarSpecified;
    public int OriginalText;
    public CgToken? Tokens;
    public int LexemeCount;
    public DeterminationType CglType = new();
    public Wording UnderstandWhenText;
    public PcalcProp? UnderstandWhenProp;
    public int Pluralised;
    public ActionName? ResultingAction;
    public int Reversed;
    public int Mistaken;
    public Wording MistakeResponseText;
    public CgLineCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int UncalculatedBonus = -1000000; // UNCALCULATED_BONUS
    public const int CglScoreTokenRange = 10; // CGL_SCORE_TOKEN_RANGE
    public const int CglScoreBump = 100; // CGL_SCORE_BUMP
}

public sealed partial class IFNonterminals
{
    private int UnderstandConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_condition_NTMC");
}

public static partial class CGLines
{
    public static CgLine? New(CompilerModule cm, Wording W, ActionName? ac, CgToken? tokenList, int reversed, int pluralised) =>
        throw Seam.NotPorted("CGLines__new");

    public static int ListLength(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CGLines__list_length");

    public static void ListAdd(CompilerModule cm, CommandGrammar? cg, CgLine? newGl) =>
        throw Seam.NotPorted("CGLines__list_add");

    public static void ListRemove(CompilerModule cm, CommandGrammar? cg, ActionName? find) =>
        throw Seam.NotPorted("CGLines__list_remove");

    public static void Log(CompilerModule cm, CgLine? cgl) =>
        throw Seam.NotPorted("CGLines__log");

    public static void SetSingleTerm(CompilerModule cm, CgLine? cgl, ParseNode? cglValue) =>
        throw Seam.NotPorted("CGLines__set_single_term");

    public static void SetUnderstandWhen(CompilerModule cm, CgLine? cgl, Wording W) =>
        throw Seam.NotPorted("CGLines__set_understand_when");

    public static ParseNode? GetUnderstandCond(CompilerModule cm, CgLine? cgl) =>
        throw Seam.NotPorted("CGLines__get_understand_cond");

    public static void SetUnderstandProp(CompilerModule cm, CgLine? cgl, PcalcProp? prop) =>
        throw Seam.NotPorted("CGLines__set_understand_prop");

    public static int Conditional(CompilerModule cm, CgLine? cgl) =>
        throw Seam.NotPorted("CGLines__conditional");

    public static void SetMistake(CompilerModule cm, CgLine? cgl, Wording MW) =>
        throw Seam.NotPorted("CGLines__set_mistake");

    public static int CglContainsSingleUnconditionalWord(CompilerModule cm, CgLine? cgl) =>
        throw Seam.NotPorted("CGLines__cgl_contains_single_unconditional_word");

    public static void Slash(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CGLines__slash");

    public static void CglDetermine(CompilerModule cm, CgLine? cgl, CommandGrammar? cg, int depth) =>
        throw Seam.NotPorted("CGLines__cgl_determine");

    public static CgLine? ListSort(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CGLines__list_sort");

    public static int CgLineMustPrecede(CompilerModule cm, CommandGrammar? cg, CgLine? L1, CgLine? L2) =>
        throw Seam.NotPorted("CGLines__cg_line_must_precede");
}
