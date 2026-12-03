// Ported from Inform 7, knowledge module: Chapter 4/Instance Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public InferenceSubjectFamily? InstancesFamily; // instances_family
}

public static partial class InstanceSubjects
{
    public static InferenceSubjectFamily? Family(CompilerModule cm)
    {
        if (cm.Knowledge.InstancesFamily is null)
        {
            var f = InferenceSubjects.NewFamily(cm)!;
            cm.Knowledge.InstancesFamily = f;
            f.Methods!.Add(KnowledgeModule.GetDefaultCertaintyInfsMtid, (InfsGetDefaultCertaintyMethod)Certainty);
            f.Methods.Add(KnowledgeModule.GetNameTextInfsMtid, (InfsGetNameTextMethod)GetName);
            f.Methods.Add(KnowledgeModule.MakeAdjConstDomainInfsMtid, (InfsMakeAdjConstDomainMethod)MakeAdjConstDomain);
            f.Methods.Add(KnowledgeModule.NewPermissionGrantedInfsMtid, (InfsNewPermissionGrantedMethod)NewPermissionGranted);
            f.Methods.Add(KnowledgeModule.EmitAllInfsMtid, (InfsEmitAllMethod)RTInstances.CompileAll);
            f.Methods.Add(KnowledgeModule.EmitElementInfsMtid, (InfsEmitElementMethod)RTInstances.EmitElementOfCondition);
        }
        return cm.Knowledge.InstancesFamily;
    }

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        Linguistics.Certainty.CertainCe;

    public static InferenceSubject? New(CompilerModule cm, Instance? I, Kind? K) =>
        InferenceSubjects.New(cm, KindSubjects.FromKind(cm, K), Family(cm), I, null);

    public static Instance? ToInstance(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is not null && infs.InfsFamily == cm.Knowledge.InstancesFamily)
            return (Instance?)infs.Represents;
        return null;
    }

    public static Instance? ToObjectInstance(CompilerModule cm, InferenceSubject? infs)
    {
        var I = ToInstance(cm, infs);
        if (I is not null && KindsBehaviour.IsObject(cm.Kinds, Instances.ToKind(cm, I))) return I;
        return null;
    }

    public static void GetName(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W)
    {
        var I = ToInstance(cm, from);
        W = Instances.GetName(cm, I, 0);
    }

    public static void NewPermissionGranted(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? from, PropertyPermission? pp) =>
        RTPropertyPermissions.NewStorage(cm, pp);

    public static void MakeAdjConstDomain(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? S, Instance? I, Property? P) =>
        InstanceAdjectives.MakeAdjectival(cm, I, P, null, ToInstance(cm, S));
}
