/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 111 "inform7/if-module/Chapter 2/Bibliographic Data.w"
nonterminal *episode_sentence_subject_NTM = NULL;

#line 116 "inform7/if-module/Chapter 2/Bibliographic Data.w"
nonterminal *episode_sentence_object_NTM = NULL;

#line 173 "inform7/if-module/Chapter 2/Bibliographic Data.w"
nonterminal *notable_bibliographic_variables_NTM = NULL;

#line 134 "inform7/if-module/Chapter 2/Release Instructions.w"
nonterminal *release_sentence_object_NTM = NULL;

#line 172 "inform7/if-module/Chapter 2/Release Instructions.w"
nonterminal *privacy_indicator_NTM = NULL;

#line 176 "inform7/if-module/Chapter 2/Release Instructions.w"
nonterminal *exposed_innards_NTM = NULL;

#line 42 "inform7/if-module/Chapter 3/Spatial Model.w"
nonterminal *notable_spatial_kinds_NTM = NULL;

#line 209 "inform7/if-module/Chapter 3/Spatial Model.w"
nonterminal *notable_spatial_properties_NTM = NULL;

#line 326 "inform7/if-module/Chapter 3/Spatial Model.w"
nonterminal *spatial_specifying_nouns_NTM = NULL;

#line 368 "inform7/if-module/Chapter 3/Spatial Model.w"
nonterminal *notable_spatial_noun_phrases_NTM = NULL;

#line 495 "inform7/if-module/Chapter 3/Spatial Model.w"
nonterminal *implied_room_name_NTM = NULL;

#line 52 "inform7/if-module/Chapter 3/The Player.w"
nonterminal *notable_player_variables_NTM = NULL;

#line 90 "inform7/if-module/Chapter 3/The Player.w"
nonterminal *notable_player_instances_NTM = NULL;

#line 243 "inform7/if-module/Chapter 3/The Player.w"
nonterminal *implicit_player_relationship_NTM = NULL;

#line 23 "inform7/if-module/Chapter 3/Devices.w"
nonterminal *notable_device_kinds_NTM = NULL;

#line 55 "inform7/if-module/Chapter 3/Backdrops.w"
nonterminal *notable_backdrops_kinds_NTM = NULL;

#line 75 "inform7/if-module/Chapter 3/Backdrops.w"
nonterminal *notable_backdrops_properties_NTM = NULL;

#line 126 "inform7/if-module/Chapter 3/Backdrops.w"
nonterminal *notable_backdrops_noun_phrases_NTM = NULL;

#line 36 "inform7/if-module/Chapter 3/Regions.w"
nonterminal *notable_regions_kinds_NTM = NULL;

#line 152 "inform7/if-module/Chapter 3/Regions.w"
nonterminal *notable_regions_properties_NTM = NULL;

#line 164 "inform7/if-module/Chapter 3/The Map.w"
nonterminal *notable_map_kinds_NTM = NULL;

#line 292 "inform7/if-module/Chapter 3/The Map.w"
nonterminal *notable_map_directions_NTM = NULL;

#line 397 "inform7/if-module/Chapter 3/The Map.w"
nonterminal *notable_map_properties_NTM = NULL;

#line 506 "inform7/if-module/Chapter 3/The Map.w"
nonterminal *notable_map_noun_phrases_NTM = NULL;

#line 66 "inform7/if-module/Chapter 3/Map Connection Relations.w"
nonterminal *mapping_relation_construction_NTM = NULL;

#line 69 "inform7/if-module/Chapter 3/Map Connection Relations.w"
nonterminal *mapping_preposition_construction_NTM = NULL;

#line 80 "inform7/if-module/Chapter 3/Map Connection Relations.w"
nonterminal *notable_directions_NTM = NULL;

#line 38 "inform7/if-module/Chapter 3/Timed Rules.w"
nonterminal *event_rule_preamble_NTM = NULL;

#line 95 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *notable_scene_properties_NTM = NULL;

#line 191 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *notable_scenes_NTM = NULL;

#line 413 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *scene_ends_sentence_subject_NTM = NULL;

#line 428 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *scene_ends_sentence_adverb_NTM = NULL;

#line 436 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *scene_ends_sentence_object_NTM = NULL;

#line 474 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *scene_name_NTM = NULL;

#line 478 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *scene_name_unarticled_NTM = NULL;

#line 492 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *scene_end_name_NTM = NULL;

#line 499 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *scene_end_name_creating_NTM = NULL;

#line 606 "inform7/if-module/Chapter 3/Scenes.w"
nonterminal *s_scene_description_NTM = NULL;

#line 35 "inform7/if-module/Chapter 3/The Score.w"
nonterminal *notable_scoring_variables_NTM = NULL;

#line 67 "inform7/if-module/Chapter 3/The Score.w"
nonterminal *rankings_table_name_NTM = NULL;

#line 43 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *direction_name_NTM = NULL;

#line 55 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *index_map_sentence_subject_NTM = NULL;

#line 67 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_positioning_NTM = NULL;

#line 118 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_setting_NTM = NULL;

#line 123 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_setting_scope_NTM = NULL;

#line 127 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_setting_scope_unarticled_NTM = NULL;

#line 141 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_parameter_NTM = NULL;

#line 165 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_setting_value_NTM = NULL;

#line 172 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_setting_boolean_NTM = NULL;

#line 182 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_offset_NTM = NULL;

#line 192 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
nonterminal *map_rubric_NTM = NULL;

#line 82 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *waiting_action_NTM = NULL;

#line 186 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *new_action_sentence_object_NTM = NULL;

#line 190 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *new_action_sentence_object_unarticled_NTM = NULL;

#line 195 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *nounphrase_actionable_NTM = NULL;

#line 198 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *variable_creation_tail_NTM = NULL;

#line 226 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_sentence_subject_NTM = NULL;

#line 251 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_sentence_object_NTM = NULL;

#line 256 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_clauses_NTM = NULL;

#line 261 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_clause_terminated_NTM = NULL;

#line 267 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_clause_NTM = NULL;

#line 274 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_applications_NTM = NULL;

#line 285 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *act_req_NTM = NULL;

#line 288 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *act_req_inner_NTM = NULL;

#line 292 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_access_NTM = NULL;

#line 297 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_clauses_diagnosing_NTM = NULL;

#line 302 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_clause_diagnosing_terminated_NTM = NULL;

#line 308 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_clause_diagnosing_NTM = NULL;

#line 315 "inform7/if-module/Chapter 4/Actions Plugin.w"
nonterminal *action_applications_diagnosing_NTM = NULL;

#line 98 "inform7/if-module/Chapter 4/Action Variables.w"
nonterminal *action_variable_NTM = NULL;

#line 103 "inform7/if-module/Chapter 4/Action Variables.w"
nonterminal *action_variable_name_NTM = NULL;

#line 23 "inform7/if-module/Chapter 4/Action Name Names.w"
nonterminal *action_name_construction_NTM = NULL;

#line 147 "inform7/if-module/Chapter 4/Action Name Names.w"
nonterminal *action_rulebook_construction_NTM = NULL;

#line 177 "inform7/if-module/Chapter 4/Action Name Names.w"
nonterminal *action_name_NTM = NULL;

#line 204 "inform7/if-module/Chapter 4/Action Name Names.w"
nonterminal *action_optional_trailing_prepositions_NTM = NULL;

#line 712 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *action_list_NTM = NULL;

#line 720 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *excluded_list_NTM = NULL;

#line 724 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *minimal_common_to_text_NTM = NULL;

#line 764 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *anl_NTM = NULL;

#line 768 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *anl_tail_NTM = NULL;

#line 775 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *anl_entry_NTM = NULL;

#line 780 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *named_action_pattern_tailed_NTM = NULL;

#line 811 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *anl_entry_with_action_NTM = NULL;

#line 1035 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *text_precluding_divergence_NTM = NULL;

#line 1048 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *detonate_at_divergence_points_NTM = NULL;

#line 1067 "inform7/if-module/Chapter 4/Action Name Lists.w"
nonterminal *clause_opening_NTM = NULL;

#line 62 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *if_can_omit_trying_NTM = NULL;

#line 67 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *if_nonconstant_action_context_NTM = NULL;

#line 71 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *s_ap_parameter_NTM = NULL;

#line 143 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *s_action_pattern_as_value_NTM = NULL;

#line 172 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *s_action_pattern_as_condition_NTM = NULL;

#line 175 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *s_action_pattern_as_negated_condition_NTM = NULL;

#line 178 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *s_past_action_pattern_as_condition_NTM = NULL;

#line 181 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *s_past_action_pattern_as_negated_condition_NTM = NULL;

#line 197 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *action_pattern_NTM = NULL;

#line 206 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *we_are_action_pattern_NTM = NULL;

#line 218 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *action_pattern_negated_NTM = NULL;

#line 230 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *action_pattern_past_NTM = NULL;

#line 238 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *action_pattern_past_negated_NTM = NULL;

#line 279 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *actor_description_NTM = NULL;

#line 320 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *ap_three_present_NTM = NULL;

#line 329 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *ap_three_past_NTM = NULL;

#line 382 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *ap_four_pronominal_NTM = NULL;

#line 410 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *ap_five_NTM = NULL;

#line 434 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *ap_five_condition_NTM = NULL;

#line 460 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
nonterminal *ap_six_NTM = NULL;

#line 143 "inform7/if-module/Chapter 4/Parse Clauses.w"
nonterminal *action_operand_NTM = NULL;

#line 148 "inform7/if-module/Chapter 4/Parse Clauses.w"
nonterminal *understanding_action_irregular_operand_NTM = NULL;

#line 323 "inform7/if-module/Chapter 4/Parse Clauses.w"
nonterminal *perform_ap_test_NTM = NULL;

#line 329 "inform7/if-module/Chapter 4/Parse Clauses.w"
nonterminal *test_ap_NTM = NULL;

#line 336 "inform7/if-module/Chapter 4/Parse Clauses.w"
nonterminal *test_register_NTM = NULL;

#line 79 "inform7/if-module/Chapter 4/Named Action Patterns.w"
nonterminal *named_action_pattern_NTM = NULL;

#line 38 "inform7/if-module/Chapter 4/Going.w"
nonterminal *going_action_NTM = NULL;

#line 160 "inform7/if-module/Chapter 4/Going.w"
nonterminal *going_action_irregular_operand_NTM = NULL;

#line 109 "inform7/if-module/Chapter 5/Parsing Plugin.w"
nonterminal *notable_parsing_variables_NTM = NULL;

#line 124 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_sentence_sp_NTM = NULL;

#line 131 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_reg_list_NTM = NULL;

#line 136 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_reg_tail_NTM = NULL;

#line 140 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_reg_entry_NTM = NULL;

#line 143 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_prop_list_NTM = NULL;

#line 148 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_prop_tail_NTM = NULL;

#line 152 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_prop_entry_NTM = NULL;

#line 244 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_text_op_NTM = NULL;

#line 248 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_text_op_uncond_NTM = NULL;

#line 253 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_text_op_tail_NTM = NULL;

#line 267 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_text_entry_NTM = NULL;

#line 270 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_as_this_NTM = NULL;

#line 281 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_ref_NTM = NULL;

#line 380 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_command_op_NTM = NULL;

#line 416 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_prop_op_NTM = NULL;

#line 420 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_prop_op_uncond_NTM = NULL;

#line 425 "inform7/if-module/Chapter 5/Understand Sentences.w"
nonterminal *understand_prop_ref_NTM = NULL;

#line 171 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
nonterminal *understand_condition_NTM = NULL;

#line 155 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
nonterminal *grammar_token_breaking_NTM = NULL;

#line 315 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
nonterminal *grammar_token_NTM = NULL;

#line 332 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
nonterminal *standard_grammar_token_NTM = NULL;

#line 349 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
nonterminal *named_grammar_token_NTM = NULL;

#line 57 "inform7/if-module/Chapter 6/Dialogue.w"
nonterminal *notable_dialogue_properties_NTM = NULL;

#line 61 "inform7/if-module/Chapter 6/Dialogue.w"
nonterminal *notable_dialogue_activities_NTM = NULL;

#line 174 "inform7/if-module/Chapter 6/Dialogue Beats.w"
nonterminal *dialogue_beat_clause_NTM = NULL;

#line 190 "inform7/if-module/Chapter 6/Dialogue Beats.w"
nonterminal *dialogue_beat_starting_name_NTM = NULL;

#line 262 "inform7/if-module/Chapter 6/Dialogue Beats.w"
nonterminal *dialogue_beat_name_construction_NTM = NULL;

#line 113 "inform7/if-module/Chapter 6/Dialogue Lines.w"
nonterminal *dialogue_is_narration_NTM = NULL;

#line 157 "inform7/if-module/Chapter 6/Dialogue Lines.w"
nonterminal *dialogue_line_clause_NTM = NULL;

#line 291 "inform7/if-module/Chapter 6/Dialogue Lines.w"
nonterminal *speaker_description_NTM = NULL;

#line 170 "inform7/if-module/Chapter 6/Dialogue Choices.w"
nonterminal *dialogue_choice_clause_NTM = NULL;

#line 231 "inform7/if-module/Chapter 6/Dialogue Choices.w"
nonterminal *dialogue_selection_NTM = NULL;

#line 147 "inform7/if-module/Chapter 6/Performance Styles.w"
nonterminal *performance_style_name_convention_NTM = NULL;

#line 159 "inform7/if-module/Chapter 6/Performance Styles.w"
nonterminal *notable_performance_styles_NTM = NULL;

#line 77 "inform7/if-module/Chapter 1/IF Module.w"
compiler_feature *actions_feature, *going_feature,
	*backdrops_feature, *bibliographic_feature, *chronology_feature,
	*devices_feature, *map_feature, *parsing_feature, *persons_feature, *player_feature,
	*regions_feature, *scenes_feature, *scoring_feature, *showme_feature, *spatial_feature,
	*timed_rules_feature, *times_feature;
compiler_feature *performance_styles_feature = NULL;

#line 136 "inform7/if-module/Chapter 2/Bibliographic Data.w"
nonlocal_variable *story_title_VAR = NULL;
nonlocal_variable *story_author_VAR = NULL;
nonlocal_variable *story_headline_VAR = NULL;
nonlocal_variable *story_genre_VAR = NULL;
nonlocal_variable *story_description_VAR = NULL;
nonlocal_variable *story_creation_year_VAR = NULL;
nonlocal_variable *story_release_number_VAR = NULL;
nonlocal_variable *story_serial_number_VAR = NULL;
nonlocal_variable *story_IFID_VAR = NULL;
nonlocal_variable *story_licence_VAR = NULL;
nonlocal_variable *story_copyright_VAR = NULL;
nonlocal_variable *story_origin_URL_VAR = NULL;
nonlocal_variable *story_rights_history_VAR = NULL;
nonlocal_variable *inform_version_number_VAR = NULL;
nonlocal_variable *inform_build_code_VAR = NULL;

#line 51 "inform7/if-module/Chapter 3/Spatial Model.w"
kind *K_room = NULL;
kind *K_thing = NULL;
kind *K_container = NULL;
kind *K_supporter = NULL;
kind *K_person = NULL;
kind *K_players_holdall = NULL;

#line 148 "inform7/if-module/Chapter 3/Spatial Model.w"
inference_subject *infs_room = NULL;
inference_subject *infs_thing = NULL;
inference_subject *infs_supporter = NULL;
inference_subject *infs_person = NULL;

#line 185 "inform7/if-module/Chapter 3/Spatial Model.w"
property *P_initial_appearance = NULL;
property *P_wearable = NULL;
property *P_fixed_in_place = NULL;

#line 189 "inform7/if-module/Chapter 3/Spatial Model.w"
property *P_component_parent = NULL;
property *P_component_child = NULL;
property *P_component_sibling = NULL;
property *P_worn = NULL;
property *P_mark_as_room = NULL;
property *P_mark_as_thing = NULL;
property *P_container = NULL;
property *P_supporter = NULL;
property *P_matching_key = NULL;

#line 10 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
up_family *everywhere_up_family = NULL;
up_family *nowhere_up_family = NULL;
up_family *here_up_family = NULL;

#line 14 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
unary_predicate *everywhere_up = NULL;
unary_predicate *nowhere_up = NULL;
unary_predicate *here_up = NULL;

#line 9 "inform7/if-module/Chapter 3/Spatial Relations.w"
binary_predicate *R_containment = NULL;
binary_predicate *R_support = NULL;
binary_predicate *R_incorporation = NULL;
binary_predicate *R_carrying = NULL;
binary_predicate *R_holding = NULL;
binary_predicate *R_wearing = NULL;
binary_predicate *R_room_containment = NULL;

#line 18 "inform7/if-module/Chapter 3/Spatial Relations.w"
binary_predicate *R_visibility = NULL;
binary_predicate *R_audibility = NULL;
binary_predicate *R_touchability = NULL;
binary_predicate *R_concealment = NULL;
binary_predicate *R_enclosure = NULL;

#line 9 "inform7/if-module/Chapter 3/Spatial Inferences.w"
inference_family *is_room_inf = NULL;           
inference_family *contains_things_inf = NULL;   
inference_family *parentage_inf = NULL;         
inference_family *parentage_here_inf = NULL;    
inference_family *parentage_nowhere_inf = NULL; 
inference_family *part_of_inf = NULL;           

#line 46 "inform7/if-module/Chapter 3/The Player.w"
nonlocal_variable *player_VAR = NULL;
nonlocal_variable *time_of_day_VAR = NULL;

#line 79 "inform7/if-module/Chapter 3/The Player.w"
instance *start_room = NULL; 
instance *start_object = NULL; 

#line 82 "inform7/if-module/Chapter 3/The Player.w"
instance *player_character_object = NULL; 
instance *I_yourself = NULL; 

#line 52 "inform7/if-module/Chapter 3/Backdrops.w"
kind *K_backdrop = NULL;

#line 224 "inform7/if-module/Chapter 3/Backdrops.w"
inference_family *found_in_inf = NULL; 
inference_family *found_everywhere_inf = NULL; 

#line 32 "inform7/if-module/Chapter 3/Regions.w"
kind *K_region = NULL;
inference_subject *infs_region = NULL;

#line 249 "inform7/if-module/Chapter 3/Regions.w"
binary_predicate *R_regional_containment = NULL;

#line 92 "inform7/if-module/Chapter 3/The Map.w"
inference_family *direction_inf = NULL; 

#line 157 "inform7/if-module/Chapter 3/The Map.w"
kind *K_direction = NULL;
kind *K_door = NULL;

#line 285 "inform7/if-module/Chapter 3/The Map.w"
instance *I_up = NULL;
instance *I_down = NULL;

#line 384 "inform7/if-module/Chapter 3/The Map.w"
property *P_other_side = NULL; 
property *P_opposite = NULL; 

#line 387 "inform7/if-module/Chapter 3/The Map.w"
property *P_door = NULL; 
property *P_door_dir = NULL; 
property *P_door_to = NULL; 
property *P_room_index = NULL; 
property *P_found_in = NULL; 

#line 48 "inform7/if-module/Chapter 3/Scenes.w"
kind *K_scene = NULL;

#line 88 "inform7/if-module/Chapter 3/Scenes.w"
property *P_recurring = NULL;

#line 31 "inform7/if-module/Chapter 3/The Score.w"
nonlocal_variable *score_VAR = NULL;
nonlocal_variable *max_score_VAR = NULL;

#line 76 "inform7/if-module/Chapter 4/Actions Plugin.w"
action_name *waiting_action = NULL;

#line 9 "inform7/if-module/Chapter 4/Action Kinds.w"
kind *K_action_name = NULL;
kind *K_stored_action = NULL;
kind *K_description_of_action = NULL;

#line 168 "inform7/if-module/Chapter 4/Action Variables.w"
shared_variable_access_list *all_nonempty_stacked_action_vars = NULL;

#line 21 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int pap_failure_reason; 

#line 120 "inform7/if-module/Chapter 5/Parsing Plugin.w"
nonlocal_variable *real_location_VAR = NULL;
nonlocal_variable *actor_location_VAR = NULL;

#line 123 "inform7/if-module/Chapter 5/Parsing Plugin.w"
nonlocal_variable *Inter_noun_VAR = NULL;
nonlocal_variable *Inter_second_noun_VAR = NULL;
nonlocal_variable *Inter_actor_VAR = NULL;

#line 27 "inform7/if-module/Chapter 6/Dialogue.w"
kind *K_dialogue_beat = NULL;
kind *K_dialogue_line = NULL;
kind *K_dialogue_choice = NULL;

#line 48 "inform7/if-module/Chapter 6/Dialogue.w"
property *P_elaborated = NULL;
property *P_performed = NULL;

#line 51 "inform7/if-module/Chapter 6/Dialogue.w"
activity *AV_offering_a_dialogue_choice = NULL;
activity *AV_performing_dialogue = NULL;

#line 8 "inform7/if-module/Chapter 6/Dialogue Relations.w"
binary_predicate *R_dialogue_containment = NULL;

#line 23 "inform7/if-module/Chapter 6/Performance Styles.w"
kind *K_performance_style = NULL;

#line 12 "inform7/if-module/Chapter 1/IF Module.w"
COMPILE_WRITER(action_pattern *, ActionPatterns__log)
COMPILE_WRITER(command_grammar *, CommandGrammars__log)
COMPILE_WRITER(cg_line *, CGLines__log)
COMPILE_WRITER(cg_token *, CGTokens__log)
COMPILE_WRITER(action_name_list *, ActionNameLists__log)
COMPILE_WRITER(anl_entry *, ActionNameLists__log_entry)
COMPILE_WRITER(action_name *, ActionNameNames__log)

#line 20 "inform7/if-module/Chapter 1/IF Module.w"
void IFModule__start(void) {
	IFModule__create_features();
	
{
#line 44 "inform7/if-module/Chapter 1/IF Module.w"
	Log__declare_aspect(ACTION_CREATIONS_DA, U"action creations", FALSE, FALSE);
	Log__declare_aspect(ACTION_PATTERN_COMPILATION_DA, U"action pattern compilation",
		FALSE, FALSE);
	Log__declare_aspect(ACTION_PATTERN_PARSING_DA, U"action pattern parsing", FALSE, FALSE);
	Log__declare_aspect(GRAMMAR_DA, U"grammar", FALSE, FALSE);
	Log__declare_aspect(GRAMMAR_CONSTRUCTION_DA, U"grammar construction", FALSE, FALSE);
	Log__declare_aspect(OBJECT_TREE_DA, U"object tree", FALSE, FALSE);

}
#line 22 "inform7/if-module/Chapter 1/IF Module.w"
;
	
{
#line 53 "inform7/if-module/Chapter 1/IF Module.w"
	REGISTER_WRITER('A', ActionPatterns__log);
	REGISTER_WRITER('c', CGTokens__log);
	REGISTER_WRITER('G', CommandGrammars__log);
	REGISTER_WRITER('g', CGLines__log);
	REGISTER_WRITER('L', ActionNameLists__log);
	REGISTER_WRITER('l', ActionNameNames__log);

}
#line 23 "inform7/if-module/Chapter 1/IF Module.w"
;
	
{
#line 65 "inform7/if-module/Chapter 1/IF Module.w"
	Memory__reason_name(ACTION_LISTS_MREASON, "action search arrays");

}
#line 24 "inform7/if-module/Chapter 1/IF Module.w"
;
	InternalTests__make_test_available(TL_IS_8933,
		&ParseClauses__perform_pattern_internal_test, TRUE);
	ReleaseInstructions__start();
	WherePredicates__start();
	SpatialRelations__start();
	DialogueRelations__start();
	MapRelations__start();
}

#line 68 "inform7/if-module/Chapter 1/IF Module.w"
void IFModule__end(void) {
}

#line 85 "inform7/if-module/Chapter 1/IF Module.w"
void IFModule__create_features(void) {
	compiler_feature *ifp = Features__new(NULL, TL_IS_8934, NULL);

	
	spatial_feature = Features__new(&Spatial__start, TL_IS_8935, ifp);

	backdrops_feature = Features__new(&Backdrops__start, TL_IS_8936, ifp);
	bibliographic_feature = Features__new(&BibliographicData__start, TL_IS_8937, ifp);
	chronology_feature = Features__new(&Chronology__start_feature, TL_IS_8938, ifp);
	devices_feature = Features__new(&PL__Devices__start, TL_IS_8939, ifp);
	map_feature = Features__new(&Map__start, TL_IS_8940, ifp);
	persons_feature = Features__new(&PL__Persons__start, TL_IS_8941, ifp);
	player_feature = Features__new(&Player__start, TL_IS_8942, ifp);
	regions_feature = Features__new(&Regions__start, TL_IS_8943, ifp);
	scenes_feature = Features__new(&Scenes__start, TL_IS_8944, ifp);
	scoring_feature = Features__new(&TheScore__start, TL_IS_8945, ifp);
	timed_rules_feature = Features__new(TimedRules__start, TL_IS_8946, ifp);
	times_feature = Features__new(TimesOfDay__start, TL_IS_8947, ifp);

	actions_feature = Features__new(&ActionsPlugin__start, TL_IS_8948, ifp);
	going_feature = Features__new(&GoingPlugin__start, TL_IS_8949, actions_feature);

	parsing_feature = Features__new(&ParsingPlugin__start, TL_IS_8950, ifp);
	showme_feature = Features__new(&RTShowmeCommand__start, TL_IS_8951, parsing_feature);
	performance_styles_feature = Features__new(&PerformanceStyles__start,
		TL_IS_8952, dialogue_feature);
}

#line 17 "inform7/if-module/Chapter 2/Bibliographic Data.w"
void BibliographicData__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(PRODUCTION_LINE_PLUG,
		BibliographicData__production_line);
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG,
		BibliographicData__make_special_meanings);
	PluginCalls__plug(NEW_VARIABLE_NOTIFY_PLUG,
		BibliographicData__bibliographic_new_variable_notify);
#pragma clang diagnostic pop
}

#line 29 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int BibliographicData__production_line(int stage, int debugging,
	stopwatch_timer *sequence_timer) {
	if (stage == ASSERTIONS_PASS_2_CSEQ) {
		if (story_IFID_VAR) {
			parse_node *val = BibliographicData__val(BibliographicData__read_uuid());
			if (val) {
				parse_node *save = current_sentence;
				current_sentence = NULL;
				PropertyInferences__draw_from_metadata(
					NonlocalVariables__to_subject(story_IFID_VAR), P_variable_initial_value,
						val, INFERENCE_DRAWN_FROM_IFID);
				current_sentence = save;
			}
		}
	}
	if (stage == INTER1_CSEQ) {
		BENCH(RTBibliographicData__compile_constants);
	}
	if (stage == BIBLIOGRAPHIC_CSEQ) {
		BENCH(ReleaseInstructions__write_ifiction_and_blurb);
	}
	return FALSE;
}

#line 58 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int BibliographicData__make_special_meanings(void) {
	SpecialMeanings__declare(BibliographicData__episode_SMF,
		TL_IS_8953, 2);
	SpecialMeanings__declare(ReleaseInstructions__release_along_with_SMF,
		TL_IS_8954, 4);
	return FALSE;
}

#line 78 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int episode_number = -1; 
inchar32_t *series_name = NULL;

#line 81 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int BibliographicData__episode_number(void) {
	return episode_number;
}

#line 85 "inform7/if-module/Chapter 2/Bibliographic Data.w"
inchar32_t *BibliographicData__series_name(void) {
	return series_name;
}

#line 89 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int BibliographicData__episode_SMF(int task, parse_node *V, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			if ((Preform__parse_nt_against_word_range(episode_sentence_subject_NTM, SW, NULL, NULL)) && (Preform__parse_nt_against_word_range(episode_sentence_object_NTM, OW, NULL, NULL))) {
				if (most_recent_result >= 0) {
					episode_number = most_recent_result;
					Word__dequote(series_NTMV);
					series_name = Lexer__word_text(series_NTMV);
				}
				return TRUE;
			}
			break;
	}
	return FALSE;
}

#line 107 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int episode_sentence_subject_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 116 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int episode_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 117 "inform7/if-module/Chapter 2/Bibliographic Data.w"
		case 0: *X = R[1];series_NTMV = R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 118 "inform7/if-module/Chapter 2/Bibliographic Data.w"
		case 1: 
{
#line 121 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadEpisode),
		"this is not the right way to specify how the story "
		"fits into a larger narrative",
		"and should take the form 'The story is episode 2 of "
		"\"Belt of Orion\", where the episode number has to be a "
		"whole number 0, 1, 2, ... and the series name has to be "
		"plain text without [substitutions].");
	*X = -1;;

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 144 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int notable_bibliographic_variables_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 193 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int BibliographicData__bibliographic_new_variable_notify(nonlocal_variable *q) {
	if (Preform__parse_nt_against_word_range(notable_bibliographic_variables_NTM, q->name, NULL, NULL)) {
		switch (most_recent_result) {
			case STORY_TITLE_BIBV: story_title_VAR = q; break;
			case STORY_AUTHOR_BIBV: story_author_VAR = q; break;
			case STORY_HEADLINE_BIBV: story_headline_VAR = q; break;
			case STORY_GENRE_BIBV: story_genre_VAR = q; break;
			case STORY_DESCRIPTION_BIBV: story_description_VAR = q; break;
			case STORY_CREATION_YEAR_BIBV: story_creation_year_VAR = q; break;
			case RELEASE_NUMBER_BIBV: story_release_number_VAR = q;
				
{
#line 222 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	semantic_version_number V = Projects__get_version(Task__project());
	if (VersionNumbers__is_null(V) == FALSE) {
		if (P_variable_initial_value == NULL) internal_error("too soon");
		int M = V.version_numbers[0];
		parse_node *save = current_sentence;
		current_sentence = NULL;
		PropertyInferences__draw_from_metadata(
			NonlocalVariables__to_subject(q), P_variable_initial_value,
				Rvalues__from_int(M, EMPTY_WORDING), INFERENCE_DRAWN_FROM_METADATA);
		current_sentence = save;
	}

}
#line 203 "inform7/if-module/Chapter 2/Bibliographic Data.w"
; break;
			case SERIAL_CODE_BIBV: story_serial_number_VAR = q;
				
{
#line 235 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	TEMPORARY_TEXT(SN)
	RTBibliographicData__write_serial_code(SN);
	parse_node *val = BibliographicData__val(SN);
	if (val) {
		parse_node *save = current_sentence;
		current_sentence = NULL;
		PropertyInferences__draw_from_metadata(
			NonlocalVariables__to_subject(q), P_variable_initial_value,
			val, INFERENCE_DRAWN_FROM_DATE);
		current_sentence = save;
	}
	DISCARD_TEXT(SN)

}
#line 205 "inform7/if-module/Chapter 2/Bibliographic Data.w"
; break;
			case PROJECT_IFID_BIBV: story_IFID_VAR = q; break;
			case STORY_LICENCE_BIBV: story_licence_VAR = q; break;
			case STORY_COPYRIGHT_BIBV: story_copyright_VAR = q; break;
			case STORY_ORIGIN_URL_BIBV: story_origin_URL_VAR = q; break;
			case STORY_RIGHTS_HISTORY_BIBV: story_rights_history_VAR = q; break;
			case INFORM_VERSION_NUMBER_BIBV: inform_version_number_VAR = q;
				
{
#line 249 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	TEMPORARY_TEXT(SN)
	WRITE_TO(SN, "10.2.0");
	parse_node *val = BibliographicData__val(SN);
	if (val) {
		parse_node *save = current_sentence;
		current_sentence = NULL;
		PropertyInferences__draw_from_metadata(
			NonlocalVariables__to_subject(q), P_variable_initial_value,
				val, INFERENCE_DRAWN_FROM_COMPILER);
		current_sentence = save;
	}
	DISCARD_TEXT(SN)

}
#line 212 "inform7/if-module/Chapter 2/Bibliographic Data.w"
; break;
			case INFORM_BUILD_CODE_BIBV: inform_build_code_VAR = q;
				
{
#line 263 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	TEMPORARY_TEXT(SN)
	WRITE_TO(SN, "6Y13");
	parse_node *val = BibliographicData__val(SN);
	if (val) {
		parse_node *save = current_sentence;
		current_sentence = NULL;
		PropertyInferences__draw_from_metadata(
			NonlocalVariables__to_subject(q), P_variable_initial_value,
				val, INFERENCE_DRAWN_FROM_COMPILER);
		current_sentence = save;
	}
	DISCARD_TEXT(SN)

}
#line 214 "inform7/if-module/Chapter 2/Bibliographic Data.w"
; break;
		}
		NonlocalVariables__make_constant(q, TRUE);
	}
	return FALSE;
}

#line 279 "inform7/if-module/Chapter 2/Bibliographic Data.w"
parse_node *BibliographicData__val(text_stream *text) {
	parse_node *val = NULL;
	TEMPORARY_TEXT(QUOTED)
	WRITE_TO(QUOTED, "\"%S\" ", text);
	wording W = Feeds__feed_text(QUOTED);
	if (Wordings__nonempty(W)) {
		Word__dequote(Wordings__first_wn(W));
		val = Rvalues__from_wording(W);
	}
	DISCARD_TEXT(QUOTED)
	return val;
}

#line 303 "inform7/if-module/Chapter 2/Bibliographic Data.w"
void BibliographicData__bibliographic_data(parse_node *PN) {
	inbuild_edition *edn = Task__edition();
	TEMPORARY_TEXT(T)
	TEMPORARY_TEXT(A)
	WRITE_TO(T, "\"%S\" ", edn->work->title);
	WRITE_TO(A, "\"%S\" ", edn->work->author_name);
	wording TW = Feeds__feed_text(T);
	wording AW = Feeds__feed_text(A);
	DISCARD_TEXT(T)
	DISCARD_TEXT(A)

	if ((story_title_VAR) && (story_author_VAR)) {
		parse_node *the_title;
		if (Preform__parse_nt_against_word_range(s_value_NTM, TW, NULL, NULL)) the_title = most_recent_result_p;
		else the_title = Specifications__new_UNKNOWN(TW);
		Assertions__PropertyKnowledge__initialise_global_variable(
			story_title_VAR, the_title);
		TextLiterals__suppress_quote_expansion(Node__get_text(the_title));

		if (Str__len(edn->work->author_name) > 0) {
			parse_node *the_author;
			if (Preform__parse_nt_against_word_range(s_value_NTM, AW, NULL, NULL)) the_author = most_recent_result_p;
			else the_author = Specifications__new_UNKNOWN(AW);
			Assertions__PropertyKnowledge__initialise_global_variable(
				story_author_VAR, the_author);
		}
	}
}

#line 338 "inform7/if-module/Chapter 2/Bibliographic Data.w"
int BibliographicData__story_author_is(text_stream *p) {
	if ((story_author_VAR) &&
		(VariableSubjects__has_initial_value_set(story_author_VAR))) {
		parse_node *spec = VariableSubjects__get_initial_value(story_author_VAR);
		Node__set_kind_of_value(spec, K_text);
		int result = FALSE;
		TEMPORARY_TEXT(TEMP)
		wording W = Node__get_text(spec);
		int w1 = Wordings__first_wn(W);
		BibliographicData__compile_bibliographic_text(TEMP, Lexer__word_text(w1), HTML_BIBTEXT_MODE);
		if (Str__eq(TEMP, p)) result = TRUE;
		DISCARD_TEXT(TEMP)
		return result;
	}
	return FALSE;
}

#line 358 "inform7/if-module/Chapter 2/Bibliographic Data.w"
void BibliographicData__fill_licence_variables(void) {
	inform_project *proj = Task__project();
	inbuild_licence *L = proj->as_copy->licence;

	text_stream *val;
	nonlocal_variable *var;

	var = story_licence_VAR;
	if (L->standard_licence) val = L->standard_licence->SPDX_id;
	else val = TL_IS_8955;
	
{
#line 386 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	if (var) {
		TEMPORARY_TEXT(val_t)
		PUT_TO(val_t, '"');
		LOOP_THROUGH_TEXT(pos, val)
			if (Str__get(pos) == '"')
				PUT_TO(val_t, '\'');
			else
				PUT_TO(val_t, Str__get(pos));
		PUT_TO(val_t, '"');
		wording TW = Feeds__feed_text(val_t);
		parse_node *constant_text = Rvalues__from_unescaped_wording(TW);
		Assertions__PropertyKnowledge__initialise_global_variable(
			var, constant_text);
		DISCARD_TEXT(val_t)
	}

}
#line 368 "inform7/if-module/Chapter 2/Bibliographic Data.w"
;

	var = story_copyright_VAR;
	val = Str__new();
	WRITE_TO(val, "%S %d", L->rights_owner, L->copyright_year);
	if (L->revision_year > L->copyright_year) WRITE_TO(val, "-%d", L->revision_year);
	
{
#line 386 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	if (var) {
		TEMPORARY_TEXT(val_t)
		PUT_TO(val_t, '"');
		LOOP_THROUGH_TEXT(pos, val)
			if (Str__get(pos) == '"')
				PUT_TO(val_t, '\'');
			else
				PUT_TO(val_t, Str__get(pos));
		PUT_TO(val_t, '"');
		wording TW = Feeds__feed_text(val_t);
		parse_node *constant_text = Rvalues__from_unescaped_wording(TW);
		Assertions__PropertyKnowledge__initialise_global_variable(
			var, constant_text);
		DISCARD_TEXT(val_t)
	}

}
#line 374 "inform7/if-module/Chapter 2/Bibliographic Data.w"
;

	var = story_origin_URL_VAR;
	val = L->origin_URL;
	
{
#line 386 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	if (var) {
		TEMPORARY_TEXT(val_t)
		PUT_TO(val_t, '"');
		LOOP_THROUGH_TEXT(pos, val)
			if (Str__get(pos) == '"')
				PUT_TO(val_t, '\'');
			else
				PUT_TO(val_t, Str__get(pos));
		PUT_TO(val_t, '"');
		wording TW = Feeds__feed_text(val_t);
		parse_node *constant_text = Rvalues__from_unescaped_wording(TW);
		Assertions__PropertyKnowledge__initialise_global_variable(
			var, constant_text);
		DISCARD_TEXT(val_t)
	}

}
#line 378 "inform7/if-module/Chapter 2/Bibliographic Data.w"
;

	var = story_rights_history_VAR;
	val = L->rights_history;
	
{
#line 386 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	if (var) {
		TEMPORARY_TEXT(val_t)
		PUT_TO(val_t, '"');
		LOOP_THROUGH_TEXT(pos, val)
			if (Str__get(pos) == '"')
				PUT_TO(val_t, '\'');
			else
				PUT_TO(val_t, Str__get(pos));
		PUT_TO(val_t, '"');
		wording TW = Feeds__feed_text(val_t);
		parse_node *constant_text = Rvalues__from_unescaped_wording(TW);
		Assertions__PropertyKnowledge__initialise_global_variable(
			var, constant_text);
		DISCARD_TEXT(val_t)
	}

}
#line 382 "inform7/if-module/Chapter 2/Bibliographic Data.w"
;
}

#line 419 "inform7/if-module/Chapter 2/Bibliographic Data.w"
text_stream *uuid_text = NULL;

#line 421 "inform7/if-module/Chapter 2/Bibliographic Data.w"
text_stream *BibliographicData__read_uuid(void) {
	static int uuid_read = FALSE;
	if (uuid_read) return uuid_text;
	uuid_read = TRUE;
	uuid_text = Str__new();
	FILE *xf = Filenames__fopen(Task__uuid_file(), "r");
	if (xf) {
		int c;
		while (((c = fgetc(xf)) != EOF) 
			&& (uuid_read++ < MAX_UUID_LENGTH-1))
			if (Characters__is_Unicode_whitespace((inchar32_t) c) == FALSE)
				PUT_TO(uuid_text, Characters__toupper((inchar32_t) c));
		fclose(xf);
	}
	text_stream *UUU = global_compilation_settings.project_UUID;
	if (Str__len(UUU) > 0) {
		if ((Str__len(uuid_text) > 0) &&
			(Str__ne(uuid_text, TL_IS_8956)) &&
			(Str__ne_insensitive(uuid_text, UUU))) {
			Problems__quote_stream(1, uuid_text);
			Problems__quote_stream(2, UUU);
			StandardProblems__handmade_warning(Task__syntax_tree(), _p_(Untestable));
			Problems__issue_problem_segment(
				"The 'uuid.txt' file for the project gives the IFID of this story "
				"as '%1', which disagrees with the explicit setting in the text, "
				"'%2'. I'm assuming you have a good reason for doing this! The "
				"source text version, '%2', will be used.");
			Problems__issue_warning_end();
		}
		Str__clear(uuid_text);
		Str__copy(uuid_text, UUU);
	}
	int bogus_characters = FALSE;
	for (int i=0; i<Str__len(uuid_text); i++) {
		inchar32_t c = Str__get_at(uuid_text, i);
		if (!((c == '-') || (Characters__isalpha(c)) || (Characters__isdigit(c))))
			bogus_characters = TRUE;
		Str__put_at(uuid_text, i, Characters__toupper(c));
	}
	if (Str__len(uuid_text) == 0) Str__copy(uuid_text, TL_IS_8957);
	if ((Str__len(uuid_text) < 8) || (Str__len(uuid_text) > 63)) {
		Problems__quote_stream(1, uuid_text);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
		Problems__issue_problem_segment(
			"The IFID must be between 8 and 63 characters long: "
			"Inform normally generates 36-character IFIDs. You gave '%1', which is "
			"outside that range of sizes.");
		Problems__issue_warning_end();
		Str__clear(uuid_text);
		Str__copy(uuid_text, TL_IS_8958);
	} else if (bogus_characters) {
		Problems__quote_stream(1, uuid_text);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
		Problems__issue_problem_segment(
			"The IFID you gave, '%1', contains characters which are not hyphens, "
			"English letters A-Z, or digits 0-9: this is not allowed.");
		Problems__issue_warning_end();
		Str__clear(uuid_text);
		Str__copy(uuid_text, TL_IS_8959);
	}
	return uuid_text;
}

#line 498 "inform7/if-module/Chapter 2/Bibliographic Data.w"
void BibliographicData__compile_bibliographic_text(OUTPUT_STREAM, inchar32_t *p, int mode) {
	if (p == NULL) return;
	if (mode == XML_BIBTEXT_MODE)
		
{
#line 515 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	int i = 0, i2 = Wide__len(p)-1, snl, wsc;
	if ((p[0] == '"') && (p[i2] == '"')) { i++; i2--; } 
	while (Characters__is_babel_whitespace(p[i])) i++; 
	while ((i2>=0) && (Characters__is_babel_whitespace(p[i2]))) i2--; 
	for (snl = FALSE, wsc = 0; i<=i2; i++) {
		switch(p[i]) {
			case ' ': case '\x0a': case '\x0d': case '\t':
				snl = FALSE;
				wsc++;
				int k = i;
				while ((p[k] == ' ') || (p[k] == '\x0a') ||
					(p[k] == '\x0d') || (p[k] == '\t')) k++;
				if ((wsc == 1) && (p[k] != NEWLINE_IN_STRING)) WRITE(" ");
				break;
			case NEWLINE_IN_STRING:
				if (snl) break;
				WRITE("<br/>");
				snl = TRUE; wsc = 1; break;
			case '[':
				if ((p[i+1] == '\'') && (p[i+2] == ']')) {
					i += 2;
					WRITE("'"); break;
				}
				int n = TranscodeText__expand_unisub(OUT, p, i);
				if (n >= 0) { i = n; break; }
				
			default:
				snl = FALSE;
				wsc = 0;
				switch(p[i]) {
					case '&': WRITE("&amp;"); break;
					case '<': WRITE("&lt;"); break;
					case '>': WRITE("&gt;"); break;
					default: PUT(p[i]); break;
				}
				break;
		}
	}
	return;

}
#line 501 "inform7/if-module/Chapter 2/Bibliographic Data.w"
;
	if (mode == TRUNCATE_BIBTEXT_MODE)
		
{
#line 647 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	int i, pos = STREAM_EXTENT(OUT), whitespace_count=0, black_chars_written = 0;
	int N = BIBLIOGRAPHIC_TEXT_TRUNCATION;
	if (p[0] == '"') p++;
	for (i=0; p[i]; i++) {
		if (STREAM_EXTENT(OUT) - pos >= N) break;
		if ((p[i] == '"') && (p[i+1] == 0)) break;
		switch(p[i]) {
			case ' ': case '\x0a': case '\x0d': case '\t': case NEWLINE_IN_STRING:
				whitespace_count++;
				if (whitespace_count == 1) PUT(' ');
				break;
			case '?': case '*':
				if ((p[i+1]) && (p[i+1] != '\"')) PUT('-');
				break;
			default: {
				inchar32_t charcode = p[i];
				charcode = Characters__make_filename_safe(charcode);
				whitespace_count = 0;
				if (charcode < 128) {
					PUT(charcode); black_chars_written++;
				}
				break;
			}
		}
	}
	if (black_chars_written == 0) WRITE("story");
	return;

}
#line 503 "inform7/if-module/Chapter 2/Bibliographic Data.w"
;
	if ((RTBibliographicData__in_bibliographic_mode()) || (mode == I6_BIBTEXT_MODE))
		
{
#line 595 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	int i, whitespace_count=0;
	if (p[0] == '"') p++;
	for (i=0; p[i]; i++) {
		if ((p[i] == '"') && (p[i+1] == 0)) break;
		switch(p[i]) {
			case ' ': case '\x0a': case '\x0d': case '\t': case NEWLINE_IN_STRING:
				whitespace_count++;
				if (whitespace_count == 1) PUT(' ');
				break;
			case '[':
				if ((p[i+1] == '\'') && (p[i+2] == ']')) {
					i += 2;
					PUT('\''); break;
				} 
			default:
				whitespace_count = 0;
				PUT(p[i]);
				break;
		}
	}
	return;

}
#line 505 "inform7/if-module/Chapter 2/Bibliographic Data.w"

	
{
#line 559 "inform7/if-module/Chapter 2/Bibliographic Data.w"
	int i, whitespace_count=0;
	if (p[0] == '"') p++;
	for (i=0; p[i]; i++) {
		if ((p[i] == '"') && (p[i+1] == 0)) break;
		switch(p[i]) {
			case ' ': case '\x0a': case '\x0d': case '\t':
				whitespace_count++;
				if (whitespace_count == 1) PUT(' ');
				break;
			case NEWLINE_IN_STRING:
				while (p[i+1] == NEWLINE_IN_STRING) i++;
				PUT('<');
				PUT('p');
				PUT('>');
				whitespace_count = 1;
				break;
			case '[':
				if ((p[i+1] == '\'') && (p[i+2] == ']')) {
					i += 2;
					PUT('\''); break;
				}
				int n = TranscodeText__expand_unisub(OUT, p, i);
				if (n >= 0) { i = n; break; }
				
			default:
				whitespace_count = 0;
				PUT(p[i]);
				break;
		}
	}
	return;

}
#line 506 "inform7/if-module/Chapter 2/Bibliographic Data.w"
;
}

#line 42 "inform7/if-module/Chapter 2/Release Instructions.w"
release_instructions *ReleaseInstructions__new_set(void) {
	release_instructions *set = CREATE(release_instructions);
	set->release_website = FALSE;
	set->website_template_leafname = U"Standard";
	set->release_interpreter = FALSE;
	set->separated_resources = FALSE;
	set->interpreter_template_leafname = NULL;
	set->release_booklet = FALSE;
	set->release_postcard = FALSE;
	set->release_cover = FALSE;
	set->cover_filename_sentence = NULL;
	set->cover_alt_text = -1;
	set->release_solution = FALSE;
	set->release_source = FALSE;
	set->release_card = FALSE;
	set->solution_public = FALSE;
	set->source_public = TRUE;
	set->card_public = FALSE;
	set->aux_files = NEW_LINKED_LIST(auxiliary_file);
	set->cover_art_format = NULL;
	set->width = 0; set->height = 0;
	for (int i=0; i<LENGTH_OF_STORY_FILE_HEADER; i++) set->existing_story_header[i] = 0;
	return set;
}

#line 70 "inform7/if-module/Chapter 2/Release Instructions.w"
release_instructions *my_instructions = NULL;

#line 72 "inform7/if-module/Chapter 2/Release Instructions.w"
void ReleaseInstructions__start(void) {
	my_instructions = ReleaseInstructions__new_set();
}

#line 92 "inform7/if-module/Chapter 2/Release Instructions.w"
void ReleaseInstructions__add_aux_file(release_instructions *rel,
	filename *name, pathname *fold, inchar32_t *desc, int payload) {
	auxiliary_file *af = CREATE(auxiliary_file);
	af->name_of_original_file = name;
	af->folder_to_release_to = fold;
	af->brief_description = Str__new();
	WRITE_TO(af->brief_description, "%w", desc);
	af->from_payload = payload;
	ADD_TO_LINKED_LIST(af, auxiliary_file, rel->aux_files);
}

#line 103 "inform7/if-module/Chapter 2/Release Instructions.w"
int release_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 135 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 0: *X = R[2];privacy_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 136 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 1: 
{
#line 158 "inform7/if-module/Chapter 2/Release Instructions.w"
	Problems__quote_wording_as_source(1, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NoSuchPublicRelease));
	Problems__issue_problem_segment(
		"I don't know how to release along with %1: the only features of "
		"a release which can be marked as public or private are the 'source "
		"text', 'solution' and 'library card'.");
	Problems__issue_problem_end();
	*X = BOOKLET_PAYLOAD;; 

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 137 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 2: *X = R[1];privacy_NTMV = NOT_APPLICABLE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 138 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 3: *X = COVER_ART_PAYLOAD;alttext_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 139 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 4: *X = COVER_ART_PAYLOAD;alttext_NTMV = -1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 140 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 5: *X = EXISTING_STORY_FILE_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 141 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 6: *X = NAMED_EXISTING_STORY_FILE_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 142 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 7: *X = AUXILIARY_FILE_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 143 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 8: *X = HIDDEN_FILE_IN_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 144 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 9: *X = HIDDEN_FILE_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 145 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 10: *X = CSS_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 146 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 11: *X = JAVASCRIPT_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 147 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 12: *X = BOOKLET_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 148 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 13: *X = POSTCARD_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 149 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 14: *X = WEBSITE_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 150 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 15: *X = SEPARATE_FIGURES_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 151 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 16: *X = SEPARATE_SOUNDS_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 152 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 17: *X = THEMED_WEBSITE_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 153 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 18: *X = INTERPRETER_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 154 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 19: *X = THEMED_INTERPRETER_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 155 "inform7/if-module/Chapter 2/Release Instructions.w"
		case 20: *X = EXTERNAL_RESOURCES_PAYLOAD;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 187 "inform7/if-module/Chapter 2/Release Instructions.w"
int privacy_indicator_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 176 "inform7/if-module/Chapter 2/Release Instructions.w"
int exposed_innards_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 186 "inform7/if-module/Chapter 2/Release Instructions.w"
int ReleaseInstructions__release_along_with_SMF(int task, parse_node *V, wording *NPs) {
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			Preform__parse_nt_against_word_range(np_articled_list_NTM, OW, NULL, NULL);
			V->next = most_recent_result_p;
			return TRUE;
		case ALLOW_IN_OPTIONS_FILE_SMFT:
			return TRUE;
		case PASS_1_SMFT:
			ReleaseInstructions__handle_release_declaration_inner(V->next);
			break;
	}
	return FALSE;
}

#line 202 "inform7/if-module/Chapter 2/Release Instructions.w"
void ReleaseInstructions__handle_release_declaration_inner(parse_node *p) {
	if (Node__get_type(p) == AND_NT) {
		ReleaseInstructions__handle_release_declaration_inner(p->down);
		ReleaseInstructions__handle_release_declaration_inner(p->down->next);
		return;
	}
	current_sentence = p;
	if (Preform__parse_nt_against_word_range(release_sentence_object_NTM, Node__get_text(p), NULL, NULL))
		
{
#line 218 "inform7/if-module/Chapter 2/Release Instructions.w"
	int payload = most_recent_result;
	switch (payload) {
		case SOLUTION_PAYLOAD:
			my_instructions->release_solution = TRUE;
			if (privacy_NTMV != NOT_APPLICABLE) my_instructions->solution_public = privacy_NTMV;
			break;
		case SOURCE_TEXT_PAYLOAD:
			my_instructions->release_source = TRUE;
			if (privacy_NTMV != NOT_APPLICABLE) my_instructions->source_public = privacy_NTMV;
			break;
		case LIBRARY_CARD_PAYLOAD:
			my_instructions->release_card = TRUE;
			if (privacy_NTMV != NOT_APPLICABLE) my_instructions->card_public = privacy_NTMV;
			break;
		case COVER_ART_PAYLOAD:
			my_instructions->release_cover = TRUE;
			my_instructions->cover_alt_text = alttext_NTMV;
			my_instructions->cover_filename_sentence = current_sentence;
			break;
		case EXISTING_STORY_FILE_PAYLOAD:
		case NAMED_EXISTING_STORY_FILE_PAYLOAD:
			if (TargetVMs__is_16_bit(Task__vm()) == FALSE) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(Untestable),
					"existing story files can only be used with the Z-machine",
					"not with the Glulx setting.");
				return;
			}
			if (payload == NAMED_EXISTING_STORY_FILE_PAYLOAD) {
				wording SW = GET_RW(release_sentence_object_NTM, 1);
				Word__dequote(Wordings__first_wn(SW));
				TEMPORARY_TEXT(leaf)
				WRITE_TO(leaf, "%N", Wordings__first_wn(SW));
				Task__set_existing_storyfile(leaf);
				DISCARD_TEXT(leaf)
			} else {
				Task__set_existing_storyfile(NULL);
			}
			break;
		case AUXILIARY_FILE_PAYLOAD: {
			wording DW = GET_RW(release_sentence_object_NTM, 1);
			wording LW = GET_RW(release_sentence_object_NTM, 2);
			Word__dequote(Wordings__first_wn(LW));
			Word__dequote(Wordings__first_wn(DW));
			TEMPORARY_TEXT(leaf)
			WRITE_TO(leaf, "%N", Wordings__first_wn(LW));
			filename *A = Filenames__in(Projects__materials_path(Task__project()), leaf);
			DISCARD_TEXT(leaf)
			ReleaseInstructions__add_aux_file(my_instructions, A,
				Task__release_path(),
				Lexer__word_text(Wordings__first_wn(DW)),
				payload);
			break;
		}
		case CSS_PAYLOAD: case JAVASCRIPT_PAYLOAD: case HIDDEN_FILE_PAYLOAD: {
			wording LW = GET_RW(release_sentence_object_NTM, 1);
			Word__dequote(Wordings__first_wn(LW));
			TEMPORARY_TEXT(leaf)
			WRITE_TO(leaf, "%N", Wordings__first_wn(LW));
			filename *A = Filenames__in(Projects__materials_path(Task__project()), leaf);
			DISCARD_TEXT(leaf)
			ReleaseInstructions__add_aux_file(my_instructions, A,
				Task__release_path(),
				U"--",
				payload);
			break;
		}
		case HIDDEN_FILE_IN_PAYLOAD: {
			wording LW = GET_RW(release_sentence_object_NTM, 1);
			wording FW = GET_RW(release_sentence_object_NTM, 2);
			Word__dequote(Wordings__first_wn(LW));
			Word__dequote(Wordings__first_wn(FW));
			TEMPORARY_TEXT(leaf)
			WRITE_TO(leaf, "%N", Wordings__first_wn(LW));
			filename *A = Filenames__in(Projects__materials_path(Task__project()), leaf);
			DISCARD_TEXT(leaf)
			TEMPORARY_TEXT(folder)
			WRITE_TO(folder, "%N", Wordings__first_wn(FW));
			pathname *P = Pathnames__down(Task__release_path(), folder);
			DISCARD_TEXT(folder)
			ReleaseInstructions__add_aux_file(my_instructions, A, P, U"--", payload);
			break;
		}
		case BOOKLET_PAYLOAD: my_instructions->release_booklet = TRUE; break;
		case POSTCARD_PAYLOAD: my_instructions->release_postcard = TRUE; break;
		case WEBSITE_PAYLOAD: my_instructions->release_website = TRUE; break;
		case THEMED_WEBSITE_PAYLOAD: {
			wording TW = GET_RW(release_sentence_object_NTM, 1);
			Word__dequote(Wordings__first_wn(TW));
			my_instructions->website_template_leafname = Lexer__word_text(Wordings__first_wn(TW));
			my_instructions->release_website = TRUE;
			break;
		}
		case INTERPRETER_PAYLOAD:
			my_instructions->release_interpreter = TRUE; my_instructions->release_website = TRUE;
			break;
		case EXTERNAL_RESOURCES_PAYLOAD:
			my_instructions->separated_resources = TRUE;
			break;
		case THEMED_INTERPRETER_PAYLOAD: {
			wording TW = GET_RW(release_sentence_object_NTM, 1);
			Word__dequote(Wordings__first_wn(TW));
			my_instructions->interpreter_template_leafname = Str__new();
			WRITE_TO(my_instructions->interpreter_template_leafname, "%W", TW);
			my_instructions->release_interpreter = TRUE; my_instructions->release_website = TRUE;
			break;
		}
		case SEPARATE_FIGURES_PAYLOAD:
			
{
#line 346 "inform7/if-module/Chapter 2/Release Instructions.w"
	Problems__quote_source(1, p);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SeparateDeprecated));
	Problems__issue_problem_segment(
		"You asked to release along with %1. "
		"The old instruction 'Release along with separate figures', and similarly "
		"'sounds', has now been withdrawn. The new way to do this is to "
		"'Release along with separated resources', which does both figures and "
		"sounds, and also provides some conveniences to interpreter tools making "
		"use of the released data.");
	Problems__issue_problem_end();

}
#line 325 "inform7/if-module/Chapter 2/Release Instructions.w"
;
			
			break;
		case SEPARATE_SOUNDS_PAYLOAD:
			
{
#line 346 "inform7/if-module/Chapter 2/Release Instructions.w"
	Problems__quote_source(1, p);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_SeparateDeprecated));
	Problems__issue_problem_segment(
		"You asked to release along with %1. "
		"The old instruction 'Release along with separate figures', and similarly "
		"'sounds', has now been withdrawn. The new way to do this is to "
		"'Release along with separated resources', which does both figures and "
		"sounds, and also provides some conveniences to interpreter tools making "
		"use of the released data.");
	Problems__issue_problem_end();

}
#line 329 "inform7/if-module/Chapter 2/Release Instructions.w"
;
			
			break;
	}

}
#line 210 "inform7/if-module/Chapter 2/Release Instructions.w"

	else
		
{
#line 335 "inform7/if-module/Chapter 2/Release Instructions.w"
	Problems__quote_source(1, p);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ReleaseAlong));
	Problems__issue_problem_segment(
		"I don't know how to release along with %1: the only forms I can "
		"accept are - 'Release along with cover art', '...a website', "
		"'the solution', 'the library card', 'the introductory booklet', "
		"'the source text', 'an existing story file' or '...a file of "
		"\"Something Useful\" called \"Something.pdf\"'.");
	Problems__issue_problem_end();

}
#line 212 "inform7/if-module/Chapter 2/Release Instructions.w"
;
}

#line 364 "inform7/if-module/Chapter 2/Release Instructions.w"
void ReleaseInstructions__write_ifiction_and_blurb(void) {
	if (Projects__stand_alone(Task__project())) return;
	release_instructions *rel = my_instructions;
	if (ReleaseInstructions__ensure_Materials(rel) == FALSE) return;
	if (ReleaseInstructions__check_cover_art(rel) == FALSE) return;
	if (Task__wraps_existing_storyfile()) {
		if (ReleaseInstructions__read_existing_header(rel) == FALSE) return;
	}
	if (problem_count == 0) {
		
{
#line 382 "inform7/if-module/Chapter 2/Release Instructions.w"
	text_stream xf_struct; text_stream *xf = &xf_struct;
	filename *F = Task__ifiction_record_file();
	if (STREAM_OPEN_TO_FILE(xf, F, UTF8_ENC) == FALSE)
		Problems__fatal_on_file("Can't open metadata file", F);
	iFiction__write_ifiction_record(xf, rel);
	STREAM_CLOSE(xf);

}
#line 373 "inform7/if-module/Chapter 2/Release Instructions.w"
;
		
{
#line 390 "inform7/if-module/Chapter 2/Release Instructions.w"
	if (LicenceDeclaration__anything_to_declare()) {
		text_stream xf_struct; text_stream *xf = &xf_struct;
		filename *F = Task__licenses_file(my_instructions->release_website);
		if (STREAM_OPEN_TO_FILE(xf, F, UTF8_ENC) == FALSE)
			Problems__fatal_on_file("Can't open metadata file", F);
		int format = PLAIN_LICENSESFORMAT;
		if (my_instructions->release_website) format = HTML_LICENSESFORMAT;
		LicenceDeclaration__describe(xf, format, FALSE);
		STREAM_CLOSE(xf);
	}

}
#line 374 "inform7/if-module/Chapter 2/Release Instructions.w"
;
		
{
#line 402 "inform7/if-module/Chapter 2/Release Instructions.w"
	filename *F = Task__blurb_file();
	text_stream xf_struct; text_stream *xf = &xf_struct;
	if (STREAM_OPEN_TO_FILE(xf, F, UTF8_ENC) == FALSE)
		Problems__fatal_on_file("Can't open blurb file", F);
	BlurbFile__write(xf, rel);
	STREAM_CLOSE(xf);

}
#line 375 "inform7/if-module/Chapter 2/Release Instructions.w"
;
		
{
#line 410 "inform7/if-module/Chapter 2/Release Instructions.w"
	filename *F = Task__manifest_file();
	text_stream xf_struct; text_stream *xf = &xf_struct;
	if (STREAM_OPEN_TO_FILE(xf, F, UTF8_ENC) == FALSE)
		Problems__fatal_on_file("Can't open manifest file", F);
	Figures__write_picture_manifest(xf, rel->release_cover, rel->cover_art_format);
	STREAM_CLOSE(xf);

}
#line 376 "inform7/if-module/Chapter 2/Release Instructions.w"
;
	}
	return;
}

#line 422 "inform7/if-module/Chapter 2/Release Instructions.w"
int ReleaseInstructions__check_cover_art(release_instructions *rel) {
	if (rel->release_cover) {
		current_sentence = rel->cover_filename_sentence;
		rel->cover_art_format = "";
		filename *cover_filename = Task__large_cover_art_file(TRUE);
		FILE *COVER_FILE = Filenames__fopen(cover_filename, "rb" );
		if (COVER_FILE) 
{
#line 441 "inform7/if-module/Chapter 2/Release Instructions.w"
	rel->cover_art_format = "jpg";
	int rv = ImageFiles__get_JPEG_dimensions(COVER_FILE, &rel->width, &rel->height);
	fclose(COVER_FILE);
	if (rv == FALSE) {
		StandardProblems__release_problem(_p_(Untestable),
			"The cover image seems not to be a JPEG despite the name",
			cover_filename);
		return FALSE;
	}

}
#line 428 "inform7/if-module/Chapter 2/Release Instructions.w"

		else {
			cover_filename = Task__large_cover_art_file(FALSE);
			COVER_FILE = Filenames__fopen(cover_filename, "rb" );
			if (COVER_FILE) 
{
#line 452 "inform7/if-module/Chapter 2/Release Instructions.w"
	rel->cover_art_format = "png";
	int rv = ImageFiles__get_PNG_dimensions(COVER_FILE, &rel->width, &rel->height);
	fclose(COVER_FILE);
	if (rv == FALSE) {
		StandardProblems__release_problem(_p_(Untestable),
			"The cover image seems not to be a PNG despite the name",
			cover_filename);
		return FALSE;
	}

}
#line 432 "inform7/if-module/Chapter 2/Release Instructions.w"

			else 
{
#line 463 "inform7/if-module/Chapter 2/Release Instructions.w"
	StandardProblems__release_problem_at_sentence(_p_(Untestable),
		"The release instructions said that there is a cover image "
		"to attach to the story file, but I was unable to find it, "
		"having looked for both 'Cover.png' and 'Cover.jpg' in the "
		"'.materials' folder for this project", cover_filename);
	return FALSE;

}
#line 433 "inform7/if-module/Chapter 2/Release Instructions.w"
;
		}
		
{
#line 471 "inform7/if-module/Chapter 2/Release Instructions.w"
	if ((rel->width < 120) || (rel->width > 1200) ||
		(rel->height < 120) || (rel->height > 1200)) {
		StandardProblems__release_problem(_p_(Untestable),
			"The height and width of the cover image, in pixels, must be "
			"between 120 and 1024 inclusive",
			cover_filename);
		return FALSE;
	}
	if ((rel->width > 2*rel->height) || (rel->height > 2*rel->width)) {
		StandardProblems__release_problem(_p_(Untestable),
			"We recommend a square cover image, but at any rate it is "
			"required to be no more rectangular than twice as wide as it "
			"is high (or vice versa)",
			cover_filename);
		return FALSE;
	}

}
#line 435 "inform7/if-module/Chapter 2/Release Instructions.w"
;
	}
	return TRUE;
}

#line 491 "inform7/if-module/Chapter 2/Release Instructions.w"
int ReleaseInstructions__read_existing_header(release_instructions *rel) {
	if (Projects__currently_releasing(Task__project()) == FALSE)
		
{
#line 514 "inform7/if-module/Chapter 2/Release Instructions.w"
	StandardProblems__unlocated_problem(Task__syntax_tree(), _p_(PM_UnreleasedRelease),
		"This is supposed to be a source text which only contains "
		"release instructions to bind up an existing story file "
		"(for instance, one produced using Inform 6). That's because "
		"the instruction 'Release along with an existing story file' "
		"is present. So the only way to build the project is to use "
		"the Release option - not, for instance, Go or Replay, because "
		"it would make no sense to translate the source text into "
		"something to play. (Of course, you can play the released "
		"story file using an interpreter such as Zoom or Windows "
		"Frotz, etc.: just not here, within Inform.)");
	return FALSE;

}
#line 493 "inform7/if-module/Chapter 2/Release Instructions.w"
;
	FILE *STORYF = Filenames__fopen(Task__existing_storyfile_file(), "rb");
	if (STORYF == NULL) {
		StandardProblems__unlocated_problem_on_file(Task__syntax_tree(),
			_p_(Untestable),
			"The instruction 'Release along with an existing story file' "
			"means that I need to bind up a story file called '%1', in "
			"the .materials folder for this project. But it doesn't seem "
			"to be there.", Task__existing_storyfile_file());
		return FALSE;
	}
	for (int i=0; i<LENGTH_OF_STORY_FILE_HEADER; i++) {
		int c = fgetc(STORYF);
		if (c == EOF) rel->existing_story_header[i] = 0;
		else rel->existing_story_header[i] = (zbyte) c;
	}
	fclose(STORYF);
	return TRUE;
}

#line 535 "inform7/if-module/Chapter 2/Release Instructions.w"
int ReleaseInstructions__ensure_Materials(release_instructions *rel) {
	
{
#line 544 "inform7/if-module/Chapter 2/Release Instructions.w"
	if (Pathnames__create_in_file_system(
		Projects__materials_path(Task__project())) == FALSE) {
		StandardProblems__release_problem_path(_p_(Untestable),
			"In order to release the story file along with other "
			"resources, I tried to create a folder alongside this "
			"Inform project, but was unable to do so. The folder "
			"was to have been called",
			Projects__materials_path(Task__project()));
		return FALSE;
	}

}
#line 536 "inform7/if-module/Chapter 2/Release Instructions.w"
;
	
{
#line 556 "inform7/if-module/Chapter 2/Release Instructions.w"
	if (Pathnames__create_in_file_system(Task__release_path()) == FALSE) {
		StandardProblems__release_problem_path(_p_(Untestable),
			"In order to release the story file along with other "
			"resources, I tried to create a folder alongside this "
			"Inform project, but was unable to do so. The folder "
			"was to have been called",
			Task__release_path());
		return FALSE;
	}
	auxiliary_file *af;
	LOOP_OVER_LINKED_LIST(af, auxiliary_file, rel->aux_files)
		if (Pathnames__create_in_file_system(af->folder_to_release_to) == FALSE) {
			StandardProblems__release_problem_path(_p_(Untestable),
				"In order to release the story file along with other "
				"resources, I tried to create a folder alongside this "
				"Inform project, but was unable to do so. The folder "
				"was to have been called",
				af->folder_to_release_to);
			return FALSE;
		}

}
#line 537 "inform7/if-module/Chapter 2/Release Instructions.w"
;
	if (rel->release_interpreter)
		
{
#line 578 "inform7/if-module/Chapter 2/Release Instructions.w"
	if (Pathnames__create_in_file_system(Task__released_interpreter_path()) == FALSE) {
		StandardProblems__release_problem_path(_p_(Untestable),
			"In order to release the story file along with an "
			"interpreter, I tried to create a folder alongside this "
			"Inform project, but was unable to do so. The folder "
			"was to have been called",
			Task__released_interpreter_path());
		return FALSE;
	}

}
#line 539 "inform7/if-module/Chapter 2/Release Instructions.w"
;
	return TRUE;
}

#line 8 "inform7/if-module/Chapter 2/The iFiction Record.w"
void iFiction__write_ifiction_record(OUTPUT_STREAM, release_instructions *rel) {
	WRITE("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
	WRITE("<ifindex version=\"1.0\" "
		"xmlns=\"http://babel.ifarchive.org/protocol/iFiction/\">\n"); INDENT;
	WRITE("<story>\n"); INDENT;
	zbyte *header = rel->existing_story_header;
	
{
#line 20 "inform7/if-module/Chapter 2/The iFiction Record.w"
	text_stream *story_format = TargetVMs__get_iFiction_format(Task__vm());

	
{
#line 35 "inform7/if-module/Chapter 2/The iFiction Record.w"
	WRITE("<identification>\n"); INDENT;
	WRITE("<ifid>%S</ifid>\n", BibliographicData__read_uuid());
	if (Task__wraps_existing_storyfile()) {
		WRITE("<ifid>ZCODE-%d-%c%c%c%c%c%c",
			header[2]*256+header[3],
			header[0x12], header[0x13], header[0x14],
			header[0x15], header[0x16], header[0x17]);
		if ((header[0x12] != '8') || (Characters__isdigit(header[0x12])))
			WRITE("-%04x", header[0x1c]*256 + header[0x1d]);
		WRITE("</ifid>\n");
	}
	WRITE("<format>%S</format>\n", story_format);
	OUTDENT; WRITE("</identification>\n");

}
#line 22 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	
{
#line 50 "inform7/if-module/Chapter 2/The iFiction Record.w"
	WRITE("<bibliographic>\n"); INDENT;
	WRITE("<title>");
	if (iFiction__write_var_to_XML(OUT, story_title_VAR) == FALSE) WRITE("Untitled");
	WRITE("</title>\n");
	WRITE("<author>");
	if (iFiction__write_var_to_XML(OUT, story_author_VAR) == FALSE) WRITE("Anonymous");
	WRITE("</author>\n");
	WRITE("<headline>");
	if (iFiction__write_var_to_XML(OUT, story_headline_VAR) == FALSE)
		WRITE("An Interactive Fiction");
	WRITE("</headline>\n");
	WRITE("<genre>");
	if (iFiction__write_var_to_XML(OUT, story_genre_VAR) == FALSE) WRITE("Fiction");
	WRITE("</genre>\n");
	WRITE("<firstpublished>");
	if (iFiction__write_var_to_XML(OUT, story_creation_year_VAR) == FALSE)
		WRITE("%d", (the_present->tm_year)+1900);
	WRITE("</firstpublished>\n");
	if (VariableSubjects__has_initial_value_set(story_description_VAR)) {
		WRITE("<description>");
		iFiction__write_var_to_XML(OUT, story_description_VAR);
		WRITE("</description>\n");
	}
	WRITE("<language>");
	Languages__write_ISO_code(OUT, Projects__get_language_of_play(Task__project()));
	WRITE("</language>\n");
	WRITE("<group>Inform</group>\n");
	if (episode_number >= 0) {
		WRITE("<seriesnumber>%d</seriesnumber>\n", episode_number);
		WRITE("<series>%w</series>\n", series_name);
	}
	OUTDENT; WRITE("</bibliographic>\n");

}
#line 23 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	if (NUMBER_CREATED(auxiliary_file) > 0)
		
{
#line 84 "inform7/if-module/Chapter 2/The iFiction Record.w"
	auxiliary_file *af;
	WRITE("<resources>\n"); INDENT;
	LOOP_OVER(af, auxiliary_file) {
		WRITE("<auxiliary>\n"); INDENT;
		WRITE("<leafname>");
		TEMPORARY_TEXT(rel)
		Filenames__to_text_relative(rel, af->name_of_original_file,
			Projects__materials_path(Task__project()));
		HTML__write_xml_safe_text(OUT, rel);
		DISCARD_TEXT(rel)
		WRITE("</leafname>\n");
		if (Str__len(af->brief_description) > 0) {
			WRITE("<description>");
			HTML__write_xml_safe_text(OUT, af->brief_description);
			WRITE("</description>\n");
		}
		OUTDENT; WRITE("</auxiliary>\n");
	}
	OUTDENT; WRITE("</resources>\n");

}
#line 25 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	if (rel->release_cover)
		
{
#line 108 "inform7/if-module/Chapter 2/The iFiction Record.w"
	WRITE("<cover>\n"); INDENT;
	WRITE("<format>%s</format>\n", rel->cover_art_format);
	WRITE("<height>%d</height>\n", rel->height);
	WRITE("<width>%d</width>\n", rel->width);
	if (rel->cover_alt_text >= 0) {
		Word__dequote(rel->cover_alt_text);
		WRITE("<description>%N</description>\n", rel->cover_alt_text);
	} else {
		WRITE("<description>%w</description>\n", Figures__description_of_cover_art());
	}
	OUTDENT; WRITE("</cover>\n");

}
#line 27 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	
{
#line 121 "inform7/if-module/Chapter 2/The iFiction Record.w"
	WRITE("<releases>\n"); INDENT;
	WRITE("<attached>\n"); INDENT;
	WRITE("<release>\n"); INDENT;
	if (Task__wraps_existing_storyfile()) 
{
#line 137 "inform7/if-module/Chapter 2/The iFiction Record.w"
	WRITE("<releasedate>%s%c%c-%c%c-%c%c</releasedate>\n",
		((Characters__isdigit(header[0x12])) &&
			(header[0x12] != '8') && (header[0x12] != '9'))?"20":"19",
		header[0x12], header[0x13], header[0x14],
		header[0x15], header[0x16], header[0x17]);
	WRITE("<version>%d</version>\n", header[2]*256+header[3]);
	if ((Characters__isdigit(header[0x3c])) &&
		((Characters__isdigit(header[0x3d])) || (header[0x3d] == '.')) &&
		(Characters__isdigit(header[0x3e])) && (Characters__isdigit(header[0x3f]))) {
		if (header[0x3d] == '.') {
			WRITE("<compiler>Inform 6</compiler>\n");
			WRITE("<compilerversion>%c%c%c%c</compilerversion>\n",
				header[0x3c], header[0x3d], header[0x3e], header[0x3f]);
		}
		else {
			WRITE("<compiler>Inform 1-5</compiler>\n");
			WRITE("<compilerversion>%c%c%c%c</compilerversion>\n",
				header[0x3c], header[0x3d], header[0x3e], header[0x3f]);
		}
	} else {
		WRITE("<compiler>ZILCH</compiler>\n");
		WRITE("<compilerversion>%d</compilerversion>\n", header[0x00]);
	}

}
#line 124 "inform7/if-module/Chapter 2/The iFiction Record.w"

	else 
{
#line 162 "inform7/if-module/Chapter 2/The iFiction Record.w"
	WRITE("<releasedate>%04d-%02d-%02d</releasedate>\n",
		(the_present->tm_year)+1900, (the_present->tm_mon)+1, the_present->tm_mday);
	if ((story_release_number_VAR != NULL) &&
		(VariableSubjects__has_initial_value_set(story_release_number_VAR))) {
		WRITE("<version>");
		iFiction__write_var_to_XML(OUT, story_release_number_VAR);
		WRITE("</version>\n");
	} else WRITE("<version>1</version>\n");
	WRITE("<compiler>Inform 7</compiler>\n");
	WRITE("<compilerversion>%B (build %B)</compilerversion>\n", FALSE, TRUE);

}
#line 125 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	OUTDENT; WRITE("</release>\n");
	OUTDENT; WRITE("</attached>\n");
	OUTDENT; WRITE("</releases>\n");

}
#line 28 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	
{
#line 174 "inform7/if-module/Chapter 2/The iFiction Record.w"
	WRITE("<colophon>\n"); INDENT;
	WRITE("<generator>Inform 7</generator>\n");
	WRITE("<generatorversion>%B (build %B)</generatorversion>\n", FALSE, TRUE);
	WRITE("<originated>20%02d-%02d-%02d</originated>\n",
		(the_present->tm_year)-100, (the_present->tm_mon)+1, the_present->tm_mday);
	OUTDENT; WRITE("</colophon>\n");

}
#line 29 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	WRITE("<%S>\n", story_format); INDENT;
	
{
#line 185 "inform7/if-module/Chapter 2/The iFiction Record.w"
	if (Task__wraps_existing_storyfile()) {
		WRITE("<serial>%c%c%c%c%c%c</serial>\n",
			header[0x12], header[0x13], header[0x14],
			header[0x15], header[0x16], header[0x17]);
		WRITE("<release>%d</release>\n", header[2]*256+header[3]);
		WRITE("<checksum>%04x</checksum>\n", header[0x1c]*256 + header[0x1d]);
		if ((Characters__isdigit(header[0x3c])) &&
			((Characters__isdigit(header[0x3d])) || (header[0x3d] == '.')) &&
			(Characters__isdigit(header[0x3e])) && (Characters__isdigit(header[0x3f]))) {
			WRITE("<compiler>Inform v%c%c%c%c</compiler>\n",
				header[0x3c], header[0x3d], header[0x3e], header[0x3f]);
		} else {
			WRITE("<compiler>Infocom ZIL</compiler>\n");
		}
	} else {
		WRITE("<serial>%02d%02d%02d</serial>\n",
			(the_present->tm_year)-100, (the_present->tm_mon)+1, the_present->tm_mday);
		if ((story_release_number_VAR != NULL) &&
			(VariableSubjects__has_initial_value_set(story_release_number_VAR))) {
			WRITE("<release>");
			iFiction__write_var_to_XML(OUT, story_release_number_VAR);
			WRITE("</release>\n");
		} else WRITE("<release>1</release>\n");
		WRITE("<compiler>Inform %B (build %B)</compiler>\n", FALSE, TRUE);
	}
	if (rel->release_cover)
		WRITE("<coverpicture>1</coverpicture>\n");

}
#line 31 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	OUTDENT; WRITE("</%S>\n", story_format);

}
#line 14 "inform7/if-module/Chapter 2/The iFiction Record.w"
;
	OUTDENT; WRITE("</story>\n");
	OUTDENT; WRITE("</ifindex>\n");
}

#line 214 "inform7/if-module/Chapter 2/The iFiction Record.w"
int iFiction__write_var_to_XML(OUTPUT_STREAM, nonlocal_variable *nlv) {
	NonlocalVariables__initial_value_as_plain_text(nlv);
	if ((nlv) && (VariableSubjects__has_initial_value_set(nlv))) {
		parse_node *val =
			NonlocalVariables__substitute_constants(
				VariableSubjects__get_initial_value(
					nlv));
		kind *K = NonlocalVariables__kind(nlv);
		if (Node__is(val, UNKNOWN_NT)) {
			if (Kinds__eq(K, K_number)) WRITE("0");
		} else {
			if (Kinds__eq(K, K_number)) {
				inter_pair N = CompileValues__constant_to_pair(val, K);
				WRITE("%d", InterValuePairs__to_number(N));
			} else {
				wording W = Node__get_text(val);
				int w1 = Wordings__first_wn(W);
				BibliographicData__compile_bibliographic_text(OUT, Lexer__word_text(w1), XML_BIBTEXT_MODE);
			}
		}
		return TRUE;
	}
	return FALSE;
}

#line 33 "inform7/if-module/Chapter 2/The Blurb File.w"
void BlurbFile__write(OUTPUT_STREAM, release_instructions *rel) {
	TEMPORARY_TEXT(TEMP)
	
{
#line 45 "inform7/if-module/Chapter 2/The Blurb File.w"
	if ((story_title_VAR != NULL) &&
		(VariableSubjects__has_initial_value_set(story_title_VAR))) {
		BlurbFile__write_var_to_text(TEMP, story_title_VAR, TRUNCATE_BIBTEXT_MODE);
		LOOP_THROUGH_TEXT(pos, TEMP) {
			inchar32_t c = Str__get(pos);
			if ((c == ':') || (c == '/') || (c == '\\') || (c == '.') ||
				(c == '*') || (c == '#'))
				Str__put(pos, '-');
		}
	} else {
		WRITE_TO(TEMP, "story");
	}
	WRITE_TO(TEMP, ".%S", TargetVMs__get_blorbed_extension(Task__vm()));

}
#line 35 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	WRITE("! Blurb file created by Inform %B (build %B)\n\n", FALSE, TRUE);
	
{
#line 60 "inform7/if-module/Chapter 2/The Blurb File.w"
	
{
#line 81 "inform7/if-module/Chapter 2/The Blurb File.w"
	WRITE("status \"%f\" \"%f\"\n",
		InstalledFiles__filename(CBLORB_REPORT_MODEL_IRES),
		Task__cblorb_report_file());

}
#line 60 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	WRITE("\n! Identification\n\n");
	
{
#line 86 "inform7/if-module/Chapter 2/The Blurb File.w"
	WRITE("project folder \"%p\"\n", Projects__path(Task__project()));
	WRITE("release to \"%p\"\n", Task__release_path());

}
#line 62 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	WRITE("\n! Blorb instructions\n\n");
	
{
#line 90 "inform7/if-module/Chapter 2/The Blurb File.w"
	WRITE("storyfile leafname \""); STREAM_COPY(OUT, TEMP); WRITE("\"\n");
	filename *F = BlurbFile__storyfile_original();
	if (F) WRITE("storyfile \"%f\" include\n", F);
	WRITE("ifiction \"%f\" include\n", Task__ifiction_record_file());

}
#line 64 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	
{
#line 100 "inform7/if-module/Chapter 2/The Blurb File.w"
	if (rel->release_cover) {
		filename *large = NULL;
		if (strcmp(rel->cover_art_format, "jpg") == 0)
			large = Task__large_cover_art_file(TRUE);
		else
			large = Task__large_cover_art_file(FALSE);
		WRITE("cover \"%f\"\n", large);
		Figures__write_cover_blurb_command(OUT, large, rel->cover_alt_text);
	} else {
		WRITE("cover \"%f\"\n",
			InstalledFiles__filename(LARGE_DEFAULT_COVER_ART_IRES));
		Figures__write_cover_blurb_command(OUT,
			InstalledFiles__filename(LARGE_DEFAULT_COVER_ART_IRES), -1);
		if (rel->release_website) {
			WRITE("release file \"%f\"\n",
				InstalledFiles__filename(LARGE_DEFAULT_COVER_ART_IRES));
			WRITE("release file \"%f\"\n",
				InstalledFiles__filename(SMALL_DEFAULT_COVER_ART_IRES));
		}
	}

}
#line 65 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	Figures__write_blurb_commands(OUT);
	Sounds__write_blurb_commands(OUT);
	InternalFiles__write_blurb_commands(OUT);
	WRITE("\n! Placeholder variables\n\n");
	
{
#line 127 "inform7/if-module/Chapter 2/The Blurb File.w"
	WRITE("placeholder [IFID] = \"%S\"\n", BibliographicData__read_uuid());

	if (VariableSubjects__has_initial_value_set(story_release_number_VAR)) {
		WRITE("placeholder [RELEASE] = \"");
		BlurbFile__write_var_to_text(OUT, story_release_number_VAR, XML_BIBTEXT_MODE);
		WRITE("\"\n");
	} else WRITE("placeholder [RELEASE] = \"1\"\n");

	if (VariableSubjects__has_initial_value_set(story_creation_year_VAR)) {
		WRITE("placeholder [YEAR] = \"");
		BlurbFile__write_var_to_text(OUT, story_creation_year_VAR, XML_BIBTEXT_MODE);
		WRITE("\"\n");
	} else WRITE("placeholder [YEAR] = \"%d\"\n", (the_present->tm_year)+1900);

	if (VariableSubjects__has_initial_value_set(story_title_VAR)) {
		NonlocalVariables__initial_value_as_plain_text(story_title_VAR);
		WRITE("placeholder [TITLE] = \"");
		BlurbFile__write_var_to_text(OUT, story_title_VAR, XML_BIBTEXT_MODE);
		WRITE("\"\n");
	} else WRITE("placeholder [TITLE] = \"Untitled\"\n");

	if (VariableSubjects__has_initial_value_set(story_author_VAR)) {
		NonlocalVariables__initial_value_as_plain_text(story_author_VAR);
		WRITE("placeholder [AUTHOR] = \"");
		BlurbFile__write_var_to_text(OUT, story_author_VAR, XML_BIBTEXT_MODE);
		WRITE("\"\n");
	} else WRITE("placeholder [AUTHOR] = \"Anonymous\"\n");

	if (VariableSubjects__has_initial_value_set(story_description_VAR)) {
		NonlocalVariables__initial_value_as_plain_text(story_description_VAR);
		WRITE("placeholder [BLURB] = \"");
		BlurbFile__write_var_to_text(OUT, story_description_VAR, XML_BIBTEXT_MODE);
		WRITE("\"\n");
	} else WRITE("placeholder [BLURB] = \"A work of interactive fiction.\"\n");

}
#line 70 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	WRITE("\n! Other material to release\n\n");
	
{
#line 163 "inform7/if-module/Chapter 2/The Blurb File.w"
	if (rel->release_source) {
		if (rel->source_public) WRITE("source public\n"); else WRITE("source\n");
	}
	if (rel->release_solution) {
		if (rel->solution_public) WRITE("solution public\n"); else WRITE("solution\n");
	}
	if (rel->release_card) {
		if (rel->card_public) WRITE("ifiction public\n"); else WRITE("ifiction\n");
	}

}
#line 72 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	
{
#line 179 "inform7/if-module/Chapter 2/The Blurb File.w"
	auxiliary_file *af;
	LOOP_OVER(af, auxiliary_file) {
		TEMPORARY_TEXT(rel)
		Pathnames__to_text_relative(rel, af->folder_to_release_to, Task__release_path());
		WRITE("auxiliary \"%f\" \"%S\" \"%S\"\n",
			af->name_of_original_file,
			(Str__len(af->brief_description) > 0)?(af->brief_description):TL_IS_8960,
			(Str__len(rel) > 0)?rel:TL_IS_8961);
		DISCARD_TEXT(rel)
	}
	if (rel->release_booklet) {
		WRITE("auxiliary \"%f\" \"Introduction to IF\" \"--\"\n",
			InstalledFiles__filename(INTRO_BOOKLET_IRES));
	}
	if (rel->release_postcard) {
		WRITE("auxiliary \"%f\" \"IF Postcard\" \"--\"\n",
			InstalledFiles__filename(INTRO_POSTCARD_IRES));
		WRITE("placeholder [OTHERCREDITS] = \"The postcard was written by Andrew Plotkin "
			"and designed by Lea Albaugh.\"\n");
	}
	if (LicenceDeclaration__anything_to_declare()) {
		WRITE("auxiliary \"%f\" \"%S\" \"--\"\n",
			Task__licenses_file(rel->release_website),
			TL_IS_8962);
	}

}
#line 73 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	int templates_declared = FALSE;
	if (rel->release_interpreter) 
{
#line 209 "inform7/if-module/Chapter 2/The Blurb File.w"
	WRITE("\n! Interpreter instructions\n\n");
	WRITE("placeholder [ENCODEDSTORYFILE] = \"");
	STREAM_COPY(OUT, TEMP);
	WRITE(".js\"\n");
	
{
#line 278 "inform7/if-module/Chapter 2/The Blurb File.w"
	if (templates_declared == FALSE) {
		inbuild_nest *N;
		linked_list *L = Projects__nest_list(Task__project());
		linked_list *declared = NEW_LINKED_LIST(text_stream);
		LOOP_OVER_LINKED_LIST(N, inbuild_nest, L) {
			inbuild_nest *M = N;
			
{
#line 300 "inform7/if-module/Chapter 2/The Blurb File.w"
	pathname *TP = TemplateManager__path_within_nest(M);
	if (Directories__exists(TP)) {
		text_stream *declaration = Str__new();
		WRITE_TO(declaration, "template path \"%p\"\n", TP);
		int already = FALSE;
		text_stream *done;
		LOOP_OVER_LINKED_LIST(done, text_stream, declared)
			if (Str__eq(done, declaration))
				already = TRUE;
		if (already == FALSE) {
			WRITE("%S", declaration);
			ADD_TO_LINKED_LIST(declaration, text_stream, declared);
		}
	}

}
#line 284 "inform7/if-module/Chapter 2/The Blurb File.w"
;
			if (Nests__get_tag(N) == MATERIALS_NEST_TAG) {
				inform_extension *E;
				LOOP_OVER_LINKED_LIST(E, inform_extension, Task__project()->extensions_included) {
					pathname *P = Extensions__materials_path(E);
					if (P) {
						M = Nests__new(P);
						
{
#line 300 "inform7/if-module/Chapter 2/The Blurb File.w"
	pathname *TP = TemplateManager__path_within_nest(M);
	if (Directories__exists(TP)) {
		text_stream *declaration = Str__new();
		WRITE_TO(declaration, "template path \"%p\"\n", TP);
		int already = FALSE;
		text_stream *done;
		LOOP_OVER_LINKED_LIST(done, text_stream, declared)
			if (Str__eq(done, declaration))
				already = TRUE;
		if (already == FALSE) {
			WRITE("%S", declaration);
			ADD_TO_LINKED_LIST(declaration, text_stream, declared);
		}
	}

}
#line 291 "inform7/if-module/Chapter 2/The Blurb File.w"
;
					}
				}
			}
		}
		templates_declared = TRUE;
	}

}
#line 213 "inform7/if-module/Chapter 2/The Blurb File.w"
;

	if (Str__len(rel->interpreter_template_leafname) == 0)
		rel->interpreter_template_leafname = TargetVMs__get_default_interpreter(Task__vm());
	text_stream *ext = TargetVMs__get_blorbed_extension(Task__vm());
	WRITE("placeholder [INTERPRETERSCRIPTS] = \" ");
	auxiliary_file *af;
	LOOP_OVER(af, auxiliary_file)
		if (af->from_payload == JAVASCRIPT_PAYLOAD) {
			TEMPORARY_TEXT(rel)
			Filenames__to_text_relative(rel, af->name_of_original_file,
				Projects__materials_path(Task__project()));
			WRITE("<script src='%S'></script>", rel);
			DISCARD_TEXT(rel)
		}
	LOOP_OVER(af, auxiliary_file)
		if (af->from_payload == CSS_PAYLOAD) {
			TEMPORARY_TEXT(rel)
			Filenames__to_text_relative(rel, af->name_of_original_file,
				Projects__materials_path(Task__project()));
			WRITE("<link rel='stylesheet' href='%S' type='text/css' media='all'></link>", rel);
			DISCARD_TEXT(rel)
		}
	WRITE("\"\n");
	WRITE("interpreter \"%S\" \"%c\"\n", rel->interpreter_template_leafname,
		Str__get_first_char(ext));

	filename *SF =
		(rel->separated_resources)?
		(BlurbFile__storyfile_original()):
		(Filenames__in(Task__release_path(), TEMP));
	if (SF) {
		WRITE("base64 \"%f\" to \"%p%c", SF, Task__released_interpreter_path(),
			FOLDER_SEPARATOR);
	}
	STREAM_COPY(OUT, TEMP);
	WRITE(".js\"\n");

	if (rel->separated_resources)
		WRITE("js resource map to \"%p%cjsresourcemap.js\"\n", Task__released_interpreter_path(),
			FOLDER_SEPARATOR);

}
#line 75 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	if (rel->separated_resources) 
{
#line 256 "inform7/if-module/Chapter 2/The Blurb File.w"
	WRITE("copy pictures to \"%p%c\"\n", Task__released_figures_path(),
		FOLDER_SEPARATOR);
	WRITE("copy sounds to \"%p%c\"\n", Task__released_sounds_path(),
		FOLDER_SEPARATOR);
	TEMPORARY_TEXT(leaf)
	WRITE_TO(leaf, "%S.resourcemap.json", TEMP);
	filename *F = Filenames__in(Task__release_path(), leaf);
	WRITE("resource map to \"%f\"\n", F);
	DISCARD_TEXT(leaf)

}
#line 76 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	if (rel->release_website) 
{
#line 267 "inform7/if-module/Chapter 2/The Blurb File.w"
	WRITE("\n! Website instructions\n\n");
	
{
#line 278 "inform7/if-module/Chapter 2/The Blurb File.w"
	if (templates_declared == FALSE) {
		inbuild_nest *N;
		linked_list *L = Projects__nest_list(Task__project());
		linked_list *declared = NEW_LINKED_LIST(text_stream);
		LOOP_OVER_LINKED_LIST(N, inbuild_nest, L) {
			inbuild_nest *M = N;
			
{
#line 300 "inform7/if-module/Chapter 2/The Blurb File.w"
	pathname *TP = TemplateManager__path_within_nest(M);
	if (Directories__exists(TP)) {
		text_stream *declaration = Str__new();
		WRITE_TO(declaration, "template path \"%p\"\n", TP);
		int already = FALSE;
		text_stream *done;
		LOOP_OVER_LINKED_LIST(done, text_stream, declared)
			if (Str__eq(done, declaration))
				already = TRUE;
		if (already == FALSE) {
			WRITE("%S", declaration);
			ADD_TO_LINKED_LIST(declaration, text_stream, declared);
		}
	}

}
#line 284 "inform7/if-module/Chapter 2/The Blurb File.w"
;
			if (Nests__get_tag(N) == MATERIALS_NEST_TAG) {
				inform_extension *E;
				LOOP_OVER_LINKED_LIST(E, inform_extension, Task__project()->extensions_included) {
					pathname *P = Extensions__materials_path(E);
					if (P) {
						M = Nests__new(P);
						
{
#line 300 "inform7/if-module/Chapter 2/The Blurb File.w"
	pathname *TP = TemplateManager__path_within_nest(M);
	if (Directories__exists(TP)) {
		text_stream *declaration = Str__new();
		WRITE_TO(declaration, "template path \"%p\"\n", TP);
		int already = FALSE;
		text_stream *done;
		LOOP_OVER_LINKED_LIST(done, text_stream, declared)
			if (Str__eq(done, declaration))
				already = TRUE;
		if (already == FALSE) {
			WRITE("%S", declaration);
			ADD_TO_LINKED_LIST(declaration, text_stream, declared);
		}
	}

}
#line 291 "inform7/if-module/Chapter 2/The Blurb File.w"
;
					}
				}
			}
		}
		templates_declared = TRUE;
	}

}
#line 268 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	if (Wide__cmp(rel->website_template_leafname, U"Classic") != 0) WRITE("css\n");
	WRITE("website \"%w\"\n", rel->website_template_leafname);

}
#line 77 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	
{
#line 321 "inform7/if-module/Chapter 2/The Blurb File.w"
	SyntaxTree__traverse_text(Task__syntax_tree(), OUT, BlurbFile__visit_to_quote);
	if (rel->release_cover == FALSE) {
		WRITE("status alternative ||Using 'Release along with cover art', to "
			"provide something more distinctive than the default artwork above");
		DocReferences__link_to(OUT, TL_IS_8963, FALSE);
		WRITE("||\n");
	}
	if (rel->release_website == FALSE) {
		WRITE("status alternative ||Using 'Release along with a website'");
		DocReferences__link_to(OUT, TL_IS_8964, FALSE);
		WRITE("||\n");
	}
	if (rel->release_interpreter == FALSE) {
		WRITE("status alternative ||Using 'Release along with an interpreter', "
			"for in-browser play on your website");
		DocReferences__link_to(OUT, TL_IS_8965, FALSE);
		WRITE("||\n");
	}
	if (NUMBER_CREATED(auxiliary_file) == 0) {
		WRITE("status alternative ||Using 'Release along with a file of "
			"\"Such-and-Such\" called \"whatever.pdf\"', perhaps to add a "
			"manual, or a welcoming note");
		DocReferences__link_to(OUT, TL_IS_8966, FALSE);
		WRITE("||\n");
	}

	if (rel->release_source == FALSE) {
		WRITE("status alternative ||Using 'Release along with the source text'");
		DocReferences__link_to(OUT, TL_IS_8967, FALSE);
		WRITE("||\n");
	}

	if (rel->release_solution == FALSE) {
		WRITE("status alternative ||Using 'Release along with a solution'");
		DocReferences__link_to(OUT, TL_IS_8968, FALSE);
		WRITE("||\n");
	}

	if (rel->release_card == FALSE) {
		WRITE("status alternative ||Using 'Release along with the library card'");
		DocReferences__link_to(OUT, TL_IS_8969, FALSE);
		WRITE("||\n");
	}

	if (rel->release_booklet == FALSE) {
		WRITE("status alternative ||Using 'Release along with the introductory booklet'");
		DocReferences__link_to(OUT, TL_IS_8970, FALSE);
		WRITE("||\n");
	}

	if (rel->release_postcard == FALSE) {
		WRITE("status alternative ||Using 'Release along with the introductory postcard'");
		DocReferences__link_to(OUT, TL_IS_8971, FALSE);
		WRITE("||\n");
	}

}
#line 78 "inform7/if-module/Chapter 2/The Blurb File.w"
;

}
#line 37 "inform7/if-module/Chapter 2/The Blurb File.w"
;
	DISCARD_TEXT(TEMP)
}

#line 378 "inform7/if-module/Chapter 2/The Blurb File.w"
filename *BlurbFile__storyfile_original(void) {
	filename *F = Task__existing_storyfile_file();
	if (F == NULL) F = Task__storyfile_file();
	return F;
}

#line 385 "inform7/if-module/Chapter 2/The Blurb File.w"
void BlurbFile__visit_to_quote(OUTPUT_STREAM, parse_node *p) {
	if ((Node__get_type(p) == SENTENCE_NT) && (p->down)) {
		special_meaning_holder *sm = Node__get_special_meaning(p->down);
		if (SpecialMeanings__is(sm, ReleaseInstructions__release_along_with_SMF)) {
			TEMPORARY_TEXT(TEMP)
			IndexUtilities__link_to(TEMP, Wordings__first_wn(Node__get_text(p)), TRUE);
			WRITE("status instruction ||");
			STREAM_COPY(OUT, TEMP);
			WRITE("||\n");
			DISCARD_TEXT(TEMP)
		}
	}
}

#line 400 "inform7/if-module/Chapter 2/The Blurb File.w"
int BlurbFile__write_var_to_text(OUTPUT_STREAM, nonlocal_variable *nlv, int mode) {
	if ((nlv) && (VariableSubjects__has_initial_value_set(nlv))) {
		parse_node *val =
			NonlocalVariables__substitute_constants(
				VariableSubjects__get_initial_value(
					nlv));
		kind *K = NonlocalVariables__kind(nlv);
		if (Node__is(val, UNKNOWN_NT)) {
			if (Kinds__eq(K, K_number)) WRITE("0");
		} else {
			if (Kinds__eq(K, K_number)) {
				inter_pair N = CompileValues__constant_to_pair(val, K);
				WRITE("%d", InterValuePairs__to_number(N));
			} else {
				wording W = Node__get_text(val);
				int w1 = Wordings__first_wn(W);
				BibliographicData__compile_bibliographic_text(OUT, Lexer__word_text(w1), mode);
			}
		}
		return TRUE;
	}
	return FALSE;
}

#line 16 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__start(void) {
	SpatialInferences__create();

#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(CREATE_INFERENCE_SUBJECTS_PLUG, Spatial__create_inference_subjects);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Spatial__new_base_kind_notify);
	PluginCalls__plug(ACT_ON_SPECIAL_NPS_PLUG, Spatial__act_on_special_NPs);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, Spatial__IF_complete_model);
	PluginCalls__plug(DEFAULT_APPEARANCE_PLUG, Spatial__default_appearance);
	PluginCalls__plug(NAME_TO_EARLY_INFS_PLUG, Spatial__name_to_early_infs);
	PluginCalls__plug(NEW_SUBJECT_NOTIFY_PLUG, Spatial__new_subject_notify);
	PluginCalls__plug(NEW_PROPERTY_NOTIFY_PLUG, Spatial__new_property_notify);
	PluginCalls__plug(PARSE_COMPOSITE_NQS_PLUG, Spatial__parse_composite_NQs);
	PluginCalls__plug(SET_KIND_NOTIFY_PLUG, Spatial__set_kind_notify);
	PluginCalls__plug(SET_SUBKIND_NOTIFY_PLUG, Spatial__set_subkind_notify);
	PluginCalls__plug(INTERVENE_IN_ASSERTION_PLUG, Spatial__intervene_in_assertion);
#pragma clang diagnostic pop
}

#line 36 "inform7/if-module/Chapter 3/Spatial Model.w"
int notable_spatial_kinds_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 59 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Preform__parse_nt_against_word_range(notable_spatial_kinds_NTM, W, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: K_room = new_base; return TRUE;
			case 1: K_thing = new_base; return TRUE;
			case 2: K_container = new_base; return TRUE;
			case 3: K_supporter = new_base; return TRUE;
			case 4: K_person = new_base; return TRUE;
			case 5: K_players_holdall = new_base; return TRUE;
		}
	}
	return FALSE;
}

#line 78 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__set_kind_notify(instance *I, kind *k) {
	kind *kw = Instances__to_kind(I);
	if ((!(Kinds__Behaviour__is_object_of_kind(kw, K_room))) &&
		(Kinds__Behaviour__is_object_of_kind(k, K_room)))
		SpatialInferences__infer_is_room(Instances__as_subject(I), CERTAIN_CE);
	return FALSE;
}

#line 90 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__set_subkind_notify(kind *sub, kind *super) {
	if ((sub == K_thing) && (super != K_object)) {
		if (problem_count == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ThingAdrift),
				"'thing' is not allowed to be a kind of anything (other than "
				"'object')",
				"because it's too fundamental to the way Inform uses rooms "
				"and things to model the physical world.");
		return TRUE;
	}
	if ((sub == K_room) && (super != K_object)) {
		if (problem_count == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_RoomAdrift),
				"'room' is not allowed to be a kind of anything (other than "
				"'object')",
				"because it's too fundamental to the way Inform uses rooms "
				"and things to model the physical world.");
		return TRUE;
	}
	if (((sub == K_container) && (super == K_supporter)) ||
		((sub == K_supporter) && (super == K_container))) {
		if (problem_count == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ContainerAdrift),
				"'container' and 'supporter' are not allowed to be kinds "
				"of each other",
				"because they're too fundamental to the way Inform models the "
				"physical world. Both are kinds of 'thing', but they are "
				"different, and no object is allowed to belong to both at once.");
		return TRUE;
	}
	return FALSE;
}

#line 126 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__object_is_a_room(instance *I) {
	if ((K_room) && (I) && (Instances__of_kind(I, K_room))) return TRUE;
	return FALSE;
}

#line 135 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__get_world_size(int *rooms, int *things) {
	instance *I;
	*rooms = 0; *things = 0;
	LOOP_OVER_INSTANCES(I, K_room) (*rooms)++;
	LOOP_OVER_INSTANCES(I, K_thing) (*things)++;
}

#line 154 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__create_inference_subjects(void) {
	infs_room =      InferenceSubjects__new_fundamental(global_constants, "room(early)");
	infs_thing =     InferenceSubjects__new_fundamental(global_constants, "thing(early)");
	infs_supporter = InferenceSubjects__new_fundamental(global_constants, "supporter(early)");
	infs_person =    InferenceSubjects__new_fundamental(global_constants, "person(early)");
	return FALSE;
}

#line 169 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__name_to_early_infs(wording W, inference_subject **infs) {
	if (Preform__parse_nt_against_word_range(notable_spatial_kinds_NTM, W, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: if (K_room == NULL) *infs = infs_room; break;
			case 1: if (K_thing == NULL) *infs = infs_thing; break;
			
			case 3: if (K_supporter == NULL) *infs = infs_supporter; break;
			case 4: if (K_person == NULL) *infs = infs_person; break;
		}
	}
	return FALSE;
}

#line 182 "inform7/if-module/Chapter 3/Spatial Model.w"
int notable_spatial_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 216 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__new_property_notify(property *prn) {
	if (Preform__parse_nt_against_word_range(notable_spatial_properties_NTM, prn->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: P_initial_appearance = prn; break;
			case 1: P_wearable = prn; break;
			case 2: P_fixed_in_place = prn; break;
			case 3: P_matching_key = prn;
				Properties__set_translation(P_matching_key, U"with_key");
				break;
		}
	}
	return FALSE;
}

#line 262 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__new_subject_notify(inference_subject *subj) {
	spatial_data *sd = CREATE(spatial_data);
	sd->progenitor = NULL; sd->progenitor_set_at = NULL;
	sd->part_flag = FALSE; sd->here_flag = FALSE;
	sd->object_tree_parent = NULL; sd->object_tree_child = NULL; sd->object_tree_sibling = NULL;
	sd->incorp_tree_child = NULL; sd->incorp_tree_sibling = NULL; sd->incorp_tree_parent = NULL;
	sd->definition_depth = 0;
	ATTACH_FEATURE_DATA_TO_SUBJECT(spatial, subj, sd);
	return FALSE;
}

#line 279 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__default_appearance(inference_subject *infs, parse_node *txt) {
	if (InferenceSubjects__is_within(infs, KindSubjects__from_kind(K_object))) {
		property *set_prn = P_description;
		if (InferenceSubjects__is_within(infs, KindSubjects__from_kind(K_thing))) {
			instance *I = InstanceSubjects__to_object_instance(infs);
			if ((I) && (Backdrops__object_is_scenery(I))) {
				inference *inf;
				KNOWLEDGE_LOOP(inf, infs, property_inf) {
					property *prn = PropertyInferences__get_property(inf);
					if (((prn) && (Inferences__get_certainty(inf) > 0)) &&
						(prn == P_description)) {
						
{
#line 308 "inform7/if-module/Chapter 3/Spatial Model.w"
	StandardProblems__object_problem(_p_(PM_SceneryDoublyDescribed),
		I,
		"is scenery, which means that it cannot sensibly have any 'initial "
		"appearance' property - being scenery, it isn't announced when the "
		"player first sees it. That means the quoted text about it has to "
		"be read as its 'description' instead, seen when the player examines "
		"it. But the source text writes out its description, too",
		"which means we have a subtle little contradiction here.");

}
#line 290 "inform7/if-module/Chapter 3/Spatial Model.w"
;
						return TRUE;
					}
				}
			} else set_prn = P_initial_appearance;
		}
		ValueProperties__assert(set_prn, infs, txt, CERTAIN_CE);
		return TRUE;
	}
	return FALSE;
}

#line 302 "inform7/if-module/Chapter 3/Spatial Model.w"
int spatial_specifying_nouns_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 327 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 0: *XP = K_thing;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 328 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 1: *XP = K_room;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 329 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 2: *XP = K_person;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 330 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 3: *XP = K_thing;quantifier_q_NTMV = for_all_quantifier;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 331 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 4: *XP = K_room;quantifier_q_NTMV = for_all_quantifier;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 332 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 5: *XP = K_person;quantifier_q_NTMV = for_all_quantifier;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 333 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 6: *XP = K_room;quantifier_q_NTMV = not_exists_quantifier;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 334 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 7: *XP = K_person;quantifier_q_NTMV = not_exists_quantifier;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 335 "inform7/if-module/Chapter 3/Spatial Model.w"
		case 8: *XP = K_person;quantifier_q_NTMV = not_exists_quantifier;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 349 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__parse_composite_NQs(wording *W, wording *DW,
	quantifier **quant, kind **some_kind) {
	if (K_thing) {
		quantifier_q_NTMV = NULL;
		if (Preform__parse_nt_against_word_range(spatial_specifying_nouns_NTM, *W, NULL, NULL)) {
			*W = Wordings__from(*W,
				Wordings__first_wn(GET_RW(spatial_specifying_nouns_NTM, 1)));
			*quant = quantifier_q_NTMV; *some_kind = most_recent_result_p;
			return TRUE;
		}
	}
	return FALSE;
}

#line 363 "inform7/if-module/Chapter 3/Spatial Model.w"
int notable_spatial_noun_phrases_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 372 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__act_on_special_NPs(parse_node *p) {
	if ((Preform__parse_nt_against_word_range(notable_spatial_noun_phrases_NTM, Node__get_text(p), NULL, NULL)) &&
		(Word__unexpectedly_upper_case(Wordings__first_wn(Node__get_text(p))) == FALSE) &&
		(K_room)) {
		Refiner__give_spec_to_noun(p, Rvalues__new_nothing_object_constant());
		Annotations__write_int(p, nowhere_ANNOT, TRUE);
		return TRUE;
	}
	return FALSE;
}

#line 386 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__intervene_in_assertion(parse_node *px, parse_node *py) {
	if (Annotations__read_int(py, nowhere_ANNOT)) {
		inference_subject *left_subject = Node__get_subject(px);
		if (left_subject) {
			if (KindSubjects__to_kind(left_subject))
				StandardProblems__subject_problem_at_sentence(_p_(PM_KindNowhere),
					left_subject,
					"seems to be said to be 'nowhere' in some way",
					"which doesn't make sense. An individual thing can be 'nowhere', "
					"but here we're talking about a whole kind, and it's not allowed "
					"to talk about general locations of a whole kind of things at once.");
			else Assert__true_about(
				Propositions__Abstract__to_put_nowhere(), left_subject, prevailing_mood);
			return TRUE;
		}
	}
	return FALSE;
}

#line 421 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__infer_presence_here(instance *I) {
	inference_subject *infs = Instances__as_subject(I);
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, infs, parentage_here_inf) {
		StandardProblems__contradiction_problem(_p_(PM_DuplicateHere),
			Inferences__where_inferred(inf),
			current_sentence,
			I,
			"can only be said to be 'here' once",
			"in a single assertion sentence. This avoids potential confusion, "
			"since 'here' can mean different things in different sentences.");
	}
	SpatialInferences__infer_parentage_here(infs, CERTAIN_CE,
		Anaphora__get_current_subject());
	SpatialInferences__infer_is_room(infs, IMPOSSIBLE_CE);
}

#line 441 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__infer_presence_nowhere(instance *I) {
	SpatialInferences__infer_is_nowhere(Instances__as_subject(I), CERTAIN_CE);
	SpatialInferences__infer_is_room(Instances__as_subject(I), IMPOSSIBLE_CE);
}

#line 451 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__IF_complete_model(int stage) {
	switch(stage) {
		case 1: Spatial__spatial_stage_I(); break;
		case 2: Spatial__spatial_stage_II(); break;
		case 3: Spatial__spatial_stage_III(); break;
		case 4: Spatial__spatial_stage_IV(); break;
		case 5: Spatial__spatial_stage_V(); break;
	}
	return FALSE;
}

#line 471 "inform7/if-module/Chapter 3/Spatial Model.w"
instance *implied_Stage_room = NULL;

#line 473 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__spatial_stage_I(void) {
	instance *I, *potential_stage_room = NULL;
	kind *potential_stage_room_kind = K_thing;
	parse_node *potential_stage_room_kind_at = NULL;
	LOOP_OVER_INSTANCES(I, K_object)
		
{
#line 548 "inform7/if-module/Chapter 3/Spatial Model.w"
	current_sentence = Instances__get_creating_sentence(I);

	kind *designers_choice = NULL;
	
{
#line 580 "inform7/if-module/Chapter 3/Spatial Model.w"
	kind *f = NULL;
	inference_subject *infs;
	for (infs = KindSubjects__from_kind(Instances__to_kind(I));
		infs; infs = InferenceSubjects__narrowest_broader_subject(infs)) {
		kind *K = KindSubjects__to_kind(infs);
		if (Kinds__Behaviour__is_subkind_of_object(K)) {
			f = K;
			if ((Kinds__eq(f, K_container)) ||
				(Kinds__eq(f, K_supporter)) ||
				(Kinds__eq(f, K_door)) ||
				(Kinds__eq(f, K_person)))
				designers_choice = f;
		}
	}
	if (designers_choice == NULL) designers_choice = f;

}
#line 551 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	if ((Preform__parse_nt_against_word_range(implied_room_name_NTM, Instances__get_name(I, FALSE), NULL, NULL)) &&
		(potential_stage_room == NULL)) {
		potential_stage_room = I;
		if (designers_choice) {
			potential_stage_room_kind = designers_choice;
			potential_stage_room_kind_at = Instances__get_kind_set_sentence(potential_stage_room);
		}
	}

	kind *geography_choice = NULL;
	inference *geography_inference = NULL;
	int geography_certainty = UNKNOWN_CE;
	
{
#line 601 "inform7/if-module/Chapter 3/Spatial Model.w"
	inference *inf;
	KNOWLEDGE_LOOP(inf, Instances__as_subject(I), contains_things_inf)
		if (Inferences__get_certainty(inf) > geography_certainty) {
			geography_choice = K_container;
			geography_certainty = Inferences__get_certainty(inf);
			geography_inference = inf;
		}
	KNOWLEDGE_LOOP(inf, Instances__as_subject(I), is_room_inf)
		if ((Inferences__get_certainty(inf) > UNKNOWN_CE) ||
			(Inferences__get_certainty(inf) > geography_certainty)) {
			geography_choice = K_room;
			geography_certainty = Inferences__get_certainty(inf);
			geography_inference = inf;
		}

}
#line 564 "inform7/if-module/Chapter 3/Spatial Model.w"
;

	if ((geography_choice) &&
		(Kinds__eq(geography_choice, designers_choice) == FALSE))
		
{
#line 624 "inform7/if-module/Chapter 3/Spatial Model.w"
	parse_node *sentence_setting_kind = Instances__get_kind_set_sentence(I);
	if ((designers_choice == NULL) ||
		((geography_certainty == CERTAIN_CE) &&
			(Kinds__Behaviour__is_object_of_kind(geography_choice, designers_choice))))
		
{
#line 635 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (I == potential_stage_room) {
		LOGIF(KIND_CHANGES, "Noting potential geography choice of kind of $O as %u\n",
			I, geography_choice);
		potential_stage_room_kind = geography_choice;
		potential_stage_room_kind_at = Inferences__where_inferred(geography_inference);
	} else {
		LOGIF(KIND_CHANGES, "Accepting geography choice of kind of $O as %u\n",
			I, geography_choice);
		Propositions__Abstract__assert_kind_of_instance(I, geography_choice);
	}

}
#line 628 "inform7/if-module/Chapter 3/Spatial Model.w"

	else if ((geography_certainty == CERTAIN_CE) &&
			(!((Kinds__eq(designers_choice, K_door)) &&
				(Kinds__eq(geography_choice, K_room)))))
		
{
#line 647 "inform7/if-module/Chapter 3/Spatial Model.w"
	LOG("Choices: designer %u, geography %u.\n", designers_choice, geography_choice);
	parse_node *decider = Instances__get_creating_sentence(I);
	if (sentence_setting_kind) decider = sentence_setting_kind;
	if (Kinds__eq(designers_choice, K_person))
		
{
#line 659 "inform7/if-module/Chapter 3/Spatial Model.w"
	StandardProblems__contradiction_problem(_p_(PM_PersonContaining),
		sentence_setting_kind,
		Inferences__where_inferred(geography_inference), I,
		"cannot contain or support things like something inanimate",
		"which is what you are implying. Instead, people must carry or wear them: "
		"so 'The briefcase is in Daphne.' is disallowed, but 'The briefcase is "
		"carried by Daphne.' is fine, or indeed 'Daphne carries the briefcase.'");

}
#line 651 "inform7/if-module/Chapter 3/Spatial Model.w"

	else if ((Kinds__eq(designers_choice, K_supporter)) &&
				(Kinds__eq(geography_choice, K_container)))
		
{
#line 671 "inform7/if-module/Chapter 3/Spatial Model.w"
	StandardProblems__contradiction_problem(_p_(PM_CantContainAndSupport),
		decider, Inferences__where_inferred(geography_inference), I,
		"cannot both contain things and support things",
		"which is what you're implying here. If you need both, the easiest way is "
		"to make it either a supporter with a container attached or vice versa. "
		"For instance: 'A desk is here. On the desk is a newspaper. An openable "
		"container called the drawer is part of the desk. In the drawer is a "
		"stapler.'");

}
#line 654 "inform7/if-module/Chapter 3/Spatial Model.w"

	else
		
{
#line 681 "inform7/if-module/Chapter 3/Spatial Model.w"
	StandardProblems__contradiction_problem(_p_(PM_BothRoomAndSupporter),
		decider,
		Inferences__where_inferred(geography_inference), I,
		"would need to have two different and incompatible kinds to make both "
		"sentences true",
		"and this is a contradiction.");

}
#line 656 "inform7/if-module/Chapter 3/Spatial Model.w"
;

}
#line 632 "inform7/if-module/Chapter 3/Spatial Model.w"
;

}
#line 568 "inform7/if-module/Chapter 3/Spatial Model.w"
;

	if ((I != potential_stage_room) &&
		(Kinds__eq(Instances__to_kind(I), K_object)))
		Propositions__Abstract__assert_kind_of_instance(I, K_thing);

}
#line 478 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	int count = 0;
	LOOP_OVER_INSTANCES(I, K_object)
		if (Spatial__object_is_a_room(I))
			count++;
	if (count == 0) 
{
#line 499 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (potential_stage_room) {
		if ((potential_stage_room_kind != K_container) &&
			(potential_stage_room_kind != K_room)) {
			current_sentence = potential_stage_room_kind_at;
			StandardProblems__object_problem_at_sentence(_p_(PM_StageNotRoomable),
				potential_stage_room,
				"is called 'Stage' and is in a story with no declared rooms, "
				"so I think it ought to be the room in which everything happens. "
				"However, that seems to be contradicted by this sentence",
				"which implies that 'Stage' definitely isn't a room.");
		} else {
			potential_stage_room_kind = K_room;
			implied_Stage_room = potential_stage_room;
		}
	} else {
		wording W = Feeds__feed_text(TL_IS_8972);
		pcalc_prop *prop = Propositions__Abstract__to_create_something(K_room, W);
		Assert__true(prop, CERTAIN_CE);
		implied_Stage_room = Instances__latest();
	}
	parsed_use_option_setting *puos =
		UseOptions__force_setting(NAMELESS_ROOM_DESCRIPTIONS_UO);
	if (puos) NewUseOptions__set(puos);

}
#line 483 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	if (potential_stage_room) {
		LOGIF(KIND_CHANGES, "Setting kind of potential implied room $O as %u\n",
			potential_stage_room, potential_stage_room_kind);
		Propositions__Abstract__assert_kind_of_instance(potential_stage_room, potential_stage_room_kind);
	}
	return FALSE;
}

#line 492 "inform7/if-module/Chapter 3/Spatial Model.w"
int implied_room_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 699 "inform7/if-module/Chapter 3/Spatial Model.w"
instance *Spatial__progenitor(instance *I) {
	if (I == NULL) return NULL;
	if (FEATURE_INACTIVE(spatial)) return NULL;
	return SPATIAL_DATA(I)->progenitor;
}

#line 705 "inform7/if-module/Chapter 3/Spatial Model.w"
parse_node *Spatial__progenitor_set_at(instance *I) {
	if (I == NULL) return NULL;
	if (FEATURE_INACTIVE(spatial)) return NULL;
	return SPATIAL_DATA(I)->progenitor_set_at;
}

#line 711 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__set_progenitor(instance *of, instance *to, inference *reason) {
	if (FEATURE_INACTIVE(spatial))
		internal_error("spatial feature inactive");
	if (to == NULL) internal_error("set progenitor of nothing");
	SPATIAL_DATA(of)->progenitor = to;
	SPATIAL_DATA(of)->progenitor_set_at =
		(reason)?Inferences__where_inferred(reason):NULL;
}

#line 723 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__void_progenitor(instance *of) {
	if (FEATURE_INACTIVE(spatial))
		internal_error("spatial feature inactive");
	SPATIAL_DATA(of)->progenitor = NULL;
	SPATIAL_DATA(of)->progenitor_set_at = NULL;
}

#line 736 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__spatial_stage_II(void) {
	
{
#line 750 "inform7/if-module/Chapter 3/Spatial Model.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		SPATIAL_DATA(I)->here_flag = FALSE;
		inference *inf;
		POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), parentage_here_inf)
			SPATIAL_DATA(I)->here_flag = TRUE;
	}

}
#line 737 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (SPATIAL_DATA(I)->here_flag == FALSE)
			
{
#line 785 "inform7/if-module/Chapter 3/Spatial Model.w"
	inference *parent_setting_inference = NULL;
	
{
#line 799 "inform7/if-module/Chapter 3/Spatial Model.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), parentage_nowhere_inf)
		
{
#line 808 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (parent_setting_inference) {
		StandardProblems__contradiction_problem(_p_(PM_DuplicateParentage),
			Inferences__where_inferred(parent_setting_inference),
			Inferences__where_inferred(inf),
			I,
			"can only be given its position once",
			"in a single assertion sentence.");
	}
	parent_setting_inference = inf;

}
#line 801 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), parentage_here_inf)
		
{
#line 808 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (parent_setting_inference) {
		StandardProblems__contradiction_problem(_p_(PM_DuplicateParentage),
			Inferences__where_inferred(parent_setting_inference),
			Inferences__where_inferred(inf),
			I,
			"can only be given its position once",
			"in a single assertion sentence.");
	}
	parent_setting_inference = inf;

}
#line 803 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), parentage_inf)
		
{
#line 808 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (parent_setting_inference) {
		StandardProblems__contradiction_problem(_p_(PM_DuplicateParentage),
			Inferences__where_inferred(parent_setting_inference),
			Inferences__where_inferred(inf),
			I,
			"can only be given its position once",
			"in a single assertion sentence.");
	}
	parent_setting_inference = inf;

}
#line 805 "inform7/if-module/Chapter 3/Spatial Model.w"
;

}
#line 786 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	if (parent_setting_inference) {
		instance *whereabouts =
			SpatialInferences__get_inferred_progenitor(parent_setting_inference);
		if (SPATIAL_DATA(I)->here_flag) 
{
#line 819 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (Spatial__object_is_a_room(whereabouts) == FALSE) whereabouts = NULL;
	if (whereabouts == NULL) whereabouts = implied_Stage_room;
	if (whereabouts == NULL) {
		parse_node *here_sentence =
			Inferences__where_inferred(parent_setting_inference);
		
{
#line 841 "inform7/if-module/Chapter 3/Spatial Model.w"
	SyntaxTree__traverse_up_to_ip(Task__syntax_tree(), here_sentence,
		Spatial__seek_room, (void **) &whereabouts);

}
#line 824 "inform7/if-module/Chapter 3/Spatial Model.w"
;
		if (whereabouts == NULL) {

			current_sentence = here_sentence;
			StandardProblems__object_problem_at_sentence(_p_(PM_NoHere),
				I,
				"was described as being 'here', and there doesn't seem to be any "
				"location being talked about at this point in the source text",
				"so there's nowhere you can call 'here'.");
		}
	}

}
#line 790 "inform7/if-module/Chapter 3/Spatial Model.w"
;
		if (whereabouts) {
			Spatial__set_progenitor(I, whereabouts, parent_setting_inference);
			LOGIF(OBJECT_TREE, "Progenitor of $O is $O\n", I, whereabouts);
		}
	}
	
{
#line 845 "inform7/if-module/Chapter 3/Spatial Model.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), part_of_inf) {
		if ((Spatial__object_is_a_room(I)) || (Map__instance_is_a_door(I))) {
			StandardProblems__object_problem(_p_(PM_RoomOrDoorAsPart),
				I,
				"was set up as being part of something else, which doors and rooms "
				"are not allowed to be",
				"because they are part of the fixed map of the world - if they were "
				"parts of something else, they might move around. (Of course, it's "
				"easy to make a door look as if it's part of something to the player - "
				"describing it as part of a wall, or bulkhead, or cottage, say - "
				"and if there really is an entrance that needs to move around - say, "
				"the hatchway on a tank - it's probably best to make it an enterable "
				"container.)");
		}
		SPATIAL_DATA(I)->part_flag = TRUE;
	}

}
#line 796 "inform7/if-module/Chapter 3/Spatial Model.w"
;

}
#line 741 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	LOOP_OVER_INSTANCES(I, K_object)
		if (SPATIAL_DATA(I)->here_flag)
			
{
#line 785 "inform7/if-module/Chapter 3/Spatial Model.w"
	inference *parent_setting_inference = NULL;
	
{
#line 799 "inform7/if-module/Chapter 3/Spatial Model.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), parentage_nowhere_inf)
		
{
#line 808 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (parent_setting_inference) {
		StandardProblems__contradiction_problem(_p_(PM_DuplicateParentage),
			Inferences__where_inferred(parent_setting_inference),
			Inferences__where_inferred(inf),
			I,
			"can only be given its position once",
			"in a single assertion sentence.");
	}
	parent_setting_inference = inf;

}
#line 801 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), parentage_here_inf)
		
{
#line 808 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (parent_setting_inference) {
		StandardProblems__contradiction_problem(_p_(PM_DuplicateParentage),
			Inferences__where_inferred(parent_setting_inference),
			Inferences__where_inferred(inf),
			I,
			"can only be given its position once",
			"in a single assertion sentence.");
	}
	parent_setting_inference = inf;

}
#line 803 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), parentage_inf)
		
{
#line 808 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (parent_setting_inference) {
		StandardProblems__contradiction_problem(_p_(PM_DuplicateParentage),
			Inferences__where_inferred(parent_setting_inference),
			Inferences__where_inferred(inf),
			I,
			"can only be given its position once",
			"in a single assertion sentence.");
	}
	parent_setting_inference = inf;

}
#line 805 "inform7/if-module/Chapter 3/Spatial Model.w"
;

}
#line 786 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	if (parent_setting_inference) {
		instance *whereabouts =
			SpatialInferences__get_inferred_progenitor(parent_setting_inference);
		if (SPATIAL_DATA(I)->here_flag) 
{
#line 819 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (Spatial__object_is_a_room(whereabouts) == FALSE) whereabouts = NULL;
	if (whereabouts == NULL) whereabouts = implied_Stage_room;
	if (whereabouts == NULL) {
		parse_node *here_sentence =
			Inferences__where_inferred(parent_setting_inference);
		
{
#line 841 "inform7/if-module/Chapter 3/Spatial Model.w"
	SyntaxTree__traverse_up_to_ip(Task__syntax_tree(), here_sentence,
		Spatial__seek_room, (void **) &whereabouts);

}
#line 824 "inform7/if-module/Chapter 3/Spatial Model.w"
;
		if (whereabouts == NULL) {

			current_sentence = here_sentence;
			StandardProblems__object_problem_at_sentence(_p_(PM_NoHere),
				I,
				"was described as being 'here', and there doesn't seem to be any "
				"location being talked about at this point in the source text",
				"so there's nowhere you can call 'here'.");
		}
	}

}
#line 790 "inform7/if-module/Chapter 3/Spatial Model.w"
;
		if (whereabouts) {
			Spatial__set_progenitor(I, whereabouts, parent_setting_inference);
			LOGIF(OBJECT_TREE, "Progenitor of $O is $O\n", I, whereabouts);
		}
	}
	
{
#line 845 "inform7/if-module/Chapter 3/Spatial Model.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), part_of_inf) {
		if ((Spatial__object_is_a_room(I)) || (Map__instance_is_a_door(I))) {
			StandardProblems__object_problem(_p_(PM_RoomOrDoorAsPart),
				I,
				"was set up as being part of something else, which doors and rooms "
				"are not allowed to be",
				"because they are part of the fixed map of the world - if they were "
				"parts of something else, they might move around. (Of course, it's "
				"easy to make a door look as if it's part of something to the player - "
				"describing it as part of a wall, or bulkhead, or cottage, say - "
				"and if there really is an entrance that needs to move around - say, "
				"the hatchway on a tank - it's probably best to make it an enterable "
				"container.)");
		}
		SPATIAL_DATA(I)->part_flag = TRUE;
	}

}
#line 796 "inform7/if-module/Chapter 3/Spatial Model.w"
;

}
#line 744 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 759 "inform7/if-module/Chapter 3/Spatial Model.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		if ((Spatial__progenitor(I)) &&
			(Instances__of_kind(I, K_thing) == FALSE) &&
			(Instances__of_kind(I, K_room) == FALSE) &&
			(Regions__object_is_a_region(I) == FALSE)) {
			Problems__quote_source(1, Instances__get_creating_sentence(I));
			Problems__quote_object(2, I);
			Problems__quote_object(3, Spatial__progenitor(I));
			Problems__quote_kind(4, Instances__to_kind(I));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonThingInModel));
			Problems__issue_problem_segment(
				"In the sentence %1, you create an object '%2' which you then seem "
				"to place in or on or as part of '%3', but the kind of '%2' is %4. "
				"Since %4 is not a kind of thing, it follows that %2 is not a thing, "
				"so it doesn't represent something physical and can't be put in spatial "
				"relationships like this. (For the same reason that you can't put "
				"'southeast', the direction, inside a kitchen cupboard.)");
			Problems__issue_problem_end();
		}
	}

}
#line 745 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	return FALSE;
}

#line 864 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__seek_room(parse_node *sent, void **v_I) {
	instance **I = (instance **) v_I;
	inference_subject *isub = Node__get_interpretation_of_subject(sent);
	instance *sub = InstanceSubjects__to_object_instance(isub);
	if (Spatial__object_is_a_room(sub)) *I = sub;
}

#line 890 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__log_object_tree(void) {
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (SPATIAL_DATA(I)->object_tree_parent == NULL)
			Spatial__log_object_tree_recursively(I, 0);
}

#line 897 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__log_object_tree_recursively(instance *I, int depth) {
	int i = depth;
	while (i>0) { LOG("  "); i--; }
	LOG("$O\n", I);
	if (SPATIAL_DATA(I)->object_tree_child)
		Spatial__log_object_tree_recursively(SPATIAL_DATA(I)->object_tree_child, depth+1);
	if (SPATIAL_DATA(I)->object_tree_sibling)
		Spatial__log_object_tree_recursively(SPATIAL_DATA(I)->object_tree_sibling, depth);
}

#line 914 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__adopt_object(instance *orphan, instance *foster) {
	LOGIF(OBJECT_TREE, "Grafting $O to be child of $O\n", orphan, foster);
	if (orphan == NULL) internal_error("orphan is null in adoption");
	if (foster == NULL) internal_error("foster is null in adoption");

	instance *former_parent = SPATIAL_DATA(orphan)->object_tree_parent;
	if (former_parent) 
{
#line 940 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (SPATIAL_DATA(former_parent)->object_tree_child == orphan) {
		SPATIAL_DATA(former_parent)->object_tree_child =
			SPATIAL_DATA(orphan)->object_tree_sibling;
	} else {
		instance *elder = SPATIAL_DATA(former_parent)->object_tree_child;
		while (elder) {
			if (SPATIAL_DATA(elder)->object_tree_sibling == orphan)
				SPATIAL_DATA(elder)->object_tree_sibling =
					SPATIAL_DATA(orphan)->object_tree_sibling;
			elder = SPATIAL_DATA(elder)->object_tree_sibling;
		}
	}
	SPATIAL_DATA(orphan)->object_tree_parent = NULL;
	SPATIAL_DATA(orphan)->object_tree_sibling = NULL;

}
#line 920 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 956 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (SPATIAL_DATA(foster)->object_tree_child == NULL) {
		SPATIAL_DATA(foster)->object_tree_child = orphan;
	} else {
		instance *elder = SPATIAL_DATA(foster)->object_tree_child;
		while (SPATIAL_DATA(elder)->object_tree_sibling)
			elder = SPATIAL_DATA(elder)->object_tree_sibling;
		SPATIAL_DATA(elder)->object_tree_sibling = orphan;
	}
	SPATIAL_DATA(orphan)->object_tree_parent = foster;

}
#line 921 "inform7/if-module/Chapter 3/Spatial Model.w"
;
}

#line 928 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__part_object(instance *orphan) {
	LOGIF(OBJECT_TREE, "Parting $O\n", orphan);
	if (orphan == NULL) internal_error("new part is null in parting");

	instance *former_parent = SPATIAL_DATA(orphan)->object_tree_parent;
	if (former_parent == NULL) internal_error("new part is without parent");

	
{
#line 940 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (SPATIAL_DATA(former_parent)->object_tree_child == orphan) {
		SPATIAL_DATA(former_parent)->object_tree_child =
			SPATIAL_DATA(orphan)->object_tree_sibling;
	} else {
		instance *elder = SPATIAL_DATA(former_parent)->object_tree_child;
		while (elder) {
			if (SPATIAL_DATA(elder)->object_tree_sibling == orphan)
				SPATIAL_DATA(elder)->object_tree_sibling =
					SPATIAL_DATA(orphan)->object_tree_sibling;
			elder = SPATIAL_DATA(elder)->object_tree_sibling;
		}
	}
	SPATIAL_DATA(orphan)->object_tree_parent = NULL;
	SPATIAL_DATA(orphan)->object_tree_sibling = NULL;

}
#line 935 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 967 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (SPATIAL_DATA(former_parent)->incorp_tree_child == NULL) {
		SPATIAL_DATA(former_parent)->incorp_tree_child = orphan;
	} else {
		instance *existing_part = SPATIAL_DATA(former_parent)->incorp_tree_child;
		while (SPATIAL_DATA(existing_part)->incorp_tree_sibling)
			existing_part = SPATIAL_DATA(existing_part)->incorp_tree_sibling;
		SPATIAL_DATA(existing_part)->incorp_tree_sibling = orphan;
	}
	SPATIAL_DATA(orphan)->incorp_tree_parent = former_parent;

}
#line 936 "inform7/if-module/Chapter 3/Spatial Model.w"
;
}

#line 981 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__encloses(instance *I1, instance *I2) {
	while (I1) {
		I1 = Spatial__progenitor(I1);
		if (I1 == I2) return TRUE;
	}
	return FALSE;
}

#line 994 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__spatial_stage_III(void) {
	int well_founded = TRUE;
	
{
#line 1011 "inform7/if-module/Chapter 3/Spatial Model.w"
	instance *I;
	int max_loop = NUMBER_CREATED(instance) + 1;
	LOOP_OVER_INSTANCES(I, K_object) {
		int k;
		instance *I2;
		for (I2 = Spatial__progenitor(I), k=0; (I2) && (k<max_loop);
			I2 = Spatial__progenitor(I2), k++) {
			if (I2 == I) {
				
{
#line 1029 "inform7/if-module/Chapter 3/Spatial Model.w"
	Problems__quote_object(1, I);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_IllFounded));
	Problems__issue_problem_segment("The %1 seems to be containing itself: ");
	instance *I3 = I;
	while (TRUE) {
		wording IW = Instances__get_name(I3, FALSE);
		parse_node *creator = Diagrams__new_UNPARSED_NOUN(IW);
		Problems__quote_object(2, I3);
		Problems__quote_source(3, creator);
		Problems__issue_problem_segment("%2 (created by %3) ");
		if (SPATIAL_DATA(I3)->part_flag) Problems__issue_problem_segment("part of ");
		else Problems__issue_problem_segment("in ");
		I3 = Spatial__progenitor(I3);
		if (I3 == I) break;
	}
	Problems__issue_problem_segment("%1... and so on. This is forbidden.");
	Problems__issue_problem_end();

}
#line 1019 "inform7/if-module/Chapter 3/Spatial Model.w"
;
				Spatial__void_progenitor(I); 
				well_founded = FALSE;
			}
		}
	}

}
#line 996 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	if (well_founded) 
{
#line 1065 "inform7/if-module/Chapter 3/Spatial Model.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		if (Spatial__progenitor(I))
			Spatial__adopt_object(I, Spatial__progenitor(I));
		if (SPATIAL_DATA(I)->part_flag)
			Spatial__part_object(I);
	}

}
#line 997 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 1079 "inform7/if-module/Chapter 3/Spatial Model.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		int portable = FALSE;
		instance *J = I;
		if (SPATIAL_DATA(I)->part_flag == FALSE)
			for (J = Spatial__progenitor(I); J; J = Spatial__progenitor(J)) {
				if (SPATIAL_DATA(J)->part_flag) break;
				if (Instances__of_kind(J, K_person)) {
					portable = TRUE;
					break;
				}
			}
		if (portable) {
			current_sentence = SPATIAL_DATA(I)->progenitor_set_at;
			EitherOrProperties__assert(
				P_fixed_in_place, Instances__as_subject(I), FALSE, CERTAIN_CE);
		}
	}

}
#line 998 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 1099 "inform7/if-module/Chapter 3/Spatial Model.w"
	
{
#line 1111 "inform7/if-module/Chapter 3/Spatial Model.w"
	if (K_room) {
		inference *inf;
		int desc_seen = FALSE;
		POSITIVE_KNOWLEDGE_LOOP(inf, KindSubjects__from_kind(K_room), property_inf)
			if (PropertyInferences__get_property(inf) == P_description)
				desc_seen = TRUE;
		if (desc_seen == FALSE) {
			TEMPORARY_TEXT(val)
			WRITE_TO(val, "\"\"");
			ValueProperties__assert(P_description, KindSubjects__from_kind(K_room),
				Rvalues__from_unescaped_wording(Feeds__feed_text(val)), LIKELY_CE);
			DISCARD_TEXT(val)
		}
	}

}
#line 1099 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 1132 "inform7/if-module/Chapter 3/Spatial Model.w"
	P_mark_as_room = EitherOrProperties__new_nameless(TL_IS_8973);
	P_mark_as_thing = EitherOrProperties__new_nameless(TL_IS_8974);
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		if (Instances__of_kind(I, K_room))
			EitherOrProperties__assert(
				P_mark_as_room, Instances__as_subject(I), TRUE, CERTAIN_CE);
		if (Instances__of_kind(I, K_thing))
			EitherOrProperties__assert(
				P_mark_as_thing, Instances__as_subject(I), TRUE, CERTAIN_CE);
	}

}
#line 1100 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 1145 "inform7/if-module/Chapter 3/Spatial Model.w"
	P_container = EitherOrProperties__new_nameless(TL_IS_8975);
	P_supporter = EitherOrProperties__new_nameless(TL_IS_8976);
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		if (Instances__of_kind(I, K_container))
			EitherOrProperties__assert(
				P_container, Instances__as_subject(I), TRUE, CERTAIN_CE);
		if (Instances__of_kind(I, K_supporter))
			EitherOrProperties__assert(
				P_supporter, Instances__as_subject(I), TRUE, CERTAIN_CE);
	}

}
#line 1101 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 1162 "inform7/if-module/Chapter 3/Spatial Model.w"
	P_component_parent =
		ValueProperties__new_nameless(TL_IS_8977, K_object);
	P_component_child =
		ValueProperties__new_nameless(TL_IS_8978, K_object);
	P_component_sibling =
		ValueProperties__new_nameless(TL_IS_8979, K_object);

	if (K_thing) {
		parse_node *nothing_constant = Rvalues__new_nothing_object_constant();
		ValueProperties__assert(P_component_parent, KindSubjects__from_kind(K_thing),
			nothing_constant, CERTAIN_CE);
		ValueProperties__assert(P_component_child, KindSubjects__from_kind(K_thing),
			nothing_constant, CERTAIN_CE);
		ValueProperties__assert(P_component_sibling, KindSubjects__from_kind(K_thing),
			nothing_constant, CERTAIN_CE);
	}

	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		instance *cp = SPATIAL_DATA(I)->incorp_tree_parent;
		if (cp) ValueProperties__assert(P_component_parent, Instances__as_subject(I),
			Rvalues__from_instance(cp), CERTAIN_CE);
		instance *cc = SPATIAL_DATA(I)->incorp_tree_child;
		if (cc) ValueProperties__assert(P_component_child, Instances__as_subject(I),
			Rvalues__from_instance(cc), CERTAIN_CE);
		instance *cs = SPATIAL_DATA(I)->incorp_tree_sibling;
		if (cs) ValueProperties__assert(P_component_sibling, Instances__as_subject(I),
			Rvalues__from_instance(cs), CERTAIN_CE);
	}

}
#line 1102 "inform7/if-module/Chapter 3/Spatial Model.w"
;

}
#line 999 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	
{
#line 1198 "inform7/if-module/Chapter 3/Spatial Model.w"
	OrderingInstances__begin();
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (SPATIAL_DATA(I)->object_tree_parent == NULL)
			Spatial__add_to_object_sequence(I, 0);

}
#line 1000 "inform7/if-module/Chapter 3/Spatial Model.w"
;
	if (Log__aspect_switched_on(OBJECT_TREE_DA)) Spatial__log_object_tree();
	return FALSE;
}

#line 1205 "inform7/if-module/Chapter 3/Spatial Model.w"
void Spatial__add_to_object_sequence(instance *I, int depth) {
	OrderingInstances__place_next(I);
	SPATIAL_DATA(I)->definition_depth = depth;

	if (SPATIAL_DATA(I)->object_tree_child)
		Spatial__add_to_object_sequence(SPATIAL_DATA(I)->object_tree_child, depth+1);
	if (SPATIAL_DATA(I)->object_tree_sibling)
		Spatial__add_to_object_sequence(SPATIAL_DATA(I)->object_tree_sibling, depth);
}

#line 1219 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__get_definition_depth(instance *I) {
	if (FEATURE_ACTIVE(spatial))
		return SPATIAL_DATA(I)->definition_depth;
	return 0;
}

#line 1231 "inform7/if-module/Chapter 3/Spatial Model.w"
int Spatial__spatial_stage_IV(void) {
	if (Task__wraps_existing_storyfile()) {
		if (implied_Stage_room) return FALSE;
		instance *I;
		LOOP_OVER_INSTANCES(I, K_object)
			if (Spatial__object_is_a_room(I)) {
				StandardProblems__unlocated_problem(Task__syntax_tree(),
					_p_(PM_RoomInIgnoredSource),
					"This is supposed to be a source text which only contains "
					"release instructions to bind up an existing story file "
					"(for instance, one produced using Inform 6). That's because "
					"the instruction 'Release along with an existing story file' "
					"is present. So the source text must not contain rooms or "
					"other game design - these would be ignored.");
				break;
			}
	}
	return FALSE;
}

#line 1256 "inform7/if-module/Chapter 3/Spatial Model.w"
instance *benchmark_room = NULL;
int Spatial__spatial_stage_V(void) {
	benchmark_room = Player__get_start_room();
	if (benchmark_room == NULL) {
		instance *R;
		LOOP_OVER_INSTANCES(R, K_room) {
			benchmark_room = R;
			break;
		}
	}
	return FALSE;
}

#line 1269 "inform7/if-module/Chapter 3/Spatial Model.w"
instance *Spatial__get_benchmark_room(void) {
	return benchmark_room;
}

#line 19 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__start(void) {
	everywhere_up_family = UnaryPredicateFamilies__new();
	METHOD_ADD(everywhere_up_family, STOCK_UPF_MTID, WherePredicates__stock_everywhere);
	METHOD_ADD(everywhere_up_family, LOG_UPF_MTID, WherePredicates__log_everywhere);
	METHOD_ADD(everywhere_up_family, TYPECHECK_UPF_MTID, WherePredicates__typecheck_everywhere);
	METHOD_ADD(everywhere_up_family, ASSERT_UPF_MTID, WherePredicates__assert_everywhere);
	METHOD_ADD(everywhere_up_family, SCHEMA_UPF_MTID, RTSpatial__schema_everywhere);

	nowhere_up_family = UnaryPredicateFamilies__new();
	METHOD_ADD(nowhere_up_family, STOCK_UPF_MTID, WherePredicates__stock_nowhere);
	METHOD_ADD(nowhere_up_family, LOG_UPF_MTID, WherePredicates__log_nowhere);
	METHOD_ADD(nowhere_up_family, TYPECHECK_UPF_MTID, WherePredicates__typecheck_nowhere);
	METHOD_ADD(nowhere_up_family, ASSERT_UPF_MTID, WherePredicates__assert_nowhere);
	METHOD_ADD(nowhere_up_family, SCHEMA_UPF_MTID, RTSpatial__schema_nowhere);

	here_up_family = UnaryPredicateFamilies__new();
	METHOD_ADD(here_up_family, STOCK_UPF_MTID, WherePredicates__stock_here);
	METHOD_ADD(here_up_family, LOG_UPF_MTID, WherePredicates__log_here);
	METHOD_ADD(here_up_family, TYPECHECK_UPF_MTID, WherePredicates__typecheck_here);
	METHOD_ADD(here_up_family, ASSERT_UPF_MTID, WherePredicates__assert_here);
	METHOD_ADD(here_up_family, SCHEMA_UPF_MTID, RTSpatial__schema_here);
}

#line 45 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
pcalc_prop *WherePredicates__everywhere_up(pcalc_term t) {
	return Atoms__unary_PREDICATE_new(everywhere_up, t);
}

#line 49 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
pcalc_prop *WherePredicates__nowhere_up(pcalc_term t) {
	return Atoms__unary_PREDICATE_new(nowhere_up, t);
}

#line 53 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
pcalc_prop *WherePredicates__here_up(pcalc_term t) {
	return Atoms__unary_PREDICATE_new(here_up, t);
}

#line 60 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__stock_everywhere(up_family *self, int n) {
	if (n == 1) everywhere_up = UnaryPredicates__new(everywhere_up_family);
}
void WherePredicates__stock_nowhere(up_family *self, int n) {
	if (n == 1) nowhere_up = UnaryPredicates__new(nowhere_up_family);
}
void WherePredicates__stock_here(up_family *self, int n) {
	if (n == 1) here_up = UnaryPredicates__new(here_up_family);
}

#line 74 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
int WherePredicates__typecheck_everywhere(up_family *self, unary_predicate *up,
	pcalc_prop *prop, variable_type_assignment *vta, tc_problem_kit *tck) {
	kind *actually_find = TypecheckPropositions__kind_of_term(&(prop->terms[0]), vta, tck);
	if (Kinds__compatible(actually_find, K_object) == NEVER_MATCH) {
		if (tck->log_to_I6_text)
			LOG("Term $0 is %u not an object\n", &(prop->terms[0]), actually_find);
		Problems__quote_kind(4, actually_find);
		StandardProblems__tcp_problem(_p_(PM_EverywhereMisapplied), tck,
			"that seems to say that a value - specifically, %4 - is everywhere. "
			"To Inform, everywhere means 'in every room', and only objects "
			"can be everywhere - in fact not even all of those, as it's a "
			"privilege reserved for backdrops. (For instance, 'The sky is a "
			"backdrop. The sky is everywhere.' is allowed.)");
		return NEVER_MATCH;
	}
	return ALWAYS_MATCH;
}

#line 92 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
int WherePredicates__typecheck_nowhere(up_family *self, unary_predicate *up,
	pcalc_prop *prop, variable_type_assignment *vta, tc_problem_kit *tck) {
	kind *actually_find = TypecheckPropositions__kind_of_term(&(prop->terms[0]), vta, tck);
	if (Kinds__compatible(actually_find, K_object) == NEVER_MATCH) {
		if (tck->log_to_I6_text)
			LOG("Term $0 is %u not an object\n", &(prop->terms[0]), actually_find);
		Problems__quote_kind(4, actually_find);
		StandardProblems__tcp_problem(_p_(PM_NowhereMisapplied), tck,
			"that seems to say that a value - specifically, %4 - is nowhere. "
			"To Inform, nowhere means 'in no room', and only things can be "
			"nowhere. (For instance, 'Godot is nowhere.' is allowed - it means "
			"Godot exists, but is not initially part of the drama.)");
		return NEVER_MATCH;
	}
	return ALWAYS_MATCH;
}

#line 113 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
int WherePredicates__typecheck_here(up_family *self, unary_predicate *up,
	pcalc_prop *prop, variable_type_assignment *vta, tc_problem_kit *tck) {
	kind *actually_find = TypecheckPropositions__kind_of_term(&(prop->terms[0]), vta, tck);
	if (Kinds__compatible(actually_find, K_object) == NEVER_MATCH) {
		if (tck->log_to_I6_text)
			LOG("Term $0 is %u not an object\n", &(prop->terms[0]), actually_find);
		Problems__quote_kind(4, actually_find);
		StandardProblems__tcp_problem(_p_(BelievedImpossible), tck,
			"that seems to say that a value - specifically, %4 - is here. "
			"To Inform, here means 'in the room we're talking about', so only "
			"objects can be 'here'.");
		return NEVER_MATCH;
	}
	return ALWAYS_MATCH;
}

#line 133 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__assert_everywhere(up_family *self, unary_predicate *up,
	int now_negated, pcalc_prop *prop) {
	if (now_negated) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_CantAssertNegatedEverywhere),
			"that seems to say that something isn't everywhere",
			"which is too vague. You must say where it is.");
		return;
	}
	inference_subject *subj = Assert__subject_of_term(prop->terms[0]);
	instance *ox = InstanceSubjects__to_object_instance(subj);
	Backdrops__infer_presence_everywhere(ox);
}

#line 152 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__assert_nowhere(up_family *self, unary_predicate *up,
	int now_negated, pcalc_prop *prop) {
	inference_subject *subj = Assert__subject_of_term(prop->terms[0]);
	instance *ox = InstanceSubjects__to_object_instance(subj);
	if (now_negated) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
			"that seems to say that something isn't nowhere",
			"which is too vague. You must say where it is.");
		return;
	}
	if (ox == NULL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
			"that seems to say that something generic is 'nowhere'",
			"which suggests it could some day have a physical location.");
		return;
	}
	Spatial__infer_presence_nowhere(ox);
}

#line 177 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__assert_here(up_family *self, unary_predicate *up,
	int now_negated, pcalc_prop *prop) {
	inference_subject *subj = Assert__subject_of_term(prop->terms[0]);
	instance *ox = InstanceSubjects__to_object_instance(subj);
	if (now_negated) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
			"that seems to say that something isn't here",
			"which is too vague. You must say where it is.");
		return;
	}
	if (ox == NULL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NonInstanceHere),
			"that seems to say that something generic is 'here'",
			"which would give it a physical location. (It would be like saying "
			"'A number is here' - well, numbers are everywhere and nowhere.)");
		return;
	}
	Spatial__infer_presence_here(ox);
}

#line 198 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__log_everywhere(up_family *self, OUTPUT_STREAM, unary_predicate *up) {
	WRITE("everywhere");
}

#line 202 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__log_nowhere(up_family *self, OUTPUT_STREAM, unary_predicate *up) {
	WRITE("nowhere");
}

#line 206 "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w"
void WherePredicates__log_here(up_family *self, OUTPUT_STREAM, unary_predicate *up) {
	WRITE("here");
}

#line 27 "inform7/if-module/Chapter 3/Spatial Relations.w"
void SpatialRelations__start(void) {
	METHOD_ADD(spatial_bp_family, STOCK_BPF_MTID, SpatialRelations__stock);
	METHOD_ADD(spatial_bp_family, TYPECHECK_BPF_MTID, SpatialRelations__typecheck);
	METHOD_ADD(spatial_bp_family, ASSERT_BPF_MTID, SpatialRelations__assert);
	METHOD_ADD(spatial_bp_family, DESCRIBE_FOR_INDEX_BPF_MTID,
		SpatialRelations__describe_for_index);
}

#line 35 "inform7/if-module/Chapter 3/Spatial Relations.w"
void SpatialRelations__stock(bp_family *self, int n) {
	if (n == 1) {
		
{
#line 54 "inform7/if-module/Chapter 3/Spatial Relations.w"
	R_containment =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(NULL, NULL, EMPTY_WORDING,
				Calculus__Schemas__new("ContainerOf(*1)")),
			BPTerms__new(NULL),
			TL_IS_8980, TL_IS_8981,
			Calculus__Schemas__new("MakeContainerOf(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, CONTAINMENT_RELATION_NAME));
	R_containment->loop_parent_optimisation_proviso = "ContainerOf";
	R_containment->loop_parent_optimisation_ranger = "TestContainmentRange";
	BinaryPredicates__set_index_details(R_containment, "container/room", "thing");
	R_support =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(infs_supporter, NULL, EMPTY_WORDING,
				Calculus__Schemas__new("SupporterOf(*1)")),
			BPTerms__new(infs_thing),
			TL_IS_8982, TL_IS_8983,
			Calculus__Schemas__new("MakeSupporterOf(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, SUPPORT_RELATION_NAME));
	R_support->loop_parent_optimisation_proviso = "SupporterOf";
	R_incorporation =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(infs_thing, NULL, EMPTY_WORDING,
				Calculus__Schemas__new("PartOf(*1)")),
			BPTerms__new(infs_thing),
			TL_IS_8984, TL_IS_8985,
			Calculus__Schemas__new("MakePart(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, INCORPORATION_RELATION_NAME));
	R_carrying =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(infs_person, NULL, EMPTY_WORDING,
				Calculus__Schemas__new("CarrierOf(*1)")),
			BPTerms__new(infs_thing),
			TL_IS_8986, TL_IS_8987,
			Calculus__Schemas__new("MakeCarrierOf(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, CARRYING_RELATION_NAME));
	R_carrying->loop_parent_optimisation_proviso = "CarrierOf";
	R_carrying->task_functions[NOW_ATOM_FALSE_TASK] =
		Calculus__Schemas__new("UncarryObject(*2,*1)");
	R_holding =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(NULL, K_object, EMPTY_WORDING,
				Calculus__Schemas__new("HolderOf(*1)")),
			BPTerms__new_full(NULL, K_object, EMPTY_WORDING, NULL),
			TL_IS_8988, TL_IS_8989,
			Calculus__Schemas__new("MakeHolderOf(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, HOLDING_RELATION_NAME));
	
	R_wearing =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(infs_person, NULL, EMPTY_WORDING,
				Calculus__Schemas__new("WearerOf(*1)")),
			BPTerms__new(infs_thing),
			TL_IS_8990, TL_IS_8991,
			Calculus__Schemas__new("WearObject(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, WEARING_RELATION_NAME));
	R_wearing->loop_parent_optimisation_proviso = "WearerOf";
	R_wearing->task_functions[NOW_ATOM_FALSE_TASK] =
		Calculus__Schemas__new("UnwearObject(*2,*1)");

	a_has_b_predicate =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(NULL, NULL, EMPTY_WORDING,
				Calculus__Schemas__new("OwnerOf(*1)")),
			BPTerms__new(NULL),
			TL_IS_8992, TL_IS_8993,
			Calculus__Schemas__new("MoveObject(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, POSSESSION_RELATION_NAME));
	a_has_b_predicate->loop_parent_optimisation_proviso = "OwnerOf";
	BinaryPredicates__set_index_details(a_has_b_predicate, "person", "thing");
	R_room_containment =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new_full(infs_room, NULL, EMPTY_WORDING,
				Calculus__Schemas__new("RoomContainerOf(*1)")),
			BPTerms__new_full(NULL, K_object, EMPTY_WORDING, NULL),
			TL_IS_8994, TL_IS_8995,
			Calculus__Schemas__new("MakeRoomContainerOf(*2,*1)"), NULL,
			PreformUtilities__wording(relation_names_NTM, ROOM_CONTAINMENT_RELATION_NAME));
	R_room_containment->loop_parent_optimisation_proviso = "LocationOf";

}
#line 37 "inform7/if-module/Chapter 3/Spatial Relations.w"
;
		
{
#line 138 "inform7/if-module/Chapter 3/Spatial Relations.w"
	R_visibility =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new(infs_thing),
			BPTerms__new(infs_thing),
			TL_IS_8996, TL_IS_8997,
			NULL, Calculus__Schemas__new("TestVisibility(*1,*2)"),
			PreformUtilities__wording(relation_names_NTM, VISIBILITY_RELATION_NAME));
	R_audibility =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new(infs_thing),
			BPTerms__new(infs_thing),
			TL_IS_8998, TL_IS_8999,
			NULL, Calculus__Schemas__new("TestAudibility(*1,*2)"),
			PreformUtilities__wording(relation_names_NTM, AUDIBILITY_RELATION_NAME));
	R_touchability =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new(infs_thing),
			BPTerms__new(infs_thing),
			TL_IS_9000, TL_IS_9001,
			NULL, Calculus__Schemas__new("TestTouchability(*1,*2)"),
			PreformUtilities__wording(relation_names_NTM, TOUCHABILITY_RELATION_NAME));
	R_concealment =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new(infs_thing),
			BPTerms__new(infs_thing),
			TL_IS_9002, TL_IS_9003,
			NULL, Calculus__Schemas__new("TestConcealment(*1,*2)"),
			PreformUtilities__wording(relation_names_NTM, CONCEALMENT_RELATION_NAME));
	R_enclosure =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new(KindSubjects__from_kind(K_object)),
			BPTerms__new(KindSubjects__from_kind(K_object)),
			TL_IS_9004, TL_IS_9005,
			NULL, Calculus__Schemas__new("IndirectlyContains(*1,*2)"),
			PreformUtilities__wording(relation_names_NTM, ENCLOSURE_RELATION_NAME));

}
#line 38 "inform7/if-module/Chapter 3/Spatial Relations.w"
;
		MapRelations__create_relations();
		Regions__create_relations();
	}
}

#line 177 "inform7/if-module/Chapter 3/Spatial Relations.w"
int SpatialRelations__typecheck(bp_family *self, binary_predicate *bp,
		pcalc_term *terms, kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	return DECLINE_TO_MATCH;
}

#line 188 "inform7/if-module/Chapter 3/Spatial Relations.w"
int SpatialRelations__assert(bp_family *self, binary_predicate *bp,
		inference_subject *infs0, parse_node *spec0,
		inference_subject *infs1, parse_node *spec1) {
	instance *I0 = InstanceSubjects__to_object_instance(infs0),
		*I1 = InstanceSubjects__to_object_instance(infs1);
	if ((I0) && (I1)) {
		if (I1 == I0) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_MiseEnAbyme),
				"this asks to put something inside itself",
				"like saying 'the bottle is in the bottle'.");
			return TRUE;
		}
		
{
#line 237 "inform7/if-module/Chapter 3/Spatial Relations.w"
	if (Backdrops__assert_relations(bp, I0, I1)) return TRUE;
	if (Regions__assert_relations(bp, I0, I1)) return TRUE;

}
#line 200 "inform7/if-module/Chapter 3/Spatial Relations.w"
;

		if (BinaryPredicates__can_be_made_true_at_runtime(bp) == FALSE)
			
{
#line 243 "inform7/if-module/Chapter 3/Spatial Relations.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_Unassertable),
		"the relationship you describe is not exact enough",
		"so that I do not know how to make this assertion come true. "
		"For instance, saying 'The Study is adjacent to the Hallway.' "
		"is not good enough because I need to know in what direction: "
		"is it east of the Hallway, perhaps, or west?");
	return TRUE;

}
#line 203 "inform7/if-module/Chapter 3/Spatial Relations.w"
;
		if ((bp == R_incorporation) && (Instances__of_kind(I0, K_room)))
			
{
#line 254 "inform7/if-module/Chapter 3/Spatial Relations.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PartOfRoom),
		"this asks to make something a part of a room",
		"when only things are allowed to have parts.");
	return TRUE;

}
#line 205 "inform7/if-module/Chapter 3/Spatial Relations.w"
;

		
{
#line 262 "inform7/if-module/Chapter 3/Spatial Relations.w"
	inference_subject *item = Instances__as_subject(I1);
	inference_subject *loc = Instances__as_subject(I0);
	SpatialInferences__infer_part_of(item,
		(bp == R_incorporation)?CERTAIN_CE:IMPOSSIBLE_CE, loc);
	if (bp == R_containment)
		SpatialInferences__infer_contains_things(loc, CERTAIN_CE);
	SpatialInferences__infer_parentage(item, CERTAIN_CE, loc);
	SpatialInferences__infer_is_room(item, IMPOSSIBLE_CE);

}
#line 207 "inform7/if-module/Chapter 3/Spatial Relations.w"
;
		if (bp == R_wearing)
			
{
#line 277 "inform7/if-module/Chapter 3/Spatial Relations.w"
	inference_subject *item = Instances__as_subject(I1);
	if (P_wearable)
		PropertyInferences__draw(item, P_wearable, NULL);
	if (P_worn == NULL) {
		P_worn = EitherOrProperties__new_nameless(TL_IS_9006);
	}
	PropertyInferences__draw(item, P_worn, NULL);

}
#line 209 "inform7/if-module/Chapter 3/Spatial Relations.w"
;
		if (bp == R_holding)
			
{
#line 294 "inform7/if-module/Chapter 3/Spatial Relations.w"
	Propositions__Abstract__assert_kind_of_instance(I0, K_person);
	Propositions__Abstract__assert_kind_of_instance(I1, K_thing);

}
#line 211 "inform7/if-module/Chapter 3/Spatial Relations.w"
;
		return TRUE;
	}
	if (I1 == NULL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UndefinedContainment),
			"this asks to put something whose identity I don't know inside something else",
			"and the reason I don't know that identity is that it isn't either a name "
			"of a room or thing, or of a constant or variable set to a room or thing.");
		return TRUE;
	}
	if (I0 == NULL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UndefinedContainment2),
			"this asks to put something inside something else whose identity I don't know",
			"and the reason I don't know that identity is that it isn't either a name "
			"of a room or thing, or of a constant or variable set to a room or thing.");
		return TRUE;
	}

	return FALSE;
}

#line 300 "inform7/if-module/Chapter 3/Spatial Relations.w"
void SpatialRelations__describe_for_index(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	WRITE("spatial");
}

#line 17 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__create(void) {
	is_room_inf = Inferences__new_family(TL_IS_9007);
	METHOD_ADD(is_room_inf, EXPLAIN_CONTRADICTION_INF_MTID,
		SpatialInferences__is_room_explain_contradiction);

	contains_things_inf = Inferences__new_family(TL_IS_9008);

	parentage_inf = Inferences__new_family(TL_IS_9009);
	METHOD_ADD(parentage_inf, LOG_DETAILS_INF_MTID, SpatialInferences__log_parentage_inf);
	METHOD_ADD(parentage_inf, COMPARE_INF_MTID, SpatialInferences__cmp_parentage_inf);
	METHOD_ADD(parentage_inf, EXPLAIN_CONTRADICTION_INF_MTID,
		SpatialInferences__parentage_explain_contradiction);

	parentage_here_inf = Inferences__new_family(TL_IS_9010);
	METHOD_ADD(parentage_here_inf, LOG_DETAILS_INF_MTID, SpatialInferences__log_parentage_here);
	METHOD_ADD(parentage_here_inf, COMPARE_INF_MTID, SpatialInferences__cmp_parentage_here);

	parentage_nowhere_inf = Inferences__new_family(TL_IS_9011);

	part_of_inf = Inferences__new_family(TL_IS_9012);
	METHOD_ADD(part_of_inf, LOG_DETAILS_INF_MTID, SpatialInferences__log_part_of);
	METHOD_ADD(part_of_inf, COMPARE_INF_MTID, SpatialInferences__cmp_part_of);
}

#line 44 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__infer_is_room(inference_subject *R, int certitude) {
	Inferences__join_inference(
		Inferences__create_inference(is_room_inf, NULL_GENERAL_POINTER, certitude), R);
}

#line 49 "inform7/if-module/Chapter 3/Spatial Inferences.w"
int SpatialInferences__is_room_explain_contradiction(inference_family *f, inference *A,
	inference *B, int similarity, inference_subject *subj) {
	StandardProblems__two_sentences_problem(_p_(PM_WhenIsARoomNotARoom),
		A->inferred_from,
		"this looks like a contradiction",
		"because apparently something would have to be both a room and not a "
		"room at the same time.");
	return TRUE;
}

#line 62 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__infer_contains_things(inference_subject *R, int certitude) {
	Inferences__join_inference(
		Inferences__create_inference(contains_things_inf,
			NULL_GENERAL_POINTER, certitude), R);
}

#line 75 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__infer_parentage(inference_subject *inner, int certitude,
	inference_subject *outer) {
	parentage_inference_data *data = CREATE(parentage_inference_data);
	data->parent = InferenceSubjects__divert(outer);
	inference *i = Inferences__create_inference(parentage_inf,
		STORE_POINTER_parentage_inference_data(data), certitude);
	Inferences__join_inference(i, inner);
}

#line 84 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__log_parentage_inf(inference_family *f, inference *inf) {
	parentage_inference_data *data = RETRIEVE_POINTER_parentage_inference_data(inf->data);
	if (data->parent) LOG(" parent:$j", data->parent);
}

#line 89 "inform7/if-module/Chapter 3/Spatial Inferences.w"
int SpatialInferences__cmp_parentage_inf(inference_family *f, inference *i1, inference *i2) {
	parentage_inference_data *data1 = RETRIEVE_POINTER_parentage_inference_data(i1->data);
	parentage_inference_data *data2 = RETRIEVE_POINTER_parentage_inference_data(i2->data);

	int c = Inferences__measure_infs(data1->parent) -
			Inferences__measure_infs(data2->parent);
	if (c > 0) return CI_DIFFER_IN_CONTENT; if (c < 0) return -CI_DIFFER_IN_CONTENT;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);
	if (c > 0) return CI_DIFFER_IN_COPY_ONLY; if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;
	return CI_IDENTICAL;
}

#line 102 "inform7/if-module/Chapter 3/Spatial Inferences.w"
int SpatialInferences__parentage_explain_contradiction(inference_family *f, inference *A,
	inference *B, int similarity, inference_subject *subj) {
	if (SpatialInferences__get_inferred_progenitor(A) !=
		SpatialInferences__get_inferred_progenitor(B)) {
		Problems__quote_source(1, Inferences__where_inferred(A));
		Problems__quote_source(2, Inferences__where_inferred(B));
		Problems__quote_subject(3, subj);
		Problems__quote_object(4, SpatialInferences__get_inferred_progenitor(A));
		Problems__quote_object(5, SpatialInferences__get_inferred_progenitor(B));
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_SpatialContradiction));
		Problems__issue_problem_segment(
			"You wrote %1, but also %2: that seems to be saying that the same "
			"object (%3) must be in two different places (%4 and %5). This "
			"looks like a contradiction. %P"
			"This sometimes happens as a result of a sentence like 'Every person "
			"carries a bag', when Inform doesn't know 'bag' as the name of any "
			"kind - so that it makes only a single thing called 'bag', and then "
			"the sentence looks as if it says everyone is carrying the same bag.");
		Problems__issue_problem_end();
		return TRUE;
	}
	return FALSE;
}

#line 134 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__infer_parentage_here(inference_subject *inner, int certitude,
	inference_subject *outer) {
	parentage_here_inference_data *data = CREATE(parentage_here_inference_data);
	data->parent = InferenceSubjects__divert(outer);
	inference *i = Inferences__create_inference(parentage_here_inf,
		STORE_POINTER_parentage_here_inference_data(data), certitude);
	Inferences__join_inference(i, inner);
}

#line 143 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__log_parentage_here(inference_family *f, inference *inf) {
	parentage_here_inference_data *data =
		RETRIEVE_POINTER_parentage_here_inference_data(inf->data);
	if (data->parent) LOG(" parent:$j", data->parent);
}

#line 149 "inform7/if-module/Chapter 3/Spatial Inferences.w"
int SpatialInferences__cmp_parentage_here(inference_family *f, inference *i1,
	inference *i2) {
	parentage_here_inference_data *data1 =
		RETRIEVE_POINTER_parentage_here_inference_data(i1->data);
	parentage_here_inference_data *data2 =
		RETRIEVE_POINTER_parentage_here_inference_data(i2->data);

	int c = Inferences__measure_infs(data1->parent) -
			Inferences__measure_infs(data2->parent);
	if (c > 0) return CI_DIFFER_IN_CONTENT; if (c < 0) return -CI_DIFFER_IN_CONTENT;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);
	if (c > 0) return CI_DIFFER_IN_COPY_ONLY; if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;
	return CI_IDENTICAL;
}

#line 168 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__infer_is_nowhere(inference_subject *R, int certitude) {
	Inferences__join_inference(Inferences__create_inference(parentage_nowhere_inf,
		NULL_GENERAL_POINTER, certitude), R);
}

#line 176 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__infer_part_of(inference_subject *inner, int certitude,
	inference_subject *outer) {
	part_of_inference_data *data = CREATE(part_of_inference_data);
	data->parent = InferenceSubjects__divert(outer);
	inference *i = Inferences__create_inference(part_of_inf,
		STORE_POINTER_part_of_inference_data(data), certitude);
	Inferences__join_inference(i, inner);
}

#line 189 "inform7/if-module/Chapter 3/Spatial Inferences.w"
void SpatialInferences__log_part_of(inference_family *f, inference *inf) {
	part_of_inference_data *data = RETRIEVE_POINTER_part_of_inference_data(inf->data);
	if (data->parent) LOG(" part-of:$j", data->parent);
}

#line 194 "inform7/if-module/Chapter 3/Spatial Inferences.w"
int SpatialInferences__cmp_part_of(inference_family *f, inference *i1, inference *i2) {
	part_of_inference_data *data1 = RETRIEVE_POINTER_part_of_inference_data(i1->data);
	part_of_inference_data *data2 = RETRIEVE_POINTER_part_of_inference_data(i2->data);

	int c = Inferences__measure_infs(data1->parent) -
			Inferences__measure_infs(data2->parent);
	if (c > 0) return CI_DIFFER_IN_CONTENT; if (c < 0) return -CI_DIFFER_IN_CONTENT;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);
	if (c > 0) return CI_DIFFER_IN_COPY_ONLY; if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;
	return CI_IDENTICAL;
}

#line 211 "inform7/if-module/Chapter 3/Spatial Inferences.w"
instance *SpatialInferences__get_inferred_progenitor(inference *inf) {
	if (inf->family == parentage_inf) {
		parentage_inference_data *data =
			RETRIEVE_POINTER_parentage_inference_data(inf->data);
		return InstanceSubjects__to_object_instance(data->parent);
	}
	if (inf->family == parentage_here_inf) {
		parentage_here_inference_data *data =
			RETRIEVE_POINTER_parentage_here_inference_data(inf->data);
		return InstanceSubjects__to_object_instance(data->parent);
	}
	if (inf->family == part_of_inf) {
		part_of_inference_data *data =
			RETRIEVE_POINTER_part_of_inference_data(inf->data);
		return InstanceSubjects__to_object_instance(data->parent);
	}
	return NULL;
}

#line 12 "inform7/if-module/Chapter 3/Persons.w"
void PL__Persons__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(COMPLETE_MODEL_PLUG, PL__Persons__IF_complete_model);
#pragma clang diagnostic pop
}

#line 19 "inform7/if-module/Chapter 3/Persons.w"
int PL__Persons__IF_complete_model(int stage) {
	if ((stage == WORLD_STAGE_III) && (K_person)) {
		property *P_animate = EitherOrProperties__new_nameless(TL_IS_9013);
		property *P_before = ValueProperties__new_nameless(TL_IS_9014, K_value);
		instance *I;
		LOOP_OVER_INSTANCES(I, K_object)
			if (Instances__of_kind(I, K_person)) {
				EitherOrProperties__assert(
					P_animate, Instances__as_subject(I), TRUE, CERTAIN_CE);
				ValueProperties__assert(P_before, Instances__as_subject(I),
					Rvalues__from_iname(Hierarchy__find(NULL_HL)), CERTAIN_CE);
			}
	}
	return FALSE;
}

#line 18 "inform7/if-module/Chapter 3/The Player.w"
void Player__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(PRODUCTION_LINE_PLUG, Player__production_line);
	PluginCalls__plug(NEW_VARIABLE_NOTIFY_PLUG, Player__new_variable_notify);
	PluginCalls__plug(VARIABLE_VALUE_NOTIFY_PLUG, Player__variable_set_warning);
	PluginCalls__plug(NEW_INSTANCE_NOTIFY_PLUG, Player__new_instance_notify);
	PluginCalls__plug(IRREGULAR_GENITIVE_IN_ASSEMBLY_PLUG, Player__irregular_genitive);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, Player__complete_model);
	PluginCalls__plug(REFINE_IMPLICIT_NOUN_PLUG, Player__refine_implicit_noun);
	PluginCalls__plug(DETECT_BODYSNATCHING_PLUG, Player__detect_bodysnatching);
#pragma clang diagnostic pop
}

#line 32 "inform7/if-module/Chapter 3/The Player.w"
int Player__production_line(int stage, int debugging,
	stopwatch_timer *sequence_timer) {
	if (stage == TABLES_CSEQ) {
		BENCH(RTPlayer__InitialSituation);
	}
	return FALSE;
}

#line 40 "inform7/if-module/Chapter 3/The Player.w"
int notable_player_variables_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 57 "inform7/if-module/Chapter 3/The Player.w"
int Player__new_variable_notify(nonlocal_variable *nlv) {
	if (Preform__parse_nt_against_word_range(notable_player_variables_NTM, nlv->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0:
				player_VAR = nlv;
				RTPlayer__player_schema(player_VAR);
				if (I_yourself) 
{
#line 132 "inform7/if-module/Chapter 3/The Player.w"
	inference_subject *subj = Instances__as_subject(I_yourself);
	InferenceSubjects__alias_to_nonlocal_variable(subj, player_VAR);
	NonlocalVariables__set_alias(player_VAR, subj);

}
#line 63 "inform7/if-module/Chapter 3/The Player.w"
;
				break;
			case 1:
				time_of_day_VAR = nlv;
				RTVariables__make_initialisable(time_of_day_VAR);
				break;
		}
	}
	return FALSE;
}

#line 74 "inform7/if-module/Chapter 3/The Player.w"
int notable_player_instances_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 94 "inform7/if-module/Chapter 3/The Player.w"
int Player__new_instance_notify(instance *inst) {
	wording IW = Instances__get_name(inst, FALSE);
	if (Preform__parse_nt_against_word_range(notable_player_instances_NTM, IW, NULL, NULL)) {
		I_yourself = inst; player_character_object = I_yourself;
		if (player_VAR) 
{
#line 132 "inform7/if-module/Chapter 3/The Player.w"
	inference_subject *subj = Instances__as_subject(I_yourself);
	InferenceSubjects__alias_to_nonlocal_variable(subj, player_VAR);
	NonlocalVariables__set_alias(player_VAR, subj);

}
#line 98 "inform7/if-module/Chapter 3/The Player.w"
;
	}
	return FALSE;
}

#line 103 "inform7/if-module/Chapter 3/The Player.w"
instance *Player__get_start_room(void) {
	return start_room;
}

#line 144 "inform7/if-module/Chapter 3/The Player.w"
int Player__variable_set_warning(nonlocal_variable *nlv, parse_node *val) {
	if (nlv == player_VAR) {
		instance *npc = Rvalues__to_object_instance(val);
		if (npc) {
			player_character_object = npc;
			return TRUE;
		}
	}
	return FALSE;
}

#line 178 "inform7/if-module/Chapter 3/The Player.w"
int Player__detect_bodysnatching(inference_subject *body, int *snatcher,
	inference_subject **counterpart) {
	if ((player_character_object == I_yourself) ||
		(player_character_object == NULL) || (I_yourself == NULL)) return FALSE;

	kind *KP = Instances__to_kind(player_character_object);
	kind *KY = Instances__to_kind(I_yourself);

	if ((Kinds__conforms_to(KP, KY)) && (Kinds__ne(KP, KY))) {
		if (body == Instances__as_subject(player_character_object)) {
			*snatcher = FALSE;
			*counterpart = Instances__as_subject(I_yourself);
			return TRUE;
		}
		if (body == Instances__as_subject(I_yourself)) {
			*snatcher = TRUE;
			*counterpart = Instances__as_subject(player_character_object);
			return TRUE;
		}
	} else {
		if (body == Instances__as_subject(player_character_object)) {
			*snatcher = TRUE;
			*counterpart = Instances__as_subject(I_yourself);
			return TRUE;
		}
		if (body == Instances__as_subject(I_yourself)) {
			*snatcher = FALSE;
			*counterpart = Instances__as_subject(player_character_object);
			return TRUE;
		}
	}
	return FALSE;
}

#line 218 "inform7/if-module/Chapter 3/The Player.w"
int Player__irregular_genitive(inference_subject *owner, text_stream *genitive,
	int *propriety) {
	if (owner == Instances__as_subject(I_yourself)) {
		WRITE_TO(genitive, "your ");
		*propriety = TRUE;
		return TRUE;
	}
	if ((player_character_object) && (I_yourself) &&
		(player_character_object != I_yourself) &&
		(owner == Instances__as_subject(player_character_object))) {
		WRITE_TO(genitive, "your ");
		*propriety = TRUE;
		return TRUE;
	}
	return FALSE;
}

#line 235 "inform7/if-module/Chapter 3/The Player.w"
int implicit_player_relationship_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 249 "inform7/if-module/Chapter 3/The Player.w"
int Player__refine_implicit_noun(parse_node *p) {
	if (Preform__parse_nt_against_word_range(implicit_player_relationship_NTM, Node__get_text(p), NULL, NULL)) {
		Refiner__give_subject_to_noun(p, Instances__as_subject(player_character_object));
		return TRUE;
	}
	return FALSE;
}

#line 270 "inform7/if-module/Chapter 3/The Player.w"
int Player__complete_model(int stage) {
	if ((stage == WORLD_STAGE_III) && (I_yourself)) {
		property *P_ssn = ValueProperties__new_nameless(TL_IS_9015, K_text);
		ValueProperties__assert(P_ssn, Instances__as_subject(I_yourself),
			Rvalues__from_unescaped_wording(Feeds__feed_text(TL_IS_9016)), CERTAIN_CE);
	}
	if (stage == WORLD_STAGE_IV) {
		
{
#line 285 "inform7/if-module/Chapter 3/The Player.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if ((Spatial__object_is_a_room(I)) && (start_room == NULL)
			&& (Projects__draws_from_source_file(Task__project(),
				Instances__get_creating_file(I))))
			start_room = I;
	LOOP_OVER_INSTANCES(I, K_object)
		if ((Spatial__object_is_a_room(I)) && (start_room == NULL))
			start_room = I;
	start_object = start_room;

}
#line 277 "inform7/if-module/Chapter 3/The Player.w"
;
		
{
#line 297 "inform7/if-module/Chapter 3/The Player.w"
	if ((start_room == NULL) && (Task__wraps_existing_storyfile() == FALSE)) {
		StandardProblems__unlocated_problem(Task__syntax_tree(), _p_(PM_NoStartRoom),
			"There doesn't seem to be any location in this story, so there's "
			"nowhere for the player to begin. This may be because I have "
			"misunderstood what was meant to be a room and what wasn't: I "
			"only know something is a room if you tell me explicitly ('The "
			"Observatory is a room') or if you imply it by giving map "
			"directions ('East of the Observatory is the Planetarium').");
		return FALSE;
	}

}
#line 278 "inform7/if-module/Chapter 3/The Player.w"
;
		
{
#line 314 "inform7/if-module/Chapter 3/The Player.w"
	if (player_character_object) {
		start_object = Spatial__progenitor(player_character_object);
		if (start_object) {
			start_room = start_object;
			while ((start_room) && (Spatial__progenitor(start_room)))
				start_room = Spatial__progenitor(start_room);
			if ((start_room) && (Spatial__object_is_a_room(start_room) == FALSE)) {
				StandardProblems__object_problem(_p_(PM_StartsOutsideRooms),
					start_object,
					"seems to be where the player is supposed to begin",
					"but (so far as I know) it is not a room, nor is it ultimately "
					"contained inside a room.");
			}
			inference *inf;
			POSITIVE_KNOWLEDGE_LOOP(inf,
				Instances__as_subject(player_character_object), part_of_inf) {
				StandardProblems__object_problem(_p_(PM_PlayerIsPart),
					start_object,
					"seems to have the player attached as a component part",
					"which is not allowed. The player can be in a room, or "
					"inside a container, or on a supporter, but can't be part "
					"of something.");
			}
		}
	}

}
#line 279 "inform7/if-module/Chapter 3/The Player.w"
;
	}
	return FALSE;
}

#line 11 "inform7/if-module/Chapter 3/Devices.w"
void PL__Devices__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, PL__Devices__new_base_kind_notify);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, PL__Devices__IF_complete_model);
#pragma clang diagnostic pop
}

#line 19 "inform7/if-module/Chapter 3/Devices.w"
int notable_device_kinds_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 27 "inform7/if-module/Chapter 3/Devices.w"
kind *K_device = NULL;
int PL__Devices__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Preform__parse_nt_against_word_range(notable_device_kinds_NTM, W, NULL, NULL)) { K_device = new_base; return TRUE; }
	return FALSE;
}

#line 33 "inform7/if-module/Chapter 3/Devices.w"
int PL__Devices__IF_complete_model(int stage) {
	if (stage == WORLD_STAGE_III) {
		property *P_switchable = EitherOrProperties__new_nameless(TL_IS_9017);

		instance *I;
		LOOP_OVER_INSTANCES(I, K_object)
			if (Instances__of_kind(I, K_device))
				EitherOrProperties__assert(
					P_switchable, Instances__as_subject(I), TRUE, CERTAIN_CE);
	}
	return FALSE;
}

#line 13 "inform7/if-module/Chapter 3/Backdrops.w"
void Backdrops__start(void) {
	Backdrops__create_inference_families();
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Backdrops__new_base_kind_notify);
	PluginCalls__plug(NEW_SUBJECT_NOTIFY_PLUG, Backdrops__new_subject_notify);
	PluginCalls__plug(NEW_PROPERTY_NOTIFY_PLUG, Backdrops__new_property_notify);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, Backdrops__complete_model);
	PluginCalls__plug(INTERVENE_IN_ASSERTION_PLUG, Backdrops__intervene_in_assertion);
#pragma clang diagnostic pop
}

#line 38 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__new_subject_notify(inference_subject *subj) {
	backdrops_data *bd = CREATE(backdrops_data);
	bd->found_in_fn_iname = NULL;
	bd->many_places = FALSE;
	ATTACH_FEATURE_DATA_TO_SUBJECT(backdrops, subj, bd);
	return FALSE;
}

#line 46 "inform7/if-module/Chapter 3/Backdrops.w"
int notable_backdrops_kinds_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 59 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Preform__parse_nt_against_word_range(notable_backdrops_kinds_NTM, W, NULL, NULL)) { K_backdrop = new_base; return TRUE; }
	return FALSE;
}

#line 64 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__object_is_a_backdrop(instance *I) {
	if ((K_backdrop) && (I) && (Instances__of_kind(I, K_backdrop))) return TRUE;
	return FALSE;
}

#line 69 "inform7/if-module/Chapter 3/Backdrops.w"
int notable_backdrops_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 79 "inform7/if-module/Chapter 3/Backdrops.w"
property *P_scenery = NULL; 
int Backdrops__new_property_notify(property *prn) {
	if (Preform__parse_nt_against_word_range(notable_backdrops_properties_NTM, prn->name, NULL, NULL))
		P_scenery = prn;
	return FALSE;
}

#line 86 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__object_is_scenery(instance *I) {
	if (PropertyInferences__either_or_state(Instances__as_subject(I), P_scenery) > 0)
		return TRUE;
	return FALSE;
}

#line 102 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__assert_relations(binary_predicate *relation,
	instance *I0, instance *I1) {

	if ((Instances__of_kind(I1, K_backdrop)) &&
		((relation == R_incorporation) ||
			(relation == R_containment) ||
			(relation == R_regional_containment))) {
		inference_subject *bd = Instances__as_subject(I1);
		inference_subject *loc = Instances__as_subject(I0);
		SpatialInferences__infer_part_of(bd, IMPOSSIBLE_CE, loc);
		SpatialInferences__infer_is_room(bd, IMPOSSIBLE_CE);
		inference *i = Backdrops__new_found_in_inference(loc, CERTAIN_CE);
		Inferences__join_inference(i, bd);
		return TRUE;
	}

	return FALSE;
}

#line 121 "inform7/if-module/Chapter 3/Backdrops.w"
int notable_backdrops_noun_phrases_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 130 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__intervene_in_assertion(parse_node *px, parse_node *py) {
	if ((Node__get_type(py) == EVERY_NT) &&
		(Preform__parse_nt_against_word_range(notable_backdrops_noun_phrases_NTM, Node__get_text(py), NULL, NULL))) {
		inference_subject *left_subject = Node__get_subject(px);
		if (left_subject == NULL)
			UsingProblems__assertion_problem(Task__syntax_tree(), _p_(PM_ValueEverywhere),
				"'everywhere' can only be used to place individual backdrops",
				"so although 'The mist is a backdrop. The mist is everywhere.' "
				"would be fine, 'Corruption is everywhere.' would not.");
		else if (KindSubjects__to_kind(left_subject))
			StandardProblems__subject_problem_at_sentence(_p_(PM_KindOfBackdropEverywhere),
				left_subject,
				"seems to be said to be 'everywhere' in some way",
				"which doesn't make sense. An individual backdrop can be 'everywhere', "
				"but here we're talking about a whole kind, and it's not allowed "
				"to talk about general locations of a whole kind of things at once.");
		else Assert__true_about(
			Propositions__Abstract__to_put_everywhere(), left_subject, prevailing_mood);
		return TRUE;
	}
	return FALSE;
}

#line 157 "inform7/if-module/Chapter 3/Backdrops.w"
property *P_absent = NULL; 

#line 159 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__complete_model(int stage) {
	if (stage == WORLD_STAGE_II) {
		P_absent = EitherOrProperties__new_nameless(TL_IS_9018);

		instance *I;
		LOOP_OVER_INSTANCES(I, K_object) {
			parse_node *val_of_found_in = NULL;
			
{
#line 183 "inform7/if-module/Chapter 3/Backdrops.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), found_everywhere_inf) {
		val_of_found_in = Rvalues__from_iname(Hierarchy__find(FOUND_EVERYWHERE_HL));
		break;
	}

}
#line 166 "inform7/if-module/Chapter 3/Backdrops.w"
;
			int room_count = 0, region_count = 0;
			
{
#line 190 "inform7/if-module/Chapter 3/Backdrops.w"
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), found_in_inf) {
		instance *loc = Backdrops__get_inferred_location(inf);
		if ((K_region) && (Instances__of_kind(loc, K_region))) region_count++;
		else room_count++;
	}

}
#line 168 "inform7/if-module/Chapter 3/Backdrops.w"
;
			if ((val_of_found_in == NULL) && (room_count > 0) &&
				(room_count < 16) && (region_count == 0))
				
{
#line 198 "inform7/if-module/Chapter 3/Backdrops.w"
	package_request *PR = Hierarchy__package_within(INLINE_PROPERTIES_HAP, RTInstances__package(I));
	inter_name *iname = Hierarchy__make_iname_in(INLINE_PROPERTY_HL, PR);
	packaging_state save = EmitArrays__begin_inline(iname, K_value);
	inference *inf;
	POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), found_in_inf)
		EmitArrays__iname_entry(RTInstances__value_iname(Backdrops__get_inferred_location(inf)));
	EmitArrays__end(save);
	val_of_found_in = Rvalues__from_iname(iname);

}
#line 171 "inform7/if-module/Chapter 3/Backdrops.w"
;
			if ((val_of_found_in == NULL) && (room_count + region_count > 0))
				
{
#line 208 "inform7/if-module/Chapter 3/Backdrops.w"
	val_of_found_in = Rvalues__from_iname(RTBackdropInstances__found_in_val(I, TRUE));

}
#line 173 "inform7/if-module/Chapter 3/Backdrops.w"
;
			if ((val_of_found_in == NULL) && (Instances__of_kind(I, K_backdrop)))
				
{
#line 216 "inform7/if-module/Chapter 3/Backdrops.w"
	val_of_found_in = Rvalues__from_iname(RTBackdropInstances__found_in_val(I, FALSE));
	EitherOrProperties__assert(
		P_absent, Instances__as_subject(I), TRUE, CERTAIN_CE);

}
#line 175 "inform7/if-module/Chapter 3/Backdrops.w"
;
			if (val_of_found_in) Map__set_found_in(I, val_of_found_in);
		}
	}
	return FALSE;
}

#line 228 "inform7/if-module/Chapter 3/Backdrops.w"
void Backdrops__create_inference_families(void) {
	found_in_inf = Inferences__new_family(TL_IS_9019);
	METHOD_ADD(found_in_inf, LOG_DETAILS_INF_MTID, Backdrops__log);
	METHOD_ADD(found_in_inf, COMPARE_INF_MTID, Backdrops__cmp);

	found_everywhere_inf = Inferences__new_family(TL_IS_9020);
}

#line 244 "inform7/if-module/Chapter 3/Backdrops.w"
inference *Backdrops__new_found_in_inference(inference_subject *loc, int certitude) {
	PROTECTED_MODEL_PROCEDURE;
	found_in_inference_data *data = CREATE(found_in_inference_data);
	data->location = InferenceSubjects__divert(loc);
	return Inferences__create_inference(found_in_inf,
		STORE_POINTER_found_in_inference_data(data), certitude);
}

#line 252 "inform7/if-module/Chapter 3/Backdrops.w"
void Backdrops__log(inference_family *f, inference *inf) {
	found_in_inference_data *data = RETRIEVE_POINTER_found_in_inference_data(inf->data);
	if (data->location) LOG(" in:$j", data->location);
}

#line 257 "inform7/if-module/Chapter 3/Backdrops.w"
int Backdrops__cmp(inference_family *f, inference *i1, inference *i2) {
	found_in_inference_data *data1 = RETRIEVE_POINTER_found_in_inference_data(i1->data);
	found_in_inference_data *data2 = RETRIEVE_POINTER_found_in_inference_data(i2->data);

	int c = Inferences__measure_infs(data1->location) -
			Inferences__measure_infs(data2->location);
	if (c > 0) return CI_DIFFER_IN_TOPIC; if (c < 0) return -CI_DIFFER_IN_TOPIC;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);
	if (c > 0) return CI_DIFFER_IN_COPY_ONLY; if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;
	return CI_IDENTICAL;
}

#line 270 "inform7/if-module/Chapter 3/Backdrops.w"
instance *Backdrops__get_inferred_location(inference *i) {
	if ((i == NULL) || (i->family != found_in_inf))
		internal_error("not a found_in_inf inf");
	found_in_inference_data *data = RETRIEVE_POINTER_found_in_inference_data(i->data);
	return InstanceSubjects__to_instance(data->location);
}

#line 280 "inform7/if-module/Chapter 3/Backdrops.w"
void Backdrops__infer_presence_everywhere(instance *I) {
	if ((I == NULL) || (Instances__of_kind(I, K_backdrop) == FALSE)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_EverywhereNonBackdrop),
			"only a backdrop can be everywhere",
			"and no other kind of object will do. For instance, 'The sky is "
			"a backdrop which is everywhere.' is allowed, but 'The travelator "
			"is a vehicle which is everywhere.' is not.");
		return;
	}
	Inferences__join_inference(Inferences__create_inference(found_everywhere_inf,
		NULL_GENERAL_POINTER, prevailing_mood), Instances__as_subject(I));
}

#line 13 "inform7/if-module/Chapter 3/Regions.w"
void Regions__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(CREATE_INFERENCE_SUBJECTS_PLUG, Regions__create_inference_subjects);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Regions__new_base_kind_notify);
	PluginCalls__plug(SET_SUBKIND_NOTIFY_PLUG, Regions__set_subkind_notify);
	PluginCalls__plug(NEW_SUBJECT_NOTIFY_PLUG, Regions__new_subject_notify);
	PluginCalls__plug(NEW_PROPERTY_NOTIFY_PLUG, Regions__new_property_notify);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, Regions__complete_model);
	PluginCalls__plug(MORE_SPECIFIC_PLUG, Regions__more_specific);
	PluginCalls__plug(INTERVENE_IN_ASSERTION_PLUG, Regions__intervene_in_assertion);
	PluginCalls__plug(NAME_TO_EARLY_INFS_PLUG, Regions__name_to_early_infs);
#pragma clang diagnostic pop
}

#line 28 "inform7/if-module/Chapter 3/Regions.w"
int notable_regions_kinds_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 40 "inform7/if-module/Chapter 3/Regions.w"
int Regions__new_base_kind_notify(kind *new_base, char *text_stream, wording W) {
	if (Preform__parse_nt_against_word_range(notable_regions_kinds_NTM, W, NULL, NULL)) {
		K_region = new_base; return TRUE;
	}
	return FALSE;
}

#line 51 "inform7/if-module/Chapter 3/Regions.w"
int Regions__create_inference_subjects(void) {
	infs_region = InferenceSubjects__new_fundamental(global_constants, "region(early)");
	return FALSE;
}
int Regions__name_to_early_infs(wording W, inference_subject **infs) {
	if ((Preform__parse_nt_against_word_range(notable_regions_kinds_NTM, W, NULL, NULL)) && (K_region == NULL)) *infs = infs_region;
	return FALSE;
}

#line 63 "inform7/if-module/Chapter 3/Regions.w"
int Regions__set_subkind_notify(kind *sub, kind *super) {
	if ((sub == K_region) && (super != K_object)) {
		if (problem_count == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_RegionAdrift),
				"'region' is not allowed to be a kind of anything (other than "
				"'object')",
				"because it's too fundamental to the way Inform maps out the "
				"geography of the physical world.");
		return TRUE;
	}
	return FALSE;
}

#line 81 "inform7/if-module/Chapter 3/Regions.w"
instance *Regions__enclosing(instance *reg) {
	instance *P = NULL;
	if (Spatial__object_is_a_room(reg)) P = REGIONS_DATA(reg)->in_region;
	if (Regions__object_is_a_region(reg)) P = Spatial__progenitor(reg);
	if (Regions__object_is_a_region(P) == FALSE) return NULL;
	return P;
}

#line 95 "inform7/if-module/Chapter 3/Regions.w"
int Regions__more_specific(instance *I1, instance *I2) {
	int r1 = Instances__of_kind(I1, K_room);
	int r2 = Instances__of_kind(I2, K_room);
	int reg1 = Instances__of_kind(I1, K_region);
	int reg2 = Instances__of_kind(I2, K_region);
	if ((r1) && (reg2)) return 1;
	if ((reg1) && (r2)) return -1;
	if ((reg1) && (reg2)) {
		if (Spatial__encloses(I1, I2)) return 1;
		if (Spatial__encloses(I2, I1)) return -1;
	}
	return 0;
}

#line 113 "inform7/if-module/Chapter 3/Regions.w"
int Regions__object_is_a_region(instance *I) {
	if ((K_region) && (I) && (Instances__of_kind(I, K_region))) return TRUE;
	return FALSE;
}

#line 131 "inform7/if-module/Chapter 3/Regions.w"
int Regions__new_subject_notify(inference_subject *subj) {
	regions_data *rd = CREATE(regions_data);
	rd->in_region = NULL;
	rd->in_region_set_at = NULL;
	rd->in_region_iname = NULL;
	ATTACH_FEATURE_DATA_TO_SUBJECT(regions, subj, rd);
	return FALSE;
}

#line 141 "inform7/if-module/Chapter 3/Regions.w"
parse_node *Regions__in_region_set_at(instance *I) {
	if (I == NULL) return NULL;
	if (FEATURE_INACTIVE(regions)) return NULL;
	return REGIONS_DATA(I)->in_region_set_at;
}

#line 147 "inform7/if-module/Chapter 3/Regions.w"
int notable_regions_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 156 "inform7/if-module/Chapter 3/Regions.w"
property *P_map_region = NULL; 
int Regions__new_property_notify(property *prn) {
	if (Preform__parse_nt_against_word_range(notable_regions_properties_NTM, prn->name, NULL, NULL))
		P_map_region = prn;
	return FALSE;
}

#line 167 "inform7/if-module/Chapter 3/Regions.w"
int Regions__intervene_in_assertion(parse_node *px, parse_node *py) {
	if ((Node__get_type(px) == PROPER_NOUN_NT) &&
		(Node__get_type(py) == COMMON_NOUN_NT)) {
		inference_subject *left_subject = Node__get_subject(px);
		inference_subject *right_kind = Node__get_subject(py);
		if ((InferenceSubjects__is_an_object(left_subject)) &&
			(right_kind == KindSubjects__from_kind(K_region))) {
			instance *left_object = InstanceSubjects__to_object_instance(left_subject);
			if ((left_object) &&
				(current_sentence != Instances__get_creating_sentence(left_object)) &&
				(Instances__of_kind(left_object, K_region) == FALSE)) {
				StandardProblems__subject_problem_at_sentence(_p_(PM_ExistingRegion),
					left_subject,
					"(which I notice in another sentence) seems now to "
					"be declared as a new region",
					"which is suspect. Perhaps I have misinterpreted what was "
					"meant to be a new name for an old one?");
				return TRUE;
			}
		}
	}
	if ((Node__get_type(px) == RELATIONSHIP_NT) &&
		(Node__get_subject(py) == KindSubjects__from_kind(K_region))) {
		UsingProblems__assertion_problem(Task__syntax_tree(), _p_(PM_RegionRelated),
			"a region cannot be given a specific location",
			"since it contains what may be many rooms, which may not be "
			"contiguous and could be scattered about all over. (Sometimes "
			"this problem arises because an ambiguous sentence like 'East "
			"of Eden is a region.' has been used: Inform reads that as "
			"saying that a nameless region lies to the east of the room "
			"'Eden'. The desired effect can be got using 'called' to stop "
			"Inform taking 'East of' literally: for instance, 'The Land of "
			"Nod is in a region called East of Eden.'");
		return TRUE;
	}
	return FALSE;
}

#line 208 "inform7/if-module/Chapter 3/Regions.w"
int Regions__complete_model(int stage) {
	if (stage == WORLD_STAGE_II) 
{
#line 219 "inform7/if-module/Chapter 3/Regions.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if ((Instances__of_kind(I, K_room)) ||
			(Instances__of_kind(I, K_region))) {
			parse_node *where = NULL;
			parse_node *val = PropertyInferences__value_and_where(
				Instances__as_subject(I), P_map_region, &where);
			if (val) {
				instance *reg =
					Rvalues__to_object_instance(val);
				REGIONS_DATA(I)->in_region = reg;
				REGIONS_DATA(I)->in_region_set_at = where;
			}
		}

}
#line 209 "inform7/if-module/Chapter 3/Regions.w"
;
	if (stage == WORLD_STAGE_III) 
{
#line 235 "inform7/if-module/Chapter 3/Regions.w"
	property *P_regional_found_in = ValueProperties__new_nameless(
		TL_IS_9021, K_text);
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (Instances__of_kind(I, K_region)) {
			inter_name *iname = RTRegionInstances__found_in_iname(I);
			ValueProperties__assert(P_regional_found_in, Instances__as_subject(I),
				Rvalues__from_iname(iname), CERTAIN_CE);
		}

}
#line 210 "inform7/if-module/Chapter 3/Regions.w"
;
	return FALSE;
}

#line 252 "inform7/if-module/Chapter 3/Regions.w"
void Regions__create_relations(void) {
	R_regional_containment =
		BinaryPredicates__make_pair(spatial_bp_family,
			BPTerms__new(infs_region),
			BPTerms__new(KindSubjects__from_kind(K_object)),
			TL_IS_9022, TL_IS_9023,
			Calculus__Schemas__new("SetRegionalContainment(*2,*1)"),
			Calculus__Schemas__new("TestRegionalContainment(*2,*1)"),
			PreformUtilities__wording(relation_names_NTM,
				REGIONAL_CONTAINMENT_RELATION_NAME));
	BinaryPredicates__set_index_details(R_regional_containment, NULL, "room/region");
}

#line 271 "inform7/if-module/Chapter 3/Regions.w"
int Regions__assert_relations(binary_predicate *relation,
	instance *I0, instance *I1) {
	int I0_is_region = FALSE;
	if (Instances__of_kind(I0, K_region)) I0_is_region = TRUE;
	int I1_is_region = FALSE;
	if (Instances__of_kind(I1, K_region)) I1_is_region = TRUE;

	if (I0_is_region) {
		if ((relation == R_incorporation) ||
			(relation == R_containment) ||
			(relation == R_regional_containment)) {
			
{
#line 307 "inform7/if-module/Chapter 3/Regions.w"
	if ((REGIONS_DATA(I1)->in_region) &&
		(REGIONS_DATA(I1)->in_region != I0)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_RegionInTwoRegions),
			"each region can only be declared to be inside a single "
			"other region",
			"since although regions can be placed inside each other, "
			"they are not permitted to overlap.");
		return TRUE;
	}
	REGIONS_DATA(I1)->in_region = I0;
	REGIONS_DATA(I1)->in_region_set_at = current_sentence;

}
#line 282 "inform7/if-module/Chapter 3/Regions.w"
;
			if (I1_is_region) 
{
#line 321 "inform7/if-module/Chapter 3/Regions.w"
	inference_subject *inner = Instances__as_subject(I1);
	inference_subject *outer = Instances__as_subject(I0);
	SpatialInferences__infer_parentage(inner, CERTAIN_CE, outer);

}
#line 283 "inform7/if-module/Chapter 3/Regions.w"

			else 
{
#line 329 "inform7/if-module/Chapter 3/Regions.w"
	inference_subject *rm = Instances__as_subject(I1);
	parse_node *spec = Rvalues__from_instance(I0);
	Propositions__Abstract__assert_kind_of_instance(I1, K_room);
	PropertyInferences__draw(rm, P_map_region, spec);


}
#line 284 "inform7/if-module/Chapter 3/Regions.w"
;
		} else {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_RegionRelation),
				"regions can only contain rooms",
				"and have no other relationships.");
		}
		return TRUE;
	} else if (I1_is_region) {
		if ((relation == R_incorporation) ||
			(relation == R_containment) ||
			(relation == R_regional_containment)) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_RegionRelation2),
				"regions can only be contained in other regions",
				"and not for example in rooms.");
		}
	}

	return FALSE;
}

#line 15 "inform7/if-module/Chapter 3/The Map.w"
void Map__start(void) {
	Map__create_inference();
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG, Map__make_special_meanings);
	PluginCalls__plug(NEW_ASSERTION_NOTIFY_PLUG, Map__look_for_direction_creation);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Map__new_base_kind_notify);
	PluginCalls__plug(NEW_SUBJECT_NOTIFY_PLUG, Map__new_subject_notify);
	PluginCalls__plug(SET_KIND_NOTIFY_PLUG, Map__set_kind_notify);
	PluginCalls__plug(SET_SUBKIND_NOTIFY_PLUG, Map__set_subkind_notify);
	PluginCalls__plug(ACT_ON_SPECIAL_NPS_PLUG, Map__act_on_special_NPs);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, Map__complete_model);
	PluginCalls__plug(NEW_PROPERTY_NOTIFY_PLUG, Map__new_property_notify);
	PluginCalls__plug(INFERENCE_DRAWN_NOTIFY_PLUG, Map__inference_drawn);
	PluginCalls__plug(INTERVENE_IN_ASSERTION_PLUG, Map__intervene_in_assertion);
	PluginCalls__plug(PRODUCTION_LINE_PLUG, Map__production_line);
#pragma clang diagnostic pop
}

#line 34 "inform7/if-module/Chapter 3/The Map.w"
int Map__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == INTER1_CSEQ) {
		BENCH(RTMap__compile_model_tables);
	}
	return FALSE;
}

#line 46 "inform7/if-module/Chapter 3/The Map.w"
int Map__make_special_meanings(void) {
	SpecialMeanings__declare(MappingHints__index_map_with_SMF, TL_IS_9024, 4);
	return FALSE;
}

#line 57 "inform7/if-module/Chapter 3/The Map.w"
parse_node *directions_noticed[MAX_DIRECTIONS];
binary_predicate *direction_relations_noticed[MAX_DIRECTIONS];
int no_directions_noticed = 0;

#line 61 "inform7/if-module/Chapter 3/The Map.w"
int Map__no_directions(void) {
	return no_directions_noticed;
}

#line 65 "inform7/if-module/Chapter 3/The Map.w"
int Map__look_for_direction_creation(parse_node *pn) {
	if (Node__get_type(pn) != SENTENCE_NT) return FALSE;
	if ((pn->down == NULL) || (pn->down->next == NULL) || (pn->down->next->next == NULL))
		return FALSE;
	if (Node__get_type(pn->down) != VERB_NT) return FALSE;
	if (Node__get_type(pn->down->next) != UNPARSED_NOUN_NT) return FALSE;
	if (Node__get_type(pn->down->next->next) != UNPARSED_NOUN_NT) return FALSE;
	current_sentence = pn;
	pn = pn->down->next;
	if (!((Preform__parse_nt_against_word_range(notable_map_kinds_NTM, Node__get_text(pn->next), NULL, NULL)) && (most_recent_result == 0))) return FALSE;
	if (no_directions_noticed >= MAX_DIRECTIONS) {
		StandardProblems__limit_problem(Task__syntax_tree(), _p_(PM_TooManyDirections),
			"different directions", MAX_DIRECTIONS);
		return FALSE;
	}
	direction_relations_noticed[no_directions_noticed] =
		MapRelations__create_sketchy_mapping_direction(Node__get_text(pn));
	directions_noticed[no_directions_noticed++] = pn;
	return FALSE;
}

#line 95 "inform7/if-module/Chapter 3/The Map.w"
void Map__create_inference(void) {
	direction_inf = Inferences__new_family(TL_IS_9025);
	METHOD_ADD(direction_inf, LOG_DETAILS_INF_MTID, Map__log_direction_inf);
	METHOD_ADD(direction_inf, COMPARE_INF_MTID, Map__cmp_direction_inf);
}

#line 106 "inform7/if-module/Chapter 3/The Map.w"
inference *Map__new_direction_inference(inference_subject *infs_from,
	inference_subject *infs_to, instance *o_dir) {
	PROTECTED_MODEL_PROCEDURE;
	direction_inference_data *data = CREATE(direction_inference_data);
	data->to = infs_to;
	data->dir = (o_dir)?(Instances__as_subject(o_dir)):NULL;
	return Inferences__create_inference(direction_inf,
		STORE_POINTER_direction_inference_data(data), prevailing_mood);
}

#line 116 "inform7/if-module/Chapter 3/The Map.w"
void Map__infer_direction(inference_subject *infs_from, inference_subject *infs_to,
	instance *o_dir) {
	inference *i = Map__new_direction_inference(infs_from, infs_to, o_dir);
	Inferences__join_inference(i, infs_from);
}

#line 122 "inform7/if-module/Chapter 3/The Map.w"
void Map__log_direction_inf(inference_family *f, inference *inf) {
	direction_inference_data *data = RETRIEVE_POINTER_direction_inference_data(inf->data);
	LOG("-to:$j -dir:$j", data->to, data->dir);
}

#line 131 "inform7/if-module/Chapter 3/The Map.w"
int Map__cmp_direction_inf(inference_family *f, inference *i1, inference *i2) {
	direction_inference_data *data1 = RETRIEVE_POINTER_direction_inference_data(i1->data);
	direction_inference_data *data2 = RETRIEVE_POINTER_direction_inference_data(i2->data);

	int c = Inferences__measure_infs(data1->dir) - Inferences__measure_infs(data2->dir);
	if (c > 0) return CI_DIFFER_IN_TOPIC; if (c < 0) return -CI_DIFFER_IN_TOPIC;
	c = Inferences__measure_infs(data1->to) - Inferences__measure_infs(data2->to);
	if (c > 0) return CI_DIFFER_IN_CONTENT; if (c < 0) return -CI_DIFFER_IN_CONTENT;

	c = Inferences__measure_inf(i1) - Inferences__measure_inf(i2);
	if (c > 0) return CI_DIFFER_IN_COPY_ONLY; if (c < 0) return -CI_DIFFER_IN_COPY_ONLY;
	return CI_IDENTICAL;
}

#line 145 "inform7/if-module/Chapter 3/The Map.w"
void Map__get_map_references(inference *i,
	inference_subject **infs1, inference_subject **infs2) {
	if ((i == NULL) || (i->family != direction_inf))
		internal_error("not a direction inf");
	direction_inference_data *data = RETRIEVE_POINTER_direction_inference_data(i->data);
	if (infs1) *infs1 = data->to; if (infs2) *infs2 = data->dir;
}

#line 153 "inform7/if-module/Chapter 3/The Map.w"
int notable_map_kinds_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 169 "inform7/if-module/Chapter 3/The Map.w"
int Map__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Preform__parse_nt_against_word_range(notable_map_kinds_NTM, W, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: K_direction = new_base; return TRUE;
			case 1: K_door = new_base; return TRUE;
		}
	}
	return FALSE;
}

#line 180 "inform7/if-module/Chapter 3/The Map.w"
int Map__object_is_a_direction(instance *I) {
	if ((K_direction) && (I) && (Instances__of_kind(I, K_direction))) return TRUE;
	return FALSE;
}

#line 188 "inform7/if-module/Chapter 3/The Map.w"
int Map__set_subkind_notify(kind *sub, kind *super) {
	if ((sub == K_direction) && (super != K_object)) {
		if (problem_count == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_DirectionAdrift),
				"'direction' is not allowed to be a kind of anything (other than "
				"'object')",
				"because it's too fundamental to the way Inform maps out the "
				"geography of the physical world.");
		return TRUE;
	}
	if (super == K_direction) {
		if (problem_count == 0)
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_DirectionSubkinded),
				"'direction' is not allowed to have more specific kinds",
				"because it's too fundamental to the way Inform maps out the "
				"geography of the physical world.");
		return TRUE;
	}
	if ((K_backdrop) && (sub == K_door) &&
		(Kinds__Behaviour__is_object_of_kind(super, K_backdrop))) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_DoorAdrift),
				"'door' is not allowed to be a kind of 'backdrop'",
				"because it's too fundamental to the way Inform maps out the "
				"geography of the physical world.");
		return TRUE;
	}
	if ((K_backdrop) && (sub == K_backdrop) &&
		(Kinds__Behaviour__is_object_of_kind(super, K_door))) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_BackdropAdrift),
				"'backdrop' is not allowed to be a kind of 'door'",
				"because it's too fundamental to the way Inform maps out the "
				"geography of the physical world.");
		return TRUE;
	}
	return FALSE;
}

#line 232 "inform7/if-module/Chapter 3/The Map.w"
int Map__subject_is_a_direction(inference_subject *infs) {
	if (K_direction == NULL) return FALSE; 
	return InferenceSubjects__is_within(infs, KindSubjects__from_kind(K_direction));
}

#line 237 "inform7/if-module/Chapter 3/The Map.w"
int Map__instance_is_a_direction(instance *I) {
	if ((FEATURE_ACTIVE(map)) && (K_direction) && (I) &&
		(Instances__of_kind(I, K_direction)))
		return TRUE;
	return FALSE;
}

#line 245 "inform7/if-module/Chapter 3/The Map.w"
int Map__subject_is_a_door(inference_subject *infs) {
	return Map__instance_is_a_door(
		InstanceSubjects__to_object_instance(infs));
}

#line 250 "inform7/if-module/Chapter 3/The Map.w"
int Map__instance_is_a_door(instance *I) {
	if ((FEATURE_ACTIVE(map)) && (K_door) && (I) &&
		(Instances__of_kind(I, K_door)))
		return TRUE;
	return FALSE;
}

#line 273 "inform7/if-module/Chapter 3/The Map.w"
int registered_directions = 0; 

#line 275 "inform7/if-module/Chapter 3/The Map.w"
int Map__number_of_directions(void) {
	return registered_directions;
}

#line 279 "inform7/if-module/Chapter 3/The Map.w"
int notable_map_directions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 297 "inform7/if-module/Chapter 3/The Map.w"
int Map__set_kind_notify(instance *I, kind *k) {
	kind *kw = Instances__to_kind(I);
	if ((!(Kinds__Behaviour__is_object_of_kind(kw, K_direction))) &&
		(Kinds__Behaviour__is_object_of_kind(k, K_direction))) {
		wording IW = Instances__get_name(I, FALSE);
		
{
#line 316 "inform7/if-module/Chapter 3/The Map.w"
	if (Wordings__empty(IW)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NamelessDirection),
			"nameless directions are not allowed",
			"so writing something like 'There is a direction.' is forbidden.");
		return TRUE;
	}
	if (Wordings__length(IW) > MAX_WORDS_IN_DIRECTION) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_DirectionTooLong),
			"although direction names can be really quite long in today's Inform",
			"they can't be as long as that.");
		return TRUE;
	}

}
#line 302 "inform7/if-module/Chapter 3/The Map.w"
;
		if (Preform__parse_nt_against_word_range(notable_map_directions_NTM, IW, NULL, NULL)) {
			switch (most_recent_result) {
				case 0: I_up = I; break;
				case 1: I_down = I; break;
			}
		}
		Naming__object_takes_definite_article(Instances__as_subject(I));
		
{
#line 330 "inform7/if-module/Chapter 3/The Map.w"
	registered_directions++;
	MapRelations__make_mapped_predicate(I);

}
#line 310 "inform7/if-module/Chapter 3/The Map.w"
;
	}
	return FALSE;
}

#line 360 "inform7/if-module/Chapter 3/The Map.w"
int Map__new_subject_notify(inference_subject *subj) {
	map_data *md = CREATE(map_data);
	md->map_connection_a = NULL; md->map_connection_b = NULL;
	md->map_direction_a = NULL; md->map_direction_b = NULL;

	md->direction_index = -1;
	md->direction_relation = NULL;
	md->direction_iname = NULL;

	for (int i=0; i<MAX_DIRECTIONS; i++) {
		md->exits_set_at[i] = NULL;
		md->exits[i] = NULL;
	}

	ATTACH_FEATURE_DATA_TO_SUBJECT(map, subj, md);
	return FALSE;
}

#line 378 "inform7/if-module/Chapter 3/The Map.w"
int notable_map_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 402 "inform7/if-module/Chapter 3/The Map.w"
int Map__new_property_notify(property *prn) {
	if (Preform__parse_nt_against_word_range(notable_map_properties_NTM, prn->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: P_opposite = prn; break;
			case 1: P_other_side = prn; break;
		}
	}
	return FALSE;
}

#line 417 "inform7/if-module/Chapter 3/The Map.w"
void Map__set_found_in(instance *I, parse_node *val) {
	if (P_found_in == NULL)
		P_found_in = ValueProperties__new_nameless(TL_IS_9026,
			K_value);
	if (PropertyInferences__value_of(
		Instances__as_subject(I), P_found_in))
			internal_error("rival found_in interpretations");
	ValueProperties__assert(P_found_in, Instances__as_subject(I), val, CERTAIN_CE);
}

#line 431 "inform7/if-module/Chapter 3/The Map.w"
instance *Map__get_value_of_opposite_property(instance *I) {
	parse_node *val = PropertyInferences__value_of(
		Instances__as_subject(I), P_opposite);
	if (val) return Rvalues__to_object_instance(val);
	return NULL;
}

#line 449 "inform7/if-module/Chapter 3/The Map.w"
void Map__build_exits_array(void) {
	instance *I;
	int d = 0;
	LOOP_OVER_INSTANCES(I, K_object) {
		if (Kinds__Behaviour__is_object_of_kind(Instances__to_kind(I), K_direction)) {
			MAP_DATA(I)->direction_index = d++;
		}
	}
	LOOP_OVER_INSTANCES(I, K_object) {
		inference *inf;
		POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), direction_inf) {
			inference_subject *infs1, *infs2;
			Map__get_map_references(inf, &infs1, &infs2);
			instance *to = NULL, *dir = NULL;
			if (infs1) to = InstanceSubjects__to_object_instance(infs1);
			if (infs2) dir = InstanceSubjects__to_object_instance(infs2);
			if ((to) && (dir)) {
				int dn = MAP_DATA(dir)->direction_index;
				if ((dn >= 0) && (dn < MAX_DIRECTIONS)) {
					MAP_EXIT(I, dn) = to;
					MAP_DATA(I)->exits_set_at[dn] = Inferences__where_inferred(inf);
				}
			}
		}
	}
}

#line 492 "inform7/if-module/Chapter 3/The Map.w"
int Map__inference_drawn(inference *I, inference_subject *subj) {
	property *prn = PropertyInferences__get_property(I);
	if ((prn) && (prn == P_other_side)) {
		parse_node *val = PropertyInferences__get_value(I);
		instance *I = Rvalues__to_object_instance(val);
		if (I) SpatialInferences__infer_is_room(Instances__as_subject(I), CERTAIN_CE);
	}
	return FALSE;
}

#line 502 "inform7/if-module/Chapter 3/The Map.w"
int notable_map_noun_phrases_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 511 "inform7/if-module/Chapter 3/The Map.w"
int Map__act_on_special_NPs(parse_node *p) {
	if (Preform__parse_nt_against_word_range(notable_map_noun_phrases_NTM, Node__get_text(p), NULL, NULL)) {
		switch (most_recent_result) {
			case 0:
				if (I_down) {
					Refiner__give_subject_to_noun(p, Instances__as_subject(I_down));
					return TRUE;
				}
				break;
			case 1:
				if (I_up) {
					Refiner__give_subject_to_noun(p, Instances__as_subject(I_up));
					return TRUE;
				}
				break;
		}
	}
	return FALSE;
}

#line 549 "inform7/if-module/Chapter 3/The Map.w"
int Map__intervene_in_assertion(parse_node *px, parse_node *py) {
	if ((Node__get_type(px) == PROPER_NOUN_NT) &&
		(Node__get_type(py) == COMMON_NOUN_NT)) {
		inference_subject *left_object = Node__get_subject(px);
		inference_subject *right_kind = Node__get_subject(py);
		if ((Map__subject_is_a_direction(left_object)) &&
			(Map__subject_is_a_direction(right_kind) == FALSE)) {
			Assertions__Creator__convert_instance_to_nounphrase(py, NULL);
			return FALSE;
		}
		if (Annotations__read_int(px, nowhere_ANNOT)) {
			UsingProblems__assertion_problem(Task__syntax_tree(),
				_p_(PM_NowhereDescribed),
				"'nowhere' cannot be made specific",
				"and so cannot have specific properties or be of any given kind.");
			return TRUE;
		}
	}
	return FALSE;
}

#line 580 "inform7/if-module/Chapter 3/The Map.w"
int oneway_map_connections_only = FALSE;
void Map__enter_one_way_mode(void) { oneway_map_connections_only = TRUE; }
void Map__exit_one_way_mode(void) { oneway_map_connections_only = FALSE; }

#line 591 "inform7/if-module/Chapter 3/The Map.w"
void Map__connect(inference_subject *i_from, inference_subject *i_to,
	inference_subject *i_dir) {
	instance *go_from = InstanceSubjects__to_object_instance(i_from);
	instance *go_to = InstanceSubjects__to_object_instance(i_to);
	instance *forwards_dir = InstanceSubjects__to_object_instance(i_dir);
	if (Instances__of_kind(forwards_dir, K_direction) == FALSE)
		internal_error("unknown direction");
	instance *reverse_dir = Map__get_value_of_opposite_property(forwards_dir);
	if (go_from == NULL) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_object(2, forwards_dir);
		Problems__quote_object(3, go_to);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_WayFromUnclear));
		Problems__issue_problem_segment(
			"On the basis of %1, I'm trying to make a map connection in the "
			"%2 direction to %3, but I can't make sense of where it goes from.");
		Problems__issue_problem_end();
		return;
	}

	Map__oneway_map_connection(go_from, go_to, forwards_dir, CERTAIN_CE);
	if ((reverse_dir) && (go_to) && (oneway_map_connections_only == FALSE)) {
		if (Instances__of_kind(reverse_dir, K_direction) == FALSE) {
			Problems__quote_object(1, forwards_dir);
			Problems__quote_object(2, reverse_dir);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_OppositeNotDirection));
			Problems__issue_problem_segment(
				"I'm trying to make a map connection in the %1 direction, "
				"which means there ought to be map connection back in the "
				"opposite direction. But the opposite of %1 seems to be %2, "
				"which doesn't make sense since %2 isn't a direction. (Maybe "
				"you forgot to say that it was?)");
			Problems__issue_problem_end();
		} else Map__oneway_map_connection(go_to, go_from, reverse_dir, LIKELY_CE);
	}
}

#line 629 "inform7/if-module/Chapter 3/The Map.w"
void Map__oneway_map_connection(instance *go_from, instance *go_to,
	instance *forwards_dir, int certainty_level) {
	binary_predicate *bp = MapRelations__get_mapping_relation(forwards_dir);
	if (bp == NULL) internal_error("map connection in non-direction");
	int x = prevailing_mood;
	prevailing_mood = certainty_level;
	if (go_to)
		Assert__true_about(
			Propositions__Abstract__to_set_simple_relation(bp, go_from),
			Instances__as_subject(go_to), certainty_level);
	else
		Assert__true_about(
			Propositions__Abstract__to_set_simple_relation_transposed(bp, NULL),
			Instances__as_subject(go_from), certainty_level);
	prevailing_mood = x;
}

#line 651 "inform7/if-module/Chapter 3/The Map.w"
int Map__complete_model(int stage) {
	switch (stage) {
		case 2:
			
{
#line 680 "inform7/if-module/Chapter 3/The Map.w"
	P_room_index = ValueProperties__new_nameless(TL_IS_9027, K_number);
	parse_node *minus_one = Rvalues__from_int(-1, EMPTY_WORDING);

	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (Spatial__object_is_a_room(I))
			ValueProperties__assert(P_room_index,
				Instances__as_subject(I), minus_one, CERTAIN_CE);

}
#line 654 "inform7/if-module/Chapter 3/The Map.w"
;
			
{
#line 693 "inform7/if-module/Chapter 3/The Map.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object) {
		inference *inf;
		POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), direction_inf) {
			inference_subject *infs1;
			Map__get_map_references(inf, &infs1, NULL);
			instance *to = InstanceSubjects__to_object_instance(infs1);
			if ((Spatial__object_is_a_room(I)) && (to) &&
				(Map__instance_is_a_door(to) == FALSE) &&
				(Spatial__object_is_a_room(to) == FALSE))
				StandardProblems__contradiction_problem(_p_(PM_BadMapCell),
					Instances__get_creating_sentence(to),
					Inferences__where_inferred(inf), to,
					"appears to be something which can be reached via a map "
					"connection, but it seems to be neither a room nor a door",
					"and these are the only possibilities allowed by Inform.");
			if ((Map__instance_is_a_door(I)) &&
				(Spatial__object_is_a_room(to) == FALSE))
				StandardProblems__object_problem(_p_(PM_DoorToNonRoom),
					I,
					"seems to be a door opening on something not a room",
					"but a door must connect one or two rooms (and in particular is "
					"not allowed to connect to another door).");
		}
	}

}
#line 655 "inform7/if-module/Chapter 3/The Map.w"
;
			if (problem_count > 0) break;
			
{
#line 720 "inform7/if-module/Chapter 3/The Map.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (Map__instance_is_a_door(I)) {
			int connections_in = 0;
			inference *inf;
			parse_node *where[3];
			where[0] = NULL; where[1] = NULL; where[2] = NULL; 
			inference *front_side_inf = NULL, *back_side_inf = NULL;
			POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), direction_inf) {
				inference_subject *infs1, *infs2;
				Map__get_map_references(inf, &infs1, &infs2);
				instance *to = InstanceSubjects__to_object_instance(infs1);
				instance *dir = InstanceSubjects__to_object_instance(infs2);
				if (to) {
					if (connections_in == 0) {
						MAP_DATA(I)->map_connection_a = to;
						MAP_DATA(I)->map_direction_a = dir;
						where[0] = Inferences__where_inferred(inf);
						front_side_inf = inf;
					}
					if (connections_in == 1) {
						MAP_DATA(I)->map_connection_b = to;
						MAP_DATA(I)->map_direction_b = dir;
						where[1] = Inferences__where_inferred(inf);
						back_side_inf = inf;
					}
					if (connections_in == 2) {
						where[2] = Inferences__where_inferred(inf);
					}
					connections_in++;
				}
			}
			if ((front_side_inf) && (back_side_inf)) {
				if (front_side_inf->allocation_id > back_side_inf->allocation_id) {
					instance *X = MAP_DATA(I)->map_connection_a;
					MAP_DATA(I)->map_connection_a = MAP_DATA(I)->map_connection_b;
					MAP_DATA(I)->map_connection_b = X;
					X = MAP_DATA(I)->map_direction_a;
					MAP_DATA(I)->map_direction_a = MAP_DATA(I)->map_direction_b;
					MAP_DATA(I)->map_direction_b = X;
					parse_node *PX = where[0]; where[0] = where[1]; where[1] = PX;
				}
			}
			if (connections_in == 0) 
{
#line 768 "inform7/if-module/Chapter 3/The Map.w"
	StandardProblems__object_problem(_p_(PM_DoorUnconnected),
		I,
		"seems to be a door with no way in or out",
		"so either you didn't mean it to be a door or you haven't specified what's "
		"on each side. You could do this by writing something like 'The blue door is "
		"east of the Library and west of the Conservatory'.");

}
#line 763 "inform7/if-module/Chapter 3/The Map.w"
;
			if (connections_in > 2) 
{
#line 776 "inform7/if-module/Chapter 3/The Map.w"
	Problems__quote_object(1, I);
	Problems__quote_source(2, where[0]);
	Problems__quote_source(3, where[1]);
	Problems__quote_source(4, where[2]);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_DoorOverconnected));
	Problems__issue_problem_segment(
		"%1 seems to be a door with three ways out (specified %2, %3 and %4), but "
		"you can only have one or two sides to a door in Inform: a one-sided "
		"door means a door which is only touchable and usable from one side, and an "
		"example might be a window through which one falls to the ground below. If "
		"you really need a three-sided cavity, best to make it a room in its own right.");
	Problems__issue_problem_end();

}
#line 764 "inform7/if-module/Chapter 3/The Map.w"
;
		}

}
#line 657 "inform7/if-module/Chapter 3/The Map.w"
;
			if (problem_count > 0) break;
			
{
#line 796 "inform7/if-module/Chapter 3/The Map.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (Spatial__object_is_a_room(I)) {
			inference *inf;
			POSITIVE_KNOWLEDGE_LOOP(inf, Instances__as_subject(I), direction_inf) {
				inference_subject *infs1;
				Map__get_map_references(inf, &infs1, NULL);
				instance *to = InstanceSubjects__to_object_instance(infs1);
				if (Map__instance_is_a_door(to)) {
					instance *exit1 = MAP_DATA(to)->map_connection_a;
					instance *exit2 = MAP_DATA(to)->map_connection_b;
					if ((I != exit1) && (exit2 == NULL)) {
						Problems__quote_object(1, I);
						Problems__quote_object(2, to);
						Problems__quote_object(3, exit1);
						StandardProblems__handmade_problem(Task__syntax_tree(),
							_p_(PM_RoomTwistyDoor));
						Problems__issue_problem_segment(
							"%1, a room, seems to have a map connection which goes "
							"through %2, a door: but that doesn't seem physically "
							"possible, since %2 seems to connect to %3 in the same "
							"direction. Something's twisty here.");
						Problems__issue_problem_end();
					} else if ((I != exit1) && (I != exit2)) {
						Problems__quote_object(1, I);
						Problems__quote_object(2, to);
						Problems__quote_object(3, exit1);
						Problems__quote_object(4, exit2);
						StandardProblems__handmade_problem(Task__syntax_tree(),
							_p_(PM_RoomMissingDoor));
						Problems__issue_problem_segment(
							"%1, a room, seems to have a map connection which goes "
							"through %2, a door: but that doesn't seem physically "
							"possible, since the rooms on each side of %2 have "
							"been established as %3 and %4.");
						Problems__issue_problem_end();
					}
				}
			}
		}

}
#line 659 "inform7/if-module/Chapter 3/The Map.w"
;
			if (problem_count > 0) break;
			
{
#line 838 "inform7/if-module/Chapter 3/The Map.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if ((Map__instance_is_a_door(I)) &&
			(MAP_DATA(I)->map_connection_a) &&
			(MAP_DATA(I)->map_connection_b) &&
			(PropertyInferences__value_of(
				Instances__as_subject(I), P_other_side)))
				StandardProblems__object_problem(_p_(PM_BothWaysDoor),
					I, "seems to be a door whose connections have been given in both "
					"of the alternative ways at once",
					"by directly giving its map connections (the normal way to set up "
					"a two-sided door) and also by saying what is through it (the normal "
					"way to set up a one-sided door). As a door can't be both one- and "
					"two-sided at once, I'm going to object to this.");

}
#line 661 "inform7/if-module/Chapter 3/The Map.w"
;
			if (problem_count > 0) break;
			
{
#line 861 "inform7/if-module/Chapter 3/The Map.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if ((Map__instance_is_a_door(I)) &&
			(Spatial__progenitor(I)) &&
			(Spatial__progenitor(I) != MAP_DATA(I)->map_connection_a) &&
			(Spatial__progenitor(I) != MAP_DATA(I)->map_connection_b))
			StandardProblems__object_problem(_p_(PM_DoorInThirdRoom),
				I, "seems to be a door which is present in a room to which it is not connected",
				"but this is not allowed. A door must be in one or both of the rooms it is "
				"between, but not in a third place altogether.");

}
#line 663 "inform7/if-module/Chapter 3/The Map.w"
;
			if (problem_count > 0) break;
			
{
#line 877 "inform7/if-module/Chapter 3/The Map.w"
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if ((Map__instance_is_a_door(I)) &&
			(MAP_DATA(I)->map_connection_b == NULL) &&
			(Spatial__progenitor(I) == NULL))
			Spatial__set_progenitor(I, MAP_DATA(I)->map_connection_a, NULL);

}
#line 665 "inform7/if-module/Chapter 3/The Map.w"
;
			
{
#line 890 "inform7/if-module/Chapter 3/The Map.w"
	P_door = EitherOrProperties__new_nameless(TL_IS_9028);
	P_door_dir = ValueProperties__new_nameless(TL_IS_9029, K_value);
	P_door_to = ValueProperties__new_nameless(TL_IS_9030, K_value);

	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (Map__instance_is_a_door(I)) {
			EitherOrProperties__assert(
				P_door, Instances__as_subject(I), TRUE, CERTAIN_CE);
			instance *R1 = MAP_DATA(I)->map_connection_a;
			instance *R2 = MAP_DATA(I)->map_connection_b;
			instance *D1 = MAP_DATA(I)->map_direction_a;
			instance *D2 = MAP_DATA(I)->map_direction_b;
			if (R1 && R2) {
				
{
#line 915 "inform7/if-module/Chapter 3/The Map.w"
	parse_node *val = RTDoors__found_in_for_2_sided(I, R1, R2);
	Map__set_found_in(I, val);

}
#line 904 "inform7/if-module/Chapter 3/The Map.w"
;
				
{
#line 922 "inform7/if-module/Chapter 3/The Map.w"
	parse_node *val = RTDoors__door_dir_for_2_sided(I, R1, D1, D2);
	ValueProperties__assert(P_door_dir, Instances__as_subject(I), val, CERTAIN_CE);

}
#line 905 "inform7/if-module/Chapter 3/The Map.w"
;
				
{
#line 929 "inform7/if-module/Chapter 3/The Map.w"
	parse_node *val = RTDoors__door_to_for_2_sided(I, R1, R2);
	ValueProperties__assert(P_door_to, Instances__as_subject(I), val, CERTAIN_CE);

}
#line 906 "inform7/if-module/Chapter 3/The Map.w"
;
			} else if (R1) {
				
{
#line 944 "inform7/if-module/Chapter 3/The Map.w"
	instance *backwards = Map__get_value_of_opposite_property(D1);
	if (backwards)
		ValueProperties__assert(P_door_dir, Instances__as_subject(I),
			Rvalues__from_iname(RTInstances__value_iname(backwards)), CERTAIN_CE);

}
#line 908 "inform7/if-module/Chapter 3/The Map.w"
;
			}
		}

}
#line 666 "inform7/if-module/Chapter 3/The Map.w"
;
			break;
		case 4: Map__build_exits_array(); break;
	}
	return FALSE;
}

#line 15 "inform7/if-module/Chapter 3/Map Connection Relations.w"
bp_family *map_connecting_bp_family = NULL;

#line 17 "inform7/if-module/Chapter 3/Map Connection Relations.w"
void MapRelations__start(void) {
	map_connecting_bp_family = BinaryPredicateFamilies__new();
	METHOD_ADD(map_connecting_bp_family, TYPECHECK_BPF_MTID, MapRelations__typecheck);
	METHOD_ADD(map_connecting_bp_family, ASSERT_BPF_MTID, MapRelations__assert);
	METHOD_ADD(map_connecting_bp_family, DESCRIBE_FOR_INDEX_BPF_MTID,
		MapRelations__describe_for_index);
}

#line 33 "inform7/if-module/Chapter 3/Map Connection Relations.w"
binary_predicate *MapRelations__create_sketchy_mapping_direction(wording W) {
	binary_predicate *bp;
	
{
#line 90 "inform7/if-module/Chapter 3/Map Connection Relations.w"
	if (Wordings__length(W) > MAX_WORDS_IN_DIRECTION)
		W = Wordings__truncate(W, MAX_WORDS_IN_DIRECTION); 

	TEMPORARY_TEXT(relname) 
	WRITE_TO(relname, "%W-map", W);
	LOOP_THROUGH_TEXT(pos, relname)
		if (Str__get(pos) == ' ') Str__put(pos, '-');
	bp_term_details room_term = BPTerms__new(NULL);
	bp = BinaryPredicates__make_pair(map_connecting_bp_family,
		room_term, room_term, relname, NULL, NULL, NULL,
		PreformUtilities__merge(mapping_relation_construction_NTM, 0,
			WordAssemblages__from_wording(W)));

	int mpc_form = 0;
	if (Preform__parse_nt_against_word_range(notable_directions_NTM, W, NULL, NULL)) mpc_form = 1;

	preposition *prep1 = Prepositions__make(
		PreformUtilities__merge(mapping_preposition_construction_NTM, mpc_form,
			WordAssemblages__from_wording(W)),
		FALSE, current_sentence);
	preposition *prep2 = Prepositions__make(
		PreformUtilities__merge(mapping_preposition_construction_NTM, 2,
			WordAssemblages__from_wording(W)),
		FALSE, current_sentence);
	preposition *prep3 = Prepositions__make(
		PreformUtilities__merge(mapping_preposition_construction_NTM, 3,
			WordAssemblages__from_wording(W)),
		FALSE, current_sentence);

	verb_meaning vm = VerbMeanings__regular(bp);
	Verbs__add_form(copular_verb, prep1, NULL, vm, SVO_FS_BIT);
	Verbs__add_form(copular_verb, prep2, NULL, vm, SVO_FS_BIT);
	Verbs__add_form(copular_verb, prep3, NULL, vm, SVO_FS_BIT);

	DISCARD_TEXT(relname)

}
#line 35 "inform7/if-module/Chapter 3/Map Connection Relations.w"
;
	return bp;
}

#line 39 "inform7/if-module/Chapter 3/Map Connection Relations.w"
int mapping_relation_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 69 "inform7/if-module/Chapter 3/Map Connection Relations.w"
int mapping_preposition_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 79 "inform7/if-module/Chapter 3/Map Connection Relations.w"
int notable_directions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 131 "inform7/if-module/Chapter 3/Map Connection Relations.w"
int mmp_call_counter = 0;
void MapRelations__make_mapped_predicate(instance *I) {
	wording W = Instances__get_name(I, FALSE);
	if ((Wordings__empty(W)) || (Wordings__length(W) > MAX_WORDS_IN_DIRECTION))
		internal_error("bad direction name");
	binary_predicate *bp = direction_relations_noticed[mmp_call_counter++];
	if (bp == NULL) {
		LOG("Improper text: %W\n", W);
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ImproperlyMadeDirection),
			"directions must be created by only the simplest possible sentences",
			"in the form 'North-north-west is a direction' only. Using adjectives, "
			"'called', 'which', and so on is not allowed. (In practice this is not "
			"too much of a restriction. I won't allow 'Clockwise is a privately-named "
			"direction.', but I will allow 'Clockwise is a direction. Clockwise "
			"is privately-named.')");
		return;
	}
	bp->term_details[0] = BPTerms__new(NULL);
	bp->term_details[1] = BPTerms__new(NULL);
	BinaryPredicates__set_index_details(bp, "room/door", "room/door");
	RTMap__set_map_schemas(bp, I);
	MAP_DATA(I)->direction_relation = bp;
}

#line 161 "inform7/if-module/Chapter 3/Map Connection Relations.w"
int MapRelations__typecheck(bp_family *self, binary_predicate *bp,
		pcalc_term *terms, kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	for (int t=0; t<2; t++)
		if ((Kinds__compatible(kinds_of_terms[t], K_room) == NEVER_MATCH) &&
			(Kinds__compatible(kinds_of_terms[t], K_door) == NEVER_MATCH)) {
			TypecheckPropositions__issue_bp_typecheck_error(bp, kinds_of_terms[0],
				kinds_of_terms[1], tck);
			return NEVER_MATCH;
		}
	return ALWAYS_MATCH;
}

#line 181 "inform7/if-module/Chapter 3/Map Connection Relations.w"
int MapRelations__assert(bp_family *self, binary_predicate *bp,
		inference_subject *infs0, parse_node *spec0,
		inference_subject *infs1, parse_node *spec1) {
	instance *o_dir = MapRelations__get_mapping_direction(bp);
	inference_subject *infs_to = infs0;
	inference_subject *infs_from = infs1;
	SpatialInferences__infer_is_room(infs_from, prevailing_mood);
	if ((prevailing_mood >= 0) && (infs_to))
		SpatialInferences__infer_is_room(infs_to, LIKELY_CE);
	Map__infer_direction(infs_from, infs_to, o_dir);
	return TRUE;
}

#line 197 "inform7/if-module/Chapter 3/Map Connection Relations.w"
void MapRelations__describe_for_index(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	WRITE("map");
}

#line 206 "inform7/if-module/Chapter 3/Map Connection Relations.w"
binary_predicate *MapRelations__get_mapping_relation(instance *dir) {
	if (dir == NULL) return NULL;
	return MAP_DATA(dir)->direction_relation;
}

#line 211 "inform7/if-module/Chapter 3/Map Connection Relations.w"
instance *MapRelations__get_mapping_direction(binary_predicate *bp) {
	if (bp == NULL) return NULL;
	instance *I;
	LOOP_OVER_INSTANCES(I, K_object)
		if (MAP_DATA(I)->direction_relation == bp)
			return I;
	return NULL;
}

#line 220 "inform7/if-module/Chapter 3/Map Connection Relations.w"
instance *MapRelations__get_mapping_relationship(parse_node *p) {
	binary_predicate *bp = Node__get_relationship(p);
	if ((bp) && (FEATURE_ACTIVE(map))) {
		instance *dir = MapRelations__get_mapping_direction(
			BinaryPredicates__get_reversal(bp));
		if (dir == NULL) dir = MapRelations__get_mapping_direction(bp);
		return dir;
	}
	return NULL;
}

#line 235 "inform7/if-module/Chapter 3/Map Connection Relations.w"
void MapRelations__create_relations(void) {
	BinaryPredicates__make_pair(spatial_bp_family,
		BPTerms__new(infs_room),
		BPTerms__new(infs_room),
		TL_IS_9031, TL_IS_9032,
		NULL, Calculus__Schemas__new("TestAdjacency(*1,*2)"),
		PreformUtilities__wording(relation_names_NTM, ADJACENCY_RELATION_NAME));
}

#line 18 "inform7/if-module/Chapter 3/Timed Rules.w"
void TimedRules__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_RULE_DEFN_NOTIFY_PLUG, TimedRules__new_rule_defn_notify);
	PluginCalls__plug(INLINE_ANNOTATION_PLUG, TimedRules__inline_annotation);
	PluginCalls__plug(PRODUCTION_LINE_PLUG, TimedRules__production_line);
#pragma clang diagnostic pop
}

#line 27 "inform7/if-module/Chapter 3/Timed Rules.w"
int TimedRules__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == INTER5_CSEQ) {
		BENCH(RTRules__annotate_timed_rules_with_usage)
		BENCH(TimedRules__check_for_unused)
	}
	return FALSE;
}

#line 35 "inform7/if-module/Chapter 3/Timed Rules.w"
int event_rule_preamble_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 39 "inform7/if-module/Chapter 3/Timed Rules.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 40 "inform7/if-module/Chapter 3/Timed Rules.w"
		case 1: *X = NO_FIXED_TIME;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 41 "inform7/if-module/Chapter 3/Timed Rules.w"
		case 2: 
{
#line 45 "inform7/if-module/Chapter 3/Timed Rules.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_AtTimeThat),
		"this seems to use 'that' where it should use 'when'",
		"assuming it's trying to apply a rule to an event. (The convention is that any "
		"rule beginning 'At' is a timed one. The time can either be a fixed time, as in "
		"'At 11:10 AM: ...', or the time when some named event takes place, as in 'At the "
		"time when the clock chimes: ...'.)");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 42 "inform7/if-module/Chapter 3/Timed Rules.w"
		case 3: 
{
#line 53 "inform7/if-module/Chapter 3/Timed Rules.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_AtWithoutTime),
		"'at' what time? No description of a time is given",
		"which means that this rule can never have effect. (The convention is that any "
		"rule beginning 'At' is a timed one. The time can either be a fixed time, as in "
		"'At 11:10 AM: ...', or the time when some named event takes place, as in 'At the "
		"time when the clock chimes: ...'.)");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 61 "inform7/if-module/Chapter 3/Timed Rules.w"
int TimedRules__new_rule_defn_notify(imperative_defn *id, rule_family_data *rfd) {
	CREATE_RFD_FEATURE_DATA(timed_rules, rfd, TimedRules__new_rfd_data);
	wording W = rfd->usage_preamble;
	if (Preform__parse_nt_against_word_range(event_rule_preamble_NTM, W, NULL, NULL)) {
		int t = most_recent_result;
		rfd->usage_preamble = EMPTY_WORDING;
		rfd->not_in_rulebook = TRUE;
		RFD_FEATURE_DATA(timed_rules, rfd)->event_time = t;
		if (t == NO_FIXED_TIME) {
			if (Wordings__nonempty(rfd->constant_name)) {
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NamedTimedEvent),
					"this rule tries to have two names at once",
					"since it has an event-like name at the front and then also a "
					"'(this is...)' name at the back. That's not allowed: `(this is ...)` "
					"cannot be used with timed rules.");
				rfd->constant_name = EMPTY_WORDING;
			}
			wording EW = GET_RW(event_rule_preamble_NTM, 1);
			EW = Articles__remove_the(EW);
			RFD_FEATURE_DATA(timed_rules, rfd)->event_name = EW;
			rfd->constant_name = EW;
		}
	}
	return FALSE;
}

#line 96 "inform7/if-module/Chapter 3/Timed Rules.w"
timed_rules_rfd_data *TimedRules__new_rfd_data(rule_family_data *rfd) {
	timed_rules_rfd_data *trfd = CREATE(timed_rules_rfd_data);
	trfd->event_time = NOT_A_TIMED_EVENT;
	trfd->event_name = EMPTY_WORDING;
	trfd->uses_as_event = NEW_LINKED_LIST(parse_node);
	return trfd;
}

#line 107 "inform7/if-module/Chapter 3/Timed Rules.w"
linked_list *TimedRules__get_uses_as_event(imperative_defn *id) {
	if (id->family != rule_idf) return NULL;
	rule_family_data *rfd = RETRIEVE_POINTER_rule_family_data(id->family_specific_data);
	return RFD_FEATURE_DATA(timed_rules, rfd)->uses_as_event;
}

#line 113 "inform7/if-module/Chapter 3/Timed Rules.w"
int TimedRules__get_timing_of_event(imperative_defn *id) {
	if (id->family != rule_idf) return NOT_A_TIMED_EVENT;
	rule_family_data *rfd = RETRIEVE_POINTER_rule_family_data(id->family_specific_data);
	if (RFD_FEATURE_DATA(timed_rules, rfd) == NULL) return NOT_A_TIMED_EVENT;
	return RFD_FEATURE_DATA(timed_rules, rfd)->event_time;
}

#line 120 "inform7/if-module/Chapter 3/Timed Rules.w"
wording TimedRules__get_wording_of_event(imperative_defn *id) {
	if (id->family != rule_idf) return EMPTY_WORDING;
	rule_family_data *rfd = RETRIEVE_POINTER_rule_family_data(id->family_specific_data);
	return RFD_FEATURE_DATA(timed_rules, rfd)->event_name;
}

#line 137 "inform7/if-module/Chapter 3/Timed Rules.w"
int TimedRules__inline_annotation(int annot, parse_node *supplied) {
	if (annot == mark_event_used_ISINC) {
		if (Rvalues__is_CONSTANT_construction(supplied, CON_rule)) {
			rule *R = Rvalues__to_rule(supplied);
			imperative_defn *id = Rules__get_imperative_definition(R);
			if (id) {
				int t = TimedRules__get_timing_of_event(id);
				if (t == NO_FIXED_TIME) {
					linked_list *L = TimedRules__get_uses_as_event(id);
					ADD_TO_LINKED_LIST(current_sentence, parse_node, L);
				} else 
{
#line 156 "inform7/if-module/Chapter 3/Timed Rules.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(supplied));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonconstantEvent));
	Problems__issue_problem_segment(
		"You wrote %1, but '%2' isn't the name of any timed event that I know of. "
		"(These need to be set up in a special way, like so - 'At the time when stuff "
		"happens: ...' creates a timed event called 'stuff happens'.)");
	Problems__issue_problem_end();

}
#line 147 "inform7/if-module/Chapter 3/Timed Rules.w"
;
			} else 
{
#line 156 "inform7/if-module/Chapter 3/Timed Rules.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(supplied));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonconstantEvent));
	Problems__issue_problem_segment(
		"You wrote %1, but '%2' isn't the name of any timed event that I know of. "
		"(These need to be set up in a special way, like so - 'At the time when stuff "
		"happens: ...' creates a timed event called 'stuff happens'.)");
	Problems__issue_problem_end();

}
#line 148 "inform7/if-module/Chapter 3/Timed Rules.w"
;
		} else 
{
#line 156 "inform7/if-module/Chapter 3/Timed Rules.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(supplied));
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NonconstantEvent));
	Problems__issue_problem_segment(
		"You wrote %1, but '%2' isn't the name of any timed event that I know of. "
		"(These need to be set up in a special way, like so - 'At the time when stuff "
		"happens: ...' creates a timed event called 'stuff happens'.)");
	Problems__issue_problem_end();

}
#line 149 "inform7/if-module/Chapter 3/Timed Rules.w"
;
		return TRUE;
	}
	return FALSE;
}

#line 169 "inform7/if-module/Chapter 3/Timed Rules.w"
void TimedRules__check_for_unused(void) {
	imperative_defn *id;
	LOOP_OVER(id, imperative_defn)
		if (TimedRules__get_timing_of_event(id) == NO_FIXED_TIME)
			if (LinkedLists__len(TimedRules__get_uses_as_event(id)) == 0) {
				current_sentence = id->at;
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnusedTimedEvent),
					"this sets up a timed event which is never used",
					"since you never use any of the phrases which could cause it. (A timed "
					"event is just a name, and it needs other instructions elsewhere before "
					"it can have any effect.)");
			}
}

#line 11 "inform7/if-module/Chapter 3/Scenes.w"
void Scenes__start(void) {
	Scenes__declare_annotations();
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_PROPERTY_NOTIFY_PLUG, Scenes__new_property_notify);
	PluginCalls__plug(NEW_INSTANCE_NOTIFY_PLUG, Scenes__new_named_instance_notify);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Scenes__new_base_kind_notify);
	PluginCalls__plug(COMPARE_CONSTANT_PLUG, Scenes__compare_CONSTANT);
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG, Scenes__make_special_meanings);
	PluginCalls__plug(NEW_RCD_NOTIFY_PLUG, Scenes__new_rcd);
#pragma clang diagnostic pop
}

#line 32 "inform7/if-module/Chapter 3/Scenes.w"
MAKE_ANNOTATION_FUNCTIONS(constant_scene, scene)

#line 34 "inform7/if-module/Chapter 3/Scenes.w"
void Scenes__declare_annotations(void) {
	Annotations__declare_type(constant_scene_ANNOT, Scenes__write_constant_scene_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_scene_ANNOT);
}
void Scenes__write_constant_scene_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_scene(p))
		WRITE(" {scene: %I}", Node__get_constant_scene(p)->as_instance);
}

#line 51 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"SCENE_TY")) {
		K_scene = new_base; return TRUE;
	}
	return FALSE;
}

#line 58 "inform7/if-module/Chapter 3/Scenes.w"
parse_node *Scenes__rvalue_from_scene(scene *val) { CONV_FROM(scene, K_scene) }
scene *Scenes__rvalue_to_scene(parse_node *spec) { CONV_TO(scene) }

#line 61 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__compare_CONSTANT(parse_node *spec1, parse_node *spec2, int *rv) {
	kind *K = Node__get_kind_of_value(spec1);
	if (Kinds__eq(K, K_scene)) {
		if (Scenes__rvalue_to_scene(spec1) == Scenes__rvalue_to_scene(spec2)) {
			*rv = TRUE;
		}
		*rv = FALSE;
		return TRUE;
	}
	return FALSE;
}

#line 77 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__new_named_instance_notify(instance *I) {
	if ((K_scene) && (Kinds__eq(Instances__to_kind(I), K_scene))) {
		Scenes__new_scene(I);
		return TRUE;
	}
	return FALSE;
}

#line 85 "inform7/if-module/Chapter 3/Scenes.w"
int notable_scene_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 99 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__new_property_notify(property *prn) {
	if (Preform__parse_nt_against_word_range(notable_scene_properties_NTM, prn->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: P_recurring = prn; break;
		}
	}
	return FALSE;
}

#line 144 "inform7/if-module/Chapter 3/Scenes.w"
scene *SC_entire_game = NULL;

#line 146 "inform7/if-module/Chapter 3/Scenes.w"
wording Scenes__get_name(scene *sc) {
	return Instances__get_name(sc->as_instance, FALSE);
}

#line 150 "inform7/if-module/Chapter 3/Scenes.w"
instance *Scenes__get_instance(scene *sc) {
	return sc->as_instance;
}

#line 166 "inform7/if-module/Chapter 3/Scenes.w"
void Scenes__new_scene(instance *I) {
	scene *sc = CREATE(scene);
	
{
#line 195 "inform7/if-module/Chapter 3/Scenes.w"
	sc->as_instance = I;
	ATTACH_FEATURE_DATA_TO_SUBJECT(scenes, I->as_subject, sc);
	wording W = Instances__get_name(I, FALSE);
	if (Preform__parse_nt_against_word_range(notable_scenes_NTM, W, NULL, NULL)) SC_entire_game = sc;

}
#line 168 "inform7/if-module/Chapter 3/Scenes.w"
;
	
{
#line 175 "inform7/if-module/Chapter 3/Scenes.w"
	sc->once_only = TRUE;
	sc->indexed = FALSE;
	sc->no_ends = 2;
	sc->start_of_play = FALSE;
	for (int end=0; end<sc->no_ends; end++) {
		sc->ends[end].anchor_condition = NULL;
		sc->ends[end].as_beat = NULL;
		sc->ends[end].anchor_connectors = NULL;
		Scenes__new_scene_rulebook(sc, end);
	}

}
#line 169 "inform7/if-module/Chapter 3/Scenes.w"
;
}

#line 172 "inform7/if-module/Chapter 3/Scenes.w"
int notable_scenes_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 203 "inform7/if-module/Chapter 3/Scenes.w"
scene *Scenes__from_named_constant(instance *I) {
	if (K_scene == NULL) return NULL;
	kind *K = Instances__to_kind(I);
	if (Kinds__eq(K, K_scene)) return FEATURE_DATA_ON_SUBJECT(scenes, I->as_subject);
	return NULL;
}

#line 210 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__is_entire_game(instance *I) {
	if ((SC_entire_game) && (Scenes__from_named_constant(I) == SC_entire_game))
		return TRUE;
	return FALSE;
}

#line 219 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__parse_scene_end_name(scene *sc, wording EW, int create) {
	for (int i=2; i<sc->no_ends; i++)
		if (Wordings__match(EW, sc->ends[i].end_names))
			return i;
	if (create) {
		int end = sc->no_ends++;
		int max = 31;
		if (TargetVMs__is_16_bit(Task__vm())) max = 15;
		if (end >= max) 
{
#line 238 "inform7/if-module/Chapter 3/Scenes.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ScenesWithTooManyEnds),
		"this scene now has too many different ways to end",
		"and will need to be simplified. (We can have up to 15 ends to a scene "
		"if the project format is for the Z-machine, and 31 for Glulx: see the "
		"project's Settings panel. Note that the ordinary 'begins' and 'ends' "
		"count as two of those, so you can only name up to 13 or 29 more specific "
		"ways for the scene to end.)");

}
#line 227 "inform7/if-module/Chapter 3/Scenes.w"

		else {
			sc->ends[end].end_names = EW;
			Scenes__new_scene_rulebook(sc, end);
			return end;
		}
	}
	return -1;
}

#line 249 "inform7/if-module/Chapter 3/Scenes.w"
void Scenes__set_beat(scene *sc, dialogue_beat *db) {
	sc->ends[0].as_beat = db;
	sc->ends[1].as_beat = db;
}

#line 257 "inform7/if-module/Chapter 3/Scenes.w"
void Scenes__new_scene_rulebook(scene *sc, int end) {
	wording RW = EMPTY_WORDING, AW = EMPTY_WORDING;
	
{
#line 274 "inform7/if-module/Chapter 3/Scenes.w"
	wording NW = Instances__get_name(sc->as_instance, FALSE);

	feed_t id = Feeds__begin();
	Feeds__feed_C_string_expanding_strings(U"when");
	Feeds__feed_wording(NW);
	Feeds__feed_C_string_expanding_strings((end==0)?U"begins":U"ends");
	if (end >= 2) Feeds__feed_wording(sc->ends[end].end_names);
	RW = Feeds__end(id);

	id = Feeds__begin();
	Feeds__feed_C_string_expanding_strings(U"when the");
	NW = Instances__get_name(sc->as_instance, FALSE);
	Feeds__feed_wording(NW);
	Feeds__feed_C_string_expanding_strings((end==0)?U"begins":U"ends");
	if (end >= 2) Feeds__feed_wording(sc->ends[end].end_names);
	AW = Feeds__end(id);

}
#line 259 "inform7/if-module/Chapter 3/Scenes.w"
;

	rulebook *rb = Rulebooks__new_automatic(RW, K_action_name,
			NO_OUTCOME, FALSE, FALSE, 0, NULL);
	Rulebooks__set_alt_name(rb, AW);
	sc->ends[end].end_rulebook = rb;

	if (end >= 2) 
{
#line 292 "inform7/if-module/Chapter 3/Scenes.w"
	wording NW = Instances__get_name(sc->as_instance, FALSE);

	TEMPORARY_TEXT(i6_code)
	feed_t id = Feeds__begin();
	Feeds__feed_C_string_expanding_strings(U"To decide if (S - ");
	Feeds__feed_wording(NW);
	Feeds__feed_C_string_expanding_strings(U") ended ");
	Feeds__feed_wording(sc->ends[end].end_names);
	Sentences__make_node(Task__syntax_tree(), Feeds__end(id), ':');

	id = Feeds__begin();
	Str__clear(i6_code);
	WRITE_TO(i6_code, " (- (scene_latest_ending-->%d == %d) -) ",
		sc->allocation_id, end);
	Feeds__feed_text_expanding_strings(i6_code);
	Sentences__make_node(Task__syntax_tree(), Feeds__end(id), '.');

	id = Feeds__begin();
	Feeds__feed_C_string_expanding_strings(U"To decide if (S - ");
	Feeds__feed_wording(NW);
	Feeds__feed_C_string_expanding_strings(U") did not end ");
	Feeds__feed_wording(sc->ends[end].end_names);
	Sentences__make_node(Task__syntax_tree(), Feeds__end(id), ':');

	id = Feeds__begin();
	Str__clear(i6_code);
	WRITE_TO(i6_code, " (- (scene_latest_ending-->%d ~= 0 or %d) -) ",
		sc->allocation_id, end);
	Feeds__feed_text_expanding_strings(i6_code);
	Sentences__make_node(Task__syntax_tree(), Feeds__end(id), '.');
	ImperativeSubtrees__accept_all();
	DISCARD_TEXT(i6_code)

}
#line 266 "inform7/if-module/Chapter 3/Scenes.w"
;
}

#line 330 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__make_special_meanings(void) {
	SpecialMeanings__declare(Scenes__begins_when_SMF, TL_IS_9033, 1);
	SpecialMeanings__declare(Scenes__ends_when_SMF, TL_IS_9034, 1);
	return FALSE;
}

#line 339 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__begins_when_SMF(int task, parse_node *V, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			Preform__parse_nt_against_word_range(np_unparsed_NTM, OW, NULL, NULL);
			parse_node *O = most_recent_result_p;
			Preform__parse_nt_against_word_range(np_unparsed_NTM, SW, NULL, NULL);
			V->next = most_recent_result_p;
			V->next->next = O;
			return TRUE;
		case PASS_1_SMFT:
			Scenes__new_scene_anchor(V, 1, 0);
			break;
		case PASS_2_SMFT:
			Scenes__new_scene_anchor(V, 2, 0);
			break;
	}
	return FALSE;
}

#line 364 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__ends_when_SMF(int task, parse_node *V, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	wording O2W = (NPs)?(NPs[2]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			Preform__parse_nt_against_word_range(np_unparsed_NTM, OW, NULL, NULL);
			parse_node *O = most_recent_result_p;
			Preform__parse_nt_against_word_range(np_unparsed_NTM, SW, NULL, NULL);
			V->next = most_recent_result_p;
			if (Wordings__nonempty(O2W)) {
				Preform__parse_nt_against_word_range(np_unparsed_NTM, O2W, NULL, NULL);
				V->next->next = most_recent_result_p;
				V->next->next->next = O;
			} else {
				V->next->next = O;
			}
			return TRUE;
		case PASS_1_SMFT:
			Scenes__new_scene_anchor(V, 1, 1);
			break;
		case PASS_2_SMFT:
			Scenes__new_scene_anchor(V, 2, 1);
			break;
	}
	return FALSE;
}

#line 396 "inform7/if-module/Chapter 3/Scenes.w"
scene *scene_end_of_which_parsed = NULL;

#line 398 "inform7/if-module/Chapter 3/Scenes.w"
int scene_ends_sentence_subject_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 414 "inform7/if-module/Chapter 3/Scenes.w"
		case 0: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 415 "inform7/if-module/Chapter 3/Scenes.w"
		case 1: 
{
#line 418 "inform7/if-module/Chapter 3/Scenes.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ScenesOnly),
		"'begins when' and 'ends when' can only be applied to scenes",
		"which have already been defined with a sentence like 'The final "
		"confrontation is a scene.'");
	*X = FALSE;*XP = NULL;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 438 "inform7/if-module/Chapter 3/Scenes.w"
int scene_ends_sentence_adverb_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 429 "inform7/if-module/Chapter 3/Scenes.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 441 "inform7/if-module/Chapter 3/Scenes.w"
int scene_ends_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 437 "inform7/if-module/Chapter 3/Scenes.w"
		case 0: 
{
#line 447 "inform7/if-module/Chapter 3/Scenes.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ScenesDisallowCalled),
		"'(called ...)' is not allowed within conditions for a scene to begin or end",
		"since calling gives only a temporary name to something, for the purpose "
		"of further instructions which immediately follow in. Here there is no room "
		"for such further instructions, so a calling would have no effect. Anyway - "
		"not allowed!");
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 438 "inform7/if-module/Chapter 3/Scenes.w"
		case 1: *X = -1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 439 "inform7/if-module/Chapter 3/Scenes.w"
		case 2: 
{
#line 456 "inform7/if-module/Chapter 3/Scenes.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ScenesNotPlay),
		"'play' is not really a scene",
		"so although you can write '... when play begins' you cannot write '... "
		"when play ends'. But there's no need to do so, anyway. When play ends, "
		"all scenes end.");
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 440 "inform7/if-module/Chapter 3/Scenes.w"
		case 3: *X = 0;scene_named_NTMV = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 441 "inform7/if-module/Chapter 3/Scenes.w"
		case 4: *X = 1;scene_named_NTMV = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 442 "inform7/if-module/Chapter 3/Scenes.w"
		case 5: *X = R[2];scene_named_NTMV = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 443 "inform7/if-module/Chapter 3/Scenes.w"
		case 6: 
{
#line 464 "inform7/if-module/Chapter 3/Scenes.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ScenesUnknownEnd),
		"that's not one of the known ends for that scene",
		"which must be declared with something like 'Confrontation ends happily "
		"when...' or 'Confrontation ends tragically when...'.");
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 444 "inform7/if-module/Chapter 3/Scenes.w"
		case 7: *X = -2;parse_node_cond_NTMV = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 463 "inform7/if-module/Chapter 3/Scenes.w"
int scene_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 475 "inform7/if-module/Chapter 3/Scenes.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 476 "inform7/if-module/Chapter 3/Scenes.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 478 "inform7/if-module/Chapter 3/Scenes.w"
int scene_name_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 479 "inform7/if-module/Chapter 3/Scenes.w"
		case 0: 
{
#line 482 "inform7/if-module/Chapter 3/Scenes.w"
	instance *I = most_recent_result_p;
	if (Instances__of_kind(I, K_scene) == FALSE) return FALSE;
	scene_end_of_which_parsed = Scenes__from_named_constant(I);
	*XP = scene_end_of_which_parsed;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 500 "inform7/if-module/Chapter 3/Scenes.w"
int scene_end_name_NTMR(wording W, int *X, void **XP) {

#line 493 "inform7/if-module/Chapter 3/Scenes.w"
	int end = Scenes__parse_scene_end_name(scene_end_of_which_parsed, W, FALSE);
	if (end < 0) { return FALSE;; }
	*X = end;;
	return TRUE;
}

#line 499 "inform7/if-module/Chapter 3/Scenes.w"
int scene_end_name_creating_NTMR(wording W, int *X, void **XP) {

#line 500 "inform7/if-module/Chapter 3/Scenes.w"
	int end = Scenes__parse_scene_end_name(scene_end_of_which_parsed, W, TRUE);
	*X = end;;
	return TRUE;
}

#line 513 "inform7/if-module/Chapter 3/Scenes.w"
void Scenes__new_scene_anchor(parse_node *p, int phase, int given_end) {
	scene *this_scene = NULL; 
	int end = -1; 

	scene *other_scene = NULL; 
	int other_end = -1; 
	parse_node *external_condition = NULL; 
	int when_play_begins = FALSE; 

	wording SW = Node__get_text(p->next); 
	wording EW = EMPTY_WORDING; 
	wording CW = EMPTY_WORDING; 
	if (p->next->next->next) {
		EW = Node__get_text(p->next->next);
		CW = Node__get_text(p->next->next->next);
	} else {
		CW = Node__get_text(p->next->next);
	}

	
{
#line 578 "inform7/if-module/Chapter 3/Scenes.w"
	Preform__parse_nt_against_word_range(scene_ends_sentence_subject_NTM, SW, NULL, NULL);
	if (most_recent_result == FALSE) return;
	this_scene = most_recent_result_p;
	scene_end_of_which_parsed = this_scene;

	if (Wordings__nonempty(EW)) {
		Preform__parse_nt_against_word_range(scene_ends_sentence_adverb_NTM, EW, NULL, NULL);
		end = most_recent_result;
	} else end = given_end;
	if (end < 0) return; 

}
#line 532 "inform7/if-module/Chapter 3/Scenes.w"
;
	if ((this_scene == NULL) || (end < 0)) internal_error("scene misparsed");

	if (phase == 2) {
		
{
#line 590 "inform7/if-module/Chapter 3/Scenes.w"
	if (Preform__parse_nt_against_word_range(scene_ends_sentence_object_NTM, CW, NULL, NULL)) {
		int end = most_recent_result;
		switch (end) {
			case -2: external_condition = parse_node_cond_NTMV; break;
			case -1: when_play_begins = TRUE; break;
			default: other_end = end; other_scene = scene_named_NTMV; break;
		}
	} else external_condition = Specifications__new_UNKNOWN(CW);

}
#line 536 "inform7/if-module/Chapter 3/Scenes.w"
;
		if ((this_scene == SC_entire_game) && (external_condition == NULL)) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_EntireGameHardwired),
				"the special 'Entire Game' scene cannot have its start or end modified",
				"because it is a built-in scene designed to be going on whenever there "
				"is play going on in the story.");
		} else if (when_play_begins)
			
{
#line 554 "inform7/if-module/Chapter 3/Scenes.w"
	this_scene->start_of_play = TRUE;

}
#line 544 "inform7/if-module/Chapter 3/Scenes.w"

		else if (other_scene)
			
{
#line 570 "inform7/if-module/Chapter 3/Scenes.w"
	scene_connector *scon = CREATE(scene_connector);
	scon->connect_to = other_scene;
	scon->end = other_end;
	scon->where_said = current_sentence;
	scon->next = this_scene->ends[end].anchor_connectors;
	this_scene->ends[end].anchor_connectors = scon;

}
#line 546 "inform7/if-module/Chapter 3/Scenes.w"

		else if (external_condition)
			
{
#line 557 "inform7/if-module/Chapter 3/Scenes.w"
	if (this_scene->ends[end].anchor_condition)
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ScenesOversetEnd),
			"you have already told me a condition for when that happens",
			"and although a scene can be linked to the beginning or ending "
			"of any number of other scenes, it can only have a single "
			"condition such as 'when the player is in the Dining Car' "
			"to trigger it from outside the scene machinery.");

	this_scene->ends[end].anchor_condition = external_condition;
	this_scene->ends[end].anchor_condition_set = current_sentence;

}
#line 548 "inform7/if-module/Chapter 3/Scenes.w"

		else internal_error("failed to obtain an anchor condition");
	}
}

#line 553 "inform7/if-module/Chapter 3/Scenes.w"
int s_scene_description_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 607 "inform7/if-module/Chapter 3/Scenes.w"
		case 0: 
{
#line 610 "inform7/if-module/Chapter 3/Scenes.w"
	if (K_scene == NULL) return FALSE;
	parse_node *spec = RP[1];
	instance *I = Rvalues__to_instance(spec);
	if (((I) && (Instances__of_kind(I, K_scene))) ||
		((Specifications__is_description(spec)) &&
			(Kinds__eq(Specifications__to_kind(spec), K_scene)))) {
		*XP = spec;;
	} else return FALSE;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 629 "inform7/if-module/Chapter 3/Scenes.w"
scenes_rcd_data *Scenes__new_rcd_data(id_runtime_context_data *idrcd) {
	scenes_rcd_data *srd = CREATE(scenes_rcd_data);
	srd->during_scene = NULL;
	return srd;
}

#line 635 "inform7/if-module/Chapter 3/Scenes.w"
int Scenes__new_rcd(id_runtime_context_data *idrcd) {
	CREATE_RCD_FEATURE_DATA(scenes, idrcd, Scenes__new_rcd_data)
	return FALSE;
}

#line 640 "inform7/if-module/Chapter 3/Scenes.w"
void Scenes__set_rcd_spec(id_runtime_context_data *idrcd, parse_node *to_match) {
	scenes_rcd_data *srcd = RCD_FEATURE_DATA(scenes, idrcd);
	if (srcd) {
		srcd->during_scene = to_match;
	}
}

#line 647 "inform7/if-module/Chapter 3/Scenes.w"
parse_node *Scenes__get_rcd_spec(id_runtime_context_data *idrcd) {
	scenes_rcd_data *srcd = RCD_FEATURE_DATA(scenes, idrcd);
	if (srcd) return srcd->during_scene;
	return NULL;
}

#line 659 "inform7/if-module/Chapter 3/Scenes.w"
scene *Scenes__rcd_scene(id_runtime_context_data *idrcd) {
	if (idrcd == NULL) return NULL;
	scenes_rcd_data *srcd = RCD_FEATURE_DATA(scenes, idrcd);
	if (srcd) {
		if (Rvalues__is_rvalue(srcd->during_scene)) {
			instance *q = Rvalues__to_instance(srcd->during_scene);
			if (q) return Scenes__from_named_constant(q);
		}
	}
	return NULL;
}

#line 674 "inform7/if-module/Chapter 3/Scenes.w"
wording Scenes__during_wording(id_runtime_context_data *idrcd) {
	if (idrcd) {
		scenes_rcd_data *srcd = RCD_FEATURE_DATA(scenes, idrcd);
		if (srcd) return Node__get_text(srcd->during_scene);
	}
	return EMPTY_WORDING;
}

#line 11 "inform7/if-module/Chapter 3/The Score.w"
void TheScore__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(PRODUCTION_LINE_PLUG, TheScore__production_line);
	PluginCalls__plug(NEW_VARIABLE_NOTIFY_PLUG, TheScore__new_variable_notify);
#pragma clang diagnostic pop
}

#line 19 "inform7/if-module/Chapter 3/The Score.w"
int TheScore__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == MODEL_CSEQ) {
		BENCH(TheScore__max_score_and_ranking_table);
	}
	return FALSE;
}

#line 26 "inform7/if-module/Chapter 3/The Score.w"
int notable_scoring_variables_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 45 "inform7/if-module/Chapter 3/The Score.w"
int TheScore__new_variable_notify(nonlocal_variable *var) {
	if (Preform__parse_nt_against_word_range(notable_scoring_variables_NTM, var->name, NULL, NULL)) {
		switch(most_recent_result) {
			case 0:
				score_VAR = var;
				RTVariables__make_initialisable(score_VAR);
				break;
			case 1:
				max_score_VAR = var;
				RTVariables__make_initialisable(max_score_VAR);
				break;
		}
	}
	return FALSE;
}

#line 61 "inform7/if-module/Chapter 3/The Score.w"
int rankings_table_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 78 "inform7/if-module/Chapter 3/The Score.w"
table *the_ranking_table = NULL;

#line 80 "inform7/if-module/Chapter 3/The Score.w"
void TheScore__max_score_and_ranking_table(void) {
	table *t = NULL;
	LOOP_OVER(t, table)
		if ((Preform__parse_nt_against_word_range(rankings_table_name_NTM, t->table_name_text, NULL, NULL)) &&
			(Tables__get_no_columns(t) >= 2) &&
			(Kinds__eq(Tables__kind_of_ith_column(t, 0), K_number)) &&
			(Kinds__eq(Tables__kind_of_ith_column(t, 1), K_text)))
			the_ranking_table = t;
	if (the_ranking_table) {
		global_compilation_settings.ranking_table_given = TRUE;
		parse_node *PN = Tables__cells_in_ith_column(the_ranking_table, 0);
		while ((PN != NULL) && (PN->next != NULL)) PN = PN->next;
		if ((PN != NULL) && (max_score_VAR) &&
			(VariableSubjects__has_initial_value_set(max_score_VAR) == FALSE))
			Assertions__PropertyKnowledge__initialise_global_variable(
				max_score_VAR, Node__get_evaluation(PN));
	}
}

#line 99 "inform7/if-module/Chapter 3/The Score.w"
table *TheScore__ranking_table(void) {
	return the_ranking_table;
}

#line 12 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
void MappingHints__traverse_for_map_parameters(void) {
	SyntaxTree__traverse(Task__syntax_tree(), MappingHints__look_for_map_parameters);
}

#line 16 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
void MappingHints__look_for_map_parameters(parse_node *p) {
	if ((Node__get_type(p) == SENTENCE_NT) && (p->down)) {
		MajorNodes__try_special_meaning(TRAVERSE_FOR_MAP1_SMFT, p->down);
	}
}

#line 23 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
parse_node *index_map_with_p = NULL;

#line 25 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int MappingHints__index_map_with_SMF(int task, parse_node *V, wording *NPs) {
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			Preform__parse_nt_against_word_range(np_articled_list_NTM, OW, NULL, NULL);
			V->next = most_recent_result_p;
			return TRUE;
		case TRAVERSE_FOR_MAP1_SMFT:
			MappingHints__new_map_hint_sentence(V->next);
			break;
	}
	return FALSE;
}

#line 39 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int direction_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 44 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = R[1];*XP = RP[1];; if (Instances__of_kind(RP[1], K_direction) == FALSE) return FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 56 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int index_map_sentence_subject_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 56 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = EPSFILE_IMW;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 57 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = MAPPED_AS_IMW;instance_x_NTMV = RP[1];instance_y_NTMV = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 58 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 2: 
{
#line 73 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	StandardProblems__map_problem(_p_(PM_MapDirectionClue),
		index_map_with_p, "You can only say 'Index map with D mapped as E.' "
		"when D and E are directions.");
	*X = NO_IMW;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 59 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 3: *X = MAPPED_IMW;instance_x_NTMV = RP[1];instance_y_NTMV = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 60 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 4: 
{
#line 79 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	StandardProblems__map_problem(_p_(PM_MapPlacement),
		index_map_with_p, "The map placement hint should either have the form 'Index map with X "
		"mapped east of Y' or 'Index map with X mapped above/below Y'.");
	*X = NO_IMW;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 61 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 5: *X = MappingHints__setting(R[1]);scoping_NTMV = R[1];msvtype_NTMV = R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 62 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 6: 
{
#line 85 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	StandardProblems__map_problem(_p_(PM_MapSettingTooLong),
		index_map_with_p, "The value supplied has to be a single item, a number, a word "
		"or some text in double-quotes: this looks too long to be right.");
	*X = NO_IMW;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 63 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 7: 
{
#line 91 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	
{
#line 395 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	StandardProblems__map_problem(_p_(PM_MapSettingOfUnknown),
		index_map_with_p, "The parameter has to be 'of' either 'the first room' "
		"or a specific named room (beware ambiguities!) or "
		"a level such as 'level 0' (the first room is by "
		"definition on level 0), or a region, or a kind of room.");

}
#line 91 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;
	*X = NO_IMW;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 64 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 8: *X = RUBRIC_IMW;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 65 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 9: 
{
#line 95 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	StandardProblems__map_problem(_p_(PM_MapHintUnknown),
		index_map_with_p, "The general form for this is 'Index map with ...' and then a "
		"list of clues, such as 'the Ballroom mapped east of the Terrace', "
		"or 'room-size of the Ballroom set to 100'.");
	*X = NO_IMW;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 67 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_positioning_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 68 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = TRUE;*XP = RP[2];instance_dir_NTMV = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 69 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = TRUE;*XP = RP[1];instance_dir_NTMV = I_up;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 70 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 2: *X = TRUE;*XP = RP[1];instance_dir_NTMV = I_down;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 102 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int MappingHints__setting(int N) {
	if (N == NO_IMW) return N;
	return SETTING_IMW;
}

#line 107 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_setting_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 119 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = R[2];inchar32_t_partext_NTMV = RP[1];parindex_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 120 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = ENTIRE_MAP_SCOPE;inchar32_t_partext_NTMV = RP[1];parindex_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 121 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 2: 
{
#line 153 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	StandardProblems__map_problem(_p_(PM_MapSettingUnknown),
		index_map_with_p, "The parameter has to be one of the fixed named set given in "
		"the documentation, like 'room-name'. All parameters are one "
		"word, but many are hyphenated. (Also, note that 'colour' has the "
		"Canadian/English spelling, not the American one 'color'.)");
	*X = NO_IMW;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 123 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_setting_scope_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 124 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 125 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 127 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_setting_scope_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 128 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = FIRST_ROOM_MAP_SCOPE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 129 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = LEVEL_MAP_SCOPE;level_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 130 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 2: *X = KIND_MAP_SCOPE;kind_kscope_NTMV = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 131 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 3: *X = INSTANCE_MAP_SCOPE;instance_iscope_NTMV = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 146 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_parameter_NTMR(wording W, int *X, void **XP) {

#line 142 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	int i;
	inchar32_t *parameter_name = Lexer__word_text(Wordings__first_wn(W));
	if ((Wordings__length(W) == 1) &&
		((i = ConfigureIndexMap__get_map_variable_index_from_wchar(parameter_name))>=0)) {
		*X = i;*XP = parameter_name;;
		return TRUE;
	}
	return FALSE;;
}

#line 152 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_setting_value_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 166 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = INT_MDT;msvalue_NTMV = R[1];msword_NTMV = Wordings__first_wn(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 167 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = TEXT_MDT;msvalue_NTMV = R[1];msword_NTMV = Wordings__first_wn(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 168 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 2: *X = BOOL_MDT;msvalue_NTMV = R[1];msword_NTMV = Wordings__first_wn(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 169 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 3: *X = OFF_MDT;msvalue_NTMV = R[1];msword_NTMV = Wordings__first_wn(W);; if (R[1] == ERRONEOUS_OFFSET_VALUE) return FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 170 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 4: *X = -1;msword_NTMV = Wordings__first_wn(W);/* leads to a problem message later */;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 172 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_setting_boolean_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 173 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 174 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 187 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_offset_NTMR(wording W, int *X, void **XP) {

#line 183 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	*X = MappingHints__parse_eps_map_offset(W);;
	return TRUE;
}

#line 187 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int map_rubric_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 193 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 0: *X = RUBRIC_SIZE;rsize_NTMV = R[1];edge_NTMV = Wordings__first_wn(map_rubric_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 194 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 1: *X = RUBRIC_FONT;rfont_NTMV = R[1];edge_NTMV = Wordings__first_wn(map_rubric_NTM->range_result[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 195 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 2: *X = RUBRIC_COLOUR;rcol_NTMV = R[1];edge_NTMV = Wordings__first_wn(map_rubric_NTM->range_result[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 196 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 3: *X = RUBRIC_OFFSET;roff_NTMV = R[1];edge_NTMV = Wordings__first_wn(map_rubric_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 197 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
		case 4: *X = RUBRIC_POSITION;roff_NTMV = R[1];edge_NTMV = Wordings__first_wn(map_rubric_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 220 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
void MappingHints__new_map_hint_sentence(parse_node *p) {
	if (Node__get_type(p) == AND_NT) {
		MappingHints__new_map_hint_sentence(p->down);
		MappingHints__new_map_hint_sentence(p->down->next);
		return;
	}
	current_sentence = p;
	index_map_with_p = p;

	Preform__parse_nt_against_word_range(index_map_sentence_subject_NTM, Node__get_text(p), NULL, NULL);
	switch (most_recent_result) {
		case EPSFILE_IMW: write_EPS_format_map = TRUE;
			break;
		case MAPPED_AS_IMW: 
{
#line 246 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	MappingHints__map_direction_as_if(instance_x_NTMV, instance_y_NTMV);

}
#line 233 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;
			break;
		case MAPPED_IMW: 
{
#line 249 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	if (Instances__of_kind(instance_dir_NTMV, K_direction) == FALSE) {
		StandardProblems__map_problem(_p_(PM_MapPlacementDirection),
			p, "The direction given as a hint for map placement wasn't "
			"one that I know of.");
		return;
	}

	instance *I = instance_x_NTMV;
	instance *I2 = instance_y_NTMV;
	instance *exit = instance_dir_NTMV;

	if ((I == NULL) || (Spatial__object_is_a_room(I) == FALSE)) {
		StandardProblems__map_problem(_p_(PM_MapFromNonRoom),
			p, "The first-named thing must be a room (beware ambiguities!).");
		return;
	}
	if ((I2 == NULL) || (Spatial__object_is_a_room(I2) == FALSE)) {
		StandardProblems__map_problem(_p_(PM_MapToNonRoom),
			p, "The second-named thing must be a room (beware ambiguities!).");
		return;
	}
	if (SpatialMap__direction_is_lateral(MAP_DATA(exit)->direction_index, NULL) == FALSE) {
		StandardProblems__map_problem(_p_(PM_MapNonLateral),
			p, "The direction given as a hint for map placement must be "
			"a lateral direction (not up, down, above, below, inside "
			"or outside).");
		return;
	}
	MappingHints__map_next_to(I, exit, I2);

}
#line 235 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;
			break;
		case SETTING_IMW: 
{
#line 348 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	int scope_level = 1000000;
	instance *scope_I = NULL;
	kind *scope_k = NULL;
	
{
#line 357 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	int bad_scope = FALSE;
	switch (scoping_NTMV) {
		case FIRST_ROOM_MAP_SCOPE: {
			instance *first = Spatial__get_benchmark_room();
			if (first) scope_I = first;
			break;
		}
		case LEVEL_MAP_SCOPE:
			scope_level = level_NTMV;
			break;
		case KIND_MAP_SCOPE:
			scope_k = kind_kscope_NTMV;
			if (Kinds__Behaviour__is_subkind_of_object(scope_k) == FALSE) scope_k = NULL;
			if ((scope_k) &&
				((Kinds__Behaviour__is_object_of_kind(scope_k, K_room)) ||
					(Kinds__Behaviour__is_object_of_kind(scope_k, K_region)))) {
				LOGIF(SPATIAL_MAP, "Setting for kind %u\n", scope_k);
			} else bad_scope = TRUE;
			break;
		case INSTANCE_MAP_SCOPE:
			if ((Spatial__object_is_a_room(instance_iscope_NTMV)) ||
				(Regions__object_is_a_region(instance_iscope_NTMV)))
				scope_I = instance_iscope_NTMV;
			if (scope_I) {
				LOGIF(SPATIAL_MAP, "Setting for object $O\n", scope_I);
			} else bad_scope = TRUE;
			break;
		case ENTIRE_MAP_SCOPE:
			scope_k = K_room;
			break;
	}

	if (bad_scope) {
		
{
#line 395 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	StandardProblems__map_problem(_p_(PM_MapSettingOfUnknown),
		index_map_with_p, "The parameter has to be 'of' either 'the first room' "
		"or a specific named room (beware ambiguities!) or "
		"a level such as 'level 0' (the first room is by "
		"definition on level 0), or a region, or a kind of room.");

}
#line 390 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;
		return;
	}

}
#line 351 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;
	inchar32_t *parameter_name = inchar32_t_partext_NTMV;
	int index_of_parameter = parindex_NTMV;
	
{
#line 402 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	int type_wanted = ConfigureIndexMap__type_of_parameter(index_of_parameter);
	int type_found = msvtype_NTMV;
	char *i_wanted_a = "";
	int wn = msword_NTMV;
	switch(type_wanted) {
		case INT_MDT: i_wanted_a = "an integer";
			if (type_found == INT_MDT) {
				MappingHints__put_mp(parameter_name, scope_level, scope_I, scope_k, NULL, msvalue_NTMV);
				return;
			}
			break;
		case OFF_MDT: i_wanted_a = "an offset in the form 34&-450";
			if (type_found == OFF_MDT) {
				MappingHints__put_mp(parameter_name, scope_level, scope_I, scope_k, NULL, msvalue_NTMV);
				return;
			}
			break;
		case BOOL_MDT: i_wanted_a = "'on' or 'off'";
			if (type_found == BOOL_MDT) {
				MappingHints__put_mp(parameter_name, scope_level, scope_I, scope_k, NULL, msvalue_NTMV);
				return;
			}
			break;
		case TEXT_MDT: i_wanted_a = "some text in double-quotes";
			if (type_found == TEXT_MDT) {
				Word__dequote(wn);
				MappingHints__put_mp(parameter_name, scope_level, scope_I, scope_k, Lexer__word_text(wn), 0);
				return;
			}
			break;
		case FONT_MDT: i_wanted_a = "a font name in double-quotes";
			if (type_found == TEXT_MDT) {
				Word__dequote(wn);
				MappingHints__put_mp(parameter_name, scope_level, scope_I, scope_k, Lexer__word_text(wn), 0);
				return;
			}
			break;
		case COL_MDT: i_wanted_a = "a colour name in double-quotes";
			if (type_found == TEXT_MDT) {
				Word__dequote(wn);
				inchar32_t *col = HTML__translate_colour_name(Lexer__word_text(wn));
				if (col) {
					MappingHints__put_mp(parameter_name, scope_level, scope_I, scope_k, col, 0);
					return;
				}
			}
			break;
		default: internal_error("Unexpected map parameter data type");
	}
	StandardProblems__map_problem_wanted_but(_p_(PM_MapSettingTypeFailed),
		p, i_wanted_a, wn);

}
#line 354 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;

}
#line 237 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;
			break;
		case RUBRIC_IMW:
			
{
#line 280 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	wording RW = GET_RW(index_map_sentence_subject_NTM, 1);
	wording RESTW = GET_RW(index_map_sentence_subject_NTM, 2);
	Word__dequote(Wordings__first_wn(RW));
	inchar32_t *annotation =  Lexer__word_text(Wordings__first_wn(RW));
	int point_size = 12; 
	inchar32_t *font = U"<font>"; 
	inchar32_t *colour = U"000000"; 
	int at_offset = 10001; 
	instance *offset_from = NULL;
	int i = Wordings__first_wn(RESTW);
	while (i <= Wordings__last_wn(RESTW)) {
		if (Preform__parse_nt_against_word_range(map_rubric_NTM, Wordings__from(RESTW, i), NULL, NULL)) {
			i = edge_NTMV;
			switch (most_recent_result) {
				case RUBRIC_SIZE:
					point_size = rsize_NTMV;
					break;
				case RUBRIC_FONT:
					Word__dequote(rfont_NTMV);
					font = Lexer__word_text(rfont_NTMV);
					break;
				case RUBRIC_COLOUR:
					
{
#line 317 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	Word__dequote(rcol_NTMV);
	inchar32_t *thec = HTML__translate_colour_name(Lexer__word_text(rcol_NTMV));
	if (thec == NULL) {
		StandardProblems__map_problem(_p_(PM_MapUnknownColour), p, "There's no such map colour.");
		return;
	}
	colour = thec;

}
#line 302 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
; break;
				case RUBRIC_OFFSET:
				case RUBRIC_POSITION:
					
{
#line 326 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
	if (roff_NTMV == ERRONEOUS_OFFSET_VALUE) {
		StandardProblems__map_problem(_p_(PM_MapUnknownOffset), p, "There's no such offset.");
		return;
	}
	at_offset = roff_NTMV;

	if (most_recent_result == RUBRIC_OFFSET) {
		wording RW = Wordings__from(Node__get_text(p), i);
		instance *I = NULL;
		if (Preform__parse_nt_against_word_range(instance_of_object_NTM, RW, NULL, NULL)) I = most_recent_result_p;
		i = Wordings__last_wn(RESTW) + 1;
		if (I == NULL) {
			StandardProblems__map_problem(_p_(PM_MapUnknownOffsetBase),
				p, "There's no such room to be offset from.");
			return;
		}
		offset_from = I;
	}

}
#line 305 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
; break;
			}
		} else {
			StandardProblems__map_problem(_p_(PM_MapBadRubric),
				p, "Unfortunately the details of that rubric seem to be "
				"in error (a lame message, but an accurate one).");
			break;
		}
	}
	MappingHints__make_rubric(annotation, point_size, font, colour, at_offset, offset_from);

}
#line 240 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
;
			break;
	}
}

#line 478 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
mapping_hint *MappingHints__new_hint(void) {
	mapping_hint *hint = CREATE(mapping_hint);
	hint->from = NULL;
	hint->to = NULL;
	hint->dir = NULL;
	hint->as_dir = NULL;
	hint->name = NULL;
	hint->scope_level = 1000000;
	hint->scope_I = NULL;
	hint->put_string = NULL;
	hint->put_integer = 0;
	hint->is_integer = TRUE;

	hint->annotation = NULL;
	hint->point_size = 0;
	hint->font = NULL;
	hint->colour = NULL;
	hint->at_offset = 0;
	hint->offset_from = NULL;

	return hint;
}

#line 501 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
void MappingHints__map_direction_as_if(instance *I, instance *I2) {
	mapping_hint *hint = MappingHints__new_hint();
	hint->dir = I; hint->as_dir = I2;
}

#line 506 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
void MappingHints__map_next_to(instance *I, instance *exit, instance *I2) {
	mapping_hint *hint = MappingHints__new_hint();
	hint->dir = exit; hint->from = I; hint->to = I2;
}

#line 511 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int MappingHints__obj_in_region(instance *I, instance *reg) {
	if ((I == NULL) || (reg == NULL)) return FALSE;
	if (Regions__enclosing(I) == reg) return TRUE;
	return MappingHints__obj_in_region(Regions__enclosing(I), reg);
}

#line 517 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
void MappingHints__put_mp(inchar32_t *name, int scope_level, instance *scope_I,
	kind *scope_k, inchar32_t *put_string, int put_integer) {
	if (scope_I) {
		if (Regions__object_is_a_region(scope_I)) {
			instance *rm;
			LOOP_OVER_INSTANCES(rm, K_room)
				if (MappingHints__obj_in_region(rm, scope_I))
					MappingHints__put_mp(name, scope_level, rm, NULL, put_string, put_integer);
			return;
		}
		if (Spatial__object_is_a_room(scope_I) == FALSE) return;
	}
	if (scope_k) {
		instance *I;
		LOOP_OVER_INSTANCES(I, scope_k)
			MappingHints__put_mp(name, scope_level, I, NULL, put_string, put_integer);
		return;
	}

	mapping_hint *hint = MappingHints__new_hint();
	hint->name = name;
	hint->scope_level = scope_level;
	hint->scope_I = scope_I;
	hint->put_string = put_string;
	if (put_string) hint->is_integer = FALSE;
	hint->put_integer = put_integer;
}

#line 545 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
void MappingHints__make_rubric(inchar32_t *annotation, int point_size, inchar32_t *font,
	inchar32_t *colour, int at_offset, instance *offset_from) {
	mapping_hint *hint = MappingHints__new_hint();
	hint->annotation = annotation;
	hint->point_size = point_size;
	hint->font = font;
	hint->colour = colour;
	hint->at_offset = at_offset;
	hint->offset_from = offset_from;
}

#line 565 "inform7/if-module/Chapter 3/Mapping Hint Requests.w"
int MappingHints__parse_eps_map_offset(wording W) {
	TEMPORARY_TEXT(offs)
	WRITE_TO(offs, "%W", Wordings__one_word(Wordings__first_wn(W)));
	if (Str__len(offs) >= 30) return ERRONEOUS_OFFSET_VALUE;
	match_results mr = Regexp__create_mr();
	int xbit = 0, ybit = 0;
	if (Regexp__match(&mr, offs, U"(%c*?)&(%c*)")) {
		xbit = Str__atoi(mr.exp[0], 0), ybit = Str__atoi(mr.exp[1], 0);
		Regexp__dispose_of(&mr);
	} else return ERRONEOUS_OFFSET_VALUE;
	DISCARD_TEXT(offs)
	return xbit + ybit*10000;
}

#line 31 "inform7/if-module/Chapter 4/Actions Plugin.w"
void ActionsPlugin__start(void) {
	ActionsNodes__nodes_and_annotations();

#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG, ActionsPlugin__make_special_meanings);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, ARvalues__new_base_kind_notify);
	PluginCalls__plug(COMPARE_CONSTANT_PLUG, ARvalues__compare_CONSTANT);
	PluginCalls__plug(COMPILE_CONSTANT_PLUG, CompileRvalues__action_kinds);
	PluginCalls__plug(COMPILE_CONDITION_PLUG, AConditions__compile_condition);
	PluginCalls__plug(CREATION_PLUG, ActionsNodes__creation);
	PluginCalls__plug(UNUSUAL_PROPERTY_VALUE_PLUG, ActionsNodes__unusual_property_value_node);
	PluginCalls__plug(OFFERED_PROPERTY_PLUG, ActionVariables__actions_offered_property);
	PluginCalls__plug(OFFERED_SPECIFICATION_PLUG, ActionsPlugin__actions_offered_specification);
	PluginCalls__plug(TYPECHECK_EQUALITY_PLUG, ARvalues__actions_typecheck_equality);
	PluginCalls__plug(PLACE_RULE_PLUG, Actions__place_rule);
	PluginCalls__plug(RULE_PLACEMENT_NOTIFY_PLUG, Actions__rule_placement_notify);
	PluginCalls__plug(PRODUCTION_LINE_PLUG, ActionsPlugin__production_line);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, ActionsPlugin__complete_model);
	PluginCalls__plug(COMPILE_TEST_HEAD_PLUG, RTRules__actions_compile_test_head);
	PluginCalls__plug(COMPILE_TEST_TAIL_PLUG, RTRules__actions_compile_test_tail);
	PluginCalls__plug(NEW_RCD_NOTIFY_PLUG, ActionRules__new_rcd);
#pragma clang diagnostic pop

	Vocabulary__set_flags(Vocabulary__entry_for_text(U"doing"), ACTION_PARTICIPLE_MC);
	Vocabulary__set_flags(Vocabulary__entry_for_text(U"asking"), ACTION_PARTICIPLE_MC);
}

#line 59 "inform7/if-module/Chapter 4/Actions Plugin.w"
int ActionsPlugin__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == INTER1_CSEQ) {
		BENCH(RTActions__compile);
		BENCH(RTNamedActionPatterns__compile);
	}
	return FALSE;
}

#line 67 "inform7/if-module/Chapter 4/Actions Plugin.w"
int waiting_action_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 90 "inform7/if-module/Chapter 4/Actions Plugin.w"
void ActionsPlugin__notice_new_action_name(action_name *an) {
	if (Preform__parse_nt_against_word_range(waiting_action_NTM, ActionNameNames__tensed(an, IS_TENSE), NULL, NULL)) {
		if (waiting_action == NULL) waiting_action = an;
	}
	PluginCalls__new_action_notify(an);
}

#line 97 "inform7/if-module/Chapter 4/Actions Plugin.w"
action_name *ActionsPlugin__default_action_name(void) {
	if (waiting_action == NULL) internal_error("wait action not ready");
	return waiting_action;
}

#line 106 "inform7/if-module/Chapter 4/Actions Plugin.w"
int ActionsPlugin__actions_offered_specification(parse_node *owner, wording W) {
	if (Rvalues__is_CONSTANT_of_kind(owner, K_action_name)) {
		RTActions__actions_set_specification_text(
			ARvalues__to_action_name(owner), Wordings__first_wn(W));
		return TRUE;
	}
	return FALSE;
}

#line 121 "inform7/if-module/Chapter 4/Actions Plugin.w"
property *P_action_bitmap = NULL;

#line 123 "inform7/if-module/Chapter 4/Actions Plugin.w"
int ActionsPlugin__complete_model(int stage) {
	if (stage == WORLD_STAGE_V) {
		P_action_bitmap = ValueProperties__new_nameless(TL_IS_9035, K_value);
		Hierarchy__make_available(RTProperties__iname(P_action_bitmap));

		instance *I;
		LOOP_OVER_INSTANCES(I, K_object) {
			inference_subject *subj = Instances__as_subject(I);
			
{
#line 140 "inform7/if-module/Chapter 4/Actions Plugin.w"
	if ((K_room == NULL) ||
		(InferenceSubjects__is_within(subj, KindSubjects__from_kind(K_room)) == FALSE)) {
		parse_node *S = RTActionBitmaps__compile_action_bitmap_property(subj);
		ValueProperties__assert(P_action_bitmap, subj, S, CERTAIN_CE);
	}

}
#line 131 "inform7/if-module/Chapter 4/Actions Plugin.w"
;
		}
		inference_subject *subj = KindSubjects__from_kind(K_thing);
		
{
#line 140 "inform7/if-module/Chapter 4/Actions Plugin.w"
	if ((K_room == NULL) ||
		(InferenceSubjects__is_within(subj, KindSubjects__from_kind(K_room)) == FALSE)) {
		parse_node *S = RTActionBitmaps__compile_action_bitmap_property(subj);
		ValueProperties__assert(P_action_bitmap, subj, S, CERTAIN_CE);
	}

}
#line 134 "inform7/if-module/Chapter 4/Actions Plugin.w"
;
	}
	return FALSE;
}

#line 155 "inform7/if-module/Chapter 4/Actions Plugin.w"
int ActionsPlugin__make_special_meanings(void) {
	SpecialMeanings__declare(ActionsPlugin__new_action_SMF, TL_IS_9036, 2);
	return FALSE;
}

#line 160 "inform7/if-module/Chapter 4/Actions Plugin.w"
action_name *an_being_parsed = NULL;
int ActionsPlugin__new_action_SMF(int task, parse_node *V, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT: 
{
#line 172 "inform7/if-module/Chapter 4/Actions Plugin.w"
	if (Preform__parse_nt_against_word_range(new_action_sentence_object_NTM, OW, NULL, NULL)) {
		if (most_recent_result == FALSE) return FALSE;
		parse_node *O = most_recent_result_p;
		Preform__parse_nt_against_word_range(np_unparsed_NTM, SW, NULL, NULL);
		V->next = most_recent_result_p;
		V->next->next = O;
		return TRUE;
	}

}
#line 165 "inform7/if-module/Chapter 4/Actions Plugin.w"
; break;
		case PASS_1_SMFT: 
{
#line 213 "inform7/if-module/Chapter 4/Actions Plugin.w"
	if ((V->next) && (V->next->next))
		if (Preform__parse_nt_against_word_range(action_sentence_subject_NTM, Node__get_text(V->next), NULL, NULL)) {
			an_being_parsed = most_recent_result_p;
			an_being_parsed->compilation_data.designers_specification = V->next->next;
			ActionsPlugin__clear_clauses();
			Preform__parse_nt_against_word_range(action_sentence_object_NTM, Node__get_text(V->next->next), NULL, NULL);
		}

}
#line 166 "inform7/if-module/Chapter 4/Actions Plugin.w"
; break;
	}
	return FALSE;
}

#line 171 "inform7/if-module/Chapter 4/Actions Plugin.w"
int new_action_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 187 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 188 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 190 "inform7/if-module/Chapter 4/Actions Plugin.w"
int new_action_sentence_object_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 191 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = FALSE;*XP = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 192 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 193 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: 
{
#line 203 "inform7/if-module/Chapter 4/Actions Plugin.w"
	UsingProblems__assertion_problem(Task__syntax_tree(), _p_(PM_BadActionDeclaration),
		"it is not sufficient to say that something is an 'action'",
		"without giving the necessary details: for example, 'Unclamping "
		"is an action applying to one thing.'");
	*X = FALSE;*XP = NULL;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 195 "inform7/if-module/Chapter 4/Actions Plugin.w"
int nounphrase_actionable_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 196 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = 0;*XP = Diagrams__new_UNPARSED_NOUN(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 198 "inform7/if-module/Chapter 4/Actions Plugin.w"
int variable_creation_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 206 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_sentence_subject_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 227 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: 
{
#line 231 "inform7/if-module/Chapter 4/Actions Plugin.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_ActionAlreadyExists),
		"that seems to be an action already existing",
		"so it cannot be redefined now. If you would like to reconfigure "
		"an action in the standard set - for instance if you prefer "
		"'unlocking' to apply to only one thing, not two - create a new "
		"action for what you need ('keyless unlocking', perhaps) and then "
		"change the grammar to use the new action rather than the old "
		"('Understand \"unlock [something]\" as keyless unlocking.').");
	return FALSE;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 228 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = 0;*XP = Actions__act_new(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 241 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 252 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = 0;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 253 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = 0;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 254 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: 
{
#line 352 "inform7/if-module/Chapter 4/Actions Plugin.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_ActionClauseUnknown),
		"the action definition contained text I couldn't follow",
		"and may be too complicated.");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 256 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_clauses_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 257 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 258 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = R[2];; ActionsPlugin__clause(R[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 259 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: *X = R[1];; ActionsPlugin__clause(R[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 261 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_clause_terminated_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 262 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 263 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 264 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 265 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 267 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_clause_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 268 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = OOW_ACT_CLAUSE;; 
{
#line 328 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__make_action_out_of_world(an_being_parsed);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 269 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = ABBREV_ACT_CLAUSE;; 
{
#line 331 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionNameNames__make_abbreviable(an_being_parsed);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 270 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: *X = PP_ACT_CLAUSE;; 
{
#line 334 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionNameNames__set_irregular_past(an_being_parsed, GET_RW(action_clause_NTM, 1));

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 271 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 3: *X = APPLYING_ACT_CLAUSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 272 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 4: *X = LIGHT_ACT_CLAUSE;; 
{
#line 337 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__make_action_require_light(an_being_parsed);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 274 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_applications_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 276 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 277 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 278 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 3: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 279 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 4: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 280 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 5: 
{
#line 340 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_an_optional_noun(an_being_parsed, R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 281 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 6: 
{
#line 343 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_one_noun(an_being_parsed, R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 282 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 7: 
{
#line 349 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 283 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 8: 
{
#line 343 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_one_noun(an_being_parsed, R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 285 "inform7/if-module/Chapter 4/Actions Plugin.w"
int act_req_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 286 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: 
{
#line 365 "inform7/if-module/Chapter 4/Actions Plugin.w"
	int A = R[1]; kind *K = RP[1];
	if (Kinds__eq(K, K_thing)) {
		if (A == UNRESTRICTED_ACCESS) A = REQUIRES_ACCESS;
		*X = A;*XP = K_object;;
	} else if ((Kinds__Behaviour__is_subkind_of_object(K)) &&
		 (Latticework__super(K) != K_object)) {
		
{
#line 379 "inform7/if-module/Chapter 4/Actions Plugin.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_ActionAppliedToSubkind),
		"an action cannot apply to specific kinds of 'thing' such as 'person' or 'vehicle'",
		"and if it is going to apply to objects at all then it should talk about them "
		"as 'things'. For example, 'Driving is an action applying to one touchable thing' "
		"might be the way to set up an action for driving, even if it makes sense only "
		"for a 'vehicle'. A rule like 'Check driving: if the noun is not a vehicle, ...' "
		"would then be a good idea.");
	*X = REQUIRES_ACCESS;*XP = K_thing;;

}
#line 371 "inform7/if-module/Chapter 4/Actions Plugin.w"
;
	} else if (A != UNRESTRICTED_ACCESS) {
		
{
#line 390 "inform7/if-module/Chapter 4/Actions Plugin.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_ActionAppliedAccessToNonThing),
		"an action cannot apply to objects which are 'visible', 'touchable' or 'carried' "
		"unless they are 'things'",
		"so for example, 'Exploring is an action applying to one touchable room' "
		"is not allowed because rooms are not things.");
	*X = REQUIRES_ACCESS;*XP = K_thing;;

}
#line 373 "inform7/if-module/Chapter 4/Actions Plugin.w"
;
	} else {
		*X = A;*XP = K;;
	}

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 288 "inform7/if-module/Chapter 4/Actions Plugin.w"
int act_req_inner_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 289 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = R[1];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 290 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = UNRESTRICTED_ACCESS;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 292 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_access_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 293 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = DOESNT_REQUIRE_ACCESS;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 294 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = REQUIRES_ACCESS;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 295 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: *X = REQUIRES_POSSESSION;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 297 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_clauses_diagnosing_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 298 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 299 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = 0;;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 300 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: *X = 0;;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 302 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_clause_diagnosing_terminated_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 303 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 304 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 305 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 306 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 308 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_clause_diagnosing_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 309 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 0: *X = OOW_ACT_CLAUSE;; 
{
#line 328 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__make_action_out_of_world(an_being_parsed);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 310 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: *X = ABBREV_ACT_CLAUSE;; 
{
#line 331 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionNameNames__make_abbreviable(an_being_parsed);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 311 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: *X = PP_ACT_CLAUSE;; 
{
#line 334 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionNameNames__set_irregular_past(an_being_parsed, GET_RW(action_clause_NTM, 1));

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 312 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 3: *X = APPLYING_ACT_CLAUSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 313 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 4: *X = LIGHT_ACT_CLAUSE;; 
{
#line 337 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__make_action_require_light(an_being_parsed);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 315 "inform7/if-module/Chapter 4/Actions Plugin.w"
int action_applications_diagnosing_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 317 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 1: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 318 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 2: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 319 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 3: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 320 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 4: 
{
#line 346 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[2], RP[2]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 321 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 5: 
{
#line 340 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_an_optional_noun(an_being_parsed, R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 322 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 6: 
{
#line 343 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_one_noun(an_being_parsed, R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 323 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 7: 
{
#line 349 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_two_nouns(an_being_parsed, R[1], RP[1], R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 324 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 8: 
{
#line 343 "inform7/if-module/Chapter 4/Actions Plugin.w"
	ActionSemantics__give_action_one_noun(an_being_parsed, R[1], RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 325 "inform7/if-module/Chapter 4/Actions Plugin.w"
		case 9: 
{
#line 358 "inform7/if-module/Chapter 4/Actions Plugin.w"
	StandardProblems__sentence_problem(Task__syntax_tree(),
		_p_(PM_ActionMisapplied),
		"an action cannot apply to that",
		"and should apply instead to a kind such as 'thing' or 'number'.");
	*X = REQUIRES_ACCESS;*XP = K_thing;;

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 409 "inform7/if-module/Chapter 4/Actions Plugin.w"
int an_clauses_filled[6];
void ActionsPlugin__clear_clauses(void) {
	for (int i=1; i<=5; i++) an_clauses_filled[i] = FALSE;
}
void ActionsPlugin__clause(int N) {
	if (an_clauses_filled[N])
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ActionClauseRepeated),
			"that seems to repeat a clause",
			"or to specify something twice over.");
	an_clauses_filled[N] = TRUE;
}

#line 23 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
MAKE_ANNOTATION_FUNCTIONS(action_meaning, action_pattern)
MAKE_ANNOTATION_FUNCTIONS(constant_action_name, action_name)
MAKE_ANNOTATION_FUNCTIONS(constant_action_pattern, action_pattern)
MAKE_ANNOTATION_FUNCTIONS(constant_explicit_action, explicit_action)
MAKE_ANNOTATION_FUNCTIONS(constant_named_action_pattern, named_action_pattern)

#line 29 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
void ActionsNodes__nodes_and_annotations(void) {
	NodeType__new(ACTION_NT, TL_IS_9037, 0, INFTY, L3_NCAT, ASSERT_NFLAG);

	Annotations__declare_type(action_meaning_ANNOT,
		ActionsNodes__write_action_meaning_ANNOT);
	Annotations__allow(ACTION_NT, action_meaning_ANNOT);

	Annotations__declare_type(constant_action_name_ANNOT,
		ActionsNodes__write_constant_action_name_ANNOT);
	Annotations__declare_type(constant_action_pattern_ANNOT,
		ActionsNodes__write_constant_action_pattern_ANNOT);
	Annotations__declare_type(constant_explicit_action_ANNOT,
		ActionsNodes__write_constant_explicit_action_ANNOT);
	Annotations__declare_type(constant_named_action_pattern_ANNOT,
		ActionsNodes__write_constant_named_action_pattern_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_action_name_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_action_pattern_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_named_action_pattern_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_explicit_action_ANNOT);
}

#line 53 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
void ActionsNodes__write_action_meaning_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_action_meaning(p)) {
		WRITE(" {action meaning: ");
		ActionPatterns__write(OUT, Node__get_action_meaning(p));
		WRITE("}");
	}
}
void ActionsNodes__write_constant_action_name_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_action_name(p))
		WRITE(" {action name: %W}",
			ActionNameNames__tensed(Node__get_constant_action_name(p), IS_TENSE));
}
void ActionsNodes__write_constant_action_pattern_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_action_pattern(p)) {
		WRITE(" {action pattern: ");
		ActionPatterns__write(OUT, Node__get_constant_action_pattern(p));
		WRITE("}");
	}
}
void ActionsNodes__write_constant_explicit_action_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_explicit_action(p)) {
		WRITE(" {explicit action: ");
		ActionPatterns__write(OUT, Node__get_constant_explicit_action(p)->as_described);
		WRITE("}");
	}
}
void ActionsNodes__write_constant_named_action_pattern_ANNOT(text_stream *OUT,
	parse_node *p) {
	if (Node__get_constant_named_action_pattern(p)) {
		WRITE(" {named action pattern: ");
		Nouns__write(OUT, Node__get_constant_named_action_pattern(p)->as_noun);
		WRITE("}");
	}
}

#line 98 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
int ActionsNodes__is_actionlike(parse_node *p) {
	if (Node__get_type(p) == ACTION_NT) return TRUE;
	if ((K_stored_action) && (Node__get_type(p) == PROPER_NOUN_NT)) {
		parse_node *spec = Node__get_evaluation(p);
		if (Rvalues__is_CONSTANT_of_kind(spec, K_stored_action)) return TRUE;
	}
	return FALSE;
}

#line 110 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
void ActionsNodes__convert_stored_action_constant(parse_node *p) {
	if (Node__get_type(p) == PROPER_NOUN_NT) {
		parse_node *spec = Node__get_evaluation(p);
		if (Rvalues__is_CONSTANT_of_kind(spec, K_stored_action)) {
			explicit_action *ea = Node__get_constant_explicit_action(spec);
			ActionsNodes__convert_to_ACTION_node(p, ea->as_described);
			return;
		}
	}
}

#line 125 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
void ActionsNodes__convert_to_ACTION_node(parse_node *p, action_pattern *ap) {
	Node__set_type(p, ACTION_NT);
	Node__set_action_meaning(p, ap);
	p->down = NULL;
}

#line 135 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
int ActionsNodes__creation(parse_node *px, parse_node *py) {
	
{
#line 152 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
	if ((ActionsNodes__is_actionlike(px)) && (Node__get_type(py) == CREATED_NT))
		Node__set_type(py, ACTION_NT);
	if ((ActionsNodes__is_actionlike(px)) && (ActionsNodes__is_actionlike(py))) {
		ActionsNodes__convert_stored_action_constant(px);
		ActionsNodes__convert_stored_action_constant(py);
	}

}
#line 136 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
;
	
{
#line 169 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
	if ((Node__get_type(px) == ACTION_NT) && (Node__get_type(py) == KIND_NT))
		Node__set_type(px, CREATED_NT);

}
#line 137 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
;
	return FALSE;
}

#line 178 "inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w"
int ActionsNodes__unusual_property_value_node(parse_node *py) {
	if (Node__get_type(py) == ACTION_NT) {
		action_pattern *ap = Node__get_action_meaning(py);
		if (ap) {
			parse_node *val = ARvalues__from_action_pattern(ap);
			if (Rvalues__is_CONSTANT_of_kind(val, K_stored_action)) {
				Refiner__give_spec_to_noun(py, val);
				return TRUE;
			}
		}
	}
	return FALSE;
}

#line 17 "inform7/if-module/Chapter 4/Action Kinds.w"
int ARvalues__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"ACTION_NAME_TY")) {
		K_action_name = new_base; return TRUE;
	}
	if (Str__eq_wide_string(name, U"DESCRIPTION_OF_ACTION_TY")) {
		K_description_of_action = new_base; return TRUE;
	}
	if (Str__eq_wide_string(name, U"STORED_ACTION_TY")) {
		K_stored_action = new_base; return TRUE;
	}
	return FALSE;
}

#line 35 "inform7/if-module/Chapter 4/Action Kinds.w"
int ARvalues__actions_typecheck_equality(kind *K1, kind *K2) {
	if ((Kinds__eq(K1, K_stored_action)) && (Kinds__eq(K2, K_description_of_action)))
		return TRUE;
	return FALSE;
}

#line 45 "inform7/if-module/Chapter 4/Action Kinds.w"
parse_node *ARvalues__from_action_name(action_name *val) {
		CONV_FROM(action_name, K_action_name) }
action_name *ARvalues__to_action_name(parse_node *spec) {
		CONV_TO(action_name) }

#line 62 "inform7/if-module/Chapter 4/Action Kinds.w"
parse_node *ARvalues__from_action_pattern(action_pattern *val) {
	int failure_code = 0;
	explicit_action *ea = ExplicitActions__from_action_pattern(val, &failure_code);
	if (ea) {
		parse_node *spec = Node__new(CONSTANT_NT);
		Node__set_kind_of_value(spec, K_stored_action);
		Node__set_constant_explicit_action(spec, ea);
		return spec;
	} else {
		CONV_FROM(action_pattern, K_description_of_action);
	}
}
action_pattern *ARvalues__to_action_pattern(parse_node *spec) {
		CONV_TO(action_pattern) }
explicit_action *ARvalues__to_explicit_action(parse_node *spec) {
		CONV_TO(explicit_action) }

#line 86 "inform7/if-module/Chapter 4/Action Kinds.w"
parse_node *ARvalues__from_named_action_pattern(named_action_pattern *val) {
		CONV_FROM(named_action_pattern, K_description_of_action ) }
named_action_pattern *ARvalues__to_named_action_pattern(parse_node *spec) {
		CONV_TO(named_action_pattern) }

#line 96 "inform7/if-module/Chapter 4/Action Kinds.w"
int ARvalues__compare_CONSTANT(parse_node *spec1, parse_node *spec2, int *rv) {
	kind *K = Node__get_kind_of_value(spec1);
	if (Kinds__eq(K, K_action_name)) {
		if (ARvalues__to_action_name(spec1) == ARvalues__to_action_name(spec2)) {
			*rv = TRUE;
		}
		*rv = FALSE;
		return TRUE;
	}
	return FALSE;
}

#line 23 "inform7/if-module/Chapter 4/Action Conditions.w"
parse_node *AConditions__new_action_TEST_VALUE(action_pattern *ap, wording W) {
	if (ap == NULL) internal_error("null action pattern");
	parse_node *spec = Node__new_with_words(TEST_VALUE_NT, W);
	spec->down = ARvalues__from_action_pattern(ap);
	Node__set_text(spec->down, W);
	return spec;
}

#line 31 "inform7/if-module/Chapter 4/Action Conditions.w"
parse_node *AConditions__new_past_action_TEST_VALUE(action_pattern *ap, wording W) {
	parse_node *spec = AConditions__new_action_TEST_VALUE(ap, W);
	if (ActionPatterns__makes_callings(ap)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PastActionCalled),
			"a description of an action cannot both refer to past history and also "
			"use '(called ...)'",
			"because that would require Inform in general to remember too much "
			"information about past events.");
	} else {
		spec = Conditions__attach_tense(spec, HASBEEN_TENSE);
	}
	return spec;
}

#line 45 "inform7/if-module/Chapter 4/Action Conditions.w"
int AConditions__is_action_TEST_VALUE(parse_node *spec) {
	if ((Node__is(spec, TEST_VALUE_NT)) &&
		((ARvalues__to_action_pattern(spec->down)) ||
		(ARvalues__to_explicit_action(spec->down)))) return TRUE;
	return FALSE;
}

#line 56 "inform7/if-module/Chapter 4/Action Conditions.w"
parse_node *AConditions__gerund_from_TEST_VALUE(parse_node *spec) {
	if (AConditions__is_action_TEST_VALUE(spec) == FALSE)
		internal_error("gerund improperly extracted");
	return spec->down;
}

#line 62 "inform7/if-module/Chapter 4/Action Conditions.w"
action_pattern *AConditions__pattern_from_action_TEST_VALUE(parse_node *spec) {
	if (AConditions__is_action_TEST_VALUE(spec)) {
		parse_node *gerund = AConditions__gerund_from_TEST_VALUE(spec);
		action_pattern *ap = ARvalues__to_action_pattern(gerund);
		if (ap == NULL) {
			explicit_action *ea = Node__get_constant_explicit_action(gerund);
			if (ea) ap = ea->as_described;
		}
		return ap;
	}
	return NULL;
}

#line 78 "inform7/if-module/Chapter 4/Action Conditions.w"
int AConditions__compile_condition(value_holster *VH, parse_node *spec) {
	if (AConditions__is_action_TEST_VALUE(spec)) {
		action_pattern *ap = AConditions__pattern_from_action_TEST_VALUE(spec);
		RTActionPatterns__compile_pattern_match(ap);
		return TRUE;
	}
	return FALSE;
}

#line 39 "inform7/if-module/Chapter 4/Actions.w"
action_name *Actions__act_new(wording W) {
	action_name *an = CREATE(action_name);
	Kinds__Behaviour__new_enumerated_value(K_action_name);

	ActionNameNames__baptise(an, W); 

	an->semantics = ActionSemantics__default();

	an->command_parser_grammar_producing_this = NULL;

	an->compilation_data = RTActions__new_data(W);

	an->check_rules =      Actions__new_rulebook(an, CHECK_RB_HL);
	an->carry_out_rules =  Actions__new_rulebook(an, CARRY_OUT_RB_HL);
	an->report_rules =     Actions__new_rulebook(an, REPORT_RB_HL);
	an->action_variables = SharedVariables__new_set(RTActions__variables_id(an));

	LOGIF(ACTION_CREATIONS, "Created action: %W\n", W);
	return an;
}

#line 65 "inform7/if-module/Chapter 4/Actions.w"
rulebook *Actions__new_rulebook(action_name *an, int RB) {
	wording W = ActionNameNames__rulebook_name(an, RB);
	int prefix_length = Wordings__length(W) -
		Wordings__length(ActionNameNames__tensed(an, IS_TENSE));
	rulebook *R = Rulebooks__new_automatic(W, K_action_name, NO_OUTCOME,
		TRUE, FALSE, prefix_length,
		Hierarchy__make_package_in(RB, RTActions__package(an)));
	return R;
}

#line 79 "inform7/if-module/Chapter 4/Actions.w"
rulebook *Actions__fragment_rulebook(action_name *an, rulebook *rb) {
	if (rb == RB_check)     return an->check_rules;
	if (rb == RB_carry_out) return an->carry_out_rules;
	if (rb == RB_report)    return an->report_rules;
	internal_error("asked for peculiar fragmented rulebook"); return NULL;
}

#line 86 "inform7/if-module/Chapter 4/Actions.w"
rulebook *Actions__divert_to_another_actions_rulebook(action_name *new_an,
	rulebook *old_rulebook) {
	if (new_an) {
		action_name *old_an;
		LOOP_OVER(old_an, action_name) {
			if (old_rulebook == old_an->check_rules)     return new_an->check_rules;
			if (old_rulebook == old_an->carry_out_rules) return new_an->carry_out_rules;
			if (old_rulebook == old_an->report_rules)    return new_an->report_rules;
		}
	}
	return old_rulebook;
}

#line 102 "inform7/if-module/Chapter 4/Actions.w"
int Actions__place_rule(rule *R, rulebook *original_owner, rulebook **new_owner) {
	imperative_defn *id = Rules__get_imperative_definition(R);
	if (id == NULL) return FALSE;
	id_body *idb = id->body_of_defn;
	if (Rulebooks__requires_specific_action(original_owner)) {
		int waiver = FALSE;
		action_name *an = NULL;
		wording PW = RuleFamily__get_prewhile_text(idb->head_of_defn);
		if (Wordings__nonempty(PW)) {
			LOOP_THROUGH_WORDING(i, PW)
				if (NamedActionPatterns__by_name(Wordings__from(PW, i)))
					
{
#line 148 "inform7/if-module/Chapter 4/Actions.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, PW);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_MultipleCCR));
	Problems__issue_problem_segment(
		"You wrote %1, but the situation this refers to ('%2') is not a single "
		"action. Rules in the form of 'check', 'carry out' and 'report' are "
		"tied to specific actions, and must give a single explicit action name - "
		"even if they then go on to very complicated conditions about any nouns "
		"also involved. So 'Check taking something: ...' is fine, but not 'Check "
		"taking or dropping something: ...' or 'Check doing something: ...' - "
		"the former names two actions, the latter none.");
	Problems__issue_problem_end();
	return FALSE;

}
#line 113 "inform7/if-module/Chapter 4/Actions.w"
;
			int anyone = FALSE;
			action_name_list *list = ParseActionPatterns__list_of_actions_only(PW, &anyone);
			LOGIF(RULE_ATTACHMENTS, "Looking at '%W' (anyone flag %d):\n$L\n",
				PW, anyone, list);
			an = ActionNameLists__get_best_action(list);
			LOGIF(RULE_ATTACHMENTS, "Best action is $l\n", an);
			Rules__set_marked_for_anyone(R, anyone);
		} else {
			waiver = TRUE;
			if (original_owner == RB_check)     waiver = FALSE;
			if (original_owner == RB_carry_out) waiver = FALSE;
			if (original_owner == RB_report)    waiver = FALSE;
		}
		if ((an == NULL) && (waiver == FALSE))
			an = ActionNameNames__longest_nounless(PW, IS_TENSE, NULL);
		if ((an == NULL) && (waiver == FALSE)) 
{
#line 148 "inform7/if-module/Chapter 4/Actions.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, PW);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_MultipleCCR));
	Problems__issue_problem_segment(
		"You wrote %1, but the situation this refers to ('%2') is not a single "
		"action. Rules in the form of 'check', 'carry out' and 'report' are "
		"tied to specific actions, and must give a single explicit action name - "
		"even if they then go on to very complicated conditions about any nouns "
		"also involved. So 'Check taking something: ...' is fine, but not 'Check "
		"taking or dropping something: ...' or 'Check doing something: ...' - "
		"the former names two actions, the latter none.");
	Problems__issue_problem_end();
	return FALSE;

}
#line 129 "inform7/if-module/Chapter 4/Actions.w"
;
		if (original_owner == RB_check) {
			*new_owner = Actions__fragment_rulebook(an, RB_check);
			return TRUE;
		} else if (original_owner == RB_carry_out) {
			*new_owner = Actions__fragment_rulebook(an, RB_carry_out);
			return TRUE;
		} else if (original_owner == RB_report) {
			*new_owner = Actions__fragment_rulebook(an, RB_report);
			return TRUE;
		} else {
			*new_owner = Actions__divert_to_another_actions_rulebook(an, original_owner);
			return TRUE;
		}
	}
	return FALSE;
}

#line 166 "inform7/if-module/Chapter 4/Actions.w"
int Actions__rule_placement_notify(rule *R, rulebook *B, int side, rule *ref_rule) {
	if ((B == RB_before) ||
		(B == RB_after) ||
		(B == RB_instead)) {
		imperative_defn *id = Rules__get_imperative_definition(R);
		if (id) {
			id_body *idb = id->body_of_defn;
			action_name *an = ActionRules__required_action(&(idb->runtime_context_data));
			if ((an) && (ActionSemantics__is_out_of_world(an)))
				StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_OOWinIWRulebook),
					"this rulebook has no effect on actions which happen out of world",
					"so I'm not going to let you file this rule in it. ('Check', "
					"'Carry out' and 'Report' work fine for out of world actions: "
					"but 'Before', 'Instead' and 'After' have no effect on them.)");
		}
	}
	if (B == RB_setting_action_variables) {
		Rules__set_never_test_actor(R);
	} else {
		Rulebooks__modify_rule_to_suit_focus(B, R);
	}

	if (side == INSTEAD_SIDE) {
		LOGIF(RULE_ATTACHMENTS, "Copying actor test flags from rule being replaced\n");
		Rules__copy_actor_test_flags(R, ref_rule);
		if (Rulebooks__action_focus(B))
			Rules__put_action_variables_in_scope(ref_rule);
	}
	if (Rulebooks__action_focus(B))
		Rules__put_action_variables_in_scope(R);
	if (B->action_stem_length > 0)
		Rules__suppress_action_testing(R);
	return FALSE;
}

#line 205 "inform7/if-module/Chapter 4/Actions.w"
void Actions__add_gl(action_name *an, cg_line *cgl) {
	if (an->command_parser_grammar_producing_this == NULL)
		an->command_parser_grammar_producing_this = cgl;
	else
		RTCommandGrammarLines__list_with_action_add(
			an->command_parser_grammar_producing_this, cgl);
}

#line 213 "inform7/if-module/Chapter 4/Actions.w"
void Actions__remove_all_command_grammar(action_name *an) {
	an->command_parser_grammar_producing_this = NULL;
	command_grammar *cg;
	LOOP_OVER(cg, command_grammar) CommandGrammars__remove_action(cg, an);
}

#line 223 "inform7/if-module/Chapter 4/Actions.w"
void Actions__translates(wording W, parse_node *p) {
	if (Preform__parse_nt_against_word_range(action_name_NTM, W, NULL, NULL)) {
		RTActions__translate(most_recent_result_p, Node__get_text(p));
	} else {
		LOG("Tried action name %W\n", W);
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TranslatesNonAction),
			"this does not appear to be the name of an action",
			"so cannot be translated into I6 at all.");
		return;
	}
}

#line 28 "inform7/if-module/Chapter 4/Action Semantics.w"
action_semantics ActionSemantics__default(void) {
	action_semantics sem;
	sem.out_of_world = FALSE;
	sem.requires_light = FALSE;
	sem.min_parameters = 0;
	sem.max_parameters = 0;
	sem.noun_kind = K_object;
	sem.noun_access = UNRESTRICTED_ACCESS;
	sem.second_kind = K_object;
	sem.second_access = UNRESTRICTED_ACCESS;
	return sem;
}

#line 49 "inform7/if-module/Chapter 4/Action Semantics.w"
void ActionSemantics__give_action_an_optional_noun(action_name *an, int acc, kind *K) {
	an->semantics.min_parameters = 0;
	an->semantics.max_parameters = 1;
	an->semantics.noun_access = acc;
	an->semantics.noun_kind = K;
}
void ActionSemantics__give_action_one_noun(action_name *an, int acc, kind *K) {
	an->semantics.min_parameters = 1;
	an->semantics.max_parameters = 1;
	an->semantics.noun_access = acc;
	an->semantics.noun_kind = K;
}
void ActionSemantics__give_action_two_nouns(action_name *an, int acc1, kind *K1,
	int acc2, kind *K2) {
	an->semantics.min_parameters = 2;
	an->semantics.max_parameters = 2;
	an->semantics.noun_access = acc1;
	an->semantics.noun_kind = K1;
	an->semantics.second_access = acc2;
	an->semantics.second_kind = K2;
	if ((Kinds__Behaviour__is_object(K1) == FALSE) &&
		(Kinds__Behaviour__is_object(K2) == FALSE))
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ActionBothValues),
			"this action definition asks to have a single action apply "
			"to two different things which are not objects",
			"and unfortunately a fundamental restriction is that an "
			"action can apply to two objects, or one object and one "
			"value, but not to two values. Sorry about that.");
}

#line 80 "inform7/if-module/Chapter 4/Action Semantics.w"
void ActionSemantics__make_action_out_of_world(action_name *an) {
	an->semantics.out_of_world = TRUE;
}
void ActionSemantics__make_action_require_light(action_name *an) {
	an->semantics.requires_light = TRUE;
}

#line 90 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__can_have_noun(action_name *an) {
	if (an->semantics.max_parameters >= 1) return TRUE;
	return FALSE;
}

#line 95 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__can_have_second(action_name *an) {
	if (an->semantics.max_parameters >= 2) return TRUE;
	return FALSE;
}

#line 100 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__must_have_noun(action_name *an) {
	if (an->semantics.min_parameters >= 1) return TRUE;
	return FALSE;
}

#line 105 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__must_have_second(action_name *an) {
	if (an->semantics.min_parameters >= 2) return TRUE;
	return FALSE;
}

#line 110 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__max_parameters(action_name *an) {
	return an->semantics.max_parameters;
}

#line 114 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__requires_light(action_name *an) {
	if (an->semantics.requires_light) return TRUE;
	return FALSE;
}

#line 119 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__is_out_of_world(action_name *an) {
	if (an->semantics.out_of_world) return TRUE;
	return FALSE;
}

#line 124 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__noun_access(action_name *an) {
	return an->semantics.noun_access;
}

#line 128 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__second_access(action_name *an) {
	return an->semantics.second_access;
}

#line 132 "inform7/if-module/Chapter 4/Action Semantics.w"
kind *ActionSemantics__kind_of_noun(action_name *an) {
	return an->semantics.noun_kind;
}

#line 136 "inform7/if-module/Chapter 4/Action Semantics.w"
kind *ActionSemantics__kind_of_second(action_name *an) {
	return an->semantics.second_kind;
}

#line 145 "inform7/if-module/Chapter 4/Action Semantics.w"
void ActionSemantics__check_valid_application(action_name *an, int nouns_supplied,
	kind **noun_kinds) {
	int possible = an->semantics.max_parameters;
	if (nouns_supplied > possible) {
		char *failed_on = NULL;
		switch(possible) {
			case 0:
				failed_on =
					"this action applies to nothing, but you have provided "
					"material in square brackets which expands to something";
				break;
			case 1:
				failed_on =
					"this action applies to just one thing, but you have "
					"put more than one thing in square brackets";
				break;
			default:
				failed_on =
					"this action applies to two things, the maximum possible, "
					"but you have put more than two in square brackets";
				break;
		}
		
{
#line 225 "inform7/if-module/Chapter 4/Action Semantics.w"
	Problems__quote_source(1, current_sentence);
	if (an->compilation_data.designers_specification == NULL)
		Problems__quote_text(2, "<none given>");
	else
		Problems__quote_wording(2,
			Node__get_text(an->compilation_data.designers_specification));
	Problems__quote_wording(3, ActionNameNames__tensed(an, IS_TENSE));
	Problems__quote_text(4, failed_on);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_GrammarMismatchesAction));
	Problems__issue_problem_segment("The grammar you give in %1 is not compatible "
		"with the %3 action (defined as '%2') - %4.");
	Problems__issue_problem_end();
	return;

}
#line 167 "inform7/if-module/Chapter 4/Action Semantics.w"
;
	}

	if (nouns_supplied >= 1) {
		switch(ActionSemantics__noun_access(an)) {
			case UNRESTRICTED_ACCESS: {
				kind *supplied_kind = noun_kinds[0];
				kind *desired_kind = ActionSemantics__kind_of_noun(an);
				if (Kinds__compatible(supplied_kind, desired_kind)
					!= ALWAYS_MATCH) {
					char *failed_on =
						"the thing you suggest this action should act on "
						"has the wrong kind of value";
					
{
#line 225 "inform7/if-module/Chapter 4/Action Semantics.w"
	Problems__quote_source(1, current_sentence);
	if (an->compilation_data.designers_specification == NULL)
		Problems__quote_text(2, "<none given>");
	else
		Problems__quote_wording(2,
			Node__get_text(an->compilation_data.designers_specification));
	Problems__quote_wording(3, ActionNameNames__tensed(an, IS_TENSE));
	Problems__quote_text(4, failed_on);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_GrammarMismatchesAction));
	Problems__issue_problem_segment("The grammar you give in %1 is not compatible "
		"with the %3 action (defined as '%2') - %4.");
	Problems__issue_problem_end();
	return;

}
#line 180 "inform7/if-module/Chapter 4/Action Semantics.w"
;
				}
				break;
			}
			case REQUIRES_ACCESS:
			case REQUIRES_POSSESSION:
			case DOESNT_REQUIRE_ACCESS:
				if (Kinds__Behaviour__is_object(noun_kinds[0]) == FALSE) {
					char *failed_on =
						"the thing you suggest this action should act on "
						"is not an object at all";
					
{
#line 225 "inform7/if-module/Chapter 4/Action Semantics.w"
	Problems__quote_source(1, current_sentence);
	if (an->compilation_data.designers_specification == NULL)
		Problems__quote_text(2, "<none given>");
	else
		Problems__quote_wording(2,
			Node__get_text(an->compilation_data.designers_specification));
	Problems__quote_wording(3, ActionNameNames__tensed(an, IS_TENSE));
	Problems__quote_text(4, failed_on);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_GrammarMismatchesAction));
	Problems__issue_problem_segment("The grammar you give in %1 is not compatible "
		"with the %3 action (defined as '%2') - %4.");
	Problems__issue_problem_end();
	return;

}
#line 191 "inform7/if-module/Chapter 4/Action Semantics.w"
;
				}
				break;
		}
	}
	if (nouns_supplied >= 2) {
		switch(ActionSemantics__second_access(an)) {
			case UNRESTRICTED_ACCESS: {
				kind *supplied_kind = noun_kinds[1];
				kind *desired_kind = ActionSemantics__kind_of_second(an);
				if (Kinds__compatible(supplied_kind, desired_kind)
					!= ALWAYS_MATCH) {
					char *failed_on =
						"the second thing you suggest this action should act on "
						"has the wrong kind of value";
					
{
#line 225 "inform7/if-module/Chapter 4/Action Semantics.w"
	Problems__quote_source(1, current_sentence);
	if (an->compilation_data.designers_specification == NULL)
		Problems__quote_text(2, "<none given>");
	else
		Problems__quote_wording(2,
			Node__get_text(an->compilation_data.designers_specification));
	Problems__quote_wording(3, ActionNameNames__tensed(an, IS_TENSE));
	Problems__quote_text(4, failed_on);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_GrammarMismatchesAction));
	Problems__issue_problem_segment("The grammar you give in %1 is not compatible "
		"with the %3 action (defined as '%2') - %4.");
	Problems__issue_problem_end();
	return;

}
#line 206 "inform7/if-module/Chapter 4/Action Semantics.w"
;
				}
				break;
			}
			case REQUIRES_ACCESS:
			case REQUIRES_POSSESSION:
			case DOESNT_REQUIRE_ACCESS:
				if (Kinds__Behaviour__is_object(noun_kinds[1]) == FALSE) {
					char *failed_on =
						"the second thing you suggest this action should act on "
						"is not an object at all";
					
{
#line 225 "inform7/if-module/Chapter 4/Action Semantics.w"
	Problems__quote_source(1, current_sentence);
	if (an->compilation_data.designers_specification == NULL)
		Problems__quote_text(2, "<none given>");
	else
		Problems__quote_wording(2,
			Node__get_text(an->compilation_data.designers_specification));
	Problems__quote_wording(3, ActionNameNames__tensed(an, IS_TENSE));
	Problems__quote_text(4, failed_on);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_GrammarMismatchesAction));
	Problems__issue_problem_segment("The grammar you give in %1 is not compatible "
		"with the %3 action (defined as '%2') - %4.");
	Problems__issue_problem_end();
	return;

}
#line 217 "inform7/if-module/Chapter 4/Action Semantics.w"
;
				}
				break;
		}
	}
}

#line 246 "inform7/if-module/Chapter 4/Action Semantics.w"
int ActionSemantics__can_be_compiled_in_past_tense(action_name *an) {
	if (ActionSemantics__can_have_second(an)) return FALSE;
	if ((ActionSemantics__can_have_noun(an)) &&
		(Kinds__Behaviour__is_object(ActionSemantics__kind_of_noun(an)) == FALSE))
			return FALSE;
	return TRUE;
}

#line 10 "inform7/if-module/Chapter 4/Action Variables.w"
int ActionVariables__actions_offered_property(kind *K, parse_node *owner, parse_node *prop) {
	if (Kinds__eq(K, K_action_name)) {
		action_name *an = ARvalues__to_action_name(owner);
		if (an == NULL) internal_error("failed to extract action-name structure");
		if (global_pass_state.pass == 1) {
			
{
#line 33 "inform7/if-module/Chapter 4/Action Variables.w"
	if (Node__get_type(prop) != PROPERTYCALLED_NT) {
		Problems__quote_source(1, current_sentence);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ActionVarUncalled));
		Problems__issue_problem_segment(
			"You wrote %1, which I am reading as a request to make a new named "
			"variable for an action - a value associated with a action and which "
			"has a name. But since you only give a kind, not a name, I'm stuck. "
			"('The taking action has a number called tenacity' is right, 'The "
			"taking action has a number' is too vague.)");
		Problems__issue_problem_end();
		return TRUE;
	}

}
#line 15 "inform7/if-module/Chapter 4/Action Variables.w"
;
			kind *K = NULL;
			
{
#line 48 "inform7/if-module/Chapter 4/Action Variables.w"
	wording KW = Node__get_text(prop->down);
	if (Preform__parse_nt_against_word_range(k_kind_NTM, KW, NULL, NULL)) K = most_recent_result_p;
	else {
		parse_node *spec = NULL;
		if (Preform__parse_nt_against_word_range(s_type_expression_NTM, KW, NULL, NULL)) spec = most_recent_result_p;
		if (Specifications__is_description(spec)) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, KW);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_ActionVarOverspecific));
			Problems__issue_problem_segment(
				"You wrote %1, which I am reading as a request to make a new named "
				"variable for an action - a value associated with a action and which "
				"has a name. The request seems to say that the value in question is "
				"'%2', but this is too specific a description. (Instead, a kind of "
				"value (such as 'number') or a kind of object (such as 'room' or "
				"'thing') should be given. To get a property whose contents can be "
				"any kind of object, use 'object'.)");
			Problems__issue_problem_end();
		} else {
			LOG("Offending SP: $T", spec);
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, KW);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_ActionVarUnknownKOV));
			Problems__issue_problem_segment(
				"You wrote %1, but '%2' is not the name of a kind of value which "
				"I know (such as 'number' or 'text').");
			Problems__issue_problem_end();
		}
		return TRUE;
	}

	if (Kinds__Behaviour__definite(K) == FALSE) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, KW);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ActionVarValue));
		Problems__issue_problem_segment(
			"You wrote %1, but saying that a variable is a 'value' does not give me "
			"a clear enough idea what it will hold. You need to say what kind of "
			"value: for instance, 'A door has a number called street address.' is "
			"allowed because 'number' is specific about the kind of value.");
		Problems__issue_problem_end();
		return TRUE;
	}

}
#line 17 "inform7/if-module/Chapter 4/Action Variables.w"
;
			wording NW = Node__get_text(prop->down->next);
			wording MW = EMPTY_WORDING;
			
{
#line 136 "inform7/if-module/Chapter 4/Action Variables.w"
	if (Preform__parse_nt_against_word_range(action_variable_NTM, NW, NULL, NULL)) {
		if (most_recent_result == NOT_APPLICABLE) return TRUE;
		NW = GET_RW(action_variable_name_NTM, 1);
		if (most_recent_result) {
			MW = GET_RW(action_variable_NTM, 1);
			int wn = Wordings__first_wn(MW);
			Word__dequote(wn);
			MW = Feeds__feed_C_string(Lexer__word_text(wn));
		}
	}

}
#line 20 "inform7/if-module/Chapter 4/Action Variables.w"
;
			
{
#line 148 "inform7/if-module/Chapter 4/Action Variables.w"
	if (Wordings__length(MW) > 1) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, MW);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_MatchedAsTooLong));
		Problems__issue_problem_segment(
			"You wrote %1, which I am reading as a request to make "
			"a new named variable for an action - a value associated "
			"with a action and which has a name. You say that it should "
			"be '(matched as \"%2\")', but I can only recognise such "
			"matches when a single keyword is used to introduce the "
			"clause, and this is more than one word.");
		Problems__issue_problem_end();
		return TRUE;
	}

}
#line 21 "inform7/if-module/Chapter 4/Action Variables.w"
;
			ActionVariables__new(an, K, NW, MW);
		}
		return TRUE;
	}
	return FALSE;
}

#line 29 "inform7/if-module/Chapter 4/Action Variables.w"
int action_variable_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 99 "inform7/if-module/Chapter 4/Action Variables.w"
		case 0: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 100 "inform7/if-module/Chapter 4/Action Variables.w"
		case 1: 
{
#line 108 "inform7/if-module/Chapter 4/Action Variables.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_BadMatchingSyntax));
	Problems__issue_problem_segment(
		"You wrote %1, which I am reading as a request to make "
		"a new named variable for an action - a value associated "
		"with a action and which has a name. The request seems to "
		"say in parentheses that the name in question is '%2', but "
		"I only recognise the form '(matched as \"some text\")' here.");
	Problems__issue_problem_end();
	*X = NOT_APPLICABLE;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 101 "inform7/if-module/Chapter 4/Action Variables.w"
		case 2: *X = FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 103 "inform7/if-module/Chapter 4/Action Variables.w"
int action_variable_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 104 "inform7/if-module/Chapter 4/Action Variables.w"
		case 0: 
{
#line 122 "inform7/if-module/Chapter 4/Action Variables.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_ActionVarAnd));
	Problems__issue_problem_segment(
		"You wrote %1, which I am reading as a request to make "
		"a new named variable for an action - a value associated "
		"with a action and which has a name. The request seems to "
		"say that the name in question is '%2', but I'd prefer to "
		"avoid 'and', 'or', 'with', or 'having' in such names, please.");
	Problems__issue_problem_end();
	*X = NOT_APPLICABLE;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 105 "inform7/if-module/Chapter 4/Action Variables.w"
		case 1: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 172 "inform7/if-module/Chapter 4/Action Variables.w"
void ActionVariables__new(action_name *an, kind *K, wording NW, wording MW) {
	if (all_nonempty_stacked_action_vars == NULL)
		all_nonempty_stacked_action_vars = SharedVariables__new_access_list();
	if (SharedVariables__set_empty(an->action_variables))
		SharedVariables__add_set_to_access_list(
			all_nonempty_stacked_action_vars, an->action_variables);

	shared_variable *stv = SharedVariables__new(an->action_variables, NW, K, FALSE);
	if (Wordings__nonempty(MW))
		SharedVariables__set_matching_text(stv, MW);

	LOGIF(ACTION_CREATIONS, "Created action variable for $l: %W (%u)\n", an, NW, K);
	if (Wordings__nonempty(MW))
		LOGIF(ACTION_CREATIONS, "Match with text: %W + SP\n", MW);
}

#line 196 "inform7/if-module/Chapter 4/Action Variables.w"
shared_variable *ActionVariables__parse_match_clause(action_name *an, wording W) {
	return SharedVariables__parse_match_clause(an->action_variables, W);
}

#line 208 "inform7/if-module/Chapter 4/Action Variables.w"
int action_name_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 27 "inform7/if-module/Chapter 4/Action Name Names.w"
void ActionNameNames__baptise(action_name *an, wording W) {
	an->naming_data.present_name = W;
	an->naming_data.past_name =
		PastParticiples__pasturise_wording(an->naming_data.present_name);
	an->naming_data.it_optional = TRUE;
	an->naming_data.abbreviable = FALSE;
	word_assemblage wa = PreformUtilities__merge(action_name_construction_NTM, 0,
		WordAssemblages__from_wording(W));
	wording AW = WordAssemblages__to_wording(&wa);
	an->naming_data.as_noun = Nouns__new_proper_noun(AW, NEUTER_GENDER, ADD_TO_LEXICON_NTOPT,
		MISCELLANEOUS_MC, ARvalues__from_action_name(an), Task__language_of_syntax());
	Vocabulary__set_flags(Lexer__word(Wordings__first_wn(W)), ACTION_PARTICIPLE_MC);
	action_name *an2;
	LOOP_OVER(an2, action_name)
		if (an != an2)
			if (ActionNameNames__action_names_overlap(an, an2)) {
				an->naming_data.it_optional = FALSE;
				an2->naming_data.it_optional = FALSE;
			}
	ActionsPlugin__notice_new_action_name(an);
}

#line 54 "inform7/if-module/Chapter 4/Action Name Names.w"
void ActionNameNames__set_irregular_past(action_name *an, wording C) {
	if (Wordings__length(C) != 1)
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_MultiwordPastParticiple),
			"a past participle must be given as a single word",
			"even if the action name itself is longer than that. (For instance, "
			"the action name 'hanging around until' should have past participle "
			"given just as 'hung'; I can already deduce the rest.)");
	wording W = an_being_parsed->naming_data.past_name;
	feed_t id = Feeds__begin();
	Feeds__feed_wording(C);
	if (Wordings__length(W) > 1) Feeds__feed_wording(Wordings__trim_first_word(W));
	an_being_parsed->naming_data.past_name = Feeds__end(id);
}

#line 72 "inform7/if-module/Chapter 4/Action Name Names.w"
wording ActionNameNames__tensed(action_name *an, int tense) {
	if (tense == IS_TENSE) return an->naming_data.present_name;
	if (tense == HASBEEN_TENSE) return an->naming_data.past_name;
	internal_error("action tense unsupported");
	return an->naming_data.present_name;
}

#line 79 "inform7/if-module/Chapter 4/Action Name Names.w"
void ActionNameNames__log(action_name *an) {
	if (an == NULL) LOG("<null-action-name>");
	else LOG("%W", ActionNameNames__tensed(an, IS_TENSE));
}

#line 101 "inform7/if-module/Chapter 4/Action Name Names.w"
int ActionNameNames__action_names_overlap(action_name *an1, action_name *an2) {
	wording W = an1->naming_data.present_name;
	wording XW = an2->naming_data.present_name;
	for (int i = Wordings__first_wn(W), j = Wordings__first_wn(XW);
		(i <= Wordings__last_wn(W)) && (j <= Wordings__last_wn(XW));
		i++, j++) {
		if ((Preform__parse_nt_against_word_range(object_pronoun_NTM, Wordings__one_word(i), NULL, NULL)) && (compare_words(i+1, j))) return TRUE;
		if ((Preform__parse_nt_against_word_range(object_pronoun_NTM, Wordings__one_word(j), NULL, NULL)) && (compare_words(j+1, i))) return TRUE;
		if (compare_words(i, j) == FALSE) return FALSE;
	}
	return FALSE;
}

#line 118 "inform7/if-module/Chapter 4/Action Name Names.w"
int ActionNameNames__non_it_length(action_name *an) {
	int s = 0;
	LOOP_THROUGH_WORDING(k, an->naming_data.present_name)
		if (!(Preform__parse_nt_against_word_range(object_pronoun_NTM, Wordings__one_word(k), NULL, NULL)))
			s++;
	return s;
}

#line 130 "inform7/if-module/Chapter 4/Action Name Names.w"
int ActionNameNames__it_optional(action_name *an) {
	return an->naming_data.it_optional;
}

#line 134 "inform7/if-module/Chapter 4/Action Name Names.w"
void ActionNameNames__make_abbreviable(action_name *an) {
	an->naming_data.abbreviable = TRUE;
}

#line 138 "inform7/if-module/Chapter 4/Action Name Names.w"
int ActionNameNames__abbreviable(action_name *an) {
	return an->naming_data.abbreviable;
}

#line 142 "inform7/if-module/Chapter 4/Action Name Names.w"
int action_rulebook_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 153 "inform7/if-module/Chapter 4/Action Name Names.w"
wording ActionNameNames__rulebook_name(action_name *an, int RB) {
	int N = 0;
	switch (RB) {
		case CHECK_RB_HL:     N = 0; break;
		case CARRY_OUT_RB_HL: N = 1; break;
		case REPORT_RB_HL:    N = 2; break;
		default: internal_error("unimplemented action rulebook");
	}
	word_assemblage wa = PreformUtilities__merge(action_rulebook_construction_NTM, N,
		WordAssemblages__from_wording(ActionNameNames__tensed(an, IS_TENSE)));
	return WordAssemblages__to_wording(&wa);
}

#line 166 "inform7/if-module/Chapter 4/Action Name Names.w"
int action_name_NTMR(wording W, int *X, void **XP) {

#line 178 "inform7/if-module/Chapter 4/Action Name Names.w"
	action_name *an;
	LOOP_OVER(an, action_name)
		if (Wordings__match(W, ActionNameNames__tensed(an, IS_TENSE))) {
			*XP = an;;
			return TRUE;
		}
	LOOP_OVER(an, action_name)
		if (Preform__parse_nt_against_word_range(action_optional_trailing_prepositions_NTM, ActionNameNames__tensed(an, IS_TENSE), NULL, NULL)) {
			wording SHW = GET_RW(action_optional_trailing_prepositions_NTM, 1);
			if (Wordings__match(W, SHW)) {
				*XP = an;;
				return TRUE;
			}
		}
	return FALSE;;
}

#line 195 "inform7/if-module/Chapter 4/Action Name Names.w"
int action_optional_trailing_prepositions_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 212 "inform7/if-module/Chapter 4/Action Name Names.w"
action_name *ActionNameNames__longest_nounless(wording W, int tense, int *posn) {
	action_name *an;
	LOOP_OVER(an, action_name)
		if (ActionSemantics__can_have_noun(an) == FALSE) {
			wording AW = ActionNameNames__tensed(an, tense);
			if (Wordings__starts_with(W, AW)) {
				if (posn) *posn = Wordings__first_wn(W) + Wordings__length(AW);
				return an;
			}
		}
	return NULL;
}

#line 66 "inform7/if-module/Chapter 4/Action Patterns.w"
action_pattern *ActionPatterns__new(wording W) {
	action_pattern *ap = CREATE(action_pattern);
	ap->ap_clauses = NULL;
	ap->text_of_pattern = W;
	ap->action_list = NULL;
	ap->parameter_kind = NULL;
	ap->duration = NULL;
	return ap;
}

#line 77 "inform7/if-module/Chapter 4/Action Patterns.w"
void ActionPatterns__log(action_pattern *ap) {
	ActionPatterns__write(DL, ap);
}

#line 81 "inform7/if-module/Chapter 4/Action Patterns.w"
void ActionPatterns__write(OUTPUT_STREAM, action_pattern *ap) {
	if (ap == NULL) WRITE("<null-ap>");
	else if (ap->parameter_kind) {
		WRITE("<parametric: ");
		APClauses__write(OUT, ap);
		WRITE(">");
	} else {
		WRITE("<action-based: ");
		if (ap->action_list == NULL) WRITE("unspecified");
		else ActionNameLists__log_briefly(ap->action_list);
		if (ap->ap_clauses) { WRITE(" * "); APClauses__write(OUT, ap); }
		if (ap->duration) { WRITE(" * duration: "); Occurrence__log(OUT, ap->duration); }
		WRITE(">");
	}
}

#line 100 "inform7/if-module/Chapter 4/Action Patterns.w"
action_pattern *ActionPatterns__parse_action_based(wording W) {
	action_pattern *ap = NULL;
	int saved = ParseActionPatterns__enter_mode(PERMIT_TRYING_OMISSION);
	if (Rules__all_action_processing_variables())
		Frames__set_shared_variable_access_list(
			Frames__current_stack_frame(), Rules__all_action_processing_variables());
	if (Preform__parse_nt_against_word_range(action_pattern_NTM, W, NULL, NULL)) ap = most_recent_result_p;
	Frames__remove_nonphrase_stack_frame();
	ParseActionPatterns__restore_mode(saved);
	return ap;
}

#line 112 "inform7/if-module/Chapter 4/Action Patterns.w"
action_pattern *ActionPatterns__parse_parametric(wording W, kind *K) {
	parse_node *spec = NULL;
	if (Preform__parse_nt_against_word_range(s_ap_parameter_NTM, W, NULL, NULL)) spec = most_recent_result_p;
	else spec = Specifications__new_UNKNOWN(W);
	if (Dash__validate_parameter(spec, K) == FALSE) return NULL;
	action_pattern *ap = ActionPatterns__new(W);
	ap->parameter_kind = K;
	APClauses__set_spec(ap, PARAMETRIC_AP_CLAUSE, spec);
	return ap;
}

#line 126 "inform7/if-module/Chapter 4/Action Patterns.w"
int ActionPatterns__involves_actions(action_pattern *ap) {
	if ((ap) && (ActionNameLists__nonempty(ap->action_list))) return TRUE;
	return FALSE;
}

#line 131 "inform7/if-module/Chapter 4/Action Patterns.w"
int ActionPatterns__covers_action(action_pattern *ap, action_name *an) {
	if (ap == NULL) return TRUE;
	return ActionNameLists__covers_action(ap->action_list, an);
}

#line 136 "inform7/if-module/Chapter 4/Action Patterns.w"
action_name *ActionPatterns__single_positive_action(action_pattern *ap) {
	if (ap) return ActionNameLists__single_positive_action(ap->action_list);
	return NULL;
}

#line 141 "inform7/if-module/Chapter 4/Action Patterns.w"
int ActionPatterns__is_named(action_pattern *ap) {
	if (ap) return ActionNameLists__is_single_NAP(ap->action_list)?TRUE:FALSE;
	return FALSE;
}

#line 146 "inform7/if-module/Chapter 4/Action Patterns.w"
void ActionPatterns__suppress_action_testing(action_pattern *ap) {
	if ((ap->duration == NULL) && (ap->action_list))
		ActionNameLists__suppress_action_testing(ap->action_list);
}

#line 154 "inform7/if-module/Chapter 4/Action Patterns.w"
int ActionPatterns__refers_to_past(action_pattern *ap) {
	if (ap->duration) return TRUE;
	return FALSE;
}

#line 159 "inform7/if-module/Chapter 4/Action Patterns.w"
void ActionPatterns__convert_to_present_tense(action_pattern *ap) {
	ap->duration = NULL;
}

#line 167 "inform7/if-module/Chapter 4/Action Patterns.w"
int ActionPatterns__makes_callings(action_pattern *ap) {
	LOOP_OVER_AP_CLAUSES(apoc, ap)
		if (Descriptions__makes_callings(apoc->clause_spec))
			return TRUE;
	return FALSE;
}

#line 184 "inform7/if-module/Chapter 4/Action Patterns.w"
int ActionPatterns__compare_specificity(action_pattern *ap1, action_pattern *ap2) {
	if ((ap1 == NULL) && (ap2)) return -1;
	if ((ap1) && (ap2 == NULL)) return 1;
	if ((ap1 == NULL) && (ap2 == NULL)) return 0;

	LOGIF(SPECIFICITIES,
		"Comparing specificity of action patterns:\n(1) $A\n(2) $A\n", ap1, ap2);

	int rv = APClauses__compare_specificity(ap1, ap2);
	if (rv != 0) return rv;

	Specifications__law(TL_IS_9038);

	rv = ActionNameLists__compare_specificity(ap1->action_list, ap2->action_list);
	if (rv != 0) return rv;

	Specifications__law(TL_IS_9039);

	rv = Occurrence__compare_specificity(ap1->duration, ap2->duration);
	if (rv != 0) return rv;

	Specifications__law(TL_IS_9040);

	rv = Conditions__compare_specificity_of_CONDITIONs(
		APClauses__spec(ap1, WHEN_AP_CLAUSE), APClauses__spec(ap2, WHEN_AP_CLAUSE));
	if (rv != 0) return rv;

	Specifications__law(TL_IS_9041);

	if ((ActionPatterns__is_named(ap1)) && (ActionPatterns__is_named(ap2) == FALSE))
		return 1;
	if ((ActionPatterns__is_named(ap1) == FALSE) && (ActionPatterns__is_named(ap2)))
		return -1;

	return 0;
}

#line 17 "inform7/if-module/Chapter 4/Action Name Lists.w"
action_name_list *ActionNameLists__new_list(anl_entry *first, int state) {
	action_name_list *list = CREATE(action_name_list);
	list->entries = first;
	list->negation_state = state;
	list->test_this_in_ap_match = TRUE;
	return list;
}

#line 36 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__listwise_negated(action_name_list *list) {
	if ((list) && (list->negation_state == ANL_NEGATED_LISTWISE)) return TRUE;
	return FALSE;
}

#line 41 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__itemwise_negated(action_name_list *list) {
	if ((list) && (list->negation_state == ANL_NEGATED_ITEMWISE)) return TRUE;
	return FALSE;
}

#line 46 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__positive(action_name_list *list) {
	if ((list == NULL) || (list->negation_state == ANL_POSITIVE)) return TRUE;
	return FALSE;
}

#line 56 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__suppress_action_testing(action_name_list *list) {
	list->test_this_in_ap_match = FALSE;
}

#line 60 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__testing(action_name_list *list) {
	if (list == NULL) return FALSE;
	return list->test_this_in_ap_match;
}

#line 78 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__new_entry_at(wording W) {
	anl_entry *entry = CREATE(anl_entry);
	entry->item = ActionNameLists__new_item();
	int at = -1;
	if (Wordings__nonempty(W)) at = Wordings__first_wn(W);
	entry->parsing_data = ActionNameLists__new_parsing_data(at);
	entry->marked_for_deletion = FALSE;
	return entry;
}

#line 94 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__mark_for_deletion(anl_entry *X) {
	if (X) X->marked_for_deletion = TRUE;
	else internal_error("tried to mark null entry for deletion");
}

#line 99 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__marked_for_deletion(anl_entry *X) {
	if (X) return X->marked_for_deletion;
	return FALSE;
}

#line 108 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__remove_entries_marked_for_deletion(action_name_list *list) {
	if (list) {
		int pos = -2;
		for (anl_entry *entry = list->entries, *prev = NULL; entry; entry = entry->next_entry) {
			if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA)) {
				ActionNameLists__log_entry(entry); LOG(" (wp %d)",
					entry->parsing_data.word_position);
			}
			int delete = FALSE;
			if (entry->marked_for_deletion) {
				delete = TRUE;
				LOGIF(ACTION_PATTERN_PARSING, ": marked, so delete\n");
			} else if (pos == entry->parsing_data.word_position) {
				delete = TRUE;
				LOGIF(ACTION_PATTERN_PARSING, ": fails to advance, so delete\n");
			} else {
				LOGIF(ACTION_PATTERN_PARSING, ": retain\n");
			}
			if (delete) {
				if (prev == NULL) list->entries = entry->next_entry;
				else prev->next_entry = entry->next_entry;
			} else {
				prev = entry;
				pos = entry->parsing_data.word_position;
			}
		}
	}
}

#line 140 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__join_to(anl_entry *earlier, anl_entry *later) {
	if (later == earlier) internal_error("loop");
	if (ActionNameLists__precedes(later, earlier)) {
		WRITE_TO(STDERR, "Earlier: "); ActionNameLists__write_entry_briefly(STDERR, earlier); WRITE_TO(STDERR, "\n");
		WRITE_TO(STDERR, "Later:   "); ActionNameLists__write_entry_briefly(STDERR, later); WRITE_TO(STDERR, "\n");
		internal_error("misordering");
	}
	earlier->next_entry = later;
}

#line 174 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__precedes(anl_entry *e1, anl_entry *e2) {
	if (e1 == NULL) return FALSE;
	if (e2 == NULL) return TRUE;

	int c = e1->parsing_data.word_position -
			e2->parsing_data.word_position;
	if (c > 0) return TRUE; if (c < 0) return FALSE;

	c = ((e1->item.nap_listed)?(e1->item.nap_listed->allocation_id):10000000) -
		((e2->item.nap_listed)?(e2->item.nap_listed->allocation_id):10000000);
	if (c > 0) return TRUE; if (c < 0) return FALSE;

	c = e1->parsing_data.abbreviation_level -
		e2->parsing_data.abbreviation_level;
	if (c < 0) return TRUE; if (c > 0) return FALSE;

	c = ((e1->item.action_listed)?(ActionNameNames__non_it_length(e1->item.action_listed)):10000000) -
		((e2->item.action_listed)?(ActionNameNames__non_it_length(e2->item.action_listed)):10000000);
	if (c > 0) return TRUE; if (c < 0) return FALSE;

	c = ((e1->item.action_listed)?(e1->item.action_listed->allocation_id):10000000) -
		((e2->item.action_listed)?(e2->item.action_listed->allocation_id):10000000);
	if (c > 0) return TRUE; if (c < 0) return FALSE;

	return FALSE;
}

#line 211 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__join_entries(anl_entry *new_list, anl_entry *main_list) {
	if (new_list == NULL) return main_list;
	if (main_list == NULL) return new_list;
	for (anl_entry *X = new_list; X; X = X->next_entry)
		for (anl_entry *Y = main_list; Y; Y = Y->next_entry)
			if (X == Y) internal_error("ANLs not disjoint");
	anl_entry *new_entry = new_list;
	while (new_entry) {
		anl_entry *next_entry = new_entry->next_entry;
		new_entry->next_entry = NULL;
		
{
#line 228 "inform7/if-module/Chapter 4/Action Name Lists.w"
	if (ActionNameLists__precedes(new_entry, main_list)) {
		ActionNameLists__join_to(new_entry, main_list);
		main_list = new_entry;
	} else {
		for (anl_entry *prev = NULL, *pos = main_list; pos; prev = pos, pos = pos->next_entry) {
			if (ActionNameLists__precedes(new_entry, pos)) {
				if (prev) ActionNameLists__join_to(prev, new_entry);
				ActionNameLists__join_to(new_entry, pos);
				break;
			}
			if (pos->next_entry == NULL) {
				ActionNameLists__join_to(pos, new_entry);
				break;
			}
		}
	}

}
#line 221 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
		new_entry = next_entry;
	}
	return main_list;
}

#line 251 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__length(action_name_list *list) {
	int C = 0;
	LOOP_THROUGH_ANL(entry, list) C++;
	return C;
}

#line 257 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__nonempty(action_name_list *list) {
	if ((list) && (list->entries)) return TRUE;
	return FALSE;
}

#line 266 "inform7/if-module/Chapter 4/Action Name Lists.w"
named_action_pattern *ActionNameLists__is_single_NAP(action_name_list *list) {
	if ((ActionNameLists__length(list) == 1) && (list->negation_state == ANL_POSITIVE)) {
		anl_item *item = ActionNameLists__first_item(list);
		return item->nap_listed;
	}
	return NULL;
}

#line 285 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_item ActionNameLists__new_item(void) {
	anl_item item;
	item.action_listed = NULL;
	item.nap_listed = NULL;
	return item;
}

#line 292 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__clear_item_data(anl_entry *entry, action_name *an) {
	entry->item.action_listed = an;
	entry->item.nap_listed = NULL;
}

#line 297 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_item *ActionNameLists__first_item(action_name_list *list) {
	if ((list) && (list->entries)) return &(list->entries->item);
	return NULL;
}

#line 309 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__compare_specificity(action_name_list *anl1, action_name_list *anl2) {
	int count1, count2;
	count1 = ActionNameLists__count_actions_covered(anl1);
	count2 = ActionNameLists__count_actions_covered(anl2);
	if (count1 < count2) return 1;
	if (count1 > count2) return -1;
	return 0;
}

#line 318 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__count_actions_covered(action_name_list *list) {
	int k = 0, infinity = NUMBER_CREATED(action_name);
	if (list == NULL) return infinity;
	if (list->entries == NULL) return infinity;
	LOOP_THROUGH_ANL(entry, list) {
		if (entry->item.nap_listed) continue;
		if ((entry->item.action_listed) && (k < infinity)) k++;
		else k = infinity;
	}
	if (ActionNameLists__positive(list) == FALSE) k = infinity - k;
	return k;
}

#line 331 "inform7/if-module/Chapter 4/Action Name Lists.w"
named_action_pattern *ActionNameLists__nap(anl_entry *entry) {
	if (entry) return entry->item.nap_listed;
	return NULL;
}

#line 336 "inform7/if-module/Chapter 4/Action Name Lists.w"
action_name *ActionNameLists__action(anl_entry *entry) {
	if (entry) return entry->item.action_listed;
	return NULL;
}

#line 348 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__covers_action(action_name_list *list, action_name *an) {
	LOOP_THROUGH_ANL(entry, list) {
		anl_item *item = &(entry->item);
		int within = FALSE;
		if (item->action_listed == an) within = TRUE;
		else if (item->nap_listed) within =
			NamedActionPatterns__covers_action(item->nap_listed, an);
		if (((within) && (ActionNameLists__positive(list))) ||
			((within == FALSE) && (ActionNameLists__positive(list) == FALSE)))
			return TRUE;
	}
	return FALSE;
}

#line 372 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_parsing_data ActionNameLists__new_parsing_data(int at) {
	anl_parsing_data parsing_data;
	parsing_data.anl_clauses = NULL;
	parsing_data.abbreviation_level = 0;
	parsing_data.word_position = -1;
	return parsing_data;
}

#line 380 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__clear_parsing_data(anl_entry *entry, wording W) {
	entry->parsing_data.anl_clauses = NULL;
	int at = -1;
	if (Wordings__nonempty(W)) at = Wordings__first_wn(W);
	entry->parsing_data.word_position = at;
	entry->parsing_data.abbreviation_level = 0;
}

#line 410 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__noun_count(anl_entry *entry) {
	int p = 0;
	LOOP_THROUGH_ANL_CLAUSES(c, entry)
		if ((c->clause_ID == NOUN_AP_CLAUSE) || (c->clause_ID == SECOND_AP_CLAUSE))
			p++;
	return p;
}

#line 418 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__has_clause(anl_entry *entry, int C) {
	LOOP_THROUGH_ANL_CLAUSES(c, entry)
		if (c->clause_ID == C) return TRUE;
	return FALSE;
}

#line 424 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_clause *ActionNameLists__get_clause(anl_entry *entry, int C) {
	LOOP_THROUGH_ANL_CLAUSES(c, entry)
		if (c->clause_ID == C) return c;
	return NULL;
}

#line 430 "inform7/if-module/Chapter 4/Action Name Lists.w"
wording ActionNameLists__get_clause_wording(anl_entry *entry, int C) {
	LOOP_THROUGH_ANL_CLAUSES(c, entry)
		if (c->clause_ID == C) return c->clause_text;
	return EMPTY_WORDING;
}

#line 439 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__set_clause_wording(anl_entry *entry, int C, wording W) {
	if (entry == NULL) internal_error("no entry");
	anl_clause *prev = NULL;
	LOOP_THROUGH_ANL_CLAUSES(c, entry) {
		if (c->clause_ID == C) {
			c->clause_text = W; return entry;
		}
		if (c->clause_ID > C) 
{
#line 454 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_clause *nc = CREATE(anl_clause);
	nc->clause_ID = C;
	nc->clause_text = W;
	nc->evaluation = NULL;
	nc->stv_to_match = NULL;
	if (prev) { nc->next_clause = c; prev->next_clause = nc; }
	else { nc->next_clause = c; entry->parsing_data.anl_clauses = nc; }
	return entry;

}
#line 446 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
		prev = c;
	}
	anl_clause *c = NULL;
	
{
#line 454 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_clause *nc = CREATE(anl_clause);
	nc->clause_ID = C;
	nc->clause_text = W;
	nc->evaluation = NULL;
	nc->stv_to_match = NULL;
	if (prev) { nc->next_clause = c; prev->next_clause = nc; }
	else { nc->next_clause = c; entry->parsing_data.anl_clauses = nc; }
	return entry;

}
#line 450 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
}

#line 466 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__set_clause_wording_and_stv(anl_entry *entry, int C,
	wording W, shared_variable *stv) {
	if (entry == NULL) internal_error("no entry");
	anl_clause *prev = NULL;
	LOOP_THROUGH_ANL_CLAUSES(c, entry) {
		if (c->clause_ID == C) {
			c->clause_text = W; c->stv_to_match = stv; return entry;
		}
		if (c->clause_ID > C) 
{
#line 482 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_clause *nc = CREATE(anl_clause);
	nc->clause_ID = C;
	nc->clause_text = W;
	nc->evaluation = NULL;
	nc->stv_to_match = stv;
	if (prev) { nc->next_clause = c; prev->next_clause = nc; }
	else { nc->next_clause = c; entry->parsing_data.anl_clauses = nc; }
	return entry;

}
#line 474 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
		prev = c;
	}
	anl_clause *c = NULL;
	
{
#line 482 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_clause *nc = CREATE(anl_clause);
	nc->clause_ID = C;
	nc->clause_text = W;
	nc->evaluation = NULL;
	nc->stv_to_match = stv;
	if (prev) { nc->next_clause = c; prev->next_clause = nc; }
	else { nc->next_clause = c; entry->parsing_data.anl_clauses = nc; }
	return entry;

}
#line 478 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
}

#line 498 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__truncate_clause(anl_entry *entry, int C, int wn) {
	anl_clause *prev = NULL;
	LOOP_THROUGH_ANL_CLAUSES(c, entry) {
		if (c->clause_ID == C) {
			c->clause_text = Wordings__up_to(c->clause_text, wn - 1);
			if (Wordings__empty(c->clause_text)) {
				if (prev) prev->next_clause = c->next_clause;
				else entry->parsing_data.anl_clauses = c->next_clause;
			}
			return;
		}
		prev = c;
	}
}

#line 517 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__add_noun(anl_entry *entry, wording W) {
	switch (ActionNameLists__noun_count(entry)) {
		case 0: ActionNameLists__set_clause_wording(entry, NOUN_AP_CLAUSE, W); break;
		case 1: ActionNameLists__set_clause_wording(entry, SECOND_AP_CLAUSE, W); break;
		default: internal_error("too many nouns for ANL entry");
	}
	return entry;
}

#line 530 "inform7/if-module/Chapter 4/Action Name Lists.w"
int ActionNameLists__word_position(anl_entry *entry) {
	if (entry) return entry->parsing_data.word_position;
	return -1;
}

#line 539 "inform7/if-module/Chapter 4/Action Name Lists.w"
action_name *ActionNameLists__single_positive_action(action_name_list *list) {
	if ((ActionNameLists__length(list) == 1) &&
		(ActionNameLists__positive(list)))
		return ActionNameLists__first_item(list)->action_listed;
	return NULL;
}

#line 551 "inform7/if-module/Chapter 4/Action Name Lists.w"
action_name *ActionNameLists__get_the_one_true_action(action_name_list *list) {
	action_name *an = ActionNameLists__single_positive_action(list);
	if (an == NULL) internal_error("Singleton ANL points to null AN");
	return an;
}

#line 570 "inform7/if-module/Chapter 4/Action Name Lists.w"
action_name *ActionNameLists__get_best_action(action_name_list *list) {
	if (ActionNameLists__positive(list) == FALSE) return NULL;
	int posn = -1;
	action_name *choice = NULL;
	LOOP_THROUGH_ANL(entry, list) {
		if (entry->item.action_listed) {
			if (entry->parsing_data.word_position != posn) {
				if (posn >= 0) return NULL;
				posn = entry->parsing_data.word_position;
			}
			if (choice == NULL) choice = entry->item.action_listed;
		} else return NULL;
	}
	return choice;
}

#line 589 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__duplicate_entry(anl_entry *entry) {
	anl_entry *new_entry = ActionNameLists__new_entry_at(EMPTY_WORDING);
	new_entry->parsing_data = entry->parsing_data;
	new_entry->parsing_data.anl_clauses = NULL;
	LOOP_THROUGH_ANL_CLAUSES(c, entry)
		ActionNameLists__set_clause_wording_and_stv(new_entry,
			c->clause_ID, c->clause_text, c->stv_to_match);
	new_entry->item = entry->item;
	new_entry->next_entry = NULL;
	return new_entry;
}

#line 604 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__log(action_name_list *list) {
	if (list == NULL) {
		LOG("<null-anl>");
	} else {
		if (ActionNameLists__listwise_negated(list)) { LOG("L-NOT[\n"); LOG_INDENT; }
		if (ActionNameLists__itemwise_negated(list)) { LOG("I-NOT[\n"); LOG_INDENT; }
		int benchmark = 0;
		LOOP_THROUGH_ANL(entry, list) {
			if ((entry->parsing_data.word_position < benchmark) || (benchmark == 0))
				benchmark = entry->parsing_data.word_position;
		}
		int c = 1;
		LOOP_THROUGH_ANL(entry, list) {
			LOG("(%d). +%d ", c, entry->parsing_data.word_position - benchmark);
			ActionNameLists__log_entry(entry);
			LOG("\n");
			c++;
		}
		if (ActionNameLists__itemwise_negated(list)) { LOG_OUTDENT; LOG("\n]\n"); }
		if (ActionNameLists__listwise_negated(list)) { LOG_OUTDENT; LOG("\n]\n"); }
	}
}

#line 627 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__log_entry(anl_entry *entry) {
	if (entry == NULL) {
		LOG("<null-entry>");
	} else {
		if (entry->marked_for_deletion) LOG(" (to be deleted)");
		ActionNameLists__log_entry_briefly(entry);
		LOOP_THROUGH_ANL_CLAUSES(c, entry)
			if (Wordings__nonempty(c->clause_text)) {
			    LOG(" "); ActionNameLists__log_clause(c);
			}
	}
}

#line 640 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__log_clause(anl_clause *c) {
	LOG("[");
	APClauses__write_clause_ID(DL, c->clause_ID, c->stv_to_match);
	LOG(": %W]", c->clause_text);
}

#line 646 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__log_briefly(action_name_list *list) {
	if (list == NULL) {
		LOG("<null-anl>");
	} else {
		if (ActionNameLists__listwise_negated(list)) LOG("L-NOT[ ");
		if (ActionNameLists__itemwise_negated(list)) LOG("I-NOT[ ");
		int c = 0;
		LOOP_THROUGH_ANL(entry, list) {
			if (c > 0) LOG(" / ");
			ActionNameLists__log_entry_briefly(entry);
			c++;
		}
		if (ActionNameLists__listwise_negated(list)) LOG(" ]");
	}
}

#line 662 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__log_entry_briefly(anl_entry *entry) {
	if (entry->item.nap_listed) {
		LOG("%W", Nouns__nominative_singular(entry->item.nap_listed->as_noun));
	} else if (entry->item.action_listed == NULL)
		LOG("ANY");
	else {
		LOG("%W", ActionNameNames__tensed(entry->item.action_listed, IS_TENSE));
	}
}

#line 672 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__write_entry_briefly(OUTPUT_STREAM, anl_entry *entry) {
	if (entry->item.nap_listed) {
		WRITE("%W", Nouns__nominative_singular(entry->item.nap_listed->as_noun));
	} else if (entry->item.action_listed == NULL)
		WRITE("ANY");
	else {
		WRITE("%W", ActionNameNames__tensed(entry->item.action_listed, IS_TENSE));
	}
}

#line 695 "inform7/if-module/Chapter 4/Action Name Lists.w"
int anl_parsing_tense = IS_TENSE;
action_name_list *ActionNameLists__parse(wording W, int tense, int *sense) {
	if (Wordings__mismatched_brackets(W)) return NULL;
	int t = anl_parsing_tense;
	anl_parsing_tense = tense;
	int r = Preform__parse_nt_against_word_range(action_list_NTM, W, NULL, NULL);
	anl_parsing_tense = t;
	if (r) {
		if (sense) *sense = most_recent_result;
		return most_recent_result_p;
	}
	return NULL;
}

#line 709 "inform7/if-module/Chapter 4/Action Name Lists.w"
int action_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 713 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 714 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 715 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 2: ; wording TW = action_list_NTM->range_result[1]; 
{
#line 730 "inform7/if-module/Chapter 4/Action Name Lists.w"
	TW = GET_RW(action_list_NTM, 1);
	anl_entry *entry = ActionNameLists__new_entry_at(W);
	ActionNameLists__add_noun(entry, TW);
	*X = TRUE;*XP = ActionNameLists__new_list(ActionNameLists__ramify(entry), ANL_POSITIVE);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 716 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 3: 
{
#line 736 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_entry *entry = ActionNameLists__new_entry_at(W);
	*X = TRUE;*XP = ActionNameLists__new_list(entry, ANL_POSITIVE);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 717 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 4: ; TW = action_list_NTM->range_result[1]; 
{
#line 740 "inform7/if-module/Chapter 4/Action Name Lists.w"
	TW = GET_RW(action_list_NTM, 1);
	anl_entry *entry = ActionNameLists__new_entry_at(W);
	ActionNameLists__set_clause_wording(entry, TAIL_AP_CLAUSE, TW);
	*X = TRUE;*XP = ActionNameLists__new_list(ActionNameLists__ramify(entry), ANL_POSITIVE);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 718 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 5: 
{
#line 746 "inform7/if-module/Chapter 4/Action Name Lists.w"
	*X = TRUE;*XP = ActionNameLists__new_list(RP[1], ANL_POSITIVE);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 720 "inform7/if-module/Chapter 4/Action Name Lists.w"
int excluded_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 721 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 0: 
{
#line 752 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_entry *entry = RP[1];
	if ((entry == NULL) ||
		(entry->item.action_listed == NULL) ||
		(ActionSemantics__can_have_noun(entry->item.action_listed) == FALSE)) {
		return FALSE;;
	}
	ActionNameLists__add_noun(entry, GET_RW(excluded_list_NTM, 1));
	*X = FALSE;*XP = ActionNameLists__new_list(ActionNameLists__ramify(entry), ANL_NEGATED_ITEMWISE);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 722 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 1: 
{
#line 749 "inform7/if-module/Chapter 4/Action Name Lists.w"
	*X = FALSE;*XP = ActionNameLists__new_list(RP[1], ANL_NEGATED_LISTWISE);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 724 "inform7/if-module/Chapter 4/Action Name Lists.w"
int minimal_common_to_text_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 725 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 726 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 1: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 740 "inform7/if-module/Chapter 4/Action Name Lists.w"
int anl_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 765 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 0: *XP = ActionNameLists__join_entries(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 766 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 768 "inform7/if-module/Chapter 4/Action Name Lists.w"
int anl_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 769 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 770 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 783 "inform7/if-module/Chapter 4/Action Name Lists.w"
int anl_entry_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 776 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 0: *XP = ActionNameLists__nap_entry(RP[1], W, EMPTY_WORDING);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 777 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 778 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 780 "inform7/if-module/Chapter 4/Action Name Lists.w"
int named_action_pattern_tailed_NTMR(wording W, int *X, void **XP) {

#line 781 "inform7/if-module/Chapter 4/Action Name Lists.w"
	for (int i=Wordings__first_wn(W); i<= Wordings__last_wn(W) - 1; i++) {
		if (Preform__parse_nt_against_word_range(named_action_pattern_NTM, Wordings__up_to(W, i), NULL, NULL)) {
			*XP = ActionNameLists__nap_entry(most_recent_result_p, W, Wordings__from(W, i+1));;
			return TRUE;
		}
	}
	return FALSE;
}

#line 799 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__nap_entry(named_action_pattern *nap, wording W, wording TW) {
	anl_entry *entry = ActionNameLists__new_entry_at(W);
	entry->item.nap_listed = nap;
	if (Wordings__nonempty(TW))
		ActionNameLists__set_clause_wording(entry, TAIL_AP_CLAUSE, TW);
	return ActionNameLists__ramify(entry);
}

#line 807 "inform7/if-module/Chapter 4/Action Name Lists.w"
int anl_entry_with_action_NTMR(wording W, int *X, void **XP) {

#line 812 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_entry *results = NULL;
	
{
#line 833 "inform7/if-module/Chapter 4/Action Name Lists.w"
	anl_entry *trial_entry = ActionNameLists__new_entry_at(EMPTY_WORDING);
	action_name *an;
	LOOP_OVER(an, action_name) {
		
{
#line 846 "inform7/if-module/Chapter 4/Action Name Lists.w"
	trial_entry->next_entry = NULL;
	ActionNameLists__clear_item_data(trial_entry, an);
	ActionNameLists__clear_parsing_data(trial_entry, W);

}
#line 836 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
		wording RW = EMPTY_WORDING;
		int abbreviated_to_tail = FALSE;
		
{
#line 856 "inform7/if-module/Chapter 4/Action Name Lists.w"
	int x_ended = FALSE;
	int it_optional = ActionNameNames__it_optional(an);
	int abbreviable = ActionNameNames__abbreviable(an);
	wording XW = ActionNameNames__tensed(an, anl_parsing_tense);
	int w_m = Wordings__first_wn(W), x_m = Wordings__first_wn(XW), n = 0;
	while ((w_m <= Wordings__last_wn(W)) && (x_m <= Wordings__last_wn(XW))) {
		if (Lexer__word(x_m++) != Lexer__word(w_m++)) {
			if ((abbreviable) && (it_optional) && (n >= 1)) {
				x_ended = TRUE; abbreviated_to_tail = TRUE; x_m--; w_m--;
			} else goto NoMatch;
			break;
		}
		n++;
		if (x_m > Wordings__last_wn(XW)) { x_ended = TRUE; break; }
		if (Preform__parse_nt_against_word_range(object_pronoun_NTM, Wordings__one_word(x_m), NULL, NULL)) {
			if (w_m > Wordings__last_wn(W)) x_ended = TRUE; else {
				int j = -1, k;
				for (k=(it_optional)?(w_m):(w_m+1); k<=Wordings__last_wn(W); k++)
					if (Lexer__word(k) == Lexer__word(x_m+1)) { j = k; break; }
				if (j<0) goto NoMatch;
				if (j-1 >= w_m)
					ActionNameLists__add_noun(trial_entry, Wordings__new(w_m, j-1));
				else
					ActionNameLists__add_noun(trial_entry, EMPTY_WORDING);
				w_m = j; x_m++;
			}
		}
		if (x_ended) break;
	}
	if ((w_m > Wordings__last_wn(W)) && (x_ended == FALSE)) {
		if (abbreviable) x_ended = TRUE; else goto NoMatch;
	}
	if (x_m <= Wordings__last_wn(XW))
		trial_entry->parsing_data.abbreviation_level = Wordings__last_wn(XW)-x_m+1;
	RW = Wordings__from(W, w_m);

}
#line 839 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
		
{
#line 901 "inform7/if-module/Chapter 4/Action Name Lists.w"
	if (Wordings__nonempty(RW)) {
		if ((ActionSemantics__can_have_noun(an)) && (abbreviated_to_tail == FALSE)) {
			ActionNameLists__add_noun(trial_entry, RW);
		} else {
			ActionNameLists__set_clause_wording(trial_entry, TAIL_AP_CLAUSE, RW);
		}
	}

}
#line 840 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
		
{
#line 914 "inform7/if-module/Chapter 4/Action Name Lists.w"
	results = ActionNameLists__join_entries(trial_entry, results);
	trial_entry = ActionNameLists__new_entry_at(EMPTY_WORDING);

}
#line 841 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
		NoMatch: ;
	}

}
#line 813 "inform7/if-module/Chapter 4/Action Name Lists.w"
;
	results = ActionNameLists__ramify(results);
	if (results) {
		*XP = results;; return TRUE;
	}
	return FALSE;;
}

#line 964 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *ActionNameLists__ramify(anl_entry *results) {
	for (anl_entry *entry = results; entry; ) {
		anl_entry *next = entry->next_entry;
		ActionNameLists__explode(entry);
		entry = next;
	}
	for (anl_entry *prev = NULL, *entry = results; entry; entry = entry->next_entry)
		if (Wordings__nonempty(ActionNameLists__get_clause_wording(entry, TAIL_AP_CLAUSE))) {
			if (prev) prev->next_entry = entry->next_entry;
			else results = entry->next_entry;
		} else {
			prev = entry;
		}
	return results;
}

#line 984 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__explode(anl_entry *entry) {
	int tc = -1;
	if (ActionNameLists__has_clause(entry, TAIL_AP_CLAUSE)) tc = TAIL_AP_CLAUSE;
	else if (ActionNameLists__has_clause(entry, SECOND_AP_CLAUSE)) tc = SECOND_AP_CLAUSE;
	else if (ActionNameLists__has_clause(entry, NOUN_AP_CLAUSE)) tc = NOUN_AP_CLAUSE;
	else return;
	wording TW = ActionNameLists__get_clause_wording(entry, tc);
	ActionNameLists__explode_clause(entry, tc, Wordings__first_wn(TW));
}

#line 1003 "inform7/if-module/Chapter 4/Action Name Lists.w"
anl_entry *currently_exploding_entry = NULL;
int currently_exploding_clause = -1;
int explosions_count = 0;
void ActionNameLists__explode_clause(anl_entry *entry, int tc, int from_wn) {
	anl_entry *saved = currently_exploding_entry;
	int saved_C = currently_exploding_clause;
	currently_exploding_entry = entry;
	currently_exploding_clause = tc;
	wording TW = ActionNameLists__get_clause_wording(entry, tc);
	explosions_count++;
	int start = explosions_count;
	LOG_INDENT;
	for (int w = from_wn; ((w < Wordings__last_wn(TW)) && (start == explosions_count)); w++) {
		if (Preform__parse_nt_against_word_range(text_precluding_divergence_NTM, Wordings__one_word(w), NULL, NULL)) { w++; continue; }
		Preform__parse_nt_against_word_range(detonate_at_divergence_points_NTM, Wordings__from(TW, w), NULL, NULL);
	}
	LOG_OUTDENT;
	currently_exploding_entry = saved;
	currently_exploding_clause = saved_C;
}

#line 1024 "inform7/if-module/Chapter 4/Action Name Lists.w"
int text_precluding_divergence_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 1032 "inform7/if-module/Chapter 4/Action Name Lists.w"
int detonate_at_divergence_points_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 1049 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 0: 
{
#line 1059 "inform7/if-module/Chapter 4/Action Name Lists.w"
	wording T = GET_RW(detonate_at_divergence_points_NTM, 1);
	ActionNameLists__detonate(IN_THE_PRESENCE_OF_AP_CLAUSE, NULL, T, W);
	return FALSE;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 1050 "inform7/if-module/Chapter 4/Action Name Lists.w"
		case 1: 
{
#line 1054 "inform7/if-module/Chapter 4/Action Name Lists.w"
	wording T = GET_RW(detonate_at_divergence_points_NTM, 1);
	ActionNameLists__detonate(IN_AP_CLAUSE, NULL, T, W);
	return FALSE;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 1073 "inform7/if-module/Chapter 4/Action Name Lists.w"
int clause_opening_NTMR(wording W, int *X, void **XP) {

#line 1068 "inform7/if-module/Chapter 4/Action Name Lists.w"
	if (Word__unexpectedly_upper_case(Wordings__first_wn(W)) == FALSE) {
		action_name *chief_an = currently_exploding_entry->item.action_listed;
		if (chief_an) {
			shared_variable_set *stvo = chief_an->action_variables;
			if (stvo) {
				shared_variable *stv;
				LOOP_OVER_LINKED_LIST(stv, shared_variable, stvo->variables) {
					wording VW = stv->match_wording_text;
					if (Wordings__starts_with(W, VW)) {
						wording T = Wordings__from(W, Wordings__first_wn(W) + Wordings__length(VW));
						int potential_C = APClauses__clause_ID_for_action_variable(stv);
						ActionNameLists__detonate(potential_C, stv, T, W);
					}
				}
			}
		}
	}
	return FALSE;;
}

#line 1107 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__detonate(int potential_C, shared_variable *stv, wording T, wording W) {
	if (ActionNameLists__has_clause(currently_exploding_entry, potential_C) == FALSE) {
		anl_entry *extra = ActionNameLists__duplicate_entry(currently_exploding_entry);

		anl_entry *Y = extra, *X = currently_exploding_entry;
		ActionNameLists__set_clause_wording(X, potential_C, T);
		anl_clause *extra_clause = ActionNameLists__get_clause(X, potential_C);
		extra_clause->stv_to_match = stv;
		ActionNameLists__truncate_clause(X, currently_exploding_clause, Wordings__first_wn(W));

		anl_entry *n = currently_exploding_entry->next_entry;
		currently_exploding_entry->next_entry = extra;
		extra->next_entry = n;
		ActionNameLists__explode_clause(Y, currently_exploding_clause, Wordings__first_wn(W)+1);
		ActionNameLists__explode_clause(X, potential_C, Wordings__first_wn(T)+1);
	}
}

#line 1129 "inform7/if-module/Chapter 4/Action Name Lists.w"
void ActionNameLists__test_list(wording W) {
	LOG("Action name list for: %W\n", W);
	action_name_list *anl = ActionNameLists__parse(W, IS_TENSE, NULL);
	LOG("$L\n", anl);
}

#line 33 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__clause_ID_for_action_variable(shared_variable *stv) {
	int D = -1;
	PluginCalls__divert_AP_clause_ID(stv, &D); if (D >= 0) return D;
	int oid = 1 + stv->owner->allocation_id;
	int off = SharedVariables__get_index(stv);
	return 1000*oid + off;
}

#line 41 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__write_clause_ID(OUTPUT_STREAM, int C, shared_variable *stv) {
	switch (C) {
		case PARAMETRIC_AP_CLAUSE:         WRITE("parameter"); break;
		case ACTOR_AP_CLAUSE:              WRITE("actor"); break;
		case NOUN_AP_CLAUSE:               WRITE("noun"); break;
		case SECOND_AP_CLAUSE:             WRITE("second"); break;
		case IN_AP_CLAUSE:                 WRITE("in"); break;
		case IN_THE_PRESENCE_OF_AP_CLAUSE: WRITE("in-presence"); break;
		case WHEN_AP_CLAUSE:               WRITE("when"); break;
		case TAIL_AP_CLAUSE:               WRITE("tail"); break;
	}
	PluginCalls__write_AP_clause_ID(OUT, C);
	if (stv) {
		WRITE("{");
		NonlocalVariables__write(OUT, SharedVariables__get_variable(stv));
		WRITE("}");
	}
}

#line 83 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
ap_clause *APClauses__find_clause(action_pattern *ap, int C, int make) {
	if (ap) {
		ap_clause *last = NULL;
		LOOP_OVER_AP_CLAUSES(apoc, ap) {
			if (apoc->clause_ID == C) return apoc;
			if (apoc->clause_ID > C) {
				if (make) 
{
#line 105 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
	ap_clause *new_apoc = CREATE(ap_clause);
	new_apoc->clause_ID = C;
	new_apoc->stv_to_match = NULL;
	new_apoc->clause_spec = NULL;
	new_apoc->clause_options = 0;
	if (last == NULL) ap->ap_clauses = new_apoc; else last->next = new_apoc;
	new_apoc->next = apoc;
	return new_apoc;

}
#line 89 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"

				else return NULL;
			}
			last = apoc;
		}
		if (make) {
			ap_clause *apoc = NULL;
			
{
#line 105 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
	ap_clause *new_apoc = CREATE(ap_clause);
	new_apoc->clause_ID = C;
	new_apoc->stv_to_match = NULL;
	new_apoc->clause_spec = NULL;
	new_apoc->clause_options = 0;
	if (last == NULL) ap->ap_clauses = new_apoc; else last->next = new_apoc;
	new_apoc->next = apoc;
	return new_apoc;

}
#line 96 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
;
		}
	} else {
		if (make) internal_error("cannot make clause in null AP");
	}
	return NULL;
}

#line 117 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
ap_clause *APClauses__clause(action_pattern *ap, int C) {
	return APClauses__find_clause(ap, C, FALSE);
}

#line 121 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
ap_clause *APClauses__ensure_clause(action_pattern *ap, int C) {
	return APClauses__find_clause(ap, C, TRUE);
}

#line 130 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
parse_node *APClauses__spec(action_pattern *ap, int C) {
	ap_clause *apoc = APClauses__clause(ap, C);
	return (apoc)?(apoc->clause_spec):NULL;
}

#line 135 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__set_spec(action_pattern *ap, int C, parse_node *val) {
	if (val == NULL) {
		ap_clause *apoc = APClauses__clause(ap, C);
		if (apoc) apoc->clause_spec = val;
	} else {
		ap_clause *apoc = APClauses__ensure_clause(ap, C);
		apoc->clause_spec = val;
	}
}

#line 149 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__validate(ap_clause *apoc, kind *K) {
	if ((apoc) && (Dash__validate_parameter(apoc->clause_spec, K) == FALSE))
		return FALSE;
	return TRUE;
}

#line 164 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__opt(ap_clause *apoc, int opt) {
	if (apoc == NULL) return FALSE;
	if ((apoc->clause_options & opt) != 0) return TRUE;
	return FALSE;
}

#line 170 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__set_opt(ap_clause *apoc, int opt) {
	if (apoc == NULL) internal_error("no such apoc");
	if ((apoc->clause_options & opt) == 0) apoc->clause_options += opt;
}

#line 175 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__clear_opt(ap_clause *apoc, int opt) {
	if (apoc == NULL) internal_error("no such apoc");
	if (apoc->clause_options & opt) apoc->clause_options -= opt;
}

#line 183 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__write(OUTPUT_STREAM, action_pattern *ap) {
	int c = 0;
	LOOP_OVER_AP_CLAUSES(apoc, ap) {
		if (c++ > 0) WRITE(" ");
		APClauses__write_clause_ID(OUT, apoc->clause_ID, apoc->stv_to_match);
		WRITE(": ");
		instance *I = Specifications__object_exactly_described_if_any(apoc->clause_spec);
		if (I) {
			Instances__write(OUT, I);
		} else if (Specifications__is_description(apoc->clause_spec)) {
			pcalc_prop *prop = Specifications__to_proposition(apoc->clause_spec);
			Propositions__write(OUT, prop);
		} else {
			WRITE("%P", apoc->clause_spec);
		}
		if (APClauses__opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT)) WRITE("[allow-region]");
		if (APClauses__opt(apoc, ACTOR_IS_NOT_PLAYER_APCOPT)) WRITE("[not-player]");
		if (APClauses__opt(apoc, REQUEST_APCOPT)) WRITE("[request]");
	}
}

#line 215 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__make_actor_anyone_except_player(action_pattern *ap) {
	ap_clause *apoc = APClauses__ensure_clause(ap, ACTOR_AP_CLAUSE);
	APClauses__set_opt(apoc, ACTOR_IS_NOT_PLAYER_APCOPT);
}

#line 220 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__actor_is_anyone_except_player(action_pattern *ap) {
	ap_clause *apoc = APClauses__clause(ap, ACTOR_AP_CLAUSE);
	if (APClauses__opt(apoc, ACTOR_IS_NOT_PLAYER_APCOPT)) return TRUE;
	return FALSE;
}

#line 231 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__set_request(action_pattern *ap) {
	ap_clause *apoc = APClauses__ensure_clause(ap, ACTOR_AP_CLAUSE);
	APClauses__set_opt(apoc, REQUEST_APCOPT);
}

#line 236 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__clear_request(action_pattern *ap) {
	ap_clause *apoc = APClauses__ensure_clause(ap, ACTOR_AP_CLAUSE);
	APClauses__clear_opt(apoc, REQUEST_APCOPT);
}

#line 241 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__is_request(action_pattern *ap) {
	ap_clause *apoc = APClauses__clause(ap, ACTOR_AP_CLAUSE);
	if (APClauses__opt(apoc, REQUEST_APCOPT)) return TRUE;
	return FALSE;
}

#line 252 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
void APClauses__set_action_variable_spec(action_pattern *ap, shared_variable *stv,
	parse_node *spec) {
	if (stv == NULL) internal_error("no shared variable for apoc");
	int C = APClauses__clause_ID_for_action_variable(stv);
	ap_clause *apoc = APClauses__ensure_clause(ap, C);
	apoc->stv_to_match = stv;
	apoc->clause_spec = spec;
	PluginCalls__new_action_variable_clause(ap, apoc);
}

#line 262 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
ap_clause *APClauses__advance_to_next_av_clause(ap_clause *apoc) {
	while ((apoc) && (apoc->stv_to_match == NULL)) apoc = apoc->next;
	return apoc;
}

#line 267 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__has_action_variable_clauses(action_pattern *ap) {
	if ((ap) && (APClauses__advance_to_next_av_clause(ap->ap_clauses))) return TRUE;
	return FALSE;
}

#line 272 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__count_action_variable_clauses(action_pattern *ap) {
	int n = 0;
	if (ap)
		for (ap_clause *apoc = APClauses__advance_to_next_av_clause(ap->ap_clauses); apoc;
			apoc = APClauses__advance_to_next_av_clause(apoc->next))
			n++;
	return n;
}

#line 281 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__compare_specificity_of_av_clauses(action_pattern *ap1, action_pattern *ap2) {
	int rct1 = APClauses__count_action_variable_clauses(ap1);
	int rct2 = APClauses__count_action_variable_clauses(ap2);

	if (rct1 > rct2) return 1;
	if (rct1 < rct2) return -1;
	if (rct1 == 0) return 0;

	ap_clause *apoc1 = APClauses__advance_to_next_av_clause(ap1->ap_clauses),
		*apoc2 = APClauses__advance_to_next_av_clause(ap2->ap_clauses);
	while ((apoc1) && (apoc2)) {
		int off1 = SharedVariables__get_index(apoc1->stv_to_match);
		int off2 = SharedVariables__get_index(apoc2->stv_to_match);
		if (off1 == off2) {
			int rv = Specifications__compare_specificity(
				apoc1->clause_spec, apoc2->clause_spec, NULL);
			if (rv != 0) return rv;
			apoc1 = APClauses__advance_to_next_av_clause(apoc1->next);
			apoc2 = APClauses__advance_to_next_av_clause(apoc2->next);
		}
		if (off1 < off2) apoc1 = APClauses__advance_to_next_av_clause(apoc1->next);
		if (off1 > off2) apoc2 = APClauses__advance_to_next_av_clause(apoc2->next);
	}
	return 0;
}

#line 320 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__aspect(ap_clause *apoc) {
	switch (apoc->clause_ID) {
		case PARAMETRIC_AP_CLAUSE:         return PARAMETRIC_APCA;
		case ACTOR_AP_CLAUSE:              return PRIMARY_APCA;
		case NOUN_AP_CLAUSE:               return PRIMARY_APCA;
		case SECOND_AP_CLAUSE:             return PRIMARY_APCA;
		case IN_AP_CLAUSE:                 return IN_APCA;
		case IN_THE_PRESENCE_OF_AP_CLAUSE: return PRESENCE_APCA;
		case WHEN_AP_CLAUSE:               return WHEN_APCA;
		case TAIL_AP_CLAUSE:               return TAIL_APCA;
	}
	int rv = -1;
	PluginCalls__aspect_of_AP_clause_ID(apoc->clause_ID, &rv);
	if (rv >= 0) return rv;
	return MISC_APCA;
}

#line 340 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__number_with_aspect(action_pattern *ap, int A) {
	int c = 0;
	LOOP_OVER_AP_CLAUSES(apoc, ap)
		if (APClauses__aspect(apoc) == A)
			c++;
	return c;
}

#line 351 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__count_aspects(action_pattern *ap) {
	int asps[NO_DEFINED_APCA_VALUES];
	for (int a=0; a<NO_DEFINED_APCA_VALUES; a++) asps[a] = FALSE;
	LOOP_OVER_AP_CLAUSES(apoc, ap) asps[APClauses__aspect(apoc)] = TRUE;
	if ((ap) && (ap->duration)) asps[WHEN_APCA] = TRUE;
	int c = 0;
	for (int a=0; a<NO_DEFINED_APCA_VALUES; a++) if (asps[a]) c++;
	return c;
}

#line 366 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__viable_in_past_tense(action_pattern *ap) {
	if (ExplicitActions__ap_overspecific(ap)) return FALSE;
	LOOP_OVER_AP_CLAUSES(apoc, ap)
		if (APClauses__aspect(apoc) == PRIMARY_APCA)
			if (APClauses__pta_acceptable(apoc->clause_spec) == FALSE)
				return FALSE;
	return TRUE;
}

#line 375 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__pta_acceptable(parse_node *spec) {
	if (spec == NULL) return TRUE;
	if (Specifications__is_description(spec) == FALSE) return TRUE;
	if (Specifications__object_exactly_described_if_any(spec)) return TRUE;
	return FALSE;
}

#line 388 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__compare_specificity(action_pattern *ap1, action_pattern *ap2) {
	Specifications__law(TL_IS_9042);
	int rv = APClauses__cmp_clause(PARAMETRIC_AP_CLAUSE, ap1, ap2); if (rv) return rv;

	int ignore_in = FALSE;
	rv = 0; PluginCalls__compare_AP_specificity(ap1, ap2, &rv, &ignore_in);
	if (rv != 0) return rv;

	if (ignore_in == FALSE) {
		Specifications__law(TL_IS_9043);
		rv = APClauses__cmp_clause(IN_AP_CLAUSE, ap1, ap2); if (rv) return rv;
	}

	Specifications__law(TL_IS_9044);

	rv = APClauses__cmp_clause(IN_THE_PRESENCE_OF_AP_CLAUSE, ap1, ap2); if (rv) return rv;

	rv = APClauses__compare_specificity_of_av_clauses(ap1, ap2);
	if (rv != 0) return rv;

	Specifications__law(TL_IS_9045);
	rv = APClauses__cmp_clause(SECOND_AP_CLAUSE, ap1, ap2); if (rv) return rv;

	Specifications__law(TL_IS_9046);
	rv = APClauses__cmp_clause(NOUN_AP_CLAUSE, ap1, ap2); if (rv) return rv;

	Specifications__law(TL_IS_9047);
	rv = APClauses__cmp_clause(ACTOR_AP_CLAUSE, ap1, ap2); if (rv) return rv;

	return 0;
}

#line 420 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__cmp_clause(int C, action_pattern *ap1, action_pattern *ap2) {
	return APClauses__cmp_clauses(C, ap1, C, ap2);
}

#line 424 "inform7/if-module/Chapter 4/Action Pattern Clauses.w"
int APClauses__cmp_clauses(int C1, action_pattern *ap1, int C2, action_pattern *ap2) {
	return Specifications__compare_specificity(
		APClauses__spec(ap1, C1), APClauses__spec(ap2, C2), NULL);
}

#line 42 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int parse_action_pattern_mode = 0;

#line 44 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ParseActionPatterns__enter_mode(int pm) {
	int was = parse_action_pattern_mode;
	parse_action_pattern_mode |= pm;
	return was;
}

#line 50 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ParseActionPatterns__exit_mode(int pm) {
	int was = parse_action_pattern_mode;
	if (parse_action_pattern_mode & pm)
		parse_action_pattern_mode -= pm;
	return was;
}

#line 57 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
void ParseActionPatterns__restore_mode(int saved) {
	parse_action_pattern_mode = saved;
}

#line 61 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int if_can_omit_trying_NTMR(wording W, int *X, void **XP) {

#line 63 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (parse_action_pattern_mode & PERMIT_TRYING_OMISSION) return TRUE;
	return FALSE;;
}

#line 67 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int if_nonconstant_action_context_NTMR(wording W, int *X, void **XP) {

#line 68 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	return (parse_action_pattern_mode & FORBID_NONCONSTANT_ACTION_PARAMETERS)?FALSE:TRUE;
}

#line 71 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int s_ap_parameter_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 72 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 73 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 1: return FAIL_NONTERMINAL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 74 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 75 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 3: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 76 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 4: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 82 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int prevailing_ap_tense = IS_TENSE;
int ParseActionPatterns__change_tense(int tense) {
	int saved = prevailing_ap_tense;
	prevailing_ap_tense = tense;
	return saved;
}
void ParseActionPatterns__restore_tense(int saved) {
	prevailing_ap_tense = saved;
}
int ParseActionPatterns__current_tense(void) {
	return prevailing_ap_tense;
}

#line 103 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
action_name_list *ParseActionPatterns__list_of_actions_only(wording W, int *anyone) {
	*anyone = FALSE;
	action_name_list *anl = NULL;
	int saved = ParseActionPatterns__enter_mode(PERMIT_TRYING_OMISSION + SCANNING_ANL_ONLY);
	if (Preform__parse_nt_against_word_range(action_pattern_NTM, W, NULL, NULL)) {
		action_pattern *ap = (action_pattern *) most_recent_result_p;
		anl = ap->action_list;
		if ((ActionNameLists__nonempty(anl)) && (most_recent_result == ACTOR_EXP_UNIVERSAL))
			*anyone = TRUE;
	}
	ParseActionPatterns__restore_mode(saved);
	return anl;
}

#line 117 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int s_action_pattern_as_value_NTMR(wording W, int *X, void **XP) {

#line 144 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (Wordings__mismatched_brackets(W)) { return FALSE;; }
	if (Lexer__word(Wordings__first_wn(W)) == OPENBRACE_V) { return FALSE;; }
	int saved = ParseActionPatterns__enter_mode(0);
	ParseActionPatterns__enter_mode(PERMIT_TRYING_OMISSION);
	action_pattern *ap = NULL;
	if (Preform__parse_nt_against_word_range(action_pattern_NTM, W, NULL, NULL)) {
		ap = most_recent_result_p;
		parse_node *supposed_actor = APClauses__spec(ap, ACTOR_AP_CLAUSE);
		if ((supposed_actor) &&
			(Dash__validate_parameter(supposed_actor, K_person) == FALSE)) {
			ParseActionPatterns__exit_mode(PERMIT_TRYING_OMISSION);
			if (Preform__parse_nt_against_word_range(action_pattern_NTM, W, NULL, NULL)) ap = most_recent_result_p; else ap = NULL;
		}
	}
	ParseActionPatterns__restore_mode(saved);
	if (ap) {
		*XP = AConditions__new_action_TEST_VALUE(ap, W);;
		return TRUE;
	}
	return FALSE;;
}

#line 166 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int s_action_pattern_as_condition_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 173 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: *XP = AConditions__new_action_TEST_VALUE(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 175 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int s_action_pattern_as_negated_condition_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 176 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: *XP = AConditions__new_action_TEST_VALUE(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 178 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int s_past_action_pattern_as_condition_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 179 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: *XP = AConditions__new_past_action_TEST_VALUE(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 181 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int s_past_action_pattern_as_negated_condition_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 182 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: *XP = AConditions__new_past_action_TEST_VALUE(RP[1], W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 194 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int action_pattern_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 198 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: 
{
#line 247 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__set_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_REQUESTED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 199 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 1: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 200 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 2: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 201 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 3: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 202 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 4: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 203 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 5: *X = ACTOR_IMP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 204 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 6: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 206 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int we_are_action_pattern_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 207 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: 
{
#line 247 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__set_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_REQUESTED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 208 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 1: 
{
#line 247 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__set_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_REQUESTED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 209 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 2: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 210 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 3: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 211 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 4: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 212 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 5: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 213 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 6: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 214 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 7: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 215 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 8: *X = ACTOR_IMP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 216 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 9: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 218 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int action_pattern_negated_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 219 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: 
{
#line 247 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__set_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_REQUESTED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 220 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 1: 
{
#line 247 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__set_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_REQUESTED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 221 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 2: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 222 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 3: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 223 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 4: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 224 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 5: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 225 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 6: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 226 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 7: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 227 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 8: *X = ACTOR_IMP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 228 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 9: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 230 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int action_pattern_past_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 231 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: 
{
#line 247 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__set_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_REQUESTED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 232 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 1: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 233 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 2: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 234 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 3: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 235 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 4: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 236 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 5: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 238 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int action_pattern_past_negated_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 239 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: 
{
#line 247 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__set_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_REQUESTED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 240 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 1: 
{
#line 252 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[2];
	APClauses__clear_request(ap); APClauses__set_spec(ap, ACTOR_AP_CLAUSE, RP[1]);
	*X = ACTOR_NAMED;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 241 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 2: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 242 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 3: 
{
#line 257 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__make_actor_anyone_except_player(ap);
	*X = ACTOR_EXP_UNIVERSAL;*XP = ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 243 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 4: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 244 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 5: *X = ACTOR_EXP_PLAYER;*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 261 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int actor_description_NTMR(wording W, int *X, void **XP) {

#line 280 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (parse_action_pattern_mode & PERMIT_TRYING_OMISSION) {
		int bl = 0;
		LOOP_THROUGH_WORDING(i, W)
			if (i > Wordings__first_wn(W)) {
				if (Lexer__word(i) == OPENBRACKET_V) bl++;
				if (Lexer__word(i) == CLOSEBRACKET_V) bl--;
				if ((bl == 0) && (Preform__parse_nt_against_word_range(probable_participle_NTM, Wordings__one_word(i), NULL, NULL))) {
					if (Preform__parse_nt_against_word_range(k_kind_NTM, Wordings__up_to(W, i-1), NULL, NULL)) continue;
					parse_node *try_stem = NULL;
					instance *I;
					int old_state = ParseActionPatterns__enter_mode(SUPPRESS_AP_PARSING);
					if (Preform__parse_nt_against_word_range(s_ap_parameter_NTM, Wordings__up_to(W, i-1), NULL, NULL)) try_stem = most_recent_result_p;
					ParseActionPatterns__restore_mode(old_state);
					int k = 0;
					LOOP_THROUGH_WORDING(j, Wordings__up_to(W, i-1))
						if (Vocabulary__test_flags(j, ACTION_PARTICIPLE_MC)) k++;
					if (k>0) continue;
					I = Rvalues__to_object_instance(try_stem);
					if (I) {
						noun *N = Instances__get_noun(I);
						if (Nouns__nominative_singular_includes(N, Lexer__word(i))) continue;
					}
					if ((Lvalues__get_storage_form(try_stem) == LOCAL_VARIABLE_NT) ||
						(Lvalues__get_storage_form(try_stem) == NONLOCAL_VARIABLE_NT) ||
						(Node__is(try_stem, CONSTANT_NT)) ||
						(Specifications__is_description(try_stem))) {
						*XP = try_stem;;
						return i-1;
					}
				}
			}
	}
	return 0;
}

#line 315 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ap_three_present_NTMR(wording W, int *X, void **XP) {

#line 321 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (parse_action_pattern_mode & SUPPRESS_AP_PARSING) return FALSE;
	int saved = ParseActionPatterns__change_tense(IS_TENSE);
	action_pattern *ap = ParseActionPatterns__level_three(W);
	ParseActionPatterns__restore_tense(saved);
	if (ap) { *XP = ap;; return TRUE; }
	return FALSE;;
}

#line 329 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ap_three_past_NTMR(wording W, int *X, void **XP) {

#line 330 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (parse_action_pattern_mode & SUPPRESS_AP_PARSING) return FALSE;
	int saved = ParseActionPatterns__change_tense(HASBEEN_TENSE);
	action_pattern *ap = ParseActionPatterns__level_three(W);
	ParseActionPatterns__restore_tense(saved);
	if (ap) { *XP = ap;; return TRUE; }
	return FALSE;;
}

#line 344 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
action_pattern *ParseActionPatterns__level_three(wording W) {
	
{
#line 363 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (Wordings__empty(W)) internal_error("PAP on illegal word range");
	if (Lexer__word(Wordings__first_wn(W)) == OPENBRACE_V) return NULL;
	unsigned int d = Vocabulary__disjunction_of_flags(W);
	if (((ParseActionPatterns__current_tense() == IS_TENSE) &&
		((d & (ACTION_PARTICIPLE_MC+NAMED_AP_MC)) == 0))) {
		pap_failure_reason = NOPARTICIPLE_PAPF;
		return NULL;
	}

}
#line 345 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
;
	LOGIF(ACTION_PATTERN_PARSING, "Parse action pattern (tense %d): %W\n",
		ParseActionPatterns__current_tense(), W);
	time_period *duration = Occurrence__parse(W);
	if (duration) W = Occurrence__unused_wording(duration);
	pap_failure_reason = MISC_PAPF;
	action_pattern *ap = ParseActionPatterns__level_four(W);
	if (ap) ap->duration = duration;
	LOGIF(ACTION_PATTERN_PARSING, "PAP result (pfr %d): $A\n", pap_failure_reason, ap);
	return ap;
}

#line 357 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ap_four_pronominal_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 386 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
wording pronominal_action_wording = EMPTY_WORDING_INIT;

#line 388 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
action_pattern *ParseActionPatterns__level_four(wording W) {
	if (Preform__parse_nt_against_word_range(ap_four_pronominal_NTM, W, NULL, NULL)) {
		if (Wordings__nonempty(pronominal_action_wording)) {
			LOGIF(ACTION_PATTERN_PARSING, "Pronominal is %W\n", W);
			if (Preform__parse_nt_against_word_range(ap_five_NTM, pronominal_action_wording, NULL, NULL)) return most_recent_result_p;
		}
	} else {
		if (Preform__parse_nt_against_word_range(ap_five_NTM, W, NULL, NULL)) {
			pronominal_action_wording = W;
			LOGIF(ACTION_PATTERN_PARSING, "Set pronominal to: %W\n", W);
			return most_recent_result_p;
		}
	}
	return NULL;
}

#line 404 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ap_five_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 411 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 0: 
{
#line 417 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	action_pattern *ap = RP[1]; APClauses__set_spec(ap, WHEN_AP_CLAUSE, RP[2]);
	if (pap_failure_reason == MISC_PAPF) pap_failure_reason = WHENOKAY_PAPF;
	*XP = ap;;

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 412 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 1: *X = R[1];*XP = RP[1];;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 413 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 2: 
{
#line 422 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	pap_failure_reason = WHENOKAY_PAPF;
	return FALSE;

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 414 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
		case 3: 
{
#line 426 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (pap_failure_reason != WHENOKAY_PAPF) pap_failure_reason = WHEN_PAPF;
	return FALSE;

}
;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 445 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ap_five_condition_NTMR(wording W, int *X, void **XP) {

#line 435 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	stack_frame *phsf = NULL;
	if (Frames__current_stack_frame() == NULL) phsf = Frames__new_nonphrasal();
	SharedVariables__append_access_list(
		Frames__get_shared_variable_access_list(), all_nonempty_stacked_action_vars);
	LOGIF(ACTION_PATTERN_PARSING, "A when clause <%W> is suspected.\n", W);
	parse_node *when_cond = NULL;
	int s = pap_failure_reason;
	int saved = ParseActionPatterns__exit_mode(PERMIT_TRYING_OMISSION);
	if (Preform__parse_nt_against_word_range(s_condition_NTM, W, NULL, NULL)) when_cond = most_recent_result_p;
	pap_failure_reason = s;
	ParseActionPatterns__restore_mode(saved);
	if (phsf) Frames__remove_nonphrase_stack_frame();
	if ((when_cond) && (Dash__validate_conditional_clause(when_cond))) {
		LOGIF(ACTION_PATTERN_PARSING, "When clause validated: $P.\n", when_cond);
		*XP = when_cond;;
		return TRUE;
	}
	return FALSE;;
}

#line 455 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
int ap_six_NTMR(wording W, int *X, void **XP) {

#line 461 "inform7/if-module/Chapter 4/Parse Action Patterns.w"
	if (Wordings__mismatched_brackets(W)) { return FALSE;; }
	if (parse_action_pattern_mode & SCANNING_ANL_ONLY) {
		action_name_list *list = ActionNameLists__parse(W, prevailing_ap_tense, NULL);
		if (list == NULL) { return FALSE;; }
		action_pattern *ap = ActionPatterns__new(W);
		ap->action_list = list;
		*XP = ap;;
		return TRUE;
	} else {
		LOGIF(ACTION_PATTERN_PARSING, "Parsing action pattern: %W\n", W);
		LOG_INDENT;
		action_pattern *ap = ParseClauses__ap_seven(W);
		LOGIF(ACTION_PATTERN_PARSING, "Level Seven on %W gives $A\n", W, ap);
		LOG_OUTDENT;
		if (ap) { *XP = ap;; return TRUE; }
	}
	return FALSE;;
}

#line 21 "inform7/if-module/Chapter 4/Parse Clauses.w"
action_pattern *ParseClauses__ap_seven(wording W) {
	LOGIF(ACTION_PATTERN_PARSING, "Level Seven on: %W\n", W);
	action_name_list *list =
		ActionNameLists__parse(W, ParseActionPatterns__current_tense(), NULL);
	LOGIF(ACTION_PATTERN_PARSING, "Action name list for %W is:\n$L", W, list);
	if (ActionNameLists__length(list) == 0) return NULL;

	
{
#line 71 "inform7/if-module/Chapter 4/Parse Clauses.w"
	anl_entry *viable = NULL; int at = -1;
	LOOP_THROUGH_ANL(entry, list) {
		if (ActionNameLists__word_position(entry) != at) {
			if ((at >= 0) && (viable == NULL)) return NULL;
			at = ActionNameLists__word_position(entry);
			viable = NULL;
		} else {
			if (viable) {
				ActionNameLists__mark_for_deletion(entry);
				continue;
			}
		}
		action_name *an = ActionNameLists__action(entry);
		int fail = FALSE, entry_options = 0;
		
{
#line 105 "inform7/if-module/Chapter 4/Parse Clauses.w"
	int saved_pap = pap_failure_reason;
	LOOP_THROUGH_ANL_CLAUSES(c, entry) {
		if (fail) break;
		LOG_INDENT;
		if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA)) {
			LOG("parsing "); ActionNameLists__log_clause(c); LOG(" - ");
		}
		if (Wordings__nonempty(c->clause_text)) {
			int opts = 0; PluginCalls__parse_AP_clause(an, c, &opts);
			if (opts != 0) {
				entry_options |= opts;
			} else if ((c->clause_ID == SECOND_AP_CLAUSE) && (an) && (K_understanding) &&
				(Kinds__eq(ActionSemantics__kind_of_second(an), K_understanding)) &&
				(Preform__parse_nt_against_word_range(understanding_action_irregular_operand_NTM, c->clause_text, NULL, NULL))) {
				parse_node *val = ParsingPlugin__rvalue_from_command_grammar(NULL);
				Node__set_text(val, c->clause_text);
				c->evaluation = val;
			} else if (Preform__parse_nt_against_word_range(action_operand_NTM, c->clause_text, NULL, NULL)) {
				if (most_recent_result) c->evaluation = most_recent_result_p;
				else c->evaluation = Specifications__from_kind(K_thing);
			} else {
				fail = TRUE;
			}
			if ((K_understanding) && (Rvalues__is_CONSTANT_of_kind(c->evaluation, K_text)))
				Node__set_kind_of_value(c->evaluation, K_understanding);
		}
		if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA)) {
			if (fail) LOG("fail\n");
			else LOG("$P\n", c->evaluation);
		}
		LOG_OUTDENT;
	}
	pap_failure_reason = saved_pap;

}
#line 85 "inform7/if-module/Chapter 4/Parse Clauses.w"
;
		if (fail) { ActionNameLists__mark_for_deletion(entry); continue; }
		PluginCalls__act_on_ANL_entry_options(entry, entry_options, &fail);
		if (fail) { ActionNameLists__mark_for_deletion(entry); continue; }
		
{
#line 158 "inform7/if-module/Chapter 4/Parse Clauses.w"
	LOOP_THROUGH_ANL_CLAUSES(c, entry) {
		if (fail) break;
		LOG_INDENT;
		if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA)) {
			LOG("validating "); ActionNameLists__log_clause(c); LOG(" - ");
		}
		kind *check = NULL;
		switch (c->clause_ID) {
			case NOUN_AP_CLAUSE:
				check = K_object;
				if (an) check = ActionSemantics__kind_of_noun(an);
				break;
			case SECOND_AP_CLAUSE:
				check = K_object;
				if (an) check = ActionSemantics__kind_of_second(an);
				break;
			case IN_AP_CLAUSE:
				check = K_object;
				break;
			case IN_THE_PRESENCE_OF_AP_CLAUSE:
				check = K_object;
				break;
		}
		if (c->stv_to_match) {
			int rv = FALSE;
			if (PluginCalls__validate_AP_clause(an, c, &rv)) {
				if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA))
					LOG("referred to feature - ");
				if (rv == FALSE) {
					if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA)) {
						LOG("failed badly with problem\n");
					}
					LOG_OUTDENT;
					return NULL;
				}
			} else {
				check = SharedVariables__get_kind(c->stv_to_match);
			}
		}
		if (Node__is(c->evaluation, UNKNOWN_NT)) fail = TRUE;
		else {
			if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA))
				LOG("using Dash with kind %u - ", check);
			if ((check) && (Dash__validate_parameter(c->evaluation, check) == FALSE))
				fail = TRUE;
		}
		if (Log__aspect_switched_on(ACTION_PATTERN_PARSING_DA)) {
			if (fail) LOG("fail\n"); else LOG("pass\n");
		}
		LOG_OUTDENT;
	}

}
#line 89 "inform7/if-module/Chapter 4/Parse Clauses.w"
;
		if (fail) { ActionNameLists__mark_for_deletion(entry); continue; }
		viable = entry;
	}
	if (viable == NULL) return NULL;
	ActionNameLists__remove_entries_marked_for_deletion(list);

}
#line 28 "inform7/if-module/Chapter 4/Parse Clauses.w"
;
	LOGIF(ACTION_PATTERN_PARSING, "Reduced to viability:\n$L", list);

	
{
#line 215 "inform7/if-module/Chapter 4/Parse Clauses.w"
	int N = 0;
	LOOP_THROUGH_ANL(entry, list)
		if (entry->parsing_data.anl_clauses)
			N++;
	if (N > 1) {
		pap_failure_reason = MIXEDNOUNS_PAPF;
		LOGIF(ACTION_PATTERN_PARSING, "Rejecting with mixed nouns\n");
		return NULL;
	}

}
#line 31 "inform7/if-module/Chapter 4/Parse Clauses.w"
;
	
{
#line 238 "inform7/if-module/Chapter 4/Parse Clauses.w"
	int immiscible = FALSE, no_oow = 0, no_iw = 0, no_of_pars = 0;

	kind *kinds_observed_in_list[2];
	kinds_observed_in_list[0] = NULL;
	kinds_observed_in_list[1] = NULL;
	LOOP_THROUGH_ANL(entry, list)
		if (ActionNameLists__nap(entry) == NULL) {
			int nouns_in_entry = ActionNameLists__noun_count(entry);
			if (nouns_in_entry > 0) {
				if (no_of_pars > 0) immiscible = TRUE;
				no_of_pars = nouns_in_entry;
			}
			action_name *this = ActionNameLists__action(entry);
			if (this) {
				if (ActionSemantics__is_out_of_world(this)) no_oow++; else no_iw++;

				if (nouns_in_entry >= 1) {
					kind *K = ActionSemantics__kind_of_noun(this);
					kind *A = kinds_observed_in_list[0];
					if ((A) && (K) && (Kinds__eq(A, K) == FALSE))
						immiscible = TRUE;
					kinds_observed_in_list[0] = K;
				}
				if (nouns_in_entry >= 2) {
					kind *K = ActionSemantics__kind_of_second(this);
					kind *A = kinds_observed_in_list[1];
					if ((A) && (K) && (Kinds__eq(A, K) == FALSE))
						immiscible = TRUE;
					kinds_observed_in_list[1] = K;
				}
			}
		}
	if ((no_oow > 0) && (no_iw > 0)) immiscible = TRUE;

	LOOP_THROUGH_ANL(entry, list) {
		action_name *an = ActionNameLists__action(entry);
		if (an) {
			if ((no_of_pars >= 1) && (ActionSemantics__can_have_noun(an) == FALSE))
				immiscible = TRUE;
			if ((no_of_pars >= 2) && (ActionSemantics__can_have_second(an) == FALSE))
				immiscible = TRUE;
		}
	}

	if (immiscible) {
		pap_failure_reason = IMMISCIBLE_PAPF;
		LOGIF(ACTION_PATTERN_PARSING, "Rejecting with immiscible actions\n");
		return NULL;
	}

}
#line 32 "inform7/if-module/Chapter 4/Parse Clauses.w"
;

	
{
#line 291 "inform7/if-module/Chapter 4/Parse Clauses.w"
	action_pattern *ap = ActionPatterns__new(W);
	anl_item *first = ActionNameLists__first_item(list);
	if ((first) && ((first->action_listed) || (first->nap_listed))) ap->action_list = list;
	LOOP_THROUGH_ANL(entry, list)
		LOOP_THROUGH_ANL_CLAUSES(c, entry) {
			LOGIF(ACTION_PATTERN_PARSING,
				"Succeeds with clause %d = '%W'\n", c->clause_ID, c->clause_text);
			if (c->stv_to_match)
				APClauses__set_action_variable_spec(ap, c->stv_to_match, c->evaluation);
			else
				APClauses__set_spec(ap, c->clause_ID, c->evaluation);
		}
	return ap;

}
#line 34 "inform7/if-module/Chapter 4/Parse Clauses.w"
;
}

#line 37 "inform7/if-module/Chapter 4/Parse Clauses.w"
int action_operand_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 144 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 0: *X = FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 145 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 1: *X = FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 146 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 2: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 148 "inform7/if-module/Chapter 4/Parse Clauses.w"
int understanding_action_irregular_operand_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 149 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 0: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 150 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 1: *X = FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 311 "inform7/if-module/Chapter 4/Parse Clauses.w"
void ParseClauses__perform_pattern_internal_test(OUTPUT_STREAM,
	struct internal_test_case *itc) {
	int saved = ParseActionPatterns__enter_mode(PERMIT_TRYING_OMISSION);
	Preform__parse_nt_against_word_range(perform_ap_test_NTM, itc->text_supplying_the_case, NULL, NULL);
	ParseActionPatterns__restore_mode(saved);
}

#line 318 "inform7/if-module/Chapter 4/Parse Clauses.w"
int perform_ap_test_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 324 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 0: ; ActionNameLists__test_list(perform_ap_test_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 325 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 1: 
{
#line 340 "inform7/if-module/Chapter 4/Parse Clauses.w"
	LOG("%W: $A\n", W, RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 326 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 2: 
{
#line 343 "inform7/if-module/Chapter 4/Parse Clauses.w"
	int rv = ActionPatterns__compare_specificity(RP[1], RP[2]);
	int rv_converse = ActionPatterns__compare_specificity(RP[2], RP[1]);
	LOG("%W: ", W);
	if (rv > 0) LOG("left is more specific\n");
	if (rv < 0) LOG("right is more specific\n");
	if (rv == 0) LOG("equally specific\n");
	if (rv_converse != -1*rv) LOG("*** Not antisymmetric ***\n");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 327 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 3: 
{
#line 352 "inform7/if-module/Chapter 4/Parse Clauses.w"
	LOG("%W: failed to parse\n", W);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 329 "inform7/if-module/Chapter 4/Parse Clauses.w"
int test_ap_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 330 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 0: 
{
#line 355 "inform7/if-module/Chapter 4/Parse Clauses.w"
	wording W = GET_RW(test_ap_NTM, 1);
	named_action_pattern *nap = NamedActionPatterns__add(RP[1], W);
	action_pattern *new_ap = ActionPatterns__new(W);
	anl_entry *entry = ActionNameLists__new_entry_at(W);
	entry->item.nap_listed = nap;
	new_ap->action_list = ActionNameLists__new_list(entry, ANL_POSITIVE);
	*XP = new_ap;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 331 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 1: *XP = ParseClauses__set_reg(R[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 332 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 333 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 3: *XP = ParseClauses__read_reg(R[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 334 "inform7/if-module/Chapter 4/Parse Clauses.w"
		case 4: *XP = ParseClauses__ap_seven(test_ap_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 336 "inform7/if-module/Chapter 4/Parse Clauses.w"
int test_register_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 367 "inform7/if-module/Chapter 4/Parse Clauses.w"
int ap_test_register_initialised = FALSE;
action_pattern *ap_test_register[5];

#line 370 "inform7/if-module/Chapter 4/Parse Clauses.w"
action_pattern *ParseClauses__read_reg(int r) {
	if ((r < 0) || (r >= 5)) internal_error("bad AP register");
	if (ap_test_register_initialised == FALSE) {
		ap_test_register_initialised = TRUE;
		for (int i=0; i<5; i++) ap_test_register[i] = NULL;
	}
	return ap_test_register[r];
}

#line 379 "inform7/if-module/Chapter 4/Parse Clauses.w"
action_pattern *ParseClauses__set_reg(int r, action_pattern *ap) {
	ParseClauses__read_reg(r);
	ap_test_register[r] = ap;
	return ParseClauses__read_reg(r);
}

#line 27 "inform7/if-module/Chapter 4/Explicit Actions.w"
explicit_action *ExplicitActions__from_action_pattern(action_pattern *ap, int *reason) {
	if (ExplicitActions__ap_underspecific(ap)) { *reason = UNDERSPECIFIC_EA_FAILURE; return NULL; }
	if (ExplicitActions__ap_overspecific(ap)) { *reason = OVERSPECIFIC_EA_FAILURE; return NULL; }
	*reason = 0;
	explicit_action *ea = CREATE(explicit_action);
	ea->action = ActionNameLists__get_the_one_true_action(ap->action_list);
	ea->request = APClauses__is_request(ap);
	ea->actor = APClauses__spec(ap, ACTOR_AP_CLAUSE);
	ea->first_noun = APClauses__spec(ap, NOUN_AP_CLAUSE);
	ea->second_noun = APClauses__spec(ap, SECOND_AP_CLAUSE);
	ea->as_described = ap;
	return ea;
}

#line 46 "inform7/if-module/Chapter 4/Explicit Actions.w"
int ExplicitActions__ap_underspecific(action_pattern *ap) {
	action_name *an = ActionPatterns__single_positive_action(ap);
	if (an == NULL) return TRUE;
	if ((ActionSemantics__must_have_noun(an)) &&
		(APClauses__spec(ap, NOUN_AP_CLAUSE) == NULL)) return TRUE;
	if ((ActionSemantics__must_have_second(an)) &&
		(APClauses__spec(ap, SECOND_AP_CLAUSE) == NULL)) return TRUE;
	if ((ActionSemantics__can_have_noun(an)) &&
		(ExplicitActions__clause_unspecific(ap, NOUN_AP_CLAUSE))) return TRUE;
	if ((ActionSemantics__can_have_second(an)) &&
		(ExplicitActions__clause_unspecific(ap, SECOND_AP_CLAUSE))) return TRUE;
	if (ExplicitActions__clause_unspecific(ap, ACTOR_AP_CLAUSE)) return TRUE;
	if (APClauses__actor_is_anyone_except_player(ap)) return TRUE;
	return FALSE;
}

#line 62 "inform7/if-module/Chapter 4/Explicit Actions.w"
int ExplicitActions__clause_unspecific(action_pattern *ap, int C) {
	parse_node *spec = APClauses__spec(ap, C);
	if (spec == NULL) return FALSE;
	if (Specifications__is_description(spec) == FALSE) return FALSE;
	return TRUE;
}

#line 74 "inform7/if-module/Chapter 4/Explicit Actions.w"
int ExplicitActions__ap_overspecific(action_pattern *ap) {
	LOOP_OVER_AP_CLAUSES(apoc, ap)
		if ((APClauses__aspect(apoc) != PRIMARY_APCA) && (apoc->clause_spec))
			return TRUE;
	if (ap->duration) return TRUE;
	return FALSE;
}

#line 26 "inform7/if-module/Chapter 4/Named Action Patterns.w"
void NamedActionPatterns__characterise(action_pattern *ap, wording W) {
	LOGIF(ACTION_PATTERN_PARSING, "Characterising the action:\n$A...as %W\n", ap, W);

	if (Preform__parse_nt_against_word_range(article_NTM, W, NULL, NULL)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NamedAPIsArticle),
			"there's only an article here",
			"not a name, so I'm not sure what this action is supposed to be.");
		return;
	}

	if (APClauses__spec(ap, ACTOR_AP_CLAUSE)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NamedAPWithActor),
			"behaviour characterised by named action patterns can only specify the action",
			"not the actor: as a result, it cannot include requests to other people to "
			"do things.");
		return;
	}

	NamedActionPatterns__add(ap, W);
}

#line 50 "inform7/if-module/Chapter 4/Named Action Patterns.w"
named_action_pattern *NamedActionPatterns__add(action_pattern *ap, wording W) {
	named_action_pattern *nap = NamedActionPatterns__by_name(W);
	if (nap == NULL) nap = NamedActionPatterns__new(W);
	named_action_pattern_entry *nape = CREATE(named_action_pattern_entry);
	nape->behaviour = ap;
	nape->where_decided = current_sentence;
	ADD_TO_LINKED_LIST(nape, named_action_pattern_entry, nap->patterns);
	return nap;
}

#line 60 "inform7/if-module/Chapter 4/Named Action Patterns.w"
named_action_pattern *NamedActionPatterns__by_name(wording W) {
	parse_node *p = Lexicon__retrieve(NAMED_AP_MC, W);
	if (p) return ARvalues__to_named_action_pattern(p);
	return NULL;
}

#line 66 "inform7/if-module/Chapter 4/Named Action Patterns.w"
named_action_pattern *NamedActionPatterns__new(wording W) {
	named_action_pattern *nap = CREATE(named_action_pattern);
	nap->patterns = NEW_LINKED_LIST(named_action_pattern_entry);
	nap->text_of_declaration = W;
	nap->compilation_data = RTNamedActionPatterns__new(nap);
	nap->as_noun = Nouns__new_proper_noun(W, NEUTER_GENDER, ADD_TO_LEXICON_NTOPT,
		NAMED_AP_MC, ARvalues__from_named_action_pattern(nap), Task__language_of_syntax());
	return nap;
}

#line 76 "inform7/if-module/Chapter 4/Named Action Patterns.w"
int named_action_pattern_NTMR(wording W, int *X, void **XP) {

#line 80 "inform7/if-module/Chapter 4/Named Action Patterns.w"
	named_action_pattern *nap = NamedActionPatterns__by_name(W);
	if (nap) {
		*XP = nap;; return TRUE;
	}
	return FALSE;;
}

#line 91 "inform7/if-module/Chapter 4/Named Action Patterns.w"
int NamedActionPatterns__covers_action(named_action_pattern *nap, action_name *an) {
	named_action_pattern_entry *nape;
	if (nap)
		LOOP_OVER_LINKED_LIST(nape, named_action_pattern_entry, nap->patterns)
			if (ActionPatterns__covers_action(nape->behaviour, an))
				return TRUE;
	return FALSE;
}

#line 14 "inform7/if-module/Chapter 4/Going.w"
void GoingPlugin__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_ACTION_NOTIFY_PLUG, GoingPlugin__new_action_notify);
	PluginCalls__plug(WRITE_AP_CLAUSE_ID_PLUG, GoingPlugin__write_clause_ID);
	PluginCalls__plug(ASPECT_OF_AP_CLAUSE_ID_PLUG, GoingPlugin__aspect);
	PluginCalls__plug(DIVERT_AP_CLAUSE_PLUG, GoingPlugin__divert_clause_ID);
	PluginCalls__plug(PARSE_AP_CLAUSE_PLUG, GoingPlugin__parse_clause);
	PluginCalls__plug(VALIDATE_AP_CLAUSE_PLUG, GoingPlugin__validate);
	PluginCalls__plug(NEW_AP_CLAUSE_PLUG, GoingPlugin__new_clause);
	PluginCalls__plug(ACT_ON_ANL_ENTRY_OPTIONS_PLUG, GoingPlugin__act_on_options);
	PluginCalls__plug(COMPARE_AP_SPECIFICITY_PLUG, GoingPlugin__compare_specificity);

	PluginCalls__plug(SET_PATTERN_MATCH_REQUIREMENTS_PLUG,
		RTGoing__set_pattern_match_requirements);
	PluginCalls__plug(COMPILE_PATTERN_MATCH_CLAUSE_PLUG,
		RTGoing__compile_pattern_match_clause);
#pragma clang diagnostic pop
}

#line 34 "inform7/if-module/Chapter 4/Going.w"
int going_action_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 42 "inform7/if-module/Chapter 4/Going.w"
action_name *going_action = NULL;
int GoingPlugin__new_action_notify(action_name *an) {
	if (Preform__parse_nt_against_word_range(going_action_NTM, ActionNameNames__tensed(an, IS_TENSE), NULL, NULL)) going_action = an;
	return FALSE;
}

#line 51 "inform7/if-module/Chapter 4/Going.w"
inter_name *GoingPlugin__id(void) {
	if (going_action == NULL) return 0;
	return going_action->compilation_data.variables_id;
}

#line 68 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__write_clause_ID(OUTPUT_STREAM, int C) {
	switch (C) {
		case GOING_FROM_AP_CLAUSE:    WRITE("going-from"); return TRUE;
		case GOING_TO_AP_CLAUSE:      WRITE("going-to"); return TRUE;
		case GOING_THROUGH_AP_CLAUSE: WRITE("going-through"); return TRUE;
		case GOING_BY_AP_CLAUSE:      WRITE("going-by"); return TRUE;
		case PUSHING_AP_CLAUSE:       WRITE("pushing"); return TRUE;
	}
	return FALSE;
}

#line 79 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__aspect(int C, int *A) {
	switch (C) {
		case GOING_FROM_AP_CLAUSE:    *A = IN_APCA; return TRUE;
		case GOING_TO_AP_CLAUSE:      *A = IN_APCA; return TRUE;
		case GOING_THROUGH_AP_CLAUSE: *A = GOING_APCA; return TRUE;
		case GOING_BY_AP_CLAUSE:      *A = GOING_APCA; return TRUE;
		case PUSHING_AP_CLAUSE:       *A = GOING_APCA; return TRUE;
	}
	return FALSE;
}

#line 99 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__divert_clause_ID(shared_variable *stv, int *id) {
	inter_name *oin = SharedVariables__get_owner_iname(stv);
	int off = SharedVariables__get_index(stv);
	if ((going_action) && (oin == GoingPlugin__id())) {
		switch (off) {
			case 0: *id = GOING_FROM_AP_CLAUSE; return TRUE;
			case 1: *id = GOING_TO_AP_CLAUSE; return TRUE;
			case 2: *id = GOING_THROUGH_AP_CLAUSE; return TRUE;
			case 3: *id = GOING_BY_AP_CLAUSE; return TRUE;
			case 4: *id = PUSHING_AP_CLAUSE; return TRUE;
		}
	}
	return FALSE;
}

#line 120 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__new_clause(action_pattern *ap, ap_clause *apoc) {
	if ((apoc->clause_ID == GOING_FROM_AP_CLAUSE) ||
		(apoc->clause_ID == GOING_TO_AP_CLAUSE))
		APClauses__set_opt(apoc, ALLOW_REGION_AS_ROOM_APCOPT);
	return FALSE;
}

#line 130 "inform7/if-module/Chapter 4/Going.w"
void GoingPlugin__go_nowhere(action_pattern *ap) {
	APClauses__set_spec(ap, GOING_TO_AP_CLAUSE, Rvalues__new_nothing_object_constant());
}

#line 134 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__going_nowhere(action_pattern *ap) {
	if (Rvalues__is_nothing_object_constant(APClauses__spec(ap, GOING_TO_AP_CLAUSE)))
		return TRUE;
	return FALSE;
}

#line 143 "inform7/if-module/Chapter 4/Going.w"
void GoingPlugin__go_somewhere(action_pattern *ap) {
	APClauses__set_spec(ap, GOING_TO_AP_CLAUSE, Descriptions__from_kind(K_room, FALSE));
}

#line 147 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__going_somewhere(action_pattern *ap) {
	parse_node *val = APClauses__spec(ap, GOING_TO_AP_CLAUSE);
	if ((Descriptions__is_kind_like(val)) && (Kinds__eq(Descriptions__explicit_kind(val), K_room)))
		return TRUE;
	return FALSE;
}

#line 154 "inform7/if-module/Chapter 4/Going.w"
int going_action_irregular_operand_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 161 "inform7/if-module/Chapter 4/Going.w"
		case 0: *X = NOWHERE_AP_CLAUSE_OPTION;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 162 "inform7/if-module/Chapter 4/Going.w"
		case 1: *X = SOMEWHERE_AP_CLAUSE_OPTION;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 168 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__parse_clause(action_name *an, anl_clause *c, int *bits) {
	if ((c->clause_ID == NOUN_AP_CLAUSE) && (an) && (an == going_action) &&
		(Preform__parse_nt_against_word_range(going_action_irregular_operand_NTM, c->clause_text, NULL, NULL))) { *bits |= most_recent_result; }
	return FALSE;
}

#line 178 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__act_on_options(anl_entry *entry, int entry_options, int *fail) {
	if (entry_options & NOWHERE_AP_CLAUSE_OPTION) {
		wording W = ActionNameLists__get_clause_wording(entry, NOUN_AP_CLAUSE);
		ActionNameLists__truncate_clause(entry, NOUN_AP_CLAUSE, 0);
		if (ActionNameLists__has_clause(entry, GOING_TO_AP_CLAUSE)) *fail = TRUE;
		else {
			ActionNameLists__set_clause_wording(entry, GOING_TO_AP_CLAUSE, W);
			anl_clause *c = ActionNameLists__get_clause(entry, GOING_TO_AP_CLAUSE);
			c->evaluation = Rvalues__new_nothing_object_constant();
		}
	}
	if (entry_options & SOMEWHERE_AP_CLAUSE_OPTION) {
		wording W = ActionNameLists__get_clause_wording(entry, NOUN_AP_CLAUSE);
		ActionNameLists__truncate_clause(entry, NOUN_AP_CLAUSE, 0);
		if (ActionNameLists__has_clause(entry, GOING_TO_AP_CLAUSE)) *fail = TRUE;
		else {
			ActionNameLists__set_clause_wording(entry, GOING_TO_AP_CLAUSE, W);
			anl_clause *c = ActionNameLists__get_clause(entry, GOING_TO_AP_CLAUSE);
			c->evaluation = Descriptions__from_kind(K_room, FALSE);
		}
	}
	return FALSE;
}

#line 205 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__validate(action_name *an, anl_clause *c, int *outcome) {
	char *keyword = NULL; kind *ka = NULL, *kb = NULL;
	switch (c->clause_ID) {
		case GOING_FROM_AP_CLAUSE: keyword = "from"; ka = K_room; kb = K_region; break;
		case GOING_TO_AP_CLAUSE: keyword = "to"; ka = K_room; kb = K_region; break;
		case GOING_BY_AP_CLAUSE: keyword = "by"; ka = K_thing; kb = NULL; break;
		case GOING_THROUGH_AP_CLAUSE: keyword = "through"; ka = K_door; kb = NULL; break;
		case PUSHING_AP_CLAUSE: keyword = "with"; ka = K_thing; kb = NULL; break;
	}
	if (keyword == NULL) return FALSE;
	*outcome = GoingPlugin__check_clause(c->evaluation, keyword, ka, kb);
	return TRUE;
}

#line 223 "inform7/if-module/Chapter 4/Going.w"
parse_node *PM_GoingWrongKind_issued_at = NULL;
parse_node *PM_GoingWithoutObject_issued_at = NULL;
int GoingPlugin__check_clause(parse_node *spec, char *keyword, kind *ka, kind *kb) {
	if (spec == NULL) return TRUE;
	if (Rvalues__is_nothing_object_constant(spec)) return TRUE;
	if (Specifications__is_description_like(spec)) {
		instance *oref = Specifications__object_exactly_described_if_any(spec);
		if ((oref == NULL) || (ka == NULL) || (Instances__of_kind(oref, ka)) ||
			((kb) && (Instances__of_kind(oref, kb)))) return TRUE;
		if (PM_GoingWrongKind_issued_at == current_sentence) return TRUE;
		PM_GoingWrongKind_issued_at = current_sentence;
		Problems__quote_source(1, current_sentence);
		Problems__quote_object(2, oref);
		Problems__quote_text(3, keyword);
		Problems__quote_kind(4, ka);
		Problems__quote_kind(5, Instances__to_kind(oref));
		if (kb) Problems__quote_kind(6, kb);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_GoingWrongKind));
		if (kb)
		Problems__issue_problem_segment(
			"In the sentence %1, %2 seems to be intended as something the "
			"player might be going %3, but this has the wrong kind: %5 "
			"rather than %4 or %6.");
		else
		Problems__issue_problem_segment(
			"In the sentence %1, %2 seems to be intended as something the player "
			"might be going %3, but this has the wrong kind: %5 rather than %4.");
		Problems__issue_problem_end();
		return TRUE;
	}
	if (PM_GoingWithoutObject_issued_at == current_sentence) return TRUE;
	PM_GoingWithoutObject_issued_at = current_sentence;
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Node__get_text(spec));
	Problems__quote_text(3, keyword);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_GoingWithoutObject));
	Problems__issue_problem_segment(
		"In the sentence %1, '%2' seems to be intended as something the player "
		"might be going %3, but it doesn't make sense in that context.");
	Problems__issue_problem_end();
	return FALSE;
}

#line 271 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__need_to_check_destination_exists(action_pattern *ap) {
	if ((APClauses__spec(ap, GOING_TO_AP_CLAUSE) == NULL) &&
			((APClauses__spec(ap, GOING_FROM_AP_CLAUSE) != NULL) ||
			(APClauses__spec(ap, GOING_BY_AP_CLAUSE) != NULL) ||
			(APClauses__spec(ap, GOING_THROUGH_AP_CLAUSE) != NULL) ||
			(APClauses__spec(ap, PUSHING_AP_CLAUSE) != NULL)))
		return TRUE;
	return FALSE;
}

#line 287 "inform7/if-module/Chapter 4/Going.w"
int GoingPlugin__compare_specificity(action_pattern *ap1, action_pattern *ap2, int *rv,
	int *ignore_in) {
	*rv = 0;

	Specifications__law(TL_IS_9048);

	int rct1 = APClauses__number_with_aspect(ap1, GOING_APCA);
	int rct2 = APClauses__number_with_aspect(ap2, GOING_APCA);
	if (rct1 > rct2) { *rv = 1; return TRUE; }
	if (rct1 < rct2) { *rv = -1; return TRUE; }

	*ignore_in = TRUE;

	*rv = APClauses__cmp_clause(PUSHING_AP_CLAUSE, ap1, ap2); if (*rv) return TRUE;
	*rv = APClauses__cmp_clause(GOING_BY_AP_CLAUSE, ap1, ap2); if (*rv) return TRUE;
	*rv = APClauses__cmp_clause(GOING_THROUGH_AP_CLAUSE, ap1, ap2); if (*rv) return TRUE;

	Specifications__law(TL_IS_9049);

	rct1 = APClauses__number_with_aspect(ap1, IN_APCA);
	rct2 = APClauses__number_with_aspect(ap2, IN_APCA);
	if (rct1 > rct2) { *rv = 1; return TRUE; }
	if (rct1 < rct2) { *rv = -1; return TRUE; }

	int suspend_usual_from_and_room = FALSE;

	if ((APClauses__spec(ap1, GOING_FROM_AP_CLAUSE)) &&
		(APClauses__spec(ap1, IN_AP_CLAUSE) == NULL) &&
		(APClauses__spec(ap2, IN_AP_CLAUSE)) &&
		(APClauses__spec(ap2, GOING_FROM_AP_CLAUSE) == NULL)) {
		*rv = APClauses__cmp_clauses(GOING_FROM_AP_CLAUSE, ap1, IN_AP_CLAUSE, ap2);
		if (*rv) return TRUE;
		suspend_usual_from_and_room = TRUE;
	}

	if ((APClauses__spec(ap2, GOING_FROM_AP_CLAUSE)) &&
		(APClauses__spec(ap2, IN_AP_CLAUSE) == NULL) &&
		(APClauses__spec(ap1, IN_AP_CLAUSE)) &&
		(APClauses__spec(ap1, GOING_FROM_AP_CLAUSE) == NULL)) {
		*rv = APClauses__cmp_clauses(IN_AP_CLAUSE, ap1, GOING_FROM_AP_CLAUSE, ap2);
		if (*rv) return TRUE;
		suspend_usual_from_and_room = TRUE;
	}

	if (suspend_usual_from_and_room == FALSE) {
		*rv = APClauses__cmp_clause(GOING_FROM_AP_CLAUSE, ap1, ap2); if (*rv) return TRUE;
		*rv = APClauses__cmp_clause(IN_AP_CLAUSE, ap1, ap2); if (*rv) return TRUE;
	}

	*rv = APClauses__cmp_clause(GOING_TO_AP_CLAUSE, ap1, ap2); if (*rv) return TRUE;

	return FALSE;
}

#line 17 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
actions_rcd_data *ActionRules__new_rcd_data(id_runtime_context_data *idrcd) {
	actions_rcd_data *ard = CREATE(actions_rcd_data);
	ard->always_test_actor = FALSE;
	ard->never_test_actor = FALSE;
	ard->marked_for_anyone = FALSE;
	return ard;
}

#line 28 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
int ActionRules__new_rcd(id_runtime_context_data *idrcd) {
	CREATE_RCD_FEATURE_DATA(actions, idrcd, ActionRules__new_rcd_data)
	return FALSE;
}

#line 36 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
void ActionRules__set_always_test_actor(id_runtime_context_data *idrcd) {
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) arcd->always_test_actor = TRUE;
}

#line 41 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
int ActionRules__get_always_test_actor(id_runtime_context_data *idrcd) {
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) return arcd->always_test_actor;
	return FALSE;
}

#line 47 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
void ActionRules__clear_always_test_actor(id_runtime_context_data *idrcd) {
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) arcd->always_test_actor = FALSE;
}

#line 52 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
void ActionRules__set_never_test_actor(id_runtime_context_data *idrcd) {
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) arcd->never_test_actor = TRUE;
}

#line 57 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
int ActionRules__get_never_test_actor(id_runtime_context_data *idrcd) {
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) return arcd->never_test_actor;
	return TRUE;
}

#line 63 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
void ActionRules__set_marked_for_anyone(id_runtime_context_data *idrcd, int to) {
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) arcd->marked_for_anyone = to;
}

#line 68 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
int ActionRules__get_marked_for_anyone(id_runtime_context_data *idrcd) {
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) return arcd->marked_for_anyone;
	return FALSE;
}

#line 80 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
void ActionRules__set_ap(id_runtime_context_data *idrcd, action_pattern *ap) {
	if (idrcd) idrcd->ap = ap;
}

#line 84 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
action_pattern *ActionRules__get_ap(id_runtime_context_data *idrcd) {
	if (idrcd) return idrcd->ap;
	return NULL;
}

#line 89 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
int ActionRules__within_action_context(id_runtime_context_data *idrcd, action_name *an) {
	if (idrcd == NULL) return FALSE;
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if (arcd) return ActionPatterns__covers_action(idrcd->ap, an);
	return FALSE;
}

#line 96 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
action_name *ActionRules__required_action(id_runtime_context_data *idrcd) {
	if (idrcd == NULL) return FALSE;
	actions_rcd_data *arcd = RCD_FEATURE_DATA(actions, idrcd);
	if ((arcd) && (idrcd->ap)) return ActionPatterns__single_positive_action(idrcd->ap);
	return NULL;
}

#line 103 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
action_name *ActionRules__required_action_for_booking(booking *br) {
	imperative_defn *id = Rules__get_imperative_definition(br->rule_being_booked);
	if (id) return ActionRules__required_action(&(id->body_of_defn->runtime_context_data));
	return NULL;
}

#line 109 "inform7/if-module/Chapter 4/Rules Predicated on Actions.w"
void ActionRules__suppress_action_testing(id_runtime_context_data *idrcd) {
	if (idrcd->ap) ActionPatterns__suppress_action_testing(idrcd->ap);
}

#line 10 "inform7/if-module/Chapter 5/Parsing Plugin.w"
void ParsingPlugin__start(void) {
	ParsingPlugin__nodes_and_annotations();

#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(PRODUCTION_LINE_PLUG, ParsingPlugin__production_line);
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG, Understand__make_special_meanings);
	PluginCalls__plug(COMPARE_CONSTANT_PLUG, ParsingPlugin__compare_CONSTANT);
	PluginCalls__plug(NEW_VARIABLE_NOTIFY_PLUG, ParsingPlugin__new_variable_notify);
	PluginCalls__plug(NEW_SUBJECT_NOTIFY_PLUG, ParsingPlugin__new_subject_notify);
	PluginCalls__plug(NEW_PERMISSION_NOTIFY_PLUG, Visibility__new_permission_notify);
	PluginCalls__plug(COMPLETE_MODEL_PLUG, ParsingPlugin__complete_model);
#pragma clang diagnostic pop

	RTLiteralPatterns__enable_parsing();
	RTKindConstructors__enable_parsing();
}

#line 32 "inform7/if-module/Chapter 5/Parsing Plugin.w"
int ParsingPlugin__production_line(int stage, int debugging,
	stopwatch_timer *sequence_timer) {
	if (stage == TABLES_CSEQ) {
		BENCH(Understand__traverse);
	}
	if (stage == INTER2_CSEQ) {
		BENCH(CommandGrammars__prepare);
		BENCH(KindGPRs__number);
		BENCH(KindGPRs__truth_state);
		BENCH(KindGPRs__time);
		if (debugging) {
			BENCH(RTTestCommand__compile);
		}
	}
	if (stage == INTER4_CSEQ) {
		BENCH(CommandGrammars__prepare);
		BENCH(RTCommandGrammarLines__MistakeActionSub);
		BENCH(RTCommandGrammars__compile_all);
	}
	return FALSE;
}

#line 66 "inform7/if-module/Chapter 5/Parsing Plugin.w"
parsing_data *ParsingPlugin__new_data(inference_subject *subj) {
	parsing_data *pd = CREATE(parsing_data);
	pd->understand_as_this_subject = NULL;
	pd->compilation_data = Name__new_compilation_data(subj);
	return pd;
}

#line 73 "inform7/if-module/Chapter 5/Parsing Plugin.w"
int ParsingPlugin__new_subject_notify(inference_subject *subj) {
	ATTACH_FEATURE_DATA_TO_SUBJECT(parsing, subj, ParsingPlugin__new_data(subj));
	return FALSE;
}

#line 84 "inform7/if-module/Chapter 5/Parsing Plugin.w"
int ParsingPlugin__compare_CONSTANT(parse_node *spec1, parse_node *spec2, int *rv) {
	kind *K = Node__get_kind_of_value(spec1);
	if (Kinds__eq(K, K_understanding)) {
		if (ParsingPlugin__rvalue_to_command_grammar(spec1) == ParsingPlugin__rvalue_to_command_grammar(spec2)) {
			*rv = TRUE;
		}
		*rv = FALSE;
		return TRUE;
	}
	return FALSE;
}

#line 96 "inform7/if-module/Chapter 5/Parsing Plugin.w"
parse_node *ParsingPlugin__rvalue_from_command_grammar(command_grammar *val) {
		CONV_FROM(command_grammar, K_understanding) }
command_grammar *ParsingPlugin__rvalue_to_command_grammar(parse_node *spec) {
		CONV_TO(command_grammar) }

#line 101 "inform7/if-module/Chapter 5/Parsing Plugin.w"
int notable_parsing_variables_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 110 "inform7/if-module/Chapter 5/Parsing Plugin.w"
		case 0: *X = 0;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 111 "inform7/if-module/Chapter 5/Parsing Plugin.w"
		case 1: *X = 1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 112 "inform7/if-module/Chapter 5/Parsing Plugin.w"
		case 2: *X = 2;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 113 "inform7/if-module/Chapter 5/Parsing Plugin.w"
		case 3: *X = 3;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 114 "inform7/if-module/Chapter 5/Parsing Plugin.w"
		case 4: *X = 4;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 115 "inform7/if-module/Chapter 5/Parsing Plugin.w"
		case 5: *X = 5;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 128 "inform7/if-module/Chapter 5/Parsing Plugin.w"
int ParsingPlugin__new_variable_notify(nonlocal_variable *var) {
	if (Preform__parse_nt_against_word_range(notable_parsing_variables_NTM, var->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0:
				if (Kinds__eq(most_recent_result_p, NonlocalVariables__kind(var))) {
					RTVariables__understood_variable(var);
					NonlocalVariables__allow_to_be_zero(var);
				}
				break;
			case 1: Inter_noun_VAR = var; break;
			case 2: real_location_VAR = var; break;
			case 3: actor_location_VAR = var; break;
			case 4: Inter_second_noun_VAR = var; break;
			case 5: Inter_actor_VAR = var; break;
		}
	}
	return FALSE;
}

#line 152 "inform7/if-module/Chapter 5/Parsing Plugin.w"
property *P_name = NULL;

#line 154 "inform7/if-module/Chapter 5/Parsing Plugin.w"
property *ParsingPlugin__name_property(void) {
	if (P_name == NULL) {
		P_name = ValueProperties__new_nameless(TL_IS_9050, K_text);
		Hierarchy__make_available(RTProperties__iname(P_name));
	}
	return P_name;
}

#line 168 "inform7/if-module/Chapter 5/Parsing Plugin.w"
int ParsingPlugin__complete_model(int stage) {
	if (stage == WORLD_STAGE_V) {
		instance *I;
		property *P_parse_name = ValueProperties__new_nameless(TL_IS_9051, K_value);

		LOOP_OVER_INSTANCES(I, K_object) {
			inference_subject *subj = Instances__as_subject(I);
			
{
#line 192 "inform7/if-module/Chapter 5/Parsing Plugin.w"
	if (Naming__object_is_privately_named(I) == FALSE) {
		int from_kind = FALSE;
		kind *K = Instances__to_kind(I);
		wording W = Instances__get_name_in_play(I, FALSE);
		if (Wordings__empty(W))
			W = Kinds__Behaviour__get_name_in_play(K, FALSE,
				Projects__get_language_of_play(Task__project()));
		wording PW = Instances__get_name_in_play(I, TRUE);
		if (Wordings__empty(PW)) {
			from_kind = TRUE;
			PW = Kinds__Behaviour__get_name_in_play(K, TRUE,
				Projects__get_language_of_play(Task__project()));
		}
		ValueProperties__assert(ParsingPlugin__name_property(), Instances__as_subject(I),
			Name__name_property_array(I, W, PW, from_kind), CERTAIN_CE);
	}

}
#line 175 "inform7/if-module/Chapter 5/Parsing Plugin.w"
;
			
{
#line 213 "inform7/if-module/Chapter 5/Parsing Plugin.w"
	inter_name *S = ParseName__compile_if_needed(subj);
	if (S)
		ValueProperties__assert(P_parse_name, subj,
			Rvalues__from_iname(S), CERTAIN_CE);

}
#line 176 "inform7/if-module/Chapter 5/Parsing Plugin.w"
;
		}

		kind *K;
		LOOP_OVER_BASE_KINDS(K)
			if (Kinds__Behaviour__is_subkind_of_object(K)) {
				inference_subject *subj = KindSubjects__from_kind(K);
				
{
#line 213 "inform7/if-module/Chapter 5/Parsing Plugin.w"
	inter_name *S = ParseName__compile_if_needed(subj);
	if (S)
		ValueProperties__assert(P_parse_name, subj,
			Rvalues__from_iname(S), CERTAIN_CE);

}
#line 183 "inform7/if-module/Chapter 5/Parsing Plugin.w"
;
			}
	}
	return FALSE;
}

#line 226 "inform7/if-module/Chapter 5/Parsing Plugin.w"
MAKE_ANNOTATION_FUNCTIONS(constant_command_grammar, command_grammar)

#line 228 "inform7/if-module/Chapter 5/Parsing Plugin.w"
void ParsingPlugin__nodes_and_annotations(void) {
	Annotations__declare_type(constant_command_grammar_ANNOT,
		ParsingPlugin__write_constant_grammar_verb_ANNOT);

	Annotations__allow(CONSTANT_NT, constant_command_grammar_ANNOT);
}

#line 235 "inform7/if-module/Chapter 5/Parsing Plugin.w"
void ParsingPlugin__write_constant_grammar_verb_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_command_grammar(p))
		WRITE(" {command grammar: CG%d}",
			Node__get_constant_command_grammar(p)->allocation_id);
}

#line 14 "inform7/if-module/Chapter 5/Understand Sentences.w"
int Understand__make_special_meanings(void) {
	SpecialMeanings__declare(Understand__understand_as_SMF, TL_IS_9052, 1);
	return FALSE;
}

#line 26 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__traverse(void) {
	SyntaxTree__traverse(Task__syntax_tree(), Understand__visit);
}
void Understand__visit(parse_node *p) {
	if ((Node__get_type(p) == SENTENCE_NT) && (p->down))
		MajorNodes__try_special_meaning(TRAVERSE_FOR_GRAMMAR_SMFT, p->down);
}

#line 44 "inform7/if-module/Chapter 5/Understand Sentences.w"
int base_problem_count = 0;

#line 46 "inform7/if-module/Chapter 5/Understand Sentences.w"
int Understand__understand_as_SMF(int task, parse_node *V, wording *NPs) {
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	wording O2W = (NPs)?(NPs[2]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			Preform__parse_nt_against_word_range(np_unparsed_NTM, O2W, NULL, NULL);
			V->next = most_recent_result_p;
			Preform__parse_nt_against_word_range(np_unparsed_NTM, OW, NULL, NULL);
			V->next->next = most_recent_result_p;
			return TRUE;
		case TRAVERSE_FOR_GRAMMAR_SMFT:
			base_problem_count = problem_count;
			Understand__understand_sentence(
				Node__get_text(V->next), Node__get_text(V->next->next));
			break;
	}
	return FALSE;
}

#line 96 "inform7/if-module/Chapter 5/Understand Sentences.w"
understanding_item *Understand__text_item(wording W) {
	if (preform_lookahead_mode) return NULL;
	understanding_item *ui = CREATE(understanding_item);
	ui->quoted_text = W;
	ui->quoted_property = NULL;
	ui->next = NULL;
	return ui;
}

#line 105 "inform7/if-module/Chapter 5/Understand Sentences.w"
understanding_item *Understand__property_item(property *p) {
	if (preform_lookahead_mode) return NULL;
	understanding_item *ui = CREATE(understanding_item);
	ui->quoted_text = EMPTY_WORDING;
	ui->quoted_property = p;
	ui->next = NULL;
	return ui;
}

#line 114 "inform7/if-module/Chapter 5/Understand Sentences.w"
understanding_item *Understand__list_ui(understanding_item *ui1, understanding_item *ui2) {
	if (ui1 == NULL) return ui2;
	if (ui2 == NULL) return ui1;
	ui1->next = ui2;
	return ui1;
}

#line 121 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_sentence_sp_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 125 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = NOTHING_UNDERSTAND_FORM;*XP = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 126 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = PROPERTY_UNDERSTAND_FORM;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 127 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: *X = COMMAND_UNDERSTAND_FORM;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 128 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 3: 
{
#line 157 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_OldVerbUsage),
		"this is an outdated form of words",
		"and Inform now prefers 'Understand the command ...' rather than 'Understand "
		"the verb ...'. (Since this change was made in beta-testing, quite a few old "
		"source texts still use the old form: the authors of Inform apologise for "
		"any nuisance incurred.)");
	*X = NO_UNDERSTAND_FORM;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 129 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 4: *X = GRAMMAR_UNDERSTAND_FORM;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 131 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_reg_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 132 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 133 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *XP = Understand__list_ui(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 134 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 136 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_reg_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 137 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 138 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 140 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_reg_entry_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 141 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *XP = Understand__text_item(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 143 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_prop_list_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 144 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 145 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *XP = Understand__list_ui(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 146 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 148 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_prop_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 149 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 150 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 152 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_prop_entry_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 153 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *XP = Understand__property_item(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 154 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: 
{
#line 166 "inform7/if-module/Chapter 5/Understand Sentences.w"
	if (!preform_lookahead_mode)
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnknownUnderstandProperty),
		"I don't understand what property that refers to",
		"but it doesn't seem to be a property I know. An example of "
		"correct usage is 'understand the transparent property as "
		"describing a container.'");

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 205 "inform7/if-module/Chapter 5/Understand Sentences.w"
understanding_reference *Understand__list_ur(understanding_reference *ur1,
	understanding_reference *ur2) {
	if (ur1 == NULL) return ur2;
	if (ur2 == NULL) return ur1;
	ur1->next = ur2;
	return ur1;
}

#line 218 "inform7/if-module/Chapter 5/Understand Sentences.w"
understanding_reference ur_being_parsed;

#line 220 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__initialise_ur(understanding_reference *ur, wording W) {
	ur->reference_text = W;
	ur->cg_result = CG_IS_SUBJECT;
	ur->mistaken = FALSE;
	ur->mistake_text = EMPTY_WORDING;
	ur->pluralised_reference = FALSE;
	ur->reversed_reference = FALSE;
	ur->an_reference = NULL;
	ur->spec_reference = NULL;
	ur->property_reference = NULL;
	ur->token_text = EMPTY_WORDING;
	ur->when_text = EMPTY_WORDING;
	ur->next = NULL;
}

#line 235 "inform7/if-module/Chapter 5/Understand Sentences.w"
understanding_reference *Understand__preserve_ur(void) {
	understanding_reference *ur = CREATE(understanding_reference);
	*ur = ur_being_parsed;
	return ur;
}

#line 241 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_text_op_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 245 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 246 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = FALSE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 248 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_text_op_uncond_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 249 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = 0;*XP = NULL;return preform_lookahead_mode;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 250 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *XP = Understand__list_ur(RP[1], RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 251 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 253 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_text_op_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 254 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 255 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 268 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_text_entry_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 268 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: 
{
#line 319 "inform7/if-module/Chapter 5/Understand Sentences.w"
	if (R[1] == -1) { 
		*XP = NULL;;
	} else {
		*XP = Understand__preserve_ur();;
	}

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 270 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_as_this_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 271 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: 
{
#line 289 "inform7/if-module/Chapter 5/Understand Sentences.w"
	Understand__initialise_ur(&ur_being_parsed, W);
	return FALSE; 

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 272 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = 0;; 
{
#line 293 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.cg_result = CG_IS_COMMAND; ur_being_parsed.mistaken = TRUE;
	ur_being_parsed.mistake_text = EMPTY_WORDING;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 273 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: *X = 0;; 
{
#line 297 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.cg_result = CG_IS_COMMAND; ur_being_parsed.mistaken = TRUE;
	ur_being_parsed.mistake_text = Wordings__one_word(R[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 274 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 3: 
{
#line 326 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TextlessMistake),
		"when 'understand' results in a mistake it can only be followed by a textual "
		"message in brackets",
		"so for instance 'understand \"take\" as a mistake (\"In this sort of game, "
		"a noun is required there.\").'");
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 275 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 4: *X = R[1];*XP = RP[1];; 
{
#line 301 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.pluralised_reference = TRUE;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 276 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 5: *X = R[1];*XP = RP[1];; 
{
#line 301 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.pluralised_reference = TRUE;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 277 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 6: *X = 0;; 
{
#line 304 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.cg_result = CG_IS_TOKEN;
	ur_being_parsed.token_text = CGTokens__break(
		Lexer__word_text(Wordings__first_wn(ur_being_parsed.reference_text)), TRUE);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 278 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 7: *X = R[1];*XP = RP[1];; 
{
#line 309 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.reversed_reference = TRUE;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 279 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 8: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 281 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_ref_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 282 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = 0;; 
{
#line 312 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.cg_result = CG_IS_COMMAND;
	ur_being_parsed.an_reference = RP[1];

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 283 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: 
{
#line 344 "inform7/if-module/Chapter 5/Understand Sentences.w"
	LOG("Offending pseudo-meaning is: %W\n", W);
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandActionPattern),
		"this meaning looks like a form of action",
		"but needs to be written more simply, just as the action itself and without "
		"any details about what is acted on. For example, 'Understand ... as examining' "
		"is fine, but 'Understand ... as examining a door' is not. (What will be "
		"examined depends on what is in the actual command this 'Understand' "
		"instruction will try to work on - we cannot know yet whether it will be "
		"a door.)");
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 284 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: *X = 0;; 
{
#line 316 "inform7/if-module/Chapter 5/Understand Sentences.w"
	ur_being_parsed.spec_reference = RP[1];

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 285 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 3: 
{
#line 334 "inform7/if-module/Chapter 5/Understand Sentences.w"
	LOG("Offending pseudo-meaning is: %W\n", W);
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandVariable),
		"this meaning is a value that varies",
		"whereas I need something fixed. (The most common case of this is saying "
		"that something should be understood as 'the player', which is actually a "
		"variable, because the perspective of play can change. Writing 'yourself' "
		"instead will usually do.)");
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 286 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 4: 
{
#line 356 "inform7/if-module/Chapter 5/Understand Sentences.w"
	LOG("Offending pseudo-meaning is: %W\n", W);
	Understand__issue_PM_UnderstandVague();
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 361 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__issue_PM_UnderstandVague(void) {
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandVague),
		"'understand ... as ...' should be followed by a meaning",
		"which might be an action (e.g., 'understand \"take [something]\" as taking'), "
		"a thing ('understand \"stove\" as the oven') or more generally a value "
		"('understand \"huitante\" as 80'), or a named token for use in further "
		"grammar ('understand \"near [something]\" as \"[location phrase]\"'). "
		"Also, the meaning needs to be precise, so 'understand \"x\" as a number' "
		"is not allowed - it does not say which number.");
}

#line 372 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_command_op_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 381 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: 
{
#line 387 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandCommandWhen),
		"'understand the command ... as ...' is not allowed to have a '... when ...' "
		"clause",
		"for the moment at any rate.");
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 382 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = 0;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 383 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: *X = Wordings__first_wn(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 384 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 3: 
{
#line 394 "inform7/if-module/Chapter 5/Understand Sentences.w"
	
{
#line 398 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NotOldCommand),
		"'understand the command ... as ...' should end with a command "
		"already defined",
		"as in 'understand the command \"steal\" as \"take\"'. (This problem is "
		"sometimes seen when the wrong sort of Understand... sentence has been used: "
		"'Understand the command \"steal\" as \"take\".' tells me to treat the "
		"command STEAL as a synonym for TAKE when reading the player's commands, "
		"whereas 'Understand \"steal [something]\" as taking.' tells me that here is "
		"a specific grammar for what can be said using the STEAL command.)");

}
#line 394 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	*X = -1;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 413 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_prop_op_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 417 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = -R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 418 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 420 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_prop_op_uncond_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 421 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *X = REFERRING_TO_VISIBILITY_LEVEL;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 422 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *X = DESCRIBING_VISIBILITY_LEVEL;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 423 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: 
{
#line 431 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadUnderstandProperty),
		"'understand the ... property as ...' is only allowed if followed by 'describing "
		"...' or 'referring to ...'",
		"so for instance 'understand the transparent property as describing a container.'");
	*X = 0;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 425 "inform7/if-module/Chapter 5/Understand Sentences.w"
int understand_prop_ref_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 426 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 0: *XP = KindSubjects__from_kind(RP[1]);;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 427 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 1: *XP = Instances__as_subject(RP[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 428 "inform7/if-module/Chapter 5/Understand Sentences.w"
		case 2: 
{
#line 438 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadUnderstandPropertyAs),
		"I don't understand what single thing or kind of thing that refers to",
		"but it does need to be an object (or kind of object).");
	*XP = NULL;;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 450 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__understand_sentence(wording W, wording ASW) {
	LOGIF(GRAMMAR, "Parsing understand <%W> as <%W>\n", W, ASW);
	if (problem_count > base_problem_count) return;
	Preform__parse_nt_against_word_range(understand_sentence_sp_NTM, W, NULL, NULL);
	if (problem_count > base_problem_count) return;
	understanding_item *ui_list = most_recent_result_p;
	int form = most_recent_result;
	switch (form) {
		case COMMAND_UNDERSTAND_FORM: 
{
#line 471 "inform7/if-module/Chapter 5/Understand Sentences.w"
	Preform__parse_nt_against_word_range(understand_command_op_NTM, ASW, NULL, NULL);
	if (problem_count > base_problem_count) return;
	wording W = (most_recent_result != 0) ? (Wordings__one_word(most_recent_result)) : EMPTY_WORDING;
	for (understanding_item *ui = ui_list; ui; ui = ui->next) {
		if (problem_count > base_problem_count) break;
		Understand__command_block(ui->quoted_text, W);
	}

}
#line 458 "inform7/if-module/Chapter 5/Understand Sentences.w"
; break;
		case PROPERTY_UNDERSTAND_FORM: 
{
#line 480 "inform7/if-module/Chapter 5/Understand Sentences.w"
	Preform__parse_nt_against_word_range(understand_prop_op_NTM, ASW, NULL, NULL);
	if (problem_count > base_problem_count) return;
	wording UW = EMPTY_WORDING;
	inference_subject *subj = most_recent_result_p;
	if (most_recent_result < 0) UW = GET_RW(understand_prop_op_NTM, 1);
	int level = most_recent_result; if (level < 0) level = -level;
	for (understanding_item *ui = ui_list; ui; ui = ui->next) {
		if (problem_count > base_problem_count) break;
		Understand__property_block(ui->quoted_property, level, subj, UW);
	}

}
#line 459 "inform7/if-module/Chapter 5/Understand Sentences.w"
; break;
		case GRAMMAR_UNDERSTAND_FORM: 
		case NOTHING_UNDERSTAND_FORM: 
{
#line 492 "inform7/if-module/Chapter 5/Understand Sentences.w"
	Preform__parse_nt_against_word_range(understand_text_op_NTM, ASW, NULL, NULL);
	if (problem_count > base_problem_count) return;
	understanding_reference *ur_list = most_recent_result_p;
	wording UW = EMPTY_WORDING;
	if (most_recent_result == TRUE) UW = GET_RW(understand_text_op_NTM, 1);
	if (form == NOTHING_UNDERSTAND_FORM) {
		for (understanding_reference *ur = ur_list; ur; ur = ur->next) {
			if (problem_count > base_problem_count) break;
			Understand__nothing_block(ur, UW);
		}
	} else {
		for (understanding_item *ui = ui_list; ui; ui = ui->next) {
			for (understanding_reference *ur = ur_list; ur; ur = ur->next) {
				if (problem_count > base_problem_count) break;
				ur->when_text = UW;
				Understand__text_block(ui->quoted_text, ur);
			}
		}
	}

}
#line 461 "inform7/if-module/Chapter 5/Understand Sentences.w"
; break;
	}
}

#line 519 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__command_block(wording W, wording ASW) {
	W = Wordings__last_word(W);
	Word__dequote(Wordings__first_wn(W));
	inchar32_t *p = Lexer__word_text(Wordings__first_wn(W));
	for (int i=0; p[i]; i++)
		if (p[i] == ' ') {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SpacyCommand),
				"'understand the command ... as ...' is only allowed when the old "
				"command is a single word",
				"so for instance 'understand the command \"capture\" as \"get\"' is "
				"okay, but 'understand the command \"capture the flag\" as \"get\"' "
				"is not.");
			break;
		}

	if (Wordings__empty(ASW)) {
		
{
#line 549 "inform7/if-module/Chapter 5/Understand Sentences.w"
	command_grammar *cg = CommandGrammars__for_command_verb(W);
	if (cg) CommandGrammars__remove_command(cg, W);

}
#line 535 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	} else {
		
{
#line 557 "inform7/if-module/Chapter 5/Understand Sentences.w"
	command_grammar *cg = CommandGrammars__for_command_verb(W);
	if (cg)	{
		if (CommandGrammars__is_empty(cg)) {
			DESTROY(cg, command_grammar);
		} else {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NotNewCommand),
				"'understand the command ... as ...' is only allowed when the new "
				"command has no meaning already",
				"so for instance 'understand \"drop\" as \"throw\"' is not allowed "
				"because \"drop\" already has a meaning.");
			return;
		}
	}

}
#line 537 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
		
{
#line 572 "inform7/if-module/Chapter 5/Understand Sentences.w"
	
{
#line 557 "inform7/if-module/Chapter 5/Understand Sentences.w"
	command_grammar *cg = CommandGrammars__for_command_verb(W);
	if (cg)	{
		if (CommandGrammars__is_empty(cg)) {
			DESTROY(cg, command_grammar);
		} else {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NotNewCommand),
				"'understand the command ... as ...' is only allowed when the new "
				"command has no meaning already",
				"so for instance 'understand \"drop\" as \"throw\"' is not allowed "
				"because \"drop\" already has a meaning.");
			return;
		}
	}

}
#line 572 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	Word__dequote(Wordings__first_wn(ASW));
	command_grammar *as_gv = CommandGrammars__for_command_verb(ASW);
	if (as_gv == NULL) {
		
{
#line 398 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NotOldCommand),
		"'understand the command ... as ...' should end with a command "
		"already defined",
		"as in 'understand the command \"steal\" as \"take\"'. (This problem is "
		"sometimes seen when the wrong sort of Understand... sentence has been used: "
		"'Understand the command \"steal\" as \"take\".' tells me to treat the "
		"command STEAL as a synonym for TAKE when reading the player's commands, "
		"whereas 'Understand \"steal [something]\" as taking.' tells me that here is "
		"a specific grammar for what can be said using the STEAL command.)");

}
#line 576 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	} else {
		CommandGrammars__add_alias(as_gv, W);
	}

}
#line 538 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	}
}

#line 585 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__property_block(property *pr, int level, inference_subject *subj, wording WHENW) {
	kind *K = KindSubjects__to_kind(subj);
	if (K == NULL) {
		instance *I = InstanceSubjects__to_instance(subj);
		K = Instances__to_kind(I);
	}
	if ((K) && (Kinds__Behaviour__is_subkind_of_object(K) == FALSE)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_UnderstandPropertyAsNonObjectKind),
			"a property can be understood as referring to a single object (or a kind of "
			"object) but not to something of any other kind",
			"and this refers to something which is not an object.");
		return;
	}
	kind *PK = ValueProperties__kind(pr);
	if ((Properties__is_either_or(pr) == FALSE) &&
		(RTKindConstructors__recognition_only_GPR_provided_by_kit(PK) == FALSE) &&
		((Kinds__Behaviour__is_object(PK)) ||
			(Kinds__Behaviour__is_understandable(PK) == FALSE))) {
		if (Kinds__Behaviour__is_object(PK))
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_ThingReferringProperty),
				"the value of that property is itself a kind of object",
				"so that it cannot be understand as describing or referring to "
				"something. I can understand either/or properties, properties "
				"with a limited list of named possible values, numbers, times "
				"of day, or units.");
		else
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_BadReferringProperty),
				"that property is of a kind which I can't recognise in "
				"typed commands",
				"so that it cannot be understand as describing or referring to "
				"something. I can understand either/or properties, properties "
				"with a limited list of named possible values, numbers, times "
				"of day, or units; but certain built-into-Inform kinds of value "
				"(like snippet or rulebook, for instance) I can't use.");
	}
	if (Visibility__set(pr, subj, level, WHENW) == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_UnknownUnpermittedProperty),
			"that property is not allowed for the thing or kind in question",
			"just as (ordinarily) 'understand the open property as describing a "
			"device' would not be allowed because it makes no sense to call a "
			"device 'open'.");
	}
}

#line 638 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__nothing_block(understanding_reference *ur, wording WHENW) {
	if ((ur == NULL) || (ur->an_reference == NULL)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_UnderstandNothingNonAction),
			"'Understand nothing as ...' must be followed by an action",
			"such as 'Understand nothing as taking.'");
	} else if (Wordings__nonempty(WHENW)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_UnderstandNothingWhen),
			"'Understand nothing as ...' must be unconditional",
			"so your 'when' or 'while' condition will have to go.");
	} else {
		action_name *an = ur->an_reference;
		LOGIF(GRAMMAR_CONSTRUCTION, "Understand nothing as: $l\n", an);
		Actions__remove_all_command_grammar(an);
	}
}

#line 672 "inform7/if-module/Chapter 5/Understand Sentences.w"
command_grammar *Understand__consultation(wording W) {
	base_problem_count = problem_count;
	CommandGrammars__prepare_consultation_cg();
	LOOP_THROUGH_WORDING(k, W) {
		wording TW = Wordings__one_word(k);
		if (Preform__parse_nt_against_word_range(quoted_text_NTM, TW, NULL, NULL)) {
			understanding_reference ur;
			Understand__initialise_ur(&ur, TW);
			ur.cg_result = CG_IS_CONSULT;
			Understand__text_block(TW, &ur);
		}
	}
	return CommandGrammars__get_consultation_cg();
}

#line 693 "inform7/if-module/Chapter 5/Understand Sentences.w"
void Understand__text_block(wording W, understanding_reference *ur) {
	if (problem_count > base_problem_count) return;
	
{
#line 715 "inform7/if-module/Chapter 5/Understand Sentences.w"
	if (Preform__parse_nt_against_word_range(quoted_text_NTM, W, NULL, NULL) == FALSE) {
		if (ur->cg_result == CG_IS_CONSULT)
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(BelievedImpossible),
				"the topic here should be in the form of a textual description",
				"as in 'asking about \"[something]\"'.");
		else
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NontextualUnderstand),
				"'understand' should be followed by a textual description",
				"as in 'understand \"take [something]\" as taking the noun'.");
		return;
	}
	if (Word__well_formed_text_routine(Lexer__word_text(Wordings__first_wn(W))) == FALSE) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandMismatch),
			"'understand' should be followed by text in which brackets '[' and ']' match",
			"so for instance 'understand \"take [something]\" as taking the noun' "
			"is fine, but 'understand \"take]\" as taking' is not.");
		return;
	}

}
#line 695 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	
{
#line 735 "inform7/if-module/Chapter 5/Understand Sentences.w"
	if (Wordings__nonempty(ur->token_text)) {
		int cc=0;
		LOOP_THROUGH_WORDING(i, ur->token_text)
			if (compare_word(i, COMMA_V)) cc++;
		Word__dequote(Wordings__first_wn(ur->token_text));
		if (*(Lexer__word_text(Wordings__first_wn(ur->token_text))) != 0) 
{
#line 747 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandAsCompoundText),
		"if 'understand ... as ...' gives the meaning as text then it must describe "
		"a single new token",
		"so that 'Understand \"group four/five/six\" as \"[department]\"' is legal "
		"(defining a new token \"[department]\", or adding to its definition if it "
		"already existed) but 'Understand \"take [thing]\" as \"drop [thing]\"' is "
		"not allowed, and would not make sense, because \"drop [thing]\" is a "
		"combination of two existing tokens - not a single new one.");
	return;

}
#line 740 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
		Word__dequote(Wordings__last_wn(ur->token_text));
		if (*(Lexer__word_text(Wordings__last_wn(ur->token_text))) != 0) 
{
#line 747 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandAsCompoundText),
		"if 'understand ... as ...' gives the meaning as text then it must describe "
		"a single new token",
		"so that 'Understand \"group four/five/six\" as \"[department]\"' is legal "
		"(defining a new token \"[department]\", or adding to its definition if it "
		"already existed) but 'Understand \"take [thing]\" as \"drop [thing]\"' is "
		"not allowed, and would not make sense, because \"drop [thing]\" is a "
		"combination of two existing tokens - not a single new one.");
	return;

}
#line 742 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
		if (cc != 2) 
{
#line 747 "inform7/if-module/Chapter 5/Understand Sentences.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_UnderstandAsCompoundText),
		"if 'understand ... as ...' gives the meaning as text then it must describe "
		"a single new token",
		"so that 'Understand \"group four/five/six\" as \"[department]\"' is legal "
		"(defining a new token \"[department]\", or adding to its definition if it "
		"already existed) but 'Understand \"take [thing]\" as \"drop [thing]\"' is "
		"not allowed, and would not make sense, because \"drop [thing]\" is a "
		"combination of two existing tokens - not a single new one.");
	return;

}
#line 743 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	}

}
#line 696 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	
{
#line 758 "inform7/if-module/Chapter 5/Understand Sentences.w"
	if ((Wordings__nonempty(ur->when_text)) && (ur->cg_result == CG_IS_CONSULT)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(BelievedImpossible), 
			"'when' cannot be used with this kind of 'Understand'",
			"for the time being at least.");
		return;
	}

}
#line 697 "inform7/if-module/Chapter 5/Understand Sentences.w"
;

	
{
#line 767 "inform7/if-module/Chapter 5/Understand Sentences.w"
	parse_node *spec = ur->spec_reference;
	if (Specifications__object_exactly_described_if_any(spec)) {
		if (Descriptions__is_qualified(spec)) {
			LOG("Offending description: $T", spec);
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_UnderstandAsQualified),
				"I cannot understand text as meaning an object qualified by relative "
				"clauses or properties",
				"only a specific thing, a specific value or a kind. (But the same effect "
				"can usually be achieved with a 'when' clause. For instance, although "
				"'Understand \"bad luck\" as the broken mirror' is not allowed, "
				"'Understand \"bad luck\" as the mirror when the mirror is broken' "
				"produces the desired effect.)");
			return;
		}
	}

}
#line 699 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	
{
#line 785 "inform7/if-module/Chapter 5/Understand Sentences.w"
	parse_node *spec = ur->spec_reference;
	if ((Specifications__is_kind_like(spec)) &&
		(Kinds__Behaviour__is_object(Specifications__to_kind(spec)) == FALSE)) 
{
#line 792 "inform7/if-module/Chapter 5/Understand Sentences.w"
	Understand__issue_PM_UnderstandVague();
	return;

}
#line 787 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	if (Specifications__is_phrasal(spec)) 
{
#line 792 "inform7/if-module/Chapter 5/Understand Sentences.w"
	Understand__issue_PM_UnderstandVague();
	return;

}
#line 788 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	if (Rvalues__is_nothing_object_constant(spec)) 
{
#line 792 "inform7/if-module/Chapter 5/Understand Sentences.w"
	Understand__issue_PM_UnderstandVague();
	return;

}
#line 789 "inform7/if-module/Chapter 5/Understand Sentences.w"
;

}
#line 700 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	
{
#line 796 "inform7/if-module/Chapter 5/Understand Sentences.w"
	parse_node *spec = ur->spec_reference;
	if (Rvalues__is_rvalue(spec)) {
		kind *K = Node__get_kind_of_value(spec);
		if (Kinds__Behaviour__is_subkind_of_object(K) == FALSE) {
			ur->cg_result = CG_IS_VALUE;
			if (Kinds__get_construct(K) == CON_activity) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(PM_UnderstandAsActivity),
					"this 'understand ... as ...' gives text meaning an activity",
					"rather than an action. Since activities happen when Inform decides "
					"they need to happen, not in response to typed commands, this doesn't "
					"make sense.");
				return;
			}
			if (Kinds__Behaviour__is_understandable(K) == FALSE) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(PM_UnderstandAsBadValue),
					"'understand ... as ...' gives text meaning a value whose kind "
					"is not allowed",
					"and should be a value such as 100.");
				return;
			}
		}
	}

}
#line 701 "inform7/if-module/Chapter 5/Understand Sentences.w"
;

	
{
#line 822 "inform7/if-module/Chapter 5/Understand Sentences.w"
	parse_node *spec = ur->spec_reference;
	if (Specifications__is_description(spec)) {
		if ((Descriptions__to_instance(spec) == NULL) &&
			(Kinds__Behaviour__is_subkind_of_object(Specifications__to_kind(spec)) == FALSE)
			&& (Descriptions__number_of_adjectives_applied_to(spec) == 1)
			&& (AdjectivalPredicates__parity(
				Propositions__first_unary_predicate(
					Specifications__to_proposition(spec), NULL)))) {
			adjective *aph =
				AdjectivalPredicates__to_adjective(
					Propositions__first_unary_predicate(
						Specifications__to_proposition(spec), NULL));
			instance *q = AdjectiveAmbiguity__has_enumerative_meaning(aph);
			if (q) {
				ur->cg_result = CG_IS_VALUE;
				ur->spec_reference = Rvalues__from_instance(q);
			} else {
				property *prn = AdjectiveAmbiguity__has_either_or_property_meaning(aph, NULL);
				if (prn) {
					ur->cg_result = CG_IS_PROPERTY_NAME;
					ur->property_reference = prn;
					ur->spec_reference = NULL;
				}
			}
		}
	}

}
#line 703 "inform7/if-module/Chapter 5/Understand Sentences.w"
;

	
{
#line 850 "inform7/if-module/Chapter 5/Understand Sentences.w"
	if ((ur->pluralised_reference) && (ur->cg_result != CG_IS_SUBJECT)) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_UnderstandPluralValue),
			"'understand' as a plural can only apply to things, rooms or kinds "
			"of things or rooms",
			"so 'Understand \"paperwork\" as the plural of a document.' is fine "
			"(assuming a document is a kind of thing), but 'Understand \"dozens\" "
			"as the plural of 12' is not.");
		return;
	}

}
#line 705 "inform7/if-module/Chapter 5/Understand Sentences.w"
;

	cg_token *tokens = NULL; cg_line *cgl = NULL; command_grammar *cg = NULL;
	
{
#line 862 "inform7/if-module/Chapter 5/Understand Sentences.w"
	int np = problem_count;
	tokens = CGTokens__tokenise(W);
	if (problem_count > np) return;

}
#line 708 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	
{
#line 867 "inform7/if-module/Chapter 5/Understand Sentences.w"
	cgl = CGLines__new(W, ur->an_reference, tokens,
		ur->reversed_reference, ur->pluralised_reference);
	if (ur->mistaken) CGLines__set_mistake(cgl, ur->mistake_text);
	if (Wordings__nonempty(ur->when_text))
		CGLines__set_understand_when(cgl, ur->when_text);
	if (Descriptions__is_qualified(ur->spec_reference))
		CGLines__set_understand_prop(cgl,
			Propositions__copy(Descriptions__to_proposition(ur->spec_reference)));
	LOGIF(GRAMMAR_CONSTRUCTION, "Line: $g\n", cgl);

}
#line 709 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	
{
#line 878 "inform7/if-module/Chapter 5/Understand Sentences.w"
	switch(ur->cg_result) {
		case CG_IS_TOKEN:
			LOGIF(GRAMMAR_CONSTRUCTION, "Add to command grammar of token %W: ", ur->token_text);
			cg = CommandGrammars__new_named_token(
				Wordings__trim_both_ends(Wordings__trim_both_ends(ur->token_text)));
			break;
		case CG_IS_COMMAND: {
			wording command_W = EMPTY_WORDING; 
			if (CGTokens__is_literal(tokens))
				command_W = Wordings__first_word(CGTokens__text(tokens));
			LOGIF(GRAMMAR_CONSTRUCTION, "Add to command grammar of command '%W': ", command_W);
			cg = CommandGrammars__for_command_verb_creating(command_W);
			break;
		}
		case CG_IS_SUBJECT: {
			inference_subject *cg_owner = NULL;
			parse_node *spec = ur->spec_reference;
			instance *target = Specifications__object_exactly_described_if_any(spec);
			if (target) {
				cg_owner = Instances__as_subject(target);
			} else if (Specifications__is_description(spec)) {
				kind *K = Specifications__to_kind(spec);
				if (K) cg_owner = KindSubjects__from_kind(K);
			}
			if (cg_owner == NULL) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(BelievedImpossible),
					"that's not something I can 'Understand ... as ...'",
					"and should normally be an action or a thing.");
			} else {
				LOGIF(GRAMMAR_CONSTRUCTION, "Add to command grammar of subject $j: ", cg_owner);
				cg = CommandGrammars__for_subject(cg_owner);
			}
			break;
		}
		case CG_IS_VALUE:
			LOGIF(GRAMMAR_CONSTRUCTION, "Add to command grammar of value $P: ",
				ur->spec_reference);
			CGLines__set_single_term(cgl, ur->spec_reference);
			cg = CommandGrammars__for_kind(Node__get_kind_of_value(ur->spec_reference));
			break;
		case CG_IS_PROPERTY_NAME:
			LOGIF(GRAMMAR_CONSTRUCTION, "Add to command grammar of property $Y: ",
				ur->property_reference);
			cg = CommandGrammars__for_prn(ur->property_reference);
			break;
		case CG_IS_CONSULT:
			LOGIF(GRAMMAR_CONSTRUCTION, "Add to a consultation grammar: ");
			cg = CommandGrammars__get_consultation_cg();
			break;
	}
	LOGIF(GRAMMAR_CONSTRUCTION, "$G\n", cg);

}
#line 710 "inform7/if-module/Chapter 5/Understand Sentences.w"
;
	if (cg) CommandGrammars__add_line(cg, cgl);
}

#line 68 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__cg_new(int cg_is) {
	command_grammar *cg;
	cg = CREATE(command_grammar);
	cg->command = EMPTY_WORDING;
	cg->first_line = NULL;
	cg->cg_type = DeterminationTypes__new();
	cg->cg_is = cg_is;
	cg->token_name = EMPTY_WORDING;
	cg->no_aliased_commands = 0;
	cg->sorted_first_line = NULL;
	cg->subj_understood = NULL;
	cg->kind_understood = NULL;
	cg->prn_understood = NULL;
	cg->where_cg_created = current_sentence;
	cg->slashed = FALSE;
	cg->determined = FALSE;
	cg->compilation_data = RTCommandGrammars__new_compilation_data(cg);
	return cg;
}

#line 88 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__log(command_grammar *cg) {
	LOG("<CG%d:", cg->allocation_id);
	switch(cg->cg_is) {
		case CG_IS_COMMAND:
			if (Wordings__empty(cg->command)) LOG("command=no-verb verb");
			else LOG("command=%W", cg->command);
			break;
		case CG_IS_TOKEN: LOG("token=%W", cg->token_name); break;
		case CG_IS_SUBJECT: LOG("subject=$j", cg->subj_understood); break;
		case CG_IS_VALUE: LOG("value=%u", cg->kind_understood); break;
		case CG_IS_CONSULT: LOG("consult"); break;
		case CG_IS_PROPERTY_NAME: LOG("property=$Y", cg->prn_understood); break;
		default: LOG("<unknown>"); break;
	}
	LOG(">");
}

#line 127 "inform7/if-module/Chapter 5/Command Grammars.w"
wording CommandGrammars__get_verb_text(command_grammar *cg) {
	return cg->command;
}

#line 131 "inform7/if-module/Chapter 5/Command Grammars.w"
int CommandGrammars__cg_is_genuinely_verbal(command_grammar *cg) {
	if ((cg->cg_is == CG_IS_COMMAND) && (Wordings__nonempty(cg->command)))
		return TRUE;
	return FALSE;
}

#line 142 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__for_command_verb(wording W) {
	command_grammar *cg;
	LOOP_OVER(cg, command_grammar)
		if (cg->cg_is == CG_IS_COMMAND) {
			if (Wordings__empty(W)) {
				if (Wordings__empty(cg->command)) return cg;
			} else {
				if (Wordings__match(cg->command, W)) return cg;
				for (int i=0; i<cg->no_aliased_commands; i++)
					if (Wordings__match(cg->aliased_command[i], W))
						return cg;
			}
		}
	return NULL;
}

#line 162 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__for_command_verb_creating(wording W) {
	command_grammar *cg = CommandGrammars__for_command_verb(W);
	if (cg) return cg;
	cg = CommandGrammars__cg_new(CG_IS_COMMAND);
	cg->command = W;
	if (Wordings__empty(W)) {
		LOGIF(GRAMMAR, "CG%d is the no verb verb\n", cg->allocation_id);
		global_compilation_settings.no_verb_verb_exists = TRUE;
	} else {
		LOGIF(GRAMMAR, "CG%d is the command verb %W\n", cg->allocation_id, W);
	}
	return cg;
}

#line 180 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__add_alias(command_grammar *cg, wording W) {
	if (cg == NULL) internal_error("add alias to null CG");
	if (cg->cg_is != CG_IS_COMMAND) internal_error("add alias to non-command CG");
	if (cg->no_aliased_commands == MAX_ALIASED_COMMANDS) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TooManyAliases),
			"this 'understand the command ... as ...' makes too many aliases "
			"for the same command",
			"exceeding the limit of 32.");
	} else {
		cg->aliased_command[cg->no_aliased_commands++] = W;
		LOGIF(GRAMMAR, "Adding alias '%W' to CG%d '%W'\n", W,
			cg->allocation_id, cg->command);
	}
}

#line 201 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__remove_command(command_grammar *cg, wording W) {
	if (cg == NULL)
		internal_error("tried to detach alias command from null CG");
	if (cg->cg_is != CG_IS_COMMAND)
		internal_error("tried to detach alias command from non-command CG");
	LOGIF(GRAMMAR, "Detaching verb '%W' from grammar\n", W);
	if (cg == NULL)	return;
	if (Wordings__match(cg->command, W)) {
		LOGIF(GRAMMAR, "Detached verb is the head-verb\n");
		if (cg->no_aliased_commands == 0) {
			cg->first_line = NULL;
			LOGIF(GRAMMAR, "Which had no aliases: clearing grammar to NULL\n");
		} else {
			cg->command = cg->aliased_command[--(cg->no_aliased_commands)];
			LOGIF(GRAMMAR, "Which had aliases: making new head-verb '%W'\n",
				cg->command);
		}
	} else {
		LOGIF(GRAMMAR, "Detached verb is one of the aliases\n");
		for (int i=0; i<cg->no_aliased_commands; i++) {
			if (Wordings__match(cg->aliased_command[i], W)) {
				for (int j=i; j<cg->no_aliased_commands-1; j++)
					cg->aliased_command[j] = cg->aliased_command[j+1];
				cg->no_aliased_commands--;
				break;
			}
		}
	}
}

#line 236 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__remove_action(command_grammar *cg, action_name *an) {
	if (cg->cg_is == CG_IS_COMMAND)
		CGLines__list_remove(cg, an);
}

#line 249 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__new_named_token(wording W) {
	command_grammar *cg = CommandGrammars__named_token_by_name(W);
	if (cg == NULL) {
		cg = CommandGrammars__cg_new(CG_IS_TOKEN);
		cg->token_name = W;
	}
	return cg;
}

#line 258 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__named_token_by_name(wording W) {
	command_grammar *cg;
	LOOP_OVER(cg, command_grammar)
		if ((cg->cg_is == CG_IS_TOKEN) && (Wordings__match(W, cg->token_name)))
			return cg;
	return NULL;
}

#line 269 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__new_translated_token(wording W, parse_node *id) {
	command_grammar *cg = CommandGrammars__named_token_by_name(W);
	if (cg) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_GrammarTranslatedAlready),
			"this grammar token has already been translated",
			"so there must be some duplication somewhere.");
		return;
	}
	cg = CommandGrammars__new_named_token(W);
	RTCommandGrammars__set_CG_IS_TOKEN_identifier(cg, Node__get_text(id));
}

#line 302 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__for_subject(inference_subject *subj) {
	if (PARSING_DATA_FOR_SUBJ(subj)->understand_as_this_subject != NULL)
		return PARSING_DATA_FOR_SUBJ(subj)->understand_as_this_subject;
	command_grammar *cg = CommandGrammars__cg_new(CG_IS_SUBJECT);
	PARSING_DATA_FOR_SUBJ(subj)->understand_as_this_subject = cg;
	cg->subj_understood = subj;
	return cg;
}

#line 327 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__for_kind(kind *K) {
	if (K == NULL) internal_error("cannot get CG for null kind");
	if (CommandGrammars__get_parsing_grammar(K) != NULL)
		return CommandGrammars__get_parsing_grammar(K);
	command_grammar *cg = CommandGrammars__cg_new(CG_IS_VALUE);
	if (Kinds__Behaviour__is_object(K)) internal_error("cannot set CG for K_object");
	if (Kinds__Behaviour__is_subkind_of_object(K))
		internal_error("object kinds should not have a CG_IS_VALUE grammar");
	K->construct->understand_as_values = cg;
	cg->kind_understood = K;
	return cg;
}

#line 340 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__get_parsing_grammar(kind *K) {
	if (K == NULL) return NULL;
	if (Kinds__Behaviour__is_object(K)) internal_error("cannot get CG for K_object");
	return K->construct->understand_as_values;
}

#line 365 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *consultation_gv = NULL;

#line 367 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__prepare_consultation_cg(void) {
	consultation_gv = NULL;
}

#line 371 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__get_consultation_cg(void) {
	if (consultation_gv == NULL) consultation_gv = CommandGrammars__cg_new(CG_IS_CONSULT);
	return consultation_gv;
}

#line 383 "inform7/if-module/Chapter 5/Command Grammars.w"
command_grammar *CommandGrammars__for_prn(property *prn) {
	if (EitherOrProperties__get_parsing_grammar(prn) != NULL)
		return EitherOrProperties__get_parsing_grammar(prn);
	command_grammar *cg = CommandGrammars__cg_new(CG_IS_PROPERTY_NAME);
	EitherOrProperties__set_parsing_grammar(prn, cg);
	cg->prn_understood = prn;
	return cg;
}

#line 398 "inform7/if-module/Chapter 5/Command Grammars.w"
int CommandGrammars__is_empty(command_grammar *cg) {
	if ((cg == NULL) || (cg->first_line == NULL)) return TRUE;
	return FALSE;
}

#line 403 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__add_line(command_grammar *cg, cg_line *cgl) {
	LOGIF(GRAMMAR, "$G + line: $g\n", cg, cgl);
	if ((cg->cg_is == CG_IS_COMMAND) &&
		(CGLines__list_length(cg) >= MAX_LINES_PER_GRAMMAR)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TooManyGrammarLines),
			"this command verb now has too many Understand possibilities",
			"that is, there are too many 'Understand \"whatever ...\" as ...' "
			"which share the same initial word 'whatever'. The best way to "
			"get around this is to try to consolidate some of those lines "
			"together, perhaps by using slashes to combine alternative "
			"wordings, or by defining new grammar tokens [in square brackets].");
	} else {
		CGLines__list_add(cg, cgl);
	}
}

#line 423 "inform7/if-module/Chapter 5/Command Grammars.w"
kind *CommandGrammars__get_kind_matched(command_grammar *cg) {
	return DeterminationTypes__get_single_kind(&(cg->cg_type));
}

#line 436 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__prepare(void) {
	command_grammar *cg;
	Log__new_stage(TL_IS_9053);
	LOOP_OVER(cg, command_grammar)
		if ((cg->slashed == FALSE) && (cg->first_line)) {
			LOGIF(GRAMMAR_CONSTRUCTION, "Slashing $G\n", cg);
			CGLines__slash(cg);
			cg->slashed = TRUE;
		}
	Log__new_stage(TL_IS_9054);
	LOOP_OVER(cg, command_grammar)
		CommandGrammars__determine(cg, 0);
}

#line 462 "inform7/if-module/Chapter 5/Command Grammars.w"
parse_node *CommandGrammars__determine(command_grammar *cg, int depth) {
	current_sentence = cg->where_cg_created;
	
{
#line 480 "inform7/if-module/Chapter 5/Command Grammars.w"
	if (cg->determined) return DeterminationTypes__get_single_term(&(cg->cg_type));

}
#line 464 "inform7/if-module/Chapter 5/Command Grammars.w"
;
	
{
#line 483 "inform7/if-module/Chapter 5/Command Grammars.w"
	if (depth > NUMBER_CREATED(command_grammar)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_GrammarIllFounded),
			"grammar tokens are not allowed to be defined in terms of themselves",
			"either directly or indirectly.");
		return NULL;
	}

}
#line 465 "inform7/if-module/Chapter 5/Command Grammars.w"
;

	LOGIF(GRAMMAR_CONSTRUCTION, "Determining $G\n", cg);
	LOG_INDENT;
	LOOP_THROUGH_UNSORTED_CG_LINES(cgl, cg)
		CGLines__cgl_determine(cgl, cg, depth);
	LOG_OUTDENT;
	parse_node *spec_union = NULL;
	
{
#line 494 "inform7/if-module/Chapter 5/Command Grammars.w"
	LOGIF(GRAMMAR_CONSTRUCTION, "Taking union on $G\n", cg);
	LOG_INDENT;
	int first_flag = TRUE;
	LOOP_THROUGH_UNSORTED_CG_LINES(cgl, cg) {
		parse_node *spec_of_line = DeterminationTypes__get_single_term(&(cgl->cgl_type));
		if (first_flag) { 
			spec_union = spec_of_line; 
			first_flag = FALSE;
		} else {
			if ((spec_union == NULL) && (spec_of_line == NULL))
				continue; 

			if ((spec_union) && (spec_of_line)) {
				if (Dash__compatible_with_description(spec_union, spec_of_line) == ALWAYS_MATCH) {
					spec_union = spec_of_line; 
					continue;
				}
				if (Dash__compatible_with_description(spec_of_line, spec_union) == ALWAYS_MATCH) {
					continue; 
				}
			}
			
{
#line 533 "inform7/if-module/Chapter 5/Command Grammars.w"
	if ((cg->cg_is == CG_IS_CONSULT) ||
		(cg->cg_is == CG_IS_SUBJECT) ||
		(cg->cg_is == CG_IS_COMMAND) ||
		(cg->cg_is == CG_IS_VALUE)) continue;
	current_sentence = cgl->where_grammar_specified;
	LOG("Offending CGL is $g in $G\n", cgl, cg);
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_MixedOutcome),
		"grammar tokens must have the same outcome whatever the way they are reached",
		"so writing a line like 'Understand \"within\" or \"next to [something]\" "
		"as \"[my token]\" must be wrong: one way it produces a thing, the other "
		"way it doesn't.");
	spec_union = NULL;

}
#line 515 "inform7/if-module/Chapter 5/Command Grammars.w"
;
			break; 
		}
	}
	LOG_OUTDENT;
	LOGIF(GRAMMAR_CONSTRUCTION, "Result is $P\n", spec_union);

}
#line 473 "inform7/if-module/Chapter 5/Command Grammars.w"
;

	
{
#line 547 "inform7/if-module/Chapter 5/Command Grammars.w"
	cg->determined = TRUE;
	DeterminationTypes__set_single_term(&(cg->cg_type), spec_union);

}
#line 475 "inform7/if-module/Chapter 5/Command Grammars.w"
;
	return spec_union;
}

#line 559 "inform7/if-module/Chapter 5/Command Grammars.w"
void CommandGrammars__sort_command_grammar(command_grammar *cg) {
	if (cg->sorted_first_line == NULL)
		cg->sorted_first_line = CGLines__list_sort(cg);
}

#line 47 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
cg_line *CGLines__new(wording W, action_name *ac,
	cg_token *token_list, int reversed, int pluralised) {
	if (token_list == NULL) internal_error("no token list for CGL");
	cg_line *cgl;
	cgl = CREATE(cg_line);
	
{
#line 88 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	cgl->next_line = NULL;
	cgl->sorted_next_line = NULL;
	cgl->general_sort_bonus = UNCALCULATED_BONUS;
	cgl->understanding_sort_bonus = UNCALCULATED_BONUS;

}
#line 52 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	cgl->where_grammar_specified = current_sentence;
	cgl->original_text = Wordings__first_wn(W);
	cgl->tokens = token_list;
	cgl->lexeme_count = -1; 

	cgl->cgl_type = DeterminationTypes__new();
	cgl->understand_when_text = EMPTY_WORDING;
	cgl->understand_when_prop = NULL;

	cgl->pluralised = pluralised;

	cgl->resulting_action = ac;
	cgl->reversed = reversed;
	cgl->mistaken = FALSE;
	cgl->mistake_response_text = EMPTY_WORDING;

	cgl->compilation_data = RTCommandGrammarLines__new_compilation_data(cgl);

	if (ac) Actions__add_gl(ac, cgl);
	return cgl;
}

#line 102 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
int CGLines__list_length(command_grammar *cg) {
	int c = 0;
	LOOP_THROUGH_UNSORTED_CG_LINES(cgl, cg) c++;
	return c;
}

#line 112 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__list_add(command_grammar *cg, cg_line *new_gl) {
	if (cg->sorted_first_line) internal_error("too late to add lines to CG");
	new_gl->next_line = NULL;
	if (cg->first_line == NULL) {
		cg->first_line = new_gl;
	} else {
		cg_line *posn = cg->first_line;
		while (posn->next_line) posn = posn->next_line;
		posn->next_line = new_gl;
	}
}

#line 127 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__list_remove(command_grammar *cg, action_name *find) {
	if (cg->sorted_first_line) internal_error("too late to remove lines from CG");
	cg_line *prev = NULL, *posn = cg->first_line;
	while (posn) {
		if (posn->resulting_action == find) {
			LOGIF(GRAMMAR_CONSTRUCTION, "Removing grammar line: $g\n", posn);
			if (prev) prev->next_line = posn->next_line;
			else cg->first_line = posn->next_line;
		} else {
			prev = posn;
		}
		posn = posn->next_line;
	}
}

#line 146 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__log(cg_line *cgl) {
	LOG("<CGL%d:%W>", cgl->allocation_id, Wordings__one_word(cgl->original_text));
}

#line 155 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__set_single_term(cg_line *cgl, parse_node *cgl_value) {
	DeterminationTypes__set_single_term(&(cgl->cgl_type), cgl_value);
}

#line 159 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
int understand_condition_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 172 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 173 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
		case 1: 
{
#line 177 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_WhenAction),
		"the condition after 'when' involves the current action",
		"but this can never work, because when Inform is still trying to "
		"understand a command, the current action isn't yet decided on.");

}
; *XP = NULL;;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 174 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
		case 2: 
{
#line 183 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadWhen),
		"the condition after 'when' makes no sense to me",
		"although otherwise this worked - it is only the part after 'when' "
		"which I can't follow.");

}
; *XP = NULL;;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 193 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__set_understand_when(cg_line *cgl, wording W) {
	cgl->understand_when_text = W;
}
parse_node *CGLines__get_understand_cond(cg_line *cgl) {
	if (Wordings__nonempty(cgl->understand_when_text)) {
		current_sentence = cgl->where_grammar_specified;
		if (Preform__parse_nt_against_word_range(understand_condition_NTM, cgl->understand_when_text, NULL, NULL)) {
			parse_node *spec = most_recent_result_p;
			if ((spec) && (Dash__validate_conditional_clause(spec) == FALSE)) {
				
{
#line 183 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadWhen),
		"the condition after 'when' makes no sense to me",
		"although otherwise this worked - it is only the part after 'when' "
		"which I can't follow.");

}
#line 202 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
				spec = NULL;
			}
			return spec;
		}
	}
	return NULL;
}

#line 218 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__set_understand_prop(cg_line *cgl, pcalc_prop *prop) {
	cgl->understand_when_prop = prop;
}

#line 225 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
int CGLines__conditional(cg_line *cgl) {
	if ((Wordings__nonempty(cgl->understand_when_text)) || (cgl->understand_when_prop))
		return TRUE;
	return FALSE;
}

#line 236 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__set_mistake(cg_line *cgl, wording MW) {
	cgl->mistaken = TRUE;
	cgl->mistake_response_text = MW;
}

#line 250 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
int CGLines__cgl_contains_single_unconditional_word(cg_line *cgl) {
	if ((cgl->tokens)
		&& (cgl->tokens->next_token == NULL)
		&& (cgl->tokens->slash_class == 0)
		&& (CGTokens__is_literal(cgl->tokens))
		&& (cgl->pluralised == FALSE)
		&& (CGLines__conditional(cgl) == FALSE))
		return Wordings__first_wn(CGTokens__text(cgl->tokens));
	return -1;
}

#line 267 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__slash(command_grammar *cg) {
	LOOP_THROUGH_UNSORTED_CG_LINES(cgl, cg) {
		current_sentence = cgl->where_grammar_specified;
		
{
#line 315 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	LOOP_THROUGH_CG_TOKENS(cgt, cgl) cgt->slash_class = 0;

	int alternatives_group = 0;
	cg_token *class_start = NULL;
	LOOP_THROUGH_CG_TOKENS(cgt, cgl) {
		if ((cgt->next_token) && (Wordings__length(CGTokens__text(cgt->next_token)) == 1) &&
			(Lexer__word(Wordings__first_wn(CGTokens__text(cgt->next_token))) ==
				FORWARDSLASH_V)) {
			if (cgt->slash_class == 0) {
				class_start = cgt; alternatives_group++; 
				class_start->slash_dash_dash = FALSE;
			}
			cgt->slash_class = alternatives_group;
			if (cgt->next_token->next_token)
				cgt->next_token->next_token->slash_class = alternatives_group;
			if ((cgt->next_token->next_token) &&
				(Wordings__length(CGTokens__text(cgt->next_token->next_token)) == 1) &&
				(Lexer__word(Wordings__first_wn(CGTokens__text(cgt->next_token->next_token))) ==
					DOUBLEDASH_V)) {
				class_start->slash_dash_dash = TRUE;
				cgt->next_token = cgt->next_token->next_token->next_token; 
			} else {
				cgt->next_token = cgt->next_token->next_token; 
			}
		}
	}

}
#line 270 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
		
{
#line 343 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	LOOP_THROUGH_CG_TOKENS(cgt, cgl)
		if ((cgt->slash_class > 0) &&
			(CGTokens__is_literal(cgt) == FALSE)) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_OverAmbitiousSlash),
				"the slash '/' can only be used between single literal words",
				"so 'underneath/under/beneath' is allowed but 'beneath/[florid "
				"ways to say under]/under' isn't.");
			break;
		}

}
#line 271 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
		
{
#line 372 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	cgl->lexeme_count = 0;
	LOOP_THROUGH_CG_TOKENS(cgt, cgl) {
		int i = cgt->slash_class;
		if (i > 0)
			while ((cgt->next_token) &&
				(cgt->next_token->slash_class == i))
				cgt = cgt->next_token;
		cgl->lexeme_count++;
	}

}
#line 272 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
		if ((cg->cg_is != CG_IS_COMMAND) &&
			(cg->cg_is != CG_IS_TOKEN)) 
{
#line 392 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	int possibly_empty = TRUE;
	LOOP_THROUGH_CG_TOKENS(cgt, cgl) {
		int i = cgt->slash_class;
		if (i == 0) possibly_empty = FALSE;
		else {
			int dashdashed = FALSE;
			while (TRUE) {
				if (cgt->slash_dash_dash) dashdashed = TRUE;
				if ((cgt->next_token) &&
					(cgt->next_token->slash_class == i)) cgt = cgt->next_token;
				else break;
			}
			if (dashdashed == FALSE) possibly_empty = FALSE;
		}
	}
	if (possibly_empty)
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_EmptyUnderstandLine),
			"the optional '--' word has been used here in such a way that it "
			"would be possible for a completely empty phrase to be understood "
			"in this context",
			"but that isn't allowed.");

}
#line 274 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	}
}

#line 424 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
void CGLines__cgl_determine(cg_line *cgl, command_grammar *cg, int depth) {
	LOGIF(GRAMMAR_CONSTRUCTION, "Determining $g\n", cgl);
	LOG_INDENT;
	int initial_problem_count = problem_count;
	current_sentence = cgl->where_grammar_specified;
	cgl->understanding_sort_bonus = 0;
	cgl->general_sort_bonus = 0;

	cg_token *first = cgl->tokens; 
	if ((CommandGrammars__cg_is_genuinely_verbal(cg)) && (first))
		first = first->next_token; 

	int line_length = 0;
	for (cg_token *cgt = first; cgt; cgt = cgt->next_token) line_length++;

	int multiples = 0;
	
{
#line 482 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	int nulls_count = 0, pos = 0;
	for (cg_token *cgt = first; cgt; cgt = cgt->next_token) {
		parse_node *spec = CGTokens__determine(cgt, depth);
		int score = CGTokens__score_bonus(cgt);
		if ((score < 0) || (score >= CGL_SCORE_TOKEN_RANGE))
			internal_error("token score out of range");
		LOGIF(GRAMMAR_CONSTRUCTION, "token %d/%d: <%W> --> $P (score %d)\n",
			pos+1, line_length, CGTokens__text(cgt), spec, score);
		if (spec) {
			
{
#line 510 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if ((Specifications__is_kind_like(spec)) &&
		(K_understanding) &&
		(Kinds__eq(Specifications__to_kind(spec), K_understanding))) { 
		int usb_contribution = pos - CGL_SCORE_BUMP;
		if (usb_contribution >= 0) usb_contribution = -1; 
		usb_contribution = CGL_SCORE_BUMP*usb_contribution + (line_length-1-pos);
		cgl->understanding_sort_bonus += usb_contribution;
	}

}
#line 491 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
			int score_multiplier = 1;
			if (DeterminationTypes__get_no_values_described(&(cgl->cgl_type)) == 0)
				score_multiplier = CGL_SCORE_TOKEN_RANGE;
			DeterminationTypes__add_term(&(cgl->cgl_type), spec,
				CGTokens__is_multiple(cgt));
			cgl->general_sort_bonus += score*score_multiplier;
		} else nulls_count++;

		if (CGTokens__is_multiple(cgt)) multiples++;
		pos++;
	}
	if (nulls_count == line_length)
		cgl->general_sort_bonus = CGL_SCORE_BUMP*nulls_count;

}
#line 440 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 522 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if (multiples > 1)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_MultipleMultiples),
			"there can be at most one token in any line which can match multiple things",
			"so you'll have to remove one of the 'things' tokens and make it a 'something' "
			"instead.");

	if ((cg->cg_is != CG_IS_COMMAND) &&
		(DeterminationTypes__get_no_values_described(&(cgl->cgl_type)) >= 2))
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TwoValuedToken),
			"there can be at most one varying part in the definition of a named token",
			"so 'Understand \"button [a number]\" as \"[button indication]\"' is allowed "
			"but 'Understand \"button [a number] on [something]\" as \"[button "
			"indication]\"' is not.");

	if ((cgl->reversed) &&
		(DeterminationTypes__get_no_values_described(&(cgl->cgl_type)) < 2)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_CantReverseOne),
			"you can't use a 'reversed' action when you supply fewer than two values for "
			"it to apply to",
			"since reversal is the process of exchanging them.");
	}
	if ((cgl->tokens) && (cgl->tokens->slash_class != 0) &&
		(CommandGrammars__cg_is_genuinely_verbal(cg))) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SlashedCommand),
			"at present you're not allowed to use a / between command words at the "
			"start of a line",
			"so 'put/interpose/insert [something]' is out.");
		return;
	}

	for (cg_token *cgt = first; cgt; cgt = cgt->next_token) {
		if ((CGTokens__is_topic(cgt)) && (cgt->next_token) &&
			(CGTokens__is_literal(cgt->next_token) == FALSE)) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TextFollowedBy),
				"a '[text]' token must either match the end of some text, or be followed "
				"by definitely known wording",
				"since otherwise the run-time parser isn't good enough to make sense of "
				"things.");
		}
		if ((cgt->token_relation) && (cg->cg_is != CG_IS_SUBJECT) && (problem_count == 0)) {
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_GrammarObjectlessRelation),
				"a grammar token in an 'Understand...' can only be based on a relation if it "
				"is to understand the name of a room or thing",
				"since otherwise there is nothing for the relation to be with.");
		}
	}

	if (initial_problem_count == problem_count) {
		int token_values = 0;
		kind *token_value_kinds[2];
		for (int i=0; i<2; i++) token_value_kinds[i] = NULL;
		for (cg_token *token = cgl->tokens; token; token = token->next_token) {
			int code_mode = TRUE; if (cg->cg_is == CG_IS_COMMAND) code_mode = FALSE;
			int consult_mode = (cg->cg_is == CG_IS_CONSULT)?TRUE:FALSE;
			kind *K = CGTokens__verify_and_find_kind(token, code_mode, consult_mode);
			if (K) {
				if (token_values == 2) internal_error("too many value-producing tokens");
				token_value_kinds[token_values++] = K;
			}
		}
		if (cgl->reversed) {
			kind *swap = token_value_kinds[0];
			token_value_kinds[0] = token_value_kinds[1];
			token_value_kinds[1] = swap;
		}
		if (initial_problem_count == problem_count)
			if ((cg->cg_is == CG_IS_COMMAND) && (cgl->mistaken == FALSE))
				ActionSemantics__check_valid_application(cgl->resulting_action,
					token_values, token_value_kinds);
	}

}
#line 441 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;

	LOG_OUTDENT;
	if (Log__aspect_switched_on(GRAMMAR_CONSTRUCTION_DA)) {
		LOG("dt = "); DeterminationTypes__log(&(cgl->cgl_type));
		LOG(", lexeme count %d, sort bonus %d, understanding sort bonus %d\n",
			cgl->lexeme_count, cgl->general_sort_bonus, cgl->understanding_sort_bonus);
	}
}

#line 600 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
cg_line *CGLines__list_sort(command_grammar *cg) {
	cg_line *unsorted_head = cg->first_line;
	if (unsorted_head == NULL) return NULL;

	cg_line *sorted_head = unsorted_head;
	sorted_head->sorted_next_line = NULL;

	cg_line *cgl = unsorted_head;
	while (cgl->next_line) {
		cgl = cgl->next_line;
		cg_line *cgl2 = sorted_head;
		if (CGLines__cg_line_must_precede(cg, cgl, cgl2)) {
			sorted_head = cgl;
			cgl->sorted_next_line = cgl2;
			continue;
		}
		while (cgl2) {
			cg_line *cgl3 = cgl2;
			cgl2 = cgl2->sorted_next_line;
			if (cgl2 == NULL) {
				cgl3->sorted_next_line = cgl;
				break;
			}
			if (CGLines__cg_line_must_precede(cg, cgl, cgl2)) {
				cgl3->sorted_next_line = cgl;
				cgl->sorted_next_line = cgl2;
				break;
			}
		}
	}
	return sorted_head;
}

#line 661 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
int CGLines__cg_line_must_precede(command_grammar *cg, cg_line *L1, cg_line *L2) {
	
{
#line 674 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if ((L1 == NULL) || (L2 == NULL))
		internal_error("tried to sort null CGLs");
	if ((L1->lexeme_count == -1) || (L2->lexeme_count == -1))
		internal_error("tried to sort unslashed CGLs");
	if ((L1->general_sort_bonus == UNCALCULATED_BONUS) ||
		(L2->general_sort_bonus == UNCALCULATED_BONUS))
		internal_error("tried to sort uncalculated CGLs");

}
#line 662 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 683 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if (L1 == L2) return FALSE;

}
#line 663 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 692 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if (L1->understanding_sort_bonus > L2->understanding_sort_bonus) return TRUE;
	if (L1->understanding_sort_bonus < L2->understanding_sort_bonus) return FALSE;

}
#line 664 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 715 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if (cg->cg_is == CG_IS_COMMAND) { 
		if (L1->lexeme_count < L2->lexeme_count) return TRUE;
		if (L1->lexeme_count > L2->lexeme_count) return FALSE;
	} else { 
		if (L1->lexeme_count < L2->lexeme_count) return FALSE;
		if (L1->lexeme_count > L2->lexeme_count) return TRUE;
	}

}
#line 665 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 736 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if ((L1->mistaken) && (L2->mistaken == FALSE)) return TRUE;
	if ((L1->mistaken == FALSE) && (L2->mistaken)) return FALSE;

}
#line 666 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 751 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if (L1->general_sort_bonus > L2->general_sort_bonus) return TRUE;
	if (L1->general_sort_bonus < L2->general_sort_bonus) return FALSE;

}
#line 667 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 759 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	int cs = DeterminationTypes__must_precede(&(L1->cgl_type), &(L2->cgl_type));
	if (cs != NOT_APPLICABLE) return cs;

}
#line 668 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 768 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if ((CGLines__conditional(L1)) &&
		(CGLines__conditional(L2) == FALSE)) return TRUE;
	if ((CGLines__conditional(L1) == FALSE) &&
		(CGLines__conditional(L2))) return FALSE;

}
#line 669 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
	
{
#line 793 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
	if (L1->allocation_id < L2->allocation_id) return TRUE;
	return FALSE;

}
#line 670 "inform7/if-module/Chapter 5/Command Grammar Lines.w"
;
}

#line 24 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
cg_token *CGTokens__cgt_of(wording W, int lit) {
	cg_token *cgt = CREATE(cg_token);
	cgt->text_of_token = W;
	cgt->slash_dash_dash = FALSE;
	cgt->slash_class = 0;
	cgt->what_token_describes = NULL;
	cgt->grammar_token_code = lit?LITERAL_GTC:0;
	cgt->token_relation = NULL;
	cgt->noun_filter = NULL;
	cgt->defined_by = NULL;
	cgt->next_token = NULL;
	return cgt;
}

#line 60 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
wording CGTokens__break(inchar32_t *text, int expand) {
	
{
#line 70 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	int skip = FALSE, literal_punct = FALSE;
	for (int i=0; text[i]; i++) {
		if (text[i] == '[') skip = TRUE;
		if (text[i] == ']') skip = FALSE;
		if (skip) continue;
		if ((text[i] == '.') || (text[i] == ',') ||
			(text[i] == '!') || (text[i] == '?') ||
			(text[i] == ':') || (text[i] == ';'))
			literal_punct = TRUE;
	}
	if (literal_punct) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LiteralPunctuation),
			"'understand' text cannot contain literal punctuation",
			"or more specifically cannot contain any of these: . , ! ? : ; since they "
			"are already used in various ways by the parser, and would not correctly "
			"match here.");
		return EMPTY_WORDING;
	}

}
#line 61 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
;
	wording TW = Feeds__feed_C_string_full(text, expand,
		GRAMMAR_PUNCTUATION_MARKS, TRUE);
	
{
#line 90 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	LOOP_THROUGH_WORDING(i, TW)
		if (i < Wordings__last_wn(TW))
			if ((compare_word(i, COMMA_V)) && (compare_word(i+1, COMMA_V))) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(PM_UnderstandCommaCommand),
					"'understand' as an action cannot involve a comma",
					"since a command leading to an action never does. "
					"(Although Inform understands commands like 'PETE, LOOK' "
					"only the part after the comma is read as an action command: "
					"the part before the comma is read as the name of someone, "
					"according to the usual rules for parsing a name.) "
					"Because of the way Inform processes text with square "
					"brackets, this problem message is also sometimes seen "
					"if empty square brackets are used, as in 'Understand "
					"\"bless []\" as blessing.'");
				return EMPTY_WORDING;
			}

}
#line 64 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
;
	
{
#line 109 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	LOOP_THROUGH_WORDING(i, TW)
		if (Lexer__word(i) == FORWARDSLASH_V)
			if (((i < Wordings__last_wn(TW)) && (CGTokens__numerical(i+1))) ||
				((i > Wordings__first_wn(TW)) && (CGTokens__numerical(i-1)))) {
				StandardProblems__sentence_problem(Task__syntax_tree(),
					_p_(PM_SlashCutsDigits),
					"'understand' uses a slash '/' here in a way which cuts off something "
					"which contains only digits",
					"and this will not do anything good. (Note that a slash in grammar "
					"like this means an alternative choice of word.)");
				return EMPTY_WORDING;
			}

}
#line 65 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
;
	return TW;
}

#line 123 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int CGTokens__numerical(int wn) {
	inchar32_t *text = Lexer__word_text(wn);
	for (int i=0; i<Wide__len(text); i++)
		if (Characters__isdigit(text[i]) == FALSE)
			return FALSE;
	return TRUE;
}

#line 134 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
cg_token *CGTokens__tokenise(wording W) {
	inchar32_t *as_wide_string = Lexer__word_text(Wordings__first_wn(W));
	wording TW = CGTokens__break(as_wide_string, TRUE);
	cg_token *tokens = CGTokens__break_into_tokens(TW);
	if (Wordings__empty(TW)) return NULL;
	if (tokens == NULL) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_UnderstandEmptyText),
			"'understand' should be followed by text which contains at least "
			"one word or square-bracketed token",
			"so for instance 'understand \"take [something]\" as taking' is fine, "
			"but 'understand \"\" as the fog' is not. The same applies to the contents "
			"of 'topic' columns in tables, since those are also instructions for "
			"understanding.");
	}
	return tokens;
}

#line 152 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int grammar_token_breaking_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 156 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 0: *X = NOT_APPLICABLE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 157 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 1: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 158 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 2: *X = FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 164 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
cg_token *CGTokens__break_into_tokens(wording W) {
	return CGTokens__break_into_tokens_r(NULL, W);
}
cg_token *CGTokens__break_into_tokens_r(cg_token *list, wording W) {
	Preform__parse_nt_against_word_range(grammar_token_breaking_NTM, W, NULL, NULL);
	switch (most_recent_result) {
		case NOT_APPLICABLE: {
			wording LW = GET_RW(grammar_token_breaking_NTM, 1);
			wording RW = GET_RW(grammar_token_breaking_NTM, 2);
			list = CGTokens__break_into_tokens_r(list, LW);
			list = CGTokens__break_into_tokens_r(list, RW);
			break;
		}
		case TRUE:
			Word__dequote(Wordings__first_wn(W));
			if (*(Lexer__word_text(Wordings__first_wn(W))) == 0) return list;
			W = CGTokens__break(Lexer__word_text(Wordings__first_wn(W)), FALSE);
			LOOP_THROUGH_WORDING(i, W) {
				cg_token *cgt = CGTokens__cgt_of(Wordings__one_word(i), TRUE);
				list = CGTokens__add_to_list(cgt, list);
			}
			break;
		case FALSE: {
			cg_token *cgt = CGTokens__cgt_of(W, FALSE);
			list = CGTokens__add_to_list(cgt, list);
			break;
		}
	}
	return list;
}

#line 199 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
cg_token *CGTokens__add_to_list(cg_token *cgt, cg_token *list) {
	if (list == NULL) return cgt;
	if (cgt == NULL) return list;
	cg_token *x = list;
	while (x->next_token) x = x->next_token;
	x->next_token = cgt;
	return list;
}

#line 212 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
wording CGTokens__text(cg_token *cgt) {
	return cgt?(cgt->text_of_token):(EMPTY_WORDING);
}

#line 246 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int CGTokens__is_literal(cg_token *cgt) {
	if ((cgt) && (cgt->grammar_token_code == LITERAL_GTC)) return TRUE;
	return FALSE;
}

#line 251 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int CGTokens__is_I6_parser_token(cg_token *cgt) {
	if ((cgt) && (cgt->grammar_token_code < 0)) return TRUE;
	return FALSE;
}

#line 256 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int CGTokens__is_topic(cg_token *cgt) {
	if ((cgt) && (cgt->grammar_token_code == TOPIC_TOKEN_GTC)) return TRUE;
	return FALSE;
}

#line 266 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int CGTokens__is_multiple(cg_token *cgt) {
	switch (cgt->grammar_token_code) {
		case MULTI_TOKEN_GTC:
		case MULTIINSIDE_TOKEN_GTC:
		case MULTIHELD_TOKEN_GTC:
		case MULTIEXCEPT_TOKEN_GTC:
			return TRUE;
	}
	return FALSE;
}

#line 280 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
void CGTokens__log(cg_token *cgt) {
	if (cgt == NULL) LOG("<no-cgt>");
	else {
		LOG("<CGT%d:%W", cgt->allocation_id, cgt->text_of_token);
		if (cgt->slash_class != 0) LOG("/%d", cgt->slash_class);
		if (cgt->slash_dash_dash) LOG("/--");
		switch (cgt->grammar_token_code) {
			case NAMED_TOKEN_GTC:        LOG(" = named token"); break;
			case RELATED_GTC:            LOG(" = related"); break;
			case STUFF_GTC:              LOG(" = stuff"); break;
			case ANY_STUFF_GTC:          LOG(" = any stuff"); break;
			case ANY_THINGS_GTC:         LOG(" = any things"); break;
			case NOUN_TOKEN_GTC:         LOG(" = noun"); break;
			case MULTI_TOKEN_GTC:        LOG(" = multi"); break;
			case MULTIINSIDE_TOKEN_GTC:  LOG(" = multiinside"); break;
			case MULTIHELD_TOKEN_GTC:    LOG(" = multiheld"); break;
			case HELD_TOKEN_GTC:         LOG(" = held"); break;
			case CREATURE_TOKEN_GTC:     LOG(" = creature"); break;
			case TOPIC_TOKEN_GTC:        LOG(" = topic"); break;
			case MULTIEXCEPT_TOKEN_GTC:  LOG(" = multiexcept"); break;
		}
		LOG(">");
	}
}

#line 305 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int grammar_token_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 316 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 0: 
{
#line 359 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	*X = NAMED_TOKEN_GTC;*XP = ParsingPlugin__rvalue_from_command_grammar(RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 317 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 1: *X = ANY_THINGS_GTC;*XP = Specifications__from_kind(K_thing);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 318 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 2: *X = ANY_STUFF_GTC;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 319 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 3: *X = ANY_STUFF_GTC;*XP = Specifications__from_kind(K_thing);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 320 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 4: *X = ANY_STUFF_GTC;*XP = Specifications__from_kind(K_person);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 321 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 5: *X = ANY_STUFF_GTC;*XP = Specifications__from_kind(K_person);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 322 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 6: *X = ANY_STUFF_GTC;*XP = Specifications__from_kind(K_room);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 323 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 7: 
{
#line 362 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	*X = RELATED_GTC;*XP = Rvalues__from_binary_predicate(BinaryPredicates__get_reversal(RP[1]));

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 324 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 8: 
{
#line 365 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	*X = RELATED_GTC;*XP = Rvalues__from_binary_predicate(RP[1]);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 325 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 9: 
{
#line 368 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_GrammarBadRelation));
	Problems__issue_problem_segment(
		"The grammar token '%2' in the sentence %1 "
		"invites me to understand names of related things, "
		"but the relation is not one that I know.");
	Problems__issue_problem_end();
	*X = RELATED_GTC;*XP = Rvalues__from_binary_predicate(R_equality);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 326 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 10: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 327 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 11: *X = STUFF_GTC;*XP = Specifications__from_kind(RP[2]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 328 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 12: *X = STUFF_GTC;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 329 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 13: 
{
#line 418 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	LOG("$T", current_sentence);
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	Problems__quote_kind_of(3, RP[1]);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_BizarreToken));
	Problems__issue_problem_segment(
		"The grammar token '%2' in the sentence %1 looked to me as "
		"if it might be %3, but this isn't something allowed in "
		"parsing grammar.");
	Problems__issue_problem_end();
	*X = STUFF_GTC;*XP = Specifications__from_kind(K_thing);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 330 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 14: 
{
#line 431 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	LOG("$T", current_sentence);
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnknownToken));
	Problems__issue_problem_segment(
		"I was unable to understand what you meant by the grammar token '%2' "
		"in the sentence %1.");
	Problems__issue_problem_end();
	*X = STUFF_GTC;*XP = Specifications__from_kind(K_thing);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 332 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int standard_grammar_token_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 333 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 0: *X = NOUN_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 334 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 1: *X = MULTI_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 335 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 2: *X = MULTIINSIDE_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 336 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 3: *X = MULTIHELD_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 337 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 4: *X = HELD_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 338 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 5: *X = MULTIEXCEPT_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 339 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 6: *X = CREATURE_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 340 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 7: *X = CREATURE_TOKEN_GTC;*XP = Specifications__from_kind(K_object);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 341 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 8: *X = TOPIC_TOKEN_GTC;*XP = Specifications__from_kind(K_understanding);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 342 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 9: 
{
#line 379 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UseTextNotTopic));
	Problems__issue_problem_segment(
		"The grammar token '%2' in the sentence %1 would in some "
		"ways be the right logical way to suggest 'any words at "
		"all here', but Inform in actually uses the special syntax "
		"'[text]' for that. %P"
		"This is partly for historical reasons, but also because "
		"'[text]' is a token which can't be used in every sort of "
		"Understand grammar - for example, it can't be used with 'matches' "
		"or in descriptions of actions or in table columns; it's really "
		"intended only for defining new commands.");
	Problems__issue_problem_end();
	*X = TOPIC_TOKEN_GTC;*XP = Specifications__from_kind(K_understanding);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 343 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 10: 
{
#line 379 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UseTextNotTopic));
	Problems__issue_problem_segment(
		"The grammar token '%2' in the sentence %1 would in some "
		"ways be the right logical way to suggest 'any words at "
		"all here', but Inform in actually uses the special syntax "
		"'[text]' for that. %P"
		"This is partly for historical reasons, but also because "
		"'[text]' is a token which can't be used in every sort of "
		"Understand grammar - for example, it can't be used with 'matches' "
		"or in descriptions of actions or in table columns; it's really "
		"intended only for defining new commands.");
	Problems__issue_problem_end();
	*X = TOPIC_TOKEN_GTC;*XP = Specifications__from_kind(K_understanding);;

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 344 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 11: 
{
#line 396 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UseThingNotObject));
	Problems__issue_problem_segment(
		"The grammar token '%2' in the sentence %1 would in some "
		"ways be the right logical way to suggest 'any object at "
		"all here', but Inform uses the special syntax '[thing]' "
		"for that. (Or '[things]' if multiple objects are allowed.)");
	Problems__issue_problem_end();
	*X = MULTI_TOKEN_GTC;*XP = Specifications__from_kind(K_object);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 345 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 12: 
{
#line 396 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UseThingNotObject));
	Problems__issue_problem_segment(
		"The grammar token '%2' in the sentence %1 would in some "
		"ways be the right logical way to suggest 'any object at "
		"all here', but Inform uses the special syntax '[thing]' "
		"for that. (Or '[things]' if multiple objects are allowed.)");
	Problems__issue_problem_end();
	*X = MULTI_TOKEN_GTC;*XP = Specifications__from_kind(K_object);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 346 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 13: 
{
#line 408 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	CGTokens__incompatible_change_problem(
		"something held", "something", "something preferably held");
	*X = HELD_TOKEN_GTC;*XP = Specifications__from_kind(K_object);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 347 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
		case 14: 
{
#line 413 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	CGTokens__incompatible_change_problem(
			"things held", "things", "things preferably held");
	*X = MULTIHELD_TOKEN_GTC;*XP = Specifications__from_kind(K_object);

}
;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 349 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int named_grammar_token_NTMR(wording W, int *X, void **XP) {

#line 350 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	command_grammar *cg = CommandGrammars__named_token_by_name(W);
	if (cg) {
		*XP = cg;;
		return TRUE;
	}
	return FALSE;;
}

#line 445 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
void CGTokens__incompatible_change_problem(char *token_tried, char *token_instead,
	char *token_better) {
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, token_tried);
	Problems__quote_text(3, token_instead);
	Problems__quote_text(4, token_better);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ObsoleteHeldTokens));
	Problems__issue_problem_segment(
		"In the sentence %1, you used the '[%2]' as a token, which was "
		"allowed in the early Public Beta versions of Inform 7, but became "
		"out of date in August 2006.%L A change was then made so that if an "
		"action needed to apply to something which was carried, this would "
		"now be specified when the action is created - not in the Understand "
		"line for it. For instance, one might say 'Dismantling is an action "
		"which applies to one carried thing', instead of '...which applies "
		"to one thing', and then write grammar such as 'Understand \"dismantle "
		"[something] as dismantling' instead of '...[something held]...'. "
		"So you probably need to change your '[%2]' token to '[%3]', and "
		"change the action's definition (unless it is a built-in action "
		"such as 'dropping'). An alternative, though, for fine-tuning is to "
		"change it to '[%4]', which allows anything to be Understood, but "
		"in cases of ambiguity tends to guess that something held is more "
		"likely to be what the player means than something not held.");
	Problems__issue_problem_end();
}

#line 481 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
parse_node *CGTokens__determine(cg_token *cgt, int depth) {
	if (CGTokens__is_literal(cgt)) return NULL;

	Preform__parse_nt_against_word_range(grammar_token_NTM, CGTokens__text(cgt), NULL, NULL);
	cgt->grammar_token_code = most_recent_result;
	parse_node *result = most_recent_result_p;

	switch (cgt->grammar_token_code) {
		case NAMED_TOKEN_GTC:
			cgt->defined_by = ParsingPlugin__rvalue_to_command_grammar(result);
			result = CommandGrammars__determine(cgt->defined_by, depth+1);
			break;
		case ANY_STUFF_GTC:
			
{
#line 530 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	pcalc_prop *prop = Specifications__to_proposition(result);
	if ((prop) && (Binding__number_free(prop) != 1)) {
		LOG("So $P and $D\n", result, prop);
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_FilterQuantified),
			"the [any ...] doesn't clearly give a description in the '...' part",
			"where I was expecting something like '[any vehicle]'.");
		result = Specifications__from_kind(K_object);
	}

}
#line 494 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
;
			cgt->noun_filter = NounFilterTokens__new(result, TRUE, FALSE);
			break;
		case ANY_THINGS_GTC:
			
{
#line 530 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	pcalc_prop *prop = Specifications__to_proposition(result);
	if ((prop) && (Binding__number_free(prop) != 1)) {
		LOG("So $P and $D\n", result, prop);
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_FilterQuantified),
			"the [any ...] doesn't clearly give a description in the '...' part",
			"where I was expecting something like '[any vehicle]'.");
		result = Specifications__from_kind(K_object);
	}

}
#line 498 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
;
			cgt->noun_filter = NounFilterTokens__new(result, TRUE, TRUE);
			break;
		case RELATED_GTC:
			cgt->token_relation = Rvalues__to_binary_predicate(result);
			kind *K = BinaryPredicates__term_kind(cgt->token_relation, 0);
			if (K == NULL) K = K_object;
			result = Specifications__from_kind(K);
			break;
		case STUFF_GTC:
			
{
#line 530 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	pcalc_prop *prop = Specifications__to_proposition(result);
	if ((prop) && (Binding__number_free(prop) != 1)) {
		LOG("So $P and $D\n", result, prop);
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_FilterQuantified),
			"the [any ...] doesn't clearly give a description in the '...' part",
			"where I was expecting something like '[any vehicle]'.");
		result = Specifications__from_kind(K_object);
	}

}
#line 508 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
;
			int any = TRUE;
			if (Kinds__Behaviour__is_object_of_kind(Specifications__to_kind(result), K_thing))
				any = FALSE;
			cgt->noun_filter = NounFilterTokens__new(result, any, FALSE);
			break;
		default:
			Node__set_text(result, CGTokens__text(cgt));
			break;
	}

	if (result) 
{
#line 540 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
	if (Specifications__is_description(result)) {
		kind *K = Specifications__to_kind(result);
		if ((K_understanding) &&
			(Kinds__Behaviour__is_object(K) == FALSE) &&
			(Kinds__eq(K, K_understanding) == FALSE) &&
			(Kinds__Behaviour__is_understandable(K) == FALSE)) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, CGTokens__text(cgt));
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnparsableKind));
			Problems__issue_problem_segment(
				"The grammar token '%2' in the sentence %1 invites me to understand "
				"values typed by the player during play but for a kind of value which "
				"is beyond my ability. Generally speaking, the allowable kinds of value "
				"are number, time, text and any new kind of value you may have created - "
				"but not, for instance, scene or rule.");
			Problems__issue_problem_end();
			result = Specifications__from_kind(K_object);
		}
	}

}
#line 519 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
;
	cgt->what_token_describes = result;
	return cgt->what_token_describes;
}

#line 568 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
int CGTokens__score_bonus(cg_token *cgt) {
	if (cgt == NULL) internal_error("no cgt");
	if (cgt->grammar_token_code == UNDETERMINED_GTC) internal_error("undetermined");
	int gtc = cgt->grammar_token_code;
	switch(gtc) {
		case STUFF_GTC:             return 5;
        case NOUN_TOKEN_GTC:        return 1;
        case MULTI_TOKEN_GTC:       return 1;
        case MULTIINSIDE_TOKEN_GTC: return 2;
        case MULTIHELD_TOKEN_GTC:   return 3;
        case HELD_TOKEN_GTC:        return 4;
        case CREATURE_TOKEN_GTC:    return 1;
        case TOPIC_TOKEN_GTC:       return 0;
        case MULTIEXCEPT_TOKEN_GTC: return 3;
	}
	return 1;
}

#line 592 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
kind *CGTokens__verify_and_find_kind(cg_token *cgt, int code_mode, int consult_mode) {
	if (CGTokens__is_literal(cgt)) return NULL;

	if (cgt->token_relation) {
		CGTokens__verify_relation_token(cgt->token_relation, CGTokens__text(cgt));
		return NULL;
	}

	if (cgt->defined_by) return CommandGrammars__get_kind_matched(cgt->defined_by);

	parse_node *spec = cgt->what_token_describes;
	if (Node__is(spec, CONSTANT_NT)) {
		if (Rvalues__is_object(spec)) return K_object;
		return Rvalues__to_kind(spec);
	}

	if (Descriptions__is_complex(spec)) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, CGTokens__text(cgt));
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_OverComplexToken));
		Problems__issue_problem_segment(
			"The grammar you give in %1 contains a token which is just too complicated - "
			"%2. %PFor instance, a token using subordinate clauses - such as '[a person "
			"who can see the player]' will probably not be allowed.");
		Problems__issue_problem_end();
	}

	if ((consult_mode) && (CGTokens__is_topic(cgt)))
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TextTokenRestricted),
			"the '[text]' token is not allowed with 'matches' or in table columns",
			"as it is just too complicated to sort out: a '[text]' is supposed to "
			"extract a snippet from the player's command, but here we already have "
			"a snippet, and don't want to snip it further.");

	if (Specifications__is_description(spec)) return Specifications__to_kind(spec);

	return NULL;
}

#line 638 "inform7/if-module/Chapter 5/Command Grammar Tokens.w"
void CGTokens__verify_relation_token(binary_predicate *bp, wording W) {
	if (bp == R_equality) {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, W);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_RelatedByEquality));
		Problems__issue_problem_segment(
			"The grammar you give in %1 contains a token %2 which would create a circularity. "
			"To follow this, I'd have to compute forever.");
		Problems__issue_problem_end();
		return;
	}

	if ((bp == R_containment) || (BinaryPredicates__get_reversal(bp) == R_containment) ||
		(bp == R_support) || (BinaryPredicates__get_reversal(bp) == R_support) ||
		(bp == a_has_b_predicate) || (BinaryPredicates__get_reversal(bp) == a_has_b_predicate) ||
		(bp == R_wearing) || (BinaryPredicates__get_reversal(bp) == R_wearing) ||
		(bp == R_carrying) || (BinaryPredicates__get_reversal(bp) == R_carrying) ||
		(bp == R_incorporation) || (BinaryPredicates__get_reversal(bp) == R_incorporation))
		return;

	if ((BinaryPredicates__get_test_function(bp)) ||
		(BinaryPredicates__get_test_function(BinaryPredicates__get_reversal(bp)))) {
		kind *K = BinaryPredicates__term_kind(bp, 1);
		if (Kinds__Behaviour__is_subkind_of_object(K) == FALSE) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, W);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_GrammarValueRelation));
			Problems__issue_problem_segment(
				"The grammar you give in %1 contains a token which relates things to values "
				"- %2. At present, this is not allowed: only relations between kinds of "
				"object can be used in 'Understand' tokens.");
			Problems__issue_problem_end();
		}
		return;
	}

	property *prn = ExplicitRelations__get_i6_storage_property(bp);
	int reverse = FALSE;
	if (BinaryPredicates__is_the_wrong_way_round(bp)) reverse = TRUE;
	if (ExplicitRelations__get_form_of_relation(bp) == Relation_VtoO)
		reverse = (reverse)?FALSE:TRUE;
	if (prn) {
		if (reverse == FALSE) {
			kind *K = BinaryPredicates__term_kind(bp, 1);
			if (Kinds__Behaviour__is_object(K) == FALSE) {
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, W);
				Problems__quote_kind(3, K);
				StandardProblems__handmade_problem(Task__syntax_tree(),
					_p_(PM_GrammarValueRelation2));
				Problems__issue_problem_segment(
					"The grammar you give in %1 contains a token which relates things "
					"to values - %2. (It would need to match the name of %3, which isn't "
					"a kind of thing.) At present, this is not allowed: only relations "
					"between kinds of object can be used in 'Understand' tokens.");
				Problems__issue_problem_end();
			}
		}
		return;
	}

	LOG("Trouble with: $2\n", bp);
	LOG("Whose reversal is: $2\n", BinaryPredicates__get_reversal(bp));
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_GrammarTokenCowardice));
	Problems__issue_problem_segment(
		"The grammar you give in %1 contains a token which uses a relation I'm unable "
		"to test - %2.");
	Problems__issue_problem_end();
}

#line 32 "inform7/if-module/Chapter 5/Determination Types.w"
int DeterminationTypes__get_no_values_described(determination_type *gty) {
	return gty->no_values_described;
}

#line 36 "inform7/if-module/Chapter 5/Determination Types.w"
void DeterminationTypes__log(determination_type *dt) {
	if (dt == NULL) LOG("<no-dt>");
	else if (dt->no_values_described == 0) LOG("void");
	else for (int t=0; t<dt->no_values_described; t++)
		LOG("%s%d:$P%s", (t>0)?" ":"", t, dt->term[t].what,
			(dt->term[t].multiplicity)?"(multiple)":"");
}

#line 48 "inform7/if-module/Chapter 5/Determination Types.w"
determination_type DeterminationTypes__new(void) {
	determination_type gty;
	for (int t=0; t<MAX_DETERMINATION_TYPE_TERMS; t++) {
		gty.term[t].what = NULL;
		gty.term[t].multiplicity = FALSE;
	}
	gty.no_values_described = 0;
	return gty;
}

#line 61 "inform7/if-module/Chapter 5/Determination Types.w"
void DeterminationTypes__add_term(determination_type *gty, parse_node *spec,
	int multiple_flag) {
	if (gty->no_values_described >= MAX_DETERMINATION_TYPE_TERMS) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ThreeValuedLine),
			"there can be at most two varying parts to a line of grammar",
			"so 'put [something] in [a container]' is allowed but 'put "
			"[something] in [something] beside [a door]' is not.");
	} else {
		gty->term[gty->no_values_described].what = spec;
		gty->term[gty->no_values_described].multiplicity = multiple_flag;
		gty->no_values_described++;
	}
}

#line 80 "inform7/if-module/Chapter 5/Determination Types.w"
parse_node *DeterminationTypes__get_single_term(determination_type *gty) {
	if (gty->no_values_described == 1) return gty->term[0].what;
	return NULL;
}

#line 85 "inform7/if-module/Chapter 5/Determination Types.w"
kind *DeterminationTypes__get_single_kind(determination_type *gty) {
	if ((gty->no_values_described == 1) && (gty->term[0].what))
		return Specifications__to_kind(gty->term[0].what);
	return NULL;
}

#line 91 "inform7/if-module/Chapter 5/Determination Types.w"
void DeterminationTypes__set_single_term(determination_type *gty, parse_node *spec) {
	if (spec == NULL) {
		gty->no_values_described = 0;
	} else {
		gty->no_values_described = 1;
		gty->term[0].what = spec;
		gty->term[0].multiplicity = FALSE;
	}
}

#line 105 "inform7/if-module/Chapter 5/Determination Types.w"
int DeterminationTypes__must_precede(determination_type *gty1, determination_type *gty2) {
	if ((gty1->no_values_described) < (gty2->no_values_described)) return TRUE;
	if ((gty1->no_values_described) > (gty2->no_values_described)) return FALSE;

	for (int t=0; t<MAX_DETERMINATION_TYPE_TERMS; t++) {
		if (gty1->no_values_described == t) return NOT_APPLICABLE;
		int cs = Specifications__compare_specificity(gty1->term[t].what, gty2->term[t].what, NULL);
		if (cs == 1) return TRUE;
		if (cs == -1) return FALSE;
		if ((gty1->term[t].multiplicity) && (gty2->term[t].multiplicity == FALSE))
			return FALSE;
		if ((gty1->term[t].multiplicity == FALSE) && (gty2->term[t].multiplicity))
			return TRUE;
	}

	return NOT_APPLICABLE;
}

#line 25 "inform7/if-module/Chapter 5/Property Visibility.w"
parsing_pp_data *Visibility__new_pp_data(property_permission *pp) {
	parsing_pp_data *pd = CREATE(parsing_pp_data);
	pd->visibility_level_in_parser = NO_VISIBILITY_LEVEL;
	pd->visibility_condition = EMPTY_WORDING;
	pd->visibility_sentence = NULL;
	return pd;
}

#line 33 "inform7/if-module/Chapter 5/Property Visibility.w"
int Visibility__new_permission_notify(property_permission *new_pp) {
	CREATE_PP_FEATURE_DATA(parsing, new_pp, Visibility__new_pp_data);
	return FALSE;
}

#line 44 "inform7/if-module/Chapter 5/Property Visibility.w"
int Visibility__set(property *pr, inference_subject *subj, int level, wording WHENW) {
	int upto = 1;
	if (Properties__is_either_or(pr) == FALSE) upto = 0;
	for (int parity = 0; parity <= upto; parity++) {
		property *seek_prn = (parity == 0)?pr:(EitherOrProperties__get_negation(pr));
		if ((seek_prn) && (PropertyPermissions__find(subj, seek_prn, TRUE))) {
			property_permission *pp = PropertyPermissions__grant(subj, seek_prn, FALSE);
			PP_FEATURE_DATA(parsing, pp)->visibility_level_in_parser = level;
			PP_FEATURE_DATA(parsing, pp)->visibility_condition = WHENW;
			PP_FEATURE_DATA(parsing, pp)->visibility_sentence = current_sentence;
			return TRUE;
		}
	}
	return FALSE;
}

#line 63 "inform7/if-module/Chapter 5/Property Visibility.w"
int Visibility__any_property_visible_to_subject(inference_subject *subj,
	int allow_inheritance) {
	property *pr;
	LOOP_OVER(pr, property) {
		property_permission *pp = PropertyPermissions__find(subj, pr, allow_inheritance);
		if ((pp) && (PP_FEATURE_DATA(parsing, pp)->visibility_level_in_parser > 0))
			return TRUE;
	}
	return FALSE;
}

#line 78 "inform7/if-module/Chapter 5/Property Visibility.w"
int Visibility__get_level(property_permission *pp) {
	return PP_FEATURE_DATA(parsing, pp)->visibility_level_in_parser;
}

#line 89 "inform7/if-module/Chapter 5/Property Visibility.w"
parse_node *Visibility__get_condition(property_permission *pp) {
	wording W = PP_FEATURE_DATA(parsing, pp)->visibility_condition;
	if (Wordings__empty(W)) return NULL;
	parse_node *spec = NULL;
	if (Preform__parse_nt_against_word_range(s_condition_NTM, W, NULL, NULL)) spec = most_recent_result_p;
	else spec = Specifications__new_UNKNOWN(W);
	if (Dash__validate_conditional_clause(spec) == FALSE) {
		current_sentence = PP_FEATURE_DATA(parsing, pp)->visibility_sentence;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadVisibilityWhen),
			"the condition after 'when' makes no sense to me",
			"although otherwise this worked - it is only the part after 'when' "
			"which I can't follow.");
		PP_FEATURE_DATA(parsing, pp)->visibility_condition = EMPTY_WORDING;
		return NULL;
	}
	return spec;
}

#line 110 "inform7/if-module/Chapter 5/Property Visibility.w"
void Visibility__log_parsing_visibility(inference_subject *infs) {
	LOG("Permissions for $j:\n", infs);
	property_permission *pp = NULL;
	LOOP_OVER_PERMISSIONS_FOR_INFS(pp, infs) {
		LOG("$Y: visibility %d, condition %W\n",
			PropertyPermissions__get_property(pp),
			PP_FEATURE_DATA(parsing, pp)->visibility_level_in_parser,
			PP_FEATURE_DATA(parsing, pp)->visibility_condition);
	}
	if (InferenceSubjects__narrowest_broader_subject(infs))
		Visibility__log_parsing_visibility(
			InferenceSubjects__narrowest_broader_subject(infs));
}

#line 24 "inform7/if-module/Chapter 5/Test Scripts.w"
test_scenario *TestCommand__new_scenario(wording XW) {
	
{
#line 37 "inform7/if-module/Chapter 5/Test Scripts.w"
	test_scenario *test;
    LOOP_OVER(test, test_scenario) {
    	if (Wordings__match(XW, test->name)) {
    		Problems__quote_source(1, test->sentence_test_declared_at);
    		Problems__quote_source(2, current_sentence);
    		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_TestDuplicate));
			Problems__issue_problem_segment(
				"Two test scripts have been set up with the same name: %1 and %2.");
			Problems__issue_problem_end();
			return test;
    	}
	}

}
#line 25 "inform7/if-module/Chapter 5/Test Scripts.w"
;
	test_scenario *test = CREATE(test_scenario);
    test->name = XW;
    test->sentence_test_declared_at = current_sentence;
    test->place = NULL;
    test->no_possessions = 0;
    test->text_of_script = Str__new();
    test->compilation_data = RTTestCommand__new_compilation_data(test);
	return test;
}

#line 53 "inform7/if-module/Chapter 5/Test Scripts.w"
void TestCommand__add_location_to_scenario(test_scenario *test, instance *I) {
	test->place = I;
}

#line 57 "inform7/if-module/Chapter 5/Test Scripts.w"
void TestCommand__add_possession_to_scenario(test_scenario *test, instance *I) {
	if (test->no_possessions >= MAX_POSSESSIONS_PER_SCENARIO)
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_TooManyRequirements),
			"There are too many requirements for this test scenario",
			"so the player will have to hold a little less.");
	else
		test->possessions[test->no_possessions++] = I;
}

#line 67 "inform7/if-module/Chapter 5/Test Scripts.w"
void TestCommand__add_script_to_scenario(test_scenario *test, inchar32_t *p) {
    TEMPORARY_TEXT(individual_command)
    Str__clear(test->text_of_script);
    for (int i=0; p[i]; i++) {
    	inchar32_t c = Characters__tolower(p[i]);
    	if (c == ' ') {
    		int l;
    		if (Str__len(individual_command) == 0) continue;
    		for (l=i+1; p[l]; l++) if (p[l] != ' ') break;
    		if ((p[l] == '/') || (p[l] == 0)) continue;
    	}

    	if (c == '/') {
    		
{
#line 96 "inform7/if-module/Chapter 5/Test Scripts.w"
	if (Str__eq_wide_string(individual_command, U"undo")) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TestContainsUndo),
			"this test script contains an UNDO command",
			"which the story file has no way to automate the running of. "
			"(An UNDO is such a complete reversion to the previous state "
			"that it would necessarily lose where it had got to in the "
			"script, and might even go round in circles indefinitely.)");
		return;
	}
	if (Str__len(individual_command) > MAX_LENGTH_OF_COMMAND) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TestCommandTooLong),
			"this test script contains a command which is too long",
			"and cannot be fed into Inform for automatic testing. "
			"(The format for a test script is a sequence of commands, "
			"divided up by slashes '/': maybe you forgot these divisions?)");
		return;
	}

}
#line 80 "inform7/if-module/Chapter 5/Test Scripts.w"
;
    		Str__clear(individual_command);
		} else {
			PUT_TO(individual_command, c);
		}
    	PUT_TO(test->text_of_script, c);
    }
    if (Str__len(individual_command) > 0)
		
{
#line 96 "inform7/if-module/Chapter 5/Test Scripts.w"
	if (Str__eq_wide_string(individual_command, U"undo")) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TestContainsUndo),
			"this test script contains an UNDO command",
			"which the story file has no way to automate the running of. "
			"(An UNDO is such a complete reversion to the previous state "
			"that it would necessarily lose where it had got to in the "
			"script, and might even go round in circles indefinitely.)");
		return;
	}
	if (Str__len(individual_command) > MAX_LENGTH_OF_COMMAND) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_TestCommandTooLong),
			"this test script contains a command which is too long",
			"and cannot be fed into Inform for automatic testing. "
			"(The format for a test script is a sequence of commands, "
			"divided up by slashes '/': maybe you forgot these divisions?)");
		return;
	}

}
#line 88 "inform7/if-module/Chapter 5/Test Scripts.w"
;
    int L = Str__len(test->text_of_script);
    if (Str__get_at(test->text_of_script, L-1) == '/')
    	Str__put_at(test->text_of_script, L-1, ' ');
    DISCARD_TEXT(individual_command)
}

#line 12 "inform7/if-module/Chapter 6/Dialogue.w"
void Dialogue__start(void) {
	Dialogue__declare_annotations();
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_ACTIVITY_NOTIFY_PLUG, Dialogue__new_activity_notify);
	PluginCalls__plug(NEW_PROPERTY_NOTIFY_PLUG, Dialogue__new_property_notify);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Dialogue__new_base_kind_notify);
	PluginCalls__plug(COMPARE_CONSTANT_PLUG, Dialogue__compare_CONSTANT);
#pragma clang diagnostic pop
}

#line 32 "inform7/if-module/Chapter 6/Dialogue.w"
int Dialogue__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"DIALOGUE_BEAT_TY")) {
		K_dialogue_beat = new_base; return TRUE;
	}
	if (Str__eq_wide_string(name, U"DIALOGUE_LINE_TY")) {
		K_dialogue_line = new_base; return TRUE;
	}
	if (Str__eq_wide_string(name, U"DIALOGUE_CHOICE_TY")) {
		K_dialogue_choice = new_base; return TRUE;
	}
	return FALSE;
}

#line 45 "inform7/if-module/Chapter 6/Dialogue.w"
int notable_dialogue_properties_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 61 "inform7/if-module/Chapter 6/Dialogue.w"
int notable_dialogue_activities_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 66 "inform7/if-module/Chapter 6/Dialogue.w"
int Dialogue__new_property_notify(property *prn) {
	if (Preform__parse_nt_against_word_range(notable_dialogue_properties_NTM, prn->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: P_elaborated = prn; break;
			case 1: P_performed = prn; break;
		}
	}
	return FALSE;
}

#line 76 "inform7/if-module/Chapter 6/Dialogue.w"
int Dialogue__new_activity_notify(activity *av) {
	if (Preform__parse_nt_against_word_range(notable_dialogue_activities_NTM, av->name, NULL, NULL)) {
		switch (most_recent_result) {
			case 0: AV_offering_a_dialogue_choice = av; break;
			case 1: AV_performing_dialogue = av; break;
		}
	}
	return FALSE;
}

#line 91 "inform7/if-module/Chapter 6/Dialogue.w"
parse_node *Dialogue__rvalue_from_dialogue_beat(dialogue_beat *val) {
	CONV_FROM(dialogue_beat, K_dialogue_beat) }
dialogue_beat *Dialogue__rvalue_to_dialogue_beat(parse_node *spec) { CONV_TO(dialogue_beat) }
parse_node *Dialogue__rvalue_from_dialogue_line(dialogue_line *val) {
	CONV_FROM(dialogue_line, K_dialogue_line) }
dialogue_line *Dialogue__rvalue_to_dialogue_line(parse_node *spec) { CONV_TO(dialogue_line) }
parse_node *Dialogue__rvalue_from_dialogue_choice(dialogue_choice *val) {
	CONV_FROM(dialogue_choice, K_dialogue_choice) }
dialogue_choice *Dialogue__rvalue_to_dialogue_choice(parse_node *spec) { CONV_TO(dialogue_choice) }

#line 105 "inform7/if-module/Chapter 6/Dialogue.w"
int Dialogue__compare_CONSTANT(parse_node *spec1, parse_node *spec2, int *rv) {
	kind *K = Node__get_kind_of_value(spec1);
	if (Kinds__eq(K, K_dialogue_beat)) {
		if (Dialogue__rvalue_to_dialogue_beat(spec1) ==
			Dialogue__rvalue_to_dialogue_beat(spec2)) {
			*rv = TRUE;
		}
		*rv = FALSE;
		return TRUE;
	}
	if (Kinds__eq(K, K_dialogue_line)) {
		if (Dialogue__rvalue_to_dialogue_line(spec1) ==
			Dialogue__rvalue_to_dialogue_line(spec2)) {
			*rv = TRUE;
		}
		*rv = FALSE;
		return TRUE;
	}
	if (Kinds__eq(K, K_dialogue_choice)) {
		if (Dialogue__rvalue_to_dialogue_choice(spec1) ==
			Dialogue__rvalue_to_dialogue_choice(spec2)) {
			*rv = TRUE;
		}
		*rv = FALSE;
		return TRUE;
	}
	return FALSE;
}

#line 146 "inform7/if-module/Chapter 6/Dialogue.w"
MAKE_ANNOTATION_FUNCTIONS(constant_dialogue_beat, dialogue_beat)
MAKE_ANNOTATION_FUNCTIONS(constant_dialogue_line, dialogue_line)
MAKE_ANNOTATION_FUNCTIONS(constant_dialogue_choice, dialogue_choice)

#line 150 "inform7/if-module/Chapter 6/Dialogue.w"
void Dialogue__declare_annotations(void) {
	Annotations__declare_type(constant_dialogue_beat_ANNOT,
		Dialogue__write_constant_dialogue_beat_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_dialogue_beat_ANNOT);
	Annotations__declare_type(constant_dialogue_line_ANNOT,
		Dialogue__write_constant_dialogue_line_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_dialogue_line_ANNOT);
	Annotations__declare_type(constant_dialogue_choice_ANNOT,
		Dialogue__write_constant_dialogue_choice_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_dialogue_choice_ANNOT);
}
void Dialogue__write_constant_dialogue_beat_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_dialogue_beat(p))
		WRITE(" {dialogue beat: %I}", Node__get_constant_dialogue_beat(p)->as_instance);
}
void Dialogue__write_constant_dialogue_line_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_dialogue_line(p))
		WRITE(" {dialogue line: %I}", Node__get_constant_dialogue_line(p)->as_instance);
}
void Dialogue__write_constant_dialogue_choice_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_dialogue_choice(p))
		WRITE(" {dialogue choice: %I}", Node__get_constant_dialogue_choice(p)->as_instance);
}

#line 175 "inform7/if-module/Chapter 6/Dialogue.w"
void Dialogue__after_pass_1(void) {
	DialogueBeats__decide_cue_sequencing();
	DialogueLines__decide_line_mentions();
	DialogueChoices__decide_choice_performs();
}

#line 20 "inform7/if-module/Chapter 6/Dialogue Beats.w"
heading *dialogue_section_being_scanned = NULL;
dialogue_beat *previous_dialogue_beat = NULL;
dialogue_beat *current_dialogue_beat = NULL;
int dialogue_sections_are_present = FALSE;

#line 25 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__note_heading(heading *h) {
	if (h->holds_dialogue) dialogue_section_being_scanned = h;
	else dialogue_section_being_scanned = NULL;
	previous_dialogue_beat = NULL;
	current_dialogue_beat = NULL;
	dialogue_sections_are_present = TRUE;
	DialogueNodes__clear_precursors(0);
}

#line 34 "inform7/if-module/Chapter 6/Dialogue Beats.w"
int DialogueBeats__dialogue_exists(void) {
	return dialogue_sections_are_present;
}

#line 58 "inform7/if-module/Chapter 6/Dialogue Beats.w"
dialogue_beat *DialogueBeats__new(parse_node *PN) {
	
{
#line 84 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	if (dialogue_section_being_scanned == NULL) internal_error("cue outside dialogue section");
	if (Annotations__read_int(PN, dialogue_level_ANNOT) > 0) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_IndentedBeat),
			"this dialogue beat seems to be indented",
			"which in dialogue would mean that it is part of something above it. "
			"But all beats (unlike lines) are free-standing, and should not be "
			"indented.");
	}

}
#line 59 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;
	dialogue_beat *db = CREATE(dialogue_beat);
	Node__set_beat_defined_here(PN, db);
	wording DW = EMPTY_WORDING;
	int w1 = Annotations__read_int(PN, dialogue_during_text_w1_ANNOT);
	int w2 = Annotations__read_int(PN, dialogue_during_text_w2_ANNOT);
	wording W = Wordings__new(w1, w2);
	if ((w1 > 0) && (Wordings__nonempty(W))) DW = W;

	
{
#line 119 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	db->beat_name = EMPTY_WORDING;
	db->scene_name = EMPTY_WORDING;
	db->cue_at = PN;
	db->under_heading = dialogue_section_being_scanned;
	db->as_instance = NULL;
	db->as_scene = NULL;
	db->during_scene = NULL;
	db->during_scene_W = DW;
	db->required = NEW_LINKED_LIST(instance);
	db->starting_beat = FALSE;
	db->requiring_nothing = FALSE;
	db->immediately_after = NULL;
	db->some_time_after = NEW_LINKED_LIST(parse_node);
	db->some_time_before = NEW_LINKED_LIST(parse_node);
	db->about_list = NEW_LINKED_LIST(parse_node);
	db->root = NULL;
	db->compilation_data = RTDialogueBeats__new_beat(PN, db);

}
#line 68 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;

	previous_dialogue_beat = current_dialogue_beat;
	current_dialogue_beat = db;
	DialogueNodes__clear_precursors(0);

	
{
#line 163 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	for (parse_node *clause = PN->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		if (Node__is(clause, DIALOGUE_CLAUSE_NT)) {
			Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
			Annotations__write_int(clause, dialogue_beat_clause_ANNOT, most_recent_result);
		} else internal_error("damaged DIALOGUE_CUE_NT subtree");
	}

}
#line 74 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;
	
{
#line 221 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	int dialogue_beat_name_count = 0;
	for (parse_node *clause = PN->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		switch (Annotations__read_int(clause, dialogue_beat_clause_ANNOT)) {
			case BEAT_NAME_DBC:
				Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
				wording NW = GET_RW(dialogue_beat_clause_NTM, 1);
				if (Preform__parse_nt_against_word_range(instance_NTM, NW, NULL, NULL)) {
					instance *I = most_recent_result_p;
					DialogueBeats__non_unique_instance_problem(I, K_dialogue_beat);
				} else {
					current_dialogue_beat->beat_name = NW;
					if (Preform__parse_nt_against_word_range(dialogue_beat_starting_name_NTM, NW, NULL, NULL))
						current_dialogue_beat->starting_beat = TRUE;
				}
				dialogue_beat_name_count++;
				break;
			case SCENE_NAME_DBC:
				Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
				wording W = GET_RW(dialogue_beat_clause_NTM, 1);
				word_assemblage wa =
					PreformUtilities__merge(dialogue_beat_name_construction_NTM, 0,
						WordAssemblages__from_wording(W));
				current_dialogue_beat->beat_name = WordAssemblages__to_wording(&wa);
				wa = PreformUtilities__merge(dialogue_beat_name_construction_NTM, 1,
						WordAssemblages__from_wording(W));
				current_dialogue_beat->scene_name = WordAssemblages__to_wording(&wa);
				dialogue_beat_name_count++;
				break;
		}
	}
	if (dialogue_beat_name_count > 1)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BeatNamedTwice),
			"this dialogue beat seems to be named more than once",
			"which is not allowed. It can be anonymous, but otherwise can only have "
			"one name (either as a beat or as a scene, and not both).");

}
#line 75 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;
	
{
#line 279 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	wording W = db->beat_name;
	if (Wordings__empty(W)) {
		TEMPORARY_TEXT(faux_name)
		WRITE_TO(faux_name, "beat-%d", db->allocation_id + 1);
		W = Feeds__feed_text(faux_name);
		DISCARD_TEXT(faux_name)
	}
	if (K_dialogue_beat == NULL) internal_error("DialogueKit has not created K_dialogue_beat");
	pcalc_prop *prop = Propositions__Abstract__to_create_something(K_dialogue_beat, W);
	Assert__true(prop, CERTAIN_CE);
	db->as_instance = Instances__latest();

}
#line 76 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;
	return db;
}

#line 102 "inform7/if-module/Chapter 6/Dialogue Beats.w"
int dialogue_beat_clause_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 175 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 0: *X = BEAT_NAME_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 176 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 1: *X = SCENE_NAME_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 177 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 2: *X = ABOUT_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 178 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 3: *X = IF_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 179 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 4: *X = UNLESS_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 180 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 5: *X = AFTER_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 181 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 6: *X = IMMEDIATELY_AFTER_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 182 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 7: *X = BEFORE_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 183 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 8: *X = REQUIRING_NOTHING_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 184 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 9: *X = REQUIRING_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 185 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 10: *X = LATER_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 186 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 11: *X = NEXT_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 187 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 12: *X = FULLY_RECURRING_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 188 "inform7/if-module/Chapter 6/Dialogue Beats.w"
		case 13: *X = PROPERTY_DBC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 190 "inform7/if-module/Chapter 6/Dialogue Beats.w"
int dialogue_beat_starting_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 196 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__write_dbc(OUTPUT_STREAM, int c) {
	switch(c) {
		case BEAT_NAME_DBC: WRITE("BEAT_NAME"); break;
		case SCENE_NAME_DBC: WRITE("SCENE_NAME"); break;
		case ABOUT_DBC: WRITE("ABOUT"); break;
		case IF_DBC: WRITE("IF"); break;
		case UNLESS_DBC: WRITE("UNLESS"); break;
		case AFTER_DBC: WRITE("AFTER"); break;
		case IMMEDIATELY_AFTER_DBC: WRITE("IMMEDIATELY_AFTER"); break;
		case BEFORE_DBC: WRITE("BEFORE"); break;
		case REQUIRING_DBC: WRITE("REQUIRING"); break;
		case REQUIRING_NOTHING_DBC: WRITE("REQUIRING_NOTHING"); break;
		case LATER_DBC: WRITE("LATER"); break;
		case NEXT_DBC: WRITE("NEXT"); break;
		case FULLY_RECURRING_DBC: WRITE("FULLY RECURRING"); break;
		case PROPERTY_DBC: WRITE("PROPERTY"); break;
		default: WRITE("?"); break;
	}
}

#line 216 "inform7/if-module/Chapter 6/Dialogue Beats.w"
int dialogue_beat_name_construction_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 294 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__non_unique_instance_problem(instance *I, kind *K) {
	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, Instances__get_name(I, FALSE));
	Problems__quote_source(3, Instances__get_creating_sentence(I));
	Problems__quote_kind(4, Instances__to_kind(I));
	Problems__quote_kind(5, K);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_BeatNameNotUnique));
	Problems__issue_problem_segment(
		"%1 would like to make %5 called '%2', but there is %4 already called that "
		"(created at %3).");
	Problems__issue_problem_end();
}

#line 312 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__make_tied_scene(parse_node *p) {
	dialogue_beat *db = Node__get_beat_defined_here(p);
	if ((db) && (Wordings__nonempty(db->scene_name))) {
		pcalc_prop *prop =
			Propositions__Abstract__to_create_something(K_scene, db->scene_name);
		Assert__true(prop, CERTAIN_CE);
		db->as_scene = Scenes__from_named_constant(Instances__latest());
		Scenes__set_beat(db->as_scene, db);
	}
	if ((db) && (Wordings__nonempty(db->during_scene_W))) {
		wording W = db->during_scene_W;
		scene *S = NULL;
		if (Preform__parse_nt_against_word_range(instance_NTM, W, NULL, NULL)) {
			instance *I = most_recent_result_p;
			S = Scenes__from_named_constant(I);
		}
		if (S == NULL) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, W);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(...));
			Problems__issue_problem_segment(
				"%1 would like to make a beat which, judging by its heading, "
				"should be restricted to the scene '%2'. But there is no such scene.");
			Problems__issue_problem_end();
		}
		db->during_scene = S;
	}
}

#line 347 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__decide_cue_sequencing(void) {
	dialogue_beat *db, *previous = NULL;
	LOOP_OVER(db, dialogue_beat) {
		current_sentence = db->cue_at;
		
{
#line 361 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	int iac = 0;
	for (parse_node *clause = db->cue_at->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		int c = Annotations__read_int(clause, dialogue_beat_clause_ANNOT);
		switch (c) {
			case NEXT_DBC:
				if ((previous) && (previous->under_heading == db->under_heading)) {
					iac++;
					db->immediately_after = Rvalues__from_instance(previous->as_instance);
				} else {
					
{
#line 411 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NoPreviousBeat),
		"this dialogue beat asks to be performed after the previous one",
		"but in this dialogue section, there is no previous one.");

}
#line 371 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;
				}
				break;
			case LATER_DBC:
				if ((previous) && (previous->under_heading == db->under_heading)) {
					parse_node *desc = Rvalues__from_instance(previous->as_instance);
					ADD_TO_LINKED_LIST(desc, parse_node, db->some_time_after);
				} else {
					
{
#line 411 "inform7/if-module/Chapter 6/Dialogue Beats.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_NoPreviousBeat),
		"this dialogue beat asks to be performed after the previous one",
		"but in this dialogue section, there is no previous one.");

}
#line 379 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;
				}
				break;
			case IMMEDIATELY_AFTER_DBC:
			case AFTER_DBC:
			case BEFORE_DBC: {
				Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
				wording A = GET_RW(dialogue_beat_clause_NTM, 1);
				Preform__parse_nt_against_word_range(np_articled_list_NTM, A, NULL, NULL);
				parse_node *AL = most_recent_result_p;
				DialogueBeats__parse_beat_list(c, db, AL, &iac);
				break;
			}
			case REQUIRING_DBC: {
				Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
				wording A = GET_RW(dialogue_beat_clause_NTM, 1);
				Preform__parse_nt_against_word_range(np_articled_list_NTM, A, NULL, NULL);
				parse_node *AL = most_recent_result_p;
				DialogueBeats__parse_required_speaker_list(db, AL);
				break;
			}
			case REQUIRING_NOTHING_DBC:
				db->requiring_nothing = TRUE;
				break;
		}
	}
	if (iac > 1)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_DoubleImmediateBeat),
			"this dialogue beat asks to be immediately after two or more other beats",
			"either with 'next' or 'immediately after'. It can only give one.");

}
#line 351 "inform7/if-module/Chapter 6/Dialogue Beats.w"
;
		DialogueNodes__find_decisions_in_beat(db);
		previous = db;
	}
}

#line 424 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__parse_beat_list(int c, dialogue_beat *db, parse_node *AL, int *iac) {
	if (Node__is(AL, AND_NT)) {
		DialogueBeats__parse_beat_list(c, db, AL->down, iac);
		DialogueBeats__parse_beat_list(c, db, AL->down->next, iac);
	} else if (Node__is(AL, UNPARSED_NOUN_NT)) {
		switch(c) {
			case IMMEDIATELY_AFTER_DBC: {
				wording B = Node__get_text(AL);
				parse_node *desc = DialogueBeats__parse_beat_name(B);
				if (desc) {
					(*iac)++;
					db->immediately_after = desc;
				}
				break;
			}
			case AFTER_DBC: {
				wording B = Node__get_text(AL);
				parse_node *desc = DialogueBeats__parse_beat_name(B);
				if (desc) ADD_TO_LINKED_LIST(desc, parse_node, db->some_time_after);
				break;
			}
			case BEFORE_DBC: {
				wording B = Node__get_text(AL);
				parse_node *desc = DialogueBeats__parse_beat_name(B);
				if (desc) ADD_TO_LINKED_LIST(desc, parse_node, db->some_time_before);
				break;
			}
		}
	}
}

#line 455 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__parse_required_speaker_list(dialogue_beat *db, parse_node *AL) {
	if (Node__is(AL, AND_NT)) {
		DialogueBeats__parse_required_speaker_list(db, AL->down);
		DialogueBeats__parse_required_speaker_list(db, AL->down->next);
	} else if (Node__is(AL, UNPARSED_NOUN_NT)) {
		wording B = Node__get_text(AL);
		if (Preform__parse_nt_against_word_range(s_type_expression_uncached_NTM, B, NULL, NULL)) {
			parse_node *desc = most_recent_result_p;
			instance *I = Rvalues__to_instance(desc);
			if (I) {
				kind *K = Instances__to_kind(I);
				if (Kinds__Behaviour__is_object(K)) {
					ADD_TO_LINKED_LIST(I, instance, db->required);
					return;
				}
			}
		}
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, B);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NotASpeaker));
		Problems__issue_problem_segment(
			"The dialogue beat %1 apparently requires a speaker (other than the player) "
			"called '%2' to be present in order for it to be performed, but there's "
			"nobody of that name.");
		Problems__issue_problem_end();
	}
}

#line 483 "inform7/if-module/Chapter 6/Dialogue Beats.w"
parse_node *DialogueBeats__parse_beat_name(wording CW) {
	if (Preform__parse_nt_against_word_range(s_type_expression_uncached_NTM, CW, NULL, NULL)) {
		parse_node *desc = most_recent_result_p;
		kind *K = Specifications__to_kind(desc);
		if (Kinds__ne(K, K_dialogue_beat)) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, CW);
			Problems__quote_kind(3, K);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_NotABeat));
			Problems__issue_problem_segment(
				"The dialogue beat %1 refers to another beat with '%2', but that "
				"seems to describe %3.");
			Problems__issue_problem_end();
			return NULL;
		}
		return desc;
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, CW);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_UnrecognisedBeat));
		Problems__issue_problem_segment(
			"The dialogue beat %1 refers to another beat with '%2', but that "
			"isn't something I recognise as a description.");
		Problems__issue_problem_end();
		return NULL;
	}
}

#line 517 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__decide_cue_topics(void) {
	dialogue_beat *db;
	LOOP_OVER(db, dialogue_beat) {
		current_sentence = db->cue_at;
		for (parse_node *clause = db->cue_at->down; clause; clause = clause->next) {
			wording CW = Node__get_text(clause);
			switch (Annotations__read_int(clause, dialogue_beat_clause_ANNOT)) {
				case ABOUT_DBC: {
					Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
					wording A = GET_RW(dialogue_beat_clause_NTM, 1);
					Preform__parse_nt_against_word_range(np_articled_list_NTM, A, NULL, NULL);
					parse_node *AL = most_recent_result_p;
					DialogueBeats__parse_topic(db->about_list, AL, DIALOGUE_CUE_NT);
					break;
				}
				case PROPERTY_DBC: {
					Preform__parse_nt_against_word_range(dialogue_beat_clause_NTM, CW, NULL, NULL);
					wording A = GET_RW(dialogue_beat_clause_NTM, 1);
					Preform__parse_nt_against_word_range(np_articled_list_NTM, A, NULL, NULL);
					parse_node *AL = most_recent_result_p;
					DialogueBeats__parse_property(db, AL);
					break;
				}
				case FULLY_RECURRING_DBC:
					DialogueBeats__make_fully_recurring(db);
					break;
			}
		}
	}
}

#line 552 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__parse_topic(linked_list *about_list, parse_node *AL, unsigned int nt) {
	if (Node__is(AL, AND_NT)) {
		DialogueBeats__parse_topic(about_list, AL->down, nt);
		DialogueBeats__parse_topic(about_list, AL->down->next, nt);
	} else if (Node__is(AL, UNPARSED_NOUN_NT)) {
		wording A = Node__get_text(AL);
		if (Preform__parse_nt_against_word_range(s_type_expression_uncached_NTM, A, NULL, NULL)) {
			parse_node *desc = most_recent_result_p;
			kind *K = Specifications__to_kind(desc);
			if ((Kinds__eq(K, K_object)) || (Kinds__Behaviour__is_subkind_of_object(K))) {
				ADD_TO_LINKED_LIST(desc, parse_node, about_list);
			} else {
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, A);
				Problems__quote_kind(3, K);
				if (nt == DIALOGUE_CUE_NT) {
					Problems__quote_stream(4, TL_IS_9055);
					Problems__quote_stream(5, TL_IS_9056);
				} else {
					Problems__quote_stream(4, TL_IS_9057);
					Problems__quote_stream(5, TL_IS_9058);
				}
				StandardProblems__handmade_problem(Task__syntax_tree(),
					_p_(PM_NotAnAboutTopic));
				Problems__issue_problem_segment(
					"The dialogue %4 %1 is apparently %5 '%2', but that "
					"seems to be %3. (Dialogue can only be about objects: "
					"people, things, rooms, that sort of stuff.)");
				Problems__issue_problem_end();
			}
		} else {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, A);
			if (nt == DIALOGUE_CUE_NT) {
				Problems__quote_stream(4, TL_IS_9059);
				Problems__quote_stream(5, TL_IS_9060);
			} else {
				Problems__quote_stream(4, TL_IS_9061);
				Problems__quote_stream(5, TL_IS_9062);
			}
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_UnrecognisedAboutTopic));
			Problems__issue_problem_segment(
				"The dialogue %4 %1 is apparently %5 '%2', but that "
				"isn't something I recognise as an object. (Dialogue can "
				"only be about objects: people, things, rooms, that sort of stuff.)");
			Problems__issue_problem_end();
		}
	}
}

#line 608 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__parse_property(dialogue_beat *db, parse_node *AL) {
	if (Node__is(AL, AND_NT)) {
		DialogueBeats__parse_property(db, AL->down);
		DialogueBeats__parse_property(db, AL->down->next);
	} else if (Node__is(AL, UNPARSED_NOUN_NT)) {
		wording A = Node__get_text(AL);
		if (Preform__parse_nt_against_word_range(s_value_uncached_NTM, A, NULL, NULL)) {
			parse_node *val = most_recent_result_p;
			if (Rvalues__is_CONSTANT_construction(val, CON_property)) {
				property *prn = Rvalues__to_property(val);
				if (Properties__is_either_or(prn)) {
					DialogueBeats__apply_property(db, prn);
					return;
				}
			}
			if ((Specifications__is_description(val)) || (Node__is(val, TEST_VALUE_NT))) {
				DialogueBeats__apply_property_value(db, val);
				return;
			}
			LOG("Unexpected prop: $T\n", val);
		} else {
			LOG("Unrecognised prop: '%W'\n", A);
		}
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, A);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_UnrecognisedBeatProperty));
		Problems__issue_problem_segment(
			"The dialogue beat %1 should apparently be '%2', but that "
			"isn't something I recognise as a property which a beat can have.");
		Problems__issue_problem_end();
	}
}

#line 651 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__apply_property(dialogue_beat *db, property *prn) {
	inference_subject *subj = Instances__as_subject(db->as_instance);
	pcalc_prop *prop = AdjectivalPredicates__new_atom_on_x(
		EitherOrProperties__as_adjective(prn), FALSE);
	prop = Propositions__concatenate(
		Propositions__Abstract__prop_to_set_kind(K_dialogue_beat), prop);
	Assert__true_about(prop, subj, CERTAIN_CE);
}

#line 660 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__apply_property_value(dialogue_beat *db, parse_node *val) {
	inference_subject *subj = Instances__as_subject(db->as_instance);
	pcalc_prop *prop = Descriptions__to_proposition(val);
	if (prop) {
		prop = Propositions__concatenate(
			Propositions__Abstract__prop_to_set_kind(K_dialogue_beat), prop);
		Assert__true_about(prop, subj, CERTAIN_CE);
	}
}

#line 674 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__make_fully_recurring(dialogue_beat *db) {
	DialogueBeats__apply_property(db, P_recurring);
	DialogueBeats__make_fully_recurring_r(db->root);
}

#line 679 "inform7/if-module/Chapter 6/Dialogue Beats.w"
void DialogueBeats__make_fully_recurring_r(dialogue_node *node) {
	for (; node; node = node->next_node) {
		if (node->if_line) DialogueLines__apply_property(node->if_line, P_recurring);
		if (node->if_choice) DialogueChoices__apply_property(node->if_choice, P_recurring);
		if (node->child_node) DialogueBeats__make_fully_recurring_r(node->child_node);
	}
}

#line 26 "inform7/if-module/Chapter 6/Dialogue Lines.w"
dialogue_line *DialogueLines__new(parse_node *PN) {
	int L = Annotations__read_int(PN, dialogue_level_ANNOT);
	if (L < 0) L = 0;
	dialogue_line *dl = CREATE(dialogue_line);
	
{
#line 61 "inform7/if-module/Chapter 6/Dialogue Lines.w"
	dl->line_name = EMPTY_WORDING;
	dl->line_at = PN;
	dl->narration = FALSE;
	dl->elaborated = FALSE;
	dl->speaker_text = EMPTY_WORDING;
	dl->speaker_is_player = FALSE;
	dl->interlocutor_text = EMPTY_WORDING;
	dl->interlocutor_is_player = FALSE;
	dl->speaker_description = NULL;
	dl->without_speaking = FALSE;
	dl->compilation_data = RTDialogueLines__new(PN, dl);
	dl->speech_text = EMPTY_WORDING;
	dl->mentioning = NEW_LINKED_LIST(parse_node);
	dl->how_performed = NULL;
	dl->interlocutor_description = NULL;

}
#line 30 "inform7/if-module/Chapter 6/Dialogue Lines.w"
;
	
{
#line 78 "inform7/if-module/Chapter 6/Dialogue Lines.w"
	for (parse_node *clause = PN->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		if (Node__is(clause, DIALOGUE_CLAUSE_NT)) {
			Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, CW, NULL, NULL);
			Annotations__write_int(clause, dialogue_line_clause_ANNOT, most_recent_result);
			if (most_recent_result == TO_DLC) {
				dl->interlocutor_text = GET_RW(dialogue_line_clause_NTM, 1);
			}
		} else if (Node__is(clause, DIALOGUE_SPEAKER_NT)) {
			if (Preform__parse_nt_against_word_range(dialogue_is_narration_NTM, CW, NULL, NULL))
				dl->narration = TRUE;
			else
				dl->speaker_text = CW;
		} else if (Node__is(clause, DIALOGUE_SPEECH_NT)) {
			dl->speech_text = CW;
		} else internal_error("damaged DIALOGUE_LINE_NT subtree");
	}

}
#line 31 "inform7/if-module/Chapter 6/Dialogue Lines.w"
;
	
{
#line 97 "inform7/if-module/Chapter 6/Dialogue Lines.w"
	int wn = Wordings__first_wn(dl->speech_text);
	if (wn >= 0) {
		int quote_marks = 0;
		inchar32_t *p = Lexer__word_text(wn);
		for (int i=0; p[i]; i++)
			if ((p[i] == '\'') &&
				((i<=1) || (p[i+1] == '\"') ||
					(Characters__is_whitespace(p[i+1])) || (Characters__is_whitespace(p[i-1]))))
				quote_marks++;
		if (quote_marks >= 2) dl->elaborated = TRUE;
	}
	if (dl->narration) dl->elaborated = FALSE;

}
#line 32 "inform7/if-module/Chapter 6/Dialogue Lines.w"
;
	
{
#line 131 "inform7/if-module/Chapter 6/Dialogue Lines.w"
	int dialogue_line_name_count = 0;
	for (parse_node *clause = PN->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		switch (Annotations__read_int(clause, dialogue_line_clause_ANNOT)) {
			case LINE_NAME_DLC:
				Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, CW, NULL, NULL);
				wording NW = GET_RW(dialogue_line_clause_NTM, 1);
				if (Preform__parse_nt_against_word_range(instance_NTM, NW, NULL, NULL)) {
					instance *I = most_recent_result_p;
					DialogueBeats__non_unique_instance_problem(I, K_dialogue_line);
				} else {
					dl->line_name = NW;
				}
				dialogue_line_name_count++;
				break;
		}
	}
	if (dialogue_line_name_count > 1)
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LineNamedTwice),
			"this dialogue line seems to be named more than once",
			"which is not allowed. It can be anonymous, but otherwise can only have "
			"one name.");

}
#line 33 "inform7/if-module/Chapter 6/Dialogue Lines.w"
;
	dl->as_node = DialogueNodes__add_to_current_beat(L, dl, NULL);
	
{
#line 189 "inform7/if-module/Chapter 6/Dialogue Lines.w"
	if (K_dialogue_line == NULL) internal_error("DialogueKit has not created K_dialogue_line");
	wording W = dl->line_name;
	if (Wordings__empty(W)) {
		TEMPORARY_TEXT(faux_name)
		WRITE_TO(faux_name, "line-%d", dl->allocation_id + 1);
		W = Feeds__feed_text(faux_name);
		DISCARD_TEXT(faux_name)
	}
	pcalc_prop *prop = Propositions__Abstract__to_create_something(K_dialogue_line, W);
	Assert__true(prop, CERTAIN_CE);
	dl->as_instance = Instances__latest();

}
#line 35 "inform7/if-module/Chapter 6/Dialogue Lines.w"
;
	return dl;
}

#line 59 "inform7/if-module/Chapter 6/Dialogue Lines.w"
int dialogue_is_narration_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 66 "inform7/if-module/Chapter 6/Dialogue Lines.w"
int dialogue_line_clause_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 158 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 0: *X = LINE_NAME_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 159 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 1: *X = MENTIONING_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 160 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 2: *X = IF_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 161 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 3: *X = UNLESS_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 162 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 4: *X = BEFORE_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 163 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 5: *X = AFTER_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 164 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 6: *X = TO_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 165 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 7: *X = NOW_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 166 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 8: *X = WITHOUT_SPEAKING_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 167 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 9: *X = STYLE_DLC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 170 "inform7/if-module/Chapter 6/Dialogue Lines.w"
void DialogueLines__write_dlc(OUTPUT_STREAM, int c) {
	switch(c) {
		case LINE_NAME_DLC:             WRITE("LINE_NAME"); break;
		case IF_DLC:                    WRITE("IF"); break;
		case UNLESS_DLC:                WRITE("UNLESS"); break;
		case BEFORE_DLC:                WRITE("BEFORE"); break;
		case AFTER_DLC:                 WRITE("AFTER"); break;
		case NOW_DLC:                   WRITE("NOW"); break;
		case TO_DLC:                    WRITE("TO"); break;
		case WITHOUT_SPEAKING_DLC:      WRITE("WITHOUT_SPEAKING"); break;
		case STYLE_DLC:                 WRITE("STYLE"); break;
		default:                        WRITE("?"); break;
	}
}

#line 209 "inform7/if-module/Chapter 6/Dialogue Lines.w"
void DialogueLines__decide_line_mentions(void) {
	dialogue_line *dl;
	LOOP_OVER(dl, dialogue_line) {
		current_sentence = dl->line_at;
		for (parse_node *clause = dl->line_at->down; clause; clause = clause->next) {
			if (Node__is(clause, DIALOGUE_CLAUSE_NT)) {
				wording CW = Node__get_text(clause);
				int c = Annotations__read_int(clause, dialogue_line_clause_ANNOT);
				switch (c) {
					case MENTIONING_DLC: {
						Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, CW, NULL, NULL);
						wording A = GET_RW(dialogue_line_clause_NTM, 1);
						Preform__parse_nt_against_word_range(np_articled_list_NTM, A, NULL, NULL);
						parse_node *AL = most_recent_result_p;
						DialogueBeats__parse_topic(dl->mentioning, AL, DIALOGUE_LINE_NT);
						break;
					}
					case WITHOUT_SPEAKING_DLC:
						dl->without_speaking = TRUE;
						break;
					case STYLE_DLC: {
						Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, CW, NULL, NULL);
						wording A = GET_RW(dialogue_line_clause_NTM, 1);
						if (Preform__parse_nt_against_word_range(s_value_uncached_NTM, A, NULL, NULL)) {
							parse_node *val = most_recent_result_p;
							if (Rvalues__is_CONSTANT_construction(val, CON_property)) {
								property *prn = Rvalues__to_property(val);
								if (Properties__is_either_or(prn)) {
									DialogueLines__apply_property(dl, prn);
									break;
								}
							}
							if ((Specifications__is_description(val)) || (Node__is(val, TEST_VALUE_NT))) {
								DialogueLines__apply_property_value(dl, val);
								break;
							}
						}
						dl->how_performed = PerformanceStyles__parse_style(A);
						break;
					}
				}
			}
		}
		if (dl->narration == FALSE) {
			
{
#line 298 "inform7/if-module/Chapter 6/Dialogue Lines.w"
	wording S = dl->speaker_text;
	if (Preform__parse_nt_against_word_range(speaker_description_NTM, S, NULL, NULL) == TRUE) {
		if (most_recent_result == TRUE) dl->speaker_is_player = TRUE;
		else {
			parse_node *desc = most_recent_result_p;
			kind *K = Specifications__to_kind(desc);
			if (Kinds__Behaviour__is_object(K)) {
				dl->speaker_description = desc;
			} else {
				LOG("Speaker parsed as $T\n", desc);
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, S);
				Problems__quote_kind(3, K);
				StandardProblems__handmade_problem(Task__syntax_tree(),
					_p_(PM_LineSpeakerNonObject));
				Problems__issue_problem_segment(
					"The dialogue line %1 is apparently spoken by '%2', but that "
					"seems to describe %3, not a person or some other object.");
				Problems__issue_problem_end();
			}
		}
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, S);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LineSpeakerUnknown));
		Problems__issue_problem_segment(
			"The dialogue line %1 is apparently spoken by '%2', but that "
			"isn't something I recognise as the name of a thing or person.");
		Problems__issue_problem_end();
	}

}
#line 253 "inform7/if-module/Chapter 6/Dialogue Lines.w"
;
			if (Wordings__nonempty(dl->interlocutor_text)) 
{
#line 330 "inform7/if-module/Chapter 6/Dialogue Lines.w"
	wording S = dl->interlocutor_text;
	if (Preform__parse_nt_against_word_range(speaker_description_NTM, S, NULL, NULL)) {
		if (most_recent_result == TRUE) dl->interlocutor_is_player = TRUE;
		else {
			parse_node *desc = most_recent_result_p;
			kind *K = Specifications__to_kind(desc);
			if (Kinds__Behaviour__is_object(K)) {
				dl->interlocutor_description = desc;
			} else {
				LOG("interlocutor parsed as $T\n", desc);
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, S);
				Problems__quote_kind(3, K);
				StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LineToNonObject));
				Problems__issue_problem_segment(
					"The dialogue line %1 is apparently spoken to '%2', but that "
					"seems to describe %3, not a person or some other object.");
				Problems__issue_problem_end();
			}
		}
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, S);
		StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_LineToUnknown));
		Problems__issue_problem_segment(
			"The dialogue line %1 is apparently spoken to '%2', but that "
			"isn't something I recognise as the name of a thing or person.");
		Problems__issue_problem_end();
	}

}
#line 254 "inform7/if-module/Chapter 6/Dialogue Lines.w"
;
		}
		if (dl->how_performed == NULL) dl->how_performed = PerformanceStyles__default();
		if ((dl->elaborated) && (P_elaborated)) {
			inference_subject *subj = Instances__as_subject(dl->as_instance);
			pcalc_prop *prop = AdjectivalPredicates__new_atom_on_x(
				EitherOrProperties__as_adjective(P_elaborated), FALSE);
			prop = Propositions__concatenate(
				Propositions__Abstract__prop_to_set_kind(K_dialogue_line), prop);
			Assert__true_about(prop, subj, LIKELY_CE);
		}
	}
}

#line 269 "inform7/if-module/Chapter 6/Dialogue Lines.w"
void DialogueLines__apply_property(dialogue_line *dl, property *prn) {
	inference_subject *subj = Instances__as_subject(dl->as_instance);
	pcalc_prop *prop = AdjectivalPredicates__new_atom_on_x(
		EitherOrProperties__as_adjective(prn), FALSE);
	prop = Propositions__concatenate(
		Propositions__Abstract__prop_to_set_kind(K_dialogue_line), prop);
	Assert__true_about(prop, subj, CERTAIN_CE);
}

#line 278 "inform7/if-module/Chapter 6/Dialogue Lines.w"
void DialogueLines__apply_property_value(dialogue_line *dl, parse_node *val) {
	inference_subject *subj = Instances__as_subject(dl->as_instance);
	pcalc_prop *prop = Descriptions__to_proposition(val);
	if (prop) {
		prop = Propositions__concatenate(
			Propositions__Abstract__prop_to_set_kind(K_dialogue_line), prop);
		Assert__true_about(prop, subj, CERTAIN_CE);
	}
}

#line 288 "inform7/if-module/Chapter 6/Dialogue Lines.w"
int speaker_description_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 292 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 0: *X = TRUE;*XP = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 293 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 1: *X = TRUE;*XP = NULL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 294 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 2: *X = FALSE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 295 "inform7/if-module/Chapter 6/Dialogue Lines.w"
		case 3: *X = NOT_APPLICABLE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 23 "inform7/if-module/Chapter 6/Dialogue Choices.w"
dialogue_choice *DialogueChoices__new(parse_node *PN) {
	int L = Annotations__read_int(PN, dialogue_level_ANNOT);
	if (L < 0) L = 0;
	int flow_control = FALSE;
	dialogue_choice *dc = CREATE(dialogue_choice);
	
{
#line 50 "inform7/if-module/Chapter 6/Dialogue Choices.w"
	dc->choice_at = PN;
	dc->choice_name = EMPTY_WORDING;
	dc->as_node = NULL;
	dc->selection = NULL;
	dc->selection_parameter = EMPTY_WORDING;
	dc->to_perform = NULL;
	dc->to_perform_expression = NULL;
	dc->selection_type = AGAIN_DSEL;
	dc->compilation_data = RTDialogueChoices__new(PN, dc);

}
#line 28 "inform7/if-module/Chapter 6/Dialogue Choices.w"
;
	
{
#line 61 "inform7/if-module/Chapter 6/Dialogue Choices.w"
	int failed_already = FALSE;
	for (parse_node *clause = PN->down; clause; clause = clause->next) {
		wording CW = Node__get_text(clause);
		if (Node__is(clause, DIALOGUE_CLAUSE_NT)) {
			if (Preform__parse_nt_against_word_range(dialogue_choice_clause_NTM, CW, NULL, NULL)) {
				Annotations__write_int(clause, dialogue_choice_clause_ANNOT, most_recent_result);
				if (most_recent_result == CHOICE_NAME_DCC) {
					wording NW = GET_RW(dialogue_choice_clause_NTM, 1);
					if (Preform__parse_nt_against_word_range(instance_NTM, NW, NULL, NULL)) {
						instance *I = most_recent_result_p;
						DialogueBeats__non_unique_instance_problem(I, K_dialogue_choice);
					} else {
						dc->choice_name = NW;
					}
				}
			}
		} else if (Node__is(clause, DIALOGUE_SELECTION_NT)) {
			dc->selection = clause;
			if (Preform__parse_nt_against_word_range(dialogue_selection_NTM, CW, NULL, NULL)) {
				dc->selection_type = most_recent_result;
				switch (dc->selection_type) {
					case INSTEAD_OF_DSEL:
					case AFTER_DSEL:
					case BEFORE_DSEL:
					case PERFORM_DSEL:
					case ENDING_DSEL:
					case ENDING_SAYING_DSEL:
					case ENDING_FINALLY_DSEL:
					case ENDING_FINALLY_SAYING_DSEL:
						dc->selection_parameter = GET_RW(dialogue_selection_NTM, 1);
						break;
				}
			} else {
				Problems__quote_source(1, current_sentence);
				Problems__quote_wording(2, CW);
				StandardProblems__handmade_problem(Task__syntax_tree(),
					_p_(PM_ChoiceSelectionUnknown));
				Problems__issue_problem_segment(
					"The dialogue choice offered by %1 is apparently '%2', but that "
					"isn't one of the possible ways to write a choice.");
				Problems__issue_problem_end();
				failed_already = TRUE;
			}
		} else internal_error("damaged DIALOGUE_CHOICE_NT subtree");
	}
	if (failed_already == FALSE) 
{
#line 109 "inform7/if-module/Chapter 6/Dialogue Choices.w"
	int left_arrow = FALSE, right_arrow = FALSE, dash = FALSE;
	switch (DialogueChoices__flow_direction(dc)) {
		case DIALOGUE_NOT_FLOWING: dash = TRUE; break;
		case DIALOGUE_FLOWING_LEFT: left_arrow = TRUE; break;
		case DIALOGUE_FLOWING_RIGHT: right_arrow = TRUE; break;
	}
	vocabulary_entry *symbol = Lexer__word(Wordings__first_wn(Node__get_text(PN)));
	if ((dash) && (symbol != DOUBLEDASH_V)) {
		Problems__quote_source(1, current_sentence);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ChoiceDashDashExpected));
		Problems__issue_problem_segment(
			"The dialogue choice offered by %1 should open with '--', "
			"since it offers a choice, rather than '->' or '<-' which "
			"relate to the flow of the script.");
		Problems__issue_problem_end();
	}
	if ((left_arrow) && (symbol != LEFTARROW_V)) {
		if ((symbol == DOUBLEDASH_V) && (PN->down) && (dc->selection == NULL)) {
			current_sentence = dc->choice_at;
			Problems__quote_source(1, current_sentence);
			StandardProblems__handmade_problem(Task__syntax_tree(), _p_(PM_ChoiceSelectionMissing));
			Problems__issue_problem_segment(
				"The dialogue choice offered by %1 doesn't say what the option actually is, "
				"which is allowed only if it is a simple '--' used as a divider. Here, it "
				"seems to have some bracketed annotations as well. That must be wrong.");
			Problems__issue_problem_end();
		} else {
			Problems__quote_source(1, current_sentence);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_ChoiceLeftArrowExpected));
			Problems__issue_problem_segment(
				"The dialogue choice offered by %1 should open with '<-', "
				"since it relates to backwards flow within the current beat, "
				"rather than '->' (forwards flow) or '--' (an option).");
			Problems__issue_problem_end();
		}
	}
	if ((right_arrow) && (symbol != RIGHTARROW_V)) {
		Problems__quote_source(1, current_sentence);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ChoiceRightArrowExpected));
		Problems__issue_problem_segment(
			"The dialogue choice offered by %1 should open with '->', "
			"since it relates to flow out of the current beat, "
			"rather than '<-' (backwards flow) or '--' (an option).");
		Problems__issue_problem_end();
	}
	if ((left_arrow) || (right_arrow)) flow_control = TRUE;

}
#line 106 "inform7/if-module/Chapter 6/Dialogue Choices.w"
;

}
#line 29 "inform7/if-module/Chapter 6/Dialogue Choices.w"
;
	
{
#line 257 "inform7/if-module/Chapter 6/Dialogue Choices.w"
	if (K_dialogue_choice == NULL) internal_error("DialogueKit has not created K_dialogue_choice");
	wording W = dc->choice_name;
	if (Wordings__empty(W)) {
		TEMPORARY_TEXT(faux_name)
		if (flow_control)
			WRITE_TO(faux_name, "flow-%d", dc->allocation_id + 1);
		else
			WRITE_TO(faux_name, "choice-%d", dc->allocation_id + 1);
		W = Feeds__feed_text(faux_name);
		DISCARD_TEXT(faux_name)
	}
	pcalc_prop *prop = Propositions__Abstract__to_create_something(K_dialogue_choice, W);
	Assert__true(prop, CERTAIN_CE);
	dc->as_instance = Instances__latest();

}
#line 30 "inform7/if-module/Chapter 6/Dialogue Choices.w"
;
	dc->as_node = DialogueNodes__add_to_current_beat(L, NULL, dc);
	return dc;
}

#line 48 "inform7/if-module/Chapter 6/Dialogue Choices.w"
int dialogue_choice_clause_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 171 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 0: *X = CHOICE_NAME_DCC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 172 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 1: *X = IF_DCC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 173 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 2: *X = UNLESS_DCC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 174 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 3: *X = PROPERTY_DCC;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 177 "inform7/if-module/Chapter 6/Dialogue Choices.w"
void DialogueChoices__write_dcc(OUTPUT_STREAM, int c) {
	switch(c) {
		case CHOICE_NAME_DCC:           WRITE("CHOICE_NAME"); break;
		case IF_DCC:                    WRITE("IF"); break;
		case UNLESS_DCC:                WRITE("UNLESS"); break;
		case PROPERTY_DCC:              WRITE("PROPERTY"); break;
		default:                        WRITE("?"); break;
	}
}

#line 214 "inform7/if-module/Chapter 6/Dialogue Choices.w"
int DialogueChoices__flow_direction(dialogue_choice *dc) {
	switch (dc->selection_type) {
		case AGAIN_DSEL:
			return DIALOGUE_FLOWING_LEFT;
		case PERFORM_DSEL:
		case STOP_DSEL:
		case ENDING_DSEL:
		case ENDING_SAYING_DSEL:
		case ENDING_FINALLY_DSEL:
		case ENDING_FINALLY_SAYING_DSEL:
		case ANOTHER_CHOICE_DSEL:
			return DIALOGUE_FLOWING_RIGHT;
	}
	return DIALOGUE_NOT_FLOWING;
}

#line 230 "inform7/if-module/Chapter 6/Dialogue Choices.w"
int dialogue_selection_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 232 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 0: *X = TEXTUAL_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 233 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 1: *X = ANOTHER_CHOICE_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 234 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 2: *X = STOP_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 235 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 3: *X = ENDING_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 236 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 4: *X = ENDING_FINALLY_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 237 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 5: *X = ENDING_SAYING_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 238 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 6: *X = ENDING_FINALLY_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 239 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 7: *X = ENDING_FINALLY_SAYING_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 240 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 8: *X = OTHERWISE_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 241 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 9: *X = INSTEAD_OF_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 242 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 10: *X = AFTER_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 243 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 11: *X = BEFORE_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 244 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 12: *X = PERFORM_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 245 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 13: *X = PERFORM_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 246 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 14: *X = CHOOSE_RANDOMLY_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 247 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 15: *X = SHUFFLE_THROUGH_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 248 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 16: *X = CYCLE_THROUGH_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 249 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 17: *X = STEP_THROUGH_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 250 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 18: *X = STEP_THROUGH_AND_STOP_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 251 "inform7/if-module/Chapter 6/Dialogue Choices.w"
		case 19: *X = OR_DSEL;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 278 "inform7/if-module/Chapter 6/Dialogue Choices.w"
void DialogueChoices__decide_choice_performs(void) {
	dialogue_choice *dc;
	LOOP_OVER(dc, dialogue_choice) {
		current_sentence = dc->choice_at;
		if ((dc->selection_type == CHOOSE_RANDOMLY_DSEL) ||
		    (dc->selection_type == SHUFFLE_THROUGH_DSEL) ||
		    (dc->selection_type == CYCLE_THROUGH_DSEL) ||
		    (dc->selection_type == STEP_THROUGH_DSEL) ||
		    (dc->selection_type == STEP_THROUGH_AND_STOP_DSEL) ||
		    (dc->selection_type == OR_DSEL)) {
			pcalc_prop *prop = AdjectivalPredicates__new_atom_on_x(
				EitherOrProperties__as_adjective(P_recurring), FALSE);
			prop = Propositions__concatenate(
				Propositions__Abstract__prop_to_set_kind(K_dialogue_choice), prop);
			inference_subject *subj = Instances__as_subject(dc->as_instance);
			Assert__true_about(prop, subj, CERTAIN_CE);
		}
		for (parse_node *clause = dc->choice_at->down; clause; clause = clause->next) {
			if (Node__is(clause, DIALOGUE_CLAUSE_NT)) {
				wording CW = Node__get_text(clause);
				int c = Annotations__read_int(clause, dialogue_choice_clause_ANNOT);
				switch (c) {
					case PROPERTY_DCC: {
						Preform__parse_nt_against_word_range(dialogue_choice_clause_NTM, CW, NULL, NULL);
						wording A = GET_RW(dialogue_choice_clause_NTM, 1);
						Preform__parse_nt_against_word_range(np_articled_list_NTM, A, NULL, NULL);
						parse_node *AL = most_recent_result_p;
						DialogueChoices__parse_property(dc, AL);
						break;
					}
				}
			}
		}
		if (dc->selection_type == PERFORM_DSEL) {
			dialogue_beat *db;
			LOOP_OVER(db, dialogue_beat)
				if (Wordings__match(dc->selection_parameter, db->beat_name))
					dc->to_perform = db;
			if (dc->to_perform == NULL) {
				if (Preform__parse_nt_against_word_range(s_value_NTM, dc->selection_parameter, NULL, NULL)) {
					parse_node *val = most_recent_result_p;
					if (Dash__check_value(val, K_dialogue_beat) == ALWAYS_MATCH)
						dc->to_perform_expression = val;
				} else {
					Problems__quote_source(1, current_sentence);
					Problems__quote_wording(2, dc->selection_parameter);
					StandardProblems__handmade_problem(Task__syntax_tree(),
						_p_(PM_ChoicePerformsUnknown));
					Problems__issue_problem_segment(
						"The dialogue choice offered by %1 asks to perform the beat '%2', "
						"but I don't recognise that as the name of any beat in the story.");
					Problems__issue_problem_end();
				}
			}
		}
		if ((dc->selection_type == OTHERWISE_DSEL) ||
			(DialogueChoices__flow_direction(dc) != DIALOGUE_NOT_FLOWING))
			DialogueChoices__apply_property(dc, P_recurring);
	}
}

#line 339 "inform7/if-module/Chapter 6/Dialogue Choices.w"
void DialogueChoices__parse_property(dialogue_choice *dc, parse_node *AL) {
	if (Node__is(AL, AND_NT)) {
		DialogueChoices__parse_property(dc, AL->down);
		DialogueChoices__parse_property(dc, AL->down->next);
	} else if (Node__is(AL, UNPARSED_NOUN_NT)) {
		wording A = Node__get_text(AL);
		if (Preform__parse_nt_against_word_range(s_value_uncached_NTM, A, NULL, NULL)) {
			parse_node *val = most_recent_result_p;
			if (Rvalues__is_CONSTANT_construction(val, CON_property)) {
				property *prn = Rvalues__to_property(val);
				if (Properties__is_either_or(prn)) {
					DialogueChoices__apply_property(dc, prn);
					return;
				}
			}
			if ((Specifications__is_description(val)) || (Node__is(val, TEST_VALUE_NT))) {
				DialogueChoices__apply_property_value(dc, val);
				return;
			}
			LOG("Unexpected prop: $T\n", val);
		} else {
			LOG("Unrecognised prop: '%W'\n", A);
		}
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, A);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_ChoiceMarkupUnknown));
		Problems__issue_problem_segment(
			"The dialogue choice %1 should apparently be '%2', but that "
			"isn't something I recognise as a property which a choice can have.");
		Problems__issue_problem_end();
	}
}

#line 374 "inform7/if-module/Chapter 6/Dialogue Choices.w"
void DialogueChoices__apply_property(dialogue_choice *dc, property *prn) {
	inference_subject *subj = Instances__as_subject(dc->as_instance);
	pcalc_prop *prop = AdjectivalPredicates__new_atom_on_x(
		EitherOrProperties__as_adjective(prn), FALSE);
	prop = Propositions__concatenate(
		Propositions__Abstract__prop_to_set_kind(K_dialogue_choice), prop);
	Assert__true_about(prop, subj, CERTAIN_CE);
}

#line 383 "inform7/if-module/Chapter 6/Dialogue Choices.w"
void DialogueChoices__apply_property_value(dialogue_choice *dc, parse_node *val) {
	inference_subject *subj = Instances__as_subject(dc->as_instance);
	pcalc_prop *prop = Descriptions__to_proposition(val);
	if (prop) {
		prop = Propositions__concatenate(
			Propositions__Abstract__prop_to_set_kind(K_dialogue_choice), prop);
		Assert__true_about(prop, subj, CERTAIN_CE);
	}
}

#line 29 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
dialogue_node *precursor_dialogue_nodes[MAX_DIALOGUE_NODE_NESTING];

#line 31 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
void DialogueNodes__clear_precursors(int from) {
	for (int i=from; i<MAX_DIALOGUE_NODE_NESTING; i++)
		precursor_dialogue_nodes[i] = NULL;
}

#line 55 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
dialogue_node *DialogueNodes__add_to_current_beat(int L, dialogue_line *dl, dialogue_choice *dc) {
	int w = 0; if (dl) w++; if (dc) w++;
	if (w != 1) internal_error("exactly one should be non-NULL");
	
{
#line 95 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
	if (dialogue_section_being_scanned == NULL) internal_error("node outside dialogue section");
	if (current_dialogue_beat == NULL) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_LineWithoutBeat),
			"this dialogue material seems to appear before any beat has begun",
			"which is not allowed - every line or choice has to be part of a 'beat', which "
			"has to be introduced with a bracketed paragraph looking like a stage "
			"direction in a play.");
		return NULL;
	}

}
#line 58 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
;
	
{
#line 106 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
	if (L >= MAX_DIALOGUE_NODE_NESTING) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_OvernestedLine),
			"this dialogue material is indented further than I can cope with",
			"and indeed further than any human reader could really make sense of.");
		return NULL;
	}
	if ((L > 0) && (precursor_dialogue_nodes[L-1] == NULL)) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_OrphanLine),
			"this dialogue material is indented too far",
			"and should either not be indented at all, or indented by just one tab "
			"stop from the material it is dependent on.");
		return NULL;
	}

}
#line 59 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
;
	dialogue_node *dn = CREATE(dialogue_node);
	
{
#line 68 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
	dn->if_line = dl;
	dn->if_choice = dc;
	dn->if_decision = NULL;
	dn->owning_beat = current_dialogue_beat;

	if (L > 0) dn->parent_node = precursor_dialogue_nodes[L-1];
	else dn->parent_node = NULL;
		dn->child_node = NULL;
	dn->next_node = NULL;

}
#line 61 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
;
	
{
#line 79 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
	if (current_dialogue_beat->root == NULL)
		current_dialogue_beat->root = dn;
	else if (precursor_dialogue_nodes[L])
		precursor_dialogue_nodes[L]->next_node = dn;
	else
		precursor_dialogue_nodes[L-1]->child_node = dn;

}
#line 62 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
;
	
{
#line 87 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
	precursor_dialogue_nodes[L] = dn;
	DialogueNodes__clear_precursors(L+1);

}
#line 63 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
;
	return dn;
}

#line 141 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
void DialogueNodes__find_decisions_in_beat(dialogue_beat *db) {
	DialogueNodes__find_decisions_in_beat_r(db, db->root, NULL);
	DialogueNodes__examine_decisions_in_beat_r(db, db->root, NULL);
}
void DialogueNodes__find_decisions_in_beat_r(dialogue_beat *db, dialogue_node *dn, dialogue_node *parent) {
	if (dn == NULL) return;
	for (dialogue_node *c = dn, *prev = NULL; c; prev = c, c = c->next_node) {
		if (c->if_choice) {
			dialogue_node *d = c;
			if (DialogueNodes__is_divider(c)) {
				if (c->child_node) {
					current_sentence = c->if_choice->choice_at;
					StandardProblems__sentence_problem(Task__syntax_tree(),
						_p_(PM_ChoiceDividerDependent),
						"this choice can't have dependent material",
						"that is, can't have lines or other choices indented below it.");
					c->child_node = NULL;
				}
			} else {
				while ((d) && (d->next_node) && (d->next_node->if_choice) &&
					(DialogueNodes__is_divider(d->next_node) == FALSE)) d = d->next_node;
			}
			dialogue_decision *dd = CREATE(dialogue_decision);
			dd->decision_type = BLANK_DDT;
			dd->as_node = CREATE(dialogue_node);
			dd->as_node->if_line = NULL;
			dd->as_node->if_choice = NULL;
			dd->as_node->if_decision = dd;
			dd->as_node->parent_node = parent;
			if (prev) prev->next_node = dd->as_node;
			else if (parent) parent->child_node = dd->as_node;
			else db->root = dd->as_node;
			dd->as_node->next_node = d->next_node; d->next_node = NULL;
			dd->as_node->child_node = c;
			for (dialogue_node *e = c; e; e = e->next_node)
				e->parent_node = dd->as_node;
			for (dialogue_node *e = c; e; e = e->next_node)
				DialogueNodes__find_decisions_in_beat_r(db, e->child_node, e);
			c = dd->as_node;
		} else {
			DialogueNodes__find_decisions_in_beat_r(db, c->child_node, c);
		}
	}
}

#line 186 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
int DialogueNodes__is_divider(dialogue_node *dn) {
	if ((dn) && (dn->if_choice) &&
		((dn->if_choice->selection_type == ANOTHER_CHOICE_DSEL) ||
			(dn->if_choice->selection_type == AGAIN_DSEL) ||
			(dn->if_choice->selection_type == STOP_DSEL) ||
			(dn->if_choice->selection_type == ENDING_DSEL) ||
			(dn->if_choice->selection_type == ENDING_SAYING_DSEL) ||
			(dn->if_choice->selection_type == ENDING_FINALLY_DSEL) ||
			(dn->if_choice->selection_type == ENDING_FINALLY_SAYING_DSEL) ||
			(dn->if_choice->selection_type == PERFORM_DSEL)))
		return TRUE;
	return FALSE;
}

#line 200 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
void DialogueNodes__examine_decisions_in_beat_r(dialogue_beat *db, dialogue_node *dn, dialogue_node *parent) {
	for (dialogue_node *c = dn, *prev = NULL; c; prev = c, c = c->next_node) {
		if (c->if_decision) {
			int t = -1;
			if (c->child_node) t = DialogueNodes__decision_type(c->child_node);
			if ((t == RANDOMISED_CONTROL_DDT) ||
				(t == SHUFFLE_CONTROL_DDT) ||
				(t == CYCLE_CONTROL_DDT) ||
				(t == STEP_CONTROL_DDT) ||
				(t == STEP_STOP_CONTROL_DDT))
				
{
#line 219 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
	for (dialogue_node *d = c->child_node->next_node; d; d = d->next_node)
		if (d->if_choice->selection_type != OR_DSEL) {
			current_sentence = d->if_choice->choice_at;
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(...),
				"this is a run of choices where all choices other than the"
				"first must be just '-- or'",
				"since it is a list of alternatives.");
		}
	c->if_decision->decision_type = t;

}
#line 210 "inform7/if-module/Chapter 6/Dialogue Nodes.w"

			else
				
{
#line 231 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
	int t = -1;
	dialogue_node *bad_otherwise = NULL, *mixed_choices = NULL;
	for (dialogue_node *d = c->child_node; d; d = d->next_node) {
		if (d->if_choice->selection_type == OTHERWISE_DSEL) {
			if (t != PARSED_COMMAND_DDT) bad_otherwise = d;
			if (d->next_node) bad_otherwise = d;
		} else {
			int ddt = DialogueNodes__decision_type(d);
			if (t == -1) t = ddt;
			else if (t != ddt) mixed_choices = d;
		}
	}
	if (bad_otherwise) {
		current_sentence = bad_otherwise->if_choice->choice_at;
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_ChoiceOtherwiseUnexpected),
			"this run of choices uses 'otherwise' unexpectedly",
			"since 'otherwise' can only be used as the last option, and "
			"only where the options are written in terms of actions.");
	}
	if (mixed_choices) {
		current_sentence = mixed_choices->if_choice->choice_at;
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_ChoicesMixed),
			"this run of choices mixes up the possible sorts of choice",
			"and should either all be action-dependent choices (perhaps "
			"finishing with an 'otherwise'), or else all textual choices.");
	}
	if ((c->child_node) && (c->child_node->if_choice->selection_type == ANOTHER_CHOICE_DSEL)) {
		if ((prev == NULL) || (prev->if_line) ||
			(c->next_node == NULL) || (c->next_node->if_line)) {
			current_sentence = c->child_node->if_choice->choice_at;
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_ChoiceBlankRedundant),
				"this use of '-> another choice' looks redundant",
				"occurring at the start or end of a set of options. "
				"'-> another choice' should be used only where there's "
				"a need to mark a division point between two sets "
				"of options running on from one to the other.");
		}
	}
	c->if_decision->decision_type = t;

}
#line 212 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
;
		}
		DialogueNodes__examine_decisions_in_beat_r(db, c->child_node, c);
	}
}

#line 276 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
void DialogueNodes__log_node_tree(dialogue_node *dn) {
	for (; dn; dn=dn->next_node) {
		DialogueNodes__log_node(dn); LOG("\n");
		if (dn->child_node) {
			LOG_INDENT;
			DialogueNodes__log_node_tree(dn->child_node);
			LOG_OUTDENT;
		}
	}
}

#line 287 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
void DialogueNodes__log_node(dialogue_node *dn) {
	if (dn == NULL) LOG("<null>");
	else if (dn->if_line) LOG("line %d %W", dn->if_line->allocation_id, Node__get_text(dn->if_line->line_at));
	else if (dn->if_choice) LOG("choice %d %W", dn->if_choice->allocation_id, Node__get_text(dn->if_choice->choice_at));
	else if (dn->if_decision) LOG("decision %d", dn->if_decision->allocation_id);
}

#line 294 "inform7/if-module/Chapter 6/Dialogue Nodes.w"
int DialogueNodes__decision_type(dialogue_node *dn) {
	if ((dn == NULL) || (dn->if_choice == NULL)) return -1;
	switch (dn->if_choice->selection_type) {
		case ANOTHER_CHOICE_DSEL: return PARSED_COMMAND_DDT;
		case TEXTUAL_DSEL: return TEXTUAL_DDT;
		case AGAIN_DSEL: return FLOW_CONTROL_DDT;
		case STOP_DSEL: return FLOW_CONTROL_DDT;
		case ENDING_DSEL: return FLOW_CONTROL_DDT;
		case ENDING_SAYING_DSEL: return FLOW_CONTROL_DDT;
		case ENDING_FINALLY_DSEL: return FLOW_CONTROL_DDT;
		case ENDING_FINALLY_SAYING_DSEL: return FLOW_CONTROL_DDT;
		case OTHERWISE_DSEL: return FLOW_CONTROL_DDT;
		case INSTEAD_OF_DSEL: return PARSED_COMMAND_DDT;
		case AFTER_DSEL: return PARSED_COMMAND_DDT;
		case BEFORE_DSEL: return PARSED_COMMAND_DDT;
		case PERFORM_DSEL: return FLOW_CONTROL_DDT;
		case CHOOSE_RANDOMLY_DSEL: return RANDOMISED_CONTROL_DDT;
		case SHUFFLE_THROUGH_DSEL: return SHUFFLE_CONTROL_DDT;
		case CYCLE_THROUGH_DSEL: return CYCLE_CONTROL_DDT;
		case STEP_THROUGH_DSEL: return STEP_CONTROL_DDT;
		case STEP_THROUGH_AND_STOP_DSEL: return STEP_STOP_CONTROL_DDT;
		case OR_DSEL: return RANDOMISED_CONTROL_DDT;
		default: internal_error("unimplemented DSEL");
	}
	return -1;
}

#line 13 "inform7/if-module/Chapter 6/Dialogue Relations.w"
void DialogueRelations__start(void) {
	METHOD_ADD(dialogue_bp_family, STOCK_BPF_MTID, DialogueRelations__stock);
	METHOD_ADD(dialogue_bp_family, TYPECHECK_BPF_MTID, DialogueRelations__typecheck);
	METHOD_ADD(dialogue_bp_family, ASSERT_BPF_MTID, DialogueRelations__assert);
	METHOD_ADD(dialogue_bp_family, DESCRIBE_FOR_INDEX_BPF_MTID,
		DialogueRelations__describe_for_index);
}

#line 21 "inform7/if-module/Chapter 6/Dialogue Relations.w"
void DialogueRelations__stock(bp_family *self, int n) {
	if (n == 1) {
		R_dialogue_containment =
			BinaryPredicates__make_pair(spatial_bp_family,
				BPTerms__new(KindSubjects__from_kind(K_dialogue_beat)),
				BPTerms__new(KindSubjects__from_kind(K_value)),
				TL_IS_9063, TL_IS_9064,
				NULL, Calculus__Schemas__new("DirectorTestContainment(*2,*1,*#2,*#1)"),
				PreformUtilities__wording(relation_names_NTM,
					DIALOGUE_CONTAINMENT_RELATION_NAME));
		BinaryPredicates__set_index_details(R_dialogue_containment, NULL, "dialogue line");
	}
}

#line 38 "inform7/if-module/Chapter 6/Dialogue Relations.w"
int DialogueRelations__typecheck(bp_family *self, binary_predicate *bp,
		pcalc_term *terms, kind **kinds_of_terms, kind **kinds_required, tc_problem_kit *tck) {
	if ((K_dialogue_beat) &&
		(Kinds__compatible(kinds_of_terms[1], K_dialogue_beat) == NEVER_MATCH)) {
		LOG("Term 0 is %u not %u\n", kinds_of_terms[1], K_dialogue_beat);
		TypecheckPropositions__issue_bp_typecheck_error(bp,
			kinds_of_terms[0], kinds_of_terms[1], tck);
		return NEVER_MATCH;
	}
	if (((K_dialogue_line) || (K_dialogue_choice)) &&
		(Kinds__compatible(kinds_of_terms[0], K_dialogue_line) == NEVER_MATCH) &&
		(Kinds__compatible(kinds_of_terms[0], K_dialogue_choice) == NEVER_MATCH)) {
		LOG("Term 0 is %u not %u\n", kinds_of_terms[0], kinds_required[0]);
		TypecheckPropositions__issue_bp_typecheck_error(bp,
			kinds_of_terms[0], kinds_of_terms[1], tck);
		return NEVER_MATCH;
	}
	return ALWAYS_MATCH;
}

#line 64 "inform7/if-module/Chapter 6/Dialogue Relations.w"
int DialogueRelations__assert(bp_family *self, binary_predicate *bp,
		inference_subject *infs0, parse_node *spec0,
		inference_subject *infs1, parse_node *spec1) {
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_AssertedDialogueContainment),
		"this asks to specify how dialogue is structured",
		"but that has to be done by writing a script in which the structure "
		"is implicit.");
	return TRUE;
}

#line 77 "inform7/if-module/Chapter 6/Dialogue Relations.w"
void DialogueRelations__describe_for_index(bp_family *self, OUTPUT_STREAM,
	binary_predicate *bp) {
	WRITE("dialogue");
}

#line 8 "inform7/if-module/Chapter 6/Performance Styles.w"
void PerformanceStyles__start(void) {
	PerformanceStyles__declare_annotations();
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(NEW_INSTANCE_NOTIFY_PLUG, PerformanceStyles__new_named_instance_notify);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, PerformanceStyles__new_base_kind_notify);
	PluginCalls__plug(COMPARE_CONSTANT_PLUG, PerformanceStyles__compare_CONSTANT);
#pragma clang diagnostic pop
}

#line 26 "inform7/if-module/Chapter 6/Performance Styles.w"
int PerformanceStyles__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"PERFORMANCE_STYLE_TY")) {
		K_performance_style = new_base; return TRUE;
	}
	return FALSE;
}

#line 36 "inform7/if-module/Chapter 6/Performance Styles.w"
int PerformanceStyles__new_named_instance_notify(instance *I) {
	if ((K_scene) && (Kinds__eq(Instances__to_kind(I), K_performance_style))) {
		PerformanceStyles__new(I);
		return TRUE;
	}
	return FALSE;
}

#line 45 "inform7/if-module/Chapter 6/Performance Styles.w"
parse_node *PerformanceStyles__rvalue_from_performance_style(performance_style *val) {
	CONV_FROM(performance_style, K_performance_style) }
performance_style *PerformanceStyles__rvalue_to_performance_style(parse_node *spec) {
	CONV_TO(performance_style) }

#line 50 "inform7/if-module/Chapter 6/Performance Styles.w"
int PerformanceStyles__compare_CONSTANT(parse_node *spec1, parse_node *spec2, int *rv) {
	kind *K = Node__get_kind_of_value(spec1);
	if (Kinds__eq(K, K_performance_style)) {
		if (PerformanceStyles__rvalue_to_performance_style(spec1) ==
			PerformanceStyles__rvalue_to_performance_style(spec2)) {
			*rv = TRUE;
		}
		*rv = FALSE;
		return TRUE;
	}
	return FALSE;
}

#line 71 "inform7/if-module/Chapter 6/Performance Styles.w"
MAKE_ANNOTATION_FUNCTIONS(constant_performance_style, performance_style)

#line 73 "inform7/if-module/Chapter 6/Performance Styles.w"
void PerformanceStyles__declare_annotations(void) {
	Annotations__declare_type(constant_performance_style_ANNOT,
		PerformanceStyles__write_constant_performance_style_ANNOT);
	Annotations__allow(CONSTANT_NT, constant_performance_style_ANNOT);
}
void PerformanceStyles__write_constant_performance_style_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_constant_performance_style(p))
		WRITE(" {performance_style: %I}", Node__get_constant_performance_style(p)->as_instance);
}

#line 91 "inform7/if-module/Chapter 6/Performance Styles.w"
wording PerformanceStyles__get_name(performance_style *ps) {
	return Instances__get_name(ps->as_instance, FALSE);
}

#line 98 "inform7/if-module/Chapter 6/Performance Styles.w"
performance_style *PS_spoken_normally = NULL;

#line 100 "inform7/if-module/Chapter 6/Performance Styles.w"
performance_style *PerformanceStyles__default(void) {
	return PS_spoken_normally;
}

#line 114 "inform7/if-module/Chapter 6/Performance Styles.w"
void PerformanceStyles__new(instance *I) {
	performance_style *ps = CREATE(performance_style);
	
{
#line 163 "inform7/if-module/Chapter 6/Performance Styles.w"
	ps->as_instance = I;
	ATTACH_FEATURE_DATA_TO_SUBJECT(performance_styles, I->as_subject, ps);
	wording W = Instances__get_name(I, FALSE);
	if (Preform__parse_nt_against_word_range(notable_performance_styles_NTM, W, NULL, NULL)) PS_spoken_normally = ps;

}
#line 116 "inform7/if-module/Chapter 6/Performance Styles.w"
;
	
{
#line 153 "inform7/if-module/Chapter 6/Performance Styles.w"
	ps->stem_of_name = EMPTY_WORDING;

}
#line 117 "inform7/if-module/Chapter 6/Performance Styles.w"
;
	wording N = Instances__get_name(I, FALSE);
	if (Preform__parse_nt_against_word_range(performance_style_name_convention_NTM, N, NULL, NULL)) {
		ps->stem_of_name = GET_RW(performance_style_name_convention_NTM, 1);
		if ((Preform__parse_nt_against_word_range(dialogue_line_clause_NTM, ps->stem_of_name, NULL, NULL)) && (most_recent_result != STYLE_DLC)) {
			Problems__quote_source(1, current_sentence);
			Problems__quote_wording(2, ps->stem_of_name);
			StandardProblems__handmade_problem(Task__syntax_tree(),
				_p_(PM_AmbiguousPerformanceStyle));
			Problems__issue_problem_segment(
				"The sentence %1 creates a performance style which would have "
				"to be used by marking a line as '(%2)', but that already has "
				"a meaning as a line annotation, so this would be ambiguous. "
				"Call it something else?");
			Problems__issue_problem_end();
		}
	} else {
		Problems__quote_source(1, current_sentence);
		Problems__quote_wording(2, N);
		StandardProblems__handmade_problem(Task__syntax_tree(),
			_p_(PM_NonspokenPerformanceStyle));
		Problems__issue_problem_segment(
			"The sentence %1 creates a performance style called '%2', "
			"but all performance style names have to begin with 'spoken' "
			"(for example, 'spoken quickly').");
		Problems__issue_problem_end();
	}
}

#line 146 "inform7/if-module/Chapter 6/Performance Styles.w"
int performance_style_name_convention_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 153 "inform7/if-module/Chapter 6/Performance Styles.w"
int notable_performance_styles_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 172 "inform7/if-module/Chapter 6/Performance Styles.w"
performance_style *PerformanceStyles__from_named_constant(instance *I) {
	if (K_performance_style == NULL) return NULL;
	kind *K = Instances__to_kind(I);
	if (Kinds__eq(K, K_performance_style))
		return FEATURE_DATA_ON_SUBJECT(performance_styles, I->as_subject);
	return NULL;
}

#line 188 "inform7/if-module/Chapter 6/Performance Styles.w"
performance_style *PerformanceStyles__parse_style(wording CW) {
	if (Preform__parse_nt_against_word_range(s_type_expression_uncached_NTM, CW, NULL, NULL)) {
		parse_node *desc = most_recent_result_p;
		kind *K = Specifications__to_kind(desc);
		if (Kinds__eq(K, K_performance_style)) {
			instance *I = Rvalues__to_instance(desc);
			if (I) {
				performance_style *ps = PerformanceStyles__from_named_constant(I);
				if (ps) return ps;
			}
		}
	}

	performance_style *ps;
	LOOP_OVER(ps, performance_style)
		if (Wordings__match(CW, ps->stem_of_name))
			return ps;

	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, CW);
	StandardProblems__handmade_problem(Task__syntax_tree(),
		_p_(PM_LineInUnknownPerformanceStyle));
	Problems__issue_problem_segment(
		"The dialogue line %1 is apparently spoken in the style '%2', but that "
		"doesn't seem to correspond to any style I know of.");
	if (Preform__parse_nt_against_word_range(action_pattern_NTM, CW, NULL, NULL)) {
		Problems__issue_problem_segment(
			" (I notice that this text looks like an action, though. Maybe "
			"you missed out the word 'before' or 'after' before the action, "
			"to say whether the line is delivered before or after it takes place?)");
	}
	Problems__issue_problem_end();
	return NULL;
}
