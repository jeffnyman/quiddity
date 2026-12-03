// Ported from Inform 7, runtime module: Chapter 5/Test Scripts.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;

/// <summary>Upstream's <c>test_scenario_compilation_data</c>.</summary>
public sealed class TestScenarioCompilationData
{
    public PackageRequest? TsPackage;
    public InterName? TextIname;
    public InterName? ReqIname;
}

/// <summary>To compile the tests submodule (upstream's <c>RTTestCommand::</c>).</summary>
public static partial class RTTestCommand
{
    public static TestScenarioCompilationData? NewCompilationData(CompilerModule cm, TestScenario? test) =>
        new() { TsPackage = null, TextIname = null, ReqIname = null };

    public static PackageRequest? Package(CompilerModule cm, TestScenario? test)
    {
        test!.CompilationData.TsPackage ??=
            Hierarchy.LocalPackageTo(cm, TestsHap, test.SentenceTestDeclaredAt);
        return test.CompilationData.TsPackage;
    }

    public static InterName? TextIname(CompilerModule cm, TestScenario? test)
    {
        test!.CompilationData.TextIname ??= Hierarchy.MakeInameIn(cm, ScriptHl, Package(cm, test));
        return test.CompilationData.TextIname;
    }

    public static InterName? ReqIname(CompilerModule cm, TestScenario? test)
    {
        test!.CompilationData.ReqIname ??= Hierarchy.MakeInameIn(cm, RequirementsHl, Package(cm, test));
        return test.CompilationData.ReqIname;
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var test in cm.Foundation.Memory.LoopOver<TestScenario>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "test scenario '%W'", test.Name);
            Sequence.Queue(cm, CompilationAgent, test, desc);
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var test = (TestScenario)t!.Data!;
        Hierarchy.ApplyMetadataFromWording(cm, Package(cm, test), TestNameMdHl, test.Name);
        var l = 0;
        var p = test.TextOfScript;
        for (int i = 0, L = Str.Len(p); i < L; i++, l++)
            if (Str.IncludesWideStringAt(p, "[']", i))
                l -= 2;
        Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, test), TestLengthMdHl, (uint)l);

        PackagingState save;
        if (TargetVMs.Is16Bit(Task.Vm(cm)))
            save = EmitArrays.BeginByte(cm, TextIname(cm, test), cm.Kinds.KText);
        else
            save = EmitArrays.BeginWord(cm, TextIname(cm, test), cm.Kinds.KText);
        var tttext = Str.New();
        TranscodeText.FromStream(cm, tttext, test.TextOfScript,
            ValuesModule.CtExpandApostrophes + ValuesModule.CtRecogniseApostropheSubstitution);
        cm.Foundation.WriteTo(tttext, "||||");
        for (var i = 0; i < Str.Len(tttext); i++)
            EmitArrays.NumericEntry(cm, Str.GetAt(tttext, i));
        EmitArrays.End(cm, save);

        save = EmitArrays.BeginWord(cm, ReqIname(cm, test), cm.Kinds.KValue);
        if (test.Place is null) EmitArrays.NumericEntry(cm, 0);
        else EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, test.Place));
        for (var j = 0; j < test.NoPossessions; j++)
        {
            if (test.Possessions[j] is null) EmitArrays.NumericEntry(cm, 0);
            else EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, test.Possessions[j]));
        }
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
    }
}
