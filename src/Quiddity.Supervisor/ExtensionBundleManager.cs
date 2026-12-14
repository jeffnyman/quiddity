// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Extension Bundle Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Copies of extension bundles already made, by path (upstream's <c>eb_copy_cache</c>).</summary>
    internal Dict? EbCopyCache;
}

/// <summary>
/// Claiming and creating copies of the extensionbundle genre: extensions stored as
/// directories, <c>Title-vN.i7xd</c> (upstream's <c>ExtensionBundleManager::</c>).
/// </summary>
public static class ExtensionBundleManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("extensionbundle"), Str.Literal("extension"), true);
        s.ExtensionBundleGenre = G;
        Genres.PlaceInClass(G, 1);
        G.WriteWork = WriteWork;
        G.ClaimAsCopy = ClaimAsCopy;
        G.SearchNestFor = SearchNestFor;
        G.CopyToNest = CopyToNest;
        G.ConstructGraph = ConstructGraph;
        G.BuildingSoon = BuildingSoon;
        G.Document = Document;
        G.ReadSourceTextFor = ReadSourceTextFor;
        G.Modernise = Modernise;
    }

    private static void WriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work) =>
        gen.Supervisor.Foundation.WriteTo(OUT, "%S", work.Title);

    /// <summary>Extensions live in their namesake subdirectory of a nest.</summary>
    public static Pathname PathWithinNest(InbuildNest? N)
    {
        if (N is null) InternalErrorException.Raise("no nest", "inbuild/supervisor-module/Chapter 4/Extension Bundle Manager.w", 32);
        return Pathnames.Down(N!.Location, Str.Literal("Extensions"));
    }

    public static InformExtension? FromCopy(InbuildCopy? C)
    {
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.ExtensionBundleGenre)
            return C.Metadata as InformExtension;
        return null;
    }

    public static InbuildCopy NewCopy(SupervisorModule s, TextStream? name, Pathname P, InbuildNest? N,
        SemanticVersionNumber apparentV, bool? forceRenaming)
    {
        var f = s.Foundation;
        s.EbCopyCache ??= Dictionaries.New(16, false);
        var key = Str.New();
        f.WriteTo(key, "%p", P);
        InbuildCopy? C = null;
        if (Dictionaries.Find(s.EbCopyCache, key) is not null)
            C = Dictionaries.ReadValue(s.EbCopyCache, key) as InbuildCopy;
        if (C is null)
        {
            var work = Works.NewRaw(s.ExtensionBundleGenre, Str.Duplicate(name),
                Str.Duplicate(Pathnames.DirectoryName(Pathnames.Up(P))));
            var edition = Editions.New(work, VersionNumbers.Null());
            C = Copies.NewInPath(s, edition, P, N);
            Extensions.Scan(C);

            if (forceRenaming == false && VersionNumbers.Ne(apparentV, C.Edition.Version))
                forceRenaming = true;

            if (forceRenaming == false && Str.Ne(name, C.Edition.Work.Title))
                forceRenaming = true;

            if (forceRenaming == true)
            {
                var newName = Str.New();
                var newVersion = Str.New();
                f.WriteTo(newVersion, "%v", C.Edition.Version);
                for (var i = 0; i < Str.Len(newVersion); i++)
                    if (Str.GetAt(newVersion, i) == '.')
                        Str.PutAt(newVersion, i, '_');
                f.WriteTo(newName, "%S-v%S.i7xd", C.Edition.Work.Title, newVersion);
                if (Extensions.RenameDirectory(s, P, newName))
                {
                    Str.Clear(key);
                    f.WriteTo(key, "%p", P);
                    apparentV = C.Edition.Version;
                    name = C.Edition.Work.Title;
                }
            }

            Dictionaries.Create(s.EbCopyCache, key);
            Dictionaries.WriteValue(s.EbCopyCache, key, C);
            if (VersionNumbers.IsNull(apparentV))
            {
                if (Nests.GetTag(N) != Nests.InternalNestTag)
                {
                    var errorText = Str.New();
                    f.WriteTo(errorText,
                        "an extension in directory format must have a directory name ending " +
                        "'-vN.i7xd', giving the version number: for example, " +
                        "'Advanced Algebra-v2_3_6.i7xd'");
                    Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.ExtBadDirnameCe, -1, errorText));
                }
            }
            else if (VersionNumbers.Ne(apparentV, C.Edition.Version))
            {
                var errorText = Str.New();
                f.WriteTo(errorText,
                    "the version number '%v' is not the one implied by the directory " +
                    "name '%S', which would be '%v'",
                    C.Edition.Version, Pathnames.DirectoryName(P), apparentV);
                Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.ExtBadDirnameCe, -1, errorText));
            }
        }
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

    /// <summary>
    /// Splits a directory name such as <c>Advanced Algebra-v2_3_6.i7xd</c> into a title,
    /// a filename extension and a version number.
    /// </summary>
    public static void DismantleName(TextStream? name, TextStream toTitle, TextStream toExt,
        ref SemanticVersionNumber toV)
    {
        var ext = Str.New();
        var title = Str.New();
        int pos = Str.Len(name) - 1, dotpos = -1;
        while (pos >= 0)
        {
            var c = Str.GetAt(name, pos);
            if (Platform.IsFolderSeparator(c)) break;
            if (c == '.') dotpos = pos;
            pos--;
        }
        if (dotpos >= 0)
        {
            Str.Substr(ext, Str.At(name, dotpos + 1), Str.End(name));
            Str.Substr(title, Str.Start(name), Str.At(name, dotpos));
        }
        else
        {
            Str.Copy(title, name);
        }
        var V = VersionNumbers.Null();
        var mr = new MatchResults();
        if (Regexp.Match(mr, title, "(%c+)-v([0-9_]+)"))
        {
            Str.Clear(title);
            Str.Copy(title, mr.Exp[0]);
            var digits = mr.Exp[1];
            for (var i = 0; i < Str.Len(digits); i++)
                if (Str.GetAt(digits, i) == '_')
                    Str.PutAt(digits, i, '.');
            V = VersionNumbers.FromText(digits);
        }
        Str.Copy(toTitle, title);
        Str.Copy(toExt, ext);
        toV = V;
    }

    public static InbuildCopy? ClaimFolderAsCopy(SupervisorModule s, Pathname? P, InbuildNest? N)
    {
        var f = s.Foundation;
        InbuildCopy? C = null;
        if (Directories.Exists(s.Foundation, P))
        {
            var canary = Filenames.In(P, Str.Literal("extension_metadata.json"));
            var ext = Str.New();
            var title = Str.New();
            var V = VersionNumbers.Null();
            DismantleName(Pathnames.DirectoryName(P), title, ext, ref V);
            if (Str.EqInsensitive(ext, Str.Literal("i7xd")) || TextFiles.Exists(s.Foundation, canary))
            {
                if (Extensions.AlternativeSourceFile(s.Foundation, P) is null)
                {
                    var errorText = Str.New();
                    f.WriteTo(errorText,
                        "the extension directory '%S' does not contain any source text " +
                        "(which should be in a '.i7x' file inside a 'Source' subdirectory)",
                        Pathnames.DirectoryName(P));
                    Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.ExtBadDirnameCe, -1, errorText));
                }
                else
                {
                    bool? forceRenaming = null;
                    var saveRepairMode = s.RepairMode;
                    if (Nests.GetTag(N) == Nests.MaterialsNestTag) s.RepairMode = true;
                    if (s.RepairMode) forceRenaming = false;
                    if (!Str.EqInsensitive(ext, Str.Literal("i7xd")))
                    {
                        if (Nests.GetTag(N) == Nests.MaterialsNestTag)
                        {
                            forceRenaming = true;
                        }
                        else
                        {
                            var errorText = Str.New();
                            f.WriteTo(errorText,
                                "the extension directory '%S' needs to have the extension '.i7xd' added to its name",
                                Pathnames.DirectoryName(P));
                            Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.ExtBadDirnameCe, -1, errorText));
                        }
                    }
                    C = NewCopy(s, title, P!, N, V, forceRenaming);
                    PoliceExtraneousContents(s, C, P!);
                    s.RepairMode = saveRepairMode;
                }
            }
        }
        return C;
    }

    private static void Raneous(SupervisorModule s, InbuildCopy C, string format, params ReadOnlySpan<object?> args)
    {
        var errorText = Str.New();
        s.Foundation.WriteTo(errorText, format, args);
        Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.ExtRaneousCe, -1, errorText));
    }

    private static void PoliceExtraneousContents(SupervisorModule s, InbuildCopy C, Pathname P)
    {
        foreach (var entry in Directories.Listing(s.Foundation, P))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var subdir = Str.New();
                Str.Copy(subdir, entry);
                Str.DeleteLastCharacter(subdir);
                if (Str.EqWideString(subdir, "Source"))
                    PoliceSourceContents(s, C, P, subdir);
                else if (Str.EqWideString(subdir, "Materials"))
                    PoliceMaterialsContents(s, C, P, subdir);
                else if (Str.EqWideString(subdir, "Documentation"))
                    PoliceDocumentationContents(s, C, P, subdir);
                else if (Str.EqWideString(subdir, "RTPs"))
                {
                    // RTPs contents are not policed
                }
                else
                    Raneous(s, C,
                        "the extension directory '%S' contains a subdirectory called '%S', " +
                        "which I don't recognise",
                        Pathnames.DirectoryName(P), subdir);
            }
            else
            {
                if (Str.EqWideString(entry, "extension_metadata.json")) continue;
                Raneous(s, C,
                    "the extension directory '%S' contains a file called '%S', " +
                    "which I don't recognise",
                    Pathnames.DirectoryName(P), entry);
            }
        }
    }

    private static void PoliceSourceContents(SupervisorModule s, InbuildCopy C, Pathname P, TextStream subdir)
    {
        var canonical = Extensions.MainSourceFile(C);
        var Q = Pathnames.Down(P, subdir);
        foreach (var entry in Directories.Listing(s.Foundation, Q))
        {
            if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                if (Str.Eq(entry, Filenames.GetLeafname(canonical))) continue;
                if (Str.EndsWithWideString(entry, ".w")) continue;
                Raneous(s, C,
                    "the 'Source' subdirectory of the extension directory '%S' contains a " +
                    "file called '%S', but should only contain the source text file '%S'",
                    Pathnames.DirectoryName(P), entry, Filenames.GetLeafname(canonical));
            }
        }
    }

    private static void PoliceMaterialsContents(SupervisorModule s, InbuildCopy C, Pathname P, TextStream subdir)
    {
        var Q = Pathnames.Down(P, subdir);
        foreach (var entry in Directories.Listing(s.Foundation, Q))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var sub = Str.New();
                Str.Copy(sub, entry);
                Str.DeleteLastCharacter(sub);
                if (Str.EqWideString(sub, "Data") || Str.EqWideString(sub, "Figures") ||
                    Str.EqWideString(sub, "Inter") || Str.EqWideString(sub, "Sounds") ||
                    Str.EqWideString(sub, "Templates") || Str.EqWideString(sub, "Languages"))
                {
                }
                else
                {
                    Raneous(s, C,
                        "the 'Materials' subdirectory of the extension directory '%S' contains a " +
                        "further subdirectory called '%S', but this is not one of the possibilities " +
                        "allowed",
                        Pathnames.DirectoryName(P), sub);
                }
            }
            else
            {
                Raneous(s, C,
                    "the 'Materials' subdirectory of the extension directory '%S' contains a " +
                    "file called '%S', but should not contain any files, only further subdirectories",
                    Pathnames.DirectoryName(P), entry);
            }
        }
    }

    private static void PoliceDocumentationContents(SupervisorModule s, InbuildCopy C, Pathname P,
        TextStream subdir)
    {
        var docFound = false;
        var Q = Pathnames.Down(P, subdir);
        foreach (var entry in Directories.Listing(s.Foundation, Q))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var sub = Str.New();
                Str.Copy(sub, entry);
                Str.DeleteLastCharacter(sub);
                if (Str.EqWideString(sub, "Examples") || Str.EqWideString(sub, "Tests") ||
                    Str.EqWideString(sub, "Images"))
                {
                }
                else
                {
                    Raneous(s, C,
                        "the 'Documentation' subdirectory of the extension directory '%S' contains a " +
                        "further subdirectory called '%S', but this is not one of the possibilities " +
                        "allowed",
                        Pathnames.DirectoryName(P), sub);
                }
            }
            else
            {
                if (Str.EndsWithWideString(entry, ".md")) { docFound = true; continue; }
                if (Str.EqWideString(entry, "contents.txt")) { docFound = true; continue; }
                if (Str.EqWideString(entry, "sitemap.txt")) { docFound = true; continue; }
                Raneous(s, C,
                    "the 'Documentation' subdirectory of the extension directory '%S' contains a " +
                    "file called '%S', but I don't know what this would mean",
                    Pathnames.DirectoryName(P), entry);
            }
        }
        if (!docFound)
        {
            var errorText = Str.New();
            s.Foundation.WriteTo(errorText,
                "the 'Documentation' subdirectory of the extension directory '%S' is optional, " +
                "but if it does exist then it needs to contain a file called 'Documentation.md'",
                Pathnames.DirectoryName(P));
            Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, errorText));
        }
    }

    // ------------------------------------------------------------------------
    // Searching

    private static void SearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults)
    {
        var s = gen.Supervisor;
        if (req.Work.Genre is not null &&
            req.Work.Genre != s.ExtensionBundleGenre && req.Work.Genre != s.ExtensionGenre)
            return;
        var P = ExtensionManager.PathWithinNest(N);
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
                var Q = Pathnames.Down(P, entry);
                var C = ClaimFolderAsCopy(s, Q, N);
                if (C is not null && Requirements.Meets(C.Edition, req))
                    Nests.AddSearchResult(searchResults, N, C, req);
                else if (recurse && Str.NeWideString(entry, "Reserved") && Str.NeWideString(entry, "Source"))
                    SearchNestForR(s, Q, N, req, searchResults, true);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Copying

    public static Pathname PathnameInNest(SupervisorModule s, InbuildNest N, InbuildEdition E)
    {
        var EX = ExtensionManager.PathWithinNest(N);
        var leaf = Str.New();
        Editions.WriteCanonicalLeaf(s, leaf, E);
        return Pathnames.Down(Pathnames.Down(EX, E.Work.AuthorName), leaf);
    }

    private static int CopyToNest(InbuildGenre gen, InbuildCopy C, InbuildNest N, bool syncing,
        BuildMethodology meth)
    {
        var s = gen.Supervisor;
        var f = s.Foundation;
        var destEb = PathnameInNest(s, N, C.Edition);
        var destEbMetadata = Filenames.In(destEb, Str.Literal("extension_metadata.json"));
        if (TextFiles.Exists(s.Foundation, destEbMetadata))
        {
            if (!syncing) { Copies.OverwriteError(C, N); return 1; }
        }
        else
        {
            if (meth.Methodology == BuildMethodologies.DryRunMethodology)
            {
                var command = Str.New();
                f.WriteTo(command, "mkdir -p ");
                Shell.QuotePath(command, destEb, s.Quote);
                f.WriteTo(f.StdOut, "%S\n", command);
            }
            else
            {
                Pathnames.CreateInFileSystem(s.Foundation, N.Location);
                Pathnames.CreateInFileSystem(s.Foundation, PathWithinNest(N));
                Pathnames.CreateInFileSystem(s.Foundation, Pathnames.Up(destEb));
                Pathnames.CreateInFileSystem(s.Foundation, destEb);
            }
        }
        var rv = 0;
        if (meth.Methodology == BuildMethodologies.DryRunMethodology)
        {
            var command = Str.New();
            f.WriteTo(command, "rsync -a --delete ");
            Shell.QuotePath(command, C.LocationIfPath, s.Quote);
            Shell.QuotePath(command, destEb, s.Quote);
            f.WriteTo(f.StdOut, "%S\n", command);
        }
        else
        {
            rv = Pathnames.Rsync(s.Foundation, C.LocationIfPath, destEb);
        }
        return rv;
    }

    // ------------------------------------------------------------------------
    // Build graph, source text, documentation and modernisation

    private static void BuildingSoon(InbuildGenre gen, InbuildCopy C, ref BuildVertex V) => V = C.Vertex;

    private static void ConstructGraph(InbuildGenre G, InbuildCopy C) => Extensions.ConstructGraph(FromCopy(C));

    private static void ReadSourceTextFor(InbuildGenre G, InbuildCopy C) => Extensions.ReadSourceTextFor(FromCopy(C)!);

    private static void Document(InbuildGenre gen, InbuildCopy C, Pathname? dest, Filename? sitemap) =>
        Extensions.Document(Extensions.FromCopy(C)!, dest, sitemap);

    private static bool Modernise(InbuildGenre gen, InbuildCopy C, TextStream? OUT) =>
        Extensions.Modernise(Extensions.FromCopy(C)!, OUT);
}
