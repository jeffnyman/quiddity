/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 14 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
void BytecodeModule__start(void) {
	
{
#line 34 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
	Memory__reason_name(INTER_SYMBOLS_MREASON, "inter symbols storage");
	Memory__reason_name(INTER_BYTECODE_MREASON, "inter bytecode storage");
	Memory__reason_name(INTER_LINKS_MREASON, "inter links storage");
	Memory__reason_name(TREE_LIST_MREASON, "inter tree location list storage");

}
#line 15 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
;
	
{
#line 40 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
	Writers__register_writer('t', &TextualInter__writer);
	Writers__register_writer('F', &InterInstruction__instruction_writer);

}
#line 16 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
;
	
{
#line 53 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
	Log__declare_aspect(INTER_MEMORY_DA, U"inter memory usage", FALSE, FALSE);
	Log__declare_aspect(INTER_FILE_READ_DA, U"intermediate file reading", FALSE, FALSE);
	Log__declare_aspect(INTER_BINARY_DA, U"inter binary", FALSE, FALSE);
	Log__declare_aspect(INTER_SYMBOLS_DA, U"inter symbols", FALSE, FALSE);
	Log__declare_aspect(INTER_CONNECTORS_DA, U"inter connectors", FALSE, FALSE);
	Log__declare_aspect(CONSTANT_DEPTH_CALCULATION_DA, U"constant depth calculation", FALSE, FALSE);

}
#line 17 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
;
	
{
#line 61 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
	Writers__register_logger('3', InterSymbol__log);
	Writers__register_logger('4', InterSymbolsTable__log);
	Writers__register_logger('5', InterBookmark__log);
	Writers__register_logger('6', InterPackage__log);

}
#line 18 "inter/bytecode-module/Chapter 1/Bytecode Module.w"
;

	InterInstruction__create_language();
	InterTypes__initialise_constructors();
}
void BytecodeModule__end(void) {
}

#line 72 "inter/bytecode-module/Chapter 1/The Inter Version.w"
semantic_version_number InterVersion__current(void) {
	semantic_version_number V = VersionNumbers__from_text(TL_IS_5165);
	if (VersionNumbers__is_null(V)) internal_error("malformed version number");
	return V;
}

#line 78 "inter/bytecode-module/Chapter 1/The Inter Version.w"
int InterVersion__check_readable(semantic_version_number file_version) {
	return VersionNumberRanges__in_range(
		InterVersion__current(),
		VersionNumberRanges__compatibility_range(file_version));
}

#line 88 "inter/bytecode-module/Chapter 1/The Inter Version.w"
void InterVersion__to_three_words(unsigned int *w1, unsigned int *w2, unsigned int *w3) {
	semantic_version_number V = InterVersion__current();
	*w1 = (unsigned int) V.version_numbers[0];
	*w2 = (unsigned int) V.version_numbers[1];
	*w3 = (unsigned int) V.version_numbers[2];
}

#line 95 "inter/bytecode-module/Chapter 1/The Inter Version.w"
semantic_version_number InterVersion__from_three_words(unsigned int w1, unsigned int w2,
	unsigned int w3) {
	TEMPORARY_TEXT(textual)
	WRITE_TO(textual, "%d.%d.%d", w1, w2, w3);
	semantic_version_number V = VersionNumbers__from_text(textual);
	DISCARD_TEXT(textual)
	return V;
}

#line 27 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree *InterTree__new(void) {
	inter_tree *I = CREATE(inter_tree);
	I->housed = InterWarehouse__new();
	
{
#line 55 "inter/bytecode-module/Chapter 2/Inter Trees.w"
	inter_ti N = InterWarehouse__create_symbols_table(I->housed);
	inter_symbols_table *globals = InterWarehouse__get_symbols_table(I->housed, N);
	inter_ti root_package_ID = InterWarehouse__create_package(I->housed, I);
	I->root_package = InterWarehouse__get_package(I->housed, root_package_ID);
	I->root_node = Inode__new_root_node(I->housed, I);
	I->root_package->package_head = I->root_node;
	InterPackage__mark_as_a_root_package(I->root_package);
	InterPackage__set_scope(I->root_package, globals);
	I->root_node->package = I->root_package;
	InterWarehouse__set_symbols_table_owner(I->housed, N, I->root_package);

}
#line 30 "inter/bytecode-module/Chapter 2/Inter Trees.w"
;
	I->history_bits = 0;
	I->blame_errors_on_this_file = NULL;
	I->cross_referencing_suspended = FALSE;
	InterTree__set_history(I, CREATED_ITHBIT);
	BuildingModule__clear_data(I);
	return I;
}

#line 67 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_package *InterTree__root_package(inter_tree *I) {
	if (I) return I->root_package;
	return NULL;
}

#line 72 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_symbols_table *InterTree__global_scope(inter_tree *I) {
	return InterPackage__scope(I->root_package);
}

#line 76 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_warehouse *InterTree__warehouse(inter_tree *I) {
	return I->housed;
}

#line 86 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__previous(inter_tree_node *F) {
	if (F == NULL) return NULL;
	return F->previous_itn;
}

#line 91 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__next(inter_tree_node *F) {
	if (F == NULL) return NULL;
	return F->next_itn;
}

#line 96 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__first_child(inter_tree_node *F) {
	if (F == NULL) return NULL;
	return F->first_child_itn;
}

#line 101 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__second_child(inter_tree_node *P) {
	if (P == NULL) return NULL;
	P = P->first_child_itn;
	if (P == NULL) return NULL;
	return P->next_itn;
}

#line 108 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__third_child(inter_tree_node *P) {
	if (P == NULL) return NULL;
	P = P->first_child_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	return P->next_itn;
}

#line 117 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__fourth_child(inter_tree_node *P) {
	if (P == NULL) return NULL;
	P = P->first_child_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	return P->next_itn;
}

#line 128 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__fifth_child(inter_tree_node *P) {
	if (P == NULL) return NULL;
	P = P->first_child_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	return P->next_itn;
}

#line 141 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__sixth_child(inter_tree_node *P) {
	if (P == NULL) return NULL;
	P = P->first_child_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	return P->next_itn;
}

#line 156 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__seventh_child(inter_tree_node *P) {
	if (P == NULL) return NULL;
	P = P->first_child_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	P = P->next_itn;
	if (P == NULL) return NULL;
	return P->next_itn;
}

#line 173 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__last_child(inter_tree_node *F) {
	if (F == NULL) return NULL;
	return F->last_child_itn;
}

#line 178 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_tree_node *InterTree__parent(inter_tree_node *F) {
	if (F == NULL) return NULL;
	return F->parent_itn;
}

#line 207 "inter/bytecode-module/Chapter 2/Inter Trees.w"
void InterTree__traverse_root_only(inter_tree *from,
	void (*visitor)(inter_tree *, inter_tree_node *, void *),
	void *state, int filter) {
	PROTECTED_LOOP_THROUGH_INTER_CHILDREN(P, from->root_node) {
		if ((filter == 0) ||
			((filter > 0) && (Inode__is(P, (inter_ti) filter))) ||
			((filter < 0) && (Inode__isnt(P, (inter_ti) -filter))))
			(*visitor)(from, P, state);
	}
}

#line 226 "inter/bytecode-module/Chapter 2/Inter Trees.w"
void InterTree__traverse(inter_tree *from,
	void (*visitor)(inter_tree *, inter_tree_node *, void *),
	void *state, inter_package *mp, int filter) {
	if (mp == NULL) mp = LargeScale__main_package_if_it_exists(from);
	if (mp) {
		inter_tree_node *D = InterPackage__head(mp);
		if ((filter == 0) ||
			((filter > 0) && (Inode__is(D, (inter_ti) filter))) ||
			((filter < 0) && (Inode__isnt(D, (inter_ti) -filter))))
			(*visitor)(from, D, state);
		InterTree__traverse_r(from, D, visitor, state, filter);
	}
}
void InterTree__traverse_r(inter_tree *from, inter_tree_node *P,
	void (*visitor)(inter_tree *, inter_tree_node *, void *),
	void *state, int filter) {
	PROTECTED_LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if ((filter == 0) ||
			((filter > 0) && (Inode__is(C, (inter_ti) filter))) ||
			((filter < 0) && (Inode__isnt(C, (inter_ti) -filter))))
			(*visitor)(from, C, state);
		InterTree__traverse_r(from, C, visitor, state, filter);
	}
}

#line 266 "inter/bytecode-module/Chapter 2/Inter Trees.w"
int InterTree__no_subpackages(inter_package *pack, text_stream *ptype) {
	int N = 0;
	if (pack) {
		inter_package *entry;
		LOOP_THROUGH_SUBPACKAGES(entry, pack, ptype) N++;
	}
	return N;
}

#line 291 "inter/bytecode-module/Chapter 2/Inter Trees.w"
void InterTree__set_history(inter_tree *I, int bit) {
	I->history_bits |= (1 << bit);
}

#line 295 "inter/bytecode-module/Chapter 2/Inter Trees.w"
int InterTree__test_history(inter_tree *I, int bit) {
	if (I->history_bits & (1 << bit)) return TRUE;
	return FALSE;
}

#line 319 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_ti InterTree__eloc_to_origin_word(inter_tree *tree, inter_error_location *eloc) {
	if (eloc) {
		if (eloc->error_interb) {
			tree->blame_errors_on_this_file = eloc->error_interb;
			inter_ti w = (inter_ti) (INTER_ERROR_ORIGIN_OFFSET + eloc->error_offset);
			if (w & 0x80000000) w = 0;
			return w;
		}
		if (eloc->error_tfp) {
			tree->blame_errors_on_this_file = eloc->error_tfp->text_file_filename;
			return (inter_ti) (eloc->error_tfp->line_count);
		}
	}
	return 0;
}

#line 346 "inter/bytecode-module/Chapter 2/Inter Trees.w"
inter_error_location *InterTree__origin_word_to_eloc(inter_tree *tree, inter_ti C) {
	if ((tree) && (tree->blame_errors_on_this_file)) {
		inter_error_stash *stash = CREATE(inter_error_stash);
		stash->stashed_tfp = TextFiles__nowhere();
		if (C < INTER_ERROR_ORIGIN_OFFSET) {
			text_file_position *tfp = &(stash->stashed_tfp);
			tfp->text_file_filename = tree->blame_errors_on_this_file;
			tfp->line_count = (int) C;
			stash->stashed_eloc =
				InterErrors__file_location(NULL, tfp);
		} else {
			stash->stashed_eloc =
				InterErrors__interb_location(tree->blame_errors_on_this_file,
					(size_t) (C - INTER_ERROR_ORIGIN_OFFSET));
		}
		return &(stash->stashed_eloc);
	}
	return NULL;
}

#line 53 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_node(inter_warehouse *warehouse, inter_tree *I,
	int n, inter_error_location *eloc, inter_package *owner) {
	if (warehouse == NULL) internal_error("no warehouse");
	if (I == NULL) internal_error("no tree supplied");
	warehouse_floor_space W = InterWarehouse__make_floor_space(warehouse, n);
	inter_tree_node *itn = CREATE(inter_tree_node);
	itn->tree = I;
	itn->package = owner;
	itn->parent_itn = NULL;
	itn->first_child_itn = NULL;
	itn->last_child_itn = NULL;
	itn->previous_itn = NULL;
	itn->next_itn = NULL;
	itn->W = W;
	if (eloc) Inode__attach_error_location(itn, eloc);
	return itn;
}

#line 79 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_root_node(inter_warehouse *warehouse, inter_tree *I) {
	inter_tree_node *P = Inode__new_node(warehouse, I, 2, NULL, NULL);
	P->W.instruction[ID_IFLD] = (inter_ti) NOP_IST;
	P->W.instruction[LEVEL_IFLD] = 0;
	return P;
}

#line 106 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_0_data_fields(inter_bookmark *IBM, int S,
	inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 2,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	return P;
}

#line 116 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_1_data_field(inter_bookmark *IBM, int S,
	inter_ti V, inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 3,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V;
	return P;
}

#line 127 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_2_data_fields(inter_bookmark *IBM, int S,
	inter_ti V1, inter_ti V2, inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 4,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V1;
	P->W.instruction[DATA_IFLD + 1] = V2;
	return P;
}

#line 139 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_3_data_fields(inter_bookmark *IBM, int S,
	inter_ti V1, inter_ti V2, inter_ti V3, inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 5,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V1;
	P->W.instruction[DATA_IFLD + 1] = V2;
	P->W.instruction[DATA_IFLD + 2] = V3;
	return P;
}

#line 152 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_4_data_fields(inter_bookmark *IBM, int S,
	inter_ti V1, inter_ti V2, inter_ti V3, inter_ti V4, inter_error_location *eloc,
	inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 6,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V1;
	P->W.instruction[DATA_IFLD + 1] = V2;
	P->W.instruction[DATA_IFLD + 2] = V3;
	P->W.instruction[DATA_IFLD + 3] = V4;
	return P;
}

#line 167 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_5_data_fields(inter_bookmark *IBM, int S,
	inter_ti V1, inter_ti V2, inter_ti V3, inter_ti V4, inter_ti V5,
	inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 7,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V1;
	P->W.instruction[DATA_IFLD + 1] = V2;
	P->W.instruction[DATA_IFLD + 2] = V3;
	P->W.instruction[DATA_IFLD + 3] = V4;
	P->W.instruction[DATA_IFLD + 4] = V5;
	return P;
}

#line 183 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_6_data_fields(inter_bookmark *IBM, int S,
	inter_ti V1, inter_ti V2, inter_ti V3, inter_ti V4, inter_ti V5, inter_ti V6,
	inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 8,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V1;
	P->W.instruction[DATA_IFLD + 1] = V2;
	P->W.instruction[DATA_IFLD + 2] = V3;
	P->W.instruction[DATA_IFLD + 3] = V4;
	P->W.instruction[DATA_IFLD + 4] = V5;
	P->W.instruction[DATA_IFLD + 5] = V6;
	return P;
}

#line 200 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_7_data_fields(inter_bookmark *IBM, int S,
	inter_ti V1, inter_ti V2, inter_ti V3, inter_ti V4, inter_ti V5, inter_ti V6,
	inter_ti V7, inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 9,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V1;
	P->W.instruction[DATA_IFLD + 1] = V2;
	P->W.instruction[DATA_IFLD + 2] = V3;
	P->W.instruction[DATA_IFLD + 3] = V4;
	P->W.instruction[DATA_IFLD + 4] = V5;
	P->W.instruction[DATA_IFLD + 5] = V6;
	P->W.instruction[DATA_IFLD + 6] = V7;
	return P;
}

#line 218 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree_node *Inode__new_with_8_data_fields(inter_bookmark *IBM, int S,
	inter_ti V1, inter_ti V2, inter_ti V3, inter_ti V4, inter_ti V5, inter_ti V6,
		inter_ti V7, inter_ti V8, inter_error_location *eloc, inter_ti level) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_tree_node *P = Inode__new_node(InterTree__warehouse(I), I, 10,
		eloc, InterBookmark__package(IBM));
	P->W.instruction[ID_IFLD] = (inter_ti) S;
	P->W.instruction[LEVEL_IFLD] = level;
	P->W.instruction[DATA_IFLD] = V1;
	P->W.instruction[DATA_IFLD + 1] = V2;
	P->W.instruction[DATA_IFLD + 2] = V3;
	P->W.instruction[DATA_IFLD + 3] = V4;
	P->W.instruction[DATA_IFLD + 4] = V5;
	P->W.instruction[DATA_IFLD + 5] = V6;
	P->W.instruction[DATA_IFLD + 6] = V7;
	P->W.instruction[DATA_IFLD + 7] = V8;
	return P;
}

#line 240 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_package *Inode__get_package(inter_tree_node *F) {
	if (F) return F->package;
	return NULL;
}

#line 245 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_tree *Inode__tree(inter_tree_node *F) {
	if (F) return F->tree;
	return NULL;
}

#line 250 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_symbols_table *Inode__globals(inter_tree_node *F) {
	if (F) return InterTree__global_scope(Inode__tree(F));
	return NULL;
}

#line 255 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_warehouse *Inode__warehouse(inter_tree_node *F) {
	if (F == NULL) return NULL;
	return F->W.in_room->owning_warehouse;
}

#line 302 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_error_location *Inode__get_error_location(inter_tree_node *F) {
	if (F == NULL) return NULL;
	inter_ti L = (Inode__get_preframe(F, PREFRAME_ORIGIN_AND_VFLAG)) & 0x7fffffff;
	return InterTree__origin_word_to_eloc(Inode__tree(F), L);
}

#line 308 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
void Inode__attach_error_location(inter_tree_node *F, inter_error_location *eloc) {
	inter_ti val = InterTree__eloc_to_origin_word(Inode__tree(F), eloc);
	if ((Inode__get_preframe(F, PREFRAME_ORIGIN_AND_VFLAG)) & 0x80000000)
		val |= 0x80000000;
	Inode__set_preframe(F, PREFRAME_ORIGIN_AND_VFLAG, val);
}

#line 318 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
int Inode__get_vflag(inter_tree_node *F) {
	return ((Inode__get_preframe(F, PREFRAME_ORIGIN_AND_VFLAG)) & 0x80000000)?TRUE:FALSE;
}

#line 322 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
void Inode__set_vflag(inter_tree_node *F) {
	Inode__set_preframe(F, PREFRAME_ORIGIN_AND_VFLAG,
		(Inode__get_preframe(F, PREFRAME_ORIGIN_AND_VFLAG)) | 0x80000000);
}

#line 330 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_ti Inode__get_preframe(inter_tree_node *F, int at) {
	if (F == NULL) return 0;
	return F->W.in_room->bytecode[F->W.index + at];
}

#line 335 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
void Inode__set_preframe(inter_tree_node *F, int at, inter_ti V) {
	if (F) F->W.in_room->bytecode[F->W.index + at] = V;
}

#line 359 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
void Inode__extend_instruction_by(inter_tree_node *F, inter_ti by) {
	if (by > 0) F->W = InterWarehouse__enlarge_floor_space(F->W, by);
}

#line 366 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
int Inode__is(inter_tree_node *P, inter_ti construct_ID) {
	if (P == NULL) return FALSE;
	if (P->W.instruction[ID_IFLD] == construct_ID) return TRUE;
	return FALSE;
}

#line 372 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
int Inode__isnt(inter_tree_node *P, inter_ti construct_ID) {
	if (P == NULL) return TRUE;
	if (P->W.instruction[ID_IFLD] == construct_ID) return FALSE;
	return TRUE;
}

#line 378 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_ti Inode__get_construct_ID(inter_tree_node *P) {
	if (P == NULL) return 0;
	return P->W.instruction[ID_IFLD];
}

#line 383 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
int Inode__get_level(inter_tree_node *P) {
	if (P == NULL) return 0;
	return (int) P->W.instruction[LEVEL_IFLD];
}

#line 388 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
void Inode__set_level(inter_tree_node *P, int L) {
	if (P == NULL) internal_error("no node");
	P->W.instruction[LEVEL_IFLD] = (inter_ti) L;
}

#line 409 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_symbols_table *Inode__ID_to_symbols_table(inter_tree_node *F, inter_ti ID) {
	return InterWarehouse__get_symbols_table(Inode__warehouse(F), ID);
}

#line 413 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
text_stream *Inode__ID_to_text(inter_tree_node *F, inter_ti ID) {
	return InterWarehouse__get_text(Inode__warehouse(F), ID);
}

#line 417 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_package *Inode__ID_to_package(inter_tree_node *F, inter_ti ID) {
	if (ID == 0) return NULL;
	return InterWarehouse__get_package(Inode__warehouse(F), ID);
}

#line 422 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_node_list *Inode__ID_to_frame_list(inter_tree_node *F, inter_ti N) {
	return InterWarehouse__get_node_list(Inode__warehouse(F), N);
}

#line 431 "inter/bytecode-module/Chapter 2/Inter Nodes.w"
inter_error_message *Inode__error(inter_tree_node *F, text_stream *err, text_stream *quote) {
	inter_error_message *iem = CREATE(inter_error_message);
	inter_error_location *eloc = Inode__get_error_location(F);
	if (eloc)
		iem->error_at = *eloc;
	else
		iem->error_at = InterErrors__file_location(NULL, NULL);
	iem->error_body = err;
	iem->error_quote = quote;
	return iem;
}

#line 44 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__snapshot(inter_bookmark *IBM) {
	return *IBM;
}

#line 51 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__shifted(inter_bookmark *IBM, int new_placement) {
	inter_bookmark new_IBM = InterBookmark__snapshot(IBM);
	new_IBM.placement_wrt_R = new_placement;
	return new_IBM;
}

#line 61 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__at_start_of_this_repository(inter_tree *I) {
	return InterBookmark__after_this_node(I->root_node);
}

#line 65 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__after_this_node(inter_tree_node *D) {
	return InterBookmark__new(D, AFTER_NODEPLACEMENT);
}

#line 69 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__at_end_of_root(inter_tree *I) {
	return InterBookmark__last_child_of(I->root_node);
}

#line 73 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__at_end_of_this_package(inter_package *pack) {
	if (pack == NULL) internal_error("no package supplied");
	return InterBookmark__last_child_of(InterPackage__head(pack));
}

#line 78 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__last_child_of(inter_tree_node *D) {
	return InterBookmark__new(D, AS_LAST_CHILD_OF_NODEPLACEMENT);
}

#line 82 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__immediately_after(inter_tree_node *D) {
	return InterBookmark__new(D, IMMEDIATELY_AFTER_NODEPLACEMENT);
}

#line 86 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__first_child_of(inter_tree_node *D) {
	return InterBookmark__new(D, AS_FIRST_CHILD_OF_NODEPLACEMENT);
}

#line 90 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_bookmark InterBookmark__new(inter_tree_node *D, int placement) {
	if (D == NULL) internal_error("no node in bookmark");
	inter_bookmark IBM;
	IBM.R = D;
	IBM.placement_wrt_R = placement;
	return IBM;
}

#line 102 "inter/bytecode-module/Chapter 2/Bookmarks.w"
void InterBookmark__move_into_package(inter_bookmark *IBM, inter_package *P) {
	if (IBM == NULL) internal_error("no bookmark supplied");
	if (P == NULL) internal_error("invalid package supplied");
	inter_tree_node *D = InterPackage__head(P);
	if (D == NULL) D = InterPackage__tree(P)->root_node;
	if (InterTree__last_child(D)) {
		IBM->R = InterTree__last_child(D);
		IBM->placement_wrt_R = AFTER_NODEPLACEMENT;
	} else {
		IBM->R = D;
		IBM->placement_wrt_R = AS_FIRST_CHILD_OF_NODEPLACEMENT;
	}
}

#line 122 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_package *InterBookmark__package(inter_bookmark *IBM) {
	if (IBM == NULL) return NULL;
	inter_package *pack = IBM->R->package;
	if ((IBM->placement_wrt_R == AS_FIRST_CHILD_OF_NODEPLACEMENT) ||
		(IBM->placement_wrt_R == AS_LAST_CHILD_OF_NODEPLACEMENT)) {
		inter_package *R_defined = PackageInstruction__at_this_head(IBM->R);
		if (R_defined) pack = R_defined;
	}
	return pack;
}

#line 136 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_tree *InterBookmark__tree(inter_bookmark *IBM) {
	if (IBM == NULL) return NULL;
	return IBM->R->tree;
}

#line 141 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_warehouse *InterBookmark__warehouse(inter_bookmark *IBM) {
	return InterTree__warehouse(InterBookmark__tree(IBM));
}

#line 145 "inter/bytecode-module/Chapter 2/Bookmarks.w"
int InterBookmark__baseline(inter_bookmark *IBM) {
	inter_package *pack = InterBookmark__package(IBM);
	if (pack) return InterPackage__baseline(pack);
	return 0;
}

#line 151 "inter/bytecode-module/Chapter 2/Bookmarks.w"
inter_symbols_table *InterBookmark__scope(inter_bookmark *IBM) {
	inter_package *pack = InterBookmark__package(IBM);
	if (pack) return InterPackage__scope(pack);
	return InterTree__global_scope(InterBookmark__tree(IBM));
}

#line 160 "inter/bytecode-module/Chapter 2/Bookmarks.w"
void InterBookmark__log(OUTPUT_STREAM, void *virs) {
	inter_bookmark *IBM = (inter_bookmark *) virs;
	if (IBM == NULL) WRITE("<null-bookmark>");
	else {
		LOG("<");
		switch (IBM->placement_wrt_R) {
			case BEFORE_NODEPLACEMENT: WRITE("before:"); break;
			case AFTER_NODEPLACEMENT: WRITE("after:"); break;
			case IMMEDIATELY_AFTER_NODEPLACEMENT: WRITE("immediately-after:"); break;
			case AS_FIRST_CHILD_OF_NODEPLACEMENT: WRITE("first-child:"); break;
			case AS_LAST_CHILD_OF_NODEPLACEMENT: WRITE("last-child:"); break;
			default: WRITE("?:"); break;
		}
		if (IBM->R) WRITE("%d", IBM->R->W.index); else WRITE("<NO-NODE>");
		LOG("(%d)>", InterBookmark__baseline(IBM));
	}
}

#line 21 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__remove(inter_tree_node *C) {
	
{
#line 47 "inter/bytecode-module/Chapter 2/Node Placement.w"
	inter_tree_node *OP = InterTree__parent(C);
	if (OP) {
		if (InterTree__first_child(OP) == C)
			NodePlacement__set_first_child_UNSAFE(OP, InterTree__next(C));
		if (InterTree__last_child(OP) == C)
			NodePlacement__set_last_child_UNSAFE(OP, InterTree__previous(C));
	}
	inter_tree_node *OB = InterTree__previous(C);
	inter_tree_node *OD = InterTree__next(C);
	if (OB) {
		NodePlacement__set_next_UNSAFE(OB, OD);
	}
	if (OD) {
		NodePlacement__set_previous_UNSAFE(OD, OB);
	}
	NodePlacement__set_parent_UNSAFE(C, NULL);
	NodePlacement__set_previous_UNSAFE(C, NULL);
	NodePlacement__set_next_UNSAFE(C, NULL);

}
#line 22 "inter/bytecode-module/Chapter 2/Node Placement.w"
;
}

#line 25 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__move_to(inter_tree_node *C, inter_bookmark IBM) {
	
{
#line 47 "inter/bytecode-module/Chapter 2/Node Placement.w"
	inter_tree_node *OP = InterTree__parent(C);
	if (OP) {
		if (InterTree__first_child(OP) == C)
			NodePlacement__set_first_child_UNSAFE(OP, InterTree__next(C));
		if (InterTree__last_child(OP) == C)
			NodePlacement__set_last_child_UNSAFE(OP, InterTree__previous(C));
	}
	inter_tree_node *OB = InterTree__previous(C);
	inter_tree_node *OD = InterTree__next(C);
	if (OB) {
		NodePlacement__set_next_UNSAFE(OB, OD);
	}
	if (OD) {
		NodePlacement__set_previous_UNSAFE(OD, OB);
	}
	NodePlacement__set_parent_UNSAFE(C, NULL);
	NodePlacement__set_previous_UNSAFE(C, NULL);
	NodePlacement__set_next_UNSAFE(C, NULL);

}
#line 26 "inter/bytecode-module/Chapter 2/Node Placement.w"
;
	switch (IBM.placement_wrt_R) {
		case AS_FIRST_CHILD_OF_NODEPLACEMENT:
			
{
#line 67 "inter/bytecode-module/Chapter 2/Node Placement.w"
	NodePlacement__set_parent_UNSAFE(C, IBM.R);
	inter_tree_node *D = InterTree__first_child(IBM.R);
	if (D == NULL) {
		NodePlacement__set_last_child_UNSAFE(IBM.R, C);
		NodePlacement__set_next_UNSAFE(C, NULL);
	} else {
		NodePlacement__set_previous_UNSAFE(D, C);
		NodePlacement__set_next_UNSAFE(C, D);
	}
	NodePlacement__set_first_child_UNSAFE(IBM.R, C);

}
#line 29 "inter/bytecode-module/Chapter 2/Node Placement.w"
;
			break;
		case AS_LAST_CHILD_OF_NODEPLACEMENT:
			
{
#line 79 "inter/bytecode-module/Chapter 2/Node Placement.w"
	NodePlacement__set_parent_UNSAFE(C, IBM.R);
	inter_tree_node *B = InterTree__last_child(IBM.R);
	if (B == NULL) {
		NodePlacement__set_first_child_UNSAFE(IBM.R, C);
		NodePlacement__set_previous_UNSAFE(C, NULL);
	} else {
		NodePlacement__set_next_UNSAFE(B, C);
		NodePlacement__set_previous_UNSAFE(C, B);
	}
	NodePlacement__set_last_child_UNSAFE(IBM.R, C);

}
#line 32 "inter/bytecode-module/Chapter 2/Node Placement.w"
;
			break;
		case AFTER_NODEPLACEMENT:
		case IMMEDIATELY_AFTER_NODEPLACEMENT:
			
{
#line 91 "inter/bytecode-module/Chapter 2/Node Placement.w"
	inter_tree_node *P = InterTree__parent(IBM.R);
	if (P == NULL) internal_error("can't move C before R when R is nowhere");
	NodePlacement__set_parent_UNSAFE(C, P);
	if (InterTree__last_child(P) == IBM.R)
		NodePlacement__set_last_child_UNSAFE(P, C);
	else {
		inter_tree_node *D = InterTree__next(IBM.R);
		if (D == NULL) internal_error("inter tree broken");
		NodePlacement__set_next_UNSAFE(C, D);
		NodePlacement__set_previous_UNSAFE(D, C);
	}
	NodePlacement__set_next_UNSAFE(IBM.R, C);
	NodePlacement__set_previous_UNSAFE(C, IBM.R);

}
#line 36 "inter/bytecode-module/Chapter 2/Node Placement.w"
;
			break;
		case BEFORE_NODEPLACEMENT:
			
{
#line 106 "inter/bytecode-module/Chapter 2/Node Placement.w"
	inter_tree_node *P = InterTree__parent(IBM.R);
	if (P == NULL) internal_error("can't move C before R when R is nowhere");
	NodePlacement__set_parent_UNSAFE(C, P);
	if (InterTree__first_child(P) == IBM.R)
		NodePlacement__set_first_child_UNSAFE(P, C);
	else {
		inter_tree_node *B = InterTree__previous(IBM.R);
		if (B == NULL) internal_error("inter tree broken");
		NodePlacement__set_previous_UNSAFE(C, B);
		NodePlacement__set_next_UNSAFE(B, C);
	}
	NodePlacement__set_next_UNSAFE(C, IBM.R);
	NodePlacement__set_previous_UNSAFE(IBM.R, C);

}
#line 39 "inter/bytecode-module/Chapter 2/Node Placement.w"
;
			break;
		default:
			internal_error("unimplemented");
	}
}

#line 124 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__set_previous_UNSAFE(inter_tree_node *C, inter_tree_node *V) {
	if (C) C->previous_itn = V;
}

#line 128 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__set_next_UNSAFE(inter_tree_node *C, inter_tree_node *V) {
	if (C) C->next_itn = V;
}

#line 132 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__set_first_child_UNSAFE(inter_tree_node *C, inter_tree_node *V) {
	if (C) C->first_child_itn = V;
}

#line 136 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__set_last_child_UNSAFE(inter_tree_node *C, inter_tree_node *V) {
	if (C) C->last_child_itn = V;
}

#line 140 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__set_parent_UNSAFE(inter_tree_node *C, inter_tree_node *V) {
	if (C) C->parent_itn = V;
}

#line 215 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__move_to_moving_bookmark(inter_tree_node *C, inter_bookmark *IBM) {
	if (C == NULL) internal_error("no node to insert");
	if (IBM == NULL) internal_error("nowhere to insert");
	NodePlacement__move_to(C, NodePlacement__to_position(C, InterBookmark__snapshot(IBM)));
	if (IBM->placement_wrt_R != BEFORE_NODEPLACEMENT) {
		IBM->R = C;
		IBM->placement_wrt_R = AFTER_NODEPLACEMENT;
	}
}

#line 225 "inter/bytecode-module/Chapter 2/Node Placement.w"
inter_bookmark NodePlacement__to_position(inter_tree_node *C, inter_bookmark IBM) {
	if (InterTree__parent(IBM.R) == NULL)
		return InterBookmark__at_end_of_root(InterBookmark__tree(&IBM));

	if ((IBM.placement_wrt_R == AFTER_NODEPLACEMENT) ||
		(IBM.placement_wrt_R == IMMEDIATELY_AFTER_NODEPLACEMENT))
		
{
#line 237 "inter/bytecode-module/Chapter 2/Node Placement.w"
	inter_tree_node *R = IBM.R;
	inter_ti C_level = (inter_ti) Inode__get_level(C);
	inter_ti R_level = (inter_ti) Inode__get_level(R);
	while (C_level < R_level) {
		R = InterTree__parent(R);
		R_level--;
		if (R == NULL) internal_error("bubbled up out of tree");
	}
	if (C_level == R_level) {
		return InterBookmark__after_this_node(R);
	} else if (C_level == R_level + 1) {
		if (IBM.placement_wrt_R == IMMEDIATELY_AFTER_NODEPLACEMENT)
			return InterBookmark__first_child_of(R);
		else
			return InterBookmark__last_child_of(R);
	} else {
		WRITE_TO(STDERR, "C level: %d, R level: %d\n", C_level, R_level);
		InterErrors__backtrace(STDERR, R);
		internal_error("bubbled down off of tree"); 
	}

}
#line 231 "inter/bytecode-module/Chapter 2/Node Placement.w"


	return IBM;
}

#line 263 "inter/bytecode-module/Chapter 2/Node Placement.w"
void NodePlacement__set_levels(inter_tree_node *P, int L) {
	Inode__set_level(P, L);
	LOOP_THROUGH_INTER_CHILDREN(C, P)
		NodePlacement__set_levels(C, L+1);
}

#line 43 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_warehouse *the_only_warehouse = NULL;

#line 45 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_warehouse *InterWarehouse__new(void) {
	if (the_only_warehouse == NULL) {
		inter_warehouse *warehouse = CREATE(inter_warehouse);

		warehouse->first_room = NULL;
		warehouse->last_room = NULL;

		warehouse->next_free_resource_ID = 1;
		warehouse->stored_resources = NULL;
		warehouse->resources_capacity = 0;

		the_only_warehouse = warehouse;
	}
	return the_only_warehouse;
}

#line 79 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_resource(inter_warehouse *warehouse) {
	if (warehouse->next_free_resource_ID >= warehouse->resources_capacity)
		
{
#line 89 "inter/bytecode-module/Chapter 2/The Warehouse.w"
	inter_ti new_size = 128;
	while (new_size < 2*warehouse->resources_capacity) new_size = 2*new_size;

	LOGIF(INTER_MEMORY, "Giving warehouse %d resource list of size %d (up from %d)\n",
		warehouse->allocation_id, new_size, warehouse->resources_capacity);

	inter_warehouse_resource *storage = (inter_warehouse_resource *)
		Memory__calloc((int) new_size, sizeof(inter_warehouse_resource), INTER_LINKS_MREASON);
	inter_warehouse_resource *old = warehouse->stored_resources;
	for (inter_ti i=0; i<warehouse->resources_capacity; i++) storage[i] = old[i];
	if (warehouse->resources_capacity > 0)
		Memory__I7_free(old, INTER_LINKS_MREASON, (int) warehouse->resources_capacity);
	warehouse->stored_resources = storage;
	warehouse->resources_capacity = new_size;

}
#line 81 "inter/bytecode-module/Chapter 2/The Warehouse.w"
;
	inter_ti n = warehouse->next_free_resource_ID++;
	warehouse->stored_resources[n].res = NULL_GENERAL_POINTER;
	warehouse->stored_resources[n].resource_owner = NULL;
	return n;
}

#line 127 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__resource_type_code(inter_warehouse *warehouse, inter_ti n) {
	if ((n == 0) || (n >= warehouse->next_free_resource_ID)) internal_error("bad resource ID");
	switch (warehouse->stored_resources[n].res.run_time_type_code) {
		case text_stream_CLASS:         return TEXT_IRSRC;
		case inter_symbols_table_CLASS: return SYMBOLS_TABLE_IRSRC;
		case inter_node_list_CLASS:     return NODE_LIST_IRSRC;
		case inter_package_CLASS:       return PACKAGE_REF_IRSRC;
	}
	return 0;
}

#line 138 "inter/bytecode-module/Chapter 2/The Warehouse.w"
int InterWarehouse__known_type_code(inter_warehouse *warehouse, inter_ti n) {
	if ((n == 0) || (n >= warehouse->next_free_resource_ID)) return 0;
	switch (warehouse->stored_resources[n].res.run_time_type_code) {
		case text_stream_CLASS:         return TEXT_IRSRC;
		case inter_symbols_table_CLASS: return SYMBOLS_TABLE_IRSRC;
		case inter_node_list_CLASS:     return NODE_LIST_IRSRC;
		case inter_package_CLASS:       return PACKAGE_REF_IRSRC;
	}
	return 0;
}

#line 152 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_text(inter_warehouse *warehouse, inter_package *owner) {
	return InterWarehouse__create_ref(warehouse, STORE_POINTER_text_stream(Str__new()), owner);
}

#line 156 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_text_at(inter_bookmark *IBM, text_stream *text) {
	inter_warehouse *warehouse = InterBookmark__warehouse(IBM);
	inter_ti text_ID = InterWarehouse__create_text(warehouse, InterBookmark__package(IBM));
	text_stream *to = InterWarehouse__get_text(warehouse, text_ID);
	Str__copy(to, text);
	return text_ID;
}

#line 164 "inter/bytecode-module/Chapter 2/The Warehouse.w"
text_stream *InterWarehouse__get_text(inter_warehouse *warehouse, inter_ti n) {
	general_pointer gp = InterWarehouse__get_ref(warehouse, n);
	if (gp.run_time_type_code != text_stream_CLASS) return NULL;
	return RETRIEVE_POINTER_text_stream(gp);
}

#line 177 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_symbols_table(inter_warehouse *warehouse) {
	inter_ti n = InterWarehouse__create_resource(warehouse);
	inter_symbols_table *new_table = InterSymbolsTable__new(n);
	return InterWarehouse__create_ref_at(warehouse, n,
		STORE_POINTER_inter_symbols_table(new_table), NULL);
}

#line 184 "inter/bytecode-module/Chapter 2/The Warehouse.w"
void InterWarehouse__set_symbols_table_owner(inter_warehouse *warehouse, inter_ti n,
	inter_package *owner) {
	if (InterWarehouse__get_symbols_table(warehouse, n) == NULL)
		internal_error("not a symbols table");
	warehouse->stored_resources[n].resource_owner = owner;
}

#line 191 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_symbols_table *InterWarehouse__get_symbols_table(inter_warehouse *warehouse,
	inter_ti n) {
	general_pointer gp = InterWarehouse__get_ref(warehouse, n);
	if (gp.run_time_type_code != inter_symbols_table_CLASS) return NULL;
	return RETRIEVE_POINTER_inter_symbols_table(gp);
}

#line 205 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_package(inter_warehouse *warehouse, inter_tree *I) {
	inter_ti n = InterWarehouse__create_resource(warehouse);
	inter_package *new_pack = InterPackage__new(I, n);
	return InterWarehouse__create_ref_at(warehouse, n, STORE_POINTER_inter_package(new_pack),
		new_pack);
}

#line 212 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_package *InterWarehouse__get_package(inter_warehouse *warehouse, inter_ti n) {
	general_pointer gp = InterWarehouse__get_ref(warehouse, n);
	if (gp.run_time_type_code != inter_package_CLASS) return NULL;
	return RETRIEVE_POINTER_inter_package(gp);
}

#line 221 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_node_list(inter_warehouse *warehouse, inter_package *owner) {
	return InterWarehouse__create_ref(warehouse,
		STORE_POINTER_inter_node_list(InterNodeList__new()), owner);
}

#line 226 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_node_list *InterWarehouse__get_node_list(inter_warehouse *warehouse, inter_ti n) {
	general_pointer gp = InterWarehouse__get_ref(warehouse, n);
	if (gp.run_time_type_code != inter_node_list_CLASS) return NULL;
	return RETRIEVE_POINTER_inter_node_list(gp);
}

#line 235 "inter/bytecode-module/Chapter 2/The Warehouse.w"
general_pointer InterWarehouse__get_ref(inter_warehouse *warehouse, inter_ti n) {
	if ((n == 0) || (n >= warehouse->next_free_resource_ID)) return NULL_GENERAL_POINTER;
	return warehouse->stored_resources[n].res;
}

#line 240 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_ref(inter_warehouse *warehouse,
	general_pointer ref, inter_package *owner) {
	inter_ti n = InterWarehouse__create_resource(warehouse);
	return InterWarehouse__create_ref_at(warehouse, n, ref, owner);
}

#line 246 "inter/bytecode-module/Chapter 2/The Warehouse.w"
inter_ti InterWarehouse__create_ref_at(inter_warehouse *warehouse, inter_ti n,
	general_pointer ref, inter_package *owner) {
	warehouse->stored_resources[n].res = ref;
	warehouse->stored_resources[n].resource_owner = owner;
	return n;
}

#line 330 "inter/bytecode-module/Chapter 2/The Warehouse.w"
warehouse_floor_space InterWarehouse__make_floor_space(inter_warehouse *warehouse, int n) {
	int total_extent = n + PREFRAME_SIZE;
	
{
#line 352 "inter/bytecode-module/Chapter 2/The Warehouse.w"
	inter_warehouse_room *IS = warehouse->last_room;
	if ((IS == NULL) || (IS->room_usage + total_extent > IS->room_capacity)) {
		if (IS) IS->room_capacity = IS->room_usage;

		int new_capacity = 4096;
		if (IS) new_capacity = 2*IS->room_capacity;
		while (total_extent >= new_capacity) new_capacity = 2*new_capacity;

		inter_warehouse_room *new_room = CREATE(inter_warehouse_room);
		new_room->owning_warehouse = warehouse;
		new_room->room_usage = 0;
		new_room->room_capacity = new_capacity;
		new_room->bytecode = (inter_ti *)
			Memory__calloc(new_capacity, sizeof(inter_ti), INTER_BYTECODE_MREASON);
		LOGIF(INTER_MEMORY, "Created warehouse room %d with capacity %08x\n",
			new_room->allocation_id, new_room->room_capacity);
		if (IS) IS->next_room = new_room;
		else warehouse->first_room = new_room;
		warehouse->last_room = new_room;
	}

}
#line 332 "inter/bytecode-module/Chapter 2/The Warehouse.w"
;

	inter_warehouse_room *IS = warehouse->last_room;
	int at = IS->room_usage;
	for (int i=0; i<total_extent; i++) IS->bytecode[at + i] = 0;
	IS->bytecode[at + PREFRAME_SKIP_AMOUNT] = (inter_ti) total_extent;
	IS->room_usage += total_extent;

	warehouse_floor_space W;
	W.in_room = IS; W.index = at;
	if ((IS) && (at >= 0) && (at < IS->room_usage)) {
		W.instruction = &(IS->bytecode[at + PREFRAME_SIZE]);
		W.extent = ((int) IS->bytecode[at + PREFRAME_SKIP_AMOUNT]) - PREFRAME_SIZE;
	} else {
		W.instruction = NULL; W.extent = 0;
	}
	return W;
}

#line 388 "inter/bytecode-module/Chapter 2/The Warehouse.w"
warehouse_floor_space InterWarehouse__enlarge_floor_space(warehouse_floor_space FW,
	inter_ti by) {
	
	if (FW.in_room->next_room) internal_error("too late to extend instruction");

	if (FW.in_room->room_usage + (int) by <= FW.in_room->room_capacity)
		
{
#line 402 "inter/bytecode-module/Chapter 2/The Warehouse.w"
	FW.in_room->bytecode[FW.index + PREFRAME_SKIP_AMOUNT] += by;
	FW.in_room->room_usage += by;
	FW.extent += by;

}
#line 394 "inter/bytecode-module/Chapter 2/The Warehouse.w"

	else
		
{
#line 407 "inter/bytecode-module/Chapter 2/The Warehouse.w"
	warehouse_floor_space new_W =
		InterWarehouse__make_floor_space(FW.in_room->owning_warehouse, FW.extent + (int) by);

	FW.in_room->room_usage = FW.index;
	FW.in_room->room_capacity = FW.index;

	
{
#line 416 "inter/bytecode-module/Chapter 2/The Warehouse.w"
	for (int i=0; i<PREFRAME_SIZE; i++)
		if (i != PREFRAME_SKIP_AMOUNT)
			new_W.in_room->bytecode[new_W.index + i] = FW.in_room->bytecode[FW.index + i];

	for (int i=0; i<new_W.extent; i++)
		if (i < FW.extent)
			new_W.instruction[i] = FW.instruction[i];
		else
			new_W.instruction[i] = 0;

	FW = new_W;

}
#line 413 "inter/bytecode-module/Chapter 2/The Warehouse.w"
;

}
#line 396 "inter/bytecode-module/Chapter 2/The Warehouse.w"
;

	return FW;
}

#line 59 "inter/bytecode-module/Chapter 2/Packages.w"
inter_package *InterPackage__new(inter_tree *I, inter_ti n) {
	inter_package *pack = CREATE(inter_package);
	pack->package_head = NULL;
	pack->package_scope = NULL;
	pack->package_flags = 0;
	pack->resource_ID = n;
	return pack;
}

#line 68 "inter/bytecode-module/Chapter 2/Packages.w"
inter_ti InterPackage__warehouse_ID(inter_package *pack) {
	if (pack == NULL) return 0;
	return pack->resource_ID;
}

#line 85 "inter/bytecode-module/Chapter 2/Packages.w"
inter_tree_node *InterPackage__head(inter_package *pack) {
	if (pack == NULL) return NULL;
	if (InterPackage__is_a_root_package(pack)) return NULL;
	return pack->package_head;
}

#line 91 "inter/bytecode-module/Chapter 2/Packages.w"
inter_tree *InterPackage__tree(inter_package *pack) {
	if (pack == NULL) return NULL;
	return pack->package_head->tree;
}

#line 105 "inter/bytecode-module/Chapter 2/Packages.w"
inter_package *InterPackage__parent(inter_package *pack) {
	if (pack) {
		if (InterPackage__is_a_root_package(pack)) return NULL;
		inter_tree_node *D = InterPackage__head(pack);
		inter_tree_node *P = InterTree__parent(D);
		if (P == NULL) return NULL;
		return PackageInstruction__at_this_head(P);
	}
	return NULL;
}

#line 120 "inter/bytecode-module/Chapter 2/Packages.w"
int InterPackage__baseline(inter_package *P) {
	if (P == NULL) return 0;
	if (InterPackage__is_a_root_package(P)) return 0;
	return Inode__get_level(InterPackage__head(P));
}

#line 132 "inter/bytecode-module/Chapter 2/Packages.w"
text_stream *InterPackage__name(inter_package *pack) {
	if (pack) {
		inter_symbol *S = PackageInstruction__name_symbol(pack);
		if (S) return InterSymbol__identifier(S);
	}
	return NULL;
}

#line 143 "inter/bytecode-module/Chapter 2/Packages.w"
inter_symbol *InterPackage__type(inter_package *pack) {
	if (pack == NULL) return NULL;
	inter_tree_node *D = pack->package_head;
	return PackageInstruction__get_type_of(Inode__tree(D), D);
}

#line 153 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__set_scope(inter_package *P, inter_symbols_table *T) {
	if (P == NULL) internal_error("null package");
	P->package_scope = T;
	if (T) T->owning_package = P;
}

#line 162 "inter/bytecode-module/Chapter 2/Packages.w"
inter_symbols_table *InterPackage__scope(inter_package *pack) {
	if (pack == NULL) return NULL;
	return pack->package_scope;
}

#line 172 "inter/bytecode-module/Chapter 2/Packages.w"
inter_symbol *InterPackage__find_symbol_slowly(inter_package *P, text_stream *S) {
	inter_symbol *found = InterSymbolsTable__symbol_from_name(InterPackage__scope(P), S);
	if (found) return found;
	inter_tree_node *D = InterPackage__head(P);
	LOOP_THROUGH_INTER_CHILDREN(C, D) {
		if (Inode__is(C, PACKAGE_IST)) {
			inter_package *Q = PackageInstruction__at_this_head(C);
			found = InterPackage__find_symbol_slowly(Q, S);
			if (found) return found;
		}
	}
	return NULL;
}

#line 192 "inter/bytecode-module/Chapter 2/Packages.w"
inter_package *InterPackage__container(inter_tree_node *P) {
	if (P == NULL) return NULL;
	inter_package *pack = Inode__get_package(P);
	if (InterPackage__is_a_root_package(pack)) return NULL;
	return pack;
}

#line 199 "inter/bytecode-module/Chapter 2/Packages.w"
inter_symbols_table *InterPackage__scope_of(inter_tree_node *P) {
	inter_package *pack = InterPackage__container(P);
	if (pack) return pack->package_scope;
	return Inode__globals(P);
}

#line 219 "inter/bytecode-module/Chapter 2/Packages.w"
int InterPackage__get_flag(inter_package *P, int f) {
	if (P == NULL) internal_error("no package");
	return (P->package_flags & f)?TRUE:FALSE;
}

#line 224 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__set_flag(inter_package *P, int f) {
	if (P == NULL) internal_error("no package");
	P->package_flags = P->package_flags | f;
}

#line 229 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__clear_flag(inter_package *P, int f) {
	if (P == NULL) internal_error("no package");
	if (P->package_flags & f) P->package_flags = P->package_flags - f;
}

#line 238 "inter/bytecode-module/Chapter 2/Packages.w"
int InterPackage__get_persistent_flags(inter_package *P) {
	if (P == NULL) internal_error("no package");
	return P->package_flags & PERSISTENT_PACKAGE_FLAGS;
}

#line 243 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__set_persistent_flags(inter_package *P, int x) {
	if (P == NULL) internal_error("no package");
	P->package_flags =
		(P->package_flags & (~PERSISTENT_PACKAGE_FLAGS)) | (x & PERSISTENT_PACKAGE_FLAGS);
}

#line 253 "inter/bytecode-module/Chapter 2/Packages.w"
int InterPackage__is_a_root_package(inter_package *pack) {
	if ((pack) && (pack->package_flags & ROOT_PACKAGE_FLAG)) return TRUE;
	return FALSE;
}

#line 258 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__mark_as_a_root_package(inter_package *pack) {
	if (pack) pack->package_flags |= ROOT_PACKAGE_FLAG;
}

#line 268 "inter/bytecode-module/Chapter 2/Packages.w"
int InterPackage__is_a_function_body(inter_package *pack) {
	if ((pack) && (pack->package_flags & FUNCTION_BODY_PACKAGE_FLAG)) return TRUE;
	return FALSE;
}

#line 273 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__mark_as_a_function_body(inter_package *pack) {
	if (pack) pack->package_flags |= FUNCTION_BODY_PACKAGE_FLAG;
}

#line 282 "inter/bytecode-module/Chapter 2/Packages.w"
int InterPackage__is_a_linkage_package(inter_package *pack) {
	if ((pack) && (pack->package_flags & LINKAGE_PACKAGE_FLAG)) return TRUE;
	return FALSE;
}

#line 287 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__mark_as_a_linkage_package(inter_package *pack) {
	if (pack) pack->package_flags |= LINKAGE_PACKAGE_FLAG;
}

#line 296 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__unmark_all(void) {
	inter_package *pack;
	LOOP_OVER(pack, inter_package)
		InterPackage__clear_flag(pack, MARK_PACKAGE_FLAG);
}

#line 308 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__write_URL(OUTPUT_STREAM, inter_package *P) {
	if (P == NULL) { WRITE("<none>"); return; }
	inter_package *chain[MAX_URL_SYMBOL_NAME_DEPTH];
	int chain_length = 0;
	while (P) {
		if (chain_length >= MAX_URL_SYMBOL_NAME_DEPTH)
			internal_error("package nesting too deep");
		chain[chain_length++] = P;
		P = InterPackage__parent(P);
	}
	for (int i=chain_length-1; i>=0; i--) WRITE("/%S", InterPackage__name(chain[i]));
}

#line 321 "inter/bytecode-module/Chapter 2/Packages.w"
void InterPackage__log(OUTPUT_STREAM, void *vp) {
	inter_package *pack = (inter_package *) vp;
	InterPackage__write_URL(OUT, pack);
}

#line 331 "inter/bytecode-module/Chapter 2/Packages.w"
inter_package *InterPackage__from_name(inter_package *P, text_stream *name) {
	if (P == NULL) return NULL;
	if (P == P->package_head->tree->root_package) {
		if (Str__eq(name, TL_IS_5166))
			return LargeScale__main_package_if_it_exists(P->package_head->tree);
	} else {
		inter_symbol *S = InterSymbolsTable__symbol_from_name_not_following(
			P->package_scope, name);
		if (S) return PackageInstruction__at_this_head(S->definition);
	}
	return NULL;
}

#line 351 "inter/bytecode-module/Chapter 2/Packages.w"
inter_package *InterPackage__from_URL(inter_tree *I, text_stream *S) {
	if (Str__get_first_char(S) == '/') {
		inter_package *at_P = I->root_package;
		TEMPORARY_TEXT(C)
		LOOP_THROUGH_TEXT(P, S) {
			inchar32_t c = Str__get(P);
			if (c == '/') {
				if (Str__len(C) > 0) {
					at_P = InterPackage__from_name(at_P, C);
					if (at_P == NULL) return NULL;
				}
				Str__clear(C);
			} else {
				PUT_TO(C, c);
			}
		}
		inter_package *pack = InterPackage__from_name(at_P, C);
		DISCARD_TEXT(C)
		return pack;
	}
	return InterPackage__from_name(I->root_package, S);
}

#line 15 "inter/bytecode-module/Chapter 2/Inter Node Lists.w"
inter_node_list *InterNodeList__new(void) {
	inter_node_list *ifl = CREATE(inter_node_list);
	ifl->the_nodes = NULL;
	return ifl;
}

#line 21 "inter/bytecode-module/Chapter 2/Inter Node Lists.w"
void InterNodeList__add(inter_node_list *FL, inter_tree_node *F) {
	if (F == NULL) internal_error("linked invalid node");
	if (FL == NULL) internal_error("bad node list");
	if (FL->the_nodes == NULL) FL->the_nodes = NEW_LINKED_LIST(inter_tree_node);
	ADD_TO_LINKED_LIST(F, inter_tree_node, FL->the_nodes);
}

#line 36 "inter/bytecode-module/Chapter 2/Inter Node Lists.w"
int InterNodeList__empty(inter_node_list *FL) {
	if (FL == NULL) return TRUE;
	if (LinkedLists__len(FL->the_nodes) == 0) return TRUE;
	return FALSE;
}

#line 59 "inter/bytecode-module/Chapter 2/Inter Node Lists.w"
inter_node_array *InterNodeList__new_array(void) {
	inter_node_array *NL = CREATE(inter_node_array);
	NL->list_extent = 0;
	NL->list_used = 0;
	NL->list = NULL;
	return NL;
}

#line 67 "inter/bytecode-module/Chapter 2/Inter Node Lists.w"
int InterNodeList__array_len(inter_node_array *NL) {
	if (NL == NULL) internal_error("null inter_node_array");
	return NL->list_used;
}

#line 76 "inter/bytecode-module/Chapter 2/Inter Node Lists.w"
void InterNodeList__array_add(inter_node_array *NL, inter_tree_node *P) {
	if (NL == NULL) internal_error("null inter_node_array");
	if (NL->list_extent == 0) {
		NL->list_extent = 256;
		NL->list = (ina_entry *)
			(Memory__calloc(NL->list_extent, sizeof(ina_entry), TREE_LIST_MREASON));
	}
	if (NL->list_used >= NL->list_extent) {
		int old_extent = NL->list_extent;
		NL->list_extent *= 4;
		ina_entry *new_list = (ina_entry *)
			(Memory__calloc(NL->list_extent, sizeof(ina_entry), TREE_LIST_MREASON));
		for (int i=0; i<NL->list_used; i++)
			new_list[i] = NL->list[i];
		Memory__I7_free(NL->list, TREE_LIST_MREASON, old_extent);
		NL->list = new_list;
	}
	NL->list[NL->list_used].sort_key = NL->list_used;
	NL->list[NL->list_used++].node = P;
}

#line 104 "inter/bytecode-module/Chapter 2/Inter Node Lists.w"
void InterNodeList__array_sort(inter_node_array *NL,
	int (*cmp)(const void *, const void *)) {
	if (NL == NULL) internal_error("null inter_node_array");
	if (NL->list_used > 0)
		qsort(NL->list, (size_t) NL->list_used, sizeof(ina_entry), cmp);
}

#line 41 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbols_table *InterSymbolsTable__new(inter_ti resource_ID) {
	inter_symbols_table *ST = CREATE(inter_symbols_table);
	ST->owning_package = NULL;

	ST->symbols_dictionary = NULL;

	ST->symbol_array_size = 16;
	ST->symbol_array = (inter_symbol **) Memory__calloc(ST->symbol_array_size,
		sizeof(inter_symbol *), INTER_SYMBOLS_MREASON);
	for (int i=0; i<ST->symbol_array_size; i++) ST->symbol_array[i] = NULL;
	ST->next_free_symbol_ID = SYMBOL_BASE_VAL;

	ST->resource_ID = resource_ID;
	return ST;
}

#line 65 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_package *InterSymbolsTable__package(inter_symbols_table *ST) {
	if (ST) return ST->owning_package;
	return NULL;
}

#line 100 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__search_inner(inter_symbols_table *T, text_stream *name,
	int create, inter_ti ID, int wire_following) {
	if (T == NULL) internal_error("no symbols table");
	
{
#line 110 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	if (Str__len(name) == 0) {
		if (create) internal_error("cannot create a symbol with the empty name");
		return NULL;
	}

}
#line 103 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;
	
{
#line 116 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	inter_symbol *S = NULL;
	if (T->symbols_dictionary == NULL) {
		LOOP_OVER_SYMBOLS_TABLE(A, T)
			if (Str__eq(name, InterSymbol__identifier(A))) {
				S = A; break;
			}
	} else {
		dict_entry *de = Dictionaries__find(T->symbols_dictionary, name);
		if (de) S = (inter_symbol *) Dictionaries__value_for_entry(de);
	}
	if (S) {
		if (wire_following) S = Wiring__cable_end(S);
		return S;
	}

}
#line 104 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;
	if (create) 
{
#line 132 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	if (ID == 0) ID = T->next_free_symbol_ID++;
	else if (T->next_free_symbol_ID <= ID) T->next_free_symbol_ID = ID+1;
	inter_symbol *S = InterSymbol__new_for_symbols_table(name, T, ID);
	
{
#line 145 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	int index = (int) ID - (int) SYMBOL_BASE_VAL;
	if (index < 0) internal_error("bad symbol ID index");
	if (index >= T->symbol_array_size) {
		int new_size = T->symbol_array_size;
		while (index >= new_size) new_size = new_size * 4;

		inter_symbol **enlarged = (inter_symbol **)
			Memory__calloc(new_size, sizeof(inter_symbol *), INTER_SYMBOLS_MREASON);
		for (int i=0; i<new_size; i++)
			if (i < T->symbol_array_size)
				enlarged[i] = T->symbol_array[i];
			else
				enlarged[i] = NULL;
		Memory__I7_free(T->symbol_array, INTER_SYMBOLS_MREASON, T->symbol_array_size);
		T->symbol_array_size = new_size;
		T->symbol_array = enlarged;
	}
	if (index >= T->symbol_array_size) internal_error("inter symbols expansion failed");
	T->symbol_array[index] = S;

}
#line 135 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;
	if (T->symbols_dictionary) {
		
{
#line 166 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	Dictionaries__create(T->symbols_dictionary, name);
	Dictionaries__write_value(T->symbols_dictionary, name, (void *) S);

}
#line 137 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;
	} else {
		if (T->next_free_symbol_ID - SYMBOL_BASE_VAL >= NO_SYMBOLS_WORTH_A_DICTIONARY)
			
{
#line 170 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	T->symbols_dictionary = Dictionaries__new(16, FALSE);
	LOOP_OVER_SYMBOLS_TABLE(A, T) {
		Dictionaries__create(T->symbols_dictionary, InterSymbol__identifier(A));
		Dictionaries__write_value(T->symbols_dictionary, InterSymbol__identifier(A), (void *) A);
	}

}
#line 140 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;
	}
	return S;

}
#line 105 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;
	return NULL;
}

#line 179 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
int InterSymbolsTable__unname(inter_symbols_table *T, text_stream *name) {
	if (T->symbols_dictionary) {
		dict_entry *E = Dictionaries__find(T->symbols_dictionary, name);
		if (E) {
			inter_symbol *A = (inter_symbol *) E->value;
			E->value = NULL;
			A->identifier = Str__new();
			WRITE_TO(A->identifier, "nameless__%d", A->symbol_ID);
			return TRUE;
		}
	} else {
		LOOP_OVER_SYMBOLS_TABLE(A, T) {
			if (Str__eq(InterSymbol__identifier(A), name)) {
				A->identifier = Str__new();
				WRITE_TO(A->identifier, "nameless__%d", A->symbol_ID);
				return TRUE;
			}
		}
	}
	return FALSE;
}

#line 211 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_name(inter_symbols_table *T, text_stream *name) {
	return InterSymbolsTable__search_inner(T, name, FALSE, 0, TRUE);
}

#line 220 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_name_not_following(inter_symbols_table *T,
	text_stream *name) {
	return InterSymbolsTable__search_inner(T, name, FALSE, 0, FALSE);
}

#line 228 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_name_creating(inter_symbols_table *T,
	text_stream *name) {
	return InterSymbolsTable__search_inner(T, name, TRUE, 0, TRUE);
}

#line 238 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_name_creating_at_ID(inter_symbols_table *T,
	text_stream *name, inter_ti ID) {
	return InterSymbolsTable__search_inner(T, name, TRUE, ID, TRUE);
}

#line 249 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__create_with_unique_name(inter_symbols_table *T,
	text_stream *name) {
	return InterSymbolsTable__symbol_from_name_creating(T,
		InterSymbolsTable__render_identifier_unique(T, name));
}

#line 258 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
text_stream *InterSymbolsTable__render_identifier_unique(inter_symbols_table *T,
	text_stream *name) {
	inter_symbol *ST;
	int N = 1, A = 0, still_unduplicated = TRUE;
	while ((ST = InterSymbolsTable__symbol_from_name(T, name)) != NULL) {
		if (still_unduplicated) {
			name = Str__duplicate(name);
			still_unduplicated = FALSE;
		}
		TEMPORARY_TEXT(TAIL)
		WRITE_TO(TAIL, "_%d", N++);
		if (A > 0) Str__truncate(name, Str__len(name) - A);
		A = Str__len(TAIL);
		WRITE_TO(name, "%S", TAIL);
		Str__truncate(name, 31);
		DISCARD_TEXT(TAIL)
	}
	return name;
}

#line 285 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_ID_not_following(inter_symbols_table *T,
	inter_ti ID) {
	if (T == NULL) return NULL;
	int index = (int) ID - (int) SYMBOL_BASE_VAL;
	if (index < 0) return NULL;
	if (index >= T->symbol_array_size) return NULL;
	return T->symbol_array[index];
}

#line 294 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_ID(inter_symbols_table *T, inter_ti ID) {
	inter_symbol *S = InterSymbolsTable__symbol_from_ID_not_following(T, ID);
	return Wiring__cable_end(S);
}

#line 302 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_ID_at_node(inter_tree_node *P, int x) {
	return InterSymbolsTable__symbol_from_ID(InterPackage__scope_of(P), P->W.instruction[x]);
}

#line 306 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__global_symbol_from_ID_at_node(inter_tree_node *P, int x) {
	return InterSymbolsTable__symbol_from_ID(Inode__globals(P), P->W.instruction[x]);
}

#line 310 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__symbol_from_ID_in_package(inter_package *owner, inter_ti ID) {
	return InterSymbolsTable__symbol_from_ID(InterPackage__scope(owner), ID);
}

#line 336 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_ti InterSymbolsTable__id_from_symbol_not_creating(inter_tree *I,
	inter_package *P, inter_symbol *S) {
	if (S == NULL) internal_error("no symbol");
	inter_symbols_table *T = InterPackage__scope(P);
	if (T == NULL) T = InterTree__global_scope(I);
	if (T != S->owning_table) {
		LOG("Symbol is $3, owned by $4, but we wanted ID from $4\n", S, S->owning_table, T);
		internal_error("ID not available in this scope");
	}
	return S->symbol_ID;
}

#line 348 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_ti InterSymbolsTable__id_from_global_symbol(inter_tree *I, inter_symbol *S) {
	return InterSymbolsTable__id_from_symbol_not_creating(I, NULL, S);
}

#line 425 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_ti InterSymbolsTable__id_from_symbol(inter_tree *I, inter_package *P, inter_symbol *S) {
	if (S == NULL) internal_error("no symbol");
	inter_symbols_table *P_table = InterPackage__scope(P);
	if (P_table == NULL) P_table = InterTree__global_scope(I);
	return InterSymbolsTable__id_from_symbol_in_table(P_table, S);
}

#line 432 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_ti InterSymbolsTable__id_from_symbol_in_table(inter_symbols_table *P_table, inter_symbol *S) {
	if (S == NULL) internal_error("no symbol");
	if (P_table == NULL) internal_error("no table");
	inter_symbols_table *SP_table = S->owning_table;
	if (P_table != SP_table) 
{
#line 445 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	LOGIF(INTER_SYMBOLS,
		"Seek ID of $3 from $4, which is not its owner $4\n", S, P_table, SP_table);
	
{
#line 451 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	LOOP_OVER_SYMBOLS_TABLE(E, P_table)
		if (Wiring__wired_to(E) == S)
			return (inter_ti) E->symbol_ID;

}
#line 447 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;
	
{
#line 456 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
	inter_symbol *X = InterSymbolsTable__create_with_unique_name(P_table, InterSymbol__identifier(S));
	Wiring__wire_to(X, S);
	return X->symbol_ID;

}
#line 448 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
;

}
#line 436 "inter/bytecode-module/Chapter 2/Symbols Tables.w"

	else return S->symbol_ID;
}

#line 463 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_ti InterSymbolsTable__id_at_bookmark(inter_bookmark *IBM,
	inter_symbol *S) {
	return InterSymbolsTable__id_from_symbol(InterBookmark__tree(IBM),
		InterBookmark__package(IBM), S);
}

#line 484 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
void InterSymbolsTable__write_symbol_URL(OUTPUT_STREAM, inter_symbol *S) {
	inter_package *chain[MAX_URL_SYMBOL_NAME_DEPTH];
	int chain_length = 0;
	inter_package *P = InterSymbolsTable__package(S->owning_table);
	if (P == NULL) { WRITE("%S", InterSymbol__identifier(S)); return; }
	while (P) {
		if (chain_length >= MAX_URL_SYMBOL_NAME_DEPTH) internal_error("package nesting too deep");
		chain[chain_length++] = P;
		P = InterPackage__parent(P);
	}
	for (int i=chain_length-1; i>=0; i--) WRITE("/%S", InterPackage__name(chain[i]));
	WRITE("/%S", InterSymbol__identifier(S));
}

#line 507 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__URL_to_symbol(inter_tree *I, text_stream *URL) {
	if (Str__get_first_char(URL) == '/') {
		inter_package *at_P = I->root_package;
		TEMPORARY_TEXT(C)
		LOOP_THROUGH_TEXT(P, URL) {
			inchar32_t c = Str__get(P);
			if (c == '/') {
				if (Str__len(C) > 0) {
					at_P = InterPackage__from_name(at_P, C);
					if (at_P == NULL) return NULL;
				}
				Str__clear(C);
			} else {
				PUT_TO(C, c);
			}
		}
		return InterSymbolsTable__symbol_from_name(InterPackage__scope(at_P), C);
	}
	return InterSymbolsTable__symbol_from_name(InterTree__global_scope(I), URL);
}

#line 533 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
inter_symbol *InterSymbolsTable__wire_to_URL(inter_tree *I, text_stream *URL,
	inter_symbols_table *T) {
	inter_symbol *S = InterSymbolsTable__URL_to_symbol(I, URL);
	if (S == NULL) {
		TEMPORARY_TEXT(leaf)
		LOOP_THROUGH_TEXT(pos, URL) {
			inchar32_t c = Str__get(pos);
			if (c == '/') Str__clear(leaf);
			else PUT_TO(leaf, c);
		}
		if (Str__len(leaf) == 0) return NULL;
		S = InterSymbolsTable__symbol_from_name(T, leaf);
		if (!((S) && (Wiring__is_wired_to_name(S)) &&
			(Str__eq(Wiring__wired_to_name(S), URL)))) {
			S = InterSymbolsTable__create_with_unique_name(T, leaf);
			Wiring__wire_to_name(S, URL);
		}
		DISCARD_TEXT(leaf)
	}
	return S;
}

#line 566 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
void InterSymbolsTable__remove_symbol(inter_symbol *S) {
	int index = (int) S->symbol_ID - (int) SYMBOL_BASE_VAL;
	Wiring__wire_to(S, NULL);
	S->owning_table->symbol_array[index] = NULL;
}

#line 575 "inter/bytecode-module/Chapter 2/Symbols Tables.w"
void InterSymbolsTable__log(OUTPUT_STREAM, void *vst) {
	inter_symbols_table *ST = (inter_symbols_table *) vst;
	if (ST == NULL) WRITE("<null-stable>");
	else {
		WRITE("<%d:", ST->allocation_id);
		inter_package *P = InterSymbolsTable__package(ST);
		if (P == NULL) WRITE("(root)"); else WRITE("$6", P);
		WRITE(">");
	}
}

#line 58 "inter/bytecode-module/Chapter 2/Symbols.w"
inter_symbol *InterSymbol__new_for_symbols_table(text_stream *name, inter_symbols_table *T,
	inter_ti ID) {
	if (Str__len(name) == 0) internal_error("proposed symbol has empty name");
	if (ID < SYMBOL_BASE_VAL) internal_error("proposed symbol ID invalid");

	inter_symbol *S = CREATE(inter_symbol);
	S->owning_table = T;
	S->symbol_ID = ID;
	S->symbol_status = 0;
	S->identifier = Str__duplicate(name);

	if (Metadata__valid_key(name)) InterSymbol__make_metadata_key(S);
	else InterSymbol__make_miscellaneous(S);

	S->definition = NULL;
	S->annotations = SymbolAnnotation__new_annotation_set();
	S->wiring = Wiring__new_wiring_data(S);
	S->transmigration = Transmigration__new_transmigration_data(S);
	S->translation_data = NULL_GENERAL_POINTER;

	LOGIF(INTER_SYMBOLS, "Created symbol $3 in $4\n", S, T);
	return S;
}

#line 83 "inter/bytecode-module/Chapter 2/Symbols.w"
inter_package *InterSymbol__package(inter_symbol *S) {
	if (S == NULL) return NULL;
	return InterSymbolsTable__package(S->owning_table);
}

#line 88 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__defined_inside(inter_symbol *S, inter_package *M) {
	inter_package *P = InterSymbol__package(S);
	while (P) {
		if (P == M) return TRUE;
		P = InterPackage__parent(P);
	}
	return FALSE;
}

#line 103 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__sort_number(const inter_symbol *S) {
	if (S == NULL) return 0;
	return 100000 * (S->owning_table->allocation_id) +
		(int) (S->symbol_ID - SYMBOL_BASE_VAL);
}

#line 124 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__get_type(inter_symbol *S) {
	return S->symbol_status & SYMBOL_TYPE_STATUS_MASK;
}

#line 128 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__set_type(inter_symbol *S, int V) {
	S->symbol_status = S->symbol_status - (S->symbol_status & SYMBOL_TYPE_STATUS_MASK) + V;
}

#line 148 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__get_flag(inter_symbol *S, int f) {
	if (S == NULL) internal_error("no symbol");
	return (S->symbol_status & f)?TRUE:FALSE;
}

#line 153 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__set_flag(inter_symbol *S, int f) {
	if (S == NULL) internal_error("no symbol");
	S->symbol_status = S->symbol_status | f;
}

#line 158 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__clear_flag(inter_symbol *S, int f) {
	if (S == NULL) internal_error("no symbol");
	if (S->symbol_status & f) S->symbol_status = S->symbol_status - f;
}

#line 167 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__get_persistent_flags(inter_symbol *S) {
	if (S == NULL) internal_error("no symbol");
	return S->symbol_status & SYMBOL_FLAGS_STATUS_MASK;
}

#line 172 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__set_persistent_flags(inter_symbol *S, int x) {
	if (S == NULL) internal_error("no symbol");
	S->symbol_status =
		(S->symbol_status & (~SYMBOL_FLAGS_STATUS_MASK)) | (x & SYMBOL_FLAGS_STATUS_MASK);
}

#line 184 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__clear_transient_flags(inter_symbol *S) {
	S->symbol_status = (S->symbol_status) & NONTRANSIENT_SYMBOL_BITS;
}

#line 193 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__make_miscellaneous(inter_symbol *S) {
	InterSymbol__set_type(S, MISC_ISYMT);
}

#line 197 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__misc_but_undefined(inter_symbol *S) {
	if ((S) &&
		(InterSymbol__get_type(S) == MISC_ISYMT) &&
		(InterSymbol__is_defined(S) == FALSE))
		return TRUE;
	return FALSE;
}

#line 209 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__is_metadata_key(inter_symbol *S) {
	return InterSymbol__get_flag(S, METADATA_KEY_ISYMF);
}

#line 213 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__make_metadata_key(inter_symbol *S) {
	InterSymbol__set_type(S, MISC_ISYMT);
	InterSymbol__set_flag(S, METADATA_KEY_ISYMF);
}

#line 222 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__is_label(inter_symbol *S) {
	if ((S) && (InterSymbol__get_type(S) == LABEL_ISYMT)) return TRUE;
	return FALSE;
}

#line 227 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__make_label(inter_symbol *S) {
	if (Str__get_first_char(InterSymbol__identifier(S)) != '.')
		internal_error("not a label name");
	InterSymbol__set_type(S, LABEL_ISYMT);
	S->definition = NULL;
}

#line 237 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__is_local(inter_symbol *S) {
	if ((S) && (InterSymbol__get_type(S) == LOCAL_ISYMT)) return TRUE;
	return FALSE;
}

#line 242 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__make_local(inter_symbol *S) {
	InterSymbol__set_type(S, LOCAL_ISYMT);
	S->definition = NULL;
}

#line 252 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__is_plug(inter_symbol *S) {
	if ((S) && (InterSymbol__get_type(S) == PLUG_ISYMT)) return TRUE;
	return FALSE;
}

#line 257 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__make_plug(inter_symbol *S) {
	InterSymbol__set_type(S, PLUG_ISYMT);
	S->definition = NULL;
}

#line 262 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__is_socket(inter_symbol *S) {
	if ((S) && (InterSymbol__get_type(S) == SOCKET_ISYMT)) return TRUE;
	return FALSE;
}

#line 267 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__make_socket(inter_symbol *S) {
	InterSymbol__set_type(S, SOCKET_ISYMT);
	S->definition = NULL;
}

#line 272 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__is_connector(inter_symbol *S) {
	if ((InterSymbol__is_plug(S)) || (InterSymbol__is_socket(S))) return TRUE;
	return FALSE;
}

#line 282 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__private(inter_symbol *S) {
	if (InterSymbol__get_type(S) == LABEL_ISYMT) return TRUE;
	if (InterSymbol__get_type(S) == LOCAL_ISYMT) return TRUE;
	if (InterSymbol__is_metadata_key(S)) return TRUE;
	return FALSE;
}

#line 307 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__define(inter_symbol *S, inter_tree_node *P) {
	if (S == NULL) internal_error("tried to define null symbol");
	S->definition = P;
}

#line 312 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__undefine(inter_symbol *S) {
	if (S) InterSymbol__define(S, NULL);
}

#line 316 "inter/bytecode-module/Chapter 2/Symbols.w"
inter_tree_node *InterSymbol__definition(inter_symbol *S) {
	if (S == NULL) internal_error("tried to find definition of null symbol");
	return S->definition;
}

#line 321 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__is_defined(inter_symbol *S) {
	if (S == NULL) return FALSE;
	if (InterSymbol__definition(S)) return TRUE;
	return FALSE;
}

#line 335 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__strike_definition(inter_symbol *S) {
	if (S) {
		inter_tree_node *D = InterSymbol__definition(S);
		if (D) NodePlacement__remove(D);
		InterSymbol__undefine(S);
	}
}

#line 347 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__evaluate_to_int(inter_symbol *S) {
	inter_tree_node *P = InterSymbol__definition(S);
	if (Inode__is(P, CONSTANT_IST))
		return ConstantInstruction__evaluate_to_int(S);
	return -1;
}

#line 354 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__set_int(inter_symbol *S, int N) {
	inter_tree_node *P = InterSymbol__definition(S);
	if ((Inode__is(P, CONSTANT_IST)) && (ConstantInstruction__set_int(S, N))) return;
	if (P == NULL) LOG("Symbol $3 is undefined\n", S);
	LOG("Symbol $3 cannot be set to %d\n", S, N);
	internal_error("unable to set symbol");
}

#line 367 "inter/bytecode-module/Chapter 2/Symbols.w"
int InterSymbol__defined_elsewhere(inter_symbol *S) {
	if (S == NULL) return FALSE;
	if (Wiring__is_wired(S)) return TRUE;
	if (InterSymbol__get_type(S) == PLUG_ISYMT) return TRUE;
	return FALSE;
}

#line 377 "inter/bytecode-module/Chapter 2/Symbols.w"
text_stream *InterSymbol__identifier(inter_symbol *S) {
	if (S == NULL) return NULL;
	return S->identifier;
}

#line 429 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__set_translate(inter_symbol *S, text_stream *identifier) {
	if (S == NULL) internal_error("no symbol");
	if (InterSymbol__is_metadata_key(S) == FALSE)
		SymbolAnnotation__set_t(InterPackage__tree(InterSymbol__package(S)),
			InterSymbol__package(S), S, TRANSLATION_IANN, identifier);
}

#line 436 "inter/bytecode-module/Chapter 2/Symbols.w"
text_stream *InterSymbol__get_translate(inter_symbol *S) {
	if (S == NULL) internal_error("no symbol");
	return SymbolAnnotation__get_t(S,
		InterPackage__tree(InterSymbol__package(S)), TRANSLATION_IANN);
}

#line 442 "inter/bytecode-module/Chapter 2/Symbols.w"
text_stream *InterSymbol__trans(inter_symbol *S) {
	if (S == NULL) return NULL;
	if (InterSymbol__get_translate(S)) return InterSymbol__get_translate(S);
	return InterSymbol__identifier(S);
}

#line 451 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__set_replacement(inter_symbol *S, text_stream *from) {
	if (S == NULL) internal_error("no symbol");
	if (InterSymbol__is_metadata_key(S) == FALSE)
		SymbolAnnotation__set_t(InterPackage__tree(InterSymbol__package(S)),
			InterSymbol__package(S), S, REPLACING_IANN, from);
}

#line 458 "inter/bytecode-module/Chapter 2/Symbols.w"
text_stream *InterSymbol__get_replacement(inter_symbol *S) {
	if (S == NULL) internal_error("no symbol");
	return SymbolAnnotation__get_t(S,
		InterPackage__tree(InterSymbol__package(S)), REPLACING_IANN);
}

#line 467 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__set_namespace(inter_symbol *S, text_stream *from) {
	if (S == NULL) internal_error("no symbol");
	if (InterSymbol__is_metadata_key(S) == FALSE)
		SymbolAnnotation__set_t(InterPackage__tree(InterSymbol__package(S)),
			InterSymbol__package(S), S, NAMESPACE_IANN, from);
}

#line 474 "inter/bytecode-module/Chapter 2/Symbols.w"
text_stream *InterSymbol__get_namespace(inter_symbol *S) {
	if (S == NULL) internal_error("no symbol");
	return SymbolAnnotation__get_t(S,
		InterPackage__tree(InterSymbol__package(S)), NAMESPACE_IANN);
}

#line 483 "inter/bytecode-module/Chapter 2/Symbols.w"
void InterSymbol__log(OUTPUT_STREAM, void *vs) {
	inter_symbol *S = (inter_symbol *) vs;
	if (S == NULL) {
		WRITE("<no-symbol>");
	} else {
		InterSymbolsTable__write_symbol_URL(DL, S);
		WRITE("{%d}", S->symbol_ID - SYMBOL_BASE_VAL);
		text_stream *trans = InterSymbol__get_translate(S);
		if (Str__len(trans) > 0) WRITE("'%S'", trans);
	}
}

#line 36 "inter/bytecode-module/Chapter 2/Annotations.w"
inter_annotation_form *invalid_IAF = NULL;
inter_annotation_form *iafs_registered[MAX_IAFS];
int iafs_registered_initialised = FALSE;

#line 40 "inter/bytecode-module/Chapter 2/Annotations.w"
int SymbolAnnotation__declare(inter_ti ID, text_stream *keyword, int iatype) {
	if (iafs_registered_initialised == FALSE) {
		for (int i=0; i<MAX_IAFS; i++) iafs_registered[i] = NULL;
		iafs_registered_initialised = TRUE;
	}
	if (ID >= MAX_IAFS) internal_error("ID out of range");
	if (iafs_registered[ID]) {
		if (Str__eq(keyword, iafs_registered[ID]->annotation_keyword)) return TRUE;
		return FALSE;
	}
	iafs_registered[ID] = CREATE(inter_annotation_form);
	iafs_registered[ID]->annotation_ID = ID;
	iafs_registered[ID]->annotation_keyword = Str__duplicate(keyword);
	iafs_registered[ID]->iatype = iatype;
	if (ID == INVALID_IANN) invalid_IAF = iafs_registered[ID];
	return TRUE;
}

#line 83 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__declare_canonical_annotations(void) {
	SymbolAnnotation__declare(INVALID_IANN,  TL_IS_5167, INTEGER_IATYPE);

	SymbolAnnotation__declare(ASSIMILATED_IANN,         TL_IS_5168,         BOOLEAN_IATYPE);
	SymbolAnnotation__declare(FAKE_ACTION_IANN,         TL_IS_5169,         BOOLEAN_IATYPE);
	SymbolAnnotation__declare(OBJECT_IANN,              TL_IS_5170,              BOOLEAN_IATYPE);
	SymbolAnnotation__declare(PRIVATE_IANN,             TL_IS_5171,             BOOLEAN_IATYPE);
	SymbolAnnotation__declare(KEEPING_IANN,             TL_IS_5172,             BOOLEAN_IATYPE);

	SymbolAnnotation__declare(APPEND_IANN,              TL_IS_5173,              TEXTUAL_IATYPE);
	SymbolAnnotation__declare(INNER_PROPERTY_NAME_IANN, TL_IS_5174, TEXTUAL_IATYPE);
	SymbolAnnotation__declare(TRANSLATION_IANN,         TL_IS_5175,         TEXTUAL_IATYPE);
	SymbolAnnotation__declare(REPLACING_IANN,           TL_IS_5176,           TEXTUAL_IATYPE);
	SymbolAnnotation__declare(NAMESPACE_IANN,           TL_IS_5177,                  TEXTUAL_IATYPE);

	SymbolAnnotation__declare(C_ARRAY_ADDRESS_IANN,     TL_IS_5178,       INTEGER_IATYPE);
	SymbolAnnotation__declare(I6_GLOBAL_OFFSET_IANN,    TL_IS_5179,       INTEGER_IATYPE);
	SymbolAnnotation__declare(OBJECT_KIND_COUNTER_IANN, TL_IS_5180, INTEGER_IATYPE);
}

#line 106 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__show_annotations(OUTPUT_STREAM) {
	WRITE("  Code     Annotation              Type of value\n");
	for (int ID=0; ID<MAX_IAFS; ID++) {
		inter_annotation_form *IC = iafs_registered[ID];
		if ((IC) && (ID != INVALID_IANN)) {
			WRITE("  %4x     %S", ID, IC->annotation_keyword);
			for (int j = Str__len(IC->annotation_keyword); j<24; j++) PUT(' ');
			switch (IC->iatype) {
				case BOOLEAN_IATYPE: WRITE("none (boolean)\n"); break;
				case INTEGER_IATYPE: WRITE("integer\n"); break;
				case TEXTUAL_IATYPE: WRITE("text\n"); break;
				default: WRITE("unknown type\n"); break;
			}
		}
	}
}

#line 126 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__set_b(inter_symbol *S, inter_ti annot_ID, inter_ti n) {
	if ((n != FALSE) && (n != TRUE)) internal_error("non-boolean annotation value");
	inter_annotation IA = SymbolAnnotation__from_pair(annot_ID, n);
	SymbolAnnotation__set(BOOLEAN_IATYPE, S, IA);
}

#line 132 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__set_i(inter_symbol *S, inter_ti annot_ID, inter_ti n) {
	inter_annotation IA = SymbolAnnotation__from_pair(annot_ID, n);
	SymbolAnnotation__set(INTEGER_IATYPE, S, IA);
}

#line 137 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__set_t(inter_tree *I, inter_package *owner, inter_symbol *S,
	inter_ti annot_ID, text_stream *text) {
	inter_ti n = InterWarehouse__create_text(InterTree__warehouse(I), owner);
	Str__copy(InterWarehouse__get_text(InterTree__warehouse(I), n), text);
	inter_annotation IA = SymbolAnnotation__from_pair(annot_ID, n);
	SymbolAnnotation__set(TEXTUAL_IATYPE, S, IA);
}

#line 145 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__set(int iatype, inter_symbol *S, inter_annotation IA) {
	if (S == NULL) internal_error("annotated null symbol");
	if (iatype == -1) iatype = IA.annot->iatype;
	SymbolAnnotation__write_to_set(iatype, &(S->annotations), IA);
}

#line 156 "inter/bytecode-module/Chapter 2/Annotations.w"
int SymbolAnnotation__get_b(const inter_symbol *S, inter_ti ID) {
	int found = FALSE;
	inter_ti val = SymbolAnnotation__read_from_set(BOOLEAN_IATYPE, &(S->annotations), ID, &found);
	if (found) return (int) val;
	return FALSE;
}

#line 163 "inter/bytecode-module/Chapter 2/Annotations.w"
int SymbolAnnotation__get_i(const inter_symbol *S, inter_ti ID) {
	int found = FALSE;
	inter_ti val = SymbolAnnotation__read_from_set(INTEGER_IATYPE, &(S->annotations), ID, &found);
	if (found) return (int) val;
	return -1;
}

#line 170 "inter/bytecode-module/Chapter 2/Annotations.w"
text_stream *SymbolAnnotation__get_t(inter_symbol *S, inter_tree *I, inter_ti ID) {
	int found = FALSE;
	inter_ti val = SymbolAnnotation__read_from_set(TEXTUAL_IATYPE, &(S->annotations), ID, &found);
	if (found) return InterWarehouse__get_text(InterTree__warehouse(I), val);
	return NULL;
}

#line 187 "inter/bytecode-module/Chapter 2/Annotations.w"
inter_annotation SymbolAnnotation__value_annotation(inter_annotation_form *IAF, inter_ti V) {
	inter_annotation IA;
	IA.annot = IAF;
	IA.annot_value = V;
	return IA;
}

#line 194 "inter/bytecode-module/Chapter 2/Annotations.w"
inter_annotation SymbolAnnotation__invalid_annotation(void) {
	inter_annotation IA;
	IA.annot = invalid_IAF;
	IA.annot_value = 0;
	return IA;
}

#line 201 "inter/bytecode-module/Chapter 2/Annotations.w"
int SymbolAnnotation__is_invalid(inter_annotation IA) {
	if ((IA.annot == NULL) || (IA.annot->annotation_ID == INVALID_IANN)) return TRUE;
	return FALSE;
}

#line 209 "inter/bytecode-module/Chapter 2/Annotations.w"
inter_annotation SymbolAnnotation__from_pair(inter_ti c1, inter_ti c2) {
	if ((iafs_registered_initialised) && (c1 < MAX_IAFS) && (iafs_registered[c1])) {
		inter_annotation IA;
		IA.annot = iafs_registered[c1];
		IA.annot_value = c2;
		return IA;
	}
	return SymbolAnnotation__invalid_annotation();
}

#line 219 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__to_pair(inter_annotation IA, inter_ti *c1, inter_ti *c2) {
	*c1 = IA.annot->annotation_ID;
	*c2 = IA.annot_value;
}

#line 239 "inter/bytecode-module/Chapter 2/Annotations.w"
inter_annotation_set SymbolAnnotation__new_annotation_set(void) {
	inter_annotation_set set;
	set.boolean_annotations = 0;
	set.other_annotations = NULL;
	return set;
}

#line 246 "inter/bytecode-module/Chapter 2/Annotations.w"
int SymbolAnnotation__nonempty(inter_annotation_set *set) {
	if ((set) &&
		((set->boolean_annotations != 0) ||
			(LinkedLists__len(set->other_annotations))))
		return TRUE;
	return FALSE;
}

#line 259 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__write_to_set(int iatype, inter_annotation_set *set, inter_annotation A) {
	if (A.annot->annotation_ID == INVALID_IANN) internal_error("added invalid annotation");
	if (iatype != A.annot->iatype) {
		WRITE_TO(STDERR, "Annotation %S (%d) should have type %d but used %d\n",
			A.annot->annotation_keyword,  A.annot->annotation_ID, A.annot->iatype, iatype);
		internal_error("added annotation with wrong type");
	}
	if (iatype == BOOLEAN_IATYPE) {
		if (A.annot_value) set->boolean_annotations |=   (1 << A.annot->annotation_ID) ;
		              else set->boolean_annotations &= (~(1 << A.annot->annotation_ID));
	} else {
		inter_annotation *NA;
		if (set->other_annotations) {
			LOOP_OVER_LINKED_LIST(NA, inter_annotation, set->other_annotations)
				if (NA->annot == A.annot) {
					NA->annot_value = A.annot_value;
					return;
				}
		} else {
			set->other_annotations = NEW_LINKED_LIST(inter_annotation);
		}
		NA = CREATE(inter_annotation);
		NA->annot = A.annot;
		NA->annot_value = A.annot_value;
		ADD_TO_LINKED_LIST(NA, inter_annotation, set->other_annotations);
	}
}

#line 292 "inter/bytecode-module/Chapter 2/Annotations.w"
inter_ti SymbolAnnotation__read_from_set(int iatype, const inter_annotation_set *set,
	inter_ti ID, int *found) {
	if ((iafs_registered_initialised == FALSE) || (ID >= MAX_IAFS)) {
		*found = FALSE;
		return 0;
	}
	if (iatype != iafs_registered[ID]->iatype) {
		WRITE_TO(STDERR, "Annotation %S (%d) should have type %d but sought %d\n",
			iafs_registered[ID]->annotation_keyword, iafs_registered[ID]->annotation_ID,
			iafs_registered[ID]->iatype, iatype);
		internal_error("sought IAF of wrong type");
	}
	if (set) {
		if (iatype == BOOLEAN_IATYPE) {
			if (set->boolean_annotations & (1 << ID)) { *found = TRUE; return TRUE; }
			else                                      { *found = TRUE; return FALSE; }
		} else {
			if (set->other_annotations) {
				inter_annotation *A;
				LOOP_OVER_LINKED_LIST(A, inter_annotation, set->other_annotations)
					if (A->annot->annotation_ID == ID) {
						*found = TRUE;
						return A->annot_value;
					}
			}
		}
	}
	*found = FALSE;
	return 0;
}

#line 327 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__copy_set_to_symbol(inter_annotation_set *set, inter_symbol *S) {
	if (set) {
		S->annotations.boolean_annotations |= set->boolean_annotations;
		if (set->other_annotations) {
			inter_annotation *A;
			LOOP_OVER_LINKED_LIST(A, inter_annotation, set->other_annotations)
				SymbolAnnotation__set(A->annot->iatype, S, *A);
		}
	}
}

#line 342 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__write_annotations(OUTPUT_STREAM, inter_tree_node *F, inter_symbol *S) {
	if (S) SymbolAnnotation__write_set(OUT, &(S->annotations), F);
}

#line 346 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__write_set(OUTPUT_STREAM, inter_annotation_set *set, inter_tree_node *F) {
	if (set) {
		for (int b=1, c=0; c<30; b *= 2, c++)
			if (set->boolean_annotations & b)
				SymbolAnnotation__write_annotation(OUT, F, SymbolAnnotation__from_pair((inter_ti) c, TRUE));
		if (set->other_annotations) {
			inter_annotation *A;
			LOOP_OVER_LINKED_LIST(A, inter_annotation, set->other_annotations)
				SymbolAnnotation__write_annotation(OUT, F, *A);
		}
	}
}

#line 359 "inter/bytecode-module/Chapter 2/Annotations.w"
void SymbolAnnotation__write_annotation(OUTPUT_STREAM, inter_tree_node *F, inter_annotation IA) {
	WRITE(" %S", IA.annot->annotation_keyword);
	switch (IA.annot->iatype) {
		case TEXTUAL_IATYPE:
			WRITE("=");
			TextualInter__write_text(OUT, Inode__ID_to_text(F, IA.annot_value));
			break;
		case INTEGER_IATYPE:
			WRITE("=%d", IA.annot_value);
			break;
		case BOOLEAN_IATYPE:
			break;
	}
}

#line 377 "inter/bytecode-module/Chapter 2/Annotations.w"
inter_annotation SymbolAnnotation__read_annotation(inter_tree *I, text_stream *text,
	inter_error_location *eloc, inter_error_message **E) {
	inter_ti val = TRUE;
	int iatype = BOOLEAN_IATYPE;
	*E = NULL;
	LOOP_THROUGH_TEXT(P, text)
		if (Str__get(P) == '=') {
			if (Str__get(Str__forward(P)) == '"') {
				TEMPORARY_TEXT(parsed_text)
				inter_error_message *EP = TextualInter__parse_literal_text(parsed_text,
					text, P.index+2, Str__len(text)-2, NULL);
				inter_warehouse *warehouse = InterTree__warehouse(I);
				val = InterWarehouse__create_text(warehouse, InterTree__root_package(I));
				Str__copy(InterWarehouse__get_text(warehouse, val), parsed_text);
				DISCARD_TEXT(parsed_text)
				if (EP) *E = EP;
				iatype = TEXTUAL_IATYPE;
			} else {
				val = (inter_ti) Str__atoi(text, P.index + 1);
				iatype = INTEGER_IATYPE;
			}
			Str__truncate(text, P.index);
		}

	inter_annotation_form *IAF;
	LOOP_OVER(IAF, inter_annotation_form)
		if (Str__eq(text, IAF->annotation_keyword)) {
			if (IAF->iatype != iatype)
				*E = InterErrors__quoted(TL_IS_5181,
					IAF->annotation_keyword, eloc);
			inter_annotation IA;
			IA.annot = IAF;
			IA.annot_value = val;
			return IA;
		}
	*E = InterErrors__quoted(TL_IS_5182, text, eloc);
	return SymbolAnnotation__invalid_annotation();
}

#line 42 "inter/bytecode-module/Chapter 2/The Wiring.w"
wiring_data Wiring__new_wiring_data(inter_symbol *S) {
	wiring_data wd;
	wd.connects_to = NULL;
	wd.wants_to_connect_to = NULL;
	wd.incoming_wire_count = 0;
	return wd;
}

#line 53 "inter/bytecode-module/Chapter 2/The Wiring.w"
int Wiring__is_wired(inter_symbol *S) {
	if (Wiring__wired_to(S)) return TRUE;
	return FALSE;
}

#line 58 "inter/bytecode-module/Chapter 2/The Wiring.w"
inter_symbol *Wiring__wired_to(inter_symbol *S) {
	if (S) return S->wiring.connects_to;
	return NULL;
}

#line 71 "inter/bytecode-module/Chapter 2/The Wiring.w"
inter_symbol *Wiring__cable_end(inter_symbol *S) {
	while ((S) && (S->wiring.connects_to)) S = S->wiring.connects_to;
	return S;
}

#line 82 "inter/bytecode-module/Chapter 2/The Wiring.w"
int Wiring__has_no_incoming_connections(inter_symbol *S) {
	if ((S) && (S->wiring.incoming_wire_count == 0)) return TRUE;
	return FALSE;
}

#line 97 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__wire_to(inter_symbol *S, inter_symbol *T) {
	if (S == NULL) internal_error("null symbol cannot be wired");
	if ((InterSymbol__is_metadata_key(S)) || ((T) && (InterSymbol__is_metadata_key(T))))
		internal_error("metadata keys cannot be wired");

	
	if (S->wiring.connects_to == T) return;

	
	if (S->wiring.connects_to) S->wiring.connects_to->wiring.incoming_wire_count--;

	
	S->wiring.connects_to = T;
	S->wiring.wants_to_connect_to = NULL;
	if (T) T->wiring.incoming_wire_count++;

	LOGIF(INTER_SYMBOLS, "Wired $3 to $3\n", S, T);
	
{
#line 130 "inter/bytecode-module/Chapter 2/The Wiring.w"
	int c = 0;
	for (inter_symbol *W = S; W; W = W->wiring.connects_to, c++)
		if (c == 1000) {
			WRITE_TO(STDERR, "Wiring caused circuit:\n");
			c = 0;
			for (inter_symbol *W = S; ((W) && (c < 20)); W = W->wiring.connects_to, c++)
				WRITE_TO(STDERR, "%d. %S\n", c, InterSymbol__identifier(W));
			WRITE_TO(STDERR, "...");
			internal_error("made a circuit in wiring");
		}

}
#line 114 "inter/bytecode-module/Chapter 2/The Wiring.w"
;
	int c = 0;
	for (inter_symbol *W = S; W; W = W->wiring.connects_to, c++)
		if (c == 100) {
			c = 0;
			for (inter_symbol *W = S; ((W) && (c < 20)); W = W->wiring.connects_to, c++)
				LOG("%d. %S\n", c, InterSymbol__identifier(W));
			LOG("...");
			internal_error("probably made a circuit in wiring");
		}
}

#line 147 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__shorten_wiring(inter_symbol *S) {
	inter_symbol *E = Wiring__cable_end(S);
	if ((S != E) && (Wiring__wired_to(S) != E)) Wiring__wire_to(S, E);
}

#line 164 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__wire_to_name(inter_symbol *S, text_stream *T) {
	if (S == NULL) internal_error("null symbol cannot be wired");
	if (InterSymbol__is_metadata_key(S)) internal_error("metadata keys cannot be wired");
	if (Str__len(T) == 0) internal_error("symbols cannot be wired to the empty name");
	Wiring__wire_to(S, NULL);
	S->wiring.wants_to_connect_to = Str__duplicate(T);
}

#line 172 "inter/bytecode-module/Chapter 2/The Wiring.w"
int Wiring__is_wired_to_name(inter_symbol *S) {
	if ((S) && (Str__len(S->wiring.wants_to_connect_to) > 0)) return TRUE;
	return FALSE;
}

#line 177 "inter/bytecode-module/Chapter 2/The Wiring.w"
text_stream *Wiring__wired_to_name(inter_symbol *S) {
	if (S) return S->wiring.wants_to_connect_to;
	return NULL;
}

#line 286 "inter/bytecode-module/Chapter 2/The Wiring.w"
inter_symbol *Wiring__find_socket(inter_tree *I, text_stream *name) {
	inter_package *connectors = LargeScale__connectors_package_if_it_exists(I);
	inter_symbols_table *CT = InterPackage__scope(connectors);
	if (connectors) {
		inter_symbol *S = InterSymbolsTable__symbol_from_name_not_following(CT, name);
		if (InterSymbol__is_socket(S)) return S;
	}
	return NULL;
}

#line 309 "inter/bytecode-module/Chapter 2/The Wiring.w"
inter_symbol *Wiring__socket(inter_tree *I, text_stream *name, inter_symbol *defn) {
	return Wiring__socket_inner(I, name, defn, FALSE);
}
inter_symbol *Wiring__socket_one_per_name_only(inter_tree *I, text_stream *name,
	inter_symbol *defn) {
	return Wiring__socket_inner(I, name, defn, TRUE);
}
inter_symbol *Wiring__socket_inner(inter_tree *I, text_stream *name, inter_symbol *defn,
	int allow_multiple_sockets_with_the_same_name) {
	if (defn == NULL) internal_error("tried to make socket for nothing");
	if (InterSymbol__is_socket(defn)) {
		if (I == InterPackage__tree(InterSymbol__package(defn))) {
			WRITE_TO(STDERR, "Socket '%S' ~~> socket ", name);
			InterSymbolsTable__write_symbol_URL(STDERR, defn);
			WRITE_TO(STDERR, " ~~> ");
			InterSymbolsTable__write_symbol_URL(STDERR, Wiring__cable_end(defn));
			WRITE_TO(STDERR, "\n");
			internal_error("tried to make socket for another socket in the same tree");
		}
	} else if (Wiring__is_wired(defn)) {
		WRITE_TO(STDERR, "Socket %S ~~> ", name);
		InterSymbolsTable__write_symbol_URL(STDERR, defn);
		WRITE_TO(STDERR, " ~~> ");
		InterSymbolsTable__write_symbol_URL(STDERR, Wiring__cable_end(defn));
		WRITE_TO(STDERR, "\n");
		internal_error("tried to make socket for wired symbol");
	}
	inter_package *connectors = LargeScale__ensure_connectors_package(I);
	inter_symbols_table *CT = InterPackage__scope(connectors);
	inter_symbol *socket = InterSymbolsTable__symbol_from_name_not_following(CT, name);
	if (socket) {
		if (InterSymbol__is_socket(socket) == FALSE)
			internal_error("tried to make socket with same name as a plug");
		if ((allow_multiple_sockets_with_the_same_name == FALSE) &&
			(Wiring__wired_to(socket) != defn)) {
			WRITE_TO(STDERR, "Socket %S has two defns\n", name);
			InterSymbolsTable__write_symbol_URL(STDERR, Wiring__wired_to(socket));
			WRITE_TO(STDERR, "\n");
			InterSymbolsTable__write_symbol_URL(STDERR, defn);
			WRITE_TO(STDERR, "\n");
			internal_error("tried to make inconsistent socket");
		}
	} else {
		socket = InterSymbolsTable__create_with_unique_name(CT, name);
		Wiring__make_socket_to(socket, defn);
		LOGIF(INTER_CONNECTORS, "Socket $3 ~~> $3\n", socket, defn);
	}
	return socket;
}

#line 363 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__make_socket_to(inter_symbol *S, inter_symbol *defn) {
	Wiring__wire_to(S, defn);
	InterSymbol__make_socket(S);
}

#line 371 "inter/bytecode-module/Chapter 2/The Wiring.w"
inter_symbol *Wiring__plug(inter_tree *I, text_stream *wanted) {
	inter_package *connectors = LargeScale__ensure_connectors_package(I);
	inter_symbols_table *CT = InterPackage__scope(connectors);
	TEMPORARY_TEXT(name)
	WRITE_TO(name, "_plug_%S", wanted);
	inter_symbol *plug = InterSymbolsTable__symbol_from_name_not_following(CT, name);
	if (plug) {
		if (InterSymbol__is_plug(plug) == FALSE)
			internal_error("tried to make plug with same name as a socket");
	} else {
		plug = InterSymbolsTable__create_with_unique_name(CT, name);
		Wiring__make_plug_wanting_identifier(plug, wanted);
		LOGIF(INTER_CONNECTORS, "Plug $3 ~~> \"%S\"\n",
			plug, Wiring__name_sought_by_loose_plug(plug));
	}
	DISCARD_TEXT(name)
	return plug;
}

#line 390 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__make_plug_wanting_identifier(inter_symbol *S, text_stream *wanted) {
	Wiring__wire_to_name(S, wanted);
	InterSymbol__make_plug(S);
}

#line 399 "inter/bytecode-module/Chapter 2/The Wiring.w"
int Wiring__is_loose_plug(inter_symbol *S) {
	if ((InterSymbol__is_plug(S)) && (Wiring__is_wired(S) == FALSE)) return TRUE;
	return FALSE;
}

#line 404 "inter/bytecode-module/Chapter 2/The Wiring.w"
text_stream *Wiring__name_sought_by_loose_plug(inter_symbol *S) {
	if (Wiring__is_loose_plug(S)) return Wiring__wired_to_name(S);
	return NULL;
}

#line 412 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__connect_plugs_to_sockets(inter_tree *I) {
 	inter_package *connectors = LargeScale__connectors_package_if_it_exists(I);
 	if (connectors) {
 		inter_symbols_table *ST = InterPackage__scope(connectors);
 		LOOP_OVER_SYMBOLS_TABLE(S, ST) {
			if (Wiring__is_loose_plug(S)) {
				text_stream *name = Wiring__name_sought_by_loose_plug(S);
				inter_symbol *socket = Wiring__find_socket(I, name);
				if (socket) Wiring__wire_plug(S, socket);
				else {
					int last_tick = -1;
					for (int i=0; i<Str__len(name); i++)
						if (Str__get_at(name, i) == '`') {
							last_tick = i;
						}
					if (last_tick >= 0) {
						if ((Str__prefix_eq(name, TL_IS_5183, 8)) ||
							(Str__prefix_eq(name, TL_IS_5184, 5))) {
							TEMPORARY_TEXT(N)
							TEMPORARY_TEXT(NS)
							for (int i=8; i<last_tick; i++)
								PUT_TO(NS, Str__get_at(name, i));
							if (Str__eq(NS, TL_IS_5185)) Str__clear(NS);
							for (int i=last_tick+1; i<Str__len(name); i++)
								PUT_TO(N, Str__get_at(name, i));
							socket = Wiring__find_socket(I, N);
							if (socket) {
								LOGIF(INTER_CONNECTORS, "Wire implied plug '%S' to socket with global name: $3\n",
									name, S);
								Wiring__wire_plug(S, socket);
							}
							DISCARD_TEXT(N)
							DISCARD_TEXT(NS)
						}
					}
				}
			}
		}
	}
}

#line 453 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__wire_plug(inter_symbol *plug, inter_symbol *to) {
	if (plug == NULL) internal_error("no plug");
	if (InterSymbol__is_socket(to) == FALSE) internal_error("not a socket");
	LOGIF(INTER_CONNECTORS, "Plug $3 ~~> socket $3\n", plug, to);
	Wiring__wire_to(plug, to);
}

#line 463 "inter/bytecode-module/Chapter 2/The Wiring.w"
void Wiring__log_connectors(inter_tree *I) {
	LOG("Connectors in tree %d:\n", I->allocation_id);
	LOG_INDENT;
	inter_package *connectors = LargeScale__connectors_package_if_it_exists(I);
	if (connectors) {
		inter_symbols_table *T = InterPackage__scope(connectors);
		if (T == NULL) internal_error("package with no symbols");
		LOOP_OVER_SYMBOLS_TABLE(S, T) {
			if (InterSymbol__is_socket(S)) {
				LOG("Socket (%dx ~~>) $3 ~~> $3\n", S->wiring.incoming_wire_count,
					S, Wiring__wired_to(S));
			} else if (InterSymbol__is_plug(S)) {
				if (Wiring__is_wired(S)) {
					LOG("Wired plug (%dx ~~>) $3 ~~> $3\n",
						S->wiring.incoming_wire_count, S, Wiring__wired_to(S));
				} else {
					LOG("Loose plug (%dx ~~>) $3 ~~> \"%S\"\n",
						S->wiring.incoming_wire_count, S,
						Wiring__name_sought_by_loose_plug(S));
				}
			} else {
				LOG("Anomalous $3\n", S);
			}
		}
	}
	LOG_OUTDENT;
}

#line 50 "inter/bytecode-module/Chapter 2/Transmigration.w"
void Transmigration__move(inter_package *migrant, inter_package *destination,
	int tidy_origin) {
	inter_package *P = migrant; while (P) P = InterPackage__parent(P); 

	transmigration_details det;
	
{
#line 75 "inter/bytecode-module/Chapter 2/Transmigration.w"
	det.migrant = migrant;
	det.origin = InterPackage__parent(migrant);
	det.destination = destination;
	det.origin_tree = InterPackage__tree(migrant);
	det.destination_tree = InterPackage__tree(destination);

	det.deletion_point = InterBookmark__after_this_node(migrant->package_head);
	det.insertion_point = InterBookmark__at_end_of_this_package(destination);
	inter_tree_node *prims = NULL;
	LOOP_THROUGH_INTER_CHILDREN(F, destination->package_head->tree->root_node)
		if (Inode__is(F, PRIMITIVE_IST))
			prims = F;
	if (prims == NULL) internal_error("destination has no primitives");
	det.primitives_point = InterBookmark__after_this_node(prims);
	inter_tree_node *ptypes = NULL;
	LOOP_THROUGH_INTER_CHILDREN(F, destination->package_head->tree->root_node)
		if (Inode__is(F, PACKAGETYPE_IST))
			ptypes = F;
	if (ptypes == NULL) internal_error("destination has no package types");
	det.ptypes_point = InterBookmark__after_this_node(ptypes);

}
#line 55 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
	
{
#line 97 "inter/bytecode-module/Chapter 2/Transmigration.w"
	Transmigration__comment(&det.deletion_point, InterPackage__baseline(migrant),
		TL_IS_5186, InterPackage__name(migrant));
	Transmigration__comment(&det.insertion_point, InterPackage__baseline(destination) + 1,
		TL_IS_5187, InterPackage__name(migrant));

}
#line 56 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
	
{
#line 120 "inter/bytecode-module/Chapter 2/Transmigration.w"
	text_stream *migrant_name = Str__duplicate(InterPackage__name(migrant));
	inter_symbol *OS = InterSymbolsTable__symbol_from_name_not_following(
		InterPackage__parent(migrant)->package_scope, migrant_name);
	if (OS) InterSymbolsTable__remove_symbol(OS);

	NodePlacement__move_to_moving_bookmark(migrant->package_head, &det.insertion_point);
	migrant->package_head->tree = det.destination_tree;
	migrant->package_head->package = destination;

	inter_symbol *NS = InterSymbolsTable__symbol_from_name_creating(
		destination->package_scope, migrant_name);
	PackageInstruction__set_name_symbol(migrant, NS);

	if (InterPackage__container(migrant->package_head) != destination)
		internal_error("transmigration did not take the migrant to the right place");
	inter_symbol *S = PackageInstruction__name_symbol(migrant);
	if (NS != S) internal_error("transmigration of head node and symbol failed");

}
#line 57 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
	
{
#line 150 "inter/bytecode-module/Chapter 2/Transmigration.w"
	InterTree__traverse(det.destination_tree, Transmigration__correct_migrant, &det, migrant, 0);
	if (tidy_origin)
		InterTree__traverse(det.origin_tree, Transmigration__correct_origin, &det, NULL, 0);

}
#line 58 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
	
{
#line 167 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_package *origin_connectors =
		LargeScale__connectors_package_if_it_exists(det.origin_tree);
	if (origin_connectors) {
		inter_symbols_table *T = InterPackage__scope(origin_connectors);
		LOOP_OVER_SYMBOLS_TABLE(S, T) {
			if (InterSymbol__is_socket(S)) {
				inter_symbol *target = Wiring__cable_end(S);
				if ((SymbolAnnotation__get_b(target, PRIVATE_IANN) == FALSE) &&
					(InterSymbol__defined_inside(target, migrant)))
					
{
#line 197 "inter/bytecode-module/Chapter 2/Transmigration.w"
	TEMPORARY_TEXT(identifier)
	WRITE_TO(identifier, "%S", InterSymbol__identifier(S));
	LOGIF(INTER_CONNECTORS, "Origin offers socket $3 ~~> $3 in migrant\n", S, target);
	inter_symbol *equivalent = Wiring__find_socket(det.destination_tree, identifier);
	if (equivalent) {
		inter_symbol *e_target = Wiring__cable_end(equivalent);
		if (InterSymbol__is_defined(e_target) == FALSE) {
			LOGIF(INTER_CONNECTORS, "Co-opted undefined socket $3 ~~> $3\n",
				equivalent, e_target);
			Wiring__wire_to(equivalent, target);
			Wiring__wire_to(e_target, target);
		} else {
			LOGIF(INTER_CONNECTORS,
				"There is already a socket %S ~~> $3\n"
				"We use this rather than continue with %S ~~> $3\n",
				identifier, e_target, identifier, target);
		}
	} else {
		Wiring__socket(det.destination_tree, identifier, S);
	}
	DISCARD_TEXT(identifier)

}
#line 176 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
			}
		}
	}

}
#line 59 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
}

#line 103 "inter/bytecode-module/Chapter 2/Transmigration.w"
void Transmigration__comment(inter_bookmark *IBM, int level, text_stream *action,
	text_stream *content) {
	TEMPORARY_TEXT(C)
	WRITE_TO(C, "%S %S here", action, content);
	CommentInstruction__new(IBM, C, NULL, (inter_ti) level);
	DISCARD_TEXT(C)
}

#line 236 "inter/bytecode-module/Chapter 2/Transmigration.w"
void Transmigration__correct_migrant(inter_tree *I, inter_tree_node *P, void *state) {
	transmigration_details *det = (transmigration_details *) state;
	if (Inode__is(P, PROVENANCE_IST))
		ProvenanceInstruction__migrate(P, det->destination_tree);
	inter_symbol *primitive = InvInstruction__primitive(P);
	P->tree = I;
	if (primitive)
		
{
#line 257 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_symbol *equivalent_primitive = Transmigration__known_equivalent(primitive);
	if (equivalent_primitive == NULL) {
		equivalent_primitive = InterSymbolsTable__symbol_from_name(
			InterTree__global_scope(det->destination_tree), InterSymbol__identifier(primitive));
		if (equivalent_primitive == NULL) 
{
#line 274 "inter/bytecode-module/Chapter 2/Transmigration.w"
	equivalent_primitive = InterSymbolsTable__symbol_from_name_creating(
		InterTree__global_scope(det->destination_tree), InterSymbol__identifier(primitive));
	inter_tree_node *old_D = primitive->definition;
	inter_tree_node *D = Inode__new_with_2_data_fields(&(det->primitives_point), PRIMITIVE_IST,
		InterSymbolsTable__id_from_symbol(det->destination_tree, NULL, equivalent_primitive),
		old_D->W.instruction[BIP_PRIM_IFLD],
		NULL, 0);
	for (int i=SIGNATURE_PRIM_IFLD; i<old_D->W.extent; i++) {
		Inode__extend_instruction_by(D, 1);
		D->W.instruction[i] = old_D->W.instruction[i];
	}
	inter_error_message *E = VerifyingInter__instruction(
		InterBookmark__package(&(det->primitives_point)), D);
	if (E) {
		InterErrors__issue(E);
		equivalent_primitive = NULL;
	} else {
		NodePlacement__move_to_moving_bookmark(D, &(det->primitives_point));
	}

}
#line 261 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
		Transmigration__learn_equivalent(primitive, equivalent_primitive);
	}
	if (equivalent_primitive)
		InvInstruction__write_primitive(det->destination_tree, P, equivalent_primitive);

}
#line 243 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
	if (Inode__is(P, PACKAGE_IST))
		
{
#line 295 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_package *pack = PackageInstruction__at_this_head(P);
	if (InterPackage__is_a_linkage_package(pack))
		internal_error("tried to transmigrate /main, /main/connectors or /");
	
{
#line 306 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_symbol *original_ptype = PackageInstruction__get_type_of(det->origin_tree, P);
	inter_symbol *equivalent_ptype = Transmigration__known_equivalent(original_ptype);
	if (equivalent_ptype == NULL) {
		equivalent_ptype = InterSymbolsTable__symbol_from_name(
			InterTree__global_scope(det->destination_tree), InterSymbol__identifier(original_ptype));
		if (equivalent_ptype == NULL) 
{
#line 317 "inter/bytecode-module/Chapter 2/Transmigration.w"
	equivalent_ptype = InterSymbolsTable__symbol_from_name_creating(
		InterTree__global_scope(det->destination_tree), InterSymbol__identifier(original_ptype));
	inter_tree_node *D = Inode__new_with_1_data_field(&(det->ptypes_point), PACKAGETYPE_IST,
		InterSymbolsTable__id_from_symbol(det->destination_tree, NULL, equivalent_ptype), NULL, 0);
	inter_error_message *E = VerifyingInter__instruction(
		InterBookmark__package(&(det->ptypes_point)), D);
	if (E) {
		InterErrors__issue(E);
		equivalent_ptype = NULL;
	} else {
		NodePlacement__move_to_moving_bookmark(D, &(det->ptypes_point));
	}

}
#line 311 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
		Transmigration__learn_equivalent(original_ptype, equivalent_ptype);
	}
	PackageInstruction__set_type(det->destination_tree, P, equivalent_ptype);

}
#line 298 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
	
{
#line 335 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_symbols_table *T = InterPackage__scope(pack);
	if (T == NULL) internal_error("package with no symbols");
	LOOP_OVER_SYMBOLS_TABLE(S, T) {
		if (Wiring__is_wired(S)) {
			inter_symbol *target = Wiring__cable_end(S);
			inter_package *target_package = InterSymbol__package(target);
			if (target_package ==
				LargeScale__architecture_package(InterPackage__tree(target_package)))
				
{
#line 357 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_symbol *equivalent = Transmigration__known_equivalent(target);
	if (equivalent == NULL) {
		equivalent = LargeScale__find_architectural_symbol(det->destination_tree,
			InterSymbol__identifier(target));
		Transmigration__learn_equivalent(target, equivalent);
	}
	Wiring__wire_to(S, equivalent);

}
#line 343 "inter/bytecode-module/Chapter 2/Transmigration.w"

			else if (InterSymbol__is_plug(target))
				
{
#line 373 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_symbol *equivalent = Transmigration__known_equivalent(target);
	if (equivalent == NULL) {
		text_stream *N = Wiring__wired_to_name(target);
		equivalent = Wiring__plug(det->destination_tree, N);
		Transmigration__learn_equivalent(target, equivalent);
	}
	Wiring__wire_to(S, equivalent);

}
#line 345 "inter/bytecode-module/Chapter 2/Transmigration.w"

			else if (InterSymbol__defined_inside(S, det->migrant) == FALSE)
				
{
#line 386 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_symbol *equivalent = Transmigration__known_equivalent(target);
	if (equivalent == NULL) {
		equivalent = Wiring__plug(det->destination_tree, InterSymbol__identifier(target));
		Transmigration__learn_equivalent(target, equivalent);
	}
	Wiring__wire_to(S, equivalent);

}
#line 347 "inter/bytecode-module/Chapter 2/Transmigration.w"

		}
	}

}
#line 299 "inter/bytecode-module/Chapter 2/Transmigration.w"
;

}
#line 245 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
}

#line 404 "inter/bytecode-module/Chapter 2/Transmigration.w"
void Transmigration__correct_origin(inter_tree *I, inter_tree_node *P, void *state) {
	transmigration_details *det = (transmigration_details *) state;
	if (Inode__is(P, PACKAGE_IST)) {
		inter_package *pack = PackageInstruction__at_this_head(P);
		if (InterPackage__is_a_linkage_package(pack) == FALSE) {
			inter_symbols_table *T = InterPackage__scope(pack);
			LOOP_OVER_SYMBOLS_TABLE(S, T)
				if (Wiring__is_wired(S)) {
					inter_symbol *target = Wiring__cable_end(S);
					if (InterSymbol__defined_inside(target, det->migrant))
						
{
#line 424 "inter/bytecode-module/Chapter 2/Transmigration.w"
	inter_symbol *equivalent = Transmigration__known_equivalent(target);
	if (equivalent == NULL) {
		equivalent = Wiring__plug(det->origin_tree, InterSymbol__identifier(S));
		Transmigration__learn_equivalent(target, equivalent);
	}
	Wiring__wire_to(S, equivalent);

}
#line 414 "inter/bytecode-module/Chapter 2/Transmigration.w"
;
				}
		}
	}
}

#line 443 "inter/bytecode-module/Chapter 2/Transmigration.w"
transmigration_data Transmigration__new_transmigration_data(inter_symbol *S) {
	transmigration_data td;
	td.valid_on_which_transmigration = 0;
	td.cached_equivalent = NULL;
	return td;
}

#line 454 "inter/bytecode-module/Chapter 2/Transmigration.w"
int current_transmigration_count = 1;
void Transmigration__begin_cache_session(void) {
	++current_transmigration_count;
}

#line 465 "inter/bytecode-module/Chapter 2/Transmigration.w"
void Transmigration__learn_equivalent(inter_symbol *S, inter_symbol *V) {
	S->transmigration.cached_equivalent = V;
	S->transmigration.valid_on_which_transmigration = current_transmigration_count;
}

#line 470 "inter/bytecode-module/Chapter 2/Transmigration.w"
inter_symbol *Transmigration__known_equivalent(inter_symbol *S) {
	if (S->transmigration.valid_on_which_transmigration == current_transmigration_count)
		return S->transmigration.cached_equivalent;
	return NULL;
}

#line 28 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_construct *InterInstruction__create_construct(inter_ti ID, text_stream *name) {
	inter_construct *IC = CREATE(inter_construct);
	IC->construct_ID = ID;
	IC->construct_name = Str__duplicate(name);

	IC->recognition_regexp[0] = 0;

	IC->min_level = 0;
	IC->max_level = 0;
	IC->usage_permissions = INSIDE_PLAIN_PACKAGE_ICUP;
	InterInstruction__data_extent_at_least(IC, 0);

	IC->symbol_defn_field = -1;
	IC->TID_field = -1;

	IC->methods = Methods__new_set();

	InterInstruction__set_construct_for_ID(ID, IC);
	return IC;
}

#line 55 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__defines_symbol_in_fields(inter_construct *IC, int s, int t) {
	IC->symbol_defn_field = s;
	IC->TID_field = t;
}

#line 77 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__permit(inter_construct *IC, int usage) {
	IC->usage_permissions |= usage;
}

#line 81 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__allow_in_depth_range(inter_construct *IC, int l1, int l2) {
	IC->min_level = l1;
	IC->max_level = l2;
}

#line 90 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__data_extent_always(inter_construct *IC, int l) {
	IC->min_extent = l + DATA_IFLD;
	IC->max_extent = l + DATA_IFLD;
}

#line 95 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__data_extent_at_least(inter_construct *IC, int l) {
	IC->min_extent = l + DATA_IFLD;
	IC->max_extent = 0x7fffffff; 
}

#line 104 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__check_permissions(inter_construct *IC,
	inter_package *pack, inter_error_location *eloc) {
	int need = INSIDE_PLAIN_PACKAGE_ICUP;
	if (pack == NULL) need = OUTSIDE_OF_PACKAGES_ICUP;
	else if (InterPackage__is_a_function_body(pack)) need = INSIDE_CODE_PACKAGE_ICUP;
	if ((IC->usage_permissions & need) != need) {
		text_stream *M = Str__new();
		WRITE_TO(M, "construct '%S' cannot be used ", IC->construct_name);
		switch (need) {
			case OUTSIDE_OF_PACKAGES_ICUP:
				WRITE_TO(M, "outside packages"); break;
			case INSIDE_PLAIN_PACKAGE_ICUP:
				WRITE_TO(M, "inside non-code package '%S'", InterPackage__name(pack)); break;
			case INSIDE_CODE_PACKAGE_ICUP:
				WRITE_TO(M, "inside code package '%S'", InterPackage__name(pack)); break;
		}
		return InterErrors__plain(M, eloc);
	}
	return NULL;
}

#line 125 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
int InterInstruction__allows(inter_construct *IC, int icup) {
	if (IC->usage_permissions & icup) return TRUE;
	return FALSE;
}

#line 134 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__check_level_in_package(inter_bookmark *IBM,
	inter_construct *proposed, int level, inter_error_location *eloc) {
	inter_package *pack = InterBookmark__package(IBM);
	int actual = level;
	if ((pack) && (InterPackage__is_a_root_package(pack) == FALSE))
		actual = level - InterBookmark__baseline(IBM) - 1;
	if (actual < 0) return InterErrors__plain(TL_IS_5188, eloc);
	if ((actual < proposed->min_level) || (actual > proposed->max_level))
		return InterErrors__plain(TL_IS_5189, eloc);
	return InterInstruction__check_permissions(proposed, pack, eloc);
}

#line 155 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__tree_lint(inter_tree *I) {
	tree_lint_state tls;
	tls.package = I->root_package;
	tls.package_level = 0;
	InterInstruction__tree_lint_r(I, I->root_node, &tls);
}

#line 162 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__tree_lint_r(inter_tree *I, inter_tree_node *P, tree_lint_state *tls) {
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if (Inode__get_package(C) != tls->package) {
			WRITE_TO(STDERR, "Node gives package as ");
			InterPackage__write_URL(STDERR, Inode__get_package(C));
			WRITE_TO(STDERR, " but it is actually in ");
			InterPackage__write_URL(STDERR, tls->package);
			WRITE_TO(STDERR, "\n");
			internal_error("node in wrong package");
		}
		inter_construct *IC = NULL;
		inter_error_message *E = InterInstruction__get_construct(C, &IC);
		if (E) InterErrors__issue(E);
		if (IC) {
			inter_error_location *eloc = Inode__get_error_location(C);
			E = InterInstruction__check_permissions(IC, tls->package, eloc);
			if (E) InterErrors__issue(E);
			E = InterInstruction__verify_children(C);
			if (E) {
				InterErrors__issue(E);
				InterErrors__backtrace(STDERR, C);
			}
			inter_ti level = (inter_ti) Inode__get_level(C);
			inter_ti level_in_package = level;
			if (tls->package) level_in_package -= tls->package_level;

			if ((IC->construct_ID != PACKAGE_IST) &&
					(((int) level_in_package < IC->min_level) ||
						((int) level_in_package > IC->max_level))) {
				text_stream *M = Str__new();
				WRITE_TO(M, "construct '%S' used at level %d in its package, not %d to %d",
					IC->construct_name, level_in_package, IC->min_level, IC->max_level);
				InterErrors__issue(InterErrors__plain(M, eloc));
			}
			if (Inode__is(C, PACKAGE_IST)) {
				tree_lint_state inner_tls;
				inner_tls.package = PackageInstruction__at_this_head(C);
				inner_tls.package_level = level + 1;
				InterInstruction__tree_lint_r(I, C, &inner_tls);
				LOOP_OVER_SYMBOLS_TABLE(S, InterPackage__scope(inner_tls.package))
					if ((InterSymbol__get_flag(S, SPECULATIVE_ISYMF)) &&
						(InterSymbol__is_defined(S) == FALSE)) {
						InterErrors__issue(InterErrors__quoted(
							TL_IS_5190,
							InterSymbol__identifier(S), eloc));
					}
			} else {
				InterInstruction__tree_lint_r(I, C, tls);
			}
		}
	}
}

#line 235 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__specify_syntax(inter_construct *IC, text_stream *syntax) {
	IC->syntax = syntax;
	TEMPORARY_TEXT(regexp)
	for (int i = 0; i < Str__len(syntax); i++) {
		if (Str__includes_wide_string_at(syntax, U"OPTIONALIDENTIFIER", i)) {
			i += 17; WRITE_TO(regexp, "*(%%i*)");
		} else if (Str__includes_wide_string_at(syntax, U"WHITESPACE", i)) {
			i += 9;  WRITE_TO(regexp, " *");
		} else if (Str__includes_wide_string_at(syntax, U"IDENTIFIER", i)) {
			i += 9;  WRITE_TO(regexp, "(%%C+)");
		} else if (Str__includes_wide_string_at(syntax, U"_IDENTIFIER", i)) {
			i += 10; WRITE_TO(regexp, "(_%%i+)");
		} else if (Str__includes_wide_string_at(syntax, U".IDENTIFIER", i)) {
			i += 10; WRITE_TO(regexp, "(.%%i+)");
		} else if (Str__includes_wide_string_at(syntax, U"!IDENTIFIER", i)) {
			i += 10; WRITE_TO(regexp, "(!%%i+)");
		} else if (Str__includes_wide_string_at(syntax, U"IDENTIFIER", i)) {
			i += 9; WRITE_TO(regexp, "(%%i+)");
		} else if (Str__includes_wide_string_at(syntax, U"NUMBER", i)) {
			i += 5; WRITE_TO(regexp, "(%%d+)");
		} else if (Str__includes_wide_string_at(syntax, U"TOKENS", i)) {
			i += 5; WRITE_TO(regexp, "(%%c+)");
		} else if (Str__includes_wide_string_at(syntax, U"MINTOKENS", i)) {
			i += 8; WRITE_TO(regexp, "(%%c+?)");
		} else if (Str__includes_wide_string_at(syntax, U"TOKEN", i)) {
			i += 4; WRITE_TO(regexp, "(%%C+)");
		} else if (Str__includes_wide_string_at(syntax, U"TEXT", i)) {
			i += 3; WRITE_TO(regexp, "\"(%%c*)\"");
		} else if (Str__includes_wide_string_at(syntax, U"ANY", i)) {
			i += 2; WRITE_TO(regexp, "(%%c*)");
		} else {
			inchar32_t c = Str__get_at(syntax, i);
			if (c == '\'') c = '"';
			PUT_TO(regexp, c);
		}
	}
	if (Str__len(regexp) >= MAX_RECOGNITION_REGEXP_LENGTH - 1)
		internal_error("too much syntax");
	int j = 0;
	LOOP_THROUGH_TEXT(pos, regexp) IC->recognition_regexp[j++] = Str__get(pos);
	IC->recognition_regexp[j++] = 0;
	DISCARD_TEXT(regexp)
}

#line 287 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__define_invalid_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(INVALID_IST, TL_IS_5191);
	InterInstruction__allow_in_depth_range(IC, 0, -1);
}

#line 344 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
int inter_construct_by_ID_ready = FALSE;
inter_construct *inter_construct_by_ID[MAX_INTER_CONSTRUCTS];

#line 347 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__set_construct_for_ID(inter_ti ID, inter_construct *IC) {
	if (inter_construct_by_ID_ready == FALSE) {
		inter_construct_by_ID_ready = TRUE;
		for (int i=0; i<MAX_INTER_CONSTRUCTS; i++) inter_construct_by_ID[i] = NULL;
	}
	if (ID >= MAX_INTER_CONSTRUCTS) internal_error("too many constructs");
	inter_construct_by_ID[ID] = IC;
}

#line 356 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_construct *InterInstruction__get_construct_for_ID(inter_ti ID) {
	if ((ID == INVALID_IST) || (ID >= MAX_INTER_CONSTRUCTS) ||
		(inter_construct_by_ID_ready == FALSE))
		return NULL;
	return inter_construct_by_ID[ID];
}

#line 366 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__get_construct(inter_tree_node *P, inter_construct **to) {
	if (P == NULL) return Inode__error(P, TL_IS_5192, NULL);
	inter_construct *IC = InterInstruction__get_construct_for_ID(Inode__get_construct_ID(P));
	if (IC == NULL) return Inode__error(P, TL_IS_5193, NULL);
	if (to) *to = IC;
	return NULL;
}

#line 378 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__create_language(void) {
	SymbolAnnotation__declare_canonical_annotations();
	InterInstruction__define_invalid_construct();
	NopInstruction__define_construct();
	CommentInstruction__define_construct();
	OriginInstruction__define_construct();
	ProvenanceInstruction__define_construct();
	PlugInstruction__define_construct();
	SocketInstruction__define_construct();
	VersionInstruction__define_construct();
	PragmaInstruction__define_construct();
	InsertInstruction__define_construct();
	TypenameInstruction__define_construct();
	ConstantInstruction__define_construct();
	InstanceInstruction__define_construct();
	VariableInstruction__define_construct();
	PropertyInstruction__define_construct();
	PermissionInstruction__define_construct();
	PropertyValueInstruction__define_construct();
	PrimitiveInstruction__define_construct();
	PackageInstruction__define_construct();
	PackageTypeInstruction__define_construct();
	LabelInstruction__define_construct();
	LocalInstruction__define_construct();
	InvInstruction__define_construct();
	RefInstruction__define_construct();
	ValInstruction__define_construct();
	LabInstruction__define_construct();
	AssemblyInstruction__define_construct();
	CodeInstruction__define_construct();
	EvaluationInstruction__define_construct();
	ReferenceInstruction__define_construct();
	CastInstruction__define_construct();
	SplatInstruction__define_construct();
}

#line 417 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__show_constructs(OUTPUT_STREAM) {
	WRITE("  Code     Construct           Syntax\n");
	for (int ID=0; ID<MAX_INTER_CONSTRUCTS; ID++) {
		inter_construct *IC = inter_construct_by_ID[ID];
		if ((IC) && (ID != INVALID_IST)) {
			WRITE("  %4x     %S", ID, IC->construct_name);
			for (int j = Str__len(IC->construct_name); j<20; j++) PUT(' ');
			WRITE("%S\n", IC->syntax);
		}
	}
}

#line 452 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__verify(inter_package *owner,
	inter_construct *IC, inter_tree_node *P) {
	inter_error_message *E = NULL;
	VOID_METHOD_CALL(IC, CONSTRUCT_VERIFY_MTID, P, owner, &E);
	if (E) return E;
	if (Inode__tree(P)->cross_referencing_suspended == FALSE)
		E = InterInstruction__xref(P);
	return E;
}

#line 462 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__verify_children(inter_tree_node *P) {
	inter_construct *IC = NULL;
	inter_error_message *E = InterInstruction__get_construct(P, &IC);
	if (E) return E;
	int PL = Inode__get_level(P);
	LOOP_THROUGH_INTER_CHILDREN(C, P)
		if (Inode__get_level(C) != PL + 1)
			return Inode__error(P, TL_IS_5194, NULL);
	VOID_METHOD_CALL(IC, CONSTRUCT_VERIFY_CHILDREN_MTID, P, &E);
	return E;
}

#line 489 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__xref(inter_tree_node *P) {
	inter_error_message *E = NULL;
	inter_construct *IC = NULL;
	InterInstruction__get_construct(P, &IC);
	VOID_METHOD_CALL(IC, CONSTRUCT_XREF_MTID, P, &E);
	return E;
}

#line 497 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__suspend_cross_referencing(inter_tree *I) {
	I->cross_referencing_suspended = TRUE;
}

#line 501 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__resume_cross_referencing(inter_tree *I) {
	I->cross_referencing_suspended = FALSE;
	InterTree__traverse(I, InterInstruction__xref_node, NULL, NULL, PERMISSION_IST);
	InterTree__traverse(I, InterInstruction__xref_node, NULL, NULL, -PERMISSION_IST);
}

#line 507 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__xref_node(inter_tree *I, inter_tree_node *P, void *state) {
	inter_error_message *E = InterInstruction__xref(P);
	if (E) InterErrors__issue(E);
}

#line 521 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__write_construct_text(OUTPUT_STREAM, inter_tree_node *P) {
	if (Inode__is(P, NOP_IST)) return NULL;
	return InterInstruction__write_construct_text_allowing_nop(OUT, P);
}

#line 526 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__write_construct_text_allowing_nop(OUTPUT_STREAM,
	inter_tree_node *P) {
	inter_construct *IC = NULL;
	inter_error_message *E = InterInstruction__get_construct(P, &IC);
	if (E) return E;
	for (inter_ti L=0; L<(inter_ti) Inode__get_level(P); L++) WRITE("\t");
	VOID_METHOD_CALL(IC, CONSTRUCT_WRITE_MTID, OUT, P);
	if (IC->symbol_defn_field >= 0) {
		inter_symbol *con_name =
			InterSymbolsTable__symbol_from_ID_at_node(P, IC->symbol_defn_field);
		SymbolAnnotation__write_annotations(OUT, P, con_name);
	}
	WRITE("\n");
	if (Inode__is(P, PACKAGE_IST))
		PackageInstruction__write_plugs_and_sockets(OUT, P);
	return NULL;
}

#line 548 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
void InterInstruction__instruction_writer(OUTPUT_STREAM, char *format_string, void *vI) {
	inter_tree_node *F = (inter_tree_node *) vI;
	if (F == NULL) { WRITE("<no frame>"); return; }
	WRITE("%05d -> ", F->W.index);
	WRITE("%d {", F->W.extent);
	for (int i=0; i<F->W.extent; i++) WRITE(" %08x", F->W.instruction[i]);
	WRITE(" }");
}

#line 568 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__match(inter_line_parse *ilp, inter_error_location *eloc,
	inter_bookmark *IBM) {
	inter_construct *IC;
	LOOP_OVER(IC, inter_construct)
		if (IC->recognition_regexp[0])
			if (Regexp__match(&ilp->mr, ilp->line, IC->recognition_regexp)) {
				inter_error_message *E =
					InterInstruction__check_level_in_package(IBM, IC, ilp->indent_level, eloc);
				if (E) return E;
				if ((SymbolAnnotation__nonempty(&(ilp->set))) && (IC->symbol_defn_field < 0))
					return InterErrors__plain(TL_IS_5195, eloc);
				VOID_METHOD_CALL(IC, CONSTRUCT_READ_MTID, IBM, ilp, eloc, &E);
				return E;
			}
	return InterErrors__plain(TL_IS_5196, eloc);
}

#line 595 "inter/bytecode-module/Chapter 3/Inter Constructs.w"
inter_error_message *InterInstruction__transpose_construct(inter_package *owner,
	inter_tree_node *P, inter_ti *grid, inter_ti max) {
	inter_construct *IC = NULL;
	inter_error_message *E = InterInstruction__get_construct(P, &IC);
	if (E) return E;
	VOID_METHOD_CALL(IC, CONSTRUCT_TRANSPOSE_MTID, P, grid, max, &E);
	return E;
}

#line 23 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
int BinaryInter__test_file(filename *F) {
	int verdict = TRUE;
	FILE *fh = BinaryFiles__try_to_open_for_reading(F);
	if (fh == NULL) return FALSE;
	unsigned int X = 0;
	if ((BinaryFiles__read_int32(fh, &X) == FALSE) ||
		((inter_ti) X != INTER_SHIBBOLETH)) verdict = FALSE;
	if ((BinaryFiles__read_int32(fh, &X) == FALSE) ||
		((inter_ti) X != 0)) verdict = FALSE;
	BinaryFiles__close(fh);
	return verdict;
}

#line 40 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
semantic_version_number BinaryInter__test_file_version(filename *F) {
	FILE *fh = BinaryFiles__try_to_open_for_reading(F);
	if (fh == NULL) return VersionNumbers__null();
	unsigned int X = 0;
	if ((BinaryFiles__read_int32(fh, &X) == FALSE) ||
		((inter_ti) X != INTER_SHIBBOLETH) ||
		(BinaryFiles__read_int32(fh, &X) == FALSE) ||
		((inter_ti) X != 0)) {
		BinaryFiles__close(fh);
		return VersionNumbers__null();
	}
	unsigned int v1 = 0, v2 = 0, v3 = 0;
	if ((BinaryFiles__read_int32(fh, &v1) == FALSE) ||
		(BinaryFiles__read_int32(fh, &v2) == FALSE) ||
		(BinaryFiles__read_int32(fh, &v3) == FALSE)) {
		BinaryFiles__close(fh);
		return VersionNumbers__null();
	}
	semantic_version_number V = InterVersion__from_three_words(v1, v2, v3);
	BinaryFiles__close(fh);
	return V;
}

#line 113 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
int BinaryInter__read_word(FILE *binary_file, unsigned int *result) {
	int c1 = getc(binary_file), c2, c3, c4, c5; if (c1 == EOF) return FALSE;
	switch (c1 & 0xE0) {
		case 0:     
		case 0x20:  
		case 0x40:  
		case 0x60:  
			*result = (unsigned int) c1; break;
		case 0x80:  
		case 0xa0:  
			c1 = c1 & 0x3f;
	    	c2 = getc(binary_file); if (c2 == EOF) return FALSE;
			*result = (((unsigned int) c1) << 8) + (unsigned int) c2; break;
		case 0xc0:  
	    	c1 = c1 & 0x1f;
	    	c2 = getc(binary_file); if (c2 == EOF) return FALSE;
	    	c3 = getc(binary_file); if (c3 == EOF) return FALSE;
			*result = (((unsigned int) c1) << 16) +
				(((unsigned int) c2) << 8) + (unsigned int) c3; break;
		case 0xe0:  
			if (c1 != 0xff) {
				*result = 0x40000000 + (unsigned int) (c1 & 0x1f); break;
			} else {
				c2 = getc(binary_file); if (c2 == EOF) return FALSE;
				c3 = getc(binary_file); if (c3 == EOF) return FALSE;
				c4 = getc(binary_file); if (c4 == EOF) return FALSE;
				c5 = getc(binary_file); if (c5 == EOF) return FALSE;
				*result = (((unsigned int) c2) << 24) +
							(((unsigned int) c3) << 16) +
							(((unsigned int) c4) << 8) + ((unsigned int) c5);
			}
			break;
	}
	return TRUE;
}

#line 152 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
unsigned int BinaryInter__read_next(FILE *binary_file, inter_error_location *eloc) {
	unsigned int X = 0;
	if (BinaryInter__read_word(binary_file, &X) == FALSE) {
		BinaryInter__read_error(eloc, ftell(binary_file),
			TL_IS_5197);
		return 0;
	}
	return X;
}

#if defined(MEASURE_INTER_COMPRESSION)
#line 168 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
int Inter_words_with_byte_count[10] = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
#endif

#line 171 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
int BinaryInter__write_word(FILE *binary_file, unsigned int val) {
	if (val < 0x80) {
		#ifdef MEASURE_INTER_COMPRESSION
		Inter_words_with_byte_count[1]++;
		#endif
		int c1 = (int) val;
		if (putc(c1, binary_file) == EOF) return FALSE;
	} else if (val < 0x4000) {
		#ifdef MEASURE_INTER_COMPRESSION
		Inter_words_with_byte_count[2]++;
		#endif
		int c1 = 0x80 + (int) (val >> 8);
		int c2 = (int) (val & 0xFF);
		if (putc(c1, binary_file) == EOF) return FALSE;
		if (putc(c2, binary_file) == EOF) return FALSE;
	} else if (val < 0x200000) {
		#ifdef MEASURE_INTER_COMPRESSION
		Inter_words_with_byte_count[3]++;
		#endif
		int c1 = 0xc0 + (int) (val >> 16);
		int c2 = (int) ((val >> 8) & 0xFF);
		int c3 = (int) (val & 0xFF);
		if (putc(c1, binary_file) == EOF) return FALSE;
		if (putc(c2, binary_file) == EOF) return FALSE;
		if (putc(c3, binary_file) == EOF) return FALSE;
	} else if ((val >= 0x40000000) && (val < 0x4000001f)) {
		#ifdef MEASURE_INTER_COMPRESSION
		Inter_words_with_byte_count[1]++;
		#endif
		if (putc((int) (0xe0 + val - 0x40000000), binary_file) == EOF) return FALSE;
	} else {
		#ifdef MEASURE_INTER_COMPRESSION
		Inter_words_with_byte_count[5]++;
		#endif
		int c1 = 0xff;
		int c2 = (int) ((val >> 24) & 0xFF);
		int c3 = (int) ((val >> 16) & 0xFF);
		int c4 = (int) ((val >> 8) & 0xFF);
		int c5 = (int) (val & 0xFF);
		if (putc(c1, binary_file) == EOF) return FALSE;
		if (putc(c2, binary_file) == EOF) return FALSE;
		if (putc(c3, binary_file) == EOF) return FALSE;
		if (putc(c4, binary_file) == EOF) return FALSE;
		if (putc(c5, binary_file) == EOF) return FALSE;
	}
    return TRUE;
}

#line 220 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
void BinaryInter__write_compression_statistics(OUTPUT_STREAM) {
	#ifdef MEASURE_INTER_COMPRESSION
	int tot_words = 0, tot_bytes = 0;
	for (int i=1; i<10; i++)
		if (Inter_words_with_byte_count[i] > 0) {
			WRITE("Words in %d byte(s): %d\n", i, Inter_words_with_byte_count[i]);
			tot_words += Inter_words_with_byte_count[i];
			tot_bytes += i*Inter_words_with_byte_count[i];
		}
	WRITE("%d words, %d bytes: compression %g\n", tot_words, tot_bytes,
		((double) tot_bytes)/((double) (4*tot_words)));
	#endif
}

#line 246 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
void BinaryInter__read_text(FILE *binary_file, text_stream *T, inter_error_location *eloc) {
	unsigned int L = BinaryInter__read_next(binary_file, eloc);
	for (unsigned int i=0; i<L; i++) {
		unsigned int c = BinaryInter__read_next(binary_file, eloc);
		PUT_TO(T, (inchar32_t) c);
	}
}

#line 254 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
void BinaryInter__write_text(FILE *binary_file, text_stream *T) {
	BinaryInter__write_word(binary_file, (unsigned int) Str__len(T));
	LOOP_THROUGH_TEXT(pos, T)
		BinaryInter__write_word(binary_file, (unsigned int) Str__get(pos));
}

#line 269 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
void BinaryInter__read(inter_tree *I, filename *F) {
	LOGIF(INTER_FILE_READ, "(Reading binary inter file %f)\n", F);
	long int max_offset = BinaryFiles__size(F);
	FILE *fh = BinaryFiles__open_for_reading(F);
	inter_error_location eloc = InterErrors__interb_location(F, 0);
	inter_bookmark at = InterBookmark__at_start_of_this_repository(I);
	inter_warehouse *warehouse = InterTree__warehouse(I);
	inter_ti *grid = NULL;
	inter_ti grid_extent = 0;
	InterInstruction__suspend_cross_referencing(I);
	
{
#line 300 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	
{
#line 317 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	unsigned int X = 0;
	if ((BinaryFiles__read_int32(fh, &X) == FALSE) ||
		((inter_ti) X != INTER_SHIBBOLETH) ||
		(BinaryFiles__read_int32(fh, &X) == FALSE) ||
		((inter_ti) X != 0)) {
		BinaryInter__read_error(&eloc, 0, TL_IS_5198);
		BinaryFiles__close(fh);
		return;
	}
	unsigned int v1 = 0, v2 = 0, v3 = 0;
	if ((BinaryFiles__read_int32(fh, &v1) == FALSE) ||
		(BinaryFiles__read_int32(fh, &v2) == FALSE) ||
		(BinaryFiles__read_int32(fh, &v3) == FALSE)) {
		BinaryInter__read_error(&eloc, 0, TL_IS_5199);
		BinaryFiles__close(fh);
		return;
	}
	semantic_version_number file_version = InterVersion__from_three_words(v1, v2, v3);
	if (InterVersion__check_readable(file_version) == FALSE) {
		semantic_version_number current_version = InterVersion__current();
		TEMPORARY_TEXT(erm)
		WRITE_TO(erm,
			"file '%f' holds Inter written for specification v%v, but I expect v%v",
			F, &file_version, &current_version);
		BinaryInter__read_error(&eloc, 0, erm);
		DISCARD_TEXT(erm)
	}

}
#line 300 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 371 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_ti ID = INVALID_IANN;
	while (BinaryInter__read_word(fh, &ID)) {
		if (ID == INVALID_IANN) break;
		TEMPORARY_TEXT(keyword)
		BinaryInter__read_text(fh, keyword, &eloc);
		unsigned int iatype = BinaryInter__read_next(fh, &eloc);
		if (SymbolAnnotation__declare(ID, keyword, (int) iatype) == FALSE) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "conflicting annotation name '%S'", keyword);
			BinaryInter__read_error(&eloc, ftell(fh), err);
			DISCARD_TEXT(err)
		}
		DISCARD_TEXT(keyword)
	}

}
#line 301 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 401 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	unsigned int count = BinaryInter__read_next(fh, &eloc);
	
{
#line 434 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	grid_extent = BinaryInter__read_next(fh, &eloc);
	if (grid_extent > 0) {
		grid = (inter_ti *) Memory__calloc((int) grid_extent, sizeof(inter_ti),
			INTER_BYTECODE_MREASON);
		for (inter_ti i=0; i<grid_extent; i++) grid[i] = 0;
		for (inter_ti i=0; i<count; i++) {
			unsigned int original_ID = BinaryInter__read_next(fh, &eloc);
			inter_ti n;
			switch (i) {
				case 0: n = InterTree__global_scope(I)->resource_ID; break;
				case 1: n = InterTree__root_package(I)->resource_ID; break;
				default: n = InterWarehouse__create_resource(warehouse); break;
			}
			if (original_ID >= grid_extent) {
				original_ID = grid_extent-1;
				BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5200);
			}
			grid[original_ID] = n;
		}
	}

}
#line 402 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 479 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	for (inter_ti i=0; i<count; i++) {
		unsigned int original_ID = BinaryInter__read_next(fh, &eloc);
		if ((original_ID == 0) || (original_ID >= grid_extent)) {
			BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5201);
			original_ID = grid_extent - 1;
		}
		inter_ti ID = grid[original_ID];
		unsigned int X = BinaryInter__read_next(fh, &eloc);
		switch (X) {
			case TEXT_IRSRC:          
{
#line 513 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	text_stream *txt = Str__new();
	InterWarehouse__create_ref_at(warehouse, ID, STORE_POINTER_text_stream(txt), NULL);
	BinaryInter__read_text(fh, txt, &eloc);

}
#line 488 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			case SYMBOLS_TABLE_IRSRC: 
{
#line 534 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_symbols_table *tab = InterWarehouse__get_symbols_table(warehouse, ID);
	if (tab == NULL) {
		tab = InterSymbolsTable__new(ID);
		InterWarehouse__create_ref_at(warehouse, ID,
			STORE_POINTER_inter_symbols_table(tab), NULL);
	}
	unsigned int symbol_ID = 0;
	while (BinaryInter__read_word(fh, &symbol_ID)) {
		if (symbol_ID == 0) break;
		TEMPORARY_TEXT(identifier)
		unsigned int st = BinaryInter__read_next(fh, &eloc);
		unsigned int flags = BinaryInter__read_next(fh, &eloc);
		BinaryInter__read_text(fh, identifier, &eloc);
		inter_symbol *S = InterSymbolsTable__symbol_from_name_creating_at_ID(tab,
			identifier, symbol_ID);
		InterSymbol__set_type(S, (int) st);
		InterSymbol__set_persistent_flags(S, (int) flags);
		
{
#line 593 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	unsigned int bm = BinaryInter__read_next(fh, &eloc);
	S->annotations.boolean_annotations |= (bm / 0x20);
	unsigned int L = bm & 0x1f;
	for (unsigned int i=0; i<L; i++) {
		unsigned int c1 = BinaryInter__read_next(fh, &eloc);
		unsigned int c2 = BinaryInter__read_next(fh, &eloc);
		inter_annotation IA = SymbolAnnotation__from_pair(c1, c2);
		if (SymbolAnnotation__is_invalid(IA))
			BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5203);
		if ((grid) && (IA.annot->iatype == TEXTUAL_IATYPE))
			IA.annot_value = grid[IA.annot_value];
		SymbolAnnotation__set(-1, S, IA);
	}

}
#line 551 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
		if (InterSymbol__is_plug(S)) {
			TEMPORARY_TEXT(N)
			BinaryInter__read_text(fh, N, &eloc);
			Wiring__wire_to_name(S, N);
			DISCARD_TEXT(N)
		}
		LOGIF(INTER_BINARY, "Read symbol $3\n", S);
		DISCARD_TEXT(identifier)
	}

}
#line 489 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			case NODE_LIST_IRSRC:     
{
#line 679 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	if (InterWarehouse__get_node_list(warehouse, ID) == 0)
		InterWarehouse__create_ref_at(warehouse, ID,
			STORE_POINTER_inter_node_list(InterNodeList__new()), NULL);

}
#line 490 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			case PACKAGE_REF_IRSRC:   
{
#line 638 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	unsigned int parent_package_resource_ID = BinaryInter__read_next(fh, &eloc);
	unsigned int flags = BinaryInter__read_next(fh, &eloc);
	unsigned int symbols_table_resource_ID = BinaryInter__read_next(fh, &eloc);
	inter_package *parent = NULL;
	if (parent_package_resource_ID != 0) {
		if (grid) parent_package_resource_ID = grid[parent_package_resource_ID];
		parent = InterWarehouse__get_package(warehouse, parent_package_resource_ID);
	}
	inter_package *stored_package = InterWarehouse__get_package(warehouse, ID);
	if (stored_package == NULL) {
		stored_package = InterPackage__new(I, ID);
		InterWarehouse__create_ref_at(warehouse, ID,
			STORE_POINTER_inter_package(stored_package), stored_package);
	}
	InterPackage__set_persistent_flags(stored_package, (int) flags);
	if (symbols_table_resource_ID != 0) {
		if (grid) symbols_table_resource_ID = grid[symbols_table_resource_ID];
		InterPackage__set_scope(stored_package,
			InterWarehouse__get_symbols_table(warehouse, symbols_table_resource_ID));
	}
	TEMPORARY_TEXT(N)
	BinaryInter__read_text(fh, N, &eloc);
	LargeScale__note_package_name(I, stored_package, N);
	DISCARD_TEXT(N)

}
#line 491 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			default: BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5202);
		}
	}

}
#line 403 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;

}
#line 302 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 713 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	unsigned int S1_table_ID = 0;
	while (BinaryInter__read_word(fh, &S1_table_ID)) {
		if (S1_table_ID == 0) break;
		if (grid) S1_table_ID = grid[S1_table_ID];
		inter_symbols_table *S1_table = InterWarehouse__get_symbols_table(warehouse, S1_table_ID);
		if (S1_table == NULL)
			BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5204);
		unsigned int S1_symbol_ID = 0;
		while (BinaryInter__read_word(fh, &S1_symbol_ID)) {
			if (S1_symbol_ID == 0) break;
			unsigned int S2_table_ID = BinaryInter__read_next(fh, &eloc);
			if (grid) S2_table_ID = grid[S2_table_ID];
			unsigned int S2_symbol_ID = BinaryInter__read_next(fh, &eloc);
			inter_symbols_table *S2_table = InterWarehouse__get_symbols_table(warehouse, S2_table_ID);
			if (S1_table == NULL)
				BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5205);
			inter_symbol *S1 = InterSymbolsTable__symbol_from_ID(S1_table, S1_symbol_ID);
			inter_symbol *S2 = InterSymbolsTable__symbol_from_ID(S2_table, S2_symbol_ID);
			if ((S1 == NULL) || (S2 == NULL))
				BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5206);
			Wiring__wire_to(S1, S2);
		}
	}

}
#line 303 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 765 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	unsigned int X = 0;
	while (BinaryInter__read_word(fh, &X)) {
		inter_package *owner = NULL;
		int extent = (int) X;
		
{
#line 788 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	eloc.error_offset = (size_t) ftell(fh) - PREFRAME_SIZE;
	if ((extent < 2) || ((long int) extent >= max_offset))
		BinaryInter__read_error(&eloc, ftell(fh), TL_IS_5207);
	unsigned int PID = 0;
	if (BinaryInter__read_word(fh, &PID)) {
		if (grid) PID = grid[PID];
		if (PID) owner = InterWarehouse__get_package(warehouse, PID);
	}

}
#line 769 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
		inter_tree_node *P = Inode__new_node(warehouse, I, extent-1, &eloc, owner);
		
{
#line 802 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	for (int i=0; i<extent-1; i++) {
		unsigned int word = BinaryInter__read_next(fh, &eloc);
		P->W.instruction[i] = word;
	}

}
#line 771 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
		
{
#line 824 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_error_message *E = NULL;
	if (grid) E = InterInstruction__transpose_construct(owner, P, grid, grid_extent);
	if (E) { InterErrors__issue(E); exit(1); }
	E = VerifyingInter__instruction(owner, P);
	if (E) { InterErrors__issue(E); exit(1); }

}
#line 772 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
		NodePlacement__move_to_moving_bookmark(P, &at);
	}

}
#line 304 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;

}
#line 279 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	if (grid) Memory__I7_array_free(grid, INTER_BYTECODE_MREASON,
		(int) grid_extent, sizeof(inter_ti));
	Primitives__index_primitives_in_tree(I);
	InterInstruction__resume_cross_referencing(I);
	InterInstruction__tree_lint(I);
	BinaryFiles__close(fh);
}

#line 288 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
void BinaryInter__write(filename *F, inter_tree *I) {
	LOGIF(INTER_FILE_READ, "(Writing binary inter file %f)\n", F);
	FILE *fh = BinaryFiles__open_for_writing(F);
	inter_warehouse *warehouse = InterTree__warehouse(I);
	
{
#line 307 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	
{
#line 346 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	BinaryFiles__write_int32(fh, (unsigned int) INTER_SHIBBOLETH);
	BinaryFiles__write_int32(fh, (unsigned int) 0);
	unsigned int v1 = 0, v2 = 0, v3 = 0;
	InterVersion__to_three_words(&v1, &v2, &v3);
	BinaryFiles__write_int32(fh, v1);
	BinaryFiles__write_int32(fh, v2);
	BinaryFiles__write_int32(fh, v3);

}
#line 307 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 387 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_annotation_form *IAF;
	LOOP_OVER(IAF, inter_annotation_form)
		if (IAF->annotation_ID != INVALID_IANN) {
			BinaryInter__write_word(fh, IAF->annotation_ID);
			BinaryInter__write_text(fh, IAF->annotation_keyword);
			BinaryInter__write_word(fh, (unsigned int) IAF->iatype);
		}
	BinaryInter__write_word(fh, INVALID_IANN);

}
#line 308 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 406 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_ti count = 0;
	LOOP_OVER_RESOURCE_IDS(n, I) count++;
	BinaryInter__write_word(fh, (unsigned int) count);
	
{
#line 456 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_ti max = 0;
	LOOP_OVER_RESOURCE_IDS(n, I)
		if (n+1 > max)
			max = n+1;
	BinaryInter__write_word(fh, (unsigned int) max);
	LOOP_OVER_RESOURCE_IDS(n, I)
		BinaryInter__write_word(fh, (unsigned int) n);

}
#line 409 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 497 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	LOOP_OVER_RESOURCE_IDS(ID, I) {
		inter_ti RT = InterWarehouse__resource_type_code(warehouse, ID);
		BinaryInter__write_word(fh, (unsigned int) ID);
		BinaryInter__write_word(fh, RT);
		switch (RT) {
			case TEXT_IRSRC:          
{
#line 518 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	text_stream *txt = InterWarehouse__get_text(warehouse, ID);
	BinaryInter__write_text(fh, txt);

}
#line 502 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			case SYMBOLS_TABLE_IRSRC: 
{
#line 563 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_symbols_table *T = InterWarehouse__get_symbols_table(warehouse, ID);
	if (T) {
		LOOP_OVER_SYMBOLS_TABLE(S, T) {
			BinaryInter__write_word(fh, S->symbol_ID);
			BinaryInter__write_word(fh, (unsigned int) InterSymbol__get_type(S));
			BinaryInter__write_word(fh, (unsigned int) InterSymbol__get_persistent_flags(S));
			BinaryInter__write_text(fh, InterSymbol__identifier(S));
			
{
#line 608 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_annotation_set *set = &(S->annotations);
	BinaryInter__write_word(fh,
		0x20*((unsigned int) set->boolean_annotations) +
		(unsigned int) LinkedLists__len(set->other_annotations));
	if (set->other_annotations) {
		inter_annotation *A;
		LOOP_OVER_LINKED_LIST(A, inter_annotation, set->other_annotations) {
			inter_ti c1 = 0, c2 = 0;
			SymbolAnnotation__to_pair(*A, &c1, &c2);
			BinaryInter__write_word(fh, (unsigned int) c1);
			BinaryInter__write_word(fh, (unsigned int) c2);
		}
	}

}
#line 570 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
			if (InterSymbol__is_plug(S)) {
				text_stream *N = Wiring__wired_to_name(S);
				BinaryInter__write_text(fh, N);
			}
		}
	}
	BinaryInter__write_word(fh, 0);

}
#line 503 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			case PACKAGE_REF_IRSRC:   
{
#line 664 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	inter_package *P = InterWarehouse__get_package(warehouse, ID);
	if (P == NULL) internal_error("no package for warehouse ID");
	inter_package *par = InterPackage__parent(P);
	if (par == NULL) BinaryInter__write_word(fh, 0);
	else BinaryInter__write_word(fh, (unsigned int) par->resource_ID);
	BinaryInter__write_word(fh, (unsigned int) InterPackage__get_persistent_flags(P));
	BinaryInter__write_word(fh, P->package_scope->resource_ID);
	BinaryInter__write_text(fh, InterPackage__name(P));

}
#line 504 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			case NODE_LIST_IRSRC:     
{
#line 684 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	;

}
#line 505 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
; break;
			default: internal_error("unimplemented resource type");
		}
	}

}
#line 410 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;

}
#line 309 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 738 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	LOOP_OVER_RESOURCE_IDS(ID, I) {
		inter_symbols_table *from_T = InterWarehouse__get_symbols_table(warehouse, ID);
		if (from_T) {
			int table_needed = FALSE;
			LOOP_OVER_SYMBOLS_TABLE(S, from_T) {
				if (Wiring__is_wired(S)) {
					if (table_needed == FALSE) {
						BinaryInter__write_word(fh, (unsigned int) ID);
						table_needed = TRUE;
					}
					inter_symbol *W = Wiring__wired_to(S);
					BinaryInter__write_word(fh, S->symbol_ID);
					BinaryInter__write_word(fh, W->owning_table->resource_ID);
					BinaryInter__write_word(fh, W->symbol_ID);
				}
			}
			if (table_needed) BinaryInter__write_word(fh, 0);
		}
	}
	BinaryInter__write_word(fh, 0);

}
#line 310 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 777 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	InterTree__traverse_root_only(I, BinaryInter__frame_writer, fh, -PACKAGE_IST);
	InterTree__traverse(I, BinaryInter__frame_writer, fh, NULL, 0);

}
#line 311 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;

}
#line 292 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	BinaryFiles__close(fh);
	BinaryInter__write_compression_statistics(STDOUT);
}

#line 781 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
void BinaryInter__frame_writer(inter_tree *I, inter_tree_node *P, void *state) {
	FILE *fh = (FILE *) state;
	
{
#line 798 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	BinaryInter__write_word(fh, (unsigned int) (P->W.extent + 1));
	BinaryInter__write_word(fh, (unsigned int) (Inode__get_package(P)->resource_ID));

}
#line 783 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
	
{
#line 808 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
	for (int i=0; i<P->W.extent; i++)
		BinaryInter__write_word(fh, (unsigned int) (P->W.instruction[i]));

}
#line 784 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
;
}

#line 833 "inter/bytecode-module/Chapter 3/Inter in Binary Files.w"
void BinaryInter__read_error(inter_error_location *eloc, long at, text_stream *err) {
	eloc->error_offset = (size_t) at;
	InterErrors__issue(InterErrors__plain(err, eloc));
	exit(1);
}

#line 11 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__read(inter_tree *I, filename *F) {
	LOGIF(INTER_FILE_READ, "Reading textual inter file %f\n", F);
	InterInstruction__suspend_cross_referencing(I);
	irl_state irl;
	irl.no_blank_lines_stacked = 0;
	inter_bookmark IBM = InterBookmark__at_start_of_this_repository(I);
	irl.write_pos = &IBM;
	TextFiles__read(F, FALSE, "can't open inter file", FALSE,
		TextualInter__read_line, 0, &irl);
	TextualInter__resolve_forward_references(I);
	Primitives__index_primitives_in_tree(I);
	InterInstruction__resume_cross_referencing(I);
	InterInstruction__tree_lint(I);
}

#line 38 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__read_line(text_stream *line, text_file_position *tfp, void *state) {
	irl_state *irl = (irl_state *) state;
	inter_error_location eloc = InterErrors__file_location(line, tfp);
	if (Str__len(line) == 0) { irl->no_blank_lines_stacked++; return; }
	for (int i=0; i<irl->no_blank_lines_stacked; i++) {
		inter_error_location b_eloc = InterErrors__file_location(TL_IS_5208, tfp);
		inter_error_message *E =
			TextualInter__parse_single_line(Str__new(), &b_eloc, irl->write_pos);
		if (E) InterErrors__issue(E);
	}
	irl->no_blank_lines_stacked = 0;
	inter_error_message *E =
		TextualInter__parse_single_line(line, &eloc, irl->write_pos);
	if (E) InterErrors__issue(E);
}

#line 65 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
inter_error_message *TextualInter__parse_single_line(text_stream *line,
	inter_error_location *eloc, inter_bookmark *write_pos) {
	inter_line_parse ilp;
	ilp.line = line;
	ilp.mr = Regexp__create_mr();
	ilp.set = SymbolAnnotation__new_annotation_set();
	ilp.indent_level = 0;
	
{
#line 89 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	LOOP_THROUGH_TEXT(P, ilp.line) {
		inchar32_t c = Str__get(P);
		if (c == '\t') ilp.indent_level++;
		else if (c == ' ') return InterErrors__plain(
			TL_IS_5209, eloc);
		else break;
	}
	Str__trim_white_space(ilp.line);
	if (Str__len(ilp.line) == 0) PUT_TO(ilp.line, '#');

}
#line 72 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 110 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	while ((InterBookmark__package(write_pos)) &&
		(InterPackage__is_a_root_package(InterBookmark__package(write_pos)) == FALSE) &&
		(ilp.indent_level <= InterBookmark__baseline(write_pos)))
		InterBookmark__move_into_package(write_pos,
			InterPackage__parent(InterBookmark__package(write_pos)));

}
#line 73 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 123 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	int quoted = FALSE, cutoff = -1;
	for (int i = 0; i < Str__len(ilp.line); i++) {
		inchar32_t c = Str__get_at(ilp.line, i);
		if (c == '"') quoted = quoted?FALSE:TRUE;
		else if (c == '\\') i++;
		else if ((quoted == FALSE) && (i > 0) &&
			(Characters__is_whitespace(Str__get_at(ilp.line, i-1))) &&
			(c == '_') && (Str__get_at(ilp.line, i+1) == '_')) {
			if (cutoff == -1) cutoff = i-1;
			TEMPORARY_TEXT(annot)
			while ((i < Str__len(ilp.line)) &&
				((quoted) ||
					(Characters__is_whitespace(Str__get_at(ilp.line, i)) == FALSE))) {
				c = Str__get_at(ilp.line, i);
				if ((c == '"') && (Str__get_at(ilp.line, i-1) != '\\'))
					quoted = quoted?FALSE:TRUE;
				PUT_TO(annot, c);
				i++;
			}
			inter_error_message *E = NULL;
			inter_annotation IA = SymbolAnnotation__read_annotation(
				InterBookmark__tree(write_pos), annot, eloc, &E);
			if (E) return E;
			SymbolAnnotation__write_to_set(IA.annot->iatype, &(ilp.set), IA);
			DISCARD_TEXT(annot)
		}
	}
	if (cutoff >= 0) Str__put_at(ilp.line, cutoff, 0);

}
#line 74 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	return InterInstruction__match(&ilp, eloc, write_pos);
}

#line 157 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
inter_symbol *TextualInter__new_symbol(inter_error_location *eloc, inter_symbols_table *T,
	text_stream *name, inter_error_message **E) {
	*E = NULL;
	inter_symbol *S = InterSymbolsTable__symbol_from_name(T, name);
	if (S) {
		if (InterSymbol__misc_but_undefined(S)) return S;
		*E = InterErrors__quoted(TL_IS_5210, name, eloc);
		return NULL;
	}
	return InterSymbolsTable__symbol_from_name_creating(T, name);
}

#line 175 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
inter_symbol *TextualInter__find_symbol(inter_bookmark *IBM, inter_error_location *eloc,
	text_stream *name, inter_ti construct, inter_error_message **E) {
	return TextualInter__find_symbol_in_table(InterBookmark__scope(IBM), eloc, name, construct, E);
}
inter_symbol *TextualInter__find_symbol_in_table(inter_symbols_table *T, inter_error_location *eloc,
	text_stream *name, inter_ti construct, inter_error_message **E) {
	*E = NULL;
	inter_symbol *S = NULL;
	if (Str__get_first_char(name) == '/')
		
{
#line 203 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	S = InterSymbolsTable__URL_to_symbol(InterPackage__tree(InterSymbolsTable__package(T)), name);
	if (S == NULL) {
		TEMPORARY_TEXT(leaf)
		LOOP_THROUGH_TEXT(pos, name) {
			inchar32_t c = Str__get(pos);
			if (c == '/') Str__clear(leaf);
			else PUT_TO(leaf, c);
		}
		if (Str__len(leaf) == 0) {
			*E = InterErrors__quoted(TL_IS_5212, name, eloc);
			return NULL;
		}
		S = InterSymbolsTable__symbol_from_name(T, leaf);
		if (!((S) && (Wiring__is_wired_to_name(S)) &&
				(Str__eq(Wiring__wired_to_name(S), name)))) {
			S = InterSymbolsTable__create_with_unique_name(T, leaf);
			Wiring__wire_to_name(S, name);
		}
		DISCARD_TEXT(leaf)
		return S;
	}

}
#line 184 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else
		S = InterSymbolsTable__symbol_from_name(T, name);
	if (S == NULL) {
		*E = InterErrors__quoted(TL_IS_5211, name, eloc); return NULL;
	}
	if (construct != 0) 
{
#line 229 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if (InterSymbol__defined_elsewhere(S)) return S;
	if (InterSymbol__misc_but_undefined(S)) return S;
	inter_tree_node *D = InterSymbol__definition(S);
	if ((D) && (Inode__isnt(D, construct))) {
		text_stream *err = Str__new();
		WRITE_TO(err, "symbol has type %d not %d: ", Inode__get_construct_ID(D), construct);
		InterSymbolsTable__write_symbol_URL(err, S);
		*E = InterErrors__quoted(err, name, eloc); return NULL;
	}

}
#line 190 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	return S;
}

#line 245 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
inter_symbol *TextualInter__find_global_symbol(inter_bookmark *IBM, inter_error_location *eloc,
	text_stream *name, inter_ti construct, inter_error_message **E) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_symbols_table *T = InterTree__global_scope(I);
	*E = NULL;
	inter_symbol *S = InterSymbolsTable__symbol_from_name(T, name);
	if (S == NULL) {
		*E = InterErrors__quoted(TL_IS_5213, name, eloc); return NULL;
	}
	if (construct != 0) 
{
#line 229 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if (InterSymbol__defined_elsewhere(S)) return S;
	if (InterSymbol__misc_but_undefined(S)) return S;
	inter_tree_node *D = InterSymbol__definition(S);
	if ((D) && (Inode__isnt(D, construct))) {
		text_stream *err = Str__new();
		WRITE_TO(err, "symbol has type %d not %d: ", Inode__get_construct_ID(D), construct);
		InterSymbolsTable__write_symbol_URL(err, S);
		*E = InterErrors__quoted(err, name, eloc); return NULL;
	}

}
#line 254 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	return S;
}

#line 264 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__resolve_forward_references(inter_tree *I) {
	inter_error_location eloc = InterErrors__file_location(NULL, NULL);
	InterTree__traverse(I, TextualInter__rfr_visitor, &eloc, NULL, PACKAGE_IST);
}

#line 269 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__rfr_visitor(inter_tree *I, inter_tree_node *P, void *state) {
	inter_error_location *eloc = (inter_error_location *) state;
	inter_package *pack = PackageInstruction__at_this_head(P);
	if (pack == NULL) internal_error("no package defined here");
	inter_symbols_table *T = InterPackage__scope(pack);
	if (T == NULL) internal_error("package with no symbols");
	for (int i=0; i<T->symbol_array_size; i++) {
		inter_symbol *S = T->symbol_array[i];
		if (Wiring__is_wired_to_name(S)) {
			if (InterSymbol__is_plug(S)) continue;
			
{
#line 302 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	text_stream *N = Wiring__wired_to_name(S);
	inter_symbol *S_to;
	if (Str__get_first_char(N) == '/')
		S_to = InterSymbolsTable__URL_to_symbol(InterPackage__tree(pack), N);
	else
		S_to = InterSymbolsTable__symbol_from_name(T, N);
	if (S_to == NULL)
		InterErrors__issue(InterErrors__quoted(TL_IS_5214, N, eloc));
	else if (InterSymbol__is_socket(S))
		Wiring__make_socket_to(S, S_to);
	else
		Wiring__wire_to(S, S_to);

}
#line 279 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
		}
	}
}

#line 326 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__writer(OUTPUT_STREAM, char *format_string, void *vI) {
	inter_tree *I = (inter_tree *) vI;
	TextualInter__write(OUT, I, NULL);
}

#line 340 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__write(OUTPUT_STREAM, inter_tree *I, int (*filter)(inter_tree_node *)) {
	if (I == NULL) { WRITE("<no-inter>\n"); return; }
	textual_write_state tws;
	tws.to = OUT;
	tws.filter = filter;
	InterTree__traverse_root_only(I, TextualInter__visitor, &tws, -PACKAGE_IST);
	InterTree__traverse(I, TextualInter__visitor, &tws, NULL, 0);
}
void TextualInter__write_package(OUTPUT_STREAM, inter_tree *I, inter_package *pack) {
	if (I == NULL) { WRITE("<no-inter>\n"); return; }
	textual_write_state tws;
	tws.to = OUT;
	tws.filter = NULL;
	InterTree__traverse(I, TextualInter__visitor, &tws, pack, 0);
}
void TextualInter__visitor(inter_tree *I, inter_tree_node *P, void *state) {
	textual_write_state *tws = (textual_write_state *) state;
	if ((tws->filter) && ((*(tws->filter))(P) == FALSE)) return;
	inter_error_message *E = InterInstruction__write_construct_text(tws->to, P);
	if (E) InterErrors__issue(E);
}

#line 365 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__write_symbol(OUTPUT_STREAM, inter_symbol *S) {
	if (Wiring__is_wired(S)) {
		InterSymbolsTable__write_symbol_URL(OUT, Wiring__cable_end(S));
	} else if (S) {
		WRITE("%S", InterSymbol__identifier(S));
	} else {
		WRITE("<invalid-symbol>");
	}
}

#line 375 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__write_symbol_from(OUTPUT_STREAM, inter_tree_node *P, int field) {
	inter_symbol *S = InterSymbolsTable__symbol_from_ID_not_following(
		InterPackage__scope_of(P), P->W.instruction[field]);
	TextualInter__write_symbol(OUT, S);
}

#line 384 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__write_text(OUTPUT_STREAM, text_stream *S) {
	WRITE("\"");
	LOOP_THROUGH_TEXT(P, S) {
		inchar32_t c = Str__get(P);
		if (c == 9) { WRITE("\\t"); continue; }
		if (c == 10) { WRITE("\\n"); continue; }
		if (c == '"') { WRITE("\\\""); continue; }
		if (c == '\\') { WRITE("\\\\"); continue; }
		PUT(c);
	}
	WRITE("\"");
}

#line 397 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
inter_error_message *TextualInter__parse_literal_text(text_stream *parsed_text,
	text_stream *S, int from, int to, inter_error_location *eloc) {
	inter_error_message *E = NULL;
	int literal_mode = FALSE;
	LOOP_THROUGH_TEXT(pos, S) {
		if ((pos.index < from) || (pos.index > to)) continue;
		inchar32_t c = Str__get(pos);
		if (literal_mode == FALSE) {
			if (c == '\\') { literal_mode = TRUE; continue; }
		} else {
			switch (c) {
				case '\\': break;
				case '"': break;
				case 't': c = 9; break;
				case 'n': c = 10; break;
				default: E = InterErrors__plain(TL_IS_5215, eloc); break;
			}
		}
		if (TextualInter__char_acceptable(c) == FALSE)
			E = InterErrors__quoted(TL_IS_5216, S, eloc);
		PUT_TO(parsed_text, c);
		literal_mode = FALSE;
	}
	if (E) Str__clear(parsed_text);
	return E;
}

#line 424 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
int TextualInter__char_acceptable(inchar32_t c) {
	if ((c < 0x20) && (c != 0x09) && (c != 0x0a)) return FALSE;
	return TRUE;
}

#line 435 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__write_pair(OUTPUT_STREAM, inter_tree_node *P, inter_pair pair) {
	inter_tree *I = Inode__tree(P);

	     if (InterValuePairs__is_number(pair))         
{
#line 494 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	switch (InterValuePairs__to_base(pair)) {
		case 10: WRITE("%d", InterValuePairs__to_number(pair)); break;
		case 2:
		case 16: WRITE("0x%x", InterValuePairs__to_number(pair)); break;
		default: WRITE("???"); break;
	}

}
#line 438 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else if (InterValuePairs__is_text(pair))           
{
#line 539 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	TextualInter__write_text(OUT, InterValuePairs__to_text(I, pair));

}
#line 439 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else if (InterValuePairs__is_real(pair))           
{
#line 554 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	WRITE("r");
	TextualInter__write_text(OUT, InterValuePairs__to_textual_real(I, pair));

}
#line 440 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else if (InterValuePairs__is_singular_dword(pair)) 
{
#line 571 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	WRITE("dw");
	TextualInter__write_text(OUT, InterValuePairs__to_dictionary_word(I, pair));

}
#line 441 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else if (InterValuePairs__is_plural_dword(pair))   
{
#line 585 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	WRITE("dwp");
	TextualInter__write_text(OUT, InterValuePairs__to_dictionary_word(I, pair));

}
#line 442 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else if (InterValuePairs__is_glob(pair))           
{
#line 602 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	WRITE("glob");
	TextualInter__write_text(OUT, InterValuePairs__to_glob_text(I, pair));

}
#line 443 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else if (InterValuePairs__is_undef(pair))          
{
#line 649 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	WRITE("!undef");

}
#line 444 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else if (InterValuePairs__is_symbolic(pair))       
{
#line 621 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	TextualInter__write_symbol(OUT,
		InterValuePairs__to_symbol_not_following(pair, InterPackage__scope_of(P)));

}
#line 445 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"

	else WRITE("<invalid-value-type>");
}

#line 449 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
inter_error_message *TextualInter__parse_pair(text_stream *line, inter_error_location *eloc,
	inter_bookmark *IBM, inter_type type_wanted, text_stream *S, inter_pair *pair) {
	inter_symbols_table *scope = InterBookmark__scope(IBM);
	inter_tree *I = InterBookmark__tree(IBM);

	inchar32_t first_char = Str__get_first_char(S);
	inchar32_t last_char = Str__get_last_char(S);
	int is_identifier = FALSE;
	if ((Characters__isalpha(first_char)) || (first_char == '_')) {
		is_identifier = TRUE;
		LOOP_THROUGH_TEXT(pos, S)
			if ((Characters__isalpha(Str__get(pos)) == FALSE) &&
				(Characters__isdigit(Str__get(pos)) == FALSE) &&
				(Str__get(pos) != '_'))
				is_identifier = FALSE;
	}
	int quoted_from = -1, quoted_to = -1;
	if (last_char == '"') {
		for (int i=0; i<Str__len(S); i++)
			if (Str__get_at(S, i) == '"') {
				quoted_from = i+1;
				quoted_to = Str__len(S)-2;
				if (quoted_from > quoted_to+1)
					return InterErrors__quoted(TL_IS_5217, S, eloc);
				break;
			}
	}
	if ((Str__get_at(S, 0) == '#') && (Str__get_at(S, 1) == '#')) is_identifier = TRUE;

	
{
#line 502 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	inchar32_t c = first_char;
	if ((c == '-') || (Characters__isdigit(c))) {
		int sign = 1, from = 0;
		unsigned int base = 10;
		if (Str__prefix_eq(S, TL_IS_5219, 1)) { sign = -1; from = 1; }
		if (Str__prefix_eq(S, TL_IS_5220, 2)) { base = 2; from = 2; }
		if (Str__prefix_eq(S, TL_IS_5221, 2)) { base = 16; from = 2; }
		long long int N = 0;
		LOOP_THROUGH_TEXT(pos, S) {
			if (pos.index < from) continue;
			inchar32_t c = Str__get(pos), d = 0;
			if ((c >= 'a') && (c <= 'z')) d = c-'a'+10;
			else if ((c >= 'A') && (c <= 'Z')) d = c-'A'+10;
			else if ((c >= '0') && (c <= '9')) d = c-'0';
			else return InterErrors__quoted(TL_IS_5222, S, eloc);
			if (d > base)
				return InterErrors__quoted(TL_IS_5223, S, eloc);
			N = base*N + (long long int) d;
			if (pos.index > 34) return InterErrors__quoted(TL_IS_5224, S, eloc);
		}
		N = sign*N;
		if (base == 10) {
			if (InterTypes__literal_is_in_range(N, type_wanted) == FALSE)
				return InterErrors__quoted(TL_IS_5225, S, eloc);
		} else {
			if (InterTypes__unsigned_literal_is_in_range(N, type_wanted) == FALSE)
				return InterErrors__quoted(TL_IS_5226, S, eloc);
		}
		if (sign == -1) *pair = InterValuePairs__signed_number((int) N);
		else *pair = InterValuePairs__number_in_base((inter_ti) N, base);
		return NULL;
	}

}
#line 478 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 542 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if (quoted_from == 1) {
		TEMPORARY_TEXT(text)
		inter_error_message *E =
			TextualInter__parse_literal_text(text, S, quoted_from, quoted_to, eloc);
		*pair = InterValuePairs__from_text(IBM, text);
		DISCARD_TEXT(text)
		return E;
	}

}
#line 479 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 558 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if ((quoted_from == 2) && (Str__begins_with_wide_string(S, U"r"))) {
		TEMPORARY_TEXT(text)
		inter_error_message *E =
			TextualInter__parse_literal_text(text, S, quoted_from, quoted_to, eloc);
		*pair = InterValuePairs__real_from_I6_notation(IBM, text);
		DISCARD_TEXT(text)
		return E;
	}

}
#line 480 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 575 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if ((quoted_from == 3) && (Str__begins_with_wide_string(S, U"dw"))) {
		TEMPORARY_TEXT(text)
		inter_error_message *E =
			TextualInter__parse_literal_text(text, S, quoted_from, quoted_to, eloc);
		*pair = InterValuePairs__from_singular_dword(IBM, text);
		DISCARD_TEXT(text)
		return E;
	}

}
#line 481 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 589 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if ((quoted_from == 4) && (Str__begins_with_wide_string(S, U"dwp"))) {
		TEMPORARY_TEXT(text)
		inter_error_message *E =
			TextualInter__parse_literal_text(text, S, quoted_from, quoted_to, eloc);
		*pair = InterValuePairs__from_plural_dword(IBM, text);
		DISCARD_TEXT(text)
		return E;
	}

}
#line 482 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 606 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if ((quoted_from == 5) && (Str__begins_with_wide_string(S, U"glob"))) {
		TEMPORARY_TEXT(text)
		inter_error_message *E =
			TextualInter__parse_literal_text(text, S, quoted_from, quoted_to, eloc);
		*pair = InterValuePairs__glob(IBM, text);
		DISCARD_TEXT(text)
		return E;
	}

}
#line 483 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 625 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if (first_char == '/') {
		inter_symbol *symb = InterSymbolsTable__wire_to_URL(I, S, InterBookmark__scope(IBM));
		
{
#line 639 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	inter_type symbol_type = InterTypes__of_symbol(symb);
	inter_error_message *E = InterTypes__can_be_used_as(symbol_type, type_wanted, S, eloc);
	if (E) return E;
	*pair = InterValuePairs__symbolic(IBM, symb);
	return NULL;

}
#line 627 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	}
	if (is_identifier) {
		inter_symbol *symb = InterSymbolsTable__symbol_from_name(scope, S);
		if (symb) 
{
#line 639 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	inter_type symbol_type = InterTypes__of_symbol(symb);
	inter_error_message *E = InterTypes__can_be_used_as(symbol_type, type_wanted, S, eloc);
	if (E) return E;
	*pair = InterValuePairs__symbolic(IBM, symb);
	return NULL;

}
#line 631 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
		symb = InterSymbolsTable__create_with_unique_name(InterBookmark__scope(IBM), S);
		*pair = InterValuePairs__symbolic(IBM, symb);
		InterSymbol__set_flag(symb, SPECULATIVE_ISYMF);
		return NULL;
	}

}
#line 484 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;
	
{
#line 652 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
	if (Str__eq(S, TL_IS_5227)) {
		*pair = InterValuePairs__undef();
		return NULL;
	}

}
#line 485 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
;

	return InterErrors__quoted(TL_IS_5218, S, eloc);
}

#line 663 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__write_optional_type_marker(OUTPUT_STREAM, inter_tree_node *P, int field) {
	inter_type type = InterTypes__from_TID_in_field(P, field);
	if (type.type_name) {
		WRITE("("); TextualInter__write_symbol_from(OUT, P, field); WRITE(") ");
	} else if (InterTypes__is_unchecked(type) == FALSE) {
		WRITE("("); InterTypes__write_type(OUT, type); WRITE(") ");
	}
}

#line 672 "inter/bytecode-module/Chapter 3/Inter in Text Files.w"
void TextualInter__write_compulsory_type_marker(OUTPUT_STREAM, inter_tree_node *P, int field) {
	inter_type type = InterTypes__from_TID_in_field(P, field);
	if (type.type_name) {
		TextualInter__write_symbol_from(OUT, P, field);
	} else if (InterTypes__is_unchecked(type) == FALSE) {
		InterTypes__write_type(OUT, type);
	}
}

#line 18 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__instruction(inter_package *owner, inter_tree_node *P) {
	if (Inode__get_vflag(P) == FALSE) {
		Inode__set_vflag(P);
		inter_construct *IC = NULL;
		inter_error_message *E = InterInstruction__get_construct(P, &IC);
		if (E) return E;
		
{
#line 33 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
	if ((P->W.extent < IC->min_extent) || (P->W.extent > IC->max_extent)) {
		text_stream *msg = Str__new();
		WRITE_TO(msg, "%S instruction has extent %d words, which is not between %d and %d",
			IC->construct_name, P->W.extent, IC->min_extent, IC->max_extent);
		return Inode__error(P, msg, NULL);
	}

}
#line 24 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
;
		if (IC->symbol_defn_field >= 0) 
{
#line 51 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
	if (P->W.extent < IC->symbol_defn_field) return Inode__error(P, TL_IS_5228, NULL);
	inter_symbols_table *T = InterPackage__scope(owner);
	inter_ti SID = P->W.instruction[IC->symbol_defn_field];
	inter_symbol *S = InterSymbolsTable__symbol_from_ID_not_following(T, SID);
	if ((IC->construct_ID == LOCAL_IST) || (IC->construct_ID == LABEL_IST)) {
		if (T == NULL) return Inode__error(P, TL_IS_5229, NULL);
		
{
#line 80 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
	if (S == NULL) {
		E = Inode__error(P, TL_IS_5233, NULL);
	} else if (InterSymbol__is_defined(S) == FALSE) {
		InterSymbol__define(S, P);
	} else  {
		E = Inode__error(P, TL_IS_5234, InterSymbol__identifier(S));
	}

}
#line 57 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
;
	} else {
		if (T == NULL) T = Inode__globals(P);
		
{
#line 65 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
	if (S == NULL) {
		E = Inode__error(P, TL_IS_5230, NULL);
	} else if (Wiring__is_wired(S)) {
		inter_symbol *CE = Wiring__cable_end(S);
		LOG("This is $6 but $3 ~~> $3 in $6\n",
			InterPackage__container(P), S, CE, InterPackage__container(CE->definition));
		E = Inode__error(P, TL_IS_5231,
			InterSymbol__identifier(S));
	} else if (InterSymbol__misc_but_undefined(S)) {
		InterSymbol__define(S, P);
	} else  {
		E = Inode__error(P, TL_IS_5232, InterSymbol__identifier(S));
	}

}
#line 60 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
;
	}
	if (E) return E;

}
#line 25 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
;
		
{
#line 99 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
	E = InterInstruction__verify(owner, IC, P);

}
#line 26 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
;
		return E;
	}
	return NULL;
}

#line 113 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__SID_field(inter_package *owner, inter_tree_node *P,
	int field, inter_ti construct) {
	return VerifyingInter__SID(owner, P, P->W.instruction[field], construct);
}

#line 118 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__SID(inter_package *owner, inter_tree_node *P,
	inter_ti SID, inter_ti construct) {
	inter_symbols_table *T = InterPackage__scope(owner);
	if (T == NULL) T = Inode__globals(P);
	inter_symbol *S = InterSymbolsTable__symbol_from_ID(T, SID);
	if (S == NULL) return Inode__error(P, TL_IS_5235, NULL);
	inter_tree_node *D = InterSymbol__definition(S);
	if (InterSymbol__defined_elsewhere(S)) return NULL;
	if (InterSymbol__misc_but_undefined(S)) return NULL;
	if ((construct != INVALID_IST) && (D) && (Inode__isnt(D, construct))) {
		text_stream *err = Str__new();
		WRITE_TO(err, "symbol has type %d not %d: ", Inode__get_construct_ID(D), construct);
		InterSymbolsTable__write_symbol_URL(err, S);
		return Inode__error(P, err, InterSymbol__identifier(S));
	}
	return NULL;
}

#line 140 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__GSID_field(inter_tree_node *P, int field,
	inter_ti construct) {
	inter_ti GSID = P->W.instruction[field];
	inter_symbol *S = InterSymbolsTable__symbol_from_ID(Inode__globals(P), GSID);
	if (S == NULL) return Inode__error(P, TL_IS_5236, NULL);
	inter_tree_node *D = InterSymbol__definition(S);
	if (InterSymbol__defined_elsewhere(S)) return NULL;
	if (InterSymbol__misc_but_undefined(S)) return NULL;
	if (D == NULL) return Inode__error(P, TL_IS_5237, InterSymbol__identifier(S));
	if ((Inode__isnt(D, construct)) &&
		(InterSymbol__defined_elsewhere(S) == FALSE) &&
		(InterSymbol__misc_but_undefined(S) == FALSE))
		return Inode__error(P, TL_IS_5238, InterSymbol__identifier(S));
	return NULL;
}

#line 160 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__POID_field(inter_package *owner, inter_tree_node *P,
	int field) {
	inter_ti POID = P->W.instruction[field];
	inter_symbols_table *T = InterPackage__scope(owner);
	if (T == NULL) T = Inode__globals(P);
	inter_symbol *S = InterSymbolsTable__symbol_from_ID(T, POID);
	if (S == NULL) return Inode__error(P, TL_IS_5239, NULL);
	inter_tree_node *D = InterSymbol__definition(S);
	if (InterSymbol__defined_elsewhere(S)) return NULL;
	if (InterSymbol__misc_but_undefined(S)) return NULL;
	if (D == NULL)
		return Inode__error(P, TL_IS_5240, InterSymbol__identifier(S));
	if ((Inode__isnt(D, TYPENAME_IST)) &&
		(InterSymbol__defined_elsewhere(S) == FALSE) &&
		(Inode__isnt(D, INSTANCE_IST)) &&
		(InterSymbol__misc_but_undefined(S) == FALSE))
			return Inode__error(P, TL_IS_5241,
				InterSymbol__identifier(S));
	return NULL;
}

#line 185 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__constructor_field(inter_tree_node *P, int field) {
	inter_ti ID = P->W.instruction[field];
	if (InterTypes__is_valid_constructor_code(ID) == FALSE)
		return Inode__error(P, TL_IS_5242, NULL);
	return NULL;
}

#line 196 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__TID_field(inter_package *owner, inter_tree_node *P,
	int field) {
	inter_ti TID = P->W.instruction[field];
	if (TID == 0) return NULL;
	if (InterTypes__is_valid_constructor_code(TID)) return NULL;
	return VerifyingInter__SID(owner, P, TID, TYPENAME_IST);
}

#line 207 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__text_field(inter_package *owner, inter_tree_node *P,
	int field) {
	inter_ti text_ID = P->W.instruction[field];
	inter_warehouse *W = InterTree__warehouse(Inode__tree(P));
	if (InterWarehouse__known_type_code(W, text_ID) == TEXT_IRSRC) return NULL;
	return Inode__error(P, TL_IS_5243, NULL);
}

#line 218 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__node_list_field(inter_package *owner, inter_tree_node *P,
	int field) {
	inter_ti text_ID = P->W.instruction[field];
	inter_warehouse *W = InterTree__warehouse(Inode__tree(P));
	if (InterWarehouse__known_type_code(W, text_ID) == NODE_LIST_IRSRC) return NULL;
	return Inode__error(P, TL_IS_5244, NULL);
}

#line 229 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__symbols_table_field(inter_package *owner,
	inter_tree_node *P, int field) {
	inter_ti text_ID = P->W.instruction[field];
	inter_warehouse *W = InterTree__warehouse(Inode__tree(P));
	if (InterWarehouse__known_type_code(W, text_ID) == SYMBOLS_TABLE_IRSRC) return NULL;
	return Inode__error(P, TL_IS_5245, NULL);
}

#line 240 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__package_field(inter_package *owner,
	inter_tree_node *P, int field) {
	inter_ti text_ID = P->W.instruction[field];
	inter_warehouse *W = InterTree__warehouse(Inode__tree(P));
	if (InterWarehouse__known_type_code(W, text_ID) == PACKAGE_REF_IRSRC) return NULL;
	return Inode__error(P, TL_IS_5246, NULL);
}

#line 252 "inter/bytecode-module/Chapter 3/Verifying Inter.w"
inter_error_message *VerifyingInter__data_pair_fields(inter_package *owner,
	inter_tree_node *P, int first_field, inter_type type) {
	return InterValuePairs__verify(owner, P, InterValuePairs__get(P, first_field), type);
}

#line 45 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__number(inter_ti N) {
	inter_pair pair;
	pair.data_format = DECIMAL_IVAL;
	pair.data_content = N;
	return pair;
}

#line 52 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__number_in_base(inter_ti N, unsigned int b) {
	inter_pair pair;
	switch (b) {
		case 2: pair.data_format = BINARY_IVAL; break;
		case 10: pair.data_format = DECIMAL_IVAL; break;
		case 16: pair.data_format = HEX_IVAL; break;
		default: internal_error("only bases 2, 10, 16 are supported");
	}
	pair.data_content = N;
	return pair;
}

#line 64 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__signed_number(int N) {
	inter_pair pair;
	pair.data_format = SIGNED_IVAL;
	pair.data_content = (inter_ti) N;
	return pair;
}

#line 71 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__number_from_I6_notation(text_stream *S, int *overflow_flag) {
	if (overflow_flag) *overflow_flag = FALSE;
	int sign = 1, from = 0;
	unsigned int base = 10; long long int overflow_point = 0x7fffffff;
	if (Str__prefix_eq(S, TL_IS_5247, 1)) { sign = -1; from = 1; overflow_point = 0x80000000; }
	if (Str__prefix_eq(S, TL_IS_5248, 1)) { base = 16; from = 1; overflow_point = 0x100000000; }
	if (Str__prefix_eq(S, TL_IS_5249, 2)) { base = 2; from = 2; overflow_point = 0x100000000; }
	long long int N = 0;
	LOOP_THROUGH_TEXT(pos, S) {
		if (pos.index < from) continue;
		inchar32_t c = Str__get(pos), d = 0;
		if ((c >= 'a') && (c <= 'z')) d = c-'a'+10;
		else if ((c >= 'A') && (c <= 'Z')) d = c-'A'+10;
		else if ((c >= '0') && (c <= '9')) d = c-'0';
		else return InterValuePairs__undef();
		if (d >= base) return InterValuePairs__undef();
		N = base*N + (long long int) d;
		if ((N >= overflow_point) || (pos.index > 34)) {
			if (overflow_flag) *overflow_flag = TRUE;
			return InterValuePairs__undef();
		}
	}
	return InterValuePairs__number((inter_ti) (sign*N));
}

#line 96 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_ti InterValuePairs__to_number(inter_pair pair) {
	if (InterValuePairs__is_number(pair)) return pair.data_content;
	return 0;
}

#line 101 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_ti InterValuePairs__to_base(inter_pair pair) {
	switch (pair.data_format) {
		case DECIMAL_IVAL: return 10;
		case SIGNED_IVAL: return 10;
		case HEX_IVAL: return 16;
		case BINARY_IVAL: return 2;
	}
	return 0;
}

#line 114 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_number(inter_pair pair) {
	if ((pair.data_format == DECIMAL_IVAL) ||
		(pair.data_format == HEX_IVAL) ||
		(pair.data_format == BINARY_IVAL) ||
		(pair.data_format == SIGNED_IVAL))
		return TRUE;
	return FALSE;
}

#line 123 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_one(inter_pair pair) {
	if ((InterValuePairs__is_number(pair)) &&
		(pair.data_content == 1)) return TRUE;
	return FALSE;
}

#line 129 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_zero(inter_pair pair) {
	if ((InterValuePairs__is_number(pair)) &&
		(pair.data_content == 0)) return TRUE;
	return FALSE;
}

#line 139 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__from_text(inter_bookmark *IBM, text_stream *text) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_ti ID = InterWarehouse__create_text(InterTree__warehouse(I), pack);
	text_stream *text_storage = InterWarehouse__get_text(InterTree__warehouse(I), ID);
	Str__copy(text_storage, text);
	inter_pair pair;
	pair.data_format = TEXTUAL_IVAL;
	pair.data_content = ID;
	return pair;
}

#line 151 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
text_stream *InterValuePairs__to_text(inter_tree *I, inter_pair pair) {
	if (InterValuePairs__is_text(pair))
		return InterWarehouse__get_text(InterTree__warehouse(I), pair.data_content);
	return NULL;
}

#line 160 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_text(inter_pair pair) {
	if (pair.data_format == TEXTUAL_IVAL) return TRUE;
	return FALSE;
}

#line 174 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__real(inter_bookmark *IBM, double g) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_ti ID = InterWarehouse__create_text(InterTree__warehouse(I), pack);
	text_stream *text_storage = InterWarehouse__get_text(InterTree__warehouse(I), ID);
	if (g > 0) WRITE_TO(text_storage, "+");
	WRITE_TO(text_storage, "%g", g);
	inter_pair pair;
	pair.data_format = REAL_IVAL;
	pair.data_content = ID;
	return pair;
}

#line 191 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__real_from_I6_notation(inter_bookmark *IBM, text_stream *S) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_ti ID = InterWarehouse__create_text(InterTree__warehouse(I), pack);
	text_stream *text_storage = InterWarehouse__get_text(InterTree__warehouse(I), ID);
	LOOP_THROUGH_TEXT(pos, S)
		if (Str__get(pos) != '$')
			PUT_TO(text_storage, Str__get(pos));
	inter_pair pair;
	pair.data_format = REAL_IVAL;
	pair.data_content = ID;
	return pair;
}

#line 205 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
text_stream *InterValuePairs__to_textual_real(inter_tree *I, inter_pair pair) {
	if (InterValuePairs__is_real(pair))
		return InterWarehouse__get_text(InterTree__warehouse(I), pair.data_content);
	return NULL;
}

#line 214 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_real(inter_pair pair) {
	if (pair.data_format == REAL_IVAL) return TRUE;
	return FALSE;
}

#line 231 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__from_singular_dword(inter_bookmark *IBM, text_stream *word) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_ti ID = InterWarehouse__create_text(InterTree__warehouse(I), pack);
	text_stream *text_storage = InterWarehouse__get_text(InterTree__warehouse(I), ID);
	Str__copy(text_storage, word);
	inter_pair pair;
	pair.data_format = DWORD_IVAL;
	pair.data_content = ID;
	return pair;
}

#line 243 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__from_plural_dword(inter_bookmark *IBM, text_stream *word) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_ti ID = InterWarehouse__create_text(InterTree__warehouse(I), pack);
	text_stream *text_storage = InterWarehouse__get_text(InterTree__warehouse(I), ID);
	Str__copy(text_storage, word);
	inter_pair pair;
	pair.data_format = PDWORD_IVAL;
	pair.data_content = ID;
	return pair;
}

#line 255 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
text_stream *InterValuePairs__to_dictionary_word(inter_tree *I, inter_pair pair) {
	if (InterValuePairs__is_dword(pair))
		return InterWarehouse__get_text(InterTree__warehouse(I), pair.data_content);
	return NULL;
}

#line 264 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_dword(inter_pair pair) {
	if ((pair.data_format == DWORD_IVAL) || (pair.data_format == PDWORD_IVAL)) return TRUE;
	return FALSE;
}

#line 269 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_singular_dword(inter_pair pair) {
	if (pair.data_format == DWORD_IVAL) return TRUE;
	return FALSE;
}

#line 274 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_plural_dword(inter_pair pair) {
	if (pair.data_format == PDWORD_IVAL) return TRUE;
	return FALSE;
}

#line 287 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__symbolic(inter_bookmark *IBM, inter_symbol *S) {
	return InterValuePairs__symbolic_in(InterBookmark__package(IBM), S);
}

#line 291 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__symbolic_in(inter_package *pack, inter_symbol *S) {
	inter_tree *I = InterPackage__tree(pack);
	if (S == NULL) internal_error("no symbol");
	inter_pair pair;
	pair.data_format = SYMBOLIC_IVAL;
	pair.data_content = InterSymbolsTable__id_from_symbol(I, pack, S);
	return pair;
}

#line 300 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_symbol *InterValuePairs__to_symbol(inter_pair pair, inter_symbols_table *T) {
	if (InterValuePairs__is_symbolic(pair))
		return InterSymbolsTable__symbol_from_ID(T, pair.data_content);
	return NULL;
}

#line 306 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_symbol *InterValuePairs__to_symbol_not_following(inter_pair pair, inter_symbols_table *T) {
	if (InterValuePairs__is_symbolic(pair))
		return InterSymbolsTable__symbol_from_ID_not_following(T, pair.data_content);
	return NULL;
}

#line 312 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_symbol *InterValuePairs__to_symbol_in(inter_pair pair, inter_package *pack) {
	return InterValuePairs__to_symbol(pair, InterPackage__scope(pack));
}

#line 316 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_symbol *InterValuePairs__to_symbol_at(inter_pair pair, inter_tree_node *P) {
	return InterValuePairs__to_symbol(pair, InterPackage__scope_of(P));
}

#line 323 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_symbolic(inter_pair pair) {
	if (pair.data_format == SYMBOLIC_IVAL) return TRUE;
	return FALSE;
}

#line 340 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__glob(inter_bookmark *IBM, text_stream *text) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_ti ID = InterWarehouse__create_text(InterTree__warehouse(I), pack);
	text_stream *text_storage = InterWarehouse__get_text(InterTree__warehouse(I), ID);
	Str__copy(text_storage, text);
	inter_pair pair;
	pair.data_format = GLOB_IVAL;
	pair.data_content = ID;
	return pair;
}

#line 352 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
text_stream *InterValuePairs__to_glob_text(inter_tree *I, inter_pair pair) {
	if (InterValuePairs__is_glob(pair))
		return InterWarehouse__get_text(InterTree__warehouse(I), pair.data_content);
	return NULL;
}

#line 361 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_glob(inter_pair pair) {
	if (pair.data_format == GLOB_IVAL) return TRUE;
	return FALSE;
}

#line 372 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__undef(void) {
	inter_pair pair;
	pair.data_format = UNDEF_IVAL;
	pair.data_content = 0;
	return pair;
}

#line 382 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
int InterValuePairs__is_undef(inter_pair pair) {
	if (pair.data_format == UNDEF_IVAL) return TRUE;
	return FALSE;
}

#line 393 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__get(inter_tree_node *P, int field) {
	inter_pair pair;
	pair.data_format = P->W.instruction[field];
	pair.data_content = P->W.instruction[field+1];
	return pair;
}

#line 400 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
void InterValuePairs__set(inter_tree_node *P, int field, inter_pair pair) {
	P->W.instruction[field] = pair.data_format;
	P->W.instruction[field+1] = pair.data_content;
}

#line 410 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_ti InterValuePairs__to_word1(inter_pair pair) {
	return pair.data_format;
}
inter_ti InterValuePairs__to_word2(inter_pair pair) {
	return pair.data_content;
}

#line 423 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_pair InterValuePairs__transpose(inter_pair pair, inter_ti *grid, inter_ti grid_extent,
	inter_error_message **E) {
	switch (pair.data_format) {
		case DWORD_IVAL:
		case PDWORD_IVAL:
		case TEXTUAL_IVAL:
		case REAL_IVAL:
		case GLOB_IVAL:
			pair.data_content = grid[pair.data_content];
			break;
	}
	return pair;
}

#line 443 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
inter_error_message *InterValuePairs__verify(inter_package *owner, inter_tree_node *P,
	inter_pair pair, inter_type type) {
	inter_symbols_table *scope = InterPackage__scope(owner);
	if (scope == NULL) scope = Inode__globals(P);
	if (InterValuePairs__is_number(pair)) 
{
#line 462 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
	long long int I = (signed_inter_ti) pair.data_content;
	if (InterTypes__literal_is_in_range(I, type) == FALSE)
		return Inode__error(P, TL_IS_5251, NULL);
	return NULL;

}
#line 447 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"

	switch (pair.data_format) {
		case SYMBOLIC_IVAL: 
{
#line 468 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
	inter_symbol *symb = InterSymbolsTable__symbol_from_ID(scope, pair.data_content);
	if (symb == NULL) return Inode__error(P, TL_IS_5252, NULL);
	if (InterSymbol__misc_but_undefined(symb)) return NULL;
	if (InterSymbol__defined_elsewhere(symb)) return NULL;
	if (InterTypes__expresses_value(symb) == FALSE)
		return Inode__error(P, TL_IS_5253, InterSymbol__identifier(symb));
	inter_type symbol_type = InterTypes__of_symbol(symb);
	return InterTypes__can_be_used_as(symbol_type, type,
		InterSymbol__identifier(symb), Inode__get_error_location(P));

}
#line 449 "inter/bytecode-module/Chapter 3/Inter Value Pairs.w"
;
		case DWORD_IVAL:
		case PDWORD_IVAL:
		case TEXTUAL_IVAL:
		case REAL_IVAL:
		case GLOB_IVAL:
		case UNDEF_IVAL:
			return NULL;
	}
	return Inode__error(P, TL_IS_5250, NULL);
}

#line 51 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__is_valid_constructor_code(inter_ti constructor) {
	if ((constructor < MIN_INTER_TYPE_CONSTRUCTOR) ||
		(constructor > MAX_INTER_TYPE_CONSTRUCTOR)) return FALSE;
	return TRUE;
}

#line 72 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type_constructor inter_type_constructors[MAX_INTER_TYPE_CONSTRUCTOR + 1];

#line 78 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
void InterTypes__initialise_constructors(void) {
	InterTypes__init_con(UNCHECKED_ITCONC,   TL_IS_5254,   -2147483648, 2147483647, FALSE,  TRUE, 0);
	InterTypes__init_con(INT32_ITCONC,       TL_IS_5255,       -2147483648, 2147483647, FALSE,  TRUE, 0);
	InterTypes__init_con(INT16_ITCONC,       TL_IS_5256,            -32768,      32767, FALSE,  TRUE, 0);
	InterTypes__init_con(INT8_ITCONC,        TL_IS_5257,               -128,        127, FALSE,  TRUE, 0);
	InterTypes__init_con(INT2_ITCONC,        TL_IS_5258,                  0,          1, FALSE,  TRUE, 0);
	InterTypes__init_con(REAL_ITCONC,        TL_IS_5259,        -2147483648, 2147483647, FALSE,  TRUE, 0);
	InterTypes__init_con(TEXT_ITCONC,        TL_IS_5260,        -2147483648, 2147483647, FALSE,  TRUE, 0);
	InterTypes__init_con(ENUM_ITCONC,        TL_IS_5261,        -2147483648, 2147483647,  TRUE,  TRUE, 0);
	InterTypes__init_con(LIST_ITCONC,        TL_IS_5262,        -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(ACTIVITY_ITCONC,    TL_IS_5263,    -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(COLUMN_ITCONC,      TL_IS_5264,      -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(TABLE_ITCONC,       TL_IS_5265,       -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(FUNCTION_ITCONC,    TL_IS_5266,    -2147483648, 2147483647, FALSE, FALSE, 2);
	InterTypes__init_con(STRUCT_ITCONC,      TL_IS_5267,      -2147483648, 2147483647, FALSE, FALSE, 0);
	InterTypes__init_con(RELATION_ITCONC,    TL_IS_5268,    -2147483648, 2147483647, FALSE, FALSE, 2);
	InterTypes__init_con(DESCRIPTION_ITCONC, TL_IS_5269, -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(RULE_ITCONC,        TL_IS_5270,        -2147483648, 2147483647, FALSE, FALSE, 2);
	InterTypes__init_con(RULEBOOK_ITCONC,    TL_IS_5271,    -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(EQUATED_ITCONC,     TL_IS_5272,            -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(UNARY_COV_ITCONC,   TL_IS_5273,   -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(UNARY_CON_ITCONC,   TL_IS_5274,   -2147483648, 2147483647, FALSE, FALSE, 1);
	InterTypes__init_con(BINARY_COV_COV_ITCONC, TL_IS_5275, -2147483648, 2147483647, FALSE, FALSE, 2);
	InterTypes__init_con(BINARY_COV_CON_ITCONC, TL_IS_5276, -2147483648, 2147483647, FALSE, FALSE, 2);
	InterTypes__init_con(BINARY_CON_COV_ITCONC, TL_IS_5277, -2147483648, 2147483647, FALSE, FALSE, 2);
	InterTypes__init_con(BINARY_CON_CON_ITCONC, TL_IS_5278, -2147483648, 2147483647, FALSE, FALSE, 2);
	InterTypes__init_con(VOID_ITCONC,        TL_IS_5279,                  1,          0, FALSE,  TRUE, 0);
}

#line 110 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type_constructor *InterTypes__init_con(inter_ti ID, text_stream *name,
	int range_from, int range_to, int en, int base, int arity) {
	if (InterTypes__is_valid_constructor_code(ID) == FALSE)
		internal_error("constructor ID out of range");

	inter_type_constructor *IDT = &(inter_type_constructors[ID]);
	IDT->constructor_ID = ID;
	IDT->constructor_keyword = Str__duplicate(name);
	IDT->min_value = range_from;
	IDT->max_value = range_to;
	IDT->is_enumerated = en;
	IDT->is_base = base;
	IDT->arity = arity;

	return IDT;
}

#line 131 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type_constructor *InterTypes__constructor_from_ID(inter_ti ID) {
	if (InterTypes__is_valid_constructor_code(ID)) return &(inter_type_constructors[ID]);
	return NULL;
}

#line 136 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type_constructor *InterTypes__constructor_from_name(text_stream *name) {
	for (inter_ti ID = MIN_INTER_TYPE_CONSTRUCTOR; ID <= MAX_INTER_TYPE_CONSTRUCTOR; ID++) {
		inter_type_constructor *itc = &(inter_type_constructors[ID]);
		if (Str__eq(itc->constructor_keyword, name))
			return itc;
	}
	return NULL;
}

#line 212 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__from_constructor_code(inter_ti constructor_code) {
	if (InterTypes__is_valid_constructor_code(constructor_code) == FALSE)
		internal_error("invalid constructor code");
	inter_type type;
	type.underlying_constructor = constructor_code;
	type.type_name = NULL;
	return type;
}

#line 221 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__from_type_name(inter_symbol *S) {
	if (S) {
		inter_type type;
		type.underlying_constructor = TypenameInstruction__constructor(S);
		type.type_name = S;
		return type;
	}
	return InterTypes__unchecked();
}

#line 234 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_symbol *InterTypes__type_name(inter_type type) {
	return type.type_name;
}

#line 238 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type_constructor *InterTypes__constructor(inter_type type) {
	inter_type_constructor *itc = InterTypes__constructor_from_ID(type.underlying_constructor);
	if (itc == NULL) itc = InterTypes__constructor_from_ID(UNCHECKED_ITCONC);
	return itc;
}

#line 244 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_ti InterTypes__constructor_code(inter_type type) {
	return InterTypes__constructor(type)->constructor_ID;
}

#line 253 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__unchecked(void) {
	return InterTypes__from_constructor_code(UNCHECKED_ITCONC);
}

#line 257 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__is_unchecked(inter_type type) {
	if (InterTypes__constructor_code(type) == UNCHECKED_ITCONC) return TRUE;
	return FALSE;
}

#line 267 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__arity_is_possible(inter_type type, int arity) {
	inter_type_constructor *itc = InterTypes__constructor(type);
	if (itc->arity == (int) arity) return TRUE;
	if (itc->constructor_ID == TABLE_ITCONC)
		if (arity == 0) return TRUE;
	if ((itc->constructor_ID == FUNCTION_ITCONC) ||
		(itc->constructor_ID == RULE_ITCONC) ||
		(itc->constructor_ID == STRUCT_ITCONC)) {
		if (itc->arity <= (int) arity) return TRUE;
	}
	return FALSE;
}

#line 280 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__type_arity(inter_type type) {
	inter_symbol *type_name = InterTypes__type_name(type);
	if (type_name) return TypenameInstruction__arity(type_name);
	return InterTypes__constructor(type)->arity;
}

#line 286 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__type_operand(inter_type type, int n) {
	inter_symbol *type_name = InterTypes__type_name(type);
	if (type_name) return TypenameInstruction__operand_type(InterTypes__type_name(type), n);
	return InterTypes__unchecked();
}

#line 295 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__from_TID(inter_symbols_table *T, inter_ti TID) {
	if (TID >= SYMBOL_BASE_VAL)
		return InterTypes__from_type_name(InterSymbolsTable__symbol_from_ID(T, TID));
	if (InterTypes__is_valid_constructor_code(TID))
		return InterTypes__from_constructor_code(TID);
	return InterTypes__unchecked();
}

#line 303 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__from_TID_in_field(inter_tree_node *P, int field) {
	return InterTypes__from_TID(InterPackage__scope(Inode__get_package(P)),
		P->W.instruction[field]);
}

#line 311 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_ti InterTypes__to_TID(inter_symbols_table *T, inter_type type) {
	if (type.type_name)
		return InterSymbolsTable__id_from_symbol_in_table(T, type.type_name);
	return type.underlying_constructor;
}

#line 317 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_ti InterTypes__to_TID_at(inter_bookmark *IBM, inter_type type) {
	if (type.type_name)
		return InterSymbolsTable__id_at_bookmark(IBM, type.type_name);
	return type.underlying_constructor;
}

#line 342 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
void InterTypes__initialise_isstd(inter_semisimple_type_description *results) {
	results->constructor_code = UNCHECKED_ITCONC;
	results->arity = 0;
	results->capacity = DEFAULT_SIZE_OF_ISSTD_OPERAND_ARRAY;
	results->operand_TIDs = results->default_operand_TIDs;
}

#line 349 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
void InterTypes__add_operand_to_isstd(inter_semisimple_type_description *results,
	inter_symbols_table *T, inter_type type) {
	inter_ti TID = InterTypes__to_TID(T, type);
	if (results->arity >= results->capacity) {
		inter_ti *extended = (inter_ti *) Memory__calloc(2*results->capacity, sizeof(inter_ti),
			INTER_BYTECODE_MREASON);
		for (int i=0; i<2*results->capacity; i++)
			if (i < results->capacity)
				extended[i] = results->operand_TIDs[i];
			else
				extended[i] = 0;
		
{
#line 379 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (results->capacity > DEFAULT_SIZE_OF_ISSTD_OPERAND_ARRAY)
		Memory__I7_array_free(results->operand_TIDs, INTER_BYTECODE_MREASON,
			results->capacity, sizeof(inter_ti));

}
#line 360 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
		results->capacity = 2*results->capacity;
		results->operand_TIDs = extended;
	}
	results->operand_TIDs[(results->arity)++] = TID;
}

#line 372 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
void InterTypes__dispose_of_isstd(inter_semisimple_type_description *results) {
	results->constructor_code = UNCHECKED_ITCONC;
	results->arity = 0;
	
{
#line 379 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (results->capacity > DEFAULT_SIZE_OF_ISSTD_OPERAND_ARRAY)
		Memory__I7_array_free(results->operand_TIDs, INTER_BYTECODE_MREASON,
			results->capacity, sizeof(inter_ti));

}
#line 375 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
}

#line 386 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_error_message *InterTypes__parse_semisimple(text_stream *text, inter_symbols_table *T,
	inter_error_location *eloc, inter_semisimple_type_description *results) {
	results->constructor_code = UNCHECKED_ITCONC;
	results->arity = 0;
	inter_error_message *E = NULL;
	match_results mr = Regexp__create_mr();

	
{
#line 411 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"rulebook of (%C+)")) {
		results->constructor_code = RULEBOOK_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 393 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 420 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"list of (%C+)")) {
		results->constructor_code = LIST_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 394 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 429 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"activity on (%C+)")) {
		results->constructor_code = ACTIVITY_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 395 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 438 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"column of (%C+)")) {
		results->constructor_code = COLUMN_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 396 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 447 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"table of (%C+)")) {
		results->constructor_code = TABLE_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 397 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 456 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"description of (%C+)")) {
		results->constructor_code = DESCRIPTION_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 398 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 465 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"relation of (%C+) to (%C+)")) {
		results->constructor_code = RELATION_ITCONC;
		inter_type X_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, X_type);
		if (E == NULL) {
			inter_type Y_type = InterTypes__parse_simple(T, eloc, mr.exp[1], &E);
			InterTypes__add_operand_to_isstd(results, T, Y_type);
		} else {
			InterTypes__add_operand_to_isstd(results, T, InterTypes__unchecked());
		}
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 399 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 480 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if ((Regexp__match(&mr, text, U"(function) (%c+?) -> (%c+)")) ||
		(Regexp__match(&mr, text, U"(rule) (%c+?) -> (%c+)"))) {
		if (Str__eq(mr.exp[0], TL_IS_5281)) results->constructor_code = FUNCTION_ITCONC;
		else results->constructor_code = RULE_ITCONC;
		text_stream *from = mr.exp[1];
		text_stream *to = mr.exp[2];
		inter_error_message *returned_E = NULL;
		if (Str__eq(from, TL_IS_5282)) {
			InterTypes__add_operand_to_isstd(results, T,
				InterTypes__from_constructor_code(VOID_ITCONC));
		} else {
			match_results mr3 = Regexp__create_mr();
			while (Regexp__match(&mr3, from, U" *(%C+) *(%c*)")) {
				inter_type arg_type = InterTypes__parse_simple(T, eloc, mr3.exp[0], &E);
				InterTypes__add_operand_to_isstd(results, T, arg_type);
				if ((E) && (returned_E == NULL)) returned_E = E;
				Str__copy(from, mr3.exp[1]);
			}
		}
		if (Str__eq(to, TL_IS_5283)) {
			InterTypes__add_operand_to_isstd(results, T,
				InterTypes__from_constructor_code(VOID_ITCONC));
		} else {
			inter_type res_type = InterTypes__parse_simple(T, eloc, to, &E);
			if ((E) && (returned_E == NULL)) returned_E = E;
			InterTypes__add_operand_to_isstd(results, T, res_type);
		}
		Regexp__dispose_of(&mr);
		return returned_E;
	}

}
#line 400 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 512 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"struct (%c+)")) {
		results->constructor_code = STRUCT_ITCONC;
		text_stream *elements = mr.exp[0];
		inter_error_message *returned_E = NULL;
		match_results mr3 = Regexp__create_mr();
		while (Regexp__match(&mr3, elements, U" *(%C+) *(%c*)")) {
			inter_type arg_type = InterTypes__parse_simple(T, eloc, mr3.exp[0], &E);
			if ((E) && (returned_E == NULL)) returned_E = E;
			Str__copy(elements, mr3.exp[1]);
			InterTypes__add_operand_to_isstd(results, T, arg_type);
		}
		Regexp__dispose_of(&mr);
		return returned_E;
	}

}
#line 401 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 528 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (Regexp__match(&mr, text, U"unary-cov (%C+)")) {
		results->constructor_code = UNARY_COV_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}
	if (Regexp__match(&mr, text, U"unary-con (%C+)")) {
		results->constructor_code = UNARY_CON_ITCONC;
		inter_type conts_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, conts_type);
		Regexp__dispose_of(&mr);
		return E;
	}
	if (Regexp__match(&mr, text, U"binary-cov-cov (%C+) and (%C+)")) {
		results->constructor_code = BINARY_COV_COV_ITCONC;
		inter_type X_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, X_type);
		if (E == NULL) {
			inter_type Y_type = InterTypes__parse_simple(T, eloc, mr.exp[1], &E);
			InterTypes__add_operand_to_isstd(results, T, Y_type);
		} else {
			InterTypes__add_operand_to_isstd(results, T, InterTypes__unchecked());
		}
		Regexp__dispose_of(&mr);
		return E;
	}
	if (Regexp__match(&mr, text, U"binary-cov-con (%C+) and (%C+)")) {
		results->constructor_code = BINARY_COV_CON_ITCONC;
		inter_type X_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, X_type);
		if (E == NULL) {
			inter_type Y_type = InterTypes__parse_simple(T, eloc, mr.exp[1], &E);
			InterTypes__add_operand_to_isstd(results, T, Y_type);
		} else {
			InterTypes__add_operand_to_isstd(results, T, InterTypes__unchecked());
		}
		Regexp__dispose_of(&mr);
		return E;
	}
	if (Regexp__match(&mr, text, U"binary-con-cov (%C+) and (%C+)")) {
		results->constructor_code = BINARY_CON_COV_ITCONC;
		inter_type X_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, X_type);
		if (E == NULL) {
			inter_type Y_type = InterTypes__parse_simple(T, eloc, mr.exp[1], &E);
			InterTypes__add_operand_to_isstd(results, T, Y_type);
		} else {
			InterTypes__add_operand_to_isstd(results, T, InterTypes__unchecked());
		}
		Regexp__dispose_of(&mr);
		return E;
	}
	if (Regexp__match(&mr, text, U"binary-con-con (%C+) and (%C+)")) {
		results->constructor_code = BINARY_CON_CON_ITCONC;
		inter_type X_type = InterTypes__parse_simple(T, eloc, mr.exp[0], &E);
		InterTypes__add_operand_to_isstd(results, T, X_type);
		if (E == NULL) {
			inter_type Y_type = InterTypes__parse_simple(T, eloc, mr.exp[1], &E);
			InterTypes__add_operand_to_isstd(results, T, Y_type);
		} else {
			InterTypes__add_operand_to_isstd(results, T, InterTypes__unchecked());
		}
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 402 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 596 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	inter_type_constructor *itc = InterTypes__constructor_from_name(text);
	if (itc) {
		results->constructor_code = itc->constructor_ID;
		if (itc->constructor_ID == VOID_ITCONC)
			return InterErrors__quoted(TL_IS_5284, text, eloc);
		Regexp__dispose_of(&mr);
		return NULL;
	}

}
#line 403 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	
{
#line 606 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	inter_symbol *typename_s = NULL;
	if (Str__get_first_char(text) == '/') {
		typename_s = InterSymbolsTable__wire_to_URL(
			InterPackage__tree(InterSymbolsTable__package(T)), text, T);
		if (typename_s == NULL)
			return InterErrors__quoted(TL_IS_5285, text, eloc);
	} else {
		typename_s = TextualInter__find_symbol_in_table(T, eloc, text, TYPENAME_IST, &E);
	}
	if (typename_s) {
		results->constructor_code = EQUATED_ITCONC;
		InterTypes__add_operand_to_isstd(results, T, InterTypes__from_type_name(typename_s));
		Regexp__dispose_of(&mr);
		return NULL;
	}
	if (E) {
		Regexp__dispose_of(&mr);
		return E;
	}

}
#line 404 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;

	Regexp__dispose_of(&mr);
	return InterErrors__quoted(TL_IS_5280, text, eloc);
}

#line 632 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__parse_simple(inter_symbols_table *T, inter_error_location *eloc,
	text_stream *text, inter_error_message **E) {
	if (Str__len(text) > 0) {
		inter_semisimple_type_description parsed_description;
		InterTypes__initialise_isstd(&parsed_description);
		*E = InterTypes__parse_semisimple(text, T, eloc, &parsed_description);
		if (*E) return InterTypes__unchecked();
		if (parsed_description.constructor_code == EQUATED_ITCONC) {
			inter_type type = InterTypes__from_TID(T, parsed_description.operand_TIDs[0]);
			InterTypes__dispose_of_isstd(&parsed_description);
			return type;
		}
		int over_complex = FALSE;
		for (int i=0; i<parsed_description.arity; i++)
			if (parsed_description.operand_TIDs[i] != UNCHECKED_ITCONC)
				over_complex = TRUE;
		if (over_complex)  {
			InterTypes__dispose_of_isstd(&parsed_description);
			*E = InterErrors__quoted(TL_IS_5286, text, eloc);
			return InterTypes__unchecked();
		}
		inter_type type = InterTypes__from_constructor_code(parsed_description.constructor_code);
		InterTypes__dispose_of_isstd(&parsed_description);
		return type;
	}
	return InterTypes__unchecked();
}

#line 666 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
void InterTypes__write_type(OUTPUT_STREAM, inter_type type) {
	if (type.type_name) {
		InterSymbolsTable__write_symbol_URL(OUT, type.type_name);
	} else {
		InterTypes__write_type_longhand(OUT, type);
	}
}

#line 674 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
void InterTypes__write_typename_definition(OUTPUT_STREAM, inter_symbol *type_name) {
	InterTypes__write_type_longhand(OUT, InterTypes__from_type_name(type_name));
}

#line 681 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
void InterTypes__write_type_longhand(OUTPUT_STREAM, inter_type type) {
	inter_type_constructor *itc = InterTypes__constructor(type);
	WRITE("%S", itc->constructor_keyword);
	switch (itc->constructor_ID) {
		case EQUATED_ITCONC:
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 0));
			break;
		case DESCRIPTION_ITCONC:
		case COLUMN_ITCONC:
		case RULEBOOK_ITCONC:
		case LIST_ITCONC:
			WRITE(" of ");
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 0));
			break;
		case ACTIVITY_ITCONC:
			WRITE(" on ");
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 0));
			break;
		case RELATION_ITCONC:
			WRITE(" of ");
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 0));
			WRITE(" to ");
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 1));
			break;
		case FUNCTION_ITCONC:
		case RULE_ITCONC: {
			int arity = InterTypes__type_arity(type);
			for (int i=0; i<arity; i++) {
				WRITE(" ");
				if (i == arity - 1) WRITE("-> ");
				InterTypes__write_type(OUT, InterTypes__type_operand(type, i));
			}
			break;
		}
		case STRUCT_ITCONC: {
			int arity = InterTypes__type_arity(type);
			for (int i=0; i<arity; i++) {
				WRITE(" ");
				InterTypes__write_type(OUT, InterTypes__type_operand(type, i));
			}
			break;
		}
		case UNARY_COV_ITCONC:
		case UNARY_CON_ITCONC:
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 0));
			break;
		case BINARY_COV_COV_ITCONC:
		case BINARY_CON_COV_ITCONC:
		case BINARY_COV_CON_ITCONC:
		case BINARY_CON_CON_ITCONC:
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 0));
			WRITE(" and ");
			InterTypes__write_type(OUT, InterTypes__type_operand(type, 0));
			break;
	}
}

#line 742 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__is_enumerated(inter_type type) {
	inter_type_constructor *itc = InterTypes__constructor(type);
	if (itc->is_enumerated) return TRUE;
	return FALSE;
}

#line 748 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__literal_is_in_range(long long int N, inter_type type) {
	inter_type_constructor *itc = InterTypes__constructor(type);
	if ((N < itc->min_value) || (N > itc->max_value)) return FALSE;
	return TRUE;
}

#line 755 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__unsigned_literal_is_in_range(long long int N, inter_type type) {
	inter_type_constructor *itc = InterTypes__constructor(type);
	if ((N < 0) || (N > itc->max_value - itc->min_value)) return FALSE;
	return TRUE;
}

#line 770 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_error_message *InterTypes__can_be_used_as(inter_type A, inter_type B,
	text_stream *S, inter_error_location *eloc) {
	inter_type_constructor *A_itc = InterTypes__constructor(A);
	inter_type_constructor *B_itc = InterTypes__constructor(B);

	if ((A_itc->constructor_ID == UNCHECKED_ITCONC) ||
		(B_itc->constructor_ID == UNCHECKED_ITCONC))
		return NULL;

	if (A_itc->is_base != B_itc->is_base) 
{
#line 886 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	text_stream *err = Str__new();
	WRITE_TO(err, "value '%S' has type ", S);
	InterTypes__write_type(err, A);
	WRITE_TO(err, " which is not a ");
	InterTypes__write_type(err, B);
	return InterErrors__plain(err, eloc);

}
#line 779 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;

	if (A_itc->is_base) {
		if (A_itc->constructor_ID != B_itc->constructor_ID) 
{
#line 793 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	switch (A_itc->constructor_ID) {
		case INT2_ITCONC:
			if ((B_itc->constructor_ID == INT8_ITCONC) ||
				(B_itc->constructor_ID == INT16_ITCONC) ||
				(B_itc->constructor_ID == INT32_ITCONC)) return NULL;
			break;
		case INT8_ITCONC:
			if ((B_itc->constructor_ID == INT16_ITCONC) ||
				(B_itc->constructor_ID == INT32_ITCONC)) return NULL;
			break;
		case INT16_ITCONC:
			if (B_itc->constructor_ID == INT32_ITCONC) return NULL;
			break;
	}
	
{
#line 886 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	text_stream *err = Str__new();
	WRITE_TO(err, "value '%S' has type ", S);
	InterTypes__write_type(err, A);
	WRITE_TO(err, " which is not a ");
	InterTypes__write_type(err, B);
	return InterErrors__plain(err, eloc);

}
#line 807 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;

}
#line 782 "inter/bytecode-module/Chapter 3/Inter Data Types.w"

		else 
{
#line 814 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	if (A_itc->constructor_ID == ENUM_ITCONC) {
		inter_symbol *typenameB_s = B.type_name;
		inter_symbol *typenameA_s = A.type_name;
		if ((typenameB_s) && (typenameA_s) &&
			(TypenameInstruction__is_a(typenameA_s, typenameB_s) == FALSE))
			
{
#line 886 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	text_stream *err = Str__new();
	WRITE_TO(err, "value '%S' has type ", S);
	InterTypes__write_type(err, A);
	WRITE_TO(err, " which is not a ");
	InterTypes__write_type(err, B);
	return InterErrors__plain(err, eloc);

}
#line 819 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	}
	return NULL;

}
#line 783 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	} else {
		if (A_itc->constructor_ID != B_itc->constructor_ID) 
{
#line 826 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	
{
#line 886 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	text_stream *err = Str__new();
	WRITE_TO(err, "value '%S' has type ", S);
	InterTypes__write_type(err, A);
	WRITE_TO(err, " which is not a ");
	InterTypes__write_type(err, B);
	return InterErrors__plain(err, eloc);

}
#line 826 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;

}
#line 785 "inter/bytecode-module/Chapter 3/Inter Data Types.w"

		else 
{
#line 836 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	inter_error_message *operand_E = NULL;
	switch (A_itc->constructor_ID) {
		case STRUCT_ITCONC:
		case FUNCTION_ITCONC:
		case UNARY_COV_ITCONC:
		case UNARY_CON_ITCONC:
		case BINARY_COV_COV_ITCONC:
		case BINARY_COV_CON_ITCONC:
		case BINARY_CON_COV_ITCONC:
		case BINARY_CON_CON_ITCONC: {
			inter_symbol *typename_A = A.type_name;
			inter_symbol *typename_B = B.type_name;
			if ((typename_A) && (typename_B)) {
				if (InterTypes__type_arity(A) != InterTypes__type_arity(B))
					
{
#line 886 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	text_stream *err = Str__new();
	WRITE_TO(err, "value '%S' has type ", S);
	InterTypes__write_type(err, A);
	WRITE_TO(err, " which is not a ");
	InterTypes__write_type(err, B);
	return InterErrors__plain(err, eloc);

}
#line 850 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
				int arity = InterTypes__type_arity(A);
				for (int i=0; i<arity; i++) {
					int covariant = TRUE;
					if ((A_itc->constructor_ID == FUNCTION_ITCONC) && (i<arity-1))
						covariant = FALSE;
					if (A_itc->constructor_ID == UNARY_CON_ITCONC)
						covariant = FALSE;
					if ((A_itc->constructor_ID == BINARY_CON_COV_ITCONC) && (i == 0))
						covariant = FALSE;
					if ((A_itc->constructor_ID == BINARY_COV_CON_ITCONC) && (i == 1))
						covariant = FALSE;
					if (A_itc->constructor_ID == BINARY_CON_CON_ITCONC)
						covariant = FALSE;
					if (covariant)
						operand_E = InterTypes__can_be_used_as(InterTypes__type_operand(A, i),
							InterTypes__type_operand(B, i), S, eloc);
					else
						operand_E = InterTypes__can_be_used_as(InterTypes__type_operand(B, i),
							InterTypes__type_operand(A, i), S, eloc);
					if (operand_E) 
{
#line 886 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	text_stream *err = Str__new();
	WRITE_TO(err, "value '%S' has type ", S);
	InterTypes__write_type(err, A);
	WRITE_TO(err, " which is not a ");
	InterTypes__write_type(err, B);
	return InterErrors__plain(err, eloc);

}
#line 870 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
				}
			}
			break;
		}
		default:
			for (int i=0; i<A_itc->arity; i++) {
				operand_E = InterTypes__can_be_used_as(InterTypes__type_operand(A, i),
					InterTypes__type_operand(B, i), S, eloc);
				if (operand_E) 
{
#line 886 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
	text_stream *err = Str__new();
	WRITE_TO(err, "value '%S' has type ", S);
	InterTypes__write_type(err, A);
	WRITE_TO(err, " which is not a ");
	InterTypes__write_type(err, B);
	return InterErrors__plain(err, eloc);

}
#line 879 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
			}
			break;
	}
	return NULL;

}
#line 786 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
;
	}
}

#line 897 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
inter_type InterTypes__of_symbol(inter_symbol *symb) {
	if (symb == NULL) return InterTypes__unchecked();
	inter_tree_node *D = InterSymbol__definition(symb);
	if (D == NULL) return InterTypes__unchecked();
	if (InterSymbol__defined_elsewhere(symb)) return InterTypes__unchecked();
	inter_construct *IC = NULL;
	if (InterInstruction__get_construct(D, &IC)) return InterTypes__unchecked();
	if (IC->TID_field >= 0) return InterTypes__from_TID_in_field(D, IC->TID_field);
	return InterTypes__unchecked();
}

#line 908 "inter/bytecode-module/Chapter 3/Inter Data Types.w"
int InterTypes__expresses_value(inter_symbol *symb) {
	inter_tree_node *D = InterSymbol__definition(symb);
	if (D) {
		inter_construct *IC = NULL;
		if (InterInstruction__get_construct(D, &IC)) return FALSE;
		if (IC->construct_ID == TYPENAME_IST) return TRUE;
		if (IC->TID_field >= 0) return TRUE;
	}
	return FALSE;
}

#line 9 "inter/bytecode-module/Chapter 3/Metadata.w"
int Metadata__valid_key(text_stream *key) {
	if (Str__get_at(key, 0) == '^') return TRUE;
	return FALSE;
}

#line 32 "inter/bytecode-module/Chapter 3/Metadata.w"
inter_tree_node *Metadata__value_node(inter_package *pack, text_stream *key) {
	inter_symbol *md = InterSymbolsTable__symbol_from_name(InterPackage__scope(pack), key);
	if (md) return md->definition;
	return NULL;
}

#line 38 "inter/bytecode-module/Chapter 3/Metadata.w"
int Metadata__exists(inter_package *pack, text_stream *key) {
	if (Metadata__value_node(pack, key)) return TRUE;
	return FALSE;
}

#line 48 "inter/bytecode-module/Chapter 3/Metadata.w"
inter_ti Metadata__read_numeric(inter_package *pack, text_stream *key) {
	inter_tree_node *D = Metadata__value_node(pack, key);
	if (D) 
{
#line 61 "inter/bytecode-module/Chapter 3/Metadata.w"
	if (ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_NONE) {
		inter_pair val = ConstantInstruction__constant(D);
		if (InterValuePairs__is_number(val) == FALSE)
			Metadata__err("not numeric", pack, key);
		return InterValuePairs__to_number(val);
	}

}
#line 50 "inter/bytecode-module/Chapter 3/Metadata.w"
;
	Metadata__err("not defined", pack, key); return 0;
}

#line 54 "inter/bytecode-module/Chapter 3/Metadata.w"
inter_ti Metadata__read_optional_numeric(inter_package *pack, text_stream *key) {
	inter_tree_node *D = Metadata__value_node(pack, key);
	if (D) 
{
#line 61 "inter/bytecode-module/Chapter 3/Metadata.w"
	if (ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_NONE) {
		inter_pair val = ConstantInstruction__constant(D);
		if (InterValuePairs__is_number(val) == FALSE)
			Metadata__err("not numeric", pack, key);
		return InterValuePairs__to_number(val);
	}

}
#line 56 "inter/bytecode-module/Chapter 3/Metadata.w"
;
	return 0;
}

#line 72 "inter/bytecode-module/Chapter 3/Metadata.w"
inter_symbol *Metadata__required_symbol(inter_package *pack, text_stream *key) {
	inter_tree_node *D = Metadata__value_node(pack, key);
	if (D) 
{
#line 86 "inter/bytecode-module/Chapter 3/Metadata.w"
	if ((D) && (ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_NONE)) {
		inter_pair val = ConstantInstruction__constant(D);
		if (InterValuePairs__is_symbolic(val) == FALSE)
			Metadata__err("not symbolic", pack, key);
		return InterValuePairs__to_symbol_in(val, pack);
	}

}
#line 74 "inter/bytecode-module/Chapter 3/Metadata.w"
;
	Metadata__err("required symbolic metadata not supplied", pack, key);
	return NULL;
}

#line 79 "inter/bytecode-module/Chapter 3/Metadata.w"
inter_symbol *Metadata__optional_symbol(inter_package *pack, text_stream *key) {
	inter_tree_node *D = Metadata__value_node(pack, key);
	if (D) 
{
#line 86 "inter/bytecode-module/Chapter 3/Metadata.w"
	if ((D) && (ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_NONE)) {
		inter_pair val = ConstantInstruction__constant(D);
		if (InterValuePairs__is_symbolic(val) == FALSE)
			Metadata__err("not symbolic", pack, key);
		return InterValuePairs__to_symbol_in(val, pack);
	}

}
#line 81 "inter/bytecode-module/Chapter 3/Metadata.w"
;
	return NULL;
}

#line 96 "inter/bytecode-module/Chapter 3/Metadata.w"
text_stream *Metadata__required_textual(inter_package *pack, text_stream *key) {
	inter_tree_node *D = Metadata__value_node(pack, key);
	if (D) 
{
#line 110 "inter/bytecode-module/Chapter 3/Metadata.w"
	if (ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_NONE) {
		inter_pair val = ConstantInstruction__constant(D);
		if (InterValuePairs__is_text(val) == FALSE)
			Metadata__err("not textual", pack, key);
		return InterValuePairs__to_text(InterPackage__tree(pack), val);
	}

}
#line 98 "inter/bytecode-module/Chapter 3/Metadata.w"
;
	Metadata__err("required textual metadata not supplied", pack, key);
	return NULL;
}

#line 103 "inter/bytecode-module/Chapter 3/Metadata.w"
text_stream *Metadata__optional_textual(inter_package *pack, text_stream *key) {
	inter_tree_node *D = Metadata__value_node(pack, key);
	if (D) 
{
#line 110 "inter/bytecode-module/Chapter 3/Metadata.w"
	if (ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_NONE) {
		inter_pair val = ConstantInstruction__constant(D);
		if (InterValuePairs__is_text(val) == FALSE)
			Metadata__err("not textual", pack, key);
		return InterValuePairs__to_text(InterPackage__tree(pack), val);
	}

}
#line 105 "inter/bytecode-module/Chapter 3/Metadata.w"
;
	return NULL;
}

#line 121 "inter/bytecode-module/Chapter 3/Metadata.w"
inter_tree_node *Metadata__optional_list(inter_package *pack, text_stream *key) {
	inter_tree_node *D = Metadata__value_node(pack, key);
	if ((D) && (ConstantInstruction__list_format(D) == CONST_LIST_FORMAT_WORDS))
		return D;
	return NULL;
}

#line 131 "inter/bytecode-module/Chapter 3/Metadata.w"
void Metadata__err(char *err, inter_package *pack, text_stream *key) {
	WRITE_TO(STDERR, "Error on metadata '%S' in package '", key);
	InterPackage__write_URL(STDERR, pack);
	WRITE_TO(STDERR, "': %s\n", err);
	internal_error(err);
}

#line 22 "inter/bytecode-module/Chapter 3/Inter Errors.w"
inter_error_location InterErrors__file_location(text_stream *line, text_file_position *tfp) {
	inter_error_location eloc;
	eloc.error_tfp = tfp;
	eloc.error_line = line;
	eloc.error_interb = NULL;
	eloc.error_offset = 0;
	return eloc;
}

#line 31 "inter/bytecode-module/Chapter 3/Inter Errors.w"
inter_error_location InterErrors__interb_location(filename *F, size_t at) {
	inter_error_location eloc;
	eloc.error_tfp = NULL;
	eloc.error_line = NULL;
	eloc.error_interb = F;
	eloc.error_offset = at;
	return eloc;
}

#line 55 "inter/bytecode-module/Chapter 3/Inter Errors.w"
inter_error_message *InterErrors__quoted(text_stream *err, text_stream *quote, inter_error_location *eloc) {
	inter_error_message *iem = InterErrors__plain(err, eloc);
	iem->error_quote = Str__duplicate(quote);
	return iem;
}

#line 61 "inter/bytecode-module/Chapter 3/Inter Errors.w"
inter_error_message *InterErrors__plain(text_stream *err, inter_error_location *eloc) {
	inter_error_message *iem = CREATE(inter_error_message);
	iem->error_body = Str__duplicate(err);
	iem->error_quote = NULL;
	if (eloc) iem->error_at = *eloc;
	return iem;
}

#line 73 "inter/bytecode-module/Chapter 3/Inter Errors.w"
void InterErrors__issue(inter_error_message *iem) {
	if (iem == NULL) internal_error("no error to issue");
	InterErrors__issue_to(STDERR, iem);
	#ifdef CORE_MODULE
	LOG("Inter error:\n");
	InterErrors__issue_to(DL, iem);
	#endif
}

#line 82 "inter/bytecode-module/Chapter 3/Inter Errors.w"
void InterErrors__issue_to(OUTPUT_STREAM, inter_error_message *iem) {
	TEMPORARY_TEXT(E)
	WRITE_TO(E, "%S", iem->error_body);
	if (iem->error_quote)
		WRITE_TO(E, ": '%S'", iem->error_quote);
	inter_error_location eloc = iem->error_at;
	if (eloc.error_interb) {
		WRITE("%f, position %08x: ", eloc.error_interb, eloc.error_offset);
	}
	if (eloc.error_tfp)
		Errors__in_text_file_S(E, eloc.error_tfp);
	else
		Errors__in_text_file_S(E, NULL);
	if (eloc.error_line)
		WRITE(">--> %S\n", eloc.error_line);
	DISCARD_TEXT(E)
}

#line 105 "inter/bytecode-module/Chapter 3/Inter Errors.w"
void InterErrors__backtrace(OUTPUT_STREAM, inter_tree_node *F) {
	if (InterTree__parent(F) == NULL) {
		WRITE("No backtrace possible because problem node has no parent:\n");
		InterInstruction__write_construct_text_allowing_nop(OUT, F);
		return;
	}
	WRITE("Backtrace of Inter code ('**' marks the problem node):\n");
	inter_tree_node *X = F;
	int n = 0;
	while (TRUE) {
		X = InterTree__parent(X);
		if (X == NULL) break;
		n++;
	}
	for (int i = n; i >= 0; i--) {
		inter_tree_node *X = F;
		int m = 0;
		while (TRUE) {
			inter_tree_node *Y = InterTree__parent(X);
			if (Y == NULL) break;
			if (m == i) {
				if (i == 0) {
					WRITE("%2d. ** ", n);
				} else {
					WRITE("%2d.    ", (n-i));
				}
				InterInstruction__write_construct_text_allowing_nop(OUT, X);
				break;
			}
			X = Y;
			m++;
		}
	}
	LOOP_THROUGH_INTER_CHILDREN(C, F) {
		WRITE("%2d.    ", (n+1));
		InterInstruction__write_construct_text_allowing_nop(OUT, C);
	}
}

#line 23 "inter/bytecode-module/Chapter 3/Text Provenance.w"
text_provenance Provenance__nowhere(void) {
	text_provenance nowhere;
	nowhere.textual_filename = NULL;
	nowhere.line_number = 0;
	return nowhere;
}

#line 30 "inter/bytecode-module/Chapter 3/Text Provenance.w"
int Provenance__is_somewhere(text_provenance where) {
	if (Str__len(where.textual_filename) > 0) return TRUE;
	return FALSE;
}

#line 38 "inter/bytecode-module/Chapter 3/Text Provenance.w"
text_provenance Provenance__at_file_and_line(text_stream *file, int line) {
	text_provenance somewhere;
	somewhere.textual_filename = Str__duplicate(file);
	somewhere.line_number = line;
	return somewhere;
}

#line 48 "inter/bytecode-module/Chapter 3/Text Provenance.w"
int Provenance__get_line(text_provenance where) {
	if (Provenance__is_somewhere(where)) return where.line_number;
	return 0;
}

#line 53 "inter/bytecode-module/Chapter 3/Text Provenance.w"
filename *Provenance__get_filename(text_provenance where) {
	if (Provenance__is_somewhere(where))
		return Filenames__from_text(where.textual_filename);
	return NULL;
}

#line 62 "inter/bytecode-module/Chapter 3/Text Provenance.w"
void Provenance__set_line(text_provenance *where, int lc) {
	if ((where) && (Provenance__is_somewhere(*where)))
		where->line_number = lc;
}

#line 67 "inter/bytecode-module/Chapter 3/Text Provenance.w"
void Provenance__advance_line(text_provenance *where, int by) {
	if ((where) && (Provenance__is_somewhere(*where)))
		where->line_number += by;
}

#line 75 "inter/bytecode-module/Chapter 3/Text Provenance.w"
void Provenance__write(OUTPUT_STREAM, text_provenance at) {
	if (Provenance__is_somewhere(at)) {
		TextualInter__write_text(OUT, at.textual_filename);
		WRITE(" %d", at.line_number);
	} else {
		WRITE("<nowhere>");
	}
}

#line 11 "inter/bytecode-module/Chapter 4/The Comment Construct.w"
void CommentInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(COMMENT_IST, TL_IS_5287);
	InterInstruction__specify_syntax(IC, TL_IS_5288);
	InterInstruction__data_extent_always(IC, 1);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, CommentInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, CommentInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, CommentInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, CommentInstruction__write);
	InterInstruction__allow_in_depth_range(IC, 0, INFINITELY_DEEP);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
}

#line 32 "inter/bytecode-module/Chapter 4/The Comment Construct.w"
inter_error_message *CommentInstruction__new(inter_bookmark *IBM, text_stream *commentary,
	inter_error_location *eloc, inter_ti level) {
	inter_tree_node *P = Inode__new_with_1_data_field(IBM, COMMENT_IST,
		 InterWarehouse__create_text_at(IBM, commentary),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 43 "inter/bytecode-module/Chapter 4/The Comment Construct.w"
void CommentInstruction__transpose(inter_construct *IC, inter_tree_node *P,
	inter_ti *grid, inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[TEXT_COMMENT_IFLD] = grid[P->W.instruction[TEXT_COMMENT_IFLD]];
}

#line 51 "inter/bytecode-module/Chapter 4/The Comment Construct.w"
void CommentInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__text_field(owner, P, TEXT_COMMENT_IFLD);
	if (*E) return;
}

#line 60 "inter/bytecode-module/Chapter 4/The Comment Construct.w"
void CommentInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *commentary = ilp->mr.exp[0];
	*E = CommentInstruction__new(IBM, commentary, eloc, (inter_ti) ilp->indent_level);
}

#line 70 "inter/bytecode-module/Chapter 4/The Comment Construct.w"
void CommentInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	text_stream *S = Inode__ID_to_text(P, P->W.instruction[TEXT_COMMENT_IFLD]);
	if (Str__len(S) > 0) WRITE("#%S", S);
}

#line 9 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
void ConstantInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(CONSTANT_IST, TL_IS_5289);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_CONST_IFLD, TYPE_CONST_IFLD);
	InterInstruction__specify_syntax(IC, TL_IS_5290);
	InterInstruction__data_extent_at_least(IC, 3);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, ConstantInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, ConstantInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, ConstantInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, ConstantInstruction__write);
}

#line 36 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
inter_error_message *ConstantInstruction__new(inter_bookmark *IBM, inter_symbol *S,
	inter_type type, inter_pair val, inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_5_data_fields(IBM, CONSTANT_IST,
		   InterSymbolsTable__id_at_bookmark(IBM, S),
		   InterTypes__to_TID_at(IBM, type),
		 CONST_LIST_FORMAT_NONE,
		   InterValuePairs__to_word1(val),
								 InterValuePairs__to_word2(val),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 72 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__is_a_genuine_list_format(inter_ti format) {
	if ((format >= CONST_LIST_FORMAT_WORDS) &&
		(format <= CONST_LIST_FORMAT_INLINE))
		return TRUE;
	return FALSE;
}

#line 79 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__is_a_byte_format(inter_ti format) {
	if ((format == CONST_LIST_FORMAT_BYTES) ||
		(format == CONST_LIST_FORMAT_BYTES_BY_EXTENT) ||
		(format == CONST_LIST_FORMAT_B_BYTES) ||
		(format == CONST_LIST_FORMAT_B_BYTES_BY_EXTENT))
		return TRUE;
	return FALSE;
}

#line 88 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__is_a_by_extent_format(inter_ti format) {
	if ((format == CONST_LIST_FORMAT_WORDS_BY_EXTENT) ||
		(format == CONST_LIST_FORMAT_BYTES_BY_EXTENT) ||
		(format == CONST_LIST_FORMAT_B_WORDS_BY_EXTENT) ||
		(format == CONST_LIST_FORMAT_B_BYTES_BY_EXTENT))
		return TRUE;
	return FALSE;
}

#line 97 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__is_a_bounded_format(inter_ti format) {
	if ((format >= CONST_LIST_FORMAT_B_WORDS) &&
		(format <= CONST_LIST_FORMAT_B_BYTES_BY_EXTENT))
		return TRUE;
	return FALSE;
}

#line 107 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
inter_error_message *ConstantInstruction__new_list(inter_bookmark *IBM, inter_symbol *S,
	inter_type type, inter_ti format, int no_pairs, inter_pair *val_array, inter_ti level,
	inter_error_location *eloc) {
	if (format == CONST_LIST_FORMAT_NONE) internal_error("not a list");
	inter_tree_node *AP = Inode__new_with_3_data_fields(IBM, CONSTANT_IST,
		   InterSymbolsTable__id_at_bookmark(IBM, S),
		   InterTypes__to_TID_at(IBM, type),
		 (inter_ti) format,
		eloc, level);
	int pos = AP->W.extent;
	Inode__extend_instruction_by(AP, (inter_ti) (2*no_pairs));
	for (int i=0; i<no_pairs; i++, pos += 2) InterValuePairs__set(AP, pos, val_array[i]);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), AP);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(AP, IBM);
	return NULL;
}

#line 125 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
void ConstantInstruction__transpose(inter_construct *IC, inter_tree_node *P,
	inter_ti *grid, inter_ti grid_extent, inter_error_message **E) {
	for (int i=DATA_CONST_IFLD; i<P->W.extent; i=i+2)
		InterValuePairs__set(P, i,
			InterValuePairs__transpose(InterValuePairs__get(P, i), grid, grid_extent, E));
}

#line 135 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
void ConstantInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	if ((P->W.extent % 2) != 1) {
		*E = Inode__error(P, TL_IS_5291, NULL); return;
	}
	int data_fields = (P->W.extent - DATA_CONST_IFLD)/2;
	inter_ti format = P->W.instruction[FORMAT_CONST_IFLD];
	if ((format == CONST_LIST_FORMAT_NONE) && (data_fields != 1)) {
		*E = Inode__error(P, TL_IS_5292, NULL); return;
	}

	*E = VerifyingInter__TID_field(owner, P, TYPE_CONST_IFLD);
	if (*E) return;

	if (format > CONST_LIST_FORMAT_STRUCT) {
		*E = Inode__error(P, TL_IS_5293, NULL); return;
	}

	inter_type type = InterTypes__from_TID_in_field(P, TYPE_CONST_IFLD);
	if (format == CONST_LIST_FORMAT_STRUCT) {
		if (data_fields != InterTypes__type_arity(type)) {
			*E = Inode__error(P, TL_IS_5294, NULL); return;
		}
		for (int i=DATA_CONST_IFLD, counter = 0; i<P->W.extent; i=i+2) {
			inter_type field_type = InterTypes__type_operand(type, counter++);
			*E = VerifyingInter__data_pair_fields(owner, P, i, field_type);
			if (*E) return;
		}
	} else {
		inter_type verify_type = type;
		if (ConstantInstruction__is_a_genuine_list_format(format))
			verify_type = InterTypes__type_operand(type, 0);
		for (int i=DATA_CONST_IFLD; i<P->W.extent; i=i+2) {
			*E = VerifyingInter__data_pair_fields(owner, P, i, verify_type);
			if (*E) return;
		}
	}
}

#line 177 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
void ConstantInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *name_text = ilp->mr.exp[0], *value_text = ilp->mr.exp[1];

	inter_type con_type;
	inter_symbol *con_name = NULL;
	
{
#line 205 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
	text_stream *type_text = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, name_text, U"%((%c+)%) (%c+)")) {
		type_text = mr.exp[0];
		name_text = mr.exp[1];
	}
	con_type = InterTypes__parse_simple(InterBookmark__scope(IBM), eloc, type_text, E);
	if (*E == NULL)
		con_name = TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), name_text, E);
	Regexp__dispose_of(&mr);

}
#line 183 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
;
	if (*E) return;

	SymbolAnnotation__copy_set_to_symbol(&(ilp->set), con_name);

	inter_pair *pairs = NULL;
	text_stream **tokens = NULL;
	inter_ti fmt = CONST_LIST_FORMAT_NONE;
	int capacity = 0, token_count = 0;
	text_stream *S = value_text;
	
{
#line 217 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
	match_results mr2 = Regexp__create_mr();
	if (Regexp__match(&mr2, S, U"sum{ *(%c*?) *}")) fmt = CONST_LIST_FORMAT_SUM;
	else if (Regexp__match(&mr2, S, U"product{ *(%c*) *}")) fmt = CONST_LIST_FORMAT_PRODUCT;
	else if (Regexp__match(&mr2, S, U"difference{ *(%c*) *}")) fmt = CONST_LIST_FORMAT_DIFFERENCE;
	else if (Regexp__match(&mr2, S, U"quotient{ *(%c*) *}")) fmt = CONST_LIST_FORMAT_QUOTIENT;
	else if (Regexp__match(&mr2, S, U"grammar{ *(%c*) *}")) fmt = CONST_LIST_FORMAT_GRAMMAR;
	else if (Regexp__match(&mr2, S, U"inline{ *(%c*) *}")) fmt = CONST_LIST_FORMAT_INLINE;
	else if (Regexp__match(&mr2, S, U"{ *(%c*?) *}")) fmt = CONST_LIST_FORMAT_WORDS;
	else if (Regexp__match(&mr2, S, U"bytes{ *(%c*?) *}")) fmt = CONST_LIST_FORMAT_BYTES;
	else if (Regexp__match(&mr2, S, U"list of *(%c*?) bytes")) fmt = CONST_LIST_FORMAT_BYTES_BY_EXTENT;
	else if (Regexp__match(&mr2, S, U"list of *(%c*?) words")) fmt = CONST_LIST_FORMAT_WORDS_BY_EXTENT;
	else if (Regexp__match(&mr2, S, U"bounded { *(%c*?) *}")) fmt = CONST_LIST_FORMAT_B_WORDS;
	else if (Regexp__match(&mr2, S, U"bounded bytes{ *(%c*?) *}")) fmt = CONST_LIST_FORMAT_B_BYTES;
	else if (Regexp__match(&mr2, S, U"bounded list of *(%c*?) bytes")) fmt = CONST_LIST_FORMAT_B_BYTES_BY_EXTENT;
	else if (Regexp__match(&mr2, S, U"bounded list of *(%c*?) words")) fmt = CONST_LIST_FORMAT_B_WORDS_BY_EXTENT;
	else if (Regexp__match(&mr2, S, U"struct{ *(%c*?) *}")) fmt = CONST_LIST_FORMAT_STRUCT;
	if (fmt != CONST_LIST_FORMAT_NONE) {
		S = NULL;
		text_stream *conts = mr2.exp[0];
		match_results mr3 = Regexp__create_mr();
		while (Regexp__match(&mr3, conts, U"(%c+?), *(%c+)")) {
			
{
#line 246 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
	if (token_count >= capacity) {
		int new_size = 16;
		while (token_count >= new_size) new_size = new_size * 4;
		inter_pair *enlarged_pairs = (inter_pair *)
			Memory__calloc(new_size, sizeof(inter_pair), INTER_SYMBOLS_MREASON);
		text_stream **enlarged_tokens = (text_stream **)
			Memory__calloc(new_size, sizeof(text_stream *), INTER_SYMBOLS_MREASON);
		for (int i=0; i<new_size; i++)
			if (i < capacity) {
				enlarged_pairs[i] = pairs[i];
				enlarged_tokens[i] = tokens[i];
			} else {
				enlarged_pairs[i] = InterValuePairs__undef();
				enlarged_tokens[i] = NULL;
			}
		if (capacity > 0) {
			Memory__I7_free(pairs, INTER_SYMBOLS_MREASON, capacity);
			Memory__I7_free(tokens, INTER_SYMBOLS_MREASON, capacity);
		}
		capacity = new_size;
		pairs = enlarged_pairs;
		tokens = enlarged_tokens;
	}
	pairs[token_count] = InterValuePairs__undef();
	tokens[token_count++] = Str__duplicate(mr3.exp[0]);

}
#line 238 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
;
			Str__copy(conts, mr3.exp[1]);
		}
		if (Regexp__match(&mr3, conts, U" *(%c+?) *")) 
{
#line 246 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
	if (token_count >= capacity) {
		int new_size = 16;
		while (token_count >= new_size) new_size = new_size * 4;
		inter_pair *enlarged_pairs = (inter_pair *)
			Memory__calloc(new_size, sizeof(inter_pair), INTER_SYMBOLS_MREASON);
		text_stream **enlarged_tokens = (text_stream **)
			Memory__calloc(new_size, sizeof(text_stream *), INTER_SYMBOLS_MREASON);
		for (int i=0; i<new_size; i++)
			if (i < capacity) {
				enlarged_pairs[i] = pairs[i];
				enlarged_tokens[i] = tokens[i];
			} else {
				enlarged_pairs[i] = InterValuePairs__undef();
				enlarged_tokens[i] = NULL;
			}
		if (capacity > 0) {
			Memory__I7_free(pairs, INTER_SYMBOLS_MREASON, capacity);
			Memory__I7_free(tokens, INTER_SYMBOLS_MREASON, capacity);
		}
		capacity = new_size;
		pairs = enlarged_pairs;
		tokens = enlarged_tokens;
	}
	pairs[token_count] = InterValuePairs__undef();
	tokens[token_count++] = Str__duplicate(mr3.exp[0]);

}
#line 241 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
;
		Regexp__dispose_of(&mr3);
	}

}
#line 193 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
;

	if (S) 
{
#line 273 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
	inter_pair val = InterValuePairs__undef();
	*E = TextualInter__parse_pair(ilp->line, eloc, IBM, con_type, S, &val);
	if (*E == NULL)
		*E = ConstantInstruction__new(IBM, con_name, con_type, val,
			(inter_ti) ilp->indent_level, eloc);

}
#line 195 "inter/bytecode-module/Chapter 4/The Constant Construct.w"

	else 
{
#line 280 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
	for (int i=0; i<token_count; i++) {
		inter_type term_type = con_type;
		if (ConstantInstruction__is_a_genuine_list_format(fmt))
			term_type = InterTypes__type_operand(con_type, 0);
		if (fmt == CONST_LIST_FORMAT_STRUCT)
			term_type = InterTypes__type_operand(con_type, i);
		*E = TextualInter__parse_pair(ilp->line, eloc, IBM, term_type, tokens[i], &(pairs[i]));
		if (*E) break;
	}
	if (*E == NULL)
		*E = ConstantInstruction__new_list(IBM, con_name, con_type, fmt, token_count, pairs,
			(inter_ti) ilp->indent_level, eloc);

}
#line 196 "inter/bytecode-module/Chapter 4/The Constant Construct.w"


	if (token_count > 0) {
		Memory__I7_free(pairs, INTER_SYMBOLS_MREASON, capacity);
		Memory__I7_free(tokens, INTER_SYMBOLS_MREASON, capacity);
	}
}

#line 296 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
void ConstantInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *con_name = ConstantInstruction__symbol(P);
	WRITE("constant ");
	TextualInter__write_optional_type_marker(OUT, P, TYPE_CONST_IFLD);
	WRITE("%S = ", InterSymbol__identifier(con_name));
	inter_ti fmt = P->W.instruction[FORMAT_CONST_IFLD];
	switch (fmt) {
		case CONST_LIST_FORMAT_SUM:               WRITE("sum"); break;
		case CONST_LIST_FORMAT_PRODUCT:           WRITE("product"); break;
		case CONST_LIST_FORMAT_DIFFERENCE:        WRITE("difference"); break;
		case CONST_LIST_FORMAT_QUOTIENT:          WRITE("quotient"); break;
		case CONST_LIST_FORMAT_GRAMMAR:           WRITE("grammar"); break;
		case CONST_LIST_FORMAT_INLINE:            WRITE("inline"); break;
		case CONST_LIST_FORMAT_STRUCT:            WRITE("struct"); break;
		case CONST_LIST_FORMAT_BYTES:             WRITE("bytes"); break;
		case CONST_LIST_FORMAT_WORDS_BY_EXTENT:   WRITE("list of "); break;
		case CONST_LIST_FORMAT_BYTES_BY_EXTENT:   WRITE("list of "); break;
		case CONST_LIST_FORMAT_B_WORDS:           WRITE("bounded "); break;
		case CONST_LIST_FORMAT_B_BYTES:           WRITE("bounded bytes"); break;
		case CONST_LIST_FORMAT_B_WORDS_BY_EXTENT: WRITE("bounded list of "); break;
		case CONST_LIST_FORMAT_B_BYTES_BY_EXTENT: WRITE("bounded list of "); break;
	}
	int braced = FALSE;
	if ((fmt != CONST_LIST_FORMAT_NONE) &&
		(ConstantInstruction__is_a_by_extent_format(fmt) == FALSE)) braced = TRUE;
	if (braced) WRITE("{");
	for (int i=DATA_CONST_IFLD; i<P->W.extent; i=i+2) {
		if (i > DATA_CONST_IFLD) WRITE(",");
		if (braced) WRITE(" ");
		TextualInter__write_pair(OUT, P, InterValuePairs__get(P, i));
	}
	if (braced) WRITE(" }");
	if (ConstantInstruction__is_a_by_extent_format(fmt)) {
		if (ConstantInstruction__is_a_byte_format(fmt)) WRITE(" bytes");
		else WRITE(" words");
	}
}

#line 337 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
inter_symbol *ConstantInstruction__symbol(inter_tree_node *P) {
	if (Inode__is(P, CONSTANT_IST))
		return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_CONST_IFLD);
	return NULL;
}

#line 343 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
inter_ti ConstantInstruction__list_format(inter_tree_node *P) {
	if (Inode__is(P, CONSTANT_IST))
		return P->W.instruction[FORMAT_CONST_IFLD];
	return CONST_LIST_FORMAT_NONE;
}

#line 349 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
inter_pair ConstantInstruction__constant(inter_tree_node *P) {
	if ((Inode__is(P, CONSTANT_IST)) &&
		(P->W.instruction[FORMAT_CONST_IFLD] == CONST_LIST_FORMAT_NONE))
		return InterValuePairs__get(P, DATA_CONST_IFLD);
	return InterValuePairs__undef();
}

#line 356 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
void ConstantInstruction__set_constant(inter_tree_node *P, inter_pair val) {
	if ((Inode__is(P, CONSTANT_IST)) &&
		(P->W.instruction[FORMAT_CONST_IFLD] == CONST_LIST_FORMAT_NONE))
		InterValuePairs__set(P, DATA_CONST_IFLD, val);
	else internal_error("tried to set value for non-constant");
}

#line 363 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
void ConstantInstruction__set_type(inter_tree_node *P, inter_type type) {
	P->W.instruction[TYPE_CONST_IFLD] =
		InterTypes__to_TID(InterPackage__scope(Inode__get_package(P)), type);
}

#line 368 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__list_len(inter_tree_node *P) {
	if ((P == NULL) || (Inode__isnt(P, CONSTANT_IST)) ||
		(P->W.instruction[FORMAT_CONST_IFLD] == CONST_LIST_FORMAT_NONE))
		return 0;
	return (P->W.extent - DATA_CONST_IFLD)/2;
}

#line 375 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
inter_pair ConstantInstruction__list_entry(inter_tree_node *P, int i) {
	if ((P == NULL) || (Inode__isnt(P, CONSTANT_IST)) ||
		(P->W.instruction[FORMAT_CONST_IFLD] == CONST_LIST_FORMAT_NONE))
		return InterValuePairs__undef();
	int field = DATA_CONST_IFLD + i*2;
	if (field >= P->W.extent) InterValuePairs__undef();
	return InterValuePairs__get(P, field);
}

#line 384 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__is_inline(inter_symbol *const_s) {
	if ((const_s) && (const_s->definition) &&
		(ConstantInstruction__list_format(const_s->definition) ==
			CONST_LIST_FORMAT_INLINE))
		return TRUE;
	return FALSE;
}

#line 411 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__constant_depth(inter_symbol *con) {
	if (con == NULL) return 1;
	LOG_INDENT;
	int d = ConstantInstruction__constant_depth_r(con);
	LOGIF(CONSTANT_DEPTH_CALCULATION, "%S has depth %d\n", InterSymbol__identifier(con), d);
	LOG_OUTDENT;
	return d;
}
int ConstantInstruction__constant_depth_r(inter_symbol *con) {
	int total = 1;
	inter_tree_node *D = InterSymbol__definition(con);
	if ((Inode__is(D, CONSTANT_IST)))
		for (int i=DATA_CONST_IFLD; i<D->W.extent; i=i+2) {
			inter_pair val = InterValuePairs__get(D, i);
			if (InterValuePairs__is_symbolic(val)) {
				inter_symbol *alias = InterValuePairs__to_symbol_at(val, D);
				total += ConstantInstruction__constant_depth(alias);
			} else total++;
		}
	return total;
}

#line 446 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__evaluate_to_int(inter_symbol *S) {
	inter_tree_node *P = InterSymbol__definition(S);
	if ((Inode__is(P, CONSTANT_IST)) &&
		(P->W.instruction[FORMAT_CONST_IFLD] == CONST_LIST_FORMAT_NONE)) {
		inter_pair val = InterValuePairs__get(P, DATA_CONST_IFLD);
		if (InterValuePairs__is_number(val))
			return (int) InterValuePairs__to_number(val);
		if (InterValuePairs__is_symbolic(val)) {
			inter_symbols_table *scope = S->owning_table;
			inter_symbol *alias_to = InterValuePairs__to_symbol(val, scope);
			return InterSymbol__evaluate_to_int(alias_to);
		}
	}
	return -1;
}

#line 462 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
inter_ti ConstantInstruction__evaluate(inter_symbols_table *T, inter_pair val) {
	if (InterValuePairs__is_number(val)) return InterValuePairs__to_number(val);
	if (InterValuePairs__is_symbolic(val)) {
		inter_symbol *aliased = InterValuePairs__to_symbol(val, T);
		if (aliased == NULL) internal_error("bad aliased symbol");
		inter_tree_node *D = aliased->definition;
		if (D == NULL) internal_error("undefined symbol");
		inter_ti fmt = D->W.instruction[FORMAT_CONST_IFLD];
		switch (fmt) {
			case CONST_LIST_FORMAT_NONE: {
				inter_pair dval = ConstantInstruction__constant(D);
				inter_ti e = ConstantInstruction__evaluate(InterPackage__scope_of(D), dval);
				return e;
			}
			case CONST_LIST_FORMAT_SUM:
			case CONST_LIST_FORMAT_PRODUCT:
			case CONST_LIST_FORMAT_DIFFERENCE:
			case CONST_LIST_FORMAT_QUOTIENT: {
				inter_ti result = 0;
				for (int i=DATA_CONST_IFLD; i<D->W.extent; i=i+2) {
					inter_pair operand = InterValuePairs__get(D, i);
					inter_ti extra =
						ConstantInstruction__evaluate(InterPackage__scope_of(D), operand);
					if (i == DATA_CONST_IFLD) result = extra;
					else {
						if (fmt == CONST_LIST_FORMAT_SUM) result = result + extra;
						if (fmt == CONST_LIST_FORMAT_PRODUCT) result = result * extra;
						if (fmt == CONST_LIST_FORMAT_DIFFERENCE) result = result - extra;
						if (fmt == CONST_LIST_FORMAT_QUOTIENT) result = result / extra;
					}
				}
				return result;
			}
		}
	}
	return 0;
}

#line 504 "inter/bytecode-module/Chapter 4/The Constant Construct.w"
int ConstantInstruction__set_int(inter_symbol *S, int N) {
	inter_tree_node *P = InterSymbol__definition(S);
	if ((Inode__is(P, CONSTANT_IST)) &&
		(P->W.instruction[FORMAT_CONST_IFLD] == CONST_LIST_FORMAT_NONE)) {
		inter_pair val = InterValuePairs__get(P, DATA_CONST_IFLD);
		if (InterValuePairs__is_number(val)) {
			ConstantInstruction__set_constant(P, InterValuePairs__number((inter_ti) N));
			return TRUE;
		}
		if (InterValuePairs__is_symbolic(val)) {
			inter_symbols_table *scope = S->owning_table;
			inter_symbol *alias_to = InterValuePairs__to_symbol(val, scope);
			InterSymbol__set_int(alias_to, N);
			return TRUE;
		}
	}
	return FALSE;
}

#line 10 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
void InsertInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(INSERT_IST, TL_IS_5295);
	InterInstruction__specify_syntax(IC, TL_IS_5296);
	InterInstruction__data_extent_always(IC, 4);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, InsertInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, InsertInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, InsertInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, InsertInstruction__write);
}

#line 31 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
inter_error_message *InsertInstruction__new(inter_bookmark *IBM,
	text_stream *text, text_stream *replacing,
	filename *file, inter_ti line_number,
	inter_ti level, struct inter_error_location *eloc) {
	TEMPORARY_TEXT(file_as_text)
	if (file) WRITE_TO(file_as_text, "%f", file);
	inter_warehouse *warehouse = InterBookmark__warehouse(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_ti ID = InterWarehouse__create_text(warehouse, pack);
	Str__copy(InterWarehouse__get_text(warehouse, ID), text);
	inter_ti RID = InterWarehouse__create_text(warehouse, pack);
	Str__copy(InterWarehouse__get_text(warehouse, RID), replacing);
	inter_ti FID = InterWarehouse__create_text(warehouse, pack);
	Str__copy(InterWarehouse__get_text(warehouse, FID), file_as_text);
	inter_tree_node *P = Inode__new_with_4_data_fields(IBM, INSERT_IST,
		           ID,
		      RID,
		 FID,
		 line_number,
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(pack, P); if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 56 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
void InsertInstruction__transpose(inter_construct *IC, inter_tree_node *P, inter_ti *grid,
	inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[TEXT_INSERT_IFLD] = grid[P->W.instruction[TEXT_INSERT_IFLD]];
}

#line 64 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
void InsertInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__text_field(owner, P, TEXT_INSERT_IFLD);
	if (*E) return;
	*E = VerifyingInter__text_field(owner, P, REPLACING_INSERT_IFLD);
	if (*E) return;
	*E = VerifyingInter__text_field(owner, P, PROVENANCEFILE_INSERT_IFLD);
	if (*E) return;
}

#line 77 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
void InsertInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *rq = ilp->mr.exp[0];
	text_stream *repq = ilp->mr.exp[1];
	text_stream *fn = ilp->mr.exp[2];
	text_stream *lc = ilp->mr.exp[3];
	TEMPORARY_TEXT(raw)
	TEMPORARY_TEXT(replacing)
	TEMPORARY_TEXT(file_as_text)
	*E = TextualInter__parse_literal_text(raw, rq, 0, Str__len(rq), eloc);
	if (*E == NULL)
		*E = TextualInter__parse_literal_text(replacing, repq, 0, Str__len(repq), eloc);
	if (*E == NULL)
		*E = TextualInter__parse_literal_text(file_as_text, fn, 0, Str__len(fn), eloc);
	if (*E == NULL) {
		filename *F = NULL;
		if (Str__len(file_as_text) > 0) F = Filenames__from_text(file_as_text);
		inter_ti line_number = 0;
		if (Str__len(lc) > 0) line_number = (inter_ti) Str__atoi(lc, 0);
		*E = InsertInstruction__new(IBM, raw, replacing, F, line_number,
			(inter_ti) ilp->indent_level, eloc);
	}
	DISCARD_TEXT(raw)
	DISCARD_TEXT(replacing)
	DISCARD_TEXT(file_as_text)
}

#line 107 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
void InsertInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	text_stream *insertion = InsertInstruction__insertion(P);
	text_stream *replacing = InsertInstruction__replacing(P);
	WRITE("insert ");
	TextualInter__write_text(OUT, insertion);
	WRITE(" ");
	TextualInter__write_text(OUT, replacing);
	WRITE(" ");
	Provenance__write(OUT, InsertInstruction__provenance(P));
}

#line 121 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
text_stream *InsertInstruction__insertion(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, INSERT_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[TEXT_INSERT_IFLD]);
}

#line 127 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
text_stream *InsertInstruction__replacing(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, INSERT_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[REPLACING_INSERT_IFLD]);
}

#line 133 "inter/bytecode-module/Chapter 4/The Insert Construct.w"
text_provenance InsertInstruction__provenance(inter_tree_node *P) {
	if (P == NULL) return Provenance__nowhere();
	if (Inode__isnt(P, INSERT_IST)) return Provenance__nowhere();
	return Provenance__at_file_and_line(
		Inode__ID_to_text(P, P->W.instruction[PROVENANCEFILE_INSERT_IFLD]),
		(int) P->W.instruction[PROVENANCELINE_INSERT_IFLD]);
}

#line 9 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
void InstanceInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(INSTANCE_IST, TL_IS_5297);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_INST_IFLD, TYPE_INST_IFLD);
	InterInstruction__specify_syntax(IC, TL_IS_5298);
	InterInstruction__data_extent_always(IC, 6);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, InstanceInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, InstanceInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, InstanceInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_XREF_MTID, InstanceInstruction__xref);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, InstanceInstruction__write);
}

#line 34 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
inter_error_message *InstanceInstruction__new(inter_bookmark *IBM, inter_symbol *S,
	inter_symbol *typename_s, inter_pair val, inter_ti level, inter_error_location *eloc) {
	inter_warehouse *warehouse = InterBookmark__warehouse(IBM);
	inter_package *pack = InterBookmark__package(IBM);
	inter_tree_node *P = Inode__new_with_6_data_fields(IBM, INSTANCE_IST,
		      InterSymbolsTable__id_at_bookmark(IBM, S),
		      InterSymbolsTable__id_at_bookmark(IBM, typename_s),
		      InterValuePairs__to_word1(val),
		      InterValuePairs__to_word2(val),
		 InterWarehouse__create_node_list(warehouse, pack),
		 InterWarehouse__create_node_list(warehouse, pack),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 52 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
void InstanceInstruction__transpose(inter_construct *IC, inter_tree_node *P,
	inter_ti *grid, inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[PROP_LIST_INST_IFLD] = grid[P->W.instruction[PROP_LIST_INST_IFLD]];
	P->W.instruction[PERM_LIST_INST_IFLD] = grid[P->W.instruction[PERM_LIST_INST_IFLD]];
	InterValuePairs__set(P, VAL1_INST_IFLD,
		InterValuePairs__transpose(InterValuePairs__get(P, VAL1_INST_IFLD), grid, grid_extent, E));
}

#line 65 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
void InstanceInstruction__verify(inter_construct *IC, inter_tree_node *P, inter_package *owner,
	inter_error_message **E) {
	*E = VerifyingInter__SID_field(owner, P, TYPE_INST_IFLD, TYPENAME_IST);
	if (*E) return;
	*E = VerifyingInter__node_list_field(owner, P, PROP_LIST_INST_IFLD);
	if (*E) return;
	*E = VerifyingInter__node_list_field(owner, P, PERM_LIST_INST_IFLD);
	if (*E) return;
}

#line 75 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
void InstanceInstruction__xref(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	inter_symbol *typename_s = InterSymbolsTable__symbol_from_ID_at_node(P, TYPE_INST_IFLD);
	inter_type inst_type = InterTypes__from_type_name(typename_s);
	if (InterTypes__is_enumerated(inst_type)) {
		if (InterValuePairs__is_undef(InterValuePairs__get(P, VAL1_INST_IFLD)))
			InterValuePairs__set(P, VAL1_INST_IFLD,
				InterValuePairs__number(TypenameInstruction__next_enumerated_value(typename_s)));
	} else {
		*E = Inode__error(P, TL_IS_5299, NULL); return;
	}
	inter_package *owner = Inode__get_package(P);
	*E = VerifyingInter__data_pair_fields(owner, P, VAL1_INST_IFLD, inst_type);
	if (*E) return;

	inter_symbol *instance_s = InstanceInstruction__instance(P);
	TypenameInstruction__new_instance(typename_s, instance_s);
}

#line 97 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
void InstanceInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *type_text = ilp->mr.exp[0];
	text_stream *instance_text = ilp->mr.exp[1];

	inter_type inst_type = InterTypes__unchecked();
	
{
#line 114 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, type_text, U"%((%c+)%)"))
		inst_type = InterTypes__parse_simple(InterBookmark__scope(IBM), eloc, mr.exp[0], E);
	Regexp__dispose_of(&mr);
	if (*E) return;

}
#line 103 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
;

	inter_symbol *instance_s = NULL;
	inter_pair val = InterValuePairs__undef();
	
{
#line 121 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
	text_stream *value_text = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, instance_text, U"(%i+) = (%c+)")) {
		instance_text = mr.exp[0]; value_text = mr.exp[1];
	}
	instance_s =
		TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), instance_text, E);
	if ((*E == NULL) && (Str__len(value_text) > 0))
		*E = TextualInter__parse_pair(ilp->line, eloc, IBM, InterTypes__unchecked(),
			value_text, &val);
	Regexp__dispose_of(&mr);
	if (*E) return;

}
#line 107 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
;

	*E = InstanceInstruction__new(IBM, instance_s, InterTypes__type_name(inst_type),
		val, (inter_ti) ilp->indent_level, eloc);
}

#line 137 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
void InstanceInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *instance_s = InstanceInstruction__instance(P);
	WRITE("instance (");
	TextualInter__write_symbol_from(OUT, P, TYPE_INST_IFLD);
	WRITE(") %S = ", InterSymbol__identifier(instance_s));
	TextualInter__write_pair(OUT, P, InterValuePairs__get(P, VAL1_INST_IFLD));
}

#line 148 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
inter_symbol *InstanceInstruction__instance(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, INSTANCE_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_INST_IFLD);
}

#line 154 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
int InstanceInstruction__is(inter_symbol *instance_s) {
	if (instance_s == NULL) return FALSE;
	inter_tree_node *D = InterSymbol__definition(instance_s);
	if (Inode__is(D, INSTANCE_IST)) return TRUE;
	return FALSE;
}

#line 161 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
inter_symbol *InstanceInstruction__typename(inter_symbol *instance_s) {
	return InterTypes__type_name(InterTypes__of_symbol(instance_s));
}

#line 165 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
inter_pair InstanceInstruction__enumerated_value(inter_symbol *instance_s) {
	if (instance_s == NULL) return InterValuePairs__undef();
	inter_tree_node *D = InterSymbol__definition(instance_s);
	if (D == NULL) return InterValuePairs__undef();
	return InterValuePairs__get(D, VAL1_INST_IFLD);
}

#line 172 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
inter_node_list *InstanceInstruction__permissions_list(inter_symbol *instance_s) {
	if (instance_s == NULL) return NULL;
	inter_tree_node *D = InterSymbol__definition(instance_s);
	if (D == NULL) return NULL;
	return Inode__ID_to_frame_list(D, D->W.instruction[PERM_LIST_INST_IFLD]);
}

#line 179 "inter/bytecode-module/Chapter 4/The Instance Construct.w"
inter_node_list *InstanceInstruction__properties_list(inter_symbol *instance_s) {
	if (instance_s == NULL) return NULL;
	inter_tree_node *D = InterSymbol__definition(instance_s);
	if (D == NULL) return NULL;
	return Inode__ID_to_frame_list(D, D->W.instruction[PROP_LIST_INST_IFLD]);
}

#line 18 "inter/bytecode-module/Chapter 4/The Nop Construct.w"
void NopInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(NOP_IST, TL_IS_5300);
	InterInstruction__data_extent_always(IC, 0);
	InterInstruction__allow_in_depth_range(IC, 0, INFINITELY_DEEP);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, NopInstruction__write);
}

#line 33 "inter/bytecode-module/Chapter 4/The Nop Construct.w"
inter_error_message *NopInstruction__new(inter_bookmark *IBM, inter_ti level,
	inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_0_data_fields(IBM, NOP_IST,
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 48 "inter/bytecode-module/Chapter 4/The Nop Construct.w"
void NopInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("nop");
}

#line 9 "inter/bytecode-module/Chapter 4/The Origin Construct.w"
void OriginInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(ORIGIN_IST, TL_IS_5301);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_ORIGIN_IFLD, -1);
	InterInstruction__specify_syntax(IC, TL_IS_5302);
	InterInstruction__data_extent_at_least(IC, 2);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, OriginInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, OriginInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, OriginInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, OriginInstruction__write);
}

#line 29 "inter/bytecode-module/Chapter 4/The Origin Construct.w"
inter_error_message *OriginInstruction__new(inter_bookmark *IBM, inter_symbol *orig_name,
	text_stream *file, inter_ti level, inter_error_location *eloc) {

	inter_tree_node *F = Inode__new_with_2_data_fields(IBM, ORIGIN_IST,
		     InterSymbolsTable__id_at_bookmark(IBM, orig_name),
		 InterWarehouse__create_text_at(IBM, file),
		eloc, level);

	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), F);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(F, IBM);

	return NULL;
}

#line 44 "inter/bytecode-module/Chapter 4/The Origin Construct.w"
void OriginInstruction__transpose(inter_construct *IC, inter_tree_node *P, inter_ti *grid,
	inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[FILENAME_ORIGIN_IFLD] = grid[P->W.instruction[FILENAME_ORIGIN_IFLD]];
}

#line 52 "inter/bytecode-module/Chapter 4/The Origin Construct.w"
void OriginInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__text_field(owner, P, FILENAME_ORIGIN_IFLD);
	if (*E) return;
}

#line 61 "inter/bytecode-module/Chapter 4/The Origin Construct.w"
void OriginInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	inter_symbol *orig_name =
		TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), ilp->mr.exp[0], E);
	if (*E) return;
	*E = OriginInstruction__new(IBM, orig_name, ilp->mr.exp[1],
		(inter_ti) ilp->indent_level, eloc);
}

#line 73 "inter/bytecode-module/Chapter 4/The Origin Construct.w"
void OriginInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *orig_name = InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_ORIGIN_IFLD);
	WRITE("origin @%S", InterSymbol__identifier(orig_name));
	WRITE(" ");
	TextualInter__write_text(OUT, OriginInstruction__filename(P));
}

#line 83 "inter/bytecode-module/Chapter 4/The Origin Construct.w"
text_stream *OriginInstruction__filename(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, ORIGIN_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[FILENAME_ORIGIN_IFLD]);
}

#line 9 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PACKAGE_IST, TL_IS_5303);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_PACKAGE_IFLD, TYPE_PACKAGE_IFLD);
	InterInstruction__specify_syntax(IC, TL_IS_5304);
	InterInstruction__data_extent_always(IC, 5);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	InterInstruction__permit(IC, CAN_HAVE_CHILDREN_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PackageInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, PackageInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, PackageInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, PackageInstruction__write);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_CHILDREN_MTID, PackageInstruction__verify_children);
}

#line 38 "inter/bytecode-module/Chapter 4/The Package Construct.w"
inter_error_message *PackageInstruction__new(inter_bookmark *IBM,
	text_stream *name, inter_type type, int uniquely, inter_symbol *ptype_name, inter_ti level,
	inter_error_location *eloc, inter_package **created) {
	inter_error_message *E;
	if (uniquely) {
		TEMPORARY_TEXT(mutable)
		WRITE_TO(mutable, "%S", name);
		inter_package *pack;
		int N = 1, A = 0;
		while ((pack = InterPackage__from_name(InterBookmark__package(IBM), mutable)) != NULL) {
			TEMPORARY_TEXT(TAIL)
			WRITE_TO(TAIL, "_%d", N++);
			if (A > 0) Str__truncate(mutable, Str__len(mutable) - A);
			A = Str__len(TAIL);
			WRITE_TO(mutable, "%S", TAIL);
			Str__truncate(mutable, 31);
			DISCARD_TEXT(TAIL)
		}
		E = PackageInstruction__new_inner(IBM, mutable, type, ptype_name, level, eloc, created);
		DISCARD_TEXT(mutable)
	} else {
		E = PackageInstruction__new_inner(IBM, name, type, ptype_name, level, eloc, created);
	}
	return E;
}

#line 67 "inter/bytecode-module/Chapter 4/The Package Construct.w"
inter_error_message *PackageInstruction__new_inner(inter_bookmark *IBM,
	text_stream *name_text, inter_type type, inter_symbol *ptype_name, inter_ti level,
	inter_error_location *eloc, inter_package **created) {
	inter_tree *I = InterBookmark__tree(IBM);
	inter_warehouse *warehouse = InterBookmark__warehouse(IBM);
	inter_ti STID = InterWarehouse__create_symbols_table(warehouse);
	inter_error_message *E = NULL;
	inter_symbol *package_name =
		TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), name_text, &E);
	if (E) return E;
	inter_tree_node *P = Inode__new_with_5_data_fields(IBM, PACKAGE_IST,
		    InterSymbolsTable__id_at_bookmark(IBM, package_name),
		    InterTypes__to_TID_at(IBM, type),
		   InterSymbolsTable__id_from_symbol(I, NULL, ptype_name),
		 STID,
		     0, 
		eloc, level);
	inter_ti PID = InterWarehouse__create_package(warehouse, I);
	inter_package *pack = InterWarehouse__get_package(warehouse, PID);
	pack->package_head = P;
	P->W.instruction[PID_PACKAGE_IFLD] = PID;
	InterPackage__set_scope(pack, InterWarehouse__get_symbols_table(warehouse, STID));
	InterWarehouse__set_symbols_table_owner(warehouse, STID, pack);

	E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);

	LargeScale__note_package_name(I, pack, name_text);
	if (Str__eq(InterSymbol__identifier(ptype_name), TL_IS_5305))
		InterPackage__mark_as_a_function_body(pack);
	if (Str__eq(InterSymbol__identifier(ptype_name), TL_IS_5306))
		InterPackage__mark_as_a_linkage_package(pack);

	if (created) *created = pack;
	LOGIF(INTER_SYMBOLS, "Package $6 at IBM $5\n", pack, IBM);

	return NULL;
}

#line 107 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__transpose(inter_construct *IC, inter_tree_node *P, inter_ti *grid,
	inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[PID_PACKAGE_IFLD] = grid[P->W.instruction[PID_PACKAGE_IFLD]];
	P->W.instruction[SYMBOLS_PACKAGE_IFLD] = grid[P->W.instruction[SYMBOLS_PACKAGE_IFLD]];
}

#line 120 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__verify(inter_construct *IC, inter_tree_node *P, inter_package *owner,
	inter_error_message **E) {
	*E = VerifyingInter__SID_field(owner, P, DEFN_PACKAGE_IFLD, PACKAGE_IST);
	if (*E) return;
	*E = VerifyingInter__TID_field(owner, P, TYPE_PACKAGE_IFLD);
	if (*E) return;
	*E = VerifyingInter__GSID_field(P, PTYPE_PACKAGE_IFLD, PACKAGETYPE_IST);
	if (*E) return;
	*E = VerifyingInter__symbols_table_field(owner, P, SYMBOLS_PACKAGE_IFLD);
	if (*E) return;
	*E = VerifyingInter__package_field(owner, P, PID_PACKAGE_IFLD);
	if (*E) return;

	inter_package *pack = Inode__ID_to_package(P, P->W.instruction[PID_PACKAGE_IFLD]);
	if (pack) pack->package_head = P; else internal_error("no package in PID field");
}

#line 137 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__verify_children(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	if (InterPackage__is_a_function_body(PackageInstruction__at_this_head(P))) {
		LOOP_THROUGH_INTER_CHILDREN(C, P) {
			if ((C->W.instruction[0] != LABEL_IST) &&
				(C->W.instruction[0] != LOCAL_IST) &&
				(C->W.instruction[0] != CODE_IST) &&
				(C->W.instruction[0] != COMMENT_IST)) {
				*E = Inode__error(C, TL_IS_5307, NULL);
				return;
			}
		}
	}
}

#line 155 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	inter_symbol *ptype_name = LargeScale__package_type(InterBookmark__tree(IBM), ilp->mr.exp[1]);

	inter_type type = InterTypes__unchecked();
	text_stream *identifier = ilp->mr.exp[0];
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, identifier, U"%((%c+)%) (%c+)")) {
		type = InterTypes__parse_simple(InterBookmark__scope(IBM), eloc, mr.exp[0], E);
		identifier = mr.exp[1];
	}
	if (*E == NULL) {
		inter_package *pack = NULL;
		*E = PackageInstruction__new(IBM, identifier, type, FALSE, ptype_name,
			(inter_ti) ilp->indent_level, eloc, &pack);
		if (*E == NULL) InterBookmark__move_into_package(IBM, pack);
	}
	Regexp__dispose_of(&mr);
}

#line 178 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_package *pack = PackageInstruction__at_this_head(P);
	inter_symbol *ptype_name =
		InterSymbolsTable__global_symbol_from_ID_at_node(P, PTYPE_PACKAGE_IFLD);
	WRITE("package ");
	TextualInter__write_optional_type_marker(OUT, P, TYPE_PACKAGE_IFLD);
	WRITE("%S %S", InterPackage__name(pack), InterSymbol__identifier(ptype_name));
}

#line 191 "inter/bytecode-module/Chapter 4/The Package Construct.w"
inter_error_message *PackageInstruction__write_plugs_and_sockets(OUTPUT_STREAM,
	inter_tree_node *P) {
	inter_package *pack = PackageInstruction__at_this_head(P);
	if (pack) {
		inter_symbols_table *locals = InterPackage__scope(pack);
		int L = Inode__get_level(P) + 1;
		LOOP_OVER_SYMBOLS_TABLE(S, locals) {
			if (InterSymbol__is_plug(S)) {
				PlugInstruction__write_declaration(OUT, S, L);
				WRITE("\n");
			}
		}
		LOOP_OVER_SYMBOLS_TABLE(S, locals) {
			if (InterSymbol__is_socket(S)) {
				PlugInstruction__write_declaration(OUT, S, L);
				WRITE("\n");
			}
		}
	}
	return NULL;
}

#line 217 "inter/bytecode-module/Chapter 4/The Package Construct.w"
int PackageInstruction__is(inter_symbol *package_name) {
	if (package_name == NULL) return FALSE;
	inter_tree_node *D = InterSymbol__definition(package_name);
	if (D == NULL) return FALSE;
	if (Inode__isnt(D, PACKAGE_IST)) return FALSE;
	return TRUE;
}

#line 225 "inter/bytecode-module/Chapter 4/The Package Construct.w"
int PackageInstruction__is_function(inter_symbol *package_name) {
	if (package_name == NULL) return FALSE;
	inter_tree_node *D = InterSymbol__definition(package_name);
	return InterPackage__is_a_function_body(PackageInstruction__at_this_head(D));
}

#line 231 "inter/bytecode-module/Chapter 4/The Package Construct.w"
inter_package *PackageInstruction__which(inter_symbol *package_name) {
	if (package_name == NULL) return NULL;
	inter_tree_node *D = InterSymbol__definition(package_name);
	if (D == NULL) return NULL;
	return Inode__ID_to_package(D, D->W.instruction[PID_PACKAGE_IFLD]);
}

#line 238 "inter/bytecode-module/Chapter 4/The Package Construct.w"
inter_package *PackageInstruction__at_this_head(inter_tree_node *D) {
	if (D == NULL) return NULL;
	if (Inode__isnt(D, PACKAGE_IST)) return NULL;
	return Inode__ID_to_package(D, D->W.instruction[PID_PACKAGE_IFLD]);
}

#line 244 "inter/bytecode-module/Chapter 4/The Package Construct.w"
inter_symbol *PackageInstruction__name_symbol(inter_package *pack) {
	if (pack == NULL) return NULL;
	inter_tree_node *D = pack->package_head;
	inter_symbol *package_name =
		InterSymbolsTable__symbol_from_ID_at_node(D, DEFN_PACKAGE_IFLD);
	return package_name;
}

#line 255 "inter/bytecode-module/Chapter 4/The Package Construct.w"
inter_symbol *PackageInstruction__get_type_of(inter_tree *I, inter_tree_node *P) {
	if (Inode__is(P, PACKAGE_IST))
		return InterSymbolsTable__symbol_from_ID(
			InterTree__global_scope(I), P->W.instruction[PTYPE_PACKAGE_IFLD]);
	return NULL;
}

#line 266 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__set_type(inter_tree *I, inter_tree_node *P, inter_symbol *ptype) {
	if (Inode__is(P, PACKAGE_IST))
		P->W.instruction[PTYPE_PACKAGE_IFLD] = InterSymbolsTable__id_from_symbol(I, NULL, ptype);
	else internal_error("wrote primitive to non-primitive invocation");
}

#line 272 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__set_name_symbol(inter_package *pack, inter_symbol *S) {
	if (pack == NULL) internal_error("no package");
	inter_tree_node *D = pack->package_head;
	S->definition = D;
	inter_package *S_pack = InterSymbol__package(S);
	D->W.instruction[DEFN_PACKAGE_IFLD] =
		InterSymbolsTable__id_from_symbol_not_creating(InterPackage__tree(S_pack), S_pack, S);
}

#line 281 "inter/bytecode-module/Chapter 4/The Package Construct.w"
void PackageInstruction__set_data_type(inter_package *pack, inter_type type) {
	if (pack == NULL) internal_error("no package");
	inter_tree_node *D = pack->package_head;
	D->W.instruction[TYPE_PACKAGE_IFLD] =
		InterTypes__to_TID(InterPackage__scope(InterPackage__parent(pack)), type);
}

#line 9 "inter/bytecode-module/Chapter 4/The PackageType Construct.w"
void PackageTypeInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PACKAGETYPE_IST, TL_IS_5308);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_PTYPE_IFLD, -1);
	InterInstruction__specify_syntax(IC, TL_IS_5309);
	InterInstruction__data_extent_always(IC, 1);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PackageTypeInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, PackageTypeInstruction__write);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
}

#line 26 "inter/bytecode-module/Chapter 4/The PackageType Construct.w"
inter_error_message *PackageTypeInstruction__new(inter_bookmark *IBM, inter_symbol *ptype,
	inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_1_data_field(IBM, PACKAGETYPE_IST,
		 InterSymbolsTable__id_at_bookmark(IBM, ptype),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 40 "inter/bytecode-module/Chapter 4/The PackageType Construct.w"
void PackageTypeInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	inter_symbol *ptype_name =
		TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), ilp->mr.exp[0], E);
	if (*E) return;

	*E = PackageTypeInstruction__new(IBM, ptype_name, (inter_ti) ilp->indent_level, eloc);
}

#line 52 "inter/bytecode-module/Chapter 4/The PackageType Construct.w"
void PackageTypeInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *ptype_name = InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_PTYPE_IFLD);
	WRITE("packagetype %S", InterSymbol__identifier(ptype_name));
}

#line 9 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
void PermissionInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PERMISSION_IST, TL_IS_5310);
	InterInstruction__specify_syntax(IC,
		TL_IS_5311);
	InterInstruction__data_extent_always(IC, 3);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PermissionInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, PermissionInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_XREF_MTID, PermissionInstruction__xref);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, PermissionInstruction__write);
}

#line 30 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
inter_error_message *PermissionInstruction__new(inter_bookmark *IBM, inter_symbol *prop_s,
	inter_symbol *owner_s, inter_symbol *storage_s, inter_ti level,
	inter_error_location *eloc) {
	inter_ti SID = 0;
	if (storage_s) SID = InterSymbolsTable__id_at_bookmark(IBM, storage_s);
	inter_tree_node *P = Inode__new_with_3_data_fields(IBM, PERMISSION_IST,
		    InterSymbolsTable__id_at_bookmark(IBM, prop_s),
		   InterSymbolsTable__id_at_bookmark(IBM, owner_s),
		 SID,
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 55 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
void PermissionInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__SID_field(owner, P, PROP_PERM_IFLD, PROPERTY_IST);
	if (*E) return;
	*E = VerifyingInter__POID_field(owner, P, OWNER_PERM_IFLD);
	if (*E) return;
	if (P->W.instruction[STORAGE_PERM_IFLD]) {
		*E = VerifyingInter__SID_field(owner, P, STORAGE_PERM_IFLD, CONSTANT_IST);
		if (*E) return;
	}
}

#line 67 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
void PermissionInstruction__xref(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	inter_symbol *prop_s = InterSymbolsTable__symbol_from_ID_at_node(P, PROP_PERM_IFLD);
	inter_symbol *owner_s = InterSymbolsTable__symbol_from_ID_at_node(P, OWNER_PERM_IFLD);

	inter_node_list *FL = NULL;
	if (TypenameInstruction__is(owner_s)) {
		if (InterTypes__is_enumerated(InterTypes__from_type_name(owner_s)) == FALSE) {
			*E = Inode__error(P, TL_IS_5312, NULL);
			return;
		}
		FL = TypenameInstruction__permissions_list(owner_s);
	} else if (InstanceInstruction__is(owner_s)) {
		FL = InstanceInstruction__permissions_list(owner_s);
	} else {
		*E = Inode__error(P, TL_IS_5313, NULL);
		return;
	}
	if (FL == NULL) {
		*E = Inode__error(P, TL_IS_5314, NULL);
		return;
	}
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, FL)
		if (InterSymbolsTable__symbol_from_ID_at_node(X, PROP_PERM_IFLD) == prop_s) {
			*E = Inode__error(P, TL_IS_5315, InterSymbol__identifier(prop_s));
			return;
		}
	InterNodeList__add(FL, P);

	FL = Inode__ID_to_frame_list(P, PropertyInstruction__permissions_list(prop_s));
	if (FL == NULL) {
		*E = Inode__error(P, TL_IS_5316, NULL);
		return;
	}
	InterNodeList__add(FL, P);
}

#line 108 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
void PermissionInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *owner_name = ilp->mr.exp[0];
	text_stream *prop_name = ilp->mr.exp[1];
	text_stream *storage_name = ilp->mr.exp[2];

	inter_symbol *prop_s =
		TextualInter__find_symbol(IBM, eloc, prop_name, PROPERTY_IST, E);
	if (*E) return;
	inter_symbol *owner_s =
		PropertyValueInstruction__parse_owner(eloc, InterBookmark__scope(IBM), owner_name, E);
	if (*E) return;
	inter_symbol *store = NULL;
	if (Str__len(storage_name) > 0) {
		store = TextualInter__find_symbol(IBM, eloc, storage_name, CONSTANT_IST, E);
		if (*E) return;
	}

	*E = PermissionInstruction__new(IBM, prop_s, owner_s, store,
		(inter_ti) ilp->indent_level, eloc);
}

#line 133 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
void PermissionInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("permission for ");
	TextualInter__write_symbol_from(OUT, P, OWNER_PERM_IFLD);
	WRITE(" to have ");
	TextualInter__write_symbol_from(OUT, P, PROP_PERM_IFLD);
	if (PermissionInstruction__storage(P)) {
		WRITE(" ");
		TextualInter__write_symbol_from(OUT, P, STORAGE_PERM_IFLD);
	}
}

#line 147 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
inter_symbol *PermissionInstruction__property(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PERMISSION_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, PROP_PERM_IFLD);
}

#line 153 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
inter_symbol *PermissionInstruction__owner(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PERMISSION_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, OWNER_PERM_IFLD);
}

#line 159 "inter/bytecode-module/Chapter 4/The Permission Construct.w"
inter_symbol *PermissionInstruction__storage(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PERMISSION_IST)) return NULL;
	if (P->W.instruction[STORAGE_PERM_IFLD] == 0) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, STORAGE_PERM_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
void PragmaInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PRAGMA_IST, TL_IS_5317);
	InterInstruction__specify_syntax(IC, TL_IS_5318);
	InterInstruction__data_extent_always(IC, 2);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PragmaInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, PragmaInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, PragmaInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, PragmaInstruction__write);
}

#line 28 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
inter_error_message *PragmaInstruction__new(inter_bookmark *IBM, text_stream *target_name,
	text_stream *content, inter_ti level, struct inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_2_data_fields(IBM, PRAGMA_IST,
		 InterWarehouse__create_text_at(IBM, target_name),
		   InterWarehouse__create_text_at(IBM, content),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 40 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
void PragmaInstruction__transpose(inter_construct *IC, inter_tree_node *P, inter_ti *grid,
	inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[TARGET_PRAGMA_IFLD] = grid[P->W.instruction[TARGET_PRAGMA_IFLD]];
	P->W.instruction[TEXT_PRAGMA_IFLD] = grid[P->W.instruction[TEXT_PRAGMA_IFLD]];
}

#line 49 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
void PragmaInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__text_field(owner, P, TARGET_PRAGMA_IFLD);
	if (*E) return;
	*E = VerifyingInter__text_field(owner, P, TEXT_PRAGMA_IFLD);
	if (*E) return;
}

#line 62 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
void PragmaInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *target_name = ilp->mr.exp[0];
	text_stream *content_token = ilp->mr.exp[1];
	TEMPORARY_TEXT(raw)
	*E = TextualInter__parse_literal_text(raw, content_token, 0, Str__len(content_token), eloc);
	if (*E == NULL)
		*E = PragmaInstruction__new(IBM, target_name, raw, (inter_ti) ilp->indent_level, eloc);
	DISCARD_TEXT(raw)
}

#line 76 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
void PragmaInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("pragma %S ", PragmaInstruction__target(P));
	TextualInter__write_text(OUT, PragmaInstruction__content(P));
}

#line 84 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
text_stream *PragmaInstruction__target(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PRAGMA_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[TARGET_PRAGMA_IFLD]);
}

#line 90 "inter/bytecode-module/Chapter 4/The Pragma Construct.w"
text_stream *PragmaInstruction__content(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PRAGMA_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[TEXT_PRAGMA_IFLD]);
}

#line 9 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
void PrimitiveInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PRIMITIVE_IST, TL_IS_5319);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_PRIM_IFLD, -1);
	InterInstruction__specify_syntax(IC, TL_IS_5320);
	InterInstruction__data_extent_at_least(IC, 3);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PrimitiveInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, PrimitiveInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, PrimitiveInstruction__write);
}

#line 37 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
inter_error_message *PrimitiveInstruction__new(inter_bookmark *IBM, inter_symbol *prim_name,
	text_stream *from, text_stream *to, inter_ti level, inter_error_location *eloc) {

	inter_tree_node *F = Inode__new_with_2_data_fields(IBM, PRIMITIVE_IST,
		 InterSymbolsTable__id_at_bookmark(IBM, prim_name),
		 0,
		eloc, level);

	inter_error_message *E = NULL;
	text_stream *in = from;
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, in, U" *(%i+) *(%c*)")) {
		inter_ti lcat = PrimitiveInstruction__read_category(eloc, mr.exp[0], &E);
		if (E) break;
		if (lcat == 0) break;
		Inode__extend_instruction_by(F, 1);
		F->W.instruction[F->W.extent - 1] = lcat;
		Str__copy(in, mr.exp[1]);
	}
	Regexp__dispose_of(&mr);
	if (E) return E;

	inter_ti rcat = PrimitiveInstruction__read_category(eloc, to, &E);
	if (E) return E;
	Inode__extend_instruction_by(F, 1);
	F->W.instruction[F->W.extent - 1] = rcat;

	E = VerifyingInter__instruction(InterBookmark__package(IBM), F);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(F, IBM);

	return NULL;
}

#line 74 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
void PrimitiveInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	if (P->W.instruction[BIP_PRIM_IFLD] >= MAX_BIPS) {
		*E = Inode__error(P, TL_IS_5321, NULL);
		return;
	}
	inter_symbol *prim_name = PrimitiveInstruction__primitive(P);
	if ((prim_name == NULL) ||
		(Str__get_first_char(InterSymbol__identifier(prim_name)) != '!')) {
		*E = Inode__error(P, TL_IS_5322, NULL);
		return;
	}
	int voids = 0, args = 0;
	for (int i=SIGNATURE_PRIM_IFLD; i<P->W.extent-1; i++) {
		inter_ti prim_cat = P->W.instruction[i];
		if (PrimitiveInstruction__category_is_valid(prim_cat) == FALSE) {
			*E = Inode__error(P, TL_IS_5323, NULL);
			return;
		}
		if (prim_cat == 0) voids++;
		args++;
	}
	if ((voids > 1) || ((voids == 1) && (args > 1))) {
		*E = Inode__error(P, TL_IS_5324, NULL);
		return;
	}
}

#line 105 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
void PrimitiveInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	inter_symbol *prim_name =
		TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), ilp->mr.exp[0], E);
	if (*E) return;
	*E = PrimitiveInstruction__new(IBM, prim_name, ilp->mr.exp[1], ilp->mr.exp[2],
		(inter_ti) ilp->indent_level, eloc);
}

#line 117 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
void PrimitiveInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *prim_name = InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_PRIM_IFLD);
	WRITE("primitive %S", InterSymbol__identifier(prim_name));
	for (int i=SIGNATURE_PRIM_IFLD; i<P->W.extent-1; i++) {
		WRITE(" ");
		PrimitiveInstruction__write_category(OUT, P->W.instruction[i]);
	}
	if (SIGNATURE_PRIM_IFLD == P->W.extent-1) WRITE(" void");
	WRITE(" -> ");
	PrimitiveInstruction__write_category(OUT, P->W.instruction[P->W.extent-1]);
}

#line 135 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
inter_ti PrimitiveInstruction__get_BIP(inter_symbol *prim) {
	if (prim == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(prim);
	if (D == NULL) return 0;
	return D->W.instruction[BIP_PRIM_IFLD];
}

#line 142 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
void PrimitiveInstruction__set_BIP(inter_symbol *prim, inter_ti BIP) {
	if (prim == NULL) internal_error("no primitive for BIP");
	inter_tree_node *D = InterSymbol__definition(prim);
	if (D == NULL) internal_error("undefined primitive for BIP");
	D->W.instruction[BIP_PRIM_IFLD] = BIP;
}

#line 157 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
inter_ti PrimitiveInstruction__read_category(inter_error_location *eloc, text_stream *T,
	inter_error_message **E) {
	*E = NULL;
	if (Str__eq(T, TL_IS_5325)) return 0;
	if (Str__eq(T, TL_IS_5326)) return VAL_PRIM_CAT;
	if (Str__eq(T, TL_IS_5327)) return REF_PRIM_CAT;
	if (Str__eq(T, TL_IS_5328)) return LAB_PRIM_CAT;
	if (Str__eq(T, TL_IS_5329)) return CODE_PRIM_CAT;
	*E = InterErrors__quoted(TL_IS_5330, T, eloc);
	return VAL_PRIM_CAT;
}

#line 169 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
void PrimitiveInstruction__write_category(OUTPUT_STREAM, inter_ti cat) {
	WRITE("%s", PrimitiveInstruction__cat_name(cat));
}

#line 173 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
char *PrimitiveInstruction__cat_name(inter_ti cat) {
	switch (cat) {
		case REF_PRIM_CAT: return "ref";
		case VAL_PRIM_CAT: return "val";
		case LAB_PRIM_CAT: return "lab";
		case CODE_PRIM_CAT: return "code";
		case 0: return "void";
	}
	return "<unknown>";
}

#line 184 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
int PrimitiveInstruction__category_is_valid(inter_ti cat) {
	switch (cat) {
		case VAL_PRIM_CAT: return TRUE;
		case REF_PRIM_CAT: return TRUE;
		case LAB_PRIM_CAT: return TRUE;
		case CODE_PRIM_CAT: return TRUE;
		case 0: return TRUE;
	}
	return FALSE;
}

#line 198 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
int PrimitiveInstruction__arity(inter_symbol *prim) {
	if (prim == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(prim);
	if (D == NULL) return 0;
	return D->W.extent - SIGNATURE_PRIM_IFLD - 1;
}

#line 205 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
inter_ti PrimitiveInstruction__operand_category(inter_symbol *prim, int i) {
	if (prim == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(prim);
	if (D == NULL) return 0;
	return D->W.instruction[SIGNATURE_PRIM_IFLD + i];
}

#line 212 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
inter_ti PrimitiveInstruction__result_category(inter_symbol *prim) {
	if (prim == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(prim);
	if (D == NULL) return 0;
	return D->W.instruction[D->W.extent - 1];
}

#line 219 "inter/bytecode-module/Chapter 4/The Primitive Construct.w"
inter_symbol *PrimitiveInstruction__primitive(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PRIMITIVE_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_PRIM_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 4/The Property Construct.w"
void PropertyInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PROPERTY_IST, TL_IS_5331);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_PROP_IFLD, TYPE_PROP_IFLD);
	InterInstruction__specify_syntax(IC, TL_IS_5332);
	InterInstruction__data_extent_always(IC, 3);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PropertyInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, PropertyInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, PropertyInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, PropertyInstruction__write);
}

#line 30 "inter/bytecode-module/Chapter 4/The Property Construct.w"
inter_error_message *PropertyInstruction__new(inter_bookmark *IBM, inter_symbol *prop_s,
	inter_type prop_type, inter_ti level, inter_error_location *eloc) {
	inter_package *pack = InterBookmark__package(IBM);
	inter_warehouse *warehouse = InterBookmark__warehouse(IBM);
	inter_tree_node *P = Inode__new_with_3_data_fields(IBM, PROPERTY_IST,
		      InterSymbolsTable__id_at_bookmark(IBM, prop_s),
		      InterTypes__to_TID_at(IBM, prop_type),
		 InterWarehouse__create_node_list(warehouse, pack),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(pack, P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 45 "inter/bytecode-module/Chapter 4/The Property Construct.w"
void PropertyInstruction__transpose(inter_construct *IC, inter_tree_node *P,
	inter_ti *grid, inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[PERM_LIST_PROP_IFLD] = grid[P->W.instruction[PERM_LIST_PROP_IFLD]];
}

#line 53 "inter/bytecode-module/Chapter 4/The Property Construct.w"
void PropertyInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__TID_field(owner, P, TYPE_PROP_IFLD);
	if (*E) return;
	*E = VerifyingInter__node_list_field(owner, P, PERM_LIST_PROP_IFLD);
	if (*E) return;
}

#line 64 "inter/bytecode-module/Chapter 4/The Property Construct.w"
void PropertyInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *type_text = NULL, *name_text = ilp->mr.exp[0];
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, name_text, U"%((%c+)%) (%c+)")) {
		type_text = mr.exp[0]; name_text = mr.exp[1];
	}
	inter_symbols_table *scope = InterBookmark__scope(IBM);
	inter_symbol *prop_name = TextualInter__new_symbol(eloc, scope, name_text, E);
	inter_type prop_type = InterTypes__unchecked();
	if (*E == NULL) prop_type = InterTypes__parse_simple(scope, eloc, type_text, E);
	Regexp__dispose_of(&mr);
	if (*E) return;

	SymbolAnnotation__copy_set_to_symbol(&(ilp->set), prop_name);
	*E = PropertyInstruction__new(IBM, prop_name, prop_type,
		(inter_ti) ilp->indent_level, eloc);
}

#line 86 "inter/bytecode-module/Chapter 4/The Property Construct.w"
void PropertyInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *prop_name = InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_PROP_IFLD);
	WRITE("property ");
	TextualInter__write_optional_type_marker(OUT, P, TYPE_PROP_IFLD);
	WRITE("%S", InterSymbol__identifier(prop_name));
}

#line 96 "inter/bytecode-module/Chapter 4/The Property Construct.w"
inter_symbol *PropertyInstruction__property(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PROPERTY_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_PROP_IFLD);
}

#line 102 "inter/bytecode-module/Chapter 4/The Property Construct.w"
inter_ti PropertyInstruction__permissions_list(inter_symbol *prop_name) {
	if (prop_name == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(prop_name);
	if (D == NULL) return 0;
	return D->W.instruction[PERM_LIST_PROP_IFLD];
}

#line 9 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
void PropertyValueInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PROPERTYVALUE_IST, TL_IS_5333);
	InterInstruction__specify_syntax(IC, TL_IS_5334);
	InterInstruction__data_extent_always(IC, 4);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PropertyValueInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, PropertyValueInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, PropertyValueInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_XREF_MTID, PropertyValueInstruction__xref);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, PropertyValueInstruction__write);
}

#line 31 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
inter_error_message *PropertyValueInstruction__new(inter_bookmark *IBM,
	inter_symbol *prop_s, inter_symbol *owner_s, inter_pair val, inter_ti level,
	inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_4_data_fields(IBM, PROPERTYVALUE_IST,
		  InterSymbolsTable__id_at_bookmark(IBM, prop_s),
		 InterSymbolsTable__id_at_bookmark(IBM, owner_s),
		  InterValuePairs__to_word1(val),
		  InterValuePairs__to_word2(val),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 46 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
void PropertyValueInstruction__transpose(inter_construct *IC, inter_tree_node *P,
	inter_ti *grid, inter_ti grid_extent, inter_error_message **E) {
	InterValuePairs__set(P, VAL1_PVAL_IFLD,
		InterValuePairs__transpose(InterValuePairs__get(P, VAL1_PVAL_IFLD), grid, grid_extent, E));
}

#line 56 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
void PropertyValueInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__SID_field(owner, P, PROP_PVAL_IFLD, PROPERTY_IST);
	if (*E) return;
	*E = VerifyingInter__POID_field(owner, P, OWNER_PVAL_IFLD);
	if (*E) return;
}

#line 64 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
void PropertyValueInstruction__xref(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	inter_symbol *prop_s = PropertyValueInstruction__property(P);
	inter_package *owner = Inode__get_package(P);
	*E = VerifyingInter__data_pair_fields(owner, P, VAL1_PVAL_IFLD, InterTypes__unchecked());
	if (*E) return;
	inter_symbol *owner_s = PropertyValueInstruction__owner(P);

	if (PropertyValueInstruction__permitted(owner_s, prop_s) == FALSE) {
		text_stream *err = Str__new();
		WRITE_TO(err, "no permission for '%S' to have this property",
			InterSymbol__identifier(owner_s));
		*E = Inode__error(P, err, InterSymbol__identifier(prop_s));
		return;
	}

	inter_node_list *FL;
	if (TypenameInstruction__is(owner_s))
		FL = TypenameInstruction__properties_list(owner_s);
	else
		FL = InstanceInstruction__properties_list(owner_s);
	inter_tree_node *X;
	LOOP_THROUGH_INTER_NODE_LIST(X, FL)
		if (PropertyValueInstruction__property(X) == prop_s) {
			*E = Inode__error(P, TL_IS_5335, NULL);
			return;
		}

	InterNodeList__add(FL, P);
}

#line 95 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
int PropertyValueInstruction__permitted(inter_symbol *owner, inter_symbol *prop_s) {
	if (InstanceInstruction__is(owner)) {
		inter_node_list *FL = InstanceInstruction__permissions_list(owner);
		inter_tree_node *X;
		LOOP_THROUGH_INTER_NODE_LIST(X, FL)
			if (PermissionInstruction__property(X) == prop_s)
				return TRUE;
		owner = InstanceInstruction__typename(owner);
	}
	while (owner) {
		inter_node_list *FL = TypenameInstruction__permissions_list(owner);
		if (FL == NULL) internal_error("no permissions list");
		inter_tree_node *X;
		LOOP_THROUGH_INTER_NODE_LIST(X, FL)
			if (PermissionInstruction__property(X) == prop_s)
				return TRUE;
		owner = TypenameInstruction__super(owner);
	}
	return FALSE;
}

#line 119 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
void PropertyValueInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *prop_name = ilp->mr.exp[0], *owner_name = ilp->mr.exp[1];
	inter_symbol *prop_s = TextualInter__find_symbol(IBM, eloc, prop_name, PROPERTY_IST, E);
	if (*E) return;
	inter_symbol *owner_s = PropertyValueInstruction__parse_owner(eloc,
		InterBookmark__scope(IBM), owner_name, E);
	if (*E) return;

	inter_type val_type = InterTypes__of_symbol(prop_s);
	inter_pair val = InterValuePairs__undef();
	*E = TextualInter__parse_pair(ilp->line, eloc, IBM, val_type, ilp->mr.exp[2], &val);
	if (*E) return;

	*E = PropertyValueInstruction__new(IBM, prop_s, owner_s, val,
		(inter_ti) ilp->indent_level, eloc);
}

#line 137 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
inter_symbol *PropertyValueInstruction__parse_owner(inter_error_location *eloc,
	inter_symbols_table *T, text_stream *name, inter_error_message **E) {
	*E = NULL;
	inter_symbol *symb = InterSymbolsTable__symbol_from_name(T, name);
	if (symb == NULL) {
		*E = InterErrors__quoted(TL_IS_5336, name, eloc);
		return NULL;
	}
	inter_tree_node *D = InterSymbol__definition(symb);
	if (D == NULL) {
		*E = InterErrors__quoted(TL_IS_5337, name, eloc);
		return NULL;
	}
	if ((Inode__isnt(D, TYPENAME_IST)) &&
		(Inode__isnt(D, INSTANCE_IST))) {
		*E = InterErrors__quoted(TL_IS_5338, name, eloc);
		return NULL;
	}
	return symb;
}

#line 161 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
void PropertyValueInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("propertyvalue ");
	TextualInter__write_symbol_from(OUT, P, PROP_PVAL_IFLD);
	WRITE(" of ");
	TextualInter__write_symbol_from(OUT, P, OWNER_PVAL_IFLD);
	WRITE(" = ");
	TextualInter__write_pair(OUT, P, PropertyValueInstruction__value(P));
}

#line 173 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
inter_symbol *PropertyValueInstruction__property(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PROPERTYVALUE_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, PROP_PVAL_IFLD);
}

#line 179 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
inter_symbol *PropertyValueInstruction__owner(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PROPERTYVALUE_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, OWNER_PVAL_IFLD);
}

#line 185 "inter/bytecode-module/Chapter 4/The PropertyValue Construct.w"
inter_pair PropertyValueInstruction__value(inter_tree_node *P) {
	if (P == NULL) return InterValuePairs__undef();
	if (Inode__isnt(P, PROPERTYVALUE_IST)) return InterValuePairs__undef();
	return InterValuePairs__get(P, VAL1_PVAL_IFLD);
}

#line 10 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
void ProvenanceInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PROVENANCE_IST, TL_IS_5339);
	InterInstruction__specify_syntax(IC, TL_IS_5340);
	InterInstruction__data_extent_always(IC, 2);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, ProvenanceInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, ProvenanceInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, ProvenanceInstruction__write);
	InterInstruction__allow_in_depth_range(IC, 0, INFINITELY_DEEP);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
}

#line 35 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
inter_error_message *ProvenanceInstruction__new(inter_bookmark *IBM,
	inter_symbol *origin, inter_ti line_number,
	inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P;
	if (origin) {
		inter_ti OID = InterSymbolsTable__id_from_symbol(InterBookmark__tree(IBM), NULL, origin);
		P = Inode__new_with_2_data_fields(IBM, PROVENANCE_IST,
			 OID,
			   line_number,
			eloc, level);
	} else {
		P = Inode__new_with_2_data_fields(IBM, PROVENANCE_IST,
			 0,
			   0,
			eloc, level);
	}
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 57 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
inter_error_message *ProvenanceInstruction__new_from_provenance(inter_bookmark *IBM,
	text_provenance prov,
	inter_ti level, inter_error_location *eloc) {
	inter_symbol *origin = Origins__filename_to_origin(
		InterBookmark__tree(IBM), prov.textual_filename);
	return ProvenanceInstruction__new(IBM, origin,
		(inter_ti) prov.line_number, level, eloc);
}

#line 72 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
void ProvenanceInstruction__migrate(inter_tree_node *P, inter_tree *I) {
	text_provenance prov = ProvenanceInstruction__provenance(P);
	inter_symbol *new_origin = Origins__filename_to_origin(I, prov.textual_filename);
	if (new_origin)
		P->W.instruction[ORIGIN_PROVENANCE_IFLD] =
			InterSymbolsTable__id_from_symbol(I, NULL, new_origin);
}

#line 84 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
void ProvenanceInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	inter_symbol *origin = ProvenanceInstruction__origin(P);
	if (origin) {
		inter_tree_node *D = InterSymbol__definition(origin);
		if ((D == NULL) || (Inode__isnt(D, ORIGIN_IST))) {
			*E = Inode__error(P, TL_IS_5341, NULL);
			return;
		}
	}
}

#line 99 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
void ProvenanceInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *textual = ilp->mr.exp[0];
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, textual, U"@(%C+) (%d+)")) {
		inter_tree *I = InterBookmark__tree(IBM);
		inter_symbol *origin =
			InterSymbolsTable__symbol_from_name(InterTree__global_scope(I), mr.exp[0]);
		if (origin == NULL) *E = InterErrors__plain(TL_IS_5342, eloc);
		else {
			inter_ti line_number = (inter_ti) Str__atoi(mr.exp[1], 0);
			*E = ProvenanceInstruction__new(IBM, origin, line_number,
				(inter_ti) ilp->indent_level, eloc);
		}
	} else if (Str__eq(textual, TL_IS_5343)) {
		*E = ProvenanceInstruction__new(IBM, NULL, 0,
			(inter_ti) ilp->indent_level, eloc);
	} else {
		*E = InterErrors__plain(TL_IS_5344, eloc);
	}
	Regexp__dispose_of(&mr);
}

#line 125 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
void ProvenanceInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("provenance ");
	inter_symbol *origin = ProvenanceInstruction__origin(P);
	if (origin) {
		WRITE("@%S %d", InterSymbol__identifier(origin),
			(int) P->W.instruction[LINE_PROVENANCE_IFLD]);
	} else {
		WRITE("-");
	}
}

#line 139 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
inter_symbol *ProvenanceInstruction__origin(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, PROVENANCE_IST)) return NULL;
	if (P->W.instruction[ORIGIN_PROVENANCE_IFLD] == 0) return NULL;
	return InterSymbolsTable__symbol_from_ID(
		InterTree__global_scope(Inode__tree(P)), P->W.instruction[ORIGIN_PROVENANCE_IFLD]);
}

#line 147 "inter/bytecode-module/Chapter 4/The Provenance Construct.w"
text_provenance ProvenanceInstruction__provenance(inter_tree_node *P) {
	inter_symbol *origin = ProvenanceInstruction__origin(P);
	if (origin == NULL) return Provenance__nowhere();
	inter_tree_node *D = InterSymbol__definition(origin);
	return Provenance__at_file_and_line(
		OriginInstruction__filename(D),
		(int) P->W.instruction[LINE_PROVENANCE_IFLD]);
}

#line 9 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
void TypenameInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(TYPENAME_IST, TL_IS_5345);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_TYPENAME_IFLD, -1);
	InterInstruction__specify_syntax(IC, TL_IS_5346);
	InterInstruction__data_extent_at_least(IC, 7);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, TypenameInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, TypenameInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, TypenameInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, TypenameInstruction__write);
}

#line 36 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_error_message *TypenameInstruction__new(inter_bookmark *IBM, inter_symbol *typename_s,
	inter_ti constructor, inter_symbol *super_s,
	int arity, inter_ti *operands, inter_ti level, inter_error_location *eloc) {
	inter_ti super_SID = 0;
	if (super_s) super_SID = InterSymbolsTable__id_at_bookmark(IBM, super_s);
	inter_package *pack = InterBookmark__package(IBM);
	inter_warehouse *warehouse = InterBookmark__warehouse(IBM);
	inter_tree_node *P = Inode__new_with_7_data_fields(IBM, TYPENAME_IST,
		         InterSymbolsTable__id_at_bookmark(IBM, typename_s),
		   0,
		 0,
		        super_SID,
		    InterWarehouse__create_node_list(warehouse, pack),
		        InterWarehouse__create_node_list(warehouse, pack),
		  constructor,
		eloc, level);
	if (arity > 0) {
		Inode__extend_instruction_by(P, (inter_ti) arity);
		for (int i=0; i<arity; i++)
			P->W.instruction[OPERANDS_TYPENAME_IFLD+i] = operands[i];
	}
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 63 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
void TypenameInstruction__transpose(inter_construct *IC, inter_tree_node *P,
	inter_ti *grid, inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[PERM_LIST_TYPENAME_IFLD] = grid[P->W.instruction[PERM_LIST_TYPENAME_IFLD]];
	P->W.instruction[PLIST_TYPENAME_IFLD] = grid[P->W.instruction[PLIST_TYPENAME_IFLD]];
}

#line 72 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
void TypenameInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	inter_symbol *typename_s = TypenameInstruction__typename(P);
	if ((P->W.instruction[ENUM_RANGE_TYPENAME_IFLD] > 0) &&
		(InterTypes__is_enumerated(InterTypes__from_type_name(typename_s)) == FALSE)) {
		*E = Inode__error(P, TL_IS_5347, NULL);
		return;
	}
	if (P->W.instruction[SUPER_TYPENAME_IFLD] != 0) {
		*E = VerifyingInter__SID_field(owner, P, SUPER_TYPENAME_IFLD, TYPENAME_IST);
		if (*E) return;
		inter_symbol *super_s = TypenameInstruction__super(typename_s);
		if (InterTypes__is_enumerated(InterTypes__from_type_name(super_s)) == FALSE) {
			*E = Inode__error(P, TL_IS_5348, NULL);
			return;
		}
	}
	*E = VerifyingInter__node_list_field(owner, P, PERM_LIST_TYPENAME_IFLD);
	if (*E) return;
	*E = VerifyingInter__node_list_field(owner, P, PLIST_TYPENAME_IFLD);
	if (*E) return;
	*E = VerifyingInter__constructor_field(P, CONSTRUCTOR_TYPENAME_IFLD);
	if (*E) return;
	inter_type type =
		InterTypes__from_constructor_code(TypenameInstruction__constructor(typename_s));
	int arity = P->W.extent - OPERANDS_TYPENAME_IFLD;
	for (int i=0; i<arity; i++) {
		*E = VerifyingInter__TID_field(owner, P, OPERANDS_TYPENAME_IFLD + i);
		if (*E) return;
	}
	if (InterTypes__arity_is_possible(type, arity) == FALSE) {
		text_stream *err = Str__new();
		WRITE_TO(err, "typename definition has arity %d, which is impossible for ", arity);
		InterTypes__write_type(err, type);
		*E = Inode__error(P, err, NULL);
		return;
	}
}

#line 114 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
void TypenameInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *typename_text = ilp->mr.exp[0];
	text_stream *operator_text = ilp->mr.exp[1];
	text_stream *defn_text = ilp->mr.exp[2];
	inter_symbol *symb =
		TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), typename_text, E);
	if (*E) return;

	inter_semisimple_type_description parsed_description;
	InterTypes__initialise_isstd(&parsed_description);
	inter_symbol *super_s = NULL;

	if (Str__eq(operator_text, TL_IS_5349)) {
		super_s = TextualInter__find_symbol(IBM, eloc, defn_text, TYPENAME_IST, E);
		if ((*E == NULL) &&
			(InterTypes__is_enumerated(InterTypes__from_type_name(super_s)) == FALSE)) {
				*E = InterErrors__quoted(TL_IS_5350, defn_text, eloc);
				return;
		}
		parsed_description.constructor_code = ENUM_ITCONC;
		parsed_description.arity = 0;
	} else if (Str__eq(operator_text, TL_IS_5351)) {
		*E = InterTypes__parse_semisimple(ilp->mr.exp[2], InterBookmark__scope(IBM),
			eloc, &parsed_description);
	} else {
		*E = InterErrors__quoted(TL_IS_5352, operator_text, eloc);
	}

	if (*E == NULL)
		*E = TypenameInstruction__new(IBM, symb, parsed_description.constructor_code,
			super_s, parsed_description.arity, parsed_description.operand_TIDs,
			(inter_ti) ilp->indent_level, eloc);
	InterTypes__dispose_of_isstd(&parsed_description);
}

#line 153 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
void TypenameInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *typename_s = TypenameInstruction__typename(P);
	WRITE("typename %S ", InterSymbol__identifier(typename_s));
	inter_symbol *super = TypenameInstruction__super(typename_s);
	if (super) {
		WRITE("<= ");
		TextualInter__write_symbol_from(OUT, P, SUPER_TYPENAME_IFLD);
	} else {
		WRITE("= ");
		InterTypes__write_typename_definition(OUT, typename_s);
	}
}

#line 169 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_symbol *TypenameInstruction__typename(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, TYPENAME_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_TYPENAME_IFLD);
}

#line 175 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_symbol *TypenameInstruction__super(inter_symbol *typename_s) {
	if (typename_s == NULL) return NULL;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(D, SUPER_TYPENAME_IFLD);
}

#line 182 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_node_list *TypenameInstruction__permissions_list(inter_symbol *typename_s) {
	if (typename_s == NULL) return NULL;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return NULL;
	return Inode__ID_to_frame_list(D, D->W.instruction[PERM_LIST_TYPENAME_IFLD]);
}

#line 189 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_node_list *TypenameInstruction__properties_list(inter_symbol *typename_s) {
	if (typename_s == NULL) return NULL;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return NULL;
	return Inode__ID_to_frame_list(D, D->W.instruction[PLIST_TYPENAME_IFLD]);
}

#line 199 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_ti TypenameInstruction__constructor(inter_symbol *typename_s) {
	if (typename_s == NULL) return UNCHECKED_ITCONC;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return UNCHECKED_ITCONC;
	return D->W.instruction[CONSTRUCTOR_TYPENAME_IFLD];
}

#line 206 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
int TypenameInstruction__arity(inter_symbol *typename_s) {
	if (typename_s == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return 0;
	return D->W.extent - OPERANDS_TYPENAME_IFLD;
}

#line 213 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_type TypenameInstruction__operand_type(inter_symbol *typename_s, int i) {
	if (typename_s == NULL) return InterTypes__unchecked();
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return InterTypes__unchecked();
	if (i >= D->W.extent - OPERANDS_TYPENAME_IFLD) return InterTypes__unchecked();
	inter_ti TID = D->W.instruction[OPERANDS_TYPENAME_IFLD + i];
	inter_symbols_table *T = InterPackage__scope_of(D);
	return InterTypes__from_TID(T, TID);
}

#line 226 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
inter_ti TypenameInstruction__next_enumerated_value(inter_symbol *typename_s) {
	if (typename_s == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return 0;
	return ++(D->W.instruction[ENUM_RANGE_TYPENAME_IFLD]);
}

#line 236 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
void TypenameInstruction__new_instance(inter_symbol *typename_s, inter_symbol *inst_name) {
	if (typename_s == NULL) return;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return;
	D->W.instruction[NO_INSTANCES_TYPENAME_IFLD]++;
	inter_symbol *S = TypenameInstruction__super(typename_s);
	if (S) TypenameInstruction__new_instance(S, inst_name);
}

#line 245 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
int TypenameInstruction__instance_count(inter_symbol *typename_s) {
	if (typename_s == NULL) return 0;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (D == NULL) return 0;
	return (int) D->W.instruction[NO_INSTANCES_TYPENAME_IFLD];
}

#line 255 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
int TypenameInstruction__is(inter_symbol *typename_s) {
	if (typename_s == NULL) return FALSE;
	inter_tree_node *D = InterSymbol__definition(typename_s);
	if (Inode__is(D, TYPENAME_IST)) return TRUE;
	return FALSE;
}

#line 262 "inter/bytecode-module/Chapter 4/The Typename Construct.w"
int TypenameInstruction__is_a(inter_symbol *typename1_s, inter_symbol *typename2_s) {
	inter_type type1 = InterTypes__from_type_name(typename1_s);
	inter_type type2 = InterTypes__from_type_name(typename2_s);
	if ((InterTypes__is_unchecked(type1)) || (InterTypes__is_unchecked(type2)))
		return TRUE;
	while (typename1_s) {
		if (typename1_s == typename2_s) return TRUE;
		typename1_s = TypenameInstruction__super(typename1_s);
	}
	return FALSE;
}

#line 9 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
void VariableInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(VARIABLE_IST, TL_IS_5353);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_VAR_IFLD, TYPE_VAR_IFLD);
	InterInstruction__specify_syntax(IC, TL_IS_5354);
	InterInstruction__data_extent_always(IC, 4);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, VariableInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, VariableInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, VariableInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, VariableInstruction__write);
}

#line 31 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
inter_error_message *VariableInstruction__new(inter_bookmark *IBM, inter_symbol *var_s,
	inter_type var_type, inter_pair val, inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_4_data_fields(IBM, VARIABLE_IST,
		 InterSymbolsTable__id_at_bookmark(IBM, var_s),
		 InterTypes__to_TID_at(IBM, var_type),
		 InterValuePairs__to_word1(val),
		 InterValuePairs__to_word2(val),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 45 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
void VariableInstruction__transpose(inter_construct *IC, inter_tree_node *P,
	inter_ti *grid, inter_ti grid_extent, inter_error_message **E) {
	InterValuePairs__set(P, VAL1_PVAL_IFLD,
		InterValuePairs__transpose(InterValuePairs__get(P, VAL1_PVAL_IFLD), grid, grid_extent, E));
}

#line 54 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
void VariableInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__TID_field(owner, P, TYPE_VAR_IFLD);
	if (*E) return;
	inter_type type = InterTypes__from_TID_in_field(P, TYPE_VAR_IFLD);
	*E = VerifyingInter__data_pair_fields(owner, P, VAL1_VAR_IFLD, type);
	if (*E) return;
}

#line 66 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
void VariableInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *type_text = NULL, *name_text = ilp->mr.exp[0];
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, name_text, U"%((%c+)%) (%c+)")) {
		type_text = mr.exp[0]; name_text = mr.exp[1];
	}
	inter_type var_type =
		InterTypes__parse_simple(InterBookmark__scope(IBM), eloc, type_text, E);
	inter_symbol *var_s = NULL;
	if (*E == NULL)
		var_s = TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), name_text, E);
	Regexp__dispose_of(&mr);
	if (*E) return;

	SymbolAnnotation__copy_set_to_symbol(&(ilp->set), var_s);

	inter_pair val = InterValuePairs__undef();
	*E = TextualInter__parse_pair(ilp->line, eloc, IBM, var_type, ilp->mr.exp[1], &val);
	if (*E) return;

	*E = VariableInstruction__new(IBM, var_s, var_type, val,
		(inter_ti) ilp->indent_level, eloc);
}

#line 94 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
void VariableInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *var_s = VariableInstruction__variable(P);
	WRITE("variable ");
	TextualInter__write_optional_type_marker(OUT, P, TYPE_VAR_IFLD);
	WRITE("%S = ", InterSymbol__identifier(var_s));
	TextualInter__write_pair(OUT, P, VariableInstruction__value(P));
}

#line 105 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
inter_symbol *VariableInstruction__variable(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, VARIABLE_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_VAR_IFLD);
}

#line 111 "inter/bytecode-module/Chapter 4/The Variable Construct.w"
inter_pair VariableInstruction__value(inter_tree_node *P) {
	if (P == NULL) return InterValuePairs__undef();
	if (Inode__isnt(P, VARIABLE_IST)) return InterValuePairs__undef();
	return InterValuePairs__get(P, VAL1_VAR_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 5/The Assembly Construct.w"
void AssemblyInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(ASSEMBLY_IST, TL_IS_5355);
	InterInstruction__specify_syntax(IC, TL_IS_5356);
	InterInstruction__data_extent_always(IC, 1);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, AssemblyInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, AssemblyInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, AssemblyInstruction__write);
}

#line 27 "inter/bytecode-module/Chapter 5/The Assembly Construct.w"
inter_error_message *AssemblyInstruction__new(inter_bookmark *IBM, inter_ti which,
	inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_1_data_field(IBM, ASSEMBLY_IST,
		 which,
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 50 "inter/bytecode-module/Chapter 5/The Assembly Construct.w"
void AssemblyInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	inter_ti which = P->W.instruction[WHICH_ASSEMBLY_IFLD];
	if ((which == 0) || (which > ASM_NEG_RFALSE_ASMMARKER)) {
		*E = Inode__error(P, TL_IS_5357, NULL);
		return;
	}
}

#line 62 "inter/bytecode-module/Chapter 5/The Assembly Construct.w"
void AssemblyInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *marker_text = ilp->mr.exp[0];
	inter_ti which = 0;
	     if (Str__eq(marker_text, TL_IS_5358))              which = ASM_ARROW_ASMMARKER;
	else if (Str__eq(marker_text, TL_IS_5359))                 which = ASM_SP_ASMMARKER;
	else if (Str__eq(marker_text, TL_IS_5360))   which = ASM_RTRUE_ASMMARKER;
	else if (Str__eq(marker_text, TL_IS_5361))  which = ASM_RFALSE_ASMMARKER;
	else if (Str__eq(marker_text, TL_IS_5362))       which = ASM_NEG_ASMMARKER;
	else if (Str__eq(marker_text, TL_IS_5363))  which = ASM_NEG_RTRUE_ASMMARKER;
	else if (Str__eq(marker_text, TL_IS_5364)) which = ASM_NEG_RFALSE_ASMMARKER;
	else { *E = InterErrors__plain(TL_IS_5365, eloc); return; }

	*E = AssemblyInstruction__new(IBM, which, (inter_ti) ilp->indent_level, eloc);
}

#line 81 "inter/bytecode-module/Chapter 5/The Assembly Construct.w"
void AssemblyInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_ti which = AssemblyInstruction__which_marker(P);
	switch (which) {
		case ASM_ARROW_ASMMARKER:      WRITE("assembly store_to"); break;
		case ASM_SP_ASMMARKER:         WRITE("assembly stack"); break;
		case ASM_RTRUE_ASMMARKER:      WRITE("assembly return_true_if_true"); break;
		case ASM_RFALSE_ASMMARKER:     WRITE("assembly return_false_if_true"); break;
		case ASM_NEG_ASMMARKER:        WRITE("assembly branch_if_false"); break;
		case ASM_NEG_RTRUE_ASMMARKER:  WRITE("assembly return_true_if_false"); break;
		case ASM_NEG_RFALSE_ASMMARKER: WRITE("assembly return_false_if_false"); break;
	}
}

#line 97 "inter/bytecode-module/Chapter 5/The Assembly Construct.w"
inter_ti AssemblyInstruction__which_marker(inter_tree_node *P) {
	inter_ti which = P->W.instruction[WHICH_ASSEMBLY_IFLD];
	if ((which == 0) || (which > ASM_NEG_RFALSE_ASMMARKER))
		internal_error("bad assembly marker");
	return which;
}

#line 9 "inter/bytecode-module/Chapter 5/The Cast Construct.w"
void CastInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(CAST_IST, TL_IS_5366);
	InterInstruction__specify_syntax(IC, TL_IS_5367);
	InterInstruction__data_extent_always(IC, 2);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	InterInstruction__permit(IC, CAN_HAVE_CHILDREN_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, CastInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, CastInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, CastInstruction__write);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_CHILDREN_MTID, CastInstruction__verify_children);
}

#line 30 "inter/bytecode-module/Chapter 5/The Cast Construct.w"
inter_error_message *CastInstruction__new(inter_bookmark *IBM, inter_type from_type,
	inter_type to_type, inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_2_data_fields(IBM, CAST_IST,
		   InterTypes__to_TID_at(IBM, to_type),
		 InterTypes__to_TID_at(IBM, from_type),
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 45 "inter/bytecode-module/Chapter 5/The Cast Construct.w"
void CastInstruction__verify(inter_construct *IC, inter_tree_node *P, inter_package *owner,
	inter_error_message **E) {
	*E = VerifyingInter__TID_field(owner, P, TO_KIND_CAST_IFLD);
	if (*E) return;
	*E = VerifyingInter__TID_field(owner, P, FROM_KIND_CAST_IFLD);
	if (*E) return;
}

#line 53 "inter/bytecode-module/Chapter 5/The Cast Construct.w"
void CastInstruction__verify_children(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	int arity_as_invoked = 0;
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		arity_as_invoked++;
		if ((C->W.instruction[0] != INV_IST) &&
			(C->W.instruction[0] != VAL_IST) &&
			(C->W.instruction[0] != EVALUATION_IST) &&
			(C->W.instruction[0] != CAST_IST)) {
			*E = Inode__error(P, TL_IS_5368, NULL);
			return;
		}
	}
	if (arity_as_invoked != 1) {
		*E = Inode__error(P, TL_IS_5369, NULL);
		return;
	}
}

#line 75 "inter/bytecode-module/Chapter 5/The Cast Construct.w"
void CastInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *to_text = ilp->mr.exp[0];
	text_stream *from_text = ilp->mr.exp[1];

	inter_symbols_table *T = InterBookmark__scope(IBM);
	inter_type from_type = InterTypes__parse_simple(T, eloc, from_text, E);
	if (*E) return;
	inter_type to_type = InterTypes__parse_simple(T, eloc, to_text, E);
	if (*E) return;

	*E = CastInstruction__new(IBM, from_type, to_type, (inter_ti) ilp->indent_level, eloc);
}

#line 92 "inter/bytecode-module/Chapter 5/The Cast Construct.w"
void CastInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("cast ");
	TextualInter__write_compulsory_type_marker(OUT, P, TO_KIND_CAST_IFLD);
	WRITE(" <- ");
	TextualInter__write_compulsory_type_marker(OUT, P, FROM_KIND_CAST_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 5/The Code Construct.w"
void CodeInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(CODE_IST, TL_IS_5370);
	InterInstruction__specify_syntax(IC, TL_IS_5371);
	InterInstruction__data_extent_always(IC, 0);
	InterInstruction__allow_in_depth_range(IC, 0, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	InterInstruction__permit(IC, CAN_HAVE_CHILDREN_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, CodeInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, CodeInstruction__write);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_CHILDREN_MTID, CodeInstruction__verify_children);
}

#line 26 "inter/bytecode-module/Chapter 5/The Code Construct.w"
inter_error_message *CodeInstruction__new(inter_bookmark *IBM, int level,
	inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_0_data_fields(IBM, CODE_IST,
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 39 "inter/bytecode-module/Chapter 5/The Code Construct.w"
void CodeInstruction__verify_children(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if ((C->W.instruction[0] != INV_IST) &&
			(C->W.instruction[0] != SPLAT_IST) &&
			(C->W.instruction[0] != EVALUATION_IST) &&
			(C->W.instruction[0] != LABEL_IST) &&
			(C->W.instruction[0] != VAL_IST) &&
			(C->W.instruction[0] != COMMENT_IST) &&
			(C->W.instruction[0] != PROVENANCE_IST) &&
			(C->W.instruction[0] != NOP_IST)) {
			*E = Inode__error(C, TL_IS_5372, NULL);
			return;
		}
	}
}

#line 59 "inter/bytecode-module/Chapter 5/The Code Construct.w"
void CodeInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	*E = CodeInstruction__new(IBM, ilp->indent_level, eloc);
}

#line 67 "inter/bytecode-module/Chapter 5/The Code Construct.w"
void CodeInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("code");
}

#line 9 "inter/bytecode-module/Chapter 5/The Evaluation Construct.w"
void EvaluationInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(EVALUATION_IST, TL_IS_5373);
	InterInstruction__specify_syntax(IC, TL_IS_5374);
	InterInstruction__data_extent_always(IC, 0);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	InterInstruction__permit(IC, CAN_HAVE_CHILDREN_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, EvaluationInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, EvaluationInstruction__write);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_CHILDREN_MTID, EvaluationInstruction__verify_children);
}

#line 26 "inter/bytecode-module/Chapter 5/The Evaluation Construct.w"
inter_error_message *EvaluationInstruction__new(inter_bookmark *IBM, int level,
	inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_0_data_fields(IBM, EVALUATION_IST,
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 39 "inter/bytecode-module/Chapter 5/The Evaluation Construct.w"
void EvaluationInstruction__verify_children(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if ((C->W.instruction[0] != INV_IST) &&
			(C->W.instruction[0] != SPLAT_IST) &&
			(C->W.instruction[0] != VAL_IST) &&
			(C->W.instruction[0] != LABEL_IST) &&
			(C->W.instruction[0] != EVALUATION_IST)) {
			*E = Inode__error(C, TL_IS_5375, NULL);
			return;
		}
	}
}

#line 56 "inter/bytecode-module/Chapter 5/The Evaluation Construct.w"
void EvaluationInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	*E = EvaluationInstruction__new(IBM, ilp->indent_level, eloc);
}

#line 64 "inter/bytecode-module/Chapter 5/The Evaluation Construct.w"
void EvaluationInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("evaluation");
}

#line 9 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
void InvInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(INV_IST, TL_IS_5376);
	InterInstruction__specify_syntax(IC, TL_IS_5377);
	InterInstruction__data_extent_always(IC, 2);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	InterInstruction__permit(IC, CAN_HAVE_CHILDREN_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, InvInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, InvInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, InvInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, InvInstruction__write);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_CHILDREN_MTID, InvInstruction__verify_children);
}

#line 39 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
inter_error_message *InvInstruction__new_primitive(inter_bookmark *IBM,
	inter_symbol *prim_s, inter_ti level, inter_error_location *eloc) {
	inter_ti GID = InterSymbolsTable__id_from_symbol(InterBookmark__tree(IBM), NULL, prim_s);
	inter_tree_node *P = Inode__new_with_2_data_fields(IBM, INV_IST,
		 PRIMITIVE_INVMETH,
		 GID,
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 52 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
inter_error_message *InvInstruction__new_function_call(inter_bookmark *IBM,
	inter_symbol *function_s, inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_2_data_fields(IBM, INV_IST,
		 FUNCTION_INVMETH,
		 InterSymbolsTable__id_at_bookmark(IBM, function_s),
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 64 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
inter_error_message *InvInstruction__new_assembly(inter_bookmark *IBM,
	text_stream *opcode_name, inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_2_data_fields(IBM, INV_IST,
		 OPCODE_INVMETH,
		 InterWarehouse__create_text_at(IBM, opcode_name),
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 76 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
void InvInstruction__transpose(inter_construct *IC, inter_tree_node *P, inter_ti *grid,
	inter_ti grid_extent, inter_error_message **E) {
	if (P->W.instruction[METHOD_INV_IFLD] == OPCODE_INVMETH)
		P->W.instruction[INVOKEE_INV_IFLD] = grid[P->W.instruction[INVOKEE_INV_IFLD]];
}

#line 85 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
void InvInstruction__verify(inter_construct *IC, inter_tree_node *P, inter_package *owner,
	inter_error_message **E) {
	switch (P->W.instruction[METHOD_INV_IFLD]) {
		case PRIMITIVE_INVMETH:
			*E = VerifyingInter__GSID_field(P, INVOKEE_INV_IFLD, PRIMITIVE_IST);
			if (*E) return;
			break;
		case OPCODE_INVMETH:
			*E = VerifyingInter__text_field(owner, P, INVOKEE_INV_IFLD);
			if (*E) return;
			break;
		case FUNCTION_INVMETH:
			*E = VerifyingInter__SID_field(owner, P, INVOKEE_INV_IFLD, INVALID_IST);
			if (*E) return;
			break;
		default:
			*E = Inode__error(P, TL_IS_5378, NULL);
			break;
	}
}

#line 122 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
void InvInstruction__verify_children(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	if (P->W.instruction[METHOD_INV_IFLD] == PRIMITIVE_INVMETH) {
		int arity_as_invoked=0;
		LOOP_THROUGH_INTER_CHILDREN(C, P) arity_as_invoked++;
		inter_tree *I = P->tree;
		inter_symbol *prim_s = InvInstruction__primitive(P);
		
{
#line 161 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
	if (PrimitiveInstruction__arity(prim_s) != arity_as_invoked) {
		inter_ti BIP = Primitives__to_BIP(I, prim_s);
		if (Primitives__is_BIP_for_indirect_call_returning_value(BIP)) {
			if (Primitives__arity_too_great_for_indirection(arity_as_invoked-1)) {
				*E = Inode__error(P, TL_IS_5380, NULL);
				return;
			}
			prim_s = Primitives__from_BIP(I,
				Primitives__BIP_for_indirect_call_returning_value(arity_as_invoked - 1));
			InvInstruction__write_primitive(I, P, prim_s);
		} else if (Primitives__is_BIP_for_void_indirect_call(BIP)) {
			prim_s = Primitives__from_BIP(I,
				Primitives__BIP_for_void_indirect_call(arity_as_invoked - 1));
			InvInstruction__write_primitive(I, P, prim_s);
		}
	}

}
#line 129 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
;
		
{
#line 179 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
	if (PrimitiveInstruction__arity(prim_s) != arity_as_invoked) {
		text_stream *err = Str__new();
		WRITE_TO(err, "this inv of %S should have %d argument(s), but has %d",
			(prim_s)?(InterSymbol__identifier(prim_s)):TL_IS_5381,
			PrimitiveInstruction__arity(prim_s), arity_as_invoked);
		*E = Inode__error(P, err, NULL);
		return;
	}

}
#line 130 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
;
	}
	int i=0;
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		i++;
		if (C->W.instruction[0] == SPLAT_IST) continue;
		if ((C->W.instruction[0] != INV_IST) &&
			(C->W.instruction[0] != REF_IST) &&
			(C->W.instruction[0] != LAB_IST) &&
			(C->W.instruction[0] != CODE_IST) &&
			(C->W.instruction[0] != VAL_IST) &&
			(C->W.instruction[0] != EVALUATION_IST) &&
			(C->W.instruction[0] != REFERENCE_IST) &&
			(C->W.instruction[0] != CAST_IST) &&
			(C->W.instruction[0] != COMMENT_IST) &&
			(C->W.instruction[0] != ASSEMBLY_IST)) {
			*E = Inode__error(P, TL_IS_5379, NULL);
			return;
		}
		if (P->W.instruction[METHOD_INV_IFLD] != OPCODE_INVMETH)
			
{
#line 193 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
	inter_ti cat_found = InvInstruction__evaluated_category(C);
	inter_ti cat_needed = VAL_PRIM_CAT;
	if (P->W.instruction[METHOD_INV_IFLD] == PRIMITIVE_INVMETH)
		cat_needed = PrimitiveInstruction__operand_category(
			InvInstruction__primitive(P), i-1);
	if (cat_found != cat_needed) {
		inter_symbol *invokee = NULL;
		if (P->W.instruction[METHOD_INV_IFLD] == PRIMITIVE_INVMETH)
			invokee = InvInstruction__primitive(P);
		if (P->W.instruction[METHOD_INV_IFLD] == FUNCTION_INVMETH)
			invokee = InvInstruction__function(P);
		text_stream *err = Str__new();
		WRITE_TO(err, "operand %d of inv '%S' should be %s, but this is %s",
			i, (invokee)?(InterSymbol__identifier(invokee)):TL_IS_5382,
			PrimitiveInstruction__cat_name(cat_needed),
			PrimitiveInstruction__cat_name(cat_found));
		*E = Inode__error(C, err, NULL);
		return;
	}

}
#line 150 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
;
	}
}

#line 217 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
inter_ti InvInstruction__evaluated_category(inter_tree_node *P) {
	switch (P->W.instruction[0]) {
		case REF_IST:        return REF_PRIM_CAT;
		case REFERENCE_IST:  return REF_PRIM_CAT;
		case VAL_IST:        return VAL_PRIM_CAT;
		case EVALUATION_IST: return VAL_PRIM_CAT;
		case CAST_IST:       return VAL_PRIM_CAT;
		case ASSEMBLY_IST:   return VAL_PRIM_CAT;
		case LAB_IST:        return LAB_PRIM_CAT;
		case CODE_IST:       return CODE_PRIM_CAT;
		case INV_IST:
			if (P->W.instruction[METHOD_INV_IFLD] == PRIMITIVE_INVMETH)
				return PrimitiveInstruction__result_category(
					InvInstruction__primitive(P));
			return VAL_PRIM_CAT;
	}
	return 0;
}

#line 239 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
void InvInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *invoked_text = ilp->mr.exp[0];
	switch (Str__get_first_char(invoked_text)) {
		case '!': 
{
#line 250 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
	inter_tree *I = InterBookmark__tree(IBM);
	inter_symbol *prim_s =
		InterSymbolsTable__symbol_from_name(InterTree__global_scope(I), invoked_text);
	if (prim_s == NULL) {
		prim_s = Primitives__declare_one_named(I,
			&(I->site.strdata.package_types_bookmark), invoked_text);
		if (prim_s == NULL) {
			*E = InterErrors__quoted(TL_IS_5383, invoked_text, eloc);
			return;
		}
	}
	*E = InvInstruction__new_primitive(IBM, prim_s, (inter_ti) ilp->indent_level, eloc);
	return;

}
#line 243 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
;
		case '@': 
{
#line 265 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
	*E = InvInstruction__new_assembly(IBM, invoked_text, (inter_ti) ilp->indent_level, eloc);
	return;

}
#line 244 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
;
		default: 
{
#line 269 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
	inter_symbol *function_s = TextualInter__find_symbol(IBM, eloc, invoked_text, 0, E);
	if (function_s == NULL) {
		*E = InterErrors__quoted(TL_IS_5384, invoked_text, eloc);
	} else {
		*E = InvInstruction__new_function_call(IBM, function_s,
			(inter_ti) ilp->indent_level, eloc);
	}
	return;

}
#line 245 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
;
	}
}

#line 281 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
void InvInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	switch (InvInstruction__method(P)) {
		case PRIMITIVE_INVMETH:
			WRITE("inv %S", InterSymbol__identifier(InvInstruction__primitive(P)));
			break;
		case OPCODE_INVMETH:
			WRITE("inv %S", Inode__ID_to_text(P, P->W.instruction[INVOKEE_INV_IFLD]));
			break;
		case FUNCTION_INVMETH:
			WRITE("inv ");
			TextualInter__write_symbol_from(OUT, P, INVOKEE_INV_IFLD);
			break;
	}
}

#line 299 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
inter_ti InvInstruction__method(inter_tree_node *P) {
	if (Inode__is(P, INV_IST)) return P->W.instruction[METHOD_INV_IFLD];
	return 0;
}

#line 304 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
inter_symbol *InvInstruction__function(inter_tree_node *P) {
	if ((Inode__is(P, INV_IST)) &&
		(InvInstruction__method(P) == FUNCTION_INVMETH))
		return InterSymbolsTable__symbol_from_ID_at_node(P, INVOKEE_INV_IFLD);
	return NULL;
}

#line 311 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
inter_symbol *InvInstruction__primitive(inter_tree_node *P) {
	if ((Inode__is(P, INV_IST)) &&
		(InvInstruction__method(P) == PRIMITIVE_INVMETH))
		return InterSymbolsTable__global_symbol_from_ID_at_node(P, INVOKEE_INV_IFLD);
	return NULL;
}

#line 318 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
text_stream *InvInstruction__opcode(inter_tree_node *P) {
	if ((Inode__is(P, INV_IST)) &&
		(InvInstruction__method(P) == OPCODE_INVMETH))
		return Inode__ID_to_text(P, P->W.instruction[INVOKEE_INV_IFLD]);
	return NULL;
}

#line 329 "inter/bytecode-module/Chapter 5/The Inv Construct.w"
void InvInstruction__write_primitive(inter_tree *I, inter_tree_node *P, inter_symbol *prim) {
	if (Inode__is(P, INV_IST)) {
		P->W.instruction[METHOD_INV_IFLD] = PRIMITIVE_INVMETH;
		P->W.instruction[INVOKEE_INV_IFLD] = InterSymbolsTable__id_from_symbol(I, NULL, prim);
	} else internal_error("wrote primitive to non-invocation");
}

#line 9 "inter/bytecode-module/Chapter 5/The Lab Construct.w"
void LabInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(LAB_IST, TL_IS_5385);
	InterInstruction__specify_syntax(IC, TL_IS_5386);
	InterInstruction__data_extent_always(IC, 1);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, LabInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, LabInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, LabInstruction__write);
}

#line 27 "inter/bytecode-module/Chapter 5/The Lab Construct.w"
inter_error_message *LabInstruction__new(inter_bookmark *IBM, inter_symbol *label,
	inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_1_data_field(IBM, LAB_IST,
		 InterSymbolsTable__id_at_bookmark(IBM, label),
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 43 "inter/bytecode-module/Chapter 5/The Lab Construct.w"
void LabInstruction__verify(inter_construct *IC, inter_tree_node *P, inter_package *owner,
	inter_error_message **E) {
	inter_symbol *label = LabInstruction__label_symbol(P);
	if (InterSymbol__is_label(label) == FALSE) {
		*E = Inode__error(P, TL_IS_5387, NULL);
		return;
	}
}

#line 58 "inter/bytecode-module/Chapter 5/The Lab Construct.w"
void LabInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *label_name = ilp->mr.exp[0];
	inter_symbol *label_s =
		InterSymbolsTable__symbol_from_name(InterBookmark__scope(IBM), label_name);
	if (label_s == NULL) {
		label_s = TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), label_name, E);
		if (*E) return;
		InterSymbol__make_label(label_s);
	}
	if (InterSymbol__is_label(label_s) == FALSE) {
		*E = InterErrors__plain(TL_IS_5388, eloc);
		return;
	}
	*E = LabInstruction__new(IBM, label_s, (inter_ti) ilp->indent_level, eloc);
}

#line 78 "inter/bytecode-module/Chapter 5/The Lab Construct.w"
void LabInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *label_s = LabInstruction__label_symbol(P);
	WRITE("lab %S", InterSymbol__identifier(label_s));
}

#line 86 "inter/bytecode-module/Chapter 5/The Lab Construct.w"
inter_symbol *LabInstruction__label_symbol(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, LAB_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, LABEL_LAB_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 5/The Label Construct.w"
void LabelInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(LABEL_IST, TL_IS_5389);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_LABEL_IFLD, -1);
	InterInstruction__specify_syntax(IC, TL_IS_5390);
	InterInstruction__data_extent_always(IC, 1);
	InterInstruction__allow_in_depth_range(IC, 0, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	InterInstruction__permit(IC, CAN_HAVE_CHILDREN_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, LabelInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, LabelInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, LabelInstruction__write);
}

#line 29 "inter/bytecode-module/Chapter 5/The Label Construct.w"
inter_error_message *LabelInstruction__new(inter_bookmark *IBM, inter_symbol *lab_name,
	inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_1_data_field(IBM, LABEL_IST,
		 InterSymbolsTable__id_at_bookmark(IBM, lab_name),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 43 "inter/bytecode-module/Chapter 5/The Label Construct.w"
void LabelInstruction__verify(inter_construct *IC, inter_tree_node *P, inter_package *owner,
	inter_error_message **E) {
	inter_symbol *lab_name = LabelInstruction__label_symbol(P);
	if (InterSymbol__is_label(lab_name) == FALSE) {
		*E = Inode__error(P, TL_IS_5391,
			(lab_name)?(InterSymbol__identifier(lab_name)):NULL);
		return;
	}
}

#line 58 "inter/bytecode-module/Chapter 5/The Label Construct.w"
void LabelInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *label_name = ilp->mr.exp[0];
	inter_symbol *label_s =
		InterSymbolsTable__symbol_from_name(InterBookmark__scope(IBM), label_name);
	if (label_s == NULL) {
		label_s = TextualInter__new_symbol(eloc, InterBookmark__scope(IBM), label_name, E);
		if (*E) return;
	} else if (InterSymbol__is_defined(label_s)) {
		*E = InterErrors__plain(TL_IS_5392, eloc);
		return;
	}
	InterSymbol__make_label(label_s);
	*E = LabelInstruction__new(IBM, label_s, (inter_ti) ilp->indent_level, eloc);
}

#line 77 "inter/bytecode-module/Chapter 5/The Label Construct.w"
void LabelInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	inter_symbol *label_s = LabelInstruction__label_symbol(P);
	WRITE("%S", InterSymbol__identifier(label_s));
}

#line 85 "inter/bytecode-module/Chapter 5/The Label Construct.w"
inter_symbol *LabelInstruction__label_symbol(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, LABEL_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_LABEL_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 5/The Local Construct.w"
void LocalInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(LOCAL_IST, TL_IS_5393);
	InterInstruction__defines_symbol_in_fields(IC, DEFN_LOCAL_IFLD, TYPE_LOCAL_IFLD);
	InterInstruction__specify_syntax(IC, TL_IS_5394);
	InterInstruction__data_extent_always(IC, 2);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, LocalInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, LocalInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, LocalInstruction__write);
}

#line 28 "inter/bytecode-module/Chapter 5/The Local Construct.w"
inter_error_message *LocalInstruction__new(inter_bookmark *IBM, inter_symbol *variable_s,
	inter_type var_type, inter_ti level, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_2_data_fields(IBM, LOCAL_IST,
		 InterSymbolsTable__id_at_bookmark(IBM, variable_s),
		 InterTypes__to_TID_at(IBM, var_type),
		eloc, level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 43 "inter/bytecode-module/Chapter 5/The Local Construct.w"
void LocalInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__TID_field(owner, P, TYPE_LOCAL_IFLD);
}

#line 51 "inter/bytecode-module/Chapter 5/The Local Construct.w"
void LocalInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *type_text = NULL, *name_text = ilp->mr.exp[0];
	inter_symbol *variable_s = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, name_text, U"%((%c+)%) (%c+)")) {
		type_text = mr.exp[0]; name_text = mr.exp[1];
	}
	inter_symbols_table *T = InterBookmark__scope(IBM);
	inter_type var_type = InterTypes__parse_simple(T, eloc, type_text, E);
	if (*E == NULL) variable_s = TextualInter__new_symbol(eloc, T, name_text, E);
	Regexp__dispose_of(&mr);
	if (*E) return;

	InterSymbol__make_local(variable_s);
	SymbolAnnotation__copy_set_to_symbol(&(ilp->set), variable_s);

	*E = LocalInstruction__new(IBM, variable_s, var_type, (inter_ti) ilp->indent_level, eloc);
}

#line 74 "inter/bytecode-module/Chapter 5/The Local Construct.w"
void LocalInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("local ");
	TextualInter__write_optional_type_marker(OUT, P, TYPE_LOCAL_IFLD);
	inter_symbol *variable_s = LocalInstruction__variable(P);
	WRITE("%S", InterSymbol__identifier(variable_s));
}

#line 84 "inter/bytecode-module/Chapter 5/The Local Construct.w"
inter_symbol *LocalInstruction__variable(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, LOCAL_IST)) return NULL;
	return InterSymbolsTable__symbol_from_ID_at_node(P, DEFN_LOCAL_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 5/The Ref Construct.w"
void RefInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(REF_IST, TL_IS_5395);
	InterInstruction__specify_syntax(IC, TL_IS_5396);
	InterInstruction__data_extent_always(IC, 3);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, RefInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, RefInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, RefInstruction__write);
}

#line 29 "inter/bytecode-module/Chapter 5/The Ref Construct.w"
inter_error_message *RefInstruction__new(inter_bookmark *IBM, inter_type ref_type,
	int level, inter_pair val, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_3_data_fields(IBM, REF_IST,
		 InterTypes__to_TID_at(IBM, ref_type),
		 InterValuePairs__to_word1(val),
		 InterValuePairs__to_word2(val),
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 45 "inter/bytecode-module/Chapter 5/The Ref Construct.w"
void RefInstruction__verify(inter_construct *IC, inter_tree_node *P, inter_package *owner,
	inter_error_message **E) {
	*E = VerifyingInter__TID_field(owner, P, TYPE_REF_IFLD);
	if (*E) return;
	inter_type type = InterTypes__from_TID_in_field(P, TYPE_REF_IFLD);
	*E = VerifyingInter__data_pair_fields(owner, P, VAL1_REF_IFLD, type);
	if (*E) return;
}

#line 57 "inter/bytecode-module/Chapter 5/The Ref Construct.w"
void RefInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *type_text = NULL, *value_text = ilp->mr.exp[0];
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, value_text, U"%((%c+)%) (%c+)")) {
		type_text = mr.exp[0];
		value_text = mr.exp[1];
	}
	inter_pair val = InterValuePairs__undef();
	inter_type ref_type = InterTypes__parse_simple(InterBookmark__scope(IBM), eloc, type_text, E);
	if (*E == NULL)
		*E = TextualInter__parse_pair(ilp->line, eloc, IBM, ref_type, value_text, &val);
	Regexp__dispose_of(&mr);
	if (*E) return;

	*E = RefInstruction__new(IBM, ref_type, ilp->indent_level, val, eloc);
}

#line 78 "inter/bytecode-module/Chapter 5/The Ref Construct.w"
void RefInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("ref ");
	TextualInter__write_optional_type_marker(OUT, P, TYPE_REF_IFLD);
	TextualInter__write_pair(OUT, P, RefInstruction__value(P));
}

#line 87 "inter/bytecode-module/Chapter 5/The Ref Construct.w"
inter_pair RefInstruction__value(inter_tree_node *P) {
	if (P == NULL) return InterValuePairs__undef();
	if (Inode__isnt(P, REF_IST)) return InterValuePairs__undef();
	return InterValuePairs__get(P, VAL1_REF_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 5/The Reference Construct.w"
void ReferenceInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(REFERENCE_IST, TL_IS_5397);
	InterInstruction__specify_syntax(IC, TL_IS_5398);
	InterInstruction__data_extent_always(IC, 0);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	InterInstruction__permit(IC, CAN_HAVE_CHILDREN_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, ReferenceInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, ReferenceInstruction__write);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_CHILDREN_MTID, ReferenceInstruction__verify_children);
}

#line 26 "inter/bytecode-module/Chapter 5/The Reference Construct.w"
inter_error_message *ReferenceInstruction__new(inter_bookmark *IBM, int level,
	inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_0_data_fields(IBM, REFERENCE_IST,
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 39 "inter/bytecode-module/Chapter 5/The Reference Construct.w"
void ReferenceInstruction__verify_children(inter_construct *IC, inter_tree_node *P,
	inter_error_message **E) {
	LOOP_THROUGH_INTER_CHILDREN(C, P) {
		if ((C->W.instruction[0] != INV_IST) &&
			(C->W.instruction[0] != REF_IST) &&
			(C->W.instruction[0] != SPLAT_IST) &&
			(C->W.instruction[0] != VAL_IST) &&
			(C->W.instruction[0] != LABEL_IST)) {
			*E = Inode__error(C, TL_IS_5399, NULL);
			return;
		}
	}
}

#line 56 "inter/bytecode-module/Chapter 5/The Reference Construct.w"
void ReferenceInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	*E = ReferenceInstruction__new(IBM, ilp->indent_level, eloc);
}

#line 64 "inter/bytecode-module/Chapter 5/The Reference Construct.w"
void ReferenceInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("reference");
}

#line 81 "inter/bytecode-module/Chapter 5/The Reference Construct.w"
int ReferenceInstruction__node_is_ref_to(inter_tree *I, inter_tree_node *P,
	inter_ti seek_bip) {
	int reffed = FALSE;
	while (Inode__is(P, REFERENCE_IST)) {
		P = InterTree__first_child(P);
		reffed = TRUE;
	}
	if (Inode__is(P, INV_IST)) {
		if (InvInstruction__method(P) == PRIMITIVE_INVMETH) {
			inter_symbol *prim = InvInstruction__primitive(P);
			inter_ti bip = Primitives__to_BIP(I, prim);
			if ((bip == seek_bip) && (reffed)) return TRUE;
		}
	}
	return FALSE;
}

#line 9 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
void SplatInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(SPLAT_IST, TL_IS_5400);
	InterInstruction__specify_syntax(IC, TL_IS_5401);
	InterInstruction__data_extent_always(IC, 6);
	InterInstruction__allow_in_depth_range(IC, 0, INFINITELY_DEEP);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, SplatInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, SplatInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, SplatInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, SplatInstruction__write);
}

#line 35 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
inter_error_message *SplatInstruction__new(inter_bookmark *IBM, text_stream *splatter,
	inter_ti plm, text_stream *annotation, text_stream *namespace,
	filename *file, inter_ti line_number, inter_ti level, inter_error_location *eloc) {
	TEMPORARY_TEXT(file_as_text)
	if (file) WRITE_TO(file_as_text, "%f", file);
	inter_tree_node *P = Inode__new_with_6_data_fields(IBM, SPLAT_IST,
		       InterWarehouse__create_text_at(IBM, splatter),
		          plm,
		
			(Str__len(annotation) > 0)?(InterWarehouse__create_text_at(IBM, annotation)):0,
		
			(Str__len(namespace) > 0)?(InterWarehouse__create_text_at(IBM, namespace)):0,
		
			(Str__len(file_as_text) > 0)?(InterWarehouse__create_text_at(IBM, file_as_text)):0,
		 line_number,
		eloc, level);
	DISCARD_TEXT(file_as_text)
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 58 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
void SplatInstruction__transpose(inter_construct *IC, inter_tree_node *P, inter_ti *grid,
	inter_ti grid_extent, inter_error_message **E) {
	P->W.instruction[MATTER_SPLAT_IFLD] = grid[P->W.instruction[MATTER_SPLAT_IFLD]];
}

#line 66 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
void SplatInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__text_field(owner, P, MATTER_SPLAT_IFLD);
	if (*E) return;
	if (SplatInstruction__plm_valid(P->W.instruction[PLM_SPLAT_IFLD]) == FALSE) {
		*E = Inode__error(P, TL_IS_5402, NULL);
		return;
	}
	if (P->W.instruction[I6ANNOTATION_SPLAT_IFLD]) {
		*E = VerifyingInter__text_field(owner, P, I6ANNOTATION_SPLAT_IFLD);
		if (*E) return;
	}
}

#line 83 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
void SplatInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *plm_text = ilp->mr.exp[0];
	text_stream *annot_text = ilp->mr.exp[1];
	text_stream *namespace_text = ilp->mr.exp[2];
	text_stream *splatter_text = ilp->mr.exp[3];

	inter_ti plm = SplatInstruction__parse_plm(plm_text);
	if (SplatInstruction__plm_valid(plm) == FALSE) {
		*E = InterErrors__plain(TL_IS_5403, eloc);
		return;
	}
	TEMPORARY_TEXT(raw)
	TEMPORARY_TEXT(raw_annot)
	TEMPORARY_TEXT(raw_ns)
	*E = TextualInter__parse_literal_text(raw, splatter_text, 0, Str__len(splatter_text), eloc);
	if (*E == NULL) {
		*E = TextualInter__parse_literal_text(raw_annot, annot_text, 0, Str__len(annot_text), eloc);
		if (*E == NULL) {
			*E = TextualInter__parse_literal_text(raw_ns, namespace_text, 0, Str__len(annot_text), eloc);
			if (*E == NULL) {
				filename *F = NULL;
				inter_ti lc = 0;
				if (eloc) {
					F = eloc->error_tfp->text_file_filename;
					lc = (inter_ti) eloc->error_tfp->line_count;
				}
				*E = SplatInstruction__new(IBM, raw, plm, raw_annot, raw_ns, F, lc,
					(inter_ti) ilp->indent_level, eloc);
			}
		}
	}
	DISCARD_TEXT(raw)
	DISCARD_TEXT(raw_annot)
	DISCARD_TEXT(raw_ns)
}

#line 123 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
void SplatInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("splat ");
	SplatInstruction__write_plm(OUT, SplatInstruction__plm(P));
	TextualInter__write_text(OUT, SplatInstruction__I6_annotation(P));
	WRITE(" ");
	TextualInter__write_text(OUT, SplatInstruction__namespace(P));
	WRITE(" ");
	TextualInter__write_text(OUT, SplatInstruction__splatter(P));
}

#line 136 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
inter_ti SplatInstruction__plm(inter_tree_node *P) {
	if (P == NULL) return 0;
	if (Inode__isnt(P, SPLAT_IST)) return 0;
	return P->W.instruction[PLM_SPLAT_IFLD];
}

#line 142 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
text_stream *SplatInstruction__splatter(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, SPLAT_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[MATTER_SPLAT_IFLD]);
}

#line 148 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
text_stream *SplatInstruction__I6_annotation(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, SPLAT_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[I6ANNOTATION_SPLAT_IFLD]);
}

#line 154 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
text_stream *SplatInstruction__namespace(inter_tree_node *P) {
	if (P == NULL) return NULL;
	if (Inode__isnt(P, SPLAT_IST)) return NULL;
	return Inode__ID_to_text(P, P->W.instruction[NAMESPACE_SPLAT_IFLD]);
}

#line 160 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
text_provenance SplatInstruction__provenance(inter_tree_node *P) {
	if (P == NULL) return Provenance__nowhere();
	if (Inode__isnt(P, SPLAT_IST)) return Provenance__nowhere();
	return Provenance__at_file_and_line(
		Inode__ID_to_text(P, P->W.instruction[PROVENANCEFILE_SPLAT_IFLD]),
		(int) P->W.instruction[PROVENANCELINE_SPLAT_IFLD]);
}

#line 199 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
int SplatInstruction__plm_valid(inter_ti plm) {
	if ((plm == 0) || (plm > WHITESPACE_PLM)) return FALSE;
	return TRUE;
}

#line 209 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
inter_ti SplatInstruction__parse_plm(text_stream *S) {
	if (Str__len(S) == 0)          return MYSTERY_PLM;
	if (Str__eq(S, TL_IS_5404))      return ARRAY_PLM;
	if (Str__eq(S, TL_IS_5405))  return ATTRIBUTE_PLM;
	if (Str__eq(S, TL_IS_5406))   return CONSTANT_PLM;
	if (Str__eq(S, TL_IS_5407))    return DEFAULT_PLM;
	if (Str__eq(S, TL_IS_5408))      return ENDIF_PLM;
	if (Str__eq(S, TL_IS_5409)) return FAKEACTION_PLM;
	if (Str__eq(S, TL_IS_5410))     return GLOBAL_PLM;
	if (Str__eq(S, TL_IS_5411))      return IFDEF_PLM;
	if (Str__eq(S, TL_IS_5412))     return IFNDEF_PLM;
	if (Str__eq(S, TL_IS_5413))      return IFNOT_PLM;
	if (Str__eq(S, TL_IS_5414))     return IFTRUE_PLM;
	if (Str__eq(S, TL_IS_5415))     return OBJECT_PLM;
	if (Str__eq(S, TL_IS_5416))   return PROPERTY_PLM;
	if (Str__eq(S, TL_IS_5417))    return ROUTINE_PLM;
	if (Str__eq(S, TL_IS_5418))       return STUB_PLM;
	if (Str__eq(S, TL_IS_5419))       return VERB_PLM;
	if (Str__eq(S, TL_IS_5420)) return WHITESPACE_PLM;
	return 0;
}

#line 231 "inter/bytecode-module/Chapter 5/The Splat Construct.w"
void SplatInstruction__write_plm(OUTPUT_STREAM, inter_ti plm) {
	switch (plm) {
		case ARRAY_PLM:      WRITE("ARRAY "); break;
		case ATTRIBUTE_PLM:  WRITE("ATTRIBUTE "); break;
		case CONSTANT_PLM:   WRITE("CONSTANT "); break;
		case DEFAULT_PLM:    WRITE("DEFAULT "); break;
		case ENDIF_PLM:      WRITE("ENDIF "); break;
		case FAKEACTION_PLM: WRITE("FAKEACTION "); break;
		case GLOBAL_PLM:     WRITE("GLOBAL "); break;
		case IFDEF_PLM:      WRITE("IFDEF "); break;
		case IFNDEF_PLM:     WRITE("IFNDEF "); break;
		case IFNOT_PLM:      WRITE("IFNOT "); break;
		case IFTRUE_PLM:     WRITE("IFTRUE "); break;
		case OBJECT_PLM:     WRITE("OBJECT "); break;
		case PROPERTY_PLM:   WRITE("PROPERTY "); break;
		case ROUTINE_PLM:    WRITE("ROUTINE "); break;
		case STUB_PLM:       WRITE("STUB "); break;
		case VERB_PLM:       WRITE("VERB "); break;
		case WHITESPACE_PLM: WRITE("WHITESPACE "); break;
	}
}

#line 9 "inter/bytecode-module/Chapter 5/The Val Construct.w"
void ValInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(VAL_IST, TL_IS_5421);
	InterInstruction__specify_syntax(IC, TL_IS_5422);
	InterInstruction__data_extent_always(IC, 3);
	InterInstruction__allow_in_depth_range(IC, 1, INFINITELY_DEEP);
	InterInstruction__permit(IC, INSIDE_CODE_PACKAGE_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, ValInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_TRANSPOSE_MTID, ValInstruction__transpose);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, ValInstruction__verify);
	METHOD_ADD(IC, CONSTRUCT_WRITE_MTID, ValInstruction__write);
}

#line 30 "inter/bytecode-module/Chapter 5/The Val Construct.w"
inter_error_message *ValInstruction__new(inter_bookmark *IBM, inter_type val_type,
	int level, inter_pair val, inter_error_location *eloc) {
	inter_tree_node *P = Inode__new_with_3_data_fields(IBM, VAL_IST,
		 InterTypes__to_TID_at(IBM, val_type),
		 InterValuePairs__to_word1(val),
		 InterValuePairs__to_word2(val),
		eloc, (inter_ti) level);
	inter_error_message *E = VerifyingInter__instruction(InterBookmark__package(IBM), P);
	if (E) return E;
	NodePlacement__move_to_moving_bookmark(P, IBM);
	return NULL;
}

#line 43 "inter/bytecode-module/Chapter 5/The Val Construct.w"
void ValInstruction__transpose(inter_construct *IC, inter_tree_node *P, inter_ti *grid,
	inter_ti grid_extent, inter_error_message **E) {
	InterValuePairs__set(P, VAL1_VAL_IFLD,
		InterValuePairs__transpose(InterValuePairs__get(P, VAL1_VAL_IFLD),
			grid, grid_extent, E));
}

#line 53 "inter/bytecode-module/Chapter 5/The Val Construct.w"
void ValInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = VerifyingInter__TID_field(owner, P, TYPE_VAL_IFLD);
	if (*E) return;
	inter_type type = InterTypes__from_TID_in_field(P, TYPE_VAL_IFLD);
	*E = VerifyingInter__data_pair_fields(owner, P, VAL1_VAL_IFLD, type);
	if (*E) return;
}

#line 66 "inter/bytecode-module/Chapter 5/The Val Construct.w"
void ValInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *type_text = NULL, *value_text = ilp->mr.exp[0];
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, value_text, U"%((%c+)%) (%c+)")) {
		type_text = mr.exp[0];
		value_text = mr.exp[1];
	}
	inter_pair val = InterValuePairs__undef();
	inter_type val_type =
		InterTypes__parse_simple(InterBookmark__scope(IBM), eloc, type_text, E);
	if (*E == NULL) {
		inter_symbol *typename_as_value =
			TextualInter__find_symbol(IBM, eloc, value_text, TYPENAME_IST, E);
		if (typename_as_value) {
			*E = NULL;
			val = InterValuePairs__symbolic(IBM, typename_as_value);
		} else {
			*E = TextualInter__parse_pair(ilp->line, eloc, IBM, val_type, value_text, &val);
		}
	}
	Regexp__dispose_of(&mr);
	if (*E) return;

	*E = ValInstruction__new(IBM, val_type, ilp->indent_level, val, eloc);
}

#line 96 "inter/bytecode-module/Chapter 5/The Val Construct.w"
void ValInstruction__write(inter_construct *IC, OUTPUT_STREAM, inter_tree_node *P) {
	WRITE("val ");
	TextualInter__write_optional_type_marker(OUT, P, TYPE_VAL_IFLD);
	TextualInter__write_pair(OUT, P, ValInstruction__value(P));
}

#line 105 "inter/bytecode-module/Chapter 5/The Val Construct.w"
inter_pair ValInstruction__value(inter_tree_node *P) {
	if (P == NULL) return InterValuePairs__undef();
	if (Inode__isnt(P, VAL_IST)) return InterValuePairs__undef();
	return InterValuePairs__get(P, VAL1_VAL_IFLD);
}

#line 9 "inter/bytecode-module/Chapter 6/The Plug Construct.w"
void PlugInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(PLUG_IST, TL_IS_5423);
	InterInstruction__specify_syntax(IC, TL_IS_5424);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, PlugInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, PlugInstruction__verify);
	InterInstruction__allow_in_depth_range(IC, 0, 1);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
}

#line 18 "inter/bytecode-module/Chapter 6/The Plug Construct.w"
void PlugInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = Inode__error(P, TL_IS_5425, NULL);
}

#line 32 "inter/bytecode-module/Chapter 6/The Plug Construct.w"
void PlugInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	text_stream *symbol_text = ilp->mr.exp[0];
	text_stream *equate_text = ilp->mr.exp[1];

	inter_tree *I = InterBookmark__tree(IBM);
	inter_symbols_table *T = InterBookmark__scope(IBM);
	inter_symbol *plug_s = TextualInter__new_symbol(eloc, T, symbol_text, E);
	if (*E) return;
	InterSymbol__make_plug(plug_s);

	text_stream *equate_name = NULL;
	int to_name = FALSE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, equate_text, U"~~> \"(%C+)\"")) {
		equate_name = mr.exp[0];
		to_name = TRUE;
	} else if (Regexp__match(&mr, equate_text, U"~~> (%C+)")) {
		equate_name = mr.exp[0];
	} else {
		Regexp__dispose_of(&mr);
		*E = InterErrors__plain(TL_IS_5426, eloc); return;
	}

	if (to_name) {
		Wiring__make_plug_wanting_identifier(plug_s, equate_name);
	} else {
		inter_symbol *eq_s = InterSymbolsTable__URL_to_symbol(I, equate_name);
		if (eq_s == NULL) Wiring__wire_to_name(plug_s, equate_name);
		else Wiring__make_socket_to(plug_s, eq_s);
	}
	Regexp__dispose_of(&mr);
}

#line 70 "inter/bytecode-module/Chapter 6/The Plug Construct.w"
void PlugInstruction__write_declaration(OUTPUT_STREAM, inter_symbol *S, int N) {
	for (int L=0; L<N; L++) WRITE("\t");
	switch (InterSymbol__get_type(S)) {
		case PLUG_ISYMT:   WRITE("plug"); break;
		case SOCKET_ISYMT: WRITE("socket"); break;
		default: internal_error("not a connector"); break;
	}
	WRITE(" %S", InterSymbol__identifier(S));
	if (Wiring__is_wired_to_name(S)) {
		WRITE(" ~~> \"%S\"", Wiring__wired_to_name(S));
	} else if (Wiring__is_wired(S)) {
		WRITE(" ~~> ");
		InterSymbolsTable__write_symbol_URL(OUT, Wiring__wired_to(S));
	} else {
		WRITE(" ?");
	}
}

#line 9 "inter/bytecode-module/Chapter 6/The Socket Construct.w"
void SocketInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(SOCKET_IST, TL_IS_5427);
	InterInstruction__specify_syntax(IC, TL_IS_5428);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, SocketInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, SocketInstruction__verify);
	InterInstruction__allow_in_depth_range(IC, 0, 1);
	InterInstruction__permit(IC, INSIDE_PLAIN_PACKAGE_ICUP);
}

#line 18 "inter/bytecode-module/Chapter 6/The Socket Construct.w"
void SocketInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = Inode__error(P, TL_IS_5429, NULL);
}

#line 31 "inter/bytecode-module/Chapter 6/The Socket Construct.w"
void SocketInstruction__read(inter_construct *IC, inter_bookmark *IBM, inter_line_parse *ilp,
	inter_error_location *eloc, inter_error_message **E) {
	text_stream *symbol_text = ilp->mr.exp[0];
	text_stream *equate_text = ilp->mr.exp[1];

	inter_tree *I = InterBookmark__tree(IBM);
	inter_symbols_table *T = InterBookmark__scope(IBM);
	inter_symbol *socket_s = TextualInter__new_symbol(eloc, T, symbol_text, E);
	if (*E) return;

	text_stream *equate_name = NULL;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, equate_text, U"~~> \"(%C+)\"")) {
		*E = InterErrors__plain(TL_IS_5430, eloc);
		return;
	} else if (Regexp__match(&mr, equate_text, U"~~> (%C+)")) {
		equate_name = mr.exp[0];
	} else {
		Regexp__dispose_of(&mr);
		*E = InterErrors__plain(TL_IS_5431, eloc); return;
	}

	inter_symbol *eq = InterSymbolsTable__URL_to_symbol(I, equate_name);
	if (eq == NULL) {
		InterSymbol__make_socket(socket_s);
		Wiring__wire_to_name(socket_s, equate_name);
	} else {
		Wiring__make_socket_to(socket_s, eq);
	}
	Regexp__dispose_of(&mr);
}

#line 9 "inter/bytecode-module/Chapter 6/The Version Construct.w"
void VersionInstruction__define_construct(void) {
	inter_construct *IC = InterInstruction__create_construct(VERSION_IST, TL_IS_5432);
	InterInstruction__specify_syntax(IC, TL_IS_5433);
	InterInstruction__permit(IC, OUTSIDE_OF_PACKAGES_ICUP);
	METHOD_ADD(IC, CONSTRUCT_READ_MTID, VersionInstruction__read);
	METHOD_ADD(IC, CONSTRUCT_VERIFY_MTID, VersionInstruction__verify);
}

#line 17 "inter/bytecode-module/Chapter 6/The Version Construct.w"
void VersionInstruction__verify(inter_construct *IC, inter_tree_node *P,
	inter_package *owner, inter_error_message **E) {
	*E = Inode__error(P, TL_IS_5434, NULL);
}

#line 27 "inter/bytecode-module/Chapter 6/The Version Construct.w"
void VersionInstruction__read(inter_construct *IC, inter_bookmark *IBM,
	inter_line_parse *ilp, inter_error_location *eloc, inter_error_message **E) {
	semantic_version_number file_version = VersionNumbers__from_text(ilp->mr.exp[0]);
	if (InterVersion__check_readable(file_version) == FALSE) {
		semantic_version_number current_version = InterVersion__current();
		text_stream *erm = Str__new();
		WRITE_TO(erm,
			"file holds Inter written for specification v%v, but I expect v%v",
			&file_version, &current_version);
		*E = InterErrors__plain(erm, eloc);
	}
}
