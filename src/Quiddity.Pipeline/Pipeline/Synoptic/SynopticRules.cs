// Ported from Inform 7, inter/pipeline-module: Chapter 5/Rules.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for rules and rulebooks (upstream's <c>SynopticRules::</c>).</summary>
public static class SynopticRules
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        if (InterNodeList.ArrayLen(inv.RulebookNodes) > 0)
        {
            // Assign unique rulebook ID numbers
            InterNodeList.ArraySort(inv.RulebookNodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.RulebookNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.RulebookNodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "rulebook_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
            }
        }
        bool economy = false;
        var meS = InterSymbolsTable.UrlToSymbol(I, Str.Literal("/main/completion/basics/^memory_economy"));
        if (meS is not null) economy = InterSymbol.EvaluateToInt(meS) != 0;

        // Define NUMBER_RULEBOOKS_CREATED
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.NumberRulebooksCreatedHl);
            Produce.NumericConstant(I, iname, K, (uint)InterNodeList.ArrayLen(inv.RulebookNodes));
        }

        // Define RulebookNames array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.RulebooknamesHl);
            Synoptic.BeginArray(S, I, step, iname);
            if (economy)
            {
                Synoptic.NumericEntry(S, 0);
                Synoptic.NumericEntry(S, 0);
            }
            else
            {
                for (int i = 0; i < InterNodeList.ArrayLen(inv.RulebookNodes); i++)
                {
                    var pack = PackageInstruction.AtThisHead(inv.RulebookNodes.List[i].Node);
                    var name = Metadata.RequiredTextual(pack, Str.Literal("^printed_name"));
                    Synoptic.TextualEntry(S, name);
                }
            }
            Synoptic.EndArray(S, I);
        }

        if (economy)
        {
            // Define SlowLookup as a function
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.SlowLookupHl);
            Synoptic.BeginFunction(S, I, iname);
            var rbS = Synoptic.Local(S, I, "rb");

            Produce.InvPrimitive(I, SwitchBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, rbS);
            Produce.Code(I);
            Produce.Down(I);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.RulebookNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.RulebookNodes.List[i].Node);
                var vcS = Metadata.OptionalSymbol(pack, Str.Literal("^var_creator"));
                if (vcS is not null)
                {
                    Produce.InvPrimitive(I, CaseBip);
                    Produce.Down(I);
                    Produce.Val(I, K, InterValuePairs.Number((uint)i));
                    Produce.Code(I);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, ReturnBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, vcS);
                    Produce.Up(I);
                    Produce.Up(I);
                    Produce.Up(I);
                }
            }
            Produce.Up(I);
            Produce.Up(I);
            Produce.InvPrimitive(I, ReturnBip);
            Produce.Down(I);
            Produce.Val(I, K, InterValuePairs.Number(0));
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }
        else
        {
            // Define SlowLookup as a function
            {
                var iname = HierarchyLocations.Iname(I, SynopticHierarchy.SlowLookupHl);
                Synoptic.BeginFunction(S, I, iname);
                var rbS = Synoptic.Local(S, I, "rb");
                Produce.InvPrimitive(I, ReturnBip);
                Produce.Down(I);
                Produce.InvPrimitive(I, LookupBip);
                Produce.Down(I);
                Produce.ValIname(I, K, HierarchyLocations.Iname(I, SynopticHierarchy.RulebookVarCreatorsHl));
                Produce.ValSymbol(I, K, rbS);
                Produce.Up(I);
                Produce.Up(I);
                Synoptic.EndFunction(S, I, step, iname);
            }
            // Define rulebook_var_creators array
            {
                var iname = HierarchyLocations.Iname(I, SynopticHierarchy.RulebookVarCreatorsHl);
                Synoptic.BeginArray(S, I, step, iname);
                for (int i = 0; i < InterNodeList.ArrayLen(inv.RulebookNodes); i++)
                {
                    var pack = PackageInstruction.AtThisHead(inv.RulebookNodes.List[i].Node);
                    var vcS = Metadata.OptionalSymbol(pack, Str.Literal("^var_creator"));
                    if (vcS is not null) Synoptic.SymbolEntry(S, vcS);
                    else Synoptic.NumericEntry(S, 0);
                }
                Synoptic.EndArray(S, I);
            }
        }

        // Define rulebooks_array array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.RulebooksArrayHl);
            Synoptic.BeginArray(S, I, step, iname);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.RulebookNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.RulebookNodes.List[i].Node);
                var fnS = Metadata.RequiredSymbol(pack, Str.Literal("^run_fn"));
                Synoptic.SymbolEntry(S, fnS);
            }
            Synoptic.NumericEntry(S, 0);
            Synoptic.EndArray(S, I);
        }

        // Define RulePrintingRule function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.RuleprintingruleHl);
            Synoptic.BeginFunction(S, I, iname);
            var RS = Synoptic.Local(S, I, "R");

            Produce.InvPrimitive(I, IfelseBip);
            Produce.Down(I);
            Produce.InvPrimitive(I, AndBip);
            Produce.Down(I);
            Produce.InvPrimitive(I, GeBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, RS);
            Produce.Val(I, K, InterValuePairs.Number(0));
            Produce.Up(I);
            Produce.InvPrimitive(I, LtBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, RS);
            Produce.Val(I, K, InterValuePairs.Number((uint)InterNodeList.ArrayLen(inv.RulebookNodes)));
            Produce.Up(I);
            Produce.Up(I);
            Produce.Code(I);
            Produce.Down(I);
            // Print a rulebook name
            if (economy)
            {
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal("(rulebook "));
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintnumberBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, RS);
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal(")"));
                Produce.Up(I);
            }
            else
            {
                Produce.InvPrimitive(I, PrintstringBip);
                Produce.Down(I);
                Produce.InvPrimitive(I, LookupBip);
                Produce.Down(I);
                Produce.ValIname(I, K, HierarchyLocations.Iname(I, SynopticHierarchy.RulebooknamesHl));
                Produce.ValSymbol(I, K, RS);
                Produce.Up(I);
                Produce.Up(I);
            }
            Produce.Up(I);
            Produce.Code(I);
            Produce.Down(I);
            // Print a rule name
            if (economy)
            {
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal("(rule at address "));
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintnumberBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, RS);
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal(")"));
                Produce.Up(I);
            }
            else
            {
                for (int i = 0; i < InterNodeList.ArrayLen(inv.RuleNodes); i++)
                {
                    var pack = PackageInstruction.AtThisHead(inv.RuleNodes.List[i].Node);
                    var name = Metadata.RequiredTextual(pack, Str.Literal("^printed_name"));
                    var ruleS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
                    if (Str.Len(name) == 0) continue;
                    Produce.InvPrimitive(I, IfBip);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, EqBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, RS);
                    Produce.ValSymbol(I, K, ruleS);
                    Produce.Up(I);
                    Produce.Code(I);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, PrintBip);
                    Produce.Down(I);
                    Produce.ValText(I, name);
                    Produce.Up(I);
                    Produce.Rtrue(I);
                    Produce.Up(I);
                    Produce.Up(I);
                }
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal("(nameless rule at address "));
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintnumberBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, RS);
                Produce.Up(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, Str.Literal(")"));
                Produce.Up(I);
            }
            Produce.Up(I);
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }
    }
}
