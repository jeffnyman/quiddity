/* Probe of foundation's JSON decoder, encoder and validator, compiled against
 * the oracle's inform7 split. Each input is given as UTF-8; output is
 * tab-separated: a tag, the input, then upstream's result, with backslashes,
 * tabs and newlines in fields escaped.
 * Used by JsonTests. Regenerate on Linux by compiling this file with
 * oracle/inform7/*.c (clang, with the flags in oracle/CMakeLists.txt, plus -DSUPPRESS_MAIN)
 * and running the result > json-oracle.tsv. */
#include "inform7.h"

void field(text_stream *S) {
	PUT_TO(STDOUT, 9);
	LOOP_THROUGH_TEXT(P, S) {
		inchar32_t c = Str__get(P);
		if (c == 92) { PUT_TO(STDOUT, 92); PUT_TO(STDOUT, 92); }
		else if (c == 9) { PUT_TO(STDOUT, 92); PUT_TO(STDOUT, 't'); }
		else if (c == 10) { PUT_TO(STDOUT, 92); PUT_TO(STDOUT, 'n'); }
		else PUT_TO(STDOUT, c);
	}
}
text_stream *T(const char *s) { text_stream *S = Str__new(); Streams__write_UTF8_string(S, s); return S; }

const char *values[] = {
	"", "   ", "1", "-1", "-", "--1", "1-2", "007", "2147483647", "2147483648", "-2147483649", "12abc",
	"1.5", "-0.0", "1e3", "1E-7", "6.02e23", "1.", ".5", "1.2.3", "+1", "123456789012345678901234567890.5",
	"1e400", "0.1", "100000", "1234567", "3.14159265358979",
	"true", "false", "null", "True", "nul", "truex",
	"\"\"", "\"abc\"", "\"a\\\"b\"", "\"tab\\there\"", "\"\\u0041\\u00e9\"", "\"\\u004\"", "\"\\u00zz\"",
	"\"bad \\q escape\"", "\"\\/slash\"", "\"ctrl \\u0001 char\"", "\"caf\xc3\xa9\"", "\"unterminated",
	"[]", "[ ]", "[1,2,3]", "[1,]", "[,1]", "[[1,2],[3]]", "[1", "[\"a,b\", \"c]d\"]",
	"{}", "{ \"a\": 1 }", "{\"a\":1,\"b\":[true,null]}", "{\"a\":1,}", "{\"a\" 1}", "{a: 1}", "{\"a\":1,\"a\":2}",
	"{\"a\": {\"b\": {\"c\": []}}}", "{\"unterminated: 1}", "{\"k\\\"q\": 2}",
	"[1, {\"x\": [\"y\", -2.5]}, \"\\n\"]", 0 };

const char *reqs[] = {
	"number", "double", "string", "boolean", "null", "5", "\"x\"", "( number | string )", "( number",
	"[ number* ]", "[ number, string ]", "[]", "{ \"a\": number, ?\"b\": string }", "{ a: number }",
	"{ \"a\": number, \"a\": string }", "frog", "<missing>", "( 1 | \"a|b\" | true )", "[ ( number | null )* ]",
	"\"unterminated", "{", "   ", 0 };

const char *checks[][2] = {
	{"number", "5"}, {"number", "\"5\""}, {"( number | string )", "true"}, {"[ number* ]", "[1, \"two\", 3]"},
	{"[ number, string ]", "[1, \"a\", 2]"}, {"{ \"a\": number, ?\"b\": string }", "{\"b\": 3}"},
	{"{ \"a\": number }", "{\"a\": 1, \"c\": 2}"}, {"{ \"a\": { \"b\": [ string* ] } }", "{\"a\": {\"b\": [\"x\", 2]}}"},
	{"( 1 | 2 )", "3"}, {"null", "null"}, {"double", "1.5"}, {"double", "1"}, {0, 0} };

int main(int argc, char **argv) {
	Foundation__start(argc, argv);
	for (int i=0; values[i]; i++) {
		text_stream *in = T(values[i]);
		JSON_value *V = JSON__decode(in, NULL);
		TEMPORARY_TEXT(out)
		if (V->JSON_type == ERROR_JSONTYPE) WRITE_TO(out, "ERROR %S", V->if_error);
		else JSON__encode(out, V);
		WRITE_TO(STDOUT, "V"); field(in); field(out); WRITE_TO(STDOUT, "\n");
	}
	for (int i=0; reqs[i]; i++) {
		text_stream *in = T(reqs[i]);
		JSON_requirement *R = JSON__decode_req(in, NULL);
		TEMPORARY_TEXT(out)
		JSON_single_requirement *sing;
		int errors = FALSE;
		LOOP_OVER_LINKED_LIST(sing, JSON_single_requirement, R->alternatives)
			if ((sing) && (sing->this_type) && (sing->this_type->JSON_type == ERROR_JSONTYPE)) {
				WRITE_TO(out, "ERROR %S;", sing->this_type->if_error);
				errors = TRUE;
			}
		if (errors == FALSE) JSON__encode_req(out, R);
		WRITE_TO(STDOUT, "R"); field(in); field(out); WRITE_TO(STDOUT, "\n");
	}
	for (int i=0; checks[i][0]; i++) {
		text_stream *rin = T(checks[i][0]), *vin = T(checks[i][1]);
		JSON_requirement *R = JSON__decode_req(rin, NULL);
		JSON_value *V = JSON__decode(vin, NULL);
		linked_list *errs = NEW_LINKED_LIST(text_stream);
		int v = JSON__validate(V, R, errs);
		TEMPORARY_TEXT(out)
		WRITE_TO(out, "%s", v?"VERIFIES":"FAILS");
		text_stream *err;
		LOOP_OVER_LINKED_LIST(err, text_stream, errs) WRITE_TO(out, ";%S", err);
		WRITE_TO(STDOUT, "C"); field(rin); field(vin); field(out); WRITE_TO(STDOUT, "\n");
	}
	return 0;
}
