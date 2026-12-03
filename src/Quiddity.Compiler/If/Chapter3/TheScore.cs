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
    private int NotableScoringVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int RankingsTableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class TheScore
{
    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.NewVariableNotifyPlug, (Func<CompilerModule, NonlocalVariable?, int>)NewVariableNotify);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.ModelCseq)
            Sequence.Bench(cm, sequenceTimer, "TheScore__max_score_and_ranking_table", MaxScoreAndRankingTable);
        return 0;
    }

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? var)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableScoringVariables, var!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0:
                    m.ScoreVar = var;
                    RTVariables.MakeInitialisable(cm, m.ScoreVar);
                    break;
                case 1:
                    m.MaxScoreVar = var;
                    RTVariables.MakeInitialisable(cm, m.MaxScoreVar);
                    break;
            }
        }
        return 0;
    }

    public static void MaxScoreAndRankingTable(CompilerModule cm)
    {
        var m = cm.If;
        foreach (var t in cm.Foundation.Memory.LoopOver<Table>())
            if ((cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.RankingsTableName, t.TableNameText) != 0) &&
                (Tables.GetNoColumns(cm, t) >= 2) &&
                Quiddity.Kinds.Kinds.Eq(Tables.KindOfIthColumn(cm, t, 0), cm.Kinds.KNumber) &&
                Quiddity.Kinds.Kinds.Eq(Tables.KindOfIthColumn(cm, t, 1), cm.Kinds.KText))
                m.TheRankingTable = t;
        if (m.TheRankingTable is not null)
        {
            cm.Core.GlobalCompilationSettings.RankingTableGiven = 1;
            var PN = Tables.CellsInIthColumn(cm, m.TheRankingTable, 0);
            while ((PN is not null) && (PN.Next is not null)) PN = PN.Next;
            if ((PN is not null) && (m.MaxScoreVar is not null) &&
                (VariableSubjects.HasInitialValueSet(cm, m.MaxScoreVar) == 0))
                AssertionsPropertyKnowledge.InitialiseGlobalVariable(cm,
                    m.MaxScoreVar, AssertionsNodeAnnotations.Evaluation.Get(PN));
        }
    }

    public static Table? RankingTable(CompilerModule cm) => cm.If.TheRankingTable;
}
