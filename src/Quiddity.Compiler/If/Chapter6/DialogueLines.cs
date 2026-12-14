// Ported from Inform 7, if module: Chapter 6/Dialogue Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>dialogue_line</c>.</summary>
public sealed class DialogueLine : Allocated
{
    public Wording LineName;
    public Instance? AsInstance;
    public ParseNode? LineAt;
    public int Narration;
    public int Elaborated;
    public int WithoutSpeaking;
    public Wording SpeakerText;
    public int SpeakerIsPlayer;
    public ParseNode? SpeakerDescription;
    public Wording InterlocutorText;
    public int InterlocutorIsPlayer;
    public ParseNode? InterlocutorDescription;
    public Wording SpeechText;
    public List<ParseNode>? Mentioning;
    public PerformanceStyle? HowPerformed;
    public DialogueNode? AsNode;
    public DialogueLineCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int LineNameDlc = 1; // LINE_NAME_DLC
    public const int MentioningDlc = 2; // MENTIONING_DLC
    public const int IfDlc = 3; // IF_DLC
    public const int UnlessDlc = 4; // UNLESS_DLC
    public const int BeforeDlc = 5; // BEFORE_DLC
    public const int AfterDlc = 6; // AFTER_DLC
    public const int NowDlc = 7; // NOW_DLC
    public const int ToDlc = 8; // TO_DLC
    public const int WithoutSpeakingDlc = 9; // WITHOUT_SPEAKING_DLC
    public const int StyleDlc = 10; // STYLE_DLC
    public const int NoDefinedDlcValues = 10; // NO_DEFINED_DLC_VALUES
}

public sealed partial class IFNonterminals
{
    private int DialogueIsNarrationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DialogueLineClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IFModule.LineNameDlc; break;
            case 1: x = IFModule.MentioningDlc; break;
            case 2: x = IFModule.IfDlc; break;
            case 3: x = IFModule.UnlessDlc; break;
            case 4: x = IFModule.BeforeDlc; break;
            case 5: x = IFModule.AfterDlc; break;
            case 6: x = IFModule.ToDlc; break;
            case 7: x = IFModule.NowDlc; break;
            case 8: x = IFModule.WithoutSpeakingDlc; break;
            case 9: x = IFModule.StyleDlc; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SpeakerDescriptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = null; break;
            case 1: x = 1; xp = null; break;
            case 2: x = 0; xp = rp[1]; break;
            case 3: x = 2; xp = rp[1]; break; // NOT_APPLICABLE
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class DialogueLines
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 6/Dialogue Lines.w", line);

    public static DialogueLine? New(CompilerModule cm, ParseNode? PN)
    {
        var m = cm.If;
        var f = cm.Foundation;
        var nts = m.Nonterminals;
        var L = Annotations.ReadInt(PN, Annotations.DialogueLevelAnnot);
        if (L < 0) L = 0;
        var dl = f.Memory.Create<DialogueLine>();
        // Initialise the line
        dl.LineName = Wordings.EmptyWording;
        dl.LineAt = PN;
        dl.Narration = 0;
        dl.Elaborated = 0;
        dl.SpeakerText = Wordings.EmptyWording;
        dl.SpeakerIsPlayer = 0;
        dl.InterlocutorText = Wordings.EmptyWording;
        dl.InterlocutorIsPlayer = 0;
        dl.SpeakerDescription = null;
        dl.WithoutSpeaking = 0;
        dl.CompilationData = RTDialogueLines.New(cm, PN, dl)!;
        dl.SpeechText = Wordings.EmptyWording;
        dl.Mentioning = new List<ParseNode>();
        dl.HowPerformed = null;
        dl.InterlocutorDescription = null;

        // Parse the clauses just enough to classify them
        for (var clause = PN!.Down; clause is not null; clause = clause.Next)
        {
            var CW = Node.GetText(clause);
            if (Node.Is(clause, NodeType.DialogueClauseNt))
            {
                cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueLineClause, CW);
                Annotations.WriteInt(clause, CoreModule.DialogueLineClauseAnnot, cm.Words.Nonterminals.MostRecentResult);
                if (cm.Words.Nonterminals.MostRecentResult == IFModule.ToDlc)
                {
                    dl.InterlocutorText = nts.DialogueLineClause.GetRW(1);
                }
            }
            else if (Node.Is(clause, NodeType.DialogueSpeakerNt))
            {
                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueIsNarration, CW) != 0)
                    dl.Narration = 1;
                else
                    dl.SpeakerText = CW;
            }
            else if (Node.Is(clause, NodeType.DialogueSpeechNt))
            {
                dl.SpeechText = CW;
            }
            else InternalErrorException.Raise("damaged DIALOGUE_LINE_NT subtree", "inform7/if-module/Chapter 6/Dialogue Lines.w", 93);
        }
        // Decide whether the line is elaborated
        {
            var wn = Wordings.FirstWn(dl.SpeechText);
            if (wn >= 0)
            {
                var quoteMarks = 0;
                var p = cm.Words.Lexer.WordText(wn);
                for (var i = 0; p[i] != 0; i++)
                    if (p[i] == '\'' &&
                        (i <= 1 || p[i + 1] == '"' ||
                            Characters.IsWhitespace(p[i + 1]) || Characters.IsWhitespace(p[i - 1])))
                        quoteMarks++;
                if (quoteMarks >= 2) dl.Elaborated = 1;
            }
            if (dl.Narration != 0) dl.Elaborated = 0;
        }
        // Look through the clauses for a name
        {
            var dialogueLineNameCount = 0;
            for (var clause = PN.Down; clause is not null; clause = clause.Next)
            {
                var CW = Node.GetText(clause);
                switch (Annotations.ReadInt(clause, CoreModule.DialogueLineClauseAnnot))
                {
                    case IFModule.LineNameDlc:
                        {
                            cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueLineClause, CW);
                            var NW = nts.DialogueLineClause.GetRW(1);
                            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.Instance, NW) != 0)
                            {
                                var I = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
                                DialogueBeats.NonUniqueInstanceProblem(cm, I, m.KDialogueLine);
                            }
                            else
                            {
                                dl.LineName = NW;
                            }
                            dialogueLineNameCount++;
                            break;
                        }
                }
            }
            if (dialogueLineNameCount > 1)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_LineNamedTwice", 149),
                    "this dialogue line seems to be named more than once",
                    "which is not allowed. It can be anonymous, but otherwise can only have " +
                    "one name.");
        }
        dl.AsNode = DialogueNodes.AddToCurrentBeat(cm, L, dl, null);
        // Create the line as an instance of the kind dialogue line
        {
            if (m.KDialogueLine is null) InternalErrorException.Raise("DialogueKit has not created K_dialogue_line", "inform7/if-module/Chapter 6/Dialogue Lines.w", 189);
            var W = dl.LineName;
            if (Wordings.Empty(W))
            {
                var fauxName = Str.New();
                f.WriteTo(fauxName, "line-%d", dl.AllocationId + 1);
                W = cm.Words.Feeds.FeedText(fauxName);
            }
            var prop = PropositionsAbstract.ToCreateSomething(cm, m.KDialogueLine, W);
            Assert.True(cm, prop, Certainty.CertainCe);
            dl.AsInstance = Instances.Latest(cm);
        }
        return dl;
    }

    public static void WriteDlc(CompilerModule cm, TextStream? OUT, int c)
    {
        var f = cm.Foundation;
        switch (c)
        {
            case IFModule.LineNameDlc: f.WriteTo(OUT, "LINE_NAME"); break;
            case IFModule.IfDlc: f.WriteTo(OUT, "IF"); break;
            case IFModule.UnlessDlc: f.WriteTo(OUT, "UNLESS"); break;
            case IFModule.BeforeDlc: f.WriteTo(OUT, "BEFORE"); break;
            case IFModule.AfterDlc: f.WriteTo(OUT, "AFTER"); break;
            case IFModule.NowDlc: f.WriteTo(OUT, "NOW"); break;
            case IFModule.ToDlc: f.WriteTo(OUT, "TO"); break;
            case IFModule.WithoutSpeakingDlc: f.WriteTo(OUT, "WITHOUT_SPEAKING"); break;
            case IFModule.StyleDlc: f.WriteTo(OUT, "STYLE"); break;
            default: f.WriteTo(OUT, "?"); break;
        }
    }

    public static void DecideLineMentions(CompilerModule cm)
    {
        var m = cm.If;
        var nts = m.Nonterminals;
        var pm = cm.Problems;
        foreach (var dl in cm.Foundation.Memory.LoopOver<DialogueLine>())
        {
            cm.Syntax.CurrentSentence = dl.LineAt;
            for (var clause = dl.LineAt!.Down; clause is not null; clause = clause.Next)
            {
                if (Node.Is(clause, NodeType.DialogueClauseNt))
                {
                    var CW = Node.GetText(clause);
                    var c = Annotations.ReadInt(clause, CoreModule.DialogueLineClauseAnnot);
                    switch (c)
                    {
                        case IFModule.MentioningDlc:
                            {
                                cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueLineClause, CW);
                                var A = nts.DialogueLineClause.GetRW(1);
                                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, A);
                                var AL = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                                DialogueBeats.ParseTopic(cm, dl.Mentioning, AL, NodeType.DialogueLineNt);
                                break;
                            }
                        case IFModule.WithoutSpeakingDlc:
                            dl.WithoutSpeaking = 1;
                            break;
                        case IFModule.StyleDlc:
                            {
                                cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueLineClause, CW);
                                var A = nts.DialogueLineClause.GetRW(1);
                                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValueUncached, A) != 0)
                                {
                                    var val = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                                    if (Rvalues.IsCONSTANTConstruction(cm, val, cm.Kinds.ConProperty) != 0)
                                    {
                                        var prn = Rvalues.ToProperty(cm, val);
                                        if (Properties.IsEitherOr(cm, prn) != 0)
                                        {
                                            ApplyProperty(cm, dl, prn);
                                            break;
                                        }
                                    }
                                    if (Specifications.IsDescription(cm, val) != 0 || Node.Is(val, (uint)CoreModule.TestValueNt))
                                    {
                                        ApplyPropertyValue(cm, dl, val);
                                        break;
                                    }
                                }
                                dl.HowPerformed = PerformanceStyles.ParseStyle(cm, A);
                                break;
                            }
                    }
                }
            }
            if (dl.Narration == 0)
            {
                // Parse the speaker description
                {
                    var S = dl.SpeakerText;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(nts.SpeakerDescription, S) == 1)
                    {
                        if (cm.Words.Nonterminals.MostRecentResult == 1) dl.SpeakerIsPlayer = 1;
                        else
                        {
                            var desc = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            var K = Specifications.ToKind(cm, desc);
                            if (KindsBehaviour.IsObject(cm.Kinds, K))
                            {
                                dl.SpeakerDescription = desc;
                            }
                            else
                            {
                                cm.Foundation.Log("Speaker parsed as $T\n", desc);
                                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                Quiddity.Problems.Problems.QuoteWording(pm, 2, S);
                                CoreProblems.QuoteKind(cm, 3, K);
                                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                                    P("PM_LineSpeakerNonObject", 312));
                                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                    "The dialogue line %1 is apparently spoken by '%2', but that " +
                                    "seems to describe %3, not a person or some other object.");
                                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                            }
                        }
                    }
                    else
                    {
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(pm, 2, S);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_LineSpeakerUnknown", 322));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The dialogue line %1 is apparently spoken by '%2', but that " +
                            "isn't something I recognise as the name of a thing or person.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                }
                if (Wordings.Nonempty(dl.InterlocutorText))
                {
                    // Parse the interlocutor description
                    var S = dl.InterlocutorText;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(nts.SpeakerDescription, S) != 0)
                    {
                        if (cm.Words.Nonterminals.MostRecentResult == 1) dl.InterlocutorIsPlayer = 1;
                        else
                        {
                            var desc = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            var K = Specifications.ToKind(cm, desc);
                            if (KindsBehaviour.IsObject(cm.Kinds, K))
                            {
                                dl.InterlocutorDescription = desc;
                            }
                            else
                            {
                                cm.Foundation.Log("interlocutor parsed as $T\n", desc);
                                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                                Quiddity.Problems.Problems.QuoteWording(pm, 2, S);
                                CoreProblems.QuoteKind(cm, 3, K);
                                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_LineToNonObject", 343));
                                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                    "The dialogue line %1 is apparently spoken to '%2', but that " +
                                    "seems to describe %3, not a person or some other object.");
                                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                            }
                        }
                    }
                    else
                    {
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(pm, 2, S);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_LineToUnknown", 353));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The dialogue line %1 is apparently spoken to '%2', but that " +
                            "isn't something I recognise as the name of a thing or person.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                }
            }
            if (dl.HowPerformed is null) dl.HowPerformed = PerformanceStyles.Default(cm);
            if (dl.Elaborated != 0 && m.PElaborated is not null)
            {
                var subj = Instances.AsSubject(cm, dl.AsInstance);
                var prop = AdjectivalPredicates.NewAtomOnX(cm,
                    EitherOrProperties.AsAdjective(cm, m.PElaborated), 0);
                prop = Propositions.Concatenate(cm.Calculus,
                    PropositionsAbstract.PropToSetKind(cm, m.KDialogueLine), prop);
                Assert.TrueAbout(cm, prop, subj, Certainty.LikelyCe);
            }
        }
    }

    public static void ApplyProperty(CompilerModule cm, DialogueLine? dl, Property? prn)
    {
        var subj = Instances.AsSubject(cm, dl!.AsInstance);
        var prop = AdjectivalPredicates.NewAtomOnX(cm,
            EitherOrProperties.AsAdjective(cm, prn), 0);
        prop = Propositions.Concatenate(cm.Calculus,
            PropositionsAbstract.PropToSetKind(cm, cm.If.KDialogueLine), prop);
        Assert.TrueAbout(cm, prop, subj, Certainty.CertainCe);
    }

    public static void ApplyPropertyValue(CompilerModule cm, DialogueLine? dl, ParseNode? val)
    {
        var subj = Instances.AsSubject(cm, dl!.AsInstance);
        var prop = Descriptions.ToProposition(cm, val);
        if (prop is not null)
        {
            prop = Propositions.Concatenate(cm.Calculus,
                PropositionsAbstract.PropToSetKind(cm, cm.If.KDialogueLine), prop);
            Assert.TrueAbout(cm, prop, subj, Certainty.CertainCe);
        }
    }
}
