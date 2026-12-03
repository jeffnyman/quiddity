// Ported from Inform 7, if module: Chapter 5/Command Grammar Tokens.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>cg_token</c>.</summary>
public sealed class CgToken : Allocated
{
    public Wording TextOfToken;
    public int GrammarTokenCode;
    public ParseNode? WhatTokenDescribes;
    public BinaryPredicate? TokenRelation;
    public NounFilterToken? NounFilter;
    public CommandGrammar? DefinedBy;
    public int SlashClass;
    public int SlashDashDash;
    public CgToken? NextToken;
}

public sealed partial class IFModule
{
    public const int NamedTokenGtc = 1; // NAMED_TOKEN_GTC
    public const int RelatedGtc = 2; // RELATED_GTC
    public const int StuffGtc = 3; // STUFF_GTC
    public const int AnyStuffGtc = 4; // ANY_STUFF_GTC
    public const int AnyThingsGtc = 5; // ANY_THINGS_GTC
    public const int LiteralGtc = 6; // LITERAL_GTC
    public const int UndeterminedGtc = 0; // UNDETERMINED_GTC
    public const int NounTokenGtc = -1; // NOUN_TOKEN_GTC
    public const int MultiTokenGtc = -2; // MULTI_TOKEN_GTC
    public const int MultiinsideTokenGtc = -3; // MULTIINSIDE_TOKEN_GTC
    public const int MultiheldTokenGtc = -4; // MULTIHELD_TOKEN_GTC
    public const int HeldTokenGtc = -5; // HELD_TOKEN_GTC
    public const int CreatureTokenGtc = -6; // CREATURE_TOKEN_GTC
    public const int TopicTokenGtc = -7; // TOPIC_TOKEN_GTC
    public const int MultiexceptTokenGtc = -8; // MULTIEXCEPT_TOKEN_GTC
}

public sealed partial class IFNonterminals
{
    private int GrammarTokenBreakingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("grammar_token_breaking_NTMC");

    private int GrammarTokenC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("grammar_token_NTMC");

    private int StandardGrammarTokenC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("standard_grammar_token_NTMC");

    private int NamedGrammarTokenR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("named_grammar_token_NTMR");
}

public static partial class CGTokens
{
    public static CgToken? CgtOf(CompilerModule cm, Wording W, int lit) =>
        throw Seam.NotPorted("CGTokens__cgt_of");

    public static Wording Break(CompilerModule cm, WideText text, int expand) =>
        throw Seam.NotPorted("CGTokens__break");

    public static int Numerical(CompilerModule cm, int wn) =>
        throw Seam.NotPorted("CGTokens__numerical");

    public static CgToken? Tokenise(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("CGTokens__tokenise");

    public static CgToken? BreakIntoTokens(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("CGTokens__break_into_tokens");

    public static CgToken? BreakIntoTokensR(CompilerModule cm, CgToken? list, Wording W) =>
        throw Seam.NotPorted("CGTokens__break_into_tokens_r");

    public static CgToken? AddToList(CompilerModule cm, CgToken? cgt, CgToken? list) =>
        throw Seam.NotPorted("CGTokens__add_to_list");

    public static Wording Text(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("CGTokens__text");

    public static int IsLiteral(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("CGTokens__is_literal");

    public static int IsI6ParserToken(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("CGTokens__is_I6_parser_token");

    public static int IsTopic(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("CGTokens__is_topic");

    public static int IsMultiple(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("CGTokens__is_multiple");

    public static void Log(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("CGTokens__log");

    public static void IncompatibleChangeProblem(CompilerModule cm, string? tokenTried, string? tokenInstead, string? tokenBetter) =>
        throw Seam.NotPorted("CGTokens__incompatible_change_problem");

    public static ParseNode? Determine(CompilerModule cm, CgToken? cgt, int depth) =>
        throw Seam.NotPorted("CGTokens__determine");

    public static int ScoreBonus(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("CGTokens__score_bonus");

    public static Kind? VerifyAndFindKind(CompilerModule cm, CgToken? cgt, int codeMode, int consultMode) =>
        throw Seam.NotPorted("CGTokens__verify_and_find_kind");

    public static void VerifyRelationToken(CompilerModule cm, BinaryPredicate? bp, Wording W) =>
        throw Seam.NotPorted("CGTokens__verify_relation_token");
}
