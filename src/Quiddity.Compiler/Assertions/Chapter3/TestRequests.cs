// Ported from Inform 7, assertions module: Chapter 3/Test Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int NoIntt = 0; // NO_INTT
    public const int HeadlineIntt = 1; // HEADLINE_INTT
    public const int ScenarioIntt = 2; // SCENARIO_INTT
    public const int TestIntt = 3; // TEST_INTT
    public const int NoDefinedInttValues = 4; // NO_DEFINED_INTT_VALUES

    public TestScenario? TsBeingCreated; // ts_being_created
}

public sealed partial class AssertionsNonterminals
{
    private int TestSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("test_sentence_subject_NTMC");

    private int InternalTestCaseNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("internal_test_case_name_NTMR");

    private int TestSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("test_sentence_object_NTMC");

    private int TestCaseCircumstanceListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("test_case_circumstance_list_NTMC");

    private int TestCaseCircumstanceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("test_case_circumstance_NTMC");
}

public static partial class TestRequests
{
    public static int TestWithSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("TestRequests__test_with_SMF");
}
