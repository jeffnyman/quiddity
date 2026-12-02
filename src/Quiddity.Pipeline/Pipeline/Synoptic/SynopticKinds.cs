// Ported from Inform 7, inter/pipeline-module: Chapter 5/Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Final;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for kinds (upstream's <c>SynopticKinds::</c>).</summary>
public static class SynopticKinds
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var kinds = inv.KindNodes;
        if (InterNodeList.ArrayLen(kinds) > 0)
        {
            // Assign unique strong ID numbers
            InterNodeList.ArraySort(kinds, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(kinds); i++)
            {
                var pack = PackageInstruction.AtThisHead(kinds.List[i].Node);
                var idS = Metadata.OptionalSymbol(pack, Str.Literal("^strong_id"));
                if (idS is not null) InterSymbol.SetInt(idS, i + 2);
            }
        }
        if (InterNodeList.ArrayLen(inv.DerivedKindNodes) > 0)
            InterNodeList.ArraySort(inv.DerivedKindNodes, MakeSynopticModuleStage.ModuleOrder);

        // Define BASE_KIND_HWM
        {
            int hwm = InterNodeList.ArrayLen(kinds) + 2;
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.BaseKindHwmHl);
            Produce.NumericConstant(I, iname, K, (uint)hwm);
        }

        // Define KINDMETADATA
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.KindmetadataHl);
            Synoptic.BeginArray(S, I, step, iname);
            var pos = (uint)InterNodeList.ArrayLen(kinds) + 2;
            for (int dummyEntries = 1; dummyEntries <= 2; dummyEntries++)
                Synoptic.NumericEntry(S, 0);
            for (int i = 0; i < InterNodeList.ArrayLen(kinds); i++)
            {
                var pack = PackageInstruction.AtThisHead(kinds.List[i].Node);
                Synoptic.NumericEntry(S, pos);
                pos += 7;
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^has_block_values")) != 0) pos += 12;
            }
            for (int i = 0; i < InterNodeList.ArrayLen(kinds); i++)
            {
                var pack = PackageInstruction.AtThisHead(kinds.List[i].Node);

                // Write the strong ID field
                Synoptic.SymbolEntry(S, Metadata.RequiredSymbol(pack, Str.Literal("^strong_id")));

                // Write the printing function field
                if (Metadata.OptionalSymbol(pack, Str.Literal("^print_fn")) is not null &&
                    Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_subkind_of_object")) == 0)
                    Synoptic.SymbolEntry(S, Metadata.RequiredSymbol(pack, Str.Literal("^print_fn")));
                else
                    Synoptic.NumericEntry(S, 0);

                FunctionField(S, pack, "^cmp_fn");
                FunctionField(S, pack, "^mkdef_fn");

                // Write the enumeration array field
                var eaS = Metadata.OptionalSymbol(pack, Str.Literal("^enumeration_array"));
                if (eaS is not null) Synoptic.SymbolEntry(S, eaS);
                else Synoptic.NumericEntry(S, 0);

                // Write the domain size field
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^domain_size")) != 0)
                    Synoptic.NumericEntry(S, Metadata.ReadNumeric(pack, Str.Literal("^domain_size")));
                else
                    Synoptic.NumericEntry(S, 0);

                // Write the block values field
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^has_block_values")) != 0)
                    Synoptic.NumericEntry(S, 1);
                else
                    Synoptic.NumericEntry(S, 0);

                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^has_block_values")) != 0)
                {
                    FunctionField(S, pack, "^create_fn");
                    FunctionField(S, pack, "^cast_fn");
                    FunctionField(S, pack, "^copy_fn");
                    FunctionField(S, pack, "^copy_short_block_fn");
                    FunctionField(S, pack, "^quick_copy_fn");
                    FunctionField(S, pack, "^destroy_fn");
                    FunctionField(S, pack, "^make_mutable_fn");
                    FunctionField(S, pack, "^hash_fn");

                    // Write the short block size field
                    uint SB = 1;
                    if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^short_block_size")) > 0)
                        SB = Metadata.ReadNumeric(pack, Str.Literal("^short_block_size"));
                    Synoptic.NumericEntry(S, SB);

                    // Write the long block size field
                    if (Metadata.OptionalSymbol(pack, Str.Literal("^long_block_size_fn")) is not null)
                    {
                        Synoptic.SymbolEntry(S, Metadata.RequiredSymbol(pack, Str.Literal("^long_block_size_fn")));
                    }
                    else
                    {
                        if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^long_block_size")) > 0)
                            Synoptic.NumericEntry(S, Metadata.ReadNumeric(pack, Str.Literal("^long_block_size")));
                        else
                            Synoptic.NumericEntry(S, 0);
                    }

                    FunctionField(S, pack, "^serialise_fn");
                    FunctionField(S, pack, "^unserialise_fn");
                }
            }
            Synoptic.EndArray(S, I);
        }

        // Define DEFAULTVALUEFINDER function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.DefaultvaluefinderHl);
            Synoptic.BeginFunction(S, I, iname);
            var kS = Synoptic.Local(S, I, "k");
            for (int i = 0; i < InterNodeList.ArrayLen(inv.DerivedKindNodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(inv.DerivedKindNodes.List[i].Node);
                if (Metadata.ReadNumeric(pack, Str.Literal("^default_value_needed")) != 0)
                {
                    var rksS = Synoptic.GetSymbol(pack, "strong_id");
                    var dvS = Synoptic.GetSymbol(pack, "default_value");
                    Produce.InvPrimitive(I, IfBip);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, EqBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, kS);
                    Produce.ValSymbol(I, K, rksS);
                    Produce.Up(I);
                    Produce.Code(I);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, ReturnBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, dvS);
                    Produce.Up(I);
                    Produce.Up(I);
                    Produce.Up(I);
                }
            }
            Produce.Rfalse(I);
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define I7_KIND_NAME function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.I7KindNameHl);
            Synoptic.BeginFunction(S, I, iname);
            var kS = Synoptic.Local(S, I, "k");
            for (int i = 0; i < InterNodeList.ArrayLen(kinds); i++)
            {
                var pack = PackageInstruction.AtThisHead(kinds.List[i].Node);
                var classS = Metadata.OptionalSymbol(pack, Str.Literal("^object_class"));
                if (classS is not null)
                {
                    var pn = Metadata.RequiredTextual(pack, Str.Literal("^printed_name"));
                    Produce.InvPrimitive(I, IfBip);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, EqBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, kS);
                    Produce.ValSymbol(I, K, classS);
                    Produce.Up(I);
                    Produce.Code(I);
                    Produce.Down(I);
                    Produce.InvPrimitive(I, PrintBip);
                    Produce.Down(I);
                    Produce.ValText(I, pn);
                    Produce.Up(I);
                    Produce.Up(I);
                    Produce.Up(I);
                }
            }
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define SHOWMEKINDDETAILS function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ShowmekinddetailsHl);
            Synoptic.BeginFunction(S, I, iname);
            var whichS = Synoptic.Local(S, I, "which");
            var naS = Synoptic.Local(S, I, "na");
            var t0S = Synoptic.Local(S, I, "t_0");
            for (int i = 0; i < InterNodeList.ArrayLen(kinds); i++)
            {
                var pack = PackageInstruction.AtThisHead(kinds.List[i].Node);
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_object")) != 0)
                {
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
            }
            Produce.InvPrimitive(I, ReturnBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, naS);
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }

        // Define RUCKSACK_CLASS constant
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.RucksackClassHl);
            bool found = false;
            for (int i = 0; i < InterNodeList.ArrayLen(kinds); i++)
            {
                var pack = PackageInstruction.AtThisHead(kinds.List[i].Node);
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^rucksack_class")) != 0)
                {
                    var valueS = Metadata.RequiredSymbol(pack, Str.Literal("^object_class"));
                    Produce.SymbolConstant(I, iname, K, valueS);
                    found = true;
                    break;
                }
            }
            if (!found) Produce.NumericConstant(I, iname, K, 0);
        }

        // Define KINDHIERARCHY array
        {
            var L = new List<InterSymbol>();
            for (int i = 0; i < InterNodeList.ArrayLen(kinds); i++)
            {
                var pack = PackageInstruction.AtThisHead(kinds.List[i].Node);
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_subkind_of_object")) != 0)
                {
                    var kindName = Metadata.RequiredSymbol(pack, Str.Literal("^object_class"));
                    L.Add(kindName!);
                }
            }

            var orderedL = new List<InterSymbol>();
            CodeGen.SortSymbolList(orderedL, L, CodeGen.InSourceMdOrder);
            int n = 1;
            foreach (var kindName in orderedL)
                SymbolAnnotation.SetI(kindName, SymbolAnnotation.ObjectKindCounterIann, (uint)n++);

            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.KindhierarchyHl);
            Synoptic.BeginArray(S, I, step, iname);
            if (L.Count > 0)
            {
                Synoptic.SymbolEntry(S, RunningPipelines.GetSymbol(step, RunningPipelines.ObjectKindRpsym));
                Synoptic.NumericEntry(S, 0);
                foreach (var kindName in orderedL)
                {
                    Synoptic.SymbolEntry(S, kindName);
                    var superName = TypenameInstruction.Super(kindName);
                    if (superName is not null && superName != RunningPipelines.GetSymbol(step, RunningPipelines.ObjectKindRpsym))
                        Synoptic.NumericEntry(S, KindOfObjectCount(step, superName));
                    else
                        Synoptic.NumericEntry(S, 0);
                }
            }
            else
            {
                Synoptic.NumericEntry(S, 0);
                Synoptic.NumericEntry(S, 0);
            }
            Synoptic.EndArray(S, I);
        }
    }

    /// <summary>Upstream's paragraphs writing a function field, or 0 if there is none.</summary>
    private static void FunctionField(SynopticState S, InterPackage? pack, string key)
    {
        if (Metadata.OptionalSymbol(pack, Str.Literal(key)) is not null)
            Synoptic.SymbolEntry(S, Metadata.RequiredSymbol(pack, Str.Literal(key)));
        else
            Synoptic.NumericEntry(S, 0);
    }

    public static uint KindOfObjectCount(PipelineStep step, InterSymbol? kindName)
    {
        if (kindName is null || kindName == RunningPipelines.GetSymbol(step, RunningPipelines.ObjectKindRpsym)) return 0;
        int N = SymbolAnnotation.GetI(kindName, SymbolAnnotation.ObjectKindCounterIann);
        if (N >= 0) return (uint)N;
        return 0;
    }
}
