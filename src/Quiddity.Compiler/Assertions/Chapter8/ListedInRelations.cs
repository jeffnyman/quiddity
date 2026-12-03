// Ported from Inform 7, assertions module: Chapter 8/Listed-In Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public BpFamily? ListedInBpFamily; // listed_in_bp_family
}

/// <summary>
/// The relations "listed in" which test whether a value appears in a given column of
/// a table (upstream's <c>Tables::Relations::</c>).
/// </summary>
public static partial class TablesRelations
{
    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.ListedInBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, t, k, kr, tck) => Typecheck(cm, self, bp, t, k, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        f.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid, (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForProblemsBpfMtid,
            (BpfDescribeForProblems)((self, o, bp) => DescribeForProblems(cm, self, o, bp)));
    }

    public static BinaryPredicate? MakeListedInPredicate(CompilerModule cm, TableColumn? tc)
    {
        var bp = BinaryPredicates.MakePair(cm.Calculus, cm.Assertions.ListedInBpFamily!,
            BPTerms.New(null),
            BPTerms.New(KindSubjects.FromKind(cm, cm.Kinds.KTable)),
            Str.Literal("listed_in"), Str.Literal("lists-in"), null,
            Schemas.New(cm.Calculus, "(ct_1=ExistsTableRowCorr(ct_0=*2,%n,*1))",
                RTTableColumns.IdIname(cm, tc)), WordAssemblages.Lit0());
        return bp;
    }

    public static void SupplyKindForListedInTc(CompilerModule cm, BinaryPredicate? bp, Kind? K)
    {
        BPTerms.SetDomain(cm.Calculus, ref bp!.TermDetails[0], K);
        BPTerms.SetDomain(cm.Calculus, ref bp.Reversal!.TermDetails[1], K);
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms,
        Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck) => TypecheckPropositions.DeclineToMatch;

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0,
        ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) => 0;

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch)
    {
        if (task == BinaryPredicateFamilies.TestAtomTask) LocalVariables.AddTableLookup(cm);
        return 0;
    }

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp)
    {
        cm.Foundation.WriteTo(OUT, "the listed in relation");
        return 1;
    }
}
