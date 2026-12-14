// Ported from Inform 7, syntax module: Chapter 2/Tree Verification.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Syntax;

/// <summary>
/// Checks that syntax trees are well formed (upstream's <c>VerifyTree::</c>): purely
/// defensive, since a malformed tree always means a bug in Inform.
/// </summary>
public static class VerifyTree
{
    /// <summary>Checks that the tree contains no loops and only enumerated node types.</summary>
    public static void VerifyIntegrity(ParseNodeTree t)
    {
        var m = t.Module;
        m.TreeStatsSize = 0;
        m.TreeStatsDepth = 0;
        m.TreeStatsWidth = 1;
        VerifyIntegrityBelow(m, t.RootNode);
    }

    public static void VerifyIntegrityBelow(SyntaxModule m, ParseNode? p)
    {
        if (p is null) InternalErrorException.Raise("verified null parse node");
        VerifyIntegrityR(m, p!.Down, p, "down", 0, SyntaxTree.NewTraverseToken(m));
    }

    private static void VerifyIntegrityR(SyntaxModule m, ParseNode? p, ParseNode from, string way, int depth,
        int traverseToken)
    {
        var f = m.Foundation;
        for (var width = 0; p is not null; p = p.Next, width++)
        {
            if (p.LastSeenOnTraverse == traverseToken)
            {
                f.Log("Cycle found in parse tree, found %s from:\n$P", way, from);
                f.Errors.InternalHandler = null;
                InternalErrorException.Raise("Cycle found in parse tree", "services/syntax-module/Chapter 2/Tree Verification.w", 38);
            }
            p.LastSeenOnTraverse = traverseToken;
            var t = Node.GetType(p);
            if (NodeType.IsEnumerated(m, t)) m.TreeStatsSize++;
            else
            {
                f.Log("Invalid node type (%08x) found %s from:\n$P", (int)t, way, from);
                f.Errors.InternalHandler = null;
                InternalErrorException.Raise("Link broken in parse tree", "services/syntax-module/Chapter 2/Tree Verification.w", 46);
            }
            if (p.NextAlternative is not null)
                VerifyIntegrityR(m, p.NextAlternative, p, "alt", depth, traverseToken);
            if (p.Down is not null)
                VerifyIntegrityR(m, p.Down, p, "down", depth + 1, traverseToken);
            if (width > m.TreeStatsWidth) m.TreeStatsWidth = width;
        }
        if (depth > m.TreeStatsDepth) m.TreeStatsDepth = depth;
    }

    /// <summary>Checks that nodes have acceptable parentage, annotations and numbers of children.</summary>
    public static void VerifyStructure(ParseNodeTree t)
    {
        if (t.RootNode is null)
        {
            t.Module.Foundation.Errors.InternalHandler = null;
            InternalErrorException.Raise("Root of parse tree NULL", "services/syntax-module/Chapter 2/Tree Verification.w", 78);
        }
        VerifyStructureFrom(t.Module, t.RootNode);
    }

    public static void VerifyStructureFrom(SyntaxModule m, ParseNode? p)
    {
        VerifyIntegrityBelow(m, p);
        var errorsFound = VerifyStructureR(m, p!, null, 0);
        if (errorsFound > 0)
        {
            m.Foundation.Log("[Verification failed: %d node errors]\n", errorsFound);
            m.Foundation.Errors.InternalHandler = null;
            InternalErrorException.Raise("Parse tree broken", "services/syntax-module/Chapter 2/Tree Verification.w", 89);
        }
    }

    private static int VerifyStructureR(SyntaxModule m, ParseNode p, ParseNode? parent, int ec)
    {
        var f = m.Foundation;
        var t = Node.GetType(p);
        var metadata = NodeType.GetMetadata(m, t);
        if (metadata is null) InternalErrorException.Raise("broken tree should have been reported", "services/syntax-module/Chapter 2/Tree Verification.w", 102);

        // Rule (1): no INVALID nodes.
        if (t == NodeType.InvalidNt)
        {
            f.Log("N%d is $N, which is not allowed except temporarily\n", p.AllocationId, t);
            ec = LogFailure(m, p, parent, ec);
        }

        // Rule (2): all annotations must be legal for the given node type.
        for (var pna = p.Annotations; pna is not null; pna = pna.NextAnnotation)
            if (!Annotations.IsAllowed(m, t, pna.AnnotationId))
            {
                f.Log("N%d is $N, which is not allowed to have annotation %d\n", p.AllocationId, t, pna.AnnotationId, p);
                f.Log("Node %08x, ann %d\n", t, pna.AnnotationId);
                ec = LogFailure(m, p, parent, ec);
            }

        // Rule (3): can this combination of parent and child exist?
        if (parent is not null)
        {
            var tParent = Node.GetType(parent);
            if (!NodeType.ParentageAllowed(m, tParent, t))
            {
                f.Log("N%d is $N: should not be a child of $N\n", p.AllocationId, t, tParent);
                ec = LogFailure(m, p, parent, ec);
            }
        }

        var childrenCount = 0;
        for (var q = p.Down; q is not null; q = q.Next, childrenCount++)
            ec += VerifyStructureR(m, q, p, ec);

        // Rule (4): the number of children has to be within the given extrema.
        if (childrenCount < metadata!.MinChildren)
        {
            f.Log("N%d has %d children, but min for $N is %d:\n", p.AllocationId, childrenCount, t, metadata.MinChildren);
            ec = LogFailure(m, p, parent, ec);
        }
        if (childrenCount > metadata.MaxChildren)
        {
            f.Log("N%d has %d children, but max for $N is %d:\n", p.AllocationId, childrenCount, t, metadata.MaxChildren);
            ec = LogFailure(m, p, parent, ec);
        }

        if (p.NextAlternative is not null)
            ec += VerifyStructureR(m, p.NextAlternative, parent, ec);
        return ec;
    }

    private static int LogFailure(SyntaxModule m, ParseNode p, ParseNode? parent, int ec)
    {
        if (Node.Is(parent, NodeType.RootNt)) m.Foundation.Log("Failing subtree:\n$T", p);
        else m.Foundation.Log("Failing subtree:\n$T", parent);
        return ec + 1;
    }
}
