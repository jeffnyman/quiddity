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
    private int NotableUseOptionNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0] switch
        {
            0 => CoreModule.AuthorialModestyUo,
            1 => CoreModule.DynamicMemoryAllocationUo,
            2 => CoreModule.MemoryEconomyUo,
            3 => CoreModule.NoDeprecatedFeaturesUo,
            4 => CoreModule.NumberedRulesUo,
            5 => CoreModule.ScoringUo,
            6 => CoreModule.NoScoringUo,
            7 => CoreModule.EngineeringNotationUo,
            8 => CoreModule.UnabbreviatedObjectNamesUo,
            9 => CoreModule.NoAutoPluralNamesUo,
            10 => CoreModule.IndexFigureThumbnailsUo,
            11 => CoreModule.FastRouteFindingUo,
            12 => CoreModule.SlowRouteFindingUo,
            13 => CoreModule.DictionaryResolutionUo,
            14 => CoreModule.NamelessRoomDescriptionsUo,
            15 => CoreModule.ProjectUuidUo,
            _ => r[0],
        };
        return 1;
    }
}

public static partial class CoreCompilationSettings
{
    public static void InitialiseGcs(CompilerModule cm)
    {
        var g = cm.Core.GlobalCompilationSettings;
        g.AllowEngineeringNotation = 0;
        g.DynamicMemoryAllocation = 0;
        g.IndexFigureThumbnails = 50;
        g.MemoryEconomyInForce = 0;
        g.NoDeprecatedFeatures = 0;
        g.NoVerbVerbExists = 0;
        g.NumberRulesInIndex = 0;
        g.RankingTableGiven = 0;
        g.ScoringOptionSet = 2; // NOT_APPLICABLE
        g.UseExactParsingOption = 0;
        g.NoAutoPluralNames = 0;
        var N = 14;
        if (TargetVMs.Is16Bit(Task.Vm(cm))) N = 6;
        g.DictionaryResolution = N;
        g.FastRouteFinding = 0;
        g.SlowRouteFinding = 0;
        g.ProjectUUID = null;
    }

    public static void Set(CompilerModule cm, int U, int N, TextStream? text, SourceFile? from)
    {
        var g = cm.Core.GlobalCompilationSettings;
        switch (U)
        {
            case CoreModule.AuthorialModestyUo:
                {
                    var E = Extensions.CorrespondingTo(from);
                    if (E is null) Extensions.SetGeneralAuthorialModesty(cm.Supervisor);
                    else Extensions.SetAuthorialModesty(E);
                    break;
                }
            case CoreModule.EngineeringNotationUo: g.AllowEngineeringNotation = 1; break;
            case CoreModule.MemoryEconomyUo: g.MemoryEconomyInForce = 1; break;
            case CoreModule.NoDeprecatedFeaturesUo: g.NoDeprecatedFeatures = 1; break;
            case CoreModule.NoScoringUo: g.ScoringOptionSet = 0; break;
            case CoreModule.NumberedRulesUo: g.NumberRulesInIndex = 1; break;
            case CoreModule.ScoringUo: g.ScoringOptionSet = 1; break;
            case CoreModule.UnabbreviatedObjectNamesUo: g.UseExactParsingOption = 1; break;
            case CoreModule.NoAutoPluralNamesUo: g.NoAutoPluralNames = 1; break;
            case CoreModule.FastRouteFindingUo: g.FastRouteFinding = 1; break;
            case CoreModule.SlowRouteFindingUo: g.SlowRouteFinding = 1; break;
            case CoreModule.ProjectUuidUo: g.ProjectUUID = Str.Duplicate(text); break;
        }
        if (N > 0)
        {
            switch (U)
            {
                case CoreModule.DynamicMemoryAllocationUo: g.DynamicMemoryAllocation = N; break;
                case CoreModule.IndexFigureThumbnailsUo: g.IndexFigureThumbnails = N; break;
                case CoreModule.DictionaryResolutionUo: g.DictionaryResolution = N; break;
            }
        }
    }

    public static int UsingExactParsingOption(CompilerModule cm) =>
        cm.Core.GlobalCompilationSettings.UseExactParsingOption != 0 ? 1 : 0;
}
