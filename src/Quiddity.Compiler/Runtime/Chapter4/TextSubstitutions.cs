// Ported from Inform 7, runtime module: Chapter 4/Text Substitutions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>text_substitution</c>.</summary>
public sealed class TextSubstitution : Allocated
{
    public Wording UnsubstitutedText;
    public int TrDoneAlready;
    public ParseNode? SentenceUsingThis;
    public ParseNode? OwningPoint;
    public int LocalNamesExistedAtUsageTime;
    public StackFrame? UsingFrame;
    public InterName? TsValueIname;
    public InterName? TsFunctionIname;
    public Rule? RespondingToRule;
    public int RespondingToMarker;
}

public sealed partial class RuntimeModule
{
    public int CompilingTextRoutinesMode; // compiling_text_routines_mode
    public TextSubstitution? CurrentTsBeingCompiled; // current_ts_being_compiled
    public int ItIsNotWorthAdding; // it_is_not_worth_adding
}

public static partial class TextSubstitutions
{
    public static void CompileValue(CompilerModule cm, InterName? at, InterName? fn, int makesLocalReferences)
    {
        if (makesLocalReferences != 0)
            TextLiterals.CompileSBArray(cm, at, fn, 1);
        else
            TextLiterals.CompileSBArray(cm, at, fn, 0);
    }

    public static void TextSubstitutionCue(CompilerModule cm, ValueHolster? VH, Wording W)
    {
        var im = cm.Imperative;
        TextSubstitution? ts;
        switch (VH!.VhmodeWanted)
        {
            case Holsters.InterValVhmode:
                {
                    // Make a text substitution in value context
                    StackFrame? frame = null;
                    if (im.RuleToWhichThisIsAResponse is not null)
                    {
                        ts = NewTextSubstitution(cm, W, frame,
                            im.RuleToWhichThisIsAResponse, im.ResponseMarkerWithinThatRule);
                        var tin = ValueIname(cm, ts);
                        EmitCode.ValIname(cm, cm.Kinds.KValue, tin);
                    }
                    else
                    {
                        frame ??= Frames.CurrentStackFrame(cm);
                        var downs = LocalParking.Park(cm, frame, null);
                        frame = Frames.BoxedFrame(cm, frame);
                        ts = NewTextSubstitution(cm, W, frame,
                            im.RuleToWhichThisIsAResponse, im.ResponseMarkerWithinThatRule);
                        var tin = ValueIname(cm, ts);
                        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.TextTyExpandifperishableHl));
                        EmitCode.Down(cm);
                        Frames.EmitNewLocalValue(cm, cm.Kinds.KText);
                        EmitCode.ValIname(cm, cm.Kinds.KValue, tin);
                        EmitCode.Up(cm);
                        while (downs > 0) { EmitCode.Up(cm); downs--; }
                    }
                    break;
                }
            case Holsters.InterDataVhmode:
                {
                    // Make a text substitution in data context
                    StackFrame? frame = null;
                    ts = NewTextSubstitution(cm, W, frame,
                        im.RuleToWhichThisIsAResponse, im.ResponseMarkerWithinThatRule);
                    var tin = ValueIname(cm, ts);
                    Emit.HolsterIname(cm, VH, tin);
                    break;
                }
            default: InternalErrorException.Raise("cue in void context", "inform7/runtime-module/Chapter 4/Text Substitutions.w", 92); break;
        }
    }

    public static InterName? ValueIname(CompilerModule cm, TextSubstitution? ts) => ts!.TsValueIname;

    public static InterName? FunctionIname(CompilerModule cm, TextSubstitution? ts) => ts!.TsFunctionIname;

    public static TextSubstitution? NewTextSubstitution(CompilerModule cm, Wording W, StackFrame? frame, Rule? R,
        int marker)
    {
        var ts = cm.Foundation.Memory.Create<TextSubstitution>();
        ts.UnsubstitutedText = Wordings.FirstWord(W);
        ts.SentenceUsingThis = cm.Syntax.CurrentSentence;
        ts.UsingFrame = null;
        if (R is null)
        {
            var newFrame = Frames.New(cm);
            ts.UsingFrame = Frames.BoxedFrame(cm, newFrame);
            if (frame is not null) LocalVariableSlates.Append(cm, ts.UsingFrame, frame);
        }
        ts.RespondingToRule = R;
        ts.RespondingToMarker = marker;
        ts.TrDoneAlready = 0;
        ts.LocalNamesExistedAtUsageTime = 0;
        if (ImperativeFunctions.DefnBeingCompiled(cm) is not null &&
            LocalVariableSlates.Size(cm, Frames.CurrentStackFrame(cm)) > 0)
            ts.LocalNamesExistedAtUsageTime = 1;
        var P = Emit.CurrentEnclosure(cm);
        if (R is not null) P = RTRules.Package(cm, R);
        var PR = Hierarchy.PackageWithin(cm, RuntimeModule.LiteralsHap, P);
        ts.TsValueIname = Hierarchy.MakeInameIn(cm, RuntimeModule.TextSubstitutionHl, PR);
        ts.TsFunctionIname = Hierarchy.MakeInameIn(cm, RuntimeModule.TextSubstitutionFnHl, PR);
        ts.OwningPoint = cm.Syntax.CurrentSentence;
        var idb = ImperativeFunctions.DefnBeingCompiled(cm);
        if (idb is not null) ts.OwningPoint = idb.HeadOfDefn!.At;
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "text substitution '%W'", W);
        Sequence.Queue(cm, CompilationAgent, ts, desc);
        cm.Foundation.LogIf(ValuesModule.TextSubstitutionsDa, "Requesting text routine %d for %W, R = %d\n",
            ts.AllocationId, W, R is not null ? R.AllocationId : -1);
        return ts;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var ts = (TextSubstitution)t!.Data!;
        var rm = cm.Runtime;
        var save = rm.CompilingTextRoutinesMode;
        rm.CompilingTextRoutinesMode = 1;
        var makesLocalRefs = CompileFunction(cm, ts);
        CompileValue(cm, ts.TsValueIname, ts.TsFunctionIname, makesLocalRefs);
        rm.CompilingTextRoutinesMode = save;
    }

    public static int CurrentlyCompiling(CompilerModule cm) => cm.Runtime.CompilingTextRoutinesMode;

    public static int CompileFunction(CompilerModule cm, TextSubstitution? ts)
    {
        var rm = cm.Runtime;
        cm.Foundation.LogIf(ValuesModule.TextSubstitutionsDa, "Compiling text routine %d %W\n", ts!.AllocationId,
            ts.UnsubstitutedText);
        rm.CurrentTsBeingCompiled = ts;
        var save = ImperativeFunctions.Begin(cm, ts.TsFunctionIname);
        StackFrame? frame;
        {
            // Give the function access to shared variables visible to its user
            frame = Responses.FrameForResponse(cm, ts.RespondingToRule, ts.RespondingToMarker);
            frame ??= ts.UsingFrame;
            if (frame is not null) LocalVariableSlates.Append(cm, Frames.CurrentStackFrame(cm), frame);
        }
        LocalVariables.MonitorLocalParsing(cm, Frames.CurrentStackFrame(cm));
        if (TargetVMs.DebugEnabled(Task.Vm(cm)))
        {
            // Compile a say-phrase-suppression test
            EmitCode.Inv(cm, Primitives.IfdebugBip);
            EmitCode.Down(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KNumber,
                Hierarchy.Find(cm, KitHierarchy.SuppressTextSubstitutionHl));
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.PrintBip);
            EmitCode.Down(cm);
            var S = Str.New();
            cm.Foundation.WriteTo(S, "%W", ts.UnsubstitutedText);
            EmitCode.ValText(cm, S);
            EmitCode.Up(cm);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        {
            // Compile the body of the text substitution function
            var tsCodeBlock = Node.New(cm.Syntax, cm.Supervisor.ImperativeNt);
            CompilationUnits.AssignToSameUnit(cm, tsCodeBlock, ts.OwningPoint);
            tsCodeBlock.Next = Node.New(cm.Syntax, NodeType.UnknownNt);
            Node.SetText(tsCodeBlock.Next, ts.UnsubstitutedText);
            Annotations.WriteInt(tsCodeBlock.Next, CoreModule.FromTextSubstitutionAnnot, 1);
            ImperativeSubtrees.Accept(cm, tsCodeBlock);
            CompileBlocksAndLines.FullDefinitionBody(cm, 0, tsCodeBlock.Down, 0);
            EmitCode.Rtrue(cm);
        }
        var makesLocalReferences =
            LocalVariables.LocalParsedRecently(cm, Frames.CurrentStackFrame(cm));
        if (makesLocalReferences != 0)
        {
            // Insert code at start of function to retrieve parked values
            Produce.PushNewCodePosition(Emit.Tree(cm),
                Produce.FunctionBodyStartBookmark(Emit.Tree(cm)));
            var lot = Responses.ParkingLot(cm, ts.RespondingToRule, ts.RespondingToMarker);
            LocalParking.Retrieve(cm, frame, lot);
            Produce.PopCodePosition(Emit.Tree(cm));
        }
        ImperativeFunctions.End(cm, save);
        rm.CurrentTsBeingCompiled = null;
        return makesLocalReferences;
    }

    public static int IsItWorthAdding(CompilerModule cm) => cm.Runtime.ItIsNotWorthAdding;

    public static void ItIsWorthAdding(CompilerModule cm) => cm.Runtime.ItIsNotWorthAdding = 0;

    public static void ItIsNotWorthAdding(CompilerModule cm) => cm.Runtime.ItIsNotWorthAdding = 1;

    public static void AppendTextSubstitutionProviso(CompilerModule cm)
    {
        var rm = cm.Runtime;
        if (rm.ItIsNotWorthAdding != 0) return;
        if (rm.CompilingTextRoutinesMode == 0) return;
        if (rm.CurrentTsBeingCompiled is not null && rm.CurrentTsBeingCompiled.LocalNamesExistedAtUsageTime != 0)
        {
            Frames.Log(cm, Frames.CurrentStackFrame(cm));
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 9, rm.CurrentTsBeingCompiled.UnsubstitutedText);
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                " %PIt may be worth adding that this problem arose in text " +
                "which both contains substitutions and is also being used as " +
                "a value - being put into a variable, or used as one of the " +
                "ingredients in a phrase other than 'say'. Because that means " +
                "it needs to be used in places outside its immediate context, " +
                "it is not allowed to refer to any 'let' values or phrase " +
                "options - those are temporary things, long gone by the time it " +
                "would need to be printed.");
        }
    }
}
