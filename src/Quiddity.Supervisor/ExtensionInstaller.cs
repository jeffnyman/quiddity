// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/The Installer.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Where the installer writes its report (upstream's <c>inbuild_report_HTML</c>).</summary>
    internal Filename? InbuildReportHtml;

    /// <summary>The report being written, if any (upstream's <c>inbuild_report_file</c>).</summary>
    internal TextStream? InbuildReportFile;

    /// <summary>
    /// Closes the files which this chapter may have open when a run ends early, with a
    /// fatal or internal error: upstream's <c>exit</c> flushes every open file, so the
    /// reports and pages written so far are complete up to the error.
    /// </summary>
    internal void FlushDocumentationFilesOnError()
    {
        if (InbuildReportFile is not null) Streams.Close(InbuildReportFile);
        InbuildReportFile = null;
        if (Docf is not null && Docf != Foundation.StdOut) Streams.Close(Docf);
        Docf = null;
    }
}

/// <summary>
/// Upstream's <c>ExtensionInstaller::</c>: installing an extension into a project,
/// uninstalling one, or modernising one, each producing an HTML report. Each works in
/// two stages: first unconfirmed, reporting on what would happen, with a button to
/// confirm; then confirmed, taking action and reporting on it.
/// </summary>
public static class ExtensionInstaller
{
    public static void SetFilename(SupervisorModule s, Filename? F) => s.InbuildReportHtml = F;

    public static TextStream? Begin(SupervisorModule s, TextStream? title, TextStream? subtitle)
    {
        if (s.InbuildReportHtml is null) return null;
        s.InbuildReportFile = Streams.OpenToFile(s.Foundation, s.InbuildReportHtml, TextEncoding.Utf8);
        if (s.InbuildReportFile is null) s.Foundation.Errors.Fatal("can't open report file");
        var OUT = s.InbuildReportFile;
        s.Html.InformPages.Header(OUT, title, InstalledFiles.JavascriptForStandardPagesIres, null);
        ExtensionWebsite.AddHomeBreadcrumb(s, null);
        ExtensionWebsite.AddBreadcrumb(s, title, null);
        ExtensionWebsite.TitlingAndNavigation(s, OUT, subtitle);
        return OUT;
    }

    public static void End(SupervisorModule s)
    {
        if (s.InbuildReportFile is not null)
        {
            var OUT = s.InbuildReportFile;
            s.Foundation.Html.Tag(OUT, "hr");
            s.Html.InformPages.Footer(OUT);
        }
        // Upstream never closes the report file, which is flushed when the tool exits.
        if (s.InbuildReportFile is not null) Streams.Close(s.InbuildReportFile);
        s.InbuildReportFile = null;
    }

    private static bool IsExtension(SupervisorModule s, InbuildCopy C) =>
        C.Edition.Work.Genre == s.ExtensionGenre || C.Edition.Work.Genre == s.ExtensionBundleGenre;

    // ------------------------------------------------------------------------
    // The installer

    public static void Install(SupervisorModule s, InbuildCopy C, bool confirmed, Pathname? toTool, int meth)
    {
        try
        {
            InstallInner(s, C, confirmed, toTool, meth);
        }
        catch
        {
            s.FlushDocumentationFilesOnError();
            throw;
        }
    }

    private static void InstallInner(SupervisorModule s, InbuildCopy C, bool confirmed, Pathname? toTool, int meth)
    {
        var f = s.Foundation;
        var project = Supervisor.ProjectSetAtCommandLine(s);
        if (project is null) f.Errors.Fatal("-project not set at command line");
        var pname = Str.New();
        f.WriteTo(pname, "'%S'", project!.AsCopy.Edition.Work.Title);
        TextStream? OUT = null;
        if (IsExtension(s, C))
        {
            var N = C.ErrorsReadingSourceText.Count;
            if (N > 0)
            {
                // Begin report on a damaged extension:
                var desc = Str.New();
                f.WriteTo(desc, "This may be: ");
                Editions.Inspect(s, desc, C.Edition);
                OUT = Begin(s, Str.Literal("Warning: Damaged extension"), desc);
            }
            else
            {
                OUT = BeginReportOnValidExtension(s, C);
            }
            if (OUT is not null)
            {
                Copies.GetSourceText(project.AsCopy, Str.Literal("graphing for installer"));
                var V = Copies.ConstructProjectGraph(project.AsCopy);
                if (confirmed) MakeConfirmedReport(s, OUT, C, project, pname, V, toTool, meth);
                else MakeUnconfirmedReport(s, OUT, C, project, pname, N);
            }
        }
        else
        {
            OUT = ReportOnSomethingElse(s, C);
        }
        if (OUT is not null) End(s);
    }

    private static TextStream? ReportOnSomethingElse(SupervisorModule s, InbuildCopy C)
    {
        var f = s.Foundation;
        var OUT = Begin(s, Str.Literal("Not an extension..."), Genres.Name(C.Edition.Work.Genre));
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "Despite its file/directory name, this doesn't seem to be an extension, ");
        f.WriteTo(OUT, "and it can't be installed or uninstalled.");
        f.Html.Close(OUT, "p");
        return OUT;
    }

    private static TextStream? BeginReportOnValidExtension(SupervisorModule s, InbuildCopy C)
    {
        var f = s.Foundation;
        var desc = Str.New();
        var version = Str.New();
        Works.Write(desc, C.Edition.Work);
        var V = C.Edition.Version;
        if (VersionNumbers.IsNull(V)) f.WriteTo(version, "An extension");
        else f.WriteTo(version, "Version %v of an extension", V);
        return Begin(s, desc, version);
    }

    private static void MakeUnconfirmedReport(SupervisorModule s, TextStream OUT, InbuildCopy C, InformProject project,
        TextStream pname, int N)
    {
        var f = s.Foundation;
        if (N > 0)
        {
            // Report on damage to extension:
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "This extension is broken, and needs repair before it can be used. ");
            f.WriteTo(OUT, "Specifically:");
            f.Html.Close(OUT, "p");
            Copies.ListAttachedErrorsToHtml(OUT, C);
            var rubric = Extensions.GetRubric(Extensions.FromCopy(C));
            if (Str.Len(rubric) > 0)
            {
                f.WriteTo(OUT, "The extension says this about itself:");
                f.Html.Close(OUT, "p");
                f.Html.OpenTag(OUT, "blockquote");
                f.WriteTo(OUT, "%S", rubric);
                f.Html.Close(OUT, "blockquote");
            }
        }
        else
        {
            // Report that extension seems valid:
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "This looks like a valid extension");
            var rubric = Extensions.GetRubric(Extensions.FromCopy(C));
            if (Str.Len(rubric) > 0)
            {
                f.WriteTo(OUT, ", and says this about itself:");
                f.Html.Close(OUT, "p");
                f.Html.OpenTag(OUT, "blockquote");
                f.WriteTo(OUT, "%S", rubric);
                f.Html.Close(OUT, "blockquote");
            }
            else
            {
                f.WriteTo(OUT, ", but does not say what it is for.");
                f.Html.Close(OUT, "p");
            }
            MakeDocumentation(s, OUT, C, project);
        }
        f.Html.Tag(OUT, "hr");

        // Explain about extensions:
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "Extensions are additional Inform features, often contributed by Inform " +
            "authors from around the world. Authors download them as needed. Each " +
            "project wanting to use an extension must install it into the 'Extensions' " +
            "subfolder of its '.materials' folder. Authors are free to do that by hand, but " +
            "this installer is more convenient. For more on extensions, see: ");
        s.Html.DocReferences.Link(OUT, Str.Literal("EXTENSIONS"));
        f.Html.Close(OUT, "p");
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "The '.materials' folder for %S is here: ", pname);
        var area = Projects.MaterialsPath(project);
        s.Html.PasteButtons.OpenFile(OUT, area, null, "border=\"0\" src=\"inform:/doc_images/folder.png\"");
        f.Html.Close(OUT, "p");

        var L = new List<InbuildSearchResult>();
        int same = 0, earlier = 0, later = 0;
        SearchExtensionsInstalledInProject(s, project, L);
        // Count how many versions of the same extension are already installed:
        foreach (var searchResult in L)
            if (Works.Cmp(C.Edition.Work, searchResult.Copy.Edition.Work) == 0)
            {
                var c = VersionNumbers.Cmp(C.Edition.Version, searchResult.Copy.Edition.Version);
                if (c == 0) same++;
                else if (c > 0) earlier++;
                else if (c < 0) later++;
            }
        f.Html.Tag(OUT, "hr");

        // Come to the point:
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "So, then, click the button below to install %S to the Materials folder of %S. ",
            C.Edition.Work.Title, pname);
        f.WriteTo(OUT, "If you prefer not to, simply do something else: nothing needs to be cancelled.");
        f.Html.Close(OUT, "p");

        // Finish up with a big red or green button:
        if (same > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "<b>Note</b>. The same version of this same extension seems to be installed already. ");
            f.WriteTo(OUT, "You can go ahead and install, but if you do the old copy will be removed.");
            f.Html.Close(OUT, "p");
            f.Html.OpenWith(OUT, "a", "href='javascript:project().confirmAction()'");
            f.Html.OpenWith(OUT, "button", "class=\"dangerousbutton\"");
            f.WriteTo(OUT, "Replace %S in %S with this new copy", C.Edition.Work.Title, pname);
            f.Html.Close(OUT, "button");
            f.Html.Close(OUT, "a");
        }
        else if (earlier > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "<b>Note</b>. An earlier version of this same extension seems to be installed already. ");
            f.WriteTo(OUT, "You can go ahead and install, and this new one will take precedence over the old ");
            f.WriteTo(OUT, "one, but it won't be thrown away. (You can remove it by hand if you want it gone.)");
            f.Html.Close(OUT, "p");
            f.Html.OpenWith(OUT, "a", "href='javascript:project().confirmAction()'");
            f.Html.OpenWith(OUT, "button", "class=\"dangerousbutton\"");
            f.WriteTo(OUT, "Install this later copy of %S to %S", C.Edition.Work.Title, pname);
            f.Html.Close(OUT, "button");
            f.Html.Close(OUT, "a");
        }
        else if (later > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "<b>Note</b>. A later version of this same extension seems to be installed already. ");
            f.WriteTo(OUT, "You can go ahead and install, but this new one is unlikely to change anything ");
            f.WriteTo(OUT, "because Inform will normally prefer to use the later version, which is already ");
            f.WriteTo(OUT, "there. (You can remove it by hand if you want it gone.)");
            f.Html.Close(OUT, "p");
            f.Html.OpenWith(OUT, "a", "href='javascript:project().confirmAction()'");
            f.Html.OpenWith(OUT, "button", "class=\"dangerousbutton\"");
            f.WriteTo(OUT, "Install this earlier copy of %S to %S", C.Edition.Work.Title, pname);
            f.Html.Close(OUT, "button");
            f.Html.Close(OUT, "a");
        }
        else if (N > 0)
        {
            f.Html.OpenWith(OUT, "a", "href='javascript:project().confirmAction()'");
            f.Html.OpenWith(OUT, "button", "class=\"dangerousbutton\"");
            f.WriteTo(OUT, "Install this anyway");
            f.Html.Close(OUT, "button");
            f.Html.Close(OUT, "a");
        }
        else
        {
            f.Html.OpenWith(OUT, "a", "href='javascript:project().confirmAction()'");
            f.Html.OpenWith(OUT, "button", "class=\"safebutton\"");
            f.WriteTo(OUT, "Install %S to %S", C.Edition.Work.Title, pname);
            f.Html.Close(OUT, "button");
            f.Html.Close(OUT, "a");
        }
    }

    private static void ListExtensionsCurrentlyIncluded(SupervisorModule s, TextStream OUT, BuildVertex V,
        TextStream pname)
    {
        var f = s.Foundation;
        int rc = 0, bic = 0, ic = 0;
        ShowExtensions(s, OUT, V, Graphs.GetUniqueGraphScanCount(s), false, ref bic, false, ref ic, false, ref rc);
        if (ic > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "The project %S uses the following extensions (on the ", pname);
            f.WriteTo(OUT, "basis of what it Includes, and what they in turn Include), which it has installed:");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            ShowExtensions(s, OUT, V, Graphs.GetUniqueGraphScanCount(s), false, ref bic, true, ref ic, false, ref rc);
            f.Html.Close(OUT, "ul");
            if (bic > 0)
            {
                f.Html.OpenTag(OUT, "p");
                f.WriteTo(OUT, "not counting extensions built into Inform which do not need to be installed (");
                bic = 0;
                ShowExtensions(s, OUT, V, Graphs.GetUniqueGraphScanCount(s), true, ref bic, false, ref ic, false, ref rc);
                f.WriteTo(OUT, ").");
                f.Html.OpenTag(OUT, "p");
            }
        }
        else if (bic > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Installing extensions is not the same thing as actually using them. " +
                "The project %S uses only extensions ", pname);
            f.WriteTo(OUT, "built into Inform which do not need to be installed (");
            bic = 0;
            ShowExtensions(s, OUT, V, Graphs.GetUniqueGraphScanCount(s), true, ref bic, false, ref ic, false, ref rc);
            f.WriteTo(OUT, ") and are included automatically.");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Except for those ones, " +
                "extensions take effect only if the source contains a sentence like " +
                "'Include EXTENSION TITLE by EXTENSION AUTHOR.' At present, the source " +
                "doesn't contain any sentences like that.");
            f.Html.Close(OUT, "p");
        }
        if (rc > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "The project asks to Include the following, not yet installed:");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            ShowExtensions(s, OUT, V, Graphs.GetUniqueGraphScanCount(s), false, ref bic, false, ref ic, true, ref rc);
            f.Html.Close(OUT, "ul");
        }
    }

    private static void SearchExtensionsInstalledInProject(SupervisorModule s, InformProject project,
        List<InbuildSearchResult> L)
    {
        var req = Requirements.AnythingOfGenre(s.ExtensionBundleGenre);
        var searchList = new List<InbuildNest> { Projects.MaterialsNest(project)! };
        Nests.SearchFor(s, req, searchList, L);
    }

    private static void ListExtensionsCurrentlyInstalled(SupervisorModule s, TextStream OUT, BuildVertex V,
        List<InbuildSearchResult> L, TextStream pname)
    {
        var f = s.Foundation;
        int unused = 0, broken = 0;
        foreach (var searchResult in L)
        {
            if (searchResult.Copy.ErrorsReadingSourceText.Count > 0) broken++;
            else if (!SeekExtensionInGraph(searchResult.Copy, V)) unused++;
        }
        if (unused + broken > 0 && unused > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "The following are currently installed for %S, but not (yet) " +
                "Included and so not used. (You can click the 'paste' buttons to " +
                "paste a suitable Include sentence into the source text.)", pname);
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            foreach (var searchResult in L)
            {
                if (searchResult.Copy.ErrorsReadingSourceText.Count == 0 &&
                    !SeekExtensionInGraph(searchResult.Copy, V))
                {
                    f.Html.OpenTag(OUT, "li");
                    Copies.WriteCopy(OUT, searchResult.Copy);
                    f.WriteTo(OUT, "&nbsp;&nbsp;");
                    var inclusionText = Str.New();
                    f.WriteTo(inclusionText, "Include %X.\n\n\n", searchResult.Copy.Edition.Work);
                    s.Html.PasteButtons.PasteTextNewStyle(OUT, inclusionText);
                    f.WriteTo(OUT, "&nbsp;<i>'Include'</i>");
                    f.Html.Close(OUT, "li");
                }
            }
            f.Html.Close(OUT, "ul");
        }
    }

    private static void MakeDocumentation(SupervisorModule s, TextStream OUT, InbuildCopy C, InformProject project)
    {
        var f = s.Foundation;
        ExtensionWebsite.DocumentExtension(Extensions.FromCopy(C), project);
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "Documentation about %S ", C.Edition.Work.Title);
        var link = Str.New();
        var URL = Str.New();
        f.WriteTo(URL, "%f", ExtensionWebsite.PageFilename(project, C.Edition, 0));
        f.WriteTo(link, "href='");
        Works.EscapeApostrophes(f, link, URL);
        f.WriteTo(link, "' style=\"text-decoration: none\"");
        f.Html.OpenWith(OUT, "a", "%S", link);
        f.WriteTo(OUT, "can be read here.");
        f.Html.Close(OUT, "a");
        f.Html.Close(OUT, "p");
    }

    private static void MakeConfirmedReport(SupervisorModule s, TextStream OUT, InbuildCopy C, InformProject project,
        TextStream pname, BuildVertex V, Pathname? toTool, int meth)
    {
        var f = s.Foundation;
        var BM = BuildMethodologies.New(Pathnames.Up(toTool), true, meth);
        var noTrashed = 0;
        var trashReport = Str.New();

        // Trash any identically-versioned copies currently present:
        var L0 = new List<InbuildSearchResult>();
        SearchExtensionsInstalledInProject(s, project, L0);
        foreach (var searchResult in L0)
            if (Works.Cmp(C.Edition.Work, searchResult.Copy.Edition.Work) == 0 &&
                VersionNumbers.Cmp(C.Edition.Version, searchResult.Copy.Edition.Version) == 0)
                noTrashed += Trash(trashReport, project, searchResult.Copy, BM) ? 1 : 0;

        // Copy the new one into place:
        if (Copies.CopyTo(C, Projects.MaterialsNest(project), true, BM) == 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "This extension has now been installed in the materials folder for %S, as:", pname);
        }
        else
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "A file-system error occurred when this was installed in the materials folder for %S, as:",
                pname);
        }
        f.Html.Close(OUT, "p");
        f.Html.OpenTag(OUT, "ul");
        f.Html.OpenTag(OUT, "li");
        f.Html.OpenTag(OUT, "p");
        if (C.Edition.Work.Genre == s.ExtensionBundleGenre)
        {
            var P = ExtensionBundleManager.PathnameInNest(s, Projects.MaterialsNest(project)!, C.Edition);
            f.WriteTo(OUT, "the folder ");
            f.Html.OpenTag(OUT, "b");
            Pathnames.ToTextRelative(OUT, Pathnames.Up(Projects.MaterialsPath(project)), P);
            f.Html.Close(OUT, "b");
        }
        else
        {
            var F = ExtensionManager.FilenameInNest(s, Projects.MaterialsNest(project)!, C.Edition);
            f.WriteTo(OUT, "the file ");
            f.Html.OpenTag(OUT, "b");
            Filenames.ToTextRelative(OUT, F, Pathnames.Up(Projects.MaterialsPath(project)));
            f.Html.Close(OUT, "b");
        }
        f.Html.Close(OUT, "li");
        f.Html.Close(OUT, "ul");

        if (Str.Len(trashReport) > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Since an extension with the same title, author name and version number " +
                "was already installed in this project, some tidying-up was needed:");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            f.WriteTo(OUT, "%S", trashReport);
            f.Html.Close(OUT, "ul");
        }
        f.Html.Tag(OUT, "hr");
        ExtensionWebsite.Update(project);
        var L = new List<InbuildSearchResult>();
        ListExtensionsCurrentlyIncluded(s, OUT, V, pname);
        SearchExtensionsInstalledInProject(s, project, L);
        ListExtensionsCurrentlyInstalled(s, OUT, V, L, pname);
        var broken = 0;
        foreach (var searchResult in L)
            if (searchResult.Copy.ErrorsReadingSourceText.Count > 0)
                broken++;
        if (broken > 0)
        {
            f.Html.Tag(OUT, "hr");
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Although installed, the following have errors and will not work. " +
                "They may need to be repaired, or may simply not be extensions at all:");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            foreach (var searchResult in L)
            {
                if (searchResult.Copy.ErrorsReadingSourceText.Count > 0)
                {
                    f.Html.OpenTag(OUT, "li");
                    Copies.WriteCopy(OUT, searchResult.Copy);
                    if (searchResult.Copy.LocationIfFile is not null)
                    {
                        f.Html.Tag(OUT, "br");
                        f.WriteTo(OUT, "at ");
                        Filenames.ToTextRelative(OUT, searchResult.Copy.LocationIfFile,
                            Pathnames.Up(Projects.MaterialsPath(project)));
                    }
                    else if (searchResult.Copy.LocationIfPath is not null)
                    {
                        f.Html.Tag(OUT, "br");
                        f.WriteTo(OUT, "at ");
                        Pathnames.ToTextRelative(OUT, Pathnames.Up(Projects.MaterialsPath(project)),
                            searchResult.Copy.LocationIfPath);
                    }
                    Copies.ListAttachedErrorsToHtml(OUT, searchResult.Copy);
                    f.Html.Close(OUT, "li");
                }
            }
            f.Html.Close(OUT, "ul");
        }
    }

    // ------------------------------------------------------------------------
    // The uninstaller

    public static void Uninstall(SupervisorModule s, InbuildCopy C, bool confirmed, Pathname? toTool, int meth)
    {
        try
        {
            UninstallInner(s, C, confirmed, toTool, meth);
        }
        catch
        {
            s.FlushDocumentationFilesOnError();
            throw;
        }
    }

    private static void UninstallInner(SupervisorModule s, InbuildCopy C, bool confirmed, Pathname? toTool, int meth)
    {
        var f = s.Foundation;
        var project = Supervisor.ProjectSetAtCommandLine(s);
        if (project is null) f.Errors.Fatal("-project not set at command line");
        var pname = Str.New();
        f.WriteTo(pname, "'%S'", project!.AsCopy.Edition.Work.Title);
        TextStream? OUT = null;
        if (IsExtension(s, C))
        {
            OUT = BeginReportOnValidExtension(s, C);
            if (OUT is not null)
            {
                if (confirmed)
                {
                    var BM = BuildMethodologies.New(Pathnames.Up(toTool), true, meth);
                    var trashReport = Str.New();
                    Trash(trashReport, project, C, BM);
                    f.Html.OpenTag(OUT, "p");
                    f.WriteTo(OUT, "Uninstalling this extension from the materials folder for %S:", pname);
                    f.Html.Close(OUT, "p");
                    f.Html.OpenTag(OUT, "ul");
                    f.WriteTo(OUT, "%S", trashReport);
                    f.Html.Close(OUT, "ul");
                    f.Html.Tag(OUT, "hr");
                    ExtensionWebsite.Update(project);
                }
                else
                {
                    f.Html.OpenTag(OUT, "p");
                    f.WriteTo(OUT, "Click the red button to confirm that you would like to uninstall this " +
                        "extension from the materials folder for %S: ", pname);
                    if (C.Edition.Work.Genre == s.ExtensionBundleGenre)
                    {
                        var P = ExtensionBundleManager.PathnameInNest(s, Projects.MaterialsNest(project)!, C.Edition);
                        f.WriteTo(OUT, "the folder ");
                        f.Html.OpenTag(OUT, "b");
                        Pathnames.ToTextRelative(OUT, Pathnames.Up(Projects.MaterialsPath(project)), P);
                        f.Html.Close(OUT, "b");
                    }
                    else
                    {
                        var F = ExtensionManager.FilenameInNest(s, Projects.MaterialsNest(project)!, C.Edition);
                        f.WriteTo(OUT, "the file ");
                        f.Html.OpenTag(OUT, "b");
                        Filenames.ToTextRelative(OUT, F, Pathnames.Up(Projects.MaterialsPath(project)));
                        f.Html.Close(OUT, "b");
                    }
                    f.WriteTo(OUT, " which is in nest %p", Nests.GetLocation(C.NestOfOrigin));
                    f.Html.Close(OUT, "p");
                    f.Html.OpenWith(OUT, "a", "href='javascript:project().confirmAction()'");
                    f.Html.OpenWith(OUT, "button", "class=\"dangerousbutton\"");
                    f.WriteTo(OUT, "Uninstall %S", C.Edition.Work.Title);
                    f.Html.Close(OUT, "button");
                    f.Html.Close(OUT, "a");
                }
            }
        }
        else
        {
            OUT = ReportOnSomethingElse(s, C);
        }
        if (OUT is not null) End(s);
    }

    // ------------------------------------------------------------------------
    // Moving to trash

    public static bool Trash(TextStream? OUT, InformProject proj, InbuildCopy C, BuildMethodology BM)
    {
        var s = proj.AsCopy.Supervisor;
        var f = s.Foundation;
        var succeeded = false;
        f.Html.OpenTag(OUT, "li");
        var superTrashFolder = Pathnames.Down(Pathnames.Down(Pathnames.Down(
            Projects.MaterialsPath(proj), Str.Literal("Extensions")), Str.Literal("Reserved")), Str.Literal("Trash"));
        var dateleaf = Str.New();
        var thePresent = f.Time.Present;
        // As upstream, the month is written as C's tm_mon, counting from 0.
        f.WriteTo(dateleaf, "Trashed on %04d-%02d-%02d at %02d%02d", thePresent.Year,
            thePresent.Month - 1, thePresent.Day, thePresent.Hour, thePresent.Minute);
        var trashFolder = Pathnames.Down(superTrashFolder, dateleaf);
        var reported = Str.New();
        Pathnames.ToTextRelative(reported, Pathnames.Up(Projects.MaterialsPath(proj)), trashFolder);
        if (C.LocationIfFile is not null)
        {
            var leaf = Str.New();
            var n = 1;
            Filename TF;
            do
            {
                Str.Clear(leaf);
                Filenames.WriteUnextendedLeafname(leaf, C.LocationIfFile);
                if (n > 1) f.WriteTo(leaf, " %d", n);
                n++;
                f.WriteTo(leaf, ".i7x");
                TF = Filenames.In(trashFolder, leaf);
            } while (TextFiles.Exists(s.Foundation, TF));
            if (BM.Methodology == BuildMethodologies.DryRunMethodology)
            {
                f.WriteTo(OUT, "This is only a dry run, but I now want to create the directory " +
                    "%p as a trash folder and move the file %f to become %f. ",
                    trashFolder, C.LocationIfFile, TF);
            }
            else if (!Pathnames.CreateInFileSystem(s.Foundation, superTrashFolder) || !Pathnames.CreateInFileSystem(s.Foundation, trashFolder))
            {
                f.WriteTo(OUT, "I tried to move the copy installed as '%S' to the trash (%S), " +
                    "but was unable to create this trash directory, perhaps because " +
                    "of some file-system problem? ",
                    Filenames.GetLeafname(C.LocationIfFile), reported);
            }
            else if (Filenames.MoveFile(s.Foundation, C.LocationIfFile, TF))
            {
                f.WriteTo(OUT, "I have moved the copy previously installed as '%S' to the " +
                    "project's trash. (If you need it, you can find it in %S.) ",
                    Filenames.GetLeafname(C.LocationIfFile), reported);
                C.LocationIfFile = TF;
                succeeded = true;
            }
            else
            {
                f.WriteTo(OUT, "I tried to move the copy installed as '%S' to the trash (%S), " +
                    "but was unable to, perhaps because of some file-system problem? ",
                    Filenames.GetLeafname(C.LocationIfFile), reported);
            }
        }
        else
        {
            var leaf = Str.New();
            var n = 1;
            Pathname TD;
            do
            {
                Str.Clear(leaf);
                f.WriteTo(leaf, "%S", Pathnames.DirectoryName(C.LocationIfPath));
                if (Str.GetAt(leaf, Str.Len(leaf) - 5) == '.') Str.Truncate(leaf, Str.Len(leaf) - 5);
                if (n > 1) f.WriteTo(leaf, " %d", n);
                n++;
                f.WriteTo(leaf, ".i7xd");
                TD = Pathnames.Down(trashFolder, leaf);
            } while (Directories.Exists(s.Foundation, TD));
            if (BM.Methodology == BuildMethodologies.DryRunMethodology)
            {
                f.WriteTo(OUT, "This is only a dry run, but I now want to create the directory " +
                    "%p as a trash folder and move the directory %p to become %p. ",
                    trashFolder, C.LocationIfPath, TD);
            }
            else if (!Pathnames.CreateInFileSystem(s.Foundation, superTrashFolder) || !Pathnames.CreateInFileSystem(s.Foundation, trashFolder))
            {
                f.WriteTo(OUT, "I tried to move the copy installed as '%S' to the trash (%S), " +
                    "but was unable to create this trash directory, perhaps because " +
                    "of some file-system problem? ",
                    Pathnames.DirectoryName(C.LocationIfPath), reported);
            }
            else if (Pathnames.MoveDirectory(s.Foundation, C.LocationIfPath, TD))
            {
                f.WriteTo(OUT, "I have moved the copy previously installed as '%S' to the " +
                    "project's trash. (If you need it, you can find it in %S.) ",
                    Pathnames.DirectoryName(C.LocationIfPath), reported);
                C.LocationIfPath = TD;
                succeeded = true;
            }
            else
            {
                f.WriteTo(OUT, "I tried to move the copy installed as '%S' to the trash (%S), " +
                    "but was unable to, perhaps because of some file-system problem? ",
                    Pathnames.DirectoryName(C.LocationIfPath), reported);
            }
        }
        f.Html.Close(OUT, "li");
        return succeeded;
    }

    public static void ShowExtensions(SupervisorModule s, TextStream? OUT, BuildVertex V, int scanCount,
        bool builtIn, ref int builtInCount, bool installed, ref int installedCount,
        bool required, ref int requirementsCount)
    {
        var f = s.Foundation;
        if (V.Type == Graphs.CopyVertexType)
        {
            var C = V.AsCopy!;
            if (IsExtension(s, C) && C.LastScanned != scanCount && !required)
            {
                C.LastScanned = scanCount;
                if (C.NestOfOrigin is not null && Nests.GetTag(C.NestOfOrigin) == Nests.InternalNestTag)
                {
                    builtInCount++;
                    if (builtIn)
                    {
                        if (builtInCount > 1) f.WriteTo(OUT, ", ");
                        f.WriteTo(OUT, "%S v%v", C.Edition.Work.Title, C.Edition.Version);
                    }
                }
                else
                {
                    installedCount++;
                    if (installed)
                    {
                        f.Html.OpenTag(OUT, "li");
                        Copies.WriteCopy(OUT, C);
                        f.Html.Close(OUT, "li");
                    }
                }
            }
        }
        if (V.Type == Graphs.RequirementVertexType)
        {
            var req = V.AsRequirement!;
            if (req.Work.Genre == s.ExtensionGenre || req.Work.Genre == s.ExtensionBundleGenre)
            {
                requirementsCount++;
                if (required)
                {
                    f.Html.OpenTag(OUT, "li");
                    Works.Write(OUT, req.Work);
                    if (!VersionNumberRanges.IsAnyRange(req.VersionRange))
                    {
                        f.WriteTo(OUT, " (need version in range ");
                        VersionNumberRanges.WriteRange(OUT, req.VersionRange);
                        f.WriteTo(OUT, ")");
                    }
                    else
                    {
                        f.WriteTo(OUT, " (any version will do)");
                    }
                    f.Html.Close(OUT, "li");
                }
            }
        }
        foreach (var W in V.BuildEdges)
            ShowExtensions(s, OUT, W, scanCount, builtIn, ref builtInCount, installed, ref installedCount,
                required, ref requirementsCount);
        foreach (var W in V.UseEdges)
            ShowExtensions(s, OUT, W, scanCount, builtIn, ref builtInCount, installed, ref installedCount,
                required, ref requirementsCount);
    }

    public static bool SeekExtensionInGraph(InbuildCopy C, BuildVertex V)
    {
        if (V.Type == Graphs.CopyVertexType)
        {
            var VC = V.AsCopy!;
            if (Editions.Cmp(C.Edition, VC.Edition) == 0) return true;
        }
        foreach (var W in V.BuildEdges)
            if (SeekExtensionInGraph(C, W)) return true;
        foreach (var W in V.UseEdges)
            if (SeekExtensionInGraph(C, W)) return true;
        return false;
    }

    // ------------------------------------------------------------------------
    // Buttons

    private static TextStream JsPath(InbuildCopy C)
    {
        var f = C.Supervisor.Foundation;
        var jsPath = Str.New();
        var path = Str.New();
        if (C.LocationIfFile is not null) f.WriteTo(path, "%f", C.LocationIfFile);
        else f.WriteTo(path, "%p", C.LocationIfPath);
        for (var i = 0; i < Str.Len(path); i++)
        {
            var c = Str.GetAt(path, i);
            if (c == '\\') f.WriteTo(jsPath, "\\\\");
            else Streams.PutC(c, jsPath);
        }
        return jsPath;
    }

    public static void InstallButton(TextStream? OUT, InformProject proj, InbuildCopy C)
    {
        var f = C.Supervisor.Foundation;
        f.Html.OpenWith(OUT, "a", "class=\"actionlink\" href='javascript:project().install(\"%S\")'", JsPath(C));
        InstallIcon(f, OUT);
        f.Html.Close(OUT, "a");
    }

    public static void InstallIcon(FoundationModule f, TextStream? OUT) =>
        f.WriteTo(OUT, "<span class=\"actionbutton\">install</span>");

    public static void UninstallButton(TextStream? OUT, InformProject proj, InbuildCopy C)
    {
        var f = C.Supervisor.Foundation;
        f.Html.OpenWith(OUT, "a", "class=\"actionlink\" href='javascript:project().uninstall(\"%S\")'", JsPath(C));
        UninstallIcon(f, OUT);
        f.Html.Close(OUT, "a");
    }

    public static void UninstallIcon(FoundationModule f, TextStream? OUT) =>
        f.WriteTo(OUT, "<span class=\"actionbutton\">uninstall</span>");

    public static void ModerniseButton(TextStream? OUT, InformProject proj, InbuildCopy C)
    {
        var f = C.Supervisor.Foundation;
        f.Html.OpenWith(OUT, "a", "class=\"actionlink\" href='javascript:project().modernise(\"%S\")'", JsPath(C));
        ModerniseIcon(f, OUT);
        f.Html.Close(OUT, "a");
    }

    public static void ModerniseIcon(FoundationModule f, TextStream? OUT) =>
        f.WriteTo(OUT, "<span class=\"actionbutton\">modernise</span>");

    public static void OpenTestLink(TextStream? OUT, InformProject proj, InformExtension E, TextStream? intestCommand,
        TextStream? intestCase)
    {
        var C = E.AsCopy;
        var f = C.Supervisor.Foundation;
        f.Html.OpenWith(OUT, "a",
            "class=\"registrycontentslink\" href='javascript:project().test(\"%S\", \"%S\", \"%S\")'",
            JsPath(C), intestCommand, intestCase);
    }

    public static void CloseTestLink(TextStream? OUT, InformProject proj, InformExtension E, TextStream? intestCommand,
        TextStream? intestCase) =>
        E.AsCopy.Supervisor.Foundation.Html.Close(OUT, "a");

    // ------------------------------------------------------------------------
    // The moderniser

    public static void Modernise(SupervisorModule s, InbuildCopy C, bool confirmed, Pathname? toTool, int meth)
    {
        try
        {
            ModerniseInner(s, C, confirmed, toTool, meth);
        }
        catch
        {
            s.FlushDocumentationFilesOnError();
            throw;
        }
    }

    private static void ModerniseInner(SupervisorModule s, InbuildCopy C, bool confirmed, Pathname? toTool, int meth)
    {
        var f = s.Foundation;
        var project = Supervisor.ProjectSetAtCommandLine(s);
        if (project is null) f.Errors.Fatal("-project not set at command line");
        var pname = Str.New();
        f.WriteTo(pname, "'%S'", project!.AsCopy.Edition.Work.Title);
        if (!IsExtension(s, C)) return;
        var OUT = BeginReportOnValidExtension(s, C);
        if (OUT is null) return;
        if (confirmed)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Modernising:");
            f.Html.Close(OUT, "p");
            var converterReport = Str.New();
            Extensions.Modernise(Extensions.FromCopy(C)!, converterReport);
            f.Html.OpenTag(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            f.Html.OpenTag(OUT, "li");
            f.WriteTo(OUT, "%S", converterReport);
            f.Html.Close(OUT, "li");
            f.Html.Close(OUT, "ul");
            f.Html.Close(OUT, "p");
            var BM = BuildMethodologies.New(Pathnames.Up(toTool), true, meth);
            var trashReport = Str.New();
            Trash(trashReport, project, C, BM);
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Moving the single file form of extension to the trash folder for %S:", pname);
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            f.WriteTo(OUT, "%S", trashReport);
            f.Html.Close(OUT, "ul");
            ExtensionWebsite.Update(project);
        }
        else
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "If you click the button below to confirm, I will 'modernise' this " +
                "extension. It's currently stored in the single file format which goes " +
                "back to the early 2000s, meaning that the extension occupies a single " +
                "file in the materials folder for this project:");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            f.Html.OpenTag(OUT, "li");
            f.Html.OpenTag(OUT, "b");
            Filenames.ToTextRelative(OUT, C.LocationIfFile, Pathnames.Up(Projects.MaterialsPath(project)));
            f.Html.Close(OUT, "b");
            f.Html.Close(OUT, "li");
            f.Html.Close(OUT, "ul");
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "When modernised, it will become a small directory in the same place, " +
                "with its name ending '.i7xd' not '.i7x'. It should then continue to work " +
                "as before.");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Only the copy of the extension in this project's materials folder " +
                "will be changed, so no other project should be affected.");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "Just as a precaution, the old version will be moved to the trash for " +
                "this project, rather than actually deleted, but you shouldn't need it again.");
            f.Html.Close(OUT, "p");
            f.Html.OpenWith(OUT, "a", "href='javascript:project().confirmAction()'");
            f.Html.OpenWith(OUT, "button", "class=\"safebutton\"");
            f.WriteTo(OUT, "Modernise %S", C.Edition.Work.Title);
            f.Html.Close(OUT, "button");
            f.Html.Close(OUT, "a");
        }
        End(s);
    }
}
