namespace Quiddity.Compiler.Tests;

/// <summary>
/// Dividing each class of corpus cases (compiles, problems, documentation examples, the
/// index, internals and builds) between parallel runs, as continuous integration does,
/// or taking a sample of them, as <c>tools/test-compiler-sample.sh</c> does: with the environment variable <c>QUIDDITY_TEST_SHARD</c> set to <c>K/N</c>, only
/// the K-th of every N cases (counting from 1) is run, so that the N runs together cover
/// every case once. Taking every N-th case, rather than a block, spreads the slower sets
/// of cases evenly. Without the variable, every case is run.
/// <para>A class with fewer than N cases would leave some runs with none, and xunit fails a
/// theory with no data. Such a run takes one case instead, the ((K-1) mod count)-th, which
/// another run also takes.</para>
/// </summary>
public static class Shards
{
    public const string Variable = "QUIDDITY_TEST_SHARD";

    public static IEnumerable<string> Select(IEnumerable<string> cases)
    {
        var setting = Environment.GetEnvironmentVariable(Variable);
        if (string.IsNullOrEmpty(setting)) return cases;
        var parts = setting.Split('/');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var k) || !int.TryParse(parts[1], out var n) ||
            n < 1 || k < 1 || k > n)
            throw new InvalidOperationException($"{Variable} must be K/N with 1 <= K <= N, not '{setting}'");
        var all = cases.ToList();
        var mine = all.Where((_, i) => i % n == k - 1).ToList();
        return mine.Count > 0 || all.Count == 0 ? mine : [all[(k - 1) % all.Count]];
    }
}
