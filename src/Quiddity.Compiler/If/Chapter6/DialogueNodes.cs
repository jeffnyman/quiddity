// Ported from Inform 7, if module: Chapter 6/Dialogue Nodes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>dialogue_node</c>.</summary>
public sealed class DialogueNode : Allocated
{
    public DialogueLine? IfLine;
    public DialogueChoice? IfChoice;
    public DialogueDecision? IfDecision;
    public DialogueBeat? OwningBeat;
    public DialogueNode? ParentNode;
    public DialogueNode? ChildNode;
    public DialogueNode? NextNode;
}

/// <summary>Upstream's <c>dialogue_decision</c>.</summary>
public sealed class DialogueDecision : Allocated
{
    public int DecisionType;
    public DialogueNode? AsNode;
}

public sealed partial class IFModule
{
    public const int MaxDialogueNodeNesting = 25; // MAX_DIALOGUE_NODE_NESTING
    public const int BlankDdt = 1; // BLANK_DDT
    public const int TextualDdt = 2; // TEXTUAL_DDT
    public const int ParsedCommandDdt = 3; // PARSED_COMMAND_DDT
    public const int FlowControlDdt = 4; // FLOW_CONTROL_DDT
    public const int RandomisedControlDdt = 5; // RANDOMISED_CONTROL_DDT
    public const int ShuffleControlDdt = 6; // SHUFFLE_CONTROL_DDT
    public const int CycleControlDdt = 7; // CYCLE_CONTROL_DDT
    public const int StepControlDdt = 8; // STEP_CONTROL_DDT
    public const int StepStopControlDdt = 9; // STEP_STOP_CONTROL_DDT
    public const int NoDefinedDdtValues = 9; // NO_DEFINED_DDT_VALUES
    public const int DebuggingAspectClass = 1; // debugging_aspect_CLASS
    public const int TextStreamClass = 2; // text_stream_CLASS
    public const int MethodSetClass = 3; // method_set_CLASS
    public const int MethodClass = 4; // method_CLASS
    public const int LinkedListClass = 5; // linked_list_CLASS
    public const int LinkedListItemClass = 6; // linked_list_item_CLASS
    public const int DictionaryClass = 7; // dictionary_CLASS
    public const int DictEntryClass = 8; // dict_entry_CLASS
    public const int HeterogeneousTreeClass = 9; // heterogeneous_tree_CLASS
    public const int TreeNodeClass = 10; // tree_node_CLASS
    public const int TreeTypeClass = 11; // tree_type_CLASS
    public const int TreeNodeTypeClass = 12; // tree_node_type_CLASS
    public const int CommandLineSubcommandClass = 13; // command_line_subcommand_CLASS
    public const int CommandLineSwitchClass = 14; // command_line_switch_CLASS
    public const int PathnameClass = 15; // pathname_CLASS
    public const int FilenameClass = 16; // filename_CLASS
    public const int ScanDirectoryClass = 17; // scan_directory_CLASS
    public const int StopwatchTimerClass = 18; // stopwatch_timer_CLASS
    public const int StringStorageAreaClass = 19; // string_storage_area_CLASS
    public const int TextualTableClass = 20; // textual_table_CLASS
    public const int TextualTableRowClass = 21; // textual_table_row_CLASS
    public const int PreprocessorErrorClass = 22; // preprocessor_error_CLASS
    public const int PreprocessorVariableClass = 23; // preprocessor_variable_CLASS
    public const int PreprocessorVariableSetClass = 24; // preprocessor_variable_set_CLASS
    public const int PreprocessorMacroClass = 25; // preprocessor_macro_CLASS
    public const int PreprocessorMacroParameterClass = 26; // preprocessor_macro_parameter_CLASS
    public const int MatchTrieClass = 27; // match_trie_CLASS
    public const int MatchAvinueClass = 28; // match_avinue_CLASS
    public const int FiniteStateMachineClass = 29; // finite_state_machine_CLASS
    public const int FsmStateClass = 30; // fsm_state_CLASS
    public const int FsmTransitionClass = 31; // fsm_transition_CLASS
    public const int JsonValueClass = 32; // JSON_value_CLASS
    public const int JsonRequirementClass = 33; // JSON_requirement_CLASS
    public const int JsonSingleRequirementClass = 34; // JSON_single_requirement_CLASS
    public const int JsonTypeClass = 35; // JSON_type_CLASS
    public const int JsonPairRequirementClass = 36; // JSON_pair_requirement_CLASS
    public const int HtmlFileStateClass = 37; // HTML_file_state_CLASS
    public const int HtmlTagClass = 38; // HTML_tag_CLASS
    public const int MarkdownItemClass = 39; // markdown_item_CLASS
    public const int MdLinksDictionaryClass = 40; // md_links_dictionary_CLASS
    public const int MdLinkDictionaryEntryClass = 41; // md_link_dictionary_entry_CLASS
    public const int MdDocStateClass = 42; // md_doc_state_CLASS
    public const int MdEmphasisDelimiterClass = 43; // md_emphasis_delimiter_CLASS
    public const int MarkdownVariationClass = 44; // markdown_variation_CLASS
    public const int MarkdownFeatureClass = 45; // markdown_feature_CLASS
    public const int IfmExampleClass = 46; // IFM_example_CLASS
    public const int EbookClass = 47; // ebook_CLASS
    public const int EbookDatumClass = 48; // ebook_datum_CLASS
    public const int EbookVolumeClass = 49; // ebook_volume_CLASS
    public const int EbookChapterClass = 50; // ebook_chapter_CLASS
    public const int EbookPageClass = 51; // ebook_page_CLASS
    public const int EbookMarkClass = 52; // ebook_mark_CLASS
    public const int EbookImageClass = 53; // ebook_image_CLASS
    public const int SemanticVersionNumberHolderClass = 54; // semantic_version_number_holder_CLASS
    public const int SemverRangeClass = 55; // semver_range_CLASS
    public const int OpenSourceLicenceClass = 56; // open_source_licence_CLASS
    public const int WclDeclarationClass = 57; // wcl_declaration_CLASS
    public const int WclErrorClass = 58; // wcl_error_CLASS
    public const int WclScannerClass = 59; // wcl_scanner_CLASS
    public const int LsColonyClass = 60; // ls_colony_CLASS
    public const int LsColonyMemberClass = 61; // ls_colony_member_CLASS
    public const int ColonyReaderStateClass = 62; // colony_reader_state_CLASS
    public const int BreadcrumbRequestClass = 63; // breadcrumb_request_CLASS
    public const int LsWebClass = 64; // ls_web_CLASS
    public const int LsChapterClass = 65; // ls_chapter_CLASS
    public const int LsSectionClass = 66; // ls_section_CLASS
    public const int WebBibliographicDatumClass = 67; // web_bibliographic_datum_CLASS
    public const int WebContentsStateClass = 68; // web_contents_state_CLASS
    public const int SfwReaderStateClass = 69; // sfw_reader_state_CLASS
    public const int LsModuleClass = 70; // ls_module_CLASS
    public const int ModuleSearchClass = 71; // module_search_CLASS
    public const int LsConventionsClass = 72; // ls_conventions_CLASS
    public const int LsUnitClass = 73; // ls_unit_CLASS
    public const int LsLineClass = 74; // ls_line_CLASS
    public const int LsParagraphClass = 75; // ls_paragraph_CLASS
    public const int LsChunkClass = 76; // ls_chunk_CLASS
    public const int LsFootnoteClass = 77; // ls_footnote_CLASS
    public const int LiterateSourceTaggingClass = 78; // literate_source_tagging_CLASS
    public const int LsClassClass = 79; // ls_class_CLASS
    public const int LsClassParsingClass = 80; // ls_class_parsing_CLASS
    public const int LsClassifierClass = 81; // ls_classifier_CLASS
    public const int LsNotationRuleClass = 82; // ls_notation_rule_CLASS
    public const int LsClassifierContextClass = 83; // ls_classifier_context_CLASS
    public const int LsNotationRuleConditionClass = 84; // ls_notation_rule_condition_CLASS
    public const int LsNotationRulePatternClass = 85; // ls_notation_rule_pattern_CLASS
    public const int LsSrtokenClass = 86; // ls_srtoken_CLASS
    public const int LsNotationRuleOutcomeClass = 87; // ls_notation_rule_outcome_CLASS
    public const int LsErrorClass = 88; // ls_error_CLASS
    public const int LsNotationClass = 89; // ls_notation_CLASS
    public const int NotationRewritingMachineClass = 90; // notation_rewriting_machine_CLASS
    public const int NotationRewriterClass = 91; // notation_rewriter_CLASS
    public const int LsHolonClass = 92; // ls_holon_CLASS
    public const int LsHolonNamespaceClass = 93; // ls_holon_namespace_CLASS
    public const int HolonUsageClass = 94; // holon_usage_CLASS
    public const int LsHolonScannerClass = 95; // ls_holon_scanner_CLASS
    public const int LsCodeExcerptClass = 96; // ls_code_excerpt_CLASS
    public const int HolonSpliceClass = 97; // holon_splice_CLASS
    public const int LsIndexMarkClass = 98; // ls_index_mark_CLASS
    public const int LsIndexClass = 99; // ls_index_CLASS
    public const int LsIndexLemmaClass = 100; // ls_index_lemma_CLASS
    public const int ProgrammingLanguageClass = 101; // programming_language_CLASS
    public const int LanguageReaderStateClass = 102; // language_reader_state_CLASS
    public const int ColouringLanguageBlockClass = 103; // colouring_language_block_CLASS
    public const int ColouringRuleClass = 104; // colouring_rule_CLASS
    public const int ReservedWordClass = 105; // reserved_word_CLASS
    public const int PlRegexpSetClass = 106; // pl_regexp_set_CLASS
    public const int LsWebAnalysisClass = 107; // ls_web_analysis_CLASS
    public const int LsParagraphAnalysisClass = 108; // ls_paragraph_analysis_CLASS
    public const int LsLineAnalysisClass = 109; // ls_line_analysis_CLASS
    public const int HashTableEntryUsageClass = 110; // hash_table_entry_usage_CLASS
    public const int EnumerationSetClass = 111; // enumeration_set_CLASS
    public const int LanguageTypeClass = 112; // language_type_CLASS
    public const int StructureElementClass = 113; // structure_element_CLASS
    public const int LanguageFunctionClass = 114; // language_function_CLASS
    public const int HashTableClass = 115; // hash_table_CLASS
    public const int HashTableEntryClass = 116; // hash_table_entry_CLASS
    public const int CustomColourClass = 117; // custom_colour_CLASS
    public const int PreformNonterminalClass = 118; // preform_nonterminal_CLASS
    public const int NonterminalVariableClass = 119; // nonterminal_variable_CLASS
    public const int TextLiteralClass = 120; // text_literal_CLASS
    public const int TangleTargetClass = 121; // tangle_target_CLASS
    public const int TangleDocketClass = 122; // tangle_docket_CLASS
    public const int TangleExternalFileClass = 123; // tangle_external_file_CLASS
    public const int DefinedConstantClass = 124; // defined_constant_CLASS
    public const int LsWebWeavingDetailsClass = 125; // ls_web_weaving_details_CLASS
    public const int LsChapterWeavingDetailsClass = 126; // ls_chapter_weaving_details_CLASS
    public const int LsSectionWeavingDetailsClass = 127; // ls_section_weaving_details_CLASS
    public const int WeaveReportingClass = 128; // weave_reporting_CLASS
    public const int WeaveCopyRecordClass = 129; // weave_copy_record_CLASS
    public const int WeaveOrderClass = 130; // weave_order_CLASS
    public const int LsPatternClass = 131; // ls_pattern_CLASS
    public const int LsPatternPairClass = 132; // ls_pattern_pair_CLASS
    public const int WeavePluginClass = 133; // weave_plugin_CLASS
    public const int ColourSchemeClass = 134; // colour_scheme_CLASS
    public const int AssetRuleClass = 135; // asset_rule_CLASS
    public const int CssFileTransformationClass = 136; // css_file_transformation_CLASS
    public const int CollaterStateClass = 137; // collater_state_CLASS
    public const int WeaverStateClass = 138; // weaver_state_CLASS
    public const int WeaveDocumentNodeClass = 139; // weave_document_node_CLASS
    public const int WeaveHeadNodeClass = 140; // weave_head_node_CLASS
    public const int WeaveBodyNodeClass = 141; // weave_body_node_CLASS
    public const int WeaveTailNodeClass = 142; // weave_tail_node_CLASS
    public const int WeaveChapterHeaderNodeClass = 143; // weave_chapter_header_node_CLASS
    public const int WeaveChapterFooterNodeClass = 144; // weave_chapter_footer_node_CLASS
    public const int WeaveSectionHeaderNodeClass = 145; // weave_section_header_node_CLASS
    public const int WeaveSectionFooterNodeClass = 146; // weave_section_footer_node_CLASS
    public const int WeaveSectionPurposeNodeClass = 147; // weave_section_purpose_node_CLASS
    public const int WeaveSubheadingNodeClass = 148; // weave_subheading_node_CLASS
    public const int WeaveSubsubheadingNodeClass = 149; // weave_subsubheading_node_CLASS
    public const int WeaveBarNodeClass = 150; // weave_bar_node_CLASS
    public const int WeavePagebreakNodeClass = 151; // weave_pagebreak_node_CLASS
    public const int WeaveLinebreakNodeClass = 152; // weave_linebreak_node_CLASS
    public const int WeaveParagraphHeadingNodeClass = 153; // weave_paragraph_heading_node_CLASS
    public const int WeaveEndnoteNodeClass = 154; // weave_endnote_node_CLASS
    public const int WeaveFigureNodeClass = 155; // weave_figure_node_CLASS
    public const int WeaveExtractNodeClass = 156; // weave_extract_node_CLASS
    public const int WeaveAudioNodeClass = 157; // weave_audio_node_CLASS
    public const int WeaveVideoNodeClass = 158; // weave_video_node_CLASS
    public const int WeaveDownloadNodeClass = 159; // weave_download_node_CLASS
    public const int WeaveMaterialNodeClass = 160; // weave_material_node_CLASS
    public const int WeaveEmbedNodeClass = 161; // weave_embed_node_CLASS
    public const int WeaveHolonUsageNodeClass = 162; // weave_holon_usage_node_CLASS
    public const int WeaveTanglerCommandNodeClass = 163; // weave_tangler_command_node_CLASS
    public const int WeaveHolonDeclarationNodeClass = 164; // weave_holon_declaration_node_CLASS
    public const int WeaveVskipNodeClass = 165; // weave_vskip_node_CLASS
    public const int WeaveChapterNodeClass = 166; // weave_chapter_node_CLASS
    public const int WeaveSectionNodeClass = 167; // weave_section_node_CLASS
    public const int WeaveCodeLineNodeClass = 168; // weave_code_line_node_CLASS
    public const int WeaveFunctionUsageNodeClass = 169; // weave_function_usage_node_CLASS
    public const int WeaveCommentaryNodeClass = 170; // weave_commentary_node_CLASS
    public const int WeaveCarouselSlideNodeClass = 171; // weave_carousel_slide_node_CLASS
    public const int WeaveTocNodeClass = 172; // weave_toc_node_CLASS
    public const int WeaveTocLineNodeClass = 173; // weave_toc_line_node_CLASS
    public const int WeaveChapterTitlePageNodeClass = 174; // weave_chapter_title_page_node_CLASS
    public const int WeaveDefnNodeClass = 175; // weave_defn_node_CLASS
    public const int WeaveInlineNodeClass = 176; // weave_inline_node_CLASS
    public const int WeaveLocaleNodeClass = 177; // weave_locale_node_CLASS
    public const int WeaveSourceCodeNodeClass = 178; // weave_source_code_node_CLASS
    public const int WeaveCommentInHolonNodeClass = 179; // weave_comment_in_holon_node_CLASS
    public const int WeaveUrlNodeClass = 180; // weave_url_node_CLASS
    public const int WeaveFootnoteCueNodeClass = 181; // weave_footnote_cue_node_CLASS
    public const int WeaveBeginFootnoteTextNodeClass = 182; // weave_begin_footnote_text_node_CLASS
    public const int WeaveDisplayLineNodeClass = 183; // weave_display_line_node_CLASS
    public const int WeaveFunctionDefnNodeClass = 184; // weave_function_defn_node_CLASS
    public const int WeaveItemNodeClass = 185; // weave_item_node_CLASS
    public const int WeaveGrammarIndexNodeClass = 186; // weave_grammar_index_node_CLASS
    public const int WeaveMathsNodeClass = 187; // weave_maths_node_CLASS
    public const int WeaveMarkdownNodeClass = 188; // weave_markdown_node_CLASS
    public const int WeaveVerbatimNodeClass = 189; // weave_verbatim_node_CLASS
    public const int WeaveIndexMarkerNodeClass = 190; // weave_index_marker_node_CLASS
    public const int WeaveFormatClass = 191; // weave_format_CLASS
    public const int PlainTextRenderStateClass = 192; // PlainText_render_state_CLASS
    public const int TeXRenderStateClass = 193; // TeX_render_state_CLASS
    public const int HtmlRenderStateClass = 194; // HTML_render_state_CLASS
    public const int DebuggingRenderStateClass = 195; // debugging_render_state_CLASS
    public const int TexResultsClass = 196; // tex_results_CLASS
    public const int MakefileSpecificsClass = 197; // makefile_specifics_CLASS
    public const int InwebReferenceDataClass = 198; // inweb_reference_data_CLASS
    public const int WritemeAssetClass = 199; // writeme_asset_CLASS
    public const int BuildFileDataClass = 200; // build_file_data_CLASS
    public const int VocabularyEntryClass = 201; // vocabulary_entry_CLASS
    public const int SourceFileClass = 202; // source_file_CLASS
    public const int NonterminalClass = 203; // nonterminal_CLASS
    public const int ProductionListClass = 204; // production_list_CLASS
    public const int ProductionClass = 205; // production_CLASS
    public const int PtokenClass = 206; // ptoken_CLASS
    public const int ParseNodeTreeClass = 207; // parse_node_tree_CLASS
    public const int ParseNodeClass = 208; // parse_node_CLASS
    public const int ParseNodeAnnotationTypeClass = 209; // parse_node_annotation_type_CLASS
    public const int ParseNodeAnnotationClass = 210; // parse_node_annotation_CLASS
    public const int DocumentationRefClass = 211; // documentation_ref_CLASS
    public const int LocalisationDictionaryClass = 212; // localisation_dictionary_CLASS
    public const int InterArchitectureClass = 213; // inter_architecture_CLASS
    public const int TargetVmClass = 214; // target_vm_CLASS
    public const int CompatibilitySpecificationClass = 215; // compatibility_specification_CLASS
    public const int CompilerFeatureClass = 216; // compiler_feature_CLASS
    public const int PluralDictionaryEntryClass = 217; // plural_dictionary_entry_CLASS
    public const int LexicalClusterClass = 218; // lexical_cluster_CLASS
    public const int IndividualFormClass = 219; // individual_form_CLASS
    public const int VerbConjugationClass = 220; // verb_conjugation_CLASS
    public const int ExcerptMeaningClass = 221; // excerpt_meaning_CLASS
    public const int GrammaticalCategoryClass = 222; // grammatical_category_CLASS
    public const int LinguisticStockItemClass = 223; // linguistic_stock_item_CLASS
    public const int GrammaticalUsageClass = 224; // grammatical_usage_CLASS
    public const int SmallWordSetClass = 225; // small_word_set_CLASS
    public const int AdjectiveClass = 226; // adjective_CLASS
    public const int ArticleClass = 227; // article_CLASS
    public const int ArticleUsageClass = 228; // article_usage_CLASS
    public const int QuantifierClass = 229; // quantifier_CLASS
    public const int DeterminerClass = 230; // determiner_CLASS
    public const int NounClass = 231; // noun_CLASS
    public const int NounUsageClass = 232; // noun_usage_CLASS
    public const int PronounClass = 233; // pronoun_CLASS
    public const int PronounUsageClass = 234; // pronoun_usage_CLASS
    public const int VerbClass = 235; // verb_CLASS
    public const int VerbFormClass = 236; // verb_form_CLASS
    public const int VerbSenseClass = 237; // verb_sense_CLASS
    public const int VerbMeaningClass = 238; // verb_meaning_CLASS
    public const int SpecialMeaningHolderClass = 239; // special_meaning_holder_CLASS
    public const int VerbUsageClass = 240; // verb_usage_CLASS
    public const int VerbUsageTierClass = 241; // verb_usage_tier_CLASS
    public const int PrepositionClass = 242; // preposition_CLASS
    public const int TimePeriodClass = 243; // time_period_CLASS
    public const int KindClass = 244; // kind_CLASS
    public const int KindVariableDeclarationClass = 245; // kind_variable_declaration_CLASS
    public const int DimensionalRuleClass = 246; // dimensional_rule_CLASS
    public const int UnitSequenceClass = 247; // unit_sequence_CLASS
    public const int AdditionalPropertySetClass = 248; // additional_property_set_CLASS
    public const int AdditionalPropertyClass = 249; // additional_property_CLASS
    public const int KindMacroDefinitionClass = 250; // kind_macro_definition_CLASS
    public const int KindTemplateDefinitionClass = 251; // kind_template_definition_CLASS
    public const int StarInventionClass = 252; // star_invention_CLASS
    public const int KindConstructorClass = 253; // kind_constructor_CLASS
    public const int KindConstructorCastingRuleClass = 254; // kind_constructor_casting_rule_CLASS
    public const int KindConstructorInstanceRuleClass = 255; // kind_constructor_instance_rule_CLASS
    public const int KindConstructorComparisonSchemaClass = 256; // kind_constructor_comparison_schema_CLASS
    public const int KindConstructorInstanceClass = 257; // kind_constructor_instance_CLASS
    public const int ArithmeticSchemaClass = 258; // arithmetic_schema_CLASS
    public const int UnaryPredicateClass = 259; // unary_predicate_CLASS
    public const int UpFamilyClass = 260; // up_family_CLASS
    public const int BpFamilyClass = 261; // bp_family_CLASS
    public const int BinaryPredicateClass = 262; // binary_predicate_CLASS
    public const int I6SchemaClass = 263; // i6_schema_CLASS
    public const int PcalcTermClass = 264; // pcalc_term_CLASS
    public const int PcalcFuncClass = 265; // pcalc_func_CLASS
    public const int PcalcPropClass = 266; // pcalc_prop_CLASS
    public const int InterTreeClass = 267; // inter_tree_CLASS
    public const int InterErrorStashClass = 268; // inter_error_stash_CLASS
    public const int InterTreeNodeClass = 269; // inter_tree_node_CLASS
    public const int InterWarehouseClass = 270; // inter_warehouse_CLASS
    public const int InterWarehouseRoomClass = 271; // inter_warehouse_room_CLASS
    public const int InterPackageClass = 272; // inter_package_CLASS
    public const int InterNodeListClass = 273; // inter_node_list_CLASS
    public const int InterNodeArrayClass = 274; // inter_node_array_CLASS
    public const int InterSymbolsTableClass = 275; // inter_symbols_table_CLASS
    public const int InterSymbolClass = 276; // inter_symbol_CLASS
    public const int InterAnnotationFormClass = 277; // inter_annotation_form_CLASS
    public const int InterAnnotationClass = 278; // inter_annotation_CLASS
    public const int InterConstructClass = 279; // inter_construct_CLASS
    public const int InterErrorMessageClass = 280; // inter_error_message_CLASS
    public const int InbuildGenreClass = 281; // inbuild_genre_CLASS
    public const int InbuildWorkClass = 282; // inbuild_work_CLASS
    public const int InbuildEditionClass = 283; // inbuild_edition_CLASS
    public const int InbuildCopyClass = 284; // inbuild_copy_CLASS
    public const int CopyErrorClass = 285; // copy_error_CLASS
    public const int InbuildRequirementClass = 286; // inbuild_requirement_CLASS
    public const int InbuildNestClass = 287; // inbuild_nest_CLASS
    public const int InbuildSearchResultClass = 288; // inbuild_search_result_CLASS
    public const int InbuildRegistryClass = 289; // inbuild_registry_CLASS
    public const int InbuildLicenceClass = 290; // inbuild_licence_CLASS
    public const int BuildVertexClass = 291; // build_vertex_CLASS
    public const int BuildMethodologyClass = 292; // build_methodology_CLASS
    public const int BuildScriptClass = 293; // build_script_CLASS
    public const int BuildSkillClass = 294; // build_skill_CLASS
    public const int BuildStepClass = 295; // build_step_CLASS
    public const int InformExtensionClass = 296; // inform_extension_CLASS
    public const int InformKitClass = 297; // inform_kit_CLASS
    public const int InformKitItttClass = 298; // inform_kit_ittt_CLASS
    public const int ElementActivationClass = 299; // element_activation_CLASS
    public const int KitConfigurationClass = 300; // kit_configuration_CLASS
    public const int InformLanguageClass = 301; // inform_language_CLASS
    public const int InformPipelineClass = 302; // inform_pipeline_CLASS
    public const int InformProjectClass = 303; // inform_project_CLASS
    public const int KitDependencyClass = 304; // kit_dependency_CLASS
    public const int InformTemplateClass = 305; // inform_template_CLASS
    public const int HeadingTreeClass = 306; // heading_tree_CLASS
    public const int HeadingClass = 307; // heading_CLASS
    public const int ControlStructurePhraseClass = 308; // control_structure_phrase_CLASS
    public const int ExtensionsKeyItemClass = 309; // extensions_key_item_CLASS
    public const int CompiledDocumentationClass = 310; // compiled_documentation_CLASS
    public const int CdSourceFileClass = 311; // cd_source_file_CLASS
    public const int CdVolumeClass = 312; // cd_volume_CLASS
    public const int CdPagesetClass = 313; // cd_pageset_CLASS
    public const int CdLayoutErrorClass = 314; // cd_layout_error_CLASS
    public const int CdImageClass = 315; // cd_image_CLASS
    public const int SatelliteTestCaseClass = 316; // satellite_test_case_CLASS
    public const int CdManifestItemClass = 317; // cd_manifest_item_CLASS
    public const int IndexingCategoryClass = 318; // indexing_category_CLASS
    public const int IndexLemmaClass = 319; // index_lemma_CLASS
    public const int IndexReferenceClass = 320; // index_reference_CLASS
    public const int IndexCrossReferenceClass = 321; // index_cross_reference_CLASS
    public const int IndexMarkupNotationClass = 322; // index_markup_notation_CLASS
    public const int ExampleIndexDataClass = 323; // example_index_data_CLASS
    public const int CompileTaskDataClass = 324; // compile_task_data_CLASS
    public const int CompilationSubtaskClass = 325; // compilation_subtask_CLASS
    public const int InternalTestCaseClass = 326; // internal_test_case_CLASS
    public const int InternalTestClass = 327; // internal_test_CLASS
    public const int UseOptionClass = 328; // use_option_CLASS
    public const int TargetPragmaSettingClass = 329; // target_pragma_setting_CLASS
    public const int I6MemorySettingClass = 330; // i6_memory_setting_CLASS
    public const int ParsedUseOptionSettingClass = 331; // parsed_use_option_setting_CLASS
    public const int ByFunctionBpDataClass = 332; // by_function_bp_data_CLASS
    public const int EquivalenceBpDataClass = 333; // equivalence_bp_data_CLASS
    public const int SourceTextInterventionClass = 334; // source_text_intervention_CLASS
    public const int GeneralisationClass = 335; // generalisation_CLASS
    public const int ApplicationClass = 336; // application_CLASS
    public const int ImplicationClass = 337; // implication_CLASS
    public const int ImperativeDefnClass = 338; // imperative_defn_CLASS
    public const int IdBodyClass = 339; // id_body_CLASS
    public const int ImperativeDefnFamilyClass = 340; // imperative_defn_family_CLASS
    public const int DefinitionClass = 341; // definition_CLASS
    public const int ToFamilyDataClass = 342; // to_family_data_CLASS
    public const int ConstantPhraseClass = 343; // constant_phrase_CLASS
    public const int PhraseOptionClass = 344; // phrase_option_CLASS
    public const int RuleFamilyDataClass = 345; // rule_family_data_CLASS
    public const int ActivityListClass = 346; // activity_list_CLASS
    public const int RuleClass = 347; // rule_CLASS
    public const int ApplicabilityConstraintClass = 348; // applicability_constraint_CLASS
    public const int BookingClass = 349; // booking_CLASS
    public const int BookingListClass = 350; // booking_list_CLASS
    public const int RulebookClass = 351; // rulebook_CLASS
    public const int RulebookOutcomeClass = 352; // rulebook_outcome_CLASS
    public const int NamedRulebookOutcomeClass = 353; // named_rulebook_outcome_CLASS
    public const int ActivityClass = 354; // activity_CLASS
    public const int SharedVariableClass = 355; // shared_variable_CLASS
    public const int SharedVariableSetClass = 356; // shared_variable_set_CLASS
    public const int SharedVariableAccessListClass = 357; // shared_variable_access_list_CLASS
    public const int TableColumnClass = 358; // table_column_CLASS
    public const int TableClass = 359; // table_CLASS
    public const int TableContributionClass = 360; // table_contribution_CLASS
    public const int EquationClass = 361; // equation_CLASS
    public const int EquationSymbolClass = 362; // equation_symbol_CLASS
    public const int EquationNodeClass = 363; // equation_node_CLASS
    public const int ExplicitBpDataClass = 364; // explicit_bp_data_CLASS
    public const int AdjectiveMeaningClass = 365; // adjective_meaning_CLASS
    public const int AdjectiveMeaningFamilyClass = 366; // adjective_meaning_family_CLASS
    public const int LiteralPatternClass = 367; // literal_pattern_CLASS
    public const int LiteralPatternElementValueSetClass = 368; // literal_pattern_element_value_set_CLASS
    public const int LiteralPatternElementValuePairClass = 369; // literal_pattern_element_value_pair_CLASS
    public const int LiteralPatternNameClass = 370; // literal_pattern_name_CLASS
    public const int UnicodeLookupValueClass = 371; // unicode_lookup_value_CLASS
    public const int LiteralListClass = 372; // literal_list_CLASS
    public const int LlistEntryClass = 373; // llist_entry_CLASS
    public const int InvocationOptionsClass = 374; // invocation_options_CLASS
    public const int InvTokenProblemTokenClass = 375; // inv_token_problem_token_CLASS
    public const int InstanceClass = 376; // instance_CLASS
    public const int NonlocalVariableClass = 377; // nonlocal_variable_CLASS
    public const int PropertyClass = 378; // property_CLASS
    public const int EitherOrPropertyDataClass = 379; // either_or_property_data_CLASS
    public const int ValuePropertyDataClass = 380; // value_property_data_CLASS
    public const int PropertySettingBpDataClass = 381; // property_setting_bp_data_CLASS
    public const int MeasurementDefinitionClass = 382; // measurement_definition_CLASS
    public const int ComparativeBpDataClass = 383; // comparative_bp_data_CLASS
    public const int InferenceSubjectFamilyClass = 384; // inference_subject_family_CLASS
    public const int InferenceSubjectClass = 385; // inference_subject_CLASS
    public const int PropertyPermissionClass = 386; // property_permission_CLASS
    public const int ConditionOfSubjectClass = 387; // condition_of_subject_CLASS
    public const int InferenceClass = 388; // inference_CLASS
    public const int InferenceFamilyClass = 389; // inference_family_CLASS
    public const int PropertyInferenceDataClass = 390; // property_inference_data_CLASS
    public const int RelationInferenceDataClass = 391; // relation_inference_data_CLASS
    public const int CachedUnderstandingClass = 392; // cached_understanding_CLASS
    public const int StackFrameBoxClass = 393; // stack_frame_box_CLASS
    public const int LocalBlockValueClass = 394; // local_block_value_CLASS
    public const int LocalVariableClass = 395; // local_variable_CLASS
    public const int LocalParkingLotClass = 396; // local_parking_lot_CLASS
    public const int LabelNamespaceClass = 397; // label_namespace_CLASS
    public const int ToPhraseRequestClass = 398; // to_phrase_request_CLASS
    public const int DefaultClosureRequestClass = 399; // default_closure_request_CLASS
    public const int PcalcPropDeferralClass = 400; // pcalc_prop_deferral_CLASS
    public const int InterPipelineClass = 401; // inter_pipeline_CLASS
    public const int PipelineStepClass = 402; // pipeline_step_CLASS
    public const int PipelineStageClass = 403; // pipeline_stage_CLASS
    public const int FunctionBodyRequestClass = 404; // function_body_request_CLASS
    public const int AttachmentInstructionClass = 405; // attachment_instruction_CLASS
    public const int UniquenessCountClass = 406; // uniqueness_count_CLASS
    public const int TreeInventoryClass = 407; // tree_inventory_CLASS
    public const int TreeInventoryItemClass = 408; // tree_inventory_item_CLASS
    public const int CodeGenerationClass = 409; // code_generation_CLASS
    public const int GeneratedSegmentClass = 410; // generated_segment_CLASS
    public const int CodeGeneratorClass = 411; // code_generator_CLASS
    public const int TextLiteralHolderClass = 412; // text_literal_holder_CLASS
    public const int VanillaFunctionClass = 413; // vanilla_function_CLASS
    public const int VanillaDwordClass = 414; // vanilla_dword_CLASS
    public const int I6GenerationDataClass = 415; // I6_generation_data_CLASS
    public const int CGenerationDataClass = 416; // C_generation_data_CLASS
    public const int CSupportedOpcodeClass = 417; // C_supported_opcode_CLASS
    public const int CPropertyOwnerClass = 418; // C_property_owner_CLASS
    public const int CPropertyClass = 419; // C_property_CLASS
    public const int CPvPairClass = 420; // C_pv_pair_CLASS
    public const int CompilationUnitClass = 421; // compilation_unit_CLASS
    public const int NascentArrayClass = 422; // nascent_array_CLASS
    public const int CountingDataClass = 423; // counting_data_CLASS
    public const int CachedKindDeclarationClass = 424; // cached_kind_declaration_CLASS
    public const int ShortNameNoticeClass = 425; // short_name_notice_CLASS
    public const int HeadingCompilationDataClass = 426; // heading_compilation_data_CLASS
    public const int ContentsEntryClass = 427; // contents_entry_CLASS
    public const int TextSubstitutionClass = 428; // text_substitution_CLASS
    public const int ResponseMessageClass = 429; // response_message_CLASS
    public const int DeferredResponseInameClass = 430; // deferred_response_iname_CLASS
    public const int BoxQuotationClass = 431; // box_quotation_CLASS
    public const int GroupTogetherFunctionClass = 432; // group_together_function_CLASS
    public const int LoopOverScopeClass = 433; // loop_over_scope_CLASS
    public const int ActivityCrossrefClass = 434; // activity_crossref_CLASS
    public const int AdjectiveInameHolderClass = 435; // adjective_iname_holder_CLASS
    public const int PastTenseConditionRecordClass = 436; // past_tense_condition_record_CLASS
    public const int ActionHistoryConditionRecordClass = 437; // action_history_condition_record_CLASS
    public const int DoorDirNoticeClass = 438; // door_dir_notice_CLASS
    public const int DoorToNoticeClass = 439; // door_to_notice_CLASS
    public const int RelationGuardClass = 440; // relation_guard_CLASS
    public const int DigitManagerClass = 441; // digit_manager_CLASS
    public const int RuntimeKindStructureClass = 442; // runtime_kind_structure_CLASS
    public const int SlashGprClass = 443; // slash_gpr_CLASS
    public const int NounFilterTokenClass = 444; // noun_filter_token_CLASS
    public const int ModuleRequestClass = 445; // module_request_CLASS
    public const int SubmoduleIdentityClass = 446; // submodule_identity_CLASS
    public const int SubmoduleRequestClass = 447; // submodule_request_CLASS
    public const int HierarchyLocationClass = 448; // hierarchy_location_CLASS
    public const int HierarchyAttachmentPointClass = 449; // hierarchy_attachment_point_CLASS
    public const int PackageRequestClass = 450; // package_request_CLASS
    public const int InterNameGeneratorClass = 451; // inter_name_generator_CLASS
    public const int InterNameClass = 452; // inter_name_CLASS
    public const int InterSchemaClass = 453; // inter_schema_CLASS
    public const int InterSchemaNodeClass = 454; // inter_schema_node_CLASS
    public const int InterSchemaTokenClass = 455; // inter_schema_token_CLASS
    public const int I6AnnotationClass = 456; // I6_annotation_CLASS
    public const int I6AnnotationTermClass = 457; // I6_annotation_term_CLASS
    public const int SchemaParsingErrorClass = 458; // schema_parsing_error_CLASS
    public const int ReleaseInstructionsClass = 459; // release_instructions_CLASS
    public const int AuxiliaryFileClass = 460; // auxiliary_file_CLASS
    public const int SpatialDataClass = 461; // spatial_data_CLASS
    public const int ParentageInferenceDataClass = 462; // parentage_inference_data_CLASS
    public const int ParentageHereInferenceDataClass = 463; // parentage_here_inference_data_CLASS
    public const int PartOfInferenceDataClass = 464; // part_of_inference_data_CLASS
    public const int BackdropsDataClass = 465; // backdrops_data_CLASS
    public const int FoundInInferenceDataClass = 466; // found_in_inference_data_CLASS
    public const int RegionsDataClass = 467; // regions_data_CLASS
    public const int DirectionInferenceDataClass = 468; // direction_inference_data_CLASS
    public const int MapDataClass = 469; // map_data_CLASS
    public const int TimedRulesRfdDataClass = 470; // timed_rules_rfd_data_CLASS
    public const int SceneClass = 471; // scene_CLASS
    public const int SceneEndClass = 472; // scene_end_CLASS
    public const int SceneConnectorClass = 473; // scene_connector_CLASS
    public const int ScenesRcdDataClass = 474; // scenes_rcd_data_CLASS
    public const int MappingHintClass = 475; // mapping_hint_CLASS
    public const int ActionNameClass = 476; // action_name_CLASS
    public const int ActionPatternClass = 477; // action_pattern_CLASS
    public const int ActionNameListClass = 478; // action_name_list_CLASS
    public const int AnlEntryClass = 479; // anl_entry_CLASS
    public const int AnlClauseClass = 480; // anl_clause_CLASS
    public const int ApClauseClass = 481; // ap_clause_CLASS
    public const int ExplicitActionClass = 482; // explicit_action_CLASS
    public const int NamedActionPatternClass = 483; // named_action_pattern_CLASS
    public const int NamedActionPatternEntryClass = 484; // named_action_pattern_entry_CLASS
    public const int ActionsRcdDataClass = 485; // actions_rcd_data_CLASS
    public const int ParsingDataClass = 486; // parsing_data_CLASS
    public const int UnderstandingItemClass = 487; // understanding_item_CLASS
    public const int UnderstandingReferenceClass = 488; // understanding_reference_CLASS
    public const int CommandGrammarClass = 489; // command_grammar_CLASS
    public const int CgLineClass = 490; // cg_line_CLASS
    public const int CgTokenClass = 491; // cg_token_CLASS
    public const int ParsingPpDataClass = 492; // parsing_pp_data_CLASS
    public const int TestScenarioClass = 493; // test_scenario_CLASS
    public const int DialogueBeatClass = 494; // dialogue_beat_CLASS
    public const int DialogueLineClass = 495; // dialogue_line_CLASS
    public const int DialogueChoiceClass = 496; // dialogue_choice_CLASS
    public const int DialogueNodeClass = 497; // dialogue_node_CLASS
    public const int DialogueDecisionClass = 498; // dialogue_decision_CLASS
    public const int PerformanceStyleClass = 499; // performance_style_CLASS
    public const int FiguresDataClass = 500; // figures_data_CLASS
    public const int SoundsDataClass = 501; // sounds_data_CLASS
    public const int FilesDataClass = 502; // files_data_CLASS
    public const int InternalFilesDataClass = 503; // internal_files_data_CLASS
    public const int IndexSessionClass = 504; // index_session_CLASS
    public const int IndexPageClass = 505; // index_page_CLASS
    public const int IndexElementClass = 506; // index_element_CLASS
    public const int IndexLexiconEntryClass = 507; // index_lexicon_entry_CLASS
    public const int InterLexiconClass = 508; // inter_lexicon_CLASS
    public const int FauxInstanceClass = 509; // faux_instance_CLASS
    public const int FauxInstanceSetClass = 510; // faux_instance_set_CLASS
    public const int SimplifiedSceneClass = 511; // simplified_scene_CLASS
    public const int SimplifiedEndClass = 512; // simplified_end_CLASS
    public const int SimplifiedConnectorClass = 513; // simplified_connector_CLASS
    public const int CommandIndexEntryClass = 514; // command_index_entry_CLASS
    public const int RubricHolderClass = 515; // rubric_holder_CLASS
    public const int EpsMapLevelClass = 516; // EPS_map_level_CLASS
    public const int ConnectedSubmapClass = 517; // connected_submap_CLASS

    public DialogueNode?[] PrecursorDialogueNodes = new DialogueNode?[25]; // precursor_dialogue_nodes
}

public static partial class DialogueNodes
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 6/Dialogue Nodes.w", line);

    public static void ClearPrecursors(CompilerModule cm, int from)
    {
        for (var i = from; i < IFModule.MaxDialogueNodeNesting; i++)
            cm.If.PrecursorDialogueNodes[i] = null;
    }

    public static DialogueNode? AddToCurrentBeat(CompilerModule cm, int L, DialogueLine? dl, DialogueChoice? dc)
    {
        var m = cm.If;
        var w = 0; if (dl is not null) w++; if (dc is not null) w++;
        if (w != 1) InternalErrorException.Raise("exactly one should be non-NULL", "inform7/if-module/Chapter 6/Dialogue Nodes.w", 57);
        // Require the current beat to exist
        if (m.DialogueSectionBeingScanned is null) InternalErrorException.Raise("node outside dialogue section", "inform7/if-module/Chapter 6/Dialogue Nodes.w", 95);
        if (m.CurrentDialogueBeat is null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_LineWithoutBeat", 97),
                "this dialogue material seems to appear before any beat has begun",
                "which is not allowed - every line or choice has to be part of a 'beat', which " +
                "has to be introduced with a bracketed paragraph looking like a stage " +
                "direction in a play.");
            return null;
        }
        // Require the indentation to be reasonable
        if (L >= IFModule.MaxDialogueNodeNesting)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_OvernestedLine", 107),
                "this dialogue material is indented further than I can cope with",
                "and indeed further than any human reader could really make sense of.");
            return null;
        }
        if (L > 0 && m.PrecursorDialogueNodes[L - 1] is null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_OrphanLine", 113),
                "this dialogue material is indented too far",
                "and should either not be indented at all, or indented by just one tab " +
                "stop from the material it is dependent on.");
            return null;
        }
        var dn = cm.Foundation.Memory.Create<DialogueNode>();
        // Initialise the node
        dn.IfLine = dl;
        dn.IfChoice = dc;
        dn.IfDecision = null;
        dn.OwningBeat = m.CurrentDialogueBeat;
        if (L > 0) dn.ParentNode = m.PrecursorDialogueNodes[L - 1];
        else dn.ParentNode = null;
        dn.ChildNode = null;
        dn.NextNode = null;
        // Place the node in the tree of the current beat
        if (m.CurrentDialogueBeat.Root is null)
            m.CurrentDialogueBeat.Root = dn;
        else if (m.PrecursorDialogueNodes[L] is not null)
            m.PrecursorDialogueNodes[L]!.NextNode = dn;
        else
            m.PrecursorDialogueNodes[L - 1]!.ChildNode = dn;
        // Make the node the precursor at its level
        m.PrecursorDialogueNodes[L] = dn;
        ClearPrecursors(cm, L + 1);
        return dn;
    }

    public static void FindDecisionsInBeat(CompilerModule cm, DialogueBeat? db)
    {
        FindDecisionsInBeatR(cm, db, db!.Root, null);
        ExamineDecisionsInBeatR(cm, db, db.Root, null);
    }

    public static void FindDecisionsInBeatR(CompilerModule cm, DialogueBeat? db, DialogueNode? dn, DialogueNode? parent)
    {
        if (dn is null) return;
        for (DialogueNode? c = dn, prev = null; c is not null; prev = c, c = c.NextNode)
        {
            if (c.IfChoice is not null)
            {
                var d = c;
                if (IsDivider(cm, c) != 0)
                {
                    if (c.ChildNode is not null)
                    {
                        cm.Syntax.CurrentSentence = c.IfChoice.ChoiceAt;
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            P("PM_ChoiceDividerDependent", 154),
                            "this choice can't have dependent material",
                            "that is, can't have lines or other choices indented below it.");
                        c.ChildNode = null;
                    }
                }
                else
                {
                    while (d is not null && d.NextNode is not null && d.NextNode.IfChoice is not null &&
                        IsDivider(cm, d.NextNode) == 0) d = d.NextNode;
                }
                var dd = cm.Foundation.Memory.Create<DialogueDecision>();
                dd.DecisionType = IFModule.BlankDdt;
                dd.AsNode = cm.Foundation.Memory.Create<DialogueNode>();
                dd.AsNode.IfLine = null;
                dd.AsNode.IfChoice = null;
                dd.AsNode.IfDecision = dd;
                dd.AsNode.ParentNode = parent;
                if (prev is not null) prev.NextNode = dd.AsNode;
                else if (parent is not null) parent.ChildNode = dd.AsNode;
                else db!.Root = dd.AsNode;
                dd.AsNode.NextNode = d!.NextNode; d.NextNode = null;
                dd.AsNode.ChildNode = c;
                for (var e = c; e is not null; e = e.NextNode)
                    e.ParentNode = dd.AsNode;
                for (var e = c; e is not null; e = e.NextNode)
                    FindDecisionsInBeatR(cm, db, e.ChildNode, e);
                c = dd.AsNode;
            }
            else
            {
                FindDecisionsInBeatR(cm, db, c.ChildNode, c);
            }
        }
    }

    public static int IsDivider(CompilerModule cm, DialogueNode? dn)
    {
        if (dn is not null && dn.IfChoice is not null &&
            (dn.IfChoice.SelectionType == IFModule.AnotherChoiceDsel ||
                dn.IfChoice.SelectionType == IFModule.AgainDsel ||
                dn.IfChoice.SelectionType == IFModule.StopDsel ||
                dn.IfChoice.SelectionType == IFModule.EndingDsel ||
                dn.IfChoice.SelectionType == IFModule.EndingSayingDsel ||
                dn.IfChoice.SelectionType == IFModule.EndingFinallyDsel ||
                dn.IfChoice.SelectionType == IFModule.EndingFinallySayingDsel ||
                dn.IfChoice.SelectionType == IFModule.PerformDsel))
            return 1;
        return 0;
    }

    public static void ExamineDecisionsInBeatR(CompilerModule cm, DialogueBeat? db, DialogueNode? dn, DialogueNode? parent)
    {
        for (DialogueNode? c = dn, prev = null; c is not null; prev = c, c = c.NextNode)
        {
            if (c.IfDecision is not null)
            {
                var t = -1;
                if (c.ChildNode is not null) t = DecisionType(cm, c.ChildNode);
                if (t == IFModule.RandomisedControlDdt ||
                    t == IFModule.ShuffleControlDdt ||
                    t == IFModule.CycleControlDdt ||
                    t == IFModule.StepControlDdt ||
                    t == IFModule.StepStopControlDdt)
                {
                    // Vet the choices in a randomised run
                    for (var d = c.ChildNode!.NextNode; d is not null; d = d.NextNode)
                        if (d.IfChoice!.SelectionType != IFModule.OrDsel)
                        {
                            cm.Syntax.CurrentSentence = d.IfChoice.ChoiceAt;
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                                P("...", 223),
                                "this is a run of choices where all choices other than the" +
                                "first must be just '-- or'",
                                "since it is a list of alternatives.");
                        }
                    c.IfDecision.DecisionType = t;
                }
                else
                {
                    // Vet the choices in a regular run
                    var tt = -1;
                    DialogueNode? badOtherwise = null, mixedChoices = null;
                    for (var d = c.ChildNode; d is not null; d = d.NextNode)
                    {
                        if (d.IfChoice!.SelectionType == IFModule.OtherwiseDsel)
                        {
                            if (tt != IFModule.ParsedCommandDdt) badOtherwise = d;
                            if (d.NextNode is not null) badOtherwise = d;
                        }
                        else
                        {
                            var ddt = DecisionType(cm, d);
                            if (tt == -1) tt = ddt;
                            else if (tt != ddt) mixedChoices = d;
                        }
                    }
                    if (badOtherwise is not null)
                    {
                        cm.Syntax.CurrentSentence = badOtherwise.IfChoice!.ChoiceAt;
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            P("PM_ChoiceOtherwiseUnexpected", 246),
                            "this run of choices uses 'otherwise' unexpectedly",
                            "since 'otherwise' can only be used as the last option, and " +
                            "only where the options are written in terms of actions.");
                    }
                    if (mixedChoices is not null)
                    {
                        cm.Syntax.CurrentSentence = mixedChoices.IfChoice!.ChoiceAt;
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_ChoicesMixed", 253),
                            "this run of choices mixes up the possible sorts of choice",
                            "and should either all be action-dependent choices (perhaps " +
                            "finishing with an 'otherwise'), or else all textual choices.");
                    }
                    if (c.ChildNode is not null && c.ChildNode.IfChoice!.SelectionType == IFModule.AnotherChoiceDsel)
                    {
                        if (prev is null || prev.IfLine is not null ||
                            c.NextNode is null || c.NextNode.IfLine is not null)
                        {
                            cm.Syntax.CurrentSentence = c.ChildNode.IfChoice.ChoiceAt;
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                                P("PM_ChoiceBlankRedundant", 263),
                                "this use of '-> another choice' looks redundant",
                                "occurring at the start or end of a set of options. " +
                                "'-> another choice' should be used only where there's " +
                                "a need to mark a division point between two sets " +
                                "of options running on from one to the other.");
                        }
                    }
                    c.IfDecision.DecisionType = tt;
                }
            }
            ExamineDecisionsInBeatR(cm, db, c.ChildNode, c);
        }
    }

    public static void LogNodeTree(CompilerModule cm, DialogueNode? dn)
    {
        var f = cm.Foundation;
        for (; dn is not null; dn = dn.NextNode)
        {
            LogNode(cm, dn); f.Log("\n");
            if (dn.ChildNode is not null)
            {
                Streams.Indent(f.DebugLog);
                LogNodeTree(cm, dn.ChildNode);
                Streams.Outdent(f.DebugLog);
            }
        }
    }

    public static void LogNode(CompilerModule cm, DialogueNode? dn)
    {
        var f = cm.Foundation;
        if (dn is null) f.Log("<null>");
        else if (dn.IfLine is not null) f.Log("line %d %W", dn.IfLine.AllocationId, Node.GetText(dn.IfLine.LineAt));
        else if (dn.IfChoice is not null) f.Log("choice %d %W", dn.IfChoice.AllocationId, Node.GetText(dn.IfChoice.ChoiceAt));
        else if (dn.IfDecision is not null) f.Log("decision %d", dn.IfDecision.AllocationId);
    }

    public static int DecisionType(CompilerModule cm, DialogueNode? dn)
    {
        if (dn is null || dn.IfChoice is null) return -1;
        switch (dn.IfChoice.SelectionType)
        {
            case IFModule.AnotherChoiceDsel: return IFModule.ParsedCommandDdt;
            case IFModule.TextualDsel: return IFModule.TextualDdt;
            case IFModule.AgainDsel: return IFModule.FlowControlDdt;
            case IFModule.StopDsel: return IFModule.FlowControlDdt;
            case IFModule.EndingDsel: return IFModule.FlowControlDdt;
            case IFModule.EndingSayingDsel: return IFModule.FlowControlDdt;
            case IFModule.EndingFinallyDsel: return IFModule.FlowControlDdt;
            case IFModule.EndingFinallySayingDsel: return IFModule.FlowControlDdt;
            case IFModule.OtherwiseDsel: return IFModule.FlowControlDdt;
            case IFModule.InsteadOfDsel: return IFModule.ParsedCommandDdt;
            case IFModule.AfterDsel: return IFModule.ParsedCommandDdt;
            case IFModule.BeforeDsel: return IFModule.ParsedCommandDdt;
            case IFModule.PerformDsel: return IFModule.FlowControlDdt;
            case IFModule.ChooseRandomlyDsel: return IFModule.RandomisedControlDdt;
            case IFModule.ShuffleThroughDsel: return IFModule.ShuffleControlDdt;
            case IFModule.CycleThroughDsel: return IFModule.CycleControlDdt;
            case IFModule.StepThroughDsel: return IFModule.StepControlDdt;
            case IFModule.StepThroughAndStopDsel: return IFModule.StepStopControlDdt;
            case IFModule.OrDsel: return IFModule.RandomisedControlDdt;
            default: InternalErrorException.Raise("unimplemented DSEL", "inform7/if-module/Chapter 6/Dialogue Nodes.w", 316); break;
        }
        return -1;
    }
}
