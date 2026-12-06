// Derived from Rezrov: src/Rezrov.ZMachine/InterpreterNumber.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine;

/// <summary>
/// The interpreter numbers Infocom assigned to its own platforms, stored
/// in header byte $1E.
/// </summary>
/// <remarks>
/// [zm 11.1.3] An interpreter should pick the number most suitable for the
/// machine it runs on. In Version 5 that barely matters, except that
/// Beyond Zork changes its character graphics based on it.
///
/// [zm 11.1.3.1] Modern games are strongly discouraged from testing this
/// value for anything that changes gameplay.
/// </remarks>
public enum InterpreterNumber : byte
{
    Unspecified = 0,

    /// <summary>Infocom's in-house mainframe.</summary>
    DecSystem20 = 1,
    AppleIIe = 2,
    Macintosh = 3,
    Amiga = 4,
    AtariST = 5,
    IbmPc = 6,
    Commodore128 = 7,
    Commodore64 = 8,
    AppleIIc = 9,
    AppleIIgs = 10,
    TandyColor = 11,
}
