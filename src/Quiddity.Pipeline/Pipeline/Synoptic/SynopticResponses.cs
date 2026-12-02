// Ported from Inform 7, inter/pipeline-module: Chapter 5/Responses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for responses (upstream's <c>SynopticResponses::</c>).</summary>
public static class SynopticResponses
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var N = InterNodeList.ArrayLen(inv.ResponseNodes);
        if (N > 0)
        {
            // Assign unique response ID numbers
            for (int i = 0; i < N; i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ResponseNodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "response_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i + 1));
            }
        }

        // Define NO_RESPONSES
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.NoResponsesHl);
            Produce.NumericConstant(I, iname, K, (uint)N);
        }

        // Define the ResponseTexts array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ResponsetextsHl);
            Synoptic.BeginArray(S, I, step, iname);
            for (int i = 0; i < N; i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ResponseNodes.List[i].Node);
                var valueS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
                Synoptic.SymbolEntry(S, valueS);
            }
            Synoptic.NumericEntry(S, 0);
            Synoptic.NumericEntry(S, 0);
            Synoptic.EndArray(S, I);
        }

        // Define the ResponseDivisions array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ResponsedivisionsHl);
            Synoptic.BeginArray(S, I, step, iname);
            TextStream? currentGroup = null;
            int startPos = -1;
            for (int i = 0; i < N; i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ResponseNodes.List[i].Node);
                var group = Metadata.RequiredTextual(pack, Str.Literal("^group"));
                if (Str.Ne(group, currentGroup))
                {
                    if (startPos >= 0)
                    {
                        Synoptic.TextualEntry(S, currentGroup);
                        Synoptic.NumericEntry(S, (uint)startPos + 1);
                        Synoptic.NumericEntry(S, (uint)i);
                    }
                    currentGroup = group;
                    startPos = i;
                }
            }
            if (startPos >= 0)
            {
                Synoptic.TextualEntry(S, currentGroup);
                Synoptic.NumericEntry(S, (uint)startPos + 1);
                Synoptic.NumericEntry(S, (uint)N);
            }
            Synoptic.NumericEntry(S, 0);
            Synoptic.NumericEntry(S, 0);
            Synoptic.NumericEntry(S, 0);
            Synoptic.EndArray(S, I);
        }

        // Define the PrintResponse function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.PrintResponseHl);
            Synoptic.BeginFunction(S, I, iname);
            var RS = Synoptic.Local(S, I, "R");
            for (int i = 0; i < N; i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ResponseNodes.List[i].Node);
                var m = Metadata.ReadNumeric(pack, Str.Literal("^marker"));
                var ruleS = Metadata.RequiredSymbol(pack, Str.Literal("^rule"));
                Produce.InvPrimitive(I, IfBip);
                Produce.Down(I);
                Produce.InvPrimitive(I, EqBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, RS);
                Produce.Val(I, K, InterValuePairs.Number((uint)i + 1));
                Produce.Up(I);
                Produce.Code(I);
                Produce.Down(I);
                Produce.InvCallIname(I, HierarchyLocations.Iname(I, SynopticHierarchy.RuleprintingruleHl));
                Produce.Down(I);
                Produce.ValSymbol(I, K, ruleS);
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal(" response ("));
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintcharBip);
                Produce.Down(I);
                Produce.Val(I, K, InterValuePairs.Number('A' + m));
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal(")"));
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
            }
            Synoptic.EndFunction(S, I, step, iname);
        }
    }
}
