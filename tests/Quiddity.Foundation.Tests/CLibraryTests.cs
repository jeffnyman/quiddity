using System.Globalization;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// Checks the C library emulation against results recorded from glibc
/// (<c>Data/clibrary-glibc.tsv</c>, produced by <c>Data/clibrary-probe.c</c>).
/// </summary>
public sealed class CLibraryTests
{
    private static readonly string[] Lines = File.ReadAllLines(
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Foundation.Tests", "Data", "clibrary-glibc.tsv"));

    /// <summary>The inputs given to <c>atoi</c> by the probe, in order.</summary>
    private static readonly string[] AtoiInputs =
    [
        "0", "42", "-17", "  12x", "+5", "\t\n 9", "", "abc", "2147483647", "2147483648", "-2147483649",
        "99999999999999999999", "-99999999999999999999", "4294967296", "9223372036854775807", "9223372036854775808",
    ];

    [Fact]
    public void IntegerFormattingMatchesGlibc()
    {
        var checkedCount = 0;
        foreach (var line in Lines.Where(l => l.StartsWith("I\t", StringComparison.Ordinal)))
        {
            var f = line.Split('\t');
            var value = int.Parse(f[2], CultureInfo.InvariantCulture);
            Assert.Equal(f[3], CLibrary.FormatInt(Spec(f[1]), value) + Tail(f[1]));
            checkedCount++;
        }
        Assert.True(checkedCount > 100);
    }

    [Fact]
    public void GFormattingMatchesGlibc()
    {
        var checkedCount = 0;
        foreach (var line in Lines.Where(l => l.StartsWith("G\t", StringComparison.Ordinal)))
        {
            var f = line.Split('\t');
            var value = double.Parse(f[2], NumberStyles.Float, CultureInfo.InvariantCulture);
            Assert.Equal(f[3], CLibrary.FormatG(Spec(f[1]), value) + Tail(f[1]));
            checkedCount++;
        }
        Assert.True(checkedCount > 100);
    }

    [Fact]
    public void AtoiMatchesGlibc()
    {
        var results = Lines.Where(l => l.StartsWith("A\t", StringComparison.Ordinal)).Select(l => l[2..]).ToArray();
        Assert.Equal(AtoiInputs.Length, results.Length);
        for (var i = 0; i < AtoiInputs.Length; i++)
            Assert.Equal(results[i], CLibrary.Atoi(Encoding.ASCII.GetBytes(AtoiInputs[i])).ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>The conversion specification alone: a probe format such as <c>%-5d|</c> ends in a marker.</summary>
    private static string Spec(string format) => format.TrimEnd('|');

    private static string Tail(string format) => format.EndsWith('|') ? "|" : "";
}
