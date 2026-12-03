using System.Text;
using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Kinds;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Calculus.Tests;

/// <summary>
/// Makes the calls of <c>Data/calculus-probe.c</c>, a probe compiled with the reference
/// build's <c>calculus-test</c>, and compares the output with its transcript
/// (<c>Data/calculus-oracle.txt</c>): the inspection, binding, substitution, ungrouping,
/// simplification and type-checking of the propositions set up by <c>Data/probe-input.txt</c>;
/// atoms and terms; the conversion of sentence trees into propositions; schemas; and the
/// logging and description of binary predicates.
/// </summary>
public sealed class CalculusProbeTests
{
    private static readonly string DataDir = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "calculus-test");

    private readonly CalculusTestTool tool;
    private readonly FoundationModule f;
    private readonly CalculusModule c;
    private readonly KindsModule k;
    private readonly LinguisticsModule l;
    private readonly TextStream output;

    public CalculusProbeTests()
    {
        // The probe's standard output is unbuffered, so its output and errors interleave.
        output = Streams.NewInMemory();
        tool = CalculusTestTool.Start(output, output);
        f = tool.F;
        c = tool.C;
        k = tool.K;
        l = tool.L;
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        tool.Load(CalculusTestCases.Slashed(Path.Combine(Root, "Syntax.preform")));
        f.DebugLog = f.StdOut;
        Streams.EnableDebugging(f.DebugLog);
        foreach (var file in CalculusTestCases.RecipeNeptuneFiles)
            NeptuneFiles.Load(k, Filenames.FromText(Str.Literal(
                CalculusTestCases.Slashed(Path.Combine(CalculusTestCases.BasicInformKitKinds, file)))));
        tool.LoadFromFile(CalculusTestCases.Slashed(Path.Combine(DataDir, "probe-input.txt")));
        try
        {
            Probe();
        }
        catch (FatalErrorException)
        {
        }
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDir, "calculus-oracle.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
        Assert.Equal(expected, actual);
    }

    private Wording Fed(string s) => tool.W.Feeds.FeedText(Str.Literal(s));

    private static PcalcTermBox Box(PcalcTerm t) => new(t);

    private void Log(string format, params object?[] args) => f.Log(format, args);

    private void Print(string format, params object?[] args) => f.Print(format, args);

    private static PcalcProp? NegatedDeterminersAll(CalculusModule m, PcalcProp? prop, ref bool changed) =>
        Simplifications.NegatedDeterminers(m, prop, ref changed, true);

    private static readonly (string Name, Simplification Fn)[] Simps =
    [
        ("nothing_constant", Simplifications.NothingConstant),
        ("negated_determiners_nonex", Simplifications.NegatedDeterminersNonex),
        ("negated_determiners", NegatedDeterminersAll),
        ("negated_satisfiable", Simplifications.NegatedSatisfiable),
        ("make_kinds_of_value_explicit", Simplifications.MakeKindsOfValueExplicit),
        ("redundant_kinds", Simplifications.RedundantKinds),
        ("turn_right_way_round", Simplifications.TurnRightWayRound),
        ("region_containment", Simplifications.RegionContainment),
        ("everywhere_and_nowhere", Simplifications.EverywhereAndNowhere),
        ("reduce_predicates", Simplifications.ReducePredicates),
        ("eliminate_redundant_variables", Simplifications.EliminateRedundantVariables),
        ("not_related_to_something", Simplifications.NotRelatedToSomething),
        ("is_all_rooms", Simplifications.IsAllRooms),
    ];

    private static bool HasTerms(PcalcProp? p)
    {
        for (; p is not null; p = p.Next) if (p.Arity > 0) return true;
        return false;
    }

    private static int B(bool b) => b ? 1 : 0;

    private void Analyse(ReplVar rv)
    {
        var p = rv.Val;
        Print("\n== %W: ", rv.Name);
        Propositions.Write(c, f.StdOut, p);
        Print("\n");
        var err = Str.New();
        var valid = Propositions.IsSyntacticallyValid(c, p, err);
        Print("valid: %d %S\n", B(valid), err);
        Str.Clear(err);
        var wf = Binding.IsWellFormed(c, p, err);
        Print("well-formed: %d %S\n", B(wf), err);
        Str.Clear(err);
        var vs = new int[26];
        var ok = Binding.DetermineStatus(c, p, vs, err);
        Print("status: %d %S:", B(ok), err);
        Str.Clear(err);
        for (var v = 0; v < 26; v++)
            if (vs[v] != Binding.UnusedVst) Print(" %c=%d", (int)Terms.PcalcVars[v], vs[v]);
        Print("\n");
        Print("length %d complex %d binary %d quantifier %d nonexistence %d groups %d %d\n",
            Propositions.Length(p), B(Propositions.IsComplex(c, p)), B(Propositions.ContainsBinaryPredicate(p)),
            B(Propositions.ContainsQuantifier(p)), B(Propositions.ContainsNonexistenceQuantifier(c, p)),
            B(Propositions.IsAGroup(c, p, Atoms.NegationOpenAtom)), B(Propositions.IsAGroup(c, p, Atoms.DomainOpenAtom)));
        var val = Propositions.DescribesValue(c, p);
        if (val is not null) Print("describes value '%W'\n", Node.GetText(val)); else Print("describes no value\n");
        Print("describes kind %u\n", Propositions.DescribesKind(c, p));
        Log("composited $o; binary $o; kind $o; quantifier $o\n", Propositions.CompositedKind(c, p),
            Propositions.PropSeekAtom(p, Atoms.PredicateAtom, 2), Propositions.PropSeekUpFamily(p, c.KindUpFamily),
            Propositions.PropSeekAtom(p, Atoms.QuantifierAtom, -1));
        if (HasTerms(p))
        {
            var t = Propositions.GetFirstCitedTerm(c, p);
            Log("first cited $0\n", Box(t));
        }
        var cp = Propositions.Copy(c, p);
        if (Propositions.IsAGroup(c, cp, Atoms.NegationOpenAtom))
            Log("unnegate $D\n", Propositions.Unnegate(c, cp));
        cp = Propositions.Copy(c, p);
        if (cp is not null && Atoms.IsOpener(cp.Element) && Propositions.IsAGroup(c, cp, cp.Element))
            Log("remove topmost $D\n", Propositions.RemoveTopmostGroup(c, cp));
        if (!wf) return;

        Print("free %d unused %c kind0 %u infer0 %u\n", Binding.NumberFree(c, p),
            (int)Terms.PcalcVars[Binding.FindUnused(c, p)], Binding.KindOfVariable0(c, p), Binding.InferKindOfVariable0(c, p));
        Log("unbind $D\n", Binding.Unbind(c, Propositions.Copy(c, p)));
        cp = Propositions.Copy(c, p);
        var pres = Terms.NewVariable(c, 2);
        var renumbered = Binding.Renumber(c, cp, ref pres);
        Log("renumber $D preserving $0\n", renumbered, Box(pres));
        cp = Propositions.Copy(c, p);
        pres = Terms.NewVariable(c, 1);
        var bound = Binding.BindExistential(c, cp, ref pres);
        Log("bind $D preserving $0\n", bound, Box(pres));
        for (var q = -1; q < 2; q++)
        {
            cp = Propositions.Copy(c, p);
            var e = Propositions.Copy(c, rv.Val);
            var r = Binding.RenumberBound(c, cp, e, q);
            Log("renumber bound %d -> %d: $D\n", q, r, cp);
        }
        for (var v = 0; v < 3; v++)
        {
            var kt = Terms.NewConstant(Diagrams.NewUnparsedNoun(l, Fed("99")));
            var vt = Terms.NewVariable(c, (v + 1) % 3);
            var allowed = false;
            var changed = false;
            Binding.SubstituteTerm(c, p, v, kt, true, ref allowed, ref changed);
            Print("substitute %c = 99: allowed %d", (int)Terms.PcalcVars[v], B(allowed));
            if (allowed && Binding.Status(c, p, v) != Binding.BoundVst)
            {
                cp = Propositions.Copy(c, p);
                cp = Binding.SubstituteTerm(c, cp, v, kt, false, ref allowed, ref changed);
                Log(" changed %d $D", B(changed), cp);
            }
            changed = false;
            Binding.SubstituteTerm(c, p, v, vt, true, ref allowed, ref changed);
            Print("; %c = %c: allowed %d", (int)Terms.PcalcVars[v], (int)Terms.PcalcVars[(v + 1) % 3], B(allowed));
            if (allowed && Binding.Status(c, p, v) != Binding.BoundVst)
            {
                cp = Propositions.Copy(c, p);
                cp = Binding.SubstituteTerm(c, cp, v, vt, false, ref allowed, ref changed);
                Log(" changed %d $D", B(changed), cp);
            }
            Print("\n");
        }
        Log("trim $D\n", Propositions.TrimUniversalQuantifier(c, Propositions.Copy(c, p)));
        cp = Propositions.RemoveFinalCloseDomain(c, Propositions.Copy(c, p), out var moved);
        Log("remove close domain %d $D\n", B(moved), cp);
        cp = Propositions.Copy(c, p);
        if (cp is not null && Atoms.IsOpener(cp.Element))
        {
            cp = Propositions.UngroupAfter(c, cp, null, out var last);
            Log("ungroup $D last $o\n", cp, last);
        }
        foreach (var (name, fn) in Simps)
        {
            var changed = false;
            cp = fn(c, Propositions.Copy(c, p), ref changed);
            Log("%s: %d $D\n", name, B(changed), cp);
        }
        cp = Propositions.Copy(c, p);
        var rv1 = TypecheckPropositions.TypeCheck(c, cp, TypecheckPropositions.TcProblemLogging());
        Log("type-check (logging) %d: $D\n", rv1, cp);
        cp = Propositions.Copy(c, p);
        var rv2 = TypecheckPropositions.TypeCheck(c, cp, TypecheckPropositions.TcProblemReporting(Wordings.EmptyWording, "be tested"));
        Log("type-check (reporting) %d\n", rv2);
        cp = Propositions.Copy(c, p);
        var e2 = Propositions.Copy(c, rv.Val);
        Log("conjoin $D\n", Propositions.Conjoin(c, cp, e2));
    }

    /// <summary>A verb meaning the given relation, made as linguistics-test makes verbs.</summary>
    private Verb MakeVerb(string infinitive, bool copular, BinaryPredicate? bp)
    {
        var vc = Conjugation.Conjugate(tool.I, tool.W.WordAssemblages.FromWording(Fed(infinitive)), DefaultLanguage.Get(tool.I, null));
        var v = Verbs.NewVerb(l, vc, copular);
        vc.VcConjugates = v;
        VerbUsages.RegisterAllUsagesOfVerb(l, v, false, 3, null);
        Verbs.AddForm(l, v, null, null, VerbMeanings.Regular(l, bp), Verbs.SvoFsBit);
        return v;
    }

    private VerbUsage? Usage(Verb v, int tense, bool negated)
    {
        foreach (var vu in f.Memory.LoopOver<VerbUsage>())
            if (VerbUsages.GetVerb(l, vu) == v && VerbUsages.GetTenseUsed(vu) == tense &&
                VerbUsages.IsUsedNegatively(vu) == negated)
                return vu;
        return null;
    }

    private ParseNode Noun(string text) => Diagrams.NewUnparsedNoun(l, Fed(text))!;

    private ParseNode TermNoun(string text, int v)
    {
        var p = Diagrams.NewUnparsedNoun(l, Fed(text))!;
        c.SubjectTerm.Set(p, Box(Terms.NewVariable(c, v)));
        return p;
    }

    private ParseNode VP(VerbUsage? vu, ParseNode? obj)
    {
        var b = Node.New(tool.S, NodeType.UnknownNt);
        l.Annot.Verb.Set(b, vu);
        b.Down = obj;
        return b;
    }

    private void Convert(string text, bool sv, ParseNode? a, ParseNode? b, bool negated)
    {
        Print("\n-- %s (%s%s)\n", text, sv ? "SV" : "SN", negated ? ", negated" : "");
        var subj = Box(Terms.NewVariable(c, 25));
        var prop = SentencePropositions.SSubtree(c, sv, Fed(text), a, b, subj, negated);
        Log("result $D subject $0\n", prop, subj);
    }

    private int tcAnswer = TypecheckPropositions.DeclineToMatch;

    private int ProbeBpTypecheck(BpFamily self, BinaryPredicate bp, PcalcTerm[] terms, Kind?[] kindsOfTerms,
        Kind?[] kindsRequired, TcProblemKit tck)
    {
        Log("[bp typecheck %S: %u, %u against %u, %u]\n", bp.DebuggingLogName,
            kindsOfTerms[0], kindsOfTerms[1], kindsRequired[0], kindsRequired[1]);
        return tcAnswer;
    }

    private int ProbeUpTypecheck(UpFamily self, UnaryPredicate up, PcalcProp prop, VariableTypeAssignment vta,
        TcProblemKit tck)
    {
        Log("[up typecheck %W on $0]\n", up.CallingName, Box(prop.Terms[0]));
        return tcAnswer;
    }

    private PcalcProp? Find(string name)
    {
        foreach (var rv in f.Memory.LoopOver<ReplVar>())
        {
            var n = Str.New();
            f.WriteTo(n, "%W", rv.Name);
            if (Str.Eq(n, Str.Literal(name))) return rv.Val;
        }
        return null;
    }

    private BinaryPredicate? Bp(string name)
    {
        foreach (var bp in f.Memory.LoopOver<BinaryPredicate>())
            if (Str.Eq(bp.DebuggingLogName, Str.Literal(name))) return bp;
        return null;
    }

    private void Probe()
    {
        Print("\n== Analysis\n");
        f.DebuggingLog.SetAspect(c.PredicateCalculusWorkingsDA, true);
        f.DebuggingLog.SetAspect(k.MatchingDA, true);
        foreach (var rv in f.Memory.LoopOver<ReplVar>())
            if (rv.Val is not null) Analyse(rv);
        foreach (var rv in f.Memory.LoopOver<ReplVar>())
            if (rv.Val is null) Print("(%W is empty)\n", rv.Name);

        Print("\n== Atoms and terms\n");
        var sees = Bp("sees");
        var knows = Bp("knows");
        var likes = Bp("likes");
        var x = Terms.NewVariable(c, 0);
        var y = Terms.NewVariable(c, 1);
        var wrong = Atoms.BinaryPredicateNew(BinaryPredicates.GetReversal(c, sees), x, y);
        wrong = Propositions.Concatenate(c, KindPredicates.NewAtom(c, k.KNumber, x), wrong);
        Log("wrong way round $D\n", wrong);
        var changed = false;
        var turned = Simplifications.TurnRightWayRound(c, Propositions.Copy(c, wrong), ref changed);
        Log("turned $D (%d)\n", turned, B(changed));
        Log("type-check %d\n", TypecheckPropositions.TypeCheck(c, Propositions.Copy(c, wrong), TypecheckPropositions.TcProblemLogging()));
        var comp = KindPredicates.NewCompositedAtom(c, k.KNumber, x);
        Log("composited $o: %d %d\n", comp, B(KindPredicates.IsCompositedAtom(c, comp)), B(KindPredicates.IsUnarticledAtom(c, comp)));
        KindPredicates.SetUnarticled(c, comp, true);
        KindPredicates.SetComposited(c, comp, false);
        Log("unarticled $o: %d %d\n", comp, B(KindPredicates.IsCompositedAtom(c, comp)), B(KindPredicates.IsUnarticledAtom(c, comp)));
        Log("type-check unarticled %d\n", TypecheckPropositions.TypeCheck(c, comp, TypecheckPropositions.TcProblemLogging()));
        Log("type-check unarticled, reporting %d\n", TypecheckPropositions.TypeCheck(c, comp,
            TypecheckPropositions.TcProblemReporting(Wordings.EmptyWording, "be tested")));
        var up = Atoms.ToUnaryPredicate(comp);
        Log("testable %d test %d infer %u copy-composited %d\n", UnaryPredicateFamilies.Testable(up),
            UnaryPredicateFamilies.Test(up, null), UnaryPredicateFamilies.InferKind(up),
            B(UnaryPredicates.Copy(up).Composited));
        Streams.EnableI6Escapes(f.DebugLog);
        Log("escaped $o and $D\n", comp, Propositions.Concatenate(c, Propositions.Copy(c, comp), Propositions.Copy(c, comp)));
        Streams.DisableI6Escapes(f.DebugLog);
        var cin = Terms.NewConstant(Noun("3"));
        cin.Cinder = 4;
        Log("cinder $0\n", Box(cin));
        var blank = Terms.NewConstant(Node.New(tool.S, NodeType.UnknownNt));
        Log("blank constant $0\n", Box(blank));
        var fn = Terms.NewFunction(c, knows, Terms.NewFunction(c, sees, y, 0), 1);
        Log("function $0 copy $0 constant? %d variable %d\n", Box(fn), Box(Terms.Copy(c, fn)),
            Terms.ConstantUnderlying(fn) is not null ? 1 : 0, Terms.VariableUnderlying(fn));
        var eq = Atoms.PropXIsConstant(c, Noun("8"));
        Log("x is constant $o equality %d x-equals $0\n", eq, B(Atoms.IsEqualityPredicate(c, eq)),
            Atoms.IsXEquals(c, eq) ? Box(eq.Terms[1]) : null);
        var q = Atoms.QuantifierNew(c, l.AtLeastQuantifier, 1, 4);
        Log("quantifier $o: %d %d %d %d parameter %d assertable %d\n", q, B(Atoms.IsQuantifier(q)),
            B(Atoms.IsExistenceQuantifier(c, q)), B(Atoms.IsForallQuantifier(c, q)), B(Atoms.IsForAllX(c, q)),
            Atoms.GetQuantificationParameter(q), B(Atoms.IsNowAssertableQuantifier(q)));
        var qq = Propositions.Quantify(c, l.ForAllQuantifier, 0, 0,
            KindPredicates.NewAtom(c, k.KNumber, x), Atoms.BinaryPredicateNew(likes, x, y));
        Log("quantify $D trimmed $D\n", qq, Propositions.TrimUniversalQuantifier(c, Propositions.Copy(c, qq)));
        var exotic = Atoms.New(Atoms.PredicateAtom);
        exotic.Arity = 0;
        var err = Str.New();
        var valid = Propositions.IsSyntacticallyValid(c, exotic, err);
        Log("predicate without terms: %d %S\n", B(valid), err);
        Str.Clear(err);
        exotic = Atoms.New(Atoms.NegationOpenAtom);
        exotic.Arity = 1;
        exotic.Terms[0] = x;
        Log("negation with a term: %d\n", B(Propositions.IsSyntacticallyValid(c, exotic, err)));

        Print("\n== Type-checking with families\n");
        c.EqualityBpFamily.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid, (BpfTypecheck)ProbeBpTypecheck);
        tool.TestBpFamily!.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid, (BpfTypecheck)ProbeBpTypecheck);
        tool.TestUpFamily!.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid, (UpfTypecheck)ProbeUpTypecheck);
        string[] tcProps = ["eqconst", "eqconsts", "eqvars", "sees", "seesconst", "even", "function",
            "functionnested", "knowsboth", "kindclash", "existstwo"];
        int[] tcAnswers = [TypecheckPropositions.DeclineToMatch, TypecheckPropositions.NeverMatchSayingWhyNot,
            Quiddity.Kinds.Kinds.AlwaysMatch, Quiddity.Kinds.Kinds.SometimesMatch, Quiddity.Kinds.Kinds.NeverMatch];
        foreach (var answer in tcAnswers)
        {
            tcAnswer = answer;
            Print("\n-- answer %d\n", tcAnswer);
            foreach (var name in tcProps)
            {
                var prop = Find(name);
                Log("%s: logging %d\n", name,
                    TypecheckPropositions.TypeCheck(c, Propositions.Copy(c, prop), TypecheckPropositions.TcProblemLogging()));
                Log("%s: reporting %d\n", name,
                    TypecheckPropositions.TypeCheck(c, Propositions.Copy(c, prop),
                        TypecheckPropositions.TcProblemReporting(Wordings.EmptyWording, "be tested")));
                Log("%s: silent %d\n", name,
                    TypecheckPropositions.TypeCheck(c, Propositions.Copy(c, prop), TypecheckPropositions.TcNoProblemReporting()));
            }
        }
        var ft = Terms.NewFunction(c, sees, Terms.NewConstant(Noun("2")), 0);
        var tck = TypecheckPropositions.TcProblemLogging();
        var vta = new VariableTypeAssignment();
        for (var j = 0; j < 26; j++) vta.AssignedKinds[j] = k.KText;
        var ftk = TypecheckPropositions.KindOfTerm(c, ref ft, vta, tck);
        Log("kind of term $0: %u flag %d\n", Box(ft), ftk, B(tck.FlagProblem));
        Log("approximate %u %u\n", TypecheckPropositions.ApproximateArgumentKind(c, sees!, 0),
            TypecheckPropositions.ApproximateArgumentKind(c, c.REquality!, 1));

        Print("\n== Sentences\n");
        f.DebuggingLog.SetAspect(c.PredicateCalculusDA, true);
        var be = MakeVerb("be", true, c.REquality);
        var see = MakeVerb("see", false, sees);
        var know = MakeVerb("know", false, knows);
        var like = MakeVerb("like", false, BinaryPredicates.GetReversal(c, likes));
        Convert("12 sees 7", true, Noun("12"), VP(Usage(see, Lcon.IsTense, false), Noun("7")), false);
        Convert("12 does not see 7", true, Noun("12"), VP(Usage(see, Lcon.IsTense, true), Noun("7")), true);
        Convert("x sees y", true, TermNoun("x", 0), VP(Usage(see, Lcon.IsTense, false), TermNoun("y", 1)), false);
        Convert("x does not see x", true, TermNoun("x", 0), VP(Usage(see, Lcon.IsTense, true), TermNoun("x", 0)), true);
        Convert("which sees 7", false, TermNoun("x", 0), VP(Usage(see, Lcon.IsTense, false), Noun("7")), false);
        Convert("which does not see y", false, TermNoun("x", 0), VP(Usage(see, Lcon.IsTense, true), TermNoun("y", 1)), true);
        Convert("which saw 7", false, TermNoun("x", 0), VP(Usage(see, Lcon.WasTense, false), Noun("7")), false);
        Convert("there is 7", true, null, VP(Usage(be, Lcon.IsTense, false), Noun("7")), false);
        Convert("12 is 7", true, Noun("12"), VP(Usage(be, Lcon.IsTense, false), Noun("7")), false);
        Convert("x is y", true, TermNoun("x", 0), VP(Usage(be, Lcon.IsTense, false), TermNoun("y", 1)), false);
        Convert("x is not 4", true, TermNoun("x", 0), VP(Usage(be, Lcon.IsTense, true), Noun("4")), true);
        Convert("which is y", false, TermNoun("x", 0), VP(Usage(be, Lcon.IsTense, false), TermNoun("y", 1)), false);
        Convert("12 knows 7", true, Noun("12"), VP(Usage(know, Lcon.IsTense, false), Noun("7")), false);
        Convert("x knows y", true, TermNoun("x", 0), VP(Usage(know, Lcon.IsTense, false), TermNoun("y", 1)), false);
        Convert("which knows 7", false, TermNoun("x", 0), VP(Usage(know, Lcon.IsTense, false), Noun("7")), false);
        Convert("3 likes x", true, Noun("3"), VP(Usage(like, Lcon.IsTense, false), TermNoun("x", 0)), false);
        Convert("which likes z", false, TermNoun("x", 0), VP(Usage(like, Lcon.IsTense, false), TermNoun("z", 2)), false);
        var np = Terms.NewVariable(c, 0);
        var npp = SentencePropositions.NpSubtree(c, ref np, Noun("5"), k.KNumber);
        Log("NP 5 as number $D subject $0\n", npp, Box(np));
        npp = SentencePropositions.NpSubtree(c, ref np, Node.New(tool.S, NodeType.UnknownNt), null);
        Log("NP absent $D subject $0\n", npp, Box(np));
        Log("from 9 $D\n", SentencePropositions.FromSpec(c, Noun("9")));
        Log("from nothing $D\n", SentencePropositions.FromSpec(c, null));
        f.DebuggingLog.SetAspect(c.PredicateCalculusDA, false);

        Print("\n== Schemas\n");
        var sch = Schemas.New(c, "*1 == %d && %s(%S) %% %N", 17, "Fn", Str.Literal("stream"), 2);
        Log("$i empty %d\n", sch, B(Schemas.Empty(sch)));
        Schemas.Append(c, sch, " + %d", -3);
        Log("$i\n", sch);
        Schemas.Modify(c, sch, "");
        Log("$i empty %d $i %d\n", sch, B(Schemas.Empty(sch)), null, B(Schemas.Empty(null)));
        Schemas.LogApplied(c, sch, Box(x));
        Schemas.LogApplied(c, null, Box(x));
        Log("\n");
        var asch = Schemas.BlankAsch(c);
        Log("blank $i %d $0 $0 %d\n", asch.Schema, B(asch.NegateSchema), Box(asch.Pt0), Box(asch.Pt1),
            B(asch.InvolvesActionVariables));
        Log("get schema %d: $i\n", BinaryPredicateFamilies.TestAtomTask,
            BinaryPredicateFamilies.GetSchema(BinaryPredicateFamilies.TestAtomTask, sees!, asch));
        Log("get schema 0: $i\n", BinaryPredicateFamilies.GetSchema(0, sees!, asch));
        var loop = Schemas.New(c, " ");
        Log("optimised %d $i\n", B(BinaryPredicates.WriteOptimisedLoopSchema(c, loop, sees)), loop);
        knows!.LoopParentOptimisationProviso = "WearerOf";
        Log("optimised %d $i\n", B(BinaryPredicates.WriteOptimisedLoopSchema(c, loop, knows)), loop);
        knows.LoopParentOptimisationRanger = "ContentsOf";
        Log("optimised %d $i\n", B(BinaryPredicates.WriteOptimisedLoopSchema(c, loop, knows)), loop);
        Log("optimised %d\n", B(BinaryPredicates.WriteOptimisedLoopSchema(c, loop, null)));

        Print("\n== Binary predicates\n");
        foreach (var bp in f.Memory.LoopOver<BinaryPredicate>())
        {
            Log("$2", bp);
            Log("kind %u; wrong way round %d; runtime %d; test $i; reversal %S\n", BinaryPredicates.Kind(c, bp),
                B(BinaryPredicates.IsTheWrongWayRound(bp)), B(BinaryPredicates.CanBeMadeTrueAtRuntime(bp)),
                BinaryPredicates.GetTestFunction(bp), BinaryPredicates.GetLogName(BinaryPredicates.GetReversal(c, bp)!));
            Print("problems: ");
            BinaryPredicateFamilies.DescribeForProblems(c, f.StdOut, bp);
            Print("; index: ");
            BinaryPredicateFamilies.DescribeForIndex(f.StdOut, bp);
            Print("; terms: ");
            BPTerms.Index(c, f.StdOut, bp.TermDetails[0]);
            Print(", ");
            BPTerms.Index(c, f.StdOut, bp.TermDetails[1]);
            Print("\n");
        }
        var td = BPTerms.NewFull(k.KNumber, k.KText, Fed("the called"), Schemas.New(c, "Fn(*1)"));
        BPTerms.SetDomain(c, ref td, k.KNumber);
        Log("term details: kind %u function $i\n", BPTerms.Kind(c, td), BPTerms.GetFunction(td));
        BinaryPredicates.LogTermDetails(c, f.DebugLog, td, 0);
        td = BPTerms.NewKind(k.KText);
        Log("term details: kind %u\n", BPTerms.Kind(c, td));
        string[] names = ["equality", "possession", "never-holding", "universal", "sees", "knows", "likes"];
        foreach (var name in names)
        {
            var w = Fed(name);
            if (tool.W.Preform.ParseNtAgainstWordRange(c.Nonterminals.RelationName, w) != 0)
                Log("<relation-name> %W: %S\n", w, BinaryPredicates.GetLogName((BinaryPredicate)tool.W.Nonterminals.MostRecentResultP!));
            else
                Log("<relation-name> %W: no\n", w);
        }
    }
}
