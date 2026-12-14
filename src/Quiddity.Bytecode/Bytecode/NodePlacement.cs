// Ported from Inform 7, inter/bytecode-module: Chapter 2/Node Placement.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>Moving nodes around an Inter tree (upstream's <c>NodePlacement::</c>).</summary>
public static class NodePlacement
{
    public const int BeforeNodeplacement = 0;
    public const int AfterNodeplacement = 1;
    public const int ImmediatelyAfterNodeplacement = 2;
    public const int AsFirstChildOfNodeplacement = 3;
    public const int AsLastChildOfNodeplacement = 4;

    public static void Remove(InterTreeNode C) => Extract(C);

    private static void Extract(InterTreeNode C)
    {
        var OP = InterTree.Parent(C);
        if (OP is not null)
        {
            if (InterTree.FirstChild(OP) == C) SetFirstChildUnsafe(OP, InterTree.Next(C));
            if (InterTree.LastChild(OP) == C) SetLastChildUnsafe(OP, InterTree.Previous(C));
        }
        var OB = InterTree.Previous(C);
        var OD = InterTree.Next(C);
        if (OB is not null) SetNextUnsafe(OB, OD);
        if (OD is not null) SetPreviousUnsafe(OD, OB);
        SetParentUnsafe(C, null);
        SetPreviousUnsafe(C, null);
        SetNextUnsafe(C, null);
    }

    public static void MoveTo(InterTreeNode C, InterBookmark IBM)
    {
        Extract(C);
        switch (IBM.PlacementWrtR)
        {
            case AsFirstChildOfNodeplacement:
                {
                    SetParentUnsafe(C, IBM.R);
                    var D = InterTree.FirstChild(IBM.R);
                    if (D is null)
                    {
                        SetLastChildUnsafe(IBM.R, C);
                        SetNextUnsafe(C, null);
                    }
                    else
                    {
                        SetPreviousUnsafe(D, C);
                        SetNextUnsafe(C, D);
                    }
                    SetFirstChildUnsafe(IBM.R, C);
                    break;
                }
            case AsLastChildOfNodeplacement:
                {
                    SetParentUnsafe(C, IBM.R);
                    var B = InterTree.LastChild(IBM.R);
                    if (B is null)
                    {
                        SetFirstChildUnsafe(IBM.R, C);
                        SetPreviousUnsafe(C, null);
                    }
                    else
                    {
                        SetNextUnsafe(B, C);
                        SetPreviousUnsafe(C, B);
                    }
                    SetLastChildUnsafe(IBM.R, C);
                    break;
                }
            case AfterNodeplacement:
            case ImmediatelyAfterNodeplacement:
                {
                    var P = InterTree.Parent(IBM.R);
                    if (P is null) InternalErrorException.Raise("can't move C before R when R is nowhere", "inter/bytecode-module/Chapter 2/Node Placement.w", 92);
                    SetParentUnsafe(C, P);
                    if (InterTree.LastChild(P) == IBM.R)
                        SetLastChildUnsafe(P, C);
                    else
                    {
                        var D = InterTree.Next(IBM.R);
                        if (D is null) InternalErrorException.Raise("inter tree broken", "inter/bytecode-module/Chapter 2/Node Placement.w", 98);
                        SetNextUnsafe(C, D);
                        SetPreviousUnsafe(D, C);
                    }
                    SetNextUnsafe(IBM.R, C);
                    SetPreviousUnsafe(C, IBM.R);
                    break;
                }
            case BeforeNodeplacement:
                {
                    var P = InterTree.Parent(IBM.R);
                    if (P is null) InternalErrorException.Raise("can't move C before R when R is nowhere", "inter/bytecode-module/Chapter 2/Node Placement.w", 107);
                    SetParentUnsafe(C, P);
                    if (InterTree.FirstChild(P) == IBM.R)
                        SetFirstChildUnsafe(P, C);
                    else
                    {
                        var B = InterTree.Previous(IBM.R);
                        if (B is null) InternalErrorException.Raise("inter tree broken", "inter/bytecode-module/Chapter 2/Node Placement.w", 113);
                        SetPreviousUnsafe(C, B);
                        SetNextUnsafe(B, C);
                    }
                    SetNextUnsafe(C, IBM.R);
                    SetPreviousUnsafe(IBM.R, C);
                    break;
                }
            default:
                InternalErrorException.Raise("unimplemented", "inter/bytecode-module/Chapter 2/Node Placement.w", 42);
                break;
        }
    }

    public static void SetPreviousUnsafe(InterTreeNode? C, InterTreeNode? V)
    {
        if (C is not null) C.PreviousItn = V;
    }

    public static void SetNextUnsafe(InterTreeNode? C, InterTreeNode? V)
    {
        if (C is not null) C.NextItn = V;
    }

    public static void SetFirstChildUnsafe(InterTreeNode? C, InterTreeNode? V)
    {
        if (C is not null) C.FirstChildItn = V;
    }

    public static void SetLastChildUnsafe(InterTreeNode? C, InterTreeNode? V)
    {
        if (C is not null) C.LastChildItn = V;
    }

    public static void SetParentUnsafe(InterTreeNode? C, InterTreeNode? V)
    {
        if (C is not null) C.ParentItn = V;
    }

    public static void MoveToMovingBookmark(InterTreeNode? C, InterBookmark? IBM)
    {
        if (C is null) InternalErrorException.Raise("no node to insert", "inter/bytecode-module/Chapter 2/Node Placement.w", 216);
        if (IBM is null) InternalErrorException.Raise("nowhere to insert", "inter/bytecode-module/Chapter 2/Node Placement.w", 217);
        MoveTo(C!, ToPosition(C!, InterBookmark.Snapshot(IBM!)));
        if (IBM!.PlacementWrtR != BeforeNodeplacement)
        {
            IBM.R = C!;
            IBM.PlacementWrtR = AfterNodeplacement;
        }
    }

    public static InterBookmark ToPosition(InterTreeNode C, InterBookmark IBM)
    {
        if (InterTree.Parent(IBM.R) is null)
            return InterBookmark.AtEndOfRoot(InterBookmark.Tree(IBM)!);

        if (IBM.PlacementWrtR == AfterNodeplacement || IBM.PlacementWrtR == ImmediatelyAfterNodeplacement)
        {
            var R = IBM.R;
            var cLevel = unchecked((uint)Inode.GetLevel(C));
            var rLevel = unchecked((uint)Inode.GetLevel(R));
            while (cLevel < rLevel)
            {
                R = InterTree.Parent(R)!;
                rLevel--;
                if (R is null) InternalErrorException.Raise("bubbled up out of tree", "inter/bytecode-module/Chapter 2/Node Placement.w", 243);
            }
            if (cLevel == rLevel) return InterBookmark.AfterThisNode(R);
            if (cLevel == rLevel + 1)
            {
                if (IBM.PlacementWrtR == ImmediatelyAfterNodeplacement) return InterBookmark.FirstChildOf(R);
                return InterBookmark.LastChildOf(R);
            }
            var f = C.Tree.Module.Foundation;
            f.WriteTo(f.StdErr, "C level: %d, R level: %d\n", cLevel, rLevel);
            InterErrors.Backtrace(f.StdErr, R!);
            InternalErrorException.Raise("bubbled down off of tree", "inter/bytecode-module/Chapter 2/Node Placement.w", 255);
        }
        return IBM;
    }

    public static void SetLevels(InterTreeNode P, int L)
    {
        Inode.SetLevel(P, L);
        foreach (var C in InterTree.Children(P)) SetLevels(C, L + 1);
    }
}
