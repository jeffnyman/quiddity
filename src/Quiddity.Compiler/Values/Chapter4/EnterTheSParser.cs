// Ported from Inform 7, values module: Chapter 4/Enter the S-Parser.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesNonterminals
{
    private int SPlainTextR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_plain_text_NTMR");

    private int SPlainTextWithEqualsR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_plain_text_with_equals_NTMR");

    private int SValueR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_value_NTMR");

    private int SConditionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_condition_NTMR");

    private int SNonActionConditionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_non_action_condition_NTMR");

    private int STypeExpressionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_type_expression_NTMR");

    private int SDescriptiveTypeExpressionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_descriptive_type_expression_NTMR");

    private int SPhraseTokenTypeR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_phrase_token_type_NTMR");

    private int STypeExpressionOrValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_type_expression_or_value_NTMC");

    private int SExplicitActionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_explicit_action_NTMR");

    private int SConstantActionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_constant_action_NTMR");
}

public static partial class SParser
{
    public static void ParseVoidPhrase(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("SParser__parse_void_phrase");

    public static void ParseSayTerm(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("SParser__parse_say_term");

    public static void ParsePhraseInner(CompilerModule cm, ParseNode? p, int asSayTerm) =>
        throw Seam.NotPorted("SParser__parse_phrase_inner");
}
