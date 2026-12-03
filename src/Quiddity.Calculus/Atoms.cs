// Ported from Inform 7, calculus module: Chapter 4/Atomic Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Linguistics;
using Quiddity.Syntax;

namespace Quiddity.Calculus;

/// <summary>
/// An atom of a proposition, and the front of the list of atoms which follow it through
/// <see cref="Next"/> (upstream's <c>pcalc_prop</c>).
/// </summary>
public sealed class PcalcProp
{
    /// <summary>One of the <c>*Atom</c> constants of <see cref="Atoms"/>: always 1 or greater.</summary>
    public int Element;

    /// <summary>1 for quantifiers and unary predicates; 2 for binary predicates; 0 otherwise.</summary>
    public int Arity;

    /// <summary>Which predicate is meant: a <see cref="UnaryPredicate"/> or a <see cref="BinaryPredicate"/>.</summary>
    public object? Predicate;

    /// <summary>For problem messages only.</summary>
    public BinaryPredicate? SavedBp;

    /// <summary>The terms to which the predicate applies.</summary>
    public PcalcTerm[] Terms = new PcalcTerm[Atoms.MaxAtomArity];

    /// <summary>For a quantifier atom: which one.</summary>
    public Quantifier? Quant;

    /// <summary>For a quantifier atom: for example, the 3 in "all three".</summary>
    public int QuantificationParameter;

    /// <summary>The next atom in the list for this proposition.</summary>
    public PcalcProp? Next;

    /// <summary>
    /// A copy of every field (upstream's <c>*copy = *prop</c>); the terms are copied by
    /// value, as upstream's array of structures is.
    /// </summary>
    public PcalcProp ShallowCopy()
    {
        var copy = (PcalcProp)MemberwiseClone();
        copy.Terms = (PcalcTerm[])Terms.Clone();
        return copy;
    }
}

/// <summary>Upstream's <c>Atoms::</c>.</summary>
public static class Atoms
{
    public const int MaxAtomArity = 2;

    public const int QuantifierAtom = 1;
    public const int PredicateAtom = 2;
    public const int NegationOpenAtom = 3;
    public const int NegationCloseAtom = 4;
    public const int DomainOpenAtom = 5;
    public const int DomainCloseAtom = 6;

    public static bool IsOpener(int element) => element == NegationOpenAtom || element == DomainOpenAtom;

    public static bool IsCloser(int element) => element == NegationCloseAtom || element == DomainCloseAtom;

    public static int Counterpart(int element) => element switch
    {
        NegationOpenAtom => NegationCloseAtom,
        NegationCloseAtom => NegationOpenAtom,
        DomainOpenAtom => DomainCloseAtom,
        DomainCloseAtom => DomainOpenAtom,
        _ => 0,
    };

    /// <summary>Every atom is created by this.</summary>
    public static PcalcProp New(int element) => new()
    {
        Next = null,
        Element = element,
        Arity = 0,
        Predicate = null,
        Quant = null,
        SavedBp = null,
    };

    // ------------------------------------------------------------------------
    // Quantifiers

    public static PcalcProp QuantifierNew(CalculusModule m, Quantifier? quant, int v, int parameter)
    {
        var prop = New(QuantifierAtom);
        prop.Terms[prop.Arity++] = Calculus.Terms.NewVariable(m, v);
        prop.Quant = quant;
        prop.QuantificationParameter = parameter;
        return prop;
    }

    public static bool IsQuantifier(PcalcProp? prop) => prop is not null && prop.Element == QuantifierAtom;

    public static Quantifier? GetQuantifier(PcalcProp? prop) =>
        prop is not null && prop.Element == QuantifierAtom ? prop.Quant : null;

    public static int GetQuantificationParameter(PcalcProp? prop) =>
        prop is not null && prop.Element == QuantifierAtom ? prop.QuantificationParameter : 0;

    public static bool IsExistenceQuantifier(CalculusModule m, PcalcProp? prop) =>
        prop is not null && prop.Element == QuantifierAtom && prop.Quant == m.Linguistics.ExistsQuantifier;

    public static bool IsNonexistenceQuantifier(CalculusModule m, PcalcProp? prop) =>
        prop is not null && prop.Element == QuantifierAtom && prop.Quant == m.Linguistics.NotExistsQuantifier;

    public static bool IsForallQuantifier(CalculusModule m, PcalcProp? prop) =>
        prop is not null && prop.Element == QuantifierAtom && prop.Quant == m.Linguistics.ForAllQuantifier;

    public static bool IsNotallQuantifier(CalculusModule m, PcalcProp? prop) =>
        prop is not null && prop.Element == QuantifierAtom && prop.Quant == m.Linguistics.NotForAllQuantifier;

    public static bool IsForAllX(CalculusModule m, PcalcProp? prop) =>
        IsForallQuantifier(m, prop) && prop!.Terms[0].Variable == 0;

    public static bool IsNowAssertableQuantifier(PcalcProp prop)
    {
        if (prop.Element != QuantifierAtom) return false;
        return Quantifiers.IsNowAssertable(prop.Quant!);
    }

    // ------------------------------------------------------------------------
    // Unary predicates

    public static PcalcProp UnaryPredicateNew(UnaryPredicate? up, PcalcTerm t)
    {
        var prop = New(PredicateAtom);
        prop.Arity = 1;
        prop.Terms[0] = t;
        prop.Predicate = up;
        return prop;
    }

    /// <summary>Upstream's <c>RETRIEVE_POINTER_unary_predicate(prop->predicate)</c>.</summary>
    public static UnaryPredicate ToUnaryPredicate(PcalcProp prop) => prop.Predicate switch
    {
        UnaryPredicate up => up,
        null => null!,
        _ => InternalErrorException.Raise<UnaryPredicate>("attempt to retrieve wrong pointer type as unary_predicate"),
    };

    /// <summary>Upstream's <c>RETRIEVE_POINTER_binary_predicate(prop->predicate)</c>.</summary>
    public static BinaryPredicate? ToBinaryPredicate(PcalcProp prop) => prop.Predicate switch
    {
        BinaryPredicate bp => bp,
        null => null,
        _ => InternalErrorException.Raise<BinaryPredicate>("attempt to retrieve wrong pointer type as binary_predicate"),
    };

    public static UnaryPredicate ToAdjectivalUsage(PcalcProp prop) => ToUnaryPredicate(prop);

    // ------------------------------------------------------------------------
    // Binary predicates

    public static PcalcProp BinaryPredicateNew(BinaryPredicate? bp, PcalcTerm pt1, PcalcTerm pt2)
    {
        var prop = New(PredicateAtom);
        prop.Arity = 2;
        prop.Predicate = bp;
        prop.Terms[0] = pt1;
        prop.Terms[1] = pt2;
        return prop;
    }

    public static BinaryPredicate? IsBinaryPredicate(PcalcProp? prop)
    {
        if (prop is null) return null;
        if (prop.Element != PredicateAtom) return null;
        if (prop.Arity != 2) return null;
        return ToBinaryPredicate(prop);
    }

    public static bool IsEqualityPredicate(CalculusModule m, PcalcProp? prop) => IsBinaryPredicate(prop) == m.REquality;

    /// <summary>Given C, returns the proposition <c>(x == C)</c>.</summary>
    public static PcalcProp PropXIsConstant(CalculusModule m, ParseNode? c) =>
        BinaryPredicateNew(m.REquality, Calculus.Terms.NewVariable(m, 0), Calculus.Terms.NewConstant(c));

    /// <summary>
    /// And conversely: whether the atom is <c>(x == t)</c>, upstream's <c>Atoms::is_x_equals</c>,
    /// which returns a pointer to the term <c>t</c>, <c>Terms[1]</c>, or null.
    /// </summary>
    public static bool IsXEquals(CalculusModule m, PcalcProp? prop)
    {
        if (!IsEqualityPredicate(m, prop)) return false;
        if (prop!.Terms[0].Variable != 0) return false;
        return true;
    }

    // ------------------------------------------------------------------------
    // Validating atoms

    public static string? Validate(PcalcProp? prop)
    {
        if (prop is null) return null;
        if (prop.Arity > MaxAtomArity) return "atom with overly large arity";
        if (prop.Arity < 0) return "atom with negative arity";
        if (prop.Arity == 0)
        {
            if (prop.Element == PredicateAtom) return "predicate without terms";
            if (prop.Element == QuantifierAtom) return "quantifier without variable";
        }
        else
        {
            if (prop.Element != PredicateAtom && prop.Arity != 1)
                return "unary atom with other than one term";
            if (IsCloser(prop.Element) || IsOpener(prop.Element))
                return "parentheses with terms";
        }
        if (prop.Element == QuantifierAtom && prop.Terms[0].Variable == -1)
            return "missing variable in quantification";
        return null;
    }

    // ------------------------------------------------------------------------
    // Writing to text

    public static void Log(CalculusModule m, PcalcProp? prop) => Write(m, m.Foundation.DebugLog, prop);

    public static void Write(CalculusModule m, TextStream? output, PcalcProp? prop)
    {
        var f = m.Foundation;
        if (prop is null) { f.WriteTo(output, "<null-atom>"); return; }
        if (prop.Element == PredicateAtom && prop.Arity == 2 && ToBinaryPredicate(prop) == m.REquality)
        {
            // a special notation for equality
            f.WriteTo(output, "(");
            Calculus.Terms.Write(m, output, prop.Terms[0]);
            f.WriteTo(output, " == ");
            Calculus.Terms.Write(m, output, prop.Terms[1]);
            f.WriteTo(output, ")");
            return;
        }
        switch (prop.Element)
        {
            case PredicateAtom:
                switch (prop.Arity)
                {
                    case 1:
                        UnaryPredicateFamilies.Log(m, output, ToUnaryPredicate(prop));
                        break;
                    case 2:
                        {
                            var bp = ToBinaryPredicate(prop);
                            if (bp is null) f.WriteTo(output, "?bad-bp?");
                            else f.WriteTo(output, "%S", BinaryPredicates.GetLogName(bp));
                            break;
                        }
                    default: f.WriteTo(output, "?exotic-predicate-arity=%d?", prop.Arity); break;
                }
                break;
            case QuantifierAtom:
                Quantifiers.Log(m.Linguistics, output, prop.Quant, prop.QuantificationParameter);
                f.WriteTo(output, " ");
                break;
            case NegationOpenAtom: f.WriteTo(output, "NOT<"); break;
            case NegationCloseAtom: f.WriteTo(output, "NOT>"); break;
            case DomainOpenAtom: f.WriteTo(output, "IN<"); break;
            case DomainCloseAtom: f.WriteTo(output, "IN>"); break;
            default: f.WriteTo(output, "?bad-atom?"); break;
        }
        if (prop.Arity > 0)
        {
            if (prop.Element != QuantifierAtom) f.WriteTo(output, "(");
            for (var t = 0; t < prop.Arity; t++)
            {
                if (t > 0) f.WriteTo(output, ", ");
                Calculus.Terms.Write(m, output, prop.Terms[t]);
            }
            if (prop.Element != QuantifierAtom) f.WriteTo(output, ")");
        }
    }
}
