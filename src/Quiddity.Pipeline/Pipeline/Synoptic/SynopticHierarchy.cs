// Ported from Inform 7, inter/pipeline-module: Chapter 5/Synoptic Hierarchy.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// The locations of the resources in the synoptic module, each a socket so that
/// kits can link to it (upstream's <c>SynopticHierarchy::</c>). The location IDs
/// follow on from the kit hierarchy's (<see cref="KitHierarchy"/>), with upstream's values.
/// </summary>
public static class SynopticHierarchy
{
    /// <summary>Upstream's <c>SYNOPTIC_HIERARCHY_MADE_ITHBIT</c>.</summary>
    public const int SynopticHierarchyMadeIthbit = 2;

    /// <summary>Upstream's <c>MAX_SCENE_CHANGE_ITERATION</c>.</summary>
    public const int MaxSceneChangeIteration = 20;

    public const int ActioncodingHl = 249;
    public const int ActiondataHl = 250;
    public const int ActionhappenedHl = 251;
    public const int AdRecordsHl = 252;
    public const int CcountActionNameHl = 253;
    public const int DbActionDetailsHl = 254;
    public const int ActivityAfterRulebooksHl = 255;
    public const int ActivityBeforeRulebooksHl = 256;
    public const int ActivityForRulebooksHl = 257;
    public const int ActivityFlagsHl = 258;
    public const int ActivityVarCreatorsHl = 259;
    public const int TimedeventstableHl = 260;
    public const int TimedeventtimestableHl = 261;
    public const int Pastactionsi6routinesHl = 262;
    public const int NoPastTenseCondsHl = 263;
    public const int NoPastTenseActionsHl = 264;
    public const int TestsinglepaststateHl = 265;
    public const int TableofverbsHl = 266;
    public const int DialoguebeatsHl = 267;
    public const int DialoguelinesHl = 268;
    public const int DialoguechoicesHl = 269;
    public const int NoDialogueBeatsHl = 270;
    public const int NoDialogueLinesHl = 271;
    public const int NoDialogueChoicesHl = 272;
    public const int ShowextensionversionsHl = 273;
    public const int ShowfullextensionversionsHl = 274;
    public const int ShowoneextensionHl = 275;
    public const int ShowmeinstancedetailsHl = 276;
    public const int DefaultvaluefinderHl = 277;
    public const int I7KindNameHl = 278;
    public const int ShowmekinddetailsHl = 279;
    public const int BaseKindHwmHl = 280;
    public const int RucksackClassHl = 281;
    public const int KindhierarchyHl = 282;
    public const int KindmetadataHl = 283;
    public const int ResourceidsoffiguresHl = 284;
    public const int ResourceidsofsoundsHl = 285;
    public const int NoExternalFilesHl = 286;
    public const int NoInternalFilesHl = 287;
    public const int TableofexternalfilesHl = 288;
    public const int TableofinternalfilesHl = 289;
    public const int CcountPropertyHl = 290;
    public const int CreatedynamicrelationsHl = 291;
    public const int CcountBinaryPredicateHl = 292;
    public const int IteraterelationsHl = 293;
    public const int RpropertyHl = 294;
    public const int NumberRulebooksCreatedHl = 295;
    public const int RulebookVarCreatorsHl = 296;
    public const int SlowLookupHl = 297;
    public const int RulebooksArrayHl = 298;
    public const int RulebooknamesHl = 299;
    public const int RuleprintingruleHl = 300;
    public const int ResponsetextsHl = 301;
    public const int NoResponsesHl = 302;
    public const int ResponsedivisionsHl = 303;
    public const int PrintResponseHl = 304;
    public const int ShowscenestatusHl = 305;
    public const int DetectscenechangeHl = 306;
    public const int PrintTableHl = 307;
    public const int TableoftablesHl = 308;
    public const int TbBlanksHl = 309;
    public const int RankingTableHl = 310;
    public const int TcKovHl = 311;
    public const int TestscriptsubHl = 312;
    public const int NoUseOptionsHl = 313;
    public const int TestuseoptionHl = 314;
    public const int PrintUseOptionHl = 315;
    public const int UseOptionValuesHl = 316;

    public static void Establish(BuildingModule b, InterTree I)
    {
        if (InterTree.TestHistory(I, SynopticHierarchyMadeIthbit)) return;
        InterTree.SetHistory(I, SynopticHierarchyMadeIthbit);
        LocationRequirement req;
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("actions")));
        SynConst(I, ActioncodingHl, "ActionCoding", req);
        SynConst(I, ActiondataHl, "ActionData", req);
        SynConst(I, ActionhappenedHl, "ActionHappened", req);
        SynConst(I, AdRecordsHl, "AD_RECORDS", req);
        SynConst(I, CcountActionNameHl, "CCOUNT_ACTION_NAME", req);
        SynFunct(I, DbActionDetailsHl, "DB_Action_Details_fn", "DB_Action_Details", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("activities")));
        SynConst(I, ActivityAfterRulebooksHl, "Activity_after_rulebooks", req);
        SynConst(I, ActivityBeforeRulebooksHl, "Activity_before_rulebooks", req);
        SynConst(I, ActivityForRulebooksHl, "Activity_for_rulebooks", req);
        SynConst(I, ActivityVarCreatorsHl, "activity_var_creators", req);
        SynConst(I, ActivityFlagsHl, "Activity_flags", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("chronology")));
        SynConst(I, TimedeventstableHl, "TimedEventsTable", req);
        SynConst(I, TimedeventtimestableHl, "TimedEventTimesTable", req);
        SynConst(I, Pastactionsi6routinesHl, "PastActionsI6Routines", req);
        SynConst(I, NoPastTenseCondsHl, "NO_PAST_TENSE_CONDS", req);
        SynConst(I, NoPastTenseActionsHl, "NO_PAST_TENSE_ACTIONS", req);
        SynFunct(I, TestsinglepaststateHl, "test_fn", "TestSinglePastState", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("conjugations")));
        SynConst(I, TableofverbsHl, "TableOfVerbs", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("dialogue")));
        SynConst(I, DialoguebeatsHl, "TableOfDialogueBeats", req);
        SynConst(I, DialoguelinesHl, "TableOfDialogueLines", req);
        SynConst(I, DialoguechoicesHl, "TableOfDialogueChoices", req);
        SynConst(I, NoDialogueBeatsHl, "NO_DIALOGUE_BEATS", req);
        SynConst(I, NoDialogueLinesHl, "NO_DIALOGUE_LINES", req);
        SynConst(I, NoDialogueChoicesHl, "NO_DIALOGUE_CHOICES", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("extensions")));
        SynFunct(I, ShowextensionversionsHl, "showextensionversions_fn", "ShowExtensionVersions", req);
        SynFunct(I, ShowfullextensionversionsHl, "showfullextensionversions_fn", "ShowFullExtensionVersions", req);
        SynFunct(I, ShowoneextensionHl, "showoneextension_fn", "ShowOneExtension", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("instances")));
        SynFunct(I, ShowmeinstancedetailsHl, "showmeinstancedetails_fn", "ShowMeInstanceDetails", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("kinds")));
        SynConst(I, BaseKindHwmHl, "BASE_KIND_HWM", req);
        SynFunct(I, DefaultvaluefinderHl, "defaultvaluefinder_fn", "DefaultValueFinder", req);
        SynFunct(I, I7KindNameHl, "printkindname_fn", "I7_Kind_Name", req);
        SynFunct(I, ShowmekinddetailsHl, "showmekinddetails_fn", "ShowMeKindDetails", req);
        SynConst(I, RucksackClassHl, "RUCKSACK_CLASS", req);
        SynConst(I, KindhierarchyHl, "KindHierarchy", req);
        SynConst(I, KindmetadataHl, "KindMetadata", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("multimedia")));
        SynConst(I, ResourceidsoffiguresHl, "ResourceIDsOfFigures", req);
        SynConst(I, ResourceidsofsoundsHl, "ResourceIDsOfSounds", req);
        SynConst(I, NoExternalFilesHl, "NO_EXTERNAL_FILES", req);
        SynConst(I, NoInternalFilesHl, "NO_INTERNAL_FILES", req);
        SynConst(I, TableofexternalfilesHl, "TableOfExternalFiles", req);
        SynConst(I, TableofinternalfilesHl, "TableOfInternalFiles", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("properties")));
        SynConst(I, CcountPropertyHl, "CCOUNT_PROPERTY", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("relations")));
        SynFunct(I, CreatedynamicrelationsHl, "creator_fn", "CreateDynamicRelations", req);
        SynConst(I, CcountBinaryPredicateHl, "CCOUNT_BINARY_PREDICATE", req);
        SynFunct(I, IteraterelationsHl, "iterator_fn", "IterateRelations", req);
        SynFunct(I, RpropertyHl, "property_fn", "RProperty", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("rulebooks")));
        SynConst(I, NumberRulebooksCreatedHl, "NUMBER_RULEBOOKS_CREATED", req);
        SynConst(I, RulebookVarCreatorsHl, "rulebook_var_creators", req);
        SynFunct(I, SlowLookupHl, "slow_lookup_fn", "MStack_GetRBVarCreator", req);
        SynConst(I, RulebooksArrayHl, "rulebooks_array", req);
        SynConst(I, RulebooknamesHl, "RulebookNames", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("rules")));
        SynFunct(I, RuleprintingruleHl, "print_fn", "RulePrintingRule", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("responses")));
        SynConst(I, ResponsedivisionsHl, "ResponseDivisions", req);
        SynConst(I, ResponsetextsHl, "ResponseTexts", req);
        SynConst(I, NoResponsesHl, "NO_RESPONSES", req);
        SynFunct(I, PrintResponseHl, "print_fn", "PrintResponse", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("scenes")));
        SynFunct(I, ShowscenestatusHl, "show_scene_status_fn", "ShowSceneStatus", req);
        SynFunct(I, DetectscenechangeHl, "detect_scene_change_fn", "DetectSceneChange", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("tables")));
        SynFunct(I, PrintTableHl, "print_fn", "PrintTableName", req);
        SynConst(I, TableoftablesHl, "TableOfTables", req);
        SynConst(I, TbBlanksHl, "TB_Blanks", req);
        SynConst(I, RankingTableHl, "RANKING_TABLE", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("table_columns")));
        SynFunct(I, TcKovHl, "weak_kind_ID_of_column_entry_fn", "TC_KOV", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("tests")));
        SynFunct(I, TestscriptsubHl, "TestScriptSub_fn", "TestScriptSub", req);
        req = LocationRequirements.SynopticSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("use_options")));
        SynConst(I, NoUseOptionsHl, "NO_USE_OPTIONS", req);
        SynFunct(I, TestuseoptionHl, "test_fn", "TestUseOption", req);
        SynFunct(I, PrintUseOptionHl, "print_fn", "PrintUseOption", req);
        SynConst(I, UseOptionValuesHl, "USE_OPTION_VALUES", req);
    }

    /// <summary>Upstream's <c>SYN_CONST</c>.</summary>
    private static void SynConst(InterTree I, int id, string n, LocationRequirement req)
    {
        HierarchyLocations.Con(I, id, Str.Literal(n), req);
        var iname = HierarchyLocations.Iname(I, id);
        var S = InterNames.ToSymbol(iname);
        Wiring.Socket(I, InterNames.ToText(iname), S);
    }

    /// <summary>Upstream's <c>SYN_FUNCT</c>.</summary>
    private static void SynFunct(InterTree I, int id, string n, string t, LocationRequirement req)
    {
        HierarchyLocations.Fun(I, id, Str.Literal(n), Translation.To(Str.Literal(t)), req);
        var iname = HierarchyLocations.Iname(I, id);
        var S = InterNames.ToSymbol(iname);
        Wiring.Socket(I, InterNames.GetTranslation(iname), S);
    }
}
