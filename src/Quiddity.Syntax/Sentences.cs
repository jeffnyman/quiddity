// Ported from Inform 7, syntax module: Chapter 3/Sentences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Syntax;

/// <summary>
/// The state of the finite state machine which breaks text into sentences (upstream's
/// <c>syntax_fsm_state</c>). Upstream keeps one, through the global <c>sfsm</c>, which
/// Preform grammar of higher modules also reads and writes; here it is
/// <see cref="SyntaxModule.Sfsm"/>.
/// </summary>
public sealed class SyntaxFsmState
{
    /// <summary>The source file being read from.</summary>
    public SourceFile? Sf;

    /// <summary>One of the <c>*ExtensionPos</c> values of <see cref="Sentences"/>: where we are in an extension.</summary>
    public int ExtPos;

    public int SkippingMaterialAtLevel;

    public int MainSourceStartWn;

    /// <summary>The node type of a structural sentence, set by the client's <c>&lt;structural-sentence&gt;</c>.</summary>
    public uint Nt;

    public bool InsideRuleMode;

    public bool InsideTableMode;

    public bool InsideDialogueMode;

    public Wording InsideDialogueModeDuring;

    /// <summary>The problem reference (upstream's <c>PROBLEM_REF_SYNTAX_TYPE *</c>: an <c>inbuild_copy</c>).</summary>
    public object? Ref;

    /// <summary>The project reference (upstream's <c>PROJECT_REF_SYNTAX_TYPE *</c>: an <c>inform_project</c>).</summary>
    public object? ProjectRef;
}

/// <summary>
/// Breaking up the stream of words produced by the lexer into sentences, and joining
/// each to the syntax tree (upstream's <c>Sentences::</c>).
/// </summary>
public static class Sentences
{
    public const int NoExtensionPos = 0;
    public const int BeforeBeginsExtensionPos = 1;
    public const int MiddleExtensionPos = 2;
    public const int AfterEndsExtensionPos = 3;
    public const int PastCaringExtensionPos = 4;

    public const int UnexpectedSemicolonSynerror = 1;
    public const int ParaEndsInColonSynerror = 2;
    public const int SentenceEndsInColonSynerror = 3;
    public const int SentenceEndsInSemicolonSynerror = 4;
    public const int SemicolonAfterColonSynerror = 5;
    public const int SemicolonAfterStopSynerror = 6;
    public const int ExtSpuriouslyContinuesSynerror = 7;
    public const int ExtNoBeginsHereSynerror = 8;
    public const int ExtNoEndsHereSynerror = 9;
    public const int HeadingOverLineSynerror = 10;
    public const int HeadingStopsBeforeEndOfLineSynerror = 11;
    public const int UnexpectedDialogueSynerror = 12;
    public const int UnquotedDialogueSynerror = 13;
    public const int EmptyDialogueClauseSynerror = 14;
    public const int MisbracketedDialogueClauseSynerror = 15;

    public static void SetStartOfSource(SyntaxFsmState sfsm, int wn) => sfsm.MainSourceStartWn = wn;

    /// <summary>Resets the state for a round of sentence breaking, except the start of the source.</summary>
    public static void Reset(SyntaxFsmState sfsm, bool isExtension, object? reference, object? projectRef)
    {
        sfsm.Sf = null;
        sfsm.InsideRuleMode = false;
        sfsm.InsideTableMode = false;
        sfsm.InsideDialogueMode = false;
        sfsm.InsideDialogueModeDuring = Wordings.EmptyWording;
        sfsm.SkippingMaterialAtLevel = -1;
        sfsm.Ref = reference;
        sfsm.ProjectRef = projectRef;
        sfsm.ExtPos = isExtension ? BeforeBeginsExtensionPos : NoExtensionPos;
    }

    public static void Break(ParseNodeTree t, Wording wd) => BreakInner(t, wd, false, null, null);

    public static void BreakIntoProjectCopy(ParseNodeTree t, Wording wd, object? reference, object? projectRef) =>
        BreakInner(t, wd, false, reference, projectRef);

    public static void BreakIntoExtensionCopy(ParseNodeTree t, Wording wd, object? reference, object? projectRef) =>
        BreakInner(t, wd, true, reference, projectRef);

    public static void BreakInner(ParseNodeTree t, Wording wd, bool isExtension, object? reference, object? projectRef)
    {
        var m = t.Module;
        var words = m.Words;
        var lexer = words.Lexer;
        var vocabulary = words.Vocabulary;
        var sfsm = m.Sfsm;
        while (Wordings.Nonempty(wd) && lexer.CompareWord(Wordings.FirstWn(wd), vocabulary.ParBreakV))
            wd = Wordings.TrimFirstWord(wd);
        if (Wordings.Empty(wd)) return;

        var sentenceStart = Wordings.FirstWn(wd);
        SyntaxTree.EnableLastSentenceCache(t);

        Reset(sfsm, isExtension, reference, projectRef);
        GoIntoTableModeIfNecessary(m, wd, sentenceStart);

        if (wd.First >= 0)
            for (var position = wd.First; position <= wd.Last; position++)
                if (sentenceStart < position)
                {
                    // Look for a sentence break, finding the number of stop words and the stop character.
                    var at = position;
                    var noStopWords = 0;
                    var stopCharacter = '?';
                    var backUpOneWord = false;
                    while (at < Wordings.LastWn(wd))
                    {
                        var stopped = false;

                        if (lexer.Word(at) == vocabulary.ParBreakV)
                        {
                            if (stopCharacter == ':')
                                SyntaxProblem(m, ParaEndsInColonSynerror, Wordings.New(sentenceStart, at - 1), sfsm.Ref, 0);
                            stopCharacter = '|';
                            stopped = true;
                        }

                        if (!sfsm.InsideDialogueMode)
                        {
                            if (lexer.Word(at) == vocabulary.FullStopV)
                            {
                                if (stopCharacter == ':')
                                    SyntaxProblem(m, SentenceEndsInColonSynerror, Wordings.New(sentenceStart, at), sfsm.Ref, 0);
                                if (stopCharacter == ';')
                                    SyntaxProblem(m, SentenceEndsInSemicolonSynerror, Wordings.New(sentenceStart, at), sfsm.Ref, 0);
                                stopCharacter = '.';
                                stopped = true;
                            }
                            if (lexer.Word(at) == vocabulary.SemicolonV)
                            {
                                if (stopCharacter == ':')
                                    SyntaxProblem(m, SemicolonAfterColonSynerror, Wordings.New(sentenceStart, at), sfsm.Ref, 0);
                                if (stopCharacter == '.')
                                    SyntaxProblem(m, SemicolonAfterStopSynerror, Wordings.New(sentenceStart, at), sfsm.Ref, 0);
                                stopCharacter = ';';
                                stopped = true;
                            }

                            // Consider if a colon divides a sentence.
                            if (m.DivideAtColon is not null)
                            {
                                if (m.DivideAtColon(at))
                                {
                                    stopCharacter = ':';
                                    stopped = true;
                                }
                            }
                            else if (lexer.Word(at) == vocabulary.ColonV &&
                                lexer.FileOfOrigin(at - 1) == lexer.FileOfOrigin(at) &&
                                noStopWords == 0 &&
                                (!Characters.IsDigit(lexer.WordRawText(at - 1)[0]) ||
                                    !Characters.IsDigit(lexer.WordRawText(at + 1)[0]) ||
                                    lexer.IndentationLevel(at + 1) > 0))
                            {
                                stopCharacter = ':';
                                stopped = true;
                            }

                            // Consider if punctuation within a preceding quoted text divides a sentence, making an X break.
                            if (!stopped &&
                                noStopWords == 0 &&
                                !sfsm.InsideTableMode &&
                                Characters.IsUpper(lexer.WordRawText(at)[0]) &&
                                words.Word.TextEndingSentence(at - 1))
                            {
                                stopCharacter = 'X';
                                stopped = true;
                            }
                        }

                        if (!stopped) break;
                        noStopWords++;
                        at++;
                    }
                    if (stopCharacter == 'X')
                    {
                        // X breaks are like full stops, but there is no stop word to skip over.
                        stopCharacter = '.';
                        backUpOneWord = true;
                    }
                    if (noStopWords > 0)
                        m.Foundation.LogIf(WordsModule.LexicalOutputDA,
                            "Stop character '%c', no_stop_words %d, sentence_break %d, position %d\n",
                            (int)stopCharacter, noStopWords, sentenceStart, position);

                    if (noStopWords > 0)
                    {
                        MakeNode(t, Wordings.New(sentenceStart, position - 1), stopCharacter);
                        position = position + noStopWords - 1;
                        if (backUpOneWord) sentenceStart = position;
                        else sentenceStart = position + 1;

                        GoIntoTableModeIfNecessary(m, wd, sentenceStart);
                    }
                }

        if (sentenceStart < Wordings.LastWn(wd) ||
            (sentenceStart == Wordings.LastWn(wd) && lexer.Word(Wordings.LastWn(wd)) != vocabulary.ParBreakV))
            MakeNode(t, Wordings.From(wd, sentenceStart), '.');

        SyntaxTree.DisableLastSentenceCache(t);

        if (isExtension)
        {
            switch (sfsm.ExtPos)
            {
                case BeforeBeginsExtensionPos:
                    SyntaxProblem(m, ExtNoBeginsHereSynerror, wd, sfsm.Ref, 0);
                    break;
                case MiddleExtensionPos:
                    SyntaxProblem(m, ExtNoEndsHereSynerror, wd, sfsm.Ref, 0);
                    break;
            }
        }
        Reset(sfsm, false, null, null);
    }

    /// <summary>Table sentences, whose entries follow different rules, are recognized by the client's grammar.</summary>
    private static void GoIntoTableModeIfNecessary(SyntaxModule m, Wording wd, int sentenceStart)
    {
        m.Sfsm.InsideTableMode =
            m.Words.Preform.ParseNtAgainstWordRange(m.StructuralSentence, Wordings.From(wd, sentenceStart)) != 0 &&
            NodeType.HasFlag(m, m.Sfsm.Nt, NodeType.TabbedNflag);
    }

    /// <summary>Makes the node or nodes for a sentence which has been divided off, ended by <paramref name="stopCharacter"/>.</summary>
    public static void MakeNode(ParseNodeTree t, Wording wd, char stopCharacter)
    {
        var m = t.Module;
        var words = m.Words;
        var lexer = words.Lexer;
        var preform = words.Preform;
        var sfsm = m.Sfsm;
        var headingLevel = 0;
        var enteringDialogue = false;
        var enteringDialogueFor = Wordings.EmptyWording;
        var beginsOrEnds = 0; // 1 for "begins here", -1 for "ends here"
        ParseNode newNode;

        if (Wordings.Empty(wd)) InternalErrorException.Raise("empty sentence generated", "services/syntax-module/Chapter 3/Sentences.w", 333);

        words.Vocabulary.IdentifyWordRange(wd); // a precaution to catch any late unidentified text

        // Detect a change of source file, and declare it as an implicit heading.
        if (lexer.FileOfOrigin(Wordings.FirstWn(wd)) != sfsm.Sf)
        {
            var implicitHeading = Node.New(m, NodeType.HeadingNt);
            Node.SetText(implicitHeading, wd);
            Annotations.WriteInt(implicitHeading, Annotations.HeadingLevelAnnot, 0);
            SyntaxTree.GraftSentence(t, implicitHeading);
            m.NewHeading?.Invoke(t, implicitHeading, sfsm.ProjectRef);
            sfsm.SkippingMaterialAtLevel = -1;
        }
        sfsm.Sf = lexer.FileOfOrigin(Wordings.FirstWn(wd));

        // Detect a dividing sentence.
        if (preform.ParseNtAgainstWordRange(m.DividingSentence, wd) != 0)
        {
            var r = words.Nonterminals.MostRecentResult;
            switch (r)
            {
                case -1:
                    if (sfsm.ExtPos != NoExtensionPos) beginsOrEnds = 1;
                    break;
                case -2:
                    if (sfsm.ExtPos != NoExtensionPos) beginsOrEnds = -1;
                    break;
                case 6:
                    headingLevel = 5;
                    enteringDialogue = true;
                    enteringDialogueFor = Wordings.EmptyWording;
                    break;
                case 7:
                    headingLevel = 5;
                    enteringDialogue = true;
                    if (m.HeadingNonterminal is not null) enteringDialogueFor = m.HeadingNonterminal.GetRW(2);
                    break;
                default:
                    headingLevel = r;
                    enteringDialogue = false;
                    break;
            }
        }

        if (beginsOrEnds == -1 || (headingLevel > 0 && headingLevel <= sfsm.SkippingMaterialAtLevel))
            sfsm.SkippingMaterialAtLevel = -1;

        if (sfsm.SkippingMaterialAtLevel >= 0) return;

        if (headingLevel > 0)
        {
            sfsm.InsideDialogueMode = enteringDialogue;
            sfsm.InsideDialogueModeDuring = enteringDialogueFor;

            // Issue a problem message if the heading incorporates a line break.
            foreach (var k in wd.WordNumbers())
                if (k > Wordings.FirstWn(wd))
                    if (lexer.BreakBefore(k) == '\n' || lexer.IndentationLevel(k) > 0)
                    {
                        SyntaxProblem(m, HeadingOverLineSynerror, wd, sfsm.Ref, k);
                        break;
                    }

            // Issue a problem message if the heading does not end with a line break.
            if (lexer.BreakBefore(Wordings.LastWn(wd) + 1) != '\n')
            {
                int k;
                for (k = Wordings.LastWn(wd) + 1;
                    k <= Wordings.LastWn(wd) + 8 && k < lexer.LexerWordcount && lexer.BreakBefore(k) != '\n';
                    k++) { }
                SyntaxProblem(m, HeadingStopsBeforeEndOfLineSynerror, wd, sfsm.Ref, k);
            }

            // Make a new HEADING node, possibly beginning to skip material.
            newNode = Node.New(m, NodeType.HeadingNt);
            Node.SetText(newNode, wd);
            Annotations.WriteInt(newNode, Annotations.HeadingLevelAnnot, headingLevel);
            SyntaxTree.GraftSentence(t, newNode);
            if (m.NewHeading is not null && !m.NewHeading(t, newNode, sfsm.ProjectRef))
                sfsm.SkippingMaterialAtLevel = headingLevel;
            return;
        }

        // Reject if we have run on past the end of an extension.
        if (sfsm.ExtPos == AfterEndsExtensionPos && beginsOrEnds == 0)
        {
            SyntaxProblem(m, ExtSpuriouslyContinuesSynerror, wd, sfsm.Ref, 0);
            sfsm.ExtPos = PastCaringExtensionPos; // to avoid multiply issuing this
        }

        // Accept the new sentence as one or more nodes in the parse tree.
        if (sfsm.InsideDialogueMode)
        {
            MakeDialogueNode(t, wd);
            return;
        }

        // Convert comma-divided rule into two sentences, if this is allowed.
        if (!sfsm.InsideRuleMode &&
            (stopCharacter == '.' || stopCharacter == '|') &&
            preform.ParseNtAgainstWordRange(m.CommaDivisibleSentence, wd) != 0)
        {
            var earliestCommaPosition = Wordings.FirstWn(wd);
            var listOrDivision = m.Nonterminals.ListOrDivision;
            if (preform.ParseNtAgainstWordRange(listOrDivision, wd) != 0)
                earliestCommaPosition = Wordings.FirstWn(listOrDivision.GetRW(2));
            Wording aw = Wordings.EmptyWording, bw = Wordings.EmptyWording;
            var listCommaDivision = words.BasicNonterminals.ListCommaDivision;
            if (preform.ParseNtAgainstWordRange(listCommaDivision, Wordings.From(wd, earliestCommaPosition)) != 0)
            {
                aw = listCommaDivision.GetRW(1);
                bw = listCommaDivision.GetRW(2);
            }
            if (Wordings.Nonempty(aw))
            {
                MakeNode(t, Wordings.UpTo(wd, Wordings.LastWn(aw)), ':'); // rule preamble stopped with a colon
                MakeNode(t, bw, '.'); // rule body with one sentence, stopped with a stop
                return;
            }
        }

        // Otherwise, make a SENTENCE node.
        newNode = Node.New(m, NodeType.SentenceNt);
        Node.SetText(newNode, wd);
        SyntaxTree.GraftSentence(t, newNode);

        // Convert a rule preamble to a ROUTINE node and enter rule mode.
        if (m.ListNodeType is uint listNodeType && stopCharacter == ':')
        {
            if (sfsm.InsideRuleMode && m.DetectControlStructure!(wd))
            {
                Node.SetType(newNode, m.ListEntryNodeType!.Value);
                if (m.ColonBlockCommandAnnot is int colonBlockCommand)
                    Annotations.WriteInt(newNode, colonBlockCommand, 1);
                sfsm.InsideRuleMode = true;
                return;
            }
            Node.SetType(newNode, listNodeType);
            sfsm.InsideRuleMode = true;
            return;
        }

        if (sfsm.InsideRuleMode)
        {
            // Convert to a COMMAND node and exit rule mode unless a semicolon implies more.
            if (m.ListNodeType is not null) Node.SetType(newNode, m.ListEntryNodeType!.Value);
            if (stopCharacter != ';') sfsm.InsideRuleMode = false;
            return;
        }
        else if (stopCharacter == ';')
        {
            SyntaxProblem(m, UnexpectedSemicolonSynerror, wd, sfsm.Ref, 0);
            stopCharacter = '.';
        }

        // At this point we are certainly in assertion mode, not rule mode.
        if (preform.ParseNtAgainstWordRange(m.StructuralSentence, wd) != 0)
        {
            var r = words.Nonterminals.MostRecentResult;
            if (r == -1)
            {
                // Detect a language definition sentence and sneakily act upon it.
                m.CurrentSentence = newNode;
                m.LanguageElement?.Invoke(m.LanguageModifyingSentence.GetRW(1));
                Annotations.WriteInt(newNode, Annotations.LanguageElementAnnot, 1);
            }
            else if (r == -2)
            {
                // Detect a Preform grammar inclusion and sneakily act upon it.
                m.CurrentSentence = newNode;
                var lw = m.LanguageModifyingSentence.GetRW(1);
                var text = Str.New();
                m.Foundation.WriteTo(text, "%+W", Wordings.OneWord(Wordings.FirstWn(lw)));
                words.LoadPreform.ParseText(text);
                Node.SetType(newNode, sfsm.Nt);
                return;
            }
            else
            {
                Node.SetType(newNode, sfsm.Nt);
                return;
            }
        }

        // Convert a begins here or ends here sentence to a BEGINHERE or ENDHERE node and return.
        if (beginsOrEnds == 1)
        {
            Node.SetType(newNode, NodeType.BeginhereNt);
            Node.SetText(newNode, Wordings.TrimLastWord(Wordings.TrimLastWord(wd)));
            m.BeginOrEndHere?.Invoke(newNode, sfsm.Ref);
            return;
        }
        if (beginsOrEnds == -1)
        {
            Node.SetType(newNode, NodeType.EndhereNt);
            Node.SetText(newNode, Wordings.TrimLastWord(Wordings.TrimLastWord(wd)));
            m.BeginOrEndHere?.Invoke(newNode, sfsm.Ref);
            return;
        }

        // None of that happened, so we have a SENTENCE node for certain.
        m.NewNonstructuralSentence?.Invoke(newNode);
    }

    /// <summary>Makes the node for a sentence in a dialogue section: a cue, a choice or a line.</summary>
    private static void MakeDialogueNode(ParseNodeTree t, Wording wd)
    {
        var m = t.Module;
        var words = m.Words;
        var lexer = words.Lexer;
        var v = words.Vocabulary;
        var sfsm = m.Sfsm;
        ParseNode newNode;

        if (!t.ContainsDialogue) m.DialogueWarning?.Invoke();
        t.ContainsDialogue = true;
        var openingWord = lexer.Word(Wordings.FirstWn(wd));
        if (openingWord == v.OpenBracketV && lexer.Word(Wordings.LastWn(wd)) == v.CloseBracketV)
        {
            // This is a dialogue cue: "(Cue notes.)".
            var cw = Wordings.New(Wordings.FirstWn(wd) + 1, Wordings.LastWn(wd) - 1);
            newNode = Node.New(m, NodeType.DialogueCueNt);
            Node.SetText(newNode, wd);
            Annotations.WriteInt(newNode, Annotations.DialogueLevelAnnot, lexer.IndentationLevel(Wordings.FirstWn(wd)));
            if (Wordings.Nonempty(sfsm.InsideDialogueModeDuring))
            {
                Annotations.WriteInt(newNode, Annotations.DialogueDuringTextW1Annot,
                    Wordings.FirstWn(sfsm.InsideDialogueModeDuring));
                Annotations.WriteInt(newNode, Annotations.DialogueDuringTextW2Annot,
                    Wordings.LastWn(sfsm.InsideDialogueModeDuring));
            }
            SyntaxTree.GraftSentence(t, newNode);
            AddDialogueClauses(cw, t, newNode);
            return;
        }
        if (openingWord == v.DoubleDashV || openingWord == v.LeftArrowV || openingWord == v.RightArrowV)
        {
            // This is a dialogue choice.
            int clausesFrom = Wordings.FirstWn(wd) + 1, clausesTo = clausesFrom - 1;
            int speechFrom = clausesFrom, speechTo = Wordings.LastWn(wd);
            if (lexer.Word(speechFrom) == v.OpenBracketV)
            {
                for (int bl = 0, i = Wordings.FirstWn(wd); i <= Wordings.LastWn(wd); i++)
                {
                    if (lexer.Word(i) == v.OpenBracketV) bl++;
                    if (lexer.Word(i) == v.CloseBracketV)
                    {
                        bl--;
                        if (bl == 0)
                        {
                            clausesTo = i;
                            speechFrom = i + 1;
                            break;
                        }
                    }
                }
            }

            var cw = Wordings.New(clausesFrom + 1, clausesTo - 1);
            var tw = Wordings.New(speechFrom, speechTo);

            newNode = Node.New(m, NodeType.DialogueChoiceNt);
            Node.SetText(newNode, wd);
            Annotations.WriteInt(newNode, Annotations.DialogueLevelAnnot, lexer.IndentationLevel(Wordings.FirstWn(wd)));
            SyntaxTree.GraftSentence(t, newNode);
            if (Wordings.Nonempty(tw))
            {
                var selection = Node.New(m, NodeType.DialogueSelectionNt);
                Node.SetText(selection, tw);
                SyntaxTree.Graft(t, selection, newNode);
            }
            if (Wordings.Nonempty(cw)) AddDialogueClauses(cw, t, newNode);
            return;
        }

        // Otherwise this has to be a dialogue line: "Speaker (notes): "Speech."".
        var colonAt = -1;
        {
            // Find the colon position: outside brackets if possible.
            var bl = 0;
            for (var i = Wordings.FirstWn(wd); i <= Wordings.LastWn(wd); i++)
            {
                if (lexer.Word(i) == v.OpenBracketV) bl++;
                if (lexer.Word(i) == v.CloseBracketV) bl--;
                if (bl == 0 && lexer.Word(i) == v.ColonV) colonAt = i;
            }
            if (colonAt == -1)
                for (var i = Wordings.FirstWn(wd); i <= Wordings.LastWn(wd); i++)
                    if (lexer.Word(i) == v.ColonV)
                    {
                        colonAt = i;
                        break;
                    }
            if (colonAt == -1)
            {
                NotADialogueLine(t, wd, UnexpectedDialogueSynerror);
                return;
            }
        }

        int speakerFrom = Wordings.FirstWn(wd), speakerTo = colonAt - 1;
        int lineClausesFrom = colonAt, lineClausesTo = colonAt - 1;
        int lineSpeechFrom = colonAt + 1, lineSpeechTo = Wordings.LastWn(wd);

        // Trim away bracketed clauses after the speaker name.
        while (lexer.Word(speakerTo) == v.CloseBracketV)
        {
            var bl = 0;
            var cut = false;
            for (var i = speakerTo; i >= speakerFrom; i--)
            {
                if (lexer.Word(i) == v.OpenBracketV)
                {
                    bl--;
                    if (bl == 0)
                    {
                        lineClausesFrom = i;
                        speakerTo = i - 1;
                        cut = true;
                    }
                }
                if (lexer.Word(i) == v.CloseBracketV) bl++;
            }
            if (!cut)
            {
                for (var i = speakerTo; i >= speakerFrom; i--)
                    if (lexer.Word(i) == v.OpenBracketV)
                    {
                        lineClausesFrom = i;
                        speakerTo = i - 1;
                        cut = true;
                        break;
                    }
            }
            if (!cut)
            {
                NotADialogueLine(t, wd, UnexpectedDialogueSynerror);
                return;
            }
        }
        {
            var bl = 0;
            for (var i = speakerFrom; i <= speakerTo; i++)
            {
                if (lexer.Word(i) == v.OpenBracketV) bl++;
                if (lexer.Word(i) == v.CloseBracketV) bl--;
                if (bl < 0) break;
            }
            if (bl != 0)
            {
                for (var i = speakerFrom; i <= speakerTo; i++)
                    if (lexer.Word(i) == v.OpenBracketV)
                    {
                        lineClausesFrom = i;
                        speakerTo = i - 1;
                        break;
                    }
            }
        }

        var sw = Wordings.New(speakerFrom, speakerTo);
        var lcw = Wordings.New(lineClausesFrom + 1, lineClausesTo - 1);
        var ltw = Wordings.New(lineSpeechFrom, lineSpeechTo);

        if (words.Preform.ParseNtAgainstWordRange(words.BasicNonterminals.QuotedText, ltw) == 0)
        {
            NotADialogueLine(t, wd, UnquotedDialogueSynerror);
            return;
        }

        newNode = Node.New(m, NodeType.DialogueLineNt);
        Node.SetText(newNode, wd);
        Annotations.WriteInt(newNode, Annotations.DialogueLevelAnnot, lexer.IndentationLevel(Wordings.FirstWn(wd)));
        SyntaxTree.GraftSentence(t, newNode);
        var speaker = Node.New(m, NodeType.DialogueSpeakerNt);
        Node.SetText(speaker, sw);
        var speech = Node.New(m, NodeType.DialogueSpeechNt);
        Node.SetText(speech, ltw);
        SyntaxTree.Graft(t, speaker, newNode);
        SyntaxTree.Graft(t, speech, newNode);
        if (Wordings.Nonempty(lcw)) AddDialogueClauses(lcw, t, newNode);
    }

    /// <summary>A sentence in a dialogue section which is not valid dialogue: an UNKNOWN node, with a problem.</summary>
    private static void NotADialogueLine(ParseNodeTree t, Wording wd, int errNo)
    {
        var m = t.Module;
        SyntaxProblem(m, errNo, wd, m.Sfsm.Ref, 0);
        var newNode = Node.New(m, NodeType.UnknownNt);
        Node.SetText(newNode, wd);
        SyntaxTree.GraftSentence(t, newNode);
    }

    /// <summary>
    /// Adds a DIALOGUE_CLAUSE node beneath <paramref name="newNode"/> for each clause of
    /// <paramref name="cw"/>, divided by punctuation outside brackets.
    /// </summary>
    public static void AddDialogueClauses(Wording cw, ParseNodeTree t, ParseNode newNode)
    {
        var m = t.Module;
        var lexer = m.Words.Lexer;
        var v = m.Words.Vocabulary;
        int start = Wordings.FirstWn(cw), bl = 0;
        for (var i = Wordings.FirstWn(cw); i <= Wordings.LastWn(cw); i++)
        {
            if (lexer.Word(i) == v.OpenBracketV) bl++;
            if (lexer.Word(i) == v.CloseBracketV) bl--;
            if (bl == 0 && (lexer.Word(i) == v.FullStopV || lexer.Word(i) == v.SemicolonV))
            {
                if (!AddClause(t, cw, newNode, start, i - 1)) return;
                start = i + 1;
            }
            if (bl < 0) break;
        }
        if (bl != 0)
            SyntaxProblem(m, MisbracketedDialogueClauseSynerror, cw, m.Sfsm.Ref, 0);
        else if (start <= Wordings.LastWn(cw))
            AddClause(t, cw, newNode, start, Wordings.LastWn(cw));
    }

    // Returns false where upstream returns from AddDialogueClauses.
    private static bool AddClause(ParseNodeTree t, Wording cw, ParseNode newNode, int a, int b)
    {
        var m = t.Module;
        var lexer = m.Words.Lexer;
        var v = m.Words.Vocabulary;
        while (a < b && lexer.Word(a) == v.OpenBracketV && lexer.Word(b) == v.CloseBracketV)
        {
            a++;
            b--;
        }
        if (lexer.Word(b) == v.FullStopV || lexer.Word(b) == v.SemicolonV) b--;
        if (b < a)
        {
            SyntaxProblem(m, EmptyDialogueClauseSynerror, cw, m.Sfsm.Ref, 0);
            return false;
        }
        var clause = Node.New(m, NodeType.DialogueClauseNt);
        Node.SetText(clause, Wordings.New(a, b));
        SyntaxTree.Graft(t, clause, newNode);
        return true;
    }

    /// <summary>
    /// Reports a syntax error: through the client's hook if there is one, and otherwise
    /// as a simple error message on the command line.
    /// </summary>
    public static void SyntaxProblem(SyntaxModule m, int errNo, Wording wd, object? reference, int k)
    {
        if (m.SyntaxProblem is not null)
        {
            m.SyntaxProblem(errNo, wd, reference, k);
            return;
        }
        var text = Str.New();
        m.Foundation.WriteTo(text, "%+W", wd);
        var errors = m.Foundation.Errors;
        switch (errNo)
        {
            case UnexpectedSemicolonSynerror:
                errors.WithText("unexpected semicolon in sentence: %S", text);
                break;
            case ParaEndsInColonSynerror:
                errors.WithText("paragraph ends with a colon: %S", text);
                break;
            case SentenceEndsInColonSynerror:
                errors.WithText("paragraph ends with a colon and full stop: %S", text);
                break;
            case SentenceEndsInSemicolonSynerror:
                errors.WithText("paragraph ends with a semicolon and full stop: %S", text);
                break;
            case SemicolonAfterColonSynerror:
                errors.WithText("paragraph ends with a colon and semicolon: %S", text);
                break;
            case SemicolonAfterStopSynerror:
                errors.WithText("paragraph ends with a full stop and semicolon: %S", text);
                break;
            case ExtNoBeginsHereSynerror:
                errors.Nowhere("extension has no beginning");
                break;
            case ExtNoEndsHereSynerror:
                errors.Nowhere("extension has no end");
                break;
            case ExtSpuriouslyContinuesSynerror:
                errors.WithText("extension continues after end: %S", text);
                break;
            case HeadingOverLineSynerror:
                errors.WithText("heading contains a line break: %S", text);
                break;
            case HeadingStopsBeforeEndOfLineSynerror:
                errors.WithText("heading stops before end of line: %S", text);
                break;
        }
    }
}
