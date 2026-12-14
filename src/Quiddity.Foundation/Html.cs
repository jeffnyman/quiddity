// Ported from inweb, foundation module: Chapter 5/HTML.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// The state attached to a stream declared as HTML, so that its tags can be audited
/// (upstream's <c>HTML_file_state</c>). Held in <see cref="TextStream.HtmlFileState"/>.
/// </summary>
public sealed class HtmlFileState
{
    /// <summary>Whether this is strict XHTML, for use in ebooks.</summary>
    public bool XhtmlFlag { get; init; }

    /// <summary>The tags currently open, innermost on top.</summary>
    public Stack<HtmlTag> TagStack { get; } = new();

    public int CssIncluded { get; set; }

    public int JsIncluded { get; set; }
}

/// <summary>An open HTML tag, with where it was opened from (upstream's <c>HTML_tag</c>).</summary>
public sealed class HtmlTag
{
    public required string TagName { get; init; }

    public int TagXref { get; init; }

    public string FromFilename { get; init; } = "";

    public int FromLine { get; init; }
}

/// <summary>
/// Utility functions for writing HTML (upstream's <c>HTML::</c>), including upstream's
/// <c>HTML_OPEN</c>, <c>HTML_CLOSE</c>, <c>HTML_TAG</c>, <c>HTML_OPEN_WITH</c> and
/// <c>HTML_TAG_WITH</c> macros, as <see cref="OpenTag"/>, <see cref="Close"/>,
/// <see cref="TagPlain"/>, <see cref="OpenWith"/> and <see cref="TagWith"/>.
/// </summary>
/// <remarks>
/// Upstream records the C source position of each tag opened, for the debugging
/// log; here callers may pass a description in <c>fn</c> and <c>lc</c>, which
/// default to nothing.
/// </remarks>
public sealed class Html(FoundationModule f)
{
    /// <summary>Upstream's <c>SOURCE_REF_CHAR</c>: lower case Icelandic eth.</summary>
    public const uint SourceRefChar = 0xF0;

    /// <summary>Upstream's <c>FORCE_NEW_PARA_CHAR</c>: upper case Icelandic eth.</summary>
    public const uint ForceNewParaChar = 0xD0;

    // ------------------------------------------------------------------------
    // Hooks for higher modules

    /// <summary>
    /// Called while writing the head, if set (upstream's <c>ADDITIONAL_SCRIPTING_HTML_CALLBACK</c>).
    /// </summary>
    public Action<TextStream?, object?>? AdditionalScripting { get; set; }

    /// <summary>
    /// Set when the problems module is present: <see cref="ForceNewParaChar"/> then
    /// starts a new indented paragraph in <see cref="Put"/>, as upstream's
    /// <c>#ifdef PROBLEMS_MODULE</c> code does.
    /// </summary>
    public bool ProblemsModulePresent { get; set; }

    /// <summary>
    /// Set when the words module is present: <see cref="SourceRefChar"/> then divides the
    /// fields of a source reference in <see cref="Put"/>, as upstream's
    /// <c>#ifdef WORDS_MODULE</c> code does.
    /// </summary>
    public bool WordsModulePresent { get; set; }

    /// <summary>
    /// Writes a link to a source location, given the filename field and line number of
    /// a source reference (upstream's <c>SourceLinks::link</c>, present with the html
    /// module). If unset, a completed source reference writes nothing.
    /// </summary>
    public Action<TextStream?, TextStream, int>? SourceLink { get; set; }

    // ------------------------------------------------------------------------
    // Header and footer

    public void Header(TextStream? output, TextStream? title, Filename? css1, Filename? css2,
        Filename? js1, Filename? js2, object? state)
    {
        DeclareAsHtml(output, false);
        BeginHead(output, null);
        Title(output, title);
        if (css1 is not null) IncorporateCss(output, css1);
        if (css2 is not null) IncorporateCss(output, css2);
        if (js1 is not null) IncorporateJavascript(output, true, js1);
        if (js2 is not null) IncorporateJavascript(output, true, js2);
        AdditionalScripting?.Invoke(output, state);
        EndHead(output);
        BeginBody(output, null);
    }

    public void Footer(TextStream? output)
    {
        f.WriteTo(output, "\n");
        EndBody(output);
    }

    // ------------------------------------------------------------------------
    // Auditing

    private int uniqueXref;

    private void TagError(HtmlFileState hs, string x)
    {
        f.Log("Tag error: %s\n", x);
        var i = 1;
        f.Log("HTML tag stack:\n");
        foreach (var ht in hs.TagStack)
            f.Log("    %d. %s (opened at line %d of '%s')\n", i++, ht.TagName, ht.FromLine, ht.FromFilename);
        f.Log("\n\n");
    }

    public static void DeclareAsHtml(TextStream? output, bool xhtml)
    {
        if (output is not null) output.HtmlFileState = new HtmlFileState { XhtmlFlag = xhtml };
    }

    private static HtmlFileState? StateOf(TextStream? output) => output?.HtmlFileState as HtmlFileState;

    public int PushTag(TextStream? output, string tag, string fn, int lc)
    {
        var u = uniqueXref++;
        StateOf(output)?.TagStack.Push(new HtmlTag { TagName = tag, TagXref = u, FromFilename = fn, FromLine = lc });
        return u;
    }

    public void PopTag(TextStream? output, string tag, string fn, int lc)
    {
        var hs = StateOf(output);
        if (hs is null) return;
        if (hs.TagStack.Count == 0)
        {
            f.Log("Trying to close %s at line %d of '%s', but:\n", tag, lc, fn);
            TagError(hs, "closed HTML tag which wasn't open");
        }
        else
        {
            var ht = hs.TagStack.Peek();
            if (tag != ht.TagName)
            {
                f.Log("Trying to close %s at line %d of '%s', but:\n", tag, lc, fn);
                TagError(hs, "closed HTML tag which wasn't open");
            }
            hs.TagStack.Pop();
        }
    }

    /// <summary>Logs an error if any tags remain open.</summary>
    public void Completed(TextStream? output)
    {
        var hs = StateOf(output);
        if (hs is not null && hs.TagStack.Count > 0) TagError(hs, "HTML tags still open");
    }

    // ------------------------------------------------------------------------
    // Tags

    /// <summary>Upstream's <c>HTML_TAG(tag)</c>.</summary>
    public void TagPlain(TextStream? output, string tag) => Tag(output, tag, null);

    /// <summary>Upstream's <c>HTML_TAG(tag)</c>; the same as <see cref="TagPlain"/>.</summary>
    public void Tag(TextStream? output, string tag) => Tag(output, tag, null);

    /// <summary>Upstream's <c>HTML_OPEN(tag)</c>; the same as <see cref="OpenTag"/>.</summary>
    public void Open(TextStream? output, string tag) => Open(output, tag, null, "", 0);

    /// <summary>Upstream's <c>HTML_OPEN(tag)</c>.</summary>
    public void OpenTag(TextStream? output, string tag, string fn = "", int lc = 0) => Open(output, tag, null, fn, lc);

    /// <summary>Upstream's <c>HTML_TAG_WITH(tag, format, ...)</c>.</summary>
    public void TagWith(TextStream? output, string tag, string format, params ReadOnlySpan<object?> args)
    {
        var details = Streams.NewInMemory();
        f.WriteTo(details, format, args);
        Tag(output, tag, details);
    }

    /// <summary>Upstream's <c>HTML_OPEN_WITH(tag, format, ...)</c>.</summary>
    public void OpenWith(TextStream? output, string tag, string format, params ReadOnlySpan<object?> args)
    {
        var details = Streams.NewInMemory();
        f.WriteTo(details, format, args);
        Open(output, tag, details, "", 0);
    }

    /// <summary>A tag with no closing partner; in XHTML it is self-closed.</summary>
    public void Tag(TextStream? output, string tag, TextStream? details)
    {
        f.WriteTo(output, "<%s", tag);
        if (Str.Len(details) > 0) f.WriteTo(output, " %S", details);
        var hs = StateOf(output);
        if (hs is { XhtmlFlag: true }) f.WriteTo(output, " /");
        f.WriteTo(output, ">");
        if (TagFormatting(tag) >= 1) f.WriteTo(output, "\n");
    }

    public void TagSc(TextStream? output, string tag, TextStream? details)
    {
        f.WriteTo(output, "<%s", tag);
        if (Str.Len(details) > 0) f.WriteTo(output, " %S", details);
        f.WriteTo(output, " />");
        if (TagFormatting(tag) >= 1) f.WriteTo(output, "\n");
    }

    public static int TagFormatting(string tag) => tag is "meta" or "link" or "hr" or "br" ? 1 : 0;

    public void Open(TextStream? output, string tag, TextStream? details, string fn = "", int lc = 0)
    {
        var fmt = PairFormatting(tag);
        PushTag(output, tag, fn, lc);
        f.WriteTo(output, "<%s", tag);
        if (Str.Len(details) > 0) f.WriteTo(output, " %S", details);
        f.WriteTo(output, ">");
        if (fmt >= 2)
        {
            f.WriteTo(output, "\n");
            Streams.Indent(output);
        }
    }

    /// <summary>Upstream's <c>HTML_CLOSE(tag)</c>.</summary>
    public void Close(TextStream? output, string tag, string fn = "", int lc = 0)
    {
        var fmt = PairFormatting(tag);
        if (fmt >= 3) f.WriteTo(output, "\n");
        // Upstream's OUTDENT tolerates negative indentation once errors have occurred.
        if (fmt >= 2) Streams.Outdent(output, f.Errors.HaveOccurred);
        f.WriteTo(output, "</%s>", tag);
        PopTag(output, tag, fn, lc);
        if (fmt >= 1) f.WriteTo(output, "\n");
    }

    public void OpenIndentedP(TextStream? output, int depth, string cls)
    {
        var margin = depth;
        if (margin < 1) InternalErrorException.Raise("minimal HTML indentation is 1", "inweb/foundation-module/Chapter 5/HTML.w", 195);
        if (margin > 9) margin = 9;
        OpenWith(output, "p", "class=\"%sin%d\"", cls, margin);
        while (depth > 9)
        {
            depth--;
            f.WriteTo(output, "&nbsp;&nbsp;&nbsp;&nbsp;");
        }
    }

    public static int PairFormatting(string tag) => tag switch
    {
        "td" => 3,
        "head" or "body" or "div" or "table" or "tr" or "script" or "style" => 2,
        "html" or "p" or "title" or "blockquote" => 1,
        _ => 0,
    };

    // ------------------------------------------------------------------------
    // Head

    public void BeginHead(TextStream? output, Filename? cssFile)
    {
        var hs = StateOf(output);
        if (hs is { XhtmlFlag: true })
        {
            f.WriteTo(output, "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.1//EN\" ");
            f.WriteTo(output, "\"http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd\">\n");
            OpenWith(output, "html", "xmlns=\"http://www.w3.org/1999/xhtml\"");
        }
        else
        {
            f.WriteTo(output, "<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.01 Transitional//EN\" ");
            f.WriteTo(output, "\"http://www.w3.org/TR/html4/loose.dtd\">\n");
            OpenTag(output, "html");
        }
        f.WriteTo(output, "\n");
        OpenTag(output, "head");
        TagWith(output, "meta", "http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\"");
        if (cssFile is not null)
            TagWith(output, "link", "href=\"%/f\" rel=\"stylesheet\" type=\"text/css\"", cssFile);
    }

    public void EndHead(TextStream? output) => Close(output, "head");

    public void Title(TextStream? output, TextStream? title)
    {
        OpenTag(output, "title");
        f.WriteTo(output, "%S", title);
        Close(output, "title");
    }

    // ------------------------------------------------------------------------
    // Scripts and styles

    public void OpenJavascript(TextStream? output, bool defineProject)
    {
        OpenWith(output, "script", "type=\"text/javascript\"");
        if (defineProject)
        {
            f.WriteTo(output, "function project() {\n");
            Streams.Indent(output);
            f.WriteTo(output, "return window.Project;\n");
            Streams.Outdent(output);
            f.WriteTo(output, "}\n");
        }
    }

    public void CloseJavascript(TextStream? output) => Close(output, "script");

    private Dict? incorporationCache;

    private TextStream Incorporate(TextStream? output, Filename m, Action<TextStream, Filename> fromFile)
    {
        incorporationCache ??= Dictionaries.New(32, true);
        var key = Streams.NewInMemory();
        f.WriteTo(key, "%f", m);
        var existing = Dictionaries.GetText(incorporationCache, key);
        if (existing is not null)
        {
            f.WriteTo(output, "%S", existing);
            return existing;
        }
        var newEntry = Dictionaries.CreateText(incorporationCache, key);
        fromFile(newEntry, m);
        f.WriteTo(output, "%S", newEntry);
        return newEntry;
    }

    public void IncorporateJavascript(TextStream? output, bool defineProject, Filename m)
    {
        OpenJavascript(output, defineProject);
        Incorporate(output, m, IncorporateJavascriptFromFile);
        CloseJavascript(output);
        var hs = StateOf(output);
        if (hs is not null) hs.JsIncluded++;
    }

    public void IncorporateJavascriptFromFile(TextStream? output, Filename m)
    {
        if (TextFiles.Read(f, m, false, null, false, IncorporateHelper, null, output) == 0)
        {
            f.WriteTo(f.StdErr, "%f", m);
            InternalErrorException.Raise("Unable to open model JS material for reading", "inweb/foundation-module/Chapter 5/HTML.w", 293);
        }
    }

    public void OpenCss(TextStream? output)
    {
        OpenWith(output, "style", "type=\"text/css\"");
        f.WriteTo(output, "<!--\n");
    }

    public void CloseCss(TextStream? output)
    {
        f.WriteTo(output, "-->\n");
        Close(output, "style");
    }

    public void IncorporateCss(TextStream? output, Filename m)
    {
        Incorporate(output, m, IncorporateCssFromFile);
        var hs = StateOf(output);
        if (hs is not null) hs.CssIncluded++;
    }

    public void IncorporateCssFromFile(TextStream? output, Filename m)
    {
        OpenCss(output);
        if (TextFiles.Read(f, m, false, null, false, IncorporateHelper, null, output) == 0)
        {
            f.WriteTo(f.StdErr, "CSS filename: %f\n", m);
            InternalErrorException.Raise("Unable to open model CSS material for reading", "inweb/foundation-module/Chapter 5/HTML.w", 329);
        }
        CloseCss(output);
    }

    public void IncorporateHtml(TextStream? output, Filename m) => Incorporate(output, m, IncorporateHtmlFromFile);

    public void IncorporateHtmlFromFile(TextStream? output, Filename m)
    {
        if (TextFiles.Read(f, m, false, null, false, IncorporateHelper, null, output) == 0)
            InternalErrorException.Raise("Unable to open model HTML material for reading", "inweb/foundation-module/Chapter 5/HTML.w", 352);
    }

    private void IncorporateHelper(TextStream lineOfTemplate, TextFilePosition tfp, TextStream? output) =>
        f.WriteTo(output, "%S\n", lineOfTemplate);

    // ------------------------------------------------------------------------
    // Body

    public void BeginBody(TextStream? output, TextStream? cls)
    {
        if (cls is not null) OpenWith(output, "body", "class=\"%S\"", cls);
        else OpenTag(output, "body");
    }

    public void EndBody(TextStream? output)
    {
        Close(output, "body");
        Close(output, "html");
    }

    // ------------------------------------------------------------------------
    // Divisions

    public void BeginDivWithId(TextStream? output, string id) => OpenWith(output, "div", "id=\"%s\"", id);

    public void BeginDivWithClass(TextStream? output, string cl) => OpenWith(output, "div", "class=\"%s\"", cl);

    public void BeginDivWithClassAndId(TextStream? output, string cl, string id, bool hide)
    {
        if (hide) OpenWith(output, "div", "class=\"%s\" id=\"%s\" style=\"display: none;\"", cl, id);
        else OpenWith(output, "div", "class=\"%s\" id=\"%s\"", cl, id);
    }

    public void BeginDivWithIdS(TextStream? output, TextStream? id, string fn = "", int lc = 0)
    {
        var details = Streams.NewInMemory();
        f.WriteTo(details, "id=\"%S\"", id);
        Open(output, "div", details, fn, lc);
    }

    public void BeginDivWithClassS(TextStream? output, TextStream? cl, string fn = "", int lc = 0)
    {
        var details = Streams.NewInMemory();
        f.WriteTo(details, "class=\"%S\"", cl);
        Open(output, "div", details, fn, lc);
    }

    public void BeginDivWithClassAndIdS(TextStream? output, TextStream? cl, TextStream? id, bool hide, string fn = "", int lc = 0)
    {
        var details = Streams.NewInMemory();
        f.WriteTo(details, "class=\"%S\" id=\"%S\"", cl, id);
        if (hide) f.WriteTo(details, " style=\"display: none;\"");
        Open(output, "div", details, fn, lc);
    }

    public void EndDiv(TextStream? output) => Close(output, "div");

    // ------------------------------------------------------------------------
    // Images

    public void Image(TextStream? output, Filename? file) => TagWith(output, "img", "src=\"%/f\"", file);

    public void ImageToDimensions(TextStream? output, Filename? file, TextStream? alt, int w, int h)
    {
        if (Str.Len(alt) == 0) alt = Filenames.GetLeafname(file);
        if (w > 0 && h > 0) TagWith(output, "img", "src=\"%/f\" alt=\"%S\" width=\"%d\" height=\"%d\"", file, alt, w, h);
        else if (w > 0) TagWith(output, "img", "src=\"%/f\" alt=\"%S\" width=\"%d\"", file, alt, w);
        else if (h > 0) TagWith(output, "img", "src=\"%/f\" alt=\"%S\" height=\"%d\"", file, alt, h);
        else TagWith(output, "img", "src=\"%/f\" alt=\"%S\"", file, alt);
    }

    public void IconWithTooltip(TextStream? output, TextStream? iconName, TextStream? tip, TextStream? tip2)
    {
        var img = Streams.NewInMemory();
        f.WriteTo(img, "border=0 src=%S ", iconName);
        if (tip is not null)
        {
            f.WriteTo(img, "title=\"%S", tip);
            if (tip2 is not null) f.WriteTo(img, " %S", tip2);
            f.WriteTo(img, "\"");
        }
        TagWith(output, "img", "%S", img);
    }

    // ------------------------------------------------------------------------
    // Links

    public void Anchor(TextStream? output, TextStream? id)
    {
        OpenWith(output, "a", "id=\"%S\"", id);
        Close(output, "a");
    }

    public void AnchorWithClass(TextStream? output, TextStream? id, TextStream? cl)
    {
        OpenWith(output, "a", "id=\"%S\" class=\"%S\"", id, cl);
        Close(output, "a");
    }

    public void BeginLink(TextStream? output, TextStream? to) => OpenWith(output, "a", "href=\"%S\"", to);

    public void BeginDownloadLink(TextStream? output, TextStream? to) => OpenWith(output, "a", "href=\"%S\" download", to);

    public void BeginLinkWithClass(TextStream? output, TextStream? cl, TextStream? to) =>
        BeginLinkWithClassOnclick(output, cl, to, null);

    public void BeginLinkWithClassTitle(TextStream? output, TextStream? cl, TextStream? to, TextStream? ti) =>
        BeginLinkWithClassTitleOnclick(output, cl, to, ti, null);

    public void BeginLinkWithClassOnclick(TextStream? output, TextStream? cl, TextStream? to, TextStream? on) =>
        BeginLinkWithClassTitleOnclick(output, cl, to, null, on);

    public void BeginLinkWithClassTitleOnclick(TextStream? output, TextStream? cl, TextStream? to, TextStream? ti, TextStream? on)
    {
        var extras = Streams.NewInMemory();
        f.WriteTo(extras, "class=\"%S\"", cl);
        if (Str.Len(ti) > 0) f.WriteTo(extras, " title=\"%S\"", ti);
        if (Str.Len(on) > 0) f.WriteTo(extras, " onclick=\"%S\"", on);
        OpenWith(output, "a", "href=\"%S\" %S", to, extras);
    }

    public void EndLink(TextStream? output) => Close(output, "a");

    /// <summary>A prefix of URLs which may be removed; this class only keeps it (upstream's <c>abbreviate_links_within</c>).</summary>
    public Pathname? LinkAbbreviationPath { get; set; }

    public void SetLinkAbbreviationPath(Pathname? p) => LinkAbbreviationPath = p;

    public Pathname? GetLinkAbbreviationPath() => LinkAbbreviationPath;

    // ------------------------------------------------------------------------
    // Tables

    public void BeginPlainHtmlTable(TextStream? output) => BeginHtmlTable(output, null, false, 0, 0, 0, 0, 0);

    public void BeginWideHtmlTable(TextStream? output) => BeginHtmlTable(output, null, true, 0, 0, 0, 0, 0);

    public void BeginHtmlTable(TextStream? output, TextStream? classname, bool fullWidth,
        int border, int cellspacing, int cellpadding, int height, int width)
    {
        var tab = Streams.NewInMemory();
        f.WriteTo(tab, "border=\"%d\" cellspacing=\"%d\" cellpadding=\"%d\"", border, cellspacing, cellpadding);
        if (Str.Len(classname) > 0) f.WriteTo(tab, " class=\"%S\"", classname);
        if (fullWidth) f.WriteTo(tab, " width=100%%");
        if (width > 0) f.WriteTo(tab, " width=\"%d\"", width);
        if (height > 0) f.WriteTo(tab, " height=\"%d\"", height);
        OpenWith(output, "table", "%S", tab);
    }

    public void BeginHtmlTableBg(TextStream? output, TextStream? classname, bool fullWidth,
        int border, int cellspacing, int cellpadding, int height, int width, TextStream? bg)
    {
        var tab = Streams.NewInMemory();
        f.WriteTo(tab, "border=\"%d\" cellspacing=\"%d\" cellpadding=\"%d\"", border, cellspacing, cellpadding);
        if (Str.Len(bg) > 0) f.WriteTo(tab, " background=\"inform:/%S\"", bg);
        if (Str.Len(classname) > 0) f.WriteTo(tab, " class=\"%S\"", classname);
        if (fullWidth) f.WriteTo(tab, " width=100%%");
        if (width > 0) f.WriteTo(tab, " width=\"%d\"", width);
        if (height > 0) f.WriteTo(tab, " height=\"%d\"", height);
        OpenWith(output, "table", "%S", tab);
    }

    public void FirstHtmlColumn(TextStream? output, int width)
    {
        OpenTag(output, "tr");
        if (width > 0) OpenWith(output, "td", "align=\"left\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "align=\"left\" valign=\"top\"");
    }

    public void FirstHtmlColumnNowrap(TextStream? output, int width, TextStream? classname)
    {
        if (Str.Len(classname) > 0) OpenWith(output, "tr", "class=\"%S\"", classname);
        else OpenTag(output, "tr");
        var col = Streams.NewInMemory();
        f.WriteTo(col, "style=\"white-space:nowrap;\" align=\"left\" valign=\"top\" height=\"20\"");
        if (width > 0) f.WriteTo(col, " width=\"%d\"", width);
        OpenWith(output, "td", "%S", col);
    }

    public void FirstHtmlColumnSpaced(TextStream? output, int width)
    {
        OpenTag(output, "tr");
        var col = Streams.NewInMemory();
        f.WriteTo(col, "style=\"padding-top: 3px;\" align=\"left\" valign=\"top\"");
        if (width > 0) f.WriteTo(col, " width=\"%d\"", width);
        OpenWith(output, "td", "%S", col);
    }

    public void FirstHtmlColumnColoured(TextStream? output, int width, TextStream? classname, int cs)
    {
        if (Str.Len(classname) > 0) OpenWith(output, "tr", "class=\"%S\"", classname);
        else OpenTag(output, "tr");
        var col = Streams.NewInMemory();
        f.WriteTo(col, "nowrap=\"nowrap\" align=\"left\" valign=\"top\"");
        if (width > 0) f.WriteTo(col, " width=\"%d\"", width);
        if (cs > 0) f.WriteTo(col, " colspan=\"%d\"", cs);
        OpenWith(output, "td", "%S", col);
    }

    public void NextHtmlColumn(TextStream? output, int width)
    {
        f.WriteTo(output, "&nbsp;&nbsp;&nbsp;&nbsp;");
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "align=\"left\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "align=\"left\" valign=\"top\"");
    }

    public void NextHtmlColumnCentred(TextStream? output, int width)
    {
        f.WriteTo(output, "&nbsp;");
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "align=\"center\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "align=\"center\" valign=\"top\"");
    }

    public void NextHtmlColumnSpanning(TextStream? output, int width, int sp)
    {
        f.WriteTo(output, "&nbsp;&nbsp;&nbsp;&nbsp;");
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "align=\"left\" valign=\"top\" colspan=\"%d\" width=\"%d\"", sp, width);
        else OpenWith(output, "td", "align=\"left\" valign=\"top\" colspan=\"%d\"", sp);
    }

    public void NextHtmlColumnNowrap(TextStream? output, int width)
    {
        f.WriteTo(output, "&nbsp;");
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "style=\"white-space:nowrap;\" align=\"left\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "style=\"white-space:nowrap;\" align=\"left\" valign=\"top\"");
    }

    public void NextHtmlColumnSpaced(TextStream? output, int width)
    {
        f.WriteTo(output, "&nbsp;&nbsp;&nbsp;&nbsp;");
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "style=\"padding-top: 3px;\" align=\"left\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "style=\"padding-top: 3px;\" align=\"left\" valign=\"top\"");
    }

    public void NextHtmlColumnNw(TextStream? output, int width)
    {
        f.WriteTo(output, "&nbsp;");
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "nowrap=\"nowrap\" align=\"left\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "nowrap=\"nowrap\" align=\"left\" valign=\"top\"");
    }

    public void NextHtmlColumnW(TextStream? output, int width)
    {
        f.WriteTo(output, "&nbsp;");
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "align=\"left\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "align=\"left\" valign=\"top\"");
    }

    public void NextHtmlColumnRightJustified(TextStream? output, int width)
    {
        Close(output, "td");
        if (width > 0) OpenWith(output, "td", "align=\"right\" valign=\"top\" width=\"%d\"", width);
        else OpenWith(output, "td", "align=\"right\" valign=\"top\"");
    }

    public void EndHtmlRow(TextStream? output)
    {
        Close(output, "td");
        Close(output, "tr");
    }

    public void EndHtmlTable(TextStream? output) => Close(output, "table");

    // ------------------------------------------------------------------------
    // Round-rects

    /// <summary>Upstream's <c>CORNER_SIZE</c>, in pixels.</summary>
    public const int CornerSize = 8;

    public const int RoundBoxTop = 1;
    public const int RoundBoxBottom = 2;

    public void OpenColouredBox(TextStream? output, TextStream? classname, int rounding)
    {
        OpenWith(output, "table", "width=\"100%%\" cellpadding=\"6\" cellspacing=\"0\" border=\"0\" class=\"%S\"", classname);
        OpenTag(output, "tr");
        OpenTag(output, "td");
    }

    public void CloseColouredBox(TextStream? output, TextStream? classname, int rounding)
    {
        Close(output, "td");
        Close(output, "tr");
        EndHtmlTable(output);
    }

    public void BoxCorner(TextStream? output, TextStream? classname, TextStream? corner) =>
        TagWith(output, "img",
            "src=\"inform:/bg_images/%S_corner_%S.gif\" width=\"%d\" height=\"%d\" border=\"0\" alt=\"...\"",
            corner, classname, CornerSize, CornerSize);

    // ------------------------------------------------------------------------
    // Miscellaneous

    public void Comment(TextStream? output, TextStream? text) => f.WriteTo(output, "<!-- %S -->\n", text);

    public void Heading(TextStream? output, string tag, TextStream? text)
    {
        OpenTag(output, tag);
        f.WriteTo(output, "%S", text);
        Close(output, tag);
        f.WriteTo(output, "\n");
    }

    public void Hr(TextStream? output, string? cls)
    {
        if (cls is not null) TagWith(output, "hr", "class=\"%s\"", cls);
        else TagPlain(output, "hr");
    }

    // ------------------------------------------------------------------------
    // Colours

    private static readonly (string ChipName, string HtmlColour)[] TableOfTranslations =
    [
        ("Alice Blue", "F0F8FF"), ("Antique White", "FAEBD7"), ("Aqua", "00FFFF"), ("Aquamarine", "7FFFD4"),
        ("Azure", "F0FFFF"), ("Beige", "F5F5DC"), ("Bisque", "FFE4C4"), ("Black", "000000"),
        ("Blanched Almond", "FFEBCD"), ("Blue", "0000FF"), ("Blue Violet", "8A2BE2"), ("Brown", "A52A2A"),
        ("Burly Wood", "DEB887"), ("Cadet Blue", "5F9EA0"), ("Chartreuse", "7FFF00"), ("Chocolate", "D2691E"),
        ("Coral", "FF7F50"), ("Cornflower Blue", "6495ED"), ("Cornsilk", "FFF8DC"), ("Crimson", "DC143C"),
        ("Cyan", "00FFFF"), ("Dark Blue", "00008B"), ("Dark Cyan", "008B8B"), ("Dark Golden Rod", "B8860B"),
        ("Dark Gray", "A9A9A9"), ("Dark Green", "006400"), ("Dark Khaki", "BDB76B"), ("Dark Magenta", "8B008B"),
        ("Dark Olive Green", "556B2F"), ("Dark Orange", "FF8C00"), ("Dark Orchid", "9932CC"), ("Dark Red", "8B0000"),
        ("Dark Salmon", "E9967A"), ("Dark Sea Green", "8FBC8F"), ("Dark Slate Blue", "483D8B"), ("Dark Slate Gray", "2F4F4F"),
        ("Dark Turquoise", "00CED1"), ("Dark Violet", "9400D3"), ("Deep Pink", "FF1493"), ("Deep Sky Blue", "00BFFF"),
        ("Dim Gray", "696969"), ("Dodger Blue", "1E90FF"), ("Feldspar", "D19275"), ("Fire Brick", "B22222"),
        ("Floral White", "FFFAF0"), ("Forest Green", "228B22"), ("Fuchsia", "FF00FF"), ("Gainsboro", "DCDCDC"),
        ("Ghost White", "F8F8FF"), ("Gold", "FFD700"), ("Golden Rod", "DAA520"), ("Gray", "808080"),
        ("Green", "008000"), ("Green Yellow", "ADFF2F"), ("Honey Dew", "F0FFF0"), ("Hot Pink", "FF69B4"),
        ("Indian Red", "CD5C5C"), ("Indigo", "4B0082"), ("Ivory", "FFFFF0"), ("Khaki", "F0E68C"),
        ("Lavender", "E6E6FA"), ("Lavender Blush", "FFF0F5"), ("Lawn Green", "7CFC00"), ("Lemon Chiffon", "FFFACD"),
        ("Light Blue", "ADD8E6"), ("Light Coral", "F08080"), ("Light Cyan", "E0FFFF"), ("Light Golden Rod Yellow", "FAFAD2"),
        ("Light Grey", "D3D3D3"), ("Light Green", "90EE90"), ("Light Pink", "FFB6C1"), ("Light Salmon", "FFA07A"),
        ("Light Sea Green", "20B2AA"), ("Light Sky Blue", "87CEFA"), ("Light Slate Blue", "8470FF"), ("Light Slate Gray", "778899"),
        ("Light Steel Blue", "B0C4DE"), ("Light Yellow", "FFFFE0"), ("Lime", "00FF00"), ("Lime Green", "32CD32"),
        ("Linen", "FAF0E6"), ("Magenta", "FF00FF"), ("Maroon", "800000"), ("Medium Aquamarine", "66CDAA"),
        ("Medium Blue", "0000CD"), ("Medium Orchid", "BA55D3"), ("Medium Purple", "9370D8"), ("Medium Sea Green", "3CB371"),
        ("Medium Slate Blue", "7B68EE"), ("Medium Spring Green", "00FA9A"), ("Medium Turquoise", "48D1CC"), ("Medium Violet Red", "CA226B"),
        ("Midnight Blue", "191970"), ("Mint Cream", "F5FFFA"), ("Misty Rose", "FFE4E1"), ("Moccasin", "FFE4B5"),
        ("Navajo White", "FFDEAD"), ("Navy", "000080"), ("Old Lace", "FDF5E6"), ("Olive", "808000"),
        ("Olive Drab", "6B8E23"), ("Orange", "FFA500"), ("Orange Red", "FF4500"), ("Orchid", "DA70D6"),
        ("Pale Golden Rod", "EEE8AA"), ("Pale Green", "98FB98"), ("Pale Turquoise", "AFEEEE"), ("Pale Violet Red", "D87093"),
        ("Papaya Whip", "FFEFD5"), ("Peach Puff", "FFDAB9"), ("Peru", "CD853F"), ("Pink", "FFC0CB"),
        ("Plum", "DDA0DD"), ("Powder Blue", "B0E0E6"), ("Purple", "800080"), ("Red", "FF0000"),
        ("Rosy Brown", "BC8F8F"), ("Royal Blue", "4169E1"), ("Saddle Brown", "8B4513"), ("Salmon", "FA8072"),
        ("Sandy Brown", "F4A460"), ("Sea Green", "2E8B57"), ("Sea Shell", "FFF5EE"), ("Sienna", "A0522D"),
        ("Silver", "C0C0C0"), ("Sky Blue", "87CEEB"), ("Slate Blue", "6A5ACD"), ("Slate Gray", "708090"),
        ("Snow", "FFFAFA"), ("Spring Green", "00FF7F"), ("Steel Blue", "4682B4"), ("Tan", "D2B48C"),
        ("Teal", "008080"), ("Thistle", "D8BFD8"), ("Tomato", "FF6347"), ("Turquoise", "40E0D0"),
        ("Violet", "EE82EE"), ("Violet Red", "D02090"), ("Wheat", "F5DEB3"), ("White", "FFFFFF"),
        ("White Smoke", "F5F5F5"), ("Yellow", "FFFF00"), ("Yellow Green", "9ACD32"),
    ];

    /// <summary>The hexadecimal HTML colour for a colour name such as <c>Alice Blue</c>, or null.</summary>
    public static string? TranslateColourName(string original)
    {
        foreach (var (chipName, htmlColour) in TableOfTranslations)
            if (string.Equals(chipName, original, StringComparison.Ordinal)) return htmlColour;
        return null;
    }

    public void BeginColour(TextStream? output, TextStream? col) => OpenWith(output, "span", "style='color:#%S'", col);

    public void EndColour(TextStream? output) => Close(output, "span");

    // ------------------------------------------------------------------------
    // Spans

    public void BeginSpan(TextStream? output, TextStream? className)
    {
        if (Str.Len(className) > 0) OpenWith(output, "span", "class=\"%S\"", className);
        else OpenTag(output, "span");
    }

    public void EndSpan(TextStream? output) => Close(output, "span");

    // ------------------------------------------------------------------------
    // Writing text

    public void WriteXmlSafeText(TextStream? output, TextStream? txt)
    {
        for (var i = 0; i < Str.Len(txt); i++)
        {
            var c = Str.GetAt(txt, i);
            switch (c)
            {
                case '&': f.WriteTo(output, "&amp;"); break;
                case '<': f.WriteTo(output, "&lt;"); break;
                case '>': f.WriteTo(output, "&gt;"); break;
                default: Streams.PutC(c, output); break;
            }
        }
    }

    private readonly TextStream?[] sourceRefFields = new TextStream?[3];
    private int sourceRefField = -1;

    /// <summary>
    /// Writes one character as HTML. With the words module present, source references
    /// written as <see cref="SourceRefChar"/>-divided fields become links; with the
    /// problems module present, <see cref="ForceNewParaChar"/> starts a new paragraph.
    /// </summary>
    public void Put(TextStream? output, uint charcode)
    {
        if (sourceRefField >= 0 && charcode != SourceRefChar)
        {
            Streams.PutC(charcode, sourceRefFields[sourceRefField]);
            return;
        }
        switch (charcode)
        {
            case '"': f.WriteTo(output, "&quot;"); break;
            case '<': f.WriteTo(output, "&lt;"); break;
            case '>': f.WriteTo(output, "&gt;"); break;
            case '&': f.WriteTo(output, "&amp;"); break;
            case Characters.NewlineInString: TagPlain(output, "br"); break;
            case ForceNewParaChar when ProblemsModulePresent:
                Close(output, "p");
                OpenWith(output, "p", "class=\"in2\"");
                IconWithTooltip(output, Str.Literal("inform:/doc_images/ornament_flower.png"), null, null);
                f.WriteTo(output, "&nbsp;");
                break;
            case SourceRefChar when WordsModulePresent:
                sourceRefField++;
                if (sourceRefField == 3)
                {
                    sourceRefField = -1;
                    var line = Str.Atoi(sourceRefFields[2], 0);
                    SourceLink?.Invoke(output, sourceRefFields[1]!, line);
                }
                else
                {
                    sourceRefFields[sourceRefField] ??= Str.New();
                    Str.Clear(sourceRefFields[sourceRefField]);
                }
                break;
            default: Streams.PutC(charcode, output); break;
        }
    }
}
