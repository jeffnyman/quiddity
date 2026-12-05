// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Documentation Compiler.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// A set of documentation, such as for a project, a tool, an extension or a kit,
/// compiled into a Markdown tree (upstream's <c>compiled_documentation</c>).
/// </summary>
public sealed class CompiledDocumentation
{
    /// <summary>The supervisor module which compiled this.</summary>
    public SupervisorModule Supervisor { get; internal set; } = null!;

    public TextStream Title = null!;

    /// <summary>The extension documented, if this is for an extension.</summary>
    public InformExtension? AssociatedExtension;

    /// <summary>The extension containing the kit documented, if this is for a kit inside an extension.</summary>
    public InformExtension? WithinExtension;

    /// <summary>Where the documentation source is.</summary>
    public Pathname? Domain;

    public List<CdSourceFile> SourceFiles = [];
    public List<CdLayoutError> LayoutErrors = [];
    public List<CdImage> Images = [];
    public TextStream ImagesUrl = null!;
    public bool CompiledFromExtensionScrap;
    public List<CdVolume> Volumes = [];
    public TextStream ContentsUrlPattern = null!;
    public bool DuplexContentsPage;
    public TextStream? XrefsFilePattern;
    public TextStream? ManifestFilePattern;
    public MarkdownItem? MarkdownContent;
    public MdLinksDictionary LinkReferences = null!;
    public bool Empty;
    public List<IfmExample> Examples = [];
    public TextStream ExampleUrlPattern = null!;

    /// <summary>The alternative being numbered.</summary>
    public bool ExamplesLettered;

    public List<SatelliteTestCase> Cases = [];
    public bool[] IncludeIndex = new bool[DocumentationCompiler.NoCdIndexes];
    public TextStream[] IndexTitle = new TextStream[DocumentationCompiler.NoCdIndexes];
    public TextStream[] IndexUrlPattern = new TextStream[DocumentationCompiler.NoCdIndexes];

    /// <summary>For indexing the volumes in this documentation.</summary>
    public CdIndexingData Id = null!;
}

/// <summary>A file of Markdown read to compile the volumes (upstream's <c>cd_source_file</c>).</summary>
public sealed class CdSourceFile
{
    public TextStream Leafname = null!;
    public Filename AsFilename = null!;

    /// <summary>How many page-sets in the layout account for this file.</summary>
    public int Used;
}

/// <summary>A volume of documentation (upstream's <c>cd_volume</c>).</summary>
public sealed class CdVolume
{
    public TextStream Title = null!;
    public TextStream Label = null!;
    public TextStream HomeUrl = null!;

    /// <summary>Markdown source leafnames.</summary>
    public List<TextStream> SourceFiles = [];

    public List<CdPageset> Pagesets = [];
    public MarkdownItem? VolumeItem;
}

/// <summary>
/// One or more pages of a volume, made from one source (upstream's <c>cd_pageset</c>).
/// </summary>
public sealed class CdPageset
{
    public TextStream SourceSpecification = null!;
    public TextStream PageSpecification = null!;
    public TextStream? NonfileContent;

    /// <summary>One of the <c>*Pagesetbreaking</c> constants.</summary>
    public int Breaking;
}

/// <summary>An error in a contents or sitemap file (upstream's <c>cd_layout_error</c>).</summary>
public sealed class CdLayoutError
{
    public TextStream Message = null!;
    public TextStream Line = null!;
    public int LineNumber;
}

/// <summary>An image file used by documentation (upstream's <c>cd_image</c>).</summary>
public sealed class CdImage
{
    public Filename Source = null!;
    public TextStream FinalLeafname = null!;
    public TextStream? Prefix;
    public TextStream CorrectUrl = null!;
    public bool Used;
}

/// <summary>An example or a test case (upstream's <c>satellite_test_case</c>).</summary>
public sealed class SatelliteTestCase
{
    public bool IsExample;

    /// <summary>Null for a test case which is not an example.</summary>
    public IfmExample? AsExample;

    public TextStream? OwningHeading;
    public object? OwningNode;
    public CompiledDocumentation Owner = null!;
    public TextStream ShortName = null!;
    public Filename TestFile = null!;
    public Filename? IdealTranscript;
    public TextStream VisibleDocumentation = null!;
    public List<MarkdownItem> ExampleErrors = [];
    public MarkdownItem? PrimaryPlacement;
    public MarkdownItem? SecondaryPlacement;
}

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>cd_being_watched_for_image_use</c>.</summary>
    internal CompiledDocumentation? CdBeingWatchedForImageUse;

    /// <summary>
    /// The text <c>Documentation.md</c>, standing for upstream's string literal
    /// <c>I"Documentation.md"</c>, which every use of that literal in this chapter shares:
    /// see <see cref="DocumentationCompiler.CloseDocumentationMdLiteral"/>.
    /// </summary>
    internal TextStream DocumentationMdLiteral => documentationMdLiteral ??= Str.NewFromWideString("Documentation.md");

    private TextStream? documentationMdLiteral;

    /// <summary>Whether <see cref="DocumentationMdLiteral"/> has been closed.</summary>
    internal bool DocumentationMdLiteralClosed;

    /// <summary>
    /// Installs the calls which foundation's Markdown code makes into this section when
    /// the supervisor module is present (upstream's code under <c>#ifdef SUPERVISOR_MODULE</c>
    /// in the foundation module).
    /// </summary>
    private void InstallDocumentationHooks()
    {
        Foundation.Markdown.InlineParser.NotifyImageUse = URL => DocumentationCompiler.NotifyImageUse(this, URL);
        Foundation.Markdown.Variations.HomeUrlAtVolumeItem = DocumentationCompiler.HomeUrlAtVolumeItem;
    }
}

/// <summary>Upstream's <c>DocumentationCompiler::</c>: compiling documentation into a Markdown tree.</summary>
public static class DocumentationCompiler
{
    public const int NoCdIndexes = 4;
    public const int AlphabeticalEgIndex = 0;
    public const int NumericalEgIndex = 1;
    public const int ThematicEgIndex = 2;
    public const int GeneralIndex = 3;

    public const int NoPagesetbreaking = 1;
    public const int SectionPagesetbreaking = 2;
    public const int ChapterPagesetbreaking = 3;

    /// <summary>Compiles from a single one-off file.</summary>
    public static CompiledDocumentation CompileFromFile(SupervisorModule s, Filename F,
        InformExtension? associatedExtension, Filename? sitemap)
    {
        var temp = Str.New();
        TextFiles.WriteFileContents(s.Foundation, temp, F);
        return CompileFromText(s, temp, associatedExtension, sitemap);
    }

    /// <summary>Compiles from a fragment of text, such as the torn-off documentation of a single-file extension.</summary>
    public static CompiledDocumentation CompileFromText(SupervisorModule s, TextStream? scrap,
        InformExtension? associatedExtension, Filename? sitemap)
    {
        s.Explain(1, "(compiling documentation: %d chars)\n", Str.Len(scrap));
        var cd = NewCd(s, null, associatedExtension, sitemap);
        cd.CompiledFromExtensionScrap = true;
        var vol = cd.Volumes[0];
        var page = vol.Pagesets[0];
        page.NonfileContent = scrap;
        CompileInner(cd);
        return cd;
    }

    /// <summary>
    /// Compiles from a directory holding Markdown files and other resources, as for the
    /// Inform manuals, or a directory-format extension.
    /// </summary>
    public static CompiledDocumentation CompileFromPath(SupervisorModule s, Pathname P,
        InformExtension? associatedExtension, Filename? sitemap)
    {
        var cd = NewCd(s, P, associatedExtension, sitemap);
        CompileInner(cd);
        return cd;
    }

    public static CdVolume AddVolume(CompiledDocumentation cd, TextStream? title, TextStream? label, TextStream? homeUrl)
    {
        var vol = new CdVolume
        {
            Title = Str.Duplicate(title),
            Label = Str.Duplicate(label),
            HomeUrl = Str.Duplicate(homeUrl),
            VolumeItem = null,
        };
        cd.Volumes.Add(vol);
        return vol;
    }

    public static CdVolume? FindVolume(CompiledDocumentation cd, TextStream? title)
    {
        var toMatch = Str.Duplicate(title);
        if (Str.GetFirstChar(toMatch) == '"' && Str.GetLastChar(toMatch) == '"')
        {
            Str.DeleteFirstCharacter(toMatch);
            Str.DeleteLastCharacter(toMatch);
        }
        foreach (var V in cd.Volumes)
            if (Str.EqInsensitive(toMatch, V.Title) || Str.EqInsensitive(toMatch, V.Label))
                return V;
        return null;
    }

    public static TextStream HomeUrlAtVolumeItem(MarkdownItem? vol)
    {
        if (vol is null || vol.Type != Mit.Volume || vol.UserState is not CdVolume cdv) return Str.Literal("index.html");
        return cdv.HomeUrl;
    }

    public static TextStream TitleAtVolumeItem(CompiledDocumentation cd, MarkdownItem? vol)
    {
        if (vol is null || vol.Type != Mit.Volume || vol.UserState is not CdVolume cdv) return cd.Title;
        return cdv.Title;
    }

    public static CdPageset AddPage(CdVolume vol, TextStream? src, TextStream? dest, int breaking)
    {
        var pages = new CdPageset
        {
            SourceSpecification = Str.Duplicate(src),
            PageSpecification = Str.Duplicate(dest),
            NonfileContent = null,
            Breaking = breaking,
        };
        vol.Pagesets.Add(pages);
        return pages;
    }

    public static void LayoutError(CompiledDocumentation cd, TextStream? msg, TextStream? line, TextFilePosition tfp)
    {
        var err = new CdLayoutError
        {
            Message = Str.Duplicate(msg),
            Line = Str.Duplicate(line),
            LineNumber = tfp.LineCount,
        };
        cd.LayoutErrors.Add(err);
    }

    private static void LayoutError(CompiledDocumentation cd, string msg, TextStream? line, TextFilePosition tfp) =>
        LayoutError(cd, Str.Literal(msg), line, tfp);

    /// <summary>
    /// Writes a list of the errors in the layout into the index page, if there are any,
    /// and returns whether there were; if so, no documentation is produced.
    /// </summary>
    public static bool Scold(TextStream? OUT, CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        var badOnes = 0;
        foreach (var cdsf in cd.SourceFiles)
            if (cdsf.Used != 1)
                badOnes++;
        if (badOnes > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.WriteTo(OUT, "No documentation has been produced because the Markdown file(s) " +
                "provided did not tally:");
            f.Html.Close(OUT, "p");
            f.Html.OpenTag(OUT, "ul");
            foreach (var cdsf in cd.SourceFiles)
                if (cdsf.Used != 1)
                {
                    f.Html.OpenTag(OUT, "li");
                    f.WriteTo(OUT, "The file '%S' ", cdsf.Leafname);
                    if (cdsf.Used == 0) f.WriteTo(OUT, "is not part of the layout");
                    else f.WriteTo(OUT, "is ambiguous, matching multiple page-sets in the layout");
                    f.Html.Close(OUT, "li");
                }
            f.Html.Close(OUT, "ul");
            return true;
        }
        if (cd.LayoutErrors.Count == 0) return false;
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "No documentation has been produced because the 'contents.txt' or 'sitemap.txt' file was invalid:");
        f.Html.Close(OUT, "p");
        f.Html.OpenTag(OUT, "ul");
        foreach (var err in cd.LayoutErrors)
        {
            f.Html.OpenTag(OUT, "li");
            f.WriteTo(OUT, "Line %d: ", err.LineNumber);
            f.Html.OpenTag(OUT, "code");
            f.WriteTo(OUT, "%S", err.Line);
            f.Html.Close(OUT, "code");
            f.Html.Tag(OUT, "br");
            f.WriteTo(OUT, "%S", err.Message);
            f.Html.Close(OUT, "li");
        }
        f.Html.Close(OUT, "ul");
        return true;
    }

    public static void AddImages(CompiledDocumentation cd, Pathname figures, TextStream? prefix)
    {
        var f = cd.Supervisor.Foundation;
        var L = Directories.Listing(cd.Supervisor.Foundation, figures);
        foreach (var entry in L)
        {
            if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var cdim = new CdImage { Source = Filenames.In(figures, entry) };
                for (var i = 0; i < Str.Len(entry); i++)
                    Str.PutAt(entry, i, Characters.ToLower(Str.GetAt(entry, i)));
                cdim.FinalLeafname = Str.Duplicate(entry);
                cdim.CorrectUrl = Str.New();
                if (Str.Len(prefix) > 0) f.WriteTo(cdim.CorrectUrl, "%S/%S", prefix, entry);
                else f.WriteTo(cdim.CorrectUrl, "%S", entry);
                cdim.Prefix = Str.Duplicate(prefix);
                cdim.Used = false;
                cd.Images.Add(cdim);
                f.Markdown.Create(cd.LinkReferences, Str.Duplicate(entry), cdim.CorrectUrl, null);
            }
        }
    }

    public static void WatchImageUse(SupervisorModule s, CompiledDocumentation? cd) => s.CdBeingWatchedForImageUse = cd;

    public static void NotifyImageUse(SupervisorModule s, TextStream? URL)
    {
        var cd = s.CdBeingWatchedForImageUse;
        if (cd is not null)
            foreach (var cdim in cd.Images)
                if (Str.Eq(URL, cdim.CorrectUrl))
                    cdim.Used = true;
    }

    public static CompiledDocumentation NewCd(SupervisorModule s, Pathname? P,
        InformExtension? associatedExtension, Filename? sitemap)
    {
        var f = s.Foundation;
        var cd = new CompiledDocumentation { Supervisor = s };

        // Initialise the cd structure:
        cd.Title = Str.New();
        cd.AssociatedExtension = associatedExtension;
        if (cd.AssociatedExtension is not null)
            f.WriteTo(cd.Title, "%X", cd.AssociatedExtension.AsCopy.Edition.Work);
        cd.WithinExtension = null;
        cd.MarkdownContent = null;
        cd.LinkReferences = Markdown.NewLinksDictionary();
        cd.Empty = false;
        cd.Id = IndexingData.NewIndexingData();
        cd.ExamplesLettered = true;
        cd.ExampleUrlPattern = Str.Literal("eg_#.html");
        cd.ContentsUrlPattern = Str.Literal("index.html");
        cd.XrefsFilePattern = null;
        cd.ManifestFilePattern = null;
        cd.IndexUrlPattern[AlphabeticalEgIndex] = Str.Literal("alphabetical_index.html");
        cd.IndexUrlPattern[NumericalEgIndex] = Str.Literal("numerical_index.html");
        cd.IndexUrlPattern[ThematicEgIndex] = Str.Literal("thematic_index.html");
        cd.IndexUrlPattern[GeneralIndex] = Str.Literal("general_index.html");
        cd.IndexTitle[AlphabeticalEgIndex] = Str.Literal("Examples in Alphabetical Order");
        cd.IndexTitle[NumericalEgIndex] = Str.Literal("Examples by Number");
        cd.IndexTitle[ThematicEgIndex] = Str.Literal("Examples by Theme");
        cd.IndexTitle[GeneralIndex] = Str.Literal("Index");
        cd.CompiledFromExtensionScrap = false;
        cd.DuplexContentsPage = false;
        cd.Domain = P;
        cd.ImagesUrl = Str.Literal("images");

        if (P is not null)
        {
            CdSourceFile? documentationMdCdsf = null;
            // Find the possible Markdown source files:
            var L = Directories.Listing(s.Foundation, P);
            foreach (var entry in L)
            {
                if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
                {
                    if (Str.EndsWith(entry, Str.Literal(".md")) || Str.EndsWith(entry, Str.Literal(".MD")))
                    {
                        var cdsf = new CdSourceFile
                        {
                            Leafname = Str.Duplicate(entry),
                            AsFilename = Filenames.In(P, entry),
                            Used = 0,
                        };
                        cd.SourceFiles.Add(cdsf);
                        if (Str.EqInsensitive(entry, s.DocumentationMdLiteral))
                            documentationMdCdsf = cdsf;
                    }
                }
            }
            // Read the contents and sitemap files, if they exist:
            var layoutFile = Filenames.In(P, Str.Literal("contents.txt"));
            if (TextFiles.Exists(s.Foundation, layoutFile))
                TextFiles.Read(f, layoutFile, false, "can't open contents file", true, ReadContentsHelper, null, cd);
            else if (documentationMdCdsf is not null) documentationMdCdsf.Used = 1;
            sitemap ??= Filenames.In(P, Str.Literal("sitemap.txt"));
            if (TextFiles.Exists(s.Foundation, sitemap))
                TextFiles.Read(f, sitemap, false, "can't open sitemap file", true, ReadSitemapHelper, null, cd);
            AddImages(cd, Pathnames.Down(P, Str.Literal("Images")), cd.ImagesUrl);
        }
        IndexingData.AddDefaultCategories(cd);
        if (cd.Volumes.Count == 0)
        {
            var implied = AddVolume(cd, cd.Title, null, Str.Literal("index.html"));
            implied.SourceFiles.Add(s.DocumentationMdLiteral);
        }
        foreach (var V in cd.Volumes)
        {
            if (V.SourceFiles.Count > 0 && V.Pagesets.Count == 0)
            {
                foreach (var sf in V.SourceFiles)
                {
                    var dest = Str.New();
                    if (cd.Volumes.Count > 1) f.WriteTo(dest, "%S_", V.Label);
                    f.WriteTo(dest, "chapter#.html");
                    AddPage(V, sf, dest, ChapterPagesetbreaking);
                }
            }
        }
        return cd;
    }

    public static void ReadContentsHelper(TextStream cl, TextFilePosition tfp, CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        Str.TrimWhiteSpace(cl);
        var mr = new MatchResults();
        if (Regexp.Match(mr, cl, " *#%c*")) return;
        if (Regexp.Match(mr, cl, " *")) return;
        if (Regexp.Match(mr, cl, " *text: *(%c*?)"))
        {
            // Act on a text declaration:
            var src = cd.Supervisor.DocumentationMdLiteral;
            var mr2 = new MatchResults();
            if (Regexp.Match(mr2, mr.Exp[0], "\"(%c*?.md)\""))
                src = Str.Duplicate(mr2.Exp[0]);
            else if (Regexp.Match(mr2, mr.Exp[0], "\"(%c*?)\""))
                LayoutError(cd, "source file must have filename extension '.md'", cl, tfp);
            else
                LayoutError(cd, "unknown syntax in layout file", cl, tfp);

            var slashCount = 0;
            for (var i = 0; i < Str.Len(src); i++)
            {
                var c = Str.GetAt(src, i);
                if (c == '/' || c == '\\') slashCount++;
            }
            if (slashCount > 0) LayoutError(cd, "text source cannot contain slash characters", cl, tfp);

            var starCount1 = 0;
            for (var i = 0; i < Str.Len(src); i++)
                if (Str.GetAt(src, i) == '*') starCount1++;
            if (starCount1 > 1) LayoutError(cd, "source can contain at most one '*'", cl, tfp);

            CdVolume? lastVol = null;
            foreach (var vol in cd.Volumes) lastVol = vol;
            lastVol ??= AddVolume(cd, cd.Title, null, Str.Literal("index.html"));

            if (cd.SourceFiles.Count > 0)
            {
                var counter = 0;
                foreach (var cdsf in cd.SourceFiles)
                {
                    var entry = cdsf.Leafname;
                    var prefixMustBe = Str.New();
                    var suffixMustBe = Str.New();
                    if (starCount1 == 0) f.WriteTo(prefixMustBe, "%S", src);
                    else
                    {
                        for (int i = 0, seg = 1; i < Str.Len(src); i++)
                            if (Str.GetAt(src, i) == '*') seg++;
                            else if (seg == 1) Streams.PutC(Str.GetAt(src, i), prefixMustBe);
                            else if (seg == 2) Streams.PutC(Str.GetAt(src, i), suffixMustBe);
                    }
                    if (Str.BeginsWith(entry, prefixMustBe) && Str.EndsWith(entry, suffixMustBe))
                    {
                        lastVol.SourceFiles.Add(entry);
                        counter++;
                        cdsf.Used++;
                    }
                }
                if (counter == 0) LayoutError(cd, "no Markdown file has a name matching this source", cl, tfp);
            }
            else
            {
                lastVol.SourceFiles.Add(cd.Supervisor.DocumentationMdLiteral);
            }
            // Upstream then discards the text src, which closes it even when it is the
            // literal rather than a copy of the name given.
            if (src == cd.Supervisor.DocumentationMdLiteral) CloseDocumentationMdLiteral(cd.Supervisor);
        }
        else if (Regexp.Match(mr, cl, " *volume: *\"(%c*?)\" or \"(%C+)\""))
        {
            AddVolume(cd, mr.Exp[0], mr.Exp[1], null);
        }
        else if (Regexp.Match(mr, cl, " *index notation: *(%c*?)"))
        {
            if (!IndexingData.ParseCategoryCommand(cd, mr.Exp[0]))
                LayoutError(cd, "bad indexing notation", cl, tfp);
        }
        else
        {
            LayoutError(cd, "unknown syntax in content.txt file", cl, tfp);
        }
    }

    /// <summary>
    /// Upstream discards the source text of a declaration such as <c>text: "X.md"</c>
    /// once it has acted on it; when the declaration is malformed, that text is still
    /// the string literal <c>I"Documentation.md"</c>, which all the uses of that literal
    /// share. Closing a literal frees its memory, after which it reads as the same
    /// number of zero characters, and closing it again is an internal error. Quiddity
    /// reproduces this for the uses in this chapter, which are all of them.
    /// </summary>
    public static void CloseDocumentationMdLiteral(SupervisorModule s)
    {
        if (s.DocumentationMdLiteralClosed) InternalErrorException.Raise("stream closed twice");
        s.DocumentationMdLiteralClosed = true;
        var literal = s.DocumentationMdLiteral;
        var n = Str.Len(literal);
        Str.Clear(literal);
        for (var i = 0; i < n; i++) Streams.PutC(0, literal);
    }

    public static void ReadSitemapHelper(TextStream cl, TextFilePosition tfp, CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        Str.TrimWhiteSpace(cl);
        var mr = new MatchResults();
        if (Regexp.Match(mr, cl, " *#%c*")) return;
        if (Regexp.Match(mr, cl, " *")) return;
        if (Regexp.Match(mr, cl, " *cross-references: to \"(%c*)\""))
        {
            cd.XrefsFilePattern = Str.Duplicate(mr.Exp[0]);
        }
        else if (Regexp.Match(mr, cl, " *manifest: to \"(%c*)\""))
        {
            cd.ManifestFilePattern = Str.Duplicate(mr.Exp[0]);
        }
        else if (Regexp.Match(mr, cl, " *images: to \"(%c*)\""))
        {
            cd.ImagesUrl = Str.Duplicate(mr.Exp[0]);
        }
        else if (Regexp.Match(mr, cl, " *contents: *(%c+?) to \"(%c*)\""))
        {
            if (Str.Eq(mr.Exp[0], Str.Literal("standard"))) cd.DuplexContentsPage = false;
            else if (Str.Eq(mr.Exp[0], Str.Literal("duplex"))) cd.DuplexContentsPage = true;
            else LayoutError(cd, "'contents:' must be 'standard' or 'duplex'", cl, tfp);
            cd.ContentsUrlPattern = Str.Duplicate(mr.Exp[1]);
        }
        else if (Regexp.Match(mr, cl, " *examples: *(%c+?) to \"(%c*)\""))
        {
            if (Str.Eq(mr.Exp[0], Str.Literal("lettered"))) cd.ExamplesLettered = true;
            else if (Str.Eq(mr.Exp[0], Str.Literal("numbered"))) cd.ExamplesLettered = false;
            else LayoutError(cd, "'examples:' must be 'lettered' or 'numbered'", cl, tfp);
            cd.ExampleUrlPattern = Str.Duplicate(mr.Exp[1]);
        }
        else if (Regexp.Match(mr, cl, " *pages: *(%c*?) *"))
        {
            ActOnPageSetDeclaration(cd, mr, cl, tfp);
        }
        else if (Regexp.Match(mr, cl, " *volume contents: *\"(%c*?)\" to \"(%c*?)\""))
        {
            if (Str.Eq(mr.Exp[1], Str.Literal("index.html")))
                LayoutError(cd, "a volume home page cannot be 'index.html'", cl, tfp);
            var V = FindVolume(cd, mr.Exp[0]);
            if (V is not null) V.HomeUrl = Str.Duplicate(mr.Exp[1]);
            else LayoutError(cd, "unknown volume in sitemap file", cl, tfp);
        }
        else if (Regexp.Match(mr, cl, " *alphabetical index: *\"(%c*?)\" to \"(%c*?)\" *"))
        {
            cd.IndexTitle[AlphabeticalEgIndex] = Str.Duplicate(mr.Exp[0]);
            cd.IndexUrlPattern[AlphabeticalEgIndex] = Str.Duplicate(mr.Exp[1]);
            cd.IncludeIndex[AlphabeticalEgIndex] = true;
        }
        else if (Regexp.Match(mr, cl, " *numerical index: *\"(%c*?)\" to \"(%c*?)\" *"))
        {
            cd.IndexTitle[NumericalEgIndex] = Str.Duplicate(mr.Exp[0]);
            cd.IndexUrlPattern[NumericalEgIndex] = Str.Duplicate(mr.Exp[1]);
            cd.IncludeIndex[NumericalEgIndex] = true;
        }
        else if (Regexp.Match(mr, cl, " *thematic index: *\"(%c*?)\" to \"(%c*?)\" *"))
        {
            cd.IndexTitle[ThematicEgIndex] = Str.Duplicate(mr.Exp[0]);
            cd.IndexUrlPattern[ThematicEgIndex] = Str.Duplicate(mr.Exp[1]);
            cd.IncludeIndex[ThematicEgIndex] = true;
        }
        else if (Regexp.Match(mr, cl, " *general index: *\"(%c*?)\" to \"(%c*?)\" *"))
        {
            cd.IndexTitle[GeneralIndex] = Str.Duplicate(mr.Exp[0]);
            cd.IndexUrlPattern[GeneralIndex] = Str.Duplicate(mr.Exp[1]);
            cd.IncludeIndex[GeneralIndex] = true;
        }
        else
        {
            LayoutError(cd, "unknown syntax in layout file", cl, tfp);
        }
    }

    private static void ActOnPageSetDeclaration(CompiledDocumentation cd, MatchResults mr, TextStream cl,
        TextFilePosition tfp)
    {
        var dest = Str.New();
        var breaking = NoPagesetbreaking;
        CdVolume? V = null;
        var set = mr.Exp[0];
        var mr2 = new MatchResults();
        if (Regexp.Match(mr2, set, "(%c*) to \"(%c*?.html)\""))
        {
            Str.Clear(dest);
            cd.Supervisor.Foundation.WriteTo(dest, "%S", mr2.Exp[1]);
            Str.Clear(set);
            cd.Supervisor.Foundation.WriteTo(set, "%S", mr2.Exp[0]);
        }
        else if (Regexp.Match(mr2, set, "(%c*) to \"(%c*?)\""))
        {
            LayoutError(cd, "destination file must have filename extension '.html'", cl, tfp);
        }
        if (Regexp.Match(mr2, set, "(%c*) by sections"))
        {
            breaking = SectionPagesetbreaking;
            Str.Clear(set);
            cd.Supervisor.Foundation.WriteTo(set, "%S", mr2.Exp[0]);
        }
        else if (Regexp.Match(mr2, set, "(%c*) by chapters"))
        {
            breaking = ChapterPagesetbreaking;
            Str.Clear(set);
            cd.Supervisor.Foundation.WriteTo(set, "%S", mr2.Exp[0]);
        }
        else if (Regexp.Match(mr2, set, "(%c*) by %c*"))
        {
            LayoutError(cd, "pages may be split only 'by sections' or 'by chapters'", cl, tfp);
            Str.Clear(set);
            cd.Supervisor.Foundation.WriteTo(set, "%S", mr2.Exp[0]);
        }
        if (Str.NeInsensitive(set, Str.Literal("all")))
        {
            V = FindVolume(cd, mr.Exp[0]);
            if (V is null)
            {
                var err = Str.New();
                cd.Supervisor.Foundation.WriteTo(err, "No such volume as '%S': list of known volumes =", mr.Exp[0]);
                foreach (var W in cd.Volumes) cd.Supervisor.Foundation.WriteTo(err, " '%S'", W.Title);
                LayoutError(cd, err, cl, tfp);
            }
        }

        var hashCount = 0;
        for (var i = 0; i < Str.Len(dest); i++) if (Str.GetAt(dest, i) == '#') hashCount++;
        if (hashCount == 0)
        {
            if (breaking != NoPagesetbreaking)
                LayoutError(cd, "destination must contain a '#' for where the chapter/section number goes", cl, tfp);
        }
        else if (hashCount == 1)
        {
            if (breaking == NoPagesetbreaking)
                LayoutError(cd, "destination can only contain a '#' when breaking by chapters or sections", cl, tfp);
        }
        else
        {
            LayoutError(cd,
                "destination can only contain only one '#', and only when breaking by chapters or sections", cl, tfp);
        }

        var slashCount = 0;
        for (var i = 0; i < Str.Len(dest); i++)
        {
            var c = Str.GetAt(dest, i);
            if (c == '/' || c == '\\') slashCount++;
        }
        if (slashCount > 0) LayoutError(cd, "no destination filename can (yet) contain slashes", cl, tfp);

        var starCount2 = 0;
        for (var i = 0; i < Str.Len(dest); i++) if (Str.GetAt(dest, i) == '*') starCount2++;
        if (starCount2 > 1) LayoutError(cd, "destination can contain at most one '*'", cl, tfp);

        foreach (var W in cd.Volumes)
        {
            if (V is null || V == W)
            {
                foreach (var sf in W.SourceFiles)
                {
                    var expandedDest = Str.New();
                    for (var i = 0; i < Str.Len(dest); i++)
                        if (Str.GetAt(dest, i) == '*')
                        {
                            for (var j = 0; j < Str.Len(sf) - 3; j++)
                                Streams.PutC(Str.GetAt(sf, j), expandedDest);
                        }
                        else
                        {
                            Streams.PutC(Str.GetAt(dest, i), expandedDest);
                        }
                    AddPage(W, sf, expandedDest, breaking);
                }
            }
        }
    }

    public static SatelliteTestCase NewSatellite(CompiledDocumentation cd, bool isEg, TextStream? shortName, Filename F)
    {
        var stc = new SatelliteTestCase
        {
            IsExample = isEg,
            AsExample = null,
            OwningHeading = null,
            OwningNode = null,
            Owner = cd,
            ShortName = Str.Duplicate(shortName),
            TestFile = F,
            IdealTranscript = null,
            VisibleDocumentation = Str.New(),
            PrimaryPlacement = null,
            SecondaryPlacement = null,
        };
        var idealLeafname = Str.New();
        cd.Supervisor.Foundation.WriteTo(idealLeafname, "%S-I.txt", stc.ShortName);
        var IF = Filenames.In(Filenames.Up(F), idealLeafname);
        if (TextFiles.Exists(cd.Supervisor.Foundation, IF)) stc.IdealTranscript = IF;
        cd.Cases.Add(stc);
        return stc;
    }

    /// <summary>Finds the examples in the <c>Examples</c> subdirectory and the tests in the <c>Tests</c> one.</summary>
    public static int DetectSatellites(CompiledDocumentation cd)
    {
        if (cd.Domain is not null)
        {
            ScanForExamples(cd, Pathnames.Down(cd.Domain, Str.Literal("Examples")), true);
            ScanForExamples(cd, Pathnames.Down(cd.Domain, Str.Literal("Tests")), false);
        }
        return cd.Cases.Count;
    }

    private static void ScanForExamples(CompiledDocumentation cd, Pathname EP, bool egs)
    {
        var D = Directories.Open(cd.Supervisor.Foundation, EP);
        if (D is null) return;
        // Upstream takes the entries in the order the file system lists them, which
        // decides the order of the examples, and so the numbering of those not placed
        // in a section; here they are taken in code-point order of their names, so that
        // the result does not depend on the file system.
        var entries = new List<TextStream>();
        for (var entry = Str.New(); Directories.Next(D, entry); entry = Str.New()) entries.Add(entry);
        Directories.Close(D);
        entries.Sort(Str.Cmp);
        foreach (var leafname in entries)
        {
            uint first = Str.GetFirstChar(leafname), last = Str.GetLastChar(leafname);
            if (Platform.IsFolderSeparator(last)) continue;
            if (first == '.') continue;
            if (first == '(') continue;
            var shortName = Str.New();
            var F = Filenames.In(EP, leafname);
            Filenames.WriteUnextendedLeafname(shortName, F);
            if (Str.GetAt(shortName, Str.Len(shortName) - 2) == '-' &&
                (Str.GetAt(shortName, Str.Len(shortName) - 1) == 'I'
                    || Str.GetAt(shortName, Str.Len(shortName) - 1) == 'i'
                    || Str.GetAt(shortName, Str.Len(shortName) - 1) == 'S'
                    || Str.GetAt(shortName, Str.Len(shortName) - 1) == 's'))
                continue;
            var stc = NewSatellite(cd, egs, shortName, F);
            if (stc.IsExample) ScanExample(cd, stc);
        }
    }

    /// <summary>The state of scanning an example file (upstream's <c>example_scanning_state</c>).</summary>
    public sealed class ExampleScanningState
    {
        public int StarCount;
        public TextStream? LongTitle;
        public TextStream BodyText = null!;
        public TextStream? Placement;
        public TextStream? RecipePlacement;
        public TextStream? Subtitle;
        public TextStream? Index;
        public TextStream? Desc;
        public List<MarkdownItem> Errors = [];
        public TextStream Scanning = null!;
        public bool PastHeader;
        public FoundationModule F = null!;
    }

    /// <summary>Scans an example for its header and content.</summary>
    private static void ScanExample(CompiledDocumentation cd, SatelliteTestCase stc)
    {
        var f = cd.Supervisor.Foundation;
        var ess = new ExampleScanningState
        {
            StarCount = 1,
            LongTitle = null,
            BodyText = Str.New(),
            Placement = null,
            RecipePlacement = null,
            Subtitle = null,
            Index = null,
            Desc = null,
            PastHeader = false,
            Scanning = Str.New(),
            F = f,
        };
        f.WriteTo(ess.Scanning, "%S", Filenames.GetLeafname(stc.TestFile));
        TextFiles.Read(f, stc.TestFile, false, "unable to read file of example", true, ReadExampleHelper, null, ess);
        CdVolume? primary = null;
        CdVolume? secondary = null;
        foreach (var vol in cd.Volumes)
        {
            if (primary is null) primary = vol;
            else secondary ??= vol;
        }
        if (Str.Len(ess.Placement) > 0 && primary is not null)
        {
            stc.PrimaryPlacement = InformFlavouredMarkdown.FindSection(primary.VolumeItem, ess.Placement);
            if (stc.PrimaryPlacement is null)
            {
                var err = Str.New();
                f.WriteTo(err, "example gives Location '%S', which is not the name of any section", ess.Placement);
                ExampleError(ess, err);
            }
        }
        if (Str.Len(ess.RecipePlacement) > 0 && secondary is not null)
        {
            stc.SecondaryPlacement = InformFlavouredMarkdown.FindSection(secondary.VolumeItem, ess.RecipePlacement);
            if (stc.SecondaryPlacement is null)
            {
                var err = Str.New();
                f.WriteTo(err, "example gives RecipeLocation '%S', which is not the name of any section",
                    ess.RecipePlacement);
                ExampleError(ess, err);
            }
        }
        if (Str.Len(ess.Desc) == 0)
            ExampleError(ess, Str.Literal("example does not give its Description"));
        var eg = f.Markdown.InformFlavoured.NewExample(ess.LongTitle, ess.Desc, ess.StarCount, cd.Examples.Count);
        eg.Cue = stc.PrimaryPlacement;
        eg.SecondaryCue = stc.SecondaryPlacement;
        eg.ExSubtitle = ess.Subtitle!;
        eg.ExIndex = ess.Index!;
        eg.PrimaryLabel = primary?.Label;
        eg.SecondaryLabel = secondary?.Label;
        cd.Examples.Add(eg);
        stc.AsExample = eg;
        stc.VisibleDocumentation = Str.Duplicate(ess.BodyText);
        stc.ExampleErrors = ess.Errors;
    }

    public static void ExampleError(ExampleScanningState ess, TextStream? text)
    {
        var err = Str.New();
        ess.F.WriteTo(err, "Example file '%S': %S", ess.Scanning, text);
        var E = ess.F.Markdown.InformFlavoured.ErrorItem(err);
        ess.Errors.Add(E);
    }

    public static void ReadExampleHelper(TextStream text, TextFilePosition tfp, ExampleScanningState ess)
    {
        if (tfp.LineCount == 1)
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, text, "Example *: *(%**) *(%c+?)") ||
                Regexp.Match(mr, text, "Example *- *(%**) *(%c+?)"))
            {
                ess.StarCount = Str.Len(mr.Exp[0]);
                if (ess.StarCount == 0)
                {
                    ExampleError(ess, Str.Literal(
                        "this example should be marked (before the title) '*', '**', '***' or '****' for difficulty"));
                    ess.StarCount = 1;
                }
                if (ess.StarCount > 4)
                {
                    ExampleError(ess, Str.Literal("four stars '****' is the maximum difficulty rating allowed"));
                    ess.StarCount = 4;
                }
                ess.LongTitle = Str.Duplicate(mr.Exp[1]);
            }
            else
            {
                ExampleError(ess, Str.Literal("titling line of example file is malformed"));
            }
        }
        else if (!ess.PastHeader)
        {
            if (Str.IsWhitespace(text)) { ess.PastHeader = true; return; }
            var mr = new MatchResults();
            if (Regexp.Match(mr, text, "(%C+?) *: *(%c+?)"))
            {
                if (Str.Eq(mr.Exp[0], Str.Literal("Location"))) ess.Placement = Str.Duplicate(mr.Exp[1]);
                else if (Str.Eq(mr.Exp[0], Str.Literal("RecipeLocation"))) ess.RecipePlacement = Str.Duplicate(mr.Exp[1]);
                else if (Str.Eq(mr.Exp[0], Str.Literal("Subtitle"))) ess.Subtitle = Str.Duplicate(mr.Exp[1]);
                else if (Str.Eq(mr.Exp[0], Str.Literal("Index"))) ess.Index = Str.Duplicate(mr.Exp[1]);
                else if (Str.Eq(mr.Exp[0], Str.Literal("Description"))) ess.Desc = Str.Duplicate(mr.Exp[1]);
            }
            else
            {
                ExampleError(ess, Str.Literal("header line of example file is malformed"));
            }
        }
        else
        {
            ess.F.WriteTo(ess.BodyText, "%S\n", text);
        }
    }

    /// <summary>
    /// Puts items into the Markdown tree marking where the examples are referred to:
    /// each example appears in the primary volume, and can also appear in the secondary.
    /// </summary>
    public static void PlaceExampleHeadingItems(CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        foreach (var stc in cd.Cases)
        {
            var eg = stc.AsExample;
            if (eg is null) continue;
            var egHeader = f.Markdown.NewItem(Mit.InformExampleHeading);
            eg.Header = egHeader;
            egHeader.UserState = eg;
            var md = stc.PrimaryPlacement;
            if (md is null)
            {
                md = cd.MarkdownContent;
                if (md is not null) md = md.Down;
                if (md is not null) md = md.Down;
                if (md is not null)
                {
                    if (md.Down is null) md.Down = egHeader;
                    else
                    {
                        md = md.Down;
                        while (md is not null && md.Next is not null) md = md.Next;
                        egHeader.Next = md!.Next;
                        md.Next = egHeader;
                    }
                }
            }
            else
            {
                if (md.Next is not null) md = md.Next;
                while (md is not null && SkippableItem(md.Next, eg)) md = md.Next;
                egHeader.Next = md!.Next;
                md.Next = egHeader;
            }
            if (stc.SecondaryPlacement is not null)
            {
                var egHeader2 = f.Markdown.NewItem(Mit.InformExampleHeading);
                eg.SecondaryHeader = egHeader2;
                egHeader2.UserState = eg;
                var md2 = stc.SecondaryPlacement;
                if (md2.Next is not null) md2 = md2.Next;
                while (md2 is not null && SkippableItem(md2.Next, eg)) md2 = md2.Next;
                egHeader2.Next = md2!.Next;
                md2.Next = egHeader2;
            }
            foreach (var E in stc.ExampleErrors)
                Markdown.AddTo(E, cd.MarkdownContent!);
        }
    }

    public static bool SkippableItem(MarkdownItem? md, IfmExample by)
    {
        if (md is null) return false;
        if (md.Type == Mit.Heading)
        {
            if (Markdown.GetHeadingLevel(md) == 1) return false;
            if (Markdown.GetHeadingLevel(md) == 2) return false;
        }
        if (md.Type == Mit.InformExampleHeading)
        {
            var already = (IfmExample)md.UserState!;
            if (already.StarCount > by.StarCount) return false;
            if (already.StarCount < by.StarCount) return true;
            if (Str.Cmp(already.Name, by.Name) > 0) return false;
        }
        return true;
    }

    /// <summary>
    /// Numbers the examples, which also picks up example headers written in the source
    /// text of a single-file extension, and so works out their insignia and URLs.
    /// </summary>
    public static void CountExamples(CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        var exampleNumber = 0;
        RecursivelyRenumberExamplesR(f, cd.MarkdownContent!, ref exampleNumber, cd.ExamplesLettered);
        foreach (var eg in cd.Examples)
        {
            Str.Clear(eg.Url);
            for (var i = 0; i < Str.Len(cd.ExampleUrlPattern); i++)
            {
                var c = Str.GetAt(cd.ExampleUrlPattern, i);
                if (c == '#') f.WriteTo(eg.Url, "%S", eg.Insignia);
                else Streams.PutC(c, eg.Url);
            }
            f.Markdown.Create(cd.LinkReferences, Str.Duplicate(eg.Name), eg.Url, null);
        }
    }

    public static void RecursivelyRenumberExamplesR(FoundationModule f, MarkdownItem md, ref int exampleNumber,
        bool lettered)
    {
        if (md.Type == Mit.InformExampleHeading)
        {
            var E = (IfmExample)md.UserState!;
            if (md == E.Header)
            {
                // Only look at the primary header.
                Str.Clear(E.Insignia);
                var N = ++exampleNumber;
                if (lettered)
                {
                    var P = 1;
                    while (N > 26) { P += 1; N -= 26; }
                    if (P > 1) f.WriteTo(E.Insignia, "%d", P);
                    f.WriteTo(E.Insignia, "%c", 'A' + N - 1);
                }
                else
                {
                    f.WriteTo(E.Insignia, "%d", N);
                }
            }
        }
        for (var ch = md.Down; ch is not null; ch = ch.Next)
            RecursivelyRenumberExamplesR(f, ch, ref exampleNumber, lettered);
    }

    /// <summary>
    /// Compiles: Phase I parsing of the volumes and examples comes first, to populate the
    /// link references dictionary, and only then Phase II on everything.
    /// </summary>
    public static void CompileInner(CompiledDocumentation cd)
    {
        var s = cd.Supervisor;
        var f = s.Foundation;
        WatchImageUse(s, cd);
        // Phase I parsing:
        PhaseIOnVolumes(cd);
        DetectSatellites(cd);
        PlaceExampleHeadingItems(cd);
        CountExamples(cd);
        foreach (var stc in cd.Cases)
        {
            var eg = stc.AsExample;
            if (eg is not null && Str.Len(stc.VisibleDocumentation) > 0)
            {
                var altEcd = f.Markdown.ParseBlockStructureUsingExtended(stc.VisibleDocumentation,
                    cd.LinkReferences, f.Markdown.InformFlavoured.Variation());
                eg.Header!.Down = altEcd.Down;
            }
        }
        // Phase II parsing:
        f.Markdown.ParseAllBlocksInlineUsingExtended(cd.MarkdownContent, null, cd.LinkReferences,
            f.Markdown.InformFlavoured.Variation());
        // Indexing:
        IndexLemmas.ScanDocumentation(cd);
        if (IndexingData.IndexingOccurred(cd)) cd.IncludeIndex[GeneralIndex] = true;
        if (cd.Examples.Count >= 10) cd.IncludeIndex[NumericalEgIndex] = true;
        if (cd.Examples.Count >= 20) cd.IncludeIndex[AlphabeticalEgIndex] = true;
        WatchImageUse(s, null);
    }

    /// <summary>
    /// Phase I parsing of the content of the volumes, inserting volume and file marker
    /// items into the tree where new volumes and files begin.
    /// </summary>
    public static void PhaseIOnVolumes(CompiledDocumentation cd)
    {
        var f = cd.Supervisor.Foundation;
        var P = cd.Domain;
        foreach (var vol in cd.Volumes)
        {
            CdVolume? markVol = vol;
            foreach (var pages in vol.Pagesets)
            {
                var temp = Str.New();
                if (P is not null)
                {
                    var F = Filenames.In(P, pages.SourceSpecification);
                    TextFiles.WriteFileContents(f, temp, F);
                }
                else if (Str.Len(pages.NonfileContent) > 0)
                {
                    f.WriteTo(temp, "%S", pages.NonfileContent);
                }
                if (!Str.IsWhitespace(temp))
                {
                    // Content was found for this pageset:
                    var subtree = f.Markdown.ParseBlockStructureUsingExtended(temp, cd.LinkReferences,
                        f.Markdown.InformFlavoured.Variation());
                    switch (pages.Breaking)
                    {
                        case NoPagesetbreaking:
                            DoNotDivideTree(f, subtree, pages.PageSpecification);
                            break;
                        case SectionPagesetbreaking:
                            DivideTreeBySections(f, subtree, pages.PageSpecification);
                            break;
                        case ChapterPagesetbreaking:
                            DivideTreeByChapters(f, subtree, pages.PageSpecification);
                            break;
                    }
                    MarkdownItem? volMarker = null;
                    if (markVol is not null)
                    {
                        volMarker = f.Markdown.NewVolumeMarker(markVol.Title);
                        volMarker.UserState = markVol;
                        markVol.VolumeItem = volMarker;
                        markVol = null;
                    }
                    if (cd.MarkdownContent is null)
                    {
                        cd.MarkdownContent = subtree;
                        if (volMarker is not null)
                        {
                            volMarker.Next = subtree.Down;
                            subtree.Down = volMarker;
                        }
                    }
                    else
                    {
                        var ch = cd.MarkdownContent.Down;
                        while (ch is not null && ch.Next is not null) ch = ch.Next;
                        if (volMarker is not null)
                        {
                            ch!.Next = volMarker;
                            ch = volMarker;
                        }
                        ch!.Next = subtree.Down;
                    }
                }
            }
        }
        if (cd.MarkdownContent is null)
        {
            cd.MarkdownContent = f.Markdown.NewItem(Mit.Document);
            cd.Empty = true;
        }
        else
        {
            f.Markdown.InformFlavoured.NumberHeadings(cd.MarkdownContent);
            f.Markdown.Variations.AssignUrlsToHeadings(cd.MarkdownContent, cd.LinkReferences);
        }
    }

    public static bool DoNotDivideTree(FoundationModule f, MarkdownItem tree, TextStream? naming)
    {
        var fileMarker = f.Markdown.NewFileMarker(Filenames.FromText(naming));
        fileMarker.Next = tree.Down;
        tree.Down = fileMarker;
        return true;
    }

    public static bool DivideTreeBySections(FoundationModule f, MarkdownItem tree, TextStream? naming)
    {
        int N = 1, C = 0;
        for (MarkdownItem? prevMd = null, md = tree.Down; md is not null; prevMd = md, md = md.Next)
        {
            if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 1)
            {
                C++;
                N = 1;
                if (md.Next is not null && md.Next.Type == Mit.Heading && Markdown.GetHeadingLevel(md.Next) == 2)
                {
                    DivideBySectionHere(f, tree, naming, prevMd, md, C, ref N);
                    prevMd = md;
                    md = md.Next;
                }
            }
            else if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 2)
            {
                DivideBySectionHere(f, tree, naming, prevMd, md, C, ref N);
            }
        }
        return true;
    }

    private static void DivideBySectionHere(FoundationModule f, MarkdownItem tree, TextStream? naming,
        MarkdownItem? prevMd, MarkdownItem md, int C, ref int N)
    {
        var leaf = Str.New();
        for (var i = 0; i < Str.Len(naming); i++)
        {
            var c = Str.GetAt(naming, i);
            if (c == '#')
            {
                if (C > 0) f.WriteTo(leaf, "%d_", C);
                f.WriteTo(leaf, "%d", N++);
            }
            else Streams.PutC(c, leaf);
        }
        var fileMarker = f.Markdown.NewFileMarker(Filenames.FromText(leaf));
        if (prevMd is not null) prevMd.Next = fileMarker;
        else tree.Down = fileMarker;
        fileMarker.Next = md;
    }

    public static bool DivideTreeByChapters(FoundationModule f, MarkdownItem tree, TextStream? naming)
    {
        var N = 1;
        for (MarkdownItem? prevMd = null, md = tree.Down; md is not null; prevMd = md, md = md.Next)
        {
            if (md.Type == Mit.Heading && Markdown.GetHeadingLevel(md) == 1)
            {
                var leaf = Str.New();
                for (var i = 0; i < Str.Len(naming); i++)
                {
                    var c = Str.GetAt(naming, i);
                    if (c == '#') f.WriteTo(leaf, "%d", N++);
                    else Streams.PutC(c, leaf);
                }
                var fileMarker = f.Markdown.NewFileMarker(Filenames.FromText(leaf));
                if (prevMd is not null) prevMd.Next = fileMarker;
                else tree.Down = fileMarker;
                fileMarker.Next = md;
            }
        }
        return true;
    }
}
