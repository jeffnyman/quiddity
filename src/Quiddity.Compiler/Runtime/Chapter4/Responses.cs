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
    public static ResponseMessage? ResponseCue(CompilerModule cm, Rule? R, int marker, Wording W, StackFrame? frame) =>
        throw Seam.NotPorted("Responses__response_cue");

    public static InterName? ResponseLauncherIname(CompilerModule cm, ResponseMessage? resp) =>
        throw Seam.NotPorted("Responses__response_launcher_iname");

    public static InterName? ResponseConstantIname(CompilerModule cm, Rule? R, int marker) =>
        throw Seam.NotPorted("Responses__response_constant_iname");

    public static InterName? FutureConstantIname(CompilerModule cm, Rule? R, int marker) =>
        throw Seam.NotPorted("Responses__future_constant_iname");

    public static void DeclareDeferredInames(CompilerModule cm) =>
        throw Seam.NotPorted("Responses__declare_deferred_inames");

    public static LocalParkingLot? EnablePrivateParking(CompilerModule cm, Rule? R, int marker) =>
        throw Seam.NotPorted("Responses__enable_private_parking");

    public static LocalParkingLot? ParkingLot(CompilerModule cm, Rule? R, int marker) =>
        throw Seam.NotPorted("Responses__parking_lot");

    public static StackFrame? FrameForResponse(CompilerModule cm, Rule? R, int marker) =>
        throw Seam.NotPorted("Responses__frame_for_response");

    public static void SetViaSourceText(CompilerModule cm, ValueHolster? VH, Rule? R, int marker, Wording SW) =>
        throw Seam.NotPorted("Responses__set_via_source_text");

    public static void SetViaTranslation(CompilerModule cm, Rule? R, int marker, Wording SW) =>
        throw Seam.NotPorted("Responses__set_via_translation");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("Responses__compilation_agent");

    public static void ViaInterCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("Responses__via_Inter_compilation_agent");
}
