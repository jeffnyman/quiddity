using Quiddity.Ephemeris.ZMachine.Terminal;

namespace Quiddity.Ephemeris.Tests.ZMachine.Terminal;

/// <summary>
/// The terminal's random numbers, against sequences the reference interpreter printed.
/// </summary>
public sealed class TerminalRandomTests
{
    private const long FixedTime = 1735689600;

    private static int[] Draw(TerminalRandom random, int count, int range) =>
        Enumerable.Range(0, count).Select(_ => (int)random.Next(range)).ToArray();

    [Fact]
    public void TheClockSeedsTheLowFifteenBitsOfTheState()
    {
        var random = new TerminalRandom(() => FixedTime);

        Assert.Equal(1408u, random.State);
        Assert.Equal([28847, 24377, 9681, 9789, 1073, 10437, 14454, 4474, 20189, 2629], Draw(random, 10, 32767));
        Assert.Equal(32767u, new TerminalRandom(() => 32767).State);
        Assert.Equal(0u, new TerminalRandom(() => 32768).State);
    }

    [Fact]
    public void RangesReduceTheSameDraws()
    {
        var random = new TerminalRandom(() => FixedTime);
        Draw(random, 20, 32767);

        Assert.Equal([11, 90, 83, 78, 51, 35, 90, 99, 41, 59], Draw(random, 10, 100));
    }

    [Fact]
    public void ZeroReseedsFromTheClock()
    {
        var random = new TerminalRandom(() => FixedTime);
        Draw(random, 7, 32767);
        random.SeedRandomly();

        Assert.Equal([28847, 24377, 9681], Draw(random, 3, 32767));
    }

    [Fact]
    public void ASeedOfOneThousandOrMoreIsTheState()
    {
        var random = new TerminalRandom(() => FixedTime);

        random.Seed(1000);
        Assert.Equal([6, 3, 6, 2, 1, 1, 3, 5, 2, 7, 5, 5], Draw(random, 12, 10));
        Assert.Equal([4421, 11595, 26417, 24589, 22631, 14774], Draw(random, 6, 32767));

        random.Seed(32768);
        Assert.Equal([1, 9, 6, 4, 8, 8, 9, 2, 2, 6, 7, 9], Draw(random, 12, 10));
        Assert.Equal([866, 15864, 10575, 32669, 25420, 23809], Draw(random, 6, 32767));
    }

    [Fact]
    public void ASmallSeedCounts()
    {
        var random = new TerminalRandom(() => FixedTime);

        random.Seed(5);
        Assert.True(random.IsCounting);
        Assert.Equal([1, 2, 3, 4, 5, 1, 2, 3, 4, 5, 1, 2], Draw(random, 12, 10));
        Assert.Equal([3, 4, 5, 1, 2, 3], Draw(random, 6, 32767));

        random.Seed(999);
        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 1, 2], Draw(random, 12, 10));
        Assert.Equal([13, 14, 15, 16, 17, 18], Draw(random, 6, 32767));

        random.Seed(7);
        Assert.Equal([1, 2, 3, 1, 2, 3, 1], Draw(random, 7, 3));
    }

    [Fact]
    public void ARestartReseedsAsAtTheStart()
    {
        var random = new TerminalRandom(() => FixedTime);
        Draw(random, 5, 32767);
        random.Seed(3);
        random.Restarted();

        Assert.False(random.IsCounting);
        Assert.Equal([28847, 24377, 9681], Draw(random, 3, 32767));

        var seeded = new TerminalRandom(() => FixedTime, 1);
        Assert.Equal([347, 131, 10983], Draw(seeded, 3, 32767));
    }
}
