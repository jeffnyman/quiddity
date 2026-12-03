// Ported from Inform 7, calculus module: Chapter 2/Unary Predicate Families.w and
// Chapter 2/Unary Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;
using Quiddity.Words;

namespace Quiddity.Calculus;

/// <summary>
/// A family of unary predicates sharing an implementation (upstream's <c>up_family</c>):
/// a receiver for the method calls, which are added to <see cref="Methods"/> under the
/// <c>*Mtid</c> IDs of <see cref="UnaryPredicateFamilies"/>.
/// </summary>
public sealed class UpFamily : Allocated
{
    public MethodSet Methods { get; } = new();
}

/// <summary>Upstream's <c>STOCK_UPF_MTID</c> method.</summary>
public delegate void UpfStock(UpFamily f, int n);

/// <summary>Upstream's <c>TYPECHECK_UPF_MTID</c> method.</summary>
public delegate int UpfTypecheck(UpFamily f, UnaryPredicate up, PcalcProp prop, VariableTypeAssignment vta, TcProblemKit tck);

/// <summary>Upstream's <c>TESTABLE_UPF_MTID</c> method.</summary>
public delegate int UpfTestable(UpFamily f, UnaryPredicate up);

/// <summary>Upstream's <c>TEST_UPF_MTID</c> method: <paramref name="about"/> is a term domain.</summary>
public delegate int UpfTest(UpFamily f, UnaryPredicate up, object? about);

/// <summary>Upstream's <c>ASSERT_UPF_MTID</c> method.</summary>
public delegate void UpfAssert(UpFamily f, UnaryPredicate up, int nowNegated, PcalcProp? pl);

/// <summary>Upstream's <c>SCHEMA_UPF_MTID</c> method.</summary>
public delegate void UpfSchema(UpFamily f, int task, UnaryPredicate up, AnnotatedI6Schema asch, Kind? k);

/// <summary>Upstream's <c>INFER_KIND_UPF_MTID</c> method.</summary>
public delegate void UpfInferKind(UpFamily f, UnaryPredicate up, ref Kind? k);

/// <summary>Upstream's <c>LOG_UPF_MTID</c> method.</summary>
public delegate void UpfLog(UpFamily f, TextStream? output, UnaryPredicate up);

/// <summary>
/// Upstream's <c>variable_type_assignment</c>: the kind assigned to each of the 26
/// variables.
/// </summary>
public sealed class VariableTypeAssignment
{
    public Kind?[] AssignedKinds { get; } = new Kind?[26];
}

/// <summary>Upstream's <c>UnaryPredicateFamilies::</c>.</summary>
public static class UnaryPredicateFamilies
{
    public const int StockUpfMtid = 1;
    public const int TypecheckUpfMtid = 2;
    public const int TestableUpfMtid = 3;
    public const int TestUpfMtid = 4;
    public const int AssertUpfMtid = 5;
    public const int SchemaUpfMtid = 6;
    public const int InferKindUpfMtid = 7;
    public const int LogUpfMtid = 8;

    public static UpFamily New(CalculusModule m) => m.Foundation.Memory.Create<UpFamily>();

    public static void Stock(CalculusModule m, int n)
    {
        foreach (var f in m.Foundation.Memory.LoopOver<UpFamily>())
            f.Methods.VoidCall<UpfStock>(StockUpfMtid, fn => fn(f, n));
    }

    public static int Typecheck(UnaryPredicate up, PcalcProp prop, VariableTypeAssignment vta, TcProblemKit tck)
    {
        var f = up.Family;
        if (f is null) return 0;
        return f.Methods.IntCall<UpfTypecheck>(TypecheckUpfMtid, fn => fn(f, up, prop, vta, tck));
    }

    public static int Testable(UnaryPredicate up)
    {
        var f = up.Family;
        if (f is null) return 0;
        return f.Methods.IntCall<UpfTestable>(TestableUpfMtid, fn => fn(f, up));
    }

    public static int Test(UnaryPredicate up, object? about)
    {
        var f = up.Family;
        if (f is null) return 0;
        return f.Methods.IntCall<UpfTest>(TestUpfMtid, fn => fn(f, up, about));
    }

    public static void Assert(UnaryPredicate up, int nowNegated, PcalcProp? pl)
    {
        var f = up.Family;
        f?.Methods.VoidCall<UpfAssert>(AssertUpfMtid, fn => fn(f, up, nowNegated, pl));
    }

    public static void GetSchema(int task, UnaryPredicate up, AnnotatedI6Schema asch, Kind? k)
    {
        var f = up.Family;
        f?.Methods.VoidCall<UpfSchema>(SchemaUpfMtid, fn => fn(f, task, up, asch, k));
    }

    public static Kind? InferKind(UnaryPredicate up)
    {
        Kind? k = null;
        var f = up.Family;
        f?.Methods.VoidCall<UpfInferKind>(InferKindUpfMtid, fn => fn(f, up, ref k));
        return k;
    }

    public static void Log(CalculusModule m, TextStream? output, UnaryPredicate up)
    {
        var f = up.Family;
        f?.Methods.VoidCall<UpfLog>(LogUpfMtid, fn => fn(f, output, up));
    }
}

/// <summary>
/// A unary predicate (upstream's <c>unary_predicate</c>), true or false of a single term.
/// </summary>
public sealed class UnaryPredicate
{
    public UpFamily? Family;
    public Kind? AssertKind;

    /// <summary>For kind predicates only: arises from a composite determiner and noun, such as "somewhere".</summary>
    public bool Composited;

    /// <summary>For kind predicates only: arises from an unarticled usage, such as "vehicle" rather than "a vehicle".</summary>
    public bool Unarticled;

    /// <summary>For calling predicates only.</summary>
    public Wording CallingName;

    /// <summary>For adjectival predicates only.</summary>
    public int Lcon;
}

/// <summary>Upstream's <c>UnaryPredicates::</c>.</summary>
public static class UnaryPredicates
{
    public static UnaryPredicate New(UpFamily f) => new()
    {
        Family = f,
        AssertKind = null,
        Lcon = 0,
        CallingName = Wordings.EmptyWording,
    };

    public static void Log(CalculusModule m, UnaryPredicate up) =>
        UnaryPredicateFamilies.Log(m, m.Foundation.DebugLog, up);

    /// <summary>When deep-copying propositions, we also deep-copy their unary predicates.</summary>
    public static UnaryPredicate Copy(UnaryPredicate upFrom) => new()
    {
        Family = upFrom.Family,
        AssertKind = upFrom.AssertKind,
        Composited = upFrom.Composited,
        Unarticled = upFrom.Unarticled,
        CallingName = upFrom.CallingName,
        Lcon = upFrom.Lcon,
    };
}
