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
    public static TestScenario? NewScenario(CompilerModule cm, Wording XW) =>
        throw Seam.NotPorted("TestCommand__new_scenario");

    public static void AddLocationToScenario(CompilerModule cm, TestScenario? test, Instance? I) =>
        throw Seam.NotPorted("TestCommand__add_location_to_scenario");

    public static void AddPossessionToScenario(CompilerModule cm, TestScenario? test, Instance? I) =>
        throw Seam.NotPorted("TestCommand__add_possession_to_scenario");

    public static void AddScriptToScenario(CompilerModule cm, TestScenario? test, WideText p) =>
        throw Seam.NotPorted("TestCommand__add_script_to_scenario");
}
