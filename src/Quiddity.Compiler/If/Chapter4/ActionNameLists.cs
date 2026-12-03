// Ported from Inform 7, if module: Chapter 4/Action Name Lists.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_name_list</c>.</summary>
public sealed class ActionNameList
{
    public AnlEntry? Entries;
    public int NegationState;
    public int TestThisInApMatch;
}

/// <summary>Upstream's <c>anl_item</c>.</summary>
public sealed class AnlItem
{
    public ActionName? ActionListed;
    public NamedActionPattern? NapListed;
}

/// <summary>Upstream's <c>anl_parsing_data</c>.</summary>
public sealed class AnlParsingData
{
    public int WordPosition;
    public int AbbreviationLevel;
    public AnlClause? AnlClauses;
}

/// <summary>Upstream's <c>anl_entry</c>.</summary>
public sealed class AnlEntry
{
    public AnlItem Item = new();
    public AnlParsingData ParsingData = new();
    public int MarkedForDeletion;
    public AnlEntry? NextEntry;
}

/// <summary>Upstream's <c>anl_clause</c>.</summary>
public sealed class AnlClause
{
    public int ClauseID;
    public Wording ClauseText;
    public AnlClause? NextClause;
    public SharedVariable? StvToMatch;
    public ParseNode? Evaluation;
}

public sealed partial class IFModule
{
    public const int AnlPositive = 1; // ANL_POSITIVE
    public const int AnlNegatedListwise = 2; // ANL_NEGATED_LISTWISE
    public const int AnlNegatedItemwise = 3; // ANL_NEGATED_ITEMWISE

    public int AnlParsingTense = 0 /* IS_TENSE */; // anl_parsing_tense
    public AnlEntry? CurrentlyExplodingEntry; // currently_exploding_entry
    public int CurrentlyExplodingClause = -1; // currently_exploding_clause
    public int ExplosionsCount; // explosions_count
}

public sealed partial class IFNonterminals
{
    private int ActionListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_list_NTMC");

    private int ExcludedListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("excluded_list_NTMC");

    private int MinimalCommonToTextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("minimal_common_to_text_NTMC");

    private int AnlC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("anl_NTMC");

    private int AnlTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("anl_tail_NTMC");

    private int AnlEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("anl_entry_NTMC");

    private int NamedActionPatternTailedR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("named_action_pattern_tailed_NTMR");

    private int AnlEntryWithActionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("anl_entry_with_action_NTMR");

    private int TextPrecludingDivergenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("text_precluding_divergence_NTMC");

    private int DetonateAtDivergencePointsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("detonate_at_divergence_points_NTMC");

    private int ClauseOpeningR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("clause_opening_NTMR");
}

public static partial class ActionNameLists
{
    public static ActionNameList? NewList(CompilerModule cm, AnlEntry? first, int state) =>
        throw Seam.NotPorted("ActionNameLists__new_list");

    public static int ListwiseNegated(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__listwise_negated");

    public static int ItemwiseNegated(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__itemwise_negated");

    public static int Positive(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__positive");

    public static void SuppressActionTesting(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__suppress_action_testing");

    public static int Testing(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__testing");

    public static AnlEntry? NewEntryAt(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ActionNameLists__new_entry_at");

    public static void MarkForDeletion(CompilerModule cm, AnlEntry? X) =>
        throw Seam.NotPorted("ActionNameLists__mark_for_deletion");

    public static int MarkedForDeletion(CompilerModule cm, AnlEntry? X) =>
        throw Seam.NotPorted("ActionNameLists__marked_for_deletion");

    public static void RemoveEntriesMarkedForDeletion(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__remove_entries_marked_for_deletion");

    public static void JoinTo(CompilerModule cm, AnlEntry? earlier, AnlEntry? later) =>
        throw Seam.NotPorted("ActionNameLists__join_to");

    public static int Precedes(CompilerModule cm, AnlEntry? e1, AnlEntry? e2) =>
        throw Seam.NotPorted("ActionNameLists__precedes");

    public static AnlEntry? JoinEntries(CompilerModule cm, AnlEntry? newList, AnlEntry? mainList) =>
        throw Seam.NotPorted("ActionNameLists__join_entries");

    public static int Length(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__length");

    public static int Nonempty(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__nonempty");

    public static NamedActionPattern? IsSingleNAP(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__is_single_NAP");

    public static AnlItem? NewItem(CompilerModule cm) =>
        throw Seam.NotPorted("ActionNameLists__new_item");

    public static void ClearItemData(CompilerModule cm, AnlEntry? entry, ActionName? an) =>
        throw Seam.NotPorted("ActionNameLists__clear_item_data");

    public static AnlItem? FirstItem(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__first_item");

    public static int CompareSpecificity(CompilerModule cm, ActionNameList? anl1, ActionNameList? anl2) =>
        throw Seam.NotPorted("ActionNameLists__compare_specificity");

    public static int CountActionsCovered(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__count_actions_covered");

    public static NamedActionPattern? Nap(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__nap");

    public static ActionName? Action(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__action");

    public static int CoversAction(CompilerModule cm, ActionNameList? list, ActionName? an) =>
        throw Seam.NotPorted("ActionNameLists__covers_action");

    public static AnlParsingData? NewParsingData(CompilerModule cm, int at) =>
        throw Seam.NotPorted("ActionNameLists__new_parsing_data");

    public static void ClearParsingData(CompilerModule cm, AnlEntry? entry, Wording W) =>
        throw Seam.NotPorted("ActionNameLists__clear_parsing_data");

    public static int NounCount(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__noun_count");

    public static int HasClause(CompilerModule cm, AnlEntry? entry, int C) =>
        throw Seam.NotPorted("ActionNameLists__has_clause");

    public static AnlClause? GetClause(CompilerModule cm, AnlEntry? entry, int C) =>
        throw Seam.NotPorted("ActionNameLists__get_clause");

    public static Wording GetClauseWording(CompilerModule cm, AnlEntry? entry, int C) =>
        throw Seam.NotPorted("ActionNameLists__get_clause_wording");

    public static AnlEntry? SetClauseWording(CompilerModule cm, AnlEntry? entry, int C, Wording W) =>
        throw Seam.NotPorted("ActionNameLists__set_clause_wording");

    public static AnlEntry? SetClauseWordingAndStv(CompilerModule cm, AnlEntry? entry, int C, Wording W, SharedVariable? stv) =>
        throw Seam.NotPorted("ActionNameLists__set_clause_wording_and_stv");

    public static void TruncateClause(CompilerModule cm, AnlEntry? entry, int C, int wn) =>
        throw Seam.NotPorted("ActionNameLists__truncate_clause");

    public static AnlEntry? AddNoun(CompilerModule cm, AnlEntry? entry, Wording W) =>
        throw Seam.NotPorted("ActionNameLists__add_noun");

    public static int WordPosition(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__word_position");

    public static ActionName? SinglePositiveAction(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__single_positive_action");

    public static ActionName? GetTheOneTrueAction(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__get_the_one_true_action");

    public static ActionName? GetBestAction(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__get_best_action");

    public static AnlEntry? DuplicateEntry(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__duplicate_entry");

    public static void Log(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__log");

    public static void LogEntry(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__log_entry");

    public static void LogClause(CompilerModule cm, AnlClause? c) =>
        throw Seam.NotPorted("ActionNameLists__log_clause");

    public static void LogBriefly(CompilerModule cm, ActionNameList? list) =>
        throw Seam.NotPorted("ActionNameLists__log_briefly");

    public static void LogEntryBriefly(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__log_entry_briefly");

    public static void WriteEntryBriefly(CompilerModule cm, TextStream? OUT, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__write_entry_briefly");

    public static ActionNameList? Parse(CompilerModule cm, Wording W, int tense, ref int sense) =>
        throw Seam.NotPorted("ActionNameLists__parse");

    public static AnlEntry? NapEntry(CompilerModule cm, NamedActionPattern? nap, Wording W, Wording TW) =>
        throw Seam.NotPorted("ActionNameLists__nap_entry");

    public static AnlEntry? Ramify(CompilerModule cm, AnlEntry? results) =>
        throw Seam.NotPorted("ActionNameLists__ramify");

    public static void Explode(CompilerModule cm, AnlEntry? entry) =>
        throw Seam.NotPorted("ActionNameLists__explode");

    public static void ExplodeClause(CompilerModule cm, AnlEntry? entry, int tc, int fromWn) =>
        throw Seam.NotPorted("ActionNameLists__explode_clause");

    public static void Detonate(CompilerModule cm, int potentialC, SharedVariable? stv, Wording T, Wording W) =>
        throw Seam.NotPorted("ActionNameLists__detonate");

    public static void TestList(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ActionNameLists__test_list");
}
