// Ported from inweb, literate module: Chapter 2/Line Classification.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// How a line has been classified (upstream's <c>ls_class</c>). As in upstream, this is a
/// value: assigning it copies it, and its fields can be changed in place.
/// </summary>
public struct LsClass
{
    public int Major;
    public int Minor;
    public int OptionsBitmap;
    public int WhitespaceNature;
    public int FollowsTitle;
    public TextStream? Operand1;
    public TextStream? Operand2;
    public TextStream? Operand3;
    public TextStream? Operand4;
    public List<TextStream>? TagList;
}

/// <summary>The result of classifying a line (upstream's <c>ls_class_parsing</c>), also a value.</summary>
public struct LsClassParsing
{
    public LsClass Cf;
    public bool ImpliesParagraph;
    public bool ImpliesExtract;
    public bool ImpliesExtractEnd;
    public TextStream? Residue;
    public LsClass ResidueCf;
    public TextStream? Error;
    public List<LsIndexMark>? IndexMarks;
}

/// <summary>Classifying lines of literate source (upstream's <c>LineClassification::</c>).</summary>
public sealed class LineClassification(LiterateModule lit)
{
    public const int UnclassifiedMajor = 0;
    public const int NoMinor = 0;
    public const int ParagraphStartMajor = 1;
    public const int HeadingCommandMinor = 1;
    public const int SectionHeadingMinor = 2;
    public const int CommentaryMajor = 2;
    public const int PurposeMinor = 3;
    public const int ExtractStartMajor = 3;
    public const int CodeMinor = 4;
    public const int EarlyMinor = 5;
    public const int VeryEarlyMinor = 6;
    public const int LateMinor = 7;
    public const int VeryLateMinor = 8;
    public const int TextAsMinor = 9;
    public const int TextFromAsMinor = 10;
    public const int TextFromMinor = 11;
    public const int TextToMinor = 12;
    public const int TextMinor = 13;
    public const int ExtractMatterMajor = 4;
    public const int ExtractEndMajor = 5;
    public const int DefinitionMajor = 6;
    public const int DefineCommandMinor = 14;
    public const int DefaultCommandMinor = 15;
    public const int EnumerateCommandMinor = 16;
    public const int FormatCommandMinor = 17;
    public const int SilentlyFormatCommandMinor = 18;
    public const int DefinitionContinuedMajor = 7;
    public const int HolonDeclarationMajor = 8;
    public const int AddendumMinor = 19;
    public const int FileMinor = 20;
    public const int FileAddendumMinor = 21;
    public const int InsertionMajor = 9;
    public const int AudioMinor = 22;
    public const int CarouselAboveMinor = 23;
    public const int CarouselBelowMinor = 24;
    public const int CarouselEndMinor = 25;
    public const int CarouselSlideMinor = 26;
    public const int DownloadMinor = 27;
    public const int EmbeddedAvMinor = 28;
    public const int FigureMinor = 29;
    public const int HtmlMinor = 30;
    public const int VideoMinor = 31;
    public const int QuotationMajor = 10;
    public const int IncludeFileMajor = 11;
    public const int DefinitionsHereMajor = 12;
    public const int ClassesHereMajor = 13;
    public const int PartitionMajor = 14;
    public const int InclusivePartitionMinor = 32;

    public const int WhiteLineshade = 0;
    public const int IndentedBlackLineshade = 1;
    public const int BlackLineshade = 2;

    private const int MaxResidueOrOptionsIterations = 1000;

    public static bool ExtractLinesCanFollow(int major, int minor)
    {
        switch (major)
        {
            case HolonDeclarationMajor: return true;
            case ExtractMatterMajor: return true;
            case ExtractStartMajor:
                if ((minor == TextFromMinor) || (minor == TextFromAsMinor)) return false;
                return true;
        }
        return false;
    }

    public static bool CodeLinesCanFollow(int major, int minor)
    {
        switch (major)
        {
            case HolonDeclarationMajor: return true;
            case ExtractMatterMajor: return minor != TextMinor;
        }
        return false;
    }

    public static bool DefinitionLinesCanFollow(int major, int minor) =>
        (major == DefinitionContinuedMajor) || (major == DefinitionMajor);

    public static LsClass New(int major, int minor) => new()
    {
        Major = major,
        Minor = minor,
        OptionsBitmap = 0,
        WhitespaceNature = BlackLineshade,
        FollowsTitle = 0,
    };

    public static LsClass Unclassified() => New(UnclassifiedMajor, NoMinor);

    public static int Shade(TextStream? line)
    {
        var wsc = 0;
        var shade = WhiteLineshade;
        for (var i = 0; i < Str.Len(line); i++)
        {
            switch (Str.GetAt(line, i))
            {
                case ' ': wsc++; break;
                case '\t': wsc = (wsc / 4) * 4 + 4; break;
                default: shade = IndentedBlackLineshade; i = Str.Len(line); break;
            }
        }
        if ((wsc < 4) && (shade == IndentedBlackLineshade)) shade = BlackLineshade;
        return shade;
    }

    public static LsClassParsing NewResults(int major, int minor) => new()
    {
        Cf = New(major, minor),
        Residue = null,
        ResidueCf = Unclassified(),
        ImpliesParagraph = false,
        ImpliesExtract = false,
        ImpliesExtractEnd = false,
        Error = null,
        IndexMarks = null,
    };

    public LsClassParsing Classify(LsNotation ntn, TextStream? line, LsClass previously, bool sff)
    {
        TextStream? error = null;

        var processed = Str.New();
        lit.WebNotation.Rewrite(processed, line, ntn.Preprocessor);

        var indexedText = Str.New();
        var l = lit.WebIndexing.IndexFromLine(indexedText, processed, ntn, ref error);

        var results = PassThroughClassifier(ntn, indexedText, previously, sff);
        if (results.Cf.Major == UnclassifiedMajor)
        {
            results = NewResults(ExtractMatterMajor, NoMinor);
            results.Cf.Operand1 = Str.Duplicate(indexedText);
            if (previously.Major == UnclassifiedMajor)
            {
                results.ImpliesParagraph = true;
                results.ImpliesExtract = true;
            }
        }
        results.IndexMarks = l;
        if (error is not null) results.Error = error;
        lit.WebNotation.Postprocess(results.Error, ntn);
        return results;
    }

    private LsClassParsing PassThroughClassifier(LsNotation ntn, TextStream line, LsClass previously, bool sff)
    {
        var context = new LsClassifierContext { Previously = previously, Ntn = ntn, SingleFile = sff };
        var followsExtract = ExtractLinesCanFollow(previously.Major, previously.Minor);
        var firstLine = previously.Major == UnclassifiedMajor;
        context.WhitespaceNature = Shade(line);
        if (context.WhitespaceNature == WhiteLineshade)
        {
            LsClassParsing r;
            if (followsExtract && (previously.Major != HolonDeclarationMajor))
                r = NewResults(ExtractMatterMajor, NoMinor);
            else r = NewResults(CommentaryMajor, NoMinor);
            r.Cf.WhitespaceNature = context.WhitespaceNature;
            r.Cf.FollowsTitle = previously.FollowsTitle;
            return r;
        }

        var res = NewResults(ExtractMatterMajor, NoMinor);
        var material = Str.New();
        var second = Str.New();
        var third = Str.New();
        var fourth = Str.New();
        var options = Str.New();
        var residue = Str.New();
        var wildcards = new TextStream?[LineClassifiers.NoDefinedWildcards];
        wildcards[LineClassifiers.MaterialWildcard] = material;
        wildcards[LineClassifiers.SecondWildcard] = second;
        wildcards[LineClassifiers.ThirdWildcard] = third;
        wildcards[LineClassifiers.FourthWildcard] = fourth;
        wildcards[LineClassifiers.OptionsWildcard] = options;
        wildcards[LineClassifiers.ResidueWildcard] = residue;

        var or = LineClassifiers.Match(ntn.MainClassifier, line, context, wildcards);
        if (or is not null)
        {
            var bitmap = or.Outcome.OptionsApplied;
            res = OutcomeResults(or, line, material, second, third, fourth, firstLine, followsExtract);
            res.Cf.OptionsBitmap = or.Outcome.OptionsApplied;
            res.Cf.WhitespaceNature = context.WhitespaceNature;
            if (or.Outcome.NewParagraph) res.ImpliesParagraph = true;
            if (Str.Len(residue) > 0)
            {
                res.Residue = Str.Duplicate(residue);
                var never = Unclassified();
                var residueContext = new LsClassifierContext
                {
                    Previously = never,
                    SingleFile = context.SingleFile,
                    WhitespaceNature = BlackLineshade,
                    Ntn = context.Ntn,
                };
                var ni = 0;
                while ((Str.Len(res.Residue) > 0) && (ni++ < MaxResidueOrOptionsIterations))
                {
                    var rr = LineClassifiers.Match(ntn.ResidueClassifier[or.Outcome.OutcomeId],
                        res.Residue, residueContext, wildcards);
                    if (rr is null) break;
                    switch (rr.Outcome.OutcomeId)
                    {
                        case LineClassifiers.ParagraphTagOutcome:
                            {
                                var tag = Str.Duplicate(material);
                                res.Cf.TagList ??= [];
                                res.Cf.TagList.Add(tag);
                                break;
                            }
                        case LineClassifiers.ParagraphTitlingOutcome:
                            res.Cf.Operand1 = Str.Duplicate(material);
                            break;
                    }
                    if (rr.Outcome.OutcomeId == LineClassifiers.ParagraphTagOutcome)
                    {
                        var tag = Str.Duplicate(material);
                        res.Cf.TagList ??= [];
                        res.Cf.TagList.Add(tag);
                    }
                    res.Residue = Str.Duplicate(residue);
                }
            }
            if (Str.Len(options) > 0)
            {
                var opts = Str.New();
                lit.Foundation.WriteTo(opts, "%S", options);
                var never = Unclassified();
                var optionsContext = new LsClassifierContext
                {
                    Previously = never,
                    SingleFile = context.SingleFile,
                    WhitespaceNature = BlackLineshade,
                    Ntn = context.Ntn,
                };
                var ni = 0;
                while ((Str.Len(opts) > 0) && (ni++ < MaxResidueOrOptionsIterations))
                {
                    var opr = LineClassifiers.Match(ntn.OptionsClassifier[or.Outcome.OutcomeId],
                        opts, optionsContext, wildcards);
                    if (opr is null) break;
                    if (Str.Len(opr.Outcome.Error) > 0)
                    {
                        res.Error = opr.Outcome.Error;
                    }
                    else
                    {
                        var b = LineClassifiers.OptionBit(opr.Outcome.OutcomeId);
                        if (b == -1)
                        {
                            res.Error = Str.New();
                            lit.Foundation.WriteTo(res.Error, "outcome which is not an option: '%S'", opts);
                        }
                        else
                        {
                            bitmap |= b;
                        }
                    }
                    Str.Clear(opts);
                    Str.Copy(opts, options);
                }
                if (Str.Len(opts) > 0)
                {
                    res.Error = Str.New();
                    lit.Foundation.WriteTo(res.Error, "unknown material in options: '%S'", opts);
                }
            }
            if (Str.Len(or.Outcome.Error) > 0) res.Error = or.Outcome.Error;
            if (bitmap != 0)
            {
                res.Cf.OptionsBitmap = bitmap;
                switch (or.Outcome.OutcomeId)
                {
                    case LineClassifiers.NamelessHolonOutcome:
                        if ((bitmap & LineClassifiers.EarlyHolonBit) != 0) res.Cf.Minor = EarlyMinor;
                        if ((bitmap & LineClassifiers.VeryEarlyHolonBit) != 0) res.Cf.Minor = VeryEarlyMinor;
                        if ((bitmap & LineClassifiers.LateHolonBit) != 0) res.Cf.Minor = LateMinor;
                        if ((bitmap & LineClassifiers.VeryLateHolonBit) != 0) res.Cf.Minor = VeryLateMinor;
                        break;
                    case LineClassifiers.NamedHolonOutcome:
                        if ((bitmap & LineClassifiers.ContinuationBit) != 0) res.Cf.Minor = AddendumMinor;
                        if ((bitmap & LineClassifiers.TangledToHolonBit) != 0)
                            res.Cf.Operand2 = Str.Duplicate(wildcards[LineClassifiers.SecondWildcard]);
                        break;
                    case LineClassifiers.FileHolonOutcome:
                        if ((bitmap & LineClassifiers.ContinuationBit) != 0) res.Cf.Minor = FileAddendumMinor;
                        break;
                    case LineClassifiers.FormatIdentifierOutcome:
                        if ((bitmap & LineClassifiers.SilentBit) != 0) res.Cf.Minor = SilentlyFormatCommandMinor;
                        break;
                    case LineClassifiers.CarouselSlideOutcome:
                        if ((bitmap & LineClassifiers.CaptionAboveBit) != 0) res.Cf.Minor = CarouselAboveMinor;
                        if ((bitmap & LineClassifiers.CaptionBelowBit) != 0) res.Cf.Minor = CarouselBelowMinor;
                        break;
                    case LineClassifiers.PartitionOutcome:
                        if ((bitmap & LineClassifiers.InclusiveBit) != 0) res.Cf.Minor = InclusivePartitionMinor;
                        break;
                    case LineClassifiers.DefinitionOutcome:
                        if ((bitmap & LineClassifiers.DefaultBit) != 0) res.Cf.Minor = DefaultCommandMinor;
                        break;
                }
            }
        }
        return res;
    }

    private static LsClassParsing OutcomeResults(LsNotationRule or, TextStream line, TextStream material,
        TextStream second, TextStream third, TextStream fourth, bool firstLine, bool followsExtract)
    {
        LsClassParsing res;
        switch (or.Outcome.OutcomeId)
        {
            case LineClassifiers.CommentaryOutcome:
                res = NewResults(CommentaryMajor, NoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                if (firstLine || followsExtract) res.ImpliesParagraph = true;
                break;
            case LineClassifiers.PurposeOutcome:
                res = NewResults(CommentaryMajor, PurposeMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                if (firstLine || followsExtract) res.ImpliesParagraph = true;
                break;
            case LineClassifiers.DefinitionContinuedOutcome:
                res = NewResults(DefinitionContinuedMajor, NoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.QuotationOutcome:
                res = NewResults(QuotationMajor, NoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.CodeOutcome:
                res = NewResults(ExtractMatterMajor, NoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                if (followsExtract == false) res.ImpliesExtract = true;
                break;
            case LineClassifiers.TitleOutcome:
                res = NewResults(ParagraphStartMajor, SectionHeadingMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                res.Cf.Operand2 = Str.Duplicate(second);
                if (Str.Len(third) > 0) res.Cf.Operand3 = Str.Duplicate(third);
                if (Str.Len(fourth) > 0) res.Cf.Operand4 = Str.Duplicate(fourth);
                res.Cf.FollowsTitle = 1;
                if ((or.Outcome.OptionsApplied & LineClassifiers.WithPurposeBit) != 0)
                {
                    var mr = new MatchResults();
                    if (Regexp.Match(mr, res.Cf.Operand1, "(%c+): *(%c+)"))
                    {
                        res.Cf.Operand1 = Str.Duplicate(mr.Exp[0]);
                        res.Residue = Str.Duplicate(mr.Exp[1]);
                        res.ResidueCf = New(CommentaryMajor, PurposeMinor);
                    }
                }
                break;
            case LineClassifiers.NamelessHolonOutcome:
                res = NewResults(ExtractStartMajor, CodeMinor);
                break;
            case LineClassifiers.EndExtractOutcome:
                res = NewResults(ExtractEndMajor, NoMinor);
                break;
            case LineClassifiers.ExtractOutcome:
                res = NewResults(ExtractMatterMajor, TextMinor);
                res.Cf.Operand1 = Str.Duplicate(line);
                if (followsExtract == false) res.ImpliesExtract = true;
                break;
            case LineClassifiers.AudioOutcome:
                res = NewResults(InsertionMajor, AudioMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.VideoOutcome:
                res = NewResults(InsertionMajor, VideoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.FigureOutcome:
                res = NewResults(InsertionMajor, FigureMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                if (Str.Len(second) > 0) res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.HtmlOutcome:
                res = NewResults(InsertionMajor, HtmlMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.DownloadOutcome:
                res = NewResults(InsertionMajor, DownloadMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                if (Str.Len(second) > 0) res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.EmbeddedVideoOutcome:
                res = NewResults(InsertionMajor, EmbeddedAvMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.CarouselSlideOutcome:
                res = NewResults(InsertionMajor, CarouselSlideMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.CarouselEndOutcome:
                res = NewResults(InsertionMajor, CarouselEndMinor);
                break;
            case LineClassifiers.DefinitionOutcome:
                res = NewResults(DefinitionMajor, DefineCommandMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.FormatIdentifierOutcome:
                res = NewResults(DefinitionMajor, FormatCommandMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.EnumerationOutcome:
                res = NewResults(DefinitionMajor, EnumerateCommandMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.NamedHolonOutcome:
                res = NewResults(HolonDeclarationMajor, NoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                if (followsExtract) res.ImpliesParagraph = true;
                break;
            case LineClassifiers.MakeDefinitionsHereOutcome:
                res = NewResults(DefinitionsHereMajor, NoMinor);
                if (followsExtract) res.ImpliesParagraph = true;
                break;
            case LineClassifiers.MakeClassesHereOutcome:
                res = NewResults(ClassesHereMajor, NoMinor);
                if (followsExtract) res.ImpliesParagraph = true;
                break;
            case LineClassifiers.FileHolonOutcome:
                res = NewResults(HolonDeclarationMajor, FileMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                if (followsExtract) res.ImpliesParagraph = true;
                break;
            case LineClassifiers.BeginParagraphOutcome:
                if (Str.Len(material) > 0) res = NewResults(ParagraphStartMajor, NoMinor);
                else res = NewResults(ParagraphStartMajor, HeadingCommandMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.TextExtractOutcome:
                res = NewResults(ExtractStartMajor, TextMinor);
                if (Str.Len(material) > 0) res.Cf.Minor = TextAsMinor;
                if (Str.Len(second) > 0) res.Cf.Minor = TextFromMinor;
                if ((Str.Len(material) > 0) && (Str.Len(second) > 0)) res.Cf.Minor = TextFromAsMinor;
                res.Cf.Operand1 = Str.Duplicate(material);
                res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.TextAsCodeExtractOutcome:
                res = NewResults(ExtractStartMajor, TextAsMinor);
                res.Cf.Operand1 = null;
                if (Str.Len(second) > 0) res.Cf.Minor = TextFromAsMinor;
                res.Cf.Operand2 = Str.Duplicate(second);
                break;
            case LineClassifiers.TextExtractToOutcome:
                res = NewResults(ExtractStartMajor, TextToMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.IncludeFileOutcome:
                res = NewResults(IncludeFileMajor, NoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                break;
            case LineClassifiers.PartitionOutcome:
                res = NewResults(PartitionMajor, NoMinor);
                res.Cf.Operand1 = Str.Duplicate(material);
                res.Cf.Operand2 = Str.Duplicate(second);
                break;
            default:
                throw new InternalErrorException("unimplemented rule outcome");
        }
        return res;
    }
}
