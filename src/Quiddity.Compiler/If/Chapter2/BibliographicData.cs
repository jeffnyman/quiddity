// Ported from Inform 7, if module: Chapter 2/Bibliographic Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int StoryTitleBibv = 0; // STORY_TITLE_BIBV
    public const int StoryAuthorBibv = 1; // STORY_AUTHOR_BIBV
    public const int StoryHeadlineBibv = 2; // STORY_HEADLINE_BIBV
    public const int StoryGenreBibv = 3; // STORY_GENRE_BIBV
    public const int StoryDescriptionBibv = 4; // STORY_DESCRIPTION_BIBV
    public const int StoryCreationYearBibv = 5; // STORY_CREATION_YEAR_BIBV
    public const int ReleaseNumberBibv = 6; // RELEASE_NUMBER_BIBV
    public const int SerialCodeBibv = 7; // SERIAL_CODE_BIBV
    public const int ProjectIfidBibv = 8; // PROJECT_IFID_BIBV
    public const int StoryLicenceBibv = 9; // STORY_LICENCE_BIBV
    public const int StoryCopyrightBibv = 10; // STORY_COPYRIGHT_BIBV
    public const int StoryOriginUrlBibv = 11; // STORY_ORIGIN_URL_BIBV
    public const int StoryRightsHistoryBibv = 12; // STORY_RIGHTS_HISTORY_BIBV
    public const int InformVersionNumberBibv = 13; // INFORM_VERSION_NUMBER_BIBV
    public const int InformBuildCodeBibv = 14; // INFORM_BUILD_CODE_BIBV
    public const int MaxUuidLength = 128; // MAX_UUID_LENGTH
    public const int XmlBibtextMode = 1; // XML_BIBTEXT_MODE
    public const int TruncateBibtextMode = 2; // TRUNCATE_BIBTEXT_MODE
    public const int I6BibtextMode = 3; // I6_BIBTEXT_MODE
    public const int HtmlBibtextMode = 4; // HTML_BIBTEXT_MODE

    public NonlocalVariable? StoryTitleVar; // story_title_VAR
    public NonlocalVariable? StoryAuthorVar; // story_author_VAR
    public NonlocalVariable? StoryHeadlineVar; // story_headline_VAR
    public NonlocalVariable? StoryGenreVar; // story_genre_VAR
    public NonlocalVariable? StoryDescriptionVar; // story_description_VAR
    public NonlocalVariable? StoryCreationYearVar; // story_creation_year_VAR
    public NonlocalVariable? StoryReleaseNumberVar; // story_release_number_VAR
    public NonlocalVariable? StorySerialNumberVar; // story_serial_number_VAR
    public NonlocalVariable? StoryIfidVar; // story_IFID_VAR
    public NonlocalVariable? StoryLicenceVar; // story_licence_VAR
    public NonlocalVariable? StoryCopyrightVar; // story_copyright_VAR
    public NonlocalVariable? StoryOriginUrlVar; // story_origin_URL_VAR
    public NonlocalVariable? StoryRightsHistoryVar; // story_rights_history_VAR
    public NonlocalVariable? InformVersionNumberVar; // inform_version_number_VAR
    public NonlocalVariable? InformBuildCodeVar; // inform_build_code_VAR
    public int EpisodeNumber = -1; // episode_number
    public WideText SeriesName; // series_name
    public TextStream? UuidText; // uuid_text
}

public sealed partial class IFNonterminals
{
    /// <summary>Upstream's Preform variable <c>series</c>.</summary>
    public int Series;

    private int EpisodeSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int EpisodeSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; Series = r[2]; break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), BibliographicData.P("PM_BadEpisode", 121),
                    "this is not the right way to specify how the story " +
                    "fits into a larger narrative",
                    "and should take the form 'The story is episode 2 of " +
                    "\"Belt of Orion\", where the episode number has to be a " +
                    "whole number 0, 1, 2, ... and the series name has to be " +
                    "plain text without [substitutions].");
                x = -1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NotableBibliographicVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public sealed partial class IFModule
{
    /// <summary>Upstream's function-static <c>uuid_read</c> in <c>BibliographicData::read_uuid</c>.</summary>
    public int UuidRead;
}

public static partial class BibliographicData
{
    internal static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 2/Bibliographic Data.w", line);

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug, (Func<CompilerModule, int>)MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.NewVariableNotifyPlug,
            (Func<CompilerModule, NonlocalVariable?, int>)BibliographicNewVariableNotify);
    }

    /// <summary>Draws an inference about a variable's initial value with no current sentence, as upstream does.</summary>
    private static void DrawInitialValue(CompilerModule cm, NonlocalVariable? q, ParseNode? val, int source)
    {
        var save = cm.Syntax.CurrentSentence;
        cm.Syntax.CurrentSentence = null;
        PropertyInferences.DrawFromMetadata(cm,
            NonlocalVariables.ToSubject(cm, q), cm.Knowledge.PVariableInitialValue, val, source);
        cm.Syntax.CurrentSentence = save;
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        var m = cm.If;
        if (stage == CoreModule.AssertionsPass2Cseq)
        {
            if (m.StoryIfidVar is not null)
            {
                var val = Val(cm, ReadUuid(cm));
                if (val is not null)
                    DrawInitialValue(cm, m.StoryIfidVar, val, KnowledgeModule.InferenceDrawnFromIfid);
            }
        }
        if (stage == CoreModule.Inter1Cseq)
            Sequence.Bench(cm, sequenceTimer, "RTBibliographicData__compile_constants", RTBibliographicData.CompileConstants);
        if (stage == CoreModule.BibliographicCseq)
            Sequence.Bench(cm, sequenceTimer, "ReleaseInstructions__write_ifiction_and_blurb", IfReleaseInstructions.WriteIfictionAndBlurb);
        return 0;
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, EpisodeSMF, "episode", 2);
        BootVerbs.Declare(cm, IfReleaseInstructions.ReleaseAlongWithSMF, "release-along-with", 4);
        return 0;
    }

    public static int EpisodeNumber(CompilerModule cm) => cm.If.EpisodeNumber;

    public static WideText SeriesName(CompilerModule cm) => cm.If.SeriesName;

    public static int EpisodeSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var m = cm.If;
        var SW = (NPs is not null) ? NPs[0] : Wordings.EmptyWording;
        var OW = (NPs is not null) ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if ((cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.EpisodeSentenceSubject, SW) != 0) &&
                    (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.EpisodeSentenceObject, OW) != 0))
                {
                    if (cm.Words.Nonterminals.MostRecentResult >= 0)
                    {
                        m.EpisodeNumber = cm.Words.Nonterminals.MostRecentResult;
                        cm.Words.Word.Dequote(m.Nonterminals.Series);
                        m.SeriesName = cm.Words.Lexer.WordText(m.Nonterminals.Series);
                    }
                    return 1;
                }
                break;
        }
        return 0;
    }

    public static int BibliographicNewVariableNotify(CompilerModule cm, NonlocalVariable? q)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableBibliographicVariables, q!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case IFModule.StoryTitleBibv: m.StoryTitleVar = q; break;
                case IFModule.StoryAuthorBibv: m.StoryAuthorVar = q; break;
                case IFModule.StoryHeadlineBibv: m.StoryHeadlineVar = q; break;
                case IFModule.StoryGenreBibv: m.StoryGenreVar = q; break;
                case IFModule.StoryDescriptionBibv: m.StoryDescriptionVar = q; break;
                case IFModule.StoryCreationYearBibv: m.StoryCreationYearVar = q; break;
                case IFModule.ReleaseNumberBibv:
                    m.StoryReleaseNumberVar = q;
                    {
                        var V = Projects.GetVersion(Task.Project(cm));
                        if (!VersionNumbers.IsNull(V))
                        {
                            if (cm.Knowledge.PVariableInitialValue is null) InternalErrorException.Raise("too soon", "inform7/if-module/Chapter 2/Bibliographic Data.w", 224);
                            var M = V.VersionNumbers[0];
                            DrawInitialValue(cm, q, Rvalues.FromInt(cm, M, Wordings.EmptyWording),
                                KnowledgeModule.InferenceDrawnFromMetadata);
                        }
                    }
                    break;
                case IFModule.SerialCodeBibv:
                    m.StorySerialNumberVar = q;
                    {
                        var SN = Str.New();
                        RTBibliographicData.WriteSerialCode(cm, SN);
                        var val = Val(cm, SN);
                        if (val is not null)
                            DrawInitialValue(cm, q, val, KnowledgeModule.InferenceDrawnFromDate);
                    }
                    break;
                case IFModule.ProjectIfidBibv: m.StoryIfidVar = q; break;
                case IFModule.StoryLicenceBibv: m.StoryLicenceVar = q; break;
                case IFModule.StoryCopyrightBibv: m.StoryCopyrightVar = q; break;
                case IFModule.StoryOriginUrlBibv: m.StoryOriginUrlVar = q; break;
                case IFModule.StoryRightsHistoryBibv: m.StoryRightsHistoryVar = q; break;
                case IFModule.InformVersionNumberBibv:
                    m.InformVersionNumberVar = q;
                    {
                        var SN = Str.New();
                        cm.Foundation.WriteTo(SN, "10.2.0");
                        var val = Val(cm, SN);
                        if (val is not null)
                            DrawInitialValue(cm, q, val, KnowledgeModule.InferenceDrawnFromCompiler);
                    }
                    break;
                case IFModule.InformBuildCodeBibv:
                    m.InformBuildCodeVar = q;
                    {
                        var SN = Str.New();
                        cm.Foundation.WriteTo(SN, "6Y13");
                        var val = Val(cm, SN);
                        if (val is not null)
                            DrawInitialValue(cm, q, val, KnowledgeModule.InferenceDrawnFromCompiler);
                    }
                    break;
            }
            NonlocalVariables.MakeConstant(cm, q, 1);
        }
        return 0;
    }

    public static ParseNode? Val(CompilerModule cm, TextStream? text)
    {
        ParseNode? val = null;
        var QUOTED = Str.New();
        cm.Foundation.WriteTo(QUOTED, "\"%S\" ", text);
        var W = cm.Words.Feeds.FeedText(QUOTED);
        if (Wordings.Nonempty(W))
        {
            cm.Words.Word.Dequote(Wordings.FirstWn(W));
            val = Rvalues.FromWording(cm, W);
        }
        return val;
    }

    public static void BibliographicDataFn(CompilerModule cm, ParseNode? PN)
    {
        var m = cm.If;
        var edn = Task.Edition(cm)!;
        var T = Str.New();
        var A = Str.New();
        cm.Foundation.WriteTo(T, "\"%S\" ", edn.Work.Title);
        cm.Foundation.WriteTo(A, "\"%S\" ", edn.Work.AuthorName);
        var TW = cm.Words.Feeds.FeedText(T);
        var AW = cm.Words.Feeds.FeedText(A);

        if ((m.StoryTitleVar is not null) && (m.StoryAuthorVar is not null))
        {
            ParseNode? theTitle;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, TW) != 0)
                theTitle = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            else theTitle = Specifications.NewUNKNOWN(cm, TW);
            AssertionsPropertyKnowledge.InitialiseGlobalVariable(cm, m.StoryTitleVar, theTitle);
            TextLiterals.SuppressQuoteExpansion(cm, Node.GetText(theTitle));

            if (Str.Len(edn.Work.AuthorName) > 0)
            {
                ParseNode? theAuthor;
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, AW) != 0)
                    theAuthor = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                else theAuthor = Specifications.NewUNKNOWN(cm, AW);
                AssertionsPropertyKnowledge.InitialiseGlobalVariable(cm, m.StoryAuthorVar, theAuthor);
            }
        }
    }

    public static int StoryAuthorIs(CompilerModule cm, TextStream? p)
    {
        var m = cm.If;
        if ((m.StoryAuthorVar is not null) &&
            (VariableSubjects.HasInitialValueSet(cm, m.StoryAuthorVar) != 0))
        {
            var spec = VariableSubjects.GetInitialValue(cm, m.StoryAuthorVar);
            AssertionsNodeAnnotations.KindOfValue.Set(spec!, cm.Kinds.KText);
            var result = 0;
            var TEMP = Str.New();
            var W = Node.GetText(spec);
            var w1 = Wordings.FirstWn(W);
            CompileBibliographicText(cm, TEMP, cm.Words.Lexer.WordText(w1), IFModule.HtmlBibtextMode);
            if (Str.Eq(TEMP, p)) result = 1;
            return result;
        }
        return 0;
    }

    /// <summary>Upstream's paragraph "Initialise the variable with this text".</summary>
    private static void InitialiseWithText(CompilerModule cm, NonlocalVariable? var, TextStream? val)
    {
        if (var is null) return;
        var valT = Str.New();
        Put(valT, '"');
        for (var i = 0; i < Str.Len(val); i++)
            if (Str.GetAt(val, i) == '"')
                Put(valT, '\'');
            else
                Put(valT, Str.GetAt(val, i));
        Put(valT, '"');
        var TW = cm.Words.Feeds.FeedText(valT);
        var constantText = Rvalues.FromUnescapedWording(cm, TW);
        AssertionsPropertyKnowledge.InitialiseGlobalVariable(cm, var, constantText);
    }

    public static void FillLicenceVariables(CompilerModule cm)
    {
        var m = cm.If;
        var proj = Task.Project(cm)!;
        var L = proj.AsCopy.Licence;

        TextStream? val;
        if (L.StandardLicence is not null) val = L.StandardLicence.SpdxId;
        else val = Str.Literal("Unspecified");
        InitialiseWithText(cm, m.StoryLicenceVar, val);

        val = Str.New();
        cm.Foundation.WriteTo(val, "%S %d", L.RightsOwner, L.CopyrightYear);
        if (L.RevisionYear > L.CopyrightYear) cm.Foundation.WriteTo(val, "-%d", L.RevisionYear);
        InitialiseWithText(cm, m.StoryCopyrightVar, val);

        InitialiseWithText(cm, m.StoryOriginUrlVar, L.OriginURL);

        InitialiseWithText(cm, m.StoryRightsHistoryVar, L.RightsHistory);
    }

    public static TextStream? ReadUuid(CompilerModule cm)
    {
        var m = cm.If;
        if (m.UuidRead != 0) return m.UuidText;
        m.UuidRead = 1;
        m.UuidText = Str.New();
        var F = Task.UuidFile(cm);
        var xf = (F is null) ? null : BinaryFiles.TryToOpenForReading(cm.Foundation, F);
        if (xf is not null)
        {
            int c;
            while (((c = xf.Getc()) >= 0)
                && (m.UuidRead++ < IFModule.MaxUuidLength - 1))
                if (!Characters.IsUnicodeWhitespace((uint)c))
                    Put(m.UuidText, Characters.ToUpper((uint)c));
            BinaryFiles.Close(xf);
        }
        var UUU = cm.Core.GlobalCompilationSettings.ProjectUUID;
        var pm = cm.Problems;
        if (Str.Len(UUU) > 0)
        {
            if ((Str.Len(m.UuidText) > 0) &&
                Str.Ne(m.UuidText, Str.Literal("00000000-0000-0000-0000-000000000000")) &&
                Str.NeInsensitive(m.UuidText, UUU))
            {
                Quiddity.Problems.Problems.QuoteStream(pm, 1, m.UuidText);
                Quiddity.Problems.Problems.QuoteStream(pm, 2, UUU);
                StandardProblems.HandmadeWarning(pm, Task.SyntaxTree(cm), P("Untestable", 442));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The 'uuid.txt' file for the project gives the IFID of this story " +
                    "as '%1', which disagrees with the explicit setting in the text, " +
                    "'%2'. I'm assuming you have a good reason for doing this! The " +
                    "source text version, '%2', will be used.");
                Quiddity.Problems.Problems.IssueWarningEnd(pm);
            }
            Str.Clear(m.UuidText);
            Str.Copy(m.UuidText, UUU);
        }
        var bogusCharacters = false;
        for (var i = 0; i < Str.Len(m.UuidText); i++)
        {
            var c = Str.GetAt(m.UuidText, i);
            if (!((c == '-') || Characters.IsAlpha(c) || Characters.IsDigit(c)))
                bogusCharacters = true;
            Str.PutAt(m.UuidText, i, Characters.ToUpper(c));
        }
        if (Str.Len(m.UuidText) == 0) Str.Copy(m.UuidText, Str.Literal("00000000-0000-0000-0000-000000000000"));
        if ((Str.Len(m.UuidText) < 8) || (Str.Len(m.UuidText) > 63))
        {
            Quiddity.Problems.Problems.QuoteStream(pm, 1, m.UuidText);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("Untestable", 463));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The IFID must be between 8 and 63 characters long: " +
                "Inform normally generates 36-character IFIDs. You gave '%1', which is " +
                "outside that range of sizes.");
            Quiddity.Problems.Problems.IssueWarningEnd(pm);
            Str.Clear(m.UuidText);
            Str.Copy(m.UuidText, Str.Literal("00000000-0000-0000-0000-000000000000"));
        }
        else if (bogusCharacters)
        {
            Quiddity.Problems.Problems.QuoteStream(pm, 1, m.UuidText);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("Untestable", 473));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The IFID you gave, '%1', contains characters which are not hyphens, " +
                "English letters A-Z, or digits 0-9: this is not allowed.");
            Quiddity.Problems.Problems.IssueWarningEnd(pm);
            Str.Clear(m.UuidText);
            Str.Copy(m.UuidText, Str.Literal("00000000-0000-0000-0000-000000000000"));
        }
        return m.UuidText;
    }

    private static void Put(TextStream? s, uint c) => Streams.PutC(c, s);

    private static uint At(WideText p, int i) => (i >= 0 && i < p.AsSpan().Length) ? p[i] : 0;

    public static void CompileBibliographicText(CompilerModule cm, TextStream? OUT, WideText p, int mode)
    {
        if (p.IsNull) return;
        var f = cm.Foundation;
        if (mode == IFModule.XmlBibtextMode)
        {
            int i = 0, i2 = Wide.Len(p.AsSpan()) - 1, wsc;
            bool snl;
            if ((At(p, 0) == '"') && (At(p, i2) == '"')) { i++; i2--; }
            while (Characters.IsBabelWhitespace(At(p, i))) i++;
            while ((i2 >= 0) && Characters.IsBabelWhitespace(At(p, i2))) i2--;
            for (snl = false, wsc = 0; i <= i2; i++)
            {
                var ch = At(p, i);
                var fallThrough = false;
                switch (ch)
                {
                    case ' ':
                    case '\x0a':
                    case '\x0d':
                    case '\t':
                        {
                            snl = false;
                            wsc++;
                            var k = i;
                            while ((At(p, k) == ' ') || (At(p, k) == '\x0a') ||
                                (At(p, k) == '\x0d') || (At(p, k) == '\t')) k++;
                            if ((wsc == 1) && (At(p, k) != Characters.NewlineInString)) f.WriteTo(OUT, " ");
                            break;
                        }
                    case Characters.NewlineInString:
                        if (snl) break;
                        f.WriteTo(OUT, "<br/>");
                        snl = true; wsc = 1; break;
                    case '[':
                        {
                            if ((At(p, i + 1) == '\'') && (At(p, i + 2) == ']'))
                            {
                                i += 2;
                                f.WriteTo(OUT, "'"); break;
                            }
                            var n = TranscodeText.ExpandUnisub(cm, OUT, p, i);
                            if (n >= 0) { i = n; break; }
                            fallThrough = true;
                            break;
                        }
                    default:
                        fallThrough = true;
                        break;
                }
                if (fallThrough)
                {
                    snl = false;
                    wsc = 0;
                    switch (At(p, i))
                    {
                        case '&': f.WriteTo(OUT, "&amp;"); break;
                        case '<': f.WriteTo(OUT, "&lt;"); break;
                        case '>': f.WriteTo(OUT, "&gt;"); break;
                        default: Put(OUT, At(p, i)); break;
                    }
                }
            }
            return;
        }
        if (mode == IFModule.TruncateBibtextMode)
        {
            int i, pos = Streams.GetPosition(OUT), whitespaceCount = 0, blackCharsWritten = 0;
            var N = IFModule.BibliographicTextTruncation;
            if (At(p, 0) == '"') p += 1;
            for (i = 0; At(p, i) != 0; i++)
            {
                if (Streams.GetPosition(OUT) - pos >= N) break;
                if ((At(p, i) == '"') && (At(p, i + 1) == 0)) break;
                switch (At(p, i))
                {
                    case ' ':
                    case '\x0a':
                    case '\x0d':
                    case '\t':
                    case Characters.NewlineInString:
                        whitespaceCount++;
                        if (whitespaceCount == 1) Put(OUT, ' ');
                        break;
                    case '?':
                    case '*':
                        if ((At(p, i + 1) != 0) && (At(p, i + 1) != '"')) Put(OUT, '-');
                        break;
                    default:
                        {
                            var charcode = At(p, i);
                            charcode = Characters.MakeFilenameSafe(charcode);
                            whitespaceCount = 0;
                            if (charcode < 128)
                            {
                                Put(OUT, charcode); blackCharsWritten++;
                            }
                            break;
                        }
                }
            }
            if (blackCharsWritten == 0) f.WriteTo(OUT, "story");
            return;
        }
        if ((RTBibliographicData.InBibliographicMode(cm) != 0) || (mode == IFModule.I6BibtextMode))
        {
            int i, whitespaceCount = 0;
            if (At(p, 0) == '"') p += 1;
            for (i = 0; At(p, i) != 0; i++)
            {
                if ((At(p, i) == '"') && (At(p, i + 1) == 0)) break;
                switch (At(p, i))
                {
                    case ' ':
                    case '\x0a':
                    case '\x0d':
                    case '\t':
                    case Characters.NewlineInString:
                        whitespaceCount++;
                        if (whitespaceCount == 1) Put(OUT, ' ');
                        break;
                    case '[':
                        if ((At(p, i + 1) == '\'') && (At(p, i + 2) == ']'))
                        {
                            i += 2;
                            Put(OUT, '\''); break;
                        }
                        whitespaceCount = 0;
                        Put(OUT, At(p, i));
                        break;
                    default:
                        whitespaceCount = 0;
                        Put(OUT, At(p, i));
                        break;
                }
            }
            return;
        }

        {
            int i, whitespaceCount = 0;
            if (At(p, 0) == '"') p += 1;
            for (i = 0; At(p, i) != 0; i++)
            {
                if ((At(p, i) == '"') && (At(p, i + 1) == 0)) break;
                var fallThrough = false;
                switch (At(p, i))
                {
                    case ' ':
                    case '\x0a':
                    case '\x0d':
                    case '\t':
                        whitespaceCount++;
                        if (whitespaceCount == 1) Put(OUT, ' ');
                        break;
                    case Characters.NewlineInString:
                        while (At(p, i + 1) == Characters.NewlineInString) i++;
                        Put(OUT, '<');
                        Put(OUT, 'p');
                        Put(OUT, '>');
                        whitespaceCount = 1;
                        break;
                    case '[':
                        {
                            if ((At(p, i + 1) == '\'') && (At(p, i + 2) == ']'))
                            {
                                i += 2;
                                Put(OUT, '\''); break;
                            }
                            var n = TranscodeText.ExpandUnisub(cm, OUT, p, i);
                            if (n >= 0) { i = n; break; }
                            fallThrough = true;
                            break;
                        }
                    default:
                        fallThrough = true;
                        break;
                }
                if (fallThrough)
                {
                    whitespaceCount = 0;
                    Put(OUT, At(p, i));
                }
            }
        }
    }
}
