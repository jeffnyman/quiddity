// Ported from Inform 7: services/calculus-test/Chapter 1/Program Control.w and Declarations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Kinds;
using Quiddity.Lexicon;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Calculus.Tests;

/// <summary>
/// Upstream's <c>calculus-test</c> tool: it loads kind definitions from Neptune files, then
/// reads a file of declarations and expressions about propositions, a sort of REPL.
/// </summary>
internal sealed class CalculusTestTool
{
    /// <summary>The syntax setup of <c>calculus-test</c>.</summary>
    public static SyntaxSetup SyntaxSetup { get; } = new()
    {
        NoDefinedNtValues = 30,
        NoDefinedNcatValues = 5,
        NoDefinedAnnotValues = 21,
        EvenMoreNodeMetadataSetup = Diagrams.Setup,
        EvenMoreParentagePermissions = Diagrams.ParentagePermission,
        EvenMoreAnnotationPermissions = s => Diagrams.Permissions(s, 9),
    };

    /// <summary>Upstream's <c>subject_term_ANNOT</c> in <c>calculus-test</c>.</summary>
    public const int SubjectTermAnnot = 21;

    private CalculusTestTool(FoundationModule f, WordsModule w, SyntaxModule s, LexiconModule lex, InflectionsModule i,
        LinguisticsModule l, KindsModule k, CalculusModule c, CalculusTestGrammar g)
    {
        F = f;
        W = w;
        S = s;
        Lex = lex;
        I = i;
        L = l;
        K = k;
        C = c;
        Grammar = g;
        g.Tool = this;
        // Program Control
        s.DivideAtColon = _ => false;
        c.TermDomainWording = _ => Wordings.EmptyWording;
        c.TermDomainFromKind = kind => kind;
        c.TermDomainToKind = d => (Kind?)d;
        c.ValueToKind = _ => k.KNumber;
        c.RvalueToKind = _ => k.KNumber;
        c.ValueToRelation = _ => null;
        c.NpIsDescriptive = _ => false;
        c.NpToProposition = _ => null;
        c.RelationNames = g.RelationNames;
        c.EqualityRelationName = 0;
        c.PossessionRelationName = 2;
        c.EmptyRelationName = 3;
    }

    public FoundationModule F { get; }

    public WordsModule W { get; }

    public SyntaxModule S { get; }

    public LexiconModule Lex { get; }

    public InflectionsModule I { get; }

    public LinguisticsModule L { get; }

    public KindsModule K { get; }

    public CalculusModule C { get; }

    public CalculusTestGrammar Grammar { get; }

    /// <summary>Starts the modules as upstream's <c>main</c> does.</summary>
    public static CalculusTestTool Start(TextStream stdOut, TextStream stdErr)
    {
        var f = new FoundationModule(stdOut, stdErr, new ToolIdentity("calculus-test", "calculus-test", "", "", ""));
        var syntaxNts = new SyntaxNonterminals();
        var inflectionsNts = new InflectionsNonterminals();
        var linguisticsNts = new LinguisticsNonterminals();
        var kindsNts = new KindsNonterminals();
        var calculusNts = new CalculusNonterminals();
        var grammar = new CalculusTestGrammar();
        var w = new WordsModule(f, syntaxNts.Register, inflectionsNts.Register, linguisticsNts.Register,
            kindsNts.Register, calculusNts.Register, grammar.Register);
        var s = new SyntaxModule(w, syntaxNts, SyntaxSetup);
        var lex = new LexiconModule(s, linguisticsNts, 8, 6);
        var i = new InflectionsModule(w, inflectionsNts, 8);
        var l = new LinguisticsModule(lex, i, linguisticsNts, 9);
        var k = new KindsModule(l, kindsNts);
        var c = new CalculusModule(k, calculusNts, SubjectTermAnnot);
        return new CalculusTestTool(f, w, s, lex, i, l, k, c, grammar);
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

    /// <summary>Upstream's <c>test_err</c>.</summary>
    public TextStream? TestErr { get; private set; }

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
        BinaryPredicateFamilies.FirstStock(C);
        TestErr = Str.New();
        Syntax.SyntaxTree.Traverse(syntaxTree, Parse);
    }

    private void Parse(ParseNode p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt)
        {
            var wd = Node.GetText(p);
            W.Preform.ParseNtAgainstWordRange(Grammar.DeclarationLine, wd);
        }
    }

    private BpFamily? testBpFamily;
    private UpFamily? testUpFamily;

    /// <summary>Upstream's <c>test_bp_family</c>, made when the first binary predicate is declared.</summary>
    public BpFamily? TestBpFamily => testBpFamily;

    /// <summary>Upstream's <c>test_up_family</c>, made when the first unary predicate is declared.</summary>
    public UpFamily? TestUpFamily => testUpFamily;

    /// <summary>Upstream's <c>Declarations::new_unary</c>.</summary>
    public void NewUnary(Wording wd, Kind? k0)
    {
        if (testUpFamily is null)
        {
            testUpFamily = UnaryPredicateFamilies.New(C);
            testUpFamily.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)LogUnary);
        }
        var nup = F.Memory.Create<NamedUnaryPredicate>();
        nup.Up = UnaryPredicates.New(testUpFamily);
        nup.Up.AssertKind = k0;
        nup.Up.CallingName = wd;
        nup.Name = wd;
    }

    /// <summary>Upstream's <c>Declarations::new</c>: a new binary predicate with optional functions.</summary>
    public void New(Wording wd, Kind? k0, Wording f0, Kind? k1, Wording f1)
    {
        testBpFamily ??= BinaryPredicateFamilies.New(C);
        var t0 = BPTerms.New(C.TermDomainFromKind!(k0));
        var t1 = BPTerms.New(C.TermDomainFromKind!(k1));
        var s = Str.New();
        F.WriteTo(s, "%W", wd);
        var bp = BinaryPredicates.MakePair(C, testBpFamily, t0, t1, s, null, null,
            Schemas.New(C, "%S(*1, *2)", s), W.WordAssemblages.FromWording(wd));
        var f0n = Str.New();
        var f1n = Str.New();
        F.WriteTo(f0n, "%W", f0);
        F.WriteTo(f1n, "%W", f1);
        if (Str.Ne(f0n, Str.Literal("none")))
        {
            var nf = F.Memory.Create<NamedFunction>();
            nf.Bp = bp;
            nf.Name = f0;
            nf.Side = 1;
            BPTerms.SetFunction(ref bp.TermDetails[0], Schemas.New(C, "%S(*1)", f0n));
        }
        if (Str.Ne(f1n, Str.Literal("none")))
        {
            var nf = F.Memory.Create<NamedFunction>();
            nf.Bp = bp;
            nf.Name = f1;
            nf.Side = 0;
            BPTerms.SetFunction(ref bp.TermDetails[1], Schemas.New(C, "%S(*1)", f1n));
        }
    }

    private int stashed;

    /// <summary>Upstream's <c>Declarations::stash</c>: a term kept for the rest of the run.</summary>
    public PcalcTermBox Stash(PcalcTerm t)
    {
        if (stashed == 1000) F.Errors.InternalError("too many terms in test case");
        stashed++;
        return new PcalcTermBox(t);
    }

    public ParseNode? NumberToValue(Wording wd, int n) => Diagrams.NewUnparsedNoun(L, wd);

    private void LogUnary(UpFamily self, TextStream? output, UnaryPredicate up) => F.WriteTo(output, "%W", up.CallingName);
}

/// <summary>Upstream's <c>repl_var</c>.</summary>
internal sealed class ReplVar : Allocated
{
    public Wording Name;
    public PcalcProp? Val;
}

/// <summary>Upstream's <c>named_function</c>.</summary>
internal sealed class NamedFunction : Allocated
{
    public Wording Name;
    public BinaryPredicate? Bp;
    public int Side;
}

/// <summary>Upstream's <c>named_unary_predicate</c>.</summary>
internal sealed class NamedUnaryPredicate : Allocated
{
    public Wording Name;
    public UnaryPredicate? Up;
}

/// <summary>The grammar of <c>calculus-test</c>'s Program Control and Declarations sections.</summary>
internal sealed class CalculusTestGrammar
{
    public CalculusTestTool Tool { get; set; } = null!;

    public Nonterminal RelationNames { get; private set; } = null!;

    public Nonterminal DeclarationLine { get; private set; } = null!;

    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        RelationNames = nts.RegisterNonterminal("<relation-names>", BasicNonterminals.PassProductionNumber);
        nts.RegisterNonterminal("<dividing-sentence>", FailC);
        nts.RegisterNonterminal("<structural-sentence>", FailC);
        nts.RegisterNonterminal("<language-modifying-sentence>", FailC);
        nts.RegisterNonterminal("<comma-divisible-sentence>", FailC);
        nts.InternalNonterminal("<new-repl-variable>", NewReplVariableR, 1, Inf);
        nts.InternalNonterminal("<repl-variable>", ReplVariableR, 1, Inf);
        nts.InternalNonterminal("<named-function>", NamedFunctionR, 1, Inf);
        nts.InternalNonterminal("<unary-name>", UnaryNameR, 1, Inf);
        DeclarationLine = nts.RegisterNonterminal("<declaration-line>", DeclarationLineC);
        nts.RegisterNonterminal("<evaluation>", EvaluationC);
        nts.RegisterNonterminal("<test>", TestC);
        nts.RegisterNonterminal("<proposition>", PropositionC);
        nts.RegisterNonterminal("<atoms>", AtomsC);
        nts.RegisterNonterminal("<atomic-proposition>", AtomicPropositionC);
        nts.RegisterNonterminal("<term>", TermC);
        nts.RegisterNonterminal("<quantification>", QuantificationC);
        nts.RegisterNonterminal("<quantifier>", QuantifierC);
        nts.RegisterNonterminal("<pcvar>", PcvarC);
    }

    private static int FailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        if (r[0] == 0) return Preform.FailNonterminal;
        x = r[0];
        return 1;
    }

    private int NewReplVariableR(Wording wd, ref int x, ref object? xp)
    {
        var t = Tool;
        foreach (var rv in t.F.Memory.LoopOver<ReplVar>())
            if (t.W.Wordings.Match(rv.Name, wd))
            {
                xp = rv;
                return 1;
            }
        var nrv = t.F.Memory.Create<ReplVar>();
        nrv.Val = null;
        nrv.Name = wd;
        xp = nrv;
        return 1;
    }

    private int ReplVariableR(Wording wd, ref int x, ref object? xp)
    {
        var t = Tool;
        foreach (var rv in t.F.Memory.LoopOver<ReplVar>())
            if (t.W.Wordings.Match(rv.Name, wd))
            {
                xp = rv;
                return 1;
            }
        return 0;
    }

    private int NamedFunctionR(Wording wd, ref int x, ref object? xp)
    {
        var t = Tool;
        foreach (var nf in t.F.Memory.LoopOver<NamedFunction>())
            if (t.W.Wordings.Match(nf.Name, wd))
            {
                xp = nf;
                return 1;
            }
        return 0;
    }

    private int UnaryNameR(Wording wd, ref int x, ref object? xp)
    {
        var t = Tool;
        foreach (var nup in t.F.Memory.LoopOver<NamedUnaryPredicate>())
            if (t.W.Wordings.Match(nup.Name, wd))
            {
                xp = nup.Up;
                return 1;
            }
        return 0;
    }

    private int DeclarationLineC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var t = Tool;
        var f = t.F;
        var c = t.C;
        switch (r[0])
        {
            case 0:
                // Create new unary
                t.NewUnary(DeclarationLine.GetRW(1), t.K.KNumber);
                f.Print("'%<W': ok\n", wd);
                break;
            case 1:
                // Create new binary
                t.New(DeclarationLine.GetRW(1), t.K.KNumber, DeclarationLine.GetRW(2), t.K.KNumber, DeclarationLine.GetRW(3));
                f.Print("'%<W': ok\n", wd);
                break;
            case 2:
                {
                    // Set REPL var
                    var p = (PcalcProp?)rp[2];
                    var rv = (ReplVar)rp[1]!;
                    rv.Val = p;
                    f.Print("'%<W': %W set to ", wd, rv.Name);
                    Propositions.Write(c, f.StdOut, p);
                    f.Print("\n");
                    break;
                }
            case 3:
                {
                    // Show term
                    var tm = (PcalcTermBox?)rp[1];
                    f.Print("'%<W': ", wd);
                    Terms.Write(c, f.StdOut, tm);
                    f.Print("\n");
                    break;
                }
            case 4:
                {
                    // Show const underlying
                    var tm = (PcalcTermBox)rp[1]!;
                    f.Print("'%<W': ", wd);
                    var val = Terms.ConstantUnderlying(tm.Term);
                    if (val is null) f.Print("--"); else f.Print("'%W'", Node.GetText(val));
                    f.Print("\n");
                    break;
                }
            case 5:
                {
                    // Show var underlying
                    var tm = (PcalcTermBox)rp[1]!;
                    f.Print("'%<W': ", wd);
                    var v = Terms.VariableUnderlying(tm.Term);
                    if (v < 0) f.Print("--"); else f.Print("%c", (int)Terms.PcalcVars[v]);
                    f.Print("\n");
                    break;
                }
            case 6:
                {
                    // Show var unused
                    var p = (PcalcProp?)rp[1];
                    f.Print("'%<W': ", wd);
                    var v = Binding.FindUnused(c, p);
                    if (v < 0) f.Print("--"); else f.Print("%c", (int)Terms.PcalcVars[v]);
                    f.Print("\n");
                    break;
                }
            case 7:
                {
                    // Show variable status
                    var varStates = new int[26];
                    var err = Str.New();
                    var happy = Binding.DetermineStatus(c, (PcalcProp?)rp[1], varStates, err);
                    f.Print("'%<W':", wd);
                    if (happy)
                    {
                        f.Print(" valid:");
                        for (var v = 0; v < 26; v++)
                        {
                            if (varStates[v] == Binding.FreeVst) f.Print(" %c free", (int)Terms.PcalcVars[v]);
                            if (varStates[v] == Binding.BoundVst) f.Print(" %c bound", (int)Terms.PcalcVars[v]);
                        }
                    }
                    else
                    {
                        f.Print(" invalid: %S", err);
                    }
                    f.Print("\n");
                    break;
                }
            case 8:
                {
                    // Show result
                    var p = (PcalcProp?)rp[1];
                    f.Print("'%<W': ", wd);
                    Propositions.Write(c, f.StdOut, p);
                    f.Print("\n");
                    break;
                }
            case 9:
                // Show result of test
                f.Print("'%<W': ", wd);
                if (r[1] != 0) f.Print("true");
                else
                {
                    f.Print("false");
                    if (Str.Len(t.TestErr) > 0) f.Print(" - %S", t.TestErr);
                }
                Str.Clear(t.TestErr);
                f.Print("\n");
                break;
            case 10:
                // Fail with error
                f.Print("Declaration not understood: '%W'\n", wd);
                return Preform.FailNonterminal;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int EvaluationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var t = Tool;
        var c = t.C;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = Propositions.Concatenate(c, (PcalcProp?)rp[1], (PcalcProp?)rp[2]); break;
            case 2: xp = Propositions.Conjoin(c, (PcalcProp?)rp[1], (PcalcProp?)rp[2]); break;
            case 3: xp = Propositions.Copy(c, (PcalcProp?)rp[1]); break;
            case 4: xp = Propositions.Negate(c, (PcalcProp?)rp[1]); break;
            case 5: xp = Propositions.Unnegate(c, (PcalcProp?)rp[1]); break;
            case 6: xp = Binding.Renumber(c, (PcalcProp?)rp[1], (PcalcTermBox?)null); break;
            case 7: xp = Binding.BindExistential(c, (PcalcProp?)rp[1], (PcalcTermBox?)null); break;
            case 8:
                {
                    // Substitution
                    var v = (PcalcTermBox)rp[1]!;
                    var tm = (PcalcTermBox)rp[2]!;
                    var p = (PcalcProp?)rp[3];
                    var bogus1 = false;
                    var bogus2 = false;
                    xp = Binding.SubstituteTerm(c, p, v.Term.Variable, tm.Term, false, ref bogus1, ref bogus2);
                    break;
                }
            case 9:
                {
                    // Insert
                    var p = (PcalcProp?)rp[3];
                    PcalcProp? pos = null;
                    for (var i = 0; i < r[2]; i++) pos = pos is null ? p : pos.Next;
                    xp = Propositions.InsertAtom(c, p, pos, (PcalcProp)rp[1]!);
                    break;
                }
            case 10:
                {
                    // Delete
                    var p = (PcalcProp?)rp[2];
                    PcalcProp? pos = null;
                    for (var i = 0; i < r[1]; i++) pos = pos is null ? p : pos.Next;
                    xp = Propositions.DeleteAtom(c, p, pos);
                    break;
                }
            case 11: xp = Propositions.TrimUniversalQuantifier(c, (PcalcProp?)rp[1]); break;
            case 12: xp = Propositions.RemoveFinalCloseDomain(c, (PcalcProp?)rp[1], out _); break;
            case 13: xp = Propositions.Copy(c, ((ReplVar)rp[1]!).Val); break;
            case 14: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TestC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var t = Tool;
        var c = t.C;
        switch (r[0])
        {
            case 0: x = Propositions.IsSyntacticallyValid(c, (PcalcProp?)rp[1], t.TestErr) ? 1 : 0; break;
            case 1: x = Binding.IsWellFormed(c, (PcalcProp?)rp[1], t.TestErr) ? 1 : 0; break;
            case 2: x = Propositions.IsComplex(c, (PcalcProp?)rp[1]) ? 1 : 0; break;
            case 3: x = Propositions.ContainsBinaryPredicate((PcalcProp?)rp[1]) ? 1 : 0; break;
            case 4: x = Propositions.ContainsQuantifier((PcalcProp?)rp[1]) ? 1 : 0; break;
            case 5: x = Propositions.IsAGroup(c, (PcalcProp?)rp[1], Atoms.NegationOpenAtom) ? 1 : 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int PropositionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AtomsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var c = Tool.C;
        switch (r[0])
        {
            case 0: xp = Propositions.Concatenate(c, (PcalcProp?)rp[1], (PcalcProp?)rp[2]); break;
            case 1: xp = Propositions.QuantifyUsing(c, (PcalcProp?)rp[1], (PcalcProp?)rp[2], (PcalcProp?)rp[3]); break;
            case 2: xp = Propositions.Negate(c, (PcalcProp?)rp[1]); break;
            case 3: xp = Propositions.Concatenate(c, (PcalcProp?)rp[1], (PcalcProp?)rp[2]); break;
            case 4: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AtomicPropositionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var c = Tool.C;
        switch (r[0])
        {
            case 0: xp = Atoms.UnaryPredicateNew((UnaryPredicate?)rp[1], ((PcalcTermBox)rp[2]!).Term); break;
            case 1: xp = Atoms.BinaryPredicateNew(c.REquality, ((PcalcTermBox)rp[1]!).Term, ((PcalcTermBox)rp[2]!).Term); break;
            case 2: xp = Atoms.BinaryPredicateNew((BinaryPredicate?)rp[1], ((PcalcTermBox)rp[2]!).Term, ((PcalcTermBox)rp[3]!).Term); break;
            case 3: xp = KindPredicates.NewAtom(c, (Kind?)rp[1], ((PcalcTermBox)rp[2]!).Term); break;
            case 4: xp = Atoms.New(Atoms.NegationOpenAtom); break;
            case 5: xp = Atoms.New(Atoms.NegationCloseAtom); break;
            case 6: xp = Atoms.New(Atoms.DomainOpenAtom); break;
            case 7: xp = Atoms.New(Atoms.DomainCloseAtom); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TermC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var t = Tool;
        var c = t.C;
        switch (r[0])
        {
            case 0: xp = t.Stash(Terms.NewVariable(c, r[1])); break;
            case 1: xp = t.Stash(Terms.NewConstant(t.NumberToValue(wd, r[1]))); break;
            case 2:
                {
                    var nf = (NamedFunction)rp[1]!;
                    xp = t.Stash(Terms.NewFunction(c, nf.Bp, ((PcalcTermBox)rp[2]!).Term, nf.Side));
                    break;
                }
            case 3: xp = t.Stash(Propositions.GetFirstCitedTerm(c, (PcalcProp?)rp[1])); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int QuantificationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var c = Tool.C;
        switch (r[0])
        {
            case 0: xp = Atoms.QuantifierNew(c, (Quantifier?)rp[1], r[2], r[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int QuantifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        var l = Tool.L;
        switch (r[0])
        {
            case 0: x = 0; xp = l.ForAllQuantifier; break;
            case 1: x = 0; xp = l.NotForAllQuantifier; break;
            case 2: x = 0; xp = l.ExistsQuantifier; break;
            case 3: x = 0; xp = l.NotExistsQuantifier; break;
            case 4: x = r[1]; xp = l.AllButQuantifier; break;
            case 5: x = r[1]; xp = l.NotAllButQuantifier; break;
            case 6: x = r[1]; xp = l.AlmostAllQuantifier; break;
            case 7: x = r[1]; xp = l.AlmostNoQuantifier; break;
            case 8: x = r[1]; xp = l.MostQuantifier; break;
            case 9: x = r[1]; xp = l.UnderHalfQuantifier; break;
            case 10: x = r[1]; xp = l.AtLeastQuantifier; break;
            case 11: x = r[1]; xp = l.AtMostQuantifier; break;
            case 12: x = r[1]; xp = l.ExactlyQuantifier; break;
            case 13: x = r[1]; xp = l.LessThanQuantifier; break;
            case 14: x = r[1]; xp = l.MoreThanQuantifier; break;
            case 15: x = r[1]; xp = l.OtherThanQuantifier; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int PcvarC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording wd)
    {
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 1; break;
            case 2: x = 2; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
