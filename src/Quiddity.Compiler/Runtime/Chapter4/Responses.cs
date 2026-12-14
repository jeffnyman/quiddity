// Ported from Inform 7, runtime module: Chapter 4/Responses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>response_message</c>.</summary>
public sealed class ResponseMessage : Allocated
{
    public Rule? TheRule;
    public int TheMarker;
    public TextSubstitution? TheTs;
    public StackFrame? OriginalStackFrame;
    public InterName? ValueIname;
    public InterName? ConstantIname;
    public InterName? LauncherIname;
    public InterName? ParkingIname;
    public LocalParkingLot? ParkingLot;
    public InterName? ValueMdIname;
    public InterName? RuleMdIname;
    public InterName? MarkerMdIname;
    public InterName? IndexTextMdIname;
    public InterName? GroupMdIname;
    public int LauncherCompiled;
    public int ViaInterRoutineCompiled;
}

/// <summary>Upstream's <c>deferred_response_iname</c>.</summary>
public sealed class DeferredResponseIname : Allocated
{
    public Rule? R;
    public int Marker;
    public InterName? DeferredIname;
}

public static partial class Responses
{
    public static ResponseMessage? ResponseCue(CompilerModule cm, Rule? R, int marker, Wording W, StackFrame? frame)
    {
        var resp = cm.Foundation.Memory.Create<ResponseMessage>();
        resp.OriginalStackFrame = frame;
        resp.TheRule = R;
        resp.TheMarker = marker;
        resp.LauncherCompiled = 0;
        resp.ViaInterRoutineCompiled = 0;
        var PR = Hierarchy.PackageWithin(cm, RuntimeModule.ResponsesHap, RTRules.Package(cm, R));
        resp.ConstantIname = Hierarchy.MakeInameIn(cm, RuntimeModule.AsConstantHl, PR);
        resp.ValueIname = Hierarchy.MakeInameIn(cm, RuntimeModule.AsBlockConstantHl, PR);
        resp.ParkingIname = Hierarchy.MakeInameIn(cm, RuntimeModule.ParkingArrayHl, PR);
        resp.ParkingLot = null;
        resp.LauncherIname = Hierarchy.MakeInameIn(cm, RuntimeModule.LauncherHl, PR);
        resp.ValueMdIname = Hierarchy.MakeInameIn(cm, RuntimeModule.RespValueMdHl, PR);
        resp.RuleMdIname = Hierarchy.MakeInameIn(cm, RuntimeModule.RuleMdHl, PR);
        resp.MarkerMdIname = Hierarchy.MakeInameIn(cm, RuntimeModule.MarkerMdHl, PR);
        resp.IndexTextMdIname = Hierarchy.MakeInameIn(cm, RuntimeModule.IndexTextMdHl, PR);
        resp.GroupMdIname = Hierarchy.MakeInameIn(cm, RuntimeModule.GroupHl, PR);
        Rules.SetResponse(cm, R, marker, resp);
        var RW = Rules.GetResponseReplacementWording(cm, R, marker);
        if (Wordings.Nonempty(RW)) W = RW;
        resp.TheTs = TextSubstitutions.NewTextSubstitution(cm, W, frame, R, marker);
        TextSubstitutions.ValueIname(cm, resp.TheTs);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "response (%c) to '%W'", 'A' + marker, R!.Name);
        Sequence.Queue(cm, CompilationAgent, resp, desc);
        return resp;
    }

    public static InterName? ResponseLauncherIname(CompilerModule cm, ResponseMessage? resp) => resp!.ValueIname;

    public static InterName? ResponseConstantIname(CompilerModule cm, Rule? R, int marker)
    {
        var resp = Rules.GetResponse(cm, R, marker);
        if (resp is null) return null;
        if (resp.ConstantIname is null) InternalErrorException.Raise("no response value", "inform7/runtime-module/Chapter 4/Responses.w", 118);
        return resp.ConstantIname;
    }

    public static InterName? FutureConstantIname(CompilerModule cm, Rule? R, int marker)
    {
        var iname = ResponseConstantIname(cm, R, marker);
        if (iname is not null) return iname;
        var PR = Hierarchy.PackageWithin(cm, RuntimeModule.DeferredResponsesHap, RTRules.Package(cm, R));
        iname = Hierarchy.MakeInameIn(cm, RuntimeModule.DefResponseIdHl, PR);
        foreach (var d in cm.Foundation.Memory.LoopOver<DeferredResponseIname>())
            if (R == d.R && marker == d.Marker)
                return d.DeferredIname;
        var def = cm.Foundation.Memory.Create<DeferredResponseIname>();
        def.R = R; def.Marker = marker;
        def.DeferredIname = iname;
        return iname;
    }

    public static void DeclareDeferredInames(CompilerModule cm)
    {
        foreach (var def in cm.Foundation.Memory.LoopOver<DeferredResponseIname>())
        {
            var trueIname = ResponseConstantIname(cm, def.R, def.Marker);
            if (trueIname is not null)
                Emit.InameConstant(cm, def.DeferredIname, cm.Kinds.KValue, trueIname);
        }
    }

    public static LocalParkingLot? EnablePrivateParking(CompilerModule cm, Rule? R, int marker)
    {
        var resp = Rules.GetResponse(cm, R, marker);
        if (resp is not null)
        {
            resp.ParkingLot ??= LocalParking.NewLot(cm, resp.ParkingIname);
            return resp.ParkingLot;
        }
        return null;
    }

    public static LocalParkingLot? ParkingLot(CompilerModule cm, Rule? R, int marker)
    {
        var resp = Rules.GetResponse(cm, R, marker);
        if (resp is null) return null;
        return resp.ParkingLot;
    }

    public static StackFrame? FrameForResponse(CompilerModule cm, Rule? R, int marker)
    {
        var resp = Rules.GetResponse(cm, R, marker);
        if (resp is null) return null;
        return resp.OriginalStackFrame;
    }

    public static void SetViaSourceText(CompilerModule cm, ValueHolster? VH, Rule? R, int marker, Wording SW)
    {
        var frame = Frames.CurrentStackFrame(cm);
        var resp = ResponseCue(cm, R, marker, SW, Frames.BoxedFrame(cm, frame));
        var downs = LocalParking.ParkWithPrivateLot(cm, frame, R, marker);
        EmitCode.ValIname(cm, cm.Kinds.KValue, ResponseLauncherIname(cm, resp));
        while (downs > 0) { EmitCode.Up(cm); downs--; }
    }

    public static void SetViaTranslation(CompilerModule cm, Rule? R, int marker, Wording SW)
    {
        var resp = ResponseCue(cm, R, marker, SW, null);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "Inter response agent function for '%W'", R!.Name);
        Sequence.Queue(cm, ViaInterCompilationAgent, resp, desc);
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var resp = (ResponseMessage)t!.Data!;
        var KValue = cm.Kinds.KValue;
        var ts = resp.TheTs;
        var tsValueIname = TextSubstitutions.ValueIname(cm, ts);
        var rcIname = ResponseConstantIname(cm, resp.TheRule, resp.TheMarker);
        Emit.NumericConstant(cm, rcIname, 0);
        Emit.InameConstant(cm, resp.ValueMdIname, KValue, tsValueIname);
        Emit.InameConstant(cm, resp.RuleMdIname, KValue, RTRules.Iname(cm, resp.TheRule));
        Emit.NumericConstant(cm, resp.MarkerMdIname, (uint)resp.TheMarker);
        var T = Str.New();
        cm.Foundation.WriteTo(T, "%+W", resp.TheTs!.UnsubstitutedText);
        Emit.TextConstant(cm, resp.IndexTextMdIname, T);
        var E = Quiddity.Supervisor.Extensions.CorrespondingTo(
            cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(resp.TheRule!.Name)));
        var QT = Str.New();
        if (E is not null) cm.Foundation.WriteTo(QT, "%<X", E.AsCopy.Edition.Work);
        else cm.Foundation.WriteTo(QT, "source text");
        EmitArrays.TextEntry(cm, QT);
        Emit.TextConstant(cm, resp.GroupMdIname, QT);
        TextLiterals.CompileSBArray(cm, resp.ValueIname, resp.LauncherIname, 0);
        var save = ImperativeFunctions.Begin(cm, resp.LauncherIname);
        var iname = ResponseConstantIname(cm, resp.TheRule, resp.TheMarker);
        var rname = Hierarchy.Find(cm, KitHierarchy.ResponseviaactivityHl);
        EmitCode.Call(cm, rname);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, iname);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void ViaInterCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var resp = (ResponseMessage)t!.Data!;
        if (resp.ViaInterRoutineCompiled != 0) return;
        foreach (var r2 in cm.Foundation.Memory.LoopOver<ResponseMessage>())
            if (r2.TheRule == resp.TheRule)
                r2.ViaInterRoutineCompiled = 1;
        // Compile the Inter-level response handler for this rule
        var KValue = cm.Kinds.KValue;
        var KObject = cm.Kinds.KObject;
        var responderIname = RTRules.ResponseHandlerIname(cm, resp.TheRule);
        var save = ImperativeFunctions.Begin(cm, responderIname);
        var codeS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("code"));
        var valS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("val"));
        var val2S = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("val2"));
        var sS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("s"));
        var s2S = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("s2"));
        var s3S = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("s3"));
        var strS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("str"));
        var fS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("f"));
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.AndBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GeBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, codeS);
        EmitCode.ValNumber(cm, 'a');
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.LeBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, codeS);
        EmitCode.ValNumber(cm, 'z');
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, fS);
        EmitCode.ValTrue(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, codeS);
        EmitCode.Inv(cm, Primitives.MinusBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, codeS);
        EmitCode.ValNumber(cm, 'a' - 'A');
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        Store(sS, KValue, KObject, KitHierarchy.NounHl);
        Store(s2S, KValue, KValue, KitHierarchy.SecondHl);
        Store(s3S, KValue, KObject, KitHierarchy.ParsedNumberHl);
        StoreIname(KitHierarchy.NounHl, valS);
        StoreIname(KitHierarchy.SecondHl, val2S);
        StoreIname(KitHierarchy.ParsedNumberHl, valS);
        EmitCode.Inv(cm, Primitives.SwitchBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, codeS);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        foreach (var r2 in cm.Foundation.Memory.LoopOver<ResponseMessage>())
        {
            if (r2.TheRule == resp.TheRule)
            {
                EmitCode.Inv(cm, Primitives.CaseBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, (uint)('A' + r2.TheMarker));
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, strS);
                EmitCode.ValIname(cm, KValue, r2.ValueIname);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.AndBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, strS);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, fS);
        EmitCode.ValFalse(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.TextTySayHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, strS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        StoreIname(KitHierarchy.NounHl, sS);
        StoreIname(KitHierarchy.SecondHl, s2S);
        StoreIname(KitHierarchy.ParsedNumberHl, s3S);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, strS);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
        return;

        void Store(InterSymbol? s, Kind? refK, Kind? valK, int hl)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, refK, s);
            EmitCode.ValIname(cm, valK, Hierarchy.Find(cm, hl));
            EmitCode.Up(cm);
        }

        void StoreIname(int hl, InterSymbol? s)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KObject, Hierarchy.Find(cm, hl));
            EmitCode.ValSymbol(cm, KValue, s);
            EmitCode.Up(cm);
        }
    }
}
