// Ported from Inform 7, words module: Chapter 4/Preform.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>The Preform parser: matches text against nonterminals.</summary>
public sealed class Preform(WordsModule w)
{
    /// <summary>Inputs at least this long are not checked against incidence constraints first.</summary>
    public const int RangeOptimisationLength = 10;

    /// <summary>A compositor returning this plus N (0 to 999) makes its nonterminal fail, skipping N words in a lookahead.</summary>
    public const int FailNonterminal = -100000;

    public const int FailNonterminalTo = FailNonterminal + 1000;

    private const int ProductionFailed = 0;
    private const int ProductionMatched = 1;
    private const int NonterminalFailed = 2;

    /// <summary>Whether the nonterminal being parsed is being traced (upstream's <c>ptraci</c>).</summary>
    private bool ptraci;

    /// <summary>Whether the parser is looking ahead (upstream's <c>preform_lookahead_mode</c>); the syntax module's cache turns it off while parsing.</summary>
    public bool PreformLookaheadMode { get; set; }

    private int failNonterminalQuantum;

    /// <summary>
    /// The result of the previous match of a voracious nonterminal being reparsed after
    /// backtracking, or null (upstream's <c>preform_backtrack</c>).
    /// </summary>
    public object? PreformBacktrack { get; private set; }

    /// <summary>
    /// Upstream's <c>SyntaxTree::add_reading</c>, which accumulates the readings of a
    /// multiplicitous nonterminal; installed with the core module (upstream compiles the
    /// accumulation only in builds which include it), and given the readings so far, the
    /// new reading and the text.
    /// </summary>
    public Func<object?, object?, Wording, object?>? AddReading { get; set; }

    private FoundationModule F => w.Foundation;

    /// <summary>
    /// The clock behind the times in traces, in whole seconds (upstream's <c>time(0)</c>);
    /// replaceable, for testing.
    /// </summary>
    public Func<long> Clock { get; set; } = static () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    private long Now() => Clock();

    /// <summary>Parses text against a nonterminal (upstream's <c>&lt;nt&gt;(W)</c>): nonzero for a match.</summary>
    public int ParseNtAgainstWordRange(Nonterminal? nt, Wording wd) => Parse(nt, wd, null, null, 0);

    /// <summary>Parses text against a nonterminal, setting the results if it matches.</summary>
    public int ParseNtAgainstWordRange(Nonterminal? nt, Wording wd, ref int result, ref object? resultP)
    {
        var r = new int[1];
        var rp = new object?[1];
        var q = Parse(nt, wd, r, rp, 0);
        if (q != 0)
        {
            result = r[0];
            resultP = rp[0];
        }
        return q;
    }

    private int Parse(Nonterminal? nt, Wording wd, int[]? results, object?[]? resultPs, int index)
    {
        var startOfNt = Now();
        if (nt is null) InternalErrorException.Raise("can't parse a null nonterminal", "services/words-module/Chapter 4/Preform.w", 34);
        nt!.Ins.NonterminalTries++;
        var successRval = 1;
        failNonterminalQuantum = 0;
        var teppic = ptraci;

        ptraci = nt.Ins.Watched;
        if (ptraci)
        {
            if (PreformLookaheadMode) ptraci = false;
            else F.Log("%V: <%W>\n", nt.NonterminalId, wd);
        }

        var inputLength = Wordings.Length(wd);
        if (nt.Opt.NtExtremes.MaxWords == 0 || LengthExtremes.InBounds(inputLength, nt.Opt.NtExtremes))
        {
            var unoptimised = Wordings.Empty(wd) || inputLength >= RangeOptimisationLength;
            if (nt.Voracious) unoptimised = true;
            if (nt.InternalDefinition is not null)
            {
                if (unoptimised || !w.Nti.NtBitmapViolates(wd, nt.Opt.NtNtic))
                {
                    int r, q = 0;
                    object? qp = null;
                    if (Wordings.FirstWn(wd) >= 0) r = nt.InternalDefinition(wd, ref q, ref qp);
                    else
                    {
                        r = 0;
                        q = 0;
                    }
                    if (r != 0)
                    {
                        if (nt.Voracious) successRval = r;
                        if (ptraci) F.Log("Succeeded %d\n", (int)(Now() - startOfNt));
                        return Succeed(nt, wd, results, resultPs, index, q, qp, teppic, successRval);
                    }
                }
                else
                {
                    LogViolation(nt, wd);
                }
            }
            else
            {
                if (unoptimised || !w.Nti.NtBitmapViolates(wd, nt.Opt.NtNtic))
                {
                    object? accResult = null;
                    foreach (var pl in nt.ProductionLists)
                    {
                        var nl = pl.DefinitionLanguage;
                        if (w.LoadPreform.PrimaryPreformLanguage is null || w.LoadPreform.PrimaryPreformLanguage == nl)
                        {
                            var dittoResult = false;
                            foreach (var pr in pl.Productions)
                            {
                                var violates = false;
                                if (!unoptimised)
                                {
                                    if (pr.Opt.PrNtic.DittoFlag) violates = dittoResult;
                                    else violates = w.Nti.NtBitmapViolates(wd, pr.Opt.PrNtic);
                                    dittoResult = violates;
                                }
                                if (!violates)
                                {
                                    if (LengthExtremes.InBounds(inputLength, pr.Opt.PrExtremes))
                                    {
                                        if (ptraci)
                                        {
                                            Streams.Indent(F.DebugLog);
                                            LogProductionNumber(pr);
                                            w.Instrumentation.LogProduction(pr, false);
                                            F.Log("\n");
                                        }
                                        var outcome = TryProduction(nt, pr, wd, ref accResult, out var q, out var qp);
                                        if (outcome == ProductionMatched)
                                            return Succeed(nt, wd, results, resultPs, index, q, qp, teppic, successRval);
                                        if (outcome == NonterminalFailed)
                                            return Fail(nt, startOfNt, teppic);
                                    }
                                    else if (ptraci)
                                    {
                                        F.Log("production in %V: ", nt.NonterminalId);
                                        w.Instrumentation.LogProduction(pr, false);
                                        F.Log(": <%W> violates length ", wd);
                                        w.Instrumentation.LogExtremes(pr.Opt.PrExtremes);
                                        F.Log("\n");
                                    }
                                }
                                else if (ptraci)
                                {
                                    F.Log("production in %V: ", nt.NonterminalId);
                                    w.Instrumentation.LogProduction(pr, false);
                                    F.Log(": <%W> violates ", wd);
                                    w.Instrumentation.LogNtic(pr.Opt.PrNtic);
                                    F.Log("\n");
                                }
                            }
                        }
                    }
                    if (nt.Multiplicitous && accResult is not null)
                        return Succeed(nt, wd, results, resultPs, index, 1, accResult, teppic, successRval);
                }
                else
                {
                    LogViolation(nt, wd);
                }
            }
        }
        return Fail(nt, startOfNt, teppic);
    }

    private void LogViolation(Nonterminal nt, Wording wd)
    {
        if (!ptraci) return;
        F.Log("%V: <%W> violates ", nt.NonterminalId, wd);
        w.Instrumentation.LogNtic(nt.Opt.NtNtic);
        F.Log("\n");
    }

    private int Succeed(Nonterminal nt, Wording wd, int[]? results, object?[]? resultPs, int index,
        int q, object? qp, bool teppic, int successRval)
    {
        Instrumentation.NoteNonterminalMatch(nt, wd);
        if (results is not null) results[index] = q;
        if (resultPs is not null) resultPs[index] = qp;
        w.Nonterminals.MostRecentResult = q;
        w.Nonterminals.MostRecentResultP = qp;
        ptraci = teppic;
        return successRval;
    }

    private int Fail(Nonterminal nt, long startOfNt, bool teppic)
    {
        Instrumentation.NoteNonterminalFail(nt);
        if (ptraci) F.Log("Failed %V (time %d)\n", nt.NonterminalId, (int)(Now() - startOfNt));
        ptraci = teppic;
        return 0;
    }

    private void LogProductionNumber(Production pr)
    {
        if (pr.MatchNumber >= 26)
        {
            var c = (char)('a' + pr.MatchNumber - 26);
            F.Log("production /%c%c/: ", c, c);
        }
        else
        {
            F.Log("production /%c/: ", (char)('a' + pr.MatchNumber));
        }
    }

    /// <summary>Tries to match one production against the whole of the text.</summary>
    private int TryProduction(Nonterminal nt, Production pr, Wording wd, ref object? accResult, out int q, out object? qp)
    {
        var lex = w.Lexer;
        var voc = w.Vocabulary;
        var first = Wordings.FirstWn(wd);
        var last = Wordings.LastWn(wd);

        var checkedPositions = new int[LoadPreform.MaxPtokensPerProduction];
        var intermediates = new int[LoadPreform.MaxResultsPerProduction];
        var intermediatePs = new object?[LoadPreform.MaxResultsPerProduction];
        int parsedOpenPos = -1, parsedClosePos = -1;
        var slowScanNeeded = false;
        object? addedToResult = null;
        q = 0;
        qp = null;

        // The fast pass: check the words at fixed positions.
        {
            int wn = -1, tc = 0;
            for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt, tc++)
            {
                if (pt.Opt.PtokenIsFast)
                {
                    var p = pt.Opt.PtokenPosition;
                    if (p > 0) wn = first + p - 1;
                    else if (p < 0) wn = last + p + 1;
                    if (!ParseFixedWordPtoken(wn, pt))
                    {
                        slowScanNeeded = false;
                        goto Fail;
                    }
                    if (pt.VePt == voc.OpenBracketV) parsedOpenPos = wn;
                    if (pt.VePt == voc.CloseBracketV) parsedClosePos = wn;
                    checkedPositions[tc] = wn;
                }
                else
                {
                    slowScanNeeded = true;
                    checkedPositions[tc] = -1;
                }
            }
            if (!slowScanNeeded && wn != last) goto Fail;
        }

        // The slow pass: everything else, trying each possible position of the struts.
        if (slowScanNeeded)
        {
            var spos = new int[ProductionOptimisationData.MaxStrutsPerProduction];
            var ns = pr.Opt.NoStruts;
            if (ns == 1)
            {
                spos[0] = NextStrutPosnAfter(wd, pr.Opt.Struts[0]!, pr.Opt.StrutLengths[0], first);
                if (spos[0] == -1) goto Fail;
            }
            else if (ns > 1)
            {
                var from = first;
                for (var s = 0; s < ns; s++)
                {
                    spos[s] = NextStrutPosnAfter(wd, pr.Opt.Struts[s]!, pr.Opt.StrutLengths[s], from);
                    if (spos[s] == -1) goto Fail;
                    from = spos[s] + pr.Opt.StrutLengths[s] + 1;
                }
            }

            PToken? backtrackToken = null;
            int backtrackTo = -1, backtrackTc = -1;
            while (true)
            {
                {
                    var wn = first;
                    var tc = 0;
                    var pt = pr.FirstPt;
                    if (backtrackToken is not null)
                    {
                        pt = backtrackToken;
                        tc = backtrackTc;
                        wn = backtrackTo;
                    }
                    for (; pt is not null; pt = pt.NextPt, tc++)
                    {
                        var nextpt = pt.NextPt;
                        var knownPos = checkedPositions[tc];
                        if (knownPos >= 0)
                        {
                            if (wn > knownPos) goto Fail;
                            wn = knownPos + 1;
                            continue;
                        }
                        if (pt.RangeStarts >= 0)
                            nt.RangeResult[pt.RangeStarts] = Wordings.OneWord(wn);
                        switch (pt.PtokenCategory)
                        {
                            case PToken.FixedWordPtc:
                                {
                                    if (!ParseFixedWordPtoken(wn, pt)) goto FailThisStrutPosition;
                                    if (pt.VePt == voc.OpenBracketV) parsedOpenPos = wn;
                                    if (pt.VePt == voc.CloseBracketV) parsedClosePos = wn;
                                    wn++;
                                    break;
                                }
                            case PToken.SingleWildcardPtc:
                                wn++;
                                break;
                            case PToken.MultipleWildcardPtc:
                                {
                                    if (wn > last) goto FailThisStrutPosition;
                                    var wt = LookaheadEnd(wd, pt, nextpt, wn, spos);
                                    if (wt == LookaheadFailed) goto FailThisStrutPosition;
                                    if (wn > wt) goto FailThisStrutPosition;
                                    if (pt.BalancedWildcard)
                                    {
                                        var bl = 0;
                                        for (var i = wn; i <= wt; i++)
                                        {
                                            if (lex.Word(i) == voc.OpenBracketV || lex.Word(i) == voc.OpenBraceV) bl++;
                                            if (lex.Word(i) == voc.CloseBracketV || lex.Word(i) == voc.CloseBraceV)
                                            {
                                                bl--;
                                                if (bl < 0) goto FailThisStrutPosition;
                                            }
                                        }
                                        if (bl != 0) goto FailThisStrutPosition;
                                    }
                                    wn = wt + 1;
                                    break;
                                }
                            case PToken.PossiblyEmptyWildcardPtc:
                                {
                                    var wt = LookaheadEnd(wd, pt, nextpt, wn, spos);
                                    if (wt == LookaheadFailed) goto FailThisStrutPosition;
                                    wn = wt + 1;
                                    break;
                                }
                            case PToken.NonterminalPtc:
                                {
                                    var target = pt.NtPt!;
                                    if (wn > last && target.Opt.NtExtremes.MinWords > 0) goto FailThisStrutPosition;
                                    int wt;
                                    if (target.Voracious) wt = last;
                                    else if (target.Opt.NtExtremes.MinWords > 0 &&
                                        target.Opt.NtExtremes.MinWords == target.Opt.NtExtremes.MaxWords)
                                        wt = wn + target.Opt.NtExtremes.MinWords - 1;
                                    else
                                    {
                                        wt = LookaheadEnd(wd, pt, nextpt, wn, spos);
                                        if (wt == LookaheadFailed) goto FailThisStrutPosition;
                                    }

                                    if (pt == backtrackToken)
                                    {
                                        if (ptraci)
                                            F.Log("Reached backtrack position %V: <%W>\n",
                                                target.NonterminalId, Wordings.New(wn, wt));
                                        PreformBacktrack = intermediatePs[pt.ResultIndex];
                                    }
                                    if (ptraci) Streams.Indent(F.DebugLog);
                                    var r = Parse(target, Wordings.New(wn, wt), intermediates, intermediatePs, pt.ResultIndex);
                                    if (ptraci) Streams.Outdent(F.DebugLog);
                                    if (pt == backtrackToken)
                                    {
                                        PreformBacktrack = null;
                                        backtrackToken = null;
                                    }
                                    if (target.Voracious)
                                    {
                                        if (r > 0)
                                        {
                                            wt = r;
                                            r = 1;
                                        }
                                        else if (r < 0)
                                        {
                                            wt = -r;
                                            r = 1;
                                            backtrackTo = wn;
                                            backtrackToken = pt;
                                            backtrackTc = tc;
                                            if (ptraci)
                                                F.Log("Set backtrack position %V: <%W>\n",
                                                    target.NonterminalId, Wordings.New(wn, wt));
                                        }
                                        else
                                        {
                                            wt = wn;
                                        }
                                    }
                                    if (pt.NegatedPtoken) r = r != 0 ? 0 : 1;
                                    if (r == 0) goto FailThisStrutPosition;
                                    if (target.Opt.NtExtremes.MaxWords > 0) wn = wt + 1;
                                    break;
                                }
                        }
                        if (pt.RangeEnds >= 0)
                            nt.RangeResult[pt.RangeEnds] = Wordings.UpTo(nt.RangeResult[pt.RangeEnds], wn - 1);
                    }
                    if (wn != last + 1) goto FailThisStrutPosition;
                }
                break;

            FailThisStrutPosition:
                if (backtrackToken is not null) continue;
                if (ns == 0) goto Fail;
                else if (ns == 1)
                {
                    spos[0] = NextStrutPosnAfter(wd, pr.Opt.Struts[0]!, pr.Opt.StrutLengths[0], spos[0] + 1);
                    if (spos[0] == -1) goto Fail;
                }
                else
                {
                    int s;
                    for (s = ns - 1; s >= 0; s--)
                    {
                        var n = NextStrutPosnAfter(wd, pr.Opt.Struts[s]!, pr.Opt.StrutLengths[s], spos[s] + 1);
                        if (n != -1)
                        {
                            spos[s] = n;
                            break;
                        }
                    }
                    if (s == -1) goto Fail;
                    var from = spos[s] + 1;
                    s++;
                    for (; s < ns; s++)
                    {
                        spos[s] = NextStrutPosnAfter(wd, pr.Opt.Struts[s]!, pr.Opt.StrutLengths[s], from);
                        if (spos[s] == -1) goto Fail;
                        from = spos[s] + pr.Opt.StrutLengths[s] + 1;
                    }
                }
            }
        }

        if (parsedOpenPos >= 0 && parsedClosePos >= 0)
            if (!w.Wordings.PairedBrackets(Wordings.New(parsedOpenPos, parsedClosePos)))
                goto Fail;

        // The production matches: run the compositor.
        if (nt.CompositorFn is not null)
        {
            intermediates[0] = pr.MatchNumber;
            var f = nt.CompositorFn(ref q, ref qp, intermediates, intermediatePs, nt.RangeResult, wd);
            if (f == 0) goto Fail;
            if (f >= FailNonterminal && f < FailNonterminalTo)
            {
                failNonterminalQuantum = f - FailNonterminal;
                return NonterminalFailed;
            }
            if (nt.Multiplicitous)
            {
                if (AddReading is not null)
                {
                    addedToResult = qp;
                    accResult = AddReading(accResult, qp, wd);
                }
                goto Fail;
            }
        }
        else
        {
            q = pr.MatchNumber;
            qp = null;
        }
        Instrumentation.NoteProductionMatch(pr, wd);
        if (ptraci)
        {
            LogProductionNumber(pr);
            F.Log("succeeded (%s): ", slowScanNeeded ? "slowly" : "quickly");
            F.Log("result: %d\n", q);
            Streams.Outdent(F.DebugLog);
        }
        return ProductionMatched;

    Fail:
        Instrumentation.NoteProductionFail(pr);
        if (ptraci)
        {
            LogProductionNumber(pr);
            if (AddReading is not null && addedToResult is not null)
                F.Log("added to result (%s): $P\n", slowScanNeeded ? "slowly" : "quickly", addedToResult);
            else
                F.Log("failed (%s)\n", slowScanNeeded ? "slowly" : "quickly");
            Streams.Outdent(F.DebugLog);
        }
        return ProductionFailed;
    }

    private const int LookaheadFailed = int.MinValue;

    /// <summary>
    /// Works out where the text matched by an elastic token must end, by looking at the
    /// token after it; returns <see cref="LookaheadFailed"/> if nowhere will do.
    /// </summary>
    private int LookaheadEnd(Wording wd, PToken pt, PToken? lookahead, int wn, int[] spos)
    {
        int wt;
        if (lookahead is null) wt = Wordings.LastWn(wd);
        else
        {
            var p = lookahead.Opt.PtokenPosition;
            if (p > 0) wt = Wordings.FirstWn(wd) + p - 2;
            else if (p < 0) wt = Wordings.LastWn(wd) + p;
            else if (lookahead.Opt.StrutNumber >= 0) wt = spos[lookahead.Opt.StrutNumber] - 1;
            else if (lookahead.NtPt is not null && !pt.NegatedPtoken &&
                w.Optimiser.PtokenWidth(pt) == Optimiser.PtokenElastic)
            {
                wt = -1;
                var target = lookahead.NtPt;
                var savePreformLookaheadMode = PreformLookaheadMode;
                PreformLookaheadMode = true;
                for (var j = wn + 1; j <= Wordings.LastWn(wd); j++)
                {
                    if (Parse(target, Wordings.New(j, Wordings.LastWn(wd)), null, null, 0) != 0)
                    {
                        if (pt.NtPt is null ||
                            Parse(pt.NtPt, Wordings.New(wn, j - 1), null, null, 0) != 0)
                        {
                            wt = j - 1;
                            break;
                        }
                    }
                    else
                    {
                        if (failNonterminalQuantum > 0) j += failNonterminalQuantum - 1;
                    }
                }
                PreformLookaheadMode = savePreformLookaheadMode;
                if (wt < 0) return LookaheadFailed;
            }
            else wt = wn;
        }
        return wt;
    }

    public int NextStrutPosnAfter(Wording wd, PToken start, int len, int from)
    {
        var lastLegalPosition = Wordings.LastWn(wd) - len + 1;
        while (from <= lastLegalPosition)
        {
            var pos = from;
            for (var pt = start; pt is not null; pt = pt.NextPt)
            {
                if (pt.PtokenCategory == PToken.FixedWordPtc)
                {
                    if (ParseFixedWordPtoken(pos, pt)) pos++;
                    else break;
                }
                else
                {
                    var max = pt.NtPt!.Opt.NtExtremes.MaxWords;
                    var q = Parse(pt.NtPt, Wordings.New(pos, pos + max - 1), null, null, 0);
                    if (pt.NegatedPtoken) q = q != 0 ? 0 : 1;
                    if (q != 0) pos += max;
                    else break;
                }
                if (pos - from >= len) return from;
            }
            from++;
        }
        return -1;
    }

    public bool ParseFixedWordPtoken(int wn, PToken pt)
    {
        var ve = w.Lexer.Word(wn);
        var m = pt.DisallowUnexpectedUpper;
        for (var alt = pt; alt is not null; alt = alt.AlternativePtoken)
            if (ve == alt.VePt && (!m || !w.Word.UnexpectedlyUpperCase(wn)))
                return !pt.NegatedPtoken;
        return pt.NegatedPtoken;
    }
}
