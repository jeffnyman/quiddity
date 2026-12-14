// Ported from inweb, foundation module: Chapter 2/Trees.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>A kind of tree, with a function to vet its root node (upstream's <c>tree_type</c>).</summary>
public sealed class TreeType
{
    public required TextStream Name { get; init; }

    public Func<TreeNode, bool>? VerifyRoot { get; init; }
}

/// <summary>
/// A kind of tree node: what its content must be, and a function to vet its
/// children whenever they change (upstream's <c>tree_node_type</c>).
/// </summary>
public sealed class TreeNodeType
{
    public required TextStream NodeTypeName { get; init; }

    /// <summary>The type the content must have, or null for no restriction (upstream's <c>required_CLASS</c>).</summary>
    public Type? RequiredType { get; init; }

    public Func<TreeNode, bool>? VerifyChildren { get; init; }
}

/// <summary>A tree whose nodes may hold content of different types (upstream's <c>heterogeneous_tree</c>).</summary>
public sealed class HeterogeneousTree
{
    public required TreeType Type { get; init; }

    public TreeNode? Root { get; internal set; }
}

/// <summary>A node of a <see cref="HeterogeneousTree"/>.</summary>
public sealed class TreeNode
{
    public required HeterogeneousTree Owner { get; set; }

    public required TreeNodeType Type { get; init; }

    public required object Content { get; init; }

    public TreeNode? Next { get; internal set; }

    public TreeNode? Parent { get; internal set; }

    public TreeNode? Child { get; internal set; }
}

/// <summary>Operations on heterogeneous trees.</summary>
public static class Trees
{
    public static HeterogeneousTree New(TreeType type) => new() { Type = type };

    public static TreeType NewType(TextStream? name, Func<TreeNode, bool>? verifier) =>
        new() { Name = Str.Duplicate(name), VerifyRoot = verifier };

    public static TreeNodeType NewNodeType(TextStream? name, Type? required, Func<TreeNode, bool>? verifier) =>
        new() { NodeTypeName = Str.Duplicate(name), RequiredType = required, VerifyChildren = verifier };

    /// <summary>A new node, owned by the tree but not yet placed in it.</summary>
    public static TreeNode NewNode(HeterogeneousTree? tree, TreeNodeType type, object? wrapping)
    {
        if (tree is null) InternalErrorException.Raise("no tree", "inweb/foundation-module/Chapter 2/Trees.w", 39);
        if (wrapping is null) InternalErrorException.Raise("no reference given", "inweb/foundation-module/Chapter 2/Trees.w", 41);
        if (type.RequiredType is not null && wrapping!.GetType() != type.RequiredType)
            InternalErrorException.Raise("wrong reference type", "inweb/foundation-module/Chapter 2/Trees.w", 44);
        return new TreeNode { Owner = tree!, Type = type, Content = wrapping! };
    }

    public static TreeNode NewChild(TreeNode of, TreeNodeType type, object? wrapping)
    {
        var n = NewNode(of.Owner, type, wrapping);
        MakeChild(n, of);
        return n;
    }

    public static void MakeRoot(HeterogeneousTree? tree, TreeNode? n)
    {
        if (tree is null) InternalErrorException.Raise("no tree", "inweb/foundation-module/Chapter 2/Trees.w", 111);
        if (n is null) InternalErrorException.Raise("no node", "inweb/foundation-module/Chapter 2/Trees.w", 112);
        n!.Owner = tree!;
        tree!.Root = n;
        n.Parent = null;
        n.Next = null;
        if (tree.Type.VerifyRoot is { } verify && !verify(n))
            InternalErrorException.Raise("disallowed node as root", "inweb/foundation-module/Chapter 2/Trees.w", 119);
    }

    public static void RemoveRoot(HeterogeneousTree? tree)
    {
        if (tree is null) InternalErrorException.Raise("no tree", "inweb/foundation-module/Chapter 2/Trees.w", 123);
        tree!.Root = null;
    }

    /// <summary>Makes <paramref name="n"/> the youngest child of <paramref name="of"/>.</summary>
    public static void MakeChild(TreeNode? n, TreeNode? of)
    {
        if (n is null || of is null) InternalErrorException.Raise("no node", "inweb/foundation-module/Chapter 2/Trees.w", 131);
        if (n == n!.Owner.Root) RemoveRoot(n.Owner);
        n.Owner = of!.Owner;
        n.Parent = of;
        n.Next = null;
        if (of.Child is null)
        {
            of.Child = n;
        }
        else
        {
            for (var s = of.Child; s is not null; s = s.Next)
                if (s.Next is null) { s.Next = n; break; }
        }
        VerifyChildren(of);
    }

    /// <summary>Makes <paramref name="n"/> the eldest child of <paramref name="of"/>.</summary>
    public static void MakeEldestChild(TreeNode? n, TreeNode? of)
    {
        if (n is null || of is null) InternalErrorException.Raise("no node", "inweb/foundation-module/Chapter 2/Trees.w", 148);
        if (n == n!.Owner.Root) RemoveRoot(n.Owner);
        n.Owner = of!.Owner;
        n.Parent = of;
        n.Next = of.Child;
        of.Child = n;
        VerifyChildren(of);
    }

    /// <summary>Makes <paramref name="n"/> the next sibling of <paramref name="of"/>.</summary>
    public static void MakeSibling(TreeNode? n, TreeNode? of)
    {
        if (n is null || of is null) InternalErrorException.Raise("no node", "inweb/foundation-module/Chapter 2/Trees.w", 159);
        if (n == n!.Owner.Root) RemoveRoot(n.Owner);
        if (of == of!.Owner.Root) InternalErrorException.Raise("nodes cannot be siblings of the root", "inweb/foundation-module/Chapter 2/Trees.w", 163);
        n.Owner = of.Owner;
        n.Parent = of.Parent;
        n.Next = of.Next;
        of.Next = n;
        if (of.Parent is not null) VerifyChildren(of.Parent);
    }

    /// <summary>Removes a node from its tree; it still belongs to that tree.</summary>
    public static void Remove(TreeNode? n)
    {
        if (n is null) InternalErrorException.Raise("no node", "inweb/foundation-module/Chapter 2/Trees.w", 176);
        if (n == n!.Owner.Root) { RemoveRoot(n.Owner); return; }
        var p = n.Parent!;
        if (p.Child == n)
        {
            p.Child = n.Next;
        }
        else
        {
            for (var s = p.Child; s is not null; s = s.Next)
                if (s.Next == n) s.Next = n.Next;
        }
        n.Parent = null;
        n.Next = null;
        VerifyChildren(p);
    }

    public static bool VerifyChildren(TreeNode? n)
    {
        if (n is null) InternalErrorException.Raise("no node", "inweb/foundation-module/Chapter 2/Trees.w", 191);
        return n!.Type.VerifyChildren is not { } verify || verify(n);
    }

    /// <summary>Visits the whole tree, depth first; a visitor returning false prunes the visit below that node.</summary>
    public static void TraverseTree<TState>(HeterogeneousTree? tree, Func<TreeNode, TState, int, bool> visitor, TState state)
    {
        if (tree is null) InternalErrorException.Raise("no tree", "inweb/foundation-module/Chapter 2/Trees.w", 208);
        TraverseFrom(tree!.Root, visitor, state, 0);
    }

    /// <summary>Visits a node and everything below it, but not its siblings.</summary>
    public static void TraverseFrom<TState>(TreeNode? n, Func<TreeNode, TState, int, bool> visitor, TState state, int level)
    {
        if (n is not null && visitor(n, state, level))
            Traverse(n.Child, visitor, state, level + 1);
    }

    /// <summary>Visits a node, its younger siblings, and everything below them.</summary>
    public static void Traverse<TState>(TreeNode? n, Func<TreeNode, TState, int, bool> visitor, TState state, int level)
    {
        for (var m = n; m is not null; m = m.Next)
            if (visitor(m, state, level))
                Traverse(m.Child, visitor, state, level + 1);
    }

    /// <summary>Removes every node for which the visitor returns true, along with what lies below it.</summary>
    public static void PruneTree<TState>(HeterogeneousTree? tree, Func<TreeNode, TState, bool> visitor, TState state)
    {
        if (tree is null) InternalErrorException.Raise("no tree", "inweb/foundation-module/Chapter 2/Trees.w", 231);
        PruneFrom(tree!.Root, visitor, state);
    }

    public static void PruneFrom<TState>(TreeNode? n, Func<TreeNode, TState, bool> visitor, TState state)
    {
        if (n is null) return;
        if (visitor(n, state)) Remove(n);
        else Prune(n.Child, visitor, state);
    }

    public static void Prune<TState>(TreeNode? n, Func<TreeNode, TState, bool> visitor, TState state)
    {
        for (TreeNode? m = n, nextM = n?.Next; m is not null; m = nextM, nextM = m?.Next)
        {
            if (visitor(m, state)) Remove(m);
            else Prune(m.Child, visitor, state);
        }
    }
}
