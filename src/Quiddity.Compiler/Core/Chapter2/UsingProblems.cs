// Ported from Inform 7, core module: Chapter 2/Using Problems.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public const int CentredOutcomeImageStyle = 1; // CENTRED_OUTCOME_IMAGE_STYLE
    public const int SideOutcomeImageStyle = 2; // SIDE_OUTCOME_IMAGE_STYLE

    public int OutcomeImageStyle = 2 /* SIDE_OUTCOME_IMAGE_STYLE */; // outcome_image_style
}

public static partial class UsingProblems
{
    public static void ConsoleFormat(CompilerModule cm, ref int sigMode, ref int breakWidth, ref Filename? fallback)
    {
        if (MainMain.SilenceIsGolden(cm) != 0)
        {
            sigMode = 1;
            breakWidth = 10000000;
            if (cm.Core.Inform7Task is not null && cm.Core.Inform7Task.Project is not null)
                fallback = Projects.GetPrimarySource(cm.Core.Inform7Task.Project);
        }
    }

    /// <summary>
    /// Opens the problems report, as upstream's callback does with the stream it is
    /// given: here the stream is opened by <see cref="OpenProblemsReport"/>, and
    /// <paramref name="P"/> is the one it opened.
    /// </summary>
    public static void StartProblemsReport(CompilerModule cm, Filename? F, TextStream? P) =>
        cm.Html.InformPages.Header(P, Str.Literal("Translating the Source"), InstalledFiles.JavascriptForStandardPagesIres, null);

    /// <summary>The problems module's <c>StartProblemFile</c> hook: opens the file, then writes its header.</summary>
    public static TextStream? OpenProblemsReport(CompilerModule cm, Filename F)
    {
        var P = Streams.OpenToFile(cm.Foundation, F, TextEncoding.Utf8);
        if (P is null)
            Quiddity.Problems.Problems.FatalOnFile(cm.Problems, "Can't open problem log", F);
        StartProblemsReport(cm, F, P);
        return P;
    }

    public static void EndProblemsReport(CompilerModule cm, TextStream? OUT) => cm.Html.InformPages.Footer(OUT);

    public static void FinalReport(CompilerModule cm, int disasterStruck, int problemsCount)
    {
        var m = cm.Problems;
        var f = cm.Foundation;
        var totalWords = 0;

        if (problemsCount > 0)
        {
            if (m.ProblemsFileActive) ProblemBuffer.RedirectProblemStream(m, m.ProblemsFile);
            Pb.IssueProblemBegin(m, Task.SyntaxTree(cm), "*");
            if (disasterStruck != 0)
            {
                Sequence.Backtrace(cm);
                Pb.IssueProblemSegment(m,
                    "What has happened here is that one of the checks Inform carries " +
                    "out internally, to see if it is working properly, has failed. " +
                    "There must be a bug in this copy of Inform. It may be worth " +
                    "checking whether you have the current, up-to-date version. " +
                    "If so, please report this problem via www.inform7.com/bugs. %P" +
                    "As for fixing your source text to avoid this bug, the last thing " +
                    "you changed is probably the cause, if there is a simple cause. " +
                    "Your source text might in fact be wrong, and the problem might be " +
                    "occurring because Inform has failed to find a good way to say so. " +
                    "But even if your source text looks correct, there are " +
                    "probably rephrasings which would achieve the same effect.");
            }
            else
            {
                if (f.Errors.ProblemCount == 1)
                    Pb.IssueProblemSegment(m,
                        "Because of this problem, the source could not be translated " +
                        "into a working game. (Correct the source text to " +
                        "remove the difficulty and click on Go once again.)");
                else
                    Pb.IssueProblemSegment(m,
                        "Problems occurring in translation prevented the game " +
                        "from being properly created. (Correct the source text to " +
                        "remove these problems and click on Go once again.)");
                OutcomeImageTail(cm, m.ProblemsFile);

                var STATUS = ProgressBar.BeginOutcome(cm);
                if (STATUS is not null)
                {
                    f.WriteTo(STATUS, "Translation failed: %d problem%s found",
                        f.Errors.ProblemCount, f.Errors.ProblemCount == 1 ? "" : "s");
                    ProgressBar.EndOutcome(cm);
                }
            }
            Pb.IssueProblemEnd(m);
            if (m.ProblemsFileActive) ProblemBuffer.RedirectProblemStream(m, null);
        }
        else
        {
            int rooms = 0, things = 0;
            if (m.ProblemsFileActive && !Pb.WarningsOccurred(m))
                HtmlOutcomeImage(cm, m.ProblemsFile, "ni_succeeded", "Succeeded");
            Spatial.GetWorldSize(cm, ref rooms, ref things);
            Pb.QuoteNumber(m, 1, rooms);
            if (rooms == 1) Pb.QuoteText(m, 2, "room"); else Pb.QuoteText(m, 2, "rooms");
            Pb.QuoteNumber(m, 3, things);
            if (things == 1) Pb.QuoteText(m, 4, "thing"); else Pb.QuoteText(m, 4, "things");
            totalWords = TextFromFiles.TotalWordCount(f.Memory.First<SourceFile>());
            Pb.QuoteNumber(m, 5, totalWords);

            // Issue problem summary for a run without problems
            ProblemBuffer.RedirectProblemStream(m, m.ProblemsFile);
            if (Pb.WarningsOccurred(m))
            {
                Pb.IssueProblemBegin(m, Task.SyntaxTree(cm), "**");
                Pb.IssueProblemSegment(m,
                    "Although one or more warnings were issued, there were no problems " +
                    "serious enough to stop translation from going ahead.");
                Pb.IssueProblemEnd(m);
            }

            Pb.IssueProblemBegin(m, Task.SyntaxTree(cm), "**");
            Pb.IssueProblemSegment(m,
                "The %5-word source text has successfully been translated " +
                "into a world with %1 %2 and %3 %4, and the index has been " +
                "brought up to date.");
            Pb.IssueProblemEnd(m);
            OutcomeImageTail(cm, m.ProblemsFile);

            ProblemBuffer.RedirectProblemStream(m, f.StdOut);
            f.WriteTo(f.StdOut, "\n");
            Pb.IssueProblemBegin(m, Task.SyntaxTree(cm), "**");
            Pb.IssueProblemSegment(m,
                "The %5-word source text has successfully been translated. " +
                "There were %1 %2 and %3 %4.");
            Pb.IssueProblemEnd(m);
            Streams.Flush(f.StdOut);
            ProblemBuffer.RedirectProblemStream(m, null);

            ProgressBar.FinalStateOfProgressBar(cm);
            var OUT = ProgressBar.BeginOutcome(cm);
            if (OUT is not null)
            {
                f.WriteTo(OUT, "Translation succeeded: %d room%s, %d thing%s",
                    rooms, rooms == 1 ? "" : "s",
                    things, things == 1 ? "" : "s");
                ProgressBar.EndOutcome(cm);
            }
        }
    }

    public static void HtmlOutcomeFailed(CompilerModule cm, TextStream? OUT)
    {
        if (StandardProblems.InternalErrorsHaveOccurred(cm.Problems))
            HtmlOutcomeImage(cm, cm.Problems.ProblemsFile, "ni_failed_badly", "Failed");
        else
            HtmlOutcomeImage(cm, cm.Problems.ProblemsFile, "ni_failed", "Problems or Warnings");
    }

    public static void HtmlOutcomeImage(CompilerModule cm, TextStream? OUT, string? image, string? verdict)
    {
        var html = cm.Foundation.Html;
        var vn = "";
        var beFestive = true;
        if (!StandardProblems.InternalErrorsHaveOccurred(cm.Problems)) beFestive = false;
        if (beFestive)
        {
            switch (cm.Foundation.Time.CurrentFeast())
            {
                case Feast.Christmas: vn = "_2"; break;
                case Feast.Easter: vn = "_3"; break;
            }
            if (vn.Length > 0) cm.Core.OutcomeImageStyle = CoreModule.CentredOutcomeImageStyle;
        }
        StandardProblems.IssueProblemsBanner(cm.Problems, OUT, verdict!);
        switch (cm.Core.OutcomeImageStyle)
        {
            case CoreModule.CentredOutcomeImageStyle:
                html.Open(OUT, "p");
                html.Open(OUT, "center");
                html.TagWith(OUT, "img", "src=inform:/outcome_images/%s%s.png border=0", image, vn);
                html.Close(OUT, "center");
                html.Close(OUT, "p");
                break;
            case CoreModule.SideOutcomeImageStyle:
                html.BeginHtmlTable(OUT, null, true, 0, 4, 0, 0, 0);
                html.FirstHtmlColumn(OUT, 110);
                html.TagWith(OUT, "img",
                    "src=inform:/outcome_images/%s%s@2x.png border=1 width=100 height=100", image, vn);
                html.NextHtmlColumn(OUT, 0);
                break;
        }
        html.Comment(OUT, Str.Literal("HEADNOTE"));
        html.OpenWith(OUT, "p", "style=\"margin-top:0;\"");
        cm.Foundation.WriteTo(OUT, "(Each time <b>Go</b> or <b>Replay</b> is clicked, Inform tries to " +
            "translate the source text into a working story, and updates this report.)");
        html.Close(OUT, "p");
        html.Comment(OUT, Str.Literal("PROBLEMS BEGIN"));
    }

    public static void OutcomeImageTail(CompilerModule cm, TextStream? OUT)
    {
        var html = cm.Foundation.Html;
        if (cm.Problems.ProblemsFileActive)
            if (cm.Core.OutcomeImageStyle == CoreModule.SideOutcomeImageStyle)
            {
                html.Comment(OUT, Str.Literal("PROBLEMS END"));
                html.EndHtmlRow(OUT);
                html.EndHtmlTable(OUT);
                html.Comment(OUT, Str.Literal("FOOTNOTE"));
            }
    }

    public static void AssertionProblem(CompilerModule cm, ParseNodeTree? T, Sigil sigil, string? message, string? explanation)
    {
        var m = cm.Problems;
        var f = cm.Foundation;
        var RTW = Wordings.EmptyWording;
        ProblemSigils.ActOnSigil(m, sigil);
        var cs = cm.Syntax.CurrentSentence;
        if (cs is null || cs.Down is null || Node.GetType(cs.Down) != Diagrams.VerbNt)
        {
            f.Log("(Assertion error reverting to sentence error.)\n");
            StandardProblems.SentenceProblem(m, T, sigil, message!, explanation!);
            return;
        }

        f.Log("(Assertion error: looking for alternative verbs in <%W>.)\n", Node.GetText(cs));
        var AW = Wordings.TrimBothEnds(Node.GetText(cs));
        for (var i = Wordings.FirstWn(AW); i >= 0 && i <= Wordings.LastWn(AW); i++)
            if (i != Wordings.FirstWn(Node.GetText(cs.Down)) &&
                !cm.Words.Word.UnexpectedlyUpperCase(i))
            {
                var W = Wordings.From(Node.GetText(cs), i);
                var j = cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NonimperativeVerb, W);
                if (j > 0) RTW = Wordings.New(i, j);
            }
        Pb.QuoteSource(m, 1, cs);
        Pb.QuoteText(m, 2, message);
        Pb.QuoteText(m, 3, explanation);
        Pb.IssueProblemBegin(m, T, explanation);
        Pb.IssueProblemSegment(m, "You wrote %1: %Sagain, %2.%Lbut %2, %3");
        if (Wordings.Nonempty(RTW))
        {
            Pb.QuoteWording(m, 4, Node.GetText(cs.Down));
            Pb.QuoteWording(m, 5, RTW);
            Pb.IssueProblemSegment(m,
                " %P(It may help to know that I am reading the primary verb here " +
                "as '%4', not '%5'.)");
        }
        DiagnoseFurther(cm);
        Pb.IssueProblemEnd(m);
    }

    public static void DiagnoseFurther(CompilerModule cm)
    {
        var cs = cm.Syntax.CurrentSentence;
        if (cs is null) return;
        if (Wordings.Empty(Node.GetText(cs))) return;
        var sqc = 0;
        var W = Node.GetText(cs);
        for (var i = Wordings.FirstWn(W); i >= 0 && i <= Wordings.LastWn(W); i++)
            sqc += cm.Words.Word.SinglyQuoted(i);
        if (sqc >= 2)
            Pb.IssueProblemSegment(cm.Problems,
                " %P(I notice what look like single quotation marks in this " +
                "sentence. If you meant to write some quoted text, it needs to " +
                "be in double quotes, \"like this\" and not 'like this'.)");

        var csp = ControlStructures.Detect(cm.Supervisor, Node.GetText(cs));
        if (csp is not null)
            Pb.IssueProblemSegment(cm.Problems,
                " %P(The way this sentence starts makes me think it might have been " +
                "intended as part of a rule rather than being a statement about the " +
                "the way things are at the beginning of play. For example, 'If the " +
                "player is in the Penalty Zone, say \"An alarm sounds.\" is not " +
                "allowed: it has to be put in the form of a rule showing Inform " +
                "what circumstances apply - for example 'Every turn: if the player is " +
                "in the Penalty Zone, say \"An alarm sounds.\")");
    }
}
