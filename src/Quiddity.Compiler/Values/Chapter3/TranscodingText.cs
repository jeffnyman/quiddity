// Ported from Inform 7, values module: Chapter 3/Transcoding Text.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int CtCapitalise = 1; // CT_CAPITALISE
    public const int CtExpandApostrophes = 2; // CT_EXPAND_APOSTROPHES
    public const int CtRecogniseApostropheSubstitution = 4; // CT_RECOGNISE_APOSTROPHE_SUBSTITUTION
    public const int CtRecogniseUnicodeSubstitution = 8; // CT_RECOGNISE_UNICODE_SUBSTITUTION
    public const int CtDequote = 16; // CT_DEQUOTE
    public const int CtForArray = 32; // CT_FOR_ARRAY
    public const int CtBoxQuotation = 64; // CT_BOX_QUOTATION
    public const int CtRaw = 128; // CT_RAW
    public const int CtI6 = 256; // CT_I6
    public const int CtExpandApostrophesRawly = 512; // CT_EXPAND_APOSTROPHES_RAWLY
    public const int MaxUnisubLength = 128; // MAX_UNISUB_LENGTH
}

public static partial class TranscodeText
{
    public static void FromWideString(CompilerModule cm, TextStream? OUT, WideText p, int options) =>
        throw Seam.NotPorted("TranscodeText__from_wide_string");

    public static void FromWideStringForEmission(CompilerModule cm, TextStream? OUT, WideText p) =>
        throw Seam.NotPorted("TranscodeText__from_wide_string_for_emission");

    public static void BqFromWideString(CompilerModule cm, TextStream? OUT, WideText p) =>
        throw Seam.NotPorted("TranscodeText__bq_from_wide_string");

    public static void FromStream(CompilerModule cm, TextStream? OUT, TextStream? p, int options) =>
        throw Seam.NotPorted("TranscodeText__from_stream");

    public static int ExpandUnisub(CompilerModule cm, TextStream? OUT, WideText p, int i) =>
        throw Seam.NotPorted("TranscodeText__expand_unisub");

    public static int ExpandUnisubS(CompilerModule cm, TextStream? OUT, TextStream? p, int i) =>
        throw Seam.NotPorted("TranscodeText__expand_unisub_S");

    public static void FromTextWithOptions(CompilerModule cm, TextStream? OUT, Wording W, int opts, int raw) =>
        throw Seam.NotPorted("TranscodeText__from_text_with_options");

    public static void Comment(CompilerModule cm, TextStream? OUT, Wording W) =>
        throw Seam.NotPorted("TranscodeText__comment");

    public static void FromText(CompilerModule cm, TextStream? OUT, Wording W) =>
        throw Seam.NotPorted("TranscodeText__from_text");
}
