// Ported from Inform 7, syntax module: Chapter 2/Syntax Trees.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Syntax;

/// <summary>
/// A syntax tree (upstream's <c>parse_node_tree</c>): typically the whole source text
/// being compiled, including extensions, forms one.
/// </summary>
public sealed class ParseNodeTree
{
    /// <summary>The depth of the stack of positions to graft sentences to (upstream's <c>MAX_BUD_STACK_SIZE</c>).</summary>
    public const int MaxBudStackSize = 100;

    internal ParseNodeTree(SyntaxModule module) => Module = module;

    /// <summary>The syntax module the tree belongs to.</summary>
    public SyntaxModule Module { get; }

    public ParseNode RootNode { get; internal set; } = null!;

    public int BudParentSp;

    public ParseNode?[] BudParentStack { get; } = new ParseNode?[MaxBudStackSize];

    /// <summary>A cached position in the tree.</summary>
    public ParseNode? LastSentence;

    public bool AllowLastSentenceCacheing;

    public bool ContainsDialogue;

    public bool TraceSentences;

    /// <summary>
    /// The tree of source headings which the supervisor module associates with the
    /// syntax tree (upstream's <c>HEADING_TREE_SYNTAX_TYPE</c>), made by the
    /// <see cref="SyntaxModule.NewHeadingTree"/> hook; null without it.
    /// </summary>
    public object? Headings;
}

/// <summary>A visitor for <see cref="SyntaxTree.TraverseIntp"/>, given a pointer to an integer.</summary>
public delegate void IntpVisitor(ParseNode pn, ref int x);

/// <summary>A visitor for <see cref="SyntaxTree.TraverseIntpIntp"/>, given pointers to two integers.</summary>
public delegate void IntpIntpVisitor(ParseNode pn, ref int x, ref int y);

/// <summary>A visitor for <see cref="SyntaxTree.TraverseNodep"/>, given a pointer to a node.</summary>
public delegate void NodepVisitor(ParseNode pn, ref ParseNode? x);

/// <summary>A visitor for <see cref="SyntaxTree.TraverseHeadingwise"/>, given the node and its heading.</summary>
public delegate void HeadingwiseVisitor(ParseNodeTree t, ParseNode pn, ParseNode? lastH0, ref int n);

/// <summary>A visitor for <see cref="SyntaxTree.TraverseToFind"/>, which returns true to stop.</summary>
public delegate bool FindVisitor(ParseNode pn, ParseNode? from, ref ParseNode? x);

/// <summary>A visitor for <see cref="SyntaxTree.TraverseUpToIp"/>, given a pointer to an object.</summary>
public delegate void ObjectpVisitor(ParseNode pn, ref object? x);

/// <summary>Operations on syntax trees (upstream's <c>SyntaxTree::</c>).</summary>
public static class SyntaxTree
{
    public static ParseNodeTree New(SyntaxModule m)
    {
        var t = new ParseNodeTree(m)
        {
            BudParentSp = 0,
            LastSentence = null,
            AllowLastSentenceCacheing = false,
            TraceSentences = false,
            ContainsDialogue = false,
        };
        t.RootNode = Node.New(m, NodeType.RootNt);
        PushBud(t, t.RootNode);
        if (m.NewHeadingTree is not null) t.Headings = m.NewHeadingTree(t);
        return t;
    }

    /// <summary>Pushes a position to which sentences will be grafted, returning the stack depth to pop back to.</summary>
    public static int PushBud(ParseNodeTree t, ParseNode to)
    {
        var l = t.BudParentSp;
        if (t.BudParentSp >= ParseNodeTree.MaxBudStackSize) InternalErrorException.Raise("bud stack overflow", "services/syntax-module/Chapter 2/Syntax Trees.w", 59);
        t.BudParentStack[t.BudParentSp++] = to;
        return l;
    }

    public static void PopBud(ParseNodeTree t, int l) => t.BudParentSp = l;

    /// <summary>Grafts a sentence to the bud position at the top of the stack.</summary>
    public static void GraftSentence(ParseNodeTree t, ParseNode newNode)
    {
        if (t.BudParentSp == 0) InternalErrorException.Raise("no attachment point", "services/syntax-module/Chapter 2/Syntax Trees.w", 72);
        if (Node.GetType(newNode) == NodeType.HeadingNt)
        {
            var headingLevel = Annotations.ReadInt(newNode, Annotations.HeadingLevelAnnot);
            if (headingLevel > 0)
                for (var i = t.BudParentSp - 1; i >= 0; i--)
                {
                    var p = t.BudParentStack[i];
                    if (Node.GetType(p) == NodeType.HeadingNt &&
                        Annotations.ReadInt(p, Annotations.HeadingLevelAnnot) >= headingLevel)
                        t.BudParentSp = i;
                }
        }
        var sentenceAttachmentPoint = t.BudParentStack[t.BudParentSp - 1];
        Graft(t, newNode, sentenceAttachmentPoint);
        if (Node.GetType(newNode) == NodeType.HeadingNt) PushBud(t, newNode);
    }

    public static void EnableLastSentenceCache(ParseNodeTree t)
    {
        t.LastSentence = null;
        t.AllowLastSentenceCacheing = true;
    }

    public static void DisableLastSentenceCache(ParseNodeTree t) => t.AllowLastSentenceCacheing = false;

    /// <summary>
    /// Makes <paramref name="scion"/> the youngest child of <paramref name="rootstock"/>,
    /// returning the previously youngest child, or null.
    /// </summary>
    public static ParseNode? Graft(ParseNodeTree t, ParseNode? scion, ParseNode? rootstock)
    {
        if (scion is null) InternalErrorException.Raise("scion is null", "services/syntax-module/Chapter 2/Syntax Trees.w", 125);
        if (rootstock is null) InternalErrorException.Raise("rootstock is null", "services/syntax-module/Chapter 2/Syntax Trees.w", 126);
        if (rootstock!.Down is null)
        {
            rootstock.Down = scion;
            return null;
        }
        ParseNode elder;
        if (rootstock == t.RootNode && t.AllowLastSentenceCacheing)
        {
            if (t.LastSentence is not null)
            {
                elder = t.LastSentence;
                elder.Next = scion;
                t.LastSentence = scion;
                return elder;
            }
            t.LastSentence = scion;
        }
        for (elder = rootstock.Down; elder.Next is not null; elder = elder.Next) { }
        elder.Next = scion;
        return elder;
    }

    /// <summary>Makes <paramref name="scion"/> the last alternative reading beneath <paramref name="rootstock"/>.</summary>
    public static ParseNode? GraftAlternative(ParseNode? scion, ParseNode? rootstock)
    {
        if (scion is null) InternalErrorException.Raise("scion is null", "services/syntax-module/Chapter 2/Syntax Trees.w", 150);
        if (rootstock is null) InternalErrorException.Raise("rootstock is null", "services/syntax-module/Chapter 2/Syntax Trees.w", 151);
        if (rootstock!.Down is null)
        {
            rootstock.Down = scion;
            return null;
        }
        ParseNode elder;
        for (elder = rootstock.Down; elder.NextAlternative is not null; elder = elder.NextAlternative) { }
        elder.NextAlternative = scion;
        return elder;
    }

    /// <summary>A node and its alternatives (upstream's <c>LOOP_THROUGH_ALTERNATIVES</c>).</summary>
    public static IEnumerable<ParseNode> Alternatives(ParseNode? from)
    {
        for (var p = from; p is not null; p = p.NextAlternative) yield return p;
    }

    /// <summary>Calls <paramref name="visitor"/> on each visitable node of the tree.</summary>
    public static void Traverse(ParseNodeTree t, Action<ParseNode> visitor) => TraverseFrom(t.RootNode, visitor);

    public static void TraverseFrom(ParseNode? pn, Action<ParseNode> visitor)
    {
        if (pn is null) return;
        var m = pn.Module;
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(pn);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId)) TraverseFrom(pn.Down, visitor);
        }
        m.CurrentSentence = scs;
    }

    /// <summary>As <see cref="TraverseFrom"/>, but only along the run of nodes of type <paramref name="x"/>.</summary>
    public static void TraverseRun(ParseNode? pn, Action<ParseNode> visitor, uint x)
    {
        if (pn is null) return;
        var m = pn.Module;
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (Node.GetType(pn) != x) break;
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(pn);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId)) TraverseFrom(pn.Down, visitor);
        }
        m.CurrentSentence = scs;
    }

    /// <summary>Whether traverses visit nodes of this type.</summary>
    public static bool Visitable(SyntaxModule m, uint t) => !NodeType.HasFlag(m, t, NodeType.DontVisitNflag);

    public static void TraverseText(ParseNodeTree t, TextStream? output, Action<TextStream?, ParseNode> visitor) =>
        TraverseTextFrom(output, t.RootNode, visitor);

    public static void TraverseTextFrom(TextStream? output, ParseNode? pn, Action<TextStream?, ParseNode> visitor)
    {
        if (pn is null) return;
        var m = pn.Module;
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(output, pn);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId)) TraverseTextFrom(output, pn.Down, visitor);
        }
        m.CurrentSentence = scs;
    }

    public static void TraverseIntp(ParseNodeTree t, IntpVisitor visitor, ref int x) =>
        TraverseIntpFrom(t.RootNode, visitor, ref x);

    public static void TraverseIntpFrom(ParseNode? pn, IntpVisitor visitor, ref int x)
    {
        if (pn is null) return;
        var m = pn.Module;
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(pn, ref x);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId)) TraverseIntpFrom(pn.Down, visitor, ref x);
        }
        m.CurrentSentence = scs;
    }

    public static void TraverseIntpIntp(ParseNodeTree t, IntpIntpVisitor visitor, ref int x, ref int y) =>
        TraverseIntpIntpFrom(t.RootNode, visitor, ref x, ref y);

    public static void TraverseIntpIntpFrom(ParseNode? pn, IntpIntpVisitor visitor, ref int x, ref int y)
    {
        if (pn is null) return;
        var m = pn.Module;
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(pn, ref x, ref y);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId)) TraverseIntpIntpFrom(pn.Down, visitor, ref x, ref y);
        }
        m.CurrentSentence = scs;
    }

    public static void TraverseNodep(ParseNodeTree t, NodepVisitor visitor, ref ParseNode? x) =>
        TraverseNodepFrom(t.RootNode, visitor, ref x);

    public static void TraverseNodepFrom(ParseNode? pn, NodepVisitor visitor, ref ParseNode? x)
    {
        if (pn is null) return;
        var m = pn.Module;
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(pn, ref x);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId)) TraverseNodepFrom(pn.Down, visitor, ref x);
        }
        m.CurrentSentence = scs;
    }

    /// <summary>A traverse which tells the visitor the level-0 heading each node belongs to.</summary>
    public static void TraverseHeadingwise(ParseNodeTree t, HeadingwiseVisitor visitor, ref int n) =>
        TraverseHeadingwiseFrom(t, t.RootNode, visitor, null, ref n);

    public static void TraverseHeadingwiseFrom(ParseNodeTree t, ParseNode? pn, HeadingwiseVisitor visitor,
        ParseNode? lastH0, ref int n)
    {
        var m = t.Module;
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(t, pn, lastH0, ref n);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId))
            {
                var h0 = lastH0;
                if (Node.Is(pn, NodeType.HeadingNt) &&
                    Annotations.ReadInt(pn, Annotations.HeadingLevelAnnot) == 0)
                    h0 = pn;
                TraverseHeadingwiseFrom(t, pn.Down, visitor, h0, ref n);
            }
        }
        m.CurrentSentence = scs;
    }

    /// <summary>
    /// A traverse which stops as soon as the visitor returns true, having stored its
    /// result through <paramref name="x"/>. It does not track the current sentence.
    /// </summary>
    public static bool TraverseToFind(ParseNodeTree t, FindVisitor visitor, ref ParseNode? x) =>
        TraverseToFindFrom(t.RootNode, visitor, null, ref x);

    public static bool TraverseToFindFrom(ParseNode? pn, FindVisitor visitor, ParseNode? from, ref ParseNode? x)
    {
        for (; pn is not null; pn = pn.Next)
        {
            var m = pn.Module;
            if (Visitable(m, pn.NodeTypeId))
                if (visitor(pn, from, ref x))
                    return true;
            if (NodeType.IsTopLevel(m, pn.NodeTypeId))
                if (TraverseToFindFrom(pn.Down, visitor, pn, ref x))
                    return true;
        }
        return false;
    }

    /// <summary>A traverse which stops on reaching <paramref name="end"/>.</summary>
    public static void TraverseUpToIp(ParseNodeTree t, ParseNode? end, ObjectpVisitor visitor, ref object? x) =>
        TraverseFromUpToIp(t.Module, end, t.RootNode, visitor, ref x);

    public static bool TraverseFromUpToIp(SyntaxModule m, ParseNode? end, ParseNode? pn, ObjectpVisitor visitor,
        ref object? x)
    {
        var scs = m.CurrentSentence;
        for (; pn is not null; pn = pn.Next)
        {
            if (pn == end)
            {
                m.CurrentSentence = scs;
                return true;
            }
            if (Visitable(m, pn.NodeTypeId))
            {
                if (NodeType.IsSentence(m, pn.NodeTypeId)) m.CurrentSentence = pn;
                visitor(pn, ref x);
            }
            if (NodeType.IsTopLevel(m, pn.NodeTypeId))
            {
                if (TraverseFromUpToIp(m, end, pn.Down, visitor, ref x))
                {
                    m.CurrentSentence = scs;
                    return true;
                }
            }
        }
        m.CurrentSentence = scs;
        return false;
    }

    /// <summary>A new unique value for marking the nodes seen by a cautious traverse.</summary>
    public static int NewTraverseToken(SyntaxModule m) => ++m.PnLogToken;

    public static bool IsTraceSet(ParseNodeTree t) => t.TraceSentences;

    public static void SetTrace(ParseNodeTree t) => t.TraceSentences = true;

    public static void ClearTrace(ParseNodeTree t) => t.TraceSentences = false;

    public static void ToggleTrace(ParseNodeTree t) => t.TraceSentences = !t.TraceSentences;

    /// <summary>
    /// Adds a new <paramref name="reading"/> to an <paramref name="existing"/>
    /// interpretation of the text <paramref name="wd"/>, returning the node which now
    /// represents them: an AMBIGUITY node once there is more than one.
    /// </summary>
    public static ParseNode? AddReading(ParseNode? existing, ParseNode? reading, Wording wd)
    {
        if (existing is null) return reading;
        if (Node.Is(reading, NodeType.UnknownNt)) return existing;
        if (Node.Is(reading, NodeType.AmbiguityNt)) reading = reading!.Down;
        var m = existing.Module;
        if (Node.Is(existing, NodeType.AmbiguityNt))
        {
            if (m.AmbiguityJoin is not null)
                for (var e = existing.Down; e is not null; e = e.NextAlternative)
                    if (m.AmbiguityJoin(e, reading))
                        return existing;
            var l = existing.Down;
            while (l is not null && l.NextAlternative is not null) l = l.NextAlternative;
            l!.NextAlternative = reading;
            return existing;
        }

        if (m.AmbiguityJoin is not null && m.AmbiguityJoin(existing, reading)) return existing;

        var a = Node.NewWithWords(m, NodeType.AmbiguityNt, wd);
        a.Down = existing;
        a.Down.NextAlternative = reading;
        return a;
    }
}
