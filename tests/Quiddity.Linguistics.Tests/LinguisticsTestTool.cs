// Ported from Inform 7: services/linguistics-test/Chapter 1/Program Control.w, Relating.w,
// Banking.w, Diagramming.w and Interpreting.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics.Tests;

/// <summary>
/// Upstream's <c>linguistics-test</c> tool: it reads a vocabulary of nouns, verbs and
/// relationships, then diagrams the sentences of a file, or tests the stock of articles
/// and pronouns.
/// </summary>
internal sealed class LinguisticsTestTool
{
    /// <summary>The syntax setup of <c>linguistics-test</c>.</summary>
    public static SyntaxSetup SyntaxSetup { get; } = new()
    {
        NoDefinedNtValues = 30,
        NoDefinedNcatValues = 5,
        NoDefinedAnnotValues = 20,
        EvenMoreNodeMetadataSetup = Diagrams.Setup,
        EvenMoreParentagePermissions = Diagrams.ParentagePermission,
        EvenMoreAnnotationPermissions = s => Diagrams.Permissions(s, 9),
    };

    private LinguisticsTestTool(FoundationModule f, WordsModule w, InflectionsModule i, SyntaxModule s,
        LexiconModule lex, LinguisticsModule m, LinguisticsTestGrammar g)
    {
        F = f;
        W = w;
        I = i;
        S = s;
        Lex = lex;
        M = m;
        Grammar = g;
        g.Tool = this;
        m.VerbMeaningReversal = r => ((Rel)r).Reversed;
        m.TracingCallback = TraceParsing;
        m.AllowVerbInAssertions = (vc, tense, sense, person) => true;
    }

    public FoundationModule F { get; }

    public WordsModule W { get; }

    public InflectionsModule I { get; }

    public SyntaxModule S { get; }

    public LexiconModule Lex { get; }

    public LinguisticsModule M { get; }

    public LinguisticsTestGrammar Grammar { get; }

    /// <summary>Starts the modules as upstream's <c>main</c> does.</summary>
    public static LinguisticsTestTool Start(TextStream stdOut, TextStream stdErr)
    {
        var f = new FoundationModule(stdOut, stdErr, new ToolIdentity("linguistics-test", "linguistics-test", "", "", ""));
        var inflectionsNts = new InflectionsNonterminals();
        var syntaxNts = new SyntaxNonterminals();
        var linguisticsNts = new LinguisticsNonterminals();
        var grammar = new LinguisticsTestGrammar();
        var w = new WordsModule(f, inflectionsNts.Register, syntaxNts.Register, linguisticsNts.Register, grammar.Register);
        var i = new InflectionsModule(w, inflectionsNts);
        var s = new SyntaxModule(w, syntaxNts, SyntaxSetup);
        var lex = new LexiconModule(s, linguisticsNts, 8);
        var m = new LinguisticsModule(lex, i, linguisticsNts, 9);
        return new LinguisticsTestTool(f, w, i, s, lex, m, grammar);
    }

    /// <summary>Loads the grammar, as upstream's <c>main</c> does from <c>Tangled/Syntax.preform</c>.</summary>
    public void Load(string syntaxPreform) => W.LoadPreform.Load(Filenames.FromText(Str.Literal(syntaxPreform)), null);

    // ------------------------------------------------------------------------
    // Program Control

    public const int TestDiagrams = 1;
    public const int RawDiagrams = 2;
    public const int TraceDiagrams = 3;
    public const int ViabilityDiagrams = 4;
    public const int Surgery = 5;
    public const int Vocabulary = 6;
    public const int TestArticles = 7;
    public const int TestPronouns = 8;

    /// <summary>Upstream's <c>trace_diagrams_mode</c>.</summary>
    public bool TraceDiagramsMode { get; set; }
    private bool viabilityDiagramsMode;
    private bool surgeryMode;

    private bool TraceParsing(int a)
    {
        if (TraceDiagramsMode) return true;
        if (a == VerbPhrases.ViabilityVpTrace) return viabilityDiagramsMode;
        if (a == VerbPhrases.SurgeryVpTrace) return surgeryMode;
        return false;
    }

    /// <summary>Upstream's <c>Main::respond</c>, for the switch <paramref name="id"/> with argument <paramref name="arg"/>.</summary>
    public void Respond(int id, string arg)
    {
        var saveDL = F.DebugLog;
        F.DebugLog = F.StdOut;
        Streams.EnableDebugging(F.DebugLog);
        switch (id)
        {
            case Vocabulary: LoadFromFile(arg); break;
            case TraceDiagrams:
                TraceDiagramsMode = true;
                TestDiagramsIn(arg, true);
                break;
            case ViabilityDiagrams:
                viabilityDiagramsMode = true;
                TestDiagramsIn(arg, true);
                break;
            case Surgery:
                surgeryMode = true;
                TestDiagramsIn(arg, true);
                break;
            case RawDiagrams:
                Interpret(TestDiagramsIn(arg, true));
                break;
            case TestDiagrams:
                Interpret(TestDiagramsIn(arg, false));
                break;
            case TestArticles:
                Articles.CreateSmallWordSets(M);
                Articles.Test(M, F.StdOut);
                break;
            case TestPronouns:
                Pronouns.CreateSmallWordSets(M);
                Pronouns.Test(M, F.StdOut);
                break;
        }
        F.DebugLog = saveDL;
    }

    // ------------------------------------------------------------------------
    // Relating

    /// <summary>Upstream's <c>Relating::new</c>: makes a relation and its reversal.</summary>
    public Rel NewRel(Wording wd)
    {
        var name = Str.New();
        F.WriteTo(name, "%W", wd);
        var r = F.Memory.Create<Rel>();
        var rr = F.Memory.Create<Rel>();
        r.DebuggingLogName = Str.Duplicate(name);
        F.WriteTo(name, "-reversed");
        rr.DebuggingLogName = Str.Duplicate(name);
        r.Reversed = rr;
        rr.Reversed = r;
        if (M.VerbMeaningEquality is null) M.VerbMeaningEquality = r;
        else if (M.VerbMeaningPossession is null) M.VerbMeaningPossession = r;
        return r;
    }

    /// <summary>Upstream's <c>Relating::find</c>.</summary>
    public Rel? FindRel(Wording wd)
    {
        var name = Str.New();
        F.WriteTo(name, "%W", wd);
        foreach (var t in F.Memory.LoopOver<Rel>())
            if (Str.EqInsensitive(t.DebuggingLogName, name))
                return t;
        return null;
    }

    // ------------------------------------------------------------------------
    // Banking

    /// <summary>Upstream's <c>Banking::load_from_file</c>.</summary>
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
        var tree = Syntax.SyntaxTree.New(S);
        Sentences.Break(tree, wd);
        Syntax.SyntaxTree.Traverse(tree, BankingParse);
    }

    private void BankingParse(ParseNode p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt)
        {
            var wd = Node.GetText(p);
            if (W.Preform.ParseNtAgainstWordRange(Grammar.VocabularyLine, wd) == 0)
                F.Errors.Nowhere("vocabulary line not understood");
        }
    }

    // ------------------------------------------------------------------------
    // Diagramming

    private ParseNodeTree? syntaxTree;

    /// <summary>Upstream's <c>Diagramming::test_diagrams</c>.</summary>
    public ParseNodeTree? TestDiagramsIn(string arg, bool raw)
    {
        syntaxTree = Syntax.SyntaxTree.New(S);
        var file = Filenames.FromText(Str.Literal(arg));
        var fd = W.Feeds.Begin();
        var sf = W.TextFromFiles.FeedIntoLexer(file, null);
        var wd = W.Feeds.End(fd);
        if (sf is null)
        {
            F.Print("File has failed to open\n");
            return null;
        }
        Sentences.Break(syntaxTree, wd);
        Syntax.SyntaxTree.Traverse(syntaxTree, Diagram);
        if (!raw) ParseNounPhrases(syntaxTree.RootNode);
        return syntaxTree;
    }

    private void Diagram(ParseNode p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt)
        {
            var wd = Node.GetText(p);
            if (W.Preform.ParseNtAgainstWordRange(M.Nonterminals.Sentence, wd) != 0)
            {
                var n = (ParseNode?)W.Nonterminals.MostRecentResultP;
                switch (Annotations.ReadInt(p, M.Annot.LinguisticErrorHereAnnot))
                {
                    case Diagrams.TwoLikelihoodsLinError:
                        F.Errors.Nowhere("sentence has two certainties");
                        break;
                    default:
                        Syntax.SyntaxTree.Graft(syntaxTree!, n, p);
                        break;
                }
            }
            else
            {
                F.Errors.Nowhere("sentence has no primary verb");
            }
        }
    }

    private void ParseNounPhrases(ParseNode? p)
    {
        for (; p is not null; p = p.Next)
        {
            if (Node.GetType(p) == Diagrams.UnparsedNounNt) Nouns.Recognise(M, p);
            ParseNounPhrases(p.Down);
        }
    }

    // ------------------------------------------------------------------------
    // Interpreting

    private int sentenceCounter = 1;

    /// <summary>Upstream's <c>Interpreting::go</c>.</summary>
    public void Interpret(ParseNodeTree? tree) => Syntax.SyntaxTree.Traverse(tree!, InterpretDiagram);

    private void InterpretDiagram(ParseNode p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt)
        {
            F.Log("(%d) %W\n\n", sentenceCounter++, Node.GetText(p));
            Node.LogSubtree(S, F.DebugLog, p);
            F.Log("\n");
        }
    }
}

/// <summary>Upstream's <c>rel</c>: a relationship, which the test tool can only name.</summary>
internal sealed class Rel : Allocated, IVerbMeaningRelation
{
    public TextStream? DebuggingLogName { get; set; }

    public Rel? Reversed;
}

/// <summary>The grammar of <c>linguistics-test</c>'s Banking section.</summary>
internal sealed class LinguisticsTestGrammar
{
    public LinguisticsTestTool Tool { get; set; } = null!;

    public Nonterminal VocabularyLine { get; private set; } = null!;

    public void Register(Nonterminals nts)
    {
        nts.RegisterNonterminal("<dividing-sentence>", FailC);
        nts.RegisterNonterminal("<structural-sentence>", FailC);
        nts.RegisterNonterminal("<language-modifying-sentence>", FailC);
        nts.RegisterNonterminal("<comma-divisible-sentence>", FailC);
        VocabularyLine = nts.RegisterNonterminal("<vocabulary-line>", VocabularyLineC);
        nts.RegisterNonterminal("<gender>", GenderC);
        nts.InternalNonterminal("<meaning>", MeaningR, 1, 1);
        nts.InternalNonterminal("<special-meaning>", SpecialMeaningR, 1, 1);
        nts.InternalNonterminal("<existing-verb>", ExistingVerbR, 1, LengthExtremes.InfiniteWordCount);
    }

    private static int FailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        if (r[0] == 0) return Preform.FailNonterminal;
        x = r[0];
        return 1;
    }

    private static int GenderC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0: x = Lcon.NeuterGender; break;
            case 1: x = Lcon.MasculineGender; break;
            case 2: x = Lcon.FeminineGender; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MeaningR(Wording wd, ref int x, ref object? xp)
    {
        var r = Tool.FindRel(wd);
        if (r is not null)
        {
            xp = r;
            return 1;
        }
        return 0;
    }

    private int SpecialMeaningR(Wording wd, ref int x, ref object? xp)
    {
        var smh = SpecialMeanings.FindFromWording(Tool.M, wd);
        if (smh is not null)
        {
            xp = smh;
            return 1;
        }
        return 0;
    }

    private int ExistingVerbR(Wording wd, ref int x, ref object? xp)
    {
        var t = Tool;
        foreach (var v in t.F.Memory.LoopOver<Verb>())
            if (t.W.WordAssemblages.CompareWithWording(v.Conjugation!.Infinitive, wd))
            {
                xp = v;
                return 1;
            }
        return 0;
    }

    private int VocabularyLineC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var t = Tool;
        var m = t.M;
        switch (r[0])
        {
            case 0:
                t.NewRel(fw[1]);
                break;
            case 1:
                {
                    var n = Str.New();
                    t.F.WriteTo(n, "%W", fw[1]);
                    SpecialMeanings.Declare(m, null, n, 0);
                    break;
                }
            case 2:
            case 3:
                {
                    var vc = Conjugation.Conjugate(t.I, t.W.WordAssemblages.FromWording(fw[1]), DefaultLanguage.Get(t.I, null));
                    var v = Verbs.NewVerb(m, vc, r[0] == 2);
                    vc.VcConjugates = v;
                    VerbUsages.RegisterAllUsagesOfVerb(m, v, false, r[1], null);
                    break;
                }
            case 4:
                Verbs.AddForm(m, (Verb)rp[1]!, null, null, VerbMeanings.Regular(m, (Rel?)rp[2]), Verbs.SvoFsBit);
                break;
            case 5:
                {
                    var prep = Prepositions.Make(m, t.W.WordAssemblages.FromWording(fw[1]), false, null);
                    Verbs.AddForm(m, (Verb)rp[1]!, prep, null, VerbMeanings.Regular(m, (Rel?)rp[2]), Verbs.SvoFsBit);
                    break;
                }
            case 6:
                Verbs.AddForm(m, (Verb)rp[1]!, null, null, VerbMeanings.Special(m, (SpecialMeaningHolder?)rp[2]), Verbs.VoFsBit);
                break;
            case 7:
                Verbs.AddForm(m, (Verb)rp[1]!, null, null, VerbMeanings.Special(m, (SpecialMeaningHolder?)rp[2]), Verbs.SvoFsBit);
                break;
            case 8:
                {
                    var prep = Prepositions.Make(m, t.W.WordAssemblages.FromWording(fw[1]), false, null);
                    Verbs.AddForm(m, (Verb)rp[1]!, prep, null, VerbMeanings.Special(m, (SpecialMeaningHolder?)rp[2]), Verbs.SvoFsBit);
                    break;
                }
            case 9:
                {
                    var prep = Prepositions.Make(m, t.W.WordAssemblages.FromWording(fw[1]), false, null);
                    Verbs.AddForm(m, (Verb)rp[1]!, null, prep, VerbMeanings.Special(m, (SpecialMeaningHolder?)rp[2]), Verbs.VooFsBit);
                    break;
                }
            case 10:
                {
                    var prep1 = Prepositions.Make(m, t.W.WordAssemblages.FromWording(fw[1]), false, null);
                    var prep2 = Prepositions.Make(m, t.W.WordAssemblages.FromWording(fw[2]), false, null);
                    Verbs.AddForm(m, (Verb)rp[1]!, prep1, prep2, VerbMeanings.Special(m, (SpecialMeaningHolder?)rp[2]), Verbs.VooFsBit);
                    break;
                }
            case 11:
                Nouns.NewCommonNoun(m, fw[1], r[1], Nouns.AddToLexiconNtopt + Nouns.WithPluralFormsNtopt,
                    LexiconModule.NounMC, null, DefaultLanguage.Get(t.I, null));
                break;
            case 12:
                Nouns.NewProperNoun(m, fw[1], r[1], Nouns.AddToLexiconNtopt + Nouns.WithPluralFormsNtopt,
                    LexiconModule.NounMC, null, DefaultLanguage.Get(t.I, null));
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
