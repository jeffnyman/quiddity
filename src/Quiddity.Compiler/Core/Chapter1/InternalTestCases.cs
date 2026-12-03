// Ported from Inform 7, core module: Chapter 1/Internal Test Cases.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

/// <summary>Upstream's <c>internal_test_case</c>.</summary>
public sealed class InternalTestCase : Allocated
{
    public InternalTest? WhichMethod;
    public Wording TextSupplyingTheCase;
    public ParseNode? ItcDefinedAt;
}

/// <summary>Upstream's <c>internal_test</c>.</summary>
public sealed class InternalTest : Allocated
{
    public Wording TestName;
    public Action<CompilerModule, TextStream?, InternalTestCase?>? Perform;
    public int ViaLog;
    public int AtStage;
}

public sealed partial class CoreModule
{
    public const int SizeOfGrabBag = 11; // SIZE_OF_GRAB_BAG

    public Filename? InternalTestOutputFile; // internal_test_output_file
}

public static partial class InternalTests
{
    public static InternalTestCase? New(CompilerModule cm, InternalTest? it, Wording W) =>
        throw Seam.NotPorted("InternalTests__new");

    public static void MakeTestAvailable(CompilerModule cm, TextStream? name, Action<CompilerModule, TextStream?, InternalTestCase?>? perform, int log) =>
        throw Seam.NotPorted("InternalTests__make_test_available");

    public static void MakeLateTestAvailable(CompilerModule cm, TextStream? name, Action<CompilerModule, TextStream?, InternalTestCase?>? perform, int log) =>
        throw Seam.NotPorted("InternalTests__make_late_test_available");

    public static InternalTest? ByName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("InternalTests__by_name");

    public static void SetFile(CompilerModule cm, Filename? F) =>
        throw Seam.NotPorted("InternalTests__set_file");

    public static int Run(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("InternalTests__run");

    public static void Begin(CompilerModule cm) =>
        throw Seam.NotPorted("InternalTests__begin");

    public static void PerformDimensionsInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("InternalTests__perform_dimensions_internal_test");

    public static void PerformVerbInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("InternalTests__perform_verb_internal_test");

    public static void PerformAdjectiveInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("InternalTests__perform_adjective_internal_test");

    public static void PerformIngInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("InternalTests__perform_ing_internal_test");

    public static void PerformIndexInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("InternalTests__perform_index_internal_test");

    public static void PerformEPSMapInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("InternalTests__perform_EPS_map_internal_test");

    public static void PerformKindInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("InternalTests__perform_kind_internal_test");

    public static void LogPoset(CompilerModule cm, int n) =>
        throw Seam.NotPorted("InternalTests__log_poset");
}
