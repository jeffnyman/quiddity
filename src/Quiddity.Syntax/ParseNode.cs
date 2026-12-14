// Ported from Inform 7, syntax module: Chapter 2/Parse Nodes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Syntax;

/// <summary>
/// A node of a syntax tree, representing one way to understand a piece of text
/// (upstream's <c>parse_node</c>). Nodes are created through the object registry,
/// because upstream's diagnostics print their allocation IDs.
/// </summary>
public sealed class ParseNode : Allocated
{
    internal ParseNode(SyntaxModule module) => Module = module;

    /// <summary>The syntax module the node belongs to.</summary>
    public SyntaxModule Module { get; private set; }

    /// <summary>The text being interpreted by this node.</summary>
    public Wording TextParsed;

    /// <summary>What the node basically represents (upstream's <c>node_type</c>): see <see cref="Syntax.NodeType"/>.</summary>
    public uint NodeTypeId;

    /// <summary>The first of the node's annotations, or null (see <see cref="Syntax.Annotations"/>).</summary>
    public ParseNodeAnnotation? Annotations;

    /// <summary>The first child.</summary>
    public ParseNode? Down;

    /// <summary>The next sibling.</summary>
    public ParseNode? Next;

    /// <summary>The next alternative interpretation.</summary>
    public ParseNode? NextAlternative;

    /// <summary>Scratch storage for choosing between interpretations.</summary>
    public int Score;

    /// <summary>Scratch storage for detecting accidental loops.</summary>
    public int LastSeenOnTraverse;

    /// <summary>Copies every field but the allocation ID, as upstream's <c>COPY</c> does.</summary>
    internal void CopyFields(ParseNode from)
    {
        Module = from.Module;
        TextParsed = from.TextParsed;
        NodeTypeId = from.NodeTypeId;
        Annotations = from.Annotations;
        Down = from.Down;
        Next = from.Next;
        NextAlternative = from.NextAlternative;
        Score = from.Score;
        LastSeenOnTraverse = from.LastSeenOnTraverse;
    }
}

/// <summary>Operations on parse nodes (upstream's <c>Node::</c>).</summary>
public static class Node
{
    public static ParseNode New(SyntaxModule m, uint t)
    {
        var pn = m.Foundation.Memory.Register(new ParseNode(m));
        pn.NodeTypeId = t;
        SetText(pn, Wordings.EmptyWording);
        Syntax.Annotations.Clear(pn);
        pn.Down = null;
        pn.Next = null;
        pn.NextAlternative = null;
        pn.LastSeenOnTraverse = 0;
        SetScore(pn, 0);
        return pn;
    }

    public static ParseNode NewWithWords(SyntaxModule m, uint codeNumber, Wording wd)
    {
        var pn = New(m, codeNumber);
        SetText(pn, wd);
        return pn;
    }

    public static Wording GetText(ParseNode? pn) => pn is null ? Wordings.EmptyWording : pn.TextParsed;

    public static void SetText(ParseNode? pn, Wording wd)
    {
        if (pn is null) InternalErrorException.Raise("tried to set words for null node", "services/syntax-module/Chapter 2/Parse Nodes.w", 56);
        pn!.TextParsed = wd;
    }

    public static uint GetType(ParseNode? pn) => pn is null ? NodeType.InvalidNt : pn.NodeTypeId;

    public static bool Is(ParseNode? pn, uint t) => pn is not null && pn.NodeTypeId == t;

    /// <summary>Changes the type of a node, removing any annotations not valid for the new type.</summary>
    public static void SetType(ParseNode pn, uint nt)
    {
        var m = pn.Module;
        if (m.ImmutableNode is not null)
        {
            var from = pn.NodeTypeId;
            if (m.ImmutableNode(from))
            {
                m.Foundation.Log("$P changed to $N\n", pn, nt);
                InternalErrorException.Raise("immutable type changed", "services/syntax-module/Chapter 2/Parse Nodes.w", 83);
            }
        }
        pn.NodeTypeId = nt;
        Syntax.Annotations.ClearInvalid(pn);
    }

    public static void SetTypeAndClearAnnotations(ParseNode pn, uint nt)
    {
        pn.NodeTypeId = nt;
        Syntax.Annotations.Clear(pn);
    }

    public static int GetScore(ParseNode pn) => pn.Score;

    public static void SetScore(ParseNode pn, int s) => pn.Score = s;

    /// <summary>Strings two nodes together into a list.</summary>
    public static ParseNode? Compose(ParseNode? a, ParseNode? b)
    {
        if (a is null) return b;
        a.Next = b;
        return a;
    }

    /// <summary>Copies a node, duplicating its list of annotations.</summary>
    public static void Copy(ParseNode to, ParseNode from)
    {
        to.CopyFields(from);
        Syntax.Annotations.Copy(to, from);
    }

    public static ParseNode Duplicate(ParseNode p)
    {
        var dup = New(p.Module, NodeType.InvalidNt);
        Copy(dup, p);
        return dup;
    }

    /// <summary>Copies a node, keeping the links out of <paramref name="to"/>.</summary>
    public static void CopyInPlace(ParseNode to, ParseNode from)
    {
        var nextLink = to.Next;
        var altLink = to.NextAlternative;
        var downLink = to.Down;
        Copy(to, from);
        to.Next = nextLink;
        to.NextAlternative = altLink;
        to.Down = downLink;
    }

    /// <summary>Deep-copies a whole subtree.</summary>
    public static void CopySubtree(ParseNode? from, ParseNode? to, int level)
    {
        if (from is null || to is null) InternalErrorException.Raise("Null deep copy", "services/syntax-module/Chapter 2/Parse Nodes.w", 148);
        Copy(to!, from!);
        var m = from!.Module;
        if (from.Down is not null)
        {
            to!.Down = New(m, NodeType.InvalidNt);
            CopySubtree(from.Down, to.Down, level + 1);
        }
        if (level > 0 && from.Next is not null)
        {
            to!.Next = New(m, NodeType.InvalidNt);
            CopySubtree(from.Next, to.Next, level);
        }
        if (level > 0 && from.NextAlternative is not null)
        {
            to!.NextAlternative = New(m, NodeType.InvalidNt);
            CopySubtree(from.NextAlternative, to.NextAlternative, level);
        }
    }

    public static int NoChildren(ParseNode? pn)
    {
        var c = 0;
        for (var p = pn?.Down; p is not null; p = p.Next) c++;
        return c;
    }

    /// <summary>Whether <paramref name="toFind"/> lies at or beneath <paramref name="pn"/>.</summary>
    public static bool Contains(ParseNode pn, ParseNode? toFind)
    {
        if (pn == toFind) return true;
        for (var toTry = pn.Down; toTry is not null; toTry = toTry.Next)
            if (Contains(toTry, toFind))
                return true;
        return false;
    }

    /// <summary>The least word number of any node at or below <paramref name="pn"/>, or -1.</summary>
    public static int LeftEdgeOf(ParseNode pn)
    {
        var l = Wordings.FirstWn(GetText(pn));
        for (var child = pn.Down; child is not null; child = child.Next)
        {
            var lc = LeftEdgeOf(child);
            if (lc >= 0 && (l == -1 || lc < l)) l = lc;
        }
        return l;
    }

    /// <summary>The greatest word number of any node at or below <paramref name="pn"/>, or -1.</summary>
    public static int RightEdgeOf(ParseNode pn)
    {
        var r = Wordings.LastWn(GetText(pn));
        if (Wordings.FirstWn(GetText(pn)) < 0) r = -1;
        for (var child = pn.Down; child is not null; child = child.Next)
        {
            var rc = RightEdgeOf(child);
            if (rc >= 0 && (r == -1 || rc > r)) r = rc;
        }
        return r;
    }

    /// <summary>Logs the tree as seen from a node (upstream's <c>$m</c>).</summary>
    public static void LogTree(SyntaxModule m, TextStream? output, ParseNode? pn)
    {
        if (pn is null)
        {
            m.Foundation.WriteTo(output, "<null-meaning-list>\n");
            return;
        }
        LogSubtreeRecursively(m, output, pn, 0, 0, 1, false, SyntaxTree.NewTraverseToken(m));
    }

    /// <summary>Logs the tree as seen from a node, omitting the bodies of extensions and of rules.</summary>
    public static void SummariseTree(SyntaxModule m, TextStream? output, ParseNode? pn)
    {
        if (pn is null)
        {
            m.Foundation.WriteTo(output, "<null-meaning-list>\n");
            return;
        }
        LogSubtreeRecursively(m, output, pn, 0, 0, 1, true, SyntaxTree.NewTraverseToken(m));
    }

    /// <summary>Logs a node and everything beneath it (upstream's <c>$T</c>).</summary>
    public static void LogSubtree(SyntaxModule m, TextStream? output, ParseNode? pn)
    {
        var f = m.Foundation;
        if (pn is null)
        {
            f.WriteTo(output, "<null-parse-node>");
            return;
        }
        f.WriteTo(output, "$P\n", pn);
        if (pn.Down is not null)
        {
            Streams.Indent(f.DebugLog);
            LogSubtreeRecursively(m, output, pn.Down, 0, 0, 1, false, SyntaxTree.NewTraverseToken(m));
            Streams.Outdent(f.DebugLog);
        }
    }

    /// <summary>
    /// Logs a list of nodes and what lies beneath them, iterating along the <c>next</c>
    /// links rather than recursing, so that very wide trees do not exhaust the stack.
    /// </summary>
    public static void LogSubtreeRecursively(SyntaxModule m, TextStream? output, ParseNode? pn, int num, int of,
        int gen, bool summarise, int traverseToken)
    {
        var f = m.Foundation;
        var active = true;
        while (pn is not null)
        {
            if (pn.LastSeenOnTraverse == traverseToken)
            {
                f.WriteTo(output, "*** Not a tree: %W ***\n", GetText(pn));
                return;
            }
            pn.LastSeenOnTraverse = traverseToken;
            if (num == 0)
            {
                ParseNode? pn2;
                for (pn2 = pn, of = 0; pn2 is not null; pn2 = pn2.NextAlternative, of++) { }
                num = 1;
            }

            if (summarise && Is(pn, NodeType.EndhereNt)) active = true;
            if (active)
            {
                if (of > 1)
                {
                    f.WriteTo(output, "[%d/%d] ", num, of);
                    if (GetScore(pn) != 0) f.WriteTo(output, "(score %d) ", GetScore(pn));
                }
                f.WriteTo(output, "$P\n", pn);
                if (pn.Down is not null)
                {
                    Streams.Indent(f.DebugLog);
                    var recurse = true;
                    if (summarise && m.ImperativeNt is uint imperative && Is(pn, imperative)) recurse = false;
                    if (recurse)
                        LogSubtreeRecursively(m, output, pn.Down, 0, 0, gen + 1, summarise, traverseToken);
                    Streams.Outdent(f.DebugLog);
                }
                if (pn.NextAlternative is not null)
                    LogSubtreeRecursively(m, output, pn.NextAlternative, num + 1, of, gen + 1, summarise, traverseToken);
            }
            if (summarise && Is(pn, NodeType.BeginhereNt))
            {
                active = false;
                f.Log("...\n");
            }

            pn = pn.Next;
            num = 0;
            of = 0;
            gen++;
        }
    }

    /// <summary>Logs a single node (upstream's <c>$P</c>).</summary>
    public static void LogNode(SyntaxModule m, TextStream? output, ParseNode? pn)
    {
        var f = m.Foundation;
        if (pn is null)
        {
            f.WriteTo(output, "<null-parse-node>");
            return;
        }
        NodeType.Log(m, output, pn.NodeTypeId);
        if (Wordings.Nonempty(GetText(pn)))
        {
            var text = Str.New();
            f.WriteTo(text, "%W", GetText(pn));
            Str.Truncate(text, 60);
            f.WriteTo(output, "'%S'", text);
        }
        Syntax.Annotations.WriteAnnotations(output, pn);
        var a = 0;
        while (pn.NextAlternative is not null && a < 9)
        {
            a++;
            pn = pn.NextAlternative;
        }
        if (a > 0) f.WriteTo(output, "/%d", a);
    }

    /// <summary>Writes a single node (upstream's <c>%P</c>).</summary>
    public static void WriteNode(SyntaxModule m, TextStream? output, ParseNode? pn) => LogNode(m, output, pn);
}
