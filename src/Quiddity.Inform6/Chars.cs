// Ported from Inform 6.45: chars.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>uchar[256] source_to_iso_grid</c></summary>
    internal byte[] SourceToIsoGrid = new byte[256];

    /// <summary>C: <c>int32[256] iso_to_unicode_grid</c></summary>
    internal int[] IsoToUnicodeGrid = new int[256];

    /// <summary>C: <c>int[128] character_digit_value</c></summary>
    internal int[] CharacterDigitValue = new int[128];

    /// <summary>C: <c>static char * accents</c> (initialized)</summary>
    internal CStr Accents;

    /// <summary>C: <c>uchar[3][27] alphabet</c></summary>
    internal byte[][] Alphabet = Inform6Compiler.NewArray2<byte>(3, 27);

    /// <summary>C: <c>int alphabet_modified</c></summary>
    internal int AlphabetModified;

    /// <summary>C: <c>int[78] alphabet_used</c></summary>
    internal int[] AlphabetUsed = new int[78];

    /// <summary>C: <c>int[256] iso_to_alphabet_grid</c></summary>
    internal int[] IsoToAlphabetGrid = new int[256];

    /// <summary>C: <c>int[256] zscii_to_alphabet_grid</c></summary>
    internal int[] ZsciiToAlphabetGrid = new int[256];

    /// <summary>C: <c>int[256] zscii_to_iso_grid</c></summary>
    internal int[] ZsciiToIsoGrid = new int[256];

    /// <summary>C: <c>int zscii_defn_modified</c></summary>
    internal int ZsciiDefnModified;

    /// <summary>C: <c>int zscii_high_water_mark</c></summary>
    internal int ZsciiHighWaterMark;

    /// <summary>C: <c>int32[97] zscii_to_unicode_grid</c></summary>
    internal int[] ZsciiToUnicodeGrid = new int[97];

    /// <summary>C: <c>int[10] default_zscii_highset_sizes</c> (initialized)</summary>
    internal int[] DefaultZsciiHighsetSizes = new int[10];

    /// <summary>C: <c>int32[69] default_zscii_to_unicode_c01</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC01 = new int[69];

    /// <summary>C: <c>int32[81] default_zscii_to_unicode_c2</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC2 = new int[81];

    /// <summary>C: <c>int32[71] default_zscii_to_unicode_c3</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC3 = new int[71];

    /// <summary>C: <c>int32[82] default_zscii_to_unicode_c4</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC4 = new int[82];

    /// <summary>C: <c>int32[92] default_zscii_to_unicode_c5</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC5 = new int[92];

    /// <summary>C: <c>int32[48] default_zscii_to_unicode_c6</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC6 = new int[48];

    /// <summary>C: <c>int32[71] default_zscii_to_unicode_c7</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC7 = new int[71];

    /// <summary>C: <c>int32[27] default_zscii_to_unicode_c8</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC8 = new int[27];

    /// <summary>C: <c>int32[62] default_zscii_to_unicode_c9</c> (initialized)</summary>
    internal int[] DefaultZsciiToUnicodeC9 = new int[62];

    /// <summary>C: <c>int textual_form_length</c></summary>
    internal int TextualFormLength;

    /// <summary>C: <c>int textual_form_error</c></summary>
    internal int TextualFormError;

    /// <summary>C: <c>static make_iso_to_alphabet_grid</c>: <c>void (void)</c></summary>
    internal void MakeIsoToAlphabetGrid() => throw Seam.NotPorted("chars.c", "make_iso_to_alphabet_grid");

    /// <summary>C: <c>map_new_zchar</c>: <c>void (int32)</c></summary>
    internal void MapNewZchar(int unicode) => throw Seam.NotPorted("chars.c", "map_new_zchar");

    /// <summary>C: <c>new_alphabet</c>: <c>void (char *, int)</c></summary>
    internal void NewAlphabet(CStr text, int which_alph) => throw Seam.NotPorted("chars.c", "new_alphabet");

    /// <summary>C: <c>static new_alphabet_raw</c>: <c>void (char *)</c></summary>
    internal void NewAlphabetRaw(CStr text) => throw Seam.NotPorted("chars.c", "new_alphabet_raw");

    /// <summary>C: <c>static finish_new_alphabet</c>: <c>void (void)</c></summary>
    internal void FinishNewAlphabet() => throw Seam.NotPorted("chars.c", "finish_new_alphabet");

    /// <summary>C: <c>static read_source_to_iso_file</c>: <c>void (uchar *)</c></summary>
    internal void ReadSourceToIsoFile(CStr uccg) => throw Seam.NotPorted("chars.c", "read_source_to_iso_file");

    /// <summary>C: <c>static make_source_to_iso_grid</c>: <c>void (void)</c></summary>
    internal void MakeSourceToIsoGrid() => throw Seam.NotPorted("chars.c", "make_source_to_iso_grid");

    /// <summary>C: <c>iso_to_unicode</c>: <c>int (int)</c></summary>
    internal int IsoToUnicode(int iso) => throw Seam.NotPorted("chars.c", "iso_to_unicode");

    /// <summary>C: <c>static zscii_unicode_map</c>: <c>void (int, int32)</c></summary>
    internal void ZsciiUnicodeMap(int zscii, int unicode) => throw Seam.NotPorted("chars.c", "zscii_unicode_map");

    /// <summary>C: <c>static make_unicode_zscii_map</c>: <c>void (void)</c></summary>
    internal void MakeUnicodeZsciiMap() => throw Seam.NotPorted("chars.c", "make_unicode_zscii_map");

    /// <summary>C: <c>new_zscii_character</c>: <c>void (int32, int)</c></summary>
    internal void NewZsciiCharacter(int u, int plus_flag) => throw Seam.NotPorted("chars.c", "new_zscii_character");

    /// <summary>C: <c>static new_zscii_characters_raw</c>: <c>void (char *)</c></summary>
    internal void NewZsciiCharactersRaw(CStr text) => throw Seam.NotPorted("chars.c", "new_zscii_characters_raw");

    /// <summary>C: <c>new_zscii_finished</c>: <c>void (void)</c></summary>
    internal void NewZsciiFinished() => throw Seam.NotPorted("chars.c", "new_zscii_finished");

    /// <summary>C: <c>unicode_to_zscii</c>: <c>int (int32)</c></summary>
    internal int UnicodeToZscii(int u) => throw Seam.NotPorted("chars.c", "unicode_to_zscii");

    /// <summary>C: <c>zscii_to_unicode</c>: <c>int32 (int)</c></summary>
    internal int ZsciiToUnicode(int z) => throw Seam.NotPorted("chars.c", "zscii_to_unicode");

    /// <summary>C: <c>text_to_unicode</c>: <c>int32 (char *)</c></summary>
    internal int TextToUnicode(CStr text) => throw Seam.NotPorted("chars.c", "text_to_unicode");

    /// <summary>C: <c>zscii_to_text</c>: <c>int (char *, int)</c></summary>
    internal int ZsciiToText(CStr text, int zscii) => throw Seam.NotPorted("chars.c", "zscii_to_text");

    /// <summary>C: <c>name_of_iso_set</c>: <c>char *(int)</c></summary>
    internal CStr NameOfIsoSet(int s) => throw Seam.NotPorted("chars.c", "name_of_iso_set");

    /// <summary>C: <c>change_character_set</c>: <c>void (void)</c></summary>
    internal void ChangeCharacterSet() => throw Seam.NotPorted("chars.c", "change_character_set");

    /// <summary>C: <c>make_lower_case</c>: <c>void (char *)</c></summary>
    internal void MakeLowerCase(CStr str) => throw Seam.NotPorted("chars.c", "make_lower_case");

    /// <summary>C: <c>make_upper_case</c>: <c>void (char *)</c></summary>
    internal void MakeUpperCase(CStr str) => throw Seam.NotPorted("chars.c", "make_upper_case");

    /// <summary>C: <c>init_chars_vars</c>: <c>void (void)</c></summary>
    internal void InitCharsVars() => throw Seam.NotPorted("chars.c", "init_chars_vars");

    /// <summary>C: <c>chars_begin_pass</c>: <c>void (void)</c></summary>
    internal void CharsBeginPass() => throw Seam.NotPorted("chars.c", "chars_begin_pass");

    /// <summary>C: <c>chars_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void CharsAllocateArrays() => throw Seam.NotPorted("chars.c", "chars_allocate_arrays");

    /// <summary>C: <c>chars_free_arrays</c>: <c>void (void)</c></summary>
    internal void CharsFreeArrays() => throw Seam.NotPorted("chars.c", "chars_free_arrays");

}
