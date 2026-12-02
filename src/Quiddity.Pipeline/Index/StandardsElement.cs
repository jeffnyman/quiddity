// Ported from Inform 7, inter/index-module: Chapter 3/Standards Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The Standards element (St) of the index: the contents of the more popular
/// rulebooks, in logical order (upstream's <c>StandardsElement::</c>).
/// </summary>
public static class StandardsElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.RulebookNodes, MakeSynopticModuleStage.ModuleOrder);
        InterNodeList.ArraySort(inv.ActivityNodes, MakeSynopticModuleStage.ModuleOrder);

        // The segment for the main action rulebooks
        Subhead(OUT, LD, "Index.Elements.St.ActionsHeading", "Index.Elements.St.ActionsRubric", session);
        Box(OUT, inv, "Index.Elements.St.Persuasion", "rules_per", "PERSUADE_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.UnsuccessfulAttemptBy", "rules_fail", "UNSUCCESSFUL_ATTEMPT_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.Before", "rules_before", "BEFORE_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.Instead", "rules_instead", "INSTEAD_RB", 1, session);
        IndexRules.RulebookBox(OUT, inv, Str.Literal("Index.Elements.St.Check"), null, null,
            Localisation.Read(LD, Str.Literal("Index.Elements.St.CheckRules")), 1, true, session);
        IndexRules.RulebookBox(OUT, inv, Str.Literal("Index.Elements.St.CarryOut"), null, null,
            Localisation.Read(LD, Str.Literal("Index.Elements.St.CarryOutRules")), 1, true, session);
        Box(OUT, inv, "Index.Elements.St.After", "rules_after", "AFTER_RB", 1, session);
        IndexRules.RulebookBox(OUT, inv, Str.Literal("Index.Elements.St.Report"), null, null,
            Localisation.Read(LD, Str.Literal("Index.Elements.St.ReportRules")), 1, true, session);

        // The segment for the sequence of play rulebooks
        Subhead(OUT, LD, "Index.Elements.St.SequenceHeading", "Index.Elements.St.SequenceRubric", session);
        Box(OUT, inv, "Index.Elements.St.WhenPlayBegins", "rules_wpb", "WHEN_PLAY_BEGINS_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.EveryTurn", "rules_et", "every_turn", 1, session);
        Box(OUT, inv, "Index.Elements.St.WhenPlayEnds", "rules_wpe", "WHEN_PLAY_ENDS_RB", 1, session);

        // The segment for the Understanding rulebooks
        Subhead(OUT, LD, "Index.Elements.St.UnderstoodHeading", "Index.Elements.St.UnderstoodRubric", session);
        Box(OUT, inv, "Index.Elements.St.DoesThePlayerMean", "rules_dtpm", "DOES_THE_PLAYER_MEAN_RB", 1, session);
        Activity(OUT, inv, "READING_A_COMMAND_ACT", 1, session);
        Activity(OUT, inv, "DECIDING_SCOPE_ACT", 1, session);
        Activity(OUT, inv, "DECIDING_CONCEALED_POSSESS_ACT", 1, session);
        Activity(OUT, inv, "DECIDING_WHETHER_ALL_INC_ACT", 1, session);
        Activity(OUT, inv, "CLARIFYING_PARSERS_CHOICE_ACT", 1, session);
        Activity(OUT, inv, "ASKING_WHICH_DO_YOU_MEAN_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_A_PARSER_ERROR_ACT", 1, session);
        Activity(OUT, inv, "SUPPLYING_A_MISSING_NOUN_ACT", 1, session);
        Activity(OUT, inv, "SUPPLYING_A_MISSING_SECOND_ACT", 1, session);
        Activity(OUT, inv, "IMPLICITLY_TAKING_ACT", 1, session);

        // The segment for the description rulebooks
        Subhead(OUT, LD, "Index.Elements.St.DescriptionHeading", "Index.Elements.St.DescriptionRubric", session);
        Activity(OUT, inv, "PRINTING_THE_NAME_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_THE_PLURAL_NAME_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_A_NUMBER_OF_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_ROOM_DESC_DETAILS_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_INVENTORY_DETAILS_ACT", 1, session);
        Activity(OUT, inv, "LISTING_CONTENTS_ACT", 1, session);
        Activity(OUT, inv, "GROUPING_TOGETHER_ACT", 1, session);
        Activity(OUT, inv, "WRITING_A_PARAGRAPH_ABOUT_ACT", 1, session);
        Activity(OUT, inv, "LISTING_NONDESCRIPT_ITEMS_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_LOCALE_DESCRIPTION_ACT", 1, session);
        Activity(OUT, inv, "CHOOSING_NOTABLE_LOCALE_OBJ_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_LOCALE_PARAGRAPH_ACT", 1, session);

        // The segment for the accessibility rulebooks
        Subhead(OUT, LD, "Index.Elements.St.AccessibilityHeading", "Index.Elements.St.AccessibilityRubric", session);
        Box(OUT, inv, "Index.Elements.St.ReachingInside", "rules_ri", "REACHING_INSIDE_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.ReachingOutside", "rules_ri", "REACHING_OUTSIDE_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.Visibility", "visibility", "VISIBLE_RB", 1, session);

        // The segment for the light and darkness rulebooks
        Subhead(OUT, LD, "Index.Elements.St.LightHeading", "Index.Elements.St.LightRubric", session);
        Activity(OUT, inv, "PRINTING_NAME_OF_DARK_ROOM_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_DESC_OF_DARK_ROOM_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_NEWS_OF_DARKNESS_ACT", 1, session);
        Activity(OUT, inv, "PRINTING_NEWS_OF_LIGHT_ACT", 1, session);
        Activity(OUT, inv, "REFUSAL_TO_ACT_IN_DARK_ACT", 1, session);

        // The segment for the top-level rulebooks
        Subhead(OUT, LD, "Index.Elements.St.TopLevelHeading", "Index.Elements.St.TopLevelRubric", session);
        Box(OUT, inv, "Index.Elements.St.StartupRules", null, "STARTUP_RB", 1, session);
        Activity(OUT, inv, "STARTING_VIRTUAL_MACHINE_ACT", 2, session);
        Activity(OUT, inv, "PRINTING_BANNER_TEXT_ACT", 2, session);
        Box(OUT, inv, "Index.Elements.St.TurnSequenceRules", null, "TURN_SEQUENCE_RB", 1, session);
        Activity(OUT, inv, "CONSTRUCTING_STATUS_LINE_ACT", 2, session);
        Box(OUT, inv, "Index.Elements.St.ShutdownRules", null, "SHUTDOWN_RB", 1, session);
        Activity(OUT, inv, "AMUSING_A_VICTORIOUS_PLAYER_ACT", 2, session);
        Activity(OUT, inv, "PRINTING_PLAYERS_OBITUARY_ACT", 2, session);
        Activity(OUT, inv, "DEALING_WITH_FINAL_QUESTION_ACT", 2, session);

        // The segment for the glk rulebooks
        Subhead(OUT, LD, "Index.Elements.St.GlkHeading", "Index.Elements.St.GlkRubric", session);
        Box(OUT, inv, "Index.Elements.St.ResetGlkReferencesRules", null, "RESET_GLK_REFERENCES_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.IdentifyWindowsRules", null, "IDENTIFY_WINDOWS_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.IdentifyStreamsRules", null, "IDENTIFY_STREAMS_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.IdentifyFilerefsRules", null, "IDENTIFY_FILEREFS_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.IdentifySchannelsRules", null, "IDENTIFY_SCHANNELS_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.GlkObjectUpdatingRules", null, "GLK_OBJECT_UPDATING_RB", 1, session);
        Activity(OUT, inv, "GLK_EVENT_WAITING_ACT", 1, session);
        Box(OUT, inv, "Index.Elements.St.GlkEventHandlingRules", null, "GLK_EVENT_HANDLING_RB", 2, session);
        Box(OUT, inv, "Index.Elements.St.HyperlinkHandlingRules", null, "HYPERLINK_HANDLING_RB", 3, session);
        Box(OUT, inv, "Index.Elements.St.HyperlinkRepresentationRules", null, "HYPERLINK_REPRESENTATION_RB", 1, session);

        // The segment for the action processing rulebooks
        Subhead(OUT, LD, "Index.Elements.St.ProcessingHeading", "Index.Elements.St.ProcessingRubric", session);
        Box(OUT, inv, "Index.Elements.St.ActionProcessingRules", null, "ACTION_PROCESSING_RB", 1, session);
        Box(OUT, inv, "Index.Elements.St.SpecificActionProcessingRules", null, "SPECIFIC_ACTION_PROCESSING_RB", 2, session);
        Box(OUT, inv, "Index.Elements.St.PlayersActionAwarenessRules", null, "PLAYERS_ACTION_AWARENESS_RB", 3, session);

        // The segment for the responses
        Subhead(OUT, LD, "Index.Elements.St.ResponsesHeading", "Index.Elements.St.ResponsesRubric", session);
        Activity(OUT, inv, "PRINTING_RESPONSE_ACT", 1, session);
    }

    private static void Box(TextStream? OUT, TreeInventory inv, string titlingKey, string? docLink,
        string marker, int indent, IndexSession session) =>
        IndexRules.RulebookBox(OUT, inv, Str.Literal(titlingKey), docLink is null ? null : Str.Literal(docLink),
            IndexRules.FindRulebook(inv, Str.Literal(marker)), null, indent, true, session);

    public static void Subhead(TextStream? OUT, LocalisationDictionary LD, string headingKey, string rubricKey,
        IndexSession session)
    {
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        html.Open(OUT, "p"); loc.Bold(OUT, LD, Str.Literal(headingKey)); html.Close(OUT, "p");
        html.Open(OUT, "p"); loc.Roman(OUT, LD, Str.Literal(rubricKey)); html.Close(OUT, "p");
    }

    public static void Activity(TextStream? OUT, TreeInventory inv, string id, int indent, IndexSession session)
    {
        var av = IndexRules.FindActivity(inv, Str.Literal(id));
        if (av is not null) IndexRules.ActivityBox(OUT, inv.OfTree, av, indent, session);
    }
}
