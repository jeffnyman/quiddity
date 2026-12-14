// Ported from Inform 7, inter/bytecode-module: Chapter 2/Inter Nodes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// A node in an Inter tree (upstream's <c>inter_tree_node</c>): its position in the
/// tree, and the instruction it holds, as a frame of words in the warehouse.
/// Nodes are not created through the foundation registry, since their order and
/// allocation IDs are never observed.
/// </summary>
public sealed class InterTreeNode
{
    public InterTree Tree { get; internal set; } = null!;
    public InterPackage? Package { get; internal set; }
    public InterTreeNode? ParentItn { get; internal set; }
    public InterTreeNode? FirstChildItn { get; internal set; }
    public InterTreeNode? LastChildItn { get; internal set; }
    public InterTreeNode? PreviousItn { get; internal set; }
    public InterTreeNode? NextItn { get; internal set; }

    /// <summary>The frame holding the instruction: <c>W.Instruction[i]</c> is upstream's <c>W.instruction[i]</c>.</summary>
    public WarehouseFloorSpace W;

    internal InterTreeNode() { }
}

/// <summary>Upstream's <c>Inode::</c> functions on tree nodes.</summary>
public static class Inode
{
    /// <summary>Upstream's <c>ID_IFLD</c>: the word holding the construct ID.</summary>
    public const int IdIfld = 0;

    /// <summary>Upstream's <c>LEVEL_IFLD</c>: the word holding the depth in the tree.</summary>
    public const int LevelIfld = 1;

    /// <summary>Upstream's <c>DATA_IFLD</c>: the first word of construct-specific data.</summary>
    public const int DataIfld = 2;

    /// <summary>Upstream's <c>PREFRAME_SIZE</c>, <c>PREFRAME_SKIP_AMOUNT</c> and <c>PREFRAME_ORIGIN_AND_VFLAG</c>.</summary>
    public const int PreframeSize = 2;
    public const int PreframeSkipAmount = 0;
    public const int PreframeOriginAndVflag = 1;

    public static InterTreeNode NewNode(InterWarehouse? warehouse, InterTree? I, int n, InterErrorLocation? eloc, InterPackage? owner)
    {
        if (warehouse is null) InternalErrorException.Raise("no warehouse", "inter/bytecode-module/Chapter 2/Inter Nodes.w", 55);
        if (I is null) InternalErrorException.Raise("no tree supplied", "inter/bytecode-module/Chapter 2/Inter Nodes.w", 56);
        var W = InterWarehouse.MakeFloorSpace(warehouse!, n);
        var itn = new InterTreeNode { Tree = I!, Package = owner, W = W };
        if (eloc is not null) AttachErrorLocation(itn, eloc);
        return itn;
    }

    public static InterTreeNode NewRootNode(InterWarehouse warehouse, InterTree I)
    {
        var P = NewNode(warehouse, I, 2, null, null);
        P.W.Instruction[IdIfld] = InterInstruction.NopIst;
        P.W.Instruction[LevelIfld] = 0;
        return P;
    }

    /// <summary>
    /// Upstream's <c>Inode::new_with_N_data_fields</c> for N from 0 to 8: a new node
    /// for an instruction of construct <paramref name="S"/> at the given level, with
    /// the given data words.
    /// </summary>
    public static InterTreeNode NewWithDataFields(InterBookmark IBM, uint S, ReadOnlySpan<uint> data, InterErrorLocation? eloc, uint level)
    {
        var I = InterBookmark.Tree(IBM)!;
        var P = NewNode(InterTree.Warehouse(I), I, 2 + data.Length, eloc, InterBookmark.Package(IBM));
        P.W.Instruction[IdIfld] = S;
        P.W.Instruction[LevelIfld] = level;
        for (var i = 0; i < data.Length; i++) P.W.Instruction[DataIfld + i] = data[i];
        return P;
    }

    public static InterTreeNode NewWith0DataFields(InterBookmark IBM, uint S, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [], eloc, level);

    public static InterTreeNode NewWith1DataField(InterBookmark IBM, uint S, uint V, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V], eloc, level);

    public static InterTreeNode NewWith2DataFields(InterBookmark IBM, uint S, uint V1, uint V2, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V1, V2], eloc, level);

    public static InterTreeNode NewWith3DataFields(InterBookmark IBM, uint S, uint V1, uint V2, uint V3, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V1, V2, V3], eloc, level);

    public static InterTreeNode NewWith4DataFields(InterBookmark IBM, uint S, uint V1, uint V2, uint V3, uint V4, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V1, V2, V3, V4], eloc, level);

    public static InterTreeNode NewWith5DataFields(InterBookmark IBM, uint S, uint V1, uint V2, uint V3, uint V4, uint V5, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V1, V2, V3, V4, V5], eloc, level);

    public static InterTreeNode NewWith6DataFields(InterBookmark IBM, uint S, uint V1, uint V2, uint V3, uint V4, uint V5, uint V6, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V1, V2, V3, V4, V5, V6], eloc, level);

    public static InterTreeNode NewWith7DataFields(InterBookmark IBM, uint S, uint V1, uint V2, uint V3, uint V4, uint V5, uint V6, uint V7, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V1, V2, V3, V4, V5, V6, V7], eloc, level);

    public static InterTreeNode NewWith8DataFields(InterBookmark IBM, uint S, uint V1, uint V2, uint V3, uint V4, uint V5, uint V6, uint V7, uint V8, InterErrorLocation? eloc, uint level) =>
        NewWithDataFields(IBM, S, [V1, V2, V3, V4, V5, V6, V7, V8], eloc, level);

    public static InterPackage? GetPackage(InterTreeNode? F) => F?.Package;

    public static InterTree? Tree(InterTreeNode? F) => F?.Tree;

    public static InterSymbolsTable? Globals(InterTreeNode? F) => F is null ? null : InterTree.GlobalScope(F.Tree);

    public static InterWarehouse? Warehouse(InterTreeNode? F) => F?.W.InRoom.OwningWarehouse;

    public static InterErrorLocation? GetErrorLocation(InterTreeNode? F)
    {
        if (F is null) return null;
        var L = GetPreframe(F, PreframeOriginAndVflag) & 0x7fffffff;
        return InterTree.OriginWordToEloc(Tree(F), L);
    }

    public static void AttachErrorLocation(InterTreeNode F, InterErrorLocation? eloc)
    {
        var val = InterTree.ElocToOriginWord(F.Tree, eloc);
        if ((GetPreframe(F, PreframeOriginAndVflag) & 0x80000000) != 0) val |= 0x80000000;
        SetPreframe(F, PreframeOriginAndVflag, val);
    }

    public static bool GetVflag(InterTreeNode F) => (GetPreframe(F, PreframeOriginAndVflag) & 0x80000000) != 0;

    public static void SetVflag(InterTreeNode F) =>
        SetPreframe(F, PreframeOriginAndVflag, GetPreframe(F, PreframeOriginAndVflag) | 0x80000000);

    public static uint GetPreframe(InterTreeNode? F, int at) =>
        F is null ? 0 : F.W.InRoom.Bytecode[F.W.Index + at];

    public static void SetPreframe(InterTreeNode? F, int at, uint V)
    {
        if (F is not null) F.W.InRoom.Bytecode[F.W.Index + at] = V;
    }

    public static void ExtendInstructionBy(InterTreeNode F, uint by)
    {
        if (by > 0) F.W = InterWarehouse.EnlargeFloorSpace(F.W, by);
    }

    public static bool Is(InterTreeNode? P, uint constructId) =>
        P is not null && P.W.Instruction[IdIfld] == constructId;

    public static bool Isnt(InterTreeNode? P, uint constructId) =>
        P is null || P.W.Instruction[IdIfld] != constructId;

    public static uint GetConstructId(InterTreeNode? P) => P is null ? 0 : P.W.Instruction[IdIfld];

    public static int GetLevel(InterTreeNode? P) => P is null ? 0 : unchecked((int)P.W.Instruction[LevelIfld]);

    public static void SetLevel(InterTreeNode? P, int L)
    {
        if (P is null) InternalErrorException.Raise("no node", "inter/bytecode-module/Chapter 2/Inter Nodes.w", 389);
        P!.W.Instruction[LevelIfld] = unchecked((uint)L);
    }

    public static InterSymbolsTable? IdToSymbolsTable(InterTreeNode F, uint ID) =>
        InterWarehouse.GetSymbolsTable(Warehouse(F)!, ID);

    public static TextStream? IdToText(InterTreeNode F, uint ID) =>
        InterWarehouse.GetText(Warehouse(F)!, ID);

    public static InterPackage? IdToPackage(InterTreeNode F, uint ID) =>
        ID == 0 ? null : InterWarehouse.GetPackage(Warehouse(F)!, ID);

    public static InterNodeList? IdToFrameList(InterTreeNode F, uint N) =>
        InterWarehouse.GetNodeList(Warehouse(F)!, N);

    public static InterErrorMessage Error(InterTreeNode? F, TextStream? err, TextStream? quote)
    {
        var eloc = GetErrorLocation(F);
        return new InterErrorMessage
        {
            ErrorAt = eloc is not null ? eloc.Clone() : InterErrors.FileLocation(null, null),
            ErrorBody = err,
            ErrorQuote = quote,
        };
    }

    public static InterErrorMessage Error(InterTreeNode? F, string err, TextStream? quote) => Error(F, Str.Literal(err), quote);
}
