// Ported from Inform 7, inter/pipeline-module: Chapter 5/Scenes.w and Chapter 5/Multimedia.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for scenes (upstream's <c>SynopticScenes::</c>).</summary>
public static class SynopticScenes
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var nodes = inv.SceneNodes;
        if (InterNodeList.ArrayLen(nodes) > 0)
            InterNodeList.ArraySort(nodes, MakeSynopticModuleStage.ModuleOrder);

        // Define SHOWSCENESTATUS function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ShowscenestatusHl);
            Synoptic.BeginFunction(S, I, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var ssfS = Metadata.RequiredSymbol(pack, Str.Literal("^scene_status_fn"));
                Produce.InvCallSymbol(I, ssfS);
            }
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define DETECTSCENECHANGE function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.DetectscenechangeHl);
            Synoptic.BeginFunction(S, I, iname);
            var chsS = Synoptic.Local(S, I, "chs");
            var againL = Produce.ReserveLabel(I, Str.Literal(".Again"));
            var cSceneL = Produce.ReserveLabel(I, Str.Literal(".CScene"));
            Produce.PlaceLabel(I, againL);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var scfS = Metadata.RequiredSymbol(pack, Str.Literal("^scene_change_fn"));
                Produce.InvPrimitive(I, IfBip);
                Produce.Down(I);
                Produce.InvCallSymbol(I, scfS);
                Produce.Code(I);
                Produce.Down(I);
                Produce.InvPrimitive(I, JumpBip);
                Produce.Down(I);
                Produce.Lab(I, cSceneL);
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
            }
            Produce.Rfalse(I);

            Produce.PlaceLabel(I, cSceneL);

            Produce.InvPrimitive(I, IfBip);
            Produce.Down(I);
            Produce.InvPrimitive(I, GtBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, chsS);
            Produce.Val(I, K, InterValuePairs.Number((uint)SynopticHierarchy.MaxSceneChangeIteration));
            Produce.Up(I);
            Produce.Code(I);
            Produce.Down(I);
            Produce.InvPrimitive(I, PrintBip);
            Produce.Down(I);
            Produce.ValText(I, Str.Literal(">--> The scene change machinery is stuck.\n"));
            Produce.Up(I);
            Produce.Rtrue(I);
            Produce.Up(I);
            Produce.Up(I);
            Produce.InvPrimitive(I, PreincrementBip);
            Produce.Down(I);
            Produce.RefSymbol(I, K, chsS);
            Produce.Up(I);
            Produce.InvPrimitive(I, JumpBip);
            Produce.Down(I);
            Produce.Lab(I, againL);
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }
    }
}

/// <summary>The synoptic resources for figures, sounds and files (upstream's <c>SynopticMultimedia::</c>).</summary>
public static class SynopticMultimedia
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        if (InterNodeList.ArrayLen(inv.FigureNodes) > 0)
            InterNodeList.ArraySort(inv.FigureNodes, MakeSynopticModuleStage.ModuleOrder);
        if (InterNodeList.ArrayLen(inv.SoundNodes) > 0)
            InterNodeList.ArraySort(inv.SoundNodes, MakeSynopticModuleStage.ModuleOrder);
        if (InterNodeList.ArrayLen(inv.FileNodes) > 0)
            InterNodeList.ArraySort(inv.FileNodes, MakeSynopticModuleStage.ModuleOrder);
        if (InterNodeList.ArrayLen(inv.InternalFileNodes) > 0)
            InterNodeList.ArraySort(inv.InternalFileNodes, MakeSynopticModuleStage.ModuleOrder);

        ResourceIds(I, step, S, inv.FigureNodes, SynopticHierarchy.ResourceidsoffiguresHl);
        ResourceIds(I, step, S, inv.SoundNodes, SynopticHierarchy.ResourceidsofsoundsHl);

        Produce.NumericConstant(I, HierarchyLocations.Iname(I, SynopticHierarchy.NoExternalFilesHl), K,
            (uint)InterNodeList.ArrayLen(inv.FileNodes));
        FileTable(I, step, S, inv.FileNodes, SynopticHierarchy.TableofexternalfilesHl);
        Produce.NumericConstant(I, HierarchyLocations.Iname(I, SynopticHierarchy.NoInternalFilesHl), K,
            (uint)InterNodeList.ArrayLen(inv.InternalFileNodes));
        FileTable(I, step, S, inv.InternalFileNodes, SynopticHierarchy.TableofinternalfilesHl);
    }

    private static void ResourceIds(InterTree I, PipelineStep step, SynopticState S, InterNodeArray nodes, int hl)
    {
        var iname = HierarchyLocations.Iname(I, hl);
        Synoptic.BeginArray(S, I, step, iname);
        Synoptic.NumericEntry(S, 0);
        for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
            Synoptic.NumericEntry(S, Metadata.ReadNumeric(pack, Str.Literal("^resource_id")));
        }
        Synoptic.NumericEntry(S, 0);
        Synoptic.EndArray(S, I);
    }

    private static void FileTable(InterTree I, PipelineStep step, SynopticState S, InterNodeArray nodes, int hl)
    {
        var iname = HierarchyLocations.Iname(I, hl);
        Synoptic.BeginArray(S, I, step, iname);
        Synoptic.NumericEntry(S, 0);
        for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
            Synoptic.SymbolEntry(S, Metadata.RequiredSymbol(pack, Str.Literal("^file_value")));
        }
        Synoptic.NumericEntry(S, 0);
        Synoptic.EndArray(S, I);
    }
}
