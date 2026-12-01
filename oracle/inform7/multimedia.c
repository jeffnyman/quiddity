/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 59 "inform7/multimedia-module/Chapter 2/Figures.w"
nonterminal *new_figure_sentence_object_NTM = NULL;

#line 63 "inform7/multimedia-module/Chapter 2/Figures.w"
nonterminal *new_figure_sentence_object_unarticled_NTM = NULL;

#line 66 "inform7/multimedia-module/Chapter 2/Figures.w"
nonterminal *nounphrase_figure_NTM = NULL;

#line 69 "inform7/multimedia-module/Chapter 2/Figures.w"
nonterminal *figure_sentence_object_NTM = NULL;

#line 73 "inform7/multimedia-module/Chapter 2/Figures.w"
nonterminal *figure_source_NTM = NULL;

#line 91 "inform7/multimedia-module/Chapter 2/Figures.w"
nonterminal *notable_figures_NTM = NULL;

#line 59 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
nonterminal *new_sound_sentence_object_NTM = NULL;

#line 63 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
nonterminal *new_sound_sentence_object_unarticled_NTM = NULL;

#line 66 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
nonterminal *nounphrase_sound_NTM = NULL;

#line 72 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
nonterminal *sound_sentence_object_NTM = NULL;

#line 76 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
nonterminal *sound_source_NTM = NULL;

#line 63 "inform7/multimedia-module/Chapter 2/External Files.w"
nonterminal *external_file_sentence_subject_NTM = NULL;

#line 71 "inform7/multimedia-module/Chapter 2/External Files.w"
nonterminal *external_file_name_NTM = NULL;

#line 75 "inform7/multimedia-module/Chapter 2/External Files.w"
nonterminal *external_file_owner_NTM = NULL;

#line 99 "inform7/multimedia-module/Chapter 2/External Files.w"
nonterminal *external_file_sentence_object_NTM = NULL;

#line 103 "inform7/multimedia-module/Chapter 2/External Files.w"
nonterminal *new_file_sentence_object_NTM = NULL;

#line 107 "inform7/multimedia-module/Chapter 2/External Files.w"
nonterminal *new_file_sentence_object_unarticled_NTM = NULL;

#line 110 "inform7/multimedia-module/Chapter 2/External Files.w"
nonterminal *nounphrase_external_file_NTM = NULL;

#line 141 "inform7/multimedia-module/Chapter 2/Figures.w"
kind *K_figure_name = NULL;

#line 131 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
kind *K_sound_name = NULL;

#line 230 "inform7/multimedia-module/Chapter 2/External Files.w"
kind *K_external_file = NULL;

#line 29 "inform7/multimedia-module/Chapter 2/Internal Files.w"
kind *K_internal_file = NULL;

#line 19 "inform7/multimedia-module/Chapter 1/Multimedia Module.w"
compiler_feature *multimedia_feature, *figures_feature, *sounds_feature,
	*files_feature, *internal_files_feature;

#line 26 "inform7/multimedia-module/Chapter 1/Multimedia Module.w"
void MultimediaModule__start(void) {
	multimedia_feature = Features__new(NULL, TL_IS_9065, NULL);
	figures_feature = Features__new(&Figures__start, TL_IS_9066,
		multimedia_feature);
	sounds_feature = Features__new(&Sounds__start, TL_IS_9067,
		multimedia_feature);
	files_feature = Features__new(&ExternalFiles__start, TL_IS_9068,
		multimedia_feature);
	internal_files_feature = Features__new(&InternalFiles__start, TL_IS_9069,
		multimedia_feature);

	Log__declare_aspect(MULTIMEDIA_CREATIONS_DA, U"figure creations", FALSE, FALSE);
}
void MultimediaModule__end(void) {
}

#line 23 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
int check_resources_are_present = TRUE;

#line 25 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
void ResourceFinder__set_mode(int val) {
	check_resources_are_present = val; 
}

#line 29 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
filename *ResourceFinder__find_resource(text_stream *department, text_stream *leaf, wording W) {
	inform_extension *E = NULL;
	if (Wordings__nonempty(W))
		E = Extensions__corresponding_to(Lexer__file_of_origin(Wordings__first_wn(W)));

	pathname *materials_dept = Pathnames__down(Task__resources_path(), department);
	pathname *extension_dept = E?(Pathnames__down(Extensions__materials_path(E), department)):NULL;
	if (extension_dept) 
{
#line 66 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
	filename *F = ResourceFinder__if_present(Filenames__in(extension_dept, leaf));
	if (F) {
		pathname *materials_override =
			Pathnames__down(materials_dept, E->as_copy->edition->work->title);
		filename *OF = ResourceFinder__if_present(Filenames__in(materials_override, leaf));
		if (OF) return OF;
		return F;
	}

}
#line 36 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
;
	if (materials_dept) 
{
#line 81 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
	filename *F = Filenames__in(materials_dept, leaf);
	if (check_resources_are_present == FALSE) return F;
	F = ResourceFinder__if_present(F);
	if (F) return F;

}
#line 37 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
;

	Problems__quote_source(1, current_sentence);
	Problems__quote_wording(2, W);
	Problems__quote_stream(3, department);
	StandardProblems__handmade_problem(Task__syntax_tree(), _p_(Untestable));
	Problems__issue_problem_segment(
		"You wrote %1, which means I am looking for a file called %2, but I'm "
		"unable to find it. ");
	if (extension_dept)
		Problems__issue_problem_segment(
			"The file should either be in the '%3' subfolder of the materials folder, "
			"or in the 'Materials/%3' subfolder of this extension.");
	else
		Problems__issue_problem_segment(
			"The file should be in the '%3' subfolder of the materials folder.");
	Problems__issue_problem_end();
	return NULL;
}

#line 90 "inform7/multimedia-module/Chapter 2/Resource Finder.w"
filename *ResourceFinder__if_present(filename *F) {
	FILE *handle = Filenames__fopen(F, "rb");
	if (handle == NULL) return NULL;
	fclose(handle);
	return F;
}

#line 9 "inform7/multimedia-module/Chapter 2/Figures.w"
void Figures__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG, Figures__make_special_meanings);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Figures__figures_new_base_kind_notify);
	PluginCalls__plug(NEW_INSTANCE_NOTIFY_PLUG, Figures__figures_new_named_instance_notify);
	PluginCalls__plug(PRODUCTION_LINE_PLUG, Figures__production_line);
#pragma clang diagnostic pop
}

#line 19 "inform7/multimedia-module/Chapter 2/Figures.w"
int Figures__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == INTER1_CSEQ) {
		BENCH(RTMultimedia__compile_figures);
	}
	return FALSE;
}

#line 31 "inform7/multimedia-module/Chapter 2/Figures.w"
int Figures__make_special_meanings(void) {
	SpecialMeanings__declare(Figures__new_figure_SMF, TL_IS_9070, 2);
	return FALSE;
}
int Figures__new_figure_SMF(int task, parse_node *V, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			if ((Preform__parse_nt_against_word_range(nounphrase_figure_NTM, SW, NULL, NULL)) && (Preform__parse_nt_against_word_range(new_figure_sentence_object_NTM, OW, NULL, NULL))) {
				parse_node *O = most_recent_result_p;
				Preform__parse_nt_against_word_range(np_unparsed_NTM, SW, NULL, NULL);
				V->next = most_recent_result_p;
				V->next->next = O;
				return TRUE;
			}
			break;
		case PASS_1_SMFT:
			Figures__register_figure(Node__get_text(V->next),
				Node__get_text(V->next->next));
			break;
	}
	return FALSE;
}

#line 56 "inform7/multimedia-module/Chapter 2/Figures.w"
int new_figure_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 60 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 61 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 63 "inform7/multimedia-module/Chapter 2/Figures.w"
int new_figure_sentence_object_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 64 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 0: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 66 "inform7/multimedia-module/Chapter 2/Figures.w"
int nounphrase_figure_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 67 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 0: *X = 0;*XP = Diagrams__new_UNPARSED_NOUN(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 69 "inform7/multimedia-module/Chapter 2/Figures.w"
int figure_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 70 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 0: *X = R[1];alttext_NTMV = R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 71 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 73 "inform7/multimedia-module/Chapter 2/Figures.w"
int figure_source_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 74 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 0: *X = -1;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 75 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 76 "inform7/multimedia-module/Chapter 2/Figures.w"
		case 2: 
{
#line 79 "inform7/multimedia-module/Chapter 2/Figures.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PictureNotTextual),
		"a figure can only be declared as a quoted file name",
		"which should be the name of a JPEG or PNG image inside the "
		"project's .materials folder. For instance, 'Figure 2 is the "
		"file \"Crossed Swords.png\".'");
	*X = 0;;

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

#line 101 "inform7/multimedia-module/Chapter 2/Figures.w"
int notable_figures_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 98 "inform7/multimedia-module/Chapter 2/Figures.w"
void Figures__register_figure(wording W, wording FN) {
	alttext_NTMV = -1;
	if (Preform__parse_nt_against_word_range(figure_sentence_object_NTM, FN, NULL, NULL)) {
		int wn = most_recent_result;
		if (wn > 0) Word__dequote(wn);
		if (alttext_NTMV > 0) Word__dequote(alttext_NTMV);
		
{
#line 129 "inform7/multimedia-module/Chapter 2/Figures.w"
	Assertions__Creator__vet_name_for_noun(W);
	if ((Preform__parse_nt_against_word_range(s_value_NTM, W, NULL, NULL)) &&
		(Rvalues__is_CONSTANT_of_kind(most_recent_result_p, K_figure_name))) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_PictureDuplicate),
			"this is already the name of a Figure",
			"so there must be some duplication somewhere.");
		return;
	}

}
#line 104 "inform7/multimedia-module/Chapter 2/Figures.w"
;
		int id = 1; 
		if (wn >= 0) id = Task__get_next_free_blorb_resource_ID();
		TEMPORARY_TEXT(leaf)
		WRITE_TO(leaf, "%N", wn);
		if ((wn >= 0) && (Str__is_whitespace(leaf))) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_FigureWhiteSpace),
				"this is not a filename I can use",
				"because it is either empty or contains only spaces.");
			return;
		}
		filename *figure_file = NULL;
		if (wn >= 0) {
			figure_file = ResourceFinder__find_resource(Task__figures_department(), leaf, FN);
		}
		DISCARD_TEXT(leaf)
		if ((wn < 0) || (figure_file)) {
			Figures__figures_create(W, id, figure_file, alttext_NTMV);
			LOGIF(MULTIMEDIA_CREATIONS, "Created figure <%W> = filename '%f' = resource ID %d\n",
				W, figure_file, id);
		}
	}
}

#line 147 "inform7/multimedia-module/Chapter 2/Figures.w"
int Figures__figures_new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"FIGURE_NAME_TY")) {
		K_figure_name = new_base; return TRUE;
	}
	return FALSE;
}

#line 166 "inform7/multimedia-module/Chapter 2/Figures.w"
figures_data *F_cover_art = NULL;

#line 173 "inform7/multimedia-module/Chapter 2/Figures.w"
int allow_figure_creations = FALSE;

#line 175 "inform7/multimedia-module/Chapter 2/Figures.w"
instance *Figures__figures_create(wording W, int id, filename *figure_file, int alt) {
	allow_figure_creations = TRUE;
	Assert__true(Propositions__Abstract__to_create_something(K_figure_name, W), CERTAIN_CE);
	allow_figure_creations = FALSE;
	instance *I = Instances__latest();
	figures_data *figd = FEATURE_DATA_ON_INSTANCE(figures, I);
	figd->filename_of_image_file = figure_file;
	figd->name = W;
	figd->figure_number = id;
	figd->alt_description = alt;
	figd->as_instance = I;
	if (id == 1) F_cover_art = figd;
	return I;
}

#line 191 "inform7/multimedia-module/Chapter 2/Figures.w"
int Figures__figures_new_named_instance_notify(instance *I) {
	if ((K_figure_name) && (Kinds__eq(Instances__to_kind(I), K_figure_name))) {
		if (allow_figure_creations == FALSE)
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_BackdoorFigureCreation),
				"this is not the way to create a new figure name",
				"which should be done with a special 'Figure ... is the file ...' "
				"sentence.");
		ATTACH_FEATURE_DATA_TO_SUBJECT(figures, I->as_subject, CREATE(figures_data));
		return TRUE;
	}
	return FALSE;
}

#line 209 "inform7/multimedia-module/Chapter 2/Figures.w"
inchar32_t *Figures__description_of_cover_art(void) {
	if ((F_cover_art == NULL) || (F_cover_art->alt_description == -1)) return U"";
	return Lexer__word_text(F_cover_art->alt_description);
}

#line 220 "inform7/multimedia-module/Chapter 2/Figures.w"
void Figures__write_picture_manifest(OUTPUT_STREAM, int include_cover,
	char *cover_art_format) {
	if (FEATURE_INACTIVE(figures)) return;
	figures_data *figd;
	WRITE("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
	WRITE("<!DOCTYPE plist PUBLIC \"-//Apple Computer//DTD PLIST 1.0//EN\" "
		"\"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n");
	WRITE("<plist version=\"1.0\">\n"); INDENT;
	WRITE("<dict>\n"); INDENT;
	WRITE("<key>Graphics</key>\n");
	WRITE("<dict>\n"); INDENT;
	if (include_cover) {
		WRITE("<key>1</key>\n");
		filename *large = NULL;
		if (strcmp(cover_art_format, "jpg") == 0)
			large = Task__large_cover_art_file(TRUE);
		else
			large = Task__large_cover_art_file(FALSE);
		WRITE("<string>%f</string>\n", large);
	}
	LOOP_OVER(figd, figures_data)
		if (figd->figure_number > 1) {
			WRITE("<key>%d</key>\n", figd->figure_number);
			TEMPORARY_TEXT(rel)
			Filenames__to_text_relative(rel, figd->filename_of_image_file,
				Projects__materials_path(Task__project()));
			WRITE("<string>%S</string>\n", rel);
			DISCARD_TEXT(rel)
		}
	OUTDENT; WRITE("</dict>\n");
	Sounds__write_sounds_manifest(OUT);
	InternalFiles__write_files_manifest(OUT);
	OUTDENT; WRITE("</dict>\n");
	OUTDENT; WRITE("</plist>\n");
}

#line 260 "inform7/multimedia-module/Chapter 2/Figures.w"
void Figures__write_blurb_commands(OUTPUT_STREAM) {
	if (FEATURE_INACTIVE(figures)) return;
	figures_data *figd;
	LOOP_OVER(figd, figures_data)
		if (figd->figure_number > 1)
			Figures__write_blurb_command_for(OUT,
				figd->figure_number, figd->alt_description, figd->filename_of_image_file);
}

#line 269 "inform7/multimedia-module/Chapter 2/Figures.w"
void Figures__write_cover_blurb_command(OUTPUT_STREAM, filename *F, int alt_wn) {
	Figures__write_blurb_command_for(OUT, 1, alt_wn, F);
}

#line 273 "inform7/multimedia-module/Chapter 2/Figures.w"
void Figures__write_blurb_command_for(OUTPUT_STREAM, int n, int alt_wn, filename *F) {
	if ((alt_wn >= 0) && (Wide__len(Lexer__word_text(alt_wn)) > 0))
		WRITE("picture %d \"%f\" \"%N\"\n", n, F, alt_wn);
	else
		WRITE("picture %d \"%f\"\n", n, F);
}

#line 283 "inform7/multimedia-module/Chapter 2/Figures.w"
void Figures__write_copy_commands(release_instructions *rel) {
	if (FEATURE_INACTIVE(figures)) return;
	figures_data *figd;
	LOOP_OVER(figd, figures_data)
		if (figd->figure_number > 1)
			ReleaseInstructions__add_aux_file(rel, figd->filename_of_image_file,
				Task__released_figures_path(), U"--", SEPARATE_FIGURES_PAYLOAD);
}

#line 9 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
void Sounds__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG, Sounds__make_special_meanings);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, Sounds__new_base_kind_notify);
	PluginCalls__plug(NEW_INSTANCE_NOTIFY_PLUG, Sounds__new_named_instance_notify);
	PluginCalls__plug(PRODUCTION_LINE_PLUG, Sounds__production_line);
#pragma clang diagnostic pop
}

#line 19 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int Sounds__production_line(int stage, int debugging, stopwatch_timer *sequence_timer) {
	if (stage == INTER1_CSEQ) {
		BENCH(RTMultimedia__compile_sounds);
	}
	return FALSE;
}

#line 31 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int Sounds__make_special_meanings(void) {
	SpecialMeanings__declare(Sounds__new_sound_SMF, TL_IS_9071, 2);
	return FALSE;
}
int Sounds__new_sound_SMF(int task, parse_node *V, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) {
		case ACCEPT_SMFT:
			if ((Preform__parse_nt_against_word_range(nounphrase_sound_NTM, SW, NULL, NULL)) && (Preform__parse_nt_against_word_range(new_sound_sentence_object_NTM, OW, NULL, NULL))) {
				parse_node *O = most_recent_result_p;
				Preform__parse_nt_against_word_range(np_unparsed_NTM, SW, NULL, NULL);
				V->next = most_recent_result_p;
				V->next->next = O;
				return TRUE;
			}
			break;
		case PASS_1_SMFT:
			Sounds__register_sound(Node__get_text(V->next),
				Node__get_text(V->next->next));
			break;
	}
	return FALSE;
}

#line 56 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int new_sound_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 60 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 61 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 63 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int new_sound_sentence_object_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 64 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 0: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 66 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int nounphrase_sound_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 67 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 0: *X = 0;*XP = Diagrams__new_UNPARSED_NOUN(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 79 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int sound_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 73 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 0: *X = R[1];alttext_NTMV = R[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 74 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 76 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int sound_source_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 77 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 78 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
		case 1: 
{
#line 81 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SoundNotTextual),
		"a sound effect can only be declared as a quoted file name",
		"which should be the name of an AIFF or OGG file inside the Sounds "
		"subfolder of the project's .materials folder. For instance, 'Sound "
		"of Swordplay is the file \"Crossed Swords.aiff\".'");
	*X = 0;;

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

#line 92 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
void Sounds__register_sound(wording W, wording FN) {
	alttext_NTMV = -1;
	if (Preform__parse_nt_against_word_range(sound_sentence_object_NTM, FN, NULL, NULL)) {
		int wn = most_recent_result;
		if (wn > 0) Word__dequote(wn);
		if (alttext_NTMV > 0) Word__dequote(alttext_NTMV);
		
{
#line 119 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
	Assertions__Creator__vet_name_for_noun(W);
	if ((Preform__parse_nt_against_word_range(s_value_NTM, W, NULL, NULL)) && (Rvalues__is_CONSTANT_of_kind(most_recent_result_p, K_sound_name))) {
		StandardProblems__sentence_problem(Task__syntax_tree(),
			_p_(PM_SoundDuplicate),
			"this is already the name of a sound effect",
			"so there must be some duplication somewhere.");
		return;
	}

}
#line 98 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
;
		int id = Task__get_next_free_blorb_resource_ID();
		TEMPORARY_TEXT(leaf)
		WRITE_TO(leaf, "%N", wn);
		if (Str__is_whitespace(leaf)) {
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_SoundWhiteSpace),
				"this is not a filename I can use",
				"because it is either empty or contains only spaces.");
			return;
		}
		filename *sound_file = ResourceFinder__find_resource(Task__sounds_department(), leaf, FN);
		DISCARD_TEXT(leaf)
		if (sound_file) {
			Sounds__sounds_create(W, id, sound_file, alttext_NTMV);
			LOGIF(MULTIMEDIA_CREATIONS,
				"Created sound effect <%W> = filename '%N' = resource ID %d\n", W, wn, id);
		}
	}
}

#line 137 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int Sounds__new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"SOUND_NAME_TY")) {
		K_sound_name = new_base; return TRUE;
	}
	return FALSE;
}

#line 161 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int allow_sound_creations = FALSE;

#line 163 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
instance *Sounds__sounds_create(wording W, int id, filename *sound_file, int alt) {
	allow_sound_creations = TRUE;
	Assert__true(Propositions__Abstract__to_create_something(K_sound_name, W), CERTAIN_CE);
	allow_sound_creations = FALSE;
	instance *I = Instances__latest();
	sounds_data *sd = FEATURE_DATA_ON_INSTANCE(sounds, I);
	sd->filename_of_sound_file = sound_file;
	sd->name = W;
	sd->sound_number = id;
	sd->alt_description = alt;
	sd->as_instance = I;
	return I;
}

#line 177 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
int Sounds__new_named_instance_notify(instance *I) {
	if ((K_sound_name) && (Kinds__eq(Instances__to_kind(I), K_sound_name))) {
		if (allow_sound_creations == FALSE)
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_BackdoorSoundCreation),
				"this is not the way to create a new sound name",
				"which should be done with a special 'Sound ... is the file ...' "
				"sentence.");
		ATTACH_FEATURE_DATA_TO_SUBJECT(sounds, I->as_subject, CREATE(sounds_data));
		return TRUE;
	}
	return FALSE;
}

#line 198 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
void Sounds__write_sounds_manifest(OUTPUT_STREAM) {
	if (FEATURE_INACTIVE(sounds)) return;
	sounds_data *sd;
	if (NUMBER_CREATED(sounds_data) == 0) return;
	WRITE("<key>Sounds</key>\n");
	WRITE("<dict>\n"); INDENT;
	LOOP_OVER(sd, sounds_data) {
		WRITE("<key>%d</key>\n", sd->sound_number);
		TEMPORARY_TEXT(rel)
		Filenames__to_text_relative(rel, sd->filename_of_sound_file,
			Projects__materials_path(Task__project()));
		WRITE("<string>%S</string>\n", rel);
		DISCARD_TEXT(rel)
	}
	OUTDENT; WRITE("</dict>\n");
}

#line 218 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
void Sounds__write_blurb_commands(OUTPUT_STREAM) {
	if (FEATURE_INACTIVE(sounds)) return;
	sounds_data *sd;
	LOOP_OVER(sd, sounds_data) {
		inchar32_t *desc = U"";
		if (sd->alt_description >= 0)
			desc = Lexer__word_text(sd->alt_description);
		if (Wide__len(desc) > 0)
			WRITE("sound %d \"%f\" \"%N\"\n",
				sd->sound_number, sd->filename_of_sound_file, sd->alt_description);
		else
			WRITE("sound %d \"%f\"\n", sd->sound_number, sd->filename_of_sound_file);
	}
}

#line 236 "inform7/multimedia-module/Chapter 2/Sound Effects.w"
void Sounds__write_copy_commands(release_instructions *rel) {
	if (FEATURE_INACTIVE(sounds)) return;
	sounds_data *sd;
	LOOP_OVER(sd, sounds_data)
		ReleaseInstructions__add_aux_file(rel,
			sd->filename_of_sound_file,
			Task__released_sounds_path(),
			U"--",
			SEPARATE_SOUNDS_PAYLOAD);
}

#line 11 "inform7/multimedia-module/Chapter 2/External Files.w"
void ExternalFiles__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(PRODUCTION_LINE_PLUG, ExternalFiles__production_line);
	PluginCalls__plug(MAKE_SPECIAL_MEANINGS_PLUG, ExternalFiles__make_special_meanings);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, ExternalFiles__files_new_base_kind_notify);
	PluginCalls__plug(NEW_INSTANCE_NOTIFY_PLUG, ExternalFiles__files_new_named_instance_notify);
#pragma clang diagnostic pop
}

#line 21 "inform7/multimedia-module/Chapter 2/External Files.w"
int ExternalFiles__production_line(int stage, int debugging,
	stopwatch_timer *sequence_timer) {
	if (stage == INTER1_CSEQ) {
		BENCH(RTMultimedia__compile_files);
	}
	return FALSE;
}

#line 35 "inform7/multimedia-module/Chapter 2/External Files.w"
int ExternalFiles__make_special_meanings(void) {
	SpecialMeanings__declare(ExternalFiles__new_file_SMF, TL_IS_9072, 2);
	return FALSE;
}
int ExternalFiles__new_file_SMF(int task, parse_node *V, wording *NPs) {
	wording SW = (NPs)?(NPs[0]):EMPTY_WORDING;
	wording OW = (NPs)?(NPs[1]):EMPTY_WORDING;
	switch (task) { 
		case ACCEPT_SMFT:
			if ((Preform__parse_nt_against_word_range(nounphrase_external_file_NTM, SW, NULL, NULL)) && (Preform__parse_nt_against_word_range(new_file_sentence_object_NTM, OW, NULL, NULL))) {
				parse_node *O = most_recent_result_p;
				Preform__parse_nt_against_word_range(np_unparsed_NTM, SW, NULL, NULL);
				V->next = most_recent_result_p;
				V->next->next = O;
				return TRUE;
			}
			break;
		case PASS_1_SMFT:
			ExternalFiles__register_file(Node__get_text(V->next),
				Node__get_text(V->next->next));
			break;
	}
	return FALSE;
}

#line 60 "inform7/multimedia-module/Chapter 2/External Files.w"
int external_file_sentence_subject_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 64 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 65 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 1: *X = INTERNAL_BINARY_FILE_NFSMF;ownership_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 66 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 2: *X = INTERNAL_TEXT_FILE_NFSMF;ownership_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 67 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 3: *X = EXTERNAL_TEXT_FILE_NFSMF;ownership_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 68 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 4: *X = EXTERNAL_BINARY_FILE_NFSMF;ownership_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 69 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 5: *X = EXTERNAL_TEXT_FILE_NFSMF;ownership_NTMV = R[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 71 "inform7/multimedia-module/Chapter 2/External Files.w"
int external_file_name_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 72 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 73 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 1: *X = NOT_APPLICABLE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 75 "inform7/multimedia-module/Chapter 2/External Files.w"
int external_file_owner_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 76 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 0: *X = FALSE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 77 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 1: *X = TRUE;;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 78 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 2: 
{
#line 81 "inform7/multimedia-module/Chapter 2/External Files.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadFileOwner),
		"the owner of this file is wrongly specified",
		"since it is not one of the three possibilities - "
		"(1) Specify nothing: making the file belong to this "
		"project. (2) Specify only that it belongs to someone, "
		"without saying whom: 'The File of Wisdom (owned by "
		"another project) is called \"wisdom\".' (3) Specify "
		"that it belongs to a project with a given double-quoted "
		"IFID: 'The File of Wisdom (owned by project "
		"\"4122DDA8-A153-46BC-8F57-42220F9D8795\") "
		"is called \"wisdom\".'");
	*X = NOT_APPLICABLE;;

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

#line 109 "inform7/multimedia-module/Chapter 2/External Files.w"
int external_file_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 100 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 101 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 1: 
{
#line 114 "inform7/multimedia-module/Chapter 2/External Files.w"
	StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_FilenameNotTextual),
		"a file can only be called with a single quoted piece of text",
		"as in: 'The File of Wisdom is called \"wisdom\".'");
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

#line 103 "inform7/multimedia-module/Chapter 2/External Files.w"
int new_file_sentence_object_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 104 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 0: *X = R[2];*XP = RP[2];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 105 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 107 "inform7/multimedia-module/Chapter 2/External Files.w"
int new_file_sentence_object_unarticled_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 108 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 0: *X = TRUE;*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 110 "inform7/multimedia-module/Chapter 2/External Files.w"
int nounphrase_external_file_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 111 "inform7/multimedia-module/Chapter 2/External Files.w"
		case 0: *X = 0;*XP = Diagrams__new_UNPARSED_NOUN(W);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 123 "inform7/multimedia-module/Chapter 2/External Files.w"
void ExternalFiles__register_file(wording W, wording FN) {
	Preform__parse_nt_against_word_range(external_file_sentence_object_NTM, FN, NULL, NULL);
	FN = Wordings__from(FN, most_recent_result);
	if (Wordings__empty(FN)) return;
	inchar32_t *p = Lexer__word_text(Wordings__first_wn(FN));
	if (Preform__parse_nt_against_word_range(external_file_sentence_subject_NTM, W, NULL, NULL) == FALSE) internal_error("bad ef grammar");
	wording NW = GET_RW(external_file_name_NTM, 1);
	int format = most_recent_result;
	
{
#line 156 "inform7/multimedia-module/Chapter 2/External Files.w"
	int bad_filename = FALSE;
	if (Wide__len(p) < 5) bad_filename = TRUE;
	if (Characters__isalpha(p[1]) == FALSE) bad_filename = TRUE;
	for (int i=0; p[i]; i++) {
		if (p[i] == '"') {
			if ((i==0) || (p[i+1] == 0)) continue;
		}
		if (i>24) bad_filename = TRUE;
		if ((Characters__isalpha(p[i])) || (Characters__isdigit(p[i]))) continue;
		if ((format == INTERNAL_TEXT_FILE_NFSMF) ||
			(format == INTERNAL_BINARY_FILE_NFSMF))
			if ((p[i] == '.') || (p[i] == '_') || (p[i] == ' ')) continue;
		LOG("Objected to character %c\n", p[i]);
		bad_filename = TRUE;
	}
	if (bad_filename) {
		LOG("Filename: %s\n", p);
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_FilenameUnsafe),
			"filenames must be very conservatively chosen",
			"in order to be viable on a wide range of computers. They must "
			"consist of 3 to 23 English letters or digits, with the first being "
			"a letter. Spaces are not allowed, and nor are periods. (A file "
			"extension, such as '.glkdata', may be added on some platforms "
			"automatically: this is invisible to Inform.)");
		return;
	}

}
#line 131 "inform7/multimedia-module/Chapter 2/External Files.w"
;
	int binary = FALSE;
	int ownership = OWNED_BY_THIS_PROJECT;
	switch (format) {
		case EXTERNAL_TEXT_FILE_NFSMF:
		case EXTERNAL_BINARY_FILE_NFSMF: {
			if (format == EXTERNAL_BINARY_FILE_NFSMF) binary = TRUE;
			TEMPORARY_TEXT(ifid_of_file)
			
{
#line 191 "inform7/multimedia-module/Chapter 2/External Files.w"
	W = GET_RW(external_file_name_NTM, 1);
	
{
#line 218 "inform7/multimedia-module/Chapter 2/External Files.w"
	Assertions__Creator__vet_name_for_noun(W);
	if ((Preform__parse_nt_against_word_range(s_value_NTM, W, NULL, NULL)) &&
		(Rvalues__is_CONSTANT_of_kind(most_recent_result_p, K_external_file))) {
		StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_FilenameDuplicate),
			"this is already the name of a file",
			"so there must be some duplication somewhere.");
		return;
	}

}
#line 192 "inform7/multimedia-module/Chapter 2/External Files.w"
;
	if (ownership_NTMV == TRUE) {
		wording OW = GET_RW(external_file_owner_NTM, 1);
		int j, invalid = FALSE;
		p = Lexer__word_text(Wordings__last_wn(OW));
		for (j=1; (j<47) && (p[j]); j++) {
			if ((p[j] == '"') && (p[j+1] == 0)) break;
			PUT_TO(ifid_of_file, p[j]);
			if ((Characters__isalpha(p[j])) || (Characters__isdigit(p[j]))) continue;
			if (p[j] == '-') continue;
			invalid = TRUE;
			LOG("Objected to character %c\n", p[j]);
		}
		if ((invalid) || (j==47))
			StandardProblems__sentence_problem(Task__syntax_tree(), _p_(PM_BadFileIFID),
				"the owner of the file should be specified "
				"using a valid double-quoted IFID",
				"as in: 'The File of Wisdom (owned by project "
				"\"4122DDA8-A153-46BC-8F57-42220F9D8795\") "
				"is called \"wisdom\".'");
		else
			ownership = OWNED_BY_SPECIFIC_PROJECT;
	}
	if (ownership_NTMV == FALSE) ownership = OWNED_BY_ANOTHER_PROJECT;

}
#line 139 "inform7/multimedia-module/Chapter 2/External Files.w"
;
			ExternalFiles__files_create(W, binary, ownership, ifid_of_file, FN);
			LOGIF(MULTIMEDIA_CREATIONS, "Created external file <%W> = filename '%N'\n", W, FN);
			DISCARD_TEXT(ifid_of_file)
			break;
		}
		case INTERNAL_TEXT_FILE_NFSMF:
		case INTERNAL_BINARY_FILE_NFSMF:
			InternalFiles__files_create(most_recent_result, NW, FN);
			LOGIF(MULTIMEDIA_CREATIONS, "Created internal file <%W> = filename '%N'\n", NW, FN);
			break;
	}
}

#line 233 "inform7/multimedia-module/Chapter 2/External Files.w"
int ExternalFiles__files_new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"EXTERNAL_FILE_TY")) {
		K_external_file = new_base; return TRUE;
	}
	return FALSE;
}

#line 260 "inform7/multimedia-module/Chapter 2/External Files.w"
int allow_exf_creations = FALSE;

#line 262 "inform7/multimedia-module/Chapter 2/External Files.w"
instance *ExternalFiles__files_create(wording W, int binary, int ownership,
	text_stream *ifid_of_file, wording FN) {
	allow_exf_creations = TRUE;
	Assert__true(Propositions__Abstract__to_create_something(K_external_file, W), CERTAIN_CE);
	allow_exf_creations = FALSE;
	instance *I = Instances__latest();
	files_data *fd = FEATURE_DATA_ON_INSTANCE(files, I);
	fd->name = W;
	fd->unextended_filename = Wordings__first_wn(FN);
	fd->file_is_binary = binary;
	fd->file_ownership = ownership;
	fd->IFID_of_owner = Str__duplicate(ifid_of_file);
	fd->where_created = current_sentence;
	fd->as_instance = I;
	return I;
}

#line 279 "inform7/multimedia-module/Chapter 2/External Files.w"
int ExternalFiles__files_new_named_instance_notify(instance *I) {
	if (K_external_file == NULL) return FALSE;
	kind *K = Instances__to_kind(I);
	if (Kinds__eq(K, K_external_file)) {
		if (allow_exf_creations == FALSE)
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_BackdoorFileCreation),
				"this is not the way to create a new external file",
				"which should be done with a special 'The File ... is called ...' "
				"sentence.");
		ATTACH_FEATURE_DATA_TO_SUBJECT(files, I->as_subject, CREATE(files_data));
		return TRUE;
	}
	return FALSE;
}

#line 9 "inform7/multimedia-module/Chapter 2/Internal Files.w"
void InternalFiles__start(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wincompatible-function-pointer-types-strict"
	PluginCalls__plug(PRODUCTION_LINE_PLUG, InternalFiles__production_line);
	PluginCalls__plug(NEW_BASE_KIND_NOTIFY_PLUG, InternalFiles__files_new_base_kind_notify);
	PluginCalls__plug(NEW_INSTANCE_NOTIFY_PLUG, InternalFiles__files_new_named_instance_notify);
#pragma clang diagnostic pop
}

#line 18 "inform7/multimedia-module/Chapter 2/Internal Files.w"
int InternalFiles__production_line(int stage, int debugging,
	stopwatch_timer *sequence_timer) {
	if (stage == INTER1_CSEQ) {
		BENCH(RTMultimedia__compile_internal_files);
	}
	return FALSE;
}

#line 32 "inform7/multimedia-module/Chapter 2/Internal Files.w"
int InternalFiles__files_new_base_kind_notify(kind *new_base, text_stream *name, wording W) {
	if (Str__eq_wide_string(name, U"INTERNAL_FILE_TY")) {
		K_internal_file = new_base; return TRUE;
	}
	return FALSE;
}

#line 59 "inform7/multimedia-module/Chapter 2/Internal Files.w"
int allow_inf_creations = FALSE;

#line 61 "inform7/multimedia-module/Chapter 2/Internal Files.w"
instance *InternalFiles__files_create(int format, wording W, wording FN) {
	allow_inf_creations = TRUE;
	Assert__true(Propositions__Abstract__to_create_something(K_internal_file, W), CERTAIN_CE);
	allow_inf_creations = FALSE;
	instance *I = Instances__latest();
	internal_files_data *ifd = FEATURE_DATA_ON_INSTANCE(internal_files, I);
	ifd->name = W;
	ifd->unextended_filename = Wordings__first_wn(FN);
	ifd->file_format = format;
	ifd->where_created = current_sentence;
	ifd->as_instance = I;
	ifd->resource_id = Task__get_next_free_blorb_resource_ID();
	TEMPORARY_TEXT(leaf)
	Word__dequote(Wordings__first_wn(FN));
	WRITE_TO(leaf, "%N", Wordings__first_wn(FN));
	ifd->local_filename = ResourceFinder__find_resource(Task__data_department(), leaf, FN);
	DISCARD_TEXT(leaf)
	return I;
}

#line 81 "inform7/multimedia-module/Chapter 2/Internal Files.w"
int InternalFiles__files_new_named_instance_notify(instance *I) {
	if (K_internal_file == NULL) return FALSE;
	kind *K = Instances__to_kind(I);
	if (Kinds__eq(K, K_internal_file)) {
		if (allow_inf_creations == FALSE)
			StandardProblems__sentence_problem(Task__syntax_tree(),
				_p_(PM_BackdoorInternalFileCreation),
				"this is not the way to create a new internal file",
				"which should be done with a special 'The internal data file "
				"... is called ...' sentence.");
		ATTACH_FEATURE_DATA_TO_SUBJECT(internal_files, I->as_subject, CREATE(internal_files_data));
		return TRUE;
	}
	return FALSE;
}

#line 104 "inform7/multimedia-module/Chapter 2/Internal Files.w"
void InternalFiles__write_files_manifest(OUTPUT_STREAM) {
	if (K_internal_file == NULL) return;
	internal_files_data *ifd;
	if (NUMBER_CREATED(internal_files_data) == 0) return;
	WRITE("<key>Data</key>\n");
	WRITE("<dict>\n"); INDENT;
	LOOP_OVER(ifd, internal_files_data) {
		WRITE("<key>%d</key>\n", ifd->resource_id);
		TEMPORARY_TEXT(rel)
		Filenames__to_text_relative(rel, ifd->local_filename,
			Projects__materials_path(Task__project()));
		WRITE("<string>%S</string>\n", rel);
		DISCARD_TEXT(rel)
	}
	OUTDENT; WRITE("</dict>\n");
}

#line 124 "inform7/multimedia-module/Chapter 2/Internal Files.w"
void InternalFiles__write_blurb_commands(OUTPUT_STREAM) {
	if (K_internal_file == NULL) return;
	internal_files_data *ifd;
	LOOP_OVER(ifd, internal_files_data) {
		WRITE("data %d \"%f\" type ", ifd->resource_id, ifd->local_filename);
		switch (ifd->file_format) {
			case INTERNAL_TEXT_FILE_NFSMF:   WRITE("TEXT"); break;
			case INTERNAL_BINARY_FILE_NFSMF: WRITE("BINA"); break;
		}
		WRITE("\n");
	}
}
