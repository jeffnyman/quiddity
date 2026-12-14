// Ported from Inform 7, assertions module: Chapter 6/Rule Bookings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>booking_commentary</c>.</summary>
public sealed class BookingCommentary
{
    public int NextRuleSpecificity;
    public TextStream? TooltipText;
    public TextStream? LawApplied;
}

/// <summary>Upstream's <c>booking</c>.</summary>
public sealed class Booking : Allocated
{
    public Rule? RuleBeingBooked;
    public int Placement;
    public int PlaceAutomatically;
    public BookingCommentary Commentary = new();
    public Booking? NextBooking;
}

public sealed partial class AssertionsModule
{
    public const int MiddlePlacement = 0; // MIDDLE_PLACEMENT
    public const int VeryFirstPlacement = 1; // VERY_FIRST_PLACEMENT
    public const int FirstPlacement = 2; // FIRST_PLACEMENT
    public const int LastPlacement = 3; // LAST_PLACEMENT
    public const int VeryLastPlacement = 4; // VERY_LAST_PLACEMENT
    public const int NoDefinedPlacementValues = 5; // NO_DEFINED_PLACEMENT_VALUES
}

public static partial class RuleBookings
{
    public static void Log(CompilerModule cm, Booking? br)
    {
        var f = cm.Foundation;
        if (br is null) { f.Log("BR:<null-booked-rule>"); return; }
        f.Log("BR%d", br.AllocationId);
        switch (br.Placement)
        {
            case AssertionsModule.MiddlePlacement: f.Log("m"); break;
            case AssertionsModule.VeryFirstPlacement: f.Log("vf"); break;
            case AssertionsModule.FirstPlacement: f.Log("f"); break;
            case AssertionsModule.LastPlacement: f.Log("l"); break;
            case AssertionsModule.VeryLastPlacement: f.Log("vl"); break;
            default: f.Log("?"); break;
        }
        Rules.Log(cm, br.RuleBeingBooked);
    }

    public static Booking? New(CompilerModule cm, Rule? R)
    {
        var br = cm.Foundation.Memory.Create<Booking>();
        br.NextBooking = null;
        br.RuleBeingBooked = R;
        br.Placement = AssertionsModule.MiddlePlacement;
        br.PlaceAutomatically = 0;
        br.Commentary = NewCommentary(cm)!;
        return br;
    }

    public static Rule? GetRule(CompilerModule cm, Booking? br)
    {
        if (br is null) return null;
        return br.RuleBeingBooked;
    }

    public static void RequestAutomaticPlacement(CompilerModule cm, Booking? br) => br!.PlaceAutomatically = 1;

    public static void MakeAutomaticPlacements(CompilerModule cm)
    {
        foreach (var br in cm.Foundation.Memory.LoopOver<Booking>())
            if (br.PlaceAutomatically != 0)
            {
                var id = Rules.GetImperativeDefinition(cm, br.RuleBeingBooked);
                if (id is not null)
                {
                    cm.Syntax.CurrentSentence = id.At;
                    var idb = id.BodyOfDefn!;
                    var originalOwner = RuleFamily.GetRulebook(cm, idb.HeadOfDefn);
                    var placement = RuleFamily.GetRulebookPlacement(cm, idb.HeadOfDefn);
                    var owner = originalOwner;
                    PluginCalls.PlaceRule(cm, br.RuleBeingBooked, originalOwner, ref owner);
                    if (owner != originalOwner)
                    {
                        RuleFamily.SetRulebook(cm, idb.HeadOfDefn, owner);
                        cm.Foundation.LogIf(KnowledgeModule.RuleAttachmentsDa, "Rerouting $b: $K --> $K\n",
                            br, originalOwner, owner);
                    }
                    Rulebooks.AttachRule(cm, owner, br, placement, 0, null);
                    Rules.SetKindFrom(cm, br.RuleBeingBooked, owner);
                }
                else
                {
                    InternalErrorException.Raise("Inter-defined rules cannot be automatically placed", "inform7/assertions-module/Chapter 6/Rule Bookings.w", 113);
                }
            }
    }

    public static int Cmp(CompilerModule cm, Booking? br1, Booking? br2, int logThis)
    {
        if ((br1 is null) || (br2 is null)) InternalErrorException.Raise("compared null specificity", "inform7/assertions-module/Chapter 6/Rule Bookings.w", 125);
        if (logThis != 0) cm.Foundation.Log("Comparing specificity of rules:\n(1) $b\n(2) $b\n", br1, br2);
        return Rules.Cmp(cm, br1!.RuleBeingBooked, br2!.RuleBeingBooked, logThis);
    }

    public static BookingCommentary? NewCommentary(CompilerModule cm) => new()
    {
        NextRuleSpecificity = 0,
        TooltipText = null,
        LawApplied = null,
    };

    public static void Comment(CompilerModule cm, TextStream? OUT, Booking? br)
    {
        var law = br!.Commentary.LawApplied;
        switch (br.Commentary.NextRuleSpecificity)
        {
            case -1: cm.Foundation.WriteTo(OUT, "  <<< %S <<<", law); break;
            case 0: cm.Foundation.WriteTo(OUT, "  === equally specific with ==="); break;
            case 1: cm.Foundation.WriteTo(OUT, "  >>> %S >>>", law); break;
        }
    }

    private static void Invariant(CompilerModule cm, BookingList? L, string message)
    {
        BookingLists.Log(cm, L);
        InternalErrorException.Raise(message);
    }

    public static void ListJudgeOrdering(CompilerModule cm, BookingList? L)
    {
        foreach (var br in BookingLists.Bookings(L))
            if (br.NextBooking is not null)
            {
                var c = br.Commentary;
                if (br.Placement != br.NextBooking.Placement)
                {
                    c.NextRuleSpecificity = 1;
                    switch (br.Placement)
                    {
                        case AssertionsModule.VeryFirstPlacement:
                            c.TooltipText =
                                Str.Literal("the rule above was listed as 'very first' so it precedes everything");
                            break;
                        case AssertionsModule.FirstPlacement:
                            switch (br.NextBooking.Placement)
                            {
                                case AssertionsModule.MiddlePlacement:
                                    c.TooltipText =
                                        Str.Literal("the rule above was listed as 'first' so precedes this one, which wasn't");
                                    break;
                                case AssertionsModule.LastPlacement:
                                    c.TooltipText =
                                        Str.Literal("the rule above was listed as 'first' so precedes this one, listed as 'last'");
                                    break;
                                case AssertionsModule.VeryLastPlacement:
                                    c.TooltipText =
                                        Str.Literal("the rule below was listed as 'very last' so it comes after everything");
                                    break;
                                default:
                                    Invariant(cm, L, "booking list invariant broken");
                                    break;
                            }
                            break;
                        case AssertionsModule.MiddlePlacement:
                            switch (br.NextBooking.Placement)
                            {
                                case AssertionsModule.LastPlacement:
                                    c.TooltipText =
                                        Str.Literal("the rule below was listed as 'last' so comes after this one, which wasn't");
                                    break;
                                case AssertionsModule.VeryLastPlacement:
                                    c.TooltipText =
                                        Str.Literal("the rule below was listed as 'very last' so it comes after everything");
                                    break;
                                default:
                                    Invariant(cm, L, "booking list invariant broken");
                                    break;
                            }
                            break;
                        case AssertionsModule.LastPlacement:
                            switch (br.NextBooking.Placement)
                            {
                                case AssertionsModule.VeryLastPlacement:
                                    c.TooltipText =
                                        Str.Literal("the rule below was listed as 'very last' so it comes after everything");
                                    break;
                                default:
                                    Invariant(cm, L, "booking list invariant broken");
                                    break;
                            }
                            break;
                        default:
                            Invariant(cm, L, "booking list invariant broken");
                            break;
                    }
                }
                else
                {
                    c.NextRuleSpecificity = 0;
                    switch (br.Placement)
                    {
                        case AssertionsModule.VeryFirstPlacement:
                            Invariant(cm, L, "multiple very first rules for the same rulebook");
                            break;
                        case AssertionsModule.FirstPlacement:
                            c.TooltipText =
                                Str.Literal("these rules were both listed as 'first', so they appear in reverse order of listing");
                            break;
                        case AssertionsModule.MiddlePlacement:
                            c.NextRuleSpecificity = Cmp(cm, br, br.NextBooking, 0);
                            if (c.NextRuleSpecificity == 0)
                                c.TooltipText = Str.Literal("these rules are equally ranked");
                            else
                            {
                                c.TooltipText = Str.Literal(
                                    "the arrow points from a more specific rule to a more general, as decided by Law");
                                c.LawApplied = Specifications.LawApplied(cm);
                            }
                            break;
                        case AssertionsModule.LastPlacement:
                            c.TooltipText =
                                Str.Literal("these rules were both listed as 'last', so they appear in order of listing");
                            break;
                        case AssertionsModule.VeryLastPlacement:
                            Invariant(cm, L, "multiple very last rules for the same rulebook");
                            break;
                    }
                }
            }
            else
            {
                br.Commentary.NextRuleSpecificity = 0;
                br.Commentary.TooltipText = null;
            }
    }
}
