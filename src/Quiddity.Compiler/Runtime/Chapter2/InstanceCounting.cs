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

/// <summary>
/// The "instance counting" feature: numbering the instances of each kind of object,
/// so that loops over them can run quickly (upstream's <c>InstanceCounting::</c>).
/// </summary>
public static partial class InstanceCounting
{
    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.NewSubjectNotifyPlug,
            (Func<CompilerModule, InferenceSubject?, int>)CountingNewSubjectNotify);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)CountingCompleteModel);
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter1Cseq)
            Bench(cm, sequenceTimer, "InstanceCounting__define_IK_sequence_start_constants",
                DefineIKSequenceStartConstants);
        return 0;
    }

    /// <summary>Upstream's <c>BENCH</c> macro, as used in this production line.</summary>
    private static void Bench(CompilerModule cm, StopwatchTimer? sequenceTimer, string routine, Action<CompilerModule> body)
    {
        var f = cm.Foundation;
        if (f.Errors.ProblemCount != 0) return;
        var name = Str.New();
        f.WriteTo(name, "//");
        f.WriteTo(name, "%s", routine);
        f.WriteTo(name, "//");
        for (var i = 0; i < Str.Len(name) - 1; i++)
            if (Str.GetAt(name, i) == '_' && Str.GetAt(name, i + 1) == '_')
            {
                Str.PutAt(name, i, ':');
                Str.PutAt(name, i + 1, ':');
            }
        var st = f.Time.StartStopwatch(sequenceTimer, name);
        Str.Clear(cm.Core.CurrentSequenceBench);
        f.WriteTo(cm.Core.CurrentSequenceBench, "%S", name);
        body(cm);
        var cs = f.Time.StopStopwatch(st);
        if (cs > 0) f.Log(".... %s() took %dcs\n", routine, cs);
    }

    private static CountingData Data(CompilerModule cm, InferenceSubject? subj) =>
        (CountingData)subj!.AdditionalDataForFeatures[cm.Core.CountingFeature!.AllocationId]!;

    public static int CountingNewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        subj!.AdditionalDataForFeatures[cm.Core.CountingFeature!.AllocationId] = NewData(cm, subj);
        return 0;
    }

    public static CountingData NewData(CompilerModule cm, InferenceSubject? subj)
    {
        var cd = cm.Foundation.Memory.Create<CountingData>();
        cd.IKCountProp = null;
        cd.NextInIKSequenceProp = null;
        cd.HasInstances = 0;
        return cd;
    }

    public static InterName? IKCountProperty(CompilerModule cm, Kind? K)
    {
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
        {
            var subj = KindSubjects.FromKind(cm, K);
            var P = Data(cm, subj).IKCountProp;
            if (P is not null) return RTProperties.Iname(cm, P);
        }
        return null;
    }

    private static ref int InstanceCount(CompilerModule cm, Instance I, Kind? K) =>
        ref cm.Runtime.KindInstanceCounts![I.AllocationId * cm.Runtime.MaxKindInstanceCount +
            KindsBehaviour.GetRangeNumber(K)];

    public static void CalculateIKCounts(CompilerModule cm)
    {
        var rt = cm.Runtime;
        rt.MaxKindInstanceCount = cm.Foundation.Memory.NumberCreated<InferenceSubject>();
        rt.KindInstanceCounts = new int[rt.MaxKindInstanceCount * rt.MaxKindInstanceCount];

        foreach (var K in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                foreach (var I in InstancesOf(cm, cm.Kinds.KObject))
                    InstanceCount(cm, I, K) = -1;
        foreach (var K in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            {
                var ixCount = 0;
                foreach (var I in InstancesOf(cm, K))
                    InstanceCount(cm, I, K) = ixCount++;
            }
    }

    /// <summary>Upstream's <c>LOOP_OVER_INSTANCES</c>.</summary>
    private static IEnumerable<Instance> InstancesOf(CompilerModule cm, Kind? K)
    {
        foreach (var I in cm.Foundation.Memory.LoopOver<Instance>())
            if (Instances.OfKind(cm, I, K) != 0)
                yield return I;
    }

    public static int IKCount(CompilerModule cm, Instance? I, Kind? K)
    {
        if (cm.Runtime.KindInstanceCounts is null) InternalErrorException.Raise("instance counts not available", "inform7/runtime-module/Chapter 2/Instance Counting.w", 115);
        if (K is null) InternalErrorException.Raise("instance counts available only for objects", "inform7/runtime-module/Chapter 2/Instance Counting.w", 116);
        return InstanceCount(cm, I!, K);
    }

    public static Instance? NextInIKSequence(CompilerModule cm, Instance? I, Kind? k)
    {
        if (k is null) return null;
        var resuming = true;
        if (I is null) { I = cm.Knowledge.FirstInstanceInList; resuming = false; }
        while (I is not null)
        {
            if (resuming) I = cm.Knowledge.NextInstanceInCurrentList![I.AllocationId];
            resuming = true;
            if (I is null) break;
            if (InferenceSubjects.AliasedButDiverted(cm, Instances.AsSubject(cm, I)) != 0)
                continue;
            if (Instances.OfKind(cm, I, k) != 0) return I;
        }
        return null;
    }

    public static void DefineIKSequenceStartConstants(CompilerModule cm)
    {
        foreach (var K in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            {
                var iname = RTKindConstructors.FirstInstanceIname(cm, K);
                var next = NextInIKSequence(cm, null, K);
                if (next is not null)
                    Emit.InameConstant(cm, iname, cm.Kinds.KObject, RTInstances.ValueIname(cm, next));
                else
                    Emit.InameConstant(cm, iname, cm.Kinds.KObject, null);
            }
    }

    public static int KDCount(CompilerModule cm, Kind? K)
    {
        var c = 0;
        if (K is null) return 0;
        foreach (var IK in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, IK))
            {
                c++;
                if (Quiddity.Kinds.Kinds.Eq(IK, K)) return c;
            }
        return 0;
    }

    public static int CountingCompleteModel(CompilerModule cm, int stage)
    {
        if (stage == KnowledgeModule.WorldStageI)
        {
            var PVector = ValueProperties.NewNameless(cm, Str.Literal("vector"), cm.Kinds.KNumber);
            var zero = Rvalues.FromInt(cm, 0, Wordings.EmptyWording);
            foreach (var I in InstancesOf(cm, cm.Kinds.KObject))
                ValueProperties.Assert(cm, PVector, Instances.AsSubject(cm, I), zero, Certainty.CertainCe);
        }
        if (stage == KnowledgeModule.WorldStageV)
        {
            var PKDCount = ValueProperties.NewNameless(cm, Str.Literal("KD_Count"), cm.Kinds.KNumber);
            foreach (var K in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
                if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                {
                    var subj = KindSubjects.FromKind(cm, K);
                    var countIname = RTKindConstructors.BaseIKIname(cm, K);
                    Data(cm, subj).IKCountProp =
                        ValueProperties.NewNamelessUsing(cm, cm.Kinds.KNumber,
                            RTKindConstructors.KindPackage(cm, K), countIname);
                    var nextIname = RTKindConstructors.NextInstanceIname(cm, K);
                    Data(cm, subj).NextInIKSequenceProp =
                        ValueProperties.NewNamelessUsing(cm, cm.Kinds.KObject,
                            RTKindConstructors.KindPackage(cm, K), nextIname);
                }
            CalculateIKCounts(cm);
            foreach (var I in InstancesOf(cm, cm.Kinds.KObject))
            {
                var ic = KDCount(cm, Instances.ToKind(cm, I));
                var theCount = Rvalues.FromInt(cm, ic, Wordings.EmptyWording);
                ValueProperties.Assert(cm, PKDCount, Instances.AsSubject(cm, I), theCount, Certainty.CertainCe);

                for (var infs = KindSubjects.FromKind(cm, Instances.ToKind(cm, I));
                    infs is not null; infs = InferenceSubjects.NarrowestBroaderSubject(cm, infs))
                {
                    var K = KindSubjects.ToKind(cm, infs);
                    if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                    {
                        var subj = KindSubjects.FromKind(cm, K);
                        Data(cm, subj).HasInstances = 1;
                        var icK = InstanceCount(cm, I, K);
                        var countValue = Rvalues.FromInt(cm, icK, Wordings.EmptyWording);
                        ValueProperties.Assert(cm, Data(cm, subj).IKCountProp,
                            Instances.AsSubject(cm, I), countValue, Certainty.CertainCe);
                        var next = NextInIKSequence(cm, I, K);
                        var val = next is not null ?
                            Rvalues.FromInstance(cm, next) :
                            Rvalues.NewNothingObjectConstant(cm);
                        ValueProperties.Assert(cm, Data(cm, subj).NextInIKSequenceProp,
                            Instances.AsSubject(cm, I), val, Certainty.CertainCe);
                    }
                }
            }
        }
        return 0;
    }

    public static int OptimiseLoop(CompilerModule cm, I6Schema? sch, Kind? K)
    {
        if (!Features.IsActive(cm.Core.CountingFeature!)) return 0;
        var subj = KindSubjects.FromKind(cm, K);
        if (Data(cm, subj).HasInstances == 0)
        {
            Schemas.Modify(cm.Calculus, sch!, "for (*1=nothing: false: )");
        }
        else
        {
            var firstIname = RTKindConstructors.FirstInstanceIname(cm, K);
            var nextIname = RTKindConstructors.NextInstanceIname(cm, K);
            Schemas.Modify(cm.Calculus, sch!, "for (*1=%n: *1: *1=*1.%n)", firstIname, nextIname);
        }
        return 1;
    }
}
