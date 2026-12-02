// Ported from Inform 7, inter/pipeline-module: Chapter 5/Use Options.w, Chapter 5/Verbs.w and Chapter 5/Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for use options (upstream's <c>SynopticUseOptions::</c>).</summary>
public static class SynopticUseOptions
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var nodes = inv.UseOptionNodes;
        if (InterNodeList.ArrayLen(nodes) > 0)
        {
            // Assign unique use option ID numbers
            InterNodeList.ArraySort(nodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "use_option_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
            }
        }

        // Define NO_USE_OPTIONS
        Produce.NumericConstant(I, HierarchyLocations.Iname(I, SynopticHierarchy.NoUseOptionsHl), K,
            (uint)InterNodeList.ArrayLen(nodes));

        // Define TESTUSEOPTION function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TestuseoptionHl);
            Synoptic.BeginFunction(S, I, iname);
            var UOS = Synoptic.Local(S, I, "UO");
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var set = Metadata.ReadNumeric(pack, Str.Literal("^active"));
                if (set != 0)
                {
                    Produce.InvPrimitive(I, IfBip);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, EqBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, UOS);
                    Produce.Val(I, K, InterValuePairs.Number((uint)i));
                    Produce.Up(I);
                    Produce.Code(I);
                    Produce.Down(I);
                    Produce.Rtrue(I);
                    Produce.Up(I);
                    Produce.Up(I);
                }
            }
            Produce.Rfalse(I);
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define PRINT_USE_OPTION function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.PrintUseOptionHl);
            Synoptic.BeginFunction(S, I, iname);
            var UOS = Synoptic.Local(S, I, "UO");
            Produce.InvPrimitive(I, SwitchBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, UOS);
            Produce.Code(I);
            Produce.Down(I);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var printedName = Metadata.RequiredTextual(pack, Str.Literal("^printed_name"));
                Produce.InvPrimitive(I, CaseBip);
                Produce.Down(I);
                Produce.Val(I, K, InterValuePairs.Number((uint)i));
                Produce.Code(I);
                Produce.Down(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, printedName);
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
            }
            Produce.Up(I);
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define USE_OPTION_VALUES array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.UseOptionValuesHl);
            Synoptic.BeginArray(S, I, step, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                Synoptic.NumericEntry(S, Metadata.ReadNumeric(pack, Str.Literal("^configured_value")));
            }
            Synoptic.NumericEntry(S, 0);
            Synoptic.NumericEntry(S, 0);
            Synoptic.EndArray(S, I);
        }
    }
}

/// <summary>The synoptic resources for verbs (upstream's <c>SynopticVerbs::</c>).</summary>
public static class SynopticVerbs
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        if (InterNodeList.ArrayLen(inv.VerbFormNodes) > 0)
            InterNodeList.ArraySort(inv.VerbFormNodes, FormOrder);

        // Define TABLEOFVERBS array
        var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TableofverbsHl);
        Synoptic.BeginArray(S, I, step, iname);
        for (int i = 0; i < InterNodeList.ArrayLen(inv.VerbFormNodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(inv.VerbFormNodes.List[i].Node);
            Synoptic.SymbolEntry(S, Metadata.RequiredSymbol(pack, Str.Literal("^verb_value")));
        }
        Synoptic.NumericEntry(S, 0);
        Synoptic.EndArray(S, I);
    }

    public static int FormOrder(InaEntry E1, InaEntry E2)
    {
        var P1 = E1.Node;
        var P2 = E2.Node;
        var mod1 = MakeSynopticModuleStage.ModuleContaining(P1);
        var mod2 = MakeSynopticModuleStage.ModuleContaining(P2);
        var C1 = Metadata.ReadOptionalNumeric(mod1, Str.Literal("^category"));
        var C2 = Metadata.ReadOptionalNumeric(mod2, Str.Literal("^category"));
        int d = unchecked((int)C2 - (int)C1);
        if (d != 0) return d;

        var S1 = Metadata.ReadOptionalNumeric(InterPackage.Container(P1), Str.Literal("^verb_sorting"));
        var S2 = Metadata.ReadOptionalNumeric(InterPackage.Container(P2), Str.Literal("^verb_sorting"));
        d = unchecked((int)S1 - (int)S2);
        if (d != 0) return d;

        return E1.SortKey - E2.SortKey;
    }
}

/// <summary>The synoptic resources for test scripts (upstream's <c>SynopticTests::</c>).</summary>
public static class SynopticTests
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var f = step.Pipeline.Module.Foundation;
        var nodes = inv.TestNodes;
        if (InterNodeList.ArrayLen(nodes) > 0)
            InterNodeList.ArraySort(nodes, MakeSynopticModuleStage.ModuleOrder);

        // Define TESTSCRIPTSUB function
        var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TestscriptsubHl);
        Synoptic.BeginFunction(S, I, iname);
        if (InterNodeList.ArrayLen(nodes) == 0)
        {
            Produce.InvPrimitive(I, PrintBip);
            Produce.Down(I);
            Produce.ValText(I, Str.Literal(">--> No test scripts exist for this game.\n"));
            Produce.Up(I);
        }
        else
        {
            Produce.InvPrimitive(I, SwitchBip);
            Produce.Down(I);
            Produce.ValIname(I, K, HierarchyLocations.Iname(I, KitHierarchy.SpecialWordHl));
            Produce.Code(I);
            Produce.Down(I);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var name = Metadata.RequiredTextual(pack, Str.Literal("^name"));
                var len = Metadata.ReadNumeric(pack, Str.Literal("^length"));
                var textS = Synoptic.GetSymbol(pack, "script");
                var reqS = Synoptic.GetSymbol(pack, "requirements");
                Produce.InvPrimitive(I, CaseBip);
                Produce.Down(I);
                Produce.ValDword(I, name);
                Produce.Code(I);
                Produce.Down(I);
                Produce.InvCallIname(I, HierarchyLocations.Iname(I, KitHierarchy.TeststartHl));
                Produce.Down(I);
                Produce.ValSymbol(I, K, textS);
                Produce.ValSymbol(I, K, reqS);
                Produce.Val(I, K, InterValuePairs.Number(len));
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
            Produce.ValText(I, Str.Literal(">--> The following tests are available:\n"));
            Produce.Up(I);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var name = Metadata.RequiredTextual(pack, Str.Literal("^name"));
                var T = Str.New();
                f.WriteTo(T, "'test %S'\n", name);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, T);
                Produce.Up(I);
            }
            Produce.InvPrimitive(I, PrintBip);
            Produce.Down(I);
            Produce.ValText(I, Str.Literal("\n"));
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
        }
        Synoptic.EndFunction(S, I, step, iname);
    }
}
