// Ported from Inform 7, inter/pipeline-module: Chapter 5/Instances.w and Chapter 5/Dialogue.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for instances (upstream's <c>SynopticInstances::</c>).</summary>
public static class SynopticInstances
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        if (InterNodeList.ArrayLen(inv.InstanceNodes) > 0)
            InterNodeList.ArraySort(inv.InstanceNodes, MakeSynopticModuleStage.ModuleOrder);

        // Define SHOWMEINSTANCEDETAILS function
        var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ShowmeinstancedetailsHl);
        Synoptic.BeginFunction(S, I, iname);
        var whichS = Synoptic.Local(S, I, "which");
        var naS = Synoptic.Local(S, I, "na");
        var t0S = Synoptic.Local(S, I, "t_0");
        for (int i = 0; i < InterNodeList.ArrayLen(inv.InstanceNodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(inv.InstanceNodes.List[i].Node);
            var showmeS = Metadata.OptionalSymbol(pack, Str.Literal("^showme_fn"));
            if (showmeS is not null)
            {
                Produce.InvPrimitive(I, StoreBip);
                Produce.Down(I);
                Produce.RefSymbol(I, K, naS);
                Produce.InvCallSymbol(I, showmeS);
                Produce.Down(I);
                Produce.ValSymbol(I, K, whichS);
                Produce.ValSymbol(I, K, naS);
                Produce.ValSymbol(I, K, t0S);
                Produce.Up(I);
                Produce.Up(I);
            }
        }
        Produce.InvPrimitive(I, ReturnBip);
        Produce.Down(I);
        Produce.ValSymbol(I, K, naS);
        Produce.Up(I);
        Synoptic.EndFunction(S, I, step, iname);
    }
}

/// <summary>The synoptic resources for dialogue (upstream's <c>SynopticDialogue::</c>).</summary>
public static class SynopticDialogue
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        if (InterNodeList.ArrayLen(inv.InstanceNodes) > 0)
            InterNodeList.ArraySort(inv.InstanceNodes, MakeSynopticModuleStage.ModuleOrder);
        Table(I, step, inv, "^is_dialogue_beat", "^beat_data", "no beat data",
            SynopticHierarchy.DialoguebeatsHl, SynopticHierarchy.NoDialogueBeatsHl);
        Table(I, step, inv, "^is_dialogue_line", "^line_data", "no line data",
            SynopticHierarchy.DialoguelinesHl, SynopticHierarchy.NoDialogueLinesHl);
        Table(I, step, inv, "^is_dialogue_choice", "^choice_data", "no line data",
            SynopticHierarchy.DialoguechoicesHl, SynopticHierarchy.NoDialogueChoicesHl);
    }

    /// <summary>Upstream's three paragraphs defining <c>TableOfDialogueBeats</c> and its siblings.</summary>
    private static void Table(InterTree I, PipelineStep step, TreeInventory inv, string flag, string data,
        string error, int arrayHl, int countHl)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        uint count = 0;
        for (int i = 0; i < InterNodeList.ArrayLen(inv.InstanceNodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(inv.InstanceNodes.List[i].Node);
            if (Metadata.ReadOptionalNumeric(pack, Str.Literal(flag)) != 0) count++;
        }

        var iname = HierarchyLocations.Iname(I, arrayHl);
        Synoptic.BeginArray(S, I, step, iname);
        Synoptic.NumericEntry(S, count);
        if (count == 0) Synoptic.NumericEntry(S, 0);
        for (int i = 0; i < InterNodeList.ArrayLen(inv.InstanceNodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(inv.InstanceNodes.List[i].Node);
            if (Metadata.ReadOptionalNumeric(pack, Str.Literal(flag)) != 0)
            {
                var filter = Metadata.OptionalSymbol(pack, Str.Literal(data));
                if (filter is not null) Synoptic.SymbolEntry(S, filter);
                else InternalErrorException.Raise(error);
            }
        }
        Synoptic.EndArray(S, I);

        Produce.NumericConstant(I, HierarchyLocations.Iname(I, countHl), K, count);
    }
}
