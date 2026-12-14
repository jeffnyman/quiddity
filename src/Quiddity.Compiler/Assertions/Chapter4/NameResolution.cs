// Ported from Inform 7, assertions module: Chapter 4/Name Resolution.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>name_resolution_data</c>.</summary>
public sealed class NameResolutionData
{
    public int HeadingCount;
    public Noun? NextUnderHeading;
    public int SearchScore;
    public Noun? NextToSearch;
}

public sealed partial class AssertionsModule
{
    public int NounsPlacedUnderHeadings; // nouns_placed_under_headings
    public Noun? NtSearchStart; // nt_search_start
    public Noun? NtSearchFinish; // nt_search_finish
    public Heading? NounSearchListValidForThisHeading; // noun_search_list_valid_for_this_heading
}

/// <summary>
/// Resolving names of nouns, which can be ambiguous, by preferring those declared
/// closest to the current sentence in the heading structure (upstream's <c>NameResolution::</c>).
/// </summary>
public static partial class NameResolution
{
    /// <summary>The nouns listed under a heading, in order (upstream's <c>LOOP_OVER_NOUNS_UNDER</c>).</summary>
    private static IEnumerable<Noun> NounsUnder(CompilerModule cm, Heading h)
    {
        for (var nt = (Noun?)h.ListOfContents; nt is not null; nt = Data(cm, nt)!.NextUnderHeading)
            yield return nt;
    }

    /// <summary>The nouns in the current search list, in order (upstream's <c>LOOP_OVER_NT_SEARCH_LIST</c>).</summary>
    private static IEnumerable<Noun> SearchList(CompilerModule cm)
    {
        for (var nt = cm.Assertions.NtSearchStart; nt is not null; nt = Data(cm, nt)!.NextToSearch)
            yield return nt;
    }

    public static void Initialise(CompilerModule cm, Noun? N)
    {
        if (N is null) InternalErrorException.Raise("tried to initialise resolution data for null noun", "inform7/assertions-module/Chapter 4/Name Resolution.w", 26);
        Disturb(cm);
        if (cm.Syntax.CurrentSentence is not null)
        {
            var h = Headings.OfWording(cm.Supervisor, Node.GetText(cm.Syntax.CurrentSentence));
            if (h is not null)
            {
                cm.Assertions.NounsPlacedUnderHeadings++;
                var nrd = Data(cm, N)!;
                nrd.NextToSearch = null;
                if (h.LastInListOfContents is null) h.ListOfContents = N;
                else Data(cm, (Noun)h.LastInListOfContents)!.NextUnderHeading = N;
                nrd.NextUnderHeading = null;
                h.LastInListOfContents = N;
            }
        }
        VerifyDivisions(cm);
    }

    public static void AttachNoun(CompilerModule cm, Noun? N)
    {
        if (cm.Syntax.CurrentSentence is null) return;
    }

    /// <summary>
    /// Upstream holds these data by value in the noun; here they are made the first time
    /// they are needed, which is equivalent since a new noun's data is all zeroes.
    /// </summary>
    public static NameResolutionData? Data(CompilerModule cm, Noun? N)
    {
        if (N is null) InternalErrorException.Raise("tried to fetch resolution data for null noun", "inform7/assertions-module/Chapter 4/Name Resolution.w", 48);
        N!.NameResolution ??= new NameResolutionData();
        return (NameResolutionData)N.NameResolution;
    }

    public static void VerifyDivisions(CompilerModule cm)
    {
        int total = 0;
        var disaster = false;
        foreach (var nt in cm.Foundation.Memory.LoopOver<Noun>())
            Data(cm, nt)!.HeadingCount = 0;
        var T = Task.SyntaxTree(cm)!;
        foreach (var h in ((HeadingTree)T.Headings!).Subordinates)
            foreach (var nt in NounsUnder(cm, h))
            {
                Data(cm, nt)!.HeadingCount++; total++;
            }
        foreach (var nt in cm.Foundation.Memory.LoopOver<Noun>())
            if (Data(cm, nt)!.HeadingCount > 1)
            {
                cm.Foundation.Log("$z occurs under %d headings\n",
                    nt, Data(cm, nt)!.HeadingCount);
                disaster = true;
            }
        if (total != cm.Assertions.NounsPlacedUnderHeadings)
        {
            cm.Foundation.Log("%d nouns != %d placed under headings\n", total, cm.Assertions.NounsPlacedUnderHeadings);
            disaster = true;
        }
        if (disaster)
            StandardProblems.InternalErrorTuFn(cm.Problems, null, "heading contents list failed verification",
                "inform7/assertions-module/Chapter 4/Name Resolution.w", 77);
    }

    public static void Disturb(CompilerModule cm) => cm.Assertions.NounSearchListValidForThisHeading = null;

    public static void MakeTheTree(CompilerModule cm) =>
        Headings.AssembleTree(cm.Supervisor, Task.SyntaxTree(cm)!, Task.Project(cm)!.AsCopy);

    public static Heading? PseudoHeading(CompilerModule cm) =>
        Headings.RootOfTree((HeadingTree)Task.SyntaxTree(cm)!.Headings!);

    public static void ConstructNounSearchList(CompilerModule cm)
    {
        Heading? h;
        {
            // Work out the heading from which we wish to search
            if ((cm.Syntax.CurrentSentence is null) || (Wordings.Empty(Node.GetText(cm.Syntax.CurrentSentence))))
                InternalErrorException.Raise("cannot establish position P: there is no current sentence", "inform7/assertions-module/Chapter 4/Name Resolution.w", 203);
            var positionP = cm.Words.Wordings.Location(Node.GetText(cm.Syntax.CurrentSentence));
            h = Headings.OfLocation(cm.Supervisor, positionP);
        }

        if ((h is null) || (h == cm.Assertions.NounSearchListValidForThisHeading)) return; // rely on the list made last time

        cm.Foundation.LogIf(cm.Supervisor.HeadingsDA, "Rebuilding noun search list from: $H\n", h);

        {
            // Start the search list empty
            cm.Assertions.NtSearchStart = null;
            cm.Assertions.NtSearchFinish = null;
            var pseud = PseudoHeading(cm)!;
            pseud.ListOfContents = null; // should always be true, but just in case
        }

        BuildSearchListFrom(cm, h, null, Nouns.CommonNoun);
        BuildSearchListFrom(cm, h, null, Nouns.ProperNoun);

        {
            // Verify that the search list indeed contains every noun just once
            var c = SearchList(cm).Count();
            if (c != cm.Assertions.NounsPlacedUnderHeadings)
            {
                cm.Foundation.Log("Reordering failed from $H\n", h);
                cm.Foundation.Log("%d nouns under headings, %d in ordering\n", cm.Assertions.NounsPlacedUnderHeadings, c);
                LogAllHeadings(cm);
                cm.Foundation.Log("Making fresh tree:\n");
                MakeTheTree(cm);
                LogAllHeadings(cm);
                StandardProblems.InternalErrorTuFn(cm.Problems, null, "reordering of nouns failed",
                    "inform7/assertions-module/Chapter 4/Name Resolution.w", 231);
            }
        }

        cm.Assertions.NounSearchListValidForThisHeading = h;
    }

    public static void BuildSearchListFrom(CompilerModule cm, Heading? within, Heading? wayWeCame, int p)
    {
        if (within is null) return;

        foreach (var nt in NounsUnder(cm, within))
            if (Nouns.Subclass(nt) == p)
            {
                // Add noun to the end of the search list
                if (cm.Assertions.NtSearchFinish is null)
                {
                    cm.Assertions.NtSearchStart = nt;
                }
                else
                {
                    if (Data(cm, cm.Assertions.NtSearchFinish)!.NextToSearch is not null)
                        InternalErrorException.Raise("end of noun search list has frayed somehow", "inform7/assertions-module/Chapter 4/Name Resolution.w", 288);
                    Data(cm, cm.Assertions.NtSearchFinish)!.NextToSearch = nt;
                }
                Data(cm, nt)!.NextToSearch = null;
                cm.Assertions.NtSearchFinish = nt;
            }

        // recurse downwards through subordinate headings, other than the way we came up
        for (var subhead = within.ChildHeading; subhead is not null; subhead = subhead.NextHeading)
            if (subhead != wayWeCame)
                BuildSearchListFrom(cm, subhead, within, p);

        // recurse upwards to superior headings, unless we came here through a downward recursion
        if (within.ParentHeading != wayWeCame)
            BuildSearchListFrom(cm, within.ParentHeading, within, p);
    }

    public static void SetNounSearchScore(CompilerModule cm, Noun? nt, int v) => Data(cm, nt)!.SearchScore = v;

    public static Noun? HighestScoringNounSearched(CompilerModule cm)
    {
        Noun? bestNt = null;
        var bestScore = 0;
        foreach (var nt in SearchList(cm))
        {
            var x = Data(cm, nt)!.SearchScore;
            if (x > bestScore) { bestNt = nt; bestScore = x; }
        }
        return bestNt;
    }

    public static NounUsage? ChooseHighestScoringNoun(CompilerModule cm, ParseNode? p, int commonOnly)
    {
        ConstructNounSearchList(cm);
        foreach (var n in cm.Foundation.Memory.LoopOver<Noun>()) SetNounSearchScore(cm, n, 0);
        for (var p2 = p; p2 is not null; p2 = p2.NextAlternative)
        {
            var nu = Nouns.UsageFromExcerptMeaning(cm.Lexicon.Meaning.Get(p2)!);
            if (Nouns.IsEligibleMatch(nu.NounUsed, commonOnly != 0))
                SetNounSearchScore(cm, nu.NounUsed, Node.GetScore(p2));
        }
        var nt = HighestScoringNounSearched(cm);
        for (var p2 = p; p2 is not null; p2 = p2.NextAlternative)
        {
            var nu = Nouns.UsageFromExcerptMeaning(cm.Lexicon.Meaning.Get(p2)!);
            if (nu.NounUsed == nt) return nu;
        }
        return null; // should never in fact happen
    }

    public static void LogHeadings(CompilerModule cm, Heading? h)
    {
        if (h is null) { cm.Foundation.Log("<null heading>\n"); return; }
        var pseud = PseudoHeading(cm);
        if (h == pseud) { cm.Foundation.Log("<pseudo_heading>\n"); return; }
        cm.Foundation.Log("H%d ", h.AllocationId);
        if (h.StartLocation.FileOfOrigin is not null)
            cm.Foundation.Log("<%f, line %d>",
                TextFromFiles.GetFilename(h.StartLocation.FileOfOrigin),
                h.StartLocation.LineNumber);
        else cm.Foundation.Log("<nowhere>");
        cm.Foundation.Log(" level:%d indentation:%d", h.Level, h.Indentation);
    }

    public static void LogAllHeadings(CompilerModule cm)
    {
        var T = Task.SyntaxTree(cm)!;
        foreach (var h in ((HeadingTree)T.Headings!).Subordinates) cm.Foundation.Log("$H\n", h);
        cm.Foundation.Log("\n");
        LogHeadingRecursively(cm, PseudoHeading(cm), 0);
    }

    public static void LogHeadingRecursively(CompilerModule cm, Heading? h, int depth)
    {
        if (h is null) return;
        for (var i = 0; i < depth; i++) cm.Foundation.Log("  ");
        cm.Foundation.Log("$H\n", h);
        if (depth - 1 != h.Indentation) cm.Foundation.Log("*** indentation should be %d ***\n", depth - 1);
        LogHeadingRecursively(cm, h.ChildHeading, depth + 1);
        LogHeadingRecursively(cm, h.NextHeading, depth);
    }
}
