// Ported from inweb, literate module: Chapter 2/Line Classifiers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A list of rules for classifying lines (upstream's <c>ls_classifier</c>).</summary>
public sealed class LsClassifier
{
    public List<LsNotationRule> Rules = [];
}

/// <summary>Upstream's <c>ls_notation_rule_condition</c>.</summary>
public struct LsNotationRuleCondition
{
    public bool Negated;
    public int AtomicCondition;
}

/// <summary>A token in a rule's pattern (upstream's <c>ls_srtoken</c>).</summary>
public struct LsSrToken
{
    public TextStream? FixedContent;
    public int Wildcard;
    public bool Whitespace;
    public bool Nonwhitespace;
    public bool Digital;
}

/// <summary>Upstream's <c>ls_notation_rule_pattern</c>.</summary>
public sealed class LsNotationRulePattern
{
    public int StripIndents;
    public int NoTokens;
    public LsSrToken[] Tokens = new LsSrToken[LineClassifiers.MaxTokens];
    public TextStream? ParsedFrom;
}

/// <summary>Upstream's <c>ls_notation_rule_outcome</c>.</summary>
public struct LsNotationRuleOutcome
{
    public int OutcomeId;
    public int OptionsApplied;
    public bool NewParagraph;
    public TextStream? Error;
}

/// <summary>Upstream's <c>ls_notation_rule</c>.</summary>
public sealed class LsNotationRule
{
    public LsNotationRuleCondition Condition;
    public LsNotationRulePattern Pattern = null!;
    public LsNotationRuleOutcome Outcome;
}

/// <summary>Upstream's <c>ls_classifier_context</c>.</summary>
public sealed class LsClassifierContext
{
    public LsClass Previously;
    public bool SingleFile;
    public int WhitespaceNature;
    public LsNotation Ntn = null!;
}

/// <summary>Rules for classifying lines (upstream's <c>LineClassifiers::</c>).</summary>
public static class LineClassifiers
{
    public const int AnyCondition = 0;
    public const int FirstLineCondition = 1;
    public const int FirstLineSfCondition = 2;
    public const int FollowingTitleCondition = 3;
    public const int DefinitionCondition = 4;
    public const int ExtractCondition = 5;
    public const int HolonCondition = 6;
    public const int TextExtractCondition = 7;
    public const int IndentedCondition = 8;
    public const int PtagSupportedCondition = 9;

    public const int MaterialWildcard = 0;
    public const int SecondWildcard = 1;
    public const int ThirdWildcard = 2;
    public const int FourthWildcard = 3;
    public const int OptionsWildcard = 4;
    public const int ResidueWildcard = 5;
    public const int NoDefinedWildcards = 6;
    public const int MaxTokens = 2 * NoDefinedWildcards + 1;

    public const int NoOutcome = 0;
    public const int AudioOutcome = 1;
    public const int BeginParagraphOutcome = 2;
    public const int CarouselEndOutcome = 3;
    public const int CarouselSlideOutcome = 4;
    public const int CodeOutcome = 5;
    public const int CommentaryOutcome = 6;
    public const int DefinitionOutcome = 7;
    public const int DefinitionContinuedOutcome = 8;
    public const int DownloadOutcome = 9;
    public const int EmbeddedVideoOutcome = 10;
    public const int EndExtractOutcome = 11;
    public const int EnumerationOutcome = 12;
    public const int ExtractOutcome = 13;
    public const int FigureOutcome = 14;
    public const int FileHolonOutcome = 15;
    public const int FormatIdentifierOutcome = 16;
    public const int HtmlOutcome = 17;
    public const int IncludeFileOutcome = 18;
    public const int MakeDefinitionsHereOutcome = 19;
    public const int MakeClassesHereOutcome = 20;
    public const int NamedHolonOutcome = 21;
    public const int NamelessHolonOutcome = 22;
    public const int ParagraphTagOutcome = 23;
    public const int ParagraphTitlingOutcome = 24;
    public const int PartitionOutcome = 25;
    public const int PurposeOutcome = 26;
    public const int QuotationOutcome = 27;
    public const int TextAsCodeExtractOutcome = 28;
    public const int TextExtractOutcome = 29;
    public const int TextExtractToOutcome = 30;
    public const int TitleOutcome = 31;
    public const int VideoOutcome = 32;
    public const int HyperlinkedOutcome = 33;
    public const int UndisplayedOutcome = 34;
    public const int WebwideHolonOutcome = 35;
    public const int TangledToHolonOutcome = 36;
    public const int VeryEarlyHolonOutcome = 37;
    public const int EarlyHolonOutcome = 38;
    public const int LateHolonOutcome = 39;
    public const int VeryLateHolonOutcome = 40;
    public const int ContinuationOutcome = 41;
    public const int SuperheadingOutcome = 42;
    public const int Level1Outcome = 43;
    public const int Level2Outcome = 44;
    public const int Level3Outcome = 45;
    public const int Level4Outcome = 46;
    public const int Level5Outcome = 47;
    public const int SilentOutcome = 48;
    public const int WithPurposeOutcome = 49;
    public const int CaptionAboveOutcome = 50;
    public const int CaptionBelowOutcome = 51;
    public const int InclusiveOutcome = 52;
    public const int DefaultOutcome = 53;
    public const int NoDefinedOutcomes = 54;

    public const int HyperlinkedBit = 0x000100;
    public const int UndisplayedBit = 0x000200;
    public const int WebwideHolonBit = 0x000400;
    public const int TangledToHolonBit = 0x000800;
    public const int VeryEarlyHolonBit = 0x001000;
    public const int EarlyHolonBit = 0x002000;
    public const int LateHolonBit = 0x004000;
    public const int VeryLateHolonBit = 0x008000;
    public const int ContinuationBit = 0x010000;
    public const int SuperheadingBit = 0x020000;
    public const int Level1Bit = 0x040000;
    public const int Level2Bit = 0x080000;
    public const int Level3Bit = 0x100000;
    public const int Level4Bit = 0x200000;
    public const int Level5Bit = 0x400000;
    public const int SilentBit = 0x800000;
    public const int WithPurposeBit = 0x1000000;
    public const int CaptionAboveBit = 0x2000000;
    public const int CaptionBelowBit = 0x4000000;
    public const int InclusiveBit = 0x8000000;
    public const int DefaultBit = 0x10000000;

    public static LsClassifier New() => new();

    public static void AddRule(LsClassifier lc, LsNotationRule r) => lc.Rules.Add(r);

    public static LsNotationRule NewRule(LsNotationRuleCondition condition, LsNotationRulePattern pattern,
        LsNotationRuleOutcome outcome) => new() { Condition = condition, Outcome = outcome, Pattern = pattern };

    /// <summary>Parses a rule <c>PATTERN ==> OUTCOME</c>, adding it to the classifier; returns an error or null.</summary>
    public static TextStream? ParseRule(LiterateModule lit, LsClassifier lc, TextStream? pt, TextStream? tail)
    {
        var mr = new MatchResults();
        TextStream? error = null;
        var condition = TruthCondition();
        if (Regexp.Match(mr, tail, "(%c+) if (%c+)"))
        {
            tail = mr.Exp[0];
            condition = ParseCondition(lit.Foundation, mr.Exp[1], ref error);
        }
        if (Str.Len(error) == 0)
        {
            var outcome = ParseOutcome(lit.Foundation, tail, ref error);
            if (Str.Len(error) == 0)
            {
                var pattern = ParsePattern(pt, lit.Conventions.GenericSet(), ref error);
                if (Str.Len(error) == 0)
                    AddRule(lc, NewRule(condition, pattern, outcome));
            }
        }
        return error;
    }

    public static LsNotationRule? Match(LsClassifier lc, TextStream? fullText, LsClassifierContext context,
        TextStream?[] wildcards)
    {
        foreach (var r in lc.Rules)
            if (ConditionMet(r.Condition, context))
                if (MatchPattern(r.Pattern, fullText, wildcards))
                    return r;
        return null;
    }

    public static LsNotationRuleCondition TruthCondition() => new() { AtomicCondition = AnyCondition, Negated = false };

    public static LsNotationRuleCondition ParseCondition(FoundationModule f, TextStream? ct, ref TextStream? error)
    {
        var condition = TruthCondition();
        var mr = new MatchResults();
        if (Regexp.Match(mr, ct, "not (%c+)"))
        {
            condition = ParseCondition(f, mr.Exp[0], ref error);
            condition.Negated = !condition.Negated;
            return condition;
        }
        var ac = -1;
        if (Str.Eq(ct, Str.Literal("on first line"))) ac = FirstLineCondition;
        if (Str.Eq(ct, Str.Literal("on first line of only file"))) ac = FirstLineSfCondition;
        if (Str.Eq(ct, Str.Literal("following title"))) ac = FollowingTitleCondition;
        if (Str.Eq(ct, Str.Literal("in definition context"))) ac = DefinitionCondition;
        if (Str.Eq(ct, Str.Literal("in extract context"))) ac = ExtractCondition;
        if (Str.Eq(ct, Str.Literal("in textextract context"))) ac = TextExtractCondition;
        if (Str.Eq(ct, Str.Literal("in holon context"))) ac = HolonCondition;
        if (Str.Eq(ct, Str.Literal("in indented context"))) ac = IndentedCondition;
        if (Str.Eq(ct, Str.Literal("paragraph tags supported"))) ac = PtagSupportedCondition;
        // As upstream, this tests the truth condition rather than the parsed one, so an
        // unknown condition is not reported: it is recorded as -1, which always applies.
        if (condition.AtomicCondition < 0)
        {
            error = Str.New();
            f.WriteTo(error, "unknown condition '%S'", ct);
            condition.AtomicCondition = AnyCondition;
        }
        else
        {
            condition.AtomicCondition = ac;
        }
        return condition;
    }

    public static bool ConditionMet(LsNotationRuleCondition condition, LsClassifierContext context)
    {
        var topFlag = context.Previously.Major == LineClassification.UnclassifiedMajor;
        var applies = false;
        switch (condition.AtomicCondition)
        {
            case FirstLineCondition:
                if (topFlag) applies = true;
                break;
            case FirstLineSfCondition:
                if (context.SingleFile && topFlag) applies = true;
                break;
            case FollowingTitleCondition:
                if (context.Previously.FollowsTitle != 0) applies = true;
                break;
            case IndentedCondition:
                if ((context.WhitespaceNature == LineClassification.WhiteLineshade) &&
                    (context.Previously.WhitespaceNature == LineClassification.BlackLineshade))
                    applies = false;
                else if ((context.WhitespaceNature != LineClassification.BlackLineshade) &&
                    (context.Previously.WhitespaceNature != LineClassification.BlackLineshade))
                    applies = true;
                break;
            case DefinitionCondition:
                if (LineClassification.DefinitionLinesCanFollow(context.Previously.Major, context.Previously.Minor))
                    applies = true;
                break;
            case ExtractCondition:
                if (LineClassification.ExtractLinesCanFollow(context.Previously.Major, context.Previously.Minor))
                    applies = true;
                break;
            case TextExtractCondition:
                if (LineClassification.ExtractLinesCanFollow(context.Previously.Major, context.Previously.Minor) &&
                    (LineClassification.CodeLinesCanFollow(context.Previously.Major, context.Previously.Minor) == false))
                    applies = true;
                break;
            case HolonCondition:
                if (LineClassification.CodeLinesCanFollow(context.Previously.Major, context.Previously.Minor))
                    applies = true;
                break;
            default:
                // Upstream's "paragraph tags supported" falls through to here, so always applies.
                applies = true;
                break;
        }
        if (condition.Negated) applies = !applies;
        return applies;
    }

    public static LsNotationRulePattern NewPattern() => new() { StripIndents = 0, NoTokens = 0, ParsedFrom = null };

    public static LsSrToken FixedToken(TextStream text, int from, int to)
    {
        var tok = new LsSrToken { FixedContent = Str.New(), Wildcard = -1 };
        for (var j = from; j <= to; j++) Streams.PutC(Str.GetAt(text, j), tok.FixedContent);
        return tok;
    }

    public static LsSrToken WildcardToken(int n)
    {
        if ((n < MaterialWildcard) || (n >= NoDefinedWildcards)) throw new InternalErrorException("wildcard out of range");
        return new LsSrToken { FixedContent = null, Wildcard = n };
    }

    private static readonly (string Marker, int Conv, bool Second)[] Markers =
    [
        ("<OPENHOLON>", Conventions.HolonNameSyntax, false),
        ("<CLOSEHOLON>", Conventions.HolonNameSyntax, true),
        ("<OPENFILEHOLON>", Conventions.FileHolonNameSyntax, false),
        ("<CLOSEFILEHOLON>", Conventions.FileHolonNameSyntax, true),
        ("<OPENTAG>", Conventions.TagsSyntax, false),
        ("<CLOSETAG>", Conventions.TagsSyntax, true),
    ];

    private static readonly (string Name, int Wildcard)[] WildcardNames =
    [
        ("MATERIAL", MaterialWildcard),
        ("SECOND", SecondWildcard),
        ("THIRD", ThirdWildcard),
        ("FOURTH", FourthWildcard),
        ("OPTIONS", OptionsWildcard),
        ("RESIDUE", ResidueWildcard),
    ];

    public static LsNotationRulePattern ParsePattern(TextStream? pt, List<LsConventions> conventions, ref TextStream? error)
    {
        var pattern = NewPattern();
        pattern.ParsedFrom = Str.Duplicate(pt);
        var text = Str.New();
        for (var i = 0; i < Str.Len(pt); i++)
        {
            if (Str.IncludesAt(pt, i, Str.Literal("<INDENT>")))
            {
                if (Str.Len(text) > 0)
                {
                    error = Str.Literal("<INDENT> can be used only at the start of a pattern");
                    return pattern;
                }
                pattern.StripIndents++;
                i += "<INDENT>".Length - 1;
                continue;
            }
            var replaced = false;
            foreach (var (marker, conv, second) in Markers)
            {
                if (Str.IncludesAt(pt, i, Str.Literal(marker)))
                {
                    Str.Concatenate(text, second ? Conventions.GetTextual2From(conventions, conv)
                        : Conventions.GetTextualFrom(conventions, conv));
                    i += marker.Length - 1;
                    replaced = true;
                    break;
                }
            }
            if (replaced) continue;
            Streams.PutC(Str.GetAt(pt, i), text);
        }
        var from = 0;
        for (var i = 0; i < Str.Len(text); i++)
        {
            if (pattern.NoTokens + 2 > MaxTokens) break;
            var found = false;
            foreach (var (name, wildcard) in WildcardNames)
            {
                if (Str.IncludesAt(text, i, Str.Literal(name)))
                {
                    if (from < i) pattern.Tokens[pattern.NoTokens++] = FixedToken(text, from, i - 1);
                    pattern.Tokens[pattern.NoTokens++] = WildcardToken(wildcard);
                    from = i + name.Length;
                    i = from - 1;
                    found = true;
                    break;
                }
            }
            if (found) continue;
            if (Str.IncludesAt(text, i, Str.Literal("(WHITESPACE)")))
            {
                if ((pattern.NoTokens == 0) || (pattern.Tokens[pattern.NoTokens - 1].Wildcard < 0) || (i != from))
                {
                    error = Str.Literal("(WHITESPACE) can be used only immediately after a wildcard");
                    return pattern;
                }
                pattern.Tokens[pattern.NoTokens - 1].Whitespace = true;
                from = i + "(WHITESPACE)".Length;
                i = from - 1;
                continue;
            }
            if (Str.IncludesAt(text, i, Str.Literal("(NONWHITESPACE)")))
            {
                if ((pattern.NoTokens == 0) || (pattern.Tokens[pattern.NoTokens - 1].Wildcard < 0) || (i != from))
                {
                    error = Str.Literal("(NONWHITESPACE) can be used only immediately after a wildcard");
                    return pattern;
                }
                pattern.Tokens[pattern.NoTokens - 1].Nonwhitespace = true;
                from = i + "(NONWHITESPACE)".Length;
                i = from - 1;
                continue;
            }
            if (Str.IncludesAt(text, i, Str.Literal("(DIGITS)")))
            {
                if ((pattern.NoTokens == 0) || (pattern.Tokens[pattern.NoTokens - 1].Wildcard < 0) || (i != from))
                {
                    error = Str.Literal("(DIGITS) can be used only immediately after a wildcard");
                    return pattern;
                }
                pattern.Tokens[pattern.NoTokens - 1].Digital = true;
                from = i + "(DIGITS)".Length;
                i = from - 1;
                continue;
            }
        }
        if ((from < Str.Len(text)) && (pattern.NoTokens < MaxTokens))
            pattern.Tokens[pattern.NoTokens++] = FixedToken(text, from, Str.Len(text) - 1);
        var usages = new int[NoDefinedWildcards];
        for (var i = 0; i < pattern.NoTokens; i++)
            if (pattern.Tokens[i].Wildcard >= 0)
            {
                usages[pattern.Tokens[i].Wildcard]++;
                if ((i < pattern.NoTokens - 1) && (pattern.Tokens[i + 1].Wildcard >= 0))
                {
                    pattern.NoTokens = 1;
                    error = Str.Literal("two consecutive wildcards in pattern");
                    return pattern;
                }
            }
        for (var i = 0; i < NoDefinedWildcards; i++)
            if (usages[i] > 1)
            {
                pattern.NoTokens = 1;
                error = Str.Literal("wildcards can be used only once each in a pattern");
                return pattern;
            }
        return pattern;
    }

    public static bool MatchPattern(LsNotationRulePattern pattern, TextStream? fullText, TextStream?[] wildcards)
    {
        var text = Str.New();
        {
            int wsc = 0;
            var on = pattern.StripIndents == 0;
            for (var i = 0; i < Str.Len(fullText); i++)
            {
                var c = Str.GetAt(fullText, i);
                if (on)
                {
                    Streams.PutC(c, text);
                }
                else
                {
                    if (c == ' ') wsc++;
                    else if (c == '\t') wsc = (wsc / 4 + 1) * 4;
                    if (wsc == 4 * pattern.StripIndents) on = true;
                }
            }
            if (on == false) return false;
        }

        for (var i = 0; i < NoDefinedWildcards; i++)
            if (wildcards[i] is not null) Str.Clear(wildcards[i]);
        int matchFrom = 0, matchTo = pattern.NoTokens - 1;
        int pFrom = 0, pTo = Str.Len(text) - 1;
        while (matchFrom <= matchTo)
        {
            if (pattern.Tokens[matchFrom].Wildcard < 0)
            {
                var prefix = pattern.Tokens[matchFrom].FixedContent;
                if (Str.IncludesAt(text, pFrom, prefix) == false) break;
                pFrom += Str.Len(prefix);
                matchFrom++;
                continue;
            }
            if (pattern.Tokens[matchTo].Wildcard < 0)
            {
                var suffix = pattern.Tokens[matchTo].FixedContent;
                if (Str.IncludesAt(text, pTo - Str.Len(suffix) + 1, suffix) == false) break;
                pTo -= Str.Len(suffix);
                matchTo--;
                continue;
            }
            if (matchFrom == matchTo)
            {
                var wt = wildcards[pattern.Tokens[matchFrom].Wildcard];
                Str.Substr(wt, Str.At(text, pFrom), Str.At(text, pTo + 1));
                if (pattern.Tokens[matchFrom].Nonwhitespace &&
                    (Str.IncludesCharacter(wt, ' ') || Str.IncludesCharacter(wt, '\t')))
                    break;
                if (pattern.Tokens[matchFrom].Whitespace && (Str.IsWhitespace(wt) == false))
                    break;
                if (pattern.Tokens[matchFrom].Digital)
                {
                    var notDigital = false;
                    for (var i = 0; i < Str.Len(wt); i++)
                        if (Characters.IsDigit(Str.GetAt(wt, i)) == false)
                            notDigital = true;
                    if (notDigital) break;
                }
                pFrom = pTo + 1;
                matchFrom++;
                continue;
            }
            if (pattern.Tokens[matchFrom + 1].Wildcard >= 0) throw new InternalErrorException("consecutive wildcard tokens");
            var next = pattern.Tokens[matchFrom + 1].FixedContent;
            int lookahead = pFrom + 1, lTo = pTo - Str.Len(next);
            for (; lookahead <= lTo; lookahead++)
            {
                if (Str.IncludesAt(text, lookahead, next))
                {
                    var wt = wildcards[pattern.Tokens[matchFrom].Wildcard];
                    Str.Substr(wt, Str.At(text, pFrom), Str.At(text, lookahead));
                    pFrom = lookahead + Str.Len(next);
                    matchFrom += 2;
                    break;
                }
                else if (pattern.Tokens[matchFrom].Nonwhitespace && Characters.IsWhitespace(Str.GetAt(text, lookahead)))
                {
                    lookahead = lTo + 1;
                }
            }
            if (lookahead > lTo) break;
        }
        return (matchFrom > matchTo) && (pFrom > pTo);
    }

    public static LsNotationRuleOutcome NewOutcome() =>
        new() { OutcomeId = NoOutcome, OptionsApplied = 0, NewParagraph = false, Error = null };

    public static LsNotationRuleOutcome ParseOutcome(FoundationModule f, TextStream? ot, ref TextStream? error)
    {
        var outcome = NewOutcome();
        var mr = new MatchResults();
        if (Regexp.Match(mr, ot, "error \"(%c+)\""))
        {
            outcome.Error = Str.Duplicate(mr.Exp[0]);
            outcome.OutcomeId = CommentaryOutcome;
        }
        else
        {
            if (Regexp.Match(mr, ot, "(%c+) in new paragraph"))
            {
                ot = Str.Duplicate(mr.Exp[0]);
                outcome.NewParagraph = true;
            }
            while (Regexp.Match(mr, ot, "(%c+) with (%C+)"))
            {
                ot = Str.Duplicate(mr.Exp[0]);
                var opt = OutcomeByName(mr.Exp[1]);
                if (opt == NoOutcome)
                {
                    error = Str.New();
                    f.WriteTo(error, "unknown option '%S'", mr.Exp[1]);
                }
                else
                {
                    var b = OptionBit(opt);
                    if (b == -1)
                    {
                        error = Str.New();
                        f.WriteTo(error, "an outcome, not an option: '%S'", mr.Exp[1]);
                    }
                    else
                    {
                        outcome.OptionsApplied |= b;
                    }
                }
            }
            outcome.OutcomeId = OutcomeByName(ot);
            if (outcome.OutcomeId == NoOutcome)
            {
                error = Str.New();
                f.WriteTo(error, "unknown outcome '%S'", ot);
                outcome.OutcomeId = CommentaryOutcome;
            }
        }
        return outcome;
    }

    private static readonly (string Name, int Outcome)[] OutcomeNames =
    [
        ("audio", AudioOutcome),
        ("beginparagraph", BeginParagraphOutcome),
        ("carouselend", CarouselEndOutcome),
        ("carouselslide", CarouselSlideOutcome),
        ("code", CodeOutcome),
        ("commentary", CommentaryOutcome),
        ("definition", DefinitionOutcome),
        ("definitioncontinued", DefinitionContinuedOutcome),
        ("download", DownloadOutcome),
        ("embeddedvideo", EmbeddedVideoOutcome),
        ("endextract", EndExtractOutcome),
        ("enumeration", EnumerationOutcome),
        ("extract", ExtractOutcome),
        ("figure", FigureOutcome),
        ("fileholon", FileHolonOutcome),
        ("formatidentifier", FormatIdentifierOutcome),
        ("html", HtmlOutcome),
        ("includefile", IncludeFileOutcome),
        ("makedefinitionshere", MakeDefinitionsHereOutcome),
        ("makeclasseshere", MakeClassesHereOutcome),
        ("namedholon", NamedHolonOutcome),
        ("namelessholon", NamelessHolonOutcome),
        ("paragraphtag", ParagraphTagOutcome),
        ("paragraphtitling", ParagraphTitlingOutcome),
        ("partition", PartitionOutcome),
        ("purpose", PurposeOutcome),
        ("quotation", QuotationOutcome),
        ("textascodeextract", TextAsCodeExtractOutcome),
        ("textextract", TextExtractOutcome),
        ("textextractto", TextExtractToOutcome),
        ("title", TitleOutcome),
        ("video", VideoOutcome),
        ("hyperlinkedoption", HyperlinkedOutcome),
        ("undisplayedoption", UndisplayedOutcome),
        ("webwideholonoption", WebwideHolonOutcome),
        ("tangledtoholonoption", TangledToHolonOutcome),
        ("veryearlyholonoption", VeryEarlyHolonOutcome),
        ("earlyholonoption", EarlyHolonOutcome),
        ("lateholonoption", LateHolonOutcome),
        ("verylateholonoption", VeryLateHolonOutcome),
        ("continuationoption", ContinuationOutcome),
        ("superheadingoption", SuperheadingOutcome),
        ("subheading1option", Level1Outcome),
        ("subheading2option", Level2Outcome),
        ("subheading3option", Level3Outcome),
        ("subheading4option", Level4Outcome),
        ("subheading5option", Level5Outcome),
        ("silentoption", SilentOutcome),
        ("withpurposeoption", WithPurposeOutcome),
        ("captionaboveoption", CaptionAboveOutcome),
        ("captionbelowoption", CaptionBelowOutcome),
        ("inclusive", InclusiveOutcome),
        ("defaultoption", DefaultOutcome),
    ];

    public static int OutcomeByName(TextStream? outcome)
    {
        foreach (var (name, id) in OutcomeNames)
            if (Str.Eq(outcome, Str.Literal(name))) return id;
        return NoOutcome;
    }

    public static int OptionBit(int o) => o switch
    {
        HyperlinkedOutcome => HyperlinkedBit,
        UndisplayedOutcome => UndisplayedBit,
        WebwideHolonOutcome => WebwideHolonBit,
        TangledToHolonOutcome => TangledToHolonBit,
        VeryEarlyHolonOutcome => VeryEarlyHolonBit,
        EarlyHolonOutcome => EarlyHolonBit,
        LateHolonOutcome => LateHolonBit,
        VeryLateHolonOutcome => VeryLateHolonBit,
        ContinuationOutcome => ContinuationBit,
        SuperheadingOutcome => SuperheadingBit,
        Level1Outcome => Level1Bit,
        Level2Outcome => Level2Bit,
        Level3Outcome => Level3Bit,
        Level4Outcome => Level4Bit,
        Level5Outcome => Level5Bit,
        SilentOutcome => SilentBit,
        WithPurposeOutcome => WithPurposeBit,
        CaptionAboveOutcome => CaptionAboveBit,
        CaptionBelowOutcome => CaptionBelowBit,
        InclusiveOutcome => InclusiveBit,
        DefaultOutcome => DefaultBit,
        _ => -1,
    };
}
