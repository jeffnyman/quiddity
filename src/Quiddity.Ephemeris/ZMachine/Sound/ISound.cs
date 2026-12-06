// Derived from Rezrov: src/Rezrov.ZMachine/Sound/ISound.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine.Sound;

/// <summary>
/// What a host provides for sound, which for the stories Inform 7 makes
/// in Versions 5 and 8 is a bleep.
/// </summary>
/// <remarks>
/// [zm 9.2] Every interpreter offers the two bleeps of sound_effect 1
/// and 2. [zm 9.1] Sampled sounds come from a resource file this
/// interpreter does not read, so [zm 9.1.2] it tells the game they are
/// unavailable and a game that asks for one anyway is told so.
/// </remarks>
public interface ISound
{
    /// <summary>
    /// [zm 9.2] A bleep: 1 is high-pitched, 2 low-pitched.
    /// </summary>
    void Bleep(int number);
}

/// <summary>
/// A host with no audio at all: a bleep that goes nowhere.
/// </summary>
public sealed class NoSound : ISound
{
    public static NoSound Instance { get; } = new();

    public void Bleep(int number)
    {
    }
}
