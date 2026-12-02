// Ported from Inform 7, words module: Chapter 4/The Optimiser.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Words;

/// <summary>Precalculates facts about the grammar which let the parser rule out matches quickly.</summary>
public sealed class Optimiser(WordsModule w)
{
    /// <summary>The width of a token which can match a varying number of words.</summary>
    public const int PtokenElastic = -1;

    public void OptimiseCounts()
    {
        foreach (var nt in w.Nonterminals.All) ClearRequirementAndExtremes(nt);
        w.Nti.AskParentToAddConstraints();
        foreach (var nt in w.Nonterminals.All) OptimiseNonterminal(nt);
        foreach (var nt in w.Nonterminals.All) Nti.SimplifyNt(nt);
    }

    public static void ClearRequirementAndExtremes(Nonterminal nt)
    {
        nt.Opt.NtNtic = Nti.Unconstrained();
        if (nt.MarkedInternal)
        {
            nt.Opt.OptimisedInThisPass = true;
        }
        else
        {
            nt.Opt.OptimisedInThisPass = false;
            nt.Opt.NtExtremes = LengthExtremes.AtLeastOneWord();
        }
    }

    public void OptimiseNonterminal(Nonterminal nt)
    {
        if (nt.Opt.OptimisedInThisPass) return;
        nt.Opt.OptimisedInThisPass = true;

        nt.Opt.NtExtremes = LengthExtremes.CalculateForNt(this, nt);
        foreach (var pl in nt.ProductionLists)
            foreach (var pr in pl.Productions)
                OptimiseProduction(pr);
        w.Nti.CalculateConstraint(nt);
    }

    public void OptimiseProduction(Production pr)
    {
        PToken? last = null;

        // Compute positions from the left.
        var posn = 1;
        for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
        {
            last = pt;
            var l = PtokenWidth(pt);
            if (posn != 0 && l != PtokenElastic)
            {
                pt.Opt.PtokenPosition = posn;
                posn += l;
            }
            else
            {
                pt.Opt.PtokenPosition = 0;
                posn = 0;
            }
        }

        // Compute positions from the right.
        posn = -1;
        for (var pt = last; pt is not null;)
        {
            if (pt.Opt.PtokenPosition != 0) break;
            var l = PtokenWidth(pt);
            if (posn != 0 && l != PtokenElastic)
            {
                pt.Opt.PtokenPosition = posn;
                posn -= l;
            }
            else break;

            PToken? prevt;
            for (prevt = pr.FirstPt; prevt is not null; prevt = prevt.NextPt)
                if (prevt.NextPt == pt)
                    break;
            pt = prevt;
        }

        // Find the struts.
        pr.Opt.NoStruts = 0;
        for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
        {
            if (pt.Opt.PtokenPosition == 0 && PtokenWidth(pt) != PtokenElastic)
            {
                if (pr.Opt.NoStruts >= ProductionOptimisationData.MaxStrutsPerProduction) continue;
                pr.Opt.Struts[pr.Opt.NoStruts] = pt;
                pr.Opt.StrutLengths[pr.Opt.NoStruts] = 0;
                while (pt.Opt.PtokenPosition == 0 && PtokenWidth(pt) != PtokenElastic)
                {
                    pt.Opt.StrutNumber = pr.Opt.NoStruts;
                    pr.Opt.StrutLengths[pr.Opt.NoStruts] += PtokenWidth(pt);
                    if (pt.NextPt is null) break;
                    pt = pt.NextPt;
                }
                pr.Opt.NoStruts++;
            }
        }

        // Mark the tokens which can be checked in the fast pass.
        for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
            if (pt.PtokenCategory == PToken.FixedWordPtc && pt.Opt.PtokenPosition != 0 &&
                pt.RangeStarts < 0 && pt.RangeEnds < 0)
                pt.Opt.PtokenIsFast = true;
    }

    public int PtokenWidth(PToken pt)
    {
        var e = LengthExtremes.CalculateForPt(this, pt);
        if (e.MinWords != e.MaxWords) return PtokenElastic;
        return e.MinWords;
    }
}
