// Ported from Inform 7, assertions module: Chapter 5/Runtime Context Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>id_runtime_context_data</c>.</summary>
public sealed class IdRuntimeContextData
{
    public Wording ActivityContext;
    public ActivityList? Avl;
    public ActionPattern? Ap;
    public object?[] FeatureRcd = new object?[32];
}

/// <summary>Upstream's <c>activity_list</c>.</summary>
public sealed class ActivityList
{
    public Activity? Activity;
    public ParseNode? ActingOn;
    public ParseNode? OnlyWhen;
    public int ACLParity;
    public ActivityList? Next;
}

public sealed partial class AssertionsModule
{
    public int ParsingAlConditions = 1; // parsing_al_conditions
}

public sealed partial class AssertionsNonterminals
{
    private int RunTimeContextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("run_time_context_NTMC");

    private int ActivityListUnnegatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_list_unnegated_NTMC");

    private int ActivityTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_tail_NTMC");

    private int ActivityListEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_list_entry_NTMC");

    private int ActivityOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_operand_NTMC");

    private int IfParsingAlConditionsR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_parsing_al_conditions_NTMR");
}

public static partial class RuntimeContextData
{
    public static IdRuntimeContextData? New(CompilerModule cm) =>
        throw Seam.NotPorted("RuntimeContextData__new");

    public static IdRuntimeContextData? Of(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuntimeContextData__of");

    public static int CompareSpecificity(CompilerModule cm, IdRuntimeContextData? rcd1, IdRuntimeContextData? rcd2) =>
        throw Seam.NotPorted("RuntimeContextData__compare_specificity");

    public static int ActivityListCount(CompilerModule cm, ActivityList? avl) =>
        throw Seam.NotPorted("RuntimeContextData__activity_list_count");

    public static void EnsureAvl(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RuntimeContextData__ensure_avl");

    public static ActivityList? ParseAvl(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("RuntimeContextData__parse_avl");
}
