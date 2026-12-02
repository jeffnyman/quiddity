// Ported from Inform 7, words module: Chapter 4/Preform Utilities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>Other uses of Preform grammar: as word lists, as tries, and for error messages.</summary>
public sealed class PreformUtilities(WordsModule w)
{
    /// <summary>
    /// Upstream's <c>PREFORM_ERROR_WORDS_CALLBACK</c> (installed by core): reports an
    /// error in the grammar. Without it, the error is reported on standard error.
    /// </summary>
    public Action<WordAssemblage, Nonterminal?, Production?, string>? PreformErrorCallback { get; set; }

    /// <summary>
    /// The words of production <paramref name="pnum"/> of a nonterminal, with
    /// <paramref name="ingredient"/> in place of each <c>...</c>.
    /// </summary>
    public static WordAssemblage Merge(Nonterminal nt, int pnum, WordAssemblage ingredient)
    {
        foreach (var pl in nt.ProductionLists)
        {
            var n = 0;
            foreach (var pr in pl.Productions)
            {
                if (n == pnum)
                {
                    var wa = WordAssemblages.Lit0();
                    for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
                    {
                        if (pt.PtokenCategory == PToken.FixedWordPtc)
                            wa = WordAssemblages.Join(wa, WordAssemblages.Lit1(pt.VePt));
                        else if (pt.PtokenCategory == PToken.MultipleWildcardPtc)
                            wa = WordAssemblages.Join(wa, ingredient);
                    }
                    return wa;
                }
                n++;
            }
        }
        return WordAssemblages.Lit0();
    }

    public static WordAssemblage WordingOf(Nonterminal nt, int pnum) => Merge(nt, pnum, WordAssemblages.Lit0());

    /// <summary>The single word of production <paramref name="pnum"/>, or null if it is not a single word.</summary>
    public static VocabularyEntry? Word(Nonterminal nt, int pnum)
    {
        var wa = Merge(nt, pnum, WordAssemblages.Lit0());
        var words = WordAssemblages.AsArray(wa, out var numWords);
        if (numWords == 1) return words[0];
        return null;
    }

    /// <summary>
    /// Finds the word in the same position in <paramref name="ntTo"/> as
    /// <paramref name="ve"/> has in <paramref name="ntFrom"/>, or returns
    /// <paramref name="ve"/> if there is none.
    /// </summary>
    public static VocabularyEntry FindCorrespondingWord(VocabularyEntry ve, Nonterminal ntFrom, Nonterminal ntTo)
    {
        for (var l = 0; l < ntFrom.ProductionLists.Count && l < ntTo.ProductionLists.Count; l++)
        {
            var from = ntFrom.ProductionLists[l].Productions;
            var to = ntTo.ProductionLists[l].Productions;
            for (var p = 0; p < from.Count && p < to.Count; p++)
                for (PToken? ptFrom = from[p].FirstPt, ptTo = to[p].FirstPt;
                    ptFrom is not null && ptTo is not null;
                    ptFrom = ptFrom.NextPt, ptTo = ptTo.NextPt)
                    if (ptFrom.PtokenCategory == PToken.FixedWordPtc && ptTo.PtokenCategory == PToken.FixedWordPtc)
                        if (ve == ptFrom.VePt)
                            return ptTo.VePt!;
        }
        return ve;
    }

    /// <summary>Compiles the grammar of a nonterminal for a language into a list of tries.</summary>
    public MatchAvinue? DefineTrie(Nonterminal nt, int end, object? language)
    {
        MatchAvinue? ave = null;
        foreach (var pl in nt.ProductionLists)
            if (pl.DefinitionLanguage == language)
            {
                if (pl.AsAvinue is not null) return pl.AsAvinue;
                var listGrammar = 2; // upstream's NOT_APPLICABLE: neither FALSE (0) nor TRUE (1)
                foreach (var pr in pl.Productions)
                {
                    var first = pr.FirstPt;
                    if (first is null) continue;
                    var second = first.NextPt;
                    if (second is not null && second.NextPt is not null)
                    {
                        w.Instrumentation.LogProduction(pr, false);
                        ProductionError(nt, pr, "trie line with more than 2 words");
                    }

                    var thisEnd = end;
                    PToken? entry = null;
                    if (first.PtokenCategory == PToken.MultipleWildcardPtc &&
                        second is not null && second.PtokenCategory == PToken.NonterminalPtc)
                    {
                        entry = second;
                        thisEnd = Tries.TrieEnd;
                    }
                    if (first.PtokenCategory == PToken.NonterminalPtc &&
                        second is not null && second.PtokenCategory == PToken.MultipleWildcardPtc)
                    {
                        entry = first;
                        thisEnd = Tries.TrieStart;
                    }
                    if (first.PtokenCategory == PToken.NonterminalPtc && second is null)
                    {
                        entry = first;
                    }

                    if (entry is not null)
                    {
                        if (listGrammar == 0) MixtureError(nt, pr);
                        var nextMt = Tries.DuplicateAvinue(DefineTrie(entry.NtPt!, thisEnd, language));
                        if (ave is null) ave = nextMt;
                        else
                        {
                            var m = ave;
                            while (m.Next is not null) m = m.Next;
                            m.Next = nextMt;
                        }
                        listGrammar = 1;
                    }
                    else
                    {
                        if (listGrammar == 1) MixtureError(nt, pr);
                        if (second is null)
                            ProductionError(nt, pr, "there should be two words here, a pattern and an instruction");
                        ave ??= Tries.NewAvinue(end);
                        var from = Str.New();
                        w.Foundation.WriteTo(from, "%V", first.VePt);
                        Tries.AddToAvinue(ave, from, Vocabulary.GetExemplar(second!.VePt!, false).ToString());
                        listGrammar = 0;
                    }
                }
                pl.AsAvinue = ave;
            }
        return ave;
    }

    private void MixtureError(Nonterminal nt, Production pr) =>
        ProductionError(nt, pr,
            "this should either be a list of other nonterminals, or a list of patterns " +
            "and instructions, but not a mixture");

    /// <summary>Logs every nonterminal compiled to tries.</summary>
    public void LogAvinues()
    {
        foreach (var nt in w.Nonterminals.All)
            foreach (var pl in nt.ProductionLists)
                if (pl.AsAvinue is not null)
                    w.Foundation.Log("\n\n%V ($J)\n%a", nt.NonterminalId, pl.DefinitionLanguage, pl.AsAvinue);
    }

    public void ProductionError(Nonterminal? nt, Production? pr, string message) =>
        Error(WordAssemblages.Lit0(), nt, pr, message);

    /// <summary>Reports an error in the grammar (upstream's <c>PreformUtilities::error</c>).</summary>
    public void Error(WordAssemblage baseText, Nonterminal? nt, Production? pr, string message)
    {
        if (PreformErrorCallback is not null)
        {
            PreformErrorCallback(baseText, nt, pr, message);
            return;
        }
        var f = w.Foundation;
        if (pr is not null)
        {
            f.Log("The production at fault is:\n");
            w.Instrumentation.LogProduction(pr, false);
            f.Log("\n");
        }
        var erm = Str.New();
        if (nt is null)
            f.WriteTo(erm, "(no nonterminal)");
        else
            f.WriteTo(erm, "nonterminal %w", Vocabulary.GetExemplar(nt.NonterminalId, false));
        f.WriteTo(erm, ": ");

        if (WordAssemblages.Nonempty(baseText))
            f.WriteTo(erm, "can't conjugate verb '%A': ", baseText);

        if (pr is not null)
        {
            var temp = Str.New();
            for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
            {
                w.Instrumentation.WritePtoken(temp, pt);
                if (pt.NextPt is not null) f.WriteTo(temp, " ");
            }
            f.WriteTo(erm, "line %d ('%S'): ", pr.MatchNumber, temp);
        }
        f.WriteTo(erm, "%s", message);
        f.Errors.WithText("Preform error: %S", erm);
    }
}
