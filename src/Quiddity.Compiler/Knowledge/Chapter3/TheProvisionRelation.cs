// Ported from Inform 7, knowledge module: Chapter 3/The Provision Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public BinaryPredicate? RProvision; // R_provision
    public BpFamily? ProvisionBpFamily; // provision_bp_family
}

public static partial class ProvisionRelation
{
    private const string Section = "Chapter 3/The Provision Relation.w";

    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Knowledge.ProvisionBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, terms, kot, kr, tck) => Typecheck(cm, self, bp, terms, kot, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, s0, sp0, s1, sp1) => Assert(cm, self, bp, (InferenceSubject?)s0, sp0, (InferenceSubject?)s1, sp1)));
        f.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid,
            (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, output, bp) => DescribeForIndex(cm, self, output, bp)));
    }

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n == 1)
        {
            cm.Knowledge.RProvision =
                BinaryPredicates.MakePair(cm.Calculus, cm.Knowledge.ProvisionBpFamily!,
                    BPTerms.New(null), BPTerms.New(null),
                    Str.Literal("provides"), null, null, null,
                    PreformUtilities.WordingOf(cm.Assertions.Nonterminals.RelationNames, AssertionsModule.ProvisionRelationName));
            BinaryPredicates.SetIndexDetails(cm.Knowledge.RProvision, "value", "property");
        }
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        if (KindsK.GetConstruct(kindsOfTerms[1]) == cm.Kinds.ConProperty) return KindsK.AlwaysMatch;
        if (terms[1].Variable >= 0 && KindsK.Eq(kindsOfTerms[1], cm.Kinds.KObject))
        {
            CoreProblems.QuoteKind(cm, 4, kindsOfTerms[1]);
            CoreStandardProblems.TcpProblem(cm, KnowledgeSigils.P("PM_BadProvidesEO", Section, 62), tck,
                "that asks whether something provides something, and in Inform 'to provide' " +
                "means that an object (or value) has a property attached - for instance, " +
                "containers provide the property 'carrying capacity'. But it has to be " +
                "a property with a value, not an either-or property like 'open' or 'lighted'. " +
                "This doesn't seem to be a property with a value.");
        }
        else
        {
            CoreProblems.QuoteKind(cm, 4, kindsOfTerms[1]);
            CoreStandardProblems.TcpProblem(cm, KnowledgeSigils.P("PM_BadProvides", Section, 70), tck,
                "that asks whether something provides something, and in Inform 'to provide' " +
                "means that an object (or value) has a property attached - for instance, " +
                "containers provide the property 'carrying capacity'. But it has to be " +
                "a property with a value. Here, what comes after 'provides' is %4 " +
                "rather than the name of a property with a value.");
        }
        return KindsK.NeverMatch;
    }

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        var prn = Rvalues.ToProperty(cm, spec1);
        if (infs0 is not null && prn is not null)
        {
            PropertyPermissions.Grant(cm, infs0, prn, 1);
            Instances.UpdateAdjectivalForms(cm, prn);
            return 1;
        }
        return 0;
    }

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch)
    {
        if (task == BinaryPredicateFamilies.TestAtomTask) return RTProperties.TestProvisionSchema(cm, asch);
        return 0;
    }

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        cm.Foundation.WriteTo(OUT, "provision");
}
