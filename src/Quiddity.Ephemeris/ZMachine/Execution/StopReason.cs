// Derived from Rezrov: src/Rezrov.ZMachine/Execution/StopReason.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine.Execution;

/// <summary>
/// Why a run of the interpreter came back.
/// </summary>
/// <remarks>
/// A game being played only ever ends one way. Something driving the
/// game rather than playing it needs to know the difference between
/// having arrived there and having run out of road.
/// </remarks>
public enum StopReason
{
    /// <summary>[zm op:quit] The game ended.</summary>
    Quit,

    /// <summary>
    /// The instruction count ran out with the game still going.
    /// </summary>
    Limit,
}
