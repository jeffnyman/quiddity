// Ported from Inform 7, imperative module: Chapter 3/Stack Frames.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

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
    /// <summary>
    /// Upstream's struct assignment <c>*to = *from</c> for stack frames: the slate is
    /// held by value, so its fields are copied too.
    /// </summary>
    internal static void CopyInto(StackFrame to, StackFrame from)
    {
        to.LocalVariables = LocalVariableSlates.CopyOf(from.LocalVariables);
        to.SharedVariables = from.SharedVariables;
        to.LocalBlockValues = from.LocalBlockValues;
        to.NoFormalParametersNeeded = from.NoFormalParametersNeeded;
        to.KindReturned = from.KindReturned;
        to.LocalKindVariables = from.LocalKindVariables;
        to.DeterminesPastConditions = from.DeterminesPastConditions;
    }

    public static StackFrame? CurrentStackFrame(CompilerModule cm) => cm.Imperative.CurrentFrame;

    public static void MakeCurrent(CompilerModule cm, StackFrame? frame)
    {
        if (frame is null) InternalErrorException.Raise("can't select null stack frame", "inform7/imperative-module/Chapter 3/Stack Frames.w", 36);
        cm.Imperative.CurrentFrame = frame;
    }

    public static void RemoveCurrent(CompilerModule cm) => cm.Imperative.CurrentFrame = null;

    public static StackFrame? NewNonphrasal(CompilerModule cm)
    {
        var im = cm.Imperative;
        if (im.NonphrasalStackFrameIsCurrent != 0)
            InternalErrorException.Raise("can't nest nonphrasal stack frames", "inform7/imperative-module/Chapter 3/Stack Frames.w", 55);
        CopyInto(im.NonphrasalStackFrame, New(cm)!);
        im.NonphrasalStackFrameIsCurrent = 1;
        MakeCurrent(cm, im.NonphrasalStackFrame);
        return im.NonphrasalStackFrame;
    }

    public static void RemoveNonphraseStackFrame(CompilerModule cm)
    {
        var im = cm.Imperative;
        CopyInto(im.NonphrasalStackFrame, New(cm)!);
        im.NonphrasalStackFrameIsCurrent = 0;
        RemoveCurrent(cm);
    }

    public static StackFrame? BoxedFrame(CompilerModule cm, StackFrame? oldFrame)
    {
        if (oldFrame is null) return null;
        var box = cm.Foundation.Memory.Create<StackFrameBox>();
        var newFrame = box.BoxedPhsf;
        CopyInto(newFrame, oldFrame);
        LocalVariableSlates.DeepCopy(cm, newFrame.LocalVariables, oldFrame.LocalVariables);
        return newFrame;
    }

    public static StackFrame? New(CompilerModule cm) =>
        new StackFrame
        {
            LocalVariables = LocalVariableSlates.New(cm)!,
            LocalKindVariables = null,
            SharedVariables = null,
            DeterminesPastConditions = 0,
            LocalBlockValues = new List<LocalBlockValue>(),
            KindReturned = null,
            NoFormalParametersNeeded = 0,
        };

    public static void SetKindReturned(CompilerModule cm, StackFrame? frame, Kind? K) => frame!.KindReturned = K;

    public static Kind? GetKindReturned(CompilerModule cm)
    {
        var frame = CurrentStackFrame(cm);
        if (frame is null) return null;
        return frame.KindReturned;
    }

    public static void SetKindVariables(CompilerModule cm, StackFrame? frame, Kind?[]? vars) =>
        frame!.LocalKindVariables = vars;

    public static Kind? GetKindVariable(CompilerModule cm, int N)
    {
        var frame = CurrentStackFrame(cm);
        if (frame is not null && frame.LocalKindVariables is not null)
            return frame.LocalKindVariables[N];
        return null;
    }

    public static Kind?[]? TemporarilySetKvs(CompilerModule cm, Kind?[]? vars)
    {
        var frame = CurrentStackFrame(cm);
        if (frame is null) return null;
        var prev = frame.LocalKindVariables;
        frame.LocalKindVariables = vars;
        return prev;
    }

    public static Kind? DeducedFunctionKind(CompilerModule cm, StackFrame? frame)
    {
        var kArray = new Kind?[128];
        int pc = 0;
        foreach (var lvar in frame!.LocalVariables.LocalVariableAllocation!)
            if (LocalVariables.IsParameter(cm, lvar) != 0)
                if (pc < 128)
                {
                    var OK = lvar.CurrentUsage.KindAsDeclared;
                    if (OK is null || OK == cm.Kinds.KNil) OK = cm.Kinds.KNumber;
                    kArray[pc++] = OK;
                }
        return Quiddity.Kinds.Kinds.FunctionKind(cm.Kinds, pc, kArray, frame.KindReturned);
    }

    public static void SetSharedVariableAccessList(CompilerModule cm, StackFrame? frame, SharedVariableAccessList? access) =>
        frame!.SharedVariables = access;

    public static SharedVariableAccessList? GetSharedVariableAccessList(CompilerModule cm) =>
        CurrentStackFrame(cm)?.SharedVariables;

    public static void DeterminesThePast(CompilerModule cm)
    {
        var frame = CurrentStackFrame(cm);
        if (frame is null) InternalErrorException.Raise("tried to determine past where no stack frame exists", "inform7/imperative-module/Chapter 3/Stack Frames.w", 200);
        frame!.DeterminesPastConditions = 1;
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Stack frame determines past\n");
    }

    public static int UsedForPastTense(CompilerModule cm)
    {
        var frame = CurrentStackFrame(cm);
        if (frame is null) return 0;
        if (frame.DeterminesPastConditions != 0) return 1;
        return 0;
    }

    public static void NeedAtLeastThisManyFormals(CompilerModule cm, int N)
    {
        var frame = CurrentStackFrame(cm);
        if (frame is null)
            InternalErrorException.Raise("requested formal parameters outside all stack frames", "inform7/imperative-module/Chapter 3/Stack Frames.w", 221);
        if (N > frame!.NoFormalParametersNeeded)
            frame.NoFormalParametersNeeded = N;
    }

    public static LocalVariable? EnableIt(CompilerModule cm, StackFrame? frame, Wording W, Kind? K)
    {
        if (frame is null) InternalErrorException.Raise("no stack frame exists", "inform7/imperative-module/Chapter 3/Stack Frames.w", 232);
        frame!.LocalVariables.ItVariableExists = 1;
        return LocalVariables.NewCallParameter(cm, frame, W, K);
    }

    public static int IsItsEnabled(CompilerModule cm, StackFrame? frame) =>
        frame is not null ? frame.LocalVariables.ItsFormAllowed : 0;

    public static void EnableIts(CompilerModule cm, StackFrame? frame)
    {
        if (frame is null) InternalErrorException.Raise("no stack frame exists", "inform7/imperative-module/Chapter 3/Stack Frames.w", 247);
        frame!.LocalVariables.ItsFormAllowed = 1;
    }

    public static void AliasIt(CompilerModule cm, StackFrame? frame, Wording W)
    {
        if (frame is null) InternalErrorException.Raise("no stack frame exists", "inform7/imperative-module/Chapter 3/Stack Frames.w", 257);
        frame!.LocalVariables.ItPseudonym = W;
    }

    public static LocalBlockValue? AllocateLocalBlockValue(CompilerModule cm, Kind? K)
    {
        var frame = CurrentStackFrame(cm);
        if (frame is null)
            InternalErrorException.Raise("tried to allocate block kind outside all stack frames", "inform7/imperative-module/Chapter 3/Stack Frames.w", 280);
        var list = frame!.LocalBlockValues!;
        var last = list.Count > 0 ? list[^1] : null;
        var bv = NewLbv(cm, K, last);
        list.Add(bv!);
        return bv;
    }

    public static int UsesLocalBlockValues(CompilerModule cm, StackFrame? frame) =>
        (frame is not null && frame.LocalBlockValues!.Count > 0) ? 1 : 0;

    public static LocalBlockValue? NewLbv(CompilerModule cm, Kind? K, LocalBlockValue? last)
    {
        var bv = cm.Foundation.Memory.Create<LocalBlockValue>();
        if (last is null) bv.OffsetIndex = 0;
        else bv.OffsetIndex = last.OffsetPast;
        bv.Allocation = TheHeap.MakeAllocation(cm, K, 0, bv.OffsetIndex)!;
        bv.OffsetPast = bv.OffsetIndex + KindsBehaviour.GetShortBlockSize(K);
        var reference = Str.New();
        if (bv.OffsetIndex == 0)
            cm.Foundation.WriteTo(reference, "I7SFRAME");
        else if (bv.OffsetIndex == 1)
            cm.Foundation.WriteTo(reference, "(I7SFRAME+WORDSIZE)");
        else
            cm.Foundation.WriteTo(reference, "(I7SFRAME+WORDSIZE**%d)", bv.OffsetIndex);
        bv.ToRefer = Schemas.New(cm.Calculus, "%S", reference);
        return bv;
    }

    public static void CompileLbvSetup(CompilerModule cm, StackFrame? frame)
    {
        EmitCode.Push(cm, Hierarchy.Find(cm, KitHierarchy.I7sframeHl));

        int size = 0;
        foreach (var lbv in frame!.LocalBlockValues!)
            if (lbv.OffsetPast > size) size = lbv.OffsetPast;
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.StackframecreateHl));
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, (uint)size);
        EmitCode.Up(cm);

        foreach (var lbv in frame.LocalBlockValues)
            TheHeap.EmitAllocation(cm, lbv.Allocation);
    }

    public static void CompileLbvTeardown(CompilerModule cm, StackFrame? frame)
    {
        foreach (var lbv in frame!.LocalBlockValues!)
        {
            var iname = Hierarchy.Find(cm, KitHierarchy.DestroypvfromstackHl);
            EmitCode.Call(cm, iname);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, (uint)lbv.OffsetIndex);
            EmitCode.Up(cm);
        }
        EmitCode.Pull(cm, Hierarchy.Find(cm, KitHierarchy.I7sframeHl));
    }

    public static void EmitNewLocalValue(CompilerModule cm, Kind? K)
    {
        var bv = AllocateLocalBlockValue(cm, K);
        CompileSchemas.FromTermsInValContext(cm, bv!.ToRefer, (PcalcTermBox?)null, null);
    }

    public static void Log(CompilerModule cm, StackFrame? frame)
    {
        var f = cm.Foundation;
        if (frame is null) { f.Log("<null stack frame>\n"); return; }
        // Upstream writes the address of the frame, which no two runs share.
        f.Log("Stack frame at %08x: it:%s, dpc:%s\n",
            (uint)System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(frame),
            frame.LocalVariables.ItVariableExists != 0 ? "yes" : "no",
            frame.DeterminesPastConditions != 0 ? "yes" : "no");
        foreach (var lvar in frame.LocalVariables.LocalVariableAllocation!)
        {
            switch (lvar.LvPurpose)
            {
                case ImperativeModule.LetValueLv: f.Log("Let/loop value: "); break;
                case ImperativeModule.TokenCallParameterLv: f.Log("Call value: "); break;
                case ImperativeModule.InternalUseLv: f.Log("Internal use: "); break;
                default: f.Log("Other: "); break;
            }
            f.Log("%~L: ", lvar);
            LocalVariables.Log(cm, lvar); f.Log("\n");
        }
    }
}
