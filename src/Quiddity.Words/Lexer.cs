// Ported from Inform 7, words module: Chapter 3/Lexer.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>Where a word came from (upstream's <c>source_location</c>).</summary>
public struct SourceLocation
{
    /// <summary>The file, or null if the text was written internally.</summary>
    public SourceFile? FileOfOrigin;

    /// <summary>The line, counting upwards from 1 within the file (if any).</summary>
    public int LineNumber;

    public SourceLocation(SourceFile? fileOfOrigin, int lineNumber)
    {
        FileOfOrigin = fileOfOrigin;
        LineNumber = lineNumber;
    }
}

/// <summary>What the lexer records about each word (upstream's <c>lexer_details</c>).</summary>
public struct LexerDetails
{
    /// <summary>The text of the word after normalization (to lower case, for ordinary words).</summary>
    public WideText Text;

    /// <summary>The original, untouched text of the word.</summary>
    public WideText RawText;

    /// <summary>Where it was read from.</summary>
    public SourceLocation Source;

    /// <summary>The divider (space, tab, newline, or an indentation code) preceding it.</summary>
    public int Break;

    /// <summary>Which distinct word it is.</summary>
    public VocabularyEntry? Identity;
}

/// <summary>
/// The lexer, which breaks text into numbered words (upstream's <c>Lexer::</c>). Its
/// state is the word array, and the workspace holding the text of the words, which
/// is never moved or freed: word texts point into it.
/// </summary>
public sealed class Lexer(WordsModule w)
{
    public const uint StringBegin = '"';
    public const uint StringEnd = '"';
    public const uint TextSubstitutionSeparator = ',';
    public const uint InnerStringBegin = '`';
    public const uint InnerStringEnd = '`';
    public const uint CommentBegin = '[';
    public const uint CommentEnd = ']';
    public const uint Inform6EscapeBegin1 = '(';
    public const uint Inform6EscapeBegin2 = '-';
    public const uint Inform6EscapeEnd1 = '-';
    public const uint Inform6EscapeEnd2 = ')';

    /// <summary>Upstream's <c>UNICODE_CHAR_IN_STRING</c>.</summary>
    public const uint UnicodeCharInString = 0x1B;

    /// <summary>Upstream's <c>STANDARD_PUNCTUATION_MARKS</c>.</summary>
    public const string StandardPunctuationMarks = ".,:;?!(){}[]";

    public const int TextStorageChunkSize = 600000;
    public const int MaxVerbatimLength = 200000;
    public const int MaxWordLength = 128;
    public const int MaxStringLength = 8 * 1024;
    public const int GrossAmountOfIndentation = 26;

    public const int OrdinaryKW = 0;
    public const int CommentKW = 1;
    public const int StringKW = 2;
    public const int I6InclusionKW = 3;

    public const int MemoryOutLexerError = 0;
    public const int StringNeverEndsLexerError = 1;
    public const int CommentNeverEndsLexerError = 2;
    public const int I6NeverEndsLexerError = 3;
    public const int StringTooLongLexerError = 4;
    public const int WordTooLongLexerError = 5;
    public const int I6TooLongLexerError = 6;

    private static readonly WideText OpenI6Text = WideText.FromString("(-");

    public static SourceLocation AsIfFromNowhere() => new(null, 1);

    /// <summary>Where the lexer is reading from.</summary>
    public SourceLocation LexerPosition;

    /// <summary>The number of words lexed so far.</summary>
    public int LexerWordcount { get; private set; }

    private LexerDetails[] lwArray = [];
    private int lexerDetailsMemoryAllocated;
    private int lexerWorkspaceAllocated;

    private uint[] lexerWorkspace = [];
    private int lexerHwm;
    private int lexerWorkspaceEnd;
    private uint[] lexerWordBuffer = [];
    private int lexerWord;

    /// <summary>The memory allocated for the word array, in upstream's units (bytes).</summary>
    public int LexerDetailsMemoryAllocated => lexerDetailsMemoryAllocated;

    /// <summary>The number of characters of workspace allocated.</summary>
    public int LexerWorkspaceAllocated => lexerWorkspaceAllocated;

    /// <summary>
    /// Called by a higher module to report lexer errors as problems (upstream's
    /// <c>PROBLEM_WORDS_CALLBACK</c>). If unset, errors are reported as upstream does
    /// without one.
    /// </summary>
    public Action<int, TextStream?, WideText>? ProblemCallback { get; set; }

    public void Start()
    {
        LexerWordcount = 0;
        EnsureSpaceUpTo(50000);
        AllocateLexerWorkspaceChunk(1);
        w.Vocabulary.StartHashTable();
    }

    private int currentLwArraySize, nextLwArraySize = 75000;

    /// <summary>Makes sure the word array has room for word number <paramref name="n"/>.</summary>
    public void EnsureSpaceUpTo(int n)
    {
        if (n < currentLwArraySize) return;
        var newSize = currentLwArraySize;
        while (n >= newSize)
        {
            newSize = nextLwArraySize;
            nextLwArraySize *= 2;
        }
        lexerDetailsMemoryAllocated = newSize * LexerDetailsSize;
        var newLwArray = new LexerDetails[newSize];
        for (var i = 0; i < newSize; i++)
        {
            if (i < currentLwArraySize) newLwArray[i] = lwArray[i];
            else
            {
                newLwArray[i].Break = ' ';
                newLwArray[i].Source = new SourceLocation(null, -1);
            }
        }
        lwArray = newLwArray;
        currentLwArraySize = newSize;
    }

    /// <summary>The size of upstream's <c>lexer_details</c> on a 64-bit platform.</summary>
    private const int LexerDetailsSize = 48;

    /// <summary>
    /// Makes sure there is room for <paramref name="n"/> more characters in the
    /// workspace, moving the word being lexed to a new chunk if asked to.
    /// </summary>
    public void EnsureLexerHwmCanBeRaisedBy(int n, bool transferPartialWord)
    {
        if (lexerHwm + n + 2 >= lexerWorkspaceEnd)
        {
            var oldBuffer = lexerWorkspace;
            var oldHwm = lexerHwm;
            var m = 1;
            if (transferPartialWord)
            {
                // Upstream subtracts pointers into the same chunk here.
                m = ((oldHwm - lexerWord + n + 3) / TextStorageChunkSize) + 1;
                if (m < 1) m = 1;
            }
            AllocateLexerWorkspaceChunk(m);
            if (transferPartialWord)
            {
                lexerWorkspace[lexerHwm++] = ' ';
                var newLword = lexerHwm;
                while (lexerWord < oldHwm) lexerWorkspace[lexerHwm++] = oldBuffer[lexerWord++];
                lexerWordBuffer = lexerWorkspace;
                lexerWord = newLword;
            }
            if (lexerHwm + n + 2 >= lexerWorkspaceEnd)
                InternalErrorException.Raise("further allocation failed to liberate enough space", "services/words-module/Chapter 3/Lexer.w", 310);
        }
    }

    public void AllocateLexerWorkspaceChunk(int multiplier)
    {
        var extent = multiplier * TextStorageChunkSize;
        lexerWorkspace = new uint[extent];
        lexerWorkspaceAllocated += extent;
        lexerHwm = 0;
        lexerWorkspaceEnd = extent;
    }

    /// <summary>Copies a text into the workspace, returning the copy.</summary>
    public WideText CopyToMemory(WideText p)
    {
        var len = p.Length;
        EnsureLexerHwmCanBeRaisedBy(len, false);
        var q = new WideText(lexerWorkspace, lexerHwm);
        lexerHwm += len + 1;
        for (var i = 0; i <= len; i++) lexerWorkspace[q.Offset + i] = p[i];
        return q;
    }

    /// <summary>The characters which are words in their own right.</summary>
    public string LexerPunctuationMarks { get; set; } = "";

    /// <summary>Whether quoted text is broken up at text substitutions.</summary>
    public bool LexerDivideStringsAtTextSubstitutions { get; set; }

    /// <summary>Whether <c>(-</c> begins an Inform 6 inclusion.</summary>
    public bool LexerAllowI6Escapes { get; set; }

    /// <summary>Whether to ignore everything until a <c>----</c> word.</summary>
    public bool LexerWaitForDashes { get; set; }

    /// <summary>Whether a slash is always punctuation.</summary>
    public bool LexerBreakAtSlashes { get; set; }

    public bool IsPunctuation(uint c)
    {
        foreach (var m in LexerPunctuationMarks)
            if (c == m) return true;
        return false;
    }

    /// <summary>The number of tab stops of indentation before a word at the start of a line, or 0.</summary>
    public int IndentationLevel(int wn)
    {
        var q = lwArray[wn].Break - 'A' + 1;
        if (q >= 1 && q <= GrossAmountOfIndentation) return q;
        return 0;
    }

    public static int BreakCharForIndents(int t)
    {
        if (t <= 0) InternalErrorException.Raise("bad indentation break", "services/words-module/Chapter 3/Lexer.w", 402);
        if (t >= 26) return 'Z';
        return 'A' + t - 1;
    }

    public VocabularyEntry? Word(int wn) => lwArray[wn].Identity;

    public void SetWord(int wn, VocabularyEntry? ve) => lwArray[wn].Identity = ve;

    /// <summary>Upstream's <c>compare_word</c>: whether word <paramref name="wn"/> is <paramref name="voc"/>.</summary>
    public bool CompareWord(int wn, VocabularyEntry? voc) => Word(wn) == voc;

    /// <summary>Upstream's <c>compare_words</c>: whether two words are the same, ignoring case.</summary>
    public bool CompareWords(int w1, int w2) => Word(w1) == Word(w2);

    /// <summary>Upstream's <c>compare_words_cs</c>: whether two words are the same, case-sensitively.</summary>
    public bool CompareWordsCs(int w1, int w2) => Wide.Cmp(WordRawText(w1).AsSpan(), WordRawText(w2).AsSpan()) == 0;

    public int BreakBefore(int wn) => lwArray[wn].Break;

    public SourceFile? FileOfOrigin(int wn) => lwArray[wn].Source.FileOfOrigin;

    public int LineOfOrigin(int wn) => lwArray[wn].Source.LineNumber;

    public SourceLocation WordLocation(int wn)
    {
        if (wn < 0) return new SourceLocation(null, 0);
        return lwArray[wn].Source;
    }

    public void SetWordLocation(int wn, SourceLocation sl)
    {
        if (wn < 0) InternalErrorException.Raise("can't set word location", "services/words-module/Chapter 3/Lexer.w", 441);
        lwArray[wn].Source = sl;
    }

    public WideText WordRawText(int wn) => lwArray[wn].RawText;

    public void SetWordRawText(int wn, WideText rt) => lwArray[wn].RawText = rt;

    public WideText WordText(int wn) => lwArray[wn].Text;

    public void SetWordText(int wn, WideText rt) => lwArray[wn].Text = rt;

    public void WordCopy(int to, int from) => lwArray[to] = lwArray[from];

    /// <summary>
    /// The <c>%N</c> writer, for a word number: <c>%N</c> for the normalized text,
    /// <c>%+N</c> for the raw text, <c>%&lt;N</c> for the raw text with XML escapes on
    /// a UTF-8 stream, and <c>%~N</c> for an Inform 6 dictionary word.
    /// </summary>
    public void Writer(TextStream output, string formatString, object? data)
    {
        var wn = (int)data!;
        if (wn < 0 || wn >= LexerWordcount) return;
        var f = w.Foundation;
        switch (formatString[0])
        {
            case '+': f.WriteTo(output, "%w", lwArray[wn].RawText); break;
            case '~': Quiddity.Words.Word.CompileToI6Dictionary(f, output, lwArray[wn].Text, false); break;
            case '<':
                if (Streams.UsesUtf8(output)) Streams.EnableXmlEscapes(output);
                f.WriteTo(output, "%w", lwArray[wn].RawText);
                if (Streams.UsesUtf8(output)) Streams.DisableXmlEscapes(output);
                break;
            case 'N': f.WriteTo(output, "%w", lwArray[wn].Text); break;
            default: InternalErrorException.Raise("bad %N extension", "services/words-module/Chapter 3/Lexer.w", 478); break;
        }
    }

    // The state of the lexer's finite state machine.
    private uint lxsPreviousCharInRawFeed;
    private int lxsKindOfWord;
    private bool lxsLiteralMode;
    private uint lxsMostSignificantSpaceChar;
    private int lxsNumberOfTabStops;
    private bool lxsThisLineIsEmptySoFar;
    private bool lxsThisWordIsEmptySoFar;
    private int lxsScanningTextDepth;
    private int lxsCommentNesting;
    private bool lxsStringSoakUpSpacesMode;

    public void ResetLexer()
    {
        lexerWordBuffer = lexerWorkspace;
        lexerWord = lexerHwm;
        lxsPreviousCharInRawFeed = TextFiles.EndOfFile;

        LexerWaitForDashes = false;
        LexerPunctuationMarks = StandardPunctuationMarks;
        LexerDivideStringsAtTextSubstitutions = false;
        LexerAllowI6Escapes = true;
        LexerBreakAtSlashes = false;

        lxsMostSignificantSpaceChar = '\n';
        lxsNumberOfTabStops = 0;

        lxsThisLineIsEmptySoFar = true;
        lxsThisWordIsEmptySoFar = true;

        lxsLiteralMode = false;
        lxsKindOfWord = OrdinaryKW;
        lxsStringSoakUpSpacesMode = false;
        lxsScanningTextDepth = 0;
        lxsCommentNesting = 0;
    }

    private int lexerFeedStartedAt = -1;

    /// <summary>Begins a feed of characters into the lexer, from the given position.</summary>
    public void FeedBegins(SourceLocation sl)
    {
        if (lexerFeedStartedAt >= 0) InternalErrorException.Raise("one lexer feeder interrupted another", "services/words-module/Chapter 3/Lexer.w", 583);
        lexerFeedStartedAt = LexerWordcount;
        LexerPosition = sl;
        ResetLexer();
        w.Foundation.LogIf(WordsModule.LexicalOutputDA, "Lexer feed began at %d\n", lexerFeedStartedAt);
    }

    /// <summary>Ends the feed, returning the words it made.</summary>
    public Wording FeedEnds(bool extraPadding, TextStream? problemSourceDescription)
    {
        if (lexerFeedStartedAt == -1) InternalErrorException.Raise("lexer feeder ended without starting", "services/words-module/Chapter 3/Lexer.w", 591);

        if (!extraPadding)
        {
            FeedCharIntoLexer(' ');
        }
        else
        {
            FeedCharIntoLexer(' ');
            FeedCharIntoLexer('\n');
            FeedCharIntoLexer('\n');
            FeedCharIntoLexer('\n');
            FeedCharIntoLexer('\n');
            FeedCharIntoLexer(' ');
        }

        var rrw = Wordings.EmptyWording;
        if (lexerFeedStartedAt < LexerWordcount) rrw = Wordings.New(lexerFeedStartedAt, LexerWordcount - 1);
        lexerFeedStartedAt = -1;
        w.Foundation.LogIf(WordsModule.LexicalOutputDA, "Lexer feed ended at %d\n", Wordings.FirstWn(rrw));

        if (lxsKindOfWord != OrdinaryKW)
        {
            if (LexerWordcount >= 20)
                w.Foundation.Log("Last words: %W\n", Wordings.New(LexerWordcount - 20, LexerWordcount - 1));
            else if (LexerWordcount >= 1)
                w.Foundation.Log("Last words: %W\n", Wordings.New(0, LexerWordcount - 1));
            else
                w.Foundation.Log("No words recorded\n");
        }
        if (lxsKindOfWord == StringKW)
            LexerProblemHandler(StringNeverEndsLexerError, problemSourceDescription, default);
        if (lxsKindOfWord == CommentKW)
            LexerProblemHandler(CommentNeverEndsLexerError, problemSourceDescription, default);
        if (lxsKindOfWord == I6InclusionKW)
            LexerProblemHandler(I6NeverEndsLexerError, problemSourceDescription, default);
        lxsKindOfWord = OrdinaryKW;
        return rrw;
    }

    /// <summary>
    /// If the feed so far ends with <c>---- documentation ----</c>, removes those three
    /// words and returns true: the rest of the file is documentation.
    /// </summary>
    public bool DetectTearOff()
    {
        if (lexerFeedStartedAt == -1) InternalErrorException.Raise("no feed is active", "services/words-module/Chapter 3/Lexer.w", 664);
        if (LexerWordcount < lexerFeedStartedAt + 3) return false;
        if (lwArray[LexerWordcount - 3].Identity != w.Vocabulary.QuadrupleDashV) return false;
        if (lwArray[LexerWordcount - 2].Identity != w.Vocabulary.DocumentationV) return false;
        if (lwArray[LexerWordcount - 1].Identity != w.Vocabulary.QuadrupleDashV) return false;
        LexerWordcount -= 3;
        return true;
    }

    /// <summary>
    /// Feeds one character, given the characters on either side of it, which decide
    /// whether punctuation is spaced out as a word of its own.
    /// </summary>
    public void FeedTriplet(uint lastCr, uint cr, uint nextCr)
    {
        lxsPreviousCharInRawFeed = lastCr;
        var space = IsPunctuation(cr);
        if (space && lxsLiteralMode) space = false;
        if (space && cr != '[' && cr != ']')
        {
            if (nextCr == '/') space = false;
            else
            {
                int lc = 0, nc = 0;
                if (Characters.IsDigit(lastCr)) lc = 1;
                if (lastCr is >= 'a' and <= 'z') lc = 2;
                if (Characters.IsDigit(nextCr)) nc = 1;
                if (nextCr == '-') nc = 1;
                if (nextCr is >= 'a' and <= 'z') nc = 2;
                if (lc == 1 && nc == 1) space = false;
                if (cr == '.' && lc > 0 && nc > 0) space = false;
                if (LexerBreakAtSlashes && cr == '/') space = true;
            }
        }
        if (space)
        {
            FeedCharIntoLexer(' ');
            FeedCharIntoLexer(cr);
            if (!lxsLiteralMode) FeedCharIntoLexer(' ');
        }
        else
        {
            FeedCharIntoLexer(cr);
        }

        if (cr == '\n' && LexerPosition.FileOfOrigin is not null)
            LexerPosition.LineNumber++;
    }

    private void GoDeeper()
    {
        lxsScanningTextDepth++;
        SetLiteralModeFromDepth();
    }

    private void GoShallower()
    {
        if (lxsScanningTextDepth > 0) lxsScanningTextDepth--;
        SetLiteralModeFromDepth();
    }

    private void SetLiteralModeFromDepth()
    {
        if (lxsScanningTextDepth <= 1) { lxsLiteralMode = false; }
        else { lxsLiteralMode = true; lxsKindOfWord = StringKW; }
    }

    private static bool IsWhitespace(uint c) => c == ' ' || c == '\n' || c == '\t';

    private bool AtWordStart => ReferenceEquals(lexerWordBuffer, lexerWorkspace) && lexerWord == lexerHwm;

    /// <summary>Feeds one character into the lexer's finite state machine.</summary>
    public void FeedCharIntoLexer(uint c)
    {
        EnsureLexerHwmCanBeRaisedBy(MaxWordLength, true);
        if (lxsLiteralMode)
        {
            // Contemplate leaving literal mode
            switch (lxsKindOfWord)
            {
                case CommentKW:
                    if (c == CommentBegin) lxsCommentNesting++;
                    if (c == CommentEnd)
                    {
                        lxsCommentNesting--;
                        if (lxsCommentNesting == 0) lxsLiteralMode = false;
                    }
                    break;
                case StringKW:
                    if (c == StringEnd)
                    {
                        lxsStringSoakUpSpacesMode = false;
                        GoShallower();
                        lexerWorkspace[lexerHwm++] = c;
                    }
                    break;
                case I6InclusionKW:
                    if (c == Inform6EscapeEnd2 && lxsPreviousCharInRawFeed == Inform6EscapeEnd1)
                    {
                        lexerHwm--;
                        lxsLiteralMode = false;
                    }
                    break;
                default:
                    InternalErrorException.Raise("in unknown literal mode", "services/words-module/Chapter 3/Lexer.w", 1136);
                    break;
            }
            if (!lxsLiteralMode) c = ' ';
            if (lxsKindOfWord == StringKW)
            {
                // Force string division at the start of a text substitution, if necessary
                if (LexerDivideStringsAtTextSubstitutions)
                {
                    if (c == Quiddity.Words.Word.TextSubstitutionBegin && lxsScanningTextDepth % 2 == 0)
                    {
                        if (lxsScanningTextDepth == 0)
                        {
                            FeedCharIntoLexer(StringEnd);
                            FeedCharIntoLexer(' ');
                            FeedCharIntoLexer(TextSubstitutionSeparator);
                            c = ' ';
                            GoDeeper();
                        }
                        else
                        {
                            GoDeeper();
                        }
                    }
                }
                // Soak up whitespace around line breaks inside a literal string
                if (lxsStringSoakUpSpacesMode)
                {
                    switch (c)
                    {
                        case ' ':
                        case '\t':
                            c = lexerWorkspace[lexerHwm - 1];
                            lexerHwm--;
                            break;
                        case '\n':
                            lexerWorkspace[lexerHwm - 1] = Characters.NewlineInString;
                            c = Characters.NewlineInString;
                            break;
                        default:
                            lxsStringSoakUpSpacesMode = false;
                            break;
                    }
                }
                if (c == '\n')
                {
                    while (IsWhitespace(lexerWorkspace[lexerHwm - 1])) lexerHwm--;
                    lxsStringSoakUpSpacesMode = true;
                }
            }
        }

        if (!lxsLiteralMode && IsWhitespace(c))
        {
            // Admire the texture of the whitespace
            if (c == '\t')
            {
                lxsNumberOfTabStops++;
                if (lxsMostSignificantSpaceChar != '\n') lxsMostSignificantSpaceChar = '\t';
            }
            if (c == '\n')
            {
                lxsNumberOfTabStops = 0;
                lxsMostSignificantSpaceChar = '\n';
            }
            if (!AtWordStart) CompleteCurrentWord();
            if (c == '\n')
            {
                // Line break outside a literal
                if (lxsThisLineIsEmptySoFar)
                {
                    foreach (var pc in Vocabulary.ParagraphBreak) FeedCharIntoLexer(pc);
                    FeedCharIntoLexer(' ');
                }
                lxsThisLineIsEmptySoFar = true;
            }
        }
        else
        {
            // Not whitespace, so feed a non-whitespace character into the current word
            if (lxsScanningTextDepth > 0)
            {
                if (lxsScanningTextDepth % 2 == 1)
                {
                    if (c == InnerStringBegin)
                    {
                        if (lxsScanningTextDepth == 1) c = StringBegin;
                        GoDeeper();
                    }
                }
                else
                {
                    if (c == InnerStringEnd)
                    {
                        if (lxsScanningTextDepth == 2) c = StringEnd;
                        GoShallower();
                    }
                }
            }

            lexerWorkspace[lexerHwm++] = c;

            // Force string division at the end of a text substitution, if necessary
            if (LexerDivideStringsAtTextSubstitutions)
            {
                if (c == Quiddity.Words.Word.TextSubstitutionEnd && lxsScanningTextDepth % 2 == 1)
                {
                    if (lxsScanningTextDepth == 1)
                    {
                        GoShallower();
                        lexerWorkspace[lexerHwm - 1] = TextSubstitutionSeparator;
                        FeedCharIntoLexer(' ');
                        FeedCharIntoLexer(StringBegin);
                    }
                    else
                    {
                        GoShallower();
                    }
                }
            }

            if (lxsThisWordIsEmptySoFar)
            {
                // Note the significance of this word's break
                if ((lxsThisLineIsEmptySoFar || lxsMostSignificantSpaceChar == '\n') && lxsNumberOfTabStops >= 1)
                    lwArray[LexerWordcount].Break = BreakCharForIndents(lxsNumberOfTabStops);
                else
                    lwArray[LexerWordcount].Break = (int)lxsMostSignificantSpaceChar;
                lxsMostSignificantSpaceChar = ' ';
                lxsNumberOfTabStops = 0;

                // Contemplate entering literal mode
                switch (c)
                {
                    case CommentBegin:
                        lxsLiteralMode = true;
                        lxsKindOfWord = CommentKW;
                        lxsCommentNesting = 1;
                        break;
                    case StringBegin:
                        lxsLiteralMode = true;
                        lxsKindOfWord = StringKW;
                        break;
                    case Inform6EscapeBegin2:
                        if (lxsPreviousCharInRawFeed != Inform6EscapeBegin1 || !LexerAllowI6Escapes) break;
                        lxsLiteralMode = true;
                        lxsKindOfWord = I6InclusionKW;
                        if (LexerWordcount > 0)
                        {
                            lwArray[LexerWordcount - 1].Text = OpenI6Text;
                            lwArray[LexerWordcount - 1].RawText = OpenI6Text;
                            w.Vocabulary.IdentifyWord(LexerWordcount - 1);
                        }
                        lexerHwm--;
                        break;
                }
            }

            lxsThisWordIsEmptySoFar = false;
            lxsThisLineIsEmptySoFar = false;
        }
    }

    /// <summary>Completes the word being lexed, if it is to be kept, and starts a fresh one.</summary>
    private void CompleteCurrentWord()
    {
        lexerWorkspace[lexerHwm++] = 0;
        var word = new WideText(lexerWordBuffer, lexerWord);

        if (LexerWaitForDashes && Wide.Cmp(word.AsSpan(), DashesText) == 0)
            LexerWaitForDashes = false;

        if (!LexerWaitForDashes && lxsKindOfWord != CommentKW)
        {
            // Issue problem message and truncate if over maximum length for what it is
            int len = word.Length, maxLen = MaxWordLength;
            if (lxsKindOfWord == StringKW) maxLen = MaxStringLength;
            if (lxsKindOfWord == I6InclusionKW) maxLen = MaxVerbatimLength;

            if (len > maxLen)
            {
                word.Set(maxLen, 0);
                if (lxsKindOfWord == StringKW)
                {
                    LexerProblemHandler(StringTooLongLexerError, null, word);
                }
                else if (lxsKindOfWord == I6InclusionKW)
                {
                    word.Set(100, 0);
                    LexerProblemHandler(I6TooLongLexerError, null, word);
                }
                else
                {
                    LexerProblemHandler(WordTooLongLexerError, null, word);
                }
            }

            // Store everything about the word except its break, which we already know
            lwArray[LexerWordcount].RawText = word;
            lwArray[LexerWordcount].Source = LexerPosition;

            if (lxsKindOfWord == OrdinaryKW)
            {
                lwArray[LexerWordcount].Text = new WideText(lexerWorkspace, lexerHwm);
                for (var i = 0; word[i] != 0; i++) lexerWorkspace[lexerHwm++] = Characters.ToLower(word[i]);
                lexerWorkspace[lexerHwm++] = 0;
            }
            else
            {
                lwArray[LexerWordcount].Text = lwArray[LexerWordcount].RawText;
            }

            w.Vocabulary.IdentifyWord(LexerWordcount);

            LexerWordcount++;
            EnsureSpaceUpTo(LexerWordcount);
        }

        lexerWordBuffer = lexerWorkspace;
        lexerWord = lexerHwm;
        lxsThisWordIsEmptySoFar = true;
        lxsKindOfWord = OrdinaryKW;
    }

    private static readonly uint[] DashesText = ['-', '-', '-', '-', 0];

    /// <summary>
    /// Copies the words of a wording to the end of the word array, so that they can be
    /// changed without affecting the originals; returns the copy.
    /// </summary>
    public Wording SpliceWords(Wording wd)
    {
        var l = Wordings.Length(wd);
        EnsureSpaceUpTo(LexerWordcount + l);
        for (var i = 0; i < l; i++) WordCopy(LexerWordcount + i, Wordings.FirstWn(wd) + i);
        var n = Wordings.New(LexerWordcount, LexerWordcount + l - 1);
        LexerWordcount += l;
        return n;
    }

    /// <summary>Reports a lexer error, through <see cref="ProblemCallback"/> if one is set.</summary>
    public void LexerProblemHandler(int err, TextStream? details, WideText word)
    {
        if (ProblemCallback is not null)
        {
            ProblemCallback(err, details, word);
            return;
        }
        var f = w.Foundation;
        if (err == MemoryOutLexerError)
            f.Errors.Fatal("Out of memory: unable to create lexer workspace");
        var wordT = Str.New();
        if (!word.IsNull) f.WriteTo(wordT, "%w", word);
        switch (err)
        {
            case StringTooLongLexerError:
                f.Errors.WithText("Too much text in quotation marks: %S", wordT);
                break;
            case WordTooLongLexerError:
                f.Errors.WithText("Word too long: %S", wordT);
                break;
            case I6TooLongLexerError:
                f.Errors.WithText("I6 inclusion too long: %S", wordT);
                break;
            case StringNeverEndsLexerError:
                f.Errors.WithText("Quoted text never ends: %S", details);
                break;
            case CommentNeverEndsLexerError:
                f.Errors.WithText("Square-bracketed text never ends: %S", details);
                break;
            case I6NeverEndsLexerError:
                f.Errors.WithText("I6 inclusion text never ends: %S", details);
                break;
            default:
                InternalErrorException.Raise("unknown lexer error", "services/words-module/Chapter 3/Lexer.w", 1280);
                break;
        }
    }

    /// <summary>Logs every word lexed so far.</summary>
    public void LogLexerOutput()
    {
        var f = w.Foundation;
        f.Log("Entire lexer output to date:\n");
        for (var i = 0; i < LexerWordcount; i++)
            f.Log("%d: <%+N> <%N> <%02x>\n", i, i, i, BreakBefore(i));
        f.Log("------\n");
    }
}
