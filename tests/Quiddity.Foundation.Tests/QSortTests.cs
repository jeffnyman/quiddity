using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// Checks <see cref="QSort"/> against glibc's <c>qsort</c> (<c>Data/qsort-oracle.txt</c>,
/// produced by <c>Data/qsort-probe.c</c>): with a consistent comparison, a comparison
/// with ties, and one which is not consistent, so that the results show the same
/// comparisons were made in the same order.
/// </summary>
public sealed class QSortTests
{
    [Fact]
    public void MatchesGlibc()
    {
        Comparison<int>[] cmps =
        [
            (a, b) => a - b,
            (a, b) => a / 10 - b / 10,
            (a, b) => (a * 7 + b * 3) % 5 - 2,
        ];
        var expected = File.ReadAllLines(
            Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Foundation.Tests", "Data", "qsort-oracle.txt"));
        var line = 0;
        for (var c = 0; c < 3; c++)
            for (var n = 0; n <= 40; n++)
            {
                var a = new int[n];
                for (var i = 0; i < n; i++) a[i] = i * 37 % 101;
                QSort.Sort(a, cmps[c]);
                Assert.Equal(expected[line++], $"{c} {n}:" + string.Concat(a.Select(x => " " + x)));
            }
    }
}
