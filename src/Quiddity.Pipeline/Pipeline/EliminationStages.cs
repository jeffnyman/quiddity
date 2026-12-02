// Ported from Inform 7, inter/pipeline-module: Chapter 6/Eliminate Redundant Matter Stage.w,
// Chapter 6/Eliminate Redundant Labels Stage.w and Chapter 6/Eliminate Redundant Operations Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// The <c>eliminate-redundant-matter</c> stage, which removes packages that nothing
/// uses (upstream's <c>EliminateRedundantMatterStage::</c>).
/// </summary>
public static class EliminateRedundantMatterStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "eliminate-redundant-matter", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        var I = step.Ephemera.Tree!;
        InterTree.Traverse(I, Preserver, step, null, (int)InterInstruction.PackageIst);
        InterTree.Traverse(I, Destroyer, step, null, (int)InterInstruction.PackageIst);
        return true;
    }

    private static void Preserver(InterTree I, InterTreeNode P, object? state)
    {
        var step = (PipelineStep)state!;
        var pack = PackageInstruction.AtThisHead(P);
        var ptype = InterPackage.Type(pack);
        if (ptype == RunningPipelines.GetSymbol(step, RunningPipelines.CommandPtypeRpsym))
        {
            Preserve(pack!, step, null, "it's a _command package");
        }
        else if (ptype == RunningPipelines.GetSymbol(step, RunningPipelines.PropertyPtypeRpsym))
        {
            var N = InterPackage.Name(pack);
            if (Str.Eq(N, Str.Literal("workflag_prop"))) Preserve(pack!, step, null, "it's workflag");
            if (Str.Eq(N, Str.Literal("pluralname_prop"))) Preserve(pack!, step, null, "it's pluralname");
            if (Str.Eq(N, Str.Literal("ambigpluralname_prop"))) Preserve(pack!, step, null, "it's ambigpluralname");
            if (Str.Eq(N, Str.Literal("proper_prop"))) Preserve(pack!, step, null, "it's proper");
        }
        else if (ptype == RunningPipelines.GetSymbol(step, RunningPipelines.FunctionPtypeRpsym))
        {
            var N = InterPackage.Name(pack);
            if (Str.Eq(N, Str.Literal("Main_fn"))) Preserve(pack!, step, null, "it's Main");
            if (Str.Eq(N, Str.Literal("MistakeActionSub_fn"))) Preserve(pack!, step, null, "it's MistakeActionSub");
            if (Str.Eq(N, Str.Literal("TestScriptSub_fn"))) Preserve(pack!, step, null, "it's TestScriptSub");
        }
    }

    private static void Preserve(InterPackage pack, PipelineStep step, InterPackage? witness, string reason)
    {
        if ((pack.PackageFlags & InterPackage.UsedPackageFlag) != 0) return;
        InterPackage.SetFlag(pack, InterPackage.UsedPackageFlag);
        var m = step.Pipeline.Module;
        if (witness is not null)
            m.Foundation.LogIf(m.EliminationDA, "Need $6 because of $6 (because %w)\n", pack, witness, reason);
        else
            m.Foundation.LogIf(m.EliminationDA, "Need $6 (because %w)\n", pack, reason);

        // Preserve the parent of the package
        var parent = InterPackage.Parent(pack);
        if (parent is not null) Preserve(parent, step, pack, "it's the parent");

        // Preserve the packages of any external symbols used
        var tab = InterPackage.Scope(pack);
        foreach (var symb in InterSymbolsTable.Symbols(tab))
        {
            if (Wiring.IsWired(symb))
            {
                var E = Wiring.CableEnd(symb);
                var needed = InterSymbol.Package(E);
                Preserve(needed!, step, pack, "it's an external symbol");
            }
        }

        // Preserve the subpackages of a function or action
        string? rationale = null;
        var ptype = InterPackage.Type(pack);
        if (ptype == RunningPipelines.GetSymbol(step, RunningPipelines.FunctionPtypeRpsym))
            rationale = "it's a _function block";
        if (ptype == RunningPipelines.GetSymbol(step, RunningPipelines.ActionPtypeRpsym))
            rationale = "it's an _action subpackage";
        if (rationale is not null)
        {
            var D = InterPackage.Head(pack);
            foreach (var C in InterTree.Children(D))
                if (Inode.Is(C, InterInstruction.PackageIst))
                {
                    var P = PackageInstruction.AtThisHead(C);
                    Preserve(P!, step, pack, rationale);
                }
        }
    }

    private static void Destroyer(InterTree I, InterTreeNode P, object? state)
    {
        var step = (PipelineStep)state!;
        var pack = PackageInstruction.AtThisHead(P);
        if (pack is not null && (pack.PackageFlags & InterPackage.UsedPackageFlag) == 0)
        {
            var m = step.Pipeline.Module;
            m.Foundation.LogIf(m.EliminationDA, "Striking unused package $6 (type %S)\n",
                pack, InterSymbol.Identifier(InterPackage.Type(pack)));
            NodePlacement.Remove(P);
        }
    }
}

/// <summary>
/// The <c>eliminate-redundant-labels</c> stage, which removes labels that no code
/// jumps to (upstream's <c>EliminateRedundantLabelsStage::</c>).
/// </summary>
public static class EliminateRedundantLabelsStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "eliminate-redundant-labels", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        var count = new StrongBoxInt();
        InterTree.Traverse(step.Ephemera.Tree!, Visitor, count, null, (int)InterInstruction.PackageIst);
        if (count.Value > 0)
            step.Pipeline.Module.Foundation.Log("%d redundant label(s) removed\n", count.Value);
        return true;
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? state)
    {
        var count = (StrongBoxInt)state!;
        var pack = PackageInstruction.AtThisHead(P);
        if (InterPackage.IsAFunctionBody(pack))
        {
            var localSymbols = InterPackage.Scope(pack);
            // Mark all the labels for this function as being unused
            foreach (var S in InterSymbolsTable.Symbols(localSymbols))
                if (InterSymbol.IsLabel(S))
                    InterSymbol.ClearFlag(S, InterSymbol.UsedMarkIsymf);
            // Look through the function for mentions of labels, marking those as used
            TraverseCodeTree(InterPackage.Head(pack)!);
            // Remove any labels still marked as unused
            foreach (var S in InterSymbolsTable.Symbols(localSymbols))
                if (InterSymbol.IsLabel(S))
                    if (!InterSymbol.GetFlag(S, InterSymbol.UsedMarkIsymf))
                    {
                        InterSymbol.StrikeDefinition(S);
                        InterSymbolsTable.RemoveSymbol(S);
                        count.Value++;
                    }
        }
    }

    private static void TraverseCodeTree(InterTreeNode P)
    {
        foreach (var F in InterTree.Children(P))
        {
            if (Inode.Is(F, InterInstruction.LabIst))
            {
                var lab = LabInstruction.LabelSymbol(F);
                InterSymbol.SetFlag(lab, InterSymbol.UsedMarkIsymf);
            }
            TraverseCodeTree(F);
        }
    }
}

/// <summary>
/// The <c>eliminate-redundant-operations</c> stage, which removes arithmetic and logical
/// operations with an identity operand, such as adding 0 (upstream's
/// <c>EliminateRedundantOperationsStage::</c>).
/// </summary>
public static class EliminateRedundantOperationsStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "eliminate-redundant-operations", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        var count = new StrongBoxInt();
        InterTree.Traverse(step.Ephemera.Tree!, Visitor, count, null, 0);
        if (count.Value > 0)
            step.Pipeline.Module.Foundation.Log("%d redundant operation(s) removed\n", count.Value);
        return true;
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? state)
    {
        if (Inode.Is(P, InterInstruction.PackageIst))
        {
            var pack = PackageInstruction.AtThisHead(P);
            if (InterPackage.IsAFunctionBody(pack))
                TraverseCodeTree(InterPackage.Head(pack)!, (StrongBoxInt)state!);
        }
    }

    private static void TraverseCodeTree(InterTreeNode P, StrongBoxInt count)
    {
        foreach (var F in InterTree.ChildrenProtected(P))
            TraverseCodeTree(F, count);
        foreach (var F in InterTree.ChildrenProtected(P))
        {
            int[] iden = [-1, -1];
            if (Inode.Is(F, InterInstruction.InvIst) && InvInstruction.Method(F) == InvInstruction.PrimitiveInvmeth)
            {
                var prim = InvInstruction.Primitive(F);
                var bip = Primitives.ToBip(P.Tree, prim);
                if (bip == Primitives.OrBip) { iden[1] = 0; }
                if (bip == Primitives.AndBip) { iden[1] = 1; }
                if (bip == Primitives.PlusBip) { iden[0] = 0; iden[1] = 0; }
                if (bip == Primitives.MinusBip) { iden[1] = 0; }
                if (bip == Primitives.TimesBip) { iden[0] = 1; iden[1] = 1; }
                if (bip == Primitives.DivideBip) { iden[1] = 1; }
            }
            if (iden[0] >= 0 || iden[1] >= 0)
            {
                // Perhaps simplify the operation
                InterTreeNode?[] operands = [InterTree.FirstChild(F), InterTree.SecondChild(F)];
                if (operands[0] is not null && operands[1] is not null)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        if (iden[i] >= 0 && Inode.Is(operands[i], InterInstruction.ValIst))
                        {
                            var val = ValInstruction.Value(operands[i]);
                            if (InterValuePairs.IsNumber(val) &&
                                InterValuePairs.ToNumber(val) == (uint)iden[i])
                            {
                                count.Value++;
                                NodePlacement.Remove(operands[i]!);
                                NodePlacement.MoveTo(operands[1 - i]!, InterBookmark.ImmediatelyAfter(F));
                                NodePlacement.SetLevels(operands[1 - i]!, Inode.GetLevel(F));
                                NodePlacement.Remove(F);
                                break;
                            }
                        }
                    }
                }
            }
        }
    }
}

/// <summary>A counter shared with a tree visitor (upstream uses a global).</summary>
internal sealed class StrongBoxInt
{
    public int Value;
}
