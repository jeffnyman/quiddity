// Ported from Inform 7, kinds module: Chapter 3/Dimensions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>
/// The multiplication rules of a kind (upstream's <c>dimensional_rules</c>, held by value
/// in each constructor): the rule "A times B specifies C" stores (B, C) in A's list.
/// </summary>
public sealed class DimensionalRules
{
    public DimensionalRule? Multiplications;
}

/// <summary>One multiplication rule (upstream's <c>dimensional_rule</c>).</summary>
public sealed class DimensionalRule
{
    public Wording Name;
    public Kind? Right;
    public Kind? Outcome;
    public DimensionalRule? Next;
}

/// <summary>A fundamental unit raised to a nonzero power (upstream's <c>unit_pair</c>).</summary>
public struct UnitPair
{
    /// <summary>And this really must be a fundamental kind.</summary>
    public Kind? FundUnit;

    /// <summary>A nonzero integer.</summary>
    public int Power;
}

/// <summary>
/// A derived unit, as a product of powers of fundamental units in creation order
/// (upstream's <c>unit_sequence</c>). Upstream holds these by value and copies them by
/// assignment; here, <see cref="Copy"/> and <see cref="CopyFrom"/> stand for those copies.
/// </summary>
public sealed class UnitSequence
{
    /// <summary>In the range 0 to <see cref="KindsDimensions.MaxBaseUnitsInSequence"/>.</summary>
    public int NoUnitPairs;

    public readonly UnitPair[] UnitPairs = new UnitPair[KindsDimensions.MaxBaseUnitsInSequence];

    /// <summary>See the discussion of scaling in <see cref="KindsScalings"/>.</summary>
    public int ScalingFactor;

    public UnitSequence Copy()
    {
        var us = new UnitSequence();
        us.CopyFrom(this);
        return us;
    }

    public void CopyFrom(UnitSequence other)
    {
        NoUnitPairs = other.NoUnitPairs;
        Array.Copy(other.UnitPairs, UnitPairs, UnitPairs.Length);
        ScalingFactor = other.ScalingFactor;
    }
}

/// <summary>The physical dimensions of numerical values, and how they combine (upstream's <c>Kinds::Dimensions::</c>).</summary>
public static class KindsDimensions
{
    /// <summary>Upstream's <c>MAX_BASE_UNITS_IN_SEQUENCE</c>.</summary>
    public const int MaxBaseUnitsInSequence = 16;

    // Upstream's *_OPERATION values, which must match the definitions of "plus" and so on in Basic Inform.
    public const int PlusOperation = 0;
    public const int MinusOperation = 1;
    public const int TimesOperation = 2;
    public const int DivideOperation = 3;
    public const int RemainderOperation = 4;
    public const int ApproximateOperation = 5;
    public const int RootOperation = 6;
    public const int RealRootOperation = 7;
    public const int CubeRootOperation = 8;
    public const int EqualsOperation = 9;
    public const int PowerOperation = 10;
    public const int NegateOperation = 11;
    public const int TotalOperation = 12;

    /// <summary>Upstream's <c>NO_DEFINED_OPERATION_VALUES</c>.</summary>
    public const int NoDefinedOperationValues = 13;

    // ------------------------------------------------------------------------
    // Prior kinds

    /// <summary>Whether <paramref name="a"/> was created before <paramref name="b"/> (null being earliest).</summary>
    public static bool KindPrior(Kind? a, Kind? b)
    {
        if (a is null) return b is not null;
        if (b is null) return false;
        return Kinds.GetConstruct(a)!.AllocationId < Kinds.GetConstruct(b)!.AllocationId;
    }

    // ------------------------------------------------------------------------
    // Multiplication lists

    public static void DimInitialise(DimensionalRules dimrs) => dimrs.Multiplications = null;

    public static void RecordMultiplicationRule(KindsModule m, Kind? left, Kind? right, Kind? outcome)
    {
        var dimrs = KindsBehaviour.GetDimRules(left)!;
        for (var dimr = dimrs.Multiplications; dimr is not null; dimr = dimr.Next)
            if (dimr.Right == right)
            {
                m.ProblemHandler(KindsModule.DimensionRedundantKindError, null, null, null, null);
                return;
            }
        var dimrNew = new DimensionalRule
        {
            Right = right,
            Outcome = outcome,
        };
        var cs = m.Syntax.CurrentSentence;
        dimrNew.Name = cs is not null ? Node.GetText(cs) : Wordings.EmptyWording;
        dimrNew.Next = dimrs.Multiplications;
        dimrs.Multiplications = dimrNew;
    }

    /// <summary>
    /// Upstream's <c>LOOP_OVER_MULTIPLICATIONS</c>: every multiplication rule L times R = O,
    /// with the first word number of the sentence which made it (or -1).
    /// </summary>
    public static IEnumerable<(Kind Left, Kind? Right, Kind? Outcome, int Wn)> LoopOverMultiplications(KindsModule m)
    {
        foreach (var left in Kinds.LoopOverBaseKinds(m))
        {
            var dimrs = KindsBehaviour.GetDimRules(left);
            for (var dimr = dimrs?.Multiplications; dimr is not null; dimr = dimr.Next)
                yield return (left, dimr.Right, dimr.Outcome, Wordings.FirstWn(dimr.Name));
        }
    }

    /// <summary>Where the source asks for a multiplication to come out in a particular way.</summary>
    public static void DimSetMultiplication(KindsModule m, Kind? left, Kind? right, Kind? outcome)
    {
        if (Kinds.IsProperConstructor(left) || Kinds.IsProperConstructor(right) ||
            Kinds.IsProperConstructor(outcome))
        {
            m.ProblemHandler(KindsModule.DimensionNotBaseKOVKindError, null, null, null, null);
            return;
        }
        if (!KindsBehaviour.IsQuasinumerical(m, left) || !KindsBehaviour.IsQuasinumerical(m, right) ||
            !KindsBehaviour.IsQuasinumerical(m, outcome))
        {
            m.ProblemHandler(KindsModule.NonDimensionalKindError, null, null, null, null);
            return;
        }
        RecordMultiplicationRule(m, left, right, outcome);
        if (Kinds.Eq(left, outcome) && Kinds.Eq(right, m.KNumber)) return;
        if (Kinds.Eq(right, outcome) && Kinds.Eq(left, m.KNumber)) return;
        MakeUnitDerivation(m, left, right, outcome);
    }

    public static void DimSetSubtraction(KindsModule m, Kind? left, Kind? right, Kind? outcome)
    {
        if (Kinds.IsProperConstructor(left) || Kinds.IsProperConstructor(right) ||
            Kinds.IsProperConstructor(outcome))
        {
            m.ProblemHandler(KindsModule.DimensionNotBaseKOVKindError, null, null, null, null);
            return;
        }
        if (!KindsBehaviour.IsQuasinumerical(m, left) || !KindsBehaviour.IsQuasinumerical(m, right) ||
            !KindsBehaviour.IsQuasinumerical(m, outcome))
        {
            m.ProblemHandler(KindsModule.NonDimensionalKindError, null, null, null, null);
            return;
        }
        if (Kinds.Ne(left, right))
            m.ProblemHandler(KindsModule.ImproperSubtractionKindError, null, null, null, null);
        if (!Dimensionless(m, left))
            left!.Construct.Dimensionless = 1;
        left!.Construct.RelativeKind = outcome!.Construct;
    }

    // ------------------------------------------------------------------------
    // Unary operations

    public static bool ArithmeticOpIsUnary(int op) =>
        op is CubeRootOperation or RootOperation or RealRootOperation or NegateOperation;

    // ------------------------------------------------------------------------
    // Euclid's algorithm

    public static int Gcd(int m, int n)
    {
        if (m < 1 || n < 1) InternalErrorException.Raise("applied gcd outside natural numbers", "services/kinds-module/Chapter 3/Dimensions.w", 365);
        while (true)
        {
            var rem = m % n;
            if (rem == 0) return n;
            m = n;
            n = rem;
        }
    }

    /// <summary>The order of operations reduces the risk of overflow when multiplying.</summary>
    public static int Lcm(int m, int n) => unchecked(m / Gcd(m, n) * n);

    // ------------------------------------------------------------------------
    // Unit sequences

    /// <summary>The sequence ((B, 1)) for a fundamental unit B, or the empty sequence for null.</summary>
    public static UnitSequence FundamentalUnitSequence(Kind? b)
    {
        var us = new UnitSequence();
        if (b is null)
        {
            us.NoUnitPairs = 0;
            us.UnitPairs[0].FundUnit = null;
            us.UnitPairs[0].Power = 0;
        }
        else
        {
            us.NoUnitPairs = 1;
            us.UnitPairs[0].FundUnit = b;
            us.UnitPairs[0].Power = 1;
        }
        return us;
    }

    public static bool CompareUnitSequences(UnitSequence? ik1, UnitSequence? ik2)
    {
        if (ik1 == ik2) return true;
        if (ik1 is null || ik2 is null) return false;
        if (ik1.NoUnitPairs != ik2.NoUnitPairs) return false;
        for (var i = 0; i < ik1.NoUnitPairs; i++)
            if (!Kinds.Eq(ik1.UnitPairs[i].FundUnit, ik2.UnitPairs[i].FundUnit) ||
                ik1.UnitPairs[i].Power != ik2.UnitPairs[i].Power)
                return false;
        return true;
    }

    /// <summary>Stores in <paramref name="result"/> the sequence for X1^s1 X2^s2, merging the two in a single pass.</summary>
    public static void MultiplyUnitSequences(KindsModule m, UnitSequence? us1, int s1, UnitSequence? us2, int s2,
        UnitSequence result)
    {
        if (result == us1 || result == us2) InternalErrorException.Raise("result must be different structure", "services/kinds-module/Chapter 3/Dimensions.w", 444);
        result.NoUnitPairs = 0;
        int i1 = 0, i2 = 0;
        Kind? t1 = null;
        var p1 = 0;
        Kind? t2 = null;
        var p2 = 0;
        while (true)
        {
            if (t1 is null && us1 is not null && i1 < us1.NoUnitPairs)
            {
                t1 = us1.UnitPairs[i1].FundUnit;
                p1 = us1.UnitPairs[i1].Power;
                i1++;
            }
            if (t2 is null && us2 is not null && i2 < us2.NoUnitPairs)
            {
                t2 = us2.UnitPairs[i2].FundUnit;
                p2 = us2.UnitPairs[i2].Power;
                i2++;
            }
            if (Kinds.Eq(t1, t2))
            {
                if (t1 is null) break;
                var p = p1 * s1 + p2 * s2;
                if (p != 0)
                {
                    if (result.NoUnitPairs == MaxBaseUnitsInSequence)
                    {
                        m.ProblemHandler(KindsModule.UnitSequenceOverflowKindError, null, null, null, null);
                        return;
                    }
                    result.UnitPairs[result.NoUnitPairs].FundUnit = t1;
                    result.UnitPairs[result.NoUnitPairs++].Power = p;
                }
                t1 = null;
                t2 = null;
            }
            else
            {
                if (t2 is null || (t1 is not null && KindPrior(t1, t2)))
                {
                    if (result.NoUnitPairs == MaxBaseUnitsInSequence)
                    {
                        m.ProblemHandler(KindsModule.UnitSequenceOverflowKindError, null, null, null, null);
                        return;
                    }
                    result.UnitPairs[result.NoUnitPairs].FundUnit = t1;
                    result.UnitPairs[result.NoUnitPairs++].Power = p1 * s1;
                    t1 = null;
                }
                else if (t1 is null || (t2 is not null && KindPrior(t2, t1)))
                {
                    if (result.NoUnitPairs == MaxBaseUnitsInSequence)
                    {
                        m.ProblemHandler(KindsModule.UnitSequenceOverflowKindError, null, null, null, null);
                        return;
                    }
                    result.UnitPairs[result.NoUnitPairs].FundUnit = t2;
                    result.UnitPairs[result.NoUnitPairs++].Power = p2 * s2;
                    t2 = null;
                }
                else InternalErrorException.Raise("unit pairs disarrayed", "services/kinds-module/Chapter 3/Dimensions.w", 511);
            }
        }
        m.Foundation.LogIf(m.KindCreationsDA, "Multiplication: $Q * $Q = $Q\n", us1, us2, result);
    }

    /// <summary>
    /// Takes the <paramref name="pow"/>th root of a sequence, if every power is divisible
    /// by it; if not, returns false, and the contents of <paramref name="result"/> are undefined.
    /// </summary>
    public static bool RootUnitSequence(UnitSequence? us, int pow, UnitSequence result)
    {
        if (us is null) return false;
        result.CopyFrom(us);
        for (var i = 0; i < result.NoUnitPairs; i++)
        {
            if (result.UnitPairs[i].Power % pow != 0) return false;
            result.UnitPairs[i].Power = result.UnitPairs[i].Power / pow;
        }
        return true;
    }

    /// <summary>Raises a kind to the rational power n/m, or returns null if that cannot be done.</summary>
    public static Kind? ToRationalPower(KindsModule mod, Kind? f, int n, int m)
    {
        if (n < 1 || m < 1) InternalErrorException.Raise("bad rational power", "services/kinds-module/Chapter 3/Dimensions.w", 547);
        if (Dimensionless(mod, f)) return f;
        Kind? k = mod.KNumber;
        var op = TimesOperation;
        if (n < 0)
        {
            n = -n;
            op = DivideOperation;
        }
        while (n > 0)
        {
            k = ArithmeticOnKinds(mod, k, f, op);
            n--;
        }
        if (m == 1) return k;
        var result = new UnitSequence();
        var operand = KindsBehaviour.GetDimensionalForm(mod, k);
        if (!RootUnitSequence(operand, m, result)) return null;
        foreach (var r in Kinds.LoopOverBaseKinds(mod))
            if (CompareUnitSequences(result, KindsBehaviour.GetDimensionalForm(mod, r)))
                return r;
        return null;
    }

    /// <summary>Substitutes B = K_D into an existing sequence K_E, where B is becoming derived.</summary>
    public static void DimSubstitute(KindsModule m, UnitSequence? existing, Kind? fundamental, UnitSequence? derived)
    {
        int i, p = 0;
        var found = false;
        if (existing is null) return;
        for (i = 0; i < existing.NoUnitPairs; i++)
            if (Kinds.Eq(existing.UnitPairs[i].FundUnit, fundamental))
            {
                p = existing.UnitPairs[i].Power;
                found = true;
                // Remove the B term from the existing sequence
                for (var j = i; j < existing.NoUnitPairs - 1; j++)
                    existing.UnitPairs[j] = existing.UnitPairs[j + 1];
                existing.NoUnitPairs--;
            }
        if (found)
        {
            // Multiply the existing sequence by a suitable power of B's derivation
            var result = new UnitSequence();
            MultiplyUnitSequences(m, existing, 1, derived, p, result);
            existing.CopyFrom(result);
        }
    }

    public static int UsGetScalingFactor(UnitSequence? us) => us is null ? 1 : us.ScalingFactor;

    // ------------------------------------------------------------------------
    // Indexing and logging

    public static void IndexUnitSequence(KindsModule m, TextStream? output, UnitSequence? deriv, bool briefly)
    {
        var f = m.Foundation;
        if (deriv is null) return;
        if (deriv.NoUnitPairs == 0)
        {
            f.WriteTo(output, "dimensionless");
            return;
        }
        for (var j = 0; j < deriv.NoUnitPairs; j++)
        {
            var fundamental = deriv.UnitPairs[j].FundUnit;
            var power = deriv.UnitPairs[j].Power;
            if (briefly)
            {
                if (j > 0) f.WriteTo(output, ".");
                f.WriteTo(output, "(");
                if (m.PipelineModulePresent) KindsTextual.WriteAsHtml(m, output, fundamental);
                else KindsTextual.Write(m, output, fundamental);
                f.WriteTo(output, ")");
                if (power != 1) f.WriteTo(output, "<sup>%d</sup>", power);
            }
            else
            {
                if (j > 0) f.WriteTo(output, " times ");
                if (power < 0)
                {
                    power = -power;
                    f.WriteTo(output, "reciprocal of ");
                }
                var w = KindsBehaviour.GetName(m, fundamental, false);
                f.WriteTo(output, "%W", w);
                switch (power)
                {
                    case 1: break;
                    case 2: f.WriteTo(output, " squared"); break;
                    case 3: f.WriteTo(output, " cubed"); break;
                    default: f.WriteTo(output, " to the power %d", power); break;
                }
            }
        }
    }

    /// <summary>The <c>$Q</c> logger.</summary>
    public static void Logger(KindsModule m, TextStream? output, UnitSequence? deriv)
    {
        var f = m.Foundation;
        if (deriv is null)
        {
            f.WriteTo(output, "<null-us>");
            return;
        }
        if (deriv.NoUnitPairs == 0)
        {
            f.WriteTo(output, "dimensionless");
            return;
        }
        for (var j = 0; j < deriv.NoUnitPairs; j++)
        {
            if (j > 0) f.WriteTo(output, ".");
            f.WriteTo(output, "(%u)", deriv.UnitPairs[j].FundUnit);
            if (deriv.UnitPairs[j].Power != 1) f.WriteTo(output, "%d", deriv.UnitPairs[j].Power);
        }
    }

    // ------------------------------------------------------------------------
    // Performing derivations

    /// <summary>
    /// Called when the source says that L times R specifies an O: the newest-made
    /// fundamental unit of the three is derived from the other two.
    /// </summary>
    public static void MakeUnitDerivation(KindsModule m, Kind? left, Kind? right, Kind? outcome)
    {
        var terms = new[] { left, right, outcome };
        var newestTerm = -1;
        Kind? max = null;
        for (var i = 0; i < 3; i++)
            if (KindPrior(max, terms[i]) && !KindsBehaviour.TestIfDerived(terms[i]))
            {
                newestTerm = i;
                max = terms[i];
            }
        if (newestTerm >= 0)
        {
            // Derive the newest one by rearranging the equation in terms of the other two
            UnitSequence? kx = null, ky = null;
            int sx = 0, sy = 0;
            switch (newestTerm)
            {
                case 0: // here L is newest and we derive L = O/R
                    kx = KindsBehaviour.GetDimensionalForm(m, terms[1]);
                    sx = -1;
                    ky = KindsBehaviour.GetDimensionalForm(m, terms[2]);
                    sy = 1;
                    break;
                case 1: // here R is newest and we derive R = O/L
                    kx = KindsBehaviour.GetDimensionalForm(m, terms[0]);
                    sx = -1;
                    ky = KindsBehaviour.GetDimensionalForm(m, terms[2]);
                    sy = 1;
                    break;
                case 2: // here O is newest and we derive O = LR
                    kx = KindsBehaviour.GetDimensionalForm(m, terms[0]);
                    sx = 1;
                    ky = KindsBehaviour.GetDimensionalForm(m, terms[1]);
                    sy = 1;
                    break;
            }
            var derivation = KindsBehaviour.GetDimensionalForm(m, terms[newestTerm]);
            var result = new UnitSequence();
            MultiplyUnitSequences(m, kx, sx, ky, sy, result);
            derivation!.CopyFrom(result);
            KindsBehaviour.NowDerived(terms[newestTerm]);

            // Substitute this new derivation to eliminate this fundamental unit from other sequences
            foreach (var r in Kinds.LoopOverBaseKinds(m))
                if (KindsBehaviour.IsQuasinumerical(m, r))
                {
                    var existing = KindsBehaviour.GetDimensionalForm(m, r);
                    DimSubstitute(m, existing, terms[newestTerm], derivation);
                }
        }
        else
        {
            // Check this derivation to make sure it is redundant, not contradictory
            var product = new UnitSequence();
            MultiplyUnitSequences(m,
                KindsBehaviour.GetDimensionalForm(m, terms[0]), 1,
                KindsBehaviour.GetDimensionalForm(m, terms[1]), 1, product);
            if (!CompareUnitSequences(product, KindsBehaviour.GetDimensionalForm(m, terms[2])))
                m.ProblemHandler(KindsModule.DimensionsInconsistentKindError, null, null, null, null);
        }
    }

    // ------------------------------------------------------------------------
    // Classifying the units

    public static bool Dimensionless(KindsModule m, Kind? k)
    {
        if (k is null) return false;
        if (KindConstructors.IsDimensionless(k.Construct)) return true;
        if (!KindsBehaviour.IsQuasinumerical(m, k)) return false;
        return UsDimensionless(KindsBehaviour.GetDimensionalForm(m, k));
    }

    public static bool UsDimensionless(UnitSequence? us) => us is not null && us.NoUnitPairs == 0;

    public static bool KindIsDerived(KindsModule m, Kind? k)
    {
        if (Kinds.IsIntermediate(m, k)) return true;
        if (KindsBehaviour.IsQuasinumerical(m, k) && KindsBehaviour.TestIfDerived(k) && !Dimensionless(m, k))
            return true;
        return false;
    }

    /// <summary>Used by the internal "dimensions" test of Inform.</summary>
    public static void LogUnitAnalysis(KindsModule m)
    {
        var f = m.Foundation;
        f.Log("Dimensionless: ");
        var c = 0;
        foreach (var r in Kinds.LoopOverBaseKinds(m))
            if (Dimensionless(m, r))
            {
                if (c++ > 0) f.Log(", ");
                f.Log("%u", r);
            }
        f.Log("\nBase units: ");
        c = 0;
        foreach (var r in Kinds.LoopOverBaseKinds(m))
            if (!Dimensionless(m, r) && !KindIsDerived(m, r) && KindsBehaviour.IsQuasinumerical(m, r))
            {
                if (c++ > 0) f.Log(", ");
                f.Log("%u", r);
            }
        f.Log("\nDerived units:\n");
        foreach (var r in Kinds.LoopOverBaseKinds(m))
            if (KindIsDerived(m, r) && !Kinds.IsIntermediate(m, r))
            {
                var deriv = KindsBehaviour.GetDimensionalForm(m, r);
                f.Log("%u = $Q\n", r, deriv);
            }
    }

    // ------------------------------------------------------------------------
    // Arithmetic on kinds

    /// <summary>
    /// The kind resulting from applying arithmetic operation <paramref name="op"/> to the
    /// kinds, or null if it cannot meaningfully be applied. For a unary operation,
    /// <paramref name="k2"/> is ignored and should be null.
    /// </summary>
    public static Kind? ArithmeticOnKinds(KindsModule m, Kind? k1, Kind? k2, int op)
    {
        if (k1 is null) return null;
        if (!ArithmeticOpIsUnary(op) && k2 is null) return null;

        // Handle calculations entirely between dimensionless units more delicately
        if (k1.Construct.RelativeKind is not null && k2 is not null && k2.Construct == k1.Construct.RelativeKind &&
            (op == PlusOperation || op == MinusOperation || op == ApproximateOperation))
            return k1;
        if (k1.Construct.RelativeKind is not null && Kinds.Eq(k1, k2) && op == MinusOperation)
            return Kinds.BaseConstruction(m, k1.Construct.RelativeKind);
        if (k1.Construct.RelativeKind is not null) return null;
        if (k2 is not null && k2.Construct.RelativeKind is not null) return null;
        if (ArithmeticOpIsUnary(op))
        {
            if (op == RealRootOperation && Kinds.Eq(k1, m.KNumber))
                return m.KRealNumber;
            if (Dimensionless(m, k1)) return k1;
        }
        else
        {
            if (Dimensionless(m, k1) && Dimensionless(m, k2))
            {
                if (op == TimesOperation)
                {
                    var dimrs = KindsBehaviour.GetDimRules(k1);
                    for (var dimr = dimrs?.Multiplications; dimr is not null; dimr = dimr.Next)
                        if (Kinds.Eq(k2, dimr.Right))
                            return dimr.Outcome;
                }
                if (Kinds.Eq(k2, m.KNumber)) return k1;
                if (Kinds.Eq(k1, m.KNumber)) return k2;
                if (Kinds.Eq(k1, k2)) return k1;
            }
        }

        var operand1 = KindsBehaviour.GetDimensionalForm(m, k1);
        if (operand1 is null) return null;
        var operand2 = KindsBehaviour.GetDimensionalForm(m, k2);
        if (!ArithmeticOpIsUnary(op) && operand2 is null) return null;
        var result = new UnitSequence();

        // Calculate the result unit sequence, or return null if this is impossible
        switch (op)
        {
            case PlusOperation:
            case MinusOperation:
            case EqualsOperation:
            case ApproximateOperation:
                if (CompareUnitSequences(operand1, operand2))
                {
                    result.CopyFrom(operand1);
                    break;
                }
                return null;
            case RemainderOperation:
            case NegateOperation:
                result.CopyFrom(operand1);
                break;
            case RootOperation:
                if (!RootUnitSequence(operand1, 2, result)) return null;
                break;
            case RealRootOperation:
                if (!RootUnitSequence(operand1, 2, result)) return null;
                break;
            case CubeRootOperation:
                if (!RootUnitSequence(operand1, 3, result)) return null;
                break;
            case TimesOperation:
                MultiplyUnitSequences(m, operand1, 1, operand2, 1, result);
                break;
            case DivideOperation:
                MultiplyUnitSequences(m, operand1, 1, operand2, -1, result);
                break;
            default:
                return null;
        }

        // Promote dimensionless numbers to real if necessary
        if (UsDimensionless(result))
        {
            if (ArithmeticOpIsUnary(op))
            {
                if (KindsFloatingPoint.UsesFloatingPoint(m, k1)) return m.KRealNumber;
                return m.KNumber;
            }
            else
            {
                if (KindsFloatingPoint.UsesFloatingPoint(m, k1) || KindsFloatingPoint.UsesFloatingPoint(m, k2))
                    return m.KRealNumber;
                return m.KNumber;
            }
        }

        // Identify the result as a known kind, if possible
        foreach (var r in Kinds.LoopOverBaseKinds(m))
            if (CompareUnitSequences(result, KindsBehaviour.GetDimensionalForm(m, r)))
                return r;

        // And otherwise create a kind as the intermediate result of a calculation
        result.ScalingFactor = Lcm(KindsBehaviour.ScaleFactor(m, k1), KindsBehaviour.ScaleFactor(m, k2));
        return Kinds.IntermediateConstruction(m, result);
    }

    /// <summary>Needed for typechecking.</summary>
    public static Kind? RelativeKind(KindsModule m, Kind k1)
    {
        if (k1.Construct.RelativeKind is not null)
            return Kinds.BaseConstruction(m, k1.Construct.RelativeKind);
        return k1;
    }
}
