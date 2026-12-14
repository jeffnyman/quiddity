// Ported from Inform 7, inter/pipeline-module: Chapter 5/Chronology.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>
/// The synoptic resources for timed events and conditions in the past tense
/// (upstream's <c>SynopticChronology::</c>).
/// </summary>
public static class SynopticChronology
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var ahc = inv.ActionHistoryConditionNodes;
        var ptc = inv.PastTenseConditionNodes;
        if (InterNodeList.ArrayLen(ahc) > 0)
        {
            // Assign unique action history condition ID numbers
            InterNodeList.ArraySort(ahc, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(ahc); i++)
            {
                var pack = PackageInstruction.AtThisHead(ahc.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "ahc_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
            }
        }
        if (InterNodeList.ArrayLen(ptc) > 0)
        {
            // Assign unique past tense condition ID numbers
            InterNodeList.ArraySort(ptc, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(ptc); i++)
            {
                var pack = PackageInstruction.AtThisHead(ptc.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "ptc_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
            }
        }

        // Define NO_PAST_TENSE_CONDS
        Produce.NumericConstant(I, HierarchyLocations.Iname(I, SynopticHierarchy.NoPastTenseCondsHl), K,
            (uint)InterNodeList.ArrayLen(ptc));
        // Define NO_PAST_TENSE_ACTIONS
        Produce.NumericConstant(I, HierarchyLocations.Iname(I, SynopticHierarchy.NoPastTenseActionsHl), K,
            (uint)InterNodeList.ArrayLen(ahc));

        // Define TIMEDEVENTSTABLE
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TimedeventstableHl);
            Synoptic.BeginBoundedArray(S, I, step, iname);
            int whenCount = 0;
            for (int i = 0; i < InterNodeList.ArrayLen(inv.RuleNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.RuleNodes.List[i].Node);
                if (Metadata.Exists(pack, Str.Literal("^timed")))
                {
                    var ruleS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
                    if (Metadata.Exists(pack, Str.Literal("^timed_for"))) Synoptic.SymbolEntry(S, ruleS);
                    else whenCount++;
                }
            }
            for (int i = 0; i < whenCount + 1; i++)
            {
                Synoptic.NumericEntry(S, 0);
                Synoptic.NumericEntry(S, 0);
            }
            Synoptic.EndArray(S, I);
        }

        // Define TIMEDEVENTTIMESTABLE
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TimedeventtimestableHl);
            Synoptic.BeginBoundedArray(S, I, step, iname);
            int whenCount = 0;
            for (int i = 0; i < InterNodeList.ArrayLen(inv.RuleNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.RuleNodes.List[i].Node);
                if (Metadata.Exists(pack, Str.Literal("^timed")))
                {
                    if (Metadata.Exists(pack, Str.Literal("^timed_for")))
                        Synoptic.NumericEntry(S, Metadata.ReadOptionalNumeric(pack, Str.Literal("^timed_for")));
                    else whenCount++;
                }
            }
            for (int i = 0; i < whenCount + 1; i++)
            {
                Synoptic.NumericEntry(S, 0);
                Synoptic.NumericEntry(S, 0);
            }
            Synoptic.EndArray(S, I);
        }

        // Define PASTACTIONSI6ROUTINES
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.Pastactionsi6routinesHl);
            Synoptic.BeginArray(S, I, step, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(ahc); i++)
            {
                var pack = PackageInstruction.AtThisHead(ahc.List[i].Node);
                var fnS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
                if (fnS is null) InternalErrorException.Raise("no pap_fn", "inter/pipeline-module/Chapter 5/Chronology.w", 106);
                Synoptic.SymbolEntry(S, fnS);
            }
            Synoptic.NumericEntry(S, 0);
            Synoptic.NumericEntry(S, 0);
            Synoptic.EndArray(S, I);
        }

        // Define TESTSINGLEPASTSTATE
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TestsinglepaststateHl);
            Synoptic.BeginFunction(S, I, iname);
            var pastFlagS = Synoptic.Local(S, I, "past_flag");
            var ptS = Synoptic.Local(S, I, "pt");
            var turnEndS = Synoptic.Local(S, I, "turn_end");
            var wantedS = Synoptic.Local(S, I, "wanted");
            var oldS = Synoptic.Local(S, I, "old");
            var newS = Synoptic.Local(S, I, "new");
            var tripsS = Synoptic.Local(S, I, "trips");
            var consecutivesS = Synoptic.Local(S, I, "consecutives");

            if (InterNodeList.ArrayLen(ptc) > 0)
            {
                var prcrS = InterNames.ToSymbol(HierarchyLocations.Iname(I, KitHierarchy.PresentChronologicalRecordHl));
                var pacrS = InterNames.ToSymbol(HierarchyLocations.Iname(I, KitHierarchy.PastChronologicalRecordHl));

                Produce.InvPrimitive(I, IfelseBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, pastFlagS);
                Produce.Code(I);
                Produce.Down(I);
                // Unpack the past
                UnpackRecord(I, K, newS, tripsS, consecutivesS, pacrS, ptS);
                Produce.Up(I);
                Produce.Code(I);
                Produce.Down(I);
                // Unpack the present
                UnpackRecord(I, K, oldS, tripsS, consecutivesS, prcrS, ptS);
                // Swizzle
                Swizzle(I, K, inv, ptS, newS, oldS, tripsS, consecutivesS, turnEndS);
                // Repack the present
                Produce.InvPrimitive(I, StoreBip);
                Produce.Down(I);
                Produce.Reference(I);
                Produce.Down(I);
                Produce.InvPrimitive(I, LookupBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, prcrS);
                Produce.ValSymbol(I, K, ptS);
                Produce.Up(I);
                Produce.Up(I);
                Produce.InvPrimitive(I, PlusBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, newS);
                Produce.InvPrimitive(I, PlusBip);
                Produce.Down(I);
                Produce.InvPrimitive(I, TimesBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, tripsS);
                Produce.Val(I, K, InterValuePairs.Number(0x02));
                Produce.Up(I);
                Produce.InvPrimitive(I, TimesBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, consecutivesS);
                Produce.Val(I, K, InterValuePairs.Number(0x100));
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
                // Answer the question posed
                AnswerTheQuestion(I, K, wantedS, newS, tripsS, consecutivesS);
            }
            else
            {
                Produce.Rfalse(I);
            }

            Synoptic.EndFunction(S, I, step, iname);
        }
    }

    /// <summary>Upstream's paragraphs "Unpack the past" and "Unpack the present".</summary>
    private static void UnpackRecord(InterTree I, object? K, InterSymbol flagS, InterSymbol tripsS,
        InterSymbol consecutivesS, InterSymbol recordS, InterSymbol ptS)
    {
        Produce.InvPrimitive(I, StoreBip);
        Produce.Down(I);
        Produce.RefSymbol(I, K, flagS);
        Produce.InvPrimitive(I, BitwiseandBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, LookupBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, recordS);
        Produce.ValSymbol(I, K, ptS);
        Produce.Up(I);
        Produce.Val(I, K, InterValuePairs.Number(1));
        Produce.Up(I);
        Produce.Up(I);
        Produce.InvPrimitive(I, StoreBip);
        Produce.Down(I);
        Produce.RefSymbol(I, K, tripsS);
        Produce.InvPrimitive(I, DivideBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, BitwiseandBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, LookupBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, recordS);
        Produce.ValSymbol(I, K, ptS);
        Produce.Up(I);
        Produce.Val(I, K, InterValuePairs.Number(0xFE));
        Produce.Up(I);
        Produce.Val(I, K, InterValuePairs.Number(2));
        Produce.Up(I);
        Produce.Up(I);
        Produce.InvPrimitive(I, StoreBip);
        Produce.Down(I);
        Produce.RefSymbol(I, K, consecutivesS);
        Produce.InvPrimitive(I, DivideBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, BitwiseandBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, LookupBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, recordS);
        Produce.ValSymbol(I, K, ptS);
        Produce.Up(I);
        Produce.Val(I, K, InterValuePairs.Number(0xFF00));
        Produce.Up(I);
        Produce.Val(I, K, InterValuePairs.Number(0x100));
        Produce.Up(I);
        Produce.Up(I);
    }

    /// <summary>Upstream's paragraph "Swizzle".</summary>
    private static void Swizzle(InterTree I, object? K, TreeInventory inv, InterSymbol ptS, InterSymbol newS,
        InterSymbol oldS, InterSymbol tripsS, InterSymbol consecutivesS, InterSymbol turnEndS)
    {
        var ptc = inv.PastTenseConditionNodes;
        Produce.InvPrimitive(I, SwitchBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, ptS);
        Produce.Code(I);
        Produce.Down(I);
        for (int i = 0; i < InterNodeList.ArrayLen(ptc); i++)
        {
            var pack = PackageInstruction.AtThisHead(ptc.List[i].Node);
            var fnS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
            if (fnS is null) InternalErrorException.Raise("no pcon_fn", "inter/pipeline-module/Chapter 5/Chronology.w", 290);
            Produce.InvPrimitive(I, CaseBip);
            Produce.Down(I);
            Produce.Val(I, K, InterValuePairs.Number((uint)i));
            Produce.Code(I);
            Produce.Down(I);
            Produce.InvPrimitive(I, StoreBip);
            Produce.Down(I);
            Produce.RefSymbol(I, K, newS);
            Produce.InvCallSymbol(I, fnS);
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
        }
        Produce.InvPrimitive(I, DefaultBip);
        Produce.Down(I);
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, PrintBip);
        Produce.Down(I);
        Produce.ValText(I, Str.Literal("*** No such past tense condition ***\n"));
        Produce.Up(I);
        Produce.InvPrimitive(I, StoreBip);
        Produce.Down(I);
        Produce.RefSymbol(I, K, newS);
        Produce.Val(I, K, InterValuePairs.Number(0));
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);

        Produce.InvPrimitive(I, IfelseBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, newS);
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, IfBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, EqBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, oldS);
        Produce.Val(I, K, InterValuePairs.Number(0));
        Produce.Up(I);
        Produce.Code(I);
        Produce.Down(I);
        IncrementCapped(I, K, tripsS);
        Produce.Up(I);
        Produce.Up(I);

        Produce.InvPrimitive(I, IfBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, turnEndS);
        Produce.Code(I);
        Produce.Down(I);
        IncrementCapped(I, K, consecutivesS);
        Produce.Up(I);
        Produce.Up(I);

        Produce.Up(I);
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, StoreBip);
        Produce.Down(I);
        Produce.RefSymbol(I, K, consecutivesS);
        Produce.Val(I, K, InterValuePairs.Number(0));
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
    }

    /// <summary>Increments a counter, keeping it at most 127, as "Swizzle" does twice.</summary>
    private static void IncrementCapped(InterTree I, object? K, InterSymbol counterS)
    {
        Produce.InvPrimitive(I, PostincrementBip);
        Produce.Down(I);
        Produce.RefSymbol(I, K, counterS);
        Produce.Up(I);
        Produce.InvPrimitive(I, IfBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, GtBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, counterS);
        Produce.Val(I, K, InterValuePairs.Number(127));
        Produce.Up(I);
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, StoreBip);
        Produce.Down(I);
        Produce.RefSymbol(I, K, counterS);
        Produce.Val(I, K, InterValuePairs.Number(127));
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
    }

    /// <summary>Upstream's paragraph "Answer the question posed".</summary>
    private static void AnswerTheQuestion(InterTree I, object? K, InterSymbol wantedS, InterSymbol newS,
        InterSymbol tripsS, InterSymbol consecutivesS)
    {
        Produce.InvPrimitive(I, SwitchBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, wantedS);
        Produce.Code(I);
        Produce.Down(I);
        CaseIfNew(I, K, 0, newS, () => Produce.ValSymbol(I, K, newS));
        CaseIfNew(I, K, 1, newS, () => Produce.ValSymbol(I, K, tripsS));
        CaseIfNew(I, K, 2, newS, () =>
        {
            Produce.InvPrimitive(I, PlusBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, consecutivesS);
            Produce.Val(I, K, InterValuePairs.Number(1));
            Produce.Up(I);
        });
        CaseReturning(I, K, 4, newS);
        CaseReturning(I, K, 5, tripsS);
        CaseReturning(I, K, 6, consecutivesS);
        Produce.Up(I);
        Produce.Up(I);

        Produce.InvPrimitive(I, ReturnBip);
        Produce.Down(I);
        Produce.Val(I, K, InterValuePairs.Number(0));
        Produce.Up(I);
    }

    private static void CaseIfNew(InterTree I, object? K, uint n, InterSymbol newS, Action value)
    {
        Produce.InvPrimitive(I, CaseBip);
        Produce.Down(I);
        Produce.Val(I, K, InterValuePairs.Number(n));
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, IfBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, newS);
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, ReturnBip);
        Produce.Down(I);
        value();
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
    }

    private static void CaseReturning(InterTree I, object? K, uint n, InterSymbol valueS)
    {
        Produce.InvPrimitive(I, CaseBip);
        Produce.Down(I);
        Produce.Val(I, K, InterValuePairs.Number(n));
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, ReturnBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, valueS);
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
    }
}
