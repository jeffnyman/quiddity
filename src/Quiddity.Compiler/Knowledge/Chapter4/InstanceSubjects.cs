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
    public static InferenceSubjectFamily? Family(CompilerModule cm) =>
        throw Seam.NotPorted("InstanceSubjects__family");

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        throw Seam.NotPorted("InstanceSubjects__certainty");

    public static InferenceSubject? New(CompilerModule cm, Instance? I, Kind? K) =>
        throw Seam.NotPorted("InstanceSubjects__new");

    public static Instance? ToInstance(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InstanceSubjects__to_instance");

    public static Instance? ToObjectInstance(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("InstanceSubjects__to_object_instance");

    public static void GetName(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W) =>
        throw Seam.NotPorted("InstanceSubjects__get_name");

    public static void NewPermissionGranted(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? from, PropertyPermission? pp) =>
        throw Seam.NotPorted("InstanceSubjects__new_permission_granted");

    public static void MakeAdjConstDomain(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? S, Instance? I, Property? P) =>
        throw Seam.NotPorted("InstanceSubjects__make_adj_const_domain");
}
