// Ported from Inform 7, if module: Chapter 5/Test Scripts.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>test_scenario</c>.</summary>
public sealed class TestScenario : Allocated
{
    public Wording Name;
    public TextStream? TextOfScript;
    public Instance? Place;
    public int NoPossessions;
    public Instance?[] Possessions = new Instance?[16];
    public ParseNode? SentenceTestDeclaredAt;
    public TestScenarioCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int MaxLengthOfCommand = 100; // MAX_LENGTH_OF_COMMAND
    public const int MaxPossessionsPerScenario = 16; // MAX_POSSESSIONS_PER_SCENARIO
}

public static partial class TestCommand
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Test Scripts.w", line);

    public static TestScenario? NewScenario(CompilerModule cm, Wording XW)
    {
        var pm = cm.Problems;
        foreach (var t in cm.Foundation.Memory.LoopOver<TestScenario>())
        {
            if (cm.Words.Wordings.Match(XW, t.Name))
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, t.SentenceTestDeclaredAt);
                Quiddity.Problems.Problems.QuoteSource(pm, 2, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_TestDuplicate", 42));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "Two test scripts have been set up with the same name: %1 and %2.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return t;
            }
        }
        var test = cm.Foundation.Memory.Create<TestScenario>();
        test.Name = XW;
        test.SentenceTestDeclaredAt = cm.Syntax.CurrentSentence;
        test.Place = null;
        test.NoPossessions = 0;
        test.TextOfScript = Str.New();
        test.CompilationData = RTTestCommand.NewCompilationData(cm, test)!;
        return test;
    }

    public static void AddLocationToScenario(CompilerModule cm, TestScenario? test, Instance? I) => test!.Place = I;

    public static void AddPossessionToScenario(CompilerModule cm, TestScenario? test, Instance? I)
    {
        if (test!.NoPossessions >= IFModule.MaxPossessionsPerScenario)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_TooManyRequirements", 60),
                "There are too many requirements for this test scenario",
                "so the player will have to hold a little less.");
        else
            test.Possessions[test.NoPossessions++] = I;
    }

    public static void AddScriptToScenario(CompilerModule cm, TestScenario? test, WideText p)
    {
        var individualCommand = Str.New();
        Str.Clear(test!.TextOfScript);
        for (var i = 0; p[i] != 0; i++)
        {
            var c = Characters.ToLower(p[i]);
            if (c == ' ')
            {
                if (Str.Len(individualCommand) == 0) continue;
                int l;
                for (l = i + 1; p[l] != 0; l++) if (p[l] != ' ') break;
                if (p[l] == '/' || p[l] == 0) continue;
            }

            if (c == '/')
            {
                if (!CheckCommand(cm, individualCommand)) return;
                Str.Clear(individualCommand);
            }
            else
            {
                Streams.PutC(c, individualCommand);
            }
            Streams.PutC(c, test.TextOfScript);
        }
        if (Str.Len(individualCommand) > 0)
            if (!CheckCommand(cm, individualCommand)) return;
        var L = Str.Len(test.TextOfScript);
        if (Str.GetAt(test.TextOfScript, L - 1) == '/')
            Str.PutAt(test.TextOfScript, L - 1, ' ');
    }

    // Upstream's paragraph "Check the individual command": false where it returns.
    private static bool CheckCommand(CompilerModule cm, TextStream individualCommand)
    {
        if (Str.EqWideString(individualCommand, "undo"))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TestContainsUndo", 97),
                "this test script contains an UNDO command",
                "which the story file has no way to automate the running of. " +
                "(An UNDO is such a complete reversion to the previous state " +
                "that it would necessarily lose where it had got to in the " +
                "script, and might even go round in circles indefinitely.)");
            return false;
        }
        if (Str.Len(individualCommand) > IFModule.MaxLengthOfCommand)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TestCommandTooLong", 106),
                "this test script contains a command which is too long",
                "and cannot be fed into Inform for automatic testing. " +
                "(The format for a test script is a sequence of commands, " +
                "divided up by slashes '/': maybe you forgot these divisions?)");
            return false;
        }
        return true;
    }
}
