// Ported from Inform 7, runtime module: Chapter 5/Chronology.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>past_tense_condition_record</c>.</summary>
public sealed class PastTenseConditionRecord : Allocated
{
    public ParseNode? Condition;
    public ActionPattern? ApToTest;
    public ParseNode? WherePtcTested;
    public PackageRequest? PtcPackage;
    public InterName? PtcIname;
}

/// <summary>Upstream's <c>action_history_condition_record</c>.</summary>
public sealed class ActionHistoryConditionRecord : Allocated
{
    public ActionPattern HistoricAction = new();
    public ParseNode? WhereAhcrTested;
    public PackageRequest? AhcrPackage;
    public InterName? AhcrIname;
}

public sealed partial class RuntimeModule
{
    public int PmPastTableEntriesOnceOnly = 1; // PM_PastTableEntries_once_only
    public int PmPastTableLookupOnceOnly = 1; // PM_PastTableLookup_once_only
}

public static partial class Chronology
{
    public static void StartFeature(CompilerModule cm) =>
        throw Seam.NotPorted("Chronology__start_feature");

    public static void CompilePastTenseCondition(CompilerModule cm, ParseNode? tenseIndicator) =>
        throw Seam.NotPorted("Chronology__compile_past_tense_condition");

    public static void PtcAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("Chronology__ptc_agent");

    public static void CompileActionBitmapTest(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("Chronology__compile_action_bitmap_test");

    public static void CompileActionHistoryCondition(CompilerModule cm, TimePeriod? duration, ActionPattern? ap) =>
        throw Seam.NotPorted("Chronology__compile_action_history_condition");

    public static void AhcrAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("Chronology__ahcr_agent");

    public static void EmitComparisonOperator(CompilerModule cm, int op) =>
        throw Seam.NotPorted("Chronology__emit_comparison_operator");
}
