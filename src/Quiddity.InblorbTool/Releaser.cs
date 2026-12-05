// Ported from Inform 7, inblorb: Chapter 3/Releaser.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>Requests to release material other than the Blorb file (upstream's <c>Requests::</c>).</summary>
public sealed partial class InblorbTool
{
    private const int CopyReq = 0;
    private const int IfictionReq = 1;
    private const int ReleaseFileReq = 2;
    private const int ReleaseSourceReq = 3;
    private const int SolutionReq = 4;
    private const int SourceReq = 5;
    private const int WebsiteReq = 6;
    private const int InterpreterReq = 7;
    private const int Base64Req = 8;
    private const int InstructionReq = 9;
    private const int PicturesXferReq = 10;
    private const int SoundsXferReq = 11;
    private const int ResourceMapReq = 12;
    private const int JsResourceMapReq = 13;
    private const int AlternativeReq = 14;

    private bool websiteRequested;

    /// <summary>A request (upstream's <c>request</c>), kept in order of creation.</summary>
    private sealed class Request
    {
        public int WhatIsRequested;
        public TextStream Details1 = Str.New();
        public TextStream Details2 = Str.New();
        public TextStream Details3 = Str.New();
        public bool Private;
        public int OutcomeData;
    }

    private readonly List<Request> requests = [];

    private Request Request0(int kind, bool privacy)
    {
        var req = new Request { WhatIsRequested = kind, Private = privacy, OutcomeData = 0 };
        requests.Add(req);
        if (kind == WebsiteReq) websiteRequested = true;
        return req;
    }

    private Request Request1(int kind, TextStream? text1, bool privacy)
    {
        var req = Request0(kind, privacy);
        Str.Copy(req.Details1, text1);
        return req;
    }

    private Request Request2(int kind, TextStream? text1, TextStream? text2, bool privacy)
    {
        var req = Request0(kind, privacy);
        Str.Copy(req.Details1, text1);
        Str.Copy(req.Details2, text2);
        return req;
    }

    private Request Request3(int kind, TextStream? text1, TextStream? text2, TextStream? text3, bool privacy)
    {
        var req = Request0(kind, privacy);
        Str.Copy(req.Details1, text1);
        Str.Copy(req.Details2, text2);
        Str.Copy(req.Details3, text3);
        return req;
    }

    private void RequestCopy(TextStream? from, TextStream? to, TextStream? subfolder) =>
        Request3(CopyReq, from, to, subfolder, false);

    /// <summary>Further requests made as consequences of those in the blurb file.</summary>
    private void AnyLastRequests()
    {
        RequestCopyOfAuxiliaries();
        if (!defaultCoverUsed)
        {
            var BIGCOVER = PlaceholdersRead(Str.Literal("BIGCOVER"));
            if (Str.Len(BIGCOVER) > 0)
            {
                if (coverIsInJpegFormat)
                    RequestCopy(BIGCOVER, Str.Literal("Cover.jpg"), Str.Literal("--"));
                else
                    RequestCopy(BIGCOVER, Str.Literal("Cover.png"), Str.Literal("--"));
            }
            if (websiteRequested)
            {
                var SMALLCOVER = PlaceholdersRead(Str.Literal("SMALLCOVER"));
                if (Str.Len(SMALLCOVER) > 0)
                {
                    if (coverIsInJpegFormat)
                        RequestCopy(SMALLCOVER, Str.Literal("Small Cover.jpg"), Str.Literal("--"));
                    else
                        RequestCopy(SMALLCOVER, Str.Literal("Small Cover.png"), Str.Literal("--"));
                }
            }
        }
    }

    // Carrying out requests

    private void CreateRequestedMaterial()
    {
        if (releaseFolder is null) return;
        f.Print("! Release folder: <%p>\n", releaseFolder);
        if (blorbFileSize > 0) DeclareWhereBlorbShouldBeCopied(releaseFolder);
        AnyLastRequests();
        // As upstream's LOOP_OVER, this sees any requests added along the way.
        for (var i = 0; i < requests.Count; i++)
        {
            var req = requests[i];
            switch (req.WhatIsRequested)
            {
                case AlternativeReq: break;
                case Base64Req:
                    Base64Encode(Filenames.FromText(req.Details1), Filenames.FromText(req.Details2),
                        PlaceholdersRead(Str.Literal("BASESIXTYFOURTOP")), PlaceholdersRead(Str.Literal("BASESIXTYFOURTAIL")));
                    break;
                case CopyReq: CopyAFileIntoTheReleaseFolder(req); break;
                case IfictionReq:
                    {
                        var iFictionFilename = Filenames.In(projectFolder, Str.Literal("Metadata.iFiction"));
                        var writeTo = Filenames.In(releaseFolder, Str.Literal("iFiction.xml"));
                        BinaryFiles.Copy(f, iFictionFilename, writeTo, false);
                        break;
                    }
                case InstructionReq: break;
                case InterpreterReq: CreateAnInBrowserInterpreter(req); break;
                case ReleaseFileReq: ReleaseFileIntoWebsite(req.Details1, req.Details2, null); break;
                case ReleaseSourceReq:
                    {
                        PlaceholdersSetTo(Str.Literal("SOURCEPREFIX"), Str.Literal("source"), 0);
                        PlaceholdersSetTo(Str.Literal("SOURCELOCATION"), req.Details1, 0);
                        PlaceholdersSetTo(Str.Literal("TEMPLATE"), req.Details3, 0);
                        var htmlTemplate = FindFileInSpecificTemplate(req.Details3, req.Details2);
                        if (htmlTemplate is null) BlorbError1S("can't find HTML template file", req.Details2);
                        if (verboseMode) f.Print("! Web page %f from template %S\n", htmlTemplate, req.Details3);
                        WebCopySource(htmlTemplate, releaseFolder);
                        break;
                    }
                case SolutionReq:
                    {
                        var skeinFilename = Filenames.In(projectFolder, Str.Literal("Skein.skein"));
                        var solutionFilename = Filenames.In(releaseFolder, Str.Literal("solution.txt"));
                        Walkthrough(skeinFilename, solutionFilename);
                        break;
                    }
                case SourceReq:
                    {
                        var source = Pathnames.Down(projectFolder, Str.Literal("Source"));
                        var sourceTextFilename = Filenames.In(source, Str.Literal("story.ni"));
                        var writeTo = Filenames.In(releaseFolder, Str.Literal("source.txt"));
                        BinaryFiles.Copy(f, sourceTextFilename, writeTo, false);
                        break;
                    }
                case WebsiteReq: CreateAWebsite(req); break;
                case PicturesXferReq: TransferPictures(Pathnames.FromText(req.Details1)); break;
                case ResourceMapReq: ResourceMapWrite(Filenames.FromText(req.Details1)); break;
                case SoundsXferReq: TransferSounds(Pathnames.FromText(req.Details1)); break;
            }
        }
        for (var i = 0; i < requests.Count; i++)
        {
            var req = requests[i];
            switch (req.WhatIsRequested)
            {
                case JsResourceMapReq:
                    {
                        var mapFilename = Filenames.FromText(req.Details1);
                        var RM = Streams.OpenToFile(f, mapFilename, TextEncoding.Utf8);
                        if (RM is null)
                        {
                            BlorbFatalFs("can't open JS-wrapped resource map for output", mapFilename);
                            break;
                        }
                        f.WriteTo(RM, "%S%S%S",
                            PlaceholdersRead(Str.Literal("JSRESOURCEMAPTOP")),
                            PlaceholdersRead(Str.Literal("ENCODEDRESOURCEMAP")),
                            PlaceholdersRead(Str.Literal("JSRESOURCEMAPTAIL")));
                        Streams.Close(RM);
                        break;
                    }
            }
        }
    }

    private void CopyAFileIntoTheReleaseFolder(Request req)
    {
        var P = releaseFolder;
        if (!Str.EqWideString(req.Details3, "--"))
            P = Pathnames.Down(P, req.Details3);
        var writeTo = Filenames.In(P, req.Details2);
        var from = Filenames.FromText(req.Details1);
        var size = BinaryFiles.Copy(f, from, writeTo, true);
        req.OutcomeData = size;
        if (size == -1)
            BlorbErrorF1S(
                "You asked to release along with a file called '%S', which ought "
                + "to be in the Materials folder for the project. But I can't find "
                + "it there.", Filenames.GetLeafname(from));
    }

    /// <summary>
    /// Interpreters are copied, not made: like website templates, but with a manifest file
    /// instead of an extras file, and copied into the <c>interpreter</c> subfolder.
    /// </summary>
    private void CreateAnInBrowserInterpreter(Request req)
    {
        PlaceholdersSetTo(Str.Literal("INTERPRETER"), req.Details1, 0);
        var t = PlaceholdersRead(Str.Literal("INTERPRETER"));
        var from = FindFileInSpecificTemplate(t, Str.Literal("(manifest).txt"));
        if (from is not null)
            TextFiles.Read(f, from, false, "can't open (manifest) file", false,
                (line, tfp, _) => ReadRequestedIfile(line), null, 0);
        if (Str.Len(PlaceholdersRead(Str.Literal("RESOURCEMAP"))) > 0)
        {
            if (Str.NeInsensitive(PlaceholdersRead(Str.Literal("SUPPORTSRESOURCEMAP")), Str.Literal("Yes")))
            {
                var warning = Str.New();
                var caveat = PlaceholdersRead(Str.Literal("SUPPORTSRESOURCEMAP"));
                if (Str.Len(caveat) == 0 || Str.EqInsensitive(caveat, Str.Literal("No")))
                    f.WriteTo(warning, "this interpreter does not support 'separated resources'");
                else
                    f.WriteTo(warning, "this interpreter has limited support for 'separated resources': %S", caveat);
                BlorbWarning(warning);
            }
        }
    }

    /// <summary>Copies the CSS file if needed, makes the home page, and any other pages demanded.</summary>
    private void CreateAWebsite(Request req)
    {
        PlaceholdersSetTo(Str.Literal("TEMPLATE"), req.Details1, 0);
        var t = PlaceholdersRead(Str.Literal("TEMPLATE"));
        if (useCssCodeStyles)
        {
            var css = FindFileInSpecificTemplate(t, Str.Literal("style.css"));
            if (css is not null)
            {
                var cssFilename = Filenames.In(releaseFolder, Str.Literal("style.css"));
                BinaryFiles.Copy(f, css, cssFilename, false);
            }
        }
        ReleaseFileIntoWebsite(Str.Literal("index.html"), t, null);
        for (var i = 0; i < requests.Count; i++)
        {
            var r = requests[i];
            if (r.Private) continue;
            switch (r.WhatIsRequested)
            {
                case InterpreterReq:
                    ReleaseFileIntoWebsite(Str.Literal("play.html"), t, null); break;
                case SourceReq:
                    {
                        PlaceholdersSetTo(Str.Literal("SOURCEPREFIX"), Str.Literal("source"), 0);
                        var source = Pathnames.Down(projectFolder, Str.Literal("Source"));
                        var story = Filenames.In(source, Str.Literal("story.ni"));
                        var sourceText = Str.New();
                        f.WriteTo(sourceText, "%f", story);
                        PlaceholdersSetTo(Str.Literal("SOURCELOCATION"), sourceText, 0);
                        ReleaseFileIntoWebsite(Str.Literal("source.html"), t, null);
                        break;
                    }
            }
        }
        // Add further material as requested by the template
        var extras = FindFileInSpecificTemplate(t, Str.Literal("(extras).txt"));
        if (extras is not null)
            TextFiles.Read(f, extras, false, "can't open (extras) file", false,
                (line, tfp, _) => ReadRequestedFile(line), null, 0);
    }

    /// <summary>A line of a template's <c>(extras).txt</c>: a file to release.</summary>
    private void ReadRequestedFile(TextStream filename)
    {
        Str.TrimWhiteSpace(filename);
        if (Str.Len(filename) == 0) return;
        ReleaseFileIntoWebsite(filename, PlaceholdersRead(Str.Literal("TEMPLATE")), null);
    }

    private TextStream? currentPlaceholder;
    private bool cpWritten;

    /// <summary>
    /// A line of an interpreter's <c>(manifest).txt</c>: a comment, a file to copy, or
    /// part of the setting of a placeholder.
    /// </summary>
    private void ReadRequestedIfile(TextStream manifestline)
    {
        if (!cpWritten)
        {
            cpWritten = true;
            currentPlaceholder = Str.New();
        }
        var mr = new MatchResults();
        if (Regexp.Match(mr, manifestline, " *(%c*?) *")) Str.Copy(manifestline, mr.Exp[0]);
        if (Regexp.Match(mr, manifestline, "%[(%c*)%]"))
        {
            Str.Copy(currentPlaceholder, mr.Exp[0]);
        }
        else if (Str.Len(currentPlaceholder) == 0)
        {
            if (Str.Len(manifestline) == 0 || Str.GetFirstChar(manifestline) == '!') return;
            ReleaseFileIntoWebsite(manifestline, PlaceholdersRead(Str.Literal("INTERPRETER")), Str.Literal("interpreter"));
        }
        else
        {
            if (Str.Eq(currentPlaceholder, Str.Literal("INTERPRETERVM")))
                CheckTheVm(manifestline);
            if (PlaceholdersRead(currentPlaceholder!) is not null)
                PlaceholdersAppendTo(currentPlaceholder!, Str.Literal("\n"));
            PlaceholdersAppendTo(currentPlaceholder!, manifestline);
        }
    }

    /// <summary>Checks that the interpreter can play the virtual machine we are blorbing for.</summary>
    private void CheckTheVm(TextStream manifestline)
    {
        var vmUsed = PlaceholdersRead(Str.Literal("INTERPRETERVMIS"));
        var capable = false;
        for (var i = 0; i < Str.Len(manifestline); i++)
            if (Str.GetAt(manifestline, i) == Str.GetFirstChar(vmUsed))
                capable = true;
        if (!capable)
        {
            var format = Str.Literal("Z-machine");
            if (Str.GetFirstChar(vmUsed) == 'g') format = Str.Literal("Glulx");
            BlorbErrorF2S(
                "You asked to release along with a copy of the '%S' in-browser "
                + "interpreter, but this can't handle story files which use the "
                + "%S story file format. (The format can be changed on Inform's "
                + "Settings panel for a project.)",
                PlaceholdersRead(Str.Literal("INTERPRETER")), format);
        }
    }

    /// <summary>
    /// Releases a file from a template: an HTML page has its placeholders expanded (and
    /// <c>source.html</c> becomes a suite of pages); anything else is copied as it is.
    /// </summary>
    private void ReleaseFileIntoWebsite(TextStream? name, TextStream? t, TextStream? sub)
    {
        var P = releaseFolder;
        if (sub is not null) P = Pathnames.Down(P, sub);
        var writeTo = Filenames.In(P, name);

        var from = FindFileInSpecificTemplate(t, name);
        if (from is null)
        {
            BlorbError1S("unable to find file in website template", name);
            return;
        }

        if (Filenames.GuessFormat(writeTo) == FileFormat.Html)
        {
            PlaceholdersSetTo(Str.Literal("TEMPLATE"), t, 0);
            if (verboseMode) f.Print("! Web page %S from template %S\n", name, t);
            if (Str.EqWideString(name, "source.html"))
                WebCopySource(from, releaseFolder);
            else
                WebCopy(from, writeTo);
        }
        else
        {
            if (verboseMode) f.Print("! Binary file %S from template %S\n", name, t);
            BinaryFiles.Copy(f, from, writeTo, false);
        }
    }

    /// <summary>Links on the home page to the public released resources.</summary>
    private void AddLinksToRequestedResources(TextStream? OUT)
    {
        for (var i = 0; i < requests.Count; i++)
        {
            var req = requests[i];
            if (req.Private) continue;
            switch (req.WhatIsRequested)
            {
                case WebsiteReq: break;
                case InterpreterReq:
                    f.WriteTo(OUT, "<li>");
                    DownloadLink(OUT, Str.Literal("Play In-Browser"), null, Str.Literal("play.html"), Str.Literal("link"));
                    f.WriteTo(OUT, "</li>");
                    break;
                case SourceReq:
                    f.WriteTo(OUT, "<li>");
                    DownloadLink(OUT, Str.Literal("Source Text"), null, Str.Literal("source.html"), Str.Literal("link"));
                    f.WriteTo(OUT, "</li>");
                    break;
                case SolutionReq:
                    f.WriteTo(OUT, "<li>");
                    DownloadLink(OUT, Str.Literal("Solution"), null, Str.Literal("solution.txt"), Str.Literal("link"));
                    f.WriteTo(OUT, "</li>");
                    break;
                case IfictionReq:
                    f.WriteTo(OUT, "<li>");
                    DownloadLink(OUT, Str.Literal("Library Card"), null, Str.Literal("iFiction.xml"), Str.Literal("link"));
                    f.WriteTo(OUT, "</li>");
                    break;
            }
        }
    }

    /// <summary>
    /// Tells the Inform application where to copy the Blorb file. Upstream leaves the copy
    /// to the application, though the release may need it there straight away (an
    /// in-browser interpreter encodes it); Quiddity also makes the copy itself, so that a
    /// release from the command line is complete. If the copy cannot be made (the story's
    /// title may not make a legal filename on the platform), the run goes on as upstream's.
    /// </summary>
    private void DeclareWhereBlorbShouldBeCopied(Pathname path)
    {
        var leaf = PlaceholdersRead(Str.Literal("STORYFILE")) ?? Str.Literal("Story");
        var to = Filenames.In(path, leaf);
        f.Print("Copy blorb to: [[%f]]\n", to);
        Pathnames.CreateInFileSystem(f, path);
        BinaryFiles.Copy(f, blorbFilename, to, true);
    }

    /// <summary>The HTML listing what was released, for the status page, added to a placeholder.</summary>
    private void ReportRequestedMaterial(TextStream ph)
    {
        if (releaseFolder is null) return;

        bool launchWebsite = false, launchPlay = false;

        PlaceholdersAppendTo(ph, Str.Literal("<ul>"));
        // Itemise the blorb file, possibly mentioning pictures and sounds
        if (noPicturesIncluded > 1 || noSoundsIncluded > 0 || noDataFilesIncluded > 0)
            PlaceholdersAppendTo(ph,
                Str.Literal("<li>The blorb file <b>[STORYFILE]</b> ([BLORBFILESIZE]K in size, "
                    + "including [BLORBFILEPICTURES] figures(s), [BLORBFILESOUNDS] "
                    + "sound(s) and [BLORBFILEDATAFILES] data files(s))</li>"));
        else
            PlaceholdersAppendTo(ph, Str.Literal("<li>The blorb file <b>[STORYFILE]</b> ([BLORBFILESIZE]K in size)</li>"));
        // Itemise the website, mentioning how many pages it has
        if (CountRequestsOfType(WebsiteReq) > 0)
        {
            PlaceholdersAppendTo(ph, Str.Literal("<li>A website (generated from the [TEMPLATE] template) of "));
            var pcount = Str.New();
            f.WriteTo(pcount, "%d page%s", htmlPagesCreated, htmlPagesCreated != 1 ? "s" : "");
            PlaceholdersAppendTo(ph, pcount);
            PlaceholdersAppendTo(ph, Str.Literal("</li>"));
            launchWebsite = true;
        }
        // Itemise the interpreter
        if (CountRequestsOfType(InterpreterReq) > 0)
        {
            launchPlay = true;
            PlaceholdersAppendTo(ph, Str.Literal("<li>A play-in-browser page (generated from the [INTERPRETER] interpreter)</li>"));
        }
        // Itemise the library card
        if (CountRequestsOfType(IfictionReq) > 0)
            PlaceholdersAppendTo(ph, Str.Literal("<li>The library card (stored as an iFiction record)</li>"));
        // Itemise the solution file
        if (CountRequestsOfType(SolutionReq) > 0)
            PlaceholdersAppendTo(ph, Str.Literal("<li>A solution file</li>"));
        // Itemise the source text
        if (CountRequestsOfType(SourceReq) > 0)
        {
            if (sourceHtmlPagesCreated > 0)
            {
                PlaceholdersAppendTo(ph, Str.Literal("<li>The source text (as plain text and as "));
                var pcount = Str.New();
                f.WriteTo(pcount, "%d web page%s",
                    sourceHtmlPagesCreated, sourceHtmlPagesCreated != 1 ? "s" : "");
                PlaceholdersAppendTo(ph, pcount);
                PlaceholdersAppendTo(ph, Str.Literal(")</li>"));
            }
        }
        if (CountRequestsOfType(ReleaseSourceReq) > 0)
            PlaceholdersAppendTo(ph, Str.Literal("<li>The source text (as part of the website)</li>"));
        // Itemise auxiliary files in a sub-list
        if (CountRequestsOfType(CopyReq) > 0)
        {
            PlaceholdersAppendTo(ph, Str.Literal("<li>The following additional file(s):<ul>"));
            foreach (var req in requests)
                if (req.WhatIsRequested == CopyReq)
                {
                    var leafname = req.Details2;
                    PlaceholdersAppendTo(ph, Str.Literal("<li>"));
                    PlaceholdersAppendTo(ph, leafname);
                    if (req.OutcomeData >= 4096)
                    {
                        var filesize = Str.New();
                        f.WriteTo(filesize, " (%dK)", req.OutcomeData / 1024);
                        PlaceholdersAppendTo(ph, filesize);
                    }
                    else if (req.OutcomeData >= 0)
                    {
                        var filesize = Str.New();
                        f.WriteTo(filesize, " (%d byte%s)",
                            req.OutcomeData, req.OutcomeData != 1 ? "s" : "");
                        PlaceholdersAppendTo(ph, filesize);
                    }
                    if (!Str.EqWideString(req.Details3, "--"))
                    {
                        PlaceholdersAppendTo(ph, Str.Literal(" to subfolder "));
                        PlaceholdersAppendTo(ph, req.Details3);
                    }
                    PlaceholdersAppendTo(ph, Str.Literal("</li>"));
                }
            PlaceholdersAppendTo(ph, Str.Literal("</ul></li>"));
        }
        PlaceholdersAppendTo(ph, Str.Literal("</ul>"));
        if (launchWebsite || launchPlay)
        {
            // Give a centred line of links to the main web pages produced
            PlaceholdersAppendTo(ph, Str.Literal("<p><center>"));
            if (launchWebsite)
                PlaceholdersAppendTo(ph,
                    Str.Literal("<a href=\"javascript:window.Project."
                        + "openUrl('file://[**MATERIALSFOLDERPATHOPEN]/Release/index.html')\">"
                        + "<img src='inform:/outcome_images/browse.png' border=0></a> home page"));
            if (launchWebsite && launchPlay)
                PlaceholdersAppendTo(ph, Str.Literal(" : "));
            if (launchPlay)
                PlaceholdersAppendTo(ph,
                    Str.Literal("<a href=\"javascript:window.Project."
                        + "openUrl('file://[**MATERIALSFOLDERPATHOPEN]/Release/play.html')\">"
                        + "<img src='inform:/outcome_images/browse.png' border=0></a> play-in-browser page"));
            PlaceholdersAppendTo(ph, Str.Literal("</center></p>"));
        }

        // Add in links to release instructions from Inform source text
        var count = 0;
        foreach (var req in requests)
            if (req.WhatIsRequested == InstructionReq)
            {
                if (count == 0)
                    PlaceholdersAppendTo(ph, Str.Literal("<p>The source text gives release instructions "));
                else
                    PlaceholdersAppendTo(ph, Str.Literal(" and "));
                PlaceholdersAppendTo(ph, req.Details1);
                PlaceholdersAppendTo(ph, Str.Literal(" here"));
                count++;
            }
        if (count > 0)
            PlaceholdersAppendTo(ph, Str.Literal(".</p>"));

        // Add in advertisements for features Inform would like to offer
        count = 0;
        foreach (var req in requests)
            if (req.WhatIsRequested == AlternativeReq)
            {
                if (count == 0)
                    PlaceholdersAppendTo(ph,
                        Str.Literal("<p>Here are some other possibilities you might want to consider:<p><ul>"));
                PlaceholdersAppendTo(ph, Str.Literal("<li>"));
                PlaceholdersAppendTo(ph, req.Details1);
                PlaceholdersAppendTo(ph, Str.Literal("</li>"));
                count++;
            }
        if (count > 0)
            PlaceholdersAppendTo(ph, Str.Literal("</ul></p>"));
    }

    private int CountRequestsOfType(int t) => requests.Count(r => r.WhatIsRequested == t);
}
