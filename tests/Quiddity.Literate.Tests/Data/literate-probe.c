/* Probe of the literate module, Chapters 1 and 2 (and the declaration-reading parts of
 * Chapter 3), compiled against the oracle's inter split, which includes the literate
 * module. Its output is a transcript which LiterateProbeTests reproduces call by call.
 *
 * Regenerate on Linux: compile this file with oracle/inter/*.c (clang, with the flags in
 * oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN, renaming inter's main with objcopy),
 * then, in a directory holding a copy of upstream/Internal as "Internal" and of
 * Data/webs as "webs", run it with 2>&1 > literate-oracle.txt.
 *
 * Paths in the transcript are relative to that directory. Webs read in full are dumped
 * line by line; the large webs of the Inform distribution are dumped as a line count
 * and hash for each section (FNV-1a over the code points of the full dump). */
#include "inter.h"

text_stream *Tx(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

/* ------------------------------------------------------------------------ */
/* Hashing */

unsigned int fnv_text(text_stream *T) {
	unsigned int h = 2166136261u;
	for (int i=0; i<Str__len(T); i++) {
		h ^= (unsigned int) Str__get_at(T, i);
		h *= 16777619u;
	}
	return h;
}

int count_lines(text_stream *T) {
	int n = 0;
	for (int i=0; i<Str__len(T); i++) if (Str__get_at(T, i) == '\n') n++;
	return n;
}

/* ------------------------------------------------------------------------ */
/* Dumping */

void dump_text(OUTPUT_STREAM, char *label, text_stream *T) {
	if (T == NULL) WRITE(" %s=null", label);
	else WRITE(" %s<%S>", label, T);
}

void dump_class(OUTPUT_STREAM, ls_class *c) {
	WRITE("[%d/%d b=%x w=%d f=%d", c->major, c->minor, c->options_bitmap,
		c->whitespace_nature, c->follows_title);
	dump_text(OUT, "1", c->operand1);
	dump_text(OUT, "2", c->operand2);
	dump_text(OUT, "3", c->operand3);
	dump_text(OUT, "4", c->operand4);
	if (c->tag_list) {
		text_stream *t;
		LOOP_OVER_LINKED_LIST(t, text_stream, c->tag_list) WRITE(" #%S", t);
	}
	WRITE("]");
}

void dump_language_name(OUTPUT_STREAM, char *label, programming_language *pl) {
	if (pl) WRITE(" %s=%S", label, pl->language_name);
	else WRITE(" %s=none", label);
}

void dump_line(OUTPUT_STREAM, ls_line *L) {
	WRITE("      L%d <%S> ", L->origin.line_count, L->text);
	dump_class(OUT, &(L->classification));
	if (L->footnote_text) WRITE(" fn=%d", L->footnote_text->footnote_text_number);
	if (L->suppress_tangling) WRITE(" suppressed");
	if (L->index_marks) WRITE(" marks=%d", LinkedLists__len(L->index_marks));
	if (L->owning_chunk == NULL) WRITE(" unowned");
	WRITE("\n");
}

void dump_excerpt(OUTPUT_STREAM, ls_code_excerpt *ex) {
	if (ex == NULL) return;
	holon_splice *hs;
	LOOP_OVER_LINKED_LIST(hs, holon_splice, ex->splice_list) {
		WRITE("      splice %d", hs->type);
		dump_text(OUT, "t0", hs->texts[0]);
		dump_text(OUT, "t1", hs->texts[1]);
		dump_text(OUT, "t2", hs->texts[2]);
		if (hs->expansion) dump_text(OUT, "exp", hs->expansion->holon_name);
		if (hs->line) WRITE(" L%d", hs->line->origin.line_count);
		WRITE("\n");
	}
}

void dump_holon(OUTPUT_STREAM, ls_holon *H) {
	WRITE("    holon");
	dump_text(OUT, "name", H->holon_name);
	WRITE(" main=%d webwide=%d top=%d early=%d/%d late=%d/%d addendum=%d file=%d",
		H->main_holon, H->webwide, H->top_level, H->placed_very_early, H->placed_early,
		H->placed_late, H->placed_very_late, H->addendum, H->file_form);
	if (H->addendum_to) dump_text(OUT, "to", H->addendum_to->holon_name);
	dump_text(OUT, "path", H->file_path);
	dump_language_name(OUT, "lang", H->holon_language);
	WRITE(" addenda=%d par=%S", LinkedLists__len(H->addenda),
		H->corresponding_chunk->owner->paragraph_number);
	holon_usage *hu;
	LOOP_OVER_LINKED_LIST(hu, holon_usage, H->holon_usages)
		WRITE(" used(%S x%d)", hu->used_in_paragraph->paragraph_number, hu->multiplicity);
	WRITE("\n");
}

void dump_namespace(OUTPUT_STREAM, ls_holon_namespace *ns) {
	WRITE("  namespace main=%d holons=%d\n", ns->contains_Main, LinkedLists__len(ns->holons));
	ls_holon *H;
	LOOP_OVER_LINKED_LIST(H, ls_holon, ns->holons) dump_holon(OUT, H);
	text_stream *un;
	LOOP_OVER_LINKED_LIST(un, text_stream, ns->unabbreviated_names) WRITE("    un <%S>\n", un);
}

void dump_unit(OUTPUT_STREAM, ls_unit *lsu) {
	WRITE("  unit read=%d notation=%S", lsu->lines_read, lsu->unit_notation->name);
	dump_language_name(OUT, "lang", lsu->language);
	WRITE("\n  heading ");
	dump_class(OUT, &(lsu->heading));
	WRITE("\n  purpose ");
	dump_class(OUT, &(lsu->purpose));
	WRITE("\n");
	for (ls_paragraph *par = lsu->first_par; par; par = par->next_par) {
		WRITE("  par %S id=%d", par->paragraph_number, par->allocation_id);
		if (par->parent_paragraph) WRITE(" parent=%S", par->parent_paragraph->paragraph_number);
		WRITE(" titling ");
		dump_class(OUT, &(par->titling));
		if (par->holon) dump_text(OUT, "holon", par->holon->holon_name);
		if (par->taggings) {
			literate_source_tagging *pt;
			LOOP_OVER_LINKED_LIST(pt, literate_source_tagging, par->taggings)
				WRITE(" tag<%S:%S>", pt->the_tag, pt->caption);
		}
		WRITE(" fns=%d\n", par->footnote_count);
		if (par->footnotes) {
			ls_footnote *F;
			LOOP_OVER_LINKED_LIST(F, ls_footnote, par->footnotes)
				WRITE("    footnote cue=%d text=%d <%S>\n", F->footnote_cue_number,
					F->footnote_text_number, F->cue_text);
		}
		for (ls_chunk *ch = par->first_chunk; ch; ch = ch->next_chunk) {
			WRITE("    chunk %d ", ch->chunk_type);
			dump_class(OUT, &(ch->metadata));
			if (ch->onset_line) WRITE(" onset=L%d", ch->onset_line->origin.line_count);
			if (ch->holon) dump_text(OUT, "holon", ch->holon->holon_name);
			if (ch->plainer) WRITE(" plainer");
			if (ch->hyperlinked) WRITE(" hyperlinked");
			dump_text(OUT, "to", ch->extract_to);
			dump_language_name(OUT, "xlang", ch->extract_language);
			dump_text(OUT, "sym", ch->symbol_defined);
			dump_text(OUT, "val", ch->symbol_value);
			if (ch->carousel_caption_position) WRITE(" carousel=%d", ch->carousel_caption_position);
			WRITE("\n");
			for (ls_line *L = ch->first_line; L; L = L->next_line) dump_line(OUT, L);
			dump_excerpt(OUT, ch->code_excerpt);
		}
	}
	dump_namespace(OUT, lsu->local_holon_namespace);
	ls_error *error;
	LOOP_OVER_LINKED_LIST(error, ls_error, lsu->errors) {
		WRITE("  ");
		WebErrors__write(OUT, error);
		WRITE(" issued=%d\n", error->issued_already);
	}
}

void dump_section(OUTPUT_STREAM, ls_section *S) {
	WRITE(" section <%S> range=%S", S->sect_title, WebRanges__of(S));
	dump_text(OUT, "tag", S->tag_name);
	dump_text(OUT, "claimed", S->sect_claimed_location);
	if (S->source_file_for_section) WRITE(" file=%S", Filenames__get_leafname(S->source_file_for_section));
	WRITE(" part=%d skip=%d-%d extent=%d indep=%d", S->partition_number,
		S->skip_from, S->skip_to, S->sect_extent, S->is_independent_target);
	dump_language_name(OUT, "lang", S->sect_language);
	dump_text(OUT, "langname", S->sect_language_name);
	dump_text(OUT, "titling", S->titling_line_to_insert);
	WRITE("\n");
}

void dump_web(OUTPUT_STREAM, ls_web *W, int hashed) {
	WRITE("web chaptered=%d page=%d", W->chaptered, W->is_page);
	if (W->single_file) WRITE(" single=%S", Filenames__get_leafname(W->single_file));
	if (W->contents_filename) WRITE(" contents=%S", Filenames__get_leafname(W->contents_filename));
	WRITE(" notation=%S", (W->web_notation)?(W->web_notation->name):Tx("none"));
	dump_language_name(OUT, "lang", W->web_language);
	WRITE(" version=%v", &(W->version_number));
	WRITE(" defs=%d classes=%d marks=%d\n", (W->definitions_chunk)?1:0,
		(W->classes_chunk)?1:0, LinkedLists__len(W->index->all_marks));
	web_bibliographic_datum *bd;
	LOOP_OVER_LINKED_LIST(bd, web_bibliographic_datum, W->bibliographic_data)
		WRITE(" datum <%S>=<%S> %d%d%d%d%s\n", bd->key, bd->value, bd->declaration_permitted,
			bd->declaration_mandatory, bd->on_or_off, bd->default_setting_only,
			(bd->alias)?" alias":"");
	ls_conventions *conv;
	LOOP_OVER_LINKED_LIST(conv, ls_conventions, W->conventions) WRITE(" conventions level %d\n", conv->level);
	filename *HF;
	LOOP_OVER_LINKED_LIST(HF, filename, W->header_filenames) WRITE(" header %S\n", Filenames__get_leafname(HF));
	WRITE(" module %S deps=%d\n", W->main_module->module_name, LinkedLists__len(W->main_module->dependencies));
	ls_module *M;
	LOOP_OVER_LINKED_LIST(M, ls_module, W->main_module->dependencies)
		WRITE(" dependency %S chapters=%d\n", M->module_name, LinkedLists__len(M->chapters));
	ls_chapter *C;
	LOOP_OVER_LINKED_LIST(C, ls_chapter, W->chapters) {
		WRITE("chapter %S <%S> <%S> <%S> rubric<%S> imported=%d module=%S", C->ch_range,
			C->ch_title, C->ch_basic_title, C->ch_decorated_title, C->rubric, C->imported,
			(C->owning_module)?(C->owning_module->module_name):Tx("none"));
		dump_language_name(OUT, "lang", C->ch_language);
		dump_text(OUT, "langname", C->ch_language_name);
		WRITE("\n");
		ls_section *S;
		LOOP_OVER_LINKED_LIST(S, ls_section, C->sections) {
			dump_section(OUT, S);
			if (S->literate_source) {
				TEMPORARY_TEXT(buffer)
				dump_unit(buffer, S->literate_source);
				if (hashed) WRITE("  lines=%d hash=%08x\n", count_lines(buffer), fnv_text(buffer));
				else WRITE("%S", buffer);
				DISCARD_TEXT(buffer)
			}
		}
	}
	dump_namespace(OUT, W->global_holon_namespace);
}

void dump_declaration(OUTPUT_STREAM, wcl_declaration *D, int depth) {
	for (int i=0; i<depth; i++) WRITE("  ");
	WRITE("decl ");
	WCL__write_type(OUT, D->declaration_type);
	WRITE(" <%S> mod=%d inbuilt=%d lines=%d surplus=%d errors=%d at=%d body=%d close=%d\n",
		D->name, D->modifier, D->inbuilt, LinkedLists__len(D->declaration_lines),
		LinkedLists__len(D->surplus_lines), LinkedLists__len(D->errors),
		D->declaration_position.line_count, D->body_position.line_count, D->closure_column);
	wcl_error *E;
	LOOP_OVER_LINKED_LIST(E, wcl_error, D->errors) {
		for (int i=0; i<depth; i++) WRITE("  ");
		WRITE("  error L%d: %S\n", E->tfp.line_count, E->message);
	}
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations) dump_declaration(OUT, X, depth+1);
}

void dump_regexp_set(OUTPUT_STREAM, char *label, pl_regexp_set *rs) {
	for (; rs; rs = rs->alternate)
		if (rs->expression[0]) WRITE(" %s/%w/", label, rs->expression);
}

void dump_block(OUTPUT_STREAM, colouring_language_block *block, int depth) {
	for (int i=0; i<depth; i++) WRITE("  ");
	WRITE("block run=%d", block->run);
	dump_text(OUT, "instance", block->run_instance);
	dump_text(OUT, "chars", block->char_set);
	dump_regexp_set(OUT, "re", block->match_regexp_text);
	WRITE("\n");
	colouring_rule *rule;
	LOOP_OVER_LINKED_LIST(rule, colouring_rule, block->rules) {
		for (int i=0; i<depth; i++) WRITE("  ");
		WRITE(" rule sense=%d colour=%d kw=%d prefix=%d n=%d/%d set=%d setp=%d debug=%d",
			rule->sense, rule->match_colour, rule->match_keyword_of_colour, rule->match_prefix,
			rule->number, rule->number_of, rule->set_to_colour, rule->set_prefix_to_colour, rule->debug);
		dump_text(OUT, "text", rule->match_text);
		dump_regexp_set(OUT, "re", rule->match_regexp_text);
		WRITE("\n");
		if (rule->execute_block) dump_block(OUT, rule->execute_block, depth+1);
	}
}

void dump_language(OUTPUT_STREAM, programming_language *pl) {
	WRITE("language <%S>", pl->language_name);
	dump_text(OUT, "details", pl->language_details);
	text_stream *ext;
	LOOP_OVER_LINKED_LIST(ext, text_stream, pl->recognised_filename_extensions) WRITE(" ext<%S>", ext);
	WRITE(" ns=%d clike=%d indent=%d\n", pl->supports_namespaces, pl->C_like, pl->indent_holon_expansion);
	dump_text(OUT, "lc", pl->line_comment);
	dump_text(OUT, "wlc", pl->whole_line_comment);
	dump_text(OUT, "mlo", pl->multiline_comment_open);
	dump_text(OUT, "mlc", pl->multiline_comment_close);
	dump_text(OUT, "sl", pl->string_literal);
	dump_text(OUT, "sle", pl->string_literal_escape);
	dump_text(OUT, "cl", pl->character_literal);
	dump_text(OUT, "cle", pl->character_literal_escape);
	dump_text(OUT, "bin", pl->binary_literal_prefix);
	dump_text(OUT, "oct", pl->octal_literal_prefix);
	dump_text(OUT, "hex", pl->hexadecimal_literal_prefix);
	dump_text(OUT, "neg", pl->negative_literal_prefix);
	dump_text(OUT, "dp", pl->decimal_point_infix);
	dump_text(OUT, "exp", pl->exponent_infix);
	dump_text(OUT, "shebang", pl->shebang);
	dump_text(OUT, "marker", pl->line_marker);
	dump_text(OUT, "sd", pl->start_definition);
	dump_text(OUT, "pd", pl->prolong_definition);
	dump_text(OUT, "ed", pl->end_definition);
	dump_text(OUT, "si", pl->start_ifdef);
	dump_text(OUT, "ei", pl->end_ifdef);
	dump_text(OUT, "sn", pl->start_ifndef);
	dump_text(OUT, "en", pl->end_ifndef);
	dump_regexp_set(OUT, "type", pl->type_notation);
	dump_regexp_set(OUT, "function", pl->function_notation);
	WRITE("\n");
	reserved_word *rw;
	int n = 0;
	LOOP_OVER_LINKED_LIST(rw, reserved_word, pl->reserved_words) {
		WRITE(" %S:%c:%d", rw->word, rw->colour,
			ReservedWords__is_reserved_word(&(pl->built_in_keywords), rw->word, rw->colour));
		if (++n % 10 == 0) WRITE("\n");
	}
	WRITE("\n");
	custom_colour *cc;
	LOOP_OVER_LINKED_LIST(cc, custom_colour, pl->custom_colours)
		WRITE(" colour <%S> %c like %c\n", cc->name, cc->value, cc->like_this);
	if (pl->program) dump_block(OUT, pl->program, 1);
}

void dump_classifier(OUTPUT_STREAM, text_stream *label, ls_classifier *lc) {
	if (LinkedLists__len(lc->rules) == 0) return;
	WRITE(" %S\n", label);
	ls_notation_rule *R;
	LOOP_OVER_LINKED_LIST(R, ls_notation_rule, lc->rules) {
		WRITE("  rule neg=%d ac=%d strip=%d", R->condition.negated, R->condition.atomic_condition,
			R->pattern.strip_indents);
		dump_text(OUT, "from", R->pattern.parsed_from);
		for (int i=0; i<R->pattern.no_tokens; i++) {
			ls_srtoken *tok = &(R->pattern.tokens[i]);
			if (tok->wildcard >= 0) WRITE(" W%d%s%s%s", tok->wildcard, (tok->whitespace)?"w":"",
				(tok->nonwhitespace)?"n":"", (tok->digital)?"d":"");
			else WRITE(" F<%S>", tok->fixed_content);
		}
		WRITE(" => %d opts=%x newpar=%d", R->outcome.outcome_ID, R->outcome.options_applied,
			R->outcome.new_paragraph);
		dump_text(OUT, "error", R->outcome.error);
		WRITE("\n");
	}
}

void dump_notation(OUTPUT_STREAM, ls_notation *ntn) {
	WRITE("notation <%S> fn=%d trim=%d/%d", ntn->name, ntn->footnotes_in_commentary,
		ntn->holons_trimmed_above, ntn->holons_trimmed_below);
	text_stream *ext;
	LOOP_OVER_LINKED_LIST(ext, text_stream, ntn->recognised_filename_extensions) WRITE(" ext<%S>", ext);
	for (int i=0; i<NO_DEFINED_NTNMARKER_VALUES; i++) {
		dump_text(OUT, "l", ntn->left_marker[i]);
		dump_text(OUT, "r", ntn->right_marker[i]);
	}
	WRITE("\n");
	dump_classifier(OUT, Tx("main"), ntn->main_classifier);
	for (int i=0; i<NO_DEFINED_LSNROID_VALUES; i++) {
		TEMPORARY_TEXT(label)
		WRITE_TO(label, "residue %d", i);
		dump_classifier(OUT, label, ntn->residue_classifier[i]);
		Str__clear(label);
		WRITE_TO(label, "options %d", i);
		dump_classifier(OUT, label, ntn->options_classifier[i]);
		DISCARD_TEXT(label)
	}
}

void dump_conventions(OUTPUT_STREAM, ls_conventions *conv) {
	WRITE("conventions level=%d\n", conv->level);
	for (int i=0; i<NO_DEFINED_LSCONVENTION_VALUES; i++)
		if (conv->setting_made[i]) {
			WRITE("  %d: %d", i, conv->integer_value[i]);
			dump_text(OUT, "t", conv->textual_value[i]);
			dump_text(OUT, "t2", conv->textual_value2[i]);
			WRITE("\n");
		}
}

void dump_objects(OUTPUT_STREAM, wcl_declaration *D) {
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, D->declarations) {
		if (GENERAL_POINTER_IS_NULL(X->object_declared)) { dump_objects(OUT, X); continue; }
		switch (X->declaration_type) {
			case LANGUAGE_WCLTYPE: dump_language(OUT, RETRIEVE_POINTER_programming_language(X->object_declared)); break;
			case NOTATION_WCLTYPE: dump_notation(OUT, RETRIEVE_POINTER_ls_notation(X->object_declared)); break;
			case CONVENTIONS_WCLTYPE: dump_conventions(OUT, RETRIEVE_POINTER_ls_conventions(X->object_declared)); break;
		}
		dump_objects(OUT, X);
	}
}

/* ------------------------------------------------------------------------ */
/* Scenarios */

void rewrites(void) {
	PRINT("== rewrites\n");
	const char *samples[] = { "plain", "a<b>c", "@<Name@>", "[[x]]", "--- -- -", "\\(x\\)", "''quoted''", "x\ty", 0 };
	wcl_declaration *G = WCL__global_resources();
	wcl_declaration *X;
	LOOP_OVER_LINKED_LIST(X, wcl_declaration, G->declarations)
		if (X->declaration_type == NOTATION_WCLTYPE) {
			ls_notation *ntn = RETRIEVE_POINTER_ls_notation(X->object_declared);
			notation_rewriting_machine *machines[6] = { ntn->preprocessor, ntn->postprocessor,
				ntn->code_preprocessor, ntn->code_postprocessor, ntn->commentary_preprocessor,
				ntn->commentary_postprocessor };
			for (int m=0; m<6; m++)
				for (int i=0; samples[i]; i++) {
					text_stream *in = Str__new(); WRITE_TO(in, "%s", samples[i]);
					text_stream *out = Str__new();
					WebNotation__rewrite(out, in, machines[m]);
					if (Str__ne(in, out)) PRINT("%S %d <%S> -> <%S>\n", ntn->name, m, in, out);
				}
		}
}

void read_wcl(char *path) {
	PRINT("== wcl %s\n", path);
	filename *F = Filenames__from_text(Tx(path));
	wcl_declaration *D = WCL__read_for_type_only_forgivingly(F, MISCELLANY_WCLTYPE);
	dump_declaration(STDOUT, D, 0);
	if (WCL__is_correct(D)) {
		WCL__parse_declarations(D);
		PRINT("-- parsed\n");
		dump_declaration(STDOUT, D, 0);
		dump_objects(STDOUT, D);
	}
	PRINT("-- read\n");
	D = WCL__read_anything(F);
	PRINT("%s\n", (D)?"(read)":"(none)");
}

ls_web *read_web(char *path, int as_extension, int hashed) {
	PRINT("== web %s\n", path);
	text_stream *T = Str__new(); WRITE_TO(T, "%s", path);
	wcl_declaration *D = NULL;
	if (as_extension) {
		filename *F = Filenames__from_text(T);
		D = WCL__read_web_or_halt(NULL, F, NULL);
	} else {
		filename *F = Filenames__from_text(T);
		pathname *P = NULL;
		if (TextFiles__exists(F) == FALSE) { P = Pathnames__from_text(T); F = NULL; }
		D = WCL__read_web(P, F);
	}
	if (D == NULL) { PRINT("(unreadable)\n"); return NULL; }
	ls_web *W = WebStructure__from_declaration(D);
	if (as_extension) {
		programming_language *pl = Languages__find(W, Tx("Inform 7"));
		WebStructure__set_language(W, pl);
	}
	WebStructure__read_web_source(W, FALSE, FALSE);
	dump_web(STDOUT, W, hashed);
	return W;
}

void references(ls_colony *C, ls_web *Wm, const char **texts) {
	PRINT("== references %s\n", (Wm)?"with web":"without web");
	filename *for_HTML = Filenames__from_text(Tx("webs/docs/out/page.html"));
	for (int i=0; texts[i]; i++) {
		text_stream *text = Str__new(); WRITE_TO(text, "%s", texts[i]);
		text_stream *url = Str__new(), *title = Str__new();
		int ext = 0;
		int r = Colonies__resolve_reference_in_weave(C, url, title, for_HTML, text, Wm, NULL, &ext);
		PRINT("<%s> r=%d ext=%d url=<%S> title=<%S>\n", texts[i], r, ext, url, title);
	}
}

void colonies(ls_web *multi) {
	PRINT("== colony\n");
	filename *F = Filenames__from_text(Tx("webs/colony.inweb"));
	wcl_declaration *D = WCL__read_anything(F);
	if (D == NULL) { PRINT("(none)\n"); return; }
	dump_declaration(STDOUT, D, 0);
	ls_colony *C = RETRIEVE_POINTER_ls_colony(D->object_declared);
	PRINT("colony home=<%S> assets=<%S>\n", C->home, C->assets_path);
	PRINT("colony home path=%p\n", Colonies__home(C));
	ls_colony_member *CM;
	LOOP_OVER_LINKED_LIST(CM, ls_colony_member, C->members) {
		PRINT("member <%S> path=<%S> weave=<%S> leaf=<%S> pattern=<%S> nav=<%S> crumbs=<%S> ext=%d internal=%d loaded=%d\n",
			CM->name, CM->path, CM->weave_path, CM->home_leaf, CM->default_pattern_name,
			CM->navigation_name, CM->crumbs, CM->external, (CM->internal_declaration)?1:0,
			(CM->loaded)?1:0);
		breadcrumb_request *br;
		LOOP_OVER_LINKED_LIST(br, breadcrumb_request, CM->breadcrumb_tail)
			PRINT("  crumb <%S> <%S>\n", br->breadcrumb_text, br->breadcrumb_link);
		PRINT("  weave path %p\n", Colonies__weave_path(CM));
	}
	PRINT("find multi: %d\n", (Colonies__find_ls_colony_member(multi))?1:0);
	const char *with_web[] = { "https://example.com/x", "a.b", "classic", "multi: First Section",
		"First Section", "Getting Started", "Chapter 1", "Pythonic", "multi", "The notes -> Notes",
		"Introduction", "multi: Extras", 0 };
	references(C, multi, with_web);
	const char *without_web[] = { "no such thing", "classic", "Notes", "x: y", 0 };
	references(C, NULL, without_web);
	text_stream *link = Str__new();
	Colonies__link_URL(link, C, Tx("//classic//"), Filenames__from_text(Tx("webs/docs/index.html")));
	PRINT("link <%S>\n", link);
	text_stream *crumbs = Str__new();
	ls_colony_member *first = FIRST_IN_LINKED_LIST(ls_colony_member, C->members);
	Colonies__drop_initial_breadcrumbs(crumbs, C, Filenames__from_text(Tx("webs/docs/index.html")),
		first->breadcrumb_tail);
	PRINT("crumbs <%S>\n", crumbs);
	PRINT("assets %p\n", Colonies__assets_path(C, multi));
}

void fragments(void) {
	PRINT("== fragments\n");
	const char *languages[] = { "Inform 6", "C", "Python", "None", 0 };
	const char *code = "x = 1; ! a comment\n\"a string\" 'c' /* block\ncomment */ y\n\n# hash\nlast";
	for (int i=0; languages[i]; i++) {
		programming_language *pl = Languages__find(NULL, Tx(languages[i]));
		text_file_position tfp = TextFiles__nowhere();
		tfp.line_count = 10;
		ls_unit *lsu = LiterateSource__code_fragment_to_unit(WebNotation__default(FALSE), pl, Tx(code), tfp);
		PRINT("fragment in %s\n", languages[i]);
		dump_unit(STDOUT, lsu);
	}
}

void bibliographic(ls_web *W) {
	PRINT("== bibliographic\n");
	const char *keys[] = { "Title", "Capitalized Title", "Capitalised Author", "Purpose", "Licence",
		"License", "Build Number", "Nonexistent", "Version Number", "Semantic Version Number", 0 };
	for (int i=0; keys[i]; i++) {
		text_stream *key = Tx(keys[i]);
		text_stream *value = Bibliographic__get_datum(W, key);
		PRINT("%s: <%S> exists=%d set=%d\n", keys[i], value, Bibliographic__data_exists(W, key),
			Bibliographic__datum_has_been_set(W, key));
	}
}

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(0, NULL);
	LiterateModule__start();
	Pathnames__set_path_to_LP_resources(Pathnames__from_text(Tx("Internal")));

	PRINT("== resources\n");
	wcl_declaration *G = WCL__global_resources();
	dump_declaration(STDOUT, G, 0);
	dump_objects(STDOUT, G);
	PRINT("default notation %S embedded %S\n", WebNotation__default(FALSE)->name,
		WebNotation__default(TRUE)->name);
	rewrites();

	read_wcl("webs/errors/indent.inweb");
	read_wcl("webs/errors/unclosed.inweb");
	read_wcl("webs/errors/nesting.inweb");
	read_wcl("webs/errors/outside.inweb");
	read_wcl("webs/errors/notation.inweb");
	read_wcl("webs/errors/language.inweb");
	read_wcl("webs/errors/conventions.inweb");

	ls_web *classic = read_web("webs/classic.w", FALSE, FALSE);
	bibliographic(classic);
	read_web("webs/demo.py.md", FALSE, FALSE);
	read_web("webs/plain.md", FALSE, FALSE);
	ls_web *multi = read_web("webs/multi", FALSE, FALSE);
	ls_web *conv = read_web("webs/conv", FALSE, FALSE);
	bibliographic(conv);
	colonies(multi);
	fragments();

	read_web("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Source/Contents.w", TRUE, TRUE);
	read_web("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Source/Contents.w", TRUE, TRUE);
	read_web("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture16Kit", FALSE, FALSE);
	read_web("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture32Kit", FALSE, TRUE);
	read_web("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/BasicInformKit", FALSE, TRUE);
	read_web("Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Inter/EnglishLanguageKit", FALSE, TRUE);
	read_web("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/CommandParserKit", FALSE, TRUE);
	read_web("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/DialogueKit", FALSE, TRUE);
	read_web("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/WorldModelKit", FALSE, TRUE);

	LiterateModule__end();
	Foundation__end();
	return 0;
}
