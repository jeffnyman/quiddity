// Ported from Inform 7, knowledge module: Chapter 4/Kind Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public InferenceSubjectFamily? KindsFamily; // kinds_family
}

public static partial class KindSubjects
{
    public static InferenceSubjectFamily? Family(CompilerModule cm) =>
        throw Seam.NotPorted("KindSubjects__family");

    public static InferenceSubject? New(CompilerModule cm, KindConstructor? con) =>
        throw Seam.NotPorted("KindSubjects__new");

    public static InferenceSubject? FromKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("KindSubjects__from_kind");

    public static Kind? ToKind(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("KindSubjects__to_kind");

    public static Kind? ToNonobjectKind(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("KindSubjects__to_nonobject_kind");

    public static void Renew(CompilerModule cm, Kind? K, Kind? super, Wording W) =>
        throw Seam.NotPorted("KindSubjects__renew");

    public static int HasProperties(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("KindSubjects__has_properties");

    public static void NewPermissionGranted(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? from, PropertyPermission? pp) =>
        throw Seam.NotPorted("KindSubjects__new_permission_granted");

    public static void MakeAdjConstDomain(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs, Instance? I, Property? prn) =>
        throw Seam.NotPorted("KindSubjects__make_adj_const_domain");

    public static void GetNameText(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W) =>
        throw Seam.NotPorted("KindSubjects__get_name_text");

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        throw Seam.NotPorted("KindSubjects__certainty");

    public static Kind? Super(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("KindSubjects__super");

    public static void MoveWithin(CompilerModule cm, Kind? sub, Kind? super) =>
        throw Seam.NotPorted("KindSubjects__move_within");

    public static int AllowSometimes(CompilerModule cm, Kind? from) =>
        throw Seam.NotPorted("KindSubjects__allow_sometimes");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? K, Kind? super, TextStream? d, Wording W) =>
        throw Seam.NotPorted("KindSubjects__new_base_kind_notify");

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super) =>
        throw Seam.NotPorted("KindSubjects__set_subkind_notify");
}
