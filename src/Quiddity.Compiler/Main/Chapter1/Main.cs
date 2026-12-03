// Ported from Inform 7, main module: Chapter 1/Main.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Main;

public sealed partial class MainModule
{
    public const int InformTestingClsg = 5; // INFORM_TESTING_CLSG
    public const int CrashallClsw = 26; // CRASHALL_CLSW
    public const int DiagnosticsClsw = 27; // DIAGNOSTICS_CLSW
    public const int IndexClsw = 28; // INDEX_CLSW
    public const int ProblemsClsw = 29; // PROBLEMS_CLSW
    public const int CensusUpdateClsw = 30; // CENSUS_UPDATE_CLSW
    public const int ProgressClsw = 31; // PROGRESS_CLSW
    public const int RequireProblemClsw = 32; // REQUIRE_PROBLEM_CLSW
    public const int SigilsClsw = 33; // SIGILS_CLSW
    public const int TestOutputClsw = 34; // TEST_OUTPUT_CLSW
    public const int SilenceClsw = 35; // SILENCE_CLSW
    public const int CheckResourcesClsw = 36; // CHECK_RESOURCES_CLSW
    public const int InbuildVerboseClsw = 37; // INBUILD_VERBOSE_CLSW
    public const int InbuildVerbosityClsw = 38; // INBUILD_VERBOSITY_CLSW
    public const int LogToProjectClsw = 39; // LOG_TO_PROJECT_CLSW
    public const int NoDefinedClswValues = 40; // NO_DEFINED_CLSW_VALUES
    public const int NoDefinedClsgValues = 6; // NO_DEFINED_CLSG_VALUES

    public int SilenceIsGolden; // silence_is_golden
    public int IndexExplicitlySet; // index_explicitly_set
    public int ProblemsExplicitlySet; // problems_explicitly_set
    public Pathname? DiagnosticsPath; // diagnostics_path
    public TextStream? LogToProject; // log_to_project
}

public static partial class MainMain
{
    public static int Entry(CompilerModule cm, int argc, string[]? argv) =>
        throw Seam.NotPorted("main");

    public static int Deputy(CompilerModule cm, int argc, string[]? argv) =>
        throw Seam.NotPorted("Main__deputy");

    public static void WriteDiagnostics(CompilerModule cm, TextStream? leafname, Action<CompilerModule>? writeFn) =>
        throw Seam.NotPorted("Main__write_diagnostics");

    public static void LogTaskSyntaxTree(CompilerModule cm) =>
        throw Seam.NotPorted("Main__log_task_syntax_tree");

    public static void LogPreformSummary(CompilerModule cm) =>
        throw Seam.NotPorted("Main__log_preform_summary");

    public static void LogTaskSyntaxSummary(CompilerModule cm) =>
        throw Seam.NotPorted("Main__log_task_syntax_summary");

    public static int ReadCommandLine(CompilerModule cm, int argc, string[]? argv) =>
        throw Seam.NotPorted("Main__read_command_line");

    public static void Switch(CompilerModule cm, int id, int val, TextStream? arg, object? state) =>
        throw Seam.NotPorted("Main__switch");

    public static void Bareword(CompilerModule cm, int id, TextStream? opt, object? state) =>
        throw Seam.NotPorted("Main__bareword");

    public static int SilenceIsGolden(CompilerModule cm) =>
        throw Seam.NotPorted("Main__silence_is_golden");
}
