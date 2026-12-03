// Ported from Inform 7, knowledge module: Chapter 1/Assert Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public int AssertRecursionDepth; // assert_recursion_depth
    public int PrevailingMood = 0 /* UNKNOWN_CE */; // prevailing_mood
    public InferenceSubject?[]? CurrentInterpretationAsInfs; // current_interpretation_as_infs
    public ParseNode?[]? CurrentInterpretationAsSpec; // current_interpretation_as_spec
    public ParseNode? LastCouldntAssertAt; // last_couldnt_assert_at
}

public static partial class Assert
{
    public static void True(CompilerModule cm, PcalcProp? prop, int certitude) =>
        throw Seam.NotPorted("Assert__true");

    public static void TrueAbout(CompilerModule cm, PcalcProp? prop, InferenceSubject? infs, int certitude) =>
        throw Seam.NotPorted("Assert__true_about");

    public static void Inner(CompilerModule cm, PcalcProp? prop, InferenceSubject? subject, int certainty) =>
        throw Seam.NotPorted("Assert__inner");

    public static void InnerSlated(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Assert__inner_slated");

    public static void CautiouslySetKind(CompilerModule cm, InferenceSubject? inst, Kind? k) =>
        throw Seam.NotPorted("Assert__cautiously_set_kind");

    public static ParseNode? SpecOfTerm(CompilerModule cm, PcalcTerm pt) =>
        throw Seam.NotPorted("Assert__spec_of_term");

    public static InferenceSubject? SubjectOfTerm(CompilerModule cm, PcalcTerm pt) =>
        throw Seam.NotPorted("Assert__subject_of_term");

    public static int TestableAtCompileTime(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Assert__testable_at_compile_time");

    public static int TestAtCompileTime(CompilerModule cm, PcalcProp? prop, InferenceSubject? about) =>
        throw Seam.NotPorted("Assert__test_at_compile_time");

    public static void IssueCouldntProblem(CompilerModule cm, Adjective? aph, int parity) =>
        throw Seam.NotPorted("Assert__issue_couldnt_problem");
}
