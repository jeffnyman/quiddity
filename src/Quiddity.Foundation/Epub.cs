// Ported from inweb, foundation module: Chapter 5/Epub Ebooks.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>A DCMI ("Dublin Core") key-value pair of bibliographic data (upstream's <c>ebook_datum</c>).</summary>
public sealed class EbookDatum(TextStream key, TextStream value)
{
    public TextStream Key { get; } = key;

    public TextStream Value { get; } = value;
}

/// <summary>A volume of an ebook, a series of chapters (upstream's <c>ebook_volume</c>).</summary>
public sealed class EbookVolume(TextStream volumeTitle, EbookPage volumeStarts)
{
    public TextStream VolumeTitle { get; } = volumeTitle;

    /// <summary>The page on which the volume starts.</summary>
    public EbookPage VolumeStarts { get; } = volumeStarts;

    /// <summary>The CSS file to be included, if any.</summary>
    public Filename? CssFile { get; set; }
}

/// <summary>A chapter of an ebook, a series of pages (upstream's <c>ebook_chapter</c>).</summary>
public sealed class EbookChapter(TextStream chapterTitle, EbookVolume? inVolume, EbookPage chapterStarts, TextStream startUrl)
{
    public TextStream ChapterTitle { get; } = chapterTitle;

    public EbookVolume? InVolume { get; } = inVolume;

    public EbookPage ChapterStarts { get; } = chapterStarts;

    /// <summary>Navigable points within the chapter, if there are several.</summary>
    public List<EbookMark> Marks { get; } = [];

    public TextStream StartUrl { get; } = startUrl;
}

/// <summary>A page of an ebook: essentially one HTML file (upstream's <c>ebook_page</c>).</summary>
public sealed class EbookPage(Filename relativeUrl, TextStream pageTitle, TextStream pageType, TextStream pageId)
{
    public TextStream PageTitle { get; } = pageTitle;

    public TextStream PageType { get; } = pageType;

    public TextStream PageId { get; } = pageId;

    /// <summary>The eventual URL of this page within the ebook.</summary>
    public Filename RelativeUrl { get; } = relativeUrl;

    public EbookVolume? InVolume { get; set; }

    public EbookChapter? InChapter { get; set; }

    /// <summary>Whether the page has been written to the navigation tree yet.</summary>
    public bool NavEntryWritten { get; set; }
}

/// <summary>A navigable point within a chapter (upstream's <c>ebook_mark</c>).</summary>
public sealed class EbookMark(TextStream markText, TextStream markUrl)
{
    public TextStream MarkText { get; } = markText;

    public TextStream MarkUrl { get; } = markUrl;
}

/// <summary>An image in an ebook (upstream's <c>ebook_image</c>).</summary>
public sealed class EbookImage(TextStream imageId, Filename relativeUrl)
{
    public TextStream ImageId { get; } = imageId;

    /// <summary>The eventual URL of this image within the ebook.</summary>
    public Filename RelativeUrl { get; } = relativeUrl;
}

/// <summary>
/// An ePub ebook under construction (upstream's <c>ebook</c>): a series of volumes,
/// each a series of chapters, with the content being a series of pages (HTML files)
/// and some images.
/// </summary>
public sealed class Ebook(string prefix)
{
    /// <summary>DCMI-standard bibliographic data, in the order attached.</summary>
    public List<EbookDatum> Metadata { get; } = [];

    /// <summary>
    /// Applied to the page leafnames to make page IDs. As upstream, it is used as
    /// a format string.
    /// </summary>
    public string Prefix { get; } = prefix;

    /// <summary>A CSS file to be used for all volumes, if any.</summary>
    public Filename? CssFileThroughout { get; set; }

    /// <summary>The <c>*.epub</c> file to be made.</summary>
    public Filename? EventualEpub { get; set; }

    /// <summary>The directory to put the ingredients into.</summary>
    public Pathname? Holder { get; set; }

    /// <summary>The subdirectory, which has to be called <c>OEBPS</c>.</summary>
    public Pathname? OebpsPath { get; set; }

    public List<EbookVolume> Volumes { get; } = [];

    /// <summary>The volume to which chapters are now being added.</summary>
    public EbookVolume? CurrentVolume { get; set; }

    public List<EbookChapter> Chapters { get; } = [];

    /// <summary>The chapter to which pages are now being added.</summary>
    public EbookChapter? CurrentChapter { get; set; }

    public List<EbookPage> Pages { get; } = [];

    public List<EbookImage> Images { get; } = [];
}

/// <summary>
/// Wrapping up sets of HTML files into ePub ebooks (upstream's <c>Epub::</c>). The
/// HTML pages must themselves be XHTML compliant; this sorts out the directory
/// structure and the indexing and contents files.
/// </summary>
public sealed class Epub(FoundationModule f)
{
    // ------------------------------------------------------------------------
    // Creation

    public Ebook New(TextStream? title, string prefix)
    {
        var b = new Ebook(prefix);
        AttachMetadata(b, "title", title);
        return b;
    }

    public static void UseCssThroughout(Ebook b, Filename? file) => b.CssFileThroughout = file;

    public static void UseCss(EbookVolume v, Filename? file) => v.CssFile = file;

    public static TextStream AttachMetadata(Ebook b, string key, TextStream? value)
    {
        foreach (var d in b.Metadata)
            if (Str.EqWideString(d.Key, key))
            {
                Str.Copy(d.Value, value);
                return d.Value;
            }
        var datum = new EbookDatum(Str.NewFromWideString(key), Str.Duplicate(value));
        b.Metadata.Add(datum);
        return datum.Value;
    }

    public static TextStream? GetMetadata(Ebook b, string key)
    {
        foreach (var d in b.Metadata)
            if (Str.EqWideString(d.Key, key))
                return d.Value;
        return null;
    }

    public static TextStream EnsureMetadata(Ebook b, string key) =>
        GetMetadata(b, key) ?? AttachMetadata(b, key, null);

    public EbookPage NotePage(Ebook b, Filename file, TextStream? title, TextStream? type)
    {
        var pageId = Str.New();
        f.WriteTo(pageId, b.Prefix);
        Filenames.WriteUnextendedLeafname(pageId, file);
        for (var i = 0; i < Str.Len(pageId); i++)
        {
            var c = Str.GetAt(pageId, i);
            if (c is '-' or ' ') Str.PutAt(pageId, i, '_');
        }
        var p = new EbookPage(file, Str.Duplicate(title), Str.Duplicate(type), pageId)
        {
            InVolume = b.CurrentVolume,
            InChapter = b.CurrentChapter,
        };
        b.Pages.Add(p);
        return p;
    }

    public static void NoteImage(Ebook b, Filename file)
    {
        var imageId = Str.New();
        Filenames.WriteUnextendedLeafname(imageId, file);
        b.Images.Add(new EbookImage(imageId, file));
    }

    public static EbookVolume StartsVolume(Ebook b, EbookPage p, TextStream? title)
    {
        var v = new EbookVolume(Str.Duplicate(title), p);
        p.InVolume = v;
        b.CurrentVolume = v;
        b.Volumes.Add(v);
        return v;
    }

    public static EbookChapter StartsChapter(Ebook b, EbookPage p, TextStream? title, TextStream? url)
    {
        var c = new EbookChapter(Str.Duplicate(title), b.CurrentVolume, p, Str.Duplicate(url));
        b.Chapters.Add(c);
        b.CurrentChapter = c;
        p.InChapter = c;
        return c;
    }

    public static void SetMarkInChapter(EbookChapter c, TextStream? text, TextStream? url) =>
        c.Marks.Add(new EbookMark(Str.Duplicate(text), Str.Duplicate(url)));

    // ------------------------------------------------------------------------
    // Construction

    /// <summary>
    /// Creates the directory structure in <paramref name="p"/>, returning the
    /// <c>OEBPS</c> directory into which the pages should be written, or null if
    /// a directory could not be made. A cover image must also be noted separately.
    /// </summary>
    public Pathname? BeginConstruction(Ebook b, Pathname p, Filename? coverImage)
    {
        if (!Pathnames.CreateInFileSystem(f, p)) return null;

        var temp = Str.New();
        f.WriteTo(temp, "%S.epub", GetMetadata(b, "title"));
        b.EventualEpub = Filenames.In(p, temp);

        var holder = Pathnames.Down(p, Str.Literal("ePub"));
        if (!Pathnames.CreateInFileSystem(f, holder)) return null;
        b.Holder = holder;

        WriteMimetypeFile(holder);
        if (!WriteMetaInfDirectory(holder)) return null;
        var oebps = Pathnames.Down(holder, Str.Literal("OEBPS"));
        if (!Pathnames.CreateInFileSystem(f, oebps)) return null;
        if (coverImage is not null) MakeCoverImagePage(b, oebps, coverImage);
        b.OebpsPath = oebps;
        return oebps;
    }

    private void WriteMimetypeFile(Pathname holder)
    {
        var mimetype = Filenames.In(holder, Str.Literal("mimetype"));
        var output = Streams.OpenToFile(f, mimetype, TextEncoding.IsoLatin1);
        if (output is null) f.Errors.FatalWithFile("unable to open mimetype file for output: %f", mimetype);
        f.WriteTo(output, "application/epub+zip"); // EPUB requires there be no newline here
        Streams.Close(output);
    }

    private bool WriteMetaInfDirectory(Pathname holder)
    {
        var metaInf = Pathnames.Down(holder, Str.Literal("META-INF"));
        if (!Pathnames.CreateInFileSystem(f, metaInf)) return false;
        var container = Filenames.In(metaInf, Str.Literal("container.xml"));
        var output = Streams.OpenToFile(f, container, TextEncoding.IsoLatin1);
        if (output is null) f.Errors.FatalWithFile("unable to open container file for output: %f", container);
        f.WriteTo(output, "<?xml version=\"1.0\"?>\n");
        f.WriteTo(output, "<container version=\"1.0\" xmlns=\"urn:oasis:names:tc:opendocument:xmlns:container\">\n");
        Streams.Indent(output);
        f.WriteTo(output, "<rootfiles>\n");
        Streams.Indent(output);
        f.WriteTo(output, "<rootfile full-path=\"OEBPS/content.opf\" media-type=\"application/oebps-package+xml\" />\n");
        Streams.Outdent(output);
        f.WriteTo(output, "</rootfiles>\n");
        Streams.Outdent(output);
        f.WriteTo(output, "</container>\n");
        Streams.Close(output);
        return true;
    }

    /// <summary>
    /// EPUB 2 has no standard way to define cover images; this works with iTunes 9.1
    /// and later, and therefore on Apple devices.
    /// </summary>
    private void MakeCoverImagePage(Ebook b, Pathname oebps, Filename coverImage)
    {
        var cover = Filenames.In(oebps, Str.Literal("cover.html"));
        var output = Streams.OpenToFile(f, cover, TextEncoding.IsoLatin1);
        if (output is null) f.Errors.FatalWithFile("unable to open cover file for output: %f", cover);

        NotePage(b, cover, Str.Literal("Cover"), Str.Literal("cover"));

        var html = f.Html;
        Html.DeclareAsHtml(output, true);
        html.BeginHead(output, null);
        html.Open(output, "title");
        f.WriteTo(output, "Cover");
        html.Close(output, "title");
        html.OpenWith(output, "style", "type=\"text/css\"");
        f.WriteTo(output, "img { max-width: 100%%; }\n");
        html.Close(output, "style");
        html.EndHead(output);
        html.BeginBody(output, null);
        html.OpenWith(output, "div", "id=\"cover-image\"");
        html.TagWith(output, "img", "src=\"%/f\" alt=\"%S\"", coverImage, GetMetadata(b, "title"));
        f.WriteTo(output, "\n");
        html.Close(output, "div");
        html.EndBody(output);
        html.Completed(output);
        Streams.Close(output);
    }

    /// <summary>Writes the OPF and NCX files, then zips up the book with two shell commands.</summary>
    public void EndConstruction(Ebook b)
    {
        AttachDefaultMetadata(b);
        WriteOpfFile(b);
        WriteNcxFile(b);
        foreach (var command in ZipCommands(b)) f.Shell.Run(command);
    }

    private void AttachDefaultMetadata(Ebook b)
    {
        var datestamp = EnsureMetadata(b, "date");
        if (Str.Len(datestamp) == 0)
        {
            var present = f.Time.Present;
            f.WriteTo(datestamp, "%04d-%02d-%02d", present.Year, present.Month, present.Day);
        }

        var temp = Str.New();
        f.WriteTo(temp, "urn:www.inform7.com:");
        var identifier = EnsureMetadata(b, "identifier");
        if (Str.Len(identifier) == 0)
            f.WriteTo(temp, "%S", GetMetadata(b, "title"));
        else
            f.WriteTo(temp, "%S", identifier);
        Str.Copy(identifier, temp);

        var lang = EnsureMetadata(b, "language");
        if (Str.Len(lang) == 0) f.WriteTo(lang, "en-UK");
    }

    private void WriteOpfFile(Ebook b)
    {
        var content = Filenames.In(b.OebpsPath, Str.Literal("content.opf"));
        var output = Streams.OpenToFile(f, content, TextEncoding.Utf8);
        if (output is null) f.Errors.FatalWithFile("unable to open content file for output: %f", content);

        f.WriteTo(output, "<?xml version='1.0' encoding='utf-8'?>\n");
        f.WriteTo(output, "<package xmlns=\"http://www.idpf.org/2007/opf\"\n");
        f.WriteTo(output, "xmlns:dc=\"http://purl.org/dc/elements/1.1/\"\n");
        f.WriteTo(output, "unique-identifier=\"bookid\" version=\"2.0\">\n");
        Streams.Indent(output);

        // The metadata conforms to the Dublin Core Metadata Initiative.
        f.WriteTo(output, "<metadata>\n");
        Streams.Indent(output);
        foreach (var d in b.Metadata)
        {
            f.WriteTo(output, "<dc:%S", d.Key);
            if (Str.EqWideString(d.Key, "identifier")) f.WriteTo(output, " id=\"bookid\"");
            f.WriteTo(output, ">");
            f.WriteTo(output, "%S</dc:%S>\n", d.Value, d.Key);
        }
        f.WriteTo(output, "<meta name=\"cover\" content=\"cover-image\" />\n");
        Streams.Outdent(output);
        f.WriteTo(output, "</metadata>\n");

        f.WriteTo(output, "<manifest>\n");
        Streams.Indent(output);
        f.WriteTo(output, "<item id=\"ncx\" href=\"toc.ncx\" media-type=\"application/x-dtbncx+xml\"/>\n");
        var cssc = 1;
        if (b.CssFileThroughout is not null)
            f.WriteTo(output, "<item id=\"css%d\" href=\"%S\" media-type=\"text/css\"/>\n",
                cssc++, Filenames.GetLeafname(b.CssFileThroughout));
        foreach (var v in b.Volumes)
            if (v.CssFile is not null)
                f.WriteTo(output, "<item id=\"css%d\" href=\"%S\" media-type=\"text/css\"/>\n",
                    cssc++, Filenames.GetLeafname(v.CssFile));
        foreach (var p in b.Pages)
            f.WriteTo(output, "<item id=\"%S\" href=\"%S\" media-type=\"application/xhtml+xml\"/>\n",
                p.PageId, Filenames.GetLeafname(p.RelativeUrl));
        foreach (var i in b.Images)
        {
            var imageType = "";
            switch (Filenames.GuessFormat(i.RelativeUrl))
            {
                case FileFormat.Png: imageType = "png"; break;
                case FileFormat.Jpeg: imageType = "jpeg"; break;
                case FileFormat.Svg: imageType = "svg"; break;
                case FileFormat.Gif: imageType = "gif"; break;
                default: f.Errors.Nowhere("image not .gif, .png, .jpg or .svg"); break;
            }
            f.WriteTo(output, "<item id=\"%S\" href=\"%/f\" media-type=\"image/%s\"/>\n",
                i.ImageId, i.RelativeUrl, imageType);
        }
        Streams.Outdent(output);
        f.WriteTo(output, "</manifest>\n");

        f.WriteTo(output, "<spine toc=\"ncx\">\n");
        Streams.Indent(output);
        foreach (var p in b.Pages)
        {
            f.WriteTo(output, "<itemref idref=\"%S\"", p.PageId);
            if (Str.Len(p.PageType) > 0) f.WriteTo(output, " linear=\"no\"");
            f.WriteTo(output, "/>\n");
        }
        Streams.Outdent(output);
        f.WriteTo(output, "</spine>\n");

        f.WriteTo(output, "<guide>\n");
        Streams.Indent(output);
        foreach (var p in b.Pages)
            if (Str.Len(p.PageType) > 0)
                f.WriteTo(output, "<reference href=\"%S\" type=\"%S\" title=\"%S\"/>\n",
                    Filenames.GetLeafname(p.RelativeUrl), p.PageType, p.PageTitle);
        Streams.Outdent(output);
        f.WriteTo(output, "</guide>\n");

        Streams.Outdent(output);
        f.WriteTo(output, "</package>\n");
        Streams.Close(output);
    }

    /// <summary>
    /// The NCX duplicates some of what is in the OPF file, for historical reasons:
    /// it is left over from a standard used by book-readers for the visually impaired.
    /// </summary>
    private void WriteNcxFile(Ebook b)
    {
        var toc = Filenames.In(b.OebpsPath, Str.Literal("toc.ncx"));
        var output = Streams.OpenToFile(f, toc, TextEncoding.Utf8);
        if (output is null) f.Errors.FatalWithFile("unable to open ncx file for output: %f", toc);

        f.WriteTo(output, "<?xml version='1.0' encoding='utf-8'?>\n");
        f.WriteTo(output, "<!DOCTYPE ncx PUBLIC \"-//NISO//DTD ncx 2005-1//EN\"\n");
        f.WriteTo(output, "\t\"http://www.daisy.org/z3986/2005/ncx-2005-1.dtd\">\n");
        f.WriteTo(output, "<ncx xmlns=\"http://www.daisy.org/z3986/2005/ncx/\" version=\"2005-1\">\n");

        var depth = 1; // there are surely at least sections
        if (b.Chapters.Count > 0) depth = 2;
        if (b.Volumes.Count > 0) depth = 3;

        f.WriteTo(output, "<head>\n");
        Streams.Indent(output);
        f.WriteTo(output, "<meta name=\"dtb:uid\" content=\"%S\"/>\n", GetMetadata(b, "identifier"));
        f.WriteTo(output, "<meta name=\"dtb:depth\" content=\"%d\"/>\n", depth);
        f.WriteTo(output, "<meta name=\"dtb:totalPageCount\" content=\"0\"/>\n");
        f.WriteTo(output, "<meta name=\"dtb:maxPageNumber\" content=\"0\"/>\n");
        Streams.Outdent(output);
        f.WriteTo(output, "</head>\n");
        f.WriteTo(output, "<docTitle>\n");
        Streams.Indent(output);
        f.WriteTo(output, "<text>%S</text>\n", GetMetadata(b, "title"));
        Streams.Outdent(output);
        f.WriteTo(output, "</docTitle>\n");

        WriteNavigationMap(b, output);
        f.WriteTo(output, "</ncx>\n");
        Streams.Close(output);
    }

    private void WriteNavigationMap(Ebook b, TextStream? output)
    {
        f.WriteTo(output, "<navMap>\n");
        Streams.Indent(output);
        var navpointCount = 1;
        var navmapDepth = 1;

        void BeginNavPoint()
        {
            f.WriteTo(output, "<navPoint id=\"navpoint-%d\" playOrder=\"%d\">\n", navpointCount, navpointCount);
            navpointCount++;
            navmapDepth++;
            Streams.Indent(output);
        }

        void EndNavPoint()
        {
            navmapDepth--;
            if (navmapDepth < 1) throw new InternalErrorException("navMap numbering awry");
            Streams.Outdent(output);
            f.WriteTo(output, "</navPoint>\n");
        }

        void IncludeNonSectionPages(int phase)
        {
            foreach (var p in b.Pages)
            {
                var inPhase = 1;
                if (Str.EqWideString(p.PageId, "cover") || Str.EqWideString(p.PageId, "index"))
                    inPhase = 0;
                if (inPhase == phase && !p.NavEntryWritten)
                {
                    BeginNavPoint();
                    f.WriteTo(output, "<navLabel><text>%S</text></navLabel> <content src=\"%S\"/>\n",
                        p.PageTitle, Filenames.GetLeafname(p.RelativeUrl));
                    EndNavPoint();
                }
            }
        }

        IncludeNonSectionPages(0);
        foreach (var v in b.Volumes)
        {
            BeginNavPoint();
            f.WriteTo(output, "<navLabel><text>%S</text></navLabel>", v.VolumeTitle);
            f.WriteTo(output, "<content src=\"%S\"/>\n", Filenames.GetLeafname(v.VolumeStarts.RelativeUrl));
            foreach (var c in b.Chapters)
            {
                if (c.InVolume != v) continue;
                BeginNavPoint();
                f.WriteTo(output, "<navLabel><text>%S</text></navLabel>", c.ChapterTitle);
                f.WriteTo(output, "<content src=\"%S\"/>\n", c.StartUrl);
                // Upstream tests whether the chapter's list of marks exists, which it
                // always does, so the marks are listed (perhaps none) and the sections
                // in the chapter never are.
                foreach (var m in c.Marks)
                {
                    BeginNavPoint();
                    f.WriteTo(output, "<navLabel><text>%S</text></navLabel>", m.MarkText);
                    f.WriteTo(output, "<content src=\"%S\"/>\n", m.MarkUrl);
                    EndNavPoint();
                }
                foreach (var p in b.Pages)
                    if (p.InChapter == c)
                        p.NavEntryWritten = true;
                EndNavPoint();
            }
            EndNavPoint();
        }
        IncludeNonSectionPages(1);
        Streams.Outdent(output);
        f.WriteTo(output, "</navMap>\n");
        if (navmapDepth != 1) throw new InternalErrorException("navMap numbering unbalanced");
    }

    /// <summary>
    /// The two shell commands which zip the book: the <c>mimetype</c> file first and
    /// uncompressed, as EPUB requires, then everything else. They are run from the
    /// holder directory.
    /// </summary>
    public static TextStream[] ZipCommands(Ebook b)
    {
        var up = Pathnames.FromText(Str.Literal(".."));
        var ePubRelative = Filenames.In(up, Filenames.GetLeafname(b.EventualEpub));
        return [ZipCommand(b, "; zip -0Xq ", ePubRelative, " mimetype"), ZipCommand(b, "; zip -Xr9Dq ", ePubRelative, " *")];
    }

    private static TextStream ZipCommand(Ebook b, string zip, Filename ePubRelative, string what)
    {
        var command = Str.New();
        Shell.Plain(command, "cd ");
        Shell.QuotePath(command, b.Holder);
        Shell.Plain(command, zip);
        Shell.QuoteFile(command, ePubRelative);
        Shell.Plain(command, what);
        return command;
    }
}
