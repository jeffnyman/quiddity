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
    public static void Log(CompilerModule cm, BookingList? L) =>
        throw Seam.NotPorted("BookingLists__log");

    public static BookingList? New(CompilerModule cm) =>
        throw Seam.NotPorted("BookingLists__new");

    public static void Add(CompilerModule cm, BookingList? L, Booking? newBr, int placing, int side, Rule? refRule) =>
        throw Seam.NotPorted("BookingLists__add");

    public static void Remove(CompilerModule cm, BookingList? L, Rule? R) =>
        throw Seam.NotPorted("BookingLists__remove");

    public static int Length(CompilerModule cm, BookingList? L) =>
        throw Seam.NotPorted("BookingLists__length");

    public static Booking? First(CompilerModule cm, BookingList? L) =>
        throw Seam.NotPorted("BookingLists__first");

    public static int IsEmptyOfI7Rules(CompilerModule cm, BookingList? L) =>
        throw Seam.NotPorted("BookingLists__is_empty_of_i7_rules");

    public static int Contains(CompilerModule cm, BookingList? L, Rule? toFind) =>
        throw Seam.NotPorted("BookingLists__contains");

    public static int ContainsPh(CompilerModule cm, BookingList? L, IdBody? idbToFind) =>
        throw Seam.NotPorted("BookingLists__contains_ph");
}
