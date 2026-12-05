// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Project Bundle Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// Claiming and creating copies of the projectbundle genre: Inform projects as the GUI
/// apps create them, directories with names ending <c>.inform</c>, which cannot be
/// stored in nests (upstream's <c>ProjectBundleManager::</c>).
/// </summary>
public static class ProjectBundleManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("projectbundle"), Str.Literal("project"), false);
        s.ProjectBundleGenre = G;
        G.WriteWork = WriteWork;
        G.ClaimAsCopy = ClaimAsCopy;
        G.SearchNestFor = SearchNestFor;
        G.CopyToNest = CopyToNest;
        G.ReadSourceTextFor = ReadSourceTextFor;
        G.BuildingSoon = BuildingSoon;
    }

    private static void WriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work) =>
        gen.Supervisor.Foundation.WriteTo(OUT, "%S", work.Title);

    public static InformProject? FromCopy(InbuildCopy? C)
    {
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.ProjectBundleGenre)
            return C.Metadata as InformProject;
        return null;
    }

    public static InbuildCopy NewCopy(SupervisorModule s, TextStream? name, Pathname? P)
    {
        var work = Works.New(s.ProjectBundleGenre, Str.Duplicate(name), null);
        var edition = Editions.New(work, VersionNumbers.Null());
        var C = Copies.NewInPath(s, edition, P, null);
        Projects.Scan(C);
        return C;
    }

    // ------------------------------------------------------------------------
    // Claiming

    private static void ClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
        bool? directoryStatus)
    {
        if (directoryStatus == false) return;
        if (Str.EqInsensitive(ext, Str.Literal("inform")))
        {
            var P = Pathnames.FromText(arg);
            C = ClaimFolderAsCopy(gen.Supervisor, P);
        }
    }

    public static InbuildCopy? ClaimFolderAsCopy(SupervisorModule s, Pathname? P)
    {
        if (!Directories.Exists(s.Foundation, P)) return null;
        var C = NewCopy(s, Pathnames.DirectoryName(P), P);
        PoliceExtraneousContents(s, C, P!);
        return C;
    }

    private static void Extraneous(SupervisorModule s, InbuildCopy C, string format, params ReadOnlySpan<object?> args)
    {
        var errorText = Str.New();
        s.Foundation.WriteTo(errorText, format, args);
        Copies.AttachWarning(s, C, CopyErrors.NewT(CopyErrors.ProjectExtraneousCe, -1, errorText));
    }

    private static void PoliceExtraneousContents(SupervisorModule s, InbuildCopy C, Pathname P)
    {
        var f = s.Foundation;
        bool uuidFound = false, sourceFound = false;
        foreach (var entry in Directories.Listing(s.Foundation, P))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var subdir = Str.New();
                Str.Copy(subdir, entry);
                Str.DeleteLastCharacter(subdir);
                if (Str.EqInsensitive(subdir, Str.Literal("Source")))
                    PoliceSourceContents(s, C, P, subdir, ref sourceFound);
                else if (Str.EqInsensitive(subdir, Str.Literal("Build")))
                    PoliceBuildContents(s, C, P, subdir);
                else if (Str.EqInsensitive(subdir, Str.Literal("Index")))
                    PoliceIndexContents(s, C, P, subdir);
                else if (Str.EqInsensitive(subdir, Str.Literal("Details")))
                {
                    // allowed, because a bug in intest once created such subdirectories
                }
                else
                    Extraneous(s, C,
                        "the project directory '%S' contains a subdirectory called '%S', " +
                        "which I don't recognise",
                        Pathnames.DirectoryName(P), subdir);
            }
            else
            {
                if (Str.EqInsensitive(entry, Str.Literal("manifest.plist"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("Metadata.iFiction"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("Licenses.txt"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("Licenses.html"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("notes.rtf"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("Release.blurb"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("Settings.plist"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("Skein.skein"))) continue;
                if (Str.EqInsensitive(entry, Str.Literal("uuid.txt"))) { uuidFound = true; continue; }
                Extraneous(s, C,
                    "the project directory '%S' contains a file called '%S', " +
                    "which I don't recognise",
                    Pathnames.DirectoryName(P), entry);
            }
        }
        // Quiddity: when about to build, a project lacking only its IFID is given one
        if (!uuidFound && sourceFound && s.CreateMissingIfid && WriteNewIfid(s, P)) uuidFound = true;
        if (!uuidFound)
        {
            var errorText = Str.New();
            f.WriteTo(errorText, "the project directory '%S' does not contain a 'uuid.txt' file",
                Pathnames.DirectoryName(P));
            Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, errorText));
        }
        if (!sourceFound)
        {
            var errorText = Str.New();
            f.WriteTo(errorText,
                "the project directory '%S' does not contain a 'story.ni' source file in a " +
                "'Source' subdirectory",
                Pathnames.DirectoryName(P));
            Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, errorText));
        }
    }

    /// <summary>
    /// Quiddity's: a new IFID, as the Treaty of Babel recommends for a new work and as the
    /// Inform application makes one: a version 4 (random) UUID, written in capitals.
    /// </summary>
    public static string NewIfid() => Guid.NewGuid().ToString("D").ToUpperInvariant();

    /// <summary>
    /// Quiddity's: writes a new IFID to the project bundle at <paramref name="P"/>, as its
    /// <c>uuid.txt</c> file, and says so, returning whether this succeeded.
    /// </summary>
    public static bool WriteNewIfid(SupervisorModule s, Pathname P)
    {
        var f = s.Foundation;
        var F = Filenames.In(P, Str.Literal("uuid.txt"));
        var ifid = NewIfid();
        try
        {
            File.WriteAllText(s.Foundation.HostPath(F), ifid + "\n");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
        f.Print("Gave the project '%S' a new IFID, %s, in its 'uuid.txt' file\n", Pathnames.DirectoryName(P), ifid);
        return true;
    }

    private static void PoliceSourceContents(SupervisorModule s, InbuildCopy C, Pathname P, TextStream subdir,
        ref bool sourceFound)
    {
        var Q = Pathnames.Down(P, subdir);
        foreach (var entry in Directories.Listing(s.Foundation, Q))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var sub = Str.New();
                Str.Copy(sub, entry);
                Str.DeleteLastCharacter(sub);
                Extraneous(s, C,
                    "the 'Source' subdirectory of the project directory '%S' contains a " +
                    "further subdirectory called '%S', but should not have further subdirectories",
                    Pathnames.DirectoryName(P), sub);
            }
            else
            {
                if (Str.EqInsensitive(entry, Str.Literal("story.ni"))) { sourceFound = true; continue; }
                Extraneous(s, C,
                    "the 'Source' subdirectory of the project directory '%S' contains a " +
                    "file called '%S', but should only contain the source text file 'story.ni'",
                    Pathnames.DirectoryName(P), entry);
            }
        }
    }

    private static void PoliceBuildContents(SupervisorModule s, InbuildCopy C, Pathname P, TextStream subdir)
    {
        var Q = Pathnames.Down(P, subdir);
        foreach (var entry in Directories.Listing(s.Foundation, Q))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var sub = Str.New();
                Str.Copy(sub, entry);
                Str.DeleteLastCharacter(sub);
                if (Str.NeInsensitive(sub, Str.Literal("Build")))
                    Extraneous(s, C,
                        "the 'Build' subdirectory of the project directory '%S' contains a " +
                        "further subdirectory called '%S', but should not have further subdirectories",
                        Pathnames.DirectoryName(P), sub);
            }
        }
    }

    private static void PoliceIndexContents(SupervisorModule s, InbuildCopy C, Pathname P, TextStream subdir)
    {
        var Q = Pathnames.Down(P, subdir);
        foreach (var entry in Directories.Listing(s.Foundation, Q))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var sub = Str.New();
                Str.Copy(sub, entry);
                Str.DeleteLastCharacter(sub);
                if (Str.EqInsensitive(sub, Str.Literal("Details")))
                {
                    // as upstream, Q now moves down into the Details folder
                    Q = Pathnames.Down(Q, sub);
                    CheckForNonHtmlFiles(s, C, P, Q);
                }
                else
                {
                    Extraneous(s, C,
                        "the 'Index' subdirectory of the project directory '%S' contains a " +
                        "further subdirectory called '%S', but can only have one, 'Details'",
                        Pathnames.DirectoryName(P), sub);
                }
            }
        }
        CheckForNonHtmlFiles(s, C, P, Q);
    }

    private static void CheckForNonHtmlFiles(SupervisorModule s, InbuildCopy C, Pathname P, Pathname Q)
    {
        foreach (var entry in Directories.Listing(s.Foundation, Q))
        {
            if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var ext = Str.New();
                Filenames.WriteExtension(ext, Filenames.FromText(entry));
                if (!Str.EqInsensitive(ext, Str.Literal(".html")) && !Str.EqInsensitive(ext, Str.Literal(".xml")))
                    Extraneous(s, C,
                        "the 'Index' subdirectory of the project directory '%S' contains a " +
                        "file called '%S', but can only contain HTML and XML files",
                        Pathnames.DirectoryName(P), entry);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Searching and copying: projects are not nesting birds

    private static void SearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
        List<InbuildSearchResult> searchResults)
    {
    }

    private static int CopyToNest(InbuildGenre gen, InbuildCopy C, InbuildNest N, bool syncing,
        BuildMethodology meth)
    {
        gen.Supervisor.Foundation.Errors.WithText("projects (which is what '%S' is) cannot be copied to nests",
            C.Edition.Work.Title);
        return 1;
    }

    // ------------------------------------------------------------------------
    // Build graph and source text

    private static void BuildingSoon(InbuildGenre gen, InbuildCopy C, ref BuildVertex V)
    {
        var project = FromCopy(C)!;
        Projects.ConstructGraph(project);
        V = project.ChosenBuildTarget!;
    }

    private static void ReadSourceTextFor(InbuildGenre G, InbuildCopy C) => Projects.ReadSourceTextFor(FromCopy(C)!);
}
