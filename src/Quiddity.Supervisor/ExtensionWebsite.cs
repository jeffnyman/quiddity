// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/The Mini-Website.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>EXW_breadcrumb_titles</c>.</summary>
    internal readonly TextStream?[] ExwBreadcrumbTitles = new TextStream?[5];

    /// <summary>Upstream's <c>EXW_breakcrumb_URLs</c>.</summary>
    internal readonly TextStream?[] ExwBreadcrumbUrls = new TextStream?[5];

    /// <summary>Upstream's <c>no_EXW_breadcrumbs</c>.</summary>
    internal int NoExwBreadcrumbs;

    /// <summary>
    /// Hook for the core module (upstream's <c>IndexExtensions::document_in_detail</c>,
    /// called when <c>CORE_MODULE</c> is defined): writes details of what an extension
    /// defined in the last run. Upstream computes these but no longer shows them.
    /// </summary>
    public Action<TextStream, InformExtension>? DocumentExtensionInDetail { get; set; }

    /// <summary>
    /// Whether the index module is part of the tool (upstream's <c>#ifdef INDEX_MODULE</c>),
    /// which changes some details of the extensions index page.
    /// </summary>
    public bool IndexModulePresent { get; set; }
}

/// <summary>
/// Upstream's <c>ExtensionWebsite::</c>: the mini-website of extension documentation
/// presented in the Inform apps. Failing to write it is silent.
/// </summary>
public static class ExtensionWebsite
{
    /// <summary>
    /// Documents every extension the project uses and every one in the census of those
    /// visible to it, and writes the index page.
    /// </summary>
    public static void Update(InformProject proj)
    {
        var s = proj.AsCopy.Supervisor;
        var f = s.Foundation;
        f.LogIf(s.ExtensionsCensusDA, "Updating extensions documentation for project\n");
        f.Html.SetLinkAbbreviationPath(Projects.Path(proj));
        foreach (var E in proj.ExtensionsIncluded.ToArray())
            DocumentExtension(E, proj);
        var census = Projects.PerformCensus(proj);
        foreach (var res in census)
            DocumentExtension(Extensions.FromCopy(res.Copy), proj);
        ExtensionIndex.Write(proj);
    }

    public static Filename? IndexPageFilename(InformProject? proj)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 58);
        var P = PathToSite(proj!.AsCopy.Supervisor.Foundation, proj, false, false);
        if (P is null) return null;
        return Filenames.In(P, Str.Literal("Extensions.html"));
    }

    public static Filename? CutWayForIndexPage(InformProject? proj)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 65);
        var P = PathToSite(proj!.AsCopy.Supervisor.Foundation, proj, false, true);
        if (P is null) return null;
        return Filenames.In(P, Str.Literal("Extensions.html"));
    }

    /// <summary>
    /// The folder of the website, either as a full path, or relative to the materials
    /// folder; with <paramref name="useMachete"/>, the folders are created as needed.
    /// </summary>
    public static Pathname? PathToSite(FoundationModule f, InformProject? proj, bool relative, bool useMachete)
    {
        if (relative) useMachete = false;
        Pathname? P = null;
        if (!relative)
        {
            if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 79);
            P = Projects.MaterialsPath(proj);
            if (P is null) return null;
        }
        P = Pathnames.Down(P, Str.Literal("Extensions"));
        if (useMachete && !Pathnames.CreateInFileSystem(f, P)) return null;
        P = Pathnames.Down(P, Str.Literal("Reserved"));
        if (useMachete && !Pathnames.CreateInFileSystem(f, P)) return null;
        P = Pathnames.Down(P, Str.Literal("Documentation"));
        if (useMachete && !Pathnames.CreateInFileSystem(f, P)) return null;
        return P;
    }

    public static Filename? PageFilename(InformProject? proj, InbuildEdition edition, int egNumber)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 99);
        return PageFilenameInner(proj, edition, egNumber, false, false);
    }

    public static Filename? PageFilenameRelativeToMaterials(InbuildEdition edition, int egNumber) =>
        PageFilenameInner(null, edition, egNumber, true, false);

    public static Filename? CutWayForPage(InformProject? proj, InbuildEdition edition, int egNumber)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 110);
        return PageFilenameInner(proj, edition, egNumber, false, true);
    }

    public static Filename? PageFilenameInner(InformProject? proj, InbuildEdition edition, int egNumber,
        bool relative, bool useMachete)
    {
        if (relative) useMachete = false;
        var s = edition.Work.Genre!.Supervisor;
        var leaf = Str.New();
        Editions.WriteCanonicalLeaf(s, leaf, edition);
        var P = PathToSite(s.Foundation, proj, relative, useMachete);
        if (P is null) return null;
        P = Pathnames.Down(P, edition.Work.AuthorName);
        if (useMachete && !Pathnames.CreateInFileSystem(s.Foundation, P)) return null;
        P = Pathnames.Down(P, leaf);
        if (useMachete && !Pathnames.CreateInFileSystem(s.Foundation, P)) return null;
        Str.Clear(leaf);
        if (egNumber > 0) s.Foundation.WriteTo(leaf, "eg%d.html", egNumber);
        else s.Foundation.WriteTo(leaf, "index.html");
        return Filenames.In(P, leaf);
    }

    /// <summary>Writes the documentation pages for one extension, once only in each run.</summary>
    public static void DocumentExtension(InformExtension? E, InformProject? proj)
    {
        if (E is null) InternalErrorException.Raise("no extension", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 142);
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 143);
        if (E!.DocumentedOnThisRun) return;
        var s = E.AsCopy.Supervisor;
        var f = s.Foundation;
        var edition = E.AsCopy.Edition;
        var work = edition.Work;
        if (E.AsCopy.ErrorsReadingSourceText.Count > 0)
        {
            f.Log("Not writing documentation on %X because it has copy errors\n", work);
        }
        else
        {
            f.Log("Writing documentation on %X\n", work);
            var F = CutWayForPage(proj, edition, -1);
            if (F is null) return;
            var P = Filenames.Up(F);
            if (!Pathnames.CreateInFileSystem(s.Foundation, P)) return;
            var doc = Extensions.GetDocumentation(E, null);
            var OUT = Str.New();
            if (s.CoreModulePresent)
            {
                var details = Str.New();
                s.DocumentExtensionInDetail?.Invoke(details, E);
                if (E.AsCopy.Edition.Work.Genre == s.ExtensionBundleGenre)
                {
                    AddInternals(s, E, P!, proj!);
                    if (proj is not null && doc is not null)
                    {
                        // Add the testing page:
                        var MD = DocumentationRenderer.OpenSubpage(s, P, Str.Literal("testing.html"));
                        var title = Str.New();
                        f.WriteTo(title, "%X", E.AsCopy.Edition.Work);
                        DocumentationRenderer.RenderHeader(s, MD, title, Str.Literal("Testing"), null);
                        WriteTestingPage(MD, doc, E, proj);
                        DocumentationRenderer.CloseSubpage(s);
                    }
                }
            }
            DocumentationRenderer.AsHtml(s, P, doc, OUT, proj);
        }
        E.DocumentedOnThisRun = true;
    }

    private static void AddInternals(SupervisorModule s, InformExtension E, Pathname P, InformProject proj)
    {
        var f = s.Foundation;
        var MD = DocumentationRenderer.OpenSubpage(s, P, Str.Literal("metadata.html"));
        var title = Str.New();
        f.WriteTo(title, "%X", E.AsCopy.Edition.Work);
        DocumentationRenderer.RenderHeader(s, MD, title, Str.Literal("Metadata"), null);
        WriteMetadataPage(MD, E);
        DocumentationRenderer.CloseSubpage(s);

        var L = new List<InbuildNest>();
        var N = Extensions.MaterialsNest(E);
        L.Add(N!);
        foreach (var req in E.Kits)
        {
            var K = Kits.FindByName(s, req.Work.RawTitle, L, null);
            if (K is null) continue;
            // Create documentation on K:
            var KP = Pathnames.Down(P, req.Work.RawTitle);
            if (Pathnames.CreateInFileSystem(s.Foundation, KP))
            {
                var KD = Pathnames.Down(K.AsCopy.LocationIfPath, Str.Literal("Documentation"));
                CompiledDocumentation? doc = DocumentationCompiler.CompileFromPath(s, KD, null, null);
                if (doc is null)
                {
                    var OUT = DocumentationRenderer.OpenSubpage(s, KP, Str.Literal("index.html"));
                    DocumentationRenderer.RenderHeader(s, OUT, K.AsCopy.Edition.Work.Title, null, E);
                    f.Html.OpenTag(OUT, "p");
                    f.WriteTo(OUT, "The kit %S does not provide any internal documentation.", K.AsCopy.Edition.Work.Title);
                    f.Html.Close(OUT, "p");
                    DocumentationRenderer.CloseSubpage(s);
                }
                else
                {
                    doc.WithinExtension = E;
                    DocumentationRenderer.AsHtml(s, KP, doc, null, proj);
                }
            }
        }
    }

    public static void WriteMetadataPage(TextStream? OUT, InformExtension E)
    {
        var f = E.AsCopy.Supervisor.Foundation;
        if (E.AsCopy.MetadataRecord is not null)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Metadata for extensions, that is, the detail of what they are and " +
                "what they need, is stored in an Internet-standard format called JSON. " +
                "The following is the metadata on %X:", E.AsCopy.Edition.Work);
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "pre");
            Json.Encode(OUT, E.AsCopy.MetadataRecord);
            f.Html.Close(OUT, "pre");
        }
        else
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "For some reason, no JSON metadata is available for this extension.");
            f.Html.Close(OUT, "p");
        }
    }

    public static void WriteTestingPage(TextStream? OUT, CompiledDocumentation cd, InformExtension E,
        InformProject proj)
    {
        var f = E.AsCopy.Supervisor.Foundation;
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "The extension ");
        Works.WriteToHtmlFile(f, OUT, E.AsCopy.Edition.Work, true);
        var V = E.AsCopy.Edition.Version;
        if (VersionNumbers.IsNull(V)) f.WriteTo(OUT, ", which gives no version number");
        else f.WriteTo(OUT, ", version %v", V);
        f.WriteTo(OUT, ", provides ");
        var noCases = cd.Cases.Count;
        if (noCases == 0) f.WriteTo(OUT, "no test cases");
        if (noCases == 1) f.WriteTo(OUT, "one test case");
        if (noCases > 1) f.WriteTo(OUT, "%d test cases", noCases);
        if (noCases > 0)
        {
            f.WriteTo(OUT, " which can be tried with the links tabulated here:");
            f.Html.Close(OUT, "p");
            f.Html.OpenWith(OUT, "div", "class=\"markdowncontent\"");
            f.Html.OpenTag(OUT, "table");
            f.Html.OpenTag(OUT, "tr");
            foreach (var heading in new[] { "Name of test", "Source", "Test", "Bless", "Rebless", "Curse" })
            {
                f.Html.OpenWith(OUT, "th", "align=\"left\"");
                f.WriteTo(OUT, "%s", heading);
                f.Html.Close(OUT, "th");
            }
            f.Html.Close(OUT, "tr");
            foreach (var stc in cd.Cases)
                TestTableRow(OUT, E, proj, stc.AsExample is not null ? stc.AsExample.Name : stc.ShortName,
                    stc.ShortName, stc.AsExample);
            if (noCases == 2)
                TestTableRow(OUT, E, proj, Str.Literal("both at once"), Str.Literal("all"), null);
            if (noCases > 2)
                TestTableRow(OUT, E, proj, Str.Literal("all at once"), Str.Literal("all"), null);
            f.Html.Close(OUT, "table");
            f.Html.Close(OUT, "div");
        }
    }

    public static void TestTableRow(TextStream? OUT, InformExtension E, InformProject proj, TextStream? title,
        TextStream? caseId, IfmExample? eg)
    {
        var f = E.AsCopy.Supervisor.Foundation;
        f.Html.OpenTag(OUT, "tr");
        f.Html.OpenWith(OUT, "td", "align=\"left\"");
        if (Str.Ne(caseId, Str.Literal("all"))) f.Html.OpenTag(OUT, "em");
        f.Markdown.InformFlavoured.RenderText(OUT, title);
        if (Str.Ne(caseId, Str.Literal("all"))) f.Html.Close(OUT, "em");
        f.Html.Close(OUT, "td");
        f.Html.OpenWith(OUT, "td", "align=\"left\"");
        if (eg is not null)
        {
            var link = Str.New();
            f.WriteTo(link, "style=\"text-decoration: none\" href=\"%S#eg%S\"", eg.Url, eg.Insignia);
            f.Html.BeginSpan(OUT, Str.Literal("indexblack"));
            f.Html.OpenWith(OUT, "a", "%S", link);
            f.WriteTo(OUT, "Example %S", eg.Insignia);
            f.Html.Close(OUT, "a");
            f.Html.EndSpan(OUT);
        }
        else
        {
            f.WriteTo(OUT, "&mdash;");
        }
        f.Html.Close(OUT, "td");
        foreach (var (command, text) in new[] { ("-test", "test"), ("-bless", "bless"), ("-rebless", "rebless"), ("-curse", "curse") })
        {
            f.Html.OpenWith(OUT, "td", "align=\"left\"");
            ExtensionInstaller.OpenTestLink(OUT, proj, E, Str.Literal(command), caseId);
            f.WriteTo(OUT, "%s", text);
            ExtensionInstaller.CloseTestLink(OUT, proj, E, Str.Literal(command), caseId);
            f.Html.Close(OUT, "td");
        }
        f.Html.Close(OUT, "tr");
    }

    public static void AddHomeBreadcrumb(SupervisorModule s, TextStream? title)
    {
        title ??= Str.Literal("Extensions");
        AddBreadcrumb(s, title, Str.Literal("inform:/Extensions/Reserved/Documentation/Extensions.html"));
    }

    public static void AddBreadcrumb(SupervisorModule s, TextStream? title, TextStream? URL)
    {
        if (s.NoExwBreadcrumbs >= 5) InternalErrorException.Raise("too many breadcrumbs", "inbuild/supervisor-module/Chapter 7/The Mini-Website.w", 362);
        s.ExwBreadcrumbTitles[s.NoExwBreadcrumbs] = Str.Duplicate(title);
        s.ExwBreadcrumbUrls[s.NoExwBreadcrumbs] = Str.Duplicate(URL);
        s.NoExwBreadcrumbs++;
    }

    public static void TitlingAndNavigation(SupervisorModule s, TextStream? OUT, TextStream? subtitle)
    {
        var f = s.Foundation;
        f.Html.OpenWith(OUT, "div", "class=\"headingpanellayout headingpanelalt\"");
        f.Html.OpenWith(OUT, "div", "class=\"headingtext\"");
        f.Html.BeginSpan(OUT, Str.Literal("headingpaneltextalt"));
        for (var i = 0; i < s.NoExwBreadcrumbs; i++)
        {
            if (i > 0) f.WriteTo(OUT, " &gt; ");
            if (i != s.NoExwBreadcrumbs - 1 && Str.Len(s.ExwBreadcrumbUrls[i]) > 0)
                f.Html.OpenWith(OUT, "a", "href=\"%S\" class=\"registrycontentslink\"", s.ExwBreadcrumbUrls[i]);
            f.Markdown.InformFlavoured.RenderText(OUT, s.ExwBreadcrumbTitles[i]);
            if (i != s.NoExwBreadcrumbs - 1 && Str.Len(s.ExwBreadcrumbUrls[i]) > 0)
                f.Html.Close(OUT, "a");
        }
        f.Html.EndSpan(OUT);
        f.Html.Close(OUT, "div");
        f.Html.OpenWith(OUT, "div", "class=\"headingrubric\"");
        f.Html.BeginSpan(OUT, Str.Literal("headingpanelrubricalt"));
        f.Markdown.InformFlavoured.RenderText(OUT, subtitle);
        f.Html.EndSpan(OUT);
        f.Html.Close(OUT, "div");
        f.Html.Close(OUT, "div");
        s.NoExwBreadcrumbs = 0;
    }
}
