// Ported from Inform 7, values module: Chapter 4/Parse Invocations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using LP = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public IdBody? LastPhraseWithProblemOnPrototype; // last_phrase_with_problem_on_prototype
}

public static partial class ParseInvocations
{
    private const string ParseInvocationsW = "inform7/values-module/Chapter 4/Parse Invocations.w";

    /// <summary>Registers the prototype wording of a phrase definition in the lexicon, under the right meaning code.</summary>
    public static void RegisterExcerpt(CompilerModule cm, IdBody? idb)
    {
        var typeData = idb!.TypeData;
        var W = typeData.RegistrationText;
        if (Wordings.Empty(W)) return;
        cm.Foundation.LogIf(ImperativeModule.PhraseRegistrationDa, "Register phrase <%W> with type:\n$h", W, typeData);
        if (IDTypeData.IsASayPhrase(cm, idb) != 0)
        {
            RegisterPhrasal(cm, ValuesModule.SayPhraseMc, idb, Wordings.TrimFirstWord(W));
        }
        else
        {
            switch (IDTypeData.GetMor(cm, typeData))
            {
                case AssertionsModule.DecidesNothingMor:
                    if (typeData.AsInline.BlockFollows != AssertionsModule.NoBlockFollows)
                        W = Wordings.TrimLastWord(W);
                    RegisterPhrasal(cm, ValuesModule.VoidPhraseMc, idb, W);
                    break;
                case AssertionsModule.DecidesConditionMor:
                    RegisterPhrasal(cm, ValuesModule.CondPhraseMc, idb, W);
                    break;
                case AssertionsModule.DecidesValueMor:
                    RegisterPhrasal(cm, ValuesModule.ValuePhraseMc, idb, W);
                    break;
            }
        }
    }

    private static bool ProblemOnPrototype(CompilerModule cm, IdBody? idb, string sigil, int line,
        string message, string explanation)
    {
        if (idb != cm.Values.LastPhraseWithProblemOnPrototype)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil(sigil, ParseInvocationsW, line), message, explanation);
            cm.Values.LastPhraseWithProblemOnPrototype = idb;
        }
        return true;
    }

    public static void RegisterPhrasal(CompilerModule cm, uint phraseMc, IdBody? idb, Wording W)
    {
        var lexer = cm.Words.Lexer;
        var voc = cm.Words.Vocabulary;
        // Vet the phrase for an unfortunate prototype
        {
            int bl = 0, fixedWords = 0;
            var backticked = false;
            if (phraseMc == ValuesModule.SayPhraseMc) fixedWords++;
            if (Wordings.Nonempty(W))
                for (var i = W.First; i <= W.Last; i++)
                {
                    if (lexer.Word(i) == voc.OpenBracketV) bl++;
                    else if (lexer.Word(i) == voc.CloseBracketV) bl--;
                    else if (bl == 0)
                    {
                        fixedWords++;
                        if (voc.TestFlags(i, Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0)
                        {
                            ProblemOnPrototype(cm, idb, "PM_QuotedInPhrase", 95,
                                "phrases can't be defined with quoted text as part of the fixed wording",
                                "so something like 'To go \"voluntarily\" to jail: ...' is not allowed.");
                            return;
                        }
                        var p = lexer.WordText(i);
                        for (var j = 0; p[j] != 0; j++)
                            if (p[j] == '`')
                                backticked = true;
                    }
                    if (i < Wordings.LastWn(W) &&
                        lexer.Word(i) == voc.CloseBracketV && lexer.Word(i + 1) == voc.OpenBracketV)
                    {
                        ProblemOnPrototype(cm, idb, "PM_AdjacentTokens", 104,
                            "phrases can't be defined so that they have two bracketed varying elements " +
                            "immediately next to each other",
                            "but instead need at least one fixed word in between. Thus 'To combine " +
                            "(X - a number) (Y - a number)' is not allowed, but 'To combine (X - a " +
                            "number) with (Y - a number)' works because of the 'with' dividing the " +
                            "bracketed terms X and Y.");
                        return;
                    }
                    if (backticked)
                    {
                        ProblemOnPrototype(cm, idb, "PM_MustNotBeBackticked", 127,
                            "a 'To...' phrase's wording cannot include a backtick character",
                            "that is, `. (This is to avoid ambiguities in text substitutions.)");
                        return;
                    }
                }
            if (fixedWords == 0)
            {
                ProblemOnPrototype(cm, idb, "PM_MustBeOneWord", 117,
                    "a 'To...' phrase must contain at least one fixed word",
                    "that is, one word other than the bracketed variables. So a declaration " +
                    "like 'To (N - number): ...' is not allowed.");
                return;
            }
        }
        // Process any slashed alternatives
        {
            var bl = 0;
            if (Wordings.Nonempty(W))
                for (var i = W.First; i <= W.Last; i++)
                {
                    if (lexer.Word(i) == voc.OpenBracketV) bl++;
                    else if (lexer.Word(i) == voc.CloseBracketV) bl--;
                    else if (bl == 0)
                    {
                        var p = phraseMc == ValuesModule.SayPhraseMc ? lexer.WordRawText(i) : lexer.WordText(i);
                        for (var j = 0; p[j] != 0; j++)
                            if (j > 0 && p[j - 1] != '/' && p[j] == '/' && p[j + 1] != 0 && p[j + 1] != '/')
                            {
                                RegisterSlashedForms(cm, phraseMc, idb, W, i, p, j);
                                return;
                            }
                    }
                }
        }
        // Actually register this version of the phrase
        cm.Foundation.LogIf(ImperativeModule.PhraseRegistrationDa,
            "Register phrasal on <%W> with mc %08x\n", W, phraseMc);
        Quiddity.Lexicon.Lexicon.Register(cm.Lexicon, phraseMc, W, idb);
    }

    /// <summary>Upstream's paragraph "Register both slashed alternatives, not this".</summary>
    private static void RegisterSlashedForms(CompilerModule cm, uint phraseMc, IdBody? idb, Wording W,
        int i, WideText p, int j)
    {
        var aForm = Str.New();
        var bForm = Str.New();
        // Set the A form and B form text streams
        for (var k = 0; k < j; k++) Streams.PutC(p[k], aForm);
        for (var k = j + 1; p[k] != 0; k++) Streams.PutC(p[k], bForm);
        if (Str.EqWideString(aForm, "--")) Str.Clear(aForm);
        if (Str.EqWideString(bForm, "--")) Str.Clear(bForm);
        // Check that the A form is not say
        if (Str.EqWideString(aForm, "say") &&
            i == Wordings.FirstWn(W) && phraseMc != ValuesModule.SayPhraseMc)
            if (idb != cm.Values.LastPhraseWithProblemOnPrototype)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_SaySlashed", ParseInvocationsW, 206),
                    "'say' is not allowed as the first word of a phrase",
                    "even when presented as one of a number of slashed alternatives. " +
                    "(This is because 'say' is reserved for creating text substitutions.)");
                cm.Values.LastPhraseWithProblemOnPrototype = idb;
            }

        Wording AW, BW;
        // Construct the A and B wordings
        var feeds = cm.Words.Feeds;
        var id = feeds.Begin();
        if (i > Wordings.FirstWn(W)) feeds.FeedWording(Wordings.UpTo(W, i - 1));
        if (Str.Len(aForm) > 0) feeds.FeedTextExpandingStrings(aForm);
        if (i < Wordings.LastWn(W)) feeds.FeedWording(Wordings.From(W, i + 1));
        AW = feeds.End(id);

        id = feeds.Begin();
        if (i > Wordings.FirstWn(W)) feeds.FeedWording(Wordings.UpTo(W, i - 1));
        if (Str.Len(bForm) > 0) feeds.FeedTextExpandingStrings(bForm);
        if (i < Wordings.LastWn(W)) feeds.FeedWording(Wordings.From(W, i + 1));
        BW = feeds.End(id);

        if (Wordings.Nonempty(AW)) RegisterPhrasal(cm, phraseMc, idb, AW);
        if (Wordings.Nonempty(BW)) RegisterPhrasal(cm, phraseMc, idb, BW);
    }

    /// <summary>
    /// Converts the lexicon's parse of a phrase usage into an invocation, with one token
    /// for each bracketed varying element, each still unparsed.
    /// </summary>
    public static ParseNode? ResultsAsInvocation(CompilerModule cm, IdBody? idb, ParseNode? p)
    {
        if (p is null) InternalErrorException.Raise("parse against null subtree", "inform7/values-module/Chapter 4/Parse Invocations.w", 247);
        var WW = Wordings.EmptyWording;
        var OW = Wordings.EmptyWording;
        var tokenText = new Wording[AssertionsModule.MaxTokensPerPhrase];
        var noTokens = 0;
        // Find the token wordings
        WW = Node.GetText(p);
        p = p!.Down;
        if (p is not null && Annotations.ReadInt(p, CoreModule.IsPhraseOptionAnnot) != 0)
        {
            OW = Node.GetText(p);
            p = p.Next;
        }
        for (; p is not null && noTokens < AssertionsModule.MaxTokensPerPhrase; p = p.Next)
        {
            if (Node.GetType(p) == NodeType.UnknownNt)
                tokenText[noTokens++] = Node.GetText(p);
            else InternalErrorException.Raise("Unexpected production in phrase args", "inform7/values-module/Chapter 4/Parse Invocations.w", 272);
        }
        if (noTokens > AssertionsModule.MaxTokensPerPhrase)
            LP.Fatal(cm.Problems, "MAX_TOKENS_PER_PHRASE exceeded");

        var inv = Invocations.New(cm, WW);
        Invocations.InvokeToPhrase(cm, inv, idb);
        for (var i = 0; i < noTokens; i++)
        {
            // Set up the token
            var typeData = idb!.TypeData;
            var toMatch = typeData.TokenSequence[i].ToMatch;
            var X = Articles.RemoveThe(cm.Linguistics, tokenText[i]);
            Kind? K = null;

            switch (typeData.TokenSequence[i].Construct)
            {
                case AssertionsModule.NewLocalIdtc:
                    toMatch = Specifications.FromKind(cm, cm.Kinds.KValue);
                    Invocations.AttachToken(cm, inv, i, (uint)CoreModule.NewLocalContextNt, X);
                    K = IDTypeData.TokenKind(cm, typeData, i);
                    break;
                case AssertionsModule.OldLocalIdtc:
                    toMatch = Specifications.FromKind(cm, cm.Kinds.KValue);
                    Invocations.AttachToken(cm, inv, i, (uint)CoreModule.LvalueLocalContextNt, X);
                    K = IDTypeData.TokenKind(cm, typeData, i);
                    break;
                case AssertionsModule.StorageIdtc:
                    Invocations.AttachToken(cm, inv, i, (uint)CoreModule.LvalueContextNt, X);
                    K = (Kind?)Annotations.ReadObject(toMatch, CoreModule.KindOfValueAnnot);
                    break;
                case AssertionsModule.TableRefIdtc:
                    Invocations.AttachToken(cm, inv, i, (uint)CoreModule.LvalueTrContextNt, X);
                    K = (Kind?)Annotations.ReadObject(toMatch, CoreModule.KindOfValueAnnot);
                    break;
                case AssertionsModule.ConditionIdtc:
                    Invocations.AttachToken(cm, inv, i, (uint)CoreModule.ConditionContextNt, X);
                    break;
                case AssertionsModule.VoidIdtc:
                    Invocations.AttachToken(cm, inv, i, (uint)CoreModule.VoidContextNt, X);
                    break;
                default:
                    if (Specifications.IsKindLike(cm, toMatch) != 0)
                    {
                        Invocations.AttachToken(cm, inv, i, (uint)CoreModule.RvalueContextNt, X);
                        K = Specifications.ToKind(cm, toMatch);
                    }
                    else if (Specifications.IsDescription(cm, toMatch) != 0)
                    {
                        Invocations.AttachToken(cm, inv, i, (uint)CoreModule.MatchingRvalueContextNt, X);
                        K = Specifications.ToKind(cm, toMatch);
                    }
                    else if (Node.Is(toMatch, (uint)CoreModule.ConstantNt))
                    {
                        Invocations.AttachToken(cm, inv, i, (uint)CoreModule.SpecificRvalueContextNt, X);
                        K = Specifications.ToKind(cm, toMatch);
                    }
                    else
                    {
                        Invocations.AttachToken(cm, inv, i, (uint)CoreModule.RvalueContextNt, X);
                    }
                    break;
            }

            Invocations.SetTokenToBeParsedAgainst(cm, inv, i, toMatch);
            if (K is not null) Invocations.SetKindRequiredByContext(cm, inv, i, K);
            var asParsed = Specifications.NewUNKNOWN(cm, X);
            Invocations.SetTokenAsParsed(cm, inv, i, asParsed);
        }
        if (Wordings.Nonempty(OW)) Invocations.SetPhraseOptions(cm, inv, OW);

        cm.Foundation.LogIf(cm.Kinds.MatchingDA, "Results as invocation: $e\n", inv);
        return inv;
    }

    /// <summary>Parses the text of each token of an invocation, in the context of what it is expected to be.</summary>
    public static void ParseWithinInv(CompilerModule cm, ParseNode? inv)
    {
        PreformCache.WarnOfChanges(cm.Syntax);
        var N = Invocations.GetNoTokens(cm, inv);
        for (var i = 0; i < N; i++)
        {
            var toMatch = Invocations.GetTokenToBeParsedAgainst(cm, inv, i);
            var cons = -1;
            var idb = (IdBody?)Annotations.ReadObject(inv, CoreModule.PhraseInvokedAnnot);
            if (idb is not null) cons = idb.TypeData.TokenSequence[i].Construct;
            if (toMatch is not null || cons == AssertionsModule.ConditionIdtc || cons == AssertionsModule.VoidIdtc)
            {
                var asParsed = Invocations.GetTokenAsParsed(cm, inv, i);
                var XW = Node.GetText(asParsed);
                // Parse the token in the context of its expected kind
                var v = cm.Values;
                var saveProbableNounPhraseContext = v.ProbableNounPhraseContext;
                v.ProbableNounPhraseContext = null;
                if (Specifications.IsKindLike(cm, toMatch) != 0)
                    v.ProbableNounPhraseContext = Specifications.ToKind(cm, toMatch);
                var saveLetEquationMode = v.LetEquationMode;
                v.LetEquationMode = IDTypeData.IsALetEquation(cm, idb);
                if (cm.If.KStoredAction is not null &&
                    Quiddity.Kinds.Kinds.Eq(v.ProbableNounPhraseContext, cm.If.KStoredAction))
                {
                    // Parse the action in a stored action context
                    var saved = ParseActionPatterns.EnterMode(cm, IFModule.PermitTryingOmission);
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, XW) != 0)
                    {
                        asParsed = AConditions.NewActionTESTVALUE(cm,
                            (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP, XW);
                    }
                    else
                    {
                        ParseActionPatterns.ExitMode(cm, IFModule.PermitTryingOmission);
                        asParsed = ParseTokenNormally(cm, toMatch, cons, XW, i, N);
                    }
                    ParseActionPatterns.RestoreMode(cm, saved);
                }
                else
                    asParsed = ParseTokenNormally(cm, toMatch, cons, XW, i, N);
                v.LetEquationMode = saveLetEquationMode;
                v.ProbableNounPhraseContext = saveProbableNounPhraseContext;
                Node.SetText(asParsed, XW);
                Invocations.SetTokenAsParsed(cm, inv, i, asParsed);
            }
        }
    }

    /// <summary>Upstream's paragraph "Parse the token normally".</summary>
    private static ParseNode? ParseTokenNormally(CompilerModule cm, ParseNode? toMatch, int cons, Wording XW, int i, int N)
    {
        var nts = cm.Values.Nonterminals;
        var preform = cm.Words.Preform;
        int t;
        if (Specifications.IsDescription(cm, toMatch) != 0) t = preform.ParseNtAgainstWordRange(nts.SValue, XW);
        else if (cons == AssertionsModule.ConditionIdtc) t = preform.ParseNtAgainstWordRange(nts.SCondition, XW);
        else if (cons == AssertionsModule.VoidIdtc) t = preform.ParseNtAgainstWordRange(nts.SCommand, XW);
        else t = preform.ParseNtAgainstWordRange(nts.SValue, XW);

        ParseNode? asParsed;
        if (t != 0) asParsed = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        else asParsed = Specifications.NewUNKNOWN(cm, XW);

        cm.Foundation.LogIf(cm.Kinds.MatchingDA, "(%d/%d) Expected kind %u: parsed token %W (cons %d) to $P\n",
            i + 1, N, cm.Values.ProbableNounPhraseContext, XW, cons, asParsed);
        return asParsed;
    }
}
