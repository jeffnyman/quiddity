// Ported from inweb, literate module: Chapter 2/Literate Source.w and Chapter 2/Paragraph Tags.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A unit of literate source, such as a section (upstream's <c>ls_unit</c>).</summary>
public sealed class LsUnit
{
    public LsNotation UnitNotation = null!;
    public LsNotation? PartitionNotation;
    public ProgrammingLanguage? Language;
    public LsSection? OwningSection;
    public LsClass Heading;
    public LsClass Purpose;
    public LsParagraph? FirstPar;
    public LsParagraph? LastPar;
    public LsHolonNamespace LocalHolonNamespace = null!;
    public int LinesRead;
    public List<LsError> Errors = [];
    public bool Incomplete;
    public bool EligibleToHaveImplicitPurpose;
    public bool WindowForImplicitPurposeOpen;
    public Pathname? ExtractsPath;
    public LsWeb? Context;
    public LsLine? TempFirstLine;
    public LsLine? TempLastLine;
    public LsLine? SpoolPoint;
}

/// <summary>A line of literate source (upstream's <c>ls_line</c>).</summary>
public sealed class LsLine
{
    public TextFilePosition Origin = TextFiles.Nowhere();
    public TextStream Text = Str.New();
    public LsLineAnalysis? AnalysisRef;
    public LsClass Classification;
    public LsFootnote? FootnoteText;
    public bool SuppressTangling;
    public List<LsIndexMark>? IndexMarks;
    public LsChunk? OwningChunk;
    public LsLine? PrevLine;
    public LsLine? NextLine;
}

/// <summary>
/// A paragraph of literate source (upstream's <c>ls_paragraph</c>), registered because
/// paragraph numbering compares allocation IDs.
/// </summary>
public sealed class LsParagraph : Allocated
{
    public LsUnit OwningUnit = null!;
    public LsParagraph? PrevPar;
    public LsParagraph? NextPar;
    public TextStream ParagraphNumber = Str.New();
    public LsParagraphAnalysis? AnalysisRef;
    public LsHolon? Holon;
    public LsClass Titling;
    public List<LiterateSourceTagging>? Taggings;
    public LsChunk? FirstChunk;
    public LsChunk? LastChunk;
    public int FootnoteCount;
    public List<LsFootnote>? Footnotes;
    public LsParagraph? ParentParagraph;
    public int NextChildNumber;
}

/// <summary>A run of lines of one kind within a paragraph (upstream's <c>ls_chunk</c>).</summary>
public sealed class LsChunk
{
    public LsParagraph Owner = null!;
    public LsChunk? PrevChunk;
    public LsChunk? NextChunk;
    public int ChunkType;
    public LsClass Metadata;
    public LsLine? OnsetLine;
    public LsHolon? Holon;
    public bool Plainer;
    public bool Hyperlinked;
    public TextStream? ExtractTo;
    public ProgrammingLanguage? ExtractLanguage;
    public LsCodeExcerpt? CodeExcerpt;
    public TextStream? SymbolDefined;
    public TextStream? SymbolValue;
    public MarkdownItem? AsMarkdown;
    public int CarouselCaptionPosition;
    public LsLine? FirstLine;
    public LsLine? LastLine;
}

/// <summary>Upstream's <c>ls_footnote</c>.</summary>
public sealed class LsFootnote
{
    public int FootnoteCueNumber;
    public int FootnoteTextNumber;
    public TextStream CueText = Str.New();
    public bool CuedAlready;
}

/// <summary>Upstream's <c>literate_source_tagging</c>.</summary>
public sealed class LiterateSourceTagging
{
    public TextStream TheTag = Str.New();
    public TextStream Caption = Str.New();
}

/// <summary>Literate source, divided into paragraphs and chunks (upstream's <c>LiterateSource::</c>).</summary>
public sealed class LiterateSource(LiterateModule lit)
{
    public const int CommentaryChunk = 1;
    public const int ExtractChunk = 2;
    public const int QuotationChunk = 3;
    public const int DefinitionChunk = 4;
    public const int HolonDeclarationChunk = 5;
    public const int HolonAddendumChunk = 6;
    public const int HolonFileChunk = 7;
    public const int HolonFileAddendumChunk = 8;
    public const int InsertionChunk = 9;
    public const int DefinitionsHereChunk = 10;
    public const int ClassesHereChunk = 11;
    public const int OtherChunk = 12;

    private const int NotApplicable = -1;

    private FoundationModule F => lit.Foundation;

    public LsUnit BeginUnit(LsSection? s, LsNotation? ntn, ProgrammingLanguage? language,
        Pathname? extractsPath, LsWeb? context)
    {
        var lsu = new LsUnit
        {
            UnitNotation = ntn!,
            PartitionNotation = null,
            Language = language,
            OwningSection = s,
            Heading = LineClassification.Unclassified(),
            Purpose = LineClassification.Unclassified(),
            FirstPar = null,
            LastPar = null,
            LinesRead = 0,
            Incomplete = true,
            EligibleToHaveImplicitPurpose = false,
            WindowForImplicitPurposeOpen = true,
            ExtractsPath = extractsPath,
            Context = context,
        };
        lsu.LocalHolonNamespace = Holons.NewNamespace(context, lsu);
        return lsu;
    }

    public void AddPurpose(LsUnit lsu, TextFilePosition? tfp, TextStream? text)
    {
        var line = FeedLineSegment(lsu, tfp, text, LineClassification.CommentaryMajor, LineClassification.PurposeMinor);
        line.Classification.Operand1 = Str.Duplicate(text);
    }

    public LsLine FeedLine(LsUnit? lsu, TextFilePosition? tfp, TextStream? text)
    {
        if (lsu is not null) lsu.LinesRead++;
        return FeedLineSegment(lsu, tfp, text, LineClassification.NoMinor, LineClassification.NoMinor);
    }

    public LsLine FeedLineSegment(LsUnit? lsu, TextFilePosition? tfp, TextStream? text, int major, int minor)
    {
        if (lsu is null) throw new InternalErrorException("no unit to feed lines to");
        if (lsu.Incomplete == false) throw new InternalErrorException("too late to for lines: unit already completed");

        LsClassParsing res;
        if (major != LineClassification.UnclassifiedMajor)
        {
            res = LineClassification.NewResults(major, minor);
        }
        else
        {
            LsClass lastCf;
            if (lsu.TempLastLine is null) lastCf = LineClassification.Unclassified();
            else lastCf = lsu.TempLastLine.Classification;
            var sff = (lsu.Context is not null) && (lsu.Context.SingleFile is not null);
            res = lit.LineClassification.Classify(lsu.UnitNotation, text, lastCf, sff);
            if (sff && (res.Cf.Major == LineClassification.CommentaryMajor) && (res.Cf.Minor == LineClassification.PurposeMinor))
                Bibliographic.SetDatum(lsu.Context!, Str.Literal("Purpose"), res.Cf.Operand1);
            if (sff && (res.Cf.Major == LineClassification.ParagraphStartMajor) &&
                (res.Cf.Minor == LineClassification.SectionHeadingMinor))
            {
                if (Str.Len(res.Cf.Operand2) > 0)
                    Bibliographic.SetDatum(lsu.Context!, Str.Literal("Author"), res.Cf.Operand2);
                if (Str.Len(res.Cf.Operand3) > 0)
                {
                    var v = VersionNumbers.FromText(res.Cf.Operand3);
                    if (VersionNumbers.IsNull(v))
                    {
                        F.WriteTo(res.Error, "no such version number as '%S'", res.Cf.Operand3);
                    }
                    else
                    {
                        if (Str.Len(v.BuildMetadata) > 0)
                        {
                            var plus = Str.New();
                            F.WriteTo(plus, "+%S", v.BuildMetadata);
                            Bibliographic.SetDatum(lsu.Context!, Str.Literal("Build Number"), plus);
                        }
                        if (v.PrereleaseSegments is not null)
                        {
                            var minus = Str.New();
                            var c = 0;
                            foreach (var t in v.PrereleaseSegments)
                            {
                                if (c++ == 0) F.WriteTo(minus, "-");
                                else F.WriteTo(minus, ".");
                                F.WriteTo(minus, "%S", t);
                            }
                            Bibliographic.SetDatum(lsu.Context!, Str.Literal("Prerelease"), minus);
                        }
                        if ((v.PrereleaseSegments is not null) || (Str.Len(v.BuildMetadata) > 0))
                            Bibliographic.SetDatum(lsu.Context!, Str.Literal("Semantic Version Number"), res.Cf.Operand3);
                        else
                            Bibliographic.PresetDatum(lsu.Context!, Str.Literal("Semantic Version Number"), res.Cf.Operand3);
                        v.BuildMetadata = null;
                        v.PrereleaseSegments = null;
                        var numbers = Str.New();
                        F.WriteTo(numbers, "%v", v);
                        Bibliographic.SetDatum(lsu.Context!, Str.Literal("Version Number"), numbers);
                    }
                }
            }
            if ((res.Cf.Major == LineClassification.CommentaryMajor) && lsu.WindowForImplicitPurposeOpen)
            {
                if (Str.IsWhitespace(text) == false)
                    lsu.EligibleToHaveImplicitPurpose = true;
            }
            else
            {
                if ((res.Cf.Major != LineClassification.ParagraphStartMajor) ||
                    (res.Cf.Minor == LineClassification.HeadingCommandMinor))
                    lsu.WindowForImplicitPurposeOpen = false;
            }
        }

        if (res.ImpliesExtractEnd)
            FeedLineSegment(lsu, tfp, Str.Literal("(implied extract end line)"),
                LineClassification.ExtractEndMajor, LineClassification.NoMinor);
        if (res.ImpliesParagraph)
            FeedLineSegment(lsu, tfp, Str.Literal("(implied paragraph start line)"),
                LineClassification.ParagraphStartMajor, LineClassification.NoMinor);
        if (res.ImpliesExtract)
            FeedLineSegment(lsu, tfp, Str.Literal("(implied extract start line)"),
                LineClassification.ExtractStartMajor, LineClassification.CodeMinor);

        var line = NewLine(tfp, text, res.Cf);
        if (Str.Len(res.Error) > 0) lit.WebErrors.RecordInUnit(res.Error, line, lsu);
        if (res.IndexMarks is not null) line.IndexMarks = res.IndexMarks;

        line.PrevLine = lsu.TempLastLine;
        if (lsu.TempFirstLine is null) lsu.TempFirstLine = line;
        else lsu.TempLastLine!.NextLine = line;
        lsu.TempLastLine = line;

        if (Str.Len(res.Residue) > 0)
            FeedLineSegment(lsu, tfp, res.Residue, res.ResidueCf.Major, res.ResidueCf.Minor);

        return line;
    }

    public void FeedParagraphStart(LsUnit? lsu, TextFilePosition? tfp)
    {
        if (lsu is not null) lsu.LinesRead++;
        FeedLineSegment(lsu, tfp, Str.Literal(""), LineClassification.ParagraphStartMajor, LineClassification.NoMinor);
    }

    public void FeedCodeStart(LsUnit? lsu, TextFilePosition? tfp)
    {
        if (lsu is not null) lsu.LinesRead++;
        FeedLineSegment(lsu, tfp, Str.Literal(""), LineClassification.ExtractStartMajor, LineClassification.CodeMinor);
    }

    public void FeedCodeLine(LsUnit? lsu, TextFilePosition? tfp, TextStream? text)
    {
        if (lsu is not null) lsu.LinesRead++;
        var line = FeedLineSegment(lsu, tfp, text, LineClassification.ExtractMatterMajor, LineClassification.NoMinor);
        line.Classification.Operand1 = Str.Duplicate(text);
    }

    public void FeedCodeEnd(LsUnit? lsu, TextFilePosition? tfp)
    {
        if (lsu is not null) lsu.LinesRead++;
        FeedLineSegment(lsu, tfp, Str.Literal(""), LineClassification.ExtractEndMajor, LineClassification.NoMinor);
    }

    public static LsLine NewLine(TextFilePosition? tfp, TextStream? text, LsClass cf) => new()
    {
        Origin = tfp is not null ? tfp.Clone() : TextFiles.Nowhere(),
        Text = Str.Duplicate(text),
        Classification = cf,
    };

    public void CompleteUnit(LsUnit lsu)
    {
        if (lsu is null) throw new InternalErrorException("no unit to complete");
        if (lsu.Incomplete == false) throw new InternalErrorException("too late: unit already completed");
        lsu.Incomplete = false;

        // Look for the heading and purpose.
        {
            var top = SkipToDark(lsu.TempFirstLine);
            if ((top is not null) && (top.Classification.Minor == LineClassification.SectionHeadingMinor))
            {
                lsu.Heading = top.Classification;
                lsu.TempFirstLine = top.NextLine;
                if (lsu.TempFirstLine is not null) lsu.TempFirstLine.PrevLine = null;
                else lsu.TempLastLine = null;
                top = SkipToDark(lsu.TempFirstLine);
            }
            if ((top is not null) && (top.Classification.Minor == LineClassification.PurposeMinor))
            {
                lsu.Purpose = top.Classification;
                lsu.TempFirstLine = top.NextLine;
                if (lsu.TempFirstLine is not null) lsu.TempFirstLine.PrevLine = null;
                else lsu.TempLastLine = null;
            }
        }

        // Spool in extracts from other files.
        for (var line = lsu.TempFirstLine; line is not null; line = line.NextLine)
        {
            if ((line.Classification.Major == LineClassification.ExtractStartMajor) &&
                ((line.Classification.Minor == LineClassification.TextFromMinor) ||
                 (line.Classification.Minor == LineClassification.TextFromAsMinor)))
            {
                var f = Filenames.FromTextRelative(lsu.ExtractsPath, line.Classification.Operand2);
                if (TextFiles.Exists(F, f))
                {
                    lsu.SpoolPoint = line;
                    TextFiles.Read(F, f, false, "can't open extract file", true, SpoolLine, null, lsu);
                    if (line.Classification.Minor == LineClassification.TextFromMinor)
                        line.Classification.Minor = LineClassification.TextMinor;
                    else
                        line.Classification.Minor = LineClassification.TextAsMinor;
                }
                else
                {
                    line.Classification.Major = LineClassification.CommentaryMajor;
                    line.Classification.Minor = LineClassification.NoMinor;
                    line.Classification.Operand1 = Str.New();
                    F.WriteTo(line.Classification.Operand1, "(No such file as %f)", f);
                    line.Text = line.Classification.Operand1;
                }
            }
        }

        DivideIntoParagraphsAndChunks(lsu);
        ProcessChunks(lsu);

        if ((UnitHasPurpose(lsu) == false) && lsu.EligibleToHaveImplicitPurpose)
            FindImplicitPurpose(lsu);

        // Note extract options and languages.
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
            {
                TextStream? languageName = null;
                switch (chunk.Metadata.Minor)
                {
                    case LineClassification.TextAsMinor:
                        NoteExtractOptions(chunk);
                        languageName = chunk.Metadata.Operand1;
                        break;
                    case LineClassification.TextToMinor:
                        NoteExtractOptions(chunk);
                        chunk.ExtractTo = chunk.Metadata.Operand1;
                        break;
                    case LineClassification.TextMinor:
                        NoteExtractOptions(chunk);
                        break;
                }
                if (Str.Len(languageName) > 0)
                    chunk.ExtractLanguage = lit.Languages.FindOrFail(lsu.Context, languageName);
            }
        }

        CreateHolons(lsu);
        CheckCarousels(lsu);

        var nextFootnote = 1;
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
            NoteFootnotes(par, ref nextFootnote);
    }

    private static LsLine? SkipToDark(LsLine? top)
    {
        while ((top is not null) &&
            (((top.Classification.Major == LineClassification.CommentaryMajor) &&
              Str.IsWhitespace(top.Classification.Operand1)) ||
             ((top.Classification.Major == LineClassification.ParagraphStartMajor) &&
              (top.Classification.Minor != LineClassification.SectionHeadingMinor))))
            top = top.NextLine;
        return top;
    }

    private void DivideIntoParagraphsAndChunks(LsUnit lsu)
    {
        LsParagraph? par = null;
        LsChunk? chunk = null;
        var nextParNumber = 1;
        for (var line = lsu.TempFirstLine; line is not null; line = line.NextLine)
        {
            if ((line.Classification.Major == LineClassification.ParagraphStartMajor) || (par is null))
            {
                par = F.Memory.Create<LsParagraph>();
                par.OwningUnit = lsu;
                par.PrevPar = lsu.LastPar;
                par.NextPar = null;
                if (lsu.FirstPar is null) lsu.FirstPar = par;
                else lsu.LastPar!.NextPar = par;
                lsu.LastPar = par;

                par.ParagraphNumber = Str.New();
                F.WriteTo(par.ParagraphNumber, "%d", nextParNumber++);
                par.Titling = line.Classification;
                par.Holon = null;
                par.Taggings = null;
                par.FirstChunk = null;
                par.LastChunk = null;
                par.FootnoteCount = 0;
                par.Footnotes = null;
                par.ParentParagraph = null;
                par.NextChildNumber = 0;

                IndexLineMarks(line, par, lsu);
                chunk = null;
                if (line.Classification.Major == LineClassification.ParagraphStartMajor) continue;
            }
            IndexLineMarks(line, par, lsu);

            int ct;
            switch (line.Classification.Major)
            {
                case LineClassification.ExtractStartMajor: ct = ExtractChunk; break;
                case LineClassification.ExtractMatterMajor: ct = ExtractChunk; break;
                case LineClassification.ExtractEndMajor: ct = ExtractChunk; break;
                case LineClassification.CommentaryMajor: ct = CommentaryChunk; break;
                case LineClassification.DefinitionMajor: ct = DefinitionChunk; break;
                case LineClassification.DefinitionContinuedMajor: ct = DefinitionChunk; break;
                case LineClassification.QuotationMajor: ct = QuotationChunk; break;
                case LineClassification.HolonDeclarationMajor:
                    ct = HolonDeclarationChunk;
                    switch (line.Classification.Minor)
                    {
                        case LineClassification.AddendumMinor: ct = HolonAddendumChunk; break;
                        case LineClassification.FileMinor: ct = HolonFileChunk; break;
                        case LineClassification.FileAddendumMinor: ct = HolonFileAddendumChunk; break;
                    }
                    break;
                case LineClassification.InsertionMajor: ct = InsertionChunk; break;
                case LineClassification.DefinitionsHereMajor: ct = DefinitionsHereChunk; break;
                case LineClassification.ClassesHereMajor: ct = ClassesHereChunk; break;
                default: ct = OtherChunk; break;
            }
            if ((chunk is null) || (ct != chunk.ChunkType) ||
                (line.Classification.Major == LineClassification.DefinitionMajor) ||
                (line.Classification.Major == LineClassification.InsertionMajor) ||
                (line.Classification.Major == LineClassification.HolonDeclarationMajor))
            {
                chunk = new LsChunk
                {
                    Owner = par,
                    PrevChunk = par.LastChunk,
                    NextChunk = null,
                };
                if (par.FirstChunk is null) par.FirstChunk = chunk;
                else par.LastChunk!.NextChunk = chunk;
                par.LastChunk = chunk;

                chunk.ChunkType = ct;
                chunk.Metadata = LineClassification.Unclassified();
                chunk.OnsetLine = line;
                chunk.FirstLine = line;
                line.OwningChunk = chunk;
                chunk.LastLine = line;
            }
            else
            {
                chunk.LastLine!.NextLine = line;
                chunk.LastLine = line;
            }

            if (line.Classification.Major == LineClassification.InsertionMajor)
            {
                switch (line.Classification.Minor)
                {
                    case LineClassification.AudioMinor: ParagraphTags.Tag(par, Str.Literal("Audio")); break;
                    case LineClassification.EmbeddedAvMinor: ParagraphTags.Tag(par, Str.Literal("Video")); break;
                    case LineClassification.FigureMinor: ParagraphTags.Tag(par, Str.Literal("Figures")); break;
                    case LineClassification.DownloadMinor: ParagraphTags.Tag(par, Str.Literal("Downloads")); break;
                    case LineClassification.VideoMinor: ParagraphTags.Tag(par, Str.Literal("Video")); break;
                    case LineClassification.HtmlMinor: ParagraphTags.Tag(par, Str.Literal("HTML")); break;
                    case LineClassification.CarouselAboveMinor: ParagraphTags.Tag(par, Str.Literal("Carousels")); break;
                    case LineClassification.CarouselBelowMinor: ParagraphTags.Tag(par, Str.Literal("Carousels")); break;
                    case LineClassification.CarouselSlideMinor: ParagraphTags.Tag(par, Str.Literal("Carousels")); break;
                    case LineClassification.CarouselEndMinor: ParagraphTags.Tag(par, Str.Literal("Carousels")); break;
                }
            }
        }

        for (var p = lsu.FirstPar; p is not null; p = p.NextPar)
            for (var c = p.FirstChunk; c is not null; c = c.NextChunk)
            {
                c.FirstLine!.PrevLine = null;
                c.LastLine!.NextLine = null;
                if (c.ChunkType == CommentaryChunk)
                    ProcessChunk(c, lsu.UnitNotation.CommentaryPreprocessor);
            }

        lsu.TempFirstLine = null;
        lsu.TempLastLine = null;
    }

    private void IndexLineMarks(LsLine line, LsParagraph par, LsUnit lsu)
    {
        if (line.IndexMarks is null) return;
        foreach (var ie in line.IndexMarks)
        {
            lit.WebNotation.Postprocess(ie.Text, lsu.UnitNotation);
            WebIndexing.IndexAt(ie, par);
        }
    }

    private static void TrimChunk(LsChunk chunk, LsParagraph par, bool above, bool below)
    {
        LsLine? firstDark = null;
        LsLine? lastDark = null;
        for (var line = chunk.FirstLine; line is not null; line = line.NextLine)
        {
            if (Str.IsWhitespace(line.Classification.Operand1) == false)
            {
                firstDark ??= line;
                lastDark = line;
            }
        }
        if (firstDark is null)
        {
            RemoveChunkFromPar(chunk, par);
        }
        else
        {
            if (above)
            {
                chunk.FirstLine = firstDark;
                chunk.FirstLine.PrevLine = null;
            }
            if (below)
            {
                chunk.LastLine = lastDark;
                chunk.LastLine!.NextLine = null;
            }
        }
    }

    private void ProcessChunks(LsUnit lsu)
    {
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
            {
                if (chunk.ChunkType == CommentaryChunk)
                {
                    // Upstream sets the first line, then the last, before unlinking either.
                    LsLine? firstDark = null;
                    LsLine? lastDark = null;
                    for (var line = chunk.FirstLine; line is not null; line = line.NextLine)
                        if (Str.IsWhitespace(line.Classification.Operand1) == false)
                        {
                            firstDark ??= line;
                            lastDark = line;
                        }
                    if (firstDark is null)
                    {
                        RemoveChunkFromPar(chunk, par);
                    }
                    else
                    {
                        chunk.FirstLine = firstDark;
                        chunk.LastLine = lastDark;
                        chunk.FirstLine.PrevLine = null;
                        chunk.LastLine!.NextLine = null;
                    }
                }

                if (chunk.ChunkType == ExtractChunk) ProcessExtractChunk(lsu, chunk, par);
                if (chunk.ChunkType == DefinitionChunk) ProcessDefinitionChunk(lsu, chunk);
                if (chunk.ChunkType == HolonDeclarationChunk) chunk.Metadata = chunk.FirstLine!.Classification;
                if (chunk.ChunkType == InsertionChunk)
                {
                    chunk.Metadata = chunk.FirstLine!.Classification;
                    if (chunk.Metadata.Minor == LineClassification.CarouselBelowMinor)
                    {
                        chunk.CarouselCaptionPosition = -1;
                        chunk.Metadata.Minor = LineClassification.CarouselSlideMinor;
                        chunk.FirstLine.Classification.Minor = LineClassification.CarouselSlideMinor;
                    }
                    else if (chunk.Metadata.Minor == LineClassification.CarouselAboveMinor)
                    {
                        chunk.CarouselCaptionPosition = 1;
                        chunk.Metadata.Minor = LineClassification.CarouselSlideMinor;
                        chunk.FirstLine.Classification.Minor = LineClassification.CarouselSlideMinor;
                    }
                }
            }
            if (Str.IsWhitespace(par.Titling.Operand1) && Str.IsWhitespace(par.Titling.Operand2) &&
                (par.FirstChunk is null))
                RemoveParFromUnit(par, lsu);
        }
    }

    private static void ProcessExtractChunk(LsUnit lsu, LsChunk chunk, LsParagraph par)
    {
        chunk.Metadata = LineClassification.New(LineClassification.ExtractStartMajor, LineClassification.CodeMinor);
        chunk.OnsetLine = chunk.FirstLine;
        if (chunk.OnsetLine is not null) chunk.OnsetLine.OwningChunk = chunk;
        if ((chunk.FirstLine is not null) && (chunk.FirstLine.Classification.Major == LineClassification.ExtractStartMajor))
        {
            chunk.Metadata = chunk.FirstLine.Classification;
            chunk.FirstLine = chunk.FirstLine.NextLine;
            if (chunk.FirstLine is null) chunk.LastLine = null;
            else chunk.FirstLine.PrevLine = null;
        }
        if ((chunk.LastLine is not null) && (chunk.LastLine.Classification.Major == LineClassification.ExtractEndMajor))
        {
            chunk.LastLine = chunk.LastLine.PrevLine;
            if (chunk.LastLine is null) chunk.FirstLine = null;
            else chunk.LastLine.NextLine = null;
        }
        if (chunk.FirstLine is null)
        {
            RemoveChunkFromPar(chunk, par);
        }
        else
        {
            var trimAbove = lsu.UnitNotation.HolonsTrimmedAbove;
            var trimBelow = lsu.UnitNotation.HolonsTrimmedBelow;
            if (trimAbove && trimBelow) TrimChunk(chunk, par, true, true);
            else if (trimAbove) TrimChunk(chunk, par, true, false);
            else if (trimBelow) TrimChunk(chunk, par, false, true);
        }
    }

    private void ProcessDefinitionChunk(LsUnit lsu, LsChunk chunk)
    {
        chunk.Metadata = chunk.FirstLine!.Classification;
        var lastDark = chunk.LastLine;
        for (var line = chunk.FirstLine; line is not null; line = line.NextLine)
            if ((line.Classification.Major != LineClassification.DefinitionContinuedMajor) ||
                (Str.IsWhitespace(line.Classification.Operand1) == false))
                lastDark = line;
        if (lastDark is null) throw new InternalErrorException("definition without header");
        chunk.LastLine = lastDark;
        chunk.LastLine.NextLine = null;
        chunk.LastLine.OwningChunk = chunk;
        var mr = new MatchResults();
        var defn = Str.New();
        F.WriteTo(defn, "%S", chunk.FirstLine.Classification.Operand1);
        if ((chunk.FirstLine.Classification.Minor == LineClassification.EnumerateCommandMinor) &&
            Regexp.Match(mr, chunk.FirstLine.Classification.Operand2, "from (%c+)"))
            F.WriteTo(defn, " %S", mr.Exp[0]);
        else
            F.WriteTo(defn, " %S", chunk.FirstLine.Classification.Operand2);
        chunk.CodeExcerpt = CodeExcerpts.New();
        lit.CodeExcerpts.Parse(lsu.LocalHolonNamespace, chunk.CodeExcerpt, chunk.FirstLine, defn,
            lsu.UnitNotation, lsu.Language);
        var miniTangle = Str.New();
        foreach (var hs0 in chunk.CodeExcerpt.SpliceList)
        {
            if ((hs0.Type == CodeExcerpts.CodeSplice) || (hs0.Type == CodeExcerpts.VerbatimSplice))
                F.WriteTo(miniTangle, "%S", hs0.Texts[0]);
            if ((hs0.Type == CodeExcerpts.ExpansionSplice) || (hs0.Type == CodeExcerpts.FileExpansionSplice))
                lit.WebErrors.RecordAt(Str.Literal("a definition cannot make use of a named holon"), chunk.FirstLine);
        }
        chunk.SymbolDefined = Str.New();
        chunk.SymbolValue = Str.New();
        var i = 0;
        while (Characters.IsWhitespace(Str.GetAt(miniTangle, i))) i++;
        while ((Str.GetAt(miniTangle, i) != 0) && (Characters.IsWhitespace(Str.GetAt(miniTangle, i)) == false))
        {
            Streams.PutC(Str.GetAt(miniTangle, i), chunk.SymbolDefined);
            i++;
        }
        while (Characters.IsWhitespace(Str.GetAt(miniTangle, i))) i++;
        var hs = chunk.CodeExcerpt.SpliceList.Count > 0 ? chunk.CodeExcerpt.SpliceList[0] : null;
        if ((hs is null) || (hs.Type != CodeExcerpts.CodeSplice))
            lit.WebErrors.RecordAt(Str.Literal("this definition does not begin with an identifier"), chunk.FirstLine);
        else
            Str.DeleteNCharacters(hs.Texts[0], i);
        while (Str.GetAt(miniTangle, i) != 0)
        {
            Streams.PutC(Str.GetAt(miniTangle, i), chunk.SymbolValue);
            i++;
        }
        Str.TrimWhiteSpace(chunk.SymbolValue);
    }

    private void FindImplicitPurpose(LsUnit lsu)
    {
        var sum = Conventions.NoSummary;
        if (lsu.Context is not null) sum = Conventions.GetInt(lsu.Context, Conventions.SummaryUnderTitle);
        if (sum == Conventions.PurposeSummary)
        {
            var par = lsu.FirstPar;
            if ((par is not null) && (par.FirstChunk is not null) && (par.FirstChunk == par.LastChunk) &&
                (par.FirstChunk.ChunkType == CommentaryChunk))
            {
                lsu.Purpose = LineClassification.New(LineClassification.CommentaryMajor, LineClassification.PurposeMinor);
                lsu.Purpose.Operand1 = Str.New();
                for (var line = par.FirstChunk.FirstLine; line is not null; line = line.NextLine)
                {
                    F.WriteTo(lsu.Purpose.Operand1, "%S", line.Classification.Operand1);
                    if (line.NextLine is not null) F.WriteTo(lsu.Purpose.Operand1, " ");
                }
                RemoveParFromUnit(par, lsu);
            }
        }
        if (sum == Conventions.PurposeIfItalicSummary)
        {
            var par = lsu.FirstPar;
            if ((par is not null) && (par.FirstChunk is not null) && (par.FirstChunk.ChunkType == CommentaryChunk))
            {
                var extracted = Str.New();
                LsLine? interrupted = null;
                for (var line = par.FirstChunk.FirstLine; line is not null; line = line.NextLine)
                {
                    if (Str.IsWhitespace(line.Classification.Operand1)) { interrupted = line; break; }
                    F.WriteTo(extracted, "%S", line.Classification.Operand1);
                    if (line.NextLine is not null) F.WriteTo(extracted, " ");
                }
                Str.TrimWhiteSpace(extracted);
                if ((Str.GetFirstChar(extracted) == '_') && (Str.GetLastChar(extracted) == '_'))
                {
                    Str.DeleteFirstCharacter(extracted);
                    Str.DeleteLastCharacter(extracted);
                    lsu.Purpose = LineClassification.New(LineClassification.CommentaryMajor, LineClassification.PurposeMinor);
                    lsu.Purpose.Operand1 = Str.Duplicate(extracted);
                    if ((interrupted is not null) && (interrupted.NextLine is not null))
                    {
                        par.FirstChunk.FirstLine = interrupted;
                        interrupted.PrevLine = null;
                    }
                    else
                    {
                        RemoveChunkFromPar(par.FirstChunk, par);
                    }
                }
                if (par.FirstChunk is null) RemoveParFromUnit(par, lsu);
            }
        }
    }

    private static void NoteExtractOptions(LsChunk chunk)
    {
        if ((chunk.Metadata.OptionsBitmap & LineClassifiers.HyperlinkedBit) != 0) chunk.Hyperlinked = true;
        if ((chunk.Metadata.OptionsBitmap & LineClassifiers.UndisplayedBit) != 0) chunk.Plainer = true;
    }

    private void CreateHolons(LsUnit lsu)
    {
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            var holonName = Str.New();
            var holonFilename = Str.New();
            int addendumFlag = 0;
            var fileHolonFlag = false;
            var holonBitmap = 0;
            for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
            {
                for (var line = chunk.FirstLine; line is not null; line = line.NextLine)
                    line.OwningChunk = chunk;
                if ((chunk.ChunkType == HolonDeclarationChunk) || (chunk.ChunkType == HolonFileChunk) ||
                    (chunk.ChunkType == HolonAddendumChunk) || (chunk.ChunkType == HolonFileAddendumChunk))
                {
                    if (Str.Len(holonName) > 0)
                        lit.WebErrors.RecordAt(Str.Literal("second fragment name declaration in one paragraph"), chunk.FirstLine);
                    Str.Clear(holonName);
                    Str.Clear(holonFilename);
                    F.WriteTo(holonName, "%S", chunk.FirstLine!.Classification.Operand1);
                    F.WriteTo(holonFilename, "%S", chunk.FirstLine.Classification.Operand2);
                    if (((chunk.ChunkType == HolonDeclarationChunk) || (chunk.ChunkType == HolonFileChunk)) &&
                        Str.EndsWith(holonName, Str.Literal("...")) &&
                        (Conventions.GetInt(lsu.Context!, Conventions.HolonsCanBeAbbreviated) != Conventions.EvenAbbrev))
                        lit.WebErrors.RecordAt(Str.Literal("a holon name must not end '...'"), chunk.FirstLine);
                    if ((chunk.ChunkType == HolonFileChunk) || (chunk.ChunkType == HolonFileAddendumChunk))
                        fileHolonFlag = true;
                    if ((chunk.ChunkType == HolonAddendumChunk) || (chunk.ChunkType == HolonFileAddendumChunk))
                        addendumFlag = 1;
                    if ((Conventions.GetInt(lsu.Context!, Conventions.HolonsCanBeAbbreviated) == Conventions.EvenAbbrev) &&
                        (addendumFlag == 0))
                        addendumFlag = NotApplicable;
                    holonBitmap = chunk.Metadata.OptionsBitmap;
                }
                if (chunk.ChunkType == ExtractChunk)
                {
                    switch (chunk.Metadata.Minor)
                    {
                        case LineClassification.CodeMinor:
                            MakeHolon(lsu, chunk, holonName, addendumFlag, fileHolonFlag, holonFilename, holonBitmap);
                            break;
                        case LineClassification.EarlyMinor:
                            MakeHolon(lsu, chunk, holonName, addendumFlag, fileHolonFlag, holonFilename, holonBitmap);
                            chunk.Holon!.PlacedEarly = true;
                            chunk.Metadata.Minor = LineClassification.CodeMinor;
                            break;
                        case LineClassification.VeryEarlyMinor:
                            MakeHolon(lsu, chunk, holonName, addendumFlag, fileHolonFlag, holonFilename, holonBitmap);
                            chunk.Holon!.PlacedVeryEarly = true;
                            chunk.Metadata.Minor = LineClassification.CodeMinor;
                            break;
                        case LineClassification.LateMinor:
                            MakeHolon(lsu, chunk, holonName, addendumFlag, fileHolonFlag, holonFilename, holonBitmap);
                            chunk.Holon!.PlacedLate = true;
                            chunk.Metadata.Minor = LineClassification.CodeMinor;
                            break;
                        case LineClassification.VeryLateMinor:
                            MakeHolon(lsu, chunk, holonName, addendumFlag, fileHolonFlag, holonFilename, holonBitmap);
                            chunk.Holon!.PlacedVeryLate = true;
                            chunk.Metadata.Minor = LineClassification.CodeMinor;
                            break;
                    }
                }
            }
            if (Str.Len(holonName) > 0)
                lit.WebErrors.RecordAt(Str.Literal("no code fragment follows name declaration"), par.FirstChunk!.FirstLine);
            for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
                if ((chunk.ChunkType == HolonDeclarationChunk) || (chunk.ChunkType == HolonFileChunk) ||
                    (chunk.ChunkType == HolonAddendumChunk) || (chunk.ChunkType == HolonFileAddendumChunk))
                    RemoveChunkFromPar(chunk, par);
        }
        lit.Holons.Scan(lsu.LocalHolonNamespace);
    }

    private void MakeHolon(LsUnit lsu, LsChunk chunk, TextStream holonName, int addendumFlag,
        bool fileHolonFlag, TextStream holonFilename, int holonBitmap)
    {
        var sanitised = Str.New();
        Holons.SanitiseName(sanitised, holonName);
        chunk.Holon = lit.Holons.New(lsu.Context, chunk, sanitised, addendumFlag, fileHolonFlag, holonFilename,
            lsu.LocalHolonNamespace, holonBitmap, lsu.UnitNotation, lsu.Language);
        if (chunk.Owner.Holon is not null)
            lit.WebErrors.RecordAt(Str.Literal("two code fragments in the same paragraph"), chunk.FirstLine);
        chunk.Owner.Holon = chunk.Holon;
        Str.Clear(holonName);
    }

    private void CheckCarousels(LsUnit lsu)
    {
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            LsChunk? inCarousel = null;
            for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
            {
                if ((chunk.ChunkType == InsertionChunk) && (chunk.Metadata.Minor == LineClassification.CarouselSlideMinor))
                    inCarousel ??= chunk;
                if ((chunk.ChunkType == InsertionChunk) && (chunk.Metadata.Minor == LineClassification.CarouselEndMinor))
                {
                    if (inCarousel is null)
                        lit.WebErrors.RecordAt(Str.Literal("no carousel to end"), chunk.OnsetLine);
                    inCarousel = null;
                }
                if ((chunk.Holon is not null) && (inCarousel is not null))
                    lit.WebErrors.RecordAt(Str.Literal("code cannot appear in a carousel slide"), chunk.OnsetLine);
                if ((chunk.ChunkType == DefinitionChunk) && (inCarousel is not null))
                    lit.WebErrors.RecordAt(Str.Literal("definitions cannot appear in a carousel slide"), chunk.OnsetLine);
            }
            if (inCarousel is not null)
                lit.WebErrors.RecordAt(Str.Literal("this carousel has no end"), inCarousel.OnsetLine);
        }
    }

    private void NoteFootnotes(LsParagraph par, ref int nextFootnote)
    {
        var nextFootnoteInPara = 1;
        LsFootnote? currentText = null;
        var before = Str.New();
        var cue = Str.New();
        var after = Str.New();
        for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
        {
            if (chunk.ChunkType != CommentaryChunk) continue;
            for (var line = chunk.FirstLine; line is not null; line = line.NextLine)
            {
                Str.Clear(before);
                Str.Clear(cue);
                Str.Clear(after);
                if (DetectFootnote(par.OwningUnit.UnitNotation, line.Text, before, cue, after))
                {
                    var thisIsACue = false;
                    var w = 0;
                    for (var i = 0; i < Str.Len(before); i++)
                    {
                        var c = Str.GetAt(before, i);
                        if (Characters.IsWhitespace(c) == false) thisIsACue = true;
                        if (c == ' ') w++;
                        if (c == '\t') w += 4;
                    }
                    if ((w < 4) && (thisIsACue == false))
                    {
                        var fn = new LsFootnote { FootnoteCueNumber = Str.Atoi(cue, 0) };
                        if (fn.FootnoteCueNumber != nextFootnoteInPara)
                        {
                            var err = Str.New();
                            F.WriteTo(err, "footnote should be numbered [%d], not [%d]",
                                nextFootnoteInPara, fn.FootnoteCueNumber);
                            lit.WebErrors.RecordAt(err, line);
                        }
                        nextFootnoteInPara++;
                        fn.FootnoteTextNumber = nextFootnote++;
                        fn.CueText = Str.New();
                        fn.CuedAlready = false;
                        F.WriteTo(fn.CueText, "%d", fn.FootnoteTextNumber);
                        par.Footnotes ??= [];
                        par.Footnotes.Add(fn);
                        par.FootnoteCount++;
                        currentText = fn;
                    }
                }
                line.FootnoteText = currentText;
            }
        }
    }

    private static void SpoolLine(TextStream line, TextFilePosition tfp, LsUnit lsu)
    {
        var cf = LineClassification.New(LineClassification.ExtractMatterMajor, LineClassification.NoMinor);
        cf.Operand1 = Str.Duplicate(line);
        var newLst = NewLine(tfp, line, cf);
        var oldLst = lsu.SpoolPoint!;
        newLst.NextLine = oldLst.NextLine;
        if (newLst.NextLine is not null) newLst.NextLine.PrevLine = newLst;
        else lsu.TempLastLine = newLst;
        newLst.PrevLine = oldLst;
        oldLst.NextLine = newLst;
        lsu.SpoolPoint = newLst;
    }

    public static void RemoveChunkFromPar(LsChunk chunk, LsParagraph par)
    {
        if (chunk == par.FirstChunk)
        {
            if (chunk == par.LastChunk)
            {
                par.FirstChunk = null;
                par.LastChunk = null;
            }
            else
            {
                par.FirstChunk = chunk.NextChunk;
                par.FirstChunk!.PrevChunk = null;
            }
        }
        else if (chunk == par.LastChunk)
        {
            par.LastChunk = chunk.PrevChunk;
            par.LastChunk!.NextChunk = null;
        }
        else
        {
            chunk.PrevChunk!.NextChunk = chunk.NextChunk;
            chunk.NextChunk!.PrevChunk = chunk.PrevChunk;
        }
    }

    /// <summary>Removes a paragraph; as upstream, removing one from the middle does not relink its successor backwards.</summary>
    public static void RemoveParFromUnit(LsParagraph par, LsUnit lsu)
    {
        if (par == lsu.FirstPar)
        {
            if (par == lsu.LastPar)
            {
                lsu.FirstPar = null;
                lsu.LastPar = null;
            }
            else
            {
                lsu.FirstPar = par.NextPar;
                lsu.FirstPar!.PrevPar = null;
            }
        }
        else if (par == lsu.LastPar)
        {
            lsu.LastPar = par.PrevPar;
            lsu.LastPar!.NextPar = null;
        }
        else
        {
            par.PrevPar!.NextPar = par.NextPar;
        }
    }

    public LsUnit CodeFragmentToUnit(LsNotation ntn, ProgrammingLanguage? language, TextStream? code, TextFilePosition tfp)
    {
        tfp = tfp.Clone();
        var lsu = BeginUnit(null, ntn, language, null, null);
        FeedParagraphStart(lsu, tfp);
        FeedCodeStart(lsu, tfp);
        var buffer = Str.New();
        for (var i = 0; i < Str.Len(code); i++)
        {
            var c = Str.GetAt(code, i);
            if (c == '\n')
            {
                FeedCodeLine(lsu, tfp, buffer);
                tfp.LineCount++;
                Str.Clear(buffer);
            }
            else
            {
                Streams.PutC(c, buffer);
            }
        }
        if (Str.Len(buffer) > 0) FeedCodeLine(lsu, tfp, buffer);
        FeedCodeEnd(lsu, tfp);
        CompleteUnit(lsu);
        lit.Holons.VetUsage(lsu);
        return lsu;
    }

    public static TextStream? UnitNamespace(LsUnit? lsu) =>
        (lsu is not null) && (lsu.Heading.Minor == LineClassification.SectionHeadingMinor) ? lsu.Heading.Operand4 : null;

    public static TextStream? UnitPurpose(LsUnit? lsu) =>
        (lsu is not null) && (lsu.Purpose.Minor == LineClassification.PurposeMinor) ? lsu.Purpose.Operand1 : null;

    public static bool UnitHasPurpose(LsUnit? lsu) => Str.Len(UnitPurpose(lsu)) > 0;

    public static TextStream ParOrnament(LsParagraph par) => Str.Literal("S");

    private static LsHolon? RootHolon(LsParagraph? par)
    {
        if ((par is null) || (par.Holon is null)) return null;
        var holon = par.Holon;
        while (holon.AddendumTo is not null) holon = holon.AddendumTo;
        return holon;
    }

    public static bool ParContainsEarlyCode(LsParagraph? par) => RootHolon(par)?.PlacedEarly ?? false;

    public static bool ParContainsVeryEarlyCode(LsParagraph? par) => RootHolon(par)?.PlacedVeryEarly ?? false;

    public static bool ParContainsLateCode(LsParagraph? par) => RootHolon(par)?.PlacedLate ?? false;

    public static bool ParContainsVeryLateCode(LsParagraph? par) => RootHolon(par)?.PlacedVeryLate ?? false;

    /// <summary>True for a chunk of code in a holon (upstream's <c>LiterateSource::is_code_chunk</c>).</summary>
    public static bool IsCodeChunk(LsChunk? chunk) => (chunk is not null) && (chunk.ChunkType == ExtractChunk) && (chunk.Holon is not null);

    public static LsSection? SectionOfPar(LsParagraph? par) => par?.OwningUnit?.OwningSection;

    public static LsParagraph? ParOfLine(LsLine? line) => line?.OwningChunk?.Owner;

    public static LsUnit? UnitOfLine(LsLine? line) => ParOfLine(line)?.OwningUnit;

    public static LsSection? SectionOfLine(LsLine? line) => SectionOfPar(ParOfLine(line));

    public static bool DetectFootnote(LsNotation ntn, TextStream? matter, TextStream before, TextStream cue, TextStream after)
    {
        if (ntn.FootnotesInCommentary)
        {
            var onNotation = Str.Literal("[");
            var offNotation = Str.Literal("]");
            var n1 = Str.Len(onNotation);
            var n2 = Str.Len(offNotation);
            if ((n1 > 0) && (n2 > 0))
                for (var i = 0; i < Str.Len(matter); i++)
                {
                    if (Str.IncludesAt(matter, i, onNotation))
                    {
                        var j = i + n1 + 1;
                        while (j < Str.Len(matter))
                        {
                            if (Str.IncludesAt(matter, j, offNotation))
                            {
                                var b = Str.New();
                                var c = Str.New();
                                var a = Str.New();
                                Str.Substr(b, Str.Start(matter), Str.At(matter, i));
                                Str.Substr(c, Str.At(matter, i + n1), Str.At(matter, j));
                                Str.Substr(a, Str.At(matter, j + n2), Str.End(matter));
                                var allow = true;
                                for (var k = 0; k < Str.Len(c); k++)
                                    if (Characters.IsDigit(Str.GetAt(c, k)) == false)
                                        allow = false;
                                if (allow)
                                {
                                    Str.Clear(before); Str.Copy(before, b);
                                    Str.Clear(cue); Str.Copy(cue, c);
                                    Str.Clear(after); Str.Copy(after, a);
                                    return true;
                                }
                            }
                            j++;
                        }
                    }
                }
        }
        return false;
    }

    public void ProcessChunk(LsChunk chunk, NotationRewritingMachine nrm)
    {
        for (var line = chunk.FirstLine; line is not null; line = line.NextLine)
        {
            var before = line.Classification.Operand1;
            var after = Str.New();
            lit.WebNotation.Rewrite(after, before, nrm);
            line.Classification.Operand1 = after;
        }
    }
}

/// <summary>Tags on paragraphs (upstream's <c>ParagraphTags::</c>).</summary>
public static class ParagraphTags
{
    public static void TagWithCaption(LsParagraph? par, TextStream? tag, TextStream? caption)
    {
        if (Str.Len(tag) == 0) throw new InternalErrorException("empty tag name");
        if (par is null) return;
        par.Taggings ??= [];
        foreach (var pt in par.Taggings)
            if (Str.Eq(pt.TheTag, tag) && Str.Eq(pt.Caption, caption))
                return;
        var tagging = new LiterateSourceTagging
        {
            TheTag = Str.Duplicate(tag),
            Caption = caption is not null ? Str.Duplicate(caption) : Str.New(),
        };
        par.Taggings.Add(tagging);
    }

    public static void Tag(LsParagraph? par, TextStream? text)
    {
        if (Str.Len(text) == 0) throw new InternalErrorException("empty tag name");
        if (par is null) return;
        var name = Str.New();
        Str.Copy(name, text);
        var caption = Str.New();
        var mr = new MatchResults();
        if (Regexp.Match(mr, name, "(%c+?): (%c+)"))
        {
            Str.Copy(name, mr.Exp[0]);
            Str.Copy(caption, mr.Exp[1]);
        }
        TagWithCaption(par, name, caption);
    }
}
