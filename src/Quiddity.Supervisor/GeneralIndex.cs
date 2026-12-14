// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/General Index.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>Upstream's <c>Indexes::</c>: rendering a documentation index as HTML.</summary>
public static class Indexes
{
    /// <summary>Unicode "start of selected area", standing for an escaped open bracket.</summary>
    private const uint SavedOpenBracket = 0x0086;

    /// <summary>Unicode "end of selected area", standing for an escaped close bracket.</summary>
    private const uint SavedCloseBracket = 0x0087;

    public static void WriteExampleIndex(TextStream? OUT, CompiledDocumentation cd) =>
        WriteGeneralIndexInner(OUT, cd, true);

    public static void WriteGeneralIndex(TextStream? OUT, CompiledDocumentation cd) =>
        WriteGeneralIndexInner(OUT, cd, false);

    public static void WriteGeneralIndexInner(TextStream? OUT, CompiledDocumentation cd, bool justExamples)
    {
        var f = cd.Supervisor.Foundation;
        var lemmaList = IndexingData.Sort(cd, out var NL);
        CondenseSingleLineCategories(lemmaList, NL);
        f.Html.OpenWith(OUT, "div", "class=\"generalindex\"");
        RenderInSortedOrder(OUT, cd, lemmaList, NL, justExamples);
        f.Html.Close(OUT, "div");
    }

    /// <summary>
    /// Finds lines which can be condensed: a lemma whose term is longer than those of
    /// the lemmas before and after it is a peak, and the lemma before can be skipped if
    /// it has no references of its own.
    /// </summary>
    private static void CondenseSingleLineCategories(IndexLemma[] lemmaList, int NL)
    {
        for (var i = 0; i < NL; i++)
        {
            var il = lemmaList[i];
            if (il.LemmaSource != IndexLemmas.BodyLemmaSource) continue;
            var depth = IndexTerms.Subterms(il.Term);
            var nextdepth = 0;
            if (i + 1 < NL) nextdepth = IndexTerms.Subterms(lemmaList[i + 1].Term);
            if (nextdepth >= depth) continue; // next line is in the same category
            var excount = 1;
            while (i - excount >= 0)
            {
                var previl = lemmaList[i - excount];
                if (previl.LemmaSource != IndexLemmas.BodyLemmaSource) break;
                // Don't squash a category line with references:
                if (IndexLemmas.HasReferences(previl)) break;
                var prevdepth = IndexTerms.Subterms(previl.Term);
                // Don't squash a line that isn't a category ancestor of this one:
                if (prevdepth != depth - excount) break;
                // Don't squash a category line if the upcoming line is in the same category:
                if (prevdepth < nextdepth) break;
                // Okay, squash it, and increase the show count of the current line:
                excount++;
                previl.CategoriesToShow = 0;
                il.CategoriesToShow = excount;
            }
        }
    }

    private static void RenderInSortedOrder(TextStream? OUT, CompiledDocumentation cd, IndexLemma[] lemmaList, int NL,
        bool justExamples)
    {
        var f = cd.Supervisor.Foundation;
        AlphabetRow(OUT, cd, 1);
        f.Html.OpenWith(OUT, "table", "class=\"indextable\"");
        uint currentIncipit = 0;
        for (var i = 0; i < NL; i++)
        {
            var il = lemmaList[i];
            if (justExamples && il.LemmaSource == IndexLemmas.BodyLemmaSource) continue;
            if (!justExamples && il.LemmaSource == IndexLemmas.EgAltLemmaSource) continue;
            var incipit = Str.GetFirstChar(il.SortingKey);
            if (Characters.IsAlpha(incipit)) incipit = Characters.ToUpper(incipit);
            else incipit = '#';
            if (incipit != currentIncipit)
            {
                if (currentIncipit != 0) EndBlock(f, OUT);
                currentIncipit = incipit;
                NoteLetter(cd, currentIncipit);
                // Start a block of the index:
                f.Html.OpenTag(OUT, "tr");
                f.Html.OpenWith(OUT, "td", "class=\"letterblock\"");
                var inc = Str.New();
                if (currentIncipit == '#') f.WriteTo(inc, "NN");
                else Streams.PutC(currentIncipit, inc);
                f.Html.Anchor(OUT, inc);
                MajusculeHeading(OUT, cd, inc, true);
                f.Html.Close(OUT, "td");
                f.Html.OpenTag(OUT, "td");
            }
            // Place an anchor for the index entry:
            var anc = Str.New();
            f.WriteTo(anc, "l%d", il.AllocationId);
            f.Html.Anchor(OUT, anc);
            RenderEntry(OUT, cd, il);
        }
        if (currentIncipit != 0) EndBlock(f, OUT);
        f.Html.Close(OUT, "table");
        AlphabetRow(OUT, cd, 2);
    }

    private static void EndBlock(FoundationModule f, TextStream? OUT)
    {
        f.Html.Close(OUT, "td");
        f.Html.Close(OUT, "tr");
    }

    private static void RenderEntry(TextStream? OUT, CompiledDocumentation cd, IndexLemma il)
    {
        var f = cd.Supervisor.Foundation;
        if (il.CategoriesToShow == 0) return;
        var depth = IndexTerms.Subterms(il.Term);
        if (depth == 0) InternalErrorException.Raise("no indexing categories", "inbuild/supervisor-module/Chapter 7/General Index.w", 112);
        IfmExample? EG = null;
        // Find the example relevant to this entry:
        if (il.LemmaSource != IndexLemmas.BodyLemmaSource)
            foreach (var r in il.References)
                if (r.Posn.Example is not null)
                    EG = r.Posn.Example;
        var indent = 4 * (depth - il.CategoriesToShow); // measured in em-spaces
        f.Html.OpenWith(OUT, "p", "class=\"indexentry\" style=\"margin-left: %dem;\"", indent);
        var ccount = 0;
        for (var catnum = depth - il.CategoriesToShow; catnum < depth; catnum++)
        {
            if (ccount > 0) f.WriteTo(OUT, ", ");
            RenderCategory(OUT, cd, il, catnum, EG);
            ccount++;
        }
        f.WriteTo(OUT, "&nbsp;&nbsp;");
        var lc = 0;

        // Render the references:
        foreach (var r in il.References)
        {
            if (lc++ > 0) f.WriteTo(OUT, ", ");
            var volumeNumber = r.Posn.VolumeNumber;
            var S = r.Posn.Latest;
            var E = r.Posn.Example;
            if (E is not null && S is null) S = E.Cue;
            if (S is null && E is null) InternalErrorException.Raise("unknown destination in index reference", "inbuild/supervisor-module/Chapter 7/General Index.w", 233);
            var linkClass = Str.Literal("indexlink");
            if (volumeNumber > 0) linkClass = Str.Literal("indexlinkalt");
            var link = Str.New();
            TextStream? A = null;
            if (S is not null)
            {
                for (var i = 0; i < Str.Len(S.Stashed); i++)
                {
                    var c = Str.GetAt(S.Stashed, i);
                    if (c == ':') break;
                    if (Characters.IsDigit(c) || c == '.') Streams.PutC(c, link);
                }
                A = MarkdownVariations.UrlForHeading(S);
            }
            if (E is not null)
            {
                if (S is not null) f.WriteTo(link, " ");
                f.WriteTo(link, "ex %S", E.Insignia);
                if (EG is null) A = E.Url;
            }
            GeneralLink(f, OUT, linkClass, A, link);
        }

        // Render the cross-references:
        if (il.CrossReferences.Count > 0)
        {
            if (lc > 0) f.WriteTo(OUT, "; ");
            f.Html.OpenWith(OUT, "span", "class=\"indexsee\"");
            f.WriteTo(OUT, "see ");
            if (lc > 0) f.WriteTo(OUT, "also ");
            f.Html.Close(OUT, "span");
            var c = 0;
            foreach (var xref in il.CrossReferences)
            {
                if (c++ > 0) f.WriteTo(OUT, "; ");
                var ils = IndexingData.RetrieveLemma(cd, xref.P);
                if (ils is null) InternalErrorException.Raise("no such xref", "inbuild/supervisor-module/Chapter 7/General Index.w", 268);
                var url = Str.New();
                f.WriteTo(url, "#l%d", ils!.AllocationId);
                var see = Str.New();
                IndexTerms.Paraphrase(f, see, cd, xref.P);
                GeneralLink(f, OUT, Str.Literal("indexseelink"), url, see);
            }
        }
        f.Html.Close(OUT, "p");
    }

    private static void RenderCategory(TextStream? OUT, CompiledDocumentation cd, IndexLemma il, int catnum,
        IfmExample? EG)
    {
        var f = cd.Supervisor.Foundation;
        var ic = il.Term.Categories[catnum];
        if (ic is null) InternalErrorException.Raise("no indexing category", "inbuild/supervisor-module/Chapter 7/General Index.w", 139);
        var itext = il.Term.Texts[catnum];
        if (itext is null) InternalErrorException.Raise("no indexing text", "inbuild/supervisor-module/Chapter 7/General Index.w", 141);
        var lemmaWording = Str.New();

        // Resolve backslash escapes in plain text: an escaped character is literal, and
        // escaped round brackets are made impossible to confuse with unescaped ones.
        var plainText = itext;
        for (int i = 0, L = Str.Len(plainText); i < L; i++)
        {
            var c = Str.GetAt(plainText, i);
            if (c == '\\')
            {
                var n = Str.GetAt(plainText, ++i);
                if (n == '(') n = SavedOpenBracket;
                if (n == ')') n = SavedCloseBracket;
                Streams.PutC(n, lemmaWording);
            }
            else Streams.PutC(c, lemmaWording);
        }
        EscapeHtmlCharactersIn(lemmaWording);

        if (ic!.CatBracketed)
        {
            // Deal with unescaped brackets if the category makes them significant.
            var mr = new MatchResults();
            while (Regexp.Match(mr, lemmaWording, "(%c*?)%(%(%+ %+%)%)(%c*)"))
            {
                Str.Clear(lemmaWording);
                f.WriteTo(lemmaWording, "%S<span class=\"index%Sbracketed\">%c+ +%c</span>%S",
                    mr.Exp[0], ic.CatName, SavedOpenBracket, SavedCloseBracket, mr.Exp[1]);
            }
            while (Regexp.Match(mr, lemmaWording, "(%c*?)%(%(%- %-%)%)(%c*)"))
            {
                Str.Clear(lemmaWording);
                f.WriteTo(lemmaWording, "%S<span class=\"index%Sbracketed\">%c- -%c</span>%S",
                    mr.Exp[0], ic.CatName, SavedOpenBracket, SavedCloseBracket, mr.Exp[1]);
            }
            var Lb = Str.New();
            var Rb = Str.New();
            if (!ic.CatUnbracketed) Streams.PutC(SavedOpenBracket, Lb);
            if (!ic.CatUnbracketed) Streams.PutC(SavedCloseBracket, Rb);
            while (Regexp.Match(mr, lemmaWording, "(%c*?)%((%c*?)%)(%c*)"))
            {
                Str.Clear(lemmaWording);
                f.WriteTo(lemmaWording, "%S<span class=\"index%Sbracketed\">%S%S%S</span>%S",
                    mr.Exp[0], ic.CatName, Lb, mr.Exp[1], Rb, mr.Exp[2]);
            }
        }

        // Restore any escaped round brackets:
        for (var i = 0; i < Str.Len(lemmaWording); i++)
        {
            var d = Str.GetAt(lemmaWording, i);
            if (d == SavedOpenBracket) Str.PutAt(lemmaWording, i, '(');
            if (d == SavedCloseBracket) Str.PutAt(lemmaWording, i, ')');
        }

        // Render the lemma text:
        if (il.LemmaSource == IndexLemmas.EgNameLemmaSource)
        {
            f.Html.OpenTag(OUT, "b");
            if (EG is not null) f.Html.OpenWith(OUT, "a", "href=\"%S\"", EG.Url);
        }
        f.Html.OpenWith(OUT, "span", "class=\"index%S\"", ic.CatName);
        f.WriteTo(OUT, "%S", lemmaWording);
        f.Html.Close(OUT, "span");
        if (il.LemmaSource == IndexLemmas.EgNameLemmaSource)
        {
            if (EG is not null) f.Html.Close(OUT, "a");
            f.Html.Close(OUT, "b");
        }

        // Render the category gloss:
        if (Str.Len(ic.CatGlossed) > 0)
            f.WriteTo(OUT, "&nbsp;<span class=\"indexgloss\">%S</span>", ic.CatGlossed);
    }

    public static void GeneralLink(FoundationModule f, TextStream? OUT, TextStream? cl, TextStream? to, TextStream? text)
    {
        f.Html.BeginLinkWithClass(OUT, cl, to);
        f.WriteTo(OUT, "%S", text);
        f.Html.EndLink(OUT);
    }

    public static void EscapeHtmlCharactersIn(TextStream text)
    {
        var modified = Str.New();
        for (int i = 0, L = Str.Len(text); i < L; i++)
        {
            var c = Str.GetAt(text, i);
            switch (c)
            {
                case '"': Streams.Literal(modified, "&quot;"); break;
                case '<': Streams.Literal(modified, "&lt;"); break;
                case '>': Streams.Literal(modified, "&gt;"); break;
                case '&':
                    {
                        if (Str.GetAt(text, i + 1) == '#') { Streams.PutC(c, modified); break; }
                        var j = i + 1;
                        while (Characters.IsAlnum(Str.GetAt(text, j))) j++;
                        if (j > i + 1 && Str.GetAt(text, j) == ';') { Streams.PutC(c, modified); break; }
                        Streams.Literal(modified, "&amp;");
                        break;
                    }
                default: Streams.PutC(c, modified); break;
            }
        }
        Str.Copy(text, modified);
    }

    public static void NoteLetter(CompiledDocumentation cd, uint c)
    {
        var i = c - (uint)'A';
        if (i < 26) cd.Id.LettersTaken[i] = true;
    }

    public static void AlphabetRow(TextStream? OUT, CompiledDocumentation cd, int sequence)
    {
        var f = cd.Supervisor.Foundation;
        switch (sequence)
        {
            case 1:
                for (var i = 0; i < 26; i++) cd.Id.LettersTaken[i] = false;
                break;
            case 2:
                {
                    var faked = false;
                    for (var i = 0; i < 26; i++)
                        if (!cd.Id.LettersTaken[i])
                        {
                            if (!faked) { faked = true; f.Html.OpenTag(OUT, "p"); }
                            var singleton = Str.New();
                            Streams.PutC((uint)('A' + i), singleton);
                            f.Html.Anchor(OUT, singleton);
                        }
                    if (faked) f.Html.Close(OUT, "p");
                    break;
                }
        }
        if (cd.Id.UseSimplifiedLetterRows)
        {
            f.Html.OpenTag(OUT, "p");
        }
        else
        {
            f.Html.OpenWith(OUT, "table", "class=\"fullwidth\"");
            f.Html.OpenTag(OUT, "tr");
            f.Html.OpenWith(OUT, "td", "class=\"letterinrow\"");
        }
        for (var letter = 'A'; letter <= 'Z'; letter++)
        {
            var to = Str.New();
            f.WriteTo(to, "#%c", (uint)letter);
            var text = Str.New();
            Streams.PutC(letter, text);
            GeneralLink(f, OUT, Str.Literal("letterlink"), to, text);
            if (letter == 'Z') break;
            // Between:
            if (cd.Id.UseSimplifiedLetterRows) f.WriteTo(OUT, " / ");
            else
            {
                f.Html.Close(OUT, "td");
                f.Html.OpenWith(OUT, "td", "class=\"letterinrow\"");
            }
        }
        if (cd.Id.UseSimplifiedLetterRows)
        {
            f.Html.Close(OUT, "p");
        }
        else
        {
            f.Html.Close(OUT, "td");
            f.Html.Close(OUT, "tr");
            f.Html.Close(OUT, "table");
        }
    }

    /// <summary>
    /// Writes the typographically dramatic link letters A, B, C, ..., or a fatter
    /// heading if a longer text is supplied.
    /// </summary>
    public static void MajusculeHeading(TextStream? OUT, CompiledDocumentation cd, TextStream? displayText,
        bool singleLetter)
    {
        var f = cd.Supervisor.Foundation;
        if (cd.Id.UseSimplifiedLetterRows)
        {
            if (singleLetter)
                f.Html.BeginDivWithClassS(OUT, Str.Literal("majuscule"),
                    "inbuild/supervisor-module/Chapter 7/General Index.w", 396);
            else
                f.Html.BeginDivWithClassS(OUT, Str.Literal("stretchymajuscule"),
                    "inbuild/supervisor-module/Chapter 7/General Index.w", 398);
            f.Html.OpenWith(OUT, "span", "class=\"majusculelettering\"");
            f.WriteTo(OUT, "%S", displayText);
            f.Html.Close(OUT, "span");
            f.Html.EndDiv(OUT);
        }
        else
        {
            f.WriteTo(OUT, "<b>%S</b>", displayText);
        }
    }
}
