// Ported from Inform 7, runtime module: Chapter 5/Dialogue Choice Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>dialogue_choice_compilation_data</c>.</summary>
public sealed class DialogueChoiceCompilationData
{
    public ParseNode? WhereCreated;
    public InterName? ChoiceArrayIname;
    public InterName? AvailableFnIname;
    public InterName? ActionMatchFnIname;
    public InterName? PerformanceFnIname;
}

public static partial class RTDialogueChoices
{
    public static DialogueChoiceCompilationData? New(CompilerModule cm, ParseNode? PN, DialogueChoice? dc) =>
        throw Seam.NotPorted("RTDialogueChoices__new");

    public static PackageRequest? Package(CompilerModule cm, DialogueChoice? dc) =>
        throw Seam.NotPorted("RTDialogueChoices__package");

    public static InterName? ChoiceArrayIname(CompilerModule cm, DialogueChoice? dc) =>
        throw Seam.NotPorted("RTDialogueChoices__choice_array_iname");

    public static InterName? AvailableFnIname(CompilerModule cm, DialogueChoice? dc) =>
        throw Seam.NotPorted("RTDialogueChoices__available_fn_iname");

    public static InterName? ActionMatchFnIname(CompilerModule cm, DialogueChoice? dc) =>
        throw Seam.NotPorted("RTDialogueChoices__action_match_fn_iname");

    public static InterName? PerformanceFnIname(CompilerModule cm, DialogueChoice? dc) =>
        throw Seam.NotPorted("RTDialogueChoices__performance_fn_iname");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTDialogueChoices__compile");

    public static void ChoiceCompilationAgent(CompilerModule cm, CompilationSubtask? ct) =>
        throw Seam.NotPorted("RTDialogueChoices__choice_compilation_agent");
}
