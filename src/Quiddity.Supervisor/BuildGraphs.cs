// Ported from Inform 7, inbuild/supervisor-module: Chapter 3/Build Graphs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// A vertex of a build graph (upstream's <c>build_vertex</c>): a copy, a plain file, or
/// a requirement which no copy meets. Build edges lead to what must be up to date before
/// this can be built; use edges to what must be up to date before this can be used.
/// </summary>
public sealed class BuildVertex : Allocated
{
    /// <summary>One of the <c>*VertexType</c> values in <see cref="Graphs"/>.</summary>
    public int Type { get; set; }

    public List<BuildVertex> BuildEdges { get; } = [];

    public List<BuildVertex> UseEdges { get; } = [];

    /// <summary>For a copy vertex only.</summary>
    public InbuildCopy? AsCopy { get; set; }

    /// <summary>For a file vertex only.</summary>
    public Filename? AsFile { get; set; }

    /// <summary>For a requirement vertex only.</summary>
    public InbuildRequirement? AsRequirement { get; set; }

    /// <summary>For a file vertex of a file of Inform 7 source text.</summary>
    public TextStream? SourceSource { get; set; }

    /// <summary>For a file vertex of a file of Inform 7 source text.</summary>
    public SourceFile? AsSourceFile { get; set; }

    /// <summary>Used when recursively printing a graph.</summary>
    public int LastDescribedInGeneration { get; set; } = -1;

    /// <summary>Whether the most recent build of this succeeded...</summary>
    public bool BuildResult { get; set; }

    /// <summary>...in this build generation.</summary>
    public int LastBuiltInGeneration { get; set; } = -1;

    /// <summary>Don't look at timestamps hoping to skip building this.</summary>
    public bool AlwaysBuildThis { get; set; }

    /// <summary>If you build this, first always build its dependencies.</summary>
    public bool AlwaysBuildDependencies { get; set; }

    /// <summary>Trust that this is correct regardless of timestamps.</summary>
    public bool NeverBuildThis { get; set; }

    /// <summary>How to build what this vertex represents.</summary>
    public BuildScript Script { get; set; } = null!;
}

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>no_desc_generations</c>.</summary>
    internal int NoDescGenerations = 1;

    /// <summary>Upstream's <c>unique_graph_scan_count</c>.</summary>
    internal int UniqueGraphScanCount = 1;
}

/// <summary>Graphs of dependencies between copies and files (upstream's <c>Graphs::</c>).</summary>
public static class Graphs
{
    public const int CopyVertexType = 1;
    public const int FileVertexType = 2;
    public const int RequirementVertexType = 3;

    // ------------------------------------------------------------------------
    // Creation

    public static BuildVertex FileVertex(SupervisorModule s, Filename? F)
    {
        var V = s.Foundation.Memory.Create<BuildVertex>();
        V.Type = FileVertexType;
        V.AsFile = F;
        V.Script = BuildScripts.New();
        return V;
    }

    public static BuildVertex ReqVertex(SupervisorModule s, InbuildRequirement? R)
    {
        if (R is null) InternalErrorException.Raise("no requirement", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 81);
        var V = FileVertex(s, null);
        V.Type = RequirementVertexType;
        V.AsRequirement = R;
        return V;
    }

    /// <summary>The copy vertex of a copy, made when the copy is created; this should never otherwise be called.</summary>
    public static BuildVertex CopyVertex(SupervisorModule s, InbuildCopy? C)
    {
        if (C is null) InternalErrorException.Raise("no copy", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 93);
        if (C!.Vertex is not null) InternalErrorException.Raise("already set", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 94);
        var V = FileVertex(s, null);
        V.Type = CopyVertexType;
        V.AsCopy = C;
        C.Vertex = V;
        return V;
    }

    /// <summary>Adds a build edge, unless there already is one: B must be up to date before A can be built.</summary>
    public static void NeedThisToBuild(BuildVertex? from, BuildVertex? to)
    {
        if (from is null) InternalErrorException.Raise("no from", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 106);
        if (to is null) InternalErrorException.Raise("no to", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 107);
        if (from == to) InternalErrorException.Raise("graph node depends on itself", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 108);
        foreach (var V in from!.BuildEdges)
            if (V == to) return;
        from.BuildEdges.Add(to!);
    }

    /// <summary>Adds a use edge, unless there already is one: B must be up to date before A can be used.</summary>
    public static void NeedThisToUse(BuildVertex? from, BuildVertex? to)
    {
        if (from is null) InternalErrorException.Raise("no from", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 116);
        if (to is null) InternalErrorException.Raise("no to", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 117);
        if (from == to) InternalErrorException.Raise("graph node depends on itself", "inbuild/supervisor-module/Chapter 3/Build Graphs.w", 118);
        foreach (var V in from!.UseEdges)
            if (V == to) return;
        from.UseEdges.Add(to!);
    }

    public static bool CanBeBuilt(BuildVertex V) => BuildScripts.ScriptLength(V.Script) > 0;

    // ------------------------------------------------------------------------
    // Writing

    /// <summary>An indented printout of the graph as seen from a vertex, for <c>-graph</c>.</summary>
    public static void Describe(SupervisorModule s, TextStream? OUT, BuildVertex V, bool recurse) =>
        DescribeR(s, OUT, 0, V, recurse, null, null, s.NoDescGenerations++);

    public static void DescribeR(SupervisorModule s, TextStream? OUT, int depth, BuildVertex V, bool recurse,
        Pathname? stem, bool? followingBuildEdge, int descriptionRound)
    {
        var f = s.Foundation;
        for (var i = 0; i < depth; i++) f.WriteTo(OUT, "  ");
        if (followingBuildEdge == true) f.WriteTo(OUT, "--build-> ");
        if (followingBuildEdge == false) f.WriteTo(OUT, "--use---> ");
        DescribeVertex(f, OUT, V);
        f.WriteTo(OUT, " ");
        var T = Str.New();
        switch (V.Type)
        {
            case CopyVertexType: Copies.WriteCopy(T, V.AsCopy!); break;
            case RequirementVertexType: Requirements.Write(f, T, V.AsRequirement); break;
            // Upstream writes the filename directly to OUT here, not to T.
            case FileVertexType: f.WriteTo(OUT, "%f", V.AsFile); break;
        }
        var S = Str.New();
        f.WriteTo(S, "%p", stem);
        if (Str.PrefixEq(T, S, Str.Len(S)))
        {
            f.WriteTo(OUT, "... ");
            Str.Substr(OUT, Str.At(T, Str.Len(S)), Str.End(T));
        }
        else
        {
            f.WriteTo(OUT, "%S", T);
        }
        if (V.LastDescribedInGeneration == descriptionRound)
        {
            f.WriteTo(OUT, " q.v.\n");
            return;
        }
        V.LastDescribedInGeneration = descriptionRound;
        f.WriteTo(OUT, "\n");

        // Add locations in verbose mode
        if (V.Type == CopyVertexType && s.SupervisorVerbosity > 0)
        {
            for (var i = 0; i < depth; i++) f.WriteTo(OUT, "  ");
            f.WriteTo(OUT, "        > at ");
            var C = V.AsCopy;
            if (C?.LocationIfFile is not null) f.WriteTo(OUT, "%f", C.LocationIfFile);
            if (C?.LocationIfPath is not null) f.WriteTo(OUT, "%p", C.LocationIfPath);
            f.WriteTo(OUT, "\n");
        }

        if (recurse)
        {
            if (V.AsCopy is not null) stem = V.AsCopy.LocationIfPath;
            if (V.AsFile is not null) stem = Filenames.Up(V.AsFile);
            foreach (var W in V.BuildEdges)
                DescribeR(s, OUT, depth + 1, W, true, stem, true, descriptionRound);
            foreach (var W in V.UseEdges)
                DescribeR(s, OUT, depth + 1, W, true, stem, false, descriptionRound);
        }
    }

    public static void DescribeVertex(FoundationModule f, TextStream? OUT, BuildVertex? V)
    {
        if (V is null)
        {
            f.WriteTo(OUT, "<none>");
            return;
        }
        switch (V.Type)
        {
            case CopyVertexType: f.WriteTo(OUT, "[c%d]", V.AllocationId); break;
            case RequirementVertexType: f.WriteTo(OUT, "[r%d]", V.AllocationId); break;
            case FileVertexType: f.WriteTo(OUT, "[f%d]", V.AllocationId); break;
        }
    }

    // ------------------------------------------------------------------------
    // -build-needs and -use-needs

    public static int GetUniqueGraphScanCount(SupervisorModule s) => s.UniqueGraphScanCount++;

    public static void ShowNeeds(SupervisorModule s, TextStream? OUT, BuildVertex V, bool usesOnly, bool paths) =>
        ShowNeedsR(s, OUT, V, 0, 0, usesOnly, paths, GetUniqueGraphScanCount(s));

    public static void ShowNeedsR(SupervisorModule s, TextStream? OUT, BuildVertex V, int depth, int trueDepth,
        bool usesOnly, bool paths, int scanCount)
    {
        var f = s.Foundation;
        if (V.Type == CopyVertexType)
        {
            var C = V.AsCopy!;
            if (C.LastScanned != scanCount)
            {
                C.LastScanned = scanCount;
                for (var i = 0; i < depth; i++) f.WriteTo(OUT, "  ");
                f.WriteTo(OUT, "%S: ", C.Edition.Work.Genre!.GenreName);
                Copies.WriteCopy(OUT, C);
                f.WriteTo(OUT, "\n");
                if (paths)
                {
                    // Add needs-locations
                    for (var i = 0; i < depth; i++) f.WriteTo(OUT, "  ");
                    var L = Str.Len(C.Edition.Work.Genre.GenreName) + 2;
                    for (var i = 0; i < L; i++) f.WriteTo(OUT, " ");
                    if (C.LocationIfFile is not null) f.WriteTo(OUT, "at %f", C.LocationIfFile);
                    else if (C.LocationIfPath is not null) f.WriteTo(OUT, "at %p", C.LocationIfPath);
                    else f.WriteTo(OUT, "?unlocated");
                    f.WriteTo(OUT, "\n");
                }
            }
            depth++;
        }
        if (V.Type == RequirementVertexType)
        {
            if (!paths) for (var i = 0; i < depth; i++) f.WriteTo(OUT, "  ");
            WriteMissing(s, OUT, V);
            depth++;
        }
        if (!usesOnly)
            foreach (var W in V.BuildEdges)
                ShowNeedsR(s, OUT, W, depth, trueDepth + 1, usesOnly, paths, scanCount);
        if (V.Type == CopyVertexType && (trueDepth > 0 || usesOnly))
            foreach (var W in V.UseEdges)
                ShowNeedsR(s, OUT, W, depth, trueDepth + 1, usesOnly, paths, scanCount);
    }

    private static void WriteMissing(SupervisorModule s, TextStream? OUT, BuildVertex V)
    {
        var f = s.Foundation;
        f.WriteTo(OUT, "missing %S: ", V.AsRequirement!.Work.Genre!.GenreName);
        Works.Write(OUT, V.AsRequirement.Work);
        if (!VersionNumberRanges.IsAnyRange(V.AsRequirement.VersionRange))
        {
            f.WriteTo(OUT, ", need version in range ");
            VersionNumberRanges.WriteRange(OUT, V.AsRequirement.VersionRange);
        }
        else
        {
            f.WriteTo(OUT, ", any version will do");
        }
        f.WriteTo(OUT, "\n");
    }

    // ------------------------------------------------------------------------
    // -build-missing and -use-missing

    public static int ShowMissing(SupervisorModule s, TextStream? OUT, BuildVertex V, bool usesOnly) =>
        ShowMissingR(s, OUT, V, 0, usesOnly);

    public static int ShowMissingR(SupervisorModule s, TextStream? OUT, BuildVertex V, int trueDepth, bool usesOnly)
    {
        var N = 0;
        if (V.Type == RequirementVertexType)
        {
            WriteMissing(s, OUT, V);
            N = 1;
        }
        if (!usesOnly)
            foreach (var W in V.BuildEdges)
                N += ShowMissingR(s, OUT, W, trueDepth + 1, usesOnly);
        if (V.Type == CopyVertexType && (trueDepth > 0 || usesOnly))
            foreach (var W in V.UseEdges)
                N += ShowMissingR(s, OUT, W, trueDepth + 1, usesOnly);
        return N;
    }

    // ------------------------------------------------------------------------
    // Archiving

    /// <summary>
    /// The commands <c>-archive</c> and <c>-archive-to N</c>. The English language
    /// definition, which can only be read from the internal nest, is not archived.
    /// </summary>
    public static void Archive(SupervisorModule s, TextStream? OUT, BuildVertex V, InbuildNest N,
        BuildMethodology BM) => ArchiveR(s, OUT, V, 0, N, BM);

    public static void ArchiveR(SupervisorModule s, TextStream? OUT, BuildVertex V, int trueDepth, InbuildNest N,
        BuildMethodology BM)
    {
        if (V.Type == CopyVertexType)
        {
            var C = V.AsCopy!;
            if (Genres.StoredInNests(C.Edition.Work.Genre) &&
                (Str.Ne(C.Edition.Work.Title, Str.Literal("English")) || Str.Len(C.Edition.Work.AuthorName) > 0))
                ArchiveASingleCopy(s, OUT, C, N, BM);
        }
        foreach (var W in V.BuildEdges)
            ArchiveR(s, OUT, W, trueDepth + 1, N, BM);
        if (V.Type == CopyVertexType && trueDepth > 0)
            foreach (var W in V.UseEdges)
                ArchiveR(s, OUT, W, trueDepth + 1, N, BM);
    }

    /// <summary>Archives a copy to <paramref name="N"/>, unless it is already there.</summary>
    private static void ArchiveASingleCopy(SupervisorModule s, TextStream? OUT, InbuildCopy C, InbuildNest N,
        BuildMethodology BM)
    {
        var f = s.Foundation;
        f.WriteTo(OUT, "%S: ", C.Edition.Work.Genre!.GenreName);
        Copies.WriteCopy(OUT, C);

        var P = C.LocationIfPath;
        if (C.LocationIfFile is not null) P = Filenames.Up(C.LocationIfFile);
        var nl = Str.New();
        var cl = Str.New();
        f.WriteTo(nl, "%p/", N.Location);
        f.WriteTo(cl, "%p/", P);
        if (Str.PrefixEq(cl, nl, Str.Len(nl)))
        {
            f.WriteTo(OUT, " -- already there\n");
        }
        else
        {
            f.WriteTo(OUT, " -- archiving\n");
            Copies.CopyTo(C, N, true, BM);
        }
    }
}
