// Ported from Inform 7, core module: Chapter 2/Using Problems.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public const int CentredOutcomeImageStyle = 1; // CENTRED_OUTCOME_IMAGE_STYLE
    public const int SideOutcomeImageStyle = 2; // SIDE_OUTCOME_IMAGE_STYLE

    public int OutcomeImageStyle = 2 /* SIDE_OUTCOME_IMAGE_STYLE */; // outcome_image_style
}

public static partial class UsingProblems
{
    public static void ConsoleFormat(CompilerModule cm, ref int sigMode, ref int breakWidth, ref Filename? fallback) =>
        throw Seam.NotPorted("UsingProblems__console_format");

    public static void StartProblemsReport(CompilerModule cm, Filename? F, TextStream? P) =>
        throw Seam.NotPorted("UsingProblems__start_problems_report");

    public static void EndProblemsReport(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("UsingProblems__end_problems_report");

    public static void FinalReport(CompilerModule cm, int disasterStruck, int problemsCount) =>
        throw Seam.NotPorted("UsingProblems__final_report");

    public static void HtmlOutcomeFailed(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("UsingProblems__html_outcome_failed");

    public static void HtmlOutcomeImage(CompilerModule cm, TextStream? OUT, string? image, string? verdict) =>
        throw Seam.NotPorted("UsingProblems__html_outcome_image");

    public static void OutcomeImageTail(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("UsingProblems__outcome_image_tail");

    public static void AssertionProblem(CompilerModule cm, ParseNodeTree? T, Sigil sigil, string? message, string? explanation) =>
        throw Seam.NotPorted("UsingProblems__assertion_problem");

    public static void DiagnoseFurther(CompilerModule cm) =>
        throw Seam.NotPorted("UsingProblems__diagnose_further");
}
