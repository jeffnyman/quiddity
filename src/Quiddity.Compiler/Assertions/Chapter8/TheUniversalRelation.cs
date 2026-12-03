// Ported from Inform 7, assertions module: Chapter 8/The Universal Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public BinaryPredicate? RUniversal; // R_universal
    public BinaryPredicate? RMeaning; // R_meaning
    public BpFamily? UniversalBpFamily; // universal_bp_family
}

public static partial class RelationsUniversal
{
    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.UniversalBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, t, k, kr, tck) => Typecheck(cm, self, bp, t, k, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        f.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid, (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForProblemsBpfMtid,
            (BpfDescribeForProblems)((self, o, bp) => DescribeForProblems(cm, self, o, bp)));
    }

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n == 1)
        {
            cm.Assertions.RUniversal =
                BinaryPredicates.MakePair(cm.Calculus, cm.Assertions.UniversalBpFamily!,
                    BPTerms.New(null), BPTerms.New(null),
                    Str.Literal("relates"), null, null, null,
                    PreformUtilities.WordingOf(cm.Assertions.Nonterminals.RelationNames, AssertionsModule.UniversalRelationName));
            cm.Assertions.RMeaning =
                BinaryPredicates.MakePair(cm.Calculus, cm.Assertions.UniversalBpFamily!,
                    BPTerms.New(null), BPTerms.New(null),
                    Str.Literal("means"), null, null, null,
                    PreformUtilities.WordingOf(cm.Assertions.Nonterminals.RelationNames, AssertionsModule.MeaningRelationName));
        }
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        if (bp == cm.Assertions.RMeaning)
        {
            if (!Quiddity.Kinds.Kinds.Eq(kindsOfTerms[0], cm.Kinds.KVerb))
            {
                CoreProblems.QuoteKind(cm, 4, kindsOfTerms[0]);
                CoreStandardProblems.TcpProblem(cm, new Sigil("...", "inform7/assertions-module/Chapter 8/The Universal Relation.w", 56), tck,
                    "that asks whether something means something, and in Inform 'to mean' " +
                    "means that a particular relation is the meaning of a given verb. " +
                    "Here, though, we have %4 rather than the name of a verb.");
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
            if (Quiddity.Kinds.Kinds.GetConstruct(kindsOfTerms[1]) != cm.Kinds.ConRelation)
            {
                CoreProblems.QuoteKind(cm, 4, kindsOfTerms[1]);
                CoreStandardProblems.TcpProblem(cm, new Sigil("...", "inform7/assertions-module/Chapter 8/The Universal Relation.w", 64), tck,
                    "that asks whether something means something, and in Inform 'to mean' " +
                    "means that a particular relation is the meaning of a given verb. " +
                    "Here, though, we have %4 rather than the name of a relation.");
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
        }
        else
        {
            if (Quiddity.Kinds.Kinds.GetConstruct(kindsOfTerms[0]) != cm.Kinds.ConRelation)
            {
                CoreProblems.QuoteKind(cm, 4, kindsOfTerms[0]);
                CoreStandardProblems.TcpProblem(cm, new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 8/The Universal Relation.w", 73), tck,
                    "that asks whether something relates something, and in Inform 'to relate' " +
                    "means that a particular relation applies between two things. Here, though, " +
                    "we have %4 rather than the name of a relation.");
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
            if (Quiddity.Kinds.Kinds.GetConstruct(kindsOfTerms[1]) != cm.Kinds.ConCombination)
            {
                CoreProblems.QuoteKind(cm, 4, kindsOfTerms[1]);
                CoreStandardProblems.TcpProblem(cm, new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 8/The Universal Relation.w", 81), tck,
                    "that asks whether something relates something, and in Inform 'to relate' " +
                    "means that a particular relation applies between two things. Here, though, " +
                    "we have %4 rather than the combination of the two things.");
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(kindsOfTerms[0], out var rleft, out var rright);
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(kindsOfTerms[1], out var cleft, out var cright);
            if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, cleft, rleft) == Quiddity.Kinds.Kinds.NeverMatch)
            {
                CoreProblems.QuoteKind(cm, 5, kindsOfTerms[0]);
                CoreProblems.QuoteKind(cm, 4, cleft);
                CoreStandardProblems.TcpProblem(cm, new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 8/The Universal Relation.w", 94), tck,
                    "that applies a relation to values of the wrong kinds: we have %5, but " +
                    "the left-hand value here is %4.");
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
            if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, cright, rright) == Quiddity.Kinds.Kinds.NeverMatch)
            {
                CoreProblems.QuoteKind(cm, 5, kindsOfTerms[0]);
                CoreProblems.QuoteKind(cm, 4, cright);
                CoreStandardProblems.TcpProblem(cm, new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 8/The Universal Relation.w", 102), tck,
                    "that applies a relation to values of the wrong kinds: we have %5, but " +
                    "the right-hand value here is %4.");
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
        }

        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        return 0;
    }

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch)
    {
        if (bp == cm.Assertions.RMeaning)
        {
            switch (task)
            {
                case BinaryPredicateFamilies.TestAtomTask:
                    Schemas.Modify(cm.Calculus, asch!.Schema!, "*=-(ComparePV(*1(CV_MEANING), *2)==0)");
                    return 1;
            }
        }
        else
        {
            switch (task)
            {
                case BinaryPredicateFamilies.TestAtomTask:
                    Schemas.Modify(cm.Calculus, asch!.Schema!, "*=-((RlnGetF(*1, RR_HANDLER))(*1, RELS_TEST, *&))");
                    return 1;
                case BinaryPredicateFamilies.NowAtomTrueTask:
                    Schemas.Modify(cm.Calculus, asch!.Schema!, "*=-((RlnGetF(*1, RR_HANDLER))(*1, RELS_ASSERT_TRUE, *&))");
                    return 1;
                case BinaryPredicateFamilies.NowAtomFalseTask:
                    Schemas.Modify(cm.Calculus, asch!.Schema!, "*=-((RlnGetF(*1, RR_HANDLER))(*1, RELS_ASSERT_FALSE, *&))");
                    return 1;
            }
        }
        return 0;
    }

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp)
    {
        return 0;
    }
}
