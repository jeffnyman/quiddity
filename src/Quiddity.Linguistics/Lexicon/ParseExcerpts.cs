// Ported from Inform 7, lexicon module: Chapter 2/Parse Excerpts.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Lexicon;

/// <summary>Parsing excerpts of text against the lexicon (upstream's <c>FromLexicon::</c>).</summary>
public static class FromLexicon
{
    /// <summary>Upstream's <c>EXACT_PM</c> and the other parsing modes.</summary>
    public const int ExactPm = 1;
    public const int SubsetPm = 2;
    public const int ParametrisedPm = 4;
    public const int MaximalPm = 8;

    /// <summary>
    /// The meanings of the text which have a meaning code in <paramref name="mcBitmap"/>,
    /// as a list of alternatives, or null.
    /// </summary>
    public static ParseNode? Parse(LexiconModule m, uint mcBitmap, Wording wd)
    {
        ParseNode? results = null;
        var f = m.Foundation;
        var words = m.Words;

        m.NoCallsToParseExcerpt++;

        if (Wordings.Empty(wd)) return null;
        while (words.Wordings.PairedBrackets(wd)) wd = Wordings.TrimBothEnds(wd);
        if (Wordings.Empty(wd)) return null;

        int parsingMode = 0, hash = 0;

        // Choose which parsing mode we should use, given the MC bitmap
        if ((mcBitmap & m.ExactParsingBitmap) != 0) parsingMode |= ExactPm;
        if ((mcBitmap & m.SubsetParsingBitmap) != 0) parsingMode |= SubsetPm;
        if ((mcBitmap & m.ParametrisedParsingBitmap) != 0) parsingMode |= ParametrisedPm;
        if (m.LexiconInMaximalMode) parsingMode = MaximalPm;

        // Take note of casing on first word, in the few circumstances when we care
        if (m.CaseSensitivityTest is not null && m.CaseSensitivityTest(mcBitmap))
        {
            var tx = words.Lexer.WordRawText(Wordings.FirstWn(wd));
            if (tx[0] != 0 && Characters.IsUpper(tx[0]) &&
                (tx[1] == 0 || Vocabulary.UsedCaseSensitively(words.Lexer.Word(Wordings.FirstWn(wd))!)))
                hash |= LexiconModule.CapitalisedVariantForm;
        }

        // Skip an initial article most of the time
        if ((parsingMode & ParametrisedPm) != 0)
        {
            if (m.IgnoreDefiniteArticleTest is null || m.IgnoreDefiniteArticleTest(mcBitmap))
                wd = Articles.RemoveThe(m.Linguistics, wd);
        }
        else
        {
            wd = Articles.RemoveArticle(m.Linguistics, wd);
        }

        hash |= ExcerptMeanings.HashCode(m, wd);

        f.LogIf(m.ExcerptParsingDA, "Parsing excerpt <%W> hash %08x mc $N mode %d\n", wd, hash, mcBitmap, parsingMode);

        switch (parsingMode)
        {
            case ExactPm: ExactMode(m, mcBitmap, wd, hash, parsingMode, ref results); break;
            case MaximalPm: MaximalMode(m, mcBitmap, wd, hash, parsingMode, ref results); break;
            case ParametrisedPm: ParametrisedMode(m, mcBitmap, wd, hash, parsingMode, ref results); break;
            case SubsetPm: SubsetMode(m, mcBitmap, wd, hash, parsingMode, ref results); break;
            case 0:
                f.Log("mc_bitmap: $N\n", mcBitmap);
                InternalErrorException.Raise("Unknown parsing mode", "services/lexicon-module/Chapter 2/Parse Excerpts.w", 104);
                break;
            default:
                f.Log("pm: %08x mc_bitmap: $N\n", parsingMode, mcBitmap);
                InternalErrorException.Raise("Mixed parsing modes", "services/lexicon-module/Chapter 2/Parse Excerpts.w", 106);
                break;
        }

        f.LogIf(m.ExcerptParsingDA, "Completed:\n$m", results);
        if (results is not null)
        {
            for (var loopy = results; loopy is not null; loopy = loopy.NextAlternative)
                m.NoMatchedEms++;
            m.NoSuccessfulCallsToParseExcerpt++;
        }
        return results;
    }

    /// <summary>Upstream's <c>EXCERPT_MEANING_RELEVANT</c>, which counts the meanings tried.</summary>
    private static bool Relevant(LexiconModule m, uint mcBitmap, ParseNode p)
    {
        m.NoMeaningsTried++;
        return (mcBitmap & m.Meaning.Get(p)!.MeaningCode) != 0;
    }

    /// <summary>Upstream's <c>EXAMINE_EXCERPT_MEANING_IN_DETAIL</c>.</summary>
    private static void ExamineInDetail(LexiconModule m, ParseNode p, int parsingMode)
    {
        m.Foundation.LogIf(m.ExcerptParsingDA, "Trying $M (parsing mode %d)\n", m.Meaning.Get(p), parsingMode);
        m.NoMeaningsTriedInDetail++;
    }

    private static VocabularyEntry FirstWordOf(LexiconModule m, Wording wd)
    {
        var v = m.Words.Lexer.Word(Wordings.FirstWn(wd));
        if (v is null) InternalErrorException.Raise("Unidentified word when parsing");
        return v!;
    }

    private static void ExactMode(LexiconModule m, uint mcBitmap, Wording wd, int hash, int parsingMode, ref ParseNode? results)
    {
        var v = FirstWordOf(m, wd);
        if ((v.Flags & mcBitmap) != 0)
            for (var p = VocabularyLexiconData.Of(v).StartList; p is not null; p = p.NextAlternative)
            {
                if (Relevant(m, mcBitmap, p) && hash == m.Meaning.Get(p)!.ExcerptHash)
                {
                    ExamineInDetail(m, p, parsingMode);
                    var em = m.Meaning.Get(p)!;
                    if (em.NoEmTokens == Wordings.Length(wd))
                    {
                        int j, k;
                        var err = false;
                        for (j = 0, k = Wordings.FirstWn(wd); j < em.NoEmTokens; j++, k++)
                            if (em.EmTokens[j] != m.Words.Lexer.Word(k)) { err = true; break; }
                        if (!err) results = Result(m, em, 1, results);
                    }
                }
            }
    }

    private static void MaximalMode(LexiconModule m, uint mcBitmap, Wording wd, int hash, int parsingMode, ref ParseNode? results)
    {
        var v = FirstWordOf(m, wd);
        if ((v.Flags & mcBitmap) != 0)
        {
            ParseNode? bestP = null;
            var bestScore = 0;
            for (var p = VocabularyLexiconData.Of(v).StartList; p is not null; p = p.NextAlternative)
            {
                if (Relevant(m, mcBitmap, p) &&
                    (hash & m.Meaning.Get(p)!.ExcerptHash) == m.Meaning.Get(p)!.ExcerptHash)
                {
                    ExamineInDetail(m, p, parsingMode);
                    var em = m.Meaning.Get(p)!;
                    if (em.NoEmTokens <= Wordings.Length(wd))
                    {
                        int j, k;
                        var err = false;
                        for (j = 0, k = Wordings.FirstWn(wd); j < em.NoEmTokens; j++, k++)
                            if (em.EmTokens[j] != m.Words.Lexer.Word(k)) { err = true; break; }
                        if (!err && j > bestScore)
                        {
                            bestP = p;
                            bestScore = j;
                        }
                    }
                }
            }
            if (bestP is not null)
                results = Result(m, m.Meaning.Get(bestP)!, bestScore, results);
        }
    }

    private static void ParametrisedMode(LexiconModule m, uint mcBitmap, Wording wd, int hash, int parsingMode, ref ParseNode? results)
    {
        var v = FirstWordOf(m, wd);
        ParseNode? p;
        if (m.AllowBlankTest is not null && m.AllowBlankTest(mcBitmap))
        {
            for (p = m.BlankSaysP; p is not null; p = p.NextAlternative)
            {
                var thisResult = Node.NewWithWords(m.Syntax, mcBitmap, wd);
                var sw = Node.GetText(thisResult);
                Node.Copy(thisResult, p);
                Node.SetText(thisResult, sw);
                thisResult.Down = Node.NewWithWords(m.Syntax, NodeType.UnknownNt, wd);
                thisResult.NextAlternative = results;
                results = thisResult;
                m.NoMeaningsTried++;
                m.NoMeaningsTriedInDetail++;
            }
        }
        for (p = VocabularyLexiconData.Of(v).StartList; p is not null; p = p.NextAlternative)
            TryParametrised(m, mcBitmap, ref wd, hash, parsingMode, p, ref results);
        if (Wordings.Length(wd) > 1)
        {
            v = m.Words.Lexer.Word(Wordings.LastWn(wd))!;
            if (v is null) InternalErrorException.Raise("Unidentified word when parsing", "services/lexicon-module/Chapter 2/Parse Excerpts.w", 269);
            for (p = VocabularyLexiconData.Of(v!).EndList; p is not null; p = p.NextAlternative)
                TryParametrised(m, mcBitmap, ref wd, hash, parsingMode, p, ref results);
        }
        for (var i = Wordings.FirstWn(wd); Wordings.Nonempty(wd) && i <= Wordings.LastWn(wd); i++)
            if (i > Wordings.FirstWn(wd))
            {
                v = m.Words.Lexer.Word(i)!;
                if (v is null) InternalErrorException.Raise("Unidentified word when parsing", "services/lexicon-module/Chapter 2/Parse Excerpts.w", 276);
                for (p = VocabularyLexiconData.Of(v!).MiddleList; p is not null; p = p.NextAlternative)
                    TryParametrised(m, mcBitmap, ref wd, hash, parsingMode, p, ref results);
            }
    }

    /// <summary>Upstream's "Track brackets" paragraph.</summary>
    private static void TrackBrackets(LexiconModule m, int scanPos, ref int bl)
    {
        var lexer = m.Words.Lexer;
        var vocabulary = m.Words.Vocabulary;
        if (lexer.Word(scanPos) == vocabulary.OpenBracketV || lexer.Word(scanPos) == vocabulary.OpenBraceV) bl++;
        if (lexer.Word(scanPos) == vocabulary.CloseBracketV || lexer.Word(scanPos) == vocabulary.CloseBraceV) bl--;
    }

    private static void TryParametrised(LexiconModule m, uint mcBitmap, ref Wording wd, int hash, int parsingMode,
        ParseNode p, ref ParseNode? results)
    {
        var lexer = m.Words.Lexer;
        var em = m.Meaning.Get(p)!;
        var eh = em.ExcerptHash;
        if (Relevant(m, mcBitmap, p) &&
            (hash & eh) == eh &&
            (em.EmTokens[0] is null ||
                (hash & LexiconModule.CapitalisedVariantForm) == (eh & LexiconModule.CapitalisedVariantForm)))
        {
            var noTokensToMatch = em.NoEmTokens;
            var savedW = wd;
            var paramsW = new Wording[LexiconModule.MaxTokensPerExcerptMeaning];
            var phOptW = Wordings.EmptyWording;
            int bl;
            int j, scanPos, t;
            bool err;
            ExamineInDetail(m, p, parsingMode);

            // Look for phrase options
            if (m.CoreModulePresent && m.PhraseAllowsOptions is not null && m.PhraseAllowsOptions(em))
            {
                m.Foundation.LogIf(m.ExcerptParsingDA, "Looking for phrase options\n");
                for (bl = 0, scanPos = Wordings.FirstWn(wd) + 1; scanPos < Wordings.LastWn(wd); scanPos++)
                {
                    if (lexer.Word(scanPos) == m.Words.Vocabulary.CommaV && bl == 0)
                    {
                        phOptW = Wordings.From(wd, scanPos + 1);
                        wd = Wordings.UpTo(wd, scanPos - 1);
                        m.Foundation.LogIf(m.ExcerptParsingDA, "Found phrase options <%W>\n", phOptW);
                        break;
                    }
                    TrackBrackets(m, scanPos, ref bl);
                }
            }

            for (err = false, j = 0, scanPos = Wordings.FirstWn(wd), t = 0, bl = 0;
                j < noTokensToMatch && scanPos <= Wordings.LastWn(wd); j++)
            {
                m.Foundation.LogIf(m.ExcerptParsingDA, "j=%d, scan_pos=%d, t=%d\n", j, scanPos, t);
                var thisWord = em.EmTokens[j];
                if (thisWord is not null)
                {
                    if (thisWord != lexer.Word(scanPos)) { err = true; break; }
                    if (thisWord == m.WordToSuppressInPhrases) { err = true; break; }
                    scanPos++;
                }
                else if (j == noTokensToMatch - 1)
                {
                    paramsW[t++] = Wordings.From(wd, scanPos);
                    scanPos = Wordings.LastWn(wd) + 1;
                }
                else
                {
                    var fixedWordsAtEnd = 0;
                    for (; j + 1 + fixedWordsAtEnd < noTokensToMatch; fixedWordsAtEnd++)
                        if (em.EmTokens[j + 1 + fixedWordsAtEnd] is null)
                        {
                            fixedWordsAtEnd = 0;
                            break;
                        }

                    if (fixedWordsAtEnd > 0)
                    {
                        paramsW[t++] = Wordings.New(scanPos, Wordings.LastWn(wd) - fixedWordsAtEnd);
                        scanPos = Wordings.LastWn(wd) - fixedWordsAtEnd + 1;
                    }
                    else
                    {
                        var sentinel = em.EmTokens[j + 1];
                        var blInitial = bl;
                        var startWord = scanPos;
                        err = true;
                        while (scanPos <= Wordings.LastWn(wd))
                        {
                            TrackBrackets(m, scanPos, ref bl);
                            if (bl == blInitial && scanPos > startWord && sentinel == lexer.Word(scanPos)) { err = false; break; }
                            if (bl < blInitial) break;
                            scanPos++;
                        }
                        paramsW[t++] = Wordings.New(startWord, scanPos - 1);
                    }
                }
            }
            m.Foundation.LogIf(m.ExcerptParsingDA, "outcome has err=%d (hash here %08x)\n", err ? 1 : 0, em.ExcerptHash);

            // Check that the parameters are non-empty and bracket-balanced
            if (j < noTokensToMatch) err = true;
            if (scanPos <= Wordings.LastWn(wd)) err = true;
            if (!err)
                for (var x = 0; x < t; x++)
                {
                    if (Wordings.Empty(paramsW[x])) err = true;
                    else
                    {
                        var pbl = 0;
                        for (var sp = Wordings.FirstWn(paramsW[x]); sp <= Wordings.LastWn(paramsW[x]); sp++)
                        {
                            TrackBrackets(m, sp, ref pbl);
                            if (pbl < 0) err = true;
                        }
                        if (pbl != 0) err = true;
                    }
                }

            if (!err)
            {
                ParseNode? lastParam = null;
                var thisResult = Node.NewWithWords(m.Syntax, em.MeaningCode, wd);
                m.Meaning.Set(thisResult, em);
                thisResult.NextAlternative = results;
                Node.SetScore(thisResult, 1);
                if (m.CoreModulePresent && Wordings.Nonempty(phOptW))
                {
                    thisResult.Down = Node.NewWithWords(m.Syntax, NodeType.UnknownNt, phOptW);
                    Annotations.WriteInt(thisResult.Down, m.IsPhraseOptionAnnot, 1);
                    lastParam = thisResult.Down;
                }
                for (var x = 0; x < t; x++)
                {
                    var p2 = Node.NewWithWords(m.Syntax, NodeType.UnknownNt, paramsW[x]);
                    if (lastParam is not null) lastParam.Next = p2;
                    else thisResult.Down = p2;
                    lastParam = p2;
                }
                results = thisResult;
            }
            wd = savedW;
        }
    }

    private static void SubsetMode(LexiconModule m, uint mcBitmap, Wording wd, int hash, int parsingMode, ref ParseNode? results)
    {
        var lexer = m.Words.Lexer;
        if (Wordings.Length(wd) == 1 && m.Words.Vocabulary.TestFlags(Wordings.FirstWn(wd), Vocabulary.NumberMC) != 0)
            return;
        int j = -1, k = -1;
        for (var i = Wordings.FirstWn(wd); Wordings.Nonempty(wd) && i <= Wordings.LastWn(wd); i++)
        {
            var v = lexer.Word(i);
            if (v is null) InternalErrorException.Raise("Unidentified word when parsing", "services/lexicon-module/Chapter 2/Parse Excerpts.w", 439);
            if (m.Words.Nti.TestVocabulary(v!, m.LinguisticsNonterminals.Article)) continue;
            var ld = VocabularyLexiconData.Of(v!);
            if (ld.SubsetListLength == 0) return;
            if (ld.SubsetListLength > j)
            {
                j = ld.SubsetListLength;
                k = i;
            }
        }
        if (k >= 0)
        {
            var v = lexer.Word(k)!;
            for (var p = VocabularyLexiconData.Of(v).SubsetList; p is not null; p = p.NextAlternative)
            {
                if (Relevant(m, mcBitmap, p) && (hash & m.Meaning.Get(p)!.ExcerptHash) == hash)
                {
                    ExamineInDetail(m, p, parsingMode);
                    var pem = m.Meaning.Get(p)!;
                    if (Wordings.Length(wd) <= pem.NoEmTokens)
                    {
                        var err = false;
                        if (ParseExactly(m, pem))
                        {
                            m.Foundation.LogIf(m.ExcerptParsingDA, "Require exact matching of $M\n", pem);
                            err = true;
                            if (pem.NoEmTokens == Wordings.Length(wd))
                            {
                                for (j = 0, k = Wordings.FirstWn(wd), err = false; j < pem.NoEmTokens; j++, k++)
                                    if (pem.EmTokens[j] != lexer.Word(k))
                                    {
                                        err = true;
                                        break;
                                    }
                            }
                        }
                        else
                        {
                            for (k = Wordings.FirstWn(wd); k <= Wordings.LastWn(wd); k++)
                            {
                                err = true;
                                for (j = 0; j < pem.NoEmTokens; j++)
                                    if (pem.EmTokens[j] == lexer.Word(k)) err = false;
                                if (err) break;
                            }
                        }
                        if (!err)
                            results = Result(m, pem, 100 - (pem.NoEmTokens - (Wordings.Length(wd) - 1)), results);
                    }
                }
            }
        }
    }

    /// <summary>Whether a meaning must be matched exactly in subset mode.</summary>
    public static bool ParseExactly(LexiconModule m, ExcerptMeaning em)
    {
        if (m.ParseExactlyCallback is not null) return m.ParseExactlyCallback(em);
        if (em.MeaningCode == LexiconModule.NounMC) return false;
        return true;
    }

    /// <summary>Adds a result to the list already formed, and returns the list as extended by one.</summary>
    public static ParseNode Result(LexiconModule m, ExcerptMeaning em, int score, ParseNode? list)
    {
        ParseNode thisResult;
        if (m.PnFromEmCallback is not null)
        {
            thisResult = m.PnFromEmCallback(em);
        }
        else if (Lexicon.GetData(em) is ParseNode val)
        {
            thisResult = Node.New(m.Syntax, NodeType.InvalidNt);
            Node.Copy(thisResult, val);
        }
        else
        {
            thisResult = Node.New(m.Syntax, em.MeaningCode);
            m.Meaning.Set(thisResult, em);
        }
        thisResult.NextAlternative = list;
        Node.SetScore(thisResult, score);
        return thisResult;
    }

    public static ParseNode? RetrieveParseNode(LexiconModule m, ExcerptMeaning? em)
    {
        if (em is null) return null;
        if (m.PnFromEmCallback is not null) return m.PnFromEmCallback(em);
        return Lexicon.GetData(em) as ParseNode;
    }

    /// <summary>Logs statistics on the lexicon and the parser's use of it.</summary>
    public static void Statistics(LexiconModule m)
    {
        var f = m.Foundation;
        f.Log("Size of lexicon: %d excerpt meanings\n", f.Memory.NumberCreated<ExcerptMeaning>());
        VocabularyEntry? sve = null, eve = null, mve = null, subve = null;
        int lsl = 0, lel = 0, lml = 0, lsubl = 0, nsl = 0, nel = 0, nml = 0, nsubl = 0, mm = 0, n = 0;
        for (var i = 0; i < m.Words.Lexer.LexerWordcount; i++)
        {
            var ve = m.Words.Lexer.Word(i)!;
            var ld = VocabularyLexiconData.Of(ve);
            if (!ld.ScannedAlready)
            {
                mm++;
                ld.ScannedAlready = true;
                var sl = Len(ld.StartList);
                var el = Len(ld.EndList);
                var ml = Len(ld.MiddleList);
                var subl = Len(ld.SubsetList);
                if (sl > 0) nsl++;
                if (el > 0) nel++;
                if (ml > 0) nml++;
                if (subl > 0) nsubl++;
                if (sl + el + ml + subl > 0) n++;
                if (sl > lsl) { lsl = sl; sve = ve; }
                if (el > lel) { lel = el; eve = ve; }
                if (ml > lml) { lml = ml; mve = ve; }
                if (subl > lsubl) { lsubl = subl; subve = ve; }
            }
        }
        f.Log("  Stored among %d words out of total vocabulary of %d\n", n, mm);
        if (nsl > 0)
            f.Log("  %d words have a start list: longest belongs to %V (with %d meanings)\n", nsl, sve, lsl);
        if (nel > 0)
            f.Log("  %d words have an end list: longest belongs to %V (with %d meanings)\n", nel, eve, lel);
        if (nml > 0)
            f.Log("  %d words have a middle list: longest belongs to %V (with %d meanings)\n", nml, mve, lml);
        if (nsubl > 0)
            f.Log("  %d words have a subset list: longest belongs to %V (with %d meanings)\n", nsubl, subve, lsubl);
        f.Log("\n");

        f.Log("Number of attempts to retrieve: %d\n", m.NoCallsToParseExcerpt);
        f.Log("  of which unsuccessful: %d\n", m.NoCallsToParseExcerpt - m.NoSuccessfulCallsToParseExcerpt);
        f.Log("  of which successful: %d\n\n", m.NoSuccessfulCallsToParseExcerpt);

        f.Log("Total attempts to match against excerpt meanings: %d\n", m.NoMeaningsTried);
        f.Log("  of which, total with incorrect hash codes: %d\n", m.NoMeaningsTried - m.NoMeaningsTriedInDetail);
        f.Log("  of which, total with correct hash codes: %d\n", m.NoMeaningsTriedInDetail);
        f.Log("  of which, total which matched: %d\n", m.NoMatchedEms);

        if (f.DebuggingLog.AspectSwitchedOn(m.ExcerptMeaningsDA)) ExcerptMeanings.LogAll(m);
    }

    public static int Len(ParseNode? pn)
    {
        var n = 0;
        while (pn is not null)
        {
            n++;
            pn = pn.NextAlternative;
        }
        return n;
    }
}
