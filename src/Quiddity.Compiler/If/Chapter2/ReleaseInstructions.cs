// Ported from Inform 7, if module: Chapter 2/Release Instructions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>release_instructions</c>.</summary>
public sealed class ReleaseInstructions : Allocated
{
    public int ReleaseWebsite;
    public WideText WebsiteTemplateLeafname;
    public int ReleaseInterpreter;
    public int SeparatedResources;
    public TextStream? InterpreterTemplateLeafname;
    public int ReleaseBooklet;
    public int ReleasePostcard;
    public int ReleaseCover;
    public ParseNode? CoverFilenameSentence;
    public int CoverAltText;
    public int ReleaseSolution;
    public int ReleaseSource;
    public int ReleaseCard;
    public int SolutionPublic;
    public int SourcePublic;
    public int CardPublic;
    public List<AuxiliaryFile>? AuxFiles;
    public string? CoverArtFormat;
    public uint Width;
    public uint Height;
    public byte[] ExistingStoryHeader = new byte[64];
}

/// <summary>Upstream's <c>auxiliary_file</c>.</summary>
public sealed class AuxiliaryFile : Allocated
{
    public Filename? NameOfOriginalFile;
    public Pathname? FolderToReleaseTo;
    public TextStream? BriefDescription;
    public int FromPayload;
}

public sealed partial class IFModule
{
    public const int LengthOfStoryFileHeader = 64; // LENGTH_OF_STORY_FILE_HEADER
    public const int SolutionPayload = 0; // SOLUTION_PAYLOAD
    public const int SourceTextPayload = 1; // SOURCE_TEXT_PAYLOAD
    public const int LibraryCardPayload = 2; // LIBRARY_CARD_PAYLOAD
    public const int CoverArtPayload = 3; // COVER_ART_PAYLOAD
    public const int ExistingStoryFilePayload = 4; // EXISTING_STORY_FILE_PAYLOAD
    public const int AuxiliaryFilePayload = 5; // AUXILIARY_FILE_PAYLOAD
    public const int BookletPayload = 6; // BOOKLET_PAYLOAD
    public const int PostcardPayload = 7; // POSTCARD_PAYLOAD
    public const int WebsitePayload = 8; // WEBSITE_PAYLOAD
    public const int ThemedWebsitePayload = 9; // THEMED_WEBSITE_PAYLOAD
    public const int InterpreterPayload = 10; // INTERPRETER_PAYLOAD
    public const int ThemedInterpreterPayload = 11; // THEMED_INTERPRETER_PAYLOAD
    public const int HiddenFilePayload = 12; // HIDDEN_FILE_PAYLOAD
    public const int HiddenFileInPayload = 13; // HIDDEN_FILE_IN_PAYLOAD
    public const int SeparateFiguresPayload = 14; // SEPARATE_FIGURES_PAYLOAD
    public const int SeparateSoundsPayload = 15; // SEPARATE_SOUNDS_PAYLOAD
    public const int CssPayload = 16; // CSS_PAYLOAD
    public const int JavascriptPayload = 17; // JAVASCRIPT_PAYLOAD
    public const int NamedExistingStoryFilePayload = 18; // NAMED_EXISTING_STORY_FILE_PAYLOAD
    public const int ExternalResourcesPayload = 19; // EXTERNAL_RESOURCES_PAYLOAD

    public ReleaseInstructions? MyInstructions; // my_instructions
}

public sealed partial class IFNonterminals
{
    private int ReleaseSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("release_sentence_object_NTMC");

    private int PrivacyIndicatorC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("privacy_indicator_NTMC");

    private int ExposedInnardsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("exposed_innards_NTMC");
}

public static partial class IfReleaseInstructions
{
    public static ReleaseInstructions? NewSet(CompilerModule cm) =>
        throw Seam.NotPorted("ReleaseInstructions__new_set");

    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ReleaseInstructions__start");

    public static void AddAuxFile(CompilerModule cm, ReleaseInstructions? rel, Filename? name, Pathname? fold, WideText desc, int payload) =>
        throw Seam.NotPorted("ReleaseInstructions__add_aux_file");

    public static int ReleaseAlongWithSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("ReleaseInstructions__release_along_with_SMF");

    public static void HandleReleaseDeclarationInner(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("ReleaseInstructions__handle_release_declaration_inner");

    public static void WriteIfictionAndBlurb(CompilerModule cm) =>
        throw Seam.NotPorted("ReleaseInstructions__write_ifiction_and_blurb");

    public static int CheckCoverArt(CompilerModule cm, ReleaseInstructions? rel) =>
        throw Seam.NotPorted("ReleaseInstructions__check_cover_art");

    public static int ReadExistingHeader(CompilerModule cm, ReleaseInstructions? rel) =>
        throw Seam.NotPorted("ReleaseInstructions__read_existing_header");

    public static int EnsureMaterials(CompilerModule cm, ReleaseInstructions? rel) =>
        throw Seam.NotPorted("ReleaseInstructions__ensure_Materials");
}
