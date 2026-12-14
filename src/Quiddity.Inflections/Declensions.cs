// Ported from Inform 7, inflections module: Chapter 3/Declensions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;
using L = Quiddity.Inflections.Lcon;

namespace Quiddity.Inflections;

/// <summary>
/// A set of wordings, one for each grammatical case (upstream's <c>declension</c>).
/// Upstream copies declensions by value; here a declension is made once, by the
/// functions of <see cref="Declensions"/>, and never changed afterwards, so it can be
/// shared.
/// </summary>
public sealed class Declension
{
    public Declension(object? withinLanguage)
    {
        WithinLanguage = withinLanguage;
        Array.Fill(WordingCased, Wordings.EmptyWording);
    }

    public object? WithinLanguage { get; }

    public Wording[] WordingCased { get; } = new Wording[L.MaxGrammaticalCases];

    public int[] LconCased { get; } = new int[L.MaxGrammaticalCases];
}

/// <summary>Declensions: inflected variations of a stem according to case (upstream's <c>Declensions::</c>).</summary>
public static class Declensions
{
    /// <summary>The number of cases in the language, from <c>&lt;grammatical-case-names&gt;</c>.</summary>
    public static int NoCases(InflectionsModule m, object? nl)
    {
        var nt = m.Nonterminals.GrammaticalCaseNames;
        foreach (var pl in nt.ProductionLists)
        {
            if (pl.DefinitionLanguage is null || pl.DefinitionLanguage == nl)
            {
                var c = pl.Productions.Count;
                if (c >= L.MaxGrammaticalCases)
                    Error(m, nt, nl, Str.Literal("too many cases"));
                return c;
            }
        }
        Error(m, nt, nl, Str.Literal("not provided for this language"));
        return -1;
    }

    /// <summary>Writes a declension, each case with its article, for debugging.</summary>
    public static void Writer(InflectionsModule m, TextStream? output, Declension d, Declension ad)
    {
        var f = m.Foundation;
        var nt = m.Nonterminals.GrammaticalCaseNames;
        var nc = NoCases(m, d.WithinLanguage);
        foreach (var pl in nt.ProductionLists)
        {
            if (pl.DefinitionLanguage is null || pl.DefinitionLanguage == d.WithinLanguage)
            {
                var c = 0;
                foreach (var pr in pl.Productions)
                {
                    if (pr.FirstPt is null ||
                        pr.FirstPt.PtokenCategory != PToken.FixedWordPtc ||
                        pr.FirstPt.NextPt is not null)
                        Error(m, nt, d.WithinLanguage, Str.Literal("too complex"));
                    if (c > 0) f.WriteTo(output, ", ");
                    f.WriteTo(output, "%w: %W %W", Vocabulary.GetExemplar(pr.FirstPt!.VePt!, true),
                        ad.WordingCased[c], d.WordingCased[c]);
                    c++;
                    if (c >= nc) break;
                }
                f.WriteTo(output, "\n");
                return;
            }
        }
        Error(m, nt, d.WithinLanguage, Str.Literal("not provided for this language"));
    }

    /// <summary>The form for case <paramref name="c"/>.</summary>
    public static Wording InCase(InflectionsModule m, Declension d, int c)
    {
        if (c < 0 || c >= NoCases(m, d.WithinLanguage))
            InternalErrorException.Raise("case out of range", "services/inflections-module/Chapter 3/Declensions.w", 75);
        return d.WordingCased[c];
    }

    /// <summary>Declines a noun, using <c>&lt;noun-declension&gt;</c>.</summary>
    public static Declension OfNoun(InflectionsModule m, Wording wd, object? nl, int gen, int num)
    {
        nl = DefaultLanguage.Get(m, nl);
        var d = DeclineInner(m, wd, nl, gen, num, m.Nonterminals.NounDeclension);
        FixTheOrigin(m, d, wd, nl);
        return d;
    }

    /// <summary>Declines an article, using <c>&lt;article-declension&gt;</c>.</summary>
    public static Declension OfArticle(InflectionsModule m, Wording wd, object? nl, int gen, int num)
    {
        nl = DefaultLanguage.Get(m, nl);
        var d = DeclineInner(m, wd, nl, gen, num, m.Nonterminals.ArticleDeclension);
        FixTheOrigin(m, d, wd, nl);
        return d;
    }

    /// <summary>Gives every inflected form the source location of the stem.</summary>
    private static void FixTheOrigin(InflectionsModule m, Declension d, Wording wd, object? nl)
    {
        var lexer = m.Words.Lexer;
        for (var c = 0; c < NoCases(m, nl); c++)
            foreach (var i in d.WordingCased[c].WordNumbers())
                lexer.SetWordLocation(i, lexer.WordLocation(Wordings.FirstWn(wd)));
    }

    /// <summary>Declines by the table which the nonterminal <paramref name="nt"/> expresses.</summary>
    public static Declension DeclineInner(InflectionsModule m, Wording wd, object? nl, int gen, int num, Nonterminal nt)
    {
        nl = DefaultLanguage.Get(m, nl);
        var d = new Declension(nl);
        var count = 0;
        foreach (var pl in nt.ProductionLists)
        {
            if (pl.DefinitionLanguage is null || pl.DefinitionLanguage == nl)
            {
                count++;
                foreach (var pr in pl.Productions)
                {
                    if (pr.FirstPt is null ||
                        pr.FirstPt.PtokenCategory != PToken.FixedWordPtc ||
                        pr.FirstPt.NextPt is null ||
                        pr.FirstPt.NextPt.PtokenCategory != PToken.NonterminalPtc)
                        Error(m, nt, nl, Str.Literal("line malformed"));
                    var genderLetter = Vocabulary.GetExemplar(pr.FirstPt!.VePt!, false);
                    if (genderLetter[0] == '*' ||
                        (genderLetter[0] == 'm' && gen == L.MasculineGender) ||
                        (genderLetter[0] == 'f' && gen == L.FeminineGender) ||
                        (genderLetter[0] == 'n' && gen == L.NeuterGender))
                    {
                        // Decline according to this row in the declension nonterminal.
                        bool found;
                        var gnt = pr.FirstPt.NextPt!.NtPt!;
                        if (pr.FirstPt.NextPt.NextPt is null)
                        {
                            d = DeclineFromIrregulars(m, wd, nl, gnt, gen, num, out found);
                        }
                        else
                        {
                            if (pr.FirstPt.NextPt.NextPt.PtokenCategory != PToken.NonterminalPtc ||
                                pr.FirstPt.NextPt.NextPt.NextPt is not null)
                                Error(m, nt, nl, Str.Literal("line must end with two nonterminals"));
                            var tnt = pr.FirstPt.NextPt.NextPt.NtPt!;
                            d = DeclineFromGroups(m, wd, nl, gnt, tnt, gen, num, out found);
                        }
                        if (found) return d;
                    }
                }
            }
        }
        if (count == 0)
            Error(m, nt, nl, Str.Literal("noun declensions seem not to be provided for this language"));
        else
            Error(m, nt, nl, Str.Literal("noun declension table exists but was unterminated"));
        return d;
    }

    /// <summary>For the two-token form of row, <c>gender table</c>: a table of irregular stems.</summary>
    public static Declension DeclineFromIrregulars(InflectionsModule m, Wording wd, object? nl, Nonterminal gnt,
        int gen, int num, out bool found)
    {
        found = false;
        var d = new Declension(nl);
        if (Wordings.Length(wd) == 1)
            foreach (var pl in gnt.ProductionLists)
                if (pl.DefinitionLanguage is null || pl.DefinitionLanguage == nl)
                    foreach (var pr in pl.Productions)
                    {
                        var stem = pr.FirstPt!.VePt;
                        if (stem == m.Words.Lexer.Word(Wordings.FirstWn(wd)))
                        {
                            found = true;
                            int c = 0, nc = NoCases(m, nl);
                            for (var pt = pr.FirstPt.NextPt; pt is not null; pt = pt.NextPt)
                            {
                                if (pt.PtokenCategory != PToken.FixedWordPtc)
                                    Error(m, gnt, nl,
                                        Str.Literal("nonterminals are not allowed in irregular declensions"));
                                if ((num == L.SingularNumber && c < nc) || (num == L.PluralNumber && c >= nc))
                                {
                                    var stemText = Str.New();
                                    var result = Str.New();
                                    m.Foundation.WriteTo(stemText, "%W", wd);
                                    Inflect.FollowSuffixInstruction(result, stemText,
                                        Vocabulary.GetExemplar(pt.VePt!, true));
                                    d.WordingCased[c % nc] = m.Words.Feeds.FeedText(result);
                                    d.LconCased[c % nc] = Lcon(gen, num, c % nc);
                                }
                                c++;
                            }
                            if (c < 2 * nc) Error(m, gnt, nl, Str.Literal("too few cases in irregular declension"));
                            if (c > 2 * nc) Error(m, gnt, nl, Str.Literal("too many cases in irregular declension"));
                            return d;
                        }
                    }
        return d;
    }

    /// <summary>For the three-token form of row, <c>gender grouper table</c>.</summary>
    public static Declension DeclineFromGroups(InflectionsModule m, Wording wd, object? nl, Nonterminal gnt,
        Nonterminal nt, int gen, int num, out bool found)
    {
        var d = new Declension(nl);
        var from = Str.New();
        m.Foundation.WriteTo(from, "%+W", wd);
        var groupTrie = m.Words.PreformUtilities.DefineTrie(gnt, Tries.TrieEnd, DefaultLanguage.Get(m, nl));
        var resultText = Tries.SearchAvinue(groupTrie, from);
        if (resultText is null)
        {
            found = false;
        }
        else
        {
            found = true;
            var result = WideText.FromString(resultText);
            var group = (int)result[0] - '0';
            if (group <= 0 || group > 9)
                Error(m, nt, nl, Str.Literal("noun declension grouper result not a group number"));
            if (result[1] != 0)
            {
                var u = (int)result[1] - '0';
                if (u < 0 || u > 9)
                    Error(m, nt, nl, Str.Literal("noun declension grouper result not a group number"));
                group = group * 10 + u;
                if (result[2] != 0)
                    Error(m, nt, nl, Str.Literal("noun declension grouper result too high"));
            }
            foreach (var pl in nt.ProductionLists)
                if (pl.DefinitionLanguage is null || pl.DefinitionLanguage == nl)
                    foreach (var pr in pl.Productions)
                    {
                        if (pr.FirstPt is null ||
                            pr.FirstPt.PtokenCategory != PToken.NonterminalPtc ||
                            pr.FirstPt.NextPt is not null)
                            Error(m, nt, nl, Str.Literal("noun declension nonterminal malformed"));
                        if (--group == 0)
                            return DeclineFrom(m, wd, nl, pr.FirstPt!.NtPt!, gen, num);
                    }
            Error(m, nt, nl, Str.Literal("noun declension nonterminal has too few groups"));
        }
        return d;
    }

    /// <summary>Declines by a table of 2N one-word instructions, for N cases singular and then plural.</summary>
    public static Declension DeclineFrom(InflectionsModule m, Wording wd, object? nl, Nonterminal nt, int gen, int num)
    {
        int c = 0, nc = NoCases(m, nl);
        var d = new Declension(nl);
        foreach (var pl in nt.ProductionLists)
        {
            if (pl.DefinitionLanguage is null || pl.DefinitionLanguage == nl)
            {
                foreach (var pr in pl.Productions)
                {
                    if (pr.FirstPt is null ||
                        pr.FirstPt.PtokenCategory != PToken.FixedWordPtc ||
                        pr.FirstPt.NextPt is not null)
                        Error(m, nt, nl, Str.Literal("declension too complex"));
                    if ((c < nc && num == L.SingularNumber) || (c >= nc && num == L.PluralNumber))
                    {
                        var stem = Str.New();
                        var result = Str.New();
                        m.Foundation.WriteTo(stem, "%+W", wd);
                        Inflect.FollowSuffixInstruction(result, stem,
                            Vocabulary.GetExemplar(pr.FirstPt!.VePt!, true));
                        d.WordingCased[c % nc] = m.Words.Feeds.FeedText(result);
                        d.LconCased[c % nc] = Lcon(gen, num, c % nc);
                    }
                    c++;
                }
                if (c < 2 * nc) Error(m, nt, nl, Str.Literal("too few cases in declension"));
                if (c > 2 * nc) Error(m, nt, nl, Str.Literal("too many cases in declension"));
                return d;
            }
        }
        Error(m, nt, nl, Str.Literal("declension unavailable"));
        return d;
    }

    /// <summary>The constant for a gender, number and case.</summary>
    public static int Lcon(int gen, int num, int c)
    {
        var l = L.Base();
        l = L.SetNumber(l, num);
        l = L.SetGender(l, gen);
        l = L.SetCase(l, c);
        return l;
    }

    /// <summary>
    /// Reports an error in the declension grammar: through the core module's hook if
    /// it is installed, and otherwise on standard error, as an internal error.
    /// </summary>
    public static void Error(InflectionsModule m, Nonterminal? nt, object? nl, TextStream err)
    {
        if (m.PreformErrorCallback is not null)
        {
            m.PreformErrorCallback(nt, nl, err);
            return;
        }
        var f = m.Foundation;
        f.WriteTo(f.StdErr, "Declension error in Preform syntax ");
        if (nt is not null) f.WriteTo(f.StdErr, "in the nonterminal '%V'", nt.NonterminalId);
        f.WriteTo(f.StdErr, ": %S\n", err);
        InternalErrorException.Raise("halted with Preform syntax error", "services/inflections-module/Chapter 3/Declensions.w", 307);
    }
}
