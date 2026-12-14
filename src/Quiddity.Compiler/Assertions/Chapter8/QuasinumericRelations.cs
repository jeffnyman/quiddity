// Ported from Inform 7, assertions module: Chapter 8/Quasinumeric Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public BinaryPredicate? RNumericallyGreaterThan; // R_numerically_greater_than
    public BinaryPredicate? RNumericallyLessThan; // R_numerically_less_than
    public BinaryPredicate? RNumericallyGreaterThanOrEqualTo; // R_numerically_greater_than_or_equal_to
    public BinaryPredicate? RNumericallyLessThanOrEqualTo; // R_numerically_less_than_or_equal_to
    public BpFamily? QuasinumericBpFamily; // quasinumeric_bp_family
}

/// <summary>
/// The relations of comparison, such as "greater than", for kinds which allow
/// arithmetic comparisons (upstream's <c>Calculus::QuasinumericRelations::</c>).
/// </summary>
public static partial class CalculusQuasinumericRelations
{
    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.QuasinumericBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, t, k, kr, tck) => Typecheck(cm, self, bp, t, k, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        f.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid, (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForProblemsBpfMtid,
            (BpfDescribeForProblems)((self, o, bp) => DescribeForProblems(cm, self, o, bp)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, o, bp) => DescribeForIndex(cm, self, o, bp)));
    }

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n == 1)
        {
            var numberTerm = BPTerms.New(KindSubjects.FromKind(cm, cm.Kinds.KNumber));
            var f = cm.Assertions.QuasinumericBpFamily!;
            var names = cm.Assertions.Nonterminals.RelationNames;
            cm.Assertions.RNumericallyGreaterThan =
                BinaryPredicates.MakePair(cm.Calculus, f,
                    numberTerm, numberTerm,
                    Str.Literal("greater-than"), null, null, Schemas.New(cm.Calculus, "*1 > *2"),
                    PreformUtilities.WordingOf(names, AssertionsModule.GtRelationName));
            cm.Assertions.RNumericallyLessThan =
                BinaryPredicates.MakePair(cm.Calculus, f,
                    numberTerm, numberTerm,
                    Str.Literal("less-than"), null, null, Schemas.New(cm.Calculus, "*1 < *2"),
                    PreformUtilities.WordingOf(names, AssertionsModule.LtRelationName));
            cm.Assertions.RNumericallyGreaterThanOrEqualTo =
                BinaryPredicates.MakePair(cm.Calculus, f,
                    numberTerm, numberTerm,
                    Str.Literal("at-least"), null, null, Schemas.New(cm.Calculus, "*1 >= *2"),
                    PreformUtilities.WordingOf(names, AssertionsModule.GeRelationName));
            cm.Assertions.RNumericallyLessThanOrEqualTo =
                BinaryPredicates.MakePair(cm.Calculus, f,
                    numberTerm, numberTerm,
                    Str.Literal("at-most"), null, null, Schemas.New(cm.Calculus, "*1 <= *2"),
                    PreformUtilities.WordingOf(names, AssertionsModule.LeRelationName));
            BinaryPredicates.SetIndexDetails(cm.Assertions.RNumericallyGreaterThan,
                "arithmetic value", "arithmetic value");
            BinaryPredicates.SetIndexDetails(cm.Assertions.RNumericallyLessThan,
                "arithmetic value", "arithmetic value");
            BinaryPredicates.SetIndexDetails(cm.Assertions.RNumericallyGreaterThanOrEqualTo,
                "arithmetic value", "arithmetic value");
            BinaryPredicates.SetIndexDetails(cm.Assertions.RNumericallyLessThanOrEqualTo,
                "arithmetic value", "arithmetic value");
        }
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms,
        Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        if ((Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[0], kindsOfTerms[1]) == Quiddity.Kinds.Kinds.NeverMatch) &&
            (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[1], kindsOfTerms[0]) == Quiddity.Kinds.Kinds.NeverMatch))
        {
            if (tck!.LogToI6Text)
                cm.Foundation.Log("Unable to apply inequality of %u and %u\n", kindsOfTerms[0], kindsOfTerms[1]);
            CoreProblems.QuoteKind(cm, 4, kindsOfTerms[0]);
            CoreProblems.QuoteKind(cm, 5, kindsOfTerms[1]);
            CoreStandardProblems.TcpProblem(cm,
                new Sigil("PM_InequalityFailed", "inform7/assertions-module/Chapter 8/Quasinumeric Relations.w", 88), tck,
                "that would mean comparing two kinds of value which cannot mix - " +
                "%4 and %5 - so this must be incorrect.");
            return Quiddity.Kinds.Kinds.NeverMatch;
        }
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0,
        ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) => 0;

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch)
    {
        var st = new Kind?[2];
        st[0] = Cinders.KindOfTerm(cm, asch!.Pt0);
        st[1] = Cinders.KindOfTerm(cm, asch.Pt1);
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                if ((st[0] is not null) && (st[1] is not null))
                {
                    TextStream? cr;
                    bool promoteLeft = false, promoteRight = false;
                    if ((KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, st[0])) ||
                        (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, st[1])))
                    {
                        if (!KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, st[0]))
                            promoteLeft = true;
                        if (!KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, st[1]))
                            promoteRight = true;
                        cr = KindsBehaviour.GetComparisonRoutine(cm.Kinds, cm.Kinds.KRealNumber);
                    }
                    else
                        cr = KindsBehaviour.GetComparisonRoutine(cm.Kinds, st[0]);
                    if ((Str.Len(cr) == 0) || (Str.EqWideString(cr, "signed"))) return 0;

                    var sch = asch.Schema!;
                    if (promoteLeft)
                    {
                        if (bp == cm.Assertions.RNumericallyGreaterThan)
                            Schemas.Modify(cm.Calculus, sch, "*_2(NUMBER_TY_to_REAL_NUMBER_TY(*1), *2) > 0");
                        if (bp == cm.Assertions.RNumericallyLessThan)
                            Schemas.Modify(cm.Calculus, sch, "*_2(NUMBER_TY_to_REAL_NUMBER_TY(*1), *2) < 0");
                        if (bp == cm.Assertions.RNumericallyGreaterThanOrEqualTo)
                            Schemas.Modify(cm.Calculus, sch, "*_2(NUMBER_TY_to_REAL_NUMBER_TY(*1), *2) >= 0");
                        if (bp == cm.Assertions.RNumericallyLessThanOrEqualTo)
                            Schemas.Modify(cm.Calculus, sch, "*_2(NUMBER_TY_to_REAL_NUMBER_TY(*1), *2) <= 0");
                    }
                    else if (promoteRight)
                    {
                        if (bp == cm.Assertions.RNumericallyGreaterThan)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, NUMBER_TY_to_REAL_NUMBER_TY(*2)) > 0");
                        if (bp == cm.Assertions.RNumericallyLessThan)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, NUMBER_TY_to_REAL_NUMBER_TY(*2)) < 0");
                        if (bp == cm.Assertions.RNumericallyGreaterThanOrEqualTo)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, NUMBER_TY_to_REAL_NUMBER_TY(*2)) >= 0");
                        if (bp == cm.Assertions.RNumericallyLessThanOrEqualTo)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, NUMBER_TY_to_REAL_NUMBER_TY(*2)) <= 0");
                    }
                    else
                    {
                        if (bp == cm.Assertions.RNumericallyGreaterThan)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, *2) > 0");
                        if (bp == cm.Assertions.RNumericallyLessThan)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, *2) < 0");
                        if (bp == cm.Assertions.RNumericallyGreaterThanOrEqualTo)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, *2) >= 0");
                        if (bp == cm.Assertions.RNumericallyLessThanOrEqualTo)
                            Schemas.Modify(cm.Calculus, sch, "*_1(*1, *2) <= 0");
                    }
                }
                else if (cm.Foundation.Errors.ProblemCount == 0)
                {
                    cm.Foundation.Log("$0 and $0; %u and %u\n", new PcalcTermBox(asch.Pt0), new PcalcTermBox(asch.Pt1),
                        st[0], st[1]);
                    InternalErrorException.Raise("null kind in equality test", "inform7/assertions-module/Chapter 8/Quasinumeric Relations.w", 162);
                }
                return 1;
        }
        return 0;
    }

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) => 0;

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        cm.Foundation.WriteTo(OUT, "numeric");
}
