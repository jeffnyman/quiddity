/* Probe of the synoptic module's collation of text literals (pipeline Chapter 5,
 * Literal Text), compiled against the oracle's inter split. Text literals have a type
 * which the building module makes afresh in each run, so they can only be made in
 * memory, as inform7 makes them: the probe makes a new tree, puts text literals into
 * packages of three modules, hands the tree to a pipeline as inform7 does (reading
 * *in, which is *memory), runs the stage make-synoptic-module, and writes the tree
 * as text to standard output. SynopticTests.TextLiterals does the same in C#.
 *
 * Regenerate on Linux by compiling this file with clang, the flags in
 * oracle/CMakeLists.txt and -DSUPPRESS_MAIN, against the objects of oracle/inter/*.c
 * with inter's main renamed by objcopy (objcopy --redefine-sym main=inter_main main.o),
 * and running it with no arguments:
 *   text-probe > text.intert */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

const char *literals[][3] = {
	{ "generic", "texts", "beta" },
	{ "story", "texts", "alpha" },
	{ "story", "texts", "beta" },
	{ "generic", "texts", "gamma" },
	{ "story", "more", "alpha" },
	{ "story", "more", "alpha" },
	{ "extra", "texts", "" },
	{ "extra", "texts", "Beta" },
	{ "story", "texts", "beta" },
	{ NULL, NULL, NULL }
};

int main(int argc, char **argv) {
	Foundation__start(argc, argv);
	LiterateModule__start();
	ArchModule__start();
	BytecodeModule__start();
	BuildingModule__start();
	PipelineModule__start();
	FinalModule__start();
	IndexModule__start();
	PipelineModule__set_architecture(T("32"));

	inter_tree *I = InterTree__new();
	LargeScale__begin_new_tree(I);
	LargeScale__make_architectural_definitions(I, PipelineModule__get_architecture());
	for (int i = 0; literals[i][0]; i++) {
		package_request *R = LargeScale__request_submodule_of(I,
			LargeScale__module_request(I, T(literals[i][0])),
			LargeScale__register_submodule_identity(T(literals[i][1])));
		inter_package *P = Packaging__incarnate(R);
		inter_bookmark IBM = InterBookmark__at_end_of_this_package(P);
		inter_symbol *S = InterSymbolsTable__create_with_unique_name(InterPackage__scope(P), T("lit"));
		Produce__guard(ConstantInstruction__new(&IBM, S, LargeScale__text_literal_type(I),
			InterValuePairs__from_text(&IBM, T(literals[i][2])),
			(inter_ti) InterBookmark__baseline(&IBM) + 1, NULL));
	}

	dictionary *D = ParsingPipelines__basic_dictionary(NULL);
	Str__copy(Dictionaries__create_text(D, T("*in")), T("*memory"));
	inter_pipeline *SS = ParsingPipelines__from_text(
		T("read <- *in, make-synoptic-module, generate text -> -"), D);
	linked_list *req_list = NEW_LINKED_LIST(attachment_instruction);
	RunningPipelines__run(NULL, SS, I, NULL, req_list, NULL, FALSE);
	STREAM_FLUSH(STDOUT);
	return 0;
}
