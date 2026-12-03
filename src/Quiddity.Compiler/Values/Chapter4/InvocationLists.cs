// Ported from Inform 7, values module: Chapter 4/Invocation Lists.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>invocation_sort_block</c>.</summary>
public sealed class InvocationSortBlock
{
    public ParseNode? InvData;
    public int UnsortedPosition;
}

public sealed partial class ValuesModule
{
    public const int MaxInvocationsPerPhrase = 4096; // MAX_INVOCATIONS_PER_PHRASE

    public InvocationSortBlock? PigeonHoles; // pigeon_holes
    public int NumberOfPigeonHoles; // number_of_pigeon_holes
}

public static partial class InvocationLists
{
    public static ParseNode? New(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("InvocationLists__new");

    public static ParseNode? NewSingleton(CompilerModule cm, Wording W, ParseNode? inv) =>
        throw Seam.NotPorted("InvocationLists__new_singleton");

    public static ParseNode? MakeIntoListNode(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("InvocationLists__make_into_list_node");

    public static ParseNode? AddAlternative(CompilerModule cm, ParseNode? firstInv, ParseNode? inv) =>
        throw Seam.NotPorted("InvocationLists__add_alternative");

    public static ParseNode? FirstReading(CompilerModule cm, ParseNode? firstInv) =>
        throw Seam.NotPorted("InvocationLists__first_reading");

    public static int Length(CompilerModule cm, ParseNode? firstInv) =>
        throw Seam.NotPorted("InvocationLists__length");

    public static void Log(CompilerModule cm, ParseNode? firstInv) =>
        throw Seam.NotPorted("InvocationLists__log");

    public static void LogInDetail(CompilerModule cm, ParseNode? firstInv) =>
        throw Seam.NotPorted("InvocationLists__log_in_detail");

    public static ParseNode? Sort(CompilerModule cm, ParseNode? firstInv) =>
        throw Seam.NotPorted("InvocationLists__sort");

    public static int SortCmp(CompilerModule cm, object? i1, object? i2) =>
        throw Seam.NotPorted("InvocationLists__sort_cmp");
}
