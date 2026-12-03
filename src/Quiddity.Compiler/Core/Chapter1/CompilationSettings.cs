// Ported from Inform 7, core module: Chapter 1/Compilation Settings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

/// <summary>Upstream's <c>compilation_settings</c>.</summary>
public sealed class CompilationSettings
{
    public int AllowEngineeringNotation;
    public int DynamicMemoryAllocation;
    public int IndexFigureThumbnails;
    public int MemoryEconomyInForce;
    public int NoDeprecatedFeatures;
    public int NoVerbVerbExists;
    public int NumberRulesInIndex;
    public int RankingTableGiven;
    public int ScoringOptionSet;
    public int UseExactParsingOption;
    public int NoAutoPluralNames;
    public int DictionaryResolution;
    public int FastRouteFinding;
    public int SlowRouteFinding;
    public TextStream? ProjectUUID;
}

public sealed partial class CoreModule
{
    public const int AuthorialModestyUo = 0; // AUTHORIAL_MODESTY_UO
    public const int DynamicMemoryAllocationUo = 1; // DYNAMIC_MEMORY_ALLOCATION_UO
    public const int MemoryEconomyUo = 2; // MEMORY_ECONOMY_UO
    public const int NoDeprecatedFeaturesUo = 3; // NO_DEPRECATED_FEATURES_UO
    public const int NumberedRulesUo = 4; // NUMBERED_RULES_UO
    public const int ScoringUo = 5; // SCORING_UO
    public const int NoScoringUo = 6; // NO_SCORING_UO
    public const int EngineeringNotationUo = 7; // ENGINEERING_NOTATION_UO
    public const int UnabbreviatedObjectNamesUo = 8; // UNABBREVIATED_OBJECT_NAMES_UO
    public const int IndexFigureThumbnailsUo = 9; // INDEX_FIGURE_THUMBNAILS_UO
    public const int FastRouteFindingUo = 10; // FAST_ROUTE_FINDING_UO
    public const int SlowRouteFindingUo = 11; // SLOW_ROUTE_FINDING_UO
    public const int DictionaryResolutionUo = 12; // DICTIONARY_RESOLUTION_UO
    public const int NoAutoPluralNamesUo = 13; // NO_AUTO_PLURAL_NAMES_UO
    public const int NamelessRoomDescriptionsUo = 14; // NAMELESS_ROOM_DESCRIPTIONS_UO
    public const int ProjectUuidUo = 15; // PROJECT_UUID_UO
    public const int NoDefinedUoValues = 16; // NO_DEFINED_UO_VALUES

    public CompilationSettings GlobalCompilationSettings = new(); // global_compilation_settings
}

public sealed partial class CoreNonterminals
{
    private int NotableUseOptionNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_use_option_name_NTMC");
}

public static partial class CoreCompilationSettings
{
    public static void InitialiseGcs(CompilerModule cm) =>
        throw Seam.NotPorted("CompilationSettings__initialise_gcs");

    public static void Set(CompilerModule cm, int U, int N, TextStream? text, SourceFile? from) =>
        throw Seam.NotPorted("CompilationSettings__set");

    public static int UsingExactParsingOption(CompilerModule cm) =>
        throw Seam.NotPorted("CompilationSettings__using_exact_parsing_option");
}
