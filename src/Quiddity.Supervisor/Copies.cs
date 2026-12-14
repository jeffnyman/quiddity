// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Copies.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// A copy (upstream's <c>inbuild_copy</c>): an edition of a work at a location in the
/// file system, either a file or a directory, with the data the supervisor generates
/// about it.
/// </summary>
public sealed class InbuildCopy : Allocated
{
    /// <summary>The supervisor module this copy belongs to.</summary>
    public SupervisorModule Supervisor { get; internal set; } = null!;

    /// <summary>What this is a copy of.</summary>
    public InbuildEdition Edition { get; set; } = null!;

    /// <summary>Exactly one of this and <see cref="LocationIfFile"/> is non-null.</summary>
    public Pathname? LocationIfPath { get; set; }

    public Filename? LocationIfFile { get; set; }

    /// <summary>The nest this came from: copies do not always come from nests.</summary>
    public InbuildNest? NestOfOrigin { get; set; }

    /// <summary>Data whose type depends on the work's genre (upstream's <c>general_pointer metadata</c>).</summary>
    public object? Metadata { get; set; }

    /// <summary>Metadata read in from a JSON file.</summary>
    public JsonValue? MetadataRecord { get; set; }

    /// <summary>The head vertex of the build graph for this copy.</summary>
    public BuildVertex Vertex { get; internal set; } = null!;

    public bool GraphConstructed { get; set; }

    /// <summary>Whether reading Inform source text from this has been attempted.</summary>
    public bool SourceTextRead { get; set; }

    /// <summary>The source text read, if so.</summary>
    public Wording SourceText { get; set; } = Wordings.EmptyWording;

    /// <summary>The requirement this was found by, if it was claimed in a search.</summary>
    public InbuildRequirement? FoundBy { get; set; }

    public List<CopyError> ErrorsReadingSourceText { get; } = [];

    public List<CopyError> Warnings { get; } = [];

    public int LastScanned { get; set; }

    /// <summary>The licence declaration which seems to apply, if any.</summary>
    public InbuildLicence Licence { get; internal set; } = null!;
}

/// <summary>Instances in the file system of editions of works (upstream's <c>Copies::</c>).</summary>
public static class Copies
{
    /// <summary>
    /// Creates a copy. Managers of genres should call <see cref="NewInFile"/> or
    /// <see cref="NewInPath"/> instead.
    /// </summary>
    public static InbuildCopy NewP(SupervisorModule s, InbuildEdition edition)
    {
        var copy = s.Foundation.Memory.Create<InbuildCopy>();
        copy.Supervisor = s;
        copy.Edition = edition;
        copy.Vertex = Graphs.CopyVertex(s, copy);
        copy.Licence = Licences.New(copy);
        return copy;
    }

    public static InbuildCopy NewInFile(SupervisorModule s, InbuildEdition edition, Filename? F, InbuildNest? N)
    {
        var copy = NewP(s, edition);
        copy.LocationIfFile = F;
        copy.NestOfOrigin = N;
        s.Explain(3, "(made %S copy C%d at file %f)\n",
            Genres.Name(copy.Edition.Work.Genre), copy.AllocationId, F);
        return copy;
    }

    public static InbuildCopy NewInPath(SupervisorModule s, InbuildEdition edition, Pathname? P, InbuildNest? N)
    {
        var copy = NewP(s, edition);
        copy.LocationIfPath = P;
        copy.NestOfOrigin = N;
        s.Explain(3, "(made %S copy C%d at directory %p)\n",
            Genres.Name(copy.Edition.Work.Genre), copy.AllocationId, P);
        return copy;
    }

    /// <summary>Attaches data specific to the copy's genre.</summary>
    public static void SetMetadata(InbuildCopy C, object? reference) => C.Metadata = reference;

    public static InbuildNest? Origin(InbuildCopy? C) => C?.NestOfOrigin;

    // ------------------------------------------------------------------------
    // List of errors

    public static void AttachError(SupervisorModule s, InbuildCopy? C, CopyError CE)
    {
        if (C is null)
        {
            CopyErrors.Write(s.Foundation, s.Foundation.StdErr, CE);
            InternalErrorException.Raise("no copy to attach this error to", "inbuild/supervisor-module/Chapter 2/Copies.w", 101);
        }
        CopyErrors.SupplyAttachedCopy(CE, C!);
        C!.ErrorsReadingSourceText.Add(CE);
    }

    public static void AttachWarning(SupervisorModule s, InbuildCopy? C, CopyError CE)
    {
        if (C is null)
        {
            CopyErrors.Write(s.Foundation, s.Foundation.StdErr, CE);
            InternalErrorException.Raise("no copy to attach this warning to", "inbuild/supervisor-module/Chapter 2/Copies.w", 110);
        }
        CopyErrors.SupplyAttachedCopy(CE, C!);
        C!.Warnings.Add(CE);
    }

    public static void ListAttachedErrors(TextStream? OUT, InbuildCopy? C)
    {
        if (C is null) return;
        var f = C.Supervisor.Foundation;
        var c = 1;
        foreach (var CE in C.ErrorsReadingSourceText)
        {
            f.WriteTo(OUT, "%d. ", c++);
            CopyErrors.Write(f, OUT, CE);
            f.WriteTo(OUT, "\n");
        }
    }

    public static void ListAttachedWarnings(TextStream? OUT, InbuildCopy? C)
    {
        if (C is null) return;
        var f = C.Supervisor.Foundation;
        var c = 1;
        foreach (var CE in C.Warnings)
        {
            f.WriteTo(OUT, "%d. ", c++);
            CopyErrors.Write(f, OUT, CE);
            f.WriteTo(OUT, "\n");
        }
    }

    public static void ListAttachedErrorsToHtml(TextStream? OUT, InbuildCopy? C)
    {
        if (C is null) return;
        var f = C.Supervisor.Foundation;
        f.Html.OpenTag(OUT, "ul");
        f.WriteTo(OUT, "\n");
        foreach (var CE in C.ErrorsReadingSourceText)
        {
            f.Html.OpenTag(OUT, "li");
            CopyErrors.Write(f, OUT, CE);
            f.Html.Close(OUT, "li");
            f.WriteTo(OUT, "\n");
        }
        f.Html.Close(OUT, "ul");
        f.WriteTo(OUT, "\n");
    }

    public static void ListAttachedErrorsToJson(JsonValue errors, InbuildCopy? C)
    {
        if (C is null) return;
        var f = C.Supervisor.Foundation;
        foreach (var CE in C.ErrorsReadingSourceText)
        {
            var err = Str.New();
            CopyErrors.Write(f, err, CE);
            var errJv = Json.NewString(err);
            Json.AddToArray(errors, errJv);
        }
    }

    // ------------------------------------------------------------------------
    // Writing

    public static void WriteCopy(TextStream? OUT, InbuildCopy C) => Editions.Write(C.Supervisor.Foundation, OUT, C.Edition);

    // ------------------------------------------------------------------------
    // Reading source text

    public static bool SourceTextHasBeenRead(InbuildCopy? C)
    {
        if (C is null) InternalErrorException.Raise("no copy", "inbuild/supervisor-module/Chapter 2/Copies.w", 169);
        return C!.SourceTextRead;
    }

    public static Wording GetSourceText(InbuildCopy C, TextStream? reason)
    {
        if (!C.SourceTextRead)
        {
            C.SourceTextRead = true;
            if (C.ErrorsReadingSourceText.Count > 0)
            {
                C.SourceText = Wordings.EmptyWording;
            }
            else
            {
                var feeds = C.Supervisor.Words.Feeds;
                var id = feeds.Begin();
                var G = C.Edition.Work.Genre;
                G?.ReadSourceTextFor?.Invoke(G, C);
                var W = feeds.End(id);
                if (Wordings.Nonempty(W)) C.SourceText = W;
            }
        }
        return C.SourceText;
    }

    // ------------------------------------------------------------------------
    // Going operational

    public static void ConstructGraph(InbuildCopy C)
    {
        if (!C.GraphConstructed)
        {
            C.GraphConstructed = true;
            var G = C.Edition.Work.Genre;
            G?.ConstructGraph?.Invoke(G, C);
        }
    }

    /// <summary>
    /// Fully graphs a copy such as a project, which is not graphed when merely scanned;
    /// any copies coming into existence as a result are graphed too.
    /// </summary>
    public static BuildVertex ConstructProjectGraph(InbuildCopy C)
    {
        var V = BuildingSoon(C);
        GraphEverything(C.Supervisor);
        return V;
    }

    /// <summary>Graphs every copy, including any which come into existence while doing so.</summary>
    public static void GraphEverything(SupervisorModule s)
    {
        foreach (var C in s.Foundation.Memory.LoopOver<InbuildCopy>()) ConstructGraph(C);
    }

    public static BuildVertex BuildingSoon(InbuildCopy C)
    {
        var V = C.Vertex;
        var G = C.Edition.Work.Genre;
        G?.BuildingSoon?.Invoke(G, C, ref V);
        return V;
    }

    // ------------------------------------------------------------------------
    // Sorting

    /// <summary>The comparison used for sorting search results, as upstream's <c>qsort</c> uses it.</summary>
    public static int Cmp(InbuildCopy? C1, InbuildCopy? C2)
    {
        if (C1 is null || C2 is null) InternalErrorException.Raise("sort on null search results", "inbuild/supervisor-module/Chapter 2/Copies.w", 231);
        if (C1 == C2) return 0;
        var r = Editions.Cmp(C1!.Edition, C2!.Edition);
        if (r == 0)
        {
            var f = C1.Supervisor.Foundation;
            var L1 = Str.New();
            var L2 = Str.New();
            f.WriteTo(L1, "%f ___ %p", C1.LocationIfFile, C1.LocationIfPath);
            f.WriteTo(L2, "%f ___ %p", C2.LocationIfFile, C2.LocationIfPath);
            r = Str.Cmp(L1, L2);
        }
        return r;
    }

    // ------------------------------------------------------------------------
    // Miscellaneous Inbuild commands

    /// <summary>The command-line instruction <c>-inspect</c>, writing as text or, if <paramref name="obj"/> is given, to JSON.</summary>
    public static void Inspect(TextStream? OUT, JsonValue? obj, InbuildCopy C)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        if (obj is not null)
        {
            var results = Json.LookUpObject(obj, Str.Literal("inspection"));
            if (results is null)
            {
                results = Json.NewArray();
                Json.AddToObject(obj, Str.Literal("inspection"), results);
            }
            var result = Json.NewObject();
            var resource = Json.NewObject();
            Json.AddToObject(resource, Str.Literal("type"),
                Json.NewString(Genres.MetadataTypeName(C.Edition.Work.Genre)));
            Json.AddToObject(resource, Str.Literal("title"), Json.NewString(C.Edition.Work.Title));
            if (Str.Len(C.Edition.Work.AuthorName) > 0)
                Json.AddToObject(resource, Str.Literal("author"), Json.NewString(C.Edition.Work.AuthorName));
            var V = C.Edition.Version;
            if (!VersionNumbers.IsNull(V))
            {
                var version = Str.New();
                f.WriteTo(version, "%v", V);
                Json.AddToObject(resource, Str.Literal("version"), Json.NewString(version));
            }
            Json.AddToObject(result, Str.Literal("resource"), resource);
            var N = C.ErrorsReadingSourceText.Count;
            if (N > 0)
            {
                var errors = Json.NewArray();
                ListAttachedErrorsToJson(errors, C);
                Json.AddToObject(result, Str.Literal("errors"), errors);
            }
            var location = Str.New();
            if (C.LocationIfPath is not null)
            {
                f.WriteTo(location, "%p", C.LocationIfPath);
                Json.AddToObject(result, Str.Literal("location-directory"), Json.NewString(location));
            }
            if (C.LocationIfFile is not null)
            {
                f.WriteTo(location, "%f", C.LocationIfFile);
                Json.AddToObject(result, Str.Literal("location-file"), Json.NewString(location));
            }
            Json.AddToArray(results, result);
        }
        else
        {
            f.WriteTo(OUT, "%S: ", Genres.Name(C.Edition.Work.Genre));
            Editions.Inspect(s, OUT, C.Edition);
            if (C.LocationIfPath is not null) f.WriteTo(OUT, " = directory %p", C.LocationIfPath);
            if (C.LocationIfFile is not null) f.WriteTo(OUT, " = file %f", C.LocationIfFile);
            var N = C.ErrorsReadingSourceText.Count;
            if (N > 0)
            {
                f.WriteTo(OUT, " - %d error", N);
                if (N > 1) f.WriteTo(OUT, "s");
            }
            f.WriteTo(OUT, "\n");
            if (N > 0)
            {
                Streams.Indent(OUT);
                ListAttachedErrors(OUT, C);
                Streams.Outdent(OUT);
            }
            N = C.Warnings.Count;
            if (N > 0)
            {
                f.WriteTo(OUT, " - %d warning", N);
                if (N > 1) f.WriteTo(OUT, "s");
            }
            f.WriteTo(OUT, "\n");
            if (N > 0)
            {
                // Upstream lists the errors here, not the warnings.
                Streams.Indent(OUT);
                ListAttachedErrors(OUT, C);
                Streams.Outdent(OUT);
            }
        }
    }

    /// <summary>The <c>-build</c> command, which is also how the core module builds an Inform project.</summary>
    public static void Build(TextStream? OUT, InbuildCopy C, BuildMethodology BM)
    {
        var V = ConstructProjectGraph(C);
        IncrementalBuild.Build(C.Supervisor, OUT, V, BM);
    }

    public static void Rebuild(TextStream? OUT, InbuildCopy C, BuildMethodology BM)
    {
        var V = ConstructProjectGraph(C);
        IncrementalBuild.Rebuild(C.Supervisor, OUT, V, BM);
    }

    public static void ShowGraph(TextStream? OUT, InbuildCopy C)
    {
        var V = ConstructProjectGraph(C);
        Graphs.Describe(C.Supervisor, OUT, V, true);
    }

    public static void ShowNeeds(TextStream? OUT, InbuildCopy C, bool usesOnly, bool paths)
    {
        ConstructProjectGraph(C);
        Graphs.ShowNeeds(C.Supervisor, OUT, C.Vertex, usesOnly, paths);
    }

    public static void ShowMissing(TextStream? OUT, InbuildCopy C, bool usesOnly)
    {
        ConstructProjectGraph(C);
        var N = Graphs.ShowMissing(C.Supervisor, OUT, C.Vertex, usesOnly);
        if (N == 0) C.Supervisor.Foundation.WriteTo(OUT, "Nothing is missing\n");
    }

    /// <summary>The commands <c>-archive</c> and <c>-archive-to N</c>.</summary>
    public static void Archive(TextStream? OUT, InbuildCopy C, InbuildNest? N, BuildMethodology BM)
    {
        ConstructProjectGraph(C);
        var NM = Graphs.ShowMissing(C.Supervisor, OUT, C.Vertex, false);
        if (NM > 0) C.Supervisor.Foundation.WriteTo(OUT, "Because there are missing resources, -archive is cancelled\n");
        else if (N is not null) Graphs.Archive(C.Supervisor, OUT, C.Vertex, N, BM);
    }

    /// <summary>The commands <c>-copy-to N</c> and <c>-sync-to N</c>.</summary>
    public static int CopyTo(InbuildCopy C, InbuildNest? destinationNest, bool syncing, BuildMethodology meth)
    {
        var rv = 0;
        if (destinationNest is not null)
        {
            var G = C.Edition.Work.Genre;
            if (G?.CopyToNest is not null) rv = G.CopyToNest(G, C, destinationNest, syncing, meth);
        }
        return rv;
    }

    public static void OverwriteError(InbuildCopy C, InbuildNest? N)
    {
        var f = C.Supervisor.Foundation;
        var ext = Str.New();
        f.WriteTo(ext, "%X", C.Edition.Work);
        f.Errors.WithText("already present (to overwrite, use -sync-to not -copy-to): '%S'", ext);
    }

    /// <summary>The command <c>-document</c>.</summary>
    public static void Document(InbuildCopy C, Pathname? dest, Filename? sitemap)
    {
        var G = C.Edition.Work.Genre;
        G?.Document?.Invoke(G, C, dest, sitemap);
    }

    /// <summary>The command <c>-modernise</c>.</summary>
    public static void Modernise(TextStream? OUT, InbuildCopy C)
    {
        var f = C.Supervisor.Foundation;
        var workDone = Str.New();
        f.WriteTo(workDone, "%X: ", C.Edition.Work);
        var rv = false;
        var G = C.Edition.Work.Genre;
        if (G?.Modernise is not null) rv = G.Modernise(G, C, workDone);
        if (!rv) f.WriteTo(OUT, "already up to date\n");
        f.WriteTo(OUT, "%S", workDone);
    }
}
