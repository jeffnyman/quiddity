// Ported from Inform 7, knowledge module: Chapter 3/Comparative Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>comparative_bp_data</c>.</summary>
public sealed class ComparativeBpData : Allocated
{
    public Property? ComparativeProperty;
    public int ComparisonSign;
}

public sealed partial class KnowledgeModule
{
    public BpFamily? PropertyComparisonBpFamily; // property_comparison_bp_family
}

public static partial class ComparativeRelations
{
    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Knowledge.PropertyComparisonBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, terms, kot, kr, tck) => Typecheck(cm, self, bp, terms, kot, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid,
            (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));
    }

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n == 2) Measurements.CreateComparatives(cm);
    }

    public static void Initialise(CompilerModule cm, BinaryPredicate? bp, int sign, Property? prn)
    {
        var D = cm.Foundation.Memory.Create<ComparativeBpData>();
        D.ComparisonSign = sign;
        D.ComparativeProperty = prn;
        bp!.FamilySpecific = D;
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        var D = (ComparativeBpData)bp!.FamilySpecific!;
        var k = cm.Kinds;
        if (KindsK.Eq(k.KObject, KindsK.Weaken(k, kindsOfTerms[0], k.KObject)))
        {
            if (PropertyPermissions.FindAnyObject(cm, D.ComparativeProperty) is null)
            {
                cm.Foundation.Log("Term 0 is %u, a kind of object, no kind of which provides $Y)\n",
                    kindsOfTerms[0], D.ComparativeProperty);
                TypecheckPropositions.IssueBpTypecheckError(cm.Calculus, bp, kindsOfTerms[0], kindsOfTerms[1], tck!);
                return KindsK.NeverMatch;
            }
        }
        else
        {
            if (PropertyPermissions.Find(cm, KindSubjects.FromKind(cm, kindsOfTerms[0]), D.ComparativeProperty, 1) is null)
            {
                cm.Foundation.Log("Term 0 is %u which does not provide $Y)\n",
                    kindsOfTerms[0], D.ComparativeProperty);
                TypecheckPropositions.IssueBpTypecheckError(cm.Calculus, bp, kindsOfTerms[0], kindsOfTerms[1], tck!);
                return KindsK.NeverMatch;
            }
        }
        if (KindsK.Eq(KindsK.Weaken(k, kindsOfTerms[0], k.KObject), KindsK.Weaken(k, kindsOfTerms[1], k.KObject)))
            return KindsK.AlwaysMatch;
        var KV = ValueProperties.Kind(cm, D.ComparativeProperty);
        if (KindsK.Compatible(k, kindsOfTerms[1], KV) != KindsK.NeverMatch)
            return KindsK.AlwaysMatch;
        CoreProblems.QuoteKind(cm, 4, kindsOfTerms[1]);
        CoreProblems.QuoteKind(cm, 5, KV);
        CoreStandardProblems.TcpProblem(cm, KnowledgeSigils.P("PM_ComparativeMisapplied", "Chapter 3/Comparative Relations.w", 101),
            tck, "that ought to make a comparison of %5 not %4.");
        return KindsK.NeverMatch;
    }

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch)
    {
        var D = (ComparativeBpData)bp!.FamilySpecific!;
        var st = new Kind?[2];
        st[0] = Cinders.KindOfTerm(cm, asch!.Pt0);
        st[1] = Cinders.KindOfTerm(cm, asch.Pt1);
        if (task == BinaryPredicateFamilies.TestAtomTask)
        {
            if (KindsK.Eq(KindsK.Weaken(cm.Kinds, st[0], cm.Kinds.KObject), KindsK.Weaken(cm.Kinds, st[1], cm.Kinds.KObject)))
            {
                // Handle the case of a comparison of two objects
                Schemas.Modify(cm.Calculus, asch.Schema!,
                    "%k>>*1.%n %s %k>>*2.%n",
                    st[0],
                    RTProperties.Iname(cm, D.ComparativeProperty),
                    Measurements.StrictComparison(cm, D.ComparisonSign),
                    st[1],
                    RTProperties.Iname(cm, D.ComparativeProperty));
                return 1;
            }
            else
            {
                // Handle the case of a comparison of an object and a value
                Schemas.Modify(cm.Calculus, asch.Schema!,
                    "%k>>*1.%n %s *2",
                    st[0],
                    RTProperties.Iname(cm, D.ComparativeProperty),
                    Measurements.StrictComparison(cm, D.ComparisonSign));
                return 1;
            }
        }
        return 0;
    }
}
