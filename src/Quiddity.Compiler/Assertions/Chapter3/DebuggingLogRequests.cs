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
    private int DebuggingLogSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DebuggingLogSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] | AssertionsModule.OnlyDlr; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int DebuggingLogRequestC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.EverythingDlr; xp = null; break;
            case 1: x = AssertionsModule.NothingDlr; xp = null; break;
            case 2: x = AssertionsModule.PreformDlr; xp = rp[1]; break;
            case 3: x = AssertionsModule.SomethingDlr; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class SentencesDLRs
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/Debugging Log Requests.w";

    public static int IncludeInSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs) =>
        DlSMF(cm, task, V, NPs, 1);

    public static int OmitFromSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs) =>
        DlSMF(cm, task, V, NPs, 0);

    public static int DlSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs, int sense)
    {
        var SW = NPs is not null ? NPs[2] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.DebuggingLogSentenceObject, OW) != 0)
                {
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    SwitchDlMode(cm, V.Next, sense);
                    return 1;
                }
                return 0;
            case AssertionsModule.AllowInOptionsFileSmft:
                return 1;
        }
        return 0;
    }

    public static void SwitchDlMode(CompilerModule cm, ParseNode? PN, int sense)
    {
        if (Node.GetType(PN) == Diagrams.AndNt)
        {
            SwitchDlMode(cm, PN!.Down, sense);
            SwitchDlMode(cm, PN.Down!.Next, sense);
            return;
        }
        SetAspectFromText(cm, Node.GetText(PN), sense);
    }

    public static void SetAspectFromText(CompilerModule cm, Wording W, int newState)
    {
        var f = cm.Foundation;
        var nts = cm.Assertions.Nonterminals;
        f.LogIf(DebuggingLog.DebuggingLogInclusionsDA,
            "Set contents of debugging log: %W -> %s\n",
            W, newState != 0 ? "TRUE" : "FALSE");
        cm.Words.Preform.ParseNtAgainstWordRange(nts.DebuggingLogSentenceSubject, W);
        var mrr = cm.Words.Nonterminals.MostRecentResult;
        if ((mrr & AssertionsModule.OnlyDlr) != 0) f.DebuggingLog.SetAllAspects(newState == 0);
        if ((mrr & AssertionsModule.EverythingDlr) != 0) { f.DebuggingLog.SetAllAspects(newState != 0); return; }
        if ((mrr & AssertionsModule.NothingDlr) != 0) { f.DebuggingLog.SetAllAspects(1 - newState != 0); return; }
        if ((mrr & AssertionsModule.SomethingDlr) != 0)
        {
            var req = Str.New();
            f.WriteTo(req, "%W", nts.DebuggingLogRequest.GetRW(1));
            var rv = f.DebuggingLog.SetAspectFromCommandLine(req, false);
            if (rv) return;
        }
        if ((mrr & AssertionsModule.PreformDlr) != 0)
        {
            Instrumentation.Watch((Nonterminal)cm.Words.Nonterminals.MostRecentResultP!, newState != 0);
            return;
        }
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_UnknownDA", SourceFile, 96));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "In the sentence %1, you asked to include '%2' in the " +
            "debugging log, but there is no such debugging log topic.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }
}
