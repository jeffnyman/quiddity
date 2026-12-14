// Ported from Inform 7, if module: Chapter 5/Command Grammar Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>cg_line</c>.</summary>
public sealed class CgLine : Allocated
{
    public CgLine? NextLine;
    public CgLine? SortedNextLine;
    public int GeneralSortBonus;
    public int UnderstandingSortBonus;
    public ParseNode? WhereGrammarSpecified;
    public int OriginalText;
    public CgToken? Tokens;
    public int LexemeCount;
    public DeterminationType CglType = new();
    public Wording UnderstandWhenText;
    public PcalcProp? UnderstandWhenProp;
    public int Pluralised;
    public ActionName? ResultingAction;
    public int Reversed;
    public int Mistaken;
    public Wording MistakeResponseText;
    public CgLineCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int UncalculatedBonus = -1000000; // UNCALCULATED_BONUS
    public const int CglScoreTokenRange = 10; // CGL_SCORE_TOKEN_RANGE
    public const int CglScoreBump = 100; // CGL_SCORE_BUMP
}

public sealed partial class IFNonterminals
{
    private int UnderstandConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_WhenAction", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 177),
                    "the condition after 'when' involves the current action",
                    "but this can never work, because when Inform is still trying to " +
                    "understand a command, the current action isn't yet decided on.");
                xp = null;
                break;
            case 2:
                CGLines.BadWhenProblem(cm);
                xp = null;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class CGLines
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Command Grammar Lines.w", line);

    // Upstream's LOOP_THROUGH_CG_TOKENS.
    internal static IEnumerable<CgToken> Tokens(CgLine cgl)
    {
        for (var cgt = cgl.Tokens; cgt is not null; cgt = cgt.NextToken) yield return cgt;
    }

    internal static void BadWhenProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_BadWhen", 183),
            "the condition after 'when' makes no sense to me",
            "although otherwise this worked - it is only the part after 'when' " +
            "which I can't follow.");

    public static CgLine? New(CompilerModule cm, Wording W, ActionName? ac, CgToken? tokenList, int reversed, int pluralised)
    {
        if (tokenList is null) InternalErrorException.Raise("no token list for CGL", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 49);
        var cgl = cm.Foundation.Memory.Create<CgLine>();
        cgl.NextLine = null;
        cgl.SortedNextLine = null;
        cgl.GeneralSortBonus = IFModule.UncalculatedBonus;
        cgl.UnderstandingSortBonus = IFModule.UncalculatedBonus;
        cgl.WhereGrammarSpecified = cm.Syntax.CurrentSentence;
        cgl.OriginalText = Wordings.FirstWn(W);
        cgl.Tokens = tokenList;
        cgl.LexemeCount = -1;

        cgl.CglType = DeterminationTypes.New(cm)!;
        cgl.UnderstandWhenText = Wordings.EmptyWording;
        cgl.UnderstandWhenProp = null;

        cgl.Pluralised = pluralised;

        cgl.ResultingAction = ac;
        cgl.Reversed = reversed;
        cgl.Mistaken = 0;
        cgl.MistakeResponseText = Wordings.EmptyWording;

        cgl.CompilationData = RTCommandGrammarLines.NewCompilationData(cm, cgl)!;

        if (ac is not null) Actions.AddGl(cm, ac, cgl);
        return cgl;
    }

    public static int ListLength(CompilerModule cm, CommandGrammar? cg)
    {
        var c = 0;
        foreach (var _ in CommandGrammars.UnsortedLines(cg!)) c++;
        return c;
    }

    public static void ListAdd(CompilerModule cm, CommandGrammar? cg, CgLine? newGl)
    {
        if (cg!.SortedFirstLine is not null) InternalErrorException.Raise("too late to add lines to CG", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 113);
        newGl!.NextLine = null;
        if (cg.FirstLine is null)
        {
            cg.FirstLine = newGl;
        }
        else
        {
            var posn = cg.FirstLine;
            while (posn.NextLine is not null) posn = posn.NextLine;
            posn.NextLine = newGl;
        }
    }

    public static void ListRemove(CompilerModule cm, CommandGrammar? cg, ActionName? find)
    {
        if (cg!.SortedFirstLine is not null) InternalErrorException.Raise("too late to remove lines from CG", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 128);
        CgLine? prev = null, posn = cg.FirstLine;
        while (posn is not null)
        {
            if (posn.ResultingAction == find)
            {
                cm.Foundation.LogIf(IFModule.GrammarConstructionDa, "Removing grammar line: $g\n", posn);
                if (prev is not null) prev.NextLine = posn.NextLine;
                else cg.FirstLine = posn.NextLine;
            }
            else
            {
                prev = posn;
            }
            posn = posn.NextLine;
        }
    }

    public static void Log(CompilerModule cm, CgLine? cgl) =>
        cm.Foundation.Log("<CGL%d:%W>", cgl!.AllocationId, Wordings.OneWord(cgl.OriginalText));

    public static void SetSingleTerm(CompilerModule cm, CgLine? cgl, ParseNode? cglValue) =>
        DeterminationTypes.SetSingleTerm(cm, cgl!.CglType, cglValue);

    public static void SetUnderstandWhen(CompilerModule cm, CgLine? cgl, Wording W) => cgl!.UnderstandWhenText = W;

    public static ParseNode? GetUnderstandCond(CompilerModule cm, CgLine? cgl)
    {
        if (Wordings.Nonempty(cgl!.UnderstandWhenText))
        {
            cm.Syntax.CurrentSentence = cgl.WhereGrammarSpecified;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.UnderstandCondition,
                cgl.UnderstandWhenText) != 0)
            {
                var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                if (spec is not null && Dash.ValidateConditionalClause(cm, spec) == 0)
                {
                    BadWhenProblem(cm);
                    spec = null;
                }
                return spec;
            }
        }
        return null;
    }

    public static void SetUnderstandProp(CompilerModule cm, CgLine? cgl, PcalcProp? prop) =>
        cgl!.UnderstandWhenProp = prop;

    public static int Conditional(CompilerModule cm, CgLine? cgl)
    {
        if (Wordings.Nonempty(cgl!.UnderstandWhenText) || cgl.UnderstandWhenProp is not null)
            return 1;
        return 0;
    }

    public static void SetMistake(CompilerModule cm, CgLine? cgl, Wording MW)
    {
        cgl!.Mistaken = 1;
        cgl.MistakeResponseText = MW;
    }

    public static int CglContainsSingleUnconditionalWord(CompilerModule cm, CgLine? cgl)
    {
        if (cgl!.Tokens is not null
            && cgl.Tokens.NextToken is null
            && cgl.Tokens.SlashClass == 0
            && CGTokens.IsLiteral(cm, cgl.Tokens) != 0
            && cgl.Pluralised == 0
            && Conditional(cm, cgl) == 0)
            return Wordings.FirstWn(CGTokens.Text(cm, cgl.Tokens));
        return -1;
    }

    private static bool IsWord(CompilerModule cm, CgToken cgt, VocabularyEntry v) =>
        Wordings.Length(CGTokens.Text(cm, cgt)) == 1 &&
        cm.Words.Lexer.Word(Wordings.FirstWn(CGTokens.Text(cm, cgt))) == v;

    public static void Slash(CompilerModule cm, CommandGrammar? cg)
    {
        foreach (var cgl in CommandGrammars.UnsortedLines(cg!))
        {
            cm.Syntax.CurrentSentence = cgl.WhereGrammarSpecified;
            // Annotate the CG tokens with slash-class and slash-dash-dash
            for (var cgt = cgl.Tokens; cgt is not null; cgt = cgt.NextToken) cgt.SlashClass = 0;

            var alternativesGroup = 0;
            CgToken? classStart = null;
            for (var cgt = cgl.Tokens; cgt is not null; cgt = cgt.NextToken)
            {
                if (cgt.NextToken is not null && IsWord(cm, cgt.NextToken, cm.Words.Vocabulary.ForwardSlashV))
                {
                    if (cgt.SlashClass == 0)
                    {
                        classStart = cgt; alternativesGroup++;
                        classStart.SlashDashDash = 0;
                    }
                    cgt.SlashClass = alternativesGroup;
                    if (cgt.NextToken.NextToken is not null)
                        cgt.NextToken.NextToken.SlashClass = alternativesGroup;
                    if (cgt.NextToken.NextToken is not null &&
                        IsWord(cm, cgt.NextToken.NextToken, cm.Words.Vocabulary.DoubleDashV))
                    {
                        classStart!.SlashDashDash = 1;
                        cgt.NextToken = cgt.NextToken.NextToken.NextToken;
                    }
                    else
                    {
                        cgt.NextToken = cgt.NextToken.NextToken;
                    }
                }
            }
            // Throw a problem if slash has been used with non-literal tokens
            for (var cgt = cgl.Tokens; cgt is not null; cgt = cgt.NextToken)
                if (cgt.SlashClass > 0 && CGTokens.IsLiteral(cm, cgt) == 0)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_OverAmbitiousSlash", 347),
                        "the slash '/' can only be used between single literal words",
                        "so 'underneath/under/beneath' is allowed but 'beneath/[florid " +
                        "ways to say under]/under' isn't.");
                    break;
                }
            // Calculate the lexeme count
            cgl.LexemeCount = 0;
            for (var cgt = cgl.Tokens; cgt is not null; cgt = cgt.NextToken)
            {
                var i = cgt.SlashClass;
                if (i > 0)
                    while (cgt.NextToken is not null && cgt.NextToken.SlashClass == i)
                        cgt = cgt.NextToken;
                cgl.LexemeCount++;
            }
            if (cg!.CgIs != IFModule.CgIsCommand && cg.CgIs != IFModule.CgIsToken)
            {
                // Throw a problem if the line could match the empty text
                var possiblyEmpty = true;
                for (var cgt = cgl.Tokens; cgt is not null; cgt = cgt.NextToken)
                {
                    var i = cgt.SlashClass;
                    if (i == 0) possiblyEmpty = false;
                    else
                    {
                        var dashdashed = false;
                        while (true)
                        {
                            if (cgt.SlashDashDash != 0) dashdashed = true;
                            if (cgt.NextToken is not null && cgt.NextToken.SlashClass == i) cgt = cgt.NextToken;
                            else break;
                        }
                        if (!dashdashed) possiblyEmpty = false;
                    }
                }
                if (possiblyEmpty)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_EmptyUnderstandLine", 409),
                        "the optional '--' word has been used here in such a way that it " +
                        "would be possible for a completely empty phrase to be understood " +
                        "in this context",
                        "but that isn't allowed.");
            }
        }
    }

    public static void CglDetermine(CompilerModule cm, CgLine? cgl, CommandGrammar? cg, int depth)
    {
        var f = cm.Foundation;
        f.LogIf(IFModule.GrammarConstructionDa, "Determining $g\n", cgl);
        Streams.Indent(f.DebugLog);
        var initialProblemCount = f.Errors.ProblemCount;
        cm.Syntax.CurrentSentence = cgl!.WhereGrammarSpecified;
        cgl.UnderstandingSortBonus = 0;
        cgl.GeneralSortBonus = 0;

        var first = cgl.Tokens;
        if (CommandGrammars.CgIsGenuinelyVerbal(cm, cg) != 0 && first is not null)
            first = first.NextToken;

        var lineLength = 0;
        for (var cgt = first; cgt is not null; cgt = cgt.NextToken) lineLength++;

        var multiples = 0;
        // Make the actual calculations
        {
            int nullsCount = 0, pos = 0;
            for (var cgt = first; cgt is not null; cgt = cgt.NextToken)
            {
                var spec = CGTokens.Determine(cm, cgt, depth);
                var score = CGTokens.ScoreBonus(cm, cgt);
                if (score < 0 || score >= IFModule.CglScoreTokenRange)
                    InternalErrorException.Raise("token score out of range", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 487);
                f.LogIf(IFModule.GrammarConstructionDa, "token %d/%d: <%W> --> $P (score %d)\n",
                    pos + 1, lineLength, CGTokens.Text(cm, cgt), spec, score);
                if (spec is not null)
                {
                    // Bump the understanding sort bonus
                    if (Specifications.IsKindLike(cm, spec) != 0 &&
                        cm.Kinds.KUnderstanding is not null &&
                        Quiddity.Kinds.Kinds.Eq(Specifications.ToKind(cm, spec), cm.Kinds.KUnderstanding))
                    {
                        var usbContribution = pos - IFModule.CglScoreBump;
                        if (usbContribution >= 0) usbContribution = -1;
                        usbContribution = IFModule.CglScoreBump * usbContribution + (lineLength - 1 - pos);
                        cgl.UnderstandingSortBonus += usbContribution;
                    }
                    var scoreMultiplier = 1;
                    if (DeterminationTypes.GetNoValuesDescribed(cm, cgl.CglType) == 0)
                        scoreMultiplier = IFModule.CglScoreTokenRange;
                    DeterminationTypes.AddTerm(cm, cgl.CglType, spec, CGTokens.IsMultiple(cm, cgt));
                    cgl.GeneralSortBonus += score * scoreMultiplier;
                }
                else nullsCount++;

                if (CGTokens.IsMultiple(cm, cgt) != 0) multiples++;
                pos++;
            }
            if (nullsCount == lineLength)
                cgl.GeneralSortBonus = IFModule.CglScoreBump * nullsCount;
        }
        // Issue problems for any sufficiently bad lines (this returns early as upstream does)
        if (!CheckLine(cm, cgl, cg!, first, multiples, initialProblemCount)) return;

        Streams.Outdent(f.DebugLog);
        if (f.DebuggingLog.AspectSwitchedOn(IFModule.GrammarConstructionDa))
        {
            f.Log("dt = "); DeterminationTypes.Log(cm, cgl.CglType);
            f.Log(", lexeme count %d, sort bonus %d, understanding sort bonus %d\n",
                cgl.LexemeCount, cgl.GeneralSortBonus, cgl.UnderstandingSortBonus);
        }
    }

    // Upstream's paragraph "Issue problems for any sufficiently bad lines": false where it returns.
    private static bool CheckLine(CompilerModule cm, CgLine cgl, CommandGrammar cg, CgToken? first,
        int multiples, int initialProblemCount)
    {
        var f = cm.Foundation;
        if (multiples > 1)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_MultipleMultiples", 523),
                "there can be at most one token in any line which can match multiple things",
                "so you'll have to remove one of the 'things' tokens and make it a 'something' " +
                "instead.");

        if (cg.CgIs != IFModule.CgIsCommand &&
            DeterminationTypes.GetNoValuesDescribed(cm, cgl.CglType) >= 2)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TwoValuedToken", 530),
                "there can be at most one varying part in the definition of a named token",
                "so 'Understand \"button [a number]\" as \"[button indication]\"' is allowed " +
                "but 'Understand \"button [a number] on [something]\" as \"[button " +
                "indication]\"' is not.");

        if (cgl.Reversed != 0 &&
            DeterminationTypes.GetNoValuesDescribed(cm, cgl.CglType) < 2)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_CantReverseOne", 538),
                "you can't use a 'reversed' action when you supply fewer than two values for " +
                "it to apply to",
                "since reversal is the process of exchanging them.");
        }
        if (cgl.Tokens is not null && cgl.Tokens.SlashClass != 0 &&
            CommandGrammars.CgIsGenuinelyVerbal(cm, cg) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_SlashedCommand", 545),
                "at present you're not allowed to use a / between command words at the " +
                "start of a line",
                "so 'put/interpose/insert [something]' is out.");
            return false;
        }

        for (var cgt = first; cgt is not null; cgt = cgt.NextToken)
        {
            if (CGTokens.IsTopic(cm, cgt) != 0 && cgt.NextToken is not null &&
                CGTokens.IsLiteral(cm, cgt.NextToken) == 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TextFollowedBy", 555),
                    "a '[text]' token must either match the end of some text, or be followed " +
                    "by definitely known wording",
                    "since otherwise the run-time parser isn't good enough to make sense of " +
                    "things.");
            }
            if (cgt.TokenRelation is not null && cg.CgIs != IFModule.CgIsSubject && f.Errors.ProblemCount == 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_GrammarObjectlessRelation", 563),
                    "a grammar token in an 'Understand...' can only be based on a relation if it " +
                    "is to understand the name of a room or thing",
                    "since otherwise there is nothing for the relation to be with.");
            }
        }

        if (initialProblemCount == f.Errors.ProblemCount)
        {
            var tokenValues = 0;
            var tokenValueKinds = new Kind?[2];
            for (var token = cgl.Tokens; token is not null; token = token.NextToken)
            {
                var codeMode = 1; if (cg.CgIs == IFModule.CgIsCommand) codeMode = 0;
                var consultMode = cg.CgIs == IFModule.CgIsConsult ? 1 : 0;
                var K = CGTokens.VerifyAndFindKind(cm, token, codeMode, consultMode);
                if (K is not null)
                {
                    if (tokenValues == 2) InternalErrorException.Raise("too many value-producing tokens", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 579);
                    tokenValueKinds[tokenValues++] = K;
                }
            }
            if (cgl.Reversed != 0)
            {
                (tokenValueKinds[0], tokenValueKinds[1]) = (tokenValueKinds[1], tokenValueKinds[0]);
            }
            if (initialProblemCount == f.Errors.ProblemCount)
                if (cg.CgIs == IFModule.CgIsCommand && cgl.Mistaken == 0)
                    IfActionSemantics.CheckValidApplication(cm, cgl.ResultingAction, tokenValues, tokenValueKinds);
        }
        return true;
    }

    public static CgLine? ListSort(CompilerModule cm, CommandGrammar? cg)
    {
        var unsortedHead = cg!.FirstLine;
        if (unsortedHead is null) return null;

        var sortedHead = unsortedHead;
        sortedHead.SortedNextLine = null;

        var cgl = unsortedHead;
        while (cgl.NextLine is not null)
        {
            cgl = cgl.NextLine;
            CgLine? cgl2 = sortedHead;
            if (CgLineMustPrecede(cm, cg, cgl, cgl2) != 0)
            {
                sortedHead = cgl;
                cgl.SortedNextLine = cgl2;
                continue;
            }
            while (cgl2 is not null)
            {
                var cgl3 = cgl2;
                cgl2 = cgl2.SortedNextLine;
                if (cgl2 is null)
                {
                    cgl3.SortedNextLine = cgl;
                    break;
                }
                if (CgLineMustPrecede(cm, cg, cgl, cgl2) != 0)
                {
                    cgl3.SortedNextLine = cgl;
                    cgl.SortedNextLine = cgl2;
                    break;
                }
            }
        }
        return sortedHead;
    }

    public static int CgLineMustPrecede(CompilerModule cm, CommandGrammar? cg, CgLine? L1, CgLine? L2)
    {
        if (L1 is null || L2 is null)
            InternalErrorException.Raise("tried to sort null CGLs", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 675);
        if (L1!.LexemeCount == -1 || L2!.LexemeCount == -1)
            InternalErrorException.Raise("tried to sort unslashed CGLs", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 677);
        if (L1.GeneralSortBonus == IFModule.UncalculatedBonus ||
            L2!.GeneralSortBonus == IFModule.UncalculatedBonus)
            InternalErrorException.Raise("tried to sort uncalculated CGLs", "inform7/if-module/Chapter 5/Command Grammar Lines.w", 680);
        if (L1 == L2) return 0;
        if (L1.UnderstandingSortBonus > L2!.UnderstandingSortBonus) return 1;
        if (L1.UnderstandingSortBonus < L2.UnderstandingSortBonus) return 0;
        if (cg!.CgIs == IFModule.CgIsCommand)
        {
            if (L1.LexemeCount < L2.LexemeCount) return 1;
            if (L1.LexemeCount > L2.LexemeCount) return 0;
        }
        else
        {
            if (L1.LexemeCount < L2.LexemeCount) return 0;
            if (L1.LexemeCount > L2.LexemeCount) return 1;
        }
        if (L1.Mistaken != 0 && L2.Mistaken == 0) return 1;
        if (L1.Mistaken == 0 && L2.Mistaken != 0) return 0;
        if (L1.GeneralSortBonus > L2.GeneralSortBonus) return 1;
        if (L1.GeneralSortBonus < L2.GeneralSortBonus) return 0;
        var cs = DeterminationTypes.MustPrecede(cm, L1.CglType, L2.CglType);
        if (cs != 2) return cs;
        if (Conditional(cm, L1) != 0 && Conditional(cm, L2) == 0) return 1;
        if (Conditional(cm, L1) == 0 && Conditional(cm, L2) != 0) return 0;
        if (L1.AllocationId < L2.AllocationId) return 1;
        return 0;
    }
}
