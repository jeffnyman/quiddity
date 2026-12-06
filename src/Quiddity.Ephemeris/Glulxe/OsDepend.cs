// Ported from Glulxe 0.6.1: osdepend.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // osdepend.c: Glulxe platform-dependent code: memory allocation, random numbers, and
    // sorting. The reference build defines OS_STDC, so this is that branch.

    /// <summary>
    /// The clock that seeds the random-number generator when <c>@setrandom</c> is given 0:
    /// C's <c>time(NULL)</c>, in seconds since 1970. Defaults to the real clock; a host can
    /// replace it to make "truly random" runs reproducible.
    /// </summary>
    public Func<long> Time { get; set; } = () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>
    /// <c>glulx_malloc()</c>: allocate a chunk of memory of <paramref name="len"/> bytes.
    /// The C memory is uninitialized; this is zeroed. Allocation does not fail here.
    /// </summary>
    internal static byte[] GlulxMalloc(uint len)
    {
        return new byte[len];
    }

    /// <summary><c>glulx_malloc()</c> for an array of <paramref name="count"/> elements of a given type.</summary>
    internal static T[] GlulxMalloc<T>(uint count)
    {
        return new T[count];
    }

    /// <summary>
    /// <c>glulx_realloc()</c>: resize a chunk of memory, as a new array of
    /// <paramref name="len"/> elements holding the old contents (as many as fit).
    /// </summary>
    internal static T[] GlulxRealloc<T>(T[]? ptr, uint len)
    {
        var res = new T[len];
        if (ptr is not null)
            Array.Copy(ptr, res, Math.Min(ptr.Length, (int)len));
        return res;
    }

    /// <summary><c>glulx_free()</c>: deallocate a chunk of memory; the garbage collector does this.</summary>
    internal static void GlulxFree(object? ptr)
    {
    }

    // We have a slightly baroque random-number scheme. If the Glulx @setrandom opcode is
    // given seed 0, we use "true" randomness; under OS_STDC that is our xoshiro128**
    // seeded from the clock (RAND_SET_SEED() is xo_seed_random(time(NULL)), RAND_GET() is
    // xo_random()). If @setrandom is given a nonzero seed, we use the same xoshiro128**
    // seeded with it.

    internal int RandUseNative = 1;

    private void RandSetSeed()
    {
        // time(NULL) is a time_t, truncated to glui32 by the call.
        XoSeedRandom(unchecked((uint)Time()));
    }

    private uint RandGet() => XoRandom();

    /// <summary><c>glulx_setrandom()</c>: set the random-number seed, and also select which RNG to use.</summary>
    internal void GlulxSetrandom(uint seed)
    {
        if (seed == 0)
        {
            RandUseNative = 1;
            RandSetSeed();
        }
        else
        {
            RandUseNative = 0;
            XoSeedRandom(seed);
        }
    }

    /// <summary><c>glulx_random()</c>: a random number in the range 0 to 2^32-1.</summary>
    internal uint GlulxRandom()
    {
        if (RandUseNative != 0)
            return RandGet();
        else
            return XoRandom();
    }

    // This is the "xoshiro128**" random-number generator and seed function.
    // Adapted from: https://prng.di.unimi.it/xoshiro128starstar.c

    internal readonly uint[] XoTable = new uint[4];

    private void XoSeedRandom4(uint seed0, uint seed1, uint seed2, uint seed3)
    {
        // Set up the 128-bit state from four integers.
        XoTable[0] = seed0;
        XoTable[1] = seed1;
        XoTable[2] = seed2;
        XoTable[3] = seed3;
    }

    private void XoSeedRandom(uint seed)
    {
        // Set up the 128-bit state from a single 32-bit integer. We rely on a different
        // RNG, SplitMix32. This isn't high-quality, but we just need to get a bunch of bits
        // into xo_table.
        unchecked
        {
            for (int ix = 0; ix < 4; ix++)
            {
                seed += 0x9E3779B9;
                uint s = seed;
                s ^= s >> 15;
                s *= 0x85EBCA6B;
                s ^= s >> 13;
                s *= 0xC2B2AE35;
                s ^= s >> 16;
                XoTable[ix] = s;
            }
        }
    }

    private uint XoRandom()
    {
        unchecked
        {
            // rotl(x, k) => (x << k) | (x >> (32 - k)), inlined.
            uint t1x5 = XoTable[1] * 5;
            uint result = ((t1x5 << 7) | (t1x5 >> (32 - 7))) * 9;

            uint t1s9 = XoTable[1] << 9;

            XoTable[2] ^= XoTable[0];
            XoTable[3] ^= XoTable[1];
            XoTable[1] ^= XoTable[2];
            XoTable[0] ^= XoTable[3];

            XoTable[2] ^= t1s9;

            uint t3 = XoTable[3];
            XoTable[3] = (t3 << 11) | (t3 >> (32 - 11));

            return result;
        }
    }

    /// <summary>
    /// <c>glulx_sort()</c>: a wrapper for <c>qsort()</c>, sorting <paramref name="count"/>
    /// records of <paramref name="size"/> elements each (the C counts bytes; here the unit
    /// is the array's element type) starting at <paramref name="addr"/>. The comparator
    /// receives pointers to two records. glibc's qsort is a stable merge sort when it can
    /// allocate its buffer, so this is a stable merge sort too, comparing in the same way
    /// (equal records keep their order).
    /// </summary>
    internal static void GlulxSort<T>(Ptr<T> addr, int count, int size, Func<Ptr<T>, Ptr<T>, int> comparefunc)
    {
        if (count <= 1)
            return;
        var tmp = new T[count * size];
        MergeSort(addr.Array!, addr.Offset, count, size, tmp, comparefunc);
    }

    /// <summary>
    /// glibc's msort_with_tmp: split into n1 = n/2 and n2 = n - n1, sort each half, then
    /// merge, taking from the first half while it compares &lt;= 0.
    /// </summary>
    private static void MergeSort<T>(T[] arr, int start, int n, int size, T[] tmp, Func<Ptr<T>, Ptr<T>, int> cmp)
    {
        if (n <= 1)
            return;

        int n1 = n / 2;
        int n2 = n - n1;
        int b1 = start;
        int b2 = start + n1 * size;

        MergeSort(arr, b1, n1, size, tmp, cmp);
        MergeSort(arr, b2, n2, size, tmp, cmp);

        int t = 0;
        while (n1 > 0 && n2 > 0)
        {
            if (cmp(new Ptr<T>(arr, b1), new Ptr<T>(arr, b2)) <= 0)
            {
                Array.Copy(arr, b1, tmp, t, size);
                b1 += size;
                --n1;
            }
            else
            {
                Array.Copy(arr, b2, tmp, t, size);
                b2 += size;
                --n2;
            }
            t += size;
        }
        if (n1 > 0)
        {
            Array.Copy(arr, b1, tmp, t, n1 * size);
        }
        Array.Copy(tmp, 0, arr, start, (n - n2) * size);
    }

    // FLOAT_SUPPORT

    /// <summary>
    /// <c>glulx_powf()</c>: this wrapper handles all special cases, even if the underlying
    /// powf() function doesn't. (MathF.Pow may differ from glibc's powf in the last bit;
    /// to be checked against the reference.)
    /// </summary>
    internal static float GlulxPowf(float val1, float val2)
    {
        if (val1 == 1.0f)
            return 1.0f;
        else if ((val2 == 0.0f) || (val2 == -0.0f))
            return 1.0f;
        else if ((val1 == -1.0f) && float.IsInfinity(val2))
            return 1.0f;
        return MathF.Pow(val1, val2);
    }

    // DOUBLE_SUPPORT

    /// <summary><c>glulx_pow()</c>: same for pow(). (Math.Pow may differ from glibc's pow in the last bit.)</summary>
    internal static double GlulxPow(double val1, double val2)
    {
        if (val1 == 1.0)
            return 1.0;
        else if ((val2 == 0.0) || (val2 == -0.0))
            return 1.0;
        else if ((val1 == -1.0) && double.IsInfinity(val2))
            return 1.0;
        return Math.Pow(val1, val2);
    }
}
#pragma warning restore CA1707
