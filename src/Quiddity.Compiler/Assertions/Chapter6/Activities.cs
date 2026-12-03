// Ported from Inform 7, assertions module: Chapter 6/Activities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>activity</c>.</summary>
public sealed class Activity : Allocated
{
    public Wording Name;
    public Rulebook? BeforeRules;
    public Rulebook? ForRules;
    public Rulebook? AfterRules;
    public Kind? ActivityOnWhatKind;
    public SharedVariableSet? ActivityVariables;
    public ActivityCompilationData CompilationData = new();
    public int FutureActionFlag;
    public int HideInDebuggingFlag;
}

public sealed partial class AssertionsNonterminals
{
    private int ActivitySentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_sentence_subject_NTMC");

    private int ActivityNoteC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_note_NTMC");

    private int ActivityNewNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_new_name_NTMC");

    private int ActivityNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_name_construction_NTMC");

    private int ActivityRulebookConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("activity_rulebook_construction_NTMC");

    private int ActivityNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("activity_name_NTMR");
}

public static partial class Activities
{
    public static Kind? ToKind(CompilerModule cm, Activity? av) =>
        throw Seam.NotPorted("Activities__to_kind");

    public static int UsedByFutureActions(CompilerModule cm, Activity? av) =>
        throw Seam.NotPorted("Activities__used_by_future_actions");

    public static int HideInDebugging(CompilerModule cm, Activity? av) =>
        throw Seam.NotPorted("Activities__hide_in_debugging");

    public static Activity? New(CompilerModule cm, Kind? K, Wording W, int bypassed) =>
        throw Seam.NotPorted("Activities__new");

    public static Rulebook? MakeRulebook(CompilerModule cm, Activity? av, int N) =>
        throw Seam.NotPorted("Activities__make_rulebook");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("Activities__translates");

    public static void AddVariable(CompilerModule cm, Activity? av, ParseNode? cnode) =>
        throw Seam.NotPorted("Activities__add_variable");
}
