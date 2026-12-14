// Ported from Inform 7, inter/pipeline-module: Chapter 5/Synoptic Utilities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// What upstream keeps in globals while compiling the synoptic module: the cached
/// inventory, and the function or array being compiled.
/// </summary>
public sealed class SynopticState
{
    internal SynopticState(PipelineModule m) => Module = m;

    public PipelineModule Module { get; }

    /// <summary>Upstream's <c>cached_inventory</c> and <c>cache_is_for</c>.</summary>
    internal TreeInventory? CachedInventory;
    internal InterTree? CacheIsFor;

    /// <summary>Upstream's <c>synoptic_fn_package</c> and <c>synoptic_fn_ps</c>.</summary>
    internal InterPackage? SynopticFnPackage;
    internal PackagingState SynopticFnPs;

    /// <summary>Upstream's <c>synoptic_array_node</c> and <c>synoptic_array_ps</c>.</summary>
    internal InterTreeNode? SynopticArrayNode;
    internal PackagingState SynopticArrayPs;
}

/// <summary>
/// Utilities for compiling the synoptic module (upstream's <c>Synoptic::</c>).
/// Upstream keeps the function and array being compiled in globals; here they are
/// in the <see cref="SynopticState"/> passed as the first argument.
/// </summary>
public static class Synoptic
{
    public static InterSymbol? GetSymbol(InterPackage? pack, TextStream? name)
    {
        var locS = InterSymbolsTable.SymbolFromName(InterPackage.Scope(pack), name);
        if (locS is null) Metadata.Err("package symbol not found", pack, name);
        return locS;
    }

    public static InterSymbol? GetSymbol(InterPackage? pack, string name) => GetSymbol(pack, Str.Literal(name));

    public static InterTreeNode GetDefinition(InterPackage? pack, TextStream? name)
    {
        var defS = InterSymbolsTable.SymbolFromName(InterPackage.Scope(pack), name);
        if (defS is null)
        {
            pack!.Module.Foundation.Log("Unable to find symbol %S in $6\n", name, pack);
            InternalErrorException.Raise("no symbol", "inter/pipeline-module/Chapter 5/Synoptic Utilities.w", 20);
        }
        var D = defS!.DefinitionNode;
        if (D is null)
        {
            pack!.Module.Foundation.Log("Undefined symbol %S in $6\n", name, pack);
            InternalErrorException.Raise("undefined symbol", "inter/pipeline-module/Chapter 5/Synoptic Utilities.w", 25);
        }
        return D!;
    }

    public static InterTreeNode GetDefinition(InterPackage? pack, string name) => GetDefinition(pack, Str.Literal(name));

    public static InterSymbol? GetOptionalSymbol(InterPackage? pack, TextStream? name) =>
        InterSymbolsTable.SymbolFromName(InterPackage.Scope(pack), name);

    public static InterTreeNode? GetOptionalDefinition(InterPackage? pack, TextStream? name)
    {
        var defS = InterSymbolsTable.SymbolFromName(InterPackage.Scope(pack), name);
        if (defS is null) return null;
        var D = defS.DefinitionNode;
        if (D is null) InternalErrorException.Raise("undefined symbol", "inter/pipeline-module/Chapter 5/Synoptic Utilities.w", 42);
        return D;
    }

    public static InterTreeNode? GetOptionalDefinition(InterPackage? pack, string name) =>
        GetOptionalDefinition(pack, Str.Literal(name));

    public static InterSymbol NewSymbol(InterPackage? pack, TextStream? name) =>
        InterSymbolsTable.CreateWithUniqueName(InterPackage.Scope(pack), name);

    public static void TextualConstant(InterTree I, PipelineStep step, InterSymbol conS, TextStream? S, InterBookmark IBM)
    {
        Produce.Guard(I.Module, ConstantInstruction.New(IBM, conS,
            LargeScale.TextLiteralType(I), InterValuePairs.FromText(IBM, S),
            (uint)InterBookmark.Baseline(IBM) + 1, null));
    }

    // ------------------------------------------------------------------------
    // Functions

    public static void BeginFunction(SynopticState S, InterTree I, InterName iname)
    {
        S.SynopticFnPackage = Produce.FunctionBody(I, out S.SynopticFnPs, iname);
    }

    public static void EndFunction(SynopticState S, InterTree I, PipelineStep step, InterName iname)
    {
        Produce.EndFunctionBody(I);
        Packaging.Exit(I, S.SynopticFnPs);
    }

    public static InterSymbol Local(SynopticState S, InterTree I, string name, TextStream? comment = null) =>
        Produce.Local(I, S.Module.Building.KValue, Str.Literal(name), comment);

    // ------------------------------------------------------------------------
    // Arrays

    public static void BeginArray(SynopticState S, InterTree I, PipelineStep step, InterName iname) =>
        BeginArrayInner(S, I, step, iname, ConstantInstruction.ConstListFormatWords);

    public static void BeginBoundedArray(SynopticState S, InterTree I, PipelineStep step, InterName iname) =>
        BeginArrayInner(S, I, step, iname, ConstantInstruction.ConstListFormatBWords);

    public static void BeginByteArray(SynopticState S, InterTree I, PipelineStep step, InterName iname) =>
        BeginArrayInner(S, I, step, iname, ConstantInstruction.ConstListFormatBytes);

    public static void BeginArrayInner(SynopticState S, InterTree I, PipelineStep step, InterName iname, uint format)
    {
        S.SynopticArrayPs = Packaging.EnterHomeOf(iname);
        var conS = InterNames.ToSymbol(iname);
        var TID = InterTypes.ToTid(InterBookmark.Scope(Packaging.At(I)!),
            InterTypes.FromConstructorCode(InterTypes.ListItconc));
        S.SynopticArrayNode = Inode.NewWith3DataFields(Packaging.At(I)!, InterInstruction.ConstantIst,
            InterSymbolsTable.IdAtBookmark(Packaging.At(I)!, conS),
            TID, format, null,
            (uint)InterBookmark.Baseline(Packaging.At(I)!) + 1);
    }

    public static void EndArray(SynopticState S, InterTree I)
    {
        var E = VerifyingInter.Instruction(InterBookmark.Package(Packaging.At(I)), S.SynopticArrayNode!);
        if (E is not null)
        {
            InterErrors.Issue(I.Module, E);
            InternalErrorException.Raise("synoptic array failed verification", "inter/pipeline-module/Chapter 5/Synoptic Utilities.w", 118);
        }
        NodePlacement.MoveToMovingBookmark(S.SynopticArrayNode, Packaging.At(I));
        Packaging.Exit(I, S.SynopticArrayPs);
    }

    public static void NumericEntry(SynopticState S, uint N)
    {
        var node = S.SynopticArrayNode!;
        Inode.ExtendInstructionBy(node, 2);
        InterValuePairs.Set(node, (int)node.W.Extent - 2, InterValuePairs.Number(N));
    }

    public static void SymbolEntry(SynopticState S, InterSymbol? symbol)
    {
        var node = S.SynopticArrayNode!;
        Inode.ExtendInstructionBy(node, 2);
        var pack = InterPackage.Container(node);
        var localS = InterSymbolsTable.CreateWithUniqueName(InterPackage.Scope(pack), InterSymbol.Identifier(symbol));
        Wiring.WireTo(localS, symbol);
        InterValuePairs.Set(node, (int)node.W.Extent - 2, InterValuePairs.SymbolicIn(pack, localS));
    }

    public static void TextualEntry(SynopticState S, TextStream? text)
    {
        var node = S.SynopticArrayNode!;
        var I = Inode.Tree(node)!;
        Inode.ExtendInstructionBy(node, 2);
        InterValuePairs.Set(node, (int)node.W.Extent - 2, InterValuePairs.FromText(Packaging.At(I)!, text));
    }
}
