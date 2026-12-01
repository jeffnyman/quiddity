/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 18 "services/problems-module/Chapter 1/Problems Module.w"
MAKE_ANNOTATION_FUNCTIONS(problem_falls_under, parse_node)

#line 23 "services/problems-module/Chapter 1/Problems Module.w"
void ProblemsModule__start(void) {
	Annotations__allow_for_category(L2_NCAT, problem_falls_under_ANNOT);
	Annotations__declare_type(problem_falls_under_ANNOT,
		ProblemsModule__write_problem_falls_under_ANNOT);
}
void ProblemsModule__end(void) {
}
void ProblemsModule__write_problem_falls_under_ANNOT(text_stream *OUT, parse_node *p) {
	if (Node__get_problem_falls_under(p))
		WRITE("{under: '%W'}", Node__get_text(Node__get_problem_falls_under(p)));
}

#line 15 "services/problems-module/Chapter 2/Problems, Level 0.w"
text_stream *sigil_of_required_problem = NULL;

#line 17 "services/problems-module/Chapter 2/Problems, Level 0.w"
int sigil_of_required_problem_found = FALSE;
int echo_problem_message_sigils = FALSE;
int crash_on_all_problems = FALSE;

#line 21 "services/problems-module/Chapter 2/Problems, Level 0.w"
void ProblemSigils__exit(int code) {
	if ((sigil_of_required_problem) && (sigil_of_required_problem_found == FALSE))
		exit(0); 
	exit(code);
}

#line 35 "services/problems-module/Chapter 2/Problems, Level 0.w"
void ProblemSigils__force_crash(void) {
	STREAM_FLUSH(STDOUT);
	STREAM_FLUSH(DL);
	WRITE_TO(STDERR,
		"*** Intentionally crashing to force stack backtrace to console logs ***\n");
	STREAM_FLUSH(STDERR);
	parse_node *PN = NULL; LOG("$T", PN->next);
	ProblemSigils__exit(1); 
}

#line 49 "services/problems-module/Chapter 2/Problems, Level 0.w"
void ProblemSigils__require(text_stream *sigil) {
	sigil_of_required_problem = Str__duplicate(sigil);
}

#line 57 "services/problems-module/Chapter 2/Problems, Level 0.w"
void ProblemSigils__echo_sigils(int state) {
	echo_problem_message_sigils = state;
}

#line 65 "services/problems-module/Chapter 2/Problems, Level 0.w"
void ProblemSigils__crash_on_problems(int state) {
	crash_on_all_problems = state;
}

#line 95 "services/problems-module/Chapter 2/Problems, Level 0.w"
text_stream *sigil_of_latest_problem = NULL;
text_stream *sigil_of_latest_unlinked_problem = NULL;

#line 11 "services/problems-module/Chapter 2/Problems, Level 1.w"
text_stream *PBUFF = NULL;

#line 13 "services/problems-module/Chapter 2/Problems, Level 1.w"
void ProblemBuffer__clear(void) {
	if (PBUFF == NULL) PBUFF = Str__new();
	else Str__clear(PBUFF);
}

#line 32 "services/problems-module/Chapter 2/Problems, Level 1.w"
void ProblemBuffer__copy_text(wording W) {
	W = Wordings__truncate(W, QUOTATION_TOLERANCE_LIMIT);
	WRITE_TO(PBUFF, "%<W", W);
}

#line 40 "services/problems-module/Chapter 2/Problems, Level 1.w"
parse_node *redirected_sentence = NULL;
parse_node *redirected_to_A = NULL, *redirected_to_B = NULL;
void ProblemBuffer__redirect_problem_sentence(parse_node *from,
	parse_node *A, parse_node *B) {
	redirected_sentence = from; redirected_to_A = A; redirected_to_B = B;
}

#line 55 "services/problems-module/Chapter 2/Problems, Level 1.w"
void ProblemBuffer__copy_source_reference(wording W) {
	if (Wordings__empty(W)) { WRITE_TO(PBUFF, "<no text>"); return; }
	source_file *referred = Lexer__file_of_origin(Wordings__first_wn(W));
	TEMPORARY_TEXT(file)
	if (referred) {
		WRITE_TO(file, "%f", TextFromFiles__get_filename(referred));
		pathname *proj = HTML__get_link_abbreviation_path();
		if (proj) {
			TEMPORARY_TEXT(project_prefix)
			WRITE_TO(project_prefix, "%p", proj);
			if (Str__prefix_eq(file, project_prefix, Str__len(project_prefix)))
				Str__delete_n_characters(file, Str__len(project_prefix));
		}
	} else {
		WRITE_TO(file, "(no file)");
	}
	WRITE_TO(PBUFF, "'");
	ProblemBuffer__copy_text(W);
	text_stream *paraphrase = file;
	#ifdef DESCRIBE_SOURCE_FILE_PROBLEMS_CALLBACK
	paraphrase = DESCRIBE_SOURCE_FILE_PROBLEMS_CALLBACK(paraphrase, referred, file);
	#endif
	WRITE_TO(PBUFF, "' %c%S%c%S%c%d%c",
		SOURCE_REF_CHAR, paraphrase,
		SOURCE_REF_CHAR, file,
		SOURCE_REF_CHAR, Wordings__location(W).line_number,
		SOURCE_REF_CHAR);
	if ((redirected_sentence) &&
		(redirected_to_A) &&
		(redirected_to_B) &&
		(Wordings__eq(Node__get_text(redirected_sentence), W))) {
		WRITE_TO(PBUFF, " (which asserts that ");
		ProblemBuffer__copy_source_reference(
			Node__get_text(redirected_to_A));
		WRITE_TO(PBUFF, " is/are ");
		ProblemBuffer__copy_source_reference(
			Node__get_text(redirected_to_B));
		WRITE_TO(PBUFF, ")");
	}
	DISCARD_TEXT(file)
}

#line 97 "services/problems-module/Chapter 2/Problems, Level 1.w"
void ProblemBuffer__copy_file_reference(text_stream *file_ref, int line) {
	TEMPORARY_TEXT(file)
	WRITE_TO(file, "%S", file_ref);
	pathname *proj = HTML__get_link_abbreviation_path();
	if (proj) {
		TEMPORARY_TEXT(project_prefix)
		WRITE_TO(project_prefix, "%p", proj);
		if (Str__prefix_eq(file, project_prefix, Str__len(project_prefix)))
			Str__delete_n_characters(file, Str__len(project_prefix));
		DISCARD_TEXT(project_prefix)
	} else {
		WRITE_TO(file, "(no file)");
	}
	text_stream *paraphrase = file;
	#ifdef DESCRIBE_SOURCE_FILE_PROBLEMS_CALLBACK
	paraphrase = DESCRIBE_SOURCE_FILE_PROBLEMS_CALLBACK(paraphrase, NULL, file);
	#endif
	WRITE_TO(PBUFF, " %c%S%c%S%c%d%c",
		SOURCE_REF_CHAR, paraphrase,
		SOURCE_REF_CHAR, file,
		SOURCE_REF_CHAR, line,
		SOURCE_REF_CHAR);
	DISCARD_TEXT(file)
}

#line 133 "services/problems-module/Chapter 2/Problems, Level 1.w"
int problem_count_at_last_in = 1;
text_stream problems_file_struct; 
text_stream *problems_file = &problems_file_struct; 
int problems_file_active = FALSE; 
int currently_issuing_a_warning = FALSE;

#line 143 "services/problems-module/Chapter 2/Problems, Level 1.w"
void ProblemBuffer__output_problem_buffer_to(OUTPUT_STREAM, int indentation) {
	int line_width = 0, html_flag = FALSE;
	int sig_mode = FALSE, break_width = PROBLEM_WORD_WRAP_WIDTH; filename *fallback = NULL;
	#ifdef FORMAT_CONSOLE_PROBLEMS_CALLBACK
	FORMAT_CONSOLE_PROBLEMS_CALLBACK(&sig_mode, &break_width, &fallback);
	#endif
	if (OUT == problems_file) html_flag = TRUE;

	if (sig_mode == FALSE)
		for (int k=0; k<indentation; k++) { WRITE("  "); line_width+=2; }
	TEMPORARY_TEXT(first)
	TEMPORARY_TEXT(second)
	TEMPORARY_TEXT(third)
	
{
#line 180 "services/problems-module/Chapter 2/Problems, Level 1.w"
	for (int i=0, f=0, L=Str__len(PBUFF); i<L; i++) {
		inchar32_t c = Str__get_at(PBUFF, i);
		if (c == SOURCE_REF_CHAR) f++;
		else if (f == 1) PUT_TO(first, c);
		else if (f == 2) PUT_TO(second, c);
		else if (f == 3) PUT_TO(third, c);
	}

}
#line 156 "services/problems-module/Chapter 2/Problems, Level 1.w"
;

	int i = 0;
	
{
#line 199 "services/problems-module/Chapter 2/Problems, Level 1.w"
	if ((html_flag) && (Str__includes_wide_string_at(PBUFF, U">-->", i))) {
		if (problem_count > problem_count_at_last_in) {
			HTML_TAG("hr");
		}
		HTML_OPEN_WITH("p", "class=\"hang\"");
		if (currently_issuing_a_warning) WRITE("<b>Warning.</b> ");
		else WRITE("<b>Problem.</b> ");
		i = 4;
	} else if (Str__includes_wide_string_at(PBUFF, U">++>", i)) {
		if (html_flag) HTML_OPEN_WITH("p", "class=\"in2\"") else WRITE("  ");
		i = 4;
	} else if (Str__includes_wide_string_at(PBUFF, U">--->", i)) {
		if (html_flag) {
			HTML_CLOSE("p"); HTML_TAG("hr");
		}
		problem_count_at_last_in = problem_count+1;
		i = 5;
	} else if (Str__includes_wide_string_at(PBUFF, U">+++>", i)) {
		if (html_flag) HTML_OPEN_WITH("p", "halftightin3\"") else WRITE("  ");
		i = 5;
	} else if (Str__includes_wide_string_at(PBUFF, U">++++>", i)) {
		if (html_flag) HTML_OPEN_WITH("p", "class=\"tightin3\"") else WRITE("  ");
		i = 6;
	} else if (html_flag) HTML_OPEN("p");

}
#line 159 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	
{
#line 225 "services/problems-module/Chapter 2/Problems, Level 1.w"
	if ((sig_mode) && (Str__includes_wide_string_at(PBUFF, U">-->", i))) {
		WRITE("\033[1m");
		if (Str__len(second) > 0) {
			WRITE("%p%S:%S: ", HTML__get_link_abbreviation_path(), second, third);
		} else if (fallback) {
			WRITE("%f:1: ", fallback);
		}
		WRITE("\033[31m");
		WRITE("problem: ");
		WRITE("\033[0m");
		i = 4;
	}

}
#line 160 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	for (; i<Str__len(PBUFF); i++) {
		inchar32_t c = Str__get_at(PBUFF, i);
		
{
#line 244 "services/problems-module/Chapter 2/Problems, Level 1.w"
	if (html_flag == FALSE) {
		if (c == PROTECTED_LT_CHAR) {
			while ((i<Str__len(PBUFF)) && (Str__get_at(PBUFF, i) != PROTECTED_GT_CHAR)) i++;
			continue;
		}
		if ((c == '<') &&
				((Str__includes_wide_string_at_insensitive(PBUFF, U"<i>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<b>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<img>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<a>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<font>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<i ", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<b ", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<img ", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<a ", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<font ", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"<span ", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"</i>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"</b>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"</img>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"</a>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"</span>", i)) ||
				(Str__includes_wide_string_at_insensitive(PBUFF, U"</font>", i)))) {
			while ((i<Str__len(PBUFF)) && (Str__get_at(PBUFF, i) != '>')) i++;
			continue;
		}
	}

}
#line 163 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
		if ((html_flag == FALSE) && (c == SOURCE_REF_CHAR))
			
{
#line 291 "services/problems-module/Chapter 2/Problems, Level 1.w"
	WRITE("("); line_width++;
	while (Str__get_at(PBUFF, ++i) != SOURCE_REF_CHAR)
		
{
#line 301 "services/problems-module/Chapter 2/Problems, Level 1.w"
	c = Str__get_at(PBUFF, i);
	if (Characters__is_whitespace(c)) { 
		int l = i; while (Characters__is_whitespace(Str__get_at(PBUFF, l))) l++;
		if (Str__get_at(PBUFF, l) == 0) break; 
		i = l - 1; 
		if (html_flag) PROBLEMS_HTML_EMITTER(OUT, ' ');
		else 
{
#line 321 "services/problems-module/Chapter 2/Problems, Level 1.w"
	int word_width = 0;
	while ((!Characters__is_whitespace(Str__get_at(PBUFF, l))) && (Str__get_at(PBUFF, l) != 0)
		&& (Str__get_at(PBUFF, l) != SOURCE_REF_CHAR))
		l++, word_width++;
	if (line_width + word_width + 1 >= break_width) {
		WRITE("\n"); line_width = 0;
		for (l=0; l<indentation+1; l++) { line_width+=2; WRITE("  "); }
	} else {
		WRITE(" "); line_width++;
	}

}
#line 307 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	} else {
		line_width++;
		if (c == PROTECTED_LT_CHAR) PUT('<');
		else if (c == PROTECTED_GT_CHAR) PUT('>');
		else if (c == PROTECTED_QUOT_CHAR) PUT('"');
		else if (html_flag) PROBLEMS_HTML_EMITTER(OUT, c);
		else if ((c != SOURCE_REF_CHAR) && (c != FORCE_NEW_PARA_CHAR)) WRITE("%c", c);
	}

}
#line 293 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	while (Str__get_at(PBUFF, ++i) != SOURCE_REF_CHAR) ;
	WRITE(", line "); line_width += 7;
	while (Str__get_at(PBUFF, ++i) != SOURCE_REF_CHAR)
		
{
#line 301 "services/problems-module/Chapter 2/Problems, Level 1.w"
	c = Str__get_at(PBUFF, i);
	if (Characters__is_whitespace(c)) { 
		int l = i; while (Characters__is_whitespace(Str__get_at(PBUFF, l))) l++;
		if (Str__get_at(PBUFF, l) == 0) break; 
		i = l - 1; 
		if (html_flag) PROBLEMS_HTML_EMITTER(OUT, ' ');
		else 
{
#line 321 "services/problems-module/Chapter 2/Problems, Level 1.w"
	int word_width = 0;
	while ((!Characters__is_whitespace(Str__get_at(PBUFF, l))) && (Str__get_at(PBUFF, l) != 0)
		&& (Str__get_at(PBUFF, l) != SOURCE_REF_CHAR))
		l++, word_width++;
	if (line_width + word_width + 1 >= break_width) {
		WRITE("\n"); line_width = 0;
		for (l=0; l<indentation+1; l++) { line_width+=2; WRITE("  "); }
	} else {
		WRITE(" "); line_width++;
	}

}
#line 307 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	} else {
		line_width++;
		if (c == PROTECTED_LT_CHAR) PUT('<');
		else if (c == PROTECTED_GT_CHAR) PUT('>');
		else if (c == PROTECTED_QUOT_CHAR) PUT('"');
		else if (html_flag) PROBLEMS_HTML_EMITTER(OUT, c);
		else if ((c != SOURCE_REF_CHAR) && (c != FORCE_NEW_PARA_CHAR)) WRITE("%c", c);
	}

}
#line 297 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	WRITE(")"); line_width++;

}
#line 165 "services/problems-module/Chapter 2/Problems, Level 1.w"

		else 
{
#line 301 "services/problems-module/Chapter 2/Problems, Level 1.w"
	c = Str__get_at(PBUFF, i);
	if (Characters__is_whitespace(c)) { 
		int l = i; while (Characters__is_whitespace(Str__get_at(PBUFF, l))) l++;
		if (Str__get_at(PBUFF, l) == 0) break; 
		i = l - 1; 
		if (html_flag) PROBLEMS_HTML_EMITTER(OUT, ' ');
		else 
{
#line 321 "services/problems-module/Chapter 2/Problems, Level 1.w"
	int word_width = 0;
	while ((!Characters__is_whitespace(Str__get_at(PBUFF, l))) && (Str__get_at(PBUFF, l) != 0)
		&& (Str__get_at(PBUFF, l) != SOURCE_REF_CHAR))
		l++, word_width++;
	if (line_width + word_width + 1 >= break_width) {
		WRITE("\n"); line_width = 0;
		for (l=0; l<indentation+1; l++) { line_width+=2; WRITE("  "); }
	} else {
		WRITE(" "); line_width++;
	}

}
#line 307 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	} else {
		line_width++;
		if (c == PROTECTED_LT_CHAR) PUT('<');
		else if (c == PROTECTED_GT_CHAR) PUT('>');
		else if (c == PROTECTED_QUOT_CHAR) PUT('"');
		else if (html_flag) PROBLEMS_HTML_EMITTER(OUT, c);
		else if ((c != SOURCE_REF_CHAR) && (c != FORCE_NEW_PARA_CHAR)) WRITE("%c", c);
	}

}
#line 166 "services/problems-module/Chapter 2/Problems, Level 1.w"
;
	}
	if (html_flag) HTML_CLOSE("p")
	else WRITE("\n");

	DISCARD_TEXT(first)
	DISCARD_TEXT(second)
	DISCARD_TEXT(third)
}

#line 336 "services/problems-module/Chapter 2/Problems, Level 1.w"
text_stream *redirected_problem_text = NULL; 
text_stream *ProblemBuffer__redirect_problem_stream(text_stream *S) {
	redirected_problem_text = S;
	return S;
}

#line 342 "services/problems-module/Chapter 2/Problems, Level 1.w"
void ProblemBuffer__output_problem_buffer(int indentation) {
	if (redirected_problem_text == NULL) {
		ProblemBuffer__output_problem_buffer_to(problems_file, indentation);
		WRITE_TO(problems_file, "\n");
		ProblemBuffer__output_problem_buffer_to(STDERR, indentation);
		STREAM_FLUSH(STDERR);
		WRITE_TO(DL, "\n");
		ProblemBuffer__output_problem_buffer_to(DL, indentation);
		WRITE_TO(DL, "\n");
	} else {
		ProblemBuffer__output_problem_buffer_to(redirected_problem_text, indentation);
	}
}

#line 366 "services/problems-module/Chapter 2/Problems, Level 1.w"
int tail_of_report_written = FALSE;
void ProblemBuffer__write_reports(int disaster_struck) {
	if (tail_of_report_written) return;
	tail_of_report_written = TRUE;

	crash_on_all_problems = FALSE;
	#ifdef INFORMATIONAL_ADDENDA_PROBLEMS_CALLBACK
	int pc = problem_count;
	INFORMATIONAL_ADDENDA_PROBLEMS_CALLBACK(disaster_struck, problem_count);
	problem_count = pc;
	#endif
	if (problems_file_active) {
		#ifdef END_PROBLEM_FILE_PROBLEMS_CALLBACK
		END_PROBLEM_FILE_PROBLEMS_CALLBACK(problems_file);
		#endif
		#ifndef END_PROBLEM_FILE_PROBLEMS_CALLBACK
		HTML__footer(problems_file);
		#endif
	}
}

#line 27 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__find_headings_at(parse_node_tree *T, parse_node *sentence,
	parse_node **problem_headings) {
	for (int i=0; i<NO_HEADING_LEVELS; i++) problem_headings[i] = NULL;
	if (sentence == NULL) return;
	SyntaxTree__traverse_to_find(T, Problems__visit_for_headings, &sentence);
	parse_node *p = Node__get_problem_falls_under(sentence);
	while (p) {
		int L = Annotations__read_int(p, heading_level_ANNOT);
		problem_headings[L] = p;
		p = Node__get_problem_falls_under(p);
	}
}

#line 40 "services/problems-module/Chapter 2/Problems, Level 2.w"
int Problems__visit_for_headings(parse_node *p, parse_node *from,
	parse_node **sentence) {
	if (p == *sentence) {
		Node__set_problem_falls_under(p, from);
		return TRUE;
	}
	if (Node__get_type(p) == HEADING_NT) {
		Node__set_problem_falls_under(p, from);
	}
	return FALSE;
}

#line 62 "services/problems-module/Chapter 2/Problems, Level 2.w"
parse_node *last_problem_headings[NO_HEADING_LEVELS];

#line 74 "services/problems-module/Chapter 2/Problems, Level 2.w"
int	do_not_locate_problems = FALSE;
int warning_count = 0;

#line 77 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__show_problem_location(parse_node_tree *T) {
	parse_node *problem_headings[NO_HEADING_LEVELS];
	int i, f = FALSE;
	if (problem_count + warning_count == 0) {
		#ifdef FIRST_PROBLEMS_CALLBACK
		FIRST_PROBLEMS_CALLBACK(problems_file);
		#endif
		for (i=0; i<NO_HEADING_LEVELS; i++) last_problem_headings[i] = NULL;
	}
	if ((T == NULL) || (do_not_locate_problems)) return;
	Problems__find_headings_at(T, current_sentence, problem_headings);
	for (i=0; i<NO_HEADING_LEVELS; i++) if (problem_headings[i] != NULL) f = TRUE;
	if (f)
		for (i=1; i<NO_HEADING_LEVELS; i++)
			if (last_problem_headings[i] != problem_headings[i]) {
				
{
#line 103 "services/problems-module/Chapter 2/Problems, Level 2.w"
	source_file *pos = NULL;
	ProblemBuffer__clear();
	if (problem_count > 0) WRITE_TO(PBUFF, ">---> ");
	WRITE_TO(PBUFF, "In");
	for (f=FALSE; i<NO_HEADING_LEVELS; i++)
		if (problem_headings[i] != NULL) {
			wording W = Node__get_text(problem_headings[i]);
			#ifdef WORDING_FOR_HEADING_NODE_PROBLEMS_CALLBACK
			W = WORDING_FOR_HEADING_NODE_PROBLEMS_CALLBACK(problem_headings[i]);
			#endif
			pos = Lexer__file_of_origin(Wordings__first_wn(W));
			if (f) WRITE_TO(PBUFF, ", ");
			else WRITE_TO(PBUFF, " ");
			f = TRUE;
			ProblemBuffer__copy_text(W);
		}
	if (f == FALSE) WRITE_TO(PBUFF, " the main source text");
	if (pos) {
		#ifdef GLOSS_EXTENSION_SOURCE_FILE_PROBLEMS_CALLBACK
		GLOSS_EXTENSION_SOURCE_FILE_PROBLEMS_CALLBACK(PBUFF, pos);
		#endif
	}
	WRITE_TO(PBUFF, ":");
	ProblemBuffer__output_problem_buffer(0);
	ProblemBuffer__clear();

}
#line 92 "services/problems-module/Chapter 2/Problems, Level 2.w"
;
				break;
			}
	for (i=0; i<NO_HEADING_LEVELS; i++) last_problem_headings[i] = problem_headings[i];
}

#line 147 "services/problems-module/Chapter 2/Problems, Level 2.w"
problem_quotation problem_quotations[10];

#line 156 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__problem_quote(int t, void *v, void (*f)(text_stream *, void *)) {
	if ((t<0) || (t > 10)) internal_error("problem quotation number out of range");
	problem_quotations[t].structure_quoted = v;
	problem_quotations[t].expander = f;
	problem_quotations[t].quotation_type = '?';
	problem_quotations[t].wording_based = FALSE;
	problem_quotations[t].text_quoted = EMPTY_WORDING;
	problem_quotations[t].file = NULL;
	problem_quotations[t].line = 0;
}

#line 167 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__problem_quote_tinted(int t, void *v, void (*f)(text_stream *, void *), char type) {
	if ((t<0) || (t > 10)) internal_error("problem quotation number out of range");
	problem_quotations[t].structure_quoted = v;
	problem_quotations[t].expander = f;
	problem_quotations[t].quotation_type = type;
	problem_quotations[t].wording_based = FALSE;
	problem_quotations[t].text_quoted = EMPTY_WORDING;
	problem_quotations[t].file = NULL;
	problem_quotations[t].line = 0;
}

#line 178 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__problem_quote_textual(int t, char type, wording W) {
	if ((t<0) || (t > 10)) internal_error("problem quotation number out of range");
	problem_quotations[t].structure_quoted = NULL;
	problem_quotations[t].quotation_type = type;
	problem_quotations[t].wording_based = TRUE;
	problem_quotations[t].text_quoted = W;
	problem_quotations[t].file = NULL;
	problem_quotations[t].line = 0;
}

#line 188 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__problem_quote_file(int t, text_stream *file, int line) {
	if ((t<0) || (t > 10)) internal_error("problem quotation number out of range");
	problem_quotations[t].structure_quoted = NULL;
	problem_quotations[t].quotation_type = 'F';
	problem_quotations[t].wording_based = FALSE;
	problem_quotations[t].text_quoted = EMPTY_WORDING;
	problem_quotations[t].file = Str__duplicate(file);
	problem_quotations[t].line = line;
}

#line 202 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__quote_source(int t, parse_node *p) {
	if (p == NULL) Problems__problem_quote_textual(t, 'S', EMPTY_WORDING);
	else Problems__quote_wording_as_source(t, Node__get_text(p));
}
void Problems__quote_source_eliding_begin(int t, parse_node *p) {
	if (p == NULL) Problems__problem_quote_textual(t, 'S', EMPTY_WORDING);
	else Problems__problem_quote_textual(t, 'S', Node__get_text(p));
}
void Problems__quote_wording(int t, wording W) {
	Problems__problem_quote_textual(t, 'W', W);
}
void Problems__quote_wording_tinted_green(int t, wording W) {
	Problems__problem_quote_textual(t, 'g', W);
}
void Problems__quote_wording_tinted_red(int t, wording W) {
	Problems__problem_quote_textual(t, 'r', W);
}
void Problems__quote_wording_as_source(int t, wording W) {
	Problems__problem_quote_textual(t, 'S', W);
}
void Problems__quote_text(int t, char *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_text);
}
void Problems__expand_text(OUTPUT_STREAM, void *p) {
	WRITE("%s", (char *) p);
}
void Problems__quote_wide_text(int t, inchar32_t *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_wide_text);
}
void Problems__expand_wide_text(OUTPUT_STREAM, void *p) {
	WRITE("%w", (inchar32_t *) p);
}
void Problems__quote_nonterminal(int t, nonterminal *nt) {
	Problems__problem_quote(t, (void *) nt, Problems__expand_nonterminal);
}
void Problems__expand_nonterminal(OUTPUT_STREAM, void *p) {
	nonterminal *nt = (nonterminal *) p;
	if (nt == NULL) { WRITE("(no nonterminal)"); return; }
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "%w", Vocabulary__get_exemplar(nt->nonterminal_id, FALSE));
	LOOP_THROUGH_TEXT(pos, name) {
		inchar32_t c = Str__get(pos);
		if ((c == '<') || (c == '>')) c = '\'';
		PUT(c);
	}
	DISCARD_TEXT(name);
}
void Problems__quote_stream(int t, text_stream *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_stream);
}
void Problems__quote_stream_tinted_green(int t, text_stream *p) {
	Problems__problem_quote_tinted(t, (void *) p, Problems__expand_stream, 'g');
}
void Problems__quote_stream_tinted_red(int t, text_stream *p) {
	Problems__problem_quote_tinted(t, (void *) p, Problems__expand_stream, 'r');
}
void Problems__expand_stream(OUTPUT_STREAM, void *p) {
	WRITE("%S", (text_stream *) p);
}
void Problems__quote_wa(int t, word_assemblage *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_wa);
}
void Problems__expand_wa(OUTPUT_STREAM, void *p) {
	WRITE("%A", (word_assemblage *) p);
}

#line 268 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__expand_text_within_reason(OUTPUT_STREAM, wording W) {
	W = Wordings__truncate(W, QUOTATION_TOLERANCE_LIMIT);
	WRITE("%<W", W);
}

#line 273 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__quote_number(int t, int *p) {
	Problems__problem_quote(t, (void *) p, Problems__expand_number);
}
void Problems__expand_number(OUTPUT_STREAM, void *p) {
	WRITE("%d", *((int *) p));
}

#line 292 "services/problems-module/Chapter 2/Problems, Level 2.w"
int this_is_a_subsequent_use_of_problem; 
int scanning_problem_for = ANY_USE_OF_PROBLEM;

#line 303 "services/problems-module/Chapter 2/Problems, Level 2.w"
char *explanations[PATIENCE_EXHAUSTION_POINT];
int no_explanations = 0;

#line 306 "services/problems-module/Chapter 2/Problems, Level 2.w"
int Problems__explained_before(char *explanation) {
	if (no_explanations == PATIENCE_EXHAUSTION_POINT) return TRUE;
	for (int i=0; i<no_explanations; i++)
		if (explanation == explanations[i]) return TRUE;
	explanations[no_explanations++] = explanation;
	return FALSE;
}

#line 319 "services/problems-module/Chapter 2/Problems, Level 2.w"
int Problems__warnings_occurred(void) {
	return (warning_count > 0)?TRUE:FALSE;
}

#line 334 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__issue_problem_begin(parse_node_tree *T, char *message) {
	Problems__issue_advisory_begin(T, message, TRUE);
}
void Problems__issue_warning_begin(parse_node_tree *T, char *message) {
	Problems__issue_advisory_begin(T, message, FALSE);
}
void Problems__issue_advisory_begin(parse_node_tree *T, char *message, int problematic) {
	currently_issuing_a_warning = (problematic)?FALSE:TRUE;
	ProblemBuffer__clear();
	if (strcmp(message, "*") == 0) {
		WRITE_TO(PBUFF, ">++>");
		this_is_a_subsequent_use_of_problem = FALSE;
	} else if (strcmp(message, "****") == 0) {
		WRITE_TO(PBUFF, ">++++>");
		this_is_a_subsequent_use_of_problem = FALSE;
	} else if (strcmp(message, "***") == 0) {
		WRITE_TO(PBUFF, ">+++>");
		this_is_a_subsequent_use_of_problem = FALSE;
	} else if (strcmp(message, "**") == 0) {
		this_is_a_subsequent_use_of_problem = FALSE;
	} else {
		Problems__show_problem_location(T);
		if (problematic) problem_count++; else warning_count++;
		WRITE_TO(PBUFF, ">--> ");
		this_is_a_subsequent_use_of_problem =
			Problems__explained_before(message);
	}
	scanning_problem_for = ANY_USE_OF_PROBLEM;
}

#line 364 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__issue_problem_end(void) {
	#ifdef ENDING_MESSAGE_PROBLEMS_CALLBACK
	ENDING_MESSAGE_PROBLEMS_CALLBACK();
	#endif
	ProblemBuffer__output_problem_buffer(1);
	Problems__problem_documentation_links(problems_file);
	if (crash_on_all_problems) ProblemSigils__force_crash();
	currently_issuing_a_warning = FALSE;
}
void Problems__issue_warning_end(void) {
	Problems__issue_problem_end();
}

#line 380 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__problem_documentation_links(OUTPUT_STREAM) {
	if (Str__len(sigil_of_latest_unlinked_problem) == 0) return;
	#ifdef DOCUMENTATION_REFERENCE_PROBLEMS_CALLBACK
	DOCUMENTATION_REFERENCE_PROBLEMS_CALLBACK(OUT, sigil_of_latest_unlinked_problem);
	#endif
	Str__clear(sigil_of_latest_unlinked_problem);
}

#line 388 "services/problems-module/Chapter 2/Problems, Level 2.w"
text_stream *Problems__latest_sigil(void) {
	return sigil_of_latest_problem;
}

#line 395 "services/problems-module/Chapter 2/Problems, Level 2.w"
wording appended_source = EMPTY_WORDING;
void Problems__append_source(wording W) {
	appended_source = W;
}
void Problems__transcribe_appended_source(void) {
	if (Wordings__nonempty(appended_source))
		ProblemBuffer__copy_source_reference(appended_source);
}

#line 411 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__issue_problem_segment(char *message) {
	for (int i=0; message[i]; i++) {
		if (message[i] == '%') {
			switch (message[i+1]) {
				case 'A': scanning_problem_for = ANY_USE_OF_PROBLEM; i++; continue;
				case 'L': scanning_problem_for = FIRST_USE_OF_PROBLEM; i++; continue;
				case 'S': scanning_problem_for = SUBSEQUENT_USE_OF_PROBLEM; i++; continue;
			}
		}
		if ((scanning_problem_for == SUBSEQUENT_USE_OF_PROBLEM) &&
			(this_is_a_subsequent_use_of_problem == FALSE)) continue;
		if ((scanning_problem_for == FIRST_USE_OF_PROBLEM) &&
			(this_is_a_subsequent_use_of_problem == TRUE)) continue;
		
{
#line 439 "services/problems-module/Chapter 2/Problems, Level 2.w"
	if (message[i] == '%') {
		switch (message[i+1]) {
			case 'P': PUT_TO(PBUFF, FORCE_NEW_PARA_CHAR); i++; continue;
			case '%': PUT_TO(PBUFF, '%'); i++; continue;
		}
		if (Characters__isdigit((inchar32_t) message[i+1])) {
			int t = ((int) (message[i+1]))-((int) '0'); i++;
			if ((t>=1) && (t<=9)) {
				if (problem_quotations[t].quotation_type == 'F')
					
{
#line 462 "services/problems-module/Chapter 2/Problems, Level 2.w"
	ProblemBuffer__copy_file_reference(problem_quotations[t].file, problem_quotations[t].line);

}
#line 448 "services/problems-module/Chapter 2/Problems, Level 2.w"

				else if (problem_quotations[t].wording_based)
					
{
#line 468 "services/problems-module/Chapter 2/Problems, Level 2.w"
	switch(problem_quotations[t].quotation_type) {
		
		case 'S': ProblemBuffer__copy_source_reference(
				problem_quotations[t].text_quoted);
			break;
		case 'W': ProblemBuffer__copy_text(
				problem_quotations[t].text_quoted);
			break;

		
		case 'r': 
{
#line 488 "services/problems-module/Chapter 2/Problems, Level 2.w"
	TEMPORARY_TEXT(OUT)
	HTML__begin_span(OUT, TL_IS_5010);
	WRITE("%W", problem_quotations[t].text_quoted);
	HTML__end_span(OUT);
	
{
#line 521 "services/problems-module/Chapter 2/Problems, Level 2.w"
	LOOP_THROUGH_TEXT(pos, OUT) {
		inchar32_t c = Str__get(pos);
		if (c == '<') c = PROTECTED_LT_CHAR;
		if (c == '>') c = PROTECTED_GT_CHAR;
		if (c == '"') c = PROTECTED_QUOT_CHAR;
		PUT_TO(PBUFF, c);
	}

}
#line 492 "services/problems-module/Chapter 2/Problems, Level 2.w"
;
	DISCARD_TEXT(OUT)

}
#line 478 "services/problems-module/Chapter 2/Problems, Level 2.w"
;
			break;
		case 'g': 
{
#line 498 "services/problems-module/Chapter 2/Problems, Level 2.w"
	TEMPORARY_TEXT(OUT)
	HTML__begin_span(OUT, TL_IS_5011);
	WRITE("%W", problem_quotations[t].text_quoted);
	HTML__end_span(OUT);
	
{
#line 521 "services/problems-module/Chapter 2/Problems, Level 2.w"
	LOOP_THROUGH_TEXT(pos, OUT) {
		inchar32_t c = Str__get(pos);
		if (c == '<') c = PROTECTED_LT_CHAR;
		if (c == '>') c = PROTECTED_GT_CHAR;
		if (c == '"') c = PROTECTED_QUOT_CHAR;
		PUT_TO(PBUFF, c);
	}

}
#line 502 "services/problems-module/Chapter 2/Problems, Level 2.w"
;
	DISCARD_TEXT(OUT)

}
#line 480 "services/problems-module/Chapter 2/Problems, Level 2.w"
;
			break;
		default: internal_error("unknown error token type");
	}

}
#line 450 "services/problems-module/Chapter 2/Problems, Level 2.w"

				else
					
{
#line 509 "services/problems-module/Chapter 2/Problems, Level 2.w"
	Problems__append_source(EMPTY_WORDING);
	TEMPORARY_TEXT(OUT)
	if (problem_quotations[t].quotation_type == 'r') HTML__begin_span(OUT, TL_IS_5012);
	if (problem_quotations[t].quotation_type == 'g') HTML__begin_span(OUT, TL_IS_5013);
	(problem_quotations[t].expander)(OUT, problem_quotations[t].structure_quoted);
	if (problem_quotations[t].quotation_type == 'r') HTML__end_span(OUT);
	if (problem_quotations[t].quotation_type == 'g') HTML__end_span(OUT);
	
{
#line 521 "services/problems-module/Chapter 2/Problems, Level 2.w"
	LOOP_THROUGH_TEXT(pos, OUT) {
		inchar32_t c = Str__get(pos);
		if (c == '<') c = PROTECTED_LT_CHAR;
		if (c == '>') c = PROTECTED_GT_CHAR;
		if (c == '"') c = PROTECTED_QUOT_CHAR;
		PUT_TO(PBUFF, c);
	}

}
#line 516 "services/problems-module/Chapter 2/Problems, Level 2.w"
;
	DISCARD_TEXT(OUT)
	Problems__transcribe_appended_source();

}
#line 452 "services/problems-module/Chapter 2/Problems, Level 2.w"

			}
			continue;
		}
	}
	PUT_TO(PBUFF, (inchar32_t) message[i]);

}
#line 424 "services/problems-module/Chapter 2/Problems, Level 2.w"
;
	}
}
void Problems__issue_warning_segment(char *message) {
	Problems__issue_problem_segment(message);
}

#line 532 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__issue_problem_segment_from_stream(text_stream *message) {
	WRITE_TO(PBUFF, "%S", message);
}

#line 539 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__fatal(char *message) {
	WRITE_TO(STDERR, message);
	WRITE_TO(STDERR, "\n");
	STREAM_FLUSH(STDERR);
	if (crash_on_all_problems) ProblemSigils__force_crash();
	ProblemSigils__exit(2);
}

#line 547 "services/problems-module/Chapter 2/Problems, Level 2.w"
void Problems__fatal_on_file(char *message, filename *F) {
	WRITE_TO(STDERR, message);
	WRITE_TO(STDERR, "\nOffending filename: <%f>\n", F);
	STREAM_FLUSH(STDERR);
	if (crash_on_all_problems) ProblemSigils__force_crash();
	ProblemSigils__exit(2);
}

#line 11 "services/problems-module/Chapter 2/Problems, Level 3.w"
int internal_error_thrown = FALSE;
int StandardProblems__internal_errors_have_occurred(void) {
	return internal_error_thrown;
}

#line 42 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__internal_error_end(void) {
	Problems__issue_problem_end();
	ProblemBuffer__write_reports(TRUE);
	if (debugger_mode) ProblemSigils__force_crash();
	ProblemSigils__exit(1);
}

#line 57 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__internal_error_fn(void *T, char *p,
	char *filename, int linenum) {
	internal_error_thrown = TRUE;
	if (current_sentence == NULL) {
		StandardProblems__internal_error_tu_fn(T, p, filename, linenum);
		return;
	}
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, p);
	Problems__quote_text(3, filename);
	Problems__quote_number(4, &linenum);
	Problems__issue_problem_begin(T, p);
	Problems__issue_problem_segment(
		"An internal error has occurred: %2. The current sentence is %1; the "
		"error was detected at line %4 of \"%3\". This should never happen, "
		"and I am now halting in abject failure.");
	StandardProblems__internal_error_end();
}

#line 80 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__internal_error_tu_fn(void *T, char *p,
	char *filename, int linenum) {
	internal_error_thrown = TRUE;
	Problems__quote_text(1, p);
	Problems__quote_text(2, filename);
	Problems__quote_number(3, &linenum);
	Problems__issue_problem_begin(T, p);
	Problems__issue_problem_segment(
		"An internal error has occurred: %1. The error was detected at "
		"line %3 of \"%2\". This should never happen, and I am now halting "
		"in abject failure.");
	StandardProblems__internal_error_end();
}

#line 94 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__internal_error_tu_fn_S(void *T, text_stream *p,
	char *filename, int linenum) {
	internal_error_thrown = TRUE;
	Problems__quote_stream(1, p);
	Problems__quote_text(2, filename);
	Problems__quote_number(3, &linenum);
	Problems__issue_problem_begin(T, "");
	Problems__issue_problem_segment(
		"An internal error has occurred: %1. The error was detected at "
		"line %3 of \"%2\". This should never happen, and I am now halting "
		"in abject failure.");
	StandardProblems__internal_error_end();
}

#line 116 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__nodal_error_fn(parse_node_tree *T, parse_node *pn, char *p,
	char *filename, int linenum) {
	LOG("Internal nodal error at:\n");
	LOG("$T\n", pn);
	StandardProblems__internal_error_fn(T, p, filename, linenum);
}

#line 123 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__nodal_error_fn_S(parse_node_tree *T, parse_node *pn,
	text_stream *p, char *filename, int linenum) {
	LOG("Internal nodal error at:\n");
	LOG("$T\n", pn);
	StandardProblems__internal_error_tu_fn_S(T, p, filename, linenum);
}

#line 133 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__nodal_check(parse_node_tree *T, parse_node *pn,
	node_type_t node_type_required, char *filename, int linenum) {
	if (pn == NULL) {
		TEMPORARY_TEXT(internal_message)
		WRITE_TO(internal_message, "NULL node found where type %S expected",
			NodeType__get_name(node_type_required));
		StandardProblems__internal_error_tu_fn_S(T, internal_message, filename, linenum);
		DISCARD_TEXT(internal_message)
	} else if (Node__get_type(pn) != node_type_required) {
		TEMPORARY_TEXT(internal_message)
		WRITE_TO(internal_message, "Node of type %S found where type %S expected",
			NodeType__get_name(Node__get_type(pn)),
			NodeType__get_name(node_type_required));
		StandardProblems__nodal_error_fn_S(T, pn, internal_message, filename, linenum);
		DISCARD_TEXT(internal_message)
	}
}

#line 156 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__internal_error_on_node_type_fn(parse_node_tree *T,
	parse_node *pn, char *filename, int linenum) {
	TEMPORARY_TEXT(internal_message)
	if (pn == NULL)
		StandardProblems__internal_error_tu_fn(T, "Unexpected NULL node found",
			filename, linenum);
	WRITE_TO(internal_message, "Unexpectedly found node of type %S",
		NodeType__get_name(Node__get_type(pn)));
	StandardProblems__nodal_error_fn_S(T, pn, internal_message, filename, linenum);
	DISCARD_TEXT(internal_message)
}

#line 173 "services/problems-module/Chapter 2/Problems, Level 3.w"
parse_node *latest_s_subtree = NULL;
void StandardProblems__s_subtree_error_set_position(parse_node_tree *T, parse_node *p) {
	latest_s_subtree = p;
}
void StandardProblems__s_subtree_error(parse_node_tree *T, char *mess) {
	TEMPORARY_TEXT(internal_message)
	WRITE_TO(internal_message, "S-subtree error: %s", mess);
	LOG("%S", internal_message);
	if (latest_s_subtree) LOG("Applied to the subtree:\n$T", latest_s_subtree);
	StandardProblems__internal_error_tu_fn_S(T, internal_message, __FILE__, __LINE__);
	DISCARD_TEXT(internal_message)
}

#line 190 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__handmade_problem(parse_node_tree *T, SIGIL_ARGUMENTS) {
	ACT_ON_SIGIL
	Problems__issue_problem_begin(T, "");
}
void StandardProblems__handmade_warning(parse_node_tree *T, SIGIL_ARGUMENTS) {
	ACT_ON_SIGIL
	Problems__issue_warning_begin(T, "");
}

#line 204 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__limit_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *what_has_run_out, int how_many) {
	ACT_ON_SIGIL
	Problems__quote_text(1, what_has_run_out);
	Problems__quote_number(2, &how_many);
	Problems__issue_problem_begin(T, "");
	Problems__issue_problem_segment(
		"I have run out of memory for %1 - there's room for %2, but no more. "
		"This is a 'hard limit', hard in the sense of deadlines, or luck: "
		"there is no getting around it. You will need to rewrite your source "
		"text so that it needs fewer %1.");
	Problems__issue_problem_end();
	ProblemBuffer__write_reports(FALSE);
	ProblemSigils__exit(1);
}

#line 220 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__memory_allocation_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *what_has_run_out) {
	ACT_ON_SIGIL
	Problems__quote_text(1, what_has_run_out);
	Problems__issue_problem_begin(T, "");
	Problems__issue_problem_segment(
		"I am unable to persuade this computer to let me have memory in "
		"which to store the %1. This rarely happens on a modern desktop or laptop, "
		"but might occur on a small handheld device - if so, it may be a "
		"symptom that the device isn't powerful enough to run me. (See how "
		"I pass the blame?)");
	Problems__issue_problem_end();
	ProblemBuffer__write_reports(FALSE);
	ProblemSigils__exit(1);
}

#line 241 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__lexical_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *message, inchar32_t *concerning, char *exp) {
	ACT_ON_SIGIL
	char *lexical_explanation =
		"This is a low-level problem happening when I am still reading in the "
		"source. Such problems sometimes arise because I have been told to "
		"read a source file which is not text at all.";
	if (exp != NULL) lexical_explanation = exp;
	Problems__quote_text(1, message);
	if (concerning) Problems__quote_wide_text(2, concerning);
	else if (current_sentence) Problems__quote_source(2, current_sentence);
	else Problems__quote_text(2, "<text generated internally>");
	Problems__quote_text(3, lexical_explanation);
	Problems__issue_problem_begin(T, lexical_explanation);
	Problems__issue_problem_segment("%1: %2.%L %3");
	Problems__issue_problem_end();
}

#line 259 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__lexical_problem_S(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *message, text_stream *concerning, char *exp) {
	ACT_ON_SIGIL
	char *lexical_explanation =
		"This is a low-level problem happening when I am still reading in the "
		"source. Such problems sometimes arise because I have been told to "
		"read a source file which is not text at all.";
	if (exp != NULL) lexical_explanation = exp;
	Problems__quote_text(1, message);
	if (concerning) Problems__quote_stream(2, concerning);
	else if (current_sentence) Problems__quote_source(2, current_sentence);
	else Problems__quote_text(2, "<text generated internally>");
	Problems__quote_text(3, lexical_explanation);
	Problems__issue_problem_begin(T, lexical_explanation);
	Problems__issue_problem_segment("%1: %2.%L %3");
	Problems__issue_problem_end();
}

#line 281 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__unlocated_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *message) {
	ACT_ON_SIGIL
	do_not_locate_problems = TRUE;
	Problems__issue_problem_begin(T, message);
	Problems__issue_problem_segment(message);
	Problems__issue_problem_end();
	do_not_locate_problems = FALSE;
}

#line 291 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__unlocated_problem_on_file(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *message, filename *F) {
	ACT_ON_SIGIL
	do_not_locate_problems = TRUE;
	TEMPORARY_TEXT(fn)
	WRITE_TO(fn, "%f", F);
	Problems__quote_stream(1, fn);
	Problems__issue_problem_begin(T, message);
	Problems__issue_problem_segment(message);
	Problems__issue_problem_end();
	DISCARD_TEXT(fn)
	do_not_locate_problems = FALSE;
}

#line 312 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__sentence_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__issue_problem_begin(T, explanation);
	Problems__issue_problem_segment("You wrote %1: %Sagain, %2.%Lbut %2, %3");
	Problems__issue_problem_end();
}

#line 326 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__sentence_problem_with_note(parse_node_tree *T, SIGIL_ARGUMENTS,
		char *message, char *explanation, char *note) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__quote_text(4, note);
	Problems__issue_problem_begin(T, explanation);
	Problems__issue_problem_segment("You wrote %1: %Sagain, %2.%Lbut %2, %3 %P%4");
	Problems__issue_problem_end();
}

#line 342 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__sentence_in_detail_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
		wording W, char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_source(1, current_sentence);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__quote_wording(4, W);
	Problems__issue_problem_begin(T, explanation);
	Problems__issue_problem_segment(
		"You wrote %1, and in particular '%4': %Sagain, %2.%Lbut %2, %3");
	Problems__issue_problem_end();
}

#line 359 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__negative_sentence_problem(parse_node_tree *T, SIGIL_ARGUMENTS) {
	StandardProblems__sentence_problem(T, PASS_SIGIL,
		"assertions about the initial state of play must be positive, not negative",
		"so 'The cat is an animal' is fine but not 'The cat is not a container'. "
		"I have only very feeble powers of deduction - sometimes the implications "
		"of a negative statement are obvious to a human reader, but not to me.");
}

#line 373 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__definition_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	parse_node *q, char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_source(1, q);
	Problems__quote_text(2, message);
	Problems__quote_text(3, explanation);
	Problems__issue_problem_begin(T, explanation);
	Problems__issue_problem_segment(
		"You gave as a definition %1: %Sagain, %2.%Lbut %2, %3");
	Problems__issue_problem_end();
}

#line 385 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__adjective_problem(parse_node_tree *T, SIGIL_ARGUMENTS,
	wording IX, wording D, char *message, char *explanation) {
	ACT_ON_SIGIL
	Problems__quote_wording(1, IX);
	Problems__quote_wording(2, D);
	Problems__quote_text(3, message);
	Problems__quote_text(4, explanation);
	Problems__quote_source(5, current_sentence);
	Problems__issue_problem_begin(T, explanation);
	Problems__issue_problem_segment(
		"In %5 you defined an adjective by '%1' intending that "
		"it would apply to '%2': %Sagain, %3.%Lbut %3, %4");
	Problems__issue_problem_end();
}

#line 405 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__start_problems_report(filename *F) {
	if (F) {
		#ifdef START_PROBLEM_FILE_PROBLEMS_CALLBACK
		START_PROBLEM_FILE_PROBLEMS_CALLBACK(F, problems_file);
		#endif
		problems_file_active = TRUE;
	} else {
		problems_file_active = FALSE;
	}
}

#line 416 "services/problems-module/Chapter 2/Problems, Level 3.w"
void StandardProblems__issue_problems_banner(OUTPUT_STREAM, char *verdict) {
	HTML__comment(OUT, TL_IS_5014);
	HTML_OPEN_WITH("table", "cellspacing=\"3\" border=\"0\" width=\"100%%\"");
	HTML_OPEN_WITH("tr", "id=\"surround0\"");
	HTML_OPEN_WITH("td", "style=\"width:100%%\"");
	HTML__comment(OUT, TL_IS_5015);
	text_stream *styling = TL_IS_5016;
	if (CStrings__eq(verdict, "Succeeded")) styling = TL_IS_5017;
	HTML_OPEN_WITH("div", "class=\"headingpanellayout headingpanel%S\"", styling);
	HTML_OPEN_WITH("div", "class=\"headingtext\"");
	HTML__begin_span(OUT, TL_IS_5018);
	WRITE("Report on Translation: %s", verdict);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_OPEN_WITH("div", "class=\"headingrubric\"");
	HTML__begin_span(OUT, TL_IS_5019);
	WRITE("Produced by %B", FALSE, TRUE);
	HTML__end_span(OUT);
	HTML_CLOSE("div");
	HTML_CLOSE("div");
	HTML__comment(OUT, TL_IS_5020);
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML_CLOSE("table");
	HTML__comment(OUT, TL_IS_5021);
}
