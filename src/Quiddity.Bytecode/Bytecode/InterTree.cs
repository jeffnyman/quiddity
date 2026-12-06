// Ported from Inform 7, inter/bytecode-module: Chapter 2/Inter Trees.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>A visitor function for tree traversals (upstream's <c>void (*visitor)(inter_tree *, inter_tree_node *, void *)</c>).</summary>
public delegate void InterVisitor(InterTree tree, InterTreeNode node, object? state);

/// <summary>
/// A tree of Inter code (upstream's <c>inter_tree</c>), together with upstream's
/// <c>InterTree::</c> functions. Trees are created through the foundation registry
/// because their allocation IDs appear in debugging output.
/// </summary>
public sealed class InterTree : Allocated
{
    /// <summary>Upstream's <c>CREATED_ITHBIT</c>.</summary>
    public const int CreatedIthbit = 0;

    /// <summary>Upstream's <c>INTER_ERROR_ORIGIN_OFFSET</c>.</summary>
    public const uint InterErrorOriginOffset = 0x10000000;

    public InterTree() { }

    public BytecodeModule Module { get; private set; } = null!;
    public InterTreeNode RootNode { get; internal set; } = null!;
    public InterPackage RootPackage { get; internal set; } = null!;
    public InterWarehouse Housed { get; internal set; } = null!;
    public uint HistoryBits { get; set; }

    /// <summary>Upstream's <c>site</c>: the data which the building module keeps for this tree.</summary>
    public BuildingSite Site { get; } = new();

    public Filename? BlameErrorsOnThisFile { get; set; }
    public bool CrossReferencingSuspended { get; set; }

    public static InterTree New(BytecodeModule m)
    {
        var I = m.Foundation.Memory.Create<InterTree>();
        I.Module = m;
        I.Housed = InterWarehouse.New(m);
        var n = InterWarehouse.CreateSymbolsTable(I.Housed);
        var globals = InterWarehouse.GetSymbolsTable(I.Housed, n)!;
        var rootPackageId = InterWarehouse.CreatePackage(I.Housed, I);
        I.RootPackage = InterWarehouse.GetPackage(I.Housed, rootPackageId)!;
        I.RootNode = Inode.NewRootNode(I.Housed, I);
        I.RootPackage.PackageHead = I.RootNode;
        InterPackage.MarkAsARootPackage(I.RootPackage);
        InterPackage.SetScope(I.RootPackage, globals);
        I.RootNode.Package = I.RootPackage;
        InterWarehouse.SetSymbolsTableOwner(I.Housed, n, I.RootPackage);
        I.HistoryBits = 0;
        I.BlameErrorsOnThisFile = null;
        I.CrossReferencingSuspended = false;
        SetHistory(I, CreatedIthbit);
        BuildingModule.ClearData(I);
        return I;
    }

    public static InterPackage? RootPackageOf(InterTree? I) => I?.RootPackage;

    public static InterSymbolsTable? GlobalScope(InterTree I) => InterPackage.Scope(I.RootPackage);

    public static InterWarehouse Warehouse(InterTree I) => I.Housed;

    // ------------------------------------------------------------------------
    // Navigation

    public static InterTreeNode? Previous(InterTreeNode? F) => F?.PreviousItn;

    public static InterTreeNode? Next(InterTreeNode? F) => F?.NextItn;

    public static InterTreeNode? FirstChild(InterTreeNode? F) => F?.FirstChildItn;

    public static InterTreeNode? SecondChild(InterTreeNode? P) => NthChild(P, 2);

    public static InterTreeNode? ThirdChild(InterTreeNode? P) => NthChild(P, 3);

    public static InterTreeNode? FourthChild(InterTreeNode? P) => NthChild(P, 4);

    public static InterTreeNode? FifthChild(InterTreeNode? P) => NthChild(P, 5);

    public static InterTreeNode? SixthChild(InterTreeNode? P) => NthChild(P, 6);

    public static InterTreeNode? SeventhChild(InterTreeNode? P) => NthChild(P, 7);

    private static InterTreeNode? NthChild(InterTreeNode? P, int n)
    {
        if (P is null) return null;
        P = P.FirstChildItn;
        for (var i = 1; i < n; i++)
        {
            if (P is null) return null;
            P = P.NextItn;
        }
        return P;
    }

    public static InterTreeNode? LastChild(InterTreeNode? F) => F?.LastChildItn;

    public static InterTreeNode? Parent(InterTreeNode? F) => F?.ParentItn;

    /// <summary>
    /// Upstream's <c>LOOP_THROUGH_INTER_CHILDREN(F, P)</c>: the children of
    /// <paramref name="P"/> in order. As in upstream, each next child is found only
    /// after the body has run for the previous one.
    /// </summary>
    public static ChildNodes Children(InterTreeNode? P) => new(P, false);

    /// <summary>
    /// Upstream's <c>PROTECTED_LOOP_THROUGH_INTER_CHILDREN(F, P)</c>: as
    /// <see cref="Children"/>, but each next child is found before the body runs, so
    /// that the body may move or remove the current one.
    /// </summary>
    public static ChildNodes ChildrenProtected(InterTreeNode? P) => new(P, true);

    /// <summary>
    /// The children of a node, for <see cref="Children"/> and <see cref="ChildrenProtected"/>:
    /// an enumerable which a <c>foreach</c> walks without allocating, since the tree's
    /// traversals walk every node's children. Each child, and in a protected walk the one
    /// after it, is found when the walk reaches it, as upstream's loops find them.
    /// </summary>
    public readonly struct ChildNodes(InterTreeNode? parent, bool isProtected) : IEnumerable<InterTreeNode>
    {
        public Enumerator GetEnumerator() => new(parent, isProtected);

        IEnumerator<InterTreeNode> IEnumerable<InterTreeNode>.GetEnumerator() => GetEnumerator();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        public struct Enumerator(InterTreeNode? parent, bool isProtected) : IEnumerator<InterTreeNode>
        {
            private bool started;
            private InterTreeNode? current;
            private InterTreeNode? following;

            public readonly InterTreeNode Current => current!;

            readonly object System.Collections.IEnumerator.Current => Current;

            public bool MoveNext()
            {
                if (!started)
                {
                    started = true;
                    current = FirstChild(parent);
                    if (isProtected) following = current is not null ? Next(current) : null;
                }
                else if (isProtected)
                {
                    current = following;
                    following = following is not null ? Next(following) : null;
                }
                else if (current is not null)
                {
                    current = Next(current);
                }
                return current is not null;
            }

            public void Reset() => throw new NotSupportedException();

            public readonly void Dispose()
            {
            }
        }
    }

    // ------------------------------------------------------------------------
    // Traversals

    private static bool PassesFilter(InterTreeNode P, int filter) =>
        filter == 0 ||
        (filter > 0 && Inode.Is(P, (uint)filter)) ||
        (filter < 0 && Inode.Isnt(P, (uint)-filter));

    public static void TraverseRootOnly(InterTree from, InterVisitor visitor, object? state, int filter)
    {
        foreach (var P in ChildrenProtected(from.RootNode))
            if (PassesFilter(P, filter)) visitor(from, P, state);
    }

    public static void Traverse(InterTree from, InterVisitor visitor, object? state, InterPackage? mp, int filter)
    {
        mp ??= LargeScale.MainPackageIfItExists(from);
        if (mp is not null)
        {
            var D = InterPackage.Head(mp)!;
            if (PassesFilter(D, filter)) visitor(from, D, state);
            TraverseR(from, D, visitor, state, filter);
        }
    }

    public static void TraverseR(InterTree from, InterTreeNode P, InterVisitor visitor, object? state, int filter)
    {
        foreach (var C in ChildrenProtected(P))
        {
            if (PassesFilter(C, filter)) visitor(from, C, state);
            TraverseR(from, C, visitor, state, filter);
        }
    }

    /// <summary>
    /// Upstream's <c>LOOP_THROUGH_SUBPACKAGES(entry, pack, ptype)</c>: the packages
    /// immediately inside <paramref name="pack"/> whose type is the package type named
    /// <paramref name="ptype"/>.
    /// </summary>
    public static IEnumerable<InterPackage> Subpackages(InterPackage? pack, TextStream? ptype)
    {
        var wanted = pack is not null ? LargeScale.PackageType(pack.PackageHead.Tree, ptype) : null;
        if (pack is null) yield break;
        foreach (var C in Children(InterPackage.Head(pack)))
        {
            if (Inode.Is(C, InterInstruction.PackageIst))
            {
                var entry = PackageInstruction.AtThisHead(C);
                if (entry is not null && InterPackage.Type(entry) == wanted) yield return entry;
            }
        }
    }

    public static int NoSubpackages(InterPackage? pack, TextStream? ptype)
    {
        var N = 0;
        if (pack is not null)
            foreach (var _ in Subpackages(pack, ptype)) N++;
        return N;
    }

    // ------------------------------------------------------------------------
    // History

    public static void SetHistory(InterTree I, int bit) => I.HistoryBits |= 1u << bit;

    public static bool TestHistory(InterTree I, int bit) => (I.HistoryBits & (1u << bit)) != 0;

    // ------------------------------------------------------------------------
    // Origins of nodes, for error messages

    public static uint ElocToOriginWord(InterTree tree, InterErrorLocation? eloc)
    {
        if (eloc is not null)
        {
            if (eloc.ErrorInterb is not null)
            {
                tree.BlameErrorsOnThisFile = eloc.ErrorInterb;
                var w = unchecked((uint)(InterErrorOriginOffset + (ulong)eloc.ErrorOffset));
                if ((w & 0x80000000) != 0) w = 0;
                return w;
            }
            if (eloc.ErrorTfp is not null)
            {
                tree.BlameErrorsOnThisFile = eloc.ErrorTfp.TextFileFilename;
                return unchecked((uint)eloc.ErrorTfp.LineCount);
            }
        }
        return 0;
    }

    public static InterErrorLocation? OriginWordToEloc(InterTree? tree, uint C)
    {
        if (tree is not null && tree.BlameErrorsOnThisFile is not null)
        {
            if (C < InterErrorOriginOffset)
            {
                var tfp = TextFiles.Nowhere();
                tfp.TextFileFilename = tree.BlameErrorsOnThisFile;
                tfp.LineCount = (int)C;
                return InterErrors.FileLocation(null, tfp);
            }
            return InterErrors.InterbLocation(tree.BlameErrorsOnThisFile, C - InterErrorOriginOffset);
        }
        return null;
    }
}
