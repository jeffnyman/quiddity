namespace Quiddity.Ephemeris.ZMachine.Execution;

/// <summary>
/// The source of the numbers the random opcode hands out, which a host
/// may replace to reproduce another interpreter's sequence exactly.
/// </summary>
/// <remarks>
/// [zm 2.4] The generator is either "random" or "predictable". The
/// interpreter maps the random opcode onto these three calls: a positive
/// range asks for a number, a negative one seeds, and zero asks for the
/// random state again. <see cref="RandomGenerator"/> is the default.
/// </remarks>
public interface IRandomGenerator
{
    /// <summary>
    /// [zm 2.4.1] A value from 1 to <paramref name="range"/> inclusive,
    /// for a range of 1 to 32767.
    /// </summary>
    ushort Next(int range);

    /// <summary>
    /// [zm 2.4.2] Switches to the predictable state with a seed, which is
    /// the positive value of the negative range the game gave.
    /// </summary>
    void Seed(int seed);

    /// <summary>
    /// [zm 2.4] Switches to the random state, as a range of 0 asks.
    /// </summary>
    void SeedRandomly();

    /// <summary>
    /// [zm op:restart] The game has restarted. The standard keeps the
    /// generator out of the state a restart puts back, so by default
    /// nothing happens; a generator reproducing an interpreter that
    /// reseeds here does so.
    /// </summary>
    void Restarted()
    {
    }
}
