// Ported from Inform 7, values module: Chapter 3/Literal Lists.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>literal_list</c>.</summary>
public sealed class LiteralList : Allocated
{
    public Wording UnbracedText;
    public ParseNode? ListText;
    public int ListedWithinCode;
    public Kind? EntryKind;
    public int KindsKnownToBeInconsistent;
    public int ExplicitlyCast;
    public LlistEntry? FirstLlistEntry;
    public PackageRequest? LlPackage;
    public InterName? LlIname;
}

/// <summary>Upstream's <c>llist_entry</c>.</summary>
public sealed class LlistEntry : Allocated
{
    public ParseNode? LlistEntryValue;
    public LlistEntry? NextLlistEntry;
}

public sealed partial class ValuesNonterminals
{
    private int SLiteralListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_literal_list_NTMC");

    private int ListContsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("list_conts_NTMC");

    private int ListEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("list_entry_NTMC");
}

public static partial class Lists
{
    public static ParseNode? At(CompilerModule cm, LiteralList? L, Wording W) =>
        throw Seam.NotPorted("Lists__at");

    public static LiteralList? EmptyLiteral(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Lists__empty_literal");

    public static LiteralList? FindLiteral(CompilerModule cm, int incipit) =>
        throw Seam.NotPorted("Lists__find_literal");

    public static LiteralList? Add(CompilerModule cm, ParseNode? spec, LiteralList? ll, Wording W, int bad) =>
        throw Seam.NotPorted("Lists__add");

    public static Kind? KindOfLl(CompilerModule cm, LiteralList? ll, int issueProblems) =>
        throw Seam.NotPorted("Lists__kind_of_ll");

    public static Kind? KindOfListAt(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Lists__kind_of_list_at");

    public static void CheckOne(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Lists__check_one");

    public static void SetKindOfListAt(CompilerModule cm, Wording W, Kind? K) =>
        throw Seam.NotPorted("Lists__set_kind_of_list_at");

    public static int LengthOfLl(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Lists__length_of_ll");
}
