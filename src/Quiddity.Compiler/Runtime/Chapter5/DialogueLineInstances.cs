// Ported from Inform 7, runtime module: Chapter 5/Dialogue Line Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>dialogue_line_compilation_data</c>.</summary>
public sealed class DialogueLineCompilationData
{
    public ParseNode? WhereCreated;
    public InterName? AvailableFnIname;
    public InterName? SpeakerFnIname;
    public InterName? InterlocutorFnIname;
    public InterName? MentioningFnIname;
    public InterName? ActionFnIname;
    public InterName? LineArrayIname;
}

public sealed partial class RuntimeNonterminals
{
    private int SilentlyModifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("silently_modifier_NTMC");
}

public static partial class RTDialogueLines
{
    public static DialogueLineCompilationData? New(CompilerModule cm, ParseNode? PN, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__new");

    public static PackageRequest? Package(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__package");

    public static InterName? LineArrayIname(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__line_array_iname");

    public static InterName? AvailableFnIname(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__available_fn_iname");

    public static InterName? SpeakerFnIname(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__speaker_fn_iname");

    public static InterName? InterlocutorFnIname(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__interlocutor_fn_iname");

    public static InterName? MentioningFnIname(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__mentioning_fn_iname");

    public static InterName? ActionFnIname(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__action_fn_iname");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTDialogueLines__compile");

    public static void LineCompilationAgent(CompilerModule cm, CompilationSubtask? ct) =>
        throw Seam.NotPorted("RTDialogueLines__line_compilation_agent");

    public static Instance? SpeakerInstance(CompilerModule cm, DialogueLine? dl) =>
        throw Seam.NotPorted("RTDialogueLines__speaker_instance");

    public static void FnBodyMatching(CompilerModule cm, LocalVariable? par, ParseNode? desc) =>
        throw Seam.NotPorted("RTDialogueLines__fn_body_matching");
}
