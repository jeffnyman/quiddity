// Ported from Inform 7, core module: Chapter 1/How To Compile.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

/// <summary>Upstream's <c>compilation_subtask</c>.</summary>
public sealed class CompilationSubtask : Allocated
{
    public CompilationSubtask? CausedBy;
    public CompilationSubtask? NextTask;
    public Action<CompilerModule, CompilationSubtask?>? Agent;
    public object? Data;
    public ParseNode? CurrentSentenceWhenQueued;
    public TextStream? Description;
}

public sealed partial class CoreModule
{
    public const int SubdividingCseq = 0; // SUBDIVIDING_CSEQ
    public const int BuiltInStuffCseq = 1; // BUILT_IN_STUFF_CSEQ
    public const int SemanticAnalysisCseq = 2; // SEMANTIC_ANALYSIS_CSEQ
    public const int AssertionsPass1Cseq = 3; // ASSERTIONS_PASS_1_CSEQ
    public const int AssertionsPass2Cseq = 4; // ASSERTIONS_PASS_2_CSEQ
    public const int ModelCseq = 5; // MODEL_CSEQ
    public const int ModelCompleteCseq = 6; // MODEL_COMPLETE_CSEQ
    public const int TablesCseq = 7; // TABLES_CSEQ
    public const int AugmentCseq = 8; // AUGMENT_CSEQ
    public const int PhrasesCseq = 9; // PHRASES_CSEQ
    public const int Inter1Cseq = 10; // INTER1_CSEQ
    public const int Inter2Cseq = 11; // INTER2_CSEQ
    public const int Inter3Cseq = 12; // INTER3_CSEQ
    public const int Inter4Cseq = 13; // INTER4_CSEQ
    public const int Inter5Cseq = 14; // INTER5_CSEQ
    public const int BibliographicCseq = 15; // BIBLIOGRAPHIC_CSEQ
    public const int FinishedCseq = 16; // FINISHED_CSEQ
    public const int NoDefinedCseqValues = 17; // NO_DEFINED_CSEQ_VALUES

    public TextStream? CurrentSequenceBench; // current_sequence_bench
    public CompilationSubtask? FirstTask; // first_task
    public CompilationSubtask? LastTask; // last_task
    public CompilationSubtask? LastTaskUndetaken; // last_task_undetaken
    public CompilationSubtask? CurrentTask; // current_task
    public CompilationSubtask? CurrentHorizon; // current_horizon
    public int TaskQueueIsClosed; // task_queue_is_closed
}

public static partial class Sequence
{
    public static int CarryOut(CompilerModule cm, int debugging) =>
        throw Seam.NotPorted("Sequence__carry_out");

    public static CompilationSubtask? NewSubtask(CompilerModule cm, Action<CompilerModule, CompilationSubtask?>? agent, object? gp, TextStream? desc) =>
        throw Seam.NotPorted("Sequence__new_subtask");

    public static void Queue(CompilerModule cm, Action<CompilerModule, CompilationSubtask?>? agent, object? gp, TextStream? desc) =>
        throw Seam.NotPorted("Sequence__queue");

    public static void QueueAt(CompilerModule cm, Action<CompilerModule, CompilationSubtask?>? agent, object? gp, TextStream? desc, ParseNode? at) =>
        throw Seam.NotPorted("Sequence__queue_at");

    public static void AllowNoFurtherQueuedTasks(CompilerModule cm) =>
        throw Seam.NotPorted("Sequence__allow_no_further_queued_tasks");

    public static void UndertakeQueuedTasks(CompilerModule cm) =>
        throw Seam.NotPorted("Sequence__undertake_queued_tasks");

    public static void ThrowErrorIfSubtasksRemain(CompilerModule cm) =>
        throw Seam.NotPorted("Sequence__throw_error_if_subtasks_remain");

    public static void Backtrace(CompilerModule cm) =>
        throw Seam.NotPorted("Sequence__backtrace");

    public static void WriteFrom(CompilerModule cm, TextStream? OUT, CompilationSubtask? t) =>
        throw Seam.NotPorted("Sequence__write_from");

    public static void WriteTask(CompilerModule cm, TextStream? OUT, CompilationSubtask? t) =>
        throw Seam.NotPorted("Sequence__write_task");

    public static void LintInter(CompilerModule cm) =>
        throw Seam.NotPorted("Sequence__lint_inter");
}
