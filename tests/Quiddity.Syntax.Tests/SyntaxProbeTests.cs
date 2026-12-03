using System.Runtime.CompilerServices;
using System.Text;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Syntax.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/syntax-probe.c</c>, which is
/// compiled with the reference build's tangled <c>syntax-test</c> (the syntax module
/// with no higher module's callbacks) and exercises node types, annotations, nodes and
/// their copies, readings, traversals, tree verification and sentence breaking; the
/// transcripts must be identical (<c>Data/probe/syntax-MODE.txt</c>). Each failure mode
/// ends in an internal error, as upstream's does.
/// </summary>
public sealed class SyntaxProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Syntax.Tests", "Data");

    private readonly TextStream o;
    private readonly FoundationModule f;
    private readonly WordsModule w;
    private readonly SyntaxModule s;

    public SyntaxProbeTests()
    {
        o = Streams.NewInMemory();
        var tool = SyntaxTestTool.Start(o);
        f = tool.F;
        w = tool.W;
        s = tool.S;
        tool.Load(Path.Combine(GoldenMaster.Root, "syntax-test", "Syntax.preform").Replace(Path.DirectorySeparatorChar, '/'));
    }

    public static TheoryData<string> Modes()
    {
        var data = new TheoryData<string> { "api" };
        for (var i = 1; i <= 10; i++) data.Add("fail" + i);
        return data;
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void MatchesOracleTranscript(string mode)
    {
        var saveDL = f.DebugLog;
        f.DebugLog = f.StdOut;
        Streams.EnableDebugging(f.DebugLog);
        var exitCode = 0;
        try
        {
            if (mode == "api")
            {
                NodeTypes();
                AnnotationsSection();
                Nodes();
                Readings();
                Trees();
                SentencesSection();
            }
            else Failure(int.Parse(mode[4..], System.Globalization.CultureInfo.InvariantCulture));
        }
        catch (Exception e) when (e is InternalErrorException or FatalErrorException)
        {
            exitCode = f.ExitCodeFor(e);
        }
        f.DebugLog = saveDL;

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "probe", $"syntax-{mode}.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o));
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i], $"line {i + 1}:\nexpected <{expectedLines[i]}>\nactual   <{actualLines[i]}>");
        Assert.Equal(expected, actual);
        Assert.Equal(mode == "api" ? 0 : 2, exitCode);
    }

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private void Log(string format, params ReadOnlySpan<object?> args) => f.Log(format, args);

    private TextStream T(string text)
    {
        var t = Str.New();
        f.WriteTo(t, "%s", text);
        return t;
    }

    private Wording Feed(string text) => w.Feeds.FeedText(T(text));

    private ParseNode N(uint t, string text) => Node.NewWithWords(s, t, Feed(text));

    private static int B(bool b) => b ? 1 : 0;

    // ------------------------------------------------------------------------

    private void NodeTypes()
    {
        P("== node types\n");
        foreach (var t in NodeType.Enumerated(s))
            P("%08x $N %S cat=%d top=%d flags=%d%d%d%d enum=%d sentence=%d visitable=%d\n",
                t, t, NodeType.GetName(s, t), NodeType.Category(s, t), NodeType.IsTopLevel(s, t),
                NodeType.HasFlag(s, t, NodeType.DontVisitNflag), NodeType.HasFlag(s, t, NodeType.TabbedNflag),
                NodeType.HasFlag(s, t, NodeType.PhrasalNflag), NodeType.HasFlag(s, t, NodeType.AssertNflag),
                NodeType.IsEnumerated(s, t), NodeType.IsSentence(s, t), SyntaxTree.Visitable(s, t));
        uint[] others = [0, 0x10, 0x7fffffff, NodeType.EnumeratedNtBase + 17, 0xffffffff];
        foreach (var t in others)
            P("%08x $N %S cat=%d enum=%d\n", t, t, NodeType.GetName(s, t), NodeType.Category(s, t),
                NodeType.IsEnumerated(s, t));
        P("parentage:\n");
        foreach (var p in NodeType.Enumerated(s))
        {
            P("%2d:", (int)(p - NodeType.EnumeratedNtBase));
            foreach (var c in NodeType.Enumerated(s)) P("%d", NodeType.ParentageAllowed(s, p, c));
            P(" %d", NodeType.ParentageAllowed(s, p, 0x10));
            P("\n");
        }
        P("annotations allowed:\n");
        foreach (var t in NodeType.Enumerated(s))
        {
            P("%2d:", (int)(t - NodeType.EnumeratedNtBase));
            for (var a = 1; a <= s.MaxAnnotNumber; a++) P("%d", Annotations.IsAllowed(s, t, a));
            P("\n");
        }
        P("meaning code allowed: %d\n", Annotations.IsAllowed(s, 0x10, 1));
    }

    private void AnnotationsSection()
    {
        P("== annotations\n");
        var h = N(NodeType.HeadingNt, "Chapter 1 - The Start");
        Log("$P\n", h);
        Annotations.WriteInt(h, Annotations.ImpliedHeadingAnnot, 1);
        Annotations.WriteInt(h, Annotations.HeadingLevelAnnot, 3);
        Annotations.WriteInt(h, Annotations.SuppressHeadingDependenciesAnnot, 0);
        Log("$P\n", h);
        Annotations.WriteInt(h, Annotations.ImpliedHeadingAnnot, 0);
        Annotations.WriteInt(h, Annotations.SuppressHeadingDependenciesAnnot, 7);
        Annotations.WriteInt(h, Annotations.HeadingLevelAnnot, -1);
        Log("$P\n", h);
        P("has: %d %d %d read: %d %d %d\n",
            Annotations.NodeHas(h, Annotations.HeadingLevelAnnot), Annotations.NodeHas(h, Annotations.LanguageElementAnnot),
            Annotations.NodeHas(null, Annotations.HeadingLevelAnnot), Annotations.ReadInt(h, Annotations.SuppressHeadingDependenciesAnnot),
            Annotations.ReadInt(h, Annotations.LanguageElementAnnot), Annotations.ReadInt(null, Annotations.HeadingLevelAnnot));
        P("object: %d\n", B(Annotations.ReadObject(h, Annotations.HeadingLevelAnnot) is null));

        var c = N(NodeType.DialogueCueNt, "( This is the cue . )");
        var d = Feed("the long dark night");
        Annotations.WriteInt(c, Annotations.DialogueLevelAnnot, 2);
        Annotations.WriteInt(c, Annotations.DialogueDuringTextW2Annot, Wordings.LastWn(d));
        Log("$P\n", c);
        Annotations.WriteInt(c, Annotations.DialogueDuringTextW1Annot, Wordings.FirstWn(d));
        Log("$P\n", c);
        Annotations.WriteInt(c, Annotations.DialogueDuringTextW2Annot, Wordings.FirstWn(d) - 1);
        Log("$P\n", c);
        Annotations.WriteInt(c, Annotations.DialogueLevelAnnot, -3);
        Log("$P\n", c);

        var sn = N(NodeType.SentenceNt, "Use American dialect");
        Annotations.WriteInt(sn, Annotations.LanguageElementAnnot, 1);
        Log("$P %P|\n", sn, sn);
        Annotations.WriteInt(sn, Annotations.LanguageElementAnnot, 0);
        Log("$P\n", sn);

        var x = N(NodeType.HeadingNt, "Section 4");
        Annotations.WriteInt(x, Annotations.HeadingLevelAnnot, 5);
        Annotations.WriteInt(x, Annotations.ImpliedHeadingAnnot, 1);
        Node.SetType(x, NodeType.DialogueCueNt);
        Log("$P\n", x);
        Annotations.WriteInt(x, Annotations.DialogueLevelAnnot, 1);
        Annotations.WriteInt(x, Annotations.DialogueDuringTextW1Annot, Wordings.FirstWn(d));
        Annotations.WriteInt(x, Annotations.DialogueDuringTextW2Annot, Wordings.LastWn(d));
        Node.SetType(x, NodeType.DialogueLineNt);
        Log("$P\n", x);
        Node.SetType(x, NodeType.DialogueChoiceNt);
        Log("$P\n", x);
        Annotations.WriteInt(x, Annotations.DialogueDuringTextW2Annot, Wordings.LastWn(d));
        Annotations.WriteInt(x, Annotations.HeadingLevelAnnot, 2);
        Annotations.WriteInt(x, Annotations.DialogueLevelAnnot, 4);
        Node.SetType(x, NodeType.DialogueLineNt);
        Log("$P\n", x);
        Node.SetTypeAndClearAnnotations(x, NodeType.HeadingNt);
        Log("$P\n", x);
        Annotations.WriteInt(x, Annotations.HeadingLevelAnnot, 1);
        Node.SetType(x, 0x10);
        Log("$P\n", x);
    }

    private void Nodes()
    {
        P("== nodes\n");
        var a = N(NodeType.SentenceNt, "The Garden is a room");
        var b = N(NodeType.SentenceNt, "The Shed is east of the Garden");
        var c = Node.New(s, NodeType.UnknownNt);
        Log("$P|$P|$P|$P\n", a, b, c, null);
        P("text: %W|%W|%d %d\n", Node.GetText(a), Node.GetText(null),
            Wordings.FirstWn(Node.GetText(c)), Wordings.LastWn(Node.GetText(c)));
        P("type: $N $N is=%d %d %d\n", Node.GetType(a), Node.GetType(null),
            Node.Is(a, NodeType.SentenceNt), Node.Is(a, NodeType.UnknownNt), Node.Is(null, NodeType.SentenceNt));
        P("compose: %d %d\n", B(Node.Compose(null, b) == b), B(Node.Compose(a, b) == a));
        P("next: %d\n", B(a.Next == b));

        var l = N(NodeType.SentenceNt,
            "Instead of doing something other than looking, examining or taking inventory when the " +
            "player is in the Dark Room, say \"It is too dark.\"");
        Log("$P\n", l);

        var h = N(NodeType.HeadingNt, "Part 2 - Elsewhere");
        Annotations.WriteInt(h, Annotations.HeadingLevelAnnot, 3);
        h.Down = a;
        a.Next = b;
        b.Next = null;
        var d = N(NodeType.DialogueLineNt, "James : \" Hello ! \"");
        b.Down = d;
        P("children: %d %d %d %d\n", Node.NoChildren(h), Node.NoChildren(a), Node.NoChildren(b), Node.NoChildren(null));
        P("edges: %d %d %d %d %d %d\n", Node.LeftEdgeOf(h), Node.RightEdgeOf(h),
            Node.LeftEdgeOf(c), Node.RightEdgeOf(c), Node.LeftEdgeOf(b), Node.RightEdgeOf(b));
        var e = Node.New(s, NodeType.HeadingNt);
        e.Down = c;
        P("empty edges: %d %d\n", Node.LeftEdgeOf(e), Node.RightEdgeOf(e));
        P("contains: %d %d %d %d\n", Node.Contains(h, d), Node.Contains(h, l), Node.Contains(a, b), Node.Contains(d, d));

        var dup = Node.Duplicate(h);
        P("dup: %d %d %d ids %d %d\n", B(dup.Down == a), B(dup.Annotations != h.Annotations),
            Annotations.ReadInt(dup, Annotations.HeadingLevelAnnot), B(dup.AllocationId != h.AllocationId),
            B(dup.AllocationId > h.AllocationId));
        Annotations.WriteInt(dup, Annotations.HeadingLevelAnnot, 1);
        Log("$P / $P\n", h, dup);
        var inPlace = N(NodeType.SentenceNt, "In place");
        inPlace.Next = l;
        Node.CopyInPlace(inPlace, b);
        Log("in place: $P next=%d down=%d\n", inPlace, B(inPlace.Next == l), B(inPlace.Down is null));
        var deep = Node.New(s, NodeType.InvalidNt);
        Node.CopySubtree(h, deep, 0);
        h.Next = l;
        Log("deep:\n$T", deep);
        var deep1 = Node.New(s, NodeType.InvalidNt);
        Node.CopySubtree(h, deep1, 1);
        Log("deep1:\n$m", deep1);
        P("deep separate: %d %d\n", B(deep.Down != h.Down), B(deep.Down!.Down != b.Down));
        h.Next = null;

        var sc = N(NodeType.SentenceNt, "Scored");
        Node.SetScore(sc, 7);
        P("score: %d\n", Node.GetScore(sc));
    }

    private void Readings()
    {
        P("== readings\n");
        var wd = Feed("orange");
        var fruit = Node.NewWithWords(s, NodeType.SentenceNt, wd);
        var colour = Node.NewWithWords(s, NodeType.UnknownNt, wd);
        var adj = Node.NewWithWords(s, NodeType.DialogueClauseNt, wd);
        var noun = Node.NewWithWords(s, NodeType.HeadingNt, wd);
        var r = SyntaxTree.AddReading(null, fruit, wd);
        P("first: %d\n", B(r == fruit));
        r = SyntaxTree.AddReading(r, colour, wd);
        P("unknown ignored: %d\n", B(r == fruit));
        r = SyntaxTree.AddReading(r, adj, wd);
        Log("$m", r);
        r = SyntaxTree.AddReading(r, noun, wd);
        Log("$m", r);
        var a2 = SyntaxTree.AddReading(null, Node.NewWithWords(s, NodeType.SentenceNt, wd), wd);
        a2 = SyntaxTree.AddReading(a2, Node.NewWithWords(s, NodeType.IncludeNt, wd), wd);
        r = SyntaxTree.AddReading(r, a2, wd);
        Node.SetScore(fruit, 3);
        Node.SetScore(noun, -2);
        Log("$m", r);
        Log("$P\n", r!.Down);
        Log("$T", r);

        var root = Node.New(s, NodeType.RootNt);
        var x = N(NodeType.SentenceNt, "first alternative");
        P("graft alt: %d\n", B(SyntaxTree.GraftAlternative(x, root) is null));
        P("graft alt: %d\n", B(SyntaxTree.GraftAlternative(N(NodeType.SentenceNt, "second"), root) == x));
        P("graft alt: %d\n", B(SyntaxTree.GraftAlternative(N(NodeType.SentenceNt, "third"), root) == x.NextAlternative));
        foreach (var p in SyntaxTree.Alternatives(root.Down)) Log("alt $P\n", p);
        Log("$m", root);
    }

    private ParseNodeTree BuildTree()
    {
        var t = SyntaxTree.New(s);
        ParseNode Heading(string text, int? level)
        {
            var h = N(NodeType.HeadingNt, text);
            if (level is int l) Annotations.WriteInt(h, Annotations.HeadingLevelAnnot, l);
            SyntaxTree.GraftSentence(t, h);
            return h;
        }
        void Sentence(uint type, string text) => SyntaxTree.GraftSentence(t, N(type, text));

        Heading("source text", 0);
        Sentence(NodeType.SentenceNt, "Alpha is a room");
        Heading("Part One", 3);
        Sentence(NodeType.SentenceNt, "Beta is a room");
        Heading("Chapter One", 4);
        Sentence(NodeType.BeginhereNt, "Gamma begins here");
        Sentence(NodeType.SentenceNt, "Gamma is a room");
        Sentence(NodeType.EndhereNt, "Gamma ends here");
        Heading("Part Two", 3);
        var amb = N(NodeType.AmbiguityNt, "Delta");
        SyntaxTree.GraftSentence(t, amb);
        SyntaxTree.Graft(t, N(NodeType.SentenceNt, "Delta one"), amb);
        SyntaxTree.GraftAlternative(N(NodeType.SentenceNt, "Delta two"), amb);
        var inc = N(NodeType.InclusionNt, "Included");
        SyntaxTree.GraftSentence(t, inc);
        SyntaxTree.Graft(t, N(NodeType.SentenceNt, "Epsilon is a room"), inc);
        Heading("Volume Two", 1);
        Sentence(NodeType.SentenceNt, "Zeta is a room");
        Heading("Unlevelled", null);
        Sentence(NodeType.SentenceNt, "Eta is a room");
        Heading("Second source", 0);
        Sentence(NodeType.SentenceNt, "Theta is a room");
        return t;
    }

    private void Trees()
    {
        P("== trees\n");
        var t = BuildTree();
        Log("$m", t.RootNode);
        Node.SummariseTree(s, f.DebugLog, t.RootNode);
        Log("$T", t.RootNode.Down);
        P("bud sp %d\n", t.BudParentSp);

        void VPlain(ParseNode p) => Log("visit $P\n", p);
        SyntaxTree.Traverse(t, VPlain);
        SyntaxTree.TraverseFrom(t.RootNode.Down!.Down, VPlain);
        SyntaxTree.TraverseText(t, f.StdOut, (output, p) => f.WriteTo(output, "text %W\n", Node.GetText(p)));
        int x = 0, y = 0;
        SyntaxTree.TraverseIntp(t, (ParseNode p, ref int xx) => xx += Wordings.Length(Node.GetText(p)), ref x);
        P("intp %d\n", x);
        x = 0;
        SyntaxTree.TraverseIntpIntp(t, (ParseNode p, ref int xx, ref int yy) =>
        {
            xx++;
            if (Node.Is(p, NodeType.HeadingNt)) yy++;
        }, ref x, ref y);
        P("intp_intp %d %d\n", x, y);
        ParseNode? last = null;
        SyntaxTree.TraverseNodep(t, (ParseNode p, ref ParseNode? xx) =>
        {
            if (Node.Is(p, NodeType.SentenceNt)) xx = p;
        }, ref last);
        Log("nodep $P\n", last);
        var hn = 0;
        SyntaxTree.TraverseHeadingwise(t, (ParseNodeTree tt, ParseNode p, ParseNode? h0, ref int n) =>
        {
            n++;
            Log("%d: $P under $P\n", n, p, h0);
        }, ref hn);
        ParseNode? found = null;
        P("find %d\n", SyntaxTree.TraverseToFind(t, (ParseNode p, ParseNode? from, ref ParseNode? xx) =>
        {
            Log("considering $P from $P\n", p, from);
            if (Node.Is(p, NodeType.SentenceNt) && Wordings.Length(Node.GetText(p)) == 2)
            {
                xx = p;
                return true;
            }
            return false;
        }, ref found));
        Log("found $P\n", found);
        found = null;
        P("find never %d %d\n", SyntaxTree.TraverseToFind(t, (ParseNode p, ParseNode? from, ref ParseNode? xx) => false, ref found),
            B(found is null));
        var count = new StrongBox<int>(0);
        object? xp = count;
        void VIp(ParseNode p, ref object? xx)
        {
            ((StrongBox<int>)xx!).Value++;
            Log("ip $P\n", p);
        }
        var end = t.RootNode.Down!.Down!.Next!.Down!.Next;
        Log("up to $P\n", end);
        SyntaxTree.TraverseUpToIp(t, end, VIp, ref xp);
        P("ip count %d\n", count.Value);
        count.Value = 0;
        SyntaxTree.TraverseUpToIp(t, null, VIp, ref xp);
        P("ip count %d\n", count.Value);
        var run = Node.New(s, NodeType.SentenceNt);
        run.Next = N(NodeType.SentenceNt, "run two");
        run.Next.Next = N(NodeType.HeadingNt, "run stop");
        run.Next.Next.Next = N(NodeType.SentenceNt, "run after");
        SyntaxTree.TraverseRun(run, VPlain, NodeType.SentenceNt);
        P("current sentence null: %d\n", B(s.CurrentSentence is null));

        VerifyTree.VerifyIntegrity(t);
        P("stats %d %d %d\n", s.TreeStatsSize, s.TreeStatsDepth, s.TreeStatsWidth);

        P("trace %d", SyntaxTree.IsTraceSet(t));
        SyntaxTree.SetTrace(t);
        P(" %d", SyntaxTree.IsTraceSet(t));
        SyntaxTree.ToggleTrace(t);
        P(" %d", SyntaxTree.IsTraceSet(t));
        SyntaxTree.ToggleTrace(t);
        P(" %d", SyntaxTree.IsTraceSet(t));
        SyntaxTree.ClearTrace(t);
        P(" %d\n", SyntaxTree.IsTraceSet(t));

        var u = SyntaxTree.New(s);
        SyntaxTree.EnableLastSentenceCache(u);
        var s1 = N(NodeType.SentenceNt, "one");
        var s2 = N(NodeType.SentenceNt, "two");
        var s3 = N(NodeType.SentenceNt, "three");
        P("graft %d", B(SyntaxTree.Graft(u, s1, u.RootNode) is null));
        P(" %d", B(SyntaxTree.Graft(u, s2, u.RootNode) == s1));
        P(" %d", B(SyntaxTree.Graft(u, s3, u.RootNode) == s2));
        SyntaxTree.DisableLastSentenceCache(u);
        P(" %d\n", B(SyntaxTree.Graft(u, N(NodeType.SentenceNt, "four"), u.RootNode) == s3));
        Log("$m", u.RootNode);
        var level = SyntaxTree.PushBud(u, s1);
        SyntaxTree.GraftSentence(u, N(NodeType.SentenceNt, "under one"));
        SyntaxTree.PopBud(u, level);
        SyntaxTree.GraftSentence(u, N(NodeType.SentenceNt, "five"));
        Log("$m", u.RootNode);

        var loop = N(NodeType.SentenceNt, "loop");
        loop.Next = N(NodeType.SentenceNt, "loop two");
        loop.Next.Next = loop;
        Log("$m", loop);
        Log("$m$T", null, null);
        Node.SummariseTree(s, f.DebugLog, null);
        Log("\n");
    }

    private void Breaking(string text)
    {
        var t = SyntaxTree.New(s);
        var wd = Feed(text);
        Sentences.Break(t, wd);
        Log("$m", t.RootNode);
    }

    private void SentencesSection()
    {
        P("== sentences\n");
        Breaking("He went out at 1:34 PM. He went out at 1 PM: the snow was still falling. " +
            "At 3 :\n4 it ended.");
        Breaking("\"Look out!\" The explosion shattered the calm. \"Is it?\" he asked. " +
            "\"Yes.\" no. \"Really!)\" Then. \"Hmm.'\" Fine.");
        Breaking("Before going north:\n\tsay \"Northward ho!\";\n\tnow the compass points north;\n\n" +
            "Instead of eating: say \"No\";.\n\nA thing:;\n\nB thing.;\n\nC thing;.\n\nD:\n\nE.");
        Breaking("\n\n\nChapter 1 - Hello\nwith a break\n\nSection 2 - x. Then more.\n\n" +
            "Part 3 - Last\n\n\tVolume 4\n\nBook 5 - Indented\n\tcontinues\n\nThe end.");
        Breaking("Section 1 (dialogue)\n\n(This is the start.)\n\nJames: \"Hello!\"\n\n-- \"Bye\"\n\n" +
            "--> (if the player is in the Garden; after examining) \"Go\"\n\n<-- (stop)\n\n" +
            "-> \n\nJames (whispering; loudly): \"Hi.\"\n\nPeter (eh (ah)): \"Bracketed.\"\n\n" +
            "Peter \"no colon\"\n\nFred: no quotes\n\n(Cue (unbalanced.)\n\n((.).)\n\n" +
            "(A. (B; C). D)\n\nMary (a: \"b\"\n\nMary (a)) (b): \"c\"\n\n" +
            "Section 2\n\nThe study is a room.");
        Breaking("");
        Breaking("\n\n");
        Breaking("One sentence only");
        var t = SyntaxTree.New(s);
        Sentences.BreakIntoExtensionCopy(t, Feed("Some text. More text."), null, null);
        Log("$m", t.RootNode);

        P("== preform\n");
        var wd = Feed("This is a paragraph.\n\nAnd so is this one");
        Sentences.SetStartOfSource(s.Sfsm, Wordings.FirstWn(wd) + 5);
        int[][] tests = [[0, 4], [5, 5], [6, 9], [7, 9], [4, 6]];
        foreach (var test in tests)
        {
            var v = Wordings.New(Wordings.FirstWn(wd) + test[0], Wordings.FirstWn(wd) + test[1]);
            var r = 0;
            object? rp = null;
            P("<if-start-of-source-text> %W: %d\n", v,
                w.Preform.ParseNtAgainstWordRange(s.Nonterminals.IfStartOfSourceText, v, ref r, ref rp));
        }
        Sentences.SetStartOfSource(s.Sfsm, 0);
        string[] ors = ["a , b , or c", "a or b", "a , b", "or", "a , or"];
        var nt = s.Nonterminals.ListOrDivision;
        foreach (var text in ors)
        {
            var v = Feed(text);
            var r = -1;
            object? rp = null;
            var m = w.Preform.ParseNtAgainstWordRange(nt, v, ref r, ref rp);
            P("<list-or-division> %W: %d r=%d", v, m, r);
            if (m != 0) P(" [%W] [%W]", nt.GetRW(1), nt.GetRW(2));
            P("\n");
        }
    }

    private void Failure(int n)
    {
        var t = SyntaxTree.New(s);
        SyntaxTree.GraftSentence(t, N(NodeType.SentenceNt, "A good sentence"));
        switch (n)
        {
            case 1:
                SyntaxTree.GraftSentence(t, Node.New(s, NodeType.InvalidNt));
                VerifyTree.VerifyStructure(t);
                break;
            case 2:
                {
                    var sn = N(NodeType.SentenceNt, "Annotated wrongly");
                    Annotations.WriteInt(sn, Annotations.HeadingLevelAnnot, 2);
                    Annotations.WriteInt(sn, Annotations.DialogueLevelAnnot, 1);
                    SyntaxTree.GraftSentence(t, sn);
                    VerifyTree.VerifyStructure(t);
                    break;
                }
            case 3:
                {
                    var sn = N(NodeType.SentenceNt, "Parent");
                    SyntaxTree.GraftSentence(t, sn);
                    SyntaxTree.Graft(t, N(NodeType.SentenceNt, "Child"), sn);
                    SyntaxTree.Graft(t, N(NodeType.DialogueSpeakerNt, "Speaker"), sn);
                    VerifyTree.VerifyStructure(t);
                    break;
                }
            case 4:
                {
                    var sn = N(NodeType.IncludeNt, "Include Foo by Bar");
                    SyntaxTree.GraftSentence(t, sn);
                    SyntaxTree.Graft(t, N(NodeType.UnknownNt, "x"), sn);
                    VerifyTree.VerifyStructure(t);
                    break;
                }
            case 5:
                {
                    var sn = N(NodeType.SentenceNt, "Cyclic");
                    SyntaxTree.GraftSentence(t, sn);
                    sn.Down = t.RootNode.Down;
                    VerifyTree.VerifyIntegrity(t);
                    break;
                }
            case 6:
                {
                    var sn = N(NodeType.SentenceNt, "Coded");
                    SyntaxTree.GraftSentence(t, sn);
                    sn.Down = Node.New(s, 0x10);
                    VerifyTree.VerifyStructure(t);
                    break;
                }
            case 7:
                Annotations.New(s, 0);
                break;
            case 8:
                Annotations.IsAllowed(s, NodeType.SentenceNt, 0);
                break;
            case 9:
                {
                    var h = N(NodeType.HeadingNt, "Section 1");
                    SyntaxTree.GraftSentence(t, h);
                    var sn = N(NodeType.SentenceNt, "Ambiguous");
                    SyntaxTree.Graft(t, sn, h);
                    SyntaxTree.GraftAlternative(N(NodeType.IncludeNt, "alternative"), sn);
                    SyntaxTree.GraftAlternative(N(NodeType.UnknownNt, "x"), sn);
                    sn.NextAlternative = N(NodeType.HeadingNt, "heading alternative");
                    VerifyTree.VerifyStructure(t);
                    break;
                }
            case 10:
                VerifyTree.VerifyStructure(BuildTree());
                break;
        }
        P("survived\n");
    }
}
