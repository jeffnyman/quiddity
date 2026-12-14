// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Nests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// A nest (upstream's <c>inbuild_nest</c>): a note in memory of a position in the file
/// system which holds Inform resources, and which may or may not exist.
/// </summary>
public sealed class InbuildNest
{
    public Pathname? Location { get; internal set; }

    /// <summary>Files cannot be written into this nest.</summary>
    public bool ReadOnly { get; internal set; }

    /// <summary>Whether internal, external, and such: one of the <c>*NestTag</c> values.</summary>
    public int TagValue { get; internal set; } = -1;

    /// <summary>Issue warnings if resources from here are actually used.</summary>
    public bool Deprecated { get; internal set; }
}

/// <summary>A hit when searching nests for copies (upstream's <c>inbuild_search_result</c>).</summary>
public sealed class InbuildSearchResult
{
    /// <summary>What was found.</summary>
    public InbuildCopy Copy { get; internal set; } = null!;

    /// <summary>From whence it came.</summary>
    public InbuildNest Nest { get; internal set; } = null!;
}

/// <summary>Repositories of Inform-related resources (upstream's <c>Nests::</c>).</summary>
public static class Nests
{
    // The tags, in order of preference: lower-numbered origins are better.
    public const int MaterialsNestTag = 1;
    public const int ExternalNestTag = 2;
    public const int GenericNestTag = 3;
    public const int InternalNestTag = 4;
    public const int ExtensionNestTag = 5;

    public static InbuildNest New(Pathname? P) => new() { Location = P };

    public static int GetTag(InbuildNest? N)
    {
        if (N is null) return -1;
        return N.TagValue;
    }

    public static void SetTag(InbuildNest? N, int t)
    {
        if (N is null) InternalErrorException.Raise("no nest", "inbuild/supervisor-module/Chapter 2/Nests.w", 47);
        N!.TagValue = t;
    }

    public static TextStream TagName(int t) => t switch
    {
        MaterialsNestTag => Str.Literal("materials"),
        ExternalNestTag => Str.Literal("external"),
        GenericNestTag => Str.Literal("generic"),
        InternalNestTag => Str.Literal("internal"),
        ExtensionNestTag => Str.Literal("extension"),
        _ => Str.Literal("<unknown nest tag>"),
    };

    /// <summary>Makes a nest read-only: nothing in it should be updated or added to.</summary>
    public static void Protect(InbuildNest N) => N.ReadOnly = true;

    public static bool IsProtected(InbuildNest? N) => N is not null && N.ReadOnly;

    /// <summary>Marks a nest whose resources can be used, but ideally shouldn't be.</summary>
    public static void Deprecate(InbuildNest N) => N.Deprecated = true;

    public static bool IsDeprecated(InbuildNest? N) => N is not null && N.Deprecated;

    public static Pathname? GetLocation(InbuildNest? N) => N?.Location;

    // ------------------------------------------------------------------------
    // Search list

    /// <summary>
    /// Adds a nest to a search list, unless it is already there. Upstream means to
    /// compare the textual forms of the locations, but writes each other nest's
    /// location onto the text of the new one's instead of into its own text, so the
    /// comparison never succeeds and every nest is added; the port does the same.
    /// </summary>
    public static void AddToSearchSequence(FoundationModule f, List<InbuildNest> searchList, InbuildNest N)
    {
        var NS = Str.New();
        f.WriteTo(NS, "%p", N.Location);
        var alreadyHere = false;
        foreach (var M in searchList)
        {
            var MS = Str.New();
            f.WriteTo(NS, "%p", M.Location);
            if (Str.Eq(NS, MS)) alreadyHere = true;
        }
        if (alreadyHere) return;
        searchList.Add(N);
    }

    // ------------------------------------------------------------------------
    // Search results

    public static void AddSearchResult(List<InbuildSearchResult> results, InbuildNest N, InbuildCopy C,
        InbuildRequirement? req)
    {
        var R = new InbuildSearchResult { Nest = N, Copy = C };
        C.FoundBy = req;
        if (req is null) InternalErrorException.Raise("bad search result", "inbuild/supervisor-module/Chapter 2/Nests.w", 138);
        results.Add(R);
    }

    /// <summary>For each nest in the list, asks each genre's manager to look for copies of that genre.</summary>
    public static void SearchFor(SupervisorModule s, InbuildRequirement req, List<InbuildNest> searchList,
        List<InbuildSearchResult> results)
    {
        var f = s.Foundation;
        var OUT = f.StdOut;
        if (s.SupervisorVerbosity >= 3)
        {
            f.WriteTo(OUT, "(search for ");
            Requirements.Write(f, OUT, req);
            f.WriteTo(OUT, " in ");
            var c = 0;
            foreach (var N in searchList)
            {
                if (c++ > 0) f.WriteTo(OUT, ", ");
                f.WriteTo(OUT, "%S nest at %p", TagName(N.TagValue), N.Location);
            }
            f.WriteTo(OUT, ")\n");
            Streams.Indent(OUT);
        }

        foreach (var N in searchList)
            foreach (var G in f.Memory.LoopOver<InbuildGenre>())
                G.SearchNestFor?.Invoke(G, N, req, results);

        if (s.SupervisorVerbosity >= 3)
        {
            Streams.Outdent(OUT);
            var c = 1;
            foreach (var R in results)
            {
                f.WriteTo(OUT, "  (Result %d. ", c++);
                Copies.WriteCopy(OUT, R.Copy);
                f.WriteTo(OUT, " from %S nest at %p)\n", TagName(R.Nest.TagValue), R.Nest.Location);
            }
            f.WriteTo(OUT, "(search complete with %d result(s))\n", c);
        }
    }

    /// <summary>The single best result of a search, or null if there is none.</summary>
    public static InbuildSearchResult? SearchForBest(SupervisorModule s, InbuildRequirement req,
        List<InbuildNest> searchList)
    {
        var L = new List<InbuildSearchResult>();
        SearchFor(s, req, searchList, L);
        InbuildSearchResult? best = null;
        int c = 1, bc = 0;
        foreach (var searchResult in L)
        {
            if (BetterResult(searchResult, best))
            {
                best = searchResult;
                bc = c;
            }
            c++;
        }
        s.Explain(3, "(best result is %d)\n", bc);
        return best;
    }

    /// <summary>
    /// Whether R1 is better than R2: a result from a nest with a more important tag
    /// beats one from a less important nest, and within nests of equal importance, a
    /// higher semantic version number beats a lower; otherwise the earlier hit stays.
    /// </summary>
    public static bool BetterResult(InbuildSearchResult? R1, InbuildSearchResult? R2)
    {
        // Something is better than nothing
        if (R1 is null) return false;
        if (R2 is null) return true;

        // Otherwise, a more important nest beats a less important nest
        var o1 = GetTag(R1.Nest);
        var o2 = GetTag(R2.Nest);
        if (o1 < o2) return true;
        if (o1 > o2) return false;

        // Otherwise, a higher semantic version number beats a lower
        if (VersionNumbers.Gt(R1.Copy.Edition.Version, R2.Copy.Edition.Version)) return true;

        // Otherwise, better the devil we know
        return false;
    }
}
