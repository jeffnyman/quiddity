// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Documentation Renderer.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Supervisor;

/// <summary>An entry in a documentation manifest (upstream's <c>cd_manifest_item</c>).</summary>
public sealed class CdManifestItem
{
    public Filename? Source;
    public TextStream Label = null!;
    public TextStream Title = null!;
}

public sealed partial class SupervisorModule
{
    /// <summary>The documentation page being written, if any (upstream's <c>DOCF</c>).</summary>
    internal TextStream? Docf;
}

/// <summary>Upstream's <c>DocumentationRenderer::</c>: rendering compiled documentation as HTML.</summary>
public static class DocumentationRenderer
{
    /// <summary>
    /// Opens one HTML file of the documentation: only one can be open at a time. With no
    /// path, the page goes to standard output. Returns null if the file cannot be
    /// written, in which case no documentation is written there.
    /// </summary>
    public static TextStream? OpenSubpage(SupervisorModule s, Pathname? P, TextStream? leaf)
    {
        var f = s.Foundation;
        if (P is null) return f.StdOut;
        if (s.Docf is not null) InternalErrorException.Raise("nested DC writes", "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w", 14);
        var F = Filenames.In(P, leaf);
        s.Explain(2, "(writing documentation to file %f)\n", F);
        s.Docf = Streams.OpenToFile(s.Foundation, F, TextEncoding.Utf8);
        if (s.Docf is null)
        {
            s.Explain(1, "(note: unable to write file %f)\n", F);
            return null;
        }
        return s.Docf;
    }

    public static void CloseSubpage(SupervisorModule s)
    {
        if (s.Docf is null) InternalErrorException.Raise("no DC page open", "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w", 27);
        if (s.Docf != s.Foundation.StdOut) Streams.Close(s.Docf);
        s.Docf = null;
    }

    /// <summary>
    /// Turns the documentation into a small website: an index page, pages for the
    /// chapters or sections, pages for the examples, and the indexes.
    /// </summary>
    public static void AsHtml(SupervisorModule s, Pathname? P, CompiledDocumentation? cd, TextStream? extras,
        InformProject? proj)
    {
        try
        {
            AsHtmlInner(s, P, cd, extras, proj);
        }
        catch
        {
            s.FlushDocumentationFilesOnError();
            throw;
        }
    }

    private static void AsHtmlInner(SupervisorModule s, Pathname? P, CompiledDocumentation? cd, TextStream? extras,
        InformProject? proj)
    {
        if (cd is null) return;
        var f = s.Foundation;
        DocumentationCompiler.WatchImageUse(s, cd);
        var OUT = OpenSubpage(s, P, cd.ContentsUrlPattern);
        if (OUT is not null)
        {
            MarkdownItem? md = null;
            if (cd.MarkdownContent?.Down?.Down is { Type: Mit.File } first)
            {
                var F = Markdown.GetFilename(first);
                if (Str.Eq(Filenames.GetLeafname(F), cd.ContentsUrlPattern)) md = first;
            }
            if (cd.DuplexContentsPage)
            {
                s.Html.InformPages.Header(OUT, Str.Literal("Contents"), InstalledFiles.JavascriptForStandardPagesIres, null);
                if (!DocumentationCompiler.Scold(OUT, cd)) Manuals.DuplexContentsPage(OUT, cd);
            }
            else
            {
                RenderIndexPage(OUT, cd, md, extras, proj);
            }
            CloseSubpage(s);
        }
        var manifest = new List<CdManifestItem>();
        var vcount = 0;
        for (var vol = cd.MarkdownContent!.Down; vol is not null; vol = vol.Next)
        {
            vcount++;
            var homeUrl = DocumentationCompiler.HomeUrlAtVolumeItem(vol);
            if (Str.Ne(homeUrl, cd.ContentsUrlPattern))
            {
                var VOUT = OpenSubpage(s, P, homeUrl);
                if (VOUT is not null)
                {
                    var volumeTitle = DocumentationCompiler.TitleAtVolumeItem(cd, vol);
                    RenderHeader(s, VOUT, cd.Title, volumeTitle, cd.WithinExtension);
                    f.Html.OpenTag(VOUT, "div");
                    f.Html.OpenWith(VOUT, "p", "class=\"extensionsubheading\"");
                    f.WriteTo(VOUT, "contents");
                    f.Html.Close(VOUT, "p");
                    f.Html.OpenWith(VOUT, "ul", "class=\"extensioncontents\"");
                    RenderTocFrom(s, VOUT, vol, false);
                    CloseSubpage(s);
                    // Upstream goes on writing to the page it has just closed, where its
                    // stream discards what is written; here, that is written nowhere.
                    if (VOUT != f.StdOut) VOUT = null;
                    f.Html.Close(VOUT, "ul");
                    f.Html.Close(VOUT, "div");
                    if (vol.Down is { Type: Mit.File } volFile)
                    {
                        var F = Markdown.GetFilename(volFile);
                        if (Str.Eq(Filenames.GetLeafname(F), homeUrl))
                        {
                            f.Html.Tag(VOUT, "hr");
                            f.Html.OpenWith(VOUT, "p", "class=\"extensionsubheading\"");
                            f.WriteTo(VOUT, "introduction");
                            f.Html.Close(VOUT, "p");
                            f.Html.OpenWith(VOUT, "div", "class=\"markdowncontent\"");
                            RenderExtended(s, VOUT, cd, volFile);
                            f.Html.Close(VOUT, "div");
                        }
                    }
                }
            }
            for (MarkdownItem? prevMd = null, md = vol.Down; md is not null; prevMd = md, md = md.Next)
                if (md.Type == Mit.File)
                {
                    var F = Markdown.GetFilename(md);
                    if (Str.Ne(Filenames.GetLeafname(F), homeUrl))
                    {
                        var item = new CdManifestItem
                        {
                            Source = F,
                            Label = Str.Literal("-"),
                            Title = Str.Literal("-"),
                        };
                        if (md.Down is { Type: Mit.Heading })
                            item.Title = Str.Duplicate(md.Down.Stashed);
                        var mr = new MatchResults();
                        if (Regexp.Match(mr, item.Title, "Chapter (%C+):%c*") ||
                            Regexp.Match(mr, item.Title, "Section (%C+):%c*"))
                            item.Label = Str.Duplicate(mr.Exp[0]);
                        manifest.Add(item);
                        var COUT = OpenSubpage(s, P, Filenames.GetLeafname(F));
                        if (COUT is not null)
                        {
                            RenderChapterPage(s, COUT, cd, prevMd, md, md.Next, vcount);
                            CloseSubpage(s);
                        }
                    }
                }
        }
        foreach (var egc in cd.Examples)
        {
            var EOUT = OpenSubpage(s, P, egc.Url);
            if (EOUT is not null)
            {
                RenderExamplePage(s, EOUT, cd, egc);
                CloseSubpage(s);
            }
        }
        CdVolume? primary = null;
        CdVolume? secondary = null;
        foreach (var vol in cd.Volumes)
        {
            if (primary is null) primary = vol;
            else secondary ??= vol;
        }
        for (var ix = 0; ix < DocumentationCompiler.NoCdIndexes; ix++)
            if (cd.IncludeIndex[ix])
            {
                var IOUT = OpenSubpage(s, P, cd.IndexUrlPattern[ix]);
                if (IOUT is not null)
                {
                    if (cd.DuplexContentsPage)
                    {
                        s.Html.InformPages.Header(IOUT, Str.Literal("Contents"),
                            InstalledFiles.JavascriptForStandardPagesIres, null);
                        Manuals.MidnightBannerForIndexes(IOUT, cd, cd.IndexTitle[ix]);
                    }
                    else
                    {
                        RenderHeader(s, IOUT, cd.Title, cd.IndexTitle[ix], cd.WithinExtension);
                    }
                    switch (ix)
                    {
                        case DocumentationCompiler.GeneralIndex:
                            Indexes.WriteGeneralIndex(IOUT, cd);
                            break;
                        case DocumentationCompiler.NumericalEgIndex:
                            RenderEgIndex(s, IOUT, primary?.VolumeItem);
                            break;
                        case DocumentationCompiler.ThematicEgIndex:
                            RenderEgIndex(s, IOUT, secondary?.VolumeItem);
                            break;
                        case DocumentationCompiler.AlphabeticalEgIndex:
                            Indexes.WriteExampleIndex(IOUT, cd);
                            break;
                    }
                    RenderFooter(s, IOUT);
                    CloseSubpage(s);
                }
            }
        if (Str.Len(cd.XrefsFilePattern) > 0)
        {
            var XF = Filenames.In(P, cd.XrefsFilePattern);
            var XR = Streams.OpenToFile(s.Foundation, XF, TextEncoding.Utf8);
            if (XR is not null)
            {
                MarkdownItem? latestFile = null;
                ListTags(f, XR, cd.MarkdownContent, ref latestFile);
                Streams.Close(XR);
            }
        }
        if (Str.Len(cd.ManifestFilePattern) > 0)
        {
            var MF = Filenames.In(P, cd.ManifestFilePattern);
            var M = Streams.OpenToFile(s.Foundation, MF, TextEncoding.Utf8);
            if (M is not null)
            {
                foreach (var item in manifest)
                    f.WriteTo(M, "%f: %S  %S\n", item.Source, item.Label, item.Title);
                Streams.Close(M);
            }
        }
        foreach (var cdim in cd.Images)
            if (cdim.Used)
            {
                var Q = P;
                if (Str.Len(cdim.Prefix) > 0) Q = Pathnames.Down(Q, cdim.Prefix);
                Pathnames.CreateInFileSystem(s.Foundation, Q);
                var T = Filenames.In(Q, cdim.FinalLeafname);
                BinaryFiles.Copy(f, cdim.Source, T, true);
            }
    }

    public static void RenderEgIndex(SupervisorModule s, TextStream? OUT, MarkdownItem? md)
    {
        MarkdownItem? pendingChapter = null, pendingSection = null;
        if (md is not null) RenderEgIndexR(s, OUT, md, ref pendingChapter, ref pendingSection);
    }

    private static void RenderEgIndexR(SupervisorModule s, TextStream? OUT, MarkdownItem md,
        ref MarkdownItem? pendingChapter, ref MarkdownItem? pendingSection)
    {
        var m = s.Foundation.Markdown;
        if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 1)
        {
            pendingChapter = md;
            pendingSection = null;
        }
        if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 2)
            pendingSection = md;
        if (md.Type == Mit.InformExampleHeading)
        {
            if (pendingChapter is not null)
            {
                m.RenderExtended(OUT, pendingChapter, m.InformFlavoured.Variation());
                pendingChapter = null;
            }
            if (pendingSection is not null)
            {
                m.RenderExtended(OUT, pendingSection, m.InformFlavoured.Variation());
                pendingSection = null;
            }
            m.RenderExtended(OUT, md, m.InformFlavoured.Variation());
        }
        for (var ch = md.Down; ch is not null; ch = ch.Next)
            RenderEgIndexR(s, OUT, ch, ref pendingChapter, ref pendingSection);
    }

    /// <summary>Writes the cross-references file.</summary>
    public static void ListTags(FoundationModule f, TextStream? OUT, MarkdownItem? md, ref MarkdownItem? latestFile)
    {
        if (md!.Type == Mit.File) latestFile = md;
        if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 2)
        {
            var sname = Str.New();
            f.WriteTo(sname, "%S", md.Stashed);
            if (Str.BeginsWith(sname, Str.Literal("Section "))) Str.DeleteNCharacters(sname, 8);
            var N = ListActualTags(f, OUT, md.Down, 1);
            N += ListActualTags(f, OUT, md.Down, 2);
            if (N > 0)
            {
                f.WriteTo(OUT, "_ ");
                var F = Markdown.GetFilename(latestFile);
                Filenames.WriteUnextendedLeafname(OUT, F!);
                f.WriteTo(OUT, " \"");
                for (var i = 0; i < Str.Len(sname); i++)
                {
                    var c = Str.GetAt(sname, i);
                    if (c == ':') break;
                    Streams.PutC(c, OUT);
                }
                f.WriteTo(OUT, "\" \"");
                for (int i = 0, colonCount = 0; i < Str.Len(sname); i++)
                {
                    var c = Str.GetAt(sname, i);
                    if (c == ':' && colonCount++ == 0) Streams.PutC('.', OUT);
                    else Streams.PutC(c, OUT);
                }
                f.WriteTo(OUT, "\"\n");
            }
        }
        for (var ch = md.Down; ch is not null; ch = ch.Next)
            ListTags(f, OUT, ch, ref latestFile);
    }

    public static int ListActualTags(FoundationModule f, TextStream? OUT, MarkdownItem? md, int pass)
    {
        var t = 0;
        for (; md is not null; md = md.Next)
        {
            if (md.Type == Mit.HeadingMarker)
            {
                var phrasal = Str.BeginsWith(md.Stashed, Str.Literal("ph_")) ||
                    Str.BeginsWith(md.Stashed, Str.Literal("phs_"));
                if ((pass == 1 && !phrasal) || (pass == 2 && phrasal))
                {
                    t++;
                    f.WriteTo(OUT, "%S ", md.Stashed);
                }
            }
            if (md.Down is not null) t += ListActualTags(f, OUT, md.Down, pass);
        }
        return t;
    }

    public static void RenderIndexPage(TextStream? OUT, CompiledDocumentation cd, MarkdownItem? md,
        TextStream? extras, InformProject? proj)
    {
        var s = cd.Supervisor;
        var f = s.Foundation;
        RenderHeader(s, OUT, cd.Title, null, cd.WithinExtension);
        if (cd.AssociatedExtension is not null)
        {
            RenderExtensionDetails(OUT, cd, cd.AssociatedExtension, proj);
            f.Html.Tag(OUT, "hr");
        }
        if (!DocumentationCompiler.Scold(OUT, cd))
        {
            if (cd.Empty)
            {
                f.Html.OpenTag(OUT, "p");
                f.Markdown.InformFlavoured.RenderText(OUT, Str.Literal("No documentation is provided."));
                f.Html.Close(OUT, "p");
            }
            else
            {
                if (cd.Volumes.Count == 1)
                {
                    if (LowestH(cd.MarkdownContent!) <= 2)
                    {
                        RenderToc(OUT, cd);
                        f.Html.Tag(OUT, "hr");
                    }
                }
                else
                {
                    f.Html.OpenTag(OUT, "p");
                    f.Markdown.InformFlavoured.RenderText(OUT, Str.Literal("The following manuals are provided:"));
                    f.Html.Close(OUT, "p");
                    f.Html.OpenTag(OUT, "ul");
                    foreach (var vol in cd.Volumes)
                    {
                        f.Html.OpenWith(OUT, "li", "class=\"exco1\"");
                        f.Html.OpenWith(OUT, "a", "style=\"text-decoration: none\" href=\"%S\"", vol.HomeUrl);
                        f.Markdown.InformFlavoured.RenderText(OUT, vol.Title);
                        f.Html.Close(OUT, "a");
                        f.Html.Close(OUT, "li");
                    }
                    RenderTocIndexes(OUT, cd);
                    f.Html.Close(OUT, "ul");
                    f.Html.Tag(OUT, "hr");
                }
                if (md is not null)
                {
                    f.Html.OpenWith(OUT, "div", "class=\"markdowncontent\"");
                    f.Html.OpenTag(OUT, "h3");
                    f.WriteTo(OUT, "Documentation");
                    f.Html.Close(OUT, "h3");
                    RenderExtended(s, OUT, cd, md);
                    f.Html.Close(OUT, "div");
                }
            }
            f.WriteTo(OUT, "%S", extras);
        }
        EnterTheSmallPrint(f, OUT);
        f.WriteTo(OUT, "These documentation pages are first generated when an extension is " +
            "installed, and refreshed each time the project successfully translates.");
        ExitTheSmallPrint(f, OUT);
        RenderFooter(s, OUT);
    }

    private static void EnterTheSmallPrint(FoundationModule f, TextStream? OUT)
    {
        f.Html.Tag(OUT, "hr");
        f.Html.OpenTag(OUT, "p");
        f.Html.OpenTag(OUT, "em");
    }

    private static void ExitTheSmallPrint(FoundationModule f, TextStream? OUT)
    {
        f.Html.Close(OUT, "em");
        f.Html.Close(OUT, "p");
    }

    public static void RenderExamplePage(SupervisorModule s, TextStream? OUT, CompiledDocumentation cd, IfmExample egc)
    {
        var title = Str.New();
        s.Foundation.WriteTo(title, "Example %S", egc.Insignia);
        if (cd.AssociatedExtension is not null || cd.WithinExtension is not null)
            RenderHeader(s, OUT, cd.Title, title, cd.WithinExtension);
        else
            s.Html.InformPages.Header(OUT, title, InstalledFiles.JavascriptForOneExtensionIres, null);
        RenderExample(OUT, cd, egc);
        RenderFooter(s, OUT);
    }

    public static void RenderChapterPage(SupervisorModule s, TextStream? OUT, CompiledDocumentation cd,
        MarkdownItem? prevFile, MarkdownItem fileMarker, MarkdownItem? nextFile, int vcount)
    {
        var f = s.Foundation;
        var title = Str.New();
        FileTitle(f, title, fileMarker);
        if (cd.DuplexContentsPage)
        {
            s.Html.InformPages.Header(OUT, title, InstalledFiles.JavascriptForOneExtensionIres, null);
            Manuals.MidnightSectionTitle(OUT, cd, Markdown.GetFilename(prevFile), title, Markdown.GetFilename(nextFile));
            if (vcount == 1) f.Html.OpenWith(OUT, "div", "class=\"duplexleftpage\"");
            else f.Html.OpenWith(OUT, "div", "class=\"duplexrightpage\"");
        }
        else
        {
            RenderHeader(s, OUT, cd.Title, title, cd.WithinExtension);
        }
        f.Html.OpenWith(OUT, "div", "class=\"markdowncontent\"");
        f.Html.Comment(OUT, Str.Literal("CONTENT BEGINS"));
        PlaceSearchabilityComments(f, OUT, fileMarker, vcount);
        RenderExtended(s, OUT, cd, fileMarker);
        f.Html.Comment(OUT, Str.Literal("CONTENT ENDS"));
        f.Html.Close(OUT, "div");
        EnterTheSmallPrint(f, OUT);
        if (prevFile is not null)
        {
            f.WriteTo(OUT, " &bull; ");
            f.Html.OpenWith(OUT, "a", "href=\"%f\"", Markdown.GetFilename(prevFile));
            FileTitle(f, OUT, prevFile);
            f.Html.Close(OUT, "a");
        }
        if (nextFile is not null)
        {
            f.WriteTo(OUT, " &bull; ");
            f.Html.OpenWith(OUT, "a", "href=\"%f\"", Markdown.GetFilename(nextFile));
            FileTitle(f, OUT, nextFile);
            f.Html.Close(OUT, "a");
        }
        ExitTheSmallPrint(f, OUT);
        if (cd.DuplexContentsPage) f.Html.Close(OUT, "div");
        RenderFooter(s, OUT);
    }

    private static void PlaceSearchabilityComments(FoundationModule f, TextStream? OUT, MarkdownItem fileMarker,
        int vcount)
    {
        var head = fileMarker.Down;
        if (head is { Type: Mit.Heading } && Markdown.GetHeadingLevel(head) == 1)
        {
            if (head.Next is { Type: Mit.Heading } && Markdown.GetHeadingLevel(head.Next) == 2)
                head = head.Next;
        }
        var title = FileTitleAsText(head);
        int cn = 0, sn = 0;
        var mr = new MatchResults();
        if (Regexp.Match(mr, title, "Section (%d+).(%d+): (%c+)"))
        {
            cn = Str.Atoi(mr.Exp[0], 0);
            sn = Str.Atoi(mr.Exp[1], 0);
            title = mr.Exp[2];
        }
        else if (Regexp.Match(mr, title, "Chapter (%d+): (%c+)"))
        {
            cn = Str.Atoi(mr.Exp[0], 0);
            sn = 1;
            title = mr.Exp[1];
        }
        var comm = Str.New();
        f.WriteTo(comm, "SEARCH TITLE \"%S\"", title);
        f.Html.Comment(OUT, comm);
        Str.Clear(comm);
        f.WriteTo(comm, "SEARCH SECTION \"%d.%d\"", cn, sn);
        f.Html.Comment(OUT, comm);
        Str.Clear(comm);
        f.WriteTo(comm, "SEARCH SORT \"%03d-%03d-%03d-%03d\"", vcount, cn, sn, 0);
        f.Html.Comment(OUT, comm);
    }

    public static void FileTitle(FoundationModule f, TextStream? OUT, MarkdownItem fileMarker)
    {
        if (fileMarker.Down is { Type: Mit.Heading })
            f.Markdown.InformFlavoured.RenderText(OUT, fileMarker.Down.Stashed);
        else
            f.WriteTo(OUT, "Preface");
    }

    public static TextStream? FileTitleAsText(MarkdownItem? head)
    {
        if (head is { Type: Mit.Heading }) return head.Stashed;
        return Str.Literal("Preface");
    }

    /// <summary>Begins each page, all of which have the same Javascript and CSS.</summary>
    public static void RenderHeader(SupervisorModule s, TextStream? OUT, TextStream? title, TextStream? ptitle,
        InformExtension? within)
    {
        s.Html.InformPages.Header(OUT, title, InstalledFiles.JavascriptForOneExtensionIres, null);
        ExtensionWebsite.AddHomeBreadcrumb(s, null);
        if (within is not null)
            ExtensionWebsite.AddBreadcrumb(s, within.AsCopy.Edition.Work.Title, Str.Literal("../index.html"));
        ExtensionWebsite.AddBreadcrumb(s, title, Str.Literal("index.html"));
        if (Str.Len(ptitle) > 0) ExtensionWebsite.AddBreadcrumb(s, ptitle, null);
        ExtensionWebsite.TitlingAndNavigation(s, OUT, Str.Literal("Documentation provided by the extension author"));
    }

    public static void RenderFooter(SupervisorModule s, TextStream? OUT) => s.Html.InformPages.Footer(OUT);

    /// <summary>The details at the top of the index page, which assume the documentation comes from an extension.</summary>
    public static void RenderExtensionDetails(TextStream? OUT, CompiledDocumentation cd, InformExtension E,
        InformProject? proj)
    {
        var s = cd.Supervisor;
        var f = s.Foundation;
        var edition = E.AsCopy.Edition;
        var work = edition.Work;
        f.Html.OpenWith(OUT, "p", "class=\"extensionsubheading\"");
        f.WriteTo(OUT, "about this extension");
        f.Html.Close(OUT, "p");
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "This is ");
        Works.WriteToHtmlFile(f, OUT, work, true);
        var V = E.AsCopy.Edition.Version;
        if (VersionNumbers.IsNull(V)) f.WriteTo(OUT, ", which gives no version number");
        else f.WriteTo(OUT, ", version %v", V);
        f.WriteTo(OUT, ".");
        if (Str.Len(E.ExtraCreditAsLexed) > 0)
        {
            f.WriteTo(OUT, " &quot;");
            f.Markdown.InformFlavoured.RenderText(OUT, E.ExtraCreditAsLexed);
            f.WriteTo(OUT, " &quot;");
        }
        if (Str.Len(E.RubricAsLexed) > 0)
            f.WriteTo(OUT, " The author gives this summary description:");
        f.Html.Close(OUT, "p");
        if (Str.Len(E.RubricAsLexed) > 0)
        {
            f.Html.OpenTag(OUT, "blockquote");
            f.Html.OpenTag(OUT, "em");
            f.Markdown.InformFlavoured.RenderText(OUT, E.RubricAsLexed);
            f.Html.Close(OUT, "em");
            f.Html.Close(OUT, "blockquote");
        }
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "This page is for Inform authors wanting to use the extension.");
        if (!cd.CompiledFromExtensionScrap)
        {
            f.WriteTo(OUT, " If you want to maintain or modify it, you can also ");
            f.Html.OpenWith(OUT, "a", "href=\"metadata.html\" class=\"registrycontentslink\"");
            f.WriteTo(OUT, "see technical metadata in JSON format");
            f.Html.Close(OUT, "a");
            if (proj is not null && cd.Cases.Count > 0)
            {
                f.WriteTo(OUT, ", or ");
                f.Html.OpenWith(OUT, "a", "href=\"testing.html\" class=\"registrycontentslink\"");
                f.WriteTo(OUT, "run its %d test case(s)", cd.Cases.Count);
                f.Html.Close(OUT, "a");
            }
            var kc = 0;
            var L = new List<InbuildNest>();
            var N = Extensions.MaterialsNest(E);
            L.Add(N!);
            foreach (var req in E.Kits)
            {
                var K = Kits.FindByName(s, req.Work.RawTitle, L, null);
                if (K is not null)
                {
                    if (kc++ == 0) f.WriteTo(OUT, ", or look at the Inter code it contains, in ");
                    else f.WriteTo(OUT, " or ");
                    f.Html.OpenWith(OUT, "a", "href=\"%S/index.html\" class=\"registrycontentslink\"",
                        K.AsCopy.Edition.Work.Title);
                    f.WriteTo(OUT, "%S", K.AsCopy.Edition.Work.Title);
                    f.Html.Close(OUT, "a");
                }
            }
            f.WriteTo(OUT, ".");
        }
        f.Html.Close(OUT, "p");
        var C = E.AsCopy.Edition.Compatibility;
        if (Str.Len(C.ParsedFrom) > 0)
        {
            f.Html.OpenWith(OUT, "p", "class=\"extensionsubheading\"");
            f.WriteTo(OUT, "compatibility");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "The extension says that it is &quot;");
            var proviso = Str.New();
            f.WriteTo(proviso, "%S", C.ParsedFrom);
            if (Str.GetFirstChar(proviso) == '(' && Str.GetLastChar(proviso) == ')')
            {
                Str.DeleteFirstCharacter(proviso);
                Str.DeleteLastCharacter(proviso);
            }
            f.Markdown.InformFlavoured.RenderText(OUT, proviso);
            f.WriteTo(OUT, "&quot;. It can be used only if the choices you made on the Settings ");
            f.WriteTo(OUT, "panel for your project match this.");
            f.Html.Close(OUT, "p");
        }
    }

    /// <summary>The table of contents, showing chapters, sections and examples hierarchically.</summary>
    public static void RenderToc(TextStream? OUT, CompiledDocumentation cd)
    {
        var s = cd.Supervisor;
        var f = s.Foundation;
        f.Html.OpenTag(OUT, "div");
        f.Html.OpenWith(OUT, "p", "class=\"extensionsubheading\"");
        f.WriteTo(OUT, "contents");
        f.Html.Close(OUT, "p");
        f.Html.OpenWith(OUT, "ul", "class=\"extensioncontents\"");
        var includeExamples = !cd.IncludeIndex[DocumentationCompiler.NumericalEgIndex];
        if (cd.Volumes.Count > 1)
        {
            for (var vol = cd.MarkdownContent!.Down; vol is not null; vol = vol.Next)
            {
                f.Html.OpenWith(OUT, "li", "class=\"exco0\"");
                f.Html.OpenTag(OUT, "b");
                f.WriteTo(OUT, "%S", vol.Stashed);
                f.Html.Close(OUT, "b");
                f.Html.OpenWith(OUT, "ul", "class=\"extensioncontents\"");
                RenderTocFrom(s, OUT, vol, includeExamples);
                f.Html.Close(OUT, "ul");
                f.Html.Close(OUT, "li");
            }
        }
        else
        {
            RenderTocFrom(s, OUT, cd.MarkdownContent!, includeExamples);
        }
        RenderTocIndexes(OUT, cd);
        f.Html.Close(OUT, "ul");
        f.Html.Close(OUT, "div");
    }

    public static void RenderTocIndexes(TextStream? OUT, CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        for (var ix = 0; ix < DocumentationCompiler.NoCdIndexes; ix++)
            if (cd.IncludeIndex[ix])
            {
                f.Html.OpenWith(OUT, "li", "class=\"exco1\"");
                f.Html.OpenTag(OUT, "b");
                f.Html.OpenWith(OUT, "a", "style=\"text-decoration: none\" href=\"%S\"", cd.IndexUrlPattern[ix]);
                f.WriteTo(OUT, "%S", cd.IndexTitle[ix]);
                f.Html.Close(OUT, "a");
                f.Html.Close(OUT, "b");
                f.Html.Close(OUT, "li");
            }
    }

    public static void LinkTo(FoundationModule f, TextStream? OUT, MarkdownItem md)
    {
        if (md.Type != Mit.Heading) InternalErrorException.Raise("not a heading", "inbuild/supervisor-module/Chapter 7/Documentation Renderer.w", 623);
        var ch = MarkdownVariations.UrlForHeading(md);
        f.Html.OpenWith(OUT, "a", "style=\"text-decoration: none\" href=%S", ch);
    }

    public static int LowestH(MarkdownItem md)
    {
        var L = 10;
        if (md.Type == Mit.Heading) L = Markdown.GetHeadingLevel(md);
        for (var ch = md.Down; ch is not null; ch = ch.Next)
            if (LowestH(ch) < L)
                L = LowestH(ch);
        return L;
    }

    public static void RenderTocFrom(SupervisorModule s, TextStream? OUT, MarkdownItem md, bool includeExamples)
    {
        var minL = LowestH(md);
        RenderTocR(s, OUT, md, 0, minL, includeExamples);
    }

    private static void RenderTocR(SupervisorModule s, TextStream? OUT, MarkdownItem md, int L, int minL,
        bool includeExamples)
    {
        var f = s.Foundation;
        var adjustment = 0;
        if (minL == 2) adjustment = 1;
        if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) <= 2)
        {
            f.Html.OpenWith(OUT, "li", "class=\"exco%d\"", Markdown.GetHeadingLevel(md) - adjustment);
            f.Html.BeginSpan(OUT, Str.Literal("indexblack"));
            f.Html.OpenTag(OUT, "b");
            LinkTo(f, OUT, md);
            for (var ch = md.Down; ch is not null; ch = ch.Next)
                RenderExtended(s, OUT, null, ch);
            f.Html.Close(OUT, "a");
            f.Html.Close(OUT, "b");
            f.Html.EndSpan(OUT);
            f.Html.Close(OUT, "li");
            f.WriteTo(OUT, "\n");
        }
        if (md.Type == Mit.InformExampleHeading && includeExamples)
        {
            f.Html.OpenWith(OUT, "li", "class=\"exco%d\"", L - adjustment);
            var E = (IfmExample)md.UserState!;
            var link = Str.New();
            f.WriteTo(link, "style=\"text-decoration: none\" href=\"%S#eg%S\"", E.Url, E.Insignia);
            f.Html.BeginSpan(OUT, Str.Literal("indexblack"));
            f.Html.OpenWith(OUT, "a", "%S", link);
            f.WriteTo(OUT, "Example %S &mdash; ", E.Insignia);
            f.Markdown.InformFlavoured.RenderText(OUT, E.Name);
            f.Html.Close(OUT, "a");
            f.Html.EndSpan(OUT);
            f.Html.Close(OUT, "li");
            f.WriteTo(OUT, "\n");
        }
        for (var ch = md.Down; ch is not null; ch = ch.Next)
            RenderTocR(s, OUT, ch, L + 1, minL, includeExamples);
    }

    public static void RenderExample(TextStream? OUT, CompiledDocumentation cd, IfmExample egc)
    {
        var s = cd.Supervisor;
        var f = s.Foundation;
        var altEN = egc.Header;
        if (altEN is null)
        {
            f.WriteTo(OUT, "Example %d is missing", egc.Number);
            return;
        }
        var E = (IfmExample)altEN.UserState!;
        f.Html.OpenWith(OUT, "div", "class=\"markdowncontent\"");
        f.Markdown.InformFlavoured.RenderExampleHeading(OUT, E, null);
        f.Html.Comment(OUT, Str.Literal("CONTENT BEGINS"));

        // Place example searchability comments:
        var en = 0;
        var mr = new MatchResults();
        if (Regexp.Match(mr, egc.Insignia, "%d+")) en = Str.Atoi(egc.Insignia, 0);
        var comm = Str.New();
        f.WriteTo(comm, "SEARCH TITLE \"%S\"", egc.Name);
        f.Html.Comment(OUT, comm);
        Str.Clear(comm);
        f.WriteTo(comm, "SEARCH SECTION \"Example %S\"", egc.Insignia);
        f.Html.Comment(OUT, comm);
        Str.Clear(comm);
        f.WriteTo(comm, "SEARCH SORT \"%03d-%03d-%03d-%03d\"", 3, en, 0, 0);
        f.Html.Comment(OUT, comm);

        // Upstream's example start and end comments, written in the days of indoc to
        // show where inlined examples began, are now never written.
        var passageNode = altEN.Down;
        while (passageNode is not null)
        {
            RenderExtended(s, OUT, cd, passageNode);
            passageNode = passageNode.Next;
        }
        f.Html.Comment(OUT, Str.Literal("CONTENT ENDS"));
        f.Html.Close(OUT, "div");
        EnterTheSmallPrint(f, OUT);
        var origin = egc.Cue?.Down;
        while (origin is not null && origin.Type == Mit.HeadingMarker) origin = origin.Next;
        if (origin is not null)
        {
            f.WriteTo(OUT, "This example is drawn from ");
            LinkTo(f, OUT, egc.Cue!);
            RenderExtended(s, OUT, cd, origin);
            f.Html.Close(OUT, "a");
        }
        ExitTheSmallPrint(f, OUT);
    }

    public static void RenderExtended(SupervisorModule s, TextStream? OUT, CompiledDocumentation? cd, MarkdownItem? md)
    {
        var m = s.Foundation.Markdown;
        if (cd is not null && cd.CompiledFromExtensionScrap)
            m.RenderBodiedExtended(OUT, md, m.InformFlavoured.Variation());
        else
            m.RenderExtended(OUT, md, m.InformFlavoured.Variation());
    }
}
