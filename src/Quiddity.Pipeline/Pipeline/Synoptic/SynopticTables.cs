// Ported from Inform 7, inter/pipeline-module: Chapter 5/Tables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for tables and their columns (upstream's <c>SynopticTables::</c>).</summary>
public static class SynopticTables
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        if (InterNodeList.ArrayLen(inv.TableNodes) > 0)
        {
            // Assign unique table ID numbers
            InterNodeList.ArraySort(inv.TableNodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableNodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "table_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i + 1));
            }
        }
        if (InterNodeList.ArrayLen(inv.TableColumnNodes) > 0)
        {
            // Assign unique table column ID numbers
            InterNodeList.ArraySort(inv.TableColumnNodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableColumnNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableColumnNodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "table_column_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i + 100));
            }
        }
        if (InterNodeList.ArrayLen(inv.TableColumnUsageNodes) > 0)
        {
            InterNodeList.ArraySort(inv.TableColumnUsageNodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableColumnUsageNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableColumnUsageNodes.List[i].Node);
                var ID = Synoptic.GetDefinition(pack, "column_identity");
                InterSymbol? idS = null;
                var idVal = ConstantInstruction.Constant(ID);
                if (InterValuePairs.IsSymbolic(idVal))
                    idS = InterValuePairs.ToSymbolAt(idVal, ID);
                if (idS is null) InternalErrorException.Raise("column_identity not a symbol", "inter/pipeline-module/Chapter 5/Tables.w", 21);
                var IDdef = InterSymbol.Definition(idS);
                var D = Synoptic.GetDefinition(pack, "column_bits");
                var DBits = InterValuePairs.ToNumber(ConstantInstruction.Constant(D));
                var IDBits = InterValuePairs.ToNumber(ConstantInstruction.Constant(IDdef));
                ConstantInstruction.SetConstant(D, InterValuePairs.Number(DBits + IDBits));
            }
        }

        // Define TABLEOFTABLES array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TableoftablesHl);
            Synoptic.BeginArray(S, I, step, iname);
            Synoptic.SymbolEntry(S, InterNames.ToSymbol(
                HierarchyLocations.Iname(I, KitHierarchy.TheemptytableHl)));
            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableNodes.List[i].Node);
                var valueS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
                Synoptic.SymbolEntry(S, valueS);
            }
            Synoptic.NumericEntry(S, 0);
            Synoptic.NumericEntry(S, 0);
            Synoptic.EndArray(S, I);
        }

        // Define PRINT_TABLE function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.PrintTableHl);
            Synoptic.BeginFunction(S, I, iname);
            var TS = Synoptic.Local(S, I, "T");
            Produce.InvPrimitive(I, SwitchBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, TS);
            Produce.Code(I);
            Produce.Down(I);
            Produce.InvPrimitive(I, CaseBip);
            Produce.Down(I);
            Produce.ValIname(I, K, HierarchyLocations.Iname(I, KitHierarchy.TheemptytableHl));
            Produce.Code(I);
            Produce.Down(I);
            Produce.InvPrimitive(I, PrintBip);
            Produce.Down(I);
            Produce.ValText(I, Str.Literal("(the empty table)"));
            Produce.Up(I);
            Produce.Rtrue(I);
            Produce.Up(I);
            Produce.Up(I);

            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableNodes.List[i].Node);
                var valueS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
                var printedName = Metadata.RequiredTextual(pack, Str.Literal("^printed_name"));
                Produce.InvPrimitive(I, CaseBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, valueS);
                Produce.Code(I);
                Produce.Down(I);
                Produce.InvPrimitive(I, PrintBip);
                Produce.Down(I);
                Produce.ValText(I, printedName);
                Produce.Up(I);
                Produce.Rtrue(I);
                Produce.Up(I);
                Produce.Up(I);
            }

            Produce.InvPrimitive(I, DefaultBip);
            Produce.Down(I);
            Produce.Code(I);
            Produce.Down(I);
            Produce.InvPrimitive(I, PrintBip);
            Produce.Down(I);
            Produce.ValText(I, Str.Literal("** No such table **"));
            Produce.Up(I);
            Produce.Rtrue(I);
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define TC_KOV function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TcKovHl);
            Synoptic.BeginFunction(S, I, iname);
            var tcS = Synoptic.Local(S, I, "tc");
            var unkS = Synoptic.Local(S, I, "unk");
            Produce.InvPrimitive(I, SwitchBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, tcS);
            Produce.Code(I);
            Produce.Down(I);

            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableColumnNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableColumnNodes.List[i].Node);
                var tcKind = Metadata.RequiredSymbol(pack, Str.Literal("^column_kind"));
                Produce.InvPrimitive(I, CaseBip);
                Produce.Down(I);
                Produce.Val(I, K, InterValuePairs.Number((uint)(i + 100)));
                Produce.Code(I);
                Produce.Down(I);
                Produce.InvPrimitive(I, ReturnBip);
                Produce.Down(I);
                Produce.ValSymbol(I, K, tcKind);
                Produce.Up(I);
                Produce.Up(I);
                Produce.Up(I);
            }

            Produce.Up(I);
            Produce.Up(I);
            Produce.InvPrimitive(I, ReturnBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, unkS);
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define TB_BLANKS array
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.TbBlanksHl);
            Synoptic.BeginByteArray(S, I, step, iname);
            uint hwm = 0;
            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableColumnUsageNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableColumnUsageNodes.List[i].Node);
                var D = Synoptic.GetOptionalDefinition(pack, "column_blanks");
                if (D is not null)
                {
                    ConstantInstruction.SetConstant(D, InterValuePairs.Number(hwm));
                    var B = Synoptic.GetDefinition(pack, "^column_blank_data");
                    for (int j = 0; j < ConstantInstruction.ListLen(B); j++)
                    {
                        Synoptic.NumericEntry(S, InterValuePairs.ToNumber(ConstantInstruction.ListEntry(B, j)));
                        hwm++;
                    }
                }
            }
            Synoptic.NumericEntry(S, 0);
            Synoptic.NumericEntry(S, 0);
            Synoptic.EndArray(S, I);
        }

        // Define RANKING_TABLE constant
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.RankingTableHl);
            bool found = false;
            for (int i = 0; i < InterNodeList.ArrayLen(inv.TableNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.TableNodes.List[i].Node);
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^ranking_table")) != 0)
                {
                    var valueS = Metadata.RequiredSymbol(pack, Str.Literal("^value"));
                    Produce.SymbolConstant(I, iname, K, valueS);
                    found = true;
                    break;
                }
            }
            if (!found) Produce.NumericConstant(I, iname, K, 0);
        }
    }
}
