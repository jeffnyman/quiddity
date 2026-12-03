// Ported from Inform 7, assertions module: Chapter 3/Debugging Log Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int OnlyDlr = 1; // ONLY_DLR
    public const int EverythingDlr = 2; // EVERYTHING_DLR
    public const int NothingDlr = 4; // NOTHING_DLR
    public const int SomethingDlr = 8; // SOMETHING_DLR
    public const int PreformDlr = 16; // PREFORM_DLR
}

public sealed partial class AssertionsNonterminals
{
    private int DebuggingLogSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("debugging_log_sentence_object_NTMC");

    private int DebuggingLogSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("debugging_log_sentence_subject_NTMC");

    private int DebuggingLogRequestC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("debugging_log_request_NTMC");
}

public static partial class SentencesDLRs
{
    public static int IncludeInSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Sentences__DLRs__include_in_SMF");

    public static int OmitFromSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Sentences__DLRs__omit_from_SMF");

    public static int DlSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs, int sense) =>
        throw Seam.NotPorted("Sentences__DLRs__dl_SMF");

    public static void SwitchDlMode(CompilerModule cm, ParseNode? PN, int sense) =>
        throw Seam.NotPorted("Sentences__DLRs__switch_dl_mode");

    public static void SetAspectFromText(CompilerModule cm, Wording W, int newState) =>
        throw Seam.NotPorted("Sentences__DLRs__set_aspect_from_text");
}
