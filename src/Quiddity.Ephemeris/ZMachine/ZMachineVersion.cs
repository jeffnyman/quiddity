// Derived from Rezrov: src/Rezrov.ZMachine/ZMachineVersion.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine;

/// <summary>
/// The Z-Machine version a story file was compiled for, of the three this
/// interpreter plays.
/// </summary>
/// <remarks>
/// [zm 11.1] The version is byte $00 of the header, and it is the first
/// thing an interpreter has to know, since almost every other rule in the
/// standard is qualified by version.
///
/// Inform 7 makes Z-machine story files in Versions 5 and 8 only. Version 8
/// was proposed by Graham Nelson to allow larger story files for the
/// Inform compiler; [zm 1.2.4] it follows Version 5 in everything except
/// the packed address scale and the file length divisor. Inform 6 can
/// also make Version 3, the version of most of Infocom's games, which
/// libraries such as PunyInform still favor because the smallest
/// machines can play it. A story file of any other version is refused
/// when its header is read.
/// </remarks>
public enum ZMachineVersion : byte
{
    V3 = 3,
    V5 = 5,
    V8 = 8,
}
