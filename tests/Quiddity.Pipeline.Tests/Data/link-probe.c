/* Probe of the linking stages (pipeline module, Chapter 4) as the supervisor module
 * runs them: the inter tool cannot give load-binary-kits a list of kits to attach,
 * so this probe makes one. It reads a main tree, attaches the kits named, and runs
 * the rest of the linking pipeline, writing the result as textual Inter, with the
 * "inter connectors" debugging log (where load-binary-kits reports clashes and how
 * they were resolved) going to the same place:
 *   link-probe ARCH MAIN.intert [KIT-DIRECTORY ATTACHMENT-POINT]...
 * Each kit directory holds the kit's Inter for the architecture as
 * arch-ARCH.interb, which may be textual Inter, as load-binary-kits allows.
 * LinkProbeTests reproduces this in C# and compares transcripts.
 *
 * Regenerate on Linux by compiling this file with clang, the flags in
 * oracle/CMakeLists.txt and -DSUPPRESS_MAIN, against the objects of oracle/inter/*.c
 * with inter's main renamed by objcopy (objcopy --redefine-sym main=inter_main main.o),
 * and running it from the directory Data/link with standard error sent to standard
 * output, for each scenario listed in LinkProbeTests. */
#include "inter.h"

text_stream *T(const char *s) { text_stream *S = Str__new(); WRITE_TO(S, "%s", s); return S; }

int main(int argc, char **argv) {
	setvbuf(stdout, NULL, _IONBF, 0);
	Foundation__start(argc, argv);
	LiterateModule__start();
	ArchModule__start();
	BytecodeModule__start();
	BuildingModule__start();
	PipelineModule__start();
	FinalModule__start();
	IndexModule__start();
	PipelineModule__set_architecture(T(argv[1]));

	DL = STDOUT;
	Streams__enable_debugging(STDOUT);
	Log__set_aspect(INTER_CONNECTORS_DA, TRUE);

	dictionary *D = ParsingPipelines__basic_dictionary(NULL);
	Str__copy(Dictionaries__create_text(D, T("*in")), T(argv[2]));
	inter_pipeline *SS = ParsingPipelines__from_text(
		T("read <- *in, load-binary-kits, shorten-wiring, detect-indirect-calls, "
		  "make-identifiers-unique, reconcile-verbs, generate text -> -"), D);
	linked_list *req_list = NEW_LINKED_LIST(attachment_instruction);
	for (int i = 3; i + 1 < argc; i += 2) {
		attachment_instruction *req = LoadBinaryKitsStage__new_requirement(
			Pathnames__from_text(T(argv[i])), T(argv[i+1]));
		ADD_TO_LINKED_LIST(req, attachment_instruction, req_list);
	}
	RunningPipelines__run(NULL, SS, InterTree__new(), NULL, req_list, NULL, FALSE);
	STREAM_FLUSH(STDOUT);
	return 0;
}
