// Ported from Inform 7, assertions module: Chapter 8/The Adjectival Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public UpFamily? AdjectivalUpFamily; // adjectival_up_family
}

/// <summary>
/// The unary predicates of the adjectives (upstream's <c>AdjectivalPredicates::</c>): an
/// adjective and a sense, held as the linguistic constant of the adjective's stock item.
/// </summary>
public static partial class AdjectivalPredicates
{
    public static void Start(CompilerModule cm)
    {
        var f = UnaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.AdjectivalUpFamily = f;
        cm.Calculus.AdjectivalUpFamily = f;
        f.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => Typecheck(cm, self, up, prop, vta, tck)));
        f.Methods.Add(UnaryPredicateFamilies.InferKindUpfMtid,
            (UpfInferKind)((UpFamily self, UnaryPredicate up, ref Kind? k) => InferKind(cm, self, up, ref k)));
        f.Methods.Add(UnaryPredicateFamilies.AssertUpfMtid,
            (UpfAssert)((self, up, nowNegated, pl) => Assert(cm, self, up, nowNegated, pl)));
        f.Methods.Add(UnaryPredicateFamilies.TestableUpfMtid, (UpfTestable)((self, up) => Testable(cm, self, up)));
        f.Methods.Add(UnaryPredicateFamilies.TestUpfMtid,
            (UpfTest)((self, up, about) => Test(cm, self, up, (InferenceSubject?)about)));
        f.Methods.Add(UnaryPredicateFamilies.SchemaUpfMtid,
            (UpfSchema)((self, task, up, asch, k) => GetSchema(cm, self, task, up, asch, k)));
        f.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, o, up) => Log(cm, self, o, up)));
    }

    public static UnaryPredicate? NewUp(CompilerModule cm, Adjective? adj, int pos)
    {
        var au = UnaryPredicates.New(cm.Assertions.AdjectivalUpFamily!);
        au.Lcon = Stock.ToLcon(adj!.InStock!);
        if (pos != 0) au.Lcon = Lcon.SetSense(au.Lcon, Lcon.PositiveSense);
        else au.Lcon = Lcon.SetSense(au.Lcon, Lcon.NegativeSense);
        return au;
    }

    public static PcalcProp? NewAtom(CompilerModule cm, Adjective? adj, int negated, PcalcTerm t) =>
        Atoms.UnaryPredicateNew(NewUp(cm, adj, (negated != 0) ? 0 : 1), t);

    public static PcalcProp? NewAtomOnX(CompilerModule cm, Adjective? adj, int negated) =>
        NewAtom(cm, adj, negated, Terms.NewVariable(cm.Calculus, 0));

    public static void Log(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up)
    {
        if (Parity(cm, up) == 0) cm.Foundation.WriteTo(OUT, "not-");
        var W = Adjectives.GetNominativeSingular(cm.Linguistics, ToAdjective(cm, up)!);
        cm.Foundation.WriteTo(OUT, "%W", W);
    }

    public static void InferKind(CompilerModule cm, UpFamily? self, UnaryPredicate? up, ref Kind? K)
    {
        var adj = ToAdjective(cm, up);
        var am = AdjectiveAmbiguity.FirstMeaning(cm, adj);
        var D = AdjectiveMeaningDomains.GetKind(cm, am);
        if (D is not null) K = D;
    }

    public static int Typecheck(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop,
        VariableTypeAssignment? vta, TcProblemKit? tck)
    {
        var adj = ToAdjective(cm, up);
        var K = TypecheckPropositions.KindOfTerm(cm.Calculus, ref prop!.Terms[0], vta!, tck!);
        if ((adj is not null) && (AdjectiveAmbiguity.CanBeAppliedTo(cm, adj, K) == 0))
        {
            var W = Adjectives.GetNominativeSingular(cm.Linguistics, adj);
            if (tck!.LogToI6Text) cm.Foundation.Log("Adjective '%W' undefined on %u\n", W, K);
            TypecheckPropositions.Problem(cm.Calculus, TypecheckPropositions.UnaryMisappliedCalcError,
                null, W, K, null, null, tck);
            return Quiddity.Kinds.Kinds.NeverMatch;
        }
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    /// <summary>
    /// Asserting an adjective, which has to find which of its meanings applies, and is
    /// complicated by the possibility that the subject has no kind yet.
    /// </summary>
    public static void Assert(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? pl)
    {
        var adj = ToAdjective(cm, up);
        int parity = (nowNegated != 0) ? 0 : 1, found;
        if (Parity(cm, up) == 0) parity = (parity != 0) ? 0 : 1;
        var ox = Quiddity.Compiler.Knowledge.Assert.SubjectOfTerm(cm, pl!.Terms[0]);

        var ots = Quiddity.Compiler.Knowledge.Assert.SpecOfTerm(cm, pl.Terms[0]);

        var domainOfDefinition = KindSubjects.ToKind(cm, ox);
        if (domainOfDefinition is null)
        {
            var inst = InstanceSubjects.ToObjectInstance(cm, ox);
            if (inst is not null) domainOfDefinition = Instances.ToKind(cm, inst);
        }

        var @try = ox;
        while ((domainOfDefinition is null) && (@try is not null))
        {
            domainOfDefinition = KindSubjects.ToKind(cm, @try);
            @try = InferenceSubjects.NarrowestBroaderSubject(cm, @try);
        }
        if (domainOfDefinition is null)
            domainOfDefinition = AssertionsNodeAnnotations.KindOfValue.Get(ots);

        if (ox is not null) found = AdjectiveAmbiguity.Assert(cm, adj, domainOfDefinition, ox, null, parity);
        else found = AdjectiveAmbiguity.Assert(cm, adj, domainOfDefinition, null, ots, parity);

        if (found == 0) Quiddity.Compiler.Knowledge.Assert.IssueCouldntProblem(cm, adj, parity);
    }

    public static int Testable(CompilerModule cm, UpFamily? self, UnaryPredicate? up)
    {
        var adj = ToAdjective(cm, up);
        var prn = AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm, adj, null);
        if (prn is null) return 0;
        return 1;
    }

    public static int Test(CompilerModule cm, UpFamily? self, UnaryPredicate? up, InferenceSubject? about)
    {
        var adj = ToAdjective(cm, up);
        var sense = Parity(cm, up);
        var prn = AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm, adj, null);
        if (prn is not null)
        {
            var pom = Properties.GetPossessionMarker(cm, prn);
            if (sense != 0)
            {
                if (pom!.Possessed == 0) return 0;
            }
            else
            {
                if (pom!.Possessed == 1) return 0;
            }
            return 1;
        }
        return 0;
    }

    public static void GetSchema(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up,
        AnnotatedI6Schema? asch, Kind? K)
    {
        var adj = ToAdjective(cm, up);

        if (Parity(cm, up) == 0) asch!.NegateSchema = true;

        asch!.Schema = AdjectiveAmbiguity.SchemaForTask(cm, adj, K, task);
    }

    public static Adjective? ToAdjective(CompilerModule cm, UnaryPredicate? up)
    {
        if (up is null) return null;
        if (up.Family != cm.Assertions.AdjectivalUpFamily) return null;
        return Adjectives.FromLcon(cm.Linguistics, up.Lcon);
    }

    public static int Parity(CompilerModule cm, UnaryPredicate? up)
    {
        if (up is null) InternalErrorException.Raise("null adjective tested for positivity", "inform7/assertions-module/Chapter 8/The Adjectival Predicates.w", 143);
        if (up!.Family != cm.Assertions.AdjectivalUpFamily) return 1;
        if (Lcon.GetSense(up.Lcon) == Lcon.NegativeSense) return 0;
        return 1;
    }

    public static void FlipParity(CompilerModule cm, UnaryPredicate? up)
    {
        if (up is null) InternalErrorException.Raise("null adjective flipped", "inform7/assertions-module/Chapter 8/The Adjectival Predicates.w", 154);
        if (up!.Family != cm.Assertions.AdjectivalUpFamily) InternalErrorException.Raise("non-adjective flipped", "inform7/assertions-module/Chapter 8/The Adjectival Predicates.w", 155);
        if (Lcon.GetSense(up.Lcon) == Lcon.NegativeSense)
            up.Lcon = Lcon.SetSense(up.Lcon, Lcon.PositiveSense);
        else
            up.Lcon = Lcon.SetSense(up.Lcon, Lcon.NegativeSense);
    }
}
