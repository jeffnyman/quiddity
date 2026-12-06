// Ported from Glulxe 0.6.1: float.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // float.c: Glulxe code for floating-point operations. FLOAT_SUPPORT and DOUBLE_SUPPORT
    // are on and FLOAT_NOT_NATIVE is off, so floats are encoded by reinterpreting their
    // bits; doubles are always encoded by bit manipulation.

    internal int InitFloat()
    {
        // Check and make sure the native float format is really IEEE-754 single-precision.
        // (sizeof(gfloat32) is always 4 here.)
        if (EncodeFloat(-1.0f) != 0xBF800000)
        {
            FatalErrorHandler("The gfloat32 format of -1 did not match.", null, 0, 0);
            return 0;
        }
        return 1;
    }

    // Encode and decode floats by reinterpret-casting.

    internal static uint EncodeFloat(float val)
    {
        return BitConverter.SingleToUInt32Bits(val);
    }

    internal static float DecodeFloat(uint val)
    {
        return BitConverter.UInt32BitsToSingle(val);
    }

    // We don't try to implement a reinterpret-cast version of these functions. Just seems
    // too risky, what with endianness and who knows what else.

    internal static void EncodeDouble(double val, out uint reshi, out uint reslo)
    {
        double absval;
        uint sign;
        int expo;
        double mant;
        uint fhi, flo;

        if (double.IsNegative(val)) // signbit()
        {
            sign = 0x80000000;
            absval = -val;
        }
        else
        {
            sign = 0x0;
            absval = val;
        }

        if (double.IsInfinity(val))
            goto Infinity;

        if (double.IsNaN(val))
            goto NotANumber;

        mant = Frexp(absval, out expo);

        // Normalize mantissa to be in the range [1.0, 2.0)
        if (0.5 <= mant && mant < 1.0)
        {
            mant *= 2.0;
            expo--;
        }
        else if (mant == 0.0)
        {
            expo = 0;
        }
        else
        {
            goto Infinity;
        }

        if (expo >= 1024)
        {
            goto Infinity;
        }
        else if (expo < -1022)
        {
            // Denormalized (very small) number
            mant = Math.ScaleB(mant, 1022 + expo); // ldexp()
            expo = 0;
        }
        else if (!(expo == 0 && mant == 0.0))
        {
            expo += 1023;
            mant -= 1.0; // Get rid of leading 1
        }

        // fhi receives the high 28 bits; flo the low 24 bits (total 52 bits)
        mant *= 268435456.0;          // 2^28
        fhi = (uint)mant;             // Truncate
        mant -= fhi;
        mant *= 16777216.0;           // 2^24
        flo = (uint)(mant + 0.5);     // Round

        if ((flo >> 24) != 0)
        {
            // The carry propagated out of a string of 24 1 bits.
            flo = 0;
            fhi++;
            if ((fhi >> 28) != 0)
            {
                // And it also propagated out of the next 28 bits.
                fhi = 0;
                expo++;
                if (expo >= 255)
                    goto Infinity;
            }
        }

        reshi = sign | unchecked((uint)(expo << 20)) | (fhi >> 8);
        reslo = ((fhi & 0xFF) << 24) | flo;
        return;

    Infinity:
        reshi = sign | 0x7FF00000;
        reslo = 0x00000000;
        return;

    NotANumber:
        reshi = sign | 0x7FF80000;
        reslo = 0x00000001;
        return;
    }

    internal static double DecodeDouble(uint valhi, uint vallo)
    {
        bool sign;
        int expo;
        uint manthi, mantlo;
        double res;

        // First byte
        sign = (valhi & 0x80000000) != 0;
        expo = (int)((valhi >> 20) & 0x7FF);
        manthi = valhi & 0xFFFFF;
        mantlo = vallo;

        if (expo == 2047)
        {
            if (manthi == 0 && mantlo == 0)
            {
                // Infinity
                return sign ? double.NegativeInfinity : double.PositiveInfinity;
            }
            else
            {
                // Not a number. C's NAN is the quiet NaN 0x7FF8000000000000, and -NAN
                // sets its sign bit; .NET's double.NaN has the sign bit set, so build
                // both explicitly.
                return sign ? BitConverter.UInt64BitsToDouble(0xFFF8000000000000UL)
                    : BitConverter.UInt64BitsToDouble(0x7FF8000000000000UL);
            }
        }

        res = mantlo / 4503599627370496.0 + manthi / 1048576.0;

        if (expo == 0)
        {
            expo = -1022;
        }
        else
        {
            res += 1.0;
            expo -= 1023;
        }
        res = Math.ScaleB(res, expo); // ldexp()

        return sign ? -res : res;
    }

    /// <summary>
    /// C's <c>frexp()</c> for finite values: the mantissa in [0.5, 1) (or 0 for 0) and
    /// the binary exponent, exactly (both are exact operations in IEEE arithmetic).
    /// </summary>
    private static double Frexp(double x, out int expo)
    {
        if (x == 0.0 || double.IsNaN(x) || double.IsInfinity(x))
        {
            expo = 0;
            return x;
        }
        ulong bits = BitConverter.DoubleToUInt64Bits(x);
        int e = (int)((bits >> 52) & 0x7FF);
        if (e == 0)
        {
            // Subnormal: scale up into the normal range first.
            x *= 18014398509481984.0; // 2^54
            bits = BitConverter.DoubleToUInt64Bits(x);
            e = (int)((bits >> 52) & 0x7FF) - 54;
        }
        expo = e - 1022;
        bits = (bits & 0x800FFFFFFFFFFFFFUL) | (1022UL << 52);
        return BitConverter.UInt64BitsToDouble(bits);
    }
}
#pragma warning restore CA1707
