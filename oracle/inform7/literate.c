/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 14 "inweb/literate-module/Chapter 1/Literate Module.w"
void LiterateModule__start(void) {
}

#line 17 "inweb/literate-module/Chapter 1/Literate Module.w"
void LiterateModule__end(void) {
}

#line 29 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__write_type(OUTPUT_STREAM, int t) {
	switch (t) {
		case MISCELLANY_WCLTYPE:  WRITE("Miscellany"); break;
		case COLONY_WCLTYPE:      WRITE("Colony"); break;
		case WEB_WCLTYPE:         WRITE("Web"); break;
		case LANGUAGE_WCLTYPE:    WRITE("Language"); break;
		case NOTATION_WCLTYPE:    WRITE("Notation"); break;
		case NAVIGATION_WCLTYPE:  WRITE("Navigation"); break;
		case PATTERN_WCLTYPE:     WRITE("Pattern"); break;
		case CONVENTIONS_WCLTYPE: WRITE("Conventions"); break;
		default:                  WRITE("<unknown-declaration-type>"); break;
	}
}

#line 47 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__can_contain(int outer_type, int type) {
	switch (outer_type) {
		case MISCELLANY_WCLTYPE:
			if (type != MISCELLANY_WCLTYPE) return TRUE;
			break;
		case COLONY_WCLTYPE:
			if ((type != MISCELLANY_WCLTYPE) && (type != COLONY_WCLTYPE)) return TRUE;
			break;
		case WEB_WCLTYPE:
			if ((type == LANGUAGE_WCLTYPE) || (type == NOTATION_WCLTYPE) || (type == CONVENTIONS_WCLTYPE)) return TRUE;
			break;
		case LANGUAGE_WCLTYPE:
		case NOTATION_WCLTYPE:
			if (type == CONVENTIONS_WCLTYPE) return TRUE;
			break;
	}
	return FALSE;
}

#line 91 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__new(int type) {
	wcl_declaration *D = CREATE(wcl_declaration);
	D->declaration_type = type;
	D->modifier = NO_WCLMODIFIER;
	D->inbuilt = FALSE;
	D->name = Str__new();
	D->closure_column = 0;
	D->declaration_position = TextFiles__nowhere();
	D->body_position = TextFiles__nowhere();
	D->declaration_lines = NEW_LINKED_LIST(text_stream);
	D->surplus_lines = NEW_LINKED_LIST(text_stream);
	D->declarations = NEW_LINKED_LIST(wcl_declaration);
	D->errors = NEW_LINKED_LIST(wcl_error);
	D->scope = NULL; 
	D->object_declared = NULL_GENERAL_POINTER;
	D->associated_path = NULL;
	D->associated_file = NULL;
	D->external_resources_loaded = FALSE;
	return D;
}

#line 112 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__flag_as_inbuilt(wcl_declaration *C) {
	C->inbuilt = TRUE;
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, C->declarations)
		WCL__flag_as_inbuilt(X);
}

#line 123 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__place_within(wcl_declaration *C, wcl_declaration *P) {
	ADD_TO_LINKED_LIST(C, wcl_declaration, P->declarations);
	C->scope = P;
}

#line 134 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__merge_within(wcl_declaration *D, wcl_declaration *M) {
	if (D == NULL) return;
	if (D->declaration_type == MISCELLANY_WCLTYPE) {
		wcl_declaration *X;
		LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations)
			WCL__merge_within(X, M);
	} else {
		if (WCL__can_contain(M->declaration_type, D->declaration_type))
			WCL__place_within(D, M);
		else PRINT("Nope! %d, %d\n", M->declaration_type, D->declaration_type);
	}
}

#line 156 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_error *WCL__error(wcl_declaration *D, text_file_position *tfp, text_stream *msg) {
	wcl_error *E = CREATE(wcl_error);
	E->tfp = *tfp;
	E->message = Str__duplicate(msg);
	ADD_TO_LINKED_LIST(E, wcl_error, D->errors);
	return E;
}

#line 167 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__report_errors(wcl_declaration *D) {
	wcl_error *E;
	LOOP_OVER_LINKED_LIST(E, wcl_error, D->errors) {
		Errors__in_text_file_S(E->message, &(E->tfp));
		#ifdef THIS_IS_INWEB
		no_inweb_errors++;
		#endif
	}
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations)
		WCL__report_errors(X);
}

#line 184 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__count_errors(wcl_declaration *D) {
	int no_errors = 0;
	if (D) {
		no_errors += LinkedLists__len(D->errors);
		wcl_declaration *X;
		LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations)
			no_errors += WCL__count_errors(X);
	}
	return no_errors;
}

#line 195 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__is_correct(wcl_declaration *D) {
	if (WCL__count_errors(D) == 0) return TRUE;
	return FALSE;
}

#line 200 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__is_incorrect(wcl_declaration *D) {
	if (WCL__count_errors(D) > 0) return TRUE;
	return FALSE;
}

#line 215 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__check_name(wcl_declaration *D, text_stream *supposed_name) {
	if (Str__len(D->name) == 0) {
		WRITE_TO(D->name, "%S", supposed_name);
		return TRUE;
	}
	if (Str__eq_insensitive(D->name, supposed_name)) return TRUE;
	return FALSE;
}

#line 231 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_for_type_only(filename *F, int presumed) {
	wcl_declaration *D = WCL__read_for_type_only_forgivingly(F, presumed);
	int N = WCL__count_errors(D);
	if (N == 1) WRITE_TO(STDERR, "An error was found in the WCL file %f:\n", F);
	if (N > 1) WRITE_TO(STDERR, "Errors were found in the WCL file %f:\n", F);
	WCL__report_errors(D);
	if (N > 0) D = NULL;
	return D;
}

#line 262 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_for_type_only_forgivingly(filename *F, int presumed) {
	wcl_declaration *D = WCL__new(MISCELLANY_WCLTYPE);
	D->closure_column = -1;
	D->declaration_position = TextFiles__at(F, 1);
	D->body_position = TextFiles__at(F, 1);
	wcl_scanner scanner;
	scanner.D = D;
	scanner.margin = -1;
	TextFiles__read(F, FALSE, "can't open web control language file",
		TRUE, WCL__read_line, NULL, (void *) (&scanner));
	
{
#line 282 "inweb/literate-module/Chapter 1/Web Control Language.w"
	for (wcl_declaration *X = scanner.D; X; X = X->scope)
		if (X != D)
			WCL__error(X->scope, &(X->declaration_position),
				TL_IS_3844);

}
#line 272 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	
{
#line 292 "inweb/literate-module/Chapter 1/Web Control Language.w"
	if (presumed != MISCELLANY_WCLTYPE) {
		int forbid_assumption = FALSE;
		wcl_declaration *X;
		LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations)
			if (WCL__can_contain(presumed, X->declaration_type) == FALSE)
				forbid_assumption = TRUE;
		if (forbid_assumption == FALSE) {
			D->declaration_type = presumed;
			if ((presumed == WEB_WCLTYPE) && (WCL__contents_page_file(F) == FALSE))
				D->modifier = PAGE_WCLMODIFIER;
		}
	}

}
#line 273 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	
{
#line 306 "inweb/literate-module/Chapter 1/Web Control Language.w"
	if ((LinkedLists__len(D->declarations) == 1) &&
		(LinkedLists__len(D->errors) == 0) &&
		(LinkedLists__len(D->declaration_lines) == 0) &&
		(LinkedLists__len(D->surplus_lines) == 0)) {
		wcl_declaration *X, *first_X = NULL;
		LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations)
			if (first_X == NULL) first_X = X;
		D = first_X; D->scope = NULL;
	}

}
#line 274 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	
{
#line 317 "inweb/literate-module/Chapter 1/Web Control Language.w"
	if (D->declaration_type == MISCELLANY_WCLTYPE) {
		if ((LinkedLists__len(D->declaration_lines) > 0) ||
			(LinkedLists__len(D->surplus_lines) > 0)) {
			TEMPORARY_TEXT(msg)
			WRITE_TO(msg, "file contains %d line(s) outside of braced definitions",
				LinkedLists__len(D->declaration_lines) + LinkedLists__len(D->surplus_lines));
			WCL__error(D, &(D->declaration_position), msg);
			DISCARD_TEXT(msg)
			D->declaration_lines = NEW_LINKED_LIST(text_stream);
			D->surplus_lines = NEW_LINKED_LIST(text_stream);
		}
	}

}
#line 275 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	D->scope = NULL;
	D->associated_file = F;
	return D;
}

#line 334 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__read_line(text_stream *line, text_file_position *tfp, void *v_state) {
	wcl_scanner *scanner = (wcl_scanner *) v_state;
	int skip_line = FALSE;

	TEMPORARY_TEXT(tail)
	int spaces = 0;
	
{
#line 375 "inweb/literate-module/Chapter 1/Web Control Language.w"
	int past_head = FALSE;
	LOOP_THROUGH_TEXT(pos, line) {
		inchar32_t c = Str__get(pos);
		if (past_head == FALSE) {
			if (c == ' ') { spaces++; continue; }
			if (c == '\t') { spaces = 4*(spaces/4) + 4; continue; }
		}
		past_head = TRUE;
		PUT_TO(tail, c);
	}

}
#line 340 "inweb/literate-module/Chapter 1/Web Control Language.w"
;

	TEMPORARY_TEXT(trimmed)
	if (Str__begins_with(line, TL_IS_3845)) skip_line = TRUE;
	else if (Str__len(tail) > 0) 
{
#line 408 "inweb/literate-module/Chapter 1/Web Control Language.w"
	int required_margin = scanner->D->closure_column;
	if (scanner->margin >= 0) required_margin = scanner->margin;
	if (scanner->margin == -1) scanner->margin = spaces;
	if (spaces == scanner->D->closure_column) {
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, tail, U"} *")) {
			scanner->D = scanner->D->scope;
			skip_line = TRUE;
			scanner->margin = spaces;
			required_margin = spaces;
		}
		Regexp__dispose_of(&mr);
	}
	if (spaces < required_margin) 
{
#line 432 "inweb/literate-module/Chapter 1/Web Control Language.w"
	TEMPORARY_TEXT(msg)
	WRITE_TO(msg, "line is indented %d char(s), but should be at least %d ",
		spaces, required_margin);
	WRITE_TO(msg, "to remain inside declaration which began at line %d and is still open",
		scanner->D->declaration_position.line_count);
	WCL__error(scanner->D, tfp, msg);
	DISCARD_TEXT(msg)

}
#line 421 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	while (spaces > scanner->margin) {
		spaces--; PUT_TO(trimmed, ' ');
	}
	WRITE_TO(trimmed, "%S", tail);

}
#line 344 "inweb/literate-module/Chapter 1/Web Control Language.w"
;

	if (spaces == scanner->margin) {
		int new_declaration_type = -1, new_declaration_modifier = NO_WCLMODIFIER;
		TEMPORARY_TEXT(name)
		
{
#line 450 "inweb/literate-module/Chapter 1/Web Control Language.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, trimmed, U"Colony { *"))
		new_declaration_type = COLONY_WCLTYPE;
	if (Regexp__match(&mr, trimmed, U"Colony \"(%c+)\" { *")) {
		new_declaration_type = COLONY_WCLTYPE; Str__copy(name, mr.exp[0]); }
	if (Regexp__match(&mr, trimmed, U"Web { *"))
		new_declaration_type = WEB_WCLTYPE;
	if (Regexp__match(&mr, trimmed, U"Web \"(%c+)\" { *")) {
		new_declaration_type = WEB_WCLTYPE; Str__copy(name, mr.exp[0]); }
	if (Regexp__match(&mr, trimmed, U"Language { *"))
		new_declaration_type = LANGUAGE_WCLTYPE;
	if (Regexp__match(&mr, trimmed, U"Language \"(%c+)\" { *")) {
		new_declaration_type = LANGUAGE_WCLTYPE; Str__copy(name, mr.exp[0]); }
	if (Regexp__match(&mr, trimmed, U"Notation { *"))
		new_declaration_type = NOTATION_WCLTYPE;
	if (Regexp__match(&mr, trimmed, U"Notation \"(%c+)\" { *")) {
		new_declaration_type = NOTATION_WCLTYPE; Str__copy(name, mr.exp[0]); }
	if (Regexp__match(&mr, trimmed, U"Navigation { *"))
		new_declaration_type = NAVIGATION_WCLTYPE;
	if (Regexp__match(&mr, trimmed, U"Navigation \"(%c+)\" { *")) {
		new_declaration_type = NAVIGATION_WCLTYPE; Str__copy(name, mr.exp[0]); }
	if (Regexp__match(&mr, trimmed, U"Pattern { *"))
		new_declaration_type = PATTERN_WCLTYPE;
	if (Regexp__match(&mr, trimmed, U"Pattern \"(%c+)\" { *")) {
		new_declaration_type = PATTERN_WCLTYPE; Str__copy(name, mr.exp[0]); }
	if (Regexp__match(&mr, trimmed, U"Conventions { *"))
		new_declaration_type = CONVENTIONS_WCLTYPE;
	if (Regexp__match(&mr, trimmed, U"Conventions \"(%c+)\" { *")) {
		new_declaration_type = CONVENTIONS_WCLTYPE; Str__copy(name, mr.exp[0]); }
	if (Regexp__match(&mr, trimmed, U"Page { *")) {
		new_declaration_type = WEB_WCLTYPE;
		new_declaration_modifier = PAGE_WCLMODIFIER;
	}
	if (Regexp__match(&mr, trimmed, U"Page \"(%c+)\" { *")) {
		new_declaration_type = WEB_WCLTYPE; Str__copy(name, mr.exp[0]);
		new_declaration_modifier = PAGE_WCLMODIFIER;
	}
	Regexp__dispose_of(&mr);

}
#line 349 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
		if (new_declaration_type != -1) {
			int outer_type = scanner->D->declaration_type;
			if (WCL__can_contain(outer_type, new_declaration_type) == FALSE)
				
{
#line 441 "inweb/literate-module/Chapter 1/Web Control Language.w"
	TEMPORARY_TEXT(message)
	WRITE_TO(message, "a ");
	WCL__write_type(message, new_declaration_type);
	WRITE_TO(message, " cannot be put inside a ");
	WCL__write_type(message, outer_type);
	WCL__error(scanner->D, tfp, message);
	DISCARD_TEXT(message)

}
#line 353 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
			wcl_declaration *ND;
			
{
#line 490 "inweb/literate-module/Chapter 1/Web Control Language.w"
	ND = WCL__new(new_declaration_type);
	ND->modifier = new_declaration_modifier;
	if (Str__len(name) > 0) ND->name = Str__duplicate(name);
	ND->closure_column = scanner->margin;
	ND->declaration_position = *tfp;
	ND->body_position = *tfp; ND->body_position.line_count++;
	if (ND->body_position.line_count < 1) ND->body_position.line_count = 1;

}
#line 355 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
			WCL__place_within(ND, scanner->D);
			scanner->D = ND;
			scanner->margin = -1; 
			skip_line = TRUE;
		}
	}

	if (skip_line == FALSE) 
{
#line 499 "inweb/literate-module/Chapter 1/Web Control Language.w"
	linked_list *list = scanner->D->declaration_lines;
	if (LinkedLists__len(scanner->D->declarations) > 0) list = scanner->D->surplus_lines;
	if ((Str__is_whitespace(trimmed) == FALSE) || (LinkedLists__len(list) > 0))
		ADD_TO_LINKED_LIST(Str__duplicate(trimmed), text_stream, list);

}
#line 363 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	DISCARD_TEXT(tail)
	DISCARD_TEXT(trimmed)
}

#line 517 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__parse_declarations_throwing_errors(wcl_declaration *D) {
	WCL__parse_declarations(D);
	if (WCL__is_incorrect(D)) WCL__report_errors(D);
}

#line 522 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__parse_declarations(wcl_declaration *D) {
	WCL__parse_declarations_r(D, 1);
	WCL__parse_declarations_r(D, 2);
	WCL__resolve_r(D);
}

#line 528 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__parse_declarations_r(wcl_declaration *D, int pass) {
	if ((D) && (WCL__is_correct(D))) {
		wcl_declaration *X;
		LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations)
			WCL__parse_declarations_r(X, pass);
		switch (D->declaration_type) {
			case COLONY_WCLTYPE:     if (pass == 1) Colonies__parse_declaration(D); break;
			case LANGUAGE_WCLTYPE:   if (pass == 1) Languages__parse_declaration(D); break;
			case NAVIGATION_WCLTYPE: if (pass == 1) Colonies__parse_nav_declaration(D); break;
			case NOTATION_WCLTYPE:   if (pass == 1) WebNotation__parse_declaration(D); break;
			case PATTERN_WCLTYPE:    if (pass == 1) Patterns__parse_declaration(D); break;
			case WEB_WCLTYPE:        if (pass == 2) WebStructure__parse_declaration(D); break;
			case CONVENTIONS_WCLTYPE: if (pass == 2) Conventions__parse_declaration(D); break;
		}
	}
}

#line 545 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__resolve_r(wcl_declaration *D) {
	if ((D) && (WCL__is_correct(D))) {
		wcl_declaration *X;
		LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations)
			WCL__resolve_r(X);
		switch (D->declaration_type) {
			case COLONY_WCLTYPE:     Colonies__resolve_declaration(D); break;
			case LANGUAGE_WCLTYPE:   Languages__resolve_declaration(D); break;
			case NAVIGATION_WCLTYPE: Colonies__resolve_nav_declaration(D); break;
			case NOTATION_WCLTYPE:   WebNotation__resolve_declaration(D); break;
			case PATTERN_WCLTYPE:    Patterns__resolve_declaration(D); break;
			case WEB_WCLTYPE:        WebStructure__resolve_declaration(D); break;
			case CONVENTIONS_WCLTYPE: Conventions__resolve_declaration(D); break;
		}
	}
}

#line 571 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__global_resources_declaration(void) {
	static wcl_declaration *global_WCL_resources = NULL;
	if (global_WCL_resources == NULL)
		global_WCL_resources = WCL__new(MISCELLANY_WCLTYPE);
	return global_WCL_resources;
}

#line 578 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__make_global(wcl_declaration *resources) {
	WCL__merge_within(resources, WCL__global_resources_declaration());
}

#line 586 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__global_resources(void) {
	static pathname *last_known_resources = NULL;
	pathname *resources = Pathnames__path_to_LP_resources();
	if ((resources) && (resources != last_known_resources)) {
		last_known_resources = resources;
		WCL__merge_resources_from_path(resources, WCL__global_resources_declaration(), TRUE);
	}
	return WCL__global_resources_declaration();
}

#line 599 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__make_resources_at_path_global(pathname *P) {
	if (WCL__make_potential_pattern_global(P)) return;
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) {
			filename *F = Filenames__in(P, leafname);
			WCL__make_resources_at_file_global(F);
		} else {
			TEMPORARY_TEXT(subdir)
			Str__copy(subdir, leafname);
			Str__delete_last_character(subdir);
			pathname *Q = Pathnames__down(P, subdir);
			WCL__make_potential_pattern_global(Q);
			DISCARD_TEXT(subdir)
		}
	}
}

#line 618 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__make_potential_pattern_global(pathname *P) {
	text_stream *dirname = Pathnames__directory_name(P);
	if (Str__eq_insensitive(dirname, TL_IS_3846)) {
		int n = 0;
		linked_list *L = Directories__listing(P);
		text_stream *leafname;
		LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
			if (Platform__is_folder_separator(Str__get_last_char(leafname))) {
				TEMPORARY_TEXT(subdir)
				Str__copy(subdir, leafname);
				Str__delete_last_character(subdir);
				pathname *Q = Pathnames__down(P, subdir);
				if (WCL__make_potential_pattern_global(Q)) n++;
				DISCARD_TEXT(subdir)
			}
		}
		if (n > 0) return TRUE;
	}
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%S.inweb", dirname);
	filename *F = Filenames__in(P, name);
	DISCARD_TEXT(name)
	if (TextFiles__exists(F)) {
		wcl_declaration *M = WCL__make_resources_at_file_global(F);
		if (M->declaration_type == PATTERN_WCLTYPE) return TRUE;
	}
	return FALSE;
}

#line 650 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__make_resources_at_file_global(filename *F) {
	wcl_declaration *D = WCL__read_anything(F);
	if (D) WCL__make_global(D);
	return D;
}

#line 662 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__search_scope(wcl_declaration *D) {
	if ((D->scope == NULL) && (D->declaration_type == WEB_WCLTYPE)) {
		ls_colony_member *CM = Colonies__find_ls_colony_member(RETRIEVE_POINTER_ls_web(D->object_declared));
		if (CM) D->scope = CM->owner->declaration;
	}
	return D->scope;
}

#line 679 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__resolve_resource(wcl_declaration *D, int type, text_stream *name) {
	wcl_declaration *result = NULL;
	WCL__resolve_resource_inner(D, type, name, &result, NULL);
	return result;
}

#line 689 "inweb/literate-module/Chapter 1/Web Control Language.w"
linked_list *WCL__list_resources(wcl_declaration *D, int type, text_stream *name) {
	linked_list *results = NEW_LINKED_LIST(wcl_declaration);
	WCL__resolve_resource_inner(D, type, name, NULL, results);
	return results;
}

#line 699 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__resolve_resource_inner(wcl_declaration *D, int type, text_stream *name,
	wcl_declaration **result, linked_list *results) {
	wcl_declaration *S;
	for (S = D; S; S = WCL__search_scope(S)) {
		
{
#line 715 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, S->declarations) {
		if ((Str__len(name) == 0) || (Str__eq_insensitive(name, X->name)))
			if ((type == -1) || (X->declaration_type == type)) {
				if (result) { *result = X; return; }
				if (results) { ADD_TO_LINKED_LIST(X, wcl_declaration, results); }
			}
	}

}
#line 703 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
		if ((S) && (S->declaration_type == WEB_WCLTYPE) && (S->associated_path) &&
			(S->external_resources_loaded == FALSE)) {
			WCL__merge_resources_from_path(S->associated_path, S, FALSE);
			S->external_resources_loaded = TRUE;
			
{
#line 715 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, S->declarations) {
		if ((Str__len(name) == 0) || (Str__eq_insensitive(name, X->name)))
			if ((type == -1) || (X->declaration_type == type)) {
				if (result) { *result = X; return; }
				if (results) { ADD_TO_LINKED_LIST(X, wcl_declaration, results); }
			}
	}

}
#line 708 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
		}
	}
	S = WCL__global_resources(); 
{
#line 715 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, S->declarations) {
		if ((Str__len(name) == 0) || (Str__eq_insensitive(name, X->name)))
			if ((type == -1) || (X->declaration_type == type)) {
				if (result) { *result = X; return; }
				if (results) { ADD_TO_LINKED_LIST(X, wcl_declaration, results); }
			}
	}

}
#line 711 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
}

#line 728 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__write_sorted_list_of_resources(OUTPUT_STREAM, ls_web *W, int type) {
	WCL__write_sorted_list_of_declaration_resources(OUT, W?(W->declaration):NULL, type);
}

#line 732 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__write_sorted_list_of_declaration_resources(OUTPUT_STREAM, wcl_declaration *OD, int type) {
	linked_list *L = WCL__list_resources(OD, type, NULL);
	int N = LinkedLists__len(L);
	wcl_declaration **sorted_table =
		Memory__calloc(N, (int) sizeof(wcl_declaration *), ARRAY_SORTING_MREASON);

	int i=0;
	wcl_declaration *D;
	LOOP_OVER_LINKED_LIST(D, wcl_declaration, L) sorted_table[i++] = D;

	qsort(sorted_table, (size_t) N, sizeof(wcl_declaration *), WCL__compare_names);

	textual_table *T = TextualTables__new_table();
	WRITE_TO(TextualTables__next_cell(T), "name");
	WRITE_TO(TextualTables__next_cell(T), "resource type");
	WRITE_TO(TextualTables__next_cell(T), "source");

	wcl_declaration *PD = NULL;
	for (int i=0; i<N; i++) {
		wcl_declaration *D = sorted_table[i];
		if (D != PD) {
			TextualTables__begin_row(T);
			if (Str__len(D->name) == 0) WRITE_TO(TextualTables__next_cell(T), "(nameless)");
			else WRITE_TO(TextualTables__next_cell(T), "%S", D->name);
			WCL__write_type(TextualTables__next_cell(T), D->declaration_type);
			if (D->inbuilt) {
				WRITE_TO(TextualTables__next_cell(T), "(built in)");
			} else if ((D->declaration_type == PATTERN_WCLTYPE) && (D->associated_file)) {
				WRITE_TO(TextualTables__next_cell(T), "%p", Pathnames__up(Filenames__up(D->associated_file)));
			} else if (D->associated_file) {
				WRITE_TO(TextualTables__next_cell(T), "%f", D->associated_file);
			} else {
				WRITE_TO(TextualTables__next_cell(T), "%f, line %d",
					D->declaration_position.text_file_filename,
					D->declaration_position.line_count);
			}
		}
		PD = D;
	}
	TextualTables__tabulate(OUT, T);
	Memory__I7_free(sorted_table, ARRAY_SORTING_MREASON, N*((int) sizeof(wcl_declaration *)));
}

#line 776 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__compare_names(const void *ent1, const void *ent2) {
	const wcl_declaration *D1 = *((const wcl_declaration **) ent1);
	const wcl_declaration *D2 = *((const wcl_declaration **) ent2);
	int delta = D1->declaration_type - D2->declaration_type;
	if (delta != 0) return delta;
	text_stream *tx1 = D1->name;
	text_stream *tx2 = D2->name;
	return Str__cmp_insensitive(tx1, tx2);
}

#line 794 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__merge_resources_from_path(pathname *RP, wcl_declaration *M, int flag) {
	int presumption = MISCELLANY_WCLTYPE;
	filename *F = Filenames__in(RP, TL_IS_3847);
	if (TextFiles__exists(F)) 
{
#line 831 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *D = WCL__read_presumption(F, presumption);
	if (D) {
		if (flag) WCL__flag_as_inbuilt(D);
		WCL__merge_within(D, M);
	}

}
#line 797 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	pathname *P = Pathnames__down(RP, TL_IS_3848);
	
{
#line 814 "inweb/literate-module/Chapter 1/Web Control Language.w"
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) {
			filename *F = Filenames__in(P, leafname);
			
{
#line 831 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *D = WCL__read_presumption(F, presumption);
	if (D) {
		if (flag) WCL__flag_as_inbuilt(D);
		WCL__merge_within(D, M);
	}

}
#line 819 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
		}
	}

}
#line 799 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	presumption = LANGUAGE_WCLTYPE;
	P = Pathnames__down(RP, TL_IS_3849);
	
{
#line 814 "inweb/literate-module/Chapter 1/Web Control Language.w"
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) {
			filename *F = Filenames__in(P, leafname);
			
{
#line 831 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *D = WCL__read_presumption(F, presumption);
	if (D) {
		if (flag) WCL__flag_as_inbuilt(D);
		WCL__merge_within(D, M);
	}

}
#line 819 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
		}
	}

}
#line 802 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	P = Pathnames__down(RP, TL_IS_3850);
	
{
#line 814 "inweb/literate-module/Chapter 1/Web Control Language.w"
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) {
			filename *F = Filenames__in(P, leafname);
			
{
#line 831 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *D = WCL__read_presumption(F, presumption);
	if (D) {
		if (flag) WCL__flag_as_inbuilt(D);
		WCL__merge_within(D, M);
	}

}
#line 819 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
		}
	}

}
#line 804 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	presumption = NOTATION_WCLTYPE;
	P = Pathnames__down(RP, TL_IS_3851);
	
{
#line 814 "inweb/literate-module/Chapter 1/Web Control Language.w"
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) {
			filename *F = Filenames__in(P, leafname);
			
{
#line 831 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *D = WCL__read_presumption(F, presumption);
	if (D) {
		if (flag) WCL__flag_as_inbuilt(D);
		WCL__merge_within(D, M);
	}

}
#line 819 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
		}
	}

}
#line 807 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	presumption = PATTERN_WCLTYPE;
	P = Pathnames__down(RP, TL_IS_3852);
	
{
#line 824 "inweb/literate-module/Chapter 1/Web Control Language.w"
	wcl_declaration *PM = Patterns__parse_directory(P);
	if (PM) {
		if (flag) WCL__flag_as_inbuilt(PM);
		WCL__merge_within(PM, M);
	}

}
#line 810 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
}

#line 854 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_inner(pathname *P, filename *F, int presumed, int checking) {
	wcl_declaration *D = WCL__read_for_type_only(F, presumed);
	if (D == NULL) return NULL;
	D->associated_path = P;
	if (WCL__is_incorrect(D)) return NULL;
	if ((checking) && (D->declaration_type != presumed)) {
		text_file_position tfp = TextFiles__at(F, 1);
		TEMPORARY_TEXT(message)
		WRITE_TO(message, "file does not consist of a single ");
		WCL__write_type(message, presumed);
		WRITE_TO(message, " declaration");
		WCL__error(D, &tfp, message);
	}
	WCL__parse_declarations_throwing_errors(D);
	if (WCL__is_incorrect(D)) return NULL;
	return D;
}

#line 875 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_just_one(filename *F, int presumed) {
	return WCL__read_inner(NULL, F, presumed, TRUE);
}

#line 883 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_anything(filename *F) {
	return WCL__read_presumption(F, MISCELLANY_WCLTYPE);
}

#line 890 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_presumption(filename *F, int presumed) {
	return WCL__read_inner(NULL, F, presumed, FALSE);
}

#line 906 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_web_or_halt(pathname *P, filename *F, wcl_declaration *D) {
	if (D) {
		WCL__parse_declarations_throwing_errors(D);
		if (WCL__is_incorrect(D)) D = NULL;
	} else {
		D = WCL__read_web(P, F);
	}
	if (D == NULL) {
		if (P) Errors__fatal_with_path("unable to read this web", P);
		else if (F) Errors__fatal_with_file("unable to read this web", F);
		else Errors__fatal("unable to read web");
	}
	return D;
}

#line 921 "inweb/literate-module/Chapter 1/Web Control Language.w"
int WCL__contents_page_file(filename *F) {
	int conts = FALSE;
	TEMPORARY_TEXT(extension)
	Filenames__write_extension(extension, F);
	if ((Str__eq_insensitive(extension, TL_IS_3853)) ||
		(Str__eq_insensitive(Filenames__get_leafname(F), TL_IS_3854)) ||
		(Str__eq_insensitive(Filenames__get_leafname(F), TL_IS_3855)))
		conts = TRUE;
	DISCARD_TEXT(extension)
	return conts;
}

#line 933 "inweb/literate-module/Chapter 1/Web Control Language.w"
wcl_declaration *WCL__read_web(pathname *P, filename *F) {
	filename *WCL_file = NULL;
	pathname *web_directory = NULL;
	if ((F) && (TextFiles__exists(F))) {
		if (WCL__contents_page_file(F)) {
			web_directory = Filenames__up(F);
			WCL_file = F;
		}
	} else if (P) {
		web_directory = P;
		WCL_file = Filenames__in(P, TL_IS_3856);
		if (TextFiles__exists(WCL_file) == FALSE)
			WCL_file = Filenames__in(P, TL_IS_3857);
		if (TextFiles__exists(WCL_file) == FALSE)
			WCL_file = Filenames__in(P, TL_IS_3858);
	} else internal_error("no location for web");

	wcl_declaration *D = NULL;
	if (web_directory) {
		D = WCL__read_inner(web_directory, WCL_file, WEB_WCLTYPE, TRUE);
		if (D) D->body_position = TextFiles__at(WCL_file, 1);
	} else {
		
{
#line 961 "inweb/literate-module/Chapter 1/Web Control Language.w"
	D = WCL__new(WEB_WCLTYPE);
	D->modifier = PAGE_WCLMODIFIER;
	D->associated_file = F;
	D->body_position = TextFiles__at(WCL_file, 1);
	wcl_scanner scanner;
	scanner.D = D;
	scanner.margin = -1;
	TextFiles__read(F, FALSE, "can't open web file",
		TRUE, WCL__simple_read_line, NULL, (void *) (&scanner));
	WCL__parse_declarations_throwing_errors(D);
	if (WCL__is_incorrect(D)) D = NULL;

}
#line 955 "inweb/literate-module/Chapter 1/Web Control Language.w"
;
	}
	return D;
}

#line 978 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__simple_read_line(text_stream *line, text_file_position *tfp, void *v_state) {
	wcl_scanner *scanner = (wcl_scanner *) v_state;
	linked_list *list = scanner->D->declaration_lines;
	if ((Str__is_whitespace(line) == FALSE) || (LinkedLists__len(list) > 0))
		ADD_TO_LINKED_LIST(Str__duplicate(line), text_stream, list);
}

#line 990 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__write(OUTPUT_STREAM, wcl_declaration *D) {
	WCL__write_r(OUT, D, FALSE);
}

#line 994 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__write_briefly(OUTPUT_STREAM, wcl_declaration *D) {
	WCL__write_r(OUT, D, TRUE);
}

#line 998 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__write_r(OUTPUT_STREAM, wcl_declaration *D, int briefly) {
	if (D == NULL) { WRITE("Null declaration\n"); return; }
	WCL__write_type(OUT, D->declaration_type);
	if (Str__len(D->name) > 0) WRITE(" \"%S\"", D->name);
	WRITE(" at %f, line %d\n",
		D->declaration_position.text_file_filename, D->declaration_position.line_count);
	if (LinkedLists__len(D->errors) > 0) {
		WRITE("Error(s):\n");
		INDENT;
		wcl_error *E;
		LOOP_OVER_LINKED_LIST(E, wcl_error, D->errors)
			WRITE("%f, line %d: error: %S\n",
				E->tfp.text_file_filename, E->tfp.line_count, E->message);
		OUTDENT;
	}
	if (briefly == FALSE) {
		if (LinkedLists__len(D->declaration_lines) > 0) {
			WRITE("Declaration:\n");
			INDENT;
			text_stream *S;
			LOOP_OVER_LINKED_LIST(S, text_stream, D->declaration_lines)
				WRITE("%S\n", S);
			OUTDENT;
		}
		if (LinkedLists__len(D->surplus_lines) > 0) {
			WRITE("Surplus matter:\n");
			INDENT;
			text_stream *S;
			LOOP_OVER_LINKED_LIST(S, text_stream, D->surplus_lines)
				WRITE("%S\n", S);
			OUTDENT;
		}
	}
	INDENT;
	wcl_declaration *SD;
	LOOP_OVER_LINKED_LIST(SD, wcl_declaration, D->declarations)
		WCL__write_r(OUT, SD, briefly);
	OUTDENT;
}

#line 1041 "inweb/literate-module/Chapter 1/Web Control Language.w"
void WCL__summarise(OUTPUT_STREAM, wcl_declaration *D) {
	if (D == NULL) { WRITE("Null declaration\n"); return; }
	WCL__write_type(OUT, D->declaration_type);
	if (Str__len(D->name) > 0) WRITE(" \"%S\"", D->name);
	WRITE(", ");
	if (LinkedLists__len(D->declaration_lines) > 0) {
		WRITE("%d line(s)", LinkedLists__len(D->declaration_lines));
	}
	if (LinkedLists__len(D->surplus_lines) > 0) {
		if (LinkedLists__len(D->declaration_lines) > 0) WRITE(" + ");
		WRITE("%d surplus", LinkedLists__len(D->surplus_lines));
	}
	if (LinkedLists__len(D->declaration_lines) + LinkedLists__len(D->surplus_lines) == 0)
		WRITE("empty");
	WRITE("\n");
	if (LinkedLists__len(D->errors) > 0) {
		WRITE("Error(s):\n");
		INDENT;
		wcl_error *E;
		LOOP_OVER_LINKED_LIST(E, wcl_error, D->errors)
			WRITE("%f, line %d: error: %S\n",
				E->tfp.text_file_filename, E->tfp.line_count, E->message);
		OUTDENT;
	}
	INDENT;
	wcl_declaration *SD;
	LOOP_OVER_LINKED_LIST(SD, wcl_declaration, D->declarations)
		WCL__summarise(OUT, SD);
	OUTDENT;
}

#line 57 "inweb/literate-module/Chapter 1/Colonies.w"
ls_colony_member *Colonies__new_member(text_stream *name, ls_colony *C, int ext) {
	ls_colony_member *CM = CREATE(ls_colony_member);
	CM->owner = C;
	CM->name = Str__duplicate(name);
	CM->path = Str__new();
	CM->internal_declaration = NULL;
	CM->weave_path = NULL;
	CM->home_leaf = Str__new();
	CM->default_pattern_name = Str__new();
	CM->external = ext;

	CM->loaded = NULL;
	CM->navigation_name = NULL;
	CM->navigation = NULL;
	CM->crumbs = NULL;
	CM->breadcrumb_tail = NEW_LINKED_LIST(breadcrumb_request);

	ADD_TO_LINKED_LIST(CM, ls_colony_member, C->members);
	return CM;
}

#line 85 "inweb/literate-module/Chapter 1/Colonies.w"
ls_colony_member *Colonies__find_ls_colony_member(ls_web *W) {
	ls_colony *C;
	LOOP_OVER(C, ls_colony) {
		ls_colony_member *CM;
		LOOP_OVER_LINKED_LIST(CM, ls_colony_member, C->members) {
			if (CM->loaded == W) return CM;
			if (CM->internal_declaration) {
				ls_web *CMW = RETRIEVE_POINTER_ls_web(CM->internal_declaration->object_declared);
				if (CMW == W) {
					CM->loaded = W;
					return CM;
				}
			} else {
				filename *F = Filenames__from_text(CM->path);
				if (((W->single_file) && (Filenames__eq_insensitive(W->single_file, F))) ||
					((W->contents_filename) && (Filenames__eq_insensitive(W->contents_filename, F)))) {
					CM->loaded = W;
					return CM;
				}
			}
		}
	}
	return NULL;
}

#line 110 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__fully_load(ls_colony *C) {
	ls_colony_member *CM;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, C->members)
		Colonies__fully_load_member(CM);
}

#line 116 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__fully_load_member(ls_colony_member *CM) {
	if (CM->loaded == NULL) {
		if (CM->internal_declaration) {
			ls_web *CMW = RETRIEVE_POINTER_ls_web(CM->internal_declaration->object_declared);
			CM->loaded = CMW;
		} else {
			filename *F = Filenames__from_text(CM->path);
			pathname *P = NULL;
			if (TextFiles__exists(F) == FALSE) P = Pathnames__from_text(CM->path);
			wcl_declaration *D = WCL__read_web(P, F);
			if (D) CM->loaded = RETRIEVE_POINTER_ls_web(D->object_declared);
		}
	}
}

#line 131 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__fully_load_contents(OUTPUT_STREAM, ls_colony *C) {
	Colonies__fully_load(C);
	WRITE("loading full literate source of all colony members: ");
	ls_colony_member *CM;
	int n = 0;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, C->members) {
		n++;
		if (n > 1) WRITE(" ");
		WRITE("[%d]", n);
		STREAM_FLUSH(OUT);
		WebStructure__read_fully(C, CM->loaded->declaration, FALSE, TRUE, FALSE);
	}
	WRITE("\n");
}

#line 149 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__website_feature(ls_colony *C, text_stream *feature, text_stream *value) {
	if (Str__eq(feature, TL_IS_3859)) {
		C->home = Str__new();
		Colonies__expand_relative_path(C->home, value, C);
	} else if (Str__eq(feature, TL_IS_3860)) {
		C->assets_path = Str__duplicate(value);
	} else {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "no such feature as '%S' in declaration of website", feature);
		Errors__fatal_with_text("%S", msg);
		DISCARD_TEXT(msg)
	}
}

#line 163 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__website_features(ls_colony *C, text_stream *features, text_file_position *tfp) {
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, features, U" *(%C+) \"(%c*?)\" *(%c*)")) {
		Colonies__website_feature(C, mr.exp[0], mr.exp[1]);
		Str__clear(features);
		Str__copy(features, mr.exp[2]);
	}
	if (Str__is_whitespace(features) == FALSE) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "unrecognised matter '%S' in declaration of website", features);
		Errors__fatal_with_text("%S", msg);
		DISCARD_TEXT(msg)
	}
	Regexp__dispose_of(&mr);
}

#line 179 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__member_feature(ls_colony_member *CM, text_stream *feature, text_stream *value) {
	if (Str__eq(feature, TL_IS_3861)) {
		Colonies__expand_relative_path(CM->path, value, CM->owner);
	} else if (Str__eq(feature, TL_IS_3862)) {
		Str__clear(CM->default_pattern_name);
		Str__copy(CM->default_pattern_name, value);
	} else if (Str__eq(feature, TL_IS_3863)) {
		CM->navigation_name = Str__duplicate(value);
	} else if (Str__eq(feature, TL_IS_3864)) {
		CM->crumbs = Str__duplicate(value);
	} else if (Str__eq(feature, TL_IS_3865)) {
		Str__clear(CM->home_leaf);
		CM->weave_path = Str__new();
		WRITE_TO(CM->weave_path, "%S", value);
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, CM->weave_path, U"(%c*)/(%c*?.%C+?)")) {
			Str__clear(CM->weave_path);
			Str__copy(CM->weave_path, mr.exp[0]);
			Str__copy(CM->home_leaf, mr.exp[1]);
		} else if (Regexp__match(&mr, CM->weave_path, U"(%c*?.%C+?)")) {
			Str__clear(CM->weave_path);
			Str__copy(CM->home_leaf, mr.exp[0]);
		}
		Regexp__dispose_of(&mr);
	} else {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "no such feature as '%S' in declaration of colony member '%S'",
			feature, CM->name);
		Errors__fatal_with_text("%S", msg);
		DISCARD_TEXT(msg)
	}
}

#line 212 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__member_features(ls_colony_member *CM, text_stream *features,
	colony_reader_state *crs, text_file_position *tfp) {
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, features, U" *(%C+) \"(%c*?)\" *(%c*)")) {
		Colonies__member_feature(CM, mr.exp[0], mr.exp[1]);
		Str__clear(features);
		Str__copy(features, mr.exp[2]);
	}
	if (Str__is_whitespace(features) == FALSE) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "unrecognised matter '%S' in declaration of colony member '%S'",
			features, CM->name);
		Errors__fatal_with_text("%S", msg);
		DISCARD_TEXT(msg)
	}
	Regexp__dispose_of(&mr);
	Colonies__member_complete(CM, crs, tfp);
}

#line 231 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__default_feature(text_stream *feature, text_stream *value, colony_reader_state *crs) {
	if (Str__eq(feature, TL_IS_3866)) {
		Errors__fatal("'at' cannot be set in the default settings");
	} else if (Str__eq(feature, TL_IS_3867)) {
		crs->pattern = Str__duplicate(value);
	} else if (Str__eq(feature, TL_IS_3868)) {
		crs->nav = Str__duplicate(value);
	} else if (Str__eq(feature, TL_IS_3869)) {
		crs->crumbs = Str__duplicate(value);
	} else if (Str__eq(feature, TL_IS_3870)) {
		Errors__fatal("'to' cannot be set in the default settings");
	} else {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "no such feature as '%S' the default settings", feature);
		Errors__fatal_with_text("%S", msg);
		DISCARD_TEXT(msg)
	}
}

#line 250 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__default_features(text_stream *features, colony_reader_state *crs, text_file_position *tfp) {
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, features, U" *(%C+) \"(%c*?)\" *(%c*)")) {
		Colonies__default_feature(mr.exp[0], mr.exp[1], crs);
		Str__clear(features);
		Str__copy(features, mr.exp[2]);
	}
	if (Str__is_whitespace(features) == FALSE) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "unrecognised matter '%S' in declaration of default settings",
			features);
		Errors__fatal_with_text("%S", msg);
		DISCARD_TEXT(msg)
	}
	Regexp__dispose_of(&mr);
}

#line 267 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__member_complete(ls_colony_member *CM, colony_reader_state *crs, text_file_position *tfp) {
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, CM->owner->declaration->declarations)
		if (X->declaration_type == WEB_WCLTYPE)
			if (Str__eq_insensitive(X->name, CM->name)) {
				CM->internal_declaration = X;
				if (Str__len(CM->path) > 0)
					Errors__with_text("colony member %S is defined inside the Colony declaration, so cannot be 'at' anywhere", CM->name);
				break;
			}

	if ((CM->internal_declaration == NULL) && (Str__len(CM->path) == 0)) {
		TEMPORARY_TEXT(at)
		WRITE_TO(at, "%S.inwebc", CM->name);
		Colonies__member_feature(CM, TL_IS_3871, at);
		DISCARD_TEXT(at)
	}

	if (CM->weave_path == NULL) {
		TEMPORARY_TEXT(to)
		WRITE_TO(to, "%S", CM->name);
		Colonies__member_feature(CM, TL_IS_3872, to);
		DISCARD_TEXT(to)
	}

	filename *F = NULL;
	pathname *P = NULL;
	if (CM->internal_declaration == NULL) {
		F = Filenames__from_text(CM->path);
		P = Pathnames__from_text(CM->path);
		if (TextFiles__exists(F)) P = NULL;
		else if (Directories__exists(P)) F = NULL;
		else Errors__with_text("colony member not found at %S", CM->path);
	}

	if (Str__len(CM->home_leaf) == 0) {
		if (CM->internal_declaration) {
			CM->home_leaf = Str__duplicate(TL_IS_3873);
		} else {
			if (F) {
				Str__clear(CM->home_leaf);
				Filenames__write_unextended_leafname(CM->home_leaf, F);
				WRITE_TO(CM->home_leaf, ".html");
			} else {
				CM->home_leaf = Str__duplicate(TL_IS_3874);
			}
		}
	}

	if (Str__len(CM->default_pattern_name) == 0)
		CM->default_pattern_name = Str__duplicate(crs->pattern);
	if ((Str__len(CM->navigation_name) == 0) && (Str__len(crs->nav) > 0))
		CM->navigation_name = Str__duplicate(crs->nav);

	match_results mr2 = Regexp__create_mr();
	TEMPORARY_TEXT(bc)
	if (CM->crumbs == NULL) CM->crumbs = Str__duplicate(crs->crumbs);
	WRITE_TO(bc, "%S", CM->crumbs);
	while (Regexp__match(&mr2, bc, U"(%c*?) > (%c*)")) {
		Colonies__add_crumb(CM->breadcrumb_tail, mr2.exp[0], tfp);
		Str__clear(bc); Str__copy(bc, mr2.exp[1]);
	}
	Colonies__add_crumb(CM->breadcrumb_tail, bc, tfp);
	DISCARD_TEXT(bc)
}

#line 345 "inweb/literate-module/Chapter 1/Colonies.w"
ls_colony *Colonies__load(filename *F) {
	wcl_declaration *D = WCL__read_just_one(F, COLONY_WCLTYPE);
	if (D == NULL) return NULL;
	return RETRIEVE_POINTER_ls_colony(D->object_declared);
}

#line 351 "inweb/literate-module/Chapter 1/Colonies.w"
ls_colony *Colonies__parse_declaration(wcl_declaration *D) {
	ls_colony *C = CREATE(ls_colony);
	C->declaration = D;
	C->members = NEW_LINKED_LIST(ls_colony_member);
	C->home = Str__new();
	C->redirect = NULL;
	Colonies__expand_relative_path(C->home, TL_IS_3875, C);
	C->assets_path = NULL;
	C->patterns_path = NULL;
	colony_reader_state crs;
	crs.D = D;
	crs.province = C;
	crs.nav = NULL;
	crs.crumbs = NULL;
	crs.pattern = NULL;

	text_file_position tfp = D->body_position;
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
		TEMPORARY_TEXT(line)
		Str__copy(line, L);
		Colonies__read_line(line, &tfp, (void *) &crs);
		DISCARD_TEXT(line);
		tfp.line_count++;
	}
	D->object_declared = STORE_POINTER_ls_colony(C);
	return C;
}

#line 380 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__resolve_declaration(wcl_declaration *D) {
	ls_colony *C = RETRIEVE_POINTER_ls_colony(D->object_declared);
	ls_colony_member *CM;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, C->members) {
		if (CM->navigation == NULL) {
			wcl_declaration *N = WCL__resolve_resource(D, NAVIGATION_WCLTYPE, CM->navigation_name);
			if (N) {
				CM->navigation = N;
				CM->navigation_name = Str__duplicate(N->name);
			} else if (Str__len(CM->navigation_name) > 0) {
				TEMPORARY_TEXT(msg)
				WRITE_TO(msg, "web needs a navigation element called '%S', but I can't find any declaration of this",
					CM->navigation_name);
				WCL__error(D, &(D->declaration_position), msg);
				DISCARD_TEXT(msg)
			}
		}
		if (CM->internal_declaration)
			Colonies__fully_load_member(CM);
	}
	if (C->assets_path == NULL) Colonies__website_feature(C, TL_IS_3876, TL_IS_3877);
	if (C->patterns_path) {
		wcl_declaration *PM = Patterns__parse_directory(C->patterns_path);
		if (PM) WCL__merge_within(PM, D);
	}
	Conventions__set_level(D, COLONY_LSCONVENTIONLEVEL);
}

#line 411 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__read_line(text_stream *line, text_file_position *tfp, void *v_crs) {
	colony_reader_state *crs = (colony_reader_state *) v_crs;
	ls_colony *C = crs->province;

	Str__trim_white_space(line); 
	if (Str__len(line) == 0) return; 
	if (Str__get_first_char(line) == '#') return; 

	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"to: \"*(%C+)\" *(%c*)")) {
		Colonies__website_feature(C, TL_IS_3878, mr.exp[0]);
		Colonies__website_features(C, mr.exp[1], tfp);
	} else if (Regexp__match(&mr, line, U"member: \"*(%C+)\" *(%c*)")) {
		ls_colony_member *CM = Colonies__new_member(mr.exp[0], C, FALSE);
		Colonies__member_features(CM, mr.exp[1], crs, tfp);
	} else if (Regexp__match(&mr, line, U"external: \"*(%C+)\" *(%c*)")) {
		ls_colony_member *CM = Colonies__new_member(mr.exp[0], C, TRUE);
		Colonies__member_features(CM, mr.exp[1], crs, tfp);
	} else if (Regexp__match(&mr, line, U"default: *(%c*)")) {
		Colonies__default_features(mr.exp[0], crs, tfp);
	} else if (Regexp__match(&mr, line, U"using: *\"(%c*)\" *")) {
		TEMPORARY_TEXT(path)
		Colonies__expand_relative_path(path, mr.exp[0], C);
		filename *F = Filenames__from_text(path);
		wcl_declaration *D = WCL__read_anything(F);
		if (D) WCL__merge_within(D, C->declaration);
		DISCARD_TEXT(path)
	} else if (Regexp__match(&mr, line, U"patterns: *\"(%c*)\" *")) {
		TEMPORARY_TEXT(path)
		Colonies__expand_relative_path(path, mr.exp[0], C);
		C->patterns_path = Pathnames__from_text(path);
		DISCARD_TEXT(path)
	} else {
		Errors__in_text_file("unable to read colony member", tfp);
	}
	Regexp__dispose_of(&mr);
}

#line 449 "inweb/literate-module/Chapter 1/Colonies.w"
pathname *Colonies__base_pathname(ls_colony *C) {
	pathname *P = NULL;
	filename *F = NULL;
	if (C) {
		P = C->declaration->associated_path;
		F = C->declaration->associated_file;
	}
	if ((P == NULL) && (F)) P = Filenames__up(F);
	return P;
}

#line 460 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__expand_relative_path(OUTPUT_STREAM, text_stream *from, ls_colony *C) {
	Colonies__expand_relative_path_to(OUT, from, C, Colonies__base_pathname(C));
}

#line 464 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__expand_relative_path_to(OUTPUT_STREAM, text_stream *from, ls_colony *C, pathname *P) {
	if (Str__len(from) == 0) {
		WRITE("%p", P);
		return;
	}
	while ((Str__begins_with(from, TL_IS_3879)) &&
		(Str__ne(Pathnames__directory_name(P), TL_IS_3880)) &&
		(Str__ne(Pathnames__directory_name(P), TL_IS_3881)) &&
		(Str__len(Pathnames__directory_name(P)) > 0)) {
		P = Pathnames__up(P);
		Str__delete_first_character(from);
		Str__delete_first_character(from);
		Str__delete_first_character(from);
	}
	TEMPORARY_TEXT(route)
	if (P) WRITE_TO(route, "%p", P);
	if (Str__len(route) > 0) WRITE_TO(route, "/");
	WRITE("%S%S", route, from);
	DISCARD_TEXT(route)
}

#line 489 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__add_crumb(linked_list *L, text_stream *spec, text_file_position *tfp) {
	breadcrumb_request *br = Colonies__request_breadcrumb(spec);
	ADD_TO_LINKED_LIST(br, breadcrumb_request, L);
}

#line 499 "inweb/literate-module/Chapter 1/Colonies.w"
breadcrumb_request *Colonies__request_breadcrumb(text_stream *arg) {
	breadcrumb_request *BR = CREATE(breadcrumb_request);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, arg, U"(%c*?): *(%c*)")) {
		BR->breadcrumb_text = Str__duplicate(mr.exp[0]);
		BR->breadcrumb_link = Str__duplicate(mr.exp[1]);
	} else {
		BR->breadcrumb_text = Str__duplicate(arg);
		BR->breadcrumb_link = Str__duplicate(arg);
		WRITE_TO(BR->breadcrumb_link, ".html");
	}
	Regexp__dispose_of(&mr);
	return BR;
}

#line 514 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__drop_initial_breadcrumbs(OUTPUT_STREAM, ls_colony *context, filename *F, linked_list *crumbs) {
	breadcrumb_request *BR;
	LOOP_OVER_LINKED_LIST(BR, breadcrumb_request, crumbs) {
		TEMPORARY_TEXT(url)
		Colonies__link_URL(url, context, BR->breadcrumb_link, F);
		Colonies__write_breadcrumb(OUT, BR->breadcrumb_text, url);
		DISCARD_TEXT(url)
	}
}

#line 524 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__write_breadcrumb(OUTPUT_STREAM, text_stream *text, text_stream *link) {
	if (link) {
		HTML_OPEN("li");
		HTML__begin_link(OUT, link);
		WRITE("%S", text);
		HTML__end_link(OUT);
		HTML_CLOSE("li");
	} else {
		HTML_OPEN("li");
		HTML_OPEN("b");
		WRITE("%S", text);
		HTML_CLOSE("b");
		HTML_CLOSE("li");
	}
}

#line 544 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__parse_nav_declaration(wcl_declaration *D) {
}

#line 547 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__resolve_nav_declaration(wcl_declaration *D) {
}

#line 555 "inweb/literate-module/Chapter 1/Colonies.w"
ls_colony_member *Colonies__find(ls_colony *C, text_stream *T) {
	ls_colony_member *CM;
	if (C)
		LOOP_OVER_LINKED_LIST(CM, ls_colony_member, C->members)
			if (Str__eq_insensitive(T, CM->name))
				return CM;
	return NULL;
}

#line 571 "inweb/literate-module/Chapter 1/Colonies.w"
ls_module *Colonies__as_module(ls_colony_member *CM, ls_line *lst, ls_web *Wm) {
	if (CM->loaded == NULL) 
{
#line 580 "inweb/literate-module/Chapter 1/Colonies.w"
	if ((Wm) && (Str__eq_insensitive(Wm->main_module->module_name, CM->name)))
		CM->loaded = Wm;

}
#line 572 "inweb/literate-module/Chapter 1/Colonies.w"
;
	if (CM->loaded == NULL) 
{
#line 584 "inweb/literate-module/Chapter 1/Colonies.w"
	if (Wm) {
		ls_module *M;
		LOOP_OVER_LINKED_LIST(M, ls_module, Wm->main_module->dependencies)
			if (Str__eq_insensitive(M->module_name, CM->name))
				CM->loaded = Wm;
	}

}
#line 573 "inweb/literate-module/Chapter 1/Colonies.w"
;
	if (CM->loaded == NULL) 
{
#line 592 "inweb/literate-module/Chapter 1/Colonies.w"
	Colonies__fully_load_member(CM);

}
#line 574 "inweb/literate-module/Chapter 1/Colonies.w"
;
	if (CM->loaded == NULL) 
{
#line 595 "inweb/literate-module/Chapter 1/Colonies.w"
	TEMPORARY_TEXT(err)
	WRITE_TO(err, "unable to load '%S'", CM->name);
	WebErrors__issue_at(err, lst);
	return NULL;

}
#line 575 "inweb/literate-module/Chapter 1/Colonies.w"
;
	return CM->loaded->main_module;
}

#line 603 "inweb/literate-module/Chapter 1/Colonies.w"
pathname *Colonies__home(ls_colony *C) {
	if (C) {
		if (C->redirect) return C->redirect;
		return Pathnames__from_text(C->home);
	}
	return Pathnames__from_text(TL_IS_3882);
}

#line 611 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__set_redirect(ls_colony *C, pathname *H) {
	if (C) C->redirect = H;
}

#line 615 "inweb/literate-module/Chapter 1/Colonies.w"
pathname *Colonies__assets_path_wrt(ls_colony *C, ls_web *W, pathname *home) {
	if (C) {
		pathname *wrt = home;
		TEMPORARY_TEXT(path)
		Colonies__expand_relative_path_to(path, C->assets_path, C, wrt);
		pathname *P = Pathnames__from_text(path);
		DISCARD_TEXT(path)
		return P;
	}
	if ((W) && (W->single_file)) {
		pathname *wrt = Filenames__up(W->single_file);
		if ((W) && (WeavingDetails__get_redirect_weaves_to(W)))
			wrt = WeavingDetails__get_redirect_weaves_to(W);
		TEMPORARY_TEXT(path)
		Filenames__write_unextended_leafname(path, W->single_file);
		WRITE_TO(path, "-assets");
		pathname *P = Pathnames__down(wrt, path);
		DISCARD_TEXT(path)
		return P;
	}
	pathname *H = WeavingDetails__get_redirect_weaves_to(W);
	if (H == NULL) H = WebStructure__woven_folder(W, 5);
	return Pathnames__down(H, TL_IS_3883);
}

#line 640 "inweb/literate-module/Chapter 1/Colonies.w"
pathname *Colonies__assets_path(ls_colony *C, ls_web *W) {
	return Colonies__assets_path_wrt(C, W, Colonies__home(C));
}

#line 644 "inweb/literate-module/Chapter 1/Colonies.w"
pathname *Colonies__weave_path_wrt(ls_colony_member *CM, pathname *home) {
	ls_colony *C = CM->owner;
	TEMPORARY_TEXT(path)
	Colonies__expand_relative_path_to(path, CM->weave_path, C, home);
	pathname *P = Pathnames__from_text(path);
	DISCARD_TEXT(path)
	return P;
}

#line 653 "inweb/literate-module/Chapter 1/Colonies.w"
pathname *Colonies__weave_path(ls_colony_member *CM) {
	return Colonies__weave_path_wrt(CM, Colonies__home(CM->owner));
}

#line 661 "inweb/literate-module/Chapter 1/Colonies.w"
linked_list *Colonies__skeleton(ls_colony *C, pathname *at) {
	linked_list *L = NEW_LINKED_LIST(pathname);
	Colonies__join_to_skeleton(L, at);
	pathname *P = Colonies__assets_path_wrt(C, NULL, at);
	Colonies__join_to_skeleton(L, P);
	ls_colony_member *CM;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, C->members) {
		if (CM->external == FALSE) {
			P = Colonies__weave_path_wrt(CM, at);
			Colonies__join_to_skeleton(L, P);
		}
	}
	return L;
}

#line 676 "inweb/literate-module/Chapter 1/Colonies.w"
linked_list *Colonies__web_skeleton(ls_web *W, ls_colony *C, ls_colony_member *CM, pathname *at) {
	if ((at == NULL) && (C)) at = Colonies__home(C);
	linked_list *L = NEW_LINKED_LIST(pathname);
	ADD_TO_LINKED_LIST(at, pathname, L);
	pathname *P = Colonies__assets_path_wrt(C, W, at);
	Colonies__join_to_skeleton(L, P);
	if ((CM) && (CM->external == FALSE)) {
		P = Colonies__weave_path_wrt(CM, at);
		Colonies__join_to_skeleton(L, P);
	}
	return L;
}

#line 689 "inweb/literate-module/Chapter 1/Colonies.w"
int Colonies__join_to_skeleton(linked_list *L, pathname *P) {
	if (P) {
		int found = FALSE;
		pathname *X;
		LOOP_OVER_LINKED_LIST(X, pathname, L)
			if (Pathnames__resemble(X, P)) {
				found = TRUE; break;
			}
		if (found == FALSE) {
			Colonies__join_to_skeleton(L, Pathnames__up(P));
			ADD_TO_LINKED_LIST(P, pathname, L);
			return FALSE;
		}
	}
	return TRUE;
}

#line 727 "inweb/literate-module/Chapter 1/Colonies.w"
int Colonies__resolve_reference_in_weave_order(weave_order *wv,
	text_stream *url, text_stream *title, text_stream *text, int *ext) {
	return Colonies__resolve_reference_in_weave((wv)?wv->weave_colony:NULL,
		url, title, (wv)?wv->weave_to:NULL, text,
		(wv)?wv->weave_web:NULL, (wv)?wv->current_weave_line:NULL, ext);
}

#line 734 "inweb/literate-module/Chapter 1/Colonies.w"
int Colonies__resolve_reference_in_weave(ls_colony *C, text_stream *url, text_stream *title,
	filename *for_HTML_file, text_stream *text, ls_web *Wm, ls_line *lst, int *ext) {
	int r = 0;
	if (ext) *ext = FALSE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, text, U"(%c+?) -> (%c+)")) {
		r = Colonies__resolve_reference_in_weave_inner(C, url, NULL,
			for_HTML_file, mr.exp[1], Wm, lst, ext);
		WRITE_TO(title, "%S", mr.exp[0]);
	} else {
		r = Colonies__resolve_reference_in_weave_inner(C, url, title,
			for_HTML_file, text, Wm, lst, ext);
	}
	Regexp__dispose_of(&mr);
	return r;
}

#line 751 "inweb/literate-module/Chapter 1/Colonies.w"
int Colonies__resolve_reference_in_weave_inner(ls_colony *C, text_stream *url, text_stream *title,
	filename *for_HTML_file, text_stream *text, ls_web *Wm, ls_line *lst,
	int *ext) {
	ls_module *from_M = (Wm)?(Wm->main_module):NULL;
	ls_module *search_M = from_M;
	ls_colony_member *search_CM = NULL;
	int external = FALSE;

	
{
#line 803 "inweb/literate-module/Chapter 1/Colonies.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, text, U"https*://%c*")) {
		WRITE_TO(url, "%S", text);
		WRITE_TO(title, "%S", text);
		Regexp__dispose_of(&mr);
		if (ext) *ext = TRUE;
		return TRUE;
	}
	int wsc = 0, dc = 0;
	for (int i=0; i<Str__len(text); i++) {
		inchar32_t c = Str__get_at(text, i);
		if (Characters__is_whitespace(c)) wsc++;
		if (c == '.') dc++;
	}
	if ((wsc == 0) && (dc > 0)) {
		WRITE_TO(url, "%S", text);
		WRITE_TO(title, "%S", text);
		Regexp__dispose_of(&mr);
		if (ext) *ext = TRUE;
		return TRUE;
	}
	Regexp__dispose_of(&mr);

}
#line 759 "inweb/literate-module/Chapter 1/Colonies.w"
;
	
{
#line 827 "inweb/literate-module/Chapter 1/Colonies.w"
	search_CM = Colonies__find(C, text);
	if (search_CM) {
		ls_module *found_M = Colonies__as_module(search_CM, lst, Wm);
		if (found_M == NULL) return FALSE; 
		ls_chapter *found_C = FIRST_IN_LINKED_LIST(ls_chapter, found_M->chapters);
		if (found_C == NULL) internal_error("module without chapters");
		ls_section *found_Sm = FIRST_IN_LINKED_LIST(ls_section, found_C->sections);
		if (found_Sm == NULL) internal_error("chapter without sections");
		int bare_module_name = TRUE;
		WRITE_TO(title, "%S", search_CM->name);
		
{
#line 877 "inweb/literate-module/Chapter 1/Colonies.w"
	if (found_M == NULL) internal_error("could not locate M");
	if (search_CM) 
{
#line 883 "inweb/literate-module/Chapter 1/Colonies.w"
	pathname *from = Filenames__up(for_HTML_file);
	pathname *to = Colonies__weave_path(search_CM);
	Pathnames__relative_URL(url, from, to);
	if (bare_module_name) WRITE_TO(url, "%S", search_CM->home_leaf);
	else if (found_Sm) Colonies__section_URL(url, found_Sm);
	if (bare_module_name == FALSE)
		WRITE_TO(title, " (in %S)", search_CM->name);

}
#line 878 "inweb/literate-module/Chapter 1/Colonies.w"

	else 
{
#line 895 "inweb/literate-module/Chapter 1/Colonies.w"
	if (found_M == from_M) {
		Colonies__section_URL(url, found_Sm);
	} else {
		WRITE_TO(url, "../%S-module/", found_M->module_name);
		Colonies__section_URL(url, found_Sm);
		if (bare_module_name == FALSE)
			WRITE_TO(title, " (in %S)", found_M->module_name);
	}

}
#line 879 "inweb/literate-module/Chapter 1/Colonies.w"
;
	return TRUE;

}
#line 837 "inweb/literate-module/Chapter 1/Colonies.w"
;
	}

}
#line 760 "inweb/literate-module/Chapter 1/Colonies.w"
;
	
{
#line 841 "inweb/literate-module/Chapter 1/Colonies.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, text, U"(%c*?): (%c*)")) {
		search_CM = Colonies__find(C, mr.exp[0]);
		if (search_CM) {
			ls_module *found_M = Colonies__as_module(search_CM, lst, Wm);
			if (found_M) {
				search_M = found_M;
				text = Str__duplicate(mr.exp[1]);
				external = TRUE;
			}
		}
	}
	Regexp__dispose_of(&mr);

}
#line 761 "inweb/literate-module/Chapter 1/Colonies.w"
;

	ls_module *found_M = NULL;
	ls_section *found_Sm = NULL;
	int bare_module_name = FALSE;

	
	int N = WebModules__named_reference(&found_M, &found_Sm, &bare_module_name,
		NULL, search_M, text, FALSE, FALSE);
	found_M = NULL; found_Sm = NULL; bare_module_name = FALSE;
	int NS = WebModules__named_reference(&found_M, &found_Sm, &bare_module_name,
		NULL, search_M, text, FALSE, TRUE);
	int sections_only = FALSE;
	if ((N > 1) && (NS == 1)) sections_only = TRUE;

	
	found_M = NULL; found_Sm = NULL; bare_module_name = FALSE;
	N = WebModules__named_reference(&found_M, &found_Sm, &bare_module_name,
		title, search_M, text, FALSE, sections_only);

	if (N == 0) {
		if ((external == FALSE)  && (Wm)) {
			
{
#line 856 "inweb/literate-module/Chapter 1/Colonies.w"
	language_function *fn;
	LOOP_OVER_LINKED_LIST(fn, language_function, CodeAnalysis__language_functions_list(Wm))
		if (Str__eq_insensitive(fn->function_name, text)) {
			Colonies__paragraph_URL(url, Functions__declaration_lsparagraph(fn),
				for_HTML_file, C);
			WRITE_TO(title, "%S", fn->function_name);
			return TRUE;
		}

}
#line 783 "inweb/literate-module/Chapter 1/Colonies.w"
;
			
{
#line 866 "inweb/literate-module/Chapter 1/Colonies.w"
	language_type *str;
	LOOP_OVER(str, language_type) {
		if (Str__eq_insensitive(str->structure_name, text)) {
			Colonies__paragraph_URL(url, LiterateSource__par_of_line(str->structure_header_at),
				for_HTML_file, C);
			WRITE_TO(title, "%S", str->structure_name);
			return TRUE;
		}
	}

}
#line 784 "inweb/literate-module/Chapter 1/Colonies.w"
;
		}
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "Can't find the cross-reference '%S'", text);
		WebErrors__issue_at(err, lst);
		DISCARD_TEXT(err)
		return FALSE;
	}
	if (N > 1) {
		WebErrors__issue_at(TL_IS_3884, lst);
		WebModules__named_reference(&found_M, &found_Sm, &bare_module_name,
			title, search_M, text, TRUE, FALSE);
		return FALSE;
	}
	
{
#line 877 "inweb/literate-module/Chapter 1/Colonies.w"
	if (found_M == NULL) internal_error("could not locate M");
	if (search_CM) 
{
#line 883 "inweb/literate-module/Chapter 1/Colonies.w"
	pathname *from = Filenames__up(for_HTML_file);
	pathname *to = Colonies__weave_path(search_CM);
	Pathnames__relative_URL(url, from, to);
	if (bare_module_name) WRITE_TO(url, "%S", search_CM->home_leaf);
	else if (found_Sm) Colonies__section_URL(url, found_Sm);
	if (bare_module_name == FALSE)
		WRITE_TO(title, " (in %S)", search_CM->name);

}
#line 878 "inweb/literate-module/Chapter 1/Colonies.w"

	else 
{
#line 895 "inweb/literate-module/Chapter 1/Colonies.w"
	if (found_M == from_M) {
		Colonies__section_URL(url, found_Sm);
	} else {
		WRITE_TO(url, "../%S-module/", found_M->module_name);
		Colonies__section_URL(url, found_Sm);
		if (bare_module_name == FALSE)
			WRITE_TO(title, " (in %S)", found_M->module_name);
	}

}
#line 879 "inweb/literate-module/Chapter 1/Colonies.w"
;
	return TRUE;

}
#line 798 "inweb/literate-module/Chapter 1/Colonies.w"
;
	return TRUE;
}

#line 907 "inweb/literate-module/Chapter 1/Colonies.w"
int Colonies__is_reference_external(text_stream *text, text_stream *URL) {
	int ext = FALSE;
	match_results mr = Regexp__create_mr();
	text_stream *address = text;
	if ((URL) && (Regexp__match(&mr, text, U"(%c+?) -> (%c+)"))) {
		address = mr.exp[1];
	}
	if (URL) Str__copy(URL, address);
	match_results mr2 = Regexp__create_mr();
	if (Regexp__match(&mr2, address, U"https*://%c*")) ext = TRUE;
	int wsc = 0, dc = 0;
	for (int i=0; i<Str__len(text); i++) {
		inchar32_t c = Str__get_at(text, i);
		if (Characters__is_whitespace(c)) wsc++;
		if (c == '.') dc++;
	}
	if ((wsc == 0) && (dc > 0)) ext = TRUE;
	Regexp__dispose_of(&mr2);
	Regexp__dispose_of(&mr);
	return ext;
}

#line 932 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__link_URL(OUTPUT_STREAM, ls_colony *context, text_stream *link_text, filename *F) {
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, link_text, U" *//(%c+)// *"))
		Colonies__reference_URL(OUT, context, mr.exp[0], F);
	else
		WRITE("%S", link_text);
	Regexp__dispose_of(&mr);
}

#line 941 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__reference_URL(OUTPUT_STREAM, ls_colony *context, text_stream *link_text, filename *F) {
	TEMPORARY_TEXT(title)
	TEMPORARY_TEXT(url)
	if (Colonies__resolve_reference_in_weave(context, url, title, F, link_text, NULL, NULL, NULL))
		WRITE("%S", url);
	else
		PRINT("Warning: unable to resolve reference '%S' in navigation\n", link_text);
	DISCARD_TEXT(title)
	DISCARD_TEXT(url)
}

#line 952 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__section_URL(OUTPUT_STREAM, ls_section *S) {
	if (S == NULL) internal_error("unwoven section");
	filename *F = WeavingDetails__get_section_weave_to(S);
	if (F) {
		WRITE("%S", Filenames__get_leafname(F));
	} else {
		LOOP_THROUGH_TEXT(pos, WebRanges__of(S))
			if ((Str__get(pos) == '/') || (Str__get(pos) == ' '))
				PUT('-');
			else
				PUT(Str__get(pos));
		WRITE(".html");
	}
}

#line 967 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__paragraph_URL(OUTPUT_STREAM, ls_paragraph *par, filename *from, ls_colony *context) {
	if (from == NULL) internal_error("no from file");
	if (par == NULL) internal_error("no para");
	ls_section *to_S = LiterateSource__section_of_par(par);
	ls_module *to_M = to_S->owning_chapter->owning_module;
	if (Str__ne(to_M->module_name, TL_IS_3885)) {
		ls_colony_member *to_C = Colonies__find(context, to_M->module_name);
		if (to_C) {
			pathname *from_path = Filenames__up(from);
			pathname *to_path = Colonies__weave_path(to_C);
			Pathnames__relative_URL(OUT, from_path, to_path);
		} else {
			PRINT("Warning: a link in the weave will work only if '%S' appears in the colony file\n",
				to_M->module_name);
		}
	}
	Colonies__section_URL(OUT, to_S);
	WRITE("#");
	Colonies__paragraph_anchor(OUT, par);
}

#line 988 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__paragraph_anchor(OUTPUT_STREAM, ls_paragraph *par) {
	if (par == NULL) internal_error("no para");
	WRITE("%S", LiterateSource__par_ornament(par));
	WRITE("P");
	text_stream *N = par->paragraph_number;
	LOOP_THROUGH_TEXT(pos, N)
		if (Str__get(pos) == '.') WRITE("_");
		else PUT(Str__get(pos));
}

#line 998 "inweb/literate-module/Chapter 1/Colonies.w"
void Colonies__write_map(OUTPUT_STREAM, ls_colony *C, int fully) {
	if (C == NULL) { WRITE("<no colony>\n"); return; }
	WRITE("colony declared in the file: %f\nweave output to the directory: %S\n\n",
		C->declaration->associated_file, C->home);

	linked_list *L = C->members;
	int N = LinkedLists__len(L);
	if (N == 0) { WRITE("Colony has no members, and does not generate a website\n"); return; }
	Colonies__fully_load(C);
	
{
#line 1014 "inweb/literate-module/Chapter 1/Colonies.w"
	textual_table *T = TextualTables__new_table();
	WRITE_TO(TextualTables__next_cell(T), "member");
	WRITE_TO(TextualTables__next_cell(T), "type");
	WRITE_TO(TextualTables__next_cell(T), "source location");
	ls_colony_member *CM;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, L) {
		ls_web *W = CM->loaded;
		if (CM->loaded == NULL) Errors__fatal_with_text("Could not load colony member '%S'", CM->name);
		TextualTables__begin_row(T);
		WRITE_TO(TextualTables__next_cell(T), "%S", CM->name);
		if (CM->external) {
			if (W->is_page) {
				WRITE_TO(TextualTables__next_cell(T), "x page");
			} else {
				WRITE_TO(TextualTables__next_cell(T), "x book");
			}
		} else {
			if (W->is_page) {
				WRITE_TO(TextualTables__next_cell(T), "page");
			} else {
				WRITE_TO(TextualTables__next_cell(T), "book");
			}
		}
		if (CM->internal_declaration) {
			if (W->declaration->modifier == PAGE_WCLMODIFIER)
				WRITE_TO(TextualTables__next_cell(T), "(material in Colony file)");
			else
				WRITE_TO(TextualTables__next_cell(T), "(contents list in Colony file)");
		} else {
			WRITE_TO(TextualTables__next_cell(T), "%S", CM->path);
		}
	}
	TextualTables__tabulate_sorted(OUT, T, 1);
	WRITE("\n");

}
#line 1007 "inweb/literate-module/Chapter 1/Colonies.w"
;
	if (fully) { Colonies__fully_load_contents(OUT, C); WRITE("\n"); }
	
{
#line 1050 "inweb/literate-module/Chapter 1/Colonies.w"
	int include_modules = FALSE;
	ls_colony_member *CM;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, L) {
		ls_web *W = CM->loaded;
		if (WebModules__no_dependencies(W->main_module) > 1) include_modules = TRUE;
	}
	textual_table *T = TextualTables__new_table();
	WRITE_TO(TextualTables__next_cell(T), "member");
	WRITE_TO(TextualTables__next_cell(T), "notation");
	WRITE_TO(TextualTables__next_cell(T), "language");
	if (include_modules) WRITE_TO(TextualTables__next_cell(T), "modules");
	WRITE_TO(TextualTables__next_cell(T), "chapters");
	WRITE_TO(TextualTables__next_cell(T), "sections");
	if (fully) WRITE_TO(TextualTables__next_cell(T), "paragraphs");
	if (fully) WRITE_TO(TextualTables__next_cell(T), "lines");
	int tcc = 0, tsc = 0, tpc = 0, tlc = 0, tm = 0;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, L) {
		tm++;
		ls_web *W = CM->loaded;
		TextualTables__begin_row(T);
		WRITE_TO(TextualTables__next_cell(T), "%s%S", (W->is_page)?"*":"", CM->name);
		WRITE_TO(TextualTables__next_cell(T), "%S", W->web_notation->name);
		WRITE_TO(TextualTables__next_cell(T), "%S", W->web_language->language_name);
		if (include_modules) {
			int nt = WebModules__no_dependencies(W->main_module);
			if (nt > 1) WRITE_TO(TextualTables__next_cell(T), "%d", nt - 1);
			else WRITE_TO(TextualTables__next_cell(T), "--");
		}
		int cc = (W)?(WebStructure__chapter_count(W)):0;
		int icc = (W)?(WebStructure__imported_chapter_count(W)):0;
		if (icc == 0) WRITE_TO(TextualTables__next_cell(T), "%d", cc);
		else WRITE_TO(TextualTables__next_cell(T), "%d (+ %d)", cc - icc, icc);
		tcc += cc - icc;
		int sc = (W)?(WebStructure__section_count(W)):0;
		int isc = (W)?(WebStructure__imported_section_count(W)):0;
		if (isc == 0) WRITE_TO(TextualTables__next_cell(T), "%d", sc);
		else WRITE_TO(TextualTables__next_cell(T), "%d (+ %d)", sc - isc, isc);
		tsc += sc - isc;
		if (fully) {
			int pc = (W)?(WebStructure__paragraph_count(W)):0;
			int ipc = (W)?(WebStructure__imported_paragraph_count(W)):0;
			if (ipc == 0) WRITE_TO(TextualTables__next_cell(T), "%d", pc);
			else WRITE_TO(TextualTables__next_cell(T), "%d (+ %d)", pc - ipc, ipc);
			tpc += pc - ipc;
			int lc = (W)?(WebStructure__line_count(W)):0;
			int ilc = (W)?(WebStructure__imported_line_count(W)):0;
			if (ilc == 0) WRITE_TO(TextualTables__next_cell(T), "%d", lc);
			else WRITE_TO(TextualTables__next_cell(T), "%d (+ %d)", lc - ilc, ilc);
			tlc += lc - ilc;
		}
	}
	TextualTables__begin_footer_row(T);
	WRITE_TO(TextualTables__next_cell(T), "total: %d", tm);
	WRITE_TO(TextualTables__next_cell(T), "--");
	WRITE_TO(TextualTables__next_cell(T), "--");
	if (include_modules) WRITE_TO(TextualTables__next_cell(T), "--");
	WRITE_TO(TextualTables__next_cell(T), "%d", tcc);
	WRITE_TO(TextualTables__next_cell(T), "%d", tsc);
	if (fully) WRITE_TO(TextualTables__next_cell(T), "%d", tpc);
	if (fully) WRITE_TO(TextualTables__next_cell(T), "%d", tlc);
	TextualTables__tabulate(OUT, T);
	WRITE("\n");

}
#line 1009 "inweb/literate-module/Chapter 1/Colonies.w"
;
	
{
#line 1114 "inweb/literate-module/Chapter 1/Colonies.w"
	textual_table *T = TextualTables__new_table();
	WRITE_TO(TextualTables__next_cell(T), "path");
	WRITE_TO(TextualTables__next_cell(T), "leaf");
	WRITE_TO(TextualTables__next_cell(T), "link-name");
	WRITE_TO(TextualTables__next_cell(T), "nav");
	WRITE_TO(TextualTables__next_cell(T), "crumbs");
	WRITE_TO(TextualTables__next_cell(T), "pattern");
	int no_known_crumbs = 0;
	text_stream *known_crumbs[26];
	ls_colony_member *CM;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, L)
		if (CM->external == FALSE) {
			TextualTables__begin_row(T);
			if (Str__len(CM->weave_path) > 0)
				WRITE_TO(TextualTables__next_cell(T), "%S/", CM->weave_path);
			else
				TextualTables__next_cell(T);
			WRITE_TO(TextualTables__next_cell(T), "%S", CM->home_leaf);
			WRITE_TO(TextualTables__next_cell(T), "%S", CM->name);
			
{
#line 1170 "inweb/literate-module/Chapter 1/Colonies.w"
	if (CM->external) {
		WRITE_TO(TextualTables__next_cell(T), "--");
		WRITE_TO(TextualTables__next_cell(T), "--");
		WRITE_TO(TextualTables__next_cell(T), "--");
	} else {
		if (CM->navigation == NULL) {
			WRITE_TO(TextualTables__next_cell(T), "--");
		} else if (Str__len(CM->navigation_name) == 0) {
			WRITE_TO(TextualTables__next_cell(T), "(nameless)", CM->navigation_name);
		} else {
			WRITE_TO(TextualTables__next_cell(T), "%S", CM->navigation_name);
		}
		if (Str__len(CM->crumbs) > 0) {
			int found = FALSE;
			for (int i=0; i<no_known_crumbs; i++)
				if (Str__eq(CM->crumbs, known_crumbs[i])) {
					WRITE_TO(TextualTables__next_cell(T), "%c", 'A' + i);
					found = TRUE;
				}
			if (found == FALSE) {
				if (no_known_crumbs < 26) {
					known_crumbs[no_known_crumbs] = Str__duplicate(CM->crumbs);
					WRITE_TO(TextualTables__next_cell(T), "%c", 'A' + no_known_crumbs);
					no_known_crumbs++;
				} else {
					WRITE_TO(TextualTables__next_cell(T), "%S", CM->crumbs);
				}
			}
		} else {
			TextualTables__next_cell(T);
		}
		if (Str__len(CM->default_pattern_name) > 0)
			WRITE_TO(TextualTables__next_cell(T), "%S", CM->default_pattern_name);
		else
			WRITE_TO(TextualTables__next_cell(T), "HTML");
	}

}
#line 1133 "inweb/literate-module/Chapter 1/Colonies.w"
;
			if (fully) {
				ls_web *W = CM->loaded;
				ls_chapter *C; ls_section *S;
				LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
					LOOP_OVER_LINKED_LIST(S, ls_section, C->sections) {
						TEMPORARY_TEXT(url)
						Colonies__section_URL(url, S);
						TextualTables__begin_row(T);
						if (CM->external) {
							WRITE_TO(TextualTables__next_cell(T), "--");
							WRITE_TO(TextualTables__next_cell(T), "--");
						} else {
							WRITE_TO(TextualTables__next_cell(T), "%S/", CM->weave_path);
							WRITE_TO(TextualTables__next_cell(T), "%S", url);
						}
						WRITE_TO(TextualTables__next_cell(T), "%S: %S", CM->name, S->sect_title);
						
{
#line 1170 "inweb/literate-module/Chapter 1/Colonies.w"
	if (CM->external) {
		WRITE_TO(TextualTables__next_cell(T), "--");
		WRITE_TO(TextualTables__next_cell(T), "--");
		WRITE_TO(TextualTables__next_cell(T), "--");
	} else {
		if (CM->navigation == NULL) {
			WRITE_TO(TextualTables__next_cell(T), "--");
		} else if (Str__len(CM->navigation_name) == 0) {
			WRITE_TO(TextualTables__next_cell(T), "(nameless)", CM->navigation_name);
		} else {
			WRITE_TO(TextualTables__next_cell(T), "%S", CM->navigation_name);
		}
		if (Str__len(CM->crumbs) > 0) {
			int found = FALSE;
			for (int i=0; i<no_known_crumbs; i++)
				if (Str__eq(CM->crumbs, known_crumbs[i])) {
					WRITE_TO(TextualTables__next_cell(T), "%c", 'A' + i);
					found = TRUE;
				}
			if (found == FALSE) {
				if (no_known_crumbs < 26) {
					known_crumbs[no_known_crumbs] = Str__duplicate(CM->crumbs);
					WRITE_TO(TextualTables__next_cell(T), "%c", 'A' + no_known_crumbs);
					no_known_crumbs++;
				} else {
					WRITE_TO(TextualTables__next_cell(T), "%S", CM->crumbs);
				}
			}
		} else {
			TextualTables__next_cell(T);
		}
		if (Str__len(CM->default_pattern_name) > 0)
			WRITE_TO(TextualTables__next_cell(T), "%S", CM->default_pattern_name);
		else
			WRITE_TO(TextualTables__next_cell(T), "HTML");
	}

}
#line 1150 "inweb/literate-module/Chapter 1/Colonies.w"
;
					}
			}
		}

	TextualTables__begin_row(T);
	text_stream *N = TextualTables__next_cell(T);
	pathname *H = Pathnames__from_text(C->home);
	Pathnames__relative_URL(N, H, Colonies__assets_path(C, NULL));
	WRITE_TO(TextualTables__next_cell(T), "--");
	WRITE_TO(TextualTables__next_cell(T), "--");
	WRITE_TO(TextualTables__next_cell(T), "--");
	WRITE_TO(TextualTables__next_cell(T), "--");
	WRITE_TO(TextualTables__next_cell(T), "--");
	TextualTables__tabulate_sorted(OUT, T, 0);
	if (no_known_crumbs > 0) WRITE("\n");
	for (int i=0; i<no_known_crumbs; i++)
		WRITE("%c = %S\n", 'A' + i, known_crumbs[i]);

}
#line 1010 "inweb/literate-module/Chapter 1/Colonies.w"
;
}

#line 48 "inweb/literate-module/Chapter 1/Web Structure.w"
ls_web *WebStructure__new_ls_web(wcl_declaration *D) {
	ls_web *W = CREATE(ls_web);
	W->declaration = D;
	if (D) D->object_declared = STORE_POINTER_ls_web(W);
	W->bibliographic_data = NEW_LINKED_LIST(web_bibliographic_datum);
	Bibliographic__initialise_data(W);
	W->conventions = NEW_LINKED_LIST(ls_conventions);
	ADD_TO_LINKED_LIST(Conventions__generic(), ls_conventions, W->conventions);
	W->is_page = FALSE;
	if ((D) && (D->modifier == PAGE_WCLMODIFIER)) W->is_page = TRUE;
	if ((D) && (D->scope)) {
		W->path_to_web = D->scope->associated_path;
		if (W->path_to_web == NULL)
			W->path_to_web = Filenames__up(D->scope->associated_file);
		W->single_file = NULL;
		W->contents_filename = NULL;
	} else if (D->associated_path) {
		W->path_to_web = D->associated_path;
		W->single_file = NULL;
		W->contents_filename = D->associated_file;
	} else {
		W->path_to_web = Filenames__up(D->associated_file);
		TEMPORARY_TEXT(ext)
		Filenames__write_extension(ext, D->associated_file);
		if (Str__eq_insensitive(ext, TL_IS_3886)) {
			W->single_file = NULL;
			W->contents_filename = D->associated_file;
		} else {
			W->single_file = D->associated_file;
			W->contents_filename = NULL;
		}
		DISCARD_TEXT(ext)
	}
	W->version_number = VersionNumbers__null();
	W->web_notation = NULL;
	W->chaptered = FALSE;
	W->index = WebIndexing__new_index();
	W->chapters = NEW_LINKED_LIST(ls_chapter);
	W->tangle_target_names = NEW_LINKED_LIST(text_stream);
	W->tangle_targets = NEW_LINKED_LIST(tangle_target);
	W->definitions_chunk = NULL;
	W->classes_chunk = NULL;
	W->web_language = NULL;
	W->header_filenames = NEW_LINKED_LIST(filename);
	W->main_module = WebModules__create_main_module(W);
	W->global_holon_namespace = Holons__new_namespace(W, NULL);
	W->weaving_ref = NULL;
	W->tangling_ref = NULL;
	W->analysis_ref = NULL;
	return W;
}

#line 100 "inweb/literate-module/Chapter 1/Web Structure.w"
ls_web *WebStructure__from_declaration(wcl_declaration *D) {
	if (D == NULL) return NULL;
	return RETRIEVE_POINTER_ls_web(D->object_declared);
}

#line 108 "inweb/literate-module/Chapter 1/Web Structure.w"
ls_web *WebStructure__read_fully(ls_colony *C, wcl_declaration *D,
	int enumerating, int weaving, int verbosely) {
	ls_web *W = WebStructure__from_declaration(D);
	Conventions__establish(W, C);
	WebNotation__adapt_to_conventions(W->web_notation, W->conventions);
	WebStructure__read_web_source(W, verbosely, weaving);
	
{
#line 123 "inweb/literate-module/Chapter 1/Web Structure.w"
	TEMPORARY_TEXT(IB)
	WRITE_TO(IB, "10.2.0");
	web_bibliographic_datum *bd = Bibliographic__preset_datum(W, TL_IS_3887, IB);
	bd->declaration_permitted = FALSE;
	DISCARD_TEXT(IB)

}
#line 114 "inweb/literate-module/Chapter 1/Web Structure.w"
;
	CodeAnalysis__initialise_analysis_details(W);
	WeavingDetails__initialise(W);
	CodeAnalysis__analyse_web(W, enumerating, weaving);
	if (weaving) WebStructure__parse_markdown(W);
	return W;
}

#line 134 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__parse_markdown(ls_web *W) {
	markdown_variation *variation = WebNotation__commentary_variation(W);
	ls_chapter *Ch;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(Ch, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, Ch->sections)
			LiterateSource__parse_markdown(S->literate_source, variation);
	WebErrors__issue_all_recorded(W);
}

#line 147 "inweb/literate-module/Chapter 1/Web Structure.w"
int WebStructure__chapter_count(ls_web *W) {
	int n = 0;
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) n++;
	return n;
}
int WebStructure__imported_chapter_count(ls_web *W) {
	int n = 0;
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if (C->imported)
			n++;
	return n;
}
int WebStructure__section_count(ls_web *W) {
	int n = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			n++;
	return n;
}
int WebStructure__imported_section_count(ls_web *W) {
	int n = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if (C->imported)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				n++;
	return n;
}
int WebStructure__unimported_section_count(ls_web *W) {
	int n = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if (C->imported == FALSE)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				n++;
	return n;
}
int WebStructure__paragraph_count(ls_web *W) {
	int n = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			if (S->literate_source)
				for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
					n++;
	return n;
}
int WebStructure__imported_paragraph_count(ls_web *W) {
	int n = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if (C->imported)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (S->literate_source)
					for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
						n++;
	return n;
}
int WebStructure__line_count(ls_web *W) {
	int n = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			n += (S->literate_source)?(S->literate_source->lines_read):0;
	return n;
}
int WebStructure__imported_line_count(ls_web *W) {
	int n = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if (C->imported)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				n += (S->literate_source)?(S->literate_source->lines_read):0;
	return n;
}

#line 226 "inweb/literate-module/Chapter 1/Web Structure.w"
int WebStructure__weave_has_only_one_section(ls_web *W) {
	if (WebStructure__unimported_section_count(W) == 1) return TRUE;
	return FALSE;
}

#line 231 "inweb/literate-module/Chapter 1/Web Structure.w"
text_stream *WebStructure__range_of_first_section(ls_web *W) {
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if (C->imported == FALSE)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				return WebRanges__of(S);
	return NULL;
}

#line 240 "inweb/literate-module/Chapter 1/Web Structure.w"
int WebStructure__has_errors(ls_web *W) {
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			if (LiterateSource__unit_has_errors(S->literate_source))
				return TRUE;
	return FALSE;
}

#line 252 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__print_statistics(ls_web *W) {
	int s = 0, c = 0, n = 0, lc = 0;
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) {
		c++;
		ls_section *S;
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections) {
			s++;
			for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
				n++;
			lc += S->literate_source->lines_read;
		}
	}
	WebStructure__print_web_identity(W);
	PRINT(": ");
	int nm = WebModules__no_dependencies(W->main_module);
	if (nm > 1)
		PRINT("%d module%s : ", nm, (nm == 1)?"":"s");
	if (W->chaptered)
		PRINT("%d chapter%s : ", c, (c == 1)?"":"s");
	if (W->is_page == FALSE)
		PRINT("%d section%s : ", s, (s == 1)?"":"s");
	PRINT("%d paragraph%s : %d line%s\n",
		n, (n == 1)?"":"s",
		lc, (lc == 1)?"":"s");
}

#line 279 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__print_web_identity(ls_web *W) {
	PRINT("web \"%S\"", Bibliographic__get_datum(W, TL_IS_3888));

	int commented = FALSE;
	if ((WebStructure__web_language(W)) && (Str__ne_insensitive(WebStructure__web_language(W)->language_name, TL_IS_3889))) {
		PRINT(" (%S program", WebStructure__web_language(W)->language_name);
		commented = TRUE;
	}
	if (W->web_notation) {
		if (commented) PRINT(" in "); else PRINT(" (");
		PRINT("%S notation", W->web_notation->name);
		commented = TRUE;
	}
	if (commented) PRINT(")");
}

#line 298 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__write_literate_source(OUTPUT_STREAM, ls_web *W) {
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			LiterateSource__write_lsu(OUT, S->literate_source);
}

#line 332 "inweb/literate-module/Chapter 1/Web Structure.w"
ls_chapter *WebStructure__new_ls_chapter(ls_web *W, text_stream *range, text_stream *titling) {
	if (W == NULL) internal_error("no web for chapter");
	ls_chapter *C = CREATE(ls_chapter);
	C->ch_range = Str__duplicate(range);
	C->ch_title = Str__duplicate(titling);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, C->ch_title, U"(%c*?): *(%c*)")) {
		C->ch_basic_title = Str__duplicate(mr.exp[0]);
		C->ch_decorated_title = Str__duplicate(mr.exp[1]);
	} else {
		C->ch_basic_title = Str__duplicate(C->ch_title);
		C->ch_decorated_title = Str__new();
	}
	Regexp__dispose_of(&mr);
	C->rubric = Str__new();
	C->ch_language_name = NULL;
	C->ch_language = NULL;
	C->imported = FALSE;
	C->sections = NEW_LINKED_LIST(ls_section);
	C->owning_web = W;
	C->owning_module = NULL;
	C->weaving_ref = NULL;
	C->tangling_ref = NULL;
	C->analysis_ref = NULL;

	ADD_TO_LINKED_LIST(C, ls_chapter, W->chapters);
	return C;
}

#line 399 "inweb/literate-module/Chapter 1/Web Structure.w"
ls_section *WebStructure__new_ls_section(ls_chapter *C, text_stream *titling, text_stream *at) {
	if (C == NULL) internal_error("no chapter for section");
	ls_section *S = CREATE(ls_section);
	S->owning_chapter = C;
	S->source_file_for_section = NULL;
	S->partition_number = 0;
	S->source_declaration_for_section = NULL;
	S->skip_from = 0;
	S->skip_to = 0;
	S->current_partition = 0;
	S->titling_line_to_insert = NULL;
	S->sect_range = Str__new();
	S->literate_source = NULL;
	S->sect_language_name = NULL;
	S->sect_language = NULL;
	S->is_independent_target = FALSE;
	S->sect_target = NULL;

	S->sect_title = NULL;
	S->sect_claimed_location = NULL;
	S->tag_name = NULL;
	match_results mr = Regexp__create_mr();

	TEMPORARY_TEXT(line)
	WRITE_TO(line, "%S", titling);

	if (Regexp__match(&mr, line, U"(%c+) %^\"(%c+)\" *")) {
		Str__clear(line);
		WRITE_TO(line, "%S", mr.exp[0]);
		S->tag_name = Str__duplicate(mr.exp[1]);
	}

	if (Regexp__match(&mr, line, U"(%c+) at \"(%c+)\" *")) {
		Str__clear(line);
		WRITE_TO(line, "%S", mr.exp[0]);
		S->sect_claimed_location = Str__new();
		WRITE_TO(S->sect_claimed_location, "%S", at);
		if (Str__len(at) > 0) WRITE_TO(S->sect_claimed_location, "%c", FOLDER_SEPARATOR);
		WRITE_TO(S->sect_claimed_location, "%S", mr.exp[1]);
	} else if (Regexp__match(&mr, line, U"(%c+) at \"(%c+)\":(%d+) *")) {
		Str__clear(line);
		WRITE_TO(line, "%S", mr.exp[0]);
		S->sect_claimed_location = Str__new();
		WRITE_TO(S->sect_claimed_location, "%S", at);
		if (Str__len(at) > 0) WRITE_TO(S->sect_claimed_location, "%c", FOLDER_SEPARATOR);
		WRITE_TO(S->sect_claimed_location, "%S", mr.exp[1]);
		S->partition_number = Str__atoi(mr.exp[2], 0);
	}

	if (Regexp__match(&mr, line, U"(%c+) = \"(%c+)\" *")) {
		Str__clear(line);
		WRITE_TO(line, "%S", mr.exp[0]);
		S->sect_range = Str__duplicate(mr.exp[1]);
	}

	if (Regexp__match(&mr, line, U" *\"(%c+)\" *")) {
		Str__clear(line);
		WRITE_TO(line, "%S", mr.exp[0]);
	}

	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%S", at);
	if (Str__len(at) > 0) WRITE_TO(name, "%c", FOLDER_SEPARATOR);
	WRITE_TO(name, "%S", line);
	WebStructure__name_section(S, name);
	DISCARD_TEXT(name)

	Regexp__dispose_of(&mr);

	S->scratch_flag = FALSE;
	S->sect_extent = 0;

	S->weaving_ref = NULL;
	S->tangling_ref = NULL;
	S->analysis_ref = NULL;

	ADD_TO_LINKED_LIST(S, ls_section, C->sections);

	DISCARD_TEXT(line)
	return S;
}

#line 481 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__name_section(ls_section *S, text_stream *name) {
	if ((Str__len(S->sect_title) > 0) &&
		(Str__ne(S->sect_title, TL_IS_3890)) &&
		(Str__ne(name, S->sect_title))) {
		ls_web *W = S->owning_chapter->owning_web;
		wcl_declaration *D = W->declaration;
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "section '%S' seems on closer inspection to be called '%S'",
			S->sect_title, name);
		WCL__error(D, &(D->declaration_position), msg);
		DISCARD_TEXT(msg)
	}
	S->sect_title = Str__duplicate(name);
}

#line 496 "inweb/literate-module/Chapter 1/Web Structure.w"
int WebStructure__paragraph_count_within_section(ls_section *S) {
	int n = 0;
	for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
		n++;
	return n;
}

#line 507 "inweb/literate-module/Chapter 1/Web Structure.w"
pathname *WebStructure__woven_folder(ls_web *W, int n) {
	pathname *P = Pathnames__down(W->path_to_web, TL_IS_3891);
	if (Pathnames__create_in_file_system(P) == FALSE)
		Errors__fatal_with_path("unable to create Woven subdirectory", P);
	return P;
}
pathname *WebStructure__tangled_folder(ls_web *W) {
	pathname *P = Pathnames__down(W->path_to_web, TL_IS_3892);
	if (Pathnames__create_in_file_system(P) == FALSE)
		Errors__fatal_with_path("unable to create Tangled subdirectory", P);
	return P;
}

#line 524 "inweb/literate-module/Chapter 1/Web Structure.w"
int WebStructure__directory_looks_like_a_web(pathname *P) {
	if (TextFiles__exists(Filenames__in(P, TL_IS_3893))) return TRUE;
	if (TextFiles__exists(Filenames__in(P, TL_IS_3894))) return TRUE;
	if (TextFiles__exists(Filenames__in(P, TL_IS_3895))) return TRUE;
	return FALSE;
}

#line 535 "inweb/literate-module/Chapter 1/Web Structure.w"
filename *WebStructure__contents_filename(ls_web *W) {
	return W->contents_filename;
}

#line 546 "inweb/literate-module/Chapter 1/Web Structure.w"
ls_web *WebStructure__parse_declaration(wcl_declaration *D) {
	ls_web *W = WebStructure__new_ls_web(D);

	if (W->is_page)
		SingleFileWebs__reconnoiter(W);
	else
		WebContents__read_contents_page(W, W->main_module, TRUE, NULL);
	if (W->web_notation == NULL) internal_error("no notation for web");

	Bibliographic__check_required_data(W);
	BuildFiles__set_bibliographic_data_for(W);
	BuildFiles__deduce_semver(W);
	Conventions__establish(W, NULL);
	return W;
}

#line 569 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__read_web_source(ls_web *W, int verbosely, int with_internals) {
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			
{
#line 608 "inweb/literate-module/Chapter 1/Web Structure.w"
	pathname *P = W->path_to_web;
	ls_module *M = S->owning_chapter->owning_module;
	if ((M) && (M->module_location))
		P = M->module_location; 

	S->literate_source = LiterateSource__begin_unit(S, W->web_notation, WebStructure__section_language(S), P, W);

	if (W->is_page) 
{
#line 645 "inweb/literate-module/Chapter 1/Web Structure.w"
	text_stream *purpose = Bibliographic__get_datum(W, TL_IS_3899);
	if (Str__len(purpose) > 0) LiterateSource__add_purpose(S->literate_source, NULL, purpose);

}
#line 615 "inweb/literate-module/Chapter 1/Web Structure.w"
;

	int cl = 0;
	if (S->source_declaration_for_section) {
		wcl_declaration *D = S->source_declaration_for_section;
		text_file_position tfp = D->body_position;
		if (S->source_file_for_section) tfp.text_file_filename = S->source_file_for_section;
		text_stream *L;
		LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
			TEMPORARY_TEXT(line)
			Str__copy(line, L);
			WebStructure__scan_source_line(line, &tfp, (void *) S);
			DISCARD_TEXT(line);
			tfp.line_count++; cl++;
		}
	} else {
		filename *F = S->source_file_for_section;
		if (F == NULL) internal_error("no source file");
		cl = TextFiles__read(F, FALSE, "can't open section file", TRUE,
				WebStructure__scan_source_line, NULL, (void *) S);
	}

	LiterateSource__complete_unit(S->literate_source);
	if (Str__len(S->literate_source->heading.operand1) > 0) {
		WebStructure__name_section(S, S->literate_source->heading.operand1);
		if (W->is_page) Bibliographic__set_datum(W, TL_IS_3898, S->sect_title);
	}
	if (verbosely) PRINT("Read section: '%S' (%d lines)\n", S->sect_title, cl);

}
#line 574 "inweb/literate-module/Chapter 1/Web Structure.w"
;
	int dc = 0, cc = 0;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections) {
			Holons__vet_usage(S->literate_source);
			for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
				for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
					if (chunk->chunk_type == CLASSES_HERE_LSCT) {
						cc++;
						if (cc > 1) {
							WebErrors__record_at(
								TL_IS_3896,
								chunk->first_line);
						} else {
							W->classes_chunk = chunk;
						}
					}
					if (chunk->chunk_type == DEFINITIONS_HERE_LSCT) {
						dc++;
						if (dc > 1) {
							WebErrors__record_at(
								TL_IS_3897,
								chunk->first_line);
						} else {
							W->definitions_chunk = chunk;
						}
					}
				}
		}
	WebErrors__issue_all_recorded(W);
	WCL__report_errors(W->declaration);
}

#line 653 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__scan_source_line(text_stream *line, text_file_position *tfp, void *state) {
	ls_section *S = (ls_section *) state;
	S->sect_extent++;
	if ((S->skip_from > 0) && (S->skip_from <= tfp->line_count) && (tfp->line_count <= S->skip_to))
		return;
	int l = Str__len(line) - 1;
	while ((l>=0) && (Characters__is_space_or_tab(Str__get_at(line, l))))
		Str__truncate(line, l--);

	if (S->partition_number > 0) 
{
#line 681 "inweb/literate-module/Chapter 1/Web Structure.w"
	if (S->literate_source->partition_notation == NULL) {
		S->literate_source->partition_notation =
			WebNotation__notation_by_name(S->literate_source->context, TL_IS_3900);
		if (S->literate_source->partition_notation == NULL) {
			WebErrors__issue_at(TL_IS_3901, NULL);
			S->partition_number = 0;
		}
	}
	if (S->literate_source->partition_notation) {
		ls_class last_cf = LineClassification__unclassified();
		int sff = FALSE;
		if ((S->literate_source->context) && (S->literate_source->context->single_file)) sff = TRUE;
		ls_class_parsing res =
			LineClassification__classify(
				S->literate_source->partition_notation, line, &last_cf, sff);
		if (res.cf.major == PARTITION_MAJLC) {
			S->current_partition++;
			if (res.cf.minor != INCLUSIVE_PARTITION_MINLC) return;
		}
		if (S->partition_number != S->current_partition) return;
	}

}
#line 662 "inweb/literate-module/Chapter 1/Web Structure.w"
;

	ls_line *L = LiterateSource__feed_line(S->literate_source, tfp, line);
	if (L->classification.major == INCLUDE_FILE_MAJLC) {
		filename *F = Filenames__from_text_relative(
			Filenames__up(tfp->text_file_filename), L->classification.operand1);
		if (TextFiles__exists(F)) {
			TextFiles__read(F, FALSE, "can't open included file", TRUE,
				WebStructure__scan_source_line, NULL, (void *) S);
		} else {
			Errors__fatal_with_file("include file not found", F);
		}
		L->classification.major = COMMENTARY_MAJLC;
		L->classification.minor = NO_MINLC;
		L->classification.operand1 = Str__new();
	}
}

#line 707 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__resolve_declaration(wcl_declaration *D) {
	ls_web *W = RETRIEVE_POINTER_ls_web(D->object_declared);
	text_stream *language_name = Bibliographic__get_datum(W, TL_IS_3902);
	if (Str__len(language_name) == 0) language_name = TL_IS_3903;
	W->web_language = Languages__find_or_fail(W, language_name);
	ls_chapter *C; ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) {
		if (Str__len(C->ch_language_name) > 0)
			C->ch_language = Languages__find_or_fail(W, C->ch_language_name);
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			if (Str__len(S->sect_language_name) > 0)
				S->sect_language = Languages__find_or_fail(W, S->sect_language_name);
	}
	Conventions__set_level(D, WEB_LSCONVENTIONLEVEL);
}

#line 723 "inweb/literate-module/Chapter 1/Web Structure.w"
programming_language *WebStructure__section_language(ls_section *S) {
	if (S->sect_language == NULL) return WebStructure__chapter_language(S->owning_chapter);
	return S->sect_language;
}

#line 728 "inweb/literate-module/Chapter 1/Web Structure.w"
programming_language *WebStructure__chapter_language(ls_chapter *C) {
	if (C->ch_language == NULL) return WebStructure__web_language(C->owning_web);
	return C->ch_language;
}

#line 733 "inweb/literate-module/Chapter 1/Web Structure.w"
programming_language *WebStructure__web_language(ls_web *W) {
	return W->web_language;
}

#line 737 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__set_language(ls_web *W, programming_language *pl) {
	Bibliographic__set_datum(W, TL_IS_3904, pl->language_name);
	W->web_language = pl;
}

#line 742 "inweb/literate-module/Chapter 1/Web Structure.w"
programming_language *WebStructure__line_language(ls_line *L) {
	ls_chunk *C = L->owning_chunk;
	if ((C) && (C->holon)) {
		ls_holon *H = C->holon;
		if ((H) && (H->addendum_to)) H = H->addendum_to;
		if ((H->file_form) && (H->holon_language))
			return H->holon_language;
	}
	ls_section *S = LiterateSource__section_of_line(L);
	if (S) return WebStructure__section_language(S);
	return NULL;
}

#line 760 "inweb/literate-module/Chapter 1/Web Structure.w"
void WebStructure__write_web(OUTPUT_STREAM, ls_web *W, text_stream *range) {
	ls_chapter *C = WebRanges__to_chapter(W, range);
	if (C) {
		ls_section *S;
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			LiterateSource__write_lsu(OUT, S->literate_source);
	} else {
		ls_section *S = WebRanges__to_section(W, range);
		if (S) {
			LiterateSource__write_lsu(OUT, S->literate_source);
		} else {
			LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
				LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
					LiterateSource__write_lsu(OUT, S->literate_source);
		}
	}
}

#line 29 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
int Bibliographic__datum_can_be_declared(ls_web *W, text_stream *key) {
	web_bibliographic_datum *bd = Bibliographic__look_up_datum(W, key);
	if (bd == NULL) return FALSE;
	while ((bd) && (bd->alias)) bd = bd->alias;
	return bd->declaration_permitted;
}

#line 36 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
int Bibliographic__datum_on_or_off(ls_web *W, text_stream *key) {
	web_bibliographic_datum *bd = Bibliographic__look_up_datum(W, key);
	if (bd == NULL) return FALSE;
	while ((bd) && (bd->alias)) bd = bd->alias;
	return bd->on_or_off;
}

#line 47 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
void Bibliographic__initialise_data(ls_web *W) {
	web_bibliographic_datum *bd;

	bd = Bibliographic__set_datum(W, TL_IS_3905, TL_IS_3906);
	bd = Bibliographic__set_datum(W, TL_IS_3907, TL_IS_3908);
	bd = Bibliographic__preset_datum(W, TL_IS_3909, TL_IS_3910);
	bd = Bibliographic__set_datum(W, TL_IS_3911, TL_IS_3912);
	bd = Bibliographic__set_datum(W, TL_IS_3913, TL_IS_3914);

	bd = Bibliographic__set_datum(W, TL_IS_3915, NULL);
	bd->alias = Bibliographic__preset_datum(W, TL_IS_3916, NULL); 

	Bibliographic__preset_datum(W, TL_IS_3917, NULL);
	Bibliographic__preset_datum(W, TL_IS_3918, NULL);
	Bibliographic__preset_datum(W, TL_IS_3919, NULL);
	Bibliographic__preset_datum(W, TL_IS_3920, NULL);
	Bibliographic__preset_datum(W, TL_IS_3921, NULL);
	Bibliographic__preset_datum(W, TL_IS_3922, TL_IS_3923);
	Bibliographic__preset_datum(W, TL_IS_3924, NULL);
	Bibliographic__preset_datum(W, TL_IS_3925, NULL);
}

#line 73 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
void Bibliographic__check_required_data(ls_web *W) {
	web_bibliographic_datum *bd;
	LOOP_OVER_BIBLIOGRAPHIC_DATA(bd, W)
		if ((bd->declaration_mandatory) &&
			(Str__len(bd->value) == 0))
				Errors__fatal_with_text(
					"The web does not specify '%S: ...'", bd->key);
}

#line 92 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
text_stream *Bibliographic__get_datum(ls_web *W, text_stream *key) {
	if ((Str__begins_with(key, TL_IS_3926)) ||
		(Str__begins_with(key, TL_IS_3927))) {
		TEMPORARY_TEXT(key2)
		Str__substr(key2, Str__at(key, 12), Str__end(key));
		text_stream *value2 = Str__duplicate(Bibliographic__get_datum(W, key2));
		DISCARD_TEXT(key2)
		LOOP_THROUGH_TEXT(P, value2)
			Str__put(P, Characters__toupper(Str__get(P)));
		return value2;
	}
	web_bibliographic_datum *bd = Bibliographic__look_up_datum(W, key);
	if (bd) return bd->value;
	return NULL;
}

#line 108 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
int Bibliographic__data_exists(ls_web *W, text_stream *key) {
	web_bibliographic_datum *bd = Bibliographic__look_up_datum(W, key);
	if ((bd) && (Str__len(bd->value) > 0)) return TRUE;
	return FALSE;
}

#line 114 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
int Bibliographic__datum_has_been_set(ls_web *W, text_stream *key) {
	web_bibliographic_datum *bd = Bibliographic__look_up_datum(W, key);
	if ((bd) && (bd->default_setting_only == FALSE)) return TRUE;
	return FALSE;
}

#line 120 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
web_bibliographic_datum *Bibliographic__look_up_datum(ls_web *W, text_stream *key) {
	web_bibliographic_datum *bd;
	LOOP_OVER_BIBLIOGRAPHIC_DATA(bd, W)
		if (Str__eq(key, bd->key)) {
			while ((bd) && (bd->alias)) bd = bd->alias;
			return bd;
		}
	return NULL;
}

#line 135 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
web_bibliographic_datum *Bibliographic__set_datum(ls_web *W, text_stream *key, text_stream *val) {
	web_bibliographic_datum *bd = Bibliographic__look_up_datum(W, key);
	if (bd == NULL) 
{
#line 147 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
	bd = CREATE(web_bibliographic_datum);
	bd->key = Str__duplicate(key);
	bd->value = Str__duplicate(val);
	bd->declaration_mandatory = FALSE;
	bd->declaration_permitted = TRUE;
	bd->on_or_off = FALSE;
	bd->alias = NULL;
	bd->default_setting_only = FALSE;
	ADD_TO_LINKED_LIST(bd, web_bibliographic_datum, W->bibliographic_data);

}
#line 137 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"

	else {
		while ((bd) && (bd->alias)) bd = bd->alias;
		Str__copy(bd->value, val);
		bd->default_setting_only = FALSE;
	}
	return bd;
}

#line 161 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
web_bibliographic_datum *Bibliographic__preset_datum(ls_web *W, text_stream *key,
	text_stream *val) {
	web_bibliographic_datum *bd = Bibliographic__set_datum(W, key, val);
	bd->default_setting_only = TRUE;
	return bd;
}

#line 177 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
int Bibliographic__parse_kvp(ls_web *W, text_stream *line, int set,
	text_file_position *tfp, text_stream *k, int throw_error) {
	int rv = FALSE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"([A-Z]%c+?): (%c+?) *")) {
		TEMPORARY_TEXT(key)
		Str__copy(key, mr.exp[0]);
		TEMPORARY_TEXT(value)
		Str__copy(value, mr.exp[1]);
		if (set) 
{
#line 200 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
	if (Bibliographic__datum_can_be_declared(W, key)) {
		if (Bibliographic__datum_on_or_off(W, key)) {
			if ((Str__ne_wide_string(value, U"On")) && (Str__ne_wide_string(value, U"Off"))) {
				TEMPORARY_TEXT(err)
				WRITE_TO(err, "this setting must be 'On' or 'Off': %S", key);
				Errors__in_text_file_S(err, tfp);
				DISCARD_TEXT(err)
				Str__clear(value);
				WRITE_TO(value, "Off");
			}
		}
		Bibliographic__set_datum(W, key, value);
	} else {
		if (throw_error) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "no such bibliographic datum: %S", key);
			Errors__in_text_file_S(err, tfp);
			DISCARD_TEXT(err)
		} else {
			return FALSE;
		}
	}

}
#line 186 "inweb/literate-module/Chapter 1/Bibliographic Data for Webs.w"
;
		if (k) {
			Str__clear(k);
			Str__copy(k, key);
		}
		DISCARD_TEXT(key)
		DISCARD_TEXT(value)
		rv = TRUE;
	}
	Regexp__dispose_of(&mr);
	return rv;
}

#line 16 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
void WebContents__read_contents_page(ls_web *W, ls_module *of_module,
	int including_modules, pathname *path) {
	wcl_declaration *D = W->declaration;
	if (of_module != W->main_module) {
		filename *F = WebModules__contents_filename(of_module);
		D = WCL__read_for_type_only(F, WEB_WCLTYPE);
		if (WCL__count_errors(D) > 0) return;
		if (D->declaration_type != WEB_WCLTYPE) {
			text_file_position tfp = TextFiles__at(F, 1);
			WCL__error(D, &tfp, TL_IS_3928);
		}
		if (WCL__count_errors(D) > 0) { WCL__report_errors(D); return; }
	}
	web_contents_state RS;
	
{
#line 76 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	RS.W = W;
	RS.relative_line_count = 1;
	RS.reading_from = of_module;
	RS.in_biblio = TRUE;
	RS.in_purpose = FALSE;
	RS.chapter_being_scanned = NULL;
	RS.chapter_dir_name = Str__new();
	RS.titling_line_to_insert = Str__new();
	RS.at = Str__new();
	RS.including_modules = including_modules;
	RS.path_to = path;
	RS.syntax_externally_set = FALSE;
	if (path == NULL) {
		path = W->path_to_web;
		RS.main_web_not_module = TRUE;
	} else {
		RS.main_web_not_module = FALSE;
	}
	RS.section_count = 0;
	RS.last_section = NULL;
	RS.allow_kvps = TRUE;
	RS.extension_form = FALSE;
	RS.purpose_mode = FALSE;
	RS.purpose = NULL;

}
#line 30 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;
	if (W->web_notation == NULL)
		WebNotation__adopt_for_web(W, WebNotation__default(FALSE));
	else
		RS.syntax_externally_set = TRUE;

	text_file_position tfp = D->body_position;
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
		TEMPORARY_TEXT(line)
		Str__copy(line, L);
		WebContents__read_contents_line(line, &tfp, (void *) &RS);
		DISCARD_TEXT(line);
		tfp.line_count++;
		RS.relative_line_count++;
	}
	if (WCL__count_errors(D) > 0) { WCL__report_errors(D); return; }
}

#line 104 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
void WebContents__read_contents_line(text_stream *line, text_file_position *tfp, void *X) {
	web_contents_state *RS = (web_contents_state *) X;

	if (RS->relative_line_count == 1) {
		match_results mr = Regexp__create_mr();
		if ((Regexp__match(&mr, line, U"Version (%C+) of the (%c+) by (%c+).* *")) ||
			(Regexp__match(&mr, line, U"Version (%C+) of (%c+) by (%c+).* *"))) {
			Bibliographic__set_datum(RS->W, TL_IS_3929, mr.exp[0]);
			Bibliographic__set_datum(RS->W, TL_IS_3930, mr.exp[1]);
			Bibliographic__set_datum(RS->W, TL_IS_3931, mr.exp[2]);
			RS->extension_form = TRUE;
			Regexp__dispose_of(&mr);
			return;
		}
		if ((Regexp__match(&mr, line, U"The (%c+) by (%c+).* *")) ||
			(Regexp__match(&mr, line, U"(%c+) by (%c+).* *"))) {
			Bibliographic__set_datum(RS->W, TL_IS_3932, mr.exp[0]);
			Bibliographic__set_datum(RS->W, TL_IS_3933, mr.exp[1]);
			RS->extension_form = TRUE;
			Regexp__dispose_of(&mr);
			return;
		}
		Regexp__dispose_of(&mr);
	} else if (RS->extension_form) {
		match_results mr = Regexp__create_mr();
		if ((RS->purpose_mode == FALSE) && (Regexp__match(&mr, line, U" *\"(%c*)"))) {
			RS->purpose_mode = TRUE;
			RS->purpose = Str__new();
		}
		Regexp__dispose_of(&mr);
		if (RS->purpose_mode == TRUE) {
			if (Str__len(RS->purpose) > 0) WRITE_TO(RS->purpose, " ");
			WRITE_TO(RS->purpose, "%S", line);
			Str__trim_white_space(RS->purpose);
			if (Str__get_last_char(RS->purpose) == '"') {
				RS->purpose_mode = NOT_APPLICABLE;
				Str__delete_first_character(RS->purpose);
				Str__delete_last_character(RS->purpose);
				Bibliographic__set_datum(RS->W, TL_IS_3934, RS->purpose);
			}
			return;
		}
	}

	
{
#line 160 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	match_results mr = Regexp__create_mr();
	if ((RS->allow_kvps) &&
		(Regexp__match(&mr, line, U"Notation: (%c+) *"))) {
		ls_notation *ntn = WebNotation__notation_by_name(RS->W, mr.exp[0]);
		if (ntn) WebNotation__adopt_for_web(RS->W, ntn);
	}
	if ((RS->allow_kvps) &&
		(Regexp__match(&mr, line, U"Web Syntax Version: (%c+) *"))) {
		WCL__error(RS->W->declaration, tfp, TL_IS_3935);
		ls_notation *ntn = WebNotation__notation_by_name(RS->W, mr.exp[0]);
		if (ntn) WebNotation__adopt_for_web(RS->W, ntn);
	}
	Regexp__dispose_of(&mr);

}
#line 148 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;

	int begins_with_white_space = Characters__is_whitespace(Str__get_first_char(line));
	Str__trim_white_space(line);

	
{
#line 179 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	match_results mr = Regexp__create_mr();
	if ((RS->in_biblio) &&
		(Regexp__match(&mr, line, U"at: *\"(%c+)\" *"))) {
		RS->at = Str__duplicate(mr.exp[0]);
		Regexp__dispose_of(&mr);
		return;
	}
	Regexp__dispose_of(&mr);
	if (RS->in_biblio) {
		if ((RS->allow_kvps == FALSE) ||
			(Bibliographic__parse_kvp(RS->W, line, RS->main_web_not_module, tfp, NULL, TRUE) == FALSE))
			RS->in_biblio = FALSE;
	}
	if ((RS->in_biblio == FALSE) && (Str__is_whitespace(line) == FALSE))
		
{
#line 199 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	if (begins_with_white_space == FALSE) {
		if (Str__get_first_char(line) == '"') {
			RS->in_purpose = TRUE; Str__delete_first_character(line);
		}
		if (RS->in_purpose == TRUE) 
{
#line 212 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	if ((Str__len(line) > 0) && (Str__get_last_char(line) == '"')) {
		Str__truncate(line, Str__len(line)-1); RS->in_purpose = FALSE;
	}
	if (RS->chapter_being_scanned) {
		text_stream *r = RS->chapter_being_scanned->rubric;
		if (Str__len(r) > 0) WRITE_TO(r, " ");
		WRITE_TO(r, "%S", line);
	}

}
#line 203 "inweb/literate-module/Chapter 1/Web Contents Pages.w"

		else 
{
#line 224 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	TEMPORARY_TEXT(new_chapter_range) 
	TEMPORARY_TEXT(pdf_leafname)
	text_stream *language_name = NULL;

	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"(%c*%C) %(Independent(%c*)%)")) {
		text_stream *title_alone = mr.exp[0];
		language_name = mr.exp[1];
		
{
#line 315 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, language_name, U" *"))
		language_name = Bibliographic__get_datum(RS->W, TL_IS_3937);
	else if (Regexp__match(&mr, language_name, U" *(%c*?) *"))
		language_name = mr.exp[0];
	Regexp__dispose_of(&mr);

}
#line 232 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;
		Str__copy(line, title_alone);
	}
	int this_is_a_chapter = TRUE;
	Str__clear(RS->chapter_dir_name);
	if (Str__eq_wide_string(line, U"Sections")) {
		WRITE_TO(new_chapter_range, "S");
		WRITE_TO(RS->chapter_dir_name, "Sections");
		WRITE_TO(pdf_leafname, "Sections.pdf");
		RS->W->chaptered = FALSE;
		Str__clear(RS->titling_line_to_insert);
	} else if (Str__eq_wide_string(line, U"Preliminaries")) {
		WRITE_TO(new_chapter_range, "P");
		WRITE_TO(RS->chapter_dir_name, "Preliminaries");
		Str__clear(RS->titling_line_to_insert);
		WRITE_TO(RS->titling_line_to_insert, "%S.", line);
		WRITE_TO(pdf_leafname, "Preliminaries.pdf");
		RS->W->chaptered = TRUE;
	} else if (Str__eq_wide_string(line, U"Manual")) {
		WRITE_TO(new_chapter_range, "M");
		WRITE_TO(RS->chapter_dir_name, "Manual");
		Str__clear(RS->titling_line_to_insert);
		WRITE_TO(RS->titling_line_to_insert, "%S.", line);
		WRITE_TO(pdf_leafname, "Manual.pdf");
		RS->W->chaptered = TRUE;
	} else if (Regexp__match(&mr, line, U"Header: (%c+)")) {
		pathname *P = RS->path_to;
		if (P == NULL) P = RS->W->path_to_web;
		P = Pathnames__down(P, TL_IS_3936);
		filename *HF = Filenames__in(P, mr.exp[0]);
		ADD_TO_LINKED_LIST(HF, filename, RS->W->header_filenames);
		this_is_a_chapter = FALSE;
	} else if (Regexp__match(&mr, line, U"Import: (%c+)")) {
		ls_module *imported = WebModules__find(RS->W, mr.exp[0]);
		if (imported == NULL) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "unable to find module '%S'", mr.exp[0]);
			Errors__in_text_file_S(err, tfp);
			DISCARD_TEXT(err)
		} else {
			if (RS->including_modules) {
				ls_notation *save_ntn = RS->W->web_notation;
				WebContents__read_contents_page(RS->W, imported,
					RS->including_modules, imported->module_location);
				WebNotation__adopt_for_web(RS->W, save_ntn);
			}
		}
		this_is_a_chapter = FALSE;
	} else if (Regexp__match(&mr, line, U"Chapter (%d+): %c+")) {
		int n = Str__atoi(mr.exp[0], 0);
		WRITE_TO(new_chapter_range, "%d", n);
		WRITE_TO(RS->chapter_dir_name, "Chapter %d", n);
		Str__clear(RS->titling_line_to_insert);
		WRITE_TO(RS->titling_line_to_insert, "%S.", line);
		WRITE_TO(pdf_leafname, "Chapter-%d.pdf", n);
		RS->W->chaptered = TRUE;
	} else if (Regexp__match(&mr, line, U"Appendix (%c): %c+")) {
		text_stream *letter = mr.exp[0];
		Str__copy(new_chapter_range, letter);
		WRITE_TO(RS->chapter_dir_name, "Appendix %S", letter);
		Str__clear(RS->titling_line_to_insert);
		WRITE_TO(RS->titling_line_to_insert, "%S.", line);
		WRITE_TO(pdf_leafname, "Appendix-%S.pdf", letter);
		RS->W->chaptered = TRUE;
	} else {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "segment not understood: %S", line);
		Errors__in_text_file_S(err, tfp);
		WRITE_TO(STDERR, "(Must be 'Chapter <number>: Title', "
			"'Appendix <letter A to O>: Title',\n");
		WRITE_TO(STDERR, "'Manual', 'Preliminaries' or 'Sections')\n");
		DISCARD_TEXT(err)
	}

	if (this_is_a_chapter) 
{
#line 323 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	ls_chapter *C = WebStructure__new_ls_chapter(RS->W, new_chapter_range, line);
	if (RS->main_web_not_module == FALSE) C->imported = TRUE;
	C->ch_language_name = language_name;
	WebModules__add_chapter(RS->reading_from, C);
	RS->chapter_being_scanned = C;

}
#line 306 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;
	DISCARD_TEXT(new_chapter_range)
	DISCARD_TEXT(pdf_leafname)
	Regexp__dispose_of(&mr);

}
#line 204 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;
	} else 
{
#line 332 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	ls_section *S = WebStructure__new_ls_section(RS->chapter_being_scanned, line, RS->at);
	S->titling_line_to_insert = Str__duplicate(RS->titling_line_to_insert);
	Str__clear(RS->titling_line_to_insert);
	RS->section_count++;
	RS->last_section = S;
	
{
#line 342 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	S->sect_language_name = RS->chapter_being_scanned->ch_language_name; 
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"(%c*%C) %(Independent (%c*) *%)")) {
		text_stream *title_alone = mr.exp[0];
		text_stream *language_name = mr.exp[1];
		
{
#line 353 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	text_stream *p = language_name;
	if (Str__len(p) == 0) p = Bibliographic__get_datum(RS->W, TL_IS_3938);
	S->is_independent_target = TRUE;
	S->sect_language_name = Str__duplicate(p);

}
#line 347 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;
		Str__copy(S->sect_title, title_alone);
	}
	Regexp__dispose_of(&mr);

}
#line 337 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;
	if (S->source_file_for_section == NULL)
		
{
#line 362 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
	TEMPORARY_TEXT(leafname_to_use)
	pathname *P = RS->path_to;
	if (P == NULL) P = RS->W->path_to_web;
	if (Str__len(S->sect_claimed_location) > 0)
		WRITE_TO(leafname_to_use, "%S", S->sect_claimed_location);
	else
		WRITE_TO(leafname_to_use, "%S", S->sect_title);
	filename *F = Filenames__from_text_relative(P, leafname_to_use);
	DISCARD_TEXT(leafname_to_use)

	if (Str__len(S->sect_claimed_location) == 0) {
		Str__clear(S->sect_title);
		Filenames__write_unextended_leafname(S->sect_title, F);
	}

	if (TextFiles__exists(F) == FALSE) {
		TEMPORARY_TEXT(unextended)
		Filenames__write_unextended_leafname(unextended, F);
		F = WebContents__find_file(Filenames__up(F), unextended);
		if ((F == NULL) && (Str__len(RS->chapter_dir_name) > 0))
			F = WebContents__find_file(Pathnames__down(P, RS->chapter_dir_name), unextended);
		DISCARD_TEXT(unextended)
	}
	S->source_file_for_section = F;
	if (F == NULL) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "unable to locate the section '%S'", leafname_to_use);
		Errors__in_text_file_S(err, tfp);
		DISCARD_TEXT(err)
	}

}
#line 339 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;

}
#line 205 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;

}
#line 193 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;

}
#line 153 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
;
}

#line 397 "inweb/literate-module/Chapter 1/Web Contents Pages.w"
filename *WebContents__find_file(pathname *P, text_stream *unextended) {
	TEMPORARY_TEXT(leaf)
	WRITE_TO(leaf, "%S.w", unextended);
	filename *F = Filenames__in(P, leaf);
	if (TextFiles__exists(F) == FALSE) {
		Str__clear(leaf);
		WRITE_TO(leaf, "%S.i6t", unextended);
		F = Filenames__in(P, leaf);
		if (TextFiles__exists(F) == FALSE) {
			Str__clear(leaf);
			WRITE_TO(leaf, "%S.md", unextended);
			F = Filenames__in(P, leaf);
			if (TextFiles__exists(F) == FALSE)
				F = NULL;
		}
	}
	DISCARD_TEXT(leaf)
	return F;
}

#line 14 "inweb/literate-module/Chapter 1/Single-File Webs.w"
void SingleFileWebs__reconnoiter(ls_web *W) {
	sfw_reader_state RS;
	
{
#line 101 "inweb/literate-module/Chapter 1/Single-File Webs.w"
	RS.W = W;

	RS.detected_syntax = W->web_notation; 
	RS.detected_language = NULL; 
	RS.skip_from = 0; 
	RS.skip_to = 0;
	RS.line_count = 0;

	RS.reading_opening_stanza = TRUE;

}
#line 16 "inweb/literate-module/Chapter 1/Single-File Webs.w"
;
	if (W->web_notation) WebNotation__adopt_for_web(W, W->web_notation);

	wcl_declaration *D = W->declaration;
	text_file_position tfp = D->body_position;
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
		TEMPORARY_TEXT(line)
		Str__copy(line, L);
		SingleFileWebs__read_sf_line(line, &tfp, (void *) &RS);
		DISCARD_TEXT(line);
		tfp.line_count++;
	}
	if (WCL__count_errors(D) > 0) { WCL__report_errors(D); return; }

	ls_chapter *C = WebStructure__new_ls_chapter(W, TL_IS_3939, TL_IS_3940);
	WebModules__add_chapter(W->main_module, C);
	ls_section *S = WebStructure__new_ls_section(C, TL_IS_3941, NULL);
	S->source_file_for_section = W->single_file;
	S->source_declaration_for_section = D;
	if (RS.skip_from > 0) S->skip_from = RS.skip_from;
	if (RS.skip_to > 0) S->skip_to = RS.skip_to;

	if (RS.detected_syntax == NULL) 
{
#line 49 "inweb/literate-module/Chapter 1/Single-File Webs.w"
	if (W->single_file)
		RS.detected_syntax = WebNotation__guess_from_filename(W, W->single_file);
	if (RS.detected_syntax == NULL) {
		if (W->declaration->scope) RS.detected_syntax = WebNotation__default(TRUE);
		else RS.detected_syntax = WebNotation__default(FALSE);
	}

}
#line 39 "inweb/literate-module/Chapter 1/Single-File Webs.w"
;
	if (RS.detected_language == NULL) 
{
#line 60 "inweb/literate-module/Chapter 1/Single-File Webs.w"
	if (W->single_file)
		RS.detected_language = Languages__guess_from_filename(W, W->single_file, 2);

}
#line 40 "inweb/literate-module/Chapter 1/Single-File Webs.w"
;

	
{
#line 64 "inweb/literate-module/Chapter 1/Single-File Webs.w"
	WebNotation__adopt_for_web(W, RS.detected_syntax);

	if (RS.detected_language) WebStructure__set_language(W, RS.detected_language);

}
#line 42 "inweb/literate-module/Chapter 1/Single-File Webs.w"
;
}

#line 114 "inweb/literate-module/Chapter 1/Single-File Webs.w"
void SingleFileWebs__read_sf_line(text_stream *line, text_file_position *tfp, void *X) {
	sfw_reader_state *RS = (sfw_reader_state *) X;
	RS->line_count++;
	if (Str__is_whitespace(line)) RS->reading_opening_stanza = FALSE;
	if (RS->reading_opening_stanza) 
{
#line 126 "inweb/literate-module/Chapter 1/Single-File Webs.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"Import: (%c+)")) {
		ls_module *imported = WebModules__find(RS->W, mr.exp[0]);
		if (imported == NULL) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "unable to find module '%S'", mr.exp[0]);
			Errors__in_text_file_S(err, tfp);
			DISCARD_TEXT(err)
		} else {
			ls_notation *save_ntn = RS->W->web_notation;
			WebContents__read_contents_page(RS->W, imported,
				TRUE, imported->module_location);
			RS->W->is_page = FALSE;
			WebNotation__adopt_for_web(RS->W, save_ntn);
		}
		RS->skip_from = 1; RS->skip_to = tfp->line_count;
	} else {
		TEMPORARY_TEXT(key)
		if ((Conventions__get_int(RS->W, SINGLE_FILE_METADATA_PAIRS_LSCONVENTION)) &&
			(Bibliographic__parse_kvp(RS->W, line, TRUE, tfp, key, FALSE))) {
			if (Str__eq(key, TL_IS_3942)) {
				WCL__error(RS->W->declaration, tfp, TL_IS_3943);
				ls_notation *ntn = WebNotation__notation_by_name(RS->W, Bibliographic__get_datum(RS->W, key));
				if (ntn) RS->detected_syntax = ntn;
			}
			if (Str__eq(key, TL_IS_3944)) {
				ls_notation *ntn = WebNotation__notation_by_name(RS->W, Bibliographic__get_datum(RS->W, key));
				if (ntn) RS->detected_syntax = ntn;
			}
			if (Str__eq(key, TL_IS_3945)) {
				programming_language *pl = Languages__find(RS->W, Bibliographic__get_datum(RS->W, key));
				if (pl) RS->detected_language = pl;
			}
			RS->skip_from = 1; RS->skip_to = tfp->line_count;
		} else {
			RS->reading_opening_stanza = FALSE;
		}
		DISCARD_TEXT(key)
	}
	Regexp__dispose_of(&mr);

}
#line 118 "inweb/literate-module/Chapter 1/Single-File Webs.w"
;
}

#line 38 "inweb/literate-module/Chapter 1/Web Modules.w"
ls_module *WebModules__new(text_stream *name, pathname *at, int m) {
	ls_module *M = CREATE(ls_module);
	M->module_location = at;
	M->module_name = Str__duplicate(name);
	M->dependencies = NEW_LINKED_LIST(ls_module);
	M->origin_marker = m;
	M->module_tag = TL_IS_3946;
	M->chapters = NEW_LINKED_LIST(ls_chapter);
	return M;
}

#line 54 "inweb/literate-module/Chapter 1/Web Modules.w"
ls_module *WebModules__create_main_module(ls_web *W) {
	return WebModules__new(TL_IS_3947, W->path_to_web, READING_WEB_MOM);
}

#line 62 "inweb/literate-module/Chapter 1/Web Modules.w"
void WebModules__add_chapter(ls_module *A, ls_chapter *C) {
	C->owning_module = A;
	ADD_TO_LINKED_LIST(C, ls_chapter, A->chapters);
}

#line 67 "inweb/literate-module/Chapter 1/Web Modules.w"
filename *WebModules__contents_filename(ls_module *A) {
	return Filenames__in(A->module_location, TL_IS_3948);
}

#line 78 "inweb/literate-module/Chapter 1/Web Modules.w"
void WebModules__dependency(ls_module *A, ls_module *B) {
	if ((A == NULL) || (B == NULL)) internal_error("no module");
	ADD_TO_LINKED_LIST(B, ls_module, A->dependencies);
}

#line 83 "inweb/literate-module/Chapter 1/Web Modules.w"
int WebModules__no_dependencies(ls_module *A) {
	int N = 1;
	ls_module *M;
	LOOP_OVER_LINKED_LIST(M, ls_module, A->dependencies)
		N += WebModules__no_dependencies(M);
	return N;
}

#line 101 "inweb/literate-module/Chapter 1/Web Modules.w"
module_search *default_module_search_path = NULL;
void WebModules__set_default_search_path(module_search *I) {
	default_module_search_path = I;
}
module_search *WebModules__get_default_search_path(void) {
	if (default_module_search_path == NULL)
		default_module_search_path = WebModules__make_search_path(NULL);
	return default_module_search_path;
}

#line 111 "inweb/literate-module/Chapter 1/Web Modules.w"
module_search *WebModules__make_search_path(pathname *ext_path) {
	module_search *ms = CREATE(module_search);
	ms->path_to_search = ext_path;
	return ms;
}

#line 121 "inweb/literate-module/Chapter 1/Web Modules.w"
ls_module *WebModules__find(ls_web *WS, text_stream *name) {
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%S-module", name);
	pathname *tries[3];
	tries[0] = WS?(WS->path_to_web):NULL;
	tries[1] = tries[0]?(Pathnames__up(tries[0])):NULL;
	tries[2] = Pathnames__path_to_inweb();
	int N = 2;
	if ((Str__eq(name, TL_IS_3949)) || (Str__eq(name, TL_IS_3950))) N = 3;
	for (int i=0; i<N; i++) {
		pathname *P = Pathnames__from_text_relative(tries[i], T);
		if ((P) && (WebModules__exists(P))) 
{
#line 142 "inweb/literate-module/Chapter 1/Web Modules.w"
	pathname *Q = Pathnames__from_text(name);
	ls_module *M = WebModules__new(Pathnames__directory_name(Q), P, READING_WEB_MOM);
	WebModules__dependency(WS->main_module, M);
	return M;

}
#line 132 "inweb/literate-module/Chapter 1/Web Modules.w"
;
	}
	DISCARD_TEXT(T)
	return NULL;
}

#line 151 "inweb/literate-module/Chapter 1/Web Modules.w"
int WebModules__exists(pathname *P) {
	return WebStructure__directory_looks_like_a_web(P);
}

#line 174 "inweb/literate-module/Chapter 1/Web Modules.w"
int WebModules__named_reference(ls_module **return_M, ls_section **return_Sm,
	int *named_as_module, text_stream *title, ls_module *from_M, text_stream *text,
	int list, int sections_only) {
	*return_M = NULL; *return_Sm = NULL; *named_as_module = FALSE;

	ls_module *M;
	int finds = 0;
	if (from_M == NULL) return 0;
	match_results mr = Regexp__create_mr();
	text_stream *seek = text;
	text_stream *seek_module = NULL;
	if (Regexp__match(&mr, text, U"(%C+?): *(%c+?) *")) {
		seek_module = mr.exp[0]; seek = mr.exp[1];
	} else {
		seek_module = from_M->module_name; seek = text;
	}
	LOOP_OVER_LINKED_LIST(M, ls_module, from_M->dependencies)
		if (Str__eq_insensitive(M->module_name, seek_module))
			
{
#line 210 "inweb/literate-module/Chapter 1/Web Modules.w"
	if (M == NULL) internal_error("no module");
	if (Str__eq_insensitive(M->module_name, seek))
		
{
#line 228 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		ls_chapter *C = FIRST_IN_LINKED_LIST(ls_chapter, M->chapters);
		*return_M = M; *return_Sm = FIRST_IN_LINKED_LIST(ls_section, C->sections);
		*named_as_module = TRUE;
		WRITE_TO(title, "the %S module", M->module_name);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Module '%S'\n", finds, M->module_name);

}
#line 212 "inweb/literate-module/Chapter 1/Web Modules.w"
;
	ls_chapter *Cm;
	ls_section *Sm;
	LOOP_OVER_LINKED_LIST(Cm, ls_chapter, M->chapters) {
		if ((sections_only == FALSE) &&
			((Str__eq_insensitive(Cm->ch_title, seek)) ||
			(Str__eq_insensitive(Cm->ch_basic_title, seek)) ||
			(Str__eq_insensitive(Cm->ch_decorated_title, seek))))
			
{
#line 238 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		*return_M = M; *return_Sm = FIRST_IN_LINKED_LIST(ls_section, Cm->sections);
		WRITE_TO(title, "%S", Cm->ch_title);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Chapter '%S' of module '%S'\n",
		finds, Cm->ch_title, M->module_name);

}
#line 220 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		LOOP_OVER_LINKED_LIST(Sm, ls_section, Cm->sections) {
			if (Str__eq_insensitive(Sm->sect_title, seek))
				
{
#line 247 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		*return_M = M; *return_Sm = Sm;
		WRITE_TO(title, "%S", Sm->sect_title);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Section '%S' in chapter '%S' of module '%S'\n",
		finds, Sm->sect_title, Cm->ch_title, M->module_name);

}
#line 223 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		}
	}

}
#line 192 "inweb/literate-module/Chapter 1/Web Modules.w"
;
	Regexp__dispose_of(&mr);
	seek = text;

	for (int stage = 1; ((finds == 0) && (stage <= 2)); stage++) {
		if (stage == 1) {
			M = from_M;
			
{
#line 210 "inweb/literate-module/Chapter 1/Web Modules.w"
	if (M == NULL) internal_error("no module");
	if (Str__eq_insensitive(M->module_name, seek))
		
{
#line 228 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		ls_chapter *C = FIRST_IN_LINKED_LIST(ls_chapter, M->chapters);
		*return_M = M; *return_Sm = FIRST_IN_LINKED_LIST(ls_section, C->sections);
		*named_as_module = TRUE;
		WRITE_TO(title, "the %S module", M->module_name);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Module '%S'\n", finds, M->module_name);

}
#line 212 "inweb/literate-module/Chapter 1/Web Modules.w"
;
	ls_chapter *Cm;
	ls_section *Sm;
	LOOP_OVER_LINKED_LIST(Cm, ls_chapter, M->chapters) {
		if ((sections_only == FALSE) &&
			((Str__eq_insensitive(Cm->ch_title, seek)) ||
			(Str__eq_insensitive(Cm->ch_basic_title, seek)) ||
			(Str__eq_insensitive(Cm->ch_decorated_title, seek))))
			
{
#line 238 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		*return_M = M; *return_Sm = FIRST_IN_LINKED_LIST(ls_section, Cm->sections);
		WRITE_TO(title, "%S", Cm->ch_title);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Chapter '%S' of module '%S'\n",
		finds, Cm->ch_title, M->module_name);

}
#line 220 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		LOOP_OVER_LINKED_LIST(Sm, ls_section, Cm->sections) {
			if (Str__eq_insensitive(Sm->sect_title, seek))
				
{
#line 247 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		*return_M = M; *return_Sm = Sm;
		WRITE_TO(title, "%S", Sm->sect_title);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Section '%S' in chapter '%S' of module '%S'\n",
		finds, Sm->sect_title, Cm->ch_title, M->module_name);

}
#line 223 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		}
	}

}
#line 199 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		}
		if (stage == 2) {
			LOOP_OVER_LINKED_LIST(M, ls_module, from_M->dependencies)
				
{
#line 210 "inweb/literate-module/Chapter 1/Web Modules.w"
	if (M == NULL) internal_error("no module");
	if (Str__eq_insensitive(M->module_name, seek))
		
{
#line 228 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		ls_chapter *C = FIRST_IN_LINKED_LIST(ls_chapter, M->chapters);
		*return_M = M; *return_Sm = FIRST_IN_LINKED_LIST(ls_section, C->sections);
		*named_as_module = TRUE;
		WRITE_TO(title, "the %S module", M->module_name);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Module '%S'\n", finds, M->module_name);

}
#line 212 "inweb/literate-module/Chapter 1/Web Modules.w"
;
	ls_chapter *Cm;
	ls_section *Sm;
	LOOP_OVER_LINKED_LIST(Cm, ls_chapter, M->chapters) {
		if ((sections_only == FALSE) &&
			((Str__eq_insensitive(Cm->ch_title, seek)) ||
			(Str__eq_insensitive(Cm->ch_basic_title, seek)) ||
			(Str__eq_insensitive(Cm->ch_decorated_title, seek))))
			
{
#line 238 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		*return_M = M; *return_Sm = FIRST_IN_LINKED_LIST(ls_section, Cm->sections);
		WRITE_TO(title, "%S", Cm->ch_title);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Chapter '%S' of module '%S'\n",
		finds, Cm->ch_title, M->module_name);

}
#line 220 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		LOOP_OVER_LINKED_LIST(Sm, ls_section, Cm->sections) {
			if (Str__eq_insensitive(Sm->sect_title, seek))
				
{
#line 247 "inweb/literate-module/Chapter 1/Web Modules.w"
	finds++;
	if (finds == 1) {
		*return_M = M; *return_Sm = Sm;
		WRITE_TO(title, "%S", Sm->sect_title);
	}
	if (list) WRITE_TO(STDERR, "(%d)  Section '%S' in chapter '%S' of module '%S'\n",
		finds, Sm->sect_title, Cm->ch_title, M->module_name);

}
#line 223 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		}
	}

}
#line 203 "inweb/literate-module/Chapter 1/Web Modules.w"
;
		}
	}
	return finds;
}

#line 11 "inweb/literate-module/Chapter 1/Web Ranges.w"
text_stream *WebRanges__of(ls_section *S) {
	if (S == NULL) internal_error("no section");
	if (Str__len(S->sect_range) == 0) {
		ls_web *W = S->owning_chapter->owning_web;
		if (W == NULL) internal_error("unowned section");
		int sequential = Conventions__get_int(W, SECTIONS_NUMBERED_SEQUENTIALLY_LSCONVENTION);
		int section_counter = -1;
		int chapter_count = 0;
		ls_chapter *C;
		ls_section *CS;
		LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) {
			chapter_count++;
			int c = 1;
			LOOP_OVER_LINKED_LIST(CS, ls_section, C->sections) {
				if (S == CS) section_counter = c;
				c++;
			}
		}
		if (section_counter < 0) internal_error("section not in web");
		C = S->owning_chapter;
		
{
#line 37 "inweb/literate-module/Chapter 1/Web Ranges.w"
	if (sequential) {
		if (chapter_count > 1) WRITE_TO(S->sect_range, "%S/", C->ch_range);
		WRITE_TO(S->sect_range, "s%d", section_counter);
	} else {
		text_stream *from = S->sect_title;
		int letters_from_each_word = 5;
		do {
			Str__clear(S->sect_range);
			if (chapter_count > 1) WRITE_TO(S->sect_range, "%S/", C->ch_range);
			
{
#line 57 "inweb/literate-module/Chapter 1/Web Ranges.w"
	int sn = 0, sw = Str__len(S->sect_range);
	if (Platform__is_folder_separator(Str__get_at(from, sn))) sn++;
	int letters_from_current_word = 0;
	while ((Str__get_at(from, sn)) && (Str__get_at(from, sn) != '.')) {
		if ((Str__get_at(from, sn) == ' ') || (Str__get_at(from, sn) == '_'))
			letters_from_current_word = 0;
		else {
			if (letters_from_current_word < letters_from_each_word) {
				if (Str__get_at(from, sn) != '-') {
					inchar32_t l = Characters__tolower(Str__get_at(from, sn));
					if ((letters_from_current_word == 0) ||
						((l != 'a') && (l != 'e') && (l != 'i') &&
							(l != 'o') && (l != 'u'))) {
						Str__put_at(S->sect_range, sw++, l);
						Str__put_at(S->sect_range, sw, 0);
						letters_from_current_word++;
					}
				}
			}
		}
		sn++;
	}

}
#line 46 "inweb/literate-module/Chapter 1/Web Ranges.w"
;
			if (--letters_from_each_word == 0) break;
		} while (Str__len(S->sect_range) > 5);

		
{
#line 83 "inweb/literate-module/Chapter 1/Web Ranges.w"
	TEMPORARY_TEXT(original_range)
	Str__copy(original_range, S->sect_range);
	int disnum = 0, collision = FALSE;
	do {
		if (disnum++ > 0) {
			int ldn = 4;
			if (disnum >= 1000) ldn = 3;
			else if (disnum >= 100) ldn = 2;
			else if (disnum >= 10) ldn = 1;
			else ldn = 0;
			Str__clear(S->sect_range);
			WRITE_TO(S->sect_range, "%S", original_range);
			Str__truncate(S->sect_range, Str__len(S->sect_range) - ldn);
			WRITE_TO(S->sect_range, "%d", disnum);
		}
		collision = FALSE;
		ls_chapter *C2;
		ls_section *S2;
		LOOP_OVER_LINKED_LIST(C2, ls_chapter, W->chapters)
			LOOP_OVER_LINKED_LIST(S2, ls_section, C2->sections)
				if ((S2 != S) && (Str__eq(S2->sect_range, S->sect_range))) {
					collision = TRUE; break;
				}
	} while (collision);
	DISCARD_TEXT(original_range)

}
#line 50 "inweb/literate-module/Chapter 1/Web Ranges.w"
;
	}

}
#line 31 "inweb/literate-module/Chapter 1/Web Ranges.w"
;
	}
	return S->sect_range;
}

#line 117 "inweb/literate-module/Chapter 1/Web Ranges.w"
ls_chapter *WebRanges__to_chapter(ls_web *W, text_stream *range) {
	ls_chapter *C;
	if (W)
		LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
			if (Str__eq(C->ch_range, range))
				return C;
	return NULL;
}

#line 126 "inweb/literate-module/Chapter 1/Web Ranges.w"
ls_section *WebRanges__to_section(ls_web *W, text_stream *range) {
	ls_chapter *C;
	ls_section *S;
	if (W)
		LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (Str__eq(S->sect_range, range))
					return S;
	return NULL;
}

#line 144 "inweb/literate-module/Chapter 1/Web Ranges.w"
int WebRanges__is_within(text_stream *range1, text_stream *range2) {
	if (Str__eq_wide_string(range2, U"0")) return TRUE;
	if (Str__eq(range1, range2)) return TRUE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, range2, U"%c+/%c+")) { Regexp__dispose_of(&mr); return FALSE; }
	if (Regexp__match(&mr, range1, U"(%c+)/%c+")) {
		if (Str__eq(mr.exp[0], range2)) { Regexp__dispose_of(&mr); return TRUE; }
	}
	return FALSE;
}

#line 59 "inweb/literate-module/Chapter 1/Conventions.w"
int Conventions__type(int conv) {
	if ((conv < 0) || (conv >= NO_DEFINED_LSCONVENTION_VALUES)) internal_error("convention out of range");
	switch (conv) {
		case PARAGRAPH_NUMBERS_VISIBLE_LSCONVENTION:
		case NAMESPACES_ENFORCED_LSCONVENTION:
		case SECTIONS_NUMBERED_SEQUENTIALLY_LSCONVENTION:
		case PARAGRAPHS_NUMBERED_SEQUENTIALLY_LSCONVENTION:
		case TEX_NOTATION_LSCONVENTION:
		case FOOTNOTES_LSCONVENTION:
		case HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION:
		case HOLONS_STYLED_LSCONVENTION:
		case COMMENTS_STYLED_LSCONVENTION:
		case HOLONS_ARE_TRIMMED_ABOVE_LSCONVENTION:
		case HOLONS_ARE_TRIMMED_BELOW_LSCONVENTION:
		case COMMENTARY_MARKUP_LSCONVENTION:
		case SUMMARY_UNDER_TITLE_LSCONVENTION:
		case SINGLE_FILE_METADATA_PAIRS_LSCONVENTION:
		case LIBRARY_INCLUDES_EARLY_LSCONVENTION:
		case TYPEDEFS_EARLY_LSCONVENTION:
		case TYPEDEF_STRUCTS_EARLY_LSCONVENTION:
		case FUNCTION_PREDECLARATIONS_LSCONVENTION:
			return INT_LSCONVENTIONTYPE;
		case HOLON_NAME_SYNTAX_LSCONVENTION:
		case FILE_HOLON_NAME_SYNTAX_LSCONVENTION:
		case METADATA_IN_STRINGS_SYNTAX_LSCONVENTION:
		case TAGS_SYNTAX_LSCONVENTION:
		case TANGLED_BETWEEN_LSCONVENTION:
		case VERBATIM_LSCONVENTION:
		case COMMENTS_LSCONVENTION:
		case INDEX_LSCONVENTION:
		case IMPORTANT_INDEX_LSCONVENTION:
		case TT_INDEX_LSCONVENTION:
		case IMPORTANT_TT_INDEX_LSCONVENTION:
		case NS_INDEX_LSCONVENTION:
		case IMPORTANT_NS_INDEX_LSCONVENTION:
		case LITERAL_CHARACTERS_LSCONVENTION:
			return TEXTUAL_PAIR_LSCONVENTIONTYPE;
	}
	internal_error("unimplemented convention");
}

#line 119 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__describe(OUTPUT_STREAM, int conv, int iv, text_stream *tv, text_stream *tv2) {
	if ((conv < 0) || (conv >= NO_DEFINED_LSCONVENTION_VALUES)) internal_error("convention out of range");
	switch (conv) {
		case PARAGRAPH_NUMBERS_VISIBLE_LSCONVENTION:
			if (iv) WRITE("paragraph numbers are visible");
			else WRITE("paragraph numbers are invisible");
			break;
		case NAMESPACES_ENFORCED_LSCONVENTION:
			if (iv) WRITE("namespaces are enforced");
			else WRITE("namespaces are unenforced");
			break;
		case SECTIONS_NUMBERED_SEQUENTIALLY_LSCONVENTION:
			if (iv) WRITE("sections are numbered sequentially");
			else WRITE("sections are not numbered sequentially");
			break;
		case PARAGRAPHS_NUMBERED_SEQUENTIALLY_LSCONVENTION:
			if (iv) WRITE("paragraphs are numbered sequentially");
			else WRITE("paragraphs are numbered hierarchically");
			break;
		case SINGLE_FILE_METADATA_PAIRS_LSCONVENTION:
			if (iv) WRITE("metadata key-value pairs are allowed at the top of single-file webs");
			else WRITE("metadata key-value pairs are not allowed at the top of single-file webs");
			break;
		case TEX_NOTATION_LSCONVENTION:
			if (iv) WRITE("TeX notation is used for mathematics");
			else WRITE("TeX notation is not used for mathematics");
			break;
		case FOOTNOTES_LSCONVENTION:
			if (iv) WRITE("footnotes are recognised");
			else WRITE("footnotes are not recognised");
			break;
		case HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION:
			switch (iv) {
				case YES_ABBREVCHOICE: WRITE("holon names can be abbreviated"); break;
				case EVEN_ABBREVCHOICE: WRITE("holon names can be abbreviated even at declarations"); break;
				case NO_ABBREVCHOICE: WRITE("holon names cannot be abbreviated"); break;
			}
			break;
		case HOLONS_ARE_TRIMMED_ABOVE_LSCONVENTION:
			if (iv) WRITE("whitespace lines opening holons are not tangled");
			else WRITE("whitespace lines opening holons are tangled");
			break;
		case HOLONS_ARE_TRIMMED_BELOW_LSCONVENTION:
			if (iv) WRITE("whitespace lines closing holons are not tangled");
			else WRITE("whitespace lines closing holons are tangled");
			break;
		case TANGLED_BETWEEN_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("named holons are not tangled with prefix or suffix");
			else WRITE("named holons are tangled between %S and %S", Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case HOLON_NAME_SYNTAX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("holons are not named");
			else WRITE("holon names are written between %S and %S", Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case FILE_HOLON_NAME_SYNTAX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("holons are not extracted to files");
			else WRITE("holon names to be extracted to files are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case VERBATIM_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no verbatim tangle material syntax");
			else WRITE("verbatim tangle material is written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case COMMENTS_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no web comment syntax");
			else WRITE("web comments are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case INDEX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no index entry syntax");
			else WRITE("index entries are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case IMPORTANT_INDEX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no important index entry syntax");
			else WRITE("important index entries are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case TT_INDEX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no typewritten index entry syntax");
			else WRITE("typewritten index entries are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case IMPORTANT_TT_INDEX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no important typewritten index entry syntax");
			else WRITE("important typewritten index entries are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case NS_INDEX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no nonstandard index entry syntax");
			else WRITE("nonstandard index entries are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case IMPORTANT_NS_INDEX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no important nonstandard index entry syntax");
			else WRITE("important nonstandard index entries are written between %S and %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case LITERAL_CHARACTERS_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("there is no literal character syntax");
			else WRITE("literal %S is written %S",
				Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case HOLONS_STYLED_LSCONVENTION:
			if (iv) WRITE("holon names can contain styling");
			else WRITE("holon names cannot contain styling");
			break;
		case COMMENTS_STYLED_LSCONVENTION:
			if (iv) WRITE("comments can contain styling");
			else WRITE("comments cannot contain styling");
			break;
		case TAGS_SYNTAX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("paragraph tags are not recognised");
			else WRITE("paragraph tags are written between %S and %S", Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case METADATA_IN_STRINGS_SYNTAX_LSCONVENTION:
			if (Str__len(tv) == 0) WRITE("metadata in strings are not recognised");
			else WRITE("metadata in strings are written between %S and %S", Conventions__convert_to_angled(tv), Conventions__convert_to_angled(tv2));
			break;
		case COMMENTARY_MARKUP_LSCONVENTION:
			switch (iv) {
				case MARKDOWN_COMMENTARY_MARKUPCHOICE:
					WRITE("commentary uses Markdown markup"); break;
				case SIMPLIFIED_COMMENTARY_MARKUPCHOICE:
					WRITE("commentary uses simplified markup"); break;
				case TEX_COMMENTARY_MARKUPCHOICE:
					WRITE("commentary uses TeX markup"); break;
			}
			break;
		case SUMMARY_UNDER_TITLE_LSCONVENTION:
			switch (iv) {
				case PURPOSE_SUMMARYCHOICE:
					WRITE("a summary under the title is read as the purpose"); break;
				case PURPOSE_IF_ITALIC_SUMMARYCHOICE:
					WRITE("an italicised summary under the title is read as the purpose"); break;
				case NO_SUMMARYCHOICE:
					WRITE("a summary under the title is not read as the purpose"); break;
			}
			break;
		case LIBRARY_INCLUDES_EARLY_LSCONVENTION:
			if (iv) WRITE("standard library #includes are tangled early in the program");
			else WRITE("standard library #includes are treated like any other code");
			break;
		case TYPEDEFS_EARLY_LSCONVENTION:
			if (iv) WRITE("typedefs are tangled early in the program");
			else WRITE("typedefs are treated like any other code");
			break;
		case TYPEDEF_STRUCTS_EARLY_LSCONVENTION:
			if (iv) WRITE("typedef structs are tangled early and reordered logically");
			else WRITE("typedef structs are treated like any other code");
			break;
		case FUNCTION_PREDECLARATIONS_LSCONVENTION:
			if (iv) WRITE("function predeclarations are tangled automatically");
			else WRITE("functions are treated like any other code");
			break;

		default:
			internal_error("unimplemented convention");
	}
}

#line 292 "inweb/literate-module/Chapter 1/Conventions.w"
ls_conventions *Conventions__new_set(int level) {
	ls_conventions *conventions = CREATE(ls_conventions);
	conventions->level = level;
	for (int i=0; i<NO_DEFINED_LSCONVENTION_VALUES; i++) {
		conventions->setting_made[i] = FALSE;
		conventions->integer_value[i] = 0;
		conventions->textual_value[i] = NULL;
		conventions->textual_value2[i] = NULL;
	}
	return conventions;
}

#line 304 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__set_both(ls_conventions *conventions, int conv, int val, text_stream *text, text_stream *text2) {
	if (conventions == NULL) internal_error("no conventions");
	if ((conv < 0) || (conv >= NO_DEFINED_LSCONVENTION_VALUES)) internal_error("convention out of range");
	conventions->setting_made[conv] = TRUE;
	conventions->integer_value[conv] = val;
	conventions->textual_value[conv] = Conventions__convert_from_angled(text);
	conventions->textual_value2[conv] = Conventions__convert_from_angled(text2);
}

#line 313 "inweb/literate-module/Chapter 1/Conventions.w"
text_stream *Conventions__convert_from_angled(text_stream *text) {
	if (text) {
		text_stream *OUT = Str__new();
		for (int i=0; i<Str__len(text); i++) {
			if (Str__includes_at(text, i, TL_IS_3951)) {
				PUT('\n'); i += 8;
			} else if (Str__includes_at(text, i, TL_IS_3952)) {
				i += 8;
			} else if (Str__includes_at(text, i, TL_IS_3953)) {
				PUT('\n'); i += 6;
			} else if (Str__includes_at(text, i, TL_IS_3954)) {
				PUT('\t'); i += 4;
			} else if (Str__includes_at(text, i, TL_IS_3955)) {
				PUT('<'); i += 10;
			} else if (Str__includes_at(text, i, TL_IS_3956)) {
				PUT('>'); i += 11;
			} else {
				PUT(Str__get_at(text, i));
			}
		}
		return OUT;
	} else {
		return NULL;
	}
}

#line 339 "inweb/literate-module/Chapter 1/Conventions.w"
text_stream *Conventions__convert_to_angled(text_stream *text) {
	text_stream *OUT = Str__new();
	for (int i=0; i<Str__len(text); i++) {
		inchar32_t c = Str__get_at(text, i);
		switch (c) {
			case '\n': WRITE("<NEWLINE>"); break;
			case ' ': if ((i==0) || (i==Str__len(text)-1)) WRITE("<SPACE>"); else PUT(' '); break;
			case '<': WRITE("<LEFTANGLE>"); break;
			case '>': WRITE("<RIGHTANGLE>"); break;
			default: PUT(c); break;
		}
	}
	return OUT;
}

#line 354 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__set_int(ls_conventions *conventions, int conv, int val) {
	Conventions__set_both(conventions, conv, val, NULL, NULL);
}

#line 358 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__set_textual(ls_conventions *conventions, int conv, text_stream *text, text_stream *text2) {
	Conventions__set_both(conventions, conv, 0, text, text2);
}

#line 365 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__parse_declaration(wcl_declaration *D) {
	ls_conventions *conventions = Conventions__new_set(GENERIC_LSCONVENTIONLEVEL);
	text_file_position tfp = D->body_position;
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
		TEMPORARY_TEXT(line)
		Str__copy(line, L);
		Str__trim_white_space(line);
		text_stream *err = Conventions__parse_line(conventions, line);
		if (Str__len(err) > 0) WCL__error(D, &tfp, err);
		DISCARD_TEXT(line);
		tfp.line_count++;
	}
	D->object_declared = STORE_POINTER_ls_conventions(conventions);
}

#line 381 "inweb/literate-module/Chapter 1/Conventions.w"
text_stream *Conventions__parse_line(ls_conventions *conventions, text_stream *line) {
	int iv = 0;
	text_stream *tv = NULL, *tv2 = NULL;
	int conv = -1;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U" *paragraph numbers are visible *")) {
		conv = PARAGRAPH_NUMBERS_VISIBLE_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *paragraph numbers are invisible *")) {
		conv = PARAGRAPH_NUMBERS_VISIBLE_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *namespaces are enforced *")) {
		conv = NAMESPACES_ENFORCED_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *namespaces are unenforced *")) {
		conv = NAMESPACES_ENFORCED_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *sections are numbered sequentially *")) {
		conv = SECTIONS_NUMBERED_SEQUENTIALLY_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *sections are not numbered sequentially *")) {
		conv = SECTIONS_NUMBERED_SEQUENTIALLY_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *paragraphs are numbered sequentially *")) {
		conv = PARAGRAPHS_NUMBERED_SEQUENTIALLY_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *paragraphs are numbered hierarchically *")) {
		conv = PARAGRAPHS_NUMBERED_SEQUENTIALLY_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *metadata key-value pairs are allowed at the top of single-file webs *")) {
		conv = SINGLE_FILE_METADATA_PAIRS_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *metadata key-value pairs are not allowed at the top of single-file webs *")) {
		conv = SINGLE_FILE_METADATA_PAIRS_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *TeX notation is used for mathematics *")) {
		conv = TEX_NOTATION_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *TeX notation is not used for mathematics *")) {
		conv = TEX_NOTATION_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *footnotes are recognised *")) {
		conv = FOOTNOTES_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *footnotes are not recognised *")) {
		conv = FOOTNOTES_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *whitespace lines opening holons are not tangled *")) {
		conv = HOLONS_ARE_TRIMMED_ABOVE_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *whitespace lines opening holons are tangled *")) {
		conv = HOLONS_ARE_TRIMMED_ABOVE_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *whitespace lines closing holons are not tangled *")) {
		conv = HOLONS_ARE_TRIMMED_BELOW_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *whitespace lines closing holons are tangled *")) {
		conv = HOLONS_ARE_TRIMMED_BELOW_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *holon names can be abbreviated *")) {
		conv = HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION; iv = YES_ABBREVCHOICE;
	} else if (Regexp__match(&mr, line, U" *holon names can be abbreviated even at declarations *")) {
		conv = HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION; iv = EVEN_ABBREVCHOICE;
	} else if (Regexp__match(&mr, line, U" *holon names cannot be abbreviated *")) {
		conv = HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION; iv = NO_ABBREVCHOICE;
	} else if (Regexp__match(&mr, line, U" *holon names can contain styling *")) {
		conv = HOLONS_STYLED_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *holon names cannot contain styling *")) {
		conv = HOLONS_STYLED_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *comments can contain styling *")) {
		conv = COMMENTS_STYLED_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *comments cannot contain styling *")) {
		conv = COMMENTS_STYLED_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *holon names are written between (%c+) and (%c+) *")) {
		conv = HOLON_NAME_SYNTAX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *holons are not named *")) {
		conv = HOLON_NAME_SYNTAX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *holon names to be extracted to files are written between (%c+) and (%c+) *")) {
		conv = FILE_HOLON_NAME_SYNTAX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *holons are not extracted to files *")) {
		conv = FILE_HOLON_NAME_SYNTAX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *verbatim tangle material is written between (%c+) and (%c+) *")) {
		conv = VERBATIM_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no verbatim tangle material syntax *")) {
		conv = VERBATIM_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *web comments are written between (%c+) and (%c+) *")) {
		conv = COMMENTS_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no web comment syntax *")) {
		conv = COMMENTS_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *index entries are written between (%c+) and (%c+) *")) {
		conv = INDEX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no index entry syntax *")) {
		conv = INDEX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *important index entries are written between (%c+) and (%c+) *")) {
		conv = IMPORTANT_INDEX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no important index entry syntax *")) {
		conv = IMPORTANT_INDEX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *typewritten index entries are written between (%c+) and (%c+) *")) {
		conv = TT_INDEX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no typewritten index entry syntax *")) {
		conv = TT_INDEX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *important typewritten index entries are written between (%c+) and (%c+) *")) {
		conv = IMPORTANT_TT_INDEX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no important typewritten index entry syntax *")) {
		conv = IMPORTANT_TT_INDEX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *nonstandard index entries are written between (%c+) and (%c+) *")) {
		conv = NS_INDEX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no nonstandard index entry syntax *")) {
		conv = NS_INDEX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *important nonstandard index entries are written between (%c+) and (%c+) *")) {
		conv = IMPORTANT_NS_INDEX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no important nonstandard index entry syntax *")) {
		conv = IMPORTANT_NS_INDEX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *literal (%c+) is written (%c+) *")) {
		conv = LITERAL_CHARACTERS_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *there is no literal character syntax *")) {
		conv = LITERAL_CHARACTERS_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *metadata in strings are written between (%c+) and (%c+) *")) {
		conv = METADATA_IN_STRINGS_SYNTAX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *metadata in strings are not recognised *")) {
		conv = METADATA_IN_STRINGS_SYNTAX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *paragraph tags are written between (%c+) and (%c+) *")) {
		conv = TAGS_SYNTAX_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *paragraph tags are not recognised *")) {
		conv = TAGS_SYNTAX_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *named holons are tangled between (%c+) and (%c+) *")) {
		conv = TANGLED_BETWEEN_LSCONVENTION; tv = mr.exp[0]; tv2 = mr.exp[1];
	} else if (Regexp__match(&mr, line, U" *named holons are not tangled with prefix or suffix *")) {
		conv = TANGLED_BETWEEN_LSCONVENTION; tv = NULL; tv2 = NULL;
	} else if (Regexp__match(&mr, line, U" *commentary uses Markdown markup *")) {
		conv = COMMENTARY_MARKUP_LSCONVENTION; iv = MARKDOWN_COMMENTARY_MARKUPCHOICE;
	} else if (Regexp__match(&mr, line, U" *commentary uses simplified markup *")) {
		conv = COMMENTARY_MARKUP_LSCONVENTION; iv = SIMPLIFIED_COMMENTARY_MARKUPCHOICE;
	} else if (Regexp__match(&mr, line, U" *commentary uses TeX markup *")) {
		conv = COMMENTARY_MARKUP_LSCONVENTION; iv = TEX_COMMENTARY_MARKUPCHOICE;
	} else if (Regexp__match(&mr, line, U" *a summary under the title is read as the purpose *")) {
		conv = SUMMARY_UNDER_TITLE_LSCONVENTION; iv = PURPOSE_SUMMARYCHOICE;
	} else if (Regexp__match(&mr, line, U" *an italicized summary under the title is read as the purpose *")) {
		conv = SUMMARY_UNDER_TITLE_LSCONVENTION; iv = PURPOSE_IF_ITALIC_SUMMARYCHOICE;
	} else if (Regexp__match(&mr, line, U" *an italicised summary under the title is read as the purpose *")) {
		conv = SUMMARY_UNDER_TITLE_LSCONVENTION; iv = PURPOSE_IF_ITALIC_SUMMARYCHOICE;
	} else if (Regexp__match(&mr, line, U" *a summary under the title is not read as the purpose *")) {
		conv = SUMMARY_UNDER_TITLE_LSCONVENTION; iv = NO_SUMMARYCHOICE;
	} else if (Regexp__match(&mr, line, U" *standard library #includes are tangled early in the program *")) {
		conv = LIBRARY_INCLUDES_EARLY_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *standard library #includes are treated like any other code *")) {
		conv = LIBRARY_INCLUDES_EARLY_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *typedefs are tangled early in the program *")) {
		conv = TYPEDEFS_EARLY_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *typedefs are treated like any other code *")) {
		conv = TYPEDEFS_EARLY_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *typedef structs are tangled early and reordered logically *")) {
		conv = TYPEDEF_STRUCTS_EARLY_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *typedef structs are treated like any other code *")) {
		conv = TYPEDEF_STRUCTS_EARLY_LSCONVENTION; iv = FALSE;
	} else if (Regexp__match(&mr, line, U" *function predeclarations are tangled automatically *")) {
		conv = FUNCTION_PREDECLARATIONS_LSCONVENTION; iv = TRUE;
	} else if (Regexp__match(&mr, line, U" *functions are treated like any other code *")) {
		conv = FUNCTION_PREDECLARATIONS_LSCONVENTION; iv = FALSE;
	} else {
		text_stream *err = Str__new();
		WRITE_TO(err, "unknown convention: %S", line);
		return err;
	}
	Regexp__dispose_of(&mr);
	switch (Conventions__type(conv)) {
		case INT_LSCONVENTIONTYPE:     Conventions__set_int(conventions, conv, iv); break;
		case TEXTUAL_LSCONVENTIONTYPE: Conventions__set_textual(conventions, conv, tv, NULL); break;
		case TEXTUAL_PAIR_LSCONVENTIONTYPE: Conventions__set_textual(conventions, conv, tv, tv2); break;
		case BOTH_LSCONVENTIONTYPE:    Conventions__set_both(conventions, conv, iv, tv, NULL); break;
	}
	return NULL;
}

#line 538 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__resolve_declaration(wcl_declaration *D) {
}

#line 541 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__set_level(wcl_declaration *D, int level) {
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations) {
		if (X->declaration_type == CONVENTIONS_WCLTYPE) {
			ls_conventions *conventions = RETRIEVE_POINTER_ls_conventions(X->object_declared);
			conventions->level = level;
		}
	}
}

#line 551 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__apply(linked_list *L, wcl_declaration *D) {
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations) {
		if (X->declaration_type == CONVENTIONS_WCLTYPE) {
			ls_conventions *conventions = RETRIEVE_POINTER_ls_conventions(X->object_declared);
			ADD_TO_LINKED_LIST(conventions, ls_conventions, L);
		}
	}
}

#line 564 "inweb/literate-module/Chapter 1/Conventions.w"
ls_conventions *Conventions__find(linked_list *L, int conv) {
	if (L == NULL) internal_error("no list");
	if ((conv < 0) || (conv >= NO_DEFINED_LSCONVENTION_VALUES)) internal_error("convention out of range");
	ls_conventions *conventions = NULL, *C;
	LOOP_OVER_LINKED_LIST(C, ls_conventions, L)
		if (C->setting_made[conv])
			conventions = C;
	if (conventions == NULL) internal_error("unresolved convention");
	return conventions;
}

#line 575 "inweb/literate-module/Chapter 1/Conventions.w"
int Conventions__get_int_from(linked_list *L, int conv) {
	ls_conventions *conventions = Conventions__find(L, conv);
	return conventions->integer_value[conv];
}

#line 580 "inweb/literate-module/Chapter 1/Conventions.w"
text_stream *Conventions__get_textual_from(linked_list *L, int conv) {
	ls_conventions *conventions = Conventions__find(L, conv);
	return conventions->textual_value[conv];
}

#line 585 "inweb/literate-module/Chapter 1/Conventions.w"
text_stream *Conventions__get_textual2_from(linked_list *L, int conv) {
	ls_conventions *conventions = Conventions__find(L, conv);
	return conventions->textual_value2[conv];
}

#line 590 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__diagnose(OUTPUT_STREAM, linked_list *L, int fuller) {
	for (int conv=0; conv<NO_DEFINED_LSCONVENTION_VALUES; conv++) {
		ls_conventions *C, *last = NULL;
		LOOP_OVER_LINKED_LIST(C, ls_conventions, L)
			if (C->setting_made[conv])
				last = C;
		LOOP_OVER_LINKED_LIST(C, ls_conventions, L)
			if (C->setting_made[conv]) {
				if ((fuller) || (C == last)) {
					switch (C->level) {
						case GENERIC_LSCONVENTIONLEVEL:  WRITE("(generic)  "); break;
						case NOTATION_LSCONVENTIONLEVEL: WRITE("(notation) "); break;
						case LANGUAGE_LSCONVENTIONLEVEL: WRITE("(language) "); break;
						case PERSONAL_LSCONVENTIONLEVEL: WRITE("(-using)   "); break;
						case COLONY_LSCONVENTIONLEVEL:   WRITE("(colony)   "); break;
						case WEB_LSCONVENTIONLEVEL:      WRITE("(web)      "); break;
					}
					Conventions__describe(OUT, conv, C->integer_value[conv], C->textual_value[conv], C->textual_value2[conv]);
					WRITE("\n");
				}
			}
	}
}

#line 617 "inweb/literate-module/Chapter 1/Conventions.w"
ls_conventions *Conventions__generic(void) {
	static ls_conventions *generic = NULL;
	if (generic == NULL) {
		generic = Conventions__new_set(GENERIC_LSCONVENTIONLEVEL);

		Conventions__set_int(generic, PARAGRAPH_NUMBERS_VISIBLE_LSCONVENTION, TRUE);
		Conventions__set_int(generic, NAMESPACES_ENFORCED_LSCONVENTION, FALSE);
		Conventions__set_int(generic, SECTIONS_NUMBERED_SEQUENTIALLY_LSCONVENTION, FALSE);
		Conventions__set_int(generic, PARAGRAPHS_NUMBERED_SEQUENTIALLY_LSCONVENTION, FALSE);
		Conventions__set_int(generic, SINGLE_FILE_METADATA_PAIRS_LSCONVENTION, TRUE);
		Conventions__set_int(generic, HOLONS_ARE_TRIMMED_ABOVE_LSCONVENTION, FALSE);
		Conventions__set_int(generic, HOLONS_ARE_TRIMMED_BELOW_LSCONVENTION, FALSE);
		Conventions__set_int(generic, HOLONS_STYLED_LSCONVENTION, TRUE);
		Conventions__set_int(generic, COMMENTS_STYLED_LSCONVENTION, FALSE);
		Conventions__set_int(generic, TEX_NOTATION_LSCONVENTION, TRUE);
		Conventions__set_int(generic, FOOTNOTES_LSCONVENTION, TRUE);
		Conventions__set_int(generic, HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION, YES_ABBREVCHOICE);
		Conventions__set_int(generic, COMMENTARY_MARKUP_LSCONVENTION, MARKDOWN_COMMENTARY_MARKUPCHOICE);
		Conventions__set_int(generic, SUMMARY_UNDER_TITLE_LSCONVENTION, NO_SUMMARYCHOICE);
		Conventions__set_int(generic, LIBRARY_INCLUDES_EARLY_LSCONVENTION, FALSE);
		Conventions__set_int(generic, TYPEDEFS_EARLY_LSCONVENTION, FALSE);
		Conventions__set_int(generic, TYPEDEF_STRUCTS_EARLY_LSCONVENTION, FALSE);
		Conventions__set_int(generic, FUNCTION_PREDECLARATIONS_LSCONVENTION, FALSE);

		Conventions__set_textual(generic, HOLON_NAME_SYNTAX_LSCONVENTION, TL_IS_3957, TL_IS_3958);
		Conventions__set_textual(generic, FILE_HOLON_NAME_SYNTAX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, VERBATIM_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, METADATA_IN_STRINGS_SYNTAX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, TAGS_SYNTAX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, TANGLED_BETWEEN_LSCONVENTION, TL_IS_3959, TL_IS_3960);

		Conventions__set_textual(generic, COMMENTS_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, INDEX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, IMPORTANT_INDEX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, TT_INDEX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, IMPORTANT_TT_INDEX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, NS_INDEX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, IMPORTANT_NS_INDEX_LSCONVENTION, NULL, NULL);
		Conventions__set_textual(generic, LITERAL_CHARACTERS_LSCONVENTION, NULL, NULL);
	}
	return generic;
}

#line 660 "inweb/literate-module/Chapter 1/Conventions.w"
linked_list *Conventions__generic_set(void) {
	linked_list *conventions = NEW_LINKED_LIST(ls_conventions);
	ls_conventions *generic = Conventions__generic();
	ADD_TO_LINKED_LIST(generic, ls_conventions, conventions);
	return conventions;
}

#line 667 "inweb/literate-module/Chapter 1/Conventions.w"
linked_list *Conventions__applicable(ls_web *W, ls_colony *C) {
	ls_conventions *generic = Conventions__generic();
	linked_list *L = NEW_LINKED_LIST(ls_conventions);
	ADD_TO_LINKED_LIST(generic, ls_conventions, L);
	if (W) {
		programming_language *pl = W->web_language;
		if (pl) Conventions__apply(L, pl->declaration);
		ls_notation *ntn = W->web_notation;
		if (ntn) Conventions__apply(L, ntn->declaration);
	}
	Conventions__set_level(WCL__global_resources_declaration(), PERSONAL_LSCONVENTIONLEVEL);
	Conventions__apply(L, WCL__global_resources_declaration());
	if (C) Conventions__apply(L, C->declaration);
	if (W) Conventions__apply(L, W->declaration);
	return L;
}

#line 684 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__establish(ls_web *W, ls_colony *C) {
	W->conventions = Conventions__applicable(W, C);
}

#line 688 "inweb/literate-module/Chapter 1/Conventions.w"
void Conventions__show(OUTPUT_STREAM, ls_web *W, int fuller) {
	Conventions__diagnose(OUT, W->conventions, fuller);
}

#line 692 "inweb/literate-module/Chapter 1/Conventions.w"
int Conventions__get_int(ls_web *W, int conv) {
	return Conventions__get_int_from(W->conventions, conv);
}

#line 696 "inweb/literate-module/Chapter 1/Conventions.w"
text_stream *Conventions__get_textual(ls_web *W, int conv) {
	return Conventions__get_textual_from(W->conventions, conv);
}

#line 700 "inweb/literate-module/Chapter 1/Conventions.w"
text_stream *Conventions__get_textual2(ls_web *W, int conv) {
	return Conventions__get_textual2_from(W->conventions, conv);
}

#line 58 "inweb/literate-module/Chapter 2/Literate Source.w"
ls_unit *LiterateSource__begin_unit(ls_section *S, ls_notation *ntn,
	programming_language *language, pathname *extracts_path, ls_web *context) {
	ls_unit *lsu = CREATE(ls_unit);
	lsu->unit_notation = ntn;
	lsu->partition_notation = NULL;
	lsu->language = language;

	lsu->owning_section = S;

	lsu->heading = LineClassification__unclassified();
	lsu->purpose = LineClassification__unclassified();
	lsu->first_par = NULL;
	lsu->last_par = NULL;

	lsu->local_holon_namespace = Holons__new_namespace(context, lsu);

	lsu->lines_read = 0;
	lsu->errors = NEW_LINKED_LIST(ls_error);

	lsu->incomplete = TRUE;
	lsu->eligible_to_have_implicit_purpose = FALSE;
	lsu->window_for_implicit_purpose_open = TRUE;
	lsu->extracts_path = extracts_path;
	lsu->context = context;
	lsu->temp_first_line = NULL;
	lsu->temp_last_line = NULL;
	lsu->spool_point = NULL;
	return lsu;
}

#line 92 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__add_purpose(ls_unit *lsu, text_file_position *tfp, text_stream *text) {
	ls_line *line = LiterateSource__feed_line_segment(lsu, tfp, text, COMMENTARY_MAJLC, PURPOSE_MINLC);
	line->classification.operand1 = Str__duplicate(text);
}

#line 102 "inweb/literate-module/Chapter 2/Literate Source.w"
ls_line *LiterateSource__feed_line(ls_unit *lsu, text_file_position *tfp, text_stream *text) {
	if (lsu) lsu->lines_read++;
	return LiterateSource__feed_line_segment(lsu, tfp, text, NO_MINLC, NO_MINLC);
}

#line 113 "inweb/literate-module/Chapter 2/Literate Source.w"
ls_line *LiterateSource__feed_line_segment(ls_unit *lsu, text_file_position *tfp,
	text_stream *text, int major, int minor) {
	if (lsu == NULL) internal_error("no unit to feed lines to");
	if (lsu->incomplete == FALSE) internal_error("too late to for lines: unit already completed");

	ls_class_parsing res;
	
{
#line 138 "inweb/literate-module/Chapter 2/Literate Source.w"
	if (major != UNCLASSIFIED_MAJLC) {
		res = LineClassification__new_results(major, minor);
	} else {
		ls_class last_cf;
		if (lsu->temp_last_line == NULL) last_cf = LineClassification__unclassified();
		else last_cf = lsu->temp_last_line->classification;
		int sff = FALSE;
		if ((lsu->context) && (lsu->context->single_file)) sff = TRUE;
		res = LineClassification__classify(lsu->unit_notation, text, &last_cf, sff);
		if ((sff) && (res.cf.major == COMMENTARY_MAJLC) && (res.cf.minor == PURPOSE_MINLC)) {
			Bibliographic__set_datum(lsu->context, TL_IS_3961, res.cf.operand1);
		}
		if ((sff) && (res.cf.major == PARAGRAPH_START_MAJLC) && (res.cf.minor == SECTION_HEADING_MINLC)) {
			if (Str__len(res.cf.operand2) > 0)
				Bibliographic__set_datum(lsu->context, TL_IS_3962, res.cf.operand2);
			if (Str__len(res.cf.operand3) > 0) {
				semantic_version_number V = VersionNumbers__from_text(res.cf.operand3);
				if (VersionNumbers__is_null(V)) {
					WRITE_TO(res.error, "no such version number as '%S'", res.cf.operand3);
				} else {
					if (Str__len(V.build_metadata) > 0) {
						TEMPORARY_TEXT(plus)
						WRITE_TO(plus, "+%S", V.build_metadata);
						Bibliographic__set_datum(lsu->context, TL_IS_3963, plus);
						DISCARD_TEXT(plus)
					}
					if (V.prerelease_segments) {
						TEMPORARY_TEXT(minus)
						int c = 0;
						text_stream *T;
						LOOP_OVER_LINKED_LIST(T, text_stream, V.prerelease_segments) {
							if (c++ == 0) WRITE_TO(minus, "-"); else WRITE_TO(minus, ".");
							WRITE_TO(minus, "%S", T);
						}
						Bibliographic__set_datum(lsu->context, TL_IS_3964, minus);
						DISCARD_TEXT(minus)
					}
					if ((V.prerelease_segments) || (Str__len(V.build_metadata) > 0))
						Bibliographic__set_datum(lsu->context, TL_IS_3965, res.cf.operand3);
					else
						Bibliographic__preset_datum(lsu->context, TL_IS_3966, res.cf.operand3);
					V.build_metadata = NULL; V.prerelease_segments = NULL;
					TEMPORARY_TEXT(numbers)
					WRITE_TO(numbers, "%v", &V);
					Bibliographic__set_datum(lsu->context, TL_IS_3967, numbers);
					DISCARD_TEXT(numbers)
				}
			}
		}
		if ((res.cf.major == COMMENTARY_MAJLC) && (lsu->window_for_implicit_purpose_open)) {
			if (Str__is_whitespace(text) == FALSE)
				lsu->eligible_to_have_implicit_purpose = TRUE;
		} else {
			if ((res.cf.major != PARAGRAPH_START_MAJLC) ||
				(res.cf.minor == HEADING_COMMAND_MINLC))
				lsu->window_for_implicit_purpose_open = FALSE;
		}
	}

}
#line 119 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 203 "inweb/literate-module/Chapter 2/Literate Source.w"
	if (res.implies_extract_end)
		LiterateSource__feed_line_segment(lsu, tfp, TL_IS_3968,
			EXTRACT_END_MAJLC, NO_MINLC);
	if (res.implies_paragraph)
		LiterateSource__feed_line_segment(lsu, tfp, TL_IS_3969,
			PARAGRAPH_START_MAJLC, NO_MINLC);
	if (res.implies_extract)
		LiterateSource__feed_line_segment(lsu, tfp, TL_IS_3970,
			EXTRACT_START_MAJLC, CODE_MINLC);

}
#line 120 "inweb/literate-module/Chapter 2/Literate Source.w"
;

	ls_line *line = LiterateSource__new_line(tfp, text, res.cf);
	if (Str__len(res.error) > 0) WebErrors__record_in_unit(res.error, line, lsu);
	if (res.index_marks) line->index_marks = res.index_marks;

	
{
#line 216 "inweb/literate-module/Chapter 2/Literate Source.w"
	line->prev_line = lsu->temp_last_line;
	if (lsu->temp_first_line == NULL) lsu->temp_first_line = line;
	else lsu->temp_last_line->next_line = line;
	lsu->temp_last_line = line;

}
#line 126 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 230 "inweb/literate-module/Chapter 2/Literate Source.w"
	if (Str__len(res.residue) > 0)
		LiterateSource__feed_line_segment(lsu, tfp, res.residue,
			res.residue_cf.major, res.residue_cf.minor);

}
#line 127 "inweb/literate-module/Chapter 2/Literate Source.w"
;

	return line;
}

#line 240 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__feed_paragraph_start(ls_unit *lsu, text_file_position *tfp) {
	if (lsu) lsu->lines_read++;
	LiterateSource__feed_line_segment(lsu, tfp, TL_IS_3971, PARAGRAPH_START_MAJLC, NO_MINLC);
}

#line 245 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__feed_code_start(ls_unit *lsu, text_file_position *tfp) {
	if (lsu) lsu->lines_read++;
	LiterateSource__feed_line_segment(lsu, tfp, TL_IS_3972, EXTRACT_START_MAJLC, CODE_MINLC);
}

#line 250 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__feed_code_line(ls_unit *lsu, text_file_position *tfp, text_stream *text) {
	if (lsu) lsu->lines_read++;
	ls_line *line = LiterateSource__feed_line_segment(lsu, tfp, text, EXTRACT_MATTER_MAJLC, NO_MINLC);
	line->classification.operand1 = Str__duplicate(text);
}

#line 256 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__feed_code_end(ls_unit *lsu, text_file_position *tfp) {
	if (lsu) lsu->lines_read++;
	LiterateSource__feed_line_segment(lsu, tfp, TL_IS_3973, EXTRACT_END_MAJLC, NO_MINLC);
}

#line 282 "inweb/literate-module/Chapter 2/Literate Source.w"
ls_line *LiterateSource__new_line(text_file_position *tfp, text_stream *text, ls_class cf) {
	ls_line *line = CREATE(ls_line);
	if (tfp) line->origin = *tfp; else line->origin = TextFiles__nowhere();
	line->text = Str__duplicate(text);

	line->analysis_ref = NULL;
	line->classification = cf;
	line->footnote_text = NULL;
	line->suppress_tangling = FALSE;
	line->index_marks = NULL;

	line->owning_chunk = NULL;
	line->prev_line = NULL;
	line->next_line = NULL;
	return line;
}

#line 306 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__complete_unit(ls_unit *lsu) {
	
{
#line 332 "inweb/literate-module/Chapter 2/Literate Source.w"
	if (lsu == NULL) internal_error("no unit to complete");
	if (lsu->incomplete == FALSE) internal_error("too late: unit already completed");
	lsu->incomplete = FALSE;

	if (TRACE_RAW_LS_LINE_LIST > 0) {
		ls_line *line = lsu->temp_first_line;
		int lc = 0;
		while ((lc < TRACE_RAW_LS_LINE_LIST) && (line)) {
			lc++;
			WRITE_TO(STDERR, "%d: %d/%d <%S> <%S> <%S>\n", lc,
				line->classification.major, line->classification.minor,
				line->text, line->classification.operand1, line->classification.operand2);
			line = line->next_line;
		}
	}

}
#line 307 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 354 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_line *top = lsu->temp_first_line;
	
{
#line 375 "inweb/literate-module/Chapter 2/Literate Source.w"
	while ((top) &&
		(((top->classification.major == COMMENTARY_MAJLC) &&
			(Str__is_whitespace(top->classification.operand1))) ||
		((top->classification.major == PARAGRAPH_START_MAJLC) &&
			(top->classification.minor != SECTION_HEADING_MINLC))))
		top = top->next_line;

}
#line 355 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	if ((top) && (top->classification.minor == SECTION_HEADING_MINLC)) {
		lsu->heading = top->classification;
		lsu->temp_first_line = top->next_line;
		if (lsu->temp_first_line) lsu->temp_first_line->prev_line = NULL;
		else lsu->temp_last_line = NULL;
		top = lsu->temp_first_line;
		
{
#line 375 "inweb/literate-module/Chapter 2/Literate Source.w"
	while ((top) &&
		(((top->classification.major == COMMENTARY_MAJLC) &&
			(Str__is_whitespace(top->classification.operand1))) ||
		((top->classification.major == PARAGRAPH_START_MAJLC) &&
			(top->classification.minor != SECTION_HEADING_MINLC))))
		top = top->next_line;

}
#line 362 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	}
	if ((top) && (top->classification.minor == PURPOSE_MINLC)) {
		lsu->purpose = top->classification;
		lsu->temp_first_line = top->next_line;
		if (lsu->temp_first_line) lsu->temp_first_line->prev_line = NULL;
		else lsu->temp_last_line = NULL;
	}

}
#line 308 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 393 "inweb/literate-module/Chapter 2/Literate Source.w"
	for (ls_line *line = lsu->temp_first_line; line; line = line->next_line) {
		if ((line->classification.major == EXTRACT_START_MAJLC) &&
			((line->classification.minor == TEXT_FROM_MINLC) ||
				(line->classification.minor == TEXT_FROM_AS_MINLC))) {
			filename *F = Filenames__from_text_relative(
				lsu->extracts_path, line->classification.operand2);
			if (TextFiles__exists(F)) {
				lsu->spool_point = line;
				TextFiles__read(F, FALSE, "can't open extract file", TRUE,
					LiterateSource__spool_line, NULL, (void *) lsu);
				if (line->classification.minor == TEXT_FROM_MINLC)
					line->classification.minor = TEXT_MINLC;
				else {
					line->classification.minor = TEXT_AS_MINLC;
				}
			} else {
				line->classification.major = COMMENTARY_MAJLC;
				line->classification.minor = NO_MINLC;
				line->classification.operand1 = Str__new();
				WRITE_TO(line->classification.operand1, "(No such file as %f)", F);
				line->text = line->classification.operand1;
			}
		}
	}

}
#line 309 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 461 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_paragraph *par = NULL;
	ls_chunk *chunk = NULL;
	int next_par_number = 1;
	for (ls_line *line = lsu->temp_first_line; line; line = line->next_line) {
		if ((line->classification.major == PARAGRAPH_START_MAJLC) || (par == NULL)) {
			
{
#line 560 "inweb/literate-module/Chapter 2/Literate Source.w"
	par = CREATE(ls_paragraph);
	par->owning_unit = lsu;
	par->prev_par = lsu->last_par;
	par->next_par = NULL;
	if (lsu->first_par == NULL) lsu->first_par = par;
	else lsu->last_par->next_par = par;
	lsu->last_par = par;

	par->paragraph_number = Str__new();
	WRITE_TO(par->paragraph_number, "%d", next_par_number++);
	par->titling = line->classification;
	par->holon = NULL;
	par->taggings = NULL;

	par->first_chunk = NULL;
	par->last_chunk = NULL;
	par->footnote_count = 0;
	par->footnotes = NULL;

	par->parent_paragraph = NULL;
	par->next_child_number = 0;

}
#line 466 "inweb/literate-module/Chapter 2/Literate Source.w"
;
			
{
#line 518 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_index_mark *ie;
	LOOP_OVER_LINKED_LIST(ie, ls_index_mark, line->index_marks) {
		WebNotation__postprocess(ie->text, lsu->unit_notation);
		WebIndexing__index_at(ie, par);
	}

}
#line 467 "inweb/literate-module/Chapter 2/Literate Source.w"
;
			chunk = NULL;
			if (line->classification.major == PARAGRAPH_START_MAJLC) continue;
		}
		
{
#line 518 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_index_mark *ie;
	LOOP_OVER_LINKED_LIST(ie, ls_index_mark, line->index_marks) {
		WebNotation__postprocess(ie->text, lsu->unit_notation);
		WebIndexing__index_at(ie, par);
	}

}
#line 471 "inweb/literate-module/Chapter 2/Literate Source.w"
;

		int ct;
		switch (line->classification.major) {
			case EXTRACT_START_MAJLC:        ct = EXTRACT_LSCT; break;
			case EXTRACT_MATTER_MAJLC:       ct = EXTRACT_LSCT; break;
			case EXTRACT_END_MAJLC:          ct = EXTRACT_LSCT; break;
			case COMMENTARY_MAJLC:           ct = COMMENTARY_LSCT; break;
			case DEFINITION_MAJLC:           ct = DEFINITION_LSCT; break;
			case DEFINITION_CONTINUED_MAJLC: ct = DEFINITION_LSCT; break;
			case QUOTATION_MAJLC:            ct = QUOTATION_LSCT; break;
			case HOLON_DECLARATION_MAJLC:
				ct = HOLON_DECLARATION_LSCT;
				switch (line->classification.minor) {
					case ADDENDUM_MINLC:      ct = HOLON_ADDENDUM_LSCT; break;
					case FILE_MINLC:          ct = HOLON_FILE_LSCT; break;
					case FILE_ADDENDUM_MINLC: ct = HOLON_FILE_ADDENDUM_LSCT; break;
				}
				break;
			case INSERTION_MAJLC:            ct = INSERTION_LSCT; break;
			case DEFINITIONS_HERE_MAJLC:     ct = DEFINITIONS_HERE_LSCT; break;
			case CLASSES_HERE_MAJLC:         ct = CLASSES_HERE_LSCT; break;
			default:                         ct = OTHER_LSCT; break;
		}
		if ((chunk == NULL) || (ct != chunk->chunk_type) ||
			(line->classification.major == DEFINITION_MAJLC) ||
			(line->classification.major == INSERTION_MAJLC) ||
			(line->classification.major == HOLON_DECLARATION_MAJLC))
			
{
#line 637 "inweb/literate-module/Chapter 2/Literate Source.w"
	chunk = CREATE(ls_chunk);
	chunk->owner = par;
	chunk->prev_chunk = par->last_chunk;
	chunk->next_chunk = NULL;
	if (par->first_chunk == NULL) par->first_chunk = chunk;
	else par->last_chunk->next_chunk = chunk;
	par->last_chunk = chunk;

	chunk->chunk_type = ct;
	chunk->metadata = LineClassification__unclassified();
	chunk->onset_line = line;

	chunk->holon = NULL;
	chunk->plainer = FALSE;
	chunk->hyperlinked = FALSE;
	chunk->extract_to = NULL;
	chunk->extract_language = NULL;
	chunk->code_excerpt = NULL;

	chunk->symbol_defined = NULL;
	chunk->symbol_value = NULL;

	chunk->as_markdown = NULL;

	chunk->carousel_caption_position = 0;

	chunk->first_line = line;
	if (line) line->owning_chunk = chunk;
	chunk->last_line = line;

}
#line 499 "inweb/literate-module/Chapter 2/Literate Source.w"

		else
			
{
#line 668 "inweb/literate-module/Chapter 2/Literate Source.w"
	chunk->last_line->next_line = line;
	chunk->last_line = line;

}
#line 501 "inweb/literate-module/Chapter 2/Literate Source.w"
;

		if (line->classification.major == INSERTION_MAJLC)
			
{
#line 675 "inweb/literate-module/Chapter 2/Literate Source.w"
	switch (line->classification.minor) {
		case AUDIO_MINLC:          ParagraphTags__tag(par, TL_IS_3974); break;
		case EMBEDDED_AV_MINLC:    ParagraphTags__tag(par, TL_IS_3975); break;
		case FIGURE_MINLC:         ParagraphTags__tag(par, TL_IS_3976); break;
		case DOWNLOAD_MINLC:       ParagraphTags__tag(par, TL_IS_3977); break;
		case VIDEO_MINLC:          ParagraphTags__tag(par, TL_IS_3978); break;
		case HTML_MINLC:           ParagraphTags__tag(par, TL_IS_3979); break;
		case CAROUSEL_ABOVE_MINLC: ParagraphTags__tag(par, TL_IS_3980); break;
		case CAROUSEL_BELOW_MINLC: ParagraphTags__tag(par, TL_IS_3981); break;
		case CAROUSEL_SLIDE_MINLC: ParagraphTags__tag(par, TL_IS_3982); break;
		case CAROUSEL_END_MINLC:   ParagraphTags__tag(par, TL_IS_3983); break;
	}

}
#line 504 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	}

	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par)
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
			chunk->first_line->prev_line = NULL;
			chunk->last_line->next_line = NULL;
			if (chunk->chunk_type == COMMENTARY_LSCT)
				LiterateSource__process_chunk(chunk, lsu->unit_notation->commentary_preprocessor);
		}

	lsu->temp_first_line = NULL; lsu->temp_last_line = NULL;

}
#line 310 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 697 "inweb/literate-module/Chapter 2/Literate Source.w"
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
			if (chunk->chunk_type == COMMENTARY_LSCT)
				
{
#line 725 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_line *first_dark = NULL;
	ls_line *last_dark = NULL;
	for (ls_line *line = chunk->first_line; line; line = line->next_line) {
		if (Str__is_whitespace(line->classification.operand1) == FALSE) {
			if (first_dark == NULL) first_dark = line;
			last_dark = line;
		}
	}
	if (first_dark == NULL) {
		LiterateSource__remove_chunk_from_par(chunk, par);
	} else {
		chunk->first_line = first_dark;
		chunk->last_line = last_dark;
		chunk->first_line->prev_line = NULL;
		chunk->last_line->next_line = NULL;
	}

}
#line 700 "inweb/literate-module/Chapter 2/Literate Source.w"
;

			if (chunk->chunk_type == EXTRACT_LSCT)
				
{
#line 792 "inweb/literate-module/Chapter 2/Literate Source.w"
	chunk->metadata = LineClassification__new(EXTRACT_START_MAJLC, CODE_MINLC);
	chunk->onset_line = chunk->first_line;
	if (chunk->onset_line) chunk->onset_line->owning_chunk = chunk;
	if ((chunk->first_line) && (chunk->first_line->classification.major == EXTRACT_START_MAJLC)) {
		chunk->metadata = chunk->first_line->classification;
		chunk->first_line = chunk->first_line->next_line;
		if (chunk->first_line == NULL) chunk->last_line = NULL;
		else chunk->first_line->prev_line = NULL;
	}
	if ((chunk->last_line) && (chunk->last_line->classification.major == EXTRACT_END_MAJLC)) {
		chunk->last_line = chunk->last_line->prev_line;
		if (chunk->last_line == NULL) chunk->first_line = NULL;
		else chunk->last_line->next_line = NULL;
	}
	if (chunk->first_line == NULL) LiterateSource__remove_chunk_from_par(chunk, par);
	else {
		int trim_above = lsu->unit_notation->holons_trimmed_above,
		    trim_below = lsu->unit_notation->holons_trimmed_below;
		if ((trim_above) && (trim_below))
			
{
#line 725 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_line *first_dark = NULL;
	ls_line *last_dark = NULL;
	for (ls_line *line = chunk->first_line; line; line = line->next_line) {
		if (Str__is_whitespace(line->classification.operand1) == FALSE) {
			if (first_dark == NULL) first_dark = line;
			last_dark = line;
		}
	}
	if (first_dark == NULL) {
		LiterateSource__remove_chunk_from_par(chunk, par);
	} else {
		chunk->first_line = first_dark;
		chunk->last_line = last_dark;
		chunk->first_line->prev_line = NULL;
		chunk->last_line->next_line = NULL;
	}

}
#line 811 "inweb/literate-module/Chapter 2/Literate Source.w"

		else if (trim_above)
			
{
#line 745 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_line *first_dark = NULL;
	ls_line *last_dark = NULL;
	for (ls_line *line = chunk->first_line; line; line = line->next_line) {
		if (Str__is_whitespace(line->classification.operand1) == FALSE) {
			if (first_dark == NULL) first_dark = line;
			last_dark = line;
		}
	}
	if (first_dark == NULL) {
		LiterateSource__remove_chunk_from_par(chunk, par);
	} else {
		chunk->first_line = first_dark;
		chunk->first_line->prev_line = NULL;
	}

}
#line 813 "inweb/literate-module/Chapter 2/Literate Source.w"

		else if (trim_below)
			
{
#line 761 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_line *first_dark = NULL;
	ls_line *last_dark = NULL;
	for (ls_line *line = chunk->first_line; line; line = line->next_line) {
		if (Str__is_whitespace(line->classification.operand1) == FALSE) {
			if (first_dark == NULL) first_dark = line;
			last_dark = line;
		}
	}
	if (first_dark == NULL) {
		LiterateSource__remove_chunk_from_par(chunk, par);
	} else {
		chunk->last_line = last_dark;
		chunk->last_line->next_line = NULL;
	}

}
#line 815 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	}

}
#line 703 "inweb/literate-module/Chapter 2/Literate Source.w"
;

			if (chunk->chunk_type == DEFINITION_LSCT)
				
{
#line 827 "inweb/literate-module/Chapter 2/Literate Source.w"
	chunk->metadata = chunk->first_line->classification;
	ls_line *last_dark = chunk->last_line;
	for (ls_line *line = chunk->first_line; line; line = line->next_line)
		if ((line->classification.major != DEFINITION_CONTINUED_MAJLC) ||
			(Str__is_whitespace(line->classification.operand1) == FALSE))
			last_dark = line;
	if (last_dark == NULL) internal_error("definition without header");
	chunk->last_line = last_dark;
	chunk->last_line->next_line = NULL;
	chunk->last_line->owning_chunk = chunk;
	match_results mr = Regexp__create_mr();
	TEMPORARY_TEXT(defn)
	WRITE_TO(defn, "%S", chunk->first_line->classification.operand1);
	if ((chunk->first_line->classification.minor == ENUMERATE_COMMAND_MINLC) &&
		(Regexp__match(&mr, chunk->first_line->classification.operand2, U"from (%c+)"))) {
		WRITE_TO(defn, " %S", mr.exp[0]);
	} else {
		WRITE_TO(defn, " %S", chunk->first_line->classification.operand2);
	}
	chunk->code_excerpt = CodeExcerpts__new();
	CodeExcerpts__parse(lsu->local_holon_namespace, chunk->code_excerpt, chunk->first_line, defn,
		lsu->unit_notation, lsu->language);
	TEMPORARY_TEXT(mini_tangle)
	holon_splice *hs;
	LOOP_OVER_CODE_EXCERPT(hs, chunk->code_excerpt) {
		if ((hs->type == CODE_LSHST) ||
			(hs->type == VERBATIM_LSHST))
			WRITE_TO(mini_tangle, "%S", hs->texts[0]);
		if ((hs->type == EXPANSION_LSHST) ||
			(hs->type == FILE_EXPANSION_LSHST))
			WebErrors__record_at(TL_IS_3984,
				chunk->first_line);
	}
	chunk->symbol_defined = Str__new();
	chunk->symbol_value = Str__new();
	int i=0;
	while (Characters__is_whitespace(Str__get_at(mini_tangle, i))) i++;
	while ((Str__get_at(mini_tangle, i)) &&
			(Characters__is_whitespace(Str__get_at(mini_tangle, i)) == FALSE)) {
		PUT_TO(chunk->symbol_defined, Str__get_at(mini_tangle, i));
		i++;
	}
	while (Characters__is_whitespace(Str__get_at(mini_tangle, i))) i++;
	hs = FIRST_IN_LINKED_LIST(holon_splice, chunk->code_excerpt->splice_list);
	if ((hs == NULL) || (hs->type != CODE_LSHST))
		WebErrors__record_at(TL_IS_3985,
			chunk->first_line);
	else Str__delete_n_characters(hs->texts[0], i);
	while (Str__get_at(mini_tangle, i)) {
		PUT_TO(chunk->symbol_value, Str__get_at(mini_tangle, i));
		i++;
	}
	DISCARD_TEXT(mini_tangle)
	DISCARD_TEXT(defn)
	Str__trim_white_space(chunk->symbol_value);
	Regexp__dispose_of(&mr);

}
#line 706 "inweb/literate-module/Chapter 2/Literate Source.w"
;

			if (chunk->chunk_type == HOLON_DECLARATION_LSCT)
				chunk->metadata = chunk->first_line->classification;

			if (chunk->chunk_type == INSERTION_LSCT)
				
{
#line 885 "inweb/literate-module/Chapter 2/Literate Source.w"
	chunk->metadata = chunk->first_line->classification;
	if (chunk->metadata.minor == CAROUSEL_BELOW_MINLC) {
		chunk->carousel_caption_position = -1;
		chunk->metadata.minor = CAROUSEL_SLIDE_MINLC;
		chunk->first_line->classification.minor = CAROUSEL_SLIDE_MINLC;
	} else if (chunk->metadata.minor == CAROUSEL_ABOVE_MINLC) {
		chunk->carousel_caption_position = 1;
		chunk->metadata.minor = CAROUSEL_SLIDE_MINLC;
		chunk->first_line->classification.minor = CAROUSEL_SLIDE_MINLC;
	}

}
#line 712 "inweb/literate-module/Chapter 2/Literate Source.w"
;
		}
		if ((Str__is_whitespace(par->titling.operand1)) &&
			(Str__is_whitespace(par->titling.operand2)) &&
			(par->first_chunk == NULL)) {
			LiterateSource__remove_par_from_unit(par, lsu);
		}
	}

}
#line 311 "inweb/literate-module/Chapter 2/Literate Source.w"
;

	if ((LiterateSource__unit_has_purpose(lsu) == FALSE) &&
		(lsu->eligible_to_have_implicit_purpose))
		
{
#line 900 "inweb/literate-module/Chapter 2/Literate Source.w"
	int sum = NO_SUMMARYCHOICE;
	if (lsu->context) sum = Conventions__get_int(lsu->context, SUMMARY_UNDER_TITLE_LSCONVENTION);
	if (sum == PURPOSE_SUMMARYCHOICE) {
		ls_paragraph *par = lsu->first_par;
		if ((par) && (par->first_chunk) && (par->first_chunk == par->last_chunk) &&
			(par->first_chunk->chunk_type == COMMENTARY_LSCT)) {
			lsu->purpose = LineClassification__new(COMMENTARY_MAJLC, PURPOSE_MINLC);
			lsu->purpose.operand1 = Str__new();
			for (ls_line *line = par->first_chunk->first_line; line; line = line->next_line) {
				WRITE_TO(lsu->purpose.operand1, "%S", line->classification.operand1);
				if (line->next_line) WRITE_TO(lsu->purpose.operand1, " ");
			}
			LiterateSource__remove_par_from_unit(par, lsu);
		}
	}
	if (sum == PURPOSE_IF_ITALIC_SUMMARYCHOICE) {
		ls_paragraph *par = lsu->first_par;
		if ((par) && (par->first_chunk) && (par->first_chunk->chunk_type == COMMENTARY_LSCT)) {
			TEMPORARY_TEXT(extracted)
			ls_line *interrupted = NULL;
			for (ls_line *line = par->first_chunk->first_line; line; line = line->next_line) {
				if (Str__is_whitespace(line->classification.operand1)) { interrupted = line; break; }
				WRITE_TO(extracted, "%S", line->classification.operand1);
				if (line->next_line) WRITE_TO(extracted, " ");
			}
			Str__trim_white_space(extracted);
			if ((Str__get_first_char(extracted) == '_') &&
				(Str__get_last_char(extracted) == '_')) {
				Str__delete_first_character(extracted);
				Str__delete_last_character(extracted);
				lsu->purpose = LineClassification__new(COMMENTARY_MAJLC, PURPOSE_MINLC);
				lsu->purpose.operand1 = Str__duplicate(extracted);
				if ((interrupted) && (interrupted->next_line)) {
					par->first_chunk->first_line = interrupted;
					interrupted->prev_line = NULL;
				} else {
					LiterateSource__remove_chunk_from_par(par->first_chunk, par);
				}
			}
			DISCARD_TEXT(extracted)
			if (par->first_chunk == NULL) LiterateSource__remove_par_from_unit(par, lsu);
		}
	}

}
#line 315 "inweb/literate-module/Chapter 2/Literate Source.w"
;

	
{
#line 945 "inweb/literate-module/Chapter 2/Literate Source.w"
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
			text_stream *language_name = NULL;
			switch (chunk->metadata.minor) {
				case TEXT_AS_MINLC:
					
{
#line 970 "inweb/literate-module/Chapter 2/Literate Source.w"
	if (chunk->metadata.options_bitmap & HYPERLINKED_LSNROBIT) chunk->hyperlinked = TRUE;
	if (chunk->metadata.options_bitmap & UNDISPLAYED_LSNROBIT) chunk->plainer = TRUE;

}
#line 950 "inweb/literate-module/Chapter 2/Literate Source.w"
;
					language_name = chunk->metadata.operand1;
					break;
				case TEXT_TO_MINLC:
					
{
#line 970 "inweb/literate-module/Chapter 2/Literate Source.w"
	if (chunk->metadata.options_bitmap & HYPERLINKED_LSNROBIT) chunk->hyperlinked = TRUE;
	if (chunk->metadata.options_bitmap & UNDISPLAYED_LSNROBIT) chunk->plainer = TRUE;

}
#line 954 "inweb/literate-module/Chapter 2/Literate Source.w"
;
					chunk->extract_to = chunk->metadata.operand1;
					break;
				case TEXT_MINLC:
					
{
#line 970 "inweb/literate-module/Chapter 2/Literate Source.w"
	if (chunk->metadata.options_bitmap & HYPERLINKED_LSNROBIT) chunk->hyperlinked = TRUE;
	if (chunk->metadata.options_bitmap & UNDISPLAYED_LSNROBIT) chunk->plainer = TRUE;

}
#line 958 "inweb/literate-module/Chapter 2/Literate Source.w"
;
					break;
			}
			if (Str__len(language_name) > 0)
				chunk->extract_language =
					Languages__find_or_fail(lsu->context, language_name);
		}
	}

}
#line 317 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 986 "inweb/literate-module/Chapter 2/Literate Source.w"
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		TEMPORARY_TEXT(holon_name)
		TEMPORARY_TEXT(holon_filename)
		int addendum_flag = FALSE, file_holon_flag = FALSE, holon_bitmap = 0;
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
			for (ls_line *line = chunk->first_line; line; line = line->next_line)
				line->owning_chunk = chunk;
			if ((chunk->chunk_type == HOLON_DECLARATION_LSCT) ||
				(chunk->chunk_type == HOLON_FILE_LSCT) ||
				(chunk->chunk_type == HOLON_ADDENDUM_LSCT) ||
				(chunk->chunk_type == HOLON_FILE_ADDENDUM_LSCT)) {
				if (Str__len(holon_name) > 0)
					WebErrors__record_at(TL_IS_3986,
						chunk->first_line);
				Str__clear(holon_name);
				Str__clear(holon_filename);
				WRITE_TO(holon_name, "%S", chunk->first_line->classification.operand1);
				WRITE_TO(holon_filename, "%S", chunk->first_line->classification.operand2);
				if (((chunk->chunk_type == HOLON_DECLARATION_LSCT) ||
						(chunk->chunk_type == HOLON_FILE_LSCT)) &&
					(Str__ends_with(holon_name, TL_IS_3987)) &&
					(Conventions__get_int(lsu->context, HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION)
						!= EVEN_ABBREVCHOICE))
					WebErrors__record_at(TL_IS_3988,
						chunk->first_line);
				if ((chunk->chunk_type == HOLON_FILE_LSCT) ||
					(chunk->chunk_type == HOLON_FILE_ADDENDUM_LSCT)) file_holon_flag = TRUE;
				if ((chunk->chunk_type == HOLON_ADDENDUM_LSCT) ||
					(chunk->chunk_type == HOLON_FILE_ADDENDUM_LSCT)) addendum_flag = TRUE;
				if ((Conventions__get_int(lsu->context, HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION)
						== EVEN_ABBREVCHOICE) && (addendum_flag == FALSE))
					addendum_flag = NOT_APPLICABLE;
				holon_bitmap = chunk->metadata.options_bitmap;
			}
			if (chunk->chunk_type == EXTRACT_LSCT) {
				switch (chunk->metadata.minor) {
					case CODE_MINLC:
						
{
#line 1058 "inweb/literate-module/Chapter 2/Literate Source.w"
	TEMPORARY_TEXT(sanitised)
	Holons__sanitise_name(sanitised, holon_name);
	chunk->holon = Holons__new(lsu->context, chunk, sanitised, addendum_flag,
		file_holon_flag, holon_filename,
		lsu->local_holon_namespace, holon_bitmap, lsu->unit_notation, lsu->language);
	DISCARD_TEXT(sanitised)
	if (chunk->owner->holon)
		WebErrors__record_at(TL_IS_3990,
			chunk->first_line);
	chunk->owner->holon = chunk->holon;
	Str__clear(holon_name);

}
#line 1023 "inweb/literate-module/Chapter 2/Literate Source.w"
; break;
					case EARLY_MINLC:
						
{
#line 1058 "inweb/literate-module/Chapter 2/Literate Source.w"
	TEMPORARY_TEXT(sanitised)
	Holons__sanitise_name(sanitised, holon_name);
	chunk->holon = Holons__new(lsu->context, chunk, sanitised, addendum_flag,
		file_holon_flag, holon_filename,
		lsu->local_holon_namespace, holon_bitmap, lsu->unit_notation, lsu->language);
	DISCARD_TEXT(sanitised)
	if (chunk->owner->holon)
		WebErrors__record_at(TL_IS_3990,
			chunk->first_line);
	chunk->owner->holon = chunk->holon;
	Str__clear(holon_name);

}
#line 1025 "inweb/literate-module/Chapter 2/Literate Source.w"
;
						chunk->holon->placed_early = TRUE;
						chunk->metadata.minor = CODE_MINLC; break;
					case VERY_EARLY_MINLC:
						
{
#line 1058 "inweb/literate-module/Chapter 2/Literate Source.w"
	TEMPORARY_TEXT(sanitised)
	Holons__sanitise_name(sanitised, holon_name);
	chunk->holon = Holons__new(lsu->context, chunk, sanitised, addendum_flag,
		file_holon_flag, holon_filename,
		lsu->local_holon_namespace, holon_bitmap, lsu->unit_notation, lsu->language);
	DISCARD_TEXT(sanitised)
	if (chunk->owner->holon)
		WebErrors__record_at(TL_IS_3990,
			chunk->first_line);
	chunk->owner->holon = chunk->holon;
	Str__clear(holon_name);

}
#line 1029 "inweb/literate-module/Chapter 2/Literate Source.w"
;
						chunk->holon->placed_very_early = TRUE;
						chunk->metadata.minor = CODE_MINLC; break;
					case LATE_MINLC:
						
{
#line 1058 "inweb/literate-module/Chapter 2/Literate Source.w"
	TEMPORARY_TEXT(sanitised)
	Holons__sanitise_name(sanitised, holon_name);
	chunk->holon = Holons__new(lsu->context, chunk, sanitised, addendum_flag,
		file_holon_flag, holon_filename,
		lsu->local_holon_namespace, holon_bitmap, lsu->unit_notation, lsu->language);
	DISCARD_TEXT(sanitised)
	if (chunk->owner->holon)
		WebErrors__record_at(TL_IS_3990,
			chunk->first_line);
	chunk->owner->holon = chunk->holon;
	Str__clear(holon_name);

}
#line 1033 "inweb/literate-module/Chapter 2/Literate Source.w"
;
						chunk->holon->placed_late = TRUE;
						chunk->metadata.minor = CODE_MINLC; break;
					case VERY_LATE_MINLC:
						
{
#line 1058 "inweb/literate-module/Chapter 2/Literate Source.w"
	TEMPORARY_TEXT(sanitised)
	Holons__sanitise_name(sanitised, holon_name);
	chunk->holon = Holons__new(lsu->context, chunk, sanitised, addendum_flag,
		file_holon_flag, holon_filename,
		lsu->local_holon_namespace, holon_bitmap, lsu->unit_notation, lsu->language);
	DISCARD_TEXT(sanitised)
	if (chunk->owner->holon)
		WebErrors__record_at(TL_IS_3990,
			chunk->first_line);
	chunk->owner->holon = chunk->holon;
	Str__clear(holon_name);

}
#line 1037 "inweb/literate-module/Chapter 2/Literate Source.w"
;
						chunk->holon->placed_very_late = TRUE;
						chunk->metadata.minor = CODE_MINLC; break;
				}
			}
		}
		if (Str__len(holon_name) > 0)
			WebErrors__record_at(TL_IS_3989,
				par->first_chunk->first_line);
		DISCARD_TEXT(holon_name)
		DISCARD_TEXT(holon_filename)
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk)
			if ((chunk->chunk_type == HOLON_DECLARATION_LSCT) ||
				(chunk->chunk_type == HOLON_FILE_LSCT) ||
				(chunk->chunk_type == HOLON_ADDENDUM_LSCT) ||
				(chunk->chunk_type == HOLON_FILE_ADDENDUM_LSCT))
				LiterateSource__remove_chunk_from_par(chunk, par);
	}
	Holons__scan(lsu->local_holon_namespace);

}
#line 318 "inweb/literate-module/Chapter 2/Literate Source.w"
;
	
{
#line 1071 "inweb/literate-module/Chapter 2/Literate Source.w"
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		ls_chunk *in_carousel = NULL;
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
			if ((chunk->chunk_type == INSERTION_LSCT) &&
				(chunk->metadata.minor == CAROUSEL_SLIDE_MINLC))
				if (in_carousel == NULL) in_carousel = chunk;
			if ((chunk->chunk_type == INSERTION_LSCT) &&
				(chunk->metadata.minor == CAROUSEL_END_MINLC)) {
				if (in_carousel == NULL)
					WebErrors__record_at(TL_IS_3991, chunk->onset_line);
				in_carousel = NULL;
			}
			if ((chunk->holon) && (in_carousel))
				WebErrors__record_at(TL_IS_3992, chunk->onset_line);
			if ((chunk->chunk_type == DEFINITION_LSCT) && (in_carousel))
				WebErrors__record_at(TL_IS_3993, chunk->onset_line);
		}
		if (in_carousel) WebErrors__record_at(TL_IS_3994, in_carousel->onset_line);
	}

}
#line 319 "inweb/literate-module/Chapter 2/Literate Source.w"
;

	int next_footnote = 1;
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par)
		
{
#line 1446 "inweb/literate-module/Chapter 2/Literate Source.w"
	int next_footnote_in_para = 1;
	ls_footnote *current_text = NULL;
	TEMPORARY_TEXT(before)
	TEMPORARY_TEXT(cue)
	TEMPORARY_TEXT(after)
	for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk)
		if (chunk->chunk_type == COMMENTARY_LSCT)
			for (ls_line *line = chunk->first_line; line; line = line->next_line) {
				Str__clear(before); Str__clear(cue); Str__clear(after);
				if (LiterateSource__detect_footnote(par->owning_unit->unit_notation, line->text, before, cue, after)) {
					int this_is_a_cue = FALSE, w = 0;
					LOOP_THROUGH_TEXT(pos, before) {
						inchar32_t c = Str__get(pos);
						if (Characters__is_whitespace(c) == FALSE)
							this_is_a_cue = TRUE;
						if (c == ' ') w++;
						if (c == '\t') w+= 4;
					}
					if ((w < 4) && (this_is_a_cue == FALSE))
						
{
#line 1474 "inweb/literate-module/Chapter 2/Literate Source.w"
	ls_footnote *F = CREATE(ls_footnote);
	F->footnote_cue_number = Str__atoi(cue, 0);
	if (F->footnote_cue_number != next_footnote_in_para) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "footnote should be numbered [%d], not [%d]",
			next_footnote_in_para, F->footnote_cue_number);
		WebErrors__record_at(err, line);
		DISCARD_TEXT(err)
	}
	next_footnote_in_para++;
	F->footnote_text_number = next_footnote++;
	F->cue_text = Str__new();
	F->cued_already = FALSE;
	WRITE_TO(F->cue_text, "%d", F->footnote_text_number);
	if (par->footnotes == NULL) par->footnotes = NEW_LINKED_LIST(ls_footnote);
	ADD_TO_LINKED_LIST(F, ls_footnote, par->footnotes);
	par->footnote_count++;
	current_text = F;

}
#line 1465 "inweb/literate-module/Chapter 2/Literate Source.w"
;
				}
				line->footnote_text = current_text;
			}
	DISCARD_TEXT(before)
	DISCARD_TEXT(cue)
	DISCARD_TEXT(after)

}
#line 323 "inweb/literate-module/Chapter 2/Literate Source.w"
;
}

#line 421 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__spool_line(text_stream *line, text_file_position *tfp, void *state) {
	ls_unit *lsu = (ls_unit *) state;
	ls_class cf = LineClassification__new(EXTRACT_MATTER_MAJLC, NO_MINLC);
	cf.operand1 = Str__duplicate(line);
	ls_line *new_lst = LiterateSource__new_line(tfp, line, cf);
	ls_line *old_lst = lsu->spool_point;
	new_lst->next_line = old_lst->next_line;
	if (new_lst->next_line) new_lst->next_line->prev_line = new_lst;
	else lsu->temp_last_line = new_lst;
	new_lst->prev_line = old_lst;
	old_lst->next_line = new_lst;
	lsu->spool_point = new_lst;
}

#line 1095 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__parse_markdown(ls_unit *lsu, markdown_variation *variation) {
	if (lsu->context) {
		int TeX = Conventions__get_int(lsu->context, TEX_NOTATION_LSCONVENTION);
		if (TeX) MarkdownVariations__add_feature(variation, TEX_MARKDOWNFEATURE);
		else MarkdownVariations__remove_feature(variation, TEX_MARKDOWNFEATURE);
		int notes = Conventions__get_int(lsu->context, FOOTNOTES_LSCONVENTION);
		if (notes) MarkdownVariations__add_feature(variation, FOOTNOTES_MARKDOWNFEATURE);
		else MarkdownVariations__remove_feature(variation, FOOTNOTES_MARKDOWNFEATURE);
	}
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par)
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
			if (chunk->chunk_type == COMMENTARY_LSCT) {
				TEMPORARY_TEXT(concatenated)
				for (ls_line *line = chunk->first_line; line; line = line->next_line)
					WRITE_TO(concatenated, "%S\n", line->classification.operand1);
				WebNotation__postprocess(concatenated, lsu->unit_notation);
				chunk->as_markdown = Markdown__parse_extended(concatenated, variation);
				ParagraphTags__autotag(NULL, par, chunk->as_markdown);
				DISCARD_TEXT(concatenated)
			}
			if ((chunk->holon) && (Str__len(chunk->holon->holon_name) > 0) &&
				(Conventions__get_int(lsu->context, HOLONS_STYLED_LSCONVENTION))) {
				TEMPORARY_TEXT(pp)
				Str__copy(pp, chunk->holon->holon_name);
				WebNotation__postprocess(pp, lsu->unit_notation);
				markdown_item *md = Markdown__parse_extended(pp, variation);
				if (md->type == DOCUMENT_MIT) md = md->down;
				if (md) {
					if (md->type == PARAGRAPH_MIT) md = md->down;
					chunk->holon->holon_name_as_markdown = md;
					ParagraphTags__autotag(NULL, par, md);
				}
				DISCARD_TEXT(pp)
			}
			if ((chunk->code_excerpt) &&
				(Conventions__get_int(lsu->context, COMMENTS_STYLED_LSCONVENTION))) {
				holon_splice *hs;
				LOOP_OVER_CODE_EXCERPT(hs, chunk->code_excerpt)
					if (hs->type == COMMENT_LSHST) {
						TEMPORARY_TEXT(pp)
						Str__copy(pp, hs->texts[0]);
						WebNotation__postprocess(pp, lsu->unit_notation);
						markdown_item *md = Markdown__parse_extended(pp, variation);
						if (md->type == DOCUMENT_MIT) md = md->down;
						if (md) {
							if (md->type == PARAGRAPH_MIT) md = md->down;
							hs->comment_as_markdown = md;
							ParagraphTags__autotag(NULL, par, md);
						}
						DISCARD_TEXT(pp)
					}
			}
		}
	int cumulative_C = 1, cumulative_N = 1;
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		int next_C = 1, next_N = 1;
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk)
			if (chunk->chunk_type == COMMENTARY_LSCT) {
				markdown_item *md = chunk->as_markdown;
				LiterateSource__recursively_check_note_numbering(md, 0,
					par->first_chunk->first_line, &next_C, &next_N, &cumulative_C, &cumulative_N);
			}
		if (next_C < next_N) {
			TEMPORARY_TEXT(msg)
			WRITE_TO(msg, "footnote cue");
			if (next_N > next_C+1)
				WRITE_TO(msg, "s [%d] to [%d] are missing in this paragraph", next_C, next_N-1);
			else
				WRITE_TO(msg, " [%d] is missing in this paragraph", next_N-1);
			WebErrors__record_at(msg, par->first_chunk->first_line);
			DISCARD_TEXT(msg)
		}
		if (next_C > next_N) {
			TEMPORARY_TEXT(msg)
			WRITE_TO(msg, "footnote text");
			if (next_C > next_N+1)
				WRITE_TO(msg, "s [%d] to [%d] are missing in this paragraph", next_N, next_C-1);
			else
				WRITE_TO(msg, " [%d] is missing in this paragraph", next_C-1);
			WebErrors__record_at(msg, par->first_chunk->first_line);
			DISCARD_TEXT(msg)
		}
		par->footnote_count = next_N;
	}
	MarkdownVariations__add_feature(variation, TEX_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, FOOTNOTES_MARKDOWNFEATURE);
}

#line 1183 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__recursively_check_note_numbering(markdown_item *md, int depth,
	ls_line *report_at, int *next_C, int *next_N, int *cumulative_C, int *cumulative_N) {
	for (; md; md = md->next) {
		if (md->type == FOOTNOTE_BODY_MIT) {
			int N = md->details;
			if (N != *next_N) {
				TEMPORARY_TEXT(msg)
				WRITE_TO(msg, "footnote [%d] occurs out of sequence", N);
				WebErrors__record_at(msg, report_at);
				DISCARD_TEXT(msg)
			}
			*next_N = N+1;
			md->details = *cumulative_N;
			*cumulative_N = *cumulative_N + 1;
		}
		if (md->type == LINK_MIT) {
			int C = md->details;
			if (C > 0) {
				if (C != *next_C) {
					TEMPORARY_TEXT(msg)
					WRITE_TO(msg, "footnote cue [%d] occurs out of sequence", C);
					WebErrors__record_at(msg, report_at);
					DISCARD_TEXT(msg)
				}
				*next_C = C+1;
				md->details = *cumulative_C;
				*cumulative_C = *cumulative_C + 1;
			}
		}
		if (md->down)
			LiterateSource__recursively_check_note_numbering(
				md->down, depth+1, report_at, next_C, next_N, cumulative_C, cumulative_N);
	}
}

#line 1221 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__remove_chunk_from_par(ls_chunk *chunk, ls_paragraph *par) {
	if (chunk == par->first_chunk) {
		if (chunk == par->last_chunk) {
			par->first_chunk = NULL;
			par->last_chunk = NULL;
		} else {
			par->first_chunk = chunk->next_chunk;
			par->first_chunk->prev_chunk = NULL;
		}
	} else if (chunk == par->last_chunk) {
		par->last_chunk = chunk->prev_chunk;
		par->last_chunk->next_chunk = NULL;
	} else {
		chunk->prev_chunk->next_chunk = chunk->next_chunk;
		chunk->next_chunk->prev_chunk = chunk->prev_chunk;
	}
}

#line 1239 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__remove_par_from_unit(ls_paragraph *par, ls_unit *lsu) {
	if (par == lsu->first_par) {
		if (par == lsu->last_par) {
			lsu->first_par = NULL;
			lsu->last_par = NULL;
		} else {
			lsu->first_par = par->next_par;
			lsu->first_par->prev_par = NULL;
		}
	} else if (par == lsu->last_par) {
		lsu->last_par = par->prev_par;
		lsu->last_par->next_par = NULL;
	} else {
		par->prev_par->next_par = par->next_par;
	}
}

#line 1269 "inweb/literate-module/Chapter 2/Literate Source.w"
ls_unit *LiterateSource__code_fragment_to_unit(ls_notation *ntn,
	programming_language *language, text_stream *code, text_file_position tfp) {
	ls_unit *lsu = LiterateSource__begin_unit(NULL, ntn, language, NULL, NULL);
	LiterateSource__feed_paragraph_start(lsu, &tfp);
	LiterateSource__feed_code_start(lsu, &tfp);
	TEMPORARY_TEXT(buffer)
	for (int i=0; i<Str__len(code); i++) {
		inchar32_t c = Str__get_at(code, i);
		if (c == '\n') {
			LiterateSource__feed_code_line(lsu, &tfp, buffer);
			tfp.line_count++;
			Str__clear(buffer);
		} else {
			PUT_TO(buffer, c);
		}
	}
	if (Str__len(buffer) > 0) LiterateSource__feed_code_line(lsu, &tfp, buffer);
	DISCARD_TEXT(buffer)
	LiterateSource__feed_code_end(lsu, &tfp);
	LiterateSource__complete_unit(lsu);
	Holons__vet_usage(lsu);
	return lsu;
}

#line 1297 "inweb/literate-module/Chapter 2/Literate Source.w"
text_stream *LiterateSource__unit_namespace(ls_unit *lsu) {
	if ((lsu) && (lsu->heading.minor == SECTION_HEADING_MINLC)) return lsu->heading.operand4;
	return NULL;
}

#line 1302 "inweb/literate-module/Chapter 2/Literate Source.w"
text_stream *LiterateSource__unit_purpose(ls_unit *lsu) {
	if ((lsu) && (lsu->purpose.minor == PURPOSE_MINLC)) return lsu->purpose.operand1;
	return NULL;
}

#line 1307 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__unit_has_purpose(ls_unit *lsu) {
	if (Str__len(LiterateSource__unit_purpose(lsu)) > 0) return TRUE;
	return FALSE;
}

#line 1312 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__unit_has_errors(ls_unit *lsu) {
	if (LinkedLists__len(lsu->errors) > 0) return TRUE;
	return FALSE;
}

#line 1320 "inweb/literate-module/Chapter 2/Literate Source.w"
text_stream *LiterateSource__par_title(ls_paragraph *par) {
	return par->titling.operand1;
}

#line 1324 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__par_depth(ls_paragraph *par) {
	if (Str__len(par->titling.operand1) > 0) {
		int B = par->titling.options_bitmap;
		if (B & SUPERHEADING_LSNROBIT) return -1;
		if (B & LEVEL1_LSNROBIT) return 1;
		if (B & LEVEL2_LSNROBIT) return 2;
		if (B & LEVEL3_LSNROBIT) return 3;
		if (B & LEVEL4_LSNROBIT) return 4;
		if (B & LEVEL5_LSNROBIT) return 5;
		return 0;
	}
	return 1000;
}

#line 1338 "inweb/literate-module/Chapter 2/Literate Source.w"
text_stream *LiterateSource__par_ornament(ls_paragraph *par) {
	return TL_IS_3995;
}

#line 1342 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__par_has_visible_number(ls_paragraph *par) {
	ls_section *S = LiterateSource__section_of_par(par);
	if (S) {
		ls_web *W = S->owning_chapter->owning_web;
		if (Conventions__get_int(W, PARAGRAPH_NUMBERS_VISIBLE_LSCONVENTION))
			return TRUE;
		return FALSE;
	}
	return TRUE;
}

#line 1353 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__par_contains_early_code(ls_paragraph *par) {
	if ((par == NULL) || (par->holon == NULL)) return FALSE;
	ls_holon *holon = par->holon;
	while (holon->addendum_to) holon = holon->addendum_to;
	return holon->placed_early;
}

#line 1360 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__par_contains_very_early_code(ls_paragraph *par) {
	if ((par == NULL) || (par->holon == NULL)) return FALSE;
	ls_holon *holon = par->holon;
	while (holon->addendum_to) holon = holon->addendum_to;
	return holon->placed_very_early;
}

#line 1367 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__par_contains_late_code(ls_paragraph *par) {
	if ((par == NULL) || (par->holon == NULL)) return FALSE;
	ls_holon *holon = par->holon;
	while (holon->addendum_to) holon = holon->addendum_to;
	return holon->placed_late;
}

#line 1374 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__par_contains_very_late_code(ls_paragraph *par) {
	if ((par == NULL) || (par->holon == NULL)) return FALSE;
	ls_holon *holon = par->holon;
	while (holon->addendum_to) holon = holon->addendum_to;
	return holon->placed_very_late;
}

#line 1381 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__par_contains_named_holon(ls_paragraph *par) {
	if ((par == NULL) || (par->holon == NULL)) return FALSE;
	if (Str__len(par->holon->holon_name) > 0) return TRUE;
	return FALSE;
}

#line 1390 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__is_code_chunk(ls_chunk *chunk) {
	if ((chunk) && (chunk->chunk_type == EXTRACT_LSCT) && (chunk->holon)) return TRUE;
	return FALSE;
}

#line 1395 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__is_text_extract_chunk(ls_chunk *chunk) {
	if ((chunk) && (chunk->chunk_type == EXTRACT_LSCT) && (chunk->holon == NULL)) return TRUE;
	return FALSE;
}

#line 1403 "inweb/literate-module/Chapter 2/Literate Source.w"
text_stream *LiterateSource__line_weaving_matter(ls_line *line) {
	if (line == NULL) return NULL;
	if ((line->classification.operand1) &&
		((line->classification.major == COMMENTARY_MAJLC) ||
			(line->classification.major == QUOTATION_MAJLC) ||
			(line->classification.major == EXTRACT_MATTER_MAJLC)))
		return line->classification.operand1;
	return line->text;
}

#line 1416 "inweb/literate-module/Chapter 2/Literate Source.w"
ls_section *LiterateSource__section_of_par(ls_paragraph *par) {
	if (par == NULL) return NULL;
	if (par->owning_unit == NULL) return NULL;
	return par->owning_unit->owning_section;
}
ls_paragraph *LiterateSource__par_of_line(ls_line *line) {
	if (line == NULL) return NULL;
	if (line->owning_chunk == NULL) return NULL;
	return line->owning_chunk->owner;
}
ls_unit *LiterateSource__unit_of_line(ls_line *line) {
	ls_paragraph *par = LiterateSource__par_of_line(line);
	if (par == NULL) return NULL;
	return par->owning_unit;
}
ls_section *LiterateSource__section_of_line(ls_line *line) {
	return LiterateSource__section_of_par(LiterateSource__par_of_line(line));
}

#line 1496 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__detect_footnote(ls_notation *ntn,
	text_stream *matter, text_stream *before, text_stream *cue, text_stream *after) {
	if (ntn->footnotes_in_commentary) {
		text_stream *on_notation = TL_IS_3996;
		text_stream *off_notation = TL_IS_3997;
		int N1 = Str__len(on_notation);
		int N2 = Str__len(off_notation);
		if ((N1 > 0) && (N2 > 0))
			for (int i=0; i < Str__len(matter); i++) {
				if (Str__includes_at(matter, i, on_notation)) {
					int j = i + N1 + 1;
					while (j < Str__len(matter)) {
						if (Str__includes_at(matter, j, off_notation)) {
							TEMPORARY_TEXT(b)
							TEMPORARY_TEXT(c)
							TEMPORARY_TEXT(a)
							Str__substr(b, Str__start(matter), Str__at(matter, i));
							Str__substr(c, Str__at(matter, i + N1), Str__at(matter, j));
							Str__substr(a, Str__at(matter, j + N2), Str__end(matter));
							int allow = TRUE;
							LOOP_THROUGH_TEXT(pos, c)
								if (Characters__isdigit(Str__get(pos)) == FALSE)
									allow = FALSE;
							if (allow) {
								Str__clear(before); Str__copy(before, b);
								Str__clear(cue); Str__copy(cue, c);
								Str__clear(after); Str__copy(after, a);
							}
							DISCARD_TEXT(b)
							DISCARD_TEXT(c)
							DISCARD_TEXT(a)
							if (allow) return TRUE;
						}
						j++;
					}
				}
			}
	}
	return FALSE;
}

#line 1537 "inweb/literate-module/Chapter 2/Literate Source.w"
ls_footnote *LiterateSource__find_footnote_in_para(ls_paragraph *par, text_stream *cue) {
	int N = Str__atoi(cue, 0);
	ls_footnote *F;
	if ((par) && (par->footnotes))
		LOOP_OVER_LINKED_LIST(F, ls_footnote, par->footnotes)
			if (N == F->footnote_cue_number)
				return F;
	return NULL;
}

#line 1550 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__process_chunk(ls_chunk *chunk, notation_rewriting_machine *nrm) {
	for (ls_line *line = chunk->first_line; line; line = line->next_line) {
		text_stream *before = line->classification.operand1;
		text_stream *after = Str__new();
		WebNotation__rewrite(after, before, nrm);
		line->classification.operand1 = after;
	}
}

#line 1559 "inweb/literate-module/Chapter 2/Literate Source.w"
int LiterateSource__chunk_is_whitespace(ls_chunk *chunk) {
	for (ls_line *line = chunk->first_line; line; line = line->next_line)
		if (Str__is_whitespace(line->classification.operand1) == FALSE)
			return FALSE;
	return TRUE;
}

#line 1570 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__write_lsu(OUTPUT_STREAM, ls_unit *lsu) {
	if (lsu == NULL) {
		WRITE("(no literate source)\n");
		return;
	}
	if (lsu->heading.minor == SECTION_HEADING_MINLC) {
		WRITE("heading '%S'", lsu->heading.operand1);
		if (Str__len(lsu->heading.operand2) > 0)
			WRITE(", author '%S'", lsu->heading.operand2);
		if (Str__len(lsu->heading.operand3) > 0)
			WRITE(", version '%S'", lsu->heading.operand3);
		if (Str__len(lsu->heading.operand4) > 0)
			WRITE(", namespace '%S'", lsu->heading.operand4);
		WRITE("\n");
	}
	if (lsu->purpose.minor == PURPOSE_MINLC) {
		WRITE("Purpose '%S'\n", lsu->purpose.operand1);
	}
	if (lsu->first_par == NULL) {
		WRITE("(empty literate source)\n");
		return;
	}
	int cc = 0;
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		WRITE("%S%S", LiterateSource__par_ornament(par), par->paragraph_number);
		if (Str__len(par->titling.operand1) > 0)
			WRITE(" '%S'", par->titling.operand1);
		if (par->taggings) {
			literate_source_tagging *pt;
			LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings) {
				WRITE(" <%S>", pt->the_tag);
				if (Str__len(pt->caption) > 0) WRITE("{%S}", pt->caption);
			}
		}
		WRITE("\n");
		INDENT;
		cc = 0;
		ls_chunk *my_previous = NULL;
		for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
			cc++;
			WRITE("C%d: ", cc);
			if (chunk->holon) 
{
#line 1628 "inweb/literate-module/Chapter 2/Literate Source.w"
	WRITE("holon");
	ls_holon *holon = chunk->holon;
	if (Str__len(holon->holon_name) > 0) WRITE(" '%S'", holon->holon_name);
	if (holon->placed_early) WRITE(" (early)");
	if (holon->placed_very_early) WRITE(" (very early)");
	int uc = 0;
	holon_usage *hu;
	LOOP_OVER_LINKED_LIST(hu, holon_usage, holon->holon_usages) {
		if (uc == 0) WRITE(" (used in "); else WRITE(", ");
		uc++;
		WRITE("%S%S", LiterateSource__par_ornament(hu->used_in_paragraph),
			hu->used_in_paragraph->paragraph_number);
		if (hu->multiplicity > 1) WRITE(" x %d", hu->multiplicity);
	}
	if (uc == 0) {
		if (Str__len(holon->holon_name) > 0) WRITE(" (unused)");
		WRITE(" (used sequentially)");
	} else {
		WRITE(")");
	}
	WRITE("\n");
	INDENT
	holon_splice *hs;
	LOOP_OVER_HOLON_DEFINITION(hs, holon) {
		switch (hs->type) {
			case CODE_LSHST:
				LiterateSource__write_code(OUT, hs->line, hs->texts[0], 0, Str__len(hs->texts[0])-1);
				break;
			case EXPANSION_LSHST: {
				ls_paragraph *par = hs->expansion->corresponding_chunk->owner;
				WRITE("  holon '%S' (defined in %S%S)",
					hs->expansion->holon_name,
					LiterateSource__par_ornament(par),
					par->paragraph_number);
				break;
			}
			case COMMAND_LSHST:
				WRITE("command '%S'", hs->texts[0]); break;
			case VERBATIM_LSHST:
				WRITE("command '%S'", hs->texts[0]); break;
			case COMMENT_LSHST:
				WRITE("comment '%S' %S %S", hs->texts[0], hs->texts[1], hs->texts[2]); break;
			default:
				WRITE("?unknown splice type %d", hs->type);
				break;
		}
		WRITE("\n");
	}
	OUTDENT

}
#line 1611 "inweb/literate-module/Chapter 2/Literate Source.w"

			else 
{
#line 1679 "inweb/literate-module/Chapter 2/Literate Source.w"
	switch (chunk->chunk_type) {
		case COMMENTARY_LSCT: WRITE("commentary\n"); break;
		case QUOTATION_LSCT: WRITE("quotation\n"); break;
		case EXTRACT_LSCT:
			if (chunk->hyperlinked) WRITE("hyperlinked ");
			if (chunk->plainer) WRITE("undisplayed ");
			switch (chunk->metadata.minor) {
				case CODE_MINLC: WRITE("code "); break;
				case EARLY_MINLC: WRITE("early code "); break;
				case VERY_EARLY_MINLC: WRITE("very early code "); break;
				case LATE_MINLC: WRITE("late code "); break;
				case VERY_LATE_MINLC: WRITE("very late code "); break;
				case TEXT_AS_MINLC: WRITE("code ");
					if (Str__len(chunk->metadata.operand1) > 0)
						WRITE("in %S ", chunk->metadata.operand1); break;
				case TEXT_TO_MINLC: WRITE("plain text to file '%S' ", chunk->metadata.operand1); break;
				case TEXT_MINLC: WRITE("plain text "); break;
				case NO_MINLC: WRITE("code "); break;
				default: WRITE("? "); break;
			}
			WRITE("extract\n");
			break;
		case INSERTION_LSCT:
			switch (chunk->metadata.minor) {
				case AUDIO_MINLC: WRITE("audio '%S'", chunk->metadata.operand1); break;
				case CAROUSEL_SLIDE_MINLC:
					WRITE("carousel slide captioned '%S'", chunk->metadata.operand1);
					if (chunk->carousel_caption_position < 0) WRITE(" (positioned below)");
					if (chunk->carousel_caption_position > 0) WRITE(" (positioned above)");
					break;
				case CAROUSEL_END_MINLC: WRITE("carousel end"); break;
				case DOWNLOAD_MINLC: WRITE("download '%S'", chunk->metadata.operand1); break;
				case EMBEDDED_AV_MINLC: WRITE("embedded av '%S'", chunk->metadata.operand1); break;
				case FIGURE_MINLC: WRITE("figure '%S'", chunk->metadata.operand1); break;
				case HTML_MINLC: WRITE("HTML '%S'", chunk->metadata.operand1); break;
				case VIDEO_MINLC: WRITE("video '%S'", chunk->metadata.operand1); break;
				default: WRITE("?"); break;
			}
			WRITE(" insertion\n"); break;
		case DEFINITION_LSCT:
			switch (chunk->metadata.minor) {
				case DEFINE_COMMAND_MINLC: WRITE("define"); break;
				case DEFAULT_COMMAND_MINLC: WRITE("default"); break;
				case ENUMERATE_COMMAND_MINLC: WRITE("enumerate"); break;
				case FORMAT_COMMAND_MINLC: WRITE("format"); break;
				case SILENTLY_FORMAT_COMMAND_MINLC: WRITE("silently format"); break;
				default: WRITE("? definition of some sort"); break;
			}
			WRITE(" '%S'", chunk->symbol_defined);
			if (Str__len(chunk->symbol_value) > 0) WRITE(" = %S", chunk->symbol_value);
			WRITE("\n");
			break;
		case DEFINITIONS_HERE_LSCT: WRITE("definitions marker\n"); break;
		case CLASSES_HERE_LSCT: WRITE("classes marker\n"); break;
		case HOLON_DECLARATION_LSCT: WRITE("holon definition\n"); break;
		case HOLON_ADDENDUM_LSCT: WRITE("holon addendum\n"); break;
		case HOLON_FILE_LSCT: WRITE("holon file\n"); break;
		case HOLON_FILE_ADDENDUM_LSCT: WRITE("holon file addendum\n"); break;
		case OTHER_LSCT: WRITE("other\n"); break;
		default: WRITE("?\n"); break;
	}
	INDENT;
	for (ls_line *line = chunk->first_line; line; line = line->next_line) {
		switch (line->classification.major) {
			case COMMENTARY_MAJLC:
			case QUOTATION_MAJLC:
			case EXTRACT_MATTER_MAJLC:
				WRITE("_______ ");
				LiterateSource__write_code(OUT, NULL, line->classification.operand1,
					0, Str__len(line->classification.operand1)-1);
				WRITE("\n"); break;
			case HOLON_DECLARATION_MAJLC:
				if ((line->classification.minor == FILE_MINLC) ||
					(line->classification.minor == FILE_ADDENDUM_MINLC))
					WRITE("file-");
				if ((line->classification.minor == ADDENDUM_MINLC) ||
					(line->classification.minor == FILE_ADDENDUM_MINLC))
					WRITE("holon addendum '%S'\n", line->classification.operand1);
				else
					WRITE("holon declaration '%S'\n", line->classification.operand1);
				break;
			case DEFINITION_CONTINUED_MAJLC:
				LiterateSource__write_code(OUT, line, line->text, 0, Str__len(line->text)-1);
				WRITE("\n");
				break;
			case DEFINITION_MAJLC:
			case INSERTION_MAJLC:
			case INCLUDE_FILE_MAJLC:
			case DEFINITIONS_HERE_MAJLC:
				break;
			default:
				WRITE("class %d/%d: %S / %S / %S / %S\n",
					line->classification.major,
					line->classification.minor,
					line->classification.operand1,
					line->classification.operand2,
					line->classification.operand3,
					line->classification.operand4);
				break;
		}
	}
	OUTDENT;

}
#line 1612 "inweb/literate-module/Chapter 2/Literate Source.w"
;
			if ((chunk == par->first_chunk) && (chunk->prev_chunk))
				WRITE("*** first chunk but has prev_chunk set\n");
			if ((chunk == par->last_chunk) && (chunk->next_chunk))
				WRITE("*** last chunk but has next_chunk set\n");
			if ((chunk != par->first_chunk) && (chunk->prev_chunk == NULL))
				WRITE("*** prev_chunk is null\n");
			else if ((chunk != par->first_chunk) && (chunk->prev_chunk != my_previous))
				WRITE("*** prev_chunk is wrong\n");
			my_previous = chunk;
		}
		OUTDENT;
	}
}

#line 1783 "inweb/literate-module/Chapter 2/Literate Source.w"
void LiterateSource__write_code(OUTPUT_STREAM, ls_line *line, text_stream *text, int from, int to) {
	if (line) WRITE("%07d ", line->origin.line_count);
	for (int i=from; i<=to; i++) {
		inchar32_t c = Str__get_at(text, i);
		if (c == ' ') PUT(0x23D1);
		else if (c == '\t') PUT(0x21E2);
		else PUT(c);
		if (c == '\t') WRITE("   ");
	}
}

#line 15 "inweb/literate-module/Chapter 2/Paragraph Tags.w"
void ParagraphTags__tag_with_caption(ls_paragraph *par, text_stream *tag, text_stream *caption) {
	if (Str__len(tag) == 0) internal_error("empty tag name");
	if (par) {
		if (par->taggings == NULL) par->taggings = NEW_LINKED_LIST(literate_source_tagging);
		literate_source_tagging *pt;
		LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
			if ((Str__eq(pt->the_tag, tag)) && (Str__eq(pt->caption, caption)))
				return;
		pt = CREATE(literate_source_tagging);
		pt->the_tag = Str__duplicate(tag);
		if (caption) pt->caption = Str__duplicate(caption);
		else pt->caption = Str__new();
		ADD_TO_LINKED_LIST(pt, literate_source_tagging, par->taggings);
	}
}

#line 36 "inweb/literate-module/Chapter 2/Paragraph Tags.w"
void ParagraphTags__tag(ls_paragraph *par, text_stream *text) {
	if (Str__len(text) == 0) internal_error("empty tag name");
	if (par) {
		TEMPORARY_TEXT(name) Str__copy(name, text);
		TEMPORARY_TEXT(caption)
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, name, U"(%c+?): (%c+)")) {
			Str__copy(name, mr.exp[0]);
			Str__copy(caption, mr.exp[1]);
		}
		ParagraphTags__tag_with_caption(par, name, caption);
		DISCARD_TEXT(name)
		DISCARD_TEXT(caption)
		Regexp__dispose_of(&mr);
	}
}

#line 56 "inweb/literate-module/Chapter 2/Paragraph Tags.w"
text_stream *ParagraphTags__retrieve_caption(ls_paragraph *par, text_stream *tag) {
	if (Str__len(tag) == 0) return NULL;
	if ((par) && (par->taggings)) {
		literate_source_tagging *pt;
		LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
			if (Str__eq(tag, pt->the_tag))
				return pt->caption;
	}
	return NULL;
}

#line 72 "inweb/literate-module/Chapter 2/Paragraph Tags.w"
int ParagraphTags__is_tagged_with(ls_paragraph *par, text_stream *tag) {
	if (Str__len(tag) == 0) return TRUE; 
	if ((par) && (par->taggings)) {
		literate_source_tagging *pt;
		LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
			if (Str__eq(tag, pt->the_tag))
				return TRUE;
	}
	return FALSE;
}

#line 86 "inweb/literate-module/Chapter 2/Paragraph Tags.w"
void ParagraphTags__autotag(weave_order *wv, ls_paragraph *par, markdown_item *md) {
	markdown_variation *variation = MarkdownVariations__Inweb_flavoured_Markdown();
	if (md) {
		switch (md->type) {
			case IMAGE_MIT: ParagraphTags__tag(par, TL_IS_3998); break;
			case TABLE_MIT: ParagraphTags__tag(par, TL_IS_3999); break;
			case INWEB_LINK_MIT: {
				TEMPORARY_TEXT(address)
				TEMPORARY_TEXT(URL)
				MDRenderer__recurse(address, NULL, md->down, RAW_MDRMODE, variation);
				if (Colonies__is_reference_external(address, URL))
					ParagraphTags__tag_with_caption(par, TL_IS_4000, URL);
				DISCARD_TEXT(URL)
				DISCARD_TEXT(address)
				break;
			}
			case LINK_DEST_MIT: {
				TEMPORARY_TEXT(address)
				MDRenderer__recurse(address, NULL, md, RAW_MDRMODE, variation);
				if (Colonies__is_reference_external(address, NULL))
					ParagraphTags__tag_with_caption(par, TL_IS_4001, address);
				DISCARD_TEXT(address)
				break;
			}
		}
		for (markdown_item *c = md->down; c; c = c->next)
			ParagraphTags__autotag(wv, par, c);
	}
}

#line 119 "inweb/literate-module/Chapter 2/Paragraph Tags.w"
void ParagraphTags__tabulate_links(OUTPUT_STREAM, ls_web *W, text_stream *range, int fully) {
	int nx = 0;
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if ((C->owning_module == W->main_module) || (fully)) {
			ls_section *S;
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (WebRanges__is_within(WebRanges__of(S), range))
					for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par) {
						literate_source_tagging *pt;
						LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
							if (Str__eq(pt->the_tag, TL_IS_4002))
								nx++;
					}
		}
	if (nx == 0) {
		WRITE("(no external links are present)\n");
		return;
	}

	textual_table *T = TextualTables__new_table();
	WRITE_TO(TextualTables__next_cell(T), "from");
	WRITE_TO(TextualTables__next_cell(T), "external URL");
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if ((C->owning_module == W->main_module) || (fully)) {
			ls_section *S;
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (WebRanges__is_within(WebRanges__of(S), range))
					for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par) {
						literate_source_tagging *pt;
						LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
							if (Str__eq(pt->the_tag, TL_IS_4003)) {
								TextualTables__begin_row(T);
								text_stream *R = TextualTables__next_cell(T);
								ls_section *S = LiterateSource__section_of_par(par);
								if ((S) && (W->is_page == FALSE)) WRITE_TO(R, "%S:", S->sect_range);
								WRITE_TO(R, "%S", par->paragraph_number);
								WRITE_TO(TextualTables__next_cell(T), "%S", pt->caption);
							}
					}
		}
	TextualTables__tabulate(OUT, T);
}

#line 166 "inweb/literate-module/Chapter 2/Paragraph Tags.w"
void ParagraphTags__tabulate(OUTPUT_STREAM, ls_web *W, text_stream *range, int fully) {
	dictionary *concordance = Dictionaries__new(32, FALSE);
	linked_list *keys = NEW_LINKED_LIST(text_stream);
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if ((C->owning_module == W->main_module) || (fully)) {
			ls_section *S;
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (WebRanges__is_within(WebRanges__of(S), range)) {
					for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
						if ((par->taggings) && (LinkedLists__len(par->taggings) > 0)) {
							literate_source_tagging *pt;
							LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings) {
								dict_entry *de = Dictionaries__find(concordance, pt->the_tag);
								linked_list *L = NULL;
								if (de) {
									L = (linked_list *) Dictionaries__value_for_entry(de);
								} else {
									L = NEW_LINKED_LIST(ls_paragraph);
									Dictionaries__create(concordance, pt->the_tag);
									Dictionaries__write_value(concordance, pt->the_tag, L);
									ADD_TO_LINKED_LIST(pt->the_tag, text_stream, keys);
								}
								ADD_TO_LINKED_LIST(par, ls_paragraph, L);
							}
						}
				}
		}
	if (LinkedLists__len(keys) > 0) {
		textual_table *T = TextualTables__new_table();
		WRITE_TO(TextualTables__next_cell(T), "tag");
		WRITE_TO(TextualTables__next_cell(T), "paragraphs tagged");
		text_stream *tag;
		LOOP_OVER_LINKED_LIST(tag, text_stream, keys) {
			dict_entry *de = Dictionaries__find(concordance, tag);
			if (de == NULL) internal_error("dictionary broken");
			linked_list *L = (linked_list *) Dictionaries__value_for_entry(de);
			TextualTables__begin_row(T);
			WRITE_TO(TextualTables__next_cell(T), "%S", tag);
			text_stream *R = TextualTables__next_cell(T);
			ls_paragraph *par;
			int c = 0;
			LOOP_OVER_LINKED_LIST(par, ls_paragraph, L) {
				if (c++ > 0) WRITE_TO(R, ", ");
				ls_section *S = LiterateSource__section_of_par(par);
				if ((S) && (W->is_page == FALSE)) WRITE_TO(R, "%S:", S->sect_range);
				WRITE_TO(R, "%S", par->paragraph_number);
				if ((c == 8) && (LinkedLists__len(L) > 9)) {
					WRITE_TO(R, "... (%d in all)", LinkedLists__len(L));
					break;
				}
			}
		}
		TextualTables__tabulate_sorted(OUT, T, 0);
	} else {
		WRITE("(no paragraphs are tagged)\n");
	}
}

#line 128 "inweb/literate-module/Chapter 2/Line Classification.w"
int LineClassification__extract_lines_can_follow(int major, int minor) {
	switch (major) {
		case HOLON_DECLARATION_MAJLC: return TRUE;
		case EXTRACT_MATTER_MAJLC: return TRUE;
		case EXTRACT_START_MAJLC:
			if ((minor == TEXT_FROM_MINLC) || (minor == TEXT_FROM_AS_MINLC)) return FALSE;
			return TRUE;
	}
	return FALSE;
}

#line 139 "inweb/literate-module/Chapter 2/Line Classification.w"
int LineClassification__code_lines_can_follow(int major, int minor) {
	switch (major) {
		case HOLON_DECLARATION_MAJLC: return TRUE;
		case EXTRACT_MATTER_MAJLC: if (minor == TEXT_MINLC) return FALSE; return TRUE;
	}
	return FALSE;
}

#line 147 "inweb/literate-module/Chapter 2/Line Classification.w"
int LineClassification__definition_lines_can_follow(int major, int minor) {
	switch (major) {
		case DEFINITION_CONTINUED_MAJLC: return TRUE;
		case DEFINITION_MAJLC: return TRUE;
	}
	return FALSE;
}

#line 177 "inweb/literate-module/Chapter 2/Line Classification.w"
ls_class LineClassification__new(int major, int minor) {
	ls_class cf;
	cf.major = major;
	cf.minor = minor;
	cf.options_bitmap = 0;
	cf.whitespace_nature = BLACK_LINESHADE;
	cf.follows_title = 0;
	cf.operand1 = NULL;
	cf.operand2 = NULL;
	cf.operand3 = NULL;
	cf.operand4 = NULL;
	cf.tag_list = NULL;
	return cf;
}

#line 192 "inweb/literate-module/Chapter 2/Line Classification.w"
ls_class LineClassification__unclassified(void) {
	return LineClassification__new(UNCLASSIFIED_MAJLC, NO_MINLC);
}

#line 206 "inweb/literate-module/Chapter 2/Line Classification.w"
int LineClassification__shade(text_stream *line) {
	int wsc = 0;
	int shade = WHITE_LINESHADE;
	for (int i=0; i<Str__len(line); i++) {
		switch (Str__get_at(line, i)) {
			case ' ': wsc++; break;
			case '\t': wsc = (wsc/4)*4 + 4; break;
			default: shade = INDENTED_BLACK_LINESHADE; i = Str__len(line); break;
		}
	}
	if ((wsc < 4) && (shade == INDENTED_BLACK_LINESHADE))
		shade = BLACK_LINESHADE;
	return shade;
}

#line 256 "inweb/literate-module/Chapter 2/Line Classification.w"
ls_class_parsing LineClassification__new_results(int major, int minor) {
	ls_class_parsing results;
	results.cf = LineClassification__new(major, minor);
	results.residue = NULL;
	results.residue_cf = LineClassification__unclassified();
	results.implies_paragraph = FALSE;
	results.implies_extract = FALSE;
	results.implies_extract_end = FALSE;
	results.error = NULL;
	results.index_marks = NULL;
	return results;
}

#line 269 "inweb/literate-module/Chapter 2/Line Classification.w"
ls_class_parsing LineClassification__no_results(void) {
	return LineClassification__new_results(UNCLASSIFIED_MAJLC, NO_MINLC);
}

#line 273 "inweb/literate-module/Chapter 2/Line Classification.w"
ls_class_parsing LineClassification__classify(ls_notation *ntn, text_stream *line,
	ls_class *previously, int sff) {
	ls_class_parsing results;
	text_stream *error = NULL;

	TEMPORARY_TEXT(processed)
	WebNotation__rewrite(processed, line, ntn->preprocessor);

	TEMPORARY_TEXT(indexed_text)
	linked_list *L = WebIndexing__index_from_line(indexed_text, processed, ntn, &error);

	results = LineClassification__pass_through_classifier(ntn, indexed_text, previously, sff);
	if (results.cf.major != UNCLASSIFIED_MAJLC) 
{
#line 298 "inweb/literate-module/Chapter 2/Line Classification.w"
	results.index_marks = L;
	if (error) results.error = error;
	WebNotation__postprocess(results.error, ntn);
	DISCARD_TEXT(indexed_text)
	DISCARD_TEXT(processed)
	return results;

}
#line 285 "inweb/literate-module/Chapter 2/Line Classification.w"
;

	results = LineClassification__new_results(EXTRACT_MATTER_MAJLC, NO_MINLC);
	results.cf.operand1 = Str__duplicate(indexed_text);
	if (previously->major == UNCLASSIFIED_MAJLC) {
		results.implies_paragraph = TRUE;
		results.implies_extract = TRUE;
	}

	
{
#line 298 "inweb/literate-module/Chapter 2/Line Classification.w"
	results.index_marks = L;
	if (error) results.error = error;
	WebNotation__postprocess(results.error, ntn);
	DISCARD_TEXT(indexed_text)
	DISCARD_TEXT(processed)
	return results;

}
#line 294 "inweb/literate-module/Chapter 2/Line Classification.w"
;
}

#line 308 "inweb/literate-module/Chapter 2/Line Classification.w"
ls_class_parsing LineClassification__pass_through_classifier(ls_notation *ntn,
	text_stream *line, ls_class *previously, int sff) {
	ls_classifier_context context;
	context.previously = previously;
	context.ntn = ntn;
	context.single_file = sff;
	int follows_extract = LineClassification__extract_lines_can_follow(
		previously->major, previously->minor);
	int first_line = (previously->major == UNCLASSIFIED_MAJLC)?TRUE:FALSE;
	context.whitespace_nature = LineClassification__shade(line);
	if (context.whitespace_nature == WHITE_LINESHADE) 
{
#line 329 "inweb/literate-module/Chapter 2/Line Classification.w"
	ls_class_parsing res;
	if ((follows_extract) && (previously->major != HOLON_DECLARATION_MAJLC))
		res = LineClassification__new_results(EXTRACT_MATTER_MAJLC, NO_MINLC);
	else res = LineClassification__new_results(COMMENTARY_MAJLC, NO_MINLC);
	res.cf.whitespace_nature = context.whitespace_nature;
	res.cf.follows_title = previously->follows_title;
	return res;

}
#line 318 "inweb/literate-module/Chapter 2/Line Classification.w"

	else 
{
#line 342 "inweb/literate-module/Chapter 2/Line Classification.w"
	ls_class_parsing res = LineClassification__new_results(EXTRACT_MATTER_MAJLC, NO_MINLC);
	TEMPORARY_TEXT(material)
	TEMPORARY_TEXT(second)
	TEMPORARY_TEXT(third)
	TEMPORARY_TEXT(fourth)
	TEMPORARY_TEXT(options)
	TEMPORARY_TEXT(residue)
	text_stream *wildcards[NO_DEFINED_LSWILDCARD_VALUES];
	for (int i=0; i<NO_DEFINED_LSWILDCARD_VALUES; i++) wildcards[i] = NULL;
	wildcards[MATERIAL_LSWILDCARD] = material;
	wildcards[SECOND_LSWILDCARD] = second;
	wildcards[THIRD_LSWILDCARD] = third;
	wildcards[FOURTH_LSWILDCARD] = fourth;
	wildcards[OPTIONS_LSWILDCARD] = options;
	wildcards[RESIDUE_LSWILDCARD] = residue;

	ls_notation_rule *OR = LineClassifiers__match(ntn->main_classifier, line, &context, wildcards);
	if (OR) {
		int bitmap = OR->outcome.options_applied;
		
{
#line 379 "inweb/literate-module/Chapter 2/Line Classification.w"
	res.cf.follows_title = FALSE;
	switch (OR->outcome.outcome_ID) {
		case COMMENTARY_LSNROID:
			res = LineClassification__new_results(COMMENTARY_MAJLC, NO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			if ((first_line) || (follows_extract)) res.implies_paragraph = TRUE;
			break;
		case PURPOSE_LSNROID:
			res = LineClassification__new_results(COMMENTARY_MAJLC, PURPOSE_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			if ((first_line) || (follows_extract)) res.implies_paragraph = TRUE;
			break;
		case DEFINITIONCONTINUED_LSNROID:
			res = LineClassification__new_results(DEFINITION_CONTINUED_MAJLC, NO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;
		case QUOTATION_LSNROID:
			res = LineClassification__new_results(QUOTATION_MAJLC, NO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;
		case CODE_LSNROID:
			res = LineClassification__new_results(EXTRACT_MATTER_MAJLC, NO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			if (follows_extract == FALSE) res.implies_extract = TRUE;
			break;
		case TITLE_LSNROID:
			res = LineClassification__new_results(PARAGRAPH_START_MAJLC, SECTION_HEADING_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			res.cf.operand2 = Str__duplicate(second);
			if (Str__len(third) > 0) res.cf.operand3 = Str__duplicate(third);
			if (Str__len(fourth) > 0) res.cf.operand4 = Str__duplicate(fourth);
			res.cf.follows_title = TRUE;
			if (OR->outcome.options_applied & WITHPURPOSE_LSNROBIT) {
				match_results mr = Regexp__create_mr();
				if (Regexp__match(&mr, res.cf.operand1, U"(%c+): *(%c+)")) {
					res.cf.operand1 = Str__duplicate(mr.exp[0]);
					res.residue = Str__duplicate(mr.exp[1]);
					res.residue_cf = LineClassification__new(COMMENTARY_MAJLC, PURPOSE_MINLC);
				}
				Regexp__dispose_of(&mr);
			}
			break;
		case NAMELESSHOLON_LSNROID:
			res = LineClassification__new_results(EXTRACT_START_MAJLC, CODE_MINLC);
			break;
		case ENDEXTRACT_LSNROID:
			res = LineClassification__new_results(EXTRACT_END_MAJLC, NO_MINLC);
			break;
		case EXTRACT_LSNROID:
			res = LineClassification__new_results(EXTRACT_MATTER_MAJLC, TEXT_MINLC);
			res.cf.operand1 = Str__duplicate(line);
			if (follows_extract == FALSE) res.implies_extract = TRUE;
			break;
		case AUDIO_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, AUDIO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;
		case VIDEO_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, VIDEO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;
		case FIGURE_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, FIGURE_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			if (Str__len(second) > 0) res.cf.operand2 = Str__duplicate(second);
			break;
		case HTML_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, HTML_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;
		case DOWNLOAD_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, DOWNLOAD_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			if (Str__len(second) > 0) res.cf.operand2 = Str__duplicate(second);
			break;
		case EMBEDDEDVIDEO_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, EMBEDDED_AV_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			res.cf.operand2 = Str__duplicate(second);
			break;
		case CAROUSELSLIDE_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, CAROUSEL_SLIDE_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;
		case CAROUSELEND_LSNROID:
			res = LineClassification__new_results(INSERTION_MAJLC, CAROUSEL_END_MINLC);
			break;

		case DEFINITION_LSNROID:
			res = LineClassification__new_results(DEFINITION_MAJLC, DEFINE_COMMAND_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			res.cf.operand2 = Str__duplicate(second);
			break;

		case FORMATIDENTIFIER_LSNROID:
			res = LineClassification__new_results(DEFINITION_MAJLC, FORMAT_COMMAND_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			res.cf.operand2 = Str__duplicate(second);
			break;

		case ENUMERATION_LSNROID:
			res = LineClassification__new_results(DEFINITION_MAJLC, ENUMERATE_COMMAND_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			res.cf.operand2 = Str__duplicate(second);
			break;

		case NAMEDHOLON_LSNROID:
			res = LineClassification__new_results(HOLON_DECLARATION_MAJLC, NO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			if (follows_extract) res.implies_paragraph = TRUE;
			break;

		case MAKEDEFINITIONSHERE_LSNROID:
			res = LineClassification__new_results(DEFINITIONS_HERE_MAJLC, NO_MINLC);
			if (follows_extract) res.implies_paragraph = TRUE;
			break;

		case MAKECLASSESHERE_LSNROID:
			res = LineClassification__new_results(CLASSES_HERE_MAJLC, NO_MINLC);
			if (follows_extract) res.implies_paragraph = TRUE;
			break;

		case FILEHOLON_LSNROID:
			res = LineClassification__new_results(HOLON_DECLARATION_MAJLC, FILE_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			if (follows_extract) res.implies_paragraph = TRUE;
			break;

		case BEGINPARAGRAPH_LSNROID:
			if (Str__len(material) > 0)
				res = LineClassification__new_results(PARAGRAPH_START_MAJLC, NO_MINLC);
			else
				res = LineClassification__new_results(PARAGRAPH_START_MAJLC, HEADING_COMMAND_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;

		case TEXTEXTRACT_LSNROID:
			res = LineClassification__new_results(EXTRACT_START_MAJLC, TEXT_MINLC);
			if (Str__len(material) > 0) res.cf.minor = TEXT_AS_MINLC;
			if (Str__len(second) > 0) res.cf.minor = TEXT_FROM_MINLC;
			if ((Str__len(material) > 0) && (Str__len(second) > 0)) res.cf.minor = TEXT_FROM_AS_MINLC;
			res.cf.operand1 = Str__duplicate(material);
			res.cf.operand2 = Str__duplicate(second);
			break;

		case TEXTASCODEEXTRACT_LSNROID:
			res = LineClassification__new_results(EXTRACT_START_MAJLC, TEXT_AS_MINLC);
			res.cf.operand1 = NULL;
			if (Str__len(second) > 0) res.cf.minor = TEXT_FROM_AS_MINLC;
			res.cf.operand2 = Str__duplicate(second);
			break;

		case TEXTEXTRACTTO_LSNROID:
			res = LineClassification__new_results(EXTRACT_START_MAJLC, TEXT_TO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;

		case INCLUDEFILE_LSNROID:
			res = LineClassification__new_results(INCLUDE_FILE_MAJLC, NO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			break;

		case PARTITION_LSNROID:
			res = LineClassification__new_results(PARTITION_MAJLC, NO_MINLC);
			res.cf.operand1 = Str__duplicate(material);
			res.cf.operand2 = Str__duplicate(second);
			break;

		default: internal_error("unimplemented rule outcome");
	}
	res.cf.options_bitmap = OR->outcome.options_applied;
	res.cf.whitespace_nature = context.whitespace_nature;

}
#line 361 "inweb/literate-module/Chapter 2/Line Classification.w"
;
		if (OR->outcome.new_paragraph) res.implies_paragraph = TRUE;
		if (Str__len(residue) > 0) 
{
#line 562 "inweb/literate-module/Chapter 2/Line Classification.w"
	res.residue = Str__duplicate(residue);
	ls_class never = LineClassification__unclassified();
	ls_classifier_context residue_context = context;
	residue_context.whitespace_nature = BLACK_LINESHADE;
	residue_context.previously = &never;
	int ni = 0;
	while ((Str__len(res.residue) > 0) && (ni++ < MAX_RESIDUE_OR_OPTIONS_ITERATIONS)) {
		ls_notation_rule *RR = LineClassifiers__match(ntn->residue_classifier[OR->outcome.outcome_ID],
			res.residue, &residue_context, wildcards);
		if (RR == NULL) break;
		
{
#line 585 "inweb/literate-module/Chapter 2/Line Classification.w"
	switch (RR->outcome.outcome_ID) {
		case PARAGRAPHTAG_LSNROID: {
			text_stream *tag = Str__duplicate(material);
			if (res.cf.tag_list == NULL) res.cf.tag_list = NEW_LINKED_LIST(text_stream);
			ADD_TO_LINKED_LIST(tag, text_stream, res.cf.tag_list);
			break;
		}
		case PARAGRAPHTITLING_LSNROID: {
			res.cf.operand1 = Str__duplicate(material);
			break;
		}
	}

}
#line 572 "inweb/literate-module/Chapter 2/Line Classification.w"
;
		if (RR->outcome.outcome_ID == PARAGRAPHTAG_LSNROID) {
			text_stream *tag = Str__duplicate(material);
			if (res.cf.tag_list == NULL) res.cf.tag_list = NEW_LINKED_LIST(text_stream);
			ADD_TO_LINKED_LIST(tag, text_stream, res.cf.tag_list);
		}
		res.residue = Str__duplicate(residue);
	}

}
#line 363 "inweb/literate-module/Chapter 2/Line Classification.w"
;
		if (Str__len(options) > 0) 
{
#line 602 "inweb/literate-module/Chapter 2/Line Classification.w"
	TEMPORARY_TEXT(opts)
	WRITE_TO(opts, "%S", options);
	ls_class never = LineClassification__unclassified();
	ls_classifier_context options_context = context;
	options_context.whitespace_nature = BLACK_LINESHADE;
	options_context.previously = &never;
	int ni = 0;
	while ((Str__len(opts) > 0) && (ni++ < MAX_RESIDUE_OR_OPTIONS_ITERATIONS)) {
		ls_notation_rule *OPR = LineClassifiers__match(ntn->options_classifier[OR->outcome.outcome_ID],
			opts, &options_context, wildcards);
		if (OPR == NULL) break;
		if (Str__len(OPR->outcome.error) > 0) res.error = OPR->outcome.error;
		else 
{
#line 625 "inweb/literate-module/Chapter 2/Line Classification.w"
	int B = LineClassifiers__option_bit(OPR->outcome.outcome_ID);
	if (B == -1) {
		res.error = Str__new();
		WRITE_TO(res.error, "outcome which is not an option: '%S'", opts);
	} else {
		bitmap |= B;
	}

}
#line 614 "inweb/literate-module/Chapter 2/Line Classification.w"
;
		Str__clear(opts);
		Str__copy(opts, options);
	}
	if (Str__len(opts) > 0) {
		res.error = Str__new();
		WRITE_TO(res.error, "unknown material in options: '%S'", opts);
	}
	DISCARD_TEXT(opts)

}
#line 364 "inweb/literate-module/Chapter 2/Line Classification.w"
;
		if (Str__len(OR->outcome.error) > 0) res.error = OR->outcome.error;
		if (bitmap) 
{
#line 634 "inweb/literate-module/Chapter 2/Line Classification.w"
	res.cf.options_bitmap = bitmap;
	if (OR->outcome.outcome_ID == NAMELESSHOLON_LSNROID) {
		if (bitmap & EARLYHOLON_LSNROBIT)     res.cf.minor = EARLY_MINLC;
		if (bitmap & VERYEARLYHOLON_LSNROBIT) res.cf.minor = VERY_EARLY_MINLC;
		if (bitmap & LATEHOLON_LSNROBIT)      res.cf.minor = LATE_MINLC;
		if (bitmap & VERYLATEHOLON_LSNROBIT)  res.cf.minor = VERY_LATE_MINLC;
	}
	if (OR->outcome.outcome_ID == NAMEDHOLON_LSNROID) {
		if (bitmap & CONTINUATION_LSNROBIT)   res.cf.minor = ADDENDUM_MINLC;
		if (bitmap & TANGLEDTOHOLON_LSNROBIT)
			res.cf.operand2 = Str__duplicate(wildcards[SECOND_LSWILDCARD]);
	}
	if (OR->outcome.outcome_ID == FILEHOLON_LSNROID) {
		if (bitmap & CONTINUATION_LSNROBIT)   res.cf.minor = FILE_ADDENDUM_MINLC;
	}
	if (OR->outcome.outcome_ID == FORMATIDENTIFIER_LSNROID) {
		if (bitmap & SILENT_LSNROBIT)         res.cf.minor = SILENTLY_FORMAT_COMMAND_MINLC;
	}
	if (OR->outcome.outcome_ID == CAROUSELSLIDE_LSNROID) {
		if (bitmap & CAPTIONABOVE_LSNROBIT)   res.cf.minor = CAROUSEL_ABOVE_MINLC;
		if (bitmap & CAPTIONBELOW_LSNROBIT)   res.cf.minor = CAROUSEL_BELOW_MINLC;
	}
	if (OR->outcome.outcome_ID == PARTITION_LSNROID) {
		if (bitmap & INCLUSIVE_LSNROBIT)      res.cf.minor = INCLUSIVE_PARTITION_MINLC;
	}
	if (OR->outcome.outcome_ID == DEFINITION_LSNROID) {
		if (bitmap & DEFAULT_LSNROBIT)         res.cf.minor = DEFAULT_COMMAND_MINLC;
	}

}
#line 366 "inweb/literate-module/Chapter 2/Line Classification.w"
;
	}
	DISCARD_TEXT(material)
	DISCARD_TEXT(second)
	DISCARD_TEXT(third)
	DISCARD_TEXT(fourth)
	DISCARD_TEXT(options)
	DISCARD_TEXT(residue)
	return res;

}
#line 319 "inweb/literate-module/Chapter 2/Line Classification.w"
;
}

#line 13 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_classifier *LineClassifiers__new(void) {
	ls_classifier *lc = CREATE(ls_classifier);
	lc->rules = NEW_LINKED_LIST(ls_notation_rule);
	return lc;
}

#line 19 "inweb/literate-module/Chapter 2/Line Classifiers.w"
void LineClassifiers__add_rule(ls_classifier *lc, ls_notation_rule *R) {
	ADD_TO_LINKED_LIST(R, ls_notation_rule, lc->rules);
}

#line 35 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule *LineClassifiers__new_rule(ls_notation_rule_condition condition,
	ls_notation_rule_pattern pattern, ls_notation_rule_outcome outcome) {
	ls_notation_rule *R = CREATE(ls_notation_rule);
	R->condition = condition;
	R->outcome = outcome;
	R->pattern = pattern;
	return R;
}

#line 50 "inweb/literate-module/Chapter 2/Line Classifiers.w"
text_stream *LineClassifiers__parse_rule(ls_classifier *lc, text_stream *pt, text_stream *tail) {
	match_results mr = Regexp__create_mr();
	text_stream *error = NULL;
	ls_notation_rule_condition condition = LineClassifiers__truth_condition();
	if (Regexp__match(&mr, tail, U"(%c+) if (%c+)")) {
		tail = mr.exp[0];
		condition = LineClassifiers__parse_condition(mr.exp[1], &error);
	}
	if (Str__len(error) == 0) {
		ls_notation_rule_outcome outcome = LineClassifiers__parse_outcome(tail, &error);
		if (Str__len(error) == 0) {
			ls_notation_rule_pattern pattern = LineClassifiers__parse_pattern(pt, Conventions__generic_set(), &error);
			if (Str__len(error) == 0) {
				ls_notation_rule *R = LineClassifiers__new_rule(condition, pattern, outcome);
				LineClassifiers__add_rule(lc, R);
			}
		}
	}
	Regexp__dispose_of(&mr);
	return error;
}

#line 84 "inweb/literate-module/Chapter 2/Line Classifiers.w"
void LineClassifiers__reparse_patterns_with_new_conventions(ls_classifier *lc,
	struct linked_list *conventions) {
	ls_notation_rule *R;
	LOOP_OVER_LINKED_LIST(R, ls_notation_rule, lc->rules) {
		text_stream *error = NULL;
		R->pattern = LineClassifiers__parse_pattern(R->pattern.parsed_from, conventions, &error);
		if (Str__len(error) > 0)
			WebErrors__issue_at(error, NULL);
	}
}

#line 113 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule *LineClassifiers__match(ls_classifier *lc, text_stream *full_text,
	ls_classifier_context *context, text_stream **wildcards) {
	ls_notation_rule *R;
	if (TRACE_LCLASSIFIER) WRITE_TO(STDERR, "Match %S (wsn %d, pwsn %d, psft %d)\n",
		full_text, context->whitespace_nature,
		context->previously->whitespace_nature, context->previously->follows_title);

	LOOP_OVER_LINKED_LIST(R, ls_notation_rule, lc->rules)
		if (LineClassifiers__condition_met(&(R->condition), context))
			if (LineClassifiers__match_pattern(&(R->pattern), full_text, wildcards)) {
				if (TRACE_LCLASSIFIER)
					WRITE_TO(STDERR, "Success with outcome %d\n", R->outcome.outcome_ID);
				return R;
			}

	return NULL;
}

#line 141 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule_condition LineClassifiers__truth_condition(void) {
	ls_notation_rule_condition condition;
	condition.atomic_condition = ANY_LSNRCAC;
	condition.negated = FALSE;
	return condition;
}

#line 162 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule_condition LineClassifiers__parse_condition(text_stream *ct, text_stream **error) {
	ls_notation_rule_condition condition = LineClassifiers__truth_condition();
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, ct, U"not (%c+)")) {
		condition = LineClassifiers__parse_condition(mr.exp[0], error);
		condition.negated = (condition.negated)?FALSE:TRUE;
		return condition;
	} else {
		int AC = -1;
		if (Str__eq(ct, TL_IS_4004))                AC = FIRST_LINE_LSNRCAC;
		if (Str__eq(ct, TL_IS_4005))   AC = FIRST_LINE_SF_LSNRCAC;
		if (Str__eq(ct, TL_IS_4006))              AC = FOLLOWING_TITLE_LSNRCAC;
		if (Str__eq(ct, TL_IS_4007))        AC = DEFINITION_LSNRCAC;
		if (Str__eq(ct, TL_IS_4008))           AC = EXTRACT_LSNRCAC;
		if (Str__eq(ct, TL_IS_4009))       AC = TEXTEXTRACT_LSNRCAC;
		if (Str__eq(ct, TL_IS_4010))             AC = HOLON_LSNRCAC;
		if (Str__eq(ct, TL_IS_4011))          AC = INDENTED_LSNRCAC;
		if (Str__eq(ct, TL_IS_4012))     AC = PTAG_SUPPORTED_LSNRCAC;
		if (condition.atomic_condition < 0) {
			*error = Str__new();
			WRITE_TO(*error, "unknown condition '%S'", ct);
			condition.atomic_condition = ANY_LSNRCAC;
		} else {
			condition.atomic_condition = AC;
		}
	}
	Regexp__dispose_of(&mr);
	return condition;
}

#line 195 "inweb/literate-module/Chapter 2/Line Classifiers.w"
int LineClassifiers__condition_met(ls_notation_rule_condition *condition, ls_classifier_context *context) {
	int top_flag = FALSE;
	if (context->previously->major == UNCLASSIFIED_MAJLC) top_flag = TRUE;
	int applies = FALSE;
	switch (condition->atomic_condition) {
		case FIRST_LINE_LSNRCAC:
			if (top_flag) applies = TRUE; break;
		case FIRST_LINE_SF_LSNRCAC:
			if ((context->single_file) && (top_flag)) applies = TRUE; break;
		case FOLLOWING_TITLE_LSNRCAC:
			if (context->previously->follows_title) applies = TRUE; break;
		case INDENTED_LSNRCAC:
			if ((context->whitespace_nature == WHITE_LINESHADE) &&
				(context->previously->whitespace_nature == BLACK_LINESHADE))
				applies = FALSE;
			else if ((context->whitespace_nature != BLACK_LINESHADE) &&
				(context->previously->whitespace_nature != BLACK_LINESHADE))
				applies = TRUE;
			break;
		case DEFINITION_LSNRCAC:
			if (LineClassification__definition_lines_can_follow(
				context->previously->major, context->previously->minor)) applies = TRUE;
			break;
		case EXTRACT_LSNRCAC:
			if (LineClassification__extract_lines_can_follow(
				context->previously->major, context->previously->minor)) applies = TRUE;
			break;
		case TEXTEXTRACT_LSNRCAC:
			if ((LineClassification__extract_lines_can_follow(
				context->previously->major, context->previously->minor)) &&
				(LineClassification__code_lines_can_follow(
				context->previously->major, context->previously->minor) == FALSE)) applies = TRUE;
			break;
		case HOLON_LSNRCAC:
			if (LineClassification__code_lines_can_follow(
				context->previously->major, context->previously->minor)) applies = TRUE;
			break;
		case PTAG_SUPPORTED_LSNRCAC:
			if (WebNotation__supports_paragraph_tags(context->ntn)) applies = TRUE;
		default:
			applies = TRUE;
			break;
	}
	if (condition->negated) applies = applies?FALSE:TRUE;
	return applies;
}

#line 259 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule_pattern LineClassifiers__new_pattern(void) {
	ls_notation_rule_pattern pattern;
	pattern.strip_indents = 0;
	pattern.no_tokens = 0;
	pattern.parsed_from = NULL;
	return pattern;
}

#line 278 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_srtoken LineClassifiers__fixed_token(text_stream *text, int from, int to) {
	ls_srtoken tok;
	tok.fixed_content = Str__new();
	for (int j=from; j<=to; j++) PUT_TO(tok.fixed_content, Str__get_at(text, j));
	tok.wildcard = -1;
	tok.whitespace = FALSE;
	tok.nonwhitespace = FALSE;
	tok.digital = FALSE;
	return tok;
}

#line 289 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_srtoken LineClassifiers__wildcard_token(int n) {
	if ((n < MATERIAL_LSWILDCARD) || (n >= NO_DEFINED_LSWILDCARD_VALUES))
		internal_error("wildcard out of range");
	ls_srtoken tok;
	tok.fixed_content = NULL;
	tok.wildcard = n;
	tok.whitespace = FALSE;
	tok.nonwhitespace = FALSE;
	tok.digital = FALSE;
	return tok;
}

#line 312 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule_pattern LineClassifiers__parse_pattern(text_stream *pt,
	linked_list *conventions, text_stream **error) {
	ls_notation_rule_pattern pattern = LineClassifiers__new_pattern();
	pattern.parsed_from = Str__duplicate(pt);
	TEMPORARY_TEXT(text)
	for (int i=0; i<Str__len(pt); i++) {
		if (Str__includes_at(pt, i, TL_IS_4013)) {
			if (Str__len(text) > 0) {
				*error = TL_IS_4014;
				return pattern;
			}
			pattern.strip_indents++;
			i += Str__len(TL_IS_4015) - 1; continue;
		}
		if (Str__includes_at(pt, i, TL_IS_4016)) {
			WRITE_TO(text, "%S",
				Conventions__get_textual_from(conventions, HOLON_NAME_SYNTAX_LSCONVENTION));
			i += Str__len(TL_IS_4017) - 1; continue;
		}
		if (Str__includes_at(pt, i, TL_IS_4018)) {
			WRITE_TO(text, "%S",
				Conventions__get_textual2_from(conventions, HOLON_NAME_SYNTAX_LSCONVENTION));
			i += Str__len(TL_IS_4019) - 1; continue;
		}
		if (Str__includes_at(pt, i, TL_IS_4020)) {
			WRITE_TO(text, "%S",
				Conventions__get_textual_from(conventions, FILE_HOLON_NAME_SYNTAX_LSCONVENTION));
			i += Str__len(TL_IS_4021) - 1; continue;
		}
		if (Str__includes_at(pt, i, TL_IS_4022)) {
			WRITE_TO(text, "%S",
				Conventions__get_textual2_from(conventions, FILE_HOLON_NAME_SYNTAX_LSCONVENTION));
			i += Str__len(TL_IS_4023) - 1; continue;
		}
		if (Str__includes_at(pt, i, TL_IS_4024)) {
			WRITE_TO(text, "%S",
				Conventions__get_textual_from(conventions, TAGS_SYNTAX_LSCONVENTION));
			i += Str__len(TL_IS_4025) - 1; continue;
		}
		if (Str__includes_at(pt, i, TL_IS_4026)) {
			WRITE_TO(text, "%S",
				Conventions__get_textual2_from(conventions, TAGS_SYNTAX_LSCONVENTION));
			i += Str__len(TL_IS_4027) - 1; continue;
		}
		PUT_TO(text, Str__get_at(pt, i));
	}
	int from = 0;
	for (int i=0; i<Str__len(text); i++) {
		if (pattern.no_tokens + 2 > MAX_LSSRTOKENS) break;
		if (Str__includes_at(text, i, TL_IS_4028)) {
			if (from < i) pattern.tokens[pattern.no_tokens++] = LineClassifiers__fixed_token(text, from, i-1);
			pattern.tokens[pattern.no_tokens++] = LineClassifiers__wildcard_token(MATERIAL_LSWILDCARD);
			from = i + Str__len(TL_IS_4029);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4030)) {
			if (from < i) pattern.tokens[pattern.no_tokens++] = LineClassifiers__fixed_token(text, from, i-1);
			pattern.tokens[pattern.no_tokens++] = LineClassifiers__wildcard_token(SECOND_LSWILDCARD);
			from = i + Str__len(TL_IS_4031);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4032)) {
			if (from < i) pattern.tokens[pattern.no_tokens++] = LineClassifiers__fixed_token(text, from, i-1);
			pattern.tokens[pattern.no_tokens++] = LineClassifiers__wildcard_token(THIRD_LSWILDCARD);
			from = i + Str__len(TL_IS_4033);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4034)) {
			if (from < i) pattern.tokens[pattern.no_tokens++] = LineClassifiers__fixed_token(text, from, i-1);
			pattern.tokens[pattern.no_tokens++] = LineClassifiers__wildcard_token(FOURTH_LSWILDCARD);
			from = i + Str__len(TL_IS_4035);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4036)) {
			if (from < i) pattern.tokens[pattern.no_tokens++] = LineClassifiers__fixed_token(text, from, i-1);
			pattern.tokens[pattern.no_tokens++] = LineClassifiers__wildcard_token(OPTIONS_LSWILDCARD);
			from = i + Str__len(TL_IS_4037);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4038)) {
			if (from < i) pattern.tokens[pattern.no_tokens++] = LineClassifiers__fixed_token(text, from, i-1);
			pattern.tokens[pattern.no_tokens++] = LineClassifiers__wildcard_token(RESIDUE_LSWILDCARD);
			from = i + Str__len(TL_IS_4039);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4040)) {
			if ((pattern.no_tokens == 0) || (pattern.tokens[pattern.no_tokens-1].wildcard < 0) || (i != from)) {
				*error = TL_IS_4041;
				return pattern;
			}
			pattern.tokens[pattern.no_tokens-1].whitespace = TRUE;
			from = i + Str__len(TL_IS_4042);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4043)) {
			if ((pattern.no_tokens == 0) || (pattern.tokens[pattern.no_tokens-1].wildcard < 0) || (i != from)) {
				*error = TL_IS_4044;
				return pattern;
			}
			pattern.tokens[pattern.no_tokens-1].nonwhitespace = TRUE;
			from = i + Str__len(TL_IS_4045);
			i = from - 1; continue;
		}
		if (Str__includes_at(text, i, TL_IS_4046)) {
			if ((pattern.no_tokens == 0) || (pattern.tokens[pattern.no_tokens-1].wildcard < 0) || (i != from)) {
				*error = TL_IS_4047;
				return pattern;
			}
			pattern.tokens[pattern.no_tokens-1].digital = TRUE;
			from = i + Str__len(TL_IS_4048);
			i = from - 1; continue;
		}
	}
	if ((from < Str__len(text)) && (pattern.no_tokens < MAX_LSSRTOKENS))
		pattern.tokens[pattern.no_tokens++] = LineClassifiers__fixed_token(text, from, Str__len(text)-1);
	int usages[NO_DEFINED_LSWILDCARD_VALUES];
	for (int i=0; i<NO_DEFINED_LSWILDCARD_VALUES; i++) usages[i] = 0;
	for (int i=0; i<pattern.no_tokens; i++)
		if (pattern.tokens[i].wildcard >= 0) {
			usages[pattern.tokens[i].wildcard]++;
			if ((i < pattern.no_tokens - 1) && (pattern.tokens[i+1].wildcard >= 0)) {
				pattern.no_tokens = 1;
				*error = TL_IS_4049;
				return pattern;
			}
		}
	for (int i=0; i<NO_DEFINED_LSWILDCARD_VALUES; i++)
		if (usages[i] > 1) {
			pattern.no_tokens = 1;
			*error = TL_IS_4050;
			return pattern;
		}
	DISCARD_TEXT(text)
	return pattern;
}

#line 451 "inweb/literate-module/Chapter 2/Line Classifiers.w"
int LineClassifiers__match_pattern(ls_notation_rule_pattern *pattern, text_stream *full_text,
	text_stream **wildcards) {
	TEMPORARY_TEXT(text)
	
{
#line 464 "inweb/literate-module/Chapter 2/Line Classifiers.w"
	int wsc = 0, on = (pattern->strip_indents == 0)?TRUE:FALSE;
	for (int i=0; i<Str__len(full_text); i++) {
		inchar32_t c = Str__get_at(full_text, i);
		if (on) {
			PUT_TO(text, c);
		} else {
			if (c == ' ') wsc++;
			else if (c == '\t') wsc = (wsc/4+1)*4;
			if (wsc == 4*pattern->strip_indents) on = TRUE;
		}
	}
	if (on == FALSE) return FALSE; 

}
#line 454 "inweb/literate-module/Chapter 2/Line Classifiers.w"
;
	
{
#line 486 "inweb/literate-module/Chapter 2/Line Classifiers.w"
	for (int i=0; i<NO_DEFINED_LSWILDCARD_VALUES; i++)
		if (wildcards[i]) Str__clear(wildcards[i]);
	int match_from = 0, match_to = pattern->no_tokens - 1;
	int p_from = 0, p_to = Str__len(text) - 1;
	while (match_from <= match_to) {
		if (TRACE_LCLASSIFIER) WRITE_TO(STDERR, "Match tokens %d to %d, chars %c to %c\n",
			match_from, match_to, Str__get_at(text, p_from), Str__get_at(text, p_to));
		
{
#line 502 "inweb/literate-module/Chapter 2/Line Classifiers.w"
	if (pattern->tokens[match_from].wildcard < 0) {
		text_stream *prefix = pattern->tokens[match_from].fixed_content;
		if (Str__includes_at(text, p_from, prefix) == FALSE) break;
		p_from += Str__len(prefix);
		match_from++;
		continue;
	}

}
#line 493 "inweb/literate-module/Chapter 2/Line Classifiers.w"
;
		
{
#line 511 "inweb/literate-module/Chapter 2/Line Classifiers.w"
	if (pattern->tokens[match_to].wildcard < 0) {
		text_stream *suffix = pattern->tokens[match_to].fixed_content;
		if (Str__includes_at(text, p_to - Str__len(suffix) + 1, suffix) == FALSE) break;
		p_to -= Str__len(suffix);
		match_to--;
		continue;
	}

}
#line 494 "inweb/literate-module/Chapter 2/Line Classifiers.w"
;
		
{
#line 520 "inweb/literate-module/Chapter 2/Line Classifiers.w"
	if (match_from == match_to) {
		text_stream *WT = wildcards[pattern->tokens[match_from].wildcard];
		Str__substr(WT, Str__at(text, p_from), Str__at(text, p_to+1));
		if ((pattern->tokens[match_from].nonwhitespace) &&
			((Str__includes_character(WT, ' ')) || (Str__includes_character(WT, '\t'))))
			break;
		if ((pattern->tokens[match_from].whitespace) && (Str__is_whitespace(WT) == FALSE))
			break;
		if (pattern->tokens[match_from].digital) {
			int not_digital = FALSE;
			for (int i=0; i<Str__len(WT); i++)
				if (Characters__isdigit(Str__get_at(WT, i)) == FALSE)
					not_digital = TRUE;
			if (not_digital) break;
		}
		p_from = p_to + 1;
		match_from++;
		continue;
	}

}
#line 495 "inweb/literate-module/Chapter 2/Line Classifiers.w"
;
		
{
#line 551 "inweb/literate-module/Chapter 2/Line Classifiers.w"
	if (pattern->tokens[match_from+1].wildcard >= 0) internal_error("consecutive wildcard tokens");
	int lookahead = p_from+1, l_to = p_to - Str__len(pattern->tokens[match_from+1].fixed_content);
	for (; lookahead <= l_to; lookahead++)
		if (Str__includes_at(text, lookahead, pattern->tokens[match_from+1].fixed_content)) {
			text_stream *WT = wildcards[pattern->tokens[match_from].wildcard];
			Str__substr(WT, Str__at(text, p_from), Str__at(text, lookahead));
			p_from = lookahead + Str__len(pattern->tokens[match_from+1].fixed_content);
			match_from += 2;
			break;
		} else if ((pattern->tokens[match_from].nonwhitespace) && (Characters__is_whitespace(Str__get_at(text, lookahead))))
			lookahead = l_to + 1;
	if (lookahead > l_to) break;

}
#line 496 "inweb/literate-module/Chapter 2/Line Classifiers.w"
;
	}
	if ((match_from > match_to) && (p_from > p_to)) return TRUE;
	if (TRACE_LCLASSIFIER) WRITE_TO(STDERR, "Failure\n");

}
#line 455 "inweb/literate-module/Chapter 2/Line Classifiers.w"
;
	DISCARD_TEXT(text)
	return FALSE;
}

#line 576 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule_outcome LineClassifiers__new_outcome(void) {
	ls_notation_rule_outcome outcome;
	outcome.outcome_ID = NO_LSNROID;
	outcome.options_applied = 0;
	outcome.new_paragraph = FALSE;
	outcome.error = NULL;
	return outcome;
}

#line 585 "inweb/literate-module/Chapter 2/Line Classifiers.w"
ls_notation_rule_outcome LineClassifiers__parse_outcome(text_stream *ot, text_stream **error) {
	ls_notation_rule_outcome outcome = LineClassifiers__new_outcome();
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, ot, U"error \"(%c+)\"")) {
		outcome.error = Str__duplicate(mr.exp[0]);
		outcome.outcome_ID = COMMENTARY_LSNROID;
	} else {
		if (Regexp__match(&mr, ot, U"(%c+) in new paragraph")) {
			ot = Str__duplicate(mr.exp[0]);
			outcome.new_paragraph = TRUE;
		}
		while (Regexp__match(&mr, ot, U"(%c+) with (%C+)")) {
			ot = Str__duplicate(mr.exp[0]);
			int opt = LineClassifiers__outcome_by_name(mr.exp[1]);
			if (opt == NO_LSNROID) {
				*error = Str__new();
				WRITE_TO(*error, "unknown option '%S'", mr.exp[1]);
			} else {
				int B = LineClassifiers__option_bit(opt);
				if (B == -1) {
					*error = Str__new();
					WRITE_TO(*error, "an outcome, not an option: '%S'", mr.exp[1]);
				} else {
					outcome.options_applied |= B;
				}
			}
		}
		outcome.outcome_ID = LineClassifiers__outcome_by_name(ot);
		if (outcome.outcome_ID == NO_LSNROID) {
			*error = Str__new();
			WRITE_TO(*error, "unknown outcome '%S'", ot);
			outcome.outcome_ID = COMMENTARY_LSNROID;
		}
	}
	Regexp__dispose_of(&mr);
	return outcome;
}

#line 697 "inweb/literate-module/Chapter 2/Line Classifiers.w"
int LineClassifiers__outcome_by_name(text_stream *outcome) {
	if (Str__eq(outcome, TL_IS_4051))                return AUDIO_LSNROID;
	if (Str__eq(outcome, TL_IS_4052))       return BEGINPARAGRAPH_LSNROID;
	if (Str__eq(outcome, TL_IS_4053))          return CAROUSELEND_LSNROID;
	if (Str__eq(outcome, TL_IS_4054))        return CAROUSELSLIDE_LSNROID;
	if (Str__eq(outcome, TL_IS_4055))                 return CODE_LSNROID;
	if (Str__eq(outcome, TL_IS_4056))           return COMMENTARY_LSNROID;
	if (Str__eq(outcome, TL_IS_4057))           return DEFINITION_LSNROID;
	if (Str__eq(outcome, TL_IS_4058))  return DEFINITIONCONTINUED_LSNROID;
	if (Str__eq(outcome, TL_IS_4059))             return DOWNLOAD_LSNROID;
	if (Str__eq(outcome, TL_IS_4060))        return EMBEDDEDVIDEO_LSNROID;
	if (Str__eq(outcome, TL_IS_4061))           return ENDEXTRACT_LSNROID;
	if (Str__eq(outcome, TL_IS_4062))          return ENUMERATION_LSNROID;
	if (Str__eq(outcome, TL_IS_4063))              return EXTRACT_LSNROID;
	if (Str__eq(outcome, TL_IS_4064))               return FIGURE_LSNROID;
	if (Str__eq(outcome, TL_IS_4065))   		   return FILEHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4066))     return FORMATIDENTIFIER_LSNROID;
	if (Str__eq(outcome, TL_IS_4067))                 return HTML_LSNROID;
	if (Str__eq(outcome, TL_IS_4068))          return INCLUDEFILE_LSNROID;
	if (Str__eq(outcome, TL_IS_4069))  return MAKEDEFINITIONSHERE_LSNROID;
	if (Str__eq(outcome, TL_IS_4070))      return MAKECLASSESHERE_LSNROID;
	if (Str__eq(outcome, TL_IS_4071))    	   return NAMEDHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4072))        return NAMELESSHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4073))         return PARAGRAPHTAG_LSNROID;
	if (Str__eq(outcome, TL_IS_4074))     return PARAGRAPHTITLING_LSNROID;
	if (Str__eq(outcome, TL_IS_4075))            return PARTITION_LSNROID;
	if (Str__eq(outcome, TL_IS_4076))              return PURPOSE_LSNROID;
	if (Str__eq(outcome, TL_IS_4077))            return QUOTATION_LSNROID;
	if (Str__eq(outcome, TL_IS_4078))    return TEXTASCODEEXTRACT_LSNROID;
	if (Str__eq(outcome, TL_IS_4079))          return TEXTEXTRACT_LSNROID;
	if (Str__eq(outcome, TL_IS_4080))        return TEXTEXTRACTTO_LSNROID;
	if (Str__eq(outcome, TL_IS_4081))                return TITLE_LSNROID;
	if (Str__eq(outcome, TL_IS_4082))                return VIDEO_LSNROID;

	if (Str__eq(outcome, TL_IS_4083))    return HYPERLINKED_LSNROID;
	if (Str__eq(outcome, TL_IS_4084))    return UNDISPLAYED_LSNROID;

	if (Str__eq(outcome, TL_IS_4085))   return WEBWIDEHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4086)) return TANGLEDTOHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4087)) return VERYEARLYHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4088))     return EARLYHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4089))      return LATEHOLON_LSNROID;
	if (Str__eq(outcome, TL_IS_4090))  return VERYLATEHOLON_LSNROID;

	if (Str__eq(outcome, TL_IS_4091))   return CONTINUATION_LSNROID;

	if (Str__eq(outcome, TL_IS_4092))   return SUPERHEADING_LSNROID;
	if (Str__eq(outcome, TL_IS_4093))    return LEVEL1_LSNROID;
	if (Str__eq(outcome, TL_IS_4094))    return LEVEL2_LSNROID;
	if (Str__eq(outcome, TL_IS_4095))    return LEVEL3_LSNROID;
	if (Str__eq(outcome, TL_IS_4096))    return LEVEL4_LSNROID;
	if (Str__eq(outcome, TL_IS_4097))    return LEVEL5_LSNROID;

	if (Str__eq(outcome, TL_IS_4098))         return SILENT_LSNROID;

	if (Str__eq(outcome, TL_IS_4099))    return WITHPURPOSE_LSNROID;

	if (Str__eq(outcome, TL_IS_4100))   return CAPTIONABOVE_LSNROID;
	if (Str__eq(outcome, TL_IS_4101))   return CAPTIONBELOW_LSNROID;

	if (Str__eq(outcome, TL_IS_4102))            return INCLUSIVE_LSNROID;

	if (Str__eq(outcome, TL_IS_4103))        return DEFAULT_LSNROID;

	return NO_LSNROID;
}

#line 798 "inweb/literate-module/Chapter 2/Line Classifiers.w"
int LineClassifiers__option_bit(int O) {
	switch (O) {
		case HYPERLINKED_LSNROID:    return HYPERLINKED_LSNROBIT;
		case UNDISPLAYED_LSNROID:    return UNDISPLAYED_LSNROBIT;

		case WEBWIDEHOLON_LSNROID:   return WEBWIDEHOLON_LSNROBIT;
		case TANGLEDTOHOLON_LSNROID: return TANGLEDTOHOLON_LSNROBIT;
		case VERYEARLYHOLON_LSNROID: return VERYEARLYHOLON_LSNROBIT;
		case EARLYHOLON_LSNROID:     return EARLYHOLON_LSNROBIT;
		case LATEHOLON_LSNROID:      return LATEHOLON_LSNROBIT;
		case VERYLATEHOLON_LSNROID:  return VERYLATEHOLON_LSNROBIT;

		case CONTINUATION_LSNROID:   return CONTINUATION_LSNROBIT;

		case SUPERHEADING_LSNROID:   return SUPERHEADING_LSNROBIT;
		case LEVEL1_LSNROID:         return LEVEL1_LSNROBIT;
		case LEVEL2_LSNROID:         return LEVEL2_LSNROBIT;
		case LEVEL3_LSNROID:         return LEVEL3_LSNROBIT;
		case LEVEL4_LSNROID:         return LEVEL4_LSNROBIT;
		case LEVEL5_LSNROID:         return LEVEL5_LSNROBIT;

		case SILENT_LSNROID:         return SILENT_LSNROBIT;

		case WITHPURPOSE_LSNROID:    return WITHPURPOSE_LSNROBIT;

		case CAPTIONABOVE_LSNROID:   return CAPTIONABOVE_LSNROBIT;
		case CAPTIONBELOW_LSNROID:   return CAPTIONBELOW_LSNROBIT;

		case INCLUSIVE_LSNROID:      return INCLUSIVE_LSNROBIT;

		case DEFAULT_LSNROID:        return DEFAULT_LSNROBIT;
	}
	return -1;
}

#line 18 "inweb/literate-module/Chapter 2/Web Errors.w"
void WebErrors__record_at(text_stream *message, ls_line *lst) {
	if (lst == NULL) {
		internal_error("unlocated error");
	} else if (lst->owning_chunk == NULL) {
		internal_error("error at line without chunk");
	} else {
		ls_unit *lsu = lst->owning_chunk->owner->owning_unit;
		WebErrors__record_in_unit(message, lst, lsu);
	}
}

#line 29 "inweb/literate-module/Chapter 2/Web Errors.w"
void WebErrors__record_warning_at(text_stream *message, ls_line *lst) {
	if (lst == NULL) {
		internal_error("unlocated warning");
	} else {
		ls_unit *lsu = lst->owning_chunk->owner->owning_unit;
		WebErrors__record_warning_in_unit(message, lst, lsu);
	}
}

#line 38 "inweb/literate-module/Chapter 2/Web Errors.w"
ls_error *WebErrors__record_in_unit(text_stream *message, ls_line *lst, ls_unit *lsu) {
	ls_error *error = CREATE(ls_error);
	error->issued_already = FALSE;
	error->warning = FALSE;
	error->message = Str__duplicate(message);
	error->tfp = lst->origin;
	error->line = lst;
	if (lsu == NULL) lsu = LiterateSource__unit_of_line(lst);
	if (lsu == NULL) internal_error("unlocated error");
	ADD_TO_LINKED_LIST(error, ls_error, lsu->errors);
	return error;
}

#line 51 "inweb/literate-module/Chapter 2/Web Errors.w"
void WebErrors__record_warning_in_unit(text_stream *message, ls_line *lst, ls_unit *lsu) {
	ls_error *error = CREATE(ls_error);
	error->warning = TRUE;
	error->message = Str__duplicate(message);
	error->tfp = lst->origin;
	error->line = lst;
	ADD_TO_LINKED_LIST(error, ls_error, lsu->errors);
}

#line 60 "inweb/literate-module/Chapter 2/Web Errors.w"
void WebErrors__write(OUTPUT_STREAM, ls_error *error) {
	if (error->warning) WRITE("tangle warning: ");
	else WRITE("tangle error: ");
	if (error->tfp.text_file_filename)
		WRITE("%f, line %d: ", error->tfp.text_file_filename, error->tfp.line_count);
	WRITE("%S", error->message);
}

#line 71 "inweb/literate-module/Chapter 2/Web Errors.w"
void WebErrors__issue_at(text_stream *message, ls_line *lst) {
	if (lst) {
		ls_error *error = WebErrors__record_in_unit(message, lst, NULL);
		WebErrors__issue_recorded(error);
	} else {
		#ifdef THIS_IS_INWEB
		no_inweb_errors++;
		#endif
		Errors__in_text_file_S(message, NULL);
	}
}

#line 83 "inweb/literate-module/Chapter 2/Web Errors.w"
void WebErrors__issue_recorded(ls_error *error) {
	if (error->issued_already) return;
	error->issued_already = TRUE;
	if (error->warning) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "warning: %S", error->message);
		Errors__in_text_file_S(msg, &(error->tfp));
		DISCARD_TEXT(msg)
	} else {
		Errors__in_text_file_S(error->message, &(error->tfp));
	}
	if (error->line) WRITE_TO(STDERR, "%07d  %S\n",
		error->tfp.line_count, error->line->text);
	#ifdef THIS_IS_INWEB
	no_inweb_errors++;
	#endif
}

#line 101 "inweb/literate-module/Chapter 2/Web Errors.w"
void WebErrors__issue_all_recorded(ls_web *W) {
	ls_chapter *C;
	ls_section *S;
	ls_error *error;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			LOOP_OVER_LINKED_LIST(error, ls_error, S->literate_source->errors)
				WebErrors__issue_recorded(error);
}

#line 48 "inweb/literate-module/Chapter 2/Web Notations.w"
ls_notation *WebNotation__new(text_stream *name) {
	ls_notation *ntn = CREATE(ls_notation);
	ntn->declaration = NULL;
	ntn->name = Str__duplicate(name);
	ntn->recognised_filename_extensions = NEW_LINKED_LIST(text_stream);

	ntn->footnotes_in_commentary = FALSE;
	ntn->holons_trimmed_above = FALSE;
	ntn->holons_trimmed_below = FALSE;
	for (int i=0; i<NO_DEFINED_NTNMARKER_VALUES; i++) {
		ntn->left_marker[i] = NULL;
		ntn->right_marker[i] = NULL;
	}

	ntn->main_classifier = LineClassifiers__new();
	for (int i=0; i<NO_DEFINED_LSNROID_VALUES; i++) {
		ntn->residue_classifier[i] = LineClassifiers__new();
		ntn->options_classifier[i] = LineClassifiers__new();
	}

	ntn->indexing_machine = NULL;

	ntn->preprocessor = WebNotation__new_machine();
	ntn->postprocessor = WebNotation__new_machine();
	ntn->code_preprocessor = WebNotation__new_machine();
	ntn->code_postprocessor = WebNotation__new_machine();
	ntn->commentary_preprocessor = WebNotation__new_machine();
	ntn->commentary_postprocessor = WebNotation__new_machine();

	ntn->c_stanza = NULL;
	ntn->p_stanza = NULL;
	return ntn;
}

#line 90 "inweb/literate-module/Chapter 2/Web Notations.w"
ls_notation *WebNotation__notation_by_name(ls_web *W, text_stream *name) {
	if (Str__eq(name, TL_IS_4104)) name = TL_IS_4105;
	wcl_declaration *X = WCL__resolve_resource(W?(W->declaration):NULL, NOTATION_WCLTYPE, name);
	if (X) return RETRIEVE_POINTER_ls_notation(X->object_declared);
	return NULL;
}

#line 103 "inweb/literate-module/Chapter 2/Web Notations.w"
ls_notation *WebNotation__default(int embedded) {
	if (embedded) {
		static ls_notation *default_embedded_notation = NULL;
		if (default_embedded_notation == NULL) {
			wcl_declaration *D = WCL__resolve_resource(NULL, NOTATION_WCLTYPE, TL_IS_4106);
			if (D) default_embedded_notation = RETRIEVE_POINTER_ls_notation(D->object_declared);
			if (default_embedded_notation == NULL)
				Errors__fatal("Unable to locate notation 'MarkdownCode' for literate programs");
		}
		return default_embedded_notation;
	} else {
		static ls_notation *default_ls_notation = NULL;
		if (default_ls_notation == NULL) {
			wcl_declaration *D = WCL__resolve_resource(NULL, NOTATION_WCLTYPE, TL_IS_4107);
			if (D) default_ls_notation = RETRIEVE_POINTER_ls_notation(D->object_declared);
			if (default_ls_notation == NULL)
				Errors__fatal("Unable to locate notation 'InwebClassic' for literate programs");
		}
		return default_ls_notation;
	}
}

#line 125 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__write_known_notations(OUTPUT_STREAM, ls_web *W) {
	WRITE("I can see the following literate programming notations:\n\n");
	WCL__write_sorted_list_of_resources(OUT, W, NOTATION_WCLTYPE);
}

#line 133 "inweb/literate-module/Chapter 2/Web Notations.w"
ls_notation *WebNotation__guess_from_filename(ls_web *W, filename *F) {
	TEMPORARY_TEXT(extension)
	TEMPORARY_TEXT(penultimate_extension)
	Filenames__write_final_extension(extension, F);
	Filenames__write_penultimate_extension(penultimate_extension, F);
	ls_notation *result = NULL;
	linked_list *L = WCL__list_resources(W?(W->declaration):NULL, NOTATION_WCLTYPE, NULL);
	wcl_declaration *D;
	LOOP_OVER_LINKED_LIST(D, wcl_declaration, L) {
		ls_notation *T = RETRIEVE_POINTER_ls_notation(D->object_declared);
		text_stream *ext;
		LOOP_OVER_LINKED_LIST(ext, text_stream, T->recognised_filename_extensions)
			if (Str__begins_with(ext, TL_IS_4108)) {
				if ((Str__len(penultimate_extension) > 0) && (Str__ends_with(ext, extension))) {
					result = T;
					goto DoubleBreak;
				}
			} else if (Str__eq_insensitive(ext, extension)) {
				result = T;
				goto DoubleBreak;
			}
	}
	DoubleBreak: ;
	DISCARD_TEXT(penultimate_extension)
	DISCARD_TEXT(extension)
	return result;
}

#line 168 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__adopt_for_web(ls_web *W, ls_notation *ntn) {
	if (W->web_notation != ntn) {
		W->web_notation = ntn;
		if (ntn) Bibliographic__set_datum(W, TL_IS_4109, ntn->name);
	}
}

#line 182 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__adapt_to_conventions(ls_notation *ntn, linked_list *C) {
	WebNotation__set_markers(ntn, NAMED_HOLONS_NTNMARKER,
		Conventions__get_textual_from(C, HOLON_NAME_SYNTAX_LSCONVENTION),
		Conventions__get_textual2_from(C, HOLON_NAME_SYNTAX_LSCONVENTION));
	WebNotation__set_markers(ntn, FILE_NAMED_HOLONS_NTNMARKER,
		Conventions__get_textual_from(C, FILE_HOLON_NAME_SYNTAX_LSCONVENTION),
		Conventions__get_textual2_from(C, FILE_HOLON_NAME_SYNTAX_LSCONVENTION));
	WebNotation__set_markers(ntn, VERBATIM_CODE_NTNMARKER,
		Conventions__get_textual_from(C, VERBATIM_LSCONVENTION),
		Conventions__get_textual2_from(C, VERBATIM_LSCONVENTION));
	WebNotation__set_markers(ntn, METADATA_IN_STRINGS_NTNMARKER,
		Conventions__get_textual_from(C, METADATA_IN_STRINGS_SYNTAX_LSCONVENTION),
		Conventions__get_textual2_from(C, METADATA_IN_STRINGS_SYNTAX_LSCONVENTION));
	WebNotation__set_markers(ntn, PARAGRAPH_TAGS_NTNMARKER,
		Conventions__get_textual_from(C, TAGS_SYNTAX_LSCONVENTION),
		Conventions__get_textual2_from(C, TAGS_SYNTAX_LSCONVENTION));

	ntn->footnotes_in_commentary =
		Conventions__get_int_from(C, FOOTNOTES_LSCONVENTION);
	ntn->holons_trimmed_above =
		Conventions__get_int_from(C, HOLONS_ARE_TRIMMED_ABOVE_LSCONVENTION);
	ntn->holons_trimmed_below =
		Conventions__get_int_from(C, HOLONS_ARE_TRIMMED_BELOW_LSCONVENTION);

	LineClassifiers__reparse_patterns_with_new_conventions(ntn->main_classifier, C);
	for (int i = 0; i < NO_DEFINED_LSNROID_VALUES; i++) {
		if (ntn->residue_classifier[i])
			LineClassifiers__reparse_patterns_with_new_conventions(ntn->residue_classifier[i], C);
		if (ntn->options_classifier[i])
			LineClassifiers__reparse_patterns_with_new_conventions(ntn->options_classifier[i], C);
	}

	ntn->indexing_machine = WebIndexing__make_indexing_machine(C);
}

#line 230 "inweb/literate-module/Chapter 2/Web Notations.w"
text_stream *WebNotation__left(ls_notation *ntn, int feature) {
	if ((feature < 0) || (feature >= NO_DEFINED_NTNMARKER_VALUES))
		internal_error("feature out of range");
	return ntn->left_marker[feature];
}

#line 236 "inweb/literate-module/Chapter 2/Web Notations.w"
text_stream *WebNotation__right(ls_notation *ntn, int feature) {
	if ((feature < 0) || (feature >= NO_DEFINED_NTNMARKER_VALUES))
		internal_error("feature out of range");
	return ntn->right_marker[feature];
}

#line 242 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__set_markers(ls_notation *ntn, int feature, text_stream *left, text_stream *right) {
	ntn->left_marker[feature] = Str__duplicate(left);
	ntn->right_marker[feature] = Str__duplicate(right);
}

#line 247 "inweb/literate-module/Chapter 2/Web Notations.w"
int WebNotation__has_nonempty_markers(ls_notation *ntn, int feature) {
	if ((Str__len(ntn->left_marker[feature]) > 0) &&
		(Str__len(ntn->right_marker[feature]) > 0)) return TRUE;
	return FALSE;
}

#line 253 "inweb/literate-module/Chapter 2/Web Notations.w"
int WebNotation__supports_named_holons(ls_notation *ntn) {
	return WebNotation__has_nonempty_markers(ntn, NAMED_HOLONS_NTNMARKER);
}

#line 257 "inweb/literate-module/Chapter 2/Web Notations.w"
int WebNotation__supports_verbatim_material(ls_notation *ntn) {
	return WebNotation__has_nonempty_markers(ntn, VERBATIM_CODE_NTNMARKER);
}

#line 261 "inweb/literate-module/Chapter 2/Web Notations.w"
int WebNotation__supports_file_named_holons(ls_notation *ntn) {
	return WebNotation__has_nonempty_markers(ntn, FILE_NAMED_HOLONS_NTNMARKER);
}

#line 265 "inweb/literate-module/Chapter 2/Web Notations.w"
int WebNotation__supports_metadata_in_strings(ls_notation *ntn) {
	return WebNotation__has_nonempty_markers(ntn, METADATA_IN_STRINGS_NTNMARKER);
}

#line 269 "inweb/literate-module/Chapter 2/Web Notations.w"
int WebNotation__supports_paragraph_tags(ls_notation *ntn) {
	return WebNotation__has_nonempty_markers(ntn, PARAGRAPH_TAGS_NTNMARKER);
}

#line 284 "inweb/literate-module/Chapter 2/Web Notations.w"
int WebNotation__commentary_markup(ls_web *W) {
	if (W == NULL) return SIMPLIFIED_COMMENTARY_MARKUPCHOICE;
	return Conventions__get_int(W, COMMENTARY_MARKUP_LSCONVENTION);
}

#line 289 "inweb/literate-module/Chapter 2/Web Notations.w"
markdown_variation *WebNotation__commentary_variation(ls_web *W) {
	int markup = WebNotation__commentary_markup(W);
	switch (markup) {
		case SIMPLIFIED_COMMENTARY_MARKUPCHOICE:
			return MarkdownVariations__simplified_Inweb_flavoured_Markdown();
		case MARKDOWN_COMMENTARY_MARKUPCHOICE:
			return MarkdownVariations__Inweb_flavoured_Markdown();
		case TEX_COMMENTARY_MARKUPCHOICE:
			return MarkdownVariations__TeX_flavoured_Markdown();
	}
	internal_error("unsupported commentary variation");
}

#line 306 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__read_definitions(pathname *P) {
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) {
			filename *F = Filenames__in(P, leafname);
			WebNotation__read_definition(F);
		}
	}
}

#line 320 "inweb/literate-module/Chapter 2/Web Notations.w"
ls_notation *WebNotation__read_definition(filename *F) {
	wcl_declaration *D = WCL__read_just_one(F, NOTATION_WCLTYPE);
	if (D == NULL) return NULL;
	return RETRIEVE_POINTER_ls_notation(D->object_declared);
}

#line 336 "inweb/literate-module/Chapter 2/Web Notations.w"
ls_notation *WebNotation__parse_declaration(wcl_declaration *D) {
	ls_notation *ntn = WebNotation__new(TL_IS_4110);
	ntn->declaration = D;
	
{
#line 361 "inweb/literate-module/Chapter 2/Web Notations.w"
	text_file_position tfp = D->body_position;
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
		TEMPORARY_TEXT(line)
		Str__copy(line, L);
		WebNotation__read_definition_line(line, &tfp, (void *) ntn);
		DISCARD_TEXT(line);
		tfp.line_count++;
	}
	if ((ntn->c_stanza) || (ntn->p_stanza)) {
		WCL__error(ntn->declaration, &tfp, TL_IS_4112);
	}

}
#line 339 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	D->object_declared = STORE_POINTER_ls_notation(ntn);
	if (Str__eq(ntn->name, TL_IS_4111)) {
		ntn->name = Str__duplicate(D->name);
		if (Str__len(ntn->name) == 0) {
			static int nameless_notations = 0;
			nameless_notations++;
			Str__clear(ntn->name);
			WRITE_TO(ntn->name, "NamelessNotation");
			if (nameless_notations > 1) WRITE_TO(ntn->name, "%d", nameless_notations);
		}
	} else if (WCL__check_name(D, ntn->name) == FALSE) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "language has two different names, '%S' and '%S'",
			D->name, ntn->name);
		WCL__error(D, &(D->declaration_position), msg);
		DISCARD_TEXT(msg)
	}
	return ntn;
}

#line 377 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__read_definition_line(text_stream *line, text_file_position *tfp, void *v_state) {
	ls_notation *ntn = (ls_notation *) v_state;
	Str__trim_white_space(line);
	text_stream *error = WebNotation__apply_definition_line(ntn, line);
	if (Str__len(error) > 0) WCL__error(ntn->declaration, tfp, error);
}

#line 394 "inweb/literate-module/Chapter 2/Web Notations.w"
text_stream *WebNotation__apply_definition_line(ls_notation *ntn, text_stream *cmd) {
	text_stream *error = NULL;
	match_results mr = Regexp__create_mr();
	if (Str__is_whitespace(cmd)) 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 397 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	if ((ntn->c_stanza) || (ntn->p_stanza)) {
		
{
#line 472 "inweb/literate-module/Chapter 2/Web Notations.w"
	if (Regexp__match(&mr, cmd, U"end")) {
		ntn->c_stanza = NULL; ntn->p_stanza = NULL;
		
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 474 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (ntn->c_stanza) {
		if (Regexp__match(&mr, cmd, U"(%c*?) ==> (%c*)")) {
			error = LineClassifiers__parse_rule(ntn->c_stanza, mr.exp[0], mr.exp[1]);
		} else if (Regexp__match(&mr, cmd, U" *==> (%c*)")) {
			error = LineClassifiers__parse_rule(ntn->c_stanza, NULL, mr.exp[0]);
		} else {
			error = Str__new();
			WRITE_TO(error, "not a grammar line: '%S'", cmd);
		}
		
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 485 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (ntn->p_stanza) {
		if (Regexp__match(&mr, cmd, U"(%c*?) ==> (%c*)")) {
			error = WebNotation__add_rewrite(ntn, ntn->p_stanza, mr.exp[0], mr.exp[1]);
		} else {
			error = Str__new();
			WRITE_TO(error, "not a process line: '%S'", cmd);
		}
		
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 494 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}

}
#line 399 "inweb/literate-module/Chapter 2/Web Notations.w"

	} else {
		
{
#line 411 "inweb/literate-module/Chapter 2/Web Notations.w"
	if (Regexp__match(&mr, cmd, U"preprocess")) {
		ntn->p_stanza = ntn->preprocessor; 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 412 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"postprocess")) {
		ntn->p_stanza = ntn->postprocessor; 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 415 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"process code")) {
		ntn->p_stanza = ntn->code_preprocessor; 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 418 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"postprocess code")) {
		ntn->p_stanza = ntn->code_postprocessor; 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 421 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"process commentary")) {
		ntn->p_stanza = ntn->commentary_preprocessor; 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 424 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"postprocess commentary")) {
		ntn->p_stanza = ntn->commentary_postprocessor; 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 427 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}

}
#line 401 "inweb/literate-module/Chapter 2/Web Notations.w"
;
		
{
#line 431 "inweb/literate-module/Chapter 2/Web Notations.w"
	if (Regexp__match(&mr, cmd, U"classify")) {
		ntn->c_stanza = ntn->main_classifier; 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 432 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"residue of (%C+)")) {
		int R = LineClassifiers__outcome_by_name(mr.exp[0]);
		if (R == NO_LSNROID) {
			error = Str__new();
			WRITE_TO(error, "unknown outcome '%S'", mr.exp[0]);
		} else {
			ntn->c_stanza = ntn->residue_classifier[R];
		}
		
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 442 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"options of (%C+)")) {
		int R = LineClassifiers__outcome_by_name(mr.exp[0]);
		if (R == NO_LSNROID) {
			error = Str__new();
			WRITE_TO(error, "unknown outcome '%S'", mr.exp[0]);
		} else {
			ntn->c_stanza = ntn->options_classifier[R];
		}
		
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 452 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}

}
#line 402 "inweb/literate-module/Chapter 2/Web Notations.w"
;
		
{
#line 456 "inweb/literate-module/Chapter 2/Web Notations.w"
	if (Regexp__match(&mr, cmd, U"name \"(%C+)\"")) {
		ntn->name = Str__duplicate(mr.exp[0]); 
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 457 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"recognise (.%C+)")) {
		text_stream *ext = Str__duplicate(mr.exp[0]);
		ADD_TO_LINKED_LIST(ext, text_stream, ntn->recognised_filename_extensions);
		
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 462 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	if (Regexp__match(&mr, cmd, U"end")) {
		error = TL_IS_4113;
		
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 466 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}

}
#line 403 "inweb/literate-module/Chapter 2/Web Notations.w"
;
	}
	error = Str__new();
	WRITE_TO(error, "unknown inweb notation command '%S'", cmd);
	
{
#line 500 "inweb/literate-module/Chapter 2/Web Notations.w"
	Regexp__dispose_of(&mr);
	return error;

}
#line 407 "inweb/literate-module/Chapter 2/Web Notations.w"
;
}

#line 508 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__resolve_declaration(wcl_declaration *D) {
	Conventions__set_level(D, NOTATION_LSCONVENTIONLEVEL);
}

#line 522 "inweb/literate-module/Chapter 2/Web Notations.w"
notation_rewriting_machine *WebNotation__new_machine(void) {
	notation_rewriting_machine *nrm = CREATE(notation_rewriting_machine);
	nrm->base_state = FSM__new_state(TL_IS_4114);
	nrm->fsm = FSM__new_machine(nrm->base_state);
	return nrm;
}

#line 543 "inweb/literate-module/Chapter 2/Web Notations.w"
text_stream *WebNotation__add_rewrite(ls_notation *ntn, notation_rewriting_machine *nrm,
	text_stream *from, text_stream *to) {
	if (nrm == NULL) internal_error("no fsm");
	text_stream *error = NULL;
	notation_rewriter *nr = CREATE(notation_rewriter);
	nr->from = Str__duplicate(from);
	nr->to = Str__new();
	for (int i=0; i<Str__len(to); i++) {
		if (Str__includes_at(to, i, TL_IS_4115)) {
			PUT_TO(nr->to, ' ');
			i += 6;
		} else if (Str__includes_at(to, i, TL_IS_4116)) {
			i += 8;
		} else if (Str__includes_at(to, i, TL_IS_4117)) {
			PUT_TO(nr->to, '\t');
			i += 5;
		} else if (Str__includes_at(to, i, TL_IS_4118)) {
			PUT_TO(nr->to, '<');
			i += 11;
		} else if (Str__includes_at(to, i, TL_IS_4119)) {
			PUT_TO(nr->to, '>');
			i += 12;
		} else {
			PUT_TO(nr->to, Str__get_at(to, i));
		}
	}

	FSM__add_transition_spelling_out_with_events_and_parameter(nrm->base_state, from,
		nrm->base_state, NO_FSMEVENT, INWEB_REWRITE_FSMEVENT, STORE_POINTER_notation_rewriter(nr));
	return error;
}

#line 578 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__rewrite(OUTPUT_STREAM, text_stream *text, notation_rewriting_machine *nrm) {
	FSM__reset_machine(nrm->fsm);
	for (int i=0; i<Str__len(text); i++) {
		inchar32_t c = Str__get_at(text, i);
		PUT(c);
		int event = FSM__cycle_machine(nrm->fsm, c, NULL);
		if (event == INWEB_REWRITE_FSMEVENT) {
			general_pointer parameter = FSM__get_last_parameter(nrm->fsm);
			notation_rewriter *nr = RETRIEVE_POINTER_notation_rewriter(parameter);
			int backspace = Str__len(nr->from);
			Str__truncate(OUT, Str__len(OUT) - backspace);
			WRITE("%S", nr->to);
		}
	}
}

#line 597 "inweb/literate-module/Chapter 2/Web Notations.w"
void WebNotation__postprocess(text_stream *text, ls_notation *ntn) {
	if (Str__len(text) == 0) return;
	TEMPORARY_TEXT(processed)
	WebNotation__rewrite(processed, text, ntn->postprocessor);
	if (Str__ne(processed, text)) { Str__clear(text); Str__copy(text, processed); }
	DISCARD_TEXT(processed)
}

#line 39 "inweb/literate-module/Chapter 2/Holons.w"
ls_holon *Holons__new(ls_web *W, ls_chunk *chunk, text_stream *holon_name, int addendum,
	int file_form, text_stream *file_path, ls_holon_namespace *ns, int bitmap, ls_notation *ntn,
	programming_language *pl) {
	if (chunk == NULL) internal_error("loose holon");
	if (bitmap & TANGLEDTOHOLON_LSNROBIT) file_form = TRUE;
	ls_holon *holon = CREATE(ls_holon);
	holon->main_holon = FALSE;
	holon->top_level = TRUE;
	holon->webwide = FALSE;
	holon->placed_early = FALSE;
	holon->placed_very_early = FALSE;
	holon->placed_late = FALSE;
	holon->placed_very_late = FALSE;
	holon->holon_name = NULL;
	if (Str__len(holon_name) > 0) {
		if (file_form == FALSE) holon->top_level = FALSE;
		holon->holon_name = Str__duplicate(holon_name);
	}
	holon->holon_name_as_markdown = NULL;
	holon->holon_usages = NEW_LINKED_LIST(holon_usage);
	holon->corresponding_chunk = chunk;
	holon->corresponding_chunk->code_excerpt = CodeExcerpts__new();
	holon->addendum = addendum;
	holon->addendum_to = NULL;
	holon->addenda = NEW_LINKED_LIST(ls_holon);
	holon->file_form = file_form;
	holon->file_path = NULL;
	holon->holon_language = NULL;
	if (file_form) {
		if (Str__len(file_path) > 0)
			holon->file_path = Str__duplicate(file_path);
		else
			holon->file_path = Str__duplicate(holon_name);

		filename *F = Filenames__in(NULL, holon->file_path);
		holon->holon_language = Languages__guess_from_filename(W, F, 1);
		if (holon->holon_language == NULL)
			holon->holon_language = Languages__find(W, TL_IS_4120);
	}

	if (bitmap & WEBWIDEHOLON_LSNROBIT)   { holon->webwide = TRUE; }
	if (bitmap & VERYEARLYHOLON_LSNROBIT) { holon->placed_very_early = TRUE; holon->top_level = TRUE; }
	if (bitmap & EARLYHOLON_LSNROBIT)     { holon->placed_early = TRUE; holon->top_level = TRUE; }
	if (bitmap & LATEHOLON_LSNROBIT)      { holon->placed_late = TRUE; holon->top_level = TRUE; }
	if (bitmap & VERYLATEHOLON_LSNROBIT ) { holon->placed_very_late = TRUE; holon->top_level = TRUE; }

	LiterateSource__process_chunk(chunk, ntn->code_preprocessor);
	CodeExcerpts__parse(ns, holon->corresponding_chunk->code_excerpt,
		holon->corresponding_chunk->first_line, NULL, ntn, pl);
	Holons__declare_in_namespace(holon, ns);

	return holon;
}

#line 103 "inweb/literate-module/Chapter 2/Holons.w"
ls_holon_namespace *Holons__new_namespace(ls_web *W, ls_unit *owner) {
	ls_holon_namespace *ns = CREATE(ls_holon_namespace);
	ns->owning_web = W;
	ns->owner = owner;
	if ((W == NULL) && (owner == NULL)) internal_error("lost holon namespace");
	ns->names = Dictionaries__new(128, FALSE);
	ns->holons = NEW_LINKED_LIST(ls_holon);
	ns->expansion_names = Dictionaries__new(128, FALSE);
	ns->unabbreviated_names = NEW_LINKED_LIST(text_stream);
	ns->contains_Main = FALSE;
	return ns;
}

#line 116 "inweb/literate-module/Chapter 2/Holons.w"
ls_holon_namespace *Holons__superior(ls_holon_namespace *ns) {
	if (ns->owner == NULL) return NULL; 
	if (ns->owning_web) return ns->owning_web->global_holon_namespace;
	return NULL;
}

#line 122 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__declare_in_namespace(ls_holon *holon, ls_holon_namespace *ns) {
	int mc = 0;
	text_stream *un = Holons__unabbreviate_name(holon->holon_name, ns, &mc);
	if (mc == 0) {
		text_stream *message = Str__new();
		WRITE_TO(message, "holon name '%S' looks like an abbreviation, but matches nothing previous", holon->holon_name);
		WebErrors__record_at(message, holon->corresponding_chunk->onset_line);
		return;
	}
	if (mc > 1) {
		text_stream *message = Str__new();
		WRITE_TO(message, "holon name '%S' looks like an abbreviation, but matches %d different previous names", holon->holon_name, mc);
		WebErrors__record_at(message, holon->corresponding_chunk->onset_line);
		return;
	}
	if (un != holon->holon_name) holon->holon_name = Str__duplicate(un);

	ls_holon_namespace *gns = Holons__superior(ns);
	if (Str__len(holon->holon_name) > 0) {
		if ((Str__eq_insensitive(holon->holon_name, TL_IS_4121)) && (holon->addendum == FALSE)) {
			if ((LinkedLists__len(ns->holons) > 0) ||
				((gns) && (LinkedLists__len(gns->holons) > 0))) {
				WebErrors__record_at(
					TL_IS_4122,
					holon->corresponding_chunk->first_line);
			} else {
				holon->main_holon = TRUE;
				holon->top_level = TRUE;
				holon->webwide = TRUE;
			}
		}

		TEMPORARY_TEXT(err)
		ls_holon *existing = Holons__find_holon(holon->holon_name, ns, (holon->addendum == TRUE)?TRUE:FALSE, err);
		if (existing) {
			if (holon->addendum == NOT_APPLICABLE) holon->addendum = TRUE;
			if (holon->addendum) {
				holon->addendum_to = existing;
				holon->file_form = existing->file_form;
				ADD_TO_LINKED_LIST(holon, ls_holon, existing->addenda);
				
{
#line 195 "inweb/literate-module/Chapter 2/Holons.w"
	Holons__add_to_namespace(holon, ns);
	if ((gns) && (holon->webwide)) Holons__add_to_namespace(holon, gns);

}
#line 162 "inweb/literate-module/Chapter 2/Holons.w"
;
			} else {
				text_stream *message = Str__new();
				WRITE_TO(message, "duplicate holon name '%S'", holon->holon_name);
				WebErrors__record_at(message, holon->corresponding_chunk->onset_line);
			}
		} else {
			if (holon->addendum == NOT_APPLICABLE) holon->addendum = FALSE;
			if (Str__len(err) > 0) {
				WebErrors__record_at(err, holon->corresponding_chunk->first_line);
			} else if (holon->addendum == TRUE) {
				text_stream *message = Str__new();
				WRITE_TO(message,
					"holon says it is an addendum to '%S', but that has not been defined yet",
					holon->holon_name);
				WebErrors__record_at(message, holon->corresponding_chunk->onset_line);
			} else {
				
{
#line 195 "inweb/literate-module/Chapter 2/Holons.w"
	Holons__add_to_namespace(holon, ns);
	if ((gns) && (holon->webwide)) Holons__add_to_namespace(holon, gns);

}
#line 179 "inweb/literate-module/Chapter 2/Holons.w"
;
			}
		}
		DISCARD_TEXT(err)
	} else {
		if ((ns->contains_Main) || ((gns) && (gns->contains_Main))) {
			WebErrors__record_at(
				TL_IS_4123,
				holon->corresponding_chunk->onset_line);
		} else {
			
{
#line 195 "inweb/literate-module/Chapter 2/Holons.w"
	Holons__add_to_namespace(holon, ns);
	if ((gns) && (holon->webwide)) Holons__add_to_namespace(holon, gns);

}
#line 189 "inweb/literate-module/Chapter 2/Holons.w"
;
		}
	}
}

#line 199 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__add_to_namespace(ls_holon *holon, ls_holon_namespace *ns) {
	if ((Str__len(holon->holon_name) > 0) && (holon->addendum == FALSE)) {
		if (holon->main_holon) ns->contains_Main = TRUE;
		Dictionaries__create(ns->names, holon->holon_name);
		Dictionaries__write_value(ns->names, holon->holon_name, holon);
		Holons__add_un_to_namespace(holon->holon_name, holon, ns);
	}
	ADD_TO_LINKED_LIST(holon, ls_holon, ns->holons);
}

#line 209 "inweb/literate-module/Chapter 2/Holons.w"
int Holons__abbreviated(text_stream *name) {
	if (Str__ends_with(name, TL_IS_4124)) return TRUE;
	return FALSE;
}

#line 214 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__sanitise_name(OUTPUT_STREAM, text_stream *name) {
	int i = 0;
	while ((i < Str__len(name)) && (Characters__is_whitespace(Str__get_at(name, i)))) i++;
	while (i < Str__len(name)) {
		if (Characters__is_whitespace(Str__get_at(name, i))) {
			while ((i+1 < Str__len(name)) && (Characters__is_whitespace(Str__get_at(name, i+1)))) i++;
			if (i+1 < Str__len(name)) PUT(' ');
		} else {
			PUT(Str__get_at(name, i));
		}
		i++;
	}
}

#line 228 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__add_un_to_namespace(text_stream *name, ls_holon *from, ls_holon_namespace *ns) {
	dict_entry *de = Dictionaries__find(ns->expansion_names, name);
	if (de == NULL) {
		Dictionaries__create(ns->expansion_names, name);
		Dictionaries__write_value(ns->expansion_names, name, from);
		text_stream *copy = Str__duplicate(name);
		ADD_TO_LINKED_LIST(copy, text_stream, ns->unabbreviated_names);
	}
}

#line 238 "inweb/literate-module/Chapter 2/Holons.w"
text_stream *Holons__unabbreviate_name(text_stream *name, ls_holon_namespace *ns, int *mc) {
	if (Holons__abbreviated(name)) {
		int N = Str__len(name) - 3, matches = 0;
		text_stream *un, *match = NULL;
		LOOP_OVER_LINKED_LIST(un, text_stream, ns->unabbreviated_names) {
			int failed = FALSE;
			for (int i=0; i<N; i++)
				if (Str__get_at(name, i) != Str__get_at(un, i)) {
					failed = TRUE; break;
				}
			if (failed == FALSE) {
				match = un; matches++;
			}
		}
		*mc = matches;
		if (matches == 1) return match;
		return NULL;
	} else {
		*mc = 1; return name;
	}
}

#line 263 "inweb/literate-module/Chapter 2/Holons.w"
ls_holon *Holons__find_holon(text_stream *name, ls_holon_namespace *ns,
	int allow_globals, text_stream *err) {
	while (ns) {
		if (Str__len(name) > 0) 
{
#line 274 "inweb/literate-module/Chapter 2/Holons.w"
	if (Holons__abbreviated(name)) {
		if ((ns->owning_web) &&
			(Conventions__get_int(ns->owning_web, HOLONS_CAN_BE_ABBREVIATED_LSCONVENTION)
				== NO_ABBREVCHOICE)) {
			WRITE_TO(err, "'%S' can't be used, because 'holons cannot be abbreviated' is in force", name);
			return NULL;
		}
	}
	int mc = 0;
	text_stream *search_name = Holons__unabbreviate_name(name, ns, &mc);
	if (mc > 1) {
		text_stream *un;
		LOOP_OVER_LINKED_LIST(un, text_stream, ns->unabbreviated_names) {
			PRINT("%S\n", un);
		}
		WRITE_TO(err, "'%S' is too abbreviated: it might mean %d different holons", name, mc);
		return NULL;
	}
	if (mc > 0) {
		dict_entry *de = Dictionaries__find(ns->names, search_name);
		if (de) return (ls_holon *) Dictionaries__value_for_entry(de);
	}

}
#line 266 "inweb/literate-module/Chapter 2/Holons.w"
;
		if (allow_globals == FALSE) break;
		ns = Holons__superior(ns);
	}
	return NULL;
}

#line 300 "inweb/literate-module/Chapter 2/Holons.w"
text_stream *Holons__external_filename(ls_holon *holon) {
	if ((holon == NULL) || (holon->file_form == FALSE)) return NULL;
	return holon->file_path;
}

#line 319 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__scan(ls_holon_namespace *ns) {
	linked_list *holon_list = ns->holons;
	ls_holon *holon;
	holon_splice *hs;
	LOOP_OVER_LINKED_LIST(holon, ls_holon, holon_list)
		LOOP_OVER_HOLON_DEFINITION(hs, holon)
			if ((hs->type == EXPANSION_LSHST) ||
				(hs->type == FILE_EXPANSION_LSHST))
				
{
#line 344 "inweb/literate-module/Chapter 2/Holons.w"
	TEMPORARY_TEXT(err)
	TEMPORARY_TEXT(sanitised)
	Holons__sanitise_name(sanitised, hs->texts[0]);
	Str__clear(hs->texts[0]); Str__copy(hs->texts[0], sanitised);
	DISCARD_TEXT(sanitised)

	ls_holon *expansion = Holons__find_holon(hs->texts[0], ns, TRUE, err);
	if (expansion) {
		if ((hs->type == FILE_EXPANSION_LSHST) && (expansion->file_form == FALSE)) {
			text_stream *message = Str__new();
			WRITE_TO(message, "you used the filename form of holon '%S', but it is not a file holon",
				hs->texts[0]);
			WebErrors__record_at(message, hs->line);
		} else if ((hs->type != FILE_EXPANSION_LSHST) && (expansion->file_form)) {
			text_stream *message = Str__new();
			WRITE_TO(message, "you used the non-file way to refer to holon '%S', but it is a file holon",
				hs->texts[0]);
			WebErrors__record_at(message, hs->line);
		} else {
			hs->expansion = expansion;
		}
	} else {
		if (Str__len(err) > 0) {
			WebErrors__record_at(err, hs->line);
		} else {
			text_stream *message = Str__new();
			WRITE_TO(message, "no such holon as '%S'", hs->texts[0]);
			WebErrors__record_at(message, hs->line);
		}
	}
	hs->texts[0] = NULL;
	hs->type = EXPANSION_LSHST;
	DISCARD_TEXT(err)

}
#line 327 "inweb/literate-module/Chapter 2/Holons.w"
;

	LOOP_OVER_LINKED_LIST(holon, ls_holon, holon_list)
		LOOP_OVER_HOLON_DEFINITION(hs, holon)
			if ((hs->type == EXPANSION_LSHST) ||
				(hs->type == FILE_EXPANSION_LSHST)) {
				ls_holon *expansion = hs->expansion;
				if (expansion) {
					if ((expansion->placed_very_early) || (expansion->placed_early) ||
						(expansion->placed_late) || (expansion->placed_very_late))
						WebErrors__record_at(TL_IS_4125, hs->line);
					
{
#line 390 "inweb/literate-module/Chapter 2/Holons.w"
	holon_usage *hu;
	ls_paragraph *user = holon->corresponding_chunk->owner;
	if (holon->addendum_to) user = holon->addendum_to->corresponding_chunk->owner;
	LOOP_OVER_LINKED_LIST(hu, holon_usage, expansion->holon_usages)
		if (hu->used_in_paragraph == user)
			break;
	if (hu == NULL) {
		hu = CREATE(holon_usage);
		hu->used_in_paragraph = user;
		hu->multiplicity = 0;
		ADD_TO_LINKED_LIST(hu, holon_usage, expansion->holon_usages);
	}
	hu->multiplicity++;

}
#line 338 "inweb/literate-module/Chapter 2/Holons.w"
;
				}
			}
}

#line 381 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__vet_usage(ls_unit *lsu) {
	ls_holon_namespace *ns = lsu->local_holon_namespace;
	linked_list *holon_list = ns->holons;
	
{
#line 408 "inweb/literate-module/Chapter 2/Holons.w"
	ls_holon *holon;
	LOOP_OVER_LINKED_LIST(holon, ls_holon, holon_list) {
		if ((holon->top_level == FALSE) &&
			(LinkedLists__len(holon->holon_usages) == 0) &&
			(holon->addendum_to == NULL) &&
			(holon->file_form == FALSE)) {
			text_stream *message = Str__new();
			WRITE_TO(message, "unused holon '%S'", holon->holon_name);
			WebErrors__record_warning_at(message, holon->corresponding_chunk->onset_line);
		}
	}

}
#line 384 "inweb/literate-module/Chapter 2/Holons.w"
;
	
{
#line 421 "inweb/literate-module/Chapter 2/Holons.w"
	ls_holon *holon;
	LOOP_OVER_LINKED_LIST(holon, ls_holon, holon_list) {
		if ((holon->top_level == FALSE) &&
			(holon->addendum_to == NULL)) {
			if (Holons__traverse_terminated_safely(holon, holon, 0) == FALSE) {
				text_stream *message = Str__new();
				WRITE_TO(message, "holon '%S' tries to include itself", holon->holon_name);
				WebErrors__record_at(message, holon->corresponding_chunk->onset_line);
			}
		}
	}

}
#line 385 "inweb/literate-module/Chapter 2/Holons.w"
;
	Holons__number_paragraphs(lsu);
}

#line 434 "inweb/literate-module/Chapter 2/Holons.w"
int Holons__traverse_terminated_safely(ls_holon *holon, ls_holon *forbidden, int depth) {
	if ((depth > 0) && (holon == forbidden)) return FALSE;
	holon_usage *hu;
	LOOP_OVER_LINKED_LIST(hu, holon_usage, holon->holon_usages) {
		ls_holon *user = hu->used_in_paragraph->holon;
		if (user == NULL) internal_error("I seem to have misunderstood");
		if (Holons__traverse_terminated_safely(user, forbidden, depth+1) == FALSE)
			return FALSE;
	}
	return TRUE;
}

#line 450 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__number_paragraphs(ls_unit *lsu) {
	if ((lsu->context) &&
		(Conventions__get_int(lsu->context, PARAGRAPHS_NUMBERED_SEQUENTIALLY_LSCONVENTION)))
		
{
#line 465 "inweb/literate-module/Chapter 2/Holons.w"
	int N = 0;
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		N++;
		par->paragraph_number = Str__new();
		WRITE_TO(par->paragraph_number, "%d", N);
	}

}
#line 453 "inweb/literate-module/Chapter 2/Holons.w"

	else
		
{
#line 481 "inweb/literate-module/Chapter 2/Holons.w"
	linked_list *holon_list = lsu->local_holon_namespace->holons;
	
{
#line 489 "inweb/literate-module/Chapter 2/Holons.w"
	ls_holon *holon;
	LOOP_OVER_LINKED_LIST(holon, ls_holon, holon_list) {
		if ((holon->top_level == FALSE) && (holon->addendum_to == NULL)) {
			ls_paragraph *par = holon->corresponding_chunk->owner;
			holon_usage *hu;
			LOOP_OVER_LINKED_LIST(hu, holon_usage, holon->holon_usages)
				if ((par != hu->used_in_paragraph) &&
					(hu->used_in_paragraph->owning_unit == par->owning_unit)) {
					Holons__set_parent(par, hu->used_in_paragraph);
					break;
				}
		}
	}

}
#line 482 "inweb/literate-module/Chapter 2/Holons.w"
;
	
{
#line 504 "inweb/literate-module/Chapter 2/Holons.w"
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par)
		if (par->parent_paragraph == NULL)
			for (ls_paragraph *par2 = par; par2; par2 = par2->next_par)
				if (par2->parent_paragraph) {
					if (par2->parent_paragraph->allocation_id < par->allocation_id)
						Holons__set_parent(par, par2->parent_paragraph);
					break;
				}

}
#line 483 "inweb/literate-module/Chapter 2/Holons.w"
;
	
{
#line 514 "inweb/literate-module/Chapter 2/Holons.w"
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		par->paragraph_number = Str__new();
		par->next_child_number = 0;
	}

}
#line 484 "inweb/literate-module/Chapter 2/Holons.w"
;
	
{
#line 524 "inweb/literate-module/Chapter 2/Holons.w"
	int top_level = 1;
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par)
		if (par->parent_paragraph == NULL) {
			WRITE_TO(par->paragraph_number, "%d", top_level++);
			par->next_child_number = 1;
		} else
			Str__clear(par->paragraph_number);

}
#line 485 "inweb/literate-module/Chapter 2/Holons.w"
;
	
{
#line 533 "inweb/literate-module/Chapter 2/Holons.w"
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par)
		Holons__settle_paragraph_number(par);

}
#line 486 "inweb/literate-module/Chapter 2/Holons.w"
;

}
#line 455 "inweb/literate-module/Chapter 2/Holons.w"
;
}

#line 542 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__settle_paragraph_number(ls_paragraph *par) {
	if (Str__len(par->paragraph_number) > 0) return;
	WRITE_TO(par->paragraph_number, "X"); 
	if (par->parent_paragraph) Holons__settle_paragraph_number(par->parent_paragraph);
	if (par == par->parent_paragraph) internal_error("paragraph is its own parent");
	Str__clear(par->paragraph_number);
	WRITE_TO(par->paragraph_number, "%S.%d", par->parent_paragraph->paragraph_number,
			par->parent_paragraph->next_child_number++);
	par->next_child_number = 1;
}

#line 553 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__set_parent(ls_paragraph *of, ls_paragraph *to) {
	if (of == NULL) internal_error("no paragraph");
	if (to == of) internal_error("paragraph parent set to itself");
	of->parent_paragraph = to;
}

#line 562 "inweb/literate-module/Chapter 2/Holons.w"
void Holons__inspect_files(OUTPUT_STREAM, ls_web *W) {
	textual_table *T = NULL;
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections) {
			for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par) {
				if ((par->holon) && (par->holon->addendum == FALSE) && (par->holon->file_form)) {
					if (T == NULL) {
						T = TextualTables__new_table();
						WRITE_TO(TextualTables__next_cell(T), "file");
						WRITE_TO(TextualTables__next_cell(T), "holon name");
						WRITE_TO(TextualTables__next_cell(T), "language");
						WRITE_TO(TextualTables__next_cell(T), "where");
					}
					TextualTables__begin_row(T);
					WRITE_TO(TextualTables__next_cell(T), "%S", par->holon->file_path);
					WRITE_TO(TextualTables__next_cell(T), "%S", par->holon->holon_name);
					WRITE_TO(TextualTables__next_cell(T), "%S", par->holon->holon_language->language_name);
					text_stream *where = TextualTables__next_cell(T);
					if (W->is_page == FALSE) WRITE_TO(where, "%S:", S->sect_range);
					WRITE_TO(where, "%S", par->paragraph_number);
				}
			}
		}
	if (T) TextualTables__tabulate(STDOUT, T);
	else WRITE("This web tangles only to its own program, and produces no sidekick files\n");
}

#line 28 "inweb/literate-module/Chapter 2/Holon Syntax.w"
finite_state_machine *HolonSyntax__get(ls_notation *ntn, programming_language *pl) {
	ls_holon_scanner *sc;
	LOOP_OVER(sc, ls_holon_scanner)
		if ((sc->ntn == ntn) && (sc->pl == pl))
			return sc->machine;
	
{
#line 46 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	sc = CREATE(ls_holon_scanner);
	sc->ntn = ntn;
	sc->pl = pl;
	fsm_state *code_state = FSM__new_state(TL_IS_4127);
	fsm_state *whitespace_at_line_start_state = NULL;
	
{
#line 69 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	if ((pl) && (Str__len(pl->whole_line_comment) > 0)) {
		whitespace_at_line_start_state = FSM__new_state(TL_IS_4128);
		sc->machine = FSM__new_machine(whitespace_at_line_start_state);
		FSM__add_entry_transition(code_state, '\n', whitespace_at_line_start_state);
		FSM__add_transition(code_state, '\n', whitespace_at_line_start_state);
		FSM__add_transition(whitespace_at_line_start_state, ' ', whitespace_at_line_start_state);
		FSM__add_transition(whitespace_at_line_start_state, '\t', whitespace_at_line_start_state);
		FSM__add_transition_with_event(whitespace_at_line_start_state, 0, code_state, AGAIN_FSMEVENT);
	} else {
		sc->machine = FSM__new_machine(code_state);
	}

}
#line 51 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;
	if (pl) {
		
{
#line 133 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	if (Str__len(pl->line_comment) > 0) {
		fsm_state *lc_state = FSM__new_state(TL_IS_4132);
		FSM__add_transition_spelling_out_with_events(code_state, pl->line_comment, lc_state, NO_FSMEVENT, COMMENT_START_FSMEVENT);
		FSM__add_transition_with_event(lc_state, '\n', code_state, LINE_COMMENT_END_FSMEVENT);
	}

}
#line 53 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;
		
{
#line 143 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	if (Str__len(pl->multiline_comment_open) > 0) {
		fsm_state *mlc_state = FSM__new_state(TL_IS_4133);
		FSM__add_transition_spelling_out_with_events(code_state, pl->multiline_comment_open, mlc_state, NO_FSMEVENT, COMMENT_START_FSMEVENT);
		if (Str__eq(pl->language_name, TL_IS_4134)) {
			fsm_state *smlc_state = FSM__new_state(TL_IS_4135);
			FSM__add_transition_spelling_out(mlc_state, pl->string_literal, smlc_state);
			FSM__add_transition_spelling_out(smlc_state, pl->string_literal, mlc_state);
		}
		FSM__add_transition_spelling_out_with_events(mlc_state, pl->multiline_comment_close, code_state, NO_FSMEVENT, COMMENT_END_FSMEVENT);
	}

}
#line 54 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;
		
{
#line 155 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	if (Str__len(pl->whole_line_comment) > 0) {
		fsm_state *wlc_state = FSM__new_state(TL_IS_4136);
		FSM__add_transition_spelling_out_with_events(code_state, pl->whole_line_comment, wlc_state, NO_FSMEVENT, COMMENT_START_FSMEVENT);
		FSM__add_transition_with_event(wlc_state, '\n', code_state, LINE_COMMENT_END_FSMEVENT);
	}

}
#line 55 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;
		
{
#line 164 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	if (Str__len(pl->string_literal) > 0) {
		fsm_state *string_state = FSM__new_state(TL_IS_4137);
		FSM__add_transition_spelling_out(code_state, pl->string_literal, string_state);
		FSM__add_transition_spelling_out(string_state, pl->string_literal, code_state);
		if (WebNotation__supports_metadata_in_strings(ntn)) {
			fsm_state *smlc_state = FSM__new_state(TL_IS_4138);
			FSM__add_transition_spelling_out_with_events(string_state,
				WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER),
				smlc_state, AGAIN_FSMEVENT, COMMAND_START_FSMEVENT);
			FSM__add_transition(smlc_state, '"', code_state);
			FSM__add_transition(smlc_state, '\n', code_state);
			FSM__add_transition_spelling_out_with_events(smlc_state,
				WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER),
				string_state, AGAIN_FSMEVENT, COMMAND_END_FSMEVENT);
		}
		if (Str__len(pl->string_literal_escape) > 0) {
			fsm_state *escape_state = FSM__new_state_from(string_state);
			FSM__add_transition_spelling_out(string_state, pl->string_literal_escape, escape_state);
			FSM__add_transition(escape_state, 0, string_state);
		}
	}

}
#line 56 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;
		
{
#line 193 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	if (Str__len(pl->character_literal) > 0) {
		fsm_state *char_state = FSM__new_state(TL_IS_4139);
		FSM__add_transition_spelling_out(code_state, pl->character_literal, char_state);
		FSM__add_transition_spelling_out(char_state, pl->character_literal, code_state);
		FSM__add_transition(char_state, '\n', code_state);
		if (Str__len(pl->character_literal_escape) > 0) {
			fsm_state *escape_state = FSM__new_state_from(char_state);
			FSM__add_transition_spelling_out(char_state, pl->character_literal_escape, escape_state);
			FSM__add_transition(escape_state, 0, char_state);
		}
	}

}
#line 57 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;
	}
	
{
#line 100 "inweb/literate-module/Chapter 2/Holon Syntax.w"
	if (WebNotation__supports_named_holons(ntn)) {
		fsm_state *holon_name_state = FSM__new_state(TL_IS_4129);
		FSM__add_transition_spelling_out_with_events(code_state,
			WebNotation__left(ntn, NAMED_HOLONS_NTNMARKER),
			holon_name_state, NO_FSMEVENT, NAME_START_FSMEVENT);
		FSM__add_transition_spelling_out_with_events(holon_name_state,
			WebNotation__right(ntn, NAMED_HOLONS_NTNMARKER),
			code_state, NO_FSMEVENT, NAME_END_FSMEVENT);
	}
	if (WebNotation__supports_file_named_holons(ntn)) {
		fsm_state *file_holon_name_state = FSM__new_state(TL_IS_4130);
		FSM__add_transition_spelling_out_with_events(code_state,
			WebNotation__left(ntn, FILE_NAMED_HOLONS_NTNMARKER),
			file_holon_name_state, NO_FSMEVENT, FILE_NAME_START_FSMEVENT);
		FSM__add_transition_spelling_out_with_events(file_holon_name_state,
			WebNotation__right(ntn, FILE_NAMED_HOLONS_NTNMARKER),
			code_state, NO_FSMEVENT, FILE_NAME_END_FSMEVENT);
	}
	if (WebNotation__supports_verbatim_material(ntn)) {
		fsm_state *verbatim_state = FSM__new_state(TL_IS_4131);
		FSM__add_transition_spelling_out_with_events(code_state,
			WebNotation__left(ntn, VERBATIM_CODE_NTNMARKER),
			verbatim_state, NO_FSMEVENT, VERBATIM_START_FSMEVENT);
		FSM__add_transition_spelling_out_with_events(verbatim_state,
			WebNotation__right(ntn, VERBATIM_CODE_NTNMARKER),
			code_state, NO_FSMEVENT, VERBATIM_END_FSMEVENT);
	}

}
#line 59 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;

}
#line 33 "inweb/literate-module/Chapter 2/Holon Syntax.w"
;
	#ifdef TRACE_HOLON_FSMS
	WRITE_TO(STDERR, "Created scanner for language %S with %S\n",
		(pl)?(pl->language_name):TL_IS_4126, ntn->name);
	FSM__write_fsm(STDERR, sc->machine);
	#endif
	return sc->machine;
}

#line 12 "inweb/literate-module/Chapter 2/Code Excerpts.w"
ls_code_excerpt *CodeExcerpts__new(void) {
	ls_code_excerpt *ex = CREATE(ls_code_excerpt);
	ex->splice_list = NEW_LINKED_LIST(holon_splice);
	return ex;
}

#line 46 "inweb/literate-module/Chapter 2/Code Excerpts.w"
holon_splice *CodeExcerpts__new_splice(ls_code_excerpt *ex, ls_line *lst, int type) {
	holon_splice *hs = CREATE(holon_splice);
	hs->type = type;
	hs->expansion = NULL;
	for (int i=0; i<3; i++) hs->texts[i] = NULL;
	hs->comment_as_markdown = NULL;
	hs->line = lst;
	ADD_TO_LINKED_LIST(hs, holon_splice, ex->splice_list);
	return hs;
}

#line 57 "inweb/literate-module/Chapter 2/Code Excerpts.w"
holon_splice *CodeExcerpts__new_code_splice(ls_code_excerpt *ex, ls_line *lst, text_stream *text, int from, int to) {
	holon_splice *hs = CodeExcerpts__new_splice(ex, lst, CODE_LSHST);
	hs->texts[0] = Str__new();
	for (int i=from; i<=to; i++) PUT_TO(hs->texts[0], Str__get_at(text, i));
	return hs;
}

#line 67 "inweb/literate-module/Chapter 2/Code Excerpts.w"
text_stream *CodeExcerpts__line_code(ls_line *lst) {
	return lst->classification.operand1;
}

#line 71 "inweb/literate-module/Chapter 2/Code Excerpts.w"
text_stream *CodeExcerpts__splice_code(holon_splice *hs) {
	return CodeExcerpts__line_code(hs->line);
}

#line 78 "inweb/literate-module/Chapter 2/Code Excerpts.w"
ls_code_excerpt *CodeExcerpts__from_illiterate_uncommented_code(text_stream *raw, ls_line *ref) {
	ls_code_excerpt *ex = CodeExcerpts__new();
	holon_splice *hs = CodeExcerpts__new_splice(ex, ref, CODE_LSHST);
	hs->texts[0] = Str__duplicate(raw);
	return ex;
}

#line 85 "inweb/literate-module/Chapter 2/Code Excerpts.w"
void CodeExcerpts__parse(ls_holon_namespace *ns, ls_code_excerpt *ex,
	ls_line *lst, text_stream *from_text, ls_notation *ntn, programming_language *pl) {
	TEMPORARY_TEXT(name)
	TEMPORARY_TEXT(command)
	TEMPORARY_TEXT(comment)
	TEMPORARY_TEXT(pre_comment_code)
	ls_line *pre_comment_lst = NULL;
	int pre_comment_from = 0, pre_comment_to = -1;

	finite_state_machine *machine = HolonSyntax__get(ntn, pl);
	FSM__reset_machine(machine);
	Str__clear(name); Str__clear(command);
	int from = 0, to = -1;
	text_stream *recording_to = NULL, *comment_open = NULL, *comment_close = NULL;
	ls_line *last_line = lst, *first_line = lst;
	if (from_text == NULL) {
		for (; lst; lst = lst->next_line) {
			from_text = CodeExcerpts__line_code(lst);
			
{
#line 128 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	from = 0, to = -1;
	int i; inchar32_t c;
	for (i=0; i<Str__len(from_text); i++) {
		c = Str__get_at(from_text, i); 
{
#line 144 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	int N = 0, event = FSM__cycle_machine(machine, c, &N);
	if (recording_to) PUT_TO(recording_to, c);
	switch (event) {
		case NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 155 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 237 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 157 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case FILE_NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case FILE_NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 168 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 250 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 170 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMAND_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER));
			recording_to = command;
			break;
		case COMMAND_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 180 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 263 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMAND_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 184 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case VERBATIM_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, VERBATIM_CODE_NTNMARKER));
			recording_to = command;
			break;
		case VERBATIM_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 194 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, VERBATIM_CODE_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 270 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, VERBATIM_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 198 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMENT_START_FSMEVENT:
			Str__clear(comment); to = i-N; recording_to = comment;
			Str__clear(pre_comment_code);
			WRITE_TO(pre_comment_code, "%S", from_text);
			pre_comment_lst = lst;
			pre_comment_from = from;
			pre_comment_to = to;
			comment_open = Str__new();
			for (int j=to+1; j<=i; j++) PUT_TO(comment_open, Str__get_at(from_text, j));
			break;
		case COMMENT_END_FSMEVENT:
		case LINE_COMMENT_END_FSMEVENT: {
			recording_to = NULL;
			if (pre_comment_to >= pre_comment_from)
				CodeExcerpts__new_code_splice(ex, pre_comment_lst, pre_comment_code, pre_comment_from, pre_comment_to);
			from = to + 1; to = -1;
			comment_close = Str__new();
			if (event == COMMENT_END_FSMEVENT) {
				for (int j=Str__len(comment)-N; j<Str__len(comment); j++)
					PUT_TO(comment_close, Str__get_at(comment, j));
			} else {
				N = 1; 
			}
			Str__truncate(comment, Str__len(comment) - N);
			to = i;
			
{
#line 277 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMENT_LSHST);
		hs->texts[0] = Str__duplicate(comment);
		hs->texts[1] = Str__duplicate(comment_open);
		hs->texts[2] = Str__duplicate(comment_close);
	}
	from = to + 1; to = -1;

}
#line 226 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
	}

}
#line 131 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	}
	c = '\n'; 
{
#line 144 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	int N = 0, event = FSM__cycle_machine(machine, c, &N);
	if (recording_to) PUT_TO(recording_to, c);
	switch (event) {
		case NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 155 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 237 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 157 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case FILE_NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case FILE_NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 168 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 250 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 170 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMAND_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER));
			recording_to = command;
			break;
		case COMMAND_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 180 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 263 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMAND_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 184 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case VERBATIM_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, VERBATIM_CODE_NTNMARKER));
			recording_to = command;
			break;
		case VERBATIM_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 194 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, VERBATIM_CODE_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 270 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, VERBATIM_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 198 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMENT_START_FSMEVENT:
			Str__clear(comment); to = i-N; recording_to = comment;
			Str__clear(pre_comment_code);
			WRITE_TO(pre_comment_code, "%S", from_text);
			pre_comment_lst = lst;
			pre_comment_from = from;
			pre_comment_to = to;
			comment_open = Str__new();
			for (int j=to+1; j<=i; j++) PUT_TO(comment_open, Str__get_at(from_text, j));
			break;
		case COMMENT_END_FSMEVENT:
		case LINE_COMMENT_END_FSMEVENT: {
			recording_to = NULL;
			if (pre_comment_to >= pre_comment_from)
				CodeExcerpts__new_code_splice(ex, pre_comment_lst, pre_comment_code, pre_comment_from, pre_comment_to);
			from = to + 1; to = -1;
			comment_close = Str__new();
			if (event == COMMENT_END_FSMEVENT) {
				for (int j=Str__len(comment)-N; j<Str__len(comment); j++)
					PUT_TO(comment_close, Str__get_at(comment, j));
			} else {
				N = 1; 
			}
			Str__truncate(comment, Str__len(comment) - N);
			to = i;
			
{
#line 277 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMENT_LSHST);
		hs->texts[0] = Str__duplicate(comment);
		hs->texts[1] = Str__duplicate(comment_open);
		hs->texts[2] = Str__duplicate(comment_close);
	}
	from = to + 1; to = -1;

}
#line 226 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
	}

}
#line 133 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	to = Str__len(from_text)-1;
	if ((to >= from) || ((from == 0) && (to == -1) && (lst->next_line))) {
		fsm_state *current = FSM__last_nonintermediate_state(machine);
		if ((Str__ne(current->mnemonic, TL_IS_4140)) &&
			(Str__ne(current->mnemonic, TL_IS_4141)) &&
			(Str__ne(current->mnemonic, TL_IS_4142)))
			CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	}

}
#line 103 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			last_line = lst;
		}
	} else if (lst) {
		first_line = lst;
		for (; lst; lst = lst->next_line) {
			if (lst != first_line) from_text = CodeExcerpts__line_code(lst);
			
{
#line 128 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	from = 0, to = -1;
	int i; inchar32_t c;
	for (i=0; i<Str__len(from_text); i++) {
		c = Str__get_at(from_text, i); 
{
#line 144 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	int N = 0, event = FSM__cycle_machine(machine, c, &N);
	if (recording_to) PUT_TO(recording_to, c);
	switch (event) {
		case NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 155 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 237 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 157 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case FILE_NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case FILE_NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 168 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 250 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 170 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMAND_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER));
			recording_to = command;
			break;
		case COMMAND_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 180 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 263 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMAND_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 184 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case VERBATIM_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, VERBATIM_CODE_NTNMARKER));
			recording_to = command;
			break;
		case VERBATIM_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 194 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, VERBATIM_CODE_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 270 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, VERBATIM_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 198 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMENT_START_FSMEVENT:
			Str__clear(comment); to = i-N; recording_to = comment;
			Str__clear(pre_comment_code);
			WRITE_TO(pre_comment_code, "%S", from_text);
			pre_comment_lst = lst;
			pre_comment_from = from;
			pre_comment_to = to;
			comment_open = Str__new();
			for (int j=to+1; j<=i; j++) PUT_TO(comment_open, Str__get_at(from_text, j));
			break;
		case COMMENT_END_FSMEVENT:
		case LINE_COMMENT_END_FSMEVENT: {
			recording_to = NULL;
			if (pre_comment_to >= pre_comment_from)
				CodeExcerpts__new_code_splice(ex, pre_comment_lst, pre_comment_code, pre_comment_from, pre_comment_to);
			from = to + 1; to = -1;
			comment_close = Str__new();
			if (event == COMMENT_END_FSMEVENT) {
				for (int j=Str__len(comment)-N; j<Str__len(comment); j++)
					PUT_TO(comment_close, Str__get_at(comment, j));
			} else {
				N = 1; 
			}
			Str__truncate(comment, Str__len(comment) - N);
			to = i;
			
{
#line 277 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMENT_LSHST);
		hs->texts[0] = Str__duplicate(comment);
		hs->texts[1] = Str__duplicate(comment_open);
		hs->texts[2] = Str__duplicate(comment_close);
	}
	from = to + 1; to = -1;

}
#line 226 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
	}

}
#line 131 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	}
	c = '\n'; 
{
#line 144 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	int N = 0, event = FSM__cycle_machine(machine, c, &N);
	if (recording_to) PUT_TO(recording_to, c);
	switch (event) {
		case NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 155 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 237 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 157 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case FILE_NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case FILE_NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 168 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 250 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 170 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMAND_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER));
			recording_to = command;
			break;
		case COMMAND_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 180 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 263 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMAND_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 184 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case VERBATIM_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, VERBATIM_CODE_NTNMARKER));
			recording_to = command;
			break;
		case VERBATIM_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 194 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, VERBATIM_CODE_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 270 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, VERBATIM_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 198 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMENT_START_FSMEVENT:
			Str__clear(comment); to = i-N; recording_to = comment;
			Str__clear(pre_comment_code);
			WRITE_TO(pre_comment_code, "%S", from_text);
			pre_comment_lst = lst;
			pre_comment_from = from;
			pre_comment_to = to;
			comment_open = Str__new();
			for (int j=to+1; j<=i; j++) PUT_TO(comment_open, Str__get_at(from_text, j));
			break;
		case COMMENT_END_FSMEVENT:
		case LINE_COMMENT_END_FSMEVENT: {
			recording_to = NULL;
			if (pre_comment_to >= pre_comment_from)
				CodeExcerpts__new_code_splice(ex, pre_comment_lst, pre_comment_code, pre_comment_from, pre_comment_to);
			from = to + 1; to = -1;
			comment_close = Str__new();
			if (event == COMMENT_END_FSMEVENT) {
				for (int j=Str__len(comment)-N; j<Str__len(comment); j++)
					PUT_TO(comment_close, Str__get_at(comment, j));
			} else {
				N = 1; 
			}
			Str__truncate(comment, Str__len(comment) - N);
			to = i;
			
{
#line 277 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMENT_LSHST);
		hs->texts[0] = Str__duplicate(comment);
		hs->texts[1] = Str__duplicate(comment_open);
		hs->texts[2] = Str__duplicate(comment_close);
	}
	from = to + 1; to = -1;

}
#line 226 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
	}

}
#line 133 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	to = Str__len(from_text)-1;
	if ((to >= from) || ((from == 0) && (to == -1) && (lst->next_line))) {
		fsm_state *current = FSM__last_nonintermediate_state(machine);
		if ((Str__ne(current->mnemonic, TL_IS_4140)) &&
			(Str__ne(current->mnemonic, TL_IS_4141)) &&
			(Str__ne(current->mnemonic, TL_IS_4142)))
			CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	}

}
#line 110 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			last_line = lst;
		}
	} else {
		
{
#line 128 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	from = 0, to = -1;
	int i; inchar32_t c;
	for (i=0; i<Str__len(from_text); i++) {
		c = Str__get_at(from_text, i); 
{
#line 144 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	int N = 0, event = FSM__cycle_machine(machine, c, &N);
	if (recording_to) PUT_TO(recording_to, c);
	switch (event) {
		case NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 155 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 237 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 157 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case FILE_NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case FILE_NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 168 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 250 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 170 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMAND_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER));
			recording_to = command;
			break;
		case COMMAND_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 180 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 263 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMAND_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 184 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case VERBATIM_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, VERBATIM_CODE_NTNMARKER));
			recording_to = command;
			break;
		case VERBATIM_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 194 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, VERBATIM_CODE_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 270 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, VERBATIM_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 198 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMENT_START_FSMEVENT:
			Str__clear(comment); to = i-N; recording_to = comment;
			Str__clear(pre_comment_code);
			WRITE_TO(pre_comment_code, "%S", from_text);
			pre_comment_lst = lst;
			pre_comment_from = from;
			pre_comment_to = to;
			comment_open = Str__new();
			for (int j=to+1; j<=i; j++) PUT_TO(comment_open, Str__get_at(from_text, j));
			break;
		case COMMENT_END_FSMEVENT:
		case LINE_COMMENT_END_FSMEVENT: {
			recording_to = NULL;
			if (pre_comment_to >= pre_comment_from)
				CodeExcerpts__new_code_splice(ex, pre_comment_lst, pre_comment_code, pre_comment_from, pre_comment_to);
			from = to + 1; to = -1;
			comment_close = Str__new();
			if (event == COMMENT_END_FSMEVENT) {
				for (int j=Str__len(comment)-N; j<Str__len(comment); j++)
					PUT_TO(comment_close, Str__get_at(comment, j));
			} else {
				N = 1; 
			}
			Str__truncate(comment, Str__len(comment) - N);
			to = i;
			
{
#line 277 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMENT_LSHST);
		hs->texts[0] = Str__duplicate(comment);
		hs->texts[1] = Str__duplicate(comment_open);
		hs->texts[2] = Str__duplicate(comment_close);
	}
	from = to + 1; to = -1;

}
#line 226 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
	}

}
#line 131 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	}
	c = '\n'; 
{
#line 144 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	int N = 0, event = FSM__cycle_machine(machine, c, &N);
	if (recording_to) PUT_TO(recording_to, c);
	switch (event) {
		case NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 155 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 237 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 157 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case FILE_NAME_START_FSMEVENT:
			Str__clear(name); to = i-Str__len(WebNotation__left(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			recording_to = name;
			break;
		case FILE_NAME_END_FSMEVENT: {
			recording_to = NULL;
			int excess = Str__len(WebNotation__right(ntn, FILE_NAMED_HOLONS_NTNMARKER));
			Str__truncate(name, Str__len(name) - excess);
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 168 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			to = i;
			
{
#line 250 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, EXPANSION_LSHST);
		hs->texts[0] = Str__duplicate(name);
		if (Holons__abbreviated(name) == FALSE) {
			TEMPORARY_TEXT(sanitised)
			Holons__sanitise_name(sanitised, name);
			Holons__add_un_to_namespace(sanitised, NULL, ns);
			DISCARD_TEXT(sanitised)
		}
	}
	from = to + 1; to = -1;

}
#line 170 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMAND_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER));
			recording_to = command;
			break;
		case COMMAND_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 180 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 263 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMAND_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 184 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case VERBATIM_START_FSMEVENT:
			Str__clear(command);
			to = i-Str__len(WebNotation__left(ntn, VERBATIM_CODE_NTNMARKER));
			recording_to = command;
			break;
		case VERBATIM_END_FSMEVENT: {
			recording_to = NULL;
			
{
#line 232 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from)
		CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	from = to + 1; to = -1;

}
#line 194 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			int excess = Str__len(WebNotation__right(ntn, VERBATIM_CODE_NTNMARKER));
			Str__truncate(command, Str__len(command) - excess);
			to = i;
			
{
#line 270 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, VERBATIM_LSHST);
		hs->texts[0] = Str__duplicate(command);
	}
	from = to + 1; to = -1;

}
#line 198 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
		case COMMENT_START_FSMEVENT:
			Str__clear(comment); to = i-N; recording_to = comment;
			Str__clear(pre_comment_code);
			WRITE_TO(pre_comment_code, "%S", from_text);
			pre_comment_lst = lst;
			pre_comment_from = from;
			pre_comment_to = to;
			comment_open = Str__new();
			for (int j=to+1; j<=i; j++) PUT_TO(comment_open, Str__get_at(from_text, j));
			break;
		case COMMENT_END_FSMEVENT:
		case LINE_COMMENT_END_FSMEVENT: {
			recording_to = NULL;
			if (pre_comment_to >= pre_comment_from)
				CodeExcerpts__new_code_splice(ex, pre_comment_lst, pre_comment_code, pre_comment_from, pre_comment_to);
			from = to + 1; to = -1;
			comment_close = Str__new();
			if (event == COMMENT_END_FSMEVENT) {
				for (int j=Str__len(comment)-N; j<Str__len(comment); j++)
					PUT_TO(comment_close, Str__get_at(comment, j));
			} else {
				N = 1; 
			}
			Str__truncate(comment, Str__len(comment) - N);
			to = i;
			
{
#line 277 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	if (to >= from) {
		holon_splice *hs = CodeExcerpts__new_splice(ex, lst, COMMENT_LSHST);
		hs->texts[0] = Str__duplicate(comment);
		hs->texts[1] = Str__duplicate(comment_open);
		hs->texts[2] = Str__duplicate(comment_close);
	}
	from = to + 1; to = -1;

}
#line 226 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
			break;
		}
	}

}
#line 133 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	to = Str__len(from_text)-1;
	if ((to >= from) || ((from == 0) && (to == -1) && (lst->next_line))) {
		fsm_state *current = FSM__last_nonintermediate_state(machine);
		if ((Str__ne(current->mnemonic, TL_IS_4140)) &&
			(Str__ne(current->mnemonic, TL_IS_4141)) &&
			(Str__ne(current->mnemonic, TL_IS_4142)))
			CodeExcerpts__new_code_splice(ex, lst, from_text, from, to);
	}

}
#line 114 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	}
	
{
#line 286 "inweb/literate-module/Chapter 2/Code Excerpts.w"
	fsm_state *final = FSM__last_nonintermediate_state(machine);
	if (Str__eq(final->mnemonic, TL_IS_4143))
		WebErrors__record_at(TL_IS_4144, last_line);
	if (Str__eq(final->mnemonic, TL_IS_4145))
		WebErrors__record_at(TL_IS_4146, last_line);
	if (Str__eq(final->mnemonic, TL_IS_4147))
		WebErrors__record_at(TL_IS_4148, last_line);

}
#line 116 "inweb/literate-module/Chapter 2/Code Excerpts.w"
;
	DISCARD_TEXT(name)
	DISCARD_TEXT(command)
	DISCARD_TEXT(comment)
	DISCARD_TEXT(pre_comment_code)
	holon_splice *hs;
	LOOP_OVER_CODE_EXCERPT(hs, ex)
		if (hs->type == CODE_LSHST)
			WebNotation__postprocess(hs->texts[0], ntn);
}

#line 10 "inweb/literate-module/Chapter 2/Web Indexing.w"
finite_state_machine *WebIndexing__make_indexing_machine(linked_list *conventions) {
	fsm_state *base_state = FSM__new_state(TL_IS_4149);
	finite_state_machine *machine = FSM__new_machine(base_state);

	text_stream *on = Conventions__get_textual_from(conventions, COMMENTS_LSCONVENTION);
	text_stream *off = Conventions__get_textual2_from(conventions, COMMENTS_LSCONVENTION);
	int on_event = WEB_COMMENT_START_FSMEVENT, off_event = WEB_COMMENT_END_FSMEVENT;
	text_stream *mnemonic = TL_IS_4150;
	
{
#line 77 "inweb/literate-module/Chapter 2/Web Indexing.w"
	if ((Str__len(on) > 0) && (Str__len(off) > 0)) {
		fsm_state *mid_state = FSM__new_state(mnemonic);
		FSM__add_transition_spelling_out_with_events(base_state,
			on, mid_state, NO_FSMEVENT, on_event);
		FSM__add_transition_spelling_out_with_events(mid_state,
			off, base_state, NO_FSMEVENT, off_event);
	}

}
#line 18 "inweb/literate-module/Chapter 2/Web Indexing.w"
;

	on = Conventions__get_textual_from(conventions, INDEX_LSCONVENTION);
	off = Conventions__get_textual2_from(conventions, INDEX_LSCONVENTION);
	on_event = INDEX_START_FSMEVENT; off_event = INDEX_END_FSMEVENT;
	mnemonic = TL_IS_4151;
	
{
#line 77 "inweb/literate-module/Chapter 2/Web Indexing.w"
	if ((Str__len(on) > 0) && (Str__len(off) > 0)) {
		fsm_state *mid_state = FSM__new_state(mnemonic);
		FSM__add_transition_spelling_out_with_events(base_state,
			on, mid_state, NO_FSMEVENT, on_event);
		FSM__add_transition_spelling_out_with_events(mid_state,
			off, base_state, NO_FSMEVENT, off_event);
	}

}
#line 24 "inweb/literate-module/Chapter 2/Web Indexing.w"
;

	on = Conventions__get_textual_from(conventions, IMPORTANT_INDEX_LSCONVENTION);
	off = Conventions__get_textual2_from(conventions, IMPORTANT_INDEX_LSCONVENTION);
	on_event = IMPORTANT_INDEX_START_FSMEVENT; off_event = IMPORTANT_INDEX_END_FSMEVENT;
	mnemonic = TL_IS_4152;
	
{
#line 77 "inweb/literate-module/Chapter 2/Web Indexing.w"
	if ((Str__len(on) > 0) && (Str__len(off) > 0)) {
		fsm_state *mid_state = FSM__new_state(mnemonic);
		FSM__add_transition_spelling_out_with_events(base_state,
			on, mid_state, NO_FSMEVENT, on_event);
		FSM__add_transition_spelling_out_with_events(mid_state,
			off, base_state, NO_FSMEVENT, off_event);
	}

}
#line 30 "inweb/literate-module/Chapter 2/Web Indexing.w"
;

	on = Conventions__get_textual_from(conventions, TT_INDEX_LSCONVENTION);
	off = Conventions__get_textual2_from(conventions, TT_INDEX_LSCONVENTION);
	on_event = TT_INDEX_START_FSMEVENT; off_event = TT_INDEX_END_FSMEVENT;
	mnemonic = TL_IS_4153;
	
{
#line 77 "inweb/literate-module/Chapter 2/Web Indexing.w"
	if ((Str__len(on) > 0) && (Str__len(off) > 0)) {
		fsm_state *mid_state = FSM__new_state(mnemonic);
		FSM__add_transition_spelling_out_with_events(base_state,
			on, mid_state, NO_FSMEVENT, on_event);
		FSM__add_transition_spelling_out_with_events(mid_state,
			off, base_state, NO_FSMEVENT, off_event);
	}

}
#line 36 "inweb/literate-module/Chapter 2/Web Indexing.w"
;

	on = Conventions__get_textual_from(conventions, IMPORTANT_TT_INDEX_LSCONVENTION);
	off = Conventions__get_textual2_from(conventions, IMPORTANT_TT_INDEX_LSCONVENTION);
	on_event = IMPORTANT_INDEX_START_FSMEVENT; off_event = IMPORTANT_TT_INDEX_END_FSMEVENT;
	mnemonic = TL_IS_4154;
	
{
#line 77 "inweb/literate-module/Chapter 2/Web Indexing.w"
	if ((Str__len(on) > 0) && (Str__len(off) > 0)) {
		fsm_state *mid_state = FSM__new_state(mnemonic);
		FSM__add_transition_spelling_out_with_events(base_state,
			on, mid_state, NO_FSMEVENT, on_event);
		FSM__add_transition_spelling_out_with_events(mid_state,
			off, base_state, NO_FSMEVENT, off_event);
	}

}
#line 42 "inweb/literate-module/Chapter 2/Web Indexing.w"
;

	on = Conventions__get_textual_from(conventions, NS_INDEX_LSCONVENTION);
	off = Conventions__get_textual2_from(conventions, NS_INDEX_LSCONVENTION);
	on_event = NS_INDEX_START_FSMEVENT; off_event = NS_INDEX_END_FSMEVENT;
	mnemonic = TL_IS_4155;
	
{
#line 77 "inweb/literate-module/Chapter 2/Web Indexing.w"
	if ((Str__len(on) > 0) && (Str__len(off) > 0)) {
		fsm_state *mid_state = FSM__new_state(mnemonic);
		FSM__add_transition_spelling_out_with_events(base_state,
			on, mid_state, NO_FSMEVENT, on_event);
		FSM__add_transition_spelling_out_with_events(mid_state,
			off, base_state, NO_FSMEVENT, off_event);
	}

}
#line 48 "inweb/literate-module/Chapter 2/Web Indexing.w"
;

	on = Conventions__get_textual_from(conventions, IMPORTANT_NS_INDEX_LSCONVENTION);
	off = Conventions__get_textual2_from(conventions, IMPORTANT_NS_INDEX_LSCONVENTION);
	on_event = IMPORTANT_INDEX_START_FSMEVENT; off_event = IMPORTANT_NS_INDEX_END_FSMEVENT;
	mnemonic = TL_IS_4156;
	
{
#line 77 "inweb/literate-module/Chapter 2/Web Indexing.w"
	if ((Str__len(on) > 0) && (Str__len(off) > 0)) {
		fsm_state *mid_state = FSM__new_state(mnemonic);
		FSM__add_transition_spelling_out_with_events(base_state,
			on, mid_state, NO_FSMEVENT, on_event);
		FSM__add_transition_spelling_out_with_events(mid_state,
			off, base_state, NO_FSMEVENT, off_event);
	}

}
#line 54 "inweb/literate-module/Chapter 2/Web Indexing.w"
;

	return machine;
}

#line 95 "inweb/literate-module/Chapter 2/Web Indexing.w"
ls_index_mark *WebIndexing__new_mark(text_stream *text, int style, int important) {
	ls_index_mark *ie = CREATE(ls_index_mark);
	ie->text = Str__duplicate(text);
	ie->style = style;
	ie->important = important;
	ie->at = NULL;
	return ie;
}

#line 104 "inweb/literate-module/Chapter 2/Web Indexing.w"
linked_list *WebIndexing__index_from_line(OUTPUT_STREAM, text_stream *line, ls_notation *ntn, text_stream **error) {
	linked_list *L = NULL;
	TEMPORARY_TEXT(control_text)
	finite_state_machine *machine = ntn->indexing_machine;
	if (machine) {
		FSM__reset_machine(machine);
		text_stream *to = OUT;
		for (int i=0; i<Str__len(line); i++) {
			inchar32_t c = Str__get_at(line, i);
			PUT_TO(to, c);
			
{
#line 125 "inweb/literate-module/Chapter 2/Web Indexing.w"
	int len = 0;
	int event = FSM__cycle_machine(machine, c, &len);
	switch (event) {
		case LITERAL_CHARACTER_FSMEVENT:
			Str__truncate(OUT, Str__len(OUT) - len);
			WRITE("___inweb_protected___");

			break;
		case WEB_COMMENT_START_FSMEVENT:
		case INDEX_START_FSMEVENT:
		case IMPORTANT_INDEX_START_FSMEVENT:
		case TT_INDEX_START_FSMEVENT:
		case IMPORTANT_TT_INDEX_START_FSMEVENT:
		case NS_INDEX_START_FSMEVENT:
		case IMPORTANT_NS_INDEX_START_FSMEVENT:
			Str__clear(control_text);
			Str__truncate(OUT, Str__len(OUT) - len);
			to = control_text;
			break;

		case INDEX_END_FSMEVENT:
		case IMPORTANT_INDEX_END_FSMEVENT:
		case TT_INDEX_END_FSMEVENT:
		case IMPORTANT_TT_INDEX_END_FSMEVENT:
		case NS_INDEX_END_FSMEVENT:
		case IMPORTANT_NS_INDEX_END_FSMEVENT:
			Str__truncate(control_text, Str__len(control_text) - len);
			ls_index_mark *ie = NULL;
			switch (event) {
				case INDEX_END_FSMEVENT:              ie = WebIndexing__new_mark(control_text, 1, FALSE); break;
				case IMPORTANT_INDEX_END_FSMEVENT:    ie = WebIndexing__new_mark(control_text, 1, TRUE);  break;
				case TT_INDEX_END_FSMEVENT:           ie = WebIndexing__new_mark(control_text, 2, FALSE); break;
				case IMPORTANT_TT_INDEX_END_FSMEVENT: ie = WebIndexing__new_mark(control_text, 2, TRUE); break;
				case NS_INDEX_END_FSMEVENT:           ie = WebIndexing__new_mark(control_text, 3, FALSE); break;
				case IMPORTANT_NS_INDEX_END_FSMEVENT: ie = WebIndexing__new_mark(control_text, 3, TRUE); break;
				default: internal_error("unknown index event");
			}
			if (L == NULL) L = NEW_LINKED_LIST(ls_index_mark);
			ADD_TO_LINKED_LIST(ie, ls_index_mark, L);
			to = OUT;
			break;

		case WEB_COMMENT_END_FSMEVENT:
			to = OUT;
			break;
	}

}
#line 114 "inweb/literate-module/Chapter 2/Web Indexing.w"
;
		}
		
{
#line 173 "inweb/literate-module/Chapter 2/Web Indexing.w"
	fsm_state *final = FSM__last_nonintermediate_state(machine);
	if (Str__ne(final->mnemonic, TL_IS_4157))
		*error = TL_IS_4158;

}
#line 116 "inweb/literate-module/Chapter 2/Web Indexing.w"
;
	} else {
		Str__copy(OUT, line);
	}
	DISCARD_TEXT(control_text)
	return L;
}

#line 195 "inweb/literate-module/Chapter 2/Web Indexing.w"
ls_index *WebIndexing__new_index(void) {
	ls_index *index = CREATE(ls_index);
	index->all_marks = NEW_LINKED_LIST(ls_index_mark);
	index->lemmas = NULL;
	index->no_lemmas_sorted = 0;
	index->lemmas_sorted = NULL;
	return index;
}

#line 204 "inweb/literate-module/Chapter 2/Web Indexing.w"
void WebIndexing__index_at(ls_index_mark *ie, ls_paragraph *at) {
	ls_web *W = ((at)?(at->owning_unit):NULL)?(at->owning_unit->context):NULL;
	if (W) {
		ie->at = at;
		ADD_TO_LINKED_LIST(ie, ls_index_mark, W->index->all_marks);
	}
}

#line 212 "inweb/literate-module/Chapter 2/Web Indexing.w"
void WebIndexing__index_function_at(text_stream *fn, ls_paragraph *at) {
	TEMPORARY_TEXT(lemma)
	WRITE_TO(lemma, "functions > %S", fn);
	ls_web *W = ((at)?(at->owning_unit):NULL)?(at->owning_unit->context):NULL;
	if (W) {
		ls_index_mark *ie = WebIndexing__new_mark(lemma, 2, TRUE);
		ie->at = at;
		ADD_TO_LINKED_LIST(ie, ls_index_mark, W->index->all_marks);
	}
	DISCARD_TEXT(lemma)
}

#line 224 "inweb/literate-module/Chapter 2/Web Indexing.w"
void WebIndexing__index_structure_at(text_stream *str, ls_paragraph *at) {
	TEMPORARY_TEXT(lemma)
	WRITE_TO(lemma, "structures > %S", str);
	ls_web *W = ((at)?(at->owning_unit):NULL)?(at->owning_unit->context):NULL;
	if (W) {
		ls_index_mark *ie = WebIndexing__new_mark(lemma, 2, TRUE);
		ie->at = at;
		ADD_TO_LINKED_LIST(ie, ls_index_mark, W->index->all_marks);
	}
	DISCARD_TEXT(lemma)
}

#line 236 "inweb/literate-module/Chapter 2/Web Indexing.w"
void WebIndexing__sort(ls_index *index, text_stream *range) {
	index->lemmas = Dictionaries__new(1024, FALSE);
	linked_list *lemmas = NEW_LINKED_LIST(ls_index_lemma);

	ls_index_mark *mark;
	LOOP_OVER_LINKED_LIST(mark, ls_index_mark, index->all_marks) {
		ls_section *S = LiterateSource__section_of_par(mark->at);
		if ((S) && (WebRanges__is_within(WebRanges__of(S), range))) {
			ls_index_lemma *lemma = WebIndexing__obtain(index, lemmas, mark->style, mark->text);
			ls_index_mark *seen;
			int found = FALSE;
			LOOP_OVER_LINKED_LIST(seen, ls_index_mark, lemma->marks)
				if (seen->at == mark->at) {
					found = TRUE;
					if (mark->important) seen->important = TRUE;
					break;
				}
			if (found == FALSE)
				ADD_TO_LINKED_LIST(mark, ls_index_mark, lemma->marks);
		}
	}
	int N = LinkedLists__len(lemmas);
	if (N == 0) {
		index->lemmas_sorted = NULL;
		return;
	}

	index->lemmas_sorted = (ls_index_lemma **)
		(Memory__calloc(N, sizeof(ls_index_lemma *), ARRAY_SORTING_MREASON));
	int i=0;
	ls_index_lemma *lemma;
	LOOP_OVER_LINKED_LIST(lemma, ls_index_lemma, lemmas)
		index->lemmas_sorted[i++] = lemma;
	index->no_lemmas_sorted = N;
	qsort(index->lemmas_sorted, (size_t) N, sizeof(ls_index_lemma *), WebIndexing__compare_lemmas);
}

#line 273 "inweb/literate-module/Chapter 2/Web Indexing.w"
ls_index_lemma *WebIndexing__obtain(ls_index *index, linked_list *lemmas, int style, text_stream *text) {
	ls_index_lemma *parent_lemma = NULL;
	int from = 0;
	for (int i=0; i<Str__len(text); i++)
		if (Str__includes_at(text, i, TL_IS_4159))
			from = i+3;
	if (from > 0) {
		TEMPORARY_TEXT(prefix)
		for (int j=0; j<from-3; j++) PUT_TO(prefix, Str__get_at(text, j));
		parent_lemma = WebIndexing__obtain(index, lemmas, 1, prefix);
		DISCARD_TEXT(prefix)
	}

	ls_index_lemma *lemma = NULL;
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%S  %d", text, style);
	if (Dictionaries__find(index->lemmas, key)) {
		lemma = Dictionaries__read_value(index->lemmas, key);
	} else {
		lemma = CREATE(ls_index_lemma);
		lemma->sort_key = Str__duplicate(key);
		lemma->text = Str__new();
		for (int j=from; j<Str__len(text); j++) PUT_TO(lemma->text, Str__get_at(text, j));
		lemma->style = style;
		lemma->marks = NEW_LINKED_LIST(ls_index_mark);
		lemma->parent = parent_lemma;
		Dictionaries__create(index->lemmas, key);
		Dictionaries__write_value(index->lemmas, key, lemma);
		ADD_TO_LINKED_LIST(lemma, ls_index_lemma, lemmas);
	}
	DISCARD_TEXT(key)
	return lemma;
}

#line 307 "inweb/literate-module/Chapter 2/Web Indexing.w"
int WebIndexing__compare_lemmas(const void *ent1, const void *ent2) {
	text_stream *tx1 = (*((const ls_index_lemma **) ent1))->sort_key;
	text_stream *tx2 = (*((const ls_index_lemma **) ent2))->sort_key;
	return Str__cmp_insensitive(tx1, tx2);
}

#line 313 "inweb/literate-module/Chapter 2/Web Indexing.w"
void WebIndexing__inspect_index(OUTPUT_STREAM, ls_web *W, text_stream *range) {
	ls_index *index = W->index;
	if (index->lemmas_sorted == NULL) WebIndexing__sort(index, range);
	if (index->lemmas_sorted)
		for (int i=0; i<(int) (index->no_lemmas_sorted); i++) {
			ls_index_lemma *lemma = index->lemmas_sorted[i];
			for (ls_index_lemma *l2 = lemma->parent; l2; l2 = l2->parent) WRITE("    ");
			if (lemma->style == 2) WRITE("`");
			if (lemma->style == 3) WRITE("/");
			WRITE("%S", lemma->text);
			if (lemma->style == 2) WRITE("`");
			if (lemma->style == 3) WRITE("/");
			ls_index_mark *mark; int c = 0;
			LOOP_OVER_LINKED_LIST(mark, ls_index_mark, lemma->marks) {
				if (c++ > 0) WRITE(", "); else WRITE("  ");
				if (mark->important) WRITE("_");
				WRITE("%S", mark->at->paragraph_number);
				if (mark->important) WRITE("_");
			}
			WRITE("\n");
		}
}

#line 56 "inweb/literate-module/Chapter 3/Programming Languages.w"
programming_language *Languages__new(void) {
	programming_language *pl = CREATE(programming_language);
	pl->declaration = NULL;
	pl->language_name = NULL;
	pl->language_details = NULL;

	pl->recognised_filename_extensions = NEW_LINKED_LIST(text_stream);
	pl->supports_namespaces = FALSE;
	pl->line_comment = NULL;
	pl->whole_line_comment = NULL;
	pl->multiline_comment_open = NULL;
	pl->multiline_comment_close = NULL;
	pl->string_literal = NULL;
	pl->string_literal_escape = NULL;
	pl->character_literal = NULL;
	pl->character_literal_escape = NULL;
	pl->binary_literal_prefix = NULL;
	pl->octal_literal_prefix = NULL;
	pl->hexadecimal_literal_prefix = NULL;
	pl->negative_literal_prefix = NULL;
	pl->decimal_point_infix = NULL;
	pl->exponent_infix = NULL;
	pl->shebang = NULL;
	pl->line_marker = NULL;
	pl->indent_holon_expansion = FALSE;
	pl->start_definition = NULL;
	pl->prolong_definition = NULL;
	pl->end_definition = NULL;
	pl->start_ifdef = NULL;
	pl->end_ifdef = NULL;
	pl->start_ifndef = NULL;
	pl->end_ifndef = NULL;
	pl->C_like = FALSE;
	pl->type_notation = Languages__new_regexp_set();
	pl->function_notation = Languages__new_regexp_set();

	pl->reserved_words = NEW_LINKED_LIST(reserved_word);
	ReservedWords__initialise_hash_table(&(pl->built_in_keywords));
	pl->custom_colours = NEW_LINKED_LIST(custom_colour);
	pl->program = NULL;
	pl->methods = Methods__new_set();
	return pl;
}

#line 111 "inweb/literate-module/Chapter 3/Programming Languages.w"
programming_language *Languages__find(ls_web *W, text_stream *language_name) {
	if (Str__eq_insensitive(language_name, TL_IS_4160)) language_name = TL_IS_4161;
	if (Str__eq_insensitive(language_name, TL_IS_4162)) language_name = TL_IS_4163;
	if (Str__eq_insensitive(language_name, TL_IS_4164)) language_name = TL_IS_4165;
	wcl_declaration *D = W?(W->declaration):NULL;
	wcl_declaration *X = WCL__resolve_resource(D, LANGUAGE_WCLTYPE, language_name);
	if (X == NULL) return NULL;
	programming_language *pl = RETRIEVE_POINTER_programming_language(X->object_declared);
	return pl;
}

#line 122 "inweb/literate-module/Chapter 3/Programming Languages.w"
programming_language *Languages__find_without_context(text_stream *language_name) {
	return Languages__find(NULL, language_name);
}

#line 126 "inweb/literate-module/Chapter 3/Programming Languages.w"
programming_language *Languages__find_or_fail(ls_web *W, text_stream *language_name) {
	programming_language *pl = Languages__find(W, language_name);
	if (pl == NULL) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "web needs a language called '%S', but I can't find any declaration of this",
			language_name);
		if (W) WCL__error(W->declaration, &(W->declaration->declaration_position), msg);
		else Errors__fatal_with_text("%S", msg);
		DISCARD_TEXT(msg)
		return NULL;
	}
	return pl;
}

#line 144 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__show(OUTPUT_STREAM, ls_web *W) {
	WRITE("I can see the following programming language definitions:\n\n");
	WCL__write_sorted_list_of_resources(OUT, W, LANGUAGE_WCLTYPE);
}

#line 153 "inweb/literate-module/Chapter 3/Programming Languages.w"
programming_language *Languages__guess_from_filename(ls_web *W, filename *F, int N) {
	TEMPORARY_TEXT(extension)
	if (N == 1) Filenames__write_extension(extension, F);
	else Filenames__write_penultimate_extension(extension, F);
	programming_language *result = NULL;
	linked_list *L = WCL__list_resources(W?(W->declaration):NULL, LANGUAGE_WCLTYPE, NULL);
	wcl_declaration *D;
	LOOP_OVER_LINKED_LIST(D, wcl_declaration, L) {
		programming_language *pl = RETRIEVE_POINTER_programming_language(D->object_declared);
		text_stream *ext;
		LOOP_OVER_LINKED_LIST(ext, text_stream, pl->recognised_filename_extensions)
			if (Str__eq_insensitive(ext, extension)) {
				result = pl;
				goto DoubleBreak;
			}
	}
	DoubleBreak: ;
	DISCARD_TEXT(extension)
	return result;
}

#line 177 "inweb/literate-module/Chapter 3/Programming Languages.w"
text_stream *Languages__canonical_file_extension(programming_language *pl) {
	text_stream *ext;
	LOOP_OVER_LINKED_LIST(ext, text_stream, pl->recognised_filename_extensions)
		return ext;
	return NULL;
}

#line 188 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__read_definitions(pathname *P) {
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) {
			filename *F = Filenames__in(P, leafname);
			Languages__read_definition(F);
		}
	}
}

#line 202 "inweb/literate-module/Chapter 3/Programming Languages.w"
programming_language *Languages__read_definition(filename *F) {
	wcl_declaration *D = WCL__read_just_one(F, LANGUAGE_WCLTYPE);
	if (D == NULL) return NULL;
	WCL__make_global(D);
	return RETRIEVE_POINTER_programming_language(D->object_declared);
}

#line 214 "inweb/literate-module/Chapter 3/Programming Languages.w"
programming_language *Languages__parse_declaration(wcl_declaration *D) {
	programming_language *pl = Languages__new();
	pl->declaration = D;
	D->object_declared = STORE_POINTER_programming_language(pl);
	
{
#line 266 "inweb/literate-module/Chapter 3/Programming Languages.w"
	language_reader_state lrs;
	lrs.defining = pl;
	lrs.current_block = NULL;
	lrs.keywords_block_colour = NOT_A_COLOUR;
	lrs.properties_block = FALSE;
	text_file_position tfp = D->body_position;
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
		TEMPORARY_TEXT(line)
		Str__copy(line, L);
		Languages__read_definition_line(line, &tfp, (void *) &lrs);
		DISCARD_TEXT(line);
		tfp.line_count++;
	}
	if (lrs.keywords_block_colour != NOT_A_COLOUR)
		Languages__error(&lrs, TL_IS_4167, &tfp);
	if (lrs.current_block)
		Languages__error(&lrs, TL_IS_4168, &tfp);
	if (lrs.properties_block)
		Languages__error(&lrs, TL_IS_4169, &tfp);

}
#line 218 "inweb/literate-module/Chapter 3/Programming Languages.w"
;
	if (Str__len(pl->language_name) == 0)
		pl->language_name = Str__duplicate(D->name);
	else if (WCL__check_name(D, pl->language_name) == FALSE) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "language has two different names, '%S' and '%S'",
			D->name, pl->language_name);
		WCL__error(D, &(D->declaration_position), msg);
		DISCARD_TEXT(msg)
	}
	
	
{
#line 242 "inweb/literate-module/Chapter 3/Programming Languages.w"
	if (pl->C_like) CLike__make_c_like(pl);
	if (Str__eq(pl->language_name, TL_IS_4166)) InCSupport__add_features(pl);
	ACMESupport__add_fallbacks(pl);

}
#line 229 "inweb/literate-module/Chapter 3/Programming Languages.w"
;
	return pl;
}

#line 260 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__error(language_reader_state *state, text_stream *msg,
	text_file_position *tfp) {
	WCL__error(state->defining->declaration, tfp, msg);
}

#line 290 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__read_definition_line(text_stream *line, text_file_position *tfp, void *v_state) {
	language_reader_state *state = (language_reader_state *) v_state;
	programming_language *pl = state->defining;

	Str__trim_white_space(line); 
	if (Str__len(line) == 0) return; 

	match_results mr = Regexp__create_mr();
	if (state->properties_block) 
{
#line 346 "inweb/literate-module/Chapter 3/Programming Languages.w"
	if (Str__eq(line, TL_IS_4178)) {
		state->properties_block = FALSE;
	} else if (Regexp__match(&mr, line, U"(%c+) *: *(%c+?)")) {
		text_stream *key = mr.exp[0], *value = Str__duplicate(mr.exp[1]);
		
{
#line 356 "inweb/literate-module/Chapter 3/Programming Languages.w"
	if (Str__eq(key, TL_IS_4180)) pl->language_name = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4181))
		pl->language_details = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4182))
		pl->line_comment = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4183))
		pl->whole_line_comment = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4184))
		pl->multiline_comment_open = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4185))
		pl->multiline_comment_close = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4186))
		pl->string_literal = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4187))
		pl->string_literal_escape = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4188))
		pl->character_literal = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4189))
		pl->character_literal_escape = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4190))
		pl->binary_literal_prefix = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4191))
		pl->octal_literal_prefix = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4192))
		pl->hexadecimal_literal_prefix = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4193))
		pl->negative_literal_prefix = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4194))
		pl->decimal_point_infix = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4195))
		pl->exponent_infix = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4196))
		pl->shebang = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4197))
		pl->line_marker = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4198))
		pl->indent_holon_expansion = Languages__boolean(state, value, tfp);
	else if (Str__eq(key, TL_IS_4199))
		pl->start_definition = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4200))
		pl->prolong_definition = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4201))
		pl->end_definition = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4202))
		pl->start_ifdef = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4203))
		pl->start_ifndef = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4204))
		pl->end_ifdef = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4205))
		pl->end_ifndef = Languages__text_oq(state, value, tfp);
	else if (Str__eq(key, TL_IS_4206))
		pl->C_like = Languages__boolean(state, value, tfp);
	else if (Str__eq(key, TL_IS_4207))
		pl->supports_namespaces = Languages__boolean(state, value, tfp);
	else if (Str__eq(key, TL_IS_4208))
		Languages__regexp_to(state, pl->function_notation, value, tfp);
	else if (Str__eq(key, TL_IS_4209))
		Languages__regexp_to(state, pl->type_notation, value, tfp);
	else {
		Languages__error(state, TL_IS_4210, tfp);
	}

}
#line 350 "inweb/literate-module/Chapter 3/Programming Languages.w"
;
	} else {
		Languages__error(state, TL_IS_4179, tfp);
	}

}
#line 298 "inweb/literate-module/Chapter 3/Programming Languages.w"

	else if (state->keywords_block_colour != NOT_A_COLOUR) 
{
#line 482 "inweb/literate-module/Chapter 3/Programming Languages.w"
	if (Str__eq(line, TL_IS_4215)) {
		state->keywords_block_colour = NOT_A_COLOUR;
	} else {
		TEMPORARY_TEXT(keywords)
		Str__copy(keywords, line);
		while (Regexp__match(&mr, keywords, U" *(%C+) *(%c*)")) {
			Str__clear(keywords);
			Str__copy(keywords, mr.exp[1]);
			Languages__reserved(state, pl, Languages__text(state, mr.exp[0], tfp, FALSE),
				state->keywords_block_colour, tfp);
		}
	}

}
#line 299 "inweb/literate-module/Chapter 3/Programming Languages.w"

	else if (state->current_block) 
{
#line 424 "inweb/literate-module/Chapter 3/Programming Languages.w"
	if (Str__eq(line, TL_IS_4211)) {
		state->current_block = state->current_block->parent;
	} else if (Str__eq(line, TL_IS_4212)) {
		state->current_block = state->current_block->parent;
	} else if (Regexp__match(&mr, line, U"characters {")) {
		colouring_rule *rule = Languages__new_rule(state->current_block);
		rule->execute_block =
			Languages__new_block(state->current_block, CHARACTERS_CRULE_RUN);
		state->current_block = rule->execute_block;
	} else if (Regexp__match(&mr, line, U"characters in (%c+) {")) {
		colouring_rule *rule = Languages__new_rule(state->current_block);
		rule->execute_block =
			Languages__new_block(state->current_block, CHARACTERS_IN_CRULE_RUN);
		rule->execute_block->char_set = Languages__text(state, mr.exp[0], tfp, FALSE);
		state->current_block = rule->execute_block;
	} else if (Regexp__match(&mr, line, U"runs of (%c+) {")) {
		colouring_rule *rule = Languages__new_rule(state->current_block);
		inchar32_t r = UNQUOTED_COLOUR;
		if (Str__ne(mr.exp[0], TL_IS_4213)) r = Languages__colour(state, mr.exp[0], tfp);
		rule->execute_block = Languages__new_block(state->current_block, (int) r);
		state->current_block = rule->execute_block;
	} else if (Regexp__match(&mr, line, U"instances of (%c+) {")) {
		colouring_rule *rule = Languages__new_rule(state->current_block);
		rule->execute_block = Languages__new_block(state->current_block, INSTANCES_CRULE_RUN);
		rule->execute_block->run_instance = Languages__text(state, mr.exp[0], tfp, FALSE);
		state->current_block = rule->execute_block;
	} else if (Regexp__match(&mr, line, U"matches of (%c+) {")) {
		colouring_rule *rule = Languages__new_rule(state->current_block);
		rule->execute_block = Languages__new_block(state->current_block, MATCHES_CRULE_RUN);
		Languages__regexp_to(state, rule->execute_block->match_regexp_text, mr.exp[0], tfp);
		state->current_block = rule->execute_block;
	} else if (Regexp__match(&mr, line, U"brackets in (%c+) {")) {
		colouring_rule *rule = Languages__new_rule(state->current_block);
		rule->execute_block = Languages__new_block(state->current_block, BRACKETS_CRULE_RUN);
		Languages__regexp_to(state, rule->execute_block->match_regexp_text, mr.exp[0], tfp);
		state->current_block = rule->execute_block;
	} else {
		int at = -1, quoted = FALSE;
		for (int i=0; i<Str__len(line)-1; i++) {
			if (Str__get_at(line, i) == '"') quoted = quoted?FALSE:TRUE;
			if ((quoted) && (Str__get_at(line, i) == '\\')) i++;
			if ((quoted == FALSE) &&
				(Str__get_at(line, i) == '=') && (Str__get_at(line, i+1) == '>')) at = i;
		}
		if (at >= 0) {
			TEMPORARY_TEXT(premiss)
			TEMPORARY_TEXT(conclusion)
			Str__substr(premiss, Str__start(line), Str__at(line, at));
			Str__substr(conclusion, Str__at(line, at+2), Str__end(line));
			Languages__parse_rule(state, premiss, conclusion, tfp);
			DISCARD_TEXT(conclusion)
			DISCARD_TEXT(premiss)
		} else {
			Languages__error(state, TL_IS_4214, tfp);
		}
	}

}
#line 300 "inweb/literate-module/Chapter 3/Programming Languages.w"

	else 
{
#line 309 "inweb/literate-module/Chapter 3/Programming Languages.w"
	if ((Str__eq(line, TL_IS_4170)) || (Str__eq(line, TL_IS_4171))) {
		if (pl->program) Languages__error(state, TL_IS_4172, tfp);
		pl->program = Languages__new_block(NULL, WHOLE_LINE_CRULE_RUN);
		state->current_block = pl->program;
	} else if (Regexp__match(&mr, line, U"recognise (%C+)")) {
		text_stream *ext = Languages__text(state, mr.exp[0], tfp, TRUE);
		ADD_TO_LINKED_LIST(ext, text_stream, pl->recognised_filename_extensions);
	} else if (Regexp__match(&mr, line, U"colour (%C+) like (%C+)")) {
		if (Str__get_first_char(mr.exp[0]) != '!') {
			Languages__error(state, TL_IS_4173, tfp);
		} else {
			inchar32_t nc = Painter__colour(pl->custom_colours, mr.exp[0]);
			if (nc != NOT_A_COLOUR) {
				Languages__error(state, TL_IS_4174, tfp);
			} else {
				inchar32_t oc = Languages__colour(state, mr.exp[1], tfp);
				custom_colour *cc = Painter__custom(mr.exp[0], oc, pl->custom_colours);
				if (cc->value == NOT_A_COLOUR)
					Languages__error(state, TL_IS_4175, tfp);
			}
		}
	} else if (Regexp__match(&mr, line, U"keywords")) {
		state->keywords_block_colour = RESERVED_COLOUR;
	} else if (Regexp__match(&mr, line, U"keywords of (%C+)")) {
		state->keywords_block_colour = Languages__colour(state, mr.exp[0], tfp);
	} else if (Str__eq(line, TL_IS_4176)) {
		state->properties_block = TRUE;
	} else if (Regexp__match(&mr, line, U"keyword (%C+) of (%c+?)")) {
		Languages__reserved(state, pl, Languages__text(state, mr.exp[0], tfp, FALSE),
			Languages__colour(state, mr.exp[1], tfp), tfp);
	} else if (Regexp__match(&mr, line, U"keyword (%C+)")) {
		Languages__reserved(state, pl, Languages__text(state, mr.exp[0], tfp, FALSE), RESERVED_COLOUR, tfp);
	} else {
		Languages__error(state, TL_IS_4177, tfp);
	}

}
#line 301 "inweb/literate-module/Chapter 3/Programming Languages.w"
;
	Regexp__dispose_of(&mr);
}

#line 500 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__resolve_declaration(wcl_declaration *D) {
	Conventions__set_level(D, LANGUAGE_LSCONVENTIONLEVEL);
}

#line 529 "inweb/literate-module/Chapter 3/Programming Languages.w"
colouring_language_block *Languages__new_block(colouring_language_block *within, int r) {
	colouring_language_block *block = CREATE(colouring_language_block);
	block->rules = NEW_LINKED_LIST(colouring_rule);
	block->parent = within;
	block->run = r;
	block->run_instance = NULL;
	block->char_set = NULL;
	block->match_regexp_text = Languages__new_regexp_set();
	block->mr = Regexp__create_mr();
	return block;
}

#line 580 "inweb/literate-module/Chapter 3/Programming Languages.w"
colouring_rule *Languages__new_rule(colouring_language_block *within) {
	if (within == NULL) internal_error("rule outside block");
	colouring_rule *rule = CREATE(colouring_rule);
	ADD_TO_LINKED_LIST(rule, colouring_rule, within->rules);
	rule->sense = TRUE;
	rule->match_colour = NOT_A_COLOUR;
	rule->match_text = NULL;
	rule->match_prefix = NOT_A_RULE_PREFIX;
	rule->match_keyword_of_colour = NOT_A_COLOUR;
	rule->match_regexp_text = Languages__new_regexp_set();
	rule->number = 0;
	rule->number_of = 0;

	rule->set_to_colour = NOT_A_COLOUR;
	rule->set_prefix_to_colour = NOT_A_COLOUR;
	rule->execute_block = NULL;
	rule->debug = FALSE;

	rule->fix_position = 0;
	rule->mr = Regexp__create_mr();
	return rule;
}

#line 604 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__parse_rule(language_reader_state *state, text_stream *premiss,
	text_stream *action, text_file_position *tfp) {
	match_results mr = Regexp__create_mr();
	colouring_rule *rule = Languages__new_rule(state->current_block);
	Str__trim_white_space(premiss); Str__trim_white_space(action);
	
{
#line 615 "inweb/literate-module/Chapter 3/Programming Languages.w"
	while (Regexp__match(&mr, premiss, U"not (%c+)")) {
		rule->sense = (rule->sense)?FALSE:TRUE;
		Str__clear(premiss); Str__copy(premiss, mr.exp[0]);
	}
	if (Regexp__match(&mr, premiss, U"number (%d+)")) {
		rule->number = Str__atoi(mr.exp[0], 0);
	} else if (Regexp__match(&mr, premiss, U"number (%d+) of (%d+)")) {
		rule->number = Str__atoi(mr.exp[0], 0);
		rule->number_of = Str__atoi(mr.exp[1], 0);
	} else if (Regexp__match(&mr, premiss, U"keyword of (%c+)")) {
		rule->match_keyword_of_colour = Languages__colour(state, mr.exp[0], tfp);
	} else if (Regexp__match(&mr, premiss, U"keyword")) {
		Languages__error(state, TL_IS_4216, tfp);
	} else if (Regexp__match(&mr, premiss, U"prefix (%c+)")) {
		rule->match_prefix = UNSPACED_RULE_PREFIX;
		rule->match_text = Languages__text(state, mr.exp[0], tfp, FALSE);
	} else if (Regexp__match(&mr, premiss, U"matching (%c+)")) {
		Languages__regexp_to(state, rule->match_regexp_text, mr.exp[0], tfp);
	} else if (Regexp__match(&mr, premiss, U"spaced prefix (%c+)")) {
		rule->match_prefix = SPACED_RULE_PREFIX;
		rule->match_text = Languages__text(state, mr.exp[0], tfp, FALSE);
	} else if (Regexp__match(&mr, premiss, U"optionally spaced prefix (%c+)")) {
		rule->match_prefix = OPTIONALLY_SPACED_RULE_PREFIX;
		rule->match_text = Languages__text(state, mr.exp[0], tfp, FALSE);
	} else if (Regexp__match(&mr, premiss, U"suffix (%c+)")) {
		rule->match_prefix = UNSPACED_RULE_SUFFIX;
		rule->match_text = Languages__text(state, mr.exp[0], tfp, FALSE);
	} else if (Regexp__match(&mr, premiss, U"spaced suffix (%c+)")) {
		rule->match_prefix = SPACED_RULE_SUFFIX;
		rule->match_text = Languages__text(state, mr.exp[0], tfp, FALSE);
	} else if (Regexp__match(&mr, premiss, U"optionally spaced suffix (%c+)")) {
		rule->match_prefix = OPTIONALLY_SPACED_RULE_SUFFIX;
		rule->match_text = Languages__text(state, mr.exp[0], tfp, FALSE);
	} else if (Regexp__match(&mr, premiss, U"coloured (%c+)")) {
		rule->match_colour = Languages__colour(state, mr.exp[0], tfp);
	} else if (Regexp__match(&mr, premiss, U"colored (%c+)")) {
		rule->match_colour = Languages__colour(state, mr.exp[0], tfp);
	} else if (Str__len(premiss) > 0) {
		rule->match_text = Languages__text(state, premiss, tfp, FALSE);
	}

}
#line 609 "inweb/literate-module/Chapter 3/Programming Languages.w"
;
	
{
#line 657 "inweb/literate-module/Chapter 3/Programming Languages.w"
	if (Str__eq(action, TL_IS_4217)) {
		rule->execute_block =
			Languages__new_block(state->current_block, WHOLE_LINE_CRULE_RUN);
		state->current_block = rule->execute_block;
	} else if (Regexp__match(&mr, action, U"(!%c+) on prefix")) {
		rule->set_prefix_to_colour = Languages__colour(state, mr.exp[0], tfp);
	} else if (Regexp__match(&mr, action, U"(!%c+) on suffix")) {
		rule->set_prefix_to_colour = Languages__colour(state, mr.exp[0], tfp);
	} else if (Regexp__match(&mr, action, U"(!%c+) on both")) {
		rule->set_to_colour = Languages__colour(state, mr.exp[0], tfp);
		rule->set_prefix_to_colour = rule->set_to_colour;
	} else if (Str__get_first_char(action) == '!') {
		rule->set_to_colour = Languages__colour(state, action, tfp);
	} else if (Str__eq(action, TL_IS_4218)) {
		rule->debug = TRUE;
	} else {
		Languages__error(state, TL_IS_4219, tfp);
	}

}
#line 610 "inweb/literate-module/Chapter 3/Programming Languages.w"
;
	Regexp__dispose_of(&mr);
}

#line 685 "inweb/literate-module/Chapter 3/Programming Languages.w"
reserved_word *Languages__reserved(language_reader_state *state,
	programming_language *pl, text_stream *W, inchar32_t C,
	text_file_position *tfp) {
	reserved_word *rw;
	LOOP_OVER_LINKED_LIST(rw, reserved_word, pl->reserved_words)
		if (Str__eq(rw->word, W)) {
			Languages__error(state, TL_IS_4220, tfp);
		}
	rw = CREATE(reserved_word);
	rw->word = Str__duplicate(W);
	rw->colour = (int) C;
	ADD_TO_LINKED_LIST(rw, reserved_word, pl->reserved_words);
	ReservedWords__mark_reserved_word(&(pl->built_in_keywords), rw->word, (int) C);
	return rw;
}

#line 706 "inweb/literate-module/Chapter 3/Programming Languages.w"
inchar32_t Languages__colour(language_reader_state *state, text_stream *T, text_file_position *tfp) {
	inchar32_t C = Painter__colour(state->defining->custom_colours, T);
	if (C == NOT_A_COLOUR) {
		if (Str__get_first_char(T) != '!')
			Languages__error(state, TL_IS_4221, tfp);
		else
			Languages__error(state, TL_IS_4222, tfp);
		C = PLAIN_COLOUR;
	}
	return C;
}

#line 721 "inweb/literate-module/Chapter 3/Programming Languages.w"
int Languages__boolean(language_reader_state *state, text_stream *T, text_file_position *tfp) {
	if (Str__eq(T, TL_IS_4223)) return TRUE;
	else if (Str__eq(T, TL_IS_4224)) return FALSE;
	else {
		Languages__error(state, TL_IS_4225, tfp);
		return FALSE;
	}
}

#line 735 "inweb/literate-module/Chapter 3/Programming Languages.w"
text_stream *Languages__text_oq(language_reader_state *state, text_stream *T, text_file_position *tfp) {
	if ((Str__len(T) > 1) && (Str__get_first_char(T) == '"') && (Str__get_last_char(T) == '"'))
		return Languages__text(state, T, tfp, TRUE);
	return Str__duplicate(T);
}

#line 741 "inweb/literate-module/Chapter 3/Programming Languages.w"
text_stream *Languages__text(language_reader_state *state, text_stream *T, text_file_position *tfp, int allow) {
	text_stream *V = Str__new();
	if (Str__len(T) > 0) {
		int bareword = TRUE, spaced = FALSE, from = 0, to = Str__len(T)-1;
		if ((to > from) &&
			(Str__get_at(T, from) == '"') && (Str__get_at(T, to) == '"')) {
			bareword = FALSE; from++; to--;
		}
		for (int i=from; i<=to; i++) {
			inchar32_t c = Str__get_at(T, i);
			if (c == ' ') spaced = TRUE;
			if ((c == '\\') && (Str__get_at(T, i+1) == 'n')) {
				PUT_TO(V, '\n');
				i++;
			} else if ((c == '\\') && (Str__get_at(T, i+1) == 's')) {
				PUT_TO(V, ' ');
				i++;
			} else if ((c == '\\') && (Str__get_at(T, i+1) == 't')) {
				PUT_TO(V, '\t');
				i++;
			} else if ((c == '\\') && (Str__get_at(T, i+1) == '\\')) {
				PUT_TO(V, '\\');
				i++;
			} else if ((bareword == FALSE) && (c == '\\') && (Str__get_at(T, i+1) == '"')) {
				PUT_TO(V, '"');
				i++;
			} else if ((bareword == FALSE) && (c == '"')) {
				Languages__error(state,
					TL_IS_4226, tfp);
			} else if ((bareword) && (c == '!') && (i == from)) {
				Languages__error(state,
					TL_IS_4227, tfp);
			} else if ((bareword) && (c == '/')) {
				Languages__error(state,
					TL_IS_4228, tfp);
			} else if ((bareword) && (c == '"')) {
				Languages__error(state,
					TL_IS_4229, tfp);
			} else {
				PUT_TO(V, c);
			}
		}
		if ((bareword) && (spaced) && (allow == FALSE)) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "'%S' seems to be literal text, but if so it needs double-quotation marks", T);
			Errors__in_text_file_S(err, tfp);
			DISCARD_TEXT(err)
		}
	}
	return V;
}

#line 803 "inweb/literate-module/Chapter 3/Programming Languages.w"
pl_regexp_set *Languages__new_regexp_set(void) {
	pl_regexp_set *rs = CREATE(pl_regexp_set);
	rs->expression[0] = 0;
	rs->alternate = NULL;
	return rs;
}

#line 810 "inweb/literate-module/Chapter 3/Programming Languages.w"
int Languages__match_regexp_set(match_results *mr, text_stream *text, pl_regexp_set *rs) {
	while (rs) {
		if ((rs->expression[0]) && (Regexp__match(mr, text, rs->expression))) {
			return TRUE;
		}
		rs = rs->alternate;
	}
	return FALSE;
}

#line 820 "inweb/literate-module/Chapter 3/Programming Languages.w"
int Languages__match_regexp_set_from(match_results *mr, text_stream *text, pl_regexp_set *rs, int i) {
	while (rs) {
		if (rs->expression[0]) {
			int rv = Regexp__match_from(mr, text, rs->expression, i, TRUE);
			if (rv > 0) return rv;
		}
		rs = rs->alternate;
	}
	return 0;
}

#line 831 "inweb/literate-module/Chapter 3/Programming Languages.w"
int Languages__nonempty_regexp_set(pl_regexp_set *rs) {
	if ((rs) && (rs->expression[0])) return TRUE;
	return FALSE;
}

#line 836 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__add_to_regexp_set(pl_regexp_set *rs, inchar32_t expression[]) {
	while ((rs->expression[0]) && (rs->alternate)) rs = rs->alternate;
	if (rs->expression[0]) {
		rs->alternate = Languages__new_regexp_set(); rs = rs->alternate;
	}
	for (int i=0; ((expression[i]) && (i<MAX_ILDF_REGEXP_LENGTH)); i++) {
		rs->expression[i] = expression[i];
		rs->expression[i+1] = 0;
	}
}

#line 847 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__regexp_to(language_reader_state *state, pl_regexp_set *rs, text_stream *T, text_file_position *tfp) {
	inchar32_t write_to[MAX_ILDF_REGEXP_LENGTH];
	Languages__regexp(state, write_to, T, tfp);
	Languages__add_to_regexp_set(rs, write_to);
}

#line 853 "inweb/literate-module/Chapter 3/Programming Languages.w"
void Languages__regexp(language_reader_state *state, inchar32_t *write_to, text_stream *T, text_file_position *tfp) {
	if (write_to == NULL) internal_error("no buffer");
	write_to[0] = 0;
	if (Str__len(T) > 0) {
		int from = 0, to = Str__len(T)-1, x = 0;
		if ((to > from) &&
			(Str__get_at(T, from) == '/') && (Str__get_at(T, to) == '/')) {
			from++; to--;
			for (int i=from; i<=to; i++) {
				inchar32_t c = Str__get_at(T, i);
				if (c == '\\') {
					inchar32_t w = Str__get_at(T, i+1);
					if (w == '\\') {
						x = Languages__add_to_regexp(write_to, x, w);
					} else if (w == 'a') {
						x = Languages__add_escape_to_regexp(write_to, x, 'a');
					} else if (w == 'z') {
						x = Languages__add_escape_to_regexp(write_to, x, 'z');
					} else if (w == 'd') {
						x = Languages__add_escape_to_regexp(write_to, x, 'd');
					} else if (w == 't') {
						x = Languages__add_escape_to_regexp(write_to, x, 't');
					} else if (w == 'r') {
						x = Languages__add_escape_to_regexp(write_to, x, 'r');
					} else if (w == 's') {
						x = Languages__add_to_regexp(write_to, x, ' ');
					} else if (w == 'S') {
						x = Languages__add_escape_to_regexp(write_to, x, 'C');
					} else if (w == '"') {
						x = Languages__add_escape_to_regexp(write_to, x, 'q');
					} else {
						x = Languages__add_escape_to_regexp(write_to, x, w);
					}
					i++;
					continue;
				}
				if (c == '.') {
					x = Languages__add_escape_to_regexp(write_to, x, 'c');
					continue;
				}
				if (c == '%') {
					x = Languages__add_escape_to_regexp(write_to, x, '%');
					continue;
				}
				x = Languages__add_to_regexp(write_to, x, c);
			}
		} else {
			Languages__error(state,
				TL_IS_4230, tfp);
		}
		if (x >= MAX_ILDF_REGEXP_LENGTH) {
			Languages__error(state,
				TL_IS_4231, tfp);
			x = MAX_ILDF_REGEXP_LENGTH - 1;
		}
		write_to[x] = 0;
	}
}

#line 912 "inweb/literate-module/Chapter 3/Programming Languages.w"
int Languages__add_to_regexp(inchar32_t *write_to, int i, inchar32_t c) {
	if (i < MAX_ILDF_REGEXP_LENGTH) write_to[i++] = c;
	return i;
}

#line 917 "inweb/literate-module/Chapter 3/Programming Languages.w"
int Languages__add_escape_to_regexp(inchar32_t *write_to, int i, inchar32_t c) {
	i = Languages__add_to_regexp(write_to, i, '%');
	i = Languages__add_to_regexp(write_to, i, c);
	return i;
}

#line 35 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__initialise_analysis_details(ls_web *W) {
	
{
#line 52 "inweb/literate-module/Chapter 3/Code Analysis.w"
	ls_web_analysis *analysis = CREATE(ls_web_analysis);
	W->analysis_ref = (void *) analysis;
	analysis->language_types = NEW_LINKED_LIST(language_type);
	analysis->analysed = FALSE;
	analysis->defined_constants = NEW_LINKED_LIST(defined_constant);
	analysis->language_functions = NEW_LINKED_LIST(language_function);

}
#line 36 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) {
		ls_section *S;
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections) {
			for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par) {
				
{
#line 60 "inweb/literate-module/Chapter 3/Code Analysis.w"
	ls_paragraph_analysis *P = CREATE(ls_paragraph_analysis);
	par->analysis_ref = (void *) P;
	P->functions = NEW_LINKED_LIST(function);
	P->structures = NEW_LINKED_LIST(language_type);

	text_stream *tag;
	LOOP_OVER_LINKED_LIST(tag, text_stream, par->titling.tag_list)
		ParagraphTags__tag(par, tag);
	if (Str__len(S->tag_name) > 0)
		ParagraphTags__tag_with_caption(par, S->tag_name, NULL);

}
#line 42 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
				for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk)
					for (ls_line *lst = chunk->first_line; lst; lst = lst->next_line)
						
{
#line 72 "inweb/literate-module/Chapter 3/Code Analysis.w"
	ls_line_analysis *sl = CREATE(ls_line_analysis);
	sl->function_defined = NULL;
	sl->preform_nonterminal_defined = NULL;
	sl->part_of_typedef = FALSE;
	sl->preform_grammar = FALSE;
	sl->C_inclusion = FALSE;
	lst->analysis_ref = (void *) sl;

}
#line 45 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
			}
		}
	}
}

#line 81 "inweb/literate-module/Chapter 3/Code Analysis.w"
linked_list *CodeAnalysis__language_types_list(ls_web *W) {
	return ((ls_web_analysis *) (W->analysis_ref))->language_types;
}

#line 85 "inweb/literate-module/Chapter 3/Code Analysis.w"
linked_list *CodeAnalysis__language_functions_list(ls_web *W) {
	return ((ls_web_analysis *) (W->analysis_ref))->language_functions;
}

#line 89 "inweb/literate-module/Chapter 3/Code Analysis.w"
linked_list *CodeAnalysis__defined_constants_list(ls_web *W) {
	return ((ls_web_analysis *) (W->analysis_ref))->defined_constants;
}

#line 93 "inweb/literate-module/Chapter 3/Code Analysis.w"
ls_paragraph_analysis *CodeAnalysis__paragraph_details(ls_line *lst) {
	ls_paragraph *par = LiterateSource__par_of_line(lst);
	if (par == NULL) return NULL;
	return (ls_paragraph_analysis *) par->analysis_ref;
}

#line 107 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__analyse_web(ls_web *W, int tangling, int weaving) {
	CodeAnalysis__analyse_definitions(W, tangling);
	LanguageMethods__subcategorise_lines(W);
	LanguageMethods__parse_types(W, WebStructure__web_language(W));
	LanguageMethods__parse_functions(W, WebStructure__web_language(W));
	LanguageMethods__further_parsing(W, WebStructure__web_language(W), weaving);
}

#line 131 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__analyse_code(ls_web *W) {
	ls_web_analysis *details = (ls_web_analysis *) (W->analysis_ref);
	if (details->analysed) return;
	details->analysed = TRUE;

	
{
#line 158 "inweb/literate-module/Chapter 3/Code Analysis.w"
	LanguageMethods__early_preweave_analysis(WebStructure__web_language(W), W);

}
#line 136 "inweb/literate-module/Chapter 3/Code Analysis.w"
;

	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE_AND_DEFINITIONS(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		if (L->preform_grammar) 
{
#line 166 "inweb/literate-module/Chapter 3/Code Analysis.w"
	CodeAnalysis__analyse_as_code(W, lst, lst->classification.operand2,
		ANY_USAGE, 0);
	CodeAnalysis__analyse_as_code(W, lst, lst->classification.operand1,
		PREFORM_IN_CODE_USAGE, PREFORM_IN_GRAMMAR_USAGE);

}
#line 142 "inweb/literate-module/Chapter 3/Code Analysis.w"

		else if ((L_chunk->chunk_type == DEFINITION_LSCT) && (L_chunk->first_line == lst))
			CodeAnalysis__analyse_as_code(W, lst, lst->classification.operand2, ANY_USAGE, 0);
		else
			CodeAnalysis__analyse_as_code(W, lst, lst->text, ANY_USAGE, 0);
	}

	LanguageMethods__late_preweave_analysis(WebStructure__web_language(W), W);
	
{
#line 172 "inweb/literate-module/Chapter 3/Code Analysis.w"
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
				for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk)
					if ((chunk->metadata.minor == FORMAT_COMMAND_MINLC) ||
					 	(chunk->metadata.minor == SILENTLY_FORMAT_COMMAND_MINLC))
					 		if (Str__ne(chunk->symbol_value, TL_IS_4232))
					 			
{
#line 184 "inweb/literate-module/Chapter 3/Code Analysis.w"
	hash_table *ht = &(TangleTargets__of_section(S)->symbols);
	hash_table_entry *hte = ReservedWords__find_hash_entry(ht, chunk->symbol_value, FALSE);
	if (hte) {
		
{
#line 202 "inweb/literate-module/Chapter 3/Code Analysis.w"
	hash_table_entry *shte = ReservedWords__find_hash_entry(ht, chunk->symbol_defined, TRUE);
	shte->language_reserved_word = hte->language_reserved_word;

}
#line 187 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
	} else {
		programming_language *pl = WebStructure__section_language(S);
		hte = ReservedWords__find_hash_entry(&(pl->built_in_keywords), chunk->symbol_value, FALSE);
		if (hte) {
			
{
#line 202 "inweb/literate-module/Chapter 3/Code Analysis.w"
	hash_table_entry *shte = ReservedWords__find_hash_entry(ht, chunk->symbol_defined, TRUE);
	shte->language_reserved_word = hte->language_reserved_word;

}
#line 192 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
		} else {
			text_stream *err = Str__new();
			WRITE_TO(err, "'%S' has no special significance, and doesn't say how to format '%S'",
				chunk->symbol_value, chunk->symbol_defined);
			WebErrors__record_at(err, chunk->onset_line);
		}
	}

}
#line 181 "inweb/literate-module/Chapter 3/Code Analysis.w"
;

}
#line 150 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
}

#line 218 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__analyse_as_code(ls_web *W, ls_line *lst, text_stream *text, int mask, int transf) {
	int start_at = -1, element_follows = FALSE;
	for (int i = 0; i < Str__len(text); i++) {
		if ((Regexp__identifier_char(Str__get_at(text, i))) ||
			((Str__get_at(text, i) == '-') && (Str__get_at(text, i+1) != '>'))) {
			if (start_at == -1) start_at = i;
		} else {
			if (start_at != -1) 
{
#line 239 "inweb/literate-module/Chapter 3/Code Analysis.w"
	int u = MISC_USAGE;
	if (element_follows) u = ELEMENT_ACCESS_USAGE;
	else if (Str__get_at(text, i) == '(') u = FCALL_USAGE;
	else if ((Str__get_at(text, i) == '>') && (start_at > 0) && (Str__get_at(text, start_at-1) == '<'))
		u = PREFORM_IN_CODE_USAGE;
	if (u & mask) {
		if (transf) u = transf;
		TEMPORARY_TEXT(identifier_found)
		for (int j = 0; start_at + j < i; j++)
			PUT_TO(identifier_found, Str__get_at(text, start_at + j));
		CodeAnalysis__analyse_find(W, lst, identifier_found, u);
		DISCARD_TEXT(identifier_found)
	}
	start_at = -1; element_follows = FALSE;

}
#line 225 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
			if (Str__get_at(text, i) == '.') element_follows = TRUE;
			else if ((Str__get_at(text, i) == '-') && (Str__get_at(text, i+1) == '>')) {
				element_follows = TRUE; i++;
			} else element_follows = FALSE;
		}
	}
	if (start_at != -1) {
		int i = Str__len(text);
		
{
#line 239 "inweb/literate-module/Chapter 3/Code Analysis.w"
	int u = MISC_USAGE;
	if (element_follows) u = ELEMENT_ACCESS_USAGE;
	else if (Str__get_at(text, i) == '(') u = FCALL_USAGE;
	else if ((Str__get_at(text, i) == '>') && (start_at > 0) && (Str__get_at(text, start_at-1) == '<'))
		u = PREFORM_IN_CODE_USAGE;
	if (u & mask) {
		if (transf) u = transf;
		TEMPORARY_TEXT(identifier_found)
		for (int j = 0; start_at + j < i; j++)
			PUT_TO(identifier_found, Str__get_at(text, start_at + j));
		CodeAnalysis__analyse_find(W, lst, identifier_found, u);
		DISCARD_TEXT(identifier_found)
	}
	start_at = -1; element_follows = FALSE;

}
#line 234 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
	}
}

#line 257 "inweb/literate-module/Chapter 3/Code Analysis.w"
hash_table_entry *CodeAnalysis__find_hash_entry_for_section(ls_section *S, text_stream *text,
	int create) {
	return ReservedWords__find_hash_entry(&(TangleTargets__of_section(S)->symbols), text, create);
}

#line 262 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__mark_reserved_word_for_section(ls_section *S, text_stream *p, int e) {
	ReservedWords__mark_reserved_word(&(TangleTargets__of_section(S)->symbols), p, e);
}

#line 266 "inweb/literate-module/Chapter 3/Code Analysis.w"
hash_table_entry *CodeAnalysis__mark_reserved_word_at_line(ls_line *lst, text_stream *p, int e) {
	if (lst == NULL) internal_error("no line for rw");
	hash_table_entry *hte =
		ReservedWords__mark_reserved_word(&(TangleTargets__of_section(LiterateSource__section_of_line(lst))->symbols), p, e);
	hte->definition_line = lst;
	return hte;
}

#line 274 "inweb/literate-module/Chapter 3/Code Analysis.w"
int CodeAnalysis__is_reserved_word_for_section(ls_section *S, text_stream *p, int e) {
	return ReservedWords__is_reserved_word(&(TangleTargets__of_section(S)->symbols), p, e);
}

#line 278 "inweb/literate-module/Chapter 3/Code Analysis.w"
ls_line *CodeAnalysis__get_defn_line(ls_section *S, text_stream *p, int e) {
	hash_table_entry *hte = ReservedWords__find_hash_entry(&(TangleTargets__of_section(S)->symbols), p, FALSE);
	if ((hte) && (hte->language_reserved_word & (1 << (e % 32)))) return hte->definition_line;
	return NULL;
}

#line 284 "inweb/literate-module/Chapter 3/Code Analysis.w"
language_function *CodeAnalysis__get_function(ls_section *S, text_stream *p, int e) {
	hash_table_entry *hte = ReservedWords__find_hash_entry(&(TangleTargets__of_section(S)->symbols), p, FALSE);
	if ((hte) && (hte->language_reserved_word & (1 << (e % 32)))) return hte->as_function;
	return NULL;
}

#line 306 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__analyse_find(ls_web *W, ls_line *lst, text_stream *identifier, int u) {
	hash_table_entry *hte =
		CodeAnalysis__find_hash_entry_for_section(LiterateSource__section_of_line(lst), identifier, FALSE);
	if (hte == NULL) return;
	hash_table_entry_usage *hteu = NULL, *loop = NULL;
	LOOP_OVER_LINKED_LIST(loop, hash_table_entry_usage, hte->usages)
		if (LiterateSource__par_of_line(lst) == loop->usage_recorded_at) {
			hteu = loop; break;
		}
	if (hteu == NULL) {
		hteu = CREATE(hash_table_entry_usage);
		hteu->form_of_usage = 0;
		hteu->usage_recorded_at = LiterateSource__par_of_line(lst);
		ADD_TO_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages);
	}
	hteu->form_of_usage |= u;
}

#line 328 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__analyse_definitions(ls_web *W, int tangling) {
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
				for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk)
					for (ls_line *lst = chunk->first_line; lst; lst = lst->next_line)
						if (lst->classification.major == DEFINITION_MAJLC)
							
{
#line 341 "inweb/literate-module/Chapter 3/Code Analysis.w"
	if ((lst->classification.minor == ENUMERATE_COMMAND_MINLC) && (tangling)) {
		text_stream *from = chunk->symbol_value;
		chunk->symbol_value = Str__new();
		Enumerations__define(chunk->symbol_value, chunk->symbol_defined, from, lst, S);
		chunk->code_excerpt = CodeExcerpts__from_illiterate_uncommented_code(chunk->symbol_value, lst);
	}
	CodeAnalysis__mark_reserved_word_at_line(lst, chunk->symbol_defined, CONSTANT_COLOUR);
	Ctags__note_defined_constant(lst, chunk->symbol_defined, W);

}
#line 337 "inweb/literate-module/Chapter 3/Code Analysis.w"
;
}

#line 355 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__write_makefile(ls_web *W, filename *F, text_stream *platform,
	pathname *path_to_inweb_materials) {
	pathname *P = W->path_to_web;
	text_stream *short_name = Pathnames__directory_name(P);
	if ((Str__len(short_name) == 0) ||
		(Str__eq(short_name, TL_IS_4233)) || (Str__eq(short_name, TL_IS_4234)))
		short_name = TL_IS_4235;
	TEMPORARY_TEXT(leafname)
	WRITE_TO(leafname, "%S.mkscript", short_name);
	filename *prototype = Filenames__in(P, leafname);
	DISCARD_TEXT(leafname)
	if (!(TextFiles__exists(prototype)))
		prototype = Filenames__in(path_to_inweb_materials, TL_IS_4236);
	Makefiles__write(W, prototype, F, platform);
}

#line 371 "inweb/literate-module/Chapter 3/Code Analysis.w"
void CodeAnalysis__write_gitignore(ls_web *W, filename *F,
	pathname *path_to_inweb_materials) {
	pathname *P = W->path_to_web;
	text_stream *short_name = Pathnames__directory_name(P);
	if ((Str__len(short_name) == 0) ||
		(Str__eq(short_name, TL_IS_4237)) || (Str__eq(short_name, TL_IS_4238)))
		short_name = TL_IS_4239;
	TEMPORARY_TEXT(leafname)
	WRITE_TO(leafname, "%S.giscript", short_name);
	filename *prototype = Filenames__in(P, leafname);
	DISCARD_TEXT(leafname)
	if (!(TextFiles__exists(prototype)))
		prototype = Filenames__in(path_to_inweb_materials, TL_IS_4240);
	Git__write_gitignore(prototype, F);
}

#line 13 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
int IfdefTags__ifdef_valency(text_stream *tag) {
	if (Str__begins_with(tag, TL_IS_4241)) return 1;
	if (Str__begins_with(tag, TL_IS_4242)) return -1;
	return 0;
}

#line 19 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
void IfdefTags__conditional_identifier(OUTPUT_STREAM, text_stream *tag) {
	switch (IfdefTags__ifdef_valency(tag)) {
		case 1: Str__substr(OUT, Str__at(tag, 6), Str__end(tag)); break;
		case -1: Str__substr(OUT, Str__at(tag, 7), Str__end(tag)); break;
	}
}

#line 29 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
void IfdefTags__open_ifdefs(OUTPUT_STREAM, ls_paragraph *par) {
	if ((par) && (par->taggings)) {
		TEMPORARY_TEXT(identifier)
		ls_section *S = LiterateSource__section_of_par(par);
		literate_source_tagging *pt;
		LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings) {
			switch (IfdefTags__ifdef_valency(pt->the_tag)) {
				case 1:
					Str__clear(identifier);
					IfdefTags__conditional_identifier(identifier, pt->the_tag);
					LanguageMethods__open_ifdef(OUT, WebStructure__section_language(S), identifier, TRUE);
					break;
				case -1:
					Str__clear(identifier);
					IfdefTags__conditional_identifier(identifier, pt->the_tag);
					LanguageMethods__open_ifdef(OUT, WebStructure__section_language(S), identifier, FALSE);
					break;
			}
		}
		DISCARD_TEXT(identifier)
	}
}

#line 57 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
void IfdefTags__close_ifdefs(OUTPUT_STREAM, ls_paragraph *par) {
	if ((par) && (par->taggings)) {
		TEMPORARY_TEXT(identifier)
		ls_section *S = LiterateSource__section_of_par(par);
		literate_source_tagging *pt;
		LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings) {
			switch (IfdefTags__ifdef_valency(pt->the_tag)) {
				case 1:
					Str__clear(identifier);
					IfdefTags__conditional_identifier(identifier, pt->the_tag);
					LanguageMethods__close_ifdef(OUT, WebStructure__section_language(S), identifier, TRUE);
					break;
				case -1:
					Str__clear(identifier);
					IfdefTags__conditional_identifier(identifier, pt->the_tag);
					LanguageMethods__close_ifdef(OUT, WebStructure__section_language(S), identifier, FALSE);
					break;
			}
		}
		DISCARD_TEXT(identifier)
	}
}

#line 83 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
void IfdefTags__show_endnote_on_ifdefs(heterogeneous_tree *tree, tree_node *ap, ls_paragraph *par) {
	int d = 0, sense = 1;
	
{
#line 92 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
	if ((par) && (par->taggings)) {
		int c = 0;
		literate_source_tagging *pt;
		LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
			if (IfdefTags__ifdef_valency(pt->the_tag) == sense) {
				TEMPORARY_TEXT(identifier)
				IfdefTags__conditional_identifier(identifier, pt->the_tag);
				if (c++ == 0) {
					if (d++ == 0) {
						tree_node *E = WeaveTree__endnote(tree);
						Trees__make_child(E, ap); ap = E;
						TextWeaver__commentary_text(tree, ap, TL_IS_4244);
					} else {
						TextWeaver__commentary_text(tree, ap, TL_IS_4245);
					}
				} else {
					TextWeaver__commentary_text(tree, ap, TL_IS_4246);
				}
				TextWeaver__commentary_text(tree, ap, identifier);
			}
		if (c > 0) {
			if (c == 1) TextWeaver__commentary_text(tree, ap, TL_IS_4247);
			else TextWeaver__commentary_text(tree, ap, TL_IS_4248);
			if (sense == 1) TextWeaver__commentary_text(tree, ap, TL_IS_4249);
			else TextWeaver__commentary_text(tree, ap, TL_IS_4250);
		}
	}


}
#line 85 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
;
	sense = -1;
	
{
#line 92 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
	if ((par) && (par->taggings)) {
		int c = 0;
		literate_source_tagging *pt;
		LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
			if (IfdefTags__ifdef_valency(pt->the_tag) == sense) {
				TEMPORARY_TEXT(identifier)
				IfdefTags__conditional_identifier(identifier, pt->the_tag);
				if (c++ == 0) {
					if (d++ == 0) {
						tree_node *E = WeaveTree__endnote(tree);
						Trees__make_child(E, ap); ap = E;
						TextWeaver__commentary_text(tree, ap, TL_IS_4244);
					} else {
						TextWeaver__commentary_text(tree, ap, TL_IS_4245);
					}
				} else {
					TextWeaver__commentary_text(tree, ap, TL_IS_4246);
				}
				TextWeaver__commentary_text(tree, ap, identifier);
			}
		if (c > 0) {
			if (c == 1) TextWeaver__commentary_text(tree, ap, TL_IS_4247);
			else TextWeaver__commentary_text(tree, ap, TL_IS_4248);
			if (sense == 1) TextWeaver__commentary_text(tree, ap, TL_IS_4249);
			else TextWeaver__commentary_text(tree, ap, TL_IS_4250);
		}
	}


}
#line 87 "inweb/literate-module/Chapter 3/Conditional Compilation.w"
;
	if (d > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4243);
}

#line 27 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
enumeration_set *Enumerations__find(text_stream *post) {
	enumeration_set *es = NULL;
	LOOP_OVER(es, enumeration_set)
		if (Str__eq(post, es->postfix))
			return es;
	return NULL;
}

#line 40 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
void Enumerations__define(OUTPUT_STREAM, text_stream *symbol,
	text_stream *from, ls_line *lst, ls_section *S) {
	TEMPORARY_TEXT(pf)
	
{
#line 57 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, symbol, U"%c*_(%C+?)")) Str__copy(pf, mr.exp[0]);
	else {
		WebErrors__issue_at(TL_IS_4251, lst);
		WRITE_TO(pf, "BOGUS");
	}
	Regexp__dispose_of(&mr);

}
#line 43 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
;
	enumeration_set *es = Enumerations__find(pf);
	if (Str__len(from) == 0) 
{
#line 66 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
	if (es) {
		if (es->stub) WRITE("(%S+", es->stub);
		WRITE("%d", es->next_free_value++);
		if (es->stub) WRITE(")");
	} else WebErrors__issue_at(TL_IS_4252, lst);

}
#line 45 "inweb/literate-module/Chapter 3/Enumerated Constants.w"

	else 
{
#line 73 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
	if (es) WebErrors__issue_at(TL_IS_4253, lst);
	else {
		es = CREATE(enumeration_set);
		es->postfix = Str__duplicate(pf);
		es->stub = NULL;
		if ((Str__len(from) < 8) &&
			((Regexp__match(NULL, from, U"%d+")) ||
				(Regexp__match(NULL, from, U"-%d+")))) {
			es->first_value = Str__atoi(from, 0);
			es->next_free_value = es->first_value + 1;
		} else {
			es->stub = Str__duplicate(from);
			es->first_value = 0;
			es->next_free_value = 1;
		}
	}
	if (es->stub) WRITE("(%S+", es->stub);
	WRITE("%d", es->first_value);
	if (es->stub) WRITE(")");

}
#line 46 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
;
	DISCARD_TEXT(pf)
	if (es) {
		es->last_observed_at = lst;
		es->last_observed_in = S;
	}
}

#line 98 "inweb/literate-module/Chapter 3/Enumerated Constants.w"
void Enumerations__define_extents(OUTPUT_STREAM, tangle_target *target,
	programming_language *lang, tangle_docket *docket) {
	enumeration_set *es;
	LOOP_OVER(es, enumeration_set) {
		TEMPORARY_TEXT(symbol)
		TEMPORARY_TEXT(value)
		WRITE_TO(symbol, "NO_DEFINED_%S_VALUES", es->postfix);
		WRITE_TO(value, "%d", es->next_free_value - es->first_value);
		ls_code_excerpt *miniature = CodeExcerpts__from_illiterate_uncommented_code(value, es->last_observed_at);
		LanguageMethods__start_definition(OUT, lang, symbol, miniature,
			es->last_observed_in, es->last_observed_at, docket);
		DISCARD_TEXT(symbol)
		DISCARD_TEXT(value)
	}
}

#line 23 "inweb/literate-module/Chapter 3/Types and Functions.w"
language_type *first_cst_alphabetically = NULL;

#line 25 "inweb/literate-module/Chapter 3/Types and Functions.w"
language_type *Functions__new_struct(ls_web *W, text_stream *name, ls_section *S,
	ls_paragraph *par, ls_line *lst) {
	language_type *str = CREATE(language_type);
	
{
#line 36 "inweb/literate-module/Chapter 3/Types and Functions.w"
	str->structure_name = Str__duplicate(name);
	str->structure_header_at = lst;
	str->structure_header_in = S;
	str->tangled = FALSE;
	str->typedef_ends = NULL;
	str->incorporates = NEW_LINKED_LIST(language_type);
	str->elements = NEW_LINKED_LIST(structure_element);
	str->classdef = FALSE;
	str->id_val = NULL;
	str->allocation_size = 1;

}
#line 28 "inweb/literate-module/Chapter 3/Types and Functions.w"
;
	CodeAnalysis__mark_reserved_word_at_line(lst, str->structure_name, TYPE_COLOUR);
	
{
#line 48 "inweb/literate-module/Chapter 3/Types and Functions.w"
	ParagraphTags__tag(par, TL_IS_4254);
	ADD_TO_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W));
	ls_paragraph_analysis *P = CodeAnalysis__paragraph_details(lst);
	ADD_TO_LINKED_LIST(str, language_type, P->structures);
	WebIndexing__index_structure_at(str->structure_name, LiterateSource__par_of_line(lst));

}
#line 30 "inweb/literate-module/Chapter 3/Types and Functions.w"
;
	
{
#line 55 "inweb/literate-module/Chapter 3/Types and Functions.w"
	str->next_cst_alphabetically = NULL;
	if (first_cst_alphabetically == NULL) first_cst_alphabetically = str;
	else {
		int placed = FALSE;
		language_type *last = NULL;
		for (language_type *seq = first_cst_alphabetically; seq;
			seq = seq->next_cst_alphabetically) {
			if (Str__cmp(str->structure_name, seq->structure_name) < 0) {
				if (seq == first_cst_alphabetically) {
					str->next_cst_alphabetically = first_cst_alphabetically;
					first_cst_alphabetically = str;
				} else {
					last->next_cst_alphabetically = str;
					str->next_cst_alphabetically = seq;
				}
				placed = TRUE;
				break;
			}
			last = seq;
		}
		if (placed == FALSE) last->next_cst_alphabetically = str;
	}

}
#line 31 "inweb/literate-module/Chapter 3/Types and Functions.w"
;
	return str;
}

#line 95 "inweb/literate-module/Chapter 3/Types and Functions.w"
structure_element *Functions__new_element(language_type *str, text_stream *elname,
	ls_line *lst, ls_section *S) {
	CodeAnalysis__mark_reserved_word_at_line(lst, elname, ELEMENT_COLOUR);
	structure_element *elt = CREATE(structure_element);
	elt->element_name = Str__duplicate(elname);
	elt->allow_sharing = FALSE;
	elt->element_created_at = S;
	if (LanguageMethods__share_element(WebStructure__section_language(S), elname))
		elt->allow_sharing = TRUE;
	ADD_TO_LINKED_LIST(elt, structure_element, str->elements);
	return elt;
}

#line 109 "inweb/literate-module/Chapter 3/Types and Functions.w"
language_type *Functions__find_structure(ls_web *W, text_stream *name) {
	language_type *str;
	LOOP_OVER_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W))
		if (Str__eq(name, str->structure_name))
			return str;
	return NULL;
}

#line 136 "inweb/literate-module/Chapter 3/Types and Functions.w"
language_function *Functions__new_function(text_stream *fname, ls_line *lst,
	ls_section *S) {
	ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
	
{
#line 179 "inweb/literate-module/Chapter 3/Types and Functions.w"
	ls_paragraph_analysis *P = CodeAnalysis__paragraph_details(lst);
	language_function *fn;
	LOOP_OVER_LINKED_LIST(fn, language_function, P->functions)
		if (Str__eq(fname, fn->function_name))
			return fn;

}
#line 139 "inweb/literate-module/Chapter 3/Types and Functions.w"
;
	hash_table_entry *hte =
		CodeAnalysis__mark_reserved_word_at_line(lst, fname, FUNCTION_COLOUR);
	language_function *fn = CREATE(language_function);
	hte->as_function = fn;
	
{
#line 155 "inweb/literate-module/Chapter 3/Types and Functions.w"
	fn->function_name = Str__duplicate(fname);
	fn->function_arguments = Str__new();
	fn->function_type = Str__new();
	fn->within_namespace = FALSE;
	fn->called_from_other_sections = FALSE;
	fn->call_freely = FALSE;
	fn->function_section = S;
	fn->function_header_at = lst;
	fn->usage_described = FALSE;
	if ((Str__eq_wide_string(fname, U"main")) &&
		(WebStructure__section_language(S)->C_like))
		fn->usage_described = TRUE;
	fn->no_conditionals = 0;

}
#line 144 "inweb/literate-module/Chapter 3/Types and Functions.w"
;
	
{
#line 186 "inweb/literate-module/Chapter 3/Types and Functions.w"
	ls_paragraph_analysis *P = CodeAnalysis__paragraph_details(lst);
	if (P) ADD_TO_LINKED_LIST(fn, language_function, P->functions);
	L->function_defined = fn;
	ls_web *W = S->owning_chapter->owning_web;
	ADD_TO_LINKED_LIST(fn, language_function, CodeAnalysis__language_functions_list(W));
	WebIndexing__index_function_at(fn->function_name, LiterateSource__par_of_line(lst));

}
#line 145 "inweb/literate-module/Chapter 3/Types and Functions.w"
;
	if (WebStructure__section_language(S)->supports_namespaces)
		
{
#line 194 "inweb/literate-module/Chapter 3/Types and Functions.w"
	text_stream *declared_namespace = NULL;
	text_stream *ambient_namespace = LiterateSource__unit_namespace(S->literate_source);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, fname, U"(%c+::)%c*")) {
		declared_namespace = mr.exp[0];
		fn->within_namespace = TRUE;
	} else if ((Str__eq_wide_string(fname, U"main")) &&
		(Str__eq_wide_string(ambient_namespace, U"Main::")))
		declared_namespace = TL_IS_4255;
	if ((Str__ne(declared_namespace, ambient_namespace)) &&
		(LiterateSource__par_contains_very_early_code(LiterateSource__par_of_line(lst)) == FALSE)) {
		TEMPORARY_TEXT(err_mess)
		if (Str__len(declared_namespace) == 0)
			WRITE_TO(err_mess, "Function '%S' should have namespace prefix '%S'",
				fname, ambient_namespace);
		else if (Str__len(ambient_namespace) == 0)
			WRITE_TO(err_mess, "Function '%S' declared in a section with no namespace",
				fname);
		else
			WRITE_TO(err_mess, "Function '%S' declared in a section with the wrong namespace '%S'",
				fname, ambient_namespace);
		WebErrors__issue_at(err_mess, lst);
		DISCARD_TEXT(err_mess)
	}
	Regexp__dispose_of(&mr);

}
#line 147 "inweb/literate-module/Chapter 3/Types and Functions.w"
;
	return fn;
}

#line 223 "inweb/literate-module/Chapter 3/Types and Functions.w"
ls_paragraph *Functions__declaration_lsparagraph(language_function *fn) {
	return LiterateSource__par_of_line(fn->function_header_at);
}

#line 231 "inweb/literate-module/Chapter 3/Types and Functions.w"
int Functions__used_elsewhere(language_function *fn) {
	ls_paragraph *par = Functions__declaration_lsparagraph(fn);
	ls_section *S = LiterateSource__section_of_par(par);
	hash_table_entry *hte =
		CodeAnalysis__find_hash_entry_for_section(fn->function_section,
			fn->function_name, FALSE);
	hash_table_entry_usage *hteu = NULL;
	LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages)
		if ((Functions__declaration_lsparagraph(fn) != hteu->usage_recorded_at) &&
			(S == LiterateSource__section_of_par(hteu->usage_recorded_at)))
			return TRUE;
	LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages)
		if (S != LiterateSource__section_of_par(hteu->usage_recorded_at))
			return TRUE;
	return FALSE;
}

#line 253 "inweb/literate-module/Chapter 3/Types and Functions.w"
void Functions__catalogue(ls_section *S, int functions_too) {
	ls_web *W = S->owning_chapter->owning_web;
	language_type *str;
	LOOP_OVER_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W))
		if (str->structure_header_in == S)
			PRINT(" %S ", str->structure_name);
	if (functions_too) {
		language_function *fn;
		LOOP_OVER_LINKED_LIST(fn, language_function, CodeAnalysis__language_functions_list(W))
			if (fn->function_section == S)
				PRINT("\n                     %S", fn->function_name);
	}
}

#line 17 "inweb/literate-module/Chapter 3/Reserved Words.w"
int ReservedWords__hash_code_from_word(text_stream *text) {
    unsigned int hash_code = 0;
    string_position p = Str__start(text);
    switch(Str__get(p)) {
    	case '-': if (Str__len(text) == 1) break; 
    		
    	case '0': case '1': case '2': case '3': case '4':
    	case '5': case '6': case '7': case '8': case '9': {
    		int numeric = TRUE;
    		
			for (p = Str__forward(p); Str__in_range(p); p = Str__forward(p))
				if (Characters__isdigit(Str__get(p)) == FALSE) numeric = FALSE;
			if (numeric) return NUMBER_HASH;
		}
    }
    for (p=Str__start(text); Str__in_range(p); p = Str__forward(p))
       hash_code = (hash_code*30011) + Str__get(p);
    return (int) (1+(hash_code % (HASH_TAB_SIZE-1))); 
}

#line 47 "inweb/literate-module/Chapter 3/Reserved Words.w"
void ReservedWords__initialise_hash_table(hash_table *HT) {
	HT->safety_code = HASH_SAFETY_CODE;
	for (int i=0; i<HASH_TAB_SIZE; i++) HT->analysis_hash[i] = NULL;
}

#line 69 "inweb/literate-module/Chapter 3/Reserved Words.w"
hash_table_entry *ReservedWords__find_hash_entry(hash_table *HT, text_stream *text, int create) {
	int h = ReservedWords__hash_code_from_word(text);
	if (h == NUMBER_HASH) return NULL;
	if (HT == NULL) return NULL;
	if ((h<0) || (h>=HASH_TAB_SIZE)) internal_error("hash code out of range");
	if (HT->safety_code != HASH_SAFETY_CODE) internal_error("uninitialised HT");
	if (HT->analysis_hash[h] != NULL) {
		hash_table_entry *hte = NULL;
		LOOP_OVER_LINKED_LIST(hte, hash_table_entry, HT->analysis_hash[h]) {
			if (Str__eq(hte->hash_key, text))
				return hte;
		}
	}
	if (create) {
		hash_table_entry *hte = CREATE(hash_table_entry);
		hte->language_reserved_word = 0;
		hte->hash_key = Str__duplicate(text);
		hte->usages = NEW_LINKED_LIST(hash_table_entry_usage);
		hte->definition_line = NULL;
		hte->as_function = NULL;
		if (HT->analysis_hash[h] == NULL)
			HT->analysis_hash[h] = NEW_LINKED_LIST(hash_table_entry);
		ADD_TO_LINKED_LIST(hte, hash_table_entry, HT->analysis_hash[h]);
		return hte;
	}
	return NULL;
}

#line 100 "inweb/literate-module/Chapter 3/Reserved Words.w"
hash_table_entry *ReservedWords__mark_reserved_word(hash_table *HT, text_stream *p, int e) {
	hash_table_entry *hte = ReservedWords__find_hash_entry(HT, p, TRUE);
	hte->language_reserved_word |= (1 << (e % 32));
	hte->definition_line = NULL;
	hte->as_function = NULL;
	return hte;
}

#line 108 "inweb/literate-module/Chapter 3/Reserved Words.w"
int ReservedWords__is_reserved_word(hash_table *HT, text_stream *p, int e) {
	hash_table_entry *hte = ReservedWords__find_hash_entry(HT, p, FALSE);
	if ((hte) && (hte->language_reserved_word & (1 << (e % 32)))) return TRUE;
	return FALSE;
}

#line 16 "inweb/literate-module/Chapter 3/The Painter.w"
int colouring_state = PLAIN_COLOUR;
int painter_count = 1;
void Painter__reset_syntax_colouring(programming_language *pl) {
	colouring_state = PLAIN_COLOUR;
	painter_count = 1;
}

#line 68 "inweb/literate-module/Chapter 3/The Painter.w"
custom_colour *Painter__custom(text_stream *T, inchar32_t like, linked_list *L) {
	custom_colour *cc = CREATE(custom_colour);
	cc->name = Str__duplicate(T);
	cc->like_this = like;
	cc->value = 0;
	for (int i=0; i<Str__len(T); i++) {
		if (cc->value == 0) {
			inchar32_t candidate = Str__get_at(T, i);
			
{
#line 91 "inweb/literate-module/Chapter 3/The Painter.w"
	TEMPORARY_TEXT(ct)
	PUT_TO(ct, candidate);
	if (Str__includes(TL_IS_4256, ct) == FALSE) {
		int found = FALSE;
		custom_colour *ecc;
		LOOP_OVER_LINKED_LIST(ecc, custom_colour, L)
			if (candidate == ecc->value)
				found = TRUE;
		if (found == FALSE) cc->value = candidate;
	}
	DISCARD_TEXT(ct)

}
#line 76 "inweb/literate-module/Chapter 3/The Painter.w"
;
		}
	}
	for (inchar32_t candidate = '1'; candidate <= '9'; candidate++)
		if (cc->value == 0)
			
{
#line 91 "inweb/literate-module/Chapter 3/The Painter.w"
	TEMPORARY_TEXT(ct)
	PUT_TO(ct, candidate);
	if (Str__includes(TL_IS_4256, ct) == FALSE) {
		int found = FALSE;
		custom_colour *ecc;
		LOOP_OVER_LINKED_LIST(ecc, custom_colour, L)
			if (candidate == ecc->value)
				found = TRUE;
		if (found == FALSE) cc->value = candidate;
	}
	DISCARD_TEXT(ct)

}
#line 81 "inweb/literate-module/Chapter 3/The Painter.w"
;
	for (inchar32_t candidate = 'A'; candidate <= 'Z'; candidate++)
		if (cc->value == 0)
			
{
#line 91 "inweb/literate-module/Chapter 3/The Painter.w"
	TEMPORARY_TEXT(ct)
	PUT_TO(ct, candidate);
	if (Str__includes(TL_IS_4256, ct) == FALSE) {
		int found = FALSE;
		custom_colour *ecc;
		LOOP_OVER_LINKED_LIST(ecc, custom_colour, L)
			if (candidate == ecc->value)
				found = TRUE;
		if (found == FALSE) cc->value = candidate;
	}
	DISCARD_TEXT(ct)

}
#line 84 "inweb/literate-module/Chapter 3/The Painter.w"
;
	if (cc->value == 0) cc->value = NOT_A_COLOUR;
	ADD_TO_LINKED_LIST(cc, custom_colour, L);
	return cc;
}

#line 106 "inweb/literate-module/Chapter 3/The Painter.w"
inchar32_t Painter__colour(linked_list *L, text_stream *T) {
	if (Str__eq(T, TL_IS_4257)) return STRING_COLOUR;
	if (Str__eq(T, TL_IS_4258)) return FUNCTION_COLOUR;
	if (Str__eq(T, TL_IS_4259)) return DEFINITION_COLOUR;
	if (Str__eq(T, TL_IS_4260)) return RESERVED_COLOUR;
	if (Str__eq(T, TL_IS_4261)) return ELEMENT_COLOUR;
	if (Str__eq(T, TL_IS_4262)) return IDENTIFIER_COLOUR;
	if (Str__eq(T, TL_IS_4263)) return CHARACTER_COLOUR;
	if (Str__eq(T, TL_IS_4264)) return CONSTANT_COLOUR;
	if (Str__eq(T, TL_IS_4265)) return PLAIN_COLOUR;
	if (Str__eq(T, TL_IS_4266)) return EXTRACT_COLOUR;
	if (Str__eq(T, TL_IS_4267)) return TYPE_COLOUR;
	if (Str__eq(T, TL_IS_4268)) return COMMENT_COLOUR;
	custom_colour *ecc;
	LOOP_OVER_LINKED_LIST(ecc, custom_colour, L)
		if (Str__eq(T, ecc->name))
			return ecc->value;
	return NOT_A_COLOUR;
}

#line 126 "inweb/literate-module/Chapter 3/The Painter.w"
text_stream *Painter__colour_classname(programming_language *pl, inchar32_t col) {
	switch (col) {
		case DEFINITION_COLOUR: return TL_IS_4269;
		case FUNCTION_COLOUR:   return TL_IS_4270;
		case RESERVED_COLOUR:   return TL_IS_4271;
		case ELEMENT_COLOUR:    return TL_IS_4272;
		case IDENTIFIER_COLOUR: return TL_IS_4273;
		case TYPE_COLOUR:       return TL_IS_4274;
		case CHARACTER_COLOUR:  return TL_IS_4275;
		case CONSTANT_COLOUR:   return TL_IS_4276;
		case STRING_COLOUR:     return TL_IS_4277;
		case PLAIN_COLOUR:      return TL_IS_4278;
		case EXTRACT_COLOUR:    return TL_IS_4279;
		case COMMENT_COLOUR:    return TL_IS_4280;
	}
	if (pl) {
		custom_colour *ecc;
		LOOP_OVER_LINKED_LIST(ecc, custom_colour, pl->custom_colours)
			if (col == ecc->value)
				return Painter__colour_classname(pl, ecc->like_this);
	}
	return NULL;
}

#line 150 "inweb/literate-module/Chapter 3/The Painter.w"
inchar32_t Painter__flatten(programming_language *pl, inchar32_t col) {
	switch (col) {
		case DEFINITION_COLOUR:
		case FUNCTION_COLOUR:
		case RESERVED_COLOUR:
		case ELEMENT_COLOUR:
		case IDENTIFIER_COLOUR:
		case CHARACTER_COLOUR:
		case CONSTANT_COLOUR:
		case STRING_COLOUR:
		case PLAIN_COLOUR:
		case EXTRACT_COLOUR:
		case COMMENT_COLOUR:
		case NEWLINE_COLOUR:
		case UNQUOTED_COLOUR:
		case TYPE_COLOUR:
		case NOT_A_COLOUR:
			return col;
	}
	custom_colour *ecc;
	LOOP_OVER_LINKED_LIST(ecc, custom_colour, pl->custom_colours)
		if (col == ecc->value)
			return Painter__flatten(pl, ecc->like_this);
	return NOT_A_COLOUR;
}

#line 180 "inweb/literate-module/Chapter 3/The Painter.w"
int Painter__syntax_colour(programming_language *pl,
	hash_table *HT, text_stream *matter, text_stream *colouring, int with_comments,
	int flatten) {
	int from = 0, to = Str__len(matter) - 1;
	if (with_comments) {
		TEMPORARY_TEXT(part_before_comment)
		TEMPORARY_TEXT(part_within_comment)
		int found = FALSE;
		found = LanguageMethods__parse_comment(pl,
			matter, part_before_comment, part_within_comment);
		if (found) {
			int N = Str__len(matter);
			for (int i=Str__len(part_before_comment); i<N; i++)
				Str__put_at(colouring, i, COMMENT_COLOUR);
			from = 0; to = Str__len(part_before_comment);
		}
		DISCARD_TEXT(part_before_comment)
		DISCARD_TEXT(part_within_comment)
	}
	Painter__syntax_colour_inner(pl, HT, matter, colouring, from, to);
	if (flatten)
		for (int i=0; i<Str__len(colouring); i++)
			Str__put_at(colouring, i, Painter__flatten(pl, Str__get_at(colouring, i)));
	return FALSE;
}

#line 206 "inweb/literate-module/Chapter 3/The Painter.w"
void Painter__syntax_colour_inner(programming_language *pl,
	hash_table *HT, text_stream *matter, text_stream *colouring, int from, int to) {
	
{
#line 214 "inweb/literate-module/Chapter 3/The Painter.w"
	inchar32_t squote = Str__get_first_char(pl->character_literal);
	inchar32_t squote_escape = Str__get_first_char(pl->character_literal_escape);
	inchar32_t dquote = Str__get_first_char(pl->string_literal);
	inchar32_t dquote_escape = Str__get_first_char(pl->string_literal_escape);
	for (int i=from; i <= to; i++) {
		inchar32_t skip = NOT_A_COLOUR;
		int one_off = -1, will_be = -1, glob = 1;
		switch (colouring_state) {
			case PLAIN_COLOUR: {
				inchar32_t c = Str__get_at(matter, i);
				if (c == dquote) {
					colouring_state = STRING_COLOUR;
					break;
				}
				if (c == squote) {
					colouring_state = CHARACTER_COLOUR;
					break;
				}
				if (Str__includes_at(matter, i, pl->multiline_comment_open)) {
					one_off = COMMENT_COLOUR; will_be = COMMENT_COLOUR;
					glob = Str__len(pl->multiline_comment_open);
				} else if (Str__includes_at(matter, i, pl->line_comment)) {
					one_off = COMMENT_COLOUR; will_be = PLAIN_COLOUR;
					glob = Str__len(matter) - i;
				} else if (Painter__identifier_at(pl, matter, colouring, i)) {
					one_off = IDENTIFIER_COLOUR;
				}
				break;
			}
			case COMMENT_COLOUR:
				if (Str__includes_at(matter, i, pl->multiline_comment_close)) {
					one_off = COMMENT_COLOUR; will_be = PLAIN_COLOUR;
					glob = Str__len(pl->multiline_comment_close);
				}
				break;
			case CHARACTER_COLOUR: {
				inchar32_t c = Str__get_at(matter, i);
				if (c == squote) will_be = PLAIN_COLOUR;
				if (c == squote_escape) skip = CHARACTER_COLOUR;
				break;
			}
			case STRING_COLOUR: {
				inchar32_t c = Str__get_at(matter, i);
				if (c == dquote) will_be = PLAIN_COLOUR;
				if (c == dquote_escape) skip = STRING_COLOUR;
				break;
			}
		}
		for (int j=0; j<glob; j++) {
			if (one_off >= 0) Str__put_at(colouring, i+j, (inchar32_t) one_off);
			else Str__put_at(colouring, i+j, (inchar32_t) colouring_state);
		}
		i += glob - 1;
		if (will_be >= 0) colouring_state = will_be;
		if ((skip != NOT_A_COLOUR) && (i<to)) {
			i++; Str__put_at(colouring, i, skip);
		}
	}

}
#line 208 "inweb/literate-module/Chapter 3/The Painter.w"
;
	
{
#line 274 "inweb/literate-module/Chapter 3/The Painter.w"
	int base = -1, dec_possible = TRUE, contiguous = 0, past_exp = FALSE, minus_allowed = TRUE;
	for (int i=from; i <= to; i++) {
		if ((Str__get_at(colouring, i) == PLAIN_COLOUR) ||
			(Str__get_at(colouring, i) == IDENTIFIER_COLOUR)) {
			inchar32_t c = Str__get_at(matter, i);
			if (Str__includes_at(matter, i, pl->binary_literal_prefix)) {
				base = 2;
				for (int j=0; j<Str__len(pl->binary_literal_prefix); j++)
					Str__put_at(colouring, i+j, (char) CONSTANT_COLOUR);
				dec_possible = TRUE; contiguous++;
				i += Str__len(pl->binary_literal_prefix) - 1;
				continue;
			}
			if (Str__includes_at(matter, i, pl->octal_literal_prefix)) {
				base = 8;
				for (int j=0; j<Str__len(pl->octal_literal_prefix); j++)
					Str__put_at(colouring, i+j, (char) CONSTANT_COLOUR);
				dec_possible = TRUE; contiguous++;
				i += Str__len(pl->octal_literal_prefix) - 1;
				continue;
			}
			if (Str__includes_at(matter, i, pl->hexadecimal_literal_prefix)) {
				base = 16;
				for (int j=0; j<Str__len(pl->hexadecimal_literal_prefix); j++)
					Str__put_at(colouring, i+j, (char) CONSTANT_COLOUR);
				dec_possible = TRUE; contiguous++;
				i += Str__len(pl->hexadecimal_literal_prefix) - 1;
				continue;
			}
			if ((Str__includes_at(matter, i, pl->negative_literal_prefix)) &&
				(((base == -1) && (dec_possible)) ||
				 ((past_exp) && (minus_allowed)))) {
				base = 10; contiguous++;
				for (int j=0; j<Str__len(pl->negative_literal_prefix); j++)
					Str__put_at(colouring, i+j, (char) CONSTANT_COLOUR);
				i += Str__len(pl->negative_literal_prefix) - 1;
				minus_allowed = FALSE;
				continue;
			}
			if ((Str__includes_at(matter, i, pl->decimal_point_infix)) &&
				(base == 10) && (contiguous > 0)) {
				contiguous++;
				for (int j=0; j<Str__len(pl->decimal_point_infix); j++)
					Str__put_at(colouring, i+j, (char) CONSTANT_COLOUR);
				i += Str__len(pl->decimal_point_infix) - 1;
				continue;
			}
			if ((Str__includes_at(matter, i, pl->exponent_infix)) &&
				(base == 10) && (contiguous > 0) && (past_exp == FALSE)) {
				contiguous++;
				for (int j=0; j<Str__len(pl->exponent_infix); j++)
					Str__put_at(colouring, i+j, (char) CONSTANT_COLOUR);
				i += Str__len(pl->exponent_infix) - 1;
				past_exp = TRUE; minus_allowed = TRUE;
				continue;
			}
			int pass = FALSE;
			switch (base) {
				case -1:
					if ((dec_possible) && (Characters__isdigit(c))) {
						base = 10; pass = TRUE;
					}
					break;
				case 2:
					if ((c == '0') || (c == '1')) pass = TRUE;
					break;
				case 8:
					if ((Characters__isdigit(c)) &&
						(c != '8') && (c != '9')) pass = TRUE;
					break;
				case 10:
					if (Characters__isdigit(c)) pass = TRUE;
					break;
				case 16:
					if (Characters__isdigit(c)) pass = TRUE;
					inchar32_t d = Characters__tolower(c);
					if ((d == 'a') || (d == 'b') || (d == 'c') ||
						(d == 'd') || (d == 'e') || (d == 'f')) pass = TRUE;
					break;
			}
			if (pass) {
				Str__put_at(colouring, i, (char) CONSTANT_COLOUR);
				contiguous++;
			} else {
				if (Characters__is_whitespace(c)) dec_possible = TRUE;
				else dec_possible = FALSE;
				base = -1; contiguous = 0; past_exp = FALSE; minus_allowed = TRUE;
			}
		}
	}

}
#line 209 "inweb/literate-module/Chapter 3/The Painter.w"
;
	
{
#line 395 "inweb/literate-module/Chapter 3/The Painter.w"
	if (pl->program)
		Painter__execute(HT, pl->program, matter, colouring, from, to, painter_count++);

}
#line 210 "inweb/literate-module/Chapter 3/The Painter.w"
;
}

#line 371 "inweb/literate-module/Chapter 3/The Painter.w"
int Painter__identifier_at(programming_language *pl,
	text_stream *matter, text_stream *colouring, int i) {
	inchar32_t c = Str__get_at(matter, i);
	if ((i > 0) && (Str__get_at(colouring, i-1) == IDENTIFIER_COLOUR)) {
		if ((c == '_') ||
			((c >= 'A') && (c <= 'Z')) ||
			((c >= 'a') && (c <= 'z')) ||
			((c >= '0') && (c <= '9'))) return TRUE;
		if ((c == ':') && (pl->supports_namespaces)) return TRUE;
	} else {
		inchar32_t d = 0;
		if (i > 0) d = Str__get_at(matter, i);
		if ((d >= '0') && (d <= '9')) return FALSE;
		if ((c == '_') ||
			((c >= 'A') && (c <= 'Z')) ||
			((c >= 'a') && (c <= 'z'))) return TRUE;
	}
	return FALSE;
}

#line 404 "inweb/literate-module/Chapter 3/The Painter.w"
void Painter__execute(hash_table *HT, colouring_language_block *block, text_stream *matter,
	text_stream *colouring, int from, int to, int N) {
	if (block == NULL) internal_error("no block");
	TEMPORARY_TEXT(colouring_at_start)
	Str__copy(colouring_at_start, colouring);
	colouring_rule *rule;
	LOOP_OVER_LINKED_LIST(rule, colouring_rule, block->rules) {
		switch (block->run) {
			case WHOLE_LINE_CRULE_RUN:
				Painter__execute_rule(HT, rule, matter, colouring, from, to,
					(N == 0)?1:N);
				break;
			case CHARACTERS_CRULE_RUN:
				for (int i=from; i<=to; i++)
					Painter__execute_rule(HT, rule, matter, colouring, i, i, i-from+1);
				break;
			case CHARACTERS_IN_CRULE_RUN:
				for (int count=1, i=from; i<=to; i++)
					for (int j=0; j<Str__len(block->char_set); j++)
						if (Str__get_at(matter, i) == Str__get_at(block->char_set, j) ) {
							Painter__execute_rule(HT, rule, matter, colouring, i, i, count++);
							break;
						}
				break;
			case INSTANCES_CRULE_RUN: {
				int L = Str__len(block->run_instance) - 1;
				if (L >= 0)
					for (int count=1, i=from; i<=to - L; i++)
						if (Str__includes_at(matter, i, block->run_instance)) {
							Painter__execute_rule(HT, rule, matter, colouring, i, i+L, count++);
							i += L;
						}
				break;
			}
			case MATCHES_CRULE_RUN:
				for (int count=1, i=from; i<=to; i++) {
					int L = Languages__match_regexp_set_from(&(block->mr), matter, block->match_regexp_text, i);
					if (L > 0) {
						Painter__execute_rule(HT, rule, matter, colouring, i, i+L-1, count++);
						i += L-1;
					}
				}
				break;
			case BRACKETS_CRULE_RUN:
				for (int i=0; i<MAX_BRACKETED_SUBEXPRESSIONS; i++)
					if (block->mr.exp[i])
						Str__clear(block->mr.exp[i]);
				if (Languages__match_regexp_set(&(block->mr), matter, block->match_regexp_text))
					for (int count=1, i=0; i<MAX_BRACKETED_SUBEXPRESSIONS; i++)
						if (block->mr.exp_at[i] >= 0)
							Painter__execute_rule(HT, rule, matter, colouring,
								block->mr.exp_at[i],
								block->mr.exp_at[i] + Str__len(block->mr.exp[i])-1,
								count++);
				break;
			default: {
				int ident_from = -1, count = 1;
				for (int i=from; i<=to; i++) {
					int col = (int) Str__get_at(colouring_at_start, i);
					if ((col == block->run) ||
						((block->run == UNQUOTED_COLOUR) &&
							((col != STRING_COLOUR) && (col != CHARACTER_COLOUR)))) {
						if (ident_from == -1) ident_from = i;
					} else {
						if (ident_from >= 0)
							Painter__execute_rule(HT, rule, matter, colouring, ident_from, i-1, count++);
						ident_from = -1;
					}
				}
				if (ident_from >= 0)
					Painter__execute_rule(HT, rule, matter, colouring, ident_from, to, count++);
				break;
			}
		}
	}
	DISCARD_TEXT(colouring_at_start)
}

#line 485 "inweb/literate-module/Chapter 3/The Painter.w"
void Painter__execute_rule(hash_table *HT, colouring_rule *rule, text_stream *matter,
	text_stream *colouring, int from, int to, int N) {
	if (Painter__satisfies(HT, rule, matter, colouring, from, to, N) == rule->sense)
		Painter__follow(HT, rule, matter, colouring, from, to);
}

#line 501 "inweb/literate-module/Chapter 3/The Painter.w"
int Painter__satisfies(hash_table *HT, colouring_rule *rule, text_stream *matter,
	text_stream *colouring, int from, int to, int N) {
	if (rule->number > 0) {
		if (rule->number_of > 0) {
			if (rule->number != ((N-1)%(rule->number_of)) + 1) return FALSE;
		} else {
			if (rule->number != N) return FALSE;
		}
	} else if (Languages__nonempty_regexp_set(rule->match_regexp_text)) {
		TEMPORARY_TEXT(T)
		for (int j=from; j<=to; j++) PUT_TO(T, Str__get_at(matter, j));
		int rv = Languages__match_regexp_set(&(rule->mr), T, rule->match_regexp_text);
		DISCARD_TEXT(T)
		if (rv == FALSE) return FALSE;
	} else if (Str__len(rule->match_text) > 0) {
		if ((rule->match_prefix == UNSPACED_RULE_PREFIX) ||
			(rule->match_prefix == SPACED_RULE_PREFIX) ||
			(rule->match_prefix == OPTIONALLY_SPACED_RULE_PREFIX)) {
			int pos = from;
			if (rule->match_prefix != UNSPACED_RULE_PREFIX) {
				while ((pos > 0) && (Characters__is_whitespace(Str__get_at(rule->match_text, pos-1)))) pos--;
				if ((rule->match_prefix == SPACED_RULE_PREFIX) && (pos == from))
					return FALSE;
			}
			if (Str__includes_at(matter,
				pos-Str__len(rule->match_text), rule->match_text) == FALSE)
				return FALSE;
			rule->fix_position = pos-Str__len(rule->match_text);
		} else if ((rule->match_prefix == UNSPACED_RULE_SUFFIX) ||
			(rule->match_prefix == SPACED_RULE_SUFFIX) ||
			(rule->match_prefix == OPTIONALLY_SPACED_RULE_SUFFIX)) {
			int pos = to + 1;
			if (rule->match_prefix != UNSPACED_RULE_SUFFIX) {
				while ((pos < Str__len(rule->match_text)) && (Characters__is_whitespace(Str__get_at(rule->match_text, pos)))) pos++;
				if ((rule->match_prefix == SPACED_RULE_SUFFIX) && (pos == from))
					return FALSE;
			}
			if (Str__includes_at(matter, pos, rule->match_text) == FALSE)
				return FALSE;
			rule->fix_position = pos;
		} else {
			if (Str__len(rule->match_text) != to-from+1)
				return FALSE;
			for (int i=from; i<=to; i++)
				if (Str__get_at(matter, i) != Str__get_at(rule->match_text, i-from))
					return FALSE;
		}
	} else if (rule->match_keyword_of_colour != NOT_A_COLOUR) {
		TEMPORARY_TEXT(id)
		Str__substr(id, Str__at(matter, from), Str__at(matter, to+1));
		int rw = ReservedWords__is_reserved_word(HT, id, (int) rule->match_keyword_of_colour);
		DISCARD_TEXT(id)
		if (rw == FALSE) return FALSE;
	} else if (rule->match_colour != NOT_A_COLOUR) {
		for (int i=from; i<=to; i++)
			if (Str__get_at(colouring, i) != rule->match_colour)
				return FALSE;
	}
	return TRUE;
}

#line 565 "inweb/literate-module/Chapter 3/The Painter.w"
void Painter__follow(hash_table *HT, colouring_rule *rule, text_stream *matter,
	text_stream *colouring, int from, int to) {
	if (rule->execute_block)
		Painter__execute(HT, rule->execute_block, matter, colouring, from, to, 0);
	else if (rule->debug) 
{
#line 581 "inweb/literate-module/Chapter 3/The Painter.w"
	PRINT("[%d, %d] text: ", from, to);
	for (int i=from; i<=to; i++)
		PUT_TO(STDOUT, Str__get_at(matter, i));
	PRINT("\n[%d, %d] cols: ", from, to);
	for (int i=from; i<=to; i++)
		PUT_TO(STDOUT, Str__get_at(colouring, i));
	PRINT("\n");

}
#line 569 "inweb/literate-module/Chapter 3/The Painter.w"

	else {
		if (rule->set_to_colour != NOT_A_COLOUR)
			for (int i=from; i<=to; i++)
				Str__put_at(colouring, i, rule->set_to_colour);
		if (rule->set_prefix_to_colour != NOT_A_COLOUR)
			for (int i=rule->fix_position; i<rule->fix_position+Str__len(rule->match_text); i++)
				Str__put_at(colouring, i, rule->set_prefix_to_colour);
	}
}

#line 592 "inweb/literate-module/Chapter 3/The Painter.w"
linked_list *Painter__lines(filename *F) {
	linked_list *L = NEW_LINKED_LIST(text_stream);
	TextFiles__read(F, FALSE, "unable to read file of textual extract", TRUE,
		&Painter__text_file_helper, NULL, L);
	int n = -1, c = 0;
	text_stream *T;
	LOOP_OVER_LINKED_LIST(T, text_stream, L) {
		c++;
		if (Str__is_whitespace(T) == FALSE)
			n = c;
	}
	if (n >= 0) {
		linked_list *R = NEW_LINKED_LIST(text_stream);
		c = 0;
		LOOP_OVER_LINKED_LIST(T, text_stream, L)
			if (++c <= n)
				ADD_TO_LINKED_LIST(T, text_stream, R);
		return R;
	}
	return L;
}

#line 614 "inweb/literate-module/Chapter 3/The Painter.w"
void Painter__text_file_helper(text_stream *text, text_file_position *tfp, void *state) {
	linked_list *L = (linked_list *) state;
	ADD_TO_LINKED_LIST(Str__duplicate(text), text_stream, L);
}

#line 619 "inweb/literate-module/Chapter 3/The Painter.w"
void Painter__colour_file(programming_language *pl, filename *F, text_stream *to, text_stream *coloured) {
	linked_list *L = Painter__lines(F);
	if (pl) Painter__reset_syntax_colouring(pl);
	int c = 1;
	text_stream *T;
	LOOP_OVER_LINKED_LIST(T, text_stream, L) {
		if (c++ > 1) { PUT_TO(to, '\n'); PUT_TO(coloured, NEWLINE_COLOUR); }
		Str__trim_white_space_at_end(T);
		TEMPORARY_TEXT(ST)
		TEMPORARY_TEXT(SC)
		LOOP_THROUGH_TEXT(pos, T)
			if (Str__get(pos) == '\t')
				WRITE_TO(ST, "    ");
			else
				PUT_TO(ST, Str__get(pos));
		if (pl) {
			Painter__syntax_colour(pl, (pl)?(&(pl->built_in_keywords)):NULL, ST, SC, TRUE, FALSE);
		} else {
			LOOP_THROUGH_TEXT(pos, ST)
				PUT_TO(SC, PLAIN_COLOUR);
		}
		WRITE_TO(to, "%S", ST);
		WRITE_TO(coloured, "%S", SC);
	}
	if (c > 0) { PUT_TO(to, '\n'); PUT_TO(coloured, NEWLINE_COLOUR); }
}

#line 651 "inweb/literate-module/Chapter 3/The Painter.w"
int Painter__parse_comment(programming_language *pl,
	text_stream *line, text_stream *part_before_comment, text_stream *part_within_comment) {
	int q_mode = 0, c_mode = 0, non_white_space = FALSE, c_position = -1, c_end = -1;
	for (int i=0; i<Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		switch (c_mode) {
			case 0: 
{
#line 685 "inweb/literate-module/Chapter 3/The Painter.w"
	switch (q_mode) {
		case 0: 
{
#line 692 "inweb/literate-module/Chapter 3/The Painter.w"
	if (!(Characters__is_whitespace(c))) non_white_space = TRUE;
	if (c == Str__get_first_char(pl->string_literal)) q_mode = 2;
	else if (c == Str__get_first_char(pl->character_literal)) q_mode = 1;
	else if (Str__includes_at(line, i, pl->multiline_comment_open)) {
		c_mode = 2; c_position = i; non_white_space = FALSE;
		i += Str__len(pl->multiline_comment_open) - 1;
	} else if (Str__includes_at(line, i, pl->line_comment)) {
		c_mode = 1; c_position = i; c_end = Str__len(line); non_white_space = FALSE;
		i += Str__len(pl->line_comment) - 1;
	} else if (Str__includes_at(line, i, pl->whole_line_comment)) {
		int material_exists = FALSE;
		for (int j=0; j<i; j++)
			if (!(Characters__is_whitespace(Str__get_at(line, j))))
				material_exists = TRUE;
		if (material_exists == FALSE) {
			c_mode = 1; c_position = i; c_end = Str__len(line);
			non_white_space = FALSE;
			i += Str__len(pl->whole_line_comment) - 1;
		}
	}

}
#line 686 "inweb/literate-module/Chapter 3/The Painter.w"
; break;
		case 1: 
{
#line 714 "inweb/literate-module/Chapter 3/The Painter.w"
	if (!(Characters__is_whitespace(c))) non_white_space = TRUE;
	if (c == Str__get_first_char(pl->character_literal_escape)) i += 1;
	if (c == Str__get_first_char(pl->character_literal)) q_mode = 0;
	q_mode = 0;

}
#line 687 "inweb/literate-module/Chapter 3/The Painter.w"
; break;
		case 2: 
{
#line 720 "inweb/literate-module/Chapter 3/The Painter.w"
	if (!(Characters__is_whitespace(c))) non_white_space = TRUE;
	if (c == Str__get_first_char(pl->string_literal_escape)) i += 1;
	if (c == Str__get_first_char(pl->string_literal)) q_mode = 0;
	q_mode = 0;

}
#line 688 "inweb/literate-module/Chapter 3/The Painter.w"
; break;
	}

}
#line 657 "inweb/literate-module/Chapter 3/The Painter.w"
; break;
			case 1: 
{
#line 682 "inweb/literate-module/Chapter 3/The Painter.w"
	;

}
#line 658 "inweb/literate-module/Chapter 3/The Painter.w"
; break;
			case 2: 
{
#line 677 "inweb/literate-module/Chapter 3/The Painter.w"
	if (Str__includes_at(line, i, pl->multiline_comment_close)) {
		c_mode = 0; c_end = i; i += Str__len(pl->multiline_comment_close) - 1;
	}

}
#line 659 "inweb/literate-module/Chapter 3/The Painter.w"
; break;
		}
	}
	if (c_mode == 2) c_end = Str__len(line);
	if ((c_position >= 0) && (non_white_space == FALSE)) {
		Str__clear(part_before_comment);
		for (int i=0; i<c_position; i++)
			PUT_TO(part_before_comment, Str__get_at(line, i));
		Str__clear(part_within_comment);
		for (int i=c_position + 2; i<c_end; i++)
			PUT_TO(part_within_comment, Str__get_at(line, i));
		Str__trim_white_space_at_end(part_within_comment);
		return TRUE;
	}
	return FALSE;
}

#line 32 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__parse_types(ls_web *W, programming_language *pl) {
	VOID_METHOD_CALL(pl, PARSE_TYPES_PAR_MTID, W);
}

#line 42 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__parse_functions(ls_web *W, programming_language *pl) {
	VOID_METHOD_CALL(pl, PARSE_FUNCTIONS_PAR_MTID, W);
}

#line 54 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__further_parsing(ls_web *W, programming_language *pl, int weaving) {
	VOID_METHOD_CALL(pl, FURTHER_PARSING_PAR_MTID, W, weaving);
}

#line 67 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__subcategorise_line(programming_language *pl, ls_line *lst) {
	VOID_METHOD_CALL(pl, SUBCATEGORISE_LINE_PAR_MTID, lst);
}

#line 71 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__subcategorise_lines(ls_web *W) {
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
				for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk)
					for (ls_line *lst = chunk->first_line; lst; lst = lst->next_line)
						if (LiterateSource__is_code_chunk(chunk))
							LanguageMethods__subcategorise_line(WebStructure__section_language(S), lst);
}

#line 93 "inweb/literate-module/Chapter 3/Language Methods.w"
int LanguageMethods__parse_comment(programming_language *pl,
	text_stream *line, text_stream *before, text_stream *within) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, PARSE_COMMENT_TAN_MTID, line, before, within);
	return rv;
}

#line 112 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__shebang(OUTPUT_STREAM, programming_language *pl, ls_web *W, tangle_target *target) {
	VOID_METHOD_CALL(pl, SHEBANG_TAN_MTID, OUT, W, target);
}

#line 122 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__additional_early_matter(text_stream *OUT, programming_language *pl, ls_web *W, tangle_target *target, tangle_docket *docket) {
	VOID_METHOD_CALL(pl, ADDITIONAL_EARLY_MATTER_TAN_MTID, OUT, W, target, docket);
}

#line 141 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__start_definition(OUTPUT_STREAM, programming_language *pl,
	text_stream *term, ls_code_excerpt *body, ls_section *S, ls_line *lst, tangle_docket *docket) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, START_DEFN_TAN_MTID, OUT, term, body, S, lst, docket);
	if (rv == FALSE)
		WebErrors__issue_at(TL_IS_4281, lst);
}

#line 149 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__prolong_definition(OUTPUT_STREAM, programming_language *pl,
	text_stream *more, ls_section *S, ls_line *lst, tangle_docket *docket) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, PROLONG_DEFN_TAN_MTID, OUT, more, S, lst, docket);
	if (rv == FALSE)
		WebErrors__issue_at(TL_IS_4282, lst);
}

#line 157 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__end_definition(OUTPUT_STREAM, programming_language *pl,
	ls_section *S, ls_line *lst, tangle_docket *docket) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, END_DEFN_TAN_MTID, OUT, S, lst, docket);
}

#line 171 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__additional_predeclarations(OUTPUT_STREAM, programming_language *pl,
	tangle_docket *docket, ls_web *W) {
	VOID_METHOD_CALL(pl, ADDITIONAL_PREDECLARATIONS_TAN_MTID, OUT, docket, W);
}

#line 187 "inweb/literate-module/Chapter 3/Language Methods.w"
int LanguageMethods__special_tangle_command(OUTPUT_STREAM, programming_language *pl, text_stream *data) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, TANGLE_COMMAND_TAN_MTID, OUT, data);
	return rv;
}

#line 200 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__insert_in_tangle(OUTPUT_STREAM, int *did, programming_language *pl, ls_line *lst, tangle_docket *docket) {
	VOID_METHOD_CALL(pl, TANGLE_EXTRA_LINE_TAN_MTID, OUT, did, lst, docket);
}

#line 213 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__insert_line_marker(OUTPUT_STREAM, programming_language *pl, ls_line *lst) {
	programming_language *override = WebStructure__line_language(lst);
	if (override) pl = override;
	VOID_METHOD_CALL(pl, INSERT_LINE_MARKER_TAN_MTID, OUT, lst);
}

#line 229 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__before_holon_expansion(OUTPUT_STREAM, programming_language *pl, tangle_docket *D, ls_paragraph *par) {
	VOID_METHOD_CALL(pl, BEFORE_HOLON_EXPANSION_TAN_MTID, D, OUT, par);
}
void LanguageMethods__after_holon_expansion(OUTPUT_STREAM, programming_language *pl, tangle_docket *D, ls_paragraph *par) {
	VOID_METHOD_CALL(pl, AFTER_HOLON_EXPANSION_TAN_MTID, D, OUT, par);
}

#line 246 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__open_ifdef(OUTPUT_STREAM, programming_language *pl, text_stream *symbol, int sense) {
	VOID_METHOD_CALL(pl, OPEN_IFDEF_TAN_MTID, OUT, symbol, sense);
}
void LanguageMethods__close_ifdef(OUTPUT_STREAM, programming_language *pl, text_stream *symbol, int sense) {
	VOID_METHOD_CALL(pl, CLOSE_IFDEF_TAN_MTID, OUT, symbol, sense);
}

#line 259 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__comment(OUTPUT_STREAM, programming_language *pl, text_stream *comm) {
	VOID_METHOD_CALL(pl, COMMENT_TAN_MTID, OUT, comm);
}

#line 271 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__tangle_line(OUTPUT_STREAM, programming_language *pl, text_stream *original) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, TANGLE_LINE_UNUSUALLY_TAN_MTID, OUT, original);
	if (rv == FALSE) WRITE("%S", original);
}

#line 283 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__gnabehs(OUTPUT_STREAM, programming_language *pl, ls_web *W) {
	VOID_METHOD_CALL(pl, GNABEHS_TAN_MTID, OUT, W);
}

#line 295 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__additional_tangling(programming_language *pl, ls_web *W, tangle_target *target) {
	VOID_METHOD_CALL(pl, ADDITIONAL_TANGLING_TAN_MTID, W, target);
}

#line 307 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__begin_weave(ls_section *S, weave_order *wv) {
	VOID_METHOD_CALL(WebStructure__section_language(S), BEGIN_WEAVE_WEA_MTID, S, wv);
}

#line 317 "inweb/literate-module/Chapter 3/Language Methods.w"
int LanguageMethods__skip_in_weaving(programming_language *pl, weave_order *wv, ls_line *lst) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, SKIP_IN_WEAVING_WEA_MTID, wv, lst);
	return rv;
}

#line 332 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__reset_syntax_colouring(programming_language *pl) {
	VOID_METHOD_CALL_WITHOUT_ARGUMENTS(pl, RESET_SYNTAX_COLOURING_WEA_MTID);
}

#line 343 "inweb/literate-module/Chapter 3/Language Methods.w"
int LanguageMethods__syntax_colour(programming_language *pl,
	weave_order *wv, ls_line *lst, text_stream *matter, text_stream *colouring,
	pathname *path_to_inweb) {
	for (int i=0; i < Str__len(matter); i++) Str__put_at(colouring, i, PLAIN_COLOUR);
	int rv = FALSE;
	programming_language *colour_as = lst->owning_chunk->extract_language;
	if (colour_as == NULL) colour_as = pl;
	ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
	if (ParagraphTags__is_tagged_with(LiterateSource__par_of_line(lst), TL_IS_4283)) {
		programming_language *prepl = Languages__find(wv->weave_web, TL_IS_4284);
		if ((L->preform_nonterminal_defined) || (L->preform_grammar))
			if (prepl) colour_as = prepl;
	}
	if (colour_as)
		INT_METHOD_CALL(rv, colour_as, SYNTAX_COLOUR_WEA_MTID, wv, lst,
			matter, colouring);
	return rv;
}

#line 371 "inweb/literate-module/Chapter 3/Language Methods.w"
int LanguageMethods__weave_code_line(OUTPUT_STREAM, programming_language *pl, weave_order *wv,
	ls_web *W, ls_chapter *C, ls_section *S, ls_line_analysis *L, text_stream *matter, text_stream *concluding_comment) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, WEAVE_CODE_LINE_WEA_MTID, OUT, wv, W, C, S, L, matter, concluding_comment);
	return rv;
}

#line 395 "inweb/literate-module/Chapter 3/Language Methods.w"
void LanguageMethods__early_preweave_analysis(programming_language *pl, ls_web *W) {
	VOID_METHOD_CALL(pl, ANALYSIS_ANA_MTID, W);
}
void LanguageMethods__late_preweave_analysis(programming_language *pl, ls_web *W) {
	VOID_METHOD_CALL(pl, POST_ANALYSIS_ANA_MTID, W);
}

#line 409 "inweb/literate-module/Chapter 3/Language Methods.w"
int LanguageMethods__share_element(programming_language *pl, text_stream *element_name) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, pl, SHARE_ELEMENT_ANA_MTID, element_name);
	return rv;
}

#line 418 "inweb/literate-module/Chapter 3/Language Methods.w"
int LanguageMethods__supports_definitions(programming_language *pl) {
	if (Str__len(pl->start_definition) > 0) return TRUE;
	if (Str__len(pl->prolong_definition) > 0) return TRUE;
	if (Str__len(pl->end_definition) > 0) return TRUE;
	return FALSE;
}

#line 16 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__add_fallbacks(programming_language *pl) {
	if (Methods__provided(pl->methods, PARSE_TYPES_PAR_MTID) == FALSE)
		METHOD_ADD(pl, PARSE_TYPES_PAR_MTID, ACMESupport__parse_types);
	if (Methods__provided(pl->methods, PARSE_FUNCTIONS_PAR_MTID) == FALSE)
		METHOD_ADD(pl, PARSE_FUNCTIONS_PAR_MTID, ACMESupport__parse_functions);
	if (Methods__provided(pl->methods, ANALYSIS_ANA_MTID) == FALSE)
		METHOD_ADD(pl, ANALYSIS_ANA_MTID, ACMESupport__analyse_code);
	if (Methods__provided(pl->methods, POST_ANALYSIS_ANA_MTID) == FALSE)
		METHOD_ADD(pl, POST_ANALYSIS_ANA_MTID, ACMESupport__post_analysis);
	if (Methods__provided(pl->methods, PARSE_COMMENT_TAN_MTID) == FALSE)
		METHOD_ADD(pl, PARSE_COMMENT_TAN_MTID, Painter__parse_comment);
	if (Methods__provided(pl->methods, COMMENT_TAN_MTID) == FALSE)
		METHOD_ADD(pl, COMMENT_TAN_MTID, ACMESupport__comment);
	if (Methods__provided(pl->methods, SHEBANG_TAN_MTID) == FALSE)
		METHOD_ADD(pl, SHEBANG_TAN_MTID, ACMESupport__shebang);
	if (Methods__provided(pl->methods, BEFORE_HOLON_EXPANSION_TAN_MTID) == FALSE)
		METHOD_ADD(pl, BEFORE_HOLON_EXPANSION_TAN_MTID, ACMESupport__before_holon_expansion);
	if (Methods__provided(pl->methods, AFTER_HOLON_EXPANSION_TAN_MTID) == FALSE)
		METHOD_ADD(pl, AFTER_HOLON_EXPANSION_TAN_MTID, ACMESupport__after_holon_expansion);
	if (Methods__provided(pl->methods, START_DEFN_TAN_MTID) == FALSE)
		METHOD_ADD(pl, START_DEFN_TAN_MTID, ACMESupport__start_definition);
	if (Methods__provided(pl->methods, PROLONG_DEFN_TAN_MTID) == FALSE)
		METHOD_ADD(pl, PROLONG_DEFN_TAN_MTID, ACMESupport__prolong_definition);
	if (Methods__provided(pl->methods, END_DEFN_TAN_MTID) == FALSE)
		METHOD_ADD(pl, END_DEFN_TAN_MTID, ACMESupport__end_definition);
	if (Methods__provided(pl->methods, OPEN_IFDEF_TAN_MTID) == FALSE)
		METHOD_ADD(pl, OPEN_IFDEF_TAN_MTID, ACMESupport__I6_open_ifdef);
	if (Methods__provided(pl->methods, CLOSE_IFDEF_TAN_MTID) == FALSE)
		METHOD_ADD(pl, CLOSE_IFDEF_TAN_MTID, ACMESupport__I6_close_ifdef);
	if (Methods__provided(pl->methods, INSERT_LINE_MARKER_TAN_MTID) == FALSE)
		METHOD_ADD(pl, INSERT_LINE_MARKER_TAN_MTID, ACMESupport__insert_line_marker);
	if (Methods__provided(pl->methods, BEGIN_WEAVE_WEA_MTID) == FALSE)
		METHOD_ADD(pl, BEGIN_WEAVE_WEA_MTID, ACMESupport__begin_weave);
	if (Methods__provided(pl->methods, RESET_SYNTAX_COLOURING_WEA_MTID) == FALSE)
		METHOD_ADD(pl, RESET_SYNTAX_COLOURING_WEA_MTID, ACMESupport__reset_syntax_colouring);
	if (Methods__provided(pl->methods, SYNTAX_COLOUR_WEA_MTID) == FALSE)
		METHOD_ADD(pl, SYNTAX_COLOUR_WEA_MTID, ACMESupport__syntax_colour);
}

#line 60 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__expand(OUTPUT_STREAM, text_stream *prototype, text_stream *S,
	int N, filename *F) {
	if (Str__len(prototype) > 0) {
		for (int i=0; i<Str__len(prototype); i++) {
			inchar32_t c = Str__get_at(prototype, i);
			if ((c == '%') && (Str__get_at(prototype, i+1) == 'S') && (S)) {
				WRITE("%S", S);
				i++;
			} else if ((c == '%') && (Str__get_at(prototype, i+1) == 'd') && (N >= 0)) {
				WRITE("%d", N);
				i++;
			} else if ((c == '%') && (Str__get_at(prototype, i+1) == 'f') && (F)) {
				WRITE("%/f", F);
				i++;
			} else {
				PUT(c);
			}
		}
	}
}

#line 84 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__shebang(programming_language *pl, text_stream *OUT, ls_web *W,
	tangle_target *target) {
	ACMESupport__expand(OUT, pl->shebang, NULL, -1, NULL);
}

#line 89 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__before_holon_expansion(programming_language *pl, tangle_docket *docket,
	OUTPUT_STREAM, ls_paragraph *par) {
	text_stream *prefix =
		Conventions__get_textual_from(docket->conventions, TANGLED_BETWEEN_LSCONVENTION);
	if (Str__len(prefix) > 0)
		ACMESupport__expand(OUT, prefix, NULL, -1, NULL);
}

#line 97 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__after_holon_expansion(programming_language *pl, tangle_docket *docket,
	OUTPUT_STREAM, ls_paragraph *par) {
	text_stream *suffix =
		Conventions__get_textual2_from(docket->conventions, TANGLED_BETWEEN_LSCONVENTION);
	if (Str__len(suffix) > 0)
		ACMESupport__expand(OUT, suffix, NULL, -1, NULL);
}

#line 105 "inweb/literate-module/Chapter 3/ACME Support.w"
int ACMESupport__start_definition(programming_language *pl, text_stream *OUT,
	text_stream *term, ls_code_excerpt *body, ls_section *S, ls_line *lst, tangle_docket *docket) {
	if (LanguageMethods__supports_definitions(pl)) {
		TEMPORARY_TEXT(header)
		ACMESupport__expand(header, pl->start_definition, term, -1, NULL);
		Tangler__tangle_code_excerpt(OUT, header, body, pl->end_definition, TL_IS_4285, docket, TL_IS_4286);
		DISCARD_TEXT(header)
		WRITE("\n");
		return TRUE;
	}
	return FALSE;
}

#line 118 "inweb/literate-module/Chapter 3/ACME Support.w"
int ACMESupport__prolong_definition(programming_language *pl,
	text_stream *OUT, text_stream *more, ls_section *S, ls_line *lst, tangle_docket *docket) {
	if (LanguageMethods__supports_definitions(pl)) {
		ACMESupport__expand(OUT, pl->prolong_definition, NULL, -1, NULL);
		Tangler__tangle_literate_code_fragment(OUT, more, docket, lst);
		return TRUE;
	}
	return FALSE;
}

#line 128 "inweb/literate-module/Chapter 3/ACME Support.w"
int ACMESupport__end_definition(programming_language *pl,
	text_stream *OUT, ls_section *S, ls_line *lst, tangle_docket *docket) {
	if (LanguageMethods__supports_definitions(pl)) {
		ACMESupport__expand(OUT, pl->end_definition, NULL, -1, NULL);
		return TRUE;
	}
	return FALSE;
}

#line 137 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__I6_open_ifdef(programming_language *pl,
	text_stream *OUT, text_stream *symbol, int sense) {
	if (sense) ACMESupport__expand(OUT, pl->start_ifdef, symbol, -1, NULL);
	else ACMESupport__expand(OUT, pl->start_ifndef, symbol, -1, NULL);
}

#line 143 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__I6_close_ifdef(programming_language *pl,
	text_stream *OUT, text_stream *symbol, int sense) {
	if (sense) ACMESupport__expand(OUT, pl->end_ifdef, symbol, -1, NULL);
	else ACMESupport__expand(OUT, pl->end_ifndef, symbol, -1, NULL);
}

#line 149 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__insert_line_marker(programming_language *pl,
	text_stream *OUT, ls_line *lst) {
	ACMESupport__expand(OUT, pl->line_marker, NULL,
		lst->origin.line_count, lst->origin.text_file_filename);
}

#line 155 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__comment(programming_language *pl,
	text_stream *OUT, text_stream *comm) {
	if (Str__len(pl->multiline_comment_open) > 0) {
		ACMESupport__expand(OUT, pl->multiline_comment_open, NULL, -1, NULL);
		WRITE(" %S ", comm);
		ACMESupport__expand(OUT, pl->multiline_comment_close, NULL, -1, NULL);
		WRITE("\n");
	} else if (Str__len(pl->line_comment) > 0) {
		ACMESupport__expand(OUT, pl->line_comment, NULL, -1, NULL);
		WRITE(" %S\n", comm);
	} else if (Str__len(pl->whole_line_comment) > 0) {
		ACMESupport__expand(OUT, pl->whole_line_comment, NULL, -1, NULL);
		WRITE(" %S\n", comm);
	}
}

#line 174 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__parse_types(programming_language *self, ls_web *W) {
	if (Languages__nonempty_regexp_set(WebStructure__web_language(W)->type_notation)) {
		ls_chapter *C;
		ls_section *S;
		LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
			if (WebStructure__section_language(S) == WebStructure__web_language(W)) {
				text_stream *line = lst->classification.operand1;
				match_results mr = Regexp__create_mr();
				if (Languages__match_regexp_set(&mr, line, WebStructure__web_language(W)->type_notation)) {
					CodeAnalysis__mark_reserved_word_at_line(lst, mr.exp[0], TYPE_COLOUR);
				}
				Regexp__dispose_of(&mr);
			}
		}
	}
}

#line 194 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__parse_functions(programming_language *self, ls_web *W) {
	if (Languages__nonempty_regexp_set(WebStructure__web_language(W)->function_notation)) {
		ls_chapter *C;
		ls_section *S;
		LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
			if (WebStructure__section_language(S) == WebStructure__web_language(W)) {
				text_stream *line = lst->classification.operand1;
				match_results mr = Regexp__create_mr();
				if (Languages__match_regexp_set(&mr, line,
					WebStructure__section_language(S)->function_notation))
					Functions__new_function(mr.exp[0], lst, S);
				Regexp__dispose_of(&mr);
			}
		}
	}
}

#line 219 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__post_analysis(programming_language *self, ls_web *W) {
	int check_namespaces = Conventions__get_int(W, NAMESPACES_ENFORCED_LSCONVENTION);
	language_function *fn;
	LOOP_OVER_LINKED_LIST(fn, language_function, CodeAnalysis__language_functions_list(W)) {
		hash_table_entry *hte =
			CodeAnalysis__find_hash_entry_for_section(fn->function_section,
				fn->function_name, FALSE);
		if (hte) {
			hash_table_entry_usage *hteu;
			LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages) {
				if ((hteu->form_of_usage & FCALL_USAGE) || (fn->within_namespace))
					if (LiterateSource__section_of_par(hteu->usage_recorded_at) != fn->function_section)
						fn->called_from_other_sections = TRUE;
			}
		}
		if ((fn->within_namespace != fn->called_from_other_sections)
			&& (check_namespaces)
			&& (fn->call_freely == FALSE)) {
			if (fn->within_namespace)
				WebErrors__issue_at(
					TL_IS_4287,
					fn->function_header_at);
			else
				WebErrors__issue_at(
					TL_IS_4288,
					fn->function_header_at);
		}
	}
}

#line 253 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__analyse_code(programming_language *self, ls_web *W) {
	language_function *fn;
	LOOP_OVER_LINKED_LIST(fn, language_function, CodeAnalysis__language_functions_list(W))
		CodeAnalysis__find_hash_entry_for_section(fn->function_section,
			fn->function_name, TRUE);
	language_type *str;
	structure_element *elt;
	LOOP_OVER_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W))
		LOOP_OVER_LINKED_LIST(elt, structure_element, str->elements)
			if (elt->allow_sharing == FALSE)
				CodeAnalysis__find_hash_entry_for_section(elt->element_created_at,
					elt->element_name, TRUE);
}

#line 270 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__begin_weave(programming_language *pl, ls_section *S, weave_order *wv) {
	reserved_word *rw;
	LOOP_OVER_LINKED_LIST(rw, reserved_word, pl->reserved_words)
		CodeAnalysis__mark_reserved_word_for_section(S, rw->word, rw->colour);
}

#line 279 "inweb/literate-module/Chapter 3/ACME Support.w"
void ACMESupport__reset_syntax_colouring(programming_language *pl) {
	Painter__reset_syntax_colouring(pl);
}

#line 283 "inweb/literate-module/Chapter 3/ACME Support.w"
int ACMESupport__syntax_colour(programming_language *pl,
	weave_order *wv, ls_line *lst, text_stream *matter, text_stream *colouring) {
	ls_section *S = LiterateSource__section_of_line(lst);
	hash_table *ht = &(TangleTargets__of_section(S)->symbols);
	if (pl != WebStructure__section_language(S)) ht = &(pl->built_in_keywords);
	return Painter__syntax_colour(pl, ht, matter, colouring, FALSE, TRUE);
}

#line 9 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__make_c_like(programming_language *pl) {
	METHOD_ADD(pl, PARSE_TYPES_PAR_MTID, CLike__parse_types);
	METHOD_ADD(pl, PARSE_FUNCTIONS_PAR_MTID, CLike__parse_functions);
	METHOD_ADD(pl, SUBCATEGORISE_LINE_PAR_MTID, CLike__subcategorise_line);

	METHOD_ADD(pl, ADDITIONAL_EARLY_MATTER_TAN_MTID, CLike__additional_early_matter);
	METHOD_ADD(pl, ADDITIONAL_PREDECLARATIONS_TAN_MTID, CLike__additional_predeclarations);
}

#line 24 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__parse_types(programming_language *self, ls_web *W) {
	
{
#line 54 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	language_type *current_str = NULL;
	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		text_stream *line = lst->text;
		if (Str__len(L_chunk->extract_to) == 0) {
			match_results mr = Regexp__create_mr();

			if (Regexp__match(&mr, line, U"typedef struct (%i+) *")) {
				if (LiterateSource__par_contains_very_early_code(L_par) == FALSE) {
					current_str = Functions__new_struct(W, mr.exp[0], S, L_par, lst);
				}
				ParagraphTags__tag(L_par, TL_IS_4289);
			} else if (Regexp__match(&mr, line, U"typedef struct (%i+) %c*{%c*")) {
				if (LiterateSource__par_contains_very_early_code(L_par) == FALSE) {
					current_str = Functions__new_struct(W, mr.exp[0], S, L_par, lst);
				}
				ParagraphTags__tag(L_par, TL_IS_4290);
			} else if (Regexp__match(&mr, line, U"classdef (%i+) *{%c*")) {
				current_str = Functions__new_struct(W, mr.exp[0], S, L_par, lst);
				ParagraphTags__tag(L_par, TL_IS_4291);
				current_str->classdef = TRUE;
				if (Enumerations__find(TL_IS_4292)) {
					TEMPORARY_TEXT(symbol)
					current_str->id_val = Str__new();
					WRITE_TO(symbol, "%S_CLASS", mr.exp[0]);
					Enumerations__define(current_str->id_val, symbol, NULL, lst, S);
					DISCARD_TEXT(symbol)
				}
			} else if (Regexp__match(&mr, line, U"classdef (%i+) in (%d+)s *{%c*")) {
				current_str = Functions__new_struct(W, mr.exp[0], S, L_par, lst);
				ParagraphTags__tag(L_par, TL_IS_4293);
				current_str->classdef = TRUE;
				current_str->allocation_size = Str__atoi(mr.exp[1], 0);
				if (Enumerations__find(TL_IS_4294)) {
					TEMPORARY_TEXT(symbol)
					current_str->id_val = Str__new();
					WRITE_TO(symbol, "%S_CLASS", mr.exp[0]);
					Enumerations__define(current_str->id_val, symbol, NULL, lst, S);
					DISCARD_TEXT(symbol)
				}
			} else if ((Str__get_first_char(line) == '}') && (current_str)) {
				current_str->typedef_ends = lst;
				current_str = NULL;
			} else if ((current_str) && (current_str->typedef_ends == NULL)) {
				
{
#line 133 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	TEMPORARY_TEXT(p)
	Str__copy(p, lst->text);
	Str__trim_white_space(p);
	
{
#line 155 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	inchar32_t *modifier_patterns[] = {
		U"(struct )(%C%c*)", U"(signed )(%C%c*)", U"(unsigned )(%C%c*)",
		U"(short )(%C%c*)", U"(long )(%C%c*)", U"(static )(%C%c*)", NULL };
	int seek_modifiers = TRUE;
	while (seek_modifiers) {
		seek_modifiers = FALSE;
		for (int i = 0; modifier_patterns[i]; i++)
			if (Regexp__match(&mr, p, modifier_patterns[i])) {
				Str__copy(p, mr.exp[1]);
				seek_modifiers = TRUE;
				break;
			}
	}

}
#line 136 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
	string_position pos = Str__start(p);
	if ((Str__get(pos) != '{') && (Str__get(pos) != '/')) {
		
{
#line 173 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	while ((Str__get(pos)) && (Characters__is_space_or_tab(Str__get(pos)) == FALSE))
		pos = Str__forward(pos);

}
#line 139 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
		
{
#line 179 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	while ((Characters__is_space_or_tab(Str__get(pos))) || (Str__get(pos) == '*') ||
		(Str__get(pos) == '(') || (Str__get(pos) == ')')) pos = Str__forward(pos);

}
#line 140 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
		if (Str__in_range(pos)) {
			match_results mr = Regexp__create_mr();
			TEMPORARY_TEXT(elname)
			
{
#line 186 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	Str__substr(elname, pos, Str__end(p));
	if (Regexp__match(&mr, elname, U"(%i+)%c*")) Str__copy(elname, mr.exp[0]);

}
#line 144 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
			Functions__new_element(current_str, elname, lst, S);
			DISCARD_TEXT(elname)
			Regexp__dispose_of(&mr);
		}
	}
	DISCARD_TEXT(p)

}
#line 100 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
			} else if ((Regexp__match(&mr, line, U"typedef %c+")) &&
				(Regexp__match(&mr, line, U"%c+##%c+") == FALSE)) {
				if (LiterateSource__par_contains_very_early_code(L_par) == FALSE)
					L->part_of_typedef = TRUE;
			}
			Regexp__dispose_of(&mr);
		}
	}

}
#line 25 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
	
{
#line 205 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	language_type *current_str;
	LOOP_OVER_LINKED_LIST(current_str, language_type, CodeAnalysis__language_types_list(W)) {
		for (ls_line *lst = current_str->structure_header_at;
			((lst) && (lst != current_str->typedef_ends));
			lst = lst->next_line) {
			match_results mr = Regexp__create_mr();
			if (Regexp__match(&mr, lst->text, U" struct (%i+) %i%c*"))
				
{
#line 218 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	text_stream *used_structure = mr.exp[0];
	language_type *str;
	LOOP_OVER_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W))
		if ((str != current_str) &&
			(Str__eq(used_structure, str->structure_name)))
			ADD_TO_LINKED_LIST(str, language_type, current_str->incorporates);

}
#line 212 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
			Regexp__dispose_of(&mr);
		}
	}

}
#line 26 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
}

#line 228 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__define_classdef_constants(OUTPUT_STREAM, tangle_target *target,
	programming_language *lang, tangle_docket *docket, ls_web *W) {
	if (W->analysis_ref) {
		language_type *current_str;
		LOOP_OVER_LINKED_LIST(current_str, language_type, CodeAnalysis__language_types_list(W))
			if (current_str->classdef) {
				WRITE("#define %S_CLASS %S\n", current_str->structure_name, current_str->id_val);
			}
	}
}

#line 239 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__define_classdef_macros(OUTPUT_STREAM, tangle_docket *docket, ls_web *W) {
	if (W->analysis_ref) {
		language_type *current_str;
		LOOP_OVER_LINKED_LIST(current_str, language_type, CodeAnalysis__language_types_list(W))
			if (current_str->classdef) {
				if (current_str->allocation_size > 1)
					WRITE("DECLARE_CLASS_ALLOCATED_IN_ARRAYS(%S, %d)\n",
						current_str->structure_name, current_str->allocation_size);
				else
					WRITE("DECLARE_CLASS(%S)\n", current_str->structure_name);
			}
	}
}

#line 265 "inweb/literate-module/Chapter 3/C-Like Languages.w"
int cc_sp = 0;
ls_line *cc_stack[MAX_CONDITIONAL_COMPILATION_STACK];

#line 268 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__parse_functions(programming_language *self, ls_web *W) {
	cc_sp = 0;
	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
		text_stream *line = lst->text;
		
{
#line 282 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	match_results mr = Regexp__create_mr();
	if ((Regexp__match(&mr, line, U" *#ifn*def %c+")) ||
		(Regexp__match(&mr, line, U" *#IFN*DEF %c+"))) {
		if (cc_sp >= MAX_CONDITIONAL_COMPILATION_STACK)
			WebErrors__issue_at(TL_IS_4296, lst);
		else
			cc_stack[cc_sp++] = lst;
	}
	if ((Regexp__match(&mr, line, U" *#endif *")) ||
		(Regexp__match(&mr, line, U" *#ENDIF *"))) {
		if (cc_sp <= 0)
			WebErrors__issue_at(TL_IS_4297, lst);
		else
			cc_sp--;
	}

}
#line 274 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
		
{
#line 310 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	if (!(Characters__is_space_or_tab(Str__get_first_char(line)))) {
		TEMPORARY_TEXT(qualifiers)
		TEMPORARY_TEXT(modified)
		Str__copy(modified, line);
		
{
#line 337 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	inchar32_t *modifier_patterns[] = {
		U"(signed )(%C%c*)", U"(unsigned )(%C%c*)",
		U"(short )(%C%c*)", U"(long )(%C%c*)", U"(static )(%C%c*)", NULL };
	int seek_modifiers = TRUE;
	while (seek_modifiers) {
		seek_modifiers = FALSE;
		match_results mr = Regexp__create_mr();
		for (int i = 0; modifier_patterns[i]; i++)
			if (Regexp__match(&mr, modified, modifier_patterns[i])) {
				Str__concatenate(qualifiers, mr.exp[0]);
				Str__copy(modified, mr.exp[1]);
				seek_modifiers = TRUE; break;
			}
		Regexp__dispose_of(&mr);
	}

}
#line 314 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, modified, U"(%i+) (%**)(%i+)%((%c*)")) {
			TEMPORARY_TEXT(ftype) Str__copy(ftype, mr.exp[0]);
			TEMPORARY_TEXT(asts) Str__copy(asts, mr.exp[1]);
			TEMPORARY_TEXT(fname) Str__copy(fname, mr.exp[2]);
			TEMPORARY_TEXT(arguments) Str__copy(arguments, mr.exp[3]);
			
{
#line 354 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	
{
#line 374 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	ls_line *A_lst = lst;
	int arg_lc = 1;
	while ((A_lst) && (arg_lc <= MAX_ARG_LINES) && (Regexp__find_open_brace(arguments) == -1)) {
		ls_line_analysis *AL = (ls_line_analysis *) A_lst->analysis_ref;
		if (A_lst->next_line == NULL) {
			TEMPORARY_TEXT(err_mess)
			WRITE_TO(err_mess, "Function '%S' has a malformed declaration", fname);
			WebErrors__issue_at(err_mess, lst);
			DISCARD_TEXT(err_mess)
			break;
		}
		A_lst = A_lst->next_line; AL = (ls_line_analysis *) A_lst->analysis_ref;
		WRITE_TO(arguments, " %S", A_lst->text);
		arg_lc++;
	}
	int n = Regexp__find_open_brace(arguments);
	if (n >= 0) Str__truncate(arguments, n);

}
#line 354 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
	language_function *fn = Functions__new_function(fname, lst, S);
	fn->function_arguments = Str__duplicate(arguments);
	WRITE_TO(fn->function_type, "%S%S %S", qualifiers, ftype, asts);
	if (Str__eq_wide_string(fn->function_name, U"isdigit")) fn->call_freely = TRUE;
	fn->no_conditionals = cc_sp;
	for (int i=0; i<cc_sp; i++) fn->within_conditionals[i] = cc_stack[i];

}
#line 321 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
			DISCARD_TEXT(ftype)
			DISCARD_TEXT(asts)
			DISCARD_TEXT(fname)
			DISCARD_TEXT(arguments)
		}
		DISCARD_TEXT(qualifiers)
		DISCARD_TEXT(modified)
		Regexp__dispose_of(&mr);
	}

}
#line 275 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
	}
	if (cc_sp > 0)
		WebErrors__issue_at(TL_IS_4295, NULL);
}

#line 398 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__subcategorise_line(programming_language *self, ls_line *lst) {
	ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, lst->text, U"#include <(%C+)>%c*")) {
		text_stream *library_file = mr.exp[0];
		inchar32_t *ansi_libs[] = {
			U"assert.h", U"ctype.h", U"errno.h", U"float.h", U"limits.h",
			U"locale.h", U"math.h", U"setjmp.h", U"signal.h", U"stdarg.h",
			U"stddef.h", U"stdio.h", U"stdlib.h", U"string.h", U"time.h",
			NULL
		};
		for (int j = 0; ansi_libs[j]; j++)
			if (Str__eq_wide_string(library_file, ansi_libs[j])) {
				L->C_inclusion = TRUE;
			}
	}
	Regexp__dispose_of(&mr);
}

#line 429 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__additional_early_matter(programming_language *self,
	text_stream *OUT, ls_web *W, tangle_target *target, tangle_docket *docket) {
	if (Conventions__get_int_from(docket->conventions, LIBRARY_INCLUDES_EARLY_LSCONVENTION)) {
		ls_chapter *C;
		ls_section *S;
		LOOP_WITHIN_CODE(C, S, target) {
			ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
			if (L->C_inclusion) {
				IfdefTags__open_ifdefs(OUT, LiterateSource__par_of_line(lst));
				Tangler__tangle_line(OUT, lst, docket);
				lst->suppress_tangling = TRUE;
				WRITE("\n");
				IfdefTags__close_ifdefs(OUT, LiterateSource__par_of_line(lst));
			}
		}
	}
}

#line 454 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__additional_predeclarations(programming_language *self, text_stream *OUT,
	tangle_docket *docket, ls_web *W) {
	if (Conventions__get_int_from(docket->conventions, TYPEDEF_STRUCTS_EARLY_LSCONVENTION))
		
{
#line 491 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	language_type *str;
	LOOP_OVER_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W))
		str->tangled = FALSE;
	LOOP_OVER_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W))
		CLike__tangle_structure(OUT, self, str);

}
#line 457 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
	if (Conventions__get_int_from(docket->conventions, TYPEDEFS_EARLY_LSCONVENTION))
		
{
#line 468 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		text_stream *line = lst->text;
		if ((L->part_of_typedef) && (lst->suppress_tangling == FALSE)) {
			IfdefTags__open_ifdefs(OUT, LiterateSource__par_of_line(lst));
			LanguageMethods__tangle_line(OUT, WebStructure__web_language(W), line);
			WRITE("\n");
			IfdefTags__close_ifdefs(OUT, LiterateSource__par_of_line(lst));
			lst->suppress_tangling = TRUE;
		}
	}

}
#line 459 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
	if (Conventions__get_int_from(docket->conventions, FUNCTION_PREDECLARATIONS_LSCONVENTION))
		
{
#line 552 "inweb/literate-module/Chapter 3/C-Like Languages.w"
	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		if (L->function_defined) {
			if (LiterateSource__par_of_line(lst) == NULL) {
				TEMPORARY_TEXT(err_mess)
				WRITE_TO(err_mess, "Function '%S' seems outside of any paragraph",
					L->function_defined->function_name);
				WebErrors__issue_at(err_mess, lst);
				DISCARD_TEXT(err_mess)
				continue;
			}
			if (LiterateSource__par_contains_very_early_code(L_par) == FALSE) {
				language_function *fn = L->function_defined;
				int to_close = 0;
				for (int i=0; i<fn->no_conditionals; i++) {
					match_results mr = Regexp__create_mr();
					if (!(Regexp__match(&mr, fn->within_conditionals[i]->text,
						U"%c*inweb: always predeclare%c*"))) {
						WRITE("%S\n", fn->within_conditionals[i]->text);
						to_close++;
					}
				}
				IfdefTags__open_ifdefs(OUT, LiterateSource__par_of_line(lst));
				LanguageMethods__insert_line_marker(OUT, WebStructure__web_language(W), lst);
				WRITE("%S ", fn->function_type);
				LanguageMethods__tangle_line(OUT, WebStructure__web_language(W), fn->function_name);
				WRITE("(%S;\n", fn->function_arguments);
				IfdefTags__close_ifdefs(OUT, LiterateSource__par_of_line(lst));
				for (int i=0; i<to_close; i++) {
					WRITE("#endif\n");
				}
			}
		}
	}

}
#line 461 "inweb/literate-module/Chapter 3/C-Like Languages.w"
;
}

#line 500 "inweb/literate-module/Chapter 3/C-Like Languages.w"
void CLike__tangle_structure(OUTPUT_STREAM, programming_language *self, language_type *str) {
	if (str->tangled != FALSE) return;
	str->tangled = NOT_APPLICABLE;
	language_type *embodied = NULL;
	LOOP_OVER_LINKED_LIST(embodied, language_type, str->incorporates)
		CLike__tangle_structure(OUT, self, embodied);
	str->tangled = TRUE;
	IfdefTags__open_ifdefs(OUT, LiterateSource__par_of_line(str->structure_header_at));
	LanguageMethods__insert_line_marker(OUT, self, str->structure_header_at);
	for (ls_line *lst = str->structure_header_at; lst; lst = lst->next_line) {
		lst->suppress_tangling = TRUE;
		if (lst == str->structure_header_at) {
			if (str->classdef) {
				WRITE("typedef struct %S {\n", str->structure_name);
			} else {
				WRITE("%S\n", lst->text);
			}
		} else if (lst == str->typedef_ends) {
			if (str->classdef) {
				if (str->allocation_size == 1)
					WRITE("\tCLASS_DEFINITION\n} %S;\n", str->structure_name);
				else
					WRITE("} %S;\n", str->structure_name);
			} else {
				WRITE("%S\n", lst->text);
			}
			break;
		} else {
			WRITE("%S\n", lst->text);
		}
	}
	IfdefTags__close_ifdefs(OUT, LiterateSource__par_of_line(str->structure_header_at));
}

#line 10 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__add_features(programming_language *pl) {
	METHOD_ADD(pl, FURTHER_PARSING_PAR_MTID, InCSupport__further_parsing);

	METHOD_ADD(pl, ADDITIONAL_PREDECLARATIONS_TAN_MTID, InCSupport__additional_predeclarations);
	METHOD_ADD(pl, TANGLE_EXTRA_LINE_TAN_MTID, InCSupport__insert_in_tangle);
	METHOD_ADD(pl, TANGLE_LINE_UNUSUALLY_TAN_MTID, InCSupport__tangle_line);
	METHOD_ADD(pl, GNABEHS_TAN_MTID, InCSupport__gnabehs);
	METHOD_ADD(pl, ADDITIONAL_TANGLING_TAN_MTID, InCSupport__additional_tangling);

	METHOD_ADD(pl, SKIP_IN_WEAVING_WEA_MTID, InCSupport__skip_in_weaving);
	METHOD_ADD(pl, WEAVE_CODE_LINE_WEA_MTID, InCSupport__weave_code_line);

	METHOD_ADD(pl, ANALYSIS_ANA_MTID, InCSupport__analyse_code);
	METHOD_ADD(pl, SHARE_ELEMENT_ANA_MTID, InCSupport__share_element);
}

#line 30 "inweb/literate-module/Chapter 3/InC Support.w"
preform_nonterminal *alphabetical_list_of_nonterminals = NULL;

#line 32 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__further_parsing(programming_language *self, ls_web *W, int weaving) {
	ls_chapter *C;
	ls_section *S;
	ls_chunk *chunk = NULL;
	LOOP_WITHIN_CODE_AND_DEFINITIONS(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		text_stream *line = CodeExcerpts__line_code(lst);
		
{
#line 70 "inweb/literate-module/Chapter 3/InC Support.w"
	int form = NOT_A_NONTERMINAL; 
	TEMPORARY_TEXT(pntname)
	TEMPORARY_TEXT(header)
	
{
#line 83 "inweb/literate-module/Chapter 3/InC Support.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"(<%p+>) ::=%c*")) {
		form = A_GRAMMAR_NONTERMINAL;
		Str__copy(pntname, mr.exp[0]);
		Str__copy(header, mr.exp[0]);
		
{
#line 223 "inweb/literate-module/Chapter 3/InC Support.w"
	ParagraphTags__tag(L_par, TL_IS_4299);
	for (ls_line *A_lst = lst; A_lst; A_lst = A_lst->next_line) {
		ls_line_analysis *AL = (ls_line_analysis *) A_lst->analysis_ref;
		if (Regexp__string_is_white_space(A_lst->text)) break;
		AL->preform_grammar = TRUE;
		A_lst->suppress_tangling = TRUE;
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, A_lst->text, U"(%c+?) ==> (%c*)")) {
			A_lst->classification.operand1 = Str__duplicate(mr.exp[0]);
			A_lst->classification.operand2 = Str__duplicate(mr.exp[1]);
		} else {
			A_lst->classification.operand1 = A_lst->text;
			A_lst->classification.operand2 = Str__new();
		}
		
{
#line 252 "inweb/literate-module/Chapter 3/InC Support.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, A_lst->classification.operand1, U"(%c*)%/%*%c*%*%/ *"))
		A_lst->classification.operand1 = Str__duplicate(mr.exp[0]);
	Regexp__dispose_of(&mr);

}
#line 237 "inweb/literate-module/Chapter 3/InC Support.w"
;
		
{
#line 262 "inweb/literate-module/Chapter 3/InC Support.w"
	TEMPORARY_TEXT(to_scan) Str__copy(to_scan, A_lst->classification.operand2);
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, to_scan, U"%c*?<<(%P+?)>> =(%c*)")) {
		TEMPORARY_TEXT(var_given) Str__copy(var_given, mr.exp[0]);
		TEMPORARY_TEXT(type_given) WRITE_TO(type_given, "int");
		Str__copy(to_scan, mr.exp[1]);
		if (Regexp__match(&mr, var_given, U"(%p+):%p+")) {
			Str__clear(type_given);
			WRITE_TO(type_given, "%S *", mr.exp[0]);
		}
		nonterminal_variable *ntv;
		LOOP_OVER(ntv, nonterminal_variable)
			if (Str__eq(ntv->ntv_name, var_given))
				break;
		if (ntv == NULL) 
{
#line 295 "inweb/literate-module/Chapter 3/InC Support.w"
	ntv = CREATE(nonterminal_variable);
	ntv->ntv_name = Str__duplicate(var_given);
	ntv->ntv_type = Str__duplicate(type_given);
	LOOP_THROUGH_TEXT(P, var_given)
		if ((Str__get(P) == '-') || (Str__get(P) == ':'))
			Str__put(P, '_');
	ntv->ntv_identifier = Str__new();
	WRITE_TO(ntv->ntv_identifier, "%S_NTMV", var_given);

}
#line 276 "inweb/literate-module/Chapter 3/InC Support.w"
;
		DISCARD_TEXT(var_given)
		DISCARD_TEXT(type_given)
	}
	DISCARD_TEXT(to_scan)
	Regexp__dispose_of(&mr);

}
#line 238 "inweb/literate-module/Chapter 3/InC Support.w"
;
		Regexp__dispose_of(&mr);
	}

}
#line 88 "inweb/literate-module/Chapter 3/InC Support.w"
;
	} else if (Regexp__match(&mr, line, U"((<%p+>) internal %?) {%c*")) {
		form = A_VORACIOUS_NONTERMINAL;
		Str__copy(pntname, mr.exp[1]);
		Str__copy(header, mr.exp[0]);
		lst->suppress_tangling = TRUE;
	} else if (Regexp__match(&mr, line, U"((<%p+>) internal) {%c*")) {
		form = A_FLEXIBLE_NONTERMINAL;
		Str__copy(pntname, mr.exp[1]);
		Str__copy(header, mr.exp[0]);
		lst->suppress_tangling = TRUE;
	} else if (Regexp__match(&mr, line, U"((<%p+>) internal (%d+)) {%c*")) {
		form = Str__atoi(mr.exp[2], 0);
		Str__copy(pntname, mr.exp[1]);
		Str__copy(header, mr.exp[0]);
		lst->suppress_tangling = TRUE;
	}
	Regexp__dispose_of(&mr);

}
#line 73 "inweb/literate-module/Chapter 3/InC Support.w"
;
	if (form != NOT_A_NONTERMINAL) 
{
#line 127 "inweb/literate-module/Chapter 3/InC Support.w"
	preform_nonterminal *pnt = CREATE(preform_nonterminal);
	pnt->where_defined = S;
	pnt->nt_name = Str__duplicate(pntname);
	pnt->unangled_name = Str__duplicate(pntname);
	pnt->as_C_identifier = Str__duplicate(pntname);
	pnt->next_pnt_alphabetically = NULL;
	
{
#line 141 "inweb/literate-module/Chapter 3/InC Support.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, pntname, U"%<(%c*)%>")) pnt->unangled_name = Str__duplicate(mr.exp[0]);
	Regexp__dispose_of(&mr);

}
#line 133 "inweb/literate-module/Chapter 3/InC Support.w"
;
	
{
#line 151 "inweb/literate-module/Chapter 3/InC Support.w"
	Str__delete_first_character(pnt->as_C_identifier);
	LOOP_THROUGH_TEXT(pos, pnt->as_C_identifier) {
		if (Str__get(pos) == '-') Str__put(pos, '_');
		if (Str__get(pos) == '>') { Str__put(pos, 0); break; }
	}
	WRITE_TO(pnt->as_C_identifier, "_NTM");

}
#line 134 "inweb/literate-module/Chapter 3/InC Support.w"
;
	
{
#line 166 "inweb/literate-module/Chapter 3/InC Support.w"
	pnt->voracious = FALSE; if (form == A_VORACIOUS_NONTERMINAL) pnt->voracious = TRUE;
	pnt->as_function = TRUE; if (form == A_GRAMMAR_NONTERMINAL) pnt->as_function = FALSE;

	pnt->takes_pointer_result = FALSE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, pnt->nt_name, U"<k-%c+")) pnt->takes_pointer_result = TRUE;
	if (Regexp__match(&mr, pnt->nt_name, U"<s-%c+")) pnt->takes_pointer_result = TRUE;
	Regexp__dispose_of(&mr);

	int min = 1, max = form;
	if (form < 0) max = INFINITE_WORD_COUNT;
	if (max == 0) min = 0;
	else if (max != INFINITE_WORD_COUNT) min = max;
	pnt->min_word_count = min;
	pnt->max_word_count = max;

}
#line 135 "inweb/literate-module/Chapter 3/InC Support.w"
;

	
{
#line 183 "inweb/literate-module/Chapter 3/InC Support.w"
	if (alphabetical_list_of_nonterminals == NULL) alphabetical_list_of_nonterminals = pnt;
	else {
		int placed = FALSE;
		preform_nonterminal *last = NULL;
		for (preform_nonterminal *seq = alphabetical_list_of_nonterminals; seq;
			seq = seq->next_pnt_alphabetically) {
			if (Str__cmp(pntname, seq->nt_name) < 0) {
				if (seq == alphabetical_list_of_nonterminals) {
					pnt->next_pnt_alphabetically = alphabetical_list_of_nonterminals;
					alphabetical_list_of_nonterminals = pnt;
				} else {
					last->next_pnt_alphabetically = pnt;
					pnt->next_pnt_alphabetically = seq;
				}
				placed = TRUE;
				break;
			}
			last = seq;
		}
		if (placed == FALSE) last->next_pnt_alphabetically = pnt;
	}

}
#line 137 "inweb/literate-module/Chapter 3/InC Support.w"
;
	
{
#line 206 "inweb/literate-module/Chapter 3/InC Support.w"
	L->preform_nonterminal_defined = pnt;
	ParagraphTags__tag_with_caption(L_par, TL_IS_4298, NULL);
	lst->classification.operand1 = Str__duplicate(header);

}
#line 138 "inweb/literate-module/Chapter 3/InC Support.w"
;

}
#line 74 "inweb/literate-module/Chapter 3/InC Support.w"
;
	DISCARD_TEXT(pntname)
	DISCARD_TEXT(header)

}
#line 39 "inweb/literate-module/Chapter 3/InC Support.w"
;
		if (weaving == FALSE) {
			if ((chunk == NULL) || (chunk != lst->owning_chunk)) {
				chunk = lst->owning_chunk;
				if (chunk->holon) {
					holon_splice *hs;
					LOOP_OVER_HOLON_DEFINITION(hs, lst->owning_chunk->holon)
						if (hs->type == CODE_LSHST)
							InCSupport__detect_I_literals(hs->texts[0]);
				}
			}
			if (chunk->holon == NULL) InCSupport__detect_I_literals(line);
		}
	}
}

#line 310 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__detect_I_literals(text_stream *line) {
	for (int i = 0, quoted = FALSE; i < Str__len(line); i++) {
		if (Str__get_at(line, i) == '"')
			if ((Str__get_at(line, i-1) != '\\') &&
				((Str__get_at(line, i-1) != '\'') || (Str__get_at(line, i+1) != '\'')))
					quoted = quoted?FALSE:TRUE;
		if ((quoted == FALSE) && (Str__get_at(line, i) == 'I') && (Str__get_at(line, i+1) == '"'))
			
{
#line 322 "inweb/literate-module/Chapter 3/InC Support.w"
	TEMPORARY_TEXT(lit)
	int i_was = i;
	int ended = FALSE;
	i += 2;
	while (Str__get_at(line, i)) {
		if (Str__get_at(line, i) == '"') { ended = TRUE; break; }
		PUT_TO(lit, Str__get_at(line, i++));
	}
	if (ended) 
{
#line 354 "inweb/literate-module/Chapter 3/InC Support.w"
	text_literal *tl = CREATE(text_literal);
	tl->tl_identifier = Str__new();
	WRITE_TO(tl->tl_identifier, "TL_IS_%d", tl->allocation_id);
	tl->tl_content = Str__duplicate(lit);
	TEMPORARY_TEXT(before)
	TEMPORARY_TEXT(after)
	Str__copy(before, line);
	Str__truncate(before, i_was);
	Str__copy_tail(after, line, i+1);

	Str__clear(line);
	WRITE_TO(line, "%S%S", before, tl->tl_identifier);
	i = Str__len(line);
	WRITE_TO(line, "%S", after);
	DISCARD_TEXT(before)
	DISCARD_TEXT(after)

}
#line 330 "inweb/literate-module/Chapter 3/InC Support.w"
;
	DISCARD_TEXT(lit)

}
#line 317 "inweb/literate-module/Chapter 3/InC Support.w"
;
	}
}

#line 383 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__additional_predeclarations(programming_language *self, text_stream *OUT,
	tangle_docket *docket, ls_web *W) {
	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		if (L->preform_nonterminal_defined) {
			preform_nonterminal *pnt = L->preform_nonterminal_defined;
			LanguageMethods__insert_line_marker(OUT, WebStructure__web_language(W), lst);
			WRITE("nonterminal *%S = NULL;\n", pnt->as_C_identifier);
		}
	}

	nonterminal_variable *ntv;
	LOOP_OVER(ntv, nonterminal_variable)
		WRITE("%S %S = %s;\n",
			ntv->ntv_type, ntv->ntv_identifier,
			(Str__eq_wide_string(ntv->ntv_type, U"int"))?"0":"NULL");

	WRITE("void Inweb_InC_register_nonterminals(void);\n");

	text_literal *tl;
	LOOP_OVER(tl, text_literal)
		WRITE("text_stream *%S = NULL;\n", tl->tl_identifier);

	WRITE("void Inweb_InC_register_I_literals(void);\n");
}

#line 415 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__gnabehs(programming_language *self, text_stream *OUT, ls_web *W) {
	WRITE("void Inweb_InC_register_nonterminals(void) {\n");
	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		if (L->preform_nonterminal_defined) {
			preform_nonterminal *pnt = L->preform_nonterminal_defined;
			LanguageMethods__insert_line_marker(OUT, WebStructure__web_language(W), lst);
			if (pnt->as_function) {
				WRITE("\tINTERNAL_NONTERMINAL(U\"%S\", %S, %d, %d);\n",
					pnt->nt_name, pnt->as_C_identifier,
					pnt->min_word_count, pnt->max_word_count);
				WRITE("\t%S->voracious = %d;\n",
					pnt->as_C_identifier, pnt->voracious);
			} else {
				WRITE("\tREGISTER_NONTERMINAL(U\"%S\", %S);\n",
					pnt->nt_name, pnt->as_C_identifier);
			}
		}
	}
	WRITE("}\n");
	WRITE("void Inweb_InC_register_I_literals(void) {\n"); INDENT;
	text_literal *tl;
	LOOP_OVER(tl, text_literal)
		WRITE("%S = Str__literal(U\"%S\");\n", tl->tl_identifier, tl->tl_content);
	OUTDENT; WRITE("}\n");
}

#line 466 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__insert_in_tangle(programming_language *self, text_stream *OUT,
	int *did_insert, ls_line *lst, tangle_docket *docket) {
	ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
	if (L->preform_nonterminal_defined) {
		preform_nonterminal *pnt = L->preform_nonterminal_defined;
		if (pnt->as_function) {
			WRITE("int %SR(wording W, int *X, void **XP) {\n",
				pnt->as_C_identifier);
		} else {
			WRITE("int %SC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {\n",
				pnt->as_C_identifier);
			
{
#line 530 "inweb/literate-module/Chapter 3/InC Support.w"
	int needs_collation = FALSE;
	for (ls_line *A_lst = lst->next_line;
		((A_lst) && (((ls_line_analysis *) A_lst->analysis_ref)->preform_grammar));
		A_lst = A_lst->next_line) {
		if (Str__len(A_lst->classification.operand2) > 0)
			needs_collation = TRUE;
	}
	if (needs_collation) 
{
#line 549 "inweb/literate-module/Chapter 3/InC Support.w"
	WRITE("\tswitch(R[0]) {\n");
	int c = 0;
	for (ls_line *A_lst = lst->next_line;
		((A_lst) && (((ls_line_analysis *) A_lst->analysis_ref)->preform_grammar));
		A_lst = A_lst->next_line, c++) {
		text_stream *formula = A_lst->classification.operand2;
		if (Str__len(formula) > 0) {
			LanguageMethods__insert_line_marker(OUT,
				WebStructure__section_language(LiterateSource__section_of_line(A_lst)), A_lst);
			WRITE("\t\tcase %d: ", c);
			
{
#line 588 "inweb/literate-module/Chapter 3/InC Support.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, formula, U"{ *(%c*?) *} *(%c*)")) {
		TEMPORARY_TEXT(rewritten)
		WRITE_TO(rewritten, "==");
		WRITE_TO(rewritten, "> { %S }", mr.exp[0]);
		InCSupport__tangle_line_inner(OUT, A_lst, pnt, rewritten);
		InCSupport__expand_formula(OUT, A_lst, pnt, mr.exp[1], docket);
		DISCARD_TEXT(rewritten)
	} else {
		if (!Regexp__match(&mr, formula, U"@<%c*")) {
			if (pnt->takes_pointer_result) WRITE("*XP = ");
			else WRITE("*X = ");
		}
		InCSupport__expand_formula(OUT, A_lst, pnt, formula, docket);
	}
	Regexp__dispose_of(&mr);

}
#line 559 "inweb/literate-module/Chapter 3/InC Support.w"
;
			WRITE(";\n");
			WRITE("#pragma clang diagnostic push\n");
			WRITE("#pragma clang diagnostic ignored \"-Wunreachable-code\"\n");
			WRITE("break;\n");
			WRITE("#pragma clang diagnostic pop\n");
		}
	}
	WRITE("\t\tdefault: *X = R[0]; break;\n");
	WRITE("\t}\n");

}
#line 537 "inweb/literate-module/Chapter 3/InC Support.w"

	else 
{
#line 546 "inweb/literate-module/Chapter 3/InC Support.w"
	WRITE("\t*X = R[0];\n");

}
#line 538 "inweb/literate-module/Chapter 3/InC Support.w"
;
	WRITE("\treturn TRUE;\n");

}
#line 477 "inweb/literate-module/Chapter 3/InC Support.w"
;
			WRITE("}\n");
		}
		*did_insert = TRUE;
	}
}

#line 608 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__expand_formula(text_stream *OUT, ls_line *A_lst, preform_nonterminal *pnt,
	text_stream *formula, tangle_docket *docket) {
	TEMPORARY_TEXT(expanded)
	for (int i=0; i < Str__len(formula); i++) {
		if ((Str__get_at(formula, i) == 'W') && (Str__get_at(formula, i+1) == 'R') &&
			(Str__get_at(formula, i+2) == '[') &&
			(Characters__isdigit(Str__get_at(formula, i+3))) && (Str__get_at(formula, i+4) == ']')) {
				if (pnt == NULL) {
					WebErrors__issue_at(TL_IS_4300, A_lst);
					if (A_lst == NULL) WRITE_TO(STDERR, "%S\n", formula);
				} else {
					WRITE_TO(expanded,
						"%S->range_result[%c]", pnt->as_C_identifier, Str__get_at(formula, i+3));
				}
				i += 4;
		} else {
			PUT_TO(expanded, Str__get_at(formula, i));
		}
	}
	if (docket) Tangler__tangle_literate_code_fragment(OUT, expanded, docket, A_lst);
	else InCSupport__tangle_line_inner(OUT, A_lst, pnt, expanded);
	DISCARD_TEXT(expanded)
}

#line 636 "inweb/literate-module/Chapter 3/InC Support.w"
int InCSupport__tangle_line(programming_language *self, text_stream *OUT, text_stream *original) {
	InCSupport__tangle_line_inner(OUT, NULL, NULL, original);
    return TRUE;
}

#line 641 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__tangle_line_inner(text_stream *OUT, ls_line *A_lst, preform_nonterminal *pnt, text_stream *original) {
	int fcall_pos = -1;
	for (int i = 0; i < Str__len(original); i++) {
		
{
#line 678 "inweb/literate-module/Chapter 3/InC Support.w"
	if ((i > 0) && (Str__get_at(original, i) == ':') && (Str__get_at(original, i+1) == ':') &&
		(Characters__isalpha(Str__get_at(original, i+2))) &&
		(Characters__isalnum(Str__get_at(original, i-1)))) {
		WRITE("__"); i++;
		continue;
	}

}
#line 644 "inweb/literate-module/Chapter 3/InC Support.w"
;
		
{
#line 691 "inweb/literate-module/Chapter 3/InC Support.w"
	if ((Str__get_at(original, i) == '=') &&
		(Str__get_at(original, i+1) == '=') &&
		(Str__get_at(original, i+2) == '>') &&
		(Str__get_at(original, i+3) == ' ') &&
		(Str__get_at(original, i+4) == '{')) {
		int clauses, err = FALSE;
		text_stream *clause[MAX_PREFORM_RESULT_CLAUSES];
		
{
#line 714 "inweb/literate-module/Chapter 3/InC Support.w"
	clauses = 1;
	clause[0] = Str__new();
	int bl = 0;
	for (int j = i+5; j < Str__len(original); j++) {
		inchar32_t c = Str__get_at(original, j);
		if ((c == ',') && (bl == 0)) {
			if (clauses >= MAX_PREFORM_RESULT_CLAUSES) err = TRUE;
			else { clause[clauses] = Str__new(); clauses++; }
			continue;
		}
		if ((c == '}') && (bl == 0)) {
			i = j; break;
		}
		switch (c) {
			case '(': bl++; break;
			case ')': bl--; if (bl < 0) err = TRUE; break;
		}
		PUT_TO(clause[clauses-1], c);
	}
	if (bl != 0) err = TRUE;
	for (int c=0; c<clauses; c++) Str__trim_white_space(clause[c]);

}
#line 698 "inweb/literate-module/Chapter 3/InC Support.w"
;
		TEMPORARY_TEXT(extra)
		if (clauses == 1) 
{
#line 741 "inweb/literate-module/Chapter 3/InC Support.w"
	if (Str__eq(clause[0], TL_IS_4302)) {
		clause[1] = Str__new(); clauses = 2;
		WRITE_TO(extra, "return FAIL_NONTERMINAL;");
		Str__clear(clause[0]);
		WRITE_TO(clause[0], "-");
		WRITE_TO(clause[1], "-");
	} else if (Str__eq(clause[0], TL_IS_4303)) {
		clause[1] = Str__new(); clauses = 2;
		WRITE_TO(extra, "return FALSE;");
		Str__clear(clause[0]);
		WRITE_TO(clause[0], "-");
		WRITE_TO(clause[1], "-");
	} else if (Str__eq(clause[0], TL_IS_4304)) {
		clause[1] = Str__new(); clauses = 2;
		WRITE_TO(extra, "return FALSE;");
		Str__clear(clause[0]);
		WRITE_TO(clause[0], "-");
		WRITE_TO(clause[1], "-");
	} else if (Str__prefix_eq(clause[0], TL_IS_4305, 8)) {
		clause[1] = Str__new(); clauses = 2;
		WRITE_TO(extra, "return FAIL_NONTERMINAL + ");
		Str__substr(extra, Str__at(clause[0], 8), Str__end(clause[0]));
		WRITE_TO(extra, ";");
		Str__clear(clause[0]);
		WRITE_TO(clause[0], "0");
		WRITE_TO(clause[1], "NULL");
	} else if (Str__prefix_eq(clause[0], TL_IS_4306, 5)) {
		clause[1] = Str__new(); clauses = 2;
		TEMPORARY_TEXT(from)
		Str__substr(from, Str__at(clause[0], 5), Str__end(clause[0]));
		Str__clear(clause[0]);
		WRITE_TO(clause[0], "R[%S]", from);
		WRITE_TO(clause[1], "RP[%S]", from);
		DISCARD_TEXT(from)
	} else if (Str__eq(clause[0], TL_IS_4307)) {
		clause[1] = Str__new(); clauses = 2;
		Str__clear(clause[0]);
		WRITE_TO(clause[0], "0");
		WRITE_TO(clause[1], "NULL");
		WRITE_TO(extra, "return preform_lookahead_mode;");
	}

}
#line 700 "inweb/literate-module/Chapter 3/InC Support.w"
;
		if (clauses < 2) err = TRUE;
		if (err == FALSE) 
{
#line 791 "inweb/literate-module/Chapter 3/InC Support.w"
	for (int c=0; c<clauses; c++) {
		if (Str__ne(clause[c], TL_IS_4308)) {
			switch (c) {
				case 0: WRITE("*X = ");
					InCSupport__expand_formula(OUT, A_lst, pnt, clause[c], NULL);
					WRITE(";"); break;
				case 1: WRITE("*XP = ");
					InCSupport__expand_formula(OUT, A_lst, pnt, clause[c], NULL);
					WRITE(";"); break;
				default: {
					match_results mr = Regexp__create_mr();
					if (Regexp__match(&mr, clause[c], U"<<(%P+)>> = *(%c*)")) {
						text_stream *putative = mr.exp[0];
						text_stream *pv_identifier =
							InCSupport__nonterminal_variable_identifier(putative);
						if (pv_identifier) {
							WRITE("%S = ", pv_identifier);
							InCSupport__expand_formula(OUT, A_lst, pnt, mr.exp[1], NULL);
							WRITE(";");
						} else err = TRUE;
					} else err = TRUE;
				}
			}
		}
	}
	if (Str__ne(extra, TL_IS_4309)) {
		InCSupport__expand_formula(OUT, A_lst, pnt, extra, NULL);
	}

}
#line 702 "inweb/literate-module/Chapter 3/InC Support.w"
;
		if (err) {
			WebErrors__issue_at(TL_IS_4301, A_lst);
			if (A_lst == NULL) WRITE_TO(STDERR, "%S\n", original);
		}
		continue;
	}

}
#line 645 "inweb/literate-module/Chapter 3/InC Support.w"
;
		if (Str__get_at(original, i) == '<') {
			if (Str__get_at(original, i+1) == '<') {
				
{
#line 826 "inweb/literate-module/Chapter 3/InC Support.w"
	match_results mr = Regexp__create_mr();
	TEMPORARY_TEXT(check_this)
	Str__substr(check_this, Str__at(original, i), Str__end(original));
	if (Regexp__match(&mr, check_this, U"<<(%P+)>>%c*")) {
		text_stream *putative = mr.exp[0];
		text_stream *pv_identifier = InCSupport__nonterminal_variable_identifier(putative);
		if (pv_identifier) {
			WRITE("%S", pv_identifier);
			i += Str__len(putative) + 3;
			DISCARD_TEXT(check_this)
			continue;
		}
	}
	DISCARD_TEXT(check_this)
	Regexp__dispose_of(&mr);

}
#line 648 "inweb/literate-module/Chapter 3/InC Support.w"
;
			} else {
				
{
#line 858 "inweb/literate-module/Chapter 3/InC Support.w"
	match_results mr = Regexp__create_mr();
	TEMPORARY_TEXT(check_this)
	Str__substr(check_this, Str__at(original, i), Str__end(original));
	if (Regexp__match(&mr, check_this, U"(<%p+>)%c*")) {
		text_stream *putative = mr.exp[0];
		preform_nonterminal *pnt = InCSupport__nonterminal_by_name(putative);
		if (pnt) {
			i += Str__len(putative) - 1;
			if (Str__get_at(original, i+1) == '(') {
				int arity = 1;
				for (int j = i+2, bl = 1; ((Str__get_at(original, j)) && (bl > 0)); j++) {
					if (Str__get_at(original, j) == '(') bl++;
					if (Str__get_at(original, j) == ')') { bl--; if (bl == 0) fcall_pos = j; }
					if ((Str__get_at(original, j) == ',') && (bl == 1)) arity++;
				}
				WRITE("Preform__parse_nt_against_word_range(");
			}
			WRITE("%S", pnt->as_C_identifier);
			if (fcall_pos >= 0) {
				WRITE(", "); i++;
			}
			DISCARD_TEXT(check_this)
			continue;
		}
	}
	DISCARD_TEXT(check_this)
	Regexp__dispose_of(&mr);

}
#line 650 "inweb/literate-module/Chapter 3/InC Support.w"
;
			}
		}
		if (i == fcall_pos) {
			fcall_pos = -1;
			WRITE(", NULL, NULL");
		}
		PUT(Str__get_at(original, i));
	}
}

#line 892 "inweb/literate-module/Chapter 3/InC Support.w"
preform_nonterminal *InCSupport__nonterminal_by_name(text_stream *name) {
	preform_nonterminal *pnt;
	LOOP_OVER(pnt, preform_nonterminal)
		if (Str__eq(name, pnt->nt_name))
			return pnt;
	return NULL;
}

#line 906 "inweb/literate-module/Chapter 3/InC Support.w"
text_stream *InCSupport__nonterminal_variable_identifier(text_stream *name) {
	if (Str__eq_wide_string(name, U"r")) return TL_IS_4310;
	if (Str__eq_wide_string(name, U"rp")) return TL_IS_4311;
	nonterminal_variable *ntv;
	LOOP_OVER(ntv, nonterminal_variable)
		if (Str__eq(ntv->ntv_name, name))
			return ntv->ntv_identifier;
	return NULL;
}

#line 926 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__additional_tangling(programming_language *self, ls_web *W, tangle_target *target) {
	if (NUMBER_CREATED(preform_nonterminal) > 0) {
		pathname *P = WebStructure__tangled_folder(W);
		filename *Syntax = Filenames__in(P, TL_IS_4312);

		text_stream TO_struct;
		text_stream *OUT = &TO_struct;
		if (STREAM_OPEN_TO_FILE(OUT, Syntax, ISO_ENC) == FALSE)
			Errors__fatal_with_file("unable to write Preform file", Syntax);

		WRITE_TO(STDOUT, "Writing Preform syntax to: %/f\n", Syntax);

		WRITE("[Preform syntax generated by inweb: do not edit.]\n\n");

		if (Bibliographic__data_exists(W, TL_IS_4313))
			WRITE("language %S\n", Bibliographic__get_datum(W, TL_IS_4314));

		
{
#line 963 "inweb/literate-module/Chapter 3/InC Support.w"
	ls_chapter *C;
	ls_section *S;
	LOOP_WITHIN_CODE(C, S, TangleTargets__primary_target(W)) {
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		if (L->preform_nonterminal_defined) {
			preform_nonterminal *pnt = L->preform_nonterminal_defined;
			if (pnt->as_function)
				WRITE("\n%S internal\n", pnt->nt_name);
			else
				WRITE("\n%S ::=\n", lst->classification.operand1);
			for (ls_line *A_lst = lst->next_line;
				((A_lst) && (((ls_line_analysis *) A_lst->analysis_ref)->preform_grammar));
				A_lst = A_lst->next_line) {
				WRITE("%S", A_lst->classification.operand1);
				match_results mr = Regexp__create_mr();
				if (Regexp__match(&mr, lst->classification.operand2, U"%c+Issue (%c+) problem%c+"))
					WRITE("[issues %S]", mr.exp[0]);
				WRITE("\n");
				Regexp__dispose_of(&mr);
			}
		}
	}

}
#line 943 "inweb/literate-module/Chapter 3/InC Support.w"
;
		STREAM_CLOSE(OUT);
	}
}

#line 993 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__weave_grammar_index(OUTPUT_STREAM) {
	WRITE("\\raggedright\\tolerance=10000");
	preform_nonterminal *pnt;
	for (pnt = alphabetical_list_of_nonterminals; pnt;
		pnt = pnt->next_pnt_alphabetically) {
		WRITE("\\line{\\nonterminal{%S}%s"
			"\\leaders\\hbox to 1em{\\hss.\\hss}\\hfill {\\xreffont %S}}\n",
			pnt->unangled_name,
			(pnt->as_function)?" (internal)":"",
			WebRanges__of(pnt->where_defined));
		int said_something = FALSE;
		
{
#line 1040 "inweb/literate-module/Chapter 3/InC Support.w"
	ls_section *S;
	LOOP_OVER(S, ls_section) S->scratch_flag = FALSE;
	hash_table_entry *hte = CodeAnalysis__find_hash_entry_for_section(
		pnt->where_defined, pnt->unangled_name, FALSE);
	hash_table_entry_usage *hteu;
	LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages)
		if (hteu->form_of_usage & PREFORM_IN_GRAMMAR_USAGE)
			LiterateSource__section_of_par(hteu->usage_recorded_at)->scratch_flag = TRUE;
	int use_count = 0;
	LOOP_OVER(S, ls_section)
		if (S->scratch_flag)
			use_count++;
	if (use_count > 0) {
		said_something = TRUE;
		WRITE("\\par\\hangindent=3em{\\it used by other nonterminals in} ");
		int c = 0;
		LOOP_OVER(S, ls_section)
			if (S->scratch_flag) {
				if (c++ > 0) WRITE(", ");
				WRITE("{\\xreffont %S}", WebRanges__of(S));
			}
		WRITE("\n\n");
	}

}
#line 1004 "inweb/literate-module/Chapter 3/InC Support.w"
;
		
{
#line 1015 "inweb/literate-module/Chapter 3/InC Support.w"
	ls_section *S;
	LOOP_OVER(S, ls_section) S->scratch_flag = FALSE;
	hash_table_entry *hte = CodeAnalysis__find_hash_entry_for_section(
		pnt->where_defined, pnt->unangled_name, FALSE);
	hash_table_entry_usage *hteu;
	LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages)
		if (hteu->form_of_usage & PREFORM_IN_CODE_USAGE)
			LiterateSource__section_of_par(hteu->usage_recorded_at)->scratch_flag = TRUE;
	int use_count = 0;
	LOOP_OVER(S, ls_section)
		if (S->scratch_flag)
			use_count++;
	if (use_count > 0) {
		said_something = TRUE;
		WRITE("\\par\\hangindent=3em{\\it called from} ");
		int c = 0;
		LOOP_OVER(S, ls_section)
			if (S->scratch_flag) {
				if (c++ > 0) WRITE(", ");
				WRITE("{\\xreffont %S}", WebRanges__of(S));
			}
		WRITE("\n\n");
	}

}
#line 1005 "inweb/literate-module/Chapter 3/InC Support.w"
;
		if (said_something == FALSE)
			WRITE("\\par\\hangindent=3em{\\it unused}\n\n");
	}
	WRITE("\\penalty-1000\n");
	WRITE("\\smallbreak\n");
	WRITE("\\hrule\\smallbreak\n");
}

#line 1069 "inweb/literate-module/Chapter 3/InC Support.w"
int skipping_internal = FALSE, preform_production_count = 0;

#line 1071 "inweb/literate-module/Chapter 3/InC Support.w"
int InCSupport__skip_in_weaving(programming_language *self, weave_order *wv, ls_line *lst) {
	if (Str__eq(wv->theme_match, TL_IS_4315)) {
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, lst->text, U"}%c*")) {
			skipping_internal = FALSE; Regexp__dispose_of(&mr); return TRUE; }
		if (skipping_internal) { Regexp__dispose_of(&mr); return TRUE; }
		if (Regexp__match(&mr, lst->text, U"<%c*?> internal%c*")) skipping_internal = TRUE;
		Regexp__dispose_of(&mr);
	}
	return FALSE;
}

#line 1086 "inweb/literate-module/Chapter 3/InC Support.w"
int InCSupport__weave_code_line(programming_language *self, text_stream *OUT,
	weave_order *wv, ls_web *W, ls_chapter *C, ls_section *S, ls_line *lst,
	text_stream *matter, text_stream *concluding_comment) {
	if (Str__eq(wv->theme_match, TL_IS_4316))
		return WeavingFormats__preform_document(OUT, wv, W, C, S, lst,
			matter, concluding_comment);
	return FALSE;
}

#line 1098 "inweb/literate-module/Chapter 3/InC Support.w"
void InCSupport__analyse_code(programming_language *self, ls_web *W) {
	preform_nonterminal *pnt;
	LOOP_OVER(pnt, preform_nonterminal)
		CodeAnalysis__find_hash_entry_for_section(pnt->where_defined,
			pnt->unangled_name, TRUE);
}

#line 1105 "inweb/literate-module/Chapter 3/InC Support.w"
int InCSupport__share_element(programming_language *self, text_stream *elname) {
	if (Str__eq_wide_string(elname, U"word_ref1")) return TRUE;
	if (Str__eq_wide_string(elname, U"word_ref2")) return TRUE;
	if (Str__eq_wide_string(elname, U"next")) return TRUE;
	if (Str__eq_wide_string(elname, U"down")) return TRUE;
	if (Str__eq_wide_string(elname, U"allocation_id")) return TRUE;
	if (Str__eq_wide_string(elname, U"method_set")) return TRUE;
	return FALSE;
}

#line 22 "inweb/literate-module/Chapter 4/Tangle Targets.w"
tangle_target *TangleTargets__add(ls_web *W, programming_language *language) {
	tangle_target *tt = CREATE(tangle_target);
	tt->tangle_language = language;
	ReservedWords__initialise_hash_table(&(tt->symbols));
	ADD_TO_LINKED_LIST(tt, tangle_target, W->tangle_targets);
	return tt;
}

#line 33 "inweb/literate-module/Chapter 4/Tangle Targets.w"
tangle_target *TangleTargets__primary_target(ls_web *W) {
	if (W == NULL) internal_error("no such web");
	if (LinkedLists__len(W->tangle_targets) == 0)
		TangleTargets__add(W, WebStructure__web_language(W));
	return FIRST_IN_LINKED_LIST(tangle_target, W->tangle_targets);
}

#line 40 "inweb/literate-module/Chapter 4/Tangle Targets.w"
tangle_target *TangleTargets__ad_hoc_target(programming_language *language) {
	tangle_target *tt = CREATE(tangle_target);
	tt->tangle_language = language;
	ReservedWords__initialise_hash_table(&(tt->symbols));
	return tt;
}

#line 47 "inweb/literate-module/Chapter 4/Tangle Targets.w"
tangle_target *TangleTargets__of_section(ls_section *S) {
	if (S->sect_target == NULL) {
		ls_web *W = S->owning_chapter->owning_web;
		if (S->is_independent_target)
			S->sect_target = TangleTargets__add(W, WebStructure__section_language(S));
		else
			S->sect_target = TangleTargets__primary_target(W);
	}
	return S->sect_target;
}

#line 44 "inweb/literate-module/Chapter 4/The Tangler.w"
tangle_docket Tangler__new_docket(
	void (*B)(struct text_stream *, struct text_stream *,
		struct text_stream *, struct tangle_docket *),
	void (*C)(struct text_stream *, struct tangle_docket *),
	void (*D)(struct text_stream *, struct tangle_docket *),
	void (*E)(struct text_file_position *, char *, struct text_stream *),
	void *initial_state) {
	tangle_docket docket;
	docket.command_callback = B;
	docket.bplus_callback = C;
	docket.source_marker_callback = D;
	docket.error_callback = E;
	docket.state = initial_state;
	docket.at = TextFiles__nowhere();
	docket.target = NULL;
	docket.conventions = NEW_LINKED_LIST(ls_conventions);
	ADD_TO_LINKED_LIST(Conventions__generic(), ls_conventions, docket.conventions);
	docket.external_path = NULL;
	docket.external_files = NEW_LINKED_LIST(tangle_external_file);
	return docket;
}

#line 66 "inweb/literate-module/Chapter 4/The Tangler.w"
text_stream *Tangler__obtain_side_stream(tangle_docket *docket, filename *F) {
	text_stream *TO = NULL;
	tangle_external_file *tef;
	LOOP_OVER_LINKED_LIST(tef, tangle_external_file, docket->external_files)
		if (Filenames__eq(F, tef->fn)) {
			TO = &(tef->stream);
			break;
		}
	if (TO == NULL) {
		tef = CREATE(tangle_external_file);
		tef->fn = F;
		TO = &(tef->stream);
		if (STREAM_OPEN_TO_FILE(TO, F, UTF8_ENC) == FALSE)
			Errors__fatal_with_file("unable to write tangle file", F);
		ADD_TO_LINKED_LIST(tef, tangle_external_file, docket->external_files);
	}
	return TO;
}

#line 85 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__finish_with_docket(tangle_docket *docket) {
	tangle_external_file *tef;
	LOOP_OVER_LINKED_LIST(tef, tangle_external_file, docket->external_files)
		STREAM_CLOSE(&(tef->stream));
}

#line 98 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_code_with_docket(OUTPUT_STREAM, tangle_docket *docket, text_stream *text,
	text_file_position origin, programming_language *language) {
	docket->target = TangleTargets__ad_hoc_target(language);
	docket->at = origin;
	ls_unit *lsu = LiterateSource__code_fragment_to_unit(WebNotation__default(FALSE), language,
		text, docket->at);
	Tangler__report_errors(docket, lsu);
	docket->external_files = NEW_LINKED_LIST(tangle_external_file);
	Tangler__tangle_holons_in_segment(OUT, lsu, docket, MAIN_TANGLE_SEGMENT);
	Tangler__finish_with_docket(docket);
}

#line 116 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_web_directory_with_docket(OUTPUT_STREAM, tangle_docket *docket,
	pathname *P, programming_language *language) {
	wcl_declaration *D = WCL__read_web_or_halt(P, NULL, NULL);
	ls_web *W = WebStructure__from_declaration(D);
	WebStructure__set_language(W, language);
	WebStructure__read_web_source(W, FALSE, FALSE);
	docket->target = TangleTargets__primary_target(W);
	Conventions__establish(W, NULL);
	docket->conventions = W->conventions;
	Tangler__tangle_web_inner(OUT, docket, W, NULL);
}

#line 131 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_web(OUTPUT_STREAM, ls_web *W, pathname *extracts_path,
	tangle_target *target) {
	tangle_docket docket = Tangler__new_docket(NULL, NULL, NULL, NULL, NULL);
	docket.target = target;
	docket.conventions = W->conventions;
	docket.external_path = extracts_path;
	Tangler__tangle_web_inner(OUT, &docket, W, extracts_path);
}

#line 151 "inweb/literate-module/Chapter 4/The Tangler.w"
int Tangler__segment_of_par(ls_paragraph *par) {
	if (LiterateSource__par_contains_very_early_code(par)) return VERY_EARLY_TANGLE_SEGMENT;
	if (LiterateSource__par_contains_early_code(par)) return EARLY_TANGLE_SEGMENT;
	if (LiterateSource__par_contains_late_code(par)) return LATE_TANGLE_SEGMENT;
	if (LiterateSource__par_contains_very_late_code(par)) return VERY_LATE_TANGLE_SEGMENT;
	return MAIN_TANGLE_SEGMENT;
}

#line 163 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__report_errors(tangle_docket *docket, ls_unit *lsu) {
	if (docket->error_callback) {
		ls_error *error;
		LOOP_OVER_LINKED_LIST(error, ls_error, lsu->errors) {
			if (error->warning) {
				TEMPORARY_TEXT(msg)
				WRITE_TO(msg, "warning: %S", error->message);
				(*(docket->error_callback))(&(error->tfp), "tangle warning: '%S'", msg);
				DISCARD_TEXT(msg)
			} else {
				(*(docket->error_callback))(&(error->tfp), "tangle error: '%S'", error->message);
			}
		}
	}
}

#line 182 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_web_inner(OUTPUT_STREAM, tangle_docket *docket, ls_web *W,
	pathname *extracts_path) {
	tangle_target *target = docket->target;
	if (target == NULL) internal_error("tangling web with no language");
	programming_language *language = target->tangle_language;
	if (language == NULL) internal_error("tangling web with no language");

	ls_chapter *C; ls_section *S;
	LOOP_OVER_TARGET_SECTIONS(C, S, target)
		Tangler__report_errors(docket, S->literate_source);

	LanguageMethods__shebang(OUT, language, W, target);
	LanguageMethods__additional_early_matter(OUT, language, W, target, docket);

	LOOP_OVER_TARGET_SECTIONS(C, S, target)
		Tangler__tangle_holons_in_segment(OUT, S->literate_source, docket, VERY_EARLY_TANGLE_SEGMENT);

	if (W->definitions_chunk == NULL) Tangler__tangle_constants(OUT, docket, W);

	LOOP_OVER_TARGET_SECTIONS(C, S, target)
		Tangler__tangle_holons_in_segment(OUT, S->literate_source, docket, EARLY_TANGLE_SEGMENT);

	LOOP_OVER_TARGET_SECTIONS(C, S, target)
		Tangler__tangle_holons_in_segment(OUT, S->literate_source, docket, MAIN_TANGLE_SEGMENT);

	LOOP_OVER_TARGET_SECTIONS(C, S, target)
		Tangler__tangle_holons_in_segment(OUT, S->literate_source, docket, LATE_TANGLE_SEGMENT);

	LOOP_OVER_TARGET_SECTIONS(C, S, target)
		Tangler__tangle_holons_in_segment(OUT, S->literate_source, docket, VERY_LATE_TANGLE_SEGMENT);

	LanguageMethods__gnabehs(OUT, language, W);

	if (extracts_path) {
		
{
#line 259 "inweb/literate-module/Chapter 4/The Tangler.w"
	filename *F;
	LOOP_OVER_LINKED_LIST(F, filename, W->header_filenames)
		Shell__copy(F, WebStructure__tangled_folder(W), "");

}
#line 216 "inweb/literate-module/Chapter 4/The Tangler.w"
;
		
{
#line 270 "inweb/literate-module/Chapter 4/The Tangler.w"
	text_stream *extract_names[MAX_EXTRACT_FILES];
	text_stream extract_files[MAX_EXTRACT_FILES];
	int no_extract_files = 0;
	ls_chapter *C; ls_section *S;
	LOOP_OVER_TARGET_CHUNKS(C, S, target)
		if (Str__len(L_chunk->extract_to) > 0)
			for (ls_line *lst = L_chunk->first_line; lst; lst = lst->next_line) {
				int j = no_extract_files;
				for (int i=0; i<no_extract_files; i++)
					if (Str__eq(L_chunk->extract_to, extract_names[i])) j = i;
				if (j == no_extract_files) {
					if (j == MAX_EXTRACT_FILES)
						Errors__fatal("too many extract files in tangle");
					extract_names[j] = Str__duplicate(L_chunk->extract_to);
					filename *F = Filenames__in(extracts_path, L_chunk->extract_to);
					if (STREAM_OPEN_TO_FILE(&(extract_files[j]), F, UTF8_ENC) == FALSE)
						Errors__fatal_with_file("unable to write extract file", F);
					no_extract_files++;
				}
				WRITE_TO(&(extract_files[j]), "%S\n", lst->text);
			}
	for (int i=0; i<no_extract_files; i++) STREAM_CLOSE(&(extract_files[i]));

}
#line 217 "inweb/literate-module/Chapter 4/The Tangler.w"
;
	}
	LanguageMethods__additional_tangling(language, W, target);
	Tangler__finish_with_docket(docket);
}

#line 226 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_constants(OUTPUT_STREAM, tangle_docket *docket, ls_web *W) {
	tangle_target *target = docket->target;
	programming_language *language = target->tangle_language;
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_TARGET_CHUNKS(C, S, target)
		if (L_chunk->chunk_type == DEFINITION_LSCT)
			if ((L_chunk->metadata.minor == DEFINE_COMMAND_MINLC) ||
				(L_chunk->metadata.minor == ENUMERATE_COMMAND_MINLC))
				
{
#line 249 "inweb/literate-module/Chapter 4/The Tangler.w"
	IfdefTags__open_ifdefs(OUT, L_par);
	LanguageMethods__start_definition(OUT, language,
		L_chunk->symbol_defined, L_chunk->code_excerpt, S, L_chunk->first_line, docket);
	IfdefTags__close_ifdefs(OUT, L_par);

}
#line 235 "inweb/literate-module/Chapter 4/The Tangler.w"
;
	LOOP_OVER_TARGET_CHUNKS(C, S, target)
		if (L_chunk->chunk_type == DEFINITION_LSCT)
			if (L_chunk->metadata.minor == DEFAULT_COMMAND_MINLC) {
				LanguageMethods__open_ifdef(OUT, language, L_chunk->symbol_defined, FALSE);
				
{
#line 249 "inweb/literate-module/Chapter 4/The Tangler.w"
	IfdefTags__open_ifdefs(OUT, L_par);
	LanguageMethods__start_definition(OUT, language,
		L_chunk->symbol_defined, L_chunk->code_excerpt, S, L_chunk->first_line, docket);
	IfdefTags__close_ifdefs(OUT, L_par);

}
#line 240 "inweb/literate-module/Chapter 4/The Tangler.w"
;
				LanguageMethods__close_ifdef(OUT, language, L_chunk->symbol_defined, FALSE);
			}
	Enumerations__define_extents(OUT, target, language, docket);
	CLike__define_classdef_constants(OUT, target, language, docket, W);
	LanguageMethods__additional_predeclarations(OUT, language, docket, W);
}

#line 298 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_holons_in_segment(OUTPUT_STREAM, ls_unit *lsu,
	tangle_docket *docket, int segment) {
	if (lsu == NULL) internal_error("no holon");
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		if ((lsu->context) && (lsu->context->definitions_chunk) &&
			(lsu->context->definitions_chunk->owner == par) && (segment == MAIN_TANGLE_SEGMENT))
			Tangler__tangle_constants(OUT, docket, lsu->context);
		if ((lsu->context) && (lsu->context->classes_chunk) &&
			(lsu->context->classes_chunk->owner == par) && (segment == MAIN_TANGLE_SEGMENT))
			CLike__define_classdef_macros(OUT, docket, lsu->context);
		if ((par->holon) && (par->holon->top_level) && (par->holon->addendum_to == NULL)) {
			text_stream *TO = OUT;
			text_stream *N = Holons__external_filename(par->holon);
			if (Str__len(N) > 0) {
				filename *F = Filenames__from_text_relative(docket->external_path, N);
				TO = Tangler__obtain_side_stream(docket, F);
			}
			if (segment == Tangler__segment_of_par(par)) {
				IfdefTags__open_ifdefs(TO, par);
				Tangler__tangle_holon(TO, par->holon, docket, NULL);
				IfdefTags__close_ifdefs(TO, par);
			}
		}
	}
}

#line 329 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_holon(OUTPUT_STREAM, ls_holon *main_holon, tangle_docket *docket,
	text_stream *indentation) {
	if (main_holon == NULL) internal_error("no holon");
	tangle_target *target = docket->target;
	if (target == NULL) internal_error("tangling holon with no target");

	ls_holon *holon = main_holon;
	
{
#line 347 "inweb/literate-module/Chapter 4/The Tangler.w"
	Tangler__tangle_code_excerpt(OUT, NULL, holon->corresponding_chunk->code_excerpt, NULL, NULL, docket, indentation);

}
#line 336 "inweb/literate-module/Chapter 4/The Tangler.w"
;
	LOOP_OVER_LINKED_LIST(holon, ls_holon, main_holon->addenda) {
		ls_paragraph *par = holon->corresponding_chunk->owner;
		IfdefTags__open_ifdefs(OUT, par);
		
{
#line 347 "inweb/literate-module/Chapter 4/The Tangler.w"
	Tangler__tangle_code_excerpt(OUT, NULL, holon->corresponding_chunk->code_excerpt, NULL, NULL, docket, indentation);

}
#line 340 "inweb/literate-module/Chapter 4/The Tangler.w"
;
		IfdefTags__close_ifdefs(OUT, par);
	}
	WRITE("\n%S", indentation);
}

#line 352 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_code_excerpt(OUTPUT_STREAM, text_stream *prefix, ls_code_excerpt *ex,
	text_stream *suffix, text_stream *line_suffix, tangle_docket *docket, text_stream *indentation) {
	holon_splice *hs;
	ls_line *last_line = NULL;
	tangle_target *target = docket->target;
	if (target == NULL) internal_error("tangling holon with no target");
	int next_line_does_not_follow = TRUE;
	TEMPORARY_TEXT(buffer)
	LOOP_OVER_CODE_EXCERPT(hs, ex) {
		ls_line *lst = hs->line;
		if (lst != last_line) {
			if (last_line != NULL) WRITE("%S\n%S", line_suffix, indentation);
			last_line = lst;
			int did_insert = FALSE;
			LanguageMethods__insert_in_tangle(OUT, &(did_insert), target->tangle_language, lst, docket);
			if (did_insert) next_line_does_not_follow = TRUE;
		}
		if (lst->suppress_tangling) {
			next_line_does_not_follow = TRUE;
			continue;
		}
		if (next_line_does_not_follow) {
			Tangler__tangle_line_marker(OUT, lst, docket);
			WRITE("%S", indentation);
			next_line_does_not_follow = FALSE;
		}
		if (prefix) { WRITE("%S", prefix); prefix = NULL; }
		
{
#line 424 "inweb/literate-module/Chapter 4/The Tangler.w"
	switch (hs->type) {
		case CODE_LSHST: 
{
#line 489 "inweb/literate-module/Chapter 4/The Tangler.w"
	Str__clear(buffer);
	Str__copy(buffer, hs->texts[0]);
	Tangler__tangle_illiterate_code_fragment(OUT, buffer, docket);

}
#line 425 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case EXPANSION_LSHST: 
{
#line 436 "inweb/literate-module/Chapter 4/The Tangler.w"
	if (docket->target)
		LanguageMethods__before_holon_expansion(OUT,
			docket->target->tangle_language, docket, hs->expansion->corresponding_chunk->owner);
	text_stream *indentation = NULL;
	if ((docket->target->tangle_language->indent_holon_expansion) &&
		(Str__len(buffer) > 0) && (Str__is_whitespace(buffer))) indentation = buffer;
	Tangler__tangle_holon(OUT, hs->expansion, docket, indentation);
	if (docket->target)
		LanguageMethods__after_holon_expansion(OUT,
			docket->target->tangle_language, docket, hs->expansion->corresponding_chunk->owner);
	Tangler__tangle_line_marker(OUT, hs->line, docket);

}
#line 426 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case COMMAND_LSHST: 
{
#line 464 "inweb/literate-module/Chapter 4/The Tangler.w"
	ls_chunk *chunk = hs->line->owning_chunk;
	int handled = LanguageMethods__special_tangle_command(OUT,
		docket->target->tangle_language, hs->texts[0]);
	ls_notation *ntn = chunk->owner->owning_unit->unit_notation;
	if (handled == FALSE) {
		ls_section *sect = LiterateSource__section_of_par(chunk->owner);
		if (sect) {
			ls_web *W = sect->owning_chapter->owning_web;
			if ((W) && (Bibliographic__look_up_datum(W, hs->texts[0]))) {
				WRITE("%S", Bibliographic__get_datum(W, hs->texts[0]));
				handled = TRUE;
			}
		}
	}
	if (handled == FALSE) {
		WRITE("%S%S%S", WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER),
			hs->texts[0], WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
	}

}
#line 427 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case VERBATIM_LSHST: 
{
#line 484 "inweb/literate-module/Chapter 4/The Tangler.w"
	Str__clear(buffer);
	Str__copy(buffer, hs->texts[0]);
	Tangler__tangle_illiterate_code_fragment(OUT, buffer, docket);

}
#line 428 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case COMMENT_LSHST: break;
		default: internal_error("unimplemented holon splice type");
	}

}
#line 379 "inweb/literate-module/Chapter 4/The Tangler.w"
;
	}
	DISCARD_TEXT(buffer)
	WRITE("%S", suffix);
	if (last_line != NULL) WRITE("\n%S", indentation);
}

#line 394 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_line_marker(OUTPUT_STREAM, ls_line *lst, tangle_docket *docket) {
	docket->at = lst->origin;
	if (docket->source_marker_callback) {
		(*(docket->source_marker_callback))(OUT, docket);
	} else {
		LanguageMethods__insert_line_marker(OUT, docket->target->tangle_language, lst);
	}
}

#line 407 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_line(OUTPUT_STREAM, ls_line *lst, tangle_docket *docket) {
	if (lst->owning_chunk == NULL) internal_error("loose line");
	ls_holon *holon = lst->owning_chunk->holon;
	if (holon == NULL) internal_error("no holon");
	Tangler__tangle_line_marker(OUT, lst, docket);
	TEMPORARY_TEXT(buffer)
	holon_splice *hs;
	LOOP_OVER_HOLON_DEFINITION(hs, holon)
		if (lst == hs->line)
			
{
#line 424 "inweb/literate-module/Chapter 4/The Tangler.w"
	switch (hs->type) {
		case CODE_LSHST: 
{
#line 489 "inweb/literate-module/Chapter 4/The Tangler.w"
	Str__clear(buffer);
	Str__copy(buffer, hs->texts[0]);
	Tangler__tangle_illiterate_code_fragment(OUT, buffer, docket);

}
#line 425 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case EXPANSION_LSHST: 
{
#line 436 "inweb/literate-module/Chapter 4/The Tangler.w"
	if (docket->target)
		LanguageMethods__before_holon_expansion(OUT,
			docket->target->tangle_language, docket, hs->expansion->corresponding_chunk->owner);
	text_stream *indentation = NULL;
	if ((docket->target->tangle_language->indent_holon_expansion) &&
		(Str__len(buffer) > 0) && (Str__is_whitespace(buffer))) indentation = buffer;
	Tangler__tangle_holon(OUT, hs->expansion, docket, indentation);
	if (docket->target)
		LanguageMethods__after_holon_expansion(OUT,
			docket->target->tangle_language, docket, hs->expansion->corresponding_chunk->owner);
	Tangler__tangle_line_marker(OUT, hs->line, docket);

}
#line 426 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case COMMAND_LSHST: 
{
#line 464 "inweb/literate-module/Chapter 4/The Tangler.w"
	ls_chunk *chunk = hs->line->owning_chunk;
	int handled = LanguageMethods__special_tangle_command(OUT,
		docket->target->tangle_language, hs->texts[0]);
	ls_notation *ntn = chunk->owner->owning_unit->unit_notation;
	if (handled == FALSE) {
		ls_section *sect = LiterateSource__section_of_par(chunk->owner);
		if (sect) {
			ls_web *W = sect->owning_chapter->owning_web;
			if ((W) && (Bibliographic__look_up_datum(W, hs->texts[0]))) {
				WRITE("%S", Bibliographic__get_datum(W, hs->texts[0]));
				handled = TRUE;
			}
		}
	}
	if (handled == FALSE) {
		WRITE("%S%S%S", WebNotation__left(ntn, METADATA_IN_STRINGS_NTNMARKER),
			hs->texts[0], WebNotation__right(ntn, METADATA_IN_STRINGS_NTNMARKER));
	}

}
#line 427 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case VERBATIM_LSHST: 
{
#line 484 "inweb/literate-module/Chapter 4/The Tangler.w"
	Str__clear(buffer);
	Str__copy(buffer, hs->texts[0]);
	Tangler__tangle_illiterate_code_fragment(OUT, buffer, docket);

}
#line 428 "inweb/literate-module/Chapter 4/The Tangler.w"
; break;
		case COMMENT_LSHST: break;
		default: internal_error("unimplemented holon splice type");
	}

}
#line 416 "inweb/literate-module/Chapter 4/The Tangler.w"
;
	WRITE("\n");
	DISCARD_TEXT(buffer)
}

#line 498 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_literate_code_fragment(OUTPUT_STREAM, text_stream *code,
	tangle_docket *docket, ls_line *lst) {
	ls_unit *lsu = LiterateSource__unit_of_line(lst);
	finite_state_machine *machine =
		HolonSyntax__get(lsu->unit_notation, docket->target->tangle_language);
	FSM__reset_machine(machine);
	TEMPORARY_TEXT(name)
	TEMPORARY_TEXT(output)
	for (int i=0; i<Str__len(code); i++) {
		inchar32_t c = Str__get_at(code, i);
		int event = FSM__cycle_machine(machine, c, NULL);
		PUT_TO(name, c);
		PUT_TO(output, c);
		switch (event) {
			case NAME_START_FSMEVENT: {
				Str__clear(name);
				break;
			}
			case NAME_END_FSMEVENT: {
				int ho_len = Str__len(WebNotation__left(lsu->unit_notation, NAMED_HOLONS_NTNMARKER));
				int hc_len = Str__len(WebNotation__right(lsu->unit_notation, NAMED_HOLONS_NTNMARKER));
				Str__truncate(name, Str__len(name) - hc_len);
				ls_holon *holon = Holons__find_holon(name, lsu->local_holon_namespace, FALSE, NULL);
				if (holon) {
					int excess = ho_len + Str__len(name) + hc_len;
					Str__truncate(output, Str__len(output) - excess);
					LanguageMethods__before_holon_expansion(output,
						docket->target->tangle_language, docket, holon->corresponding_chunk->owner);
					Tangler__tangle_holon(output, holon, docket, NULL);
					LanguageMethods__after_holon_expansion(output,
						docket->target->tangle_language, docket, holon->corresponding_chunk->owner);
				}
				break;
			}
			case FILE_NAME_START_FSMEVENT: {
				Str__clear(name);
				break;
			}
			case FILE_NAME_END_FSMEVENT: {
				int ho_len = Str__len(WebNotation__left(lsu->unit_notation, FILE_NAMED_HOLONS_NTNMARKER));
				int hc_len = Str__len(WebNotation__right(lsu->unit_notation, FILE_NAMED_HOLONS_NTNMARKER));
				Str__truncate(name, Str__len(name) - hc_len);
				ls_holon *holon = Holons__find_holon(name, lsu->local_holon_namespace, FALSE, NULL);
				if (holon) {
					int excess = ho_len + Str__len(name) + hc_len;
					Str__truncate(output, Str__len(output) - excess);
					LanguageMethods__before_holon_expansion(output,
						docket->target->tangle_language, docket, holon->corresponding_chunk->owner);
					Tangler__tangle_holon(output, holon, docket, NULL);
					LanguageMethods__after_holon_expansion(output,
						docket->target->tangle_language, docket, holon->corresponding_chunk->owner);
				}
				break;
			}
		}
	}
	DISCARD_TEXT(name)
	Tangler__tangle_illiterate_code_fragment(OUT, output, docket);
}

#line 567 "inweb/literate-module/Chapter 4/The Tangler.w"
void Tangler__tangle_illiterate_code_fragment(OUTPUT_STREAM, text_stream *text,
	tangle_docket *docket) {
	if ((docket->command_callback) || (docket->bplus_callback)) {
		TEMPORARY_TEXT(command)
		TEMPORARY_TEXT(argument)
		int sfp = 0;
		inchar32_t cr = 0;
		do {
			Str__clear(command);
			Str__clear(argument);
			
{
#line 591 "inweb/literate-module/Chapter 4/The Tangler.w"
	cr = Str__get_at(text, sfp++);

}
#line 577 "inweb/literate-module/Chapter 4/The Tangler.w"
;
			NewCharacter: if (cr == 0) break;
			
{
#line 594 "inweb/literate-module/Chapter 4/The Tangler.w"
	if (cr == '{') {
		
{
#line 591 "inweb/literate-module/Chapter 4/The Tangler.w"
	cr = Str__get_at(text, sfp++);

}
#line 595 "inweb/literate-module/Chapter 4/The Tangler.w"
;
		if ((cr == '-') && (docket->command_callback)) {
			
{
#line 623 "inweb/literate-module/Chapter 4/The Tangler.w"
	Str__clear(command);
	Str__clear(argument);
	int com_mode = TRUE;
	while (TRUE) {
		
{
#line 591 "inweb/literate-module/Chapter 4/The Tangler.w"
	cr = Str__get_at(text, sfp++);

}
#line 627 "inweb/literate-module/Chapter 4/The Tangler.w"
;
		if ((cr == '}') || (cr == 0)) break;
		if ((cr == ':') && (com_mode)) { com_mode = FALSE; continue; }
		if (com_mode) PUT_TO(command, cr);
		else PUT_TO(argument, cr);
	}

}
#line 597 "inweb/literate-module/Chapter 4/The Tangler.w"
;
			if (Str__get_first_char(command) == '!') continue;
			(*(docket->command_callback))(OUT, command, argument, docket);
			continue;
		} else { 
			PUT_TO(OUT, '{');
			goto NewCharacter;
		}
	}
	if ((cr == '(') && (docket->bplus_callback)) {
		
{
#line 591 "inweb/literate-module/Chapter 4/The Tangler.w"
	cr = Str__get_at(text, sfp++);

}
#line 607 "inweb/literate-module/Chapter 4/The Tangler.w"
;
		if (cr == '+') {
			
{
#line 638 "inweb/literate-module/Chapter 4/The Tangler.w"
	TEMPORARY_TEXT(material)
	while (TRUE) {
		
{
#line 591 "inweb/literate-module/Chapter 4/The Tangler.w"
	cr = Str__get_at(text, sfp++);

}
#line 640 "inweb/literate-module/Chapter 4/The Tangler.w"
;
		if (cr == 0) break;
		if ((cr == ')') && (Str__get_last_char(material) == '+')) {
			Str__delete_last_character(material); break; }
		PUT_TO(material, cr);
	}
	(*(docket->bplus_callback))(material, docket);
	DISCARD_TEXT(material)


}
#line 609 "inweb/literate-module/Chapter 4/The Tangler.w"
;
			continue;
		} else { 
			PUT_TO(OUT, '(');
			goto NewCharacter;
		}
	}
	PUT_TO(OUT, cr);

}
#line 579 "inweb/literate-module/Chapter 4/The Tangler.w"
;
		} while (cr != 0);
		DISCARD_TEXT(command)
		DISCARD_TEXT(argument)
	} else if (docket->target) {
		LanguageMethods__tangle_line(OUT, docket->target->tangle_language, text);
	} else {
		WRITE("%S", text);
	}
}

#line 35 "inweb/literate-module/Chapter 4/Ctags Support.w"
void Ctags__write(ls_web *W, filename *F) {
	text_stream ctags_file;
	pathname *P = NULL;
	if (F) {
		P = Filenames__up(F);
	} else {
		P = W->path_to_web;
		F = Filenames__in(P, TL_IS_4317);
	}
	text_stream *OUT = &ctags_file;
	if (STREAM_OPEN_TO_FILE(OUT, F, UTF8_ENC) == FALSE)
		Errors__fatal_with_file("unable to write ctags file", F);
	
{
#line 86 "inweb/literate-module/Chapter 4/Ctags Support.w"
	WRITE("!_TAG_FILE_FORMAT\t2\t/extended format; --format=1 will not append ;\" to lines/\n");
	WRITE("!_TAG_FILE_SORTED\t0\t/0=unsorted, 1=sorted, 2=foldcase/\n");
	WRITE("!_TAG_PROGRAM_AUTHOR\tGraham Nelson\t/graham.nelson@mod-langs.ox.ac.uk/\n");
	WRITE("!_TAG_PROGRAM_NAME\tinform7\t//\n");
	if (Time__fixed())
		WRITE("!_TAG_PROGRAM_VERSION\t10.2.0\t/built [[28 March 2016]]/\n");
	else
		WRITE("!_TAG_PROGRAM_VERSION\t10.2.0\t/built 24 June 2026/\n");

}
#line 47 "inweb/literate-module/Chapter 4/Ctags Support.w"
;
	
{
#line 101 "inweb/literate-module/Chapter 4/Ctags Support.w"
	defined_constant *str;
	LOOP_OVER_LINKED_LIST(str, defined_constant, CodeAnalysis__defined_constants_list(W)) {
		WRITE("%S\t", str->name);
		Ctags__write_line_ref(OUT, str->at, P);
		WRITE(";\"\t");
		WRITE("d");
		WRITE("\n");
	}

}
#line 48 "inweb/literate-module/Chapter 4/Ctags Support.w"
;
	
{
#line 115 "inweb/literate-module/Chapter 4/Ctags Support.w"
	language_type *str;
	LOOP_OVER_LINKED_LIST(str, language_type, CodeAnalysis__language_types_list(W)) {
		WRITE("%S\t", str->structure_name);
		Ctags__write_line_ref(OUT, str->structure_header_at, P);
		WRITE(";\"\t");
		WRITE("t\ttyperef:struct:%S", str->structure_name);
		WRITE("\n");
	}

}
#line 49 "inweb/literate-module/Chapter 4/Ctags Support.w"
;
	
{
#line 127 "inweb/literate-module/Chapter 4/Ctags Support.w"
	language_function *fn;
	LOOP_OVER_LINKED_LIST(fn, language_function, CodeAnalysis__language_functions_list(W)) {
		WRITE("%S\t", fn->function_name);
		Ctags__write_line_ref(OUT, fn->function_header_at, P);
		WRITE(";\"\t");
		WRITE("f");
		WRITE("\n");
	}

}
#line 50 "inweb/literate-module/Chapter 4/Ctags Support.w"
;
	STREAM_CLOSE(OUT);
}

#line 137 "inweb/literate-module/Chapter 4/Ctags Support.w"
int Ctags__useful_tags_exist(ls_web *W) {
	if (LinkedLists__len(CodeAnalysis__defined_constants_list(W)) > 0) return TRUE;
	if (LinkedLists__len(CodeAnalysis__language_types_list(W)) > 0) return TRUE;
	if (LinkedLists__len(CodeAnalysis__language_functions_list(W)) > 0) return TRUE;
	return FALSE;
}

#line 158 "inweb/literate-module/Chapter 4/Ctags Support.w"
void Ctags__write_line_ref(OUTPUT_STREAM, ls_line *lst, pathname *P) {
	ls_section *S = LiterateSource__section_of_line(lst);
	TEMPORARY_TEXT(fn)
	WRITE_TO(fn, "%f", S->source_file_for_section);
	if (Platform__is_folder_separator(Str__get_first_char(fn)) == FALSE) {
		Str__clear(fn);
		Filenames__to_text_relative(fn, S->source_file_for_section, P);
	}
	WRITE("%S\t/^", fn);
	DISCARD_TEXT(fn)
	for (int i = 0; i < Str__len(lst->text); i++) {
		inchar32_t c = Str__get_at(lst->text, i);
		switch (c) {
			case '/': PUT('\\'); PUT(c); break;
			case '^': if (i == 0) PUT('\\'); PUT(c); break;
			case '$': if (i < Str__len(lst->text) - 1) PUT('\\'); PUT(c); break;
			default: PUT(c); break;
		}
	}
	WRITE("$/");
}

#line 194 "inweb/literate-module/Chapter 4/Ctags Support.w"
void Ctags__note_defined_constant(ls_line *lst, text_stream *name, ls_web *W) {
	defined_constant *dc = CREATE(defined_constant);
	dc->name = Str__duplicate(name);
	dc->at = lst;
	ADD_TO_LINKED_LIST(dc, defined_constant, CodeAnalysis__defined_constants_list(W));
}

#line 26 "inweb/literate-module/Chapter 5/Weaving Details.w"
void WeavingDetails__initialise(ls_web *W) {
	
{
#line 38 "inweb/literate-module/Chapter 5/Weaving Details.w"
	ls_web_weaving_details *weave_details = CREATE(ls_web_weaving_details);
	W->weaving_ref = (void *) weave_details;
	weave_details->as_ebook = NULL;
	weave_details->redirect_weaves_to = NULL;

}
#line 27 "inweb/literate-module/Chapter 5/Weaving Details.w"
;
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) {
		
{
#line 44 "inweb/literate-module/Chapter 5/Weaving Details.w"
	ls_chapter_weaving_details *weave_details = CREATE(ls_chapter_weaving_details);
	C->weaving_ref = (void *) weave_details;
	weave_details->ch_weave = NULL;

}
#line 30 "inweb/literate-module/Chapter 5/Weaving Details.w"
;
		ls_section *S;
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			
{
#line 49 "inweb/literate-module/Chapter 5/Weaving Details.w"
	ls_section_weaving_details *weave_details = CREATE(ls_section_weaving_details);
	S->weaving_ref = (void *) weave_details;
	weave_details->sect_weave = NULL;
	weave_details->sect_weave_to = NULL;

}
#line 33 "inweb/literate-module/Chapter 5/Weaving Details.w"
;
	}
}

#line 57 "inweb/literate-module/Chapter 5/Weaving Details.w"
ebook *WeavingDetails__get_as_ebook(ls_web *W) {
	return ((ls_web_weaving_details *) (W->weaving_ref))->as_ebook;
}

#line 61 "inweb/literate-module/Chapter 5/Weaving Details.w"
void WeavingDetails__set_as_ebook(ls_web *W, ebook *val) {
	((ls_web_weaving_details *) (W->weaving_ref))->as_ebook = val;
}

#line 65 "inweb/literate-module/Chapter 5/Weaving Details.w"
pathname *WeavingDetails__get_redirect_weaves_to(ls_web *W) {
	return ((ls_web_weaving_details *) (W->weaving_ref))->redirect_weaves_to;
}

#line 69 "inweb/literate-module/Chapter 5/Weaving Details.w"
void WeavingDetails__set_redirect_weaves_to(ls_web *W, pathname *val) {
	((ls_web_weaving_details *) (W->weaving_ref))->redirect_weaves_to = val;
}

#line 76 "inweb/literate-module/Chapter 5/Weaving Details.w"
weave_order *WeavingDetails__get_ch_weave(ls_chapter *C) {
	return ((ls_chapter_weaving_details *) (C->weaving_ref))->ch_weave;
}

#line 80 "inweb/literate-module/Chapter 5/Weaving Details.w"
void WeavingDetails__set_ch_weave(ls_chapter *C, weave_order *O) {
	((ls_chapter_weaving_details *) (C->weaving_ref))->ch_weave = O;
}

#line 87 "inweb/literate-module/Chapter 5/Weaving Details.w"
weave_order *WeavingDetails__get_sect_weave(ls_section *S) {
	return ((ls_section_weaving_details *) (S->weaving_ref))->sect_weave;
}

#line 91 "inweb/literate-module/Chapter 5/Weaving Details.w"
void WeavingDetails__set_sect_weave(ls_section *S, weave_order *val) {
	((ls_section_weaving_details *) (S->weaving_ref))->sect_weave = val;
}

#line 95 "inweb/literate-module/Chapter 5/Weaving Details.w"
filename *WeavingDetails__get_section_weave_to(ls_section *S) {
	if (S->weaving_ref == NULL) return NULL;
	return ((ls_section_weaving_details *) (S->weaving_ref))->sect_weave_to;
}

#line 100 "inweb/literate-module/Chapter 5/Weaving Details.w"
void WeavingDetails__set_section_weave_to(ls_section *S, filename *val) {
	((ls_section_weaving_details *) (S->weaving_ref))->sect_weave_to = val;
}

#line 173 "inweb/literate-module/Chapter 5/The Swarm.w"
weave_reporting Swarm__new_reportage(OUTPUT_STREAM, ls_web *W, int verbose_mode) {
	weave_reporting R;
	R.OUT = OUT;
	R.W = W;
	R.verbose = verbose_mode;
	R.last_reported_weave_path = NULL;
	R.file_weaving_reports_made = 0;
	R.files_copied = NEW_LINKED_LIST(weave_copy_record);
	R.plugins_copied = NEW_LINKED_LIST(weave_plugin);
	return R;
}

#line 185 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__begin_report_run(weave_reporting *R) {
	if (R) {
		R->last_reported_weave_path = NULL;
		R->file_weaving_reports_made = 0;
	} else internal_error("no weave reporting");
}

#line 192 "inweb/literate-module/Chapter 5/The Swarm.w"
int Swarm__report_copy(weave_reporting *R, filename *F, pathname *P, int creating) {
	int copy_needed = TRUE;
	if (R) {
		TEMPORARY_TEXT(file_text)
		TEMPORARY_TEXT(path_text)
		WRITE_TO(file_text, "%f", F);
		WRITE_TO(path_text, "%p", P);

		weave_copy_record *wcr;
		LOOP_OVER_LINKED_LIST(wcr, weave_copy_record, R->files_copied)
			if ((Str__eq(file_text, wcr->filename_text)) &&
				(Str__eq(path_text, wcr->pathname_text))) {
				copy_needed = FALSE;
				break;
			}
		if (copy_needed) {
			wcr = CREATE(weave_copy_record);
			wcr->filename_text = Str__duplicate(file_text);
			wcr->pathname_text = Str__duplicate(path_text);
			wcr->noted = FALSE;
			ADD_TO_LINKED_LIST(wcr, weave_copy_record, R->files_copied);
		}
		DISCARD_TEXT(file_text)
		DISCARD_TEXT(path_text)

		if (copy_needed) {
			text_stream *OUT = R->OUT;
			if (R->verbose) {
				if (creating) WRITE("Creating %p\n", P);
				WRITE("Copy asset %f -> %p\n", F, P);
			} else {
				if (creating) WRITE("created: %p\n", P);
			}
		}
	} else internal_error("no weave reporting");
	return copy_needed;
}

#line 230 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__report_embedding(weave_reporting *R, filename *F) {
	if (R) {
		text_stream *OUT = R->OUT;
		if (R->verbose) WRITE("Embed asset %f\n", F);
	} else internal_error("no weave reporting");
}

#line 237 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__report_collation(weave_reporting *R, filename *F) {
	if (R) {
		text_stream *OUT = R->OUT;
		if (R->verbose) WRITE("Collate asset %f\n", F);
	} else internal_error("no weave reporting");
}

#line 244 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__report_woven_file(weave_reporting *R, filename *F, weave_order *wv) {
	if (R) {
		text_stream *OUT = R->OUT;
		if (R->verbose) {
			if (wv) WRITE("    [%S -> ", wv->booklet_title);
			else WRITE("    [");
			pathname *P = Filenames__up(F);
			if (Pathnames__resemble(P, R->last_reported_weave_path) == FALSE) WRITE("%f", F);
			else WRITE("... %S", Filenames__get_leafname(F));
			R->last_reported_weave_path = P;
			if (wv) WeavingFormats__report_on_post_processing(wv);
			WRITE("]\n");
		} else {
			if (R->W->single_file) {
				WRITE("    generated: %f\n", F);
			} else {
				if (R->file_weaving_reports_made == 0) WRITE("    ");
				WRITE("[");
				pathname *P = Filenames__up(F);
				if (Pathnames__resemble(P, R->last_reported_weave_path) == FALSE) WRITE("%f", F);
				else Filenames__write_unextended_leafname(OUT, F);
				R->last_reported_weave_path = P;
				if (wv) WeavingFormats__report_on_post_processing(wv);
				WRITE("] ");
				R->file_weaving_reports_made++;
			}
		}
	} else internal_error("no weave reporting");
}

#line 274 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__report_plugin(weave_reporting *R, weave_plugin *wp) {
	if (R) {
		weave_plugin *wp2;
		LOOP_OVER_LINKED_LIST(wp2, weave_plugin, R->plugins_copied)
			if (wp2 == wp)
				return;
		ADD_TO_LINKED_LIST(wp, weave_plugin, R->plugins_copied);
		text_stream *OUT = R->OUT;
		if (R->verbose) WRITE("Include plugin '%S'\n", wp->plugin_name);
	} else internal_error("no weave reporting");
}

#line 286 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__report_colour_scheme(weave_reporting *R, colour_scheme *cs) {
	if (R) {
		text_stream *OUT = R->OUT;
		if (R->verbose) WRITE("Include colour scheme '%S'\n", cs->scheme_name);
	} else internal_error("no weave reporting");
}

#line 293 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__report_empty_warning(weave_reporting *R, text_stream *tag) {
	if (R) {
		text_stream *OUT = R->OUT;
		WRITE("    warning: no paragraphs were tagged '%S', so weave was empty\n", tag);
	} else internal_error("no weave reporting");
}

#line 300 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__end_report_run(weave_reporting *R) {
	if (R) {
		if (R->file_weaving_reports_made > 0) {
			WRITE_TO(R->OUT, "\n");
			R->file_weaving_reports_made = 0;
		}
	} else internal_error("no weave reporting");
}

#line 309 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__end_report(weave_reporting *R) {
	if (R) {
		text_stream *OUT = R->OUT;
		int NC = LinkedLists__len(R->files_copied);
		int NP = LinkedLists__len(R->plugins_copied);
		Swarm__end_report_run(R);
		if (NC > 0) {
			weave_copy_record *wcr;
			LOOP_OVER_LINKED_LIST(wcr, weave_copy_record, R->files_copied)
				if (wcr->noted == FALSE) {
					int n = 0;
					weave_copy_record *wcr2;
					LOOP_OVER_LINKED_LIST(wcr2, weave_copy_record, R->files_copied)
						if ((wcr2->noted == FALSE) &&
							(Str__eq(wcr->pathname_text, wcr2->pathname_text))) {
							n++; wcr2->noted = TRUE;
						}
					WRITE("    %d file%s copied to: %S\n", n, (n != 1)?"s":"", wcr->pathname_text);
				}
		}
		if ((R->verbose) && (NP > 0)) {
			WRITE("    used plugin%s: ", (NP != 1)?"s":"");
			weave_plugin *wp;
			int c = 0;
			LOOP_OVER_LINKED_LIST(wp, weave_plugin, R->plugins_copied) {
				if (c++ > 0) WRITE(", ");
				WRITE("%S", wp->plugin_name);
			}
			WRITE("\n");
		}
	} else internal_error("no weave reporting");
}

#line 347 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__weave(ls_colony *context, ls_colony_member *CM, ls_web *W, filename *to, pathname *into,
	ls_pattern *pattern, int swarm_mode, text_stream *range, text_stream *tag,
	int verbose_mode, int silent_mode) {
	weave_reporting R = Swarm__new_reportage(silent_mode?NULL:STDOUT, W, verbose_mode);
	if (context) Colonies__fully_load(context);
	Conventions__establish(W, context);
	Swarm__redirect(W, CM, into);
	int r = WeavingFormats__begin_weaving(W, pattern);
	if (r != SWARM_OFF_SWM) swarm_mode = r;
	if (Str__len(tag) > 0) swarm_mode = SWARM_OFF_SWM;
	if ((W) && (CM == NULL)) CM = Colonies__find_ls_colony_member(W);
	if (swarm_mode == SWARM_OFF_SWM) {
		Swarm__weave_subset(context, CM, W, range, tag, pattern, to, WeavingDetails__get_redirect_weaves_to(W), &R);
	} else {
		Swarm__weave_swarm(context, CM, W, range, swarm_mode, tag, pattern, to, WeavingDetails__get_redirect_weaves_to(W), &R);
	}
	WeavingFormats__end_weaving(W, pattern);
	Swarm__end_report(&R);
	Swarm__cancel_redirection(W);
}

#line 368 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__redirect(ls_web *W, ls_colony_member *CM, pathname *into) {
	if (into == NULL) {
		if (CM) into = Colonies__weave_path(CM);
		else if (W->single_file) into = Filenames__up(W->single_file);
		else into = WebStructure__woven_folder(W, 6);
	}
	WeavingDetails__set_redirect_weaves_to(W, into);
}

#line 377 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__cancel_redirection(ls_web *W) {
	WeavingDetails__set_redirect_weaves_to(W, NULL);
}

#line 399 "inweb/literate-module/Chapter 5/The Swarm.w"
weave_order *swarm_leader = NULL; 

#line 401 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__weave_swarm(ls_colony *context, ls_colony_member *CM, ls_web *W,
	text_stream *range, int swarm_mode, text_stream *tag,
	ls_pattern *pattern, filename *to, pathname *into, weave_reporting *R) {
	swarm_leader = NULL;
	Swarm__begin_report_run(R);
	ls_chapter *C;
	ls_section *S;
	int pc = 0;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) {
		if (C->imported == FALSE) {
			if (swarm_mode == SWARM_CHAPTERS_SWM)
				if ((W->chaptered == TRUE) && (WebRanges__is_within(C->ch_range, range))) {
					weave_order *wv = Swarm__weave_subset_inner(context, CM, W, C->ch_range, FALSE,
						tag, pattern, to, into, R);
					if (wv) {
						pc += wv->paragraphs_woven;
						WeavingDetails__set_ch_weave(C, wv);
						if (Str__len(range) > 0) swarm_leader = wv;
					}
				}
			if (swarm_mode == SWARM_SECTIONS_SWM)
				LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
					if (WebRanges__is_within(WebRanges__of(S), range)) {
						weave_order *wv =
							Swarm__weave_subset_inner(context, CM, W,
								WebRanges__of(S), FALSE, tag, pattern, to, into, R);
						if (wv) {
							pc += wv->paragraphs_woven;
							WeavingDetails__set_sect_weave(S, wv);
						}
					}
			Swarm__end_report_run(R);
		}
	}
	Swarm__weave_index_templates(context, CM, W, range, pattern, into, R);
	if ((Str__len(tag) > 0) && (pc == 0)) Swarm__report_empty_warning(R, tag);
}

#line 439 "inweb/literate-module/Chapter 5/The Swarm.w"
weave_order *Swarm__weave_subset(ls_colony *context, ls_colony_member *CM, ls_web *W, text_stream *range,
	text_stream *tag, ls_pattern *pattern, filename *to, pathname *into,
	weave_reporting *R) {
	weave_order *wv = Swarm__weave_subset_inner(context, CM, W, range, FALSE,
		tag, pattern, to, into, R);
	Swarm__end_report_run(R);
	if ((Str__len(tag) > 0) && (wv->paragraphs_woven == 0)) Swarm__report_empty_warning(R, tag);
	return wv;
}

#line 454 "inweb/literate-module/Chapter 5/The Swarm.w"
weave_order *Swarm__weave_subset_inner(ls_colony *context, ls_colony_member *CM, ls_web *W,
	text_stream *range, int open_afterwards, text_stream *tag,
	ls_pattern *pattern, filename *to, pathname *into, weave_reporting *R) {
	weave_order *wv = NULL;
	if (WebStructure__has_errors(W) == FALSE) {
		CodeAnalysis__analyse_code(W);
		
{
#line 498 "inweb/literate-module/Chapter 5/The Swarm.w"
	wv = CREATE(weave_order);
	wv->weave_colony = context;
	wv->weave_web = W;
	wv->weave_range = Str__duplicate(range);
	wv->pattern = pattern;
	wv->theme_match = Str__duplicate(tag);
	wv->booklet_title = Str__new();
	wv->format = Patterns__get_format(W, pattern);
	wv->post_processing_results = NULL;
	wv->self_contained = FALSE;
	if (CM) {
		wv->navigation = CM->navigation;
		wv->breadcrumbs = CM->breadcrumb_tail;
		wv->home_leaf = CM->home_leaf;
	} else {
		wv->navigation = NULL;
		wv->breadcrumbs = NEW_LINKED_LIST(breadcrumb_request);
		wv->home_leaf = TL_IS_4318;
	}
	wv->plugins = NEW_LINKED_LIST(weave_plugin);
	wv->colour_schemes = NEW_LINKED_LIST(colour_scheme);
	if (WebStructure__weave_has_only_one_section(W)) wv->self_contained = TRUE;
	wv->reportage = R;
	wv->paragraphs_woven = 0;

	wv->current_weave_line = NULL;
	wv->current_weave_file = NULL;
	wv->carousel_number = 1;

	int has_content = FALSE;
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			if (WebRanges__is_within(WebRanges__of(S), wv->weave_range))
				has_content = TRUE;
	if (has_content == FALSE)
		Errors__fatal("no sections match that range");

	TEMPORARY_TEXT(leafname)
	
{
#line 565 "inweb/literate-module/Chapter 5/The Swarm.w"
	int extend = TRUE;
	match_results mr = Regexp__create_mr();
	if (W->single_file) {
		wv->booklet_title = Str__duplicate(Bibliographic__get_datum(W, TL_IS_4319));
		if (CM) { WRITE_TO(leafname, "%S", wv->home_leaf); extend = FALSE; }
		else Filenames__write_unextended_leafname(leafname, W->single_file);
		if (Str__len(wv->theme_match) > 0)
			
{
#line 617 "inweb/literate-module/Chapter 5/The Swarm.w"
	Str__clear(wv->booklet_title);
	WRITE_TO(wv->booklet_title, "Extracts: %S", wv->theme_match);
	Str__copy(leafname, wv->theme_match);

}
#line 572 "inweb/literate-module/Chapter 5/The Swarm.w"
;
	} else if ((W->is_page) || (wv->self_contained)) {
		wv->booklet_title = Str__duplicate(Bibliographic__get_datum(W, TL_IS_4320));
		if (CM) { WRITE_TO(leafname, "%S", wv->home_leaf); extend = FALSE; }
		else WRITE_TO(leafname, "%S", W->declaration->name);
		if (Str__len(leafname) == 0)
			WRITE_TO(leafname, "%S", WebStructure__range_of_first_section(W));
		if (Str__len(leafname) == 0) {
			WRITE_TO(leafname, "%S", wv->home_leaf); extend = FALSE;
		}
		if (Str__len(wv->theme_match) > 0)
			
{
#line 617 "inweb/literate-module/Chapter 5/The Swarm.w"
	Str__clear(wv->booklet_title);
	WRITE_TO(wv->booklet_title, "Extracts: %S", wv->theme_match);
	Str__copy(leafname, wv->theme_match);

}
#line 583 "inweb/literate-module/Chapter 5/The Swarm.w"
;
	} else if (Str__eq_wide_string(range, U"0")) {
		wv->booklet_title = Str__new_from_wide_string(U"Complete Program");
		WRITE_TO(leafname, "Complete");
		if (Str__len(wv->theme_match) > 0)
			
{
#line 617 "inweb/literate-module/Chapter 5/The Swarm.w"
	Str__clear(wv->booklet_title);
	WRITE_TO(wv->booklet_title, "Extracts: %S", wv->theme_match);
	Str__copy(leafname, wv->theme_match);

}
#line 588 "inweb/literate-module/Chapter 5/The Swarm.w"
;
	} else if (Regexp__match(&mr, range, U"%d+")) {
		Str__clear(wv->booklet_title);
		WRITE_TO(wv->booklet_title, "Chapter %S", range);
		Str__copy(leafname, wv->booklet_title);
	} else if (Regexp__match(&mr, range, U"%[A-O]")) {
		Str__clear(wv->booklet_title);
		WRITE_TO(wv->booklet_title, "Appendix %S", range);
		Str__copy(leafname, wv->booklet_title);
	} else if (Str__eq_wide_string(range, U"P")) {
		wv->booklet_title = Str__new_from_wide_string(U"Preliminaries");
		Str__copy(leafname, wv->booklet_title);
	} else if (Str__eq_wide_string(range, U"M")) {
		wv->booklet_title = Str__new_from_wide_string(U"Manual");
		Str__copy(leafname, wv->booklet_title);
	} else {
		ls_section *S = WebRanges__to_section(W, range);
		if (S) Str__copy(wv->booklet_title, S->sect_title);
		else Str__copy(wv->booklet_title, range);
		Str__copy(leafname, range);
	}
	Bibliographic__set_datum(W, TL_IS_4321, wv->booklet_title);
	LOOP_THROUGH_TEXT(P, leafname)
		if ((Str__get(P) == '/') || (Str__get(P) == ' '))
			Str__put(P, '-');
	if (extend) WRITE_TO(leafname, "%S", WeavingFormats__file_extension(wv->format));
	Regexp__dispose_of(&mr);

}
#line 538 "inweb/literate-module/Chapter 5/The Swarm.w"
;
	pathname *H = WeavingDetails__get_redirect_weaves_to(W);
	if (H == NULL) H = into;
	if (H == NULL) {
		if (W->single_file == NULL)
	 		H = WebStructure__woven_folder(W, 3);
	 	else
	 		H = Filenames__up(W->single_file);
	}
	if (to) {
		wv->weave_to = to;
		wv->self_contained = TRUE;
	} else {
		wv->weave_to = Filenames__in(H, leafname);
	}
	if (Str__len(pattern->initial_extension) > 0)
		wv->weave_to = Filenames__set_extension(wv->weave_to, pattern->initial_extension);
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			if (WebRanges__is_within(WebRanges__of(S), wv->weave_range))
				WeavingDetails__set_section_weave_to(S, wv->weave_to);
	DISCARD_TEXT(leafname)

}
#line 460 "inweb/literate-module/Chapter 5/The Swarm.w"
;
		Weaver__weave(wv);
		Patterns__post_process(wv->pattern, wv);
		WeavingFormats__post_process_weave(wv, open_afterwards);
		Swarm__report_woven_file(R, wv->weave_to, wv);
	}
	return wv;
}

#line 622 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__ensure_plugin(weave_order *wv, text_stream *name) {
	weave_plugin *existing;
	LOOP_OVER_LINKED_LIST(existing, weave_plugin, wv->plugins)
		if (Str__eq_insensitive(name, existing->plugin_name))
			return;
	weave_plugin *wp = Assets__new(name);
	ADD_TO_LINKED_LIST(wp, weave_plugin, wv->plugins);
}

#line 631 "inweb/literate-module/Chapter 5/The Swarm.w"
colour_scheme *Swarm__ensure_colour_scheme(weave_order *wv, text_stream *name,
	text_stream *pre) {
	colour_scheme *existing;
	LOOP_OVER_LINKED_LIST(existing, colour_scheme, wv->colour_schemes)
		if (Str__eq_insensitive(name, existing->scheme_name))
			return existing;
	colour_scheme *cs = Assets__find_colour_scheme(wv->weave_web, wv->pattern, name, pre);
	if (cs == NULL) {
		if (Str__eq(name, TL_IS_4322)) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "No CSS file for the colour scheme '%S' can be found", name);
			WebErrors__issue_at(err, NULL);
		} else {
			return Swarm__ensure_colour_scheme(wv, TL_IS_4323, TL_IS_4324);
		}
	}
	if (cs) ADD_TO_LINKED_LIST(cs, colour_scheme, wv->colour_schemes);
	return cs;
}

#line 651 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__include_plugins(OUTPUT_STREAM, ls_web *W, weave_order *wv, filename *from) {
	weave_plugin *wp;
	LOOP_OVER_LINKED_LIST(wp, weave_plugin, wv->plugins)
		Assets__include_plugin(OUT, W, wp, wv->pattern, from, wv->reportage, wv->weave_colony);
	colour_scheme *cs;
	LOOP_OVER_LINKED_LIST(cs, colour_scheme, wv->colour_schemes)
		Assets__include_colour_scheme(OUT, W, cs, wv->pattern, from, wv->reportage, wv->weave_colony);
}

#line 663 "inweb/literate-module/Chapter 5/The Swarm.w"
void Swarm__weave_index_templates(ls_colony *context, ls_colony_member *CM, ls_web *W,
	text_stream *range, ls_pattern *pattern, pathname *into, weave_reporting *R) {
	if (!(Bibliographic__data_exists(W, TL_IS_4325)))
		Bibliographic__set_datum(W, TL_IS_4326, TL_IS_4327);
	filename *INF = Patterns__find_template(W, pattern, TL_IS_4328);
	if (INF) {
		pathname *H = WeavingDetails__get_redirect_weaves_to(W);
		if ((H == NULL) && (W->single_file == FALSE)) H = WebStructure__woven_folder(W, 4);
		filename *Contents = Filenames__in(H, (CM)?(CM->home_leaf):TL_IS_4329);
		text_stream TO_struct; text_stream *OUT = &TO_struct;
		if (STREAM_OPEN_TO_FILE(OUT, Contents, ISO_ENC) == FALSE)
			Errors__fatal_with_file("unable to write contents file", Contents);
		if (WeavingDetails__get_as_ebook(W))
			Epub__note_page(WeavingDetails__get_as_ebook(W), Contents, TL_IS_4330, TL_IS_4331);
		Swarm__report_woven_file(R, Contents, NULL);

		wcl_declaration *nav;
		linked_list *crumbs;
		if (CM) {
			nav = CM->navigation;
			crumbs = CM->breadcrumb_tail;
		} else {
			nav = NULL;
			crumbs = NEW_LINKED_LIST(breadcrumb_request);
		}

		Collater__collate(OUT, W, range, INF, NULL, pattern, nav, crumbs, NULL, Contents, context, R);
		STREAM_CLOSE(OUT);
	}
}

#line 49 "inweb/literate-module/Chapter 5/Patterns.w"
ls_pattern *Patterns__find(wcl_declaration *D, text_stream *name) {
	wcl_declaration *R = WCL__resolve_resource(D, PATTERN_WCLTYPE, name);
	if (R == NULL) {
		WRITE_TO(STDOUT, "\n");
		Errors__fatal_with_text("could not find weave pattern '%S'", name);
	}
	return RETRIEVE_POINTER_ls_pattern(R->object_declared);
}

#line 58 "inweb/literate-module/Chapter 5/Patterns.w"
void Patterns__impose(ls_web *W, ls_pattern *wp) {
	ls_pattern *basis = Patterns__basis(W->declaration, wp);
	if (basis) Patterns__impose(W, basis);
}

#line 66 "inweb/literate-module/Chapter 5/Patterns.w"
wcl_declaration *Patterns__parse_directory(pathname *P) {
	wcl_declaration *M = WCL__new(MISCELLANY_WCLTYPE);
	M->associated_path = P;
	linked_list *L = Directories__listing(P);
	text_stream *leafname;
	LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(leafname))) {
			TEMPORARY_TEXT(name)
			WRITE_TO(name, "%S", leafname);
			Str__delete_last_character(name);
			pathname *Q = Pathnames__down(P, name);
			TEMPORARY_TEXT(inner)
			WRITE_TO(inner, "%S", leafname);
			Str__delete_last_character(inner);
			WRITE_TO(inner, ".inweb");
			filename *pattern_file = Filenames__in(Q, inner);
			if (TextFiles__exists(pattern_file) == FALSE) {
				filename *pattern_file = Filenames__in(Q, TL_IS_4332);
				if (TextFiles__exists(pattern_file) == FALSE) {
					pattern_file = Filenames__in(Q, TL_IS_4333);
					if (TextFiles__exists(pattern_file))
						WRITE_TO(STDERR,
							"Warning: pattern at %p out of date: still has a pattern.txt file\n", Q);
					continue;
				}
			}
			wcl_declaration *D = WCL__read_just_one(pattern_file, PATTERN_WCLTYPE);
			if (D) WCL__place_within(D, M);
			DISCARD_TEXT(name)
		}
	}
	return M;
}

#line 103 "inweb/literate-module/Chapter 5/Patterns.w"
void Patterns__parse_declaration(wcl_declaration *D) {
	ls_pattern *wp = CREATE(ls_pattern);
	
{
#line 110 "inweb/literate-module/Chapter 5/Patterns.w"
	wp->declaration = D;
	wp->pattern_format = NULL;
	wp->pattern_name = NULL;
	wp->pattern_location = NULL;
	wp->plugins = NEW_LINKED_LIST(weave_plugin);
	wp->colour_schemes = NEW_LINKED_LIST(colour_scheme);
	wp->based_on_name = NULL;
	wp->asset_rules = Assets__new_asset_rules_list();
	wp->footnotes_plugin = NULL;
	wp->mathematics_plugin = NULL;
	wp->default_range = NULL;
	wp->initial_extension = NULL;
	wp->post_commands = NEW_LINKED_LIST(text_stream);
	wp->blocked_templates = NEW_LINKED_LIST(text_stream);
	wp->assets_mode = FALSE;
	wp->commands_mode = FALSE;
	wp->pending = NULL;
	wp->pending_command = NULL;
	wp->pending_lines = 0;

}
#line 105 "inweb/literate-module/Chapter 5/Patterns.w"
;
	
{
#line 131 "inweb/literate-module/Chapter 5/Patterns.w"
	text_file_position tfp = D->body_position;
	text_stream *L;
	LOOP_OVER_LINKED_LIST(L, text_stream, D->declaration_lines) {
		TEMPORARY_TEXT(line)
		Str__copy(line, L);
		Patterns__scan_pattern_line(line, &tfp, (void *) wp);
		DISCARD_TEXT(line);
		tfp.line_count++;
	}
	if (wp->assets_mode) WCL__error(D, &(D->declaration_position),
		TL_IS_4334);
	if (wp->commands_mode) WCL__error(D, &(D->declaration_position),
		TL_IS_4335);
	D->object_declared = STORE_POINTER_ls_pattern(wp);
	wp->pattern_location = Filenames__up(D->associated_file);
	wp->pattern_name = Str__duplicate(D->name);
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%S", Pathnames__directory_name(wp->pattern_location));
	if (Str__ne_insensitive(name, wp->pattern_name)) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "pattern has two different names, '%S' and '%S'",
			name, wp->pattern_name);
		WCL__error(D, &(D->declaration_position), msg);
		DISCARD_TEXT(msg)
	}
	DISCARD_TEXT(name)

}
#line 106 "inweb/literate-module/Chapter 5/Patterns.w"
;
}

#line 159 "inweb/literate-module/Chapter 5/Patterns.w"
int Patterns__html_based(wcl_declaration *D, ls_pattern *wp) {
	while (wp) {
		if (Str__eq_insensitive(wp->pattern_name, TL_IS_4336)) return TRUE;
		wp = Patterns__basis(D, wp);
	}
	return FALSE;
}

#line 167 "inweb/literate-module/Chapter 5/Patterns.w"
void Patterns__resolve_declaration(wcl_declaration *D) {
}

#line 170 "inweb/literate-module/Chapter 5/Patterns.w"
weave_format *Patterns__get_format(ls_web *W, ls_pattern *wp) {
	if (wp == NULL) return NULL;
	if (wp->pattern_format == NULL) {
		ls_pattern *basis = Patterns__basis(W->declaration, wp);
		if (basis) return Patterns__get_format(W, basis);
	}
	return wp->pattern_format;
}

#line 179 "inweb/literate-module/Chapter 5/Patterns.w"
text_stream *Patterns__get_default_range(ls_web *W, ls_pattern *wp) {
	if (wp == NULL) return TL_IS_4337;
	if (Str__len(wp->default_range) == 0) {
		ls_pattern *basis = Patterns__basis(W->declaration, wp);
		if (basis) return Patterns__get_default_range(W, basis);
		return TL_IS_4338;
	}
	return wp->default_range;
}

#line 189 "inweb/literate-module/Chapter 5/Patterns.w"
text_stream *Patterns__get_mathematics_plugin(ls_web *W, ls_pattern *wp) {
	if (wp == NULL) return NULL;
	if (Str__len(wp->mathematics_plugin) == 0) {
		ls_pattern *basis = Patterns__basis(W->declaration, wp);
		if (basis) return Patterns__get_mathematics_plugin(W, basis);
	}
	return wp->mathematics_plugin;
}

#line 198 "inweb/literate-module/Chapter 5/Patterns.w"
text_stream *Patterns__get_footnotes_plugin(ls_web *W, ls_pattern *wp) {
	if (wp == NULL) return NULL;
	if (Str__len(wp->footnotes_plugin) == 0) {
		ls_pattern *basis = Patterns__basis(W->declaration, wp);
		if (basis) return Patterns__get_footnotes_plugin(W, basis);
	}
	return wp->footnotes_plugin;
}

#line 207 "inweb/literate-module/Chapter 5/Patterns.w"
ls_pattern *Patterns__basis(wcl_declaration *D, ls_pattern *wp) {
	if ((wp) && (Str__len(wp->based_on_name) > 0))
		return Patterns__find(D, wp->based_on_name);
	return NULL;
}

#line 218 "inweb/literate-module/Chapter 5/Patterns.w"
void Patterns__scan_pattern_line(text_stream *line, text_file_position *tfp, void *X) {
	ls_pattern *wp = (ls_pattern *) X;

	Str__trim_white_space(line); 
	if (Str__len(line) == 0) return; 

	match_results mr = Regexp__create_mr();
	if (wp->pending_command) {
		if (Str__eq_insensitive(line, TL_IS_4339)) {
			Assets__add_asset_rule(wp->asset_rules, wp->pending, wp->pending_command, tfp);
			wp->pending_command = NULL;
		} else {
			if (wp->pending_lines++ > 0) WRITE_TO(wp->pending_command, "\n");
			WRITE_TO(wp->pending_command, "%S", line);
		}
	} else if (wp->assets_mode) {
		if (Str__eq_insensitive(line, TL_IS_4340)) {
			wp->assets_mode = FALSE;
		} else {
			match_results mr2 = Regexp__create_mr();
			if (Regexp__match(&mr2, line, U"(%c+) (.%C+?) files")) {
				Assets__add_asset_rule(wp->asset_rules, mr2.exp[1], mr2.exp[0], tfp);
			} else if (Regexp__match(&mr2, line, U"for each (.%C+?) file (%c+) {")) {
				wp->pending = Str__duplicate(mr2.exp[0]);
				wp->pending_command = Str__new();
				if (Str__eq_insensitive(mr2.exp[1], TL_IS_4341))
					WRITE_TO(wp->pending_command, "prefix = ");
				if (Str__eq_insensitive(mr2.exp[1], TL_IS_4342))
					WRITE_TO(wp->pending_command, "suffix = ");
				if (Str__eq_insensitive(mr2.exp[1], TL_IS_4343))
					WRITE_TO(wp->pending_command, "prefix = ");
				if (Str__len(wp->pending_command) == 0)
					Errors__in_text_file("action must be 'prefix', 'suffix' or 'embed'", tfp);
				wp->pending_lines = 0;
			} else {
				Errors__in_text_file("line in assets block not recognised", tfp);
			}
			Regexp__dispose_of(&mr2);
		}
	} else if (wp->commands_mode) {
		if (Str__eq_insensitive(line, TL_IS_4344)) {
			wp->commands_mode = FALSE;
		} else {
			ADD_TO_LINKED_LIST(Str__duplicate(line), text_stream, wp->post_commands);
		}
	} else {
		if (Str__eq_insensitive(line, TL_IS_4345)) {
			wp->assets_mode = TRUE;
		} else if (Str__eq_insensitive(line, TL_IS_4346)) {
			wp->commands_mode = TRUE;
		} else if (Regexp__match(&mr, line, U"(%c+) *: *(%c+?)")) {
			text_stream *key = mr.exp[0], *value = Str__duplicate(mr.exp[1]);
			if (Str__eq_insensitive(key, TL_IS_4347)) {
				wp->based_on_name = Str__duplicate(value);
			} else if (Str__eq_insensitive(key, TL_IS_4348)) {
				text_stream *name = Patterns__plugin_name(value, tfp);
				if (Str__len(name) > 0) {
					weave_plugin *plugin = Assets__new(name);
					ADD_TO_LINKED_LIST(plugin, weave_plugin, wp->plugins);
				}
			} else if (Str__eq_insensitive(key, TL_IS_4349)) {
				wp->pattern_format = WeavingFormats__find_by_name(value);
			} else if (Str__eq_insensitive(key, TL_IS_4350)) {
				wp->default_range = Str__duplicate(value);
			} else if (Str__eq_insensitive(key, TL_IS_4351)) {
				wp->initial_extension = Str__duplicate(value);
			} else if (Str__eq_insensitive(key, TL_IS_4352)) {
				wp->mathematics_plugin = Patterns__plugin_name(value, tfp);
			} else if (Str__eq_insensitive(key, TL_IS_4353)) {
				wp->footnotes_plugin = Patterns__plugin_name(value, tfp);
			} else if (Str__eq_insensitive(key, TL_IS_4354)) {
				ADD_TO_LINKED_LIST(Str__duplicate(value), text_stream, wp->blocked_templates);
			} else {
				Errors__in_text_file("unrecognised pattern command", tfp);
			}
		} else {
			Errors__in_text_file("unrecognised pattern command", tfp);
		}
	}
	Regexp__dispose_of(&mr);
}

#line 301 "inweb/literate-module/Chapter 5/Patterns.w"
int Patterns__yes_or_no(text_stream *arg, text_file_position *tfp) {
	if (Str__eq(arg, TL_IS_4355)) return TRUE;
	if (Str__eq(arg, TL_IS_4356)) return FALSE;
	Errors__in_text_file("setting must be 'yes' or 'no'", tfp);
	return FALSE;
}

#line 308 "inweb/literate-module/Chapter 5/Patterns.w"
text_stream *Patterns__plugin_name(text_stream *arg, text_file_position *tfp) {
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, arg, U"(%i+)")) {
		if (Str__eq_insensitive(arg, TL_IS_4357)) return NULL;
	} else {
		Errors__in_text_file("plugin names must be single alphanumeric words", tfp);
		arg = NULL;
	}
	Regexp__dispose_of(&mr);
	return Str__duplicate(arg);
}

#line 325 "inweb/literate-module/Chapter 5/Patterns.w"
void Patterns__post_process(ls_pattern *pattern, weave_order *wv) {
	text_stream *T;
	LOOP_OVER_LINKED_LIST(T, text_stream, pattern->post_commands) {
		filename *last_F = NULL;
		TEMPORARY_TEXT(cmd)
		for (int i=0; i<Str__len(T); i++) {
			if (Str__includes_at(T, i, TL_IS_4358)) {
				Shell__quote_path(cmd, Filenames__up(wv->weave_to));
				i += 8;
			} else if (Str__includes_at(T, i, TL_IS_4359)) {
				filename *W = wv->weave_to;
				i += 5;
				if (Str__get_at(T, i) == '.') {
					i++;
					TEMPORARY_TEXT(ext)
					while (Characters__isalpha(Str__get_at(T, i)))
						PUT_TO(ext,Str__get_at(T, i++));
					W = Filenames__set_extension(W, ext);
					DISCARD_TEXT(ext)
				}
				Shell__quote_file(cmd, W);
				last_F = W;
				i--;
			} else PUT_TO(cmd, Str__get_at(T, i));
		}
		if ((Str__includes_at(cmd, 0, TL_IS_4360)) && (last_F)) {
			TeXUtilities__scan_TeX_log(wv, last_F);
		} else {
			Str__trim_white_space(cmd);
			if (wv->reportage) PRINT("(%S)\n", cmd);
			int rv = Shell__run(cmd);
			if (rv != 0) WRITE_TO(STDERR, "warning: post-processing command failed\n");
		}
		DISCARD_TEXT(cmd)
	}
}

#line 370 "inweb/literate-module/Chapter 5/Patterns.w"
filename *Patterns__find_template(ls_web *W, ls_pattern *pattern, text_stream *leafname) {
	for (ls_pattern *wp = pattern; wp; wp = Patterns__basis(W->declaration, wp)) {
		text_stream *T;
		LOOP_OVER_LINKED_LIST(T, text_stream, pattern->blocked_templates)
			if (Str__eq_insensitive(T, leafname))
				return NULL;
		filename *F = Filenames__in(wp->pattern_location, leafname);
		if (TextFiles__exists(F)) return F;
	}
	return NULL;
}

#line 385 "inweb/literate-module/Chapter 5/Patterns.w"
filename *Patterns__find_file_in_subdirectory(ls_web *W, ls_pattern *pattern,
	text_stream *dirname, text_stream *leafname) {
	for (ls_pattern *wp = pattern; wp; wp = Patterns__basis(W->declaration, wp)) {
		pathname *P = Pathnames__down(wp->pattern_location, dirname);
		filename *F = Filenames__in(P, leafname);
		if (TextFiles__exists(F)) return F;
	}
	return NULL;
}

#line 396 "inweb/literate-module/Chapter 5/Patterns.w"
void Patterns__include_plugins(OUTPUT_STREAM, ls_web *W, ls_pattern *pattern,
	filename *from, weave_reporting *R, ls_colony *context) {
	for (ls_pattern *p = pattern; p; p = Patterns__basis(W->declaration, p)) {
		weave_plugin *wp;
		LOOP_OVER_LINKED_LIST(wp, weave_plugin, p->plugins)
			Assets__include_plugin(OUT, W, wp, pattern, from, R, context);
		colour_scheme *cs;
		LOOP_OVER_LINKED_LIST(cs, colour_scheme, p->colour_schemes)
			Assets__include_colour_scheme(OUT, W, cs, pattern, from, R, context);
	}
}

#line 18 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
weave_plugin *Assets__new(text_stream *name) {
	weave_plugin *wp;
	LOOP_OVER(wp, weave_plugin)
		if (Str__eq_insensitive(wp->plugin_name, name))
			return wp;
	wp = CREATE(weave_plugin);
	wp->plugin_name = Str__duplicate(name);
	wp->last_included_in_round = 0;
	return wp;
}

#line 41 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
colour_scheme *Assets__find_colour_scheme(ls_web *W, ls_pattern *pattern,
	text_stream *name, text_stream *pre) {
	colour_scheme *cs;
	LOOP_OVER(cs, colour_scheme)
		if (Str__eq_insensitive(cs->scheme_name, name))
			return cs;
	TEMPORARY_TEXT(css)
	WRITE_TO(css, "%S.css", name);
	filename *F = Patterns__find_file_in_subdirectory(W, pattern, TL_IS_4361, css);
	if (F == NULL) F = Patterns__find_file_in_subdirectory(W, pattern, TL_IS_4362, css);
	DISCARD_TEXT(css)
	if (F == NULL) return NULL;
	cs = CREATE(colour_scheme);
	cs->scheme_name = Str__duplicate(name);
	cs->at = F;
	cs->prefix = Str__duplicate(pre);
	cs->last_included_in_round = 0;
	if (Str__len(pre) > 0) WRITE_TO(cs->prefix, "-");
	return cs;
}

#line 68 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
int current_inclusion_round = 0;
void Assets__include_relevant_plugins(text_stream *OUT, ls_pattern *pattern,
	ls_web *W, weave_order *wv, filename *from, ls_colony *context, weave_reporting *R) {
	current_inclusion_round++;
	STREAM_INDENT(STDOUT);
	Patterns__include_plugins(OUT, W, pattern, from,
		R, (wv)?(wv->weave_colony):context);
	if (wv) Swarm__include_plugins(OUT, W, wv, from);
	STREAM_OUTDENT(STDOUT);
}

#line 93 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
void Assets__include_plugin(OUTPUT_STREAM, ls_web *W, weave_plugin *wp,
	ls_pattern *pattern, filename *from, weave_reporting *R, ls_colony *context) {
	if (wp->last_included_in_round == current_inclusion_round) return;
	wp->last_included_in_round = current_inclusion_round;
	Swarm__report_plugin(R, wp);
	int finds = 0;
	dictionary *leaves_gathered = Dictionaries__new(128, TRUE);
	for (ls_pattern *p = pattern; p; p = Patterns__basis(W->declaration, p)) {
		pathname *P = Pathnames__down(p->pattern_location, wp->plugin_name);
		linked_list *L = Directories__listing(P);
		text_stream *leafname;
		LOOP_OVER_LINKED_LIST(leafname, text_stream, L) {
			if ((Platform__is_folder_separator(Str__get_last_char(leafname)) == FALSE) &&
				(Str__get_first_char(leafname) != '.')) {
				if (Dictionaries__find(leaves_gathered, leafname) == NULL) {
					WRITE_TO(Dictionaries__create_text(leaves_gathered, leafname), "y");
					filename *F = Filenames__in(P, leafname);
					Assets__include_asset(OUT, NULL, W, F, NULL, pattern, from, R, context);
					finds++;
				}
			}
		}
	}
	if (finds == 0) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "The plugin '%S' is not supported", wp->plugin_name);
		WebErrors__issue_at(err, NULL);
	}
}

#line 130 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
void Assets__include_colour_scheme(OUTPUT_STREAM, ls_web *W, colour_scheme *cs,
	ls_pattern *pattern, filename *from, weave_reporting *R, ls_colony *context) {
	if (cs->last_included_in_round == current_inclusion_round) return;
	cs->last_included_in_round = current_inclusion_round;
	Swarm__report_colour_scheme(R, cs);
	TEMPORARY_TEXT(css)
	WRITE_TO(css, "%S.css", cs->scheme_name);
	filename *F = Patterns__find_file_in_subdirectory(W, pattern, TL_IS_4363, css);
	if (F == NULL) F = Patterns__find_file_in_subdirectory(W, pattern, TL_IS_4364, css);
	if (F == NULL) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "No CSS file for the colour scheme '%S' can be found",
			cs->scheme_name);
		WebErrors__issue_at(err, NULL);
		DISCARD_TEXT(err)
	} else {
		Assets__include_asset(OUT, NULL, W, F, cs->prefix, pattern, from, R, context);
	}
	DISCARD_TEXT(css)
}

#line 178 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
linked_list *Assets__new_asset_rules_list(void) {
	linked_list *L = NEW_LINKED_LIST(asset_rule);
	Assets__add_asset_rule(L, TL_IS_4365, TL_IS_4366, NULL);
	return L;
}

#line 188 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
void Assets__add_asset_rule(linked_list *L, text_stream *ext, text_stream *line,
	text_file_position *tfp) {
	asset_rule *R = Assets__new_rule(L, ext, line, tfp);
	ADD_TO_LINKED_LIST(R, asset_rule, L);
}

#line 194 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
asset_rule *Assets__new_rule(linked_list *L, text_stream *ext, text_stream *line,
	text_file_position *tfp) {
	asset_rule *R;
	if (L)
		LOOP_OVER_LINKED_LIST(R, asset_rule, L)
			if (Str__eq_insensitive(R->applies_to, ext)) {
				
{
#line 217 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	text_stream *cmd = line;
	text_stream *detail = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"(%c+?) *= *(%c*)")) {
		cmd = mr.exp[0];
		detail = mr.exp[1];
	}
	if (Str__eq(cmd, TL_IS_4367)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 225 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = COPY_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4368)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 227 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = PRIVATE_COPY_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4369)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 229 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = EMBED_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4370)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 231 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = COLLATE_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4371)) {
		R->pre = Str__duplicate(detail);
	} else if (Str__eq(cmd, TL_IS_4372)) {
		R->post = Str__duplicate(detail);
	} else if (Str__eq(cmd, TL_IS_4373)) {
		R->transform_names = TRUE;
	} else {
		Errors__in_text_file("no such asset command", tfp);
		WRITE_TO(STDERR, "command: %S\n", cmd);
	}
	Regexp__dispose_of(&mr);

}
#line 200 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
;
				return R;
			}
	R = CREATE(asset_rule);
	R->applies_to = Str__duplicate(ext);
	
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 205 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
;
 	
{
#line 217 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	text_stream *cmd = line;
	text_stream *detail = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"(%c+?) *= *(%c*)")) {
		cmd = mr.exp[0];
		detail = mr.exp[1];
	}
	if (Str__eq(cmd, TL_IS_4367)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 225 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = COPY_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4368)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 227 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = PRIVATE_COPY_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4369)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 229 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = EMBED_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4370)) {
		
{
#line 211 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	R->method = COPY_ASSET_METHOD;
 	R->pre = Str__new();
 	R->post = Str__new();
 	R->transform_names = FALSE;

}
#line 231 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; R->method = COLLATE_ASSET_METHOD;
	} else if (Str__eq(cmd, TL_IS_4371)) {
		R->pre = Str__duplicate(detail);
	} else if (Str__eq(cmd, TL_IS_4372)) {
		R->post = Str__duplicate(detail);
	} else if (Str__eq(cmd, TL_IS_4373)) {
		R->transform_names = TRUE;
	} else {
		Errors__in_text_file("no such asset command", tfp);
		WRITE_TO(STDERR, "command: %S\n", cmd);
	}
	Regexp__dispose_of(&mr);

}
#line 206 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
;
 	return R;
}

#line 249 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
asset_rule *Assets__applicable_rule(wcl_declaration *D, ls_pattern *pattern, filename *F) {
	TEMPORARY_TEXT(ext)
	Filenames__write_extension(ext, F);
	for (ls_pattern *p = pattern; p; p = Patterns__basis(D, p)) {
		asset_rule *R;
		LOOP_OVER_LINKED_LIST(R, asset_rule, p->asset_rules)
			if (Str__eq_insensitive(R->applies_to, ext))
				return R;
	}
	asset_rule *R;
	LOOP_OVER_LINKED_LIST(R, asset_rule, pattern->asset_rules)
		if (Str__eq_insensitive(R->applies_to, TL_IS_4374))
			return R;
	internal_error("no default asset rule");
	return NULL;
}

#line 271 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
pathname *Assets__include_asset(OUTPUT_STREAM, asset_rule *R, ls_web *W, filename *F,
	text_stream *trans, ls_pattern *pattern, filename *from, weave_reporting *WR, ls_colony *context) {
	if (R == NULL) R = Assets__applicable_rule(W->declaration, pattern, F);
	TEMPORARY_TEXT(url)
	pathname *AP = Colonies__assets_path(context, W);
	if (AP) Pathnames__relative_URL(url, Filenames__up(from), AP);
	WRITE_TO(url, "%S", Filenames__get_leafname(F));
	if (R->transform_names == FALSE) trans = NULL;
	pathname *result = NULL;
	if (Str__len(R->pre) > 0) 
{
#line 293 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	for (int i=0; i<Str__len(R->pre); i++) {
		if (Str__includes_at(R->pre, i, TL_IS_4375)) {
			WRITE("%S", url);
			i += 2;
		} else PUT(Str__get_at(R->pre, i));
	}
	WRITE("\n");

}
#line 280 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
;
	switch (R->method) {
		case EMBED_ASSET_METHOD: 
{
#line 302 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	Swarm__report_embedding(WR, F);
	Assets__transform(OUT, F, trans);

}
#line 282 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; break;
		case COPY_ASSET_METHOD: 
{
#line 306 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	pathname *H = WeavingDetails__get_redirect_weaves_to(W);
	if ((H == NULL) && (W->single_file == FALSE)) H = WebStructure__woven_folder(W, 1);
	if ((AP) && (R->method != PRIVATE_COPY_ASSET_METHOD)) H = AP;
	int creating = FALSE;
	if ((H) && (Directories__exists(H) == FALSE)) {
		Errors__fatal_with_path("directory to copy assets into does not exist", H);
	}
	if (Swarm__report_copy(WR, F, H, creating) == TRUE) {
		if (Str__len(trans) > 0) {
			text_stream css_S;
			filename *G = Filenames__in(H, Filenames__get_leafname(F));
			if (STREAM_OPEN_TO_FILE(&css_S, G, ISO_ENC) == FALSE)
				Errors__fatal_with_file("unable to write tangled file", F);
			Assets__transform(&css_S, F, trans);
			STREAM_CLOSE(&css_S);
		} else {
			Shell__copy(F, H, "");
			result = H;
		}
	}
	if (WeavingDetails__get_as_ebook(W)) {
		filename *rel = Filenames__in(NULL, Filenames__get_leafname(F));
		Epub__note_image(WeavingDetails__get_as_ebook(W), rel);
	}

}
#line 283 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; break;
		case PRIVATE_COPY_ASSET_METHOD: 
{
#line 306 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	pathname *H = WeavingDetails__get_redirect_weaves_to(W);
	if ((H == NULL) && (W->single_file == FALSE)) H = WebStructure__woven_folder(W, 1);
	if ((AP) && (R->method != PRIVATE_COPY_ASSET_METHOD)) H = AP;
	int creating = FALSE;
	if ((H) && (Directories__exists(H) == FALSE)) {
		Errors__fatal_with_path("directory to copy assets into does not exist", H);
	}
	if (Swarm__report_copy(WR, F, H, creating) == TRUE) {
		if (Str__len(trans) > 0) {
			text_stream css_S;
			filename *G = Filenames__in(H, Filenames__get_leafname(F));
			if (STREAM_OPEN_TO_FILE(&css_S, G, ISO_ENC) == FALSE)
				Errors__fatal_with_file("unable to write tangled file", F);
			Assets__transform(&css_S, F, trans);
			STREAM_CLOSE(&css_S);
		} else {
			Shell__copy(F, H, "");
			result = H;
		}
	}
	if (WeavingDetails__get_as_ebook(W)) {
		filename *rel = Filenames__in(NULL, Filenames__get_leafname(F));
		Epub__note_image(WeavingDetails__get_as_ebook(W), rel);
	}

}
#line 284 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; break;
		case COLLATE_ASSET_METHOD: 
{
#line 332 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	Swarm__report_collation(WR, F);
	Collater__for_web_and_pattern(OUT, W, pattern, F, from, context, WR);

}
#line 285 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
; break;
	}
	if (Str__len(R->post) > 0) 
{
#line 336 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
	for (int i=0; i<Str__len(R->post); i++) {
		if (Str__includes_at(R->post, i, TL_IS_4376)) {
			WRITE("%S", url);
			i += 2;
		} else PUT(Str__get_at(R->post, i));
	}
	WRITE("\n");

}
#line 287 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
;
	DISCARD_TEXT(url)
	return result;
}

#line 355 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
void Assets__transform(text_stream *OUT, filename *F, text_stream *trans) {
	css_file_transformation cft;
	cft.OUT = OUT;
	cft.trans = trans;
	TextFiles__read(F, FALSE, "can't open file", TRUE,
		Assets__transformer, NULL, (void *) &cft);
}

#line 363 "inweb/literate-module/Chapter 5/Assets, Plugins and Colour Schemes.w"
void Assets__transformer(text_stream *line, text_file_position *tfp, void *X) {
	css_file_transformation *cft = (css_file_transformation *) X;
	text_stream *OUT = cft->OUT;
	match_results mr = Regexp__create_mr();
	TEMPORARY_TEXT(spanned)
	while (Regexp__match(&mr, line, U"(%c*?span.)(%i+)(%c*?)")) {
		WRITE_TO(spanned, "%S%S%S", mr.exp[0], cft->trans, mr.exp[1]);
		Str__clear(line); Str__copy(line, mr.exp[2]);
	}
	WRITE_TO(spanned, "%S\n", line);
	while (Regexp__match(&mr, spanned, U"(%c*?pre.)(%i+)(%c*?)")) {
		WRITE("%S%S%S", mr.exp[0], cft->trans, mr.exp[1]);
		Str__clear(spanned); Str__copy(spanned, mr.exp[2]);
	}
	WRITE("%S", spanned);
	DISCARD_TEXT(spanned)
	Regexp__dispose_of(&mr);
}

#line 19 "inweb/literate-module/Chapter 5/The Collater.w"
void Collater__for_web_and_pattern(text_stream *OUT, ls_web *W,
	ls_pattern *pattern, filename *F, filename *into, ls_colony *context,
	weave_reporting *R) {
	Collater__collate(OUT, W, TL_IS_4377, F, NULL, pattern, NULL, NULL, NULL, into, context, R);
}

#line 25 "inweb/literate-module/Chapter 5/The Collater.w"
void Collater__for_order(text_stream *OUT, weave_order *wv,
	filename *F, filename *into, ls_colony *context, weave_reporting *R) {
	Collater__collate(OUT, wv->weave_web, wv->weave_range, F, NULL, wv->pattern,
		wv->navigation, wv->breadcrumbs, wv, into, context, R);
}

#line 31 "inweb/literate-module/Chapter 5/The Collater.w"
void Collater__collate(text_stream *OUT, ls_web *W, text_stream *range,
	filename *template_filename, wcl_declaration *template_wcl,
	ls_pattern *pattern, wcl_declaration *nav_file,
	linked_list *crumbs, weave_order *wv, filename *into, ls_colony *context,
	weave_reporting *R) {
	collater_state actual_ies =
		Collater__initial_state(W, range, template_filename, template_wcl, pattern,
			nav_file, crumbs, wv, into, context, R);
	collater_state *ies = &actual_ies;
	Collater__process(OUT, ies);
}

#line 78 "inweb/literate-module/Chapter 5/The Collater.w"
collater_state Collater__initial_state(ls_web *W, text_stream *range,
	filename *template_filename, wcl_declaration *template_wcl,
	ls_pattern *pattern, wcl_declaration *nav_file,
	linked_list *crumbs, weave_order *wv, filename *into, ls_colony *context,
	weave_reporting *R) {
	collater_state cls;
	cls.no_tlines = 0;
	cls.restrict_to_range = Str__duplicate(range);
	cls.sp = 0;
	cls.inside_navigation_submenu = FALSE;
	cls.for_web = W;
	cls.nav_pattern = pattern;
	cls.nav_file = nav_file;
	cls.crumbs = crumbs;
	cls.errors_at = template_filename;
	cls.wv = wv;
	cls.into_file = into;
	cls.modules = NEW_LINKED_LIST(ls_module);
	cls.context = context;
	cls.reportage = R;
	if ((context == NULL) && (wv)) cls.context = wv->weave_colony;
	if (W) {
		int c = LinkedLists__len(W->main_module->dependencies);
		if (c > 0) 
{
#line 109 "inweb/literate-module/Chapter 5/The Collater.w"
	ls_module **module_array =
		Memory__calloc(c, sizeof(ls_module *), ARRAY_SORTING_MREASON);
	ls_module *M; int d=0;
	LOOP_OVER_LINKED_LIST(M, ls_module, W->main_module->dependencies)
		module_array[d++] = M;
	Collater__sort_web(W);
	qsort(module_array, (size_t) c, sizeof(ls_module *), Collater__sort_comparison);
	for (int d=0; d<c; d++) ADD_TO_LINKED_LIST(module_array[d], ls_module, cls.modules);
	Memory__I7_free(module_array, ARRAY_SORTING_MREASON, c*((int) sizeof(ls_module *)));

}
#line 101 "inweb/literate-module/Chapter 5/The Collater.w"
;
	}
	if (template_wcl) 
{
#line 120 "inweb/literate-module/Chapter 5/The Collater.w"
	text_stream *line;
	LOOP_OVER_LINKED_LIST(line, text_stream, template_wcl->declaration_lines)
		if (cls.no_tlines < MAX_TEMPLATE_LINES)
			cls.tlines[cls.no_tlines++] = Str__duplicate(line);
	if (cls.no_tlines >= MAX_TEMPLATE_LINES)
		PRINT("Warning: template in declaration truncated after %d line(s)\n",
			cls.no_tlines);

}
#line 103 "inweb/literate-module/Chapter 5/The Collater.w"

	else 
{
#line 129 "inweb/literate-module/Chapter 5/The Collater.w"
	TextFiles__read(template_filename, FALSE,
		"can't find contents template", TRUE, Collater__temp_line, NULL, &cls);
	if (TRACE_COLLATER_EXECUTION)
		PRINT("Read template <%f>: %d line(s)\n", template_filename, cls.no_tlines);
	if (cls.no_tlines >= MAX_TEMPLATE_LINES)
		PRINT("Warning: template <%f> truncated after %d line(s)\n",
			template_filename, cls.no_tlines);

}
#line 104 "inweb/literate-module/Chapter 5/The Collater.w"
;
	return cls;
}

#line 138 "inweb/literate-module/Chapter 5/The Collater.w"
void Collater__temp_line(text_stream *line, text_file_position *tfp, void *v_ies) {
	collater_state *cls = (collater_state *) v_ies;
	if (cls->no_tlines < MAX_TEMPLATE_LINES)
		cls->tlines[cls->no_tlines++] = Str__duplicate(line);
}

#line 147 "inweb/literate-module/Chapter 5/The Collater.w"
void Collater__process(text_stream *OUT, collater_state *cls) {
	int lpos = 0; 
	while (lpos < cls->no_tlines) {
		match_results mr = Regexp__create_mr();
		TEMPORARY_TEXT(tl)
		Str__copy(tl, cls->tlines[lpos++]); 
		
{
#line 164 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Regexp__match(&mr, tl, U"(%c*?) ")) Str__copy(tl, mr.exp[0]); 
	if (TRACE_COLLATER_EXECUTION)
		
{
#line 186 "inweb/literate-module/Chapter 5/The Collater.w"
	PRINT("%04d: %S\nStack:", lpos-1, tl);
	for (int j=0; j<cls->sp; j++) {
		if (cls->repeat_stack_level[j] == CHAPTER_LEVEL)
			PRINT(" %d: %S/%S",
				j, ((ls_chapter *)
					CONTENT_IN_ITEM(cls->repeat_stack_variable[j], ls_chapter))->ch_range,
				((ls_chapter *)
					CONTENT_IN_ITEM(cls->repeat_stack_threshold[j], ls_chapter))->ch_range);
		else if (cls->repeat_stack_level[j] == SECTION_LEVEL)
			PRINT(" %d: %S/%S",
				j, WebRanges__of(((ls_section *)
					CONTENT_IN_ITEM(cls->repeat_stack_variable[j], ls_section))),
				WebRanges__of(((ls_section *)
					CONTENT_IN_ITEM(cls->repeat_stack_threshold[j], ls_section))));
	}
	PRINT("\n");

}
#line 166 "inweb/literate-module/Chapter 5/The Collater.w"
;
	if ((Regexp__match(&mr, tl, U"%[%[(%c+)%]%]")) ||
		(Regexp__match(&mr, tl, U" %[%[(%c+)%]%]"))) {
		TEMPORARY_TEXT(command)
		Str__copy(command, mr.exp[0]);
		
{
#line 208 "inweb/literate-module/Chapter 5/The Collater.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, command, U"Select (%c*)")) {
		ls_chapter *C;
		ls_section *S;
		LOOP_OVER_LINKED_LIST(C, ls_chapter, cls->for_web->chapters)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (Str__eq(WebRanges__of(S), mr.exp[0])) {
					Collater__start_CI_loop(cls, SECTION_LEVEL, S_item, S_item, lpos);
					Regexp__dispose_of(&mr);
					goto CYCLE;
				}
		LOOP_OVER_LINKED_LIST(C, ls_chapter, cls->for_web->chapters)
			if (Str__eq(C->ch_range, mr.exp[0])) {
				Collater__start_CI_loop(cls, CHAPTER_LEVEL, C_item, C_item, lpos);
				Regexp__dispose_of(&mr);
				goto CYCLE;
			}
		Errors__at_position("don't recognise the chapter or section abbreviation range",
			cls->errors_at, lpos);
		Regexp__dispose_of(&mr);
		goto CYCLE;
	}

}
#line 171 "inweb/literate-module/Chapter 5/The Collater.w"
;
		
{
#line 234 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Regexp__match(&mr, command, U"If (%c*)")) {
		text_stream *condition = mr.exp[0];
		int level = IF_FALSE_LEVEL;
		if (Str__eq(condition, TL_IS_4378)) {
			if (cls->for_web->chaptered) level = IF_TRUE_LEVEL;
		} else if (Str__eq(condition, TL_IS_4379)) {
			if (LinkedLists__len(cls->modules) > 0)
				level = IF_TRUE_LEVEL;
		} else if (Str__eq(condition, TL_IS_4380)) {
			ls_module *M = CONTENT_IN_ITEM(
				Collater__heading_topmost_on_stack(cls, MODULE_LEVEL), ls_module);
			if ((M) && (Colonies__find(cls->context, M->module_name)))
				level = IF_TRUE_LEVEL;
		} else if (Str__eq(condition, TL_IS_4381)) {
			ls_module *M = CONTENT_IN_ITEM(
				Collater__heading_topmost_on_stack(cls, MODULE_LEVEL), ls_module);
			if (M) {
				TEMPORARY_TEXT(url)
				TEMPORARY_TEXT(purpose)
				WRITE_TO(url, "%p", M->module_location);
				Readme__write_var(purpose, url, TL_IS_4382);
				if (Str__len(purpose) > 0) level = IF_TRUE_LEVEL;
				DISCARD_TEXT(url)
				DISCARD_TEXT(purpose)
			}
		} else if (Str__eq(condition, TL_IS_4383)) {
			ls_chapter *C = CONTENT_IN_ITEM(
				Collater__heading_topmost_on_stack(cls, CHAPTER_LEVEL), ls_chapter);
			if ((C) && (Str__len(C->rubric) > 0)) level = IF_TRUE_LEVEL;
		} else if (Str__eq(condition, TL_IS_4384)) {
			ls_section *S = CONTENT_IN_ITEM(
				Collater__heading_topmost_on_stack(cls, SECTION_LEVEL), ls_section);
			if (Str__len(LiterateSource__unit_purpose(S->literate_source)) > 0) level = IF_TRUE_LEVEL;
		} else if (Str__eq(condition, TL_IS_4385)) {
			if (cls->nav_file) level = IF_TRUE_LEVEL;
		} else {
			Errors__at_position("don't recognise the condition",
				cls->errors_at, lpos);
		}
		Collater__start_CI_loop(cls, level, NULL, NULL, lpos);
		Regexp__dispose_of(&mr);
		goto CYCLE;
	}

}
#line 172 "inweb/literate-module/Chapter 5/The Collater.w"
;
		
{
#line 279 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Regexp__match(&mr, command, U"Else")) {
		if (cls->sp <= 0) {
			Errors__at_position("Else without If",
				cls->errors_at, lpos);
			goto CYCLE;
		}
		switch (cls->repeat_stack_level[cls->sp-1]) {
			case SECTION_LEVEL:
			case CHAPTER_LEVEL:
				Errors__at_position("Else not matched with If",
					cls->errors_at, lpos);
				break;
			case IF_TRUE_LEVEL: cls->repeat_stack_level[cls->sp-1] = IF_FALSE_LEVEL; break;
			case IF_FALSE_LEVEL: cls->repeat_stack_level[cls->sp-1] = IF_TRUE_LEVEL; break;
		}
		Regexp__dispose_of(&mr);
		goto CYCLE;
	}

}
#line 173 "inweb/literate-module/Chapter 5/The Collater.w"
;
		
{
#line 301 "inweb/literate-module/Chapter 5/The Collater.w"
	int loop_level = 0;
	if (Regexp__match(&mr, command, U"Repeat Module")) loop_level = MODULE_LEVEL;
	if (Regexp__match(&mr, command, U"Repeat Chapter")) loop_level = CHAPTER_LEVEL;
	if (Regexp__match(&mr, command, U"Repeat Section")) loop_level = SECTION_LEVEL;
	if (loop_level != 0) {
		linked_list_item *from = NULL, *to = NULL;
		linked_list_item *CI = FIRST_ITEM_IN_LINKED_LIST(chapter, cls->for_web->chapters);
		while ((CI) && (CONTENT_IN_ITEM(CI, ls_chapter)->imported))
			CI = NEXT_ITEM_IN_LINKED_LIST(CI, ls_chapter);
		if (loop_level == MODULE_LEVEL) 
{
#line 318 "inweb/literate-module/Chapter 5/The Collater.w"
	from = FIRST_ITEM_IN_LINKED_LIST(ls_module, cls->modules);
	to = LAST_ITEM_IN_LINKED_LIST(ls_module, cls->modules);

}
#line 310 "inweb/literate-module/Chapter 5/The Collater.w"
;
		if (loop_level == CHAPTER_LEVEL) 
{
#line 322 "inweb/literate-module/Chapter 5/The Collater.w"
	from = CI;
	to = LAST_ITEM_IN_LINKED_LIST(chapter, cls->for_web->chapters);
	if (Str__eq_wide_string(cls->restrict_to_range, U"0") == FALSE) {
		ls_chapter *C;
		LOOP_OVER_LINKED_LIST(C, ls_chapter, cls->for_web->chapters)
			if (Str__eq(C->ch_range, cls->restrict_to_range)) {
				from = C_item; to = from;
				break;
			}
	}

}
#line 311 "inweb/literate-module/Chapter 5/The Collater.w"
;
		if (loop_level == SECTION_LEVEL) 
{
#line 334 "inweb/literate-module/Chapter 5/The Collater.w"
	ls_chapter *within_chapter =
		CONTENT_IN_ITEM(Collater__heading_topmost_on_stack(cls, CHAPTER_LEVEL),
			ls_chapter);
	if (within_chapter == NULL) {
		if (CI) {
			ls_chapter *C = CONTENT_IN_ITEM(CI, ls_chapter);
			from = FIRST_ITEM_IN_LINKED_LIST(ls_section, C->sections);
		}
		ls_chapter *LC = LAST_IN_LINKED_LIST(ls_chapter, cls->for_web->chapters);
		if (LC) to = LAST_ITEM_IN_LINKED_LIST(ls_section, LC->sections);
	} else {
		from = FIRST_ITEM_IN_LINKED_LIST(ls_section, within_chapter->sections);
		to = LAST_ITEM_IN_LINKED_LIST(ls_section, within_chapter->sections);
	}

}
#line 312 "inweb/literate-module/Chapter 5/The Collater.w"
;
		Collater__start_CI_loop(cls, loop_level, from, to, lpos);
		goto CYCLE;
	}

}
#line 174 "inweb/literate-module/Chapter 5/The Collater.w"
;
		
{
#line 352 "inweb/literate-module/Chapter 5/The Collater.w"
	int end_form = -1;
	if (Regexp__match(&mr, command, U"End Repeat")) end_form = 1;
	if (Regexp__match(&mr, command, U"End Select")) end_form = 2;
	if (Regexp__match(&mr, command, U"End If")) end_form = 3;
	if (end_form > 0) {
		if (cls->sp <= 0) {
			Errors__at_position("stack underflow on contents template",
				cls->errors_at, lpos);
			goto CYCLE;
		}
		switch (cls->repeat_stack_level[cls->sp-1]) {
			case MODULE_LEVEL:
			case CHAPTER_LEVEL:
			case SECTION_LEVEL:
				if (end_form == 3) {
					Errors__at_position("End If not matched with If",
						cls->errors_at, lpos);
					goto CYCLE;
				}
				break;
			case IF_TRUE_LEVEL:
			case IF_FALSE_LEVEL:
				if (end_form != 3) {
					Errors__at_position("If not matched with End If",
						cls->errors_at, lpos);
					goto CYCLE;
				}
				break;
		}
		switch (cls->repeat_stack_level[cls->sp-1]) {
			case MODULE_LEVEL: 
{
#line 392 "inweb/literate-module/Chapter 5/The Collater.w"
	linked_list_item *CI = cls->repeat_stack_variable[cls->sp-1];
	if (CI == cls->repeat_stack_threshold[cls->sp-1])
		Collater__end_CI_loop(cls);
	else {
		cls->repeat_stack_variable[cls->sp-1] =
			NEXT_ITEM_IN_LINKED_LIST(CI, chapter);
		lpos = cls->repeat_stack_startpos[cls->sp-1]; 
	}

}
#line 382 "inweb/literate-module/Chapter 5/The Collater.w"
; break;
			case CHAPTER_LEVEL: 
{
#line 402 "inweb/literate-module/Chapter 5/The Collater.w"
	linked_list_item *CI = cls->repeat_stack_variable[cls->sp-1];
	if (CI == cls->repeat_stack_threshold[cls->sp-1])
		Collater__end_CI_loop(cls);
	else {
		cls->repeat_stack_variable[cls->sp-1] =
			NEXT_ITEM_IN_LINKED_LIST(CI, chapter);
		lpos = cls->repeat_stack_startpos[cls->sp-1]; 
	}

}
#line 383 "inweb/literate-module/Chapter 5/The Collater.w"
; break;
			case SECTION_LEVEL: 
{
#line 412 "inweb/literate-module/Chapter 5/The Collater.w"
	linked_list_item *SI = cls->repeat_stack_variable[cls->sp-1];
	if ((SI == cls->repeat_stack_threshold[cls->sp-1]) ||
		(NEXT_ITEM_IN_LINKED_LIST(SI, ls_section) == NULL))
		Collater__end_CI_loop(cls);
	else {
		cls->repeat_stack_variable[cls->sp-1] =
			NEXT_ITEM_IN_LINKED_LIST(SI, ls_section);
		lpos = cls->repeat_stack_startpos[cls->sp-1]; 
	}

}
#line 384 "inweb/literate-module/Chapter 5/The Collater.w"
; break;
			case IF_TRUE_LEVEL: 
{
#line 423 "inweb/literate-module/Chapter 5/The Collater.w"
	Collater__end_CI_loop(cls);

}
#line 385 "inweb/literate-module/Chapter 5/The Collater.w"
; break;
			case IF_FALSE_LEVEL: 
{
#line 423 "inweb/literate-module/Chapter 5/The Collater.w"
	Collater__end_CI_loop(cls);

}
#line 386 "inweb/literate-module/Chapter 5/The Collater.w"
; break;
		}
		goto CYCLE;
	}

}
#line 175 "inweb/literate-module/Chapter 5/The Collater.w"
;
		DISCARD_TEXT(command)
	}
	
{
#line 437 "inweb/literate-module/Chapter 5/The Collater.w"
	for (int j=cls->sp-1; j>=0; j--)
		if (cls->repeat_stack_level[j] == IF_FALSE_LEVEL)
			goto CYCLE;

}
#line 178 "inweb/literate-module/Chapter 5/The Collater.w"
;
	
{
#line 428 "inweb/literate-module/Chapter 5/The Collater.w"
	for (int rstl = cls->sp-1; rstl >= 0; rstl--)
		if (cls->repeat_stack_level[cls->sp-1] == SECTION_LEVEL) {
			linked_list_item *SI = cls->repeat_stack_threshold[cls->sp-1];
			if (NEXT_ITEM_IN_LINKED_LIST(SI, ls_section) ==
				cls->repeat_stack_variable[cls->sp-1])
				goto CYCLE;
		}

}
#line 179 "inweb/literate-module/Chapter 5/The Collater.w"
;
	
{
#line 487 "inweb/literate-module/Chapter 5/The Collater.w"
	TEMPORARY_TEXT(rewritten)
	int slen, spos;
	while ((spos = Regexp__find_expansion(tl, '[', '[', ']', ']', &slen)) >= 0) {
		TEMPORARY_TEXT(varname)
		TEMPORARY_TEXT(substituted)
		TEMPORARY_TEXT(tail)
		Str__substr(rewritten, Str__start(tl), Str__at(tl, spos));
		Str__substr(varname, Str__at(tl, spos+2), Str__at(tl, spos+slen-2));
		Str__substr(tail, Str__at(tl, spos+slen), Str__end(tl));

		match_results mr = Regexp__create_mr();
		if (Bibliographic__data_exists(cls->for_web, varname)) {
			WRITE_TO(substituted, "%S", Bibliographic__get_datum(cls->for_web, varname));
		} else if (Regexp__match(&mr, varname, U"Navigation")) {
			
{
#line 577 "inweb/literate-module/Chapter 5/The Collater.w"
	if (cls->nav_file) {
		Collater__collate(substituted, cls->for_web, cls->restrict_to_range,
			NULL, cls->nav_file, cls->nav_pattern, NULL, NULL, cls->wv, cls->into_file,
			cls->context, cls->reportage);
	} else {
		PRINT("Warning: no sidebar links will be generated, as -navigation is unset");
	}

}
#line 501 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Breadcrumbs")) {
			
{
#line 588 "inweb/literate-module/Chapter 5/The Collater.w"
	Colonies__drop_initial_breadcrumbs(substituted, cls->context, cls->into_file,
		cls->crumbs);

}
#line 503 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Str__eq_wide_string(varname, U"Plugins")) {
			
{
#line 592 "inweb/literate-module/Chapter 5/The Collater.w"
	Assets__include_relevant_plugins(OUT, cls->nav_pattern, cls->for_web,
		cls->wv, cls->into_file, cls->context, cls->reportage);

}
#line 505 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Complete (%c+)")) {
			text_stream *detail = mr.exp[0];
			
{
#line 598 "inweb/literate-module/Chapter 5/The Collater.w"
	if (swarm_leader)
		if (WeavingFormats__substitute_post_processing_data(substituted,
			swarm_leader, detail, cls->nav_pattern) == FALSE)
			WRITE_TO(substituted, "%S for complete web", detail);

}
#line 508 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Module (%c+)")) {
			text_stream *detail = mr.exp[0];
			
{
#line 606 "inweb/literate-module/Chapter 5/The Collater.w"
	ls_module *M = CONTENT_IN_ITEM(
		Collater__heading_topmost_on_stack(cls, MODULE_LEVEL), ls_module);
	if (M == NULL)
		Errors__at_position("no module is currently selected",
			cls->errors_at, lpos);
	else 
{
#line 614 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__eq_wide_string(detail, U"Title")) {
		text_stream *owner = Collater__module_owner(M, cls->for_web);
		if (Str__len(owner) > 0) WRITE_TO(substituted, "%S/", owner);
		WRITE_TO(substituted, "%S", M->module_name);
	} else if (Str__eq_wide_string(detail, U"Page")) {
		if (Colonies__find(cls->context, M->module_name))
			Colonies__reference_URL(substituted, cls->context, M->module_name, cls->into_file);
	} else if (Str__eq_wide_string(detail, U"Purpose")) {
		TEMPORARY_TEXT(url)
		WRITE_TO(url, "%p", M->module_location);
		Readme__write_var(substituted, url, TL_IS_4386);
		DISCARD_TEXT(url)
	} else {
		WRITE_TO(substituted, "%S for %S", varname, M->module_name);
	}

}
#line 611 "inweb/literate-module/Chapter 5/The Collater.w"
;

}
#line 511 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Chapter (%c+)")) {
			text_stream *detail = mr.exp[0];
			
{
#line 633 "inweb/literate-module/Chapter 5/The Collater.w"
	ls_chapter *C = CONTENT_IN_ITEM(
		Collater__heading_topmost_on_stack(cls, CHAPTER_LEVEL), ls_chapter);
	if (C == NULL)
		Errors__at_position("no chapter is currently selected",
			cls->errors_at, lpos);
	else 
{
#line 641 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__eq_wide_string(detail, U"Title")) {
		Str__copy(substituted, C->ch_title);
	} else if (Str__eq_wide_string(detail, U"Code")) {
		Str__copy(substituted, C->ch_range);
	} else if (Str__eq_wide_string(detail, U"Purpose")) {
		Str__copy(substituted, C->rubric);
	} else if (WeavingFormats__substitute_post_processing_data(substituted,
		WeavingDetails__get_ch_weave(C), detail, cls->nav_pattern)) {
		;
	} else {
		WRITE_TO(substituted, "%S for %S", varname, C->ch_title);
	}

}
#line 638 "inweb/literate-module/Chapter 5/The Collater.w"
;

}
#line 514 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Section (%c+)")) {
			text_stream *detail = mr.exp[0];
			
{
#line 657 "inweb/literate-module/Chapter 5/The Collater.w"
	ls_section *S = CONTENT_IN_ITEM(
		Collater__heading_topmost_on_stack(cls, SECTION_LEVEL), ls_section);
	if (S == NULL)
		Errors__at_position("no section is currently selected",
			cls->errors_at, lpos);
	else 
{
#line 665 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__eq_wide_string(detail, U"Title")) {
		Str__copy(substituted, S->sect_title);
	} else if (Str__eq_wide_string(detail, U"Purpose")) {
		WRITE_TO(substituted, "%S", LiterateSource__unit_purpose(S->literate_source));
	} else if (Str__eq_wide_string(detail, U"Code")) {
		Str__copy(substituted, WebRanges__of(S));
	} else if (Str__eq_wide_string(detail, U"Lines")) {
		WRITE_TO(substituted, "%d", S->sect_extent);
	} else if (Str__eq_wide_string(detail, U"Source")) {
		WRITE_TO(substituted, "%f", S->source_file_for_section);
	} else if (Str__eq_wide_string(detail, U"Page")) {
		Colonies__section_URL(substituted, S);
	} else if (Str__eq_wide_string(detail, U"Paragraphs")) {
		WRITE_TO(substituted, "%d", WebStructure__paragraph_count_within_section(S));
	} else if (Str__eq_wide_string(detail, U"Mean")) {
		int denom = WebStructure__paragraph_count_within_section(S);
		if (denom == 0) denom = 1;
		WRITE_TO(substituted, "%d", S->sect_extent/denom);
	} else if (WeavingFormats__substitute_post_processing_data(substituted,
		WeavingDetails__get_sect_weave(S), detail, cls->nav_pattern)) {
		;
	} else {
		WRITE_TO(substituted, "%S for %S", varname, S->sect_title);
	}

}
#line 662 "inweb/literate-module/Chapter 5/The Collater.w"
;

}
#line 517 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Docs")) {
			
{
#line 694 "inweb/literate-module/Chapter 5/The Collater.w"
	Pathnames__relative_URL(substituted,
		Filenames__up(cls->into_file), Colonies__home(cls->context));

}
#line 519 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Assets")) {
			
{
#line 698 "inweb/literate-module/Chapter 5/The Collater.w"
	pathname *P = Colonies__assets_path(cls->context, cls->for_web);
	if (P == NULL) P = Filenames__up(cls->into_file);
	Pathnames__relative_URL(substituted,
		Filenames__up(cls->into_file), P);

}
#line 521 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"URL \"(%c+)\"")) {
			text_stream *link_text = mr.exp[0];
			
{
#line 704 "inweb/literate-module/Chapter 5/The Collater.w"
	Pathnames__relative_URL(substituted,
		Filenames__up(cls->into_file),
		Pathnames__from_text(link_text));

}
#line 524 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Link \"(%c+)\"")) {
			text_stream *link_text = mr.exp[0];
			
{
#line 709 "inweb/literate-module/Chapter 5/The Collater.w"
	WRITE_TO(substituted, "<a href=\"");
	Colonies__reference_URL(substituted, cls->context, link_text, cls->into_file);
	WRITE_TO(substituted, "\">");

}
#line 527 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Menu \"(%c+)\"")) {
			text_stream *menu_name = mr.exp[0];
			
{
#line 714 "inweb/literate-module/Chapter 5/The Collater.w"
	if (cls->inside_navigation_submenu) WRITE_TO(substituted, "</ul>");
	WRITE_TO(substituted, "<h2>%S</h2><ul>", menu_name);
	cls->inside_navigation_submenu = TRUE;

}
#line 530 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Item \"(%c+)\"")) {
			text_stream *item_name = mr.exp[0];
			int icon_size = 18;
			text_stream *icon_text = NULL;
			
{
#line 719 "inweb/literate-module/Chapter 5/The Collater.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, item_name, U"<(%i+.%i+)@*(%d*)> *(%c*)")) {
		icon_text = Str__duplicate(mr.exp[0]);
		icon_size = Str__atoi(mr.exp[1], 0);
		item_name = Str__duplicate(mr.exp[2]);
	} else if (Regexp__match(&mr, item_name, U"(%c*?) *<(%i+.%i+)@*(%d*)>")) {
		icon_text = Str__duplicate(mr.exp[1]);
		icon_size = Str__atoi(mr.exp[2], 0);
		item_name = Str__duplicate(mr.exp[0]);
	}
	Regexp__dispose_of(&mr);

}
#line 535 "inweb/literate-module/Chapter 5/The Collater.w"
;
			text_stream *link_text = item_name;
			
{
#line 732 "inweb/literate-module/Chapter 5/The Collater.w"
	TEMPORARY_TEXT(url)
	Colonies__reference_URL(url, cls->context, link_text, cls->into_file);
	
{
#line 771 "inweb/literate-module/Chapter 5/The Collater.w"
	if (cls->inside_navigation_submenu == FALSE) WRITE_TO(substituted, "<ul>");
	cls->inside_navigation_submenu = TRUE;
	WRITE_TO(substituted, "<li>");
	if (Str__eq(url, Filenames__get_leafname(cls->into_file))) {
		WRITE_TO(substituted, "<span class=\"unlink\">");
		
{
#line 792 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__len(icon_text) > 0) {
		WRITE_TO(substituted, "<img src=\"");
		pathname *I = Colonies__assets_path(cls->context, cls->for_web);
		Pathnames__relative_URL(substituted, Filenames__up(cls->into_file), I);
		WRITE_TO(substituted, "%S\" height=%d> ", icon_text, icon_size);
	}
	WRITE_TO(substituted, "%S", item_name);

}
#line 776 "inweb/literate-module/Chapter 5/The Collater.w"
;
		WRITE_TO(substituted, "</span>");
	} else if (Str__eq(url, TL_IS_4387)) {
		WRITE_TO(substituted, "<a href=\"%S\">", url);
		WRITE_TO(substituted, "<span class=\"selectedlink\">");
		
{
#line 792 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__len(icon_text) > 0) {
		WRITE_TO(substituted, "<img src=\"");
		pathname *I = Colonies__assets_path(cls->context, cls->for_web);
		Pathnames__relative_URL(substituted, Filenames__up(cls->into_file), I);
		WRITE_TO(substituted, "%S\" height=%d> ", icon_text, icon_size);
	}
	WRITE_TO(substituted, "%S", item_name);

}
#line 781 "inweb/literate-module/Chapter 5/The Collater.w"
;
		WRITE_TO(substituted, "</span>");
		WRITE_TO(substituted, "</a>");
	} else {
		WRITE_TO(substituted, "<a href=\"%S\">", url);
		
{
#line 792 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__len(icon_text) > 0) {
		WRITE_TO(substituted, "<img src=\"");
		pathname *I = Colonies__assets_path(cls->context, cls->for_web);
		Pathnames__relative_URL(substituted, Filenames__up(cls->into_file), I);
		WRITE_TO(substituted, "%S\" height=%d> ", icon_text, icon_size);
	}
	WRITE_TO(substituted, "%S", item_name);

}
#line 786 "inweb/literate-module/Chapter 5/The Collater.w"
;
		WRITE_TO(substituted, "</a>");
	}
	WRITE_TO(substituted, "</li>");

}
#line 734 "inweb/literate-module/Chapter 5/The Collater.w"
;
	DISCARD_TEXT(url)

}
#line 537 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Item \"(%c+)\" -> (%c+)")) {
			text_stream *item_name = mr.exp[0];
			text_stream *link_text = mr.exp[1];
			int icon_size = 18;
			text_stream *icon_text = NULL;
			
{
#line 719 "inweb/literate-module/Chapter 5/The Collater.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, item_name, U"<(%i+.%i+)@*(%d*)> *(%c*)")) {
		icon_text = Str__duplicate(mr.exp[0]);
		icon_size = Str__atoi(mr.exp[1], 0);
		item_name = Str__duplicate(mr.exp[2]);
	} else if (Regexp__match(&mr, item_name, U"(%c*?) *<(%i+.%i+)@*(%d*)>")) {
		icon_text = Str__duplicate(mr.exp[1]);
		icon_size = Str__atoi(mr.exp[2], 0);
		item_name = Str__duplicate(mr.exp[0]);
	}
	Regexp__dispose_of(&mr);

}
#line 543 "inweb/literate-module/Chapter 5/The Collater.w"
;
			
{
#line 738 "inweb/literate-module/Chapter 5/The Collater.w"
	TEMPORARY_TEXT(url)
	
{
#line 755 "inweb/literate-module/Chapter 5/The Collater.w"
	int vaguely_URL_like = FALSE, slashed = FALSE;
	for (int i=0; i<Str__len(link_text); i++) {
		inchar32_t c = Str__get_at(link_text, i);
		if ((c == '.') || (c == '/')) vaguely_URL_like = TRUE;
	}
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, link_text, U" *//%c+// *")) slashed = TRUE;
	Regexp__dispose_of(&mr);
	if ((slashed == FALSE) && (vaguely_URL_like == FALSE)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "the link '%S' is not in '//...//' slashes, and does not look like a URL",
			link_text);
		Errors__at_position_S(err, cls->errors_at, lpos);
	}

}
#line 739 "inweb/literate-module/Chapter 5/The Collater.w"
;
	Colonies__link_URL(url, cls->context, link_text, cls->into_file);
	
{
#line 771 "inweb/literate-module/Chapter 5/The Collater.w"
	if (cls->inside_navigation_submenu == FALSE) WRITE_TO(substituted, "<ul>");
	cls->inside_navigation_submenu = TRUE;
	WRITE_TO(substituted, "<li>");
	if (Str__eq(url, Filenames__get_leafname(cls->into_file))) {
		WRITE_TO(substituted, "<span class=\"unlink\">");
		
{
#line 792 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__len(icon_text) > 0) {
		WRITE_TO(substituted, "<img src=\"");
		pathname *I = Colonies__assets_path(cls->context, cls->for_web);
		Pathnames__relative_URL(substituted, Filenames__up(cls->into_file), I);
		WRITE_TO(substituted, "%S\" height=%d> ", icon_text, icon_size);
	}
	WRITE_TO(substituted, "%S", item_name);

}
#line 776 "inweb/literate-module/Chapter 5/The Collater.w"
;
		WRITE_TO(substituted, "</span>");
	} else if (Str__eq(url, TL_IS_4387)) {
		WRITE_TO(substituted, "<a href=\"%S\">", url);
		WRITE_TO(substituted, "<span class=\"selectedlink\">");
		
{
#line 792 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__len(icon_text) > 0) {
		WRITE_TO(substituted, "<img src=\"");
		pathname *I = Colonies__assets_path(cls->context, cls->for_web);
		Pathnames__relative_URL(substituted, Filenames__up(cls->into_file), I);
		WRITE_TO(substituted, "%S\" height=%d> ", icon_text, icon_size);
	}
	WRITE_TO(substituted, "%S", item_name);

}
#line 781 "inweb/literate-module/Chapter 5/The Collater.w"
;
		WRITE_TO(substituted, "</span>");
		WRITE_TO(substituted, "</a>");
	} else {
		WRITE_TO(substituted, "<a href=\"%S\">", url);
		
{
#line 792 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__len(icon_text) > 0) {
		WRITE_TO(substituted, "<img src=\"");
		pathname *I = Colonies__assets_path(cls->context, cls->for_web);
		Pathnames__relative_URL(substituted, Filenames__up(cls->into_file), I);
		WRITE_TO(substituted, "%S\" height=%d> ", icon_text, icon_size);
	}
	WRITE_TO(substituted, "%S", item_name);

}
#line 786 "inweb/literate-module/Chapter 5/The Collater.w"
;
		WRITE_TO(substituted, "</a>");
	}
	WRITE_TO(substituted, "</li>");

}
#line 741 "inweb/literate-module/Chapter 5/The Collater.w"
;
	DISCARD_TEXT(url)

}
#line 544 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Home \"(%c+)\" -> (%c+)")) {
			text_stream *item_name = mr.exp[0];
			text_stream *link_text = mr.exp[1];
			int icon_size = 18;
			text_stream *icon_text = NULL;
			
{
#line 719 "inweb/literate-module/Chapter 5/The Collater.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, item_name, U"<(%i+.%i+)@*(%d*)> *(%c*)")) {
		icon_text = Str__duplicate(mr.exp[0]);
		icon_size = Str__atoi(mr.exp[1], 0);
		item_name = Str__duplicate(mr.exp[2]);
	} else if (Regexp__match(&mr, item_name, U"(%c*?) *<(%i+.%i+)@*(%d*)>")) {
		icon_text = Str__duplicate(mr.exp[1]);
		icon_size = Str__atoi(mr.exp[2], 0);
		item_name = Str__duplicate(mr.exp[0]);
	}
	Regexp__dispose_of(&mr);

}
#line 550 "inweb/literate-module/Chapter 5/The Collater.w"
;
			
{
#line 745 "inweb/literate-module/Chapter 5/The Collater.w"
	WRITE_TO(substituted, "<h1>");
	WRITE_TO(substituted, "<a href=\"");
	
{
#line 755 "inweb/literate-module/Chapter 5/The Collater.w"
	int vaguely_URL_like = FALSE, slashed = FALSE;
	for (int i=0; i<Str__len(link_text); i++) {
		inchar32_t c = Str__get_at(link_text, i);
		if ((c == '.') || (c == '/')) vaguely_URL_like = TRUE;
	}
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, link_text, U" *//%c+// *")) slashed = TRUE;
	Regexp__dispose_of(&mr);
	if ((slashed == FALSE) && (vaguely_URL_like == FALSE)) {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "the link '%S' is not in '//...//' slashes, and does not look like a URL",
			link_text);
		Errors__at_position_S(err, cls->errors_at, lpos);
	}

}
#line 747 "inweb/literate-module/Chapter 5/The Collater.w"
;
	Colonies__link_URL(substituted, cls->context, link_text, cls->into_file);
	WRITE_TO(substituted, "\">");
	
{
#line 792 "inweb/literate-module/Chapter 5/The Collater.w"
	if (Str__len(icon_text) > 0) {
		WRITE_TO(substituted, "<img src=\"");
		pathname *I = Colonies__assets_path(cls->context, cls->for_web);
		Pathnames__relative_URL(substituted, Filenames__up(cls->into_file), I);
		WRITE_TO(substituted, "%S\" height=%d> ", icon_text, icon_size);
	}
	WRITE_TO(substituted, "%S", item_name);

}
#line 750 "inweb/literate-module/Chapter 5/The Collater.w"
;
	WRITE_TO(substituted, "</a>");
	WRITE_TO(substituted, "</h1>");

}
#line 551 "inweb/literate-module/Chapter 5/The Collater.w"
;
		} else if (Regexp__match(&mr, varname, U"Optional (%c+)")) {
			if (Bibliographic__data_exists(cls->for_web, mr.exp[0])) {
				WRITE_TO(substituted, "%S", Bibliographic__get_datum(cls->for_web, mr.exp[0]));
			}
		} else {
			WRITE_TO(substituted, "%S", varname);
			if (Regexp__match(&mr, varname, U"%i+%c*"))
				PRINT("Warning: unable to resolve command '%S'\n", varname);
		}
		Regexp__dispose_of(&mr);
		Str__clear(tl);
		WRITE_TO(rewritten, "%S", substituted);
		WRITE_TO(tl, "%S", tail);
		DISCARD_TEXT(tail)
		DISCARD_TEXT(varname)
		DISCARD_TEXT(substituted)
	}
	WRITE_TO(rewritten, "%S", tl);
	Str__clear(tl); Str__copy(tl, rewritten);
	DISCARD_TEXT(rewritten)

}
#line 180 "inweb/literate-module/Chapter 5/The Collater.w"
;

}
#line 153 "inweb/literate-module/Chapter 5/The Collater.w"
;
		WRITE("%S\n", tl); 
		DISCARD_TEXT(tl)
		CYCLE: ;
		Regexp__dispose_of(&mr);
	}
	if (cls->inside_navigation_submenu) WRITE("</ul>");
	cls->inside_navigation_submenu = FALSE;
}

#line 445 "inweb/literate-module/Chapter 5/The Collater.w"
linked_list_item *Collater__heading_topmost_on_stack(collater_state *cls, int level) {
	for (int rstl = cls->sp-1; rstl >= 0; rstl--)
		if (cls->repeat_stack_level[rstl] == level)
			return cls->repeat_stack_variable[rstl];
	return NULL;
}

#line 462 "inweb/literate-module/Chapter 5/The Collater.w"
void Collater__start_CI_loop(collater_state *cls, int level,
	linked_list_item *from, linked_list_item *to, int pos) {
	if (cls->sp < CI_STACK_CAPACITY) {
		cls->repeat_stack_level[cls->sp] = level;
		cls->repeat_stack_variable[cls->sp] = from;
		cls->repeat_stack_threshold[cls->sp] = to;
		cls->repeat_stack_startpos[cls->sp++] = pos;
	}
}

#line 472 "inweb/literate-module/Chapter 5/The Collater.w"
void Collater__end_CI_loop(collater_state *cls) {
	cls->sp--;
}

#line 804 "inweb/literate-module/Chapter 5/The Collater.w"
text_stream *Collater__module_owner(const ls_module *M, ls_web *W) {
	text_stream *owner =
		Pathnames__directory_name(Pathnames__up(M->module_location));
	text_stream *me = NULL;
	if ((W) && (W->path_to_web))
		me = Pathnames__directory_name(W->path_to_web);
	if (Str__ne_insensitive(me, owner)) return owner;
	return NULL;
}

#line 819 "inweb/literate-module/Chapter 5/The Collater.w"
ls_web *sorting_web = NULL;
void Collater__sort_web(ls_web *W) {
	sorting_web = W;
}
int Collater__sort_comparison(const void *ent1, const void *ent2) {
	const ls_module *M1 = *((const ls_module **) ent1);
	const ls_module *M2 = *((const ls_module **) ent2);
	text_stream *O1 = Collater__module_owner(M1, sorting_web);
	text_stream *O2 = Collater__module_owner(M2, sorting_web);
	int r = Collater__cmp_owners(O1, O2);
	if (r != 0) return r;
	return Str__cmp_insensitive(M1->module_name, M2->module_name);
}

#line 833 "inweb/literate-module/Chapter 5/The Collater.w"
int Collater__cmp_owners(text_stream *O1, text_stream *O2) {
	if (Str__len(O1) == 0) {
		if (Str__len(O2) > 0) return -1;
		return 0;
	}
	if (Str__len(O2) == 0) return 1;
	if (Str__eq_insensitive(O1, TL_IS_4388)) {
		if (Str__eq_insensitive(O2, TL_IS_4389) == FALSE) return 1;
		return 0;
	}
	if (Str__eq_insensitive(O2, TL_IS_4390)) return -1;
	return Str__cmp_insensitive(O1, O2);
}

#line 22 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__weave(weave_order *wv) {
	WeavingFormats__render(wv, Weaver__weave_tree(wv));
}

#line 32 "inweb/literate-module/Chapter 5/The Weaver.w"
heterogeneous_tree *Weaver__weave_tree(weave_order *wv) {
	wv->paragraphs_woven = 0;
	heterogeneous_tree *tree = WeaveTree__new_tree(wv, Weaver__footnotes_appear(wv));
	TEMPORARY_TEXT(banner)
	WRITE_TO(banner, "Weave of '%S' generated by %s", wv->booklet_title, PROGRAM_NAME);
	tree_node *head = WeaveTree__head(tree, banner);
	DISCARD_TEXT(banner)
	tree_node *body = WeaveTree__body(tree);
	tree_node *tail = WeaveTree__tail(tree, TL_IS_4391);
	Trees__make_child(head, tree->root);
	Trees__make_child(body, tree->root);
	Trees__make_child(tail, tree->root);
	Weaver__weave_inner(wv, tree, body);
	WeaveTree__prune(tree);
	return tree;
}

#line 49 "inweb/literate-module/Chapter 5/The Weaver.w"
int Weaver__footnotes_appear(weave_order *wv) {
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, wv->weave_web->chapters)
		if (C->imported == FALSE)
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (WebRanges__is_within(WebRanges__of(S), wv->weave_range))
					for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
						if (par->footnote_count > 0)
							return TRUE;
	return FALSE;
}

#line 62 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__weave_inner(weave_order *wv, heterogeneous_tree *tree, tree_node *body) {
	ls_web *W = wv->weave_web;
	weaver_state state_at; weaver_state *state = &state_at;
	
{
#line 146 "inweb/literate-module/Chapter 5/The Weaver.w"
	state->kind_of_material = COMMENTARY_MATERIAL;
	state->line_break_pending = FALSE;
	state->next_heading_without_vertical_skip = FALSE;
	state->last_extract_from = NULL;
	state->body_node = body;
	state->chapter_node = NULL;
	state->section_node = NULL;
	state->para_node = NULL;
	state->carousel_node = NULL;
	state->material_node = NULL;
	state->ap = body;

}
#line 65 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	ls_chapter *C, *last_heading = NULL;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		if (C->imported == FALSE) {
			LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
				if (WebRanges__is_within(WebRanges__of(S), wv->weave_range)) {
					
{
#line 83 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (last_heading != C) {
		
{
#line 97 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (wv->theme_match == NULL) {
		if (last_heading != NULL) {
			tree_node *F = WeaveTree__chapter_footer(tree, last_heading);
			Trees__make_child(F, state->chapter_node);
		}
	}

}
#line 84 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		tree_node *CH = WeaveTree__chapter(tree, C);
		Trees__make_child(CH, state->body_node);
		state->chapter_node = CH;
		state->ap = CH;
		last_heading = C;
		if (wv->theme_match == NULL) {
			tree_node *H = WeaveTree__chapter_header(tree, C);
			Trees__make_child(H, state->chapter_node);
		}
	}

}
#line 72 "inweb/literate-module/Chapter 5/The Weaver.w"
;
					
{
#line 105 "inweb/literate-module/Chapter 5/The Weaver.w"
	tree_node *SH = WeaveTree__section(tree, S);
	Trees__make_child(SH, state->chapter_node);
	state->section_node = SH;
	state->ap = SH;
	if (Str__len(wv->theme_match) == 0) {
		tree_node *H = WeaveTree__section_header(tree, S);
		Trees__make_child(H, state->section_node);
	}

}
#line 73 "inweb/literate-module/Chapter 5/The Weaver.w"
;
					LanguageMethods__begin_weave(S, wv);
					
{
#line 161 "inweb/literate-module/Chapter 5/The Weaver.w"
	if ((Str__len(wv->theme_match) == 0) &&
		(LiterateSource__unit_has_purpose(S->literate_source))) 
{
#line 169 "inweb/literate-module/Chapter 5/The Weaver.w"
	text_stream *purp = Str__duplicate(LiterateSource__unit_purpose(S->literate_source));
	tree_node *F = WeaveTree__purpose(tree, purp);
	Trees__make_child(F, state->ap);

}
#line 162 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	if (Str__len(wv->theme_match) == 0) 
{
#line 174 "inweb/literate-module/Chapter 5/The Weaver.w"
	Weaver__weave_table_of_contents(tree, state->ap, S, wv->theme_match);

}
#line 163 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
		if (ParagraphTags__is_tagged_with(par, wv->theme_match))
			
{
#line 177 "inweb/literate-module/Chapter 5/The Weaver.w"
	wv->paragraphs_woven++;
	
{
#line 314 "inweb/literate-module/Chapter 5/The Weaver.w"
	LanguageMethods__reset_syntax_colouring(WebStructure__section_language(S));
	if (Str__len(wv->theme_match) > 0) 
{
#line 328 "inweb/literate-module/Chapter 5/The Weaver.w"
	if ((W->is_page == FALSE) && (state->last_extract_from != S)) {
		TEMPORARY_TEXT(extr)
		WRITE_TO(extr, "From %S: %S", C->ch_title, S->sect_title);
		Weaver__weave_subheading(tree, wv, state->ap, extr);
		DISCARD_TEXT(extr)
	} else if ((W->is_page) && (state->last_extract_from != S)) {
		TEMPORARY_TEXT(extr)
		WRITE_TO(extr, "Paragraphs tagged %S", wv->theme_match);
		Weaver__weave_subheading(tree, wv, state->ap, extr);
		DISCARD_TEXT(extr)
	}
	text_stream *cap = ParagraphTags__retrieve_caption(par, wv->theme_match);
	if (Str__len(cap) > 0) {
		Weaver__weave_subsubheading(tree, wv, state->ap, cap);
	}
	state->last_extract_from = S;

}
#line 315 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	state->para_node = WeaveTree__paragraph_heading(tree, par,
		state->next_heading_without_vertical_skip);
	Trees__make_child(state->para_node, state->section_node);

	Weaver__change_material_for_para(tree, state);
	state->kind_of_material = COMMENTARY_MATERIAL;
	state->next_heading_without_vertical_skip = FALSE;

}
#line 178 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	ls_footnote *current_footnote = NULL;
	for (ls_chunk *chunk = par->first_chunk; chunk; chunk = chunk->next_chunk) {
		if (chunk->holon)
			
{
#line 204 "inweb/literate-module/Chapter 5/The Weaver.w"
	state->line_break_pending = FALSE;
	LanguageMethods__reset_syntax_colouring(WebStructure__section_language(S));
	if (Str__len(chunk->holon->holon_name) > 0) {
		Weaver__change_material(tree, state, MACRO_MATERIAL, chunk->plainer, WebStructure__section_language(S), NULL);
		Trees__make_child(WeaveTree__holon_declaration(tree, chunk->holon,
			WebNotation__commentary_variation(wv->weave_web)), state->ap);
		state->line_break_pending = FALSE;
	}

	ls_line *lst = chunk->first_line;
	
{
#line 629 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (state->kind_of_material != CODE_MATERIAL) {
		int will_be = CODE_MATERIAL;
		if (chunk->chunk_type == DEFINITION_LSCT) will_be = DEFINITION_MATERIAL;
		programming_language *pl = chunk->extract_language;
		if (pl == NULL) pl = WebStructure__section_language(S);
		if (will_be != CODE_MATERIAL) pl = NULL;
		if (ParagraphTags__is_tagged_with(LiterateSource__par_of_line(lst), TL_IS_4400)) {
			programming_language *prepl = Languages__find(wv->weave_web, TL_IS_4401);
			if (prepl) pl = prepl;
		}
		text_stream *note = NULL;
		if (Str__len(chunk->extract_to) > 0) {
			note = Str__new();
			WRITE_TO(note, "This is part of the extract file %S.", chunk->extract_to);
		}
		Weaver__change_material(tree, state, will_be, chunk->plainer, pl, note);
		state->line_break_pending = FALSE;
	}

}
#line 214 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	Weaver__weave_code_excerpt(tree, chunk->code_excerpt, NULL, W, C, S, chunk, NULL, state, wv, WebStructure__section_language(S));
	Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);

}
#line 182 "inweb/literate-module/Chapter 5/The Weaver.w"

		else if (chunk->chunk_type == EXTRACT_LSCT)
			
{
#line 289 "inweb/literate-module/Chapter 5/The Weaver.w"
	state->line_break_pending = FALSE;
	LanguageMethods__reset_syntax_colouring(WebStructure__section_language(S));
	
{
#line 297 "inweb/literate-module/Chapter 5/The Weaver.w"
	for (ls_line *lst = chunk->first_line; lst; lst = lst->next_line) {
		wv->current_weave_line = lst;
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		if (LanguageMethods__skip_in_weaving(WebStructure__section_language(S), wv, lst) == FALSE) {
			
{
#line 384 "inweb/literate-module/Chapter 5/The Weaver.w"
	switch (lst->classification.minor) {
		case AUDIO_MINLC: 
{
#line 406 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *figname = Weaver__parse_dimensions(lst->classification.operand1, &w, &h);
	Trees__make_child(WeaveTree__audio(tree, figname, w), state->ap);

}
#line 385 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case CAROUSEL_SLIDE_MINLC: 
{
#line 425 "inweb/literate-module/Chapter 5/The Weaver.w"
	tree_node *C = WeaveTree__carousel_slide(tree, chunk->metadata.operand1, chunk->carousel_caption_position);
	Trees__make_child(C, state->para_node);
	state->ap = C;
	state->carousel_node = C;

}
#line 386 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case CAROUSEL_END_MINLC: 
{
#line 431 "inweb/literate-module/Chapter 5/The Weaver.w"
	state->ap = state->para_node;
	state->carousel_node = NULL;

}
#line 387 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case DOWNLOAD_MINLC: 
{
#line 416 "inweb/literate-module/Chapter 5/The Weaver.w"
	Trees__make_child(WeaveTree__download(tree, lst->classification.operand1,
		lst->classification.operand2), state->ap);

}
#line 388 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case EMBEDDED_AV_MINLC: 
{
#line 420 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *ID = Weaver__parse_dimensions(lst->classification.operand2, &w, &h);
	Trees__make_child(WeaveTree__embed(tree, lst->classification.operand1, ID, w, h), state->ap);

}
#line 389 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case FIGURE_MINLC: 
{
#line 396 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *figname = Weaver__parse_dimensions(lst->classification.operand1, &w, &h);
	Trees__make_child(WeaveTree__figure(tree, figname,
		lst->classification.operand2, w, h), state->ap);

}
#line 390 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case HTML_MINLC: 
{
#line 402 "inweb/literate-module/Chapter 5/The Weaver.w"
	Trees__make_child(WeaveTree__raw_extract(tree, lst->classification.operand1),
		state->ap);

}
#line 391 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case VIDEO_MINLC: 
{
#line 411 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *figname = Weaver__parse_dimensions(lst->classification.operand1, &w, &h);
	Trees__make_child(WeaveTree__video(tree, figname, w, h), state->ap);

}
#line 392 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
	}

}
#line 301 "inweb/literate-module/Chapter 5/The Weaver.w"
;
			
{
#line 346 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (chunk->chunk_type == DEFINITION_LSCT) {
		if (lst == chunk->first_line) {
			
{
#line 629 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (state->kind_of_material != CODE_MATERIAL) {
		int will_be = CODE_MATERIAL;
		if (chunk->chunk_type == DEFINITION_LSCT) will_be = DEFINITION_MATERIAL;
		programming_language *pl = chunk->extract_language;
		if (pl == NULL) pl = WebStructure__section_language(S);
		if (will_be != CODE_MATERIAL) pl = NULL;
		if (ParagraphTags__is_tagged_with(LiterateSource__par_of_line(lst), TL_IS_4400)) {
			programming_language *prepl = Languages__find(wv->weave_web, TL_IS_4401);
			if (prepl) pl = prepl;
		}
		text_stream *note = NULL;
		if (Str__len(chunk->extract_to) > 0) {
			note = Str__new();
			WRITE_TO(note, "This is part of the extract file %S.", chunk->extract_to);
		}
		Weaver__change_material(tree, state, will_be, chunk->plainer, pl, note);
		state->line_break_pending = FALSE;
	}

}
#line 348 "inweb/literate-module/Chapter 5/The Weaver.w"
;
			int suppress = FALSE;
			text_stream *prefatory = NULL;
			if (chunk->metadata.minor == DEFINE_COMMAND_MINLC) prefatory = TL_IS_4393;
			else if (chunk->metadata.minor == ENUMERATE_COMMAND_MINLC) prefatory = TL_IS_4394;
			else if (chunk->metadata.minor == DEFAULT_COMMAND_MINLC) prefatory = TL_IS_4395;
			else if (chunk->metadata.minor == FORMAT_COMMAND_MINLC) prefatory = TL_IS_4396;
			else if (chunk->metadata.minor == SILENTLY_FORMAT_COMMAND_MINLC) suppress = TRUE;
			if (state->line_break_pending) {
				Trees__make_child(WeaveTree__vskip(tree, FALSE), state->ap);
				state->line_break_pending = FALSE;
			}
			if (suppress == FALSE) {
				tree_node *CL = WeaveTree__code_line(tree);
				Trees__make_child(CL, state->ap);
				if (Str__len(prefatory) > 0)
					Trees__make_child(WeaveTree__weave_defn_node(tree, prefatory, chunk->symbol_defined), CL);
				Weaver__weave_code_excerpt(tree, chunk->code_excerpt, CL, W, C, S, chunk, chunk->first_line, state, wv, WebStructure__section_language(S));
				Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
			}
		}
	} else {
		TEMPORARY_TEXT(matter)
		Str__copy(matter, LiterateSource__line_weaving_matter(lst));
		if (lst->classification.major == EXTRACT_MATTER_MAJLC) {
			
{
#line 629 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (state->kind_of_material != CODE_MATERIAL) {
		int will_be = CODE_MATERIAL;
		if (chunk->chunk_type == DEFINITION_LSCT) will_be = DEFINITION_MATERIAL;
		programming_language *pl = chunk->extract_language;
		if (pl == NULL) pl = WebStructure__section_language(S);
		if (will_be != CODE_MATERIAL) pl = NULL;
		if (ParagraphTags__is_tagged_with(LiterateSource__par_of_line(lst), TL_IS_4400)) {
			programming_language *prepl = Languages__find(wv->weave_web, TL_IS_4401);
			if (prepl) pl = prepl;
		}
		text_stream *note = NULL;
		if (Str__len(chunk->extract_to) > 0) {
			note = Str__new();
			WRITE_TO(note, "This is part of the extract file %S.", chunk->extract_to);
		}
		Weaver__change_material(tree, state, will_be, chunk->plainer, pl, note);
		state->line_break_pending = FALSE;
	}

}
#line 373 "inweb/literate-module/Chapter 5/The Weaver.w"
;
			
{
#line 593 "inweb/literate-module/Chapter 5/The Weaver.w"
	int suppress = FALSE;
	
{
#line 652 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (state->line_break_pending) {
		Trees__make_child(WeaveTree__vskip(tree, FALSE), state->ap);
		state->line_break_pending = FALSE;
	}
	if (Regexp__string_is_white_space(matter)) {
		state->line_break_pending = TRUE;
		suppress = TRUE;
	}

}
#line 594 "inweb/literate-module/Chapter 5/The Weaver.w"
;

	if (suppress == FALSE) {
		Str__rectify_indentation(matter, 4);

		TEMPORARY_TEXT(prefatory)
		TEMPORARY_TEXT(concluding_comment)
		if (FALSE) 
{
#line 665 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(part_before_comment)
	TEMPORARY_TEXT(part_within_comment)
	programming_language *pl = chunk->extract_language;
	if (pl == NULL) pl = WebStructure__section_language(S);
	if ((pl) && (LanguageMethods__parse_comment(pl,
		matter, part_before_comment, part_within_comment))) {
		Str__copy(matter, part_before_comment);
		Str__copy(concluding_comment, part_within_comment);
	}
	DISCARD_TEXT(part_before_comment)
	DISCARD_TEXT(part_within_comment)

}
#line 601 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		
{
#line 680 "inweb/literate-module/Chapter 5/The Weaver.w"
	if ((chunk->chunk_type == DEFINITION_LSCT) && (lst == chunk->first_line)) {
		if (chunk->metadata.minor == DEFINE_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4402);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == ENUMERATE_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4403);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == DEFAULT_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4404);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == FORMAT_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4405);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == SILENTLY_FORMAT_COMMAND_MINLC) {
			suppress = TRUE;
		}
	}

}
#line 602 "inweb/literate-module/Chapter 5/The Weaver.w"
;

		tree_node *CL = WeaveTree__code_line(tree);
		Trees__make_child(CL, state->ap);
		if (Str__len(prefatory) > 0)
			Trees__make_child(WeaveTree__weave_defn_node(tree, prefatory, NULL), CL);
		Str__clear(prefatory);

		
{
#line 703 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(OUT)
	int taken = LanguageMethods__weave_code_line(OUT, WebStructure__section_language(S), wv,
		W, C, S, L, matter, concluding_comment);
	if (taken) {
		tree_node *V = WeaveTree__verbatim(tree, OUT);
		Trees__make_child(V, CL);
	}
	DISCARD_TEXT(OUT)
	if (taken) suppress = TRUE;

}
#line 610 "inweb/literate-module/Chapter 5/The Weaver.w"
;

		if (suppress == FALSE) {
			TEMPORARY_TEXT(colouring)
			LanguageMethods__syntax_colour(WebStructure__section_language(S), wv, lst, matter, colouring,
				Pathnames__path_to_inweb());
			TextWeaver__source_code(tree, CL, matter, colouring, chunk->hyperlinked);
			DISCARD_TEXT(colouring)

			if (Str__len(concluding_comment) > 0)
				TextWeaver__comment_text_in_code(tree, CL, concluding_comment);
		}
		DISCARD_TEXT(concluding_comment)
		DISCARD_TEXT(prefatory)
	}

}
#line 374 "inweb/literate-module/Chapter 5/The Weaver.w"

		} else
			
{
#line 497 "inweb/literate-module/Chapter 5/The Weaver.w"
	
{
#line 509 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (chunk->chunk_type == QUOTATION_LSCT) {
		Trees__make_child(WeaveTree__display_line(tree, lst->classification.operand1), state->ap);
		continue;
	}

}
#line 497 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 518 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (Regexp__string_is_white_space(matter)) {
		if (lst->next_line) {
			match_results mr = Regexp__create_mr();
			if ((state->kind_of_material != CODE_MATERIAL) ||
				(Regexp__match(&mr, matter, U"\t|(%c*)|(%c*?)")))
				Trees__make_child(WeaveTree__vskip(tree, TRUE), state->ap);
			Regexp__dispose_of(&mr);
		}
		continue;
	}

}
#line 498 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 533 "inweb/literate-module/Chapter 5/The Weaver.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, matter, U"%(-...%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 2, TL_IS_4397), state->ap);
		Str__copy(matter, mr.exp[0]);
	} else if (Regexp__match(&mr, matter, U"%(...%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 1, TL_IS_4398), state->ap);
		Str__copy(matter, mr.exp[0]);
	} else if (Regexp__match(&mr, matter, U"%(-([a-zA-Z0-9*]+)%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 2, mr.exp[0]), state->ap);
		Str__copy(matter, mr.exp[1]);
	} else if (Regexp__match(&mr, matter, U"%(([a-zA-Z0-9*]+)%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 1, mr.exp[0]), state->ap);
		Str__copy(matter, mr.exp[1]);
	}
	Regexp__dispose_of(&mr);

}
#line 499 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 557 "inweb/literate-module/Chapter 5/The Weaver.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, matter, U"\t|(%c*)|(%c*?)")) {
		TEMPORARY_TEXT(original)
		Weaver__change_material(tree, state, CODE_MATERIAL, FALSE, NULL, NULL);
 		Str__copy(original, mr.exp[0]);
		Str__copy(matter, mr.exp[1]);
		TEMPORARY_TEXT(colouring)
		for (int i=0; i<Str__len(original); i++) PUT_TO(colouring, PLAIN_COLOUR);
		tree_node *CL = WeaveTree__code_line(tree);
		Trees__make_child(CL, state->ap);
		TextWeaver__source_code(tree, CL, original, colouring, chunk->hyperlinked);
		DISCARD_TEXT(colouring)
		DISCARD_TEXT(original)
		Weaver__commentary_text(tree, wv, state->ap, matter);
		Regexp__dispose_of(&mr);
		continue;
	}
	Regexp__dispose_of(&mr);

}
#line 500 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 577 "inweb/literate-module/Chapter 5/The Weaver.w"
	if ((lst->footnote_text) && (lst->footnote_text != current_footnote)) {
		current_footnote = lst->footnote_text;
		Weaver__change_material(tree, state, FOOTNOTES_MATERIAL, FALSE, NULL, NULL);
		ls_footnote *F = lst->footnote_text;
		tree_node *FN = WeaveTree__footnote(tree, F->cue_text);
		Trees__make_child(FN, state->material_node);
		if (F->cued_already == FALSE) WebErrors__issue_at(TL_IS_4399, lst);
		state->ap = FN;
	}

}
#line 501 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	WRITE_TO(matter, "\n");
	Weaver__commentary_text(tree, wv, state->ap, matter);
	continue;

}
#line 376 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		DISCARD_TEXT(matter)
	}

}
#line 302 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		}
	}

}
#line 291 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);

}
#line 184 "inweb/literate-module/Chapter 5/The Weaver.w"

		else if ((chunk->chunk_type == COMMENTARY_LSCT) && (chunk->as_markdown))
			
{
#line 199 "inweb/literate-module/Chapter 5/The Weaver.w"
	tree_node *C = WeaveTree__markdown_chunk(tree, chunk->as_markdown,
		WebNotation__commentary_variation(wv->weave_web));
	Trees__make_child(C, state->ap);

}
#line 186 "inweb/literate-module/Chapter 5/The Weaver.w"

		else
			
{
#line 297 "inweb/literate-module/Chapter 5/The Weaver.w"
	for (ls_line *lst = chunk->first_line; lst; lst = lst->next_line) {
		wv->current_weave_line = lst;
		ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
		if (LanguageMethods__skip_in_weaving(WebStructure__section_language(S), wv, lst) == FALSE) {
			
{
#line 384 "inweb/literate-module/Chapter 5/The Weaver.w"
	switch (lst->classification.minor) {
		case AUDIO_MINLC: 
{
#line 406 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *figname = Weaver__parse_dimensions(lst->classification.operand1, &w, &h);
	Trees__make_child(WeaveTree__audio(tree, figname, w), state->ap);

}
#line 385 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case CAROUSEL_SLIDE_MINLC: 
{
#line 425 "inweb/literate-module/Chapter 5/The Weaver.w"
	tree_node *C = WeaveTree__carousel_slide(tree, chunk->metadata.operand1, chunk->carousel_caption_position);
	Trees__make_child(C, state->para_node);
	state->ap = C;
	state->carousel_node = C;

}
#line 386 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case CAROUSEL_END_MINLC: 
{
#line 431 "inweb/literate-module/Chapter 5/The Weaver.w"
	state->ap = state->para_node;
	state->carousel_node = NULL;

}
#line 387 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case DOWNLOAD_MINLC: 
{
#line 416 "inweb/literate-module/Chapter 5/The Weaver.w"
	Trees__make_child(WeaveTree__download(tree, lst->classification.operand1,
		lst->classification.operand2), state->ap);

}
#line 388 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case EMBEDDED_AV_MINLC: 
{
#line 420 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *ID = Weaver__parse_dimensions(lst->classification.operand2, &w, &h);
	Trees__make_child(WeaveTree__embed(tree, lst->classification.operand1, ID, w, h), state->ap);

}
#line 389 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case FIGURE_MINLC: 
{
#line 396 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *figname = Weaver__parse_dimensions(lst->classification.operand1, &w, &h);
	Trees__make_child(WeaveTree__figure(tree, figname,
		lst->classification.operand2, w, h), state->ap);

}
#line 390 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case HTML_MINLC: 
{
#line 402 "inweb/literate-module/Chapter 5/The Weaver.w"
	Trees__make_child(WeaveTree__raw_extract(tree, lst->classification.operand1),
		state->ap);

}
#line 391 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
		case VIDEO_MINLC: 
{
#line 411 "inweb/literate-module/Chapter 5/The Weaver.w"
	int w, h;
	text_stream *figname = Weaver__parse_dimensions(lst->classification.operand1, &w, &h);
	Trees__make_child(WeaveTree__video(tree, figname, w, h), state->ap);

}
#line 392 "inweb/literate-module/Chapter 5/The Weaver.w"
; continue;
	}

}
#line 301 "inweb/literate-module/Chapter 5/The Weaver.w"
;
			
{
#line 346 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (chunk->chunk_type == DEFINITION_LSCT) {
		if (lst == chunk->first_line) {
			
{
#line 629 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (state->kind_of_material != CODE_MATERIAL) {
		int will_be = CODE_MATERIAL;
		if (chunk->chunk_type == DEFINITION_LSCT) will_be = DEFINITION_MATERIAL;
		programming_language *pl = chunk->extract_language;
		if (pl == NULL) pl = WebStructure__section_language(S);
		if (will_be != CODE_MATERIAL) pl = NULL;
		if (ParagraphTags__is_tagged_with(LiterateSource__par_of_line(lst), TL_IS_4400)) {
			programming_language *prepl = Languages__find(wv->weave_web, TL_IS_4401);
			if (prepl) pl = prepl;
		}
		text_stream *note = NULL;
		if (Str__len(chunk->extract_to) > 0) {
			note = Str__new();
			WRITE_TO(note, "This is part of the extract file %S.", chunk->extract_to);
		}
		Weaver__change_material(tree, state, will_be, chunk->plainer, pl, note);
		state->line_break_pending = FALSE;
	}

}
#line 348 "inweb/literate-module/Chapter 5/The Weaver.w"
;
			int suppress = FALSE;
			text_stream *prefatory = NULL;
			if (chunk->metadata.minor == DEFINE_COMMAND_MINLC) prefatory = TL_IS_4393;
			else if (chunk->metadata.minor == ENUMERATE_COMMAND_MINLC) prefatory = TL_IS_4394;
			else if (chunk->metadata.minor == DEFAULT_COMMAND_MINLC) prefatory = TL_IS_4395;
			else if (chunk->metadata.minor == FORMAT_COMMAND_MINLC) prefatory = TL_IS_4396;
			else if (chunk->metadata.minor == SILENTLY_FORMAT_COMMAND_MINLC) suppress = TRUE;
			if (state->line_break_pending) {
				Trees__make_child(WeaveTree__vskip(tree, FALSE), state->ap);
				state->line_break_pending = FALSE;
			}
			if (suppress == FALSE) {
				tree_node *CL = WeaveTree__code_line(tree);
				Trees__make_child(CL, state->ap);
				if (Str__len(prefatory) > 0)
					Trees__make_child(WeaveTree__weave_defn_node(tree, prefatory, chunk->symbol_defined), CL);
				Weaver__weave_code_excerpt(tree, chunk->code_excerpt, CL, W, C, S, chunk, chunk->first_line, state, wv, WebStructure__section_language(S));
				Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
			}
		}
	} else {
		TEMPORARY_TEXT(matter)
		Str__copy(matter, LiterateSource__line_weaving_matter(lst));
		if (lst->classification.major == EXTRACT_MATTER_MAJLC) {
			
{
#line 629 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (state->kind_of_material != CODE_MATERIAL) {
		int will_be = CODE_MATERIAL;
		if (chunk->chunk_type == DEFINITION_LSCT) will_be = DEFINITION_MATERIAL;
		programming_language *pl = chunk->extract_language;
		if (pl == NULL) pl = WebStructure__section_language(S);
		if (will_be != CODE_MATERIAL) pl = NULL;
		if (ParagraphTags__is_tagged_with(LiterateSource__par_of_line(lst), TL_IS_4400)) {
			programming_language *prepl = Languages__find(wv->weave_web, TL_IS_4401);
			if (prepl) pl = prepl;
		}
		text_stream *note = NULL;
		if (Str__len(chunk->extract_to) > 0) {
			note = Str__new();
			WRITE_TO(note, "This is part of the extract file %S.", chunk->extract_to);
		}
		Weaver__change_material(tree, state, will_be, chunk->plainer, pl, note);
		state->line_break_pending = FALSE;
	}

}
#line 373 "inweb/literate-module/Chapter 5/The Weaver.w"
;
			
{
#line 593 "inweb/literate-module/Chapter 5/The Weaver.w"
	int suppress = FALSE;
	
{
#line 652 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (state->line_break_pending) {
		Trees__make_child(WeaveTree__vskip(tree, FALSE), state->ap);
		state->line_break_pending = FALSE;
	}
	if (Regexp__string_is_white_space(matter)) {
		state->line_break_pending = TRUE;
		suppress = TRUE;
	}

}
#line 594 "inweb/literate-module/Chapter 5/The Weaver.w"
;

	if (suppress == FALSE) {
		Str__rectify_indentation(matter, 4);

		TEMPORARY_TEXT(prefatory)
		TEMPORARY_TEXT(concluding_comment)
		if (FALSE) 
{
#line 665 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(part_before_comment)
	TEMPORARY_TEXT(part_within_comment)
	programming_language *pl = chunk->extract_language;
	if (pl == NULL) pl = WebStructure__section_language(S);
	if ((pl) && (LanguageMethods__parse_comment(pl,
		matter, part_before_comment, part_within_comment))) {
		Str__copy(matter, part_before_comment);
		Str__copy(concluding_comment, part_within_comment);
	}
	DISCARD_TEXT(part_before_comment)
	DISCARD_TEXT(part_within_comment)

}
#line 601 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		
{
#line 680 "inweb/literate-module/Chapter 5/The Weaver.w"
	if ((chunk->chunk_type == DEFINITION_LSCT) && (lst == chunk->first_line)) {
		if (chunk->metadata.minor == DEFINE_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4402);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == ENUMERATE_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4403);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == DEFAULT_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4404);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == FORMAT_COMMAND_MINLC) {
			Str__copy(prefatory, TL_IS_4405);
			Str__clear(matter);
			WRITE_TO(matter, "%S %S", chunk->symbol_defined, chunk->symbol_value);
		} else if (chunk->metadata.minor == SILENTLY_FORMAT_COMMAND_MINLC) {
			suppress = TRUE;
		}
	}

}
#line 602 "inweb/literate-module/Chapter 5/The Weaver.w"
;

		tree_node *CL = WeaveTree__code_line(tree);
		Trees__make_child(CL, state->ap);
		if (Str__len(prefatory) > 0)
			Trees__make_child(WeaveTree__weave_defn_node(tree, prefatory, NULL), CL);
		Str__clear(prefatory);

		
{
#line 703 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(OUT)
	int taken = LanguageMethods__weave_code_line(OUT, WebStructure__section_language(S), wv,
		W, C, S, L, matter, concluding_comment);
	if (taken) {
		tree_node *V = WeaveTree__verbatim(tree, OUT);
		Trees__make_child(V, CL);
	}
	DISCARD_TEXT(OUT)
	if (taken) suppress = TRUE;

}
#line 610 "inweb/literate-module/Chapter 5/The Weaver.w"
;

		if (suppress == FALSE) {
			TEMPORARY_TEXT(colouring)
			LanguageMethods__syntax_colour(WebStructure__section_language(S), wv, lst, matter, colouring,
				Pathnames__path_to_inweb());
			TextWeaver__source_code(tree, CL, matter, colouring, chunk->hyperlinked);
			DISCARD_TEXT(colouring)

			if (Str__len(concluding_comment) > 0)
				TextWeaver__comment_text_in_code(tree, CL, concluding_comment);
		}
		DISCARD_TEXT(concluding_comment)
		DISCARD_TEXT(prefatory)
	}

}
#line 374 "inweb/literate-module/Chapter 5/The Weaver.w"

		} else
			
{
#line 497 "inweb/literate-module/Chapter 5/The Weaver.w"
	
{
#line 509 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (chunk->chunk_type == QUOTATION_LSCT) {
		Trees__make_child(WeaveTree__display_line(tree, lst->classification.operand1), state->ap);
		continue;
	}

}
#line 497 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 518 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (Regexp__string_is_white_space(matter)) {
		if (lst->next_line) {
			match_results mr = Regexp__create_mr();
			if ((state->kind_of_material != CODE_MATERIAL) ||
				(Regexp__match(&mr, matter, U"\t|(%c*)|(%c*?)")))
				Trees__make_child(WeaveTree__vskip(tree, TRUE), state->ap);
			Regexp__dispose_of(&mr);
		}
		continue;
	}

}
#line 498 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 533 "inweb/literate-module/Chapter 5/The Weaver.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, matter, U"%(-...%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 2, TL_IS_4397), state->ap);
		Str__copy(matter, mr.exp[0]);
	} else if (Regexp__match(&mr, matter, U"%(...%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 1, TL_IS_4398), state->ap);
		Str__copy(matter, mr.exp[0]);
	} else if (Regexp__match(&mr, matter, U"%(-([a-zA-Z0-9*]+)%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 2, mr.exp[0]), state->ap);
		Str__copy(matter, mr.exp[1]);
	} else if (Regexp__match(&mr, matter, U"%(([a-zA-Z0-9*]+)%) (%c*)")) { 
		Weaver__change_material(tree, state, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
		Trees__make_child(WeaveTree__weave_item_node(tree, 1, mr.exp[0]), state->ap);
		Str__copy(matter, mr.exp[1]);
	}
	Regexp__dispose_of(&mr);

}
#line 499 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 557 "inweb/literate-module/Chapter 5/The Weaver.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, matter, U"\t|(%c*)|(%c*?)")) {
		TEMPORARY_TEXT(original)
		Weaver__change_material(tree, state, CODE_MATERIAL, FALSE, NULL, NULL);
 		Str__copy(original, mr.exp[0]);
		Str__copy(matter, mr.exp[1]);
		TEMPORARY_TEXT(colouring)
		for (int i=0; i<Str__len(original); i++) PUT_TO(colouring, PLAIN_COLOUR);
		tree_node *CL = WeaveTree__code_line(tree);
		Trees__make_child(CL, state->ap);
		TextWeaver__source_code(tree, CL, original, colouring, chunk->hyperlinked);
		DISCARD_TEXT(colouring)
		DISCARD_TEXT(original)
		Weaver__commentary_text(tree, wv, state->ap, matter);
		Regexp__dispose_of(&mr);
		continue;
	}
	Regexp__dispose_of(&mr);

}
#line 500 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	
{
#line 577 "inweb/literate-module/Chapter 5/The Weaver.w"
	if ((lst->footnote_text) && (lst->footnote_text != current_footnote)) {
		current_footnote = lst->footnote_text;
		Weaver__change_material(tree, state, FOOTNOTES_MATERIAL, FALSE, NULL, NULL);
		ls_footnote *F = lst->footnote_text;
		tree_node *FN = WeaveTree__footnote(tree, F->cue_text);
		Trees__make_child(FN, state->material_node);
		if (F->cued_already == FALSE) WebErrors__issue_at(TL_IS_4399, lst);
		state->ap = FN;
	}

}
#line 501 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	WRITE_TO(matter, "\n");
	Weaver__commentary_text(tree, wv, state->ap, matter);
	continue;

}
#line 376 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		DISCARD_TEXT(matter)
	}

}
#line 302 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		}
	}

}
#line 188 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	}
	Weaver__change_material(tree, state, ENDNOTES_MATERIAL, FALSE, NULL, NULL);
	if (Str__eq_insensitive(LiterateSource__par_title(par), TL_IS_4392))
		
{
#line 309 "inweb/literate-module/Chapter 5/The Weaver.w"
	Trees__make_child(WeaveTree__index_marker(tree, par), state->ap);

}
#line 192 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	Weaver__show_endnotes_on_previous_paragraph(tree, wv, state->ap, par);

}
#line 166 "inweb/literate-module/Chapter 5/The Weaver.w"
;

}
#line 75 "inweb/literate-module/Chapter 5/The Weaver.w"
;
					
{
#line 115 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (Str__len(wv->theme_match) == 0) {
		tree_node *F = WeaveTree__section_footer(tree, S);
		Trees__make_child(F, state->section_node);
	}

}
#line 76 "inweb/literate-module/Chapter 5/The Weaver.w"
;
				}
		}
	
{
#line 97 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (wv->theme_match == NULL) {
		if (last_heading != NULL) {
			tree_node *F = WeaveTree__chapter_footer(tree, last_heading);
			Trees__make_child(F, state->chapter_node);
		}
	}

}
#line 79 "inweb/literate-module/Chapter 5/The Weaver.w"
;
}

#line 437 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__weave_code_excerpt(heterogeneous_tree *tree, ls_code_excerpt *ex, tree_node *CL,
	ls_web *W, ls_chapter *C, ls_section *S, ls_chunk *chunk,
	ls_line *current_lst, weaver_state *state, weave_order *wv, programming_language *pl) {
	holon_splice *hs;
	LOOP_OVER_CODE_EXCERPT(hs, ex) {
		ls_line *lst = hs->line;
		if (LanguageMethods__skip_in_weaving(pl, wv, lst) == FALSE) {
			if (current_lst != lst) {
				current_lst = lst;
				CL = WeaveTree__code_line(tree);
				Trees__make_child(CL, state->ap);
			}
			wv->current_weave_line = lst;
			ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
			
{
#line 219 "inweb/literate-module/Chapter 5/The Weaver.w"
	switch (hs->type) {
		case CODE_LSHST: 
{
#line 249 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(matter)
	Str__copy(matter, hs->texts[0]);
	Str__rectify_indentation(matter, 4);
	text_stream *concluding_comment = NULL;
	int suppress = FALSE;
	
{
#line 703 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(OUT)
	int taken = LanguageMethods__weave_code_line(OUT, WebStructure__section_language(S), wv,
		W, C, S, L, matter, concluding_comment);
	if (taken) {
		tree_node *V = WeaveTree__verbatim(tree, OUT);
		Trees__make_child(V, CL);
	}
	DISCARD_TEXT(OUT)
	if (taken) suppress = TRUE;

}
#line 254 "inweb/literate-module/Chapter 5/The Weaver.w"
;

	if (suppress == FALSE) {
		TEMPORARY_TEXT(colouring)
		LanguageMethods__syntax_colour(WebStructure__section_language(S), wv, lst, matter, colouring,
			Pathnames__path_to_inweb());
		TextWeaver__source_code(tree, CL, matter, colouring, chunk->hyperlinked);
		DISCARD_TEXT(colouring)
	}

	DISCARD_TEXT(matter)

}
#line 220 "inweb/literate-module/Chapter 5/The Weaver.w"
; break;
		case EXPANSION_LSHST: 
{
#line 229 "inweb/literate-module/Chapter 5/The Weaver.w"
	Trees__make_child(WeaveTree__holon_usage(tree, hs->expansion, WebNotation__commentary_variation(wv->weave_web)), CL);

}
#line 221 "inweb/literate-module/Chapter 5/The Weaver.w"
; break;
		case COMMAND_LSHST: 
{
#line 232 "inweb/literate-module/Chapter 5/The Weaver.w"
	Trees__make_child(WeaveTree__tangler_command(tree, hs->texts[0]), CL);

}
#line 222 "inweb/literate-module/Chapter 5/The Weaver.w"
; break;
		case VERBATIM_LSHST: 
{
#line 235 "inweb/literate-module/Chapter 5/The Weaver.w"
	text_stream *matter = hs->texts[0];
	text_stream *concluding_comment = NULL;
	int suppress = FALSE;
	
{
#line 703 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(OUT)
	int taken = LanguageMethods__weave_code_line(OUT, WebStructure__section_language(S), wv,
		W, C, S, L, matter, concluding_comment);
	if (taken) {
		tree_node *V = WeaveTree__verbatim(tree, OUT);
		Trees__make_child(V, CL);
	}
	DISCARD_TEXT(OUT)
	if (taken) suppress = TRUE;

}
#line 238 "inweb/literate-module/Chapter 5/The Weaver.w"
;

	if (suppress == FALSE) {
		TEMPORARY_TEXT(colouring)
		LanguageMethods__syntax_colour(WebStructure__section_language(S), wv, lst, matter, colouring,
			Pathnames__path_to_inweb());
		TextWeaver__source_code(tree, CL, matter, colouring, chunk->hyperlinked);
		DISCARD_TEXT(colouring)
	}

}
#line 223 "inweb/literate-module/Chapter 5/The Weaver.w"
; break;
		case COMMENT_LSHST: 
{
#line 267 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (hs->comment_as_markdown) {
		Trees__make_child(WeaveTree__comment_in_holon(tree, hs->texts[0], hs->texts[1], hs->texts[2],
			hs->comment_as_markdown, WebNotation__commentary_variation(wv->weave_web)), CL);
	} else {
		TEMPORARY_TEXT(matter)
		WRITE_TO(matter, "%S%S%S", hs->texts[1], hs->texts[0], hs->texts[2]);
		Str__rectify_indentation(matter, 4);
		text_stream *concluding_comment = NULL;
		int suppress = FALSE;
		
{
#line 703 "inweb/literate-module/Chapter 5/The Weaver.w"
	TEMPORARY_TEXT(OUT)
	int taken = LanguageMethods__weave_code_line(OUT, WebStructure__section_language(S), wv,
		W, C, S, L, matter, concluding_comment);
	if (taken) {
		tree_node *V = WeaveTree__verbatim(tree, OUT);
		Trees__make_child(V, CL);
	}
	DISCARD_TEXT(OUT)
	if (taken) suppress = TRUE;

}
#line 276 "inweb/literate-module/Chapter 5/The Weaver.w"
;

		if (suppress == FALSE) {
			TEMPORARY_TEXT(colouring)
			LanguageMethods__syntax_colour(WebStructure__section_language(S), wv, lst, matter, colouring,
				Pathnames__path_to_inweb());
			TextWeaver__source_code(tree, CL, matter, colouring, chunk->hyperlinked);
			DISCARD_TEXT(colouring)
		}
		DISCARD_TEXT(matter)
	}

}
#line 224 "inweb/literate-module/Chapter 5/The Weaver.w"
; break;
		default: internal_error("unimplemented holon splice type");
	}

}
#line 451 "inweb/literate-module/Chapter 5/The Weaver.w"
;
		}
	}
}

#line 463 "inweb/literate-module/Chapter 5/The Weaver.w"
text_stream *Weaver__parse_dimensions(text_stream *item, int *w, int *h) {
	*w = -1; *h = -1;
	text_stream *use = item;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, item, U"(%c+) at (%d+) by (%d+)")) {
		*w = Str__atoi(mr.exp[1], 0);
		*h = Str__atoi(mr.exp[2], 0);
		use = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, item, U"(%c+) at height (%d+)")) {
		*h = Str__atoi(mr.exp[1], 0);
		use = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, item, U"(%c+) at width (%d+)")) {
		*w = Str__atoi(mr.exp[1], 0);
		use = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, item, U"(%c+) at (%d+)cm by (%d+)cm")) {
		*w = POINTS_PER_CM*Str__atoi(mr.exp[1], 0);
		*h = POINTS_PER_CM*Str__atoi(mr.exp[2], 0);
		use = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, item, U"(%c+) at height (%d+)cm")) {
		*h = POINTS_PER_CM*Str__atoi(mr.exp[1], 0);
		use = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, item, U"(%c+) at width (%d+)cm")) {
		*w = POINTS_PER_CM*Str__atoi(mr.exp[1], 0);
		use = Str__duplicate(mr.exp[0]);
	}
	Regexp__dispose_of(&mr);
	return use;
}

#line 718 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__show_endnotes_on_previous_paragraph(heterogeneous_tree *tree,
	weave_order *wv, tree_node *ap, ls_paragraph *par) {
	tree_node *body = ap;
	if (ParagraphTags__is_tagged_with(par, TL_IS_4406))
		
{
#line 736 "inweb/literate-module/Chapter 5/The Weaver.w"
	tree_node *E = WeaveTree__endnote(tree);
	Trees__make_child(E, body); ap = E;
	TextWeaver__commentary_text(tree, ap, TL_IS_4407);
	TEMPORARY_TEXT(url)
	int ext = FALSE;
	if (Colonies__resolve_reference_in_weave(wv->weave_colony, url, NULL, wv->weave_to,
		TL_IS_4408, wv->weave_web, NULL, &ext))
		Trees__make_child(WeaveTree__url(tree, url, TL_IS_4409, ext), ap);
	else
		TextWeaver__commentary_text(tree, ap, TL_IS_4410);
	DISCARD_TEXT(url)
	TextWeaver__commentary_text(tree, ap, TL_IS_4411);

}
#line 722 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	IfdefTags__show_endnote_on_ifdefs(tree, ap, par);
	if (LiterateSource__par_contains_named_holon(par))
		
{
#line 750 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (par->holon) {
		ls_section *we_are_in = par->owning_unit->owning_section;
		tree_node *E = WeaveTree__endnote(tree);
		Trees__make_child(E, body); ap = E;
		TextWeaver__commentary_text(tree, ap, TL_IS_4412);
		int ct = 0;
		holon_usage *mu;
		LOOP_OVER_LINKED_LIST(mu, holon_usage, par->holon->holon_usages)
			ct++;
		int at = LinkedLists__len(par->holon->addenda);
		if (at > 0) {
			TextWeaver__commentary_text(tree, ap, TL_IS_4413);
			ls_holon *holon;
			int k = 0;
			LOOP_OVER_LINKED_LIST(holon, ls_holon, par->holon->addenda) {
				if (k > 0) {
					if (k < at-1) TextWeaver__commentary_text(tree, ap, TL_IS_4414);
					else TextWeaver__commentary_text(tree, ap, TL_IS_4415);
				}
				Trees__make_child(WeaveTree__locale(tree,
					holon->corresponding_chunk->owner, NULL, we_are_in), ap);
				k++;
			}
		}
		if (par->holon->addendum_to) {
			if (at > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4416);
			TextWeaver__commentary_text(tree, ap, TL_IS_4417);
			Trees__make_child(WeaveTree__locale(tree,
				par->holon->addendum_to->corresponding_chunk->owner, NULL, we_are_in), ap);
		} else if (ct == 0) {
			if (par->holon->file_form) {
				if (at > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4418);
				TextWeaver__commentary_text(tree, ap, TL_IS_4419);
			} else if (par->holon->webwide == FALSE) {
				if (at > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4420);
				TextWeaver__commentary_text(tree, ap, TL_IS_4421);
			}
		} else {
			if (at > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4422);
			int k = 0, used_flag = FALSE;
			holon_usage *mu;
			LOOP_OVER_LINKED_LIST(mu, holon_usage, par->holon->holon_usages)
				if (par != mu->used_in_paragraph) {
					if (used_flag) {
						if (k < ct-1) TextWeaver__commentary_text(tree, ap, TL_IS_4423);
						else TextWeaver__commentary_text(tree, ap, TL_IS_4424);
					} else {
						TextWeaver__commentary_text(tree, ap, TL_IS_4425);
					}
					Trees__make_child(WeaveTree__locale(tree, mu->used_in_paragraph, NULL, we_are_in), ap);
					used_flag = TRUE; k++;
					switch (mu->multiplicity) {
						case 1: break;
						case 2: TextWeaver__commentary_text(tree, ap, TL_IS_4426); break;
						case 3: TextWeaver__commentary_text(tree, ap, TL_IS_4427); break;
						case 4: TextWeaver__commentary_text(tree, ap, TL_IS_4428); break;
						case 5: TextWeaver__commentary_text(tree, ap, TL_IS_4429); break;
						default: {
							TEMPORARY_TEXT(mt)
							WRITE_TO(mt, " (%d times)", mu->multiplicity);
							TextWeaver__commentary_text(tree, ap, mt);
							DISCARD_TEXT(mt)
							break;
						}
					}
				}
		}
	}
	TextWeaver__commentary_text(tree, ap, TL_IS_4430);

}
#line 725 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	language_function *fn;
	ls_paragraph_analysis *P = (ls_paragraph_analysis *) par->analysis_ref;
	LOOP_OVER_LINKED_LIST(fn, language_function, P->functions)
		
{
#line 821 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (fn->usage_described == FALSE)
		Weaver__show_function_usage(tree, wv, ap, par, fn, FALSE);

}
#line 729 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	language_type *st;
	LOOP_OVER_LINKED_LIST(st, language_type, P->structures)
		
{
#line 825 "inweb/literate-module/Chapter 5/The Weaver.w"
	tree_node *E = WeaveTree__endnote(tree);
	Trees__make_child(E, body); ap = E;
	TextWeaver__commentary_text(tree, ap, TL_IS_4431);
	TextWeaver__commentary_text(tree, ap, st->structure_name);

	ls_section *S;
	LOOP_OVER(S, ls_section) S->scratch_flag = FALSE;
	structure_element *elt;
	LOOP_OVER_LINKED_LIST(elt, structure_element, st->elements) {
		hash_table_entry *hte =
			CodeAnalysis__find_hash_entry_for_section(elt->element_created_at,
				elt->element_name, FALSE);
		if (hte) {
			hash_table_entry_usage *hteu;
			LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages)
				if (hteu->form_of_usage & ELEMENT_ACCESS_USAGE)
					LiterateSource__section_of_par(hteu->usage_recorded_at)->scratch_flag = TRUE;
		}
	}

	int usage_count = 0, external = 0;
	LOOP_OVER(S, ls_section)
		if (S->scratch_flag) {
			usage_count++;
			if (S != LiterateSource__section_of_par(par)) external++;
		}
	if (external == 0) TextWeaver__commentary_text(tree, ap, TL_IS_4432);
	else {
		TextWeaver__commentary_text(tree, ap, TL_IS_4433);
		int c = 0;
		LOOP_OVER(S, ls_section)
			if ((S->scratch_flag) && (S != LiterateSource__section_of_par(par))) {
				if (c++ > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4434);
				TextWeaver__commentary_text(tree, ap, WebRanges__of(S));
			}
		if (LiterateSource__section_of_par(par)->scratch_flag) TextWeaver__commentary_text(tree, ap, TL_IS_4435);
	}
	TextWeaver__commentary_text(tree, ap, TL_IS_4436);

}
#line 732 "inweb/literate-module/Chapter 5/The Weaver.w"
;
}

#line 865 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__show_function_usage(heterogeneous_tree *tree, weave_order *wv,
	tree_node *ap, ls_paragraph *par, language_function *fn, int as_list) {
	tree_node *body = ap;
	fn->usage_described = TRUE;
	hash_table_entry *hte =
		CodeAnalysis__find_hash_entry_for_section(fn->function_section,
			fn->function_name, FALSE);
	if (as_list == FALSE) {
		tree_node *E = WeaveTree__endnote(tree);
		Trees__make_child(E, body); ap = E;
		TextWeaver__commentary_text(tree, ap, TL_IS_4437);
		TextWeaver__commentary_text(tree, ap, fn->function_name);
	}
	int used_flag = FALSE;
	hash_table_entry_usage *hteu = NULL;
	ls_section *last_cited_in = NULL;
	int count_under = 0;
	LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages)
		if ((par != hteu->usage_recorded_at) &&
			(LiterateSource__section_of_par(par) == LiterateSource__section_of_par(hteu->usage_recorded_at)))
			
{
#line 904 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (as_list == FALSE) {
		if (used_flag == FALSE) TextWeaver__commentary_text(tree, ap, TL_IS_4442);
	}
	used_flag = TRUE;
	ls_section *S = LiterateSource__section_of_par(hteu->usage_recorded_at);
	if ((S != last_cited_in) && (S != LiterateSource__section_of_par(par))) {
		count_under = 0;
		if (last_cited_in) {
			if (as_list == FALSE) {
				if (last_cited_in != LiterateSource__section_of_par(par)) TextWeaver__commentary_text(tree, ap, TL_IS_4443);
				else TextWeaver__commentary_text(tree, ap, TL_IS_4444);
			} else {
				Trees__make_child(WeaveTree__linebreak(tree), ap);
			}
		}
		TextWeaver__commentary_text(tree, ap, LiterateSource__section_of_par(hteu->usage_recorded_at)->sect_title);
		if (as_list == FALSE) TextWeaver__commentary_text(tree, ap, TL_IS_4445);
		else TextWeaver__commentary_text(tree, ap, TL_IS_4446);
	}
	if (count_under++ > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4447);
	Trees__make_child(WeaveTree__locale(tree, hteu->usage_recorded_at, NULL, S), ap);
	last_cited_in = LiterateSource__section_of_par(hteu->usage_recorded_at);

}
#line 885 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	LOOP_OVER_LINKED_LIST(hteu, hash_table_entry_usage, hte->usages)
		if (LiterateSource__section_of_par(par) != LiterateSource__section_of_par(hteu->usage_recorded_at))
			
{
#line 904 "inweb/literate-module/Chapter 5/The Weaver.w"
	if (as_list == FALSE) {
		if (used_flag == FALSE) TextWeaver__commentary_text(tree, ap, TL_IS_4442);
	}
	used_flag = TRUE;
	ls_section *S = LiterateSource__section_of_par(hteu->usage_recorded_at);
	if ((S != last_cited_in) && (S != LiterateSource__section_of_par(par))) {
		count_under = 0;
		if (last_cited_in) {
			if (as_list == FALSE) {
				if (last_cited_in != LiterateSource__section_of_par(par)) TextWeaver__commentary_text(tree, ap, TL_IS_4443);
				else TextWeaver__commentary_text(tree, ap, TL_IS_4444);
			} else {
				Trees__make_child(WeaveTree__linebreak(tree), ap);
			}
		}
		TextWeaver__commentary_text(tree, ap, LiterateSource__section_of_par(hteu->usage_recorded_at)->sect_title);
		if (as_list == FALSE) TextWeaver__commentary_text(tree, ap, TL_IS_4445);
		else TextWeaver__commentary_text(tree, ap, TL_IS_4446);
	}
	if (count_under++ > 0) TextWeaver__commentary_text(tree, ap, TL_IS_4447);
	Trees__make_child(WeaveTree__locale(tree, hteu->usage_recorded_at, NULL, S), ap);
	last_cited_in = LiterateSource__section_of_par(hteu->usage_recorded_at);

}
#line 888 "inweb/literate-module/Chapter 5/The Weaver.w"
;
	if (used_flag == FALSE) {
		if (as_list == FALSE) {
			TextWeaver__commentary_text(tree, ap, TL_IS_4438);
		} else {
			TextWeaver__commentary_text(tree, ap, TL_IS_4439);
		}
	}
	if (as_list == FALSE) {
		if ((last_cited_in != LiterateSource__section_of_par(par)) && (last_cited_in))
			TextWeaver__commentary_text(tree, ap, TL_IS_4440);
		TextWeaver__commentary_text(tree, ap, TL_IS_4441);
	}
}

#line 930 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__weave_subheading(heterogeneous_tree *tree, weave_order *wv,
	tree_node *ap, text_stream *text) {
	tree_node *D = WeaveTree__subheading(tree, text);
	Trees__make_child(D, ap);
}

#line 936 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__weave_subsubheading(heterogeneous_tree *tree, weave_order *wv,
	tree_node *ap, text_stream *text) {
	tree_node *D = WeaveTree__subsubheading(tree, text);
	Trees__make_child(D, ap);
}

#line 942 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__change_material(heterogeneous_tree *tree,
	weaver_state *state, int new_material, int plainly, programming_language *pl,
	text_stream *note) {
	if (state->kind_of_material != new_material) {
		tree_node *D = WeaveTree__material(tree, new_material, plainly, pl, note);
		if (state->carousel_node) Trees__make_child(D, state->carousel_node);
		else Trees__make_child(D, state->para_node);
		state->material_node = D;
		state->ap = D;
		state->kind_of_material = new_material;
	}
}

#line 955 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__change_material_for_para(heterogeneous_tree *tree, weaver_state *state) {
	tree_node *D = WeaveTree__material(tree, COMMENTARY_MATERIAL, FALSE, NULL, NULL);
	Trees__make_child(D, state->para_node);
	state->material_node = D;
	state->ap = D;
	state->kind_of_material = COMMENTARY_MATERIAL;
}

#line 963 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__figure(heterogeneous_tree *tree, weave_order *wv,
	tree_node *ap, text_stream *figname, text_stream *alt_text, int w, int h) {
	tree_node *F = WeaveTree__figure(tree, figname, alt_text, w, h);
	Trees__make_child(F, ap);
}

#line 969 "inweb/literate-module/Chapter 5/The Weaver.w"
void Weaver__commentary_text(heterogeneous_tree *tree, weave_order *wv,
	tree_node *ap, text_stream *matter) {
	TextWeaver__commentary_text(tree, ap, matter);
}

#line 979 "inweb/literate-module/Chapter 5/The Weaver.w"
int Weaver__weave_table_of_contents(heterogeneous_tree *tree,
	tree_node *ap, ls_section *S, text_stream *tag) {
	int noteworthy = 0;
	for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
		if (Str__len(LiterateSource__par_title(par)) > 0)
			if (ParagraphTags__is_tagged_with(par, tag))
				noteworthy++;
	if (noteworthy == 0) return FALSE;

	tree_node *TOC = WeaveTree__table_of_contents(tree, WebRanges__of(S));
	Trees__make_child(TOC, ap);
	for (ls_paragraph *par = S->literate_source->first_par; par; par = par->next_par)
		if (Str__len(LiterateSource__par_title(par)) > 0)
			if (ParagraphTags__is_tagged_with(par, tag)) {
				TEMPORARY_TEXT(loc)
				WRITE_TO(loc, "%S%S", LiterateSource__par_ornament(par), par->paragraph_number);
				Trees__make_child(
					WeaveTree__contents_line(tree, loc,
						par->titling.operand1, par), TOC);
				DISCARD_TEXT(loc)
			}
	return TRUE;
}

#line 15 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
void TextWeaver__commentary_text(heterogeneous_tree *tree, tree_node *ap, text_stream *matter) {
	TextWeaver__commentary_r(tree, ap, matter, FALSE, FALSE);
}
void TextWeaver__comment_text_in_code(heterogeneous_tree *tree, tree_node *ap, text_stream *matter) {
	TextWeaver__commentary_r(tree, ap, matter, FALSE, TRUE);
}

#line 22 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
void TextWeaver__commentary_r(heterogeneous_tree *tree, tree_node *ap, text_stream *matter,
	int within, int in_code) {
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	weave_order *wv = C->wv;
	text_stream *code_in_comments_notation = TL_IS_4448;
	
{
#line 51 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	for (int i=0; i < Str__len(matter); i++) {
		if (Str__get_at(matter, i) == '\\') i += Str__len(code_in_comments_notation) - 1;
		else if (Str__includes_at(matter, i, code_in_comments_notation)) {
			TEMPORARY_TEXT(before)
			Str__copy(before, matter); Str__truncate(before, i);
			TEMPORARY_TEXT(after)
			Str__substr(after, Str__at(matter,
				i + Str__len(code_in_comments_notation)), Str__end(matter));
			TextWeaver__commentary_r(tree, ap, before, within, in_code);
			TextWeaver__commentary_r(tree, ap, after, (within)?FALSE:TRUE, in_code);
			DISCARD_TEXT(before)
			DISCARD_TEXT(after)
			return;
		}
	}

}
#line 27 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;

	if (Conventions__get_int(wv->weave_web, TEX_NOTATION_LSCONVENTION)) {
		int display_flag = TRUE;
		text_stream *tex_notation = TL_IS_4449;
		if (Str__ne(tex_notation, TL_IS_4450)) 
{
#line 99 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	int N = Str__len(tex_notation);
	for (int i=0; i < Str__len(matter); i++) {
		if ((within == FALSE) && (Str__includes_at(matter, i, tex_notation))) {
			int j = i + N;
			while (j < Str__len(matter)) {
				if (Str__includes_at(matter, j, tex_notation)) {
					int allow = FALSE;
					TEMPORARY_TEXT(before)
					TEMPORARY_TEXT(maths)
					TEMPORARY_TEXT(after)
					Str__substr(before, Str__start(matter), Str__at(matter, i));
					Str__substr(maths, Str__at(matter, i + N), Str__at(matter, j));
					Str__substr(after, Str__at(matter, j + N), Str__end(matter));
					TextWeaver__commentary_r(tree, ap, before, within, in_code);
					Trees__make_child(WeaveTree__mathematics(tree, maths, display_flag), ap);
					TextWeaver__commentary_r(tree, ap, after, within, in_code);
					allow = TRUE;
					DISCARD_TEXT(before)
					DISCARD_TEXT(maths)
					DISCARD_TEXT(after)
					if (allow) return;
				}
				j++;
			}
		}
	}

}
#line 32 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
		display_flag = FALSE;
		tex_notation = TL_IS_4451;
		if (Str__ne(tex_notation, TL_IS_4452)) 
{
#line 99 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	int N = Str__len(tex_notation);
	for (int i=0; i < Str__len(matter); i++) {
		if ((within == FALSE) && (Str__includes_at(matter, i, tex_notation))) {
			int j = i + N;
			while (j < Str__len(matter)) {
				if (Str__includes_at(matter, j, tex_notation)) {
					int allow = FALSE;
					TEMPORARY_TEXT(before)
					TEMPORARY_TEXT(maths)
					TEMPORARY_TEXT(after)
					Str__substr(before, Str__start(matter), Str__at(matter, i));
					Str__substr(maths, Str__at(matter, i + N), Str__at(matter, j));
					Str__substr(after, Str__at(matter, j + N), Str__end(matter));
					TextWeaver__commentary_r(tree, ap, before, within, in_code);
					Trees__make_child(WeaveTree__mathematics(tree, maths, display_flag), ap);
					TextWeaver__commentary_r(tree, ap, after, within, in_code);
					allow = TRUE;
					DISCARD_TEXT(before)
					DISCARD_TEXT(maths)
					DISCARD_TEXT(after)
					if (allow) return;
				}
				j++;
			}
		}
	}

}
#line 35 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
	}

	text_stream *xref_notation = TL_IS_4453;
	
{
#line 151 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	int N = Str__len(xref_notation);
	for (int i=0; i < Str__len(matter); i++) {
		if ((within == FALSE) && (Str__includes_at(matter, i, xref_notation)) &&
			((i == 0) || (TextWeaver__boundary_character(TRUE,
				Str__get_at(matter, i-1))))) {
			int j = i + N+1;
			while (j < Str__len(matter)) {
				if ((Str__includes_at(matter, j, xref_notation)) &&
					(TextWeaver__boundary_character(FALSE,
						Str__get_at(matter, j+Str__len(xref_notation))))) {
					int allow = FALSE;
					TEMPORARY_TEXT(before)
					TEMPORARY_TEXT(reference)
					TEMPORARY_TEXT(after)
					Str__substr(before, Str__start(matter), Str__at(matter, i));
					Str__substr(reference, Str__at(matter, i + N), Str__at(matter, j));
					Str__substr(after, Str__at(matter, j + N), Str__end(matter));
					
{
#line 180 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	TEMPORARY_TEXT(url)
	TEMPORARY_TEXT(title)
	int ext = FALSE;
	if (Colonies__resolve_reference_in_weave(wv->weave_colony,
		url, title, wv->weave_to, reference,
		wv->weave_web, wv->current_weave_line, &ext)) {
		TextWeaver__commentary_r(tree, ap, before, within, in_code);
		Trees__make_child(WeaveTree__url(tree, url, title, ext), ap);
		TextWeaver__commentary_r(tree, ap, after, within, in_code);
		allow = TRUE;
	}
	DISCARD_TEXT(url)
	DISCARD_TEXT(title)

}
#line 168 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
					DISCARD_TEXT(before)
					DISCARD_TEXT(reference)
					DISCARD_TEXT(after)
					if (allow) return;
				}
				j++;
			}
		}
	}

}
#line 39 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;

	if (within) {
		TextWeaver__inline_code_fragment(tree, ap, matter);
	} else {
		
{
#line 68 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	for (int i=0; i < Str__len(matter); i++) {
		if ((Str__includes_at(matter, i, TL_IS_4454)) ||
				(Str__includes_at(matter, i, TL_IS_4455))) {
			TEMPORARY_TEXT(before)
			Str__copy(before, matter); Str__truncate(before, i);
			TEMPORARY_TEXT(after)
			Str__substr(after, Str__at(matter, i), Str__end(matter));
			match_results mr = Regexp__create_mr();
			if (Regexp__match(&mr, after, U"(https*://%C+)(%c*)")) {
				while (TextWeaver__boundary_character(FALSE, Str__get_last_char(mr.exp[0]))) {
					inchar32_t c = Str__get_last_char(mr.exp[0]);
					Str__delete_last_character(mr.exp[0]);
					TEMPORARY_TEXT(longer)
					WRITE_TO(longer, "%c%S", c, mr.exp[1]);
					Str__clear(mr.exp[1]);
					Str__copy(mr.exp[1], longer);
					DISCARD_TEXT(longer)
				}
				TextWeaver__commentary_r(tree, ap, before, within, in_code);
				Trees__make_child(WeaveTree__url(tree, mr.exp[0], mr.exp[0], TRUE), ap);
				TextWeaver__commentary_r(tree, ap, mr.exp[1], within, in_code);
				Regexp__dispose_of(&mr);
				return;
			}
			Regexp__dispose_of(&mr);
			DISCARD_TEXT(before)
			DISCARD_TEXT(after)
		}
	}

}
#line 44 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
		
{
#line 127 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	TEMPORARY_TEXT(before)
	TEMPORARY_TEXT(cue)
	TEMPORARY_TEXT(after)
	int allow = FALSE;
	if (LiterateSource__detect_footnote(wv->weave_web->web_notation,
			matter, before, cue, after)) {
		ls_footnote *F = LiterateSource__find_footnote_in_para(
			LiterateSource__par_of_line(wv->current_weave_line), cue);
		if (F) {
			F->cued_already = TRUE;
			allow = TRUE;
			TextWeaver__commentary_r(tree, ap, before, within, in_code);
			Trees__make_child(WeaveTree__footnote_cue(tree, F->cue_text), ap);
			TextWeaver__commentary_r(tree, ap, after, within, in_code);
		} else {
			WebErrors__issue_at(TL_IS_4456, wv->current_weave_line);
		}
	}
	DISCARD_TEXT(before)
	DISCARD_TEXT(cue)
	DISCARD_TEXT(after)
	if (allow) return;

}
#line 45 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
		TextWeaver__commentary_fragment(tree, ap, matter, in_code);
	}
}

#line 202 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
int TextWeaver__boundary_character(int before, inchar32_t c) {
	if (c == 0) return TRUE;
	if (Characters__is_whitespace(c)) return TRUE;
	if ((c == '.') || (c == ',') || (c == '!') || (c == '?') || (c == ';') ||
		(c == '(')|| (c == ')')) return TRUE;
	if ((before == FALSE) && (c == ':')) return TRUE;
	return FALSE;
}

#line 212 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
void TextWeaver__commentary_fragment(heterogeneous_tree *tree, tree_node *ap,
	text_stream *fragment, int in_code) {
	if (Str__len(fragment) > 0)
		Trees__make_child(WeaveTree__commentary(tree, fragment, in_code), ap);
}

#line 218 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
void TextWeaver__inline_code_fragment(heterogeneous_tree *tree, tree_node *ap, text_stream *fragment) {
	tree_node *I = WeaveTree__inline(tree);
	Trees__make_child(I, ap);
	TEMPORARY_TEXT(colouring)
	for (int i=0; i< Str__len(fragment); i++) PUT_TO(colouring, EXTRACT_COLOUR);
	tree_node *SC = WeaveTree__source_code(tree, fragment, colouring);
	DISCARD_TEXT(colouring)
	Trees__make_child(SC, I);
}

#line 231 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
void TextWeaver__source_code(heterogeneous_tree *tree, tree_node *ap,
	text_stream *matter, text_stream *colouring, int linked) {
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	weave_order *wv = C->wv;
	Str__truncate(colouring, Str__len(matter));
	int from = 0;
	for (int i=0; i < Str__len(matter); i++) {
		if (linked) {
			
{
#line 263 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	if ((Str__includes_at(matter, i, TL_IS_4459)) ||
		(Str__includes_at(matter, i, TL_IS_4460))) {
		TEMPORARY_TEXT(after)
		Str__substr(after, Str__at(matter, i), Str__end(matter));
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, after, U"(https*://%C+)(%c*)")) {
			tree_node *U = WeaveTree__url(tree, mr.exp[0], mr.exp[0], TRUE);
			TextWeaver__source_code_piece(tree, ap, matter, colouring, from, i);
			Trees__make_child(U, ap);
			i += Str__len(mr.exp[0]);
			from = i;
		}
		DISCARD_TEXT(after)
	}

}
#line 239 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
			text_stream *xref_notation = Bibliographic__get_datum(wv->weave_web,
				TL_IS_4457);
			if (Str__ne(xref_notation, TL_IS_4458))
				
{
#line 279 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	int N = Str__len(xref_notation);
	if ((Str__includes_at(matter, i, xref_notation))) {
		int j = i + N+1;
		while (j < Str__len(matter)) {
			if (Str__includes_at(matter, j, xref_notation)) {
				TEMPORARY_TEXT(reference)
				Str__substr(reference, Str__at(matter, i + N), Str__at(matter, j));
				
{
#line 295 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	TEMPORARY_TEXT(url)
	TEMPORARY_TEXT(title)
	int ext = FALSE;
	if (Colonies__resolve_reference_in_weave(wv->weave_colony,
		url, title, wv->weave_to, reference,
		wv->weave_web, wv->current_weave_line, &ext)) {
		tree_node *U = WeaveTree__url(tree, url, title, ext);
		TextWeaver__source_code_piece(tree, ap, matter, colouring, from, i);
		Trees__make_child(U, ap);
		i = j + N;
		from = i;
	}
	DISCARD_TEXT(url)
	DISCARD_TEXT(title)

}
#line 286 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
				DISCARD_TEXT(reference)
				break;
			}
			j++;
		}
	}

}
#line 243 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
		}
		if ((Str__get_at(colouring, i) == FUNCTION_COLOUR) &&
			(LiterateSource__is_text_extract_chunk(wv->current_weave_line->owning_chunk) == FALSE)) {
			TEMPORARY_TEXT(fname)
			int j = i;
			while (Str__get_at(colouring, j) == FUNCTION_COLOUR)
				PUT_TO(fname, Str__get_at(matter, j++));
			if (CodeAnalysis__is_reserved_word_for_section(
				LiterateSource__section_of_line(wv->current_weave_line), fname, FUNCTION_COLOUR))
				
{
#line 311 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
	language_function *fn = CodeAnalysis__get_function(
		LiterateSource__section_of_line(wv->current_weave_line), fname, FUNCTION_COLOUR);
	if (fn) {
		ls_paragraph *par = Functions__declaration_lsparagraph(fn);
		if (wv->current_weave_line == fn->function_header_at) {
			if (fn->usage_described == FALSE) {
				TextWeaver__source_code_piece(tree, ap, matter, colouring, from, i);
				tree_node *FD = WeaveTree__function_defn(tree, fn);
				Trees__make_child(FD, ap);
				Weaver__show_function_usage(tree, wv, FD, par, fn, TRUE);
				i += Str__len(fname) - 1;
				from = i+1;
			}
		} else {
			TextWeaver__source_code_piece(tree, ap, matter, colouring, from, i);
			TEMPORARY_TEXT(url)
			Colonies__paragraph_URL(url, par, wv->weave_to, wv->weave_colony);
			tree_node *U = WeaveTree__function_usage(tree, url, fn);
			Trees__make_child(U, ap);
			i += Str__len(fname) - 1;
			from = i+1;
		}
	}

}
#line 253 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
;
			DISCARD_TEXT(fname)
		}

	}
	if (from < Str__len(matter))
		TextWeaver__source_code_piece(tree, ap, matter, colouring, from, Str__len(matter));
}

#line 336 "inweb/literate-module/Chapter 5/The Weaver of Text.w"
void TextWeaver__source_code_piece(heterogeneous_tree *tree, tree_node *ap,
	text_stream *matter, text_stream *colouring, int from, int to) {
	if (to > from) {
		TEMPORARY_TEXT(m)
		TEMPORARY_TEXT(c)
		Str__substr(m, Str__at(matter, from), Str__at(matter, to));
		Str__substr(c, Str__at(colouring, from), Str__at(colouring, to));
		tree_node *SC = WeaveTree__source_code(tree, m, c);
		Trees__make_child(SC, ap);
		DISCARD_TEXT(m)
		DISCARD_TEXT(c)
	}
}

#line 246 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_type *weave_tree_type = NULL;
tree_node_type *weave_document_node_type = NULL;
tree_node_type *weave_head_node_type = NULL;
tree_node_type *weave_body_node_type = NULL;
tree_node_type *weave_tail_node_type = NULL;
tree_node_type *weave_chapter_header_node_type = NULL;
tree_node_type *weave_chapter_footer_node_type = NULL;
tree_node_type *weave_section_header_node_type = NULL;
tree_node_type *weave_section_footer_node_type = NULL;
tree_node_type *weave_section_purpose_node_type = NULL;
tree_node_type *weave_verbatim_node_type = NULL;
tree_node_type *weave_subheading_node_type = NULL;
tree_node_type *weave_subsubheading_node_type = NULL;
tree_node_type *weave_bar_node_type = NULL;
tree_node_type *weave_pagebreak_node_type = NULL;
tree_node_type *weave_linebreak_node_type = NULL;
tree_node_type *weave_paragraph_heading_node_type = NULL;
tree_node_type *weave_endnote_node_type = NULL;
tree_node_type *weave_figure_node_type = NULL;
tree_node_type *weave_extract_node_type = NULL;
tree_node_type *weave_audio_node_type = NULL;
tree_node_type *weave_video_node_type = NULL;
tree_node_type *weave_download_node_type = NULL;
tree_node_type *weave_material_node_type = NULL;
tree_node_type *weave_embed_node_type = NULL;
tree_node_type *weave_holon_usage_node_type = NULL;
tree_node_type *weave_tangler_command_node_type = NULL;
tree_node_type *weave_vskip_node_type = NULL;
tree_node_type *weave_chapter_node_type = NULL;
tree_node_type *weave_section_node_type = NULL;
tree_node_type *weave_holon_declaration_node_type = NULL;
tree_node_type *weave_code_line_node_type = NULL;
tree_node_type *weave_function_usage_node_type = NULL;
tree_node_type *weave_commentary_node_type = NULL;
tree_node_type *weave_carousel_slide_node_type = NULL;
tree_node_type *weave_toc_node_type = NULL;
tree_node_type *weave_toc_line_node_type = NULL;
tree_node_type *weave_chapter_title_page_node_type = NULL;
tree_node_type *weave_defn_node_type = NULL;
tree_node_type *weave_source_code_node_type = NULL;
tree_node_type *weave_comment_in_holon_node_type = NULL;
tree_node_type *weave_url_node_type = NULL;
tree_node_type *weave_footnote_cue_node_type = NULL;
tree_node_type *weave_begin_footnote_text_node_type = NULL;
tree_node_type *weave_display_line_node_type = NULL;
tree_node_type *weave_function_defn_node_type = NULL;
tree_node_type *weave_item_node_type = NULL;
tree_node_type *weave_grammar_index_node_type = NULL;
tree_node_type *weave_inline_node_type = NULL;
tree_node_type *weave_locale_node_type = NULL;
tree_node_type *weave_maths_node_type = NULL;
tree_node_type *weave_markdown_node_type = NULL;
tree_node_type *weave_index_marker_node_type = NULL;

#line 300 "inweb/literate-module/Chapter 5/Weave Tree.w"
heterogeneous_tree *WeaveTree__new_tree(weave_order *wv, int footnotes_present) {
	if (weave_tree_type == NULL) {
		weave_tree_type = Trees__new_type(TL_IS_4461, NULL);
		weave_document_node_type =
			Trees__new_node_type(TL_IS_4462, weave_document_node_CLASS, NULL);
		weave_head_node_type =
			Trees__new_node_type(TL_IS_4463, weave_head_node_CLASS, NULL);
		weave_body_node_type =
			Trees__new_node_type(TL_IS_4464, weave_body_node_CLASS, NULL);
		weave_tail_node_type =
			Trees__new_node_type(TL_IS_4465, weave_tail_node_CLASS, NULL);
		weave_chapter_footer_node_type =
			Trees__new_node_type(TL_IS_4466, weave_chapter_footer_node_CLASS, NULL);
		weave_chapter_header_node_type =
			Trees__new_node_type(TL_IS_4467, weave_chapter_header_node_CLASS, NULL);
		weave_section_footer_node_type =
			Trees__new_node_type(TL_IS_4468, weave_section_footer_node_CLASS, NULL);
		weave_section_header_node_type =
			Trees__new_node_type(TL_IS_4469, weave_section_header_node_CLASS, NULL);
		weave_section_purpose_node_type =
			Trees__new_node_type(TL_IS_4470, weave_section_purpose_node_CLASS, NULL);

		weave_subheading_node_type =
			Trees__new_node_type(TL_IS_4471, weave_subheading_node_CLASS, NULL);
		weave_subsubheading_node_type =
			Trees__new_node_type(TL_IS_4472, weave_subsubheading_node_CLASS, NULL);
		weave_bar_node_type =
			Trees__new_node_type(TL_IS_4473, weave_bar_node_CLASS, NULL);
		weave_pagebreak_node_type =
			Trees__new_node_type(TL_IS_4474, weave_pagebreak_node_CLASS, NULL);
		weave_linebreak_node_type =
			Trees__new_node_type(TL_IS_4475, weave_linebreak_node_CLASS, NULL);
		weave_paragraph_heading_node_type =
			Trees__new_node_type(TL_IS_4476, weave_paragraph_heading_node_CLASS, NULL);
		weave_endnote_node_type =
			Trees__new_node_type(TL_IS_4477, weave_endnote_node_CLASS, NULL);
		weave_figure_node_type =
			Trees__new_node_type(TL_IS_4478, weave_figure_node_CLASS, NULL);
		weave_extract_node_type =
			Trees__new_node_type(TL_IS_4479, weave_extract_node_CLASS, NULL);
		weave_audio_node_type =
			Trees__new_node_type(TL_IS_4480, weave_audio_node_CLASS, NULL);
		weave_video_node_type =
			Trees__new_node_type(TL_IS_4481, weave_video_node_CLASS, NULL);
		weave_download_node_type =
			Trees__new_node_type(TL_IS_4482, weave_download_node_CLASS, NULL);
		weave_material_node_type =
			Trees__new_node_type(TL_IS_4483, weave_material_node_CLASS, NULL);
		weave_embed_node_type =
			Trees__new_node_type(TL_IS_4484, weave_embed_node_CLASS, NULL);
		weave_holon_usage_node_type =
			Trees__new_node_type(TL_IS_4485, weave_holon_usage_node_CLASS, NULL);
		weave_tangler_command_node_type =
			Trees__new_node_type(TL_IS_4486, weave_tangler_command_node_CLASS, NULL);
		weave_vskip_node_type =
			Trees__new_node_type(TL_IS_4487, weave_vskip_node_CLASS, NULL);
		weave_chapter_node_type =
			Trees__new_node_type(TL_IS_4488, weave_chapter_node_CLASS, NULL);
		weave_section_node_type =
			Trees__new_node_type(TL_IS_4489, weave_section_node_CLASS, NULL);
		weave_holon_declaration_node_type =
			Trees__new_node_type(TL_IS_4490, weave_holon_declaration_node_CLASS, NULL);
		weave_code_line_node_type =
			Trees__new_node_type(TL_IS_4491, weave_code_line_node_CLASS, NULL);
		weave_function_usage_node_type =
			Trees__new_node_type(TL_IS_4492, weave_function_usage_node_CLASS, NULL);
		weave_commentary_node_type =
			Trees__new_node_type(TL_IS_4493, weave_commentary_node_CLASS, NULL);
		weave_carousel_slide_node_type =
			Trees__new_node_type(TL_IS_4494, weave_carousel_slide_node_CLASS, NULL);
		weave_toc_node_type =
			Trees__new_node_type(TL_IS_4495, weave_toc_node_CLASS, NULL);
		weave_toc_line_node_type =
			Trees__new_node_type(TL_IS_4496, weave_toc_line_node_CLASS, NULL);
		weave_chapter_title_page_node_type =
			Trees__new_node_type(TL_IS_4497, weave_chapter_title_page_node_CLASS, NULL);
		weave_defn_node_type =
			Trees__new_node_type(TL_IS_4498, weave_defn_node_CLASS, NULL);
		weave_source_code_node_type =
			Trees__new_node_type(TL_IS_4499, weave_source_code_node_CLASS, NULL);
		weave_comment_in_holon_node_type =
			Trees__new_node_type(TL_IS_4500, weave_comment_in_holon_node_CLASS, NULL);
		weave_url_node_type =
			Trees__new_node_type(TL_IS_4501, weave_url_node_CLASS, NULL);
		weave_footnote_cue_node_type =
			Trees__new_node_type(TL_IS_4502, weave_footnote_cue_node_CLASS, NULL);
		weave_begin_footnote_text_node_type =
			Trees__new_node_type(TL_IS_4503, weave_begin_footnote_text_node_CLASS, NULL);
		weave_display_line_node_type =
			Trees__new_node_type(TL_IS_4504, weave_display_line_node_CLASS, NULL);
		weave_function_defn_node_type =
			Trees__new_node_type(TL_IS_4505, weave_function_defn_node_CLASS, NULL);
		weave_item_node_type =
			Trees__new_node_type(TL_IS_4506, weave_item_node_CLASS, NULL);
		weave_grammar_index_node_type =
			Trees__new_node_type(TL_IS_4507, weave_grammar_index_node_CLASS, NULL);
		weave_inline_node_type =
			Trees__new_node_type(TL_IS_4508, weave_inline_node_CLASS, NULL);
		weave_locale_node_type =
			Trees__new_node_type(TL_IS_4509, weave_locale_node_CLASS, NULL);
		weave_maths_node_type =
			Trees__new_node_type(TL_IS_4510, weave_maths_node_CLASS, NULL);
		weave_markdown_node_type =
			Trees__new_node_type(TL_IS_4511, weave_markdown_node_CLASS, NULL);
		weave_index_marker_node_type =
			Trees__new_node_type(TL_IS_4512, weave_index_marker_node_CLASS, NULL);

		weave_verbatim_node_type =
			Trees__new_node_type(TL_IS_4513, weave_verbatim_node_CLASS, NULL);
	}
	heterogeneous_tree *tree = Trees__new(weave_tree_type);
	Trees__make_root(tree, WeaveTree__document(tree, wv, footnotes_present));
	return tree;
}

#line 415 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__document(heterogeneous_tree *tree, weave_order *wv, int footnotes_present) {
	weave_document_node *doc = CREATE(weave_document_node);
	doc->wv = wv;
	doc->footnotes_present = footnotes_present;
	return Trees__new_node(tree, weave_document_node_type,
		STORE_POINTER_weave_document_node(doc));
}

#line 423 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__head(heterogeneous_tree *tree, text_stream *banner) {
	weave_head_node *head = CREATE(weave_head_node);
	head->banner = Str__duplicate(banner);
	return Trees__new_node(tree, weave_head_node_type,
		STORE_POINTER_weave_head_node(head));
}

#line 430 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__body(heterogeneous_tree *tree) {
	weave_body_node *body = CREATE(weave_body_node);
	return Trees__new_node(tree, weave_body_node_type,
		STORE_POINTER_weave_body_node(body));
}

#line 436 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__tail(heterogeneous_tree *tree, text_stream *rennab) {
	weave_tail_node *tail = CREATE(weave_tail_node);
	tail->rennab = Str__duplicate(rennab);
	return Trees__new_node(tree, weave_tail_node_type,
		STORE_POINTER_weave_tail_node(tail));
}

#line 443 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__verbatim(heterogeneous_tree *tree, text_stream *content) {
	weave_verbatim_node *C = CREATE(weave_verbatim_node);
	C->content = Str__duplicate(content);
	return Trees__new_node(tree, weave_verbatim_node_type,
		STORE_POINTER_weave_verbatim_node(C));
}

#line 450 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__section_header(heterogeneous_tree *tree, ls_section *S) {
	weave_section_header_node *C = CREATE(weave_section_header_node);
	C->sect = S;
	return Trees__new_node(tree, weave_section_header_node_type,
		STORE_POINTER_weave_section_header_node(C));
}

#line 457 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__section_footer(heterogeneous_tree *tree, ls_section *S) {
	weave_section_footer_node *C = CREATE(weave_section_footer_node);
	C->sect = S;
	return Trees__new_node(tree, weave_section_footer_node_type,
		STORE_POINTER_weave_section_footer_node(C));
}

#line 464 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__chapter(heterogeneous_tree *tree, ls_chapter *Ch) {
	weave_chapter_node *C = CREATE(weave_chapter_node);
	C->chap = Ch;
	return Trees__new_node(tree, weave_chapter_node_type, STORE_POINTER_weave_chapter_node(C));
}

#line 470 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__chapter_header(heterogeneous_tree *tree, ls_chapter *Ch) {
	weave_chapter_header_node *C = CREATE(weave_chapter_header_node);
	C->chap = Ch;
	return Trees__new_node(tree, weave_chapter_header_node_type,
		STORE_POINTER_weave_chapter_header_node(C));
}

#line 477 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__chapter_footer(heterogeneous_tree *tree, ls_chapter *Ch) {
	weave_chapter_footer_node *C = CREATE(weave_chapter_footer_node);
	C->chap = Ch;
	return Trees__new_node(tree, weave_chapter_footer_node_type,
		STORE_POINTER_weave_chapter_footer_node(C));
}

#line 484 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__purpose(heterogeneous_tree *tree, text_stream *P) {
	weave_section_purpose_node *C = CREATE(weave_section_purpose_node);
	C->purpose = Str__duplicate(P);
	return Trees__new_node(tree, weave_section_purpose_node_type,
		STORE_POINTER_weave_section_purpose_node(C));
}

#line 491 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__subheading(heterogeneous_tree *tree, text_stream *P) {
	weave_subheading_node *C = CREATE(weave_subheading_node);
	C->text = Str__duplicate(P);
	return Trees__new_node(tree, weave_subheading_node_type,
		STORE_POINTER_weave_subheading_node(C));
}

#line 498 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__subsubheading(heterogeneous_tree *tree, text_stream *P) {
	weave_subsubheading_node *C = CREATE(weave_subsubheading_node);
	C->text = Str__duplicate(P);
	return Trees__new_node(tree, weave_subsubheading_node_type,
		STORE_POINTER_weave_subsubheading_node(C));
}

#line 505 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__pagebreak(heterogeneous_tree *tree) {
	weave_pagebreak_node *C = CREATE(weave_pagebreak_node);
	return Trees__new_node(tree, weave_pagebreak_node_type,
		STORE_POINTER_weave_pagebreak_node(C));
}

#line 511 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__linebreak(heterogeneous_tree *tree) {
	weave_linebreak_node *C = CREATE(weave_linebreak_node);
	return Trees__new_node(tree, weave_linebreak_node_type,
		STORE_POINTER_weave_linebreak_node(C));
}

#line 517 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__bar(heterogeneous_tree *tree) {
	weave_bar_node *C = CREATE(weave_bar_node);
	return Trees__new_node(tree, weave_bar_node_type,
		STORE_POINTER_weave_bar_node(C));
}

#line 523 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__paragraph_heading(heterogeneous_tree *tree,
	ls_paragraph *par, int no_skip) {
	weave_paragraph_heading_node *C = CREATE(weave_paragraph_heading_node);
	C->para = par;
	C->no_skip = no_skip;
	return Trees__new_node(tree, weave_paragraph_heading_node_type,
		STORE_POINTER_weave_paragraph_heading_node(C));
}

#line 532 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__endnote(heterogeneous_tree *tree) {
	weave_endnote_node *C = CREATE(weave_endnote_node);
	return Trees__new_node(tree, weave_endnote_node_type,
		STORE_POINTER_weave_endnote_node(C));
}

#line 538 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__figure(heterogeneous_tree *tree,
	text_stream *figname, text_stream *alt_text, int w, int h) {
	weave_figure_node *C = CREATE(weave_figure_node);
	C->figname = Str__duplicate(figname);
	C->alt_text = Str__duplicate(alt_text);
	C->w = w;
	C->h = h;
	return Trees__new_node(tree, weave_figure_node_type,
		STORE_POINTER_weave_figure_node(C));
}

#line 549 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__raw_extract(heterogeneous_tree *tree,
	text_stream *extract) {
	weave_extract_node *C = CREATE(weave_extract_node);
	C->extract = Str__duplicate(extract);
	return Trees__new_node(tree, weave_extract_node_type,
		STORE_POINTER_weave_extract_node(C));
}

#line 557 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__audio(heterogeneous_tree *tree,
	text_stream *audio_name, int w) {
	weave_audio_node *C = CREATE(weave_audio_node);
	C->audio_name = Str__duplicate(audio_name);
	C->w = w;
	return Trees__new_node(tree, weave_audio_node_type,
		STORE_POINTER_weave_audio_node(C));
}

#line 566 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__video(heterogeneous_tree *tree,
	text_stream *video_name, int w, int h) {
	weave_video_node *C = CREATE(weave_video_node);
	C->video_name = Str__duplicate(video_name);
	C->w = w;
	return Trees__new_node(tree, weave_video_node_type,
		STORE_POINTER_weave_video_node(C));
}

#line 575 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__download(heterogeneous_tree *tree,
	text_stream *download_name, text_stream *filetype) {
	weave_download_node *C = CREATE(weave_download_node);
	C->download_name = Str__duplicate(download_name);
	C->filetype = Str__duplicate(filetype);
	return Trees__new_node(tree, weave_download_node_type,
		STORE_POINTER_weave_download_node(C));
}

#line 584 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__material(heterogeneous_tree *tree, int material_type, int plainly,
	programming_language *styling, text_stream *endnote) {
	weave_material_node *C = CREATE(weave_material_node);
	C->material_type = material_type;
	C->plainly = plainly;
	C->styling = styling;
	C->endnote = Str__duplicate(endnote);
	return Trees__new_node(tree, weave_material_node_type, STORE_POINTER_weave_material_node(C));
}

#line 594 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__embed(heterogeneous_tree *tree,
	text_stream *service, text_stream *ID, int w, int h) {
	weave_embed_node *C = CREATE(weave_embed_node);
	C->service = Str__duplicate(service);
	C->ID = Str__duplicate(ID);
	C->w = w;
	C->h = h;
	return Trees__new_node(tree, weave_embed_node_type, STORE_POINTER_weave_embed_node(C));
}

#line 609 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__holon_usage(heterogeneous_tree *tree, ls_holon *holon, markdown_variation *variation) {
	weave_holon_usage_node *C = CREATE(weave_holon_usage_node);
	C->holon = holon;
	C->variation = variation;
	return Trees__new_node(tree, weave_holon_usage_node_type, STORE_POINTER_weave_holon_usage_node(C));
}

#line 619 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__tangler_command(heterogeneous_tree *tree, text_stream *cmd) {
	weave_tangler_command_node *C = CREATE(weave_tangler_command_node);
	C->command = Str__duplicate(cmd);
	return Trees__new_node(tree, weave_tangler_command_node_type, STORE_POINTER_weave_tangler_command_node(C));
}

#line 630 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__vskip(heterogeneous_tree *tree, int in_comment) {
	weave_vskip_node *C = CREATE(weave_vskip_node);
	C->in_comment = in_comment;
	return Trees__new_node(tree, weave_vskip_node_type, STORE_POINTER_weave_vskip_node(C));
}

#line 636 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__section(heterogeneous_tree *tree, ls_section *sect) {
	weave_section_node *C = CREATE(weave_section_node);
	C->sect = sect;
	return Trees__new_node(tree, weave_section_node_type, STORE_POINTER_weave_section_node(C));
}

#line 642 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__code_line(heterogeneous_tree *tree) {
	weave_code_line_node *C = CREATE(weave_code_line_node);
	return Trees__new_node(tree, weave_code_line_node_type, STORE_POINTER_weave_code_line_node(C));
}

#line 647 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__function_usage(heterogeneous_tree *tree,
	text_stream *url, language_function *fn) {
	weave_function_usage_node *C = CREATE(weave_function_usage_node);
	C->url = Str__duplicate(url);
	C->fn = fn;
	return Trees__new_node(tree, weave_function_usage_node_type, STORE_POINTER_weave_function_usage_node(C));
}

#line 655 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__commentary(heterogeneous_tree *tree, text_stream *text, int in_code) {
	weave_commentary_node *C = CREATE(weave_commentary_node);
	C->text = Str__duplicate(text);
	C->in_code = in_code;
	return Trees__new_node(tree, weave_commentary_node_type, STORE_POINTER_weave_commentary_node(C));
}

#line 662 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__carousel_slide(heterogeneous_tree *tree, text_stream *caption, int positioning) {
	weave_carousel_slide_node *C = CREATE(weave_carousel_slide_node);
	C->caption = Str__duplicate(caption);
	C->positioning = positioning;
	return Trees__new_node(tree, weave_carousel_slide_node_type, STORE_POINTER_weave_carousel_slide_node(C));
}

#line 669 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__table_of_contents(heterogeneous_tree *tree, text_stream *text1) {
	weave_toc_node *C = CREATE(weave_toc_node);
	C->text1 = Str__duplicate(text1);
	return Trees__new_node(tree, weave_toc_node_type, STORE_POINTER_weave_toc_node(C));
}

#line 675 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__contents_line(heterogeneous_tree *tree,
	text_stream *text1, text_stream *text2, ls_paragraph *par) {
	weave_toc_line_node *C = CREATE(weave_toc_line_node);
	C->text1 = Str__duplicate(text1);
	C->text2 = Str__duplicate(text2);
	C->para = par;
	return Trees__new_node(tree, weave_toc_line_node_type, STORE_POINTER_weave_toc_line_node(C));
}

#line 684 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__weave_chapter_title_page_node(heterogeneous_tree *tree) {
	weave_chapter_title_page_node *C = CREATE(weave_chapter_title_page_node);
	return Trees__new_node(tree, weave_chapter_title_page_node_type, STORE_POINTER_weave_chapter_title_page_node(C));
}

#line 689 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__weave_defn_node(heterogeneous_tree *tree, text_stream *keyword,
	text_stream *symbol) {
	weave_defn_node *C = CREATE(weave_defn_node);
	C->keyword = Str__duplicate(keyword);
	C->symbol = Str__duplicate(symbol);
	return Trees__new_node(tree, weave_defn_node_type, STORE_POINTER_weave_defn_node(C));
}

#line 697 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__holon_declaration(heterogeneous_tree *tree, ls_holon *holon,
	markdown_variation *variation) {
	weave_holon_declaration_node *C = CREATE(weave_holon_declaration_node);
	C->holon = holon;
	C->variation = variation;
	return Trees__new_node(tree, weave_holon_declaration_node_type, STORE_POINTER_weave_holon_declaration_node(C));
}

#line 716 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__source_code(heterogeneous_tree *tree,
	text_stream *matter, text_stream *colouring) {
	if (Str__len(colouring) != Str__len(matter)) internal_error("bad source segment");

	for (int i=0; i<Str__len(matter); i++) {
		inchar32_t c = Str__get_at(matter, i);
		if (c == '\t') {
			Str__put_at(matter, i, ' ');
			int extra_spaces =
				SPACES_PER_TAB_IN_WOVEN_CODE - 1 - (i % SPACES_PER_TAB_IN_WOVEN_CODE);
			if (extra_spaces > 0) {
				for (int j=0; j<extra_spaces; j++) {
					PUT_TO(matter, ' '); PUT_TO(colouring, PLAIN_COLOUR);
				}
				for (int j=Str__len(matter)-1; j >= i+extra_spaces; j--) {
					Str__put_at(matter, j, Str__get_at(matter, j-extra_spaces));
					Str__put_at(colouring, j, Str__get_at(colouring, j-extra_spaces));
				}
				for (int j=0; j<extra_spaces; j++) {
					Str__put_at(matter, i+1+j, ' ');
					Str__put_at(colouring, i+1+j, PLAIN_COLOUR);
				}
			}
		}
	}

	weave_source_code_node *C = CREATE(weave_source_code_node);
	C->matter = Str__duplicate(matter);
	C->colouring = Str__duplicate(colouring);
	return Trees__new_node(tree, weave_source_code_node_type, STORE_POINTER_weave_source_code_node(C));
}

#line 748 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__comment_in_holon(heterogeneous_tree *tree, text_stream *raw,
	text_stream *open, text_stream *close, markdown_item *as_markdown,
	markdown_variation *variation) {
	weave_comment_in_holon_node *C = CREATE(weave_comment_in_holon_node);
	C->raw = Str__duplicate(raw);
	C->comment_open = Str__duplicate(open);
	C->comment_close = Str__duplicate(close);
	C->as_markdown = as_markdown;
	C->variation = variation;
	return Trees__new_node(tree, weave_comment_in_holon_node_type, STORE_POINTER_weave_comment_in_holon_node(C));
}

#line 760 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__url(heterogeneous_tree *tree, text_stream *url,
	text_stream *content, int external) {
	weave_url_node *C = CREATE(weave_url_node);
	C->url = Str__duplicate(url);
	C->content = Str__duplicate(content);
	C->external = external;
	return Trees__new_node(tree, weave_url_node_type, STORE_POINTER_weave_url_node(C));
}

#line 769 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__footnote_cue(heterogeneous_tree *tree, text_stream *cue) {
	weave_footnote_cue_node *C = CREATE(weave_footnote_cue_node);
	C->cue_text = Str__duplicate(cue);
	return Trees__new_node(tree, weave_footnote_cue_node_type, STORE_POINTER_weave_footnote_cue_node(C));
}

#line 775 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__footnote(heterogeneous_tree *tree, text_stream *cue) {
	weave_begin_footnote_text_node *C = CREATE(weave_begin_footnote_text_node);
	C->cue_text = Str__duplicate(cue);
	return Trees__new_node(tree, weave_begin_footnote_text_node_type, STORE_POINTER_weave_begin_footnote_text_node(C));
}

#line 785 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__function_defn(heterogeneous_tree *tree, language_function *fn) {
	weave_function_defn_node *C = CREATE(weave_function_defn_node);
	C->fn = fn;
	return Trees__new_node(tree, weave_function_defn_node_type, STORE_POINTER_weave_function_defn_node(C));
}

#line 795 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__display_line(heterogeneous_tree *tree, text_stream *text) {
	weave_display_line_node *C = CREATE(weave_display_line_node);
	C->text = Str__duplicate(text);
	return Trees__new_node(tree, weave_display_line_node_type, STORE_POINTER_weave_display_line_node(C));
}

#line 808 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__weave_item_node(heterogeneous_tree *tree, int depth, text_stream *label) {
	weave_item_node *C = CREATE(weave_item_node);
	C->depth = depth;
	C->label = Str__duplicate(label);
	return Trees__new_node(tree, weave_item_node_type, STORE_POINTER_weave_item_node(C));
}

#line 815 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__grammar_index(heterogeneous_tree *tree) {
	weave_grammar_index_node *C = CREATE(weave_grammar_index_node);
	return Trees__new_node(tree, weave_grammar_index_node_type, STORE_POINTER_weave_grammar_index_node(C));
}

#line 820 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__inline(heterogeneous_tree *tree) {
	weave_inline_node *C = CREATE(weave_inline_node);
	return Trees__new_node(tree, weave_inline_node_type, STORE_POINTER_weave_inline_node(C));
}

#line 825 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__locale(heterogeneous_tree *tree, ls_paragraph *par1,
	ls_paragraph *par2, ls_section *from) {
	weave_locale_node *C = CREATE(weave_locale_node);
	C->par1 = par1;
	C->par2 = par2;
	C->distant = FALSE;
	if ((from) && (C->par1->owning_unit->owning_section) && (from != C->par1->owning_unit->owning_section))
		C->distant = TRUE;
	return Trees__new_node(tree, weave_locale_node_type, STORE_POINTER_weave_locale_node(C));
}

#line 836 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__mathematics(heterogeneous_tree *tree, text_stream *content, int displayed) {
	weave_maths_node *C = CREATE(weave_maths_node);
	C->content = Str__duplicate(content);
	C->displayed = displayed;
	return Trees__new_node(tree, weave_maths_node_type, STORE_POINTER_weave_maths_node(C));
}

#line 843 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__markdown_chunk(heterogeneous_tree *tree, markdown_item *content,
	markdown_variation *variation) {
	weave_markdown_node *C = CREATE(weave_markdown_node);
	C->content = content;
	C->variation = variation;
	return Trees__new_node(tree, weave_markdown_node_type, STORE_POINTER_weave_markdown_node(C));
}

#line 851 "inweb/literate-module/Chapter 5/Weave Tree.w"
tree_node *WeaveTree__index_marker(heterogeneous_tree *tree, ls_paragraph *par) {
	weave_index_marker_node *C = CREATE(weave_index_marker_node);
	C->par = par;
	return Trees__new_node(tree, weave_index_marker_node_type, STORE_POINTER_weave_index_marker_node(C));
}

#line 857 "inweb/literate-module/Chapter 5/Weave Tree.w"
void WeaveTree__show(text_stream *OUT, heterogeneous_tree *T) {
	WRITE("%S\n", T->type->name);
	INDENT;
	DebuggingWeaving__render(NULL, OUT, T);
	OUTDENT;
}

#line 864 "inweb/literate-module/Chapter 5/Weave Tree.w"
void WeaveTree__prune(heterogeneous_tree *T) {
	Trees__prune_tree(T, &WeaveTree__prune_visit, NULL);
}

#line 868 "inweb/literate-module/Chapter 5/Weave Tree.w"
int WeaveTree__prune_visit(tree_node *N, void *state) {
	if ((N->type->required_CLASS == weave_material_node_CLASS) && (N->child == NULL))
		return TRUE;
	if ((N->type->required_CLASS == weave_vskip_node_CLASS) && (N->next == NULL))
		return TRUE;
	if ((N->type->required_CLASS == weave_vskip_node_CLASS) &&
		(N->next->type->required_CLASS == weave_item_node_CLASS))
		return TRUE;
	return FALSE;
}

#line 17 "inweb/literate-module/Chapter 5/Format Methods.w"
weave_format *WeavingFormats__create_weave_format(text_stream *name, text_stream *ext) {
	weave_format *wf = CREATE(weave_format);
	wf->format_name = Str__duplicate(name);
	wf->woven_extension = Str__duplicate(ext);
	wf->methods = Methods__new_set();
	return wf;
}

#line 25 "inweb/literate-module/Chapter 5/Format Methods.w"
weave_format *WeavingFormats__find_by_name(text_stream *name) {
	weave_format *wf;
	LOOP_OVER(wf, weave_format)
		if (Str__eq_insensitive(name, wf->format_name))
			return wf;
	return NULL;
}

#line 39 "inweb/literate-module/Chapter 5/Format Methods.w"
text_stream *WeavingFormats__file_extension(weave_format *wf) {
	return wf->woven_extension;
}

#line 47 "inweb/literate-module/Chapter 5/Format Methods.w"
void WeavingFormats__create_weave_formats(void) {
	DebuggingWeaving__create();
	TeXWeaving__create();
	PlainTextWeaving__create();
	HTMLWeaving__create();
}

#line 62 "inweb/literate-module/Chapter 5/Format Methods.w"
void WeavingFormats__render(weave_order *wv, heterogeneous_tree *weave_tree) {
	filename *F = wv->weave_to;
	text_stream TO_struct;
	text_stream *OUT = &TO_struct;
	if (STREAM_OPEN_TO_FILE(OUT, F, UTF8_ENC) == FALSE)
		Errors__fatal_with_file("unable to write woven file", F);
	WeavingFormats__render_to(OUT, weave_tree, F);
	STREAM_CLOSE(OUT);
}

#line 89 "inweb/literate-module/Chapter 5/Format Methods.w"
int WeavingFormats__begin_weaving(ls_web *W, ls_pattern *pattern) {
	int rv = FALSE;
	INT_METHOD_CALL(rv, Patterns__get_format(W, pattern), BEGIN_WEAVING_FOR_MTID, W, pattern);
	if (rv) return rv;
	return SWARM_OFF_SWM;
}
void WeavingFormats__end_weaving(ls_web *W, ls_pattern *pattern) {
	VOID_METHOD_CALL(Patterns__get_format(W, pattern), END_WEAVING_FOR_MTID, W, pattern);
}

#line 112 "inweb/literate-module/Chapter 5/Format Methods.w"
void WeavingFormats__render_to(text_stream *OUT, heterogeneous_tree *tree, filename *into) {
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	weave_format *wf = C->wv->format;
	TEMPORARY_TEXT(template)
	WRITE_TO(template, "template-body%S", wf->woven_extension);
	filename *F = Patterns__find_template(C->wv->weave_web, C->wv->pattern, template);
	TEMPORARY_TEXT(interior)
	VOID_METHOD_CALL(wf, RENDER_FOR_MTID, interior, tree);
	Bibliographic__set_datum(C->wv->weave_web, TL_IS_4514, interior);
	if (F) Collater__for_order(OUT, C->wv, F, into, C->wv->weave_colony, C->wv->reportage);
	else WRITE("%S", interior);
	DISCARD_TEXT(interior)
	DISCARD_TEXT(template)
}

#line 137 "inweb/literate-module/Chapter 5/Format Methods.w"
int WeavingFormats__preform_document(OUTPUT_STREAM, weave_order *wv, ls_web *W,
	ls_chapter *C, ls_section *S, ls_line *lst, text_stream *matter,
	text_stream *concluding_comment) {
	weave_format *wf = wv->format;
	int rv = FALSE;
	INT_METHOD_CALL(rv, wf, PREFORM_DOCUMENT_FOR_MTID, OUT, wv, W, C, S, lst, matter,
		concluding_comment);
	return rv;
}

#line 156 "inweb/literate-module/Chapter 5/Format Methods.w"
void WeavingFormats__post_process_weave(weave_order *wv, int open_afterwards) {
	VOID_METHOD_CALL(wv->format, POST_PROCESS_POS_MTID, wv, open_afterwards);
}

#line 168 "inweb/literate-module/Chapter 5/Format Methods.w"
void WeavingFormats__report_on_post_processing(weave_order *wv) {
	TeXUtilities__report_on_post_processing(wv);
	VOID_METHOD_CALL(wv->format, POST_PROCESS_REPORT_POS_MTID, wv);
}

#line 181 "inweb/literate-module/Chapter 5/Format Methods.w"
int WeavingFormats__substitute_post_processing_data(OUTPUT_STREAM, weave_order *wv,
	text_stream *detail, ls_pattern *pattern) {
	int rv = TeXUtilities__substitute_post_processing_data(OUT, wv, detail);
	INT_METHOD_CALL(rv, wv->format, POST_PROCESS_SUBSTITUTE_POS_MTID, OUT, wv, detail, pattern);
	return rv;
}

#line 9 "inweb/literate-module/Chapter 5/Plain Text Format.w"
void PlainTextWeaving__create(void) {
	weave_format *wf = WeavingFormats__create_weave_format(TL_IS_4515, TL_IS_4516);
	METHOD_ADD(wf, RENDER_FOR_MTID, PlainTextWeaving__render);
}

#line 22 "inweb/literate-module/Chapter 5/Plain Text Format.w"
void PlainTextWeaving__render(weave_format *self, text_stream *OUT, heterogeneous_tree *tree) {
	PlainText_render_state prs;
	prs.OUT = OUT;
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	prs.wv = C->wv;
	Trees__traverse_from(tree->root, &PlainTextWeaving__render_visit, (void *) &prs, 0);
}

#line 30 "inweb/literate-module/Chapter 5/Plain Text Format.w"
int PlainTextWeaving__render_visit(tree_node *N, void *state, int L) {
	PlainText_render_state *prs = (PlainText_render_state *) state;
	text_stream *OUT = prs->OUT;
	if ((N->type == weave_document_node_type) ||
		(N->type == weave_head_node_type) ||
		(N->type == weave_body_node_type) ||
		(N->type == weave_tail_node_type) ||
		(N->type == weave_chapter_title_page_node_type) ||
		(N->type == weave_chapter_footer_node_type) ||
		(N->type == weave_figure_node_type) ||
		(N->type == weave_audio_node_type) ||
		(N->type == weave_video_node_type) ||
		(N->type == weave_download_node_type) ||
		(N->type == weave_material_node_type) ||
		(N->type == weave_chapter_node_type) ||
		(N->type == weave_carousel_slide_node_type) ||
		(N->type == weave_toc_node_type) ||
		(N->type == weave_toc_line_node_type) ||
		(N->type == weave_grammar_index_node_type) ||
		(N->type == weave_inline_node_type)) 
{
#line 148 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	;

}
#line 49 "inweb/literate-module/Chapter 5/Plain Text Format.w"


	else if (N->type == weave_verbatim_node_type) 
{
#line 144 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_verbatim_node *C = RETRIEVE_POINTER_weave_verbatim_node(N->content);
	WRITE("%S", C->content);

}
#line 51 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_chapter_header_node_type) 
{
#line 93 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_chapter_header_node *C = RETRIEVE_POINTER_weave_chapter_header_node(N->content);
	WRITE("%S\n\n", C->chap->ch_title);
	ls_section *S;
	LOOP_OVER_LINKED_LIST(S, ls_section, C->chap->sections) {
		WRITE("  %S\n    %S\n", S->sect_title, LiterateSource__unit_purpose(S->literate_source));
		WRITE("\n");
	}
	WRITE("\n");

}
#line 52 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_section_header_node_type) 
{
#line 103 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_section_header_node *C = RETRIEVE_POINTER_weave_section_header_node(N->content);
	WRITE("%S\n\n", C->sect->sect_title);

}
#line 53 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_section_footer_node_type) 
{
#line 107 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	WRITE("\n\n");

}
#line 54 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_section_purpose_node_type) 
{
#line 110 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_section_purpose_node *C = RETRIEVE_POINTER_weave_section_purpose_node(N->content);
	WRITE("%S\n\n", C->purpose);

}
#line 55 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_subheading_node_type) 
{
#line 114 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_subheading_node *C = RETRIEVE_POINTER_weave_subheading_node(N->content);
	WRITE("%S\n\n", C->text);

}
#line 56 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_subsubheading_node_type) 
{
#line 118 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_subsubheading_node *C = RETRIEVE_POINTER_weave_subsubheading_node(N->content);
	WRITE("%S\n\n", C->text);

}
#line 57 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_bar_node_type) 
{
#line 122 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	WRITE("\n----------------------------------------------------------------------\n\n");

}
#line 58 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_pagebreak_node_type) 
{
#line 125 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	;

}
#line 59 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_linebreak_node_type) 
{
#line 128 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	WRITE("\n");

}
#line 60 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_paragraph_heading_node_type) 
{
#line 131 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_paragraph_heading_node *C = RETRIEVE_POINTER_weave_paragraph_heading_node(N->content);
	WRITE("\n");
	WRITE("%S%S", LiterateSource__par_ornament(C->para), C->para->paragraph_number);
	text_stream *title = LiterateSource__par_title(C->para);
	if (Str__len(title) > 0) WRITE(" %S", title);
	WRITE(".  ");

}
#line 61 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_endnote_node_type) 
{
#line 139 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	
{
#line 248 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &PlainTextWeaving__render_visit, (void *) prs, L+1);

}
#line 139 "inweb/literate-module/Chapter 5/Plain Text Format.w"
;
	WRITE("\n");
	return FALSE;

}
#line 62 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_embed_node_type) 
{
#line 151 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_embed_node *C = RETRIEVE_POINTER_weave_embed_node(N->content);
	WRITE("[See %S video with ID %S.]\n", C->service, C->ID);

}
#line 63 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_holon_declaration_node_type) 
{
#line 155 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_holon_declaration_node *C = RETRIEVE_POINTER_weave_holon_declaration_node(N->content);
	WRITE("<%S (%S)> =",
		C->holon->holon_name, C->holon->corresponding_chunk->owner->paragraph_number);

}
#line 64 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_holon_usage_node_type) 
{
#line 160 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_holon_usage_node *C = RETRIEVE_POINTER_weave_holon_usage_node(N->content);
	WRITE("<%S (%S)>",
		(C->holon)?(C->holon->holon_name):NULL, C->holon->corresponding_chunk->owner->paragraph_number);

}
#line 65 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_vskip_node_type) 
{
#line 165 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	WRITE("\n");

}
#line 66 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_section_node_type) 
{
#line 168 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_section_node *C = RETRIEVE_POINTER_weave_section_node(N->content);
	LOG("It was %d\n", C->allocation_id);

}
#line 67 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_code_line_node_type) 
{
#line 172 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &PlainTextWeaving__render_visit, (void *) prs, L+1);
	WRITE("\n");
	return FALSE;

}
#line 68 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_function_usage_node_type) 
{
#line 178 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_function_usage_node *C = RETRIEVE_POINTER_weave_function_usage_node(N->content);
	WRITE("%S", C->fn->function_name);
	return FALSE;

}
#line 69 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_commentary_node_type) 
{
#line 183 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_commentary_node *C = RETRIEVE_POINTER_weave_commentary_node(N->content);
	if (C->in_code) WRITE(" /* ");
	WRITE("%S", C->text);
	if (C->in_code) WRITE(" */ ");

}
#line 70 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_defn_node_type) 
{
#line 189 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_defn_node *C = RETRIEVE_POINTER_weave_defn_node(N->content);
	WRITE("%S ", C->keyword);

}
#line 71 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_source_code_node_type) 
{
#line 193 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_source_code_node *C = RETRIEVE_POINTER_weave_source_code_node(N->content);
	WRITE("%S", C->matter);

}
#line 72 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_comment_in_holon_node_type) 
{
#line 197 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_comment_in_holon_node *C = RETRIEVE_POINTER_weave_comment_in_holon_node(N->content);
	WRITE("%S", C->comment_open);
	WRITE("%S", C->raw);
	WRITE("%S", C->comment_close);

}
#line 73 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_url_node_type) 
{
#line 203 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_url_node *C = RETRIEVE_POINTER_weave_url_node(N->content);
	WRITE("%S", C->url);

}
#line 74 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_footnote_cue_node_type) 
{
#line 207 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_footnote_cue_node *C = RETRIEVE_POINTER_weave_footnote_cue_node(N->content);
	WRITE("[%S]", C->cue_text);

}
#line 75 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_begin_footnote_text_node_type) 
{
#line 211 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	WRITE("\n");

}
#line 76 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_display_line_node_type) 
{
#line 214 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_display_line_node *C = RETRIEVE_POINTER_weave_display_line_node(N->content);
	WRITE("    %S\n", C->text);

}
#line 77 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_function_defn_node_type) 
{
#line 218 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_function_defn_node *C = RETRIEVE_POINTER_weave_function_defn_node(N->content);
	WRITE("%S", C->fn->function_name);
	return TRUE;

}
#line 78 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_item_node_type) 
{
#line 223 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_item_node *C = RETRIEVE_POINTER_weave_item_node(N->content);
	for (int i=1; i<C->depth; i++) WRITE("  ");
	WRITE("(%S) ", C->label);

}
#line 79 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_locale_node_type) 
{
#line 228 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_locale_node *C = RETRIEVE_POINTER_weave_locale_node(N->content);
	WRITE("%S%S", LiterateSource__par_ornament(C->par1), C->par1->paragraph_number);
	if (C->par2) WRITE("-%S", C->par2->paragraph_number);

}
#line 80 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_maths_node_type) 
{
#line 233 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_maths_node *C = RETRIEVE_POINTER_weave_maths_node(N->content);
	if (C->displayed) WRITE("\n");
	WRITE("%S", C->content);
	if (C->displayed) WRITE("\n\n");

}
#line 81 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_markdown_node_type) 
{
#line 239 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	weave_markdown_node *C = RETRIEVE_POINTER_weave_markdown_node(N->content);
	MDRenderer__render_extended(OUT, (void *) prs->wv, C->content, C->variation, 0);

}
#line 82 "inweb/literate-module/Chapter 5/Plain Text Format.w"

	else if (N->type == weave_index_marker_node_type) 
{
#line 243 "inweb/literate-module/Chapter 5/Plain Text Format.w"
	if ((prs->wv) && (prs->wv->weave_web)) {
		WebIndexing__inspect_index(OUT, prs->wv->weave_web, TL_IS_4517);
	}

}
#line 83 "inweb/literate-module/Chapter 5/Plain Text Format.w"


	else {
		WRITE_TO(STDERR, "errant node type: %S\n", N->type->node_type_name);
		internal_error("unable to render unknown node");
	}
	return TRUE;
}

#line 9 "inweb/literate-module/Chapter 5/TeX Format.w"
void TeXWeaving__create(void) {
	weave_format *wf = WeavingFormats__create_weave_format(TL_IS_4518, TL_IS_4519);
	METHOD_ADD(wf, RENDER_FOR_MTID, TeXWeaving__render_TeX);
	METHOD_ADD(wf, PREFORM_DOCUMENT_FOR_MTID, TeXWeaving__preform_document);
}

#line 25 "inweb/literate-module/Chapter 5/TeX Format.w"
void TeXWeaving__render_TeX(weave_format *self, text_stream *OUT, heterogeneous_tree *tree) {
	TeXWeaving__render_inner(OUT, tree, PDFTEX_TEXDIALECT);
}

#line 39 "inweb/literate-module/Chapter 5/TeX Format.w"
void TeXWeaving__render_inner(text_stream *OUT, heterogeneous_tree *tree, int form) {
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	TeX_render_state trs;
	trs.OUT = OUT;
	trs.wv = C->wv;
	trs.TeX_form = form;
	Trees__traverse_from(tree->root, &TeXWeaving__render_visit, (void *) &trs, 0);
}

#line 51 "inweb/literate-module/Chapter 5/TeX Format.w"
int TeXWeaving__render_visit(tree_node *N, void *state, int L) {
	TeX_render_state *trs = (TeX_render_state *) state;
	text_stream *OUT = trs->OUT;
	if ((N->type == weave_document_node_type) ||
		(N->type == weave_body_node_type) ||
		(N->type == weave_chapter_title_page_node_type) ||
		(N->type == weave_chapter_footer_node_type) ||
		(N->type == weave_section_footer_node_type) ||
		(N->type == weave_audio_node_type) ||
		(N->type == weave_video_node_type) ||
		(N->type == weave_download_node_type) ||
		(N->type == weave_chapter_node_type) ||
		(N->type == weave_carousel_slide_node_type) ||
		(N->type == weave_begin_footnote_text_node_type)) 
{
#line 246 "inweb/literate-module/Chapter 5/TeX Format.w"
	;

}
#line 64 "inweb/literate-module/Chapter 5/TeX Format.w"


	else if (N->type == weave_head_node_type) 
{
#line 114 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_head_node *C = RETRIEVE_POINTER_weave_head_node(N->content);
	WRITE("%% %S\n", C->banner);

}
#line 66 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_tail_node_type) 
{
#line 118 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_tail_node *C = RETRIEVE_POINTER_weave_tail_node(N->content);
	WRITE("%% %S\n", C->rennab);
	WRITE("\\end\n");

}
#line 67 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_verbatim_node_type) 
{
#line 242 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_verbatim_node *C = RETRIEVE_POINTER_weave_verbatim_node(N->content);
	WRITE("%S", C->content);

}
#line 68 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_chapter_header_node_type) 
{
#line 123 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_chapter_header_node *C = RETRIEVE_POINTER_weave_chapter_header_node(N->content);
	if (Str__ne(C->chap->ch_range, TL_IS_4520)) {
		TeXWeaving__general_heading(OUT, trs->wv,
			FIRST_IN_LINKED_LIST(ls_section, C->chap->sections), NULL, C->chap->ch_title,
			3, FALSE);
		WRITE("%S\\medskip\n", C->chap->rubric);
		ls_section *S;
		LOOP_OVER_LINKED_LIST(S, ls_section, C->chap->sections) {
			WRITE("\\smallskip\\noindent ");
			WRITE("{\\it %S}\\qquad\n", S->sect_title);
			WRITE("%S", LiterateSource__unit_purpose(S->literate_source));
		}
	}

}
#line 69 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_section_header_node_type) 
{
#line 138 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_section_header_node *C = RETRIEVE_POINTER_weave_section_header_node(N->content);
	TeXWeaving__general_heading(OUT, trs->wv, C->sect, NULL,
		C->sect->sect_title, 2, FALSE);

}
#line 70 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_section_purpose_node_type) 
{
#line 143 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_section_purpose_node *C = RETRIEVE_POINTER_weave_section_purpose_node(N->content);
	WRITE("\\smallskip\\par\\noindent{\\it %S}\\smallskip\\noindent\n", C->purpose);

}
#line 71 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_subheading_node_type) 
{
#line 147 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_subheading_node *C = RETRIEVE_POINTER_weave_subheading_node(N->content);
	WRITE("\\par\\noindent{\\bf %S}\\mark{%S}\\medskip\n", C->text, NULL);

}
#line 72 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_subsubheading_node_type) 
{
#line 151 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_subsubheading_node *C = RETRIEVE_POINTER_weave_subsubheading_node(N->content);
	WRITE("\\par\\noindent{\\bf %S}\\mark{%S}\\medskip\n", C->text, NULL);

}
#line 73 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_bar_node_type) 
{
#line 155 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\par\\medskip\\noindent\\hrule\\medskip\\noindent\n");

}
#line 74 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_pagebreak_node_type) 
{
#line 158 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\vfill\\eject\n");

}
#line 75 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_linebreak_node_type) 
{
#line 161 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\n");

}
#line 76 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_paragraph_heading_node_type) 
{
#line 164 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_paragraph_heading_node *C =
		RETRIEVE_POINTER_weave_paragraph_heading_node(N->content);
	TeXWeaving__general_heading(OUT, trs->wv, LiterateSource__section_of_par(C->para),
		C->para, TL_IS_4521, 0, FALSE);

}
#line 77 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_endnote_node_type) 
{
#line 170 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\par\\noindent\\penalty10000\n");
	WRITE("{\\usagefont ");
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 172 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	WRITE("}\\smallskip\n");
	return FALSE;

}
#line 78 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_figure_node_type) 
{
#line 184 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_figure_node *C = RETRIEVE_POINTER_weave_figure_node(N->content);
	filename *F = Filenames__in(
		Pathnames__down(trs->wv->weave_web->path_to_web, TL_IS_4522),
		C->figname);
	WRITE("\\pdfximage");
	if (C->w >= 0) WRITE(" width %d cm{%f}\n", C->w/POINTS_PER_CM, F);
	else if (C->h >= 0) WRITE(" height %d cm{%f}\n", C->h/POINTS_PER_CM, F);
	else WRITE("{%f}\n", F);
	WRITE("\\smallskip\\noindent"
		"\\hbox to\\hsize{\\hfill\\pdfrefximage \\pdflastximage\\hfill}"
		"\\smallskip\n");

}
#line 79 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_material_node_type) 
{
#line 197 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_material_node *C = RETRIEVE_POINTER_weave_material_node(N->content);





	if (C->material_type == COMMENTARY_MATERIAL)
		
{
#line 218 "inweb/literate-module/Chapter 5/TeX Format.w"
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 218 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	WRITE("\n");

}
#line 204 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (C->material_type == CODE_MATERIAL)
		
{
#line 222 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\beginlines\n");
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 223 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	WRITE("\\endlines\n");

}
#line 206 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (C->material_type == FOOTNOTES_MATERIAL)
		
{
#line 227 "inweb/literate-module/Chapter 5/TeX Format.w"
	return FALSE;

}
#line 208 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (C->material_type == ENDNOTES_MATERIAL)
		
{
#line 230 "inweb/literate-module/Chapter 5/TeX Format.w"
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 230 "inweb/literate-module/Chapter 5/TeX Format.w"
;

}
#line 210 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (C->material_type == MACRO_MATERIAL)
		
{
#line 233 "inweb/literate-module/Chapter 5/TeX Format.w"
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 233 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	WRITE("\n");

}
#line 212 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (C->material_type == DEFINITION_MATERIAL)
		
{
#line 237 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\beginlines\n");
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 238 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	WRITE("\\endlines\n");

}
#line 214 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	return FALSE;

}
#line 80 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_embed_node_type) 
{
#line 249 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_embed_node *C = RETRIEVE_POINTER_weave_embed_node(N->content);
	LOG("It was %d\n", C->allocation_id);

}
#line 81 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_holon_declaration_node_type) 
{
#line 253 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_holon_declaration_node *C = RETRIEVE_POINTER_weave_holon_declaration_node(N->content);
	TeXWeaving__para_macro(OUT, trs->wv, C->holon->corresponding_chunk->owner, TRUE);

}
#line 82 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_holon_usage_node_type) 
{
#line 257 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_holon_usage_node *C = RETRIEVE_POINTER_weave_holon_usage_node(N->content);
	TeXWeaving__para_macro(OUT, trs->wv, C->holon->corresponding_chunk->owner, FALSE);

}
#line 83 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_vskip_node_type) 
{
#line 261 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_vskip_node *C = RETRIEVE_POINTER_weave_vskip_node(N->content);
	if (C->in_comment) WRITE("\\smallskip\\par\\noindent%%\n");
	else WRITE("\\smallskip\n");

}
#line 84 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_section_node_type) 
{
#line 266 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_section_node *C = RETRIEVE_POINTER_weave_section_node(N->content);
	LOG("It was %d\n", C->allocation_id);

}
#line 85 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_code_line_node_type) 
{
#line 270 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\smallskip\\par\\noindent ");
	WRITE("|");
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 272 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	WRITE("|");
	WRITE("\n");
	return FALSE;

}
#line 86 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_function_usage_node_type) 
{
#line 278 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_function_usage_node *C =
		RETRIEVE_POINTER_weave_function_usage_node(N->content);
	WRITE("%S", C->fn->function_name);
	return FALSE;

}
#line 87 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_commentary_node_type) 
{
#line 284 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_commentary_node *C =
		RETRIEVE_POINTER_weave_commentary_node(N->content);
	if (C->in_code) WRITE(" |\\hfill{\\ttninepoint\\it ");
	TeXWeaving__commentary_text(OUT, trs->wv, C->text);
	if (C->in_code) WRITE("}|");

}
#line 88 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_toc_node_type) 
{
#line 291 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\medskip\\hrule\\smallskip\\par\\noindent{\\usagefont ");
	for (tree_node *M = N->child; M; M = M->next) {
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);
		if (M->next) WRITE("; ");
	}
	WRITE("}\\par\\medskip\\hrule\\bigskip\n");
	return FALSE;

}
#line 89 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_toc_line_node_type) 
{
#line 300 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_toc_line_node *C = RETRIEVE_POINTER_weave_toc_line_node(N->content);
	WRITE("%S~%S", C->text1, C->text2);

}
#line 90 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_defn_node_type) 
{
#line 304 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_defn_node *C = RETRIEVE_POINTER_weave_defn_node(N->content);
	WRITE("|{\\ninebf %S} |", C->keyword);

}
#line 91 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_source_code_node_type) 
{
#line 308 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_source_code_node *C =
		RETRIEVE_POINTER_weave_source_code_node(N->content);
	int starts = FALSE;
	if (N == N->parent->child) starts = TRUE;
	TeXWeaving__source_code(OUT, trs->wv,
		C->matter, C->colouring, starts);

}
#line 92 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_comment_in_holon_node_type) 
{
#line 316 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_comment_in_holon_node *C = RETRIEVE_POINTER_weave_comment_in_holon_node(N->content);
	TEMPORARY_TEXT(cm)
	TEMPORARY_TEXT(col)
	WRITE_TO(cm, "%S", C->comment_open);
	WRITE_TO(cm, "%S", C->raw);
	WRITE_TO(cm, "%S", C->comment_close);
	for (int i=0; i<Str__len(cm); i++) PUT_TO(col, COMMENT_COLOUR);
	int starts = FALSE;
	if (N == N->parent->child) starts = TRUE;
	TeXWeaving__source_code(OUT, trs->wv,
		cm, col, starts);
	DISCARD_TEXT(cm)
	DISCARD_TEXT(col)

}
#line 93 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_url_node_type) 
{
#line 331 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_url_node *C = RETRIEVE_POINTER_weave_url_node(N->content);
	WRITE("%S", C->url);

}
#line 94 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_footnote_cue_node_type) 
{
#line 339 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_footnote_cue_node *C = RETRIEVE_POINTER_weave_footnote_cue_node(N->content);
	WRITE("\\footnote{${}^{%S}$}{", C->cue_text);
	tree_node *M = N;
	while ((M) && (M->type != weave_paragraph_heading_node_type)) M = M->parent;
	if (M == NULL) internal_error("tree without section nodes");
	M = M->child;
	int found = FALSE;
	while (M) {
		if (M->type == weave_material_node_type) {
			weave_material_node *MC = RETRIEVE_POINTER_weave_material_node(M->content);
			if (MC->material_type == FOOTNOTES_MATERIAL) {
				tree_node *F = M->child;
				while (F) {
					if (F->type == weave_begin_footnote_text_node_type) {
						weave_begin_footnote_text_node *FC =
							RETRIEVE_POINTER_weave_begin_footnote_text_node(F->content);
						if (Str__eq(FC->cue_text, C->cue_text))
							
{
#line 375 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *X = F->child->next; X; X = X->next)
		Trees__traverse_from(X, &TeXWeaving__render_visit, (void *) trs, L+1);
	found = TRUE;

}
#line 356 "inweb/literate-module/Chapter 5/TeX Format.w"
;
					}
					F = F->next;
				}
			}
		}
		M = M->next;
	}
	WRITE("}");
	if (found == FALSE) internal_error("cue without text");

}
#line 95 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_display_line_node_type) 
{
#line 380 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_display_line_node *C =
		RETRIEVE_POINTER_weave_display_line_node(N->content);
	WRITE("\\quotesource{%S}\n", C->text);

}
#line 96 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_function_defn_node_type) 
{
#line 385 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_function_defn_node *C =
		RETRIEVE_POINTER_weave_function_defn_node(N->content);
	TeXWeaving__change_colour_PDF(OUT, FUNCTION_COLOUR, TRUE);
	WRITE("%S", C->fn->function_name);
	TeXWeaving__change_colour_PDF(OUT, PLAIN_COLOUR, TRUE);
	return FALSE;

}
#line 97 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_item_node_type) 
{
#line 393 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_item_node *C = RETRIEVE_POINTER_weave_item_node(N->content);
	if (Str__len(C->label) > 0) {
		if (C->depth == 1) WRITE("\\item{(%S)}", C->label);
		else WRITE("\\itemitem{(%S)}", C->label);
	} else {
		if (C->depth == 1) WRITE("\\item{}");
		else WRITE("\\itemitem{}");
	}

}
#line 98 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_grammar_index_node_type) 
{
#line 403 "inweb/literate-module/Chapter 5/TeX Format.w"
	InCSupport__weave_grammar_index(OUT);

}
#line 99 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_inline_node_type) 
{
#line 406 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("|");
	
{
#line 432 "inweb/literate-module/Chapter 5/TeX Format.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &TeXWeaving__render_visit, (void *) trs, L+1);

}
#line 407 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	WRITE("|");
	return FALSE;

}
#line 100 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_locale_node_type) 
{
#line 412 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_locale_node *C = RETRIEVE_POINTER_weave_locale_node(N->content);
	WRITE("$\\%S$%S", LiterateSource__par_ornament(C->par1), C->par1->paragraph_number);
	if (C->par2) WRITE("-%S", C->par2->paragraph_number);

}
#line 101 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_maths_node_type) 
{
#line 417 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_maths_node *C = RETRIEVE_POINTER_weave_maths_node(N->content);
	if (C->displayed) WRITE("$$"); else WRITE("$");
	WRITE("%S", C->content);
	if (C->displayed) WRITE("$$"); else WRITE("$");

}
#line 102 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_markdown_node_type) 
{
#line 423 "inweb/literate-module/Chapter 5/TeX Format.w"
	weave_markdown_node *C = RETRIEVE_POINTER_weave_markdown_node(N->content);
	MDRenderer__render_extended(OUT, (void *) trs->wv, C->content, C->variation, 0);

}
#line 103 "inweb/literate-module/Chapter 5/TeX Format.w"

	else if (N->type == weave_index_marker_node_type) 
{
#line 427 "inweb/literate-module/Chapter 5/TeX Format.w"
	if ((trs->wv) && (trs->wv->weave_web)) {
		WebIndexing__inspect_index(OUT, trs->wv->weave_web, TL_IS_4523);
	}

}
#line 104 "inweb/literate-module/Chapter 5/TeX Format.w"


	else {
		WRITE_TO(STDERR, "errant node type: %S\n", N->type->node_type_name);
		internal_error("unable to render unknown node");
	}
	return TRUE;
}

#line 436 "inweb/literate-module/Chapter 5/TeX Format.w"
text_stream *P_literal = NULL;
void TeXWeaving__general_heading(text_stream *OUT, weave_order *wv,
	ls_section *S, ls_paragraph *par, text_stream *heading_text, int weight, int no_skip) {
	text_stream *TeX_macro = NULL;
	
{
#line 483 "inweb/literate-module/Chapter 5/TeX Format.w"
	switch (weight) {
		case 0: TeX_macro = TL_IS_4524; break;
		case 1: TeX_macro = TL_IS_4525; break;
		case 2: TeX_macro = TL_IS_4526; break;
		default: TeX_macro = TL_IS_4527; break;
	}
	if (Str__len(wv->theme_match) > 0) {
		switch (weight) {
			case 0: TeX_macro = TL_IS_4528; break;
			case 1: TeX_macro = TL_IS_4529; break;
			case 2: TeX_macro = TL_IS_4530; break;
			default: TeX_macro = TL_IS_4531; break;
		}
	}
	if (no_skip) {
		switch (weight) {
			case 0: TeX_macro = TL_IS_4532; break;
			case 1: TeX_macro = TL_IS_4533; break;
		}
	}

}
#line 440 "inweb/literate-module/Chapter 5/TeX Format.w"
;

	if (P_literal == NULL) P_literal = Str__new_from_wide_string(U"P");
	text_stream *orn = (par)?(LiterateSource__par_ornament(par)):P_literal;
	text_stream *N = (par)?(par->paragraph_number):NULL;
	TEMPORARY_TEXT(mark)
	
{
#line 514 "inweb/literate-module/Chapter 5/TeX Format.w"
	text_stream *chaptermark = Str__new();
	text_stream *sectionmark = Str__new();
	if (weight == 3) {
		Str__copy(chaptermark, S->owning_chapter->ch_title);
		Str__clear(sectionmark);
	}
	if (weight == 2) {
		Str__copy(sectionmark, S->sect_title);
		Str__clear(chaptermark);
		if (Str__len(chaptermark) > 0) {
			Str__clear(sectionmark);
			WRITE_TO(sectionmark, " - %S", S->sect_title);
		}
	}
	WRITE_TO(mark, "%S%S\\quad$\\%S$%S", chaptermark, sectionmark, orn, N);

}
#line 446 "inweb/literate-module/Chapter 5/TeX Format.w"
;
	TEMPORARY_TEXT(modified)
	Str__copy(modified, heading_text);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, modified, U"(%c*?): (%c*)")) {
		Str__clear(modified);
		WRITE_TO(modified, "{\\sinchhigh %S}\\quad %S", mr.exp[0], mr.exp[1]);
	}
	if (weight == 2)
		WRITE("\\%S{%S}{%S}{%S}{\\%S}{%S}%%\n",
			TeX_macro, N, modified, mark, orn, NULL);
	else
		WRITE("\\%S{%S}{%S}{%S}{\\%S}{%S}%%\n",
			TeX_macro, N, modified, mark, orn, WebRanges__of(S));
	DISCARD_TEXT(mark)
	DISCARD_TEXT(modified)
	Regexp__dispose_of(&mr);
}

#line 536 "inweb/literate-module/Chapter 5/TeX Format.w"
void TeXWeaving__source_code(text_stream *OUT, weave_order *wv,
	text_stream *matter, text_stream *colouring, int starts) {
	int current_colour = PLAIN_COLOUR, colour_wanted = PLAIN_COLOUR;
	for (int i=0; i < Str__len(matter); i++) {
		colour_wanted = (int) Str__get_at(colouring, i);
		
{
#line 549 "inweb/literate-module/Chapter 5/TeX Format.w"
	if (colour_wanted != current_colour) {
		TeXWeaving__change_colour_PDF(OUT, colour_wanted, TRUE);
		current_colour = colour_wanted;
	}

}
#line 541 "inweb/literate-module/Chapter 5/TeX Format.w"
;
		if (Str__get_at(matter, i) == '|') WRITE("|\\||");
		else WRITE("%c", Str__get_at(matter, i));
	}
	colour_wanted = PLAIN_COLOUR; 
{
#line 549 "inweb/literate-module/Chapter 5/TeX Format.w"
	if (colour_wanted != current_colour) {
		TeXWeaving__change_colour_PDF(OUT, colour_wanted, TRUE);
		current_colour = colour_wanted;
	}

}
#line 545 "inweb/literate-module/Chapter 5/TeX Format.w"
;
}

#line 555 "inweb/literate-module/Chapter 5/TeX Format.w"
void TeXWeaving__change_colour_PDF(text_stream *OUT, int col, int in_code) {
	char *inout = "";
	if (in_code) inout = "|";
	switch (col) {
		case DEFINITION_COLOUR:
			WRITE("%s\\pdfliteral direct{1 1 0 0 k}%s", inout, inout); break;
		case FUNCTION_COLOUR:
			WRITE("%s\\pdfliteral direct{0 1 1 0 k}%s", inout, inout); break;
		case PLAIN_COLOUR:
			WRITE("%s\\special{PDF:0 g}%s", inout, inout); break;
		case EXTRACT_COLOUR:
			WRITE("%s\\special{PDF:0 g}%s", inout, inout); break;
	}
}

#line 578 "inweb/literate-module/Chapter 5/TeX Format.w"
void TeXWeaving__para_macro(text_stream *OUT, weave_order *wv, ls_paragraph *par, int defn) {
	if (defn)
		WRITE("|\\pdfdest num %d fit ",
			par->allocation_id + 100);
	else
		WRITE("|\\pdfstartlink attr{/C [0.9 0 0] /Border [0 0 0]} goto num %d ",
			par->allocation_id + 100);
	WRITE("$\\langle${\\xreffont");
	TeXWeaving__change_colour_PDF(OUT, DEFINITION_COLOUR, FALSE);
	WRITE("%S ", (par->holon)?(par->holon->holon_name):NULL);
	WRITE("{\\sevenss %S}}", par->paragraph_number);
	TeXWeaving__change_colour_PDF(OUT, PLAIN_COLOUR, FALSE);
	WRITE("$\\rangle$ ");
	if (defn)
		WRITE("$\\equiv$|");
	else
		WRITE("\\pdfendlink|");
}

#line 598 "inweb/literate-module/Chapter 5/TeX Format.w"
void TeXWeaving__commentary_text(text_stream *OUT, weave_order *wv, text_stream *id) {
	int math_mode = FALSE;
	for (int i=0; i < Str__len(id); i++) {
		switch (Str__get_at(id, i)) {
			case '$': math_mode = (math_mode)?FALSE:TRUE;
				WRITE("%c", Str__get_at(id, i)); break;
			case '_': if (math_mode) WRITE("_"); else WRITE("\\_"); break;
			case '"':
				if ((Str__get_at(id, i) == '"') &&
					((i==0) || (Str__get_at(id, i-1) == ' ') ||
						(Str__get_at(id, i-1) == '(')))
					WRITE("``");
				else
					WRITE("''");
				break;
			default: WRITE("%c", Str__get_at(id, i));
				break;
		}
	}
}

#line 623 "inweb/literate-module/Chapter 5/TeX Format.w"
int TeXWeaving__preform_document(weave_format *self, text_stream *OUT, ls_web *W,
	weave_order *wv, ls_chapter *C, ls_section *S, ls_line *lst, text_stream *matter,
	text_stream *concluding_comment) {
	ls_line_analysis *L = (ls_line_analysis *) lst->analysis_ref;
	if (L->preform_nonterminal_defined) {
		preform_production_count = 0;
		
{
#line 641 "inweb/literate-module/Chapter 5/TeX Format.w"
	WRITE("\\nonterminal{%S} |::=|",
		L->preform_nonterminal_defined->unangled_name);
	if (L->preform_nonterminal_defined->as_function) {
		WRITE("\\quad{\\it internal definition");
		if (L->preform_nonterminal_defined->voracious)
			WRITE(" (voracious)");
		else if (L->preform_nonterminal_defined->min_word_count ==
			L->preform_nonterminal_defined->max_word_count)
			WRITE(" (%d word%s)",
				L->preform_nonterminal_defined->min_word_count,
				(L->preform_nonterminal_defined->min_word_count != 1)?"s":"");
		WRITE("}");
	}
	WRITE("\n");

}
#line 629 "inweb/literate-module/Chapter 5/TeX Format.w"
;
		return TRUE;
	} else {
		if (L->preform_grammar) {
			
{
#line 657 "inweb/literate-module/Chapter 5/TeX Format.w"
	TEMPORARY_TEXT(problem)
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, matter, U"Issue (%c*?) problem"))
		Str__copy(problem, mr.exp[0]);
	else if (Regexp__match(&mr, matter, U"FAIL_NONTERMINAL %+"))
		WRITE_TO(problem, "fail and skip");
	else if (Regexp__match(&mr, matter, U"FAIL_NONTERMINAL"))
		WRITE_TO(problem, "fail");
	preform_production_count++;
	WRITE_TO(matter, "|%S|", lst->classification.operand1);
	while (Regexp__match(&mr, matter, U"(%c+?)|(%c+)")) {
		Str__clear(matter);
		WRITE_TO(matter, "%S___stroke___%S", mr.exp[0], mr.exp[1]);
	}
	while (Regexp__match(&mr, matter, U"(%c*?)___stroke___(%c*)")) {
		Str__clear(matter);
		WRITE_TO(matter, "%S|\\||%S", mr.exp[0], mr.exp[1]);
	}
	while (Regexp__match(&mr, matter, U"(%c*)<(%c*?)>(%c*)")) {
		Str__clear(matter);
		WRITE_TO(matter, "%S|\\nonterminal{%S}|%S",
			mr.exp[0], mr.exp[1], mr.exp[2]);
	}
	TEMPORARY_TEXT(label)
	int N = preform_production_count;
	int L = ((N-1)%26) + 1;
	if (N <= 26) WRITE_TO(label, "%c", 'a'+L-1);
	else if (N <= 52) WRITE_TO(label, "%c%c", 'a'+L-1, 'a'+L-1);
	else if (N <= 78) WRITE_TO(label, "%c%c%c", 'a'+L-1, 'a'+L-1, 'a'+L-1);
	else {
		int n = (N-1)/26;
		WRITE_TO(label, "%c${}^{%d}$", 'a'+L-1, n);
	}
	WRITE("\\qquad {\\hbox to 0.4in{\\it %S\\hfil}}%S", label, matter);
	if (Str__len(problem) > 0)
		WRITE("\\hfill$\\longrightarrow$ {\\ttninepoint\\it %S}", problem);
	else if (Str__len(concluding_comment) > 0) {
		WRITE(" \\hfill{\\ttninepoint\\it ");
		if (Str__len(concluding_comment) > 0)
			TeXWeaving__commentary_text(OUT, wv, concluding_comment);
		WRITE("}");
	}
	WRITE("\n");
	DISCARD_TEXT(label)
	DISCARD_TEXT(problem)
	Regexp__dispose_of(&mr);

}
#line 633 "inweb/literate-module/Chapter 5/TeX Format.w"
;
			return TRUE;
		}
	}
	return FALSE;
}

#line 9 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__create(void) {
	
{
#line 15 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_format *wf = WeavingFormats__create_weave_format(TL_IS_4534, TL_IS_4535);
	METHOD_ADD(wf, RENDER_FOR_MTID, HTMLWeaving__render);

}
#line 10 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	
{
#line 19 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_format *wf = WeavingFormats__create_weave_format(TL_IS_4536, TL_IS_4537);
	METHOD_ADD(wf, RENDER_FOR_MTID, HTMLWeaving__render_EPUB);
	METHOD_ADD(wf, BEGIN_WEAVING_FOR_MTID, HTMLWeaving__begin_weaving_EPUB);
	METHOD_ADD(wf, END_WEAVING_FOR_MTID, HTMLWeaving__end_weaving_EPUB);

}
#line 11 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
}

#line 45 "inweb/literate-module/Chapter 5/HTML Formats.w"
HTML_render_state HTMLWeaving__initial_state(text_stream *OUT, weave_order *wv,
	int EPUB_mode, filename *into) {
	HTML_render_state hrs;
	hrs.OUT = OUT;
	hrs.into_file = into;
	hrs.wv = wv;
	hrs.EPUB_flag = EPUB_mode;
	hrs.popup_counter = 1;
	hrs.slide_number = -1;
	hrs.slide_of = -1;
	hrs.para_to_open = NULL;
	hrs.copy_rule = Assets__new_rule(NULL, TL_IS_4538, TL_IS_4539, NULL);

	Swarm__ensure_plugin(wv, TL_IS_4540);
	hrs.colours = Swarm__ensure_colour_scheme(wv, TL_IS_4541, TL_IS_4542);

	wv->current_weave_file = into;
	wv->carousel_number = 1;

	return hrs;
}

#line 71 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render(weave_format *self, text_stream *OUT, heterogeneous_tree *tree) {
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	HTML__declare_as_HTML(OUT, FALSE);
	HTML_render_state hrs = HTMLWeaving__initial_state(OUT, C->wv, FALSE, C->wv->weave_to);
	Trees__traverse_from(tree->root, &HTMLWeaving__render_visit, (void *) &hrs, 0);
	HTML__completed(OUT);
	if (C->footnotes_present) {
		text_stream *fn_plugin_name = Patterns__get_footnotes_plugin(C->wv->weave_web, C->wv->pattern);
		if (Str__len(fn_plugin_name) > 0)
			Swarm__ensure_plugin(C->wv, fn_plugin_name);
	}
}
void HTMLWeaving__render_EPUB(weave_format *self, text_stream *OUT, heterogeneous_tree *tree) {
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	HTML__declare_as_HTML(OUT, TRUE);
	HTML_render_state hrs = HTMLWeaving__initial_state(OUT, C->wv, TRUE, C->wv->weave_to);
	Trees__traverse_from(tree->root, &HTMLWeaving__render_visit, (void *) &hrs, 0);
	Epub__note_page(WeavingDetails__get_as_ebook(C->wv->weave_web), C->wv->weave_to, C->wv->booklet_title, TL_IS_4543);
	HTML__completed(OUT);
}

#line 95 "inweb/literate-module/Chapter 5/HTML Formats.w"
int HTMLWeaving__render_visit(tree_node *N, void *state, int L) {
	HTML_render_state *hrs = (HTML_render_state *) state;
	text_stream *OUT = hrs->OUT;
	if ((N->type == weave_document_node_type) ||
		(N->type == weave_body_node_type) ||
		(N->type == weave_chapter_header_node_type) ||
		(N->type == weave_chapter_footer_node_type) ||
		(N->type == weave_pagebreak_node_type) ||
		(N->type == weave_chapter_node_type) ||
		(N->type == weave_chapter_title_page_node_type) ||
		(N->type == weave_grammar_index_node_type)) 
{
#line 877 "inweb/literate-module/Chapter 5/HTML Formats.w"
	;

}
#line 105 "inweb/literate-module/Chapter 5/HTML Formats.w"


	else if (N->type == weave_head_node_type) 
{
#line 160 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_head_node *C = RETRIEVE_POINTER_weave_head_node(N->content);
	HTML__comment(OUT, C->banner);

}
#line 107 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_tail_node_type) 
{
#line 309 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_tail_node *C = RETRIEVE_POINTER_weave_tail_node(N->content);
	HTML__comment(OUT, C->rennab);

}
#line 108 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_verbatim_node_type) 
{
#line 781 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_verbatim_node *C = RETRIEVE_POINTER_weave_verbatim_node(N->content);
	WRITE("%S", C->content);

}
#line 109 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_section_header_node_type) 
{
#line 164 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (hrs->EPUB_flag == FALSE) {
		weave_section_header_node *C =
			RETRIEVE_POINTER_weave_section_header_node(N->content);
		Swarm__ensure_plugin(hrs->wv, TL_IS_4544);
		HTML_OPEN_WITH("div", "class=\"breadcrumbs\"");
		HTML_OPEN_WITH("ul", "class=\"crumbs\"");
		Colonies__drop_initial_breadcrumbs(OUT, hrs->wv->weave_colony,
			hrs->wv->weave_to, hrs->wv->breadcrumbs);
		text_stream *bct = Bibliographic__get_datum(hrs->wv->weave_web, TL_IS_4545);
		if (Str__len(Bibliographic__get_datum(hrs->wv->weave_web, TL_IS_4546)) > 0)
			bct = Bibliographic__get_datum(hrs->wv->weave_web, TL_IS_4547);
		if (hrs->wv->self_contained == FALSE) {
			Colonies__write_breadcrumb(OUT, bct, hrs->wv->home_leaf);
			if (hrs->wv->weave_web->chaptered) {
				TEMPORARY_TEXT(chapter_link)
				WRITE_TO(chapter_link, "%S#%s%S",
					hrs->wv->home_leaf,
					(WeavingDetails__get_as_ebook(hrs->wv->weave_web))?"C":"",
					C->sect->owning_chapter->ch_range);
				Colonies__write_breadcrumb(OUT,
					C->sect->owning_chapter->ch_title, chapter_link);
				DISCARD_TEXT(chapter_link)
			}
			Colonies__write_breadcrumb(OUT, C->sect->sect_title, NULL);
		} else {
			Colonies__write_breadcrumb(OUT, bct, NULL);
		}
		HTML_CLOSE("ul");
		HTML_CLOSE("div");
	}

}
#line 110 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_section_footer_node_type) 
{
#line 196 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_section_footer_node *C =
		RETRIEVE_POINTER_weave_section_footer_node(N->content);
	int count = 0;
	ls_chapter *Ch;
	ls_section *next_S = NULL, *prev_S = NULL, *last = NULL;
	LOOP_OVER_LINKED_LIST(Ch, ls_chapter, hrs->wv->weave_web->chapters) {
		if (Ch->imported == FALSE) {
			ls_section *S;
			LOOP_OVER_LINKED_LIST(S, ls_section, Ch->sections) {
				count ++;
				if (S == C->sect) prev_S = last;
				if (last == C->sect) next_S = S;
				last = S;
			}
		}
	}
	if (count >= 2) {
		HTML_OPEN_WITH("nav", "role=\"progress\"");
		HTML_OPEN_WITH("div", "class=\"progresscontainer\"");
		HTML_OPEN_WITH("ul", "class=\"progressbar\"");
		
{
#line 283 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (prev_S) {
		HTML_OPEN_WITH("li", "class=\"progressprev\"");
		HTMLWeaving__progress_popup(OUT, TL_IS_4553, prev_S->sect_title);
	} else HTML_OPEN_WITH("li", "class=\"progressprevoff\"");
	TEMPORARY_TEXT(TEMP)
	if (prev_S) Colonies__section_URL(TEMP, prev_S);
	if (prev_S) HTML__begin_link(OUT, TEMP);
	WRITE("&#10094;");
	if (prev_S) HTML__end_link(OUT);
	DISCARD_TEXT(TEMP)
	HTML_CLOSE("li");

}
#line 216 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
		ls_chapter *Ch;
		LOOP_OVER_LINKED_LIST(Ch, ls_chapter, hrs->wv->weave_web->chapters) {
			if (Ch->imported == FALSE) {
				if (Str__ne(Ch->ch_range, TL_IS_4548)) {
					if (Ch == C->sect->owning_chapter) {
						HTML_OPEN_WITH("li", "class=\"progresscurrentchapter\"");
						HTMLWeaving__progress_popup(OUT, TL_IS_4549, Ch->ch_title);
					} else {
						HTML_OPEN_WITH("li", "class=\"progresschapter\"");
						HTMLWeaving__progress_popup(OUT, TL_IS_4550, Ch->ch_title);
					}
					ls_section *S = FIRST_IN_LINKED_LIST(ls_section, Ch->sections);
					if (S) {
						TEMPORARY_TEXT(TEMP)
						Colonies__section_URL(TEMP, S);
						if (Ch != C->sect->owning_chapter) {
							HTML__begin_link(OUT, TEMP);
						}
						WRITE("%S", Ch->ch_range);
						if (Ch != C->sect->owning_chapter) {
							HTML__end_link(OUT);
						}
						DISCARD_TEXT(TEMP)
					}
				}
				if (Ch == C->sect->owning_chapter) {
					ls_section *S;
					LOOP_OVER_LINKED_LIST(S, ls_section, Ch->sections) {
						TEMPORARY_TEXT(label)
						int on = FALSE;
						text_stream *range = WebRanges__of(S);
						LOOP_THROUGH_TEXT(pos, range) {
							if (Str__get(pos) == '/') on = TRUE;
							else if (on) PUT_TO(label, Str__get(pos));
						}
						if (on == FALSE) Str__copy(label, range);
						if (Conventions__get_int(hrs->wv->weave_web, SECTIONS_NUMBERED_SEQUENTIALLY_LSCONVENTION))
							Str__delete_first_character(label);
						if (S == C->sect) {
							HTML_OPEN_WITH("li", "class=\"progresscurrent\"");
							HTMLWeaving__progress_popup(OUT, TL_IS_4551, S->sect_title);
							WRITE("%S", label);
							HTML_CLOSE("li");
						} else {
							HTML_OPEN_WITH("li", "class=\"progresssection\"");
							HTMLWeaving__progress_popup(OUT, TL_IS_4552, S->sect_title);
							TEMPORARY_TEXT(TEMP)
							Colonies__section_URL(TEMP, S);
							HTML__begin_link(OUT, TEMP);
							WRITE("%S", label);
							HTML__end_link(OUT);
							DISCARD_TEXT(TEMP)
							HTML_CLOSE("li");
						}
						DISCARD_TEXT(label)
					}
				}
			}
		}
		
{
#line 296 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (next_S) {
		HTML_OPEN_WITH("li", "class=\"progressnext\"");
		HTMLWeaving__progress_popup(OUT, TL_IS_4554, next_S->sect_title);
	} else HTML_OPEN_WITH("li", "class=\"progressnextoff\"");
	TEMPORARY_TEXT(TEMP)
	if (next_S) Colonies__section_URL(TEMP, next_S);
	if (next_S) HTML__begin_link(OUT, TEMP);
	WRITE("&#10095;");
	if (next_S) HTML__end_link(OUT);
	DISCARD_TEXT(TEMP)
	HTML_CLOSE("li");

}
#line 276 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
		HTML_CLOSE("ul");
		HTML_CLOSE("div");
		HTML_CLOSE("nav");
	}

}
#line 111 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_section_purpose_node_type) 
{
#line 313 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_section_purpose_node *C =
		RETRIEVE_POINTER_weave_section_purpose_node(N->content);
	HTML_OPEN_WITH("p", "class=\"purpose\"");
	HTMLWeaving__escape_text(OUT, C->purpose);
	HTML_CLOSE("p"); WRITE("\n");

}
#line 112 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_subheading_node_type) 
{
#line 320 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_subheading_node *C = RETRIEVE_POINTER_weave_subheading_node(N->content);
	HTML_OPEN("h3");
	HTMLWeaving__escape_text(OUT, C->text);
	HTML_CLOSE("h3"); WRITE("\n");

}
#line 113 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_subsubheading_node_type) 
{
#line 326 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_subsubheading_node *C = RETRIEVE_POINTER_weave_subsubheading_node(N->content);
	HTML_OPEN("h4");
	HTMLWeaving__escape_text(OUT, C->text);
	HTML_CLOSE("h4"); WRITE("\n");

}
#line 114 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_bar_node_type) 
{
#line 332 "inweb/literate-module/Chapter 5/HTML Formats.w"
	HTML__hr(OUT, NULL);

}
#line 115 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_paragraph_heading_node_type) 
{
#line 335 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_paragraph_heading_node *C =
		RETRIEVE_POINTER_weave_paragraph_heading_node(N->content);
	if (C->para == NULL) internal_error("no para");
	if (N->child == NULL) {
		ls_paragraph *first_in_para = C->para;
		
{
#line 402 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
		HTML_CLOSE("p"); WRITE("\n");
		first_in_para = NULL;
	}

}
#line 340 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	}

}
#line 116 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_endnote_node_type) 
{
#line 344 "inweb/literate-module/Chapter 5/HTML Formats.w"
	HTML_OPEN("li");
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 345 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_CLOSE("li");
	return FALSE;

}
#line 117 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_figure_node_type) 
{
#line 350 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_figure_node *C = RETRIEVE_POINTER_weave_figure_node(N->content);
	filename *F = Filenames__in(
		Pathnames__down(hrs->wv->weave_web->path_to_web, TL_IS_4555),
		C->figname);
	filename *RF = Filenames__from_text(C->figname);
	HTML_OPEN_WITH("p", "class=\"center-p\"");
	HTML__image_to_dimensions(OUT, RF, C->alt_text, C->w, C->h);
	Assets__include_asset(OUT, hrs->copy_rule, hrs->wv->weave_web, F, NULL,
		hrs->wv->pattern, hrs->wv->weave_to, hrs->wv->reportage, hrs->wv->weave_colony);
	HTML_CLOSE("p");
	WRITE("\n");

}
#line 118 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_extract_node_type) 
{
#line 363 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_extract_node *C = RETRIEVE_POINTER_weave_extract_node(N->content);
	HTMLWeaving__render_HTML_extract(OUT, hrs->wv, C->extract);

}
#line 119 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_audio_node_type) 
{
#line 367 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_audio_node *C = RETRIEVE_POINTER_weave_audio_node(N->content);
	HTMLWeaving__render_HTML_player(OUT, hrs->wv, C->audio_name, TRUE, 0, 0);

}
#line 120 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_video_node_type) 
{
#line 371 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_video_node *C = RETRIEVE_POINTER_weave_video_node(N->content);
	HTMLWeaving__render_HTML_player(OUT, hrs->wv, C->video_name, FALSE, C->w, C->h);

}
#line 121 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_download_node_type) 
{
#line 375 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_download_node *C = RETRIEVE_POINTER_weave_download_node(N->content);
	HTMLWeaving__render_download(OUT, hrs->wv, C->download_name, C->filetype, hrs->into_file);

}
#line 122 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_material_node_type) 
{
#line 379 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_material_node *C = RETRIEVE_POINTER_weave_material_node(N->content);
	ls_paragraph *first_in_para = NULL;
	if ((N == N->parent->child) &&
		(N->parent->type == weave_paragraph_heading_node_type)) {
		weave_paragraph_heading_node *PC =
			RETRIEVE_POINTER_weave_paragraph_heading_node(N->parent->content);
		first_in_para = PC->para;
	}
	if (C->material_type == COMMENTARY_MATERIAL)
		
{
#line 409 "inweb/literate-module/Chapter 5/HTML Formats.w"
	int item_depth = 0;
	for (tree_node *M = N->child; M; M = M->next) {
		if (M->type == weave_item_node_type) {
			
{
#line 402 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
		HTML_CLOSE("p"); WRITE("\n");
		first_in_para = NULL;
	}

}
#line 412 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
			weave_item_node *C = RETRIEVE_POINTER_weave_item_node(M->content);
			HTMLWeaving__go_to_depth(hrs, item_depth, C->depth);
			item_depth = C->depth;
			Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);
			continue;
		}
		if (HTMLWeaving__interior_material(M)) 
{
#line 434 "inweb/literate-module/Chapter 5/HTML Formats.w"
	int closure_needed = TRUE;
	if (M->type != weave_markdown_node_type) {
		if (first_in_para) {
			HTMLWeaving__paragraph_number(OUT, first_in_para);
			first_in_para = NULL;
		} else {
			if (item_depth == 0) HTML_OPEN_WITH("p", "class=\"commentary\"");
		}
	} else {
		hrs->para_to_open = first_in_para;
		first_in_para = NULL; closure_needed = FALSE;
	}
	while (M) {
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);
		if (M->type != weave_markdown_node_type) closure_needed = TRUE;
		if ((M->next == NULL) || (HTMLWeaving__interior_material(M->next) == FALSE)) break;
		M = M->next;
	}
	if ((item_depth == 0) && (closure_needed)) { HTML_CLOSE("p"); WRITE("\n"); }
	continue;

}
#line 419 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
		
{
#line 402 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
		HTML_CLOSE("p"); WRITE("\n");
		first_in_para = NULL;
	}

}
#line 420 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
		if (item_depth > 0) {
			HTMLWeaving__go_to_depth(hrs, item_depth, 0);
			item_depth = 0;
		}
		if (M->type == weave_vskip_node_type) continue;
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);
	}
	if (item_depth > 0) {
		HTMLWeaving__go_to_depth(hrs, item_depth, 0);
		item_depth = 0;
	}

}
#line 388 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (C->material_type == CODE_MATERIAL)
		
{
#line 456 "inweb/literate-module/Chapter 5/HTML Formats.w"
	
{
#line 402 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
		HTML_CLOSE("p"); WRITE("\n");
		first_in_para = NULL;
	}

}
#line 456 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	if (C->styling) {
		TEMPORARY_TEXT(csname)
		WRITE_TO(csname, "%S-Colours", C->styling->language_name);
		hrs->colours = Swarm__ensure_colour_scheme(hrs->wv,
			csname, C->styling->language_name);
		DISCARD_TEXT(csname)
	}
	TEMPORARY_TEXT(cl)
	WRITE_TO(cl, "%S", hrs->colours->prefix);
	if (C->plainly) WRITE_TO(cl, "undisplayed-code");
	else WRITE_TO(cl, "displayed-code");
	WRITE("<pre class=\"%S all-displayed-code code-font\">\n", cl);
	DISCARD_TEXT(cl)
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 470 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_CLOSE("pre"); WRITE("\n");
	if (Str__len(C->endnote) > 0) {
		HTML_OPEN_WITH("ul", "class=\"endnotetexts\"");
		HTML_OPEN("li");
		HTMLWeaving__escape_text(OUT, C->endnote);
		HTML_CLOSE("li");
		HTML_CLOSE("ul"); WRITE("\n");
	}

}
#line 390 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (C->material_type == FOOTNOTES_MATERIAL)
		
{
#line 481 "inweb/literate-module/Chapter 5/HTML Formats.w"
	
{
#line 402 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
		HTML_CLOSE("p"); WRITE("\n");
		first_in_para = NULL;
	}

}
#line 481 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_OPEN_WITH("ul", "class=\"footnotetexts\"");
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 483 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_CLOSE("ul"); WRITE("\n");

}
#line 392 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (C->material_type == ENDNOTES_MATERIAL)
		
{
#line 487 "inweb/literate-module/Chapter 5/HTML Formats.w"
	
{
#line 402 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
		HTML_CLOSE("p"); WRITE("\n");
		first_in_para = NULL;
	}

}
#line 487 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_OPEN_WITH("ul", "class=\"endnotetexts\"");
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 489 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_CLOSE("ul"); WRITE("\n");

}
#line 394 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (C->material_type == MACRO_MATERIAL)
		
{
#line 493 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
	} else {
		HTML_OPEN_WITH("p", "class=\"commentary\"");
	}
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 498 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_CLOSE("p"); WRITE("\n");

}
#line 396 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (C->material_type == DEFINITION_MATERIAL)
		
{
#line 502 "inweb/literate-module/Chapter 5/HTML Formats.w"
	
{
#line 402 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (first_in_para) {
		HTMLWeaving__paragraph_number(OUT, first_in_para);
		HTML_CLOSE("p"); WRITE("\n");
		first_in_para = NULL;
	}

}
#line 502 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_OPEN_WITH("pre", "class=\"definitions code-font\"");
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 504 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_CLOSE("pre"); WRITE("\n");

}
#line 398 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	return FALSE;

}
#line 123 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_embed_node_type) 
{
#line 512 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_embed_node *C = RETRIEVE_POINTER_weave_embed_node(N->content);
	HTMLWeaving__render_embedding(OUT, hrs->wv, C->ID, C->service, C->w, C->h, hrs->into_file);

}
#line 124 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_holon_usage_node_type) 
{
#line 516 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_holon_usage_node *C = RETRIEVE_POINTER_weave_holon_usage_node(N->content);
	HTML_OPEN_WITH("span", "class=\"named-paragraph-container code-font\"");
	TEMPORARY_TEXT(url)
	Colonies__paragraph_URL(url, C->holon->corresponding_chunk->owner, hrs->wv->weave_to, hrs->wv->weave_colony);
	HTML__begin_link_with_class(OUT, TL_IS_4556, url);
	DISCARD_TEXT(url)
	HTML_OPEN_WITH("span", "class=\"named-paragraph\"");
	ls_holon *holon = C->holon;
	if (holon) {
		if (holon->holon_name_as_markdown) {
			HTML_OPEN_WITH("span", "class=\"mathjax_process\"");
			MDRenderer__render_extended(OUT, (void *) hrs->wv, holon->holon_name_as_markdown, C->variation, 0);
			HTML_CLOSE("span");
		} else
			HTMLWeaving__escape_text(OUT, holon->holon_name);
	}
	HTML_CLOSE("span");
	HTML_OPEN_WITH("span", "class=\"named-paragraph-number\"");
	HTMLWeaving__escape_text(OUT, C->holon->corresponding_chunk->owner->paragraph_number);
	HTML_CLOSE("span");
	HTML__end_link(OUT);
	HTML_CLOSE("span");

}
#line 125 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_tangler_command_node_type) 
{
#line 540 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_tangler_command_node *C = RETRIEVE_POINTER_weave_tangler_command_node(N->content);
	HTML_OPEN_WITH("span", "class=\"named-paragraph-container code-font\"");
	HTML_OPEN_WITH("span", "class=\"named-paragraph\"");
	HTMLWeaving__escape_text(OUT, TL_IS_4557);
	HTMLWeaving__escape_text(OUT, C->command);
	HTMLWeaving__escape_text(OUT, TL_IS_4558);
	HTML_CLOSE("span");
	HTML_CLOSE("span");

}
#line 126 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_vskip_node_type) 
{
#line 550 "inweb/literate-module/Chapter 5/HTML Formats.w"
	WRITE("\n");

}
#line 127 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_section_node_type) 
{
#line 553 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_section_node *C = RETRIEVE_POINTER_weave_section_node(N->content);
	LOG("It was %d\n", C->allocation_id);

}
#line 128 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_holon_declaration_node_type) 
{
#line 655 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_holon_declaration_node *C = RETRIEVE_POINTER_weave_holon_declaration_node(N->content);
	HTML_OPEN_WITH("span", "class=\"named-paragraph-container code-font\"");
	ls_holon *label_holon = C->holon;
	if (C->holon->addendum_to) {
		label_holon = C->holon->addendum_to;
		TEMPORARY_TEXT(url)
		Colonies__paragraph_URL(url, label_holon->corresponding_chunk->owner, hrs->wv->weave_to, hrs->wv->weave_colony);
		HTML__begin_link_with_class(OUT, TL_IS_4560, url);
		DISCARD_TEXT(url)
	}
	HTML_OPEN_WITH("span", "class=\"named-paragraph-defn\"");
	if (label_holon->file_form) { PUT(0x2192); PUT(0x0020); }
	if (label_holon->holon_name_as_markdown)
		MDRenderer__render_extended(OUT, (void *) hrs->wv, label_holon->holon_name_as_markdown, C->variation, 0);
	else
		HTMLWeaving__escape_text(OUT, label_holon->holon_name);
	HTML_CLOSE("span");
	HTML_OPEN_WITH("span", "class=\"named-paragraph-number\"");
	HTMLWeaving__escape_text(OUT, label_holon->corresponding_chunk->owner->paragraph_number);
	HTML_CLOSE("span");
	if (C->holon->addendum_to) HTML__end_link(OUT);
	HTML_CLOSE("span");
	if (C->holon->addendum_to) HTMLWeaving__escape_text(OUT, TL_IS_4561);
	else HTMLWeaving__escape_text(OUT, TL_IS_4562);

}
#line 129 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_code_line_node_type) 
{
#line 557 "inweb/literate-module/Chapter 5/HTML Formats.w"
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 557 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	WRITE("\n");
	return FALSE;

}
#line 130 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_function_usage_node_type) 
{
#line 562 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_function_usage_node *C = RETRIEVE_POINTER_weave_function_usage_node(N->content);
	HTML__begin_link_with_class(OUT, TL_IS_4559, C->url);
	HTMLWeaving__change_colour(OUT, FUNCTION_COLOUR, hrs->colours);
	WRITE("%S", C->fn->function_name);
	HTMLWeaving__change_colour(OUT, -1, hrs->colours);
	HTML__end_link(OUT);

}
#line 131 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_commentary_node_type) 
{
#line 570 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_commentary_node *C = RETRIEVE_POINTER_weave_commentary_node(N->content);
	if (C->in_code) HTMLWeaving__change_colour(OUT, COMMENT_COLOUR, hrs->colours);
	for (int i=0; i < Str__len(C->text); i++) {
		if (Str__get_at(C->text, i) == '&') WRITE("&amp;");
		else if (Str__get_at(C->text, i) == '<') WRITE("&lt;");
		else if (Str__get_at(C->text, i) == '>') WRITE("&gt;");
		else if ((i == 0) && (Str__get_at(C->text, i) == '-') &&
			(Str__get_at(C->text, i+1) == '-') &&
			((Str__get_at(C->text, i+2) == ' ') || (Str__get_at(C->text, i+2) == 0))) {
			WRITE("&mdash;"); i++;
		} else if ((Str__get_at(C->text, i) == ' ') && (Str__get_at(C->text, i+1) == '-') &&
			(Str__get_at(C->text, i+2) == '-') &&
			((Str__get_at(C->text, i+3) == ' ') || (Str__get_at(C->text, i+3) == '\n') ||
			(Str__get_at(C->text, i+3) == 0))) {
			WRITE(" &mdash;"); i+=2;
		} else PUT(Str__get_at(C->text, i));
	}
	if (C->in_code) HTMLWeaving__change_colour(OUT, -1, hrs->colours);

}
#line 132 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_carousel_slide_node_type) 
{
#line 590 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_carousel_slide_node *C = RETRIEVE_POINTER_weave_carousel_slide_node(N->content);
	if (hrs->slide_number == -1) {
		hrs->slide_number = 1;
		hrs->slide_of = 0;
		for (tree_node *X = N; (X) && (X->type == N->type); X = X->next) hrs->slide_of++;
	} else {
		hrs->slide_number++;
		if (hrs->slide_number > hrs->slide_of) internal_error("miscounted slides");
	}
	TEMPORARY_TEXT(carousel_id)
	TEMPORARY_TEXT(carousel_dots_id)
	HTMLWeaving__render_carousel_top(OUT, hrs->wv, hrs->slide_number, hrs->slide_of, carousel_id, carousel_dots_id, C->caption, C->positioning);
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 602 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTMLWeaving__render_carousel_bottom(OUT, hrs->wv, hrs->slide_number, hrs->slide_of, carousel_id, carousel_dots_id, C->caption, C->positioning);
	DISCARD_TEXT(carousel_id)
	DISCARD_TEXT(carousel_dots_id)
	if (hrs->slide_number == hrs->slide_of) {
		hrs->slide_number = -1;
		hrs->slide_of = -1;
	}
	return FALSE;

}
#line 133 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_toc_node_type) 
{
#line 613 "inweb/literate-module/Chapter 5/HTML Formats.w"
	HTML_OPEN_WITH("ul", "class=\"toc\"");
	for (tree_node *M = N->child; M; M = M->next) {
		HTML_OPEN("li");
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);
		HTML_CLOSE("li");
	}
	HTML_CLOSE("ul");
	HTML__hr(OUT, "tocbar");
	WRITE("\n");
	return FALSE;

}
#line 134 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_toc_line_node_type) 
{
#line 625 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_toc_line_node *C = RETRIEVE_POINTER_weave_toc_line_node(N->content);
	TEMPORARY_TEXT(TEMP)
	Colonies__paragraph_URL(TEMP, C->para, hrs->wv->weave_to, hrs->wv->weave_colony);
	HTML__begin_link(OUT, TEMP);
	DISCARD_TEXT(TEMP)
	int depth = LiterateSource__par_depth(C->para);
	if (depth == -1) HTML_OPEN("b");
	if (depth > 0) HTML_OPEN("i");
	WRITE("%s%S", (Str__get_first_char(LiterateSource__par_ornament(C->para)) == 'S')?"&#167;":"&para;",
		C->para->paragraph_number);
	WRITE(". ");
	HTMLWeaving__escape_text(OUT, C->text2);
	if (depth > 0) HTML_CLOSE("i");
	if (depth == -1) HTML_CLOSE("b");
	HTML__end_link(OUT);

}
#line 135 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_defn_node_type) 
{
#line 642 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_defn_node *C = RETRIEVE_POINTER_weave_defn_node(N->content);
	HTML_OPEN_WITH("span", "class=\"definition-keyword\"");
	WRITE("%S", C->keyword);
	HTML_CLOSE("span");
	WRITE(" ");
	if (Str__len(C->symbol) > 0) {
		HTML_OPEN_WITH("span", "class=\"identifier-syntax\"");
		WRITE("%S", C->symbol);
		HTML_CLOSE("span");
		WRITE(" ");
	}

}
#line 136 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_source_code_node_type) 
{
#line 681 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_source_code_node *C = RETRIEVE_POINTER_weave_source_code_node(N->content);
	HTMLWeaving__render_syntax_coloured(OUT, C->matter, C->colouring, hrs->colours);

}
#line 137 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_comment_in_holon_node_type) 
{
#line 685 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_comment_in_holon_node *C = RETRIEVE_POINTER_weave_comment_in_holon_node(N->content);
	if (C->as_markdown) {
		HTML_OPEN_WITH("span", "class=\"comment-syntax\"");
		HTMLWeaving__escape_text(OUT, C->comment_open);
		for (int i=0; ((i<Str__len(C->raw)) && (Characters__is_whitespace(Str__get_at(C->raw, i)))); i++)
			PUT(Str__get_at(C->raw, i));
		MDRenderer__render_extended(OUT, (void *) hrs->wv, C->as_markdown, C->variation, 0);
		for (int i=Str__len(C->raw) - 1; ((i>=0) && (Characters__is_whitespace(Str__get_at(C->raw, i)))); i--)
			PUT(Str__get_at(C->raw, i));
		HTMLWeaving__escape_text(OUT, C->comment_close);
		HTML_CLOSE("span");
	} else
		WRITE("NO-MARKDOWN-AVAILABLE");

}
#line 138 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_url_node_type) 
{
#line 700 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_url_node *C = RETRIEVE_POINTER_weave_url_node(N->content);
	HTML__begin_link_with_class(OUT, (C->external)?TL_IS_4563:TL_IS_4564, C->url);
	WRITE("%S", C->content);
	HTML__end_link(OUT);

}
#line 139 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_footnote_cue_node_type) 
{
#line 706 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_footnote_cue_node *C = RETRIEVE_POINTER_weave_footnote_cue_node(N->content);
	if (hrs->EPUB_flag) {
		if (N->parent->type != weave_begin_footnote_text_node_type)
			WRITE("<a id=\"fnref%S\"></a>", C->cue_text);
		WRITE("<sup><a href=\"#fn%S\" rel=\"footnote\">%S</a></sup>",
			C->cue_text, C->cue_text);
	} else
		WRITE("<sup id=\"fnref:%S\"><a href=\"#fn:%S\" rel=\"footnote\">%S</a></sup>",
			C->cue_text, C->cue_text, C->cue_text);

}
#line 140 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_begin_footnote_text_node_type) 
{
#line 717 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_begin_footnote_text_node *C =
		RETRIEVE_POINTER_weave_begin_footnote_text_node(N->content);
	if (hrs->EPUB_flag)
		WRITE("<li class=\"footnote\" id=\"fn%S\"><p class=\"inwebfootnote\">",
			C->cue_text);
	else
		WRITE("<li class=\"footnote\" id=\"fn:%S\"><p class=\"inwebfootnote\">",
			C->cue_text);
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 725 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	if (hrs->EPUB_flag)
		WRITE("<a href=\"#fnref%S\"> (return to text)</a></p></li>",
			C->cue_text);
	else
		WRITE("<a href=\"#fnref:%S\" title=\"return to text\"> &#x21A9;</a></p></li>",
			C->cue_text);
	return FALSE;

}
#line 141 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_display_line_node_type) 
{
#line 735 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_display_line_node *C =
		RETRIEVE_POINTER_weave_display_line_node(N->content);
	HTML_OPEN("blockquote"); WRITE("\n"); INDENT;
	HTML_OPEN("p");
	HTMLWeaving__escape_text(OUT, C->text);
	HTML_CLOSE("p");
	OUTDENT; HTML_CLOSE("blockquote"); WRITE("\n");

}
#line 142 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_function_defn_node_type) 
{
#line 744 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_function_defn_node *C =
		RETRIEVE_POINTER_weave_function_defn_node(N->content);
	if ((Functions__used_elsewhere(C->fn)) && (hrs->EPUB_flag == FALSE)) {
		Swarm__ensure_plugin(hrs->wv, TL_IS_4565);
		HTMLWeaving__change_colour(OUT, FUNCTION_COLOUR, hrs->colours);
		WRITE("%S", C->fn->function_name);
		WRITE("</span>");
		WRITE("<button class=\"popup\" onclick=\"togglePopup('usagePopup%d')\">",
			hrs->popup_counter);
		HTMLWeaving__change_colour(OUT, COMMENT_COLOUR, hrs->colours);
		WRITE("?");
		HTMLWeaving__change_colour(OUT, -1, hrs->colours);
		WRITE("<span class=\"popuptext\" id=\"usagePopup%d\">Usage of ", hrs->popup_counter);
		HTML_OPEN_WITH("span", "class=\"code-font\"");
		HTMLWeaving__change_colour(OUT, FUNCTION_COLOUR, hrs->colours);
		WRITE("%S", C->fn->function_name);
		HTMLWeaving__change_colour(OUT, -1, hrs->colours);
		HTML_CLOSE("span");
		WRITE(":<br/>");
		
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 763 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
		HTMLWeaving__change_colour(OUT, -1, hrs->colours);
		WRITE("</button>");
		hrs->popup_counter++;
	} else {
		HTMLWeaving__change_colour(OUT, FUNCTION_COLOUR, hrs->colours);
		WRITE("%S", C->fn->function_name);
		HTMLWeaving__change_colour(OUT, -1, hrs->colours);
	}
	return FALSE;

}
#line 143 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_item_node_type) 
{
#line 775 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_item_node *C = RETRIEVE_POINTER_weave_item_node(N->content);
	if (Str__eq(C->label, TL_IS_4566)) WRITE("&#9679; ");
	else if (Str__len(C->label) > 0) WRITE("(%S) ", C->label);
	else WRITE(" ");

}
#line 144 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_inline_node_type) 
{
#line 785 "inweb/literate-module/Chapter 5/HTML Formats.w"
	HTML_OPEN_WITH("span", "class=\"extract\"");
	
{
#line 880 "inweb/literate-module/Chapter 5/HTML Formats.w"
	for (tree_node *M = N->child; M; M = M->next)
		Trees__traverse_from(M, &HTMLWeaving__render_visit, (void *) hrs, L+1);

}
#line 786 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	HTML_CLOSE("span");
	return FALSE;

}
#line 145 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_locale_node_type) 
{
#line 791 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_locale_node *C = RETRIEVE_POINTER_weave_locale_node(N->content);
	TEMPORARY_TEXT(TEMP)
	Colonies__paragraph_URL(TEMP, C->par1, hrs->wv->weave_to, hrs->wv->weave_colony);
	HTML__begin_link(OUT, TEMP);
	DISCARD_TEXT(TEMP)
	if (C->distant) {
		if (C->par1->owning_unit->owning_section)
			WRITE("%S:", C->par1->owning_unit->owning_section->sect_range);
		else
			WRITE("external:");
	}
	WRITE("%s%S",
		(Str__get_first_char(LiterateSource__par_ornament(C->par1)) == 'S')?"&#167;":"&para;",
		C->par1->paragraph_number);
	if (C->par2) WRITE("-%S", C->par2->paragraph_number);
	HTML__end_link(OUT);

}
#line 146 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_maths_node_type) 
{
#line 809 "inweb/literate-module/Chapter 5/HTML Formats.w"
	weave_maths_node *C = RETRIEVE_POINTER_weave_maths_node(N->content);
	HTMLWeaving__render_maths(OUT, hrs->wv, C->content, hrs->EPUB_flag, C->displayed);

}
#line 147 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_markdown_node_type) 
{
#line 813 "inweb/literate-module/Chapter 5/HTML Formats.w"
	ls_paragraph *first_in_para = NULL;
	if ((N == N->parent->child) &&
		(N->parent->type == weave_paragraph_heading_node_type)) {
		weave_paragraph_heading_node *PC =
			RETRIEVE_POINTER_weave_paragraph_heading_node(N->parent->content);
		first_in_para = PC->para;
	}
	HTML_OPEN_WITH("div", "class=\"lsmarkdown\"");
	OUTDENT;
	int mode = 0;
	weave_markdown_node *C = RETRIEVE_POINTER_weave_markdown_node(N->content);
	if ((first_in_para) || (hrs->para_to_open)) {
		if (hrs->para_to_open) HTMLWeaving__paragraph_number(OUT, hrs->para_to_open);
		else HTMLWeaving__paragraph_number(OUT, first_in_para);
		hrs->para_to_open = NULL;
		if ((C->content) && (C->content->down) && (C->content->down->type == PARAGRAPH_MIT)) {
			mode = EXISTING_PAR_MDRMODE;
			WRITE(" ");
		} else {
			HTML_CLOSE("p");
		}
	}
	MDRenderer__render_extended(OUT, (void *) hrs->wv, C->content, C->variation, mode);
	INDENT;
	HTML_CLOSE("div");

}
#line 148 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_linebreak_node_type) 
{
#line 840 "inweb/literate-module/Chapter 5/HTML Formats.w"
	WRITE("<br/>");

}
#line 149 "inweb/literate-module/Chapter 5/HTML Formats.w"

	else if (N->type == weave_index_marker_node_type) 
{
#line 843 "inweb/literate-module/Chapter 5/HTML Formats.w"
	HTML_OPEN_WITH("div", "class=\"lsindex\"");
	if ((hrs->wv) && (hrs->wv->weave_web)) {
		ls_index *index = hrs->wv->weave_web->index;
		if (index->lemmas_sorted == NULL) WebIndexing__sort(index, TL_IS_4567);
		if (index->lemmas_sorted)
			for (int i=0; i<(int) (index->no_lemmas_sorted); i++) {
				ls_index_lemma *lemma = index->lemmas_sorted[i];
				int d = 0;
				for (ls_index_lemma *l2 = lemma->parent; l2; l2 = l2->parent) d++;
				text_stream *pclass = TL_IS_4568;
				if (d == 1) pclass = TL_IS_4569;
				if (d == 2) pclass = TL_IS_4570;
				if (d >= 3) pclass = TL_IS_4571;
				HTML_OPEN_WITH("p", "class=\"%S\"", pclass);
				switch (lemma->style) {
					case 1: HTML_OPEN_WITH("span", "class=\"lsindextext\""); break;
					case 2: HTML_OPEN_WITH("span", "class=\"lsindextexttt\""); break;
					case 3: HTML_OPEN_WITH("span", "class=\"lsindextextns\""); break;
				}
				HTMLWeaving__escape_text(OUT, lemma->text);
				HTML_CLOSE("span");
				ls_index_mark *mark; int c = 0;
				LOOP_OVER_LINKED_LIST(mark, ls_index_mark, lemma->marks) {
					if (c++ > 0) WRITE(", "); else WRITE("&nbsp;&nbsp;");
					if (mark->important) HTML_OPEN("b");
					HTMLWeaving__escape_text(OUT, mark->at->paragraph_number);
					if (mark->important) HTML_CLOSE("b");
				}
				HTML_CLOSE("p");
			}
	}
	HTML_CLOSE("div");

}
#line 150 "inweb/literate-module/Chapter 5/HTML Formats.w"


	else {
		WRITE_TO(STDERR, "errant node type: %S\n", N->type->node_type_name);
		internal_error("unable to render unknown node");
	}
	return TRUE;
}

#line 886 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__notify_image(weave_order *wv, text_stream *image) {
	if (Str__includes_character(image, '/')) return;
	if (Str__includes_character(image, '\\')) return;
	filename *F = Filenames__in(
		Pathnames__down(wv->weave_web->path_to_web, TL_IS_4572),
		image);
	Assets__include_asset(NULL, Assets__new_rule(NULL, TL_IS_4573, TL_IS_4574, NULL),
		wv->weave_web, F, NULL,
		wv->pattern, wv->weave_to, wv->reportage, wv->weave_colony);
}

#line 900 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_maths(OUTPUT_STREAM, weave_order *wv, text_stream *content,
	int plain, int displayed) {
	text_stream *plugin_name = (wv)?(Patterns__get_mathematics_plugin(wv->weave_web, wv->pattern)):NULL;
	if ((Str__len(plugin_name) == 0) || (plain)) {
		TEMPORARY_TEXT(R)
		TeXUtilities__remove_math_mode(R, content);
		HTMLWeaving__escape_text(OUT, R);
		DISCARD_TEXT(R)
	} else {
		Swarm__ensure_plugin(wv, plugin_name);
		if (displayed) WRITE("$$"); else WRITE("\\INWEBMATH(");
		TEMPORARY_TEXT(escaped)
		HTMLWeaving__escape_text(escaped, content);
		for (int i=0; i<Str__len(escaped); i++) {
			if (Str__get_at(escaped, i) == '|') {
				int found = FALSE;
				for (int j=i+1; j<Str__len(escaped); j++) {
					if (Str__get_at(escaped, j) == '|') {
						WRITE("\\hbox{\\tt ");
						for (int k=i+1; k<j; k++) PUT(Str__get_at(escaped, k));
						WRITE("}");
						i = j;
						found = TRUE; break;
					}
				}
				if (found == FALSE) PUT(Str__get_at(escaped, i));
			} else {
				PUT(Str__get_at(escaped, i));
			}
		}
		DISCARD_TEXT(escaped)
		if (displayed) WRITE("$$"); else WRITE("\\INWEBMATH)");
	}
}

#line 939 "inweb/literate-module/Chapter 5/HTML Formats.w"
int HTMLWeaving__interior_material(tree_node *N) {
	if (N->type == weave_commentary_node_type) return TRUE;
	if (N->type == weave_markdown_node_type) return TRUE;
	if (N->type == weave_url_node_type) return TRUE;
	if (N->type == weave_inline_node_type) return TRUE;
	if (N->type == weave_locale_node_type) return TRUE;
	if (N->type == weave_maths_node_type) return TRUE;
	if (N->type == weave_footnote_cue_node_type) return TRUE;
	return FALSE;
}

#line 954 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__go_to_depth(HTML_render_state *hrs, int from_depth, int to_depth) {
	text_stream *OUT = hrs->OUT;
	if (from_depth == to_depth) {
		HTML_CLOSE("li");
	} else {
		while (from_depth < to_depth) {
			HTML_OPEN_WITH("ul", "class=\"items\""); from_depth++;
		}
		while (from_depth > to_depth) {
			HTML_CLOSE("li");
			HTML_CLOSE("ul");
			WRITE("\n"); from_depth--;
		}
	}
	if (to_depth > 0) HTML_OPEN("li");
}

#line 972 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__paragraph_number(text_stream *OUT, ls_paragraph *par) {
	text_stream *title = LiterateSource__par_title(par);
	int depth = LiterateSource__par_depth(par);
	if (depth == -1) {
		HTML_OPEN("h2");
		HTMLWeaving__escape_text(OUT, title);
		HTML_CLOSE("h2");
	}
	HTML_OPEN_WITH("p", "class=\"commentary firstcommentary\"");
	TEMPORARY_TEXT(TEMP)
	Colonies__paragraph_anchor(TEMP, par);
	HTML__anchor_with_class(OUT, TEMP, TL_IS_4575);
	DISCARD_TEXT(TEMP)
	if (LiterateSource__par_has_visible_number(par)) {
		HTML_OPEN("b");
		WRITE("%s%S", (Str__get_first_char(LiterateSource__par_ornament(par)) == 'S')?"&#167;":"&para;",
			par->paragraph_number);
		WRITE(". ");
		HTMLWeaving__escape_text(OUT, title);
		if (Str__len(title) > 0) WRITE(".");
		HTML_CLOSE("b");
		WRITE(" ");
	}
}

#line 998 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__change_colour(text_stream *OUT, int col, colour_scheme *cs) {
	if (col == -1) {
		HTML_CLOSE("span");
	} else {
		text_stream *cl = Painter__colour_classname(NULL, (inchar32_t) col);
		if (Str__len(cl) == 0) {
			PRINT("col: %d\n", col); internal_error("bad colour");
		} else {
			HTML_OPEN_WITH("span", "class=\"%S%S\"", cs->prefix, cl);
		}
	}
}

#line 1012 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__escape_text(text_stream *OUT, text_stream *id) {
	for (int i=0; i < Str__len(id); i++) {
		if (Str__get_at(id, i) == '&') WRITE("&amp;");
		else if (Str__get_at(id, i) == '<') WRITE("&lt;");
		else if (Str__get_at(id, i) == '>') WRITE("&gt;");
		else PUT(Str__get_at(id, i));
	}
}

#line 1024 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_code_block(OUTPUT_STREAM, int mode, weave_order *wv, text_stream *code, text_stream *language_rendered) {
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%S-Colours", language_rendered);
	colour_scheme *colours = Assets__find_colour_scheme(wv->weave_web, wv->pattern,
		name, language_rendered);
	text_stream *prefix = language_rendered;
	if (colours) Swarm__ensure_colour_scheme(wv, name, language_rendered);
	if (colours == NULL) {
		colours = Assets__find_colour_scheme(wv->weave_web, wv->pattern, TL_IS_4576, TL_IS_4577);
		prefix = NULL;
	}
	if (colours == NULL) internal_error("no colour scheme available");
	DISCARD_TEXT(name)

	if (Str__len(prefix) > 0) {
		if (mode & TAGS_MDRMODE)
			HTML_OPEN_WITH("pre", "class=\"%S-displayed-code all-displayed-code code-font\"",
				prefix);
	} else {
		if (mode & TAGS_MDRMODE)
			HTML_OPEN_WITH("pre", "class=\"displayed-code all-displayed-code code-font\"");
	}

	TEMPORARY_TEXT(colouring)
	programming_language *pl = wv->weave_web->web_language;
	if (Str__len(language_rendered) > 0)
		pl = Languages__find(wv->weave_web, language_rendered);
	if (pl == NULL) {
		WRITE_TO(STDERR, "warning: no language definition for '%S'\n", language_rendered);
		pl = Languages__find(wv->weave_web, TL_IS_4578);
	}
	Painter__reset_syntax_colouring(pl);
	TEMPORARY_TEXT(line)
	TEMPORARY_TEXT(cols)
	int i = 0;
	while (i < Str__len(code)) {
		inchar32_t c = Str__get_at(code, i);
		if ((c == '\n') || (i+1 == Str__len(code))) {
			if (c != '\n') PUT_TO(line, c);
			Painter__syntax_colour(pl, &(pl->built_in_keywords), line, cols, FALSE, TRUE);
			Str__clear(line);
			WRITE_TO(colouring, "%S%c", cols, PLAIN_COLOUR);
			Str__clear(cols);
		} else {
			PUT_TO(line, c);
		}
		i++;
	}
	DISCARD_TEXT(line)
	DISCARD_TEXT(cols)
	HTMLWeaving__render_syntax_coloured(OUT, code, colouring, colours);
	DISCARD_TEXT(colouring)
	if (mode & TAGS_MDRMODE) HTML_CLOSE("pre");
	WRITE("\n");
}

#line 1080 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_syntax_coloured(OUTPUT_STREAM, text_stream *code,
	text_stream *colouring, colour_scheme *colours) {
	int current_colour = -1, colour_wanted = PLAIN_COLOUR;
	for (int i=0; i < Str__len(code); i++) {
		colour_wanted = (int) Str__get_at(colouring, i);
		if (colour_wanted != current_colour) {
			if (current_colour >= 0) HTML_CLOSE("span");
			HTMLWeaving__change_colour(OUT, colour_wanted, colours);
			current_colour = colour_wanted;
		}
		if (Str__get_at(code, i) == '<') WRITE("&lt;");
		else if (Str__get_at(code, i) == '>') WRITE("&gt;");
		else if (Str__get_at(code, i) == '&') WRITE("&amp;");
		else WRITE("%c", Str__get_at(code, i));
	}
	if (current_colour >= 0) HTMLWeaving__change_colour(OUT, -1, colours);
}

#line 1098 "inweb/literate-module/Chapter 5/HTML Formats.w"
int HTMLWeaving__render_text_as_image(OUTPUT_STREAM, int mode, weave_order *wv,
	text_stream *desc, text_stream *path) {
	match_results mr = Regexp__create_mr();
	text_stream *as = NULL;
	if (Regexp__match(&mr, desc, U"text as (%c+)")) as = mr.exp[0];
	if (Str__eq(desc, TL_IS_4579)) as = TL_IS_4580;
	if (as) {
		filename *F = Filenames__from_text_relative(wv->weave_web->path_to_web, path);
		if (TextFiles__exists(F) == FALSE) {
			WRITE_TO(STDERR, "warning: text file at '%S' not found\n", path);
		} else {
			TEMPORARY_TEXT(code)
			TextFiles__write_file_contents(code, F);
			while ((Str__get_last_char(code) == ' ') ||
					(Str__get_last_char(code) == '\t') ||
					(Str__get_last_char(code) == '\n')) Str__delete_last_character(code);
			HTMLWeaving__render_code_block(OUT, mode, wv, code, as);
			DISCARD_TEXT(code)
		}
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if (Regexp__match(&mr, desc, U"download: (%c+)")) {
		HTMLWeaving__render_download(OUT, wv, path, mr.exp[0], wv->current_weave_file);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if (Str__eq_insensitive(desc, TL_IS_4581)) {
		HTMLWeaving__render_HTML_extract(OUT, wv, path);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if (Str__eq(desc, TL_IS_4582)) {
		HTMLWeaving__render_HTML_player(OUT, wv, path, FALSE, 0, 0);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if (Regexp__match(&mr, desc, U"video at (%d+) by (%d+)")) {
		int w = Str__atoi(mr.exp[0], 0), h = Str__atoi(mr.exp[1], 0);
		HTMLWeaving__render_HTML_player(OUT, wv, path, FALSE, w, h);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if (Regexp__match(&mr, desc, U"video at width (%d+)")) {
		int w = Str__atoi(mr.exp[0], 0);
		HTMLWeaving__render_HTML_player(OUT, wv, path, FALSE, w, 0);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if (Regexp__match(&mr, desc, U"video at height (%d+)")) {
		int h = Str__atoi(mr.exp[0], 0);
		HTMLWeaving__render_HTML_player(OUT, wv, path, FALSE, 0, h);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if ((Regexp__match(&mr, desc, U"embedded (%c+) audio")) ||
		(Regexp__match(&mr, desc, U"embedded (%c+) video"))) {
 		HTMLWeaving__render_embedding(OUT, wv, path, mr.exp[0], 0, 0, wv->current_weave_file);
 		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if ((Regexp__match(&mr, desc, U"embedded (%c+) audio at (%d+) by (%d+)")) ||
		(Regexp__match(&mr, desc, U"embedded (%c+) video at (%d+) by (%d+)"))) {
		int w = Str__atoi(mr.exp[1], 0), h = Str__atoi(mr.exp[2], 0);
 		HTMLWeaving__render_embedding(OUT, wv, path, mr.exp[0], w, h, wv->current_weave_file);
 		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if ((Regexp__match(&mr, desc, U"embedded (%c+) audio at height (%d+)")) ||
		(Regexp__match(&mr, desc, U"embedded (%c+) video at height (%d+)"))) {
		int w = 0, h = Str__atoi(mr.exp[1], 0);
 		HTMLWeaving__render_embedding(OUT, wv, path, mr.exp[0], w, h, wv->current_weave_file);
 		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if ((Regexp__match(&mr, desc, U"embedded (%c+) audio at width (%d+)")) ||
		(Regexp__match(&mr, desc, U"embedded (%c+) video at width (%d+)"))) {
		int w = Str__atoi(mr.exp[1], 0), h = 0;
 		HTMLWeaving__render_embedding(OUT, wv, path, mr.exp[0], w, h, wv->current_weave_file);
 		Regexp__dispose_of(&mr);
		return TRUE;
	}
	if (Str__eq(desc, TL_IS_4583)) {
		HTMLWeaving__render_HTML_player(OUT, wv, path, TRUE, 0, 0);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	Regexp__dispose_of(&mr);
	return FALSE;
}

#line 1189 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_download(OUTPUT_STREAM, weave_order *wv, text_stream *download_name,
	text_stream *filetype, filename *into_file) {
	pathname *P = Pathnames__down(wv->weave_web->path_to_web, TL_IS_4584);
	filename *F = Filenames__in(P, download_name);
	filename *TF = Patterns__find_file_in_subdirectory(wv->weave_web, wv->pattern, TL_IS_4585,
		TL_IS_4586);
	if (TF == NULL) {
		WebErrors__issue_at(TL_IS_4587, wv->current_weave_line);
	} else {
		Swarm__ensure_plugin(wv, TL_IS_4588);
		asset_rule *R = Assets__new_rule(NULL, TL_IS_4589, TL_IS_4590, NULL);
		pathname *TOP =
			Assets__include_asset(OUT, R, wv->weave_web, F, NULL,
				wv->pattern, wv->weave_to, wv->reportage, wv->weave_colony);
		if (TOP == NULL) TOP = Filenames__up(F);
		TEMPORARY_TEXT(url)
		TEMPORARY_TEXT(size)
		Pathnames__relative_URL(url, Filenames__up(wv->weave_to), TOP);
		WRITE_TO(url, "%S", Filenames__get_leafname(F));
		int N = Filenames__size(F);
		if (N > 0) 
{
#line 1226 "inweb/literate-module/Chapter 5/HTML Formats.w"
	WRITE_TO(size, " (");
	if (Str__len(filetype) > 0) WRITE_TO(size, "%S, ", filetype);
	int x = 0, y = 0;
	text_stream *unit = TL_IS_4595; x = N; y = 0;
	if (N > 1) { unit = TL_IS_4596; }
	if (N >= 1024) { unit = TL_IS_4597; x = 10*N/1024; y = x%10; x = x/10; }
	if (N >= 1024*1024) { unit = TL_IS_4598; x = 10*N/1024/1024; y = x%10; x = x/10; }
	if (N >= 1024*1024*1024) { unit = TL_IS_4599; x = 10*N/1024/1024/1024; y = x%10; x = x/10; }
	WRITE_TO(size, "%d", x);
	if (y > 0) WRITE_TO(size, ".%d", y);
	WRITE_TO(size, "%S", unit);
	WRITE_TO(size, ")");

}
#line 1209 "inweb/literate-module/Chapter 5/HTML Formats.w"

		else WebErrors__issue_at(TL_IS_4591,
				wv->current_weave_line);
		filename *D = Filenames__from_text(download_name);
		Bibliographic__set_datum(wv->weave_web, TL_IS_4592,
			Filenames__get_leafname(D));
		Bibliographic__set_datum(wv->weave_web, TL_IS_4593, url);
		Bibliographic__set_datum(wv->weave_web, TL_IS_4594, size);
		Collater__for_web_and_pattern(OUT, wv->weave_web, wv->pattern,
			TF, into_file, wv->weave_colony, wv->reportage);
		WRITE("\n");
		DISCARD_TEXT(url)
		DISCARD_TEXT(size)
	}
}

#line 1240 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_HTML_extract(OUTPUT_STREAM, weave_order *wv, text_stream *leafname) {
	filename *F = Filenames__in(
		Pathnames__down(wv->weave_web->path_to_web, TL_IS_4600), leafname);
	HTML_OPEN_WITH("div", "class=\"inweb-extract\"");
	FILE *B = BinaryFiles__try_to_open_for_reading(F);
	if (B == NULL) {
		WebErrors__issue_at(TL_IS_4601, wv->current_weave_line);
	} else {
		while (TRUE) {
			int c = getc(B);
			if (c == EOF) break;
			PUT((inchar32_t) c);
		}
		BinaryFiles__close(B);
	}
	HTML_CLOSE("div");
	WRITE("\n");
}

#line 1259 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_HTML_player(OUTPUT_STREAM, weave_order *wv, text_stream *name, int audio, int w, int h) {
	text_stream *subdir = (audio)?TL_IS_4602:TL_IS_4603;
	filename *F = Filenames__in(Pathnames__down(wv->weave_web->path_to_web, subdir), name);
	asset_rule *R = Assets__new_rule(NULL, TL_IS_4604, TL_IS_4605, NULL);
	Assets__include_asset(OUT, R, wv->weave_web, F, NULL,
		wv->pattern, wv->weave_to, wv->reportage, wv->weave_colony);
	HTML_OPEN_WITH("p", "class=\"center-p\"");
	if (audio) {
		WRITE("<audio controls>\n");
		WRITE("<source src=\"%S\" type=\"audio/mpeg\">\n", name);
		WRITE("Your browser does not support the audio element.\n");
		WRITE("</audio>\n");
	} else {
		if ((w > 0) && (h > 0))
			WRITE("<video width=\"%d\" height=\"%d\" controls>", w, h);
		else if (w > 0)
			WRITE("<video width=\"%d\" controls>", w);
		else if (h > 0)
			WRITE("<video height=\"%d\" controls>", h);
		else
			WRITE("<video controls>");
		WRITE("<source src=\"%S\" type=\"video/mp4\">\n", name);
		WRITE("Your browser does not support the video tag.\n");
		WRITE("</video>\n");
	}
	HTML_CLOSE("p");
	WRITE("\n");
}

#line 1288 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_embedding(OUTPUT_STREAM, weave_order *wv, text_stream *ID,
	text_stream *service, int w, int h, filename *into_file) {
	if (w == 0) w = 720;
	if (h == 0) h = 405;
	TEMPORARY_TEXT(CW)
	TEMPORARY_TEXT(CH)
	WRITE_TO(CW, "%d", w); WRITE_TO(CH, "%d", h);
	TEMPORARY_TEXT(embed_leaf)
	WRITE_TO(embed_leaf, "%S.html", service);
	filename *F = Patterns__find_file_in_subdirectory(wv->weave_web, wv->pattern, TL_IS_4606, embed_leaf);
	DISCARD_TEXT(embed_leaf)
	if (F == NULL) {
		WebErrors__issue_at(TL_IS_4607, wv->current_weave_line);
	} else {
		Bibliographic__set_datum(wv->weave_web, TL_IS_4608, ID);
		Bibliographic__set_datum(wv->weave_web, TL_IS_4609, CW);
		Bibliographic__set_datum(wv->weave_web, TL_IS_4610, CH);
		HTML_OPEN_WITH("p", "class=\"center-p\"");
		Collater__for_web_and_pattern(OUT, wv->weave_web, wv->pattern,
			F, into_file, wv->weave_colony, wv->reportage);
		HTML_CLOSE("p");
		WRITE("\n");
	}
	DISCARD_TEXT(CW)
	DISCARD_TEXT(CH)
}

#line 1315 "inweb/literate-module/Chapter 5/HTML Formats.w"
int HTMLWeaving__caption(match_results *mr, markdown_item *item, int *pos) {
	if ((item->type == UNORDERED_LIST_ITEM_MIT) &&
		(item->down) &&
		(item->down->type == PARAGRAPH_MIT) &&
		(Regexp__match(mr, item->down->stashed, U"%(carousel%)"))) {
		if (pos) *pos = 0;
		return TRUE;
	}
	if ((item->type == UNORDERED_LIST_ITEM_MIT) &&
		(item->down) &&
		(item->down->type == PARAGRAPH_MIT) &&
		(Regexp__match(mr, item->down->stashed, U"%(carousel \"(%c+)\"%)"))) {
		if (pos) *pos = 0;
		return TRUE;
	}
	if ((item->type == UNORDERED_LIST_ITEM_MIT) &&
		(item->down) &&
		(item->down->type == PARAGRAPH_MIT) &&
		(Regexp__match(mr, item->down->stashed, U"%(carousel \"(%c+)\" captioned below%)"))) {
		if (pos) *pos = -1;
		return TRUE;
	}
	if ((item->type == UNORDERED_LIST_ITEM_MIT) &&
		(item->down) &&
		(item->down->type == PARAGRAPH_MIT) &&
		(Regexp__match(mr, item->down->stashed, U"%(carousel \"(%c+)\" captioned above%)"))) {
		if (pos) *pos = 1;
		return TRUE;
	}
	return FALSE;
}

#line 1347 "inweb/literate-module/Chapter 5/HTML Formats.w"
int HTMLWeaving__render_ul_as_carousel(OUTPUT_STREAM, int mode, weave_order *wv,
	markdown_item *md, markdown_variation *variation) {
	match_results mr = Regexp__create_mr();
	int not = FALSE, of = 0;
	for (markdown_item *item = md->down; item; item = item->next) {
		if (HTMLWeaving__caption(&mr, item, NULL) == FALSE) {
			not = TRUE;
			break;
		}
		of++;
	}
	if (not) {
		Regexp__dispose_of(&mr);
		return FALSE;
	}

	int count = 1;
	for (markdown_item *item = md->down; item; item = item->next) {
		int positioning = 0;
		HTMLWeaving__caption(&mr, item, &positioning);
		TEMPORARY_TEXT(carousel_id)
		TEMPORARY_TEXT(carousel_dots_id)
		HTMLWeaving__render_carousel_top(OUT, wv, count, of, carousel_id, carousel_dots_id, mr.exp[0], positioning);
		int m = mode | LOOSE_MDRMODE;
		for (markdown_item *c = item->down->next; c; c = c->next) {
			MDRenderer__recurse(OUT, (void *) wv, c, m, variation);
			m = m & (~EXISTING_PAR_MDRMODE);
		}
		HTMLWeaving__render_carousel_bottom(OUT, wv, count, of, carousel_id, carousel_dots_id, mr.exp[0], positioning);
		DISCARD_TEXT(carousel_id)
		DISCARD_TEXT(carousel_dots_id)
		count++;
	}
	return TRUE;
}

#line 1383 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_carousel_top(OUTPUT_STREAM, weave_order *wv, int slide_number, int slide_of,
	text_stream *carousel_id, text_stream *carousel_dots_id, text_stream *caption, int positioning) {
	int N = wv->carousel_number;
	Swarm__ensure_plugin(wv, TL_IS_4611);
	text_stream *caption_class = NULL;
	if ((Str__len(caption) == 0) || (positioning == 0)) caption_class = TL_IS_4612;
	else if (positioning > 0) caption_class = TL_IS_4613;
	else if (positioning < 0) caption_class = TL_IS_4614;
	text_stream *slide_count_class = TL_IS_4615;
	WRITE_TO(carousel_id, "carousel-no-%d", N);
	WRITE_TO(carousel_dots_id, "carousel-dots-no-%d", N);
	if (slide_number == 1) {
		WRITE("<div class=\"carousel-container\" id=\"%S\">\n", carousel_id);
	}
	WRITE("<div class=\"carousel-slide fading-slide\"");
	if (slide_number == 1) WRITE(" style=\"display: block;\"");
	else WRITE(" style=\"display: none;\"");
	WRITE(">\n");
	if (positioning > 0) 
{
#line 1442 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (Str__len(caption) > 0)
		WRITE("<div class=\"%S\">%S</div>\n", caption_class, caption);

}
#line 1401 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	WRITE("<div class=\"%S\">%d / %d</div>\n",
		slide_count_class, slide_number, slide_of);
	WRITE("<div class=\"carousel-content\">");
}

#line 1407 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__render_carousel_bottom(OUTPUT_STREAM, weave_order *wv, int slide_number, int slide_of,
	text_stream *carousel_id, text_stream *carousel_dots_id, text_stream *caption, int positioning) {
	text_stream *caption_class = NULL;
	if ((Str__len(caption) == 0) || (positioning == 0)) caption_class = TL_IS_4616;
	else if (positioning > 0) caption_class = TL_IS_4617;
	else if (positioning < 0) caption_class = TL_IS_4618;
	WRITE("</div>\n");
	if (positioning <= 0) 
{
#line 1442 "inweb/literate-module/Chapter 5/HTML Formats.w"
	if (Str__len(caption) > 0)
		WRITE("<div class=\"%S\">%S</div>\n", caption_class, caption);

}
#line 1414 "inweb/literate-module/Chapter 5/HTML Formats.w"
;
	WRITE("</div>\n");
	if (slide_number == slide_of) {
		WRITE("<a class=\"carousel-prev-button\" ");
		WRITE("onclick=\"carouselMoveSlide(&quot;%S&quot;, &quot;%S&quot;, -1)\"",
			carousel_id, carousel_dots_id);
		WRITE(">&#10094;</a>\n");
		WRITE("<a class=\"carousel-next-button\" ");
		WRITE("onclick=\"carouselMoveSlide(&quot;%S&quot;, &quot;%S&quot;, 1)\"",
			carousel_id, carousel_dots_id);
		WRITE(">&#10095;</a>\n");
		WRITE("</div>\n");
		WRITE("<div class=\"carousel-dots-container\" id=\"%S\">\n", carousel_dots_id);
		for (int i=1; i<=slide_of; i++) {
			if (i == 1)
				WRITE("<span class=\"carousel-dot carousel-dot-active\" ");
			else
				WRITE("<span class=\"carousel-dot\" ");
			WRITE("onclick=\"carouselSetSlide(&quot;%S&quot;, &quot;%S&quot;, %d)\"",
				carousel_id, carousel_dots_id, i-1);
			WRITE("></span>\n");
		}
		WRITE("</div>\n");
		wv->carousel_number++;
	}
}

#line 1448 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__progress_popup(OUTPUT_STREAM, text_stream *cl, text_stream *content) {
	HTML_OPEN_WITH("span", "class=\"%S\"", cl);
	HTMLWeaving__escape_text(OUT, content);
	HTML_CLOSE("span");
}

#line 1457 "inweb/literate-module/Chapter 5/HTML Formats.w"
int HTMLWeaving__begin_weaving_EPUB(weave_format *wf, ls_web *W, ls_pattern *pattern) {
	TEMPORARY_TEXT(T)
	WRITE_TO(T, "%S", Bibliographic__get_datum(W, TL_IS_4619));
	WeavingDetails__set_as_ebook(W, Epub__new(T, "P"));
	filename *CSS = Patterns__find_file_in_subdirectory(W, pattern, TL_IS_4620, TL_IS_4621);
	Epub__use_CSS_throughout(WeavingDetails__get_as_ebook(W), CSS);
	Epub__attach_metadata(WeavingDetails__get_as_ebook(W), U"identifier", T);
	DISCARD_TEXT(T)

	pathname *P = WebStructure__woven_folder(W, 2);
	WeavingDetails__set_redirect_weaves_to(W, Epub__begin_construction(WeavingDetails__get_as_ebook(W), P, NULL));
	Shell__copy(CSS, WeavingDetails__get_redirect_weaves_to(W), "");
	return SWARM_SECTIONS_SWM;
}

#line 1472 "inweb/literate-module/Chapter 5/HTML Formats.w"
void HTMLWeaving__end_weaving_EPUB(weave_format *wf, ls_web *W, ls_pattern *pattern) {
	Epub__end_construction(WeavingDetails__get_as_ebook(W));
}

#line 9 "inweb/literate-module/Chapter 5/Debugging Format.w"
void DebuggingWeaving__create(void) {
	weave_format *wf = WeavingFormats__create_weave_format(TL_IS_4622, TL_IS_4623);
	METHOD_ADD(wf, RENDER_FOR_MTID, DebuggingWeaving__render);
}

#line 23 "inweb/literate-module/Chapter 5/Debugging Format.w"
void DebuggingWeaving__render(weave_format *self, text_stream *OUT, heterogeneous_tree *tree) {
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(tree->root->content);
	debugging_render_state drs;
	drs.OUT = OUT;
	drs.wv = C->wv;
	Trees__traverse_from(tree->root, &DebuggingWeaving__render_visit, (void *) &drs, 0);
}

#line 31 "inweb/literate-module/Chapter 5/Debugging Format.w"
int DebuggingWeaving__render_visit(tree_node *N, void *state, int L) {
	debugging_render_state *drs = (debugging_render_state *) state;
	text_stream *OUT = drs->OUT;
	for (int i=0; i<L; i++) WRITE("  ");
	WRITE("%S", N->type->node_type_name);
	if (N->type == weave_document_node_type) 
{
#line 90 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_document_node *C = RETRIEVE_POINTER_weave_document_node(N->content);
	WRITE(" weave order %d", C->wv->allocation_id);

}
#line 36 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_head_node_type) 
{
#line 94 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_head_node *C = RETRIEVE_POINTER_weave_head_node(N->content);
	WRITE(" banner <%S>", C->banner);

}
#line 37 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_body_node_type) 
{
#line 98 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 38 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_tail_node_type) 
{
#line 101 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_tail_node *C = RETRIEVE_POINTER_weave_tail_node(N->content);
	WRITE(" rennab <%S>", C->rennab);

}
#line 39 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_verbatim_node_type) 
{
#line 105 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_verbatim_node *C = RETRIEVE_POINTER_weave_verbatim_node(N->content);
	DebuggingWeaving__show_text(OUT, C->content, 80);

}
#line 40 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_chapter_header_node_type) 
{
#line 117 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_chapter_header_node *C = RETRIEVE_POINTER_weave_chapter_header_node(N->content);
	WRITE(" <%S>", C->chap->ch_title);

}
#line 41 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_chapter_footer_node_type) 
{
#line 121 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_chapter_footer_node *C = RETRIEVE_POINTER_weave_chapter_footer_node(N->content);
	WRITE(" <%S>", C->chap->ch_title);

}
#line 42 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_section_header_node_type) 
{
#line 109 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_section_header_node *C = RETRIEVE_POINTER_weave_section_header_node(N->content);
	WRITE(" <%S>", C->sect->sect_title);

}
#line 43 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_section_footer_node_type) 
{
#line 113 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_section_footer_node *C = RETRIEVE_POINTER_weave_section_footer_node(N->content);
	WRITE(" <%S>", C->sect->sect_title);

}
#line 44 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_section_purpose_node_type) 
{
#line 125 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_section_purpose_node *C = RETRIEVE_POINTER_weave_section_purpose_node(N->content);
	WRITE(" <%S>", C->purpose);

}
#line 45 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_subheading_node_type) 
{
#line 129 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_subheading_node *C = RETRIEVE_POINTER_weave_subheading_node(N->content);
	WRITE(" <%S>", C->text);

}
#line 46 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_subsubheading_node_type) 
{
#line 133 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_subsubheading_node *C = RETRIEVE_POINTER_weave_subsubheading_node(N->content);
	WRITE(" <%S>", C->text);

}
#line 47 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_bar_node_type) 
{
#line 137 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 48 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_pagebreak_node_type) 
{
#line 140 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 49 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_linebreak_node_type) 
{
#line 143 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 50 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_paragraph_heading_node_type) 
{
#line 146 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_paragraph_heading_node *C = RETRIEVE_POINTER_weave_paragraph_heading_node(N->content);
	DebuggingWeaving__show_para(OUT, C->para);
	if (C->no_skip) WRITE(" (no skip)");

}
#line 51 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_endnote_node_type) 
{
#line 151 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 52 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_figure_node_type) 
{
#line 154 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_figure_node *C = RETRIEVE_POINTER_weave_figure_node(N->content);
	WRITE(" <%S> %d by %d", C->figname, C->w, C->h);

}
#line 53 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_audio_node_type) 
{
#line 158 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_audio_node *C = RETRIEVE_POINTER_weave_audio_node(N->content);
	WRITE(" <%S> %d", C->audio_name, C->w);

}
#line 54 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_video_node_type) 
{
#line 162 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_video_node *C = RETRIEVE_POINTER_weave_video_node(N->content);
	WRITE(" <%S> %d", C->video_name, C->w);

}
#line 55 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_download_node_type) 
{
#line 166 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_download_node *C = RETRIEVE_POINTER_weave_download_node(N->content);
	WRITE(" <%S> %S", C->download_name, C->filetype);

}
#line 56 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_material_node_type) 
{
#line 170 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_material_node *C = RETRIEVE_POINTER_weave_material_node(N->content);
	WRITE(" ");
	DebuggingWeaving__show_mat(OUT, C->material_type);
	if (C->material_type == CODE_MATERIAL) WRITE(": %S", C->styling->language_name);
	if (C->plainly) WRITE(" (plainly)");

}
#line 57 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_embed_node_type) 
{
#line 177 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_embed_node *C = RETRIEVE_POINTER_weave_embed_node(N->content);
	WRITE(" service <%S> ID <%S> %d by %d", C->service, C->ID, C->w, C->h);

}
#line 58 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_holon_declaration_node_type) 
{
#line 181 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_holon_declaration_node *C = RETRIEVE_POINTER_weave_holon_declaration_node(N->content);
	WRITE(" <%S> (definition)", C->holon->holon_name);

}
#line 59 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_holon_usage_node_type) 
{
#line 185 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_holon_usage_node *C = RETRIEVE_POINTER_weave_holon_usage_node(N->content);
	WRITE(" <%S>", (C->holon)?(C->holon->holon_name):NULL);

}
#line 60 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_vskip_node_type) 
{
#line 189 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_vskip_node *C = RETRIEVE_POINTER_weave_vskip_node(N->content);
	if (C->in_comment) WRITE(" (in comment)");

}
#line 61 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_chapter_node_type) 
{
#line 193 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_chapter_node *C = RETRIEVE_POINTER_weave_chapter_node(N->content);
	WRITE(" <%S>", C->chap->ch_title);

}
#line 62 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_section_node_type) 
{
#line 197 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_section_node *C = RETRIEVE_POINTER_weave_section_node(N->content);
	WRITE(" <%S>", C->sect->sect_title);

}
#line 63 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_code_line_node_type) 
{
#line 201 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 64 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_function_usage_node_type) 
{
#line 204 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_function_usage_node *C = RETRIEVE_POINTER_weave_function_usage_node(N->content);
	WRITE(" <%S>", C->fn->function_name);

}
#line 65 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_commentary_node_type) 
{
#line 208 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_commentary_node *C = RETRIEVE_POINTER_weave_commentary_node(N->content);
	DebuggingWeaving__show_text(OUT, C->text, 80);
	if (C->in_code) WRITE(" (code)");

}
#line 66 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_carousel_slide_node_type) 
{
#line 213 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_carousel_slide_node *C = RETRIEVE_POINTER_weave_carousel_slide_node(N->content);
	WRITE(" caption <%S> position %d", C->caption, C->positioning);

}
#line 67 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_toc_node_type) 
{
#line 217 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_toc_node *C = RETRIEVE_POINTER_weave_toc_node(N->content);
	WRITE(" - <%S>", C->text1);

}
#line 68 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_toc_line_node_type) 
{
#line 221 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_toc_line_node *C = RETRIEVE_POINTER_weave_toc_line_node(N->content);
	WRITE(" - <%S, %S>", C->text1, C->text2);
	if (C->para) DebuggingWeaving__show_para(OUT, C->para);

}
#line 69 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_chapter_title_page_node_type) 
{
#line 226 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_chapter_title_page_node *C = RETRIEVE_POINTER_weave_chapter_title_page_node(N->content);
	WRITE(" - something %d", C->allocation_id);

}
#line 70 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_defn_node_type) 
{
#line 230 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_defn_node *C = RETRIEVE_POINTER_weave_defn_node(N->content);
	WRITE(" <%S>", C->keyword);

}
#line 71 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_source_code_node_type) 
{
#line 234 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_source_code_node *C = RETRIEVE_POINTER_weave_source_code_node(N->content);
	WRITE(" <%S>\n", C->matter);
	for (int i=0; i<L; i++) WRITE("  ");
	WRITE("           ");
	WRITE(" _%S_", C->colouring);

}
#line 72 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_url_node_type) 
{
#line 241 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_url_node *C = RETRIEVE_POINTER_weave_url_node(N->content);
	WRITE(" content <%S> url <%S>", C->content, C->url);

}
#line 73 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_footnote_cue_node_type) 
{
#line 245 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_footnote_cue_node *C = RETRIEVE_POINTER_weave_footnote_cue_node(N->content);
	WRITE(" [%S]", C->cue_text);

}
#line 74 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_begin_footnote_text_node_type) 
{
#line 249 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_begin_footnote_text_node *C = RETRIEVE_POINTER_weave_begin_footnote_text_node(N->content);
	WRITE(" [%S]", C->cue_text);

}
#line 75 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_display_line_node_type) 
{
#line 253 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_display_line_node *C = RETRIEVE_POINTER_weave_display_line_node(N->content);
	WRITE(" <%S>", C->text);

}
#line 76 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_function_defn_node_type) 
{
#line 257 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_function_defn_node *C = RETRIEVE_POINTER_weave_function_defn_node(N->content);
	WRITE(" <%S>", C->fn->function_name);

}
#line 77 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_item_node_type) 
{
#line 261 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_item_node *C = RETRIEVE_POINTER_weave_item_node(N->content);
	WRITE(" depth %d label <%S>", C->depth, C->label);

}
#line 78 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_grammar_index_node_type) 
{
#line 269 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 79 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_inline_node_type) 
{
#line 272 "inweb/literate-module/Chapter 5/Debugging Format.w"
	;

}
#line 80 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_locale_node_type) 
{
#line 275 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_locale_node *C = RETRIEVE_POINTER_weave_locale_node(N->content);
	DebuggingWeaving__show_para(OUT, C->par1);
	if (C->par2) {
		WRITE(" to ");
		DebuggingWeaving__show_para(OUT, C->par2);
	}

}
#line 81 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_maths_node_type) 
{
#line 283 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_maths_node *C = RETRIEVE_POINTER_weave_maths_node(N->content);
	WRITE(" <%S>", C->content);
	if (C->displayed) WRITE(" (displayed)");

}
#line 82 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else if (N->type == weave_extract_node_type) 
{
#line 265 "inweb/literate-module/Chapter 5/Debugging Format.w"
	weave_extract_node *C = RETRIEVE_POINTER_weave_extract_node(N->content);
	WRITE(" <%S>", C->extract);

}
#line 83 "inweb/literate-module/Chapter 5/Debugging Format.w"

	else WRITE(" (no details available)");
	WRITE("\n");
	return TRUE;
}

#line 288 "inweb/literate-module/Chapter 5/Debugging Format.w"
void DebuggingWeaving__show_text(text_stream *OUT, text_stream *text, int limit) {
	WRITE(" <");
	for (int i=0; (i<limit) && (i<Str__len(text)); i++)
		if (Str__get_at(text, i) == '\n')
			WRITE("\\n");
		else
			PUT(Str__get_at(text, i));
	WRITE(">");
	if (Str__len(text) > limit) WRITE(" ... continues to %d chars", Str__len(text));
}

#line 299 "inweb/literate-module/Chapter 5/Debugging Format.w"
void DebuggingWeaving__show_para(text_stream *OUT, ls_paragraph *par) {
	WRITE(" P%S", par->paragraph_number);
	text_stream *title = LiterateSource__par_title(par);
	if (Str__len(title) > 0) WRITE("'%S'", title);
}

#line 305 "inweb/literate-module/Chapter 5/Debugging Format.w"
void DebuggingWeaving__show_mat(text_stream *OUT, int m) {
	switch (m) {
		case COMMENTARY_MATERIAL: WRITE("discussion"); break;
		case MACRO_MATERIAL: WRITE("paragraph macro"); break;
		case DEFINITION_MATERIAL: WRITE("definition"); break;
		case CODE_MATERIAL: WRITE("code"); break;
		case ENDNOTES_MATERIAL: WRITE("endnotes"); break;
		case FOOTNOTES_MATERIAL: WRITE("footnotes"); break;
		default: WRITE("unknown"); break;
	}
}

#line 29 "inweb/literate-module/Chapter 5/TeX Utilities.w"
tex_results *TeXUtilities__new_results(weave_order *wv, filename *CF) {
	tex_results *res = CREATE(tex_results);
	res->overfull_hbox_count = 0;
	res->tex_error_count = 0;
	res->page_count = 0;
	res->pdf_size = 0;
	res->PDF_filename = Filenames__set_extension(CF, TL_IS_4624);
	return res;
}

#line 43 "inweb/literate-module/Chapter 5/TeX Utilities.w"
void TeXUtilities__scan_TeX_log(weave_order *wv, filename *CF) {
	wv->post_processing_results = TeXUtilities__new_results(wv, CF);
	TextFiles__read(CF, FALSE,
		"can't open TeX log file", TRUE, TeXUtilities__scan_console_line, NULL,
		(void *) wv->post_processing_results);
}

#line 51 "inweb/literate-module/Chapter 5/TeX Utilities.w"
void TeXUtilities__scan_console_line(text_stream *line, text_file_position *tfp,
	void *res_V) {
	tex_results *res = (tex_results *) res_V;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line,
		U"Output written %c*? %((%d+) page%c*?(%d+) bytes%).")) {
		res->page_count = Str__atoi(mr.exp[0], 0);
		res->pdf_size = Str__atoi(mr.exp[1], 0);
	}
	if (Regexp__match(&mr, line, U"%c+verfull \\hbox%c+"))
		res->overfull_hbox_count++;
	else if (Str__get_first_char(line) == '!') {
		res->tex_error_count++;
	}
	Regexp__dispose_of(&mr);
}

#line 71 "inweb/literate-module/Chapter 5/TeX Utilities.w"
void TeXUtilities__report_on_post_processing(weave_order *wv) {
	tex_results *res = wv->post_processing_results;
	if (res) {
		PRINT(": %dpp %dK", res->page_count, res->pdf_size/1024);
		if (res->overfull_hbox_count > 0)
			PRINT(", %d overfull hbox(es)", res->overfull_hbox_count);
		if (res->tex_error_count > 0)
			PRINT(", %d error(s)", res->tex_error_count);
	}
}

#line 85 "inweb/literate-module/Chapter 5/TeX Utilities.w"
int TeXUtilities__substitute_post_processing_data(text_stream *to, weave_order *wv,
	text_stream *detail) {
	if (wv) {
		tex_results *res = wv->post_processing_results;
		if (res) {
			if (Str__eq_wide_string(detail, U"PDF Size")) {
				WRITE_TO(to, "%dKB", res->pdf_size/1024);
			} else if (Str__eq_wide_string(detail, U"Extent")) {
				WRITE_TO(to, "%dpp", res->page_count);
			} else if (Str__eq_wide_string(detail, U"Leafname")) {
				Str__copy(to, Filenames__get_leafname(res->PDF_filename));
			} else if (Str__eq_wide_string(detail, U"Errors")) {
				Str__clear(to);
				if ((res->overfull_hbox_count > 0) || (res->tex_error_count > 0))
					WRITE_TO(to, ": ");
				if (res->overfull_hbox_count > 0)
					WRITE_TO(to, "%d overfull line%s",
						res->overfull_hbox_count,
						(res->overfull_hbox_count>1)?"s":"");
				if ((res->overfull_hbox_count > 0) && (res->tex_error_count > 0))
					WRITE_TO(to, ", ");
				if (res->tex_error_count > 0)
					WRITE_TO(to, "%d TeX error%s",
						res->tex_error_count,
						(res->tex_error_count>1)?"s":"");
			} else return FALSE;
			return TRUE;
		}
	}
	return FALSE;
}

#line 125 "inweb/literate-module/Chapter 5/TeX Utilities.w"
void TeXUtilities__remove_math_mode(OUTPUT_STREAM, text_stream *text) {
	TEMPORARY_TEXT(math_matter)
	TeXUtilities__remove_math_mode_range(math_matter, text, 0, Str__len(text)-1);
	WRITE("%S", math_matter);
	DISCARD_TEXT(math_matter)
}

#line 132 "inweb/literate-module/Chapter 5/TeX Utilities.w"
void TeXUtilities__remove_math_mode_range(OUTPUT_STREAM, text_stream *text, int from, int to) {
	for (int i=from; i <= to; i++) {
		
{
#line 156 "inweb/literate-module/Chapter 5/TeX Utilities.w"
	if ((Str__get_at(text, i) == '\\') &&
		(Str__get_at(text, i+1) == 'o') && (Str__get_at(text, i+2) == 'v') &&
		(Str__get_at(text, i+3) == 'e') && (Str__get_at(text, i+4) == 'r') &&
		(Str__get_at(text, i+5) == '{')) {
		int bl = 1;
		int j = i-1;
		for (; j >= from; j--) {
			inchar32_t c = Str__get_at(text, j);
			if (c == '{') {
				bl--;
				if (bl == 0) break;
			}
			if (c == '}') bl++;
		}
		TeXUtilities__remove_math_mode_range(OUT, text, from, j-1);
		WRITE("((");
		TeXUtilities__remove_math_mode_range(OUT, text, j+2, i-2);
		WRITE(") / (");
		j=i+6; bl = 1;
		for (; j <= to; j++) {
			inchar32_t c = Str__get_at(text, j);
			if (c == '}') {
				bl--;
				if (bl == 0) break;
			}
			if (c == '{') bl++;
		}
		TeXUtilities__remove_math_mode_range(OUT, text, i+6, j-1);
		WRITE("))");
		TeXUtilities__remove_math_mode_range(OUT, text, j+2, to);
		return;
	}

}
#line 134 "inweb/literate-module/Chapter 5/TeX Utilities.w"
;
	}
	for (int i=from; i <= to; i++) {
		
{
#line 192 "inweb/literate-module/Chapter 5/TeX Utilities.w"
	if ((Str__get_at(text, i) == '{') && (Str__get_at(text, i+1) == '\\') &&
		(((Str__get_at(text, i+2) == 'r') && (Str__get_at(text, i+3) == 'm')) ||
			((Str__get_at(text, i+2) == 'i') && (Str__get_at(text, i+3) == 't'))) &&
		(Str__get_at(text, i+4) == ' ')) {
		TeXUtilities__remove_math_mode_range(OUT, text, from, i-1);
		int j=i+5;
		for (; j <= to; j++)
			if (Str__get_at(text, j) == '}')
				break;
		TeXUtilities__remove_math_mode_range(OUT, text, i+5, j-1);
		TeXUtilities__remove_math_mode_range(OUT, text, j+1, to);
		return;
	}

}
#line 137 "inweb/literate-module/Chapter 5/TeX Utilities.w"
;
		
{
#line 210 "inweb/literate-module/Chapter 5/TeX Utilities.w"
	if ((Str__get_at(text, i) == '\\') &&
		(Str__get_at(text, i+1) == 's') && (Str__get_at(text, i+2) == 'q') &&
		(Str__get_at(text, i+3) == 'r') && (Str__get_at(text, i+4) == 't') &&
		(Str__get_at(text, i+5) == '{')) {
		if ((Str__get_at(text, i-4) == '{') &&
			(Str__get_at(text, i-3) == '}') &&
			(Str__get_at(text, i-2) == '^') &&
			(Str__get_at(text, i-1) == '3')) {
			TeXUtilities__remove_math_mode_range(OUT, text, from, i-5);
			WRITE(" curt(");
		} else {
			TeXUtilities__remove_math_mode_range(OUT, text, from, i-1);
			WRITE(" sqrt(");
		}
		int j=i+6, bl = 1;
		for (; j <= to; j++) {
			inchar32_t c = Str__get_at(text, j);
			if (c == '}') {
				bl--;
				if (bl == 0) break;
			}
			if (c == '{') bl++;
		}
		TeXUtilities__remove_math_mode_range(OUT, text, i+6, j-1);
		WRITE(")");
		TeXUtilities__remove_math_mode_range(OUT, text, j+1, to);
		return;
	}

}
#line 138 "inweb/literate-module/Chapter 5/TeX Utilities.w"
;
	}
	int math_mode = FALSE;
	for (int i=from; i <= to; i++) {
		switch (Str__get_at(text, i)) {
			case '$':
				if (Str__get_at(text, i+1) == '$') i++;
				math_mode = (math_mode)?FALSE:TRUE; break;
			case '~': if (math_mode) WRITE(" "); else WRITE("~"); break;
			case '\\': 
{
#line 240 "inweb/literate-module/Chapter 5/TeX Utilities.w"
	TEMPORARY_TEXT(macro)
	i++;
	while ((i < Str__len(text)) && (Characters__isalpha(Str__get_at(text, i))))
		PUT_TO(macro, Str__get_at(text, i++));
	if (Str__eq(macro, TL_IS_4625)) 
{
#line 363 "inweb/literate-module/Chapter 5/TeX Utilities.w"
	if (Str__get_at(text, i) == '\\') {
		Str__clear(macro);
		i++;
		while ((i < Str__len(text)) && (Characters__isalpha(Str__get_at(text, i))))
			PUT_TO(macro, Str__get_at(text, i++));
		if (Str__eq(macro, TL_IS_4721)) PUT((inchar32_t) 0x2204);
		else if (Str__eq(macro, TL_IS_4722)) { PUT((inchar32_t) 0x00AC); PUT((inchar32_t) 0x2200); }
		else {
			PRINT("Don't know how to apply '\\not' to '\\%S'\n", macro);
		}
	} else {
		PRINT("Don't know how to apply '\\not' here\n");
	}

}
#line 244 "inweb/literate-module/Chapter 5/TeX Utilities.w"

	else 
{
#line 250 "inweb/literate-module/Chapter 5/TeX Utilities.w"
	if (Str__eq(macro, TL_IS_4626)) WRITE("<=");
	else if (Str__eq(macro, TL_IS_4627)) WRITE(">=");
	else if (Str__eq(macro, TL_IS_4628)) WRITE("~");
	else if (Str__eq(macro, TL_IS_4629)) WRITE("");
	else if (Str__eq(macro, TL_IS_4630)) WRITE("");
	else if (Str__eq(macro, TL_IS_4631)) WRITE("");
	else if (Str__eq(macro, TL_IS_4632)) WRITE("=>");
	else if (Str__eq(macro, TL_IS_4633)) WRITE("<=>");
	else if (Str__eq(macro, TL_IS_4634)) WRITE("-->");
	else if (Str__eq(macro, TL_IS_4635)) WRITE("-->");
	else if (Str__eq(macro, TL_IS_4636)) WRITE("-->");
	else if (Str__eq(macro, TL_IS_4637)) WRITE("<--");
	else if (Str__eq(macro, TL_IS_4638)) WRITE("<--");
	else if (Str__eq(macro, TL_IS_4639)) WRITE("{");
	else if (Str__eq(macro, TL_IS_4640)) WRITE("|");
	else if (Str__eq(macro, TL_IS_4641)) WRITE("}");
	else if (Str__eq(macro, TL_IS_4642)) WRITE(".");
	else if (Str__eq(macro, TL_IS_4643)) WRITE("...");
	else if (Str__eq(macro, TL_IS_4644)) WRITE("...");
	else if (Str__eq(macro, TL_IS_4645)) WRITE("*");
	else if (Str__eq(macro, TL_IS_4646)) WRITE("  ");
	else if (Str__eq(macro, TL_IS_4647)) WRITE("    ");
	else if (Str__eq(macro, TL_IS_4648)) WRITE("TeX");
	else if (Str__eq(macro, TL_IS_4649)) WRITE("!=");
	else if (Str__eq(macro, TL_IS_4650)) WRITE("!=");
	else if (Str__eq(macro, TL_IS_4651)) WRITE("l");
	else if (Str__eq(macro, TL_IS_4652)) WRITE("log");
	else if (Str__eq(macro, TL_IS_4653)) WRITE("exp");
	else if (Str__eq(macro, TL_IS_4654)) WRITE("sin");
	else if (Str__eq(macro, TL_IS_4655)) WRITE("cos");
	else if (Str__eq(macro, TL_IS_4656)) WRITE("tan");
	else if (Str__eq(macro, TL_IS_4657)) WRITE("T");
	else if (Str__eq(macro, TL_IS_4658)) PUT((inchar32_t) 0x0391);
	else if (Str__eq(macro, TL_IS_4659)) PUT((inchar32_t) 0x0392);
	else if (Str__eq(macro, TL_IS_4660)) PUT((inchar32_t) 0x0393);
	else if (Str__eq(macro, TL_IS_4661)) PUT((inchar32_t) 0x0394);
	else if (Str__eq(macro, TL_IS_4662)) PUT((inchar32_t) 0x0395);
	else if (Str__eq(macro, TL_IS_4663)) PUT((inchar32_t) 0x0396);
	else if (Str__eq(macro, TL_IS_4664)) PUT((inchar32_t) 0x0397);
	else if (Str__eq(macro, TL_IS_4665)) PUT((inchar32_t) 0x0398);
	else if (Str__eq(macro, TL_IS_4666)) PUT((inchar32_t) 0x0399);
	else if (Str__eq(macro, TL_IS_4667)) PUT((inchar32_t) 0x039A);
	else if (Str__eq(macro, TL_IS_4668)) PUT((inchar32_t) 0x039B);
	else if (Str__eq(macro, TL_IS_4669)) PUT((inchar32_t) 0x039C);
	else if (Str__eq(macro, TL_IS_4670)) PUT((inchar32_t) 0x039D);
	else if (Str__eq(macro, TL_IS_4671)) PUT((inchar32_t) 0x039E);
	else if (Str__eq(macro, TL_IS_4672)) PUT((inchar32_t) 0x039F);
	else if (Str__eq(macro, TL_IS_4673)) PUT((inchar32_t) 0x03A0);
	else if (Str__eq(macro, TL_IS_4674)) PUT((inchar32_t) 0x03A1);
	else if (Str__eq(macro, TL_IS_4675)) PUT((inchar32_t) 0x03A2);
	else if (Str__eq(macro, TL_IS_4676)) PUT((inchar32_t) 0x03A3);
	else if (Str__eq(macro, TL_IS_4677)) PUT((inchar32_t) 0x03A4);
	else if (Str__eq(macro, TL_IS_4678)) PUT((inchar32_t) 0x03A5);
	else if (Str__eq(macro, TL_IS_4679)) PUT((inchar32_t) 0x03A6);
	else if (Str__eq(macro, TL_IS_4680)) PUT((inchar32_t) 0x03A7);
	else if (Str__eq(macro, TL_IS_4681)) PUT((inchar32_t) 0x03A8);
	else if (Str__eq(macro, TL_IS_4682)) PUT((inchar32_t) 0x03A9);
	else if (Str__eq(macro, TL_IS_4683)) PUT((inchar32_t) 0x03B1);
	else if (Str__eq(macro, TL_IS_4684)) PUT((inchar32_t) 0x03B2);
	else if (Str__eq(macro, TL_IS_4685)) PUT((inchar32_t) 0x03B3);
	else if (Str__eq(macro, TL_IS_4686)) PUT((inchar32_t) 0x03B4);
	else if (Str__eq(macro, TL_IS_4687)) PUT((inchar32_t) 0x03B5);
	else if (Str__eq(macro, TL_IS_4688)) PUT((inchar32_t) 0x03B6);
	else if (Str__eq(macro, TL_IS_4689)) PUT((inchar32_t) 0x03B7);
	else if (Str__eq(macro, TL_IS_4690)) PUT((inchar32_t) 0x03B8);
	else if (Str__eq(macro, TL_IS_4691)) PUT((inchar32_t) 0x03B9);
	else if (Str__eq(macro, TL_IS_4692)) PUT((inchar32_t) 0x03BA);
	else if (Str__eq(macro, TL_IS_4693)) PUT((inchar32_t) 0x03BB);
	else if (Str__eq(macro, TL_IS_4694)) PUT((inchar32_t) 0x03BC);
	else if (Str__eq(macro, TL_IS_4695)) PUT((inchar32_t) 0x03BD);
	else if (Str__eq(macro, TL_IS_4696)) PUT((inchar32_t) 0x03BE);
	else if (Str__eq(macro, TL_IS_4697)) PUT((inchar32_t) 0x03BF);
	else if (Str__eq(macro, TL_IS_4698)) PUT((inchar32_t) 0x03C0);
	else if (Str__eq(macro, TL_IS_4699)) PUT((inchar32_t) 0x03C1);
	else if (Str__eq(macro, TL_IS_4700)) PUT((inchar32_t) 0x03C2);
	else if (Str__eq(macro, TL_IS_4701)) PUT((inchar32_t) 0x03C3);
	else if (Str__eq(macro, TL_IS_4702)) PUT((inchar32_t) 0x03C4);
	else if (Str__eq(macro, TL_IS_4703)) PUT((inchar32_t) 0x03C5);
	else if (Str__eq(macro, TL_IS_4704)) PUT((inchar32_t) 0x03C6);
	else if (Str__eq(macro, TL_IS_4705)) PUT((inchar32_t) 0x03C7);
	else if (Str__eq(macro, TL_IS_4706)) PUT((inchar32_t) 0x03C8);
	else if (Str__eq(macro, TL_IS_4707)) PUT((inchar32_t) 0x03C9);
	else if (Str__eq(macro, TL_IS_4708)) PUT((inchar32_t) 0x2203);
	else if (Str__eq(macro, TL_IS_4709)) PUT((inchar32_t) 0x2208);
	else if (Str__eq(macro, TL_IS_4710)) PUT((inchar32_t) 0x2200);
	else if (Str__eq(macro, TL_IS_4711)) PUT((inchar32_t) 0x2229);
	else if (Str__eq(macro, TL_IS_4712)) PUT((inchar32_t) 0x2205);
	else if (Str__eq(macro, TL_IS_4713)) PUT((inchar32_t) 0x2286);
	else if (Str__eq(macro, TL_IS_4714)) PUT((inchar32_t) 0x2227);
	else if (Str__eq(macro, TL_IS_4715)) PUT((inchar32_t) 0x2228);
	else if (Str__eq(macro, TL_IS_4716)) PUT((inchar32_t) 0x00AC);
	else if (Str__eq(macro, TL_IS_4717)) PUT((inchar32_t) 0x03A3);
	else if (Str__eq(macro, TL_IS_4718)) PUT((inchar32_t) 0x03A0);
	else {
		if (Str__len(macro) > 0) {
			int suspect = TRUE;
			LOOP_THROUGH_TEXT(pos, macro) {
				inchar32_t c = Str__get(pos);
				if ((c >= 'A') && (c <= 'Z')) continue;
				if ((c >= 'a') && (c <= 'z')) continue;
				suspect = FALSE;
			}
			if (Str__eq(macro, TL_IS_4719)) suspect = FALSE;
			if (Str__eq(macro, TL_IS_4720)) suspect = FALSE;
			if (suspect)
				PRINT("[Passing through unknown TeX macro \\%S:\n  %S\n", macro, text);
		}
		WRITE("\\%S", macro);
	}

}
#line 245 "inweb/literate-module/Chapter 5/TeX Utilities.w"
;
	DISCARD_TEXT(macro)
	i--;

}
#line 147 "inweb/literate-module/Chapter 5/TeX Utilities.w"
; break;
			default: PUT(Str__get_at(text, i)); break;
		}
	}
}

#line 10 "inweb/literate-module/Chapter 6/Makefiles.w"
linked_list *Makefiles__write(ls_web *W, filename *prototype, filename *F,
	text_stream *platform) {
	linked_list *L = NEW_LINKED_LIST(preprocessor_macro);
	Preprocessor__new_macro(L,
		TL_IS_4723, NULL,
		Makefiles__platform_settings_expander, NULL);
	Preprocessor__new_macro(L,
		TL_IS_4724, NULL,
		Makefiles__identity_settings_expander, NULL);
	preprocessor_macro *mf = Preprocessor__new_macro(L,
		TL_IS_4725, TL_IS_4726,
		Makefiles__modify_filenames_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(mf);
	Preprocessor__new_macro(L,
		TL_IS_4727, TL_IS_4728,
		Makefiles__component_expander, NULL);
	Preprocessor__new_macro(L,
		TL_IS_4729, TL_IS_4730,
		Makefiles__dependent_files_expander, NULL);
	Preprocessor__new_loop_macro(L,
		TL_IS_4731, TL_IS_4732,
		Makefiles__components_expander, NULL);

	makefile_specifics *specifics = CREATE(makefile_specifics);
	
{
#line 58 "inweb/literate-module/Chapter 6/Makefiles.w"
	specifics->for_web = W;
	specifics->tools_dictionary = Dictionaries__new(16, FALSE);
	specifics->webs_dictionary = Dictionaries__new(16, FALSE);
	specifics->modules_dictionary = Dictionaries__new(16, FALSE);
	specifics->which_platform = platform;

}
#line 34 "inweb/literate-module/Chapter 6/Makefiles.w"
;

	text_stream *header = Str__new();
	WRITE_TO(header, "# This makefile was automatically written by inweb make-makefile\n");
	WRITE_TO(header, "# and is not intended for human editing\n\n");
	WRITE_TO(STDOUT, "(Read script from %f)\n", prototype);

	return Preprocessor__preprocess(prototype, F, header, L,
		STORE_POINTER_makefile_specifics(specifics), '#', ISO_ENC);
}

#line 67 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__identity_settings_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	makefile_specifics *specifics = RETRIEVE_POINTER_makefile_specifics(PPS->specifics);
	text_stream *OUT = PPS->dest;
	WRITE("INWEB = "); Makefiles__pathname_slashed(OUT, Pathnames__path_to_inweb()); WRITE("/Tangled/inweb\n");
	pathname *path_to_intest = Pathnames__down(Pathnames__up(Pathnames__path_to_inweb()), TL_IS_4733);
	WRITE("INTEST = "); Makefiles__pathname_slashed(OUT, path_to_intest); WRITE("/Tangled/intest\n");
	if (specifics->for_web) {
		WRITE("MYNAME = %S\n", Pathnames__directory_name(specifics->for_web->path_to_web));
		WRITE("ME = "); Makefiles__pathname_slashed(OUT, specifics->for_web->path_to_web);
		WRITE("\n");
		PPS->last_line_was_blank = FALSE;
	}
}

#line 89 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__platform_settings_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	makefile_specifics *specifics = RETRIEVE_POINTER_makefile_specifics(PPS->specifics);
	text_stream *INWEBPLATFORM = Str__duplicate(specifics->which_platform);
	if (Str__len(INWEBPLATFORM) == 0) {
		filename *ps = Filenames__in(Pathnames__path_to_inweb(), TL_IS_4734);
		TextFiles__read(ps, FALSE, "can't open platform settings file",
			TRUE, Makefiles__seek_INWEBPLATFORM, NULL, INWEBPLATFORM);
	}
	if (Str__len(INWEBPLATFORM) == 0) {
		Errors__in_text_file(
			"found platform settings file, but it does not set INWEBPLATFORM", tfp);
	} else {
		pathname *P = Pathnames__down(Pathnames__path_to_inweb(), TL_IS_4735);
		P = Pathnames__down(P, TL_IS_4736);
		WRITE_TO(INWEBPLATFORM, ".mkscript");
		filename *F = Filenames__in(P, INWEBPLATFORM);
		TextFiles__read(F, FALSE, "can't open platform definitions file",
			TRUE, Preprocessor__scan_line, NULL, PPS);
		WRITE_TO(STDOUT, "(Read definitions file '%S' from ", INWEBPLATFORM);
		Pathnames__to_text_relative(STDOUT, Pathnames__path_to_inweb(), P);
		WRITE_TO(STDOUT, ")\n");
	}
}

#line 114 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__seek_INWEBPLATFORM(text_stream *line, text_file_position *tfp, void *X) {
	text_stream *OUT = (text_stream *) X;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U" *INWEBPLATFORM = (%C+) *")) WRITE("%S", mr.exp[0]);
	Regexp__dispose_of(&mr);
}

#line 124 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__modify_filenames_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *OUT = PPS->dest;

	text_stream *original = parameter_values[0];
	text_stream *suffix = parameter_values[1];
	text_stream *prefix = parameter_values[2];

	inchar32_t previous = 'X'; int quoted = FALSE, boundary = FALSE;
	TEMPORARY_TEXT(captured)
	LOOP_THROUGH_TEXT(pos, original) {
		inchar32_t c = Str__get(pos);
		if (c == '\'') { quoted = quoted?FALSE:TRUE; }
		if (Characters__is_whitespace(c)) {
			if ((previous != '\\') && (quoted == FALSE)) boundary = TRUE;
		} else {
			if (boundary) 
{
#line 151 "inweb/literate-module/Chapter 6/Makefiles.w"
	Str__trim_white_space(captured);
	if (Str__len(captured) > 0) {
		int in_quotes = FALSE;
		if ((Str__get_first_char(captured) == '\'') && (Str__get_last_char(captured) == '\'')) {
			Str__delete_first_character(captured);
			Str__delete_last_character(captured);
			in_quotes = TRUE;
		}
		if (in_quotes) WRITE("'");
		int last_slash = -1;
		for (int i=0; i<Str__len(captured); i++)
			if (Str__get_at(captured, i) == '/')
				last_slash = i;
		int last_dot = Str__len(captured);
		for (int i=last_slash+1; i<Str__len(captured); i++)
			if (Str__get_at(captured, i) == '.')
				last_dot = i;
		for (int i=0; i<=last_slash; i++) PUT(Str__get_at(captured, i));
		WRITE("%S", prefix);
		for (int i=last_slash+1; i<last_dot; i++) PUT(Str__get_at(captured, i));
		WRITE("%S", suffix);
		for (int i=last_dot; i<Str__len(captured); i++) PUT(Str__get_at(captured, i));
		if (in_quotes) WRITE("'");
		Str__clear(captured);
		WRITE(" ");
	}

}
#line 140 "inweb/literate-module/Chapter 6/Makefiles.w"
;
			boundary = FALSE;
		}
		PUT_TO(captured, c);
		previous = c;
	}
	
{
#line 151 "inweb/literate-module/Chapter 6/Makefiles.w"
	Str__trim_white_space(captured);
	if (Str__len(captured) > 0) {
		int in_quotes = FALSE;
		if ((Str__get_first_char(captured) == '\'') && (Str__get_last_char(captured) == '\'')) {
			Str__delete_first_character(captured);
			Str__delete_last_character(captured);
			in_quotes = TRUE;
		}
		if (in_quotes) WRITE("'");
		int last_slash = -1;
		for (int i=0; i<Str__len(captured); i++)
			if (Str__get_at(captured, i) == '/')
				last_slash = i;
		int last_dot = Str__len(captured);
		for (int i=last_slash+1; i<Str__len(captured); i++)
			if (Str__get_at(captured, i) == '.')
				last_dot = i;
		for (int i=0; i<=last_slash; i++) PUT(Str__get_at(captured, i));
		WRITE("%S", prefix);
		for (int i=last_slash+1; i<last_dot; i++) PUT(Str__get_at(captured, i));
		WRITE("%S", suffix);
		for (int i=last_dot; i<Str__len(captured); i++) PUT(Str__get_at(captured, i));
		if (in_quotes) WRITE("'");
		Str__clear(captured);
		WRITE(" ");
	}

}
#line 146 "inweb/literate-module/Chapter 6/Makefiles.w"

	DISCARD_TEXT(captured)
}

#line 181 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__component_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	makefile_specifics *specifics = RETRIEVE_POINTER_makefile_specifics(PPS->specifics);
	text_stream *OUT = PPS->dest;

	text_stream *symbol = parameter_values[0];
	text_stream *webname = parameter_values[1];
	text_stream *path = parameter_values[2];
	text_stream *set = parameter_values[3];
	text_stream *category = parameter_values[4];

	if (Str__eq(category, TL_IS_4737)) {
		int marker = MAKEFILE_TOOL_MOM;
		dictionary *D = specifics->tools_dictionary;
		
{
#line 214 "inweb/literate-module/Chapter 6/Makefiles.w"
	wcl_declaration *dec = WCL__read_web_or_halt(Pathnames__from_text(path), NULL, NULL);
	ls_web *Wm = WebStructure__from_declaration(dec);
	Wm->main_module->module_name = Str__duplicate(symbol);
	Wm->main_module->module_tag = Str__duplicate(set);
	Wm->main_module->origin_marker = marker;
	Dictionaries__create(D, symbol);
	Dictionaries__write_value(D, symbol, Wm);

}
#line 195 "inweb/literate-module/Chapter 6/Makefiles.w"
;
		
{
#line 223 "inweb/literate-module/Chapter 6/Makefiles.w"
	WRITE("%SLEAF = %S\n", symbol, webname);
	WRITE("%SWEB = %S\n", symbol, path);
	WRITE("%SMAKER = $(%SWEB)/%S.mk\n", symbol, symbol, webname);
	WRITE("%SX = $(%SWEB)/Tangled/%S\n", symbol, symbol, webname);

}
#line 196 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	} else if (Str__eq(category, TL_IS_4738)) {
		int marker = MAKEFILE_WEB_MOM;
		dictionary *D = specifics->webs_dictionary;
		
{
#line 214 "inweb/literate-module/Chapter 6/Makefiles.w"
	wcl_declaration *dec = WCL__read_web_or_halt(Pathnames__from_text(path), NULL, NULL);
	ls_web *Wm = WebStructure__from_declaration(dec);
	Wm->main_module->module_name = Str__duplicate(symbol);
	Wm->main_module->module_tag = Str__duplicate(set);
	Wm->main_module->origin_marker = marker;
	Dictionaries__create(D, symbol);
	Dictionaries__write_value(D, symbol, Wm);

}
#line 200 "inweb/literate-module/Chapter 6/Makefiles.w"
;
		
{
#line 223 "inweb/literate-module/Chapter 6/Makefiles.w"
	WRITE("%SLEAF = %S\n", symbol, webname);
	WRITE("%SWEB = %S\n", symbol, path);
	WRITE("%SMAKER = $(%SWEB)/%S.mk\n", symbol, symbol, webname);
	WRITE("%SX = $(%SWEB)/Tangled/%S\n", symbol, symbol, webname);

}
#line 201 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	} else if (Str__eq(category, TL_IS_4739)) {
		int marker = MAKEFILE_MODULE_MOM;
		dictionary *D = specifics->modules_dictionary;
		
{
#line 214 "inweb/literate-module/Chapter 6/Makefiles.w"
	wcl_declaration *dec = WCL__read_web_or_halt(Pathnames__from_text(path), NULL, NULL);
	ls_web *Wm = WebStructure__from_declaration(dec);
	Wm->main_module->module_name = Str__duplicate(symbol);
	Wm->main_module->module_tag = Str__duplicate(set);
	Wm->main_module->origin_marker = marker;
	Dictionaries__create(D, symbol);
	Dictionaries__write_value(D, symbol, Wm);

}
#line 205 "inweb/literate-module/Chapter 6/Makefiles.w"
;
		
{
#line 223 "inweb/literate-module/Chapter 6/Makefiles.w"
	WRITE("%SLEAF = %S\n", symbol, webname);
	WRITE("%SWEB = %S\n", symbol, path);
	WRITE("%SMAKER = $(%SWEB)/%S.mk\n", symbol, symbol, webname);
	WRITE("%SX = $(%SWEB)/Tangled/%S\n", symbol, symbol, webname);

}
#line 206 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	} else {
		Errors__in_text_file("category should be 'tool', 'module' or 'web'", tfp);
	}
	PPS->last_line_was_blank = FALSE;
}

#line 231 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__components_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	Preprocessor__set_loop_var_name(loop, TL_IS_4740);
	text_stream *category = parameter_values[0];
	text_stream *set = parameter_values[1];
	if (Str__len(set) == 0) set = TL_IS_4741;
	if (Str__eq(category, TL_IS_4742)) {
		int marker = MAKEFILE_TOOL_MOM;
		
{
#line 252 "inweb/literate-module/Chapter 6/Makefiles.w"
	ls_module *M;
	LOOP_OVER(M, ls_module) {
		if ((M->origin_marker == marker) &&
			((Str__eq(set, TL_IS_4745)) || (Str__eq(set, M->module_tag)))) {
			text_stream *value = M->module_name;
			Preprocessor__add_loop_iteration(loop, value);
		}
	}

}
#line 239 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	} else if (Str__eq(category, TL_IS_4743)) {
		int marker = MAKEFILE_WEB_MOM;
		
{
#line 252 "inweb/literate-module/Chapter 6/Makefiles.w"
	ls_module *M;
	LOOP_OVER(M, ls_module) {
		if ((M->origin_marker == marker) &&
			((Str__eq(set, TL_IS_4745)) || (Str__eq(set, M->module_tag)))) {
			text_stream *value = M->module_name;
			Preprocessor__add_loop_iteration(loop, value);
		}
	}

}
#line 242 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	} else if (Str__eq(category, TL_IS_4744)) {
		int marker = MAKEFILE_MODULE_MOM;
		
{
#line 252 "inweb/literate-module/Chapter 6/Makefiles.w"
	ls_module *M;
	LOOP_OVER(M, ls_module) {
		if ((M->origin_marker == marker) &&
			((Str__eq(set, TL_IS_4745)) || (Str__eq(set, M->module_tag)))) {
			text_stream *value = M->module_name;
			Preprocessor__add_loop_iteration(loop, value);
		}
	}

}
#line 245 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	} else {
		Errors__in_text_file("category should be 'tool', 'module' or 'web'", tfp);
	}
}

#line 264 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__dependent_files_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	makefile_specifics *specifics = RETRIEVE_POINTER_makefile_specifics(PPS->specifics);
	text_stream *OUT = PPS->dest;

	text_stream *tool = parameter_values[0];
	text_stream *modules = parameter_values[1];
	text_stream *both = parameter_values[2];
	if (Str__len(tool) > 0) {
		if (Dictionaries__find(specifics->tools_dictionary, tool)) {
			ls_web *Wm = Dictionaries__read_value(specifics->tools_dictionary, tool);
			Makefiles__pattern(OUT, Makefiles__all_sections_in_module(Wm->main_module), Wm->contents_filename);
		} else if (Dictionaries__find(specifics->webs_dictionary, tool)) {
			ls_web *Wm = Dictionaries__read_value(specifics->webs_dictionary, tool);
			Makefiles__pattern(OUT, Makefiles__all_sections_in_module(Wm->main_module), Wm->contents_filename);
		} else {
			TEMPORARY_TEXT(erm)
			WRITE_TO(erm, "unknown tool '%S' to find dependencies for", tool);
			Errors__in_text_file_S(erm, tfp);
			DISCARD_TEXT(erm)
		}
	} else if (Str__len(modules) > 0) {
		if (Dictionaries__find(specifics->modules_dictionary, modules)) {
			ls_web *Wm = Dictionaries__read_value(specifics->modules_dictionary, modules);
			Makefiles__pattern(OUT, Makefiles__all_sections(Wm), Wm->contents_filename);
		} else {
			TEMPORARY_TEXT(erm)
			WRITE_TO(erm, "unknown module '%S' to find dependencies for", modules);
			Errors__in_text_file_S(erm, tfp);
			DISCARD_TEXT(erm)
		}
	} else if (Str__len(both) > 0) {
		if (Dictionaries__find(specifics->tools_dictionary, both)) {
			ls_web *Wm = Dictionaries__read_value(specifics->tools_dictionary, both);
			Makefiles__pattern(OUT, Makefiles__all_sections(Wm), Wm->contents_filename);
		} else if (Dictionaries__find(specifics->webs_dictionary, both)) {
			ls_web *Wm = Dictionaries__read_value(specifics->webs_dictionary, both);
			Makefiles__pattern(OUT, Makefiles__all_sections(Wm), Wm->contents_filename);
		} else {
			TEMPORARY_TEXT(erm)
			WRITE_TO(erm, "unknown tool '%S' to find dependencies for", both);
			Errors__in_text_file_S(erm, tfp);
			DISCARD_TEXT(erm)
		}
	} else {
		Makefiles__pattern(OUT, Makefiles__all_sections(specifics->for_web),
			specifics->for_web->contents_filename);
	}
	WRITE("\n");
	PPS->last_line_was_blank = FALSE;
}

#line 316 "inweb/literate-module/Chapter 6/Makefiles.w"
linked_list *Makefiles__all_sections(ls_web *W) {
	linked_list *L = NEW_LINKED_LIST(ls_section);
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			ADD_TO_LINKED_LIST(S, ls_section, L);
	return L;
}

#line 326 "inweb/literate-module/Chapter 6/Makefiles.w"
linked_list *Makefiles__all_sections_in_module(ls_module *M) {
	linked_list *L = NEW_LINKED_LIST(ls_section);
	ls_chapter *C;
	ls_section *S;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, M->chapters)
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections)
			ADD_TO_LINKED_LIST(S, ls_section, L);
	return L;
}

#line 340 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__pattern(OUTPUT_STREAM, linked_list *L, filename *F) {
	dictionary *patterns_done = Dictionaries__new(16, TRUE);
	if (F) 
{
#line 351 "inweb/literate-module/Chapter 6/Makefiles.w"
	pathname *P = Filenames__up(F);
	TEMPORARY_TEXT(leaf_pattern)
	WRITE_TO(leaf_pattern, "%S", Pathnames__directory_name(P));
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, leaf_pattern, U"Chapter %d*")) {
		Str__clear(leaf_pattern); WRITE_TO(leaf_pattern, "Chapter*");
	} else if (Regexp__match(&mr, leaf_pattern, U"Appendix %C")) {
		Str__clear(leaf_pattern); WRITE_TO(leaf_pattern, "Appendix*");
	}
	Regexp__dispose_of(&mr);
	TEMPORARY_TEXT(tester)
	WRITE_TO(tester, "%p/%S/*", Pathnames__up(P), leaf_pattern);
	DISCARD_TEXT(leaf_pattern)
	Filenames__write_extension(tester, F);
	if (Dictionaries__find(patterns_done, tester) == NULL) {
		WRITE_TO(Dictionaries__create_text(patterns_done, tester), "got this");
		WRITE(" ");
		LOOP_THROUGH_TEXT(pos, tester) {
			inchar32_t c = Str__get(pos);
			if (c == ' ') PUT('\\');
			PUT(c);
		}
	}
	DISCARD_TEXT(tester)

}
#line 342 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	ls_section *Sm;
	LOOP_OVER_LINKED_LIST(Sm, ls_section, L) {
		filename *F = Sm->source_file_for_section;
		
{
#line 351 "inweb/literate-module/Chapter 6/Makefiles.w"
	pathname *P = Filenames__up(F);
	TEMPORARY_TEXT(leaf_pattern)
	WRITE_TO(leaf_pattern, "%S", Pathnames__directory_name(P));
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, leaf_pattern, U"Chapter %d*")) {
		Str__clear(leaf_pattern); WRITE_TO(leaf_pattern, "Chapter*");
	} else if (Regexp__match(&mr, leaf_pattern, U"Appendix %C")) {
		Str__clear(leaf_pattern); WRITE_TO(leaf_pattern, "Appendix*");
	}
	Regexp__dispose_of(&mr);
	TEMPORARY_TEXT(tester)
	WRITE_TO(tester, "%p/%S/*", Pathnames__up(P), leaf_pattern);
	DISCARD_TEXT(leaf_pattern)
	Filenames__write_extension(tester, F);
	if (Dictionaries__find(patterns_done, tester) == NULL) {
		WRITE_TO(Dictionaries__create_text(patterns_done, tester), "got this");
		WRITE(" ");
		LOOP_THROUGH_TEXT(pos, tester) {
			inchar32_t c = Str__get(pos);
			if (c == ' ') PUT('\\');
			PUT(c);
		}
	}
	DISCARD_TEXT(tester)

}
#line 346 "inweb/literate-module/Chapter 6/Makefiles.w"
;
	}
}

#line 381 "inweb/literate-module/Chapter 6/Makefiles.w"
void Makefiles__pathname_slashed(OUTPUT_STREAM, pathname *P) {
	TEMPORARY_TEXT(PT)
	WRITE_TO(PT, "%p", P);
	LOOP_THROUGH_TEXT(pos, PT) {
		inchar32_t c = Str__get(pos);
		if (c == ' ') WRITE("\\ ");
		else PUT(c);
	}
	DISCARD_TEXT(PT)
}

#line 8 "inweb/literate-module/Chapter 6/Git Support.w"
linked_list *Git__write_gitignore(filename *prototype, filename *F) {
	linked_list *L = NEW_LINKED_LIST(preprocessor_macro);
	Preprocessor__new_macro(L, TL_IS_4746, NULL, Git__basics_expander, NULL);
	text_stream *header = Str__new();
	WRITE_TO(header, "# This gitignore was automatically written by inweb make-gitignore\n");
	WRITE_TO(header, "# and is not intended for human editing\n\n");
	WRITE_TO(STDOUT, "(Read script from %f)\n", prototype);
	return Preprocessor__preprocess(prototype, F, header, L, NULL_GENERAL_POINTER, '#', ISO_ENC);
}

#line 22 "inweb/literate-module/Chapter 6/Git Support.w"
void Git__basics_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	filename *prototype = Filenames__in(Pathnames__path_to_inweb_materials(), TL_IS_4747);
	TextFiles__read(prototype, FALSE, "can't open basic .gitignore file",
		TRUE, Preprocessor__scan_line, NULL, PPS);
	WRITE_TO(STDOUT, "(Read basics.giscript from %f)\n", prototype);
}

#line 16 "inweb/literate-module/Chapter 6/Readme Writeme.w"
linked_list *Readme__write(filename *prototype, filename *F, ls_web *W, ls_colony *C, ls_colony_member *CM) {
	linked_list *L = NEW_LINKED_LIST(preprocessor_macro);
	preprocessor_macro *mm = Preprocessor__new_macro(L,
		TL_IS_4748, TL_IS_4749,
		Readme__bibliographic_expander, NULL);
	preprocessor_macro *mm2 = Preprocessor__new_macro(L,
		TL_IS_4750, TL_IS_4751,
		Readme__bibliographic_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(mm);
	Preprocessor__do_not_suppress_whitespace(mm2);
	preprocessor_macro *vm = Preprocessor__new_macro(L,
		TL_IS_4752, TL_IS_4753,
		Readme__version_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(vm);
	preprocessor_macro *dm = Preprocessor__new_macro(L,
		TL_IS_4754, TL_IS_4755,
		Readme__date_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(dm);
	preprocessor_macro *lwm = Preprocessor__new_macro(L,
		TL_IS_4756, NULL,
		Readme__list_of_webs_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(lwm);
	preprocessor_macro *wm = Preprocessor__new_macro(L,
		TL_IS_4757, NULL,
		Readme__web_expander, NULL);
	Preprocessor__do_not_suppress_whitespace(wm);
	inweb_reference_data *ird = CREATE(inweb_reference_data);
	ird->W = W; ird->C = C; ird->CM = CM;
	return Preprocessor__preprocess(prototype, F, NULL, L,
		STORE_POINTER_inweb_reference_data(ird), '/', ISO_ENC);
}

#line 51 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__bibliographic_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inweb_reference_data *ird = RETRIEVE_POINTER_inweb_reference_data(PPS->specifics);
	text_stream *datum = parameter_values[0];
	text_stream *asset_name = parameter_values[1];
	text_stream *OUT = PPS->dest;
	
{
#line 61 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if ((Readme__refers_to(asset_name, ird->W)) || (Str__len(asset_name) == 0)) {
		ls_web *W = NULL;
		ls_colony_member *CM = ird->CM;
		if (ird->W) {
			W = ird->W;
		} else if (ird->C) {
			CM = FIRST_IN_LINKED_LIST(ls_colony_member, ird->C->members);
			if (CM) {
				Colonies__fully_load_member(CM);
				W = CM->loaded;
			}
		} else if (ird->CM) {
			Colonies__fully_load_member(ird->CM);
			W = ird->CM->loaded;
		}

		
{
#line 96 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (W) {
		if (Bibliographic__look_up_datum(W, datum)) {
			WRITE("%S", Bibliographic__get_datum(W, datum));
		} else {
			text_stream *id = Bibliographic__get_datum(W, TL_IS_4758);
			if (CM) id = CM->name;
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "the web '%S' does not provide '%S'", id, datum);
			Preprocessor__error(PPS, tfp, err);
			DISCARD_TEXT(err)
			WRITE("{%S}", datum);
		}
	} else {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot see which web should provide '%S'", datum);
		Preprocessor__error(PPS, tfp, err);
		DISCARD_TEXT(err)
		WRITE("{%S}", datum);
	}

}
#line 77 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
		return;
	}
	if (ird->C) {
		ls_colony_member *CM = Colonies__find(ird->C, asset_name);
		if (CM) {
			Colonies__fully_load_member(CM);
			ls_web *W = CM->loaded;
			
{
#line 96 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (W) {
		if (Bibliographic__look_up_datum(W, datum)) {
			WRITE("%S", Bibliographic__get_datum(W, datum));
		} else {
			text_stream *id = Bibliographic__get_datum(W, TL_IS_4758);
			if (CM) id = CM->name;
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "the web '%S' does not provide '%S'", id, datum);
			Preprocessor__error(PPS, tfp, err);
			DISCARD_TEXT(err)
			WRITE("{%S}", datum);
		}
	} else {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot see which web should provide '%S'", datum);
		Preprocessor__error(PPS, tfp, err);
		DISCARD_TEXT(err)
		WRITE("{%S}", datum);
	}

}
#line 85 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
			return;
		}
	}
	TEMPORARY_TEXT(err)
	WRITE_TO(err, "cannot see a web called '%S'", asset_name);
	Preprocessor__error(PPS, tfp, err);
	DISCARD_TEXT(err)
	WRITE("{%S}", datum);

}
#line 57 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
}

#line 119 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__version_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	Readme__details_expander(TRUE, mm, PPS, parameter_values, loop, tfp);
}

#line 124 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__date_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	Readme__details_expander(FALSE, mm, PPS, parameter_values, loop, tfp);
}

#line 129 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__details_expander(int version, preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inweb_reference_data *ird = RETRIEVE_POINTER_inweb_reference_data(PPS->specifics);
	pathname *home = NULL;
	if (ird->C) home = Colonies__base_pathname(ird->C);
	text_stream *web_name = parameter_values[0];
	text_stream *program_name = parameter_values[1];
	text_stream *template_name = parameter_values[2];
	text_stream *extension_name = parameter_values[3];
	text_stream *inform6_name = parameter_values[4];
	text_stream *OUT = PPS->dest;
	if (Str__len(web_name) > 0) {
		text_stream *datum = TL_IS_4759;
		text_stream *asset_name = web_name;
		
{
#line 61 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if ((Readme__refers_to(asset_name, ird->W)) || (Str__len(asset_name) == 0)) {
		ls_web *W = NULL;
		ls_colony_member *CM = ird->CM;
		if (ird->W) {
			W = ird->W;
		} else if (ird->C) {
			CM = FIRST_IN_LINKED_LIST(ls_colony_member, ird->C->members);
			if (CM) {
				Colonies__fully_load_member(CM);
				W = CM->loaded;
			}
		} else if (ird->CM) {
			Colonies__fully_load_member(ird->CM);
			W = ird->CM->loaded;
		}

		
{
#line 96 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (W) {
		if (Bibliographic__look_up_datum(W, datum)) {
			WRITE("%S", Bibliographic__get_datum(W, datum));
		} else {
			text_stream *id = Bibliographic__get_datum(W, TL_IS_4758);
			if (CM) id = CM->name;
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "the web '%S' does not provide '%S'", id, datum);
			Preprocessor__error(PPS, tfp, err);
			DISCARD_TEXT(err)
			WRITE("{%S}", datum);
		}
	} else {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot see which web should provide '%S'", datum);
		Preprocessor__error(PPS, tfp, err);
		DISCARD_TEXT(err)
		WRITE("{%S}", datum);
	}

}
#line 77 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
		return;
	}
	if (ird->C) {
		ls_colony_member *CM = Colonies__find(ird->C, asset_name);
		if (CM) {
			Colonies__fully_load_member(CM);
			ls_web *W = CM->loaded;
			
{
#line 96 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (W) {
		if (Bibliographic__look_up_datum(W, datum)) {
			WRITE("%S", Bibliographic__get_datum(W, datum));
		} else {
			text_stream *id = Bibliographic__get_datum(W, TL_IS_4758);
			if (CM) id = CM->name;
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "the web '%S' does not provide '%S'", id, datum);
			Preprocessor__error(PPS, tfp, err);
			DISCARD_TEXT(err)
			WRITE("{%S}", datum);
		}
	} else {
		TEMPORARY_TEXT(err)
		WRITE_TO(err, "cannot see which web should provide '%S'", datum);
		Preprocessor__error(PPS, tfp, err);
		DISCARD_TEXT(err)
		WRITE("{%S}", datum);
	}

}
#line 85 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
			return;
		}
	}
	TEMPORARY_TEXT(err)
	WRITE_TO(err, "cannot see a web called '%S'", asset_name);
	Preprocessor__error(PPS, tfp, err);
	DISCARD_TEXT(err)
	WRITE("{%S}", datum);

}
#line 143 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
	} else if (Str__len(program_name) > 0) {
		writeme_asset *A = Readme__find_asset(program_name);
		filename *rmt_vn = Filenames__in(Pathnames__from_text_relative(home, program_name), TL_IS_4760);
		if (TextFiles__exists(rmt_vn)) {
			
{
#line 303 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	A->identified = TRUE;
	TextFiles__read(rmt_vn, FALSE, "unable to read README file from website template", TRUE,
		&Readme__readme_harvester, NULL, A);

}
#line 148 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
			
{
#line 188 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (version) WRITE("%S", A->version);
	else WRITE("%S", A->date);

}
#line 149 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
		} else {
			rmt_vn = Filenames__in(Pathnames__from_text_relative(home, program_name), TL_IS_4761);
			if (TextFiles__exists(rmt_vn)) {
				
{
#line 303 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	A->identified = TRUE;
	TextFiles__read(rmt_vn, FALSE, "unable to read README file from website template", TRUE,
		&Readme__readme_harvester, NULL, A);

}
#line 153 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
				
{
#line 188 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (version) WRITE("%S", A->version);
	else WRITE("%S", A->date);

}
#line 154 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
			} else {
				Preprocessor__error(PPS, tfp, TL_IS_4762);
			}
		}
	} else if (Str__len(template_name) > 0) {
		writeme_asset *A = Readme__find_asset(template_name);
		filename *template_vn = Filenames__in(Pathnames__from_text_relative(home, template_name), TL_IS_4763);
		if (TextFiles__exists(template_vn)) {
			
{
#line 298 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	A->identified = TRUE;
	TextFiles__read(template_vn, FALSE, "unable to read manifest file from website template", TRUE,
		&Readme__template_harvester, NULL, A);

}
#line 163 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
			
{
#line 188 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (version) WRITE("%S", A->version);
	else WRITE("%S", A->date);

}
#line 164 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
		} else {
			Preprocessor__error(PPS, tfp, TL_IS_4764);
		}
	} else if (Str__len(extension_name) > 0) {
		writeme_asset *A = Readme__find_asset(extension_name);
		
{
#line 288 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	A->identified = TRUE;
	TextFiles__read(Filenames__from_text_relative(home, program_name), FALSE, "unable to read extension", TRUE,
		&Readme__extension_harvester, NULL, A);

}
#line 170 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
		
{
#line 188 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (version) WRITE("%S", A->version);
	else WRITE("%S", A->date);

}
#line 171 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
	} else if (Str__len(inform6_name) > 0) {
		writeme_asset *A = Readme__find_asset(inform6_name);
		filename *I6_vn = Filenames__in(
			Pathnames__down(Pathnames__from_text_relative(home, inform6_name), TL_IS_4765), TL_IS_4766);
		if (TextFiles__exists(I6_vn)) {
			
{
#line 293 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	A->identified = TRUE;
	TextFiles__read(I6_vn, FALSE, "unable to read header file from I6 source", TRUE,
		&Readme__header_harvester, NULL, A);

}
#line 177 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
			
{
#line 188 "inweb/literate-module/Chapter 6/Readme Writeme.w"
	if (version) WRITE("%S", A->version);
	else WRITE("%S", A->date);

}
#line 178 "inweb/literate-module/Chapter 6/Readme Writeme.w"
;
		} else {
			Preprocessor__error(PPS, tfp, TL_IS_4767);
		}
	} else {
		Preprocessor__error(PPS, tfp, TL_IS_4768);
	}
}

#line 194 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__list_of_webs_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inweb_reference_data *ird = RETRIEVE_POINTER_inweb_reference_data(PPS->specifics);
	text_stream *OUT = PPS->dest;
	if (ird->C) {
		int N = 0;
		ls_colony_member *CM;
		LOOP_OVER_LINKED_LIST(CM, ls_colony_member, ird->C->members) {
			if (N++ > 0) WRITE(", ");
			WRITE("%S", CM->name);
		}
	} else if (ird->W) {
		if (ird->W->single_file)
			Filenames__write_unextended_leafname(OUT, ird->W->single_file);
		else
			WRITE("%S", Pathnames__directory_name(ird->W->path_to_web));
	}
}

#line 213 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__web_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	inweb_reference_data *ird = RETRIEVE_POINTER_inweb_reference_data(PPS->specifics);
	text_stream *OUT = PPS->dest;
	if (ird->W) {
		if (ird->W->single_file)
			Filenames__write_unextended_leafname(OUT, ird->W->single_file);
		else
			WRITE("%S", Pathnames__directory_name(ird->W->path_to_web));
	} else if (ird->C) {
		ls_colony_member *CM;
		LOOP_OVER_LINKED_LIST(CM, ls_colony_member, ird->C->members) {
			WRITE("%S", CM->name);
			break;
		}
	}
}

#line 234 "inweb/literate-module/Chapter 6/Readme Writeme.w"
int Readme__refers_to(text_stream *name, ls_web *W) {
	if (W == NULL) return FALSE;
	if (Str__eq_insensitive(Bibliographic__get_datum(W, TL_IS_4769), name)) return TRUE;
	if (W->single_file) {
		TEMPORARY_TEXT(leaf)
		Filenames__write_unextended_leafname(leaf, W->single_file);
		int rv = Str__eq_insensitive(leaf, name);
		DISCARD_TEXT(leaf)
		return rv;
	}
	if (Str__eq_insensitive(Pathnames__directory_name(W->path_to_web), name)) return TRUE;
	return FALSE;
}

#line 264 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__write_var(text_stream *OUT, text_stream *program, text_stream *datum) {
	writeme_asset *A = Readme__find_asset(program);
	if (A->if_web) WRITE("%S", Bibliographic__get_datum(A->if_web, datum));
	else if (Str__eq(datum, TL_IS_4770)) WRITE("%S", A->date);
	else if (Str__eq(datum, TL_IS_4771)) WRITE("%S", A->version);
}

#line 274 "inweb/literate-module/Chapter 6/Readme Writeme.w"
writeme_asset *Readme__find_asset(text_stream *program) {
	writeme_asset *A;
	LOOP_OVER(A, writeme_asset) if (Str__eq(program, A->name)) return A;
	A = CREATE(writeme_asset);
	A->name = Str__duplicate(program);
	A->if_web = NULL;
	A->date = Str__new();
	A->version = Str__new();
	A->next_is_version = FALSE;
	A->identified = FALSE;
	return A;
}

#line 310 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__extension_harvester(text_stream *text, text_file_position *tfp, void *state) {
	writeme_asset *A = (writeme_asset *) state;
	match_results mr = Regexp__create_mr();
	if (Str__len(text) == 0) return;
	if (Regexp__match(&mr, text, U" *Version (%c*?) of %c*begins* here. *"))
		A->version = Str__duplicate(mr.exp[0]);
	Regexp__dispose_of(&mr);
}

#line 322 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__header_harvester(text_stream *text, text_file_position *tfp, void *state) {
	writeme_asset *A = (writeme_asset *) state;
	match_results mr = Regexp__create_mr();
	if (Str__len(text) == 0) return;
	if (Regexp__match(&mr, text, U"#define RELEASE_NUMBER (%c*?) *"))
		A->version = Str__duplicate(mr.exp[0]);
	if (Regexp__match(&mr, text, U"#define RELEASE_DATE \"(%c*?)\" *"))
		A->date = Str__duplicate(mr.exp[0]);
	Regexp__dispose_of(&mr);
}

#line 336 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__template_harvester(text_stream *text, text_file_position *tfp, void *state) {
	writeme_asset *A = (writeme_asset *) state;
	match_results mr = Regexp__create_mr();
	if (Str__len(text) == 0) return;
	if (Regexp__match(&mr, text, U"%[INTERPRETERVERSION%]")) {
		A->next_is_version = TRUE;
	} else if (A->next_is_version) {
		A->version = Str__duplicate(text);
		A->next_is_version = FALSE;
	}
	Regexp__dispose_of(&mr);
}

#line 352 "inweb/literate-module/Chapter 6/Readme Writeme.w"
void Readme__readme_harvester(text_stream *text, text_file_position *tfp, void *state) {
	writeme_asset *A = (writeme_asset *) state;
	match_results mr = Regexp__create_mr();
	if (Str__len(text) == 0) return;
	if ((Regexp__match(&mr, text, U"CheapGlk Library: version (%c*?) *")) ||
		(Regexp__match(&mr, text, U"- Version (%c*?) *")))
		A->version = Str__duplicate(mr.exp[0]);
	Regexp__dispose_of(&mr);
}

#line 10 "inweb/literate-module/Chapter 6/Build Files.w"
filename *BuildFiles__build_file_for_web(ls_web *WS, int creating) {
	pathname *P = WS->path_to_web;
	if (WS->path_to_web) P = WS->path_to_web;
	else if (WS->single_file) P = Filenames__up(WS->single_file);
	else if (WS->declaration->associated_path) P = WS->declaration->associated_path;
	else if (WS->declaration->associated_file) P = Filenames__up(WS->declaration->associated_file);
	filename *F = Filenames__in(P, TL_IS_4772);
	if (TextFiles__exists(F)) return F;
	if (creating) { BuildFiles__new(F); return F; }
	return NULL;
}

#line 31 "inweb/literate-module/Chapter 6/Build Files.w"
build_file_data BuildFiles__new_data(void) {
	build_file_data bfd;
	bfd.prerelease_text = Str__new();
	bfd.build_code = Str__new();
	bfd.build_date = Str__new();
	return bfd;
}

#line 42 "inweb/literate-module/Chapter 6/Build Files.w"
build_file_data BuildFiles__read(filename *F) {
	build_file_data bfd = BuildFiles__new_data();
	TextFiles__read(F, FALSE, "unable to read build file", TRUE,
		&BuildFiles__build_file_helper, NULL, (void *) &bfd);
	return bfd;
}

#line 49 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__build_file_helper(text_stream *text, text_file_position *tfp, void *state) {
	build_file_data *bfd = (build_file_data *) state;
	if (Str__len(text) == 0) return;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, text, U"Build Date: *(%c*)")) {
		bfd->build_date = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, text, U"Build Number: *(%c*)")) {
		bfd->build_code = Str__duplicate(mr.exp[0]);
	} else if (Regexp__match(&mr, text, U"Prerelease: *(%c*)")) {
		bfd->prerelease_text = Str__duplicate(mr.exp[0]);
	} else {
		Errors__in_text_file("can't parse build file line", tfp);
	}
	Regexp__dispose_of(&mr);
}

#line 68 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__write(build_file_data bfd, filename *F) {
	text_stream vr_stream;
	text_stream *OUT = &vr_stream;
	if (Streams__open_to_file(OUT, F, UTF8_ENC) == FALSE)
		Errors__fatal_with_file("can't write build file", F);
	if (Str__len(bfd.prerelease_text) > 0)
		WRITE("Prerelease: %S\n", bfd.prerelease_text);
	WRITE("Build Date: %S\n", bfd.build_date);
	if (Str__len(bfd.build_code) > 0)
		WRITE("Build Number: %S\n", bfd.build_code);
	Streams__close(OUT);
}

#line 84 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__new(filename *F) {
	build_file_data bfd = BuildFiles__new_data();
	BuildFiles__today(bfd.build_date);
	WRITE_TO(bfd.build_code, "1A01");
	BuildFiles__write(bfd, F);
}

#line 96 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__set_bibliographic_data_for(ls_web *WS) {
	filename *F = BuildFiles__build_file_for_web(WS, FALSE);
	if (F) {
		build_file_data bfd = BuildFiles__read(F);
		if (Str__len(bfd.prerelease_text) > 0)
			Bibliographic__set_datum(WS, TL_IS_4773, bfd.prerelease_text);
		if (Str__len(bfd.build_code) > 0)
			Bibliographic__set_datum(WS, TL_IS_4774, bfd.build_code);
		if (Str__len(bfd.build_date) > 0)
			Bibliographic__set_datum(WS, TL_IS_4775, bfd.build_date);
	}
}

#line 118 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__deduce_semver(ls_web *WS) {
	int preset = TRUE;
	TEMPORARY_TEXT(combined)
	text_stream *s = Bibliographic__get_datum(WS, TL_IS_4776);
	if (Str__len(s) > 0) {
		preset = FALSE;
		WRITE_TO(combined, "%S", s);
	} else {
		text_stream *v = Bibliographic__get_datum(WS, TL_IS_4777);
		if (Str__len(v) > 0) WRITE_TO(combined, "%S", v);
		text_stream *p = Bibliographic__get_datum(WS, TL_IS_4778);
		if (Str__len(p) > 0) WRITE_TO(combined, "-%S", p);
		text_stream *b = Bibliographic__get_datum(WS, TL_IS_4779);
		if (Str__len(b) > 0) WRITE_TO(combined, "+%S", b);
		if (Bibliographic__datum_has_been_set(WS, TL_IS_4780)) preset = FALSE;
		if (Bibliographic__datum_has_been_set(WS, TL_IS_4781)) preset = FALSE;
		if (Bibliographic__datum_has_been_set(WS, TL_IS_4782)) preset = FALSE;
	}
	if (Str__len(combined) > 0) {
		WS->version_number = VersionNumbers__from_text(combined);
		if (VersionNumbers__is_null(WS->version_number)) {
			Errors__fatal_with_text(
				"Combined version '%S' does not comply with the semver standard",
				combined);
		} else {
			if (preset) Bibliographic__preset_datum(WS, TL_IS_4783, combined);
			else Bibliographic__set_datum(WS, TL_IS_4784, combined);
		}
	}
	DISCARD_TEXT(combined)
}

#line 155 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__advance_for_web(ls_web *WS, int creating) {
	filename *F = BuildFiles__build_file_for_web(WS, FALSE);
	if (F) BuildFiles__advance(F);
	else if (creating) {
		F = BuildFiles__build_file_for_web(WS, TRUE);
		build_file_data bfd = BuildFiles__read(F);
		PRINT("Build file begun at build %S on %S\n", bfd.build_code, bfd.build_date);
	} else Errors__fatal("web has no build file");
}

#line 165 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__advance(filename *F) {
	build_file_data bfd = BuildFiles__read(F);
	TEMPORARY_TEXT(old_code)
	WRITE_TO(old_code, "%S (set on %S)", bfd.build_code, bfd.build_date);
	if (BuildFiles__dated_today(bfd.build_date)) {
		PRINT("Build number remains %S since it is still %S\n",
			bfd.build_code, bfd.build_date);
	} else {
		BuildFiles__increment(bfd.build_code);
		BuildFiles__write(bfd, F);
		PRINT("Build number advanced from %S to %S\n", old_code, bfd.build_code);
	}
	DISCARD_TEXT(old_code)
}

#line 185 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__today(OUTPUT_STREAM) {
	char *monthname[12] = { "January", "February", "March", "April", "May", "June",
		"July", "August", "September", "October", "November", "December" };
	WRITE("%d %s %d",
		the_present->tm_mday, monthname[the_present->tm_mon], the_present->tm_year+1900);
}

#line 192 "inweb/literate-module/Chapter 6/Build Files.w"
int BuildFiles__dated_today(text_stream *dateline) {
	TEMPORARY_TEXT(today)
	BuildFiles__today(today);
	int rv = TRUE;
	if (Str__ne(dateline, today)) {
		rv = FALSE;
		Str__clear(dateline);
		Str__copy(dateline, today);
	}
	DISCARD_TEXT(today)
	return rv;
}

#line 215 "inweb/literate-module/Chapter 6/Build Files.w"
void BuildFiles__increment(text_stream *T) {
	if (Str__len(T) != 4) Errors__with_text("build code malformed: %S", T);
	else {
		inchar32_t N = Str__get_at(T, 0) - '0';
		inchar32_t L = Str__get_at(T, 1);
		inchar32_t M1 = Str__get_at(T, 2) - '0';
		inchar32_t M2 = Str__get_at(T, 3) - '0';
		if ((N > 9) || (L < 'A') || (L > 'Z') || (M1 > 9) || (M2 > 9)) {
			Errors__with_text("build code malformed: %S", T);
		} else {
			M2++;
			if (M2 == 10) { M2 = 0; M1++; }
			if (M1 == 10) { M1 = 0; M2 = 1; L++; }
			if ((L == 'I') || (L == 'O')) L++;
			if (L > 'Z') { L = 'A'; N++; }
			if (N == 10) Errors__with_text("build code overflowed: %S", T);
			else {
				Str__clear(T);
				WRITE_TO(T, "%d%c%d%d", N, L, M1, M2);
			}
		}
	}
}
