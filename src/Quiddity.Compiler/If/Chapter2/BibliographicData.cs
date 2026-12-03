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
    private int EpisodeSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("episode_sentence_subject_NTMC");

    private int EpisodeSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("episode_sentence_object_NTMC");

    private int NotableBibliographicVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_bibliographic_variables_NTMC");
}

public static partial class BibliographicData
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("BibliographicData__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("BibliographicData__production_line");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("BibliographicData__make_special_meanings");

    public static int EpisodeNumber(CompilerModule cm) =>
        throw Seam.NotPorted("BibliographicData__episode_number");

    public static WideText SeriesName(CompilerModule cm) =>
        throw Seam.NotPorted("BibliographicData__series_name");

    public static int EpisodeSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("BibliographicData__episode_SMF");

    public static int BibliographicNewVariableNotify(CompilerModule cm, NonlocalVariable? q) =>
        throw Seam.NotPorted("BibliographicData__bibliographic_new_variable_notify");

    public static ParseNode? Val(CompilerModule cm, TextStream? text) =>
        throw Seam.NotPorted("BibliographicData__val");

    public static void BibliographicDataFn(CompilerModule cm, ParseNode? PN) =>
        throw Seam.NotPorted("BibliographicData__bibliographic_data");

    public static int StoryAuthorIs(CompilerModule cm, TextStream? p) =>
        throw Seam.NotPorted("BibliographicData__story_author_is");

    public static void FillLicenceVariables(CompilerModule cm) =>
        throw Seam.NotPorted("BibliographicData__fill_licence_variables");

    public static TextStream? ReadUuid(CompilerModule cm) =>
        throw Seam.NotPorted("BibliographicData__read_uuid");

    public static void CompileBibliographicText(CompilerModule cm, TextStream? OUT, WideText p, int mode) =>
        throw Seam.NotPorted("BibliographicData__compile_bibliographic_text");
}
