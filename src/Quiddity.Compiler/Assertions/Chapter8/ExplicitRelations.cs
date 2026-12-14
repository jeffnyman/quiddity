// Ported from Inform 7, assertions module: Chapter 8/Explicit Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>explicit_bp_data</c>.</summary>
public sealed class ExplicitBpData : Allocated
{
    public int FormOfRelation;
    public Property? I6StorageProperty;
    public EquivalenceBpData? EquivData;
    public InterName? V2vBitmapIname;
    public int StoreDynamically;
}

public sealed partial class AssertionsModule
{
    public const int RelationImplicit = -1; // Relation_Implicit
    public const int RelationOtoO = 1; // Relation_OtoO
    public const int RelationOtoV = 2; // Relation_OtoV
    public const int RelationVtoO = 3; // Relation_VtoO
    public const int RelationVtoV = 4; // Relation_VtoV
    public const int RelationSymOtoO = 5; // Relation_Sym_OtoO
    public const int RelationSymVtoV = 6; // Relation_Sym_VtoV
    public const int RelationEquiv = 7; // Relation_Equiv

    public BpFamily? ExplicitBpFamily; // explicit_bp_family
    public BpFamily? ByFunctionBpFamily; // by_function_bp_family
}

/// <summary>
/// Relations declared explicitly in the source text, with "relates" (upstream's
/// <c>ExplicitRelations::</c>).
/// </summary>
public static partial class ExplicitRelations
{
    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.ExplicitBpFamily = f;
        AddMethods(cm, f, DescribeForIndex);
        var g = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.ByFunctionBpFamily = g;
        AddMethods(cm, g, RELBrDescribeBriefly);
    }

    private static void AddMethods(CompilerModule cm, BpFamily f,
        Action<CompilerModule, BpFamily?, TextStream?, BinaryPredicate?> describeForIndex)
    {
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, t, k, kr, tck) => Typecheck(cm, self, bp, t, k, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        f.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid, (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForProblemsBpfMtid,
            (BpfDescribeForProblems)((self, o, bp) => DescribeForProblems(cm, self, o, bp)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, o, bp) => describeForIndex(cm, self, o, bp)));
    }

    private static ExplicitBpData ED(BinaryPredicate bp) => (ExplicitBpData)bp.FamilySpecific!;

    /// <summary>Upstream returns <c>TRUE</c> whether or not the relation is explicit.</summary>
    public static int IsExplicitWithRuntimeStorage(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily == cm.Assertions.ExplicitBpFamily) return 1;
        return 1;
    }

    public static int AllowArbitraryAssertions(CompilerModule cm, BinaryPredicate? bp)
    {
        var f = GetFormOfRelation(cm, bp);
        if (f == AssertionsModule.RelationEquiv) return 1;
        if (f == AssertionsModule.RelationVtoV) return 1;
        if (f == AssertionsModule.RelationSymVtoV) return 1;
        return 0;
    }

    public static void StoreDynamically(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily == cm.Assertions.ExplicitBpFamily) ED(bp).StoreDynamically = 1;
        else InternalErrorException.Raise("not explicit", "inform7/assertions-module/Chapter 8/Explicit Relations.w", 71);
    }

    public static int StoredDynamically(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily == cm.Assertions.ExplicitBpFamily) return ED(bp).StoreDynamically;
        return 0;
    }

    public static int RelatesValuesNotObjects(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily == cm.Assertions.ExplicitBpFamily)
        {
            var K = BinaryPredicates.Kind(cm.Calculus, bp);
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out var K0, out var K1);
            if ((KindsBehaviour.IsObject(cm.Kinds, K0)) && (KindsBehaviour.IsObject(cm.Kinds, K1)))
                return 0;
            return 1;
        }
        return 0;
    }

    public static BinaryPredicate? MakePairSketchily(CompilerModule cm, WordAssemblage wa)
    {
        var relname = Str.New();
        cm.Foundation.WriteTo(relname, "%V", WordAssemblages.FirstWord(in wa));
        var bp = BinaryPredicates.MakePair(cm.Calculus, cm.Assertions.ExplicitBpFamily!,
            BPTerms.New(null), BPTerms.New(null),
            relname, null, null, null, wa);
        var ed = cm.Foundation.Memory.Create<ExplicitBpData>();
        bp.FamilySpecific = ed;
        bp.Reversal!.FamilySpecific = ed;

        ed.EquivData = null;
        ed.I6StorageProperty = null;
        ed.FormOfRelation = AssertionsModule.RelationOtoO;
        ed.V2vBitmapIname = null;
        ed.StoreDynamically = 0;

        return bp;
    }

    public static Property? GetI6StorageProperty(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily != cm.Assertions.ExplicitBpFamily) return null;
        return ED(bp).I6StorageProperty;
    }

    public static int GetFormOfRelation(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily != cm.Assertions.ExplicitBpFamily) return AssertionsModule.RelationImplicit;
        return ED(bp).FormOfRelation;
    }

    public static string? FormToText(CompilerModule cm, BinaryPredicate? bp)
    {
        switch (GetFormOfRelation(cm, bp))
        {
            case AssertionsModule.RelationOtoO: return "Relation_OtoO";
            case AssertionsModule.RelationOtoV: return "Relation_OtoV";
            case AssertionsModule.RelationVtoO: return "Relation_VtoO";
            case AssertionsModule.RelationVtoV: return "Relation_VtoV";
            case AssertionsModule.RelationSymOtoO: return "Relation_Sym_OtoO";
            case AssertionsModule.RelationSymVtoV: return "Relation_Sym_VtoV";
            case AssertionsModule.RelationEquiv: return "Relation_Equiv";
            default: return "Relation_Implicit";
        }
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms,
        Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck) => TypecheckPropositions.DeclineToMatch;

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0,
        ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        // Reject non-assertable relations
        if (!BinaryPredicates.CanBeMadeTrueAtRuntime(bp!))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_Unassertable2", "inform7/assertions-module/Chapter 8/Explicit Relations.w", 189),
                "the relationship you describe is not exact enough",
                "so that I do not know how to make this assertion come true. " +
                "For instance, saying 'The Study is adjacent to the Hallway.' " +
                "is not good enough because I need to know in what direction: " +
                "is it east of the Hallway, perhaps, or west?");
            return 1;
        }
        if (StoredDynamically(cm, bp) != 0)
        {
            RelationInferences.DrawSpec(cm, bp, spec0, spec1);
            return 1;
        }
        else
        {
            if ((infs0 is null) || (infs1 is null))
            {
                // Reject relationship with nothing
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_CantRelateNothing", "inform7/assertions-module/Chapter 8/Explicit Relations.w", 199),
                    "the relationship you describe seems to be with nothing",
                    "which does not really make sense. 'Nothing' looks like a noun, " +
                    "but really Inform uses it to mean the absence of one, so it's " +
                    "against the rules to say something like 'Mr Cogito disputes nothing' " +
                    "to try to put 'Mr Cogito' and 'nothing' into a relationship.");
                return 1;
            }
            if (AllowArbitraryAssertions(cm, bp) != 0)
            {
                RelationInferences.Draw(cm, bp, infs0, infs1);
                if ((GetFormOfRelation(cm, bp) == AssertionsModule.RelationSymVtoV) && (infs0 != infs1))
                    RelationInferences.Draw(cm, bp, infs1, infs0);
                return 1;
            }
            if (IsExplicitWithRuntimeStorage(cm, bp) != 0)
            {
                InferPropertyBasedRelation(cm, bp, infs1, infs0);
                if ((GetFormOfRelation(cm, bp) == AssertionsModule.RelationSymOtoO) && (infs0 != infs1))
                    InferPropertyBasedRelation(cm, bp, infs0, infs1);
                return 1;
            }
        }
        return 0;
    }

    public static void InferPropertyBasedRelation(CompilerModule cm, BinaryPredicate? bp, InferenceSubject? infs0,
        InferenceSubject? infs1)
    {
        if (GetFormOfRelation(cm, bp) == AssertionsModule.RelationVtoO)
            (infs0, infs1) = (infs1, infs0);
        var prn = GetI6StorageProperty(cm, bp);
        PropertyInferences.Draw(cm, infs0, prn, InferenceSubjects.AsConstant(cm, infs1));
    }

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) => 0;

    public static int DescribeForProblems(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) => 0;

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp)
    {
        switch (GetFormOfRelation(cm, bp))
        {
            case AssertionsModule.RelationOtoO: cm.Foundation.WriteTo(OUT, "one-to-one"); break;
            case AssertionsModule.RelationOtoV: cm.Foundation.WriteTo(OUT, "one-to-various"); break;
            case AssertionsModule.RelationVtoO: cm.Foundation.WriteTo(OUT, "various-to-one"); break;
            case AssertionsModule.RelationVtoV: cm.Foundation.WriteTo(OUT, "various-to-various"); break;
            case AssertionsModule.RelationSymOtoO: cm.Foundation.WriteTo(OUT, "one-to-another"); break;
            case AssertionsModule.RelationSymVtoV: cm.Foundation.WriteTo(OUT, "various-to-each-other"); break;
            case AssertionsModule.RelationEquiv: cm.Foundation.WriteTo(OUT, "in groups"); break;
        }
    }

    public static void RELBrDescribeBriefly(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        cm.Foundation.WriteTo(OUT, "defined");
}
