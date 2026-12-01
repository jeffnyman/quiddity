/* Split from upstream/src/inblorb/inblorb.c by oracle/split.cs. */
#include "inblorb.h"

#line 17 "inblorb/Chapter 1/Main.w"
inchar32_t *FONT_TAG = U"size=2"; 
inchar32_t *JAVASCRIPT_PRELUDE = U"javascript:window.Project."; 
int escape_openUrl = FALSE, escape_fileUrl = FALSE;
int reverse_slash_openUrl = FALSE, reverse_slash_fileUrl = FALSE;

#line 25 "inblorb/Chapter 1/Main.w"
int error_count = 0; 
int warning_count = 0; 

#line 28 "inblorb/Chapter 1/Main.w"
int verbose_mode = FALSE; 
int current_year_AD = 0; 

#line 31 "inblorb/Chapter 1/Main.w"
int blorb_file_size = 0; 
int no_pictures_included = 0; 
int no_sounds_included = 0; 
int no_data_files_included = 0; 
int HTML_pages_created = 0; 
int source_HTML_pages_created = 0; 
int sound_resource_num = 3; 
int picture_resource_num = 1; 
int data_file_resource_num = 1; 

#line 41 "inblorb/Chapter 1/Main.w"
int use_css_code_styles = FALSE; 
pathname *project_folder = NULL; 
pathname *release_folder = NULL; 
filename *status_template = NULL; 
filename *status_file = NULL; 
int cover_exists = FALSE; 
int default_cover_used = FALSE; 
int cover_is_in_JPEG_format = TRUE; 

#line 63 "inblorb/Chapter 1/Main.w"
filename *blurb_filename = NULL;
filename *blorb_filename = NULL;

#line 66 "inblorb/Chapter 1/Main.w"
int main(int argc, char *argv[]) {
	Foundation__start(argc, argv);

	Memory__reason_name(RDES_MREASON, "resource descriptions");
	Memory__reason_name(CHUNK_STORAGE_MREASON, "chunk data storage");

	blurb_filename = Filenames__in(NULL, TL_IS_3844);
	blorb_filename = Filenames__in(NULL, TL_IS_3845);

	
{
#line 93 "inblorb/Chapter 1/Main.w"
	release_folder = NULL;
	project_folder = NULL;
	status_file = NULL;
	status_template = NULL;

}
#line 75 "inblorb/Chapter 1/Main.w"
;
	
{
#line 104 "inblorb/Chapter 1/Main.w"
	
{
#line 112 "inblorb/Chapter 1/Main.w"
	CommandLine__declare_heading(U"inblorb: a releaser and packager for IF story files\n\n"
		U"usage: inblorb [-options] [blurbfile [blorbfile]]\n");

	CommandLine__declare_boolean_switch(VERBOSE_CLSW, U"verbose", 1,
		U"print running notes on what's happening", FALSE);
	CommandLine__declare_switch(PROJECT_CLSW, U"project", 2,
		U"work within Inform project X");

	int bare_words = 0;
	CommandLine__read(argc, argv, &bare_words, &Main__switch, &Main__bareword);

	if (project_folder) {
		if (bare_words > 0) Errors__fatal("if -project is used, no other filenames should be given");
		blurb_filename = Filenames__in(project_folder, TL_IS_3846);
		pathname *Build = Pathnames__down(project_folder, TL_IS_3847);
		blorb_filename = Filenames__in(Build, TL_IS_3848);
	} else {
		if (bare_words == 0) blurb_filename = NULL;
	}

}
#line 104 "inblorb/Chapter 1/Main.w"
;
	
{
#line 173 "inblorb/Chapter 1/Main.w"
	#ifndef PLATFORM_WINDOWS
		FONT_TAG = U"face=\"lucida grande,geneva,arial,tahoma,verdana,helvetica,helv\" size=2";
		escape_openUrl = TRUE; 
	#endif
	#ifdef PLATFORM_WINDOWS
		reverse_slash_openUrl = TRUE; reverse_slash_fileUrl = TRUE;
	#endif

}
#line 105 "inblorb/Chapter 1/Main.w"
;

	if (verbose_mode)
		PRINT("! Blurb in: <%f>\n! Blorb out: <%f>\n",
			blurb_filename, blorb_filename);

}
#line 76 "inblorb/Chapter 1/Main.w"
;

	Placeholders__initialise();
	if (blurb_filename) {
		Main__print_banner();
		Parser__parse_blurb_file(blurb_filename);
		Writer__write_blorb_file(blorb_filename);
		Requests__create_requested_material();
		Main__print_report();
	}

	Foundation__end();
	if (error_count > 0) return 1;
	return 0;
}

#line 133 "inblorb/Chapter 1/Main.w"
void Main__switch(int id, int val, text_stream *arg, void *state) {
	switch (id) {
		case VERBOSE_CLSW: verbose_mode = val; break;
		case PROJECT_CLSW: project_folder = Pathnames__from_text(arg); break;
		default: internal_error("unimplemented switch");
	}
}

#line 141 "inblorb/Chapter 1/Main.w"
void Main__bareword(int id, text_stream *opt, void *state) {
	int *bare_words = (int *) state;
	(*bare_words)++;
	switch (*bare_words) {
		case 1: blurb_filename = Filenames__from_text(opt); break;
		case 2: blorb_filename = Filenames__from_text(opt); break;
		default: Errors__fatal("bad command line usage (see -help)");
	}
}

#line 187 "inblorb/Chapter 1/Main.w"
void Main__initialise_time_variables(void) {
	TEMPORARY_TEXT(datestamp)
	TEMPORARY_TEXT(infocom)
	TEMPORARY_TEXT(timestamp)
	char *weekdays[] = { "Sunday", "Monday", "Tuesday", "Wednesday",
		"Thursday", "Friday", "Saturday" };
	char *months[] = { "January", "February", "March", "April", "May", "June",
		"July", "August", "September", "October", "November", "December" };
	Placeholders__set_to_number(TL_IS_3849, the_present->tm_year+1900);
	WRITE_TO(datestamp, "%s %d %s %d", weekdays[the_present->tm_wday],
		the_present->tm_mday, months[the_present->tm_mon], the_present->tm_year+1900);
	WRITE_TO(infocom, "%02d%02d%02d",
		the_present->tm_year-100, the_present->tm_mon + 1, the_present->tm_mday);
	WRITE_TO(timestamp, "%02d:%02d.%02d", the_present->tm_hour,
		the_present->tm_min, the_present->tm_sec);
	Placeholders__set_to(TL_IS_3850, datestamp, 0);
	Placeholders__set_to(TL_IS_3851, infocom, 0);
	Placeholders__set_to(TL_IS_3852, timestamp, 0);
	DISCARD_TEXT(datestamp)
	DISCARD_TEXT(infocom)
	DISCARD_TEXT(timestamp)
}

#line 217 "inblorb/Chapter 1/Main.w"
void Main__print_banner(void) {
	text_stream *ver = Str__new();
	WRITE_TO(ver, "inblorb ");
	if (fix_time_mode) WRITE_TO(ver, "99.99");
	else WRITE_TO(ver, "4.1");
	PRINT("! %S [executing on %S at %S]\n",
		ver, Placeholders__read(TL_IS_3853), Placeholders__read(TL_IS_3854));
	PRINT("! The blorb spell (safely protect a small object ");
	PRINT("as though in a strong box).\n");
}

#line 235 "inblorb/Chapter 1/Main.w"
void Main__print_report(void) {
	if (error_count + warning_count > 0) {
		if (warning_count == 0) PRINT("! Completed: %d error(s)\n", error_count);
		else if (error_count == 0) PRINT("! Completed: %d warning(s)\n", warning_count);
		else PRINT("! Completed: %d error(s), %d warning(s)\n", error_count, warning_count);
	}
	
{
#line 250 "inblorb/Chapter 1/Main.w"
	if (Str__eq(Placeholders__read(TL_IS_3855), TL_IS_3856)) {
		BlorbErrors__warning_s(
			"This story has no proper IFID (Interactive Fiction ID), a unique number "
    		"to identify it: it only has the IFID '00000000-0000-0000-0000-000000000000', "
    		"which likely means that Inform could not find an IFID for it. It's a bad "
    		"idea to release a story into the wild with this IFID, which is intended "
    		"only for throwaway test projects. You might want to 'Use project IFID of \"...\"' "
    		"in the source text, if you can generate your own IFID, or else use your "
    		"Inform app to generate one.");
	}

	if (error_count > 0) {
		Placeholders__set_to(TL_IS_3857, TL_IS_3858, 0);
		Placeholders__set_to(TL_IS_3859, TL_IS_3860, 0);
		Placeholders__set_to(TL_IS_3861, TL_IS_3862, 0);
		Placeholders__set_to(TL_IS_3863,
			Str__literal(U"Inform translated your source text as usual, to manufacture a 'story "
				U"file': all of that worked fine. But the Release then went wrong, for "
				U"the following reason:<p><ul>[CBLORBERRORS]</ul>"), 0
		);
		if (warning_count > 0) {
			Placeholders__append_to(TL_IS_3864,
				TL_IS_3865);
		}
	} else {
		if (warning_count > 0) {
			Placeholders__set_to(TL_IS_3866, TL_IS_3867, 0);
			Placeholders__set_to(TL_IS_3868, TL_IS_3869, 0);
			Placeholders__append_to(TL_IS_3870,
				TL_IS_3871);
			Placeholders__set_to(TL_IS_3872, TL_IS_3873, 0);
			Placeholders__set_to(TL_IS_3874,
				TL_IS_3875, 0);
		} else {
			Placeholders__set_to(TL_IS_3876, TL_IS_3877, 0);
			Placeholders__set_to(TL_IS_3878, TL_IS_3879, 0);
			Placeholders__set_to(TL_IS_3880, TL_IS_3881, 0);
			Placeholders__set_to(TL_IS_3882, TL_IS_3883, 0);
		}
		Placeholders__set_to(TL_IS_3884, TL_IS_3885, 0);
		Placeholders__append_to(TL_IS_3886,
			Str__literal(U"I've put the released material into the 'Release' subfolder "
				U"of the Materials folder for the project: you can take a look with "
				U"the menu option <b>Release &gt; Open Materials Folder</b> or by clicking "
				U"the blue folders above.<p>"
				U"Releases can range in size from a single blorb file to a medium-sized website. "
				U"Here's what we currently have:<p>")
		);
		Requests__report_requested_material(TL_IS_3887);
	}
	PRINT("! Completed");
	if (warning_count > 0) PRINT(" with %d warning%s", warning_count, (warning_count==1)?"":"s");
	if (blorb_file_size > 0) {
		Placeholders__set_to_number(TL_IS_3888, blorb_file_size/1024);
		Placeholders__set_to_number(TL_IS_3889, no_pictures_included);
		Placeholders__set_to_number(TL_IS_3890, no_sounds_included);
		Placeholders__set_to_number(TL_IS_3891, no_data_files_included);
		PRINT(": wrote blorb file with ");
		PRINT("%d picture(s), %d sound(s), %d data file(s)\n",
			no_pictures_included, no_sounds_included, no_data_files_included);
	} else {
		Placeholders__set_to_number(TL_IS_3892, 0);
		Placeholders__set_to_number(TL_IS_3893, 0);
		Placeholders__set_to_number(TL_IS_3894, 0);
		Placeholders__set_to_number(TL_IS_3895, 0);
		PRINT(": no blorb output requested\n");
	}
	if (status_template) {
		Placeholders__set_to(TL_IS_3896, TL_IS_3897, 0);
		Main__apply_css(Filenames__up(status_template), TL_IS_3898);
		Main__apply_css(Filenames__up(status_template), TL_IS_3899);
	}

}
#line 241 "inblorb/Chapter 1/Main.w"
;
	if (status_template) Websites__web_copy(status_template, status_file);
}

#line 327 "inblorb/Chapter 1/Main.w"
void Main__apply_css(pathname *css_path, text_stream *leaf) {
	filename *css_filename = NULL;
	TEMPORARY_TEXT(platform_variation)
	WRITE_TO(platform_variation, "%s-%S.css", PLATFORM_STRING, leaf);
	css_filename = Filenames__in(css_path, platform_variation);
	if (TextFiles__exists(css_filename) == FALSE) {
		Str__clear(platform_variation);
		WRITE_TO(platform_variation, "%S.css", leaf);
		css_filename = Filenames__in(css_path, platform_variation);
	}
	if (TextFiles__exists(css_filename)) {
		TEMPORARY_TEXT(css)
		TextFiles__read(css_filename, FALSE, "can't open css file",
			TRUE, Main__read_css_line, NULL, css);
		Placeholders__append_to(TL_IS_3900, css);
	}
}

#line 345 "inblorb/Chapter 1/Main.w"
void Main__read_css_line(text_stream *line, text_file_position *tfp, void *X) {
	text_stream *str = (text_stream *) X;
	WRITE_TO(str, "%S\n", line);
}

#line 19 "inblorb/Chapter 1/Blorb Errors.w"
text_file_position *error_position = NULL;
void BlorbErrors__set_error_position(text_file_position *tfp) {
	error_position = tfp;
}

#line 24 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__describe_file_position(OUTPUT_STREAM) {
	if (error_position) {
		WRITE("%S, line %d: ",
			Filenames__get_leafname(error_position->text_file_filename),
			error_position->line_count);
	}
}

#line 35 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__fatal(char *erm) {
	TEMPORARY_TEXT(ERM)
 	BlorbErrors__describe_file_position(ERM);
	WRITE_TO(ERM, "Fatal error: %s\n", erm);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
    Main__print_report();
    exit(1);
}

#line 45 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__fatal_fs(char *erm, filename *fn) {
	TEMPORARY_TEXT(ERM)
 	BlorbErrors__describe_file_position(ERM);
	WRITE_TO(ERM, "Fatal error: %s: filename '%f'\n", erm, fn);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
    Main__print_report();
    exit(1);
}

#line 58 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__error(char *erm) {
	TEMPORARY_TEXT(ERM)
 	BlorbErrors__describe_file_position(ERM);
	WRITE_TO(ERM, "Error: %s\n", erm);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
}

#line 66 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__error_1(char *erm, char *s) {
	TEMPORARY_TEXT(ERM)
 	BlorbErrors__describe_file_position(ERM);
	WRITE_TO(ERM, "Error: %s: '%s'\n", erm, s);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
}

#line 74 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__error_1S(char *erm, text_stream *s) {
	TEMPORARY_TEXT(ERM)
 	BlorbErrors__describe_file_position(ERM);
	WRITE_TO(ERM, "Error: %s: '%S'\n", erm, s);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
}

#line 82 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__error_1f(char *erm, filename *F) {
	TEMPORARY_TEXT(ERM)
 	BlorbErrors__describe_file_position(ERM);
	WRITE_TO(ERM, "Error: %s: '%f'\n", erm, F);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
}

#line 90 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__error_1p(char *erm, pathname *P) {
	TEMPORARY_TEXT(ERM)
 	BlorbErrors__describe_file_position(ERM);
	WRITE_TO(ERM, "Error: %s: '%p'\n", erm, P);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
}

#line 98 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__errorf_1S(char *erm, text_stream *s1) {
	TEMPORARY_TEXT(ERM)
 	WRITE_TO(ERM, erm, s1);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
}

#line 105 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__errorf_2S(char *erm, text_stream *s1, text_stream *s2) {
	TEMPORARY_TEXT(ERM)
 	WRITE_TO(ERM, erm, s1, s2);
	BlorbErrors__spool_error(ERM);
	DISCARD_TEXT(ERM)
}

#line 115 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__warning_s(char *s) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, s);
	BlorbErrors__warning(ERM);
	DISCARD_TEXT(ERM)
}

#line 122 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__warning(text_stream *S) {
	Placeholders__append_to(TL_IS_3901, TL_IS_3902);
	Placeholders__append_to(TL_IS_3903, S);
	Placeholders__append_to(TL_IS_3904, TL_IS_3905);
	WRITE_TO(STDERR, "Warning: %S\n", S);
	warning_count++;
}

#line 134 "inblorb/Chapter 1/Blorb Errors.w"
void BlorbErrors__spool_error(text_stream *S) {
	Placeholders__append_to(TL_IS_3906, TL_IS_3907);
	Placeholders__append_to(TL_IS_3908, S);
	Placeholders__append_to(TL_IS_3909, TL_IS_3910);
	STREAM_COPY(STDERR, S);
	error_count++;
}

#line 9 "inblorb/Chapter 1/Blurb Parser.w"
void Parser__parse_blurb_file(filename *F) {
	TextFiles__read(F, FALSE, "can't open blurb file", TRUE, Parser__interpret_line, 0, NULL);
	BlorbErrors__set_error_position(NULL);
}

#line 110 "inblorb/Chapter 1/Blurb Parser.w"
blurb_command syntaxes[] = {
	{ "author \"name\"", U"author \"(%q*)\"", T_OPS, FALSE },
	{ "auxiliary \"filename\" \"description\" \"subfolder\"",
			U"auxiliary \"(%q*)\" \"(%q*)\" \"(%q*)\"", TTT_OPS, FALSE },
	{ "base64 \"filename\" to \"filename\"",
			U"base64 \"(%q*)\" to \"(%q*)\"", TT_OPS, FALSE },
	{ "copy pictures to \"pathname\"",
			U"copy pictures to \"(%q*)\"", T_OPS, FALSE },
	{ "copy sounds to \"pathname\"",
			U"copy sounds to \"(%q*)\"", T_OPS, FALSE },
	{ "copyright \"message\"", U"copyright \"(%q*)\"", T_OPS, FALSE },
	{ "cover \"filename\"", U"cover \"(%q*)\"", T_OPS, FALSE },
	{ "css", U"css", VOID_OPS, FALSE },
	{ "data N \"filename\" type TYPE", U"data (%d+) \"(%q*)\" type (%i+)", NTT_OPS, FALSE },
	{ "data ID \"filename\" type TYPE", U"data (%i+) \"(%q*)\" type (%i+)", TTT_OPS, FALSE },
	{ "ifiction", U"ifiction", VOID_OPS, FALSE },
	{ "ifiction public", U"ifiction public", VOID_OPS, FALSE },
	{ "ifiction \"filename\" include", U"ifiction \"(%q*)\" include", T_OPS, FALSE },
	{ "interpreter \"interpreter-name\" \"vm-letter\"",
			U"interpreter \"(%q*)\" \"([gz])\"", TT_OPS, FALSE },
	{ "js resource map to \"filename\"",
			U"js resource map to \"(%q*)\"", T_OPS, FALSE },
	{ "palette { details }", U"palette {(%c*?)}", T_OPS, TRUE },
	{ "palette 16 bit", U"palette 16 bit", VOID_OPS, TRUE },
	{ "palette 32 bit", U"palette 32 bit", VOID_OPS, TRUE },
	{ "picture ID \"filename\" scale ...",
			U"picture (%i+?) \"(%q*)\" scale (%c*)", TTT_OPS, TRUE },
	{ "picture N \"filename\"", U"picture (%d+) \"(%q*)\"", NT_OPS, FALSE },
	{ "picture ID \"filename\"", U"picture (%i+) \"(%q*)\"", TT_OPS, FALSE },
	{ "picture \"filename\"", U"picture \"(%q*)\"", T_OPS, FALSE },
	{ "picture N \"filename\" \"alt-text\"", U"picture (%d+) \"(%q*)\" \"(%q*)\"", NTT_OPS, FALSE },
	{ "placeholder [name] = \"text\"", U"placeholder %[(%C+)%] = \"(%q*)\"", TT_OPS, FALSE },
	{ "project folder \"pathname\"", U"project folder \"(%q*)\"", T_OPS, FALSE },
	{ "release \"text\"", U"release \"(%q*)\"", T_OPS, FALSE },
	{ "release file \"filename\"", U"release file \"(%q*)\"", T_OPS, FALSE },
	{ "release file \"filename\" from \"template\"",
			U"release file \"(%q*)\" from \"(%q*)\"", TT_OPS, FALSE },
	{ "release source \"filename\" using \"filename\" from \"template\"",
			U"release source \"(%q*)\" using \"(%q*)\" from \"(%q*)\"", TTT_OPS, FALSE },
	{ "release to \"pathname\"", U"release to \"(%q*)\"", T_OPS, FALSE },
	{ "resolution NxN max NxN", U"resolution (%d+) max (%d+)", NN_OPS, TRUE },
	{ "resolution NxN min NxN max NxN", U"resolution (%d+) min (%d+) max (%d+)", NNN_OPS, TRUE },
	{ "resolution NxN min NxN", U"resolution (%d+) min (%d+)", NN_OPS, TRUE },
	{ "resolution NxN", U"resolution (%d+)", N_OPS, TRUE },
	{ "resource map to \"filename\"",
			U"resource map to \"(%q*)\"", T_OPS, FALSE },
	{ "solution", U"solution", VOID_OPS, FALSE },
	{ "solution public", U"solution public", VOID_OPS, FALSE },
	{ "sound ID \"filename\" music", U"sound (%i+) \"(%q*)\" music", TT_OPS, TRUE },
	{ "sound ID \"filename\" repeat N",
			U"sound (%i+) \"(%q*)\" repeat (%d+)", TTN_OPS, TRUE },
	{ "sound ID \"filename\" repeat forever",
			U"sound (%i+) \"(%q*)\" repeat forever", TT_OPS, TRUE },
	{ "sound ID \"filename\" song", U"sound (%i+) \"(%q*)\" song", TT_OPS, TRUE },
	{ "sound N \"filename\"", U"sound (%d+) \"(%q*)\"", NT_OPS, FALSE },
	{ "sound ID \"filename\"", U"sound (%i+) \"(%q*)\"", TT_OPS, FALSE },
	{ "sound \"filename\"", U"sound \"(%q*)\"", T_OPS, FALSE },
	{ "sound N \"filename\" \"alt-text\"", U"sound (%d+) \"(%q*)\" \"(%q*)\"", NTT_OPS, FALSE },
	{ "source", U"source", VOID_OPS, FALSE },
	{ "source public", U"source public", VOID_OPS, FALSE },
	{ "status \"template\" \"filename\"", U"status \"(%q*)\" \"(%q*)\"", TT_OPS, FALSE },
	{ "status alternative ||link to Inform documentation||",
			U"status alternative ||(%c*)||", T_OPS, FALSE },
	{ "status instruction ||link to Inform source text||",
			U"status instruction ||(%c*)||", T_OPS, FALSE },
	{ "storyfile \"filename\" include", U"storyfile \"(%q*)\" include", T_OPS, FALSE },
	{ "storyfile \"filename\"", U"storyfile \"(%q*)\"", T_OPS, TRUE },
	{ "storyfile leafname \"leafname\"", U"storyfile leafname \"(%q*)\"", T_OPS, FALSE },
	{ "template path \"folder\"", U"template path \"(%q*)\"", T_OPS, FALSE },
	{ "website \"template\"", U"website \"(%q*)\"", T_OPS, FALSE },
	{ NULL, NULL, VOID_OPS, FALSE }
};

#line 187 "inblorb/Chapter 1/Blurb Parser.w"
void Parser__summarise_blurb(void) {
	PRINT("\nThe blurbfile is a script of commands, one per line, in these forms:\n");
	for (int t=0; syntaxes[t].prototype; t++)
		if (syntaxes[t].deprecated == FALSE)
			PRINT("  %s\n", syntaxes[t].explicated);
	PRINT("\nThe following syntaxes, though legal in Blorb 2001, are not supported:\n");
	for (int t=0; syntaxes[t].prototype; t++)
		if (syntaxes[t].deprecated == TRUE)
			PRINT("  %s\n", syntaxes[t].explicated);
}

#line 203 "inblorb/Chapter 1/Blurb Parser.w"
void Parser__interpret_line(text_stream *command, text_file_position *tf, void *state) {
	BlorbErrors__set_error_position(tf);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, command, U" *(%c*?) *")) Str__copy(command, mr.exp[0]);
	if (Str__len(command) == 0) return; 
	if (Str__get_first_char(command) == '!') return; 

	if (verbose_mode) PRINT("! %03d: %S\n", TextFiles__get_line_count(tf), command);

	int num1 = 0, num2 = 0, num3 = 0, outcome = -1; 
	TEMPORARY_TEXT(text1)
	TEMPORARY_TEXT(text2)
	TEMPORARY_TEXT(text3)
	
{
#line 229 "inblorb/Chapter 1/Blurb Parser.w"
	for (int t=0; syntaxes[t].prototype; t++)
		if (Regexp__match(&mr, command, syntaxes[t].prototype)) {
			switch (syntaxes[t].operands) {
				case VOID_OPS: break;
				case T_OPS:		Str__copy(text1, mr.exp[0]); break;
				case TT_OPS:	Str__copy(text1, mr.exp[0]);
								Str__copy(text2, mr.exp[1]); break;
				case TTN_OPS:	Str__copy(text1, mr.exp[0]);
								Str__copy(text2, mr.exp[1]);
								num1 = Str__atoi(mr.exp[2], 0); break;
				case N_OPS:		num1 = Str__atoi(mr.exp[0], 0); break;
				case NN_OPS:	num1 = Str__atoi(mr.exp[0], 0);
								num2 = Str__atoi(mr.exp[1], 0); break;
				case NT_OPS:	num1 = Str__atoi(mr.exp[0], 0);
								Str__copy(text1, mr.exp[1]); break;
				case NTT_OPS:	num1 = Str__atoi(mr.exp[0], 0);
								Str__copy(text1, mr.exp[1]);
								Str__copy(text2, mr.exp[2]); break;
				case NTN_OPS:	num1 = Str__atoi(mr.exp[0], 0);
								Str__copy(text1, mr.exp[1]);
								num2 = Str__atoi(mr.exp[2], 0); break;
				case NNN_OPS:	num1 = Str__atoi(mr.exp[0], 0);
								num2 = Str__atoi(mr.exp[1], 0);
								num3 = Str__atoi(mr.exp[2], 0); break;
				case TTT_OPS:	Str__copy(text1, mr.exp[0]);
								Str__copy(text2, mr.exp[1]);
								Str__copy(text3, mr.exp[2]); break;
				default:		internal_error("unknown operand type");
			}
			outcome = t; break;
		}

	if (outcome == -1) {
		BlorbErrors__error_1S("not a valid blurb command", command);
		return;
	}
	if (syntaxes[outcome].deprecated) {
		BlorbErrors__error_1("this Blurb syntax is no longer supported",
			syntaxes[outcome].explicated);
		return;
	}

}
#line 216 "inblorb/Chapter 1/Blurb Parser.w"
;
	
{
#line 274 "inblorb/Chapter 1/Blurb Parser.w"
	switch (outcome) {
		case author_COMMAND:
			Placeholders__set_to(TL_IS_3911, text1, 0);
			Writer__author_chunk(text1);
			break;
		case auxiliary_COMMAND: Links__create_auxiliary_file(text1, text2, text3); break;
		case base64_COMMAND:
			Requests__request_2(BASE64_REQ, text1, text2, FALSE); break;
		case copy_pictures_COMMAND:
			Requests__request_1(PICTURES_XFER_REQ, text1, FALSE); break;
		case copy_sounds_COMMAND:
			Requests__request_1(SOUNDS_XFER_REQ, text1, FALSE); break;
		case copyright_COMMAND: Writer__copyright_chunk(text1); break;
		case cover_COMMAND: 
{
#line 369 "inblorb/Chapter 1/Blurb Parser.w"
	Placeholders__set_to(TL_IS_3928, text1, 0);
	cover_exists = TRUE;
	cover_is_in_JPEG_format = FALSE;
	filename *cover_filename = Filenames__from_text(text1);
	if (Filenames__guess_format(cover_filename) == FORMAT_PERHAPS_JPEG)
		cover_is_in_JPEG_format = TRUE;
	Writer__frontispiece_chunk(1);
	if (Str__eq_wide_string(Filenames__get_leafname(cover_filename), U"DefaultCover.jpg"))
		default_cover_used = TRUE;
	Placeholders__set_to(TL_IS_3929, text1, 0);

}
#line 287 "inblorb/Chapter 1/Blurb Parser.w"
; break;
		case css_COMMAND: use_css_code_styles = TRUE; break;
		case data_COMMAND: Writer__data_chunk(num1, Filenames__from_text(text1), text2); break;
		case data_text_COMMAND: Writer__data_chunk_text(text1, Filenames__from_text(text2), text3); break;
		case ifiction_file_COMMAND: Writer__metadata_chunk(Filenames__from_text(text1)); break;
		case ifiction_COMMAND: Requests__request_1(IFICTION_REQ, TL_IS_3912, TRUE); break;
		case ifiction_public_COMMAND: Requests__request_1(IFICTION_REQ, TL_IS_3913, FALSE); break;
		case interpreter_COMMAND:
			Placeholders__set_to(TL_IS_3914, text2, 0);
			Requests__request_1(INTERPRETER_REQ, text1, FALSE); break;
		case js_resource_map_COMMAND: {
			Requests__request_1(JS_RESOURCE_MAP_REQ, text1, FALSE);
			filename *mf = Filenames__from_text(text1);
			TEMPORARY_TEXT(as_txt)
			Filenames__to_text_relative(as_txt, mf, release_folder);
			Placeholders__set_to(TL_IS_3915, as_txt, 0);
			DISCARD_TEXT(as_txt)
			break;
		}
		case picture_COMMAND: Writer__picture_chunk(num1, Filenames__from_text(text1), TL_IS_3916); break;
		case picture_text_COMMAND: Writer__picture_chunk_text(text1, Filenames__from_text(text2)); break;
		case picture_noid_COMMAND: Writer__picture_chunk_text(TL_IS_3917, Filenames__from_text(text1)); break;
		case picture_with_alt_text_COMMAND:
			Writer__picture_chunk(num1, Filenames__from_text(text1), text2); break;
		case placeholder_COMMAND: Placeholders__set_to(text1, text2, 0); break;
		case project_folder_COMMAND: project_folder = Pathnames__from_text(text1); break;
		case release_COMMAND:
			Placeholders__set_to_number(TL_IS_3918, num1);
			Writer__release_chunk(num1);
			break;
		case release_file_COMMAND: {
			filename *to_release = Filenames__from_text(text1);
			TEMPORARY_TEXT(leaf)
			WRITE_TO(leaf, "%S", Filenames__get_leafname(to_release));
			Requests__request_3(COPY_REQ, text1, leaf, TL_IS_3919, FALSE);
			DISCARD_TEXT(leaf)
			break;
		}
		case release_file_from_COMMAND:
			Requests__request_2(RELEASE_FILE_REQ, text1, text2, FALSE); break;
		case release_to_COMMAND:
			release_folder = Pathnames__from_text(text1);
			
{
#line 392 "inblorb/Chapter 1/Blurb Parser.w"
	pathname *Release = Pathnames__from_text(text1);
	pathname *Materials = Pathnames__up(Release);

	TEMPORARY_TEXT(as_txt)
	WRITE_TO(as_txt, "%p", Release);
	Placeholders__set_to(TL_IS_3930, as_txt, 0);
	Str__clear(as_txt);
	WRITE_TO(as_txt, "%p", Materials);
	Placeholders__set_to(TL_IS_3931, as_txt, 0);
	DISCARD_TEXT(as_txt)

	Placeholders__set_to(TL_IS_3932,
		Pathnames__directory_name(Materials), 0);

	Parser__qualify_placeholder(
		TL_IS_3933,
		TL_IS_3934,
		TL_IS_3935);

}
#line 329 "inblorb/Chapter 1/Blurb Parser.w"
;
			break;
		case release_source_COMMAND:
			Requests__request_3(RELEASE_SOURCE_REQ, text1, text2, text3, FALSE); break;
		case resource_map_COMMAND: {
			Requests__request_1(RESOURCE_MAP_REQ, text1, FALSE);
			filename *mf = Filenames__from_text(text1);
			TEMPORARY_TEXT(as_txt)
			Filenames__to_text_relative(as_txt, mf, release_folder);
			Placeholders__set_to(TL_IS_3920, as_txt, 0);
			DISCARD_TEXT(as_txt)
			break;
		}
		case solution_COMMAND: Requests__request_1(SOLUTION_REQ, TL_IS_3921, TRUE); break;
		case solution_public_COMMAND: Requests__request_1(SOLUTION_REQ, TL_IS_3922, FALSE); break;
		case sound_COMMAND: Writer__sound_chunk(num1, Filenames__from_text(text1), TL_IS_3923); break;
		case sound_text_COMMAND: Writer__sound_chunk_text(text1, Filenames__from_text(text2)); break;
		case sound_noid_COMMAND: Writer__sound_chunk_text(TL_IS_3924, Filenames__from_text(text1)); break;
		case sound_with_alt_text_COMMAND: Writer__sound_chunk(num1, Filenames__from_text(text1), text2); break;
		case source_COMMAND: Requests__request_1(SOURCE_REQ, TL_IS_3925, TRUE); break;
		case source_public_COMMAND: Requests__request_1(SOURCE_REQ, TL_IS_3926, FALSE); break;
		case status_COMMAND:
			status_template = Filenames__from_text(text1);
			status_file = Filenames__from_text(text2);
			break;
		case status_alternative_COMMAND: Requests__request_1(ALTERNATIVE_REQ, text1, FALSE); break;
		case status_instruction_COMMAND: Requests__request_1(INSTRUCTION_REQ, text1, FALSE); break;
		case storyfile_include_COMMAND: Writer__executable_chunk(Filenames__from_text(text1)); break;
		case storyfile_leafname_COMMAND: Placeholders__set_to(TL_IS_3927, text1, 0); break;
		case template_path_COMMAND: Templates__new_path(Pathnames__from_text(text1)); break;
		case website_COMMAND: Requests__request_1(WEBSITE_REQ, text1, FALSE); break;

		default: BlorbErrors__error_1S("***", command);
			BlorbErrors__fatal("*** command unimplemented ***\n");
	}

}
#line 217 "inblorb/Chapter 1/Blurb Parser.w"
;
	DISCARD_TEXT(text1)
	DISCARD_TEXT(text2)
	DISCARD_TEXT(text3)
	Regexp__dispose_of(&mr);
}

#line 419 "inblorb/Chapter 1/Blurb Parser.w"
void Parser__qualify_placeholder(text_stream *openUrl_path, text_stream *fileUrl_path,
	text_stream *original) {
	text_stream *OU = Placeholders__read(openUrl_path);
	text_stream *FU = Placeholders__read(fileUrl_path);
	text_stream *U = Placeholders__read(original);
	LOOP_THROUGH_TEXT(P, U) {
		inchar32_t c = Str__get(P);
		if (c == ' ') {
			if (escape_openUrl) WRITE_TO(OU, "%%2520");
			else PUT_TO(OU, c);
			if (escape_fileUrl) WRITE_TO(FU, "%%2520");
			else PUT_TO(FU, c);
		} else if (c == '\\') {
			if (reverse_slash_openUrl) PUT_TO(OU, '/');
			else PUT_TO(OU, c);
			if (reverse_slash_fileUrl) PUT_TO(FU, '/');
			else PUT_TO(FU, c);
		} else {
			PUT_TO(OU, c);
			PUT_TO(FU, c);
		}
	}
}

#line 21 "inblorb/Chapter 2/Blorb Writer.w"
int total_size_of_Blorb_chunks = 0; 
int no_indexed_chunks = 0;

#line 57 "inblorb/Chapter 2/Blorb Writer.w"
linked_list *sound_resource = NULL; 
linked_list *pict_resource = NULL; 
linked_list *data_resource = NULL; 

#line 77 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__four_word(FILE *F, int n) {
	fputc((n / 0x1000000)%0x100, F);
	fputc((n / 0x10000)%0x100, F);
	fputc((n / 0x100)%0x100, F);
	fputc((n)%0x100, F);
}

#line 84 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__two_word(FILE *F, int n) {
	fputc((n / 0x100)%0x100, F);
	fputc((n)%0x100, F);
}

#line 89 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__one_byte(FILE *F, int n) {
	fputc((n)%0x100, F);
}

#line 93 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__s_four_word(unsigned char *F, int n) {
	F[0] = (unsigned char) (n / 0x1000000)%0x100;
	F[1] = (unsigned char) (n / 0x10000)%0x100;
	F[2] = (unsigned char) (n / 0x100)%0x100;
	F[3] = (unsigned char) (n)%0x100;
}

#line 100 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__s_two_word(unsigned char *F, int n) {
	F[0] = (unsigned char) (n / 0x100)%0x100;
	F[1] = (unsigned char) (n)%0x100;
}

#line 105 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__s_one_byte(unsigned char *F, int n) {
	F[0] = (unsigned char) (n)%0x100;
}

#line 116 "inblorb/Chapter 2/Blorb Writer.w"
chunk_metadata *current_chunk = NULL;

#line 124 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__add_chunk_to_blorb(char *id, int resource_num, filename *supplied_filename, char *index,
	unsigned char *data, int length) {
	if (Writer__chunk_type_is_legal(id) == FALSE)
		BlorbErrors__fatal("tried to complete non-Blorb chunk");
	if (Writer__index_entry_is_legal(index) == FALSE)
		BlorbErrors__fatal("tried to include mis-indexed chunk");

	current_chunk = CREATE(chunk_metadata);

	
{
#line 150 "inblorb/Chapter 2/Blorb Writer.w"
	if (data) {
    	current_chunk->data_in_memory = Memory__malloc(length, CHUNK_STORAGE_MREASON);
		current_chunk->chunk_file = NULL;
		current_chunk->length_of_data_in_memory = length;
		for (int i=0; i<length; i++) current_chunk->data_in_memory[i] = data[i];
    } else {
    	current_chunk->data_in_memory = NULL;
    	current_chunk->chunk_file = supplied_filename;
		current_chunk->length_of_data_in_memory = -1;
    }

}
#line 133 "inblorb/Chapter 2/Blorb Writer.w"
;

    current_chunk->chunk_type = id;
	current_chunk->index_entry = index;
	if (current_chunk->index_entry) no_indexed_chunks++;
    current_chunk->byte_offset = total_size_of_Blorb_chunks;
    current_chunk->resource_id = resource_num;

	
{
#line 162 "inblorb/Chapter 2/Blorb Writer.w"
 	int size;
	if (data) {
 		size = length;
	} else {
		size = (int) BinaryFiles__size(supplied_filename);
	}
	if (Writer__chunk_type_is_already_an_IFF(current_chunk->chunk_type) == FALSE)
		size += 8; 
    current_chunk->size = size;

}
#line 141 "inblorb/Chapter 2/Blorb Writer.w"
;
	
{
#line 178 "inblorb/Chapter 2/Blorb Writer.w"
    total_size_of_Blorb_chunks += current_chunk->size;
    if ((current_chunk->size) % 2 == 1) total_size_of_Blorb_chunks++;

}
#line 142 "inblorb/Chapter 2/Blorb Writer.w"
;

	if (verbose_mode)
		PRINT("! Begun chunk %s: fn is <%f> (innate size %d)\n",
			current_chunk->chunk_type, current_chunk->chunk_file, current_chunk->size);
}

#line 191 "inblorb/Chapter 2/Blorb Writer.w"
char *legal_Blorb_chunk_types[] = {
	"AUTH", "(c) ", "Fspc", "RelN", "IFmd", 
	"JPEG", "PNG ", 
	"AIFF", "OGGV", "MIDI", "MOD ", 
	"TEXT", "BINA", 
	"ZCOD", "GLUL", 
	"RDes", 
	NULL };

#line 200 "inblorb/Chapter 2/Blorb Writer.w"
char *legal_Blorb_index_entries[] = {
	"Pict", "Snd ", "Exec", "Data", NULL };

#line 206 "inblorb/Chapter 2/Blorb Writer.w"
int Writer__chunk_type_is_legal(char *type) {
	int i;
	if (type == NULL) return FALSE;
	for (i=0; legal_Blorb_chunk_types[i]; i++)
		if (strcmp(type, legal_Blorb_chunk_types[i]) == 0)
			return TRUE;
    return FALSE;
}

#line 215 "inblorb/Chapter 2/Blorb Writer.w"
int Writer__index_entry_is_legal(char *entry) {
	int i;
	if (entry == NULL) return TRUE;
	for (i=0; legal_Blorb_index_entries[i]; i++)
		if (strcmp(entry, legal_Blorb_index_entries[i]) == 0)
			return TRUE;
    return FALSE;
}

#line 230 "inblorb/Chapter 2/Blorb Writer.w"
int Writer__resource_seen(linked_list *L, int value) {
	resource_number *rn;
	LOOP_OVER_LINKED_LIST(rn, resource_number, L)
		if (rn->num == value)
			return TRUE;
	rn = CREATE(resource_number);
	rn->num = value;
	ADD_TO_LINKED_LIST(rn, resource_number, L);
	return FALSE;
}

#line 246 "inblorb/Chapter 2/Blorb Writer.w"
int Writer__chunk_type_is_already_an_IFF(char *type) {
	if (strcmp(type, "AIFF")==0) return TRUE;
	return FALSE;
}

#line 254 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__author_chunk(text_stream *t) {
	if (verbose_mode) PRINT("! Author: <%S>\n", t);
    Writer__add_chunk_to_blorb("AUTH", 0, NULL, NULL, (unsigned char *) t, Str__len(t));
}

#line 262 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__copyright_chunk(text_stream *t) {
	if (verbose_mode) PRINT("! Copyright declaration: <%S>\n", t);
    Writer__add_chunk_to_blorb("(c) ", 0, NULL, NULL, (unsigned char *) t, Str__len(t));
}

#line 271 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__frontispiece_chunk(int pn) {
	if (verbose_mode) PRINT("! Frontispiece is image %d\n", pn);
    unsigned char data[4];
    Writer__s_four_word(data, pn);
    Writer__add_chunk_to_blorb("Fspc", 0, NULL, NULL, data, 4);
}

#line 281 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__release_chunk(int rn) {
	if (verbose_mode) PRINT("! Release number is %d\n", rn);
    unsigned char data[2];
    Writer__s_two_word(data, rn);
    Writer__add_chunk_to_blorb("RelN", 0, NULL, NULL, data, 2);
}

#line 293 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__picture_chunk(int n, filename *fn, text_stream *alt) {
	char *type = "PNG ";
	int form = Filenames__guess_format(fn);
	if (form == FORMAT_PERHAPS_JPEG) type = "JPEG";
	else if (form == FORMAT_PERHAPS_PNG) type = "PNG ";
	else BlorbErrors__error_1f("image file has unknown file extension "
		"(expected e.g. '.png' for PNG, '.jpeg' for JPEG)", fn);

	if (n < 1) BlorbErrors__fatal("Picture resource number is less than 1");
	if (pict_resource == NULL) pict_resource = NEW_LINKED_LIST(resource_number);
	if (Writer__resource_seen(pict_resource, n))
		BlorbErrors__fatal("Duplicate Picture resource number");

    Writer__add_chunk_to_blorb(type, n, fn, "Pict", NULL, 0);
    if (Str__len(alt) > 0) {
    	int L = Str__len(alt)+1;
    	char *alt_Cs = Memory__malloc(L, STRING_STORAGE_MREASON);
    	Str__copy_to_ISO_string(alt_Cs, alt, L);
    	Writer__add_rdes_record(1, n, alt_Cs);
	}

	ResourceMap__register_picture(n, fn, alt);
	no_pictures_included++;
}

#line 325 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__picture_chunk_text(text_stream *name, filename *F) {
	if (Str__len(name) == 0) {
		PRINT("! Null picture ID, using %d\n", picture_resource_num);
	} else {
		PRINT("Constant PICTURE_%S = %d;\n", name, picture_resource_num);
	}
	picture_resource_num++;
	Writer__picture_chunk(picture_resource_num, F, TL_IS_3936);
}

#line 343 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__sound_chunk(int n, filename *fn, text_stream *alt) {
	char *type = "AIFF";
	int form = Filenames__guess_format(fn);
	if (form == FORMAT_PERHAPS_OGG) type = "OGGV";
	else if (form == FORMAT_PERHAPS_MIDI) type = "MIDI";
	else if (form == FORMAT_PERHAPS_MOD) type = "MOD ";
	else if (form == FORMAT_PERHAPS_AIFF) type = "AIFF";
	else if (form == FORMAT_PERHAPS_MP3) {
		static int warning_issued = FALSE;
		if (warning_issued == FALSE) {
			warning_issued = TRUE;
			BlorbErrors__warning(TL_IS_3937);
		}
		type = "MP3 ";
	} else {
		BlorbErrors__error_1f("sound file has unknown file extension "
			"(expected e.g. '.ogg', '.midi', '.mod', '.mp3' or '.aiff', as appropriate)", fn);
	}

	if (n < 3) BlorbErrors__fatal("Sound resource number is less than 3");
	if (sound_resource == NULL) sound_resource = NEW_LINKED_LIST(resource_number);
	if (Writer__resource_seen(sound_resource, n)) BlorbErrors__fatal("Duplicate Sound resource number");

    Writer__add_chunk_to_blorb(type, n, fn, "Snd ", NULL, 0);
    if (Str__len(alt) > 0) {
    	int L = Str__len(alt)+1;
    	char *alt_Cs = Memory__malloc(L, STRING_STORAGE_MREASON);
    	Str__copy_to_ISO_string(alt_Cs, alt, L);
    	Writer__add_rdes_record(2, n, alt_Cs);
	}
	ResourceMap__register_sound(n, fn, alt);
	no_sounds_included++;
}

#line 380 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__sound_chunk_text(text_stream *name, filename *F) {
	if (Str__len(name) == 0) {
		PRINT("! Null sound ID, using %d\n", sound_resource_num);
	} else {
		PRINT("Constant SOUND_%S = %d;\n", name, sound_resource_num);
	}
	sound_resource_num++;
	Writer__sound_chunk(sound_resource_num, F, TL_IS_3938);
}

#line 394 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__data_chunk(int n, filename *fn, text_stream *format) {
	char *type = "BINA";
	if (Str__eq_insensitive(format, TL_IS_3939)) type = "BINA";
	else if (Str__eq_insensitive(format, TL_IS_3940)) type = "TEXT";
	else BlorbErrors__fatal("Invalid data file format: not BINA or TEXT");

	if (n < 1) BlorbErrors__fatal("Data resource number is less than 1");
	if (data_resource == NULL) data_resource = NEW_LINKED_LIST(resource_number);
	if (Writer__resource_seen(data_resource, n)) BlorbErrors__fatal("Duplicate Data resource number");

    Writer__add_chunk_to_blorb(type, n, fn, "Data", NULL, 0);
	no_data_files_included++;
}

#line 411 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__data_chunk_text(text_stream *name, filename *F, text_stream *format) {
	if (Str__len(name) == 0) {
		PRINT("! Null data file ID, using %d\n", data_file_resource_num);
	} else {
		PRINT("Constant DATA_%S = %d;\n", name, data_file_resource_num);
	}
	data_file_resource_num++;
	Writer__data_chunk(data_file_resource_num, F, format);
}

#line 425 "inblorb/Chapter 2/Blorb Writer.w"
size_t size_of_rdes_chunk = 0;

#line 427 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__add_rdes_record(int usage, int n, char *alt) {
	rdes_record *rr = CREATE(rdes_record);
	rr->usage = usage;
	rr->resource_id = n;
	rr->description = CStrings__park_string(alt);
	size_of_rdes_chunk += 12 + (size_t) CStrings__strlen_unbounded(alt);
}

#line 435 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__rdes_chunk(void) {
	if (size_of_rdes_chunk > 0) {
		unsigned char *rdes_data =
			(unsigned char *) Memory__malloc((int) size_of_rdes_chunk + 9, RDES_MREASON);
		if (rdes_data == NULL) BlorbErrors__fatal("Run out of memory");
		size_t pos = 4;
		Writer__s_four_word(rdes_data, NUMBER_CREATED(rdes_record));
		rdes_record *rr;
		LOOP_OVER(rr, rdes_record) {
			if (rr->usage == 1) strcpy((char *) (rdes_data + pos), "Pict");
			else if (rr->usage == 2) strcpy((char *) (rdes_data + pos), "Snd ");
			else Writer__s_four_word(rdes_data + pos, 0);
			Writer__s_four_word(rdes_data + pos + 4, rr->resource_id);
			Writer__s_four_word(rdes_data + pos + 8, (int) strlen(rr->description));
			strcpy((char *) (rdes_data + pos + 12), rr->description);
			pos += 12 + (size_t) strlen(rr->description);
		}
		if (pos != size_of_rdes_chunk + 4) BlorbErrors__fatal("misconstructed rdes");
		Writer__add_chunk_to_blorb("RDes", 0, NULL, NULL, rdes_data, (int) pos);
	}
}

#line 457 "inblorb/Chapter 2/Blorb Writer.w"
char *Writer__alt_text_for(int n) {
	rdes_record *rr;
	LOOP_OVER(rr, rdes_record)
		if (rr->resource_id == n)
			return rr->description;
	return NULL;
}

#line 470 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__executable_chunk(filename *fn) {
	char *type = "ZCOD";
	int form = Filenames__guess_format(fn);
	if (form == FORMAT_PERHAPS_GLULX) type = "GLUL";
	else if (form == FORMAT_PERHAPS_ZCODE) type = "ZCOD";
	else BlorbErrors__error_1f("story file has unknown file extension "
		"(expected e.g. '.z5' for Z-code, '.ulx' for Glulx)", fn);

	Writer__add_chunk_to_blorb(type, 0, fn, "Exec", NULL, 0);
}

#line 486 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__metadata_chunk(filename *fn) {
    Writer__add_chunk_to_blorb("IFmd", 0, fn, NULL, NULL, 0);
}

#line 493 "inblorb/Chapter 2/Blorb Writer.w"
void Writer__write_blorb_file(filename *out) {
	Writer__rdes_chunk();
	if (NUMBER_CREATED(chunk_metadata) == 0) return;

	FILE *IFF = BinaryFiles__open_for_writing(out);

	int RIdx_size, first_byte_after_index;
	
{
#line 523 "inblorb/Chapter 2/Blorb Writer.w"
	int FORM_header_size = 12;
	int RIdx_header_size = 12;
	int index_entry_size = 12;

	RIdx_size = RIdx_header_size + index_entry_size*no_indexed_chunks;

	first_byte_after_index = FORM_header_size + RIdx_size;

	blorb_file_size = first_byte_after_index + total_size_of_Blorb_chunks;

}
#line 500 "inblorb/Chapter 2/Blorb Writer.w"
;
	
{
#line 538 "inblorb/Chapter 2/Blorb Writer.w"
	fprintf(IFF, "FORM");
	Writer__four_word(IFF, blorb_file_size - 8); 
	fprintf(IFF, "IFRS"); 

	fprintf(IFF, "RIdx");
	Writer__four_word(IFF, RIdx_size - 8); 
	Writer__four_word(IFF, no_indexed_chunks); 

	chunk_metadata *chunk;
	LOOP_OVER(chunk, chunk_metadata)
		if (chunk->index_entry) {
			fprintf(IFF, "%s", chunk->index_entry);
			Writer__four_word(IFF, chunk->resource_id);
			Writer__four_word(IFF, first_byte_after_index + chunk->byte_offset);
		}

}
#line 501 "inblorb/Chapter 2/Blorb Writer.w"
;
	if (verbose_mode) 
{
#line 599 "inblorb/Chapter 2/Blorb Writer.w"
	PRINT("! Chunk table:\n");
	chunk_metadata *chunk;
	LOOP_OVER(chunk, chunk_metadata)
		PRINT("! Chunk %s %06x %s %d <%f>\n",
			chunk->chunk_type, chunk->size,
			(chunk->index_entry)?(chunk->index_entry):"unindexed",
			chunk->resource_id,
			chunk->chunk_file);
	PRINT("! End of chunk table\n");

}
#line 502 "inblorb/Chapter 2/Blorb Writer.w"
;

	chunk_metadata *chunk;
	LOOP_OVER(chunk, chunk_metadata) 
{
#line 559 "inblorb/Chapter 2/Blorb Writer.w"
	int bytes_to_copy;
	char *type = chunk->chunk_type;
	if (Writer__chunk_type_is_already_an_IFF(type) == FALSE) {
		fprintf(IFF, "%s", type);
		Writer__four_word(IFF, chunk->size - 8); 
		bytes_to_copy = chunk->size - 8; 
	} else {
		bytes_to_copy = chunk->size; 
	}

	if (chunk->length_of_data_in_memory >= 0)
		
{
#line 590 "inblorb/Chapter 2/Blorb Writer.w"
	if (chunk->data_in_memory)
		for (int i=0; i<bytes_to_copy; i++) {
			int j = (int) (chunk->data_in_memory[i]);
			Writer__one_byte(IFF, j);
		}

}
#line 570 "inblorb/Chapter 2/Blorb Writer.w"

	else
		
{
#line 579 "inblorb/Chapter 2/Blorb Writer.w"
	FILE *CHUNKSUB = BinaryFiles__open_for_reading(chunk->chunk_file);
	for (int i=0; i<bytes_to_copy; i++) {
		int j = fgetc(CHUNKSUB);
		if (j == EOF) BlorbErrors__fatal_fs("chunk ran out incomplete", chunk->chunk_file);
		Writer__one_byte(IFF, j);
	}
	BinaryFiles__close(CHUNKSUB);

}
#line 572 "inblorb/Chapter 2/Blorb Writer.w"
;

	if ((bytes_to_copy % 2) == 1) Writer__one_byte(IFF, 0); 

}
#line 505 "inblorb/Chapter 2/Blorb Writer.w"
;

	BinaryFiles__close(IFF);
}

#line 28 "inblorb/Chapter 3/Releaser.w"
int website_requested = FALSE; 

#line 46 "inblorb/Chapter 3/Releaser.w"
request *Requests__request_0(int kind, int privacy) {
	request *req = CREATE(request);
	req->what_is_requested = kind;
	req->details1 = Str__new();
	req->details2 = Str__new();
	req->details3 = Str__new();
	req->private = privacy;
	req->outcome_data = 0;
	if (kind == WEBSITE_REQ) website_requested = TRUE;
	return req;
}

#line 58 "inblorb/Chapter 3/Releaser.w"
request *Requests__request_1(int kind, text_stream *text1, int privacy) {
	request *req = Requests__request_0(kind, privacy);
	Str__copy(req->details1, text1);
	return req;
}

#line 64 "inblorb/Chapter 3/Releaser.w"
request *Requests__request_2(int kind, text_stream *text1, text_stream *text2, int privacy) {
	request *req = Requests__request_0(kind, privacy);
	Str__copy(req->details1, text1);
	Str__copy(req->details2, text2);
	return req;
}

#line 71 "inblorb/Chapter 3/Releaser.w"
request *Requests__request_3(int kind, text_stream *text1, text_stream *text2, text_stream *text3, int privacy) {
	request *req = Requests__request_0(kind, privacy);
	Str__copy(req->details1, text1);
	Str__copy(req->details2, text2);
	Str__copy(req->details3, text3);
	return req;
}

#line 82 "inblorb/Chapter 3/Releaser.w"
void Requests__request_copy(text_stream *from, text_stream *to, text_stream *subfolder) {
	Requests__request_3(COPY_REQ, from, to, subfolder, FALSE);
}

#line 92 "inblorb/Chapter 3/Releaser.w"
void Requests__any_last_requests(void) {
	Links__request_copy_of_auxiliaries();
	if (default_cover_used == FALSE) {
		text_stream *BIGCOVER = Placeholders__read(TL_IS_3941);
		if (Str__len(BIGCOVER) > 0) {
			if (cover_is_in_JPEG_format)
				Requests__request_copy(BIGCOVER, TL_IS_3942, TL_IS_3943);
			else
				Requests__request_copy(BIGCOVER, TL_IS_3944, TL_IS_3945);
		}
		if (website_requested) {
			text_stream *SMALLCOVER = Placeholders__read(TL_IS_3946);
			if (Str__len(SMALLCOVER) > 0) {
				if (cover_is_in_JPEG_format)
					Requests__request_copy(SMALLCOVER, TL_IS_3947, TL_IS_3948);
				else
					Requests__request_copy(SMALLCOVER, TL_IS_3949, TL_IS_3950);
			}
		}
	}
}

#line 117 "inblorb/Chapter 3/Releaser.w"
void Requests__create_requested_material(void) {
	if (release_folder == NULL) return;
	PRINT("! Release folder: <%p>\n", release_folder);
	if (blorb_file_size > 0) Requests__declare_where_blorb_should_be_copied(release_folder);
	Requests__any_last_requests();
	request *req;
	LOOP_OVER(req, request) {
		switch (req->what_is_requested) {
			case ALTERNATIVE_REQ: break;
			case BASE64_REQ: 
{
#line 179 "inblorb/Chapter 3/Releaser.w"
	Base64__encode(Filenames__from_text(req->details1), Filenames__from_text(req->details2),
		Placeholders__read(TL_IS_3958), Placeholders__read(TL_IS_3959));

}
#line 126 "inblorb/Chapter 3/Releaser.w"
; break;
			case COPY_REQ: 
{
#line 165 "inblorb/Chapter 3/Releaser.w"
	pathname *P = release_folder;
	if (Str__eq_wide_string(req->details3, U"--") == FALSE)
		P = Pathnames__down(P, req->details3);
	filename *write_to = Filenames__in(P, req->details2);
	filename *from = Filenames__from_text(req->details1);
	int size = BinaryFiles__copy(from, write_to, TRUE);
	req->outcome_data = size;
	if (size == -1)
		BlorbErrors__errorf_1S(
			"You asked to release along with a file called '%S', which ought "
			"to be in the Materials folder for the project. But I can't find "
			"it there.", Filenames__get_leafname(from));

}
#line 127 "inblorb/Chapter 3/Releaser.w"
; break;
			case IFICTION_REQ: 
{
#line 160 "inblorb/Chapter 3/Releaser.w"
	filename *iFiction_filename = Filenames__in(project_folder, TL_IS_3956);
	filename *write_to = Filenames__in(release_folder, TL_IS_3957);
	BinaryFiles__copy(iFiction_filename, write_to, FALSE);

}
#line 128 "inblorb/Chapter 3/Releaser.w"
; break;
			case INSTRUCTION_REQ: break;
			case INTERPRETER_REQ: 
{
#line 202 "inblorb/Chapter 3/Releaser.w"
	Placeholders__set_to(TL_IS_3964, req->details1, 0);
	text_stream *t = Placeholders__read(TL_IS_3965);
	filename *from = Templates__find_file_in_specific_template(t, TL_IS_3966);
	if (from) { 
		TextFiles__read(from, FALSE, "can't open (manifest) file", FALSE, Requests__read_requested_ifile, 0, NULL);
	}
	if (Str__len(Placeholders__read(TL_IS_3967)) > 0) {
		if (Str__ne_insensitive(Placeholders__read(TL_IS_3968), TL_IS_3969)) {
			TEMPORARY_TEXT(warning)
			text_stream *caveat = Placeholders__read(TL_IS_3970);
			if ((Str__len(caveat) == 0) || (Str__eq_insensitive(caveat, TL_IS_3971)))
				WRITE_TO(warning, "this interpreter does not support 'separated resources'");
			else
				WRITE_TO(warning, "this interpreter has limited support for 'separated resources': %S", caveat);
			BlorbErrors__warning(warning);
		}
	}

}
#line 130 "inblorb/Chapter 3/Releaser.w"
; break;
			case RELEASE_FILE_REQ: 
{
#line 183 "inblorb/Chapter 3/Releaser.w"
	Requests__release_file_into_website(req->details1, req->details2, NULL);

}
#line 131 "inblorb/Chapter 3/Releaser.w"
; break;
			case RELEASE_SOURCE_REQ: 
{
#line 186 "inblorb/Chapter 3/Releaser.w"
	Placeholders__set_to(TL_IS_3960, TL_IS_3961, 0);
	Placeholders__set_to(TL_IS_3962, req->details1, 0);
	Placeholders__set_to(TL_IS_3963, req->details3, 0);
	filename *HTML_template = Templates__find_file_in_specific_template(req->details3, req->details2);
	if (HTML_template == NULL) BlorbErrors__error_1S("can't find HTML template file", req->details2);
	if (verbose_mode) PRINT("! Web page %f from template %s\n", HTML_template, req->details3);
	Websites__web_copy_source(HTML_template, release_folder);

}
#line 132 "inblorb/Chapter 3/Releaser.w"
; break;
			case SOLUTION_REQ: 
{
#line 149 "inblorb/Chapter 3/Releaser.w"
	filename *Skein_filename = Filenames__in(project_folder, TL_IS_3951);
	filename *solution_filename = Filenames__in(release_folder, TL_IS_3952);
	Solution__walkthrough(Skein_filename, solution_filename);

}
#line 133 "inblorb/Chapter 3/Releaser.w"
; break;
			case SOURCE_REQ: 
{
#line 154 "inblorb/Chapter 3/Releaser.w"
	pathname *Source = Pathnames__down(project_folder, TL_IS_3953);
	filename *source_text_filename = Filenames__in(Source, TL_IS_3954);
	filename *write_to = Filenames__in(release_folder, TL_IS_3955);
	BinaryFiles__copy(source_text_filename, write_to, FALSE);

}
#line 134 "inblorb/Chapter 3/Releaser.w"
; break;
			case WEBSITE_REQ: 
{
#line 225 "inblorb/Chapter 3/Releaser.w"
	Placeholders__set_to(TL_IS_3972, req->details1, 0);
	text_stream *t = Placeholders__read(TL_IS_3973);
	if (use_css_code_styles) {
		filename *from = Templates__find_file_in_specific_template(t, TL_IS_3974);
		if (from) {
			filename *CSS_filename = Filenames__in(release_folder, TL_IS_3975);
			BinaryFiles__copy(from, CSS_filename, FALSE);
		}
	}
	Requests__release_file_into_website(TL_IS_3976, t, NULL);
	request *req;
	LOOP_OVER(req, request)
		if (req->private == FALSE)
			switch (req->what_is_requested) {
				case INTERPRETER_REQ:
					Requests__release_file_into_website(TL_IS_3977, t, NULL); break;
				case SOURCE_REQ:
					Placeholders__set_to(TL_IS_3978, TL_IS_3979, 0);
					pathname *Source = Pathnames__down(project_folder, TL_IS_3980);
					filename *story = Filenames__in(Source, TL_IS_3981);
					TEMPORARY_TEXT(source_text)
					WRITE_TO(source_text, "%f", story);
					Placeholders__set_to(TL_IS_3982, source_text, 0);
					DISCARD_TEXT(source_text)
					Requests__release_file_into_website(TL_IS_3983, t, NULL); break;
			}
	
{
#line 257 "inblorb/Chapter 3/Releaser.w"
	filename *from = Templates__find_file_in_specific_template(t, TL_IS_3984);
	if (from) { 
		TextFiles__read(from, FALSE, "can't open (extras) file", FALSE, Requests__read_requested_file, 0, NULL);
	}

}
#line 251 "inblorb/Chapter 3/Releaser.w"
;

}
#line 135 "inblorb/Chapter 3/Releaser.w"
; break;
			case PICTURES_XFER_REQ: 
{
#line 279 "inblorb/Chapter 3/Releaser.w"
	pathname *destination = Pathnames__from_text(req->details1);
	ResourceMap__transfer_pictures(destination);

}
#line 136 "inblorb/Chapter 3/Releaser.w"
; break;
			case RESOURCE_MAP_REQ: 
{
#line 263 "inblorb/Chapter 3/Releaser.w"
	filename *map_filename = Filenames__from_text(req->details1);
	ResourceMap__write(map_filename);

}
#line 137 "inblorb/Chapter 3/Releaser.w"
; break;
			case SOUNDS_XFER_REQ: 
{
#line 283 "inblorb/Chapter 3/Releaser.w"
	pathname *destination = Pathnames__from_text(req->details1);
	ResourceMap__transfer_sounds(destination);

}
#line 138 "inblorb/Chapter 3/Releaser.w"
; break;
		}
	}
	LOOP_OVER(req, request) {
		switch (req->what_is_requested) {
			case JS_RESOURCE_MAP_REQ: 
{
#line 267 "inblorb/Chapter 3/Releaser.w"
	filename *map_filename = Filenames__from_text(req->details1);
	text_stream RM_struct;
	text_stream *RM = &RM_struct;
	if (STREAM_OPEN_TO_FILE(RM, map_filename, UTF8_ENC) == FALSE)
		BlorbErrors__fatal_fs("can't open JS-wrapped resource map for output", map_filename);
	WRITE_TO(RM, "%S%S%S",
		Placeholders__read(TL_IS_3985),
		Placeholders__read(TL_IS_3986),
		Placeholders__read(TL_IS_3987));
	STREAM_CLOSE(RM);

}
#line 143 "inblorb/Chapter 3/Releaser.w"
; break;
		}
	}
}

#line 292 "inblorb/Chapter 3/Releaser.w"
void Requests__read_requested_file(text_stream *filename, text_file_position *tfp, void *state) {
	Str__trim_white_space(filename);
	if (Str__len(filename) == 0) return;
	Requests__release_file_into_website(filename,
		Placeholders__read(TL_IS_3988), NULL);
}

#line 332 "inblorb/Chapter 3/Releaser.w"
text_stream *current_placeholder = NULL;
int cp_written = FALSE;
void Requests__read_requested_ifile(text_stream *manifestline, text_file_position *tfp, void *state) {
	if (cp_written == FALSE) { cp_written = TRUE; current_placeholder = Str__new(); }
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, manifestline, U" *(%c*?) *")) Str__copy(manifestline, mr.exp[0]);
	if (Regexp__match(&mr, manifestline, U"%[(%c*)%]"))
		Str__copy(current_placeholder, mr.exp[0]);
	else if (Str__len(current_placeholder) == 0)
		
{
#line 351 "inblorb/Chapter 3/Releaser.w"
	if ((Str__len(manifestline) == 0) || (Str__get_first_char(manifestline) == '!')) return;
	Requests__release_file_into_website(manifestline,
		Placeholders__read(TL_IS_3989), TL_IS_3990);

}
#line 341 "inblorb/Chapter 3/Releaser.w"

	else
		
{
#line 361 "inblorb/Chapter 3/Releaser.w"
	if (Str__eq(current_placeholder, TL_IS_3991))
		
{
#line 378 "inblorb/Chapter 3/Releaser.w"
	text_stream *vm_used = Placeholders__read(TL_IS_3993);
	int capable = FALSE;
	LOOP_THROUGH_TEXT(P, manifestline)
		if (Str__get(P) == Str__get_first_char(vm_used))
			capable = TRUE;
	if (capable == FALSE) {
		text_stream *format = TL_IS_3994;
		if (Str__get_first_char(vm_used) == 'g') format = TL_IS_3995;
		BlorbErrors__errorf_2S(
			"You asked to release along with a copy of the '%S' in-browser "
			"interpreter, but this can't handle story files which use the "
			"%S story file format. (The format can be changed on Inform's "
			"Settings panel for a project.)",
			Placeholders__read(TL_IS_3996), format);
	}

}
#line 362 "inblorb/Chapter 3/Releaser.w"
;
	if (Placeholders__read(current_placeholder))
		Placeholders__append_to(current_placeholder, TL_IS_3992);
	Placeholders__append_to(current_placeholder, manifestline);

}
#line 343 "inblorb/Chapter 3/Releaser.w"
;
	Regexp__dispose_of(&mr);
}

#line 400 "inblorb/Chapter 3/Releaser.w"
void Requests__release_file_into_website(text_stream *name, text_stream *t, text_stream *sub) {
	pathname *P = release_folder;
	if (sub) P = Pathnames__down(P, sub);
	filename *write_to = Filenames__in(P, name);

	filename *from = Templates__find_file_in_specific_template(t, name);
	if (from == NULL) {
		BlorbErrors__error_1S("unable to find file in website template", name);
		return;
	}

	if (Filenames__guess_format(write_to) == FORMAT_PERHAPS_HTML)
		
{
#line 422 "inblorb/Chapter 3/Releaser.w"
	Placeholders__set_to(TL_IS_3997, t, 0);
	if (verbose_mode) PRINT("! Web page %S from template %S\n", name, t);
	if (Str__eq_wide_string(name, U"source.html"))
		Websites__web_copy_source(from, release_folder);
	else
		Websites__web_copy(from, write_to);

}
#line 412 "inblorb/Chapter 3/Releaser.w"

	else
		
{
#line 430 "inblorb/Chapter 3/Releaser.w"
	if (verbose_mode) PRINT("! Binary file %S from template %S\n", name, t);
	BinaryFiles__copy(from, write_to, FALSE);

}
#line 414 "inblorb/Chapter 3/Releaser.w"
;
}

#line 437 "inblorb/Chapter 3/Releaser.w"
void Requests__add_links_to_requested_resources(OUTPUT_STREAM) {
	request *req;
	LOOP_OVER(req, request)
		if (req->private == FALSE)
			switch (req->what_is_requested) {
				case WEBSITE_REQ: break;
				case INTERPRETER_REQ:
					WRITE("<li>");
					Links__download_link(OUT, TL_IS_3998, NULL, TL_IS_3999, TL_IS_4000);
					WRITE("</li>");
					break;
				case SOURCE_REQ:
					WRITE("<li>");
					Links__download_link(OUT, TL_IS_4001, NULL, TL_IS_4002, TL_IS_4003);
					WRITE("</li>");
					break;
				case SOLUTION_REQ:
					WRITE("<li>");
					Links__download_link(OUT, TL_IS_4004, NULL, TL_IS_4005, TL_IS_4006);
					WRITE("</li>");
					break;
				case IFICTION_REQ:
					WRITE("<li>");
					Links__download_link(OUT, TL_IS_4007, NULL, TL_IS_4008, TL_IS_4009);
					WRITE("</li>");
					break;
			}
}

#line 471 "inblorb/Chapter 3/Releaser.w"
void Requests__declare_where_blorb_should_be_copied(pathname *path) {
	text_stream *leaf = Placeholders__read(TL_IS_4010);
	if (leaf == NULL) leaf = TL_IS_4011;
	filename *to = Filenames__in(path, leaf);
	PRINT("Copy blorb to: [[%f]]\n", to);
}

#line 486 "inblorb/Chapter 3/Releaser.w"
void Requests__report_requested_material(text_stream *ph) {
	if (release_folder == NULL) return; 

	int launch_website = FALSE, launch_play = FALSE;

	Placeholders__append_to(ph, TL_IS_4012);
	
{
#line 508 "inblorb/Chapter 3/Releaser.w"
	if ((no_pictures_included > 1) || (no_sounds_included > 0) || (no_data_files_included > 0))
		Placeholders__append_to(ph,
			Str__literal(U"<li>The blorb file <b>[STORYFILE]</b> ([BLORBFILESIZE]K in size, "
				U"including [BLORBFILEPICTURES] figures(s), [BLORBFILESOUNDS] "
				U"sound(s) and [BLORBFILEDATAFILES] data files(s))</li>"));
	else
		Placeholders__append_to(ph, TL_IS_4014);

}
#line 492 "inblorb/Chapter 3/Releaser.w"
;
	
{
#line 517 "inblorb/Chapter 3/Releaser.w"
	if (Requests__count_requests_of_type(WEBSITE_REQ) > 0) {
		Placeholders__append_to(ph, TL_IS_4015);
		TEMPORARY_TEXT(pcount)
		WRITE_TO(pcount, "%d page%s", HTML_pages_created, (HTML_pages_created!=1)?"s":"");
		Placeholders__append_to(ph, pcount);
		Placeholders__append_to(ph, TL_IS_4016);
		launch_website = TRUE;
		DISCARD_TEXT(pcount)
	}

}
#line 493 "inblorb/Chapter 3/Releaser.w"
;
	
{
#line 528 "inblorb/Chapter 3/Releaser.w"
	if (Requests__count_requests_of_type(INTERPRETER_REQ) > 0) {
		launch_play = TRUE;
		Placeholders__append_to(ph, TL_IS_4017);
	}

}
#line 494 "inblorb/Chapter 3/Releaser.w"
;
	
{
#line 534 "inblorb/Chapter 3/Releaser.w"
	if (Requests__count_requests_of_type(IFICTION_REQ) > 0)
		Placeholders__append_to(ph, TL_IS_4018);

}
#line 495 "inblorb/Chapter 3/Releaser.w"
;
	
{
#line 538 "inblorb/Chapter 3/Releaser.w"
	if (Requests__count_requests_of_type(SOLUTION_REQ) > 0)
		Placeholders__append_to(ph, TL_IS_4019);

}
#line 496 "inblorb/Chapter 3/Releaser.w"
;
	
{
#line 542 "inblorb/Chapter 3/Releaser.w"
	if (Requests__count_requests_of_type(SOURCE_REQ) > 0) {
		if (source_HTML_pages_created > 0) {
			Placeholders__append_to(ph, TL_IS_4020);
			TEMPORARY_TEXT(pcount)
			WRITE_TO(pcount, "%d web page%s",
				source_HTML_pages_created, (source_HTML_pages_created!=1)?"s":"");
			Placeholders__append_to(ph, pcount);
			Placeholders__append_to(ph, TL_IS_4021);
			DISCARD_TEXT(pcount)
		}
	}
	if (Requests__count_requests_of_type(RELEASE_SOURCE_REQ) > 0)
		Placeholders__append_to(ph, TL_IS_4022);

}
#line 497 "inblorb/Chapter 3/Releaser.w"
;
	
{
#line 557 "inblorb/Chapter 3/Releaser.w"
	if (Requests__count_requests_of_type(COPY_REQ) > 0) {
		Placeholders__append_to(ph, TL_IS_4023);
		request *req;
		LOOP_OVER(req, request)
			if (req->what_is_requested == COPY_REQ) {
				text_stream *leafname = req->details2;
				Placeholders__append_to(ph, TL_IS_4024);
				Placeholders__append_to(ph, leafname);
				if (req->outcome_data >= 4096) {
					TEMPORARY_TEXT(filesize)
					WRITE_TO(filesize, " (%dK)", req->outcome_data/1024);
					Placeholders__append_to(ph, filesize);
					DISCARD_TEXT(filesize)
				} else if (req->outcome_data >= 0) {
					TEMPORARY_TEXT(filesize)
					WRITE_TO(filesize, " (%d byte%s)",
						req->outcome_data, (req->outcome_data!=1)?"s":"");
					Placeholders__append_to(ph, filesize);
					DISCARD_TEXT(filesize)
				}
				if (Str__eq_wide_string(req->details3, U"--") == FALSE) {
					Placeholders__append_to(ph, TL_IS_4025);
					Placeholders__append_to(ph, req->details3);
				}
				Placeholders__append_to(ph, TL_IS_4026);
			}
		Placeholders__append_to(ph, TL_IS_4027);
	}

}
#line 498 "inblorb/Chapter 3/Releaser.w"
;
	Placeholders__append_to(ph, TL_IS_4013);
	if ((launch_website) || (launch_play))
		
{
#line 593 "inblorb/Chapter 3/Releaser.w"
	Placeholders__append_to(ph, TL_IS_4028);
	if (launch_website) {
		Placeholders__append_to(ph,
			Str__literal(U"<a href=\"javascript:window.Project."
				"openUrl('file://[**MATERIALSFOLDERPATHOPEN]/Release/index.html')\">"
				"<img src='inform:/outcome_images/browse.png' border=0></a> home page"));
	}
	if ((launch_website) && (launch_play))
		Placeholders__append_to(ph, TL_IS_4029);
	if (launch_play)
		Placeholders__append_to(ph,
			Str__literal(U"<a href=\"javascript:window.Project."
				U"openUrl('file://[**MATERIALSFOLDERPATHOPEN]/Release/play.html')\">"
				U"<img src='inform:/outcome_images/browse.png' border=0></a> play-in-browser page"));
	Placeholders__append_to(ph, TL_IS_4030);

}
#line 501 "inblorb/Chapter 3/Releaser.w"
;

	
{
#line 616 "inblorb/Chapter 3/Releaser.w"
	request *req;
	int count = 0;
	LOOP_OVER(req, request)
		if (req->what_is_requested == INSTRUCTION_REQ) {
			if (count == 0)
				Placeholders__append_to(ph,
					TL_IS_4031);
			else
				Placeholders__append_to(ph, TL_IS_4032);
			Placeholders__append_to(ph, req->details1);
			Placeholders__append_to(ph, TL_IS_4033);
			count++;
		}
	if (count > 0)
		Placeholders__append_to(ph, TL_IS_4034);

}
#line 503 "inblorb/Chapter 3/Releaser.w"
;
	
{
#line 638 "inblorb/Chapter 3/Releaser.w"
	request *req;
	int count = 0;
	LOOP_OVER(req, request)
		if (req->what_is_requested == ALTERNATIVE_REQ) {
			if (count == 0)
				Placeholders__append_to(ph,
					TL_IS_4035);
			Placeholders__append_to(ph, TL_IS_4036);
			Placeholders__append_to(ph, req->details1);
			Placeholders__append_to(ph, TL_IS_4037);
			count++;
		}
	if (count > 0)
		Placeholders__append_to(ph, TL_IS_4038);

}
#line 504 "inblorb/Chapter 3/Releaser.w"
;
}

#line 656 "inblorb/Chapter 3/Releaser.w"
int Requests__count_requests_of_type(int t) {
	request *req;
	int count = 0;
	LOOP_OVER(req, request)
		if (req->what_is_requested == t)
			count++;
	return count;
}

#line 13 "inblorb/Chapter 3/Resource Map.w"
void ResourceMap__register_resource(int is_picture, int n, filename *fn, text_stream *alt) {
	resource_map_entry *entry = CREATE(resource_map_entry);
	entry->is_picture = is_picture;
	entry->resource_ID = n;
	entry->currently_at = fn;
	entry->alt_text = Str__duplicate(alt);
}

#line 21 "inblorb/Chapter 3/Resource Map.w"
void ResourceMap__register_picture(int n, filename *fn, text_stream *alt) {
	ResourceMap__register_resource(TRUE, n, fn, alt);
}

#line 25 "inblorb/Chapter 3/Resource Map.w"
void ResourceMap__register_sound(int n, filename *fn, text_stream *alt) {
	ResourceMap__register_resource(FALSE, n, fn, alt);
}

#line 29 "inblorb/Chapter 3/Resource Map.w"
int ResourceMap__transfer_resource(int is_pictures, pathname *destination) {
	int ensured = FALSE, N = 0;
	resource_map_entry *entry;
	LOOP_OVER(entry, resource_map_entry) {
		filename *from = entry->currently_at;
		filename *to = Filenames__in(destination, Filenames__get_leafname(entry->currently_at));
		if (entry->is_picture == is_pictures) {
			if (ensured == FALSE) {
				if (Pathnames__create_in_file_system(destination) == FALSE) {
					BlorbErrors__error_1p(
						"You asked to copy resources to a directory which does not exist",
						destination);
					return 0;
				}
				ensured = TRUE;
			}
			if (BinaryFiles__copy(from, to, TRUE) == -1)
				BlorbErrors__error_1f(
					"You asked to copy a resource to a file I can't create", to);
			else
				N++;
		}
	}
	return N;
}

#line 55 "inblorb/Chapter 3/Resource Map.w"
void ResourceMap__transfer_pictures(pathname *destination) {
	int N = ResourceMap__transfer_resource(TRUE, destination);
	PRINT("Copied %d picture%s to %p\n", N, (N!=1)?"s":"", destination);
}

#line 60 "inblorb/Chapter 3/Resource Map.w"
void ResourceMap__transfer_sounds(pathname *destination) {
	int N = ResourceMap__transfer_resource(FALSE, destination);
	PRINT("Copied %d sound%s to %p\n", N, (N!=1)?"s":"", destination);
}

#line 70 "inblorb/Chapter 3/Resource Map.w"
void ResourceMap__write(filename *map_filename) {
	JSON_value *map = JSON__new_array();
	resource_map_entry *entry;
	LOOP_OVER(entry, resource_map_entry) {
		JSON_value *je = JSON__new_object();
		JSON__add_to_object(je, TL_IS_4039, JSON__new_number(entry->resource_ID));
		TEMPORARY_TEXT(url)
		if (entry->is_picture)
			WRITE_TO(url, "Figures/%S", Filenames__get_leafname(entry->currently_at));
		else
			WRITE_TO(url, "Sounds/%S", Filenames__get_leafname(entry->currently_at));
		JSON__add_to_object(je, TL_IS_4040, JSON__new_string(url));
		DISCARD_TEXT(url)
		JSON__add_to_object(je, TL_IS_4041, JSON__new_string(entry->alt_text));
		filename *F = entry->currently_at;
		text_stream *real_format = TL_IS_4042;
		int format_found = 0;
		if (entry->is_picture) {
			unsigned int width = 0;
			unsigned int height = 0;
			FILE *FIGURE_FILE = Filenames__fopen(F, "rb");
			if (FIGURE_FILE) {
				real_format = TL_IS_4043;
				format_found = ImageFiles__get_JPEG_dimensions(FIGURE_FILE, &width, &height);
				fclose(FIGURE_FILE);
				if (format_found == 0) {
					FIGURE_FILE = Filenames__fopen(F, "rb");
					if (FIGURE_FILE) {
						real_format = TL_IS_4044;
						format_found = ImageFiles__get_PNG_dimensions(FIGURE_FILE, &width, &height);
						fclose(FIGURE_FILE);
					}
				}
			}
			JSON__add_to_object(je, TL_IS_4045, JSON__new_string(real_format));
			JSON__add_to_object(je, TL_IS_4046, JSON__new_number((int) width));
			JSON__add_to_object(je, TL_IS_4047, JSON__new_number((int) height));
		} else {
			unsigned int duration = 0, pBitsPerSecond = 0, pChannels = 0, pSampleRate = 0,
				midi_version = 0, no_tracks = 0;
			FILE *SOUND_FILE = Filenames__fopen(F, "rb");
			if (SOUND_FILE) {
				real_format = TL_IS_4048;
				format_found = SoundFiles__get_AIFF_duration(SOUND_FILE, &duration, &pBitsPerSecond,
					&pChannels, &pSampleRate);
				fclose(SOUND_FILE);
				if (format_found == 0) {
					SOUND_FILE = Filenames__fopen(F, "rb");
					if (SOUND_FILE) {
						real_format = TL_IS_4049;
						format_found = SoundFiles__get_OggVorbis_duration(SOUND_FILE, &duration,
							&pBitsPerSecond, &pChannels, &pSampleRate);
						fclose(SOUND_FILE);
					}
				}
				if (format_found == 0) {
					SOUND_FILE = Filenames__fopen(F, "rb");
					if (SOUND_FILE) {
						real_format = TL_IS_4050;
						format_found = SoundFiles__get_MIDI_information(SOUND_FILE,
							&midi_version, &no_tracks);
						fclose(SOUND_FILE);
					}
				}
				if (format_found == 0) real_format = TL_IS_4051;
			}
			if ((Str__eq(real_format, TL_IS_4052)) &&
				(Filenames__guess_format(F) == FORMAT_PERHAPS_MP3)) real_format = TL_IS_4053;
			JSON__add_to_object(je, TL_IS_4054, JSON__new_string(real_format));
			if (Str__eq(real_format, TL_IS_4055)) {
				JSON__add_to_object(je, TL_IS_4056, JSON__new_number((int) midi_version));
				JSON__add_to_object(je, TL_IS_4057, JSON__new_number((int) no_tracks));
			}
			if ((Str__eq(real_format, TL_IS_4058)) || (Str__eq(real_format, TL_IS_4059))) {
				JSON__add_to_object(je, TL_IS_4060, JSON__new_number((int) duration));
				JSON__add_to_object(je, TL_IS_4061, JSON__new_number((int) pBitsPerSecond));
				JSON__add_to_object(je, TL_IS_4062, JSON__new_number((int) pChannels));
				JSON__add_to_object(je, TL_IS_4063, JSON__new_number((int) pSampleRate));
			}
		}
		JSON__add_to_array(map, je);
	}
	text_stream RM_struct;
	text_stream *RM = &RM_struct;
	if (STREAM_OPEN_TO_FILE(RM, map_filename, UTF8_ENC) == FALSE)
		BlorbErrors__fatal_fs("can't open resource map for output", map_filename);
	JSON__encode(RM, map);
	STREAM_CLOSE(RM);
	TEMPORARY_TEXT(encoded)
	JSON__encode(encoded, map);
	Placeholders__set_to(TL_IS_4064, encoded, 0);
	DISCARD_TEXT(encoded)
}

#line 40 "inblorb/Chapter 3/Solution Deviser.w"
skein_node *root_skn = NULL; 

#line 51 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__walkthrough(filename *Skein_filename, filename *walkthrough_filename) {
	Solution__build_skein_tree(Skein_filename);
	if (root_skn == NULL) {
		BlorbErrors__error("there appear to be no threads in the Skein");
		return;
	}
	Solution__identify_relevant_lines();
	if (root_skn->relevant == FALSE) {
		BlorbErrors__error("no threads in the Skein have been marked '***'");
		return;
	}
	Solution__prune_irrelevant_lines();
	Solution__write_solution_file(walkthrough_filename);
}

#line 69 "inblorb/Chapter 3/Solution Deviser.w"
skein_node *current_skein_node = NULL;

#line 71 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__build_skein_tree(filename *Skein_filename) {
	root_skn = NULL;
	current_skein_node = NULL;
	TextFiles__read(Skein_filename, FALSE, "can't open skein file", FALSE, Solution__read_skein_pass_1, 0, NULL);
	current_skein_node = NULL;
	TextFiles__read(Skein_filename, FALSE, "can't open skein file", FALSE, Solution__read_skein_pass_2, 0, NULL);
}

#line 79 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__read_skein_pass_1(text_stream *line, text_file_position *tfp, void *state) { Solution__read_skein_line(line, 1); }
void Solution__read_skein_pass_2(text_stream *line, text_file_position *tfp, void *state) { Solution__read_skein_line(line, 2); }

#line 90 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__read_skein_line(text_stream *line, int pass) {
	TEMPORARY_TEXT(node_id)
	Solution__find_node_ID_in_tag(node_id, line, "item");
	if (pass == 1) {
		if (Str__len(node_id) > 0) 
{
#line 122 "inblorb/Chapter 3/Solution Deviser.w"
	current_skein_node = CREATE(skein_node);
	if (root_skn == NULL) root_skn = current_skein_node;
	current_skein_node->id = Str__duplicate(node_id);
	current_skein_node->command = Str__new();
	current_skein_node->annotation = Str__new();
	current_skein_node->branch_count = -1;
	current_skein_node->branch_parent = NULL;
	current_skein_node->parent = NULL;
	current_skein_node->child = NULL;
	current_skein_node->sibling = NULL;
	current_skein_node->relevant = FALSE;
	if (verbose_mode) PRINT("Creating knot with ID '%S'\n", node_id);

}
#line 94 "inblorb/Chapter 3/Solution Deviser.w"
;
		if (current_skein_node) {
			
{
#line 149 "inblorb/Chapter 3/Solution Deviser.w"
	text_stream *p = current_skein_node->command;
	if ((Str__len(p) == 0) && (Solution__find_text_of_tag(p, line, "command"))) {
		if (verbose_mode) PRINT("Raw command '%S'\n", p);
		Solution__undo_XML_escapes_in_string(p);
		LOOP_THROUGH_TEXT(pos, p)
			Str__put(pos, Characters__toupper(Str__get(pos)));
		if (verbose_mode) PRINT("Processed command '%S'\n", p);
	}

}
#line 96 "inblorb/Chapter 3/Solution Deviser.w"
;
			
{
#line 159 "inblorb/Chapter 3/Solution Deviser.w"
	text_stream *p = current_skein_node->annotation;
	if ((Str__len(p) == 0) && (Solution__find_text_of_tag(p, line, "annotation"))) {
		if (verbose_mode) PRINT("Raw annotation '%S'\n", p);
		Solution__undo_XML_escapes_in_string(p);
		if (verbose_mode) PRINT("Processed annotation of %S = '%S'\n",
			current_skein_node->id, p);
	}

}
#line 97 "inblorb/Chapter 3/Solution Deviser.w"
;
		}
	} else {
		if (Str__len(node_id) > 0)
			current_skein_node = Solution__find_node_with_ID(node_id);
		if (current_skein_node) {
			TEMPORARY_TEXT(child_node_id)
			Solution__find_node_ID_in_tag(child_node_id, line, "child");
			if (Str__len(child_node_id) > 0) {
				skein_node *new_child = Solution__find_node_with_ID(child_node_id);
				if (new_child == NULL) {
					BlorbErrors__error("the skein file is malformed (B)");
					return;
				}
				
{
#line 138 "inblorb/Chapter 3/Solution Deviser.w"
	new_child->parent = current_skein_node;
	new_child->sibling = NULL;
	if (current_skein_node->child == NULL) {
		current_skein_node->child = new_child;
	} else {
		skein_node *familial = current_skein_node->child;
		while (familial->sibling) familial = familial->sibling;
		familial->sibling = new_child;
	}

}
#line 111 "inblorb/Chapter 3/Solution Deviser.w"
;
			}
			DISCARD_TEXT(child_node_id)
		}
	}
	DISCARD_TEXT(node_id)
}

#line 170 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__find_node_ID_in_tag(OUTPUT_STREAM, text_stream *line, char *tag) {
	TEMPORARY_TEXT(prototype)
	WRITE_TO(prototype, "%%c*?<%s nodeId=\"(%%c*?)\"%%c*", tag);
	inchar32_t prototype_Cs[128];
	Str__copy_to_wide_string(prototype_Cs, prototype, 128);
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, prototype_Cs)) Str__copy(OUT, mr.exp[0]);
	else Str__clear(OUT);
	Regexp__dispose_of(&mr);
	DISCARD_TEXT(prototype)
}

#line 185 "inblorb/Chapter 3/Solution Deviser.w"
int Solution__find_text_of_tag(OUTPUT_STREAM, text_stream *line, char *tag) {
	TEMPORARY_TEXT(prototype)
	WRITE_TO(prototype, "%%c*?>(%%c*?)</%s%%c*", tag);
	match_results mr = Regexp__create_mr();
	inchar32_t prototype_Cs[128];
	Str__copy_to_wide_string(prototype_Cs, prototype, 128);
	if (Regexp__match(&mr, line, prototype_Cs)) {
		DISCARD_TEXT(prototype)
		Str__copy(OUT, mr.exp[0]);
		Regexp__dispose_of(&mr);
		return TRUE;
	}
	DISCARD_TEXT(prototype)
	Str__clear(OUT);
	return FALSE;
}

#line 205 "inblorb/Chapter 3/Solution Deviser.w"
skein_node *Solution__find_node_with_ID(text_stream *id) {
	skein_node *skn;
	LOOP_OVER(skn, skein_node)
		if (Str__eq(id, skn->id))
			return skn;
	return NULL;
}

#line 216 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__undo_XML_escapes_in_string(text_stream *p) {
	int i = 0, j = 0;
	while (Str__get_at(p, i)) {
		if (Str__get_at(p, i) == '&') {
			TEMPORARY_TEXT(xml_escape)
			int k=0;
			while ((Str__get_at(p, i+k) != 0) && (Str__get_at(p, i+k) != ';'))
				PUT_TO(xml_escape, Characters__tolower(Str__get_at(p, i + k++)));
			PUT_TO(xml_escape, Str__get_at(p, i+k));
			
{
#line 236 "inblorb/Chapter 3/Solution Deviser.w"
	inchar32_t c = 0;
	if (Str__eq_wide_string(xml_escape, U"&lt;")) c = '<';
	if (Str__eq_wide_string(xml_escape, U"&gt;")) c = '>';
	if (Str__eq_wide_string(xml_escape, U"&amp;")) c = '&';
	if (Str__eq_wide_string(xml_escape, U"&apos;")) c = '\'';
	if (Str__eq_wide_string(xml_escape, U"&quot;")) c = '\"';
	if (c) { Str__put_at(p, j++, c); i += Str__len(xml_escape); continue; }

}
#line 225 "inblorb/Chapter 3/Solution Deviser.w"
;
			DISCARD_TEXT(xml_escape)
		}
		Str__put_at(p, j++, Str__get_at(p, i++));
	}
	Str__put_at(p, j++, 0);
}

#line 252 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__identify_relevant_lines(void) {
	skein_node *skn;
	LOOP_OVER(skn, skein_node) {
		text_stream *p = skn->annotation;
		if ((verbose_mode) && (Str__len(p) > 0))
			PRINT("Knot %S is annotated '%S'\n", skn->id, p);
		if ((Str__get_at(p, 0) == '*') && (Str__get_at(p, 1) == '*') && (Str__get_at(p, 2) == '*')) {
			int i = 3, j; while (Str__get_at(p, i) == ' ') i++;
			for (j=0; Str__get_at(p, i); i++) Str__put_at(p, j++, Str__get_at(p, i)); Str__put_at(p, j, 0);
			skein_node *knot;
			for (knot = skn; knot; knot = knot->parent) {
				knot->relevant = TRUE;
				if (verbose_mode) PRINT("Knot %S is relevant\n", knot->id);
			}
		}
	}
}

#line 288 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__prune_irrelevant_lines(void) {
	skein_node *skn;
	LOOP_OVER(skn, skein_node)
		if ((skn->relevant == FALSE) && (skn->parent))
			
{
#line 296 "inblorb/Chapter 3/Solution Deviser.w"
	if (skn->parent->child == skn) {
		skn->parent->child = skn->sibling;
	} else {
		skein_node *skn2 = skn->parent->child;
		while ((skn2) && (skn2->sibling != skn)) skn2 = skn2->sibling;
		if ((skn2) && (skn2->sibling == skn)) skn2->sibling = skn->sibling;
	}
	skn->parent = NULL;
	skn->sibling = NULL;


}
#line 292 "inblorb/Chapter 3/Solution Deviser.w"
;
}

#line 310 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__write_solution_file(filename *walkthrough_filename) {
	text_stream TO_struct;
	text_stream *SOL = &TO_struct;
	if (STREAM_OPEN_TO_FILE(SOL, walkthrough_filename, UTF8_ENC) == FALSE)
		BlorbErrors__fatal_fs("can't open solution text file for output", walkthrough_filename);
	WRITE_TO(SOL, "Solution to \""); Placeholders__write(SOL, TL_IS_4065);
	WRITE_TO(SOL, "\" by "); Placeholders__write(SOL, TL_IS_4066); WRITE_TO(SOL, "\n\n");
	Solution__recursively_solve(SOL, root_skn, NULL);
	STREAM_CLOSE(SOL);
}

#line 326 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__recursively_solve(OUTPUT_STREAM, skein_node *skn, skein_node *last_branch) {
	if (verbose_mode) PRINT("recursively_solve at node %S, last branch %S\n",
		skn?(skn->id):TL_IS_4067, (last_branch)?last_branch->id:TL_IS_4068);
	
{
#line 343 "inblorb/Chapter 3/Solution Deviser.w"
	while ((skn->child) && (skn->child->sibling == NULL)) {
		skn = skn->child;
		Solution__write_command(OUT, skn, NORMAL_COMMAND);
	}
	if (skn->child == NULL) return;

}
#line 329 "inblorb/Chapter 3/Solution Deviser.w"
;
	
{
#line 353 "inblorb/Chapter 3/Solution Deviser.w"
	WRITE("Choice:\n");
	int branch_counter = 1;
	skein_node *option;
	for (option = skn->child; option; option = option->sibling)
		if (option->child == NULL) {
			Solution__write_command(OUT, option, BRANCH_TO_END_COMMAND);
		} else {
			option->branch_count = branch_counter++;
			option->branch_parent = last_branch;
			Solution__write_command(OUT, option, BRANCH_TO_LINE_COMMAND);
		}

}
#line 330 "inblorb/Chapter 3/Solution Deviser.w"
;
	
{
#line 366 "inblorb/Chapter 3/Solution Deviser.w"
	skein_node *option;
	for (option = skn->child; option; option = option->sibling)
		if (option->child) {
			WRITE("\nBranch (");
			Solution__write_branch_name(OUT, option);
			WRITE(")\n");
			Solution__recursively_solve(OUT, option, option);
		}

}
#line 331 "inblorb/Chapter 3/Solution Deviser.w"
;
}

#line 382 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__write_command(OUTPUT_STREAM, skein_node *cmd_skn, int form) {
	if (verbose_mode) {
		switch (form) {
			case NORMAL_COMMAND: PRINT("NORMAL_COMMAND: "); break;
			case BRANCH_TO_END_COMMAND: PRINT("BRANCH_TO_END_COMMAND: "); break;
			case BRANCH_TO_LINE_COMMAND: PRINT("BRANCH_TO_LINE_COMMAND: "); break;
		}
		PRINT("%S\n", cmd_skn->command);
	}
	if (form != NORMAL_COMMAND) WRITE("  ");
	WRITE("%S", cmd_skn->command);
	if (form != NORMAL_COMMAND) {
		WRITE(" -> ");
		if (form == BRANCH_TO_LINE_COMMAND) {
			WRITE("go to branch (");
			Solution__write_branch_name(OUT, cmd_skn);
			WRITE(")");
		}
		else WRITE("end");
	}
	if (Str__len(cmd_skn->annotation) > 0) WRITE(" ... %S", cmd_skn->annotation);
	WRITE("\n");
}

#line 413 "inblorb/Chapter 3/Solution Deviser.w"
void Solution__write_branch_name(OUTPUT_STREAM, skein_node *skn) {
	if (skn->branch_parent) {
		Solution__write_branch_name(OUT, skn->branch_parent);
		WRITE(".");
	}
	WRITE("%d", skn->branch_count);
}

#line 28 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__create_auxiliary_file(text_stream *fn, text_stream *description, text_stream *subfolder) {
	auxiliary_file *aux = CREATE(auxiliary_file);
	aux->description = Str__duplicate(description);
	aux->aux_subfolder = Str__duplicate(subfolder);
	TEMPORARY_TEXT(ext)
	Links__get_extension_from_textual_filename(ext, fn);
	TEMPORARY_TEXT(leaf)
	Links__get_leafname_from_textual_filename(leaf, fn);
	if (Str__get_first_char(ext) == '.') {
		aux->full_filename = Filenames__from_text(fn);
		aux->format = Str__duplicate(ext);
		Str__delete_first_character(aux->format);
		LOOP_THROUGH_TEXT(pos, aux->format)
			Str__put(pos, Characters__tolower(Str__get(pos)));
	} else {
		aux->full_filename = NULL;
		aux->format = TL_IS_4069;
	}
	aux->aux_leafname = Str__duplicate(leaf);
	DISCARD_TEXT(ext)
	DISCARD_TEXT(leaf)

	PRINT("! Auxiliary file: <%S> = <%S>\n", fn, description);
}

#line 53 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__get_extension_from_textual_filename(OUTPUT_STREAM, text_stream *filename) {
	int i = Str__len(filename) - 1;
	while ((i>=0) && ((Str__get_at(filename, i) == '.') || (Str__get_at(filename, i) == ' '))) i--;
	while ((i>=0) && (Str__get_at(filename, i) != '.') && (Platform__is_folder_separator(Str__get_at(filename, i)) == FALSE)) i--;
	if ((i<0) || (Platform__is_folder_separator(Str__get_at(filename, i)))) return;
	Str__copy_tail(OUT, filename, i);
}

#line 62 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__get_leafname_from_textual_filename(OUTPUT_STREAM, text_stream *filename) {
	int i = Str__len(filename) - 1;
	while ((i>=0) && (Platform__is_folder_separator(Str__get_at(filename, i)) == FALSE)) i--;
	Str__copy_tail(OUT, filename, i+1);
}

#line 73 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__expand_AUXILIARY_variable(OUTPUT_STREAM) {
	auxiliary_file *aux;
	LOOP_OVER(aux, auxiliary_file) {
		if (Str__eq_wide_string(aux->description, U"--") == FALSE) {
			WRITE("<li>");
			Links__download_link(OUT,
				aux->description, aux->full_filename, aux->aux_leafname, aux->format);
			WRITE("</li>");
		}
	}
	Requests__add_links_to_requested_resources(OUT);
}

#line 90 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__expand_DOWNLOAD_variable(OUTPUT_STREAM) {
	filename *eventual_Blorb_location =
		Filenames__in(release_folder, Placeholders__read(TL_IS_4070));
	Links__download_link(OUT, TL_IS_4071, eventual_Blorb_location,
		Placeholders__read(TL_IS_4072), TL_IS_4073);
}

#line 101 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__download_link(OUTPUT_STREAM, text_stream *desc, filename *F, text_stream *relative_url, text_stream *form) {
	int size_up = TRUE;
	if (Str__eq_wide_string(form, U"link")) size_up = FALSE;
	WRITE("<a href=\"%S\">%S</a> ", relative_url, desc);
	Websites__open_style(OUT, "filetype");
	WRITE("(%S", form);
	if (size_up) {
		long int size = -1L;
		if (Str__eq_wide_string(desc, U"Story File")) size = (long int) blorb_file_size;
		else size = BinaryFiles__size(F);
		if (size != -1L) 
{
#line 122 "inblorb/Chapter 3/Links and Auxiliary Files.w"
	text_stream *units = TL_IS_4074;
	long int remainder = 0;
	if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = TL_IS_4075; }
	if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = TL_IS_4076; }
	if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = TL_IS_4077; }
	if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = TL_IS_4078; }
	WRITE(",&nbsp;%d", (int) size);
	if ((size < 100L) && (remainder >= 103L)) WRITE(".%d", (int) (remainder/103L));
	WRITE("%S", units);

}
#line 111 "inblorb/Chapter 3/Links and Auxiliary Files.w"

	}
	WRITE(")");
	Websites__close_style(OUT, "filetype");
}

#line 138 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__expand_COVER_variable(OUTPUT_STREAM) {
	if (cover_exists) {
		char *format = "png"; if (cover_is_in_JPEG_format) format = "jpg";
		TEMPORARY_TEXT(alt_text)
		char *alt = Writer__alt_text_for(1);
		if (alt) WRITE_TO(alt_text, "%s", alt);
		if (Str__len(alt_text) == 0) WRITE_TO(alt_text, "Cover art");
		WRITE("<a href=\"Cover.%s\"><img src=\"Small Cover.%s\" alt=\"%S\" border=\"1\" width=\"120px\"></a>",
			format, format, alt_text);
		DISCARD_TEXT(alt_text)
	}
}

#line 156 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void Links__request_copy_of_auxiliaries(void) {
	auxiliary_file *aux;
	LOOP_OVER(aux, auxiliary_file) {
		if (Str__ne(aux->format, TL_IS_4079)) {
			if (verbose_mode)
				PRINT("! COPY <%f> as <%S>\n", aux->full_filename, aux->aux_leafname);
			TEMPORARY_TEXT(as_text)
			WRITE_TO(as_text, "%f", aux->full_filename);
			Requests__request_copy(as_text, aux->aux_leafname, aux->aux_subfolder);
			DISCARD_TEXT(as_text)
		}
	}
}

#line 34 "inblorb/Chapter 3/Placeholders.w"
void Placeholders__initialise(void) {
	Placeholders__set_to(TL_IS_4080, TL_IS_4081, SOURCE_RPL);
	Placeholders__set_to(TL_IS_4082, TL_IS_4083, SOURCENOTES_RPL);
	Placeholders__set_to(TL_IS_4084, TL_IS_4085, SOURCELINKS_RPL);
	Placeholders__set_to(TL_IS_4086, TL_IS_4087, COVER_RPL);
	Placeholders__set_to(TL_IS_4088, TL_IS_4089, DOWNLOAD_RPL);
	Placeholders__set_to(TL_IS_4090, TL_IS_4091, AUXILIARY_RPL);
	Placeholders__set_to(TL_IS_4092, TL_IS_4093, PAGENUMBER_RPL);
	Placeholders__set_to(TL_IS_4094, TL_IS_4095, PAGEEXTENT_RPL);
	Placeholders__set_to(TL_IS_4096, TL_IS_4097, 0);
	Placeholders__set_to(TL_IS_4098, TL_IS_4099, 0);
	Placeholders__set_to(TL_IS_4100, TL_IS_4101, 0);
	Placeholders__set_to(TL_IS_4102, TL_IS_4103, 0);
	Placeholders__set_to(TL_IS_4104, TL_IS_4105, 0);
	Placeholders__set_to(TL_IS_4106, TL_IS_4107, 0);
	text_stream *V = Str__new();
	WRITE_TO(V, "inblorb 4.1");
	Placeholders__set_to(TL_IS_4108, V, 0);
	Placeholders__set_to(TL_IS_4109, Str__literal(JAVASCRIPT_PRELUDE), 0);
	Placeholders__set_to(TL_IS_4110, Str__literal(FONT_TAG), 0);
	Placeholders__set_to(TL_IS_4111, TL_IS_4112, 0);
	Placeholders__set_to(TL_IS_4113, TL_IS_4114, 0);
	Placeholders__set_to(TL_IS_4115, TL_IS_4116, 0);
	Placeholders__set_to(TL_IS_4117, TL_IS_4118, 0);
	Placeholders__set_to(TL_IS_4119, TL_IS_4120, 0);
	Placeholders__set_to(TL_IS_4121, TL_IS_4122, 0);

	Main__initialise_time_variables();
}

#line 68 "inblorb/Chapter 3/Placeholders.w"
placeholder *Placeholders__find(text_stream *name) {
	placeholder *wv;
	LOOP_OVER(wv, placeholder)
		if (Str__eq(wv->pl_name, name))
			return wv;
	return NULL;
}

#line 76 "inblorb/Chapter 3/Placeholders.w"
text_stream *Placeholders__read(text_stream *name) {
	placeholder *wv = Placeholders__find(name);
	if (wv) return wv->pl_contents;
	return NULL;
}

#line 86 "inblorb/Chapter 3/Placeholders.w"
void Placeholders__set_to_number(text_stream *var, int v) {
	TEMPORARY_TEXT(temp_digits)
	WRITE_TO(temp_digits, "%d", v);
	Placeholders__set_to(var, temp_digits, 0);
	DISCARD_TEXT(temp_digits)
}

#line 100 "inblorb/Chapter 3/Placeholders.w"
void Placeholders__set_to(text_stream *var, text_stream *text, int reservation) {
	Placeholders__set_to_inner(var, text, reservation, FALSE);
}
void Placeholders__append_to(text_stream *var, text_stream *text) {
	Placeholders__set_to_inner(var, text, 0, TRUE);
}

#line 110 "inblorb/Chapter 3/Placeholders.w"
void Placeholders__set_to_inner(text_stream *var, text_stream *text, int reservation, int extend) {
	if (verbose_mode) PRINT("! [%S] <-- \"%S\"\n", var, text);

	placeholder *wv = Placeholders__find(var);
	if ((wv) && (reservation > 0)) { BlorbErrors__error_1S("tried to set reserved variable %S", var); return; }
	if (wv == NULL) {
		wv = CREATE(placeholder);
		if (verbose_mode) PRINT("! Creating [%S]\n", var);
		wv->pl_name = Str__duplicate(var);
		wv->pl_contents = Str__new();
		wv->reservation = reservation;
	}

	if (extend) Str__concatenate(wv->pl_contents, text);
	else Str__copy(wv->pl_contents, text);
}

#line 139 "inblorb/Chapter 3/Placeholders.w"
int escape_quotes_mode = 0;
void Placeholders__write(OUTPUT_STREAM, text_stream *var) {
	int multiparagraph_mode = FALSE, eqm = escape_quotes_mode;
	if (Str__get_first_char(var) == '*') { Str__delete_first_character(var); escape_quotes_mode = 1; }
	if (Str__get_first_char(var) == '*') { Str__delete_first_character(var); escape_quotes_mode = 2; }
	if (Str__eq(var, TL_IS_4123)) multiparagraph_mode = TRUE;
	placeholder *wv = Placeholders__find(var);
	if ((wv == NULL) || (wv->locked)) {
		WRITE("[%S]", var);
	} else {
		wv->locked = TRUE;
		if (multiparagraph_mode) WRITE("<p>");
		switch (wv->reservation) {
			case 0: 
{
#line 178 "inblorb/Chapter 3/Placeholders.w"
	int L = Str__len(wv->pl_contents);
	for (int i=0; i<L; i++) {
		inchar32_t c = Str__get_at(wv->pl_contents, i);
		if ((c == '<') &&
			(Str__get_at(wv->pl_contents, i+1) == 'b') &&
			(Str__get_at(wv->pl_contents, i+2) == 'r') &&
			(Str__get_at(wv->pl_contents, i+3) == '/') &&
			(Str__get_at(wv->pl_contents, i+4) == '>') && (multiparagraph_mode)) {
			WRITE("</p><p>"); i += 4; continue;
		}
		if (c == '[') {
			TEMPORARY_TEXT(inner_name)
			int expanded = FALSE;
			for (int j = i+1; j<L; j++) {
				inchar32_t c = Str__get_at(wv->pl_contents, j);
				if ((c == '[') || (c == ' ')) break;
				if (c == ']') {
					i = j;
					Placeholders__write(OUT, inner_name);
					expanded = TRUE;
					break;
				}
				PUT_TO(inner_name, c);
			}
			DISCARD_TEXT(inner_name)
			if (expanded) continue;
		}
		if (((c == '\x0a') || (c == '\x0d') || (c == '\x7f')) && (multiparagraph_mode)) {
			WRITE("<p>"); continue;
		}
		if ((escape_quotes_mode == 1) && (c == '\'')) WRITE("&#39;");
		else if ((escape_quotes_mode == 2) && (c == '\'')) WRITE("%%2527");
		else WRITE("%c", c);
	}

}
#line 152 "inblorb/Chapter 3/Placeholders.w"
; break;
			case SOURCE_RPL: Websites__expand_SOURCE_or_SOURCENOTES_variable(OUT, FALSE); break;
			case SOURCENOTES_RPL: Websites__expand_SOURCE_or_SOURCENOTES_variable(OUT, TRUE); break;
			case SOURCELINKS_RPL: Websites__expand_SOURCELINKS_variable(OUT); break;
			case COVER_RPL: Links__expand_COVER_variable(OUT); break;
			case DOWNLOAD_RPL: Links__expand_DOWNLOAD_variable(OUT); break;
			case AUXILIARY_RPL: Links__expand_AUXILIARY_variable(OUT); break;
			case PAGENUMBER_RPL: Websites__expand_PAGENUMBER_variable(OUT); break;
			case PAGEEXTENT_RPL: Websites__expand_PAGEEXTENT_variable(OUT); break;
		}
		if (multiparagraph_mode) WRITE("</p>");
		wv->locked = FALSE;
		escape_quotes_mode = eqm;
	}
}

#line 27 "inblorb/Chapter 3/Templates.w"
int no_template_paths = 0;
void Templates__new_path(pathname *P) {
	template_path *tp = CREATE(template_path);
	tp->template_repository = P;
	if (verbose_mode)
		PRINT("! Template search path %d: <%p>\n", ++no_template_paths, P);
}

#line 47 "inblorb/Chapter 3/Templates.w"
pathname *Templates__best_path(pathname *P, text_stream *name) {
	TEMPORARY_TEXT(match)
	WRITE_TO(match, "%S%c", name, FOLDER_SEPARATOR);
	linked_list *L = Directories__listing(P);
	text_stream *candidate, *found = NULL;
	LOOP_OVER_LINKED_LIST(candidate, text_stream, L)
		if (Str__eq_insensitive(candidate, match))
			found = candidate;
	DISCARD_TEXT(match)
	if (found) {
		Str__delete_last_character(found);
		return Pathnames__down(P, found);
	}
	return NULL;
}

#line 70 "inblorb/Chapter 3/Templates.w"
template_path *Templates__seek_file(text_stream *name, text_stream *leafname, pathname **at) {
	template_path *tp;
	LOOP_OVER(tp, template_path) {
		pathname *T = Templates__best_path(tp->template_repository, name);
		if (T) {
			filename *possible = Filenames__in(T, leafname);
			if (TextFiles__exists(possible)) {
				*at = T; return tp;
			}
		}
	}
	return NULL;
}

#line 91 "inblorb/Chapter 3/Templates.w"
template *Templates__find(text_stream *name) {
	template *t;
	
{
#line 113 "inblorb/Chapter 3/Templates.w"
	LOOP_OVER(t, template)
		if (Str__eq_insensitive(name, t->template_name))
			return t;

}
#line 93 "inblorb/Chapter 3/Templates.w"
;
	pathname *at = NULL;
	template_path *tp = Templates__seek_file(name, TL_IS_4124, &at);
	if (tp == NULL) tp = Templates__seek_file(name, TL_IS_4125, &at);
	if (tp == NULL) tp = Templates__seek_file(name, TL_IS_4126, &at);
	if (tp == NULL) tp = Templates__seek_file(name, TL_IS_4127, &at);
	if (tp == NULL) tp = Templates__seek_file(name, TL_IS_4128, &at);
	if (tp) {
		t = CREATE(template);
		t->template_name = Str__duplicate(name);
		t->template_location = tp;
		t->template_pathname = at;
		return t;
	}
	return NULL;
}

#line 122 "inblorb/Chapter 3/Templates.w"
int template_doesnt_exist = FALSE;
filename *Templates__find_file_in_specific_template(text_stream *name, text_stream *needed) {
	template *t = Templates__find(name), *Standard = Templates__find(TL_IS_4129);
	if (t == NULL) {
		if (template_doesnt_exist == FALSE) {
			BlorbErrors__errorf_1S(
				"Websites and play-in-browser interpreter web pages are created "
				"using named templates. (Basic examples are built into the Inform "
				"application. You can also create your own, putting them in the "
				"'Templates' subfolder of the project's Materials folder.) Each "
				"template has a name. On this Release, I tried to use the "
				"'%S' template, but couldn't find a copy of it anywhere.", name);
		}
		template_doesnt_exist = TRUE;
	}
	filename *path = Templates__try_single(t, needed);
	if ((path == NULL) && (Standard)) path = Templates__try_single(Standard, needed);
	return path;
}

#line 145 "inblorb/Chapter 3/Templates.w"
filename *Templates__try_single(template *t, text_stream *needed) {
	if (t == NULL) return NULL;

	t->latest_use = Filenames__in(t->template_pathname, needed);
	if (verbose_mode) PRINT("! Trying <%f>\n", t->latest_use);
	if (TextFiles__exists(t->latest_use)) return t->latest_use;
	return NULL;
}

#line 105 "inblorb/Chapter 3/Website Maker.w"
void Websites__open_style(OUTPUT_STREAM, char *new) {
	if (new == NULL) return;
	if (use_css_code_styles) {
		WRITE("<span class=\"%s\">", new);
	} else {
		if (strcmp(new, "columnhead") == 0) WRITE("<u>");
		if (strcmp(new, "comment") == 0) WRITE("<font color=#404040>");
		if (strcmp(new, "filetype") == 0) WRITE("<small>");
		if (strcmp(new, "heading") == 0) WRITE("<b>");
		if (strcmp(new, "i6code") == 0) WRITE("<font color=#909090>");
		if (strcmp(new, "notecue") == 0) WRITE("<font color=#404040><sup>");
		if (strcmp(new, "notesheading") == 0) WRITE("<i>");
		if (strcmp(new, "notetext") == 0) WRITE("<font color=#404040>");
		if (strcmp(new, "quote") == 0) WRITE("<font color=#000080>");
		if (strcmp(new, "substitution") == 0) WRITE("<font color=#000080>");
	}
}

#line 123 "inblorb/Chapter 3/Website Maker.w"
void Websites__close_style(OUTPUT_STREAM, char *old) {
	if (old == NULL) return;
	if (use_css_code_styles) {
		WRITE("</span>");
	} else {
		if (strcmp(old, "columnhead") == 0) WRITE("</u>");
		if (strcmp(old, "comment") == 0) WRITE("</font>");
		if (strcmp(old, "filetype") == 0) WRITE("</small>");
		if (strcmp(old, "heading") == 0) WRITE("</b>");
		if (strcmp(old, "i6code") == 0) WRITE("</font>");
		if (strcmp(old, "notecue") == 0) WRITE("</sup></font>");
		if (strcmp(old, "notesheading") == 0) WRITE("</i>");
		if (strcmp(old, "notetext") == 0) WRITE("</font>");
		if (strcmp(old, "quote") == 0) WRITE("</font>");
		if (strcmp(old, "substitution") == 0) WRITE("</font>");
	}
}

#line 147 "inblorb/Chapter 3/Website Maker.w"
char *current_style = NULL;

#line 149 "inblorb/Chapter 3/Website Maker.w"
void Websites__change_style(OUTPUT_STREAM, char *new) {
	if (current_style) Websites__close_style(OUT, current_style);
	Websites__open_style(OUT, new);
	current_style = new;
}

#line 161 "inblorb/Chapter 3/Website Maker.w"
void Websites__open_code(OUTPUT_STREAM) {
	if (use_css_code_styles == FALSE) {
		WRITE("<p>");
	}
}

#line 167 "inblorb/Chapter 3/Website Maker.w"
void Websites__close_code(OUTPUT_STREAM) {
	if (use_css_code_styles == FALSE) {
		WRITE("</p>");
	}
}

#line 177 "inblorb/Chapter 3/Website Maker.w"
void Websites__open_code_paragraph(OUTPUT_STREAM, int indentation) {
	if (use_css_code_styles) {
		char *classname = "";
		switch (indentation) {
			case 0: classname = "indent0"; break;
			case 1: classname = "indent1"; break;
			case 2: classname = "indent2"; break;
			case 3: classname = "indent3"; break;
			case 4: classname = "indent4"; break;
			case 5: classname = "indent5"; break;
			case 6: classname = "indent6"; break;
			case 7: classname = "indent7"; break;
			case 8: classname = "indent8"; break;
			default: classname = "indent9"; break;
		}
		WRITE("<p class=\"%s\">", classname);
	} else {
		int i;
		for (i=0; i<indentation; i++) WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	}
}

#line 199 "inblorb/Chapter 3/Website Maker.w"
void Websites__close_code_paragraph(OUTPUT_STREAM) {
	if (use_css_code_styles) {
		WRITE("</p>");
	} else {
		WRITE("<br>");
	}
}

#line 211 "inblorb/Chapter 3/Website Maker.w"
void Websites__open_table_cell(OUTPUT_STREAM) {
	if (use_css_code_styles) {
		WRITE("<td>");
	} else {
		WRITE("<td halign=\"left\" valign=\"top\">");
	}
}

#line 219 "inblorb/Chapter 3/Website Maker.w"
void Websites__close_table_cell(OUTPUT_STREAM) {
	if (use_css_code_styles) {
		WRITE("</td>");
	} else {
		WRITE("&nbsp;&nbsp;</td>");
	}
}

#line 230 "inblorb/Chapter 3/Website Maker.w"
text_stream *COPYTO = NULL;
void Websites__web_copy(filename *from, filename *to) {
	if ((from == NULL) || (to == NULL) || (from == to))
		BlorbErrors__fatal("files confused in website maker");
	text_stream TO_struct;
	COPYTO = &TO_struct;
	if (STREAM_OPEN_TO_FILE(COPYTO, to, UTF8_ENC) == FALSE) {
		BlorbErrors__error_1f("unable to open file to be written for web site", to);
		return;
	}

	HTML_pages_created++;
	TextFiles__read(from, FALSE, "can't open template file", FALSE, Websites__copy_html_line, 0, NULL);

	STREAM_CLOSE(COPYTO);
	COPYTO = NULL;
}

#line 255 "inblorb/Chapter 3/Website Maker.w"
void Websites__copy_html_line(text_stream *line, text_file_position *tfp, void *state) {
	Websites__copy_html_line_r(line, tfp, state);
	PUT_TO(COPYTO, '\n');
}

#line 260 "inblorb/Chapter 3/Website Maker.w"
void Websites__copy_html_line_r(text_stream *line, text_file_position *tfp, void *state) {
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"(%c*?)%[(%c*?)%](%c*)")) {
		Websites__copy_html_line_r(mr.exp[0], tfp, state);
		Placeholders__write(COPYTO, mr.exp[1]);
		Websites__copy_html_line_r(mr.exp[2], tfp, state);
		Regexp__dispose_of(&mr);
		return;
	}
	if (Regexp__match(&mr, line, U"(%c*?)</head>(%c*)")) {
		Websites__copy_html_line_r(mr.exp[0], tfp, state);
		Placeholders__write(COPYTO, TL_IS_4130);
		WRITE_TO(COPYTO, "</head>");
		Websites__copy_html_line_r(mr.exp[1], tfp, state);
		Regexp__dispose_of(&mr);
		return;
	}
	WRITE_TO(COPYTO, "%S", line);
}

#line 294 "inblorb/Chapter 3/Website Maker.w"
filename *source_text = NULL;

#line 296 "inblorb/Chapter 3/Website Maker.w"
void Websites__web_copy_source(filename *template, pathname *website_pathname) {
	source_text = Filenames__from_text(Placeholders__read(TL_IS_4131));
	Websites__scan_source_text();
	Websites__write_source_text_pages(template, website_pathname);
}

#line 306 "inblorb/Chapter 3/Website Maker.w"
int within_a_table; 
int scan_quoted_matter; 
int scan_comment_nesting; 
text_file_position *latest_line_position; 
table *current_table; 
heading *current_heading; 
segment *current_segment; 
int position_of_documentation_bar; 

#line 322 "inblorb/Chapter 3/Website Maker.w"
void Websites__scan_source_text(void) {
	within_a_table = FALSE;
	scan_comment_nesting = 0;
	scan_quoted_matter = FALSE;
	latest_line_position = NULL;
	current_table = NULL;
	current_heading = NULL;
	current_segment = NULL;
	position_of_documentation_bar = MAX_SOURCE_TEXT_LINES;

	TextFiles__read(source_text, FALSE, "can't open source text of project", TRUE, Websites__scan_source_line, NULL, NULL);
	
{
#line 343 "inblorb/Chapter 3/Website Maker.w"
	int minhl = 10;
	heading *h;
	LOOP_OVER(h, heading)
		if (h->heading_level < DOC_LEVEL)
			if (h->heading_level < minhl)
				minhl = h->heading_level;
	LOOP_OVER(h, heading)
		if (h->heading_level < DOC_LEVEL)
			h->heading_level -= minhl;

}
#line 333 "inblorb/Chapter 3/Website Maker.w"
;
}

#line 358 "inblorb/Chapter 3/Website Maker.w"
void Websites__scan_source_line(text_stream *line, text_file_position *tfp, void *state) {
	int lc = TextFiles__get_line_count(tfp), lv = DULL_LEVEL;
	latest_line_position = tfp;
	if (scan_quoted_matter == FALSE)
		
{
#line 386 "inblorb/Chapter 3/Website Maker.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U" *")) lv = EMPTY_LEVEL;
	else if (Regexp__match(&mr, line, U" *(%C+)%c*?")) {
		if (Str__eq_wide_string(mr.exp[0], U"table")) lv = TABLE_LEVEL;
		if (lc > position_of_documentation_bar) {
			if (Str__eq_wide_string(mr.exp[0], U"chapter:")) lv = DOC_CHAPTER_LEVEL;
			if (Str__eq_wide_string(mr.exp[0], U"section:")) lv = DOC_SECTION_LEVEL;
			if (Str__eq_wide_string(mr.exp[0], U"example:")) lv = EXAMPLE_LEVEL;
		} else {
			if (Str__eq_wide_string(mr.exp[0], U"volume")) lv = 1;
			if (Str__eq_wide_string(mr.exp[0], U"book")) lv = 2;
			if (Str__eq_wide_string(mr.exp[0], U"part")) lv = 3;
			if (Str__eq_wide_string(mr.exp[0], U"chapter")) lv = 4;
			if (Str__eq_wide_string(mr.exp[0], U"section")) lv = 5;
			if (Regexp__match(&mr, line, U" *---- documentation ---- *")) lv = DOC_LEVEL;
		}
	}
	Regexp__dispose_of(&mr);

}
#line 362 "inblorb/Chapter 3/Website Maker.w"
;
	if ((scan_comment_nesting > 0) && (lv != EMPTY_LEVEL)) lv = DULL_LEVEL;
	
{
#line 406 "inblorb/Chapter 3/Website Maker.w"
	LOOP_THROUGH_TEXT(P, line) {
		if (Str__get(P) == '[') scan_comment_nesting++;
		if (Str__get(P) == ']') scan_comment_nesting--;
		if ((scan_comment_nesting == 0) && (Str__get(P) == '\"'))
			scan_quoted_matter = (scan_quoted_matter)?FALSE:TRUE;
	}

}
#line 364 "inblorb/Chapter 3/Website Maker.w"
;
	if ((lv == DULL_LEVEL) && (current_heading)) current_heading->heading_has_content = TRUE;
	if ((lv == EMPTY_LEVEL) && (within_a_table)) 
{
#line 421 "inblorb/Chapter 3/Website Maker.w"
	current_table->table_line_end = lc;
	within_a_table = FALSE;
	return;

}
#line 366 "inblorb/Chapter 3/Website Maker.w"
;
	if (lv == TABLE_LEVEL) 
{
#line 414 "inblorb/Chapter 3/Website Maker.w"
	current_table = CREATE(table);
	current_table->table_line_start = lc;
	current_table->table_line_end = MAX_SOURCE_TEXT_LINES;
	within_a_table = TRUE;
	return;

}
#line 367 "inblorb/Chapter 3/Website Maker.w"
;
	if ((lv == EMPTY_LEVEL) || (lv == DULL_LEVEL)) return;
	if (lv == DOC_LEVEL) position_of_documentation_bar = lc;
	
{
#line 426 "inblorb/Chapter 3/Website Maker.w"
	heading *new_h = CREATE(heading);
	new_h->heading_text = Str__duplicate(line);
	new_h->heading_level = lv;
	new_h->heading_line = lc;
	new_h->heading_has_content = FALSE;
	if ((current_heading == NULL) || (current_heading->heading_has_content) ||
		(lv == DOC_LEVEL)) {
		if (current_segment) current_segment->ends_at = lc - 1;
		current_segment = CREATE(segment);
		current_segment->begins_at = lc;
		current_segment->ends_at = MAX_SOURCE_TEXT_LINES;
		current_segment->start_position_in_file = *latest_line_position;
		current_segment->most_recent_heading = current_heading;
		current_segment->most_recent_table = current_table;
		current_segment->documentation = FALSE;
		if (lc >= position_of_documentation_bar) current_segment->documentation = TRUE;
	}
	new_h->heading_to_segment = current_segment;
	current_heading = new_h;

}
#line 370 "inblorb/Chapter 3/Website Maker.w"
;
}

#line 453 "inblorb/Chapter 3/Website Maker.w"
segment *segment_being_written = NULL;
int no_doc_files = 0, no_src_files = 0;

#line 456 "inblorb/Chapter 3/Website Maker.w"
void Websites__write_source_text_pages(filename *template, pathname *website_pathname) {
	TEMPORARY_TEXT(contents_leafname)
	WRITE_TO(contents_leafname, "%S.html", Placeholders__read(TL_IS_4132));
	filename *contents_page = Filenames__in(website_pathname, contents_leafname);
	DISCARD_TEXT(contents_leafname)

	
{
#line 473 "inblorb/Chapter 3/Website Maker.w"
	segment *seg;
	LOOP_OVER(seg, segment) {
		segment_being_written = seg;
		if (seg->documentation) {
			Str__clear(seg->segment_url);
			WRITE_TO(seg->segment_url, "doc_%d.html", no_doc_files++);
			seg->page_number = no_doc_files;
		} else {
			Str__clear(seg->segment_url);
			WRITE_TO(seg->segment_url, "%S_%d.html",
				Placeholders__read(TL_IS_4133), no_src_files++);
			seg->page_number = no_src_files;
		}
	}

}
#line 462 "inblorb/Chapter 3/Website Maker.w"
;
	
{
#line 489 "inblorb/Chapter 3/Website Maker.w"
	segment *seg, *first_doc_seg = NULL, *first_src_seg = NULL;
	LOOP_OVER(seg, segment) {
		if (seg->documentation) {
			seg->link_home = NULL;
			seg->link_contents = NULL;
			seg->link_previous = NULL;
			seg->link_next = NULL;
			if (first_doc_seg == NULL) first_doc_seg = seg;
		} else {
			seg->link_home = NULL;
			seg->link_contents = NULL;
			seg->link_previous = NULL;
			seg->link_next = NULL;
			if (first_src_seg == NULL) {
				first_src_seg = seg;
				seg->link_previous = contents_leafname;
			}
		}
	}
	LOOP_OVER(seg, segment) {
		if (seg->documentation) {
			seg->link_home = TL_IS_4134;
			seg->link_contents = first_doc_seg->segment_url;
		} else {
			seg->link_home = TL_IS_4135;
			seg->link_contents = contents_leafname;
		}
		segment *before = seg;
		while (TRUE) {
			before = PREV_OBJECT(before, segment);
			if (before == NULL) break;
			if (before->documentation == seg->documentation) {
				seg->link_previous = before->segment_url; break;
			}
		}
		segment *after = seg;
		while (TRUE) {
			after = NEXT_OBJECT(after, segment);
			if (after == NULL) break;
			if (after->documentation == seg->documentation) {
				seg->link_next = after->segment_url; break;
			}
		}
	}

}
#line 463 "inblorb/Chapter 3/Website Maker.w"
;
	
{
#line 535 "inblorb/Chapter 3/Website Maker.w"
	segment_being_written = NULL;
	source_HTML_pages_created++;
	Websites__web_copy(template, contents_page);

}
#line 464 "inblorb/Chapter 3/Website Maker.w"
;
	
{
#line 540 "inblorb/Chapter 3/Website Maker.w"
	segment *seg;
	LOOP_OVER(seg, segment) {
		filename *segment_page = Filenames__in(website_pathname, seg->segment_url);
		segment_being_written = seg;
		source_HTML_pages_created++;
		Websites__web_copy(template, segment_page);
		segment_being_written = NULL;
	}

}
#line 465 "inblorb/Chapter 3/Website Maker.w"
;
}

#line 552 "inblorb/Chapter 3/Website Maker.w"
void Websites__expand_PAGENUMBER_variable(OUTPUT_STREAM) {
	int p = 1;
	if (segment_being_written) {
		p = segment_being_written->page_number;
		if (segment_being_written->documentation == FALSE) p++; 
	}
	WRITE_TO(COPYTO, "%d", p);
}

#line 564 "inblorb/Chapter 3/Website Maker.w"
void Websites__expand_PAGEEXTENT_variable(OUTPUT_STREAM) {
	int n = no_src_files + 1;
	if ((segment_being_written) && (segment_being_written->documentation))
		n = no_doc_files;
	if (n == 0) n = 1;
	WRITE_TO(COPYTO, "%d", n);
}

#line 575 "inblorb/Chapter 3/Website Maker.w"
void Websites__expand_SOURCELINKS_variable(OUTPUT_STREAM) {
	segment *seg = segment_being_written;
	if (seg) {
		if (seg->link_home)
			WRITE_TO(COPYTO, "<li><a href=\"%S\">Home page</a></li>", seg->link_home);
		if (seg->link_contents)
			WRITE_TO(COPYTO, "<li><a href=\"%S\">Beginning</a></li>", seg->link_contents);
		if (seg->link_previous)
			WRITE_TO(COPYTO, "<li><a href=\"%S\">Previous</a></li>", seg->link_previous);
		if (seg->link_next)
			WRITE_TO(COPYTO, "<li><a href=\"%S\">Next</a></li>", seg->link_next);
	} else {
		WRITE_TO(COPYTO, "<li><a href=\"index.html\">Home page</a></li>");
		WRITE_TO(COPYTO, "<li><a href=\"%S.txt\">Complete text</a></li>",
			Placeholders__read(TL_IS_4136));
	}
}

#line 599 "inblorb/Chapter 3/Website Maker.w"
text_stream *SPAGE = NULL; 
int SOURCENOTES_mode = FALSE; 
int quoted_matter = FALSE; 
int i6_matter = FALSE; 
int comment_nesting = 0; 
int footnote_comment_level = 0; 
int carry_over_indentation = -1; 
int next_footnote_number = 1; 
heading *latest_heading = NULL; 
table *latest_table = NULL; 

#line 614 "inblorb/Chapter 3/Website Maker.w"
void Websites__expand_SOURCE_or_SOURCENOTES_variable(OUTPUT_STREAM, int SN) {
	if (SN) 
{
#line 642 "inblorb/Chapter 3/Website Maker.w"
	if (next_footnote_number == 1) return; 
	WRITE("<p>");
	Websites__open_style(OUT, "notesheading");
	if (next_footnote_number == 2) WRITE("Note"); 
	else WRITE("Notes"); 
	Websites__close_style(OUT, "notesheading");
	WRITE("</p>\n");

}
#line 615 "inblorb/Chapter 3/Website Maker.w"
;
	Websites__open_code(OUT);
	
{
#line 625 "inblorb/Chapter 3/Website Maker.w"
	next_footnote_number = 1;
	SPAGE = OUT;
	SOURCENOTES_mode = SN;
	quoted_matter = FALSE;
	i6_matter = FALSE;
	comment_nesting = 0;
	footnote_comment_level = 0;
	carry_over_indentation = -1;
	current_style = NULL;
	latest_heading = FIRST_OBJECT(heading);
	latest_table = FIRST_OBJECT(table);

}
#line 617 "inblorb/Chapter 3/Website Maker.w"
;
	
{
#line 666 "inblorb/Chapter 3/Website Maker.w"
	text_file_position *start = NULL;
	if (segment_being_written) 
{
#line 675 "inblorb/Chapter 3/Website Maker.w"
	start = &(segment_being_written->start_position_in_file);
	if (segment_being_written->most_recent_heading)
		latest_heading = segment_being_written->most_recent_heading;
	if (segment_being_written->most_recent_table)
		latest_table = segment_being_written->most_recent_table;

}
#line 667 "inblorb/Chapter 3/Website Maker.w"
;
	TextFiles__read(source_text, FALSE, "can't open source text", TRUE,
		Websites__source_write_iterator, start, NULL);

}
#line 618 "inblorb/Chapter 3/Website Maker.w"
;
	Websites__close_code(OUT);
}

#line 682 "inblorb/Chapter 3/Website Maker.w"
void Websites__source_write_iterator(text_stream *line, text_file_position *tfp, void *state) {
	int done_yet = Websites__write_source_line(line, tfp);
	if (done_yet) TextFiles__lose_interest(tfp);
}

#line 696 "inblorb/Chapter 3/Website Maker.w"
int Websites__write_source_line(text_stream *line, text_file_position *tfp) {
	int line_count = TextFiles__get_line_count(tfp);
	if (segment_being_written == NULL) 
{
#line 718 "inblorb/Chapter 3/Website Maker.w"
	segment *first_segment = FIRST_OBJECT(segment);
	if ((first_segment) && (line_count == first_segment->begins_at - 1) && (Str__len(line) == 0))
		return FALSE; 

	if ((first_segment) && (line_count == first_segment->begins_at)) {
		if (SOURCENOTES_mode == FALSE) Websites__typeset_contents_listing(TRUE);
		return TRUE;
	}

}
#line 698 "inblorb/Chapter 3/Website Maker.w"

	else 
{
#line 732 "inblorb/Chapter 3/Website Maker.w"
	if (line_count < segment_being_written->begins_at) return FALSE;
	if (line_count > segment_being_written->ends_at) return TRUE;
	if (line_count == position_of_documentation_bar + 1)
		Websites__typeset_contents_listing(FALSE);

}
#line 699 "inblorb/Chapter 3/Website Maker.w"
;
	if (SOURCENOTES_mode) 
{
#line 742 "inblorb/Chapter 3/Website Maker.w"
	int i, L = Str__len(line);
	for (i=0; i<L; i++) {
		if ((Str__get_at(line, i) == '[') && (Str__get_at(line, i+1) == '*')) {
			footnote_comment_level = 1;
			WRITE_TO(SPAGE, "<p><a name=\"note%d\"></a>", next_footnote_number);
			Websites__open_style(SPAGE, "notetext");
			WRITE_TO(SPAGE, "<a href=\"#note%dref\">[%d]</a>. ",
				next_footnote_number, next_footnote_number);
			next_footnote_number++;
			i+=2;
		}
		if (footnote_comment_level > 0) {
			if (Str__get_at(line, i) == '[') footnote_comment_level++;
			if (Str__get_at(line, i) == ']') footnote_comment_level--;
			if (footnote_comment_level == 0) {
				Websites__close_style(SPAGE, "notetext");
				WRITE_TO(SPAGE, "</p>\n");
			} else {
				WRITE_TO(SPAGE, "%c", Str__get_at(line, i));
			}
		}
	}
	if (footnote_comment_level > 0) WRITE_TO(SPAGE, " ");

}
#line 700 "inblorb/Chapter 3/Website Maker.w"

	else 
{
#line 770 "inblorb/Chapter 3/Website Maker.w"
	int embolden = FALSE, tabulate = FALSE, underline = FALSE;
	
{
#line 843 "inblorb/Chapter 3/Website Maker.w"
	while ((latest_table) && (latest_table->table_line_end < line_count))
		latest_table = NEXT_OBJECT(latest_table, table);
	if (latest_table) {
		int from = latest_table->table_line_start, to = latest_table->table_line_end;
		if (line_count == from) {
			embolden = TRUE;
		} else if ((line_count > from) && (line_count < to)) {
			tabulate = TRUE;
			if (line_count == from + 1) {
				underline = TRUE;
				WRITE_TO(SPAGE, "<table>");
			}
		} else if (line_count == to) {
			WRITE_TO(SPAGE, "</table>");
		}
	}

}
#line 771 "inblorb/Chapter 3/Website Maker.w"
;
	
{
#line 861 "inblorb/Chapter 3/Website Maker.w"
	if ((line_count == 1) ||
		((segment_being_written) && (line_count == segment_being_written->begins_at)))
			embolden = TRUE;

}
#line 772 "inblorb/Chapter 3/Website Maker.w"
;
	
{
#line 869 "inblorb/Chapter 3/Website Maker.w"
	while ((latest_heading) && (latest_heading->heading_line < line_count))
		latest_heading = NEXT_OBJECT(latest_heading, heading);
	if ((latest_heading) && (latest_heading->heading_line == line_count))
		embolden = TRUE;

}
#line 773 "inblorb/Chapter 3/Website Maker.w"
;

	if ((tabulate) && (quoted_matter == FALSE)) {
		WRITE_TO(SPAGE, "<tr>"); Websites__open_table_cell(SPAGE);
	}

	int start = 0;

	if (footnote_comment_level > 0) {
		for (; Str__get_at(line, start); start++) {
			if (Str__get_at(line, start) == '[') footnote_comment_level++;
			if (Str__get_at(line, start) == ']') footnote_comment_level--;
			if (footnote_comment_level == 0) { start++; break; }
		}
	}
	if ((footnote_comment_level == 0) && (Str__get_at(line, start))) {
		if (tabulate == FALSE) {
			int insteps = 0;
			for (; Str__get_at(line, start) == '\t'; start++) insteps++;
			if (carry_over_indentation < 0) carry_over_indentation = insteps;
			Websites__open_code_paragraph(SPAGE, carry_over_indentation);
		}

		
{
#line 813 "inblorb/Chapter 3/Website Maker.w"
	if (underline) Websites__open_style(SPAGE, "columnhead");
	if (embolden) Websites__open_style(SPAGE, "heading");
	if (current_style) Websites__open_style(SPAGE, current_style);

}
#line 796 "inblorb/Chapter 3/Website Maker.w"
;
		
{
#line 875 "inblorb/Chapter 3/Website Maker.w"
	if ((comment_nesting == 0) && (quoted_matter == FALSE) && (i6_matter == FALSE) &&
		(Str__get_at(line, start) == '*') && (Str__get_at(line, start+1) == ':') &&
		(Str__get_at(line, start+2) == ' '))
		start += 3;
	if (line_count == position_of_documentation_bar) Str__copy(line, TL_IS_4137);

}
#line 797 "inblorb/Chapter 3/Website Maker.w"
;

		for (int i=start, L=Str__len(line); i<L; i++)
			
{
#line 887 "inblorb/Chapter 3/Website Maker.w"
	switch (Str__get_at(line, i)) {
		case '\t':
			
			while (Str__get_at(line, i+1) == '\t') i++;
			
{
#line 927 "inblorb/Chapter 3/Website Maker.w"
	if (tabulate) {
		
{
#line 820 "inblorb/Chapter 3/Website Maker.w"
	if (current_style) Websites__close_style(SPAGE, current_style);
	if (embolden) Websites__close_style(SPAGE, "heading");
	if (underline) Websites__close_style(SPAGE, "columnhead");

}
#line 928 "inblorb/Chapter 3/Website Maker.w"
;
		Websites__close_table_cell(SPAGE);
		Websites__open_table_cell(SPAGE);
		
{
#line 813 "inblorb/Chapter 3/Website Maker.w"
	if (underline) Websites__open_style(SPAGE, "columnhead");
	if (embolden) Websites__open_style(SPAGE, "heading");
	if (current_style) Websites__open_style(SPAGE, current_style);

}
#line 931 "inblorb/Chapter 3/Website Maker.w"
;
	} else {
		WRITE_TO(SPAGE, " ");
	}

}
#line 891 "inblorb/Chapter 3/Website Maker.w"
;
			break;
		case '"':
			if ((comment_nesting > 0) || (i6_matter)) WRITE_TO(SPAGE, "&quot;");
			else 
{
#line 945 "inblorb/Chapter 3/Website Maker.w"
	if (quoted_matter) Websites__change_style(SPAGE, NULL);
	WRITE_TO(SPAGE, "&quot;");
	if (quoted_matter == FALSE) Websites__change_style(SPAGE, "quote");
	quoted_matter = (quoted_matter)?FALSE:TRUE;

}
#line 895 "inblorb/Chapter 3/Website Maker.w"
;
			break;
		case '[':
			if (quoted_matter) { WRITE_TO(SPAGE, "["); Websites__change_style(SPAGE, "substitution"); }
			else if (i6_matter) WRITE_TO(SPAGE, "[");
			else 
{
#line 955 "inblorb/Chapter 3/Website Maker.w"
	if (Str__get_at(line, i+1) == '*') {
		
		footnote_comment_level++;
		for (i+=2, L=Str__len(line); i<L; ++i) {
			if (Str__get_at(line, i) == '[') footnote_comment_level++;
			if (Str__get_at(line, i) == ']') footnote_comment_level--;
			if (footnote_comment_level == 0) break;
		}
		if (Str__get_at(line, i) == 0) i--;
		
{
#line 994 "inblorb/Chapter 3/Website Maker.w"
	WRITE_TO(SPAGE, "<a name=\"note%dref\"></a>", next_footnote_number);
	Websites__open_style(SPAGE, "notecue");
	WRITE_TO(SPAGE, "<a href=\"#note%d\">[%d]</a>",
		next_footnote_number, next_footnote_number);
	Websites__close_style(SPAGE, "notecue");
	next_footnote_number++;

}
#line 964 "inblorb/Chapter 3/Website Maker.w"
;
	} else {
		comment_nesting++;
		if (comment_nesting == 1) Websites__change_style(SPAGE, "comment");
		WRITE_TO(SPAGE, "[");
	}

}
#line 900 "inblorb/Chapter 3/Website Maker.w"
;
			break;
		case ']':
			if (quoted_matter) { Websites__change_style(SPAGE, "quote"); WRITE_TO(SPAGE, "]"); }
			else if (i6_matter) WRITE_TO(SPAGE, "]");
			else 
{
#line 972 "inblorb/Chapter 3/Website Maker.w"
	WRITE_TO(SPAGE, "]");
	comment_nesting--;
	if (comment_nesting == 0) Websites__change_style(SPAGE, NULL);

}
#line 905 "inblorb/Chapter 3/Website Maker.w"
;
			break;
		case '(':
			if ((comment_nesting == 0) && (quoted_matter == FALSE) && (i6_matter == FALSE) &&
				(Str__get_at(line, i+1) == '-')) { i++;
				
{
#line 980 "inblorb/Chapter 3/Website Maker.w"
	WRITE_TO(SPAGE, "(-");
	Websites__change_style(SPAGE, "i6code");
	i6_matter = TRUE;

}
#line 910 "inblorb/Chapter 3/Website Maker.w"

			} else WRITE_TO(SPAGE, "("); break;
		case '-':
			if ((i6_matter) && (Str__get_at(line, i+1) == ')')) { i++;
				
{
#line 985 "inblorb/Chapter 3/Website Maker.w"
	Websites__change_style(SPAGE, NULL);
	WRITE_TO(SPAGE, "-)");
	i6_matter = FALSE;

}
#line 914 "inblorb/Chapter 3/Website Maker.w"

			} else WRITE_TO(SPAGE, "-"); break;
		case '<': WRITE_TO(SPAGE, "&lt;"); break;
		case '>': WRITE_TO(SPAGE, "&gt;"); break;
		case '&': WRITE_TO(SPAGE, "&amp;"); break;
		default: WRITE_TO(SPAGE, "%c", Str__get_at(line, i)); break;
	}

}
#line 800 "inblorb/Chapter 3/Website Maker.w"
;

		
{
#line 820 "inblorb/Chapter 3/Website Maker.w"
	if (current_style) Websites__close_style(SPAGE, current_style);
	if (embolden) Websites__close_style(SPAGE, "heading");
	if (underline) Websites__close_style(SPAGE, "columnhead");

}
#line 802 "inblorb/Chapter 3/Website Maker.w"
;
		if ((tabulate) && (quoted_matter == FALSE)) {
			Websites__close_table_cell(SPAGE); WRITE_TO(SPAGE, "</tr>\n");
		} else Websites__close_code_paragraph(SPAGE);
		if (quoted_matter == FALSE) carry_over_indentation = -1;
	}

}
#line 701 "inblorb/Chapter 3/Website Maker.w"
;
	return FALSE;
}

#line 1005 "inblorb/Chapter 3/Website Maker.w"
void Websites__typeset_contents_listing(int source_contents) {
	int benchmark_level = (source_contents)?0:DOC_CHAPTER_LEVEL;
	int current_level = benchmark_level-1, new_level;
	heading *h;
	LOOP_OVER(h, heading)
		if (((source_contents) && (h->heading_line < position_of_documentation_bar)) ||
			((source_contents == FALSE) && (h->heading_line > position_of_documentation_bar))) {
			new_level = h->heading_level;
			if (h->heading_level == EXAMPLE_LEVEL) new_level = DOC_CHAPTER_LEVEL;
			
{
#line 1030 "inblorb/Chapter 3/Website Maker.w"
	while (new_level > current_level) { WRITE_TO(SPAGE, "<ul>"); current_level++; }
	while (new_level < current_level) { WRITE_TO(SPAGE, "</ul>"); current_level--; }

}
#line 1014 "inblorb/Chapter 3/Website Maker.w"
;
			WRITE_TO(SPAGE, "<li><a href=\"%S\">%S</a></li>\n",
				h->heading_to_segment->segment_url, h->heading_text);
		}
	new_level = benchmark_level-1;
	
{
#line 1030 "inblorb/Chapter 3/Website Maker.w"
	while (new_level > current_level) { WRITE_TO(SPAGE, "<ul>"); current_level++; }
	while (new_level < current_level) { WRITE_TO(SPAGE, "</ul>"); current_level--; }

}
#line 1019 "inblorb/Chapter 3/Website Maker.w"
;
}

#line 21 "inblorb/Chapter 3/Base64.w"
inchar32_t *RFC1113_table = U"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=";

#line 26 "inblorb/Chapter 3/Base64.w"
void Base64__encode(filename *in_filename, filename *out_filename, text_stream *top, text_stream *tail) {
	FILE *IN = BinaryFiles__open_for_reading(in_filename);
	text_stream TO_struct;
	text_stream *TO = &TO_struct;
	if (STREAM_OPEN_TO_FILE(TO, out_filename, UTF8_ENC) == FALSE)
		BlorbErrors__fatal_fs("can't open base-64 encoded story file for output", out_filename);
	Base64__encode_inner(TO, IN, top, tail);
	BinaryFiles__close(IN);
	STREAM_CLOSE(TO);
}

#line 37 "inblorb/Chapter 3/Base64.w"
void Base64__encode_inner(OUTPUT_STREAM, FILE *IN, text_stream *top, text_stream *tail) {
	if (top) WRITE("%S", top);
	while (TRUE) {
		int triplet[3], triplet_size = 0;
		
{
#line 55 "inblorb/Chapter 3/Base64.w"
	triplet[0] = fgetc(IN);
	if (triplet[0] != EOF) {
		triplet_size++;
		triplet[1] = fgetc(IN);
		if (triplet[1] != EOF) {
			triplet_size++;
			triplet[2] = fgetc(IN);
			if (triplet[2] != EOF)
				triplet_size++;
		}
	}
	int i; for (i=triplet_size; i<3; i++) triplet[i] = 0;

}
#line 41 "inblorb/Chapter 3/Base64.w"
;
		if (triplet_size == 0) break;
		int quartet[4];
		
{
#line 69 "inblorb/Chapter 3/Base64.w"
	int i; for (i=0; i<4; i++) quartet[i] = 0;
	quartet[0] += (triplet[0] & 0xFC) >> 2;
	quartet[1] += (triplet[0] & 0x03) << 4;
	quartet[1] += (triplet[1] & 0xF0) >> 4;
	quartet[2] += (triplet[1] & 0x0F) << 2;
	quartet[2] += (triplet[2] & 0xC0) >> 6;
	quartet[3] += (triplet[2] & 0x3F) << 0;
	switch (triplet_size) {
		case 1: quartet[2] = 64; quartet[3] = 64; break;
		case 2: quartet[3] = 64; break;
	}

}
#line 44 "inblorb/Chapter 3/Base64.w"
;
		int i; for (i=0; i<4; i++) PUT(RFC1113_table[quartet[i]]);
		if (triplet_size < 3) break;
	}
	if (tail) WRITE("%S", tail);

}
