// Ported from Inform 7, kinds module: Chapter 3/Scaled Arithmetic Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Kinds;

/// <summary>
/// The linear function relating a number as written to the number stored at run-time:
/// <c>x</c> units is stored as <c>M*x + O</c> (upstream's <c>scaling_transformation</c>,
/// held by value).
/// </summary>
public struct ScalingTransformation
{
    /// <summary>Or if not, use real.</summary>
    public bool UseIntegerScaling;

    /// <summary>The O value, if integers are used.</summary>
    public int IntO;

    /// <summary>The M value, if integers are used.</summary>
    public int IntM;

    /// <summary>The O value, if real numbers are used.</summary>
    public double RealO;

    /// <summary>The M value, if real numbers are used.</summary>
    public double RealM;

    // Used only in the definition process

    /// <summary>One of the <c>LpScaled*</c> constants.</summary>
    public int ScalingMode;

    public int IntScalar;
    public double RealScalar;
}

/// <summary>
/// Scalings and offsets used when storing arithmetic values at run-time (upstream's
/// <c>Kinds::Scalings::</c>). Upstream's functions which emit Inter code for scaled
/// arithmetic are part of the compiler's port, since they need its code emitter.
/// </summary>
public static class KindsScalings
{
    public const int LpScaledUp = 1;
    public const int LpScaledDown = -1;
    public const int LpScaledAt = 2;

    // ------------------------------------------------------------------------
    // Logging

    public static void Describe(FoundationModule f, TextStream? output, ScalingTransformation sc)
    {
        f.WriteTo(output, "scaling: x units --> ");
        if (sc.UseIntegerScaling)
            f.WriteTo(output, "%d x + %x stored at runtime (int)", sc.IntM, sc.IntO);
        else
            f.WriteTo(output, "%g x + %g stored at runtime (real)", sc.RealM, sc.RealO);
        switch (sc.ScalingMode)
        {
            case LpScaledUp: f.WriteTo(output, " (defined as benchmark * "); break;
            case LpScaledDown: f.WriteTo(output, " (defined as benchmark / "); break;
            case LpScaledAt: f.WriteTo(output, " (defined as scaled at "); break;
        }
        if (sc.UseIntegerScaling) f.WriteTo(output, "%d)", sc.IntScalar);
        else f.WriteTo(output, "%g)", sc.RealScalar);
    }

    // ------------------------------------------------------------------------
    // Definition

    /// <summary>A new scaling, pegged absolutely or relative to the benchmark; M is calculated later.</summary>
    public static ScalingTransformation New(bool integerValued, int scaled, int intS, double realS, int offset,
        double realOffset)
    {
        var sc = new ScalingTransformation
        {
            UseIntegerScaling = integerValued,
            IntO = 0,
            RealO = 0.0,
        };
        if (integerValued) sc.IntO = offset;
        else sc.RealO = realOffset;
        sc.IntM = 1;
        sc.RealM = 1.0;
        sc.ScalingMode = scaled;
        sc.IntScalar = intS;
        sc.RealScalar = realS;
        return sc;
    }

    public static void ConvertToReal(ref ScalingTransformation sc)
    {
        if (sc.UseIntegerScaling)
        {
            sc.RealO = sc.IntO;
            sc.IntO = 0;
            sc.RealM = sc.IntM;
            sc.IntM = 1;
            sc.RealScalar = sc.IntScalar;
            sc.IntScalar = 1;
            sc.UseIntegerScaling = false;
        }
    }

    /// <summary>
    /// Calculates M for a scaling added to a kind's list; returns a factor by which to
    /// increase the M values of everything else in the list (1 for none).
    /// </summary>
    public static int DetermineM(KindsModule m, ref ScalingTransformation sc, ScalingTransformation? benchmarkSc,
        bool first, bool equiv, bool alt)
    {
        var rescaleTheOthersByThis = 1;
        if (first)
        {
            // Determine M for the first scaling of the list
            if ((sc.IntScalar != 1 || sc.RealScalar != 1.0) &&
                (sc.ScalingMode == LpScaledUp || sc.ScalingMode == LpScaledDown || equiv ||
                 (sc.ScalingMode == LpScaledAt && !sc.UseIntegerScaling)))
                m.ProblemHandler(KindsModule.LPCantScaleYetKindError, null, null, null, null);
            sc.IntM = sc.IntScalar;
        }
        else
        {
            // Determine M for a subsequent scaling of the list
            if ((sc.IntScalar != 1 || sc.RealScalar != 1.0) && alt && sc.ScalingMode == LpScaledAt)
                m.ProblemHandler(KindsModule.LPCantScaleTwiceKindError, null, null, null, null);
            if (equiv)
            {
                if (sc.UseIntegerScaling) sc.IntM = sc.IntScalar;
                else sc.RealM = sc.RealScalar;
            }
            else
            {
                if (benchmarkSc is null) InternalErrorException.Raise("no benchmark for comparison", "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w", 439);
                var b = benchmarkSc!.Value;
                if (sc.ScalingMode == LpScaledDown)
                {
                    if (sc.UseIntegerScaling)
                    {
                        var bm = b.IntM;
                        var k = sc.IntScalar;
                        var g = KindsDimensions.Gcd(bm, k);
                        sc.IntM = bm / g;
                        rescaleTheOthersByThis = k / g;
                    }
                    else
                    {
                        sc.RealM = b.RealM / sc.RealScalar;
                    }
                }
                else if (sc.ScalingMode == LpScaledUp)
                {
                    if (sc.UseIntegerScaling) sc.IntM = unchecked(b.IntM * sc.IntScalar);
                    else sc.RealM = b.RealM * sc.RealScalar;
                }
                else if (sc.ScalingMode == LpScaledAt)
                {
                    if (sc.UseIntegerScaling) sc.IntM = b.IntM;
                    else sc.RealM = b.RealM;
                }
            }
        }
        return rescaleTheOthersByThis;
    }

    // ------------------------------------------------------------------------
    // Enlarging and contracting

    public static ScalingTransformation Enlarge(ScalingTransformation sc, int f)
    {
        if (sc.UseIntegerScaling) sc.IntM = unchecked(sc.IntM * f);
        else sc.RealM *= f;
        return sc;
    }

    public static ScalingTransformation Contract(ScalingTransformation sc, int f, out bool losesAccuracy)
    {
        losesAccuracy = false;
        if (sc.UseIntegerScaling)
        {
            if (sc.IntM % f != 0) losesAccuracy = true;
            sc.IntM /= f;
        }
        else
        {
            sc.RealM /= f;
        }
        return sc;
    }

    // ------------------------------------------------------------------------
    // Using scalings

    /// <summary>A <c>strcmp</c>-like comparison, used for sorting scalings into ascending order of magnitude.</summary>
    public static int Compare(ScalingTransformation a, ScalingTransformation b)
    {
        if (a.UseIntegerScaling != b.UseIntegerScaling)
            InternalErrorException.Raise("scalings incomparable", "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w", 508);
        if (a.UseIntegerScaling)
        {
            if (a.IntM > b.IntM) return 1;
            if (a.IntM < b.IntM) return -1;
            if (a.IntO > b.IntO) return 1;
            if (a.IntO < b.IntO) return -1;
        }
        else
        {
            if (a.RealM > b.RealM) return 1;
            if (a.RealM < b.RealM) return -1;
            if (a.RealO > b.RealO) return 1;
            if (a.RealO < b.RealO) return -1;
        }
        return 0;
    }

    public static int GetIntegerMultiplier(ScalingTransformation sc) => sc.IntM;

    public static bool InvolvesScaleChange(ScalingTransformation sc) => sc.IntM != 1 || sc.RealM != 1.0;

    // ------------------------------------------------------------------------
    // Scaled arithmetic at compile-time

    /// <summary>The run-time value corresponding to 1 unit.</summary>
    public static int Quantum(ScalingTransformation sc) => QuantaToValue(sc, 1);

    public static double RealQuantum(ScalingTransformation sc) => RealQuantaToValue(sc, 1.0);

    public static int QuantaToValue(ScalingTransformation sc, int q) => unchecked(q * sc.IntM + sc.IntO);

    public static double RealQuantaToValue(ScalingTransformation sc, double q) => q * sc.RealM + sc.RealO;

    /// <summary>Expresses the run-time value <paramref name="v"/> as a whole number of quanta and a remainder.</summary>
    public static void ValueToQuanta(int v, ScalingTransformation sc, out int q, out int r)
    {
        if (!sc.UseIntegerScaling) InternalErrorException.Raise("inversion unimplemented", "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w", 579);
        r = unchecked(v - sc.IntO) % sc.IntM;
        q = unchecked(v - sc.IntO) / sc.IntM;
    }

    public static double RealValueToQuanta(double v, ScalingTransformation sc) => (v - sc.RealO) / sc.RealM;
}
