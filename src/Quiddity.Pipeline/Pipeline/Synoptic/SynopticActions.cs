// Ported from Inform 7, inter/pipeline-module: Chapter 5/Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using static Quiddity.Building.Primitives;

namespace Quiddity.Pipeline;

/// <summary>The synoptic resources for actions (upstream's <c>SynopticActions::</c>).</summary>
public static class SynopticActions
{
    /// <summary>Upstream's <c>REQUIRES_ACCESS</c> and <c>REQUIRES_POSSESSION</c>.</summary>
    public const uint RequiresAccess = 3;
    public const uint RequiresPossession = 4;

    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        var S = step.Pipeline.Module.SynopticState;
        var K = step.Pipeline.Module.Building.KValue;
        var f = step.Pipeline.Module.Foundation;
        var nodes = inv.ActionNodes;
        if (InterNodeList.ArrayLen(nodes) > 0)
        {
            // Assign unique action ID numbers
            InterNodeList.ArraySort(nodes, MakeSynopticModuleStage.ModuleOrder);
            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var D = Synoptic.GetDefinition(pack, "action_id");
                ConstantInstruction.SetConstant(D, InterValuePairs.Number((uint)i));
                var D2 = Synoptic.GetOptionalDefinition(pack, "var_id");
                if (D2 is not null) ConstantInstruction.SetConstant(D2, InterValuePairs.Number((uint)i + 20000));
            }
        }

        // Define CCOUNT_ACTION_NAME
        Produce.NumericConstant(I, HierarchyLocations.Iname(I, SynopticHierarchy.CcountActionNameHl), K,
            (uint)InterNodeList.ArrayLen(nodes));
        // Define AD_RECORDS
        Produce.NumericConstant(I, HierarchyLocations.Iname(I, SynopticHierarchy.AdRecordsHl), K,
            (uint)InterNodeList.ArrayLen(nodes));

        if (InterNodeList.ArrayLen(nodes) > 0)
        {
            // Define ACTIONHAPPENED array
            {
                var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ActionhappenedHl);
                Synoptic.BeginArray(S, I, step, iname);
                for (int i = 0; i <= InterNodeList.ArrayLen(nodes) / 16; i++)
                    Synoptic.NumericEntry(S, 0);
                Synoptic.NumericEntry(S, 0);
                Synoptic.EndArray(S, I);
            }

            // Define ACTIONCODING array
            {
                var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ActioncodingHl);
                Synoptic.BeginArray(S, I, step, iname);
                for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
                {
                    var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                    var doubleSharpS = Metadata.OptionalSymbol(pack, Str.Literal("^double_sharp"));
                    var no = Metadata.ReadOptionalNumeric(pack, Str.Literal("^no_coding"));
                    if (no != 0 || doubleSharpS is null) Synoptic.NumericEntry(S, 0);
                    else Synoptic.SymbolEntry(S, doubleSharpS);
                }
                Synoptic.NumericEntry(S, 0);
                Synoptic.EndArray(S, I);
            }

            // Define ACTIONDATA array
            {
                var iname = HierarchyLocations.Iname(I, SynopticHierarchy.ActiondataHl);
                Synoptic.BeginBoundedArray(S, I, step, iname);
                for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
                {
                    var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                    var doubleSharpS = Metadata.OptionalSymbol(pack, Str.Literal("^double_sharp"));
                    if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^action_assimilated")) != 0)
                    {
                        if (doubleSharpS is not null) Synoptic.SymbolEntry(S, doubleSharpS);
                        else Synoptic.NumericEntry(S, 0);
                        Synoptic.NumericEntry(S, 0x38);
                        Synoptic.NumericEntry(S, 0);
                        Synoptic.NumericEntry(S, 0);
                        Synoptic.NumericEntry(S, 0);
                    }
                    else
                    {
                        Synoptic.SymbolEntry(S, doubleSharpS);
                        var outOfWorld = Metadata.ReadNumeric(pack, Str.Literal("^out_of_world"));
                        var requiresLight = Metadata.ReadNumeric(pack, Str.Literal("^requires_light"));
                        var canHaveNoun = Metadata.ReadNumeric(pack, Str.Literal("^can_have_noun"));
                        var canHaveSecond = Metadata.ReadNumeric(pack, Str.Literal("^can_have_second"));
                        var nounAccess = Metadata.ReadNumeric(pack, Str.Literal("^noun_access"));
                        var secondAccess = Metadata.ReadNumeric(pack, Str.Literal("^second_access"));
                        var nounKind = Metadata.RequiredSymbol(pack, Str.Literal("^noun_kind"));
                        var secondKind = Metadata.RequiredSymbol(pack, Str.Literal("^second_kind"));
                        int mn = 0, ms = 0, ml = 0, mnp = 1, msp = 1, hn = 0, hs = 0;
                        if (requiresLight != 0) ml = 1;
                        if (nounAccess == RequiresAccess) mn = 1;
                        if (secondAccess == RequiresAccess) ms = 1;
                        if (nounAccess == RequiresPossession) { mn = 1; hn = 1; }
                        if (secondAccess == RequiresPossession) { ms = 1; hs = 1; }
                        if (canHaveNoun == 0) mnp = 0;
                        if (canHaveSecond == 0) msp = 0;
                        var bitmap = (uint)(mn + ms * 0x02 + ml * 0x04 + mnp * 0x08 +
                            msp * 0x10 + (outOfWorld != 0 ? 1 : 0) * 0x20 + hn * 0x40 + hs * 0x80);
                        Synoptic.NumericEntry(S, bitmap);
                        Synoptic.SymbolEntry(S, nounKind);
                        Synoptic.SymbolEntry(S, secondKind);
                        var vcS = Metadata.OptionalSymbol(pack, Str.Literal("^var_creator"));
                        if (vcS is not null) Synoptic.SymbolEntry(S, vcS);
                        else Synoptic.NumericEntry(S, 0);
                    }
                    Synoptic.NumericEntry(S, (uint)(20000 + i));
                }
                Synoptic.NumericEntry(S, 0);
                Synoptic.EndArray(S, I);
            }
        }

        // Define DB_ACTION_DETAILS function
        {
            var iname = HierarchyLocations.Iname(I, SynopticHierarchy.DbActionDetailsHl);
            Synoptic.BeginFunction(S, I, iname);
            var actS = Synoptic.Local(S, I, "act");
            var nS = Synoptic.Local(S, I, "n");
            var sS = Synoptic.Local(S, I, "s");
            var forSayS = Synoptic.Local(S, I, "for_say");
            Produce.InvPrimitive(I, SwitchBip);
            Produce.Down(I);
            Produce.ValSymbol(I, K, actS);
            Produce.Code(I);
            Produce.Down(I);

            for (int i = 0; i < InterNodeList.ArrayLen(nodes); i++)
            {
                var pack = PackageInstruction.AtThisHead(nodes.List[i].Node);
                var debugFnS = Metadata.OptionalSymbol(pack, Str.Literal("^debug_fn"));
                var doubleSharpS = Metadata.OptionalSymbol(pack, Str.Literal("^double_sharp"));
                if (doubleSharpS is not null)
                {
                    Produce.InvPrimitive(I, CaseBip);
                    Produce.Down(I);
                    Produce.ValSymbol(I, K, doubleSharpS);
                    Produce.Code(I);
                    Produce.Down(I);
                    if (debugFnS is not null)
                    {
                        Produce.InvCallSymbol(I, debugFnS);
                        Produce.Down(I);
                        Produce.ValSymbol(I, K, nS);
                        Produce.ValSymbol(I, K, sS);
                        Produce.ValSymbol(I, K, forSayS);
                        Produce.Up(I);
                    }
                    else
                    {
                        Produce.InvPrimitive(I, PrintBip);
                        Produce.Down(I);
                        var T = Str.New();
                        f.WriteTo(T, "performing kit action %S", InterSymbol.Identifier(doubleSharpS));
                        Produce.ValText(I, T);
                        Produce.Up(I);
                    }
                    Produce.Up(I);
                    Produce.Up(I);
                }
            }

            Produce.Up(I);
            Produce.Up(I);
            Synoptic.EndFunction(S, I, step, iname);
        }
    }
}
