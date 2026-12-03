// Ported from Inform 7, knowledge module: Chapter 4/Variable Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public InferenceSubjectFamily? NlvFamily; // nlv_family
}

public static partial class VariableSubjects
{
    public static InferenceSubjectFamily? Family(CompilerModule cm) =>
        throw Seam.NotPorted("VariableSubjects__family");

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        throw Seam.NotPorted("VariableSubjects__certainty");

    public static NonlocalVariable? ToVariable(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("VariableSubjects__to_variable");

    public static InferenceSubject? New(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("VariableSubjects__new");

    public static void GetName(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W) =>
        throw Seam.NotPorted("VariableSubjects__get_name");

    public static Inference? GetInitialValueInference(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("VariableSubjects__get_initial_value_inference");

    public static ParseNode? GetInitialValue(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("VariableSubjects__get_initial_value");

    public static ParseNode? OriginOfInitialValue(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("VariableSubjects__origin_of_initial_value");

    public static int HasInitialValueSet(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("VariableSubjects__has_initial_value_set");

    public static int TypecheckInitialValue(CompilerModule cm, NonlocalVariable? nlv, ParseNode? val, int modelCheckingStage) =>
        throw Seam.NotPorted("VariableSubjects__typecheck_initial_value");

    public static void CheckModel(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs) =>
        throw Seam.NotPorted("VariableSubjects__check_model");
}
