// Ported from Inform 7, kinds module: Chapter 2/The Lattice of Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Kinds;

/// <summary>
/// A note that the kind-checker inferred the value of a kind variable (upstream's
/// <c>kind_variable_declaration</c>).
/// </summary>
public sealed class KindVariableDeclaration : Allocated
{
    /// <summary>Must be from 1 to 26.</summary>
    public int KvNumber;

    /// <summary>Must be a definite non-null kind.</summary>
    public Kind? KvValue;

    public KindVariableDeclaration? Next;
}

/// <summary>
/// The partial order on kinds given by conformance, its joins and meets, and compatibility
/// (upstream's <c>Latticework::</c>).
/// </summary>
public static class Latticework
{
    public const int Covariant = 1;
    public const int Contravariant = -1;

    /// <summary>Upstream's <c>MAX_KIND_VARIABLES</c>: variables are numbered from 1 (A) to 26 (Z).</summary>
    public const int MaxKindVariables = 27;

    public const int MatchKindVariablesAsSymbols = 0;
    public const int MatchKindVariablesInferringValues = 1;
    public const int MatchKindVariablesAsValues = 2;
    public const int MatchKindVariablesAsUniversal = 3;

    // ------------------------------------------------------------------------
    // Lattice operations

    /// <summary>The superkind of a kind, or null for <c>value</c>, <c>nil</c> and <c>void</c>.</summary>
    public static Kind? Super(KindsModule m, Kind? k)
    {
        if (Kinds.Eq(k, m.KRealArithmeticValue)) return m.KArithmeticValue;
        if (Kinds.Eq(k, m.KEnumeratedValue)) return m.KUnderstandableValue;
        if (Kinds.Eq(k, m.KArithmeticValue)) return m.KUnderstandableValue;
        if (Kinds.Eq(k, m.KUnderstandableValue)) return m.KSayableValue;
        if (Kinds.Eq(k, m.KPointerValue)) return m.KSayableValue;
        if (Kinds.Eq(k, m.KSayableValue)) return m.KStoredValue;
        if (Kinds.Eq(k, m.KStoredValue)) return m.KValue;
        if (Kinds.Eq(k, m.KValue)) return null;
        if (Kinds.Eq(k, m.KNil)) return null;
        if (Kinds.Eq(k, m.KVoid)) return null;
        if (m.HierarchyGetSuperKindsCallback is not null)
        {
            var s = m.HierarchyGetSuperKindsCallback(k!);
            if (s is not null) return s;
        }
        if (KindConstructors.Compatible(m, k!.Construct, m.KRealArithmeticValue!.Construct, false))
            return m.KRealArithmeticValue;
        if (KindConstructors.Compatible(m, k.Construct, m.KEnumeratedValue!.Construct, false))
            return m.KEnumeratedValue;
        if (KindConstructors.Compatible(m, k.Construct, m.KArithmeticValue!.Construct, false))
            return m.KArithmeticValue;
        if (KindConstructors.Compatible(m, k.Construct, m.KPointerValue!.Construct, false))
            return m.KPointerValue;
        if (KindConstructors.Compatible(m, k.Construct, m.KUnderstandableValue!.Construct, false))
            return m.KUnderstandableValue;
        if (KindConstructors.Compatible(m, k.Construct, m.KSayableValue!.Construct, false))
            return m.KSayableValue;
        if (KindConstructors.Compatible(m, k.Construct, m.KStoredValue!.Construct, false))
            return m.KStoredValue;
        return m.KValue;
    }

    public static Kind? Join(KindsModule m, Kind? k1, Kind? k2) => JOrM(m, k1, k2, 1);

    public static Kind? Meet(KindsModule m, Kind? k1, Kind? k2) => JOrM(m, k1, k2, -1);

    public static Kind? JOrM(KindsModule m, Kind? k1, Kind? k2, int direction)
    {
        if (k1 is null) return k2;
        if (k2 is null) return k1;
        var con = k1.Construct;
        var a1 = KindConstructors.Arity(con);
        var a2 = KindConstructors.Arity(k2.Construct);
        if (a1 > 0 || a2 > 0)
        {
            if (k2.Construct != con) return m.KValue;
            var ka = new Kind?[KindConstructors.MaxKindConstructionArity];
            for (var i = 0; i < a1; i++)
                if (con.Variance[i] == Covariant)
                    ka[i] = JOrM(m, k1.KcArgs[i], k2.KcArgs[i], direction);
                else
                    ka[i] = JOrM(m, k1.KcArgs[i], k2.KcArgs[i], -direction);
            if (a1 == 1) return Kinds.UnaryCon(m, con, ka[0]);
            else return Kinds.BinaryCon(m, con, ka[0], ka[1]);
        }
        else
        {
            // Deal with nil
            if (Kinds.Eq(k1, m.KNil)) return direction > 0 ? k2 : k1;
            if (Kinds.Eq(k2, m.KNil)) return direction > 0 ? k1 : k2;
            // Deal with floating-point promotions
            if (!KindsFloatingPoint.UsesFloatingPoint(m, k1) &&
                KindsFloatingPoint.UsesFloatingPoint(m, k2) &&
                Kinds.Eq(KindsFloatingPoint.RealEquivalent(m, k1), k2))
                return direction > 0 ? k2 : k1;
            if (!KindsFloatingPoint.UsesFloatingPoint(m, k2) &&
                KindsFloatingPoint.UsesFloatingPoint(m, k1) &&
                Kinds.Eq(KindsFloatingPoint.RealEquivalent(m, k2), k1))
                return direction > 0 ? k1 : k2;
            if (Kinds.ConformsTo(m, k1, k2)) return direction > 0 ? k2 : k1;
            if (Kinds.ConformsTo(m, k2, k1)) return direction > 0 ? k1 : k2;
            if (direction > 0)
            {
                for (var k = k1; k is not null; k = Super(m, k))
                    if (Kinds.ConformsTo(m, k2, k))
                        return k;
                return m.KValue;
            }
            else
            {
                return m.KNil;
            }
        }
    }

    // ------------------------------------------------------------------------
    // Compatibility

    /// <summary>Unpacks a list of declarations into an array of values, indexed 1 to 26.</summary>
    public static void UnpackKvd(Kind?[] vals, KindVariableDeclaration? kvd)
    {
        for (var i = 0; i < 27; i++) vals[i] = null;
        for (; kvd is not null; kvd = kvd.Next) vals[kvd.KvNumber] = kvd.KvValue;
    }

    /// <summary>
    /// Tests conformance if <paramref name="allowCasts"/> is false, returning
    /// <see cref="Kinds.AlwaysMatch"/> if and only if from ≤ to; and otherwise tests
    /// compatibility, returning any of the three match values.
    /// </summary>
    public static int OrderRelation(KindsModule m, Kind? from, Kind? to, bool allowCasts)
    {
        if (Kinds.GetVariableNumber(m, to) > 0)
        {
            var r = MatchAgainstKindVariable(m, to!, from, allowCasts);
            if (r is not null) return r.Value;
        }
        if (Kinds.GetVariableNumber(m, from) > 0)
        {
            var r = MatchAgainstKindVariable(m, from!, to, allowCasts);
            if (r is not null) return r.Value;
        }

        // Deal separately with the sayability of lists
        if (Kinds.GetConstruct(from) == m.ConListOf && Kinds.Eq(to, m.KSayableValue))
        {
            var ck = Kinds.UnaryConstructionMaterial(from);
            if (Kinds.Eq(ck, m.KNil)) return Kinds.AlwaysMatch;
            if (ck is null) return Kinds.AlwaysMatch; // for an internal test case making dodgy lists
            return OrderRelation(m, ck, m.KSayableValue, allowCasts);
        }

        // Deal separately with the top and bottom of the lattice
        if (Kinds.Eq(to, m.KValue)) return Kinds.AlwaysMatch;
        if (Kinds.Eq(from, m.KNil)) return Kinds.AlwaysMatch;

        // Deal separately with the special role of the unknown kind
        if (to is null && from is null) return Kinds.AlwaysMatch;
        if (to is null || from is null) return Kinds.NeverMatch;

        // The general case of compatibility
        var fA = KindConstructors.Arity(from.Construct);
        var tA = KindConstructors.Arity(to.Construct);
        var arity = fA < tA ? fA : tA;
        var o = Kinds.AlwaysMatch;
        if (from.Construct != to.Construct)
            o = ConstructCompatible(m, from, to, allowCasts);
        var fallen = false;
        for (var i = 0; i < arity; i++)
        {
            if (Vacuous(from.KcArgs[i]) && Vacuous(to.KcArgs[i]))
                continue;
            int thisO;
            if (KindConstructors.Variance(from.Construct, i) == Covariant)
                thisO = OrderRelation(m, from.KcArgs[i], to.KcArgs[i], allowCasts);
            else
                thisO = OrderRelation(m, to.KcArgs[i], from.KcArgs[i], allowCasts);
            switch (thisO)
            {
                case Kinds.NeverMatch:
                    o = thisO;
                    break;
                case Kinds.SometimesMatch:
                    if (o != Kinds.NeverMatch)
                    {
                        o = thisO;
                        fallen = true;
                    }
                    break;
            }
        }
        if (fallen && to.Construct != m.ConListOf) return Kinds.NeverMatch;
        return o;

        bool Vacuous(Kind? k) => Latticework.Vacuous(m, k);
    }

    public static bool Vacuous(KindsModule m, Kind? k) => Kinds.Eq(k, m.KNil) || Kinds.Eq(k, m.KVoid);

    public static int ConstructCompatible(KindsModule m, Kind from, Kind to, bool allowCasts)
    {
        Kind? k = from;
        while (k is not null)
        {
            if (Kinds.Eq(k, to)) return Kinds.AlwaysMatch;
            k = Super(m, k);
        }
        if (allowCasts && KindConstructors.FindCast(m, from.Construct, to.Construct))
            return Kinds.AlwaysMatch;
        k = to;
        while (k is not null)
        {
            if (Kinds.Eq(k, from))
            {
                if (m.HierarchyAllowsSometimesMatchKindsCallback is not null)
                {
                    if (m.HierarchyAllowsSometimesMatchKindsCallback(from))
                        return Kinds.SometimesMatch;
                }
                else
                {
                    return Kinds.SometimesMatch;
                }
            }
            k = Super(m, k);
        }
        return Kinds.NeverMatch;
    }

    /// <summary>
    /// Upstream's <c>Deal separately with matches against kind variables</c>: the result,
    /// or null where upstream's code falls through to the cases below (which happens only
    /// for an invalid kind-checker mode).
    /// </summary>
    private static int? MatchAgainstKindVariable(KindsModule m, Kind varK, Kind? otherK, bool allowCasts)
    {
        switch (m.KindCheckerMode)
        {
            case MatchKindVariablesAsSymbols:
                if (Kinds.GetVariableNumber(m, otherK) == Kinds.GetVariableNumber(m, varK)) return Kinds.AlwaysMatch;
                return Kinds.NeverMatch;
            case MatchKindVariablesAsUniversal:
                return Kinds.AlwaysMatch;
            default:
                {
                    var vn = Kinds.GetVariableNumber(m, varK);
                    if (Kinds.GetVariableStipulation(m, varK) is not null)
                    {
                        // Act on a declaration usage, where inference is allowed
                        switch (m.KindCheckerMode)
                        {
                            case MatchKindVariablesInferringValues:
                                if (OrderRelation(m, otherK, Kinds.GetVariableStipulation(m, varK), allowCasts) != Kinds.AlwaysMatch)
                                    return Kinds.NeverMatch;
                                m.Foundation.LogIf(m.KindCheckingDA, "Inferring kind variable %d from %u (declaration %u)\n",
                                    vn, otherK, Kinds.GetVariableStipulation(m, varK));
                                m.ValuesOfKindVariables[vn] = otherK;
                                // The declaration is registered, as Dash walks the declarations made
                                // since a marker in creation order.
                                m.Foundation.Memory.Register(new KindVariableDeclaration { KvNumber = vn, KvValue = otherK, Next = null });
                                return Kinds.AlwaysMatch;
                            case MatchKindVariablesAsValues:
                                return Kinds.AlwaysMatch;
                        }
                    }
                    else
                    {
                        // Act on an ordinary usage, where inference is not allowed
                        switch (m.KindCheckerMode)
                        {
                            case MatchKindVariablesInferringValues:
                                return Kinds.AlwaysMatch;
                            case MatchKindVariablesAsValues:
                                m.Foundation.LogIf(m.KindCheckingDA, "Checking %u against kind variable %d (=%u)\n",
                                    otherK, vn, m.ValuesOfKindVariables[vn]);
                                if (OrderRelation(m, otherK, m.ValuesOfKindVariables[vn], allowCasts) == Kinds.NeverMatch)
                                    return Kinds.NeverMatch;
                                else
                                    return Kinds.AlwaysMatch;
                        }
                    }
                    break;
                }
        }
        return null;
    }

    // ------------------------------------------------------------------------
    // Logging

    public static void ShowVariables(KindsModule m)
    {
        var f = m.Foundation;
        f.Log("Variables: ");
        for (var i = 1; i <= 26; i++)
        {
            var k = m.ValuesOfKindVariables[i];
            if (k is null) continue;
            f.Log("%c=%u ", (char)('A' + i - 1), k);
        }
        f.Log("\n");
    }

    public static void ShowFrameVariables(KindsModule m)
    {
        var f = m.Foundation;
        var shown = 0;
        for (var i = 1; i <= 26; i++)
        {
            var k = Kinds.VariableFromContext(m, i);
            if (k is not null)
            {
                if (shown++ == 0) f.LogIf(m.MatchingDA, "Stack frame uses kind variables: ");
                f.LogIf(m.MatchingDA, "%c=%u ", (char)('A' + i - 1), k);
            }
        }
        if (shown == 0) f.LogIf(m.MatchingDA, "Stack frame sets no kind variables");
        f.LogIf(m.MatchingDA, "\n");
    }
}
