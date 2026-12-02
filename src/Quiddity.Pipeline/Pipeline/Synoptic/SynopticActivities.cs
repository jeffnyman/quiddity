// Ported from Inform 7, inter/pipeline-module: Chapter 5/Activities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for activities (upstream's <c>SynopticActivities::</c>).</summary>
public static class SynopticActivities
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var nodes = inv.ActivityNodes;
        if (InterNodeList.ArrayLen(nodes) > 0)
        {
            // Assign unique activity ID numbers
            InterNodeList.ArraySort(nodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "activity_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
                var D2 = Synoptic.GetOptionalDefinition(pack, "var_id");
                if (D2 is not null) ConstantInstruction.SetConstant(D2, InterValuePairs.Number((uint)i + 10000));
            }
        }

        RulebookArray(I, step, S, nodes, SynopticHierarchy.ActivityAfterRulebooksHl, "^after_rulebook");
        RulebookArray(I, step, S, nodes, SynopticHierarchy.ActivityBeforeRulebooksHl, "^before_rulebook");
        RulebookArray(I, step, S, nodes, SynopticHierarchy.ActivityForRulebooksHl, "^for_rulebook");

        // Define Activity_var_creators array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ActivityVarCreatorsHl);
            Synoptic.BeginArray(S, I, step, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var vcS = Metadata.OptionalSymbol(pack, Str.Literal("^var_creator"));
                if (vcS is not null) Synoptic.SymbolEntry(S, vcS);
                else Synoptic.NumericEntry(S, 0);
            }
            Synoptic.EndArray(S, I);
        }

        // Define Activity_flags array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ActivityFlagsHl);
            Synoptic.BeginByteArray(S, I, step, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                uint flags = 0;
                if (Metadata.ReadNumeric(pack, Str.Literal("^used_by_future")) != 0) flags += 1;
                if (Metadata.ReadNumeric(pack, Str.Literal("^hide_in_debugging")) != 0) flags += 2;
                Synoptic.NumericEntry(S, flags);
            }
            Synoptic.EndArray(S, I);
        }
    }

    /// <summary>Upstream's three paragraphs defining <c>Activity_after_rulebooks</c> and its siblings.</summary>
    private static void RulebookArray(InterTree I, PipelineStep step, SynopticState S, InterNodeArray nodes, int hl, string key)
    {
        var iname = HierarchyLocations.Iname(I, hl);
        Synoptic.BeginArray(S, I, step, iname);
        for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
            var vcS = Metadata.RequiredSymbol(pack, Str.Literal(key));
            Synoptic.SymbolEntry(S, vcS);
        }
        Synoptic.EndArray(S, I);
    }
}
