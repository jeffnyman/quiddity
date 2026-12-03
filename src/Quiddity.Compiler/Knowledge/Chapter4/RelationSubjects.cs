// Ported from Inform 7, knowledge module: Chapter 4/Relation Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public InferenceSubjectFamily? RelationsFamily; // relations_family
}

public static partial class RelationSubjects
{
    public static InferenceSubjectFamily? Family(CompilerModule cm) =>
        throw Seam.NotPorted("RelationSubjects__family");

    public static InferenceSubject? FromBp(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RelationSubjects__from_bp");

    public static InferenceSubject? New(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RelationSubjects__new");

    public static BinaryPredicate? ToBp(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("RelationSubjects__to_bp");

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        throw Seam.NotPorted("RelationSubjects__certainty");

    public static void GetName(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W) =>
        throw Seam.NotPorted("RelationSubjects__get_name");

    public static void CompleteModel(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs) =>
        throw Seam.NotPorted("RelationSubjects__complete_model");

    public static void CheckModel(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs) =>
        throw Seam.NotPorted("RelationSubjects__check_model");

    public static void CheckOtoORelation(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RelationSubjects__check_OtoO_relation");

    public static void CheckOtoVRelation(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("RelationSubjects__check_OtoV_relation");
}
