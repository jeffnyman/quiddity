/* Split from upstream/src/inbuild/inbuild.c by oracle/split.cs. */
#include "inbuild.h"

#line 157 "services/html-module/Chapter 2/Documentation References.w"
nonterminal *documentation_symbol_tail_NTM = NULL;

#line 161 "services/html-module/Chapter 2/Documentation References.w"
nonterminal *documentation_symbol_NTM = NULL;

#line 17 "services/html-module/Chapter 1/HTML Module.w"
void HTMLModule__start(void) {
	Memory__reason_name(DOC_FRAGMENT_MREASON, "documentation fragments");
}

#line 21 "services/html-module/Chapter 1/HTML Module.w"
void HTMLModule__end(void) {
}

#line 15 "services/html-module/Chapter 2/Inform Pages.w"
void InformPages__header(OUTPUT_STREAM, text_stream *title, int js_ires, void *state) {
	HTML__header(OUT, title,
		InstalledFiles__filename(CSS_SET_BY_PLATFORM_IRES),
		InstalledFiles__filename(CSS_FOR_STANDARD_PAGES_IRES),
		InstalledFiles__filename(js_ires),
		NULL,
		state);
}

#line 24 "services/html-module/Chapter 2/Inform Pages.w"
void InformPages__footer(OUTPUT_STREAM) {
	HTML__footer(OUT);
}

#line 45 "services/html-module/Chapter 2/Source Links.w"
inchar32_t source_link_case = 0;
void SourceLinks__set_case(text_stream *p) {
	source_link_case = Characters__toupper(Str__get_first_char(p));
}

#line 50 "services/html-module/Chapter 2/Source Links.w"
void SourceLinks__link(OUTPUT_STREAM, source_location sl, int nonbreaking_space) {
	if (sl.file_of_origin) {
		TEMPORARY_TEXT(fn)
		WRITE_TO(fn, "%f", TextFromFiles__get_filename(sl.file_of_origin));
		
{
#line 71 "services/html-module/Chapter 2/Source Links.w"
	pathname *abbrev = HTML__get_link_abbreviation_path();
	if (abbrev) {
		TEMPORARY_TEXT(pp)
		WRITE_TO(pp, "%p", abbrev);
		int N = Str__len(pp);
		if (Str__prefix_eq(fn, pp, N)) Str__delete_n_characters(fn, N+1);
		DISCARD_TEXT(pp)
	}

}
#line 54 "services/html-module/Chapter 2/Source Links.w"
;
		
{
#line 81 "services/html-module/Chapter 2/Source Links.w"
	if ((Str__begins_with_wide_string(fn, U"Source")) &&
		(Platform__is_folder_separator(Str__get_at(fn, 6))))
		Str__delete_n_characters(fn, 7);

}
#line 55 "services/html-module/Chapter 2/Source Links.w"
;
		if (nonbreaking_space) WRITE("&nbsp;"); else WRITE(" ");
		if (source_link_case)
			HTML_OPEN_WITH("a", "href=\"source:%S?case=%c#line%d\"",
				fn, source_link_case, sl.line_number)
		else
			HTML_OPEN_WITH("a", "href=\"source:%S#line%d\"", fn, sl.line_number);
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/Reveal.png");
		HTML_CLOSE("a");
		DISCARD_TEXT(fn)
	}
}

#line 59 "services/html-module/Chapter 2/Paste Buttons.w"
void PasteButtons__put_code_char(OUTPUT_STREAM, inchar32_t c) {
	switch(c) {
		case '\t': WRITE("[=0x0009=]"); return;
		case '\n': case NEWLINE_IN_STRING: WRITE("[=0x000A=]"); return;
		case '"': WRITE("[=0x0022=]"); return;
		case '&': WRITE("[=0x0026=]"); return;
		case '\'': WRITE("[=0x0027=]"); return;
		case '<': WRITE("[=0x003C=]"); return;
		case '>': WRITE("[=0x003E=]"); return;
		case '\\': WRITE("[=0x005C=]"); return;
		default: PUT(c); return;
	}
}

#line 78 "services/html-module/Chapter 2/Paste Buttons.w"
void PasteButtons__paste_W(OUTPUT_STREAM, wording W) {
	PasteButtons__paste_inner(OUT, Wordings__first_wn(W), Wordings__last_wn(W), NULL, NULL);
}
void PasteButtons__paste_text(OUTPUT_STREAM, text_stream *alt_stream) {
	PasteButtons__paste_inner(OUT, -1, -1, alt_stream, NULL);
}
void PasteButtons__paste_text_using(OUTPUT_STREAM, text_stream *alt_stream,
	text_stream *paste_icon) {
	PasteButtons__paste_inner(OUT, -1, -1, alt_stream, paste_icon);
}
void PasteButtons__paste_inner(OUTPUT_STREAM, int from, int to, text_stream *alt_stream,
	text_stream *paste_icon) {
	TEMPORARY_TEXT(link)
	WRITE_TO(link, "class=\"actionlink\" href=\"javascript:pasteCode(");
	PasteButtons__argument(link, from, to, alt_stream);
	WRITE_TO(link, ")\"");
	HTML_OPEN_WITH("a", "%S", link);
	DISCARD_TEXT(link)
	if (Str__len(paste_icon) == 0) {
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/paste.png");
	} else {
		WRITE("%S", paste_icon);
	}
	HTML_CLOSE("a");
}

#line 108 "services/html-module/Chapter 2/Paste Buttons.w"
void PasteButtons__paste_text_new_style(OUTPUT_STREAM, text_stream *matter) {
	TEMPORARY_TEXT(paste)
	PasteButtons__paste_ideograph(paste);
	PasteButtons__paste_text_using(OUT, matter, paste);
	DISCARD_TEXT(paste)
	WRITE("&nbsp;");
}
void PasteButtons__paste_ideograph(OUTPUT_STREAM) {
	WRITE("<span class=\"actionbutton\">paste</span>");
}

#line 126 "services/html-module/Chapter 2/Paste Buttons.w"
void PasteButtons__argument(OUTPUT_STREAM, int from, int to, text_stream *alt_stream) {
	WRITE("'");
	if (alt_stream)
		LOOP_THROUGH_TEXT(pos, alt_stream)
			PasteButtons__put_code_char(OUT, Str__get(pos));
	if (from >= 0) 
{
#line 158 "services/html-module/Chapter 2/Paste Buttons.w"
	int i, suppress_space = FALSE, follows_paragraph_break = FALSE;
	int close_I6_position = -1;
	for (i=from; i<=to; i++) {
		int j;
		inchar32_t *p = Lexer__word_raw_text(i);
		if (Lexer__word(i) == PARBREAK_V) { 
			PasteButtons__put_code_char(OUT, '\n');
			PasteButtons__put_code_char(OUT, '\n');
			suppress_space = TRUE;
			follows_paragraph_break = TRUE;
			while (Lexer__word(i) == PARBREAK_V) i++; i--; 
			continue;
		}
		int indentation = Lexer__indentation_level(i);
		if (indentation > 0) { 
			PasteButtons__put_code_char(OUT, '\n');
			for (j=0; j<indentation-1; j++) PasteButtons__put_code_char(OUT, '\t');
			suppress_space = TRUE;
		}
		if ((Lexer__break_before(i) == '\t') && (follows_paragraph_break == FALSE)) {
			PasteButtons__put_code_char(OUT, '\t');
			suppress_space = TRUE;
		}
		follows_paragraph_break = FALSE;
		if (suppress_space==FALSE)
			
{
#line 196 "services/html-module/Chapter 2/Paste Buttons.w"
	if ((i>from)
		&& ((p[1] != 0) || (Lexer__is_punctuation(p[0]) == FALSE) ||
			(p[0] == '(') || (p[0] == '{') || (p[0] == '}'))
		&& (compare_word(i-1, OPENBRACKET_V)==FALSE))
		PasteButtons__put_code_char(OUT, ' ');

}
#line 183 "services/html-module/Chapter 2/Paste Buttons.w"
;
		suppress_space = FALSE;
		for (j=0; p[j]; j++) PasteButtons__put_code_char(OUT, p[j]);
		
{
#line 208 "services/html-module/Chapter 2/Paste Buttons.w"
	if (Lexer__word(i) == OPENI6_V) close_I6_position = i+1;
	if (close_I6_position == i) {
		PasteButtons__put_code_char(OUT, '-');
		PasteButtons__put_code_char(OUT, ')');
		PasteButtons__put_code_char(OUT, ' ');
	}

}
#line 186 "services/html-module/Chapter 2/Paste Buttons.w"
;
	}
	PasteButtons__put_code_char(OUT, '\n');
	PasteButtons__put_code_char(OUT, '\n');

}
#line 131 "services/html-module/Chapter 2/Paste Buttons.w"
;
	WRITE("'");
}

#line 221 "services/html-module/Chapter 2/Paste Buttons.w"
void PasteButtons__open_file(OUTPUT_STREAM, pathname *P, text_stream *leaf, char *contents) {
	TEMPORARY_TEXT(fn)
	if (leaf) WRITE_TO(fn, "%f", Filenames__in(P, leaf));
	else WRITE_TO(fn, "%p", P);

	#ifdef PLATFORM_WINDOWS
	LOOP_THROUGH_TEXT(pos, fn) if (Str__get(pos) == '\\') Str__put(pos, '/');
	#endif

	HTML_OPEN_WITH("a", "href='javascript:project().openFile(\"%S\")'", fn);
	HTML_TAG_WITH("img", "%s", contents);
	HTML_CLOSE("a");
	DISCARD_TEXT(fn)
}

#line 31 "services/html-module/Chapter 2/Installed Files.w"
filename *InstalledFiles__filename(int ires) {
	pathname *internal = INSTALLED_FILES_HTML_CALLBACK();
	pathname *misc = Pathnames__down(internal, TL_IS_4812);
	pathname *models = Pathnames__down(internal, TL_IS_4813);
	switch (ires) {
		case DOCUMENTATION_SNIPPETS_IRES:
				return Filenames__in(misc, TL_IS_4814);
		case INTRO_BOOKLET_IRES:
				return Filenames__in(misc, TL_IS_4815);
		case INTRO_POSTCARD_IRES:
				return Filenames__in(misc, TL_IS_4816);
		case LARGE_DEFAULT_COVER_ART_IRES:
				return Filenames__in(misc, TL_IS_4817);
		case SMALL_DEFAULT_COVER_ART_IRES:
				return Filenames__in(misc, TL_IS_4818);
		case RESOURCE_JSON_REQS_IRES:
				return Filenames__in(misc, TL_IS_4819);
		case REGISTRY_JSON_REQS_IRES:
				return Filenames__in(misc, TL_IS_4820);
		case INBUILD_JSON_REQS_IRES:
				return Filenames__in(misc, TL_IS_4821);
		case UNICODE_DATA_IRES:
				return Filenames__in(misc, TL_IS_4822);
		case MIT_LICENSE_IRES:
				return Filenames__in(misc, TL_IS_4823);
		case MIT_0_LICENSE_IRES:
				return Filenames__in(misc, TL_IS_4824);

		case CBLORB_REPORT_MODEL_IRES:
				return InstalledFiles__varied_by_platform(models, TL_IS_4825);
		case DOCUMENTATION_XREFS_IRES:
				return InstalledFiles__varied_by_platform(models, TL_IS_4826);
		case JAVASCRIPT_FOR_STANDARD_PAGES_IRES:
				return InstalledFiles__varied_by_platform(models, TL_IS_4827);
		case JAVASCRIPT_FOR_EXTENSIONS_IRES:
				return InstalledFiles__varied_by_platform(models, TL_IS_4828);
		case JAVASCRIPT_FOR_ONE_EXTENSION_IRES:
				return InstalledFiles__varied_by_platform(models, TL_IS_4829);
		case CSS_SET_BY_PLATFORM_IRES:
				return InstalledFiles__varied_by_platform(models, TL_IS_4830);
		case CSS_FOR_STANDARD_PAGES_IRES:
				return InstalledFiles__varied_by_platform(models, TL_IS_4831);
	}
	internal_error("unknown installation resource file");
	return NULL;
}

#line 82 "services/html-module/Chapter 2/Installed Files.w"
filename *InstalledFiles__varied_by_platform(pathname *models, text_stream *leafname) {
	TEMPORARY_TEXT(variation)
	WRITE_TO(variation, "%s-%S", PLATFORM_STRING, leafname);
	
	filename *F = Filenames__in(models, variation);
	if (TextFiles__exists(F) == FALSE) F = Filenames__in(models, leafname);
	DISCARD_TEXT(variation)
	return F;
}

#line 95 "services/html-module/Chapter 2/Installed Files.w"
filename *InstalledFiles__filename_for_platform(int ires, text_stream *platform) {
	if (Str__len(platform) == 0) return InstalledFiles__filename(ires);
	pathname *internal = INSTALLED_FILES_HTML_CALLBACK();
	pathname *models = Pathnames__down(internal, TL_IS_4832);
	switch (ires) {
		case CBLORB_REPORT_MODEL_IRES:
				return InstalledFiles__varied_by_named_platform(models,
					TL_IS_4833, platform);
		case DOCUMENTATION_XREFS_IRES:
				return InstalledFiles__varied_by_named_platform(models,
					TL_IS_4834, platform);
		case JAVASCRIPT_FOR_STANDARD_PAGES_IRES:
				return InstalledFiles__varied_by_named_platform(models,
					TL_IS_4835, platform);
		case JAVASCRIPT_FOR_EXTENSIONS_IRES:
				return InstalledFiles__varied_by_named_platform(models,
					TL_IS_4836, platform);
		case JAVASCRIPT_FOR_ONE_EXTENSION_IRES:
				return InstalledFiles__varied_by_named_platform(models,
					TL_IS_4837, platform);
		case CSS_SET_BY_PLATFORM_IRES:
				return InstalledFiles__varied_by_named_platform(models,
					TL_IS_4838, platform);
		case CSS_FOR_STANDARD_PAGES_IRES:
				return InstalledFiles__varied_by_named_platform(models,
					TL_IS_4839, platform);
	}
	return InstalledFiles__filename(ires);
}

#line 125 "services/html-module/Chapter 2/Installed Files.w"
filename *InstalledFiles__varied_by_named_platform(pathname *models, text_stream *leafname,
	text_stream *platform) {
	TEMPORARY_TEXT(variation)
	WRITE_TO(variation, "%S-%S", platform, leafname);
	filename *F = Filenames__in(models, variation);
	if (TextFiles__exists(F) == FALSE) F = Filenames__in(models, leafname);
	DISCARD_TEXT(variation)
	return F;
}

#line 139 "services/html-module/Chapter 2/Installed Files.w"
filename *InstalledFiles__index_structure_file(text_stream *leaf) {
	pathname *internal = INSTALLED_FILES_HTML_CALLBACK();
	pathname *misc = Pathnames__down(internal, TL_IS_4840);
	return Filenames__in(misc, leaf);
}

#line 36 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__show_xref_in_problem(text_stream *OUT, text_stream *sigil) {
	inchar32_t *chap = NULL, *sec = NULL;
	inchar32_t *leaf = DocReferences__link_if_possible_once(
		sigil, &chap, &sec);
	if (leaf) {
		HTML__open_indented_p(OUT, 2, "tight");
		HTML_OPEN_WITH("a", "href=inform:/%w.html", leaf);
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/help.png");
		HTML_CLOSE("a");
		WRITE("&nbsp;");
		if ((chap) && (sec)) {
			WRITE("<i>See the manual: %w &gt; %w</i>", chap, sec);
		} else {
			WRITE("<i>See the manual.</i>");
		}
		HTML_CLOSE("p");
	}
}

#line 62 "services/html-module/Chapter 2/Documentation References.w"
int xrefs_read = FALSE;
void DocReferences__read_xrefs(void) {
	if (xrefs_read == FALSE) {
		xrefs_read = TRUE;
		TextFiles__read(
			InstalledFiles__filename(DOCUMENTATION_XREFS_IRES), TRUE,
			NULL, FALSE, DocReferences__read_xrefs_helper, NULL, NULL);
	}
}

#line 72 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__read_xrefs_helper(text_stream *line,
	text_file_position *tfp, void *unused_state) {
	WRITE_TO(line, "\n");
	wording W = Feeds__feed_text(line);
	if (Wordings__length(W) < 2) return;

	int from = -1;
	LOOP_THROUGH_WORDING(i, W) {
		if (Lexer__word(i) == UNDERSCORE_V) from = i+1;
	}
	if (from == -1) internal_error("malformed cross-references file");

	inchar32_t *chap = NULL, *sect = NULL;
	if ((Wordings__last_wn(W) >= from+1) && (Vocabulary__test_flags(from+1, TEXT_MC))) {
		Word__dequote(from+1);
		chap = Lexer__word_text(from+1);
	}
	if ((Wordings__last_wn(W) >= from+2) && (Vocabulary__test_flags(from+2, TEXT_MC))) {
		Word__dequote(from+2);
		sect = Lexer__word_text(from+2);
	}

	LOOP_THROUGH_WORDING(i, W) {
		if (i == from) break;
		documentation_ref *dr = CREATE(documentation_ref);
		dr->doc_symbol = Str__new();
		WRITE_TO(dr->doc_symbol, "%+W", Wordings__one_word(i));
		dr->section = from;
		dr->used_already = FALSE;
		dr->usage_count = 0;
		dr->sr_usage_count = 0;
		dr->ext_usage_count = 0;
		dr->chapter_reference = chap;
		dr->section_reference = sect;
		dr->fragment_at = NULL;
		dr->fragment_length = 0;
	}
}

#line 119 "services/html-module/Chapter 2/Documentation References.w"
int DocReferences__validate_if_possible(text_stream *temp) {
	DocReferences__read_xrefs();
	documentation_ref *dr;
	LOOP_OVER(dr, documentation_ref)
		if (Str__eq(dr->doc_symbol, temp))
			return TRUE;
	return FALSE;
}

#line 131 "services/html-module/Chapter 2/Documentation References.w"
inchar32_t *DocReferences__link_if_possible_once(text_stream *temp, inchar32_t **chap, inchar32_t **sec) {
	DocReferences__read_xrefs();
	documentation_ref *dr;
	LOOP_OVER(dr, documentation_ref)
		if (Str__eq(dr->doc_symbol, temp)) {
			if (dr->used_already == FALSE) {
				inchar32_t *leaf = Lexer__word_text(dr->section);
				*chap = dr->chapter_reference;
				*sec = dr->section_reference;
				LOOP_OVER(dr, documentation_ref)
					if (Wide__cmp(leaf, Lexer__word_text(dr->section)) == 0)
						dr->used_already = TRUE;
				return leaf;
			}
		}
	return NULL;
}

#line 149 "services/html-module/Chapter 2/Documentation References.w"
int documentation_symbol_tail_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 158 "services/html-module/Chapter 2/Documentation References.w"
		case 0: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
#line 159 "services/html-module/Chapter 2/Documentation References.w"
		case 1: *X = R[1];*XP = RP[1];;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 161 "services/html-module/Chapter 2/Documentation References.w"
int documentation_symbol_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	switch(R[0]) {
#line 162 "services/html-module/Chapter 2/Documentation References.w"
		case 0: *X = Wordings__first_wn(documentation_symbol_NTM->range_result[1]);;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wunreachable-code"
break;
#pragma clang diagnostic pop
		default: *X = R[0]; break;
	}
	return TRUE;
}

#line 165 "services/html-module/Chapter 2/Documentation References.w"
wording DocReferences__position_of_symbol(wording *W) {
	if (Preform__parse_nt_against_word_range(documentation_symbol_tail_NTM, *W, NULL, NULL)) {
		*W = GET_RW(documentation_symbol_tail_NTM, 1);
		return Wordings__one_word(most_recent_result);
	}
	return EMPTY_WORDING;
}

#if defined(CORE_MODULE)
#line 179 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__doc_mark_used(text_stream *symb, int at_word) {
	DocReferences__read_xrefs();
	documentation_ref *dr;
	LOOP_OVER(dr, documentation_ref) {
		if (Str__eq(dr->doc_symbol, symb)) {
			if (at_word >= 0) {
				source_file *pos = Lexer__file_of_origin(at_word);
				inform_extension *loc = Extensions__corresponding_to(pos);
				if (loc == NULL) dr->usage_count++;
				else if (Extensions__is_standard(loc)) dr->sr_usage_count++;
				else dr->ext_usage_count++;
			} else dr->sr_usage_count++;
			return;
		}
	}
	internal_error("unable to update usage count");
}
#endif

#line 206 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__log_statistics(void) {
	LOG("The following shows how often each built-in phrase was used:\n");
	DocReferences__read_xrefs();
	documentation_ref *dr;
	LOOP_OVER(dr, documentation_ref)
		if (Str__begins_with_wide_string(dr->doc_symbol, U"ph"))
			LOG("USAGE: %S %d %d %d\n", dr->doc_symbol,
				dr->usage_count, dr->sr_usage_count, dr->ext_usage_count);
}

#line 220 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__link_to(OUTPUT_STREAM, text_stream *fn, int full) {
	documentation_ref *dr = DocReferences__name_to_dr(fn);
	if (dr) {
		if (full >= 0) WRITE("&nbsp;"); else WRITE(" ");
		HTML_OPEN_WITH("a", "href=inform:/%N.html", dr->section);
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/help.png");
		HTML_CLOSE("a");
		if ((full > 0) && (dr->chapter_reference) && (dr->section_reference)) {
			WRITE("&nbsp;%w. %w", dr->chapter_reference, dr->section_reference);
		}
	}
}

#line 233 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__link(OUTPUT_STREAM, text_stream *fn) {
	DocReferences__link_to_S(OUT, fn, FALSE);
}

#line 237 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__fully_link(OUTPUT_STREAM, text_stream *fn) {
	DocReferences__link_to_S(OUT, fn, TRUE);
}

#line 241 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__link_to_S(OUTPUT_STREAM, text_stream *fn, int full) {
	documentation_ref *dr = DocReferences__name_to_dr(fn);
	if (dr) {
		if (full >= 0) WRITE("&nbsp;"); else WRITE(" ");
		HTML_OPEN_WITH("a", "href=inform:/%N.html", dr->section);
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/help.png");
		HTML_CLOSE("a");
		if ((full > 0) && (dr->chapter_reference) && (dr->section_reference)) {
			WRITE("&nbsp;%w. %w", dr->chapter_reference, dr->section_reference);
		}
	}
}

#line 261 "services/html-module/Chapter 2/Documentation References.w"
void DocReferences__doc_fragment(OUTPUT_STREAM, text_stream *fn) {
	DocReferences__doc_fragment_to(OUT, fn);
}

#line 265 "services/html-module/Chapter 2/Documentation References.w"
int fragments_loaded = FALSE;
void DocReferences__doc_fragment_to(OUTPUT_STREAM, text_stream *fn) {
	if (fragments_loaded == FALSE) {
		
{
#line 284 "services/html-module/Chapter 2/Documentation References.w"
	FILE *FRAGMENTS = Filenames__fopen(
		InstalledFiles__filename(DOCUMENTATION_SNIPPETS_IRES), "r");
	if (FRAGMENTS) {
		char *p = Memory__malloc(MAX_EXTENT_OF_FRAGMENTS, DOC_FRAGMENT_MREASON);
		
{
#line 296 "services/html-module/Chapter 2/Documentation References.w"
	int i = 0;
	p[0] = 0;
	while (TRUE) {
		inchar32_t c = TextFiles__utf8_fgetc(FRAGMENTS, NULL, NULL);
		if (c == CH32EOF) break;
		if (c == 0xFEFF) continue; 
		if (i == MAX_EXTENT_OF_FRAGMENTS) break;
		p[i++] = (char) c;
		p[i] = 0;
	}

}
#line 288 "services/html-module/Chapter 2/Documentation References.w"
;
		
{
#line 308 "services/html-module/Chapter 2/Documentation References.w"
	int i = 0;
	documentation_ref *tracking = NULL;
	for (i=0; p[i]; i++) {
		if ((p[i] == '*') && (p[i+1] == '=')) {
			i += 2;
			TEMPORARY_TEXT(rn)
			int j;
			for (j=0; p[i+j]; j++) {
				if ((p[i+j] == '=') && (p[i+j+1] == '*')) {
					i = i+j+1;
					tracking = DocReferences__name_to_dr(rn);
					if (tracking) tracking->fragment_at = p+i+1;
					break;
				} else {
					PUT_TO(rn, (inchar32_t) p[i+j]);
				}
			}
			DISCARD_TEXT(rn)
		} else if (tracking) tracking->fragment_length++;
	}

}
#line 289 "services/html-module/Chapter 2/Documentation References.w"
;
		fclose(FRAGMENTS);
	}

}
#line 268 "services/html-module/Chapter 2/Documentation References.w"
;
		fragments_loaded = TRUE;
	}
	documentation_ref *dr = DocReferences__name_to_dr(fn);
	if ((dr) && (dr->fragment_at)) {
		char *p = dr->fragment_at;
		int i;
		for (i=0; i<dr->fragment_length; i++) PUT((inchar32_t) p[i]);
	}
}

#line 333 "services/html-module/Chapter 2/Documentation References.w"
documentation_ref *DocReferences__name_to_dr(text_stream *fn) {
	DocReferences__read_xrefs();
	documentation_ref *dr;
	LOOP_OVER(dr, documentation_ref)
		if (Str__eq(dr->doc_symbol, fn))
			return dr;
	
{
#line 346 "services/html-module/Chapter 2/Documentation References.w"
	if (problem_count == 0) {
		LOG("Bad ref was <%S>. Known references are:\n", fn);
		DocReferences__read_xrefs();
		LOOP_OVER(dr, documentation_ref)
			LOG("%S = %+N\n", dr->doc_symbol, dr->section);
		internal_error("Bad index documentation reference");
	}

}
#line 339 "services/html-module/Chapter 2/Documentation References.w"
;
	return NULL;
}

#line 30 "services/html-module/Chapter 2/Localisation.w"
localisation_dictionary *Localisation__new(void) {
	localisation_dictionary *D = CREATE(localisation_dictionary);
	D->texts = Dictionaries__new(256, TRUE);
	return D;
}

#line 44 "services/html-module/Chapter 2/Localisation.w"
text_stream *Localisation__read(localisation_dictionary *D, text_stream *key) {
	return Dictionaries__get_text(D->texts, key);
}

#line 48 "services/html-module/Chapter 2/Localisation.w"
void Localisation__define(localisation_dictionary *D,
	text_stream *key, text_stream *value) {
	text_stream *to = Dictionaries__create_text(D->texts, key);
	Str__clear(to);
	WRITE_TO(to, "%S", value);
}

#line 83 "services/html-module/Chapter 2/Localisation.w"
int Localisation__stock_from_file(filename *localisation_file, localisation_dictionary *D) {
	FILE *Input_File = Filenames__fopen(localisation_file, "r");
	if (Input_File == NULL) {
		LOG("Failed to load localisation file at: %f\n", localisation_file);
		return FALSE;
	}
	int col = 1, line = 1, nwsol = FALSE; 
	unicode_file_buffer ufb = TextFiles__create_ufb();
	inchar32_t cr;
	TEMPORARY_TEXT(key)
	TEMPORARY_TEXT(value)
	do {
		
{
#line 119 "services/html-module/Chapter 2/Localisation.w"
	cr = TextFiles__utf8_fgetc(Input_File, NULL, &ufb);
	col++;
	if ((cr == 10) || (cr == 13)) { col = 0; nwsol = FALSE; line++; }

}
#line 95 "services/html-module/Chapter 2/Localisation.w"
;
		if (cr == CH32EOF) break;
		if ((cr == '#') && (nwsol == FALSE)) 
{
#line 141 "services/html-module/Chapter 2/Localisation.w"
	while (col != 0) 
{
#line 119 "services/html-module/Chapter 2/Localisation.w"
	cr = TextFiles__utf8_fgetc(Input_File, NULL, &ufb);
	col++;
	if ((cr == 10) || (cr == 13)) { col = 0; nwsol = FALSE; line++; }

}
#line 141 "services/html-module/Chapter 2/Localisation.w"
;

}
#line 97 "services/html-module/Chapter 2/Localisation.w"

		else if ((cr == '%') && (nwsol == FALSE)) 
{
#line 124 "services/html-module/Chapter 2/Localisation.w"
	if (Str__len(key) > 0) 
{
#line 144 "services/html-module/Chapter 2/Localisation.w"
	Str__trim_white_space(value);
	Str__trim_all_white_space_at_end(value);
	if (Str__len(value) == 0) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "key '%%%S' has no text", key);
		Localisation__error(localisation_file, line, col, err);
		DISCARD_TEXT(err)
	} else {
		Localisation__define(D, key, value);
	}

}
#line 124 "services/html-module/Chapter 2/Localisation.w"
;
	Str__clear(key);
	Str__clear(value);
	while (TRUE) {
		
{
#line 119 "services/html-module/Chapter 2/Localisation.w"
	cr = TextFiles__utf8_fgetc(Input_File, NULL, &ufb);
	col++;
	if ((cr == 10) || (cr == 13)) { col = 0; nwsol = FALSE; line++; }

}
#line 128 "services/html-module/Chapter 2/Localisation.w"
;
		if ((cr == '=') || (cr == CH32EOF)) break;
		if (Characters__is_whitespace(cr) == FALSE) PUT_TO(key, cr);
	}
	if (cr == '=') {
		while (TRUE) {
			
{
#line 119 "services/html-module/Chapter 2/Localisation.w"
	cr = TextFiles__utf8_fgetc(Input_File, NULL, &ufb);
	col++;
	if ((cr == 10) || (cr == 13)) { col = 0; nwsol = FALSE; line++; }

}
#line 134 "services/html-module/Chapter 2/Localisation.w"
;
			if (Characters__is_whitespace(cr)) continue;
			break;
		}
	}

}
#line 98 "services/html-module/Chapter 2/Localisation.w"

		else if (Characters__is_whitespace(cr) == FALSE) nwsol = TRUE;
		if (cr == CH32EOF) break;
		if (Str__len(key) > 0) {
			if ((Characters__is_whitespace(cr) == FALSE) || (Str__len(value) > 0))
				PUT_TO(value, cr);
		} else {
			if (Characters__is_whitespace(cr) == FALSE) {
				Localisation__error(localisation_file, line, col,
					TL_IS_4841);
			}
		}
	} while (cr != CH32EOF);
	if (Str__len(key) > 0) 
{
#line 144 "services/html-module/Chapter 2/Localisation.w"
	Str__trim_white_space(value);
	Str__trim_all_white_space_at_end(value);
	if (Str__len(value) == 0) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "key '%%%S' has no text", key);
		Localisation__error(localisation_file, line, col, err);
		DISCARD_TEXT(err)
	} else {
		Localisation__define(D, key, value);
	}

}
#line 111 "services/html-module/Chapter 2/Localisation.w"
;
	DISCARD_TEXT(key)
	DISCARD_TEXT(value)
	fclose(Input_File);
	return TRUE;
}

#line 160 "services/html-module/Chapter 2/Localisation.w"
void Localisation__error(filename *F, int line, int col, text_stream *err) {
	LOG("Localisation file error: %f, line %d:%d: %S\n",
		F, line, col, err);
}

#line 196 "services/html-module/Chapter 2/Localisation.w"
void Localisation__bold(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key) {
	WRITE("<b>"); Localisation__roman(OUT, D, key); WRITE("</b>");
}

#line 200 "services/html-module/Chapter 2/Localisation.w"
void Localisation__italic(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key) {
	WRITE("<i>"); Localisation__roman(OUT, D, key); WRITE("</i>");
}

#line 204 "services/html-module/Chapter 2/Localisation.w"
void Localisation__roman(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 206 "services/html-module/Chapter 2/Localisation.w"
;
	Localisation__write_general(OUT, D, key, vals);
}

#line 211 "services/html-module/Chapter 2/Localisation.w"
void Localisation__bold_t(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1) {
	WRITE("<b>"); Localisation__roman_t(OUT, D, key, val1); WRITE("</b>");
}
void Localisation__italic_t(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1) {
	WRITE("<i>"); Localisation__roman_t(OUT, D, key, val1); WRITE("</i>");
}
void Localisation__roman_t(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 222 "services/html-module/Chapter 2/Localisation.w"
;
	vals[1] = val1;
	Localisation__write_general(OUT, D, key, vals);
}

#line 228 "services/html-module/Chapter 2/Localisation.w"
void Localisation__roman_i(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	int val1) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 231 "services/html-module/Chapter 2/Localisation.w"
;
	TEMPORARY_TEXT(f1)
	WRITE_TO(f1, "%d", val1);
	vals[1] = f1;
	Localisation__write_general(OUT, D, key, vals);
	DISCARD_TEXT(f1)
}

#line 240 "services/html-module/Chapter 2/Localisation.w"
void Localisation__bold_tt(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1, text_stream *val2) {
	WRITE("<b>"); Localisation__roman_tt(OUT, D, key, val1, val2); WRITE("</b>");
}
void Localisation__italic_tt(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1, text_stream *val2) {
	WRITE("<i>"); Localisation__roman_tt(OUT, D, key, val1, val2); WRITE("</i>");
}
void Localisation__roman_tt(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1, text_stream *val2) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 251 "services/html-module/Chapter 2/Localisation.w"
;
	vals[1] = val1; vals[2] = val2;
	Localisation__write_general(OUT, D, key, vals);
}

#line 257 "services/html-module/Chapter 2/Localisation.w"
void Localisation__roman_ii(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	int val1, int val2) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 260 "services/html-module/Chapter 2/Localisation.w"
;
	TEMPORARY_TEXT(f1)
	TEMPORARY_TEXT(f2)
	WRITE_TO(f1, "%d", val1);
	WRITE_TO(f2, "%d", val2);
	vals[1] = f1; vals[2] = f2;
	Localisation__write_general(OUT, D, key, vals);
	DISCARD_TEXT(f1)
	DISCARD_TEXT(f2)
}

#line 272 "services/html-module/Chapter 2/Localisation.w"
void Localisation__roman_ti(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1, int val2) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 275 "services/html-module/Chapter 2/Localisation.w"
;
	TEMPORARY_TEXT(f2)
	WRITE_TO(f2, "%d", val2);
	vals[1] = val1; vals[2] = f2;
	Localisation__write_general(OUT, D, key, vals);
	DISCARD_TEXT(f2)
}

#line 284 "services/html-module/Chapter 2/Localisation.w"
void Localisation__roman_it(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	int val1, text_stream *val2) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 287 "services/html-module/Chapter 2/Localisation.w"
;
	TEMPORARY_TEXT(f1)
	WRITE_TO(f1, "%d", val1);
	vals[1] = f1; vals[2] = val2;
	Localisation__write_general(OUT, D, key, vals);
	DISCARD_TEXT(f1)
}

#line 296 "services/html-module/Chapter 2/Localisation.w"
void Localisation__write_ttt(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	text_stream *val1, text_stream *val2, text_stream *val3) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 299 "services/html-module/Chapter 2/Localisation.w"
;
	vals[1] = val1; vals[2] = val2; vals[3] = val3;
	Localisation__write_general(OUT, D, key, vals);
}

#line 305 "services/html-module/Chapter 2/Localisation.w"
void Localisation__write_iti(OUTPUT_STREAM, localisation_dictionary *D, text_stream *key,
	int val1, text_stream *val2, int val3) {
	text_stream *vals[10];
	
{
#line 320 "services/html-module/Chapter 2/Localisation.w"
	for (int i=0; i<10; i++) vals[i] = NULL;

}
#line 308 "services/html-module/Chapter 2/Localisation.w"
;
	TEMPORARY_TEXT(f1)
	TEMPORARY_TEXT(f3)
	WRITE_TO(f1, "%d", val1);
	WRITE_TO(f3, "%d", val3);
	vals[1] = f1; vals[2] = val2; vals[3] = f3;
	Localisation__write_general(OUT, D, key, vals);
	DISCARD_TEXT(f1)
	DISCARD_TEXT(f3)
}

#line 328 "services/html-module/Chapter 2/Localisation.w"
void Localisation__write_general(OUTPUT_STREAM, localisation_dictionary *D,
	text_stream *key, text_stream **vals) {
	text_stream *prototype = Localisation__read(D, key);
	int italics_open = FALSE;
	for (int i=0; i<Str__len(prototype); i++) {
		inchar32_t c = Str__get_at(prototype, i);
		switch (c) {
			case '*': {
				inchar32_t nc = Str__get_at(prototype, i+1);
				int n = ((int) nc - (int) '0');
				if ((n >= 0) && (n <= 9)) WRITE("%S", vals[n]);
				else PUT(nc);
				i++;
				break;
			}
			case '|':
				if (italics_open) WRITE("</i>");
				HTML_TAG("br");
				WRITE("<i>"); italics_open = TRUE; break;
			case '<': {
				TEMPORARY_TEXT(link)
				i++;
				while ((i<Str__len(prototype)) && (Str__get_at(prototype, i) != '>'))
					PUT_TO(link, Str__get_at(prototype, i++));
				if (Characters__isupper(Str__get_at(link, 0))) {
					WRITE("&nbsp;");
					DocReferences__link(OUT, link);
				} else {
					WRITE("<%S>", link);
				}
				DISCARD_TEXT(link)
				break;
			}
			default:
				PUT(c);
				break;
		}
	}
	if (italics_open) WRITE("</i>");
}
