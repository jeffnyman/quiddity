// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Extension Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Copies of single-file extensions already made, by filename (upstream's <c>ext_copy_cache</c>).</summary>
    internal Dict? ExtCopyCache;
}

/// <summary>
/// Claiming and creating copies of the extension genre: extensions stored as single
/// <c>.i7x</c> files (upstream's <c>ExtensionManager::</c>). Their build graphs are made
/// only on demand, since that means reading their source text.
/// </summary>
public static class ExtensionManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("extension"), Str.Literal("extension"), true);
        s.ExtensionGenre = G;
        Genres.PlaceInClass(G, 1);
        G.WriteWork = WriteWork;
        G.ClaimAsCopy = ClaimAsCopy;
        G.SearchNestFor = SearchNestFor;
        G.CopyToNest = CopyToNest;
        G.ReadSourceTextFor = ReadSourceTextFor;
        G.BuildingSoon = BuildingSoon;
        G.Document = Document;
        G.Modernise = Modernise;
    }

    private static void WriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work) =>
        gen.Supervisor.Foundation.WriteTo(OUT, "%X", work);

    /// <summary>Extensions live in their namesake subdirectory of a nest.</summary>
    public static Pathname PathWithinNest(InbuildNest? N)
    {
        if (N is null) InternalErrorException.Raise("no nest", "inbuild/supervisor-module/Chapter 4/Extension Manager.w", 41);
        return Pathnames.Down(N!.Location, Str.Literal("Extensions"));
    }

    public static InformExtension? FromCopy(InbuildCopy? C)
    {
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.ExtensionGenre)
            return C.Metadata as InformExtension;
        return null;
    }

    public static InbuildCopy NewCopy(SupervisorModule s, Filename F, InbuildNest? N)
    {
        s.ExtCopyCache ??= Dictionaries.New(16, false);
        var key = Str.New();
        s.Foundation.WriteTo(key, "%f", F);
        InbuildCopy? C = null;
        if (Dictionaries.Find(s.ExtCopyCache, key) is not null)
            C = Dictionaries.ReadValue(s.ExtCopyCache, key) as InbuildCopy;
        if (C is null)
        {
            C = Copies.NewInFile(s,
                Editions.New(
                    Works.New(s.ExtensionGenre, Str.Literal("Untitled"), Str.Literal("Anonymous")),
                    VersionNumbers.Null()),
                F, N);
            Extensions.Scan(C);
            Dictionaries.Create(s.ExtCopyCache, key);
            Dictionaries.WriteValue(s.ExtCopyCache, key, C);
        }
        return C;
    }

    // ------------------------------------------------------------------------
    // Claiming

    private static void ClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
        bool? directoryStatus)
    {
        if (directoryStatus == true) return;
        if (Str.EqInsensitive(ext, Str.Literal("i7x")))
        {
            var F = Filenames.FromText(arg);
            C = ClaimFileAsCopy(gen.Supervisor, F, null);
        }
    }

    public static InbuildCopy? ClaimFileAsCopy(SupervisorModule s, Filename F, InbuildNest? N)
    {
        if (!TextFiles.Exists(s.Foundation, F)) return null;
        return NewCopy(s, F, N);
    }

    // ------------------------------------------------------------------------
    // Searching

    private static void SearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults)
    {
        var s = gen.Supervisor;
        if (req.Work.Genre is not null && !Genres.Equivalent(req.Work.Genre, s.ExtensionGenre)) return;
        var P = PathWithinNest(N);
        if (Str.Len(req.Work.AuthorName) > 0)
        {
            foreach (var entry in Directories.Listing(s.Foundation, P))
            {
                if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
                {
                    Str.DeleteLastCharacter(entry);
                    if (Str.NeWideString(entry, "Reserved") && Str.EqInsensitive(entry, req.Work.AuthorName))
                    {
                        var Q = Pathnames.Down(P, entry);
                        SearchNestForR(s, Q, N, req, searchResults, false);
                    }
                }
            }
        }
        else
        {
            SearchNestForR(s, P, N, req, searchResults, true);
        }
    }

    private static void SearchNestForR(SupervisorModule s, Pathname P, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults, bool recurse)
    {
        foreach (var entry in Directories.Listing(s.Foundation, P))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                Str.DeleteLastCharacter(entry);
                if (recurse && Str.NeWideString(entry, "Reserved") && Str.NeWideString(entry, "Source"))
                {
                    var Q = Pathnames.Down(P, entry);
                    SearchNestForR(s, Q, N, req, searchResults, true);
                }
            }
            else
            {
                var F = Filenames.In(P, entry);
                SearchNestForSingleFile(s, F, N, req, searchResults);
            }
        }
    }

    /// <summary>
    /// Considers a single file in a nest: only files with the extension <c>.i7x</c> and
    /// leafnames not beginning with a dot (as emacs's backups and symlinks do) are claimed.
    /// </summary>
    public static void SearchNestForSingleFile(SupervisorModule s, Filename F, InbuildNest N,
        InbuildRequirement req, List<InbuildSearchResult> searchResults)
    {
        var fext = Str.New();
        Filenames.WriteExtension(fext, F);
        if (Str.EqInsensitive(fext, Str.Literal(".i7x")) &&
            Str.GetFirstChar(Filenames.GetLeafname(F)) != '.')
        {
            var C = ClaimFileAsCopy(s, F, N);
            if (C is not null && Requirements.Meets(C.Edition, req))
                Nests.AddSearchResult(searchResults, N, C, req);
        }
    }

    // ------------------------------------------------------------------------
    // Copying

    public static Filename FilenameInNest(SupervisorModule s, InbuildNest N, InbuildEdition E)
    {
        var EX = PathWithinNest(N);
        var leaf = Str.New();
        Editions.WriteCanonicalLeaf(s, leaf, E);
        s.Foundation.WriteTo(leaf, ".i7x");
        return Filenames.In(Pathnames.Down(EX, E.Work.AuthorName), leaf);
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
                Pathnames.CreateInFileSystem(s.Foundation, Pathnames.Down(N.Location, Str.Literal("Extensions")));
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

    // ------------------------------------------------------------------------
    // Build graph

    private static void BuildingSoon(InbuildGenre gen, InbuildCopy C, ref BuildVertex V)
    {
        EnsureGraphed(C);
        V = C.Vertex;
    }

    /// <summary>Makes the graph of an extension, and of the extensions it uses, on demand.</summary>
    public static void EnsureGraphed(InbuildCopy C)
    {
        Extensions.ConstructGraph(FromCopy(C));
        var edges = C.Vertex.UseEdges;
        for (var i = 0; i < edges.Count; i++)
            if (FromCopy(edges[i].AsCopy) is not null)
                EnsureGraphed(edges[i].AsCopy!);
    }

    // ------------------------------------------------------------------------
    // Source text, documentation and modernisation

    private static void ReadSourceTextFor(InbuildGenre G, InbuildCopy C) => Extensions.ReadSourceTextFor(FromCopy(C)!);

    private static void Document(InbuildGenre gen, InbuildCopy C, Pathname? dest, Filename? sitemap) =>
        Extensions.Document(Extensions.FromCopy(C)!, dest, sitemap);

    private static bool Modernise(InbuildGenre gen, InbuildCopy C, TextStream? OUT) =>
        Extensions.Modernise(Extensions.FromCopy(C)!, OUT);
}
