// Ported from Inform 7: services/kinds-test/Chapter 1/Program Control.w, Relating.w and
// Declarations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds.Tests;

/// <summary>
/// Upstream's <c>kinds-test</c> tool: it loads kind definitions from Neptune files, then
/// reads a file of declarations and expressions about kinds, a sort of REPL.
/// </summary>
internal sealed class KindsTestTool
{
    /// <summary>The syntax setup of <c>kinds-test</c>.</summary>
    public static SyntaxSetup SyntaxSetup { get; } = new()
    {
        NoDefinedNtValues = 30,
        NoDefinedNcatValues = 5,
        NoDefinedAnnotValues = 20,
        EvenMoreNodeMetadataSetup = Diagrams.Setup,
        EvenMoreParentagePermissions = Diagrams.ParentagePermission,
        EvenMoreAnnotationPermissions = s => Diagrams.Permissions(s, 9),
    };

    private KindsTestTool(FoundationModule f, WordsModule w, SyntaxModule s, LexiconModule lex, InflectionsModule i,
        LinguisticsModule l, KindsModule k, KindsTestGrammar g)
    {
        F = f;
        W = w;
        S = s;
        Lex = lex;
        I = i;
        L = l;
        K = k;
        Grammar = g;
        g.Tool = this;
        // Relating
        l.VerbMeaningReversal = r => ((Rel)r).Reversed;
        // Declarations
        lex.ExactParsingBitmap = KindsModule.KindSlowMC + LexiconModule.ExactNounMC;
        k.KindVariableFromContext = v => kindVars[v];
        k.HierarchyGetSuperKindsCallback = Super;
        k.HierarchyAllowsSometimesMatchKindsCallback = Sometimes;
    }

    public FoundationModule F { get; }

    public WordsModule W { get; }

    public SyntaxModule S { get; }

    public LexiconModule Lex { get; }

    public InflectionsModule I { get; }

    public LinguisticsModule L { get; }

    public KindsModule K { get; }

    public KindsTestGrammar Grammar { get; }

    /// <summary>Starts the modules as upstream's <c>main</c> does.</summary>
    public static KindsTestTool Start(TextStream stdOut, TextStream stdErr)
    {
        var f = new FoundationModule(stdOut, stdErr, new ToolIdentity("kinds-test", "kinds-test", "", "", ""));
        var syntaxNts = new SyntaxNonterminals();
        var inflectionsNts = new InflectionsNonterminals();
        var linguisticsNts = new LinguisticsNonterminals();
        var kindsNts = new KindsNonterminals();
        var grammar = new KindsTestGrammar();
        var w = new WordsModule(f, syntaxNts.Register, inflectionsNts.Register, linguisticsNts.Register,
            kindsNts.Register, grammar.Register);
        var s = new SyntaxModule(w, syntaxNts, SyntaxSetup);
        var lex = new LexiconModule(s, linguisticsNts, 8, 6);
        var i = new InflectionsModule(w, inflectionsNts, 8);
        var l = new LinguisticsModule(lex, i, linguisticsNts, 9);
        var k = new KindsModule(l, kindsNts);
        return new KindsTestTool(f, w, s, lex, i, l, k, grammar);
    }

    /// <summary>Loads the grammar, as upstream's <c>main</c> does from <c>Tangled/Syntax.preform</c>.</summary>
    public void Load(string syntaxPreform) => W.LoadPreform.Load(Filenames.FromText(Str.Literal(syntaxPreform)), null);

    // ------------------------------------------------------------------------
    // Program Control

    public const int InterpretClsw = 1;
    public const int LoadClsw = 2;

    /// <summary>Upstream's <c>Main::respond</c>, for the switch <paramref name="id"/> with argument <paramref name="arg"/>.</summary>
    public void Respond(int id, string arg)
    {
        var saveDL = F.DebugLog;
        F.DebugLog = F.StdOut;
        Streams.EnableDebugging(F.DebugLog);
        switch (id)
        {
            case LoadClsw: NeptuneFiles.Load(K, Filenames.FromText(Str.Literal(arg))); break;
            case InterpretClsw: LoadFromFile(arg); break;
        }
        F.DebugLog = saveDL;
    }

    // ------------------------------------------------------------------------
    // Declarations

    private ParseNodeTree? syntaxTree;

    private readonly Kind?[] kindVars = new Kind?[27];

    /// <summary>Upstream's <c>Declarations::load_from_file</c>: a sort of REPL.</summary>
    public void LoadFromFile(string arg)
    {
        var file = Filenames.FromText(Str.Literal(arg));
        var fd = W.Feeds.Begin();
        var sf = W.TextFromFiles.FeedIntoLexer(file, null);
        var wd = W.Feeds.End(fd);
        if (sf is null)
        {
            F.Print("File has failed to open\n");
            return;
        }
        syntaxTree = Syntax.SyntaxTree.New(S);
        Sentences.Break(syntaxTree, wd);

        for (var i = 1; i <= 26; i++)
            kindVars[i] = Kinds.VarConstruction(K, i, null);
        K.KindCheckerMode = Latticework.MatchKindVariablesAsUniversal;

        Syntax.SyntaxTree.Traverse(syntaxTree, Parse);
    }

    /// <summary>The value of a kind variable (upstream's <c>Declarations::kv</c>).</summary>
    public Kind? KindVar(int v) => kindVars[v];

    public void SetKindVar(int v, Kind? k) => kindVars[v] = k;

    private void Parse(ParseNode p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt)
        {
            var wd = Node.GetText(p);
            W.Preform.ParseNtAgainstWordRange(Grammar.DeclarationLine, wd);
        }
    }

    public bool Le(Kind? k1, Kind? k2)
    {
        while (k1 is not null)
        {
            if (Kinds.Eq(k1, k2)) return true;
            k1 = Super(k1);
        }
        return false;
    }

    private Kind? Super(Kind k1)
    {
        foreach (var kr in F.Memory.LoopOver<KindRelationship>())
            if (Kinds.Eq(k1, kr.Sub))
                return kr.Super;
        return null;
    }

    private bool Sometimes(Kind? from)
    {
        while (from is not null)
        {
            if (Kinds.Eq(from, K.KObject)) return true;
            from = Latticework.Super(K, from);
        }
        return false;
    }
}

/// <summary>Upstream's <c>rel</c>: a relationship, which the test tool can only name.</summary>
internal sealed class Rel : Allocated, IVerbMeaningRelation
{
    public TextStream? DebuggingLogName { get; set; }

    public Rel? Reversed { get; set; }
}

/// <summary>Upstream's <c>kind_relationship</c>: a subkind made by a declaration.</summary>
internal sealed class KindRelationship : Allocated
{
    public Kind? Sub;
    public Kind? Super;
}

/// <summary>The grammar of <c>kinds-test</c>'s Declarations section.</summary>
internal sealed class KindsTestGrammar
{
    public KindsTestTool Tool { get; set; } = null!;

    public Nonterminal DeclarationLine { get; private set; } = null!;

    public Nonterminal KindEval { get; private set; } = null!;

    public Nonterminal KindCondition { get; private set; } = null!;

    public void Register(Nonterminals nts)
    {
        nts.RegisterNonterminal("<dividing-sentence>", FailC);
        nts.RegisterNonterminal("<structural-sentence>", FailC);
        nts.RegisterNonterminal("<language-modifying-sentence>", FailC);
        nts.RegisterNonterminal("<comma-divisible-sentence>", FailC);
        DeclarationLine = nts.RegisterNonterminal("<declaration-line>", DeclarationLineC);
        KindEval = nts.RegisterNonterminal("<kind-eval>", KindEvalC);
        KindCondition = nts.RegisterNonterminal("<kind-condition>", KindConditionC);
    }

    private static int FailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        if (r[0] == 0) return Preform.FailNonterminal;
        x = r[0];
        return 1;
    }

    private int DeclarationLineC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var t = Tool;
        var f = t.F;
        var m = t.K;
        switch (r[0])
        {
            case 0:
            case 2:
                {
                    // Kind already exists error
                    var k = (Kind?)rp[1];
                    f.Print("Kind already exists: '%u'\n", k);
                    return Preform.FailNonterminal;
                }
            case 1:
                {
                    // Create new unit
                    var k = Kinds.NewBase(m, DeclarationLine.GetRW(1), m.KValue);
                    KindsBehaviour.ConvertToUnit(m, k);
                    f.Print("'%<W': ok\n", wd);
                    break;
                }
            case 3:
                {
                    // Create new enum
                    var k = Kinds.NewBase(m, DeclarationLine.GetRW(1), m.KValue);
                    KindsBehaviour.ConvertToEnumeration(m, k);
                    f.Print("'%<W': ok\n", wd);
                    break;
                }
            case 4:
                {
                    // Create new base
                    var xk = (Kind?)rp[1];
                    var k = Kinds.NewBase(m, DeclarationLine.GetRW(1), xk);
                    var kr = f.Memory.Create<KindRelationship>();
                    kr.Sub = k;
                    kr.Super = xk;
                    f.Print("'%<W': ok\n", wd);
                    break;
                }
            case 5:
                {
                    // New arithmetic rule
                    var k1 = (Kind?)rp[1];
                    var k2 = (Kind?)rp[2];
                    var k = (Kind?)rp[3];
                    KindsDimensions.MakeUnitDerivation(m, k1, k2, k);
                    f.Print("'%<W': %u\n", wd, k);
                    break;
                }
            case 6:
                {
                    // Set kind variable
                    var kv = (Kind)rp[1]!;
                    var k = (Kind?)rp[2];
                    t.SetKindVar(kv.KindVariableNumber, k);
                    xp = k;
                    f.Print("'%<W': %u\n", wd, k);
                    break;
                }
            case 7:
                {
                    // Show REPL result
                    var k = (Kind?)rp[1];
                    f.Print("'%<W': %u\n", wd, k);
                    break;
                }
            case 8:
                // Show kind condition
                f.Print("'%<W?': %s\n", wd, r[1] != 0 ? "true" : "false");
                break;
            case 9:
                {
                    // Show compatibility
                    var k1 = (Kind?)rp[1];
                    var k2 = (Kind?)rp[2];
                    switch (Kinds.Compatible(m, k1, k2))
                    {
                        case Kinds.NeverMatch: f.Print("'%<W?': never\n", wd); break;
                        case Kinds.AlwaysMatch: f.Print("'%<W?': always\n", wd); break;
                        case Kinds.SometimesMatch: f.Print("'%<W?': sometimes\n", wd); break;
                    }
                    break;
                }
            case 10:
                break;
            case 11:
                // Fail with error
                f.Print("Declaration not understood: '%W'\n", wd);
                return Preform.FailNonterminal;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KindEvalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var m = Tool.K;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], (Kind?)rp[2], KindsDimensions.PlusOperation); break;
            case 2: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], (Kind?)rp[2], KindsDimensions.MinusOperation); break;
            case 3: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], (Kind?)rp[2], KindsDimensions.TimesOperation); break;
            case 4: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], (Kind?)rp[2], KindsDimensions.DivideOperation); break;
            case 5: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], (Kind?)rp[2], KindsDimensions.RemainderOperation); break;
            case 6: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], (Kind?)rp[2], KindsDimensions.ApproximateOperation); break;
            case 7: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], null, KindsDimensions.NegateOperation); break;
            case 8: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], null, KindsDimensions.RootOperation); break;
            case 9: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], null, KindsDimensions.RealRootOperation); break;
            case 10: xp = KindsDimensions.ArithmeticOnKinds(m, (Kind?)rp[1], null, KindsDimensions.CubeRootOperation); break;
            case 11: xp = Latticework.Join(m, (Kind?)rp[1], (Kind?)rp[2]); break;
            case 12: xp = Latticework.Meet(m, (Kind?)rp[1], (Kind?)rp[2]); break;
            case 13:
                {
                    // Extract first term
                    var k = (Kind?)rp[1];
                    switch (Kinds.ArityOfConstructor(k))
                    {
                        case 0: xp = null; break;
                        case 1: xp = Kinds.UnaryConstructionMaterial(k); break;
                        case 2:
                            Kinds.BinaryConstructionMaterial(k, out var kx, out _);
                            xp = kx;
                            break;
                    }
                    break;
                }
            case 14:
                {
                    // Extract second term
                    var k = (Kind?)rp[1];
                    switch (Kinds.ArityOfConstructor(k))
                    {
                        case 0: xp = null; break;
                        case 1: xp = null; break;
                        case 2:
                            Kinds.BinaryConstructionMaterial(k, out _, out var ky);
                            xp = ky;
                            break;
                    }
                    break;
                }
            case 15: xp = Kinds.DereferenceProperties(m, (Kind?)rp[1]); break;
            case 16: xp = Kinds.Weaken(m, (Kind?)rp[1], m.KObject); break;
            case 17: xp = Latticework.Super(m, (Kind?)rp[1]); break;
            case 18:
                {
                    // Substitute
                    var k1 = (Kind?)rp[1];
                    var kv = (Kind)rp[2]!;
                    var k2 = (Kind?)rp[3];
                    var slate = new Kind?[27];
                    slate[kv.KindVariableNumber] = k1;
                    var changed = false;
                    xp = Kinds.Substitute(m, k2, slate, ref changed, false);
                    break;
                }
            case 19: xp = m.KVoid; break;
            case 20: x = r[1]; xp = rp[1]; break;
            case 21: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KindConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var m = Tool.K;
        switch (r[0])
        {
            case 0: x = Kinds.ConformsTo(m, (Kind?)rp[1], (Kind?)rp[2]) ? 1 : 0; break;
            case 1: x = KindsBehaviour.Definite(m, (Kind?)rp[1]) ? 1 : 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
