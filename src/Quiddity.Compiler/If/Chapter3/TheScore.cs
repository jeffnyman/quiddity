// Ported from Inform 7, if module: Chapter 3/The Score.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public NonlocalVariable? ScoreVar; // score_VAR
    public NonlocalVariable? MaxScoreVar; // max_score_VAR
    public Table? TheRankingTable; // the_ranking_table
}

public sealed partial class IFNonterminals
{
    private int NotableScoringVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_scoring_variables_NTMC");

    private int RankingsTableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rankings_table_name_NTMC");
}

public static partial class TheScore
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("TheScore__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("TheScore__production_line");

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? var) =>
        throw Seam.NotPorted("TheScore__new_variable_notify");

    public static void MaxScoreAndRankingTable(CompilerModule cm) =>
        throw Seam.NotPorted("TheScore__max_score_and_ranking_table");

    public static Table? RankingTable(CompilerModule cm) =>
        throw Seam.NotPorted("TheScore__ranking_table");
}
