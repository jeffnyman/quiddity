/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#line 14 "services/arch-module/Chapter 1/Arch Module.w"
void ArchModule__start(void) {
	Architectures__create();
	TargetVMs__create();
}

#line 19 "services/arch-module/Chapter 1/Arch Module.w"
void ArchModule__end(void) {
}

#line 23 "services/arch-module/Chapter 2/Architectures.w"
inter_architecture *Architectures__new(text_stream *code, int s, int d) {
	inter_architecture *A = CREATE(inter_architecture);
	A->shorthand = Str__duplicate(code);
	A->sixteen_bit = s;
	A->debug_enabled = d;
	return A;
}

#line 36 "services/arch-module/Chapter 2/Architectures.w"
void Architectures__create(void) {
	Architectures__new(TL_IS_4842, TRUE, FALSE);
	Architectures__new(TL_IS_4843, TRUE, TRUE);
	Architectures__new(TL_IS_4844, FALSE, FALSE);
	Architectures__new(TL_IS_4845, FALSE, TRUE);
}

#line 47 "services/arch-module/Chapter 2/Architectures.w"
filename *Architectures__canonical_binary(pathname *P, inter_architecture *A) {
	if (A == NULL) internal_error("no arch");
	TEMPORARY_TEXT(leafname)
	WRITE_TO(leafname, "arch-%S.interb", A->shorthand);
	filename *F = Filenames__in(P, leafname);
	DISCARD_TEXT(leafname)
	return F;
}

#line 56 "services/arch-module/Chapter 2/Architectures.w"
filename *Architectures__canonical_textual(pathname *P, inter_architecture *A) {
	if (A == NULL) internal_error("no arch");
	TEMPORARY_TEXT(leafname)
	WRITE_TO(leafname, "arch-%S.intert", A->shorthand);
	filename *F = Filenames__in(P, leafname);
	DISCARD_TEXT(leafname)
	return F;
}

#line 69 "services/arch-module/Chapter 2/Architectures.w"
text_stream *Architectures__to_codename(inter_architecture *A) {
	if (A == NULL) return NULL;
	return A->shorthand;
}

#line 74 "services/arch-module/Chapter 2/Architectures.w"
inter_architecture *Architectures__from_codename(text_stream *name) {
	inter_architecture *A;
	LOOP_OVER(A, inter_architecture)
		if (Str__eq_insensitive(A->shorthand, name))
			return A;
	return NULL;
}

#line 82 "services/arch-module/Chapter 2/Architectures.w"
inter_architecture *Architectures__from_codename_with_hint(text_stream *name, int debug) {
	inter_architecture *A = Architectures__from_codename(name);
	if ((A) && (debug)) {
		inter_architecture *B;
		LOOP_OVER(B, inter_architecture)
			if ((B->sixteen_bit == A->sixteen_bit) && (B->debug_enabled) && (debug == TRUE))
				return B;
	}
	return A;
}

#line 97 "services/arch-module/Chapter 2/Architectures.w"
int Architectures__is_16_bit(inter_architecture *A) {
	if (A == NULL) internal_error("no arch");
	return A->sixteen_bit;
}
int Architectures__debug_enabled(inter_architecture *A) {
	if (A == NULL) internal_error("no arch");
	return A->debug_enabled;
}

#line 15 "services/arch-module/Chapter 2/Target Virtual Machines.w"
void TargetVMs__create(void) {
	
	TargetVMs__new(Architectures__from_codename(TL_IS_4846), TL_IS_4847,
		VersionNumbers__from_text(TL_IS_4848), TL_IS_4849, TL_IS_4850, TL_IS_4851, TL_IS_4852, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4853), TL_IS_4854,
		VersionNumbers__from_text(TL_IS_4855), TL_IS_4856, TL_IS_4857, TL_IS_4858, TL_IS_4859, NULL);

	TargetVMs__new(Architectures__from_codename(TL_IS_4860), TL_IS_4861,
		VersionNumbers__from_text(TL_IS_4862), TL_IS_4863, TL_IS_4864, TL_IS_4865, TL_IS_4866, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4867), TL_IS_4868,
		VersionNumbers__from_text(TL_IS_4869), TL_IS_4870, TL_IS_4871, TL_IS_4872, TL_IS_4873, NULL);

	
	TargetVMs__new(Architectures__from_codename(TL_IS_4874), TL_IS_4875,
		VersionNumbers__from_text(TL_IS_4876), TL_IS_4877, TL_IS_4878, TL_IS_4879, TL_IS_4880, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4881), TL_IS_4882,
		VersionNumbers__from_text(TL_IS_4883), TL_IS_4884, TL_IS_4885, TL_IS_4886, TL_IS_4887, NULL);

	
	TargetVMs__new(Architectures__from_codename(TL_IS_4888), TL_IS_4889,
		VersionNumbers__from_text(TL_IS_4890), TL_IS_4891, TL_IS_4892, TL_IS_4893, TL_IS_4894, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4895), TL_IS_4896,
		VersionNumbers__from_text(TL_IS_4897), TL_IS_4898, TL_IS_4899, TL_IS_4900, TL_IS_4901, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4902), TL_IS_4903,
		VersionNumbers__from_text(TL_IS_4904), TL_IS_4905, TL_IS_4906, TL_IS_4907, TL_IS_4908, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4909), TL_IS_4910,
		VersionNumbers__from_text(TL_IS_4911), TL_IS_4912, TL_IS_4913, TL_IS_4914, TL_IS_4915, NULL);

	TargetVMs__new(Architectures__from_codename(TL_IS_4916), TL_IS_4917,
		VersionNumbers__from_text(TL_IS_4918), TL_IS_4919, TL_IS_4920, TL_IS_4921, TL_IS_4922, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4923), TL_IS_4924,
		VersionNumbers__from_text(TL_IS_4925), TL_IS_4926, TL_IS_4927, TL_IS_4928, TL_IS_4929, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4930), TL_IS_4931,
		VersionNumbers__from_text(TL_IS_4932), TL_IS_4933, TL_IS_4934, TL_IS_4935, TL_IS_4936, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4937), TL_IS_4938,
		VersionNumbers__from_text(TL_IS_4939), TL_IS_4940, TL_IS_4941, TL_IS_4942, TL_IS_4943, NULL);

	
	TargetVMs__new(Architectures__from_codename(TL_IS_4944), TL_IS_4945,
		VersionNumbers__from_text(TL_IS_4946), TL_IS_4947, TL_IS_4948, TL_IS_4949, TL_IS_4950, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4951), TL_IS_4952,
		VersionNumbers__from_text(TL_IS_4953), TL_IS_4954, TL_IS_4955, TL_IS_4956, TL_IS_4957, NULL);

	
	TargetVMs__new(Architectures__from_codename(TL_IS_4958), TL_IS_4959,
		VersionNumbers__from_text(TL_IS_4960), TL_IS_4961, TL_IS_4962, TL_IS_4963, TL_IS_4964, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4965), TL_IS_4966,
		VersionNumbers__from_text(TL_IS_4967), TL_IS_4968, TL_IS_4969, TL_IS_4970, TL_IS_4971, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4972), TL_IS_4973,
		VersionNumbers__from_text(TL_IS_4974), TL_IS_4975, TL_IS_4976, TL_IS_4977, TL_IS_4978, NULL);
	TargetVMs__new(Architectures__from_codename(TL_IS_4979), TL_IS_4980,
		VersionNumbers__from_text(TL_IS_4981), TL_IS_4982, TL_IS_4983, TL_IS_4984, TL_IS_4985, NULL);
}

#line 93 "services/arch-module/Chapter 2/Target Virtual Machines.w"
target_vm *TargetVMs__new(inter_architecture *arch, text_stream *format,
	semantic_version_number V, text_stream *trans, text_stream *unblorbed,
	text_stream *blorbed, text_stream *interpreter, linked_list *opts) {
	target_vm *VM = CREATE(target_vm);
	VM->version = V;
	VM->transpiled_extension = Str__duplicate(trans);
	VM->VM_unblorbed_extension = Str__duplicate(unblorbed);
	VM->VM_blorbed_extension = Str__duplicate(blorbed);
	VM->default_browser_interpreter = Str__duplicate(interpreter);
	VM->architecture = arch;
	if (VM->architecture == NULL) internal_error("no such architecture");
	if (Architectures__is_16_bit(VM->architecture)) {
		VM->supports_floating_point = FALSE;
		VM->max_locals = 15;
		VM->VM_image = TL_IS_4986;
	} else {
		VM->supports_floating_point = TRUE;
		VM->max_locals = 256;
		VM->VM_image = TL_IS_4987;
	}
	VM->iFiction_format_name = Str__new();
	if (Str__eq(format, TL_IS_4988)) {
		if (Architectures__is_16_bit(VM->architecture)) {
			VM->iFiction_format_name = TL_IS_4989;
		} else {
			VM->iFiction_format_name = TL_IS_4990;
		}
	} else {
		WRITE_TO(VM->iFiction_format_name, "Inform+%S", format);
	}
	VM->transpiler_family = Str__duplicate(format);
	VM->format_options = NEW_LINKED_LIST(text_stream);
	VM->full_format = Str__new();
	WRITE_TO(VM->full_format, "%S/%S/v%v",
		VM->transpiler_family, Architectures__to_codename(VM->architecture), &V);
	if (opts) {
		text_stream *opt;
		LOOP_OVER_LINKED_LIST(opt, text_stream, opts) {
			WRITE_TO(VM->full_format, "/%S", opt);
			ADD_TO_LINKED_LIST(opt, text_stream, VM->format_options);
		}
	}
	return VM;
}

#line 147 "services/arch-module/Chapter 2/Target Virtual Machines.w"
target_vm *TargetVMs__new_variant(target_vm *existing, linked_list *opts) {
	return TargetVMs__new(existing->architecture, existing->transpiler_family,
		existing->version, existing->transpiled_extension, existing->VM_unblorbed_extension,
		existing->VM_blorbed_extension, existing->default_browser_interpreter, opts);
}

#line 157 "services/arch-module/Chapter 2/Target Virtual Machines.w"
void TargetVMs__write(OUTPUT_STREAM, target_vm *VM) {
	if (VM == NULL) WRITE("none");
	else WRITE("%S", VM->full_format);
}

#line 162 "services/arch-module/Chapter 2/Target Virtual Machines.w"
text_stream *TargetVMs__get_full_format_text(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->full_format;
}

#line 178 "services/arch-module/Chapter 2/Target Virtual Machines.w"
target_vm *TargetVMs__find(text_stream *format) {
	return TargetVMs__find_with_hint(format, NOT_APPLICABLE); 
}

#line 182 "services/arch-module/Chapter 2/Target Virtual Machines.w"
target_vm *TargetVMs__find_with_hint(text_stream *format, int debug) {
	if (Str__len(format) == 0) format = TL_IS_4991;
	text_stream *wanted_language = NULL;
	inter_architecture *wanted_arch = NULL;
	semantic_version_number wanted_version = VersionNumbers__null();
	linked_list *wanted_opts = NEW_LINKED_LIST(text_stream);
	
{
#line 199 "services/arch-module/Chapter 2/Target Virtual Machines.w"
	TEMPORARY_TEXT(criterion)
	LOOP_THROUGH_TEXT(pos, format) {
		if (Str__get(pos) == '/') {
			if (Str__len(criterion) > 0) 
{
#line 218 "services/arch-module/Chapter 2/Target Virtual Machines.w"
	if (wanted_language == NULL) wanted_language = Str__duplicate(criterion);
	else {
		inter_architecture *arch = Architectures__from_codename_with_hint(criterion, debug);
		if (arch) wanted_arch = arch;
		else {
			if (((Str__get_at(criterion, 0) == 'v') || (Str__get_at(criterion, 0) == 'V')) &&
				(Characters__isdigit(Str__get_at(criterion, 1)))) {
				Str__delete_first_character(criterion);
				wanted_version = VersionNumbers__from_text(criterion);
			} else {
				ADD_TO_LINKED_LIST(Str__duplicate(criterion), text_stream, wanted_opts);
			}
		}
	}

}
#line 202 "services/arch-module/Chapter 2/Target Virtual Machines.w"
;
			Str__clear(criterion);
		} else {
			PUT_TO(criterion, Str__get(pos));
		}
	}
	if (Str__len(criterion) > 0) 
{
#line 218 "services/arch-module/Chapter 2/Target Virtual Machines.w"
	if (wanted_language == NULL) wanted_language = Str__duplicate(criterion);
	else {
		inter_architecture *arch = Architectures__from_codename_with_hint(criterion, debug);
		if (arch) wanted_arch = arch;
		else {
			if (((Str__get_at(criterion, 0) == 'v') || (Str__get_at(criterion, 0) == 'V')) &&
				(Characters__isdigit(Str__get_at(criterion, 1)))) {
				Str__delete_first_character(criterion);
				wanted_version = VersionNumbers__from_text(criterion);
			} else {
				ADD_TO_LINKED_LIST(Str__duplicate(criterion), text_stream, wanted_opts);
			}
		}
	}

}
#line 208 "services/arch-module/Chapter 2/Target Virtual Machines.w"
;
	DISCARD_TEXT(criterion)

}
#line 188 "services/arch-module/Chapter 2/Target Virtual Machines.w"
;
	if ((wanted_arch) && (Architectures__debug_enabled(wanted_arch))) debug = TRUE;
	
{
#line 234 "services/arch-module/Chapter 2/Target Virtual Machines.w"
	target_vm *result = NULL;
	target_vm *VM;
	LOOP_OVER(VM, target_vm)
		if ((Str__eq_insensitive(VM->transpiler_family, wanted_language)) &&
			((wanted_arch == NULL) || (VM->architecture == wanted_arch)) &&
			((debug == NOT_APPLICABLE) || (TargetVMs__debug_enabled(VM) == debug)) &&
			(TargetVMs__versions_match(VM, wanted_version)) &&
			(TargetVMs__options_match(VM, wanted_opts)))
			result = VM;
	if (result) return result;

}
#line 190 "services/arch-module/Chapter 2/Target Virtual Machines.w"
;
	
{
#line 250 "services/arch-module/Chapter 2/Target Virtual Machines.w"
	target_vm *result = NULL;
	target_vm *VM;
	LOOP_OVER(VM, target_vm)
		if ((Str__eq_insensitive(VM->transpiler_family, wanted_language)) &&
			((wanted_arch == NULL) || (VM->architecture == wanted_arch)) &&
			((debug == NOT_APPLICABLE) || (TargetVMs__debug_enabled(VM) == debug)) &&
			(TargetVMs__versions_match(VM, wanted_version)))
			result = VM;
	if (result) return TargetVMs__new_variant(result, wanted_opts);

}
#line 191 "services/arch-module/Chapter 2/Target Virtual Machines.w"
;
	
{
#line 269 "services/arch-module/Chapter 2/Target Virtual Machines.w"
	target_vm *result = NULL;
	TEMPORARY_TEXT(file_extension)
	Str__copy(file_extension, format);
	if (Str__get_first_char(file_extension) == '.')
		Str__delete_first_character(file_extension);
	LOOP_THROUGH_TEXT(pos, file_extension)
		Str__put(pos, Characters__tolower(Str__get(pos)));
	target_vm *VM;
	LOOP_OVER(VM, target_vm)
		if ((Str__eq_insensitive(VM->VM_unblorbed_extension, file_extension)) &&
			(TargetVMs__debug_enabled(VM) == debug))
			result = VM;
	DISCARD_TEXT(file_extension)
	if (result) {
		WRITE_TO(STDOUT, "(-format=%S is deprecated: try -format=%S/%S instead)\n",
			format, result->transpiler_family,
			Architectures__to_codename(result->architecture));
		return result;
	}

}
#line 192 "services/arch-module/Chapter 2/Target Virtual Machines.w"
;
	return NULL;
}

#line 294 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__versions_match(target_vm *VM, semantic_version_number wanted) {
	if (VersionNumbers__is_null(wanted)) return TRUE;
	if (VersionNumberRanges__in_range(VM->version,
		VersionNumberRanges__compatibility_range(wanted))) return TRUE;
	return FALSE;
}

#line 307 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__options_match(target_vm *VM, linked_list *supplied) {
	if ((TargetVMs__ll_of_text_is_subset(supplied, VM->format_options)) &&
		(TargetVMs__ll_of_text_is_subset(VM->format_options, supplied)))
		return TRUE;
	return FALSE;
}

#line 314 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__ll_of_text_is_subset(linked_list *A, linked_list *B) {
	text_stream *opt;
	LOOP_OVER_LINKED_LIST(opt, text_stream, A) {
		int found = FALSE;
		text_stream *opt2;
		LOOP_OVER_LINKED_LIST(opt2, text_stream, B) {
			if (Str__eq(opt, opt2)) found = TRUE;
		}
		if (found == FALSE) return FALSE;
	}
	return TRUE;
}

#line 330 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__is_16_bit(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return Architectures__is_16_bit(VM->architecture);
}

#line 335 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__debug_enabled(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return Architectures__debug_enabled(VM->architecture);
}

#line 340 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__supports_floating_point(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->supports_floating_point;
}

#line 345 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__allow_this_many_locals(target_vm *VM, int N) {
	if (VM == NULL) internal_error("no VM");
	if ((VM->max_locals >= 0) && (VM->max_locals < N)) return FALSE;
	return TRUE;
}

#line 351 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__has_architecture(target_vm *VM, inter_architecture *A) {
	if (VM == NULL) internal_error("no VM");
	if (A == VM->architecture) return TRUE;
	return FALSE;
}

#line 362 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__allow_memory_setting(target_vm *VM, text_stream *setting) {
	if (VM == NULL) internal_error("no VM");
	if (Str__eq_insensitive(setting, TL_IS_4992)) {
		if (VM->max_locals > 15) return TRUE;
		return FALSE;
	}
	if (Str__eq_insensitive(setting, TL_IS_4993)) {
		if (TargetVMs__is_16_bit(VM) == FALSE) return TRUE;
		return FALSE;
	}
	if (Str__eq_insensitive(setting, TL_IS_4994)) {
		if (TargetVMs__is_16_bit(VM) == FALSE) return TRUE;
		return FALSE;
	}
	return TRUE;
}

#line 393 "services/arch-module/Chapter 2/Target Virtual Machines.w"
text_stream *TargetVMs__get_transpiled_extension(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->transpiled_extension;
}

#line 398 "services/arch-module/Chapter 2/Target Virtual Machines.w"
text_stream *TargetVMs__get_unblorbed_extension(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->VM_unblorbed_extension;
}

#line 403 "services/arch-module/Chapter 2/Target Virtual Machines.w"
text_stream *TargetVMs__get_blorbed_extension(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->VM_blorbed_extension;
}

#line 417 "services/arch-module/Chapter 2/Target Virtual Machines.w"
text_stream *TargetVMs__get_iFiction_format(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->iFiction_format_name;
}

#line 422 "services/arch-module/Chapter 2/Target Virtual Machines.w"
inter_architecture *TargetVMs__get_architecture(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->architecture;
}

#line 435 "services/arch-module/Chapter 2/Target Virtual Machines.w"
text_stream *TargetVMs__get_default_interpreter(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->default_browser_interpreter;
}

#line 443 "services/arch-module/Chapter 2/Target Virtual Machines.w"
text_stream *TargetVMs__family(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->transpiler_family;
}

#line 448 "services/arch-module/Chapter 2/Target Virtual Machines.w"
int TargetVMs__compatible_with(target_vm *VM, text_stream *token) {
	if (Str__eq_insensitive(VM->transpiler_family, token)) return TRUE;
	return FALSE;
}

#line 457 "services/arch-module/Chapter 2/Target Virtual Machines.w"
linked_list *TargetVMs__option_list(target_vm *VM) {
	if (VM == NULL) internal_error("no VM");
	return VM->format_options;
}

#line 20 "services/arch-module/Chapter 2/Compatibility.w"
compatibility_specification *Compatibility__all(void) {
	compatibility_specification *C = CREATE(compatibility_specification);
	C->parsed_from = NULL;
	C->default_allows = TRUE;
	C->exceptions = NEW_LINKED_LIST(target_vm);
	return C;
}

#line 31 "services/arch-module/Chapter 2/Compatibility.w"
void Compatibility__reverse(compatibility_specification *C) {
	C->default_allows = (C->default_allows)?FALSE:TRUE;
}

#line 38 "services/arch-module/Chapter 2/Compatibility.w"
int Compatibility__add_exception(compatibility_specification *C, target_vm *VM) {
	int already_there = FALSE;
	target_vm *X;
	LOOP_OVER_LINKED_LIST(X, target_vm, C->exceptions)
		if (VM == X)
			already_there = TRUE;
	if (already_there == FALSE)
		ADD_TO_LINKED_LIST(VM, target_vm, C->exceptions);
	return already_there;
}

#line 54 "services/arch-module/Chapter 2/Compatibility.w"
void Compatibility__write(OUTPUT_STREAM, compatibility_specification *C) {
	if (C == NULL) { WRITE("for none"); return; }
	int x = LinkedLists__len(C->exceptions);
	if (x == 0) {
		if (C->default_allows) WRITE("for all");
		else WRITE("for none");
	} else {
		if (C->default_allows) WRITE("not ");
		WRITE("for ");
		int n = 0;
		target_vm *VM;
		LOOP_OVER_LINKED_LIST(VM, target_vm, C->exceptions) {
			n++;
			if ((n > 1) && (n < x)) WRITE(", ");
			if ((n > 1) && (n == x)) WRITE(" or ");
			TargetVMs__write(OUT, VM);
		}
	}
}

#line 96 "services/arch-module/Chapter 2/Compatibility.w"
compatibility_specification *Compatibility__from_text(text_stream *text) {
	compatibility_specification *C = Compatibility__all();
	C->parsed_from = Str__duplicate(text);
	if (Str__len(text) == 0) return C;
	Compatibility__reverse(C); 
	int error_in_syntax = FALSE;

	match_results mr = Regexp__create_mr();
	TEMPORARY_TEXT(parse)
	WRITE_TO(parse, "%S", text);
	
{
#line 115 "services/arch-module/Chapter 2/Compatibility.w"
	Str__trim_white_space(parse);
	if ((Str__get_first_char(parse) == '(') && (Str__get_last_char(parse) == ')')) {
		Str__delete_first_character(parse);
		Str__delete_last_character(parse);
		Str__trim_white_space(parse);
	}
	LOOP_THROUGH_TEXT(pos, parse)
		Str__put(pos, Characters__tolower(Str__get(pos)));

}
#line 106 "services/arch-module/Chapter 2/Compatibility.w"
;
	
{
#line 125 "services/arch-module/Chapter 2/Compatibility.w"
	int negated = FALSE;
	
{
#line 139 "services/arch-module/Chapter 2/Compatibility.w"
	if (Regexp__match(&mr, parse, U"not (%c+)")) {
		Str__clear(parse);
		WRITE_TO(parse, "%S", mr.exp[0]);
		Str__trim_white_space(parse);
		Compatibility__reverse(C);
		negated = TRUE;
	}

}
#line 126 "services/arch-module/Chapter 2/Compatibility.w"
;
	
{
#line 148 "services/arch-module/Chapter 2/Compatibility.w"
	if (Regexp__match(&mr, parse, U"for (%c+)")) {
		Str__clear(parse);
		WRITE_TO(parse, "%S", mr.exp[0]);
		Str__trim_white_space(parse);
	}

}
#line 127 "services/arch-module/Chapter 2/Compatibility.w"
;
	
{
#line 155 "services/arch-module/Chapter 2/Compatibility.w"
	if (Regexp__match(&mr, parse, U"(%c+) only")) {
		Str__clear(parse);
		WRITE_TO(parse, "%S", mr.exp[0]);
		Str__trim_white_space(parse);
		if (negated) error_in_syntax = TRUE; 
	}

}
#line 128 "services/arch-module/Chapter 2/Compatibility.w"
;
	if (Str__eq(parse, TL_IS_4995)) {
		if (negated) error_in_syntax = TRUE; 
		C->default_allows = TRUE;
	} else if (Str__eq(parse, TL_IS_4996)) {
		if (negated) error_in_syntax = TRUE; 
		C->default_allows = FALSE;
	} else if (Compatibility__parse_specifics(C, parse) == FALSE)
		error_in_syntax = TRUE;

}
#line 107 "services/arch-module/Chapter 2/Compatibility.w"
;
	DISCARD_TEXT(parse)
	Regexp__dispose_of(&mr);

	return (error_in_syntax)?NULL:C;
}

#line 177 "services/arch-module/Chapter 2/Compatibility.w"
compat_parser_state Compatibility__initial_state(compatibility_specification *C) {
	compat_parser_state cps;
	cps.C = C; cps.version_allowed = FALSE; cps.version_required = FALSE;
	cps.current_family = NULL; cps.family_used = FALSE;
	return cps;
}

#line 188 "services/arch-module/Chapter 2/Compatibility.w"
int Compatibility__parse_specifics(compatibility_specification *C, text_stream *text) {
	int okay = TRUE;
	match_results mr = Regexp__create_mr();

	compat_parser_state cps = Compatibility__initial_state(C);
	
{
#line 209 "services/arch-module/Chapter 2/Compatibility.w"
	while (Regexp__match(&mr, text, U"(%C+) (%c+)")) {
		int comma = FALSE;
		if (Str__get_last_char(mr.exp[0]) == ',') {
			comma = TRUE;
			Str__delete_last_character(mr.exp[0]);
			Str__trim_white_space(mr.exp[0]);
		}
		int with = Compatibility__parse_debugging(mr.exp[1]);
		okay = (okay && Compatibility__parse_token(&cps, mr.exp[0], with));
		if (comma) okay = (okay && Compatibility__parse_token(&cps, TL_IS_4997, with));
		Str__clear(text); Str__copy(text, mr.exp[1]);
	}
	if (Str__len(text) > 0)
		okay = (okay && Compatibility__parse_token(&cps, text, NOT_APPLICABLE));
	okay = (okay && Compatibility__parse_token(&cps, NULL, NOT_APPLICABLE));

}
#line 193 "services/arch-module/Chapter 2/Compatibility.w"
;

	Regexp__dispose_of(&mr);
	return okay;
}

#line 230 "services/arch-module/Chapter 2/Compatibility.w"
int Compatibility__parse_debugging(text_stream *T) {
	int with = NOT_APPLICABLE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, T, U"with debugging,* *(%c*)")) {
		Str__clear(T);
		Str__copy(T, mr.exp[0]);
		with = TRUE;
	} else if (Regexp__match(&mr, T, U"without debugging,* *(%c*)")) {
		Str__clear(T);
		Str__copy(T, mr.exp[0]);
		with = FALSE;
	}
	Regexp__dispose_of(&mr);
	return with;
}

#line 250 "services/arch-module/Chapter 2/Compatibility.w"
int Compatibility__parse_token(compat_parser_state *cps, text_stream *token, int with) {
	if (Str__len(token) == 0) 
{
#line 337 "services/arch-module/Chapter 2/Compatibility.w"
	if ((cps->family_used == FALSE) && (Str__len(cps->current_family) > 0)) {
		target_vm *VM;
		LOOP_OVER(VM, target_vm)
			if (TargetVMs__compatible_with(VM, cps->current_family))
				Compatibility__add_exception(cps->C, VM);
	}
	return TRUE;

}
#line 251 "services/arch-module/Chapter 2/Compatibility.w"
;

	if (cps->version_allowed) {
		semantic_version_number V = VersionNumbers__from_text(token);
		if (VersionNumbers__is_null(V)) {
			if (cps->version_required) return FALSE;
		} else {
			if (Str__len(cps->current_family) == 0) return FALSE;
			
{
#line 291 "services/arch-module/Chapter 2/Compatibility.w"
	cps->family_used = TRUE;
	target_vm *VM;
	int seen = FALSE;
	LOOP_OVER(VM, target_vm)
		if (TargetVMs__compatible_with(VM, cps->current_family)) {
			seen = TRUE;
			if ((VersionNumbers__eq(VM->version, V)) &&
				((with == NOT_APPLICABLE) || (TargetVMs__debug_enabled(VM) == with)))
				Compatibility__add_exception(cps->C, VM);
		}
	cps->version_required = FALSE;
	return seen;

}
#line 259 "services/arch-module/Chapter 2/Compatibility.w"
;
		}
	}

	if (Str__eq_insensitive(token, TL_IS_4998)) {
		if (with != NOT_APPLICABLE) return FALSE;
		return TRUE;
	}
	if ((Str__eq_insensitive(token, TL_IS_4999)) ||
		(Str__eq_insensitive(token, TL_IS_5000))) {
		if (with != NOT_APPLICABLE) return FALSE;
		cps->version_required = TRUE;
		cps->version_allowed = TRUE;
		return TRUE;
	}

	cps->version_required = FALSE;
	cps->version_allowed = FALSE;

	int bits = NOT_APPLICABLE;
	if (Str__eq_insensitive(token, TL_IS_5001)) bits = TRUE;
	if (Str__eq_insensitive(token, TL_IS_5002)) bits = TRUE;
	if (Str__eq_insensitive(token, TL_IS_5003)) bits = FALSE;
	if (Str__eq_insensitive(token, TL_IS_5004)) bits = FALSE;
	if (bits != NOT_APPLICABLE) 
{
#line 305 "services/arch-module/Chapter 2/Compatibility.w"
	target_vm *VM;
	LOOP_OVER(VM, target_vm)
		if (TargetVMs__is_16_bit(VM) == bits)
			if ((with == NOT_APPLICABLE) || (TargetVMs__debug_enabled(VM) == with))
				Compatibility__add_exception(cps->C, VM);
	cps->current_family = NULL;
	cps->family_used = FALSE;
	return TRUE;

}
#line 283 "services/arch-module/Chapter 2/Compatibility.w"
;

	if (with != NOT_APPLICABLE) 
{
#line 315 "services/arch-module/Chapter 2/Compatibility.w"
	int seen = FALSE;
	target_vm *VM;
	LOOP_OVER(VM, target_vm)
		if (TargetVMs__compatible_with(VM, token)) {
			seen = TRUE;
			if (TargetVMs__debug_enabled(VM) == with)
				Compatibility__add_exception(cps->C, VM);
		}
	cps->current_family = NULL;
	cps->family_used = FALSE;
	return seen;

}
#line 285 "services/arch-module/Chapter 2/Compatibility.w"
;

	
{
#line 328 "services/arch-module/Chapter 2/Compatibility.w"
	target_vm *VM;
	LOOP_OVER(VM, target_vm)
		if (TargetVMs__compatible_with(VM, token)) {
			cps->current_family = TargetVMs__family(VM);
			return TRUE;
		}
	return FALSE;

}
#line 287 "services/arch-module/Chapter 2/Compatibility.w"
;
}

#line 348 "services/arch-module/Chapter 2/Compatibility.w"
int Compatibility__test(compatibility_specification *C, target_vm *VM) {
	if (C == NULL) return FALSE;
	int decision = C->default_allows;
	target_vm *X;
	LOOP_OVER_LINKED_LIST(X, target_vm, C->exceptions)
		if (VM == X)
			decision = decision?FALSE:TRUE;
	return decision;
}

#line 358 "services/arch-module/Chapter 2/Compatibility.w"
int Compatibility__test_universal(compatibility_specification *C) {
	if (C == NULL) return FALSE;
	if (LinkedLists__len(C->exceptions) > 0) return FALSE;
	if (C->default_allows == FALSE) return FALSE;
	return TRUE;
}

#line 368 "services/arch-module/Chapter 2/Compatibility.w"
int Compatibility__test_architecture(compatibility_specification *C, inter_architecture *A) {
	target_vm *VM;
	LOOP_OVER(VM, target_vm)
		if ((Compatibility__test(C, VM)) && (TargetVMs__has_architecture(VM, A)))
			return TRUE;
	return FALSE;
}

#line 29 "services/arch-module/Chapter 3/Feature Manager.w"
compiler_feature *Features__new(void (*starter)(void), text_stream *tname, compiler_feature *set) {
	compiler_feature *F = CREATE(compiler_feature);
	F->textual_name = Str__duplicate(tname);
	F->activation_function = starter;
	F->active = FALSE;
	F->parent_feature = set;
	F->activation_function_run = FALSE;
	if (F->allocation_id >= MAX_COMPILER_FEATURES)
		internal_error("too many features");
	return F;
}

#line 44 "services/arch-module/Chapter 3/Feature Manager.w"
compiler_feature *Features__from_name(text_stream *S) {
	compiler_feature *F;
	LOOP_OVER(F, compiler_feature)
		if (Str__eq_insensitive(F->textual_name, S))
			return F;
	return NULL;
}

#line 60 "services/arch-module/Chapter 3/Feature Manager.w"
int Features__active(compiler_feature *F) {
	return F->active;
}

#line 64 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__list(OUTPUT_STREAM, int state, compiler_feature *except) {
	compiler_feature *F;
	int c = 0;
	LOOP_OVER(F, compiler_feature) if (F->active == state)
		if ((except == FALSE) || (Features__part_of(F, except) == FALSE)) {
			if (c > 0) WRITE(", ");
			WRITE("%S", F->textual_name);
			c++;
		}
}

#line 80 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__activate_bare_minimum(void) {
	compiler_feature *F;
	LOOP_OVER(F, compiler_feature)
		if ((F->permanently_active) && (F->active == FALSE))
			Features__activate(F);
}

#line 87 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__make_permanently_active(compiler_feature *F) {
	if (F == NULL) internal_error("no feature");
	F->permanently_active = TRUE;
}

#line 96 "services/arch-module/Chapter 3/Feature Manager.w"
int Features__part_of(compiler_feature *F, compiler_feature *G) {
	while ((F != G) && (F != NULL)) F = F->parent_feature;
	if (F == G) return TRUE;
	return FALSE;
}

#line 106 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__activate(compiler_feature *F) {
	if ((F) && (F->active == FALSE)) {
		F->active = TRUE;
		Features__run_activation_function(F);
		compiler_feature *G;
		LOOP_OVER(G, compiler_feature)
			if (G->parent_feature == F)
				Features__activate(G);
	}
}

#line 121 "services/arch-module/Chapter 3/Feature Manager.w"
int Features__deactivate(compiler_feature *F) {
	if ((F) && (F->active)) {
		if (F->permanently_active) return FALSE;
		F->active = FALSE;
		compiler_feature *G;
		LOOP_OVER(G, compiler_feature)
			if (G->parent_feature == F)
				if (Features__deactivate(G) == FALSE)
					return FALSE;
	}
	return TRUE;
}

#line 144 "services/arch-module/Chapter 3/Feature Manager.w"
int allow_activation_functions_to_be_run = FALSE;

#line 146 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__allow_activation_functions(void) {
	allow_activation_functions_to_be_run = TRUE;
}

#line 150 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__run_activation_functions(void) {
	compiler_feature *F;
	LOOP_OVER(F, compiler_feature)
		if (F->active)
			Features__run_activation_function(F);
}

#line 157 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__run_activation_function(compiler_feature *F) {
	if ((allow_activation_functions_to_be_run) && (F) &&
		(F->activation_function_run == FALSE)) {
		F->activation_function_run = TRUE;
		if (F->activation_function) (*(F->activation_function))();
	}
}

#line 168 "services/arch-module/Chapter 3/Feature Manager.w"
compiler_feature *core_feature = NULL, *experimental_feature = NULL,
	*dialogue_feature = NULL, *concepts_feature = NULL;

#line 171 "services/arch-module/Chapter 3/Feature Manager.w"
void Features__activate_core(void) {
	core_feature = Features__new(NULL, TL_IS_5005, NULL);
	Features__make_permanently_active(core_feature);

	experimental_feature = Features__new(NULL, TL_IS_5006, NULL);
	#ifdef IF_MODULE
	dialogue_feature = Features__new(&Dialogue__start, TL_IS_5007, experimental_feature);
	#endif
	#ifndef IF_MODULE
	dialogue_feature = Features__new(NULL, TL_IS_5008, experimental_feature);
	#endif
	concepts_feature = Features__new(NULL, TL_IS_5009, dialogue_feature);
}
