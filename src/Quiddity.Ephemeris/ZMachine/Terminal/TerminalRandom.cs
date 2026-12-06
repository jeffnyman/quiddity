using Quiddity.Ephemeris.ZMachine.Execution;

namespace Quiddity.Ephemeris.ZMachine.Terminal;

/// <summary>
/// The random numbers of the dumb-frotz interpreter that upstream's tests use, as observed
/// from outside: a 32-bit linear congruential generator seeded from the clock, and a
/// counting sequence for small seeds.
/// </summary>
/// <remarks>
/// Each draw advances the state A to <c>0x015A4E35 * A + 1</c> (modulo 2^32) and takes
/// <c>(A &gt;&gt; 16) &amp; 0x7FFF</c>, which a range reduces to <c>r % range + 1</c>. The
/// state starts as the low 15 bits of the Unix time, and is set so again by a range of 0
/// and by a restart. A negative range -n sets the state to n when n is 1000 or more;
/// below that it starts a count: the k-th draw after it is <c>((k - 1) mod n) + 1</c>,
/// reduced to the range as <c>(c - 1) % range + 1</c>.
/// </remarks>
public sealed class TerminalRandom : IRandomGenerator
{
    private const uint Multiplier = 0x015A4E35;
    private const int CountingLimit = 1000;

    private readonly Func<long> _clock;
    private readonly uint? _seed;
    private int _countLength;
    private int _counted;

    /// <summary>A generator seeded from <paramref name="clock"/>, the Unix time in seconds.</summary>
    public TerminalRandom(Func<long> clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _clock = clock;
        Start();
    }

    /// <summary>
    /// A generator whose state starts as <paramref name="seed"/> rather than from the
    /// clock, at the start and at each restart.
    /// </summary>
    public TerminalRandom(Func<long> clock, uint seed)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _clock = clock;
        _seed = seed;
        Start();
    }

    /// <summary>The generator's state, A.</summary>
    public uint State { get; private set; }

    /// <summary>Whether draws come from the counting sequence a small seed starts.</summary>
    public bool IsCounting => _countLength > 0;

    public ushort Next(int range)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(range, 1);

        if (_countLength > 0)
        {
            var c = (_counted % _countLength) + 1;
            _counted++;
            return (ushort)(((c - 1) % range) + 1);
        }

        unchecked
        {
            State = (Multiplier * State) + 1;
        }

        var r = (int)((State >> 16) & 0x7FFF);
        return (ushort)((r % range) + 1);
    }

    public void Seed(int seed)
    {
        if (seed < CountingLimit)
        {
            _countLength = Math.Max(seed, 1);
            _counted = 0;
        }
        else
        {
            _countLength = 0;
            State = unchecked((uint)seed);
        }
    }

    public void SeedRandomly()
    {
        _countLength = 0;
        State = FromClock();
    }

    public void Restarted() => Start();

    private void Start()
    {
        _countLength = 0;
        State = _seed ?? FromClock();
    }

    private uint FromClock() => (uint)(_clock() & 0x7FFF);
}
