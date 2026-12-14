// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Pipeline Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// Claiming and creating copies of the pipeline genre: pipelines of code-generation
/// stages, stored as single <c>.interpipeline</c> files in <c>N/Pipelines</c>
/// (upstream's <c>PipelineManager::</c>).
/// </summary>
public static class PipelineManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("pipeline"), Str.Literal("pipeline"), true);
        s.PipelineGenre = G;
        G.WriteWork = WriteWork;
        G.ClaimAsCopy = ClaimAsCopy;
        G.SearchNestFor = SearchNestFor;
        G.CopyToNest = CopyToNest;
    }

    private static void WriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work) =>
        gen.Supervisor.Foundation.WriteTo(OUT, "%S", work.Title);

    /// <summary>Pipelines live in their namesake subdirectory of a nest.</summary>
    public static Pathname PathWithinNest(InbuildNest? N)
    {
        if (N is null) InternalErrorException.Raise("no nest", "inbuild/supervisor-module/Chapter 4/Pipeline Manager.w", 29);
        return Pathnames.Down(N!.Location, Str.Literal("Pipelines"));
    }

    public static InformPipeline? FromCopy(InbuildCopy? C)
    {
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.PipelineGenre)
            return C.Metadata as InformPipeline;
        return null;
    }

    /// <summary>Makes a copy; as upstream, it does not record the nest it was found in.</summary>
    public static InbuildCopy NewCopy(SupervisorModule s, InbuildEdition edition, Filename F, InbuildNest? N)
    {
        var C = Copies.NewInFile(s, edition, F, null);
        Pipelines.Scan(C);
        return C;
    }

    // ------------------------------------------------------------------------
    // Claiming

    private static void ClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
        bool? directoryStatus)
    {
        if (directoryStatus == true) return;
        if (Str.EqInsensitive(ext, Str.Literal("interpipeline")))
        {
            var F = Filenames.FromText(arg);
            C = ClaimFileAsCopy(gen.Supervisor, F, null, null);
        }
    }

    public static InbuildCopy? ClaimFileAsCopy(SupervisorModule s, Filename F, TextStream? errorText, InbuildNest? N)
    {
        if (!TextFiles.Exists(s.Foundation, F)) return null;
        var V = VersionNumbers.Null();
        var unext = Str.New();
        Filenames.WriteUnextendedLeafname(unext, F);
        return NewCopy(s, Editions.New(Works.NewRaw(s.PipelineGenre, unext, null), V), F, N);
    }

    // ------------------------------------------------------------------------
    // Searching

    private static void SearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults)
    {
        var s = gen.Supervisor;
        if (req.Work.Genre is not null && req.Work.Genre != s.PipelineGenre) return;
        var P = PathWithinNest(N);
        foreach (var entry in Directories.Listing(s.Foundation, P))
        {
            if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var F = Filenames.In(P, entry);
                var C = ClaimFileAsCopy(s, F, null, N);
                if (C is not null && Requirements.Meets(C.Edition, req))
                    Nests.AddSearchResult(searchResults, N, C, req);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Copying

    public static Filename FilenameInNest(SupervisorModule s, InbuildNest N, InbuildEdition E)
    {
        var leaf = Str.New();
        Editions.WriteCanonicalLeaf(s, leaf, E);
        s.Foundation.WriteTo(leaf, ".interpipeline");
        return Filenames.In(PathWithinNest(N), leaf);
    }

    private static int CopyToNest(InbuildGenre gen, InbuildCopy C, InbuildNest N, bool syncing,
        BuildMethodology meth)
    {
        var s = gen.Supervisor;
        var f = s.Foundation;
        var F = FilenameInNest(s, N, C.Edition);

        if (TextFiles.Exists(s.Foundation, F))
        {
            if (!syncing) { Copies.OverwriteError(C, N); return 1; }
        }
        else
        {
            if (meth.Methodology == BuildMethodologies.DryRunMethodology)
            {
                var command = Str.New();
                f.WriteTo(command, "mkdir -p ");
                Shell.QuotePath(command, Filenames.Up(F), s.Quote);
                f.WriteTo(f.StdOut, "%S\n", command);
            }
            else
            {
                Pathnames.CreateInFileSystem(s.Foundation, N.Location);
                Pathnames.CreateInFileSystem(s.Foundation, Filenames.Up(F));
            }
        }

        var rv = 0;
        if (meth.Methodology == BuildMethodologies.DryRunMethodology)
        {
            var command = Str.New();
            f.WriteTo(command, "cp -f ");
            Shell.QuoteFile(command, C.LocationIfFile, s.Quote);
            Shell.QuoteFile(command, F, s.Quote);
            f.WriteTo(f.StdOut, "%S\n", command);
        }
        else
        {
            Filenames.CopyFile(s.Foundation, C.LocationIfFile!, F);
        }
        return rv;
    }
}
