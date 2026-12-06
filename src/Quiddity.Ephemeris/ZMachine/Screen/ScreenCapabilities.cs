// Derived from Rezrov: src/Rezrov.ZMachine/Screen/ScreenCapabilities.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine.Screen;

/// <summary>
/// What a frontend's screen can do, which the interpreter reports to
/// the game through the header and uses to answer set_font, and who is
/// to lay the lower window's text out.
/// </summary>
/// <remarks>
/// Each of the first five flags maps to something the standard asks the
/// interpreter to declare: [zm 8.3.2] colors, [zm 8.7.1.1] bold and
/// italic, [zm 8.1.2] the fixed pitch font, and [zm 8.1.5] the character
/// graphics font of section 16. <see cref="WrapsText"/> and
/// <see cref="PagesText"/> are about the frontend rather than the game:
/// whether the model should wrap text at the screen's width and page it
/// with [MORE] at its height, as for a grid of cells, or leave both to a
/// frontend that does its own layout.
/// </remarks>
[Flags]
public enum ScreenCapabilities
{
    None = 0,

    /// <summary>[zm 8.3.3] Colors can be shown.</summary>
    Colors = 1 << 2,

    /// <summary>[zm 8.7.1.1] Boldface can be shown.</summary>
    Bold = 1 << 3,

    /// <summary>[zm 8.7.1.1] Italic can be shown.</summary>
    Italic = 1 << 4,

    /// <summary>
    /// [zm 8.1.2] A fixed pitch font is available beside the normal
    /// one, which matters only when the normal font is proportional.
    /// </summary>
    FixedPitch = 1 << 5,

    /// <summary>[zm 8.1.5] Font 3, the character graphics font.</summary>
    CharacterGraphicsFont = 1 << 6,

    /// <summary>
    /// The model should [zm 7.2] wrap the lower window's words at the
    /// screen's width, telling the frontend where each line breaks. A
    /// frontend that wraps for itself leaves this out, and gets the text
    /// as the game printed it, with only the newlines the game asked for.
    /// </summary>
    WrapsText = 1 << 8,

    /// <summary>
    /// The model should [zm 8.4.1] pause for [MORE] once a screenful of
    /// the lower window has gone by since the player last had a chance
    /// to read, by calling <see cref="IScreen.MorePrompt"/>.
    /// </summary>
    PagesText = 1 << 9,

    /// <summary>
    /// The lower window is a fixed grid of characters, so the model both
    /// wraps and pages. A stream leaves both to whatever shows it.
    /// </summary>
    FixedGrid = WrapsText | PagesText,
}
