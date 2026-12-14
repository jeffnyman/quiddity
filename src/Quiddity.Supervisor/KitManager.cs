// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Kit Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Copies of kits already made, by path (upstream's <c>kit_copy_cache</c>).</summary>
    internal Dict? KitCopyCache;
}

/// <summary>
/// Claiming and creating copies of the kit genre: kits of precompiled Inter code,
/// stored as directories in <c>N/Inter</c> (upstream's <c>KitManager::</c>).
/// </summary>
public static class KitManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("kit"), Str.Literal("kit"), true);
        s.KitGenre = G;
        G.WriteWork = WriteWork;
        G.ClaimAsCopy = ClaimAsCopy;
        G.SearchNestFor = SearchNestFor;
        G.CopyToNest = CopyToNest;
        G.ConstructGraph = ConstructGraph;
        G.BuildingSoon = BuildingSoon;
    }

    private static void WriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work) =>
        gen.Supervisor.Foundation.WriteTo(OUT, "%S", work.Title);

    /// <summary>Kits live in the <c>Inter</c> subdirectory of a nest.</summary>
    public static Pathname PathWithinNest(InbuildNest? N)
    {
        if (N is null) InternalErrorException.Raise("no nest", "inbuild/supervisor-module/Chapter 4/Kit Manager.w", 35);
        return Pathnames.Down(N!.Location, Str.Literal("Inter"));
    }

    public static InformKit? FromCopy(InbuildCopy? C)
    {
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.KitGenre)
            return C.Metadata as InformKit;
        return null;
    }

    public static InbuildCopy NewCopy(SupervisorModule s, TextStream? name, Pathname? P, InbuildNest? N)
    {
        s.KitCopyCache ??= Dictionaries.New(16, false);
        var key = Str.New();
        s.Foundation.WriteTo(key, "%p", P);
        InbuildCopy? C = null;
        if (Dictionaries.Find(s.KitCopyCache, key) is not null)
            C = Dictionaries.ReadValue(s.KitCopyCache, key) as InbuildCopy;
        if (C is null)
        {
            var work = Works.NewRaw(s.KitGenre, Str.Duplicate(name), null);
            var edition = Editions.New(work, VersionNumbers.Null());
            C = Copies.NewInPath(s, edition, P, N);
            Kits.Scan(C);
            Dictionaries.Create(s.KitCopyCache, key);
            Dictionaries.WriteValue(s.KitCopyCache, key, C);
        }
        return C;
    }

    // ------------------------------------------------------------------------
    // Claiming

    private static void ClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
        bool? directoryStatus)
    {
        if (directoryStatus == false) return;
        if (NameLen(arg) > 0)
        {
            var P = Pathnames.FromText(arg);
            C = ClaimFolderAsCopy(gen.Supervisor, P, null);
        }
    }

    /// <summary>
    /// The length of the name part of a kit's directory name: given
    /// <c>Architecture32Kit-v10_1_0-beta+6V20</c>, 17, the length of
    /// <c>Architecture32Kit</c>; or -1 if it is not the name of a kit.
    /// </summary>
    public static int NameLen(TextStream? arg)
    {
        for (var i = 0; i < Str.Len(arg); i++)
            if (Str.GetAt(arg, i) == 'K' && Str.GetAt(arg, i + 1) == 'i' && Str.GetAt(arg, i + 2) == 't')
                if (Str.GetAt(arg, i + 3) == 0 ||
                    (Str.GetAt(arg, i + 3) == '-' && Str.GetAt(arg, i + 4) == 'v' &&
                     Characters.IsDigit(Str.GetAt(arg, i + 5))))
                    return i + 3;
        return -1;
    }

    public static InbuildCopy? ClaimFolderAsCopy(SupervisorModule s, Pathname? P, InbuildNest? N)
    {
        var canary = Filenames.In(P, Str.Literal("kit_metadata.json"));
        if (TextFiles.Exists(s.Foundation, canary))
        {
            var name = Str.Duplicate(Pathnames.DirectoryName(P));
            var L = NameLen(name);
            if (L > 0) Str.Truncate(name, L);
            return NewCopy(s, name, P, N);
        }
        return null;
    }

    // ------------------------------------------------------------------------
    // Searching

    private static void SearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults)
    {
        var s = gen.Supervisor;
        if (req.Work.Genre is not null && req.Work.Genre != s.KitGenre) return;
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
        var destKit = PathnameInNest(s, N, C.Edition);
        var destKitMetadata = Filenames.In(destKit, Str.Literal("kit_metadata.json"));
        if (TextFiles.Exists(s.Foundation, destKitMetadata))
        {
            if (!syncing) { Copies.OverwriteError(C, N); return 1; }
        }
        else
        {
            if (meth.Methodology == BuildMethodologies.DryRunMethodology)
            {
                var command = Str.New();
                f.WriteTo(command, "mkdir -p ");
                Shell.QuotePath(command, destKit, s.Quote);
                f.WriteTo(f.StdOut, "%S\n", command);
            }
            else
            {
                Pathnames.CreateInFileSystem(s.Foundation, N.Location);
                Pathnames.CreateInFileSystem(s.Foundation, PathWithinNest(N));
                Pathnames.CreateInFileSystem(s.Foundation, destKit);
            }
        }
        var rv = 0;
        if (meth.Methodology == BuildMethodologies.DryRunMethodology)
        {
            var command = Str.New();
            f.WriteTo(command, "rsync -a --delete ");
            Shell.QuotePath(command, C.LocationIfPath, s.Quote);
            Shell.QuotePath(command, destKit, s.Quote);
            f.WriteTo(f.StdOut, "%S\n", command);
        }
        else
        {
            rv = Pathnames.Rsync(s.Foundation, C.LocationIfPath, destKit);
        }
        return rv;
    }

    // ------------------------------------------------------------------------
    // Build graph

    private static void BuildingSoon(InbuildGenre gen, InbuildCopy C, ref BuildVertex V) => V = C.Vertex;

    private static void ConstructGraph(InbuildGenre G, InbuildCopy C) => Kits.ConstructGraph(G.Supervisor, FromCopy(C));
}
