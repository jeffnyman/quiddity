// Ported from Inform 7, lexicon module: Chapter 2/Excerpt Meanings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Lexicon;

/// <summary>
/// A meaning attached to an excerpt of text (upstream's <c>excerpt_meaning</c>): a list
/// of tokens, each a word or a blank (null), with a meaning code and some data.
/// </summary>
public sealed class ExcerptMeaning : Allocated
{
    /// <summary>What kind of meaning: a single meaning code, not a bitmap.</summary>
    public uint MeaningCode;

    /// <summary>The data being referred to (upstream's <c>general_pointer</c>).</summary>
    public object? Data;

    /// <summary>The length of the token list.</summary>
    public int NoEmTokens;

    public VocabularyEntry?[] EmTokens = new VocabularyEntry?[LexiconModule.MaxTokensPerExcerptMeaning];

    /// <summary>The hash code generated from the token list.</summary>
    public int ExcerptHash;
}

/// <summary>Excerpt meanings (upstream's <c>ExcerptMeanings::</c>).</summary>
public static class ExcerptMeanings
{
    /// <summary>Upstream's <c>ExcerptMeanings::new_vocabulary_attachment</c>.</summary>
    internal static VocabularyLexiconData NewVocabularyAttachment(LexiconModule m, VocabularyEntry ve)
    {
        m.NewVocabularyAttachmentHook?.Invoke(ve);
        if ((ve.Flags & Vocabulary.NumberMC) != 0) Cardinals.MarkAsCardinal(m.Words, m.LinguisticsNonterminals, ve);
        if ((ve.Flags & Vocabulary.OrdinalMC) != 0) Cardinals.MarkAsOrdinal(m.Words, m.LinguisticsNonterminals, ve);
        return new VocabularyLexiconData();
    }

    public static ExcerptMeaning New(LexiconModule m, uint mc, object? data)
    {
        var em = m.Foundation.Memory.Create<ExcerptMeaning>();
        em.MeaningCode = mc;
        em.Data = data;
        em.NoEmTokens = 0;
        em.ExcerptHash = 0;
        return em;
    }

    /// <summary>The <c>$M</c> logger.</summary>
    public static void Log(LexiconModule m, TextStream? output, ExcerptMeaning? em)
    {
        var f = m.Foundation;
        if (em is null)
        {
            f.WriteTo(output, "<null-em>");
            return;
        }
        f.WriteTo(output, "{");
        for (var i = 0; i < em.NoEmTokens; i++)
        {
            if (i > 0) f.WriteTo(output, " ");
            if (em.EmTokens[i] is null)
            {
                f.WriteTo(output, "#");
                continue;
            }
            f.WriteTo(output, "%V", em.EmTokens[i]);
        }
        f.WriteTo(output, " = ");
        NodeType.Log(m.Syntax, output, em.MeaningCode);
        f.WriteTo(output, "}");
    }

    public static void LogAll(LexiconModule m)
    {
        var i = 0;
        foreach (var em in m.Foundation.Memory.LoopOver<ExcerptMeaning>())
            m.Foundation.Log("%02d: $M\n", i++, em);
    }

    // Upstream declares a cache of the most recent hash code computed, but never fills it.
    private const int CachedHashW1 = -2, CachedHashW2 = -2, CachedValue = 0;

    /// <summary>The hash code of an excerpt of text.</summary>
    public static int HashCode(LexiconModule m, Wording wd)
    {
        if (Wordings.Empty(wd)) return 0;
        int w1 = Wordings.FirstWn(wd), w2 = Wordings.LastWn(wd);
        var h = 0;
        if (w1 == CachedHashW1 && w2 == CachedHashW2) return CachedValue;
        for (var i = w1; i <= w2; i++)
        {
            var v = m.Words.Lexer.Word(i);
            if (v is not null) h = HashOneWord(h, v);
        }
        return h;
    }

    private static int HashOneWord(int h, VocabularyEntry v)
    {
        if ((v.Flags & Vocabulary.NumberMC) != 0) h |= 1;
        else if ((v.Flags & Vocabulary.TextMC) != 0) h |= 2;
        else if ((v.Flags & Vocabulary.I6MC) != 0) h |= 4;
        else h |= 8 << (v.Hash % 27);
        return h;
    }

    public static void HashCodeFromTokenList(ExcerptMeaning em)
    {
        var h = 0;
        if (em.NoEmTokens == 0) InternalErrorException.Raise("Empty text when registering", "services/lexicon-module/Chapter 2/Excerpt Meanings.w", 191);
        if (em.NoEmTokens >= 1 && em.EmTokens[0] is not null)
        {
            var lcf = Vocabulary.GetLowerCaseForm(em.EmTokens[0]!);
            if (lcf is not null)
            {
                h |= LexiconModule.CapitalisedVariantForm;
                em.EmTokens[0] = lcf;
            }
        }
        for (var i = 0; i < em.NoEmTokens; i++)
        {
            var v = em.EmTokens[i];
            if (v is not null) h = HashOneWord(h, v);
        }
        em.ExcerptHash = h;
    }

    /// <summary>Adds an excerpt meaning to the lists from which it can be parsed.</summary>
    public static void RegisterEm(LexiconModule m, uint meaningCode, ExcerptMeaning em)
    {
        if (m.CoreModulePresent) PreformCache.WarnOfChanges(m.Syntax);

        HashCodeFromTokenList(em);
        for (var i = 0; i < em.NoEmTokens; i++)
            if (em.EmTokens[i] is not null)
                em.EmTokens[i]!.Flags |= meaningCode;

        m.Foundation.LogIf(m.ExcerptMeaningsDA, "Logging meaning: $M with hash %08x, mc=%d, %d tokens\n",
            em, em.ExcerptHash, unchecked((int)meaningCode), em.NoEmTokens);

        if ((meaningCode & m.SubsetParsingBitmap) != 0)
        {
            for (var i = 0; i < em.NoEmTokens; i++)
            {
                var v = em.EmTokens[i];
                if (v is null)
                {
                    m.Foundation.Log("Logging meaning: $M with hash %08x\n", em, em.ExcerptHash);
                    InternalErrorException.Raise("# in registration of subset meaning", "services/lexicon-module/Chapter 2/Excerpt Meanings.w", 350);
                }
                if (m.Words.Nti.TestVocabulary(v!, m.LinguisticsNonterminals.Article)) continue;
                var p = NewEmPnode(m, em);
                var ld = VocabularyLexiconData.Of(v!);
                p.NextAlternative = ld.SubsetList;
                ld.SubsetList = p;
                ld.SubsetListLength++;
            }
        }
        else if (m.AllowBlankTest is not null && em.NoEmTokens == 1 && em.EmTokens[0] is null &&
            m.AllowBlankTest(meaningCode))
        {
            var p = NewEmPnode(m, em);
            if (m.BlankSaysP is not null)
            {
                var p2 = m.BlankSaysP;
                while (p2.NextAlternative is not null) p2 = p2.NextAlternative;
                p2.NextAlternative = p;
            }
            else m.BlankSaysP = p;
            m.Foundation.LogIf(m.ExcerptMeaningsDA, "The blank list with $M is now:\n$T", em, m.BlankSaysP);
        }
        else if (em.EmTokens[0] is not null)
        {
            var p = NewEmPnode(m, em);
            var ld = VocabularyLexiconData.Of(em.EmTokens[0]!);
            p.NextAlternative = ld.StartList;
            ld.StartList = p;
        }
        else if (em.EmTokens[em.NoEmTokens - 1] is not null)
        {
            var p = NewEmPnode(m, em);
            var ld = VocabularyLexiconData.Of(em.EmTokens[em.NoEmTokens - 1]!);
            p.NextAlternative = ld.EndList;
            ld.EndList = p;
        }
        else
        {
            int i;
            for (i = 1; i < em.NoEmTokens - 1; i++)
                if (em.EmTokens[i] is not null)
                {
                    var p = NewEmPnode(m, em);
                    var ld = VocabularyLexiconData.Of(em.EmTokens[i]!);
                    p.NextAlternative = ld.MiddleList;
                    ld.MiddleList = p;
                    break;
                }
            if (i >= em.NoEmTokens - 1) InternalErrorException.Raise("registered meaning of two or more #s", "services/lexicon-module/Chapter 2/Excerpt Meanings.w", 312);
        }
    }

    public static ParseNode NewEmPnode(LexiconModule m, ExcerptMeaning em)
    {
        var pn = Node.New(m.Syntax, em.MeaningCode);
        m.Meaning.Set(pn, em);
        return pn;
    }

    /// <summary>Registers a meaning for the text <paramref name="wd"/>, whose brackets mark blanks.</summary>
    public static ExcerptMeaning Register(LexiconModule m, uint meaningCode, Wording wd, object? data)
    {
        if (Wordings.Empty(wd)) InternalErrorException.Raise("tried to register empty excerpt meaning", "services/lexicon-module/Chapter 2/Excerpt Meanings.w", 409);

        if (m.CoreModulePresent) m.RegistrationMarker?.Invoke(meaningCode, wd);

        var em = New(m, meaningCode, data);
        var lexer = m.Words.Lexer;
        var vocabulary = m.Words.Vocabulary;

        if ((meaningCode & m.ParametrisedParsingBitmap) == 0)
            if (m.Words.Nti.TestWord(Wordings.FirstWn(wd), m.LinguisticsNonterminals.Article))
            {
                wd = Wordings.TrimFirstWord(wd);
                if (Wordings.Empty(wd))
                    InternalErrorException.Raise("registered a meaning which was only an article", "services/lexicon-module/Chapter 2/Excerpt Meanings.w", 445);
            }

        if (m.CaseSensitivityTest is not null && m.CaseSensitivityTest(meaningCode))
        {
            var tx = lexer.WordRawText(Wordings.FirstWn(wd));
            if (tx[0] != 0 && (Characters.IsUpper(tx[0]) || tx[1] == 0))
            {
                var ucf = vocabulary.MakeCaseSensitive(lexer.Word(Wordings.FirstWn(wd))!);
                if (!Characters.IsUpper(tx[0])) ucf = Vocabulary.GetLowerCaseForm(ucf)!;
                lexer.SetWord(Wordings.FirstWn(wd), ucf);
                m.Foundation.LogIf(m.ExcerptMeaningsDA,
                    "Allowing initial capitalised word %w: meaning_code = %08x\n", tx, meaningCode);
            }
        }

        var tc = 0;
        for (var i = 0; i < Wordings.Length(wd); i++)
        {
            if (tc >= LexiconModule.MaxTokensPerExcerptMeaning)
            {
                ProblemHandler(m, LexiconModule.TooLongNameLexiconError, Wordings.EmptyWording, null, 0);
                break;
            }
            if (lexer.CompareWord(Wordings.FirstWn(wd) + i, vocabulary.OpenBracketV))
            {
                em.EmTokens[tc++] = null;
                var bl = 1;
                i++;
                while (bl > 0)
                {
                    if (i >= Wordings.Length(wd))
                    {
                        m.Foundation.Log("Bad meaning: <%W>\n", wd);
                        InternalErrorException.Raise("Bracket mismatch when registering", "services/lexicon-module/Chapter 2/Excerpt Meanings.w", 510);
                    }
                    if (lexer.CompareWord(Wordings.FirstWn(wd) + i, vocabulary.OpenBracketV)) bl++;
                    if (lexer.CompareWord(Wordings.FirstWn(wd) + i, vocabulary.CloseBracketV)) bl--;
                    i++;
                }
                if (i < Wordings.Length(wd) && lexer.CompareWord(Wordings.FirstWn(wd) + i, vocabulary.OpenBracketV))
                {
                    m.Foundation.Log("Bad meaning: <%W>\n", wd);
                    InternalErrorException.Raise("Two consecutive bracketed tokens when registering", "services/lexicon-module/Chapter 2/Excerpt Meanings.w", 518);
                }
                i--;
            }
            else em.EmTokens[tc++] = lexer.Word(Wordings.FirstWn(wd) + i);
        }
        em.NoEmTokens = tc;

        RegisterEm(m, meaningCode, em);
        return em;
    }

    /// <summary>Upstream's <c>ExcerptMeanings::problem_handler</c>.</summary>
    public static void ProblemHandler(LexiconModule m, int errNo, Wording wd, object? reference, int k)
    {
        if (m.ProblemCallback is not null)
        {
            m.ProblemCallback(errNo, wd, reference, k);
            return;
        }
        var text = Str.New();
        m.Foundation.WriteTo(text, "%+W", wd);
        switch (errNo)
        {
            case LexiconModule.TooLongNameLexiconError:
                m.Foundation.Errors.Nowhere("noun too long");
                break;
        }
    }
}
