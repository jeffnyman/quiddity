// Ported from Inform 7, inter/bytecode-module: Chapter 2/Bookmarks.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// A position in an Inter tree at which a node can be placed (upstream's
/// <c>inter_bookmark</c>), together with upstream's <c>InterBookmark::</c> functions.
/// </summary>
/// <remarks>
/// Upstream's bookmark is a small struct, passed by pointer when it is to be moved
/// and copied by value otherwise. Here it is a class, so that a bookmark held by
/// some other structure can be moved through a reference to it, as upstream's
/// pointers allow. Where upstream copies a bookmark by value (assigning
/// <c>*IBM</c>, or passing an <c>inter_bookmark</c> rather than a pointer), the port
/// must take a copy with <see cref="Snapshot"/>; every function here which upstream
/// declares as returning an <c>inter_bookmark</c> returns a new object.
/// </remarks>
public sealed class InterBookmark
{
    public InterTreeNode R { get; set; } = null!;

    /// <summary>One of the <c>*Nodeplacement</c> values in <see cref="NodePlacement"/>.</summary>
    public int PlacementWrtR { get; set; }

    public static InterBookmark Snapshot(InterBookmark IBM) => new() { R = IBM.R, PlacementWrtR = IBM.PlacementWrtR };

    public static InterBookmark Shifted(InterBookmark IBM, int newPlacement)
    {
        var newIbm = Snapshot(IBM);
        newIbm.PlacementWrtR = newPlacement;
        return newIbm;
    }

    public static InterBookmark AtStartOfThisRepository(InterTree I) => AfterThisNode(I.RootNode);

    public static InterBookmark AfterThisNode(InterTreeNode? D) => New(D, NodePlacement.AfterNodeplacement);

    public static InterBookmark AtEndOfRoot(InterTree I) => LastChildOf(I.RootNode);

    public static InterBookmark AtEndOfThisPackage(InterPackage? pack)
    {
        if (pack is null) InternalErrorException.Raise("no package supplied", "inter/bytecode-module/Chapter 2/Bookmarks.w", 74);
        return LastChildOf(InterPackage.Head(pack!));
    }

    public static InterBookmark LastChildOf(InterTreeNode? D) => New(D, NodePlacement.AsLastChildOfNodeplacement);

    public static InterBookmark ImmediatelyAfter(InterTreeNode? D) => New(D, NodePlacement.ImmediatelyAfterNodeplacement);

    public static InterBookmark FirstChildOf(InterTreeNode? D) => New(D, NodePlacement.AsFirstChildOfNodeplacement);

    public static InterBookmark New(InterTreeNode? D, int placement)
    {
        if (D is null) InternalErrorException.Raise("no node in bookmark", "inter/bytecode-module/Chapter 2/Bookmarks.w", 91);
        return new InterBookmark { R = D!, PlacementWrtR = placement };
    }

    public static void MoveIntoPackage(InterBookmark? IBM, InterPackage? P)
    {
        if (IBM is null) InternalErrorException.Raise("no bookmark supplied", "inter/bytecode-module/Chapter 2/Bookmarks.w", 103);
        if (P is null) InternalErrorException.Raise("invalid package supplied", "inter/bytecode-module/Chapter 2/Bookmarks.w", 104);
        var D = InterPackage.Head(P) ?? InterPackage.Tree(P)!.RootNode;
        if (InterTree.LastChild(D) is { } last)
        {
            IBM!.R = last;
            IBM.PlacementWrtR = NodePlacement.AfterNodeplacement;
        }
        else
        {
            IBM!.R = D;
            IBM.PlacementWrtR = NodePlacement.AsFirstChildOfNodeplacement;
        }
    }

    public static InterPackage? Package(InterBookmark? IBM)
    {
        if (IBM is null) return null;
        var pack = IBM.R.Package;
        if (IBM.PlacementWrtR == NodePlacement.AsFirstChildOfNodeplacement ||
            IBM.PlacementWrtR == NodePlacement.AsLastChildOfNodeplacement)
        {
            var rDefined = PackageInstruction.AtThisHead(IBM.R);
            if (rDefined is not null) pack = rDefined;
        }
        return pack;
    }

    public static InterTree? Tree(InterBookmark? IBM) => IBM?.R.Tree;

    public static InterWarehouse Warehouse(InterBookmark IBM) => InterTree.Warehouse(Tree(IBM)!);

    public static int Baseline(InterBookmark IBM)
    {
        var pack = Package(IBM);
        return pack is not null ? InterPackage.Baseline(pack) : 0;
    }

    public static InterSymbolsTable? Scope(InterBookmark IBM)
    {
        var pack = Package(IBM);
        if (pack is not null) return InterPackage.Scope(pack);
        return InterTree.GlobalScope(Tree(IBM)!);
    }

    /// <summary>The <c>$5</c> logger.</summary>
    public static void Log(TextStream OUT, InterBookmark? IBM)
    {
        if (IBM is null)
        {
            Writers.WriteLiteral(OUT, "<null-bookmark>");
            return;
        }
        var m = IBM.R.Tree.Module;
        // Upstream writes "<" with LOG, that is, to the debugging log, not to OUT.
        m.Log("<");
        var placement = IBM.PlacementWrtR switch
        {
            NodePlacement.BeforeNodeplacement => "before:",
            NodePlacement.AfterNodeplacement => "after:",
            NodePlacement.ImmediatelyAfterNodeplacement => "immediately-after:",
            NodePlacement.AsFirstChildOfNodeplacement => "first-child:",
            NodePlacement.AsLastChildOfNodeplacement => "last-child:",
            _ => "?:",
        };
        Writers.WriteLiteral(OUT, placement);
        m.Foundation.WriteTo(OUT, "%d", IBM.R.W.Index);
        m.Log("(%d)>", Baseline(IBM));
    }
}
