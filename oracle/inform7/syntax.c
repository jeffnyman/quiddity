/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 502 "services/syntax-module/Chapter 3/Sentences.w"
nonterminal *if_start_of_source_text_NTM = NULL;

#line 556 "services/syntax-module/Chapter 3/Sentences.w"
nonterminal *list_or_division_NTM = NULL;

#line 176 "services/syntax-module/Chapter 2/Syntax Trees.w"
parse_node *current_sentence = NULL;

#line 15 "services/syntax-module/Chapter 1/Syntax Module.w"
void SyntaxModule__start(void) {
	NodeType__make_parentage_allowed_table();
	NodeType__metadata_setup();
	Annotations__make_annotation_allowed_table();
	Writers__register_writer('P', Node__write_node);  
	Writers__register_logger('m', Node__log_tree);    
	Writers__register_logger_I('N', NodeType__log);   
	Writers__register_logger('P', Node__log_node);    
	Writers__register_logger('T', Node__log_subtree); 
	Annotations__begin();
}

#line 27 "services/syntax-module/Chapter 1/Syntax Module.w"
void SyntaxModule__end(void) {
}

#line 38 "services/syntax-module/Chapter 2/Syntax Trees.w"
parse_node_tree *SyntaxTree__new(void) {
	parse_node_tree *T = CREATE(parse_node_tree);
	T->root_node = Node__new(ROOT_NT);
	T->bud_parent_sp = 0;
	T->last_sentence = NULL;
	T->allow_last_sentence_cacheing = FALSE;
	T->trace_sentences = FALSE;
	T->contains_dialogue = FALSE;
	SyntaxTree__push_bud(T, T->root_node);
	#ifdef NEW_HEADING_TREE_SYNTAX_CALLBACK
	T->headings = NEW_HEADING_TREE_SYNTAX_CALLBACK(T);
	#endif
	return T;
}

#line 57 "services/syntax-module/Chapter 2/Syntax Trees.w"
int SyntaxTree__push_bud(parse_node_tree *T, parse_node *to) {
	int l = T->bud_parent_sp;
	if (T->bud_parent_sp >= MAX_BUD_STACK_SIZE) internal_error("bud stack overflow");
	T->bud_parent_stack[T->bud_parent_sp++] = to;
	return l;
}

#line 64 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__pop_bud(parse_node_tree *T, int l) {
	T->bud_parent_sp = l;
}

#line 71 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__graft_sentence(parse_node_tree *T, parse_node *new) {
	if (T->bud_parent_sp == 0) internal_error("no attachment point");
	if (Node__get_type(new) == HEADING_NT) 
{
#line 86 "services/syntax-module/Chapter 2/Syntax Trees.w"
	int heading_level = Annotations__read_int(new, heading_level_ANNOT);
	if (heading_level > 0)
		for (int i = T->bud_parent_sp-1; i>=0; i--) {
			parse_node *P = T->bud_parent_stack[i];
			if ((Node__get_type(P) == HEADING_NT) &&
				(Annotations__read_int(P, heading_level_ANNOT) >= heading_level))
				T->bud_parent_sp = i;
		}

}
#line 73 "services/syntax-module/Chapter 2/Syntax Trees.w"
;
	parse_node *sentence_attachment_point = T->bud_parent_stack[T->bud_parent_sp-1];
	SyntaxTree__graft(T, new, sentence_attachment_point);
	if (Node__get_type(new) == HEADING_NT) SyntaxTree__push_bud(T, new);
}

#line 105 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__enable_last_sentence_cache(parse_node_tree *T) {
	T->last_sentence = NULL; 
	T->allow_last_sentence_cacheing = TRUE;
}

#line 110 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__disable_last_sentence_cache(parse_node_tree *T) {
	T->allow_last_sentence_cacheing = FALSE;
}

#line 123 "services/syntax-module/Chapter 2/Syntax Trees.w"
parse_node *SyntaxTree__graft(parse_node_tree *T, parse_node *scion, parse_node *rootstock) {
	parse_node *elder = NULL;
	if (scion == NULL) internal_error("scion is null");
	if (rootstock == NULL) internal_error("rootstock is null");
	
	if (rootstock->down == NULL) { rootstock->down = scion; return NULL; }
	
	if ((rootstock == T->root_node) && (T->allow_last_sentence_cacheing)) {
		if (T->last_sentence) {
			elder = T->last_sentence;
			elder->next = scion;
			T->last_sentence = scion;
			return elder;
		}
		
		T->last_sentence = scion;
	}
	
	for (elder = rootstock->down; elder->next; elder = elder->next) ;
	
	elder->next = scion; return elder;
}

#line 149 "services/syntax-module/Chapter 2/Syntax Trees.w"
parse_node *SyntaxTree__graft_alternative(parse_node *scion, parse_node *rootstock) {
	if (scion == NULL) internal_error("scion is null");
	if (rootstock == NULL) internal_error("rootstock is null");
	
	if (rootstock->down == NULL) { rootstock->down = scion; return NULL; }
	
	parse_node *elder = NULL;
	for (elder = rootstock->down; elder->next_alternative; elder = elder->next_alternative) ;
	
	elder->next_alternative = scion; return elder;
}

#line 191 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__traverse(parse_node_tree *T, void (*visitor)(parse_node *)) {
	SyntaxTree__traverse_from(T->root_node, visitor);
}
void SyntaxTree__traverse_from(parse_node *pn, void (*visitor)(parse_node *)) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(pn);
		}
		if (NodeType__is_top_level(pn->node_type)) SyntaxTree__traverse_from(pn->down, visitor);
	}
	current_sentence = SCS;
}
void SyntaxTree__traverse_run(parse_node *pn, void (*visitor)(parse_node *), node_type_t X) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (Node__get_type(pn) != X) break;
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(pn);
		}
		if (NodeType__is_top_level(pn->node_type)) SyntaxTree__traverse_from(pn->down, visitor);
	}
	current_sentence = SCS;
}

#line 222 "services/syntax-module/Chapter 2/Syntax Trees.w"
int SyntaxTree__visitable(node_type_t t) {
	if (NodeType__has_flag(t, DONT_VISIT_NFLAG)) return FALSE;
	return TRUE;
}

#line 231 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__traverse_text(parse_node_tree *T, text_stream *OUT,
	void (*visitor)(text_stream *, parse_node *)) {
	SyntaxTree__traverse_text_from(OUT, T->root_node, visitor);
}
void SyntaxTree__traverse_text_from(text_stream *OUT, parse_node *pn,
	void (*visitor)(text_stream *, parse_node *)) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(OUT, pn);
		}
		if (NodeType__is_top_level(pn->node_type))
			SyntaxTree__traverse_text_from(OUT, pn->down, visitor);
	}
	current_sentence = SCS;
}

#line 253 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__traverse_intp(parse_node_tree *T,
	void (*visitor)(parse_node *, int *), int *X) {
	SyntaxTree__traverse_intp_from(T->root_node, visitor, X);
}
void SyntaxTree__traverse_intp_from(parse_node *pn,
	void (*visitor)(parse_node *, int *), int *X) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(pn, X);
		}
		if (NodeType__is_top_level(pn->node_type))
			SyntaxTree__traverse_intp_from(pn->down, visitor, X);
	}
	current_sentence = SCS;
}

#line 275 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__traverse_intp_intp(parse_node_tree *T,
	void (*visitor)(parse_node *, int *, int *), int *X, int *Y) {
	SyntaxTree__traverse_intp_intp_from(T->root_node, visitor, X, Y);
}
void SyntaxTree__traverse_intp_intp_from(parse_node *pn,
	void (*visitor)(parse_node *, int *, int *), int *X, int *Y) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(pn, X, Y);
		}
		if (NodeType__is_top_level(pn->node_type))
			SyntaxTree__traverse_intp_intp_from(pn->down, visitor, X, Y);
	}
	current_sentence = SCS;
}

#line 296 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__traverse_nodep(parse_node_tree *T,
	void (*visitor)(parse_node *, parse_node **), parse_node **X) {
	SyntaxTree__traverse_nodep_from(T->root_node, visitor, X);
}
void SyntaxTree__traverse_nodep_from(parse_node *pn,
	void (*visitor)(parse_node *, parse_node **), parse_node **X) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(pn, X);
		}
		if (NodeType__is_top_level(pn->node_type))
			SyntaxTree__traverse_nodep_from(pn->down, visitor, X);
	}
	current_sentence = SCS;
}

#line 320 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__traverse_headingwise(parse_node_tree *T,
	void (*visitor)(parse_node_tree *, parse_node *, parse_node *, int *), int *N) {
	SyntaxTree__traverse_headingwise_from(T, T->root_node, visitor, NULL, N);
}
void SyntaxTree__traverse_headingwise_from(parse_node_tree *T, parse_node *pn,
	void (*visitor)(parse_node_tree *, parse_node *, parse_node *, int *),
	parse_node *last_h0, int *N) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(T, pn, last_h0, N);
		}
		if (NodeType__is_top_level(pn->node_type)) {
			parse_node *H0 = last_h0;
			if ((Node__is(pn, HEADING_NT)) &&
				(Annotations__read_int(pn, heading_level_ANNOT) == 0))
				H0 = pn;
			SyntaxTree__traverse_headingwise_from(T, pn->down, visitor, H0, N);
		}
	}
	current_sentence = SCS;
}

#line 356 "services/syntax-module/Chapter 2/Syntax Trees.w"
int SyntaxTree__traverse_to_find(parse_node_tree *T,
	int (*visitor)(parse_node *, parse_node *, parse_node **),
	parse_node **X) {
	return SyntaxTree__traverse_to_find_from(T->root_node, visitor, NULL, X);
}
int SyntaxTree__traverse_to_find_from(parse_node *pn,
	int (*visitor)(parse_node *, parse_node *, parse_node **),
	parse_node *from, parse_node **X) {
	for (; pn; pn = pn->next) {
		if (SyntaxTree__visitable(pn->node_type))
			if ((*visitor)(pn, from, X))
				return TRUE;
		if (NodeType__is_top_level(pn->node_type))
			if (SyntaxTree__traverse_to_find_from(pn->down, visitor, pn, X))
				return TRUE;
	}
	return FALSE;
}

#line 382 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__traverse_up_to_ip(parse_node_tree *T, parse_node *end,
	void (*visitor)(parse_node *, void **), void **X) {
	SyntaxTree__traverse_from_up_to_ip(end, T->root_node, visitor, X);
}
int SyntaxTree__traverse_from_up_to_ip(parse_node *end, parse_node *pn,
	void (*visitor)(parse_node *, void **), void **X) {
	parse_node *SCS = current_sentence;
	for (; pn; pn = pn->next) {
		if (pn == end) { current_sentence = SCS; return TRUE; }
		if (SyntaxTree__visitable(pn->node_type)) {
			if (NodeType__is_sentence(pn->node_type)) current_sentence = pn;
			(*visitor)(pn, X);
		}
		if (NodeType__is_top_level(pn->node_type)) {
			if (SyntaxTree__traverse_from_up_to_ip(end, pn->down, visitor, X)) {
				current_sentence = SCS; return TRUE;
			}
		}
	}
	current_sentence = SCS;
	return FALSE;
}

#line 412 "services/syntax-module/Chapter 2/Syntax Trees.w"
int pn_log_token = 0;

#line 414 "services/syntax-module/Chapter 2/Syntax Trees.w"
int SyntaxTree__new_traverse_token(void) {
	return ++pn_log_token;
}

#line 423 "services/syntax-module/Chapter 2/Syntax Trees.w"
int SyntaxTree__is_trace_set(parse_node_tree *T) {
	return T->trace_sentences;
}

#line 427 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__set_trace(parse_node_tree *T) {
	T->trace_sentences = TRUE;
}

#line 431 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__clear_trace(parse_node_tree *T) {
	T->trace_sentences = FALSE;
}

#line 435 "services/syntax-module/Chapter 2/Syntax Trees.w"
void SyntaxTree__toggle_trace(parse_node_tree *T) {
	T->trace_sentences = (T->trace_sentences)?FALSE:TRUE;
}

#line 476 "services/syntax-module/Chapter 2/Syntax Trees.w"
parse_node *SyntaxTree__add_reading(parse_node *existing, parse_node *reading, wording W) {
	if (existing == NULL) return reading;
	if (Node__is(reading, UNKNOWN_NT)) return existing;
	if (Node__is(reading, AMBIGUITY_NT)) reading = reading->down;
	if (Node__is(existing, AMBIGUITY_NT)) {
		#ifdef AMBIGUITY_JOIN_SYNTAX_CALLBACK
		for (parse_node *E = existing->down; E; E = E->next_alternative)
			if (AMBIGUITY_JOIN_SYNTAX_CALLBACK(E, reading))
				return existing;
		#endif
		parse_node *L = existing->down;
		while ((L) && (L->next_alternative)) L = L->next_alternative;
		L->next_alternative = reading;
		return existing;
	}

	#ifdef AMBIGUITY_JOIN_SYNTAX_CALLBACK
	if (AMBIGUITY_JOIN_SYNTAX_CALLBACK(existing, reading)) return existing;
	#endif

	parse_node *A = Node__new_with_words(AMBIGUITY_NT, W);
	A->down = existing;
	A->down->next_alternative = reading;
	return A;
}

#line 28 "services/syntax-module/Chapter 2/Node Types.w"
int NodeType__is_enumerated(node_type_t t) {
	if ((t >= ENUMERATED_NT_BASE) &&
		(t < ENUMERATED_NT_BASE+NO_DEFINED_NT_VALUES)) return TRUE;
	return FALSE;
}

#line 62 "services/syntax-module/Chapter 2/Node Types.w"
int parentage_allowed[NO_DEFINED_NCAT_VALUES][NO_DEFINED_NCAT_VALUES];

#line 64 "services/syntax-module/Chapter 2/Node Types.w"
void NodeType__make_parentage_allowed_table(void) {
	for (int i = 0; i < NO_DEFINED_NCAT_VALUES; i++)
		for (int j = 0; j < NO_DEFINED_NCAT_VALUES; j++)
			parentage_allowed[i][j] = FALSE;
	NodeType__allow_parentage_for_categories(L1_NCAT, L1_NCAT);
	#ifdef PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK
	PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK();
	#endif
	#ifdef MORE_PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK
	MORE_PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK();
	#endif
	#ifdef EVEN_MORE_PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK
	EVEN_MORE_PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK();
	#endif
}

#line 84 "services/syntax-module/Chapter 2/Node Types.w"
void NodeType__allow_parentage_for_categories(int A, int B) {
	parentage_allowed[A][B] = TRUE;
}

#line 102 "services/syntax-module/Chapter 2/Node Types.w"
int any_node_types_created = FALSE;
int node_type_created[NO_DEFINED_NT_VALUES];
node_type_metadata node_type_metadatas[NO_DEFINED_NT_VALUES];

#line 106 "services/syntax-module/Chapter 2/Node Types.w"
node_type_metadata *NodeType__get_metadata(node_type_t t) {
	if (NodeType__is_enumerated(t)) {
		if ((any_node_types_created == FALSE) ||
			(node_type_created[t - ENUMERATED_NT_BASE] == FALSE))
			return NULL;
		node_type_metadata *metadata =
			&(node_type_metadatas[t - ENUMERATED_NT_BASE]);
		if (metadata->identity != t) {
			WRITE_TO(STDERR, "unable to locate node type %08x\n", t);
			internal_error("node type metadata lookup incorrect");
		}
		return metadata;
	}
	return NULL;
}

#line 127 "services/syntax-module/Chapter 2/Node Types.w"
void NodeType__log(OUTPUT_STREAM, int it) {
	node_type_t t = (node_type_t) it;
	node_type_metadata *metadata = NodeType__get_metadata(t);
	if (metadata) WRITE("%S", metadata->node_type_name);
	else {
	#ifdef LOG_UNENUMERATED_NODE_TYPES_SYNTAX_CALLBACK
		LOG_UNENUMERATED_NODE_TYPES_SYNTAX_CALLBACK(OUT, t);
	#endif
	#ifndef LOG_UNENUMERATED_NODE_TYPES_SYNTAX_CALLBACK
		WRITE("?%08x_NT", t);
	#endif
	}
}

#line 144 "services/syntax-module/Chapter 2/Node Types.w"
void NodeType__new(node_type_t identity, text_stream *node_type_name, int min_children,
	int max_children, int category, int node_flags) {
	if (NodeType__is_enumerated(identity) == FALSE) internal_error("set bad metadata");
	node_type_metadata *ptnt =
		&(node_type_metadatas[identity - ENUMERATED_NT_BASE]);
	ptnt->identity = identity;
	ptnt->node_type_name = node_type_name;
	ptnt->min_children = min_children;
	ptnt->max_children = max_children;
	ptnt->category = category;
	ptnt->node_flags = node_flags;
	if (any_node_types_created == FALSE) {
		for (int i=0; i<NO_DEFINED_NT_VALUES; i++)
			node_type_created[i] = FALSE;
		any_node_types_created = TRUE;
	}
	node_type_created[identity - ENUMERATED_NT_BASE] = TRUE;
}

#line 166 "services/syntax-module/Chapter 2/Node Types.w"
int NodeType__category(node_type_t t) {
	node_type_metadata *metadata = NodeType__get_metadata(t);
	if (metadata) return metadata->category;
	return INVALID_NCAT;
}

#line 172 "services/syntax-module/Chapter 2/Node Types.w"
int NodeType__is_top_level(node_type_t t) {
	if (NodeType__category(t) == L1_NCAT) return TRUE;
	return FALSE;
}

#line 177 "services/syntax-module/Chapter 2/Node Types.w"
int NodeType__has_flag(node_type_t t, int f) {
	node_type_metadata *metadata = NodeType__get_metadata(t);
	if ((metadata) && ((metadata->node_flags) & f)) return TRUE;
	return FALSE;
}

#line 183 "services/syntax-module/Chapter 2/Node Types.w"
text_stream *NodeType__get_name(node_type_t t) {
	node_type_metadata *metadata = NodeType__get_metadata(t);
	if (metadata == NULL) return TL_IS_4794;
	return metadata->node_type_name;
}

#line 192 "services/syntax-module/Chapter 2/Node Types.w"
int NodeType__is_sentence(node_type_t t) {
	#ifdef IS_SENTENCE_NODE_SYNTAX_CALLBACK
	return IS_SENTENCE_NODE_SYNTAX_CALLBACK(t);
	#endif
	#ifndef IS_SENTENCE_NODE_SYNTAX_CALLBACK
	return FALSE;
	#endif
}

#line 224 "services/syntax-module/Chapter 2/Node Types.w"
void NodeType__metadata_setup(void) {
	NodeType__new(INVALID_NT, TL_IS_4795,                     0, INFTY, INVALID_NCAT, 0);

	NodeType__new(ROOT_NT, TL_IS_4796,                             0, INFTY, L1_NCAT, DONT_VISIT_NFLAG);
	NodeType__new(INCLUSION_NT, TL_IS_4797,                   0, INFTY, L1_NCAT, DONT_VISIT_NFLAG);
	NodeType__new(HEADING_NT, TL_IS_4798,                       0, INFTY, L1_NCAT, 0);
	NodeType__new(INCLUDE_NT, TL_IS_4799,                       0, 0,     L2_NCAT, 0);
	NodeType__new(BEGINHERE_NT, TL_IS_4800,                   0, 0,     L2_NCAT, 0);
	NodeType__new(ENDHERE_NT, TL_IS_4801,                       0, 0,     L2_NCAT, 0);
	NodeType__new(SENTENCE_NT, TL_IS_4802,                     0, INFTY, L2_NCAT, 0);
	NodeType__new(AMBIGUITY_NT, TL_IS_4803,                   0, INFTY, L1_NCAT, 0);
	NodeType__new(UNKNOWN_NT, TL_IS_4804,                       0, INFTY, UNKNOWN_NCAT, 0);

	NodeType__new(DIALOGUE_CUE_NT, TL_IS_4805,             0, INFTY, L2_NCAT, 0);
	NodeType__new(DIALOGUE_CHOICE_NT, TL_IS_4806,       0, INFTY, L2_NCAT, 0);
	NodeType__new(DIALOGUE_LINE_NT, TL_IS_4807,           0, INFTY, L2_NCAT, 0);
	NodeType__new(DIALOGUE_SPEAKER_NT, TL_IS_4808,     0, INFTY, L2_NCAT, 0);
	NodeType__new(DIALOGUE_SPEECH_NT, TL_IS_4809,       0, INFTY, L2_NCAT, 0);
	NodeType__new(DIALOGUE_SELECTION_NT, TL_IS_4810, 0, INFTY, L2_NCAT, 0);
	NodeType__new(DIALOGUE_CLAUSE_NT, TL_IS_4811,       0, INFTY, L2_NCAT, 0);

	#ifdef NODE_METADATA_SETUP_SYNTAX_CALLBACK
	NODE_METADATA_SETUP_SYNTAX_CALLBACK();
	#endif
	#ifdef MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK
	MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK();
	#endif
	#ifdef EVEN_MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK
	EVEN_MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK();
	#endif
}

#line 261 "services/syntax-module/Chapter 2/Node Types.w"
int NodeType__parentage_allowed(node_type_t t_parent, node_type_t t_child) {
	node_type_metadata *metadata_parent = NodeType__get_metadata(t_parent);
	if (metadata_parent == NULL) return FALSE;
	node_type_metadata *metadata_child = NodeType__get_metadata(t_child);
	if (metadata_child == NULL) return FALSE;

	int cat_child = metadata_child->category;
	int cat_parent = metadata_parent->category;

	if (parentage_allowed[cat_parent][cat_child]) return TRUE;
	if ((t_parent == HEADING_NT) && (cat_child == L2_NCAT)) return TRUE;
	if ((t_parent == DIALOGUE_LINE_NT) &&
		((t_child == DIALOGUE_SPEAKER_NT) || (t_child == DIALOGUE_SPEECH_NT) ||
			(t_child == DIALOGUE_CLAUSE_NT)))
		return TRUE;
	if ((t_parent == DIALOGUE_CUE_NT) && (t_child == DIALOGUE_CLAUSE_NT))
		return TRUE;
	if ((t_parent == DIALOGUE_CHOICE_NT) &&
		((t_child == DIALOGUE_CLAUSE_NT) || (t_child == DIALOGUE_SELECTION_NT)))
		return TRUE;
	#ifdef PARENTAGE_EXCEPTIONS_SYNTAX_CALLBACK
	if (PARENTAGE_EXCEPTIONS_SYNTAX_CALLBACK(t_parent, cat_parent, t_child, cat_child))
		return TRUE;
	#endif
	if ((t_parent == AMBIGUITY_NT) || (t_child == AMBIGUITY_NT)) return TRUE;
	return FALSE;
}

#line 26 "services/syntax-module/Chapter 2/Parse Nodes.w"
parse_node *Node__new(node_type_t t) {
	parse_node *pn = CREATE(parse_node);
	pn->node_type = t;
	Node__set_text(pn, EMPTY_WORDING);
	Annotations__clear(pn);
	pn->down = NULL; pn->next = NULL; pn->next_alternative = NULL;
	pn->last_seen_on_traverse = 0;
	Node__set_score(pn, 0);
	return pn;
}

#line 41 "services/syntax-module/Chapter 2/Parse Nodes.w"
parse_node *Node__new_with_words(node_type_t code_number, wording W) {
	parse_node *pn = Node__new(code_number);
	Node__set_text(pn, W);
	return pn;
}

#line 50 "services/syntax-module/Chapter 2/Parse Nodes.w"
wording Node__get_text(parse_node *pn) {
	if (pn == NULL) return EMPTY_WORDING;
	return pn->text_parsed;
}

#line 55 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__set_text(parse_node *pn, wording W) {
	if (pn == NULL) internal_error("tried to set words for null node");
	pn->text_parsed = W;
}

#line 65 "services/syntax-module/Chapter 2/Parse Nodes.w"
node_type_t Node__get_type(parse_node *pn) {
	if (pn == NULL) return INVALID_NT;
	return pn->node_type;
}
int Node__is(parse_node *pn, node_type_t t) {
	if ((pn) && (pn->node_type == t)) return TRUE;
	return FALSE;
}

#line 78 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__set_type(parse_node *pn, node_type_t nt) {
	#ifdef IMMUTABLE_NODE
	node_type_t from = pn->node_type;
	if (IMMUTABLE_NODE(from)) {
		LOG("$P changed to $N\n", pn, nt);
		internal_error("immutable type changed");
	}
	#endif

	pn->node_type = nt;
	Annotations__clear_invalid(pn);
}
void Node__set_type_and_clear_annotations(parse_node *pn, node_type_t nt) {
	pn->node_type = nt;
	Annotations__clear(pn);
}

#line 98 "services/syntax-module/Chapter 2/Parse Nodes.w"
int Node__get_score(parse_node *pn) { return pn->score; }
void Node__set_score(parse_node *pn, int s) { pn->score = s; }

#line 105 "services/syntax-module/Chapter 2/Parse Nodes.w"
parse_node *Node__compose(parse_node *A, parse_node *B) {
	if (A == NULL) return B;
	A->next = B;
	return A;
}

#line 120 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__copy(parse_node *to, parse_node *from) {
	COPY(to, from, parse_node);
	Annotations__copy(to, from);
}

#line 125 "services/syntax-module/Chapter 2/Parse Nodes.w"
parse_node *Node__duplicate(parse_node *p) {
	parse_node *dup = Node__new(INVALID_NT);
	Node__copy(dup, p);
	return dup;
}

#line 134 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__copy_in_place(parse_node *to, parse_node *from) {
	parse_node *next_link = to->next;
	parse_node *alt_link = to->next_alternative;
	parse_node *down_link = to->down;
	Node__copy(to, from);
	to->next = next_link;
	to->next_alternative = alt_link;
	to->down = down_link;
}

#line 147 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__copy_subtree(parse_node *from, parse_node *to, int level) {
	if ((from == NULL) || (to == NULL)) internal_error("Null deep copy");
	Node__copy(to, from);
	if (from->down) {
		to->down = Node__new(INVALID_NT);
		Node__copy_subtree(from->down, to->down, level+1);
	}
	if ((level>0) && (from->next)) {
		to->next = Node__new(INVALID_NT);
		Node__copy_subtree(from->next, to->next, level);
	}
	if ((level>0) && (from->next_alternative)) {
		to->next_alternative = Node__new(INVALID_NT);
		Node__copy_subtree(from->next_alternative, to->next_alternative, level);
	}
}

#line 167 "services/syntax-module/Chapter 2/Parse Nodes.w"
int Node__no_children(parse_node *pn) {
	int c=0;
	for (parse_node *p = (pn)?(pn->down):NULL; p; p = p->next) c++;
	return c;
}

#line 182 "services/syntax-module/Chapter 2/Parse Nodes.w"
int Node__contains(parse_node *PN, parse_node *to_find) {
	parse_node *to_try;
	if (PN == to_find) return TRUE;
	for (to_try = PN->down; to_try; to_try = to_try->next)
		if (Node__contains(to_try, to_find))
			return TRUE;
	return FALSE;
}

#line 203 "services/syntax-module/Chapter 2/Parse Nodes.w"
int Node__left_edge_of(parse_node *PN) {
	parse_node *child;
	int l = Wordings__first_wn(Node__get_text(PN)), lc;
	for (child = PN->down; child; child = child->next) {
		lc = Node__left_edge_of(child);
		if ((lc >= 0) && ((l == -1) || (lc < l))) l = lc;
	}
	return l;
}

#line 217 "services/syntax-module/Chapter 2/Parse Nodes.w"
int Node__right_edge_of(parse_node *PN) {
	parse_node *child;
	int r = Wordings__last_wn(Node__get_text(PN)), rc;
	if (Wordings__first_wn(Node__get_text(PN)) < 0) r = -1;
	for (child = PN->down; child; child = child->next) {
		rc = Node__right_edge_of(child);
		if ((rc >= 0) && ((r == -1) || (rc > r))) r = rc;
	}
	return r;
}

#line 240 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__log_tree(OUTPUT_STREAM, void *vpn) {
	parse_node *pn = (parse_node *) vpn;
	if (pn == NULL) { WRITE("<null-meaning-list>\n"); return; }
	Node__log_subtree_recursively(OUT, pn, 0, 0, 1, FALSE,
		SyntaxTree__new_traverse_token());
}

#line 247 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__summarise_tree(OUTPUT_STREAM, void *vpn) {
	parse_node *pn = (parse_node *) vpn;
	if (pn == NULL) { WRITE("<null-meaning-list>\n"); return; }
	Node__log_subtree_recursively(OUT, pn, 0, 0, 1, TRUE,
		SyntaxTree__new_traverse_token());
}

#line 254 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__log_subtree(OUTPUT_STREAM, void *vpn) {
	parse_node *pn = (parse_node *) vpn;
	if (pn == NULL) { WRITE("<null-parse-node>"); return; }
	WRITE("$P\n", pn);
	if (pn->down) {
		LOG_INDENT;
		Node__log_subtree_recursively(OUT, pn->down, 0, 0, 1, FALSE,
			SyntaxTree__new_traverse_token());
		LOG_OUTDENT;
	}
}

#line 271 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__log_subtree_recursively(OUTPUT_STREAM, parse_node *pn, int num,
	int of, int gen, int summarise, int traverse_token) {
	int active = TRUE;
	while (pn) {
		if (pn->last_seen_on_traverse == traverse_token) {
			WRITE("*** Not a tree: %W ***\n", Node__get_text(pn)); return;
		}
		pn->last_seen_on_traverse = traverse_token;
		
{
#line 323 "services/syntax-module/Chapter 2/Parse Nodes.w"
	if (num == 0) {
		parse_node *pn2;
		for (pn2 = pn, of = 0; pn2; pn2 = pn2->next_alternative, of++) ;
		num = 1;
	}

}
#line 279 "services/syntax-module/Chapter 2/Parse Nodes.w"
;

		if (pn == NULL) { WRITE("<null-parse-node>\n"); return; }
		if (summarise) {
			if (Node__is(pn, ENDHERE_NT)) active = TRUE;
		}
		if (active) {
			if (of > 1) {
				WRITE("[%d/%d] ", num, of);
				if (Node__get_score(pn) != 0) WRITE("(score %d) ", Node__get_score(pn));
			}
			WRITE("$P\n", pn);
			if (pn->down) {
				LOG_INDENT;
				int recurse = TRUE;
				#ifdef IMPERATIVE_NT
				if ((summarise) && (Node__is(pn, IMPERATIVE_NT))) recurse = FALSE;
				#endif
				if (recurse)
					Node__log_subtree_recursively(OUT,
						pn->down, 0, 0, gen+1, summarise, traverse_token);
				LOG_OUTDENT;
			}
			if (pn->next_alternative) Node__log_subtree_recursively(OUT,
				pn->next_alternative, num+1, of, gen+1, summarise, traverse_token);
		}
		if (summarise) {
			if (Node__is(pn, BEGINHERE_NT)) {
				active = FALSE;
				LOG("...\n");
			}
		}

		pn = pn->next; num = 0; of = 0; gen++;
	}
}

#line 333 "services/syntax-module/Chapter 2/Parse Nodes.w"
void Node__log_node(OUTPUT_STREAM, void *vpn) {
	parse_node *pn = (parse_node *) vpn;
	if (pn == NULL) { WRITE("<null-parse-node>"); return; }
	NodeType__log(OUT, (int) pn->node_type);
	if (Wordings__nonempty(Node__get_text(pn))) {
		TEMPORARY_TEXT(text)
		WRITE_TO(text, "%W", Node__get_text(pn));
		Str__truncate(text, 60);
		WRITE("'%S'", text);
		DISCARD_TEXT(text)
	}
	Annotations__write_annotations(OUT, pn);
	int a = 0;
	while ((pn->next_alternative) && (a<9)) a++, pn = pn->next_alternative;
	if (a > 0) WRITE("/%d", a);
}
void Node__write_node(OUTPUT_STREAM, char *format_string, void *vpn) {
	Node__log_node(OUT, vpn);
}

#line 24 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__begin(void) {
	Annotations__declare_type(heading_level_ANNOT,
		Annotations__write_heading_level_ANNOT);
	Annotations__declare_type(language_element_ANNOT,
		Annotations__write_language_element_ANNOT);
	Annotations__declare_type(suppress_heading_dependencies_ANNOT,
		Annotations__write_suppress_heading_dependencies_ANNOT);
	Annotations__declare_type(implied_heading_ANNOT,
		Annotations__write_implied_heading_ANNOT);
	Annotations__declare_type(dialogue_level_ANNOT,
		Annotations__write_dialogue_level_ANNOT);
	Annotations__declare_type(
		dialogue_during_text_w1_ANNOT, Annotations__write_dialogue_during_text_ANNOT);
	Annotations__declare_type(
		dialogue_during_text_w2_ANNOT, Annotations__do_not_write_dialogue_during_text_ANNOT);
}

#line 41 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_heading_level_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, heading_level_ANNOT) >= 0)
		WRITE(" {heading %d}", Annotations__read_int(p, heading_level_ANNOT));
}

#line 46 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_language_element_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, language_element_ANNOT))
		WRITE(" {language element}");
}

#line 51 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_suppress_heading_dependencies_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, suppress_heading_dependencies_ANNOT))
		WRITE(" {suppress dependencies}");
}

#line 56 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_implied_heading_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, implied_heading_ANNOT))
		WRITE(" {implied}");
}

#line 61 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_dialogue_level_ANNOT(text_stream *OUT, parse_node *p) {
	if (Annotations__read_int(p, dialogue_level_ANNOT) >= 0)
		WRITE(" {level %d}", Annotations__read_int(p, dialogue_level_ANNOT));
}

#line 66 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_dialogue_during_text_ANNOT(text_stream *OUT, parse_node *p) {
	int w1 = Annotations__read_int(p, dialogue_during_text_w1_ANNOT);
	int w2 = Annotations__read_int(p, dialogue_during_text_w2_ANNOT);
	wording W = Wordings__new(w1, w2);
	if ((w1 > 0) && (Wordings__nonempty(W)))
		WRITE(" {dialogue during text: %W}", W);
}

#line 74 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__do_not_write_dialogue_during_text_ANNOT(text_stream *OUT, parse_node *p) {
}

#line 85 "services/syntax-module/Chapter 2/Node Annotations.w"
int known_annotation_types_started = FALSE;
parse_node_annotation_type *known_annotation_types[MAX_ANNOT_NUMBER];

#line 88 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__declare_type(int id, void (*f)(text_stream *, parse_node *)) {
	if ((id < 0) || (id >= MAX_ANNOT_NUMBER)) internal_error("annot out of range");
	if (f == NULL) internal_error("no logging function");
	if (known_annotation_types_started == FALSE) {
		for (int i=0; i<MAX_ANNOT_NUMBER; i++) known_annotation_types[i] = NULL;
		known_annotation_types_started = TRUE;
	}
	if (known_annotation_types[id]) internal_error("annot declared twice");
	known_annotation_types[id] = CREATE(parse_node_annotation_type);
	known_annotation_types[id]->writer_function = f;
}

#line 100 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_annotations(text_stream *OUT, parse_node *PN) {
	parse_node_annotation *pna;
	if (PN)
		for (pna=PN->annotations; pna; pna=pna->next_annotation) {
			int id = pna->annotation_id;
			if ((id < 0) || (id >= MAX_ANNOT_NUMBER)) internal_error("annot out of range");
			if (known_annotation_types[id] == NULL) internal_error("undeclared annot");
			if (known_annotation_types[id]->writer_function)
				(*(known_annotation_types[id]->writer_function))(OUT, PN);
		}
}

#line 126 "services/syntax-module/Chapter 2/Node Annotations.w"
parse_node_annotation *Annotations__new(int id) {
	if ((id < 0) || (id >= MAX_ANNOT_NUMBER)) internal_error("annot out of range");
	if (known_annotation_types[id] == NULL) internal_error("undeclared annot");
	parse_node_annotation *pna = CREATE(parse_node_annotation);
	pna->annotation_id = id;
	pna->annotation_integer = 0;
	pna->annotation_pointer = NULL_GENERAL_POINTER;
	pna->next_annotation = NULL;
	return pna;
}

#line 144 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__clear(parse_node *PN) {
	PN->annotations = NULL;
}

#line 153 "services/syntax-module/Chapter 2/Node Annotations.w"
int Annotations__node_has(parse_node *PN, int id) {
	parse_node_annotation *pna;
	if (PN)
		for (pna=PN->annotations; pna; pna=pna->next_annotation)
			if (pna->annotation_id == id)
				return TRUE;
	return FALSE;
}

#line 167 "services/syntax-module/Chapter 2/Node Annotations.w"
int Annotations__read_int(parse_node *PN, int id) {
	parse_node_annotation *pna;
	if (PN)
		for (pna=PN->annotations; pna; pna=pna->next_annotation)
			if (pna->annotation_id == id)
				return pna->annotation_integer;
	return 0;
}

#line 176 "services/syntax-module/Chapter 2/Node Annotations.w"
general_pointer Annotations__read_object(parse_node *PN, int id) {
	parse_node_annotation *pna;
	if (PN)
		for (pna=PN->annotations; pna; pna=pna->next_annotation)
			if (pna->annotation_id == id)
				return pna->annotation_pointer;
	return NULL_GENERAL_POINTER;
}

#line 192 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_int(parse_node *PN, int id, int v) {
	parse_node_annotation *newpna, *pna, *final = NULL;
	if (PN == NULL) internal_error("annotated null PN");
	for (pna=PN->annotations; pna; pna=pna->next_annotation) {
		if (pna->annotation_id == id) {
			
			pna->annotation_integer = v;
			return;
		}
		if (pna->next_annotation == NULL) final = pna;
	}
	
	newpna = Annotations__new(id); newpna->annotation_integer = v;
	if (final) final->next_annotation = newpna; else PN->annotations = newpna;
}

#line 211 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__write_object(parse_node *PN, int id, general_pointer data) {
	if (PN == NULL) internal_error("annotated null PN");
	parse_node_annotation *newpna, *pna, *final = NULL;
	for (pna=PN->annotations; pna; pna=pna->next_annotation) {
		if (pna->annotation_id == id) {
			
			pna->annotation_pointer = data;
			return;
		}
		if (pna->next_annotation == NULL) final = pna;
	}
	
	newpna = Annotations__new(id); newpna->annotation_pointer = data;
	if (final) final->next_annotation = newpna; else PN->annotations = newpna;
}

#line 260 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__copy(parse_node *to, parse_node *from) {
	to->annotations = NULL;
	for (parse_node_annotation *pna = from->annotations, *latest = NULL;
		pna; pna=pna->next_annotation) {
		parse_node_annotation *pna_copy = CREATE(parse_node_annotation);
		*pna_copy = *pna;
		#ifdef ANNOTATION_COPY_SYNTAX_CALLBACK
		ANNOTATION_COPY_SYNTAX_CALLBACK(pna_copy, pna);
		#endif
		pna_copy->next_annotation = NULL;
		if (to->annotations == NULL) to->annotations = pna_copy;
		else latest->next_annotation = pna_copy;
		latest = pna_copy;
	}
}

#line 283 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__make_annotation_allowed_table(void) {
	Annotations__allow(HEADING_NT, heading_level_ANNOT);
	Annotations__allow(HEADING_NT, suppress_heading_dependencies_ANNOT);
	Annotations__allow(HEADING_NT, implied_heading_ANNOT);
	Annotations__allow(SENTENCE_NT, language_element_ANNOT);
	Annotations__allow(DIALOGUE_CUE_NT, dialogue_level_ANNOT);
	Annotations__allow(DIALOGUE_CUE_NT, dialogue_during_text_w1_ANNOT);
	Annotations__allow(DIALOGUE_CUE_NT, dialogue_during_text_w2_ANNOT);
	Annotations__allow(DIALOGUE_CHOICE_NT, dialogue_level_ANNOT);
	Annotations__allow(DIALOGUE_LINE_NT, dialogue_level_ANNOT);
	#ifdef ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK
	ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK();
	#endif
	#ifdef MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK
	MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK();
	#endif
	#ifdef EVEN_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK
	EVEN_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK();
	#endif
	#ifdef STILL_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK
	STILL_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK();
	#endif
}

#line 311 "services/syntax-module/Chapter 2/Node Annotations.w"
int annotation_allowed[NO_DEFINED_NT_VALUES][MAX_ANNOT_NUMBER+1];

#line 313 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__allow(node_type_t t, int annot) {
	annotation_allowed[t - ENUMERATED_NT_BASE][annot] = TRUE;
}
void Annotations__allow_for_category(int cat, int annot) {
	LOOP_OVER_ENUMERATED_NTS(t)
		if (NodeType__category(t) == cat)
			Annotations__allow(t, annot);
}

#line 326 "services/syntax-module/Chapter 2/Node Annotations.w"
int Annotations__is_allowed(node_type_t t, int annot) {
	if ((annot <= 0) || (annot > MAX_ANNOT_NUMBER))
		internal_error("annotation number out of range");
	if (NodeType__is_enumerated(t))
		return annotation_allowed[t - ENUMERATED_NT_BASE][annot];
	return FALSE;
}

#line 338 "services/syntax-module/Chapter 2/Node Annotations.w"
void Annotations__clear_invalid(parse_node *pn) {
	node_type_t nt = Node__get_type(pn);
	while ((pn->annotations) &&
		(!(Annotations__is_allowed(nt, pn->annotations->annotation_id))))
		pn->annotations = pn->annotations->next_annotation;
	for (parse_node_annotation *pna = pn->annotations; pna; pna = pna->next_annotation)
		if ((pna->next_annotation) &&
		(!(Annotations__is_allowed(nt, pna->next_annotation->annotation_id))))
		pna->next_annotation = pna->next_annotation->next_annotation;
}

#line 15 "services/syntax-module/Chapter 2/Tree Verification.w"
int tree_stats_size = 0, tree_stats_depth = 0, tree_stats_width = 0;

#line 17 "services/syntax-module/Chapter 2/Tree Verification.w"
void VerifyTree__verify_integrity(parse_node_tree *T) {
	tree_stats_size = 0; tree_stats_depth = 0; tree_stats_width = 1;
	VerifyTree__verify_integrity_below(T->root_node);
}

#line 22 "services/syntax-module/Chapter 2/Tree Verification.w"
void VerifyTree__verify_integrity_below(parse_node *p) {
	VerifyTree__verify_integrity_r(p->down, p, "down", 0,
		SyntaxTree__new_traverse_token());
}

#line 32 "services/syntax-module/Chapter 2/Tree Verification.w"
void VerifyTree__verify_integrity_r(parse_node *p,
	parse_node *from, char *way, int depth, int traverse_token) {
	for (int width = 0; p; p = p->next, width++) {
		if (p->last_seen_on_traverse == traverse_token) {
			LOG("Cycle found in parse tree, found %s from:\n$P", way, from);
			Errors__set_internal_handler(NULL);
			internal_error("Cycle found in parse tree");
		}
		p->last_seen_on_traverse = traverse_token;
		node_type_t t = Node__get_type(p);
		if (NodeType__is_enumerated(t)) tree_stats_size++;
		else {
			LOG("Invalid node type (%08x) found %s from:\n$P", (int) t, way, from);
			Errors__set_internal_handler(NULL);
			internal_error("Link broken in parse tree");
		}
		if (p->next_alternative)
			VerifyTree__verify_integrity_r(p->next_alternative,
				p, "alt", depth, traverse_token);
		if (p->down)
			VerifyTree__verify_integrity_r(p->down,
				p, "down", depth+1, traverse_token);
		if (width > tree_stats_width) tree_stats_width = width;
	}
	if (depth > tree_stats_depth) tree_stats_depth = depth;
}

#line 75 "services/syntax-module/Chapter 2/Tree Verification.w"
void VerifyTree__verify_structure(parse_node_tree *T) {
	if (T->root_node == NULL) {
		Errors__set_internal_handler(NULL);
		internal_error("Root of parse tree NULL");
	}
	VerifyTree__verify_structure_from(T->root_node);
}

#line 83 "services/syntax-module/Chapter 2/Tree Verification.w"
void VerifyTree__verify_structure_from(parse_node *p) {
	VerifyTree__verify_integrity_below(p);
	int errors_found = VerifyTree__verify_structure_r(p, NULL, 0);
	if (errors_found > 0) {
		LOG("[Verification failed: %d node errors]\n", errors_found);
		Errors__set_internal_handler(NULL);
		internal_error("Parse tree broken");
	}
}

#line 99 "services/syntax-module/Chapter 2/Tree Verification.w"
int VerifyTree__verify_structure_r(parse_node *p, parse_node *parent, int ec) {
	node_type_t t = Node__get_type(p);
	node_type_metadata *metadata = NodeType__get_metadata(t);
	if (metadata == NULL) internal_error("broken tree should have been reported");

	
{
#line 122 "services/syntax-module/Chapter 2/Tree Verification.w"
	if (t == INVALID_NT) {
		LOG("N%d is $N, which is not allowed except temporarily\n",
			p->allocation_id, t);
		
{
#line 167 "services/syntax-module/Chapter 2/Tree Verification.w"
	if (Node__is(parent, ROOT_NT)) LOG("Failing subtree:\n$T", p);
	else LOG("Failing subtree:\n$T", parent);
	ec++;

}
#line 125 "services/syntax-module/Chapter 2/Tree Verification.w"

	}

}
#line 104 "services/syntax-module/Chapter 2/Tree Verification.w"
;
	
{
#line 131 "services/syntax-module/Chapter 2/Tree Verification.w"
	for (parse_node_annotation *pna=p->annotations; pna; pna=pna->next_annotation)
		if (!(Annotations__is_allowed(t, pna->annotation_id))) {
			LOG("N%d is $N, which is not allowed to have annotation %d\n",
				p->allocation_id, t, pna->annotation_id, p);
			LOG("Node %08x, ann %d\n", t, pna->annotation_id);
			
{
#line 167 "services/syntax-module/Chapter 2/Tree Verification.w"
	if (Node__is(parent, ROOT_NT)) LOG("Failing subtree:\n$T", p);
	else LOG("Failing subtree:\n$T", parent);
	ec++;

}
#line 136 "services/syntax-module/Chapter 2/Tree Verification.w"

		}

}
#line 105 "services/syntax-module/Chapter 2/Tree Verification.w"
;
	if (parent) 
{
#line 142 "services/syntax-module/Chapter 2/Tree Verification.w"
	node_type_t t_parent = Node__get_type(parent);

	if (!(NodeType__parentage_allowed(t_parent, t))) {
		LOG("N%d is $N: should not be a child of $N\n",
			p->allocation_id, t, t_parent);
		
{
#line 167 "services/syntax-module/Chapter 2/Tree Verification.w"
	if (Node__is(parent, ROOT_NT)) LOG("Failing subtree:\n$T", p);
	else LOG("Failing subtree:\n$T", parent);
	ec++;

}
#line 147 "services/syntax-module/Chapter 2/Tree Verification.w"

	}

}
#line 106 "services/syntax-module/Chapter 2/Tree Verification.w"
;

	int children_count = 0;
	for (parse_node *q=p->down; q; q=q->next, children_count++)
		ec += VerifyTree__verify_structure_r(q, p, ec);

	
{
#line 153 "services/syntax-module/Chapter 2/Tree Verification.w"
	if (children_count < metadata->min_children) {
		LOG("N%d has %d children, but min for $N is %d:\n",
			p->allocation_id, children_count, t, metadata->min_children);
		
{
#line 167 "services/syntax-module/Chapter 2/Tree Verification.w"
	if (Node__is(parent, ROOT_NT)) LOG("Failing subtree:\n$T", p);
	else LOG("Failing subtree:\n$T", parent);
	ec++;

}
#line 156 "services/syntax-module/Chapter 2/Tree Verification.w"

	}
	if (children_count > metadata->max_children) {
		LOG("N%d has %d children, but max for $N is %d:\n",
			p->allocation_id, children_count, t, metadata->max_children);
		
{
#line 167 "services/syntax-module/Chapter 2/Tree Verification.w"
	if (Node__is(parent, ROOT_NT)) LOG("Failing subtree:\n$T", p);
	else LOG("Failing subtree:\n$T", parent);
	ec++;

}
#line 161 "services/syntax-module/Chapter 2/Tree Verification.w"

	}

}
#line 112 "services/syntax-module/Chapter 2/Tree Verification.w"
;

	if (p->next_alternative)
		ec += VerifyTree__verify_structure_r(p->next_alternative, parent, ec);
	return ec;
}

#line 28 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
int expression_cache_has_been_used = FALSE;
expression_cache contextual_cache[NUMBER_OF_CACHED_NONTERMINALS];

#line 32 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
parse_node *PreformCache__parse(wording W, int context, nonterminal *nt) {
	if (Wordings__empty(W)) return PreformCache__not_found(W);
	if ((context < 0) || (context >= NUMBER_OF_CACHED_NONTERMINALS))
		internal_error ("bad expression parsing context");
	
{
#line 55 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
	expression_cache *ec = &(contextual_cache[context]);
	if (expression_cache_has_been_used == FALSE) {
		PreformCache__warn_of_changes(); 
		expression_cache_has_been_used = TRUE;
	}
	for (int i=0; i<ec->pe_cache_size; i++)
		if (Wordings__eq(W, ec->pe_cache[i].cached_query))
			return ec->pe_cache[i].cached_result;

}
#line 36 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
;

	int unwanted = 0; parse_node *spec = NULL;
	int plm = preform_lookahead_mode;
	preform_lookahead_mode = FALSE;
	if (Preform__parse_nt_against_word_range(nt, W, &unwanted, (void **) &spec)) {
		if (Wordings__empty(Node__get_text(spec))) Node__set_text(spec, W);
	} else spec = PreformCache__not_found(W);
	preform_lookahead_mode = plm;

	
{
#line 70 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
	expression_cache *ec = &(contextual_cache[context]);
	ec->pe_cache[ec->pe_cache_posn].cached_query = W;
	ec->pe_cache[ec->pe_cache_posn].cached_result = spec;
	ec->pe_cache_posn++;
	if (ec->pe_cache_size < MAXIMUM_CACHE_SIZE) ec->pe_cache_size++;
	if (ec->pe_cache_posn == MAXIMUM_CACHE_SIZE) ec->pe_cache_posn = 0;

}
#line 46 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
;
	VerifyTree__verify_structure_from(spec);

	return spec;
}

#line 80 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
parse_node *PreformCache__not_found(wording W) {
	#ifdef UNKNOWN_PREFORM_RESULT_SYNTAX_CALLBACK
	return UNKNOWN_PREFORM_RESULT_SYNTAX_CALLBACK(W);
	#endif
	#ifndef UNKNOWN_PREFORM_RESULT_SYNTAX_CALLBACK
	return NULL;
	#endif
}

#line 113 "services/syntax-module/Chapter 2/Simple Preform Cache.w"
void PreformCache__warn_of_changes(void) {
	for (int i=0; i<NUMBER_OF_CACHED_NONTERMINALS; i++) {
		contextual_cache[i].pe_cache_size = 0;
		contextual_cache[i].pe_cache_posn = 0;
	}
}

#line 57 "services/syntax-module/Chapter 3/Sentences.w"
syntax_fsm_state the_one_and_only;
syntax_fsm_state *sfsm = &the_one_and_only;

#line 66 "services/syntax-module/Chapter 3/Sentences.w"
void Sentences__set_start_of_source(syntax_fsm_state *sfsm, int wn) {
	sfsm->main_source_start_wn = wn;
}

#line 70 "services/syntax-module/Chapter 3/Sentences.w"
void Sentences__reset(syntax_fsm_state *sfsm, int is_extension,
	PROBLEM_REF_SYNTAX_TYPE *ref, PROJECT_REF_SYNTAX_TYPE *project_ref) {
	sfsm->sf = NULL;
	sfsm->inside_rule_mode = FALSE;
	sfsm->inside_table_mode = FALSE;
	sfsm->inside_dialogue_mode = FALSE;
	sfsm->inside_dialogue_mode_during = EMPTY_WORDING;
	sfsm->skipping_material_at_level = -1;
	sfsm->ref = ref;
	sfsm->project_ref = project_ref;
	if (is_extension) sfsm->ext_pos = BEFORE_BEGINS_EXTENSION_POS;
	else sfsm->ext_pos = NO_EXTENSION_POS;
}

#line 107 "services/syntax-module/Chapter 3/Sentences.w"
void Sentences__break(parse_node_tree *T, wording W) {
	Sentences__break_inner(T, W, FALSE, NULL, NULL);
}
void Sentences__break_into_project_copy(parse_node_tree *T, wording W,
	PROBLEM_REF_SYNTAX_TYPE *ref, void *project_ref) {
	Sentences__break_inner(T, W, FALSE, ref, project_ref);
}
void Sentences__break_into_extension_copy(parse_node_tree *T, wording W,
	PROBLEM_REF_SYNTAX_TYPE *ref, PROJECT_REF_SYNTAX_TYPE *project_ref) {
	Sentences__break_inner(T, W, TRUE, ref, project_ref);
}

#line 119 "services/syntax-module/Chapter 3/Sentences.w"
void Sentences__break_inner(parse_node_tree *T, wording W, int is_extension,
	PROBLEM_REF_SYNTAX_TYPE *ref, PROJECT_REF_SYNTAX_TYPE *project_ref) {
	while (((Wordings__nonempty(W))) && (compare_word(Wordings__first_wn(W), PARBREAK_V)))
		W = Wordings__trim_first_word(W);
	if (Wordings__empty(W)) return;

	int sentence_start = Wordings__first_wn(W);
	SyntaxTree__enable_last_sentence_cache(T);

	Sentences__reset(sfsm, is_extension, ref, project_ref);
	
{
#line 165 "services/syntax-module/Chapter 3/Sentences.w"
	if ((Preform__parse_nt_against_word_range(structural_sentence_NTM, Wordings__from(W, sentence_start), NULL, NULL)) &&
		(NodeType__has_flag(sfsm->nt, TABBED_NFLAG)))
		sfsm->inside_table_mode = TRUE;
	else
		sfsm->inside_table_mode = FALSE;

}
#line 129 "services/syntax-module/Chapter 3/Sentences.w"
;

	LOOP_THROUGH_WORDING(position, W)
		if (sentence_start < position) {
			int no_stop_words, back_up_one_word;
			int stop_character;

			
{
#line 199 "services/syntax-module/Chapter 3/Sentences.w"
	int at = position;
	no_stop_words = 0; stop_character = '?'; back_up_one_word = FALSE;
	while (at < Wordings__last_wn(W)) {
		int stopped = FALSE;

		if (Lexer__word(at) == PARBREAK_V) {
			if (stop_character == ':') 
{
#line 236 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(ParaEndsInColon_SYNERROR, Wordings__new(sentence_start, at-1), sfsm->ref, 0);

}
#line 205 "services/syntax-module/Chapter 3/Sentences.w"
;
			stop_character = '|'; stopped = TRUE;
		}

		if (sfsm->inside_dialogue_mode == FALSE) {
			if (Lexer__word(at) == FULLSTOP_V) {
				if (stop_character == ':') 
{
#line 239 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(SentenceEndsInColon_SYNERROR, Wordings__new(sentence_start, at), sfsm->ref, 0);

}
#line 211 "services/syntax-module/Chapter 3/Sentences.w"
;
				if (stop_character == ';') 
{
#line 242 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(SentenceEndsInSemicolon_SYNERROR, Wordings__new(sentence_start, at), sfsm->ref, 0);

}
#line 212 "services/syntax-module/Chapter 3/Sentences.w"
;
				stop_character = '.'; stopped = TRUE;
			}
			if (Lexer__word(at) == SEMICOLON_V) {
				if (stop_character == ':') 
{
#line 245 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(SemicolonAfterColon_SYNERROR, Wordings__new(sentence_start, at), sfsm->ref, 0);

}
#line 216 "services/syntax-module/Chapter 3/Sentences.w"
;
				if (stop_character == '.') 
{
#line 248 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(SemicolonAfterStop_SYNERROR, Wordings__new(sentence_start, at), sfsm->ref, 0);

}
#line 217 "services/syntax-module/Chapter 3/Sentences.w"
;
				stop_character = ';'; stopped = TRUE;
			}

			
{
#line 267 "services/syntax-module/Chapter 3/Sentences.w"
	#ifdef DIVIDE_AT_COLON_SYNTAX_CALLBACK
	if (DIVIDE_AT_COLON_SYNTAX_CALLBACK(at)) {
		stop_character = ':'; stopped = TRUE;
	}
	#endif
	#ifndef DIVIDE_AT_COLON_SYNTAX_CALLBACK
	if ((Lexer__word(at) == COLON_V) &&
		(Lexer__file_of_origin(at-1) == Lexer__file_of_origin(at)) &&
		(no_stop_words == 0) &&
		((Characters__isdigit(*(Lexer__word_raw_text(at-1))) == FALSE) ||
			(Characters__isdigit(*(Lexer__word_raw_text(at+1))) == FALSE) ||
			(Lexer__indentation_level(at+1) > 0))) {
		stop_character = ':'; stopped = TRUE;
	}
	#endif

}
#line 221 "services/syntax-module/Chapter 3/Sentences.w"
;
			
{
#line 300 "services/syntax-module/Chapter 3/Sentences.w"
	if ((stopped == FALSE) && 
		(no_stop_words == 0) && 
		(sfsm->inside_table_mode == FALSE) && 
		(Characters__isupper(*(Lexer__word_raw_text(at)))) && 
		(Word__text_ending_sentence(at-1))) { 
		stop_character = 'X'; stopped = TRUE;
	}

}
#line 222 "services/syntax-module/Chapter 3/Sentences.w"
;
		}

		if (stopped == FALSE) break;
		no_stop_words++; at++;
	}
	if (stop_character == 'X') { 
		stop_character = '.'; back_up_one_word = TRUE;
	}
	if (no_stop_words > 0)
		LOGIF(LEXICAL_OUTPUT, "Stop character '%c', no_stop_words %d, sentence_break %d, position %d\n",
			stop_character, no_stop_words, sentence_start, position);

}
#line 136 "services/syntax-module/Chapter 3/Sentences.w"
;
			if (no_stop_words > 0) {
				Sentences__make_node(T, Wordings__new(sentence_start, position-1), stop_character);
				position = position + no_stop_words - 1;
				if (back_up_one_word) sentence_start = position;
				else sentence_start = position + 1;

				
{
#line 165 "services/syntax-module/Chapter 3/Sentences.w"
	if ((Preform__parse_nt_against_word_range(structural_sentence_NTM, Wordings__from(W, sentence_start), NULL, NULL)) &&
		(NodeType__has_flag(sfsm->nt, TABBED_NFLAG)))
		sfsm->inside_table_mode = TRUE;
	else
		sfsm->inside_table_mode = FALSE;

}
#line 143 "services/syntax-module/Chapter 3/Sentences.w"
;
			}
		}

	if ((sentence_start < Wordings__last_wn(W)) ||
		((sentence_start == Wordings__last_wn(W)) && (!(Lexer__word(Wordings__last_wn(W)) == PARBREAK_V)))) {
		Sentences__make_node(T, Wordings__from(W, sentence_start), '.');
	}

	SyntaxTree__disable_last_sentence_cache(T);

	if (is_extension)
		
{
#line 461 "services/syntax-module/Chapter 3/Sentences.w"
	switch (sfsm->ext_pos) {
		case BEFORE_BEGINS_EXTENSION_POS:
			Sentences__syntax_problem(ExtNoBeginsHere_SYNERROR, W, sfsm->ref, 0); break;
		case MIDDLE_EXTENSION_POS:
			Sentences__syntax_problem(ExtNoEndsHere_SYNERROR, W, sfsm->ref, 0); break;
	}

}
#line 155 "services/syntax-module/Chapter 3/Sentences.w"
;
	Sentences__reset(sfsm, FALSE, NULL, NULL);
}

#line 327 "services/syntax-module/Chapter 3/Sentences.w"
void Sentences__make_node(parse_node_tree *T, wording W, int stop_character) {
	int heading_level = 0, entering_dialogue = FALSE;
	wording entering_dialogue_for = EMPTY_WORDING;
	int begins_or_ends = 0; 
	parse_node *new;

	if (Wordings__empty(W)) internal_error("empty sentence generated");

	Vocabulary__identify_word_range(W); 

	
{
#line 364 "services/syntax-module/Chapter 3/Sentences.w"
	if (Lexer__file_of_origin(Wordings__first_wn(W)) != sfsm->sf) {
		parse_node *implicit_heading = Node__new(HEADING_NT);
		Node__set_text(implicit_heading, W);
		Annotations__write_int(implicit_heading, heading_level_ANNOT, 0);
		SyntaxTree__graft_sentence(T, implicit_heading);
		#ifdef NEW_HEADING_SYNTAX_CALLBACK
		NEW_HEADING_SYNTAX_CALLBACK(T, implicit_heading, sfsm->project_ref);
		#endif
		sfsm->skipping_material_at_level = -1;
	}
	sfsm->sf = Lexer__file_of_origin(Wordings__first_wn(W));

}
#line 337 "services/syntax-module/Chapter 3/Sentences.w"
;
	
{
#line 388 "services/syntax-module/Chapter 3/Sentences.w"
	if (Preform__parse_nt_against_word_range(dividing_sentence_NTM, W, NULL, NULL)) {
		switch (most_recent_result) {
			case -1: if (sfsm->ext_pos != NO_EXTENSION_POS) begins_or_ends = 1; break;
			case -2: if (sfsm->ext_pos != NO_EXTENSION_POS) begins_or_ends = -1; break;
			case 6:
				heading_level = 5;
				entering_dialogue = TRUE;
				entering_dialogue_for = EMPTY_WORDING;
				break;
			case 7:
				heading_level = 5;
				entering_dialogue = TRUE;
				#ifdef SUPERVISOR_MODULE
				entering_dialogue_for = GET_RW(heading_NTM, 2);
				#endif
				break;
			default:
				heading_level = most_recent_result;
				entering_dialogue = FALSE;
				break;
		}
	}

}
#line 338 "services/syntax-module/Chapter 3/Sentences.w"
;

	if ((begins_or_ends == -1) ||
		((heading_level > 0) && (heading_level <= sfsm->skipping_material_at_level)))
		sfsm->skipping_material_at_level = -1;

	if (sfsm->skipping_material_at_level >= 0) return;

	if (heading_level > 0) {
		sfsm->inside_dialogue_mode = entering_dialogue;
		sfsm->inside_dialogue_mode_during = entering_dialogue_for;
		
{
#line 420 "services/syntax-module/Chapter 3/Sentences.w"
	LOOP_THROUGH_WORDING(k, W)
		if (k > Wordings__first_wn(W))
			if ((Lexer__break_before(k) == '\n') || (Lexer__indentation_level(k) > 0)) {
				Sentences__syntax_problem(HeadingOverLine_SYNERROR, W, sfsm->ref, k);
				break;
			}

}
#line 349 "services/syntax-module/Chapter 3/Sentences.w"
;
		
{
#line 435 "services/syntax-module/Chapter 3/Sentences.w"
	if (Lexer__break_before(Wordings__last_wn(W)+1) != '\n') {
		int k;
		for (k = Wordings__last_wn(W)+1;
			(k<=Wordings__last_wn(W)+8) &&
				(k<lexer_wordcount) && (Lexer__break_before(k) != '\n');
			k++) ;
		Sentences__syntax_problem(HeadingStopsBeforeEndOfLine_SYNERROR, W, sfsm->ref, k);
	}

}
#line 350 "services/syntax-module/Chapter 3/Sentences.w"
;
		
{
#line 448 "services/syntax-module/Chapter 3/Sentences.w"
	new = Node__new(HEADING_NT);
	Node__set_text(new, W);
	Annotations__write_int(new, heading_level_ANNOT, heading_level);
	SyntaxTree__graft_sentence(T, new);
	#ifdef NEW_HEADING_SYNTAX_CALLBACK
	if (NEW_HEADING_SYNTAX_CALLBACK(T, new, sfsm->project_ref) == FALSE)
		sfsm->skipping_material_at_level = heading_level;
	#endif

}
#line 351 "services/syntax-module/Chapter 3/Sentences.w"
;
		return;
	}

	
{
#line 377 "services/syntax-module/Chapter 3/Sentences.w"
	if ((sfsm->ext_pos == AFTER_ENDS_EXTENSION_POS) && (begins_or_ends == 0)) {
		Sentences__syntax_problem(ExtSpuriouslyContinues_SYNERROR, W, sfsm->ref, 0);
		sfsm->ext_pos = PAST_CARING_EXTENSION_POS; 
	}

}
#line 355 "services/syntax-module/Chapter 3/Sentences.w"
;
	
{
#line 513 "services/syntax-module/Chapter 3/Sentences.w"
	if (sfsm->inside_dialogue_mode) 
{
#line 710 "services/syntax-module/Chapter 3/Sentences.w"
	#ifdef DIALOGUE_WARNING_SYNTAX_CALLBACK
	if (T->contains_dialogue == FALSE) {
		DIALOGUE_WARNING_SYNTAX_CALLBACK();
	}
	#endif
	T->contains_dialogue = TRUE;
	vocabulary_entry *opening_word = Lexer__word(Wordings__first_wn(W));
	if ((opening_word == OPENBRACKET_V) &&
		(Lexer__word(Wordings__last_wn(W)) == CLOSEBRACKET_V))
		
{
#line 729 "services/syntax-module/Chapter 3/Sentences.w"
	wording CW = Wordings__new(Wordings__first_wn(W)+1, Wordings__last_wn(W)-1);
	new = Node__new(DIALOGUE_CUE_NT);
	Node__set_text(new, W);
	Annotations__write_int(new, dialogue_level_ANNOT,
		Lexer__indentation_level(Wordings__first_wn(W)));
	if (Wordings__nonempty(sfsm->inside_dialogue_mode_during)) {
		Annotations__write_int(new, dialogue_during_text_w1_ANNOT,
			Wordings__first_wn(sfsm->inside_dialogue_mode_during));
		Annotations__write_int(new, dialogue_during_text_w2_ANNOT,
			Wordings__last_wn(sfsm->inside_dialogue_mode_during));
	}
	SyntaxTree__graft_sentence(T, new);
	Sentences__add_dialogue_clauses(CW, T, new);
	return;

}
#line 719 "services/syntax-module/Chapter 3/Sentences.w"
;
	if ((opening_word == DOUBLEDASH_V) ||
		(opening_word == LEFTARROW_V) ||
		(opening_word == RIGHTARROW_V))
		
{
#line 745 "services/syntax-module/Chapter 3/Sentences.w"
	int clauses_from = Wordings__first_wn(W) + 1, clauses_to = clauses_from - 1;
	int speech_from = clauses_from, speech_to = Wordings__last_wn(W);
	if (Lexer__word(speech_from) == OPENBRACKET_V) {
		for (int bl = 0, i=Wordings__first_wn(W); i<=Wordings__last_wn(W); i++) {
			if (Lexer__word(i) == OPENBRACKET_V) bl++;
			if (Lexer__word(i) == CLOSEBRACKET_V) {
				bl--;
				if (bl == 0) { clauses_to = i; speech_from = i+1; break; }
			}
		}
	}

	wording CW = Wordings__new(clauses_from+1, clauses_to-1);
	wording TW = Wordings__new(speech_from, speech_to);

	new = Node__new(DIALOGUE_CHOICE_NT);
	Node__set_text(new, W);
	Annotations__write_int(new, dialogue_level_ANNOT,
		Lexer__indentation_level(Wordings__first_wn(W)));
	SyntaxTree__graft_sentence(T, new);
	if (Wordings__nonempty(TW)) {
		parse_node *selection = Node__new(DIALOGUE_SELECTION_NT);
		Node__set_text(selection, TW);
		SyntaxTree__graft(T, selection, new);
	}
	if (Wordings__nonempty(CW))
		Sentences__add_dialogue_clauses(CW, T, new);
	return;

}
#line 723 "services/syntax-module/Chapter 3/Sentences.w"
;
	
{
#line 777 "services/syntax-module/Chapter 3/Sentences.w"
	int colon_at = -1;
	
{
#line 812 "services/syntax-module/Chapter 3/Sentences.w"
	int bl = 0;
	for (int i=Wordings__first_wn(W); i<=Wordings__last_wn(W); i++) {
		if (Lexer__word(i) == OPENBRACKET_V) bl++;
		if (Lexer__word(i) == CLOSEBRACKET_V) bl--;
		if ((bl == 0) && (Lexer__word(i) == COLON_V)) colon_at = i;
	}
	if (colon_at == -1)
		for (int i=Wordings__first_wn(W); i<=Wordings__last_wn(W); i++) {
			if (Lexer__word(i) == COLON_V) { colon_at = i; break; }
		}
	if (colon_at == -1) 
{
#line 860 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(UnexpectedDialogue_SYNERROR, W, sfsm->ref, 0);
	new = Node__new(UNKNOWN_NT);
	Node__set_text(new, W);
	SyntaxTree__graft_sentence(T, new);
	return;

}
#line 822 "services/syntax-module/Chapter 3/Sentences.w"
;

}
#line 778 "services/syntax-module/Chapter 3/Sentences.w"
;

	int speaker_from = Wordings__first_wn(W), speaker_to = colon_at - 1;
	int clauses_from = colon_at, clauses_to = colon_at - 1;
	int speech_from = colon_at + 1, speech_to = Wordings__last_wn(W);

	
{
#line 829 "services/syntax-module/Chapter 3/Sentences.w"
	while (Lexer__word(speaker_to) == CLOSEBRACKET_V) {
		int bl = 0, cut = FALSE;
		for (int i=speaker_to; i>=speaker_from; i--) {
			if (Lexer__word(i) == OPENBRACKET_V) {
				bl--;
				if (bl == 0) { clauses_from = i; speaker_to = i-1; cut = TRUE; }
			}
			if (Lexer__word(i) == CLOSEBRACKET_V) bl++;
		}
		if (cut == FALSE) {
			for (int i=speaker_to; i>=speaker_from; i--)
				if (Lexer__word(i) == OPENBRACKET_V) {
					clauses_from = i; speaker_to = i-1; cut = TRUE; break;
				}
		}
		if (cut == FALSE) 
{
#line 860 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(UnexpectedDialogue_SYNERROR, W, sfsm->ref, 0);
	new = Node__new(UNKNOWN_NT);
	Node__set_text(new, W);
	SyntaxTree__graft_sentence(T, new);
	return;

}
#line 844 "services/syntax-module/Chapter 3/Sentences.w"
;
	}
	int bl = 0;
	for (int i=speaker_from; i<=speaker_to; i++) {
		if (Lexer__word(i) == OPENBRACKET_V) bl++;
		if (Lexer__word(i) == CLOSEBRACKET_V) bl--;
		if (bl < 0) break;
	}
	if (bl != 0) {
		for (int i=speaker_from; i<=speaker_to; i++)
			if (Lexer__word(i) == OPENBRACKET_V) {
				clauses_from = i; speaker_to = i-1; break;
			}
	}

}
#line 784 "services/syntax-module/Chapter 3/Sentences.w"
;

	wording SW = Wordings__new(speaker_from, speaker_to);
	wording CW = Wordings__new(clauses_from+1, clauses_to-1);
	wording TW = Wordings__new(speech_from, speech_to);

	if (Preform__parse_nt_against_word_range(quoted_text_NTM, TW, NULL, NULL) == FALSE) 
{
#line 867 "services/syntax-module/Chapter 3/Sentences.w"
	Sentences__syntax_problem(UnquotedDialogue_SYNERROR, W, sfsm->ref, 0);
	new = Node__new(UNKNOWN_NT);
	Node__set_text(new, W);
	SyntaxTree__graft_sentence(T, new);
	return;

}
#line 790 "services/syntax-module/Chapter 3/Sentences.w"
;

	new = Node__new(DIALOGUE_LINE_NT);
	Node__set_text(new, W);
	Annotations__write_int(new, dialogue_level_ANNOT,
		Lexer__indentation_level(Wordings__first_wn(W)));
	SyntaxTree__graft_sentence(T, new);
	parse_node *speaker = Node__new(DIALOGUE_SPEAKER_NT);
	Node__set_text(speaker, SW);
	parse_node *speech = Node__new(DIALOGUE_SPEECH_NT);
	Node__set_text(speech, TW);
	SyntaxTree__graft(T, speaker, new);
	SyntaxTree__graft(T, speech, new);
	if (Wordings__nonempty(CW))
		Sentences__add_dialogue_clauses(CW, T, new);
	return;

}
#line 724 "services/syntax-module/Chapter 3/Sentences.w"
;

}
#line 513 "services/syntax-module/Chapter 3/Sentences.w"
;
	
{
#line 561 "services/syntax-module/Chapter 3/Sentences.w"
	if ((sfsm->inside_rule_mode == FALSE)
		&& ((stop_character == '.') || (stop_character == '|'))
		&& (Preform__parse_nt_against_word_range(comma_divisible_sentence_NTM, W, NULL, NULL)))
		
{
#line 571 "services/syntax-module/Chapter 3/Sentences.w"
	int earliest_comma_position = Wordings__first_wn(W);
	
{
#line 585 "services/syntax-module/Chapter 3/Sentences.w"
	if (Preform__parse_nt_against_word_range(list_or_division_NTM, W, NULL, NULL)) {
		wording BW = GET_RW(list_or_division_NTM, 2);
		earliest_comma_position = Wordings__first_wn(BW);
	}

}
#line 572 "services/syntax-module/Chapter 3/Sentences.w"
;
	wording AW = EMPTY_WORDING, BW = EMPTY_WORDING;
	if (Preform__parse_nt_against_word_range(list_comma_division_NTM, Wordings__from(W, earliest_comma_position), NULL, NULL)) {
		AW = GET_RW(list_comma_division_NTM, 1);
		BW = GET_RW(list_comma_division_NTM, 2);
	}
	if (Wordings__nonempty(AW)) {
		Sentences__make_node(T, Wordings__up_to(W, Wordings__last_wn(AW)), ':'); 
		Sentences__make_node(T, BW, '.'); 
		return;
	}

}
#line 564 "services/syntax-module/Chapter 3/Sentences.w"
;

}
#line 514 "services/syntax-module/Chapter 3/Sentences.w"
;
	
{
#line 596 "services/syntax-module/Chapter 3/Sentences.w"
	new = Node__new(SENTENCE_NT);
	Node__set_text(new, W);
	SyntaxTree__graft_sentence(T, new);

}
#line 515 "services/syntax-module/Chapter 3/Sentences.w"
;

	
{
#line 636 "services/syntax-module/Chapter 3/Sentences.w"
	#ifdef list_node_type
	if (stop_character == ':') {
		if ((sfsm->inside_rule_mode) && (ControlStructures__detect(W))) {
			Node__set_type(new, list_entry_node_type);
			#ifdef CORE_MODULE
			Annotations__write_int(new, colon_block_command_ANNOT, TRUE);
			#endif
			sfsm->inside_rule_mode = TRUE;
			return;
		} else {
			Node__set_type(new, list_node_type);
			sfsm->inside_rule_mode = TRUE;
			return;
		}
	}
	#endif

}
#line 517 "services/syntax-module/Chapter 3/Sentences.w"
;
	if (sfsm->inside_rule_mode)
		
{
#line 657 "services/syntax-module/Chapter 3/Sentences.w"
	#ifdef list_node_type
	Node__set_type(new, list_entry_node_type);
	#endif
	if (stop_character != ';') sfsm->inside_rule_mode = FALSE;
	return;

}
#line 519 "services/syntax-module/Chapter 3/Sentences.w"

	else if (stop_character == ';') {
		Sentences__syntax_problem(UnexpectedSemicolon_SYNERROR, W, sfsm->ref, 0);
		stop_character = '.';
	}

	
	if (Preform__parse_nt_against_word_range(structural_sentence_NTM, W, NULL, NULL)) {
		if (most_recent_result == -1)
			
{
#line 689 "services/syntax-module/Chapter 3/Sentences.w"
	current_sentence = new;
	#ifdef LANGUAGE_ELEMENT_SYNTAX_CALLBACK
	LANGUAGE_ELEMENT_SYNTAX_CALLBACK(GET_RW(language_modifying_sentence_NTM, 1));
	#endif
	Annotations__write_int(new, language_element_ANNOT, TRUE);

}
#line 528 "services/syntax-module/Chapter 3/Sentences.w"

		else if (most_recent_result == -2) {
			
{
#line 698 "services/syntax-module/Chapter 3/Sentences.w"
	current_sentence = new;
	wording W = GET_RW(language_modifying_sentence_NTM, 1);
	TEMPORARY_TEXT(wd)
	WRITE_TO(wd, "%+W", Wordings__one_word(Wordings__first_wn(W)));
	LoadPreform__parse_text(wd);
	DISCARD_TEXT(wd)

}
#line 530 "services/syntax-module/Chapter 3/Sentences.w"

			Node__set_type(new, sfsm->nt); return;
		} else {
			Node__set_type(new, sfsm->nt);
			return;
		}
	}

	
{
#line 667 "services/syntax-module/Chapter 3/Sentences.w"
	if (begins_or_ends == 1) {
		Node__set_type(new, BEGINHERE_NT);
		Node__set_text(new, Wordings__trim_last_word(Wordings__trim_last_word(W)));
		#ifdef BEGIN_OR_END_HERE_SYNTAX_CALLBACK
		BEGIN_OR_END_HERE_SYNTAX_CALLBACK(new, sfsm->ref);
		#endif
		return;
	}
	if (begins_or_ends == -1) {
		Node__set_type(new, ENDHERE_NT);
		Node__set_text(new, Wordings__trim_last_word(Wordings__trim_last_word(W)));
		#ifdef BEGIN_OR_END_HERE_SYNTAX_CALLBACK
		BEGIN_OR_END_HERE_SYNTAX_CALLBACK(new, sfsm->ref);
		#endif
		return;
	}

}
#line 538 "services/syntax-module/Chapter 3/Sentences.w"
;

	
	#ifdef NEW_NONSTRUCTURAL_SENTENCE_SYNTAX_CALLBACK
	NEW_NONSTRUCTURAL_SENTENCE_SYNTAX_CALLBACK(new);
	#endif

}
#line 356 "services/syntax-module/Chapter 3/Sentences.w"
;
}

#line 359 "services/syntax-module/Chapter 3/Sentences.w"
int if_start_of_source_text_NTMR(wording W, int *X, void **XP) {

#line 503 "services/syntax-module/Chapter 3/Sentences.w"
	int w1 = Wordings__first_wn(W);
	while (w1 >= 0) {
		if (w1 == sfsm->main_source_start_wn) return TRUE;
		if (compare_word(w1-1, PARBREAK_V) == FALSE) { return FALSE;; }
		w1--;
	}
	return FALSE;;
}

#line 512 "services/syntax-module/Chapter 3/Sentences.w"
int list_or_division_NTMC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {
	*X = R[0];
	return TRUE;
}

#line 880 "services/syntax-module/Chapter 3/Sentences.w"
void Sentences__add_dialogue_clauses(wording CW, parse_node_tree *T, parse_node *new) {
	int start = Wordings__first_wn(CW), bl = 0;
	for (int i=Wordings__first_wn(CW); i<=Wordings__last_wn(CW); i++) {
		if (Lexer__word(i) == OPENBRACKET_V) bl++;
		if (Lexer__word(i) == CLOSEBRACKET_V) bl--;
		if ((bl == 0) &&
			((Lexer__word(i) == FULLSTOP_V) || (Lexer__word(i) == SEMICOLON_V))) {
			int a = start, b = i-1;
			
{
#line 902 "services/syntax-module/Chapter 3/Sentences.w"
	while ((a<b) &&
		(Lexer__word(a) == OPENBRACKET_V) && (Lexer__word(b) == CLOSEBRACKET_V))
		a++, b--;
	if ((Lexer__word(b) == FULLSTOP_V) || (Lexer__word(b) == SEMICOLON_V)) b--;
	if (b < a) {
		Sentences__syntax_problem(EmptyDialogueClause_SYNERROR, CW, sfsm->ref, 0);
		return;
	} else {
		wording W = Wordings__new(a, b);
		parse_node *clause = Node__new(DIALOGUE_CLAUSE_NT);
		Node__set_text(clause, W);
		SyntaxTree__graft(T, clause, new);
	}

}
#line 888 "services/syntax-module/Chapter 3/Sentences.w"
;
			start = i+1;
		}
		if (bl < 0) break;
	}
	if (bl != 0)
		Sentences__syntax_problem(MisbracketedDialogueClause_SYNERROR, CW, sfsm->ref, 0);
	else if (start <= Wordings__last_wn(CW)) {
		int a = start, b = Wordings__last_wn(CW);
		
{
#line 902 "services/syntax-module/Chapter 3/Sentences.w"
	while ((a<b) &&
		(Lexer__word(a) == OPENBRACKET_V) && (Lexer__word(b) == CLOSEBRACKET_V))
		a++, b--;
	if ((Lexer__word(b) == FULLSTOP_V) || (Lexer__word(b) == SEMICOLON_V)) b--;
	if (b < a) {
		Sentences__syntax_problem(EmptyDialogueClause_SYNERROR, CW, sfsm->ref, 0);
		return;
	} else {
		wording W = Wordings__new(a, b);
		parse_node *clause = Node__new(DIALOGUE_CLAUSE_NT);
		Node__set_text(clause, W);
		SyntaxTree__graft(T, clause, new);
	}

}
#line 897 "services/syntax-module/Chapter 3/Sentences.w"
;
	}
}

#line 922 "services/syntax-module/Chapter 3/Sentences.w"
void Sentences__syntax_problem(int err_no, wording W, void *ref, int k) {
	#ifdef PROBLEM_SYNTAX_CALLBACK
	PROBLEM_SYNTAX_CALLBACK(err_no, W, ref, k);
	#endif
	#ifndef PROBLEM_SYNTAX_CALLBACK
	TEMPORARY_TEXT(text)
	WRITE_TO(text, "%+W", W);
	switch (err_no) {
		case UnexpectedSemicolon_SYNERROR:
			Errors__with_text("unexpected semicolon in sentence: %S", text);
			break;
		case ParaEndsInColon_SYNERROR:
			Errors__with_text("paragraph ends with a colon: %S", text);
			break;
		case SentenceEndsInColon_SYNERROR:
			Errors__with_text("paragraph ends with a colon and full stop: %S", text);
			break;
		case SentenceEndsInSemicolon_SYNERROR:
			Errors__with_text("paragraph ends with a semicolon and full stop: %S", text);
			break;
		case SemicolonAfterColon_SYNERROR:
			Errors__with_text("paragraph ends with a colon and semicolon: %S", text);
			break;
		case SemicolonAfterStop_SYNERROR:
			Errors__with_text("paragraph ends with a full stop and semicolon: %S", text);
			break;
		case ExtNoBeginsHere_SYNERROR:
			Errors__nowhere("extension has no beginning");
			break;
		case ExtNoEndsHere_SYNERROR:
			Errors__nowhere("extension has no end");
			break;
		case ExtSpuriouslyContinues_SYNERROR:
			Errors__with_text("extension continues after end: %S", text);
			break;
		case HeadingOverLine_SYNERROR:
			Errors__with_text("heading contains a line break: %S", text);
			break;
		case HeadingStopsBeforeEndOfLine_SYNERROR:
			Errors__with_text("heading stops before end of line: %S", text);
			break;
	}
	DISCARD_TEXT(text)
	#endif
}
