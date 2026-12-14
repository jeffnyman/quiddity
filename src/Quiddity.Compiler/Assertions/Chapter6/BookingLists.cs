// Ported from Inform 7, assertions module: Chapter 6/Booking Lists.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>booking_list</c>.</summary>
public sealed class BookingList : Allocated
{
    public Booking? ListHead;
}

public sealed partial class AssertionsModule
{
    public const int BeforeSide = -1; // BEFORE_SIDE
    public const int InSide = 0; // IN_SIDE
    public const int AfterSide = 1; // AFTER_SIDE
    public const int InsteadSide = 2; // INSTEAD_SIDE
}

public static partial class BookingLists
{
    private const string SourceFile = "inform7/assertions-module/Chapter 6/Booking Lists.w";

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    /// <summary>The bookings in a list, after its dummy head (upstream's <c>LOOP_OVER_BOOKINGS</c>).</summary>
    public static IEnumerable<Booking> Bookings(BookingList? L)
    {
        for (var br = (L is not null) ? L.ListHead!.NextBooking : null; br is not null; br = br.NextBooking)
            yield return br;
    }

    public static void Log(CompilerModule cm, BookingList? L)
    {
        var f = cm.Foundation;
        if (L is null) { f.Log("<null-booked-rule-list>\n"); return; }
        var t = Length(cm, L);
        if (t == 0) { f.Log("<empty-booked-rule-list>\n"); return; }
        var s = 1;
        foreach (var br in Bookings(L))
            f.Log("  %d/%d. $b\n", s++, t, br);
    }

    public static BookingList? New(CompilerModule cm)
    {
        var L = cm.Foundation.Memory.Create<BookingList>();
        L.ListHead = RuleBookings.New(cm, null);
        return L;
    }

    public static void Add(CompilerModule cm, BookingList? L, Booking? newBr, int placing, int side, Rule? refRule)
    {
        var f = cm.Foundation;
        {
            if ((side != AssertionsModule.InSide) && (refRule is null))
                InternalErrorException.Raise("tried to add before or after or instead of non-rule", "inform7/assertions-module/Chapter 6/Booking Lists.w", 103);
            if ((side == AssertionsModule.InSide) && (refRule is not null))
                InternalErrorException.Raise("tried to add in middle but with ref rule", "inform7/assertions-module/Chapter 6/Booking Lists.w", 105);
            if ((side != AssertionsModule.InSide) && (placing != AssertionsModule.MiddlePlacement))
                InternalErrorException.Raise("tried to add before or after but with non-middle placement", "inform7/assertions-module/Chapter 6/Booking Lists.w", 107);
            if (L is null)
                InternalErrorException.Raise("tried to add rule to null list", "inform7/assertions-module/Chapter 6/Booking Lists.w", 109);
            switch (placing)
            {
                case AssertionsModule.MiddlePlacement: break;
                case AssertionsModule.VeryFirstPlacement: f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Placed very first\n"); break;
                case AssertionsModule.FirstPlacement: f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Placed first\n"); break;
                case AssertionsModule.LastPlacement: f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Placed last\n"); break;
                case AssertionsModule.VeryLastPlacement: f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Placed very last\n"); break;
                default: InternalErrorException.Raise("invalid placing of rule", "inform7/assertions-module/Chapter 6/Booking Lists.w", 116); break;
            }
        }
        {
            for (Booking? pos = L!.ListHead!.NextBooking, prev = L.ListHead; pos is not null;
                prev = pos, pos = pos.NextBooking)
                if (Rules.Eq(cm, RuleBookings.GetRule(cm, pos), RuleBookings.GetRule(cm, newBr)) != 0)
                {
                    if ((side == AssertionsModule.InSide) && (placing == AssertionsModule.MiddlePlacement)) return;
                    prev!.NextBooking = pos.NextBooking;
                    pos.NextBooking = null;
                    f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Removing previous entry from rulebook\n");
                    break;
                }
        }
        if (side == AssertionsModule.InsteadSide)
        {
            for (Booking? pos = L.ListHead.NextBooking, prev = L.ListHead; pos is not null;
                prev = pos, pos = pos.NextBooking)
                if (Rules.Eq(cm, RuleBookings.GetRule(cm, pos), refRule) != 0)
                {
                    if ((pos.Placement == AssertionsModule.VeryFirstPlacement) ||
                        (pos.Placement == AssertionsModule.VeryLastPlacement))
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_InsteadOfVeryFirst", 149),
                            "'very first' or 'very last' rules cannot be replaced with 'instead'",
                            "since this allows the creator of the rulebook to be certain " +
                            "that they will always be in place.");
                    }
                    else
                    {
                        newBr!.Placement = pos.Placement;
                        newBr.NextBooking = pos.NextBooking;
                        prev!.NextBooking = newBr;
                    }
                }
            return;
        }
        if (placing == AssertionsModule.VeryFirstPlacement)
        {
            var previouslyFirst = L.ListHead.NextBooking;
            if ((previouslyFirst is not null) && (previouslyFirst.Placement == AssertionsModule.VeryFirstPlacement))
                OnlyOneVeryFirst(cm);
            L.ListHead.NextBooking = newBr;
            newBr!.NextBooking = previouslyFirst;
            newBr.Placement = placing;
            return;
        }
        if (placing == AssertionsModule.FirstPlacement)
        {
            var previouslyFirst = L.ListHead.NextBooking;
            if ((previouslyFirst is not null) && (previouslyFirst.Placement == AssertionsModule.VeryFirstPlacement))
            {
                newBr!.NextBooking = previouslyFirst.NextBooking;
                previouslyFirst.NextBooking = newBr;
                newBr.Placement = placing;
            }
            else
            {
                L.ListHead.NextBooking = newBr;
                newBr!.NextBooking = previouslyFirst;
                newBr.Placement = placing;
            }
            return;
        }
        if (placing == AssertionsModule.LastPlacement)
        {
            var prev = L.ListHead;
            while ((prev.NextBooking is not null) && (prev.NextBooking.Placement != AssertionsModule.VeryLastPlacement))
                prev = prev.NextBooking;
            newBr!.NextBooking = prev.NextBooking;
            prev.NextBooking = newBr;
            newBr.Placement = placing;
            return;
        }
        if (placing == AssertionsModule.VeryLastPlacement)
        {
            var prev = L.ListHead;
            while (prev.NextBooking is not null) prev = prev.NextBooking;
            if (prev.Placement == AssertionsModule.VeryLastPlacement)
                OnlyOneVeryFirst(cm);
            prev.NextBooking = newBr;
            newBr!.NextBooking = null;
            newBr.Placement = placing;
            return;
        }
        {
            var startRule = L.ListHead;
            Booking? endRule = null;
            switch (side)
            {
                case AssertionsModule.BeforeSide:
                    foreach (var pos in Bookings(L))
                        if (Rules.Eq(cm, RuleBookings.GetRule(cm, pos), refRule) != 0)
                            endRule = pos;
                    if (endRule is null) InternalErrorException.Raise("can't find end rule", "inform7/assertions-module/Chapter 6/Booking Lists.w", 244);
                    break;
                case AssertionsModule.AfterSide:
                    foreach (var pos in Bookings(L))
                        if (Rules.Eq(cm, RuleBookings.GetRule(cm, pos), refRule) != 0)
                            startRule = pos;
                    if (startRule == L.ListHead) InternalErrorException.Raise("can't find start rule", "inform7/assertions-module/Chapter 6/Booking Lists.w", 250);
                    break;
            }
            {
                int i = 0, t = 2;
                if (endRule is null) t = 1;
                for (var pos = L.ListHead; pos is not null; pos = pos.NextBooking)
                {
                    if ((pos == startRule) && (i == 0)) i = 1;
                    if ((pos == endRule) && (i == 1)) i = 2;
                }
                if (i != t) InternalErrorException.Raise("valid rule interval isn't", "inform7/assertions-module/Chapter 6/Booking Lists.w", 262);
            }
            var insertAfter = startRule;
            {
                var log = f.DebuggingLog.AspectSwitchedOn(ValuesModule.SpecificitiesDa) ? 1 : 0;

                while ((insertAfter.NextBooking != endRule)
                    && ((insertAfter.NextBooking!.Placement == AssertionsModule.VeryFirstPlacement) ||
                        (insertAfter.NextBooking.Placement == AssertionsModule.FirstPlacement)))
                    insertAfter = insertAfter.NextBooking;

                while ((insertAfter.NextBooking != endRule)
                    && (insertAfter.NextBooking!.Placement != AssertionsModule.LastPlacement)
                    && (insertAfter.NextBooking.Placement != AssertionsModule.VeryLastPlacement)
                    && (RuleBookings.Cmp(cm, insertAfter.NextBooking, newBr, log) >= 0))
                    insertAfter = insertAfter.NextBooking;
            }
            var subseq = insertAfter.NextBooking;
            insertAfter.NextBooking = newBr;
            newBr!.NextBooking = subseq;
            {
                newBr.Placement = AssertionsModule.MiddlePlacement;
                if ((insertAfter != L.ListHead) &&
                    (insertAfter.Placement == AssertionsModule.LastPlacement))
                    newBr.Placement = AssertionsModule.LastPlacement;

                if ((subseq is not null) &&
                    (subseq.Placement == AssertionsModule.FirstPlacement))
                    newBr.Placement = AssertionsModule.FirstPlacement;
            }
        }
    }

    private static void OnlyOneVeryFirst(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_OnlyOneVeryFirst", 174),
            "only one 'very first' or 'very last' rule can exist in a rulebook",
            "unlike the situation with mere 'first' or 'last' rules.");

    public static void Remove(CompilerModule cm, BookingList? L, Rule? R)
    {
        for (Booking? br = L!.ListHead!.NextBooking, pr = L.ListHead; br is not null;
            pr = br, br = br.NextBooking)
            if (Rules.Eq(cm, RuleBookings.GetRule(cm, br), R) != 0)
            {
                if ((br.Placement == AssertionsModule.VeryFirstPlacement) ||
                    (br.Placement == AssertionsModule.VeryLastPlacement))
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RemovedVeryFirst", 310),
                        "'very first' or 'very last' rules cannot be removed by 'not listed in'",
                        "since this allows the creator of the rulebook to be certain " +
                        "that they will always be in place.");
                }
                pr!.NextBooking = br.NextBooking;
                return;
            }
    }

    public static int Length(CompilerModule cm, BookingList? L)
    {
        var n = 0;
        foreach (var br in Bookings(L)) n++;
        return n;
    }

    public static Booking? First(CompilerModule cm, BookingList? L)
    {
        foreach (var br in Bookings(L)) return br;
        return null;
    }

    public static int IsEmptyOfI7Rules(CompilerModule cm, BookingList? L)
    {
        foreach (var br in Bookings(L))
            if (Rules.GetImperativeDefinition(cm, RuleBookings.GetRule(cm, br)) is not null)
                return 0;
        return 1;
    }

    public static int Contains(CompilerModule cm, BookingList? L, Rule? toFind)
    {
        foreach (var br in Bookings(L))
            if (Rules.Eq(cm, RuleBookings.GetRule(cm, br), toFind) != 0)
                return 1;
        return 0;
    }

    public static int ContainsPh(CompilerModule cm, BookingList? L, IdBody? idbToFind)
    {
        foreach (var br in Bookings(L))
        {
            var id = Rules.GetImperativeDefinition(cm, RuleBookings.GetRule(cm, br));
            if ((id is not null) && (id.BodyOfDefn == idbToFind))
                return 1;
        }
        return 0;
    }
}
