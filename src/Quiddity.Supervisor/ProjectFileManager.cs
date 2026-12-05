// Ported from Inform 7, inbuild/supervisor-module: Chapter 4/Project File Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// Claiming and creating copies of the projectfile genre: Inform source texts stored as
/// stand-alone plain text files (<c>.txt</c>, <c>.ni</c> or <c>.i7</c>), which cannot be
/// stored in nests (upstream's <c>ProjectFileManager::</c>).
/// </summary>
public static class ProjectFileManager
{
    public static void Start(SupervisorModule s)
    {
        var G = Genres.New(s, Str.Literal("projectfile"), Str.Literal("project"), false);
        s.ProjectFileGenre = G;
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
        if (C is not null && C.Edition.Work.Genre == C.Supervisor.ProjectFileGenre)
            return C.Metadata as InformProject;
        return null;
    }

    public static InbuildCopy NewCopy(SupervisorModule s, TextStream? name, Filename F)
    {
        var work = Works.New(s.ProjectFileGenre, Str.Duplicate(name), null);
        var edition = Editions.New(work, VersionNumbers.Null());
        var C = Copies.NewInFile(s, edition, F, null);
        Projects.Scan(C);
        return C;
    }

    // ------------------------------------------------------------------------
    // Claiming

    private static void ClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
        bool? directoryStatus)
    {
        if (directoryStatus == true) return;
        if (Str.EqInsensitive(ext, Str.Literal("txt")) || Str.EqInsensitive(ext, Str.Literal("ni")) ||
            Str.EqInsensitive(ext, Str.Literal("i7")))
        {
            var F = Filenames.FromText(arg);
            C = ClaimFileAsCopy(gen.Supervisor, F);
        }
    }

    public static InbuildCopy? ClaimFileAsCopy(SupervisorModule s, Filename? F)
    {
        if (F is null || !TextFiles.Exists(s.Foundation, F)) return null;
        var C = NewCopy(s, Filenames.GetLeafname(F), F);
        var proj = FromCopy(C)!;
        proj.StandAlone = true;
        return C;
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
