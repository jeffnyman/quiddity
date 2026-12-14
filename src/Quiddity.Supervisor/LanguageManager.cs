// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Language Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Copies of language bundles already made, by path (upstream's <c>language_copy_cache</c>).</summary>
    internal Dict? LanguageCopyCache;
}

/// <summary>
/// Claiming and creating copies of the language genre: bundles of natural language
/// metadata, stored as directories in <c>N/Languages</c> (upstream's <c>LanguageManager::</c>).
/// </summary>
public static class LanguageManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("language"), Str.Literal("language"), true);
        s.LanguageGenre = G;
        G.WriteWork = WriteWork;
        G.ClaimAsCopy = ClaimAsCopy;
        G.SearchNestFor = SearchNestFor;
        G.CopyToNest = CopyToNest;
        G.ConstructGraph = ConstructGraph;
    }

    private static void WriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work) =>
        gen.Supervisor.Foundation.WriteTo(OUT, "%S", work.Title);

    /// <summary>Languages live in the <c>Languages</c> subdirectory of a nest.</summary>
    public static Pathname PathWithinNest(InbuildNest? N)
    {
        if (N is null) InternalErrorException.Raise("no nest", "inbuild/supervisor-module/Chapter 4/Language Manager.w", 31);
        return Pathnames.Down(N!.Location, Str.Literal("Languages"));
    }

    public static InformLanguage? FromCopy(InbuildCopy? C)
    {
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.LanguageGenre)
            return C.Metadata as InformLanguage;
        return null;
    }

    public static InbuildCopy NewCopy(SupervisorModule s, TextStream? name, Pathname? P, InbuildNest? N)
    {
        s.LanguageCopyCache ??= Dictionaries.New(16, false);
        var key = Str.New();
        s.Foundation.WriteTo(key, "%p", P);
        InbuildCopy? C = null;
        if (Dictionaries.Find(s.LanguageCopyCache, key) is not null)
            C = Dictionaries.ReadValue(s.LanguageCopyCache, key) as InbuildCopy;
        if (C is null)
        {
            var work = Works.New(s.LanguageGenre, Str.Duplicate(name), null);
            var edition = Editions.New(work, VersionNumbers.Null());
            C = Copies.NewInPath(s, edition, P, N);
            Languages.Scan(C);
            Dictionaries.Create(s.LanguageCopyCache, key);
            Dictionaries.WriteValue(s.LanguageCopyCache, key, C);
        }
        return C;
    }

    // ------------------------------------------------------------------------
    // Claiming

    /// <summary>
    /// A language needs to be a directory with a printable ASCII name (in English, without
    /// accents) containing a metadata file.
    /// </summary>
    private static void ClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
        bool? directoryStatus)
    {
        if (directoryStatus == false) return;
        var P = Pathnames.FromText(arg);
        var name = Pathnames.DirectoryName(P);
        var acceptable = true;
        for (var i = 0; i < Str.Len(name); i++)
        {
            var c = Str.GetAt(name, i);
            if (c < 32 || c > 126) acceptable = false; // contains non-ASCII
            if (Platform.IsFolderSeparator(c)) { Str.PutAt(name, i, 0); break; }
        }
        if (Str.Len(name) == 0) acceptable = false; // i.e., an empty text
        if (acceptable) C = ClaimFolderAsCopy(gen.Supervisor, P, null);
    }

    public static InbuildCopy? ClaimFolderAsCopy(SupervisorModule s, Pathname? P, InbuildNest? N)
    {
        var canary = Filenames.In(P, Str.Literal("about.txt"));
        if (TextFiles.Exists(s.Foundation, canary))
            return NewCopy(s, Pathnames.DirectoryName(P), P, N);
        canary = Filenames.In(P, Str.Literal("language_metadata.json"));
        if (TextFiles.Exists(s.Foundation, canary))
            return NewCopy(s, Pathnames.DirectoryName(P), P, N);
        return null;
    }

    // ------------------------------------------------------------------------
    // Searching

    private static void SearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults)
    {
        var s = gen.Supervisor;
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
        var destLanguage = PathnameInNest(s, N, C.Edition);
        var destLanguageMetadata = Filenames.In(destLanguage, Str.Literal("about.txt"));
        if (TextFiles.Exists(s.Foundation, destLanguageMetadata))
        {
            if (!syncing) { Copies.OverwriteError(C, N); return 1; }
        }
        else
        {
            if (meth.Methodology == BuildMethodologies.DryRunMethodology)
            {
                var command = Str.New();
                f.WriteTo(command, "mkdir -p ");
                Shell.QuotePath(command, destLanguage, s.Quote);
                f.WriteTo(f.StdOut, "%S\n", command);
            }
            else
            {
                Pathnames.CreateInFileSystem(s.Foundation, N.Location);
                Pathnames.CreateInFileSystem(s.Foundation, PathWithinNest(N));
                Pathnames.CreateInFileSystem(s.Foundation, destLanguage);
            }
        }
        var rv = 0;
        if (meth.Methodology == BuildMethodologies.DryRunMethodology)
        {
            var command = Str.New();
            f.WriteTo(command, "rsync -a --delete ");
            Shell.QuotePath(command, C.LocationIfPath, s.Quote);
            Shell.QuotePath(command, destLanguage, s.Quote);
            f.WriteTo(f.StdOut, "%S\n", command);
        }
        else
        {
            rv = Pathnames.Rsync(s.Foundation, C.LocationIfPath, destLanguage);
        }
        return rv;
    }

    private static void ConstructGraph(InbuildGenre G, InbuildCopy C) => Languages.ConstructGraph(FromCopy(C));
}
