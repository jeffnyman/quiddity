// Ported from Inform 7, words module: Chapter 4/Nonterminal Incidences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>
/// A constraint on which nonterminal incidence bits the words of a match must have
/// (upstream's <c>nti_constraint</c>): D for some word, C for every word, F for the
/// first word; W for "one of these bits", S for "all of these bits".
/// </summary>
public struct NtiConstraint
{
    public bool ThereAreNoRequirements;
    public int DWReq;
    public int DSReq;
    public int CWReq;
    public int CSReq;
    public int FWReq;
    public int FSReq;
    public bool DittoFlag;
}

/// <summary>Upstream's <c>NTI</c>: nonterminal incidences, the bitmaps used to rule out matches quickly.</summary>
public sealed class Nti(WordsModule w)
{
    public const int ReservedNtBits = 6;
    public const int CardinalResNtBit = 0;
    public const int OrdinalResNtBit = 1;
    public const int ArticleResNtBit = 2;
    public const int AdjectiveResNtBit = 3;
    public const int ProperNounResNtBit = 4;
    public const int CommonNounResNtBit = 5;

    private int noReqBits;

    /// <summary>
    /// Upstream's <c>PREFORM_OPTIMISER_WORDS_CALLBACK</c> (installed by linguistics), and
    /// then <c>MORE_PREFORM_OPTIMISER_WORDS_CALLBACK</c> (installed by core): called to
    /// add constraints before each optimisation.
    /// </summary>
    public Action? PreformOptimiser { get; set; }

    /// <inheritdoc cref="PreformOptimiser"/>
    public Action? MorePreformOptimiser { get; set; }

    public int NtIncidenceBit(Nonterminal nt)
    {
        if (nt.Opt.NtIncidenceBit == -1)
        {
            var b = ReservedNtBits + (noReqBits++ % (31 - ReservedNtBits));
            nt.Opt.NtIncidenceBit = 1 << b;
        }
        return nt.Opt.NtIncidenceBit;
    }

    public void MarkVocabulary(VocabularyEntry ve, Nonterminal nt)
    {
        var r = Vocabulary.GetNti(ve);
        r |= NtIncidenceBit(nt);
        Vocabulary.SetNti(ve, r);
    }

    public bool TestVocabulary(VocabularyEntry ve, Nonterminal nt) =>
        (Vocabulary.GetNti(ve) & NtIncidenceBit(nt)) != 0;

    public void MarkWord(int wn, Nonterminal nt) => MarkVocabulary(w.Lexer.Word(wn)!, nt);

    public bool TestWord(int wn, Nonterminal nt) => TestVocabulary(w.Lexer.Word(wn)!, nt);

    public int GetRangeDisjunction(Wording wd)
    {
        var r = 0;
        foreach (var i in wd.WordNumbers()) r |= Vocabulary.GetNti(w.Lexer.Word(i)!);
        return r;
    }

    public int GetRangeConjunction(Wording wd)
    {
        var r = 0;
        foreach (var i in wd.WordNumbers())
        {
            if (i == Wordings.FirstWn(wd)) r = Vocabulary.GetNti(w.Lexer.Word(i)!);
            else r &= Vocabulary.GetNti(w.Lexer.Word(i)!);
        }
        return r;
    }

    private int Bitmap(int wn) => Vocabulary.GetNti(w.Lexer.Word(wn)!);

    public bool NtBitmapViolates(Wording wd, in NtiConstraint ntic)
    {
        if (ntic.ThereAreNoRequirements) return false;
        if (Wordings.Length(wd) == 1)
        {
            var bm = Bitmap(Wordings.FirstWn(wd));
            if ((bm & ntic.FSReq) != ntic.FSReq) return true;
            if ((bm & ntic.FWReq) == 0 && ntic.FWReq != 0) return true;
            if ((bm & ntic.DSReq) != ntic.DSReq) return true;
            if ((bm & ntic.DWReq) == 0 && ntic.DWReq != 0) return true;
            if ((bm & ntic.CSReq) != ntic.CSReq) return true;
            if ((bm & ntic.CWReq) == 0 && ntic.CWReq != 0) return true;
        }
        else
        {
            var cSet = ntic.CSReq | ntic.CWReq;
            var dSet = ntic.DSReq | ntic.DWReq;
            var fSet = ntic.FSReq | ntic.FWReq;
            if (cSet != 0 && dSet != 0)
            {
                var disj = 0;
                foreach (var i in wd.WordNumbers())
                {
                    var bm = Bitmap(i);
                    disj |= bm;
                    if ((bm & ntic.CSReq) != ntic.CSReq) return true;
                    if ((bm & ntic.CWReq) == 0 && ntic.CWReq != 0) return true;
                    if (i == Wordings.FirstWn(wd) && fSet != 0)
                    {
                        if ((bm & ntic.FSReq) != ntic.FSReq) return true;
                        if ((bm & ntic.FWReq) == 0 && ntic.FWReq != 0) return true;
                    }
                }
                if ((disj & ntic.DSReq) != ntic.DSReq) return true;
                if ((disj & ntic.DWReq) == 0 && ntic.DWReq != 0) return true;
            }
            else if (cSet != 0)
            {
                foreach (var i in wd.WordNumbers())
                {
                    var bm = Bitmap(i);
                    if ((bm & ntic.CSReq) != ntic.CSReq) return true;
                    if ((bm & ntic.CWReq) == 0 && ntic.CWReq != 0) return true;
                    if (i == Wordings.FirstWn(wd) && fSet != 0)
                    {
                        if ((bm & ntic.FSReq) != ntic.FSReq) return true;
                        if ((bm & ntic.FWReq) == 0 && ntic.FWReq != 0) return true;
                    }
                }
            }
            else if (dSet != 0)
            {
                var disj = 0;
                foreach (var i in wd.WordNumbers())
                {
                    var bm = Bitmap(i);
                    disj |= bm;
                    if (i == Wordings.FirstWn(wd) && fSet != 0)
                    {
                        if ((bm & ntic.FSReq) != ntic.FSReq) return true;
                        if ((bm & ntic.FWReq) == 0 && ntic.FWReq != 0) return true;
                    }
                }
                if ((disj & ntic.DSReq) != ntic.DSReq) return true;
                if ((disj & ntic.DWReq) == 0 && ntic.DWReq != 0) return true;
            }
            else if (fSet != 0)
            {
                var bm = Bitmap(Wordings.FirstWn(wd));
                if ((bm & ntic.FSReq) != ntic.FSReq) return true;
                if ((bm & ntic.FWReq) == 0 && ntic.FWReq != 0) return true;
            }
        }
        return false;
    }

    public static NtiConstraint Unconstrained() => default;

    public NtiConstraint EachWordMustHave(Nonterminal nt)
    {
        var b = NtIncidenceBit(nt);
        return new NtiConstraint { DSReq = b, DWReq = b, CSReq = b, CWReq = b };
    }

    public static void ConcatenateRreq(ref NtiConstraint x, in NtiConstraint y)
    {
        x.DSReq = ConcatenateDs(x.DSReq, y.DSReq);
        x.DWReq = ConcatenateDw(x.DWReq, y.DWReq);
        x.CSReq = ConcatenateCs(x.CSReq, y.CSReq);
        x.CWReq = ConcatenateCw(x.CWReq, y.CWReq);
        x.FSReq = ConcatenateFs(x.FSReq, y.FSReq);
        x.FWReq = ConcatenateFw(x.FWReq, y.FWReq);
    }

    public static int ConcatenateDs(int m1, int m2) => m1 | m2;

    public static int ConcatenateCs(int m1, int m2) => m1 & m2;

    public static int ConcatenateDw(int m1, int m2)
    {
        if (m1 == 0) return m2;
        if (m2 == 0) return m1;
        return m1;
    }

    public static int ConcatenateCw(int m1, int m2)
    {
        if (m1 == 0) return 0;
        if (m2 == 0) return 0;
        return m1 | m2;
    }

    public static int ConcatenateFs(int m1, int m2) => m1;

    public static int ConcatenateFw(int m1, int m2) => m1;

    public static void DisjoinRreq(ref NtiConstraint x, in NtiConstraint y)
    {
        x.DSReq = DisjoinDs(x.DSReq, y.DSReq);
        x.DWReq = DisjoinDw(x.DWReq, y.DWReq);
        x.CSReq = DisjoinCs(x.CSReq, y.CSReq);
        x.CWReq = DisjoinCw(x.CWReq, y.CWReq);
        x.FSReq = DisjoinFs(x.FSReq, y.FSReq);
        x.FWReq = DisjoinFw(x.FWReq, y.FWReq);
    }

    public static int DisjoinDs(int m1, int m2) => m1 & m2;

    public static int DisjoinCs(int m1, int m2) => m1 & m2;

    public static int DisjoinDw(int m1, int m2)
    {
        if (m1 == 0) return 0;
        if (m2 == 0) return 0;
        return m1 | m2;
    }

    public static int DisjoinCw(int m1, int m2)
    {
        if (m1 == 0) return 0;
        if (m2 == 0) return 0;
        return m1 | m2;
    }

    public static int DisjoinFw(int m1, int m2) => DisjoinCw(m1, m2);

    public static int DisjoinFs(int m1, int m2) => DisjoinCs(m1, m2);

    public static void SimplifyRequirement(ref NtiConstraint ntic)
    {
        if ((ntic.DSReq & ntic.FSReq) == ntic.DSReq) ntic.DSReq = 0;
        if ((ntic.DWReq & ntic.FWReq) == ntic.DWReq) ntic.DWReq = 0;

        if ((ntic.CSReq & ntic.FSReq) == ntic.FSReq) ntic.FSReq = 0;
        if ((ntic.CWReq & ntic.FWReq) == ntic.FWReq) ntic.FWReq = 0;

        if ((ntic.CSReq & ntic.DSReq) == ntic.DSReq) ntic.DSReq = 0;
        if ((ntic.CWReq & ntic.DWReq) == ntic.DWReq) ntic.DWReq = 0;

        if ((ntic.FWReq & ntic.FSReq) == ntic.FWReq) ntic.FWReq = 0;
        if ((ntic.DWReq & ntic.DSReq) == ntic.DWReq) ntic.DWReq = 0;
        if ((ntic.CWReq & ntic.CSReq) == ntic.CWReq) ntic.CWReq = 0;

        ntic.DittoFlag = false;
        ntic.ThereAreNoRequirements = true;
        if (ntic.DSReq != 0 || ntic.DWReq != 0 || ntic.CSReq != 0 ||
            ntic.CWReq != 0 || ntic.FSReq != 0 || ntic.FWReq != 0)
            ntic.ThereAreNoRequirements = false;
    }

    /// <summary>Simplifies a production's constraint, marking it ditto if it matches the previous production's.</summary>
    public static void SimplifyPair(Production pr, Production? prev)
    {
        SimplifyRequirement(ref pr.Opt.PrNtic);
        if (prev is not null)
        {
            ref var ntic = ref pr.Opt.PrNtic;
            ref var p = ref prev.Opt.PrNtic;
            if (ntic.DSReq == p.DSReq && ntic.DWReq == p.DWReq &&
                ntic.CSReq == p.CSReq && ntic.CWReq == p.CWReq &&
                ntic.FSReq == p.FSReq && ntic.FWReq == p.FWReq)
                ntic.DittoFlag = true;
        }
    }

    public static void SimplifyNt(Nonterminal nt)
    {
        foreach (var pl in nt.ProductionLists)
        {
            Production? prev = null;
            foreach (var pr in pl.Productions)
            {
                SimplifyPair(pr, prev);
                prev = pr;
            }
        }
        SimplifyRequirement(ref nt.Opt.NtNtic);
    }

    public void CalculateConstraint(Nonterminal nt)
    {
        // Mark the vocabulary of the nonterminal's literal words with its bit.
        foreach (var pl in nt.ProductionLists)
            foreach (var pr in pl.Productions)
                for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
                    if (pt.PtokenCategory == PToken.FixedWordPtc && !pt.NegatedPtoken)
                        for (var alt = pt; alt is not null; alt = alt.AlternativePtoken)
                            MarkVocabulary(alt.VePt!, nt);

        var nnt = nt.Opt.NtNtic;
        var firstPr = true;
        foreach (var pl in nt.ProductionLists)
            foreach (var pr in pl.Productions)
            {
                var prt = Unconstrained();
                var first = true;
                for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
                {
                    var empty = false;
                    var tokNtic = Unconstrained();
                    if (pt.PtokenCategory == PToken.NonterminalPtc &&
                        pt.NtPt!.Opt.NtExtremes.MinWords == 0 && pt.NtPt.Opt.NtExtremes.MaxWords == 0)
                        empty = true;
                    if (pt.PtokenCategory == PToken.FixedWordPtc && !pt.NegatedPtoken)
                        tokNtic = EachWordMustHave(nt);
                    if (pt.PtokenCategory == PToken.NonterminalPtc && !pt.NegatedPtoken)
                    {
                        w.Optimiser.OptimiseNonterminal(pt.NtPt!);
                        tokNtic = pt.NtPt!.Opt.NtNtic;
                    }
                    if (!empty)
                    {
                        if (first) prt = tokNtic;
                        else ConcatenateRreq(ref prt, tokNtic);
                        first = false;
                    }
                }
                pr.Opt.PrNtic = prt;
                if (firstPr) nnt = pr.Opt.PrNtic;
                else DisjoinRreq(ref nnt, pr.Opt.PrNtic);
                firstPr = false;
            }
        nt.Opt.NtNtic = nnt;
    }

    public static void GiveNtReservedIncidenceBit(Nonterminal? nt, int b)
    {
        if (nt is null) InternalErrorException.Raise("null NT", "services/words-module/Chapter 4/Nonterminal Incidences.w", 591);
        if (b < 0 || b >= ReservedNtBits) InternalErrorException.Raise("assigned bad bit", "services/words-module/Chapter 4/Nonterminal Incidences.w", 592);
        nt!.Opt.NtIncidenceBit = 1 << b;
    }

    public void AskParentToAddConstraints()
    {
        PreformOptimiser?.Invoke();
        MorePreformOptimiser?.Invoke();
    }

    public void OneWordInMatchMustHaveMyNtiBit(Nonterminal nt) => nt.Opt.NtNtic.DSReq |= NtIncidenceBit(nt);

    public void FirstWordInMatchMustHaveMyNtiBit(Nonterminal nt) => nt.Opt.NtNtic.FSReq |= NtIncidenceBit(nt);

    public void EveryWordInMatchMustHaveMyNtiBit(Nonterminal nt) => nt.Opt.NtNtic.CSReq |= NtIncidenceBit(nt);

    public void EveryWordInMatchMustHaveMyNtiBitOrThisOne(Nonterminal nt, int x) =>
        nt.Opt.NtNtic.CWReq |= NtIncidenceBit(nt) + x;
}
