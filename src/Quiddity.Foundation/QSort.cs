// Part of Quiddity: an emulation of the C library's qsort, as on the reference platform.
// Licensed under the Artistic License 2.0.

namespace Quiddity.Foundation;

/// <summary>
/// C's <c>qsort</c> as the reference platform's C library (glibc 2.39) carries it out
/// for the arrays Inform sorts: a top-down merge sort (<c>msort_with_tmp</c>), which
/// is stable. Upstream sorts with comparisons which can return 0 for distinct items
/// (text literals with equal texts, for instance), and then this reproduces the order
/// the reference build produces, which .NET's unstable sorts would not; it also
/// makes the same comparisons, so a comparison which is not consistent gives the
/// same result too.
/// </summary>
/// <remarks>
/// glibc falls back to a heap sort only when it cannot allocate a temporary array,
/// which for arrays of pointers means one bigger than a quarter of physical memory.
/// </remarks>
public static class QSort
{
    public static void Sort<T>(T[] array, Comparison<T> cmp)
    {
        if (array.Length <= 1) return;
        var tmp = new T[array.Length];
        MsortWithTmp(array, 0, array.Length, tmp, cmp);
    }

    private static void MsortWithTmp<T>(T[] b, int start, int n, T[] t, Comparison<T> cmp)
    {
        if (n <= 1) return;
        var n1 = n / 2;
        var n2 = n - n1;
        var b1 = start;
        var b2 = start + n1;
        MsortWithTmp(b, b1, n1, t, cmp);
        MsortWithTmp(b, b2, n2, t, cmp);
        var tmp = 0;
        while (n1 > 0 && n2 > 0)
        {
            if (cmp(b[b1], b[b2]) <= 0)
            {
                t[tmp++] = b[b1++];
                n1--;
            }
            else
            {
                t[tmp++] = b[b2++];
                n2--;
            }
        }
        while (n1 > 0)
        {
            t[tmp++] = b[b1++];
            n1--;
        }
        // The remaining n2 elements of the second half are already in place.
        Array.Copy(t, 0, b, start, n - n2);
    }
}
