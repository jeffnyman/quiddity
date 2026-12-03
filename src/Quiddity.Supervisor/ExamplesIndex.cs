// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Examples Index.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// Details for the alphabetic example index (upstream's <c>example_index_data</c>).
/// They are created through the object registry, since the index lists them all in
/// creation order before sorting.
/// </summary>
public sealed class ExampleIndexData : Allocated
{
    public bool AlphaIndexEmbolden;
    public TextStream AlphaIndexRubric = null!;
    public TextStream AlphaIndexSubtitle = null!;
    public MarkdownItem? AlphaIndexToS;
    public IfmExample? AlphaIndexToE;
    public TextStream SortKey = null!;
}

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>example_index_data_by_rubric</c>.</summary>
    internal Dict? ExampleIndexDataByRubric;
}

/// <summary>
/// Upstream's <c>ExamplesIndex::</c>: indexes of examples. Nothing in the tools calls
/// these functions; they are ported for completeness.
/// </summary>
public static class ExamplesIndex
{
    public static void AddToAlphabeticExamplesIndex(CompiledDocumentation cd, TextStream? givenRubric,
        MarkdownItem? indexToS, IfmExample? indexToE, bool boldFlag)
    {
        var s = cd.Supervisor;
        var sortKey = Str.New();
        var subtitle = Str.New();
        Str.Copy(sortKey, givenRubric);
        IndexLemmas.ImproveAlphabetisation(cd, sortKey);
        var eid = s.Foundation.Memory.Create<ExampleIndexData>();
        eid.AlphaIndexEmbolden = boldFlag;
        eid.AlphaIndexRubric = Str.Duplicate(givenRubric);
        eid.AlphaIndexSubtitle = Str.Duplicate(subtitle);
        eid.AlphaIndexToS = indexToS;
        eid.AlphaIndexToE = indexToE;
        eid.SortKey = Str.Duplicate(sortKey);
        s.ExampleIndexDataByRubric ??= Dictionaries.New(100, false);
        Dictionaries.Create(s.ExampleIndexDataByRubric, sortKey);
        Dictionaries.WriteValue(s.ExampleIndexDataByRubric, sortKey, eid);
    }

    public static void WriteAlphabeticalExamplesIndex(TextStream? OUT, CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        // Stock the alphabetical index:
        foreach (var E in cd.Examples)
        {
            if (Str.Len(E.ExSubtitle) > 0)
            {
                var indexAs = Str.New();
                f.WriteTo(indexAs, "%S: %S", E.Name, E.ExSubtitle);
                AddToAlphabeticExamplesIndex(cd, indexAs, null, E, true);
            }
            else if (Str.Eq(E.ExIndex, E.Name))
            {
                AddToAlphabeticExamplesIndex(cd, E.ExIndex, null, E, false);
            }
            else
            {
                AddToAlphabeticExamplesIndex(cd, E.Name, null, E, true);
                if (Str.Len(E.ExIndex) > 0) AddToAlphabeticExamplesIndex(cd, E.ExIndex, null, E, false);
            }
        }
        Indexes.AlphabetRow(OUT, cd, 1);
        f.Html.OpenWith(OUT, "table", "class=\"indextable\"");
        var eidList = f.Memory.LoopOver<ExampleIndexData>().ToArray();
        QSort.Sort(eidList, SortComparison);
        var currentSubtitle = Str.New();
        uint currentLetter = 0;
        var firstLetterBlock = true;
        foreach (var eid in eidList)
        {
            var initial = Str.GetFirstChar(eid.SortKey);
            if (Characters.IsDigit(initial)) initial = '#';
            if (initial != currentLetter)
            {
                // Start a new letter block:
                currentLetter = initial;
                if (!firstLetterBlock)
                {
                    f.Html.Tag(OUT, "br");
                    f.Html.Close(OUT, "td");
                    f.Html.Close(OUT, "tr");
                }
                var ucCurrentLetter = Characters.ToUpper(currentLetter);
                f.Html.OpenTag(OUT, "tr");
                f.Html.OpenWith(OUT, "td", "class=\"letterblock\"");
                var inc = Str.New();
                Streams.PutC(ucCurrentLetter, inc);
                f.Html.Anchor(OUT, inc);
                Indexes.MajusculeHeading(OUT, cd, inc, true);
                Indexes.NoteLetter(cd, ucCurrentLetter);
                f.Html.Close(OUT, "td");
                f.Html.OpenTag(OUT, "td");
                firstLetterBlock = false;
            }
            var url = Str.New();
            // Work out the URL of this example:
            if (eid.AlphaIndexToS is not null)
                f.WriteTo(url, "%S", MarkdownVariations.UrlForHeading(eid.AlphaIndexToS));
            else if (eid.AlphaIndexToE is not null)
                f.WriteTo(url, "%S", MarkdownVariations.UrlForHeading(eid.AlphaIndexToE.Cue));
            // Write an alphabetical-index entry:
            f.Html.OpenWith(OUT, "p", "class=\"indexentry\"");
            if (Str.Len(eid.AlphaIndexSubtitle) > 0)
            {
                if (Str.Ne(eid.AlphaIndexSubtitle, currentSubtitle))
                {
                    f.WriteTo(OUT, "<b>%S</b><br />", eid.AlphaIndexSubtitle);
                    Str.Copy(currentSubtitle, eid.AlphaIndexSubtitle);
                }
                f.WriteTo(OUT, "&#160;&#160;&#160;&#160;");
            }
            if (eid.AlphaIndexEmbolden) f.Html.OpenTag(OUT, "b");
            var linkText = Str.New();
            Str.Copy(linkText, eid.AlphaIndexRubric);
            Indexes.EscapeHtmlCharactersIn(linkText);
            Indexes.GeneralLink(f, OUT, Str.Literal("standardlink"), url, linkText);
            if (eid.AlphaIndexEmbolden) f.Html.Close(OUT, "b");
            f.Html.Close(OUT, "p");
        }
        // End a letter block:
        f.Html.Close(OUT, "td");
        f.Html.Close(OUT, "tr");
        f.Html.Close(OUT, "table");
        f.Html.OpenTag(OUT, "p");
        f.Html.Close(OUT, "p");
        Indexes.AlphabetRow(OUT, cd, 2);
    }

    public static int SortComparison(ExampleIndexData L1, ExampleIndexData L2) => Str.Cmp(L1.SortKey, L2.SortKey);

    public static void WriteThematicExamplesIndex(TextStream? OUT, CompiledDocumentation cd) =>
        WriteIndexForVolume(OUT, cd, false);

    public static void WriteNumericalExamplesIndex(TextStream? OUT, CompiledDocumentation cd) =>
        WriteIndexForVolume(OUT, cd, true);

    public static void WriteIndexForVolume(TextStream? OUT, CompiledDocumentation cd, bool whichWay) =>
        DocumentationRenderer.RenderToc(OUT, cd);
}
