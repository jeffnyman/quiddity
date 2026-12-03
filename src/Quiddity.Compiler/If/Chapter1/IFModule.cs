// Ported from Inform 7, if module: Chapter 1/IF Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int ActionCreationsDa = 69; // ACTION_CREATIONS_DA
    public const int ActionPatternCompilationDa = 70; // ACTION_PATTERN_COMPILATION_DA
    public const int ActionPatternParsingDa = 71; // ACTION_PATTERN_PARSING_DA
    public const int GrammarDa = 72; // GRAMMAR_DA
    public const int GrammarConstructionDa = 73; // GRAMMAR_CONSTRUCTION_DA
    public const int ObjectTreeDa = 74; // OBJECT_TREE_DA
    public const int ActionListsMreason = 25; // ACTION_LISTS_MREASON

    public CompilerFeature? ActionsFeature; // actions_feature
    public CompilerFeature? GoingFeature; // going_feature
    public CompilerFeature? BackdropsFeature; // backdrops_feature
    public CompilerFeature? BibliographicFeature; // bibliographic_feature
    public CompilerFeature? ChronologyFeature; // chronology_feature
    public CompilerFeature? DevicesFeature; // devices_feature
    public CompilerFeature? MapFeature; // map_feature
    public CompilerFeature? ParsingFeature; // parsing_feature
    public CompilerFeature? PersonsFeature; // persons_feature
    public CompilerFeature? PlayerFeature; // player_feature
    public CompilerFeature? RegionsFeature; // regions_feature
    public CompilerFeature? ScenesFeature; // scenes_feature
    public CompilerFeature? ScoringFeature; // scoring_feature
    public CompilerFeature? ShowmeFeature; // showme_feature
    public CompilerFeature? SpatialFeature; // spatial_feature
    public CompilerFeature? TimedRulesFeature; // timed_rules_feature
    public CompilerFeature? TimesFeature; // times_feature
    public CompilerFeature? PerformanceStylesFeature; // performance_styles_feature
}

public sealed partial class IFModule
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("IFModule__start");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("IFModule__end");

    public static void CreateFeatures(CompilerModule cm) =>
        throw Seam.NotPorted("IFModule__create_features");
}
