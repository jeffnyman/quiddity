// Ported from Inform 7, core module: Chapter 2/Problems With Source Text.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public TextStream? NotifiedKitName; // notified_kit_name
    public TextStream? NotifiedArchitectureName; // notified_architecture_name
    public int GeneralKitNoticeIssued; // general_kit_notice_issued
    public int TriggerKitNotice; // trigger_kit_notice
}

public static partial class SourceProblems
{
    public static void IssueProblemsArising(CompilerModule cm, InbuildCopy? C) =>
        throw Seam.NotPorted("SourceProblems__issue_problems_arising");

    public static void QuoteGenre(CompilerModule cm, int N, CopyError? CE) =>
        throw Seam.NotPorted("SourceProblems__quote_genre");

    public static void InterSchemaErrors(CompilerModule cm, InterSchema? sch) =>
        throw Seam.NotPorted("SourceProblems__inter_schema_errors");

    public static void KitNotification(CompilerModule cm, TextStream? kitName, TextStream? architectureName) =>
        throw Seam.NotPorted("SourceProblems__kit_notification");

    public static void I6LevelError(CompilerModule cm, string? message, TextStream? quote, TextProvenance at) =>
        throw Seam.NotPorted("SourceProblems__I6_level_error");
}
