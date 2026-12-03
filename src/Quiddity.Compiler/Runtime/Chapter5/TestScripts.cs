// Ported from Inform 7, runtime module: Chapter 5/Test Scripts.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>test_scenario_compilation_data</c>.</summary>
public sealed class TestScenarioCompilationData
{
    public PackageRequest? TsPackage;
    public InterName? TextIname;
    public InterName? ReqIname;
}

public static partial class RTTestCommand
{
    public static TestScenarioCompilationData? NewCompilationData(CompilerModule cm, TestScenario? test) =>
        throw Seam.NotPorted("RTTestCommand__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, TestScenario? test) =>
        throw Seam.NotPorted("RTTestCommand__package");

    public static InterName? TextIname(CompilerModule cm, TestScenario? test) =>
        throw Seam.NotPorted("RTTestCommand__text_iname");

    public static InterName? ReqIname(CompilerModule cm, TestScenario? test) =>
        throw Seam.NotPorted("RTTestCommand__req_iname");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTTestCommand__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTTestCommand__compilation_agent");
}
