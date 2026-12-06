// Derived from Rezrov: src/Rezrov.ZMachine/Text/Alphabet.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine.Text;

/// <summary>
/// The three alphabets a Z-character can be read against.
/// </summary>
/// <remarks>
/// [zm 3.2.1] A0 is lower case, A1 upper case, and A2 punctuation, and
/// one of them is current at any moment during decoding.
/// </remarks>
public enum Alphabet
{
    A0 = 0,
    A1 = 1,
    A2 = 2,
}
