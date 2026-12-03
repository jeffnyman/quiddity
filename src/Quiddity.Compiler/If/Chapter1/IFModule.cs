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
    public static void Start(CompilerModule cm)
    {
        CreateFeatures(cm);
        var log = cm.Foundation.DebuggingLog;
        log.DeclareAspect(ActionCreationsDa, "action creations", false, false);
        log.DeclareAspect(ActionPatternCompilationDa, "action pattern compilation", false, false);
        log.DeclareAspect(ActionPatternParsingDa, "action pattern parsing", false, false);
        log.DeclareAspect(GrammarDa, "grammar", false, false);
        log.DeclareAspect(GrammarConstructionDa, "grammar construction", false, false);
        log.DeclareAspect(ObjectTreeDa, "object tree", false, false);
        AssertionsModule.Logger<ActionPattern>(cm, 'A', ActionPatterns.Log);
        AssertionsModule.Logger<CgToken>(cm, 'c', CGTokens.Log);
        AssertionsModule.Logger<CommandGrammar>(cm, 'G', CommandGrammars.Log);
        AssertionsModule.Logger<CgLine>(cm, 'g', CGLines.Log);
        AssertionsModule.Logger<ActionNameList>(cm, 'L', ActionNameLists.Log);
        AssertionsModule.Logger<ActionName>(cm, 'l', ActionNameNames.Log);
        // Upstream names a memory reason here; Quiddity keeps no memory report.
        InternalTests.MakeTestAvailable(cm, Str.Literal("pattern"), ParseClauses.PerformPatternInternalTest, 1);
        IfReleaseInstructions.Start(cm);
        WherePredicates.Start(cm);
        SpatialRelations.Start(cm);
        DialogueRelations.Start(cm);
        MapRelations.Start(cm);
    }

    public static void End(CompilerModule cm)
    {
    }

    public static void CreateFeatures(CompilerModule cm)
    {
        var features = cm.Arch.Features;
        var m = cm.If;
        CompilerFeature New(Action<CompilerModule> start, string name, CompilerFeature? set) =>
            features.New(() => start(cm), Str.Literal(name), set);
        var ifp = features.New(null, Str.Literal("interactive fiction"), null);

        m.SpatialFeature = New(Spatial.Start, "spatial model", ifp);

        m.BackdropsFeature = New(Backdrops.Start, "backdrops", ifp);
        m.BibliographicFeature = New(BibliographicData.Start, "bibliographic data", ifp);
        m.ChronologyFeature = New(Chronology.StartFeature, "chronology", ifp);
        m.DevicesFeature = New(PLDevices.Start, "devices", ifp);
        m.MapFeature = New(Map.Start, "mapping", ifp);
        m.PersonsFeature = New(PLPersons.Start, "persons", ifp);
        m.PlayerFeature = New(Player.Start, "player", ifp);
        m.RegionsFeature = New(Regions.Start, "regions", ifp);
        m.ScenesFeature = New(Scenes.Start, "scenes", ifp);
        m.ScoringFeature = New(TheScore.Start, "scoring", ifp);
        m.TimedRulesFeature = New(TimedRules.Start, "timed rules", ifp);
        m.TimesFeature = New(TimesOfDay.Start, "times of day", ifp);

        m.ActionsFeature = New(ActionsPlugin.Start, "actions", ifp);
        m.GoingFeature = New(GoingPlugin.Start, "going", m.ActionsFeature);

        m.ParsingFeature = New(ParsingPlugin.Start, "command", ifp);
        m.ShowmeFeature = New(RTShowmeCommand.Start, "showme", m.ParsingFeature);
        m.PerformanceStylesFeature = New(PerformanceStyles.Start, "performance styles", features.DialogueFeature);
    }


}
