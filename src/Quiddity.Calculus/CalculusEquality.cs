// Ported from Inform 7, calculus module: Chapter 3/The Equality Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Calculus;

/// <summary>
/// The equality relation, alone in its family, and its less noble sidekick, the "has"
/// relation (upstream's <c>Calculus::Equality::</c>). This is a minimal representation: in
/// <c>inform7</c>, the assertions module adds the type-checking of equality.
/// </summary>
public static class CalculusEquality
{
    public static void Start(CalculusModule m)
    {
        var eq = BinaryPredicateFamilies.New(m);
        m.EqualityBpFamily = eq;
        eq.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(m, self, n)));
        eq.Methods.Add(BinaryPredicateFamilies.DescribeForProblemsBpfMtid, (BpfDescribeForProblems)DescribeForProblems);
        eq.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, output, bp) => DescribeForIndex(m, self, output, bp)));

        var spatial = BinaryPredicateFamilies.New(m);
        m.SpatialBpFamily = spatial;
        if (!m.IfModulePresent)
            spatial.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => StockSpatial(m, self, n)));

        m.DialogueBpFamily = BinaryPredicateFamilies.New(m);

        var empty = BinaryPredicateFamilies.New(m);
        m.EmptyBpFamily = empty;
        empty.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => StockEmpty(m, self, n)));
        empty.Methods.Add(BinaryPredicateFamilies.DescribeForProblemsBpfMtid, (BpfDescribeForProblems)DescribeEmptyForProblems);
        empty.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, output, bp) => DescribeEmptyForIndex(m, self, output, bp)));
    }

    /// <summary>Note the unique one-off way in which equality is made.</summary>
    public static void Stock(CalculusModule m, BpFamily self, int n)
    {
        if (n == 1)
        {
            m.REquality = BinaryPredicates.MakeEquality(m, m.EqualityBpFamily,
                PreformUtilities.WordingOf(m.RelationNames!, m.EqualityRelationName));
            BinaryPredicates.SetIndexDetails(m.REquality, "value", "value");
        }
    }

    public static void StockSpatial(CalculusModule m, BpFamily self, int n)
    {
        if (n == 1)
        {
            m.AHasBPredicate = BinaryPredicates.MakePair(m, m.SpatialBpFamily,
                BPTerms.NewFull(null, null, Wordings.EmptyWording, null),
                BPTerms.New(null),
                Str.Literal("has"), Str.Literal("is-had-by"),
                null, null,
                PreformUtilities.WordingOf(m.RelationNames!, m.PossessionRelationName));
        }
    }

    public static void StockEmpty(CalculusModule m, BpFamily self, int n)
    {
        if (n == 1)
        {
            m.REmpty = BinaryPredicates.MakeEquality(m, m.EmptyBpFamily,
                PreformUtilities.WordingOf(m.RelationNames!, m.EmptyRelationName));
            // Upstream sets the details of R_equality here again, not those of R_empty.
            BinaryPredicates.SetIndexDetails(m.REquality!, "value", "value");
        }
    }

    public static int DescribeForProblems(BpFamily self, TextStream? output, BinaryPredicate bp) => 0;

    public static void DescribeForIndex(CalculusModule m, BpFamily self, TextStream? output, BinaryPredicate bp) =>
        m.Foundation.WriteTo(output, "equality");

    public static int DescribeEmptyForProblems(BpFamily self, TextStream? output, BinaryPredicate bp) => 0;

    public static void DescribeEmptyForIndex(CalculusModule m, BpFamily self, TextStream? output, BinaryPredicate bp) =>
        m.Foundation.WriteTo(output, "never-holding");
}
