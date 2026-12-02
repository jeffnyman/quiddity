// Ported from Inform 7, words module: Chapter 4/Instrumentation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>Counts and logging of how the Preform grammar is used.</summary>
public sealed class Instrumentation(WordsModule w)
{
    private FoundationModule F => w.Foundation;

    public static void Watch(Nonterminal nt, bool state) => nt.Ins.Watched = state;

    public static void NoteNonterminalMatch(Nonterminal nt, Wording wd)
    {
        nt.Ins.NonterminalTries++;
        nt.Ins.NonterminalMatches++;
    }

    public static void NoteNonterminalFail(Nonterminal nt) => nt.Ins.NonterminalTries++;

    public static void NoteProductionMatch(Production pr, Wording wd)
    {
        pr.Ins.ProductionTries++;
        pr.Ins.ProductionMatches++;
        if (Wordings.Length(pr.Ins.SampleText) < Wordings.Length(wd))
            pr.Ins.SampleText = wd;
    }

    public static void NoteProductionFail(Production pr) => pr.Ins.ProductionTries++;

    /// <summary>Logs every nonterminal and its grammar.</summary>
    public void Log()
    {
        var detailed = false;
        foreach (var nt in w.Nonterminals.All)
        {
            LogNt(nt, detailed);
            F.Log("\n");
        }
    }

    public void LogNt(Nonterminal nt, bool detailed)
    {
        F.Log("%V ", nt.NonterminalId);
        if (nt.MarkedInternal) F.Log("internal ");
        if (nt.Ins.NonterminalTries > 0)
            F.Log("hits %d/%d ", nt.Ins.NonterminalMatches, nt.Ins.NonterminalTries);
        F.Log("nti ");
        LogBit(w.Nti.NtIncidenceBit(nt));
        F.Log(" constraint ");
        LogNtic(nt.Opt.NtNtic);
        F.Log(" extremes ");
        LogExtremes(nt.Opt.NtExtremes);
        F.Log("\n");
        Streams.Indent(F.DebugLog);
        foreach (var pl in nt.ProductionLists) LogProductionList(pl, detailed);
        Streams.Outdent(F.DebugLog);
    }

    public void LogNtic(in NtiConstraint ntic)
    {
        var c = 0;
        void Part(string name, int bm)
        {
            if (bm == 0) return;
            if (c++ > 0) F.Log(" & ");
            F.Log(name);
            LogBitmap(bm);
        }
        Part("DW = ", ntic.DWReq);
        Part("DS = ", ntic.DSReq);
        Part("CW = ", ntic.CWReq);
        Part("CS = ", ntic.CSReq);
        Part("FW = ", ntic.FWReq);
        Part("FS = ", ntic.FSReq);
        if (c == 0) F.Log("(none)");
    }

    public void LogBitmap(int bm)
    {
        F.Log("{");
        var c = 0;
        for (var i = 0; i < 32; i++)
        {
            var b = 1 << i;
            if ((bm & b) != 0)
            {
                if (c++ > 0) F.Log(", ");
                LogBit(b);
            }
        }
        F.Log("}");
    }

    public void LogBit(int b)
    {
        for (var i = 0; i < 32; i++)
            if (b == 1 << i)
            {
                if (i < Nti.ReservedNtBits) F.Log("r");
                F.Log("%d", i);
            }
    }

    public void LogExtremes(in LengthExtremes e)
    {
        F.Log("[%d, ", e.MinWords);
        if (e.MaxWords == LengthExtremes.InfiniteWordCount) F.Log("infinity)");
        else F.Log("%d]", e.MaxWords);
    }

    public void LogProductionList(ProductionList pl, bool detailed)
    {
        F.Log("%J:\n", pl.DefinitionLanguage);
        Streams.Indent(F.DebugLog);
        foreach (var pr in pl.Productions)
        {
            LogProduction(pr, detailed);
            F.Log("\n  ");
            if (pr.Ins.ProductionTries > 0)
                F.Log("(hits %d/%d) ", pr.Ins.ProductionMatches, pr.Ins.ProductionTries);
            if (Wordings.Nonempty(pr.Ins.SampleText))
            {
                if (Wordings.Length(pr.Ins.SampleText) > 8) F.Log("(matched long text) ");
                else F.Log("(matched: '%W') ", pr.Ins.SampleText);
            }
            F.Log("constraint ");
            LogNtic(pr.Opt.PrNtic);
            F.Log(" extremes ");
            LogExtremes(pr.Opt.PrExtremes);
            F.Log("\n");
        }
        Streams.Outdent(F.DebugLog);
    }

    public void LogProduction(Production pr, bool detailed)
    {
        if (pr.FirstPt is null) F.Log("<empty-production>");
        for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
        {
            LogPtoken(pt, detailed);
            F.Log(" ");
        }
    }

    public void LogPtoken(PToken pt, bool detailed)
    {
        if (detailed && pt.Opt.PtokenPosition != 0) F.Log("(@%d)", pt.Opt.PtokenPosition);
        if (detailed && pt.Opt.StrutNumber >= 0) F.Log("(S%d)", pt.Opt.StrutNumber);
        if (pt.DisallowUnexpectedUpper) F.Log("_");
        if (pt.NegatedPtoken) F.Log("^");
        if (pt.RangeStarts >= 0)
        {
            F.Log("{");
            if (detailed) F.Log("%d:", pt.RangeStarts);
        }
        for (var alt = pt; alt is not null; alt = alt.AlternativePtoken)
        {
            if (alt.NtPt is not null)
            {
                F.Log("%V", alt.NtPt.NonterminalId);
                if (detailed) F.Log("=%d", alt.ResultIndex);
            }
            else
            {
                F.Log("%V", alt.VePt);
            }
            if (alt.AlternativePtoken is not null) F.Log("/");
        }
        if (pt.RangeEnds >= 0)
        {
            if (detailed) F.Log(":%d", pt.RangeEnds);
            F.Log("}");
        }
    }

    public void WritePtoken(TextStream? output, PToken pt)
    {
        if (pt.DisallowUnexpectedUpper) F.WriteTo(output, "_");
        if (pt.NegatedPtoken) F.WriteTo(output, "^");
        if (pt.RangeStarts >= 0) F.WriteTo(output, "{");
        for (var alt = pt; alt is not null; alt = alt.AlternativePtoken)
        {
            if (alt.NtPt is not null) F.WriteTo(output, "%V", alt.NtPt.NonterminalId);
            else F.WriteTo(output, "%V", alt.VePt);
            if (alt.AlternativePtoken is not null) F.WriteTo(output, "/");
        }
        if (pt.RangeEnds >= 0) F.WriteTo(output, "}");
    }
}
