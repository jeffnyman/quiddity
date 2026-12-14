// Ported from Inform 7, kinds module: Chapter 3/Floating-Point Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Kinds;

/// <summary>
/// A kind, perhaps to be promoted to real arithmetic or demoted to integer (upstream's
/// <c>generalised_kind</c>, held by value), as used by Inform's equations.
/// </summary>
public struct GeneralisedKind
{
    /// <summary>Must be non-null.</summary>
    public Kind ValidKind;

    /// <summary>0 for no change, 1 for "a real version", -1 for "an int version".</summary>
    public int Promotion;
}

/// <summary>
/// Promotions from integer to floating-point arithmetic (upstream's <c>Kinds::FloatingPoint::</c>).
/// Upstream's functions which emit Inter code for promotion and demotion are part of the
/// compiler's port, since they need its code emitter.
/// </summary>
public static class KindsFloatingPoint
{
    public static Kind? RealEquivalent(KindsModule m, Kind? k) => Kinds.Eq(k, m.KNumber) ? m.KRealNumber : k;

    public static Kind? IntegerEquivalent(KindsModule m, Kind? k) => Kinds.Eq(k, m.KRealNumber) ? m.KNumber : k;

    public static bool UsesFloatingPoint(KindsModule m, Kind? k) =>
        k is not null && KindConstructors.IsArithmeticAndReal(m, k.Construct);

    public static GeneralisedKind NewGk(Kind? k)
    {
        if (k is null) InternalErrorException.Raise("can't generalise the null kind", "services/kinds-module/Chapter 3/Floating-Point Values.w", 41);
        return new GeneralisedKind { ValidKind = k!, Promotion = 0 };
    }

    public static void LogGk(KindsModule m, GeneralisedKind gK)
    {
        m.Foundation.Log("%u", gK.ValidKind);
        if (gK.Promotion == 1) m.Foundation.Log("=>real");
        if (gK.Promotion == -1) m.Foundation.Log("=>int");
    }

    public static Kind Underlying(GeneralisedKind gK) => gK.ValidKind;

    public static bool IsReal(KindsModule m, GeneralisedKind gK)
    {
        if (gK.Promotion == 1) return true;
        if (UsesFloatingPoint(m, gK.ValidKind)) return true;
        return false;
    }

    public static GeneralisedKind ToInteger(KindsModule m, GeneralisedKind gK)
    {
        if (IsReal(m, gK))
        {
            if (gK.Promotion == 1) gK.Promotion = 0;
            else
            {
                var k = IntegerEquivalent(m, gK.ValidKind);
                if (!UsesFloatingPoint(m, k)) gK.ValidKind = k!;
                else gK.Promotion = -1;
            }
        }
        if (IsReal(m, gK))
            InternalErrorException.Raise("gK inconsistent", "services/kinds-module/Chapter 3/Floating-Point Values.w", 80);
        return gK;
    }

    public static GeneralisedKind ToReal(KindsModule m, GeneralisedKind gK)
    {
        if (!IsReal(m, gK))
        {
            if (gK.Promotion == -1) gK.Promotion = 0;
            else
            {
                var k = RealEquivalent(m, gK.ValidKind);
                if (UsesFloatingPoint(m, k)) gK.ValidKind = k!;
                else gK.Promotion = 1;
            }
        }
        if (!IsReal(m, gK))
            InternalErrorException.Raise("gK inconsistent", "services/kinds-module/Chapter 3/Floating-Point Values.w", 94);
        return gK;
    }
}
