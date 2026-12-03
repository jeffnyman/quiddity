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
    public static void Log(CompilerModule cm, Booking? br) =>
        throw Seam.NotPorted("RuleBookings__log");

    public static Booking? New(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RuleBookings__new");

    public static Rule? GetRule(CompilerModule cm, Booking? br) =>
        throw Seam.NotPorted("RuleBookings__get_rule");

    public static void RequestAutomaticPlacement(CompilerModule cm, Booking? br) =>
        throw Seam.NotPorted("RuleBookings__request_automatic_placement");

    public static void MakeAutomaticPlacements(CompilerModule cm) =>
        throw Seam.NotPorted("RuleBookings__make_automatic_placements");

    public static int Cmp(CompilerModule cm, Booking? br1, Booking? br2, int logThis) =>
        throw Seam.NotPorted("RuleBookings__cmp");

    public static BookingCommentary? NewCommentary(CompilerModule cm) =>
        throw Seam.NotPorted("RuleBookings__new_commentary");

    public static void Comment(CompilerModule cm, TextStream? OUT, Booking? br) =>
        throw Seam.NotPorted("RuleBookings__comment");

    public static void ListJudgeOrdering(CompilerModule cm, BookingList? L) =>
        throw Seam.NotPorted("RuleBookings__list_judge_ordering");
}
