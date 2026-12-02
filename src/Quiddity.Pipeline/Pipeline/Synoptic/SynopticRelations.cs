// Ported from Inform 7, inter/pipeline-module: Chapter 5/Properties.w and Chapter 5/Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for properties (upstream's <c>SynopticProperties::</c>).</summary>
public static class SynopticProperties
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var K = step.Pipeline.Module.Building.KValue;
        if (InterNodeList.ArrayLen(inv.PropertyNodes) > 0)
        {
            // Assign unique property ID numbers
            InterNodeList.ArraySort(inv.PropertyNodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.PropertyNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.PropertyNodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "property_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
            }
        }

        // Define CCOUNT_PROPERTY
        var iname = HierarchyLocations.Iname(I, SynopticHierarchy.CcountPropertyHl);
        Produce.NumericConstant(I, iname, K, (uint)InterNodeList.ArrayLen(inv.PropertyNodes));
    }
}

/// <summary>The synoptic resources for relations (upstream's <c>SynopticRelations::</c>).</summary>
public static class SynopticRelations
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var nodes = inv.RelationNodes;
        if (InterNodeList.ArrayLen(nodes) > 0)
        {
            // Assign unique relation ID numbers
            InterNodeList.ArraySort(nodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "relation_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
            }
        }

        // Define CCOUNT_BINARY_PREDICATE
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.CcountBinaryPredicateHl);
            Produce.NumericConstant(I, iname, K, (uint)InterNodeList.ArrayLen(nodes));
        }

        // Define CREATEDYNAMICRELATIONS function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.CreatedynamicrelationsHl);
            Synoptic.BeginFunction(S, I, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var creatorS = Metadata.OptionalSymbol(pack, Str.Literal("^creator"));
                if (creatorS is not null) Produce.InvCallSymbol(I, creatorS);
            }
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define ITERATERELATIONS function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.IteraterelationsHl);
            Synoptic.BeginFunction(S, I, iname);
            var callbackS = Synoptic.Local(S, I, "callback");
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var relS = Metadata.OptionalSymbol(pack, Str.Literal("^value"));
                if (relS is not null)
                {
                    Produce.InvPrimitive(I, Indirect1vBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, callbackS);
                    Produce.ValSymbol(I, K, relS);
                    Produce.Up(I);
                }
            }
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define RPROPERTY function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.RpropertyHl);
            Synoptic.BeginFunction(S, I, iname);
            var objS = Synoptic.Local(S, I, "obj");
            var clS = Synoptic.Local(S, I, "cl");
            var prS = Synoptic.Local(S, I, "pr");
            Produce.InvPrimitive(I, IfBip);
            Produce.Down(I);
            Produce.InvPrimitive(I, OfclassBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, objS);
            Produce.ValSymbol(I, K, clS);
            Produce.Up(I);
            Produce.Code(I);
            Produce.Down(I);
            Produce.InvPrimitive(I, ReturnBip);
            Produce.Down(I);
            Produce.InvPrimitive(I, PropertyvalueBip);
            Produce.Down(I);
            var objectTyS = IdentifierFinders.Find(I, Str.Literal("OBJECT_TY"), IdentifierFinders.CommonNamesOnly());
            Produce.ValSymbol(I, K, objectTyS);
            Produce.ValSymbol(I, K, objS);
            Produce.ValSymbol(I, K, prS);
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
            Produce.InvPrimitive(I, ReturnBip);
            Produce.Down(I);
            Produce.Val(I, K, InterValuePairs.Number(0));
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }
    }
}
