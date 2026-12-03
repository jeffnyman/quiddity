// Ported from Inform 7, calculus module: Chapter 2/Kind Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;

namespace Quiddity.Calculus;

/// <summary>
/// The predicates <c>kind=K</c> for membership of a kind (upstream's <c>KindPredicates::</c>),
/// all in the family <see cref="CalculusModule.KindUpFamily"/>.
/// </summary>
public static class KindPredicates
{
    public static void Start(CalculusModule m)
    {
        var f = UnaryPredicateFamilies.New(m);
        m.KindUpFamily = f;
        f.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, output, up) => LogKind(m, self, output, up)));
        f.Methods.Add(UnaryPredicateFamilies.InferKindUpfMtid, (UpfInferKind)InferKind);
        f.Methods.Add(UnaryPredicateFamilies.TestableUpfMtid, (UpfTestable)Testable);
        f.Methods.Add(UnaryPredicateFamilies.TestUpfMtid, (UpfTest)Test);
    }

    public static PcalcProp NewAtom(CalculusModule m, Kind? k, PcalcTerm t)
    {
        var up = UnaryPredicates.New(m.KindUpFamily);
        up.AssertKind = k;
        return Atoms.UnaryPredicateNew(up, t);
    }

    private static UnaryPredicate? KindUp(CalculusModule m, PcalcProp? prop)
    {
        if (prop is not null && prop.Element == Atoms.PredicateAtom && prop.Arity == 1)
        {
            var up = Atoms.ToUnaryPredicate(prop);
            if (up.Family == m.KindUpFamily) return up;
        }
        return null;
    }

    public static bool IsKindAtom(CalculusModule m, PcalcProp? prop) => KindUp(m, prop) is not null;

    public static Kind? GetKind(CalculusModule m, PcalcProp? prop) => KindUp(m, prop)?.AssertKind;

    /// <summary>
    /// Composited kind predicates represent composites of quantifiers with common nouns:
    /// for example, "everyone" is a composite meaning "every person".
    /// </summary>
    public static PcalcProp NewCompositedAtom(CalculusModule m, Kind? k, PcalcTerm t)
    {
        var up = UnaryPredicates.New(m.KindUpFamily);
        up.AssertKind = k;
        up.Composited = true;
        return Atoms.UnaryPredicateNew(up, t);
    }

    public static bool IsCompositedAtom(CalculusModule m, PcalcProp? prop) => KindUp(m, prop)?.Composited == true;

    public static void SetComposited(CalculusModule m, PcalcProp? prop, bool state)
    {
        var up = KindUp(m, prop);
        if (up is not null) up.Composited = state;
    }

    /// <summary>Unarticled kinds are those which were introduced without an article, in the linguistic sense.</summary>
    public static bool IsUnarticledAtom(CalculusModule m, PcalcProp? prop) => KindUp(m, prop)?.Unarticled == true;

    public static void SetUnarticled(CalculusModule m, PcalcProp? prop, bool state)
    {
        var up = KindUp(m, prop);
        if (up is not null) up.Unarticled = state;
    }

    private static void InferKind(UpFamily self, UnaryPredicate up, ref Kind? k) => k = up.AssertKind;

    /// <summary>
    /// <c>kind=K</c> predicates can always be determined at compile time, and are always
    /// true, since the test is made only after a proposition has been type-checked.
    /// </summary>
    private static int Testable(UpFamily self, UnaryPredicate up) => 1;

    private static int Test(UpFamily self, UnaryPredicate up, object? about) => 1;

    private static void LogKind(CalculusModule m, UpFamily self, TextStream? output, UnaryPredicate up)
    {
        var f = m.Foundation;
        if (!Streams.I6EscapesEnabled(output)) f.WriteTo(output, "kind=");
        f.WriteTo(output, "%u", up.AssertKind);
        if (!Streams.I6EscapesEnabled(output) && up.Composited) f.WriteTo(output, "_c");
        if (!Streams.I6EscapesEnabled(output) && up.Unarticled) f.WriteTo(output, "_u");
    }
}
