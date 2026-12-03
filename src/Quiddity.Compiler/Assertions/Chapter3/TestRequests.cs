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
    private const string TestRequestsW = "inform7/assertions-module/Chapter 3/Test Requests.w";

    private int TestSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = AssertionsModule.HeadlineIntt; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_UnknownInternalTest", TestRequestsW, 62),
                    "that's an internal test case which I don't know",
                    "so I am taking no action.");
                x = AssertionsModule.NoIntt;
                break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_TestQuoted", TestRequestsW, 68),
                    "test scenarios must have unquoted names",
                    "so 'test garden with ...' is allowed but not 'test \"garden\" with...'");
                x = AssertionsModule.NoIntt;
                break;
            case 4: x = AssertionsModule.ScenarioIntt; break;
            case 5:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_TestMultiWord", TestRequestsW, 74),
                    "test scenarios must have single-word names",
                    "so 'test garden with ...' is allowed but not 'test garden gate with...'");
                x = AssertionsModule.NoIntt;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int InternalTestCaseNameR(Wording w, ref int x, ref object? xp)
    {
        var it = InternalTests.ByName(Module!, w);
        if (it is not null)
        {
            x = AssertionsModule.TestIntt;
            xp = it;
            return 1;
        }
        return 0;
    }

    private int TestSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
            case 1:
                {
                    x = 1;
                    cm.Words.Word.Dequote(Wordings.FirstWn(w));
                    var p = cm.Words.Lexer.WordText(Wordings.FirstWn(w));
                    TestCommand.AddScriptToScenario(cm, cm.Assertions.TsBeingCreated, p);
                    break;
                }
            case 2:
                TestBadRequirementsProblem(cm);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static void TestBadRequirementsProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("PM_TestBadRequirements", TestRequestsW, 135),
            "I didn't recognise the requirements for this test scenario",
            "which should be 'test ... with ... in ...' or '... " +
            "holding ...'");

    private int TestCaseCircumstanceListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                x = 0;
                xp = null;
                return cm.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; break;
            case 2: x = 0; break;
            case 3:
                TestBadRequirementsProblem(cm);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TestCaseCircumstanceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                TestCommand.AddLocationToScenario(cm, cm.Assertions.TsBeingCreated, (Instance?)rp[1]);
                break;
            case 1:
                TestCommand.AddPossessionToScenario(cm, cm.Assertions.TsBeingCreated, (Instance?)rp[1]);
                break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_TestDoubleWith", TestRequestsW, 129),
                    "the second 'with' should be 'holding'",
                    "as in 'test frogs with \"get frogs\" holding net' rather than " +
                    "'test frogs with \"get frogs\" with net'.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class TestRequests
{
    public static int TestWithSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var O2W = NPs is not null ? NPs[2] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, O2W);
                V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                return 1;
            case AssertionsModule.Pass2Smft:
                {
                    // Create the new test request
                    var nts = cm.Assertions.Nonterminals;
                    var SP = Node.GetText(V!.Next);
                    var OP = Node.GetText(V.Next!.Next);
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.TestSentenceSubject, SP);
                    switch (cm.Words.Nonterminals.MostRecentResult)
                    {
                        case AssertionsModule.NoIntt: break;
                        case AssertionsModule.ScenarioIntt:
                            {
                                var XW = nts.TestSentenceSubject.GetRW(1);
                                cm.Assertions.TsBeingCreated = TestCommand.NewScenario(cm, XW);
                                cm.Words.Preform.ParseNtAgainstWordRange(nts.TestSentenceObject, OP);
                                break;
                            }
                        case AssertionsModule.HeadlineIntt: InternalTests.New(cm, null, OP); break;
                        default: InternalTests.New(cm, (InternalTest?)cm.Words.Nonterminals.MostRecentResultP, OP); break;
                    }
                    break;
                }
            case AssertionsModule.AllowInOptionsFileSmft:
                return 1;
        }
        return 0;
    }
}
