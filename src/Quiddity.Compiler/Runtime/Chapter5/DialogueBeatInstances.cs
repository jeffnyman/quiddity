// Ported from Inform 7, runtime module: Chapter 5/Dialogue Beat Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>dialogue_beat_compilation_data</c>.</summary>
public sealed class DialogueBeatCompilationData
{
    public ParseNode? WhereCreated;
    public InterName? AvailableFunction;
    public InterName? RelevantFunction;
    public InterName? StructureArray;
    public InterName? BeatArrayIname;
}

public static partial class RTDialogueBeats
{
    public static DialogueBeatCompilationData? NewBeat(CompilerModule cm, ParseNode? PN, DialogueBeat? db) =>
        throw Seam.NotPorted("RTDialogueBeats__new_beat");

    public static PackageRequest? Package(CompilerModule cm, DialogueBeat? db) =>
        throw Seam.NotPorted("RTDialogueBeats__package");

    public static InterName? Iname(CompilerModule cm, DialogueBeat? db) =>
        throw Seam.NotPorted("RTDialogueBeats__iname");

    public static InterName? AvailableFnIname(CompilerModule cm, DialogueBeat? db) =>
        throw Seam.NotPorted("RTDialogueBeats__available_fn_iname");

    public static InterName? RelevantFnIname(CompilerModule cm, DialogueBeat? db) =>
        throw Seam.NotPorted("RTDialogueBeats__relevant_fn_iname");

    public static InterName? StructureArrayIname(CompilerModule cm, DialogueBeat? db) =>
        throw Seam.NotPorted("RTDialogueBeats__structure_array_iname");

    public static InterName? BeatArrayIname(CompilerModule cm, DialogueBeat? db) =>
        throw Seam.NotPorted("RTDialogueBeats__beat_array_iname");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTDialogueBeats__compile");

    public static void CompileStartingBeatEntry(CompilerModule cm) =>
        throw Seam.NotPorted("RTDialogueBeats__compile_starting_beat_entry");

    public static void BeatCompilationAgent(CompilerModule cm, CompilationSubtask? ct) =>
        throw Seam.NotPorted("RTDialogueBeats__beat_compilation_agent");

    public static void CompileStructureR(CompilerModule cm, DialogueNode? dn, uint depth) =>
        throw Seam.NotPorted("RTDialogueBeats__compile_structure_r");

    public static void LogR(CompilerModule cm, DialogueNode? dn) =>
        throw Seam.NotPorted("RTDialogueBeats__log_r");

    public static void FindSpeakersR(CompilerModule cm, List<object>? L, DialogueNode? dn, ref int playerSpeaks) =>
        throw Seam.NotPorted("RTDialogueBeats__find_speakers_r");
}
