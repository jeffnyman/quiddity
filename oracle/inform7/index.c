/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 21 "inter/index-module/Chapter 1/Index Module.w"
void IndexModule__start(void) {
	Memory__reason_name(INDEX_SORTING_MREASON, "index sorting");
	Memory__reason_name(MAP_INDEX_MREASON, "map in the World index");
	Memory__reason_name(SCENE_SORTING_MREASON, "scene index sorting");
	Log__declare_aspect(SPATIAL_MAP_DA, U"spatial map", FALSE, FALSE);
	Log__declare_aspect(SPATIAL_MAP_WORKINGS_DA, U"spatial map workings", FALSE, FALSE);
}
void IndexModule__end(void) {
}

#line 10 "inter/index-module/Chapter 1/Index Stage.w"
void IndexStage__create_pipeline_stage(void) {
	ParsingPipelines__new_stage(TL_IS_9073, IndexStage__run,
		NO_STAGE_ARG, FALSE);
}

#line 29 "inter/index-module/Chapter 1/Index Stage.w"
int IndexStage__run(pipeline_step *step) {
	#ifdef SUPERVISOR_MODULE
	inter_tree *I = step->ephemera.tree;
	int req = INDEX_REQUIRED_BIT;
	#ifdef CORE_MODULE
	req = Task__get_index_requirements();
	#endif
	inform_project *project = InterSkill__get_associated_project();
	if (project) {
		if ((req & INDEX_REQUIRED_BIT) ||
			(req & EPS_MAP_REQUIRED_BIT) ||
			(req & EXTENSIONS_INDEX_REQUIRED_BIT)) {
			index_session *session = IndexStage__index_session_for(I, project);
			if (req & INDEX_REQUIRED_BIT)
				Indexing__generate_index_website(session, Projects__index_structure(project));
			if (req & EXTENSIONS_INDEX_REQUIRED_BIT)
				ExtensionWebsite__update(project);
			#ifdef CORE_MODULE
			if (req & EPS_MAP_REQUIRED_BIT)
				Indexing__generate_EPS_map(session, Task__epsmap_file(), NULL);
			#endif
			Indexing__close_session(session);
		}
	}
	#endif
	return TRUE;
}

#if defined(SUPERVISOR_MODULE)
#line 61 "inter/index-module/Chapter 1/Index Stage.w"
index_session *IndexStage__index_session_for(inter_tree *I, inform_project *project) {
	index_session *session = Indexing__open_session(I);
	inform_language *E = Languages__find_for(TL_IS_9074, Projects__nest_list(project));
	inform_language *L = Projects__get_language_of_index(project);
	if (E != L)
		Indexing__localise(session,
			Filenames__in(Languages__path_to_bundle(E), TL_IS_9075));
	Indexing__localise(session,
		Filenames__in(Languages__path_to_bundle(L), TL_IS_9076));
	return session;
}
#endif

#line 28 "inter/index-module/Chapter 1/Indexing API.w"
index_session *Indexing__open_session(inter_tree *I) {
	return Indexing__new_session(I);
}

#line 37 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__set_localisation_dictionary(index_session *session, localisation_dictionary *LD) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 38 "inter/index-module/Chapter 1/Indexing API.w"
;
	session->localisation = LD;
}

#line 42 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__localise(index_session *session, filename *F) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 43 "inter/index-module/Chapter 1/Indexing API.w"
;
	Localisation__stock_from_file(F, session->localisation);
}

#line 52 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__generate_index_website(index_session *session, text_stream *structure) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 53 "inter/index-module/Chapter 1/Indexing API.w"
;
	InterpretIndex__generate(structure, session);
}

#line 62 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__generate_one_element(index_session *session, text_stream *OUT, wording elt) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 63 "inter/index-module/Chapter 1/Indexing API.w"
;
	Elements__test_card(OUT, elt, session);
}

#line 74 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__generate_EPS_map(index_session *session, filename *F, text_stream *F_alt) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 75 "inter/index-module/Chapter 1/Indexing API.w"
;
	RenderEPSMap__render_map_as_EPS(F, F_alt, session);
}

#line 83 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__close_session(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 84 "inter/index-module/Chapter 1/Indexing API.w"
;
	session->session_closed = TRUE;
}

#line 116 "inter/index-module/Chapter 1/Indexing API.w"
index_session *Indexing__new_session(inter_tree *I) {
	if (I == NULL) internal_error("no tree to index");
	index_session *session = CREATE(index_session);
	session->tree = I;
	session->inv = MakeSynopticModuleStage__take_inventory(I);
	session->lexicon = NULL;
	session->set_of_instances = NULL;
	session->list_of_scenes = NULL;
	session->list_of_EPS_map_levels = NEW_LINKED_LIST(EPS_map_level);
	session->list_of_submaps = NEW_LINKED_LIST(connected_submap);
	session->list_of_pages = NEW_LINKED_LIST(index_page);
	session->localisation = Localisation__new();
	session->global_map_scope = ConfigureIndexMap__global_settings();
	session->changed_global_room_colour = FALSE;
	session->calc = SpatialMap__fresh_data();
	session->session_closed = FALSE;
	for (int i=0; i<MAX_DIRECTIONS; i++)
		session->story_dir_to_page_dir[i] = i;
	return session;
}

#line 142 "inter/index-module/Chapter 1/Indexing API.w"
inter_tree *Indexing__get_tree(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 143 "inter/index-module/Chapter 1/Indexing API.w"
;
	return session->tree;
}

#line 147 "inter/index-module/Chapter 1/Indexing API.w"
localisation_dictionary *Indexing__get_localisation(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 148 "inter/index-module/Chapter 1/Indexing API.w"
;
	return session->localisation;
}

#line 152 "inter/index-module/Chapter 1/Indexing API.w"
tree_inventory *Indexing__get_inventory(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 153 "inter/index-module/Chapter 1/Indexing API.w"
;
	return session->inv;
}

#line 157 "inter/index-module/Chapter 1/Indexing API.w"
map_parameter_scope *Indexing__get_global_map_scope(index_session *session) {
	return &(session->global_map_scope);
}

#line 164 "inter/index-module/Chapter 1/Indexing API.w"
linked_list *Indexing__get_list_of_EPS_map_levels(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 165 "inter/index-module/Chapter 1/Indexing API.w"
;
	return session->list_of_EPS_map_levels;
}

#line 169 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__add_EPS_map_levels(index_session *session, EPS_map_level *eml) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 170 "inter/index-module/Chapter 1/Indexing API.w"
;
	ADD_TO_LINKED_LIST(eml, EPS_map_level, session->list_of_EPS_map_levels);
}

#line 174 "inter/index-module/Chapter 1/Indexing API.w"
linked_list *Indexing__get_list_of_submaps(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 175 "inter/index-module/Chapter 1/Indexing API.w"
;
	return session->list_of_submaps;
}

#line 179 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__add_submap(index_session *session, connected_submap *sub) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 180 "inter/index-module/Chapter 1/Indexing API.w"
;
	ADD_TO_LINKED_LIST(sub, connected_submap, session->list_of_submaps);
}

#line 184 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__empty_list_of_pages(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 185 "inter/index-module/Chapter 1/Indexing API.w"
;
	LinkedLists__empty(session->list_of_pages);
}

#line 189 "inter/index-module/Chapter 1/Indexing API.w"
linked_list *Indexing__get_list_of_pages(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 190 "inter/index-module/Chapter 1/Indexing API.w"
;
	return session->list_of_pages;
}

#line 194 "inter/index-module/Chapter 1/Indexing API.w"
void Indexing__add_page(index_session *session, index_page *page) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 195 "inter/index-module/Chapter 1/Indexing API.w"
;
	ADD_TO_LINKED_LIST(page, index_page, session->list_of_pages);
}

#line 199 "inter/index-module/Chapter 1/Indexing API.w"
index_page *Indexing__latest_page(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 200 "inter/index-module/Chapter 1/Indexing API.w"
;
	if (LinkedLists__len(session->list_of_pages) == 0) return NULL;
	return LAST_IN_LINKED_LIST(index_page, session->list_of_pages);
}

#line 208 "inter/index-module/Chapter 1/Indexing API.w"
inter_lexicon *Indexing__get_lexicon(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 209 "inter/index-module/Chapter 1/Indexing API.w"
;
	if (session->lexicon == NULL)
		session->lexicon = IndexLexicon__stock(session->tree, session->inv);
	return session->lexicon;
}

#line 215 "inter/index-module/Chapter 1/Indexing API.w"
faux_instance_set *Indexing__get_set_of_instances(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 216 "inter/index-module/Chapter 1/Indexing API.w"
;
	if (session->set_of_instances == NULL) FauxInstances__make_faux(session);
	return session->set_of_instances;
}

#line 221 "inter/index-module/Chapter 1/Indexing API.w"
linked_list *Indexing__get_list_of_scenes(index_session *session) {
	
{
#line 89 "inter/index-module/Chapter 1/Indexing API.w"
	if (session == NULL) internal_error("no indexing session");
	if (session->session_closed) internal_error("closed indexing session");

}
#line 222 "inter/index-module/Chapter 1/Indexing API.w"
;
	if (session->list_of_scenes == NULL) FauxScenes__list_of_faux_scenes(session);
	return session->list_of_scenes;
}

#line 10 "inter/index-module/Chapter 2/Index Locations.w"
pathname *IndexLocations__path(void) {
	#ifdef PATH_INDEX_CALLBACK
	return PATH_INDEX_CALLBACK();
	#endif
	#ifndef PATH_INDEX_CALLBACK
	return NULL;
	#endif
}

#line 25 "inter/index-module/Chapter 2/Index Locations.w"
filename *IndexLocations__xml_headings_filename(void) {
	return Filenames__in(IndexLocations__path(), TL_IS_9077);
}

#line 35 "inter/index-module/Chapter 2/Index Locations.w"
filename *IndexLocations__filename(text_stream *S, int N) {
	if (N >= 0) {
		TEMPORARY_TEXT(full_leafname)
		WRITE_TO(full_leafname, "%d_%S", N, S);
		filename *F = Filenames__in(IndexLocations__details_path(), full_leafname);
		DISCARD_TEXT(full_leafname)
		return F;
	} else {
		return Filenames__in(IndexLocations__path(), S);
	}
}

#line 51 "inter/index-module/Chapter 2/Index Locations.w"
pathname *IndexLocations__details_path(void) {
	pathname *P = Pathnames__down(IndexLocations__path(), TL_IS_9078);
	if (Pathnames__create_in_file_system(P)) return P;
	return NULL;
}

#line 37 "inter/index-module/Chapter 2/Index Interpreter.w"
void InterpretIndex__generate(text_stream *structure, index_session *session) {
	localisation_dictionary *D = Indexing__get_localisation(session);
	Indexing__empty_list_of_pages(session);
	filename *index_structure = InstalledFiles__index_structure_file(structure);
	
{
#line 46 "inter/index-module/Chapter 2/Index Interpreter.w"
	TextFiles__read(index_structure, FALSE, "unable to read index structure file", TRUE,
		&InterpretIndex__read_structure, NULL, (void *) session);

}
#line 41 "inter/index-module/Chapter 2/Index Interpreter.w"
;
	
{
#line 106 "inter/index-module/Chapter 2/Index Interpreter.w"
	index_page *page;
	linked_list *L = Indexing__get_list_of_pages(session);
	LOOP_OVER_LINKED_LIST(page, index_page, L) {
		TEMPORARY_TEXT(leafname)
		WRITE_TO(leafname, "%S.html", page->page_leafname);
		TEMPORARY_TEXT(key)
		WRITE_TO(key, "Index.Pages.%S.Title", page->page_leafname);
		text_stream index_file_struct; text_stream *OUT = &index_file_struct;
		InterpretIndex__open_file(OUT, page, leafname, Localisation__read(D, key),
			-1, session);
		Elements__periodic_table(OUT, page, leafname, session);
		InterpretIndex__close_index_file(OUT);
		DISCARD_TEXT(key)
		DISCARD_TEXT(leafname)
	}
	GroupedElement__detail_pages(session);

}
#line 42 "inter/index-module/Chapter 2/Index Interpreter.w"
;
}

#line 61 "inter/index-module/Chapter 2/Index Interpreter.w"
void InterpretIndex__read_structure(text_stream *text, text_file_position *tfp, void *state) {
	index_session *session = (index_session *) state;
	localisation_dictionary *D = Indexing__get_localisation(session);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, text, U"page (%C+) (%C+)")) {
		
{
#line 82 "inter/index-module/Chapter 2/Index Interpreter.w"
	text_stream *col = mr.exp[1];
	text_stream *key = mr.exp[0];
	TEMPORARY_TEXT(path)
	WRITE_TO(path, "Index.Pages.%S.Title", key);
	text_stream *heading = Localisation__read(D, path);
	Str__clear(path);
	WRITE_TO(path, "Index.Pages.%S.Caption", key);
	text_stream *explanation = Localisation__read(D, path);
	DISCARD_TEXT(path)
	InterpretIndex__register_page(col, heading, explanation, key, session);

}
#line 66 "inter/index-module/Chapter 2/Index Interpreter.w"
;
	} else if (Regexp__match(&mr, text, U"contents (%C+) (%C+)")) {
		
{
#line 82 "inter/index-module/Chapter 2/Index Interpreter.w"
	text_stream *col = mr.exp[1];
	text_stream *key = mr.exp[0];
	TEMPORARY_TEXT(path)
	WRITE_TO(path, "Index.Pages.%S.Title", key);
	text_stream *heading = Localisation__read(D, path);
	Str__clear(path);
	WRITE_TO(path, "Index.Pages.%S.Caption", key);
	text_stream *explanation = Localisation__read(D, path);
	DISCARD_TEXT(path)
	InterpretIndex__register_page(col, heading, explanation, key, session);

}
#line 68 "inter/index-module/Chapter 2/Index Interpreter.w"
;
	} else if (Regexp__match(&mr, text, U"element (%C+)")) {
		
{
#line 94 "inter/index-module/Chapter 2/Index Interpreter.w"
	index_page *latest = Indexing__latest_page(session);
	if (latest == NULL) internal_error("element without page");
	text_stream *elt = mr.exp[0];
	TEMPORARY_TEXT(tkey)
	TEMPORARY_TEXT(hkey)
	WRITE_TO(tkey, "Index.Elements.%S.Title", elt);
	WRITE_TO(hkey, "Index.Elements.%S.Heading", elt);
	InterpretIndex__register_element(elt, latest, Localisation__read(D, tkey), hkey);
	DISCARD_TEXT(tkey)
	DISCARD_TEXT(hkey)

}
#line 70 "inter/index-module/Chapter 2/Index Interpreter.w"
;
	}
	Regexp__dispose_of(&mr);
}

#line 138 "inter/index-module/Chapter 2/Index Interpreter.w"
index_page *InterpretIndex__register_page(text_stream *col, text_stream *title,
	text_stream *exp, text_stream *leaf, index_session *session) {
	index_page *new_page = CREATE(index_page);
	new_page->no_elements = 0;
	new_page->key_colour = Str__duplicate(col);
	new_page->page_title = Str__duplicate(title);
	new_page->page_explanation = Str__duplicate(exp);
	new_page->page_leafname = Str__duplicate(leaf);
	new_page->elements = NEW_LINKED_LIST(index_element);
	new_page->for_session = session;
	Indexing__add_page(session, new_page);
	return new_page;
}

#line 161 "inter/index-module/Chapter 2/Index Interpreter.w"
index_element *InterpretIndex__register_element(text_stream *abb, index_page *owner,
	text_stream *title, text_stream *explanation) {
	if (owner == NULL)
		internal_error("template creates index elements improperly");
	if (Str__len(abb) > 2)
		internal_error("abbreviation for index element too long");
	index_element *ie = CREATE(index_element);
	ie->owning_page = owner;
	ie->atomic_number = ++(owner->no_elements);
	ie->chemical_symbol = Str__duplicate(abb);
	ie->element_name = Str__duplicate(title);
	ie->explanation_key = Str__duplicate(explanation);
	ADD_TO_LINKED_LIST(ie, index_element, owner->elements);
	return ie;
}

#line 180 "inter/index-module/Chapter 2/Index Interpreter.w"
text_stream *InterpretIndex__open_file(text_stream *IF,
	index_page *page, text_stream *index_leaf,
	text_stream *title, int sub, index_session *session) {
	filename *F = IndexLocations__filename(index_leaf, sub);
	if (STREAM_OPEN_TO_FILE(IF, F, UTF8_ENC) == FALSE) {
		#ifdef CORE_MODULE
		Problems__fatal_on_file("Can't open index file", F);
		#endif
		#ifndef CORE_MODULE
		Errors__fatal_with_file("can't open index file", F);
		#endif
	}
	InformPages__header(IF, title, JAVASCRIPT_FOR_STANDARD_PAGES_IRES, (void *) page);
	IndexUtilities__clear_page_data(session);
	return IF;
}

#line 198 "inter/index-module/Chapter 2/Index Interpreter.w"
void InterpretIndex__close_index_file(text_stream *ifl) {
	InformPages__footer(ifl);
	STREAM_CLOSE(ifl);
}

#line 19 "inter/index-module/Chapter 2/Styles and Scripts.w"
void IndexStyles__incorporate(OUTPUT_STREAM, void *state) {
	if (state) {
		index_page *current_page = (index_page *) state;
		if (current_page == NULL) return;
		index_session *session = current_page->for_session;
		
{
#line 35 "inter/index-module/Chapter 2/Styles and Scripts.w"
	HTML_OPEN_WITH("style", "type=\"text/css\" media=\"screen, print\"");
	index_page *ip;
	linked_list *L = Indexing__get_list_of_pages(session);
	LOOP_OVER_LINKED_LIST(ip, index_page, L) {
		index_element *ie;
		LOOP_OVER_LINKED_LIST(ie, index_element, ip->elements) {
			WRITE("#box%d_%d {\n", ip->allocation_id+1, ie->atomic_number);
			WRITE("    background: #%S;\n", ip->key_colour);
			WRITE("}\n");
			WRITE("#minibox%d_%d {\n", ip->allocation_id+1, ie->atomic_number);
			WRITE("    background: #%S;\n", ip->key_colour);
			WRITE("}\n");
		}
	}
	HTML_CLOSE("style");

}
#line 24 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
		
{
#line 55 "inter/index-module/Chapter 2/Styles and Scripts.w"
	HTML_OPEN_WITH("script", "type=\"text/javascript\"");
	WRITE("var qq; window.onload = function() {\n");
	WRITE("    if (location.search.length > 0) {\n");
	WRITE("        qq = location.search.substring(1, location.search.length);\n");
	WRITE("        show_only_one_element(qq);\n");
	WRITE("    }\n");
	WRITE("}\n");
	
{
#line 98 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("function click_element_box(id) {\n");
	WRITE("    if (document.getElementById(id).style.display == 'none') {\n");
	WRITE("        show_only_one_element(id);\n");
	WRITE("    } else {\n");
	WRITE("        var x = 0;\n");
	int i;
	for (i=1; i<=current_page->no_elements; i++)
		WRITE("        if (document.getElementById('segment%d').style.display == '') { x++; }\n", i);
	WRITE("        if (x == 1) { show_all_elements(); }\n");
	WRITE("        else { show_only_one_element(id); }\n");
	WRITE("    }\n");
	WRITE("}\n");

}
#line 62 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	
{
#line 115 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("function click_sidebar() {\n");
	WRITE("    if (document.getElementById('surround0').style.display == 'none') {\n");
	WRITE("        enter_periodic_table();\n");
	WRITE("    } else {\n");
	WRITE("        show_all_elements();\n");
	WRITE("    }\n");
	WRITE("}\n");

}
#line 63 "inter/index-module/Chapter 2/Styles and Scripts.w"
;

	
{
#line 127 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("function show_all_elements() {\n");
	for (int i=1; i<=current_page->no_elements; i++) {
		WRITE("    show_element('segment%d');\n", i);
		WRITE("    light_up('segment%d');\n", i);
	}
	WRITE("	}\n");

}
#line 65 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	
{
#line 138 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("function show_only_one_element(id) {\n");
	for (int i=1; i<=current_page->no_elements; i++) {
		WRITE("    hide_element('segment%d');\n", i);
		WRITE("    light_down('segment%d');\n", i);
	}
	WRITE("    show_element(id);\n");
	WRITE("    light_up(id);\n");
	WRITE("}\n");

}
#line 66 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	
{
#line 150 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("function enter_periodic_table() {\n");
	for (int i=1; i<=current_page->no_elements; i++) {
		WRITE("    hide_element('segment%d');\n", i);
		WRITE("    light_up('segment%d');\n", i);
	}
	WRITE("}\n");

}
#line 67 "inter/index-module/Chapter 2/Styles and Scripts.w"
;

	
{
#line 161 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("function show_element(id) {\n");
	WRITE("    document.getElementById(id).style.display = '';\n");
	WRITE("}\n");
	WRITE("function hide_element(id) {\n");
	WRITE("    document.getElementById(id).style.display = 'none';\n");
	WRITE("}\n");

}
#line 69 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	
{
#line 169 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("function light_up(id) {\n");
	
{
#line 180 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("    var ic = 'box%d_1';\n", current_page->allocation_id+1);
	for (int i=2; i<=current_page->no_elements; i++)
		WRITE("    if (id == 'segment%d') { ic = 'box%d_%d';}\n",
			i, current_page->allocation_id+1, i);

}
#line 170 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	WRITE("    document.getElementById(ic).style.background = '#%S';\n",
		current_page->key_colour);
	WRITE("}\n");
	WRITE("function light_down(id) {\n");
	
{
#line 180 "inter/index-module/Chapter 2/Styles and Scripts.w"
	WRITE("    var ic = 'box%d_1';\n", current_page->allocation_id+1);
	for (int i=2; i<=current_page->no_elements; i++)
		WRITE("    if (id == 'segment%d') { ic = 'box%d_%d';}\n",
			i, current_page->allocation_id+1, i);

}
#line 175 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	WRITE("    document.getElementById(ic).style.background = '#cccccc';\n");
	WRITE("}\n");

}
#line 70 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	HTML_CLOSE("script");

}
#line 25 "inter/index-module/Chapter 2/Styles and Scripts.w"
;
	}
}

#line 14 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__banner_line(OUTPUT_STREAM, index_page *page, int N, text_stream *sym,
	text_stream *name, text_stream *exp, char *link, localisation_dictionary *D) {
	HTML_OPEN_WITH("table", "cellspacing=\"3\" border=\"0\" class=\"elementbanner\"");
	HTML_OPEN("tr");
	
{
#line 26 "inter/index-module/Chapter 2/Index Utilities.w"
	int ref = (page)?(page->allocation_id+1):1;
	HTML_OPEN_WITH("td", "valign=\"top\" align=\"left\"");
	HTML_OPEN_WITH("div", "id=\"minibox%d_%d\" class=\"smallelementbox\"", ref, N);
	TEMPORARY_TEXT(dets)
	WRITE_TO(dets, "class=\"elementlink\" title=\"%S\" ", name);
	if (link) WRITE_TO(dets, "href=\"%s\"", link);
	else WRITE_TO(dets, "href=\"#\" onclick=\"click_element_box('segment%d'); return false;\"", N);
	HTML_OPEN_WITH("a", "%S", dets);
	DISCARD_TEXT(dets)
	HTML__begin_span(OUT, TL_IS_9079);
	WRITE("%S", sym);
	HTML__end_span(OUT);
	HTML_CLOSE("a");
	HTML_OPEN_WITH("div", "class=\"elementnumber\"");
	HTML__begin_span(OUT, TL_IS_9080);
	WRITE("%d\n", N);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_CLOSE("div");
	HTML_CLOSE("td");

}
#line 18 "inter/index-module/Chapter 2/Index Utilities.w"
;
	
{
#line 48 "inter/index-module/Chapter 2/Index Utilities.w"
	HTML_OPEN_WITH("td", "style=\"width:100%%;\" align=\"left\" valign=\"top\"");
	HTML_OPEN_WITH("p", "style=\"margin-top:0px;padding-top:0px;"
		"margin-bottom:0px;padding-bottom:0px;line-height:150%%;\"");
	WRITE("<b>%S</b> &mdash; \n", name);
	Localisation__roman(OUT, D, exp);
	HTML_CLOSE("p");
	HTML_CLOSE("td");

}
#line 19 "inter/index-module/Chapter 2/Index Utilities.w"
;
	HTML_CLOSE("tr");
	HTML_CLOSE("table");
	WRITE("\n");
}

#line 71 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__link(OUTPUT_STREAM, int wn) {
	IndexUtilities__link_to_location(OUT, Lexer__word_location(wn), TRUE);
}

#line 75 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__link_package(OUTPUT_STREAM, inter_package *pack) {
	int at = (int) Metadata__read_optional_numeric(pack, TL_IS_9081);
	if (at > 0) IndexUtilities__link(OUT, at);
}

#line 80 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__link_location(OUTPUT_STREAM, source_location sl) {
	IndexUtilities__link_to_location(OUT, sl, TRUE);
}

#line 84 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__link_to(OUTPUT_STREAM, int wn, int nonbreaking_space) {
	IndexUtilities__link_to_location(OUT, Lexer__word_location(wn), nonbreaking_space);
}

#line 88 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__link_to_location(OUTPUT_STREAM, source_location sl, int nonbreaking_space) {
	#ifdef SUPERVISOR_MODULE
	inform_extension *E = Extensions__corresponding_to(sl.file_of_origin);
	if (E) {
		if (Extensions__is_standard(E) == FALSE) {
			if (nonbreaking_space) WRITE("&nbsp;"); else WRITE(" ");
			Works__begin_extension_link(OUT, E->as_copy->edition->work, NULL);
			HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/Revealext.png");
			Works__end_extension_link(OUT, E->as_copy->edition->work);
		}
		return;
	}
	#endif
	SourceLinks__link(OUT, sl, nonbreaking_space);
}

#line 110 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__link_to_documentation(OUTPUT_STREAM, inter_package *pack) {
	text_stream *doc = Metadata__optional_textual(pack, TL_IS_9082);
	if (Str__len(doc) > 0) DocReferences__link(OUT, doc);
}

#line 121 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__detail_link(OUTPUT_STREAM, char *stub, int sub, int down) {
	WRITE("&nbsp;");
	HTML_OPEN_WITH("a", "href=%s%d_%s.html", (down)?"Details/":"", sub, stub);
	HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/Beneath.png");
	HTML_CLOSE("a");
}

#line 135 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__below_link(OUTPUT_STREAM, text_stream *p) {
	WRITE("&nbsp;");
	HTML_OPEN_WITH("a", "href=#%S", p);
	HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/Below.png");
	HTML_CLOSE("a");
}

#line 142 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__anchor(OUTPUT_STREAM, text_stream *p) {
	HTML_OPEN_WITH("a", "name=%S", p); HTML_CLOSE("a");
}

#line 146 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__below_link_numbered(OUTPUT_STREAM, int n) {
	WRITE("&nbsp;");
	HTML_OPEN_WITH("a", "href=#A%d", n);
	HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/Below.png");
	HTML_CLOSE("a");
}

#line 153 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__anchor_numbered(OUTPUT_STREAM, int n) {
	HTML_OPEN_WITH("a", "name=A%d", n); HTML_CLOSE("a");
}

#line 160 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__extra_link(OUTPUT_STREAM, int id) {
	HTML_OPEN_WITH("a",
		"href=\"#\" onclick=\"showExtra('extra%d', 'plus%d'); return false;\"", id, id);
	HTML_TAG_WITH("img", "border=0 id=\"plus%d\" src=inform:/doc_images/extra.png", id);
	HTML_CLOSE("a");
	WRITE("&nbsp;");
}

#line 168 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__extra_all_link_with(OUTPUT_STREAM, int nr, char *icon) {
	HTML_OPEN_WITH("a", "href=\"#\" onclick=\"showAllResp(%d); return false;\"", nr);
	HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/%s.png", icon);
	HTML_CLOSE("a");
	WRITE("&nbsp;");
}

#line 175 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__extra_link_with(OUTPUT_STREAM, int id, char *icon) {
	HTML_OPEN_WITH("a",
		"href=\"#\" onclick=\"showResp('extra%d', 'plus%d'); return false;\"", id, id);
	HTML_TAG_WITH("img", "border=0 id=\"plus%d\" src=inform:/doc_images/%s.png", id, icon);
	HTML_CLOSE("a");
	WRITE("&nbsp;");
}

#line 183 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__noextra_link(OUTPUT_STREAM) {
	HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/noextra.png");
	WRITE("&nbsp;");
}

#line 191 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__extra_div_open(OUTPUT_STREAM, int id, int indent, text_stream *colour) {
	HTML_OPEN_WITH("div", "id=\"extra%d\" style=\"display: none;\"", id);
	HTML__open_indented_p(OUT, indent, "");
	HTML__open_coloured_box(OUT, colour, ROUND_BOX_TOP+ROUND_BOX_BOTTOM);
}

#line 197 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__extra_div_close(OUTPUT_STREAM, text_stream *colour) {
	HTML__close_coloured_box(OUT, colour, ROUND_BOX_TOP+ROUND_BOX_BOTTOM);
	HTML_CLOSE("p");
	HTML_CLOSE("div");
}

#line 203 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__extra_div_open_nested(OUTPUT_STREAM, int id, int indent) {
	HTML_OPEN_WITH("div", "id=\"extra%d\" style=\"display: none;\"", id);
	HTML__open_indented_p(OUT, indent, "");
}

#line 208 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__extra_div_close_nested(OUTPUT_STREAM) {
	HTML_CLOSE("p");
	HTML_CLOSE("div");
}

#line 216 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__deprecation_icon(OUTPUT_STREAM, int id) {
	HTML_OPEN_WITH("a",
		"href=\"#\" onclick=\"showExtra('extra%d', 'plus%d'); return false;\"", id, id);
	HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/deprecated.png");
	HTML_CLOSE("a");
	WRITE("&nbsp;");
}

#line 229 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__dequote(OUTPUT_STREAM, inchar32_t *p) {
	if ((p[0] == 0) || (p[1] == 0)) return;
	for (int i=1; p[i+1]; i++) {
		inchar32_t c = p[i];
		switch(c) {
			case '"': WRITE("&quot;"); break;
			default: PUT_TO(OUT, c); break;
		}
	}
}

#line 244 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__show_definition_area(OUTPUT_STREAM, inter_package *heading_pack,
	int show_if_unhyphenated) {
	inter_ti parts = Metadata__read_optional_numeric(heading_pack, TL_IS_9083);
	if ((parts == 1) && (show_if_unhyphenated == FALSE)) return;
	HTML_OPEN("b");
	switch (parts) {
		case 1: WRITE("%S", Metadata__optional_textual(heading_pack, TL_IS_9084)); break;
		case 2: WRITE("%S", Metadata__optional_textual(heading_pack, TL_IS_9085)); break;
		case 3: WRITE("%S - %S",
			Metadata__optional_textual(heading_pack, TL_IS_9086),
			Metadata__optional_textual(heading_pack, TL_IS_9087)); break;
	}
	HTML_CLOSE("b");
	HTML_TAG("br");
}

#line 263 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__kind_name(OUTPUT_STREAM, inter_package *pack, int plural,
	int with_links) {
	if (pack == NULL) return;
	text_stream *key = (plural)?TL_IS_9088:TL_IS_9089;
	WRITE("%S", Metadata__optional_textual(pack, key));
	if (with_links) IndexUtilities__link_package(OUT, pack);
}

#line 284 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__clear_page_data(index_session *session) {
	session->page.RS_unique_xtra_no = 1;
	session->page.IX_show_index_links = TRUE;
	session->page.row_stripe = FALSE;
	session->page.indexing_room = NULL;
}

#line 294 "inter/index-module/Chapter 2/Index Utilities.w"
int IndexUtilities__extra_ID(index_session *session) {
	return session->page.RS_unique_xtra_no++;
}

#line 304 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__list_suppress_indexed_links(index_session *session) {
	session->page.IX_show_index_links = FALSE;
}

#line 308 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__list_resume_indexed_links(index_session *session) {
	session->page.IX_show_index_links = TRUE;
}

#line 312 "inter/index-module/Chapter 2/Index Utilities.w"
int IndexUtilities__showing_links(index_session *session) {
	return session->page.IX_show_index_links;
}

#line 319 "inter/index-module/Chapter 2/Index Utilities.w"
int IndexUtilities__stripe(index_session *session) {
	session->page.row_stripe = (session->page.row_stripe)?FALSE:TRUE;
	return session->page.row_stripe;
}

#line 327 "inter/index-module/Chapter 2/Index Utilities.w"
faux_instance *IndexUtilities__room_being_indexed(index_session *session) {
	return session->page.indexing_room;
}

#line 331 "inter/index-module/Chapter 2/Index Utilities.w"
void IndexUtilities__set_room_being_indexed(faux_instance *I, index_session *session) {
	session->page.indexing_room = I;
}

#line 18 "inter/index-module/Chapter 2/Index Rules.w"
inter_package *IndexRules__find_rulebook(tree_inventory *inv, text_stream *marker) {
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->rulebook_nodes)
		if (Str__eq(marker, Metadata__optional_textual(pack, TL_IS_9090)))
			return pack;
	return NULL;
}

#line 26 "inter/index-module/Chapter 2/Index Rules.w"
inter_package *IndexRules__find_activity(tree_inventory *inv, text_stream *marker) {
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->activity_nodes)
		if (Str__eq(marker, Metadata__optional_textual(pack, TL_IS_9091)))
			return pack;
	return NULL;
}

#line 48 "inter/index-module/Chapter 2/Index Rules.w"
rule_context IndexRules__action_context(inter_package *an) {
	rule_context rc;
	rc.action_context = an;
	rc.scene_context = NULL;
	return rc;
}
rule_context IndexRules__scene_context(simplified_scene *s) {
	rule_context rc;
	rc.action_context = NULL;
	rc.scene_context = s;
	return rc;
}

#line 65 "inter/index-module/Chapter 2/Index Rules.w"
rule_context IndexRules__no_rule_context(void) {
	rule_context rc;
	rc.action_context = NULL;
	rc.scene_context = NULL;
	return rc;
}

#line 78 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__phrase_fits_rule_context(inter_tree *I, inter_package *rule_pack,
	rule_context rc) {
	if (rule_pack == NULL) return FALSE;
	if (rc.action_context) {
		int passes = FALSE;
		inter_package *rel_pack;
		LOOP_THROUGH_SUBPACKAGES(rel_pack, rule_pack, TL_IS_9092) {
			inter_symbol *act_ds = Metadata__required_symbol(rel_pack, TL_IS_9093);
			if (InterPackage__container(act_ds->definition) == rc.action_context)
				passes = TRUE;
		}
		if (passes == FALSE) return FALSE;
	}
	if (rc.scene_context) {
		inter_symbol *scene_symbol = Metadata__optional_symbol(rule_pack, TL_IS_9094);
		if (scene_symbol == NULL) return FALSE;
		if (InterPackage__container(scene_symbol->definition) !=
			rc.scene_context->pack) return FALSE;
	}
	return TRUE;
}

#line 104 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__is_contextually_empty(inter_tree *I, inter_package *rb_pack, rule_context rc) {
	if (rb_pack) {
		inter_package *entry;
		LOOP_THROUGH_SUBPACKAGES(entry, rb_pack, TL_IS_9095)
			if (IndexRules__phrase_fits_rule_context(I, entry, rc))
				return FALSE;
	}
	return TRUE;
}

#line 117 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__is_empty(inter_tree *I, inter_package *rb_pack) {
	if ((rb_pack) && (IndexRules__no_rules(rb_pack) > 0)) return FALSE;
	return TRUE;
}

#line 122 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__no_rules(inter_package *rb_pack) {
	return InterTree__no_subpackages(rb_pack, TL_IS_9096);
}

#line 129 "inter/index-module/Chapter 2/Index Rules.w"
void IndexRules__rulebook_box(OUTPUT_STREAM, tree_inventory *inv,
	text_stream *titling_key, text_stream *doc_link, inter_package *rb_pack,
	text_stream *disclaimer_instead, int indent, int place_in_expandable_box,
	index_session *session) {
	if (rb_pack == NULL) return;
	localisation_dictionary *LD = Indexing__get_localisation(session);
	TEMPORARY_TEXT(textual_name)
	if (Str__len(titling_key) > 0) Localisation__roman(textual_name, LD, titling_key);
	else Localisation__roman(textual_name, LD, TL_IS_9097);
	string_position start = Str__start(textual_name);
	Str__put(start, Characters__tolower(Str__get(start)));

	int n = IndexRules__no_rules(rb_pack);
	if (place_in_expandable_box) {
		int expand_id = IndexUtilities__extra_ID(session);
		HTML__open_indented_p(OUT, indent+1, "tight");
		IndexUtilities__extra_link(OUT, expand_id);
		if (n == 0) HTML__begin_span(OUT, TL_IS_9098);
		WRITE("%S", textual_name);
		
{
#line 192 "inter/index-module/Chapter 2/Index Rules.w"
	if (Str__len(doc_link) > 0) DocReferences__link(OUT, doc_link);
	WRITE(" ... %S", Metadata__optional_textual(rb_pack, TL_IS_9104));
	IndexUtilities__link_package(OUT, rb_pack);

}
#line 148 "inter/index-module/Chapter 2/Index Rules.w"
;
		WRITE(" (%d rule%s)", n, (n==1)?"":"s");
		if (n == 0) HTML__end_span(OUT);
		HTML_CLOSE("p");
		IndexUtilities__extra_div_open(OUT, expand_id, indent+1, TL_IS_9099);
		
{
#line 166 "inter/index-module/Chapter 2/Index Rules.w"
	HTML__begin_html_table(OUT, NULL, TRUE, 0, 4, 0, 0, 0);
	HTML__first_html_column(OUT, 0);
	HTML__open_indented_p(OUT, 1, "tight");
	WRITE("<b>%S</b>", textual_name);
	
{
#line 192 "inter/index-module/Chapter 2/Index Rules.w"
	if (Str__len(doc_link) > 0) DocReferences__link(OUT, doc_link);
	WRITE(" ... %S", Metadata__optional_textual(rb_pack, TL_IS_9104));
	IndexUtilities__link_package(OUT, rb_pack);

}
#line 170 "inter/index-module/Chapter 2/Index Rules.w"
;
	HTML_CLOSE("p");
	HTML__next_html_column_right_justified(OUT, 0);
	HTML__open_indented_p(OUT, 1, "tight");
	PasteButtons__paste_text(OUT, textual_name);
	WRITE("&nbsp;<i>name</i>");
	HTML_CLOSE("p");
	HTML__end_html_row(OUT);
	HTML__end_html_table(OUT);

	if (n == 0) {
		HTML__open_indented_p(OUT, 2, "tight");
		Localisation__roman(OUT, LD, TL_IS_9103);
		HTML_CLOSE("p");
	} else if (disclaimer_instead) {
		HTML__open_indented_p(OUT, 2, "tight"); WRITE("%S", disclaimer_instead); HTML_CLOSE("p");
	} else {
		IndexRules__rulebook_list(OUT, inv->of_tree, rb_pack, NULL,
			IndexRules__no_rule_context(), session);
	}

}
#line 153 "inter/index-module/Chapter 2/Index Rules.w"
;
		IndexUtilities__extra_div_close(OUT, TL_IS_9100);
	} else {
		HTML__open_indented_p(OUT, indent, "");
		HTML__open_coloured_box(OUT, TL_IS_9101, ROUND_BOX_TOP+ROUND_BOX_BOTTOM);
		
{
#line 166 "inter/index-module/Chapter 2/Index Rules.w"
	HTML__begin_html_table(OUT, NULL, TRUE, 0, 4, 0, 0, 0);
	HTML__first_html_column(OUT, 0);
	HTML__open_indented_p(OUT, 1, "tight");
	WRITE("<b>%S</b>", textual_name);
	
{
#line 192 "inter/index-module/Chapter 2/Index Rules.w"
	if (Str__len(doc_link) > 0) DocReferences__link(OUT, doc_link);
	WRITE(" ... %S", Metadata__optional_textual(rb_pack, TL_IS_9104));
	IndexUtilities__link_package(OUT, rb_pack);

}
#line 170 "inter/index-module/Chapter 2/Index Rules.w"
;
	HTML_CLOSE("p");
	HTML__next_html_column_right_justified(OUT, 0);
	HTML__open_indented_p(OUT, 1, "tight");
	PasteButtons__paste_text(OUT, textual_name);
	WRITE("&nbsp;<i>name</i>");
	HTML_CLOSE("p");
	HTML__end_html_row(OUT);
	HTML__end_html_table(OUT);

	if (n == 0) {
		HTML__open_indented_p(OUT, 2, "tight");
		Localisation__roman(OUT, LD, TL_IS_9103);
		HTML_CLOSE("p");
	} else if (disclaimer_instead) {
		HTML__open_indented_p(OUT, 2, "tight"); WRITE("%S", disclaimer_instead); HTML_CLOSE("p");
	} else {
		IndexRules__rulebook_list(OUT, inv->of_tree, rb_pack, NULL,
			IndexRules__no_rule_context(), session);
	}

}
#line 158 "inter/index-module/Chapter 2/Index Rules.w"
;
		HTML__close_coloured_box(OUT, TL_IS_9102, ROUND_BOX_TOP+ROUND_BOX_BOTTOM);
		HTML_CLOSE("p");
	}
	DISCARD_TEXT(textual_name)
}

#line 200 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__rulebook_list(OUTPUT_STREAM, inter_tree *I, inter_package *rb_pack,
	text_stream *billing, rule_context rc, index_session *session) {
	int resp_count = 0;
	int t = IndexRules__index_rulebook_inner(OUT, 0, I, rb_pack, billing, rc,
		&resp_count, session);
	if (t > 0) HTML_CLOSE("p");
	return resp_count;
}

#line 212 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__index_action_rules(OUTPUT_STREAM, tree_inventory *inv, inter_package *an,
	inter_package *rb, text_stream *key, text_stream *desc, index_session *session) {
	int resp_count = 0;
	IndexUtilities__list_suppress_indexed_links(session);
	int t = IndexRules__index_rulebook_inner(OUT, 0, inv->of_tree,
		IndexRules__find_rulebook(inv, key), desc,
		IndexRules__action_context(an), &resp_count, session);
	if (rb) t += IndexRules__index_rulebook_inner(OUT, t, inv->of_tree, rb, desc,
		IndexRules__no_rule_context(), &resp_count, session);
	if (t > 0) HTML_CLOSE("p");
	IndexUtilities__list_resume_indexed_links(session);
	return resp_count;
}

#line 229 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__index_rulebook_inner(OUTPUT_STREAM, int initial_t, inter_tree *I,
	inter_package *rb_pack, text_stream *billing, rule_context rc, int *resp_count,
	index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	int suppress_outcome = FALSE, count = initial_t;
	if (rb_pack == NULL) return 0;
	if (Str__len(billing) > 0) {
		if (rc.action_context) suppress_outcome = TRUE;
		if (IndexRules__is_contextually_empty(I, rb_pack, rc)) suppress_outcome = TRUE;
	}
	inter_package *prev = NULL;
	inter_package *entry;
	LOOP_THROUGH_SUBPACKAGES(entry, rb_pack, TL_IS_9105) {
		if (IndexRules__phrase_fits_rule_context(I, entry, rc)) {
			if (count++ == 0) HTML__open_indented_p(OUT, 2, "indent");
			else WRITE("<br>");
			if ((Str__len(billing) > 0) && (IndexUtilities__showing_links(session)))
				
{
#line 262 "inter/index-module/Chapter 2/Index Rules.w"
	text_stream *icon_name = NULL; 
	if ((prev == NULL) ||
		(Str__len(Metadata__optional_textual(prev, TL_IS_9106)) == 0)) {
		HTML__icon_with_tooltip(OUT, TL_IS_9107,
			TL_IS_9108, NULL);
	} else {
		switch (Metadata__read_optional_numeric(prev, TL_IS_9109)) {
			case 0: icon_name = TL_IS_9110; break;
			case 1: icon_name = TL_IS_9111; break;
			case 2: icon_name = TL_IS_9112; break;
			default: internal_error("unknown rule specificity");
		}
		HTML__icon_with_tooltip(OUT, icon_name,
			Metadata__optional_textual(prev, TL_IS_9113),
			Metadata__optional_textual(prev, TL_IS_9114));
	}

}
#line 246 "inter/index-module/Chapter 2/Index Rules.w"
;
			WRITE("%S", billing);
			WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
			*resp_count += IndexRules__index_rule(OUT, I, entry, rb_pack, rc, session);
		}
		prev = entry;
	}
	if (suppress_outcome == FALSE) IndexRules__index_outcomes(OUT, I, rb_pack, LD);
	IndexRules__rb_index_placements(OUT, I, rb_pack, LD);
	return count;
}

#line 282 "inter/index-module/Chapter 2/Index Rules.w"
int IndexRules__index_rule(OUTPUT_STREAM, inter_tree *I, inter_package *R,
	inter_package *owner, rule_context rc, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	int no_responses_indexed = 0;
	int response_box_id = IndexUtilities__extra_ID(session);
	text_stream *name = Metadata__optional_textual(R, TL_IS_9115);
	text_stream *italicised_text = Metadata__optional_textual(R, TL_IS_9116);
	text_stream *first_line = Metadata__optional_textual(R, TL_IS_9117);
	if (Str__len(italicised_text) > 0) 
{
#line 319 "inter/index-module/Chapter 2/Index Rules.w"
	WRITE("<i>%S</i>&nbsp;&nbsp;", italicised_text);

}
#line 290 "inter/index-module/Chapter 2/Index Rules.w"
;
	
{
#line 304 "inter/index-module/Chapter 2/Index Rules.w"
	if (rc.scene_context) {
		WRITE("<i>");
		Localisation__roman_t(OUT, LD, TL_IS_9118,
			FauxScenes__scene_name(rc.scene_context));
		WRITE("</i>&nbsp;&nbsp;");
	} else {
		text_stream *during_text = Metadata__optional_textual(R, TL_IS_9119);
		if (Str__len(during_text) > 0) {
			WRITE("<i>");
			Localisation__roman_t(OUT, LD, TL_IS_9120, during_text);
			WRITE("</i>&nbsp;&nbsp;");
		}
	}

}
#line 291 "inter/index-module/Chapter 2/Index Rules.w"
;
	if (Str__len(name) > 0) 
{
#line 326 "inter/index-module/Chapter 2/Index Rules.w"
	HTML__begin_span(OUT, TL_IS_9121);
	WRITE("%S", name);
	HTML__end_span(OUT);
	WRITE("&nbsp;&nbsp;");

	TEMPORARY_TEXT(S)
	WRITE_TO(S, "%S", name);
	PasteButtons__paste_text(OUT, S);
	WRITE("&nbsp;<i>name</i> ");

	Str__clear(S);
	Localisation__roman_tt(S, LD, TL_IS_9122, name,
		Metadata__optional_textual(owner, TL_IS_9123));
	PasteButtons__paste_text(OUT, S);
	WRITE("&nbsp;<i>unlist</i>");
	DISCARD_TEXT(S)

	inter_symbol *R_symbol = Metadata__optional_symbol(R, TL_IS_9124);
	if (R_symbol) {
		int c = InterTree__no_subpackages(R, TL_IS_9125);
		if (c > 0) {
			WRITE("&nbsp;&nbsp;");
			IndexUtilities__extra_link_with(OUT, response_box_id, "responses");
			WRITE("%d", c);
		}
	}

}
#line 292 "inter/index-module/Chapter 2/Index Rules.w"
;
	if ((Str__len(italicised_text) == 0) &&
		(Str__len(name) == 0) && (Str__len(first_line) > 0))
		
{
#line 369 "inter/index-module/Chapter 2/Index Rules.w"
	WRITE("(%S)", first_line);

}
#line 295 "inter/index-module/Chapter 2/Index Rules.w"
;
	
{
#line 372 "inter/index-module/Chapter 2/Index Rules.w"
	IndexUtilities__link_package(OUT, R);

}
#line 296 "inter/index-module/Chapter 2/Index Rules.w"
;
	
{
#line 375 "inter/index-module/Chapter 2/Index Rules.w"
	inter_ti id = Metadata__read_optional_numeric(R, TL_IS_9128);
	if (id > 0) {
		WRITE(" ");
		HTML__begin_span(OUT, TL_IS_9129);
		if (id >= 2) WRITE("%d", id - 2); else WRITE("primitive");
		HTML__end_span(OUT);
	}

}
#line 297 "inter/index-module/Chapter 2/Index Rules.w"
;
	
{
#line 384 "inter/index-module/Chapter 2/Index Rules.w"
	inter_symbol *R_symbol = Metadata__optional_symbol(R, TL_IS_9130);
	if (R_symbol) {
		inter_package *ac_pack;
		LOOP_THROUGH_SUBPACKAGES(ac_pack, R, TL_IS_9131) {
			HTML_TAG("br");
			IndexUtilities__link_package(OUT, ac_pack);
			WRITE("&nbsp;%S", Metadata__required_textual(ac_pack, TL_IS_9132));
		}
	}

}
#line 298 "inter/index-module/Chapter 2/Index Rules.w"
;
	
{
#line 354 "inter/index-module/Chapter 2/Index Rules.w"
	inter_symbol *R_symbol = Metadata__optional_symbol(R, TL_IS_9126);
	if (R_symbol) {
		int c = 0;
		inter_package *resp_pack;
		LOOP_THROUGH_SUBPACKAGES(resp_pack, R, TL_IS_9127) {
			if (c == 0) IndexUtilities__extra_div_open_nested(OUT, response_box_id, 2);
			else HTML_TAG("br");
			IndexRules__index_response(OUT, R, resp_pack, LD);
			c++;
		}
		if (c > 0) IndexUtilities__extra_div_close_nested(OUT);
		no_responses_indexed = c;
	}

}
#line 299 "inter/index-module/Chapter 2/Index Rules.w"
;
	return no_responses_indexed;
}

#line 398 "inter/index-module/Chapter 2/Index Rules.w"
void IndexRules__index_response(OUTPUT_STREAM, inter_package *rule_pack,
	inter_package *resp_pack, localisation_dictionary *LD) {
	int marker = (int) Metadata__read_numeric(resp_pack, TL_IS_9133);
	text_stream *text = Metadata__required_textual(resp_pack, TL_IS_9134);
	WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	HTML__begin_span(OUT, TL_IS_9135);
	WRITE("&nbsp;&nbsp;%c&nbsp;&nbsp; ", 'A' + marker);
	HTML__end_span(OUT);
	HTML__begin_span(OUT, TL_IS_9136);
	WRITE("%S", text);
	HTML__end_span(OUT);
	WRITE("&nbsp;&nbsp;");
	TEMPORARY_TEXT(S)
	WRITE_TO(S, "%S response (%c)",
		Metadata__required_textual(rule_pack, TL_IS_9137), 'A' + marker);
	PasteButtons__paste_text(OUT, S);
	WRITE("&nbsp;<i>name</i>");
	WRITE("&nbsp;");
	Str__clear(S);
	TEMPORARY_TEXT(letter)
	WRITE_TO(letter, "%c", 'A' + marker);
	Localisation__roman_tt(S, LD, TL_IS_9138,
		Metadata__required_textual(rule_pack, TL_IS_9139), letter);
	PasteButtons__paste_text(OUT, S);
	WRITE("&nbsp;<i>set</i>");
	DISCARD_TEXT(letter)
	DISCARD_TEXT(S)
}

#line 428 "inter/index-module/Chapter 2/Index Rules.w"
void IndexRules__index_outcomes(OUTPUT_STREAM, inter_tree *I, inter_package *rb_pack,
	localisation_dictionary *LD) {
	inter_package *ro_pack;
	LOOP_THROUGH_SUBPACKAGES(ro_pack, rb_pack, TL_IS_9140) {
		HTML__open_indented_p(OUT, 2, "hanging");
		WRITE("<i>");
		Localisation__roman(OUT, LD, TL_IS_9141);
		WRITE("</i>&nbsp;&nbsp;");
		int is_def = (int) Metadata__read_optional_numeric(ro_pack, TL_IS_9142);
		if (is_def) WRITE("<b>");
		WRITE("%S", Metadata__optional_textual(ro_pack, TL_IS_9143));
		if (is_def) WRITE("</b> (default)");
		WRITE(" - <i>");
		if (Metadata__read_optional_numeric(ro_pack, TL_IS_9144))
			Localisation__roman(OUT, LD, TL_IS_9145);
		else if (Metadata__read_optional_numeric(ro_pack, TL_IS_9146))
			Localisation__roman(OUT, LD, TL_IS_9147);
		else
			Localisation__roman(OUT, LD, TL_IS_9148);
		WRITE("</i>");
		HTML_CLOSE("p");
	}

	if (Metadata__read_optional_numeric(rb_pack, TL_IS_9149)) {
		HTML__open_indented_p(OUT, 2, "hanging");
		WRITE("<i>");
		Localisation__roman(OUT, LD, TL_IS_9150);
		WRITE("</i>");
		HTML_CLOSE("p");
	}
	if (Metadata__read_optional_numeric(rb_pack, TL_IS_9151)) {
		HTML__open_indented_p(OUT, 2, "hanging");
		WRITE("<i>");
		Localisation__roman(OUT, LD, TL_IS_9152);
		WRITE("</i>");
		HTML_CLOSE("p");
	}
}

#line 467 "inter/index-module/Chapter 2/Index Rules.w"
void IndexRules__rb_index_placements(OUTPUT_STREAM, inter_tree *I, inter_package *rb_pack,
	localisation_dictionary *LD) {
	inter_package *rp_pack;
	LOOP_THROUGH_SUBPACKAGES(rp_pack, rb_pack, TL_IS_9153) {
		WRITE("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;");
		HTML__begin_span(OUT, TL_IS_9154);
		WRITE("<i>NB:</i> %S", Metadata__optional_textual(rp_pack, TL_IS_9155));
		IndexUtilities__link_package(OUT, rp_pack);
		HTML__end_span(OUT);
		HTML_TAG("br");
	}
}

#line 485 "inter/index-module/Chapter 2/Index Rules.w"
void IndexRules__activity_box(OUTPUT_STREAM, inter_tree *I, inter_package *av_pack,
	int indent, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);

	int expand_id = IndexUtilities__extra_ID(session);

	inter_symbol *before_s = Metadata__required_symbol(av_pack, TL_IS_9156);
	inter_symbol *for_s = Metadata__required_symbol(av_pack, TL_IS_9157);
	inter_symbol *after_s = Metadata__required_symbol(av_pack, TL_IS_9158);
	inter_package *before_pack = InterPackage__container(before_s->definition);
	inter_package *for_pack = InterPackage__container(for_s->definition);
	inter_package *after_pack = InterPackage__container(after_s->definition);

	int n = IndexRules__no_rules(before_pack) +
			IndexRules__no_rules(for_pack) +
			IndexRules__no_rules(after_pack);

	TEMPORARY_TEXT(textual_name)
	text_stream *name = Metadata__optional_textual(av_pack, TL_IS_9159);
	if (Str__len(name) > 0) WRITE_TO(textual_name, "%S", name);
	else WRITE_TO(textual_name, "nameless");
	string_position start = Str__start(textual_name);
	Str__put(start, Characters__tolower(Str__get(start)));

	HTML__open_indented_p(OUT, indent+1, "tight");
	IndexUtilities__extra_link(OUT, expand_id);
	if (n == 0) HTML__begin_span(OUT, TL_IS_9160);
	WRITE("%S", textual_name);
	
{
#line 571 "inter/index-module/Chapter 2/Index Rules.w"
	IndexUtilities__link_to_documentation(OUT, av_pack);
	WRITE(" ... ");
	Localisation__roman(OUT, LD, TL_IS_9171);
	IndexUtilities__link_package(OUT, av_pack);

}
#line 513 "inter/index-module/Chapter 2/Index Rules.w"
;
	WRITE(" (%d rule%s)", n, (n==1)?"":"s");
	if (n == 0) HTML__end_span(OUT);
	HTML_CLOSE("p");

	IndexUtilities__extra_div_open(OUT, expand_id, indent+1, TL_IS_9161);

	HTML__begin_html_table(OUT, NULL, TRUE, 0, 4, 0, 0, 0);
	HTML__first_html_column(OUT, 0);

	HTML__open_indented_p(OUT, 1, "tight");
	WRITE("<b>%S</b>", textual_name);
	
{
#line 571 "inter/index-module/Chapter 2/Index Rules.w"
	IndexUtilities__link_to_documentation(OUT, av_pack);
	WRITE(" ... ");
	Localisation__roman(OUT, LD, TL_IS_9171);
	IndexUtilities__link_package(OUT, av_pack);

}
#line 525 "inter/index-module/Chapter 2/Index Rules.w"
;
	HTML_CLOSE("p");

	HTML__next_html_column_right_justified(OUT, 0);

	HTML__open_indented_p(OUT, 1, "tight");

	TEMPORARY_TEXT(skeleton)
	Localisation__roman_t(skeleton, LD, TL_IS_9162, textual_name);
	PasteButtons__paste_text(OUT, skeleton);
	WRITE(":&nbsp;<i>b</i> ");
	Str__clear(skeleton);
	Localisation__roman_t(skeleton, LD, TL_IS_9163, textual_name);
	PasteButtons__paste_text(OUT, skeleton);
	WRITE(":&nbsp;<i>f</i> ");
	Str__clear(skeleton);
	Localisation__roman_t(skeleton, LD, TL_IS_9164, textual_name);
	PasteButtons__paste_text(OUT, skeleton);
	WRITE(":&nbsp;<i>a</i>");
	DISCARD_TEXT(skeleton)

	HTML_CLOSE("p");
	DISCARD_TEXT(textual_name)

	HTML__end_html_row(OUT);
	HTML__end_html_table(OUT);

	IndexRules__rulebook_list(OUT, I, before_pack, TL_IS_9165,
		IndexRules__no_rule_context(), session);
	IndexRules__rulebook_list(OUT, I, for_pack, TL_IS_9166,
		IndexRules__no_rule_context(), session);
	IndexRules__rulebook_list(OUT, I, after_pack, TL_IS_9167,
		IndexRules__no_rule_context(), session);

	inter_package *xref_pack;
	LOOP_THROUGH_SUBPACKAGES(xref_pack, av_pack, TL_IS_9168) {
		HTML__open_indented_p(OUT, 2, "tight");
		WRITE("NB: %S", Metadata__optional_textual(xref_pack, TL_IS_9169));
		IndexUtilities__link_package(OUT, xref_pack);
		HTML_CLOSE("p");
	}

	IndexUtilities__extra_div_close(OUT, TL_IS_9170);
}

#line 45 "inter/index-module/Chapter 2/Lexicon.w"
inter_lexicon *IndexLexicon__stock(inter_tree *I, tree_inventory *inv) {
	inter_lexicon *lexicon = CREATE(inter_lexicon);
	lexicon->first = NULL;
	lexicon->unsorted = NEW_LINKED_LIST(index_lexicon_entry);
	
{
#line 60 "inter/index-module/Chapter 2/Lexicon.w"
	InterNodeList__array_sort(inv->verb_nodes, MakeSynopticModuleStage__module_order);
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->verb_nodes) {
		index_lexicon_entry *lex;
		if (Metadata__read_numeric(pack, TL_IS_9172))
			lex = IndexLexicon__new_entry_with_package(
				Metadata__required_textual(pack, TL_IS_9173), MVERB_TLEXE, pack);
		else
			lex = IndexLexicon__new_entry_with_package(
				Metadata__required_textual(pack, TL_IS_9174), VERB_TLEXE, pack);
		lex->link_to = (int) Metadata__read_numeric(pack, TL_IS_9175);
		ADD_TO_LINKED_LIST(lex, index_lexicon_entry, lexicon->unsorted);
	}

}
#line 49 "inter/index-module/Chapter 2/Lexicon.w"
;
	
{
#line 75 "inter/index-module/Chapter 2/Lexicon.w"
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->preposition_nodes) {
		index_lexicon_entry *lex = IndexLexicon__new_entry_with_package(
			Metadata__required_textual(pack, TL_IS_9176), PREP_TLEXE, pack);
		lex->link_to = (int) Metadata__read_numeric(pack, TL_IS_9177);
	}

}
#line 50 "inter/index-module/Chapter 2/Lexicon.w"
;
	
{
#line 83 "inter/index-module/Chapter 2/Lexicon.w"
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->adjective_nodes) {
		text_stream *lemma = Metadata__required_textual(pack, TL_IS_9178);
		if (Str__len(lemma) > 0) {
			index_lexicon_entry *lex = IndexLexicon__new_entry(lemma, ADJECTIVAL_PHRASE_TLEXE);
			lex->category = "adjective";
			lex->lex_package = pack;
			ADD_TO_LINKED_LIST(lex, index_lexicon_entry, lexicon->unsorted);
		}
	}

}
#line 51 "inter/index-module/Chapter 2/Lexicon.w"
;
	
{
#line 95 "inter/index-module/Chapter 2/Lexicon.w"
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->kind_nodes)
		if (Metadata__read_optional_numeric(pack, TL_IS_9179)) {
			index_lexicon_entry *lex = IndexLexicon__new_entry(
				Metadata__required_textual(pack, TL_IS_9180), COMMON_NOUN_TLEXE);
			lex->link_to = (int) Metadata__read_numeric(pack, TL_IS_9181);
			lex->category = "noun";
			lex->lex_package = pack;
			ADD_TO_LINKED_LIST(lex, index_lexicon_entry, lexicon->unsorted);
		}

}
#line 52 "inter/index-module/Chapter 2/Lexicon.w"
;
	
{
#line 107 "inter/index-module/Chapter 2/Lexicon.w"
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->instance_nodes) {
		if (Metadata__read_optional_numeric(pack, TL_IS_9182)) {
			index_lexicon_entry *lex = IndexLexicon__new_entry(
				Metadata__required_textual(pack, TL_IS_9183), PROPER_NOUN_TLEXE);
			lex->link_to = (int) Metadata__read_numeric(pack, TL_IS_9184);
			lex->category = "noun";
			lex->lex_package = pack;
			ADD_TO_LINKED_LIST(lex, index_lexicon_entry, lexicon->unsorted);
		} else {
			index_lexicon_entry *lex = IndexLexicon__new_entry(
				Metadata__required_textual(pack, TL_IS_9185), ENUMERATED_CONSTANT_TLEXE);
			lex->link_to = (int) Metadata__read_numeric(pack, TL_IS_9186);
			lex->category = "noun";
			lex->lex_package = pack;
			ADD_TO_LINKED_LIST(lex, index_lexicon_entry, lexicon->unsorted);
		}
	}

}
#line 53 "inter/index-module/Chapter 2/Lexicon.w"
;
	
{
#line 130 "inter/index-module/Chapter 2/Lexicon.w"
	index_lexicon_entry *lex;
	LOOP_OVER_LINKED_LIST(lex, index_lexicon_entry, lexicon->unsorted) {
		Str__copy(lex->reduced_to_lower_case, lex->lemma);
		LOOP_THROUGH_TEXT(pos, lex->reduced_to_lower_case)
			Str__put(pos, Characters__tolower(Str__get(pos)));
	}

}
#line 54 "inter/index-module/Chapter 2/Lexicon.w"
;
	
{
#line 143 "inter/index-module/Chapter 2/Lexicon.w"
	index_lexicon_entry *lex;
	LOOP_OVER_LINKED_LIST(lex, index_lexicon_entry, lexicon->unsorted) {
		index_lexicon_entry *lex2, *last_lex;
		if (lexicon->first == NULL) {
			lexicon->first = lex; lex->sorted_next = NULL; continue;
		}
		for (last_lex = NULL, lex2 = lexicon->first; lex2;
			last_lex = lex2, lex2 = lex2->sorted_next)
			if (Str__cmp(lex->reduced_to_lower_case, lex2->reduced_to_lower_case) < 0) {
				if (last_lex == NULL) lexicon->first = lex;
				else last_lex->sorted_next = lex;
				lex->sorted_next = lex2; goto Inserted;
			}
		last_lex->sorted_next = lex; lex->sorted_next = NULL;
		Inserted: ;
	}

}
#line 55 "inter/index-module/Chapter 2/Lexicon.w"
;
	return lexicon;
}

#line 163 "inter/index-module/Chapter 2/Lexicon.w"
index_lexicon_entry *IndexLexicon__new_entry(text_stream *lemma, int part) {
	index_lexicon_entry *lex = CREATE(index_lexicon_entry);
	lex->lemma = Str__duplicate(lemma);
	lex->part_of_speech = part;
	lex->entry_refers_to = NULL_GENERAL_POINTER;
	lex->category = NULL; lex->gloss_note = NULL;
	lex->reduced_to_lower_case = Str__new();
	lex->lex_package = NULL;
	lex->link_to = 0;
	return lex;
}

#line 178 "inter/index-module/Chapter 2/Lexicon.w"
index_lexicon_entry *IndexLexicon__new_entry_with_details(text_stream *lemma, int pos,
	char *category, char *gloss) {
	index_lexicon_entry *lex = IndexLexicon__new_entry(lemma, pos);
	lex->lemma = lemma;
	lex->category = category; lex->gloss_note = gloss;
	return lex;
}

#line 186 "inter/index-module/Chapter 2/Lexicon.w"
index_lexicon_entry *IndexLexicon__new_entry_with_package(text_stream *infinitive, int part,
	inter_package *pack) {
	index_lexicon_entry *lex = IndexLexicon__new_entry(NULL, part);
	lex->lemma = infinitive;
	lex->category = "verb";
	lex->lex_package = pack;
	return lex;
}

#line 209 "inter/index-module/Chapter 2/Lexicon.w"
void IndexLexicon__listing(OUTPUT_STREAM, inter_lexicon *lexicon, int proper_nouns_only,
	localisation_dictionary *LD) {
	index_lexicon_entry *lex;
	inchar32_t current_initial_letter = '?';
	int verb_count = 0, proper_noun_count = 0, c;
	for (lex = lexicon->first; lex; lex = lex->sorted_next)
		if (lex->part_of_speech == PROPER_NOUN_TLEXE)
			proper_noun_count++;
	if (proper_nouns_only) {
		HTML__begin_html_table(OUT, NULL, TRUE, 0, 0, 0, 0, 0);
		HTML__first_html_column(OUT, 0);
	}
	for (c = 0, lex = lexicon->first; lex; lex = lex->sorted_next) {
		if (proper_nouns_only) { if (lex->part_of_speech != PROPER_NOUN_TLEXE) continue; }
		else { if (lex->part_of_speech == PROPER_NOUN_TLEXE) continue; }
		if ((proper_nouns_only) && (c == proper_noun_count/2)) HTML__next_html_column(OUT, 0);
		if (current_initial_letter != Str__get_first_char(lex->reduced_to_lower_case)) {
			if (c > 0) { HTML_OPEN("p"); HTML_CLOSE("p"); }
			current_initial_letter = Str__get_first_char(lex->reduced_to_lower_case);
		}
		c++;
		HTML_OPEN_WITH("p", "class=\"hang\"");

		
{
#line 260 "inter/index-module/Chapter 2/Lexicon.w"
	if (lex->part_of_speech == PREP_TLEXE)
		Localisation__roman_t(OUT, LD, TL_IS_9187, lex->lemma);
	else
		WRITE("%S", lex->lemma);

}
#line 232 "inter/index-module/Chapter 2/Lexicon.w"
;
		
{
#line 277 "inter/index-module/Chapter 2/Lexicon.w"
	switch(lex->part_of_speech) {
		case COMMON_NOUN_TLEXE:
			IndexUtilities__link_to_documentation(OUT, lex->lex_package);
			break;
		case VERB_TLEXE:
		case PREP_TLEXE:
			IndexUtilities__below_link_numbered(OUT, 10000+verb_count++);
			break;
	}
	if ((lex->part_of_speech != ADJECTIVAL_PHRASE_TLEXE) && (lex->link_to > 0))
		IndexUtilities__link(OUT, lex->link_to);

}
#line 233 "inter/index-module/Chapter 2/Lexicon.w"
;

		switch(lex->part_of_speech) {
			case ADJECTIVAL_PHRASE_TLEXE:
				
{
#line 307 "inter/index-module/Chapter 2/Lexicon.w"
	
{
#line 319 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE(" ... <i>");
	if ((proper_nouns_only == FALSE) && (lex->category))
		WRITE("%s", lex->category);

}
#line 307 "inter/index-module/Chapter 2/Lexicon.w"
;
	WRITE(": %S", Metadata__required_textual(lex->lex_package, TL_IS_9191));
	
{
#line 324 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE("</i>");

}
#line 309 "inter/index-module/Chapter 2/Lexicon.w"
;

}
#line 237 "inter/index-module/Chapter 2/Lexicon.w"
; break;
			case ENUMERATED_CONSTANT_TLEXE:
				
{
#line 312 "inter/index-module/Chapter 2/Lexicon.w"
	
{
#line 319 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE(" ... <i>");
	if ((proper_nouns_only == FALSE) && (lex->category))
		WRITE("%s", lex->category);

}
#line 312 "inter/index-module/Chapter 2/Lexicon.w"
;
	WRITE(", ");
	Localisation__roman_t(OUT, LD, TL_IS_9192,
		Metadata__optional_textual(lex->lex_package, TL_IS_9193));
	
{
#line 324 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE("</i>");

}
#line 316 "inter/index-module/Chapter 2/Lexicon.w"
;

}
#line 239 "inter/index-module/Chapter 2/Lexicon.w"
; break;
			case PROPER_NOUN_TLEXE:
				
{
#line 299 "inter/index-module/Chapter 2/Lexicon.w"
	
{
#line 319 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE(" ... <i>");
	if ((proper_nouns_only == FALSE) && (lex->category))
		WRITE("%s", lex->category);

}
#line 299 "inter/index-module/Chapter 2/Lexicon.w"
;
	WRITE("%S", Metadata__required_textual(lex->lex_package, TL_IS_9190));
	
{
#line 324 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE("</i>");

}
#line 301 "inter/index-module/Chapter 2/Lexicon.w"
;

}
#line 241 "inter/index-module/Chapter 2/Lexicon.w"
; break;
			case COMMON_NOUN_TLEXE:
				
{
#line 290 "inter/index-module/Chapter 2/Lexicon.w"
	
{
#line 319 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE(" ... <i>");
	if ((proper_nouns_only == FALSE) && (lex->category))
		WRITE("%s", lex->category);

}
#line 290 "inter/index-module/Chapter 2/Lexicon.w"
;
	WRITE(", ");
	Localisation__roman_t(OUT, LD, TL_IS_9188,
		Metadata__optional_textual(lex->lex_package, TL_IS_9189));
	
{
#line 324 "inter/index-module/Chapter 2/Lexicon.w"
	WRITE("</i>");

}
#line 294 "inter/index-module/Chapter 2/Lexicon.w"
;

}
#line 243 "inter/index-module/Chapter 2/Lexicon.w"
; break;
		}
		if (lex->gloss_note) WRITE(" <i>%s</i>", lex->gloss_note);
		HTML_CLOSE("p");
	}
	if (proper_nouns_only) { HTML__end_html_row(OUT); HTML__end_html_table(OUT); }
}

#line 41 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__new(inter_package *pack, index_session *session) {
	faux_instance *I = CREATE(faux_instance);
	I->index_appearances = 0;
	I->package = pack;
	I->name = Str__duplicate(Metadata__required_textual(pack, TL_IS_9194));
	I->printed_name = Str__duplicate(Metadata__required_textual(pack, TL_IS_9195));
	I->abbrev = Str__duplicate(Metadata__required_textual(pack, TL_IS_9196));
	I->kind_text = Str__duplicate(Metadata__required_textual(pack, TL_IS_9197));
	I->kind_chain = Str__duplicate(Metadata__required_textual(pack, TL_IS_9198));
	I->other_side = NULL;
	I->direction_index = -1;

	I->backdrop_presences = NEW_LINKED_LIST(faux_instance);
	I->region_enclosing = NULL;
	I->next_room_in_submap = NULL;
	I->opposite_direction = NULL;
	I->object_tree_sibling = NULL;
	I->object_tree_child = NULL;
	I->progenitor = NULL;
	I->incorp_tree_sibling = NULL;
	I->incorp_tree_child = NULL;

	I->anchor_text = Str__new();
	WRITE_TO(I->anchor_text, "fi%d", I->allocation_id);

	I->fimd = FauxInstances__new_fimd(I, session);
	return I;
}

#line 101 "inter/index-module/Chapter 2/Faux Instances.w"
fi_map_data FauxInstances__new_fimd(faux_instance *I, index_session *session) {
	fi_map_data fimd;
	fimd.submap = NULL;
	fimd.position = Geometry__zero();
	fimd.saved_gridpos = Geometry__zero();
	fimd.cooled = FALSE;
	fimd.shifted = FALSE;
	fimd.zone = 0;
	fimd.colour = NULL;
	fimd.text_colour = NULL;
	fimd.eps_x = 0;
	fimd.eps_y = 0;
	fimd.map_connection_a = NULL;
	fimd.map_connection_b = NULL;
	for (int i=0; i<MAX_DIRECTIONS; i++) {
		fimd.exit_lengths[i] = 0;
		fimd.exits[i] = NULL;
		fimd.lock_exits[i] = NULL;
		fimd.spatial_relationship[i] = NULL;
		fimd.exits_set_at[i] = -1;
	}
	ConfigureIndexMap__prepare_map_parameter_scope(&(fimd.local_map_parameters), session);
	return fimd;
}

#line 142 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance_set *FauxInstances__new_empty_set(void) {
	faux_instance_set *faux_set = CREATE(faux_instance_set);
	faux_set->no_direction_fi = 0;
	faux_set->no_room_fi = 0;
	faux_set->instances = NEW_LINKED_LIST(faux_instance);
	faux_set->start_faux_instance = NULL;
	faux_set->faux_yourself = NULL;
	faux_set->faux_benchmark = NULL;
	faux_set->rubrics = NEW_LINKED_LIST(rubric_holder);
	return faux_set;
}

#line 177 "inter/index-module/Chapter 2/Faux Instances.w"
void FauxInstances__make_faux(index_session *session) {
	faux_instance_set *faux_set = FauxInstances__new_empty_set();
	session->set_of_instances = faux_set;

	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->instance_nodes, MakeSynopticModuleStage__module_order);
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->instance_nodes)
		if (Metadata__read_optional_numeric(pack,  TL_IS_9199))
			
{
#line 201 "inter/index-module/Chapter 2/Faux Instances.w"
	faux_instance *I = FauxInstances__new(pack, session);
	ADD_TO_LINKED_LIST(I, faux_instance, faux_set->instances);
	if (FauxInstances__is_a_direction(I)) I->direction_index = faux_set->no_direction_fi++;
	if (FauxInstances__is_a_room(I)) faux_set->no_room_fi++;
	if (Metadata__read_optional_numeric(pack, TL_IS_9200)) faux_set->faux_yourself = I;
	if (Metadata__read_optional_numeric(pack, TL_IS_9201)) faux_set->faux_benchmark = I;
	if (Metadata__read_optional_numeric(pack, TL_IS_9202)) faux_set->start_faux_instance = I;

}
#line 186 "inter/index-module/Chapter 2/Faux Instances.w"
;
	faux_instance *I;
	LOOP_OVER_FAUX_INSTANCES(faux_set, I) {
		inter_package *pack = I->package;
		
{
#line 210 "inter/index-module/Chapter 2/Faux Instances.w"
	I->region_enclosing = FauxInstances__xref(faux_set, I->package, TL_IS_9203);
	I->object_tree_sibling = FauxInstances__xref(faux_set, I->package, TL_IS_9204);
	I->object_tree_child = FauxInstances__xref(faux_set, I->package, TL_IS_9205);
	I->progenitor = FauxInstances__xref(faux_set, I->package, TL_IS_9206);
	I->incorp_tree_sibling = FauxInstances__xref(faux_set, I->package, TL_IS_9207);
	I->incorp_tree_child = FauxInstances__xref(faux_set, I->package, TL_IS_9208);

}
#line 190 "inter/index-module/Chapter 2/Faux Instances.w"
;
		if (FauxInstances__is_a_room(I)) 
{
#line 218 "inter/index-module/Chapter 2/Faux Instances.w"
	inter_tree_node *P = Metadata__optional_list(pack, TL_IS_9209);
	if (P) {
		for (int i=0; i<MAX_DIRECTIONS; i++) {
			int offset = 2*i;
			if (offset >= ConstantInstruction__list_len(P)) break;
			inter_pair val = ConstantInstruction__list_entry(P, offset);
			if (InterValuePairs__is_symbolic(val)) {
				inter_symbol *S = InterValuePairs__to_symbol_in(val, pack);
				if (S == NULL) internal_error("malformed map metadata");
				I->fimd.exits[i] = FauxInstances__symbol_to_faux_instance(faux_set, S);
			} else if (InterValuePairs__is_zero(val) == FALSE)
				internal_error("malformed map metadata");
			inter_pair val2 = ConstantInstruction__list_entry(P, offset+1);
			if (InterValuePairs__is_number(val2) == FALSE)
				internal_error("malformed map metadata");
			inter_ti N = InterValuePairs__to_number(val2);
			if (N) I->fimd.exits_set_at[i] = (int) N;
		}
	}

}
#line 191 "inter/index-module/Chapter 2/Faux Instances.w"
;
		if (FauxInstances__is_a_backdrop(I)) 
{
#line 239 "inter/index-module/Chapter 2/Faux Instances.w"
	inter_tree_node *P = Metadata__optional_list(pack, TL_IS_9210);
	if (P) {
		for (int i=0; i<ConstantInstruction__list_len(P); i++) {
			inter_pair val = ConstantInstruction__list_entry(P, i);
			if (InterValuePairs__is_symbolic(val)) {
				inter_symbol *S =
					InterValuePairs__to_symbol_in(val, pack);
				if (S == NULL) internal_error("malformed map metadata");
				faux_instance *FL = FauxInstances__symbol_to_faux_instance(faux_set, S);
				ADD_TO_LINKED_LIST(I, faux_instance, FL->backdrop_presences);
			} else internal_error("malformed backdrop metadata");
		}
	}

}
#line 192 "inter/index-module/Chapter 2/Faux Instances.w"
;
		if (FauxInstances__is_a_direction(I)) 
{
#line 254 "inter/index-module/Chapter 2/Faux Instances.w"
	I->opposite_direction = FauxInstances__xref(faux_set, I->package, TL_IS_9211);

}
#line 193 "inter/index-module/Chapter 2/Faux Instances.w"
;
		if (FauxInstances__is_a_door(I)) 
{
#line 257 "inter/index-module/Chapter 2/Faux Instances.w"
	I->other_side = FauxInstances__xref(faux_set, I->package, TL_IS_9212);
	I->fimd.map_connection_a = FauxInstances__xref(faux_set, I->package, TL_IS_9213);
	I->fimd.map_connection_b = FauxInstances__xref(faux_set, I->package, TL_IS_9214);

}
#line 194 "inter/index-module/Chapter 2/Faux Instances.w"
;
	}

	FauxInstances__decode_hints(session, 1);
}

#line 270 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__xref(faux_instance_set *faux_set, inter_package *pack,
	text_stream *key) {
	return FauxInstances__symbol_to_faux_instance(faux_set,
		Metadata__optional_symbol(pack, key));
}

#line 276 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__symbol_to_faux_instance(faux_instance_set *faux_set,
	inter_symbol *S) {
	if (S == NULL) return NULL;
	inter_package *want = InterPackage__container(S->definition);
	faux_instance *I;
	LOOP_OVER_FAUX_INSTANCES(faux_set, I)
		if (I->package == want)
			return I;
	return NULL;
}

#line 297 "inter/index-module/Chapter 2/Faux Instances.w"
void FauxInstances__decode_hints(index_session *session, int pass) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	inter_tree *I = Indexing__get_tree(session);
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9215);
	inter_package *hint_pack;
	LOOP_THROUGH_SUBPACKAGES(hint_pack, pack, TL_IS_9216) {
		faux_instance *from = FauxInstances__xref(faux_set, hint_pack, TL_IS_9217);
		faux_instance *to = FauxInstances__xref(faux_set, hint_pack, TL_IS_9218);
		faux_instance *dir = FauxInstances__xref(faux_set, hint_pack, TL_IS_9219);
		faux_instance *as_dir = FauxInstances__xref(faux_set, hint_pack, TL_IS_9220);
		if ((dir) && (as_dir)) {
			if (pass == 1) 
{
#line 349 "inter/index-module/Chapter 2/Faux Instances.w"
	session->story_dir_to_page_dir[dir->direction_index] = as_dir->direction_index;

}
#line 308 "inter/index-module/Chapter 2/Faux Instances.w"
;
			continue;
		}
		if ((from) && (dir)) {
			if (pass == 1) 
{
#line 354 "inter/index-module/Chapter 2/Faux Instances.w"
	SpatialMap__lock_exit_in_place(from, dir->direction_index, to, session);

}
#line 312 "inter/index-module/Chapter 2/Faux Instances.w"
;
			continue;
		}
		text_stream *name = Metadata__optional_textual(hint_pack, TL_IS_9221);
		if (Str__len(name) > 0) {
			int scope_level = (int) Metadata__read_optional_numeric(hint_pack, TL_IS_9222);
			faux_instance *scope_I = FauxInstances__xref(faux_set, hint_pack, TL_IS_9223);
			text_stream *text_val = Metadata__optional_textual(hint_pack, TL_IS_9224);
			int int_val = (int) Metadata__read_optional_numeric(hint_pack, TL_IS_9225);
			int is_int = (int) Metadata__read_optional_numeric(hint_pack, TL_IS_9226);
			if (scope_level != 1000000) {
				if (pass == 2) 
{
#line 367 "inter/index-module/Chapter 2/Faux Instances.w"
	map_parameter_scope *scope = NULL;
	linked_list *L = Indexing__get_list_of_EPS_map_levels(session);
	EPS_map_level *eml;
	LOOP_OVER_LINKED_LIST(eml, EPS_map_level, L)
		if ((eml->contains_rooms)
			&& (eml->map_level - SpatialMap__benchmark_level(session) == scope_level))
			scope = &(eml->map_parameters);
	if (scope) ConfigureIndexMap__put_mp(name, scope, scope_I, text_val, int_val, is_int, session);

}
#line 323 "inter/index-module/Chapter 2/Faux Instances.w"
;
			} else {
				if (pass == 1) 
{
#line 360 "inter/index-module/Chapter 2/Faux Instances.w"
	ConfigureIndexMap__put_mp(name, NULL, scope_I, text_val, int_val, is_int, session);

}
#line 325 "inter/index-module/Chapter 2/Faux Instances.w"
;
			}
			continue;
		}
		text_stream *annotation = Metadata__optional_textual(hint_pack, TL_IS_9227);
		if (Str__len(annotation) > 0) {
			if (pass == 1) {
				rubric_holder *rh = CREATE(rubric_holder);
				rh->annotation = annotation;
				rh->point_size = (int) Metadata__read_optional_numeric(hint_pack, TL_IS_9228);
				rh->font = Metadata__optional_textual(hint_pack, TL_IS_9229);
				rh->colour = Metadata__optional_textual(hint_pack, TL_IS_9230);
				rh->at_offset = (int) Metadata__read_optional_numeric(hint_pack, TL_IS_9231);
				rh->offset_from = FauxInstances__xref(faux_set, hint_pack, TL_IS_9232);
				ADD_TO_LINKED_LIST(rh, rubric_holder, faux_set->rubrics);
			}
			continue;
		}
	}
}

#line 379 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__start_room(index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	return faux_set->start_faux_instance;
}

#line 384 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__yourself(index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	return faux_set->faux_yourself;
}

#line 389 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__benchmark(index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	return faux_set->faux_benchmark;
}

#line 395 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__no_directions(index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	return faux_set->no_direction_fi;
}

#line 400 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__no_rooms(index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	return faux_set->no_room_fi;
}

#line 408 "inter/index-module/Chapter 2/Faux Instances.w"
text_stream *FauxInstances__get_name(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->name;
}

#line 413 "inter/index-module/Chapter 2/Faux Instances.w"
void FauxInstances__write_name(OUTPUT_STREAM, faux_instance *I) {
	WRITE("%S", FauxInstances__get_name(I));
}

#line 417 "inter/index-module/Chapter 2/Faux Instances.w"
void FauxInstances__write_kind(OUTPUT_STREAM, faux_instance *I) {
	WRITE("%S", I->kind_text);
}

#line 421 "inter/index-module/Chapter 2/Faux Instances.w"
void FauxInstances__write_kind_chain(OUTPUT_STREAM, faux_instance *I) {
	WRITE("%S", I->kind_chain);
}

#line 425 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__region_of(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->region_enclosing;
}

#line 430 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__opposite_direction(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->opposite_direction;
}

#line 435 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__other_side_of_door(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->other_side;
}

#line 440 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__sibling(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->object_tree_sibling;
}

#line 445 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__child(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->object_tree_child;
}

#line 450 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__progenitor(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->progenitor;
}

#line 455 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__incorp_child(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->incorp_tree_child;
}

#line 460 "inter/index-module/Chapter 2/Faux Instances.w"
faux_instance *FauxInstances__incorp_sibling(faux_instance *I) {
	if (I == NULL) return NULL;
	return I->incorp_tree_sibling;
}

#line 465 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_direction(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9233)) return TRUE;
	return FALSE;
}

#line 471 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_room(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9234)) return TRUE;
	return FALSE;
}

#line 477 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_door(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9235)) return TRUE;
	return FALSE;
}

#line 483 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_region(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9236)) return TRUE;
	return FALSE;
}

#line 489 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_backdrop(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9237)) return TRUE;
	return FALSE;
}

#line 495 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_thing(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9238)) return TRUE;
	return FALSE;
}

#line 501 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_supporter(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9239)) return TRUE;
	return FALSE;
}

#line 507 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_person(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9240)) return TRUE;
	return FALSE;
}

#line 513 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_worn(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9241)) return TRUE;
	return FALSE;
}

#line 519 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_everywhere(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9242)) return TRUE;
	return FALSE;
}

#line 525 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__is_a_part(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Metadata__read_optional_numeric(I->package, TL_IS_9243)) return TRUE;
	return FALSE;
}

#line 531 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__created_at(faux_instance *I) {
	if (I == NULL) return -1;
	return (int) Metadata__read_optional_numeric(I->package,  TL_IS_9244);
}

#line 536 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__kind_set_at(faux_instance *I) {
	if (I == NULL) return -1;
	return (int) Metadata__read_optional_numeric(I->package,  TL_IS_9245);
}

#line 541 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__progenitor_set_at(faux_instance *I) {
	if (I == NULL) return -1;
	return (int) Metadata__read_optional_numeric(I->package,  TL_IS_9246);
}

#line 546 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__region_set_at(faux_instance *I) {
	if (I == NULL) return -1;
	return (int) Metadata__read_optional_numeric(I->package,  TL_IS_9247);
}

#line 551 "inter/index-module/Chapter 2/Faux Instances.w"
void FauxInstances__get_door_data(faux_instance *door,
	faux_instance **c1, faux_instance **c2) {
	if (c1) *c1 = door->fimd.map_connection_a;
	if (c2) *c2 = door->fimd.map_connection_b;
}

#line 557 "inter/index-module/Chapter 2/Faux Instances.w"
map_parameter_scope *FauxInstances__get_parameters(faux_instance *I) {
	if (I == NULL) return NULL;
	return &(I->fimd.local_map_parameters);
}

#line 562 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__specify_kind(faux_instance *I) {
	if (I == NULL) return FALSE;
	if (Str__eq(I->kind_text, TL_IS_9248)) return FALSE;
	if (Str__eq(I->kind_text, TL_IS_9249)) return FALSE;
	return TRUE;
}

#line 573 "inter/index-module/Chapter 2/Faux Instances.w"
void FauxInstances__increment_indexing_count(faux_instance *I) {
	I->index_appearances++;
}

#line 577 "inter/index-module/Chapter 2/Faux Instances.w"
int FauxInstances__indexed_yet(faux_instance *I) {
	if (I->index_appearances > 0) return TRUE;
	return FALSE;
}

#line 35 "inter/index-module/Chapter 2/Faux Scenes.w"
void FauxScenes__list_of_faux_scenes(index_session *session) {
	linked_list *L = NEW_LINKED_LIST(simplified_scene);
	session->list_of_scenes = L;
	inter_tree *I = Indexing__get_tree(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->scene_nodes, FauxScenes__scene_order);
	InterNodeList__array_sort(inv->rulebook_nodes, MakeSynopticModuleStage__module_order);

	inter_package *scene_pack;
	LOOP_OVER_INVENTORY_PACKAGES(scene_pack, i, inv->scene_nodes)
		ADD_TO_LINKED_LIST(FauxScenes__simplified(I, scene_pack), simplified_scene, L);
}

#line 53 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__scene_order(const void *ent1, const void *ent2) {
	ina_entry *E1 = (ina_entry *) ent1;
	ina_entry *E2 = (ina_entry *) ent2;
	if (E1 == E2) return 0;
	inter_tree_node *P1 = E1->node;
	inter_tree_node *P2 = E2->node;
	inter_package *sc1 = PackageInstruction__at_this_head(P1);
	inter_package *sc2 = PackageInstruction__at_this_head(P2);
	if (Metadata__read_optional_numeric(sc1, TL_IS_9250)) return -1;
	if (Metadata__read_optional_numeric(sc2, TL_IS_9251)) return 1;
	text_stream *SW1 = Metadata__required_textual(sc1, TL_IS_9252);
	text_stream *SW2 = Metadata__required_textual(sc2, TL_IS_9253);
	return Str__cmp(SW1, SW2);
}

#line 72 "inter/index-module/Chapter 2/Faux Scenes.w"
simplified_scene *FauxScenes__simplified(inter_tree *I, inter_package *sc_pack) {
	simplified_scene *ssc = CREATE(simplified_scene);
	ssc->pack = sc_pack;
	ssc->no_ends = 0;
	ssc->indexed_already = FALSE;
	inter_package *end_pack;
	LOOP_THROUGH_SUBPACKAGES(end_pack, sc_pack, TL_IS_9254) {
		simplified_end *se = CREATE(simplified_end);
		se->end_pack = end_pack;
		se->anchor_connectors = NULL;
		inter_package *con_pack;
		LOOP_THROUGH_SUBPACKAGES(con_pack, end_pack, TL_IS_9255) {
			simplified_connector *scon = CREATE(simplified_connector);
			scon->con_pack = con_pack;
			scon->next = NULL;
			if (se->anchor_connectors == NULL) {
				se->anchor_connectors = scon;
			} else {
				simplified_connector *last = se->anchor_connectors;
				while ((last) && (last->next)) last = last->next;
				last->next = scon;
			}
			scon->connect_to = NULL;
		}
		if (ssc->no_ends >= MAX_SCENE_ENDS) internal_error("too many scene ends");
		ssc->ends[ssc->no_ends++] = se;
	}
	return ssc;
}

#line 103 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__is_entire_game(simplified_scene *ssc) {
	if (Metadata__read_optional_numeric(ssc->pack, TL_IS_9256)) return TRUE;
	return FALSE;
}

#line 108 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__recurs(simplified_scene *ssc) {
	if (Metadata__read_optional_numeric(ssc->pack, TL_IS_9257)) return TRUE;
	return FALSE;
}

#line 113 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__never_ends(simplified_scene *ssc) {
	if (Metadata__read_optional_numeric(ssc->pack, TL_IS_9258)) return TRUE;
	return FALSE;
}

#line 118 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__starts_at_start_of_play(simplified_scene *ssc) {
	if (Metadata__read_optional_numeric(ssc->pack, TL_IS_9259)) return TRUE;
	return FALSE;
}

#line 123 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__starts_on_condition(simplified_scene *ssc) {
	if (Metadata__read_optional_numeric(ssc->pack, TL_IS_9260)) return TRUE;
	return FALSE;
}

#line 128 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__no_ends(simplified_scene *ssc) {
	return ssc->no_ends;
}

#line 132 "inter/index-module/Chapter 2/Faux Scenes.w"
text_stream *FauxScenes__scene_name(simplified_scene *ssc) {
	return Metadata__required_textual(ssc->pack, TL_IS_9261);
}

#line 137 "inter/index-module/Chapter 2/Faux Scenes.w"
text_stream *FauxScenes__end_name(simplified_end *se) {
	return Metadata__required_textual(se->end_pack, TL_IS_9262);
}

#line 141 "inter/index-module/Chapter 2/Faux Scenes.w"
text_stream *FauxScenes__anchor_condition(simplified_end *se) {
	return Metadata__required_textual(se->end_pack, TL_IS_9263);
}

#line 145 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__has_anchor_condition(simplified_end *se) {
	if (Str__len(FauxScenes__anchor_condition(se)) > 0) return TRUE;
	return FALSE;
}

#line 150 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__anchor_condition_set_at(simplified_end *se) {
	return (int) Metadata__read_optional_numeric(se->end_pack, TL_IS_9264);
}

#line 154 "inter/index-module/Chapter 2/Faux Scenes.w"
inter_symbol *FauxScenes__end_rulebook(simplified_end *se) {
	return Metadata__optional_symbol(se->end_pack, TL_IS_9265);
}

#line 162 "inter/index-module/Chapter 2/Faux Scenes.w"
simplified_scene *FauxScenes__connects_to(simplified_connector *scon, index_session *session) {
	if (scon->connect_to) return scon->connect_to;
	inter_symbol *sc_symbol = Metadata__optional_symbol(scon->con_pack, TL_IS_9266);
	if (sc_symbol) {
		inter_package *to_pack = InterPackage__container(sc_symbol->definition);
		linked_list *L = Indexing__get_list_of_scenes(session);
		simplified_scene *ssc;
		LOOP_OVER_LINKED_LIST(ssc, simplified_scene, L)
			if (ssc->pack == to_pack) {
				scon->connect_to = ssc;
				return ssc;
			}
	}
	internal_error("scene metadata broken: bad connector");
	return NULL;
}

#line 179 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__scon_end(simplified_connector *scon) {
	return (int) Metadata__read_numeric(scon->con_pack, TL_IS_9267);
}

#line 183 "inter/index-module/Chapter 2/Faux Scenes.w"
int FauxScenes__scon_at(simplified_connector *scon) {
	return (int) Metadata__read_numeric(scon->con_pack, TL_IS_9268);
}

#line 41 "inter/index-module/Chapter 3/The Periodic Table.w"
void Elements__periodic_table(OUTPUT_STREAM, index_page *current_page,
	text_stream *index_leaf, index_session *session) {
	localisation_dictionary *D = Indexing__get_localisation(session);
	int max_elements = 0;
	index_page *ip;
	linked_list *L = Indexing__get_list_of_pages(session);
	LOOP_OVER_LINKED_LIST(ip, index_page, L)
		if (max_elements < ip->no_elements)
			max_elements = ip->no_elements;

	HTML_OPEN_WITH("div", "id=\"periodictable\"");
	HTML_OPEN_WITH("table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");
	if (Str__eq_wide_string(index_leaf, U"Welcome.html"))
		
{
#line 73 "inter/index-module/Chapter 3/The Periodic Table.w"
	HTML_OPEN_WITH("tr", "id=\"surround0\"");
	HTML_OPEN("td");
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "colspan=\"2\"");
	HTML_TAG_WITH("img", "src='inform:/doc_images/index@2x.png' border=1 width=115 height=115");
	HTML_CLOSE("td");
	HTML_OPEN_WITH("td", "colspan=\"%d\" style=\"width:100%%;\"", max_elements - 1);
	HTML_OPEN_WITH("div", "class=\"headingpanellayoutdeeper headingpanel\"");
	HTML__begin_span(OUT, TL_IS_9269);
	WRITE("Welcome to the Index");
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_OPEN_WITH("div", "class=\"headingrubric\"");
	HTML__begin_span(OUT, TL_IS_9270);
	WRITE("A guide which grows with your project");
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 54 "inter/index-module/Chapter 3/The Periodic Table.w"
;
	HTML_CLOSE("table");
	LOOP_OVER_LINKED_LIST(ip, index_page, L)
		if (((Str__eq_wide_string(index_leaf, U"Welcome.html")) || (ip == current_page)) &&
			(Str__eq_wide_string(ip->page_leafname, U"Welcome") == FALSE)) {
			HTML_OPEN_WITH("table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");
			
{
#line 94 "inter/index-module/Chapter 3/The Periodic Table.w"
	if (Str__eq_wide_string(index_leaf, U"Welcome.html")) {
		HTML_OPEN("tr");
		HTML_OPEN_WITH("td", "onclick=\"window.location='%S.html'; return false;\"",
			ip->page_leafname);
		HTML_OPEN_WITH("div", "class=\"periodictablesidebar periodictablesidebarcolour\"");
		HTML_CLOSE("div");
		HTML_CLOSE("td");
	} else {
		HTML_OPEN_WITH("tr", "id=\"surround%d\"", ip->allocation_id+1);
		HTML_OPEN_WITH("td", "onclick=\"window.location='Welcome.html'; return false;\"");
		HTML_OPEN_WITH("div", "class=\"periodictablesidebar periodictablesidebarcolour\"");
		HTML_CLOSE("div");
		HTML_CLOSE("td");
	}

}
#line 60 "inter/index-module/Chapter 3/The Periodic Table.w"
;
			index_element *ie;
			LOOP_OVER_LINKED_LIST(ie, index_element, ip->elements)
				
{
#line 110 "inter/index-module/Chapter 3/The Periodic Table.w"
	if (ip == current_page) {
		HTML_OPEN_WITH("td", "onclick=\"click_element_box('segment%d'); return false;\"",
			ie->atomic_number);
	} else {
		HTML_OPEN_WITH("td", "onclick=\"window.location='%S.html?segment%d'; return false;\"",
			ip->page_leafname, ie->atomic_number);
	}
	HTML_OPEN_WITH("div", "id=\"box%d_%d\" class=\"elementbox\"",
		ip->allocation_id+1, ie->atomic_number);
	HTML_OPEN_WITH("a", "class=\"elementlink\" title=\"%S\" href=\"#\"", ie->element_name);
	HTML__begin_span(OUT, TL_IS_9271);
	WRITE("%S", ie->chemical_symbol);
	HTML__end_span(OUT);
	HTML_CLOSE("a"); WRITE("\n");
	HTML_OPEN_WITH("div", "class=\"elementnumber\"");
	HTML__begin_span(OUT, TL_IS_9272);
	WRITE("%d", ie->atomic_number);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_OPEN_WITH("div", "class=\"elementtitle\"");
	HTML__begin_span(OUT, TL_IS_9273);
	WRITE("%S", ie->element_name);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_CLOSE("div");
	HTML_CLOSE("td");

}
#line 63 "inter/index-module/Chapter 3/The Periodic Table.w"
;
			
{
#line 138 "inter/index-module/Chapter 3/The Periodic Table.w"
	TEMPORARY_TEXT(tds)
	if (ip == current_page) {
		WRITE_TO(tds, "onclick=\"show_all_elements(); return false;\" ");
	} else {
		WRITE_TO(tds, "onclick=\"window.location='%S.html'; return false;\" ",
			ip->page_leafname);
	}
	if (ip->no_elements < max_elements)
		WRITE_TO(tds, "colspan=\"%d\" ", max_elements - ip->no_elements + 1);
	WRITE_TO(tds, "style=\"width:100%%\"");
	HTML_OPEN_WITH("td", "%S", tds);
	DISCARD_TEXT(tds)
	WRITE("\n");

	HTML_OPEN_WITH("div", "class=\"headingpanellayout headingpanel\"");
	HTML_OPEN_WITH("div", "class=\"headingtext\"");
	HTML__begin_span(OUT, TL_IS_9274);
	WRITE("%S", ip->page_title);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_OPEN_WITH("div", "class=\"headingrubric\"");
	HTML__begin_span(OUT, TL_IS_9275);
	WRITE("%S", ip->page_explanation);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_CLOSE("div");

	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 64 "inter/index-module/Chapter 3/The Periodic Table.w"
;
			HTML_CLOSE("table");
		}
	HTML_CLOSE("div");
	if (Str__eq_wide_string(index_leaf, U"Welcome.html") == FALSE)
		
{
#line 174 "inter/index-module/Chapter 3/The Periodic Table.w"
	if (current_page) {
		index_element *ie;
		LOOP_OVER_LINKED_LIST(ie, index_element, current_page->elements) {
			HTML_OPEN_WITH("div", "id=\"segment%d\"", ie->atomic_number);
			HTML_TAG("hr");
			IndexUtilities__banner_line(OUT, current_page, ie->atomic_number, ie->chemical_symbol,
				ie->element_name, ie->explanation_key, NULL, D);
			Elements__render(OUT, ie->chemical_symbol, session);
			HTML_CLOSE("div");
		}
	}
	HTML_TAG("hr");

}
#line 69 "inter/index-module/Chapter 3/The Periodic Table.w"
;
}

#line 191 "inter/index-module/Chapter 3/The Periodic Table.w"
void Elements__test_card(OUTPUT_STREAM, wording W, index_session *session) {
	TEMPORARY_TEXT(elt)
	WRITE_TO(elt, "%+W", W);
	Elements__render(OUT, elt, session);
	DISCARD_TEXT(elt)
}

#line 201 "inter/index-module/Chapter 3/The Periodic Table.w"
void Elements__render(OUTPUT_STREAM, text_stream *elt, index_session *session) {
	if (Str__eq_wide_string(elt, U"A1")) { GroupedElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"A2")) { AlphabeticElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Ar")) { ArithmeticElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Bh")) { BehaviourElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"C"))  { ContentsElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Cd")) { CardElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Ch")) { ChartElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Cm")) { CommandsElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Ev")) { EventsElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Fi")) { FiguresElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Gz")) { GazetteerElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"In")) { InnardsElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Lx")) { LexiconElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Mp")) { MapElement__render(OUT, session, FALSE); return; }
	if (Str__eq_wide_string(elt, U"MT")) { MapElement__render(OUT, session, TRUE); return; }
	if (Str__eq_wide_string(elt, U"Ph")) { PhrasebookElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Pl")) { PlotElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Rl")) { RelationsElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"RS")) { RulesForScenesElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"St")) { StandardsElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Tb")) { TablesElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"To")) { TokensElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Vb")) { VerbsElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Vl")) { ValuesElement__render(OUT, session); return; }
	if (Str__eq_wide_string(elt, U"Xt")) { ExtrasElement__render(OUT, session); return; }

	HTML_OPEN("p"); WRITE("NO CONTENT"); HTML_CLOSE("p");
}

#line 8 "inter/index-module/Chapter 3/Alphabetic Element.w"
void AlphabeticElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->action_nodes, AlphabeticElement__alphabetical_order);

	HTML__begin_html_table(OUT, NULL, FALSE, 0, 0, 0, 0, 0);
	HTML__first_html_column(OUT, 0);
	AlphabeticElement__column(OUT, TL_IS_9276, LD);
	HTML__next_html_column(OUT, 0);
	AlphabeticElement__column(OUT, TL_IS_9277, LD);
	HTML__next_html_column(OUT, 0);
	AlphabeticElement__column(OUT, TL_IS_9278, LD);
	HTML__end_html_row(OUT);
	inter_package *an_pack;
	LOOP_OVER_INVENTORY_PACKAGES(an_pack, i, inv->action_nodes) {
		inter_ti assim = Metadata__read_optional_numeric(an_pack, TL_IS_9279);
		if (assim) continue;
		inter_ti id = Metadata__read_numeric(an_pack, TL_IS_9280);
		inter_ti oow = Metadata__read_numeric(an_pack, TL_IS_9281);
		inter_ti requires_light = Metadata__read_numeric(an_pack, TL_IS_9282);
		inter_ti can_have_noun = Metadata__read_numeric(an_pack, TL_IS_9283);
		inter_ti can_have_second = Metadata__read_numeric(an_pack, TL_IS_9284);
		inter_ti noun_access = Metadata__read_numeric(an_pack, TL_IS_9285);
		inter_ti second_access = Metadata__read_numeric(an_pack, TL_IS_9286);
		inter_symbol *noun_kind = Metadata__required_symbol(an_pack, TL_IS_9287);
		inter_symbol *second_kind = Metadata__required_symbol(an_pack, TL_IS_9288);

		HTML__first_html_column(OUT, 0);
		
{
#line 47 "inter/index-module/Chapter 3/Alphabetic Element.w"
	if (oow) HTML__begin_span(OUT, TL_IS_9289);
	WRITE("%S", Metadata__optional_textual(an_pack, TL_IS_9290));
	if (oow) HTML__end_span(OUT);
	IndexUtilities__detail_link(OUT, "A", (int) id, TRUE);
	if (requires_light) { WRITE(" "); AlphabeticElement__note(OUT, TL_IS_9291, LD); }

}
#line 36 "inter/index-module/Chapter 3/Alphabetic Element.w"
;
		HTML__next_html_column(OUT, 0);
		
{
#line 54 "inter/index-module/Chapter 3/Alphabetic Element.w"
	if (can_have_noun == 0) {
		WRITE("&mdash;");
	} else {
		if (noun_access == REQUIRES_ACCESS) AlphabeticElement__note(OUT, TL_IS_9292, LD);
		if (noun_access == REQUIRES_POSSESSION) AlphabeticElement__note(OUT, TL_IS_9293, LD);
		WRITE("<b>");
		IndexUtilities__kind_name(OUT, InterPackage__container(noun_kind->definition), FALSE, FALSE);
		WRITE("</b>");
	}

}
#line 38 "inter/index-module/Chapter 3/Alphabetic Element.w"
;
		HTML__next_html_column(OUT, 0);
		
{
#line 65 "inter/index-module/Chapter 3/Alphabetic Element.w"
	if (can_have_second == 0) {
		WRITE("&mdash;");
	} else {
		if (second_access == REQUIRES_ACCESS) AlphabeticElement__note(OUT, TL_IS_9294, LD);
		if (second_access == REQUIRES_POSSESSION) AlphabeticElement__note(OUT, TL_IS_9295, LD);
		WRITE("<b>");
		IndexUtilities__kind_name(OUT, InterPackage__container(second_kind->definition), FALSE, FALSE);
		WRITE("</b>");
	}

}
#line 40 "inter/index-module/Chapter 3/Alphabetic Element.w"
;
		HTML__end_html_row(OUT);
	}
	HTML__end_html_table(OUT);
}

#line 76 "inter/index-module/Chapter 3/Alphabetic Element.w"
void AlphabeticElement__column(OUTPUT_STREAM, text_stream *key, localisation_dictionary *LD) {
	TEMPORARY_TEXT(full)
	WRITE_TO(full, "Index.Elements.A2.%S", key);
	Localisation__bold(OUT, LD, full);
	DISCARD_TEXT(full)
}

#line 84 "inter/index-module/Chapter 3/Alphabetic Element.w"
void AlphabeticElement__note(OUTPUT_STREAM, text_stream *key, localisation_dictionary *LD) {
	TEMPORARY_TEXT(full)
	WRITE_TO(full, "Index.Elements.A2.%S", key);
	Localisation__italic(OUT, LD, full);
	DISCARD_TEXT(full)
	WRITE(" ");
}

#line 96 "inter/index-module/Chapter 3/Alphabetic Element.w"
int AlphabeticElement__alphabetical_order(const void *ent1, const void *ent2) {
	ina_entry *E1 = (ina_entry *) ent1;
	ina_entry *E2 = (ina_entry *) ent2;
	if (E1 == E2) return 0;
	inter_tree_node *P1 = E1->node;
	inter_tree_node *P2 = E2->node;
	inter_package *an1_pack = PackageInstruction__at_this_head(P1);
	inter_package *an2_pack = PackageInstruction__at_this_head(P2);
	text_stream *an1_name = Metadata__optional_textual(an1_pack, TL_IS_9296);
	text_stream *an2_name = Metadata__optional_textual(an2_pack, TL_IS_9297);
	return Str__cmp(an1_name, an2_name);
}

#line 9 "inter/index-module/Chapter 3/Arithmetic Element.w"
void ArithmeticElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->kind_nodes, MakeSynopticModuleStage__module_order);
	InterNodeList__array_sort(inv->multiplication_rule_nodes, MakeSynopticModuleStage__module_order);
	HTML_TAG("hr");
	
{
#line 21 "inter/index-module/Chapter 3/Arithmetic Element.w"
	HTML_OPEN("p");
	HTML_TAG_WITH("a", "calculator");
	HTML__begin_plain_html_table(OUT);
	HTML__first_html_column(OUT, 0);
	HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/calc2.png");
	WRITE("&nbsp;");
	Localisation__roman(OUT, LD, TL_IS_9298);
	HTML__end_html_row(OUT);
	HTML__end_html_table(OUT);
	HTML_CLOSE("p");

}
#line 15 "inter/index-module/Chapter 3/Arithmetic Element.w"
;
	
{
#line 33 "inter/index-module/Chapter 3/Arithmetic Element.w"
	HTML_OPEN("p");
	HTML__begin_plain_html_table(OUT);

	HTML__first_html_column(OUT, 0);
	ArithmeticElement__column(OUT, TL_IS_9299, LD);
	HTML__next_html_column(OUT, 0);
	ArithmeticElement__column(OUT, TL_IS_9300, LD);
	HTML__next_html_column(OUT, 0);
	ArithmeticElement__column(OUT, TL_IS_9301, LD);
	HTML__next_html_column(OUT, 0);
	ArithmeticElement__column(OUT, TL_IS_9302, LD);
	HTML__end_html_row(OUT);

	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->kind_nodes)
		if (Str__len(Metadata__optional_textual(pack, TL_IS_9303)) > 0) {
			HTML__first_html_column(OUT, 0);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9304));
			HTML__next_html_column(OUT, 0);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9305));
			HTML__next_html_column(OUT, 0);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9306));
			HTML__next_html_column(OUT, 0);
			
{
#line 63 "inter/index-module/Chapter 3/Arithmetic Element.w"
	text_stream *dims = Metadata__optional_textual(pack, TL_IS_9307);
	if (Str__len(dims) > 0) {
		WRITE("%S", dims);
	} else {
		Localisation__italic(OUT, LD, TL_IS_9308);
	}

}
#line 56 "inter/index-module/Chapter 3/Arithmetic Element.w"
;
			HTML__end_html_row(OUT);
		}
	HTML__end_html_table(OUT);
	HTML_CLOSE("p");

}
#line 16 "inter/index-module/Chapter 3/Arithmetic Element.w"
;
	
{
#line 74 "inter/index-module/Chapter 3/Arithmetic Element.w"
	if (InterNodeList__array_len(inv->multiplication_rule_nodes) > 0) {
		HTML_OPEN("p");
		WRITE("This is how multiplication changes kinds:");
		HTML_CLOSE("p");
		HTML_OPEN("p");
		HTML__begin_plain_html_table(OUT);
		inter_package *pack;
		LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->multiplication_rule_nodes) {
			HTML__first_html_column(OUT, 0);
			IndexUtilities__link_package(OUT, pack);
			HTML__next_html_column(OUT, 0);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9309));
			HTML__begin_span(OUT, TL_IS_9310);
			WRITE(" x ");
			HTML__end_span(OUT);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9311));
			HTML__begin_span(OUT, TL_IS_9312);
			WRITE(" = ");
			HTML__end_span(OUT);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9313));
			WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
			HTML__next_html_column(OUT, 0);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9314));
			HTML__begin_span(OUT, TL_IS_9315);
			WRITE(" x ");
			HTML__end_span(OUT);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9316));
			HTML__begin_span(OUT, TL_IS_9317);
			WRITE(" = ");
			HTML__end_span(OUT);
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9318));
			HTML__end_html_row(OUT);
		}
		HTML__end_html_table(OUT);
		HTML_CLOSE("p");
	}

}
#line 17 "inter/index-module/Chapter 3/Arithmetic Element.w"
;
}

#line 112 "inter/index-module/Chapter 3/Arithmetic Element.w"
void ArithmeticElement__column(OUTPUT_STREAM, text_stream *key, localisation_dictionary *LD) {
	TEMPORARY_TEXT(full)
	WRITE_TO(full, "Index.Elements.Ar.%S", key);
	Localisation__bold(OUT, LD, full);
	WRITE(" ");
	DISCARD_TEXT(full)
}

#line 8 "inter/index-module/Chapter 3/Behaviour Element.w"
void BehaviourElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	inter_tree *I = Indexing__get_tree(session);
	tree_inventory *inv = Indexing__get_inventory(session);

	int num_naps = InterNodeList__array_len(inv->named_action_pattern_nodes);

	if (num_naps == 0) {
		HTML_OPEN("p");
		Localisation__roman(OUT, LD, TL_IS_9319);
		HTML_CLOSE("p");
	} else {
		InterNodeList__array_sort(inv->named_action_pattern_nodes, MakeSynopticModuleStage__module_order);
		inter_package *pack;
		LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->named_action_pattern_nodes) {
			text_stream *name = Metadata__optional_textual(pack, TL_IS_9320);
			HTML_OPEN("p"); WRITE("<b>%S</b>", name);
			IndexUtilities__link_package(OUT, pack);
			HTML_TAG("br");
			WRITE("&nbsp;&nbsp;");
			Localisation__italic(OUT, LD, TL_IS_9321);
			inter_tree_node *D = InterPackage__head(pack);
			LOOP_THROUGH_INTER_CHILDREN(C, D) {
				if (Inode__is(C, PACKAGE_IST)) {
					inter_package *entry = PackageInstruction__at_this_head(C);
					if (InterPackage__type(entry) ==
						LargeScale__package_type(I, TL_IS_9322)) {
						text_stream *text = Metadata__optional_textual(entry, TL_IS_9323);
						HTML_TAG("br");
						WRITE("&nbsp;&nbsp;&nbsp;&nbsp;%S", text);
						IndexUtilities__link_package(OUT, entry);
					}
				}
			}
			HTML_CLOSE("p");
		}
	}
}

#line 15 "inter/index-module/Chapter 3/Card Element.w"
void CardElement__render(OUTPUT_STREAM, index_session *session) {
	inter_tree *I = Indexing__get_tree(session);
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9324);

	HTML_OPEN("p");
	IndexUtilities__anchor(OUT, TL_IS_9325);
	HTML__begin_html_table_bg(OUT, NULL, FALSE, 0, 3, 3, 0, 0, TL_IS_9326);
	CardElement__Library_Card_entry(OUT, "Story title", pack, TL_IS_9327, TL_IS_9328);
	CardElement__Library_Card_entry(OUT, "Story author", pack, TL_IS_9329, TL_IS_9330);
	CardElement__Library_Card_entry(OUT, "Story headline", pack, TL_IS_9331, TL_IS_9332);
	CardElement__Library_Card_entry(OUT, "Story genre", pack, TL_IS_9333, TL_IS_9334);
	int E = (int) Metadata__read_optional_numeric(pack, TL_IS_9335);
	text_stream *series_name = Metadata__optional_textual(pack, TL_IS_9336);
	if (series_name) {
		TEMPORARY_TEXT(episode_text)
		WRITE_TO(episode_text, "%d of %S", E, series_name);
		CardElement__Library_Card_entry(OUT, "Episode", pack, NULL, episode_text);
		DISCARD_TEXT(episode_text)
	}
	CardElement__Library_Card_entry(OUT, "Release number", pack, TL_IS_9337, TL_IS_9338);
	text_stream *version_number = Metadata__optional_textual(pack, TL_IS_9339);
	if (version_number) {
		TEMPORARY_TEXT(version_text)
		WRITE_TO(version_text, "%S", version_number);
		if ((Str__includes_character(version_text, '.')) ||
			(Str__includes_character(version_text, '+')) ||
			(Str__includes_character(version_text, '-')))
			CardElement__Library_Card_entry(OUT, "Full version number", pack, NULL, version_text);
		DISCARD_TEXT(version_text)
	}
	if (Metadata__optional_textual(pack, TL_IS_9340))
		CardElement__Library_Card_entry(OUT, "Serial code", pack, TL_IS_9341, TL_IS_9342);
	CardElement__Library_Card_entry(OUT, "Story creation year", pack, TL_IS_9343, TL_IS_9344);
	CardElement__Library_Card_entry(OUT, "Language of play", pack, TL_IS_9345, TL_IS_9346);
	CardElement__Library_Card_entry(OUT, "IFID number", pack, TL_IS_9347, NULL);
	CardElement__Library_Card_entry(OUT, "Story description", pack, TL_IS_9348, TL_IS_9349);
	if (Metadata__optional_textual(pack, TL_IS_9350))
		CardElement__Library_Card_entry(OUT, "Licence", pack, TL_IS_9351, TL_IS_9352);
	if (Metadata__optional_textual(pack, TL_IS_9353))
		CardElement__Library_Card_entry(OUT, "Copyright", pack, TL_IS_9354, TL_IS_9355);
	if (Metadata__optional_textual(pack, TL_IS_9356))
		CardElement__Library_Card_entry(OUT, "Origin URL", pack, TL_IS_9357, TL_IS_9358);
	if (Metadata__optional_textual(pack, TL_IS_9359))
		CardElement__Library_Card_entry(OUT, "Rights history", pack, TL_IS_9360, TL_IS_9361);
	HTML__end_html_table(OUT);
	HTML_CLOSE("p");
}

#line 66 "inter/index-module/Chapter 3/Card Element.w"
void CardElement__Library_Card_entry(OUTPUT_STREAM, char *field, inter_package *pack,
	text_stream *key, text_stream *t) {
	HTML__first_html_column_nowrap(OUT, 0, NULL);
	if (Str__eq(key, TL_IS_9362)) {
		HTML__begin_span(OUT, TL_IS_9363);
	} else {
		HTML__begin_span(OUT, TL_IS_9364);
	}
	HTML__begin_span(OUT, TL_IS_9365);
	WRITE("%s", field);
	HTML__end_span(OUT);
	HTML__end_span(OUT);
	HTML__next_html_column(OUT, 0);
	if (Str__eq(key, TL_IS_9366)) {
		HTML__begin_span(OUT, TL_IS_9367);
	} else {
		HTML__begin_span(OUT, TL_IS_9368);
	}
	HTML__begin_span(OUT, TL_IS_9369);
	HTML_OPEN("b");
	CardElement__index_variable(OUT, pack, key, t);
	HTML_CLOSE("b");
	HTML__end_span(OUT);
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);
}

#line 96 "inter/index-module/Chapter 3/Card Element.w"
void CardElement__index_variable(OUTPUT_STREAM, inter_package *pack,
	text_stream *key, text_stream *t) {
	if (key) {
		if (Str__eq(key, TL_IS_9370)) {
			int R = (int) Metadata__read_optional_numeric(pack, key);
			if (R > 0) { WRITE("%d", R); return; }
		} else {
			text_stream *matter = Metadata__optional_textual(pack, key);
			if (matter) { WRITE("%S", matter); return; }
		}
	}
	WRITE("%S", t);
}

#line 9 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *D = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->kind_nodes, MakeSynopticModuleStage__module_order);
	InterNodeList__array_sort(inv->instance_nodes, MakeSynopticModuleStage__module_order);
	HTML__begin_wide_html_table(OUT);
	int pass = 1;
	
{
#line 87 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "class=\"tintedrow\"");
	HTML_OPEN_WITH("td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 16 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 61 "inter/index-module/Chapter 3/Chart Element.w"
	HTML__first_html_column_nowrap(OUT, 0, TL_IS_9374);
	WRITE("<b>");
	Localisation__roman(OUT, D, TL_IS_9375);
	WRITE("</b>");
	ChartElement__index_kind_col_head(OUT, TL_IS_9376, "default", D);
	ChartElement__index_kind_col_head(OUT, TL_IS_9377, "repeat", D);
	ChartElement__index_kind_col_head(OUT, TL_IS_9378, "props", D);
	ChartElement__index_kind_col_head(OUT, TL_IS_9379, "under", D);
	HTML__end_html_row(OUT);

}
#line 17 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 87 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "class=\"tintedrow\"");
	HTML_OPEN_WITH("td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 18 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 96 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "style=\"display:none\" id=\"default\"");
	HTML_OPEN_WITH("td", "colspan=\"5\"");
	Localisation__roman(OUT, D, TL_IS_9383);
	HTML_TAG("hr");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_OPEN_WITH("tr", "style=\"display:none\" id=\"repeat\"");
	HTML_OPEN_WITH("td", "colspan=\"5\"");
	Localisation__roman(OUT, D, TL_IS_9384);
	HTML_TAG("hr");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_OPEN_WITH("tr", "style=\"display:none\" id=\"props\"");
	HTML_OPEN_WITH("td", "colspan=\"5\"");
	Localisation__roman(OUT, D, TL_IS_9385);
	HTML_TAG("hr");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_OPEN_WITH("tr", "style=\"display:none\" id=\"under\"");
	HTML_OPEN_WITH("td", "colspan=\"5\"");
	Localisation__roman(OUT, D, TL_IS_9386);
	HTML_TAG("hr");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 19 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 38 "inter/index-module/Chapter 3/Chart Element.w"
	for (int priority = 1; priority <= LOWEST_INDEX_PRIORITY; priority++) {
		inter_package *pack;
		LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->kind_nodes)
			if ((Metadata__read_optional_numeric(pack, TL_IS_9371) == 0) &&
				(priority == (int) Metadata__read_optional_numeric(pack, TL_IS_9372))) {
				if ((priority == 8) || (Metadata__read_optional_numeric(pack, TL_IS_9373))) {
					
{
#line 125 "inter/index-module/Chapter 3/Chart Element.w"
	switch (pass) {
		case 1: {
			char *repeat = "cross", *props = "cross", *under = "cross";
			int shaded = FALSE;
			if (Metadata__read_optional_numeric(pack, TL_IS_9387)) shaded = TRUE;
			if (Metadata__read_optional_numeric(pack, TL_IS_9388)) repeat = "tick";
			if (Metadata__read_optional_numeric(pack, TL_IS_9389)) props = "tick";
			if (Metadata__read_optional_numeric(pack, TL_IS_9390)) under = "tick";
			if (priority == 8) { repeat = NULL; props = NULL; under = NULL; }
			ChartElement__begin_chart_row(OUT, session);
			ChartElement__index_kind_name_cell(OUT, shaded, i, pack);
			ChartElement__end_chart_row(OUT, shaded, pack, repeat, props, under);
			break;
		}
		case 2: {
			
{
#line 154 "inter/index-module/Chapter 3/Chart Element.w"
	HTML__open_indented_p(OUT, 1, "halftight");
	IndexUtilities__anchor_numbered(OUT, i); 
	WRITE("<b>"); IndexUtilities__kind_name(OUT, pack, FALSE, TRUE); WRITE("</b>");
	WRITE(" (");
	Localisation__italic(OUT, D, TL_IS_9393);
	WRITE(" ");
	IndexUtilities__kind_name(OUT, pack, TRUE, FALSE); WRITE(")");
	IndexUtilities__link_to_documentation(OUT, pack);
	HTML_CLOSE("p");
	text_stream *variance =  Metadata__optional_textual(pack, TL_IS_9394);
	if (Str__len(variance) > 0) {
		HTML__open_indented_p(OUT, 1, "tight");
		WRITE("<i>%S&nbsp;", variance);
		HTML_OPEN_WITH("a", "href=#contra");
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/shelp.png");
		HTML_CLOSE("a");
		WRITE("</i>");
		HTML_CLOSE("p");
	}

}
#line 140 "inter/index-module/Chapter 3/Chart Element.w"
;
			HTML__open_indented_p(OUT, 1, "tight");
			
{
#line 182 "inter/index-module/Chapter 3/Chart Element.w"
	int f = FALSE;
	WRITE("<i>Matches:</i> ");
	inter_package *conf_pack;
	LOOP_THROUGH_SUBPACKAGES(conf_pack, pack, TL_IS_9396) {
		inter_symbol *xref = Metadata__optional_symbol(conf_pack, TL_IS_9397);
		inter_package *other = InterPackage__container(xref->definition);
		if (f) WRITE(", ");
		IndexUtilities__kind_name(OUT, other, FALSE, TRUE);
		f = TRUE;
	}
	HTML_TAG("br");

}
#line 142 "inter/index-module/Chapter 3/Chart Element.w"
;
			
{
#line 200 "inter/index-module/Chapter 3/Chart Element.w"
	ChartElement__index_inferences(OUT, pack, FALSE);

}
#line 143 "inter/index-module/Chapter 3/Chart Element.w"
;
			
{
#line 175 "inter/index-module/Chapter 3/Chart Element.w"
	text_stream *notation = Metadata__optional_textual(pack, TL_IS_9395);
	if (Str__len(notation) > 0) {
		WRITE("%S", notation);
		HTML_TAG("br");
	}

}
#line 144 "inter/index-module/Chapter 3/Chart Element.w"
;
			
{
#line 195 "inter/index-module/Chapter 3/Chart Element.w"
	if (Str__ne(Metadata__required_textual(pack, TL_IS_9398), TL_IS_9399))
		if (Metadata__read_optional_numeric(pack, TL_IS_9400) > 0)
			ChartElement__index_instances(OUT, inv, pack, 1, session);

}
#line 145 "inter/index-module/Chapter 3/Chart Element.w"
;
			HTML_CLOSE("p");
			break;
		}
	}
	if (Str__eq(Metadata__required_textual(pack, TL_IS_9391), TL_IS_9392))
		ChartElement__index_subkinds(OUT, inv, pack, 2, pass, session);

}
#line 44 "inter/index-module/Chapter 3/Chart Element.w"
;
				}
			}
		if ((priority == 1) || (priority == 6) || (priority == 7)) {
			if (pass == 1) {
				
{
#line 87 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "class=\"tintedrow\"");
	HTML_OPEN_WITH("td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 49 "inter/index-module/Chapter 3/Chart Element.w"
;
				if (priority == 7) {
					
{
#line 74 "inter/index-module/Chapter 3/Chart Element.w"
	HTML__first_html_column_nowrap(OUT, 0, TL_IS_9380);
	WRITE("<b>");
	Localisation__roman(OUT, D, TL_IS_9381);
	WRITE("</b>");
	ChartElement__index_kind_col_head(OUT, TL_IS_9382, "default", D);
	ChartElement__index_kind_col_head(OUT, NULL, NULL, D);
	ChartElement__index_kind_col_head(OUT, NULL, NULL, D);
	ChartElement__index_kind_col_head(OUT, NULL, NULL, D);
	HTML__end_html_row(OUT);

}
#line 51 "inter/index-module/Chapter 3/Chart Element.w"
;
					
{
#line 87 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "class=\"tintedrow\"");
	HTML_OPEN_WITH("td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 52 "inter/index-module/Chapter 3/Chart Element.w"
;
				}
			} else HTML_TAG("hr");
		}
	}

}
#line 20 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 87 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "class=\"tintedrow\"");
	HTML_OPEN_WITH("td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 21 "inter/index-module/Chapter 3/Chart Element.w"
;
	HTML__end_html_table(OUT);
	pass = 2;
	
{
#line 38 "inter/index-module/Chapter 3/Chart Element.w"
	for (int priority = 1; priority <= LOWEST_INDEX_PRIORITY; priority++) {
		inter_package *pack;
		LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->kind_nodes)
			if ((Metadata__read_optional_numeric(pack, TL_IS_9371) == 0) &&
				(priority == (int) Metadata__read_optional_numeric(pack, TL_IS_9372))) {
				if ((priority == 8) || (Metadata__read_optional_numeric(pack, TL_IS_9373))) {
					
{
#line 125 "inter/index-module/Chapter 3/Chart Element.w"
	switch (pass) {
		case 1: {
			char *repeat = "cross", *props = "cross", *under = "cross";
			int shaded = FALSE;
			if (Metadata__read_optional_numeric(pack, TL_IS_9387)) shaded = TRUE;
			if (Metadata__read_optional_numeric(pack, TL_IS_9388)) repeat = "tick";
			if (Metadata__read_optional_numeric(pack, TL_IS_9389)) props = "tick";
			if (Metadata__read_optional_numeric(pack, TL_IS_9390)) under = "tick";
			if (priority == 8) { repeat = NULL; props = NULL; under = NULL; }
			ChartElement__begin_chart_row(OUT, session);
			ChartElement__index_kind_name_cell(OUT, shaded, i, pack);
			ChartElement__end_chart_row(OUT, shaded, pack, repeat, props, under);
			break;
		}
		case 2: {
			
{
#line 154 "inter/index-module/Chapter 3/Chart Element.w"
	HTML__open_indented_p(OUT, 1, "halftight");
	IndexUtilities__anchor_numbered(OUT, i); 
	WRITE("<b>"); IndexUtilities__kind_name(OUT, pack, FALSE, TRUE); WRITE("</b>");
	WRITE(" (");
	Localisation__italic(OUT, D, TL_IS_9393);
	WRITE(" ");
	IndexUtilities__kind_name(OUT, pack, TRUE, FALSE); WRITE(")");
	IndexUtilities__link_to_documentation(OUT, pack);
	HTML_CLOSE("p");
	text_stream *variance =  Metadata__optional_textual(pack, TL_IS_9394);
	if (Str__len(variance) > 0) {
		HTML__open_indented_p(OUT, 1, "tight");
		WRITE("<i>%S&nbsp;", variance);
		HTML_OPEN_WITH("a", "href=#contra");
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/shelp.png");
		HTML_CLOSE("a");
		WRITE("</i>");
		HTML_CLOSE("p");
	}

}
#line 140 "inter/index-module/Chapter 3/Chart Element.w"
;
			HTML__open_indented_p(OUT, 1, "tight");
			
{
#line 182 "inter/index-module/Chapter 3/Chart Element.w"
	int f = FALSE;
	WRITE("<i>Matches:</i> ");
	inter_package *conf_pack;
	LOOP_THROUGH_SUBPACKAGES(conf_pack, pack, TL_IS_9396) {
		inter_symbol *xref = Metadata__optional_symbol(conf_pack, TL_IS_9397);
		inter_package *other = InterPackage__container(xref->definition);
		if (f) WRITE(", ");
		IndexUtilities__kind_name(OUT, other, FALSE, TRUE);
		f = TRUE;
	}
	HTML_TAG("br");

}
#line 142 "inter/index-module/Chapter 3/Chart Element.w"
;
			
{
#line 200 "inter/index-module/Chapter 3/Chart Element.w"
	ChartElement__index_inferences(OUT, pack, FALSE);

}
#line 143 "inter/index-module/Chapter 3/Chart Element.w"
;
			
{
#line 175 "inter/index-module/Chapter 3/Chart Element.w"
	text_stream *notation = Metadata__optional_textual(pack, TL_IS_9395);
	if (Str__len(notation) > 0) {
		WRITE("%S", notation);
		HTML_TAG("br");
	}

}
#line 144 "inter/index-module/Chapter 3/Chart Element.w"
;
			
{
#line 195 "inter/index-module/Chapter 3/Chart Element.w"
	if (Str__ne(Metadata__required_textual(pack, TL_IS_9398), TL_IS_9399))
		if (Metadata__read_optional_numeric(pack, TL_IS_9400) > 0)
			ChartElement__index_instances(OUT, inv, pack, 1, session);

}
#line 145 "inter/index-module/Chapter 3/Chart Element.w"
;
			HTML_CLOSE("p");
			break;
		}
	}
	if (Str__eq(Metadata__required_textual(pack, TL_IS_9391), TL_IS_9392))
		ChartElement__index_subkinds(OUT, inv, pack, 2, pass, session);

}
#line 44 "inter/index-module/Chapter 3/Chart Element.w"
;
				}
			}
		if ((priority == 1) || (priority == 6) || (priority == 7)) {
			if (pass == 1) {
				
{
#line 87 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "class=\"tintedrow\"");
	HTML_OPEN_WITH("td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 49 "inter/index-module/Chapter 3/Chart Element.w"
;
				if (priority == 7) {
					
{
#line 74 "inter/index-module/Chapter 3/Chart Element.w"
	HTML__first_html_column_nowrap(OUT, 0, TL_IS_9380);
	WRITE("<b>");
	Localisation__roman(OUT, D, TL_IS_9381);
	WRITE("</b>");
	ChartElement__index_kind_col_head(OUT, TL_IS_9382, "default", D);
	ChartElement__index_kind_col_head(OUT, NULL, NULL, D);
	ChartElement__index_kind_col_head(OUT, NULL, NULL, D);
	ChartElement__index_kind_col_head(OUT, NULL, NULL, D);
	HTML__end_html_row(OUT);

}
#line 51 "inter/index-module/Chapter 3/Chart Element.w"
;
					
{
#line 87 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN_WITH("tr", "class=\"tintedrow\"");
	HTML_OPEN_WITH("td", "height=\"1\" colspan=\"5\" cellpadding=\"0\"");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");

}
#line 52 "inter/index-module/Chapter 3/Chart Element.w"
;
				}
			} else HTML_TAG("hr");
		}
	}

}
#line 24 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 203 "inter/index-module/Chapter 3/Chart Element.w"
	HTML_OPEN("p");
	HTML_TAG_WITH("a", "name=contra");
	HTML__begin_span(OUT, TL_IS_9401);
	Localisation__roman(OUT, D, TL_IS_9402);
	HTML__end_span(OUT);
	HTML_CLOSE("p");

}
#line 25 "inter/index-module/Chapter 3/Chart Element.w"
;
}

#line 215 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__index_kind_col_head(OUTPUT_STREAM, text_stream *key, char *anchor,
	localisation_dictionary *D) {
	HTML__next_html_column_nowrap(OUT, 0);
	WRITE("<i>");
	if (Str__len(key) > 0) Localisation__roman(OUT, D, key);
	WRITE("</i>&nbsp;");
	if (anchor) {
		HTML_OPEN_WITH("a", "href=\"#\" onClick=\"showBasic('%s');\"", anchor);
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/shelp.png");
		HTML_CLOSE("a");
	}
}

#line 232 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__begin_chart_row(OUTPUT_STREAM, index_session *session) {
	text_stream *col = TL_IS_9403;
	if (IndexUtilities__stripe(session) == FALSE) col = TL_IS_9404;
	HTML__first_html_column_nowrap(OUT, 0, col);
}

#line 243 "inter/index-module/Chapter 3/Chart Element.w"
int ChartElement__index_kind_name_cell(OUTPUT_STREAM, int shaded, int posn,
	inter_package *pack) {
	if (shaded) HTML__begin_span(OUT, TL_IS_9405);
	IndexUtilities__kind_name(OUT, pack, FALSE, TRUE);
	if (Metadata__read_optional_numeric(pack, TL_IS_9406)) {
		WRITE("&nbsp;");
		HTML_OPEN_WITH("a", "href=\"Kinds.html?segment2\"");
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/calc1.png");
		HTML_CLOSE("a");
	}
	IndexUtilities__link_to_documentation(OUT, pack);
	int i = (int) Metadata__read_optional_numeric(pack, TL_IS_9407);
	if (i >= 1) WRITE(" [%d]", i);
	IndexUtilities__below_link_numbered(OUT, posn);
	if (shaded) HTML__end_span(OUT);
	return shaded;
}

#line 265 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__end_chart_row(OUTPUT_STREAM, int shaded, inter_package *pack,
	char *tick1, char *tick2, char *tick3) {
	if (tick1) HTML__next_html_column(OUT, 0);
	else HTML__next_html_column_spanning(OUT, 0, 4);
	if (shaded) HTML__begin_span(OUT, TL_IS_9408);
	WRITE("%S", Metadata__optional_textual(pack, TL_IS_9409));
	if (shaded) HTML__end_span(OUT);
	if (tick1) {
		HTML__next_html_column_centred(OUT, 0);
		if (tick1)
			HTML_TAG_WITH("img",
				"border=0 alt=\"%s\" src=inform:/doc_images/%s%s.png",
				tick1, shaded?"grey":"", tick1);
		HTML__next_html_column_centred(OUT, 0);
		if (tick2)
			HTML_TAG_WITH("img",
				"border=0 alt=\"%s\" src=inform:/doc_images/%s%s.png",
				tick2, shaded?"grey":"", tick2);
		HTML__next_html_column_centred(OUT, 0);
		if (tick3)
			HTML_TAG_WITH("img",
				"border=0 alt=\"%s\" src=inform:/doc_images/%s%s.png",
				tick3, shaded?"grey":"", tick3);
	}
	HTML__end_html_row(OUT);
}

#line 298 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__index_subkinds(OUTPUT_STREAM, tree_inventory *inv, inter_package *pack,
	int depth, int pass, index_session *session) {
	inter_package *subkind_pack;
	LOOP_OVER_INVENTORY_PACKAGES(subkind_pack, i, inv->kind_nodes)
		if (Metadata__read_optional_numeric(subkind_pack, TL_IS_9410)) {
			inter_symbol *super_weak = Metadata__optional_symbol(subkind_pack, TL_IS_9411);
			if ((super_weak) && (InterPackage__container(super_weak->definition) == pack))
				ChartElement__index_object_kind(OUT, inv, subkind_pack, depth, pass, session);
		}
}

#line 309 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__index_object_kind(OUTPUT_STREAM, tree_inventory *inv,
	inter_package *pack, int depth, int pass, index_session *session) {
	localisation_dictionary *D = Indexing__get_localisation(session);
	if (depth == MAX_OBJECT_INDEX_DEPTH) internal_error("MAX_OBJECT_INDEX_DEPTH exceeded");
	inter_symbol *class_s = Metadata__optional_symbol(pack, TL_IS_9412);
	if (class_s == NULL) internal_error("no class for object kind");
	text_stream *anchor = InterSymbol__identifier(class_s);
	int shaded = FALSE;
	
{
#line 326 "inter/index-module/Chapter 3/Chart Element.w"
	if (pass == 1) ChartElement__begin_chart_row(OUT, session);
	if (pass == 2) {
		HTML__open_indented_p(OUT, depth, "halftight");
		IndexUtilities__anchor(OUT, anchor);
	}

}
#line 317 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 337 "inter/index-module/Chapter 3/Chart Element.w"
	if (pass == 1) {
		int c = (int) Metadata__read_optional_numeric(pack, TL_IS_9413);
		if ((c == 0) && (pass == 1)) shaded = TRUE;
		if (shaded) HTML__begin_span(OUT, TL_IS_9414);
		
{
#line 349 "inter/index-module/Chapter 3/Chart Element.w"
	if (pass == 2) WRITE("<b>");
	IndexUtilities__kind_name(OUT, pack, FALSE, FALSE);
	if (pass == 2) WRITE("</b>");
	if (pass == 2) {
		WRITE(" (");
		Localisation__italic(OUT, D, TL_IS_9415);
		WRITE(" ");
		IndexUtilities__kind_name(OUT, pack, TRUE, FALSE);
		WRITE(")");
	}

}
#line 341 "inter/index-module/Chapter 3/Chart Element.w"
;
		if (shaded) HTML__end_span(OUT);
		if ((pass == 1) && (c > 0)) WRITE(" [%d]", c);
	} else {
		
{
#line 349 "inter/index-module/Chapter 3/Chart Element.w"
	if (pass == 2) WRITE("<b>");
	IndexUtilities__kind_name(OUT, pack, FALSE, FALSE);
	if (pass == 2) WRITE("</b>");
	if (pass == 2) {
		WRITE(" (");
		Localisation__italic(OUT, D, TL_IS_9415);
		WRITE(" ");
		IndexUtilities__kind_name(OUT, pack, TRUE, FALSE);
		WRITE(")");
	}

}
#line 345 "inter/index-module/Chapter 3/Chart Element.w"
;
	}

}
#line 318 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 361 "inter/index-module/Chapter 3/Chart Element.w"
	IndexUtilities__link_package(OUT, pack);
	IndexUtilities__link_to_documentation(OUT, pack);
	if (pass == 1) IndexUtilities__below_link(OUT, anchor);

}
#line 319 "inter/index-module/Chapter 3/Chart Element.w"
;
	
{
#line 333 "inter/index-module/Chapter 3/Chart Element.w"
	if (pass == 1) ChartElement__end_chart_row(OUT, shaded, pack, "tick", "tick", "tick");
	if (pass == 2) HTML_CLOSE("p");

}
#line 320 "inter/index-module/Chapter 3/Chart Element.w"
;
	if (pass == 2) 
{
#line 366 "inter/index-module/Chapter 3/Chart Element.w"
	HTML__open_indented_p(OUT, depth, "tight");
	ChartElement__index_inferences(OUT, pack, TRUE);
	HTML_CLOSE("p");
	ChartElement__index_instances(OUT, inv, pack, depth, session);

}
#line 321 "inter/index-module/Chapter 3/Chart Element.w"
;
	ChartElement__index_subkinds(OUT, inv, pack, depth+1, pass, session);
}

#line 372 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__index_instances(OUTPUT_STREAM, tree_inventory *inv, inter_package *pack,
	int depth, index_session *session) {
	HTML__open_indented_p(OUT, depth, "tight");
	int c = (int) Metadata__read_optional_numeric(pack, TL_IS_9416);
	if (c >= 10) {
		int xtra = IndexUtilities__extra_ID(session);
		IndexUtilities__extra_link(OUT, xtra);
		HTML__begin_span(OUT, TL_IS_9417);
		WRITE("%d ", c);
		IndexUtilities__kind_name(OUT, pack, TRUE, FALSE);
		HTML__end_span(OUT);
		HTML_CLOSE("p");
		IndexUtilities__extra_div_open(OUT, xtra, depth+1, TL_IS_9418);
		
{
#line 394 "inter/index-module/Chapter 3/Chart Element.w"
	int c = 0;
	inter_package *I_pack;
	LOOP_OVER_INVENTORY_PACKAGES(I_pack, i, inv->instance_nodes) {
		inter_symbol *strong_kind_ID = Metadata__optional_symbol(I_pack, TL_IS_9420);
		if ((strong_kind_ID) && (InterPackage__container(strong_kind_ID->definition) == pack)) {
			if (c > 0) WRITE(", "); c++;
			HTML__begin_span(OUT, TL_IS_9421);
			WRITE("%S", Metadata__optional_textual(I_pack, TL_IS_9422));
			HTML__end_span(OUT);
			IndexUtilities__link_package(OUT, I_pack);
		}
	}

}
#line 385 "inter/index-module/Chapter 3/Chart Element.w"
;
		IndexUtilities__extra_div_close(OUT, TL_IS_9419);
	} else {
		
{
#line 394 "inter/index-module/Chapter 3/Chart Element.w"
	int c = 0;
	inter_package *I_pack;
	LOOP_OVER_INVENTORY_PACKAGES(I_pack, i, inv->instance_nodes) {
		inter_symbol *strong_kind_ID = Metadata__optional_symbol(I_pack, TL_IS_9420);
		if ((strong_kind_ID) && (InterPackage__container(strong_kind_ID->definition) == pack)) {
			if (c > 0) WRITE(", "); c++;
			HTML__begin_span(OUT, TL_IS_9421);
			WRITE("%S", Metadata__optional_textual(I_pack, TL_IS_9422));
			HTML__end_span(OUT);
			IndexUtilities__link_package(OUT, I_pack);
		}
	}

}
#line 388 "inter/index-module/Chapter 3/Chart Element.w"
;
		HTML_CLOSE("p");
	}
}

#line 410 "inter/index-module/Chapter 3/Chart Element.w"
void ChartElement__index_inferences(OUTPUT_STREAM, inter_package *pack, int brief) {
	text_stream *explanation = Metadata__optional_textual(pack, TL_IS_9423);
	if (Str__len(explanation) > 0) {
		WRITE("%S", explanation);
		HTML_TAG("br");
	}
	text_stream *material = NULL;
	if (brief) material = Metadata__optional_textual(pack, TL_IS_9424);
	else material = Metadata__optional_textual(pack, TL_IS_9425);
	WRITE("%S", material);
}

#line 6 "inter/index-module/Chapter 3/Commands Element.w"
void CommandsElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	inter_tree *I = Indexing__get_tree(session);

	linked_list *entries = NEW_LINKED_LIST(command_index_entry);
	
{
#line 26 "inter/index-module/Chapter 3/Commands Element.w"
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9426);
	inter_package *entry;
	LOOP_THROUGH_SUBPACKAGES(entry, pack, TL_IS_9427)
		if ((Metadata__read_optional_numeric(entry, TL_IS_9428)) &&
			(InterTree__no_subpackages(entry, TL_IS_9429) > 0))
			
{
#line 35 "inter/index-module/Chapter 3/Commands Element.w"
	text_stream *main_command = Metadata__optional_textual(entry, TL_IS_9430);
	if (Str__len(main_command) == 0) main_command = TL_IS_9431;
	CommandsElement__make_entry(main_command, entry, NORMAL_COMMAND, entries);
	inter_package *alias;
	LOOP_THROUGH_SUBPACKAGES(alias, entry, TL_IS_9432) {
		text_stream *alias_command = Metadata__required_textual(alias, TL_IS_9433);
		CommandsElement__make_entry(alias_command, entry, ALIAS_COMMAND, entries);
	}

}
#line 31 "inter/index-module/Chapter 3/Commands Element.w"
;
	CommandsElement__make_direction_entry(entries);

}
#line 11 "inter/index-module/Chapter 3/Commands Element.w"
;
	linked_list *sorted = CommandsElement__sort(entries);

	inchar32_t head_letter = 0;
	command_index_entry *cie;
	LOOP_OVER_LINKED_LIST(cie, command_index_entry, sorted) {
		if (Str__get_first_char(cie->command_headword) != head_letter) {
			if (head_letter) HTML_TAG("br");
			head_letter = Str__get_first_char(cie->command_headword);
		}
		
{
#line 119 "inter/index-module/Chapter 3/Commands Element.w"
	inter_package *cg_pack = cie->cg_indexed;
	switch (cie->nature) {
		case NORMAL_COMMAND:
			CommandsElement__index_normal(OUT, I, cg_pack, cie->command_headword, LD);
			break;
		case ALIAS_COMMAND:
			CommandsElement__index_alias(OUT, I, cg_pack, cie->command_headword, LD);
			break;
		case OUT_OF_WORLD_COMMAND:
			HTML__begin_span(OUT, TL_IS_9435);
			WRITE("&quot;%S&quot;, ", cie->command_headword);
			Localisation__italic(OUT, LD, TL_IS_9436);
			HTML__end_span(OUT);
			HTML_TAG("br");
			break;
		case TESTING_COMMAND:
			HTML__begin_span(OUT, TL_IS_9437);
			WRITE("&quot;%S&quot;, ", cie->command_headword);
			Localisation__italic(OUT, LD, TL_IS_9438);
			HTML__end_span(OUT);
			HTML_TAG("br");
			break;
		case BARE_DIRECTION_COMMAND:
			WRITE("&quot;[direction]&quot; - ");
			Localisation__italic(OUT, LD, TL_IS_9439);
			HTML_TAG("br");
			break;
	}

}
#line 21 "inter/index-module/Chapter 3/Commands Element.w"
;
	}
}

#line 62 "inter/index-module/Chapter 3/Commands Element.w"
command_index_entry *sorted_command_index = NULL; 

#line 65 "inter/index-module/Chapter 3/Commands Element.w"
void CommandsElement__make_test_entry(text_stream *t, linked_list *entries) {
	command_index_entry *cie;
	cie = CREATE(command_index_entry);
	cie->command_headword = Str__duplicate(t);
	cie->nature = TESTING_COMMAND;
	cie->cg_indexed = NULL;
	cie->next_alphabetically = NULL;
	ADD_TO_LINKED_LIST(cie, command_index_entry, entries);
}

#line 75 "inter/index-module/Chapter 3/Commands Element.w"
void CommandsElement__make_entry(text_stream *headword, inter_package *cg_pack,
	int nature, linked_list *entries) {
	command_index_entry *cie = CREATE(command_index_entry);
	cie->command_headword = Str__duplicate(headword);
	cie->nature = nature;
	cie->cg_indexed = cg_pack;
	cie->next_alphabetically = NULL;
	ADD_TO_LINKED_LIST(cie, command_index_entry, entries);
}

#line 85 "inter/index-module/Chapter 3/Commands Element.w"
void CommandsElement__make_direction_entry(linked_list *entries) {
	command_index_entry *cie = CREATE(command_index_entry);
	cie->command_headword = TL_IS_9434;
	cie->nature = BARE_DIRECTION_COMMAND;
	cie->cg_indexed = NULL;
	cie->next_alphabetically = NULL;
	ADD_TO_LINKED_LIST(cie, command_index_entry, entries);
}

#line 95 "inter/index-module/Chapter 3/Commands Element.w"
linked_list *CommandsElement__sort(linked_list *entries) {
	command_index_entry *cie, *list_start = NULL;
	LOOP_OVER_LINKED_LIST(cie, command_index_entry, entries) {
		if (list_start == NULL) { list_start = cie; continue; }
		command_index_entry *cie2 = list_start, *last_cie2 = NULL;
		while (cie2 && (Str__cmp(cie->command_headword, cie2->command_headword) > 0)) {
			last_cie2 = cie2;
			cie2 = cie2->next_alphabetically;
		}
		if (last_cie2 == NULL) {
			cie->next_alphabetically = list_start; list_start = cie;
		} else {
			last_cie2->next_alphabetically = cie; cie->next_alphabetically = cie2;
		}
	}
	linked_list *sorted = NEW_LINKED_LIST(command_index_entry);
	for (command_index_entry *cie = list_start; cie; cie = cie->next_alphabetically)
		ADD_TO_LINKED_LIST(cie, command_index_entry, sorted);
	return sorted;
}

#line 151 "inter/index-module/Chapter 3/Commands Element.w"
void CommandsElement__index_normal(OUTPUT_STREAM, inter_tree *I, inter_package *cg_pack,
	text_stream *headword, localisation_dictionary *LD) {
	inter_package *entry;
	LOOP_THROUGH_SUBPACKAGES(entry, cg_pack, TL_IS_9440)
		CommandsElement__index_grammar_line(OUT, entry, headword, LD);
}

#line 158 "inter/index-module/Chapter 3/Commands Element.w"
void CommandsElement__index_alias(OUTPUT_STREAM, inter_tree *I, inter_package *cg_pack,
	text_stream *headword, localisation_dictionary *LD) {
	WRITE("&quot;%S&quot;, ", headword);
	Localisation__italic(OUT, LD, TL_IS_9441);
	WRITE(" &quot;%S&quot;", Metadata__required_textual(cg_pack, TL_IS_9442));
	IndexUtilities__link_package(OUT, cg_pack);
	HTML_TAG("br");
}

#line 167 "inter/index-module/Chapter 3/Commands Element.w"
void CommandsElement__index_grammar_line(OUTPUT_STREAM, inter_package *cgl,
	text_stream *headword, localisation_dictionary *LD) {
	inter_symbol *an_s = Metadata__optional_symbol(cgl, TL_IS_9443);
	if (an_s == NULL) return;
	inter_package *an = InterPackage__container(an_s->definition);
	int oow = (int) Metadata__read_optional_numeric(an, TL_IS_9444);
	if (Str__len(headword) > 0) IndexUtilities__anchor(OUT, headword);
	if (oow) HTML__begin_span(OUT, TL_IS_9445);
	WRITE("&quot;");
	TokensElement__verb_definition(OUT, Metadata__optional_textual(cgl, TL_IS_9446),
		headword, EMPTY_WORDING);
	WRITE("&quot;");
	IndexUtilities__link_package(OUT, cgl);

	WRITE(" - <i>%S</i>", Metadata__required_textual(an, TL_IS_9447));
	IndexUtilities__detail_link(OUT, "A",
		(int) Metadata__read_numeric(an, TL_IS_9448), TRUE);
	if (Metadata__read_optional_numeric(cgl, TL_IS_9449)) {
		WRITE(" ");
		Localisation__italic(OUT, LD, TL_IS_9450);
	}
	if (oow) HTML__end_span(OUT);
	HTML_TAG("br");
}

#line 8 "inter/index-module/Chapter 3/Contents Element.w"
void ContentsElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	inter_tree *I = Indexing__get_tree(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->extension_nodes, MakeSynopticModuleStage__category_order);
	InterNodeList__array_sort(inv->heading_nodes, MakeSynopticModuleStage__module_order);

	
{
#line 21 "inter/index-module/Chapter 3/Contents Element.w"
	HTML_OPEN("p");
	WRITE("<b>");
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9451);
	text_stream *title = Metadata__optional_textual(pack, TL_IS_9452);
	text_stream *author = Metadata__optional_textual(pack, TL_IS_9453);
	if (Str__len(title) > 0) {
		if (Str__len(author) > 0)
			Localisation__roman_tt(OUT, LD, TL_IS_9454, title, author);
		else
			Localisation__roman_t(OUT, LD, TL_IS_9455, title);
	}
	WRITE("</b>");
	HTML_CLOSE("p");

}
#line 15 "inter/index-module/Chapter 3/Contents Element.w"
;
	
{
#line 36 "inter/index-module/Chapter 3/Contents Element.w"
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9456);
	HTML_CLOSE("p");
	int min_positive_level = 10, entries_written = 0;
	inter_package *heading_pack;
	LOOP_OVER_INVENTORY_PACKAGES(heading_pack, i, inv->heading_nodes)
		if (Metadata__read_numeric(heading_pack, TL_IS_9457)) {
			int L = (int) Metadata__read_numeric(heading_pack, TL_IS_9458);
			if ((L > 0) && (L < min_positive_level)) min_positive_level = L;
		}
	LOOP_OVER_INVENTORY_PACKAGES(heading_pack, i, inv->heading_nodes)
		if (Metadata__read_numeric(heading_pack, TL_IS_9459)) {
			
{
#line 62 "inter/index-module/Chapter 3/Contents Element.w"
	int L = (int) Metadata__read_numeric(heading_pack, TL_IS_9461);
	
	HTML_OPEN_WITH("ul", "class=\"leaders\""); WRITE("\n");
	int ind_used = (int) Metadata__read_numeric(heading_pack, TL_IS_9462);
	if (L == 0) ind_used = 1;
	HTML_OPEN_WITH("li", "class=\"leaded indent%d\"", ind_used);
	HTML__begin_span(OUT, NULL);
	WRITE("%S", Metadata__required_textual(heading_pack, TL_IS_9463));
	HTML__end_span(OUT);
	HTML__begin_span(OUT, NULL);
	if (L > min_positive_level) HTML__begin_span(OUT, TL_IS_9464);
	ContentsElement__word_count(OUT, heading_pack, LD);
	if (L > min_positive_level) HTML__end_span(OUT);
	
	IndexUtilities__link_package(OUT, heading_pack);
	HTML__end_span(OUT);
	HTML_CLOSE("li");
	HTML_CLOSE("ul");
	WRITE("\n");
	text_stream *summary = Metadata__optional_textual(heading_pack, TL_IS_9465);
	if (Str__len(summary) > 0) {
		HTML__open_indented_p(OUT, ind_used+1, "hanging");
		HTML__begin_span(OUT, TL_IS_9466);
		WRITE("<i>%S</i>", summary);
		HTML__end_span(OUT);
		HTML_CLOSE("p");
	}

}
#line 48 "inter/index-module/Chapter 3/Contents Element.w"
;
			entries_written++;
		}

	if (entries_written == 0) {
		HTML_OPEN("p");
		WRITE("(");
		Localisation__roman(OUT, LD, TL_IS_9460);
		WRITE(")");
		HTML_CLOSE("p");
		WRITE("\n");
	}

}
#line 16 "inter/index-module/Chapter 3/Contents Element.w"
;
	
{
#line 91 "inter/index-module/Chapter 3/Contents Element.w"
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9467);
	HTML_CLOSE("p");
	ContentsElement__index_extensions_included_by(OUT, inv, NULL, FALSE, LD);
	inter_package *ext_pack;
	LOOP_OVER_INVENTORY_PACKAGES(ext_pack, i, inv->extension_nodes) {
		inter_symbol *by_id =
			Metadata__optional_symbol(ext_pack, TL_IS_9468);
		if (by_id) ContentsElement__index_extensions_included_by(OUT, inv, by_id,
			NOT_APPLICABLE, LD);
	}
	ContentsElement__index_extensions_included_by(OUT, inv, NULL, TRUE, LD);

}
#line 17 "inter/index-module/Chapter 3/Contents Element.w"
;
}

#line 107 "inter/index-module/Chapter 3/Contents Element.w"
void ContentsElement__index_extensions_included_by(OUTPUT_STREAM, tree_inventory *inv,
	inter_symbol *owner_id, int auto_included, localisation_dictionary *LD) {
	int show_head = TRUE;
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->extension_nodes) {
		inter_symbol *by_id = Metadata__optional_symbol(pack, TL_IS_9469);
		if (by_id == owner_id) {
			if ((auto_included != NOT_APPLICABLE) &&
				((int) Metadata__read_optional_numeric(pack, TL_IS_9470) != auto_included))
				continue;
			if (show_head) {
				HTML__open_indented_p(OUT, 2, "hanging");
				HTML__begin_span(OUT, TL_IS_9471);
				if (auto_included == TRUE)
					Localisation__roman(OUT, LD, TL_IS_9472);
				else if (auto_included == FALSE)
					Localisation__roman(OUT, LD, TL_IS_9473);
				else {
					inter_package *owner_pack = InterPackage__container(owner_id->definition);
					Localisation__roman_t(OUT, LD, TL_IS_9474,
						Metadata__optional_textual(owner_pack, TL_IS_9475));
				}
				HTML__end_span(OUT);
				HTML_CLOSE("p");
				show_head = FALSE;
			}
			
{
#line 139 "inter/index-module/Chapter 3/Contents Element.w"
	inter_symbol *by_id = Metadata__optional_symbol(pack, TL_IS_9476);
	HTML_OPEN_WITH("ul", "class=\"leaders\"");
	HTML_OPEN_WITH("li", "class=\"leaded indent2\"");
	HTML__begin_span(OUT, NULL);
	WRITE("%S ", Metadata__required_textual(pack, TL_IS_9477));
	if (Metadata__read_optional_numeric(pack, TL_IS_9478) == 0) {
		IndexUtilities__link_package(OUT, pack); WRITE("&nbsp;&nbsp;");
	}

	if (auto_included != TRUE) WRITE("by %S ", Metadata__required_textual(pack, TL_IS_9479));
	text_stream *v = Metadata__required_textual(pack, TL_IS_9480);
	if (Str__len(v) > 0) {
		HTML__begin_span(OUT, TL_IS_9481);
		Localisation__roman_t(OUT, LD, TL_IS_9482, v);
		HTML__end_span(OUT);
		WRITE(" ");
	}
	text_stream *ec = Metadata__optional_textual(pack, TL_IS_9483);
	if (Str__len(ec) > 0) {
		HTML__begin_span(OUT, TL_IS_9484);
		WRITE("(%S) ", ec);
		HTML__end_span(OUT);
	}
	HTML__end_span(OUT);
	HTML__begin_span(OUT, NULL);
	ContentsElement__word_count(OUT, pack, LD);
	if (by_id == NULL) {
		int at = (int) Metadata__read_optional_numeric(pack, TL_IS_9485);
		if (at > 0) IndexUtilities__link(OUT, at);
	}
	HTML__end_span(OUT);
	HTML_CLOSE("li");
	HTML_CLOSE("ul");
	WRITE("\n");

}
#line 133 "inter/index-module/Chapter 3/Contents Element.w"
;
		}
	}
}

#line 175 "inter/index-module/Chapter 3/Contents Element.w"
void ContentsElement__word_count(OUTPUT_STREAM, inter_package *pack,
	localisation_dictionary *LD) {
	Localisation__roman_i(OUT, LD, TL_IS_9486,
		(int) Metadata__read_numeric(pack, TL_IS_9487));
}

#line 8 "inter/index-module/Chapter 3/Events Element.w"
void EventsElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->rule_nodes, MakeSynopticModuleStage__module_order);

	int when_count = 0, tt_count = 0;
	
{
#line 24 "inter/index-module/Chapter 3/Events Element.w"
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->rule_nodes)
		if ((Metadata__exists(pack, TL_IS_9489)) &&
			(Metadata__exists(pack, TL_IS_9490) == FALSE)) {
			if (when_count == 0) {
				HTML_OPEN("p");
				Localisation__italic(OUT, LD, TL_IS_9491);
				HTML_CLOSE("p");
			}
			when_count++;
			HTML_OPEN_WITH("p", "class=\"tightin2\"");
			WRITE("%S", Metadata__required_textual(pack, TL_IS_9492));
			IndexUtilities__link_package(OUT, pack);
			WRITE(" (");
			Localisation__roman(OUT, LD, TL_IS_9493);
			WRITE(": ");
			inter_package *entry;
			LOOP_THROUGH_SUBPACKAGES(entry, pack, TL_IS_9494) {
				int at = (int) Metadata__read_optional_numeric(entry, TL_IS_9495);
				if (at > 0) IndexUtilities__link(OUT, at);
			}
			WRITE(")");
			HTML_CLOSE("p");
		}

}
#line 14 "inter/index-module/Chapter 3/Events Element.w"
;
	
{
#line 50 "inter/index-module/Chapter 3/Events Element.w"
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->rule_nodes)
		if ((Metadata__exists(pack, TL_IS_9496)) &&
			(Metadata__exists(pack, TL_IS_9497))) {
			if (tt_count == 0) {
				HTML_OPEN("p");
				Localisation__italic(OUT, LD, TL_IS_9498);
				HTML_CLOSE("p");
			}
			tt_count++;
			HTML_OPEN_WITH("p", "class=\"in2\"");
			WRITE("%S", Metadata__required_textual(pack, TL_IS_9499));
			IndexUtilities__link_package(OUT, pack);
			HTML_CLOSE("p");
		}

}
#line 15 "inter/index-module/Chapter 3/Events Element.w"
;
	if ((when_count == 0) && (tt_count == 0)) {
		HTML_OPEN("p");
		Localisation__italic(OUT, LD, TL_IS_9488);
		HTML_CLOSE("p");
	}
}

#line 9 "inter/index-module/Chapter 3/Extras Element.w"
void ExtrasElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	inter_tree *I = Indexing__get_tree(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->rulebook_nodes, MakeSynopticModuleStage__module_order);
	InterNodeList__array_sort(inv->activity_nodes, MakeSynopticModuleStage__module_order);

	inter_package *E;
	LOOP_OVER_INVENTORY_PACKAGES(E, i, inv->module_nodes)
		if (Metadata__read_optional_numeric(E, TL_IS_9500) == 1)
			
{
#line 26 "inter/index-module/Chapter 3/Extras Element.w"
	int c = 0;
	inter_package *rb_pack;
	LOOP_OVER_INVENTORY_PACKAGES(rb_pack, i, inv->rulebook_nodes)
		if (MakeSynopticModuleStage__module_containing(rb_pack->package_head) == E) {
			if (Metadata__read_optional_numeric(rb_pack, TL_IS_9502))
				continue;
			if (c++ == 0) 
{
#line 45 "inter/index-module/Chapter 3/Extras Element.w"
	HTML_OPEN("p");
	WRITE("<b>");
	if (Metadata__read_optional_numeric(E, TL_IS_9504) == 1) {
		Localisation__roman(OUT, LD, TL_IS_9505);
	} else {
		Localisation__roman_t(OUT, LD, TL_IS_9506,
			Metadata__optional_textual(E, TL_IS_9507));
	}
	WRITE("</b>");
	HTML_CLOSE("p");

}
#line 32 "inter/index-module/Chapter 3/Extras Element.w"
;
			IndexRules__rulebook_box(OUT, inv,
				Metadata__optional_textual(rb_pack, TL_IS_9503),
				NULL, rb_pack, NULL, 1, TRUE, session);
		}
	inter_package *av_pack;
	LOOP_OVER_INVENTORY_PACKAGES(av_pack, i, inv->activity_nodes)
		if (MakeSynopticModuleStage__module_containing(av_pack->package_head) == E) {
			if (c++ == 0) 
{
#line 45 "inter/index-module/Chapter 3/Extras Element.w"
	HTML_OPEN("p");
	WRITE("<b>");
	if (Metadata__read_optional_numeric(E, TL_IS_9504) == 1) {
		Localisation__roman(OUT, LD, TL_IS_9505);
	} else {
		Localisation__roman_t(OUT, LD, TL_IS_9506,
			Metadata__optional_textual(E, TL_IS_9507));
	}
	WRITE("</b>");
	HTML_CLOSE("p");

}
#line 40 "inter/index-module/Chapter 3/Extras Element.w"
;
			IndexRules__activity_box(OUT, I, av_pack, 1, session);
		}

}
#line 19 "inter/index-module/Chapter 3/Extras Element.w"
;
	LOOP_OVER_INVENTORY_PACKAGES(E, i, inv->module_nodes)
		if (Metadata__read_optional_numeric(E, TL_IS_9501) == 2)
			
{
#line 26 "inter/index-module/Chapter 3/Extras Element.w"
	int c = 0;
	inter_package *rb_pack;
	LOOP_OVER_INVENTORY_PACKAGES(rb_pack, i, inv->rulebook_nodes)
		if (MakeSynopticModuleStage__module_containing(rb_pack->package_head) == E) {
			if (Metadata__read_optional_numeric(rb_pack, TL_IS_9502))
				continue;
			if (c++ == 0) 
{
#line 45 "inter/index-module/Chapter 3/Extras Element.w"
	HTML_OPEN("p");
	WRITE("<b>");
	if (Metadata__read_optional_numeric(E, TL_IS_9504) == 1) {
		Localisation__roman(OUT, LD, TL_IS_9505);
	} else {
		Localisation__roman_t(OUT, LD, TL_IS_9506,
			Metadata__optional_textual(E, TL_IS_9507));
	}
	WRITE("</b>");
	HTML_CLOSE("p");

}
#line 32 "inter/index-module/Chapter 3/Extras Element.w"
;
			IndexRules__rulebook_box(OUT, inv,
				Metadata__optional_textual(rb_pack, TL_IS_9503),
				NULL, rb_pack, NULL, 1, TRUE, session);
		}
	inter_package *av_pack;
	LOOP_OVER_INVENTORY_PACKAGES(av_pack, i, inv->activity_nodes)
		if (MakeSynopticModuleStage__module_containing(av_pack->package_head) == E) {
			if (c++ == 0) 
{
#line 45 "inter/index-module/Chapter 3/Extras Element.w"
	HTML_OPEN("p");
	WRITE("<b>");
	if (Metadata__read_optional_numeric(E, TL_IS_9504) == 1) {
		Localisation__roman(OUT, LD, TL_IS_9505);
	} else {
		Localisation__roman_t(OUT, LD, TL_IS_9506,
			Metadata__optional_textual(E, TL_IS_9507));
	}
	WRITE("</b>");
	HTML_CLOSE("p");

}
#line 40 "inter/index-module/Chapter 3/Extras Element.w"
;
			IndexRules__activity_box(OUT, I, av_pack, 1, session);
		}

}
#line 22 "inter/index-module/Chapter 3/Extras Element.w"
;
}

#line 8 "inter/index-module/Chapter 3/Figures Element.w"
void FiguresElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	inter_tree *I = Indexing__get_tree(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->figure_nodes, MakeSynopticModuleStage__module_order);
	InterNodeList__array_sort(inv->sound_nodes, MakeSynopticModuleStage__module_order);
	InterNodeList__array_sort(inv->file_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 24 "inter/index-module/Chapter 3/Figures Element.w"
	if (InterNodeList__array_len(inv->figure_nodes) <= 1) { 
		HTML_OPEN("p");
		Localisation__roman(OUT, LD, TL_IS_9508);
		HTML_CLOSE("p");
	} else {
		HTML_OPEN("p");
		Localisation__bold(OUT, LD, TL_IS_9509);
		HTML_CLOSE("p");
		
{
#line 43 "inter/index-module/Chapter 3/Figures Element.w"
	inter_package *settings = InterPackage__from_URL(I, TL_IS_9510);
	int MAX_INDEXED_FIGURES =
		(int) Metadata__read_optional_numeric(settings, TL_IS_9511);
	HTML__begin_html_table(OUT, NULL, TRUE, 0, 0, 0, 0, 0);
	int count_of_displayed_figures = 0;
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->figure_nodes) {
		inter_ti id = Metadata__read_numeric(pack, TL_IS_9512);
		if (id > 1) {
			text_stream *filename_as_text = Metadata__required_textual(pack, TL_IS_9513);
			filename *F = Filenames__from_text(filename_as_text);
			TEMPORARY_TEXT(description)
			unsigned int width = 0, height = 0;
			int format_found = 0;
			
{
#line 73 "inter/index-module/Chapter 3/Figures Element.w"
	FILE *FIGURE_FILE = Filenames__fopen(F, "rb");
	if (FIGURE_FILE) {
		text_stream *real_format = TL_IS_9515;
		format_found = ImageFiles__get_JPEG_dimensions(FIGURE_FILE, &width, &height);
		fclose(FIGURE_FILE);
		if (format_found == 0) {
			FIGURE_FILE = Filenames__fopen(F, "rb");
			if (FIGURE_FILE) {
				real_format = TL_IS_9516;
				format_found = ImageFiles__get_PNG_dimensions(FIGURE_FILE, &width, &height);
				fclose(FIGURE_FILE);
			}
		}
		if (format_found == 0) {
			Localisation__italic(description, LD, TL_IS_9517);
		} else {
			Localisation__roman_t(description, LD, TL_IS_9518, real_format);
			WRITE_TO(description, ": ");
			Localisation__roman_ii(description, LD, TL_IS_9519,
				(int) width, (int) height);
		}
	} else {
		Localisation__italic(description, LD, TL_IS_9520);
	}

}
#line 57 "inter/index-module/Chapter 3/Figures Element.w"
;
			
{
#line 99 "inter/index-module/Chapter 3/Figures Element.w"
	HTML__first_html_column(OUT, THUMBNAIL_WIDTH+10);
	if (format_found == 0) {
		HTML_TAG_WITH("img",
			"border=\"0\" src=\"inform:/doc_images/image_problem.png\"");
		WRITE("&nbsp;");
	} else if (count_of_displayed_figures++ < MAX_INDEXED_FIGURES) {
		HTML_TAG_WITH("img",
			"border=\"1\" src=\"file://%f\" width=\"%d\" height=\"%d\"",
			F, THUMBNAIL_WIDTH, THUMBNAIL_WIDTH*height/width);
		WRITE("&nbsp;");
	} else {
		HTML_OPEN_WITH("div",
			"class=\"figureindexbox\" style=\"width:%dpx; height:%dpx; border:1px solid;\"",
			THUMBNAIL_WIDTH, THUMBNAIL_WIDTH*height/width);
		WRITE("&nbsp;");
		HTML_CLOSE("div");
	}

	HTML__next_html_column(OUT, 0);
	WRITE("%S", Metadata__required_textual(pack, TL_IS_9521));
	IndexUtilities__link_package(OUT, pack);
	HTML_TAG("br");
	if (Str__len(description) > 0) {
		WRITE("%S", description);
		HTML_TAG("br");
	}
	Localisation__roman_ti(description, LD, TL_IS_9522,
		Filenames__get_leafname(F), (int) id);
	HTML__end_html_row(OUT);

}
#line 58 "inter/index-module/Chapter 3/Figures Element.w"
;
			DISCARD_TEXT(description)
		}
	}
	HTML__end_html_table(OUT);
	if (count_of_displayed_figures > MAX_INDEXED_FIGURES) {
		HTML_OPEN("p");
		WRITE("(");
		Localisation__roman_ii(OUT, LD, TL_IS_9514,
			MAX_INDEXED_FIGURES, 10*MAX_INDEXED_FIGURES);
		WRITE(")");
		HTML_CLOSE("p");
	}

}
#line 32 "inter/index-module/Chapter 3/Figures Element.w"
;
	}

}
#line 15 "inter/index-module/Chapter 3/Figures Element.w"
;
	
{
#line 132 "inter/index-module/Chapter 3/Figures Element.w"
	HTML_OPEN("p");
	Localisation__bold(OUT, LD, TL_IS_9523);
	HTML_CLOSE("p");
	if (InterNodeList__array_len(inv->sound_nodes) == 0) {
		HTML_OPEN("p");
		Localisation__roman(OUT, LD, TL_IS_9524);
		HTML_CLOSE("p");
	} else {
		
{
#line 144 "inter/index-module/Chapter 3/Figures Element.w"
	HTML__begin_html_table(OUT, NULL, TRUE, 0, 0, 0, 0, 0);
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->sound_nodes) {
		inter_ti id = Metadata__read_numeric(pack, TL_IS_9525);
		text_stream *filename_as_text = Metadata__required_textual(pack, TL_IS_9526);
		filename *F = Filenames__from_text(filename_as_text);
		unsigned int duration, pBitsPerSecond, pChannels, pSampleRate, fsize,
			midi_version = 0, no_tracks = 0;
		int preview = TRUE, waveform_style = TRUE;
		TEMPORARY_TEXT(description)
		int format_found = 0;
		
{
#line 162 "inter/index-module/Chapter 3/Figures Element.w"
	FILE *SOUND_FILE = Filenames__fopen(F, "rb");
	if (SOUND_FILE) {
		text_stream *real_format = TL_IS_9527;
		format_found = SoundFiles__get_AIFF_duration(SOUND_FILE, &duration, &pBitsPerSecond,
			&pChannels, &pSampleRate);
		fseek(SOUND_FILE, 0, SEEK_END);
		fsize = (unsigned int) (ftell(SOUND_FILE));
		fclose(SOUND_FILE);
		if (format_found == 0) {
			SOUND_FILE = Filenames__fopen(F, "rb");
			if (SOUND_FILE) {
				real_format = TL_IS_9528;
				preview = FALSE;
				format_found = SoundFiles__get_OggVorbis_duration(SOUND_FILE, &duration,
					&pBitsPerSecond, &pChannels, &pSampleRate);
				fclose(SOUND_FILE);
			}
		}
		if (format_found == 0) {
			SOUND_FILE = Filenames__fopen(F, "rb");
			if (SOUND_FILE) {
				waveform_style = FALSE;
				real_format = TL_IS_9529;
				preview = TRUE;
				format_found = SoundFiles__get_MIDI_information(SOUND_FILE,
					&midi_version, &no_tracks);
				fclose(SOUND_FILE);
			}
		}
		if (format_found == 0) {
			Localisation__italic(description, LD, TL_IS_9530);
		} else {
			if (waveform_style == FALSE) 
{
#line 202 "inter/index-module/Chapter 3/Figures Element.w"
	if (no_tracks == 1) {
		Localisation__roman_it(description, LD, TL_IS_9532,
			(int) midi_version, real_format);
	} else {
		Localisation__write_iti(description, LD, TL_IS_9533,
			(int) midi_version, real_format, (int) no_tracks);
	}
	WRITE_TO(description, " - ");
	Localisation__italic(description, LD, TL_IS_9534);

}
#line 194 "inter/index-module/Chapter 3/Figures Element.w"

			else 
{
#line 213 "inter/index-module/Chapter 3/Figures Element.w"
	TEMPORARY_TEXT(size)
	WRITE_TO(size, "%d.%01dKB", fsize/1024, (fsize%1024)/102);
	Localisation__roman_tt(description, LD, TL_IS_9535, size, real_format);
	DISCARD_TEXT(size)
	int min = (duration/6000), sec = (duration%6000)/100, centisec = (duration%100);
	WRITE_TO(description, ": ");
	TEMPORARY_TEXT(seconds)
	if (centisec == 0) WRITE_TO(seconds, "%d", sec);
	else WRITE_TO(seconds, "%d.%02d", sec, centisec);
	if (min > 0) {
		if ((sec > 0) || (centisec > 0)) {
			Localisation__roman_it(description, LD, TL_IS_9536,
				min, seconds);
		} else {
			Localisation__roman_i(description, LD, TL_IS_9537, min);
		}
	} else {
		Localisation__roman_t(description, LD, TL_IS_9538, seconds);
	}
	DISCARD_TEXT(seconds)
	WRITE_TO(description, "<br>");
	TEMPORARY_TEXT(sample)
	WRITE_TO(sample, "%d.%01dkHz", pSampleRate/1000, (pSampleRate%1000)/100);
	Localisation__roman_t(description, LD, TL_IS_9539, sample);
	DISCARD_TEXT(sample)
	WRITE_TO(description, " ");
	if (pChannels == 1) Localisation__roman(OUT, LD, TL_IS_9540);
	else Localisation__roman(description, LD, TL_IS_9541);
	WRITE_TO(description, " (");
	TEMPORARY_TEXT(bitrate)
	WRITE_TO(bitrate, "%d.%01d", pBitsPerSecond/1000, (pSampleRate%1000)/100);
	Localisation__roman_t(description, LD, TL_IS_9542, bitrate);
	DISCARD_TEXT(bitrate)
	WRITE_TO(description, ")");

}
#line 195 "inter/index-module/Chapter 3/Figures Element.w"
;
		}
	} else {
		Localisation__italic(description, LD, TL_IS_9531);
	}

}
#line 155 "inter/index-module/Chapter 3/Figures Element.w"

		
{
#line 249 "inter/index-module/Chapter 3/Figures Element.w"
	HTML__first_html_column(OUT, THUMBNAIL_WIDTH+10);
	if (format_found == 0) {
		HTML_TAG_WITH("img", "border=\"0\" src=\"inform:/doc_images/image_problem.png\"");
	} else if (preview) {
		HTML_OPEN_WITH("embed",
			"src=\"file://%f\" width=\"%d\" height=\"64\" "
			"autostart=\"false\" volume=\"50%%\" mastersound",
			F, THUMBNAIL_WIDTH);
		HTML_CLOSE("embed");
	} else {
		HTML_TAG_WITH("img", "border=\"0\" src=\"inform:/doc_images/sound_okay.png\"");
	}
	WRITE("&nbsp;");
	HTML__next_html_column(OUT, 0);
	WRITE("%S", Metadata__required_textual(pack, TL_IS_9543));
	IndexUtilities__link_package(OUT, pack);
	HTML_TAG("br");
	if (Str__len(description) > 0) {
		WRITE("%S", description);
		HTML_TAG("br");
	}
	Localisation__roman_ti(description, LD, TL_IS_9544,
		Filenames__get_leafname(F), (int) id);
	HTML__end_html_row(OUT);

}
#line 156 "inter/index-module/Chapter 3/Figures Element.w"
;
		DISCARD_TEXT(description)
	}
	HTML__end_html_table(OUT);

}
#line 140 "inter/index-module/Chapter 3/Figures Element.w"
;
	}

}
#line 16 "inter/index-module/Chapter 3/Figures Element.w"
;
	
{
#line 282 "inter/index-module/Chapter 3/Figures Element.w"
	HTML_OPEN("p");
	Localisation__bold(OUT, LD, TL_IS_9545);
	HTML_CLOSE("p");
	if (InterNodeList__array_len(inv->internal_file_nodes) == 0) {
		HTML_OPEN("p");
		Localisation__roman(OUT, LD, TL_IS_9546);
		HTML_CLOSE("p");
	} else {
		
{
#line 294 "inter/index-module/Chapter 3/Figures Element.w"
	HTML__begin_html_table(OUT, NULL, TRUE, 0, 0, 0, 0, 0);
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->internal_file_nodes) {
		inter_ti id = Metadata__read_numeric(pack, TL_IS_9547);
		text_stream *filename_as_text = Metadata__required_textual(pack, TL_IS_9548);
		filename *F = Filenames__from_text(filename_as_text);
		inter_ti format = Metadata__read_numeric(pack, TL_IS_9549);
		TEMPORARY_TEXT(description)
		TEMPORARY_TEXT(preview)
		
{
#line 311 "inter/index-module/Chapter 3/Figures Element.w"
	FILE *INTERNAL_FILE = Filenames__fopen(F, "rb");
	if (INTERNAL_FILE) {
		switch (format) {
			case INTERNAL_TEXT_FILE_NFSMF:
				WRITE_TO(description, "%S", filename_as_text);
				
{
#line 328 "inter/index-module/Chapter 3/Figures Element.w"
	for (int row = 0; row < 6; ) {
		int col = 0;
		unsigned int B, line_ended = FALSE;
		while (BinaryFiles__read_int8(INTERNAL_FILE, &B)) {
			if ((B == 10) || (B == 13)) { line_ended = TRUE; break; }
			if (col++ >= 80) { WRITE_TO(preview, "[...]"); line_ended = TRUE; break; }
			if ((B >= 0x20) && (B <= 0x7E)) WRITE_TO(preview, "%c", B);
			else WRITE_TO(preview, "?");
		}
		if (line_ended == FALSE) break;
		if (col > 0) row++;
		WRITE_TO(preview, "\n");
	}

}
#line 316 "inter/index-module/Chapter 3/Figures Element.w"
;
				break;
			case INTERNAL_BINARY_FILE_NFSMF:
				WRITE_TO(description, "%S", filename_as_text);
				
{
#line 343 "inter/index-module/Chapter 3/Figures Element.w"
	for (int row = 0; row < 6; row++) {
		unsigned int bytes[16];
		for (int col = 0; col < 16; col++) {
			if (!BinaryFiles__read_int8(INTERNAL_FILE, &(bytes[col]))) {
				for (; col < 16; col++) bytes[col] = 256;
				row = 6; break;
			}
		}
		for (int col = 0; col < 16; col++) {
			if (bytes[col] < 256) WRITE_TO(preview, "%02x ", bytes[col]);
			else WRITE_TO(preview, ".. ");
		}
		for (int col = 0; col < 16; col++) {
			if ((bytes[col] >= 0x20) && (bytes[col] <= 0x7E)) WRITE_TO(preview, "%c", bytes[col]);
			else WRITE_TO(preview, ".");
		}
		WRITE_TO(preview, "\n");
	}

}
#line 320 "inter/index-module/Chapter 3/Figures Element.w"
;
				break;
		}
	} else {
		Localisation__italic(description, LD, TL_IS_9550);
	}

}
#line 303 "inter/index-module/Chapter 3/Figures Element.w"
;
		
{
#line 363 "inter/index-module/Chapter 3/Figures Element.w"
	HTML__first_html_column(OUT, THUMBNAIL_WIDTH+10);
	if (Str__len(description) == 0) {
		HTML_TAG_WITH("img", "border=\"0\" src=\"inform:/doc_images/image_problem.png\"");
	} else {
		HTML_TAG_WITH("img", "border=\"0\" src=\"inform:/doc_images/data.png\"");
	}
	WRITE("&nbsp;");
	HTML__next_html_column(OUT, 0);
	HTML_OPEN_WITH("p", "class=\"hang\"");
	switch (format) {
		case INTERNAL_TEXT_FILE_NFSMF:   WRITE("(text) "); break;
		case INTERNAL_BINARY_FILE_NFSMF: WRITE("(binary) "); break;
	}
	WRITE("%S", Metadata__required_textual(pack, TL_IS_9551));
	IndexUtilities__link_package(OUT, pack);
	if (Str__len(description) > 0) {
		HTML_TAG("br");
		WRITE("%S", description);
	}
	HTML_CLOSE("p");
	if (Str__len(preview) > 0) {
		HTML_OPEN("pre");
		int N = Streams__get_indentation(OUT);
		Streams__set_indentation(OUT, 0);
		WRITE("\n%S", preview);
		Streams__set_indentation(OUT, N);
		HTML_CLOSE("pre");
		WRITE("\n");
	}
	HTML_OPEN("p");
	Localisation__roman_ti(description, LD, TL_IS_9552,
		Filenames__get_leafname(F), (int) id);
	HTML_CLOSE("p");
	HTML__end_html_row(OUT);

}
#line 304 "inter/index-module/Chapter 3/Figures Element.w"
;
		DISCARD_TEXT(description)
		DISCARD_TEXT(preview)
	}
	HTML__end_html_table(OUT);

}
#line 290 "inter/index-module/Chapter 3/Figures Element.w"
;
	}

}
#line 17 "inter/index-module/Chapter 3/Figures Element.w"
;
	
{
#line 402 "inter/index-module/Chapter 3/Figures Element.w"
	HTML_OPEN("p");
	Localisation__bold(OUT, LD, TL_IS_9553);
	HTML_CLOSE("p");
	if (InterNodeList__array_len(inv->file_nodes) == 0) {
		HTML_OPEN("p");
		Localisation__roman(OUT, LD, TL_IS_9554);
		HTML_CLOSE("p");
	} else {
		
{
#line 414 "inter/index-module/Chapter 3/Figures Element.w"
	HTML__begin_html_table(OUT, NULL, TRUE, 0, 0, 0, 0, 0);
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->file_nodes) {
		HTML__first_html_column(OUT, THUMBNAIL_WIDTH+10);
		int is_binary = (int) Metadata__read_optional_numeric(pack, TL_IS_9555);
		if (is_binary) {
			HTML_TAG_WITH("img", "border=\"0\" src=\"inform:/doc_images/exf_binary.png\"");
		} else {
			HTML_TAG_WITH("img", "border=\"0\" src=\"inform:/doc_images/exf_text.png\"");
		}
		WRITE("&nbsp;");
		HTML__next_html_column(OUT, 0);
		WRITE("%S", Metadata__required_textual(pack, TL_IS_9556));
		IndexUtilities__link_package(OUT, pack);
		HTML_TAG("br");
		if (is_binary)
			Localisation__roman_t(OUT, LD, TL_IS_9557,
				Metadata__required_textual(pack, TL_IS_9558));
		else
			Localisation__roman_t(OUT, LD, TL_IS_9559,
				Metadata__required_textual(pack, TL_IS_9560));
		WRITE(" - ");
		if (Metadata__read_optional_numeric(pack, TL_IS_9561)) {
			Localisation__roman(OUT, LD, TL_IS_9562);
		} else if (Metadata__read_optional_numeric(pack, TL_IS_9563)) {
			Localisation__roman(OUT, LD, TL_IS_9564);
		} else {
			Localisation__roman_t(OUT, LD, TL_IS_9565,
				Metadata__required_textual(pack, TL_IS_9566));
		}
		HTML__end_html_row(OUT);
	}
	HTML__end_html_table(OUT);

}
#line 410 "inter/index-module/Chapter 3/Figures Element.w"
;
	}

}
#line 18 "inter/index-module/Chapter 3/Figures Element.w"
;
}

#line 6 "inter/index-module/Chapter 3/Gazetteer Element.w"
void GazetteerElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	IndexLexicon__listing(OUT, Indexing__get_lexicon(session), TRUE, LD);
}

#line 9 "inter/index-module/Chapter 3/Grouped Element.w"
void GroupedElement__render(OUTPUT_STREAM, index_session *session) {
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->action_nodes, MakeSynopticModuleStage__module_order);

	int f = FALSE;
	text_stream *current_area = TL_IS_9567;
	text_stream *current_subarea = TL_IS_9568;
	inter_package *an_pack;
	LOOP_OVER_INVENTORY_PACKAGES(an_pack, i, inv->action_nodes) {
		inter_ti assim = Metadata__read_optional_numeric(an_pack, TL_IS_9569);
		if (assim) continue;
		inter_ti id = Metadata__read_numeric(an_pack, TL_IS_9570);
		text_stream *this_area = Metadata__optional_textual(an_pack, TL_IS_9571);
		int suppress_comma = FALSE;
		if (Str__eq(this_area, current_area) == FALSE) {
			if (f) HTML_CLOSE("p");
			HTML_OPEN("p");
			WRITE("<b>%S</b>", this_area);
			HTML_CLOSE("p");
			current_area = this_area;
			current_subarea = TL_IS_9572;
			f = FALSE;
			suppress_comma = TRUE;
		}
		text_stream *this_subarea = Metadata__optional_textual(an_pack, TL_IS_9573);
		if (Str__eq(this_subarea, current_subarea) == FALSE) {
			if (f) HTML_CLOSE("p");
			HTML_OPEN("p");
			WRITE("<b>%S</b><br>", this_subarea);
			current_subarea = this_subarea;
			f = TRUE;
			suppress_comma = TRUE;
		}
		if (f == FALSE) HTML_OPEN("p");
		if ((f) && (suppress_comma == FALSE)) WRITE(", ");
		inter_ti oow = Metadata__read_optional_numeric(an_pack, TL_IS_9574);
		if (oow) HTML__begin_span(OUT, TL_IS_9575);
		WRITE("%S", Metadata__optional_textual(an_pack, TL_IS_9576));
		if (oow) HTML__end_span(OUT);
		IndexUtilities__link_package(OUT, an_pack);
		IndexUtilities__detail_link(OUT, "A", (int) id, TRUE);
		f = TRUE;
	}
	if (f) HTML_CLOSE("p");
}

#line 59 "inter/index-module/Chapter 3/Grouped Element.w"
void GroupedElement__detail_pages(index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	inter_tree *I = Indexing__get_tree(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->action_nodes, MakeSynopticModuleStage__module_order);

	inter_package *an_pack;
	LOOP_OVER_INVENTORY_PACKAGES(an_pack, i, inv->action_nodes) {
		inter_ti assim = Metadata__read_optional_numeric(an_pack, TL_IS_9577);
		if (assim) continue;
		inter_ti id = Metadata__read_numeric(an_pack, TL_IS_9578);
		text_stream index_file_struct; text_stream *OUT = &index_file_struct;
		InterpretIndex__open_file(OUT, NULL, TL_IS_9579, TL_IS_9580, (int) id, session);
		
{
#line 78 "inter/index-module/Chapter 3/Grouped Element.w"
	IndexUtilities__banner_line(OUT, NULL, 1, TL_IS_9581, TL_IS_9582,
		TL_IS_9583, "../Actions.html", LD);
	HTML_TAG("hr");
	
{
#line 90 "inter/index-module/Chapter 3/Grouped Element.w"
	text_stream *this_area = Metadata__optional_textual(an_pack, TL_IS_9584);
	text_stream *this_subarea = Metadata__optional_textual(an_pack, TL_IS_9585);
	HTML_OPEN("p");
	WRITE("<b>%S - %S</b><br>", this_area, this_subarea);
	int c = 0;
	inter_package *an2_pack;
	LOOP_OVER_INVENTORY_PACKAGES(an2_pack, j, inv->action_nodes) {
		text_stream *this_area2 = Metadata__optional_textual(an2_pack, TL_IS_9586);
		text_stream *this_subarea2 = Metadata__optional_textual(an2_pack, TL_IS_9587);
		if ((Str__eq(this_area, this_area2)) && (Str__eq(this_subarea, this_subarea2))) {
			if (c++ > 0) WRITE(", ");
			if (j == i) WRITE("<b>");
			WRITE("%S", Metadata__optional_textual(an2_pack, TL_IS_9588));
			if (j == i) WRITE("</b>");
			if (j != i) IndexUtilities__detail_link(OUT, "A",
				(int) Metadata__read_numeric(an2_pack, TL_IS_9589), FALSE);
		}
	}
	HTML_CLOSE("p");

}
#line 81 "inter/index-module/Chapter 3/Grouped Element.w"
;
	HTML_TAG("hr");
	
{
#line 111 "inter/index-module/Chapter 3/Grouped Element.w"
	inter_ti oow = Metadata__read_optional_numeric(an_pack, TL_IS_9590);
	inter_ti requires_light = Metadata__read_numeric(an_pack, TL_IS_9591);
	HTML_OPEN("p");
	if (oow) HTML__begin_span(OUT, TL_IS_9592);
	WRITE("<b>");
	WRITE("%S", Metadata__optional_textual(an_pack, TL_IS_9593));
	if (oow) HTML__end_span(OUT);
	WRITE("</b>");
	IndexUtilities__link_package(OUT, an_pack);
	if (requires_light) {
		WRITE(" (");
		Localisation__roman(OUT, LD, TL_IS_9594);
		WRITE(")");
	}
	WRITE(" (");
	Localisation__italic(OUT, LD, TL_IS_9595);
	WRITE(" %S)", Metadata__optional_textual(an_pack, TL_IS_9596));
	text_stream *spec = Metadata__optional_textual(an_pack, TL_IS_9597);
	if (Str__len(spec) > 0)	WRITE(": %S", spec);
	HTML_CLOSE("p");
	text_stream *desc = Metadata__optional_textual(an_pack, TL_IS_9598);
	if (Str__len(desc) > 0)	{ HTML_OPEN("p"); WRITE("%S", desc); HTML_CLOSE("p"); }

}
#line 83 "inter/index-module/Chapter 3/Grouped Element.w"

	HTML_TAG("hr");
	
{
#line 135 "inter/index-module/Chapter 3/Grouped Element.w"
	HTML_OPEN("p");
	Localisation__bold(OUT, LD, TL_IS_9599);
	HTML_CLOSE("p");
	HTML_OPEN("p");
	int producers = 0;
	inter_package *line_pack;
	LOOP_THROUGH_SUBPACKAGES(line_pack, an_pack, TL_IS_9600) {
		inter_symbol *xref = Metadata__required_symbol(line_pack, TL_IS_9601);
		CommandsElement__index_grammar_line(OUT,
			InterPackage__container(xref->definition), NULL, LD);
		producers++;
	}
	if (producers == 0) Localisation__bold(OUT, LD, TL_IS_9602);
	HTML_CLOSE("p");

}
#line 85 "inter/index-module/Chapter 3/Grouped Element.w"
;
	
{
#line 151 "inter/index-module/Chapter 3/Grouped Element.w"
	if (GroupedElement__no_vars(an_pack, I) > 0) {
		HTML_OPEN("p");
		Localisation__bold(OUT, LD, TL_IS_9603);
		HTML_CLOSE("p");
		GroupedElement__index_shv_set(OUT, I, an_pack);
	}

}
#line 86 "inter/index-module/Chapter 3/Grouped Element.w"
;
	
{
#line 159 "inter/index-module/Chapter 3/Grouped Element.w"
	HTML_OPEN("p");
	Localisation__bold(OUT, LD, TL_IS_9604);
	HTML_CLOSE("p");
	HTML_OPEN("p");
	int resp_count = 0;
	inter_ti oow = Metadata__read_optional_numeric(an_pack, TL_IS_9605);
	if (oow == FALSE) {
		resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, NULL,
			TL_IS_9606, TL_IS_9607, session);
		resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, NULL,
			TL_IS_9608, TL_IS_9609, session);
		resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, NULL,
			TL_IS_9610, TL_IS_9611, session);
		resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, NULL,
			TL_IS_9612, TL_IS_9613, session);
		resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, NULL,
			TL_IS_9614, TL_IS_9615, session);
	}
	inter_symbol *check_s = Metadata__required_symbol(an_pack, TL_IS_9616);
	inter_symbol *carry_out_s = Metadata__required_symbol(an_pack, TL_IS_9617);
	inter_symbol *report_s = Metadata__required_symbol(an_pack, TL_IS_9618);
	inter_package *check_pack = InterPackage__container(check_s->definition);
	inter_package *carry_out_pack = InterPackage__container(carry_out_s->definition);
	inter_package *report_pack = InterPackage__container(report_s->definition);

	resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, check_pack,
		TL_IS_9619, TL_IS_9620, session);
	resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, carry_out_pack,
		TL_IS_9621, TL_IS_9622, session);
	if (oow == FALSE)
		resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, NULL,
			TL_IS_9623, TL_IS_9624, session);
	resp_count += IndexRules__index_action_rules(OUT, inv, an_pack, report_pack,
		TL_IS_9625, TL_IS_9626, session);
	if (resp_count > 1) {
		Localisation__roman(OUT, LD, TL_IS_9627);
		WRITE(":&nbsp;");
		IndexUtilities__extra_all_link_with(OUT, InterNodeList__array_len(inv->rule_nodes), "responses");
		WRITE("%d", resp_count);
	}
	HTML_CLOSE("p");

}
#line 87 "inter/index-module/Chapter 3/Grouped Element.w"
;

}
#line 72 "inter/index-module/Chapter 3/Grouped Element.w"
;
		InterpretIndex__close_index_file(OUT);
	}
}

#line 202 "inter/index-module/Chapter 3/Grouped Element.w"
int GroupedElement__no_vars(inter_package *set, inter_tree *I) {
	return InterTree__no_subpackages(set, TL_IS_9628);
}

#line 206 "inter/index-module/Chapter 3/Grouped Element.w"
void GroupedElement__index_shv_set(OUTPUT_STREAM, inter_tree *I, inter_package *set) {
	inter_package *var_pack;
	LOOP_THROUGH_SUBPACKAGES(var_pack, set, TL_IS_9629) {
		HTML__open_indented_p(OUT, 2, "tight");
		WRITE("%S", Metadata__optional_textual(var_pack, TL_IS_9630));
		IndexUtilities__link_package(OUT, var_pack);
		IndexUtilities__link_to_documentation(OUT, var_pack);
		WRITE(" - <i>%S</i>", Metadata__optional_textual(var_pack, TL_IS_9631));
		HTML_CLOSE("p");
	}
}

#line 9 "inter/index-module/Chapter 3/Innards Element.w"
void InnardsElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	inter_tree *I = Indexing__get_tree(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->use_option_nodes, MakeSynopticModuleStage__module_order);

	
{
#line 32 "inter/index-module/Chapter 3/Innards Element.w"
	IndexUtilities__anchor(OUT, TL_IS_9636);
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9637);
	WRITE(": ");
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9638);
	text_stream *VM = Metadata__optional_textual(pack, TL_IS_9639);
	text_stream *VM_icon = Metadata__optional_textual(pack, TL_IS_9640);
	if (Str__len(VM_icon) > 0) {
		HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/%S", VM_icon);
		WRITE("&nbsp;");
	}
	if (Str__len(VM) > 0) WRITE("%S", VM);
	HTML_CLOSE("p");

}
#line 15 "inter/index-module/Chapter 3/Innards Element.w"
;
	
{
#line 47 "inter/index-module/Chapter 3/Innards Element.w"
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9641);
	WRITE(":");
	HTML_CLOSE("p");
	InnardsElement__index_options_in_force_from(OUT, inv, MAIN_TEXT_UO_ORIGIN, NULL, LD);
	InnardsElement__index_options_in_force_from(OUT, inv, OPTIONS_FILE_UO_ORIGIN, NULL, LD);
	inter_package *E;
	LOOP_OVER_INVENTORY_PACKAGES(E, i, inv->module_nodes)
		InnardsElement__index_options_in_force_from(OUT, inv, EXTENSION_UO_ORIGIN, E, LD);
	int c = 0;
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9642);
	WRITE(":");
	HTML_CLOSE("p");
	HTML__open_indented_p(OUT, 2, "tight");
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->use_option_nodes) {
		inter_ti set = Metadata__read_numeric(pack, TL_IS_9643);
		inter_ti sfs = Metadata__read_numeric(pack, TL_IS_9644);
		if ((set == FALSE) && (sfs == FALSE)) {
			
{
#line 75 "inter/index-module/Chapter 3/Innards Element.w"
	HTML_OPEN_WITH("span", "style=\"white-space:nowrap\";");
	TEMPORARY_TEXT(TEMP)
	WRITE_TO(TEMP, "Use %S.", Metadata__required_textual(pack, TL_IS_9646));
	PasteButtons__paste_text(OUT, TEMP);
	DISCARD_TEXT(TEMP)
	WRITE("&nbsp;%S", Metadata__required_textual(pack, TL_IS_9647));
	HTML_CLOSE("span");

}
#line 67 "inter/index-module/Chapter 3/Innards Element.w"
;
			if (c++ > 0) WRITE(", ");
		}
	}
	if (c == 0) Localisation__roman(OUT, LD, TL_IS_9645);
	HTML_CLOSE("p");

}
#line 16 "inter/index-module/Chapter 3/Innards Element.w"
;

	HTML_OPEN("p");
	IndexUtilities__extra_link(OUT, 3);
	Localisation__roman(OUT, LD, TL_IS_9632);
	HTML_CLOSE("p");
	IndexUtilities__extra_div_open(OUT, 3, 2, TL_IS_9633);
	HTML_OPEN("p");
	IndexUtilities__anchor(OUT, TL_IS_9634);
	HTML_CLOSE("p");
	
{
#line 84 "inter/index-module/Chapter 3/Innards Element.w"
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9648);
	WRITE(":");
	HTML_CLOSE("p");
	HTML_OPEN("p");
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9649);
	text_stream *used = Metadata__optional_textual(pack, TL_IS_9650);
	text_stream *not_used = Metadata__optional_textual(pack, TL_IS_9651);
	if (Str__len(used) > 0)
		Localisation__roman_t(OUT, LD, TL_IS_9652, used);
	if ((Str__len(used) > 0) && (Str__len(not_used) > 0)) WRITE("<br>");
	if (Str__len(not_used) > 0)
		Localisation__roman_t(OUT, LD, TL_IS_9653, not_used);
	HTML_CLOSE("p");

}
#line 26 "inter/index-module/Chapter 3/Innards Element.w"
;
	
{
#line 100 "inter/index-module/Chapter 3/Innards Element.w"
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9654);
	WRITE(":");
	HTML_CLOSE("p");
	HTML_OPEN("p");
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9655);
	inter_package *aspect_pack;
	LOOP_THROUGH_SUBPACKAGES(aspect_pack, pack, TL_IS_9656) {
		TEMPORARY_TEXT(is)
		WRITE_TO(is, "Include %S in the debugging log.",
			Metadata__required_textual(aspect_pack, TL_IS_9657));
		PasteButtons__paste_text(OUT, is);
		WRITE("&nbsp;%S&nbsp;", is);
		DISCARD_TEXT(is)
		if (Metadata__read_optional_numeric(aspect_pack, TL_IS_9658)) {
			HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/tick.png");
		} else {
			HTML_TAG_WITH("img", "border=0 src=inform:/doc_images/cross.png");
		}
		HTML_TAG("br");
	}
	HTML_CLOSE("p");

}
#line 27 "inter/index-module/Chapter 3/Innards Element.w"
;
	IndexUtilities__extra_div_close(OUT, TL_IS_9635);
}

#line 132 "inter/index-module/Chapter 3/Innards Element.w"
int InnardsElement__uo_set_from(inter_package *pack, int way, inter_package *E) {
	switch (way) {
		case MAIN_TEXT_UO_ORIGIN:
			if (Metadata__read_optional_numeric(pack, TL_IS_9659)) return TRUE;
			break;
		case OPTIONS_FILE_UO_ORIGIN:
			if (Metadata__read_optional_numeric(pack, TL_IS_9660)) return TRUE;
			break;
		case EXTENSION_UO_ORIGIN: {
			inter_symbol *id = Metadata__optional_symbol(pack, TL_IS_9661);
			if (id) {
				inter_package *used_in_E = InterPackage__container(id->definition);
				if ((used_in_E) && (used_in_E == E)) return TRUE;
			}
			break;
		}
	}
	return FALSE;
}

#line 155 "inter/index-module/Chapter 3/Innards Element.w"
void InnardsElement__index_options_in_force_from(OUTPUT_STREAM, tree_inventory *inv,
	int way, inter_package *E, localisation_dictionary *LD) {
	int N = 0;
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->use_option_nodes) {
		inter_ti set = Metadata__read_numeric(pack, TL_IS_9662);
		inter_ti sfs = Metadata__read_numeric(pack, TL_IS_9663);
		if ((set) && (sfs == FALSE)) {
			if (InnardsElement__uo_set_from(pack, way, E)) {
				if (N++ == 0) 
{
#line 172 "inter/index-module/Chapter 3/Innards Element.w"
	HTML__open_indented_p(OUT, 2, "tight");
	HTML__begin_span(OUT, TL_IS_9664);
	switch (way) {
		case MAIN_TEXT_UO_ORIGIN:
			Localisation__roman(OUT, LD, TL_IS_9665);
			break;
		case OPTIONS_FILE_UO_ORIGIN:
			Localisation__roman(OUT, LD, TL_IS_9666);
			break;
		case EXTENSION_UO_ORIGIN:
			Localisation__roman_t(OUT, LD, TL_IS_9667,
				Metadata__optional_textual(E, TL_IS_9668));
			break;
	}
	WRITE(":");
	HTML__end_span(OUT);
	HTML_CLOSE("p");

}
#line 164 "inter/index-module/Chapter 3/Innards Element.w"
;
				
{
#line 191 "inter/index-module/Chapter 3/Innards Element.w"
	HTML__open_indented_p(OUT, 3, "tight");
	WRITE("Use %S", Metadata__optional_textual(pack, TL_IS_9669));
	int msv = (int) Metadata__read_optional_numeric(pack, TL_IS_9670);
	if (msv > 0) WRITE(" of at least %d", msv);
	int at = (int) Metadata__read_optional_numeric(pack, TL_IS_9671);
	if (at > 0) IndexUtilities__link(OUT, at);
	if (msv > 0) {
		WRITE("&nbsp;");
		TEMPORARY_TEXT(TEMP)
		WRITE_TO(TEMP, "Use %S of at least %d.",
			Metadata__optional_textual(pack, TL_IS_9672), 2*msv);
		PasteButtons__paste_text(OUT, TEMP);
		DISCARD_TEXT(TEMP)
		WRITE("&nbsp;");
		Localisation__italic(OUT, LD, TL_IS_9673);
	}
	HTML_CLOSE("p");

}
#line 165 "inter/index-module/Chapter 3/Innards Element.w"
;
			}
		}
	}
}

#line 6 "inter/index-module/Chapter 3/Lexicon Element.w"
void LexiconElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	IndexUtilities__anchor(OUT, TL_IS_9674);
	HTML_OPEN("p");
	HTML__begin_span(OUT, TL_IS_9675);
	Localisation__roman(OUT, LD, TL_IS_9676);
	HTML__end_span(OUT);
	HTML_CLOSE("p");
	IndexLexicon__listing(OUT, Indexing__get_lexicon(session), FALSE, LD);
}

#line 10 "inter/index-module/Chapter 3/Map Element.w"
void MapElement__render(OUTPUT_STREAM, index_session *session, int test_only) {
	int suppress_panel_changes = FALSE;
	localisation_dictionary *LD = Indexing__get_localisation(session);
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	SpatialMap__establish_spatial_coordinates(session);
	if (test_only) {
		SpatialMap__perform_map_internal_test(OUT, session);
	} else {
		HTMLMap__render_map_as_HTML(OUT, session);
		HTMLMap__add_region_key(OUT, session);
		MapElement__index_backdrop_further(OUT, NULL, 0, FALSE, 1, session);

		IndexUtilities__anchor(OUT, TL_IS_9677);
		int unruly = FALSE;
		
{
#line 32 "inter/index-module/Chapter 3/Map Element.w"
	faux_instance *I;
	LOOP_OVER_FAUX_INSTANCES(faux_set, I)
		if ((MapElement__no_detail_index(I)) || (FauxInstances__is_a_direction(I)))
			FauxInstances__increment_indexing_count(I);

}
#line 24 "inter/index-module/Chapter 3/Map Element.w"
;
		
{
#line 38 "inter/index-module/Chapter 3/Map Element.w"
	faux_instance *reg;
	LOOP_OVER_FAUX_INSTANCES(faux_set, reg)
		if (FauxInstances__is_a_region(reg)) {
			int subheaded = FALSE;
			FauxInstances__increment_indexing_count(reg);
			faux_instance *rm;
			LOOP_OVER_FAUX_ROOMS(faux_set, rm)
				if (FauxInstances__region_of(rm) == reg) {
					if (subheaded == FALSE) {
						
{
#line 97 "inter/index-module/Chapter 3/Map Element.w"
	if ((unruly) && (suppress_panel_changes == FALSE)) HTML_TAG("hr");
	unruly = TRUE;

}
#line 47 "inter/index-module/Chapter 3/Map Element.w"
;
						
{
#line 59 "inter/index-module/Chapter 3/Map Element.w"
	faux_instance *within = FauxInstances__region_of(reg);
	if (within)
		Localisation__bold_tt(OUT, LD, TL_IS_9678,
			FauxInstances__get_name(reg), FauxInstances__get_name(within));
	else
		Localisation__bold_t(OUT, LD, TL_IS_9679,
			FauxInstances__get_name(reg));

}
#line 48 "inter/index-module/Chapter 3/Map Element.w"
;
						MapElement__index_backdrop_further(OUT, reg, 0, FALSE, 2, session);
						HTML_OPEN("p");
						subheaded = TRUE;
					}
					HTMLMap__render_single_room_as_HTML(OUT, rm, session);
					FauxInstances__increment_indexing_count(rm);
				}
		}

}
#line 25 "inter/index-module/Chapter 3/Map Element.w"
;
		
{
#line 68 "inter/index-module/Chapter 3/Map Element.w"
	faux_instance *I;
	LOOP_OVER_FAUX_ROOMS(faux_set, I)
		if (FauxInstances__indexed_yet(I) == FALSE) {
			
{
#line 97 "inter/index-module/Chapter 3/Map Element.w"
	if ((unruly) && (suppress_panel_changes == FALSE)) HTML_TAG("hr");
	unruly = TRUE;

}
#line 71 "inter/index-module/Chapter 3/Map Element.w"
;
			HTMLMap__render_single_room_as_HTML(OUT, I, session);
		}

}
#line 26 "inter/index-module/Chapter 3/Map Element.w"
;
		
{
#line 81 "inter/index-module/Chapter 3/Map Element.w"
	int out_of_play_count = 0;
	faux_instance *I;
	LOOP_OVER_FAUX_INSTANCES(faux_set, I)
		if ((FauxInstances__indexed_yet(I) == FALSE) &&
			(FauxInstances__progenitor(I) == NULL)) {
			
{
#line 97 "inter/index-module/Chapter 3/Map Element.w"
	if ((unruly) && (suppress_panel_changes == FALSE)) HTML_TAG("hr");
	unruly = TRUE;

}
#line 86 "inter/index-module/Chapter 3/Map Element.w"
;
			if (++out_of_play_count == 1) {
				suppress_panel_changes = TRUE;
				Localisation__bold(OUT, LD, TL_IS_9680);
				HTML_TAG("br");
			}
			MapElement__index(OUT, I, 2, FALSE, session);
		}
	suppress_panel_changes = FALSE;

}
#line 27 "inter/index-module/Chapter 3/Map Element.w"
;
	}
}

#line 105 "inter/index-module/Chapter 3/Map Element.w"
void MapElement__index(OUTPUT_STREAM, faux_instance *I, int depth, int details,
	index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	if (depth == MAX_OBJECT_INDEX_DEPTH) internal_error("MAX_OBJECT_INDEX_DEPTH exceeded");
	if (I) {
		if (depth > NUMBER_CREATED(faux_instance) + 1) return; 
		FauxInstances__increment_indexing_count(I);
		if (FauxInstances__is_a_room(I)) IndexUtilities__set_room_being_indexed(I, session);
	}
	
{
#line 134 "inter/index-module/Chapter 3/Map Element.w"
	if (details) {
		HTML__open_indented_p(OUT, depth, "halftight");
		if (I != IndexUtilities__room_being_indexed(session))
			IndexUtilities__anchor(OUT, I->anchor_text);
	} else {
		#ifdef IF_MODULE
		if (I) MapElement__index_spatial_relationship(OUT, I, session);
		#endif
	}

}
#line 114 "inter/index-module/Chapter 3/Map Element.w"
;
	int xtra = -1;
	if (I) xtra = IndexUtilities__extra_ID(session);
	if (xtra >= 0) IndexUtilities__extra_link(OUT, xtra);
	
{
#line 148 "inter/index-module/Chapter 3/Map Element.w"
	
{
#line 151 "inter/index-module/Chapter 3/Map Element.w"
	TEMPORARY_TEXT(name)
	FauxInstances__write_name(name, I);
	if ((Str__len(name) == 0) && (I)) FauxInstances__write_kind(name, I);
	if (Str__len(name) == 0) {
		WRITE("nameless");
	} else {
		int embolden = details;
		if (FauxInstances__is_a_room(I)) embolden = TRUE;
		if (embolden) WRITE("<b>");
		WRITE("%S", name);
		if (embolden) WRITE("</b>");
		if (details) 
{
#line 166 "inter/index-module/Chapter 3/Map Element.w"
	if (I) {
		WRITE(", ");
		TEMPORARY_TEXT(whatever)
		FauxInstances__write_kind(whatever, I);
		Localisation__roman_t(OUT, LD, TL_IS_9683, whatever);
		DISCARD_TEXT(whatever)
	}

}
#line 162 "inter/index-module/Chapter 3/Map Element.w"
;
	}

}
#line 148 "inter/index-module/Chapter 3/Map Element.w"
;

}
#line 118 "inter/index-module/Chapter 3/Map Element.w"
;
	if (I) 
{
#line 175 "inter/index-module/Chapter 3/Map Element.w"
	if ((MapElement__annotate_door(OUT, I, session) == FALSE) &&
		(MapElement__annotate_player(OUT, I, session) == FALSE)) {
		if (FauxInstances__specify_kind(I)) {
			WRITE(" - <i>");
			FauxInstances__write_kind(OUT, I);
			WRITE("</i>");
		}
	}

}
#line 119 "inter/index-module/Chapter 3/Map Element.w"
;
	
{
#line 185 "inter/index-module/Chapter 3/Map Element.w"
	if (FauxInstances__created_at(I) > 0)
		IndexUtilities__link(OUT, FauxInstances__created_at(I));

}
#line 120 "inter/index-module/Chapter 3/Map Element.w"
;
	
{
#line 145 "inter/index-module/Chapter 3/Map Element.w"
	if (details) HTML_CLOSE("p");

}
#line 121 "inter/index-module/Chapter 3/Map Element.w"
;
	if (details) 
{
#line 196 "inter/index-module/Chapter 3/Map Element.w"
	HTML__open_indented_p(OUT, depth, "tight");
	text_stream *material =
		Metadata__optional_textual(I->package, TL_IS_9684);
	WRITE("%S", material);

}
#line 122 "inter/index-module/Chapter 3/Map Element.w"
;
	if (xtra >= 0) {
		IndexUtilities__extra_div_open(OUT, xtra, depth+1, TL_IS_9681);
		
{
#line 202 "inter/index-module/Chapter 3/Map Element.w"
	HTML__open_indented_p(OUT, 1, "tight");
	FauxInstances__write_kind_chain(OUT, I);
	if (FauxInstances__kind_set_at(I) > 0)
		IndexUtilities__link(OUT, FauxInstances__kind_set_at(I));
	WRITE(" &gt; <b>");
	FauxInstances__write_name(OUT, I);
	WRITE("</b>");
	HTML_CLOSE("p");

}
#line 125 "inter/index-module/Chapter 3/Map Element.w"
;
		
{
#line 212 "inter/index-module/Chapter 3/Map Element.w"
	text_stream *material =
		Metadata__optional_textual(I->package, TL_IS_9685);
	WRITE("%S", material);

}
#line 126 "inter/index-module/Chapter 3/Map Element.w"
;
		
{
#line 217 "inter/index-module/Chapter 3/Map Element.w"
	MapElement__add_room_to_World_index(OUT, I, session);
	MapElement__add_region_to_World_index(OUT, I);
	MapElement__add_to_World_index(OUT, I, session);

}
#line 127 "inter/index-module/Chapter 3/Map Element.w"
;
		IndexUtilities__extra_div_close(OUT, TL_IS_9682);
	}
	
{
#line 191 "inter/index-module/Chapter 3/Map Element.w"
	#ifdef IF_MODULE
	MapElement__index_object_further(OUT, I, depth, details, session);
	#endif

}
#line 130 "inter/index-module/Chapter 3/Map Element.w"
;
}

#line 224 "inter/index-module/Chapter 3/Map Element.w"
int MapElement__add_room_to_World_index(OUTPUT_STREAM, faux_instance *O,
	index_session *session) {
	if ((O) && (FauxInstances__is_a_room(O))) {
		SpatialMap__index_room_connections(OUT, O, session);
	}
	return FALSE;
}

#line 232 "inter/index-module/Chapter 3/Map Element.w"
int MapElement__add_region_to_World_index(OUTPUT_STREAM, faux_instance *O) {
	if ((O) && (FauxInstances__is_a_room(O))) {
		faux_instance *R = FauxInstances__region_of(O);
		if (R) HTMLMap__colour_chip(OUT, O, R, FauxInstances__region_set_at(O));
	}
	return FALSE;
}

#line 240 "inter/index-module/Chapter 3/Map Element.w"
int MapElement__annotate_player(OUTPUT_STREAM, faux_instance *I,
	index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	if (I == FauxInstances__start_room(session)) {
		WRITE(" - ");
		Localisation__italic(OUT, LD, TL_IS_9686);
		DocReferences__link(OUT, TL_IS_9687);
		return TRUE;
	}
	return FALSE;
}

#line 252 "inter/index-module/Chapter 3/Map Element.w"
int MapElement__annotate_door(OUTPUT_STREAM, faux_instance *O,
	index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	if ((O) && (FauxInstances__is_a_door(O))) {
		faux_instance *A = NULL, *B = NULL;
		FauxInstances__get_door_data(O, &A, &B);
		TEMPORARY_TEXT(to)
		faux_instance *X = A;
		if (A == IndexUtilities__room_being_indexed(session)) X = B;
		if (X == NULL) X = FauxInstances__other_side_of_door(O);
		if (X == NULL) WRITE_TO(to, "nowhere");
		else FauxInstances__write_name(to, X);
		WRITE(" - ");
		if ((A) && (B)) Localisation__italic_t(OUT, LD, TL_IS_9688, to);
		else Localisation__italic_t(OUT, LD, TL_IS_9689, to);
		DISCARD_TEXT(to)
		return TRUE;
	}
	return FALSE;
}

#line 274 "inter/index-module/Chapter 3/Map Element.w"
void MapElement__index_spatial_relationship(OUTPUT_STREAM, faux_instance *I,
	index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	text_stream *rel = NULL;
	faux_instance *P = FauxInstances__progenitor(I);
	if (P) {
		
		if (FauxInstances__is_a_supporter(P)) rel = TL_IS_9690;
		if (FauxInstances__is_a_person(P)) rel = TL_IS_9691;
		if (FauxInstances__is_a_part(I)) rel = TL_IS_9692;
		if (FauxInstances__is_worn(I)) rel = TL_IS_9693;
	}
	if (rel) {
		Localisation__italic(OUT, LD, rel);
		WRITE(" ");
	}
}

#line 296 "inter/index-module/Chapter 3/Map Element.w"
int MapElement__no_detail_index(faux_instance *I) {
	if (FauxInstances__is_a_part(I)) return TRUE;
	return FALSE;
}

#line 304 "inter/index-module/Chapter 3/Map Element.w"
void MapElement__index_object_further(OUTPUT_STREAM, faux_instance *I, int depth,
	int details, index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	if (depth > NUMBER_CREATED(faux_instance) + 1) return; 
	if (FauxInstances__incorp_child(I)) {
		faux_instance *I2 = FauxInstances__incorp_child(I);
		while (I2) {
			MapElement__index(OUT, I2, depth+1, details, session);
			I2 = FauxInstances__incorp_sibling(I2);
		}
	}
	if (FauxInstances__child(I))
		MapElement__index(OUT, FauxInstances__child(I), depth+1, details, session);
	if ((FauxInstances__is_a_room(I)) &&
		(FauxInstances__is_a_door(I) == FALSE)) {
		faux_instance *I2;
		LOOP_OVER_FAUX_INSTANCES(faux_set, I2) {
			if ((FauxInstances__is_a_door(I2)) && (FauxInstances__progenitor(I2) != I)) {
				faux_instance *A = NULL, *B = NULL;
				FauxInstances__get_door_data(I2, &A, &B);
				if (A == I) MapElement__index(OUT, I2, depth+1, details, session);
				if (B == I) MapElement__index(OUT, I2, depth+1, details, session);
			}
		}
	}
	MapElement__index_player_further(OUT, I, depth, details, session);
	MapElement__index_backdrop_further(OUT, I, depth, details, 0, session);

	if (FauxInstances__sibling(I))
		MapElement__index(OUT, FauxInstances__sibling(I), depth, details, session);
}

#line 339 "inter/index-module/Chapter 3/Map Element.w"
int MapElement__add_to_World_index(OUTPUT_STREAM, faux_instance *O,
	index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	if ((O) && (FauxInstances__is_a_thing(O))) {
		HTML__open_indented_p(OUT, 1, "tight");
		faux_instance *P = FauxInstances__progenitor(O);
		if (P) {
			Localisation__italic(OUT, LD, TL_IS_9694);
			WRITE(": ");
			text_stream *rel = TL_IS_9695;
			if (FauxInstances__is_a_supporter(P)) rel = TL_IS_9696;
			if (FauxInstances__is_a_person(P)) rel = TL_IS_9697;
			if (FauxInstances__is_a_part(O)) rel = TL_IS_9698;
			if (FauxInstances__is_worn(O)) rel = TL_IS_9699;
			TEMPORARY_TEXT(to)
			FauxInstances__write_name(to, P);
			Localisation__roman_t(OUT, LD, rel, to);
			WRITE(" ");
			DISCARD_TEXT(to)
			int at = FauxInstances__progenitor_set_at(O);
			if (at) IndexUtilities__link(OUT, at);

		}
		HTML_CLOSE("p");
	}
	return FALSE;
}

#line 367 "inter/index-module/Chapter 3/Map Element.w"
void MapElement__index_player_further(OUTPUT_STREAM, faux_instance *I, int depth,
	int details, index_session *session) {
	faux_instance *yourself = FauxInstances__yourself(session);
	if ((I == FauxInstances__start_room(session)) && (yourself) &&
		(FauxInstances__indexed_yet(yourself) == FALSE))
		MapElement__index(OUT, yourself, depth+1, details, session);
}

#line 375 "inter/index-module/Chapter 3/Map Element.w"
void MapElement__index_backdrop_further(OUTPUT_STREAM, faux_instance *loc, int depth,
	int details, int how, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	int discoveries = 0;
	faux_instance *bd;
	if (loc) {
		LOOP_OVER_LINKED_LIST(bd, faux_instance, loc->backdrop_presences) {
			if (++discoveries == 1) 
{
#line 397 "inter/index-module/Chapter 3/Map Element.w"
	switch (how) {
		case 1: HTML_OPEN("p");
				Localisation__bold(OUT, LD, TL_IS_9700);
				HTML_TAG("br"); break;
		case 2: HTML_TAG("br"); break;
	}

}
#line 383 "inter/index-module/Chapter 3/Map Element.w"
;
			MapElement__index(OUT, bd, depth+1, details, session);
		}
	} else {
		LOOP_OVER_FAUX_BACKDROPS(faux_set, bd)
			if (FauxInstances__is_everywhere(bd)) {
				if (++discoveries == 1) 
{
#line 397 "inter/index-module/Chapter 3/Map Element.w"
	switch (how) {
		case 1: HTML_OPEN("p");
				Localisation__bold(OUT, LD, TL_IS_9700);
				HTML_TAG("br"); break;
		case 2: HTML_TAG("br"); break;
	}

}
#line 389 "inter/index-module/Chapter 3/Map Element.w"
;
				MapElement__index(OUT, bd, depth+1, details, session);
			}
	}
	if (discoveries > 0) 
{
#line 405 "inter/index-module/Chapter 3/Map Element.w"
	switch (how) {
		case 1: HTML_CLOSE("p"); HTML_TAG("hr"); HTML_OPEN("p"); break;
		case 2: break;
	}

}
#line 393 "inter/index-module/Chapter 3/Map Element.w"
;
}

#line 6 "inter/index-module/Chapter 3/Phrasebook Element.w"
void PhrasebookElement__render(OUTPUT_STREAM, index_session *session) {
	inter_tree *I = Indexing__get_tree(session);
	inter_package *pack = InterPackage__from_URL(I, TL_IS_9701);
	for (int pass = 1; pass <= 2; pass++) {
		int grand_c = 0;
		inter_package *sh_pack;
		LOOP_THROUGH_SUBPACKAGES(sh_pack, pack, TL_IS_9702) {
			if (pass == 2) HTML_TAG("hr");
			HTML_OPEN_WITH("p", "class=\"in1\"");
			WRITE("<b>%S</b>", Metadata__required_textual(sh_pack, TL_IS_9703));
			HTML_CLOSE("p");
			int c = 0;
			inter_package *h_pack;
			LOOP_THROUGH_SUBPACKAGES(h_pack, sh_pack, TL_IS_9704) {
				c++; grand_c++;
				if ((pass == 1) && (c > 1)) WRITE(", ");
				if (pass == 2) {
					IndexUtilities__anchor_numbered(OUT, grand_c);
					HTML_OPEN_WITH("p", "class=\"in2\"");
					WRITE("<b>");
				}
				WRITE("%S", Metadata__required_textual(h_pack, TL_IS_9705));
				if (pass == 1) IndexUtilities__below_link_numbered(OUT, grand_c);
				if (pass == 2) {
					WRITE("</b>");
					HTML_CLOSE("p");
				}
				if (pass == 2) {
					inter_package *entry_pack;
					LOOP_THROUGH_SUBPACKAGES(entry_pack, h_pack, TL_IS_9706)
						WRITE("%S", Metadata__required_textual(entry_pack, TL_IS_9707));
				}
			}
		}
	}
}

#line 13 "inter/index-module/Chapter 3/Plot Element.w"
void PlotElement__render(OUTPUT_STREAM, index_session *session) {
	tree_inventory *inv = Indexing__get_inventory(session);
	inter_tree *I = Indexing__get_tree(session);
	localisation_dictionary *LD = Indexing__get_localisation(session);
	linked_list *L = Indexing__get_list_of_scenes(session);
	
{
#line 32 "inter/index-module/Chapter 3/Plot Element.w"
	simplified_scene *ssc;
	LOOP_OVER_LINKED_LIST(ssc, simplified_scene, L)
		ssc->indexed_already = FALSE;
	LOOP_OVER_LINKED_LIST(ssc, simplified_scene, L)
		if ((FauxScenes__starts_at_start_of_play(ssc)) || (FauxScenes__is_entire_game(ssc)))
			PlotElement__index_from_scene(OUT, ssc, 0, START_OF_PLAY_END, NULL, session);
	LOOP_OVER_LINKED_LIST(ssc, simplified_scene, L)
		if ((FauxScenes__starts_on_condition(ssc)) && (FauxScenes__is_entire_game(ssc) == FALSE))
			PlotElement__index_from_scene(OUT, ssc, 0, START_OF_PLAY_END, NULL, session);
	LOOP_OVER_LINKED_LIST(ssc, simplified_scene, L)
		if (ssc->indexed_already == FALSE)
			PlotElement__index_from_scene(OUT, ssc, 0, NEVER_HAPPENS_END, NULL, session);

}
#line 18 "inter/index-module/Chapter 3/Plot Element.w"
;
	
{
#line 46 "inter/index-module/Chapter 3/Plot Element.w"
	HTML_OPEN("p");
	Localisation__italic(OUT, LD, TL_IS_9708);
	WRITE(": ");
	PlotElement__scene_icon_legend(OUT, "WPB", LD, TL_IS_9709);
	WRITE("; ");
	PlotElement__scene_icon_legend(OUT, "WhenC", LD, TL_IS_9710);
	WRITE("; ");
	PlotElement__scene_icon_legend(OUT, "Segue", LD, TL_IS_9711);
	WRITE("; ");
	PlotElement__scene_icon_legend(OUT, "Simul", LD, TL_IS_9712);
	WRITE("; ");
	PlotElement__scene_icon_legend(OUT, "WNever", LD, TL_IS_9713);
	WRITE("; ");
	PlotElement__scene_icon_legend(OUT, "ENever", LD, TL_IS_9714);
	WRITE("; ");
	PlotElement__scene_icon_legend(OUT, "Recurring", LD, TL_IS_9715);
	WRITE(". ");
	Localisation__italic(OUT, LD, TL_IS_9716);
	HTML_CLOSE("p");

}
#line 19 "inter/index-module/Chapter 3/Plot Element.w"
;
	
{
#line 67 "inter/index-module/Chapter 3/Plot Element.w"
	IndexUtilities__anchor(OUT, TL_IS_9717);
	simplified_scene *ssc;
	LOOP_OVER_LINKED_LIST(ssc, simplified_scene, L) {
		HTML_TAG("hr");
		
{
#line 79 "inter/index-module/Chapter 3/Plot Element.w"
	
{
#line 93 "inter/index-module/Chapter 3/Plot Element.w"
	HTML__open_indented_p(OUT, 1, "hanging");
	IndexUtilities__anchor_numbered(OUT, ssc->allocation_id);
	Localisation__bold_t(OUT, LD, TL_IS_9718,
		Metadata__required_textual(ssc->pack, TL_IS_9719));
	IndexUtilities__link_package(OUT, ssc->pack);
	if (FauxScenes__recurs(ssc)) {
		WRITE("&nbsp;&nbsp;");
		Localisation__italic(OUT, LD, TL_IS_9720);
	}
	HTML_CLOSE("p");

}
#line 79 "inter/index-module/Chapter 3/Plot Element.w"
;
	if (FauxScenes__is_entire_game(ssc)) 
{
#line 105 "inter/index-module/Chapter 3/Plot Element.w"
	HTML__open_indented_p(OUT, 1, "tight");
	Localisation__roman(OUT, LD, TL_IS_9721);
	HTML_CLOSE("p");

}
#line 80 "inter/index-module/Chapter 3/Plot Element.w"
;

	for (int end=0; end<FauxScenes__no_ends(ssc); end++) {
		if ((end == 1) && (FauxScenes__no_ends(ssc) > 2) &&
			(FauxScenes__has_anchor_condition(ssc->ends[1]) == FALSE) &&
			(ssc->ends[1]->anchor_connectors==NULL))
			continue;
		
{
#line 128 "inter/index-module/Chapter 3/Plot Element.w"
	HTML__open_indented_p(OUT, 1, "hanging");
	if (end == 0) Localisation__italic(OUT, LD, TL_IS_9725);
	if (end == 1) Localisation__italic(OUT, LD, TL_IS_9726);
	if (end >= 2) Localisation__italic_t(OUT, LD, TL_IS_9727,
		FauxScenes__end_name(ssc->ends[end]));
	WRITE(" ");
	int count = 0;
	
{
#line 142 "inter/index-module/Chapter 3/Plot Element.w"
	if ((end==0) && (FauxScenes__starts_at_start_of_play(ssc))) {
		if (count > 0) {
			HTML_TAG("br");
			Localisation__italic(OUT, LD, TL_IS_9729);
			WRITE(" ");
		}
		WRITE("<b>play begins</b>");
		count++;
	}

}
#line 135 "inter/index-module/Chapter 3/Plot Element.w"
;
	
{
#line 153 "inter/index-module/Chapter 3/Plot Element.w"
	if (FauxScenes__has_anchor_condition(ssc->ends[end])) {
		if (count > 0) {
			HTML_TAG("br");
			Localisation__italic(OUT, LD, TL_IS_9730);
			WRITE(" ");
		}
		WRITE("%S", FauxScenes__anchor_condition(ssc->ends[end]));
		int at = FauxScenes__anchor_condition_set_at(ssc->ends[end]);
		if (at > 0) IndexUtilities__link(OUT, at);
		count++;
	}

}
#line 136 "inter/index-module/Chapter 3/Plot Element.w"
;
	
{
#line 166 "inter/index-module/Chapter 3/Plot Element.w"
	for (simplified_connector *scon = ssc->ends[end]->anchor_connectors; scon;
		scon=scon->next) {
		if (count > 0) {
			HTML_TAG("br");
			Localisation__italic(OUT, LD, TL_IS_9731);
			WRITE(" ");
		}
		simplified_scene *to_ssc = FauxScenes__connects_to(scon, session);
		text_stream *NW = FauxScenes__scene_name(to_ssc);
		WRITE("<b>%S</b> <i>%s</i>", NW,
			(FauxScenes__scon_end(scon)==0)?"begins":"ends");
		if (FauxScenes__scon_end(scon) >= 2)
			WRITE(" %S", FauxScenes__end_name(to_ssc->ends[FauxScenes__scon_end(scon)]));
		IndexUtilities__link(OUT, FauxScenes__scon_at(scon));
		count++;
	}

}
#line 137 "inter/index-module/Chapter 3/Plot Element.w"
;
	if (count == 0) Localisation__bold(OUT, LD, TL_IS_9728);
	HTML_CLOSE("p");

}
#line 87 "inter/index-module/Chapter 3/Plot Element.w"
;
		
{
#line 184 "inter/index-module/Chapter 3/Plot Element.w"
	inter_symbol *rb = FauxScenes__end_rulebook(ssc->ends[end]);
	inter_package *rb_pack = InterPackage__container(rb->definition);
	if (IndexRules__is_empty(I, rb_pack) == FALSE) {
		HTML__open_indented_p(OUT, 1, "hanging");
		Localisation__italic(OUT, LD, TL_IS_9732);
		WRITE(":"); HTML_CLOSE("p");
		IndexRules__rulebook_list(OUT, I, rb_pack, TL_IS_9733,
			IndexRules__no_rule_context(), session);
	}

}
#line 88 "inter/index-module/Chapter 3/Plot Element.w"
;
		if (end == 0) 
{
#line 110 "inter/index-module/Chapter 3/Plot Element.w"
	int rbc = 0;
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->rulebook_nodes)
		if (IndexRules__is_contextually_empty(I, pack,
			IndexRules__scene_context(ssc)) == FALSE) {
			if (rbc++ == 0) {
				HTML__open_indented_p(OUT, 1, "hanging");
				Localisation__italic(OUT, LD, TL_IS_9722);
				HTML_CLOSE("p");
			}
			HTML__open_indented_p(OUT, 2, "hanging");
			WRITE("<i>%S</i>", Metadata__required_textual(pack, TL_IS_9723));
			HTML_CLOSE("p");
			IndexRules__rulebook_list(OUT, I, pack, TL_IS_9724,
				IndexRules__scene_context(ssc), session);
		}

}
#line 89 "inter/index-module/Chapter 3/Plot Element.w"
;
	}

}
#line 71 "inter/index-module/Chapter 3/Plot Element.w"
;
	}

}
#line 20 "inter/index-module/Chapter 3/Plot Element.w"
;
}

#line 210 "inter/index-module/Chapter 3/Plot Element.w"
void PlotElement__index_from_scene(OUTPUT_STREAM, simplified_scene *ssc, int depth,
	int end, simplified_scene *sc_from, index_session *session) {
	linked_list *L = Indexing__get_list_of_scenes(session);
	HTML__open_indented_p(OUT, depth+1, "tight");
	
{
#line 227 "inter/index-module/Chapter 3/Plot Element.w"
	switch(end) {
		case 0: PlotElement__scene_icon(OUT, "Simul"); break;
		case 1: PlotElement__scene_icon(OUT, "Segue"); break;
		case START_OF_PLAY_END: break;
		case NEVER_HAPPENS_END: PlotElement__scene_icon(OUT, "WNever"); break;
		default:
			PlotElement__scene_icon(OUT, "Segue");
			WRITE("[ends %S]&nbsp;", FauxScenes__end_name(sc_from->ends[end])); break;
	}
	if ((ssc->indexed_already == FALSE) || (depth == 0)) {
		if (FauxScenes__is_entire_game(ssc)) PlotElement__scene_icon(OUT, "WPB");
		else if (FauxScenes__starts_on_condition(ssc)) PlotElement__scene_icon(OUT, "WhenC");
		if (FauxScenes__starts_at_start_of_play(ssc)) PlotElement__scene_icon(OUT, "WPB");
	}

}
#line 214 "inter/index-module/Chapter 3/Plot Element.w"
;
	
{
#line 243 "inter/index-module/Chapter 3/Plot Element.w"
	if (ssc->indexed_already) WRITE("<i>");
	WRITE("%S", Metadata__required_textual(ssc->pack, TL_IS_9734));
	if (ssc->indexed_already) WRITE("</i>");
	else IndexUtilities__below_link_numbered(OUT, ssc->allocation_id);

}
#line 215 "inter/index-module/Chapter 3/Plot Element.w"
;
	if (ssc->indexed_already == FALSE) {
		
{
#line 249 "inter/index-module/Chapter 3/Plot Element.w"
	if (FauxScenes__never_ends(ssc))
		PlotElement__scene_icon_append(OUT, "ENever");

}
#line 217 "inter/index-module/Chapter 3/Plot Element.w"
;
		
{
#line 253 "inter/index-module/Chapter 3/Plot Element.w"
	if (FauxScenes__recurs(ssc))
		PlotElement__scene_icon_append(OUT, "Recurring");

}
#line 218 "inter/index-module/Chapter 3/Plot Element.w"
;
	}
	HTML_CLOSE("p");
	if (ssc->indexed_already) return;
	ssc->indexed_already = TRUE;
	
{
#line 262 "inter/index-module/Chapter 3/Plot Element.w"
	simplified_scene *ssc2;
	LOOP_OVER_LINKED_LIST(ssc2, simplified_scene, L)
		for (simplified_connector *scon = ssc2->ends[0]->anchor_connectors; scon; scon=scon->next)
			if ((FauxScenes__connects_to(scon, session) == ssc) && (FauxScenes__scon_end(scon) >= 1))
				PlotElement__index_from_scene(OUT, ssc2, depth + 1, FauxScenes__scon_end(scon), ssc, session);
	LOOP_OVER_LINKED_LIST(ssc2, simplified_scene, L)
		for (simplified_connector *scon = ssc2->ends[0]->anchor_connectors; scon; scon=scon->next)
			if ((FauxScenes__connects_to(scon, session) == ssc) && (FauxScenes__scon_end(scon) == 0))
				PlotElement__index_from_scene(OUT, ssc2, depth, FauxScenes__scon_end(scon), ssc, session);

}
#line 223 "inter/index-module/Chapter 3/Plot Element.w"
;
}

#line 275 "inter/index-module/Chapter 3/Plot Element.w"
void PlotElement__scene_icon(OUTPUT_STREAM, char *si) {
	PlotElement__scene_icon_unspaced(OUT, si); WRITE("&nbsp;&nbsp;");
}

#line 279 "inter/index-module/Chapter 3/Plot Element.w"
void PlotElement__scene_icon_append(OUTPUT_STREAM, char *si) {
	WRITE("&nbsp;&nbsp;"); PlotElement__scene_icon_unspaced(OUT, si);
}

#line 283 "inter/index-module/Chapter 3/Plot Element.w"
void PlotElement__scene_icon_legend(OUTPUT_STREAM, char *si, localisation_dictionary *LD,
	text_stream *gloss) {
	PlotElement__scene_icon_unspaced(OUT, si);
	WRITE("&nbsp;");
	Localisation__italic(OUT, LD, gloss);
}

#line 290 "inter/index-module/Chapter 3/Plot Element.w"
void PlotElement__scene_icon_unspaced(OUTPUT_STREAM, char *si) {
	HTML_TAG_WITH("img", "border=0 src=inform:/scene_icons/%s.png", si);
}

#line 8 "inter/index-module/Chapter 3/Relations Element.w"
void RelationsElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->relation_nodes, MakeSynopticModuleStage__module_order);

	HTML_OPEN("p");
	HTML__begin_plain_html_table(OUT);
	HTML__first_html_column(OUT, 0);
	Localisation__italic(OUT, LD, TL_IS_9735);
	HTML__next_html_column(OUT, 0);
	Localisation__italic(OUT, LD, TL_IS_9736);
	HTML__next_html_column(OUT, 0);
	Localisation__italic(OUT, LD, TL_IS_9737);
	HTML__next_html_column(OUT, 0);
	Localisation__italic(OUT, LD, TL_IS_9738);
	HTML__end_html_row(OUT);
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->relation_nodes) {
		text_stream *name = Metadata__optional_textual(pack, TL_IS_9739);
		text_stream *type = Metadata__optional_textual(pack, TL_IS_9740);
		if ((Str__len(type) == 0) || (Str__len(name) == 0)) continue;
		HTML__first_html_column(OUT, 0);
		WRITE("%S", name);
		IndexUtilities__link_package(OUT, pack);
		HTML__next_html_column(OUT, 0);
		if (Str__len(type) > 0) WRITE("%S", type); else WRITE("--");
		HTML__next_html_column(OUT, 0);
		text_stream *term0 = Metadata__optional_textual(pack, TL_IS_9741);
		if (Str__len(term0) > 0) WRITE("%S", term0); else WRITE("--");
		HTML__next_html_column(OUT, 0);
		text_stream *term1 = Metadata__optional_textual(pack, TL_IS_9742);
		if (Str__len(term1) > 0) WRITE("%S", term1); else WRITE("--");
		HTML__end_html_row(OUT);
	}
	HTML__end_html_table(OUT);
	HTML_CLOSE("p");
}

#line 8 "inter/index-module/Chapter 3/Rules for Scenes Element.w"
void RulesForScenesElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->rulebook_nodes, MakeSynopticModuleStage__module_order);

	HTML_OPEN("p");
	Localisation__bold(OUT, LD, TL_IS_9743);
	HTML_CLOSE("p");

	IndexRules__rulebook_box(OUT, inv, TL_IS_9744, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9745), NULL, 1, FALSE, session);

	HTML_OPEN("p");
	IndexUtilities__anchor(OUT, TL_IS_9746);
	Localisation__bold(OUT, LD, TL_IS_9747);
	HTML_CLOSE("p");

	IndexRules__rulebook_box(OUT, inv, TL_IS_9748, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9749), NULL, 1, FALSE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9750, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9751), NULL, 1, FALSE, session);
}

#line 9 "inter/index-module/Chapter 3/Standards Element.w"
void StandardsElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->rulebook_nodes, MakeSynopticModuleStage__module_order);
	InterNodeList__array_sort(inv->activity_nodes, MakeSynopticModuleStage__module_order);

	
{
#line 93 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9813, TL_IS_9814);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9815, TL_IS_9816,
		IndexRules__find_rulebook(inv, TL_IS_9817), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9818, TL_IS_9819,
		IndexRules__find_rulebook(inv, TL_IS_9820), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9821, TL_IS_9822,
		IndexRules__find_rulebook(inv, TL_IS_9823), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9824, TL_IS_9825,
		IndexRules__find_rulebook(inv, TL_IS_9826), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9827, NULL, NULL,
		Localisation__read(LD, TL_IS_9828), 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9829, NULL, NULL,
		Localisation__read(LD, TL_IS_9830), 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9831, TL_IS_9832,
		IndexRules__find_rulebook(inv, TL_IS_9833), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9834, NULL, NULL,
		Localisation__read(LD, TL_IS_9835), 1, TRUE, session);

}
#line 15 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 67 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9787, TL_IS_9788);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9789, TL_IS_9790,
		IndexRules__find_rulebook(inv, TL_IS_9791), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9792, TL_IS_9793,
		IndexRules__find_rulebook(inv, TL_IS_9794), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9795, TL_IS_9796,
		IndexRules__find_rulebook(inv, TL_IS_9797), NULL, 1, TRUE, session);

}
#line 16 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 77 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9798, TL_IS_9799);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9800, TL_IS_9801,
		IndexRules__find_rulebook(inv, TL_IS_9802), NULL, 1, TRUE, session);
	StandardsElement__activity(OUT, inv, TL_IS_9803, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9804, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9805, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9806, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9807, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9808, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9809, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9810, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9811, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9812, 1, session);

}
#line 17 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 147 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9865, TL_IS_9866);
	StandardsElement__activity(OUT, inv, TL_IS_9867, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9868, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9869, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9870, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9871, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9872, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9873, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9874, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9875, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9876, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9877, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9878, 1, session);

}
#line 18 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 128 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9847, TL_IS_9848);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9849, TL_IS_9850,
		IndexRules__find_rulebook(inv, TL_IS_9851), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9852, TL_IS_9853,
		IndexRules__find_rulebook(inv, TL_IS_9854), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9855, TL_IS_9856,
		IndexRules__find_rulebook(inv, TL_IS_9857), NULL, 1, TRUE, session);

}
#line 19 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 138 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9858, TL_IS_9859);
	StandardsElement__activity(OUT, inv, TL_IS_9860, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9861, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9862, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9863, 1, session);
	StandardsElement__activity(OUT, inv, TL_IS_9864, 1, session);

}
#line 20 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 28 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9752, TL_IS_9753);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9754, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9755), NULL, 1, TRUE, session);
	StandardsElement__activity(OUT, inv, TL_IS_9756, 2, session);
	StandardsElement__activity(OUT, inv, TL_IS_9757, 2, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9758, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9759), NULL, 1, TRUE, session);
	StandardsElement__activity(OUT, inv, TL_IS_9760, 2, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9761, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9762), NULL, 1, TRUE, session);
	StandardsElement__activity(OUT, inv, TL_IS_9763, 2, session);
	StandardsElement__activity(OUT, inv, TL_IS_9764, 2, session);
	StandardsElement__activity(OUT, inv, TL_IS_9765, 2, session);

}
#line 21 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 44 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9766, TL_IS_9767);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9768, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9769), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9770, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9771), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9772, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9773), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9774, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9775), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9776, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9777), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9778, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9779), NULL, 1, TRUE, session);
	StandardsElement__activity(OUT, inv, TL_IS_9780, 1, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9781, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9782), NULL, 2, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9783, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9784), NULL, 3, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9785, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9786), NULL, 1, TRUE, session);

}
#line 22 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 113 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9836, TL_IS_9837);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9838, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9839), NULL, 1, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9840, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9841), NULL, 2, TRUE, session);
	IndexRules__rulebook_box(OUT, inv, TL_IS_9842, NULL,
		IndexRules__find_rulebook(inv, TL_IS_9843), NULL, 3, TRUE, session);

}
#line 23 "inter/index-module/Chapter 3/Standards Element.w"
;
	
{
#line 123 "inter/index-module/Chapter 3/Standards Element.w"
	StandardsElement__subhead(OUT, LD,
		TL_IS_9844, TL_IS_9845);
	StandardsElement__activity(OUT, inv, TL_IS_9846, 1, session);

}
#line 24 "inter/index-module/Chapter 3/Standards Element.w"
;
}

#line 163 "inter/index-module/Chapter 3/Standards Element.w"
void StandardsElement__subhead(OUTPUT_STREAM, localisation_dictionary *LD,
	text_stream *heading_key, text_stream *rubric_key) {
	HTML_OPEN("p"); Localisation__bold(OUT, LD, heading_key); HTML_CLOSE("p");
	HTML_OPEN("p"); Localisation__roman(OUT, LD, rubric_key); HTML_CLOSE("p");
}

#line 169 "inter/index-module/Chapter 3/Standards Element.w"
void StandardsElement__activity(OUTPUT_STREAM, tree_inventory *inv, text_stream *id,
	int indent, index_session *session) {
	inter_package *av = IndexRules__find_activity(inv, id);
	if (av) IndexRules__activity_box(OUT, inv->of_tree, av, indent, session);
}

#line 10 "inter/index-module/Chapter 3/Tables Element.w"
void TablesElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->table_nodes, MakeSynopticModuleStage__category_order);

	inter_package *current_mod = NULL; int mc = 0, first_ext = TRUE;
	inter_ti cat = 1, open_cat = 0;
	for (inter_ti with_cat = 1; with_cat <= 3; with_cat++) {
		inter_package *table_pack;
		LOOP_OVER_INVENTORY_PACKAGES(table_pack, i, inv->table_nodes) {
			inter_package *mod = MakeSynopticModuleStage__module_containing(table_pack->package_head);
			if (mod) {
				cat = Metadata__read_optional_numeric(mod, TL_IS_9879);
				if (cat == with_cat) {
					if ((mc == 0) || (mod != current_mod)) {
						
{
#line 61 "inter/index-module/Chapter 3/Tables Element.w"
	if (mc > 0) {
		HTML__end_html_table(OUT);
		if (open_cat > 1) IndexUtilities__extra_div_close(OUT, TL_IS_9884);
	}

}
#line 25 "inter/index-module/Chapter 3/Tables Element.w"
;
						mc++; current_mod = mod;
						
{
#line 43 "inter/index-module/Chapter 3/Tables Element.w"
	if (cat > 1) {
		if (first_ext) {
			HTML_OPEN("p");
			IndexUtilities__extra_link(OUT, 2);
			if (mc > 1) Localisation__roman(OUT, LD, TL_IS_9880);
			else Localisation__roman(OUT, LD, TL_IS_9881);
			HTML_CLOSE("p");
			first_ext = FALSE;
		}
		IndexUtilities__extra_div_open(OUT, 2, 1, TL_IS_9882);
		HTML_OPEN("p");
		WRITE("<i>%S</i>", Metadata__required_textual(mod, TL_IS_9883));
		HTML_CLOSE("p");
	}
	open_cat = cat;
	HTML__begin_plain_html_table(OUT);

}
#line 27 "inter/index-module/Chapter 3/Tables Element.w"
;
					}
					
{
#line 67 "inter/index-module/Chapter 3/Tables Element.w"
	int defines = (int) Metadata__read_optional_numeric(table_pack, TL_IS_9885);
	
{
#line 77 "inter/index-module/Chapter 3/Tables Element.w"
	HTML__first_html_column_spaced(OUT, 0);
	
{
#line 84 "inter/index-module/Chapter 3/Tables Element.w"
	WRITE("<b>%S</b>", Metadata__required_textual(table_pack, TL_IS_9887));
	int ntc = 0;
	inter_package *cont_pack;
	LOOP_THROUGH_SUBPACKAGES(cont_pack, table_pack, TL_IS_9888) {
		if (ntc++ > 0) WRITE(" +");
		IndexUtilities__link_package(OUT, cont_pack);
	}

}
#line 78 "inter/index-module/Chapter 3/Tables Element.w"
;
	HTML__next_html_column_spaced(OUT, 0);
	
{
#line 93 "inter/index-module/Chapter 3/Tables Element.w"
	int nc = InterTree__no_subpackages(table_pack, TL_IS_9889);
	int nr = (int) Metadata__read_numeric(table_pack, TL_IS_9890);
	int nb = (int) Metadata__read_numeric(table_pack, TL_IS_9891);
	text_stream *for_each = Metadata__optional_textual(table_pack, TL_IS_9892);

	WRITE("<i>");
	HTML__begin_span(OUT, TL_IS_9893);
	if (defines) {
		if (nr == 1) Localisation__roman_i(OUT, LD, TL_IS_9894, nr);
		else Localisation__roman_i(OUT, LD, TL_IS_9895, nr);
	} else {
		if (nc == 1) Localisation__roman_i(OUT, LD, TL_IS_9896, nc);
		else Localisation__roman_i(OUT, LD, TL_IS_9897, nc);
		WRITE(" x ");
		if (nr == 1) Localisation__roman_i(OUT, LD, TL_IS_9898, nr);
		else Localisation__roman_i(OUT, LD, TL_IS_9899, nr);
	}
	if (nb > 0) {
		WRITE(" (");
		Localisation__roman_i(OUT, LD, TL_IS_9900, nb);
		if (Str__len(for_each) > 0) {
			WRITE(", ");
			Localisation__roman_t(OUT, LD, TL_IS_9901, for_each);
		}
		WRITE(")");
	}
	HTML__end_span(OUT);
	WRITE("</i>");

}
#line 80 "inter/index-module/Chapter 3/Tables Element.w"
;
	HTML__end_html_row(OUT);

}
#line 68 "inter/index-module/Chapter 3/Tables Element.w"
;
	int col = 0;
	inter_package *usage_pack;
	LOOP_THROUGH_SUBPACKAGES(usage_pack, table_pack, TL_IS_9886) {
		
{
#line 123 "inter/index-module/Chapter 3/Tables Element.w"
	inter_tree_node *ID = Synoptic__get_definition(usage_pack, TL_IS_9902);
	inter_symbol *id_s = NULL;
	inter_pair val = ConstantInstruction__constant(ID);
	if (InterValuePairs__is_symbolic(val))
		id_s = InterValuePairs__to_symbol_in(val, usage_pack);
	if (id_s == NULL) internal_error("column_identity not specified");
	inter_package *col_pack = InterPackage__container(id_s->definition);
	HTML__first_html_column(OUT, 0);
	WRITE("&nbsp;&nbsp;");
	Localisation__roman_i(OUT, LD, TL_IS_9903, col+1);
	WRITE(":&nbsp;&nbsp;");
	
{
#line 140 "inter/index-module/Chapter 3/Tables Element.w"
	text_stream *CW = Metadata__optional_textual(col_pack, TL_IS_9904);
	if ((defines) && (col == 0)) {
		WRITE("%S", Metadata__optional_textual(table_pack, TL_IS_9905));
		int at = (int) Metadata__read_optional_numeric(table_pack, TL_IS_9906);
		IndexUtilities__link(OUT, at);
	} else {
		if (defines) {
			Localisation__italic(OUT, LD, TL_IS_9907);
			WRITE(" ");
		}
		WRITE("%S&nbsp;", CW);
		TEMPORARY_TEXT(TEMP)
		if (defines) WRITE_TO(TEMP, "%S", CW);
		else Localisation__roman_t(TEMP, LD, TL_IS_9908, CW);
		PasteButtons__paste_text(OUT, TEMP);
		DISCARD_TEXT(TEMP)
	}

}
#line 134 "inter/index-module/Chapter 3/Tables Element.w"
;
	HTML__next_html_column(OUT, 0);
	
{
#line 159 "inter/index-module/Chapter 3/Tables Element.w"
	if ((defines) && (col == 0)) {
		Localisation__italic(OUT, LD, TL_IS_9909);
	} else if (defines) {
		Localisation__roman_t(OUT, LD, TL_IS_9910,
			Metadata__optional_textual(col_pack, TL_IS_9911));
	} else {
		Localisation__roman_t(OUT, LD, TL_IS_9912,
			Metadata__optional_textual(col_pack, TL_IS_9913));
	}

}
#line 136 "inter/index-module/Chapter 3/Tables Element.w"
;
	HTML__end_html_row(OUT);

}
#line 72 "inter/index-module/Chapter 3/Tables Element.w"
;
		col++;
	}

}
#line 29 "inter/index-module/Chapter 3/Tables Element.w"
;
				}
			}
		}
	}
	
{
#line 61 "inter/index-module/Chapter 3/Tables Element.w"
	if (mc > 0) {
		HTML__end_html_table(OUT);
		if (open_cat > 1) IndexUtilities__extra_div_close(OUT, TL_IS_9884);
	}

}
#line 34 "inter/index-module/Chapter 3/Tables Element.w"
;
}

#line 6 "inter/index-module/Chapter 3/Tokens Element.w"
void TokensElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9914);
	HTML_CLOSE("p");
	HTML_OPEN("p");
	Localisation__roman(OUT, LD, TL_IS_9915);
	HTML_CLOSE("p");
	inter_tree *I = Indexing__get_tree(session);

	TokensElement__token(OUT, I, "anybody", NULL, TL_IS_9916, TL_IS_9917, NULL, LD);
	TokensElement__token(OUT, I, "anyone", NULL, TL_IS_9918, TL_IS_9919, NULL, LD);
	TokensElement__token(OUT, I, "anything", NULL, TL_IS_9920, TL_IS_9921, NULL, LD);
	TokensElement__token(OUT, I, "other things", NULL, TL_IS_9922, NULL, NULL, LD);
	TokensElement__token(OUT, I, "somebody", NULL, TL_IS_9923, TL_IS_9924, NULL, LD);
	TokensElement__token(OUT, I, "someone", NULL, TL_IS_9925, NULL, NULL, LD);
	TokensElement__token(OUT, I, "something", NULL, TL_IS_9926, NULL,
		TL_IS_9927, LD);
	TokensElement__token(OUT, I, "something preferably held", NULL, TL_IS_9928, NULL, NULL, LD);
	TokensElement__token(OUT, I, "text", NULL, TL_IS_9929, NULL, NULL, LD);
	TokensElement__token(OUT, I, "things", NULL, TL_IS_9930, NULL, NULL, LD);
	TokensElement__token(OUT, I, "things inside", NULL, TL_IS_9931, NULL, NULL, LD);
	TokensElement__token(OUT, I, "things preferably held", NULL, TL_IS_9932, NULL, NULL, LD);

	inter_package *pack = InterPackage__from_URL(I, TL_IS_9933);
	inter_package *cg_pack;
	LOOP_THROUGH_SUBPACKAGES(cg_pack, pack, TL_IS_9934)
		if (Metadata__read_optional_numeric(cg_pack, TL_IS_9935))
			TokensElement__token(OUT, I, NULL, cg_pack, NULL, NULL, NULL, LD);
}

#line 42 "inter/index-module/Chapter 3/Tokens Element.w"
void TokensElement__token(OUTPUT_STREAM, inter_tree *I, char *special,
	inter_package *cg_pack, text_stream *doc_ref, text_stream *same_as,
	text_stream *additional, localisation_dictionary *LD) {
	HTML__open_indented_p(OUT, 1, "tight");
	WRITE("\"[");
	if (special) WRITE("%s", special);
	else if (cg_pack) WRITE("%S", Metadata__optional_textual(cg_pack, TL_IS_9936));
	WRITE("]\"");
	if (cg_pack) IndexUtilities__link_package(OUT, cg_pack);
	if (Str__len(doc_ref) > 0) DocReferences__link(OUT, doc_ref);
	if (Str__len(same_as) > 0) {
		WRITE(" - ");
		Localisation__roman_t(OUT, LD, TL_IS_9937, same_as);
	}
	if (Str__len(additional) > 0) {
		WRITE(" - ");
		Localisation__roman(OUT, LD, additional);
	}
	HTML_CLOSE("p");
	if (cg_pack) {
		int k = 0;
		inter_package *line_pack;
		LOOP_THROUGH_SUBPACKAGES(line_pack, cg_pack, TL_IS_9938) {
			text_stream *trueverb = Metadata__optional_textual(line_pack, TL_IS_9939);
			HTML__open_indented_p(OUT, 2, "hanging");
			if (k++ == 0) WRITE("="); else WRITE("or");
			WRITE(" &quot;");
			TokensElement__verb_definition(OUT,
				Metadata__optional_textual(line_pack, TL_IS_9940),
				trueverb, EMPTY_WORDING);
			WRITE("&quot;");
			IndexUtilities__link_package(OUT, line_pack);
			if (Metadata__read_optional_numeric(line_pack, TL_IS_9941)) {
				WRITE(" ");
				Localisation__roman(OUT, LD, TL_IS_9942);
			}
			HTML_CLOSE("p");
		}
	}
}

#line 86 "inter/index-module/Chapter 3/Tokens Element.w"
void TokensElement__verb_definition(OUTPUT_STREAM, text_stream *T, text_stream *trueverb,
	wording W) {
	int i = 1;
	if (Str__len(T) < 2) return;
	if (Str__len(trueverb) > 0) {
		if (Str__eq_wide_string(trueverb, U"0") == FALSE) {
			WRITE("%S", trueverb);
			for (i=1; Str__get_at(T, i+1); i++) if (Str__get_at(T, i) == ' ') break;
			for (; Str__get_at(T, i+1); i++) if (Str__get_at(T, i) != ' ') break;
			if (Str__get_at(T, i+1)) WRITE(" ");
		}
	}
	for (; Str__get_at(T, i+1); i++) {
		inchar32_t c = Str__get_at(T, i);
		switch(c) {
			case '"': WRITE("&quot;"); break;
			default: PUT_TO(OUT, c); break;
		}
	}
}

#line 9 "inter/index-module/Chapter 3/Values Element.w"
void ValuesElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	tree_inventory *inv = Indexing__get_inventory(session);
	InterNodeList__array_sort(inv->variable_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 19 "inter/index-module/Chapter 3/Values Element.w"
	inter_symbol *definition_area = NULL, *current_area = NULL;
	HTML_OPEN("p");
	IndexUtilities__anchor(OUT, TL_IS_9943);
	int understood_note_given = FALSE;
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->variable_nodes)
		if (Metadata__read_optional_numeric(pack, TL_IS_9944)) {
			if (Metadata__read_optional_numeric(pack, TL_IS_9945))
				
{
#line 34 "inter/index-module/Chapter 3/Values Element.w"
	if (understood_note_given == FALSE) {
		understood_note_given = TRUE;
		Localisation__roman(OUT, LD, TL_IS_9946);
		HTML_TAG("br");
	}

}
#line 27 "inter/index-module/Chapter 3/Values Element.w"

			else
				
{
#line 41 "inter/index-module/Chapter 3/Values Element.w"
	definition_area = Metadata__optional_symbol(pack, TL_IS_9947);
	if (definition_area == NULL) continue;
	if (definition_area != current_area) {
		inter_package *heading_pack =
			InterPackage__container(definition_area->definition);
		HTML_CLOSE("p");
		HTML_OPEN("p");
		IndexUtilities__show_definition_area(OUT, heading_pack, FALSE);
	}
	current_area = definition_area;

	text_stream *name = Metadata__optional_textual(pack, TL_IS_9948);
	WRITE("%S", name);
	IndexUtilities__link_package(OUT, pack);
	IndexUtilities__link_to_documentation(OUT, pack);
	text_stream *contents = Metadata__optional_textual(pack, TL_IS_9949);
	WRITE(" - <i>%S</i>", contents);
	HTML_TAG("br");

}
#line 29 "inter/index-module/Chapter 3/Values Element.w"
;
		}
	HTML_CLOSE("p");

}
#line 13 "inter/index-module/Chapter 3/Values Element.w"
;
	InterNodeList__array_sort(inv->equation_nodes, MakeSynopticModuleStage__module_order);
	
{
#line 61 "inter/index-module/Chapter 3/Values Element.w"
	HTML_OPEN("p");
	Localisation__bold(OUT, LD, TL_IS_9950);
	WRITE(" (");
	Localisation__italic(OUT, LD, TL_IS_9951);
	WRITE(")");
	HTML_CLOSE("p");
	HTML_OPEN("p");
	int N = 0;
	inter_package *pack;
	LOOP_OVER_INVENTORY_PACKAGES(pack, i, inv->equation_nodes) {
		int at = (int) Metadata__read_optional_numeric(pack, TL_IS_9952);
		if (at > 0) {
			WRITE("%S", Metadata__optional_textual(pack, TL_IS_9953));
			IndexUtilities__link(OUT, at);
			WRITE(" (%S)", Metadata__optional_textual(pack, TL_IS_9954));
			HTML_TAG("br");
			N++;
		}
	}
	if (N == 0) Localisation__italic(OUT, LD, TL_IS_9955);
	HTML_CLOSE("p");

}
#line 15 "inter/index-module/Chapter 3/Values Element.w"
;
}

#line 9 "inter/index-module/Chapter 3/Verbs Element.w"
void VerbsElement__render(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	HTML_OPEN("p");
	Localisation__italic(OUT, LD, TL_IS_9956);
	HTML_CLOSE("p");

	int verb_count = 0;
	inter_lexicon *lexicon = Indexing__get_lexicon(session);
	for (index_lexicon_entry *lex = lexicon->first; lex; lex = lex->sorted_next)
		if ((lex->part_of_speech == VERB_TLEXE) ||
			(lex->part_of_speech == MVERB_TLEXE) ||
			(lex->part_of_speech == PREP_TLEXE)) {
			text_stream *entry_text = lex->lemma;
			HTML_OPEN_WITH("p", "class=\"hang\"");
			IndexUtilities__anchor_numbered(OUT, 10000+verb_count++); 
			text_stream *key;
			if (lex->part_of_speech == VERB_TLEXE) key = TL_IS_9957;
			else if (lex->part_of_speech == MVERB_TLEXE) key = TL_IS_9958;
			else if (lex->part_of_speech == PREP_TLEXE) key = TL_IS_9959;
			else key = TL_IS_9960;
			Localisation__roman_t(OUT, LD, key, entry_text);
			IndexUtilities__link_package(OUT, lex->lex_package);
			WRITE(" ... ");
			if (lex->part_of_speech == MVERB_TLEXE)
				Localisation__italic(OUT, LD, TL_IS_9961);
			else WRITE("%S", Metadata__optional_textual(lex->lex_package, TL_IS_9962));
			HTML_CLOSE("p");
			VerbsElement__tabulate(OUT, lex, TL_IS_9963, TL_IS_9964, LD);
			VerbsElement__tabulate(OUT, lex, TL_IS_9965, TL_IS_9966, LD);
			VerbsElement__tabulate(OUT, lex, TL_IS_9967, TL_IS_9968, LD);
			VerbsElement__tabulate(OUT, lex, TL_IS_9969, TL_IS_9970, LD);
		}
}

#line 43 "inter/index-module/Chapter 3/Verbs Element.w"
void VerbsElement__tabulate(OUTPUT_STREAM, index_lexicon_entry *lex, text_stream *key,
	text_stream *tense, localisation_dictionary *LD) {
	text_stream *val = Metadata__optional_textual(lex->lex_package, key);
	if (Str__len(key) > 0) {
		HTML__open_indented_p(OUT, 2, "tight");
		WRITE("<i>");
		Localisation__italic(OUT, LD, tense);
		WRITE("</i>&nbsp;%S", val);
		HTML_CLOSE("p");
	}
}

#line 43 "inter/index-module/Chapter 4/Map Configuration.w"
map_parameter_scope initial_global_map_scope = {
	NULL,
	{
		{ TRUE, NULL, U"font",					FONT_MDT, NULL,	U"Helvetica", 0 },
		{ TRUE, NULL, U"minimum-map-width",		INT_MDT, NULL,	NULL, 		72*5 },
		{ TRUE, NULL, U"title",					TEXT_MDT, NULL,	U"Map", 	0 },
		{ TRUE, NULL, U"title-size",			INT_MDT, NULL,	NULL, 		24 },
		{ TRUE, NULL, U"title-font",			FONT_MDT, NULL,	U"<font>", 	0 },
		{ TRUE, NULL, U"title-colour",			COL_MDT, NULL,	U"000000", 	0 },
		{ TRUE, NULL, U"map-outline",			BOOL_MDT, NULL,	NULL, 		1 },
		{ TRUE, NULL, U"border-size",			INT_MDT, NULL,	NULL, 		12 },
		{ TRUE, NULL, U"vertical-spacing",		INT_MDT, NULL,	NULL, 		6 },
		{ TRUE, NULL, U"monochrome",			BOOL_MDT, NULL,	NULL, 		0 },
		{ TRUE, NULL, U"annotation-size",		INT_MDT, NULL,	NULL, 		8 },
		{ TRUE, NULL, U"annotation-length",		INT_MDT, NULL,	NULL, 		8 },
		{ TRUE, NULL, U"annotation-font",		FONT_MDT, NULL,	U"<font>", 	0 },
		{ TRUE, NULL, U"subtitle",				TEXT_MDT, NULL,	U"Map", 	0 },
		{ TRUE, NULL, U"subtitle-size",			INT_MDT, NULL,	NULL, 		16 },
		{ TRUE, NULL, U"subtitle-font",			FONT_MDT, NULL,	U"<font>", 	0 },
		{ TRUE, NULL, U"subtitle-colour",		COL_MDT, NULL,	U"000000", 	0 },
		{ TRUE, NULL, U"grid-size",				INT_MDT, NULL,	NULL, 		72 },
		{ TRUE, NULL, U"route-stiffness",		INT_MDT, NULL,	NULL, 		100 },
		{ TRUE, NULL, U"route-thickness",		INT_MDT, NULL,	NULL, 		1 },
		{ TRUE, NULL, U"route-colour",			COL_MDT, NULL,	U"000000", 	0 },
		{ TRUE, NULL, U"room-offset",			OFF_MDT, NULL,	NULL, 		0 },
		{ TRUE, NULL, U"room-size",				INT_MDT, NULL,	NULL, 		36 },
		{ TRUE, NULL, U"room-colour",			COL_MDT, NULL,	U"DDDDDD", 	0 },
		{ TRUE, NULL, U"room-name",				TEXT_MDT, NULL,	U"", 		0 },
		{ TRUE, NULL, U"room-name-size",		INT_MDT, NULL,	NULL, 		12 },
		{ TRUE, NULL, U"room-name-font",		FONT_MDT, NULL,	U"<font>", 	0 },
		{ TRUE, NULL, U"room-name-colour",		COL_MDT, NULL,	U"000000", 	0 },
		{ TRUE, NULL, U"room-name-length",		INT_MDT, NULL,	NULL, 		5 },
		{ TRUE, NULL, U"room-name-offset",		OFF_MDT, NULL,	NULL, 		0 },
		{ TRUE, NULL, U"room-outline",			BOOL_MDT, NULL,	NULL, 		1 },
		{ TRUE, NULL, U"room-outline-colour",	COL_MDT, NULL,	U"000000",	0 },
		{ TRUE, NULL, U"room-outline-thickness",INT_MDT, NULL,	NULL, 		1 },
		{ TRUE, NULL, U"room-shape",			TEXT_MDT, NULL,	U"square",	0 }
	}
};

#line 83 "inter/index-module/Chapter 4/Map Configuration.w"
int ConfigureIndexMap__type_of_parameter(int index_of_parameter) {
	return initial_global_map_scope.values[index_of_parameter].parameter_data_type;
}

#line 92 "inter/index-module/Chapter 4/Map Configuration.w"
map_parameter_scope ConfigureIndexMap__global_settings(void) {
	for (int p=0; p<NO_MAP_PARAMETERS; p++) {
		initial_global_map_scope.values[p].name = Str__new();
		WRITE_TO(initial_global_map_scope.values[p].name, "%w",
			initial_global_map_scope.values[p].name_init);
		initial_global_map_scope.values[p].textual_value = Str__new();
		if (initial_global_map_scope.values[p].textual_value_init)
			WRITE_TO(initial_global_map_scope.values[p].textual_value, "%w",
				initial_global_map_scope.values[p].textual_value_init);
	}
	return initial_global_map_scope;
}

#line 109 "inter/index-module/Chapter 4/Map Configuration.w"
void ConfigureIndexMap__prepare_map_parameter_scope(map_parameter_scope *scope,
	index_session *session) {
	scope->wider_scope = Indexing__get_global_map_scope(session);
	for (int s=0; s<NO_MAP_PARAMETERS; s++) {
		scope->values[s].specified = FALSE;
		scope->values[s].name = NULL;
		scope->values[s].textual_value = NULL;
		scope->values[s].numeric_value = 0;
	}
}

#line 124 "inter/index-module/Chapter 4/Map Configuration.w"
int ConfigureIndexMap__get_map_variable_index(text_stream *name, index_session *session) {
	int s = ConfigureIndexMap__get_map_variable_index_forgivingly(name, session);
	if (s < 0) {
		LOG("Tried to look up <%S>\n", name);
		internal_error("looked up non-existent map variable");
	}
	return s;
}

#line 133 "inter/index-module/Chapter 4/Map Configuration.w"
int ConfigureIndexMap__get_map_variable_index_from_wchar(inchar32_t *wc_name) {
	for (int s=0; s<NO_MAP_PARAMETERS; s++)
		if ((initial_global_map_scope.values[s].name_init) &&
			(Wide__cmp(wc_name, initial_global_map_scope.values[s].name_init) == 0))
			return s;
	return -1;
}

#line 141 "inter/index-module/Chapter 4/Map Configuration.w"
int ConfigureIndexMap__get_map_variable_index_forgivingly(text_stream *name,
	index_session *session) {
	for (int s=0; s<NO_MAP_PARAMETERS; s++)
		if ((Indexing__get_global_map_scope(session)->values[s].name) &&
			(Str__cmp(name, Indexing__get_global_map_scope(session)->values[s].name) == 0))
			return s;
	return -1;
}

#line 157 "inter/index-module/Chapter 4/Map Configuration.w"
void ConfigureIndexMap__put_mp(text_stream *name, map_parameter_scope *scope,
	faux_instance *scope_I, text_stream *put_string, int put_integer, int is_int,
	index_session *session) {
	if (scope == NULL) {
		if (scope_I == NULL) scope = Indexing__get_global_map_scope(session);
		else scope = FauxInstances__get_parameters(scope_I);
	}
	if (Str__cmp(name, TL_IS_9971) == 0) {
		if (scope == Indexing__get_global_map_scope(session))
			session->changed_global_room_colour = TRUE;
		if (scope_I) scope_I->fimd.colour = put_string;
	}
	if (Str__cmp(name, TL_IS_9972) == 0)
		if (scope_I) scope_I->fimd.text_colour = put_string;
	if (is_int) ConfigureIndexMap__put_int_mp(name, scope, put_integer, session);
	else ConfigureIndexMap__put_text_mp(name, scope, put_string, session);
}

#line 178 "inter/index-module/Chapter 4/Map Configuration.w"
text_stream *ConfigureIndexMap__get_text_mp(text_stream *name, map_parameter_scope *scope,
	index_session *session) {
	int s = ConfigureIndexMap__get_map_variable_index(name, session);
	if (scope == NULL) scope = Indexing__get_global_map_scope(session);
	while (scope->values[s].specified == FALSE) {
		scope = scope->wider_scope;
		if (scope == NULL) internal_error("scope exhausted in looking up map parameter");
	}
	if ((Str__ne(name, TL_IS_9973)) && (Str__eq(scope->values[s].textual_value, TL_IS_9974)))
		return ConfigureIndexMap__get_text_mp(TL_IS_9975, NULL, session);
	return scope->values[s].textual_value;
}

#line 191 "inter/index-module/Chapter 4/Map Configuration.w"
void ConfigureIndexMap__put_text_mp(text_stream *name, map_parameter_scope *scope,
	text_stream *val, index_session *session) {
	int s = ConfigureIndexMap__get_map_variable_index(name, session);
	if (scope == NULL) scope = Indexing__get_global_map_scope(session);
	scope->values[s].specified = TRUE;
	scope->values[s].textual_value = Str__duplicate(val);
}

#line 202 "inter/index-module/Chapter 4/Map Configuration.w"
int ConfigureIndexMap__get_int_mp(text_stream *name, map_parameter_scope *scope,
	index_session *session) {
	int s = ConfigureIndexMap__get_map_variable_index(name, session);
	if (scope == NULL) scope = Indexing__get_global_map_scope(session);
	while (scope->values[s].specified == FALSE) {
		scope = scope->wider_scope;
		if (scope == NULL) internal_error("scope exhausted in looking up map parameter");
	}
	return scope->values[s].numeric_value;
}

#line 213 "inter/index-module/Chapter 4/Map Configuration.w"
void ConfigureIndexMap__put_int_mp(text_stream *name, map_parameter_scope *scope, int val,
	index_session *session) {
	int s = ConfigureIndexMap__get_map_variable_index(name, session);
	if (scope == NULL) scope = Indexing__get_global_map_scope(session);
	scope->values[s].specified = TRUE;
	scope->values[s].numeric_value = val;
}

#line 259 "inter/index-module/Chapter 4/Map Configuration.w"
vector U_vector_EPS = {2, 3, 0};
vector D_vector_EPS = {-2, -3, 0};
vector IN_vector_EPS = {3, 2, 0};
vector OUT_vector_EPS = {-3, -2, 0};

#line 16 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector Zero_vector = {0, 0, 0};

#line 18 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector Geometry__zero(void) {
	return Zero_vector;
}

#line 27 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector N_vector = {0, 1, 0};
vector NE_vector = {1, 1, 0};
vector NW_vector = {-1, 1, 0};
vector S_vector = {0, -1, 0};
vector SE_vector = {1, -1, 0};
vector SW_vector = {-1, -1, 0};
vector E_vector = {1, 0, 0};
vector W_vector = {-1, 0, 0};
vector U_vector = {0, 0, 1};
vector D_vector = {0, 0, -1};

#line 53 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector Geometry__vec(int x, int y, int z) {
	vector R;
	R.x = x; R.y = y; R.z = z;
	return R;
}

#line 62 "inter/index-module/Chapter 4/Spatial Geometry.w"
int Geometry__vec_eq(vector U, vector V) {
	if ((U.x == V.x) && (U.y == V.y) && (U.z == V.z)) return TRUE;
	return FALSE;
}

#line 67 "inter/index-module/Chapter 4/Spatial Geometry.w"
int Geometry__vec_lateral(vector V) {
	if ((V.x == 0) && (V.y == 0)) return FALSE;
	return TRUE;
}

#line 75 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector Geometry__vec_plus(vector U, vector V) {
	vector R;
	R.x = U.x + V.x; R.y = U.y + V.y; R.z = U.z + V.z;
	return R;
}

#line 81 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector Geometry__vec_minus(vector U, vector V) {
	vector R;
	R.x = U.x - V.x; R.y = U.y - V.y; R.z = U.z - V.z;
	return R;
}

#line 87 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector Geometry__vec_negate(vector V) {
	vector R;
	R.x = -V.x; R.y = -V.y; R.z = -V.z;
	return R;
}

#line 93 "inter/index-module/Chapter 4/Spatial Geometry.w"
vector Geometry__vec_scale(int lambda, vector V) {
	vector R;
	R.x = lambda*V.x; R.y = lambda*V.y; R.z = lambda*V.z;
	return R;
}

#line 102 "inter/index-module/Chapter 4/Spatial Geometry.w"
int Geometry__vec_length_squared(vector V) {
	return V.x*V.x + V.y*V.y + V.z*V.z;
}

#line 106 "inter/index-module/Chapter 4/Spatial Geometry.w"
float Geometry__vec_length(vector V) {
	return (float) (sqrt(Geometry__vec_length_squared(V)));
}

#line 119 "inter/index-module/Chapter 4/Spatial Geometry.w"
float Geometry__vec_angular_separation(vector E, vector D) {
	float E_distance = Geometry__vec_length(E);
	float uex = E.x/E_distance, uey = E.y/E_distance, uez = E.z/E_distance;
	float D_distance = Geometry__vec_length(D);
	float udx = D.x/D_distance, udy = D.y/D_distance, udz = D.z/D_distance;
	return (uex-udx)*(uex-udx) + (uey-udy)*(uey-udy) + (uez-udz)*(uez-udz);
}

#line 132 "inter/index-module/Chapter 4/Spatial Geometry.w"
cuboid Geometry__empty_cuboid(void) {
	cuboid C;
	C.population = 0;
	C.corner0 = Zero_vector; C.corner1 = Zero_vector;
	return C;
}

#line 139 "inter/index-module/Chapter 4/Spatial Geometry.w"
void Geometry__adjust_cuboid(cuboid *C, vector V) {
	if (C->population++ == 0) {
		C->corner0 = V; C->corner1 = V;
	} else {
		if (V.x < C->corner0.x) C->corner0.x = V.x;
		if (V.x > C->corner1.x) C->corner1.x = V.x;
		if (V.y < C->corner0.y) C->corner0.y = V.y;
		if (V.y > C->corner1.y) C->corner1.y = V.y;
		if (V.z < C->corner0.z) C->corner0.z = V.z;
		if (V.z > C->corner1.z) C->corner1.z = V.z;
	}
}

#line 155 "inter/index-module/Chapter 4/Spatial Geometry.w"
void Geometry__merge_cuboid(cuboid *C, cuboid X) {
	if (X.population > 0) {
		if (C->population == 0) {
			*C = X;
		} else {
			Geometry__adjust_cuboid(C, X.corner0);
			Geometry__adjust_cuboid(C, X.corner1);
			C->population += X.population - 2;
		}
	}
}

#line 171 "inter/index-module/Chapter 4/Spatial Geometry.w"
void Geometry__cuboid_translate(cuboid *C, vector D) {
	if (C->population > 0) {
		C->corner0 = Geometry__vec_plus(C->corner0, D);
		C->corner1 = Geometry__vec_plus(C->corner1, D);
	}
}

#line 179 "inter/index-module/Chapter 4/Spatial Geometry.w"
int Geometry__within_cuboid(vector P, cuboid C) {
	if (C.population == 0) return FALSE;
	if (P.x < C.corner0.x) return FALSE;
	if (P.x > C.corner1.x) return FALSE;
	if (P.y < C.corner0.y) return FALSE;
	if (P.y > C.corner1.y) return FALSE;
	if (P.z < C.corner0.z) return FALSE;
	if (P.z > C.corner1.z) return FALSE;
	return TRUE;
}

#line 196 "inter/index-module/Chapter 4/Spatial Geometry.w"
int Geometry__cuboid_index(vector P, cuboid C) {
	if (Geometry__within_cuboid(P, C) == FALSE) return -1;
	vector O = Geometry__vec_minus(P, C.corner0);
	int width  = C.corner1.x - C.corner0.x + 1;
	int height = C.corner1.y - C.corner0.y + 1;
	return O.x + O.y*width + O.z*width*height;
}

#line 204 "inter/index-module/Chapter 4/Spatial Geometry.w"
int Geometry__cuboid_volume(cuboid C) {
	if (C.population == 0) return 0;
	int width  = C.corner1.x - C.corner0.x + 1;
	int height = C.corner1.y - C.corner0.y + 1;
	int depth  = C.corner1.z - C.corner0.z + 1;
	return width*height*depth;
}

#line 217 "inter/index-module/Chapter 4/Spatial Geometry.w"
void Geometry__thicken_cuboid(cuboid *C, vector V, vector S) {
	if (C->population++ == 0) {
		C->corner0 = Geometry__vec_minus(V, S);
		C->corner1 = Geometry__vec_plus(V, S);
	} else {
		if (V.x < C->corner0.x) C->corner0.x = V.x - S.x;
		if (V.x > C->corner1.x) C->corner1.x = V.x + S.x;
		if (V.y < C->corner0.y) C->corner0.y = V.y - S.y;
		if (V.y > C->corner1.y) C->corner1.y = V.y + S.y;
		if (V.z < C->corner0.z) C->corner0.z = V.z - S.z;
		if (V.z > C->corner1.z) C->corner1.z = V.z + S.z;
	}
}

#line 86 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__benchmark_level(index_session *session) {
	if (FauxInstances__benchmark(session) == NULL) return 0;
	return Room_position(FauxInstances__benchmark(session)).z;
}

#line 125 "inter/index-module/Chapter 4/Spatial Map.w"
map_calculation_data SpatialMap__fresh_data(void) {
	map_calculation_data calc;
	calc.Universe = Geometry__empty_cuboid();

	calc.spatial_coordinates_established = FALSE;
	calc.partitioned_into_components = FALSE;

	calc.drognas_spent = 0; 
	calc.cutpoint_spending = 0;
	calc.division_spending = 0;
	calc.slide_spending = 0;
	calc.cooling_spending = 0;
	calc.quenching_spending = 0;
	calc.diffusion_spending = 0;
	calc.radiation_spending = 0;
	calc.explosion_spending = 0;
	return calc;
}

#line 160 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__establish_spatial_coordinates(index_session *session) {
	if (session->calc.spatial_coordinates_established) return;
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	
{
#line 483 "inter/index-module/Chapter 4/Spatial Map.w"
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R) {
		int i;
		LOOP_OVER_LATTICE_DIRECTIONS(i) {
			faux_instance *T = SpatialMap__room_exit_as_indexed(R, i, NULL, session);
			if (T) 
{
#line 506 "inter/index-module/Chapter 4/Spatial Map.w"
	int back = SpatialMap__opposite(i, session);
	int cw = SpatialMap__rotate_direction(back, 1, session); 
	int cwcw = SpatialMap__rotate_direction(cw, 1, session); 
	int ccw = SpatialMap__rotate_direction(back, -1, session); 
	int ccwccw = SpatialMap__rotate_direction(ccw, -1, session); 

	faux_instance *backstep = SpatialMap__room_exit_as_indexed(T, back, NULL, session);

	
{
#line 529 "inter/index-module/Chapter 4/Spatial Map.w"
	if ((backstep == R) &&
		(cwcw >= 0) &&
		(SpatialMap__room_exit_as_indexed(T, cwcw, NULL, session) == R) &&
		(SpatialMap__room_exit_as_indexed(T, cw, NULL, session) == NULL) &&
		(SpatialMap__room_exit_as_indexed(R, SpatialMap__opposite(cwcw, session), NULL, session) == T) &&
		(SpatialMap__room_exit_as_indexed(T, SpatialMap__opposite(cw, session), NULL, session) == NULL)) {
		SpatialMap__form_spatial_relationship(R, SpatialMap__opposite(cw, session), T, session);
		continue;
	}
	if ((backstep == R) &&
		(ccwccw >= 0) &&
		(SpatialMap__room_exit_as_indexed(T, ccwccw, NULL, session) == R) &&
		(SpatialMap__room_exit_as_indexed(T, ccw, NULL, session) == NULL) &&
		(SpatialMap__room_exit_as_indexed(R, SpatialMap__opposite(ccwccw, session), NULL, session) == T) &&
		(SpatialMap__room_exit_as_indexed(T, SpatialMap__opposite(ccw, session), NULL, session) == NULL)) {
		SpatialMap__form_spatial_relationship(R, SpatialMap__opposite(ccw, session), T, session);
		continue;
	}

}
#line 514 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 551 "inter/index-module/Chapter 4/Spatial Map.w"
	if (backstep == R) {
		SpatialMap__form_spatial_relationship(R, i, T, session);
		continue;
	}

}
#line 515 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 561 "inter/index-module/Chapter 4/Spatial Map.w"
	
	if ((cwcw >= 0) &&
		(SpatialMap__room_exit_as_indexed(T, cwcw, NULL, session) == R) &&
		(SpatialMap__room_exit_as_indexed(T, cw, NULL, session) == NULL) &&
		(SpatialMap__room_exit_as_indexed(R, SpatialMap__opposite(cwcw, session), NULL, session) == T) &&
		(SpatialMap__room_exit_as_indexed(T, SpatialMap__opposite(cw, session), NULL, session) == NULL)) {
		SpatialMap__form_spatial_relationship(R, SpatialMap__opposite(cw, session), T, session);
		continue;
	}
	if ((ccwccw >= 0) &&
		(SpatialMap__room_exit_as_indexed(T, ccwccw, NULL, session) == R) &&
		(SpatialMap__room_exit_as_indexed(T, ccw, NULL, session) == NULL) &&
		(SpatialMap__room_exit_as_indexed(R, SpatialMap__opposite(ccwccw, session), NULL, session) == T) &&
		(SpatialMap__room_exit_as_indexed(T, SpatialMap__opposite(ccw, session), NULL, session) == NULL)) {
		SpatialMap__form_spatial_relationship(R, SpatialMap__opposite(ccw, session), T, session);
		continue;
	}

}
#line 516 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 586 "inter/index-module/Chapter 4/Spatial Map.w"
	int j, two_ways = 0;
	LOOP_OVER_LATTICE_DIRECTIONS(j)
		if ((SpatialMap__room_exit_as_indexed(T, j, NULL, session) == R) &&
			(SpatialMap__room_exit_as_indexed(R, SpatialMap__opposite(j, session), NULL, session) == T))
			two_ways++;
	if ((two_ways == 0) && (backstep == NULL))
		SpatialMap__form_spatial_relationship(R, i, T, session);

}
#line 517 "inter/index-module/Chapter 4/Spatial Map.w"
;

}
#line 488 "inter/index-module/Chapter 4/Spatial Map.w"
;
		}
	}

}
#line 163 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 878 "inter/index-module/Chapter 4/Spatial Map.w"
	SpatialMap__create_map_component_around(FauxInstances__benchmark(session), session);
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		if (R->fimd.submap == NULL)
			SpatialMap__create_map_component_around(R, session);

}
#line 164 "inter/index-module/Chapter 4/Spatial Map.w"
;
	session->calc.partitioned_into_components = TRUE;
	
{
#line 984 "inter/index-module/Chapter 4/Spatial Map.w"
	connected_submap *sub;
	int total_accuracy = 0;
	linked_list *LS = Indexing__get_list_of_submaps(session);
	LOOP_OVER_SUBMAPS(sub) {
		LOGIF(SPATIAL_MAP, "Laying out component %d\n", sub->allocation_id);
		SpatialMap__lock_positions_in_submap(sub, session); 
		SpatialMap__establish_natural_lengths(sub); 
		SpatialMap__position_submap(sub);
		total_accuracy += sub->heat;
		LOGIF(SPATIAL_MAP, "Component %d has final heat %d\n", sub->allocation_id, sub->heat);
	}
	LOGIF(SPATIAL_MAP, "\nAll components laid out: total heat %d\n\n", total_accuracy);

	LOGIF(SPATIAL_MAP, "Cost: cutpoint choosing %d drognas\n", session->calc.cutpoint_spending);
	LOGIF(SPATIAL_MAP, "Cost: dividing %d drognas\n", session->calc.division_spending);
	LOGIF(SPATIAL_MAP, "Cost: sliding %d drognas\n", session->calc.slide_spending);
	LOGIF(SPATIAL_MAP, "Cost: cooling %d drognas\n", session->calc.cooling_spending);
	LOGIF(SPATIAL_MAP, "Cost: quenching %d drognas\n", session->calc.quenching_spending);
	LOGIF(SPATIAL_MAP, "Cost: diffusion %d drognas\n", session->calc.diffusion_spending);
	LOGIF(SPATIAL_MAP, "Cost: radiation %d drognas\n", session->calc.radiation_spending);
	LOGIF(SPATIAL_MAP, "Cost: explosion %d drognas\n\n", session->calc.explosion_spending);

}
#line 166 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 2391 "inter/index-module/Chapter 4/Spatial Map.w"
	connected_submap *sub;
	int ncom = 0;
	linked_list *LS = Indexing__get_list_of_submaps(session);
	LOOP_OVER_SUBMAPS(sub) ncom++;
	connected_submap **sorted =
		Memory__calloc(ncom, sizeof(connected_submap *), INDEX_SORTING_MREASON);
	
{
#line 2515 "inter/index-module/Chapter 4/Spatial Map.w"
	connected_submap *sub;
	linked_list *LS = Indexing__get_list_of_submaps(session);
	LOOP_OVER_SUBMAPS(sub) sub->positioned = FALSE;
	int i = 0;
	LOOP_OVER_SUBMAPS(sub) sorted[i++] = sub;
	qsort(sorted, (size_t) ncom, sizeof(connected_submap *), SpatialMap__compare_components);

}
#line 2397 "inter/index-module/Chapter 4/Spatial Map.w"
;

	connected_submap *previous_mc = NULL;
	int i, j;
	vector Drill_square_O = Zero_vector;
	vector Drill_square_At = Zero_vector;
	int drill_square_side = 0;
	cuboid box = Geometry__empty_cuboid();
	for (i=0; i<ncom; i++) {
		sub = sorted[i];
		if (sub->positioned == FALSE) {
			
{
#line 2422 "inter/index-module/Chapter 4/Spatial Map.w"
	if (previous_mc) {
		int x_max = box.corner1.x - sub->bounds.corner0.x + 1;
		if ((sub->bounds.population == 1) && (SpatialMap__component_is_isolated(sub)))
			
{
#line 2454 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP, "Component %d (size %d): drill square strategy\n",
		sub->allocation_id, sub->bounds.population);
	if (drill_square_side == 0) {
		Drill_square_O = Geometry__vec(box.corner1.x + 1, box.corner0.y,
			SpatialMap__benchmark_level(session));
		Drill_square_At = Drill_square_O;
		connected_submap *sing;
		int N = 0;
		linked_list *LS = Indexing__get_list_of_submaps(session);
		LOOP_OVER_SUBMAPS(sing)
			if ((sing->bounds.population == 1) && (SpatialMap__component_is_isolated(sing)))
				N++;
		while (drill_square_side*drill_square_side < N) drill_square_side++;
		if (drill_square_side*drill_square_side > N) drill_square_side--;
		LOGIF(SPATIAL_MAP, "Drill square: side %d\n", drill_square_side);
	}
	SpatialMap__move_component(sub, Geometry__vec_minus(Drill_square_At, sub->bounds.corner0));
	Drill_square_At = Geometry__vec_plus(Drill_square_At, Geometry__vec(0, 1, 0));
	if (Drill_square_At.y - Drill_square_O.y == drill_square_side)
		Drill_square_At = Geometry__vec_plus(Drill_square_At,
			Geometry__vec(1, -drill_square_side, 0));

}
#line 2425 "inter/index-module/Chapter 4/Spatial Map.w"

		else if (SpatialMap__component_is_adjoining(sub))
			
{
#line 2484 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP, "Component %d (size %d): optimised inset strategy\n",
		sub->allocation_id, sub->bounds.population);
	faux_instance *outer = NULL, *inner = NULL;
	SpatialMap__find_link_to_placed_components(sub, &outer, &inner);
	vector Best_offset =
		Geometry__vec(x_max, box.corner0.y - sub->bounds.corner0.y,
			SpatialMap__benchmark_level(session) - sub->bounds.corner0.z);
	if ((outer) && (inner)) {
		int dx = 0, dy = 0, dz = 0, min_s = FUSION_POINT;
		for (dx = -MAX_OFFSET; dx <= MAX_OFFSET; dx++)
			for (dy = -MAX_OFFSET; dy <= MAX_OFFSET; dy++)
				for (dz = -MAX_OFFSET; dz <= MAX_OFFSET; dz++) {
					if ((dx == 0) && (dy == 0) && (dz == 0)) continue;
					vector Offset =
						Geometry__vec_plus(
							Geometry__vec_minus(Room_position(outer), Room_position(inner)),
							Geometry__vec(dx, dy, dz));
					
{
#line 2507 "inter/index-module/Chapter 4/Spatial Map.w"
	SpatialMap__move_component(sub, Offset);
	int s = SpatialMap__find_component_placement_heat(sub);
	if (s < min_s) {
		min_s = s; Best_offset = Offset;
	}
	SpatialMap__move_component(sub, Geometry__vec_negate(Offset));

}
#line 2501 "inter/index-module/Chapter 4/Spatial Map.w"
;
				}
	}
	SpatialMap__move_component(sub, Best_offset);

}
#line 2427 "inter/index-module/Chapter 4/Spatial Map.w"

		else
			
{
#line 2439 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP, "Component %d (size %d): side by side strategy\n",
		sub->allocation_id, sub->bounds.population);
	SpatialMap__move_component(sub,
		Geometry__vec(x_max, box.corner0.y - sub->bounds.corner0.y,
			SpatialMap__benchmark_level(session) - sub->bounds.corner0.z));

}
#line 2429 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}
	Geometry__merge_cuboid(&box, sub->bounds);
	previous_mc = sub;
	sub->positioned = TRUE;

}
#line 2408 "inter/index-module/Chapter 4/Spatial Map.w"
;
			for (j=ncom-1; j>=0; j--) {
				sub = sorted[j];
				if ((sub->positioned == FALSE) &&
					(SpatialMap__no_links_to_placed_components(sub) == 1)) {
					
{
#line 2422 "inter/index-module/Chapter 4/Spatial Map.w"
	if (previous_mc) {
		int x_max = box.corner1.x - sub->bounds.corner0.x + 1;
		if ((sub->bounds.population == 1) && (SpatialMap__component_is_isolated(sub)))
			
{
#line 2454 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP, "Component %d (size %d): drill square strategy\n",
		sub->allocation_id, sub->bounds.population);
	if (drill_square_side == 0) {
		Drill_square_O = Geometry__vec(box.corner1.x + 1, box.corner0.y,
			SpatialMap__benchmark_level(session));
		Drill_square_At = Drill_square_O;
		connected_submap *sing;
		int N = 0;
		linked_list *LS = Indexing__get_list_of_submaps(session);
		LOOP_OVER_SUBMAPS(sing)
			if ((sing->bounds.population == 1) && (SpatialMap__component_is_isolated(sing)))
				N++;
		while (drill_square_side*drill_square_side < N) drill_square_side++;
		if (drill_square_side*drill_square_side > N) drill_square_side--;
		LOGIF(SPATIAL_MAP, "Drill square: side %d\n", drill_square_side);
	}
	SpatialMap__move_component(sub, Geometry__vec_minus(Drill_square_At, sub->bounds.corner0));
	Drill_square_At = Geometry__vec_plus(Drill_square_At, Geometry__vec(0, 1, 0));
	if (Drill_square_At.y - Drill_square_O.y == drill_square_side)
		Drill_square_At = Geometry__vec_plus(Drill_square_At,
			Geometry__vec(1, -drill_square_side, 0));

}
#line 2425 "inter/index-module/Chapter 4/Spatial Map.w"

		else if (SpatialMap__component_is_adjoining(sub))
			
{
#line 2484 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP, "Component %d (size %d): optimised inset strategy\n",
		sub->allocation_id, sub->bounds.population);
	faux_instance *outer = NULL, *inner = NULL;
	SpatialMap__find_link_to_placed_components(sub, &outer, &inner);
	vector Best_offset =
		Geometry__vec(x_max, box.corner0.y - sub->bounds.corner0.y,
			SpatialMap__benchmark_level(session) - sub->bounds.corner0.z);
	if ((outer) && (inner)) {
		int dx = 0, dy = 0, dz = 0, min_s = FUSION_POINT;
		for (dx = -MAX_OFFSET; dx <= MAX_OFFSET; dx++)
			for (dy = -MAX_OFFSET; dy <= MAX_OFFSET; dy++)
				for (dz = -MAX_OFFSET; dz <= MAX_OFFSET; dz++) {
					if ((dx == 0) && (dy == 0) && (dz == 0)) continue;
					vector Offset =
						Geometry__vec_plus(
							Geometry__vec_minus(Room_position(outer), Room_position(inner)),
							Geometry__vec(dx, dy, dz));
					
{
#line 2507 "inter/index-module/Chapter 4/Spatial Map.w"
	SpatialMap__move_component(sub, Offset);
	int s = SpatialMap__find_component_placement_heat(sub);
	if (s < min_s) {
		min_s = s; Best_offset = Offset;
	}
	SpatialMap__move_component(sub, Geometry__vec_negate(Offset));

}
#line 2501 "inter/index-module/Chapter 4/Spatial Map.w"
;
				}
	}
	SpatialMap__move_component(sub, Best_offset);

}
#line 2427 "inter/index-module/Chapter 4/Spatial Map.w"

		else
			
{
#line 2439 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP, "Component %d (size %d): side by side strategy\n",
		sub->allocation_id, sub->bounds.population);
	SpatialMap__move_component(sub,
		Geometry__vec(x_max, box.corner0.y - sub->bounds.corner0.y,
			SpatialMap__benchmark_level(session) - sub->bounds.corner0.z));

}
#line 2429 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}
	Geometry__merge_cuboid(&box, sub->bounds);
	previous_mc = sub;
	sub->positioned = TRUE;

}
#line 2413 "inter/index-module/Chapter 4/Spatial Map.w"
;
				}
			}
		}
	}

	Memory__I7_array_free(sorted, INDEX_SORTING_MREASON, ncom, sizeof(connected_submap *));

}
#line 167 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 2726 "inter/index-module/Chapter 4/Spatial Map.w"
	session->calc.Universe = Geometry__empty_cuboid();
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		Geometry__adjust_cuboid(&session->calc.Universe, Room_position(R));

}
#line 168 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 2736 "inter/index-module/Chapter 4/Spatial Map.w"
	int safety_count = NUMBER_CREATED(faux_instance);
	while (safety_count-- >= 0) {
		int blank_z = 0, blank_plane_found = FALSE;
		int z;
		for (z = session->calc.Universe.corner1.z - 1;
			z >= session->calc.Universe.corner0.z + 1; z--) {
			int occupied = FALSE;
			faux_instance *R;
			LOOP_OVER_FAUX_ROOMS(faux_set, R)
				if (Room_position(R).z == z) occupied = TRUE;
			if (occupied == FALSE) {
				blank_z = z;
				blank_plane_found = TRUE;
			}
		}
		if (blank_plane_found == FALSE) break;
		faux_instance *R;
		LOOP_OVER_FAUX_ROOMS(faux_set, R)
			if (Room_position(R).z > blank_z)
				SpatialMap__translate_room(R, D_vector);
	}

}
#line 169 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 2726 "inter/index-module/Chapter 4/Spatial Map.w"
	session->calc.Universe = Geometry__empty_cuboid();
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		Geometry__adjust_cuboid(&session->calc.Universe, Room_position(R));

}
#line 170 "inter/index-module/Chapter 4/Spatial Map.w"
;
	session->calc.spatial_coordinates_established = TRUE;
}

#line 180 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__set_room_position(faux_instance *R, vector P) {
	vector O = Room_position(R);
	R->fimd.position = P;
	if (R->fimd.submap) SpatialMap__move_room_within_submap(R->fimd.submap, O, P);
}

#line 186 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__set_room_position_breaking_cache(faux_instance *R, vector P) {
	R->fimd.position = P;
}

#line 194 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__lock_exit_in_place(faux_instance *I, int exit, faux_instance *I2,
	index_session *session) {
	SpatialMap__lock_one_exit(I2, exit, I, session);
	SpatialMap__lock_one_exit(I, SpatialMap__opposite(exit, session), I2, session);
}

#line 200 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__lock_one_exit(faux_instance *F, int exit, faux_instance *T,
	index_session *session) {
	LOGIF(SPATIAL_MAP, "Mapping clue: put %S to the %s of %S\n",
		FauxInstances__get_name(T), SpatialMap__usual_Inform_direction_name(exit, session),
		FauxInstances__get_name(F));
	F->fimd.lock_exits[exit] = T;
}

#line 230 "inter/index-module/Chapter 4/Spatial Map.w"
faux_instance *SpatialMap__mapped_as_if(faux_instance *I, index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	int i = I->direction_index;
	if (session->story_dir_to_page_dir[i] == i) return NULL;
	faux_instance *D;
	LOOP_OVER_FAUX_DIRECTIONS(faux_set, D)
		if (D->direction_index == session->story_dir_to_page_dir[i])
			return D;
	return NULL;
}

#line 245 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__direction_is_mappable(int story_direction, index_session *session) {
	if ((story_direction < 0) || (story_direction >= MAX_DIRECTIONS)) return FALSE;
	int page_direction = session->story_dir_to_page_dir[story_direction];
	if (page_direction >= 12) return FALSE;
	return TRUE;
}

#line 258 "inter/index-module/Chapter 4/Spatial Map.w"
vector SpatialMap__direction_as_vector(int story_direction, index_session *session) {
	if ((story_direction < 0) || (story_direction >= MAX_DIRECTIONS))
		return Zero_vector;
	int page_direction =
		(session)?(session->story_dir_to_page_dir[story_direction]):story_direction;
	switch(page_direction) {
		case 0: return N_vector;
		case 1: return NE_vector;
		case 2: return NW_vector;
		case 3: return S_vector;
		case 4: return SE_vector;
		case 5: return SW_vector;
		case 6: return E_vector;
		case 7: return W_vector;
		case 8: return U_vector;
		case 9: return D_vector;
	}
	return Zero_vector;
}

#line 281 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__opposite(int story_direction, index_session *session) {
	if ((story_direction < 0) || (story_direction >= MAX_DIRECTIONS)) return 0;
	int page_direction =
		(session)?(session->story_dir_to_page_dir[story_direction]):story_direction;
	switch(page_direction) {
		case 0: return 3; 
		case 1: return 5; 
		case 2: return 4; 
		case 3: return 0; 
		case 4: return 2; 
		case 5: return 1; 
		case 6: return 7; 
		case 7: return 6; 
		case 8: return 9; 
		case 9: return 8; 
		case 10: return 11; 
		case 11: return 10; 
	}
	return 0;
}

#line 306 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__rotate_direction(int story_direction, int way, index_session *session) {
	if ((story_direction < 0) || (story_direction >= MAX_DIRECTIONS)) return 0;
	int page_direction =
		(session)?(session->story_dir_to_page_dir[story_direction]):story_direction;
	int i, N = 1; if (way < 0) N = 7;
	for (i=1; i<=N; i++) {
		switch(page_direction) {
			case 0: page_direction = 1; break; 
			case 1: page_direction = 6; break; 
			case 2: page_direction = 0; break; 
			case 3: page_direction = 5; break; 
			case 4: page_direction = 3; break; 
			case 5: page_direction = 7; break; 
			case 6: page_direction = 4; break; 
			case 7: page_direction = 2; break; 
			default: page_direction = -1; break;
		}
	}
	return page_direction;
}

#line 331 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__direction_is_lateral(int story_direction, index_session *session) {
	return Geometry__vec_lateral(
			SpatialMap__direction_as_vector(story_direction, session));
}

#line 341 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__direction_is_along_lattice(int story_direction, index_session *session) {
	vector D = SpatialMap__direction_as_vector(story_direction, session);
	if (Geometry__vec_eq(D, Zero_vector)) return FALSE;
	return TRUE;
}

#line 369 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__cell_position_for_direction(int story_direction, int *mx, int *my,
	index_session *session) {
	*mx = 0; *my = 0;
	if ((story_direction < 0) || (story_direction >= MAX_DIRECTIONS)) return;
	int page_direction =
		(session)?(session->story_dir_to_page_dir[story_direction]):story_direction;
	switch(page_direction) {
		case 0: *mx = 2; *my = 0; break;
		case 1: *mx = 4; *my = 0; break;
		case 2: *mx = 0; *my = 0; break;
		case 3: *mx = 2; *my = 4; break;
		case 4: *mx = 4; *my = 4; break;
		case 5: *mx = 0; *my = 4; break;
		case 6: *mx = 4; *my = 2; break;
		case 7: *mx = 0; *my = 2; break;
		case 8: *mx = 1; *my = 0; break;
		case 9: *mx = 3; *my = 4; break;
		case 10: *mx = 4; *my = 3; break;
		case 11: *mx = 0; *my = 1; break;
	}
}

#line 394 "inter/index-module/Chapter 4/Spatial Map.w"
char *SpatialMap__find_icon_label(int story_direction, index_session *session) {
	if ((story_direction < 0) || (story_direction >= MAX_DIRECTIONS)) return NULL;
	int page_direction =
		(session)?(session->story_dir_to_page_dir[story_direction]):story_direction;
	switch(page_direction) {
		case 0: return "n";
		case 1: return "ne";
		case 2: return "nw";
		case 3: return "s";
		case 4: return "se";
		case 5: return "sw";
		case 6: return "e";
		case 7: return "w";
		case 8: return "u";
		case 9: return "d";
		case 10: return "in";
		case 11: return "out";
	}
	return NULL;
}

#line 415 "inter/index-module/Chapter 4/Spatial Map.w"
char *SpatialMap__usual_Inform_direction_name(int story_direction, index_session *session) {
	if ((story_direction < 0) || (story_direction >= MAX_DIRECTIONS)) return "<none>";
	int page_direction =
		(session)?(session->story_dir_to_page_dir[story_direction]):story_direction;
	switch(page_direction) {
		case 0: return "north";
		case 1: return "northeast";
		case 2: return "northwest";
		case 3: return "south";
		case 4: return "southeast";
		case 5: return "southwest";
		case 6: return "east";
		case 7: return "west";
		case 8: return "up";
		case 9: return "down";
		case 10: return "inside";
		case 11: return "outside";
	}
	return "<none>";
}

#line 442 "inter/index-module/Chapter 4/Spatial Map.w"
faux_instance *SpatialMap__room_exit(faux_instance *origin, int dir_num,
	faux_instance **via) {
	if (via) *via = NULL;
	if ((origin == NULL) || (FauxInstances__is_a_room(origin) == FALSE) ||
		(dir_num < 0) || (dir_num >= MAX_DIRECTIONS)) return NULL;
	faux_instance *ultimate_destination = NULL;
	faux_instance *immediate_destination = origin->fimd.exits[dir_num];
	if (immediate_destination) {
		if (FauxInstances__is_a_room(immediate_destination))
			ultimate_destination = immediate_destination;
		if (FauxInstances__is_a_door(immediate_destination)) {
			if (via) *via = immediate_destination;
			faux_instance *A = NULL, *B = NULL;
			FauxInstances__get_door_data(immediate_destination, &A, &B);
			if (A == origin) ultimate_destination = B;
			if (B == origin) ultimate_destination = A;
		}
	}
	return ultimate_destination;
}

#line 463 "inter/index-module/Chapter 4/Spatial Map.w"
faux_instance *SpatialMap__room_exit_as_indexed(faux_instance *origin, int dir_num,
	faux_instance **via, index_session *session) {
	for (int j=0; j<MAX_DIRECTIONS; j++) {
		if (session->story_dir_to_page_dir[j] == dir_num) {
			faux_instance *I = SpatialMap__room_exit(origin, j, via);
			if (I) return I;
		}
	}
	return NULL;
}

#line 598 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__form_spatial_relationship(faux_instance *R, int dir, faux_instance *T,
	index_session *session) {
	R->fimd.spatial_relationship[dir] = T;
	T->fimd.spatial_relationship[SpatialMap__opposite(dir, session)] = R;
}

#line 615 "inter/index-module/Chapter 4/Spatial Map.w"
faux_instance *SpatialMap__read_smap(faux_instance *from, int dir, index_session *session) {
	if (from == NULL) internal_error("tried to read smap at null room");
	session->calc.drognas_spent++;
	faux_instance *to = from->fimd.spatial_relationship[dir];
	if ((session->calc.partitioned_into_components) && (to) &&
		(from->fimd.submap != to->fimd.submap))
			to = NULL;
	return to;
}

#line 625 "inter/index-module/Chapter 4/Spatial Map.w"
faux_instance *SpatialMap__read_smap_cross(faux_instance *from, int dir,
	index_session *session) {
	if (from == NULL) internal_error("tried to read smap at null room");
	session->calc.drognas_spent++;
	faux_instance *to = SpatialMap__room_exit(from, dir, NULL);
	return to;
}

#line 636 "inter/index-module/Chapter 4/Spatial Map.w"
faux_instance *SpatialMap__read_slock(faux_instance *from, int dir,
	index_session *session) {
	if (from == NULL) internal_error("tried to read slock at null room");
	session->calc.drognas_spent++;
	return from->fimd.lock_exits[dir];
}

#line 647 "inter/index-module/Chapter 4/Spatial Map.w"
connected_submap *SpatialMap__new_submap(index_session *session) {
	connected_submap *sub = CREATE(connected_submap);
	Indexing__add_submap(session, sub);
	sub->bounds = Geometry__empty_cuboid();
	sub->first_room_in_submap = NULL;
	sub->last_room_in_submap = NULL;
	sub->incidence_cache = NULL;
	sub->incidence_cache_bounds = Geometry__empty_cuboid();
	sub->superpositions = 0;
	sub->for_session = session;
	sub->discarded = FALSE;
	return sub;
}

#line 680 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__add_room_to_submap(faux_instance *R, connected_submap *sub) {
	if (sub->last_room_in_submap == NULL) {
		sub->last_room_in_submap = R;
		sub->first_room_in_submap = R;
	} else {
		sub->last_room_in_submap->next_room_in_submap = R;
		sub->last_room_in_submap = R;
	}
	R->fimd.submap = sub;
	R->next_room_in_submap = NULL;
	SpatialMap__add_room_to_cache(sub, Room_position(R), 1);
}

#line 706 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__occupied_in_submap(connected_submap *sub, vector P) {
	int i = Geometry__cuboid_index(P, sub->incidence_cache_bounds);
	if (i < 0) return 0;
	return sub->incidence_cache[i];
}

#line 716 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__move_room_within_submap(connected_submap *sub, vector O, vector P) {
	SpatialMap__add_room_to_cache(sub, O, -1);
	SpatialMap__add_room_to_cache(sub, P, 1);
}

#line 725 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__add_room_to_cache(connected_submap *sub, vector P, int m) {
	if (Geometry__within_cuboid(P, sub->incidence_cache_bounds) == FALSE)
		
{
#line 751 "inter/index-module/Chapter 4/Spatial Map.w"
	cuboid old_cuboid = sub->incidence_cache_bounds;
	cuboid new_cuboid = old_cuboid;
	Geometry__thicken_cuboid(&new_cuboid, P, Geometry__vec(20, 20, 3));
	int extent = Geometry__cuboid_volume(new_cuboid);
	int *new_cache = Memory__calloc(extent, sizeof(int), MAP_INDEX_MREASON);
	int x, y, z;
	for (x = new_cuboid.corner0.x; x <= new_cuboid.corner1.x; x++)
		for (y = new_cuboid.corner0.y; y <= new_cuboid.corner1.y; y++)
			for (z = new_cuboid.corner0.z; z <= new_cuboid.corner1.z; z++) {
				int i = Geometry__cuboid_index(Geometry__vec(x,y,z), new_cuboid);
				new_cache[i] = 0;
			}
	int *old_cache = sub->incidence_cache;
	if (old_cache)
		for (x = old_cuboid.corner0.x; x <= old_cuboid.corner1.x; x++)
			for (y = old_cuboid.corner0.y; y <= old_cuboid.corner1.y; y++)
				for (z = old_cuboid.corner0.z; z <= old_cuboid.corner1.z; z++) {
					int i = Geometry__cuboid_index(Geometry__vec(x,y,z), old_cuboid);
					int t = old_cache[i];
					if (t > 0) {
						int j = Geometry__cuboid_index(Geometry__vec(x,y,z), new_cuboid);
						new_cache[j] = t;
					}
				}
	SpatialMap__free_incidence_cache(sub);
	sub->incidence_cache = new_cache;
	sub->incidence_cache_size = extent*((int) sizeof(int));
	sub->incidence_cache_bounds = new_cuboid;

}
#line 727 "inter/index-module/Chapter 4/Spatial Map.w"
;

	int i = Geometry__cuboid_index(P, sub->incidence_cache_bounds);
	int t = sub->incidence_cache[i];
	if (t+m < 0) t = -m;
	sub->incidence_cache[i] = t+m;
	if (m == 1) sub->superpositions += 2*t;
	if (m == -1) sub->superpositions -= 2*(t-1);
}

#line 784 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__free_incidence_cache(connected_submap *sub) {
	if (sub->incidence_cache == NULL) return;
	Memory__I7_free(sub->incidence_cache, MAP_INDEX_MREASON, sub->incidence_cache_size);
	sub->incidence_cache_bounds = Geometry__empty_cuboid();
	sub->incidence_cache = NULL;
}

#line 794 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__empty_submap(connected_submap *sub) {
	sub->first_room_in_submap = NULL;
	sub->last_room_in_submap = NULL;
	SpatialMap__free_incidence_cache(sub);
	sub->superpositions = 0;
}

#line 804 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__destroy_submap(connected_submap *sub) {
	SpatialMap__free_incidence_cache(sub);
	sub->discarded = TRUE;
}

#line 814 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__move_component(connected_submap *sub, vector D) {
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub)
		SpatialMap__set_room_position_breaking_cache(R,
			Geometry__vec_plus(Room_position(R), D));
	Geometry__cuboid_translate(&(sub->bounds), D);
	Geometry__cuboid_translate(&(sub->incidence_cache_bounds), D);
}

#line 834 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__create_submaps_from_zones(connected_submap *sub,
	int Z1_number, connected_submap *Zone1, int Z2_number, connected_submap *Zone2) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(sub->for_session);
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R) {
		if (R->fimd.zone == Z1_number)
			SpatialMap__add_room_to_submap(R, Zone1);
		else if (R->fimd.zone == Z2_number)
			SpatialMap__add_room_to_submap(R, Zone2);
		R->fimd.zone = 0;
	}
	SpatialMap__empty_submap(sub);
}

#line 852 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__create_zones_from_submaps(connected_submap *sub,
	int Z1_number, connected_submap *Zone1, int Z2_number, connected_submap *Zone2) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(sub->for_session);
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R) {
		if (R->fimd.submap == Zone1) {
			SpatialMap__add_room_to_submap(R, sub);
			R->fimd.zone = Z1_number;
		}
		if (R->fimd.submap == Zone2) {
			SpatialMap__add_room_to_submap(R, sub);
			R->fimd.zone = Z2_number;
		}
	}
}

#line 893 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__create_map_component_around(faux_instance *at, index_session *session) {
	if (at->fimd.submap == NULL)
		SpatialMap__add_room_to_submap(at, SpatialMap__new_submap(session));

	int i;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *locked_to = SpatialMap__read_slock(at, i, session);
		if ((locked_to) && (locked_to->fimd.submap != at->fimd.submap)) {
			SpatialMap__add_room_to_submap(locked_to, at->fimd.submap);
			SpatialMap__create_map_component_around(locked_to, session);
		}
		faux_instance *dest = SpatialMap__read_smap(at, i, session);
		if ((dest) && (dest->fimd.submap != at->fimd.submap)) {
			SpatialMap__add_room_to_submap(dest, at->fimd.submap);
			SpatialMap__create_map_component_around(dest, session);
		}
	}
}

#line 916 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__translate_room(faux_instance *R, vector D) {
	SpatialMap__set_room_position(R, Geometry__vec_plus(Room_position(R), D));
}

#line 920 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__move_room_to(faux_instance *R, vector P, index_session *session) {
	SpatialMap__set_room_position(R, P);
	SpatialMap__move_anything_locked_to(R, session);
}

#line 936 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__move_anything_locked_to(faux_instance *R, index_session *session) {
	connected_submap *sub = R->fimd.submap;
	faux_instance *R2;
	LOOP_OVER_SUBMAP(R2, sub)
		R2->fimd.shifted = FALSE;
	SpatialMap__move_anything_locked_to_r(R, session);
}

#line 944 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__move_anything_locked_to_r(faux_instance *R, index_session *session) {
	if (R->fimd.shifted) return;
	R->fimd.shifted = TRUE;
	int i;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *F = SpatialMap__read_slock(R, i, session);
		if (F) {
			vector D = SpatialMap__direction_as_vector(i, session);
			SpatialMap__set_room_position(F, Geometry__vec_plus(Room_position(R), D));
			SpatialMap__move_anything_locked_to_r(F, session);
		}
	}
}

#line 963 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__lock_positions_in_submap(connected_submap *sub, index_session *session) {
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub)
		R->fimd.shifted = FALSE;
	LOOP_OVER_SUBMAP(R, sub)
		SpatialMap__move_anything_locked_to_r(R, session);
}

#line 1012 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__establish_natural_lengths(connected_submap *sub) {
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub) {
		int i;
		LOOP_OVER_LATTICE_DIRECTIONS(i) {
			if (SpatialMap__read_smap(R, i, sub->for_session))
				R->fimd.exit_lengths[i] = 1;
			else
				R->fimd.exit_lengths[i] = -1;
		}
	}
}

#line 1050 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__heat_sum(int h1, int h2) {
	int h = h1+h2;
	if (h > FUSION_POINT) return FUSION_POINT;
	return h;
}

#line 1062 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__find_submap_heat(connected_submap *sub) {
	int heat = 0;
	sub->bounds = Geometry__empty_cuboid();
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub) {
		heat = SpatialMap__heat_sum(heat, SpatialMap__find_room_heat(R, sub->for_session));
		Geometry__adjust_cuboid(&(sub->bounds), Room_position(R));
	}

	int collisions = sub->superpositions;
	while (collisions >= 1000) {
		heat = SpatialMap__heat_sum(heat, 1000*COLLISION_HEAT);
		collisions -= 1000;
	}
	heat = SpatialMap__heat_sum(heat, collisions*COLLISION_HEAT);
	if (heat == FUSION_POINT) heat = FUSION_POINT + sub->superpositions;
	sub->heat = heat;
	return heat;
}

#line 1086 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__find_room_heat(faux_instance *R, index_session *session) {
	int i, h = 0;
	LOOP_OVER_LATTICE_DIRECTIONS(i) h += SpatialMap__find_exit_heat(R, i, session);
	return h;
}

#line 1113 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__find_exit_heat(faux_instance *from, int exit, index_session *session) {
	session->calc.drognas_spent++;

	faux_instance *to = SpatialMap__read_smap(from, exit, session);
	if (to == NULL) return 0; 

	if (from == to) return 0; 

	if (SpatialMap__direction_is_along_lattice(exit, session) == FALSE) return 0; 

	vector D = Geometry__vec_minus(Room_position(to), Room_position(from));

	if (Geometry__vec_eq(D, Zero_vector)) return COLLISION_HEAT; 

	vector E = SpatialMap__direction_as_vector(exit, session);
	int distance_distortion = Geometry__vec_length_squared(Geometry__vec_minus(E, D));
	if (distance_distortion == 0) return 0; 
	int angular_distortion = (int) (ANGULAR_MULTIPLIER*Geometry__vec_angular_separation(E, D));
	int overlying_penalty = 0;
	if ((angular_distortion == 0) && (Geometry__vec_eq(E, Zero_vector) == FALSE)) {
		vector P = Room_position(from);
		int n = 1;
		P = Geometry__vec_plus(P, E);
		while ((n++ < 20) && (Geometry__vec_eq(P, Room_position(to)) == FALSE)) {
			if (SpatialMap__occupied_in_submap(from->fimd.submap, P) > 0)
				overlying_penalty += OVERLYING_HEAT;
			P = Geometry__vec_plus(P, E);
		}
	}
	return angular_distortion + distance_distortion + overlying_penalty;
}

#line 1150 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__exit_aligned(faux_instance *from, int exit, index_session *session) {
	session->calc.drognas_spent++;

	faux_instance *to = SpatialMap__read_smap(from, exit, session);
	if (to == NULL) return TRUE; 
	if (from == to) return TRUE; 
	if (SpatialMap__direction_is_along_lattice(exit, session) == FALSE) return TRUE; 

	vector D = Geometry__vec_minus(Room_position(to), Room_position(from));
	if (Geometry__vec_eq(D, Zero_vector)) return TRUE; 

	vector E = SpatialMap__direction_as_vector(exit, session);
	int angular_distortion = (int) (ANGULAR_MULTIPLIER*Geometry__vec_angular_separation(E, D));
	if (angular_distortion == 0) return TRUE;
	return FALSE;
}

#line 1179 "inter/index-module/Chapter 4/Spatial Map.w"
int unique_Z_number = 1;

#line 1181 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__position_submap(connected_submap *sub) {
	index_session *session = sub->for_session;
	int initial_heat = SpatialMap__find_submap_heat(sub),
		initial_spending = session->calc.drognas_spent;
	LOGIF(SPATIAL_MAP, "\nPOSITIONING submap %d: initial heat %d",
		sub->allocation_id, sub->heat);
	if (sub->heat == 0) LOGIF(SPATIAL_MAP, ": nothing to do");
	if (Log__aspect_switched_on(SPATIAL_MAP_DA)) {
		faux_instance *R; int n = 0;
		LOOP_OVER_SUBMAP(R, sub) {
			if ((n++) % 8 == 0) LOG("\n    ");
			LOG(" %S", FauxInstances__get_name(R));
		}
		LOG("\n");
	}
	if (sub->heat > 0) {
		SpatialMap__cool_submap(sub);
		SpatialMap__find_submap_heat(sub);
		if (sub->heat > 0) {
			
{
#line 1220 "inter/index-module/Chapter 4/Spatial Map.w"
	int Z1_number = unique_Z_number++, Z2_number = unique_Z_number++;
	faux_instance *div_F1 = NULL, *div_T1 = NULL; int div_dir1 = -1;
	faux_instance *div_F2 = NULL, *div_T2 = NULL; int div_dir2 = -1;
	int initial_spending = session->calc.drognas_spent;
	int found = SpatialMap__work_out_optimal_cutpoint(sub, &div_F1, &div_T1, &div_dir1,
		&div_F2, &div_T2, &div_dir2);
	session->calc.cutpoint_spending += session->calc.drognas_spent - initial_spending;
	if (found) {
		
{
#line 1259 "inter/index-module/Chapter 4/Spatial Map.w"
	int Z1_count = 0, Z2_count = 0;
	if (div_F2) {
		int predivision_spending = session->calc.drognas_spent;
		SpatialMap__divide_into_zones_twocut(div_F1, div_T1, div_F2, div_T2,
			Z1_number, Z2_number, session);
		faux_instance *R;
		LOOP_OVER_SUBMAP(R, sub) {
			if (R->fimd.zone == Z1_number) Z1_count++;
			if (R->fimd.zone == Z2_number) Z2_count++;
		}
		LOGIF(SPATIAL_MAP, "Making a double cut: %S %s to %S and %S %s to %S at cost %d\n",
			FauxInstances__get_name(div_F1),
			SpatialMap__usual_Inform_direction_name(div_dir1, session),
			FauxInstances__get_name(div_T1),
			FauxInstances__get_name(div_F2),
			SpatialMap__usual_Inform_direction_name(div_dir2, session),
			FauxInstances__get_name(div_T2),
			session->calc.drognas_spent - predivision_spending);
		session->calc.division_spending += session->calc.drognas_spent - predivision_spending;
	} else {
		int predivision_spending = session->calc.drognas_spent;
		SpatialMap__divide_into_zones_onecut(sub, div_F1, div_T1,
			&Z1_count, &Z2_count, Z1_number, Z2_number, session);
		LOGIF(SPATIAL_MAP, "Making a single cut: %S %s to %S at cost %d\n",
			FauxInstances__get_name(div_F1),
			SpatialMap__usual_Inform_direction_name(div_dir1, session),
			FauxInstances__get_name(div_T1),
			session->calc.drognas_spent - predivision_spending);
		session->calc.division_spending += session->calc.drognas_spent - predivision_spending;
	}
	LOGIF(SPATIAL_MAP, "This produces two zones of sizes %d and %d\n",
		Z1_count, Z2_count);

}
#line 1228 "inter/index-module/Chapter 4/Spatial Map.w"
;
		
{
#line 1293 "inter/index-module/Chapter 4/Spatial Map.w"
	connected_submap *Zone1 = SpatialMap__new_submap(sub->for_session);
	connected_submap *Zone2 = SpatialMap__new_submap(sub->for_session);
	SpatialMap__create_submaps_from_zones(sub, Z1_number, Zone1, Z2_number, Zone2);
	LOGIF(SPATIAL_MAP, "Zone 1 becomes submap %d; zone 2 becomes submap %d\n",
		Zone1->allocation_id, Zone2->allocation_id);
	LOG_INDENT;
	SpatialMap__position_submap(Zone1);
	SpatialMap__position_submap(Zone2);
	LOG_OUTDENT;
	SpatialMap__create_zones_from_submaps(sub, Z1_number, Zone1, Z2_number, Zone2);
	LOGIF(SPATIAL_MAP, "Destroying submaps %d and %d\n",
		Zone1->allocation_id, Zone2->allocation_id);
	SpatialMap__destroy_submap(Zone1);
	SpatialMap__destroy_submap(Zone2);

}
#line 1229 "inter/index-module/Chapter 4/Spatial Map.w"
;
		
{
#line 1334 "inter/index-module/Chapter 4/Spatial Map.w"
	int preslide_spending = session->calc.drognas_spent;
	vector Axis = SpatialMap__direction_as_vector(div_dir1, session);

	int worst_case_length = 0;
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub) worst_case_length++;
	worst_case_length--;

	int L, coolest_L = 1, coolest_temperature = -1;
	for (L = 1; L <= worst_case_length; L++) {
		SpatialMap__save_component_positions(sub);
		
{
#line 1370 "inter/index-module/Chapter 4/Spatial Map.w"
	div_F1->fimd.exit_lengths[div_dir1] = L;
	vector D = Geometry__vec_plus(
		Geometry__vec_scale(L, Axis),
		Geometry__vec_minus(Room_position(div_F1), Room_position(div_T1)));
	faux_instance *Z2;
	LOOP_OVER_SUBMAP(Z2, sub)
		if (Z2->fimd.zone == Z2_number)
			SpatialMap__translate_room(Z2, D);

}
#line 1345 "inter/index-module/Chapter 4/Spatial Map.w"
;
		int h = SpatialMap__find_submap_heat(sub);
		if ((h < coolest_temperature) || (coolest_temperature == -1)) {
			coolest_temperature = h;
			coolest_L = L;
		}
		SpatialMap__restore_component_positions(sub);
		if ((coolest_temperature >= 0) && (coolest_temperature < COLLISION_HEAT) &&
			(L == CAP_ON_SLIDE_LENGTHS))
			break;
	}
	LOGIF(SPATIAL_MAP, "Optimal axis length for cut-exit is %d (heat %d), at cost %d.\n",
		coolest_L, coolest_temperature, session->calc.drognas_spent - preslide_spending);
	session->calc.slide_spending += session->calc.drognas_spent - preslide_spending;
	L = coolest_L;
	
{
#line 1370 "inter/index-module/Chapter 4/Spatial Map.w"
	div_F1->fimd.exit_lengths[div_dir1] = L;
	vector D = Geometry__vec_plus(
		Geometry__vec_scale(L, Axis),
		Geometry__vec_minus(Room_position(div_F1), Room_position(div_T1)));
	faux_instance *Z2;
	LOOP_OVER_SUBMAP(Z2, sub)
		if (Z2->fimd.zone == Z2_number)
			SpatialMap__translate_room(Z2, D);

}
#line 1360 "inter/index-module/Chapter 4/Spatial Map.w"
;

}
#line 1230 "inter/index-module/Chapter 4/Spatial Map.w"
;
		if (SpatialMap__find_submap_heat(sub) > 0) SpatialMap__radiate_submap(sub);
	} else
		
{
#line 1239 "inter/index-module/Chapter 4/Spatial Map.w"
	if (SpatialMap__find_submap_heat(sub) > 0) {
		SpatialMap__quench_submap(sub, NULL, NULL);
		if (SpatialMap__find_submap_heat(sub) > 0) {
			SpatialMap__diffuse_submap(sub);
			if (SpatialMap__find_submap_heat(sub) > 0) {
				SpatialMap__quench_submap(sub, NULL, NULL);
				if (SpatialMap__find_submap_heat(sub) > 0) {
					SpatialMap__radiate_submap(sub);
					if (SpatialMap__find_submap_heat(sub) >= COLLISION_HEAT)
						SpatialMap__explode_submap(sub);
				}
			}
		}
	}

}
#line 1233 "inter/index-module/Chapter 4/Spatial Map.w"
;

}
#line 1200 "inter/index-module/Chapter 4/Spatial Map.w"
;
			SpatialMap__find_submap_heat(sub);
		}
		LOGIF(SPATIAL_MAP, "\nPOSITIONING submap %d done: cooled by %d to %d "
			"at cost of %d drognas\n\n",
			sub->allocation_id, initial_heat - sub->heat, sub->heat,
			session->calc.drognas_spent - initial_spending);
	}
}

#line 1425 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__work_out_optimal_cutpoint(connected_submap *sub,
	faux_instance **from, faux_instance **to, int *way,
	faux_instance **from2, faux_instance **to2, int *way2) {
	index_session *session = sub->for_session;
	faux_instance *first = NULL; int size = 0;

	
{
#line 1454 "inter/index-module/Chapter 4/Spatial Map.w"
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub) {
		R->fimd.zone = 0; 
		size++;
		if (first == NULL) first = R;
	}
	if (size == 0) return FALSE;

}
#line 1431 "inter/index-module/Chapter 4/Spatial Map.w"
;
	first->fimd.zone = 1;

	int best_spread[EXPLORATION_RECORDS];
	faux_instance *best_from1[EXPLORATION_RECORDS], *best_to1[EXPLORATION_RECORDS];
	int best_dir1[EXPLORATION_RECORDS];
	faux_instance *best_from2[EXPLORATION_RECORDS], *best_to2[EXPLORATION_RECORDS];
	int best_dir2[EXPLORATION_RECORDS];

	int outer_contact_generation[CLIPBOARD_SIZE], outer_contact_dir[CLIPBOARD_SIZE];
	faux_instance *outer_contact_from[CLIPBOARD_SIZE], *outer_contact_to[CLIPBOARD_SIZE];
	
{
#line 1465 "inter/index-module/Chapter 4/Spatial Map.w"
	int i;
	for (i = 0; i < CLIPBOARD_SIZE; i++) {
		outer_contact_generation[i] = -1;
		outer_contact_from[i] = NULL; outer_contact_to[i] = NULL; outer_contact_dir[i] = -1;
	}
	for (i = 0; i < EXPLORATION_RECORDS; i++) {
		best_spread[i] = size+1; 
		best_from1[i] = NULL; best_to1[i] = NULL; best_dir1[i] = -1;
		best_from2[i] = NULL; best_to2[i] = NULL; best_dir2[i] = -1;
	}

}
#line 1442 "inter/index-module/Chapter 4/Spatial Map.w"
;

	SpatialMap__assign_generation_count(first, NULL, size, best_spread,
		best_from1, best_to1, best_dir1,
		best_from2, best_to2, best_dir2,
		outer_contact_generation, outer_contact_from, outer_contact_to, outer_contact_dir, session);

	
{
#line 1486 "inter/index-module/Chapter 4/Spatial Map.w"
	if ((size - best_spread[BEST_ONECUT_ER])/2 >= MIN_ONECUT_ZONE_SIZE) {
		*from = best_from1[BEST_ONECUT_ER];
		*to = best_to1[BEST_ONECUT_ER];
		*way = best_dir1[BEST_ONECUT_ER];
		return TRUE;
	}
	if ((size - best_spread[BEST_PARALLEL_TWOCUT_ER])/2 >= MIN_TWOCUT_ZONE_SIZE) {
		*from = best_from1[BEST_PARALLEL_TWOCUT_ER];
		*to = best_to1[BEST_PARALLEL_TWOCUT_ER];
		*way = best_dir1[BEST_PARALLEL_TWOCUT_ER];
		*from2 = best_from2[BEST_PARALLEL_TWOCUT_ER];
		*to2 = best_to2[BEST_PARALLEL_TWOCUT_ER];
		*way2 = best_dir2[BEST_PARALLEL_TWOCUT_ER];
		return TRUE;
	}
	if ((size - best_spread[BEST_TWOCUT_ER])/2 >= MIN_TWOCUT_ZONE_SIZE) {
		*from = best_from1[BEST_TWOCUT_ER];
		*to = best_to1[BEST_TWOCUT_ER];
		*way = best_dir1[BEST_TWOCUT_ER];
		*from2 = best_from2[BEST_TWOCUT_ER];
		*to2 = best_to2[BEST_TWOCUT_ER];
		*way2 = best_dir2[BEST_TWOCUT_ER];
		return TRUE;
	}

}
#line 1449 "inter/index-module/Chapter 4/Spatial Map.w"
;
	return FALSE;
}

#line 1519 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__assign_generation_count(faux_instance *at, faux_instance *from, int size,
	int *best_spread,
	faux_instance **best_from1, faux_instance **best_to1, int *best_dir1,
	faux_instance **best_from2, faux_instance **best_to2, int *best_dir2,
	int *contact_generation,
	faux_instance **contact_from, faux_instance **contact_to, int *contact_dir,
	index_session *session) {
	int rooms_visited = 0;
	int generation = at->fimd.zone, i;
	LOG_INDENT;
	int locking_to_neighbours = TRUE;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_slock(at, i, session);
		if (T) {
			
{
#line 1560 "inter/index-module/Chapter 4/Spatial Map.w"
	if ((T == at) || (T == from)) continue;
	int T_generation = T->fimd.zone;
	if (T_generation >= generation) continue;
	if ((T_generation > 0) && (T_generation < generation)) {
		int observed_generation = T_generation;
		faux_instance *observed_from = at;
		faux_instance *observed_to = T;
		int observed_dir = i;
		
{
#line 1704 "inter/index-module/Chapter 4/Spatial Map.w"
	int k;
	for (k = 0; k < CLIPBOARD_SIZE; k++)
		if ((contact_generation[k] == -1) ||
			(observed_generation <= contact_generation[k])) {
			int l;
			for (l = CLIPBOARD_SIZE-1; l > k; l--) {
				contact_generation[l] = contact_generation[l-1];
				contact_from[l] = contact_from[l-1]; contact_to[l] = contact_to[l-1];
				contact_dir[l] = contact_dir[l-1];
			}
			contact_generation[k] = observed_generation;
			contact_from[k] = observed_from; contact_to[k] = observed_to;
			contact_dir[k] = observed_dir;
			break;
		}

}
#line 1568 "inter/index-module/Chapter 4/Spatial Map.w"
;
		continue;
	}

}
#line 1533 "inter/index-module/Chapter 4/Spatial Map.w"
;
			
{
#line 1596 "inter/index-module/Chapter 4/Spatial Map.w"
	int inner_contact_generation[CLIPBOARD_SIZE], inner_contact_dir[CLIPBOARD_SIZE];
	faux_instance *inner_contact_from[CLIPBOARD_SIZE], *inner_contact_to[CLIPBOARD_SIZE];
	
{
#line 1617 "inter/index-module/Chapter 4/Spatial Map.w"
	int j;
	for (j = 0; j < CLIPBOARD_SIZE; j++) {
		inner_contact_generation[j] = -1;
		inner_contact_from[j] = NULL; inner_contact_to[j] = NULL; inner_contact_dir[j] = -1;
	}

}
#line 1598 "inter/index-module/Chapter 4/Spatial Map.w"
;

	T->fimd.zone = generation + 1;
	int rooms_explored_in_the_beyond = SpatialMap__assign_generation_count(T, at, size, best_spread,
		best_from1, best_to1, best_dir1,
		best_from2, best_to2, best_dir2,
		inner_contact_generation, inner_contact_from, inner_contact_to, inner_contact_dir, session);
	rooms_visited += rooms_explored_in_the_beyond;

	
{
#line 1630 "inter/index-module/Chapter 4/Spatial Map.w"
	int j;
	for (j = 0; j < CLIPBOARD_SIZE; j++) {
		int observed_generation = inner_contact_generation[j];
		if ((observed_generation > 0) && (observed_generation < generation)) {
			faux_instance *observed_from = inner_contact_from[j];
			faux_instance *observed_to = inner_contact_to[j];
			int observed_dir = inner_contact_dir[j];
			
{
#line 1704 "inter/index-module/Chapter 4/Spatial Map.w"
	int k;
	for (k = 0; k < CLIPBOARD_SIZE; k++)
		if ((contact_generation[k] == -1) ||
			(observed_generation <= contact_generation[k])) {
			int l;
			for (l = CLIPBOARD_SIZE-1; l > k; l--) {
				contact_generation[l] = contact_generation[l-1];
				contact_from[l] = contact_from[l-1]; contact_to[l] = contact_to[l-1];
				contact_dir[l] = contact_dir[l-1];
			}
			contact_generation[k] = observed_generation;
			contact_from[k] = observed_from; contact_to[k] = observed_to;
			contact_dir[k] = observed_dir;
			break;
		}

}
#line 1637 "inter/index-module/Chapter 4/Spatial Map.w"
;
		}
	}

}
#line 1607 "inter/index-module/Chapter 4/Spatial Map.w"
;
	if (locking_to_neighbours == FALSE)
		
{
#line 1646 "inter/index-module/Chapter 4/Spatial Map.w"
	int no_contacts_found = 0;
	int j;
	for (j = 0; j < CLIPBOARD_SIZE; j++)
		if (inner_contact_generation[j] > 0)
			no_contacts_found++;

	if (no_contacts_found < CLIPBOARD_SIZE) {
		int spread = size - 2*rooms_explored_in_the_beyond;
		if (spread < 0) spread = -spread;
		if (no_contacts_found == 0)
			
{
#line 1665 "inter/index-module/Chapter 4/Spatial Map.w"
	if (spread < best_spread[BEST_ONECUT_ER]) {
		best_spread[BEST_ONECUT_ER] = spread;
		best_from1[BEST_ONECUT_ER] = at;
		best_to1[BEST_ONECUT_ER] = T;
		best_dir1[BEST_ONECUT_ER] = i;
	}

}
#line 1656 "inter/index-module/Chapter 4/Spatial Map.w"

		else if (no_contacts_found == 1)
			
{
#line 1684 "inter/index-module/Chapter 4/Spatial Map.w"
	if (SpatialMap__read_slock(inner_contact_from[0], inner_contact_dir[0], session)
		== inner_contact_to[0]) break;
	int r = BEST_TWOCUT_ER;
	if ((inner_contact_dir[0] == i) || (inner_contact_dir[0] == SpatialMap__opposite(i, session)))
		r = BEST_PARALLEL_TWOCUT_ER;
	if (spread < best_spread[r]) {
		best_spread[r] = spread;
		best_from1[r] = at; best_to1[r] = T; best_dir1[r] = i;
		best_from2[r] = inner_contact_from[0];
		best_to2[r] = inner_contact_to[0];
		best_dir2[r] = inner_contact_dir[0];
	}

}
#line 1658 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}

}
#line 1609 "inter/index-module/Chapter 4/Spatial Map.w"
;

}
#line 1534 "inter/index-module/Chapter 4/Spatial Map.w"
;
		}
	}
	locking_to_neighbours = FALSE;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_smap(at, i, session);
		if (T) {
			
{
#line 1560 "inter/index-module/Chapter 4/Spatial Map.w"
	if ((T == at) || (T == from)) continue;
	int T_generation = T->fimd.zone;
	if (T_generation >= generation) continue;
	if ((T_generation > 0) && (T_generation < generation)) {
		int observed_generation = T_generation;
		faux_instance *observed_from = at;
		faux_instance *observed_to = T;
		int observed_dir = i;
		
{
#line 1704 "inter/index-module/Chapter 4/Spatial Map.w"
	int k;
	for (k = 0; k < CLIPBOARD_SIZE; k++)
		if ((contact_generation[k] == -1) ||
			(observed_generation <= contact_generation[k])) {
			int l;
			for (l = CLIPBOARD_SIZE-1; l > k; l--) {
				contact_generation[l] = contact_generation[l-1];
				contact_from[l] = contact_from[l-1]; contact_to[l] = contact_to[l-1];
				contact_dir[l] = contact_dir[l-1];
			}
			contact_generation[k] = observed_generation;
			contact_from[k] = observed_from; contact_to[k] = observed_to;
			contact_dir[k] = observed_dir;
			break;
		}

}
#line 1568 "inter/index-module/Chapter 4/Spatial Map.w"
;
		continue;
	}

}
#line 1541 "inter/index-module/Chapter 4/Spatial Map.w"
;
			
{
#line 1596 "inter/index-module/Chapter 4/Spatial Map.w"
	int inner_contact_generation[CLIPBOARD_SIZE], inner_contact_dir[CLIPBOARD_SIZE];
	faux_instance *inner_contact_from[CLIPBOARD_SIZE], *inner_contact_to[CLIPBOARD_SIZE];
	
{
#line 1617 "inter/index-module/Chapter 4/Spatial Map.w"
	int j;
	for (j = 0; j < CLIPBOARD_SIZE; j++) {
		inner_contact_generation[j] = -1;
		inner_contact_from[j] = NULL; inner_contact_to[j] = NULL; inner_contact_dir[j] = -1;
	}

}
#line 1598 "inter/index-module/Chapter 4/Spatial Map.w"
;

	T->fimd.zone = generation + 1;
	int rooms_explored_in_the_beyond = SpatialMap__assign_generation_count(T, at, size, best_spread,
		best_from1, best_to1, best_dir1,
		best_from2, best_to2, best_dir2,
		inner_contact_generation, inner_contact_from, inner_contact_to, inner_contact_dir, session);
	rooms_visited += rooms_explored_in_the_beyond;

	
{
#line 1630 "inter/index-module/Chapter 4/Spatial Map.w"
	int j;
	for (j = 0; j < CLIPBOARD_SIZE; j++) {
		int observed_generation = inner_contact_generation[j];
		if ((observed_generation > 0) && (observed_generation < generation)) {
			faux_instance *observed_from = inner_contact_from[j];
			faux_instance *observed_to = inner_contact_to[j];
			int observed_dir = inner_contact_dir[j];
			
{
#line 1704 "inter/index-module/Chapter 4/Spatial Map.w"
	int k;
	for (k = 0; k < CLIPBOARD_SIZE; k++)
		if ((contact_generation[k] == -1) ||
			(observed_generation <= contact_generation[k])) {
			int l;
			for (l = CLIPBOARD_SIZE-1; l > k; l--) {
				contact_generation[l] = contact_generation[l-1];
				contact_from[l] = contact_from[l-1]; contact_to[l] = contact_to[l-1];
				contact_dir[l] = contact_dir[l-1];
			}
			contact_generation[k] = observed_generation;
			contact_from[k] = observed_from; contact_to[k] = observed_to;
			contact_dir[k] = observed_dir;
			break;
		}

}
#line 1637 "inter/index-module/Chapter 4/Spatial Map.w"
;
		}
	}

}
#line 1607 "inter/index-module/Chapter 4/Spatial Map.w"
;
	if (locking_to_neighbours == FALSE)
		
{
#line 1646 "inter/index-module/Chapter 4/Spatial Map.w"
	int no_contacts_found = 0;
	int j;
	for (j = 0; j < CLIPBOARD_SIZE; j++)
		if (inner_contact_generation[j] > 0)
			no_contacts_found++;

	if (no_contacts_found < CLIPBOARD_SIZE) {
		int spread = size - 2*rooms_explored_in_the_beyond;
		if (spread < 0) spread = -spread;
		if (no_contacts_found == 0)
			
{
#line 1665 "inter/index-module/Chapter 4/Spatial Map.w"
	if (spread < best_spread[BEST_ONECUT_ER]) {
		best_spread[BEST_ONECUT_ER] = spread;
		best_from1[BEST_ONECUT_ER] = at;
		best_to1[BEST_ONECUT_ER] = T;
		best_dir1[BEST_ONECUT_ER] = i;
	}

}
#line 1656 "inter/index-module/Chapter 4/Spatial Map.w"

		else if (no_contacts_found == 1)
			
{
#line 1684 "inter/index-module/Chapter 4/Spatial Map.w"
	if (SpatialMap__read_slock(inner_contact_from[0], inner_contact_dir[0], session)
		== inner_contact_to[0]) break;
	int r = BEST_TWOCUT_ER;
	if ((inner_contact_dir[0] == i) || (inner_contact_dir[0] == SpatialMap__opposite(i, session)))
		r = BEST_PARALLEL_TWOCUT_ER;
	if (spread < best_spread[r]) {
		best_spread[r] = spread;
		best_from1[r] = at; best_to1[r] = T; best_dir1[r] = i;
		best_from2[r] = inner_contact_from[0];
		best_to2[r] = inner_contact_to[0];
		best_dir2[r] = inner_contact_dir[0];
	}

}
#line 1658 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}

}
#line 1609 "inter/index-module/Chapter 4/Spatial Map.w"
;

}
#line 1542 "inter/index-module/Chapter 4/Spatial Map.w"
;
		}
	}
	LOG_OUTDENT;
	return rooms_visited + 1;
}

#line 1735 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__divide_into_zones_onecut(connected_submap *sub, faux_instance *R1,
	faux_instance *R2, int *Z1_count, int *Z2_count, int Z1, int Z2, index_session *session) {
	if (R1 == R2) internal_error("can't divide");
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub) R->fimd.zone = 0;
	R1->fimd.zone = Z1; R2->fimd.zone = Z2;
	*Z1_count = 0; *Z2_count = 0;
	int contacts = 0;
	*Z1_count = SpatialMap__divide_into_zones_onecut_r(R1, NULL, R1, R2, &contacts, session);
	if (contacts > 0) return FALSE;
	*Z2_count = SpatialMap__divide_into_zones_onecut_r(R2, NULL, R2, R1, &contacts, session);
	LOOP_OVER_SUBMAP(R, sub)
		if (R->fimd.zone == 0)
			R->fimd.zone = Z1;
	if ((R1->fimd.zone == Z1) && (R2->fimd.zone == Z2) &&
		((*Z1_count) > 1) && ((*Z2_count) > 1)) return TRUE;
	return FALSE;
}

#line 1764 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__divide_into_zones_onecut_r(faux_instance *at, faux_instance *from,
	faux_instance *our_capital, faux_instance *foreign_capital, int *borders,
	index_session *session) {
	int rooms_visited = 0;
	int our_zone = at->fimd.zone, i;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_slock(at, i, session);
		if (T) 
{
#line 1781 "inter/index-module/Chapter 4/Spatial Map.w"
	int T_zone = T->fimd.zone, foreign_zone = foreign_capital->fimd.zone;
	if (T_zone == our_zone) continue;
	if ((at == our_capital) && (T == foreign_capital)) continue;
	if ((at == foreign_capital) && (T == our_capital)) continue;
	if (T_zone == foreign_zone) { (*borders)++; continue; }
	T->fimd.zone = our_zone;
	rooms_visited +=
		SpatialMap__divide_into_zones_onecut_r(T, at, our_capital, foreign_capital, borders, session);

}
#line 1771 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_smap(at, i, session);
		if (T) 
{
#line 1781 "inter/index-module/Chapter 4/Spatial Map.w"
	int T_zone = T->fimd.zone, foreign_zone = foreign_capital->fimd.zone;
	if (T_zone == our_zone) continue;
	if ((at == our_capital) && (T == foreign_capital)) continue;
	if ((at == foreign_capital) && (T == our_capital)) continue;
	if (T_zone == foreign_zone) { (*borders)++; continue; }
	T->fimd.zone = our_zone;
	rooms_visited +=
		SpatialMap__divide_into_zones_onecut_r(T, at, our_capital, foreign_capital, borders, session);

}
#line 1775 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}
	return rooms_visited + 1;
}

#line 1795 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__divide_into_zones_twocut(faux_instance *div_F1, faux_instance *div_T1,
	faux_instance *other_F, faux_instance *div_T2, int Z1, int Z2, index_session *session) {
	connected_submap *sub = div_F1->fimd.submap;
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub) R->fimd.zone = 0;
	div_F1->fimd.zone = Z1; div_T1->fimd.zone = Z2;
	SpatialMap__divide_into_zones_twocut_r(div_F1, div_F1, div_T1, other_F, div_T2, session);
	SpatialMap__divide_into_zones_twocut_r(div_T1, div_F1, div_T1, other_F, div_T2, session);
}

#line 1806 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__divide_into_zones_twocut_r(faux_instance *at, faux_instance *not_X1,
	faux_instance *not_Y1, faux_instance *not_X2, faux_instance *not_Y2, index_session *session) {
	int Z = at->fimd.zone, i;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_slock(at, i, session);
		if (T) 
{
#line 1820 "inter/index-module/Chapter 4/Spatial Map.w"
	if ((T != at) && (T->fimd.zone == 0)) {
		if (((at == not_X1) && (T == not_Y1)) || ((at == not_Y1) && (T == not_X1)))
			continue;
		if (((at == not_X2) && (T == not_Y2)) || ((at == not_Y2) && (T == not_X2)))
			continue;
		T->fimd.zone = Z;
		SpatialMap__divide_into_zones_twocut_r(T, not_X1, not_Y1, not_X2, not_Y2, session);
	}

}
#line 1811 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_smap(at, i, session);
		if (T) 
{
#line 1820 "inter/index-module/Chapter 4/Spatial Map.w"
	if ((T != at) && (T->fimd.zone == 0)) {
		if (((at == not_X1) && (T == not_Y1)) || ((at == not_Y1) && (T == not_X1)))
			continue;
		if (((at == not_X2) && (T == not_Y2)) || ((at == not_Y2) && (T == not_X2)))
			continue;
		T->fimd.zone = Z;
		SpatialMap__divide_into_zones_twocut_r(T, not_X1, not_Y1, not_X2, not_Y2, session);
	}

}
#line 1815 "inter/index-module/Chapter 4/Spatial Map.w"
;
	}
}

#line 1844 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__save_component_positions(connected_submap *sub) {
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub)
		R->fimd.saved_gridpos = Room_position(R);
}

#line 1850 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__restore_component_positions(connected_submap *sub) {
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub)
		SpatialMap__set_room_position(R, R->fimd.saved_gridpos);
}

#line 1882 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__cool_submap(connected_submap *sub) {
	index_session *session = sub->for_session;
	int initial_heat = SpatialMap__find_submap_heat(sub), initial_spending = session->calc.drognas_spent;
	LOGIF(SPATIAL_MAP, "\nTACTIC: Cooling submap %d: initial heat %d\n",
		sub->allocation_id, sub->heat);
	int heat_before_round = initial_heat;
	int rounds = 0;
	while (TRUE) {
		LOGIF(SPATIAL_MAP, "Cooling round %d.\n", ++rounds);
		faux_instance *R;
		LOOP_OVER_SUBMAP(R, sub) R->fimd.cooled = FALSE;
		SpatialMap__save_component_positions(sub);
		LOOP_OVER_SUBMAP(R, sub) SpatialMap__cool_component_from(sub, R);
		SpatialMap__find_submap_heat(sub);
		if (sub->heat == 0) break;
		if (sub->heat >= heat_before_round) {
			SpatialMap__restore_component_positions(sub);
			SpatialMap__find_submap_heat(sub);
			LOGIF(SPATIAL_MAP, "Cooling round %d raised heat, so undone.\n", rounds);
			break;
		} else {
			LOGIF(SPATIAL_MAP, "Cooling round %d leaves penalty %d.\n", rounds, sub->heat);
		}
		heat_before_round = sub->heat;
	}
	LOGIF(SPATIAL_MAP,
		"Cooling submap %d done (%d round(s)): cooled by %d at cost of %d drognas\n\n",
		sub->allocation_id, rounds,
		initial_heat - sub->heat, session->calc.drognas_spent - initial_spending);
	session->calc.cooling_spending += session->calc.drognas_spent - initial_spending;
}

#line 1921 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__cool_component_from(connected_submap *sub, faux_instance *R) {
	if (R->fimd.cooled) return;
	index_session *session = sub->for_session;
	R->fimd.cooled = TRUE;

	int exit_heats[MAX_DIRECTIONS];
	faux_instance *exit_rooms[MAX_DIRECTIONS];
	
{
#line 1933 "inter/index-module/Chapter 4/Spatial Map.w"
	int i;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		exit_heats[i] = SpatialMap__find_exit_heat(R, i, session);
		exit_rooms[i] = SpatialMap__read_smap(R, i, session);
	}

}
#line 1928 "inter/index-module/Chapter 4/Spatial Map.w"
;
	
{
#line 1970 "inter/index-module/Chapter 4/Spatial Map.w"
	while (TRUE) {
		int i, exits_cooled = 0;
		LOOP_OVER_LATTICE_DIRECTIONS(i)
			if (exit_heats[i] > 0) {
				int j;
				LOOP_OVER_LATTICE_DIRECTIONS(j)
					if ((exit_heats[j] == 0) && (exit_rooms[i] == exit_rooms[j])) {
						exit_heats[i] = 0; exits_cooled++;
					}
				if (exit_heats[i] > 0) {
					SpatialMap__cool_exit(R, i, session);
					exit_heats[i] = 0; exits_cooled++;
					SpatialMap__cool_component_from(sub, exit_rooms[i]);
					LOOP_OVER_LATTICE_DIRECTIONS(j)
						if ((exit_heats[j] > 0) && (exit_rooms[i] == exit_rooms[j])) {
							exit_heats[j] = 0; exits_cooled++;
						}
				}
			}
		if (exits_cooled == 0) break;
	}

}
#line 1929 "inter/index-module/Chapter 4/Spatial Map.w"
;
}

#line 2000 "inter/index-module/Chapter 4/Spatial Map.w"
faux_instance *saved_to; vector Saved_position;
void SpatialMap__undo_cool_exit(index_session *session) {
	SpatialMap__move_room_to(saved_to, Saved_position, session);
	LOGIF(SPATIAL_MAP_WORKINGS, "Undoing move of %S\n", FauxInstances__get_name(saved_to));
}

#line 2006 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__cool_exit(faux_instance *R, int exit, index_session *session) {
	faux_instance *to = SpatialMap__read_smap(R, exit, session);
	saved_to = to; Saved_position = Room_position(to);

	vector D = SpatialMap__direction_as_vector(exit, session);

	int length = R->fimd.exit_lengths[exit];
	vector N = Geometry__vec_plus(Room_position(R), Geometry__vec_scale(length, D));

	if (Geometry__vec_eq(Room_position(to), N)) return;

	SpatialMap__move_room_to(saved_to, N, session);
	LOGIF(SPATIAL_MAP_WORKINGS, "Moving %S %s from %S: now at (%d,%d,%d)\n",
		FauxInstances__get_name(to), SpatialMap__find_icon_label(exit, session),
		FauxInstances__get_name(R), N.x, N.y, N.z);
}

#line 2037 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__quench_submap(connected_submap *sub, faux_instance *avoid1,
	faux_instance *avoid2) {
	index_session *session = sub->for_session;
	int initial_heat = SpatialMap__find_submap_heat(sub),
		initial_spending = session->calc.drognas_spent;
	LOGIF(SPATIAL_MAP, "\nTACTIC: Quenching submap %d: initial heat %d\n",
		sub->allocation_id, sub->heat);
	faux_instance *R;
	int heat = sub->heat, last_heat = sub->heat + 1, rounds = 0;
	while (heat < last_heat) {
		LOGIF(SPATIAL_MAP, "Quenching round %d begins with heat at %d.\n", ++rounds, heat);
		LOG_INDENT;
		last_heat = heat;
		int successes = 0;
		LOOP_OVER_SUBMAP(R, sub) {
			int i;
			LOOP_OVER_LATTICE_DIRECTIONS(i)
				if (SpatialMap__find_exit_heat(R, i, session) > 0)
					
{
#line 2067 "inter/index-module/Chapter 4/Spatial Map.w"
	faux_instance *T = SpatialMap__read_smap(R, i, session);
	if ((T == avoid1) && (R == avoid2)) continue;
	if ((T == avoid2) && (R == avoid1)) continue;
	LOGIF(SPATIAL_MAP_WORKINGS, "Quenching %S %s to %S.\n",
		FauxInstances__get_name(R), SpatialMap__find_icon_label(i, session),
		FauxInstances__get_name(T));
	SpatialMap__cool_exit(R, i, session);
	int h = SpatialMap__find_submap_heat(sub);
	if (h >= heat) {
		SpatialMap__undo_cool_exit(session);
		LOGIF(SPATIAL_MAP_WORKINGS, "Undoing: would have resulted in heat %d\n", h);
	} else {
		heat = h;
		LOGIF(SPATIAL_MAP_WORKINGS, "Accepting: reduces heat to %d\n", h);
		successes++;
	}

}
#line 2055 "inter/index-module/Chapter 4/Spatial Map.w"
;
		}
		LOG_OUTDENT;
		LOGIF(SPATIAL_MAP, "Quenching round %d had %d success(es).\n", rounds, successes);
	}
	LOGIF(SPATIAL_MAP, "Quenching submap %d done: cooled by %d at cost of %d drognas\n",
		sub->allocation_id, initial_heat - sub->heat,
		session->calc.drognas_spent - initial_spending);
	session->calc.quenching_spending += session->calc.drognas_spent - initial_spending;
}

#line 2095 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__diffuse_submap(connected_submap *sub) {
	index_session *session = sub->for_session;
	int initial_heat = SpatialMap__find_submap_heat(sub),
		initial_spending = session->calc.drognas_spent;
	LOGIF(SPATIAL_MAP, "\nTACTIC: Diffusing submap %d: initial heat %d\n",
		sub->allocation_id, sub->heat);
	faux_instance *R;
	int heat = sub->heat, last_heat = sub->heat + 1, rounds = 0;
	while (heat < last_heat) {
		LOGIF(SPATIAL_MAP, "Diffusion round %d with heat at %d.\n", ++rounds, heat);
		LOG_INDENT;
		last_heat = heat;
		LOOP_OVER_SUBMAP(R, sub) {
			int i;
			LOOP_OVER_LATTICE_DIRECTIONS(i) {
				faux_instance *T = SpatialMap__read_smap(R, i, session);
				if (T)
					
{
#line 2131 "inter/index-module/Chapter 4/Spatial Map.w"
	int L = R->fimd.exit_lengths[i];
	if (L > -1) {
		LOGIF(SPATIAL_MAP_WORKINGS, "Lengthening %S %s to %S to %d.\n",
			FauxInstances__get_name(R), SpatialMap__find_icon_label(i, session),
			FauxInstances__get_name(T), L+1);
		LOG_INDENT;
		SpatialMap__save_component_positions(sub);

		vector O = Room_position(R);
		R->fimd.exit_lengths[i] = L+1;
		SpatialMap__cool_exit(R, i, session);
		vector D = Geometry__vec_minus(Room_position(R), O);
		faux_instance *S;
		LOOP_OVER_SUBMAP(S, sub) S->fimd.zone = 1;
		SpatialMap__diffuse_across(R, T, session);
		LOOP_OVER_SUBMAP(S, sub)
			if ((S->fimd.zone == 2) && (S != R))
				SpatialMap__translate_room(S, D);
		SpatialMap__find_submap_heat(sub);

		if (sub->heat >= heat) {
			SpatialMap__restore_component_positions(sub);
			R->fimd.exit_lengths[i] = L;
			SpatialMap__find_submap_heat(sub);
			LOGIF(SPATIAL_MAP_WORKINGS, "Lengthening left heat undecreased at %d.\n", sub->heat);
			LOG_OUTDENT;
		} else {
			LOGIF(SPATIAL_MAP_WORKINGS, "Lengthening reduced heat to %d.\n", sub->heat);
			heat = sub->heat;
			LOG_OUTDENT;
			break;
		}
	}

}
#line 2112 "inter/index-module/Chapter 4/Spatial Map.w"
;
			}
		}
		LOG_OUTDENT;
	}
	LOGIF(SPATIAL_MAP, "Diffusing submap %d done after %d round(s): "
		"cooled by %d at cost of %d drognas\n",
		sub->allocation_id, rounds,
		initial_heat - sub->heat, session->calc.drognas_spent - initial_spending);
	session->calc.diffusion_spending += session->calc.drognas_spent - initial_spending;
}

#line 2170 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__diffuse_across(faux_instance *at, faux_instance *avoiding,
	index_session *session) {
	at->fimd.zone = 2;
	int i;
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_slock(at, i, session);
		if ((T) && (T->fimd.zone == 1)) SpatialMap__diffuse_across(T, avoiding, session);
	}
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_smap(at, i, session);
		if ((T) && (T->fimd.zone == 1) && (T != avoiding) &&
			(SpatialMap__find_exit_heat(at, i, session) == 0))
			SpatialMap__diffuse_across(T, avoiding, session);
	}
}

#line 2202 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__radiate_submap(connected_submap *sub) {
	index_session *session = sub->for_session;
	int initial_heat = SpatialMap__find_submap_heat(sub),
		initial_spending = session->calc.drognas_spent;
	LOGIF(SPATIAL_MAP, "\nTACTIC: Radiating submap %d: initial heat %d\n",
		sub->allocation_id, sub->heat);
	faux_instance *R;
	int heat = sub->heat, last_heat = sub->heat + 1, rounds = 0;
	while (heat < last_heat) {
		LOGIF(SPATIAL_MAP, "Radiation round %d with heat at %d.\n", ++rounds, heat);
		LOG_INDENT;
		last_heat = heat;
		LOOP_OVER_SUBMAP(R, sub) {
			int i;
			LOOP_OVER_LATTICE_DIRECTIONS(i) {
				faux_instance *T = SpatialMap__read_smap(R, i, session);
				if (T) {
					if (SpatialMap__exit_aligned(R, i, sub->for_session) == FALSE)
						
{
#line 2243 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP_WORKINGS, "Map misaligned on %S %s to %S.\n",
		FauxInstances__get_name(R), SpatialMap__find_icon_label(i, session),
		FauxInstances__get_name(T));
	LOG_INDENT;
	int j;
	vector O = Room_position(R);
	LOOP_OVER_LATTICE_DIRECTIONS(j) {
		vector E = SpatialMap__direction_as_vector(j, session);
		int L;
		for (L = 1; L <= MAX_RADIATION_DISTANCE; L++) {
			vector D = Geometry__vec_scale(L, E);
			SpatialMap__set_room_position(R, Geometry__vec_plus(O, D));
			if (SpatialMap__exit_aligned(R, i, sub->for_session))
				
{
#line 2266 "inter/index-module/Chapter 4/Spatial Map.w"
	LOGIF(SPATIAL_MAP_WORKINGS, "Aligned at offset %d, %d, %d\n", D.x, D.y, D.z);
	SpatialMap__save_component_positions(sub);
	faux_instance *S;
	LOOP_OVER_SUBMAP(S, sub) S->fimd.zone = 1;
	SpatialMap__radiate_across(R, T, j, session);
	LOOP_OVER_SUBMAP(S, sub)
		if ((S->fimd.zone == 2) && (S != R)) {
			LOGIF(SPATIAL_MAP_WORKINGS, "Comoving %S\n", FauxInstances__get_name(S));
			SpatialMap__translate_room(S, D);
		}
	SpatialMap__find_submap_heat(sub);
	if (sub->heat >= heat) {
		SpatialMap__restore_component_positions(sub);
		LOGIF(SPATIAL_MAP_WORKINGS,
			"Radiating left heat undecreased at %d.\n", sub->heat);
	} else {
		LOGIF(SPATIAL_MAP_WORKINGS,
			"Radiating reduced heat to %d.\n", sub->heat);
		heat = sub->heat;
		goto Escape;
	}

}
#line 2256 "inter/index-module/Chapter 4/Spatial Map.w"
;
		}
		SpatialMap__set_room_position(R, O);
	}
	Escape: ;
	LOG_OUTDENT;

}
#line 2220 "inter/index-module/Chapter 4/Spatial Map.w"
;
				}
			}
		}
		LOG_OUTDENT;
	}
	SpatialMap__find_submap_heat(sub);
	LOGIF(SPATIAL_MAP, "Radiating submap %d done after %d round(s): "
		"cooled by %d at cost of %d drognas\n",
		sub->allocation_id, rounds,
		initial_heat - sub->heat, session->calc.drognas_spent - initial_spending);
	session->calc.radiation_spending += session->calc.drognas_spent - initial_spending;
}

#line 2302 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__radiate_across(faux_instance *at, faux_instance *avoiding,
	int not_this_way, index_session *session) {
	at->fimd.zone = 2;
	int i, not_this_way_either = SpatialMap__opposite(not_this_way, session);
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_slock(at, i, session);
		if ((T) && (T->fimd.zone == 1))
			SpatialMap__radiate_across(T, avoiding, not_this_way, session);
	}
	LOOP_OVER_LATTICE_DIRECTIONS(i) {
		faux_instance *T = SpatialMap__read_smap(at, i, session);
		if ((T) && (T->fimd.zone == 1) && (T != avoiding) &&
			(i != not_this_way) && (i != not_this_way_either))
			SpatialMap__radiate_across(T, avoiding, not_this_way, session);
	}
}

#line 2330 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__explode_submap(connected_submap *sub) {
	index_session *session = sub->for_session;
	int initial_heat = SpatialMap__find_submap_heat(sub),
		initial_spending = session->calc.drognas_spent;
	LOGIF(SPATIAL_MAP, "\nTACTIC: Exploding submap %d: initial heat %d\n",
		sub->allocation_id, sub->heat);
	int keep_trying = TRUE, moves = 0, explosion_distance = MAX_EXPLOSION_DISTANCE;
	while (keep_trying) {
		keep_trying = FALSE;
		faux_instance *R;
		LOOP_OVER_SUBMAP(R, sub) {
			vector At = Room_position(R);
			if (SpatialMap__occupied_in_submap(sub, At) >= 2) {
				LOGIF(SPATIAL_MAP, "Collision: pushing %S away\n",
					FauxInstances__get_name(R));
				int x, y, coldest = FUSION_POINT;
				vector Coldest = Geometry__vec(explosion_distance + 1, 0, 0);
				for (x = -explosion_distance; x<=explosion_distance; x++)
					for (y = -explosion_distance; y<=explosion_distance; y++) {
						vector V = Geometry__vec_plus(At, Geometry__vec(x, y, 0));
						if ((V.x != 0) || (V.y != 0)) {
							if (SpatialMap__occupied_in_submap(sub, V) == 0) {
								SpatialMap__move_room_to(R, V, session);
								int h = SpatialMap__find_submap_heat(sub);
								if (h < coldest) { Coldest = V; coldest = h; }
							}
						}
					}
				if (coldest < FUSION_POINT) {
					SpatialMap__move_room_to(R, Geometry__vec_plus(At, Coldest), session);
					LOGIF(SPATIAL_MAP, "Moving %S to blank offset (%d,%d,%d) for heat %d\n",
						FauxInstances__get_name(R), Coldest.x, Coldest.y, Coldest.z, coldest);
				} else {
					explosion_distance++;
				}
				keep_trying = TRUE;
				moves++;
				break;
			}
		}
	}
	SpatialMap__find_submap_heat(sub);
	LOGIF(SPATIAL_MAP, "Exploding submap %d done after %d move(s): "
		"cooled by %d at cost of %d drognas\n",
		sub->allocation_id, moves,
		initial_heat - sub->heat, session->calc.drognas_spent - initial_spending);
	session->calc.explosion_spending += session->calc.drognas_spent - initial_spending;
}

#line 2528 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__compare_components(const void *ent1, const void *ent2) {
	const connected_submap *mc1 = *((const connected_submap **) ent1);
	const connected_submap *mc2 = *((const connected_submap **) ent2);
	int d = mc2->bounds.population - mc1->bounds.population;
	if (d != 0) return d;
	if (mc1->bounds.population == 1) {
		faux_instance *R1 = mc1->first_room_in_submap;
		faux_instance *R2 = mc2->first_room_in_submap;
		if ((R1) && (R2)) { 
			faux_instance *reg1 = FauxInstances__region_of(R1);
			faux_instance *reg2 = FauxInstances__region_of(R2);
			if ((reg1) && (reg2 == NULL)) return -1;
			if ((reg1 == NULL) && (reg2)) return 1;
			if (reg1) {
				d = reg1->allocation_id - reg2->allocation_id;
				if (d != 0) return d;
			}
			d = R1->allocation_id - R2->allocation_id;
			if (d != 0) return d;
		}
	}
	return mc1->allocation_id - mc2->allocation_id;
}

#line 2557 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__component_is_adjoining(connected_submap *sub) {
	if (SpatialMap__no_links_to_placed_components(sub) > 0) return TRUE;
	return FALSE;
}

#line 2562 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__component_is_isolated(connected_submap *sub) {
	if (SpatialMap__no_links_to_other_components(sub) == 0) return TRUE;
	return FALSE;
}

#line 2571 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__find_component_placement_heat(connected_submap *sub) {
	connected_submap *other;
	linked_list *LS = Indexing__get_list_of_submaps(sub->for_session);
	LOOP_OVER_SUBMAPS(other)
		if (other->positioned) {
			faux_instance *R;
			LOOP_OVER_SUBMAP(R, sub)
				if (SpatialMap__occupied_in_submap(other, Room_position(R)))
					return FUSION_POINT;
		}
	int heat = SpatialMap__find_cross_component_heat(sub);
	if (heat >= FUSION_POINT) heat = FUSION_POINT - 1;
	return heat;
}

#line 2589 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__find_cross_component_heat(connected_submap *sub) {
	int heat = 0;
	SpatialMap__cross_component_links(sub, NULL, NULL, &heat, TRUE);
	return heat;
}

#line 2595 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__find_link_to_placed_components(connected_submap *sub,
	faux_instance **outer, faux_instance **inner) {
	SpatialMap__cross_component_links(sub, outer, inner, NULL, TRUE);
}

#line 2600 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__no_links_to_placed_components(connected_submap *sub) {
	return SpatialMap__cross_component_links(sub, NULL, NULL, NULL, TRUE);
}

#line 2604 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__no_links_to_other_components(connected_submap *sub) {
	return SpatialMap__cross_component_links(sub, NULL, NULL, NULL, FALSE);
}

#line 2617 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__cross_component_links(connected_submap *sub, faux_instance **outer,
	faux_instance **inner, int *heat, int posnd) {
	index_session *session = sub->for_session;
	faux_instance_set *faux_set = Indexing__get_set_of_instances(sub->for_session);
	int no_links = 0;
	if (heat) *heat = 0;
	faux_instance *R;
	LOOP_OVER_SUBMAP(R, sub) {
		int d;
		LOOP_OVER_NONLATTICE_DIRECTIONS(d) {
			faux_instance *R2 = SpatialMap__read_smap_cross(R, d, session);
			if ((R2) && (R2->fimd.submap != sub)) {
				if ((posnd == FALSE) || (R2->fimd.submap->positioned)) {
					no_links++;
					if (inner) *inner = R; if (outer) *outer = R2;
					if (heat) *heat = SpatialMap__heat_sum(*heat,
						SpatialMap__find_cross_link_heat(R, R2, d));
				}
			}
		}
		faux_instance *S;
		LOOP_OVER_FAUX_ROOMS(faux_set, S) {
			if (S->fimd.submap == sub) continue;
			if ((posnd) && (S->fimd.submap->positioned == FALSE)) continue;
			int d;
			LOOP_OVER_NONLATTICE_DIRECTIONS(d) {
				faux_instance *R2 = SpatialMap__read_smap_cross(S, d, session);
				if ((R2) && (R2->fimd.submap == sub)) {
					no_links++;
					if (outer) *outer = S; if (inner) *inner = R2;
					if (heat) *heat = SpatialMap__heat_sum(*heat,
						SpatialMap__find_cross_link_heat(S, R2, d));
				}
			}
		}
	}
	if (no_links == 0) 
{
#line 2663 "inter/index-module/Chapter 4/Spatial Map.w"
	if (sub->bounds.population == 1) {
		faux_instance *R = sub->first_room_in_submap;
		if (R) { 
			faux_instance *reg = FauxInstances__region_of(R);
			if (reg) {
				faux_instance *S, *closest_S = NULL;
				int closest = 0;
				LOOP_OVER_FAUX_ROOMS(faux_set, S)
					if ((S != R) && (FauxInstances__region_of(S) == reg))
						if ((posnd == FALSE) || (S->fimd.submap->positioned)) {
							int diff = 2*(R->allocation_id - S->allocation_id);
							if (diff < 0) diff = 1-diff;
							if ((closest_S == NULL) || (diff < closest)) {
								closest = diff; closest_S = S;
							}
						}
				if (closest_S) {
					LOGIF(SPATIAL_MAP, "vdW force between %S and %S\n",
						FauxInstances__get_name(R), FauxInstances__get_name(closest_S));
					no_links++;
					if (outer) *outer = closest_S; if (inner) *inner = R;
					if (heat) *heat = SpatialMap__heat_sum(*heat,
						SpatialMap__find_cross_link_heat(closest_S, R, 3));
				}
			}
		}
	}

}
#line 2653 "inter/index-module/Chapter 4/Spatial Map.w"
;
	return no_links;
}

#line 2698 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__find_cross_link_heat(faux_instance *R, faux_instance *S, int dir) {
	if ((R == NULL) || (S == NULL)) internal_error("bad room distance");
	return SpatialMap__component_metric(Room_position(R), Room_position(S), dir);
}

#line 2703 "inter/index-module/Chapter 4/Spatial Map.w"
int SpatialMap__component_metric(vector P1, vector P2, int dir) {
	vector D = Geometry__vec_minus(P1, P2);
	int b = 0;
	if ((dir == 10) || (dir == 11)) { 
		if (D.x > 0) b++;
		if (D.x < 0) b--;
		if (D.y > 0) b--;
		if (D.y < 0) b++;
		if (dir == 11) b = -b;
		b += 2;
	}
	if (dir == 3) { 
		if (D.y > 0) b++;
		if (D.y < 0) b--;
		b += 2;
	}
	return 2*b + D.x*D.x + D.y*D.y + 100*D.z*D.z;
}

#line 2761 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__index_room_connections(OUTPUT_STREAM, faux_instance *R,
	index_session *session) {
	text_stream *RW = FauxInstances__get_name(R); 
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	faux_instance *dir;
	LOOP_OVER_FAUX_DIRECTIONS(faux_set, dir) {
		int i = dir->direction_index;
		faux_instance *opp = FauxInstances__opposite_direction(dir);
		int od = opp?(opp->direction_index):(-1);
		faux_instance *D = NULL;
		faux_instance *S = SpatialMap__room_exit(R, i, &D);
		if ((S) || (D)) {
			HTML__open_indented_p(OUT, 1, "tight");
			char *icon = "e_arrow";
			if ((S) && (D)) icon = "e_arrow_door";
			else if (D) icon = "e_arrow_door_blocked";
			HTML_TAG_WITH("img", "border=0 src=inform:/map_icons/%s.png", icon);
			WRITE("&nbsp;");
			FauxInstances__write_name(OUT, dir);
			WRITE(" to ");
			if (S) {
				FauxInstances__write_name(OUT, S);
				if (D) {
					WRITE(" via ");
					FauxInstances__write_name(OUT, D);
				}
			} else {
				FauxInstances__write_name(OUT, D);
				WRITE(" (a door)");
			}
			if ((S) && (opp)) {
				faux_instance *B = SpatialMap__room_exit(S, od, NULL);
				if (B == NULL) {
					WRITE(" (but ");
					FauxInstances__write_name(OUT, opp);
					WRITE(" from ");
					FauxInstances__write_name(OUT, S);
					WRITE(" is nowhere)");
				} else if (B != R) {
					WRITE(" (but ");
					FauxInstances__write_name(OUT, opp);
					WRITE(" from ");
					FauxInstances__write_name(OUT, S);
					WRITE(" is ");
					FauxInstances__write_name(OUT, B);
					WRITE(")");
				}
			}
			int at = R->fimd.exits_set_at[i];
			if (at > 0) IndexUtilities__link(OUT, at);
			HTML_CLOSE("p");
		}
	}
	int k = 0;
	LOOP_OVER_FAUX_DIRECTIONS(faux_set, dir) {
		int i = dir->direction_index;
		if (SpatialMap__room_exit(R, i, NULL)) continue;
		k++;
		if (k == 1) {
			HTML__open_indented_p(OUT, 1, "hanging");
			WRITE("<i>add:</i> ");
		} else {
			WRITE("; ");
		}
		TEMPORARY_TEXT(TEMP)
		text_stream *DW = FauxInstances__get_name(dir); 
		WRITE_TO(TEMP, "%S", DW);
		Str__put_at(TEMP, 0, Characters__toupper(Str__get_at(TEMP, 0)));
		WRITE_TO(TEMP, " from ");
		if (Str__len(RW) > 0) WRITE_TO(TEMP, "%S", RW);
		else WRITE_TO(TEMP, "here");
		WRITE_TO(TEMP, " is .[=0x000A=]");
		PasteButtons__paste_text(OUT, TEMP);
		DISCARD_TEXT(TEMP)
		WRITE("&nbsp;%S", DW);
	}
	if (k>0) HTML_CLOSE("p");
}

#line 2843 "inter/index-module/Chapter 4/Spatial Map.w"
void SpatialMap__perform_map_internal_test(OUTPUT_STREAM, index_session *session) {
	connected_submap *sub;
	linked_list *LS = Indexing__get_list_of_submaps(session);
	LOOP_OVER_SUBMAPS(sub) {
		WRITE("Map component %d: extent (%d...%d, %d...%d, %d...%d): population %d\n",
			sub->allocation_id,
			sub->bounds.corner0.x, sub->bounds.corner1.x,
			sub->bounds.corner0.y, sub->bounds.corner1.y,
			sub->bounds.corner0.z, sub->bounds.corner1.z,
			sub->bounds.population);
		faux_instance *R;
		LOOP_OVER_SUBMAP(R, sub) {
			WRITE("%3d, %3d, %3d:   ",
				Room_position(R).x,
				Room_position(R).y,
				Room_position(R).z);
			FauxInstances__write_name(OUT, R);
			if (R == FauxInstances__benchmark(session)) WRITE("  (benchmark)");
			WRITE("\n");
		}
		WRITE("\n");
	}
}

#line 27 "inter/index-module/Chapter 4/Render HTML Map.w"
faux_instance **room_grid = NULL;
int *icon_grid = NULL, *exit_grid = NULL;

#line 30 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__calculate_map_grid(index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	
{
#line 39 "inter/index-module/Chapter 4/Render HTML Map.w"
	int size_needed = Geometry__cuboid_volume(session->calc.Universe), x;

	room_grid = (faux_instance **)
		(Memory__calloc(size_needed, sizeof(faux_instance *), MAP_INDEX_MREASON));
	for (x=0; x<size_needed; x++) room_grid[x] = NULL;

	icon_grid = (int *)
		(Memory__calloc(25*size_needed, sizeof(int), MAP_INDEX_MREASON));
	exit_grid = (int *)
		(Memory__calloc(25*size_needed, sizeof(int), MAP_INDEX_MREASON));
	for (x=0; x<25*size_needed; x++) {
		icon_grid[x] = 0;
		exit_grid[x] = -1;
	}

}
#line 32 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	
{
#line 55 "inter/index-module/Chapter 4/Render HTML Map.w"
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		room_grid[ROOM_GRID_POS(Room_position(R))] = R;

}
#line 33 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	
{
#line 60 "inter/index-module/Chapter 4/Render HTML Map.w"
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R) {
		int exit;
		LOOP_OVER_STORY_DIRECTIONS(exit)
			if (SpatialMap__direction_is_mappable(exit, session)) {
				faux_instance *D = NULL; 
				faux_instance *T = SpatialMap__room_exit(R, exit, &D); 
				if ((T) || (D))
					
{
#line 107 "inter/index-module/Chapter 4/Render HTML Map.w"
	int i1, i2;
	SpatialMap__cell_position_for_direction(exit, &i1, &i2, session);
	int bitmap = 0;
	if (D) {
		if (T) bitmap |= DOOR2_MAPBIT;
		else bitmap |= DOOR1_MAPBIT;
	}
	if (T) {
		bitmap |= EXIT_MAPBIT;
		vector E = SpatialMap__direction_as_vector(exit, session);
		if ((Geometry__vec_eq(E, Zero_vector) == FALSE) &&
			(SpatialMap__direction_is_lateral(exit, session))) {
			
{
#line 132 "inter/index-module/Chapter 4/Render HTML Map.w"
	vector V = Geometry__vec_minus(Room_position(T), Room_position(R));
	int lambda;
	for (lambda=1; lambda<10; lambda++)
		if (Geometry__vec_eq(V, Geometry__vec_scale(lambda, E))) {
			if (lambda == 1) bitmap |= ADJACENT_MAPBIT;
			else bitmap |= ALIGNED_MAPBIT;
		}

}
#line 119 "inter/index-module/Chapter 4/Render HTML Map.w"
;
			
{
#line 150 "inter/index-module/Chapter 4/Render HTML Map.w"
	vector Farend = Geometry__vec_plus(Room_position(R), E);
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		if ((R != T) && (Geometry__vec_eq(Room_position(R), Farend)))
			bitmap |= FADING_MAPBIT;

}
#line 120 "inter/index-module/Chapter 4/Render HTML Map.w"
;
		}
	}
	icon_grid[ICON_GRID_POS(Room_position(R), i1, i2)] = bitmap;
	exit_grid[ICON_GRID_POS(Room_position(R), i1, i2)] = exit;

}
#line 68 "inter/index-module/Chapter 4/Render HTML Map.w"
;
			}
	}

}
#line 34 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	
{
#line 157 "inter/index-module/Chapter 4/Render HTML Map.w"
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		icon_grid[ICON_GRID_POS(Room_position(R), 2, 2)] = OCCUPIED_MAPBIT;

	LOOP_OVER_FAUX_ROOMS(faux_set, R) {
		vector P = Room_position(R);
		HTMLMap__correct_pair(P, SW_vector, 0, 4, 4, 0, session);
		HTMLMap__correct_pair(P, W_vector,  0, 2, 4, 2, session);
		HTMLMap__correct_pair(P, NW_vector, 0, 0, 4, 4, session);
		HTMLMap__correct_pair(P, S_vector,  2, 4, 2, 0, session);
		HTMLMap__correct_pair(P, N_vector,  2, 0, 2, 4, session);
		HTMLMap__correct_pair(P, SE_vector, 4, 4, 0, 0, session);
		HTMLMap__correct_pair(P, E_vector,  4, 2, 0, 2, session);
		HTMLMap__correct_pair(P, NE_vector, 4, 0, 0, 4, session);
	}

}
#line 35 "inter/index-module/Chapter 4/Render HTML Map.w"
;
}

#line 188 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__correct_pair(vector P, vector D, int from_i1, int from_i2, int to_i1, int to_i2,
	index_session *session) {
	vector Q = Geometry__vec_plus(P, D);

	if (Geometry__within_cuboid(P, session->calc.Universe) == FALSE) return; 
	if (Geometry__within_cuboid(Q, session->calc.Universe) == FALSE) return; 

	int from = icon_grid[ICON_GRID_POS(P, from_i1, from_i2)];
	int to = icon_grid[ICON_GRID_POS(Q, to_i1, to_i2)];

	if ((D.x == 0) || (D.y == 0)) 
{
#line 241 "inter/index-module/Chapter 4/Render HTML Map.w"
	if ((from == to) && (from & ADJACENT_MAPBIT) && (from & DOOR2_MAPBIT)) {
		icon_grid[ICON_GRID_POS(P, from_i1, from_i2)] |= MEET_MAPBIT;
		icon_grid[ICON_GRID_POS(Q, to_i1, to_i2)] |= MEET_MAPBIT;
	}

}
#line 198 "inter/index-module/Chapter 4/Render HTML Map.w"

	else 
{
#line 254 "inter/index-module/Chapter 4/Render HTML Map.w"
	vector N = P;
	if (D.x < 0) N.x--;
	if (D.y < 0) N.y--;
	HTMLMap__correct_diagonal(N, TRUE, session);
	HTMLMap__correct_diagonal(N, FALSE, session);

}
#line 199 "inter/index-module/Chapter 4/Render HTML Map.w"
;

	if (from & ALIGNED_MAPBIT) 
{
#line 213 "inter/index-module/Chapter 4/Render HTML Map.w"
	while (TRUE) {
		P = Geometry__vec_plus(P, D);
		if (icon_grid[ICON_GRID_POS(P, 2, 2)] & OCCUPIED_MAPBIT) break;
		if ((Geometry__vec_eq(D, E_vector)) || (Geometry__vec_eq(D, W_vector))) {
			icon_grid[ICON_GRID_POS(P, 0, 2)] = EXIT_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 2, 2)] |= LONGEW_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 4, 2)] = EXIT_MAPBIT;
		} else if ((Geometry__vec_eq(D, N_vector)) || (Geometry__vec_eq(D, S_vector))) {
			icon_grid[ICON_GRID_POS(P, 2, 0)] = EXIT_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 2, 2)] |= LONGNS_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 2, 4)] = EXIT_MAPBIT;
		} else if ((Geometry__vec_eq(D, SW_vector)) || (Geometry__vec_eq(D, NE_vector))) {
			icon_grid[ICON_GRID_POS(P, 0, 4)] = EXIT_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 2, 2)] |= LONGSWNE_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 4, 0)] = EXIT_MAPBIT;
		} else if ((Geometry__vec_eq(D, NW_vector)) || (Geometry__vec_eq(D, SE_vector))) {
			icon_grid[ICON_GRID_POS(P, 0, 0)] = EXIT_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 2, 2)] |= LONGNWSE_MAPBIT;
			icon_grid[ICON_GRID_POS(P, 4, 4)] = EXIT_MAPBIT;
		}
	}

}
#line 201 "inter/index-module/Chapter 4/Render HTML Map.w"
;
}

#line 266 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__correct_diagonal(vector BL, int SW_to_NE, index_session *session) {
	int pos_00, 
		pos_01, 
		pos_10, 
		pos_11; 
	if (SW_to_NE) {
		pos_00 = ICON_GRID_POS(BL, 4, 0);
		pos_01 = ICON_GRID_POS(Geometry__vec_plus(BL, N_vector), 4, 4);
		pos_10 = ICON_GRID_POS(Geometry__vec_plus(BL, E_vector), 0, 0);
		pos_11 = ICON_GRID_POS(Geometry__vec_plus(BL, NE_vector), 0, 4);
	} else {
		pos_00 = ICON_GRID_POS(Geometry__vec_plus(BL, E_vector), 0, 0);
		pos_01 = ICON_GRID_POS(Geometry__vec_plus(BL, NE_vector), 0, 4);
		pos_10 = ICON_GRID_POS(BL, 4, 0);
		pos_11 = ICON_GRID_POS(Geometry__vec_plus(BL, N_vector), 4, 4);
	}
	
{
#line 287 "inter/index-module/Chapter 4/Render HTML Map.w"
	int from = icon_grid[pos_00], to = icon_grid[pos_11];
	if (from == to) {
		if ((from & ADJACENT_MAPBIT) && (from & DOOR2_MAPBIT) && ((from & MEET_MAPBIT) == 0)) {
			if ((icon_grid[pos_01] == 0) && (icon_grid[pos_10] == 0))
				
{
#line 302 "inter/index-module/Chapter 4/Render HTML Map.w"
	icon_grid[pos_00] |= MEET_MAPBIT;
	icon_grid[pos_11] |= MEET_MAPBIT;
	icon_grid[pos_01] = CROSSDOOR_MAPBIT;
	icon_grid[pos_10] = CROSSDOOR_MAPBIT;

}
#line 291 "inter/index-module/Chapter 4/Render HTML Map.w"

			else
				
{
#line 312 "inter/index-module/Chapter 4/Render HTML Map.w"
	icon_grid[pos_00] = DOOR2_MAPBIT; 
	icon_grid[pos_11] = EXIT_MAPBIT; 

}
#line 293 "inter/index-module/Chapter 4/Render HTML Map.w"
;
		}
	}

}
#line 282 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	
{
#line 320 "inter/index-module/Chapter 4/Render HTML Map.w"
	int from = icon_grid[pos_00], to = icon_grid[pos_11];
	if ((from == to) && (from & CONNECTIVE_BITMAP) &&
		(icon_grid[pos_01] == 0) && (icon_grid[pos_10] == 0)) {
		icon_grid[pos_01] = CROSSDOT_MAPBIT;
		icon_grid[pos_10] = CROSSDOT_MAPBIT;
	}

}
#line 283 "inter/index-module/Chapter 4/Render HTML Map.w"
;
}

#line 336 "inter/index-module/Chapter 4/Render HTML Map.w"
int map_tables_begun = 2;
void HTMLMap__begin_variable_width_table(OUTPUT_STREAM) {
	
{
#line 369 "inter/index-module/Chapter 4/Render HTML Map.w"
	WRITE("\n");
	for (int i=0; i<map_tables_begun; i++) WRITE("  ");

}
#line 338 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	map_tables_begun++;
	HTML__begin_html_table(OUT, NULL, FALSE, 0, 0, 0, 0, 0);
}

#line 343 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__begin_map_table(OUTPUT_STREAM, int width, int height) {
	
{
#line 369 "inter/index-module/Chapter 4/Render HTML Map.w"
	WRITE("\n");
	for (int i=0; i<map_tables_begun; i++) WRITE("  ");

}
#line 344 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	map_tables_begun++;
	HTML__begin_html_table(OUT, NULL, FALSE, 0, 0, 0, height, width);
}

#line 349 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__begin_variable_width_table_with_background(OUTPUT_STREAM, char *bg_image) {
	
{
#line 369 "inter/index-module/Chapter 4/Render HTML Map.w"
	WRITE("\n");
	for (int i=0; i<map_tables_begun; i++) WRITE("  ");

}
#line 350 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	map_tables_begun++;
	TEMPORARY_TEXT(img)
	WRITE_TO(img, "map_icons/%s", bg_image);
	HTML__begin_html_table_bg(OUT, NULL, FALSE, 0, 0, 0, 0, 0, img);
	DISCARD_TEXT(img)
}

#line 361 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__end_map_table(OUTPUT_STREAM) {
	map_tables_begun--;
	
{
#line 369 "inter/index-module/Chapter 4/Render HTML Map.w"
	WRITE("\n");
	for (int i=0; i<map_tables_begun; i++) WRITE("  ");

}
#line 363 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	HTML__end_html_table(OUT);
	WRITE("\n");
}

#line 378 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__plot_map_icon(OUTPUT_STREAM, text_stream *icon_name) {
	HTML_TAG_WITH("img", "border=0 src=inform:/map_icons/%S.png", icon_name);
}

#line 382 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__plot_map_icon_with_tip(OUTPUT_STREAM, text_stream *icon_name, text_stream *tool_tip) {
	HTML_TAG_WITH("img", "border=0 src=inform:/map_icons/%S.png %S", icon_name, tool_tip);
}

#line 396 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__compute_room_colours(index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	inchar32_t *some_map_colours[NO_REGION_COLOURS] = {
		U"Pale Green", U"Light Blue", U"Plum",
		U"Light Sea Green", U"Light Slate Blue", U"Navajo White",
		U"Violet Red", U"Light Cyan", U"Light Coral", U"Light Pink",
		U"Medium Aquamarine", U"Medium Blue", U"Medium Orchid",
		U"Medium Purple", U"Medium Sea Green", U"Medium Slate Blue",
		U"Medium Spring Green", U"Medium Turquoise", U"Medium Violet Red",
		U"Light Golden Rod Yellow" };

	faux_instance *RG;
	int regc = 0;
	LOOP_OVER_FAUX_REGIONS(faux_set, RG)
		if (RG->fimd.colour == NULL) {
			RG->fimd.colour = Str__new();
			WRITE_TO(RG->fimd.colour, "%w",
				HTML__translate_colour_name(
					some_map_colours[(regc++) % NO_REGION_COLOURS]));
		}

	text_stream *default_room_col = Str__new();
	WRITE_TO(default_room_col, "%w", HTML__translate_colour_name(U"Light Grey"));
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		if (R->fimd.colour == NULL) {
			faux_instance *reg = FauxInstances__region_of(R);
			if (reg)
				R->fimd.colour = Str__duplicate(reg->fimd.colour);
			else
				R->fimd.colour = Str__duplicate(default_room_col);
		}
}

#line 437 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__render_map_as_HTML(OUTPUT_STREAM, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	HTMLMap__calculate_map_grid(session);
	HTMLMap__compute_room_colours(session);

	if (FauxInstances__no_rooms(session) >= 2) {
		WRITE("\n\n");
		HTML__comment(OUT, TL_IS_9976);
		HTML_OPEN("p");
		WRITE("\n");
		
{
#line 455 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTMLMap__begin_variable_width_table(OUT);
	int z;
	for (z=session->calc.Universe.corner1.z; z>=session->calc.Universe.corner0.z; z--) {
		
{
#line 466 "inter/index-module/Chapter 4/Render HTML Map.w"
	TEMPORARY_TEXT(level_rubric)
	HTMLMap__devise_level_rubric(z, level_rubric, session);
	HTML_OPEN("tr"); HTML_OPEN("td");
	int rounding = 0;
	if (z == session->calc.Universe.corner1.z) rounding = ROUND_BOX_TOP;
	HTML__open_coloured_box(OUT, TL_IS_9978, rounding);
	WRITE("<i>%S</i>", level_rubric);
	HTML__close_coloured_box(OUT, TL_IS_9979, rounding);
	HTML_CLOSE("td"); HTML_CLOSE("tr");
	DISCARD_TEXT(level_rubric)

}
#line 458 "inter/index-module/Chapter 4/Render HTML Map.w"
;
		
{
#line 478 "inter/index-module/Chapter 4/Render HTML Map.w"
	int y_max = -1000000000, y_min = 1000000000; 
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		if (Room_position(R).z == z) {
			if (Room_position(R).y < y_min) y_min = Room_position(R).y;
			if (Room_position(R).y > y_max) y_max = Room_position(R).y;
		}

	if (y_max < y_min) continue;
	LOGIF(SPATIAL_MAP, "Level %d has rooms with %d <= y <= %d\n", z, y_min, y_max);

	HTML_OPEN("tr"); HTML_OPEN("td");
	HTMLMap__plot_map_level(OUT, session->calc.Universe.corner0.x,
		session->calc.Universe.corner1.x, y_min, y_max, z, 1, session);
	HTML_CLOSE("td"); HTML_CLOSE("tr"); WRITE("\n");

}
#line 459 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	}
	
{
#line 495 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("tr"); HTML_OPEN("td");
	HTML__open_coloured_box(OUT, TL_IS_9980, ROUND_BOX_BOTTOM);
	HTML__close_coloured_box(OUT, TL_IS_9981, ROUND_BOX_BOTTOM);
	HTML_CLOSE("td"); HTML_CLOSE("tr");

}
#line 461 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	HTMLMap__end_map_table(OUT);
	
{
#line 501 "inter/index-module/Chapter 4/Render HTML Map.w"
	faux_instance *D; int k = 0;
	LOOP_OVER_FAUX_DIRECTIONS(faux_set, D) {
		faux_instance *A = SpatialMap__mapped_as_if(D, session);
		if (A) {
			k++;
			if (k == 1) { HTML_OPEN("p"); } else WRITE("; ");
			Localisation__italic_tt(OUT, LD, TL_IS_9982,
				FauxInstances__get_name(D), FauxInstances__get_name(A));
		}
	}
	if (k > 0) { HTML_CLOSE("p"); }

}
#line 463 "inter/index-module/Chapter 4/Render HTML Map.w"
;

}
#line 448 "inter/index-module/Chapter 4/Render HTML Map.w"
;
		HTML_CLOSE("p");
		HTML__comment(OUT, TL_IS_9977);
	}
}

#line 516 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__devise_level_rubric(int z, text_stream *level_rubric,
	index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	text_stream *key = TL_IS_9983;
	int par = 0;
	switch(session->calc.Universe.corner1.z - session->calc.Universe.corner0.z) {
		case 0:
			break;
		case 1: if (z == session->calc.Universe.corner0.z) key = TL_IS_9984;
			 if (z == session->calc.Universe.corner1.z) key = TL_IS_9985;
			break;
		default: {
			int z_offset = z - SpatialMap__benchmark_level(session);
			switch(z_offset) {
			case 0:  key = TL_IS_9986; break;
			case 1:  key = TL_IS_9987; break;
			case -1: key = TL_IS_9988; break;
			case 2:  key = TL_IS_9989; break;
			case -2: key = TL_IS_9990; break;
			case 3:  key = TL_IS_9991; break;
			case -3: key = TL_IS_9992; break;
			default:
				if (z_offset > 0) {
					par = z_offset; key = TL_IS_9993;
				}
				if (z_offset < 0) {
					par = -z_offset; key = TL_IS_9994;
				}
				break;
			}
			break;
		}
	}
	Localisation__roman_i(level_rubric, LD, key, par);
}

#line 561 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__render_single_room_as_HTML(OUTPUT_STREAM, faux_instance *R,
	index_session *session) {
	WRITE("\n\n");
	HTML_OPEN("p");
	IndexUtilities__anchor(OUT, R->anchor_text);
	HTML_TAG_WITH("a", "name=wo_%d", R->allocation_id);
	HTML__begin_plain_html_table(OUT);
	HTML__first_html_column(OUT, 0);
	vector P = Room_position(R);
	HTMLMap__plot_map_level(OUT, P.x, P.x, P.y, P.y, P.z, 2, session);
	HTML__next_html_column(OUT, 0);
	WRITE("&nbsp;");
	HTML__next_html_column(OUT, 0);
	MapElement__index(OUT, R, 1, FALSE, session);
	HTML__end_html_row(OUT);
	HTML__end_html_table(OUT);
	HTML_CLOSE("p");
}

#line 587 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__plot_map_level(OUTPUT_STREAM, int x0, int x1, int y0, int y1, int z,
	int pass, index_session *session) {
	if (pass == 1)
		LOGIF(SPATIAL_MAP, "Plot: [%d, %d] x [%d, %d] x {%d}\n", x0, x1, y0, y1, z);

	int with_numbering = FALSE;
	if ((pass == 1) && (session->calc.Universe.corner1.z != session->calc.Universe.corner0.z))
		with_numbering = TRUE;

	WRITE("\n\n");
	HTMLMap__begin_variable_width_table_with_background(OUT, "grid.png");
	int y, just_dislocated = FALSE;
	for (y=y1; y>=y0; y--) {
		int x, c = 0;
		for (x=x0; x<=x1; x++)
			if (room_grid[ROOM_GRID_POS(Geometry__vec(x, y, z))])
				c++;
		if (c == 0) {
			if (just_dislocated == FALSE) {
				just_dislocated = TRUE;
				
{
#line 646 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTMLMap__end_map_table(OUT);
	HTMLMap__begin_variable_width_table_with_background(OUT, "dislocation.png");
	HTML_OPEN("tr");
	int i, cells = x1-x0+1;
	if (with_numbering) cells += 2;
	for (i=0; i<cells; i++) {
		HTML_OPEN("td"); WRITE("\n");
		HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_DISLOCATION_HEIGHT);
		HTML_OPEN("tr"); WRITE("\n");
		HTML_OPEN("td"); WRITE("\n");
		HTML_CLOSE("td");
		HTML_CLOSE("tr"); WRITE("\n");
		HTMLMap__end_map_table(OUT);
		WRITE("\n");
		HTML_CLOSE("td");
	}
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTMLMap__begin_variable_width_table_with_background(OUT, "grid.png");

}
#line 607 "inter/index-module/Chapter 4/Render HTML Map.w"
;
			}
			continue;
		}
		just_dislocated = FALSE;
		
{
#line 667 "inter/index-module/Chapter 4/Render HTML Map.w"
	
{
#line 674 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("tr");
	if (with_numbering) 
{
#line 817 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_OUTER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 675 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	for (x=x0; x<=x1; x++) 
{
#line 701 "inter/index-module/Chapter 4/Render HTML Map.w"
	vector P = Geometry__vec(x, y, z);
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_OUTER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTMLMap__plot_map_cell(OUT, pass, P, 0, 0, 2, session);
	if (icon_grid[ICON_GRID_POS(P, 0, 0)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_9995); else HTMLMap__plot_map_icon(OUT, TL_IS_9996);
	HTMLMap__plot_map_cell(OUT, pass, P, 1, 0, 8, session);
	HTMLMap__plot_map_cell(OUT, pass, P, 2, 0, 0, session);
	HTMLMap__plot_map_cell(OUT, pass, P, 3, 0, -1, session);
	if (icon_grid[ICON_GRID_POS(P, 4, 0)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_9997); else HTMLMap__plot_map_icon(OUT, TL_IS_9998);
	HTMLMap__plot_map_cell(OUT, pass, P, 4, 0, 1, session);
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 676 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	if (with_numbering) 
{
#line 817 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_OUTER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 677 "inter/index-module/Chapter 4/Render HTML Map.w"

	HTML_CLOSE("tr");

}
#line 667 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	
{
#line 683 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("tr");
	if (with_numbering) 
{
#line 832 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_INNER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTML_OPEN("center");
	HTML_OPEN("i");
	HTML__begin_span(OUT, TL_IS_10011);
	WRITE("%d", y-session->calc.Universe.corner0.y+1);
	HTML__end_span(OUT);
	HTML_CLOSE("i");
	HTML_CLOSE("center");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 684 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	for (x=x0; x<=x1; x++) 
{
#line 721 "inter/index-module/Chapter 4/Render HTML Map.w"
	vector P = Geometry__vec(x, y, z);
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_INNER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTMLMap__begin_variable_width_table(OUT);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	if (icon_grid[ICON_GRID_POS(P, 0, 0)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_9999); else HTMLMap__plot_map_icon(OUT, TL_IS_10000);
	HTML_TAG("br");
	HTMLMap__plot_map_cell(OUT, pass, P, 0, 1, 11, session);
	HTML_TAG("br");
	HTMLMap__plot_map_cell(OUT, pass, P, 0, 2, 7, session);
	HTML_TAG("br");
	HTMLMap__plot_map_cell(OUT, pass, P, 0, 3, -1, session);
	HTML_TAG("br");
	if (icon_grid[ICON_GRID_POS(P, 0, 4)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_10001); else HTMLMap__plot_map_icon(OUT, TL_IS_10002);
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

	
{
#line 775 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("td");
	int bits = (icon_grid[ICON_GRID_POS(P, 2, 2)]) & LONGS_BITMAP;
	if (bits == 0)
		HTMLMap__index_room_square(OUT, room_grid[ROOM_GRID_POS(P)], pass, session);
	else {
		TEMPORARY_TEXT(icon_name)
		WRITE_TO(icon_name, "long");
		if (bits & LONGEW_MAPBIT) WRITE_TO(icon_name, "_ew");
		if (bits & LONGNS_MAPBIT) WRITE_TO(icon_name, "_ns");
		if (bits & LONGSWNE_MAPBIT) WRITE_TO(icon_name, "_swne");
		if (bits & LONGNWSE_MAPBIT) WRITE_TO(icon_name, "_nwse");
		HTMLMap__plot_map_icon(OUT, icon_name);
		DISCARD_TEXT(icon_name)
	}
	HTML_CLOSE("td");

}
#line 745 "inter/index-module/Chapter 4/Render HTML Map.w"
;

	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_OUTER_SIZE, MAP_CELL_INNER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	if (icon_grid[ICON_GRID_POS(P, 4, 0)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_10003); else HTMLMap__plot_map_icon(OUT, TL_IS_10004);
	HTML_TAG("br");
	HTMLMap__plot_map_cell(OUT, pass, P, 4, 1, -1, session);
	HTML_TAG("br");
	HTMLMap__plot_map_cell(OUT, pass, P, 4, 2, 6, session);
	HTML_TAG("br");
	HTMLMap__plot_map_cell(OUT, pass, P, 4, 3, 10, session);
	HTML_TAG("br");
	if (icon_grid[ICON_GRID_POS(P, 4, 4)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_10005); else HTMLMap__plot_map_icon(OUT, TL_IS_10006);
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 685 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	if (with_numbering) 
{
#line 832 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_INNER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTML_OPEN("center");
	HTML_OPEN("i");
	HTML__begin_span(OUT, TL_IS_10011);
	WRITE("%d", y-session->calc.Universe.corner0.y+1);
	HTML__end_span(OUT);
	HTML_CLOSE("i");
	HTML_CLOSE("center");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 686 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	HTML_CLOSE("tr");

}
#line 668 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	
{
#line 692 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("tr");
	if (with_numbering) 
{
#line 817 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_OUTER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 693 "inter/index-module/Chapter 4/Render HTML Map.w"

	for (x=x0; x<=x1; x++) 
{
#line 792 "inter/index-module/Chapter 4/Render HTML Map.w"
	vector P = Geometry__vec(x, y, z);
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_OUTER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTMLMap__plot_map_cell(OUT, pass, P, 0, 4, 5, session);
	if (icon_grid[ICON_GRID_POS(P, 0, 4)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_10007); else HTMLMap__plot_map_icon(OUT, TL_IS_10008);
	HTMLMap__plot_map_cell(OUT, pass, P, 1, 4, -1, session);
	HTMLMap__plot_map_cell(OUT, pass, P, 2, 4, 3, session);
	HTMLMap__plot_map_cell(OUT, pass, P, 3, 4, 9, session);
	if (icon_grid[ICON_GRID_POS(P, 4, 4)] & CONNECTIVE_BITMAP)
		HTMLMap__plot_map_icon(OUT, TL_IS_10009); else HTMLMap__plot_map_icon(OUT, TL_IS_10010);
	HTMLMap__plot_map_cell(OUT, pass, P, 4, 4, 4, session);
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 694 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	if (with_numbering) 
{
#line 817 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("td");
	HTMLMap__begin_map_table(OUT, MAP_CELL_SIZE, MAP_CELL_OUTER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN("td");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTMLMap__end_map_table(OUT);
	HTML_CLOSE("td");

}
#line 695 "inter/index-module/Chapter 4/Render HTML Map.w"

	HTML_CLOSE("tr");

}
#line 669 "inter/index-module/Chapter 4/Render HTML Map.w"
;

}
#line 612 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	}
	HTMLMap__end_map_table(OUT);
}

#line 853 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__plot_map_cell(OUTPUT_STREAM, int pass, vector P, int i1, int i2,
	int faux_exit, index_session *session) {
	localisation_dictionary *LD = Indexing__get_localisation(session);
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	int bitmap = icon_grid[ICON_GRID_POS(P, i1, i2)];
	if (pass == 2) bitmap &= CONNECTIVE_BITMAP;
	if (bitmap == 0) 
{
#line 864 "inter/index-module/Chapter 4/Render HTML Map.w"
	if ((i1 == 1) || (i1 == 3)) HTMLMap__plot_map_icon(OUT, TL_IS_10012);
	else {
		if ((i2 == 1) || (i2 == 3)) HTMLMap__plot_map_icon(OUT, TL_IS_10013);
		else HTMLMap__plot_map_icon(OUT, TL_IS_10014);
	}

}
#line 859 "inter/index-module/Chapter 4/Render HTML Map.w"

	else 
{
#line 871 "inter/index-module/Chapter 4/Render HTML Map.w"
	int exit = exit_grid[ICON_GRID_POS(P, i1, i2)];

	TEMPORARY_TEXT(icon_name)
	TEMPORARY_TEXT(tool_tip)

	
{
#line 886 "inter/index-module/Chapter 4/Render HTML Map.w"
	char *clue = SpatialMap__find_icon_label(exit, session);
	if (clue == NULL) clue = SpatialMap__find_icon_label(faux_exit, session);
	if (clue == NULL) clue = ""; 

	char *addendum = "";
	if (bitmap & DOOR2_MAPBIT) {
		addendum = "_door";
		if (bitmap & MEET_MAPBIT) addendum = "_door_meet";
	}
	if (bitmap & DOOR1_MAPBIT) addendum = "_door_blocked";
	if (bitmap & CROSSDOOR_MAPBIT) addendum = "_corner_door";
	if (bitmap & CROSSDOT_MAPBIT) addendum = "_dot";
	if ((addendum[0] == 0) && (bitmap & FADING_MAPBIT)) addendum = "_fading";

	WRITE_TO(icon_name, "%s_arrow%s", clue, addendum);

}
#line 876 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	
{
#line 903 "inter/index-module/Chapter 4/Render HTML Map.w"
	faux_instance *D = NULL;
	faux_instance *I3 = SpatialMap__room_exit(room_grid[ROOM_GRID_POS(P)], exit, &D);
	if ((I3) || (D)) {
		WRITE_TO(tool_tip, "title=\"");
		TEMPORARY_TEXT(direction_name)
		TEMPORARY_TEXT(door_name)
		TEMPORARY_TEXT(destination_name)
		faux_instance *I;
		LOOP_OVER_FAUX_INSTANCES(faux_set, I)
			if (I->direction_index == exit) {
				FauxInstances__write_name(direction_name, I);
				break;
			}
		if (D) FauxInstances__write_name(door_name, D);
		if (I3) FauxInstances__write_name(destination_name, I3);

		if (D) {
			if (I3) Localisation__write_ttt(tool_tip, LD, TL_IS_10015,
				direction_name, door_name, destination_name);
			else Localisation__roman_tt(tool_tip, LD, TL_IS_10016,
				direction_name, door_name);
		} else {
			if (I3) Localisation__roman_tt(tool_tip, LD, TL_IS_10017,
				direction_name, destination_name);
		}
		WRITE_TO(tool_tip, "\"");
		DISCARD_TEXT(direction_name)
		DISCARD_TEXT(door_name)
		DISCARD_TEXT(destination_name)
	}

}
#line 877 "inter/index-module/Chapter 4/Render HTML Map.w"
;

	if (Str__len(tool_tip) > 0) HTMLMap__plot_map_icon_with_tip(OUT, icon_name, tool_tip);
	else HTMLMap__plot_map_icon(OUT, icon_name);

	DISCARD_TEXT(icon_name)
	DISCARD_TEXT(tool_tip)

}
#line 860 "inter/index-module/Chapter 4/Render HTML Map.w"
;
}

#line 942 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__index_room_square(OUTPUT_STREAM, faux_instance *I, int pass, index_session *session) {
	if (I) {
		int b = ROOM_BORDER_SIZE;
		if ((I == FauxInstances__benchmark(session)) && (pass == 1)) b = B_ROOM_BORDER_SIZE;
		HTML_OPEN_WITH("table",
			"border=\"%d\" cellpadding=\"0\" cellspacing=\"0\" "
			"class=\"indexmaproom\" width=\"%d\" height=\"%d\" title=\"%S\"",
			b, MAP_CELL_INNER_SIZE, MAP_CELL_INNER_SIZE, FauxInstances__get_name(I));
		HTML_OPEN("tr");
		HTML_OPEN_WITH("td", "valign=\"middle\" align=\"center\" bgcolor=\"#%S\"",
			I->fimd.colour);
		
{
#line 979 "inter/index-module/Chapter 4/Render HTML Map.w"
	if (Str__len(I->fimd.text_colour) > 0)
		HTML__begin_colour(OUT, I->fimd.text_colour);
	else
		HTML__begin_span(OUT, TL_IS_10018);

}
#line 953 "inter/index-module/Chapter 4/Render HTML Map.w"
;
		
{
#line 964 "inter/index-module/Chapter 4/Render HTML Map.w"
	if (pass == 1) {
		HTML_OPEN_WITH("a", "href=#wo_%d style=\"text-decoration: none\"",
			I->allocation_id);
		
{
#line 979 "inter/index-module/Chapter 4/Render HTML Map.w"
	if (Str__len(I->fimd.text_colour) > 0)
		HTML__begin_colour(OUT, I->fimd.text_colour);
	else
		HTML__begin_span(OUT, TL_IS_10018);

}
#line 967 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	}
	if ((pass == 1) && (I == FauxInstances__benchmark(session))) HTML_OPEN("b");
	TEMPORARY_TEXT(abbrev)
	WRITE_TO(abbrev, "%S", I->abbrev);
	LOOP_THROUGH_TEXT(pos, abbrev)
		HTML__put(OUT, Str__get(pos));
	if ((pass == 1) && (I == FauxInstances__benchmark(session))) HTML_CLOSE("b");
	if (pass == 1) { 
{
#line 985 "inter/index-module/Chapter 4/Render HTML Map.w"
	if (Str__len(I->fimd.text_colour) > 0)
		HTML__end_colour(OUT);
	else
		HTML__end_span(OUT);

}
#line 975 "inter/index-module/Chapter 4/Render HTML Map.w"
; HTML_CLOSE("a"); }
	DISCARD_TEXT(abbrev)

}
#line 954 "inter/index-module/Chapter 4/Render HTML Map.w"
;
		
{
#line 985 "inter/index-module/Chapter 4/Render HTML Map.w"
	if (Str__len(I->fimd.text_colour) > 0)
		HTML__end_colour(OUT);
	else
		HTML__end_span(OUT);

}
#line 955 "inter/index-module/Chapter 4/Render HTML Map.w"
;
		HTML_CLOSE("td");
		HTML_CLOSE("tr");
		HTML_CLOSE("table");
		WRITE("\n");
	}
}

#line 995 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__colour_chip(OUTPUT_STREAM, faux_instance *I, faux_instance *Reg, int at) {
	HTML_OPEN_WITH("table",
		"border=\"%d\" cellpadding=\"0\" cellspacing=\"0\" "
		"bordercolor=\"indexmaproom\" height=\"%d\"",
		ROOM_BORDER_SIZE, MAP_CELL_INNER_SIZE);
	HTML_OPEN("tr");
	HTML_OPEN_WITH("td", "valign=\"middle\" align=\"center\" bgcolor=\"#%S\"",
		Reg->fimd.colour);
	WRITE("&nbsp;");
	FauxInstances__write_name(OUT, Reg); WRITE(" region");
	if (at > 0) IndexUtilities__link(OUT, at);
	WRITE("&nbsp;");
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_CLOSE("table");
	WRITE("\n");
}

#line 1018 "inter/index-module/Chapter 4/Render HTML Map.w"
void HTMLMap__add_region_key(OUTPUT_STREAM, index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	faux_instance *reg; int count = 0;
	LOOP_OVER_FAUX_REGIONS(faux_set, reg)
		count += HTMLMap__add_key_for(OUT, reg, session);
	if (count > 0) count += HTMLMap__add_key_for(OUT, NULL, session);
	if (count > 0) HTML_TAG("hr");
}

#line 1027 "inter/index-module/Chapter 4/Render HTML Map.w"
int HTMLMap__add_key_for(OUTPUT_STREAM, faux_instance *reg, index_session *session) {
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	int count = 0;
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R) {
		if (FauxInstances__region_of(R) == reg) {
			if (count++ == 0) {
				
{
#line 1046 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML_OPEN("p");
	HTML__begin_plain_html_table(OUT);
	HTML_OPEN("tr"); WRITE("\n");
	HTML_OPEN_WITH("td", "width=\"40\" valign=\"middle\" align=\"left\"");
	HTMLMap__index_room_square(OUT, R, 1, session);
	HTML_CLOSE("td"); WRITE("\n");
	HTML_OPEN_WITH("td", "valign=\"middle\" align=\"left\"");
	WRITE("<b>");
	if (reg) WRITE("%S", FauxInstances__get_name(reg));
	else WRITE("<i>Not in any region</i>");
	WRITE("</b>: ");

}
#line 1034 "inter/index-module/Chapter 4/Render HTML Map.w"
;
			} else {
				WRITE(", ");
			}
			WRITE("%S", FauxInstances__get_name(R));
		}
	}
	if (count > 0) 
{
#line 1059 "inter/index-module/Chapter 4/Render HTML Map.w"
	HTML__end_html_row(OUT);
	HTML__end_html_table(OUT);
	HTML_CLOSE("p");

}
#line 1041 "inter/index-module/Chapter 4/Render HTML Map.w"
;
	return count;
}

#line 11 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__render_map_as_EPS(filename *F, text_stream *F_alt, index_session *session) {
	SpatialMap__establish_spatial_coordinates(session);
	HTMLMap__compute_room_colours(session);
	
{
#line 19 "inter/index-module/Chapter 4/Render EPS Map.w"
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	
{
#line 29 "inter/index-module/Chapter 4/Render EPS Map.w"
	EPS_map_level *main_eml = CREATE(EPS_map_level);
	Indexing__add_EPS_map_levels(session, main_eml);
	main_eml->width = ConfigureIndexMap__get_int_mp(TL_IS_10019, NULL, session);
	main_eml->actual_height = 0;
	main_eml->titling_point_size = ConfigureIndexMap__get_int_mp(TL_IS_10020, NULL, session);
	main_eml->titling = Str__new();
	WRITE_TO(main_eml->titling, "%S", ConfigureIndexMap__get_text_mp(TL_IS_10021, NULL, session));
	main_eml->contains_titling = TRUE;
	main_eml->contains_rooms = FALSE;
	ConfigureIndexMap__prepare_map_parameter_scope(&(main_eml->map_parameters), session);

}
#line 20 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	for (int z=session->calc.Universe.corner1.z; z>=session->calc.Universe.corner0.z; z--)
		
{
#line 41 "inter/index-module/Chapter 4/Render EPS Map.w"
	EPS_map_level *eml = CREATE(EPS_map_level);
	Indexing__add_EPS_map_levels(session, eml);
	eml->contains_rooms = TRUE;
	eml->map_level = z;

	eml->y_max = -100000, eml->y_min = 100000;
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		if (Room_position(R).z == z) {
			if (Room_position(R).y < eml->y_min) eml->y_min = Room_position(R).y;
			if (Room_position(R).y > eml->y_max) eml->y_max = Room_position(R).y;
		}

	Str__clear(eml->titling);
	HTMLMap__devise_level_rubric(z, eml->titling, session);

	if (Str__len(eml->titling) == 0) eml->contains_titling = FALSE;
	else eml->contains_titling = TRUE;

	ConfigureIndexMap__prepare_map_parameter_scope(&(eml->map_parameters), session);
	ConfigureIndexMap__put_text_mp(TL_IS_10022, &(eml->map_parameters), eml->titling, session);

	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		if (Room_position(R).z == z) {
			FauxInstances__get_parameters(R)->wider_scope = &(eml->map_parameters);
		}

}
#line 22 "inter/index-module/Chapter 4/Render EPS Map.w"
;

	FauxInstances__decode_hints(session, 2);
	if (session->changed_global_room_colour == FALSE)
		
{
#line 69 "inter/index-module/Chapter 4/Render EPS Map.w"
	faux_instance *R;
	LOOP_OVER_FAUX_ROOMS(faux_set, R)
		ConfigureIndexMap__put_text_mp(TL_IS_10023, FauxInstances__get_parameters(R),
			R->fimd.colour, session);

}
#line 26 "inter/index-module/Chapter 4/Render EPS Map.w"
;

}
#line 14 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	
{
#line 75 "inter/index-module/Chapter 4/Render EPS Map.w"
	text_stream *OUT = F_alt;
	text_stream EPS_struct;
	if (F_alt == NULL) {
		OUT = &EPS_struct;
		if (STREAM_OPEN_TO_FILE(OUT, F, ISO_ENC) == FALSE) {
			#ifdef CORE_MODULE
			Problems__fatal_on_file("Can't open index file", F);
			#endif
			#ifndef CORE_MODULE
			Errors__fatal_with_file("can't open index file", F);
			#endif
		}
	}
	faux_instance_set *faux_set = Indexing__get_set_of_instances(session);
	
{
#line 96 "inter/index-module/Chapter 4/Render EPS Map.w"
	int blh, 
		blw, 
		border = ConfigureIndexMap__get_int_mp(TL_IS_10024, NULL, session),
		vskip = ConfigureIndexMap__get_int_mp(TL_IS_10025, NULL, session);
	
{
#line 135 "inter/index-module/Chapter 4/Render EPS Map.w"
	int total_chunk_height = 0, max_chunk_width = 0;
	EPS_map_level *eml;
	LOOP_BACKWARDS_OVER(eml, EPS_map_level) {
		map_parameter_scope *level_scope = &(eml->map_parameters);
		int mapunit = ConfigureIndexMap__get_int_mp(TL_IS_10031, level_scope, session);
		int p = ConfigureIndexMap__get_int_mp(TL_IS_10032, level_scope, session);
		if (eml->contains_rooms)
			p = ConfigureIndexMap__get_int_mp(TL_IS_10033, level_scope, session);
		eml->titling_point_size = p;
		eml->width = (session->calc.Universe.corner1.x-session->calc.Universe.corner0.x+2)*mapunit;
		if (eml->allocation_id == 0) eml->actual_height = 0;
		else eml->actual_height = (eml->y_max-eml->y_min+1)*mapunit;
		eml->eps_origin = total_chunk_height + border;
		eml->height = eml->actual_height + vskip;
		if (eml->contains_rooms) eml->height += vskip;
		if (eml->contains_titling) eml->height += eml->titling_point_size+vskip;
		total_chunk_height += eml->height;
		if (max_chunk_width < eml->width) max_chunk_width = eml->width;
	}
	blh = total_chunk_height;
	blw = max_chunk_width;

}
#line 100 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	int bounding_box_width = blw+2*border, bounding_box_height = blh+2*border;

	RenderEPSMap__EPS_compile_header(OUT, bounding_box_width, bounding_box_height,
		ConfigureIndexMap__get_text_mp(TL_IS_10026, NULL, session),
		ConfigureIndexMap__get_int_mp(TL_IS_10027, NULL, session));

	if (ConfigureIndexMap__get_int_mp(TL_IS_10028, NULL, session))
		
{
#line 161 "inter/index-module/Chapter 4/Render EPS Map.w"
	WRITE("newpath %% Ruled outline outer box of map\n");
	RenderEPSMap__EPS_compile_rectangular_path(OUT, border, border, border+blw, border+blh);
	WRITE("stroke\n");

}
#line 108 "inter/index-module/Chapter 4/Render EPS Map.w"
;

	linked_list *L = Indexing__get_list_of_EPS_map_levels(session);
	EPS_map_level *eml;
	LOOP_OVER_LINKED_LIST(eml, EPS_map_level, L) {
		map_parameter_scope *level_scope = &(eml->map_parameters);
		int mapunit = ConfigureIndexMap__get_int_mp(TL_IS_10029, level_scope, session);
		if (eml->contains_rooms == FALSE)
			if (ConfigureIndexMap__get_int_mp(TL_IS_10030, NULL, session))
				
{
#line 169 "inter/index-module/Chapter 4/Render EPS Map.w"
	WRITE("newpath %% Ruled horizontal line\n");
	RenderEPSMap__EPS_compile_horizontal_line_path(OUT, border, blw+border, eml->eps_origin);
	WRITE("stroke\n");

}
#line 117 "inter/index-module/Chapter 4/Render EPS Map.w"
;
		if (eml->contains_titling)
			
{
#line 174 "inter/index-module/Chapter 4/Render EPS Map.w"
	int y = eml->eps_origin + vskip + eml->actual_height;
	if (eml->contains_rooms) {
		if (ConfigureIndexMap__get_int_mp(TL_IS_10034, level_scope, session))
			RenderEPSMap__EPS_compile_set_greyscale(OUT, 0);
		else
			RenderEPSMap__EPS_compile_set_colour(OUT,
				ConfigureIndexMap__get_text_mp(TL_IS_10035, level_scope, session));
		RenderEPSMap__plot_stream_at(OUT,
			ConfigureIndexMap__get_text_mp(TL_IS_10036, level_scope, session),
			NULL, 128,
			ConfigureIndexMap__get_text_mp(TL_IS_10037, level_scope, session),
			border*2, y+vskip,
			ConfigureIndexMap__get_int_mp(TL_IS_10038, level_scope, session),
			FALSE, FALSE);
	} else {
		if (ConfigureIndexMap__get_int_mp(TL_IS_10039, level_scope, session))
			RenderEPSMap__EPS_compile_set_greyscale(OUT, 0);
		else RenderEPSMap__EPS_compile_set_colour(OUT,
			ConfigureIndexMap__get_text_mp(TL_IS_10040, level_scope, session));
		RenderEPSMap__plot_stream_at(OUT,
			ConfigureIndexMap__get_text_mp(TL_IS_10041, NULL, session),
			NULL, 128,
			ConfigureIndexMap__get_text_mp(TL_IS_10042, level_scope, session),
			border*2, y+2*vskip,
			ConfigureIndexMap__get_int_mp(TL_IS_10043, level_scope, session),
			FALSE, TRUE);
	}

}
#line 119 "inter/index-module/Chapter 4/Render EPS Map.w"
;
		if (eml->contains_rooms) {
			faux_instance *R;
			LOOP_OVER_FAUX_ROOMS(faux_set, R)
				if (Room_position(R).z == eml->map_level)
					
{
#line 203 "inter/index-module/Chapter 4/Render EPS Map.w"
	map_parameter_scope *room_scope = FauxInstances__get_parameters(R);
	int bx = Room_position(R).x-session->calc.Universe.corner0.x;
	int by = Room_position(R).y-eml->y_min;
	int offs = ConfigureIndexMap__get_int_mp(TL_IS_10044, room_scope, session);
	int xpart = offs%10000, ypart = offs/10000;
	while (xpart > 5000) xpart-=10000;
	while (xpart < -5000) xpart+=10000;

	bx = (bx)*mapunit + border + mapunit/2;
	by = (by)*mapunit + eml->eps_origin + vskip + mapunit/2;

	bx += xpart*mapunit/100;
	by += ypart*mapunit/100;

	R->fimd.eps_x = bx;
	R->fimd.eps_y = by;

}
#line 124 "inter/index-module/Chapter 4/Render EPS Map.w"
;
			LOOP_OVER_FAUX_ROOMS(faux_set, R)
				if (Room_position(R).z == eml->map_level)
					
{
#line 221 "inter/index-module/Chapter 4/Render EPS Map.w"
	map_parameter_scope *room_scope = FauxInstances__get_parameters(R);
	RenderEPSMap__EPS_compile_line_width_setting(OUT,
		ConfigureIndexMap__get_int_mp(TL_IS_10045, room_scope, session));

	int bx = R->fimd.eps_x;
	int by = R->fimd.eps_y;
	int boxsize = ConfigureIndexMap__get_int_mp(TL_IS_10046, room_scope, session)/2;
	int R_stiffness = ConfigureIndexMap__get_int_mp(TL_IS_10047, room_scope, session);
	int dir;
	LOOP_OVER_STORY_DIRECTIONS(dir) {
		faux_instance *T = SpatialMap__room_exit(R, dir, NULL);
		int exit = session->story_dir_to_page_dir[dir];
		if (FauxInstances__is_a_room(T))
			
{
#line 239 "inter/index-module/Chapter 4/Render EPS Map.w"
	int T_stiffness = ConfigureIndexMap__get_int_mp(TL_IS_10048,
		FauxInstances__get_parameters(T), session);
	if (ConfigureIndexMap__get_int_mp(TL_IS_10049, level_scope, session))
		RenderEPSMap__EPS_compile_set_greyscale(OUT, 0);
	else
		RenderEPSMap__EPS_compile_set_colour(OUT,
			ConfigureIndexMap__get_text_mp(TL_IS_10050, level_scope, session));
	if ((Room_position(T).z == Room_position(R).z) &&
		(SpatialMap__room_exit(T, SpatialMap__opposite(dir, session), FALSE) == R))
		
{
#line 256 "inter/index-module/Chapter 4/Render EPS Map.w"
	if (R->allocation_id <= T->allocation_id)
		RenderEPSMap__EPS_compile_Bezier_curve(OUT,
			R_stiffness*mapunit, T_stiffness*mapunit,
			bx, by, exit,
			T->fimd.eps_x, T->fimd.eps_y, SpatialMap__opposite(exit, session), session);

}
#line 248 "inter/index-module/Chapter 4/Render EPS Map.w"

	else
		
{
#line 266 "inter/index-module/Chapter 4/Render EPS Map.w"
	int scaled = 1;
	vector E = SpatialMap__direction_as_vector(exit, session);
	switch(exit) {
		case 8:  E = U_vector_EPS; scaled = 2; break;
		case 9:  E = D_vector_EPS; scaled = 2; break;
		case 10: E = IN_vector_EPS; scaled = 2; break;
		case 11: E = OUT_vector_EPS; scaled = 2; break;
	}
	RenderEPSMap__EPS_compile_dashed_arrow(OUT, boxsize/scaled, E, bx, by);
	RenderEPSMap__plot_text_at(OUT, NULL, T,
		ConfigureIndexMap__get_int_mp(TL_IS_10051, NULL, session),
		ConfigureIndexMap__get_text_mp(TL_IS_10052, NULL, session),
		bx+E.x*boxsize*6/scaled/5, by+E.y*boxsize*6/scaled/5,
		ConfigureIndexMap__get_int_mp(TL_IS_10053, NULL, session),
		TRUE, TRUE);

}
#line 250 "inter/index-module/Chapter 4/Render EPS Map.w"
;

}
#line 234 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	}
	RenderEPSMap__EPS_compile_line_width_unsetting(OUT);

}
#line 127 "inter/index-module/Chapter 4/Render EPS Map.w"
;
			LOOP_OVER_FAUX_ROOMS(faux_set, R)
				if (Room_position(R).z == eml->map_level)
					
{
#line 283 "inter/index-module/Chapter 4/Render EPS Map.w"
	map_parameter_scope *room_scope = FauxInstances__get_parameters(R);
	int bx = R->fimd.eps_x;
	int by = R->fimd.eps_y;
	int boxsize = ConfigureIndexMap__get_int_mp(TL_IS_10054, room_scope, session)/2;
	
{
#line 292 "inter/index-module/Chapter 4/Render EPS Map.w"
	WRITE("newpath %% Room interior\n");
	if (ConfigureIndexMap__get_int_mp(TL_IS_10055, room_scope, session))
		RenderEPSMap__EPS_compile_set_greyscale(OUT, 75);
	else RenderEPSMap__EPS_compile_set_colour(OUT,
		ConfigureIndexMap__get_text_mp(TL_IS_10056, room_scope, session));
	RenderEPSMap__EPS_compile_room_boundary_path(OUT, bx, by, boxsize,
		ConfigureIndexMap__get_text_mp(TL_IS_10057, room_scope, session));
	WRITE("fill\n\n");

}
#line 287 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	
{
#line 302 "inter/index-module/Chapter 4/Render EPS Map.w"
	if (ConfigureIndexMap__get_int_mp(TL_IS_10058, room_scope, session)) {
		RenderEPSMap__EPS_compile_line_width_setting(OUT,
			 ConfigureIndexMap__get_int_mp(TL_IS_10059, room_scope, session));
		WRITE("newpath %% Room outline\n");
		if (ConfigureIndexMap__get_int_mp(TL_IS_10060, level_scope, session))
			RenderEPSMap__EPS_compile_set_greyscale(OUT, 0);
		else RenderEPSMap__EPS_compile_set_colour(OUT,
			ConfigureIndexMap__get_text_mp(TL_IS_10061, room_scope, session));
		RenderEPSMap__EPS_compile_room_boundary_path(OUT, bx, by, boxsize,
			ConfigureIndexMap__get_text_mp(TL_IS_10062, room_scope, session));
		WRITE("stroke\n");
		RenderEPSMap__EPS_compile_line_width_unsetting(OUT);
	}

}
#line 288 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	
{
#line 317 "inter/index-module/Chapter 4/Render EPS Map.w"
	int offs = ConfigureIndexMap__get_int_mp(TL_IS_10063, room_scope, session);
	int xpart = offs%10000, ypart = offs/10000;
	while (xpart > 5000) xpart-=10000;
	while (xpart < -5000) xpart+=10000;
	bx += xpart*mapunit/100;
	by += ypart*mapunit/100;

	if (ConfigureIndexMap__get_int_mp(TL_IS_10064, level_scope, session))
		RenderEPSMap__EPS_compile_set_greyscale(OUT, 0);
	else RenderEPSMap__EPS_compile_set_colour(OUT,
		ConfigureIndexMap__get_text_mp(TL_IS_10065, room_scope, session));
	text_stream *legend = ConfigureIndexMap__get_text_mp(TL_IS_10066, room_scope, session);
	faux_instance *room_to_name = NULL;
	if (Str__len(legend) == 0) { room_to_name = R; legend = NULL; }
	RenderEPSMap__plot_text_at(OUT, legend, room_to_name,
		ConfigureIndexMap__get_int_mp(TL_IS_10067, room_scope, session),
		ConfigureIndexMap__get_text_mp(TL_IS_10068, room_scope, session),
		bx, by, ConfigureIndexMap__get_int_mp(TL_IS_10069, room_scope, session),
		TRUE, TRUE);

}
#line 289 "inter/index-module/Chapter 4/Render EPS Map.w"
;

}
#line 130 "inter/index-module/Chapter 4/Render EPS Map.w"
;
		}
	}

}
#line 89 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	
{
#line 338 "inter/index-module/Chapter 4/Render EPS Map.w"
	rubric_holder *rh;
	LOOP_OVER_LINKED_LIST(rh, rubric_holder, faux_set->rubrics) {
		int bx = 0, by = 0;
		int xpart = rh->at_offset%10000, ypart = rh->at_offset/10000;
		int mapunit = ConfigureIndexMap__get_int_mp(TL_IS_10070, NULL, session);
		while (xpart > 5000) xpart-=10000;
		while (xpart < -5000) xpart+=10000;
		if (ConfigureIndexMap__get_int_mp(TL_IS_10071, NULL, session))
			RenderEPSMap__EPS_compile_set_greyscale(OUT, 0);
		else RenderEPSMap__EPS_compile_set_colour(OUT, rh->colour);
		faux_instance *O = rh->offset_from;
		if (O) {
			bx = O->fimd.eps_x;
			by = O->fimd.eps_y;
		}
		bx += xpart*mapunit/100; by += ypart*mapunit/100;
		RenderEPSMap__plot_text_at(OUT, rh->annotation, NULL, 128, rh->font, bx, by,
			rh->point_size, TRUE, TRUE); 
	}

}
#line 90 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	if (F_alt == NULL) {
		STREAM_CLOSE(OUT);
	}

}
#line 15 "inter/index-module/Chapter 4/Render EPS Map.w"
;
}

#line 366 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__plot_text_at(OUTPUT_STREAM, text_stream *text_to_plot, faux_instance *I,
	int abbrev_to, text_stream *font, int x, int y, int pointsize, int centre_h, int centre_v) {
	TEMPORARY_TEXT(txt)
	if (text_to_plot) {
		WRITE_TO(txt, "%S", text_to_plot);
	} else if (I) {
		
{
#line 381 "inter/index-module/Chapter 4/Render EPS Map.w"
	if (Str__len(I->printed_name) > 0) {
		WRITE_TO(txt, "%S", I->printed_name);
	}

}
#line 372 "inter/index-module/Chapter 4/Render EPS Map.w"
;
		
{
#line 386 "inter/index-module/Chapter 4/Render EPS Map.w"
	if (Str__len(txt) == 0) {
		text_stream *N = FauxInstances__get_name(I);
		if (Str__len(N)) return;
		WRITE_TO(txt, "%S", N);
	}

}
#line 373 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	} else return;
	RenderEPSMap__plot_stream_at(OUT, txt, I, abbrev_to, font, x, y, pointsize,
		centre_h, centre_v);
	DISCARD_TEXT(txt)
}

#line 393 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__plot_stream_at(OUTPUT_STREAM, text_stream *text_to_plot,
	faux_instance *I, int abbrev_to, text_stream *font, int x, int y, int pointsize,
	int centre_h, int centre_v) {
	TEMPORARY_TEXT(txt)
	Str__copy(txt, text_to_plot);
	
{
#line 410 "inter/index-module/Chapter 4/Render EPS Map.w"
	if (abbrev_to > MAX_EPS_ABBREVIATED_LENGTH) abbrev_to = MAX_EPS_ABBREVIATED_LENGTH;
	while (Str__len(txt) > abbrev_to) {
		int j;
		for (j=Str__len(txt)-1; j>=0; j--)
			if (Characters__vowel(Str__get_at(txt, j))) goto RemoveOne;
		for (j=Str__len(txt)-1; j>=0; j--)
			if (Str__get_at(txt, j) == ' ') goto RemoveOne;
		for (j=Str__len(txt)-1; j>=0; j--)
			if (Characters__islower(Str__get_at(txt, j))) goto RemoveOne;
		for (j=Str__len(txt)-1; j>=0; j--)
			if (Characters__isupper(Str__get_at(txt, j)) == FALSE) goto RemoveOne;
		Str__truncate(txt, abbrev_to);
		break;
		RemoveOne: Str__delete_nth_character(txt, j);
	}

}
#line 398 "inter/index-module/Chapter 4/Render EPS Map.w"
;
	RenderEPSMap__EPS_compile_text(OUT, txt, x, y, font, pointsize, centre_h, centre_v);
	DISCARD_TEXT(txt)
}

#line 430 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_header(OUTPUT_STREAM, int bounding_box_width,
	int bounding_box_height, text_stream *default_font, int default_point_size) {
	WRITE("%%!PS-Adobe EPSF-3.0\n");
	WRITE("%%%%BoundingBox: 0 0 %d %d\n", bounding_box_width, bounding_box_height);
	WRITE("%%%%IncludeFont: %S\n", default_font);
	WRITE("/%S findfont %d scalefont setfont\n", default_font, default_point_size);
}

#line 444 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_circular_path(OUTPUT_STREAM, int x0, int y0, int radius) {
	WRITE("%d %d moveto %% rightmost point\n", x0+radius, y0);
	WRITE("%d %d %d %d %d arc %% full circle traced anticlockwise\n",
		x0, y0, radius, 0, 360);
	WRITE("closepath\n");
}

#line 451 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_rectangular_path(OUTPUT_STREAM, int x0, int y0,
	int x1, int y1) {
	WRITE("%d %d moveto %% bottom left corner\n", x0, y0);
	WRITE("%d %d lineto %% bottom side\n", x1, y0);
	WRITE("%d %d lineto %% right side\n", x1, y1);
	WRITE("%d %d lineto %% top side\n", x0, y1);
	WRITE("closepath\n");
}

#line 463 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_room_boundary_path(OUTPUT_STREAM, int bx, int by,
	int boxsize, text_stream *shape) {
	if (Str__cmp(shape, TL_IS_10072) == 0)
		RenderEPSMap__EPS_compile_rectangular_path(OUT,
			bx-boxsize, by-boxsize, bx+boxsize, by+boxsize);
	else if (Str__cmp(shape, TL_IS_10073) == 0)
		RenderEPSMap__EPS_compile_rectangular_path(OUT,
			bx-2*boxsize, by-boxsize, bx+2*boxsize, by+boxsize);
	else if (Str__cmp(shape, TL_IS_10074) == 0)
		RenderEPSMap__EPS_compile_circular_path(OUT, bx, by, boxsize);
	else
		RenderEPSMap__EPS_compile_rectangular_path(OUT,
			bx-boxsize, by-boxsize, bx+boxsize, by+boxsize);
}

#line 481 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_horizontal_line_path(OUTPUT_STREAM, int x0, int x1, int y) {
	WRITE("%d %d moveto %% LHS\n", x0, y);
	WRITE("%d %d lineto %% RHS\n", x1, y);
	WRITE("closepath\n");
}

#line 490 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_dashed_arrow(OUTPUT_STREAM, int length, vector Dir,
	int x0, int y0) {
	WRITE("[2 1] 0 setdash %% dashed line for arrow\n");
	WRITE("%d %d moveto %% room centre\n", x0, y0);
	WRITE("%d %d rlineto %% arrow out\n", Dir.x*length, Dir.y*length);
	WRITE("stroke\n");
	WRITE("[] 0 setdash %% back to normal solid lines\n");
}

#line 505 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_Bezier_curve(OUTPUT_STREAM, int stiffness0, int stiffness1,
	int x0, int y0, int exit0, int x1, int y1, int exit1, index_session *session) {
	int cx1, cy1, cx2, cy2;
	vector E = SpatialMap__direction_as_vector(exit0, session);
	cx1 = x0+E.x*stiffness0/100; cy1 = y0+E.y*stiffness0/100;
	E = SpatialMap__direction_as_vector(exit1, session);
	cx2 = x1+E.x*stiffness1/100; cy2 = y1+E.y*stiffness1/100;
	WRITE("%d %d moveto %% start of Bezier curve\n", x0, y0);
	WRITE("%d %d %d %d %d %d curveto %% control points 1, 2 and end\n",
		cx1, cy1, cx2, cy2, x1, y1);
	WRITE("stroke\n");
}

#line 523 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_line_width_setting(OUTPUT_STREAM, int new) {
	WRITE("currentlinewidth %% Push old line width onto stack\n");
	WRITE("%d setlinewidth\n", new);
}

#line 528 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_line_width_unsetting(OUTPUT_STREAM) {
	WRITE("setlinewidth %% Pull old line width from stack\n");
}

#line 536 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_text(OUTPUT_STREAM, text_stream *text, int x, int y,
	text_stream *font, int pointsize, int centre_h, int centre_v) {
	WRITE("/%S findfont %d scalefont setfont\n", font, pointsize);
	WRITE("newpath (%S)\n", text);
	if (centre_h) WRITE("dup stringwidth add 2 div %d exch sub %% = X centre-offset\n", x);
	else WRITE("%d %% = X\n", x);
	if (centre_v) WRITE("%d %d 2 div sub %% = Y centre-offset\n", y, pointsize);
	else WRITE("%d %% = Y\n", y);
	WRITE("moveto show\n");
}

#line 555 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_set_colour(OUTPUT_STREAM, text_stream *htmlcolour) {
	if (Str__len(htmlcolour) != 6) {
		WRITE_TO(STDERR, "Colour '%S'\n", htmlcolour);
		internal_error("Improper HTML colour");
	}
	RenderEPSMap__choose_colour_beam(OUT, Str__get_at(htmlcolour, 0), Str__get_at(htmlcolour, 1));
	RenderEPSMap__choose_colour_beam(OUT, Str__get_at(htmlcolour, 2), Str__get_at(htmlcolour, 3));
	RenderEPSMap__choose_colour_beam(OUT, Str__get_at(htmlcolour, 4), Str__get_at(htmlcolour, 5));
	WRITE("setrgbcolor %% From HTML colour %S\n", htmlcolour);
}

#line 566 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__choose_colour_beam(OUTPUT_STREAM, inchar32_t hex1, inchar32_t hex2) {
	int k = RenderEPSMap__hex_to_int(hex1)*16 + RenderEPSMap__hex_to_int(hex2);
	WRITE("%.6g ", (double) (((float) k)/255.0));
}

#line 571 "inter/index-module/Chapter 4/Render EPS Map.w"
int RenderEPSMap__hex_to_int(inchar32_t hex) {
	switch(hex) {
		case '0': return 0;
		case '1': return 1;
		case '2': return 2;
		case '3': return 3;
		case '4': return 4;
		case '5': return 5;
		case '6': return 6;
		case '7': return 7;
		case '8': return 8;
		case '9': return 9;
		case 'a': case 'A': return 10;
		case 'b': case 'B': return 11;
		case 'c': case 'C': return 12;
		case 'd': case 'D': return 13;
		case 'e': case 'E': return 14;
		case 'f': case 'F': return 15;
		default: internal_error("Improper character in HTML colour");
	}
	return 0;
}

#line 597 "inter/index-module/Chapter 4/Render EPS Map.w"
void RenderEPSMap__EPS_compile_set_greyscale(OUTPUT_STREAM, int N) {
	WRITE("%0.02f setgray %% greyscale %d/100ths of white\n", (float) N/100, N);
}
