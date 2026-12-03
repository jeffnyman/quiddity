// Ported from Inform 7, assertions module: Chapter 5/Parsing Type Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int DecRann = 1; // DEC_RANN
    public const int DevRann = 2; // DEV_RANN
    public const int TocRann = 3; // TOC_RANN
    public const int TovRann = 4; // TOV_RANN
    public const int ToRann = 5; // TO_RANN
    public const int NoAnn = 0; // NO_ANN
    public const int SayAnn = 1; // SAY_ANN
    public const int LetAnn = 2; // LET_ANN
    public const int BlockAnn = 3; // BLOCK_ANN
    public const int InLoopAnn = 4; // IN_LOOP_ANN
    public const int InAnn = 5; // IN_ANN
    public const int ConditionalAnn = 6; // CONDITIONAL_ANN
    public const int LoopAnn = 7; // LOOP_ANN
    public const int NoSann = 1; // NO_SANN
    public const int ControlSann = 2; // CONTROL_SANN
    public const int BeginSann = 3; // BEGIN_SANN
    public const int ContinueSann = 4; // CONTINUE_SANN
    public const int EndmSann = 5; // ENDM_SANN
    public const int EndSann = 6; // END_SANN

    public int NoTruthStateDecisionsAllowed; // no_truth_state_decisions_allowed
}

public sealed partial class AssertionsNonterminals
{
    private int ToReturnDataC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("to_return_data_NTMC");

    private int ReturnKindC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("return_kind_NTMC");

    private int PhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_preamble_NTMC");

    private int ToPreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("to_preamble_NTMC");

    private int SayPreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("say_preamble_NTMC");

    private int PhraseVettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_vetting_NTMC");

    private int PhraseDefinitionWordOrTokenC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_definition_word_or_token_NTMC");

    private int PhraseTokenDeclarationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_token_declaration_NTMC");

    private int SKindAsNameTokenR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_kind_as_name_token_NTMR");
}

public static partial class ParsingIDTypeData
{
    public static void Parse(CompilerModule cm, IdTypeData? idtd, Wording XW) =>
        throw Seam.NotPorted("ParsingIDTypeData__parse");

    public static Wording PhtdParseReturnData(CompilerModule cm, IdTypeData? idtd, Wording XW) =>
        throw Seam.NotPorted("ParsingIDTypeData__phtd_parse_return_data");

    public static Wording PhtdParseDoodads(CompilerModule cm, IdTypeData? idtd, Wording W, ref int sayFlag) =>
        throw Seam.NotPorted("ParsingIDTypeData__phtd_parse_doodads");

    public static void PhtdMainPrototype(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("ParsingIDTypeData__phtd_main_prototype");

    public static int FindKindVariableDomains(CompilerModule cm, Kind? K, ref int usages, ref Kind? declarations) =>
        throw Seam.NotPorted("ParsingIDTypeData__find_kind_variable_domains");

    public static ParseNode? Match(CompilerModule cm, Kind? K, Wording W) =>
        throw Seam.NotPorted("ParsingIDTypeData__match");
}
