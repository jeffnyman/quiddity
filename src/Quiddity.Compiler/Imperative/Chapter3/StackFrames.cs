// Ported from Inform 7, imperative module: Chapter 3/Stack Frames.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>stack_frame</c>.</summary>
public sealed class StackFrame
{
    public LocalsSlate LocalVariables = new();
    public SharedVariableAccessList? SharedVariables;
    public List<LocalBlockValue>? LocalBlockValues;
    public int NoFormalParametersNeeded;
    public Kind? KindReturned;
    public Kind?[]? LocalKindVariables;
    public int DeterminesPastConditions;
}

/// <summary>Upstream's <c>stack_frame_box</c>.</summary>
public sealed class StackFrameBox : Allocated
{
    public StackFrame BoxedPhsf = new();
}

/// <summary>Upstream's <c>local_block_value</c>.</summary>
public sealed class LocalBlockValue : Allocated
{
    public HeapAllocation Allocation = new();
    public I6Schema? ToRefer;
    public int OffsetIndex;
    public int OffsetPast;
}

public sealed partial class ImperativeModule
{
    public StackFrame? CurrentFrame; // current_frame
    public int NonphrasalStackFrameIsCurrent; // nonphrasal_stack_frame_is_current
    public StackFrame NonphrasalStackFrame = new(); // nonphrasal_stack_frame
}

public static partial class Frames
{
    public static StackFrame? CurrentStackFrame(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__current_stack_frame");

    public static void MakeCurrent(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__make_current");

    public static void RemoveCurrent(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__remove_current");

    public static StackFrame? NewNonphrasal(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__new_nonphrasal");

    public static void RemoveNonphraseStackFrame(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__remove_nonphrase_stack_frame");

    public static StackFrame? BoxedFrame(CompilerModule cm, StackFrame? oldFrame) =>
        throw Seam.NotPorted("Frames__boxed_frame");

    public static StackFrame? New(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__new");

    public static void SetKindReturned(CompilerModule cm, StackFrame? frame, Kind? K) =>
        throw Seam.NotPorted("Frames__set_kind_returned");

    public static Kind? GetKindReturned(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__get_kind_returned");

    public static void SetKindVariables(CompilerModule cm, StackFrame? frame, ref Kind? vars) =>
        throw Seam.NotPorted("Frames__set_kind_variables");

    public static Kind? GetKindVariable(CompilerModule cm, int N) =>
        throw Seam.NotPorted("Frames__get_kind_variable");

    public static Kind?[]? TemporarilySetKvs(CompilerModule cm, ref Kind? vars) =>
        throw Seam.NotPorted("Frames__temporarily_set_kvs");

    public static Kind? DeducedFunctionKind(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__deduced_function_kind");

    public static void SetSharedVariableAccessList(CompilerModule cm, StackFrame? frame, SharedVariableAccessList? access) =>
        throw Seam.NotPorted("Frames__set_shared_variable_access_list");

    public static SharedVariableAccessList? GetSharedVariableAccessList(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__get_shared_variable_access_list");

    public static void DeterminesThePast(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__determines_the_past");

    public static int UsedForPastTense(CompilerModule cm) =>
        throw Seam.NotPorted("Frames__used_for_past_tense");

    public static void NeedAtLeastThisManyFormals(CompilerModule cm, int N) =>
        throw Seam.NotPorted("Frames__need_at_least_this_many_formals");

    public static LocalVariable? EnableIt(CompilerModule cm, StackFrame? frame, Wording W, Kind? K) =>
        throw Seam.NotPorted("Frames__enable_it");

    public static int IsItsEnabled(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__is_its_enabled");

    public static void EnableIts(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__enable_its");

    public static void AliasIt(CompilerModule cm, StackFrame? frame, Wording W) =>
        throw Seam.NotPorted("Frames__alias_it");

    public static LocalBlockValue? AllocateLocalBlockValue(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Frames__allocate_local_block_value");

    public static int UsesLocalBlockValues(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__uses_local_block_values");

    public static LocalBlockValue? NewLbv(CompilerModule cm, Kind? K, LocalBlockValue? last) =>
        throw Seam.NotPorted("Frames__new_lbv");

    public static void CompileLbvSetup(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__compile_lbv_setup");

    public static void CompileLbvTeardown(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__compile_lbv_teardown");

    public static void EmitNewLocalValue(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Frames__emit_new_local_value");

    public static void Log(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("Frames__log");
}
