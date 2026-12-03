// Ported from Inform 7, assertions module: Chapter 5/Phrase Type Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>id_type_token</c>.</summary>
public sealed class IdTypeToken
{
    public int Construct;
    public Wording TokenName;
    public ParseNode? ToMatch;
    public Kind? TokenKind;
}

/// <summary>Upstream's <c>say_details</c>.</summary>
public sealed class SayDetails
{
    public int SayPhrase;
    public int SayPhraseRunningOn;
    public int SayPhraseStreamPosition;
    public int SayPhraseStreamTokenAt;
    public int SayPhraseStreamClosingTokenAt;
    public int SayControlStructure;
}

/// <summary>Upstream's <c>inline_details</c>.</summary>
public sealed class InlineDetails
{
    public int InvokedInlineNotAsCall;
    public int LetPhrase;
    public int AssignmentPhrase;
    public int OffsetAssignmentPhrase;
    public int ArithmeticalOperation;
    public int BlockFollows;
    public WideText OnlyInLoop;
}

/// <summary>Upstream's <c>id_type_data</c>.</summary>
public sealed class IdTypeData
{
    public Wording RegistrationText;
    public int[] WordSequence = new int[32];
    public int NoWords;
    public IdTypeToken[] TokenSequence = CArrays.New<IdTypeToken>(10);
    public int NoTokens;
    public int MannerOfReturn;
    public Kind? ReturnKind;
    public IdOptionsData OptionsData = new();
    public SayDetails AsSay = new();
    public InlineDetails AsInline = new();
    public int NowDeprecated;
}

public sealed partial class AssertionsModule
{
    public const int MaxTokensPerPhrase = 10; // MAX_TOKENS_PER_PHRASE
    public const int MaxWordsPerPhrase = 32; // MAX_WORDS_PER_PHRASE
    public const int ErroneousIdtc = 0; // ERRONEOUS_IDTC
    public const int StandardIdtc = 1; // STANDARD_IDTC
    public const int NewLocalIdtc = 2; // NEW_LOCAL_IDTC
    public const int OldLocalIdtc = 3; // OLD_LOCAL_IDTC
    public const int ConditionIdtc = 4; // CONDITION_IDTC
    public const int StorageIdtc = 5; // STORAGE_IDTC
    public const int TableRefIdtc = 6; // TABLE_REF_IDTC
    public const int KindNameIdtc = 7; // KIND_NAME_IDTC
    public const int VoidIdtc = 8; // VOID_IDTC
    public const int NoSayCs = 0; // NO_SAY_CS
    public const int IfSayCs = 1; // IF_SAY_CS
    public const int OtherwiseSayCs = 2; // OTHERWISE_SAY_CS
    public const int OtherwiseIfSayCs = 3; // OTHERWISE_IF_SAY_CS
    public const int EndIfSayCs = 4; // END_IF_SAY_CS
    public const int SspNone = 0; // SSP_NONE
    public const int SspStart = 1; // SSP_START
    public const int SspMiddle = 2; // SSP_MIDDLE
    public const int SspEnd = 3; // SSP_END
    public const int NotALetPhrase = 0; // NOT_A_LET_PHRASE
    public const int AssignmentLetPhrase = 1; // ASSIGNMENT_LET_PHRASE
    public const int EquationLetPhrase = 2; // EQUATION_LET_PHRASE
    public const int DontKnowMor = 1; // DONT_KNOW_MOR
    public const int DecidesNothingMor = 2; // DECIDES_NOTHING_MOR
    public const int DecidesValueMor = 3; // DECIDES_VALUE_MOR
    public const int DecidesConditionMor = 4; // DECIDES_CONDITION_MOR
    public const int DecidesNothingAndReturnsMor = 5; // DECIDES_NOTHING_AND_RETURNS_MOR
    public const int NotASayPhrase = 0; // NOT_A_SAY_PHRASE
    public const int AMiscellaneousSayPhrase = 1; // A_MISCELLANEOUS_SAY_PHRASE
    public const int ThePrimordialSayPhrase = 2; // THE_PRIMORDIAL_SAY_PHRASE
    public const int NoBlockFollows = 0; // NO_BLOCK_FOLLOWS
    public const int MiscellaneousBlockFollows = 1; // MISCELLANEOUS_BLOCK_FOLLOWS
    public const int ConditionalBlockFollows = 2; // CONDITIONAL_BLOCK_FOLLOWS
    public const int LoopBodyBlockFollows = 3; // LOOP_BODY_BLOCK_FOLLOWS
    public const int PastePhraseFormat = 1; // PASTE_PHRASE_FORMAT
    public const int IndexPhraseFormat = 2; // INDEX_PHRASE_FORMAT

    public int FirstSayMade; // first_say_made
    public int NoLetsMade; // no_lets_made
}

public static partial class IDTypeData
{
    public static IdTypeData? New(CompilerModule cm) =>
        throw Seam.NotPorted("IDTypeData__new");

    public static void SetSpec(CompilerModule cm, IdTypeToken? idtt, ParseNode? spec) =>
        throw Seam.NotPorted("IDTypeData__set_spec");

    public static Kind? TokenKind(CompilerModule cm, IdTypeData? idtd, int i) =>
        throw Seam.NotPorted("IDTypeData__token_kind");

    public static void SubstituteSpec(CompilerModule cm, IdTypeData? idtd, int i, ref Kind? declarations) =>
        throw Seam.NotPorted("IDTypeData__substitute_spec");

    public static void SetMor(CompilerModule cm, IdTypeData? idtd, int mor, Kind? K) =>
        throw Seam.NotPorted("IDTypeData__set_mor");

    public static int GetMor(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__get_mor");

    public static Kind? GetReturnKind(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__get_return_kind");

    public static string? DescribeMannerOfReturn(CompilerModule cm, int mor, IdTypeData? idtd, ref Kind? K) =>
        throw Seam.NotPorted("IDTypeData__describe_manner_of_return");

    public static Kind? Kind(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__kind");

    public static int ContainsVariables(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__contains_variables");

    public static int TokenContainsVariable(CompilerModule cm, IdTypeData? idtd, int v) =>
        throw Seam.NotPorted("IDTypeData__token_contains_variable");

    public static int GetNoTokens(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__get_no_tokens");

    public static int IndexOfTokenCreatingAVariable(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__index_of_token_creating_a_variable");

    public static int PreambleRequiresPropertyValue(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__preamble_requires_property_value");

    public static int Deprecated(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__deprecated");

    public static void DeprecatePhrase(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__deprecate_phrase");

    public static int Comparison(CompilerModule cm, IdTypeData? phtd1, IdTypeData? phtd2) =>
        throw Seam.NotPorted("IDTypeData__comparison");

    public static int InlineTypeDataComparison(CompilerModule cm, IdTypeData? phtd1, IdTypeData? phtd2) =>
        throw Seam.NotPorted("IDTypeData__inline_type_data_comparison");

    public static SayDetails? NewSayDetails(CompilerModule cm) =>
        throw Seam.NotPorted("IDTypeData__new_say_details");

    public static void MakeSd(CompilerModule cm, SayDetails? sd, int ro, int cs, int pos, int at, int cat) =>
        throw Seam.NotPorted("IDTypeData__make_sd");

    public static void LogSayDetails(CompilerModule cm, SayDetails? sd) =>
        throw Seam.NotPorted("IDTypeData__log_say_details");

    public static int IsASayPhrase(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__is_a_say_phrase");

    public static int IsASayXPhrase(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__is_a_say_X_phrase");

    public static int IsASpareSayXPhrase(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__is_a_spare_say_X_phrase");

    public static int IsThePrimordialSay(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__is_the_primordial_say");

    public static void GetSayData(CompilerModule cm, SayDetails? sd, ref int sayCs, ref int sspTok, ref int sspCtok, ref int sspPos) =>
        throw Seam.NotPorted("IDTypeData__get_say_data");

    public static int PrefaceForSayHTML(CompilerModule cm, TextStream? OUT, SayDetails? sd, int pasteFormat) =>
        throw Seam.NotPorted("IDTypeData__preface_for_say_HTML");

    public static void EpilogueForSayHTML(CompilerModule cm, TextStream? OUT, SayDetails? sd, int pasteFormat) =>
        throw Seam.NotPorted("IDTypeData__epilogue_for_say_HTML");

    public static int SspMatches(CompilerModule cm, IdTypeData? idtd, int sspTok, int listPos, ref Wording W) =>
        throw Seam.NotPorted("IDTypeData__ssp_matches");

    public static InlineDetails? NewInlineDetails(CompilerModule cm) =>
        throw Seam.NotPorted("IDTypeData__new_inline_details");

    public static void MakeId(CompilerModule cm, InlineDetails? id, int op, int assgn, int offset, int let, int blk, int onlyIn) =>
        throw Seam.NotPorted("IDTypeData__make_id");

    public static void LogInlineDetails(CompilerModule cm, InlineDetails? id) =>
        throw Seam.NotPorted("IDTypeData__log_inline_details");

    public static void MakeInline(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__make_inline");

    public static int InvokedInline(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__invoked_inline");

    public static int IsALetAssignment(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__is_a_let_assignment");

    public static int IsALetEquation(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__is_a_let_equation");

    public static int ArithmeticOperation(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__arithmetic_operation");

    public static int IsArithmeticPhrase(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__is_arithmetic_phrase");

    public static int IsAssignmentPhrase(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__is_assignment_phrase");

    public static int IsOffsetAssignmentPhrase(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__is_offset_assignment_phrase");

    public static WideText OnlyIn(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__only_in");

    public static int BlockFollows(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("IDTypeData__block_follows");

    public static int ReturnDecidedDimensionally(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__return_decided_dimensionally");

    public static void Log(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__log");

    public static void LogBriefly(CompilerModule cm, IdTypeData? idtd) =>
        throw Seam.NotPorted("IDTypeData__log_briefly");

    public static void WriteHTMLRepresentation(CompilerModule cm, TextStream? OUT, IdTypeData? idtd, int pasteFormat, ParseNode? inv) =>
        throw Seam.NotPorted("IDTypeData__write_HTML_representation");

    public static void InvWriteHTMLRepresentation(CompilerModule cm, TextStream? OUT, ParseNode? inv) =>
        throw Seam.NotPorted("IDTypeData__inv_write_HTML_representation");
}
