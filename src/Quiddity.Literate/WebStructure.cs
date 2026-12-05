// Ported from inweb, literate module: Chapter 1/Web Structure.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A literate web (upstream's <c>ls_web</c>).</summary>
public sealed class LsWeb
{
    public WclDeclaration? Declaration;
    public LsModule MainModule = null!;
    public List<LsChapter> Chapters = [];
    public Pathname? PathToWeb;
    public Filename? SingleFile;
    public bool IsPage;
    public List<WebBibliographicDatum> BibliographicData = [];
    public List<LsConventions> Conventions = [];
    public SemanticVersionNumber VersionNumber = VersionNumbers.Null();
    public LsNotation? WebNotation;
    public bool Chaptered;
    public LsIndex Index = null!;
    public ProgrammingLanguage? WebLanguage;
    public List<TextStream> TangleTargetNames = [];

    /// <summary>Upstream's <c>tangle_targets</c>, filled in by the tangler.</summary>
    public List<TangleTarget> TangleTargets = [];

    public LsChunk? DefinitionsChunk;
    public LsChunk? ClassesChunk;
    public Filename? ContentsFilename;
    public List<Filename> HeaderFilenames = [];
    public LsHolonNamespace GlobalHolonNamespace = null!;
    public object? WeavingRef;
    public object? TanglingRef;
    public LsWebAnalysis? AnalysisRef;
}

/// <summary>A chapter of a web (upstream's <c>ls_chapter</c>).</summary>
public sealed class LsChapter
{
    public LsWeb OwningWeb = null!;
    public LsModule? OwningModule;
    public bool Imported;
    public List<LsSection> Sections = [];
    public TextStream ChRange = Str.New();
    public TextStream ChTitle = Str.New();
    public TextStream ChBasicTitle = Str.New();
    public TextStream ChDecoratedTitle = Str.New();
    public TextStream Rubric = Str.New();
    public TextStream? ChLanguageName;
    public ProgrammingLanguage? ChLanguage;
    public object? WeavingRef;
    public object? TanglingRef;
    public object? AnalysisRef;
}

/// <summary>A section of a web (upstream's <c>ls_section</c>).</summary>
public sealed class LsSection
{
    public LsChapter OwningChapter = null!;
    public TextStream? SectTitle;
    public TextStream? SectClaimedLocation;
    public TextStream SectRange = Str.New();
    public TextStream? TitlingLineToInsert;
    public LsUnit LiterateSource = null!;
    public Filename? SourceFileForSection;
    public int PartitionNumber;
    public WclDeclaration? SourceDeclarationForSection;
    public int SkipFrom;
    public int SkipTo;
    public int SectExtent;
    public int CurrentPartition;
    public TextStream? TagName;
    public ProgrammingLanguage? SectLanguage;
    public TextStream? SectLanguageName;
    public bool IsIndependentTarget;

    /// <summary>Upstream's <c>sect_target</c>, filled in by the tangler.</summary>
    public TangleTarget? SectTarget;

    public bool ScratchFlag;
    public object? WeavingRef;
    public object? TanglingRef;
    public object? AnalysisRef;
}

/// <summary>The structure of webs (upstream's <c>WebStructure::</c>).</summary>
public sealed class WebStructure(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    public LsWeb NewLsWeb(WclDeclaration d)
    {
        var w = new LsWeb { Declaration = d };
        d.ObjectDeclared = w;
        Bibliographic.InitialiseData(w);
        w.Conventions = [lit.Conventions.Generic()];
        w.IsPage = d.Modifier == Wcl.PageModifier;
        if (d.Scope is not null)
        {
            w.PathToWeb = d.Scope.AssociatedPath ?? Filenames.Up(d.Scope.AssociatedFile);
            w.SingleFile = null;
            w.ContentsFilename = null;
        }
        else if (d.AssociatedPath is not null)
        {
            w.PathToWeb = d.AssociatedPath;
            w.SingleFile = null;
            w.ContentsFilename = d.AssociatedFile;
        }
        else
        {
            w.PathToWeb = Filenames.Up(d.AssociatedFile);
            var ext = Str.New();
            Filenames.WriteExtension(ext, d.AssociatedFile!);
            if (Str.EqInsensitive(ext, Str.Literal(".inwebc")))
            {
                w.SingleFile = null;
                w.ContentsFilename = d.AssociatedFile;
            }
            else
            {
                w.SingleFile = d.AssociatedFile;
                w.ContentsFilename = null;
            }
        }
        w.VersionNumber = VersionNumbers.Null();
        w.WebNotation = null;
        w.Chaptered = false;
        w.Index = WebIndexing.NewIndex();
        w.MainModule = WebModules.CreateMainModule(w);
        w.GlobalHolonNamespace = Holons.NewNamespace(w, null);
        return w;
    }

    public static LsWeb? FromDeclaration(WclDeclaration? d) => d?.ObjectDeclared as LsWeb;

    public static LsChapter NewLsChapter(LsWeb? w, TextStream? range, TextStream? titling)
    {
        if (w is null) throw new InternalErrorException("no web for chapter");
        var c = new LsChapter { ChRange = Str.Duplicate(range), ChTitle = Str.Duplicate(titling) };
        var mr = new MatchResults();
        if (Regexp.Match(mr, c.ChTitle, "(%c*?): *(%c*)"))
        {
            c.ChBasicTitle = Str.Duplicate(mr.Exp[0]);
            c.ChDecoratedTitle = Str.Duplicate(mr.Exp[1]);
        }
        else
        {
            c.ChBasicTitle = Str.Duplicate(c.ChTitle);
            c.ChDecoratedTitle = Str.New();
        }
        c.OwningWeb = w;
        w.Chapters.Add(c);
        return c;
    }

    public LsSection NewLsSection(LsChapter? c, TextStream? titling, TextStream? at)
    {
        if (c is null) throw new InternalErrorException("no chapter for section");
        var s = new LsSection { OwningChapter = c };
        var mr = new MatchResults();

        var line = Str.New();
        F.WriteTo(line, "%S", titling);

        if (Regexp.Match(mr, line, "(%c+) %^\"(%c+)\" *"))
        {
            Str.Clear(line);
            F.WriteTo(line, "%S", mr.Exp[0]);
            s.TagName = Str.Duplicate(mr.Exp[1]);
        }

        if (Regexp.Match(mr, line, "(%c+) at \"(%c+)\" *"))
        {
            Str.Clear(line);
            F.WriteTo(line, "%S", mr.Exp[0]);
            s.SectClaimedLocation = Str.New();
            F.WriteTo(s.SectClaimedLocation, "%S", at);
            if (Str.Len(at) > 0) Streams.PutC('/', s.SectClaimedLocation);
            F.WriteTo(s.SectClaimedLocation, "%S", mr.Exp[1]);
        }
        else if (Regexp.Match(mr, line, "(%c+) at \"(%c+)\":(%d+) *"))
        {
            Str.Clear(line);
            F.WriteTo(line, "%S", mr.Exp[0]);
            s.SectClaimedLocation = Str.New();
            F.WriteTo(s.SectClaimedLocation, "%S", at);
            if (Str.Len(at) > 0) Streams.PutC('/', s.SectClaimedLocation);
            F.WriteTo(s.SectClaimedLocation, "%S", mr.Exp[1]);
            s.PartitionNumber = Str.Atoi(mr.Exp[2], 0);
        }

        if (Regexp.Match(mr, line, "(%c+) = \"(%c+)\" *"))
        {
            Str.Clear(line);
            F.WriteTo(line, "%S", mr.Exp[0]);
            s.SectRange = Str.Duplicate(mr.Exp[1]);
        }

        if (Regexp.Match(mr, line, " *\"(%c+)\" *"))
        {
            Str.Clear(line);
            F.WriteTo(line, "%S", mr.Exp[0]);
        }

        var name = Str.New();
        F.WriteTo(name, "%S", at);
        if (Str.Len(at) > 0) Streams.PutC('/', name);
        F.WriteTo(name, "%S", line);
        NameSection(s, name);

        s.ScratchFlag = false;
        s.SectExtent = 0;

        c.Sections.Add(s);
        return s;
    }

    public void NameSection(LsSection s, TextStream? name)
    {
        if ((Str.Len(s.SectTitle) > 0) &&
            Str.Ne(s.SectTitle, Str.Literal("All")) &&
            Str.Ne(name, s.SectTitle))
        {
            var w = s.OwningChapter.OwningWeb;
            var d = w.Declaration!;
            var msg = Str.New();
            F.WriteTo(msg, "section '%S' seems on closer inspection to be called '%S'", s.SectTitle, name);
            Wcl.Error(d, d.DeclarationPosition, msg);
        }
        s.SectTitle = Str.Duplicate(name);
    }

    public static int ParagraphCountWithinSection(LsSection s)
    {
        var n = 0;
        for (var par = s.LiterateSource.FirstPar; par is not null; par = par.NextPar) n++;
        return n;
    }

    public Pathname WovenFolder(LsWeb w, int n)
    {
        var p = Pathnames.Down(w.PathToWeb, Str.Literal("Woven"));
        if (Pathnames.CreateInFileSystem(F, p) == false)
            F.Errors.FatalWithPath("unable to create Woven subdirectory", p);
        return p;
    }

    public Pathname TangledFolder(LsWeb w)
    {
        var p = Pathnames.Down(w.PathToWeb, Str.Literal("Tangled"));
        if (Pathnames.CreateInFileSystem(F, p) == false)
            F.Errors.FatalWithPath("unable to create Tangled subdirectory", p);
        return p;
    }

    public static bool DirectoryLooksLikeAWeb(FoundationModule f, Pathname? p)
    {
        if (TextFiles.Exists(f, Filenames.In(p, Str.Literal("Contents.w")))) return true;
        if (TextFiles.Exists(f, Filenames.In(p, Str.Literal("Contents.inweb")))) return true;
        if (TextFiles.Exists(f, Filenames.In(p, Str.Literal("Contents.inwebc")))) return true;
        return false;
    }

    public LsWeb ParseDeclaration(WclDeclaration d)
    {
        var w = NewLsWeb(d);
        if (w.IsPage) lit.SingleFileWebs.Reconnoiter(w);
        else lit.WebContents.ReadContentsPage(w, w.MainModule, true, null);
        if (w.WebNotation is null) throw new InternalErrorException("no notation for web");

        lit.Bibliographic.CheckRequiredData(w);
        lit.BuildFiles.SetBibliographicDataFor(w);
        lit.BuildFiles.DeduceSemver(w);
        lit.Conventions.Establish(w, null);
        return w;
    }

    /// <summary>
    /// Reads the source of every section of a web, then checks holon usage and the
    /// positions of definitions and classes, reporting any errors.
    /// </summary>
    public void ReadWebSource(LsWeb w, bool verbosely, bool withInternals)
    {
        foreach (var c in w.Chapters)
            foreach (var s in c.Sections)
            {
                var p = w.PathToWeb;
                var m = s.OwningChapter.OwningModule;
                if ((m is not null) && (m.ModuleLocation is not null))
                    p = m.ModuleLocation;

                s.LiterateSource = lit.LiterateSource.BeginUnit(s, w.WebNotation, SectionLanguage(s), p, w);

                if (w.IsPage)
                {
                    var purpose = Bibliographic.GetDatum(w, Str.Literal("Purpose"));
                    if (Str.Len(purpose) > 0) lit.LiterateSource.AddPurpose(s.LiterateSource, null, purpose);
                }

                var cl = 0;
                if (s.SourceDeclarationForSection is not null)
                {
                    var d = s.SourceDeclarationForSection;
                    var tfp = d.BodyPosition.Clone();
                    if (s.SourceFileForSection is not null) tfp.TextFileFilename = s.SourceFileForSection;
                    foreach (var l in d.DeclarationLines)
                    {
                        var line = Str.New();
                        Str.Copy(line, l);
                        ScanSourceLine(line, tfp, s);
                        tfp.LineCount++;
                        cl++;
                    }
                }
                else
                {
                    var f = s.SourceFileForSection ?? throw new InternalErrorException("no source file");
                    cl = TextFiles.Read(F, f, false, "can't open section file", true, ScanSourceLine, null, s);
                }

                lit.LiterateSource.CompleteUnit(s.LiterateSource);
                if (Str.Len(s.LiterateSource.Heading.Operand1) > 0)
                {
                    NameSection(s, s.LiterateSource.Heading.Operand1);
                    if (w.IsPage) Bibliographic.SetDatum(w, Str.Literal("Title"), s.SectTitle);
                }
                if (verbosely) F.WriteTo(F.StdOut, "Read section: '%S' (%d lines)\n", s.SectTitle, cl);
            }
        int dc = 0, cc = 0;
        foreach (var c in w.Chapters)
            foreach (var s in c.Sections)
            {
                lit.Holons.VetUsage(s.LiterateSource);
                for (var par = s.LiterateSource.FirstPar; par is not null; par = par.NextPar)
                    for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
                    {
                        if (chunk.ChunkType == LiterateSource.ClassesHereChunk)
                        {
                            cc++;
                            if (cc > 1)
                                lit.WebErrors.RecordAt(Str.Literal("classes position set for a second time"), chunk.FirstLine);
                            else
                                w.ClassesChunk = chunk;
                        }
                        if (chunk.ChunkType == LiterateSource.DefinitionsHereChunk)
                        {
                            dc++;
                            if (dc > 1)
                                lit.WebErrors.RecordAt(Str.Literal("definitions position set for a second time"), chunk.FirstLine);
                            else
                                w.DefinitionsChunk = chunk;
                        }
                    }
            }
        lit.WebErrors.IssueAllRecorded(w);
        lit.Wcl.ReportErrors(w.Declaration!);
    }

    private void ScanSourceLine(TextStream line, TextFilePosition tfp, LsSection s)
    {
        s.SectExtent++;
        if ((s.SkipFrom > 0) && (s.SkipFrom <= tfp.LineCount) && (tfp.LineCount <= s.SkipTo))
            return;
        var l = Str.Len(line) - 1;
        while ((l >= 0) && Characters.IsSpaceOrTab(Str.GetAt(line, l)))
            Str.Truncate(line, l--);

        if (s.PartitionNumber > 0)
        {
            var unit = s.LiterateSource;
            if (unit.PartitionNotation is null)
            {
                unit.PartitionNotation = lit.WebNotation.NotationByName(unit.Context, Str.Literal("Partition"));
                if (unit.PartitionNotation is null)
                {
                    lit.WebErrors.IssueAt(Str.Literal("unable to find a 'Partition' notation"), null);
                    s.PartitionNumber = 0;
                }
            }
            if (unit.PartitionNotation is not null)
            {
                var lastCf = LineClassification.Unclassified();
                var sff = (unit.Context is not null) && (unit.Context.SingleFile is not null);
                var res = lit.LineClassification.Classify(unit.PartitionNotation, line, lastCf, sff);
                if (res.Cf.Major == LineClassification.PartitionMajor)
                {
                    s.CurrentPartition++;
                    if (res.Cf.Minor != LineClassification.InclusivePartitionMinor) return;
                }
                if (s.PartitionNumber != s.CurrentPartition) return;
            }
        }

        var lst = lit.LiterateSource.FeedLine(s.LiterateSource, tfp, line);
        if (lst.Classification.Major == LineClassification.IncludeFileMajor)
        {
            var f = Filenames.FromTextRelative(Filenames.Up(tfp.TextFileFilename), lst.Classification.Operand1);
            if (TextFiles.Exists(F, f))
                TextFiles.Read(F, f, false, "can't open included file", true, ScanSourceLine, null, s);
            else
                F.Errors.FatalWithFile("include file not found", f);
            lst.Classification.Major = LineClassification.CommentaryMajor;
            lst.Classification.Minor = LineClassification.NoMinor;
            lst.Classification.Operand1 = Str.New();
        }
    }

    public void ResolveDeclaration(WclDeclaration d)
    {
        var w = (LsWeb)d.ObjectDeclared!;
        var languageName = Bibliographic.GetDatum(w, Str.Literal("Language"));
        if (Str.Len(languageName) == 0) languageName = Str.Literal("C");
        w.WebLanguage = lit.Languages.FindOrFail(w, languageName);
        foreach (var c in w.Chapters)
        {
            if (Str.Len(c.ChLanguageName) > 0)
                c.ChLanguage = lit.Languages.FindOrFail(w, c.ChLanguageName);
            foreach (var s in c.Sections)
                if (Str.Len(s.SectLanguageName) > 0)
                    s.SectLanguage = lit.Languages.FindOrFail(w, s.SectLanguageName);
        }
        lit.Conventions.SetLevel(d, Conventions.WebLevel);
    }

    public static ProgrammingLanguage? SectionLanguage(LsSection s) =>
        s.SectLanguage ?? ChapterLanguage(s.OwningChapter);

    public static ProgrammingLanguage? ChapterLanguage(LsChapter c) => c.ChLanguage ?? WebLanguage(c.OwningWeb);

    public static ProgrammingLanguage? WebLanguage(LsWeb w) => w.WebLanguage;

    public static void SetLanguage(LsWeb w, ProgrammingLanguage pl)
    {
        Bibliographic.SetDatum(w, Str.Literal("Language"), pl.LanguageName);
        w.WebLanguage = pl;
    }

    public static ProgrammingLanguage? LineLanguage(LsLine l)
    {
        var c = l.OwningChunk;
        if ((c is not null) && (c.Holon is not null))
        {
            var h = c.Holon;
            if (h.AddendumTo is not null) h = h.AddendumTo;
            if (h.FileForm && (h.HolonLanguage is not null))
                return h.HolonLanguage;
        }
        var s = LiterateSource.SectionOfLine(l);
        if (s is not null) return SectionLanguage(s);
        return null;
    }
}
