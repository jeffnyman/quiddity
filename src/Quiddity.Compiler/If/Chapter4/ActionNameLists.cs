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
    private int ActionListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2:
                {
                    var TW = ActionList.GetRW(1);
                    var entry = ActionNameLists.NewEntryAt(cm, w);
                    ActionNameLists.AddNoun(cm, entry, TW);
                    x = 1; xp = ActionNameLists.NewList(cm, ActionNameLists.Ramify(cm, entry), IFModule.AnlPositive);
                    break;
                }
            case 3:
                {
                    var entry = ActionNameLists.NewEntryAt(cm, w);
                    x = 1; xp = ActionNameLists.NewList(cm, entry, IFModule.AnlPositive);
                    break;
                }
            case 4:
                {
                    var TW = ActionList.GetRW(1);
                    var entry = ActionNameLists.NewEntryAt(cm, w);
                    ActionNameLists.SetClauseWording(cm, entry, IFModule.TailApClause, TW);
                    x = 1; xp = ActionNameLists.NewList(cm, ActionNameLists.Ramify(cm, entry), IFModule.AnlPositive);
                    break;
                }
            case 5:
                x = 1; xp = ActionNameLists.NewList(cm, (AnlEntry?)rp[1], IFModule.AnlPositive);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExcludedListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var entry = (AnlEntry?)rp[1];
                    if (entry is null ||
                        entry.Item.ActionListed is null ||
                        IfActionSemantics.CanHaveNoun(cm, entry.Item.ActionListed) == 0)
                        return 0;
                    ActionNameLists.AddNoun(cm, entry, ExcludedList.GetRW(1));
                    x = 0; xp = ActionNameLists.NewList(cm, ActionNameLists.Ramify(cm, entry), IFModule.AnlNegatedItemwise);
                    break;
                }
            case 1:
                x = 0; xp = ActionNameLists.NewList(cm, (AnlEntry?)rp[1], IFModule.AnlNegatedListwise);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MinimalCommonToTextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: return Preform.FailNonterminal;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AnlC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = ActionNameLists.JoinEntries(cm, (AnlEntry?)rp[1], (AnlEntry?)rp[2]); break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AnlTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AnlEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = ActionNameLists.NapEntry(cm, (NamedActionPattern?)rp[1], w, Wordings.EmptyWording); break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NamedActionPatternTailedR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        for (var i = Wordings.FirstWn(w); i <= Wordings.LastWn(w) - 1; i++)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(NamedActionPattern, Wordings.UpTo(w, i)) != 0)
            {
                xp = ActionNameLists.NapEntry(cm, (NamedActionPattern?)cm.Words.Nonterminals.MostRecentResultP,
                    w, Wordings.From(w, i + 1));
                return 1;
            }
        }
        return 0;
    }

    private int AnlEntryWithActionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        AnlEntry? results = null;
        var trialEntry = ActionNameLists.NewEntryAt(cm, Wordings.EmptyWording)!;
        foreach (var an in cm.Foundation.Memory.LoopOver<ActionName>())
        {
            trialEntry.NextEntry = null;
            ActionNameLists.ClearItemData(cm, trialEntry, an);
            ActionNameLists.ClearParsingData(cm, trialEntry, w);
            if (!MatchActionName(cm, an, w, trialEntry, out var RW, out var abbreviatedToTail)) continue;
            if (Wordings.Nonempty(RW))
            {
                if (IfActionSemantics.CanHaveNoun(cm, an) != 0 && !abbreviatedToTail)
                    ActionNameLists.AddNoun(cm, trialEntry, RW);
                else
                    ActionNameLists.SetClauseWording(cm, trialEntry, IFModule.TailApClause, RW);
            }
            results = ActionNameLists.JoinEntries(cm, trialEntry, results);
            trialEntry = ActionNameLists.NewEntryAt(cm, Wordings.EmptyWording)!;
        }
        results = ActionNameLists.Ramify(cm, results);
        if (results is not null)
        {
            xp = results;
            return 1;
        }
        return 0;
    }

    // Upstream's "Try to match to a particular action": false where upstream jumps to NoMatch.
    private static bool MatchActionName(CompilerModule cm, ActionName an, Wording W, AnlEntry trialEntry,
        out Wording RW, out bool abbreviatedToTail)
    {
        RW = Wordings.EmptyWording;
        abbreviatedToTail = false;
        var lexer = cm.Words.Lexer;
        var xEnded = false;
        var itOptional = ActionNameNames.ItOptional(cm, an);
        var abbreviable = ActionNameNames.Abbreviable(cm, an);
        var XW = ActionNameNames.Tensed(cm, an, cm.If.AnlParsingTense);
        int wM = Wordings.FirstWn(W), xM = Wordings.FirstWn(XW), n = 0;
        while (wM <= Wordings.LastWn(W) && xM <= Wordings.LastWn(XW))
        {
            if (lexer.Word(xM++) != lexer.Word(wM++))
            {
                if (abbreviable != 0 && itOptional != 0 && n >= 1)
                {
                    xEnded = true; abbreviatedToTail = true; xM--; wM--;
                }
                else return false;
                break;
            }
            n++;
            if (xM > Wordings.LastWn(XW)) { xEnded = true; break; }
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.ObjectPronoun, Wordings.OneWord(xM)) != 0)
            {
                if (wM > Wordings.LastWn(W)) xEnded = true;
                else
                {
                    var j = -1;
                    for (var k = itOptional != 0 ? wM : wM + 1; k <= Wordings.LastWn(W); k++)
                        if (lexer.Word(k) == lexer.Word(xM + 1)) { j = k; break; }
                    if (j < 0) return false;
                    if (j - 1 >= wM)
                        ActionNameLists.AddNoun(cm, trialEntry, Wordings.New(wM, j - 1));
                    else
                        ActionNameLists.AddNoun(cm, trialEntry, Wordings.EmptyWording);
                    wM = j; xM++;
                }
            }
            if (xEnded) break;
        }
        if (wM > Wordings.LastWn(W) && !xEnded)
        {
            if (abbreviable != 0) xEnded = true; else return false;
        }
        if (xM <= Wordings.LastWn(XW))
            trialEntry.ParsingData.AbbreviationLevel = Wordings.LastWn(XW) - xM + 1;
        RW = Wordings.From(W, wM);
        return true;
    }

    private int TextPrecludingDivergenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DetonateAtDivergencePointsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var T = DetonateAtDivergencePoints.GetRW(1);
                    ActionNameLists.Detonate(cm, IFModule.InThePresenceOfApClause, null, T, w);
                    return 0;
                }
            case 1:
                {
                    var T = DetonateAtDivergencePoints.GetRW(1);
                    ActionNameLists.Detonate(cm, IFModule.InApClause, null, T, w);
                    return 0;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ClauseOpeningR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (!cm.Words.Word.UnexpectedlyUpperCase(Wordings.FirstWn(w)))
        {
            var chiefAn = cm.If.CurrentlyExplodingEntry!.Item.ActionListed;
            if (chiefAn is not null)
            {
                var stvo = chiefAn.ActionVariables;
                if (stvo is not null)
                {
                    foreach (var stv in stvo.Variables!)
                    {
                        var VW = stv.MatchWordingText;
                        if (cm.Words.Wordings.StartsWith(w, VW))
                        {
                            var T = Wordings.From(w, Wordings.FirstWn(w) + Wordings.Length(VW));
                            var potentialC = APClauses.ClauseIDForActionVariable(cm, stv);
                            ActionNameLists.Detonate(cm, potentialC, stv, T, w);
                        }
                    }
                }
            }
        }
        return 0;
    }
}

public static partial class ActionNameLists
{
    public static ActionNameList? NewList(CompilerModule cm, AnlEntry? first, int state) =>
        new ActionNameList
        {
            Entries = first,
            NegationState = state,
            TestThisInApMatch = 1,
        };

    public static int ListwiseNegated(CompilerModule cm, ActionNameList? list) =>
        list is not null && list.NegationState == IFModule.AnlNegatedListwise ? 1 : 0;

    public static int ItemwiseNegated(CompilerModule cm, ActionNameList? list) =>
        list is not null && list.NegationState == IFModule.AnlNegatedItemwise ? 1 : 0;

    public static int Positive(CompilerModule cm, ActionNameList? list) =>
        list is null || list.NegationState == IFModule.AnlPositive ? 1 : 0;

    public static void SuppressActionTesting(CompilerModule cm, ActionNameList? list) =>
        list!.TestThisInApMatch = 0;

    public static int Testing(CompilerModule cm, ActionNameList? list) =>
        list is null ? 0 : list.TestThisInApMatch;

    public static AnlEntry? NewEntryAt(CompilerModule cm, Wording W)
    {
        var entry = new AnlEntry();
        entry.Item = NewItem(cm)!;
        var at = -1;
        if (Wordings.Nonempty(W)) at = Wordings.FirstWn(W);
        entry.ParsingData = NewParsingData(cm, at)!;
        entry.MarkedForDeletion = 0;
        return entry;
    }

    public static void MarkForDeletion(CompilerModule cm, AnlEntry? X)
    {
        if (X is not null) X.MarkedForDeletion = 1;
        else InternalErrorException.Raise("tried to mark null entry for deletion", "inform7/if-module/Chapter 4/Action Name Lists.w", 96);
    }

    public static int MarkedForDeletion(CompilerModule cm, AnlEntry? X) => X is not null ? X.MarkedForDeletion : 0;

    public static void RemoveEntriesMarkedForDeletion(CompilerModule cm, ActionNameList? list)
    {
        if (list is not null)
        {
            var pos = -2;
            for (AnlEntry? entry = list.Entries, prev = null; entry is not null; entry = entry.NextEntry)
            {
                if (cm.Foundation.DebuggingLog.AspectSwitchedOn(IFModule.ActionPatternParsingDa))
                {
                    LogEntry(cm, entry);
                    cm.Foundation.Log(" (wp %d)", entry.ParsingData.WordPosition);
                }
                var delete = false;
                if (entry.MarkedForDeletion != 0)
                {
                    delete = true;
                    cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, ": marked, so delete\n");
                }
                else if (pos == entry.ParsingData.WordPosition)
                {
                    delete = true;
                    cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, ": fails to advance, so delete\n");
                }
                else
                {
                    cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, ": retain\n");
                }
                if (delete)
                {
                    if (prev is null) list.Entries = entry.NextEntry;
                    else prev.NextEntry = entry.NextEntry;
                }
                else
                {
                    prev = entry;
                    pos = entry.ParsingData.WordPosition;
                }
            }
        }
    }

    public static void JoinTo(CompilerModule cm, AnlEntry? earlier, AnlEntry? later)
    {
        if (later == earlier) InternalErrorException.Raise("loop", "inform7/if-module/Chapter 4/Action Name Lists.w", 141);
        if (Precedes(cm, later, earlier) != 0)
        {
            var err = cm.Foundation.StdErr;
            cm.Foundation.WriteTo(err, "Earlier: "); WriteEntryBriefly(cm, err, earlier); cm.Foundation.WriteTo(err, "\n");
            cm.Foundation.WriteTo(err, "Later:   "); WriteEntryBriefly(cm, err, later); cm.Foundation.WriteTo(err, "\n");
            InternalErrorException.Raise("misordering", "inform7/if-module/Chapter 4/Action Name Lists.w", 145);
        }
        earlier!.NextEntry = later;
    }

    public static int Precedes(CompilerModule cm, AnlEntry? e1, AnlEntry? e2)
    {
        if (e1 is null) return 0;
        if (e2 is null) return 1;
        var c = e1.ParsingData.WordPosition - e2.ParsingData.WordPosition;
        if (c > 0) return 1;
        if (c < 0) return 0;
        c = (e1.Item.NapListed is not null ? e1.Item.NapListed.AllocationId : 10000000) -
            (e2.Item.NapListed is not null ? e2.Item.NapListed.AllocationId : 10000000);
        if (c > 0) return 1;
        if (c < 0) return 0;
        c = e1.ParsingData.AbbreviationLevel - e2.ParsingData.AbbreviationLevel;
        if (c < 0) return 1;
        if (c > 0) return 0;
        c = (e1.Item.ActionListed is not null ? ActionNameNames.NonItLength(cm, e1.Item.ActionListed) : 10000000) -
            (e2.Item.ActionListed is not null ? ActionNameNames.NonItLength(cm, e2.Item.ActionListed) : 10000000);
        if (c > 0) return 1;
        if (c < 0) return 0;
        c = (e1.Item.ActionListed is not null ? e1.Item.ActionListed.AllocationId : 10000000) -
            (e2.Item.ActionListed is not null ? e2.Item.ActionListed.AllocationId : 10000000);
        if (c > 0) return 1;
        if (c < 0) return 0;
        return 0;
    }

    public static AnlEntry? JoinEntries(CompilerModule cm, AnlEntry? newList, AnlEntry? mainList)
    {
        if (newList is null) return mainList;
        if (mainList is null) return newList;
        for (var X = newList; X is not null; X = X.NextEntry)
            for (var Y = mainList; Y is not null; Y = Y.NextEntry)
                if (X == Y) InternalErrorException.Raise("ANLs not disjoint", "inform7/if-module/Chapter 4/Action Name Lists.w", 216);
        var newEntry = newList;
        while (newEntry is not null)
        {
            var nextEntry = newEntry.NextEntry;
            newEntry.NextEntry = null;
            if (Precedes(cm, newEntry, mainList) != 0)
            {
                JoinTo(cm, newEntry, mainList);
                mainList = newEntry;
            }
            else
            {
                for (AnlEntry? prev = null, pos = mainList; pos is not null; prev = pos, pos = pos.NextEntry)
                {
                    if (Precedes(cm, newEntry, pos) != 0)
                    {
                        if (prev is not null) JoinTo(cm, prev, newEntry);
                        JoinTo(cm, newEntry, pos);
                        break;
                    }
                    if (pos.NextEntry is null)
                    {
                        JoinTo(cm, pos, newEntry);
                        break;
                    }
                }
            }
            newEntry = nextEntry;
        }
        return mainList;
    }

    public static int Length(CompilerModule cm, ActionNameList? list)
    {
        var C = 0;
        for (var entry = list?.Entries; entry is not null; entry = entry.NextEntry) C++;
        return C;
    }

    public static int Nonempty(CompilerModule cm, ActionNameList? list) =>
        list is not null && list.Entries is not null ? 1 : 0;

    public static NamedActionPattern? IsSingleNAP(CompilerModule cm, ActionNameList? list)
    {
        if (Length(cm, list) == 1 && list!.NegationState == IFModule.AnlPositive)
        {
            var item = FirstItem(cm, list);
            return item!.NapListed;
        }
        return null;
    }

    public static AnlItem? NewItem(CompilerModule cm) => new AnlItem { ActionListed = null, NapListed = null };

    public static void ClearItemData(CompilerModule cm, AnlEntry? entry, ActionName? an)
    {
        entry!.Item.ActionListed = an;
        entry.Item.NapListed = null;
    }

    public static AnlItem? FirstItem(CompilerModule cm, ActionNameList? list) =>
        list is not null && list.Entries is not null ? list.Entries.Item : null;

    public static int CompareSpecificity(CompilerModule cm, ActionNameList? anl1, ActionNameList? anl2)
    {
        var count1 = CountActionsCovered(cm, anl1);
        var count2 = CountActionsCovered(cm, anl2);
        if (count1 < count2) return 1;
        if (count1 > count2) return -1;
        return 0;
    }

    public static int CountActionsCovered(CompilerModule cm, ActionNameList? list)
    {
        int k = 0, infinity = cm.Foundation.Memory.NumberCreated<ActionName>();
        if (list is null) return infinity;
        if (list.Entries is null) return infinity;
        for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
        {
            if (entry.Item.NapListed is not null) continue;
            if (entry.Item.ActionListed is not null && k < infinity) k++;
            else k = infinity;
        }
        if (Positive(cm, list) == 0) k = infinity - k;
        return k;
    }

    public static NamedActionPattern? Nap(CompilerModule cm, AnlEntry? entry) => entry?.Item.NapListed;

    public static ActionName? Action(CompilerModule cm, AnlEntry? entry) => entry?.Item.ActionListed;

    public static int CoversAction(CompilerModule cm, ActionNameList? list, ActionName? an)
    {
        for (var entry = list?.Entries; entry is not null; entry = entry.NextEntry)
        {
            var item = entry.Item;
            var within = 0;
            if (item.ActionListed == an) within = 1;
            else if (item.NapListed is not null)
                within = NamedActionPatterns.CoversAction(cm, item.NapListed, an);
            if ((within != 0 && Positive(cm, list) != 0) ||
                (within == 0 && Positive(cm, list) == 0))
                return 1;
        }
        return 0;
    }

    // Upstream ignores at, and starts every entry with no word position.
    public static AnlParsingData? NewParsingData(CompilerModule cm, int at) =>
        new AnlParsingData { AnlClauses = null, AbbreviationLevel = 0, WordPosition = -1 };

    public static void ClearParsingData(CompilerModule cm, AnlEntry? entry, Wording W)
    {
        entry!.ParsingData.AnlClauses = null;
        var at = -1;
        if (Wordings.Nonempty(W)) at = Wordings.FirstWn(W);
        entry.ParsingData.WordPosition = at;
        entry.ParsingData.AbbreviationLevel = 0;
    }

    public static int NounCount(CompilerModule cm, AnlEntry? entry)
    {
        var p = 0;
        for (var c = entry?.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            if (c.ClauseID == IFModule.NounApClause || c.ClauseID == IFModule.SecondApClause)
                p++;
        return p;
    }

    public static int HasClause(CompilerModule cm, AnlEntry? entry, int C)
    {
        for (var c = entry?.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            if (c.ClauseID == C) return 1;
        return 0;
    }

    public static AnlClause? GetClause(CompilerModule cm, AnlEntry? entry, int C)
    {
        for (var c = entry?.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            if (c.ClauseID == C) return c;
        return null;
    }

    public static Wording GetClauseWording(CompilerModule cm, AnlEntry? entry, int C)
    {
        for (var c = entry?.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            if (c.ClauseID == C) return c.ClauseText;
        return Wordings.EmptyWording;
    }

    public static AnlEntry? SetClauseWording(CompilerModule cm, AnlEntry? entry, int C, Wording W)
    {
        if (entry is null) InternalErrorException.Raise("no entry", "inform7/if-module/Chapter 4/Action Name Lists.w", 440);
        AnlClause? prev = null;
        for (var c = entry!.ParsingData.AnlClauses; c is not null; c = c.NextClause)
        {
            if (c.ClauseID == C)
            {
                c.ClauseText = W;
                return entry;
            }
            if (c.ClauseID > C) return InsertClause(entry, C, W, null, prev, c);
            prev = c;
        }
        return InsertClause(entry, C, W, null, prev, null);
    }

    public static AnlEntry? SetClauseWordingAndStv(CompilerModule cm, AnlEntry? entry, int C, Wording W, SharedVariable? stv)
    {
        if (entry is null) InternalErrorException.Raise("no entry", "inform7/if-module/Chapter 4/Action Name Lists.w", 468);
        AnlClause? prev = null;
        for (var c = entry!.ParsingData.AnlClauses; c is not null; c = c.NextClause)
        {
            if (c.ClauseID == C)
            {
                c.ClauseText = W;
                c.StvToMatch = stv;
                return entry;
            }
            if (c.ClauseID > C) return InsertClause(entry, C, W, stv, prev, c);
            prev = c;
        }
        return InsertClause(entry, C, W, stv, prev, null);
    }

    // Upstream's "Insert new clause before c".
    private static AnlEntry InsertClause(AnlEntry entry, int C, Wording W, SharedVariable? stv, AnlClause? prev, AnlClause? c)
    {
        var nc = new AnlClause
        {
            ClauseID = C,
            ClauseText = W,
            Evaluation = null,
            StvToMatch = stv,
        };
        if (prev is not null) { nc.NextClause = c; prev.NextClause = nc; }
        else { nc.NextClause = c; entry.ParsingData.AnlClauses = nc; }
        return entry;
    }

    public static void TruncateClause(CompilerModule cm, AnlEntry? entry, int C, int wn)
    {
        AnlClause? prev = null;
        for (var c = entry?.ParsingData.AnlClauses; c is not null; c = c.NextClause)
        {
            if (c.ClauseID == C)
            {
                c.ClauseText = Wordings.UpTo(c.ClauseText, wn - 1);
                if (Wordings.Empty(c.ClauseText))
                {
                    if (prev is not null) prev.NextClause = c.NextClause;
                    else entry!.ParsingData.AnlClauses = c.NextClause;
                }
                return;
            }
            prev = c;
        }
    }

    public static AnlEntry? AddNoun(CompilerModule cm, AnlEntry? entry, Wording W)
    {
        switch (NounCount(cm, entry))
        {
            case 0: SetClauseWording(cm, entry, IFModule.NounApClause, W); break;
            case 1: SetClauseWording(cm, entry, IFModule.SecondApClause, W); break;
            default: InternalErrorException.Raise("too many nouns for ANL entry", "inform7/if-module/Chapter 4/Action Name Lists.w", 521); break;
        }
        return entry;
    }

    public static int WordPosition(CompilerModule cm, AnlEntry? entry) =>
        entry is not null ? entry.ParsingData.WordPosition : -1;

    public static ActionName? SinglePositiveAction(CompilerModule cm, ActionNameList? list)
    {
        if (Length(cm, list) == 1 && Positive(cm, list) != 0)
            return FirstItem(cm, list)!.ActionListed;
        return null;
    }

    public static ActionName? GetTheOneTrueAction(CompilerModule cm, ActionNameList? list)
    {
        var an = SinglePositiveAction(cm, list);
        if (an is null) InternalErrorException.Raise("Singleton ANL points to null AN", "inform7/if-module/Chapter 4/Action Name Lists.w", 553);
        return an;
    }

    public static ActionName? GetBestAction(CompilerModule cm, ActionNameList? list)
    {
        if (Positive(cm, list) == 0) return null;
        var posn = -1;
        ActionName? choice = null;
        for (var entry = list?.Entries; entry is not null; entry = entry.NextEntry)
        {
            if (entry.Item.ActionListed is not null)
            {
                if (entry.ParsingData.WordPosition != posn)
                {
                    if (posn >= 0) return null;
                    posn = entry.ParsingData.WordPosition;
                }
                choice ??= entry.Item.ActionListed;
            }
            else return null;
        }
        return choice;
    }

    public static AnlEntry? DuplicateEntry(CompilerModule cm, AnlEntry? entry)
    {
        var newEntry = NewEntryAt(cm, Wordings.EmptyWording)!;
        newEntry.ParsingData = new AnlParsingData
        {
            WordPosition = entry!.ParsingData.WordPosition,
            AbbreviationLevel = entry.ParsingData.AbbreviationLevel,
            AnlClauses = null,
        };
        for (var c = entry.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            SetClauseWordingAndStv(cm, newEntry, c.ClauseID, c.ClauseText, c.StvToMatch);
        newEntry.Item = new AnlItem { ActionListed = entry.Item.ActionListed, NapListed = entry.Item.NapListed };
        newEntry.NextEntry = null;
        return newEntry;
    }

    public static void Log(CompilerModule cm, ActionNameList? list)
    {
        var f = cm.Foundation;
        if (list is null)
        {
            f.Log("<null-anl>");
        }
        else
        {
            if (ListwiseNegated(cm, list) != 0) { f.Log("L-NOT[\n"); Streams.Indent(f.DebugLog); }
            if (ItemwiseNegated(cm, list) != 0) { f.Log("I-NOT[\n"); Streams.Indent(f.DebugLog); }
            var benchmark = 0;
            for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
            {
                if (entry.ParsingData.WordPosition < benchmark || benchmark == 0)
                    benchmark = entry.ParsingData.WordPosition;
            }
            var c = 1;
            for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
            {
                f.Log("(%d). +%d ", c, entry.ParsingData.WordPosition - benchmark);
                LogEntry(cm, entry);
                f.Log("\n");
                c++;
            }
            if (ItemwiseNegated(cm, list) != 0) { Streams.Outdent(f.DebugLog); f.Log("\n]\n"); }
            if (ListwiseNegated(cm, list) != 0) { Streams.Outdent(f.DebugLog); f.Log("\n]\n"); }
        }
    }

    public static void LogEntry(CompilerModule cm, AnlEntry? entry)
    {
        var f = cm.Foundation;
        if (entry is null)
        {
            f.Log("<null-entry>");
        }
        else
        {
            if (entry.MarkedForDeletion != 0) f.Log(" (to be deleted)");
            LogEntryBriefly(cm, entry);
            for (var c = entry.ParsingData.AnlClauses; c is not null; c = c.NextClause)
                if (Wordings.Nonempty(c.ClauseText))
                {
                    f.Log(" ");
                    LogClause(cm, c);
                }
        }
    }

    public static void LogClause(CompilerModule cm, AnlClause? c)
    {
        var f = cm.Foundation;
        f.Log("[");
        APClauses.WriteClauseID(cm, f.DebugLog, c!.ClauseID, c.StvToMatch);
        f.Log(": %W]", c.ClauseText);
    }

    public static void LogBriefly(CompilerModule cm, ActionNameList? list)
    {
        var f = cm.Foundation;
        if (list is null)
        {
            f.Log("<null-anl>");
        }
        else
        {
            if (ListwiseNegated(cm, list) != 0) f.Log("L-NOT[ ");
            if (ItemwiseNegated(cm, list) != 0) f.Log("I-NOT[ ");
            var c = 0;
            for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
            {
                if (c > 0) f.Log(" / ");
                LogEntryBriefly(cm, entry);
                c++;
            }
            if (ListwiseNegated(cm, list) != 0) f.Log(" ]");
        }
    }

    public static void LogEntryBriefly(CompilerModule cm, AnlEntry? entry) =>
        WriteEntryBriefly(cm, cm.Foundation.DebugLog, entry);

    public static void WriteEntryBriefly(CompilerModule cm, TextStream? OUT, AnlEntry? entry)
    {
        if (entry!.Item.NapListed is not null)
            cm.Foundation.WriteTo(OUT, "%W", Nouns.NominativeSingular(cm.Linguistics, entry.Item.NapListed.AsNoun));
        else if (entry.Item.ActionListed is null)
            cm.Foundation.WriteTo(OUT, "ANY");
        else
            cm.Foundation.WriteTo(OUT, "%W", ActionNameNames.Tensed(cm, entry.Item.ActionListed, Lcon.IsTense));
    }

    public static ActionNameList? Parse(CompilerModule cm, Wording W, int tense, ref int sense)
    {
        if (cm.Words.Wordings.MismatchedBrackets(W)) return null;
        var t = cm.If.AnlParsingTense;
        cm.If.AnlParsingTense = tense;
        var r = cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionList, W);
        cm.If.AnlParsingTense = t;
        if (r != 0)
        {
            sense = cm.Words.Nonterminals.MostRecentResult;
            return (ActionNameList?)cm.Words.Nonterminals.MostRecentResultP;
        }
        return null;
    }

    public static AnlEntry? NapEntry(CompilerModule cm, NamedActionPattern? nap, Wording W, Wording TW)
    {
        var entry = NewEntryAt(cm, W)!;
        entry.Item.NapListed = nap;
        if (Wordings.Nonempty(TW))
            SetClauseWording(cm, entry, IFModule.TailApClause, TW);
        return Ramify(cm, entry);
    }

    public static AnlEntry? Ramify(CompilerModule cm, AnlEntry? results)
    {
        for (var entry = results; entry is not null;)
        {
            var next = entry.NextEntry;
            Explode(cm, entry);
            entry = next;
        }
        for (AnlEntry? prev = null, entry = results; entry is not null; entry = entry.NextEntry)
            if (Wordings.Nonempty(GetClauseWording(cm, entry, IFModule.TailApClause)))
            {
                if (prev is not null) prev.NextEntry = entry.NextEntry;
                else results = entry.NextEntry;
            }
            else
            {
                prev = entry;
            }
        return results;
    }

    public static void Explode(CompilerModule cm, AnlEntry? entry)
    {
        int tc;
        if (HasClause(cm, entry, IFModule.TailApClause) != 0) tc = IFModule.TailApClause;
        else if (HasClause(cm, entry, IFModule.SecondApClause) != 0) tc = IFModule.SecondApClause;
        else if (HasClause(cm, entry, IFModule.NounApClause) != 0) tc = IFModule.NounApClause;
        else return;
        var TW = GetClauseWording(cm, entry, tc);
        ExplodeClause(cm, entry, tc, Wordings.FirstWn(TW));
    }

    public static void ExplodeClause(CompilerModule cm, AnlEntry? entry, int tc, int fromWn)
    {
        var m = cm.If;
        var saved = m.CurrentlyExplodingEntry;
        var savedC = m.CurrentlyExplodingClause;
        m.CurrentlyExplodingEntry = entry;
        m.CurrentlyExplodingClause = tc;
        var TW = GetClauseWording(cm, entry, tc);
        m.ExplosionsCount++;
        var start = m.ExplosionsCount;
        Streams.Indent(cm.Foundation.DebugLog);
        for (var w = fromWn; w < Wordings.LastWn(TW) && start == m.ExplosionsCount; w++)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.TextPrecludingDivergence, Wordings.OneWord(w)) != 0)
            {
                w++;
                continue;
            }
            cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.DetonateAtDivergencePoints, Wordings.From(TW, w));
        }
        Streams.Outdent(cm.Foundation.DebugLog);
        m.CurrentlyExplodingEntry = saved;
        m.CurrentlyExplodingClause = savedC;
    }

    public static void Detonate(CompilerModule cm, int potentialC, SharedVariable? stv, Wording T, Wording W)
    {
        var m = cm.If;
        if (HasClause(cm, m.CurrentlyExplodingEntry, potentialC) == 0)
        {
            var extra = DuplicateEntry(cm, m.CurrentlyExplodingEntry)!;
            AnlEntry Y = extra, X = m.CurrentlyExplodingEntry!;
            SetClauseWording(cm, X, potentialC, T);
            var extraClause = GetClause(cm, X, potentialC)!;
            extraClause.StvToMatch = stv;
            TruncateClause(cm, X, m.CurrentlyExplodingClause, Wordings.FirstWn(W));
            var n = m.CurrentlyExplodingEntry!.NextEntry;
            m.CurrentlyExplodingEntry.NextEntry = extra;
            extra.NextEntry = n;
            ExplodeClause(cm, Y, m.CurrentlyExplodingClause, Wordings.FirstWn(W) + 1);
            ExplodeClause(cm, X, potentialC, Wordings.FirstWn(T) + 1);
        }
    }

    public static void TestList(CompilerModule cm, Wording W)
    {
        cm.Foundation.Log("Action name list for: %W\n", W);
        var sense = 0;
        var anl = Parse(cm, W, Lcon.IsTense, ref sense);
        cm.Foundation.Log("$L\n", anl);
    }
}
