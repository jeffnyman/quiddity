// Ported from Inform 7, calculus module: Chapter 3/Binary Predicate Families.w,
// Chapter 3/Binary Predicate Term Details.w and Chapter 3/Binary Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Calculus;

/// <summary>
/// A family of binary predicates sharing an implementation of type-checking, asserting
/// and compilation (upstream's <c>bp_family</c>): a receiver for the method calls, which
/// are added to <see cref="Methods"/> under the <c>*Mtid</c> IDs of <see cref="BinaryPredicateFamilies"/>.
/// </summary>
public sealed class BpFamily : Allocated
{
    public MethodSet Methods { get; } = new();
}

/// <summary>Upstream's <c>STOCK_BPF_MTID</c> method.</summary>
public delegate void BpfStock(BpFamily f, int n);

/// <summary>Upstream's <c>TYPECHECK_BPF_MTID</c> method: the arrays have two entries, one for each term.</summary>
public delegate int BpfTypecheck(BpFamily f, BinaryPredicate bp, PcalcTerm[] terms, Kind?[] kindsOfTerms,
    Kind?[] kindsRequired, TcProblemKit tck);

/// <summary>Upstream's <c>ASSERT_BPF_MTID</c> method: the subjects are term domains.</summary>
public delegate int BpfAssert(BpFamily f, BinaryPredicate bp, object? subj0, ParseNode? spec0, object? subj1, ParseNode? spec1);

/// <summary>Upstream's <c>SCHEMA_BPF_MTID</c> method.</summary>
public delegate int BpfSchema(BpFamily f, int task, BinaryPredicate bp, AnnotatedI6Schema asch);

/// <summary>Upstream's <c>DESCRIBE_FOR_PROBLEMS_BPF_MTID</c> method.</summary>
public delegate int BpfDescribeForProblems(BpFamily f, TextStream? output, BinaryPredicate bp);

/// <summary>Upstream's <c>DESCRIBE_FOR_INDEX_BPF_MTID</c> method.</summary>
public delegate void BpfDescribeForIndex(BpFamily f, TextStream? output, BinaryPredicate bp);

/// <summary>Upstream's <c>BinaryPredicateFamilies::</c>.</summary>
public static class BinaryPredicateFamilies
{
    public const int StockBpfMtid = 11;
    public const int TypecheckBpfMtid = 12;
    public const int AssertBpfMtid = 13;
    public const int SchemaBpfMtid = 14;
    public const int DescribeForProblemsBpfMtid = 15;
    public const int DescribeForIndexBpfMtid = 16;

    /// <summary>Upstream's <c>NO_ATOM_TASKS</c>.</summary>
    public const int NoAtomTasks = 3;

    public const int TestAtomTask = 1;
    public const int NowAtomTrueTask = 2;
    public const int NowAtomFalseTask = 3;

    public static BpFamily New(CalculusModule m) => m.Foundation.Memory.Create<BpFamily>();

    /// <summary>
    /// Stage 1 of stocking up on relations, very early in the run, which allows built-in
    /// essentials such as equality to be created.
    /// </summary>
    public static void FirstStock(CalculusModule m)
    {
        UnaryPredicateFamilies.Stock(m, 1);
        foreach (var f in m.Foundation.Memory.LoopOver<BpFamily>())
            f.Methods.VoidCall<BpfStock>(StockBpfMtid, fn => fn(f, 1));
    }

    /// <summary>Stage 2, when the world model is complete but before code is compiled.</summary>
    public static void SecondStock(CalculusModule m)
    {
        UnaryPredicateFamilies.Stock(m, 2);
        foreach (var f in m.Foundation.Memory.LoopOver<BpFamily>())
            f.Methods.VoidCall<BpfStock>(StockBpfMtid, fn => fn(f, 2));
    }

    public static int Typecheck(BinaryPredicate bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired,
        TcProblemKit tck)
    {
        var f = bp.RelationFamily;
        if (f is null) return 0;
        return f.Methods.IntCall<BpfTypecheck>(TypecheckBpfMtid, fn => fn(f, bp, terms, kindsOfTerms, kindsRequired, tck));
    }

    public static int Assert(BinaryPredicate bp, object? subj0, ParseNode? spec0, object? subj1, ParseNode? spec1)
    {
        var f = bp.RelationFamily;
        if (f is null) return 0;
        return f.Methods.IntCall<BpfAssert>(AssertBpfMtid, fn => fn(f, bp, subj0, spec0, subj1, spec1));
    }

    public static I6Schema? GetSchema(int task, BinaryPredicate bp, AnnotatedI6Schema asch)
    {
        var f = bp.RelationFamily;
        var rv = f is null ? 0 : f.Methods.IntCall<BpfSchema>(SchemaBpfMtid, fn => fn(f, task, bp, asch));
        if (rv == 0 && task != 0) asch.Schema = bp.TaskFunctions[task];
        return asch.Schema;
    }

    public static void DescribeForProblems(CalculusModule m, TextStream? output, BinaryPredicate bp)
    {
        var fm = m.Foundation;
        var f = bp.RelationFamily;
        var success = f is null ? 0 : f.Methods.IntCall<BpfDescribeForProblems>(DescribeForProblemsBpfMtid, fn => fn(f, output, bp));
        if (success == 2) return; // NOT_APPLICABLE
        if (success == 0)
        {
            if (WordAssemblages.Nonempty(bp.RelationName)) fm.WriteTo(output, "the %A", bp.RelationName);
            else fm.WriteTo(output, "a");
            fm.WriteTo(output, " relation");
        }
        var k0 = BinaryPredicates.TermKind(m, bp, 0) ?? m.Kinds.KObject;
        var k1 = BinaryPredicates.TermKind(m, bp, 1) ?? m.Kinds.KObject;
        fm.WriteTo(output, " (between ");
        if (Quiddity.Kinds.Kinds.Eq(k0, k1))
        {
            KindsTextual.WritePlural(m.Kinds, output, k0);
        }
        else
        {
            KindsTextual.WriteArticled(m.Kinds, output, k0);
            fm.WriteTo(output, " and ");
            KindsTextual.WriteArticled(m.Kinds, output, k1);
        }
        fm.WriteTo(output, ")");
    }

    public static void DescribeForIndex(TextStream? output, BinaryPredicate bp)
    {
        var f = bp.RelationFamily;
        f?.Methods.VoidCall<BpfDescribeForIndex>(DescribeForIndexBpfMtid, fn => fn(f, output, bp));
    }
}

/// <summary>
/// The requirements on one term of a binary predicate (upstream's <c>bp_term_details</c>,
/// held by value). <see cref="ImpliesInfs"/> is a term domain: a kind in <c>calculus-test</c>,
/// an inference subject in <c>inform7</c>.
/// </summary>
public struct BpTermDetails
{
    /// <summary>The "(called...)" name, if any exists.</summary>
    public Wording CalledName;

    /// <summary>The domain of values allowed.</summary>
    public object? ImpliesInfs;

    /// <summary>The kind of these values.</summary>
    public Kind? ImpliesKind;

    /// <summary>Where one term can be deduced from the other.</summary>
    public I6Schema? FunctionOfOther;

    /// <summary>Usually null, but if not, used in the Phrasebook index.</summary>
    public string? IndexTermAs;
}

/// <summary>Upstream's <c>BPTerms::</c>.</summary>
public static class BPTerms
{
    public static BpTermDetails New(object? infs) => new()
    {
        CalledName = Wordings.EmptyWording,
        FunctionOfOther = null,
        ImpliesInfs = infs,
        ImpliesKind = null,
        IndexTermAs = null,
    };

    public static BpTermDetails NewKind(Kind? k) => new()
    {
        CalledName = Wordings.EmptyWording,
        FunctionOfOther = null,
        ImpliesInfs = null,
        ImpliesKind = k,
        IndexTermAs = null,
    };

    /// <summary>The fuller version, including the inessentials.</summary>
    public static BpTermDetails NewFull(object? infs, Kind? k, Wording cw, I6Schema? f)
    {
        var bptd = New(infs);
        bptd.ImpliesKind = k;
        bptd.CalledName = cw;
        bptd.FunctionOfOther = f;
        return bptd;
    }

    /// <summary>For predicates created before their domains are known.</summary>
    public static void SetDomain(CalculusModule m, ref BpTermDetails bptd, Kind? k)
    {
        bptd.ImpliesKind = k;
        bptd.ImpliesInfs = m.TermDomainFromKind!(k);
    }

    public static void SetFunction(ref BpTermDetails bptd, I6Schema? f) => bptd.FunctionOfOther = f;

    public static I6Schema? GetFunction(in BpTermDetails bptd) => bptd.FunctionOfOther;

    public static Kind? Kind(CalculusModule m, in BpTermDetails bptd)
    {
        if (bptd.ImpliesKind is not null) return bptd.ImpliesKind;
        return m.TermDomainToKind!(bptd.ImpliesInfs);
    }

    /// <summary>The textual name, for the table of relations in the index.</summary>
    public static void Index(CalculusModule m, TextStream? output, in BpTermDetails bptd)
    {
        var f = m.Foundation;
        if (bptd.IndexTermAs is not null) { f.WriteTo(output, "%s", bptd.IndexTermAs); return; }
        var w = Wordings.EmptyWording;
        if (bptd.ImpliesInfs is not null) w = m.TermDomainWording!(bptd.ImpliesInfs);
        if (Wordings.Nonempty(w)) f.WriteTo(output, "%W", w); else f.WriteTo(output, "--");
    }
}

/// <summary>
/// A binary predicate (upstream's <c>binary_predicate</c>), the data structure beneath an
/// Inform relation. Upstream loops over these and logs their allocation IDs. It is what
/// the linguistics module's verbs mean (upstream's <c>VERB_MEANING_LINGUISTICS_TYPE</c>).
/// </summary>
public sealed class BinaryPredicate : Allocated, IVerbMeaningRelation
{
    public BpFamily? RelationFamily;

    /// <summary>Details for particular kinds of relation (upstream's <c>family_specific</c>).</summary>
    public object? FamilySpecific;

    /// <summary>The relation's name, which might have length 0.</summary>
    public WordAssemblage RelationName;

    /// <summary>Where declared in the source text.</summary>
    public ParseNode? BpCreatedAt;

    /// <summary>Used when printing propositions to the debugging log.</summary>
    public TextStream? DebuggingLogName { get; set; }

    /// <summary>0 is the left term, 1 is the right.</summary>
    public readonly BpTermDetails[] TermDetails = new BpTermDetails[2];

    public BinaryPredicate? Reversal;

    /// <summary>Was this created directly, or is it the reversal of another?</summary>
    public bool RightWayRound;

    /// <summary>How to compile code which tests or forces this to be true or false.</summary>
    public readonly I6Schema?[] TaskFunctions = new I6Schema?[4];

    /// <summary>If not null, optimise loops using the object tree.</summary>
    public string? LoopParentOptimisationProviso;

    /// <summary>If not null, the function iterating through contents.</summary>
    public string? LoopParentOptimisationRanger;

    /// <summary>What we know about these relationships: in Inform, an inference subject.</summary>
    public object? KnowledgeAboutBp;

    /// <summary>The runtime module's compilation data (upstream's <c>compilation_data</c>, core only).</summary>
    public object? CompilationData;
}

/// <summary>Upstream's <c>BinaryPredicates::</c>.</summary>
public static class BinaryPredicates
{
    public static Kind Kind(CalculusModule m, BinaryPredicate bp)
    {
        var km = m.Kinds;
        if (bp == m.REquality) return Quiddity.Kinds.Kinds.BinaryCon(km, km.ConRelation!, km.KValue, km.KValue);
        if (bp == m.REmpty) return Quiddity.Kinds.Kinds.BinaryCon(km, km.ConRelation!, km.KValue, km.KValue);
        var k0 = TermKind(m, bp, 0) ?? km.KObject;
        var k1 = TermKind(m, bp, 1) ?? km.KObject;
        return Quiddity.Kinds.Kinds.BinaryCon(km, km.ConRelation!, k0, k1);
    }

    public static Kind? TermKind(CalculusModule m, BinaryPredicate? bp, int t)
    {
        if (bp is null) return InternalErrorException.Raise<Kind?>("tried to find kind of null relation", "services/calculus-module/Chapter 3/Binary Predicates.w", 123);
        return BPTerms.Kind(m, bp.TermDetails[t]);
    }

    public static I6Schema? GetTermAsFnOfOther(BinaryPredicate? bp, int t)
    {
        if (bp is null) return InternalErrorException.Raise<I6Schema?>("tried to find function of null relation", "services/calculus-module/Chapter 3/Binary Predicates.w", 127);
        return bp.TermDetails[t].FunctionOfOther;
    }

    public static void SetIndexDetails(BinaryPredicate bp, string? left, string? right)
    {
        if (left is not null)
        {
            bp.TermDetails[0].IndexTermAs = left;
            bp.Reversal!.TermDetails[1].IndexTermAs = left;
        }
        if (right is not null)
        {
            bp.TermDetails[1].IndexTermAs = right;
            bp.Reversal!.TermDetails[0].IndexTermAs = right;
        }
    }

    /// <summary>
    /// Makes the equality relation, the one predicate not made in a matched pair: it is
    /// its own reversal, and its terms impose no restrictions at all.
    /// </summary>
    public static BinaryPredicate MakeEquality(CalculusModule m, BpFamily family, WordAssemblage wa)
    {
        var bp = MakeSingle(m, family, BPTerms.New(null), BPTerms.New(null), Str.Literal("is"), null, null, wa);
        bp.Reversal = bp;
        bp.RightWayRound = true;
        m.BinaryPredicateCreated?.Invoke(bp, wa);
        return bp;
    }

    /// <summary>
    /// Makes a matched pair, each the reversal of the other; returns the one which is the
    /// right way round.
    /// </summary>
    public static BinaryPredicate MakePair(CalculusModule m, BpFamily family, BpTermDetails leftTerm,
        BpTermDetails rightTerm, TextStream? name, TextStream? namer, I6Schema? mtf, I6Schema? tf,
        WordAssemblage sourceName)
    {
        var f = m.Foundation;
        var n = Str.New();
        var nr = Str.New();
        Str.Copy(n, name);
        if (Str.Len(n) == 0) f.WriteTo(n, "nameless");
        Str.Copy(nr, namer);
        if (Str.Len(nr) == 0) f.WriteTo(nr, "%S-r", n);

        var bp = MakeSingle(m, family, leftTerm, rightTerm, n, mtf, tf, sourceName);
        var bpr = MakeSingle(m, family, rightTerm, leftTerm, nr, null, null, WordAssemblages.Lit0());

        bp.Reversal = bpr;
        bpr.Reversal = bp;
        bp.RightWayRound = true;
        bpr.RightWayRound = false;

        if (WordAssemblages.Nonempty(sourceName)) m.BinaryPredicateCreated?.Invoke(bp, sourceName);

        return bp;
    }

    /// <summary>Should only ever be called from the two functions above.</summary>
    public static BinaryPredicate MakeSingle(CalculusModule m, BpFamily family, BpTermDetails leftTerm,
        BpTermDetails rightTerm, TextStream? name, I6Schema? mtf, I6Schema? tf, WordAssemblage rn)
    {
        var bp = m.Foundation.Memory.Create<BinaryPredicate>();
        bp.RelationFamily = family;
        bp.RelationName = rn;
        bp.BpCreatedAt = m.Syntax.CurrentSentence;
        bp.DebuggingLogName = Str.Duplicate(name);

        bp.TermDetails[0] = leftTerm;
        bp.TermDetails[1] = rightTerm;

        // the reversal and the right_way_round field must be set by the caller

        bp.TaskFunctions[0] = null; // not used: there's no task 0
        bp.TaskFunctions[BinaryPredicateFamilies.TestAtomTask] = tf;
        bp.TaskFunctions[BinaryPredicateFamilies.NowAtomTrueTask] = mtf;
        bp.TaskFunctions[BinaryPredicateFamilies.NowAtomFalseTask] = null;
        bp.LoopParentOptimisationProviso = null;
        bp.LoopParentOptimisationRanger = null;

        bp.KnowledgeAboutBp = m.CoreModulePresent ? m.NewRelationSubject?.Invoke(bp) : null;

        bp.FamilySpecific = null;

        if (m.CoreModulePresent) bp.CompilationData = m.NewBpCompilationData?.Invoke(bp);

        return bp;
    }

    public static void LogTermDetails(CalculusModule m, TextStream? output, in BpTermDetails bptd, int i)
    {
        var f = m.Foundation;
        f.WriteTo(output, "  function(%d): $i\n", i, bptd.FunctionOfOther);
        if (Wordings.Nonempty(bptd.CalledName)) f.WriteTo(output, "  term %d is '%W'\n", i, bptd.CalledName);
        if (bptd.ImpliesInfs is not null)
        {
            var w = m.TermDomainWording!(bptd.ImpliesInfs);
            if (Wordings.Nonempty(w)) f.WriteTo(output, "  term %d has domain %W\n", i, w);
        }
    }

    /// <summary>Upstream's <c>BinaryPredicates::log</c>, writing to <paramref name="output"/> rather than the debugging log.</summary>
    public static void Log(CalculusModule m, TextStream? output, BinaryPredicate? bp)
    {
        var f = m.Foundation;
        if (bp is null) { f.WriteTo(output, "<null-BP>\n"); return; }
        if (m.CoreModulePresent)
            f.WriteTo(output, "BP%d <%S> - %s way round - %s\n", bp.AllocationId, bp.DebuggingLogName,
                bp.RightWayRound ? "right" : "wrong", m.ExplicitRelationFormToText?.Invoke(bp));
        else
            f.WriteTo(output, "BP%d <%S> - %s way round\n", bp.AllocationId, bp.DebuggingLogName,
                bp.RightWayRound ? "right" : "wrong");
        for (var i = 0; i < 2; i++) LogTermDetails(m, output, bp.TermDetails[i], i);
        f.WriteTo(output, "  test: $i\n", bp.TaskFunctions[BinaryPredicateFamilies.TestAtomTask]);
        f.WriteTo(output, "  make true: $i\n", bp.TaskFunctions[BinaryPredicateFamilies.NowAtomTrueTask]);
        f.WriteTo(output, "  make false: $i\n", bp.TaskFunctions[BinaryPredicateFamilies.NowAtomFalseTask]);
    }

    public static TextStream? GetLogName(BinaryPredicate bp) => bp.DebuggingLogName;

    public static ParseNode? GetBpCreatedAt(BinaryPredicate bp) => bp.BpCreatedAt;

    public static BinaryPredicate? GetReversal(CalculusModule m, BinaryPredicate? bp)
    {
        if (bp is null) return InternalErrorException.Raise<BinaryPredicate?>("tried to find reversal of null relation", "services/calculus-module/Chapter 3/Binary Predicates.w", 306);
        return bp.Reversal;
    }

    public static bool IsTheWrongWayRound(BinaryPredicate? bp) => bp is not null && !bp.RightWayRound;

    public static I6Schema? GetTestFunction(BinaryPredicate bp) => bp.TaskFunctions[BinaryPredicateFamilies.TestAtomTask];

    public static bool CanBeMadeTrueAtRuntime(BinaryPredicate bp) =>
        bp.TaskFunctions[BinaryPredicateFamilies.NowAtomTrueTask] is not null ||
        bp.Reversal!.TaskFunctions[BinaryPredicateFamilies.NowAtomTrueTask] is not null;

    /// <summary>
    /// Provides, if possible, a schema for a loop header which loops <c>*1</c> over all
    /// <c>x</c> such that <c>R(x, *2)</c>.
    /// </summary>
    public static bool WriteOptimisedLoopSchema(CalculusModule m, I6Schema sch, BinaryPredicate? bp)
    {
        if (bp is null) return false;
        if (bp.LoopParentOptimisationRanger is not null)
        {
            Schemas.Modify(m, sch, "for (*1=%s(*2): *1: *1=%s(*2,*1))",
                bp.LoopParentOptimisationRanger, bp.LoopParentOptimisationRanger);
            return true;
        }
        if (bp.LoopParentOptimisationProviso is not null)
        {
            Schemas.Modify(m, sch, "objectloop (*1 in *2) if (%s(*1)==parent(*1))",
                bp.LoopParentOptimisationProviso);
            return true;
        }
        return false;
    }
}

public sealed partial class CalculusModule
{
    /// <summary>The core module's <c>RelationSubjects::new</c>, giving a predicate its inference subject.</summary>
    public Func<BinaryPredicate, object?>? NewRelationSubject { get; set; }

    /// <summary>The runtime module's <c>RTRelations::new_compilation_data</c>.</summary>
    public Func<BinaryPredicate, object?>? NewBpCompilationData { get; set; }

    /// <summary>The core module's <c>ExplicitRelations::form_to_text</c>, used in logging.</summary>
    public Func<BinaryPredicate, string?>? ExplicitRelationFormToText { get; set; }
}
