// Ported from Inform 7, inter/pipeline-module: Chapter 5/Extensions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for extensions (upstream's <c>SynopticExtensions::</c>).</summary>
public static class SynopticExtensions
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var f = step.Pipeline.Module.Foundation;
        if (InterNodeList.ArrayLen(inv.ExtensionNodes) > 0)
        {
            // Assign unique extension ID numbers
            InterNodeList.ArraySort(inv.ExtensionNodes, MakeSynopticModuleStage.CategoryOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.ExtensionNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ExtensionNodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "extension_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i + 1));
            }
        }

        // Define SHOWEXTENSIONVERSIONS function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ShowextensionversionsHl);
            Synoptic.BeginFunction(S, I, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.ExtensionNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ExtensionNodes.List[i].Node);
                var modesty = Metadata.ReadNumeric(pack, Str.Literal("^modesty"));
                if (modesty == 0)
                {
                    var credit = Str.Duplicate(Metadata.RequiredTextual(pack, Str.Literal("^credit")));
                    f.WriteTo(credit, "\n");
                    Produce.InvPrimitive(I, PrintBip);
                    Produce.Down(I);
                    Produce.ValText(I, credit);
                    Produce.Up(I);
                }
            }
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define SHOWFULLEXTENSIONVERSIONS function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ShowfullextensionversionsHl);
            Synoptic.BeginFunction(S, I, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.ExtensionNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ExtensionNodes.List[i].Node);
                var credit = Str.Duplicate(Metadata.RequiredTextual(pack, Str.Literal("^credit")));
                f.WriteTo(credit, "\n");
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, credit);
                Produce.Up(I);
            }
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define SHOWONEEXTENSION function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ShowoneextensionHl);
            Synoptic.BeginFunction(S, I, iname);
            var idS = Synoptic.Local(S, I, "id");
            for (int i = 0; i < InterNodeList.ArrayLen(inv.ExtensionNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.ExtensionNodes.List[i].Node);
                var credit = Metadata.RequiredTextual(pack, Str.Literal("^credit"));
                Produce.InvPrimitive(I, IfBip);
                Produce.Down(I);
                Produce.InvPrimitive(I, EqBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, idS);
                Produce.Val(I, K, InterValuePairs.Number((uint)(i + 1)));
                Produce.Up(I);
                Produce.Code(I);
                Produce.Down(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, credit);
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
            }
            Synoptic.EndFunction(S, I, step, iname);
        }
    }
}
