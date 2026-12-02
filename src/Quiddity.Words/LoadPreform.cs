// Ported from Inform 7, words module: Chapter 4/Loading Preform.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>The productions defining a nonterminal for one natural language (upstream's <c>production_list</c>).</summary>
public sealed class ProductionList
{
    /// <summary>The natural language (upstream's <c>NATURAL_LANGUAGE_WORDS_TYPE</c>), or null for any.</summary>
    public object? DefinitionLanguage { get; init; }

    public List<Production> Productions { get; } = [];

    /// <summary>The productions compiled to a trie rather than used as grammar.</summary>
    public MatchAvinue? AsAvinue { get; set; }
}

/// <summary>The optimiser's data about a production (upstream's <c>production_optimisation_data</c>).</summary>
public sealed class ProductionOptimisationData
{
    public const int MaxStrutsPerProduction = 10;

    public LengthExtremes PrExtremes = LengthExtremes.AtLeastOneWord();
    public NtiConstraint PrNtic = Nti.Unconstrained();
    public int NoStruts;

    /// <summary>The first token in each strut.</summary>
    public PToken?[] Struts = new PToken?[MaxStrutsPerProduction];

    /// <summary>The length of each strut in words.</summary>
    public int[] StrutLengths = new int[MaxStrutsPerProduction];
}

/// <summary>Counts of how a production has been used (upstream's <c>production_instrumentation_data</c>).</summary>
public sealed class ProductionInstrumentationData
{
    public int ProductionTries;
    public int ProductionMatches;
    public Wording SampleText = Wordings.EmptyWording;
}

/// <summary>One line of grammar for a nonterminal (upstream's <c>production</c>).</summary>
public sealed class Production
{
    /// <summary>The first of the linked list of tokens.</summary>
    public PToken? FirstPt { get; set; }

    /// <summary>0 for <c>/a/</c>, 1 for <c>/b/</c> and so on.</summary>
    public int MatchNumber { get; set; }

    /// <summary>One more than the number of word ranges, since range 0 is reserved.</summary>
    public int NoRanges { get; set; } = 1;

    public ProductionOptimisationData Opt { get; } = new();

    public ProductionInstrumentationData Ins { get; } = new();
}

/// <summary>The optimiser's data about a token (upstream's <c>ptoken_optimisation_data</c>).</summary>
public sealed class PTokenOptimisationData
{
    /// <summary>Fixed position in the range: 1, 2, ... from the left, -1, -2, ... from the right, or 0.</summary>
    public int PtokenPosition;

    /// <summary>The strut this token belongs to, or -1.</summary>
    public int StrutNumber = -1;

    /// <summary>Whether this can be checked in the fast pass of the parser.</summary>
    public bool PtokenIsFast;
}

/// <summary>A token in a production (upstream's <c>ptoken</c>).</summary>
public sealed class PToken
{
    public const int SingleWildcardPtc = 1;
    public const int MultipleWildcardPtc = 2;
    public const int PossiblyEmptyWildcardPtc = 3;
    public const int FixedWordPtc = 4;
    public const int NonterminalPtc = 5;

    /// <summary>One of the <c>*Ptc</c> values.</summary>
    public int PtokenCategory { get; set; } = FixedWordPtc;

    /// <summary>For a multiple wildcard: whether brackets must balance.</summary>
    public bool BalancedWildcard { get; set; }

    /// <summary>The <c>^</c> modifier applies.</summary>
    public bool NegatedPtoken { get; set; }

    /// <summary>The <c>_</c> modifier applies.</summary>
    public bool DisallowUnexpectedUpper { get; set; }

    public Nonterminal? NtPt { get; set; }

    public VocabularyEntry? VePt { get; set; }

    /// <summary>The next of a list of alternative words, as in <c>a/b/c</c>.</summary>
    public PToken? AlternativePtoken { get; set; }

    /// <summary>For a nonterminal token: the result number, counting from 1.</summary>
    public int ResultIndex { get; set; } = 1;

    /// <summary>1, 2, 3, ... if word range 1, 2, 3, ... starts with this token, or -1.</summary>
    public int RangeStarts { get; set; } = -1;

    /// <summary>1, 2, 3, ... if word range 1, 2, 3, ... ends with this token, or -1.</summary>
    public int RangeEnds { get; set; } = -1;

    public PTokenOptimisationData Opt { get; } = new();

    public PToken? NextPt { get; set; }
}

/// <summary>Reads Preform grammar into nonterminals (upstream's <c>LoadPreform</c>).</summary>
public sealed class LoadPreform(WordsModule w)
{
    public const string PreformPunctuationMarks = "{}[]_^?&\\";
    public const int MaxResultsPerProduction = 10;
    public const int MaxPtokensPerProduction = 32;

    private const int OutsidePtbrace = 0;
    private const int AboutToOpenPtbrace = 1;
    private const int InsidePtbrace = 2;

    /// <summary>The language whose grammar is used in parsing, or null for all (upstream's <c>primary_Preform_language</c>).</summary>
    public object? PrimaryPreformLanguage { get; set; }

    /// <summary>
    /// Upstream's <c>PREFORM_LANGUAGE_FROM_NAME_WORDS_CALLBACK</c> (installed by
    /// supervisor): finds the natural language with a given name.
    /// </summary>
    public Func<TextStream, object?>? LanguageFromName { get; set; }

    public VocabularyEntry AmpersandV { get; private set; } = null!;
    public VocabularyEntry BackslashV { get; private set; } = null!;
    public VocabularyEntry CaretV { get; private set; } = null!;
    public VocabularyEntry ColonColonEqualsV { get; private set; } = null!;
    public VocabularyEntry QuestionMarkV { get; private set; } = null!;
    public VocabularyEntry QuoteQuoteV { get; private set; } = null!;
    public VocabularyEntry SixDotsV { get; private set; } = null!;
    public VocabularyEntry ThreeAsterisksV { get; private set; } = null!;
    public VocabularyEntry ThreeDotsV { get; private set; } = null!;
    public VocabularyEntry ThreeHashesV { get; private set; } = null!;
    public VocabularyEntry UnderscoreV { get; private set; } = null!;
    public VocabularyEntry LanguageV { get; private set; } = null!;
    public VocabularyEntry InternalV { get; private set; } = null!;

    /// <summary>Upstream's <c>CAPITAL_K_V</c>: despite the name, the entry for <c>k</c>.</summary>
    public VocabularyEntry CapitalKV { get; private set; } = null!;

    /// <summary>Upstream's <c>CAPITAL_L_V</c>: despite the name, the entry for <c>l</c>.</summary>
    public VocabularyEntry CapitalLV { get; private set; } = null!;

    /// <summary>Reads the Preform grammar file, returning the number of declarations.</summary>
    public int Load(Filename f, object? language)
    {
        PrimaryPreformLanguage = language;
        var wd = FeedFromPreformFile(f);
        if (Wordings.Empty(wd)) return 0;
        return Parse(wd, language);
    }

    public Wording FeedFromPreformFile(Filename f)
    {
        var id = w.Feeds.Begin();
        if (TextFiles.Read<object?>(w.Foundation, f, false, null, false, LoadHelper, null, null) == 0)
            return Wordings.EmptyWording;
        return w.Feeds.End(id);
    }

    private void LoadHelper(TextStream itemName, TextFilePosition tfp, object? unusedState)
    {
        w.Foundation.WriteTo(itemName, "\n");
        w.Feeds.FeedTextPunctuated(itemName, PreformPunctuationMarks);
    }

    /// <summary>Reads Preform grammar from text.</summary>
    public int ParseText(TextStream? wd)
    {
        var wording = w.Feeds.FeedTextPunctuated(wd, PreformPunctuationMarks);
        return Parse(wording, PrimaryPreformLanguage);
    }

    public void CreatePunctuation()
    {
        var v = w.Vocabulary;
        AmpersandV = v.EntryForText("&");
        BackslashV = v.EntryForText("\\");
        CaretV = v.EntryForText("^");
        ColonColonEqualsV = v.EntryForText("::=");
        QuestionMarkV = v.EntryForText("?");
        QuoteQuoteV = v.EntryForText("\"\"");
        SixDotsV = v.EntryForText("......");
        ThreeAsterisksV = v.EntryForText("***");
        ThreeDotsV = v.EntryForText("...");
        ThreeHashesV = v.EntryForText("###");
        UnderscoreV = v.EntryForText("_");
        LanguageV = v.EntryForText("language");
        InternalV = v.EntryForText("internal");

        CapitalKV = v.EntryForText("k");
        CapitalLV = v.EntryForText("l");
    }

    private VocabularyEntry? Word(int wn) => w.Lexer.Word(wn);

    public int Parse(Wording wd, object? language)
    {
        var currentNaturalLanguage = language;
        var declarations = 0;
        var parBreak = w.Vocabulary.ParBreakV;
        for (var wn = wd.First; wd.First >= 0 && wn <= wd.Last; wn++)
        {
            if (Word(wn) == parBreak) continue;
            if (Wordings.LastWn(wd) >= wn + 1 && Word(wn) == LanguageV)
            {
                var lname = Str.New();
                w.Foundation.WriteTo(lname, "%W", Wordings.OneWord(wn + 1));
                object? nl = LanguageFromName?.Invoke(lname);
                if (nl is null)
                {
                    w.Foundation.Log("Missing: %S\n", lname);
                    w.PreformUtilities.ProductionError(null, null, "tried to define for missing language");
                }
                currentNaturalLanguage = nl;
                wn++;
            }
            else if (Wordings.LastWn(wd) >= wn + 1 && Word(wn + 1) == InternalV)
            {
                var nt = w.Nonterminals.Find(Word(wn)!);
                if (nt.ProductionLists.Count > 0)
                    w.PreformUtilities.ProductionError(nt, null,
                        "nonterminal internal in one definition and regular in another");
                nt.MarkedInternal = true;
                wn++;
                declarations++;
            }
            else if (Wordings.LastWn(wd) >= wn + 2 && Word(wn + 1) == ColonColonEqualsV)
            {
                var nt = w.Nonterminals.Find(Word(wn)!);
                if (nt.MarkedInternal)
                    w.PreformUtilities.ProductionError(nt, null,
                        "nonterminal internal in one definition and regular in another");
                var pl = FindListForLanguage(nt, currentNaturalLanguage);
                wn += 2;
                var pc = 0;
                while (true)
                {
                    var x = wn;
                    while (x <= Wordings.LastWn(wd) && Word(x) != w.Vocabulary.StrokeV && Word(x) != parBreak) x++;
                    if (wn < x)
                    {
                        var pw = Wordings.New(wn, x - 1);
                        wn = x;
                        AddProduction(NewProduction(pw, nt, pc++), pl);
                    }
                    if (wn > Wordings.LastWn(wd) || Word(x) == parBreak) break;
                    wn++;
                }
                wn--;
                declarations++;
            }
            else
            {
                w.PreformUtilities.ProductionError(null, null, "syntax error in Preform declarations");
            }
        }
        w.Optimiser.OptimiseCounts();
        return declarations;
    }

    public static ProductionList FindListForLanguage(Nonterminal nt, object? language)
    {
        foreach (var existing in nt.ProductionLists)
            if (existing.DefinitionLanguage == language)
                return existing;
        var pl = new ProductionList { DefinitionLanguage = language };
        nt.ProductionLists.Add(pl);
        return pl;
    }

    public static void AddProduction(Production pr, ProductionList pl) => pl.Productions.Add(pr);

    public Production NewProduction(Wording wd, Nonterminal nt, int pc)
    {
        var pr = new Production { MatchNumber = pc };
        var fu = w.PreformUtilities;

        PToken? head = null, tail = null;
        var resultCount = 1;
        bool negationModifier = false, lowerCaseModifier = false;
        var unescaped = true;
        var bracingMode = OutsidePtbrace;
        PToken? bracingBeginsAt = null;
        var tokenCount = 0;
        for (var i = wd.First; wd.First >= 0 && i <= wd.Last; i++)
        {
            if (unescaped)
            {
                if (Word(i) == CaretV)
                {
                    negationModifier = true;
                    continue;
                }
                if (Word(i) == UnderscoreV)
                {
                    lowerCaseModifier = true;
                    continue;
                }
                if (Word(i) == BackslashV)
                {
                    unescaped = false;
                    continue;
                }
                var handled = false;
                switch (bracingMode)
                {
                    case OutsidePtbrace:
                        if (Word(i) == w.Vocabulary.OpenBraceV)
                        {
                            bracingMode = AboutToOpenPtbrace;
                            handled = true;
                        }
                        break;
                    case InsidePtbrace:
                        if (Word(i) == w.Vocabulary.CloseBraceV)
                        {
                            if (bracingBeginsAt is not null)
                            {
                                var rnum = pr.NoRanges++;
                                if (i + 2 <= Wordings.LastWn(wd) && Word(i + 1) == QuestionMarkV &&
                                    w.Vocabulary.TestFlags(i + 2, Vocabulary.NumberMC) != 0)
                                {
                                    rnum = Vocabulary.GetLiteralNumberValue(Word(i + 2)!);
                                    i += 2;
                                }
                                if (rnum < 1 || rnum >= Nonterminal.MaxRangesPerProduction)
                                {
                                    fu.ProductionError(nt, pr, "range number out of range");
                                    rnum = 1;
                                }
                                bracingBeginsAt.RangeStarts = rnum;
                                tail!.RangeEnds = rnum;
                            }
                            bracingMode = OutsidePtbrace;
                            bracingBeginsAt = null;
                            handled = true;
                        }
                        break;
                }
                if (handled) continue;
            }

            var pt = ParseSlashedChain(nt, pr, i, unescaped);
            if (pt is null) continue;

            if (pt.PtokenCategory == PToken.NonterminalPtc)
            {
                if (resultCount < MaxResultsPerProduction)
                {
                    if (i + 2 <= Wordings.LastWn(wd) && Word(i + 1) == QuestionMarkV &&
                        w.Vocabulary.TestFlags(i + 2, Vocabulary.NumberMC) != 0)
                    {
                        pt.ResultIndex = Vocabulary.GetLiteralNumberValue(Word(i + 2)!);
                        if (pt.ResultIndex < 0 || pt.ResultIndex >= MaxResultsPerProduction)
                        {
                            fu.ProductionError(nt, pr, "result number out of range");
                            pt.ResultIndex = 1;
                        }
                        i += 2;
                    }
                    else
                    {
                        pt.ResultIndex = resultCount;
                    }
                    resultCount++;
                }
                else
                {
                    fu.ProductionError(nt, pr, "too many nonterminals for one production to hold");
                }
            }

            if (negationModifier) pt.NegatedPtoken = true;
            if (lowerCaseModifier) pt.DisallowUnexpectedUpper = true;

            unescaped = true;
            negationModifier = false;
            lowerCaseModifier = false;

            switch (bracingMode)
            {
                case OutsidePtbrace:
                    if (pt.PtokenCategory is PToken.SingleWildcardPtc or PToken.MultipleWildcardPtc or PToken.PossiblyEmptyWildcardPtc)
                    {
                        var rnum = pr.NoRanges++;
                        if (rnum < 1 || rnum >= Nonterminal.MaxRangesPerProduction)
                        {
                            fu.ProductionError(nt, pr, "range number out of range");
                            rnum = 1;
                        }
                        pt.RangeStarts = rnum;
                        pt.RangeEnds = rnum;
                    }
                    break;
                case AboutToOpenPtbrace:
                    bracingBeginsAt = pt;
                    bracingMode = InsidePtbrace;
                    break;
            }

            if (tokenCount++ < MaxPtokensPerProduction)
            {
                if (head is null) head = pt;
                else tail!.NextPt = pt;
                tail = pt;
            }
            else
            {
                fu.ProductionError(nt, pr, "too many tokens on production for nonterminal");
            }
        }
        pr.FirstPt = head;
        return pr;
    }

    public PToken? ParseSlashedChain(Nonterminal nt, Production pr, int wn, bool unescaped)
    {
        var aw = Wordings.OneWord(wn);
        var p = w.Lexer.WordRawText(wn);
        var breakme = false;
        if (unescaped)
        {
            if (p[0] == '/' && Characters.IsLower(p[1]) && p[2] == '/' && p[3] == 0)
            {
                pr.MatchNumber = (int)(p[1] - 'a');
                return null;
            }
            if (p[0] == '/' && Characters.IsLower(p[1]) && p[2] == p[1] && p[3] == '/' && p[4] == 0)
            {
                pr.MatchNumber = (int)(p[1] - 'a' + 26);
                return null;
            }
            for (var k = 0; p[k] != 0 && p[k + 1] != 0; k++)
                if (k > 0 && p[k] == '/')
                    breakme = true;
        }
        if (breakme) aw = w.Feeds.FeedWideStringFull(p, false, "/", false);

        PToken? pt = null;
        PToken? alt = null;
        for (; Wordings.Nonempty(aw); aw = Wordings.TrimFirstWord(aw))
            if (Word(Wordings.FirstWn(aw)) != w.Vocabulary.ForwardSlashV)
            {
                var mode = unescaped;
                if (Wordings.Length(aw) > 1) mode = false;
                var latest = NewPtoken(Word(Wordings.FirstWn(aw))!, mode, nt, pr.MatchNumber);
                if (alt is null) pt = latest;
                else alt.AlternativePtoken = latest;
                alt = latest;
            }
        return pt;
    }

    public PToken NewPtoken(VocabularyEntry ve, bool unescaped, Nonterminal nt, int pc)
    {
        var pt = new PToken();
        var p = Vocabulary.GetExemplar(ve, false);
        if (unescaped && !p.IsNull && p[0] == '<' && p[Wide.Len(p.AsSpan()) - 1] == '>')
        {
            pt.NtPt = w.Nonterminals.Find(ve);
            pt.PtokenCategory = PToken.NonterminalPtc;
        }
        else
        {
            pt.VePt = ve;
            if (unescaped)
            {
                if (ve == SixDotsV)
                {
                    pt.PtokenCategory = PToken.MultipleWildcardPtc;
                    pt.BalancedWildcard = true;
                }
                if (ve == ThreeDotsV) pt.PtokenCategory = PToken.MultipleWildcardPtc;
                if (ve == ThreeHashesV) pt.PtokenCategory = PToken.SingleWildcardPtc;
                if (ve == ThreeAsterisksV) pt.PtokenCategory = PToken.PossiblyEmptyWildcardPtc;
            }
            if (pt.PtokenCategory == PToken.FixedWordPtc) Nonterminals.NoteWord(ve, nt, pc);
        }
        return pt;
    }
}
