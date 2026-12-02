// Ported from inweb, foundation module: Chapter 4/Characters.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// Classification and conversion of individual characters, each held as a
/// Unicode code point (upstream's <c>inchar32_t</c>).
/// </summary>
/// <remarks>
/// Upstream implements the C-library-style tests (<c>isalpha</c>, <c>tolower</c>,
/// and so on) by calling the C library, and never calls <c>setlocale</c>, so they
/// follow the "C" locale: only ASCII letters and digits are recognized, and
/// case conversion affects only <c>A</c> to <c>Z</c> and <c>a</c> to <c>z</c>.
/// These functions reproduce that exactly, for every code point.
/// </remarks>
public static partial class Characters
{
    /// <summary>The single character value given a non-Unicode meaning: a newline inside quoted text.</summary>
    public const uint NewlineInString = 0x7F;

    public static uint ToLower(uint c) => c is >= 'A' and <= 'Z' ? c + 32 : c;

    public static uint ToUpper(uint c) => c is >= 'a' and <= 'z' ? c - 32 : c;

    public static bool IsAlpha(uint c) => IsUpper(c) || IsLower(c);

    public static bool IsDigit(uint c) => c is >= '0' and <= '9';

    public static bool IsUpper(uint c) => c is >= 'A' and <= 'Z';

    public static bool IsLower(uint c) => c is >= 'a' and <= 'z';

    public static bool IsAlnum(uint c) => IsAlpha(c) || IsDigit(c);

    public static bool IsCntrl(uint c) => c < 32;

    public static bool Vowel(uint c) => c is 'a' or 'e' or 'i' or 'o' or 'u';

    public static bool IsSpaceOrTab(uint c) => c is ' ' or '\t';

    public static bool IsWhitespace(uint c) => c is ' ' or '\t' or '\n';

    /// <summary>
    /// Characters that count as white space under the Treaty of Babel rules on
    /// leading and trailing spaces in iFiction records.
    /// </summary>
    public static bool IsBabelWhitespace(uint c) =>
        c is ' ' or '\t' or 0x0A or 0x0D or NewlineInString;

    /// <summary>ASCII white space, and beyond that all non-ASCII Unicode characters of category Zs.</summary>
    public static bool IsUnicodeWhitespace(uint c) => c switch
    {
        0x0009 or 0x000A or 0x000C or 0x000D or 0x0020 => true,
        0x00A0 => true, // NO-BREAK SPACE
        0x1680 => true, // OGHAM SPACE MARK
        >= 0x2000 and <= 0x200A => true, // EN QUAD to HAIR SPACE
        0x202F => true, // NARROW NO-BREAK SPACE
        0x205F => true, // MEDIUM MATHEMATICAL SPACE
        0x3000 => true, // IDEOGRAPHIC SPACE
        _ => false,
    };

    /// <summary>ASCII punctuation, using the CommonMark definition.</summary>
    public static bool IsAsciiPunctuation(uint c) =>
        c is (>= 0x21 and <= 0x2F) or (>= 0x3A and <= 0x40) or (>= 0x5B and <= 0x60) or (>= 0x7B and <= 0x7E);

    public static bool IsAsciiLetter(uint c) => c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z');

    public static bool IsAsciiDigit(uint c) => c is >= '0' and <= '9';

    public static bool IsControlCharacter(uint c) => c is (>= 0x01 and <= 0x1F) or 0x7F;

    /// <summary>
    /// Combines a Unicode combining accent with the letter before it, sufficiently
    /// to handle every character in the ZSCII set; returns 0 if they do not combine.
    /// </summary>
    public static uint CombineAccent(uint accent, uint letter) => (accent, letter) switch
    {
        // combining grave
        (0x0300, 'a') => 0xE0,
        (0x0300, 'e') => 0xE8,
        (0x0300, 'i') => 0xEC,
        (0x0300, 'o') => 0xF2,
        (0x0300, 'u') => 0xF9,
        (0x0300, 'A') => 0xC0,
        (0x0300, 'E') => 0xC8,
        (0x0300, 'I') => 0xCC,
        (0x0300, 'O') => 0xD2,
        (0x0300, 'U') => 0xD9,
        // combining acute
        (0x0301, 'a') => 0xE1,
        (0x0301, 'e') => 0xE9,
        (0x0301, 'i') => 0xED,
        (0x0301, 'o') => 0xF3,
        (0x0301, 'u') => 0xFA,
        (0x0301, 'y') => 0xFF,
        (0x0301, 'A') => 0xC1,
        (0x0301, 'E') => 0xC9,
        (0x0301, 'I') => 0xCD,
        (0x0301, 'O') => 0xD3,
        (0x0301, 'U') => 0xDA,
        // combining circumflex
        (0x0302, 'a') => 0xE2,
        (0x0302, 'e') => 0xEA,
        (0x0302, 'i') => 0xEE,
        (0x0302, 'o') => 0xF4,
        (0x0302, 'u') => 0xFB,
        (0x0302, 'A') => 0xC2,
        (0x0302, 'E') => 0xCA,
        (0x0302, 'I') => 0xCE,
        (0x0302, 'O') => 0xD4,
        (0x0302, 'U') => 0xDB,
        // combining tilde
        (0x0303, 'a') => 0xE3,
        (0x0303, 'n') => 0xF1,
        (0x0303, 'o') => 0xF5,
        (0x0303, 'A') => 0xC3,
        (0x0303, 'N') => 0xD1,
        (0x0303, 'O') => 0xD5,
        // combining diaeresis
        (0x0308, 'a') => 0xE4,
        (0x0308, 'e') => 0xEB,
        (0x0308, 'u') => 0xFC,
        (0x0308, 'o') => 0xF6,
        (0x0308, 'i') => 0xEF,
        (0x0308, 'A') => 0xC4,
        (0x0308, 'E') => 0xCB,
        (0x0308, 'U') => 0xDC,
        (0x0308, 'O') => 0xD6,
        (0x0308, 'I') => 0xCF,
        // combining cedilla
        (0x0327, 'c') => 0xE7,
        (0x0327, 'C') => 0xC7,
        _ => 0,
    };

    /// <summary>Strips accents, then replaces anything outside ASCII with a hyphen.</summary>
    public static uint MakeFilenameSafe(uint charcode)
    {
        charcode = RemoveAccent(charcode);
        if (charcode >= 128) charcode = '-';
        return charcode;
    }

    /// <summary>Strips the accent, if present, from an ISO Latin-1 character.</summary>
    public static uint RemoveAccent(uint charcode) => charcode switch
    {
        0xC0 or 0xC1 or 0xC2 or 0xC3 or 0xC4 or 0xC5 => 'A',
        0xE0 or 0xE1 or 0xE2 or 0xE3 or 0xE4 or 0xE5 => 'a',
        0xC8 or 0xC9 or 0xCA or 0xCB => 'E',
        0xE8 or 0xE9 or 0xEA or 0xEB => 'e',
        0xCC or 0xCD or 0xCE or 0xCF => 'I',
        0xEC or 0xED or 0xEE or 0xEF => 'i',
        0xD2 or 0xD3 or 0xD4 or 0xD5 or 0xD6 or 0xD8 => 'O',
        0xF2 or 0xF3 or 0xF4 or 0xF5 or 0xF6 or 0xF8 => 'o',
        0xD9 or 0xDA or 0xDB or 0xDC => 'U',
        0xF9 or 0xFA or 0xFB or 0xFC => 'u',
        0xDD => 'Y',
        0xFD => 'y',
        0xD1 => 'N',
        0xF1 => 'n',
        0xC7 => 'C',
        0xE7 => 'c',
        0xDF => 's',
        _ => charcode,
    };

    public static bool IsAlphabetic(uint letter) => IsAlpha(RemoveAccent(letter));
}
