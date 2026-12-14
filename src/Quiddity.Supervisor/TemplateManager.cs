// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Template Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// Claiming and creating copies of the template genre: website and interpreter
/// templates for releasing a project, stored as directories in <c>N/Templates</c>
/// (upstream's <c>TemplateManager::</c>).
/// </summary>
public static class TemplateManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("template"), Str.Literal("template"), true);
        s.TemplateGenre = G;
        G.WriteWork = WriteWork;
        G.ClaimAsCopy = ClaimAsCopy;
        G.SearchNestFor = SearchNestFor;
        G.CopyToNest = CopyToNest;
    }

    private static void WriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work) =>
        gen.Supervisor.Foundation.WriteTo(OUT, "%S", work.Title);

    /// <summary>Templates live in the <c>Templates</c> subdirectory of a nest.</summary>
    public static Pathname PathWithinNest(InbuildNest? N)
    {
        if (N is null) InternalErrorException.Raise("no nest", "inbuild/supervisor-module/Chapter 4/Template Manager.w", 30);
        return Pathnames.Down(N!.Location, Str.Literal("Templates"));
    }

    public static InformTemplate? FromCopy(InbuildCopy? C)
    {
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.TemplateGenre)
            return C.Metadata as InformTemplate;
        return null;
    }

    public static InbuildCopy NewCopy(SupervisorModule s, TextStream? name, Pathname? P, InbuildNest? N)
    {
        var work = Works.New(s.TemplateGenre, Str.Duplicate(name), null);
        var edition = Editions.New(work, VersionNumbers.Null());
        var C = Copies.NewInPath(s, edition, P, N);
        Templates.Scan(C);
        return C;
    }

    // ------------------------------------------------------------------------
    // Claiming

    private static void ClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
        bool? directoryStatus)
    {
        if (directoryStatus == false) return;
        var P = Pathnames.FromText(arg);
        C = ClaimFolderAsCopy(gen.Supervisor, P, null);
    }

    /// <summary>A template contains a manifest file, an <c>index.html</c>, or both.</summary>
    public static InbuildCopy? ClaimFolderAsCopy(SupervisorModule s, Pathname? P, InbuildNest? N)
    {
        var canary1 = Filenames.In(P, Str.Literal("(manifest).txt"));
        var canary2 = Filenames.In(P, Str.Literal("index.html"));
        if (TextFiles.Exists(s.Foundation, canary1) || TextFiles.Exists(s.Foundation, canary2))
            return NewCopy(s, Pathnames.DirectoryName(P), P, N);
        return null;
    }

    // ------------------------------------------------------------------------
    // Searching

    private static void SearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults)
    {
        var s = gen.Supervisor;
        if (req.Work.Genre is not null && req.Work.Genre != s.TemplateGenre) return;
        var P = PathWithinNest(N);
        foreach (var entry in Directories.Listing(s.Foundation, P))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                Str.DeleteLastCharacter(entry);
                var Q = Pathnames.Down(P, entry);
                var C = ClaimFolderAsCopy(s, Q, N);
                if (C is not null && Requirements.Meets(C.Edition, req))
                    Nests.AddSearchResult(searchResults, N, C, req);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Copying

    public static Pathname PathnameInNest(SupervisorModule s, InbuildNest N, InbuildEdition E)
    {
        var leaf = Str.New();
        Editions.WriteCanonicalLeaf(s, leaf, E);
        return Pathnames.Down(PathWithinNest(N), leaf);
    }

    private static int CopyToNest(InbuildGenre gen, InbuildCopy C, InbuildNest N, bool syncing,
        BuildMethodology meth)
    {
        var s = gen.Supervisor;
        var f = s.Foundation;
        var P = PathnameInNest(s, N, C.Edition);
        var canary1 = Filenames.In(P, Str.Literal("(manifest).txt"));
        var canary2 = Filenames.In(P, Str.Literal("index.html"));
        if (TextFiles.Exists(s.Foundation, canary1) || TextFiles.Exists(s.Foundation, canary2))
        {
            if (!syncing) { Copies.OverwriteError(C, N); return 1; }
        }
        else
        {
            if (meth.Methodology == BuildMethodologies.DryRunMethodology)
            {
                var command = Str.New();
                f.WriteTo(command, "mkdir -p ");
                Shell.QuotePath(command, P, s.Quote);
                f.WriteTo(f.StdOut, "%S\n", command);
            }
            else
            {
                Pathnames.CreateInFileSystem(s.Foundation, N.Location);
                Pathnames.CreateInFileSystem(s.Foundation, PathWithinNest(N));
                Pathnames.CreateInFileSystem(s.Foundation, P);
            }
        }
        var rv = 0;
        if (meth.Methodology == BuildMethodologies.DryRunMethodology)
        {
            var command = Str.New();
            f.WriteTo(command, "rsync -a --delete ");
            Shell.QuotePath(command, C.LocationIfPath, s.Quote);
            Shell.QuotePath(command, P, s.Quote);
            f.WriteTo(f.StdOut, "%S\n", command);
        }
        else
        {
            rv = Pathnames.Rsync(s.Foundation, C.LocationIfPath, P);
        }
        return rv;
    }
}
