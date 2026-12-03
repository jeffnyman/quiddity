// Ported from Inform 7, runtime module: Chapter 2/Instance Counting.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>counting_data</c>.</summary>
public sealed class CountingData : Allocated
{
    public int HasInstances;
    public Property? IKCountProp;
    public Property? NextInIKSequenceProp;
}

public sealed partial class RuntimeModule
{
    public int[]? KindInstanceCounts; // kind_instance_counts
    public int MaxKindInstanceCount; // max_kind_instance_count
}

public static partial class InstanceCounting
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("InstanceCounting__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("InstanceCounting__production_line");

    public static int CountingNewSubjectNotify(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("InstanceCounting__counting_new_subject_notify");

    public static CountingData? NewData(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("InstanceCounting__new_data");

    public static InterName? IKCountProperty(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("InstanceCounting__IK_count_property");

    public static void CalculateIKCounts(CompilerModule cm) =>
        throw Seam.NotPorted("InstanceCounting__calculate_IK_counts");

    public static int IKCount(CompilerModule cm, Instance? I, Kind? K) =>
        throw Seam.NotPorted("InstanceCounting__IK_count");

    public static Instance? NextInIKSequence(CompilerModule cm, Instance? I, Kind? k) =>
        throw Seam.NotPorted("InstanceCounting__next_in_IK_sequence");

    public static void DefineIKSequenceStartConstants(CompilerModule cm) =>
        throw Seam.NotPorted("InstanceCounting__define_IK_sequence_start_constants");

    public static int KDCount(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("InstanceCounting__KD_count");

    public static int CountingCompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("InstanceCounting__counting_complete_model");

    public static int OptimiseLoop(CompilerModule cm, I6Schema? sch, Kind? K) =>
        throw Seam.NotPorted("InstanceCounting__optimise_loop");
}
